using CapitalPulse.Presentation.Shared;
using CapitalPulse.Sim.Application.Ledger;
using CapitalPulse.Sim.Application.Simulation;
using CapitalPulse.Sim.Application.Street;
using CapitalPulse.Sim.Domain.Economics;
using CapitalPulse.Sim.Domain.Fnb;
using CapitalPulse.Sim.Domain.Ordering;
using CapitalPulse.Sim.Domain.Simulation;
using CapitalPulse.Sim.Domain.Street;
using CapitalPulse.Sim.Infrastructure.Persistence;
using CapitalPulse.Sim.Tests.Support;
using Npgsql;
using Xunit.Abstractions;
using C = CapitalPulse.Sim.Domain.Street.StreetEventCodes;

namespace CapitalPulse.Infrastructure.Tests;

/// <summary>
/// [VS1.6] Tieu chi (1) + (3) cua hang VS1.6 (04 Sec 20.13) tren <b>Postgres that</b>: 1 ngay pho Beverage (che do D) -&gt; <see cref="StreetPosAdapter"/> -&gt; <see cref="LedgerOutboxRouter"/> -&gt; <see cref="PostgresLedgerStore"/>;
/// <see cref="DailyChannelReportReader"/> (doc lai TU Postgres) cho so don, doanh thu va CM theo kenh <b>khop tung dong</b> voi su kien Sim + gia khoa (A-1/A-2/T4). Chay lai cung ngay va flush lan 2 =&gt; 0 but toan them
/// (UNIQUE idempotency, DEC-095). Company id trong dai test rieng (960_7xx), don dep sau test; KHONG dung du lieu demo (920_00x).
/// </summary>
public sealed class StreetLedgerPostgresVs16Tests(ITestOutputHelper output) : IAsyncLifetime
{
    private static string ConnectionString => EnvLocalLoader.GetConnectionString();
    private readonly List<int> _companies = [];
    private static int s_next = 960_700;

    public Task InitializeAsync() => new PostgresMigrationRunner(ConnectionString).ApplyPendingMigrationsAsync(PostgresMigrationRunner.ResolveMigrationsDirectory());

    public async Task DisposeAsync()
    {
        foreach (int c in _companies) await CleanUpAsync(c);
    }

    private static (List<PendingFnbSale> Sales, Dictionary<uint, PaymentMethod> Methods) RunDay(int companyId)
    {
        var layout = StreetRig.Layout();
        var outbox = new LedgerOutbox();
        var pos = new StreetPosAdapter(FixedStorefrontMenu.ForAll(layout, companyId, StorefrontCostSheet.BeverageFixture), outbox);
        var p = StreetParamsFactory.ForFormat(FnbFormat.Beverage) with { DemandMode = DemandMode.D, ServiceModel = ServiceTimeModel.Erlang4 };
        var engine = new StreetEngine(layout, p, new HourlyFixtureChoice(), pos);
        var kernel = new SimulationKernel([new TimeSystem(), engine], initialState: WorldState.CreateSeeded(11, 0), ledgerOutbox: outbox, street: engine.CreateState());
        var methods = new Dictionary<uint, PaymentMethod>();
        for (int t = 0; t < 1440; t++)
        {
            kernel.AdvanceTick();
            foreach (var e in kernel.LastTickEvents) if (e.Code == C.PaymentCompleted) methods[e.AgentId] = (PaymentMethod)e.Arg1;
        }
        return ([.. outbox.DrainAll()], methods);
    }

    [Fact]
    public async Task StreetDay_FlushToPostgres_DailyChannelReport_EqualsSimEventsAndLockedPrices_ReplayAddsZeroEntries()
    {
        int company = Interlocked.Increment(ref s_next);
        _companies.Add(company);
        var (sales, methods) = RunDay(company);
        Assert.True(sales.Count > 100);

        var ledger = new LedgerSystem(new MarginBasedCalculator(), new PostgresLedgerStore(ConnectionString), company);
        var ob = new LedgerOutbox();
        foreach (var s in sales) ob.Enqueue(s, DemandSourceMode.Simulated);
        var res = await LedgerOutboxRouter.FlushByCompanyAsync(ob, [ledger]);
        Assert.Empty(res.Failed);
        int entries = ledger.Entries.Count;

        var rows = await DailyChannelReportReader.ReadAsync(ConnectionString, company, 0, CancellationToken.None);
        var calc = new MarginBasedCalculator();
        foreach (var ch in new[] { OrderChannel.DineIn, OrderChannel.Takeaway })
        {
            var mine = sales.Where(s => s.Channel == ch).ToList();
            var row = Assert.Single(rows, r => r.Channel == ch);
            long revenue = mine.Sum(s => s.Inputs.Price.MinorUnits);
            long cm = mine.Sum(s => calc.ComputeContributionMargin(s.Inputs, ch).MinorUnits);
            output.WriteLine($"{ch}: Postgres {row.OrderCount} don / DT {row.RevenueVnd:N0} / CM {row.ContributionMarginVnd:N0}; Sim {mine.Count} don / {revenue:N0} / {cm:N0}");
            Assert.Equal(mine.Count, row.OrderCount);              // A-1
            Assert.Equal(revenue, row.RevenueVnd);                 // A-2: tong gia khoa = doanh thu so sach (tu Postgres)
            Assert.Equal(cm, row.ContributionMarginVnd);           // T4 tong: CM Postgres = tong calculator tung don (0 d)
        }
        Assert.Equal(2, rows.Count);
        Assert.Equal(sales.Count, methods.Count);

        // (3) chay lai cung ngay (khoi phuc/replay) + flush lan 2 => UNIQUE idempotency chan het, 0 but toan them
        var (again, _) = RunDay(company);
        Assert.Equal(sales.Select(s => s.OrderId), again.Select(s => s.OrderId));
        var ledger2 = new LedgerSystem(new MarginBasedCalculator(), new PostgresLedgerStore(ConnectionString), company);
        var ob2 = new LedgerOutbox();
        foreach (var s in again) ob2.Enqueue(s, DemandSourceMode.Simulated);
        var res2 = await LedgerOutboxRouter.FlushByCompanyAsync(ob2, [ledger2]);
        Assert.Empty(res2.Succeeded);
        Assert.Equal(again.Count, res2.Failed.Count);

        await using var conn = new NpgsqlConnection(ConnectionString);
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand("SELECT COUNT(*), COALESCE(SUM(jl.debit_vnd),0) - COALESCE(SUM(jl.credit_vnd),0) FROM journal_entry je JOIN journal_line jl ON jl.entry_id = je.entry_id WHERE je.company_id = $1;", conn);
        cmd.Parameters.AddWithValue(company);
        await using var rd = await cmd.ExecuteReaderAsync();
        Assert.True(await rd.ReadAsync());
        long lines = rd.GetInt64(0);
        Assert.Equal(0L, rd.GetInt64(1));                           // V-05 tren toan bo so cua company
        await rd.CloseAsync();
        await using var cmd2 = new NpgsqlCommand("SELECT COUNT(*) FROM journal_entry WHERE company_id = $1;", conn);
        cmd2.Parameters.AddWithValue(company);
        Assert.Equal((long)entries, (long)(await cmd2.ExecuteScalarAsync())!);
        output.WriteLine($"{sales.Count} don, {entries} but toan, {lines} dong; flush lan 2: {res2.Failed.Count} bi chan, 0 them");
    }

    private static async Task CleanUpAsync(int companyId)
    {
        await using var conn = new NpgsqlConnection(ConnectionString);
        await conn.OpenAsync();
        await using var tx = await conn.BeginTransactionAsync();
        try
        {
            foreach (string sql in new[]
            {
                "ALTER TABLE journal_line DISABLE TRIGGER trg_journal_line_no_mutation;",
                "ALTER TABLE journal_entry DISABLE TRIGGER trg_journal_entry_no_mutation;",
                "ALTER TABLE ledger_event DISABLE TRIGGER trg_ledger_event_no_mutation;",
            }) await Exec(conn, tx, sql, null);
            await Exec(conn, tx, "DELETE FROM journal_line WHERE entry_id IN (SELECT entry_id FROM journal_entry WHERE company_id = $1);", companyId);
            await Exec(conn, tx, "DELETE FROM journal_entry WHERE company_id = $1;", companyId);
            await Exec(conn, tx, "DELETE FROM ledger_event WHERE company_id = $1;", companyId);
            foreach (string sql in new[]
            {
                "ALTER TABLE journal_line ENABLE TRIGGER trg_journal_line_no_mutation;",
                "ALTER TABLE journal_entry ENABLE TRIGGER trg_journal_entry_no_mutation;",
                "ALTER TABLE ledger_event ENABLE TRIGGER trg_ledger_event_no_mutation;",
            }) await Exec(conn, tx, sql, null);
            await tx.CommitAsync();
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    private static async Task Exec(NpgsqlConnection conn, NpgsqlTransaction tx, string sql, object? p)
    {
        await using var cmd = new NpgsqlCommand(sql, conn, tx);
        if (p is not null) cmd.Parameters.AddWithValue(p);
        await cmd.ExecuteNonQueryAsync();
    }
}
