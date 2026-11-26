using CapitalPulse.Sim.Application.Ledger;
using CapitalPulse.Sim.Application.Simulation;
using CapitalPulse.Sim.Application.Street;
using CapitalPulse.Sim.Domain.Economics;
using CapitalPulse.Sim.Domain.Fnb;
using CapitalPulse.Sim.Domain.Ledger;
using CapitalPulse.Sim.Domain.Ordering;
using CapitalPulse.Sim.Domain.Primitives;
using CapitalPulse.Sim.Domain.Simulation;
using CapitalPulse.Sim.Domain.Street;
using CapitalPulse.Sim.Tests.Application.Ledger;
using CapitalPulse.Sim.Tests.Support;
using Xunit.Abstractions;
using C = CapitalPulse.Sim.Domain.Street.StreetEventCodes;

namespace CapitalPulse.Sim.Tests.Application.Street;

/// <summary>
/// <b>VS1.6</b> (04 Sec 20.13 hang VS1.6, Sec 20.5.1 tang A, Sec 20.6; Eco 18.3.4-18.3.5, 18.5.4 T3/T4): thanh toan tren pho =&gt; Ledger qua <see cref="StreetPosAdapter"/>.
/// <list type="bullet">
/// <item><b>T4 / A-3</b>: CM tu so cua MOI don = <see cref="MarginBasedCalculator"/> (0 d) VA = bang tinh tay doc lap theo (kenh, phuong thuc) -- khong goi lai code engine.</item>
/// <item><b>A-1/A-2/A-4</b>: so don theo kenh, tong doanh thu = tong gia khoa, moi OrderPlaced co dung 1 PaymentCompleted/1 don so sach.</item>
/// <item><b>T3</b>: ty trong kenh (tau = 0,30) va phuong thuc (45/44/11, QR/the 80/20) o che do D lech &lt; 1 khach (QuotaAllocator).</item>
/// <item><b>BR-055</b>: gia khoa luc OrderPlaced -- doi gia giua chung khong doi don da dat; validate V-01.</item>
/// <item>Guard <c>DemandSourceMode</c> (TC-VS1-LED-2), flush theo company, idempotency khi chay lai (DEC-095), adapter khong doi hash.</item>
/// </list>
/// Fixture: Beverage (Eco 18.8.7) -- p = 50.000; c_ing 16.000, psi 650 bp, c_pack takeaway 2.000 ([VS1.6B] Eco 18.12.7; VS1.6: 4.000), mu QR 110 / the 210 bp (<see cref="StorefrontCostSheet.BeverageFixture"/>).
/// </summary>
public class StreetLedgerVs16Tests(ITestOutputHelper output)
{
    private static readonly StreetLayout Layout = StreetRig.Layout();
    private const int Company = 960_601;   // dai test (>= 960000), khong dung du lieu demo

    private sealed class Rig
    {
        public required SimulationKernel Kernel { get; init; }
        public required StreetEngine Engine { get; init; }
        public required LedgerOutbox Outbox { get; init; }
        public required StreetPosAdapter? Pos { get; init; }
        public List<(long Tick, SimEvent Event)> Events { get; } = [];
        public List<PendingFnbSale> Sales { get; } = [];
        public List<ulong> StateHashes { get; } = [];
        public List<ulong> EventHashes { get; } = [];
    }

    private static Rig Create(StreetParams p, ulong seed, long startTick, bool withPos = true, int companyId = Company, ICustomerChoiceModel? choice = null)
    {
        var outbox = new LedgerOutbox();
        var pos = withPos ? new StreetPosAdapter(FixedStorefrontMenu.ForAll(Layout, companyId, StorefrontCostSheet.BeverageFixture), outbox) : null;
        var engine = new StreetEngine(Layout, p, choice ?? new HourlyFixtureChoice(), pos);
        var kernel = new SimulationKernel([new TimeSystem(), engine], initialState: WorldState.CreateSeeded(seed, startTick), ledgerOutbox: outbox, street: engine.CreateState());
        return new Rig { Kernel = kernel, Engine = engine, Outbox = outbox, Pos = pos };
    }

    /// <summary>Chay toi tick <paramref name="lastTick"/>; sau MOI tick rut outbox (nhu host) de giu thu tu va kiem tra.</summary>
    private static Rig Run(Rig r, long lastTick, Action<Rig, long>? before = null)
    {
        for (long t = r.Kernel.CurrentState.Tick + 1; t <= lastTick; t++)
        {
            before?.Invoke(r, t);
            var s = r.Kernel.AdvanceTick();
            r.StateHashes.Add(s.StateHash); r.EventHashes.Add(s.EventLogHash);
            foreach (var e in r.Kernel.LastTickEvents) r.Events.Add((s.Tick, e));
            r.Sales.AddRange(r.Outbox.DrainAll());
        }
        return r;
    }

    private static StreetParams FullDay(DemandMode mode, ServiceTimeModel svc = ServiceTimeModel.Erlang4, int dayBps = 9_800)
        => StreetParamsFactory.ForFormat(FnbFormat.Beverage) with { DemandMode = mode, ServiceModel = svc, DayFactorBps = dayBps };

    /// <summary>CM tu so sach cua 1 don = doanh thu (Co 511x) - cac dong chi phi bien doi (No 5211/6321/6322/6323/6412/6413/6414) -- dung tap tai khoan cua <c>DailyChannelReportReader</c>.</summary>
    private static long LedgerCm(IEnumerable<JournalEntry> entries)
    {
        long cm = 0;
        foreach (var e in entries)
            foreach (var l in e.Lines)
            {
                if (l.Account is AccountCode.RevenueDineIn or AccountCode.RevenueTakeaway or AccountCode.RevenueAppDelivery) cm += l.Credit.MinorUnits - l.Debit.MinorUnits;
                else if (l.Account is AccountCode.SalesDiscount or AccountCode.Cogs or AccountCode.PackagingExpense or AccountCode.SpoilageExpense
                         or AccountCode.ChannelCommission or AccountCode.PaymentProcessingFee or AccountCode.ShippingExpenseMerchant) cm -= l.Debit.MinorUnits - l.Credit.MinorUnits;
            }
        return cm;
    }

    /// <summary>Bang tinh TAY doc lap (Eco 4.2/17.2/18.3.4, p = 50.000): CM = p - c_ing - c_pack,ch - mu_m x p - psi x c_ing; psi x c_ing = 1.040; mu_QR x p = 550; mu_the x p = 1.050.</summary>
    private static long HandCm(OrderChannel ch, PaymentMethod m, long price = 50_000)
    {
        long pack = ch == OrderChannel.Takeaway ? 2_000 : 0;   // [VS1.6B] Eco 18.12.7 (C-88): bao bi 1 ly mang di 2.000
        long feeBps = m switch { PaymentMethod.Cash => 0, PaymentMethod.Qr => 110, _ => 210 };
        long fee = (price * feeBps + 5_000) / 10_000;          // HalfAwayFromZero, so duong
        long waste = (16_000L * 650 + 5_000) / 10_000;          // 1.040
        return price - 16_000 - pack - fee - waste;
    }

    private static Dictionary<uint, (long Tick, OrderChannel Channel)> OrdersByAgent(Rig r)
        => r.Events.Where(x => x.Event.Code == C.OrderPlaced).ToDictionary(x => x.Event.AgentId, x => (x.Tick, (OrderChannel)x.Event.Arg2));

    private static Dictionary<uint, PaymentMethod> PaymentsByAgent(Rig r)
        => r.Events.Where(x => x.Event.Code == C.PaymentCompleted).ToDictionary(x => x.Event.AgentId, x => (PaymentMethod)x.Event.Arg1);

    private static uint AgentOf(PendingFnbSale s) => uint.Parse(s.OrderId.Split('-')[2], System.Globalization.CultureInfo.InvariantCulture);

    // =====================================================================================================================
    [Theory]
    [InlineData(DemandMode.D, 1UL)]
    [InlineData(DemandMode.S, 7UL)]
    [InlineData(DemandMode.S, 130UL)]
    public async Task T4_EveryOrder_LedgerCm_EqualsCalculator_AndHandTable_ZeroDong_A1_A2_A4_FullDay(DemandMode mode, ulong seed)
    {
        var r = Run(Create(FullDay(mode), seed, 0), 1440);
        var orders = OrdersByAgent(r);
        var pays = PaymentsByAgent(r);
        Assert.True(r.Sales.Count > 100, $"qua it don: {r.Sales.Count}");

        // A-4 / A-1: moi OrderPlaced co dung 1 PaymentCompleted va dung 1 PendingFnbSale, cung kenh; khong con khach song luc het ngay (quan dong 22:00)
        Assert.Equal(0, r.Kernel.Street!.ActiveCount);
        Assert.Equal(orders.Count, pays.Count);
        Assert.Equal(orders.Count, r.Sales.Count);
        Assert.Equal(r.Sales.Count, r.Sales.Select(s => s.OrderId).Distinct().Count());
        foreach (var s in r.Sales)
        {
            uint a = AgentOf(s);
            Assert.Equal(orders[a].Channel, s.Channel);
            Assert.Equal(Company, s.CompanyId);
            Assert.Equal($"{Layout.Storefronts[0].Id}-0-{a}", s.OrderId);
            Assert.Equal(r.Events.Single(x => x.Event.Code == C.PaymentCompleted && x.Event.AgentId == a).Tick, s.Tick);   // Tick = tick thanh toan
        }
        foreach (var ch in new[] { OrderChannel.DineIn, OrderChannel.Takeaway })
            Assert.Equal(orders.Values.Count(o => o.Channel == ch), r.Sales.Count(s => s.Channel == ch));

        // ghi so
        var store = new InMemoryLedgerStore();
        var ledger = new LedgerSystem(new MarginBasedCalculator(), store, Company);
        var outbox = new LedgerOutbox();
        foreach (var s in r.Sales) outbox.Enqueue(s, DemandSourceMode.Simulated);
        var res = await LedgerOutboxRouter.FlushByCompanyAsync(outbox, [ledger]);
        Assert.Empty(res.Failed);
        Assert.Equal(r.Sales.Count, res.Succeeded.Count);

        // T4: tung don -- so sach = calculator = bang tay (0 d)
        var calc = new MarginBasedCalculator();
        var byOrder = store.Appended.GroupBy(x => x.LedgerEvent.IdempotencyKey.Split(':')[0]).ToDictionary(g => g.Key, g => g.Select(x => x.Entry).ToList());
        long sumLedger = 0, sumCalc = 0, sumHand = 0, revenue = 0;
        var mix = new Dictionary<(OrderChannel, PaymentMethod), int>();
        foreach (var s in r.Sales)
        {
            var entries = byOrder[s.OrderId];
            long cmLedger = LedgerCm(entries);
            long cmCalc = calc.ComputeContributionMargin(s.Inputs, s.Channel).MinorUnits;
            var m = pays[AgentOf(s)];
            long cmHand = HandCm(s.Channel, m);
            Assert.Equal(cmCalc, cmLedger);
            Assert.Equal(cmHand, cmLedger);
            foreach (var e in entries) Assert.Equal(e.TotalDebit, e.TotalCredit);                    // V-05
            Assert.Equal(m == PaymentMethod.Cash ? 0 : 10_000, s.Inputs.CashlessShareRate.Bps);      // Eco 18.3.5: eta theo tung khach
            Assert.Equal(s.Channel == OrderChannel.Takeaway ? 3 : 2, entries.Count);                 // Sale + Cogs (+ Packaging mang di)
            sumLedger += cmLedger; sumCalc += cmCalc; sumHand += cmHand;
            revenue += entries.SelectMany(e => e.Lines).Where(l => l.Account is AccountCode.RevenueDineIn or AccountCode.RevenueTakeaway).Sum(l => l.Credit.MinorUnits);
            mix[(s.Channel, m)] = mix.GetValueOrDefault((s.Channel, m)) + 1;
        }
        Assert.Equal(sumCalc, sumLedger); Assert.Equal(sumHand, sumLedger);
        // A-2: tong doanh thu so sach = tong gia KHOA cua cac don (khong doi gia => N x 50.000)
        Assert.Equal(r.Sales.Sum(s => s.Inputs.Price.MinorUnits), revenue);
        Assert.Equal(50_000L * r.Sales.Count, revenue);
        output.WriteLine($"{mode} seed {seed}: {r.Sales.Count} don, doanh thu {revenue:N0} d, CM so sach {sumLedger:N0} d = calculator = bang tay; " +
            string.Join(", ", mix.OrderBy(k => k.Key).Select(k => $"{k.Key.Item1}/{k.Key.Item2}={k.Value} (CM {HandCm(k.Key.Item1, k.Key.Item2):N0})")));
    }

    [Fact]
    public void HandTable_MatchesCalculator_ForAllSixChannelMethodPairs_AndExpectedFeeEqualsMuPayEtaP()
    {
        var menu = FixedStorefrontMenu.ForAll(Layout, Company, StorefrontCostSheet.BeverageFixture);
        var calc = new MarginBasedCalculator();
        ushort sf = Layout.Storefronts[0].Id;
        foreach (var ch in new[] { OrderChannel.DineIn, OrderChannel.Takeaway })
            foreach (var m in new[] { PaymentMethod.Cash, PaymentMethod.Qr, PaymentMethod.Card })
                Assert.Equal(HandCm(ch, m), calc.ComputeContributionMargin(menu.InputsFor(sf, 1, ch, m, 50_000, 1), ch).MinorUnits);
        Assert.Equal(32_960, HandCm(OrderChannel.DineIn, PaymentMethod.Cash));
        Assert.Equal(32_410, HandCm(OrderChannel.DineIn, PaymentMethod.Qr));
        Assert.Equal(31_910, HandCm(OrderChannel.DineIn, PaymentMethod.Card));
        Assert.Equal(30_960, HandCm(OrderChannel.Takeaway, PaymentMethod.Cash));                  // [VS1.6B] 28.960 -> 30.960 (bao bi 4.000 -> 2.000)
        Assert.Equal(30_410, HandCm(OrderChannel.Takeaway, PaymentMethod.Qr));
        Assert.Equal(29_910, HandCm(OrderChannel.Takeaway, PaymentMethod.Card));
        // Eco 18.12.7 kiem cheo: ky vong theo phuong thuc (45/44/11) x100: mang di 30.602,5 = CM vi du 4.2; tai quan 32.602,5
        Assert.Equal(3_060_250L, 45L * 30_960 + 44L * 30_410 + 11L * 29_910);
        Assert.Equal(3_260_250L, 45L * 32_960 + 44L * 32_410 + 11L * 31_910);
        // Bao toan DEC-112 (Eco 18.3.4): E[phi] = 0,44 x 550 + 0,11 x 1.050 = 357,5 = mu_pay x eta x p = 0,013 x 0,55 x 50.000 (dung so hang cua vi du Eco 4.2)
        // x100 de giu so nguyen: 44 x 550 + 11 x 1.050 = 35.750 = 357,5 x 100; mu_pay(130 bp) x eta(5.500 bp) x p / 10^6 = 35.750
        Assert.Equal(35_750L, 44L * 550 + 11 * 1_050);
        Assert.Equal(35_750L, 130L * 5_500 * 50_000 / 1_000_000);
        Assert.Throws<NotSupportedException>(() => menu.InputsFor(sf, 1, OrderChannel.Delivery, PaymentMethod.Cash, 50_000, 1));
        Assert.Throws<InvalidOperationException>(() => menu.InputsFor(sf, 1, OrderChannel.DineIn, PaymentMethod.Cash, 0, 1));
        Assert.Throws<InvalidOperationException>(() => menu.CompanyIdOf(999));
    }

    // =====================================================================================================================
    /// <summary>
    /// <b>T3</b> (Eco 18.5.4; 04 Sec 20.5.1): che do D, 3 ngay thu Tu: ty trong kenh (tau_f = 0,30) va phuong thuc (tien mat 45 / QR 44 / the 11 %, QR:the = 80:20 trong khong tien mat) lech
    /// &lt; 1 khach so voi ky vong (QuotaAllocator error-diffusion). De dem DUNG so lan quyet dinh kenh: tat doi kenh khi het ghe (kappa = 0), tat balk, kien nhan toi da =&gt; moi khach vao quan deu dat don (kiem lai = 0 bo).
    /// </summary>
    [Fact]
    public void T3_ChannelAndPaymentShares_DMode_DeviationBelowOneCustomer()
    {
        var p = FullDay(DemandMode.D, ServiceTimeModel.Fixed) with { ConvertTakeawayBps = 0, ThetaBalkBps = 0, PatienceOverrideSec = 45 * 60 };
        var r = Run(Create(p, 3, 0), 3 * 1440);
        // dieu kien cua phep dem: khong ai bo SAU khi da rut kenh (BalkedAtDoor{StoreClosed} xay ra TRUOC khi rut kenh nen khong tinh)
        Assert.Equal(0, r.Events.Count(x => x.Event.Code is C.BalkedInQueue or C.AbandonedWaiting || (x.Event.Code == C.BalkedAtDoor && x.Event.Arg2 != (long)ReasonCode.StoreClosed)));
        var orders = r.Events.Where(x => x.Event.Code == C.OrderPlaced).Select(x => (OrderChannel)x.Event.Arg2).ToList();
        var methods = r.Events.Where(x => x.Event.Code == C.PaymentStarted).Select(x => (PaymentMethod)x.Event.Arg1).ToList();
        int n = orders.Count, m = methods.Count;
        int take = orders.Count(c => c == OrderChannel.Takeaway), cash = methods.Count(x => x == PaymentMethod.Cash), qr = methods.Count(x => x == PaymentMethod.Qr), card = methods.Count(x => x == PaymentMethod.Card);
        output.WriteLine($"T3 (D, 3 ngay): {n} don, mang di {take} (ky vong {n * 0.30:F2}); {m} lan tra: tien mat {cash} ({m * 0.45:F2}), QR {qr} ({m * 0.44:F2}), the {card} ({m * 0.11:F2}); QR/(QR+the) = {qr}/{qr + card}");
        Assert.True(n > 300);
        Assert.Equal(n, m);
        // |dem - n x w| < 1  <=>  |dem x 10.000 - n x w_bps| < 10.000
        Assert.InRange((long)take * 10_000 - (long)n * 3_000, -9_999, 9_999);
        Assert.InRange((long)cash * 10_000 - (long)m * 4_500, -9_999, 9_999);
        Assert.InRange((long)qr * 10_000 - (long)m * 4_400, -9_999, 9_999);
        Assert.InRange((long)card * 10_000 - (long)m * 1_100, -9_999, 9_999);
        Assert.InRange((long)qr * 10 - (long)(qr + card) * 8, -9, 9);                               // QR = 80% khong tien mat, lech < 1
        // va trong TUNG ngay (bo tich quota xuyen ngay nen moi tien to deu dat)
        for (int d = 0; d < 3; d++)
        {
            var od = r.Events.Where(x => x.Event.Code == C.OrderPlaced && x.Tick < (d + 1) * 1440L).Select(x => (OrderChannel)x.Event.Arg2).ToList();   // luy ke toi het ngay d (quan dong 22:00 => khong don do dang qua ngay)
            Assert.True(od.Count > 50 * (d + 1));
            Assert.InRange((long)od.Count(c => c == OrderChannel.Takeaway) * 10_000 - (long)od.Count * 3_000, -9_999, 9_999);
        }
    }

    // =====================================================================================================================
    /// <summary>
    /// <b>BR-055</b>: doi gia 50.000 -&gt; 55.000 gui truoc tick 960 (16:00): don <c>OrderPlaced</c> truoc 960 ghi so 50.000 (ke ca don thanh toan SAU 960), don tu 960 ghi 55.000; doanh thu = tong gia khoa
    /// tung don. Gia sai V-01 bi tu choi, khong doi state. Chay lai cung seed/lenh =&gt; cung danh sach don (tat dinh).
    /// </summary>
    [Fact]
    public void PriceLockedAtOrderPlaced_ChangeMidDay_AppliesFromNextTick_OldOrdersKeepOldPrice_V01Validated()
    {
        const long changeTick = 960;
        ushort sf = Layout.Storefronts[0].Id;
        var results = new List<PriceChangeResult>();
        Rig RunOnce() => Run(Create(Inc01Scenario.DefaultParams(), Inc01Scenario.DefaultWorldSeed, Inc01Scenario.StartTick - 1), Inc01Scenario.ReplayLastTick, (r, t) =>
        {
            if (t != changeTick) return;
            ulong before = StateHasher.Compute(r.Kernel.CurrentState with { Street = r.Kernel.Street });
            results.Add(r.Kernel.SubmitPriceChange(sf, 1_250, Layout));            // khong la boi 500
            results.Add(r.Kernel.SubmitPriceChange(sf, 500, Layout));              // < 1.000
            results.Add(r.Kernel.SubmitPriceChange(sf, 10_000_500, Layout));       // > 10.000.000
            results.Add(r.Kernel.SubmitPriceChange(999, 55_000, Layout));          // quan khong ton tai
            Assert.Equal(before, StateHasher.Compute(r.Kernel.CurrentState with { Street = r.Kernel.Street }));   // tu choi => khong dau vet
            results.Add(r.Kernel.SubmitPriceChange(sf, 60_000, Layout));
            results.Add(r.Kernel.SubmitPriceChange(sf, 55_000, Layout));           // cung tick: lenh sau ghi de
        });
        var run = RunOnce();
        Assert.Equal([PriceChangeResult.InvalidPrice, PriceChangeResult.InvalidPrice, PriceChangeResult.InvalidPrice, PriceChangeResult.UnknownStore, PriceChangeResult.Accepted, PriceChangeResult.Accepted], results);
        Assert.Equal(55_000, run.Kernel.Street!.ListedPriceMinor[0]);
        Assert.Equal(2u, run.Kernel.Street.StoreMenuVersion[0]);

        var orders = OrdersByAgent(run);
        int crossing = 0, oldPrice = 0, newPrice = 0;
        foreach (var s in run.Sales)
        {
            long placed = orders[AgentOf(s)].Tick;
            long expected = placed < changeTick ? 50_000 : 55_000;
            Assert.Equal(expected, s.Inputs.Price.MinorUnits);
            if (placed < changeTick && s.Tick >= changeTick) crossing++;
            if (expected == 50_000) oldPrice++; else newPrice++;
        }
        output.WriteLine($"doi gia o tick {changeTick}: {oldPrice} don gia cu, {newPrice} don gia moi, {crossing} don dat truoc/tra sau (giu gia cu)");
        Assert.True(crossing >= 1, "can it nhat 1 don dat truoc va tra sau khi doi gia de kiem BR-055");
        Assert.True(oldPrice > 0 && newPrice > 0);

        results.Clear();
        var again = RunOnce();
        Assert.Equal(run.Sales.Select(s => (s.OrderId, s.Tick, s.Inputs.Price.MinorUnits, s.Channel)), again.Sales.Select(s => (s.OrderId, s.Tick, s.Inputs.Price.MinorUnits, s.Channel)));
        Assert.Equal(run.StateHashes, again.StateHashes);
    }

    [Fact]
    public void EnqueuePriceChange_V01Bounds_Overwrite_QueueFull_ApplySamePriceKeepsMenuVersion_CloneIndependent()
    {
        var s = new StreetState(capacity: 4, storeCount: 2, maxStations: 2, maxSeats: 2, spawnNodeCount: 2);
        s.ListedPriceMinor[0] = 50_000; s.ListedPriceMinor[1] = 50_000;
        Assert.Equal(PriceChangeResult.Accepted, s.EnqueuePriceChange(0, 1_000));            // bien duoi
        Assert.Equal(PriceChangeResult.Accepted, s.EnqueuePriceChange(1, 10_000_000));       // bien tren
        Assert.Equal(PriceChangeResult.InvalidPrice, s.EnqueuePriceChange(0, 999_500 + 1));
        Assert.Equal(PriceChangeResult.InvalidPrice, s.EnqueuePriceChange(0, 0));
        Assert.Equal(PriceChangeResult.InvalidPrice, s.EnqueuePriceChange(0, -50_000));
        Assert.Equal(PriceChangeResult.UnknownStore, s.EnqueuePriceChange(2, 50_000));
        Assert.Equal(PriceChangeResult.UnknownStore, s.EnqueuePriceChange(-1, 50_000));
        Assert.Equal(PriceChangeResult.Accepted, s.EnqueuePriceChange(1, 50_000));           // ghi de lenh cung quan: ve lai gia cu
        Assert.Equal(2, s.PendingPriceCount);
        var fork = s.Clone();
        Assert.Equal(1, s.ApplyPendingPriceChanges());                                       // quan 1 khong doi gia => khong tang phien ban
        Assert.Equal((1_000L, 50_000L), (s.ListedPriceMinor[0], s.ListedPriceMinor[1]));
        Assert.Equal((2u, 1u), (s.StoreMenuVersion[0], s.StoreMenuVersion[1]));
        Assert.Equal(0, s.PendingPriceCount);
        Assert.Equal(2, fork.PendingPriceCount); Assert.Equal(50_000, fork.ListedPriceMinor[0]);   // ban fork khong bi anh huong
        var big = new StreetState(capacity: 4, storeCount: StreetState.MaxPendingPriceChanges + 1, maxStations: 2, maxSeats: 2, spawnNodeCount: 2);
        for (int i = 0; i < StreetState.MaxPendingPriceChanges; i++) Assert.Equal(PriceChangeResult.Accepted, big.EnqueuePriceChange(i, 40_000));
        Assert.Equal(PriceChangeResult.QueueFull, big.EnqueuePriceChange(StreetState.MaxPendingPriceChanges, 40_000));
    }

    [Fact]
    public void PriceIncrease_AboveBudgets_StopsNewEntries_PriceTooHigh_FromNextTick()
    {
        ushort sf = Layout.Storefronts[0].Id;
        var r = Run(Create(FullDay(DemandMode.D), 5, 0), 1440, (rig, t) => { if (t == 900) Assert.Equal(PriceChangeResult.Accepted, rig.Kernel.SubmitPriceChange(sf, 100_500, Layout)); });
        // BudgetMinor = 50.000 x [1,0; 2,0] => moi khach co ngan sach <= 100.000 < 100.500: tu tick 900 khong ai vao quan, ly do PriceTooHigh (US-099 AC2)
        Assert.DoesNotContain(r.Events, x => x.Tick >= 900 && x.Event.Code == C.StoreDecision && x.Event.Arg1 == 1);
        Assert.Contains(r.Events, x => x.Tick >= 900 && x.Event.Code == C.StoreDecision && x.Event.Arg2 == (long)ReasonCode.PriceTooHigh);
        Assert.Contains(r.Events, x => x.Tick < 900 && x.Event.Code == C.StoreDecision && x.Event.Arg1 == 1);
        Assert.All(r.Sales, s => Assert.Equal(50_000, s.Inputs.Price.MinorUnits));                  // moi don da dat deu truoc khi tang gia
    }

    // =====================================================================================================================
    [Fact]
    public void PosAdapter_IsPureOutput_SameStateAndEventHashesWithOrWithoutLedger()
    {
        var a = Run(Create(Inc01Scenario.DefaultParams(), Inc01Scenario.DefaultWorldSeed, Inc01Scenario.StartTick - 1, withPos: false, choice: Inc01Scenario.DefaultChoice()), Inc01Scenario.ReplayLastTick);
        var b = Run(Create(Inc01Scenario.DefaultParams(), Inc01Scenario.DefaultWorldSeed, Inc01Scenario.StartTick - 1, withPos: true, choice: Inc01Scenario.DefaultChoice()), Inc01Scenario.ReplayLastTick);
        Assert.Equal(a.StateHashes, b.StateHashes);
        Assert.Equal(a.EventHashes, b.EventHashes);
        Assert.Empty(a.Sales);
        Assert.Equal(b.Events.Count(x => x.Event.Code == C.PaymentCompleted), b.Sales.Count);
        Assert.Equal(b.Sales.Count, b.Pos!.Enqueued);
    }

    // =====================================================================================================================
    /// <summary><b>TC-VS1-LED-2 / 04 Sec 20.4</b>: bat ca 2 nguon (Override qua <c>FnbOrderSystem</c> va Simulated qua pho) cho CUNG company-ngay =&gt; loi cau hinh, nguon thu hai bi chan, <b>0 don tinh doi</b>.</summary>
    [Fact]
    public void DemandSourceGuard_BothSourcesSameCompanyDay_ConfigError_ZeroDoubleCounting()
    {
        // (a) Override di truoc (FnbOrderSystem trong cung pipeline, lenh o tick 1) => moi don pho bi tu choi
        var outbox = new LedgerOutbox();
        var queue = new FnbOrderQueue();
        var pos = new StreetPosAdapter(FixedStorefrontMenu.ForAll(Layout, Company, StorefrontCostSheet.BeverageFixture), outbox);
        var engine = new StreetEngine(Layout, FullDay(DemandMode.D), new HourlyFixtureChoice(), pos);
        var kernel = new SimulationKernel([new TimeSystem(), new FnbOrderSystem(queue, outbox), engine], initialState: WorldState.CreateSeeded(9, 0), ledgerOutbox: outbox, street: engine.CreateState());
        var menu = FixedStorefrontMenu.ForAll(Layout, Company, StorefrontCostSheet.BeverageFixture);
        queue.Enqueue(new FnbOrderCommand(Company, "OVR-1", OrderChannel.DineIn, menu.InputsFor(Layout.Storefronts[0].Id, 1, OrderChannel.DineIn, PaymentMethod.Cash, 50_000, 1)));
        int paid = 0;
        for (int t = 0; t < 1440; t++) { kernel.AdvanceTick(); paid += kernel.LastTickEvents.Count(e => e.Code == C.PaymentCompleted); }
        var drained = outbox.DrainAll();
        Assert.Single(drained);
        Assert.Equal("OVR-1", drained[0].OrderId);
        Assert.True(paid > 100);
        Assert.Equal(paid, pos.Rejected);
        Assert.Equal(0, pos.Enqueued);
        Assert.Equal(paid, outbox.ConfigurationErrors.Count);
        Assert.All(outbox.ConfigurationErrors, c => { Assert.Equal(DemandSourceMode.Override, c.BoundSource); Assert.Equal(DemandSourceMode.Simulated, c.RejectedSource); Assert.Equal(0, c.DayIndex); });
        Assert.False(kernel.IsFaulted);

        // (b) Pho di truoc => don Override cung ngay bi chan; ngay KHAC hoac company KHAC khong bi anh huong
        var ob = new LedgerOutbox();
        var inputs = drained[0].Inputs;
        Assert.True(ob.Enqueue(new PendingFnbSale(Company, 600, "1-0-5", OrderChannel.DineIn, inputs), DemandSourceMode.Simulated));
        Assert.False(ob.Enqueue(new PendingFnbSale(Company, 601, "OVR-2", OrderChannel.DineIn, inputs)));            // Enqueue cu = Override
        Assert.True(ob.Enqueue(new PendingFnbSale(Company, 1440 + 600, "OVR-3", OrderChannel.DineIn, inputs)));      // ngay 1: nguon moi
        Assert.True(ob.Enqueue(new PendingFnbSale(Company + 1, 602, "OVR-4", OrderChannel.DineIn, inputs)));         // company khac
        Assert.Equal(["1-0-5", "OVR-3", "OVR-4"], ob.DrainAll().Select(s => s.OrderId));
        Assert.Single(ob.ConfigurationErrors);
    }

    // =====================================================================================================================
    [Fact]
    public async Task FlushByCompany_RoutesEachSaleToItsOwnLedger_UnknownCompanyFailsWithoutWriting_OrderPreserved()
    {
        var menu = FixedStorefrontMenu.ForAll(Layout, Company, StorefrontCostSheet.BeverageFixture);
        var inputs = menu.InputsFor(Layout.Storefronts[0].Id, 1, OrderChannel.DineIn, PaymentMethod.Qr, 50_000, 1);
        var sA = new InMemoryLedgerStore(); var sB = new InMemoryLedgerStore();
        var la = new LedgerSystem(new MarginBasedCalculator(), sA, Company);
        var lb = new LedgerSystem(new MarginBasedCalculator(), sB, Company + 1);
        var outbox = new LedgerOutbox();
        outbox.Enqueue(new PendingFnbSale(Company, 10, "A-1", OrderChannel.DineIn, inputs), DemandSourceMode.Simulated);
        outbox.Enqueue(new PendingFnbSale(Company + 1, 11, "B-1", OrderChannel.DineIn, inputs), DemandSourceMode.Simulated);
        outbox.Enqueue(new PendingFnbSale(Company + 2, 12, "X-1", OrderChannel.DineIn, inputs), DemandSourceMode.Simulated);
        outbox.Enqueue(new PendingFnbSale(Company, 13, "A-2", OrderChannel.DineIn, inputs), DemandSourceMode.Simulated);
        var res = await LedgerOutboxRouter.FlushByCompanyAsync(outbox, [la, lb]);
        Assert.Equal(["A-1", "B-1", "A-2"], res.Succeeded.Select(s => s.OrderId));
        var f = Assert.Single(res.Failed);
        Assert.Equal("X-1", f.Sale.OrderId);
        Assert.IsType<LedgerOutboxCompanyMismatchException>(f.Error);
        Assert.Equal(["A-1:Sale", "A-1:Cogs", "A-2:Sale", "A-2:Cogs"], sA.Appended.Select(x => x.LedgerEvent.IdempotencyKey));
        Assert.Equal(["B-1:Sale", "B-1:Cogs"], sB.Appended.Select(x => x.LedgerEvent.IdempotencyKey));
        Assert.All(sA.Appended, x => Assert.Equal(Company, x.LedgerEvent.CompanyId));
        Assert.All(sB.Appended, x => Assert.Equal(Company + 1, x.LedgerEvent.CompanyId));
        Assert.Equal(0, outbox.PendingCount);
    }

    /// <summary>Kho trong-RAM CO enforce UNIQUE (company, day, idempotency_key) nhu Postgres <c>uq_ledger_idem</c> (DEC-095: idempotency la trach nhiem cua store).</summary>
    private sealed class UniqueInMemoryLedgerStore : ILedgerStore
    {
        private readonly HashSet<(int, long, string)> _keys = [];
        public List<(LedgerEvent LedgerEvent, JournalEntry Entry)> Appended { get; } = [];
        public Task AppendAsync(LedgerEvent ledgerEvent, JournalEntry entry, CancellationToken ct = default)
        {
            if (!_keys.Add((ledgerEvent.CompanyId, ledgerEvent.DayIndex, ledgerEvent.IdempotencyKey))) throw new InvalidOperationException("UNIQUE idempotency_key: " + ledgerEvent.IdempotencyKey);
            Appended.Add((ledgerEvent, entry));
            return Task.CompletedTask;
        }
    }

    /// <summary>(3) cua VS1.6: chay LAI cung ngay (replay/khoi phuc sau loi) va flush lan 2 vao cung kho =&gt; 0 <c>JournalEntry</c> them (orderId tat dinh + kho idempotent).</summary>
    [Fact]
    public async Task ReplaySameDay_FlushTwice_ZeroAdditionalJournalEntries_OrderIdsDeterministic()
    {
        var store = new UniqueInMemoryLedgerStore();
        var first = Run(Create(FullDay(DemandMode.S), 21, 0), 1440);
        var l1 = new LedgerSystem(new MarginBasedCalculator(), store, Company);
        var o1 = new LedgerOutbox(); foreach (var s in first.Sales) o1.Enqueue(s, DemandSourceMode.Simulated);
        var r1 = await LedgerOutboxRouter.FlushByCompanyAsync(o1, [l1]);
        Assert.Empty(r1.Failed);
        int entries = store.Appended.Count;

        var second = Run(Create(FullDay(DemandMode.S), 21, 0), 1440);
        Assert.Equal(first.Sales.Select(s => s.OrderId), second.Sales.Select(s => s.OrderId));
        var l2 = new LedgerSystem(new MarginBasedCalculator(), store, Company);
        var o2 = new LedgerOutbox(); foreach (var s in second.Sales) o2.Enqueue(s, DemandSourceMode.Simulated);
        var r2 = await LedgerOutboxRouter.FlushByCompanyAsync(o2, [l2]);
        Assert.Empty(r2.Succeeded);
        Assert.Equal(second.Sales.Count, r2.Failed.Count);
        Assert.Equal(entries, store.Appended.Count);
        Assert.Empty(l2.Entries);
    }
}
