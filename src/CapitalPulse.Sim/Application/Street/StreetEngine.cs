using CapitalPulse.Sim.Domain.Fnb;
using CapitalPulse.Sim.Domain.Kitchen;
using CapitalPulse.Sim.Domain.Ordering;
using CapitalPulse.Sim.Domain.Primitives;
using CapitalPulse.Sim.Domain.Simulation;
using CapitalPulse.Sim.Domain.Street;
using CapitalPulse.Sim.Domain.Time;
using K = CapitalPulse.Sim.Domain.Street.StreetEventCodes.Internal;

namespace CapitalPulse.Sim.Application.Street;

/// <summary>
/// <b>StreetEngine</b> (M-47, 04_technical_architecture_spec.md Sec 20.3/20.1 DEC-132) -- composite <see cref="ISimSystem"/> cua Application: dieu phoi
/// <c>StreetState</c> + <c>StreetEventScheduler</c> + <c>AgentTransitions</c> + <c>StoreSchedule</c> + <c>NavGraph</c> o do phan giai GIAY game. KHONG giu trang thai
/// co thay doi (moi du lieu song nam trong <see cref="StreetState"/> => fork/snapshot dung duoc); chi giu cau hinh bat bien + tuyen duong tinh toan san.
///
/// <para><b>Trinh tu moi tick (Sec 20.3):</b> [VS1.5] dau tick: ap phan hoi su co (<c>RespondIncident</c>, hieu luc tick ke), kiem dieu kien ket thuc su co, hazard INC-04 (ham bam);
/// P1 sinh khach (che do D error-diffusion hoac S Poisson) -&gt; dat lich <c>Spawn</c> tai giay rut bang <c>CounterRng</c>; P2 vong lap <c>while (scheduler.PeekSec &lt; 60(T+1))</c>: pop theo khoa
/// <c>(SimSecond, Phase, Seq)</c> va goi ham chuyen trang thai THUAN (<see cref="AgentTransitions"/>). Pha Release(0) giai phong tai nguyen (quay xong, bep xong, thanh toan xong) TRUOC pha
/// Arrive(1) (toi cua/thoat) TRUOC pha Decide(2) (spawn, het kien nhan) o cung giay. Pipeline: <c>[TimeSystem, StreetEngine]</c> (thu tu 28 system KHONG doi, DEC-132: composite chiem slot 8-12).</para>
///
/// <para><b>VS1.5:</b> bep GIA da duoc thay bang <see cref="KitchenQueue"/> THAT (<c>PrepStarted</c> = <c>DequeueNext</c>) va quay goi mon bang <see cref="OrderStation"/>; <see cref="StationLayout.Combined"/>
/// = moi nhan vien la 1 server giu khach end-to-end (slot bep = server), <see cref="StationLayout.Split"/> = quay nha o <c>t_ord</c> roi ve cho bep (<c>c_kitchen</c> rieng). Su co INC-01 phai sinh tu trang thai (xem
/// <c>StreetEngine.Incidents.cs</c>). [VS1.6] Thanh toan noi Ledger qua <see cref="StreetPosAdapter"/> (neu co): gia KHOA luc <c>OrderPlaced</c> (BR-055), dau vao CM theo tung khach
/// (<see cref="IStorefrontMenuPort"/>); su kien public van khong co so tien (BR-050); nhanh bo sau <c>PrepStarted</c> (L1) tat mac dinh
/// (<see cref="StreetParams.EnableAbandonAfterPrep"/>); thanh toan loi tat (VS3.1). KHONG co <c>if (hasObserver)</c> (INV-STREET-OBS).</para>
/// </summary>
public sealed partial class StreetEngine : ISimSystem
{
    private readonly StreetLayout _layout;
    private readonly StreetParams _p;
    private readonly ICustomerChoiceModel _choice;
    private readonly IncidentCatalog _catalog;
    private readonly int _storeCount;
    private readonly ushort[] _spawnNodes;
    private readonly int[] _spawnIdxOfNode; // khong dung Dictionary: tra theo vi tri trong mang spawn
    private readonly ushort[] _doorNodes;
    private readonly int[] _seats;
    private readonly int[] _stations;
    private readonly NavRoute[][] _spawnToDoor;   // [spawnIdx][store]
    private readonly NavRoute[][] _doorToExit;    // [store][spawnIdx(= exit)]
    private readonly NavRoute[][] _spawnToExit;   // [spawnIdx][spawnIdx(= exit)]
    private readonly int[] _exitOfSpawn;          // spawnIdx -> exit spawnIdx

    private readonly StreetPosAdapter? _pos;

    public StreetLayout Layout => _layout;
    public StreetParams Params => _p;
    public IncidentCatalog Incidents => _catalog;
    /// <summary>[VS1.6] Cong ra Ledger (PaymentCompleted =&gt; PendingFnbSale); null = khong ghi so (hanh vi VS1.5B). KHONG doc/sua state => khong doi hash.</summary>
    public StreetPosAdapter? Pos => _pos;

    /// <param name="pos">[VS1.6] <see cref="StreetPosAdapter"/> (thanh toan =&gt; <c>PendingFnbSale</c> vao <c>LedgerOutbox</c>, nguon <c>Simulated</c>); null = khong noi Ledger.</param>
    public StreetEngine(StreetLayout layout, StreetParams? parameters = null, ICustomerChoiceModel? choice = null, StreetPosAdapter? pos = null)
    {
        _pos = pos;
        _layout = layout ?? throw new ArgumentNullException(nameof(layout));
        _p = parameters ?? new StreetParams();
        _catalog = _p.Incidents ?? IncidentCatalog.Release;
        if (_p.Incidents is null) _catalog.AssertReleaseSafe();   // [VS1.5B, INFO QA] duong chay MAC DINH (ban phat hanh) luon qua cong an toan; catalog tuy chinh (test/debug co bo phun loi) la lua chon co chu y cua nguoi goi
        _storeCount = layout.Storefronts.Count;
        _choice = choice ?? new FixedChoiceModel(Enumerable.Repeat(10_000 / _storeCount, _storeCount).ToArray());
        if (_p.PersonaShareBps.Length != 5 || _p.PersonaShareBps.Sum() != 10_000) throw new ArgumentException("PersonaShareBps phai co 5 phan tu, tong 10.000.");
        if (_p.PaymentShareBps.Length != 3 || _p.PaymentShareBps.Sum() != 10_000) throw new ArgumentException("PaymentShareBps phai co 3 phan tu, tong 10.000.");
        if (_p.StaffOnDutyWhenOpen < 1 || _p.MaxStaff < _p.StaffOnDutyWhenOpen || _p.MaxStaff > 16) throw new ArgumentException("StaffOnDutyWhenOpen phai trong [1, MaxStaff <= 16].");
        if (_p.SplitKitchenSlots < 1 || _p.SplitKitchenSlots > _p.MaxStaff) throw new ArgumentException("SplitKitchenSlots phai trong [1, MaxStaff].");

        _spawnNodes = layout.Nodes.Where(n => n.IsSpawn).Select(n => n.Id).OrderBy(x => x).ToArray();
        if (_spawnNodes.Length < 2) throw new ArgumentException("Layout can it nhat 2 nut Spawn* (vao + thoat).");
        _spawnIdxOfNode = new int[ushort.MaxValue + 1];
        Array.Fill(_spawnIdxOfNode, -1);
        for (int i = 0; i < _spawnNodes.Length; i++) _spawnIdxOfNode[_spawnNodes[i]] = i;

        _doorNodes = layout.Storefronts.Select(s => s.DoorNode).ToArray();
        _seats = layout.Storefronts.Select(s => s.Seats).ToArray();
        _stations = layout.Storefronts.Select(s => s.OrderStations).ToArray();
        _exitOfSpawn = new int[_spawnNodes.Length];
        for (int i = 0; i < _exitOfSpawn.Length; i++) _exitOfSpawn[i] = i == 0 ? 1 : 0; // thoat = nut Spawn nho nhat khac nut vao

        var nav = layout.Navigation;
        _spawnToDoor = new NavRoute[_spawnNodes.Length][];
        _spawnToExit = new NavRoute[_spawnNodes.Length][];
        for (int s = 0; s < _spawnNodes.Length; s++)
        {
            _spawnToDoor[s] = new NavRoute[_storeCount];
            for (int d = 0; d < _storeCount; d++) _spawnToDoor[s][d] = nav.Route(_spawnNodes[s], _doorNodes[d]) ?? throw new ArgumentException($"Cua {d} khong toi duoc tu Spawn {_spawnNodes[s]}.");
            _spawnToExit[s] = new NavRoute[_spawnNodes.Length];
            for (int e = 0; e < _spawnNodes.Length; e++) _spawnToExit[s][e] = nav.Route(_spawnNodes[s], _spawnNodes[e])!;
        }
        _doorToExit = new NavRoute[_storeCount][];
        for (int d = 0; d < _storeCount; d++)
        {
            _doorToExit[d] = new NavRoute[_spawnNodes.Length];
            for (int e = 0; e < _spawnNodes.Length; e++) _doorToExit[d][e] = nav.Route(_doorNodes[d], _spawnNodes[e])!;
        }
    }

    /// <summary>So nhan vien Combined ban dau cua quan (moi nhan vien = 1 server end-to-end). <c>max(StaffOnDutyWhenOpen, OrderStations cua layout)</c> de layout nhieu quay van chay nhu VS1.3.</summary>
    private int CombinedServers(int store) => Math.Max(_p.StaffOnDutyWhenOpen, _stations[store]);

    /// <summary>Tao <see cref="StreetState"/> rong dung kich thuoc layout (tran Sim cung = <c>Limits.MaxSimulatedAgents</c>); OrderStation/KitchenQueue theo <see cref="StreetParams.StationLayout"/>.</summary>
    public StreetState CreateState()
    {
        var servers = new int[_storeCount];
        var slots = new int[_storeCount];
        int maxServers = Math.Max(_p.MaxStaff, _stations.Max());
        for (int s = 0; s < _storeCount; s++)
        {
            if (_p.StationLayout == StationLayout.Combined) { servers[s] = slots[s] = Math.Min(CombinedServers(s), maxServers); }
            else { servers[s] = _stations[s]; slots[s] = _p.SplitKitchenSlots; }
        }
        var st = new StreetState(_layout.Limits.MaxSimulatedAgents, _storeCount, maxServers, _seats.Max(), _spawnNodes.Length, servers, slots, _p.KitchenPolicy, _p.TCancelSec) { TempStaffCap = _p.MaxTempStaff };
        for (int s = 0; s < _storeCount; s++) st.ListedPriceMinor[s] = _p.ListedPriceMinor;   // [VS1.6] gia niem yet ban dau (doi qua EnqueuePriceChange)
        return st;
    }

    /// <summary>Tong so nhan vien dang truc (wire <c>staffOnDuty</c> khi quan mo): Combined = so server; Split = so quay + so slot bep.</summary>
    public int StaffOnDuty(StreetState st, int store)
        => _p.StationLayout == StationLayout.Combined ? st.Order[store].ActiveServers : st.Order[store].ActiveServers + st.Kitchen[store].ActiveSlots;

    // =====================================================================================================================
    // VS1.4: Summary + Snapshot (Sec 20.8.5) -- ham THUAN doc StreetState, KHONG sua state, KHONG anh huong hash (INV-STREET-OBS)

    /// <summary>"Trang thai nhin duoc" cua agent (Sec 20.8.5): AtDoor gop vao Walking, Ordering gop vao QueuedOrder (khong co su kien rieng cho 2 trang thai chuyen tiep nay).</summary>
    public static int ViewState(AgentState s) => s switch
    {
        AgentState.Walking or AgentState.AtDoor => 1,
        AgentState.QueuedOrder or AgentState.Ordering => 3,
        AgentState.WaitingSeat => 5,
        AgentState.WaitingPrep => 6,
        AgentState.Seated => 7,
        AgentState.Paying => 8,
        AgentState.Leaving => 9,
        _ => throw new InvalidOperationException("Khong co view state cho " + s),
    };

    /// <summary><c>TickSummary</c> cua tick hien tai: HUD cap quan + <c>ambientMilli = Cosmetic_milli</c> (Sec 20.4, khach nen do client sinh). <c>pendingPrep</c> = ve chua <c>PrepStarted</c> (VS1.5).</summary>
    public TickSummary BuildSummary(GameClock clock, StreetState st)
    {
        var inPrep = new int[_storeCount]; var seated = new int[_storeCount];
        int active = 0;
        for (int i = 0; i < st.Capacity; i++)
        {
            var state = (AgentState)st.State[i];
            if (state == AgentState.None) continue;
            active++;
            int store = st.StoreIdx[i];
            if (store < 0) continue;
            if (state == AgentState.WaitingPrep) inPrep[store]++;
            else if (state == AgentState.Seated) seated[store]++;
        }
        var stores = new StoreSummary[_storeCount];
        for (int s = 0; s < _storeCount; s++)
            stores[s] = new StoreSummary(_layout.Storefronts[s].Id, st.VisibleQueueLen(s), inPrep[s], st.Kitchen[s].PendingCount, seated[s]); // orderQueueLen = nguoi NHIN THAY trong hang (gom ca nguoi dang o quay, dau hang)

        var flow = _layout.Flow;
        long ambient = DemandCalculator.Compute(flow.IntentPerDay, flow.HourPpm[clock.MinuteOfDay / 60], _p.DayFactorBps, _p.SeasonBps,
            _p.WeatherWalkBps, _p.IncidentMultBps, _p.SWalkBps, flow.IotaBps, flow.NuVisBps).CosmeticMilli;
        return new TickSummary(active, 0, ambient, stores);
    }

    /// <summary>Snapshot day du (agent sap theo agentId; quan theo id; hang doi theo thu tu vao hang; su co theo incidentId). <paramref name="lastSeq"/> = <c>NextEventSeq - 1</c>.</summary>
    public StreetSnapshot BuildSnapshot(GameClock clock, ulong lastSeq, ulong eventLogHash, StreetState st)
    {
        var slots = new List<int>();
        for (int i = 0; i < st.Capacity; i++) if (st.State[i] != 0) slots.Add(i);
        slots.Sort((a, b) => st.AgentId[a].CompareTo(st.AgentId[b]));

        var agents = new List<AgentSnapshot>(slots.Count);
        foreach (int i in slots)
        {
            var state = (AgentState)st.State[i];
            int store = st.StoreIdx[i];
            var route = _layout.Navigation.Route((ushort)st.WalkFrom[i], (ushort)st.WalkTo[i])!;
            agents.Add(new AgentSnapshot(
                st.AgentId[i], st.AppearanceSeed[i], st.Persona[i], ViewState(state),
                store < 0 ? 0 : _layout.Storefronts[store].Id, st.TicketId[i], st.SpeedCmPerSec[i],
                new WalkSnapshot(st.WalkT0Sec[i], route.Nodes), state == AgentState.Seated ? st.SeatId[i] : 0));
        }

        var summary = BuildSummary(clock, st);
        var stores = new List<StorefrontSnapshot>(_storeCount);
        for (int s = 0; s < _storeCount; s++)
        {
            var inQueue = new List<(long JoinSeq, uint Id)>();
            foreach (int i in slots)
                if (st.StoreIdx[i] == s && st.State[i] is (byte)AgentState.QueuedOrder or (byte)AgentState.Ordering) inQueue.Add((st.JoinSeq[i], st.AgentId[i]));
            inQueue.Sort();
            stores.Add(new StorefrontSnapshot(_layout.Storefronts[s].Id, st.StoreAnnouncedOpen[s] ? 1 : 0, st.StoreAnnouncedOpen[s] ? StaffOnDuty(st, s) : 0,
                st.StoreNextToggleTick[s], inQueue.Select(x => x.Id).ToArray(), summary.Stores[s].InPrep, summary.Stores[s].Seated));
        }

        var incidents = new List<IncidentSnapshot>();
        for (int i = 0; i < StreetState.MaxIncidents; i++)
        {
            if (st.IncId[i] == 0) continue;
            int store = st.IncStore[i];
            int duration = IncidentDurationTicks(st, i);
            incidents.Add(new IncidentSnapshot(st.IncId[i], st.IncNumber[i], store < 0 ? 0 : _layout.Storefronts[store].Id, st.IncStartTick[i], duration, st.IncSeverity[i], st.IncBottleneck[i]));
        }
        incidents.Sort((a, b) => a.IncidentId.CompareTo(b.IncidentId));

        return new StreetSnapshot(clock.Day * (long)CapitalPulse.Sim.Domain.Time.GameCalendar.TicksPerGameDay + clock.MinuteOfDay, clock.Day, clock.MinuteOfDay, (int)clock.Period,
            lastSeq, eventLogHash.ToString("x16", System.Globalization.CultureInfo.InvariantCulture), _layout.LayoutHash, agents, stores, incidents, summary);
    }

    // =====================================================================================================================
    public void Execute(ref WorldState state, in TickContext ctx)
    {
        StreetState? st = state.Street as StreetState;
        if (st is null) return; // khong co pho -> khong lam gi

        var run = new Run(this, st, ref state, ctx);
        run.Step();
        // Run chi la struct cuc bo giu tham chieu; state duoc sua qua run.State (ref) -- xem Run.
        state = run.State;
    }

    /// <summary>He so dich vu X (Q16, ky vong 65.536) cua khach theo <see cref="StreetParams.ServiceModel"/>: Fixed = 1; Exponential = Exp(1); Erlang4 = tong 4 Exp(1)/4 (CV 0,5). So nguyen, <c>CounterRng</c> kind Service.</summary>
    public static int ServiceMultiplierQ16(ServiceTimeModel model, ulong seed, uint agentId)
    {
        switch (model)
        {
            case ServiceTimeModel.Fixed:
                return FixedMath.OneQ16;
            case ServiceTimeModel.Exponential:
                return Math.Max(1, FixedMath.ExpQuantileQ16(CounterRng.NextU32(seed, StreetRngKind.Service, agentId, 0)));
            case ServiceTimeModel.Erlang4:
            {
                long sum = 0;
                for (uint c = 0; c < 4; c++) sum += FixedMath.ExpQuantileQ16(CounterRng.NextU32(seed, StreetRngKind.Service, agentId, c));
                return (int)Math.Max(1, (sum + 2) / 4);
            }
            default:
                throw new ArgumentOutOfRangeException(nameof(model));
        }
    }

    /// <summary>Thoi gian (giay, &gt;= 1) = <c>round(baseSec x X)</c>.</summary>
    internal static int Scaled(int baseSec, int multQ16)
        => (int)Math.Max(1, IntMath.MulDiv(baseSec, multQ16, FixedMath.OneQ16, Rounding.HalfAwayFromZero));

    /// <summary>Ngu canh 1 tick (struct cuc bo, khong cap phat). Giu ban sao WorldState de gui qua cac ham tro giup roi tra lai.</summary>
    private partial struct Run
    {
        private readonly StreetEngine _e;
        private readonly StreetState _st;
        public WorldState State;
        private readonly long _tick;

        public Run(StreetEngine e, StreetState st, ref WorldState state, in TickContext ctx)
        {
            _e = e; _st = st; State = state; _tick = ctx.Tick;
        }

        // ------------------------------------------------------------------ chu ky tick
        public void Step()
        {
            if (!_st.Initialized) Initialize();
            _st.ApplyPendingPriceChanges();   // [VS1.6, BR-055] doi gia gui o tick truoc: hieu luc tu DAU tick nay (khach spawn/dat don tu day thay gia moi; don da dat giu gia khoa)
            IncidentTickStart();
            Demand();
            SimSecond limit = SimSecond.StartOfTick(_tick + 1);
            while (_st.Scheduler.TryPopDue(limit, out ScheduledEvent ev)) Handle(in ev);
        }

        private void Initialize()
        {
            SimSecond now = SimSecond.StartOfTick(_tick);
            for (int s = 0; s < _e._storeCount; s++)
            {
                bool open = _e._layout.Storefronts[s].Schedule.IsOpenAtTick(_tick);
                _st.StoreAnnouncedOpen[s] = open;
                AnnounceStore(s, open, now);
                ScheduleNextToggle(s, _tick);
            }
            _st.Initialized = true;
        }

        private void ScheduleNextToggle(int store, long fromTick)
        {
            long next = _e._layout.Storefronts[store].Schedule.NextToggleTick(fromTick);
            if (next >= 0)
                _st.Scheduler.Schedule(SimSecond.StartOfTick(next), SchedulePhase.Release, K.StoreToggle, (uint)store, 0);
        }

        private void AnnounceStore(int store, bool open, SimSecond now)
        {
            ushort sf = _e._layout.Storefronts[store].Id;
            long next = _e._layout.Storefronts[store].Schedule.NextToggleTick(now.Tick); // nextToggleTick do SIM tinh (UI "mo cua sau X" bang phep tru, Sec 20.4A)
            _st.StoreNextToggleTick[store] = next;
            Emit(StreetEventCodes.StorefrontState, now, 0, sf, open ? 1 : 0, next);
            Emit(StreetEventCodes.ShiftChanged, now, 0, sf, open ? _e.StaffOnDuty(_st, store) : 0);
        }

        // ------------------------------------------------------------------ P1: nhu cau (che do D hoac S)
        private void Demand()
        {
            var window = _e._p.DemandWindow;
            if (window is { } w && (_tick < w.StartTick || _tick >= w.EndTick)) return;

            int hour = State.Clock.MinuteOfDay / 60;
            var flow = _e._layout.Flow;
            int incidentMult = (int)IntMath.MulDiv(_e._p.IncidentMultBps, SurgeMultiplierBps(), 10_000, Rounding.HalfAwayFromZero);   // INC-04 (bo phun loi): 10.000 khi khong co
            DemandRates r = DemandCalculator.Compute(flow.IntentPerDay, flow.HourPpm[hour], _e._p.DayFactorBps, _e._p.SeasonBps,
                _e._p.WeatherWalkBps, incidentMult, _e._p.SWalkBps, flow.IotaBps, flow.NuVisBps);

            long n;
            if (_e._p.DemandMode == DemandMode.S)
            {
                int lambdaMilli = (int)IntMath.MulDiv(r.LambdaWalkMicro, 1, 1_000, Rounding.HalfAwayFromZero);   // Poisson(lambda_walk_milli) tu RngStream.StreetSpawn (Sec 20.4)
                n = PoissonInt.Sample(lambdaMilli, ref State.Rng, RngStream.StreetSpawn);
            }
            else
            {
                _st.DemandAccMicro += r.LambdaWalkMicro; // error-diffusion (Eco 18.1.2 che do D): sinh floor(A), giu phan du
                n = _st.DemandAccMicro / DemandRates.Micro;
                _st.DemandAccMicro -= n * DemandRates.Micro;
            }
            for (long k = 0; k < n; k++)
            {
                uint id = State.NextAgentId++;
                int sec = (int)CounterRng.NextUInt(State.WorldSeed, StreetRngKind.Jitter, id, 0, 60);
                _st.Scheduler.Schedule(SimSecond.FromTick(_tick, sec), SchedulePhase.Decide, K.Spawn, id, 0);
            }
        }

        // ------------------------------------------------------------------ P2: xu ly su kien
        private void Handle(in ScheduledEvent ev)
        {
            SimSecond now = ev.Sec;
            switch (ev.Kind)
            {
                case K.Spawn: Spawn(ev.EntityId, now); return;
                case K.StoreToggle: StoreToggle((int)ev.EntityId, now); return;
                case K.PrepDone: KitchenDone((uint)ev.EntityId, (int)ev.Arg, now); return;        // [VS1.5] theo ve (khong theo agent): bep giai phong du khach da bo
                case K.IncWindowEnd: IncidentWindowEnd((uint)ev.EntityId); return;
                case K.TempStaffEnd: TempStaffEnd((int)ev.EntityId, now); return;
                case K.SurgeEnd: SurgeEnd((uint)ev.EntityId, now); return;
            }

            int slot = (int)ev.Arg;
            if ((uint)slot >= (uint)_st.Capacity || _st.State[slot] == 0 || _st.AgentId[slot] != ev.EntityId) return; // su kien cu cua agent da roi di

            switch (ev.Kind)
            {
                case K.ArriveDoor: ArriveDoor(slot, now); break;
                case K.OrderDone: OrderDone(slot, now); break;
                case K.PayDone: PayDone(slot, now); break;
                case K.DwellDone: DwellDone(slot, now); break;
                case K.Despawn: Despawn(slot, now); break;
                case K.Patience: Patience(slot, now); break;
                case K.PatienceAfterPrep: PatienceAfterPrep(slot, now); break;
                default: throw new InvalidOperationException("Loai su kien Street khong biet: " + ev.Kind);
            }
        }

        private void StoreToggle(int store, SimSecond now)
        {
            bool open = _e._layout.Storefronts[store].Schedule.IsOpenAtTick(now.Tick);
            _st.StoreAnnouncedOpen[store] = open;
            AnnounceStore(store, open, now);
            ScheduleNextToggle(store, now.Tick);
            if (!open) CloseStoreIncidents(store);
        }

        private bool Accepting(int store, long tick)
        {
            var sch = _e._layout.Storefronts[store].Schedule;
            return sch.IsOpenAtTick(tick) && sch.IsOpenAtTick(tick + _e._p.LastOrderMinutes);
        }

        // ------------------------------------------------------------------ Spawn + quyet dinh vao quan
        private void Spawn(uint id, SimSecond now)
        {
            int slot = _st.AllocateSlot();
            if (slot < 0) throw new InvalidOperationException($"StreetState day ({_st.Capacity} agent): vuot tran Sim cung; khong cat am tham (Sec 20.4).");
            ulong seed = State.WorldSeed;

            _st.AgentId[slot] = id;
            Transition(slot, AgentTrigger.Spawn);
            _st.SpawnedCount++;
            _st.SpawnSec[slot] = now.Value;
            _st.SvcMultQ16[slot] = ServiceMultiplierQ16(_e._p.ServiceModel, seed, id);

            int persona = QuotaAllocator.Pick(_st.Quota(QuotaKind.Persona), _e._p.PersonaShareBps);
            _st.Persona[slot] = (byte)persona;
            uint appearance = CounterRng.NextU32(seed, StreetRngKind.Appearance, id, 0);
            _st.AppearanceSeed[slot] = appearance;
            _st.SpeedCmPerSec[slot] = _e._p.WalkSpeedCmPerSec;

            int span = _e._p.BudgetFactorMaxBps - _e._p.BudgetFactorMinBps + 1;
            long factor = _e._p.BudgetFactorMinBps + CounterRng.NextUInt(seed, StreetRngKind.Persona, id, 0, (uint)span);
            _st.BudgetMinor[slot] = IntMath.MulDiv(_e._p.ReferencePriceMinor, factor, 10_000, Rounding.HalfAwayFromZero);

            long q16 = FixedMath.ExpQuantileQ16(CounterRng.NextU32(seed, StreetRngKind.Patience, id, 0));
            long meanScaled = IntMath.MulDiv(_e._p.PatienceMeanSec, _e._p.PersonaPatienceBps[persona], 10_000, Rounding.HalfAwayFromZero);
            // Eco 18.9.1: T_i = T_min + Exp(mean = m_seg x T_pat - T_min), giu nguyen trung binh; kep T_wait,max = 45 phut.
            long expMean = Math.Max(0, meanScaled - _e._p.PatienceMinSec);
            long patience = _e._p.PatienceMinSec + IntMath.MulDiv(q16, expMean, FixedMath.OneQ16, Rounding.HalfAwayFromZero);
            if (_e._p.PatienceOverrideSec is { } forced) patience = forced;   // CHI cho kich ban oracle (Eco 18.9.4)
            _st.PatienceSec[slot] = (int)Math.Clamp(patience, 1, _e._p.MaxPatienceSec);

            int side = QuotaAllocator.Pick(_st.Quota(QuotaKind.SpawnSide), HalfWeights(_e._spawnNodes.Length));
            _st.OriginNode[slot] = _e._spawnNodes[side];
            _st.ExitNode[slot] = _e._spawnNodes[_e._exitOfSpawn[side]];
            _st.AtNode[slot] = _e._spawnNodes[side];

            // ---- chon quan (che do D = quota; che do S = Bernoulli CounterRng) ----
            Span<int> enter = stackalloc int[_e._storeCount + 1];
            Span<ReasonCode> why = stackalloc ReasonCode[_e._storeCount];
            int hour = State.Clock.MinuteOfDay / 60;
            int sum = 0;
            for (int s = 0; s < _e._storeCount; s++)
            {
                if (!Accepting(s, now.Tick)) { why[s] = ReasonCode.StoreClosed; enter[s] = 0; }
                else if (_st.ListedPriceMinor[s] > _st.BudgetMinor[slot]) { why[s] = ReasonCode.PriceTooHigh; enter[s] = 0; }   // [VS1.6] gia HIEN HANH cua quan
                else { why[s] = ReasonCode.None; enter[s] = _e._choice.EnterBps(s, hour); sum += enter[s]; }
            }
            enter[_e._storeCount] = 10_000 - sum;
            int pick;
            if (_e._p.DemandMode == DemandMode.S)
            {
                uint u = CounterRng.NextUInt(seed, StreetRngKind.Choice, id, 2, 10_000);
                pick = _e._storeCount;
                int cum = 0;
                for (int s = 0; s < _e._storeCount; s++) { cum += enter[s]; if (u < (uint)cum) { pick = s; break; } }
            }
            else pick = QuotaAllocator.Pick(_st.Quota(QuotaKind.Choice), enter);

            if (pick < _e._storeCount)
            {
                // Enter
                NavRoute route = _e._spawnToDoor[side][pick];
                _st.StoreIdx[slot] = pick;
                SetWalk(slot, _e._spawnNodes[side], route.Nodes[^1], now);
                Emit(StreetEventCodes.Spawned, now, id, [appearance, persona, _st.SpeedCmPerSec[slot]], route.Nodes);
                Emit(StreetEventCodes.StoreDecision, now, id, _e._layout.Storefronts[pick].Id, 1, (long)ReasonCode.None);
                int travel = NavGraph.TravelSeconds(route.LengthCm, _st.SpeedCmPerSec[slot]);
                _st.Scheduler.Schedule(now.AddSeconds(travel), SchedulePhase.Arrive, K.ArriveDoor, id, slot);
            }
            else
            {
                // PassBy: ly do chi phoi cho reasonCode (US-099 AC2)
                ReasonCode reason = ReasonCode.NotInterested;
                bool allIneligible = true;
                for (int s = 0; s < _e._storeCount; s++) if (why[s] == ReasonCode.None) allIneligible = false;
                if (allIneligible)
                {
                    reason = ReasonCode.PriceTooHigh;
                    for (int s = 0; s < _e._storeCount; s++) if (why[s] == ReasonCode.StoreClosed) { reason = ReasonCode.StoreClosed; break; }
                }
                NavRoute route = _e._spawnToExit[side][_e._exitOfSpawn[side]];
                SetWalk(slot, _e._spawnNodes[side], route.Nodes[^1], now);
                Emit(StreetEventCodes.Spawned, now, id, [appearance, persona, _st.SpeedCmPerSec[slot]], route.Nodes);
                Emit(StreetEventCodes.StoreDecision, now, id, 0, 0, (long)reason);
                Transition(slot, AgentTrigger.PassByDecided);
                BeginLeaving(slot, now, emitWalk: false);
            }
        }

        private static int[] HalfWeights(int n)
        {
            var w = new int[n];
            int each = 10_000 / n;
            for (int i = 0; i < n; i++) w[i] = each;
            w[0] += 10_000 - each * n;
            return w;
        }

        // ------------------------------------------------------------------ toi cua, balk, vao hang
        private void ArriveDoor(int slot, SimSecond now)
        {
            int store = _st.StoreIdx[slot];
            ushort sf = _e._layout.Storefronts[store].Id;
            uint id = _st.AgentId[slot];
            Transition(slot, AgentTrigger.ReachDoor);
            _st.AtNode[slot] = _e._doorNodes[store];

            if (!Accepting(store, now.Tick))
            {
                Emit(StreetEventCodes.BalkedAtDoor, now, id, sf, _st.Order[store].QueueCount, (long)ReasonCode.StoreClosed);
                Transition(slot, AgentTrigger.BalkedAtDoorGiveUp);
                BeginLeaving(slot, now, emitWalk: true);
                return;
            }

            int lq = _st.Order[store].QueueCount;
            int balkBps = BalkPolicy.BalkBps(_e._p.ThetaBalkBps, lq, _e._p.QueueTolerance);
            uint attempt = _st.HasFlag(slot, AgentFlags.ReSearched) ? 1u : 0u;
            bool balk = balkBps > 0 && CounterRng.NextUInt(State.WorldSeed, StreetRngKind.Balk, id, attempt, 10_000) < (uint)balkBps;
            if (balk)
            {
                Emit(StreetEventCodes.BalkedAtDoor, now, id, sf, lq, (long)ReasonCode.QueueTooLong);
                if (_e._p.Inc01CountDoorBalks) NoteWalkout(store, now);
                if (!_st.HasFlag(slot, AgentFlags.ReSearched) && TryReSearch(slot, store, now)) return;
                Transition(slot, AgentTrigger.BalkedAtDoorGiveUp);
                BeginLeaving(slot, now, emitWalk: true);
                return;
            }

            // ---- EnterConfirmed (Eco 18.9.1): dong ho kien nhan BAT DAU tai day, chay xuyen suot cho ghe -> hang -> quay -> cho den PrepStarted ----
            _st.JoinSec[slot] = now.Value;
            _st.Scheduler.Schedule(now.AddSeconds(_st.PatienceSec[slot]), SchedulePhase.Decide, K.Patience, id, slot);

            int takeaway = _e._p.TakeawayBps;
            int channel = QuotaAllocator.Pick(_st.Quota(QuotaKind.Channel), [10_000 - takeaway, takeaway]);
            _st.Channel[slot] = (byte)(channel == 0 ? OrderChannel.DineIn : OrderChannel.Takeaway);

            if (channel == 0)
            {
                // Eco 18.9.2: giu CHO NGOI truoc khi vao hang goi mon (khong con "da goi ma chua co ghe")
                int seat = _st.FirstFreeSeat(store, _e._seats[store]);
                if (seat > 0)
                {
                    ReserveSeat(slot, store, seat);
                    JoinOrderQueue(slot, now, AgentTrigger.JoinedQueue);
                }
                else if (CounterRng.NextUInt(State.WorldSeed, StreetRngKind.Choice, id, 1, 10_000) < (uint)_e._p.ConvertTakeawayBps)
                {
                    _st.Channel[slot] = (byte)OrderChannel.Takeaway;      // het ghe: kappa_conv = 0,4 doi sang mang di
                    JoinOrderQueue(slot, now, AgentTrigger.ConvertTakeaway);
                }
                else
                {
                    Transition(slot, AgentTrigger.NoSeat);                  // con lai: cho ghe, NAM TRONG dong ho kien nhan chung
                    _st.SeatWaitAdd(store, slot);
                    Emit(StreetEventCodes.WaitingSeat, now, id, sf);
                }
            }
            else JoinOrderQueue(slot, now, AgentTrigger.JoinedQueue);
        }

        /// <summary>Vao hang goi mon (sau khi co ghe hoac la khach mang di): <c>JoinedQueue</c> (stationId = 0 = chua gan quay, BUG-014; quay gan luc CashierFree, bao o OrderPlaced).</summary>
        private void JoinOrderQueue(int slot, SimSecond now, AgentTrigger trigger)
        {
            int store = _st.StoreIdx[slot];
            Transition(slot, trigger);
            _st.JoinSeq[slot] = _st.NextJoinSeq++;
            _st.QueueAdd(store, slot);
            Emit(StreetEventCodes.JoinedQueue, now, _st.AgentId[slot], _e._layout.Storefronts[store].Id, 0, _st.Order[store].QueueCount);
            TryStartStation(store, now);
        }

        /// <summary>Tim lai toi da 1 lan (Eco 18.2 "Kiem tra tai cua"): 0,5 di tiep / 0,5 bo; di tiep chon trong cac quan KHAC dang hop le.</summary>
        private bool TryReSearch(int slot, int excludedStore, SimSecond now)
        {
            if (_e._storeCount < 2) return false;
            int hour = State.Clock.MinuteOfDay / 60;
            var weights = new long[_e._storeCount];
            long sum = 0;
            for (int s = 0; s < _e._storeCount; s++)
            {
                if (s == excludedStore || !Accepting(s, now.Tick) || _st.ListedPriceMinor[s] > _st.BudgetMinor[slot]) continue;
                weights[s] = _e._choice.EnterBps(s, hour);
                sum += weights[s];
            }
            if (sum == 0) return false;
            int cont = QuotaAllocator.Pick(_st.Quota(QuotaKind.ReSearch), [_e._p.ReSearchContinueBps, 10_000 - _e._p.ReSearchContinueBps]);
            if (cont != 0) return false;
            int[] norm = QuotaAllocator.Allocate(weights, 10_000);
            Span<int> w = stackalloc int[_e._storeCount + 1];
            for (int s = 0; s < _e._storeCount; s++) w[s] = norm[s];
            int pick = QuotaAllocator.Pick(_st.Quota(QuotaKind.ReSearchPick), w);
            if (pick >= _e._storeCount) return false;

            Transition(slot, AgentTrigger.BalkedAtDoorReSearch);
            _st.SetFlag(slot, AgentFlags.ReSearched);
            _st.StoreIdx[slot] = pick;
            uint id = _st.AgentId[slot];
            NavRoute route = _e._layout.Navigation.Route((ushort)_st.AtNode[slot], _e._doorNodes[pick])!;
            SetWalk(slot, _st.AtNode[slot], _e._doorNodes[pick], now);
            Emit(StreetEventCodes.StoreDecision, now, id, _e._layout.Storefronts[pick].Id, 1, (long)ReasonCode.None);
            Emit(StreetEventCodes.Walk, now, id, [_st.SpeedCmPerSec[slot]], route.Nodes);
            _st.Scheduler.Schedule(now.AddSeconds(NavGraph.TravelSeconds(route.LengthCm, _st.SpeedCmPerSec[slot])), SchedulePhase.Arrive, K.ArriveDoor, id, slot);
            return true;
        }

        // ------------------------------------------------------------------ quay goi mon (OrderStation) -- Combined: 1 server giu khach end-to-end (Eco 18.9.3); Split: chi giu t_ord
        private void TryStartStation(int store, SimSecond now)
        {
            var os = _st.Order[store];
            while (os.TryBeginService(out int head, out int k))
            {
                Transition(head, AgentTrigger.CashierFree);
                _st.StationIdx[head] = k;
                int tOrd = Scaled(_e._p.OrderServiceSec, _st.SvcMultQ16[head]);
                _st.Scheduler.Schedule(now.AddSeconds(tOrd), SchedulePhase.Release, K.OrderDone, _st.AgentId[head], head);
            }
        }

        /// <summary>Nha server (neu agent dang giu) roi cho khach ke tiep trong hang vao.</summary>
        private void ReleaseStation(int slot, SimSecond now)
        {
            int store = _st.StoreIdx[slot];
            if (store < 0) return;
            if (_st.Order[store].Release(slot)) TryStartStation(store, now);
        }

        private void OrderDone(int slot, SimSecond now)
        {
            if (_st.State[slot] != (byte)AgentState.Ordering) return;   // da bo ve tai quay
            int store = _st.StoreIdx[slot];
            // [VS1.6B, PRC-1, Eco 18.12.1, BUG-025] KIEM GIA TAI QUAY: doc gia hien hanh MOT lan, cung bien BudgetMinor + cung phep so '>' nhu loc luc sinh/tim lai.
            // Gia > ngan sach => khach roi quay BalkedInQueue{PriceTooHigh} TRUOC khi cap TicketId: khong ve, khong PrepStarted, khong but toan; t_ord da tieu khong hoan.
            // KHONG goi NoteWalkout (Eco 18.12.4: luot roi vi gia khong vao W_10). Khong rut RNG, khong tieu quota (Eco 18.12.5).
            if (_st.ListedPriceMinor[store] > _st.BudgetMinor[slot])
            {
                Emit(StreetEventCodes.BalkedInQueue, now, _st.AgentId[slot], _e._layout.Storefronts[store].Id, (long)ReasonCode.PriceTooHigh, now.Value - _st.JoinSec[slot]);
                Transition(slot, AgentTrigger.BalkedInQueue);
                BeginLeaving(slot, now, emitWalk: true);   // nha quay (+ ghe da giu o Combined)
                return;
            }
            PlaceOrder(slot, now);
            if (_e._p.StationLayout == StationLayout.Split) ReleaseStation(slot, now);   // Split: quay chi giu t_ord; Combined giu toi khi giao/thu tien
        }

        private void ReserveSeat(int slot, int store, int seat)
        {
            _st.SeatOwner[store * _st.MaxSeats + seat - 1] = slot;
            _st.SeatId[slot] = seat;
            _st.SetFlag(slot, AgentFlags.SeatReserved);
        }

        /// <summary>
        /// <c>OrderPlaced</c> (het <c>t_ord</c>): sinh ve va dua vao <see cref="KitchenQueue"/>; <c>PrepStarted</c> = <c>DequeueNext</c> -- Combined: cung giay (slot bep = server dang giu khach); Split: khi co slot bep ranh
        /// (co the sau). Dong ho kien nhan CHI dung o <c>PrepStarted</c> (Eco 18.9.1).
        /// </summary>
        private void PlaceOrder(int slot, SimSecond now)
        {
            int store = _st.StoreIdx[slot];
            ushort sf = _e._layout.Storefronts[store].Id;
            uint id = _st.AgentId[slot];
            Transition(slot, AgentTrigger.OrderPlaced);
            uint ticket = State.NextTicketId++;
            _st.TicketId[slot] = ticket;
            _st.OrderedSec[slot] = now.Value;
            // [VS1.6, BR-055] KHOA GIA tai OrderPlaced: gia niem yet hien hanh + phien ban menu; doi gia sau do khong doi don nay
            _st.PriceMinor[slot] = _st.ListedPriceMinor[store];
            _st.MenuVersion[slot] = _st.StoreMenuVersion[store];
            _st.SetFlag(slot, AgentFlags.PriceLocked);
            var channel = (OrderChannel)_st.Channel[slot];
            Emit(StreetEventCodes.OrderPlaced, now, id, sf, ticket, _st.Channel[slot], _e._p.FixtureItemCode, _st.StationIdx[slot] + 1);

            int thetaBps = channel == OrderChannel.DineIn ? 10_000 : _e._p.KitchenThetaTakeawayBps;
            int make = Scaled((int)IntMath.MulDiv(_e._p.MakeTimeSec, thetaBps, 10_000, Rounding.HalfAwayFromZero), _st.SvcMultQ16[slot]);
            _st.PlannedMakeSec[slot] = make;
            _st.Kitchen[store].Enqueue(new PrepTicket(ticket, id, sf, channel, now.Value, make, thetaBps, null));
            TryStartKitchen(store, now);
        }

        /// <summary><c>DequeueNext</c> lap: moi ve duoc bat dau phat <c>PrepStarted</c> va hen gio <c>KitchenDone</c> (pha Release).</summary>
        private void TryStartKitchen(int store, SimSecond now)
        {
            var kq = _st.Kitchen[store];
            while (kq.TryStartNext(now.Value, out PrepStart ps))
            {
                int slot = SlotOfAgent((uint)ps.Ticket.CustomerSeq);
                ushort sf = _e._layout.Storefronts[store].Id;
                if (slot >= 0)
                {
                    _st.SetFlag(slot, AgentFlags.PrepStarted);
                    Emit(StreetEventCodes.PrepStarted, now, ps.Ticket.CustomerSeq, sf, ps.Ticket.TicketId);
                    if (_e._p.EnableAbandonAfterPrep)
                    {
                        // Eco 18.9.1: sau PrepStarted dong ho DA DUNG; chi bo ve khi mon xong muon hon t_enter + T_i + t_make (L1: Ledger la VS1.7 nen tat mac dinh)
                        SimSecond deadline = SimSecond.FromValue(_st.JoinSec[slot]).AddSeconds(_st.PatienceSec[slot] + _st.PlannedMakeSec[slot]);
                        if (deadline.Value < ps.EndSec) _st.Scheduler.Schedule(deadline > now ? deadline : now, SchedulePhase.Decide, K.PatienceAfterPrep, ps.Ticket.CustomerSeq, slot);
                    }
                }
                _st.Scheduler.Schedule(SimSecond.FromValue(ps.EndSec), SchedulePhase.Release, K.PrepDone, ps.Ticket.TicketId, store);
            }
        }

        private int SlotOfAgent(uint agentId)
        {
            for (int i = 0; i < _st.Capacity; i++) if (_st.AgentId[i] == agentId && _st.State[i] != 0) return i;
            return -1;
        }

        // ------------------------------------------------------------------ bep xong, phuc vu, thanh toan, ngoi
        private void KitchenDone(uint ticketId, int store, SimSecond now)
        {
            var kq = _st.Kitchen[store];
            int ks = kq.SlotOf(ticketId);
            if (ks >= 0) kq.Complete(ks);   // bep giai phong du khach da bo (L1 tat/bat): slot chay het phieu da bat dau

            int slot = -1;
            for (int i = 0; i < _st.Capacity; i++)
                if (_st.TicketId[i] == ticketId && _st.State[i] == (byte)AgentState.WaitingPrep && _st.StoreIdx[i] == store) { slot = i; break; }
            if (slot >= 0) PrepDone(slot, store, now);
            TryStartKitchen(store, now);    // slot vua ranh: DequeueNext ve ke tiep (Split; Combined khong co ve cho)
        }

        private void PrepDone(int slot, int store, SimSecond now)
        {
            ushort sf = _e._layout.Storefronts[store].Id;
            uint id = _st.AgentId[slot];
            uint ticket = _st.TicketId[slot];
            Emit(StreetEventCodes.PrepCompleted, now, id, sf, ticket);
            Emit(StreetEventCodes.Served, now, id, sf, ticket);

            bool dineIn = _st.Channel[slot] == (byte)OrderChannel.DineIn;
            if (dineIn && _e._p.PaymentTiming == PaymentTiming.AfterDwell)
            {
                Transition(slot, AgentTrigger.ServedAfterDwell);
                ReleaseStation(slot, now);   // Combined AfterDwell: khach roi server khi nhan mon, ngoi an roi tra sau
                SitDown(slot, store, now);
            }
            else
            {
                Transition(slot, AgentTrigger.ServedAtPickup);
                StartPayment(slot, store, now);
            }
        }

        private void StartPayment(int slot, int store, SimSecond now)
        {
            ushort sf = _e._layout.Storefronts[store].Id;
            uint id = _st.AgentId[slot];
            int method = QuotaAllocator.Pick(_st.Quota(QuotaKind.Payment), _e._p.PaymentShareBps);
            _st.Method[slot] = (byte)method;
            Emit(StreetEventCodes.PaymentStarted, now, id, sf, method);
            // t_pay = 0,275 phut x m_m / 1,002 (Eco 18.3.3), tinh bang so nguyen: deciSec * mMilli / (10 * 1002), lam tron gan nhat; nhan he so dich vu X (VS1.5)
            long tPay = IntMath.MulDiv((long)_e._p.PaymentBaseDeciSec * _e._p.PaymentTimeMilli[method], 1, 10L * _e._p.PaymentNormalizationMilli, Rounding.HalfAwayFromZero);
            _st.Scheduler.Schedule(now.AddSeconds(Scaled((int)Math.Max(1, tPay), _st.SvcMultQ16[slot])), SchedulePhase.Release, K.PayDone, id, slot);
        }

        private void PayDone(int slot, SimSecond now)
        {
            if (_st.State[slot] != (byte)AgentState.Paying) return;
            int store = _st.StoreIdx[slot];
            ushort sf = _e._layout.Storefronts[store].Id;
            uint id = _st.AgentId[slot];
            Emit(StreetEventCodes.PaymentCompleted, now, id, sf, _st.Method[slot]); // khong co so tien o kenh public (BR-050)
            // [VS1.6] StreetPosAdapter: 1 PendingFnbSale/don vao LedgerOutbox voi gia KHOA luc OrderPlaced; chi GHI ra ngoai (khong doc/sua state, khong doi hash)
            _e._pos?.OnPaymentCompleted(now.Tick, sf, id, (OrderChannel)_st.Channel[slot], (PaymentMethod)_st.Method[slot], _e._p.FixtureItemCode, _st.PriceMinor[slot], _st.MenuVersion[slot]);
            _st.SetFlag(slot, AgentFlags.PaymentDone);
            ReleaseStation(slot, now);   // Combined: server giu khach toi luc thu tien xong (Eco 18.9.3)

            bool dineIn = _st.Channel[slot] == (byte)OrderChannel.DineIn;
            if (dineIn && _e._p.PaymentTiming == PaymentTiming.AtPickup)
            {
                Transition(slot, AgentTrigger.PaymentCompletedSit); // [SPEC GAP] tra tai quay roi ngoi
                SitDown(slot, store, now);
            }
            else
            {
                Transition(slot, AgentTrigger.PaymentCompleted);
                BeginLeaving(slot, now, emitWalk: true);
            }
        }

        private void SitDown(int slot, int store, SimSecond now)
        {
            ushort sf = _e._layout.Storefronts[store].Id;
            uint id = _st.AgentId[slot];
            Emit(StreetEventCodes.Seated, now, id, sf, _st.SeatId[slot]);

            long jitterSpan = 2L * _e._p.DwellJitterBps + 1;
            long jitter = (long)CounterRng.NextUInt(State.WorldSeed, StreetRngKind.Jitter, id, 1, (uint)jitterSpan) - _e._p.DwellJitterBps;
            long dwell = Math.Min(IntMath.MulDiv(_e._p.DwellSec, 10_000 + jitter, 10_000, Rounding.HalfAwayFromZero), _e._p.MaxDwellSec); // kep 150 phut (Eco 18.9.2-4)
            _st.DwellSec[slot] = (int)dwell;
            long end = now.Value + dwell;

            // Dong cua: AtPickup ngoi tiep toi T_close + T_grace (25'); AfterDwell toi T_close + 45' (Eco 18.8.5). Quan dang dong luc ngoi: cap = now + grace.
            int graceMin = _e._p.PaymentTiming == PaymentTiming.AfterDwell ? _e._p.CloseGraceAfterDwellMinutes : _e._p.CloseGraceMinutes;
            var sch = _e._layout.Storefronts[store].Schedule;
            long cap;
            if (sch.IsOpenAtTick(now.Tick))
            {
                long closeTick = sch.NextToggleTick(now.Tick);
                cap = closeTick < 0 ? long.MaxValue : closeTick * SimSecond.SecondsPerTick + graceMin * 60L;
            }
            else cap = now.Value + graceMin * 60L;
            end = Math.Min(end, cap);
            end = Math.Max(end, now.Value + 1);
            _st.Scheduler.Schedule(SimSecond.FromValue(checked((int)end)), SchedulePhase.Release, K.DwellDone, id, slot);
        }

        private void DwellDone(int slot, SimSecond now)
        {
            if (_st.State[slot] != (byte)AgentState.Seated) return;
            int store = _st.StoreIdx[slot];
            if (_e._p.PaymentTiming == PaymentTiming.AfterDwell)
            {
                Transition(slot, AgentTrigger.DwellDoneAfterDwell);
                StartPayment(slot, store, now);
            }
            else
            {
                Transition(slot, AgentTrigger.DwellDoneAtPickup);
                BeginLeaving(slot, now, emitWalk: true);
            }
        }

        // ------------------------------------------------------------------ kien nhan
        private void Patience(int slot, SimSecond now)
        {
            int store = _st.StoreIdx[slot];
            ushort sf = _e._layout.Storefronts[store].Id;
            uint id = _st.AgentId[slot];
            int waited = now.Value - _st.JoinSec[slot];
            switch ((AgentState)_st.State[slot])
            {
                case AgentState.QueuedOrder:
                    _st.QueueRemove(store, slot);
                    Emit(StreetEventCodes.BalkedInQueue, now, id, sf, (long)ReasonCode.WaitedTooLong, waited);
                    Transition(slot, AgentTrigger.BalkedInQueue);
                    NoteWalkout(store, now);
                    BeginLeaving(slot, now, emitWalk: true);
                    break;
                case AgentState.Ordering:   // dang o quay: dong ho van chay (Eco 18.9.1), don goi do bi huy, khong tien/khong but toan
                    Emit(StreetEventCodes.BalkedInQueue, now, id, sf, (long)ReasonCode.WaitedTooLong, waited);
                    Transition(slot, AgentTrigger.BalkedInQueue);
                    NoteWalkout(store, now);
                    BeginLeaving(slot, now, emitWalk: true);   // nha quay + ghe
                    break;
                case AgentState.WaitingSeat:
                    _st.SeatWaitRemove(store, slot);
                    Emit(StreetEventCodes.BalkedInQueue, now, id, sf, (long)ReasonCode.NoSeat, waited);
                    Transition(slot, AgentTrigger.SeatPatienceExpired);
                    NoteWalkout(store, now);
                    BeginLeaving(slot, now, emitWalk: true);
                    break;
                case AgentState.WaitingPrep when !_st.HasFlag(slot, AgentFlags.PrepStarted):
                    // [VS1.5 Split] ve van cho bep (chua DequeueNext): dong ho van chay (Eco 18.9.1), rut ve khoi KitchenQueue, khong but toan
                    _st.Kitchen[store].TryCancelPending(_st.TicketId[slot]);
                    Emit(StreetEventCodes.BalkedInQueue, now, id, sf, (long)ReasonCode.WaitedTooLong, waited);
                    Transition(slot, AgentTrigger.BalkedInQueue);
                    NoteWalkout(store, now);
                    BeginLeaving(slot, now, emitWalk: true);
                    break;
                default:
                    break; // dang duoc phuc vu / da PrepStarted: Eco 18.8.6(6) do cho TRUOC PrepStarted; sau do chi theo T_i + t_make
            }
        }

        private void PatienceAfterPrep(int slot, SimSecond now)
        {
            if (_st.State[slot] != (byte)AgentState.WaitingPrep) return;
            int store = _st.StoreIdx[slot];
            ushort sf = _e._layout.Storefronts[store].Id;
            Emit(StreetEventCodes.AbandonedWaiting, now, _st.AgentId[slot], sf, _st.TicketId[slot], (long)ReasonCode.WaitedTooLong, now.Value - _st.JoinSec[slot]);
            Transition(slot, AgentTrigger.AbandonedWaiting);
            NoteWalkout(store, now);
            BeginLeaving(slot, now, emitWalk: true);
        }

        // ------------------------------------------------------------------ roi di
        private void BeginLeaving(int slot, SimSecond now, bool emitWalk)
        {
            uint id = _st.AgentId[slot];
            int store = _st.StoreIdx[slot];

            if (_st.HasFlag(slot, AgentFlags.SeatReserved))
            {
                _st.SeatOwner[store * _st.MaxSeats + _st.SeatId[slot] - 1] = -1;
                _st.ClearFlag(slot, AgentFlags.SeatReserved);
                ServeSeatWaiters(store, now);
            }

            ReleaseStation(slot, now);   // neu dang giu server (huy giua chung, Eco 18.9.1)

            int exitIdx = _e._spawnIdxOfNode[_st.ExitNode[slot]];
            NavRoute route;
            if (store >= 0 && _st.AtNode[slot] == _e._doorNodes[store]) route = _e._doorToExit[store][exitIdx];
            else route = _e._spawnToExit[_e._spawnIdxOfNode[_st.OriginNode[slot]]][exitIdx]; // khach di ngang: Spawned da mang tuyen day du

            if ((AgentOutcome)_st.Outcome[slot] == AgentOutcome.Completed)
            {
                ushort sf = _e._layout.Storefronts[store].Id;
                Emit(StreetEventCodes.LeftStore, now, id, sf, Satisfaction(slot));
            }
            if (emitWalk)
            {
                SetWalk(slot, _st.AtNode[slot], _st.ExitNode[slot], now);
                Emit(StreetEventCodes.Walk, now, id, [_st.SpeedCmPerSec[slot]], route.Nodes);
            }
            int travel = NavGraph.TravelSeconds(route.LengthCm, _st.SpeedCmPerSec[slot]);
            _st.Scheduler.Schedule(now.AddSeconds(travel), SchedulePhase.Arrive, K.Despawn, id, slot);
        }

        /// <summary>Diem hai long r_i (bps) theo Eco 18.2(d): nen 0,80 tru 0,5 x max(0, w - 0,5), w = cho/T_i (cho truoc phuc vu).</summary>
        private long Satisfaction(int slot)
        {
            long waited = Math.Max(0, _st.OrderedSec[slot] - _st.JoinSec[slot]);
            long wBps = IntMath.MulDiv(waited, 10_000, _st.PatienceSec[slot], Rounding.HalfAwayFromZero);
            long penalty = IntMath.MulDiv(5_000, Math.Max(0, wBps - 5_000), 10_000, Rounding.HalfAwayFromZero);
            return Math.Clamp(8_000 - penalty, 0, 10_000);
        }

        private void ServeSeatWaiters(int store, SimSecond now)
        {
            while (_st.SeatWaitCount[store] > 0)
            {
                int seat = _st.FirstFreeSeat(store, _e._seats[store]);
                if (seat == 0) return;
                int w = _st.SeatWaitHead(store);
                _st.SeatWaitRemove(store, w);
                ReserveSeat(w, store, seat);
                JoinOrderQueue(w, now, AgentTrigger.SeatFree);   // co ghe -> vao hang goi mon (dong ho kien nhan van chay)
            }
        }

        private void Despawn(int slot, SimSecond now)
        {
            uint id = _st.AgentId[slot];
            AgentOutcome outcome = (AgentOutcome)_st.Outcome[slot];
            Transition(slot, AgentTrigger.Despawn);
            Emit(StreetEventCodes.Despawned, now, id, (long)outcome);
            _st.DespawnedCount++;
            _st.OutcomeCounts[(int)outcome]++;
            _st.FreeSlot(slot);
        }


        /// <summary>Ghi doan di HIEN TAI (Spawned/Walk) de dung Snapshot: nodePath = Route(from, to), t0 = giay bat dau.</summary>
        private void SetWalk(int slot, int from, int to, SimSecond now)
        {
            _st.WalkFrom[slot] = from;
            _st.WalkTo[slot] = to;
            _st.WalkT0Sec[slot] = now.Value;
        }
        // ------------------------------------------------------------------ tien ich
        private void Transition(int slot, AgentTrigger trigger)
        {
            AgentState next = AgentTransitions.Apply((AgentState)_st.State[slot], trigger, out AgentOutcome outcome);
            _st.State[slot] = (byte)next;
            if (outcome != AgentOutcome.None) _st.Outcome[slot] = (byte)outcome;
        }

        private void Emit(ushort code, SimSecond at, uint agentId, params long[] args)
            => Append(code, at, agentId, args, null);

        private void Emit(ushort code, SimSecond at, uint agentId, long[] args, ushort[] path)
            => Append(code, at, agentId, args, path);

        private void Append(ushort code, SimSecond at, uint agentId, long[] args, ushort[]? path)
        {
            ulong seq = State.NextEventSeq++;
            State.Events?.Append(SimEvent.Create(seq, code, (byte)at.SecondInTick, agentId, args, path));
        }
    }
}
