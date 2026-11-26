using CapitalPulse.Sim.Application.Simulation;
using CapitalPulse.Sim.Application.Street;
using CapitalPulse.Sim.Domain.Fnb;
using CapitalPulse.Sim.Domain.Simulation;
using CapitalPulse.Sim.Domain.Street;
using Xunit.Sdk;

namespace CapitalPulse.Sim.Tests.Support;

/// <summary>Ket qua 1 lan chay kich ban Street (Sim thuan, khong I/O) -- su kien theo tick, hash tung tick. Public de Infrastructure.Tests dung lai.</summary>
public sealed class StreetRun
{
    public required SimulationKernel Kernel { get; init; }
    public required StreetEngine Engine { get; init; }
    public List<(long Tick, SimEvent Event)> Events { get; } = [];
    public List<ulong> StateHashes { get; } = [];
    public List<ulong> EventLogHashes { get; } = [];
    public long LastTick { get; set; }
    public StreetState Street => Kernel.Street!;

    /// <summary>Su kien nhom theo agent (agentId != 0), giu thu tu phat.</summary>
    public Dictionary<uint, List<(long Tick, SimEvent Event)>> ByAgent()
    {
        var map = new Dictionary<uint, List<(long, SimEvent)>>();
        foreach (var (t, e) in Events)
        {
            if (e.AgentId == 0) continue;
            if (!map.TryGetValue(e.AgentId, out var list)) map[e.AgentId] = list = [];
            list.Add((t, e));
        }
        return map;
    }
}

/// <summary>Kiem tra tinh nhat quan noi bo cua <see cref="StreetState"/> (hang doi/quay/ghe khop trang thai agent).</summary>
public static class StreetInvariants
{
    /// <param name="tickEndSec">Giay bat dau cua tick KE TIEP (60 x (T+1)); dung kiem bat bien dong ho kien nhan (Eco 18.9.5 T13/T14).</param>
    public static void Check(StreetState st, int tickEndSec = int.MaxValue)
    {
        int active = 0;
        var inQueue = new int[st.Capacity];
        var inStation = new int[st.Capacity];
        var inSeatWait = new int[st.Capacity];
        var seatCount = new int[st.Capacity];
        for (int s = 0; s < st.StoreCount; s++)
        {
            for (int i = 0; i < st.Order[s].QueueCount; i++) inQueue[st.Order[s].QueueAt(i)]++;
            for (int i = 0; i < st.SeatWaitCount[s]; i++) inSeatWait[st.SeatWaitSlots[s * st.Capacity + i]]++;
            for (int k = 0; k < st.Order[s].MaxServers; k++) { int a = st.Order[s].ServerAgent(k); if (a >= 0) inStation[a]++; }
            for (int k = 0; k < st.MaxSeats; k++) { int a = st.SeatOwner[s * st.MaxSeats + k]; if (a >= 0) { seatCount[a]++; Req(st.SeatId[a] == k + 1, $"slot {a}: SeatId {st.SeatId[a]} != {k + 1}"); } }
        }
        for (int i = 0; i < st.Capacity; i++)
        {
            var state = (AgentState)st.State[i];
            if (state == AgentState.None) { Req(inQueue[i] + inStation[i] + inSeatWait[i] + seatCount[i] == 0, $"slot trong {i} van nam trong hang/quay/ghe"); continue; }
            active++;
            Req(state != AgentState.Retired, $"slot {i} o Retired (phai duoc giai phong)");
            Req(inQueue[i] == (state == AgentState.QueuedOrder ? 1 : 0), $"slot {i} state {state} inQueue={inQueue[i]}");
            // Combined (Eco 18.9.3): server giu khach tu luc goi mon toi luc thu tien => Ordering (bat buoc) / WaitingPrep / Paying co the giu quay; Split chi Ordering.
            if (state == AgentState.Ordering) Req(inStation[i] == 1, $"slot {i} Ordering nhung khong giu quay");
            else if (state is AgentState.WaitingPrep or AgentState.Paying) Req(inStation[i] <= 1, $"slot {i} giu {inStation[i]} quay");
            else Req(inStation[i] == 0, $"slot {i} state {state} van giu quay");
            // Dong ho kien nhan (Eco 18.9.1): chay tu EnterConfirmed toi PrepStarted -- khach o cho ghe/hang/quay KHONG duoc qua han (T13/T14, BUG-010).
            bool pendingPrep = state == AgentState.WaitingPrep && !st.HasFlag(i, AgentFlags.PrepStarted);   // [VS1.5 Split] ve con cho bep: dong ho kien nhan VAN chay den PrepStarted
            if ((state is AgentState.WaitingSeat or AgentState.QueuedOrder or AgentState.Ordering || pendingPrep) && tickEndSec != int.MaxValue)
            {
                Req(st.JoinSec[i] + st.PatienceSec[i] >= tickEndSec, $"slot {i} state {state} qua han kien nhan: join {st.JoinSec[i]} + T_i {st.PatienceSec[i]} < {tickEndSec} (BUG-010)");
                Req(tickEndSec - st.JoinSec[i] <= 45 * 60 + 60, $"slot {i} {state} cho qua T_wait,max 45 phut");
            }
            Req(inSeatWait[i] == (state == AgentState.WaitingSeat ? 1 : 0), $"slot {i} state {state} inSeatWait={inSeatWait[i]}");
            Req(seatCount[i] == (st.HasFlag(i, AgentFlags.SeatReserved) ? 1 : 0), $"slot {i} seatCount={seatCount[i]} flag={st.HasFlag(i, AgentFlags.SeatReserved)}");
            Req(st.AgentId[i] != 0, $"slot {i} khong co AgentId");
        }
        // [VS1.5] bep THAT: so ve cho = so khach WaitingPrep chua PrepStarted; moi ve cho thuoc dung 1 khach WaitingPrep chua PrepStarted; khach da PrepStarted co ve trong slot bep (hoac da xong)
        for (int s = 0; s < st.StoreCount; s++)
        {
            int waitingNoStart = 0;
            for (int i = 0; i < st.Capacity; i++)
                if (st.State[i] == (byte)AgentState.WaitingPrep && st.StoreIdx[i] == s && !st.HasFlag(i, AgentFlags.PrepStarted)) waitingNoStart++;
            Req(waitingNoStart == st.Kitchen[s].PendingCount, $"quan {s}: {waitingNoStart} khach WaitingPrep chua PrepStarted != {st.Kitchen[s].PendingCount} ve cho trong KitchenQueue");
            foreach (uint tid in st.Kitchen[s].PendingTicketIds())
            {
                int a = -1;
                for (int i = 0; i < st.Capacity; i++) if (st.TicketId[i] == tid && st.State[i] != 0) a = i;
                Req(a >= 0 && st.State[a] == (byte)AgentState.WaitingPrep && !st.HasFlag(a, AgentFlags.PrepStarted), $"ve cho #{tid} khong thuoc khach WaitingPrep chua PrepStarted");
            }
            Req(st.Kitchen[s].BusyCount <= st.Kitchen[s].MaxSlots, "bep chay qua so slot");
            // [VS1.5B, BUG-017 / BR-055] khong co slot bep RANH trong khi con ve cho (sau moi tick): slot moi (ADD_STAFF) hoac slot vua xong phai nhan ve ngay trong tick do
            Req(st.Kitchen[s].PendingCount == 0 || st.Kitchen[s].BusyCount >= st.Kitchen[s].ActiveSlots, $"quan {s}: {st.Kitchen[s].PendingCount} ve cho nhung chi {st.Kitchen[s].BusyCount}/{st.Kitchen[s].ActiveSlots} slot bep dang lam (slot ranh)");
        }
        Req(active == st.ActiveCount, "ActiveCount sai");
        Req(st.SpawnedCount - st.DespawnedCount == active, $"bao toan #Spawned = #Despawned + #active vi pham: {st.SpawnedCount} - {st.DespawnedCount} != {active}");
    }

    private static void Req(bool ok, string message)
    {
        if (!ok) throw new XunitException("StreetState khong nhat quan: " + message);
    }
}

public static class StreetRig
{
    public static StreetLayout Layout() => StreetLayout.Create(TestLayouts.Valid(), TestLayouts.Rules);

    /// <summary>Chay dung <paramref name="ticks"/> tick voi kernel [TimeSystem, StreetEngine]; moi tick kiem tra tinh nhat quan.</summary>
    public static StreetRun Run(StreetLayout layout, StreetParams p, ICustomerChoiceModel choice, ulong seed, long startTick, int ticks, bool check = true)
    {
        var engine = new StreetEngine(layout, p, choice);
        var kernel = new SimulationKernel([new TimeSystem(), engine], initialState: WorldState.CreateSeeded(seed, startTick), street: engine.CreateState());
        var run = new StreetRun { Kernel = kernel, Engine = engine };
        for (int i = 0; i < ticks; i++) Step(run, check);
        return run;
    }

    public static void Step(StreetRun run, bool check = true)
    {
        var s = run.Kernel.AdvanceTick();
        run.LastTick = s.Tick;
        run.StateHashes.Add(s.StateHash);
        run.EventLogHashes.Add(s.EventLogHash);
        foreach (var e in run.Kernel.LastTickEvents) run.Events.Add((s.Tick, e));
        if (check) StreetInvariants.Check(run.Street, checked((int)((s.Tick + 1) * 60)));
    }

    /// <summary>Kich ban slice VS1.3 (16:00-16:45, Beverage): chay toi khi het cua so sinh khach VA khong con agent song (hoac toi maxTicks).</summary>
    public static StreetRun RunSlice(ulong seed = Slice1Scenario.DefaultWorldSeed, StreetParams? p = null, StreetLayout? layout = null, int maxTicks = 3000, bool check = true)
    {
        var (kernel, engine) = Slice1Scenario.Create(layout ?? Layout(), seed, p);
        var run = new StreetRun { Kernel = kernel, Engine = engine };
        long windowEnd = (p ?? Slice1Scenario.DefaultParams()).DemandWindow!.Value.EndTick;
        for (int i = 0; i < maxTicks; i++)
        {
            Step(run, check);
            if (run.LastTick >= windowEnd && run.Street.ActiveCount == 0) break;
        }
        return run;
    }

    /// <summary>Chay ca ngay tu tick 0 (khong cua so) voi tham so Beverage va choice co dinh cua fixture.</summary>
    public static StreetRun RunDays(int days, ulong seed, StreetParams? p = null, StreetLayout? layout = null, ICustomerChoiceModel? choice = null, bool check = false)
        => Run(layout ?? Layout(), p ?? StreetParamsFactory.ForFormat(FnbFormat.Beverage), choice ?? Slice1Scenario.DefaultChoice(), seed, 0, days * 1440, check);
}
