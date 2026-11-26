using CapitalPulse.Sim.Application.Ledger;
using CapitalPulse.Sim.Domain.Economics;
using CapitalPulse.Sim.Domain.Ledger;
using CapitalPulse.Sim.Domain.Ordering;
using CapitalPulse.Sim.Domain.Primitives;
using CapitalPulse.Sim.Infrastructure.Persistence;
using CapitalPulse.Sim.Tests.Domain.Economics;
using Npgsql;

namespace CapitalPulse.Infrastructure.Tests;

/// <summary>
/// Test end-to-end THAT dau tien xuyen CA 3 lop Domain -&gt; Application -&gt; Infrastructure -&gt;
/// Postgres (yeu cau ban giao "dong vong Clean Architecture"): dung CHINH <c>LedgerSystem</c>
/// (Application, trong-RAM) + <c>PostgresLedgerStore</c> (Infrastructure, Npgsql thuc) + Postgres
/// local thuc (KHONG mock, KHONG insert SQL thuan nhu <see cref="PostgresLedgerIntegrationTests"/>
/// -- file do CO Y bo qua Domain/Application de chung minh DB tu chan duoc mot minh; file nay
/// chung minh NGUOC LAI: LedgerSystem goi xuong duoc Postgres dung schema, dung so lieu).
///
/// <para><b>Du lieu dung</b>: tai dung NGUYEN VEN <see cref="MarginBasedCalculatorTests.HotPotInputs"/>
/// (vi du "Quan lau" Sec 17.3.1) -- khong chep lai so, dung yeu cau ban giao.</para>
///
/// <para><b>Don dep du lieu test</b> (yeu cau ban giao, muc 6): KHAC voi
/// <see cref="PostgresLedgerIntegrationTests"/> (dung ROLLBACK vi insert SQL thuan trong 1 giao dich
/// tu quan ly), <c>PostgresLedgerStore.AppendAsync</c> tu COMMIT giao dich rieng cua no (dung thiet
/// ke persist THAT cho production) -- nen KHONG the dung ROLLBACK de don dep. Thay vao do, moi test
/// dung 1 <c>companyId</c> RIENG trong khoang danh rieng cho test (&gt;= 900000, khong trung
/// companyId=1 cua du lieu san xuat/test khac) va <see cref="DisposeAsync"/> (IAsyncLifetime, chay
/// SAU moi [Fact]) se: (1) TAM tat 3 trigger <c>reject_mutation()</c> (DEC-094) CHI trong 1 giao
/// dich DDL+DML, (2) DELETE sach journal_line/journal_entry/ledger_event cua CHINH companyId do,
/// (3) bat lai trigger, (4) COMMIT. Day la hanh dong CO CHU DICH, CHI danh cho don dep du lieu TEST
/// (khong bao gio dung cho du lieu san xuat thuc -- xem canh bao rui ro trong src/README.md) de
/// `dotnet test` chay lai nhieu lan khong de lai rac.</para>
/// </summary>
public sealed class PostgresLedgerPersistenceIntegrationTests : IAsyncLifetime
{
    private static string ConnectionString => EnvLocalLoader.GetConnectionString();

    // [Infra-only, khong anh huong D-06] Danh sach companyId ma TEST NAY da dung, de DisposeAsync
    // don dep dung pham vi -- KHONG dung static shared state giua cac test instance (moi [Fact]
    // trong xUnit tao 1 instance class MOI, field nay la cua RIENG instance do).
    private readonly List<int> _companyIdsToCleanUp = [];
    private static int s_nextCompanyId = 900_000;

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

    /// <summary>Companyid RIENG cho 1 test (khoang &gt;= 900000, xem XML doc class) -- tu dang ky
    /// vao <see cref="_companyIdsToCleanUp"/> de <see cref="DisposeAsync"/> don dep.</summary>
    private int NextTestCompanyId()
    {
        int id = Interlocked.Increment(ref s_nextCompanyId);
        _companyIdsToCleanUp.Add(id);
        return id;
    }

    [Fact]
    public async Task PostFnbSale_HotPot_DineIn_EndToEnd_PersistsToPostgres_MatchingMarginBasedCalculator()
    {
        int companyId = NextTestCompanyId();
        var calculator = new MarginBasedCalculator();
        var store = new PostgresLedgerStore(ConnectionString);
        var ledger = new LedgerSystem(calculator, store, companyId);
        var inputs = MarginBasedCalculatorTests.HotPotInputs();
        const string orderId = "HP-E2E-DINEIN-001";
        const int tick = 100;

        // ----- Act: LedgerSystem (Application) -> PostgresLedgerStore (Infrastructure) -> Postgres -----
        var entries = await ledger.PostFnbSale(tick, orderId, OrderChannel.DineIn, inputs);

        // HotPot DineIn: PackagingCostDineIn = 0 -> CHI 2 but toan (Sale, Cogs), khong but toan Bao bi.
        Assert.Equal(2, entries.Count);
        foreach (var entry in entries)
            Assert.Equal(entry.TotalDebit, entry.TotalCredit); // V-05 muc trong-RAM

        // CM tu MarginBasedCalculator (trong tai duy nhat) -- Sec 17.3.1: CM_dinein = 147.037,5d -> 147.037d.
        Money expectedCm = calculator.ComputeContributionMargin(inputs, OrderChannel.DineIn);
        Assert.Equal(Money.Of(147_037, CurrencyCode.VND), expectedCm);

        // ----- Assert: SELECT THAT tu Postgres, xac nhan dung schema + dung so lieu -----
        await using var conn = new NpgsqlConnection(ConnectionString);
        await conn.OpenAsync();

        await using (var cmd = new NpgsqlCommand(
            "SELECT COUNT(*) FROM journal_entry WHERE company_id = $1;", conn))
        {
            cmd.Parameters.AddWithValue(companyId);
            Assert.Equal(2L, (long)(await cmd.ExecuteScalarAsync())!);
        }

        await using (var cmd = new NpgsqlCommand(
            """
            SELECT memo, total_debit_vnd, total_credit_vnd FROM journal_entry
            WHERE company_id = $1 ORDER BY entry_id;
            """, conn))
        {
            cmd.Parameters.AddWithValue(companyId);
            await using var reader = await cmd.ExecuteReaderAsync();

            Assert.True(await reader.ReadAsync());
            Assert.Contains(orderId, reader.GetString(0)); // but toan "Sale" ghi truoc
            Assert.Equal(entries[0].TotalDebit.MinorUnits, reader.GetInt64(1));
            Assert.Equal(entries[0].TotalCredit.MinorUnits, reader.GetInt64(2));

            Assert.True(await reader.ReadAsync());
            Assert.Contains(orderId, reader.GetString(0)); // but toan "Cogs" ghi sau
            Assert.Equal(entries[1].TotalDebit.MinorUnits, reader.GetInt64(1));
            Assert.Equal(entries[1].TotalCredit.MinorUnits, reader.GetInt64(2));

            Assert.False(await reader.ReadAsync());
        }

        // Bat bien double-entry O MUC DATABASE (khong chi trong-RAM): Sum(debit_vnd) = Sum(credit_vnd)
        // tren TOAN BO journal_line cua company nay.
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

        // Doi chieu dong Cogs cu the: Cr InventoryRaw (account 1561) = IngredientCost + waste
        // (95.000 + 6.175 = 101.175, Sec 17.3.1 -- waste = Rate.ApplyTo(95_000, 650bps, HalfAwayFromZero),
        // da doi chieu rieng trong MoneyTests.ApplyRate_MatchesHandComputedEconomicExamples).
        await using (var cmd = new NpgsqlCommand(
            """
            SELECT jl.credit_vnd FROM journal_line jl JOIN journal_entry je ON je.entry_id = jl.entry_id
            WHERE je.company_id = $1 AND jl.account_code = 1561;
            """, conn))
        {
            cmd.Parameters.AddWithValue(companyId);
            Assert.Equal(101_175L, (long)(await cmd.ExecuteScalarAsync())!);
        }

        // Dong Doanh thu: Cr RevenueDineIn (account 5111) = gross Price = 250.000.
        await using (var cmd = new NpgsqlCommand(
            """
            SELECT jl.credit_vnd FROM journal_line jl JOIN journal_entry je ON je.entry_id = jl.entry_id
            WHERE je.company_id = $1 AND jl.account_code = 5111;
            """, conn))
        {
            cmd.Parameters.AddWithValue(companyId);
            Assert.Equal(250_000L, (long)(await cmd.ExecuteScalarAsync())!);
        }
    }

    [Fact]
    public async Task PostFnbSale_HotPot_Delivery_EndToEnd_PersistsToPostgres_MatchingMarginBasedCalculator()
    {
        int companyId = NextTestCompanyId();
        var calculator = new MarginBasedCalculator();
        var store = new PostgresLedgerStore(ConnectionString);
        var ledger = new LedgerSystem(calculator, store, companyId);
        var inputs = MarginBasedCalculatorTests.HotPotInputs();
        const string orderId = "HP-E2E-DELIVERY-001";
        const int tick = 200;

        var entries = await ledger.PostFnbSale(tick, orderId, OrderChannel.Delivery, inputs);

        // HotPot Delivery: PackagingCostDelivery = 28.000 (> 0) -> 3 but toan (Sale, Cogs, Bao bi).
        Assert.Equal(3, entries.Count);
        foreach (var entry in entries)
            Assert.Equal(entry.TotalDebit, entry.TotalCredit);

        // Sec 17.3.1: CM_delivery = 51.537,5d -> lam tron 51.537d.
        Money expectedCm = calculator.ComputeContributionMargin(inputs, OrderChannel.Delivery);
        Assert.Equal(Money.Of(51_537, CurrencyCode.VND), expectedCm);

        await using var conn = new NpgsqlConnection(ConnectionString);
        await conn.OpenAsync();

        await using (var cmd = new NpgsqlCommand(
            "SELECT COUNT(*) FROM journal_entry WHERE company_id = $1;", conn))
        {
            cmd.Parameters.AddWithValue(companyId);
            Assert.Equal(3L, (long)(await cmd.ExecuteScalarAsync())!);
        }

        // Kenh Delivery phai dung ArAppDelivery (account 1311, phai thu), KHONG dung Cash (1111).
        await using (var cmd = new NpgsqlCommand(
            """
            SELECT COALESCE(SUM(jl.debit_vnd), 0) FROM journal_line jl JOIN journal_entry je ON je.entry_id = jl.entry_id
            WHERE je.company_id = $1 AND jl.account_code = 1311;
            """, conn))
        {
            cmd.Parameters.AddWithValue(companyId);
            // [Luu y Npgsql] SUM(bigint) tra ve kieu NUMERIC (boxed thanh decimal), KHONG phai
            // bigint/long nhu COUNT(*) -- ep (long) truc tiep tren object boxed decimal se nem
            // InvalidCastException (unboxing C# can dung DUNG kieu runtime). Dung ToInt64(...) de
            // chuyen doi dung, bat ke provider tra ve bigint hay numeric.
            long arAppDeliveryDebit = ToInt64(await cmd.ExecuteScalarAsync());
            Assert.True(arAppDeliveryDebit > 0);
        }

        await using (var cmd = new NpgsqlCommand(
            """
            SELECT COUNT(*) FROM journal_line jl JOIN journal_entry je ON je.entry_id = jl.entry_id
            WHERE je.company_id = $1 AND jl.account_code = 1111;
            """, conn))
        {
            cmd.Parameters.AddWithValue(companyId);
            Assert.Equal(0L, (long)(await cmd.ExecuteScalarAsync())!);
        }

        // Dong ChannelCommission (account 6412) phai > 0 (alpha_plat=23% ap dung cho Delivery).
        await using (var cmd = new NpgsqlCommand(
            """
            SELECT COALESCE(SUM(jl.debit_vnd), 0) FROM journal_line jl JOIN journal_entry je ON je.entry_id = jl.entry_id
            WHERE je.company_id = $1 AND jl.account_code = 6412;
            """, conn))
        {
            cmd.Parameters.AddWithValue(companyId);
            Assert.True(ToInt64(await cmd.ExecuteScalarAsync()) > 0);
        }

        // Bat bien double-entry O MUC DATABASE tren toan bo but toan cua company nay.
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

    /// <summary>
    /// Idempotency THAT (yeu cau ban giao, muc 5) -- KHAC voi
    /// <c>LedgerSystemIdempotencyTests.PostFnbSale_CalledTwiceWithSameOrderId_PostsDuplicateLedgerEntries_BUG001</c>
    /// (dung fake <c>InMemoryLedgerStore</c>, KHONG enforce UNIQUE, nen van tai hien dung BUG-001):
    /// o day dung <c>PostgresLedgerStore</c> THUC, dua vao UNIQUE (company_id, day_index,
    /// idempotency_key) cua migration 0002 (<c>uq_ledger_idem</c>) -- lan goi lai PHAI bi Postgres
    /// CHAN THUC SU (SqlState 23505), va SELECT COUNT(*) tu Postgres (khong chi kiem tra trong-RAM
    /// nhu truoc) xac nhan CHI co 1 bo journal_entry duoc ghi.
    /// </summary>
    [Fact]
    public async Task PostFnbSale_CalledTwiceWithSameOrderId_RealPostgresRejectsSecondCall_OnlyOneSetOfJournalEntriesPersisted()
    {
        int companyId = NextTestCompanyId();
        var calculator = new MarginBasedCalculator();
        var store = new PostgresLedgerStore(ConnectionString);
        var ledger = new LedgerSystem(calculator, store, companyId);
        var inputs = MarginBasedCalculatorTests.HotPotInputs();
        const string orderId = "HP-IDEM-E2E-001";
        const int tick = 300; // CUNG tick cho ca 2 lan goi -- gia lap client retry THUC (mat ket noi
                               // request/response, goi lai y nguyen).

        // ----- Lan goi 1: THANH CONG, ghi dung 2 but toan (Sale, Cogs -- HotPot DineIn khong bao bi) -----
        var firstCallEntries = await ledger.PostFnbSale(tick, orderId, OrderChannel.DineIn, inputs);
        Assert.Equal(2, firstCallEntries.Count);

        // ----- Lan goi 2: CUNG orderId -- PHAI bi Postgres CHAN THUC SU boi UNIQUE idempotency_key,
        // KHONG duoc am tham nuot loi (yeu cau ban giao muc 3) -- exception noi tu AppendAsync len
        // thang den day, KHONG bi LedgerSystem/PostgresLedgerStore catch. -----
        var ex = await Assert.ThrowsAsync<PostgresException>(
            () => ledger.PostFnbSale(tick, orderId, OrderChannel.DineIn, inputs));

        Assert.Equal("23505", ex.SqlState); // 23505 = unique_violation

        // ----- Xac nhan THUC SU bang SELECT COUNT tu Postgres (khong chi doc _entries trong-RAM) -----
        await using var conn = new NpgsqlConnection(ConnectionString);
        await conn.OpenAsync();

        await using (var cmd = new NpgsqlCommand(
            "SELECT COUNT(*) FROM journal_entry WHERE company_id = $1;", conn))
        {
            cmd.Parameters.AddWithValue(companyId);
            // CHI 2 (tu lan goi 1) -- KHONG phai 4 -- lan goi 2 khong ghi them bat ky journal_entry
            // nao vi but toan "Sale" (ghi dau tien trong PostFnbSale) da bi chan truoc ca khi kip
            // thu insert journal_entry (UNIQUE vi pham ngay o buoc insert ledger_event).
            Assert.Equal(2L, (long)(await cmd.ExecuteScalarAsync())!);
        }

        await using (var cmd = new NpgsqlCommand(
            "SELECT COUNT(*) FROM ledger_event WHERE company_id = $1;", conn))
        {
            cmd.Parameters.AddWithValue(companyId);
            Assert.Equal(2L, (long)(await cmd.ExecuteScalarAsync())!);
        }

        // Ledger trong-RAM cua chinh instance LedgerSystem nay cung CHI co 2 entries (lan goi 2 that
        // bai truoc khi PostInternal them entry vao _entries -- xem XML doc LedgerSystem.PostInternal).
        Assert.Equal(2, ledger.Entries.Count);
    }

    /// <summary>
    /// TAM tat 3 trigger <c>reject_mutation()</c> (DEC-094), DELETE sach du lieu cua
    /// <paramref name="companyId"/> (journal_line -&gt; journal_entry -&gt; ledger_event, dung thu
    /// tu nguoc FK de khong vi pham), roi bat lai trigger -- tat ca trong CUNG 1 giao dich (DDL
    /// transactional tren Postgres) de an toan rollback neu co loi giua chung. CHI dung cho DON DEP
    /// DU LIEU TEST (xem XML doc class) -- KHONG BAO GIO ap dung cach nay cho du lieu san xuat.
    /// </summary>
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

    /// <summary>Chuyen ket qua <c>ExecuteScalarAsync</c> ve long an toan -- <c>COUNT(*)</c> tra ve
    /// bigint (boxed long) nhung <c>SUM(bigint_column)</c> tra ve NUMERIC (boxed decimal) tren
    /// Postgres/Npgsql, ep (long) truc tiep tren object boxed decimal se nem InvalidCastException.</summary>
    private static long ToInt64(object? scalar) => scalar switch
    {
        null or DBNull => 0L,
        long l => l,
        decimal d => (long)d,
        _ => Convert.ToInt64(scalar),
    };
}
