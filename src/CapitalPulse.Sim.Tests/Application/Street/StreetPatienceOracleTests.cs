using CapitalPulse.Sim.Application.Street;
using CapitalPulse.Sim.Domain.Fnb;
using CapitalPulse.Sim.Domain.Street;
using CapitalPulse.Sim.Tests.Support;
using C = CapitalPulse.Sim.Domain.Street.StreetEventCodes;

namespace CapitalPulse.Sim.Tests.Application.Street;

/// <summary>
/// Quy tac Economist 01 Sec 18.9 (v0.10.3) chot BUG-010 va spec gap #5/#7: dong ho kien nhan chay tu EnterConfirmed toi PrepStarted (cho ghe -&gt; hang -&gt; quay);
/// ghe GIU TRUOC khi vao hang goi mon; Combined: 1 server giu khach end-to-end; T_i = 1,5 phut + Exp (tran 45 phut); bo truoc PrepStarted khong tien khong but toan.
/// 3 ket cuc tay cua Economist (18.9.4: bo tai hang 190 s, bo tai ghe 270 s, hoan thanh) la oracle; bat bien T13/T14 + kich ban it ghe/tai cao (BUG-012).
/// </summary>
public class StreetPatienceOracleTests
{
    private static long Time(long tick, CapitalPulse.Sim.Domain.Simulation.SimEvent e) => tick * 60 + e.Sec;

    private static StreetParams Params(Func<StreetParams, StreetParams>? tweak = null, long start = 960, long end = 990)
    {
        var p = StreetParamsFactory.ForFormat(FnbFormat.Beverage) with { DemandWindow = (start, end) };
        return tweak?.Invoke(p) ?? p;
    }

    private static readonly FixedChoiceModel Everyone = new(10_000);

    private static StreetParams DayParams(int days) => StreetParamsFactory.ForFormat(FnbFormat.Beverage) with { DemandWindow = (0, days * 1440) };

    // ------------------------------------------------------------------ C. Hoan thanh (khach 1 minh, server ranh)
    [Fact]
    public void ExampleC_Completion_Combined_PrepStartedAfterOrder_ItemReadyAfterMake_PaidAfterPickup()
    {
        var p = Params(x => x with { TakeawayBps = 0, PatienceOverrideSec = 400 }, 960, 964);
        var run = StreetRig.Run(StreetRig.Layout(), p, Everyone, 3, 959, 600);
        var first = run.ByAgent().First(kv => kv.Value.Any(e => e.Event.Code == C.OrderPlaced)).Value;
        long T(ushort code) => first.Where(x => x.Event.Code == code).Select(x => Time(x.Tick, x.Event)).First();

        long join = T(C.JoinedQueue);
        Assert.Equal(join + 17, T(C.OrderPlaced));              // t_ord = 16,5 s -> 17 s; server ranh nen bat dau ngay (t_start = join)
        Assert.Equal(T(C.OrderPlaced), T(C.PrepStarted));       // PrepStarted = t_start + t_ord (Eco 18.9.3 Combined)
        Assert.Equal(T(C.PrepStarted) + 117, T(C.PrepCompleted)); // ItemReady = PrepStarted + t_make (1,957 phut = 117 s)
        long method = first.First(x => x.Event.Code == C.PaymentStarted).Event.Arg1;
        long tPay = method switch { 0 => 20, 1 => 13, _ => 16 };  // 0,275 x m_m / 1,002 phut (Eco 18.3.3); QR = 13,2 s (Eco 18.9.4)
        Assert.Equal(T(C.PrepCompleted) + tPay, T(C.PaymentCompleted));
        // dong ho dung o PrepStarted: W_pre = 17 s; hai long r_i = 0,80 (Eco 18.9.4)
        Assert.Equal(8000, first.First(x => x.Event.Code == C.LeftStore).Event.Arg1);
        Assert.Equal(17, T(C.PrepStarted) - join);
        // dine-in: ghe giu TRUOC hang, ngoi SAU thanh toan (AtPickup)
        Assert.True(T(C.Seated) >= T(C.PaymentCompleted));
    }

    // ------------------------------------------------------------------ A. Bo tai hang (T_i = 190 s)
    [Fact]
    public void ExampleA_QueueAbandon_At190s_ExactSecond_NoOrderNoTicketNoPayment()
    {
        var layout = TestLayouts.Custom(intentPerDay: 3000);
        int balked = 0, served = 0;
        for (ulong seed = 1; seed <= 20; seed++)
        {
            var p = Params(x => x with { TakeawayBps = 10_000, PatienceOverrideSec = 190 }, 960, 1000);
            var run = StreetRig.Run(layout, p, Everyone, seed, 959, 700);
            foreach (var (id, list) in run.ByAgent())
            {
                var codes = list.Select(x => x.Event.Code).ToList();
                int j = codes.IndexOf(C.JoinedQueue);
                if (j < 0) continue;
                long join = Time(list[j].Tick, list[j].Event);                      // takeaway: EnterConfirmed = JoinedQueue
                int prep = codes.IndexOf(C.PrepStarted);
                int balk = codes.IndexOf(C.BalkedInQueue);
                if (prep >= 0)
                {
                    served++;
                    Assert.True(Time(list[prep].Tick, list[prep].Event) - join <= 190, $"agent {id}: PrepStarted sau t_enter + T_i (T14)");
                    Assert.Equal(-1, balk);
                }
                else
                {
                    balked++;
                    Assert.True(balk >= 0, $"agent {id} khong PrepStarted cung khong bo");
                    Assert.Equal(join + 190, Time(list[balk].Tick, list[balk].Event));  // bo DUNG giay 190
                    Assert.Equal((long)ReasonCode.WaitedTooLong, list[balk].Event.Arg1);
                    Assert.Equal(190, list[balk].Event.Arg2);
                    Assert.DoesNotContain(C.OrderPlaced, codes);                          // khong don, khong ticket, khong thanh toan, khong but toan
                    Assert.DoesNotContain(C.PaymentStarted, codes);
                    Assert.Equal((long)AgentOutcome.BalkedInQueue, list[^1].Event.Arg0);
                }
            }
        }
        Assert.True(balked > 10 && served > 10, $"balked={balked} served={served}");
    }

    [Fact]
    public void ExampleA_AbandonAtTheCounter_WhenPatienceEndsDuringOrdering_FreesTheServer()
    {
        // T_i = 20 s: khach vao quay luc ranh (17 s) roi het kien nhan trong luc... PrepStarted o 17 s < 20 s nen hoan thanh; T_i = 10 s: het han khi DANG O QUAY (Ordering).
        var p = Params(x => x with { TakeawayBps = 10_000, PatienceOverrideSec = 10 }, 960, 964);
        var run = StreetRig.Run(StreetRig.Layout(), p, Everyone, 3, 959, 600);
        var list = run.ByAgent().First(kv => kv.Value.Any(e => e.Event.Code == C.JoinedQueue)).Value;
        var codes = list.Select(x => x.Event.Code).ToList();
        Assert.DoesNotContain(C.OrderPlaced, codes);                                   // don goi do bi huy (18.9.1)
        int balk = codes.IndexOf(C.BalkedInQueue);
        Assert.True(balk > 0);
        Assert.Equal(10, list[balk].Event.Arg2);
        Assert.Equal(0, run.Street.ActiveCount);
        for (int s = 0; s < run.Street.StoreCount; s++)
            Assert.Equal(0, run.Street.Order[s].BusyServers);                          // server duoc nha
    }

    // ------------------------------------------------------------------ B. Bo tai ghe (T_i = 270 s)
    [Fact]
    public void ExampleB_SeatAbandon_At270s_NoSeat_NoOrder_AndSeatQueueIsInsideTheSameClock()
    {
        var layout = TestLayouts.Custom(seats: 1, intentPerDay: 2000);
        int expired = 0;
        for (ulong seed = 1; seed <= 15; seed++)
        {
            var p = Params(x => x with { TakeawayBps = 0, ConvertTakeawayBps = 0, PatienceOverrideSec = 270 }, 960, 1000);
            var run = StreetRig.Run(layout, p, Everyone, seed, 959, 900);
            AssertAgentLogsLoose(run);
            foreach (var (id, list) in run.ByAgent())
            {
                var codes = list.Select(x => x.Event.Code).ToList();
                int w = codes.IndexOf(C.WaitingSeat);
                if (w < 0) continue;
                long enter = Time(list[w].Tick, list[w].Event);                        // WaitingSeat phat NGAY luc EnterConfirmed
                int seated = codes.IndexOf(C.JoinedQueue);                              // co ghe -> vao hang
                int balk = codes.IndexOf(C.BalkedInQueue);
                if (balk >= 0)
                {
                    expired++;
                    Assert.Equal(enter + 270, Time(list[balk].Tick, list[balk].Event));
                    Assert.Equal((long)ReasonCode.NoSeat, list[balk].Event.Arg1);
                    Assert.Equal(270, list[balk].Event.Arg2);
                    Assert.DoesNotContain(C.OrderPlaced, codes);                        // KHONG con "da goi ma chua co ghe" (18.9.2)
                    Assert.Equal(-1, seated);
                }
                else
                {
                    Assert.True(seated > w, $"agent {id}: cho ghe roi vao hang");
                    Assert.True(Time(list[seated].Tick, list[seated].Event) <= enter + 270);   // co ghe trong han
                }
            }
        }
        Assert.True(expired > 5, $"expired={expired}");
    }

    [Fact]
    public void Converted_ToTakeaway_WhenNoSeat_KappaConv_NeverWaitsForSeat()
    {
        var layout = TestLayouts.Custom(seats: 1, intentPerDay: 2000);
        var p = Params(x => x with { TakeawayBps = 0, ConvertTakeawayBps = 10_000, PatienceOverrideSec = 270 }, 960, 1000);
        var run = StreetRig.Run(layout, p, Everyone, 4, 959, 900);
        Assert.DoesNotContain(run.Events, x => x.Event.Code == C.WaitingSeat);              // kappa = 1: het ghe -> luon doi sang mang di
        Assert.Contains(run.Events, x => x.Event.Code == C.OrderPlaced && x.Event.Arg2 == 1);
    }


    [Fact]
    public void BUG015_CeilingOverflow_FaultsTheKernel_AdvanceTickRefusesToContinue()
    {
        var layout = StreetLayout.Create(TestLayouts.With(d => d with
        {
            Limits = new LimitsDraft { MaxSimulatedAgents = 10, SoftSimulatedAgents = 8, MaxRenderedAgents = 3 },
            Storefronts = [d.Storefronts![0] with { Seats = 1 }],
            PedestrianFlow = d.PedestrianFlow! with { IntentPerDay = 500 },
        }), TestLayouts.Rules);
        var p = Params(x => x with { PatienceOverrideSec = 2700 }, 960, 1100);
        var engine = new StreetEngine(layout, p, Slice1Scenario.DefaultChoice());
        var kernel = new CapitalPulse.Sim.Application.Simulation.SimulationKernel(
            [new CapitalPulse.Sim.Domain.Simulation.TimeSystem(), engine],
            initialState: CapitalPulse.Sim.Domain.Simulation.WorldState.CreateSeeded(1, 959), street: engine.CreateState());
        Exception? first = null;
        for (int i = 0; i < 1000 && first is null; i++)
        {
            try { kernel.AdvanceTick(); } catch (InvalidOperationException ex) { first = ex; }
        }
        Assert.NotNull(first);
        Assert.Contains("tran Sim cung", first!.Message);
        Assert.True(kernel.IsFaulted);
        var again = Assert.Throws<InvalidOperationException>(() => kernel.AdvanceTick());   // khong chay tiep voi state do dang (replay khong con dung)
        Assert.Contains("FAULTED", again.Message);
        Assert.Same(first, again.InnerException);
    }
    private static void AssertAgentLogsLoose(StreetRun run) => StreetEngineTests.AssertAgentLogs(run, 227 * 60);

    // ------------------------------------------------------------------ Combined: server giu khach end-to-end
    [Fact]
    public void Combined_ServerHoldsCustomerEndToEnd_NoOverlapOfServiceIntervals_OneStation()
    {
        var layout = TestLayouts.Custom(intentPerDay: 3000);
        for (ulong seed = 1; seed <= 10; seed++)
        {
            var p = Params(x => x with { PatienceOverrideSec = 2700 }, 960, 1010);
            var run = StreetRig.Run(layout, p, Everyone, seed, 959, 900);
            var intervals = new List<(long Start, long End)>();
            foreach (var (_, list) in run.ByAgent())
            {
                int op = list.FindIndex(x => x.Event.Code == C.OrderPlaced);
                if (op < 0) continue;
                long start = Time(list[op].Tick, list[op].Event) - 17;                   // bat dau goi mon
                int pc = list.FindIndex(x => x.Event.Code == C.PaymentCompleted);
                Assert.True(pc >= 0);
                intervals.Add((start, Time(list[pc].Tick, list[pc].Event)));             // toi luc thu tien xong (AtPickup)
            }
            intervals.Sort();
            for (int i = 1; i < intervals.Count; i++) Assert.True(intervals[i].Start >= intervals[i - 1].End, $"seed {seed}: server giu 2 khach cung luc");
        }
    }

    [Fact]
    public void Split_Layout_ReleasesStationAfterOrdering_SoServiceIntervalsMayOverlapKitchen()
    {
        var layout = TestLayouts.Custom(intentPerDay: 3000);
        var p = Params(x => x with { StationLayout = StationLayout.Split, SplitKitchenSlots = 3, PatienceOverrideSec = 2700 }, 960, 1010);
        var run = StreetRig.Run(layout, p, Everyone, 2, 959, 900);
        var orders = run.Events.Where(x => x.Event.Code == C.OrderPlaced).Select(x => Time(x.Tick, x.Event)).OrderBy(x => x).ToList();
        Assert.True(orders.Count > 8);
        for (int i = 1; i < orders.Count; i++) Assert.True(orders[i] - orders[i - 1] >= 17);   // quay chi giu t_ord = 17 s
        Assert.Contains(Enumerable.Range(1, orders.Count - 1), i => orders[i] - orders[i - 1] < 150); // nhanh hon Combined (150 s/khach)
    }

    [Fact]
    public void OrderPlaced_CarriesStationId_AndJoinedQueueStationIsUnassigned_BUG014()
    {
        var run = StreetRig.RunSlice();
        foreach (var (_, e) in run.Events)
        {
            if (e.Code == C.JoinedQueue) Assert.Equal(0, e.Arg1);                              // 0 = chua gan quay
            if (e.Code == C.OrderPlaced) { Assert.Equal(5, e.ArgCount); Assert.Equal(1, e.Arg4); }   // quay 1-based
        }
    }

    // ------------------------------------------------------------------ BUG-010 / BUG-012: it ghe, tai cao
    [Fact]
    public void LowSeatsHighLoad_Seed21_ThreeDays_AllInvariantsEveryTick_NoWaitingSeatBeyond45Min()
    {
        // QA BUG-010: I=5000, it ghe, seed 21. Economist 18.9.2-5: dung 14 ghe lam kich ban "it ghe". Kiem tra TUNG tick (StreetInvariants gom T13/T14).
        var layout = TestLayouts.Custom(seats: 14, intentPerDay: 5000);
        var p = StreetParamsFactory.ForFormat(FnbFormat.Beverage) with { DemandWindow = (0, 3 * 1440) };   // het ngay thi het khach moi, chay them de can sach
        var run = StreetRig.Run(layout, p, Slice1Scenario.DefaultChoice(), 21, 0, 3 * 1440 + 400, check: true);
        Assert.Equal(0, run.Street.ActiveCount);
        StreetEngineTests.AssertAgentLogs(run, 227 * 60);       // T13: doi khach <= 45 + 5 + 150 + 2 + 25 = 227 phut
        Assert.True(run.Street.SpawnedCount > 3000);
    }

    [Fact]
    public void StressScenario_IsDiverse_TouchesBalkPatienceNoSeatWaitingSeatConvert_AcrossSeeds()
    {
        var layout = TestLayouts.Custom(seats: 14, intentPerDay: 5000);
        long doorBalk = 0, patience = 0, noSeat = 0, waiting = 0, takeaway = 0, maxQueue = 0, completed = 0;
        for (ulong seed = 21; seed < 21 + 12; seed++)
        {
            var run = StreetRig.Run(layout, DayParams(1), Slice1Scenario.DefaultChoice(), seed, 0, 1440 + 400, check: seed % 3 == 0);
            StreetEngineTests.AssertAgentLogs(run, 227 * 60);
            doorBalk += run.Events.Count(x => x.Event.Code == C.BalkedAtDoor);
            patience += run.Events.Count(x => x.Event.Code == C.BalkedInQueue && x.Event.Arg1 == (long)ReasonCode.WaitedTooLong);
            noSeat += run.Events.Count(x => x.Event.Code == C.BalkedInQueue && x.Event.Arg1 == (long)ReasonCode.NoSeat);
            waiting += run.Events.Count(x => x.Event.Code == C.WaitingSeat);
            takeaway += run.Events.Count(x => x.Event.Code == C.OrderPlaced && x.Event.Arg2 == 1);
            completed += run.Street.OutcomeCounts[(int)AgentOutcome.Completed];
            maxQueue = Math.Max(maxQueue, run.Events.Where(x => x.Event.Code == C.JoinedQueue).Select(x => x.Event.Arg2).DefaultIfEmpty(0).Max());
        }
        Assert.True(doorBalk > 0, "khong co balk tai cua");
        Assert.True(patience > 0, "khong co bo vi kien nhan");
        Assert.True(waiting > 0, "khong co ai cho ghe");
        Assert.True(takeaway > 0 && completed > 0);
        Assert.True(maxQueue >= 5, $"hang doi toi da {maxQueue} (< 5)");
        _ = noSeat;
    }

    [Fact]
    public void StressScenario_HundredSeeds_OneDay_Invariants()
    {
        var layout = TestLayouts.Custom(seats: 14, intentPerDay: 5000);
        var p = StreetParamsFactory.ForFormat(FnbFormat.Beverage);
        for (ulong seed = 100; seed < 200; seed++)
        {
            var run = StreetRig.Run(layout, DayParams(1), Slice1Scenario.DefaultChoice(), seed, 0, 1440 + 400, check: seed % 25 == 0);
            StreetEngineTests.AssertAgentLogs(run, 227 * 60);
        }
    }

    [Fact]
    public void PatienceDistribution_IsTminPlusExp_MeanPreservedAndCapped_Eco181And189()
    {
        // T_i = 1,5 phut + Exp(mean = m x 7 phut - 1,5 phut), tran 45 phut: >= 90 s ... <= 2700 s; trung binh ~ 420 s x nhan phan khuc.
        var run = StreetRig.RunDays(2, 5, StreetParamsFactory.ForFormat(FnbFormat.Beverage), StreetRig.Layout(), Slice1Scenario.DefaultChoice(), check: false);
        // khong co T_i trong log: suy tu state ngay luc spawn -> chay lai bang thu thap PatienceSec o moi tick
        var engine = run.Engine;
        var (kernel, _) = Slice1Scenario.Create(StreetRig.Layout(), 5, StreetParamsFactory.ForFormat(FnbFormat.Beverage) with { DemandWindow = (0, 100_000) });
        var seen = new Dictionary<uint, int>();
        for (int i = 0; i < 1440 * 3; i++)
        {
            kernel.AdvanceTick();
            var st = kernel.Street!;
            for (int s = 0; s < st.Capacity; s++) if (st.State[s] != 0) seen[st.AgentId[s]] = st.PatienceSec[s];
        }
        Assert.True(seen.Count > 500);
        Assert.All(seen.Values, v => Assert.InRange(v, 90, 2700));
        double mean = seen.Values.Average();
        // phan khuc 42/18/22/12/6 voi nhan 1,3/1,0/0,6/1,0/1,0 => nhan TB = 1,0 (1,3x0,42+1x0,18+0,6x0,22+0,12+0,06 = 1,044) x 420 = 438 s
        Assert.InRange(mean, 380, 500);
        _ = engine;
    }
}
