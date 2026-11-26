using CapitalPulse.Sim.Application.Ledger;
using CapitalPulse.Sim.Application.Simulation;
using CapitalPulse.Sim.Domain.Economics;
using CapitalPulse.Sim.Domain.Ordering;
using CapitalPulse.Sim.Domain.Simulation;
using CapitalPulse.Sim.Infrastructure.Persistence;
using CapitalPulse.Sim.Tests.Domain.Economics;
using Npgsql;

namespace CapitalPulse.Infrastructure.Tests;

/// <summary>
/// QA — xac nhan LAN 2 (doc lap, KHONG sua lai test cua Tech Lead) cho fix BUG-003
/// (<see cref="LedgerOutboxCompanyMismatchException"/> guard trong
/// <see cref="SimulationKernel.FlushLedgerOutboxAsync"/>).
///
/// Khac voi <c>QaLedgerOutboxRiskTests</c> (CapitalPulse.Sim.Tests — dung fake
/// <c>RecordingLedgerStore</c> trong-RAM) VA khac voi test da bi Tech Lead sua lai, file nay dung
/// CHINH <see cref="PostgresLedgerStore"/> THAT, SELECT COUNT THAT tu Postgres — day la bang chung
/// manh nhat co the co: neu guard co bug (vi du throw SAU khi da goi 1 phan AppendAsync, hoac co
/// nhanh code nao lam I/O truoc khi so sanh CompanyId), se LO RA o day vi query thuc tren DB thuc,
/// khong qua bat ky lop fake/mock nao co the "noi doi" thay guard.
/// </summary>
public sealed class QaLedgerOutboxCompanyMismatchPostgresIntegrationTests : IAsyncLifetime
{
    private static string ConnectionString => EnvLocalLoader.GetConnectionString();

    // Khoang RIENG (960_000+), khac 900_000+ (PostgresLedgerPersistenceIntegrationTests),
    // 910_000+ (LedgerOutboxFlushPostgresIntegrationTests), 950_000+ (QaLedgerPersistenceRiskTests)
    // de tranh dam vao company dang dung boi cac file test khac khi chay song song.
    //
    // [FIX, Brief #08/Gateway work] Gia tri CU la 920_000 -- TRUNG CHINH XAC voi
    // CompanyProfiles.HotPotCompanyId=920_001/StreetSnackCompanyId=920_002
    // (CapitalPulse.Presentation.Shared, truoc day CapitalPulse.Demo/DemoCompanyProfiles.cs) vi
    // Interlocked.Increment(ref s_nextCompanyId) lan dau tra ve DUNG 920_001. Test nay gia dinh 2
    // company lay ra la "sach" (chua tung co journal_entry/ledger_event) nhung company demo da duoc
    // chay (Demo console + Gateway) nhieu lan truoc do nen co hang tram dong du lieu that -- lam
    // FlushLedgerOutboxAsync_SingleMismatchedItem_RealPostgres_ZeroRowsInEitherCompany FAIL (Assert.Equal(0,...)
    // nhan ve vai tram thay vi 0). Day la 1 bug PRE-EXISTING (collision range), KHONG lien quan logic
    // guard dang duoc test -- doi sang 960_000 de tranh vinh vien dung vao khoang CompanyProfiles da
    // chinh thuc hoa (920_0xx, xem CapitalPulse.Presentation.Shared/CompanyProfiles.cs).
    private static int s_nextCompanyId = 960_000;

    private readonly List<int> _companyIdsToCleanUp = [];

    public Task InitializeAsync()
    {
        var runner = new PostgresMigrationRunner(ConnectionString);
        var migrationsDir = PostgresMigrationRunner.ResolveMigrationsDirectory();
        return runner.ApplyPendingMigrationsAsync(migrationsDir);
    }

    public async Task DisposeAsync()
    {
        foreach (var companyId in _companyIdsToCleanUp)
            await CleanUpTestDataAsync(companyId);
    }

    private int NextTestCompanyId()
    {
        int id = Interlocked.Increment(ref s_nextCompanyId);
        _companyIdsToCleanUp.Add(id);
        return id;
    }

    /// <summary>
    /// 1 item duy nhat, CompanyId lech hoan toan so voi <see cref="LedgerSystem"/> duoc truyen vao
    /// Flush, qua <see cref="PostgresLedgerStore"/> THAT (khong fake). Xac nhan 0 ban ghi
    /// <c>journal_entry</c>/<c>ledger_event</c> o CA 2 company_id (dung VA sai) trong Postgres thuc —
    /// bang chung guard chan HOAN TOAN truoc khi cham DB, khong chi "khong bi loi ra ngoai Exception
    /// dung loai" (2 dieu khac nhau — xem nhiem vu).
    /// </summary>
    [Fact]
    public async Task FlushLedgerOutboxAsync_SingleMismatchedItem_RealPostgres_ZeroRowsInEitherCompany()
    {
        int ledgerSystemCompanyId = NextTestCompanyId();
        int pendingSaleCompanyId = NextTestCompanyId(); // company KHAC han, cung duoc dang ky de don dep neu (sai) co ban ghi.

        var calculator = new MarginBasedCalculator();
        var store = new PostgresLedgerStore(ConnectionString);
        var ledgerSystem = new LedgerSystem(calculator, store, ledgerSystemCompanyId);
        var outbox = new LedgerOutbox();
        var kernel = new SimulationKernel(pipeline: [new TimeSystem()], ledgerOutbox: outbox);
        var inputs = MarginBasedCalculatorTests.HotPotInputs();

        const string orderId = "QA-PG-CROSS-COMPANY-001";
        outbox.Enqueue(new PendingFnbSale(pendingSaleCompanyId, 10, orderId, OrderChannel.DineIn, inputs));

        var result = await kernel.FlushLedgerOutboxAsync(ledgerSystem);

        Assert.Empty(result.Succeeded);
        Assert.Single(result.Failed);
        Assert.IsType<LedgerOutboxCompanyMismatchException>(result.Failed[0].Error);
        Assert.Equal(0, outbox.PendingCount);
        Assert.Empty(ledgerSystem.Entries); // khong co but toan trong-RAM nao (PostFnbSale khong bao gio duoc goi).

        await using var conn = new NpgsqlConnection(ConnectionString);
        await conn.OpenAsync();

        foreach (int companyId in new[] { ledgerSystemCompanyId, pendingSaleCompanyId })
        {
            await using (var cmd = new NpgsqlCommand(
                "SELECT COUNT(*) FROM journal_entry WHERE company_id = $1;", conn))
            {
                cmd.Parameters.AddWithValue(companyId);
                Assert.Equal(0L, (long)(await cmd.ExecuteScalarAsync())!);
            }

            await using (var cmd = new NpgsqlCommand(
                "SELECT COUNT(*) FROM ledger_event WHERE company_id = $1;", conn))
            {
                cmd.Parameters.AddWithValue(companyId);
                Assert.Equal(0L, (long)(await cmd.ExecuteScalarAsync())!);
            }

            await using (var cmd = new NpgsqlCommand(
                """
                SELECT COUNT(*) FROM journal_line jl
                JOIN journal_entry je ON je.entry_id = jl.entry_id
                WHERE je.company_id = $1;
                """, conn))
            {
                cmd.Parameters.AddWithValue(companyId);
                Assert.Equal(0L, (long)(await cmd.ExecuteScalarAsync())!);
            }
        }
    }

    /// <summary>
    /// Batch 3 item: item 1 va 3 CompanyId KHOP dung voi <see cref="LedgerSystem"/>, item 2 (giua)
    /// LECH — xac nhan chinh sach "skip-and-collect" VAN giu nguyen SAU fix: item 1 va 3 van duoc
    /// post THAT vao Postgres (khong bi item 2 loi lam anh huong), item 2 bi tu choi KHONG de lai dau
    /// vet nao trong DB (ca 2 company).
    /// </summary>
    [Fact]
    public async Task FlushLedgerOutboxAsync_MiddleItemMismatched_RealPostgres_SurroundingValidItemsStillPersisted()
    {
        int validCompanyId = NextTestCompanyId();
        int wrongCompanyId = NextTestCompanyId(); // company "sai" cua item giua, dang ky de don dep neu (sai) co ban ghi.

        var calculator = new MarginBasedCalculator();
        var store = new PostgresLedgerStore(ConnectionString);
        var ledgerSystem = new LedgerSystem(calculator, store, validCompanyId);
        var outbox = new LedgerOutbox();
        var kernel = new SimulationKernel(pipeline: [new TimeSystem()], ledgerOutbox: outbox);
        var inputs = MarginBasedCalculatorTests.HotPotInputs();

        const string orderBefore = "QA-PG-BATCH-BEFORE-001";
        const string orderMismatch = "QA-PG-BATCH-MISMATCH-001";
        const string orderAfter = "QA-PG-BATCH-AFTER-001";

        outbox.Enqueue(new PendingFnbSale(validCompanyId, 10, orderBefore, OrderChannel.DineIn, inputs));
        outbox.Enqueue(new PendingFnbSale(wrongCompanyId, 11, orderMismatch, OrderChannel.DineIn, inputs));
        outbox.Enqueue(new PendingFnbSale(validCompanyId, 12, orderAfter, OrderChannel.DineIn, inputs));

        var result = await kernel.FlushLedgerOutboxAsync(ledgerSystem);

        Assert.Equal(2, result.Succeeded.Count);
        Assert.Equal(orderBefore, result.Succeeded[0].OrderId);
        Assert.Equal(orderAfter, result.Succeeded[1].OrderId);

        Assert.Single(result.Failed);
        Assert.Equal(orderMismatch, result.Failed[0].Sale.OrderId);
        Assert.IsType<LedgerOutboxCompanyMismatchException>(result.Failed[0].Error);
        Assert.Equal(0, outbox.PendingCount);

        // HotPot DineIn = 2 but toan/don (Sale, Cogs). 2 don hop le x 2 = 4 but toan trong-RAM.
        Assert.Equal(4, ledgerSystem.Entries.Count);

        await using var conn = new NpgsqlConnection(ConnectionString);
        await conn.OpenAsync();

        // Company HOP LE: dung 4 journal_entry (2 don x 2 but toan/don) duoc post thuc vao Postgres.
        await using (var cmd = new NpgsqlCommand(
            "SELECT COUNT(*) FROM journal_entry WHERE company_id = $1;", conn))
        {
            cmd.Parameters.AddWithValue(validCompanyId);
            Assert.Equal(4L, (long)(await cmd.ExecuteScalarAsync())!);
        }

        await using (var cmd = new NpgsqlCommand(
            """
            SELECT COUNT(DISTINCT je.event_id) FROM journal_entry je
            JOIN ledger_event le ON le.event_id = je.event_id AND le.day_index = je.day_index
            WHERE je.company_id = $1 AND le.idempotency_key LIKE $2;
            """, conn))
        {
            cmd.Parameters.AddWithValue(validCompanyId);
            cmd.Parameters.AddWithValue($"{orderBefore}:%");
            Assert.Equal(2L, (long)(await cmd.ExecuteScalarAsync())!);
        }

        await using (var cmd = new NpgsqlCommand(
            """
            SELECT COUNT(DISTINCT je.event_id) FROM journal_entry je
            JOIN ledger_event le ON le.event_id = je.event_id AND le.day_index = je.day_index
            WHERE je.company_id = $1 AND le.idempotency_key LIKE $2;
            """, conn))
        {
            cmd.Parameters.AddWithValue(validCompanyId);
            cmd.Parameters.AddWithValue($"{orderAfter}:%");
            Assert.Equal(2L, (long)(await cmd.ExecuteScalarAsync())!);
        }

        // Item giua bi tu choi: KHONG co ban ghi nao trong CA 2 company (company dung VA company sai
        // cua chinh item do) ung voi orderMismatch.
        await using (var cmd = new NpgsqlCommand(
            """
            SELECT COUNT(DISTINCT je.event_id) FROM journal_entry je
            JOIN ledger_event le ON le.event_id = je.event_id AND le.day_index = je.day_index
            WHERE le.idempotency_key LIKE $1;
            """, conn))
        {
            cmd.Parameters.AddWithValue($"{orderMismatch}:%");
            Assert.Equal(0L, (long)(await cmd.ExecuteScalarAsync())!);
        }

        await using (var cmd = new NpgsqlCommand(
            "SELECT COUNT(*) FROM journal_entry WHERE company_id = $1;", conn))
        {
            cmd.Parameters.AddWithValue(wrongCompanyId);
            Assert.Equal(0L, (long)(await cmd.ExecuteScalarAsync())!);
        }

        // Bat bien double-entry O MUC DATABASE cho company hop le (2 don di qua, 1 don bi tu choi
        // khong tham gia).
        await using (var cmd = new NpgsqlCommand(
            """
            SELECT COALESCE(SUM(jl.debit_vnd), 0), COALESCE(SUM(jl.credit_vnd), 0)
            FROM journal_line jl JOIN journal_entry je ON je.entry_id = jl.entry_id
            WHERE je.company_id = $1;
            """, conn))
        {
            cmd.Parameters.AddWithValue(validCompanyId);
            await using var reader = await cmd.ExecuteReaderAsync();
            Assert.True(await reader.ReadAsync());
            Assert.Equal(reader.GetInt64(0), reader.GetInt64(1));
        }
    }

    /// <summary>Giong <c>CleanUpTestDataAsync</c> cua <c>LedgerOutboxFlushPostgresIntegrationTests</c>
    /// — CHI dung cho don dep du lieu TEST, KHONG BAO GIO ap dung cho du lieu san xuat.</summary>
    private static async Task CleanUpTestDataAsync(int companyId)
    {
        await using var conn = new NpgsqlConnection(ConnectionString);
        await conn.OpenAsync();
        await using var tx = await conn.BeginTransactionAsync();
        try
        {
            await ExecAsync(conn, tx, "ALTER TABLE journal_line DISABLE TRIGGER trg_journal_line_no_mutation;");
            await ExecAsync(conn, tx, "ALTER TABLE journal_entry DISABLE TRIGGER trg_journal_entry_no_mutation;");
            await ExecAsync(conn, tx, "ALTER TABLE ledger_event DISABLE TRIGGER trg_ledger_event_no_mutation;");

            await ExecAsync(conn, tx,
                """
                DELETE FROM journal_line WHERE entry_id IN (
                    SELECT entry_id FROM journal_entry WHERE company_id = $1
                );
                """, companyId);
            await ExecAsync(conn, tx, "DELETE FROM journal_entry WHERE company_id = $1;", companyId);
            await ExecAsync(conn, tx, "DELETE FROM ledger_event WHERE company_id = $1;", companyId);

            await ExecAsync(conn, tx, "ALTER TABLE journal_line ENABLE TRIGGER trg_journal_line_no_mutation;");
            await ExecAsync(conn, tx, "ALTER TABLE journal_entry ENABLE TRIGGER trg_journal_entry_no_mutation;");
            await ExecAsync(conn, tx, "ALTER TABLE ledger_event ENABLE TRIGGER trg_ledger_event_no_mutation;");

            await tx.CommitAsync();
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    private static async Task ExecAsync(NpgsqlConnection conn, NpgsqlTransaction tx, string sql, object? param = null)
    {
        await using var cmd = new NpgsqlCommand(sql, conn, tx);
        if (param is not null)
            cmd.Parameters.AddWithValue(param);
        await cmd.ExecuteNonQueryAsync();
    }
}
