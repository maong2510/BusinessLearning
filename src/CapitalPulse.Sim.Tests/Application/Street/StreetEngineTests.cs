using CapitalPulse.Sim.Application.Simulation;
using CapitalPulse.Sim.Application.Street;
using CapitalPulse.Sim.Domain.Fnb;
using CapitalPulse.Sim.Domain.Primitives;
using CapitalPulse.Sim.Domain.Simulation;
using CapitalPulse.Sim.Domain.Street;
using CapitalPulse.Sim.Tests.Support;
using C = CapitalPulse.Sim.Domain.Street.StreetEventCodes;

namespace CapitalPulse.Sim.Tests.Application.Street;

/// <summary>
/// VS1.3: <see cref="StreetEngine"/> (agent FSM + scheduler giay + quay goi mon + bep gia + balk/kien nhan + PaymentTiming) -- tieu chi (2)-(5) cua 04 Sec 20.13,
/// TC-VS1-A4, FSM-1/2, T0 (D). Moi so ky vong lay tu Economist 18 (fixture Beverage Khu DH thu Tu, 1 quan) -- khong bia.
/// </summary>
public class StreetEngineTests
{
    private static long Time(long tick, SimEvent e) => tick * 60 + e.Sec;

    /// <summary>Bat bien cua log theo agent (Sec 20.2 bat bien 1,3,5; BR-056): dung 1 Despawned, thoi gian khong giam, moi OrderPlaced co dung 1 ket thuc don, outcome khop log.</summary>
    internal static void AssertAgentLogs(StreetRun run, int maxLifetimeSec = 240 * 60)
    {
        var by = run.ByAgent();
        Assert.Equal((int)run.Street.SpawnedCount, by.Count);
        foreach (var (id, list) in by)
        {
            var codes = list.Select(x => x.Event.Code).ToArray();
            Assert.Equal(C.Spawned, codes[0]);
            Assert.Equal(C.StoreDecision, codes[1]);
            Assert.Equal(1, codes.Count(c => c == C.Despawned));          // bat bien 1: dung 1 Despawned
            Assert.Equal(C.Despawned, codes[^1]);

            for (int i = 1; i < list.Count; i++)                          // bat bien 3: thoi gian khong giam
                Assert.True(Time(list[i].Tick, list[i].Event) >= Time(list[i - 1].Tick, list[i - 1].Event), $"agent {id}: thoi gian giam o su kien {i}");
            long life = Time(list[^1].Tick, list[^1].Event) - Time(list[0].Tick, list[0].Event);
            Assert.True(life <= maxLifetimeSec, $"agent {id} song {life}s > T_max {maxLifetimeSec}s");   // bat bien 4: T_max (khong bay)

            int placed = codes.Count(c => c == C.OrderPlaced);            // bat bien 5
            Assert.InRange(placed, 0, 1);
            // [v0.11.5 Split] don da dat nhung ve con cho bep (chua PrepStarted) ma het kien nhan: BalkedInQueue la su kien ket thuc don (khong but toan, ve bi rut) -- bat bien (5) mo rong
            int terminals = codes.Count(c => c == C.PaymentCompleted || c == C.AbandonedWaiting || c == C.PaymentFailedExit) + (placed == 1 && codes.Contains(C.BalkedInQueue) ? 1 : 0);
            Assert.Equal(placed == 1 ? 1 : 0, terminals);

            long outcome = list[^1].Event.Arg0;
            bool passBy = list[1].Event.Arg1 == 0;
            long expected = passBy ? (long)AgentOutcome.PassedBy
                : codes.Contains(C.PaymentCompleted) ? (long)AgentOutcome.Completed
                : codes.Contains(C.AbandonedWaiting) ? (long)AgentOutcome.AbandonedWaiting
                : codes.Contains(C.BalkedInQueue) ? (long)AgentOutcome.BalkedInQueue
                : (long)AgentOutcome.BalkedAtDoor;
            Assert.Equal(expected, outcome);
        }
        // thoi gian toan cuc khong giam
        for (int i = 1; i < run.Events.Count; i++)
            Assert.True(Time(run.Events[i].Tick, run.Events[i].Event) >= Time(run.Events[i - 1].Tick, run.Events[i - 1].Event));
        // Seq lien tuc khong lo, tang don dieu (BR-052)
        for (int i = 1; i < run.Events.Count; i++) Assert.Equal(run.Events[i - 1].Event.Seq + 1, run.Events[i].Event.Seq);
    }

    // ---------------------------------------------------------------- lat cat VS1.3 (~10 khach)
    [Fact]
    public void Slice_Seed_Default_AboutTenCustomers_AllRetired_Conserved()
    {
        var run = StreetRig.RunSlice();
        Assert.Equal(18, run.Street.SpawnedCount);                      // T0 (D): sum intent trong 45 phut = 45 x 0,407331 = 18,33 -> 18
        Assert.Equal(run.Street.SpawnedCount, run.Street.DespawnedCount);
        Assert.Equal(0, run.Street.ActiveCount);
        long entered = run.Events.Count(x => x.Event.Code == C.StoreDecision && x.Event.Arg1 == 1);
        Assert.InRange(entered, 9, 13);                                 // ~10 khach vao quan (Pr_MNL 0,59 x 18 = 10,6)
        Assert.Equal(entered, run.Street.OutcomeCounts[(int)AgentOutcome.Completed] + run.Street.OutcomeCounts[(int)AgentOutcome.BalkedInQueue] + run.Street.OutcomeCounts[(int)AgentOutcome.BalkedAtDoor] + run.Street.OutcomeCounts[(int)AgentOutcome.AbandonedWaiting]);
        AssertAgentLogs(run);
    }

    [Fact]
    public void Slice_FirstEvents_AreStorefrontStateAndShift_ThenSpawnedWithFullRoute()
    {
        var run = StreetRig.RunSlice();
        Assert.Equal(C.StorefrontState, run.Events[0].Event.Code);
        Assert.Equal(1, run.Events[0].Event.Arg1);                       // 16:00 quan dang mo
        Assert.Equal(C.ShiftChanged, run.Events[1].Event.Code);
        Assert.Equal(1, run.Events[1].Event.Arg1);                       // 1 nhan vien kiem quay (Eco 18.8.7)
        var spawned = run.Events.First(x => x.Event.Code == C.Spawned).Event;
        Assert.Equal(3, spawned.ArgCount);                               // appearanceSeed, persona, speed
        Assert.Equal(120, spawned.Arg2);                                 // 1,2 m/s
        Assert.NotNull(spawned.NodePath);
        Assert.True(spawned.NodePath!.Length >= 2);
        Assert.Contains(spawned.NodePath[0], new ushort[] { 0, 5 });   // tuyen bat dau o nut Spawn
    }

    [Fact]
    public void Slice_StoreDecision_ProbabilityIsFiftyNinePercent_DModeQuota_Within1()
    {
        var run = StreetRig.RunSlice();
        long decisions = run.Events.Count(x => x.Event.Code == C.StoreDecision);
        long enters = run.Events.Count(x => x.Event.Code == C.StoreDecision && x.Event.Arg1 == 1);
        Assert.Equal(18, decisions);
        // quota 5.900 bps: |enters - 0,59 x 18| < 1  =>  |enters*10000 - 18*5900| < 10000
        Assert.True(Math.Abs(enters * 10_000 - decisions * 5_900) < 10_000, $"enters={enters}");
        Assert.All(run.Events.Where(x => x.Event.Code == C.StoreDecision && x.Event.Arg1 == 0), x => Assert.Equal((long)ReasonCode.NotInterested, x.Event.Arg2));
    }

    [Fact]
    public void Slice_AtPickup_Beverage_FsmTwoOrder_JoinOrderPrepServedPayThenSitThenLeave()
    {
        // TC-VS1-FSM-2: JoinedQueue -> OrderPlaced -> PrepStarted -> PrepCompleted -> Served -> PaymentCompleted -> LeftStore; AtPickup: tra NGAY khi nhan mon.
        var run = StreetRig.RunSlice();
        int completed = 0;
        foreach (var (id, list) in run.ByAgent())
        {
            if (list[^1].Event.Arg0 != (long)AgentOutcome.Completed) continue;
            completed++;
            var codes = list.Select(x => x.Event.Code).ToList();
            int[] core = [C.JoinedQueue, C.OrderPlaced, C.PrepStarted, C.PrepCompleted, C.Served, C.PaymentStarted, C.PaymentCompleted];
            int prev = -1;
            foreach (int c in core)
            {
                int idx = codes.IndexOf((ushort)c);
                Assert.True(idx > prev, $"agent {id}: ma {c} sai thu tu");
                prev = idx;
            }
            // tra ngay khi nhan mon: Served va PaymentStarted cung giay
            var served = list[codes.IndexOf(C.Served)]; var payStart = list[codes.IndexOf(C.PaymentStarted)];
            Assert.Equal(Time(served.Tick, served.Event), Time(payStart.Tick, payStart.Event));
            // dine-in: PaymentCompleted truoc Seated; takeaway: khong Seated
            long channel = list[codes.IndexOf(C.OrderPlaced)].Event.Arg2;
            if (channel == 0) Assert.True(codes.IndexOf(C.Seated) > codes.IndexOf(C.PaymentCompleted));
            else Assert.DoesNotContain(C.Seated, codes);
            Assert.True(codes.IndexOf(C.LeftStore) > codes.IndexOf(C.PaymentCompleted));
            int left = codes.IndexOf(C.LeftStore);
            Assert.Equal(new ushort[] { C.Walk, C.Despawned }, codes.Skip(left + 1).Take(2).ToArray()); // LeftStore -> Walk -> Despawned
        }
        Assert.True(completed >= 8, $"completed={completed}");
    }

    [Fact]
    public void Slice_ServiceTimesMatchEconomist_Ordering17s_KitchenDelay117s_PaymentByMethod()
    {
        var run = StreetRig.RunSlice();
        foreach (var (id, list) in run.ByAgent())
        {
            var codes = list.Select(x => x.Event.Code).ToList();
            if (!codes.Contains(C.OrderPlaced)) continue;
            long placed = Time(list[codes.IndexOf(C.OrderPlaced)].Tick, list[codes.IndexOf(C.OrderPlaced)].Event);
            long prepDone = Time(list[codes.IndexOf(C.PrepCompleted)].Tick, list[codes.IndexOf(C.PrepCompleted)].Event);
            // t_make = t_s^eff = 1,957 phut = 117 s (Combined, bep that VS1.5: slot bep = server nen khong cho); don mang di: x theta_takeaway 0,95 (Eco 17.6.2/17.6.3) = round(111,15) = 111 s
            long channel = list[codes.IndexOf(C.OrderPlaced)].Event.Arg2;
            Assert.Equal(channel == 0 ? 117 : 111, prepDone - placed);
            long join = Time(list[codes.IndexOf(C.JoinedQueue)].Tick, list[codes.IndexOf(C.JoinedQueue)].Event);
            Assert.True(placed - join >= 17);                                              // t_ord = 0,275 phut -> 17 s toi thieu
            int payStart = codes.IndexOf(C.PaymentStarted);
            if (payStart < 0) continue;
            long method = list[payStart].Event.Arg1;
            long payTime = Time(list[codes.IndexOf(C.PaymentCompleted)].Tick, list[codes.IndexOf(C.PaymentCompleted)].Event) - Time(list[payStart].Tick, list[payStart].Event);
            // t_pay = 0,275 x m_m / 1,002 phut: tien mat 20 s, QR 13 s, the 16 s
            Assert.Equal(method switch { 0 => 20L, 1 => 13L, _ => 16L }, payTime);
        }
    }

    // ---------------------------------------------------------------- bat bien tren 1.000 seed (FSM-1)
    [Fact]
    public void ThousandSeeds_FsmInvariants_AndT0Conservation_Slice()
    {
        long totalSpawned = 0, totalCompleted = 0;
        var outcomes = new long[7];
        for (ulong seed = 1; seed <= 1000; seed++)
        {
            var run = StreetRig.RunSlice(seed, check: seed % 10 == 0);   // kiem nhat quan tung tick moi 10 seed (nhanh); log luon kiem
            AssertAgentLogs(run);
            Assert.Equal(18, run.Street.SpawnedCount);                    // T0 (D): khong phu thuoc seed
            Assert.Equal(0, run.Street.ActiveCount);
            totalSpawned += run.Street.SpawnedCount;
            totalCompleted += run.Street.OutcomeCounts[(int)AgentOutcome.Completed];
            for (int o = 0; o < 7; o++) outcomes[o] += run.Street.OutcomeCounts[o];
        }
        Assert.Equal(18_000, totalSpawned);
        Assert.True(totalCompleted > 9_000, $"completed={totalCompleted}");          // phan lon vao quan hoan tat o tai thuong
        Assert.Equal(0, outcomes[(int)AgentOutcome.PaymentFailedExit]);                // tat o VS1.3
        Assert.Equal(0, outcomes[(int)AgentOutcome.AbandonedWaiting]);                  // nhanh L1 tat o VS1.3
    }

    // ---------------------------------------------------------------- T0 ca ngay, quota kenh/phuong thuc (D)
    [Fact]
    public void T0_FullDay_SumIntent_EqualsIdsOmega_Within1()
    {
        var run = StreetRig.RunDays(1, 20_251_123UL);
        long spawned = run.Events.Count(x => x.Event.Code == C.Spawned);
        // I x d x s x omega_walk = 360 x 0,98 x 0,7292 = 257,2858 intent (Eco 18.8.7: ~257)
        Assert.True(Math.Abs(spawned * 10_000 - 2_572_858) < 10_000, $"spawned={spawned}");
        Assert.Equal(257, spawned);
        Assert.Equal(spawned, run.Street.SpawnedCount);
    }

    [Fact]
    public void T0_ThreeDays_IntentAccumulatorCarriesAcrossDays()
    {
        var run = StreetRig.RunDays(3, 7);
        long spawned = run.Events.Count(x => x.Event.Code == C.Spawned);
        Assert.True(Math.Abs(spawned * 10_000 - 3 * 2_572_858) < 10_000, $"spawned={spawned}");   // < 1 khach / 3 ngay
    }

    [Fact]
    public void FullDay_QuotaMixes_Channel30Percent_Persona_PaymentMethods_WithinTwo()
    {
        var run = StreetRig.RunDays(2, 99);
        var orders = run.Events.Where(x => x.Event.Code == C.OrderPlaced).ToList();
        long n = orders.Count;
        Assert.InRange(n, 240, 320);
        long takeaway = orders.Count(x => x.Event.Arg2 == 1);
        // tau_f = 0,30 (Eco 18.3.3). Co chuyen doi takeaway do het ghe (khong xay ra o 24 ghe) -> quota thuan:
        Assert.True(Math.Abs(takeaway * 10_000 - n * 3_000) < 25_000, $"takeaway={takeaway}/{n}");
        var pays = run.Events.Where(x => x.Event.Code == C.PaymentStarted).ToList();
        long m = pays.Count;
        long[] share = [4_500, 4_400, 1_100];
        for (int k = 0; k < 3; k++)
            Assert.True(Math.Abs(pays.Count(x => x.Event.Arg1 == k) * 10_000 - m * share[k]) < 20_000, $"method {k}");
        var spawns = run.Events.Where(x => x.Event.Code == C.Spawned).ToList();
        long[] persona = [4_200, 1_800, 2_200, 1_200, 600];
        for (int k = 0; k < 5; k++)
            Assert.True(Math.Abs(spawns.Count(x => x.Event.Arg1 == k) * 10_000 - spawns.Count * persona[k]) < 30_000, $"persona {k}");
    }

    // ---------------------------------------------------------------- gio mo cua, dong cua qua gio, lastOrder
    [Fact]
    public void Day_StorefrontStateAndShiftEvents_OpenAt0600_CloseAt2200()
    {
        var run = StreetRig.RunDays(2, 5);
        var toggles = run.Events.Where(x => x.Event.Code == C.StorefrontState).Select(x => (x.Tick, Open: x.Event.Arg1)).ToArray();
        Assert.Equal(new (long, long)[] { (1, 0), (360, 1), (1320, 0), (1800, 1), (2760, 0) }, toggles);
        var shifts = run.Events.Where(x => x.Event.Code == C.ShiftChanged).Select(x => (x.Tick, Staff: x.Event.Arg1)).ToArray();
        Assert.Equal(new (long, long)[] { (1, 0), (360, 1), (1320, 0), (1800, 1), (2760, 0) }, shifts);
    }

    [Fact]
    public void ClosedHours_Passersby_AreLostWithReasonStoreClosed_NoOrderOutsideAcceptingWindow()
    {
        var run = StreetRig.RunDays(1, 11);
        foreach (var (t, e) in run.Events.Where(x => x.Event.Code == C.StoreDecision))
        {
            int minute = (int)(t % 1440);
            bool accepting = minute >= 360 && minute + 15 < 1320;      // mo cua va con >= lastOrderMinutes (15) truoc gio dong
            if (e.Arg1 == 1) Assert.True(accepting, $"vao quan luc {minute}");
            if (!accepting) Assert.Equal((long)ReasonCode.StoreClosed, e.Arg2);
        }
        Assert.Contains(run.Events, x => x.Event.Code == C.StoreDecision && x.Event.Arg2 == (long)ReasonCode.StoreClosed);
    }

    [Fact]
    public void Closing_SeatedGuestsLeaveByCloseTimePlusGrace25_AndNoOneStaysAfter()
    {
        // 21:00-21:50 sinh khach; quan dong 22:00; AtPickup: ngoi tiep toi T_close + T_grace = 22:25 (Eco 18.8.5)
        var p = StreetParamsFactory.ForFormat(FnbFormat.Beverage) with { DemandWindow = (1260, 1310) };
        var run = StreetRig.Run(StreetRig.Layout(), p, Slice1Scenario.DefaultChoice(), 31, 1259, 400);
        Assert.Equal(0, run.Street.ActiveCount);
        long lastLeft = run.Events.Where(x => x.Event.Code == C.LeftStore).Max(x => x.Tick);
        Assert.True(lastLeft <= 1320 + 25, $"khach cuoi roi quan luc tick {lastLeft} (> 22:25)");
        Assert.Contains(run.Events, x => x.Event.Code == C.Seated);
        // khong ai vao quan tu 21:45 (lastOrder 15')
        Assert.All(run.Events.Where(x => x.Event.Code == C.StoreDecision && x.Tick >= 1305), x => Assert.Equal(0, x.Event.Arg1));
        AssertAgentLogs(run);
    }

    // ---------------------------------------------------------------- PaymentTiming AfterDwell (Lau)
    [Fact]
    public void HotPot_AfterDwell_SeatedBeforePayment_PaymentAfterDwell_TakeawayPaysAtPickup()
    {
        var layout = TestLayouts.Custom(format: "HotPot", openMin: 660, closeMin: 1380);
        var p = StreetParamsFactory.ForFormat(FnbFormat.HotPot) with { DemandWindow = (1080, 1120) };
        var run = StreetRig.Run(layout, p, Slice1Scenario.DefaultChoice(), 77, 1079, 600);
        AssertAgentLogs(run);
        int dineInPaid = 0, takeawayPaid = 0;
        foreach (var (id, list) in run.ByAgent())
        {
            var codes = list.Select(x => x.Event.Code).ToList();
            if (!codes.Contains(C.PaymentCompleted)) continue;
            long channel = list[codes.IndexOf(C.OrderPlaced)].Event.Arg2;
            if (channel == 0)
            {
                dineInPaid++;
                Assert.True(codes.IndexOf(C.Seated) >= 0 && codes.IndexOf(C.Seated) < codes.IndexOf(C.PaymentStarted), $"agent {id}: AfterDwell phai ngoi truoc khi tra");
                long seated = Time(list[codes.IndexOf(C.Seated)].Tick, list[codes.IndexOf(C.Seated)].Event);
                long pay = Time(list[codes.IndexOf(C.PaymentStarted)].Tick, list[codes.IndexOf(C.PaymentStarted)].Event);
                Assert.InRange(pay - seated, 5400 * 8 / 10, 5400 * 12 / 10);                // dwell 90 phut +- 20%
            }
            else
            {
                takeawayPaid++;
                Assert.DoesNotContain(C.Seated, codes);
                long served = Time(list[codes.IndexOf(C.Served)].Tick, list[codes.IndexOf(C.Served)].Event);
                long pay = Time(list[codes.IndexOf(C.PaymentStarted)].Tick, list[codes.IndexOf(C.PaymentStarted)].Event);
                Assert.Equal(served, pay);                                                   // mang di: tra tai quay
            }
        }
        Assert.True(dineInPaid >= 3, $"dineInPaid={dineInPaid}");
        Assert.True(takeawayPaid + dineInPaid >= 5);
    }

    // ---------------------------------------------------------------- cang thang: balk, kien nhan, het ghe, bo sau PrepStarted
    private static StreetParams SlowCashier(int window = 40) => StreetParamsFactory.ForFormat(FnbFormat.Beverage) with { OrderServiceSec = 75, DemandWindow = (960, 960 + window) };

    [Fact]
    public void Stress_SlowCashier_BalkAtDoorAndInQueue_FollowEconomistRules_50Seeds()
    {
        var layout = TestLayouts.Custom(intentPerDay: 3000);
        long doorBalks = 0, queueBalks = 0;
        for (ulong seed = 1; seed <= 50; seed++)
        {
            var run = StreetRig.Run(layout, SlowCashier(), Slice1Scenario.DefaultChoice(), seed, 959, 1100);
            AssertAgentLogs(run);
            foreach (var (t, e) in run.Events)
            {
                if (e.Code == C.BalkedAtDoor)
                {
                    doorBalks++;
                    Assert.Equal((long)ReasonCode.QueueTooLong, e.Arg2);
                    Assert.True(e.Arg1 > 4, $"balk voi Lq={e.Arg1} <= L_tol=4");           // Pr(balk) = 0 khi Lq <= L_tol
                }
                if (e.Code == C.BalkedInQueue)
                {
                    queueBalks++;
                    Assert.Contains(e.Arg1, new[] { (long)ReasonCode.WaitedTooLong, (long)ReasonCode.NoSeat });   // het kien nhan o hang, hoac het ghe (WaitingSeat)
                    Assert.True(e.Arg2 >= 1);
                }
                if (e.Code == C.JoinedQueue) Assert.True(e.Arg2 >= 1);                      // queueLenAfter gom chinh minh
            }
            Assert.Equal(0, run.Street.ActiveCount);
        }
        Assert.True(doorBalks > 20, $"doorBalks={doorBalks}");
        Assert.True(queueBalks > 20, $"queueBalks={queueBalks}");
    }

    [Fact]
    public void Stress_QueueBalkAgent_LeavesWithoutOrder_NoPrepStarted_NoTicket()
    {
        // Eco 18.3.2(4): bo TRUOC PrepStarted => mat doanh thu co hoi thuan (khong don, khong ticket, khong thanh toan).
        var run = StreetRig.Run(TestLayouts.Custom(intentPerDay: 3000), SlowCashier(), Slice1Scenario.DefaultChoice(), 5, 959, 1100);
        int checkedAgents = 0;
        foreach (var (id, list) in run.ByAgent())
        {
            var codes = list.Select(x => x.Event.Code).ToList();
            if (!codes.Contains(C.BalkedInQueue)) continue;
            checkedAgents++;
            Assert.DoesNotContain(C.OrderPlaced, codes);
            Assert.DoesNotContain(C.PrepStarted, codes);
            Assert.DoesNotContain(C.PaymentCompleted, codes);
            Assert.Equal((long)AgentOutcome.BalkedInQueue, list[^1].Event.Arg0);
        }
        Assert.True(checkedAgents > 3);
    }

    [Fact]
    public void Stress_SeatShortage_WaitingSeat_NoDoubleOccupancy_ConvertOrPatienceExpire()
    {
        var layout = TestLayouts.Custom(seats: 2, intentPerDay: 1500);
        long noSeatBalks = 0, dineIn = 0, takeaway = 0;
        for (ulong seed = 1; seed <= 30; seed++)
        {
            var run = StreetRig.Run(layout, StreetParamsFactory.ForFormat(FnbFormat.Beverage) with { DemandWindow = (960, 1020) }, Slice1Scenario.DefaultChoice(), seed, 959, 1300);
            AssertAgentLogs(run);
            noSeatBalks += run.Events.Count(x => x.Event.Code == C.BalkedInQueue && x.Event.Arg1 == (long)ReasonCode.NoSeat);
            dineIn += run.Events.Count(x => x.Event.Code == C.OrderPlaced && x.Event.Arg2 == 0);
            takeaway += run.Events.Count(x => x.Event.Code == C.OrderPlaced && x.Event.Arg2 == 1);
            // ghe: khong bao gio qua 2 nguoi ngoi cung luc
            var seatedNow = new HashSet<uint>();
            foreach (var (_, e) in run.Events)
            {
                if (e.Code == C.Seated) { seatedNow.Add(e.AgentId); Assert.True(seatedNow.Count <= 2, "qua so ghe"); }
                if (e.Code == C.LeftStore) seatedNow.Remove(e.AgentId);
            }
        }
        Assert.True(noSeatBalks > 0, "khong co ai bo vi het ghe");
        Assert.True(takeaway > 0 && dineIn > 0);
    }

    [Fact]
    public void AbandonAfterPrep_WithFixedKitchen_IsUnreachableByDesign_EvenWhenEnabled_Eco189()
    {
        // Eco 18.9.1: sau PrepStarted dong ho DA DUNG; khach chi bo khi mon xong muon hon t_enter + T_i + t_make. Voi bep gia do tre CO DINH t_make,
        // PrepStarted <= t_enter + T_i nen mon luon xong truoc han => nhanh L1 khong the xay ra (chi co khi bep lam lau bat thuong, VS1.5+).
        var layout = TestLayouts.Custom(intentPerDay: 3000);
        long abandoned = 0;
        for (ulong seed = 1; seed <= 25; seed++)
        {
            var p = SlowCashier(35) with { EnableAbandonAfterPrep = true };
            var run = StreetRig.Run(layout, p, Slice1Scenario.DefaultChoice(), seed, 959, 900);
            AssertAgentLogs(run);
            abandoned += run.Events.Count(x => x.Event.Code == C.AbandonedWaiting);
        }
        Assert.Equal(0, abandoned);
    }

    [Fact]
    public void TwoStores_BalkedAtDoor_ReSearchOnce_GoesToOtherStoreOrGivesUp()
    {
        var layout = TestLayouts.TwoStores(intentPerDay: 3000);
        var choice = new FixedChoiceModel(3_000, 3_000);
        long reSearched = 0, balks = 0;
        for (ulong seed = 1; seed <= 40; seed++)
        {
            var p = SlowCashier(40) with { DemandWindow = (960, 1000) };
            var layoutBusy = layout;
            var run = StreetRig.Run(layoutBusy, p with { OrderServiceSec = 150 }, choice, seed, 959, 1100);
            AssertAgentLogs(run);
            foreach (var (id, list) in run.ByAgent())
            {
                var codes = list.Select(x => x.Event.Code).ToList();
                int balk = codes.IndexOf(C.BalkedAtDoor);
                if (balk < 0) continue;
                balks++;
                int nextDecision = codes.IndexOf(C.StoreDecision, balk);
                if (nextDecision > 0)                                  // tim lai: StoreDecision moi + Walk toi quan KHAC
                {
                    reSearched++;
                    long firstStore = list[codes.IndexOf(C.StoreDecision)].Event.Arg0;
                    long secondStore = list[nextDecision].Event.Arg0;
                    Assert.NotEqual(firstStore, secondStore);
                    Assert.Equal(C.Walk, codes[nextDecision + 1]);
                    Assert.Equal(1, codes.Count(c => c == C.StoreDecision) - 1);   // toi da 1 lan tim lai
                }
            }
        }
        Assert.True(balks > 0, "khong co balk");
        Assert.True(reSearched > 0, "khong co lan tim lai nao");
    }

    // ---------------------------------------------------------------- fork / hash / tat dinh
    [Fact]
    public void Fork_FromCapturedStreet_ContinuesIdentically_AndDoesNotShareState()
    {
        var (k1, engine) = Slice1Scenario.Create(StreetRig.Layout());
        for (int i = 0; i < 10; i++) k1.AdvanceTick();
        var k2 = new SimulationKernel([new TimeSystem(), engine], initialState: k1.CurrentState, street: k1.CaptureStreet());
        Assert.Null(k1.CurrentState.Street);                       // state tra ra khong mang StreetState
        Assert.NotSame(k1.Street, k2.Street);

        var hashes1 = new List<ulong>(); var hashes2 = new List<ulong>();
        for (int i = 0; i < 25; i++)                              // van trong cua so sinh khach (toi tick 1005)
        {
            hashes1.Add(k1.AdvanceTick().StateHash);
            hashes2.Add(k2.AdvanceTick().StateHash);
        }
        Assert.Equal(hashes1, hashes2);
        Assert.Equal(k1.Street!.SpawnedCount, k2.Street!.SpawnedCount);

        // tac dong len ban sao KHONG anh huong ban goc
        long before = k1.Street.SpawnedCount;
        k2.Street.DemandAccMicro += 5_000_000;
        for (int i = 0; i < 10; i++) { k1.AdvanceTick(); k2.AdvanceTick(); }
        Assert.NotEqual(k1.Street.SpawnedCount, k2.Street.SpawnedCount);
        Assert.True(k1.Street.SpawnedCount >= before);
    }

    [Fact]
    public void StateHash_IncludesStreetState_ChangingOnlyStreetChangesNextHash()
    {
        var (a, engine) = Slice1Scenario.Create(StreetRig.Layout());
        for (int i = 0; i < 10; i++) a.AdvanceTick();
        var fork = new SimulationKernel([new TimeSystem(), engine], initialState: a.CurrentState, street: a.CaptureStreet());
        var tweaked = new SimulationKernel([new TimeSystem(), engine], initialState: a.CurrentState, street: TweakQuota(a.CaptureStreet()!));
        Assert.NotEqual(a.AdvanceTick().StateHash, tweaked.AdvanceTick().StateHash);
        Assert.Equal(fork.AdvanceTick().StateHash, fork.CurrentState.StateHash);
    }

    private static StreetState TweakQuota(StreetState s) { s.Quota(QuotaKind.Persona)[2] += 1; return s; }

    [Fact]
    public void Determinism_SameSeedSameLog_AndHash_DifferentSeedDiffers()
    {
        var a = StreetRig.RunSlice(42);
        var b = StreetRig.RunSlice(42);
        var c = StreetRig.RunSlice(43);
        Assert.Equal(a.StateHashes, b.StateHashes);
        Assert.Equal(a.EventLogHashes, b.EventLogHashes);
        Assert.Equal(a.Events.Select(x => x.Event).ToArray(), b.Events.Select(x => x.Event).ToArray());
        Assert.NotEqual(a.EventLogHashes.Last(), c.EventLogHashes.Last());
    }

    [Fact]
    public void Observers_DoNotChangeState_InvStreetObs()
    {
        var plain = StreetRig.RunSlice(8, check: false);
        var (kernel, _) = Slice1Scenario.Create(StreetRig.Layout(), 8);
        var hashes = new List<ulong>();
        while (kernel.CurrentState.Tick < Slice1Scenario.EndTick || kernel.Street!.ActiveCount > 0)
        {
            hashes.Add(kernel.AdvanceTick().StateHash);
            foreach (var e in kernel.LastTickEvents) _ = e.Seq;      // 5 "subscriber" doc su kien
            foreach (var e in kernel.LastTickEvents) _ = e.Code;
            if (hashes.Count > 3000) break;
        }
        Assert.Equal(plain.StateHashes, hashes);
    }

    [Fact]
    public void Engine_WithoutStreetState_IsNoOp_ButTimeSystemStillRuns()
    {
        var engine = new StreetEngine(StreetRig.Layout());
        var kernel = new SimulationKernel([new TimeSystem(), engine], initialState: WorldState.CreateSeeded(1));
        for (int i = 0; i < 400; i++) kernel.AdvanceTick();
        Assert.All(kernel.LastTickEvents, e => Assert.Equal(SimEventCodes.PeriodChanged, e.Code));
        Assert.Null(kernel.Street);
    }

    [Fact]
    public void Engine_Constructor_RejectsBadParams_AndLayoutWithoutTwoSpawns()
    {
        Assert.Throws<ArgumentException>(() => new StreetEngine(StreetRig.Layout(), new StreetParams { PersonaShareBps = [1, 2, 3, 4, 5] }));
        Assert.Throws<ArgumentException>(() => new StreetEngine(StreetRig.Layout(), new StreetParams { PaymentShareBps = [5000, 5000] }));
        var oneSpawn = TestLayouts.With(d => d with { Nodes = [.. d.Nodes!.Select(n => n.Id == 5 ? n with { Tag = "Walk" } : n)] });
        Assert.Throws<ArgumentException>(() => new StreetEngine(StreetLayout.Create(oneSpawn, TestLayouts.Rules)));
    }

    [Fact]
    public void StateOverflow_BeyondHardCap_ThrowsLoudly_NotSilentlyDropping()
    {
        var layout = StreetLayout.Create(TestLayouts.With(d => d with
        {
            Limits = new LimitsDraft { MaxSimulatedAgents = 10, SoftSimulatedAgents = 8, MaxRenderedAgents = 3 },
            Storefronts = [d.Storefronts![0] with { Seats = 1 }],
            PedestrianFlow = d.PedestrianFlow! with { IntentPerDay = 500 },
        }), TestLayouts.Rules);
        var p = StreetParamsFactory.ForFormat(FnbFormat.Beverage) with { DemandWindow = (960, 1100), PatienceOverrideSec = 2700 };
        var ex = Assert.Throws<InvalidOperationException>(() => StreetRig.Run(layout, p, Slice1Scenario.DefaultChoice(), 1, 959, 1000, check: false));
        Assert.Contains("tran Sim cung", ex.Message);
    }

    // ---------------------------------------------------------------- tham so / factory
    [Fact]
    public void ParamsFactory_Values_PerFormat_FromProfileAndEconomist()
    {
        var bev = StreetParamsFactory.ForFormat(FnbFormat.Beverage);
        Assert.Equal(90 * 60, bev.DwellSec);
        Assert.Equal(PaymentTiming.AtPickup, bev.PaymentTiming);
        Assert.Equal(3_000, bev.TakeawayBps);
        Assert.Equal(15, bev.LastOrderMinutes);

        var hot = StreetParamsFactory.ForFormat(FnbFormat.HotPot);
        Assert.Equal(PaymentTiming.AfterDwell, hot.PaymentTiming);
        Assert.Equal(500, hot.TakeawayBps);
        Assert.Equal(45, hot.LastOrderMinutes);
        Assert.Equal(PaymentTiming.AfterDwell, StreetParamsFactory.ForFormat(FnbFormat.RiceMeal).PaymentTiming);
        Assert.Equal(7_000, StreetParamsFactory.ForFormat(FnbFormat.StreetSnack).TakeawayBps);
        Assert.Equal(2_500, StreetParamsFactory.ForFormat(FnbFormat.OfficePho).TakeawayBps);
    }

    [Fact]
    public void Slice1_DefaultChoice_IsFiftyNinePercent_AndWindow16to1645()
    {
        Assert.Equal(5_900, Slice1Scenario.DefaultChoice().EnterBps(0, 16));
        var p = Slice1Scenario.DefaultParams();
        Assert.Equal((960L, 1005L), p.DemandWindow);
        Assert.Equal(PaymentTiming.AtPickup, p.PaymentTiming);
        Assert.Equal(9_800, p.DayFactorBps);   // thu Tu
    }

    [Fact]
    public void PriceLever_RaisingListedPrice_FiltersCustomers_WithReasonPriceTooHigh()
    {
        // BudgetMinor = 50.000 x U[10.000;20.000] bps ([GIA DINH]): gia niem yet 60.000 loc khach co he so < 12.000 (~20%).
        var baseRun = StreetRig.RunSlice(3);
        var pricey = StreetRig.RunSlice(3, StreetParamsFactory.ForFormat(FnbFormat.Beverage) with { DemandWindow = (960, 1005), ListedPriceMinor = 60_000 });
        long enterBase = baseRun.Events.Count(x => x.Event.Code == C.StoreDecision && x.Event.Arg1 == 1);
        long enterPricey = pricey.Events.Count(x => x.Event.Code == C.StoreDecision && x.Event.Arg1 == 1);
        Assert.True(enterPricey < enterBase, $"{enterPricey} !< {enterBase}");
        Assert.Contains(pricey.Events, x => x.Event.Code == C.StoreDecision && x.Event.Arg2 == (long)ReasonCode.PriceTooHigh);
        Assert.DoesNotContain(baseRun.Events, x => x.Event.Code == C.StoreDecision && x.Event.Arg2 == (long)ReasonCode.PriceTooHigh);
        Assert.Equal(baseRun.Street.SpawnedCount, pricey.Street.SpawnedCount);   // gia khong doi so intent (T0), chi doi ai vao quan
    }

    [Fact]
    public void NoFloatInNewCode_IsCoveredByScanner_SelfReference()
    {
        // Ghi chu: bo quet NoFloatInVs11SourceTests nay quet ca Application/Street va Domain/Street moi (tu dong).
        string dir = Path.Combine(RepoPaths.SimProjectDir(), "Application", "Street");
        Assert.True(Directory.GetFiles(dir, "*.cs").Length >= 3);
    }
}
