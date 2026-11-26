using CapitalPulse.Sim.Application.Simulation;
using CapitalPulse.Sim.Application.Street;
using CapitalPulse.Sim.Domain.Simulation;
using CapitalPulse.Sim.Domain.Street;
using CapitalPulse.Sim.Tests.Support;
using Xunit.Abstractions;
using C = CapitalPulse.Sim.Domain.Street.StreetEventCodes;

namespace CapitalPulse.Sim.Tests.Application.Street;

/// <summary>
/// <b>VS1.6B -- han chot phan hoi su co</b> (BA <c>03</c> DEC-181/182; <c>07</c> TC-VS1-INC-14/15; BUG-027/028 cua <c>src/TEST_REPORT_VS1_6.md</c>).
/// Quy uoc: <c>v</c> = tick dang hien thi (<c>CurrentState.Tick</c>); lenh gui luc <c>v</c> ap o <c>t_apply = v + 1</c>; <c>t_deadline = min(start + 30, t_close)</c>; quan dong 22:00 = tick 1320.
/// </summary>
public class StreetIncidentDeadlineTests(ITestOutputHelper output)
{
    private static readonly StreetLayout Layout = StreetRig.Layout();
    private const long Close = 1320;    // 22:00 ngay 0 (lich Beverage 06:00-22:00)

    private static StreetParams F2Fri() => Inc01Scenario.Params(Inc01Scenario.F2SeasonBps) with { DayFactorBps = 12_200, DemandWindow = null };

    private static StreetRun Day(ulong seed, Action<StreetRun, long>? before = null, long lastTick = 1440)
    {
        var engine = new StreetEngine(Layout, F2Fri(), new HourlyFixtureChoice());
        var run = new StreetRun { Kernel = new SimulationKernel([new TimeSystem(), engine], initialState: WorldState.CreateSeeded(seed, 0), street: engine.CreateState()), Engine = engine };
        for (long t = 1; t <= lastTick; t++) { before?.Invoke(run, t); StreetRig.Step(run, check: false); }
        return run;
    }

    private sealed record Inc(uint Id, long Start, long Resolve, long Resolution);

    private static List<Inc> Incidents(StreetRun r)
    {
        var res = r.Events.Where(x => x.Event.Code == C.IncidentResolved).ToDictionary(x => (uint)x.Event.Arg0, x => (x.Tick, x.Event.Arg1));
        return r.Events.Where(x => x.Event.Code == C.IncidentStarted && x.Event.Arg1 == 1)
            .Select(x => new Inc((uint)x.Event.Arg0, x.Tick, res.TryGetValue((uint)x.Event.Arg0, out var v) ? v.Tick : -1, res.TryGetValue((uint)x.Event.Arg0, out var w) ? w.Arg1 : -1)).ToList();
    }

    /// <summary>Hat + su co INC-01 dau tien mo o <c>start</c> voi <c>t_close - 30 &lt; start &lt;= t_close - 3</c> (dong cua truoc start+30, con &gt;= 2 tick de kiem bien).</summary>
    private static List<(ulong Seed, Inc Inc)> NearCloseIncidents(int want)
    {
        var found = new List<(ulong, Inc)>();
        for (ulong seed = 1; seed <= 400 && found.Count < want; seed++)
        {
            var inc = Incidents(Day(seed)).FirstOrDefault(i => i.Start > Close - 30 && i.Start <= Close - 3);
            if (inc is not null) found.Add((seed, inc));
        }
        return found;
    }

    // =====================================================================================================================
    /// <summary><b>TC-VS1-INC-14</b>: <c>v = t_close - 1</c> (ap o t_close) =&gt; <c>WindowClosed</c>, <c>TempStaff</c> = 0, su co ket thuc o t_close; <c>v = t_close - 2</c> =&gt; <c>Accepted</c>.</summary>
    [Fact]
    public void TC_INC_14_ResponseApplyingAtClosingTick_WindowClosed_NoTempStaff_IncidentEndsAtClose_OneTickEarlierAccepted()
    {
        var cases = NearCloseIncidents(3);
        Assert.True(cases.Count >= 3, $"chi tim duoc {cases.Count} su co mo sat gio dong cua");
        foreach (var (seed, inc) in cases)
        {
            Assert.Equal(Close, inc.Resolve);                                     // DEC-178: dong cua => ket thuc dung o t_close
            // (1) v = t_close - 1 => WindowClosed ngay, khong de lai dau vet
            var results = new List<ResponseResult>();
            int maxTemp = 0;
            var late = Day(seed, (r, t) =>
            {
                if (t == Close)
                {
                    Assert.Equal(Close - 1, r.Kernel.CurrentState.Tick);
                    int slot = r.Street.FindIncident(inc.Id);
                    Assert.Equal(Close, r.Street.ResponseDeadlineTick(slot));
                    Assert.Equal(0, StreetState.CountdownTicks(r.Street.ResponseDeadlineTick(slot), Close - 1));   // "Het thoi gian phan hoi"
                    results.Add(r.Kernel.SubmitStreetResponse(inc.Id, IncidentResponse.AddStaff));
                }
                if (t > 1) maxTemp = Math.Max(maxTemp, r.Street.TempStaff[0]);
            });
            Assert.Equal([ResponseResult.WindowClosed], results);
            Assert.Equal(0, maxTemp);
            Assert.Equal(0, late.Street.TempStaff[0]);
            Assert.DoesNotContain(late.Events, x => x.Event.Code == C.ShiftChanged && x.Event.Arg1 == 2);
            var plain = Day(seed);
            Assert.Equal(plain.Kernel.CurrentState.StateHash, late.Kernel.CurrentState.StateHash);
            Assert.Equal(plain.Kernel.CurrentState.EventLogHash, late.Kernel.CurrentState.EventLogHash);
            Assert.Equal(inc.Resolution, Incidents(late).Single(i => i.Id == inc.Id).Resolution);

            // (2) bien: v = t_close - 2 (ap o t_close - 1) => Accepted, co nhan vien o tick t_close - 1
            var ok = Day(seed, (r, t) =>
            {
                if (t == Close - 1) Assert.Equal(ResponseResult.Accepted, r.Kernel.SubmitStreetResponse(inc.Id, IncidentResponse.AddStaff));
            });
            Assert.Contains(ok.Events, x => x.Tick == Close - 1 && x.Event.Code == C.ShiftChanged && x.Event.Arg1 == 2);
            Assert.Equal(Close, Incidents(ok).Single(i => i.Id == inc.Id).Resolve);
            output.WriteLine($"TC-INC-14 hat {seed}: su co #{inc.Id} mo {inc.Start} (start+30 = {inc.Start + 30} > dong cua {Close}), ket thuc {inc.Resolve} resolution {inc.Resolution}; v=1319 WindowClosed, v=1318 Accepted");
        }
    }

    /// <summary><b>TC-VS1-INC-14 (khoi)</b>: &gt;= 400 ngay F2 thu Sau, bot gui ADD_STAFF o MOI tick cho moi su co dang mo: 0 lenh duoc nhan voi <c>t_apply &gt;= t_close</c>, 0 tick quan dong co nhan vien thoi vu do phan hoi.</summary>
    [Fact]
    public void TC_INC_14_Soak_400Days_NoPlayerDecisionAppliedAtOrAfterClose()
    {
        const int days = 400;
        var parts = new (int Accepted, int ClosedRejects, int Violations)[days];
        Parallel.For(0, days, d =>
        {
            int acc = 0, rej = 0, bad = 0;
            Day((ulong)(20_000 + d), (r, t) =>
            {
                // bot "sat gio dong": chi gui o t_apply = t_close (v = 1319) cho MOI su co INC-01 chua quyet dinh -- dung ca BUG-027
                if (t != Close) return;
                var st = r.Street;
                for (int i = 0; i < StreetState.MaxIncidents; i++)
                {
                    if (st.IncId[i] == 0 || st.IncNumber[i] != 1 || st.IncDecision[i] != 0) continue;
                    var res = r.Kernel.SubmitStreetResponse(st.IncId[i], IncidentResponse.AddStaff);
                    if (res == ResponseResult.Accepted) { acc++; bad++; }
                    else if (res == ResponseResult.WindowClosed) rej++;
                }            });
            parts[d] = (acc, rej, bad);
        });
        int accepted = parts.Sum(p => p.Accepted), violations = parts.Sum(p => p.Violations);
        int closedRejects = parts.Sum(p => p.ClosedRejects);
        output.WriteLine($"TC-INC-14 khoi: {days} ngay, {closedRejects} su co con mo nhan lenh ap o t_close => WindowClosed, {violations} lenh nhan voi t_apply >= t_close");
        Assert.True(closedRejects >= 10, $"chi {closedRejects} su co mo luc dong cua -- mau qua nho");
        Assert.Equal(0, violations);
        Assert.Equal(0, accepted);
    }

    // =====================================================================================================================
    /// <summary>
    /// <b>TC-VS1-INC-15</b> (DEC-182): voi MOI <c>v</c> trong doi su co, <c>N(v) = t_deadline - 1 - v</c>; <c>N(v) &gt;= 1</c> &lt;=&gt; lenh gui luc v duoc <c>Accepted</c>; <c>N(v) &lt;= 0</c> &lt;=&gt; <c>WindowClosed</c>.
    /// Kiem tren ban fork (khong doi lan chay goc). Ca thuong (<c>t_deadline = start + 30</c>: N(start+28) = 1, N(start+29) = 0) va ca dong cua (<c>t_deadline = t_close</c>).
    /// </summary>
    [Fact]
    public void TC_INC_15_CountdownNeverLies_PositiveIffAccepted_ZeroOrLessIffWindowClosed()
    {
        int checkedNormal = 0, checkedClose = 0;
        var near = NearCloseIncidents(1);
        Assert.NotEmpty(near);
        var targets = new List<(ulong Seed, Inc Inc)>(near);
        for (ulong seed = 1; seed <= 60 && targets.Count < 4; seed++)
        {
            var inc = Incidents(Day(seed, lastTick: 1200)).FirstOrDefault(i => i.Resolve > i.Start + 31);
            if (inc is not null) targets.Add((seed, inc));
        }
        foreach (var (seed, inc) in targets)
        {
            bool closeCase = inc.Start + 30 > Close;
            Day(seed, (r, t) =>
            {
                long v = r.Kernel.CurrentState.Tick;
                if (v < inc.Start || v >= inc.Resolve) return;
                int slot = r.Street.FindIncident(inc.Id);
                Assert.True(slot >= 0);
                long deadline = r.Street.ResponseDeadlineTick(slot);
                Assert.Equal(closeCase ? Close : inc.Start + 30, deadline);
                long n = StreetState.CountdownTicks(deadline, v);
                if (!closeCase && v == inc.Start + 28) Assert.Equal(1, n);
                if (!closeCase && v == inc.Start + 29) Assert.Equal(0, n);
                var fork = new SimulationKernel([new TimeSystem(), r.Engine], initialState: r.Kernel.CurrentState, street: r.Kernel.CaptureStreet());
                var res = fork.SubmitStreetResponse(inc.Id, IncidentResponse.DoNothing);
                if (n >= 1) Assert.Equal(ResponseResult.Accepted, res); else Assert.Equal(ResponseResult.WindowClosed, res);
                if (closeCase) checkedClose++; else checkedNormal++;
            }, lastTick: Math.Min(1440, inc.Resolve + 1));
        }
        output.WriteLine($"TC-INC-15: {targets.Count} su co, {checkedNormal} tick (han start+30) + {checkedClose} tick (han dong cua) -- N(v) >= 1 <=> Accepted");
        Assert.True(checkedNormal > 60 && checkedClose > 2);
    }
}
