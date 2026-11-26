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
/// Test end-to-end THAT cho Outbox Pattern (xem src/README.md muc "Noi LedgerSystem vao tick loop"),
/// xuyen CA 4 lop: 1 <see cref="LedgerOutbox"/> (Domain) duoc enqueue qua VAI tick GIA LAP (sync,
/// khong I/O) -- giong 1 <see cref="CapitalPulse.Sim.Domain.Simulation.ISimSystem"/> thuc se lam
/// BEN TRONG <see cref="SimulationKernel.AdvanceTick"/> -- roi <see cref="SimulationKernel.FlushLedgerOutboxAsync"/>
/// (Application) THAT SU goi <c>LedgerSystem.PostFnbSale</c> -&gt; <c>PostgresLedgerStore</c>
/// (Infrastructure) -&gt; Postgres THUC (khong mock). Khac voi
/// <see cref="PostgresLedgerPersistenceIntegrationTests"/> (goi truc tiep <c>LedgerSystem.PostFnbSale</c>,
/// khong qua outbox) -- file nay la test tich hop DAU TIEN chung minh ca 2 lop "tach roi" (tick loop
/// sync vs ledger persist async) DA duoc noi lai dung qua outbox, dung yeu cau ban giao.
/// </summary>
public sealed class LedgerOutboxFlushPostgresIntegrationTests : IAsyncLifetime
{
    private static string ConnectionString => EnvLocalLoader.GetConnectionString();

    private readonly List<int> _companyIdsToCleanUp = [];
    private static int s_nextCompanyId = 910_000; // khoang RIENG, khac voi 900_000+ cua
                                                   // PostgresLedgerPersistenceIntegrationTests, tranh
                                                   // 2 file test chay song song dam vao cung company.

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

    [Fact]
    public async Task EnqueueHotPotDineInAndDelivery_AcrossSeveralFakeTicks_ThenFlush_PersistsBothOrdersToPostgres()
    {
        int companyId = NextTestCompanyId();
        var calculator = new MarginBasedCalculator();
        var store = new PostgresLedgerStore(ConnectionString);
        var ledger = new LedgerSystem(calculator, store, companyId);
        var inputs = MarginBasedCalculatorTests.HotPotInputs();

        var outbox = new LedgerOutbox();
        var kernel = new SimulationKernel(pipeline: [new TimeSystem()], ledgerOutbox: outbox);

        const string dineInOrderId = "HP-OUTBOX-DINEIN-001";
        const string deliveryOrderId = "HP-OUTBOX-DELIVERY-001";

        // ----- Act 1: "tick loop" GIA LAP -- vai lan AdvanceTick() HOAN TOAN DONG BO, enqueue 2 don
        // (Dine-in va Delivery) vao outbox giua cac tick, giong 1 ISimSystem thuc se lam. KHONG co
        // await/I/O nao trong doan nay. -----
        kernel.AdvanceTick(); // tick 1
        outbox.Enqueue(new PendingFnbSale(companyId, kernel.CurrentState.Tick, dineInOrderId, OrderChannel.DineIn, inputs));
        kernel.AdvanceTick(); // tick 2
        kernel.AdvanceTick(); // tick 3
        outbox.Enqueue(new PendingFnbSale(companyId, kernel.CurrentState.Tick, deliveryOrderId, OrderChannel.Delivery, inputs));

        Assert.Equal(2, outbox.PendingCount);

        // ----- Act 2: Flush THAT SU (async, NGOAI tick nong) -- goi xuyen Application -> Infrastructure
        // -> Postgres thuc qua CHINH PostgresLedgerStore. -----
        var result = await kernel.FlushLedgerOutboxAsync(ledger);

        Assert.Equal(2, result.Succeeded.Count);
        Assert.Empty(result.Failed);
        Assert.Equal(0, outbox.PendingCount);

        // HotPot DineIn (2 but toan: Sale+Cogs) + HotPot Delivery (3 but toan: Sale+Cogs+Bao bi) = 5.
        Assert.Equal(5, ledger.Entries.Count);

        // ----- Assert: SELECT THAT tu Postgres, xac nhan CA 2 don da persist dung. -----
        await using var conn = new NpgsqlConnection(ConnectionString);
        await conn.OpenAsync();

        await using (var cmd = new NpgsqlCommand(
            "SELECT COUNT(*) FROM journal_entry WHERE company_id = $1;", conn))
        {
            cmd.Parameters.AddWithValue(companyId);
            Assert.Equal(5L, (long)(await cmd.ExecuteScalarAsync())!);
        }

        await using (var cmd = new NpgsqlCommand(
            """
            SELECT COUNT(DISTINCT je.event_id) FROM journal_entry je
            JOIN ledger_event le ON le.event_id = je.event_id AND le.day_index = je.day_index
            WHERE je.company_id = $1 AND le.idempotency_key LIKE $2;
            """, conn))
        {
            cmd.Parameters.AddWithValue(companyId);
            cmd.Parameters.AddWithValue($"{dineInOrderId}:%");
            Assert.Equal(2L, (long)(await cmd.ExecuteScalarAsync())!); // Sale + Cogs cua don Dine-in.
        }

        await using (var cmd = new NpgsqlCommand(
            """
            SELECT COUNT(DISTINCT je.event_id) FROM journal_entry je
            JOIN ledger_event le ON le.event_id = je.event_id AND le.day_index = je.day_index
            WHERE je.company_id = $1 AND le.idempotency_key LIKE $2;
            """, conn))
        {
            cmd.Parameters.AddWithValue(companyId);
            cmd.Parameters.AddWithValue($"{deliveryOrderId}:%");
            Assert.Equal(3L, (long)(await cmd.ExecuteScalarAsync())!); // Sale + Cogs + Bao bi cua don Delivery.
        }

        // Kenh Delivery (don deliveryOrderId) phai dung ArAppDelivery (1311) cho dong "Sale" cua CHINH
        // no, KHONG dung Cash (1111) -- doi chieu lai 1 lan nua o muc DB cho don di qua outbox (khong
        // chi don goi truc tiep nhu PostgresLedgerPersistenceIntegrationTests). [Luu y] Cash (1111)
        // VAN xuat hien o DB cho don dineInOrderId (kenh DineIn dung Cash, dung nghiep vu) -- vi vay
        // KHONG the assert "khong co dong Cash nao cho company nay" khi company co CA 2 kenh, chi
        // assert dung THEO TUNG don qua idempotency_key.
        await using (var cmd = new NpgsqlCommand(
            """
            SELECT COUNT(*) FROM journal_line jl
            JOIN journal_entry je ON je.entry_id = jl.entry_id
            JOIN ledger_event le ON le.event_id = je.event_id AND le.day_index = je.day_index
            WHERE je.company_id = $1 AND jl.account_code = 1311 AND le.idempotency_key = $2;
            """, conn))
        {
            cmd.Parameters.AddWithValue(companyId);
            cmd.Parameters.AddWithValue($"{deliveryOrderId}:Sale");
            Assert.Equal(1L, (long)(await cmd.ExecuteScalarAsync())!); // ArAppDelivery dung cho don Delivery.
        }

        await using (var cmd = new NpgsqlCommand(
            """
            SELECT COUNT(*) FROM journal_line jl
            JOIN journal_entry je ON je.entry_id = jl.entry_id
            JOIN ledger_event le ON le.event_id = je.event_id AND le.day_index = je.day_index
            WHERE je.company_id = $1 AND jl.account_code = 1311 AND le.idempotency_key = $2;
            """, conn))
        {
            cmd.Parameters.AddWithValue(companyId);
            cmd.Parameters.AddWithValue($"{dineInOrderId}:Sale");
            Assert.Equal(0L, (long)(await cmd.ExecuteScalarAsync())!); // Don Dine-in KHONG dung ArAppDelivery.
        }

        await using (var cmd = new NpgsqlCommand(
            """
            SELECT COUNT(*) FROM journal_line jl
            JOIN journal_entry je ON je.entry_id = jl.entry_id
            JOIN ledger_event le ON le.event_id = je.event_id AND le.day_index = je.day_index
            WHERE je.company_id = $1 AND jl.account_code = 1111 AND le.idempotency_key = $2;
            """, conn))
        {
            cmd.Parameters.AddWithValue(companyId);
            cmd.Parameters.AddWithValue($"{dineInOrderId}:Sale");
            Assert.Equal(1L, (long)(await cmd.ExecuteScalarAsync())!); // Don Dine-in dung Cash.
        }

        // Bat bien double-entry O MUC DATABASE tren toan bo but toan cua company nay (ca 2 don, di
        // qua outbox).
        await using (var cmd = new NpgsqlCommand(
            """
            SELECT COALESCE(SUM(jl.debit_vnd), 0), COALESCE(SUM(jl.credit_vnd), 0)
            FROM journal_line jl JOIN journal_entry je ON je.entry_id = jl.entry_id
            WHERE je.company_id = $1;
            """, conn))
        {
            cmd.Parameters.AddWithValue(companyId);
            await using var reader = await cmd.ExecuteReaderAsync();
            Assert.True(await reader.ReadAsync());
            Assert.Equal(reader.GetInt64(0), reader.GetInt64(1));
        }
    }

    /// <summary>Giong <c>CleanUpTestDataAsync</c> cua <c>PostgresLedgerPersistenceIntegrationTests</c>
    /// (CHI dung cho don dep du lieu TEST, KHONG BAO GIO ap dung cho du lieu san xuat -- xem XML doc
    /// class do va canh bao rui ro trong src/README.md).</summary>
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
