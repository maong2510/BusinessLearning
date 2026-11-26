using CapitalPulse.Sim.Application.Ledger;
using CapitalPulse.Sim.Application.Simulation;
using CapitalPulse.Sim.Application.Street;
using CapitalPulse.Sim.Domain.Fnb;
using CapitalPulse.Sim.Domain.Simulation;
using CapitalPulse.Sim.Domain.Street;
using CapitalPulse.Sim.Tests.Support;
using Xunit.Abstractions;
using C = CapitalPulse.Sim.Domain.Street.StreetEventCodes;

namespace CapitalPulse.Sim.Tests.Application.Street;

/// <summary>
/// <b>VS1.6B -- luat PRC-1 "kiem gia tai quay"</b> (Eco 01 Sec 18.12.1-18.12.5, oracle 18.12.9 T-P1..T-P5; dong BUG-025 cua <c>src/TEST_REPORT_VS1_6.md</c>):
/// tai <c>OrderPlaced</c> doc gia hien hanh MOT lan; gia &gt; <c>BudgetMinor</c> =&gt; <c>BalkedInQueue{PriceTooHigh}</c>, khong ve, khong but toan, KHONG vao W_10.
/// Ngan sach <c>B_i</c> va gia khoa doc tu <see cref="StreetState"/> sau moi tick (khong goi lai logic engine); gia hieu luc moi tick = <c>ListedPriceMinor</c> sau tick do.
/// </summary>
public class StreetPriceRulePrc1Tests(ITestOutputHelper output)
{
    private static readonly StreetLayout Layout = StreetRig.Layout();

    private sealed class Obs
    {
        public required SimulationKernel Kernel { get; init; }
        public required LedgerOutbox Outbox { get; init; }
        public List<(long Tick, SimEvent Event)> Events { get; } = [];
        public List<PendingFnbSale> Sales { get; } = [];
        public List<ulong> StateHashes { get; } = [];
        public Dictionary<uint, long> Budget { get; } = [];
        public Dictionary<uint, long> Locked { get; } = [];
        /// <summary>Gia niem yet hieu luc theo (tick, chi so quan).</summary>
        public Dictionary<long, long[]> ListedAt { get; } = [];
        public uint TicketsBefore { get; set; }
    }

    private static Obs Create(StreetParams p, ICustomerChoiceModel choice, ulong seed, long startTick, int companyId)
    {
        var outbox = new LedgerOutbox();
        var pos = new StreetPosAdapter(FixedStorefrontMenu.ForAll(Layout, companyId, StorefrontCostSheet.BeverageFixture), outbox);
        var engine = new StreetEngine(Layout, p, choice, pos);
        var kernel = new SimulationKernel([new TimeSystem(), engine], initialState: WorldState.CreateSeeded(seed, startTick), ledgerOutbox: outbox, street: engine.CreateState());
        return new Obs { Kernel = kernel, Outbox = outbox, TicketsBefore = kernel.CurrentState.NextTicketId };
    }

    private static Obs Run(Obs o, long lastTick, Action<Obs, long>? before = null)
    {
        var st = o.Kernel.Street!;
        for (long t = o.Kernel.CurrentState.Tick + 1; t <= lastTick; t++)
        {
            before?.Invoke(o, t);
            var s = o.Kernel.AdvanceTick();
            o.StateHashes.Add(s.StateHash);
            foreach (var e in o.Kernel.LastTickEvents) o.Events.Add((s.Tick, e));
            o.Sales.AddRange(o.Outbox.DrainAll());
            o.ListedAt[s.Tick] = (long[])st.ListedPriceMinor.Clone();
            for (int i = 0; i < st.Capacity; i++)
            {
                if (st.State[i] == 0) continue;
                o.Budget[st.AgentId[i]] = st.BudgetMinor[i];
                if (st.HasFlag(i, AgentFlags.PriceLocked)) o.Locked[st.AgentId[i]] = st.PriceMinor[i];
            }
            StreetInvariants.Check(st, checked((int)((s.Tick + 1) * 60)));
        }
        return o;
    }

    private static int StoreIdx(long sf) { for (int i = 0; i < Layout.Storefronts.Count; i++) if (Layout.Storefronts[i].Id == sf) return i; throw new InvalidOperationException($"sf {sf}"); }
    private static uint AgentOf(PendingFnbSale s) => uint.Parse(s.OrderId.Split('-')[2], System.Globalization.CultureInfo.InvariantCulture);
    private static bool IsPriceBalk(SimEvent e) => e.Code == C.BalkedInQueue && e.Arg1 == (long)ReasonCode.PriceTooHigh;

    private static readonly long[] Prices = [45_000, 50_000, 55_000, 60_000, 75_000, 100_000, 100_500, 10_000_000, 50_000];

    /// <summary>Kiem T-P1 tren mot lan chay; tra (so don, so roi vi gia).</summary>
    private static (int Placed, int PriceBalks) AssertTP1(Obs o)
    {
        var st = o.Kernel.Street!;
        int placed = 0, balks = 0;
        var placedAgents = new HashSet<uint>();
        foreach (var (tick, e) in o.Events)
        {
            if (e.Code == C.OrderPlaced)
            {
                placed++; placedAgents.Add(e.AgentId);
                long listed = o.ListedAt[tick][StoreIdx(e.Arg0)];
                Assert.True(o.Locked.ContainsKey(e.AgentId) && o.Budget.ContainsKey(e.AgentId), $"agent {e.AgentId}: thieu quan sat");
                Assert.Equal(listed, o.Locked[e.AgentId]);                          // PriceMinor = gia hieu luc tai tick OrderPlaced
                Assert.True(o.Locked[e.AgentId] <= o.Budget[e.AgentId], $"agent {e.AgentId}: gia khoa {o.Locked[e.AgentId]} > ngan sach {o.Budget[e.AgentId]}");
            }
            else if (IsPriceBalk(e))
            {
                balks++;
                Assert.True(o.ListedAt[tick][StoreIdx(e.Arg0)] > o.Budget[e.AgentId], $"agent {e.AgentId}: roi vi gia nhung gia {o.ListedAt[tick][StoreIdx(e.Arg0)]} <= ngan sach {o.Budget[e.AgentId]}");
            }
        }
        // khach roi vi gia: dung 1 su kien, khong OrderPlaced/PrepStarted/ve/don so sach
        var balkers = o.Events.Where(x => IsPriceBalk(x.Event)).Select(x => x.Event.AgentId).ToList();
        Assert.Equal(balkers.Count, balkers.Distinct().Count());
        var sold = o.Sales.Select(AgentOf).ToHashSet();
        foreach (var a in balkers)
        {
            Assert.DoesNotContain(a, placedAgents);
            Assert.DoesNotContain(o.Events, x => x.Event.AgentId == a && x.Event.Code == C.PrepStarted);
            Assert.DoesNotContain(a, sold);
            Assert.False(o.Locked.ContainsKey(a));
        }
        Assert.Equal((uint)placed, o.Kernel.CurrentState.NextTicketId - o.TicketsBefore);     // khong TicketId nao cho khach roi vi gia
        foreach (var s in o.Sales)                                                            // PendingFnbSale: gia = gia khoa <= B_i
        {
            Assert.Equal(o.Locked[AgentOf(s)], s.Inputs.Price.MinorUnits);
            Assert.True(s.Inputs.Price.MinorUnits <= o.Budget[AgentOf(s)]);
        }
        // Eco 18.12.4 (C-86): W_10 chi dem luot bo vi CHO -- WalkoutTotal (don dieu) = so su kien bo ve KHONG gom PriceTooHigh
        long walk = o.Events.Count(x => StreetIncidentTests.IsInc01Walkout(x.Event));
        Assert.Equal(walk, st.WalkoutTotal.Sum(x => (long)x));
        return (placed, balks);
    }

    // =====================================================================================================================
    [Theory]
    [InlineData(DemandMode.D, 1UL)]
    [InlineData(DemandMode.D, 5UL)]
    [InlineData(DemandMode.S, 7UL)]
    [InlineData(DemandMode.S, 130UL)]
    public void TP1_EveryOrder_PriceLeqBudget_AndEqualsListedAtOrderPlaced_PriceBalksHaveNoTicketNoLedger_NotInW10(DemandMode mode, ulong seed)
    {
        var p = StreetParamsFactory.ForFormat(FnbFormat.Beverage) with { DemandMode = mode, DayFactorBps = 12_200 };
        ushort sf = Layout.Storefronts[0].Id;
        var o = Run(Create(p, new HourlyFixtureChoice(), seed, 0, 960_611), 1440, (r, t) =>
        {
            if (t % 3 != 0) return;   // doi gia moi 3 tick: nhieu khach vao quan o gia nay va toi quay o gia khac
            Assert.Equal(PriceChangeResult.Accepted, r.Kernel.SubmitPriceChange(sf, Prices[(int)((t / 3 + (long)seed) % Prices.Length)], Layout));
        });
        var (placed, balks) = AssertTP1(o);
        output.WriteLine($"T-P1 {mode} hat {seed}: {placed} don, {balks} khach roi quay vi gia, {o.Sales.Count} don so sach; 0 vi pham");
        Assert.True(placed > 50 && balks > 5, "phep kiem phai khong rong");
    }

    // =====================================================================================================================
    /// <summary>
    /// <b>T-P2</b> -- tai hien BUG-025: F2 hat 130, cong ty 960941, <c>Inc01Scenario.DefaultParams</c>; gia 10.000.000 gui khi dang o tick 947 (hieu luc 948), giu 20 tick (948..967), ve 50.000 tu 968.
    /// Truoc sua: 3 don 10 trieu, doanh thu 31.350.000. Sau sua: 0 don &gt; 100.000; doanh thu = 50.000 x N_paid; khach toi quay trong 20 tick deu roi PriceTooHigh.
    /// </summary>
    [Fact]
    public void TP2_Bug025Repro_TenMillionFor20Ticks_NoOrderAbove100k_RevenueIs50kTimesPaid()
    {
        ushort sf = Layout.Storefronts[0].Id;
        Obs RunOnce() => Run(Create(Inc01Scenario.DefaultParams(), Inc01Scenario.DefaultChoice(), Inc01Scenario.DefaultWorldSeed, Inc01Scenario.StartTick - 1, 960_941), Inc01Scenario.ReplayLastTick, (r, t) =>
        {
            if (t == 948) Assert.Equal(PriceChangeResult.Accepted, r.Kernel.SubmitPriceChange(sf, 10_000_000, Layout));
            if (t == 968) Assert.Equal(PriceChangeResult.Accepted, r.Kernel.SubmitPriceChange(sf, 50_000, Layout));
        });
        var o = RunOnce();
        Assert.Equal(10_000_000, o.ListedAt[948][0]); Assert.Equal(10_000_000, o.ListedAt[967][0]); Assert.Equal(50_000, o.ListedAt[968][0]);
        AssertTP1(o);
        Assert.DoesNotContain(o.Sales, s => s.Inputs.Price.MinorUnits > 100_000);
        long revenue = o.Sales.Sum(s => s.Inputs.Price.MinorUnits);
        Assert.Equal(50_000L * o.Sales.Count, revenue);
        Assert.DoesNotContain(o.Events, x => x.Event.Code == C.OrderPlaced && x.Tick is >= 948 and <= 967);   // moi khach toi quay trong 20 tick deu roi
        int priceBalks = o.Events.Count(x => IsPriceBalk(x.Event) && x.Tick is >= 948 and <= 967);
        Assert.True(priceBalks >= 1);
        Assert.Equal(priceBalks, o.Events.Count(x => IsPriceBalk(x.Event)));                                  // ngoai 20 tick gia 50.000 = min B_i => khong ai roi vi gia
        output.WriteLine($"T-P2: N_paid = {o.Sales.Count} (Eco uoc ~27), doanh thu {revenue:N0} d, {priceBalks} khach roi quay vi gia trong 948..967");
        var again = RunOnce();                                                                                  // tat dinh
        Assert.Equal(o.StateHashes, again.StateHashes);
        Assert.Equal(o.Sales.Select(s => (s.OrderId, s.Tick, s.Inputs.Price.MinorUnits)), again.Sales.Select(s => (s.OrderId, s.Tick, s.Inputs.Price.MinorUnits)));
    }

    // =====================================================================================================================
    /// <summary>
    /// <b>T-P3</b> (Eco 18.12.4): hang &gt;= 3 nguoi, KHONG co luot bo vi cho trong 10 phut truoc va trong cua so quan sat; dat gia 10.000.000 =&gt; &gt;= 3 khach roi quay vi gia trong 10 phut
    /// ma KHONG <c>IncidentStarted</c>, <c>WalkoutTotal</c> khong tang. Diem dat gia duoc chon tat dinh (quet hat/tick, in ra). Dot bien "dem PriceTooHigh" =&gt; IncidentStarted =&gt; do.
    /// </summary>
    [Fact]
    public void TP3_PriceBalks_DoNotCountTowardW10_NoIncidentFromPriceAlone()
    {
        ushort sf = Layout.Storefronts[0].Id;
        foreach (ulong seed in new ulong[] { 130, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20 })
        {
            var p = Inc01Scenario.DefaultParams();
            var baseRun = Run(Create(p, Inc01Scenario.DefaultChoice(), seed, Inc01Scenario.StartTick - 1, 960_612), Inc01Scenario.EndTick);
            long firstInc = baseRun.Events.Where(x => x.Event.Code == C.IncidentStarted).Select(x => x.Tick).DefaultIfEmpty(long.MaxValue).Min();
            var queueAt = new Dictionary<long, int>();
            var qr = Create(p, Inc01Scenario.DefaultChoice(), seed, Inc01Scenario.StartTick - 1, 960_612);
            for (long t = Inc01Scenario.StartTick; t < Math.Min(firstInc, Inc01Scenario.EndTick); t++) { qr.Kernel.AdvanceTick(); queueAt[t] = qr.Kernel.Street!.VisibleQueueLen(0); }
            foreach (long t0 in queueAt.Where(kv => kv.Value >= 3).Select(kv => kv.Key + 1).Order())
            {
                var o = Run(Create(p, Inc01Scenario.DefaultChoice(), seed, Inc01Scenario.StartTick - 1, 960_612), t0 + 15, (r, t) =>
                {
                    if (t == t0) Assert.Equal(PriceChangeResult.Accepted, r.Kernel.SubmitPriceChange(sf, 10_000_000, Layout));
                });
                int priceBalks = o.Events.Count(x => IsPriceBalk(x.Event) && x.Tick < t0 + 10);
                bool quietWaits = !o.Events.Any(x => StreetIncidentTests.IsInc01Walkout(x.Event) && x.Tick >= t0 - 10);
                bool noPriorIncident = !o.Events.Any(x => x.Event.Code == C.IncidentStarted && x.Tick < t0);
                if (priceBalks < 3 || !quietWaits || !noPriorIncident) continue;
                // da chon duoc diem kiem
                Assert.DoesNotContain(o.Events, x => x.Event.Code == C.IncidentStarted);
                long walk = o.Events.Count(x => StreetIncidentTests.IsInc01Walkout(x.Event));
                Assert.Equal(walk, o.Kernel.Street!.WalkoutTotal[0]);
                output.WriteLine($"T-P3: hat {seed}, hang {queueAt[t0 - 1]} nguoi o tick {t0 - 1}, gia 10.000.000 tu tick {t0}: {priceBalks} khach roi vi gia trong 10 tick, 0 luot bo vi cho, 0 IncidentStarted, WalkoutTotal = {walk}");
                return;
            }
        }
        Assert.Fail("khong tim duoc diem kiem T-P3 (hang >= 3, >= 3 roi vi gia, khong bo vi cho) trong cac hat da quet");
    }

    // =====================================================================================================================
    /// <summary>
    /// <b>T-P4</b> (Eco 18.12.3 vi du 2): gia doi 50.000 &lt;-&gt; 55.000 moi 10 tick suot ngay. Tung khach toi quay khi gia 55.000: roi &lt;=&gt; B_i &lt; 55.000 (&lt;=&gt; f_i &lt;= 10.999); dat don =&gt; B_i &gt;= 55.000.
    /// Gop: trong cac khach VAO QUAN luc gia 50.000 va toi quay luc gia 55.000, ty le roi ~ 1.000/10.001 = 9,999% (+-3 sigma).
    /// </summary>
    [Fact]
    public void TP4_TenPercentRise_EachCustomerLeavesIffBudgetBelow55k_AggregateNear9999Bps()
    {
        ushort sf = Layout.Storefronts[0].Id;
        const int days = 96;
        var parts = new (long Arrivals, long Balks)[days];
        Parallel.For(0, days, d =>
        {
            var p = StreetParamsFactory.ForFormat(FnbFormat.Beverage) with { DemandMode = d % 2 == 0 ? DemandMode.D : DemandMode.S, DayFactorBps = 12_200 };
            var o = Run(Create(p, new HourlyFixtureChoice(), (ulong)(4_000 + d), 0, 960_613), 1440, (r, t) =>
            {
                if (t % 10 == 0) Assert.Equal(PriceChangeResult.Accepted, r.Kernel.SubmitPriceChange(sf, (t / 10) % 2 == 0 ? 50_000 : 55_000, Layout));
            });
            AssertTP1(o);
            var enteredAt = o.Events.Where(x => x.Event.Code == C.StoreDecision && x.Event.Arg1 == 1).ToDictionary(x => x.Event.AgentId, x => x.Tick);
            long arrivals = 0, balks = 0;
            foreach (var (tick, e) in o.Events)
            {
                bool placed = e.Code == C.OrderPlaced, priceBalk = IsPriceBalk(e);
                if (!placed && !priceBalk) continue;
                if (o.ListedAt[tick][0] != 55_000) { Assert.False(priceBalk); continue; }                   // 50.000 = min B_i => khong ai roi
                long b = o.Budget[e.AgentId];
                if (priceBalk) Assert.True(b < 55_000, $"roi nhung B = {b}"); else Assert.True(b >= 55_000, $"dat don 55.000 nhung B = {b}");
                if (o.ListedAt[enteredAt[e.AgentId]][0] != 50_000) continue;
                arrivals++; if (priceBalk) balks++;
            }
            parts[d] = (arrivals, balks);
        });
        long m = parts.Sum(x => x.Arrivals), k = parts.Sum(x => x.Balks);
        double rate = k / (double)m, pp = 1_000.0 / 10_001.0, tol = 3 * Math.Sqrt(pp * (1 - pp) / m);
        output.WriteLine($"T-P4: {m} khach vao luc 50.000 toi quay luc 55.000, {k} roi = {rate:P3} (ky vong {pp:P3} +- {tol:P3})");
        Assert.True(m >= 300, $"M = {m} qua it");
        Assert.InRange(rate, pp - tol, pp + tol);
    }
}
