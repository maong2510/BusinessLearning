using System.Text.Json;
using CapitalPulse.Sim.Application.Street;

namespace CapitalPulse.Presentation.Shared.Street;

/// <summary>1 su kien tren day dien: <c>[code, sec, agentId, ...args, [nodePath]]</c> (04 Sec 20.8.3).</summary>
public sealed record WireEvent(int Code, int Sec, uint AgentId, long[] Args, ushort[]? NodePath);

/// <summary>1 khung <c>Delta</c> (tick): clk, seq, hash chuoi su kien, su kien, <c>sum</c>.</summary>
public sealed record StreetFrame(long Tick, int Day, int MinuteOfDay, int Period, ulong? SeqFrom, ulong? SeqTo, string EventLogHash, IReadOnlyList<WireEvent> Events, TickSummary Sum);

public sealed record StreetHello(int StreetId, ulong WorldSeed, string LayoutHash, string RulesetVersion, long Tick, IReadOnlyList<int> PeriodPolicy);

/// <summary>Loi lech dong bo (BR-052/Sec 20.10 muc 3): lo seq, sum khong khop state reducer -&gt; client phai <c>Resync</c>.</summary>
public sealed class ClientDesyncException(string message) : Exception(message);

/// <summary>Doc dong JSON cua <c>slice1.events.jsonl</c> (hello / d / end). Presentation: chi doc, khong ghi nguoc.</summary>
public static class StreetFrameReader
{
    public static (string Kind, StreetHello? Hello, StreetFrame? Frame) Parse(string line)
    {
        using var doc = JsonDocument.Parse(line);
        var root = doc.RootElement;
        string kind = root.GetProperty("k").GetString()!;
        switch (kind)
        {
            case "hello":
                return (kind, new StreetHello(root.GetProperty("street").GetInt32(), root.GetProperty("worldSeed").GetUInt64(), root.GetProperty("layoutHash").GetString()!,
                    root.GetProperty("rulesetVersion").GetString()!, root.GetProperty("tick").GetInt64(),
                    root.GetProperty("periodPolicy").EnumerateArray().Select(x => x.GetInt32()).ToArray()), null);
            case "d":
                return (kind, null, ParseFrame(root));
            default:
                return (kind, null, null);
        }
    }

    private static StreetFrame ParseFrame(JsonElement root)
    {
        var clk = root.GetProperty("clk");
        var seq = root.GetProperty("seq");
        ulong? from = null, to = null;
        if (seq.GetArrayLength() == 2) { from = seq[0].GetUInt64(); to = seq[1].GetUInt64(); }
        var events = new List<WireEvent>();
        foreach (var e in root.GetProperty("ev").EnumerateArray())
        {
            int n = e.GetArrayLength();
            ushort[]? path = null;
            int argEnd = n;
            if (e[n - 1].ValueKind == JsonValueKind.Array)
            {
                path = e[n - 1].EnumerateArray().Select(x => (ushort)x.GetInt32()).ToArray();
                argEnd = n - 1;
            }
            var args = new long[argEnd - 3];
            for (int i = 3; i < argEnd; i++) args[i - 3] = e[i].GetInt64();
            events.Add(new WireEvent(e[0].GetInt32(), e[1].GetInt32(), e[2].GetUInt32(), args, path));
        }
        var sumEl = root.GetProperty("sum");
        var stores = sumEl.GetProperty("s").EnumerateArray()
            .Select(s => new StoreSummary((ushort)s[0].GetInt32(), s[1].GetInt32(), s[2].GetInt32(), s[3].GetInt32(), s[4].GetInt32())).ToArray();
        var sum = new TickSummary(sumEl.GetProperty("a").GetInt32(), sumEl.GetProperty("b").GetInt32(), sumEl.GetProperty("amb").GetInt64(), stores);
        return new StreetFrame(root.GetProperty("tick").GetInt64(), clk.GetProperty("d").GetInt32(), clk.GetProperty("m").GetInt32(), clk.GetProperty("p").GetInt32(),
            from, to, root.GetProperty("h").GetString()!, events, sum);
    }
}

/// <summary>
/// <b>StreetViewReducer</b> (C#, tham chieu) -- <c>(state, frame) -&gt; state</c> THUAN tren khung Delta (04 Sec 20.8.5, 20.10; VS1.4). Nguon DUY NHAT cua trang thai canh phia client:
/// camera/avatar KHONG dung o day (rao chan #10). <c>ToSnapshot()</c> cho ra <see cref="StreetSnapshot"/> chuan tac de so voi snapshot cua server (P-SNAP:
/// <c>Fold(Snapshot(t0), Deltas(t0..t1)) == Snapshot(t1)</c>) va voi reducer JS (golden chung). Khong float. Tu kiem moi frame: <c>sum</c> khop state, <c>seq</c> lien tuc (loi =&gt; <see cref="ClientDesyncException"/>).
/// </summary>
public sealed class StreetViewReducer
{
    private sealed class A
    {
        public uint Id, Appearance, Ticket; public int Persona, State, Sf, Speed, Seat; public int WalkT0; public ushort[] WalkPath = [];
    }

    private sealed class S
    {
        public ushort Id; public int Open, Staff; public long NextToggle = -1; public List<uint> Queue = [];
    }

    private readonly Dictionary<uint, A> _agents = [];
    private readonly Dictionary<ushort, S> _stores = [];
    private readonly Dictionary<uint, IncidentSnapshot> _incidents = [];
    public IReadOnlyCollection<IncidentSnapshot> Incidents => _incidents.Values;
    public long Tick { get; private set; }
    public int Day { get; private set; }
    public int MinuteOfDay { get; private set; }
    public int Period { get; private set; }
    public ulong LastSeq { get; private set; }
    public string EventLogHash { get; private set; } = "0000000000000000";
    public string LayoutHash { get; private set; } = "";
    public TickSummary Sum { get; private set; } = new(0, 0, 0, []);
    public IReadOnlyList<int> PeriodPolicy { get; private set; } = [];

    public int AgentCount => _agents.Count;

    public void ApplyHello(StreetHello h)
    {
        LayoutHash = h.LayoutHash;
        Tick = h.Tick;
        PeriodPolicy = h.PeriodPolicy;
    }

    /// <summary>Khoi tao tu Snapshot (keyframe, Resume xa/Resync, Sec 20.8.5).</summary>
    public static StreetViewReducer FromSnapshot(StreetSnapshot s)
    {
        var r = new StreetViewReducer { Tick = s.Tick, Day = s.Day, MinuteOfDay = s.MinuteOfDay, Period = s.Period, LastSeq = s.LastSeq, EventLogHash = s.EventLogHash, LayoutHash = s.LayoutHash, Sum = s.Sum };
        foreach (var a in s.Agents)
            r._agents[a.AgentId] = new A
            {
                Id = a.AgentId, Appearance = a.AppearanceSeed, Persona = a.Persona, State = a.State, Sf = a.StorefrontId, Ticket = a.TicketId, Speed = a.Speed, Seat = a.SeatId,
                WalkT0 = a.Walk?.T0Sec ?? 0, WalkPath = a.Walk?.Path.ToArray() ?? [],
            };
        foreach (var inc in s.Incidents) r._incidents[inc.IncidentId] = inc;
        foreach (var st in s.Storefronts)
            r._stores[st.StorefrontId] = new S { Id = st.StorefrontId, Open = st.OpenNow, Staff = st.StaffOnDuty, NextToggle = st.NextToggleTick, Queue = [.. st.OrderQueue] };
        return r;
    }

    /// <summary>Ap 1 frame. Nem <see cref="ClientDesyncException"/> neu lo seq hoac <c>sum</c> lech state (client se Resync).</summary>
    public void ApplyFrame(StreetFrame f)
    {
        if (f.Events.Count > 0)
        {
            ulong first = f.SeqFrom ?? throw new ClientDesyncException("frame co su kien nhung khong co seq");
            if (first != LastSeq + 1) throw new ClientDesyncException($"lo seq: ky vong {LastSeq + 1}, nhan {first} (BR-052)");
        }
        foreach (var e in f.Events) Apply(f.Tick, e);
        if (f.SeqTo is { } to) LastSeq = to;
        Tick = f.Tick; Day = f.Day; MinuteOfDay = f.MinuteOfDay; Period = f.Period; EventLogHash = f.EventLogHash; Sum = f.Sum;
        SelfCheck();
    }

    private void SelfCheck()
    {
        if (Sum.Active != _agents.Count) throw new ClientDesyncException($"sum.a={Sum.Active} != so agent reducer {_agents.Count}");
        foreach (var st in Sum.Stores)
        {
            if (!_stores.TryGetValue(st.StorefrontId, out var s)) throw new ClientDesyncException($"sum co quan {st.StorefrontId} chua biet");
            int inPrep = _agents.Values.Count(a => a.Sf == st.StorefrontId && a.State == 6);
            int seated = _agents.Values.Count(a => a.Sf == st.StorefrontId && a.State == 7);
            if (st.OrderQueueLen != s.Queue.Count)
                throw new ClientDesyncException($"sum.orderQueueLen quan {st.StorefrontId}={st.OrderQueueLen} lech reducer");
            if (st.InPrep != inPrep || st.Seated != seated) throw new ClientDesyncException($"sum.inPrep/seated quan {st.StorefrontId} lech reducer");
        }
    }


    private void Apply(long tick, WireEvent e)
    {
        long[] a = e.Args;
        switch (e.Code)
        {
            case 1: // Spawned
                _agents[e.AgentId] = new A { Id = e.AgentId, Appearance = (uint)a[0], Persona = (int)a[1], Speed = (int)a[2], State = 1, WalkT0 = (int)(tick * 60 + e.Sec), WalkPath = e.NodePath ?? [] };
                break;
            case 2: // Walk
                if (_agents.TryGetValue(e.AgentId, out var w)) { w.Speed = (int)a[0]; w.WalkT0 = (int)(tick * 60 + e.Sec); w.WalkPath = e.NodePath ?? []; }
                break;
            case 3: // StoreDecision
                if (_agents.TryGetValue(e.AgentId, out var d)) { if (a[1] == 1) d.Sf = (int)a[0]; else Set(d, 9); }
                break;
            case 4: // JoinedQueue
                if (_agents.TryGetValue(e.AgentId, out var j)) { Set(j, 3); GetStore((ushort)a[0]).Queue.Add(e.AgentId); }
                break;
            case 5: // BalkedAtDoor
                if (_agents.TryGetValue(e.AgentId, out var b)) Set(b, 9);
                break;
            case 6: // BalkedInQueue
                if (_agents.TryGetValue(e.AgentId, out var bq)) { Dequeue(bq); Set(bq, 9); }
                break;
            case 19: // WaitingSeat
                if (_agents.TryGetValue(e.AgentId, out var ws)) { Dequeue(ws); Set(ws, 5); }
                break;
            case 7: // OrderPlaced
                if (_agents.TryGetValue(e.AgentId, out var o)) { Dequeue(o); o.Ticket = (uint)a[1]; Set(o, 6); }
                break;
            case 11: // PaymentStarted
                if (_agents.TryGetValue(e.AgentId, out var ps)) Set(ps, 8);
                break;
            case 15: // Seated
                if (_agents.TryGetValue(e.AgentId, out var se)) { Set(se, 7); se.Seat = (int)a[1]; }
                break;
            case 13 or 14 or 16: // PaymentFailedExit / AbandonedWaiting / LeftStore
                if (_agents.TryGetValue(e.AgentId, out var l)) Set(l, 9);
                break;
            case 18: // Despawned
                if (_agents.TryGetValue(e.AgentId, out var ds)) { Dequeue(ds); _agents.Remove(e.AgentId); }
                break;
            case 23: // StorefrontState
                { var s = GetStore((ushort)a[0]); s.Open = (int)a[1]; s.NextToggle = a[2]; }
                break;
            case 25: // ShiftChanged
                GetStore((ushort)a[0]).Staff = (int)a[1];
                break;
            case 20: // IncidentStarted [incidentId, defCode, scope, storefrontId, severity, durationTicks] (VS1.5); startTick = tick cua frame
                _incidents[(uint)a[0]] = new IncidentSnapshot((uint)a[0], (int)a[1], (int)a[3], tick, (int)a[5], (int)a[4], 0);
                break;
            case 26: // IncidentUpdated [incidentId, bottleneck, severity]
                if (_incidents.TryGetValue((uint)a[0], out var iu)) _incidents[iu.IncidentId] = iu with { Bottleneck = (int)a[1], Severity = (int)a[2] };
                break;
            case 22: // IncidentResolved [incidentId, resolution]
                _incidents.Remove((uint)a[0]);
                break;
            default:
                break; // PrepStarted/PrepCompleted/Served/PaymentCompleted/PeriodChanged: khong doi trang thai nhin duoc
        }
    }

    private static void Set(A a, int state) { a.State = state; if (state != 7) a.Seat = 0; }

    private S GetStore(ushort id)
    {
        if (!_stores.TryGetValue(id, out var s)) _stores[id] = s = new S { Id = id };
        return s;
    }

    private void Dequeue(A a)
    {
        if (a.Sf != 0 && _stores.TryGetValue((ushort)a.Sf, out var s)) s.Queue.Remove(a.Id);
    }

    /// <summary>Snapshot chuan tac cua state reducer (so voi snapshot server / reducer JS).</summary>
    public StreetSnapshot ToSnapshot()
    {
        var agents = _agents.Values.OrderBy(x => x.Id).Select(x => new AgentSnapshot(
            x.Id, x.Appearance, x.Persona, x.State, x.Sf, x.Ticket, x.Speed, new WalkSnapshot(x.WalkT0, x.WalkPath), x.Seat)).ToArray();
        var stores = _stores.Values.OrderBy(x => x.Id).Select(x => new StorefrontSnapshot(
            x.Id, x.Open, x.Staff, x.NextToggle, x.Queue.ToArray(),
            _agents.Values.Count(a => a.Sf == x.Id && a.State == 6), _agents.Values.Count(a => a.Sf == x.Id && a.State == 7))).ToArray();
        var incidents = _incidents.Values.OrderBy(x => x.IncidentId).ToArray();
        return new StreetSnapshot(Tick, Day, MinuteOfDay, Period, LastSeq, EventLogHash, LayoutHash, agents, stores, incidents, Sum);
    }
}
