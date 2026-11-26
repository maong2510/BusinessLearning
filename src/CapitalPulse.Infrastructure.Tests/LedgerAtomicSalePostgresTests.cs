using CapitalPulse.Presentation.Shared;
using CapitalPulse.Sim.Application.Ledger;
using CapitalPulse.Sim.Application.Street;
using CapitalPulse.Sim.Domain.Economics;
using CapitalPulse.Sim.Domain.Ledger;
using CapitalPulse.Sim.Domain.Ordering;
using CapitalPulse.Sim.Domain.Primitives;
using CapitalPulse.Sim.Domain.Street;
using CapitalPulse.Sim.Infrastructure.Persistence;
using CapitalPulse.Sim.Tests.Support;
using Npgsql;
using Xunit.Abstractions;

namespace CapitalPulse.Infrastructure.Tests;

/// <summary>
/// <b>[VS1.6B] BUG-026</b> (<c>src/TEST_REPORT_VS1_6.md</c>): truoc sua, <c>PostFnbSale</c> ghi 2-3 but toan bang 2-3 giao dich rieng; loi sau Sale =&gt; Sale da COMMIT,
/// flush lai bi 23505 o Sale nen Cogs/Packaging KHONG BAO GIO duoc ghi (CM khai cao 21.040 d/don mang di). Nay: 1 don = 1 lo nguyen tu (<see cref="ILedgerStore.AppendBatchAsync"/>).
/// Tat ca tren <b>Postgres that</b>, company trong dai test rieng 960_98x (khong dung demo 920_001/920_002), don dep sau test.
/// </summary>
public sealed class LedgerAtomicSalePostgresTests(ITestOutputHelper output) : IAsyncLifetime
{
    private static string ConnectionString => EnvLocalLoader.GetConnectionString();
    private readonly List<int> _companies = [];
    private static int s_next = 960_980;
    private const AccountCode InvalidAccount = (AccountCode)999_999;   // khong co trong bang tai khoan (FK 23503)

    public Task InitializeAsync() => new PostgresMigrationRunner(ConnectionString).ApplyPendingMigrationsAsync(PostgresMigrationRunner.ResolveMigrationsDirectory());

    public async Task DisposeAsync()
    {
        foreach (int c in _companies) await CleanUpAsync(c);
    }

    /// <summary>Xoa du lieu cua 1 company test (tat tam trigger append-only trong CUNG giao dich) -- giong <c>StreetLedgerPostgresVs16Tests</c>.</summary>
    private static async Task CleanUpAsync(int companyId)
    {
        await using var conn = new NpgsqlConnection(ConnectionString);
        await conn.OpenAsync();
        await using var tx = await conn.BeginTransactionAsync();
        async Task Exec(string sql, bool withCompany)
        {
            await using var cmd = new NpgsqlCommand(sql, conn, tx);
            if (withCompany) cmd.Parameters.AddWithValue(companyId);
            await cmd.ExecuteNonQueryAsync();
        }
        foreach (string t in new[] { "journal_line", "journal_entry", "ledger_event" }) await Exec($"ALTER TABLE {t} DISABLE TRIGGER trg_{t}_no_mutation;", false);
        await Exec("DELETE FROM journal_line WHERE entry_id IN (SELECT entry_id FROM journal_entry WHERE company_id = $1);", true);
        await Exec("DELETE FROM journal_entry WHERE company_id = $1;", true);
        await Exec("DELETE FROM ledger_event WHERE company_id = $1;", true);
        foreach (string t in new[] { "journal_line", "journal_entry", "ledger_event" }) await Exec($"ALTER TABLE {t} ENABLE TRIGGER trg_{t}_no_mutation;", false);
        await tx.CommitAsync();
    }

    private int NewCompany() { int c = Interlocked.Increment(ref s_next); _companies.Add(c); return c; }

    /// <summary>Don mang di Beverage, tien mat, 50.000 (3 but toan: Sale, Cogs, Packaging).</summary>
    private static ChannelCmInputs TakeawayInputs(int company)
    {
        var layout = StreetRig.Layout();
        return FixedStorefrontMenu.ForAll(layout, company, StorefrontCostSheet.BeverageFixture).InputsFor(layout.Storefronts[0].Id, 1, OrderChannel.Takeaway, PaymentMethod.Cash, 50_000, 1);
    }

    /// <summary>Gia lap loi hạ tang O GIUA don: but toan thu 2 tro thanh khong hop le (FK) TRONG CUNG lo => DB tu choi SAU KHI da INSERT Sale trong giao dich.</summary>
    private sealed class FailSecondEntryStore(ILedgerStore inner) : ILedgerStore
    {
        public Task AppendAsync(LedgerEvent ledgerEvent, JournalEntry entry, CancellationToken ct = default) => inner.AppendAsync(ledgerEvent, entry, ct);
        public Task AppendBatchAsync(IReadOnlyList<LedgerAppend> batch, CancellationToken ct = default)
        {
            var b = batch.ToList();
            var e = b[1].Entry;
            var broken = new JournalEntry(e.EntryId, e.Tick, e.Memo, [.. e.Lines.Select((l, i) => i == 0 ? new JournalLine(InvalidAccount, l.Debit, l.Credit) : l)]);
            b[1] = b[1] with { Entry = broken };
            return inner.AppendBatchAsync(b, ct);
        }
    }

    /// <summary>Gia lap mat ACK: giao dich da COMMIT nhung ket noi rot truoc khi caller biet.</summary>
    private sealed class LostAckStore(ILedgerStore inner) : ILedgerStore
    {
        public Task AppendAsync(LedgerEvent ledgerEvent, JournalEntry entry, CancellationToken ct = default) => inner.AppendAsync(ledgerEvent, entry, ct);
        public async Task AppendBatchAsync(IReadOnlyList<LedgerAppend> batch, CancellationToken ct = default)
        {
            await inner.AppendBatchAsync(batch, ct);
            throw new IOException("mat ket noi sau COMMIT (gia lap)");
        }
    }

    private static async Task<(long Events, long Entries, long DebitMinusCredit)> CountAsync(int company)
    {
        await using var conn = new NpgsqlConnection(ConnectionString);
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand(
            """
            SELECT (SELECT COUNT(*) FROM ledger_event WHERE company_id = $1),
                   (SELECT COUNT(*) FROM journal_entry WHERE company_id = $1),
                   (SELECT COALESCE(SUM(jl.debit_vnd - jl.credit_vnd), 0) FROM journal_line jl JOIN journal_entry je ON je.entry_id = jl.entry_id WHERE je.company_id = $1);
            """, conn);
        cmd.Parameters.AddWithValue(company);
        await using var rd = await cmd.ExecuteReaderAsync();
        Assert.True(await rd.ReadAsync());
        return (rd.GetInt64(0), rd.GetInt64(1), rd.GetInt64(2));
    }

    [Fact]
    public async Task FailureAfterSaleInsert_RollsBackWholeOrder_ThenReplay_WritesAllThreeEntries_CmEqualsCalculator()
    {
        int company = NewCompany();
        var inputs = TakeawayInputs(company);
        const string orderId = "1-0-3";
        var pg = new PostgresLedgerStore(ConnectionString);

        // (1) loi o but toan thu 2 (sau khi Sale da INSERT trong giao dich) => 0 dong cua don
        var broken = new LedgerSystem(new MarginBasedCalculator(), new FailSecondEntryStore(pg), company);
        var ex = await Assert.ThrowsAsync<PostgresException>(() => broken.PostFnbSale(600, orderId, OrderChannel.Takeaway, inputs));
        Assert.Equal("23503", ex.SqlState);
        Assert.Equal((0L, 0L, 0L), await CountAsync(company));
        Assert.Empty(broken.Entries);

        // (2) phat lai (flush lai) => ghi DU 3 but toan; CM doc lai tu Postgres = calculator (khong khai cao)
        var ledger = new LedgerSystem(new MarginBasedCalculator(), pg, company);
        var posted = await ledger.PostFnbSale(600, orderId, OrderChannel.Takeaway, inputs);
        Assert.Equal(3, posted.Count);
        Assert.Equal((3L, 3L, 0L), await CountAsync(company));
        var row = Assert.Single(await DailyChannelReportReader.ReadAsync(ConnectionString, company, 0, CancellationToken.None));
        long cm = new MarginBasedCalculator().ComputeContributionMargin(inputs, OrderChannel.Takeaway).MinorUnits;
        Assert.Equal(1, row.OrderCount);
        Assert.Equal(cm, row.ContributionMarginVnd);

        // (3) phat lai lan nua => 23505 o Sale, CA lo rollback => van dung 3 but toan
        var dup = await Assert.ThrowsAsync<PostgresException>(() => new LedgerSystem(new MarginBasedCalculator(), pg, company).PostFnbSale(601, orderId, OrderChannel.Takeaway, inputs));
        Assert.Equal("23505", dup.SqlState);
        Assert.Equal((3L, 3L, 0L), await CountAsync(company));
        output.WriteLine($"BUG-026: loi giua don => 0 but toan; phat lai => 3 but toan, CM {row.ContributionMarginVnd:N0} d = calculator; phat lai lan 2 => 23505, van 3");
    }

    [Fact]
    public async Task LostAckAfterCommit_ReplayBlockedByUnique_OrderStaysComplete()
    {
        int company = NewCompany();
        var inputs = TakeawayInputs(company);
        var pg = new PostgresLedgerStore(ConnectionString);
        var first = new LedgerSystem(new MarginBasedCalculator(), new LostAckStore(pg), company);
        await Assert.ThrowsAsync<IOException>(() => first.PostFnbSale(700, "1-0-9", OrderChannel.Takeaway, inputs));
        Assert.Empty(first.Entries);                                  // caller khong biet da ghi => se phat lai
        Assert.Equal((3L, 3L, 0L), await CountAsync(company));        // nhung DB da co DU don (nguyen tu)
        var dup = await Assert.ThrowsAsync<PostgresException>(() => new LedgerSystem(new MarginBasedCalculator(), pg, company).PostFnbSale(700, "1-0-9", OrderChannel.Takeaway, inputs));
        Assert.Equal("23505", dup.SqlState);
        Assert.Equal((3L, 3L, 0L), await CountAsync(company));
    }

    [Fact]
    public async Task AppendBatch_DirectStoreCall_SecondPairViolatesFk_ZeroRowsForBatch_OtherCompanyRowsUntouched()
    {
        int company = NewCompany();
        var pg = new PostgresLedgerStore(ConnectionString);
        var ok = new LedgerSystem(new MarginBasedCalculator(), pg, company);
        await ok.PostFnbSale(10, "1-0-1", OrderChannel.Takeaway, TakeawayInputs(company));        // don truoc: 3 but toan
        var before = await CountAsync(company);
        static Money Vnd(long v) => Money.Of(v, CurrencyCode.VND);
        var sale = new JournalEntry(1, 11, "x", [JournalLine.Dr(AccountCode.Cash, Vnd(50_000)), JournalLine.Cr(AccountCode.RevenueTakeaway, Vnd(50_000))]);
        var bad = new JournalEntry(2, 11, "y", [JournalLine.Dr(InvalidAccount, Vnd(16_000)), JournalLine.Cr(AccountCode.InventoryRaw, Vnd(16_000))]);
        var batch = new List<LedgerAppend>
        {
            new(new LedgerEvent(company, 11, 0, "FnbSaleRevenue", "{}", "1-0-2:Sale"), sale),
            new(new LedgerEvent(company, 11, 0, "FnbSaleCogs", "{}", "1-0-2:Cogs"), bad),
        };
        var ex = await Assert.ThrowsAsync<PostgresException>(() => pg.AppendBatchAsync(batch));
        Assert.Equal("23503", ex.SqlState);
        Assert.Equal(before, await CountAsync(company));
        Assert.Equal((3L, 3L, 0L), before);
    }
}
