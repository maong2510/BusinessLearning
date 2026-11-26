using CapitalPulse.Sim.Application.Simulation;
using CapitalPulse.Sim.Application.Street;
using CapitalPulse.Sim.Domain.Fnb;
using CapitalPulse.Sim.Domain.Primitives;
using CapitalPulse.Sim.Domain.Simulation;
using CapitalPulse.Sim.Domain.Street;
using CapitalPulse.Sim.Tests.Support;
using Xunit.Abstractions;
using C = CapitalPulse.Sim.Domain.Street.StreetEventCodes;

namespace CapitalPulse.Sim.Tests.Application.Street;

/// <summary>
/// VS1.5B -- su co (04 Sec 20.7; Eco 18.4, 18.8.1, <b>18.10.3 v0.10.4</b>; DEC-147; Test Plan TC-VS1-INC-1/2/4): <b>INC-01 "Hang dai &amp; khach bo ve"</b> PHAI SINH tu trang thai (&gt;= 3 luot bo / 10 phut game cua 1 quan, cua so phan hoi
/// 30 tick, mac dinh "khong lam gi"). <b>Luat ket thuc moi (R12):</b> ket thuc o dau tick tau khi <c>W_10(tau) = 0</c> (10 phut lien tiep khong ai bo ve) VA <c>tau &gt;= tauMin</c>, <c>tauMin = start + 30</c> (hoac <c>k + 10</c> neu nguoi choi
/// ap dung ADD_STAFF o tick k); <c>resolution = 3 (Expired)</c> CHI khi quan dong cua. (Luat cu "hang &lt; L_tol lien tuc 10 tick" -- 96% su co ket thuc sau dung 10 tick, BUG-016 -- da bo.) Cac test T19-T22 (Eco 18.10.3) va
/// oracle tai dung <b>doc lap</b> tu nhat ky su kien (khong goi lai logic cua engine). Fixture F1 (N=4, I=360, nghiem thu co che), F2 (N=3, I=450, replay day hoc), F3 (N=2, I=600, chi trinh dien) -- Eco 18.10.4.
/// </summary>
public class StreetIncidentTests(ITestOutputHelper output)
{
    private static readonly StreetLayout Layout = StreetRig.Layout();

    private const int Wed = 9_800, Fri = 12_200;

    // ---------------------------------------------------------------- ha tang chay
    private static StreetRun RunInc01(ulong seed, long lastTick = Inc01Scenario.ReplayLastTick, StreetParams? p = null, Action<StreetRun, long>? beforeTick = null)
    {
        var (kernel, engine) = Inc01Scenario.Create(Layout, seed, p);
        var run = new StreetRun { Kernel = kernel, Engine = engine };
        for (long t = Inc01Scenario.StartTick; t <= lastTick; t++)
        {
            beforeTick?.Invoke(run, t);
            StreetRig.Step(run, check: true);
        }
        return run;
    }

    private static StreetParams DayParams(int seasonBps, int dayBps) => Inc01Scenario.Params(seasonBps) with { DayFactorBps = dayBps, DemandWindow = null };

    private static (SimulationKernel Kernel, StreetEngine Engine) CreateDay(ulong seed, StreetParams p)
    {
        var engine = new StreetEngine(Layout, p, new HourlyFixtureChoice());
        return (new SimulationKernel([new TimeSystem(), engine], initialState: WorldState.CreateSeeded(seed, 0), street: engine.CreateState()), engine);
    }

    /// <summary>Chay 1 ngay (tick 1..1440; quan mo 06:00-22:00) giu TOAN BO su kien; <paramref name="before"/> chay truoc moi tick (chinh sach phan hoi).</summary>
    private static StreetRun RunFullDay(ulong seed, StreetParams p, Action<StreetRun, long>? before = null)
    {
        var (kernel, engine) = CreateDay(seed, p);
        var run = new StreetRun { Kernel = kernel, Engine = engine };
        for (long t = 1; t <= 1440; t++) { before?.Invoke(run, t); StreetRig.Step(run, check: false); }
        return run;
    }

    private static long Abs(long tick, SimEvent e) => tick * 60 + e.Sec;

    /// <summary>Luot "bo ve" dem cho W_10 (Eco 18.12.4/C-86, tap ly do liet ke): BalkedInQueue tru PriceTooHigh, AbandonedWaiting, BalkedAtDoor{QueueTooLong}.</summary>
    internal static bool IsInc01Walkout(SimEvent e)
        => (e.Code == C.BalkedInQueue && e.Arg1 != (long)ReasonCode.PriceTooHigh) || e.Code == C.AbandonedWaiting || (e.Code == C.BalkedAtDoor && e.Arg2 == (long)ReasonCode.QueueTooLong);

    /// <summary>Cac luot "bo ve" (giay tuyet doi) theo log -- xem <see cref="IsInc01Walkout"/>.</summary>
    private static List<long> Walkouts(StreetRun run)
        => run.Events.Where(x => IsInc01Walkout(x.Event))
            .Select(x => Abs(x.Tick, x.Event)).ToList();

    private sealed record Inc(uint Id, long StartTick, long StartAbs, long ResolveTick, long ResolveAbs, int Resolution);

    private static List<Inc> Incidents(StreetRun run)
    {
        var res = run.Events.Where(x => x.Event.Code == C.IncidentResolved).ToDictionary(x => (uint)x.Event.Arg0);
        var list = new List<Inc>();
        foreach (var s in run.Events.Where(x => x.Event.Code == C.IncidentStarted && x.Event.Arg1 == 1))
        {
            uint id = (uint)s.Event.Arg0;
            list.Add(res.TryGetValue(id, out var r)
                ? new Inc(id, s.Tick, Abs(s.Tick, s.Event), r.Tick, Abs(r.Tick, r.Event), (int)r.Event.Arg1)
                : new Inc(id, s.Tick, Abs(s.Tick, s.Event), -1, -1, 0));
        }
        return list;
    }

    // ---------------------------------------------------------------- TC-VS1-INC-1: phai sinh tu trang thai + luat ket thuc R12 (khong phan hoi)
    [Fact]
    public void Inc01_StartsExactlyAtThirdWalkoutIn10Minutes_AndEndsByR12_NoResponse_F2_60Seeds()
    {
        int totalStarts = 0, over30 = 0;
        for (ulong seed = 1; seed <= 60; seed++)
        {
            var run = RunInc01(seed);
            var walkouts = Walkouts(run);
            var got = Incidents(run);

            // --- mo phong lai quy tac tu log (doc lap): khi khong co su co dang mo, luot bo thu n co >= 3 luot trong [t-600, t] => khoi dong dung giay do;
            //     ket thuc tai tick dau tien tau > start, tau >= start + 30 sao cho KHONG co luot bo nao trong [60 tau - 600, 60 tau).
            var expect = new List<(long StartAbs, long ResolveTick)>();
            long openUntilTick = -1;
            foreach (long t in walkouts)
            {
                long tick = t / 60;
                if (openUntilTick >= 0 && tick >= openUntilTick) openUntilTick = -1;
                if (openUntilTick >= 0) continue;
                if (walkouts.Count(w => w <= t && t - w <= 600) < 3) continue;
                long resolve = -1;
                for (long tau = tick + 30; tau <= Inc01Scenario.ReplayLastTick; tau++)
                    if (!walkouts.Any(w => w >= tau * 60 - 600 && w < tau * 60)) { resolve = tau; break; }
                expect.Add((t, resolve));
                openUntilTick = resolve < 0 ? long.MaxValue : resolve;
            }
            Assert.Equal(expect.Select(e => e.StartAbs).ToList(), got.Select(g => g.StartAbs).ToList());
            Assert.Equal(expect.Select(e => e.ResolveTick).ToList(), got.Select(g => g.ResolveTick).ToList());

            foreach (var g in got)
            {
                if (g.ResolveTick < 0) continue;
                long dur = g.ResolveTick - g.StartTick;
                Assert.True(dur >= 30, $"seed {seed}: ket thuc sau {dur} < 30 tick");        // khong con "96% ket thuc sau dung 10 tick"
                Assert.Equal(2, g.Resolution);                                              // khong phan hoi => Auto; 3 chi khi dong cua
                if (dur > 30) over30++;
            }
            foreach (var s in run.Events.Where(x => x.Event.Code == C.IncidentStarted))
            {
                Assert.Equal(6, s.Event.ArgCount);
                Assert.Equal(1, s.Event.Arg1);                                              // defCode INC-01
                Assert.Equal((long)IncidentScope.Store, s.Event.Arg2);
                Assert.Equal(1, s.Event.Arg3);                                              // storefront 1
                Assert.InRange(s.Event.Arg4, 2, 3);                                         // severity C2/C3
                Assert.Equal(30, s.Event.Arg5);                                             // durationTicks (wire) = responseWindowTicks = 30 (dem nguoc)
                Assert.Equal(0u, s.Event.AgentId);
            }
            totalStarts += got.Count;
            Assert.Equal(got.Count, run.Street.IncidentStarts[1]);
        }
        output.WriteLine($"INC-01 F2 (60 hat, 15:30-18:30): {totalStarts} khoi dong, {over30} song > 30 tick");
        Assert.True(totalStarts >= 30, $"qua it su co: {totalStarts}");
        Assert.True(over30 >= 5, "su co khong bao gio song qua cua so 30 tick: luat ket thuc moi khong co tac dung");
    }

    [Fact]
    public void Inc01_NeverStartsWithoutPattern_LowLoadNoWalkoutsNoIncidents_NoHazard()
    {
        // KHONG hazard rieng: tai thap (khong bo ve) => khong bao gio co IncidentStarted du chay nhieu ngay.
        var p = Inc01Scenario.DefaultParams() with { SeasonBps = 3_000, DemandWindow = null };
        var (kernel, engine) = Inc01Scenario.Create(Layout, 5, p);
        var run = new StreetRun { Kernel = kernel, Engine = engine };
        for (int i = 0; i < 3 * 1440; i++) StreetRig.Step(run, check: false);
        Assert.DoesNotContain(run.Events, x => x.Event.Code is C.IncidentStarted or C.IncidentResolved or C.IncidentUpdated);
        Assert.True(run.Street.SpawnedCount > 100);
    }

    [Fact]
    public void Inc01_EventsWellFormed_EachStartedHasExactlyOneResolved_UpdatedFollowsStartedSameSecond_NoHangingIncident()
    {
        for (ulong seed = 1; seed <= 20; seed++)
        {
            var run = RunInc01(seed, lastTick: 1380);          // chay toi sau gio dong cua (22:00): moi su co phai da dong
            var byId = run.Events.Where(x => x.Event.Code is C.IncidentStarted or C.IncidentUpdated or C.IncidentResolved).GroupBy(x => x.Event.Arg0).ToList();
            foreach (var g in byId)
            {
                var list = g.ToList();
                Assert.Equal(C.IncidentStarted, list[0].Event.Code);
                Assert.Equal(C.IncidentUpdated, list[1].Event.Code);             // IncidentUpdated phat NGAY sau Started (cung giay)
                Assert.Equal(Abs(list[0].Tick, list[0].Event), Abs(list[1].Tick, list[1].Event));
                Assert.Equal(1, list.Count(x => x.Event.Code == C.IncidentResolved));
                Assert.Equal(C.IncidentResolved, list[^1].Event.Code);
                Assert.InRange(list[1].Event.Arg1, 1, 4);                         // bottleneck
                Assert.Equal(3, list[1].Event.ArgCount);
                Assert.Equal(2, list[^1].Event.ArgCount);
            }
            Assert.Equal(0, run.Street.ActiveIncidentCount);                    // khong treo
            Assert.Equal(run.Street.IncidentStarts[1], run.Street.IncidentResolvedCounts.Sum());
            var ids = run.Events.Where(x => x.Event.Code == C.IncidentStarted).Select(x => x.Event.Arg0).ToList();   // incidentId: tang don dieu, bat dau tu 1, khong tai dung
            Assert.Equal(ids.OrderBy(x => x).ToList(), ids);
            Assert.Equal(ids.Count, ids.Distinct().Count());
        }
    }

    // ---------------------------------------------------------------- T19: bat bien vong doi INC-01 (Eco 18.10.3)
    private sealed record Sent(uint Id, long StartTick, long Offset, long Tick, ResponseResult Result);

    /// <summary>Chinh sach phan hoi: o tick <c>start + offset</c> cua moi su co INC-01 gui ADD_STAFF (offset 1..35: 30..35 la qua han cua so). Ghi lai ket qua gui.</summary>
    private static Action<StreetRun, long> LeverPolicy(long offset, List<Sent> sent, HashSet<uint> done) => (r, t) =>
    {
        var st = r.Street;
        for (int i = 0; i < StreetState.MaxIncidents; i++)
        {
            if (st.IncId[i] == 0 || st.IncNumber[i] != 1 || done.Contains(st.IncId[i]) || st.IncStartTick[i] + offset != t) continue;
            done.Add(st.IncId[i]);
            sent.Add(new Sent(st.IncId[i], st.IncStartTick[i], offset, t, r.Kernel.SubmitStreetResponse(st.IncId[i], IncidentResponse.AddStaff)));
        }
    };

    private sealed record Lifecycle(int Incidents, int Closed3, int Levers, int Rejected, int LateRejected);

    /// <summary>Kiem T19 (a)-(e) DOC LAP tu nhat ky + lenh da gui.</summary>
    private static Lifecycle AssertLifecycle(StreetRun run, List<Sent> sent, string tag)
    {
        var inc = Incidents(run);
        var walkouts = Walkouts(run);
        int closed3 = 0, levers = 0, rejected = 0, late = 0;
        long prevResolve = -1;
        foreach (var g in inc.OrderBy(x => x.StartAbs))
        {
            Assert.True(g.ResolveTick >= 0, $"{tag}: su co {g.Id} khong ket thuc (e: khong su co nao song qua dong cua)");
            Assert.True(g.StartTick >= prevResolve, $"{tag}: 2 INC-01 mo cung luc (d)");                       // (d) <= 1 INC-01 mo/quan
            prevResolve = g.ResolveTick;

            var s = sent.FirstOrDefault(x => x.Id == g.Id);
            bool applied = s is { Result: ResponseResult.Accepted } && s.Offset < 30;                          // het cua so (>= start + 30) => bi bo o dau tick
            if (s is { Result: ResponseResult.Accepted } && !applied) late++;
            if (s is not null && s.Result != ResponseResult.Accepted) rejected++;
            long k = applied ? s!.Tick : -1;
            if (applied) levers++;

            if (g.Resolution == 3)
            {
                closed3++;
                Assert.Equal(1320, g.ResolveTick % 1440);                                                      // 3 (Expired) CHI khi dong cua (22:00)
                continue;
            }
            long tauMin = applied ? k + 10 : g.StartTick + 30;                                                 // (a) / (c): tauMin = k+10 neu ap dung dong bay, nguoc lai start+30
            Assert.True(g.ResolveTick >= tauMin, $"{tag}: su co {g.Id} ket thuc o {g.ResolveTick} < tauMin {tauMin}");
            Assert.False(walkouts.Any(w => w >= g.ResolveAbs - 600 && w < g.ResolveAbs), $"{tag}: su co {g.Id} ket thuc khi con luot bo trong 10 phut gan nhat (b)");
            Assert.Equal(applied ? 1 : 2, g.Resolution);                                                       // Player chi khi dong bay THAT SU co hieu ung; con lai Auto
        }
        // (e) khong co su co nao con mo sau khi dong cua
        Assert.Equal(0, run.Street.ActiveIncidentCount);
        // dong bay duoc ap dung <=> dung 1 ShiftChanged(1->2) o tick k
        foreach (var s in sent.Where(x => x.Result == ResponseResult.Accepted && x.Offset < 30))
            Assert.Contains(run.Events, x => x.Tick == s.Tick && x.Event.Code == C.ShiftChanged && x.Event.Arg1 == 2);
        Assert.Equal(late, run.Street.ResponsesRejected);                     // lenh qua han cua so: bi bo o dau tick VA duoc dem (BUG-018), khong ghi Decision
        return new Lifecycle(inc.Count, closed3, levers, rejected, late);
    }

    [Fact]
    public void T19_Inc01Lifecycle_Invariants_HoldOverFullDays_F1Friday_F2Friday_F3Friday_WithLeverPolicies()
    {
        var results = new Lifecycle[3][];
        int[] seasons = [Inc01Scenario.F1SeasonBps, Inc01Scenario.F2SeasonBps, Inc01Scenario.F3SeasonBps];
        int[] days = [90, 70, 40];
        for (int f = 0; f < 3; f++)
        {
            var res = new Lifecycle[days[f]];
            int fixture = f;
            Parallel.For(0, days[f], i =>
            {
                ulong seed = (ulong)(100 * (fixture + 1) + i);
                var sent = new List<Sent>();
                long offset = i % 4 == 0 ? 0 : 1 + (i * 7) % 35;                                              // 0 = khong phan hoi (Auto); 1..35 = phan hoi muon/som
                var run = RunFullDay(seed, DayParams(seasons[fixture], Fri), offset == 0 ? null : LeverPolicy(offset, sent, []));
                res[i] = AssertLifecycle(run, sent, $"F{fixture + 1} seed {seed}");
            });
            results[f] = res;
            output.WriteLine($"F{f + 1} thu Sau: {res.Sum(r => r.Incidents)} su co / {days[f]} ngay, {res.Sum(r => r.Levers)} dong bay ap dung, {res.Sum(r => r.Rejected)} bi tu choi som, {res.Sum(r => r.LateRejected)} qua han, {res.Sum(r => r.Closed3)} ket thuc do dong cua");
        }
        Assert.True(results.SelectMany(r => r).Sum(r => r.Incidents) >= 100);
        Assert.True(results.SelectMany(r => r).Sum(r => r.Levers) >= 20, "chinh sach phan hoi khong tao du dong bay duoc ap dung de kiem (c)");
        Assert.True(results.SelectMany(r => r).Sum(r => r.Closed3) >= 1, "khong co ngay nao su co song toi gio dong cua: khong kiem duoc resolution = 3");
    }

    // ---------------------------------------------------------------- T20: tan suat phat sinh (khong phan hoi), fixture F1
    private sealed record DayStats(int Incidents, List<int> DurationTicks);

    private static DayStats LeanDay(ulong seed, StreetParams p)
    {
        var (k, _) = CreateDay(seed, p);
        var starts = new Dictionary<uint, long>();
        var durations = new List<int>(); int n = 0;
        for (long t = 1; t <= 1440; t++)
        {
            var s = k.AdvanceTick();
            foreach (var e in k.LastTickEvents)
            {
                if (e.Code == C.IncidentStarted && e.Arg1 == 1) { starts[(uint)e.Arg0] = s.Tick; n++; }
                else if (e.Code == C.IncidentResolved && starts.TryGetValue((uint)e.Arg0, out long st) && e.Arg1 != 3) durations.Add((int)(s.Tick - st));
            }
        }
        return new DayStats(n, durations);
    }

    [Theory]
    [InlineData(Wed, 40, 0.49)]
    [InlineData(Fri, 74, 1.23)]
    public void T20_F1_Frequency_NoResponse_MatchesEco18_10_4_Within8PointsAnd25Percent(int dayBps, int expectPctDays, double expectPerDay)
    {
        const int days = 1_000;                                                       // M >= 400 ngay (Eco 18.10.3 T20); 1.000 de sai so mau ~1,5 diem %
        var res = new DayStats[days];
        Parallel.For(0, days, i => res[i] = LeanDay((ulong)(5_000 + i), DayParams(Inc01Scenario.F1SeasonBps, dayBps)));
        double pct = 100.0 * res.Count(r => r.Incidents > 0) / days, perDay = res.Sum(r => r.Incidents) / (double)days;
        var dur = res.SelectMany(r => r.DurationTicks).OrderBy(x => x).ToList();
        double median = dur[dur.Count / 2], p90 = dur[(int)(dur.Count * 0.9)], over30 = 100.0 * dur.Count(x => x > 30) / dur.Count;
        output.WriteLine($"F1 d={dayBps}: {pct:F1}% ngay co INC-01 (Eco {expectPctDays}%), {perDay:F2} su co/ngay (Eco {expectPerDay}), thoi luong trung vi/P90/%>30 = {median}/{p90}/{over30:F0}% (Eco R12: 30/34-36/15-19%)");
        Assert.InRange(pct, expectPctDays - 8, expectPctDays + 8);
        Assert.InRange(perDay, expectPerDay * 0.75, expectPerDay * 1.25);
        Assert.True(dur.Min() >= 30, "R12: moi su co ket thuc thuong song >= 30 tick");
        Assert.InRange(median, 30, 36);                                                  // KHONG con 97% ket thuc o dung tick 10 (R0)
        Assert.True(dur.Count(x => x == 10) == 0);
    }

    // ---------------------------------------------------------------- T21: don bay ADD_STAFF o tick 6 cua su co (fork tai tick start+5, phan hoi hieu luc tai start+6)
    private sealed record Lever(long Base, long Treated, int TreatedDuration, int BaseDuration);

    private static Lever? LeverAtTick6(ulong seed, StreetParams p)
    {
        var (k, e) = CreateDay(seed, p);
        long startTick = -1; uint id = 0;
        for (long t = 1; t <= 1440 && startTick < 0; t++)
        {
            k.AdvanceTick();
            foreach (var ev in k.LastTickEvents) if (ev.Code == C.IncidentStarted && ev.Arg1 == 1) { startTick = t; id = (uint)ev.Arg0; }
        }
        if (startTick < 0 || startTick + 6 > 1320) return null;
        for (long t = startTick + 1; t <= startTick + 5; t++) k.AdvanceTick();
        var fork = new SimulationKernel([new TimeSystem(), e], initialState: k.CurrentState, street: k.CaptureStreet());
        if (fork.SubmitStreetResponse(id, IncidentResponse.AddStaff) != ResponseResult.Accepted) throw new Xunit.Sdk.XunitException("ADD_STAFF o tick 6 bi tu choi");

        long lo = (startTick + 6) * 60, hi = (startTick + 36) * 60;
        long Run(SimulationKernel kk, out int duration)
        {
            long w = 0; duration = -1;
            for (long t = startTick + 6; t <= startTick + 200 && (duration < 0 || t < startTick + 36); t++)
            {
                kk.AdvanceTick();
                foreach (var ev in kk.LastTickEvents)
                {
                    bool walk = IsInc01Walkout(ev);
                    long abs = t * 60 + ev.Sec;
                    if (walk && abs >= lo && abs < hi) w++;
                    if (ev.Code == C.IncidentResolved && ev.Arg0 == id && duration < 0) duration = (int)(t - startTick);
                }
            }
            return w;
        }
        long baseW = Run(k, out int baseDur), treatedW = Run(fork, out int treatedDur);
        return new Lever(baseW, treatedW, treatedDur, baseDur);
    }

    [Theory]
    [InlineData(Wed)]
    [InlineData(Fri)]
    public void T21_F1_AddStaffAtTick6_EndsAtK10_AndCutsWalkoutsInTheNext30Ticks_ByAtLeast70Percent(int dayBps)
    {
        int days = dayBps == Wed ? 1_000 : 500;                                         // M >= 300 su co (Eco 18.10.3 T21): Wed ~36% ngay co su co, Fri ~67%
        var res = new Lever?[days];
        Parallel.For(0, days, i => res[i] = LeverAtTick6((ulong)(9_000 + i), DayParams(Inc01Scenario.F1SeasonBps, dayBps)));
        var ok = res.Where(r => r is not null).Select(r => r!).ToList();
        double meanDur = ok.Average(r => r.TreatedDuration), meanBaseDur = ok.Average(r => r.BaseDuration);
        long baseW = ok.Sum(r => r.Base), treatW = ok.Sum(r => r.Treated);
        double baseMean = baseW / (double)ok.Count, treatMean = treatW / (double)ok.Count;
        output.WriteLine($"T21 F1 d={dayBps}: {ok.Count} su co dau tien trong ngay; thoi luong co dong bay = {meanDur:F1} tick (khong lam gi {meanBaseDur:F1}); luot bo trong [6;36) {baseMean:F2} -> {treatMean:F2} ({(1.0 - treatMean / baseMean):P0} giam; Eco 0,48->0,06 / 0,76->0,09)");
        Assert.True(ok.Count >= 300, $"M = {ok.Count} qua it su co de ket luan");
        Assert.InRange(meanDur, 16, 26);                                                  // thoi luong trong [16; 26] tick (trung binh)
        Assert.True(ok.All(r => r.TreatedDuration >= 16), "dong bay o tick 6 => tauMin = 16: khong su co nao ket thuc truoc");
        Assert.True(treatMean <= 0.30 * baseMean, $"luot bo sau dong bay {treatMean:F2} > 30% so voi {baseMean:F2}");
        Assert.True(ok.All(r => r.Treated <= r.Base + 3), "ADD_STAFF khong duoc lam te hon ro ret o bat ky su co nao");
    }

    private static (int Walkouts, int Hires) PolicyDay(ulong seed, StreetParams p, bool lever)
    {
        var (k, _) = CreateDay(seed, p);
        var st = k.Street!;
        var done = new HashSet<uint>(); int walk = 0, hires = 0;
        for (long t = 1; t <= 1440; t++)
        {
            if (lever)
                for (int i = 0; i < StreetState.MaxIncidents; i++)
                    if (st.IncId[i] != 0 && st.IncNumber[i] == 1 && st.IncStartTick[i] + 6 == t && done.Add(st.IncId[i])) k.SubmitStreetResponse(st.IncId[i], IncidentResponse.AddStaff);
            k.AdvanceTick();
            foreach (var e in k.LastTickEvents)
            {
                if (IsInc01Walkout(e)) walk++;
                else if (e.Code == C.ShiftChanged && e.Arg1 == 2) hires++;
            }
        }
        return (walk, hires);
    }

    [Fact]
    public void T22_LeverEconomics_InformationOnly_PairedFullDays_NetPerDayByFixture()
    {
        // Eco 18.10.3 T22 (THONG TIN, KHONG pass/fail): lai rong dong bay/ngay = (luot bo khong lam gi - luot bo co dong bay) x CM - so lan thue x chi phi L4. Cap doi cung hat giong: chinh sach "ADD_STAFF o tick 6 cua MOI su co"
        // (neu con cho) so voi "khong lam gi"; CM 34.500 d/khach [GIA DINH], chi phi 4 x 1,5 x 30.000 = 180.000 d/lan (Eco 18.3.7, 18.10.4). Bang Eco 18.10.4: F1 Tu -28k, F1 Sau +7k, F2 Sau +209k, F3 Sau +997k.
        const int days = 500;
        foreach (var (name, season, d) in new[] { ("F1 Tu", Inc01Scenario.F1SeasonBps, Wed), ("F1 Sau", Inc01Scenario.F1SeasonBps, Fri), ("F2 Sau", Inc01Scenario.F2SeasonBps, Fri) })
        {
            var a = new (int Walkouts, int Hires)[days]; var b = new (int Walkouts, int Hires)[days];
            Parallel.For(0, days, i => { a[i] = PolicyDay((ulong)(13_000 + i), DayParams(season, d), false); b[i] = PolicyDay((ulong)(13_000 + i), DayParams(season, d), true); });
            double saved = (a.Sum(x => x.Walkouts) - b.Sum(x => x.Walkouts)) / (double)days, hires = b.Sum(x => x.Hires) / (double)days;
            double net = saved * 34_500 - hires * 180_000;
            output.WriteLine($"T22 {name}: luot bo/ngay {a.Sum(x => x.Walkouts) / (double)days:F1} -> {b.Sum(x => x.Walkouts) / (double)days:F1} (cuu {saved:F2}), thue {hires:F2} lan/ngay => lai rong {net / 1000:N0} nghin d/ngay");
            Assert.True(b.Sum(x => x.Hires) > 0 && a.Sum(x => x.Walkouts) > 0);
        }
    }

    // ---------------------------------------------------------------- TC-VS1-INC-4/6: phan hoi cua nguoi choi (replay F2)
    [Fact]
    public void RespondIncident_AddStaff_AppliesNextTick_ShiftChanged1To2_ResolvesAsPlayerAtKPlus10_ExpiresAfterTempStaffMinutes()
    {
        bool found = false;
        for (ulong seed = 1; seed <= 40 && !found; seed++)
        {
            uint incident = 0; long respondTick = -1;
            var run = RunInc01(seed, lastTick: 1380, beforeTick: (r, t) =>
            {
                if (incident == 0)
                {
                    var s = r.Events.FirstOrDefault(x => x.Event.Code == C.IncidentStarted);
                    if (s.Event.Code == C.IncidentStarted) { incident = (uint)s.Event.Arg0; respondTick = t; Assert.True(r.Kernel.EnqueueStreetResponse(incident, IncidentResponse.AddStaff)); }
                }
            });
            if (incident == 0) continue;
            found = true;
            var shifts = run.Events.Where(x => x.Event.Code == C.ShiftChanged).ToList();
            var hire = shifts.Where(x => x.Event.Arg1 == 2).ToList();
            Assert.Single(hire);                                                  // 1 -> 2 (idempotent: dung 1 lan)
            Assert.Equal(respondTick * 60, Abs(hire[0].Tick, hire[0].Event));    // hieu luc o DAU tick ke tiep (BR-055), khong cung tick
            Assert.Equal(respondTick, hire[0].Tick);
            var leave = shifts.Where(x => x.Event.Arg1 == 1 && Abs(x.Tick, x.Event) > Abs(hire[0].Tick, hire[0].Event)).First();
            Assert.Equal(Abs(hire[0].Tick, hire[0].Event) + 240 * 60, Abs(leave.Tick, leave.Event));   // het sau TempStaffMinutes = 240
            var res = run.Events.Single(x => x.Event.Code == C.IncidentResolved && x.Event.Arg0 == incident);
            Assert.Equal(1, res.Event.Arg1);                                       // Player
            Assert.True(res.Tick >= respondTick + 10);                             // tauMin = k + 10 (Eco 18.10.3)
            Assert.Equal(0, run.Street.TempStaff[0]);                              // da het gio
        }
        Assert.True(found, "khong co seed nao co su co");
    }

    [Fact]
    public void RespondIncident_IsIdempotent_LateOrUnknownOrRepeatedCommandsAreIgnored()
    {
        // (a) 2 lenh cung incidentId: chi 1 nhan vien; (b) lenh muon sau cua so 30 tick: bi bo, quyet dinh = Auto; (c) incidentId la: bi bo
        bool did = false;
        for (ulong seed = 1; seed <= 40 && !did; seed++)
        {
            uint id = 0;
            var results = new List<ResponseResult>();
            var run = RunInc01(seed, lastTick: 1100, beforeTick: (r, t) =>
            {
                var s = r.Events.FirstOrDefault(x => x.Event.Code == C.IncidentStarted);
                if (s.Event.Code == C.IncidentStarted && id == 0)
                {
                    id = (uint)s.Event.Arg0;
                    results.Add(r.Kernel.SubmitStreetResponse(id, IncidentResponse.AddStaff)); results.Add(r.Kernel.SubmitStreetResponse(id, IncidentResponse.AddStaff)); results.Add(r.Kernel.SubmitStreetResponse(9999, IncidentResponse.AddStaff));
                }
            });
            if (id == 0) continue;
            did = true;
            Assert.Equal([ResponseResult.Accepted, ResponseResult.AlreadyDecided, ResponseResult.UnknownIncident], results);
            Assert.Single(run.Events, x => x.Event.Code == C.ShiftChanged && x.Event.Arg1 == 2);
        }
        Assert.True(did);

        // (b) [VS1.6, BUG-022] lenh sau cua so, su co van con song: start+30 (tick cua so het, quyet dinh Auto chua ghi o thoi diem gui) => TU CHOI NGAY WindowClosed (truoc VS1.6: Accepted roi bi bo);
        //     start+31 (quyet dinh Auto da ghi) => WindowClosed. Ca hai: khong vao hang cho (ResponsesRejected = 0), khong nhan vien moi, resolution = Auto, khong Decision = Player.
        bool late = false;
        foreach (long extra in new long[] { 30, 31 })
        {
            late = false;
            for (ulong seed = 1; seed <= 60 && !late; seed++)
            {
                var probe = RunInc01(seed, lastTick: 1110);
                var inc = Incidents(probe).FirstOrDefault(x => x.ResolveTick > x.StartTick + extra + 1);
                if (inc is null) continue;
                late = true;
                long sendAt = inc.StartTick + extra;
                var run = RunInc01(seed, lastTick: 1110, beforeTick: (r, t) =>
                {
                    if (t == sendAt) Assert.Equal(ResponseResult.WindowClosed, r.Kernel.SubmitStreetResponse(inc.Id, IncidentResponse.AddStaff));
                });
                Assert.DoesNotContain(run.Events, x => x.Event.Code == C.ShiftChanged && x.Event.Arg1 == 2);
                Assert.Equal(2, run.Events.First(x => x.Event.Code == C.IncidentResolved && x.Event.Arg0 == inc.Id).Event.Arg1);
                Assert.Equal(0, run.Street.ResponsesRejected);
            }
            Assert.True(late, $"khong co seed song > {extra + 1} tick");
        }
    }

    /// <summary>
    /// <b>TC-VS1-INC-10 (BUG-022, VS1.6):</b> (1) lenh gui de ap dung o tick <c>start + 29</c> (o cuoi tick start+28) => <c>Accepted</c> va CO hieu ung (ShiftChanged 1->2 o start+29, resolution Player);
    /// (2) lenh ap dung o <c>start + 30</c> => <c>WindowClosed</c> NGAY khi gui (khong vao hang cho, <c>PendingRespCount</c> va <c>StateHash</c> khong doi, khong dem <c>ResponsesRejected</c>);
    /// (3) lenh sau <c>IncidentResolved</c> => <c>IncidentEnded</c> ("su co da ket thuc"); id chua tung cap => <c>UnknownIncident</c>. Khong lenh nao bi tu choi sinh Decision/ShiftChanged.
    /// </summary>
    [Fact]
    public void TC_INC_10_LateOrEndedResponses_AreRejectedAtSubmit_WithReason_WindowClosed_IncidentEnded_Start29Accepted()
    {
        bool did = false;
        for (ulong seed = 1; seed <= 60 && !did; seed++)
        {
            var probe = RunInc01(seed, lastTick: 1110);
            var inc = Incidents(probe).FirstOrDefault(x => x.ResolveTick > x.StartTick + 31 && x.ResolveTick + 2 <= 1110);
            if (inc is null) continue;
            did = true;

            // (1) start+29: nhan va co hieu ung
            var ok = RunInc01(seed, lastTick: 1110, beforeTick: (r, t) =>
            {
                if (t == inc.StartTick + 29) Assert.Equal(ResponseResult.Accepted, r.Kernel.SubmitStreetResponse(inc.Id, IncidentResponse.AddStaff));
            });
            Assert.Contains(ok.Events, x => x.Tick == inc.StartTick + 29 && x.Event.Code == C.ShiftChanged && x.Event.Arg1 == 2);
            Assert.Equal(1, ok.Events.First(x => x.Event.Code == C.IncidentResolved && x.Event.Arg0 == inc.Id).Event.Arg1);

            // (2) start+30: WindowClosed ngay, state khong doi; (3) sau khi ket thuc: IncidentEnded; id la: UnknownIncident
            var results = new List<ResponseResult>();
            var late = RunInc01(seed, lastTick: 1110, beforeTick: (r, t) =>
            {
                if (t == inc.StartTick + 30)
                {
                    ulong before = StateHasher.Compute(r.Kernel.CurrentState with { Street = r.Kernel.Street });
                    int pending = r.Street.PendingRespCount;
                    results.Add(r.Kernel.SubmitStreetResponse(inc.Id, IncidentResponse.AddStaff));
                    results.Add(r.Kernel.SubmitStreetResponse(inc.Id, IncidentResponse.Voucher));
                    Assert.Equal(pending, r.Street.PendingRespCount);
                    Assert.Equal(before, StateHasher.Compute(r.Kernel.CurrentState with { Street = r.Kernel.Street }));
                }
                if (t == inc.ResolveTick + 1)
                {
                    results.Add(r.Kernel.SubmitStreetResponse(inc.Id, IncidentResponse.AddStaff));
                    results.Add(r.Kernel.SubmitStreetResponse(inc.Id, IncidentResponse.DoNothing));
                    results.Add(r.Kernel.SubmitStreetResponse(r.Kernel.CurrentState.NextIncidentId, IncidentResponse.DoNothing));
                }
            });
            Assert.Equal([ResponseResult.WindowClosed, ResponseResult.WindowClosed, ResponseResult.IncidentEnded, ResponseResult.IncidentEnded, ResponseResult.UnknownIncident], results);
            Assert.DoesNotContain(late.Events, x => x.Event.Code == C.ShiftChanged && x.Event.Arg1 == 2);
            Assert.Equal(2, late.Events.First(x => x.Event.Code == C.IncidentResolved && x.Event.Arg0 == inc.Id).Event.Arg1);
            Assert.Equal(0, late.Street.ResponsesRejected);
            Assert.Equal(probe.Kernel.CurrentState.EventLogHash, late.Kernel.CurrentState.EventLogHash);   // lenh bi tu choi khong de lai dau vet
            Assert.Equal(probe.Kernel.CurrentState.StateHash, late.Kernel.CurrentState.StateHash);
        }
        Assert.True(did, "khong co seed co su co song > 31 tick");
    }

    [Fact]
    public void Lever_AddingStaff_ReducesWalkouts_AggregateOver30Seeds_MonotoneBenefit()
    {
        long without = 0, with = 0; int better = 0, worse = 0;
        for (ulong seed = 1; seed <= 30; seed++)
        {
            var a = RunInc01(seed);
            uint id = 0;
            var b = RunInc01(seed, beforeTick: (r, t) =>
            {
                var s = r.Events.FirstOrDefault(x => x.Event.Code == C.IncidentStarted);
                if (id == 0 && s.Event.Code == C.IncidentStarted) { id = (uint)s.Event.Arg0; r.Kernel.EnqueueStreetResponse(id, IncidentResponse.AddStaff); }
            });
            int wa = Walkouts(a).Count, wb = Walkouts(b).Count;
            without += wa; with += wb;
            if (wb < wa) better++; else if (wb > wa) worse++;
        }
        output.WriteLine($"bo ve tong 30 seed (F2): khong lam gi = {without}, them 1 nhan vien = {with}; seed tot hon {better}, xau hon {worse}");
        Assert.True(with < without, "them nhan vien phai GIAM tong so khach bo ve (don bay co tac dung do duoc)");
        Assert.True(better > worse);
    }

    // ---------------------------------------------------------------- INC-04: bo phun loi
    [Fact]
    public void Release_Catalog_Inc01Active_Inc04IsFaultInjectorAndOff_AssertReleaseSafe_Passes_UnsafeVariantsRejected()
    {
        var rel = IncidentCatalog.Release;
        rel.AssertReleaseSafe();
        Assert.True(rel.IsActive(1)); Assert.False(rel.IsActive(4));
        var inc1 = rel.Find(1)!;
        Assert.Equal(30, inc1.ResponseWindowTicks); Assert.Equal(IncidentResponse.DoNothing, inc1.DefaultResponse);
        Assert.Equal(IncidentTriggerKind.Derived, inc1.Trigger); Assert.Contains("LO-85", inc1.ApprovedLoIds); Assert.Equal("U1", inc1.UnlockTier);
        var inc4 = rel.Find(4)!;
        Assert.True(inc4.FaultInjector); Assert.False(inc4.Enabled); Assert.Equal(IncidentTriggerKind.HazardPpm, inc4.Trigger);
        Assert.Equal(250, inc4.PpmPerTick); Assert.True(inc4.CooldownTicks >= 120);

        // bat injector trong ban "phat hanh" => cong CI fail (DEC-147)
        Assert.Throws<InvalidOperationException>(() => rel.WithFaultInjectorsEnabled().AssertReleaseSafe());
        // thieu LO duyet / he qua / bac mo khoa => IsActive = false (ep tat: "Chan nap" Sec 20.7) dau Enabled = true
        Assert.False((inc1 with { ApprovedLoIds = [] }).IsActive);
        Assert.False((inc1 with { ConsequenceKinds = [] }).IsActive);
        Assert.False((inc1 with { UnlockTier = "" }).IsActive);
        Assert.Throws<InvalidOperationException>(() => new IncidentCatalog([inc1 with { ApprovedLoIds = [] }]).AssertReleaseSafe());
        Assert.Throws<ArgumentException>(() => new IncidentCatalog([inc1, inc1]));
    }

    private static StreetRun RunDays(int days, ulong seed, IncidentCatalog catalog, Action<StreetRun, long>? before = null)
    {
        var p = StreetParamsFactory.ForFormat(FnbFormat.Beverage) with { DemandMode = DemandMode.D, Incidents = catalog };
        var layout = TestLayouts.Custom(intentPerDay: 360);
        var engine = new StreetEngine(layout, p, Slice1Scenario.DefaultChoice());
        var kernel = new SimulationKernel([new TimeSystem(), engine], initialState: WorldState.CreateSeeded(seed, 0), street: engine.CreateState());
        var run = new StreetRun { Kernel = kernel, Engine = engine };
        for (long t = 1; t <= days * 1440L; t++) { before?.Invoke(run, t); StreetRig.Step(run, check: false); }
        return run;
    }

    [Fact]
    public void Inc04_OffInReleaseCatalog_NeverStartsOverFiveDays()
    {
        var run = RunDays(5, 3, IncidentCatalog.Release);
        Assert.DoesNotContain(run.Events, x => x.Event.Code == C.IncidentStarted && x.Event.Arg1 == 4);
        Assert.Equal(0, run.Street.IncidentStarts[4]);
    }

    [Fact]
    public void Inc04_FaultInjector_HazardIsStatelessHash_MatchesRecomputation_And_ReloadDoesNotReRoll()
    {
        var cat = IncidentCatalog.Release.WithFaultInjectorsEnabled();
        const ulong seed = 77;
        var run = RunDays(40, seed, cat);                                           // 40 ngay: ~ 40 x 960 tick mo cua
        var starts = run.Events.Where(x => x.Event.Code == C.IncidentStarted && x.Event.Arg1 == 4).Select(x => x.Tick).ToList();
        output.WriteLine($"INC-04 injector: {starts.Count} lan / 40 ngay");

        // tai tinh doc lap: tick nao du dieu kien (quan mo + khong co su co dang chay + het cooldown 120) VA roll < 250 ppm
        var def = cat.Find(4)!;
        var expected = new List<long>();
        long cooldownUntil = 0, activeUntil = -1;
        for (long tick = 1; tick <= 40 * 1440L; tick++)
        {
            if (activeUntil >= 0 && tick >= activeUntil) activeUntil = -1;
            long tod = tick % 1440;
            bool open = tod >= 360 && tod < 1320;
            ulong roll = CounterRng.Hash(seed, StreetRngKind.Incident, (uint)((0 << 8) | 4), (uint)tick) % 1_000_000UL;
            if (activeUntil >= 0 || tick < cooldownUntil || !open || roll >= 250) continue;
            expected.Add(tick); cooldownUntil = tick + def.CooldownTicks; activeUntil = tick + def.DurationTicks;
        }
        Assert.Equal(expected, starts);                                             // hash khong trang thai: thay doi duoc giai thich hoan toan bang ham bam
        Assert.True(starts.Count is >= 4 and <= 40, $"tan suat bat thuong: {starts.Count}");
        Assert.All(starts, t => Assert.Equal(0, run.Events.Count(x => x.Event.Code == C.IncidentStarted && x.Event.Arg1 == 4 && x.Tick == t) - 1));

        // tai lai van khong re-roll: fork (CaptureStreet) giua 2 lan khoi dong, chay tiep => cac lan khoi dong con lai TRUNG
        long forkAt = starts[1] + 5;
        var run2 = RunDays(0, seed, cat);
        var engine = run2.Engine;
        var k = new SimulationKernel([new TimeSystem(), engine], initialState: WorldState.CreateSeeded(seed, 0), street: engine.CreateState());
        var a = new StreetRun { Kernel = k, Engine = engine };
        for (long t = 1; t <= forkAt; t++) StreetRig.Step(a, check: false);
        var fork = new SimulationKernel([new TimeSystem(), engine], initialState: k.CurrentState, street: k.CaptureStreet());
        var b = new StreetRun { Kernel = fork, Engine = engine };
        for (long t = forkAt + 1; t <= 40 * 1440L; t++) { StreetRig.Step(a, check: false); StreetRig.Step(b, check: false); }
        Assert.Equal(a.StateHashes[^1], b.StateHashes[^1]);
        Assert.Equal(starts.Where(t => t > forkAt).ToList(), b.Events.Where(x => x.Event.Code == C.IncidentStarted && x.Event.Arg1 == 4).Select(x => x.Tick).ToList());
    }

    [Fact]
    public void Inc04_HashRoll_FrequencyIs250Ppm_OverOneMillionTicks_ThreeSigma()
    {
        // Eco 18.4: hazard 2,5e-4/tick; ham bam khong trang thai (X4). Dem so tick co roll < 250 tren 10^6 tick: ky vong 250, sigma ~ 15,8 => 3 sigma ~ +-48.
        int hits = 0;
        for (uint tick = 0; tick < 1_000_000; tick++)
            if (CounterRng.Hash(20_251_123UL, StreetRngKind.Incident, (uint)((0 << 8) | 4), tick) % 1_000_000UL < 250UL) hits++;
        output.WriteLine($"hits={hits} (ky vong 250)");
        Assert.InRange(hits, 250 - 48, 250 + 48);
    }

    [Fact]
    public void Inc04_Surge_RaisesArrivals_ByMultiplier_WhileActive_AndEndsAfterDuration()
    {
        var plain = RunDays(10, 9, IncidentCatalog.Release);
        var surge = RunDays(10, 9, IncidentCatalog.Release.WithFaultInjectorsEnabled());
        int incidents = (int)surge.Street.IncidentStarts[4];
        Assert.True(incidents >= 1);
        output.WriteLine($"{incidents} dot INC-04: spawned {plain.Street.SpawnedCount} -> {surge.Street.SpawnedCount}");
        Assert.True(surge.Street.SpawnedCount > plain.Street.SpawnedCount);
        // moi dot them ~ (22.000-10.000)/10.000 x 20 tick x lambda; kiem thong ke: tang <= tran so hoc (20 phut x 1,2 x lambda_max)
        Assert.True(surge.Street.SpawnedCount - plain.Street.SpawnedCount <= incidents * 20 * 1 + 5);
        Assert.All(surge.Events.Where(x => x.Event.Code == C.IncidentResolved), r => Assert.Equal(2, r.Event.Arg1));   // tu tan = Auto
        Assert.Equal(incidents, surge.Events.Count(x => x.Event.Code == C.IncidentStarted && x.Event.Arg1 == 4));
    }
}
