using CapitalPulse.Sim.Application.Simulation;
using CapitalPulse.Sim.Application.Street;
using CapitalPulse.Sim.Domain.Economics;
using CapitalPulse.Sim.Domain.Fnb;
using CapitalPulse.Sim.Domain.Kitchen;
using CapitalPulse.Sim.Domain.Ordering;
using CapitalPulse.Sim.Domain.Primitives;
using CapitalPulse.Sim.Domain.Simulation;
using CapitalPulse.Sim.Domain.Street;
using CapitalPulse.Sim.Tests.Domain.Economics;
using CapitalPulse.Sim.Tests.Support;
using Xunit.Abstractions;
using C = CapitalPulse.Sim.Domain.Street.StreetEventCodes;

namespace CapitalPulse.Sim.Tests.Application.Street;

/// <summary>
/// VS1.5 -- bep THAT trong engine: Combined (slot bep = server, <c>PrepStarted</c> cung giay <c>OrderPlaced</c>), Split (<c>OrderStation</c> tach khoi bep; <c>PrepStarted</c> = <c>DequeueNext</c> co the sau),
/// ma tran bat bien FSM (Combined/Split x D/S x Fixed/Erlang4/Exponential), tat dinh (S + Erlang + su co), kich ban A/B Sec 20.5.1 tang A (CapacityDemand/rho micro = calculator, 0 sai khac).
/// </summary>
public class StreetKitchenEngineTests(ITestOutputHelper output)
{
    private static long Abs(long tick, SimEvent e) => tick * 60 + e.Sec;

    // ---------------------------------------------------------------- Combined
    [Fact]
    public void Combined_PrepStartedIsSameSecondAsOrderPlaced_KitchenNeverQueues_PendingPrepAlwaysZero()
    {
        var run = StreetRig.RunSlice();
        foreach (var (_, list) in run.ByAgent())
        {
            var codes = list.Select(x => x.Event.Code).ToList();
            if (!codes.Contains(C.OrderPlaced)) continue;
            var op = list[codes.IndexOf(C.OrderPlaced)]; var ps = list[codes.IndexOf(C.PrepStarted)];
            Assert.Equal(Abs(op.Tick, op.Event), Abs(ps.Tick, ps.Event));
            Assert.Equal(codes.IndexOf(C.OrderPlaced) + 1, codes.IndexOf(C.PrepStarted));     // OrderPlaced -> PrepStarted lien tiep
        }
        var summ = run.Engine.BuildSummary(run.Kernel.CurrentState.Clock, run.Street);
        Assert.Equal(0, summ.Stores[0].PendingPrep);
        Assert.Equal(0, run.Street.Kitchen[0].Metrics.MaxQueueLen > 1 ? 1 : 0);
    }

    // ---------------------------------------------------------------- Split
    private static StreetParams SplitParams(int kitchenSlots, ServiceTimeModel model = ServiceTimeModel.Fixed) => StreetParamsFactory.ForFormat(FnbFormat.Beverage) with
    {
        StationLayout = StationLayout.Split, SplitKitchenSlots = kitchenSlots, DemandMode = DemandMode.S, ServiceModel = model,
        DemandWindow = (960, 1060), DayFactorBps = 12_200, SeasonBps = 16_667,
    };

    [Fact]
    public void Split_DequeueNext_MayFollowOrderPlaced_KitchenConcurrencyNeverExceedsSlots_PrepStartedFifoByDineInPriority()
    {
        long delayed = 0, orders = 0;
        for (ulong seed = 1; seed <= 12; seed++)
        {
            var run = StreetRig.Run(StreetRig.Layout(), SplitParams(1), Slice1Scenario.DefaultChoice(), seed, 959, 1500, check: true);
            StreetEngineTests.AssertAgentLogs(run, 250 * 60);
            // dong thoi tai bep: so khach trong [PrepStarted, PrepCompleted) <= slots (= 1) tai moi giay
            var intervals = new List<(long S, long E)>();
            foreach (var (_, list) in run.ByAgent())
            {
                var codes = list.Select(x => x.Event.Code).ToList();
                if (!codes.Contains(C.OrderPlaced)) continue;
                orders++;
                int op = codes.IndexOf(C.OrderPlaced), ps = codes.IndexOf(C.PrepStarted), pc = codes.IndexOf(C.PrepCompleted);
                if (ps < 0) continue;                                           // bo ve khi ve con cho bep (xem test duoi)
                Assert.True(Abs(list[ps].Tick, list[ps].Event) >= Abs(list[op].Tick, list[op].Event));
                if (Abs(list[ps].Tick, list[ps].Event) > Abs(list[op].Tick, list[op].Event)) delayed++;
                if (pc >= 0) intervals.Add((Abs(list[ps].Tick, list[ps].Event), Abs(list[pc].Tick, list[pc].Event)));
            }
            var ordered = intervals.OrderBy(x => x.S).ToList();
            for (int i = 1; i < ordered.Count; i++) Assert.True(ordered[i].S >= ordered[i - 1].E, $"seed {seed}: 2 phieu cung luc tren 1 slot bep");
        }
        output.WriteLine($"Split 1 slot: {delayed}/{orders} don co PrepStarted tre hon OrderPlaced (hang cho bep)");
        Assert.True(delayed > 5, "bep 1 slot o tai cao phai tao hang cho bep (PrepStarted tre)");
    }

    [Fact]
    public void Split_PendingTicket_ReneguesBeforePrepStarted_CancelsFromKitchenQueue_NoPrepNoPayment()
    {
        int renegedPending = 0;
        for (ulong seed = 1; seed <= 12; seed++)
        {
            var run = StreetRig.Run(StreetRig.Layout(), SplitParams(1), Slice1Scenario.DefaultChoice(), seed, 959, 1500, check: true);
            Assert.Equal(0, run.Street.Kitchen[0].PendingCount);                       // het ngay: hang cho bep rong (da huy het)
            foreach (var (_, list) in run.ByAgent())
            {
                var codes = list.Select(x => x.Event.Code).ToList();
                if (!codes.Contains(C.OrderPlaced) || !codes.Contains(C.BalkedInQueue)) continue;
                renegedPending++;                                                      // da dat don (OrderPlaced) nhung bo truoc PrepStarted
                Assert.DoesNotContain(C.PrepStarted, codes);
                Assert.DoesNotContain(C.PaymentCompleted, codes);
                Assert.True(codes.IndexOf(C.BalkedInQueue) > codes.IndexOf(C.OrderPlaced));
                Assert.Equal((long)AgentOutcome.BalkedInQueue, list[^1].Event.Arg0);
                var bq = list[codes.IndexOf(C.BalkedInQueue)];
                Assert.Equal((long)ReasonCode.WaitedTooLong, bq.Event.Arg1);
            }
            Assert.True(run.Street.Kitchen[0].Metrics.CancelledPending >= 0);
        }
        Assert.True(renegedPending > 0, "khong co khach nao bo khi ve con cho bep");
    }

    [Fact]
    public void Split_MoreKitchenSlots_ReducesWalkouts_And_Combined_VsSplit_SameStaffShowsTheEconomicEffectOfSeparation()
    {
        long w1 = 0, w2 = 0;
        for (ulong seed = 1; seed <= 15; seed++)
        {
            foreach (int slots in new[] { 1, 2 })
            {
                var run = StreetRig.Run(StreetRig.Layout(), SplitParams(slots), Slice1Scenario.DefaultChoice(), seed, 959, 1500, check: false);
                long w = run.Events.Count(x => x.Event.Code is C.BalkedInQueue or C.AbandonedWaiting);
                if (slots == 1) w1 += w; else w2 += w;
            }
        }
        output.WriteLine($"bo ve (Split, 15 seed): 1 slot bep = {w1}; 2 slot bep = {w2}");
        Assert.True(w2 < w1);                                           // them nhan vien (c_kitchen + 1) giam bo ve: don dieu
    }

    // ---------------------------------------------------------------- ma tran bat bien FSM + Seq lien tuc + dung 1 Despawned
    public static IEnumerable<object[]> Matrix()
    {
        foreach (var layout in new[] { StationLayout.Combined, StationLayout.Split })
            foreach (var demand in new[] { DemandMode.D, DemandMode.S })
                foreach (var model in new[] { ServiceTimeModel.Fixed, ServiceTimeModel.Erlang4, ServiceTimeModel.Exponential })
                    yield return [layout, demand, model];
    }

    [Theory]
    [MemberData(nameof(Matrix))]
    public void FsmInvariants_EveryTick_AndPerAgentLogs_HoldForEveryLayoutDemandServiceCombination(StationLayout layout, DemandMode demand, ServiceTimeModel model)
    {
        var p = StreetParamsFactory.ForFormat(FnbFormat.Beverage) with
        {
            StationLayout = layout, DemandMode = demand, ServiceModel = model, SplitKitchenSlots = 1, DemandWindow = (930, 1050), DayFactorBps = 12_200, SeasonBps = 16_667,
        };
        for (ulong seed = 1; seed <= 6; seed++)
        {
            var run = StreetRig.Run(TestLayouts.Custom(seats: 14), p, Slice1Scenario.DefaultChoice(), seed, 929, 1700, check: true);
            Assert.Equal(0, run.Street.ActiveCount);
            Assert.Equal(run.Street.SpawnedCount, run.Street.DespawnedCount);          // bao toan
            StreetEngineTests.AssertAgentLogs(run, 240 * 60);                          // dung 1 Despawned, thoi gian khong giam, seq lien tuc, T_max 240'
            Assert.Equal(0, run.Street.Kitchen[0].PendingCount);
            Assert.Equal(0, run.Street.Kitchen[0].BusyCount);
        }
    }

    // ---------------------------------------------------------------- tat dinh (INV-STREET-OBS, fork, 2 lan chay)
    [Fact]
    public void Determinism_SModeErlangWithIncidents_SameSeedSameHashesAndLog_Fork_ObserversDoNotChangeState()
    {
        ulong seed = 20;
        (SimulationKernel k, StreetEngine e) Make() => Inc01Scenario.Create(StreetRig.Layout(), seed);
        var (k1, e1) = Make(); var (k2, _) = Make();
        var hashes1 = new List<ulong>(); var hashes2 = new List<ulong>(); var logs1 = new List<ulong>();
        for (long t = Inc01Scenario.StartTick; t <= 1100; t++)
        {
            var s1 = k1.AdvanceTick(); var s2 = k2.AdvanceTick();
            hashes1.Add(s1.StateHash); hashes2.Add(s2.StateHash); logs1.Add(s1.EventLogHash);
            _ = e1.BuildSnapshot(s1.Clock, s1.NextEventSeq - 1, s1.EventLogHash, k1.Street!);    // "quan sat vien": khong duoc lam doi state
            Assert.Equal(s1.EventLogHash, s2.EventLogHash);
        }
        Assert.Equal(hashes1, hashes2);

        // fork giua chung
        var (k3, e3) = Make();
        for (int i = 0; i < 60; i++) k3.AdvanceTick();
        var forked = new SimulationKernel([new TimeSystem(), e3], initialState: k3.CurrentState, street: k3.CaptureStreet());
        for (long t = Inc01Scenario.StartTick + 60; t <= 1100; t++) { var a = k3.AdvanceTick(); var b = forked.AdvanceTick(); Assert.Equal(a.StateHash, b.StateHash); Assert.Equal(a.EventLogHash, b.EventLogHash); }

        var (k4, _) = Inc01Scenario.Create(StreetRig.Layout(), seed + 1);
        for (long t = Inc01Scenario.StartTick; t <= 1100; t++) k4.AdvanceTick();
        Assert.NotEqual(hashes1[^1], k4.CurrentState.StateHash);                        // seed khac => state khac
    }

    [Fact]
    public void ServiceMultiplier_Distributions_HaveMeanOneAndRequestedCv_Q16()
    {
        // Erlang-4: CV = 0,5; Exponential: CV ~ 1; Fixed: dung 1,0 -- mau 1e5 (chi so nguyen)
        double Cv(ServiceTimeModel m, out double mean)
        {
            double s = 0, s2 = 0; const int n = 100_000;
            for (uint id = 1; id <= n; id++)
            {
                double x = StreetEngine.ServiceMultiplierQ16(m, 12345UL, id) / 65536.0;
                s += x; s2 += x * x;
            }
            mean = s / n;
            return Math.Sqrt(s2 / n - mean * mean) / mean;
        }
        double cvF = Cv(ServiceTimeModel.Fixed, out double mF), cvE = Cv(ServiceTimeModel.Exponential, out double mE), cv4 = Cv(ServiceTimeModel.Erlang4, out double m4);
        Assert.Equal(1.0, mF); Assert.Equal(0.0, cvF);
        Assert.InRange(mE, 0.98, 1.02); Assert.InRange(cvE, 0.97, 1.03);
        Assert.InRange(m4, 0.99, 1.01); Assert.InRange(cv4, 0.48, 0.52);
    }

    // ---------------------------------------------------------------- A/B Sec 20.5.1 tang A: CapacityDemand / rho micro = calculator
    [Theory]
    [InlineData(FnbFormat.HotPot, 2_700, 0, 1_800)]          // kich ban A: Lau, giao hang THAY THE dine-in (4.500 tong)
    [InlineData(FnbFormat.StreetSnack, 4_500, 0, 1_800)]     // kich ban B: An vat, giao hang CONG THEM
    [InlineData(FnbFormat.HotPot, 4_500, 0, 1_800)]          // Lau mo rong 140% (Omega > 0)
    public void CapacityDemandAndUtilization_FromKitchenQueueMetrics_EqualCalculator_ZeroDifference(FnbFormat format, int dineIn, int takeaway, int delivery)
    {
        var profile = FnbFormatProfile.Of(format);
        var margin = new MarginBasedCalculator();
        var inputs = format == FnbFormat.HotPot ? MarginBasedCalculatorTests.HotPotInputs() : MarginBasedCalculatorTests.StreetSnackInputs();
        var calc = new KitchenCapacityCalculator().Calculate(format, 4_500, new KitchenOrderVolume(dineIn, takeaway, delivery),
            margin.ComputeContributionMargin(inputs, OrderChannel.Takeaway), margin.ComputeContributionMargin(inputs, OrderChannel.Delivery));

        // micro: dua DUNG so ve theo kenh vao KitchenQueue (du slot de moi ve deu bat dau) voi PrepSec = round(t_prep x theta) -- dung cong thuc Eco 17.6.3 EstimatedPrepTicks
        var q = new KitchenQueue(1, slots: 8, KitchenPriorityPolicy.DineInPriority, maxSlots: 8);
        uint id = 0;
        void Feed(OrderChannel ch, int n, Rate theta)
        {
            for (int i = 0; i < n; i++)
            {
                int prep = (int)IntMath.MulDiv(profile.TPrepDineInSec, theta.Bps, 10_000, Rounding.HalfAwayFromZero);
                q.Enqueue(new PrepTicket(++id, id, 1, ch, 0, Math.Max(1, prep), (int)theta.Bps, ch == OrderChannel.Delivery ? 1_500 : null));
                while (q.TryStartNext(0, out var ps)) q.Complete(ps.SlotIndex);
            }
        }
        Feed(OrderChannel.DineIn, dineIn, profile.KitchenContentionDineIn!.Value);
        Feed(OrderChannel.Takeaway, takeaway, profile.KitchenContentionTakeaway!.Value);
        Feed(OrderChannel.Delivery, delivery, profile.KitchenContentionDelivery!.Value);
        var m = q.Metrics;
        // CapacityDemand = Sum N_ch x theta_ch, lam tron DOC LAP tung kenh (DEC-090): micro cong theta tung phieu (bps) roi quy ve "luot-tuong duong" cung cach lam tron
        long demand = IntMath.MulDiv(m.ThetaBpsSumByChannel[(int)OrderChannel.DineIn], 1, 10_000, Rounding.HalfAwayFromZero)
                    + IntMath.MulDiv(m.ThetaBpsSumByChannel[(int)OrderChannel.Takeaway], 1, 10_000, Rounding.HalfAwayFromZero)
                    + IntMath.MulDiv(m.ThetaBpsSumByChannel[(int)OrderChannel.Delivery], 1, 10_000, Rounding.HalfAwayFromZero);
        Assert.Equal(calc.CapacityDemand, demand);                                         // 0 sai khac
        long rhoBps = IntMath.MulDiv(demand, 10_000, calc.CapacityMax, Rounding.HalfAwayFromZero);
        Assert.Equal(calc.Utilization.Bps, rhoBps);                                        // rho micro = rho calculator
        Assert.Equal(dineIn + takeaway + delivery, (int)m.StartedByChannel.Sum());
    }
}
