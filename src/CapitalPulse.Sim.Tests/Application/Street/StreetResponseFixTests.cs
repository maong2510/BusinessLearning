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
/// VS1.5B -- hai loi QA (<c>TEST_REPORT_VS1_4_VS1_5.md</c> Sec 5) chan VS1.7 (noi L4): <b>BUG-017</b> <c>AddTempStaff</c> tang slot bep (Split) nhung KHONG goi <c>TryStartKitchen</c> =&gt; slot moi dung khong ~2 phut
/// game trong khi con ve cho (vi pham BR-055 "hieu luc tu tick ke tiep"); <b>BUG-018</b> <c>ADD_STAFF</c> khi quan da co nhan vien thoi vu van duoc nhan va ghi <c>Decision = Player</c> khong hieu ung (37,5% lenh o thu Sau cao diem)
/// =&gt; VS1.7 tinh L4 oan. Moi test tai hien DUNG kich ban QA tren engine that va da duoc kiem bang dot bien (go bo ban sua =&gt; do).
/// </summary>
public class StreetResponseFixTests(ITestOutputHelper output)
{
    private static readonly StreetLayout Layout = StreetRig.Layout();

    private static long Abs(long tick, SimEvent e) => tick * 60 + e.Sec;

    /// <summary>Split (1 quay + c_kitchen = 1), tai F2 thu Sau: hang cho bep dai, INC-01 phat sinh (kich ban <c>splitresp2</c> cua QA).</summary>
    private static StreetParams SplitInc01() => Inc01Scenario.DefaultParams() with { StationLayout = StationLayout.Split, SplitKitchenSlots = 1 };

    [Fact]
    public void Bug017_Split_AddStaff_StartsAPendingTicketOnTheNewKitchenSlotAtTheSameInstant_NoIdleSlotWhilePending()
    {
        int reproduced = 0;
        for (ulong seed = 1; seed <= 200 && reproduced < 5; seed++)
        {
            var (kernel, engine) = Inc01Scenario.Create(Layout, seed, SplitInc01());
            var run = new StreetRun { Kernel = kernel, Engine = engine };
            uint id = 0; long respondTick = -1;
            for (long t = Inc01Scenario.StartTick; t <= 1100; t++)
            {
                var st = run.Street;
                if (id == 0)
                {
                    var s = run.Events.FirstOrDefault(x => x.Event.Code == C.IncidentStarted);
                    // dieu kien tai hien cua QA: da co su co, hang cho bep > 0 va moi slot dang ban => slot MOI phai nhan ve ngay
                    if (s.Event.Code == C.IncidentStarted && st.Kitchen[0].PendingCount >= 1 && st.Kitchen[0].BusyCount == st.Kitchen[0].ActiveSlots)
                    {
                        id = (uint)s.Event.Arg0; respondTick = t;
                        Assert.Equal(ResponseResult.Accepted, kernel.SubmitStreetResponse(id, IncidentResponse.AddStaff));
                    }
                }
                StreetRig.Step(run, check: true);        // StreetInvariants: "khong co slot bep ranh khi con ve cho" sau MOI tick (BR-055)
                if (t == respondTick)
                {
                    reproduced++;
                    Assert.Equal(2, run.Street.Kitchen[0].ActiveSlots);
                    Assert.Contains(run.Events, x => x.Tick == respondTick && x.Event.Code == C.PrepStarted && x.Event.Sec == 0);   // PrepStarted dung giay 0 cua tick hieu luc (khong cho ~2 phut)
                }
            }
        }
        output.WriteLine($"tai hien BUG-017: {reproduced} ca (Split, F2, hang cho bep >= 1 luc phan hoi)");
        Assert.True(reproduced >= 3, "khong tim du kich ban 've cho + ADD_STAFF'");
    }

    [Fact]
    public void Bug017_Combined_AddStaff_DoesNotChangeKitchenBehaviour_NoPendingTicketsExist()
    {
        var (kernel, engine) = Inc01Scenario.Create(Layout, 130);
        var run = new StreetRun { Kernel = kernel, Engine = engine };
        for (long t = Inc01Scenario.StartTick; t <= 1100; t++)
        {
            if (t == Inc01Scenario.StaffResponseTick) kernel.SubmitStreetResponse(1, IncidentResponse.AddStaff);
            StreetRig.Step(run, check: true);
            Assert.Equal(0, run.Street.Kitchen[0].PendingCount);                                                         // Combined: ve luon bat dau cung giay OrderPlaced
        }
        Assert.Equal(1, run.Events.Count(x => x.Event.Code == C.ShiftChanged && x.Event.Arg1 == 2));                // dung 1 lan thue (ShiftChanged 1->2)
    }

    /// <summary>Chay ngay F2 thu Sau; moi su co INC-01 gui ADD_STAFF o tick start + 1. Tra ve (ket qua gui theo su co, run).</summary>
    private static (List<(uint Id, long Tick, ResponseResult Result)> Sent, StreetRun Run) RunRespondingEveryIncident(ulong seed, int tempStaffCapOverride = 0)
    {
        var p = Inc01Scenario.Params(Inc01Scenario.F2SeasonBps) with { DemandWindow = null };
        var engine = new StreetEngine(Layout, p, new HourlyFixtureChoice());
        var kernel = new SimulationKernel([new TimeSystem(), engine], initialState: WorldState.CreateSeeded(seed, 0), street: engine.CreateState());
        if (tempStaffCapOverride > 0) kernel.Street!.TempStaffCap = tempStaffCapOverride;
        var run = new StreetRun { Kernel = kernel, Engine = engine };
        var sent = new List<(uint, long, ResponseResult)>(); var done = new HashSet<uint>();
        for (long t = 1; t <= 1440; t++)
        {
            var st = run.Street;
            for (int i = 0; i < StreetState.MaxIncidents; i++)
                if (st.IncId[i] != 0 && st.IncNumber[i] == 1 && st.IncStartTick[i] + 1 == t && done.Add(st.IncId[i]))
                    sent.Add((st.IncId[i], t, kernel.SubmitStreetResponse(st.IncId[i], IncidentResponse.AddStaff)));
            StreetRig.Step(run, check: false);
        }
        return (sent, run);
    }

    [Fact]
    public void Bug018_AddStaff_WhenATempStaffIsAlreadyOnDuty_IsRejectedWithAReason_NoPlayerDecision_NoOneHired()
    {
        int rejected = 0, accepted = 0;
        for (ulong seed = 1; seed <= 60; seed++)
        {
            var (sent, run) = RunRespondingEveryIncident(seed);
            foreach (var (id, tick, result) in sent)
            {
                var resolved = run.Events.Single(x => x.Event.Code == C.IncidentResolved && x.Event.Arg0 == id);
                if (result == ResponseResult.Accepted)
                {
                    accepted++;
                    Assert.Contains(run.Events, x => x.Tick == tick && x.Event.Code == C.ShiftChanged && x.Event.Arg1 == 2);   // that su them 1 nhan vien o tick hieu luc
                    Assert.Equal(1, resolved.Event.Arg1);                                                                        // Player
                }
                else
                {
                    rejected++;
                    Assert.Equal(ResponseResult.NoCapacity, result);                                                              // ly do: quan da co nhan vien thoi vu (MaxTempStaff = 1)
                    Assert.DoesNotContain(run.Events, x => x.Tick == tick && x.Event.Code == C.ShiftChanged && x.Event.Arg1 >= 2);   // khong ai duoc thue
                    Assert.Equal(2, resolved.Event.Arg1);                                                                        // KHONG phai Player: DefaultResponse Auto (khong tinh L4)
                }
            }
            Assert.True(run.Street.TempStaff[0] <= 1);
        }
        output.WriteLine($"BUG-018 (F2 thu Sau, phan hoi moi su co): nhan {accepted}, tu choi NoCapacity {rejected}");
        Assert.True(rejected >= 5 && accepted >= 5, "khong du ca 'da co nhan vien thoi vu' de tai hien");
    }

    [Fact]
    public void Bug018_AuthoritativeCheckAtTickStart_RejectsAndCounts_EvenIfTheEarlyCheckWasBypassed()
    {
        // Gia lap lenh vuot qua kiem tra som (TempStaffCap hang cho = 2 trong khi engine MaxTempStaff = 1): o DAU TICK engine van tu choi, dem vao ResponsesRejected va KHONG ghi Decision = Player.
        long rejectedTotal = 0; int cases = 0;
        for (ulong seed = 1; seed <= 60; seed++)
        {
            var (sent, run) = RunRespondingEveryIncident(seed, tempStaffCapOverride: 2);
            int bypassed = 0;
            foreach (var (id, tick, result) in sent)
            {
                var resolved = run.Events.Single(x => x.Event.Code == C.IncidentResolved && x.Event.Arg0 == id);
                bool hired = run.Events.Any(x => x.Tick == tick && x.Event.Code == C.ShiftChanged && x.Event.Arg1 == 2);
                Assert.Equal(ResponseResult.Accepted, result);
                if (!hired) { bypassed++; Assert.Equal(2, resolved.Event.Arg1); } else Assert.Equal(1, resolved.Event.Arg1);
            }
            Assert.Equal(bypassed, run.Street.ResponsesRejected);
            Assert.True(run.Street.TempStaff[0] <= 1);
            rejectedTotal += run.Street.ResponsesRejected; cases += sent.Count;
        }
        output.WriteLine($"kiem lai o dau tick: {rejectedTotal} lenh bi chan / {cases} lenh");
        Assert.True(rejectedTotal >= 5);
    }
}
