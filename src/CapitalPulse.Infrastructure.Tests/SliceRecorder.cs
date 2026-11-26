using System.Text;
using CapitalPulse.Sim.Application.Simulation;
using CapitalPulse.Sim.Application.Street;
using CapitalPulse.Sim.Domain.Primitives;
using CapitalPulse.Sim.Domain.Simulation;
using CapitalPulse.Sim.Domain.Street;
using CapitalPulse.Sim.Domain.Time;
using CapitalPulse.Sim.Infrastructure.Street;

namespace CapitalPulse.Infrastructure.Tests;

/// <summary>Ket qua 1 lan ghi kich ban slice: dong frame (hello/d/end), snapshot server tung tick (canonical JSON) va hash cuoi. Dung chung cho golden C#, reducer C# va golden JS.</summary>
internal sealed class SliceRecording
{
    public required List<string> EventLines { get; init; }
    public required List<(long Tick, string SnapshotJson)> Snapshots { get; init; }
    public required List<StreetSnapshot> SnapshotObjects { get; init; }
    public required ulong EventLogHash { get; init; }
    public required ulong StateHash { get; init; }
    public required ulong PerTickDigest { get; init; }
    public required long EventCount { get; init; }
    public required long LastTick { get; init; }
    public required string LayoutHash { get; init; }
    public required StreetEngine Engine { get; init; }

    public string EventsJsonl => string.Join("\n", EventLines) + "\n";

    /// <summary>Golden snapshot: moi tick 1 dong <c>{"tick","fnv"}</c>; moi 30 tick (keyframe, Sec 20.8.5) va tick cuoi them <c>"snapshot"</c> day du.</summary>
    public string SnapshotsJsonl
    {
        get
        {
            var sb = new StringBuilder();
            for (int i = 0; i < Snapshots.Count; i++)
            {
                var (tick, json) = Snapshots[i];
                string fnv = Fnv1a64.Hash(Encoding.UTF8.GetBytes(json)).ToString("x16");
                sb.Append("{\"tick\":").Append(tick).Append(",\"fnv\":\"").Append(fnv).Append('"');
                if (tick % 30 == 0 || i == Snapshots.Count - 1) sb.Append(",\"snapshot\":").Append(json);
                sb.Append("}\n");
            }
            return sb.ToString();
        }
    }
}

internal static class SliceRecorder
{
    /// <summary>Chuoi phien ban luat (hello.rulesetVersion). VS1.5: bep that + OrderStation + su co + he so dich vu =&gt; <c>vs1.5-d</c> / <c>vs1.5-s</c>. <b>VS1.5B</b> (Eco 18.10.3: luat ket thuc INC-01 R12, <c>StreetState</c> STS4, fixture F2 seed 130) =&gt; <c>vs1.5b-d</c> (che do D, lat cat 16:00; su kien khong doi, chi doi hash trang thai cuoi) va <c>vs1.5b-s</c> (che do S, replay INC-01 F2). <b>VS1.6</b> (gia khoa luc OrderPlaced, gia niem yet theo quan, <c>StreetState</c> STS5) =&gt; <c>vs1.6-d</c> / <c>vs1.6-s</c>:
    /// su kien va EventLogHash KHONG doi (hanh vi khong doi), chi doi <c>end.stateHash</c>.</summary>
    public const string RulesetVersion = "vs1.6-d";
    public const string Inc01RulesetVersion = "vs1.6-s";

    /// <summary>Lat cat VS1.3 (16:00-16:45, che do D): chay toi khi het cua so sinh khach va khong con agent (hoac <paramref name="maxTicks"/>).</summary>
    public static SliceRecording Run(StreetLayout layout, ulong seed = Slice1Scenario.DefaultWorldSeed, StreetParams? p = null, int maxTicks = 3000)
    {
        var (kernel, engine) = Slice1Scenario.Create(layout, seed, p);
        long windowEnd = (p ?? Slice1Scenario.DefaultParams()).DemandWindow!.Value.EndTick;
        return Record(layout, seed, kernel, engine, RulesetVersion, Slice1Scenario.StartTick, maxTicks, (tick, st) => tick >= windowEnd && st.ActiveCount == 0, null);
    }

    /// <summary>
    /// Replay INC-01 (VS1.5): <see cref="Inc01Scenario"/> (thu Sau, che do S, Erlang-4) tu 15:30 toi <paramref name="lastTick"/> (mac dinh 18:30). <paramref name="respondAtTick"/>: neu co, tai tick do (truoc khi chay tick) gui
    /// <c>RespondIncident(ADD_STAFF)</c> cho su co INC-01 DANG HOAT DONG dau tien (kich ban "co phan hoi cua nguoi choi"); null = "khong lam gi" (Auto).
    /// </summary>
    public static SliceRecording RunInc01(StreetLayout layout, ulong seed = Inc01Scenario.DefaultWorldSeed, StreetParams? p = null, long lastTick = Inc01Scenario.ReplayLastTick, long? respondAtTick = null)
    {
        var (kernel, engine) = Inc01Scenario.Create(layout, seed, p);
        Action<SimulationKernel, long>? before = null;
        if (respondAtTick is { } at)
            before = (k, tick) =>
            {
                if (tick != at) return;
                var st = k.Street!;
                for (int i = 0; i < StreetState.MaxIncidents; i++)
                    if (st.IncId[i] != 0 && st.IncNumber[i] == 1) { k.EnqueueStreetResponse(st.IncId[i], IncidentResponse.AddStaff); break; }
            };
        return Record(layout, seed, kernel, engine, Inc01RulesetVersion, Inc01Scenario.StartTick, (int)(lastTick - Inc01Scenario.StartTick + 1), (tick, _) => tick >= lastTick, before);
    }

    private static SliceRecording Record(StreetLayout layout, ulong seed, SimulationKernel kernel, StreetEngine engine, string ruleset, long startTick, int maxTicks,
        Func<long, StreetState, bool> stop, Action<SimulationKernel, long>? beforeTick)
    {
        var lines = new List<string>
        {
            StreetEventJsonEncoder.Hello(layout.StreetId, seed, layout.LayoutHash, ruleset, startTick - 1, DayPeriodPolicy.Default.StartMinutes()),
        };
        var snaps = new List<(long, string)>();
        var snapObjs = new List<StreetSnapshot>();
        var digest = Fnv1a64.Create();
        long events = 0;
        WorldState last = default;
        for (int i = 0; i < maxTicks; i++)
        {
            beforeTick?.Invoke(kernel, startTick + i);
            last = kernel.AdvanceTick();
            digest.AddU64(last.StateHash);
            digest.AddU64(last.EventLogHash);
            var st = kernel.Street!;
            var sum = engine.BuildSummary(last.Clock, st);
            lines.Add(StreetEventJsonEncoder.Frame(layout.StreetId, last.Tick, last.Clock, last.EventLogHash, kernel.LastTickEvents, sum));
            var snap = engine.BuildSnapshot(last.Clock, last.NextEventSeq - 1, last.EventLogHash, st);
            snapObjs.Add(snap);
            snaps.Add((last.Tick, snap.ToCanonicalJson()));
            events += kernel.LastTickEvents.Count;
            if (stop(last.Tick, st)) break;
        }
        lines.Add(StreetEventJsonEncoder.End(last.Tick, last.StateHash, last.EventLogHash, events));
        return new SliceRecording
        {
            EventLines = lines, Snapshots = snaps, SnapshotObjects = snapObjs, EventLogHash = last.EventLogHash, StateHash = last.StateHash, PerTickDigest = digest.Value,
            EventCount = events, LastTick = last.Tick, LayoutHash = layout.LayoutHash, Engine = engine,
        };
    }
}
