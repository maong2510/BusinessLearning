using CapitalPulse.Sim.Domain.Kitchen;
using CapitalPulse.Sim.Domain.Primitives;

namespace CapitalPulse.Sim.Domain.Street;

/// <summary>Bit co cua <see cref="StreetState.Flags"/> (Sec 20.2: bit0..2 do spec; bit3..5 do VS1.3 them). KHONG co co "dang duoc theo doi" (DEC-104).</summary>
[Flags]
public enum AgentFlags : ushort
{
    None = 0,
    SeatReserved = 1 << 0,
    PriceLocked = 1 << 1,
    FromBatchEnter = 1 << 2,
    ReSearched = 1 << 3,
    PrepStarted = 1 << 4,
    PaymentDone = 1 << 5,
}

/// <summary>[VS1.6] Ket qua gui lenh doi gia (BR-055/BR-008): chi <see cref="Accepted"/> vao hang cho; con lai TU CHOI co ly do, giu gia cu.</summary>
public enum PriceChangeResult : byte
{
    Accepted = 0,
    QueueFull = 1,
    UnknownStore = 2,
    /// <summary>Vi pham V-01: ngoai [1.000; 10.000.000] VND hoac khong la boi so 500.</summary>
    InvalidPrice = 3,
}

/// <summary>Cac khoi quota (QuotaAllocator.Pick) trong <see cref="StreetState.QuotaAcc"/>.</summary>
public enum QuotaKind
{
    Choice,       // StoreCount + 1 (quan..., "khong vao quan nao")
    ReSearch,     // 2 (di tiep / bo)
    ReSearchPick, // StoreCount + 1
    Channel,      // 2 (DineIn, Takeaway)
    Payment,      // 3
    Persona,      // 5
    SpawnSide,    // so nut Spawn
}

/// <summary>View chi doc tren do dai hang cho cua tung quan, giu cu phap <c>st.QueueCount[store]</c> cua VS1.3/1.4 (du lieu nam trong <see cref="OrderStation"/>).</summary>
public readonly struct StoreCountView(Func<int, int> get)
{
    public int this[int store] => get(store);
}

/// <summary>
/// <b>Trang thai canh</b> cua 1 pho (04_technical_architecture_spec.md Sec 20.2/20.3: "struct-of-arrays trong StreetState, khong object graph"), Bounded Context
/// "Street &amp; Pedestrians" (DEC-130). Chua: cot agent (SoA, <c>Capacity</c> = tran Sim cung), <see cref="OrderStation"/> + <see cref="KitchenQueue"/> theo quan (VS1.5), ghe, bo tich quota (D-mode),
/// bo tich nhu cau, bo dem thong ke bao toan (#Spawned = #Despawned + #active), su co dang hoat dong + bo dem walkout (INC-01) va <see cref="StreetEventScheduler"/>.
///
/// <para><b>Vao <c>StateHash</c></b> (quy tac Sec 20.3 v0.11.2: moi su that Sim khong suy lai duoc): TAT CA cot agent (slot trong chi 1 byte), hang doi/quay/bep, ghe, quota,
/// bo tich nhu cau, thong ke, su co, heap scheduler (theo thu tu khoa). KHONG vao hash: buffer su kien cua tick.</para>
/// <para><b>Khong chia se khi fork</b>: <see cref="Clone"/> la ban sao sau (SimulationKernel nhan ban sao khi khoi tao).</para>
/// Mutable co chu dich: CHI <c>StreetEngine</c> (qua <c>SimulationKernel.AdvanceTick</c>) duoc sua; dau vao phan hoi su co di qua <see cref="EnqueueResponse"/> (xem remarks cua phuong thuc).
/// </summary>
public sealed class StreetState : CapitalPulse.Sim.Domain.Simulation.IWorldStateExtension
{
    public const int StateSchemaTag = 0x35535453; // "STS5" (VS1.6: gia khoa luc OrderPlaced PriceMinor/MenuVersion + gia niem yet theo quan + hang cho doi gia; VS1.5B = "STS4": IncDecisionTick; VS1.5 = "STS3"; VS1.4 = "STS2")
    public const int MaxIncidents = 4;
    public const int WalkoutRing = 8;
    public const int MaxPendingResponses = 8;
    public const int MaxPendingPriceChanges = 8;
    /// <summary>V-01 (01 Sec 1.6): gia hop le trong [1.000; 10.000.000] VND, boi so cua 500 (BR-008).</summary>
    public const long MinPriceMinor = 1_000, MaxPriceMinor = 10_000_000, PriceStepMinor = 500;

    public int Capacity { get; }
    public int StoreCount { get; }
    public int MaxStations { get; }
    public int MaxSeats { get; }
    public int SpawnNodeCount { get; }

    // ---- cot agent ----
    public readonly uint[] AgentId;
    public readonly byte[] State;
    public readonly byte[] Outcome;
    public readonly byte[] Persona;
    public readonly byte[] Method;
    public readonly byte[] Channel;
    public readonly long[] BudgetMinor;
    public readonly int[] PatienceSec;
    public readonly int[] SpeedCmPerSec;
    public readonly int[] StoreIdx;      // chi so quan trong layout (thu tu storefront id tang dan); -1 = chua co
    public readonly int[] AtNode;        // nut dang dung / vua roi
    public readonly int[] OriginNode;
    public readonly int[] ExitNode;
    public readonly int[] SpawnSec;
    public readonly int[] JoinSec;       // giay vao hang (do cho truoc PrepStarted, Eco 18.8.6(6))
    public readonly int[] OrderedSec;    // giay dat don (OrderPlaced)
    public readonly int[] WalkT0Sec;     // [VS1.4] giay bat dau doan di HIEN TAI (Spawned/Walk) -- chi de dung Snapshot (nodePath = Route(WalkFrom, WalkTo))
    public readonly int[] WalkFrom;
    public readonly int[] WalkTo;
    public readonly long[] JoinSeq;      // [VS1.4] thu tu vao hang (don dieu, theo street) -- sap xep hang doi trong Snapshot
    public readonly int[] StationIdx;    // [VS1.4] chi so quay phuc vu (0-based), -1 = chua gan
    public readonly int[] SeatId;        // 0 = khong ghe; 1..MaxSeats
    public readonly int[] DwellSec;
    public readonly uint[] TicketId;
    public readonly uint[] AppearanceSeed;
    public readonly ushort[] Flags;
    public readonly int[] SvcMultQ16;    // [VS1.5] he so dich vu X cua khach (Q16, 65.536 = 1,0): nhan voi t_ord, t_make, t_pay (ServiceTimeModel)
    public readonly int[] PlannedMakeSec;// [VS1.5] t_make ke hoach cua phieu (de tinh han "sau PrepStarted": t_enter + T_i + t_make, Eco 18.9.1)
    /// <summary>[VS1.6, BR-055] Gia (minor unit) KHOA tai tick <c>OrderPlaced</c> = gia niem yet cua quan luc do; 0 = chua dat. Doi gia sau do KHONG doi don da dat.</summary>
    public readonly long[] PriceMinor;
    /// <summary>[VS1.6] Id bo dau vao menu (phien ban menu cua quan) luc <c>OrderPlaced</c> -- "ghi priceMinor + id bo input vao ban ghi don" (04 Sec 20.6).</summary>
    public readonly uint[] MenuVersion;

    // ---- theo quan (VS1.5) ----
    /// <summary>OrderStation cua tung quan: hang cho goi mon FIFO + c_order server.</summary>
    public readonly OrderStation[] Order;
    /// <summary>KitchenQueue THAT cua tung quan (Combined: slot = server; Split: c_kitchen rieng).</summary>
    public readonly KitchenQueue[] Kitchen;
    /// <summary>So nhan vien thoi vu dang lam (goi tu <c>RespondIncident</c>) -- da cong vao <c>KitchenQueue.ActiveSlots</c> (Combined: ca <c>OrderStation.ActiveServers</c>).</summary>
    public readonly int[] TempStaff;
    public readonly int[] SeatWaitSlots;   // [store * Capacity + i] FIFO cho ghe (WaitingSeat)
    public readonly int[] SeatWaitCount;
    public readonly int[] SeatOwner;       // [store * MaxSeats + (seatId-1)] = slot, -1 = trong
    public readonly bool[] StoreAnnouncedOpen; // trang thai mo/dong da phat o StorefrontState
    public readonly long[] StoreNextToggleTick; // [VS1.4] nextToggleTick da phat (-1 = khong doi)
    public long NextJoinSeq;
    /// <summary>[VS1.6] Gia niem yet HIEN HANH cua tung quan (minor unit). Engine dat tu <c>StreetParams.ListedPriceMinor</c> luc <c>CreateState</c>; doi qua <see cref="EnqueuePriceChange"/> (hieu luc dau tick ke tiep).</summary>
    public readonly long[] ListedPriceMinor;
    /// <summary>[VS1.6] Phien ban menu cua tung quan (1 = ban dau; +1 moi lan doi gia ap dung).</summary>
    public readonly uint[] StoreMenuVersion;
    // ---- [VS1.6] lenh doi gia cho tick ke tiep (BR-055) ----
    public readonly int[] PendingPriceStore = new int[MaxPendingPriceChanges];
    public readonly long[] PendingPriceMinor = new long[MaxPendingPriceChanges];
    public int PendingPriceCount;

    // ---- INC-01: vong dem lan bo (giay tuyet doi) cua tung quan ----
    public readonly int[] WalkoutSec;      // [store * WalkoutRing + i]
    public readonly int[] WalkoutHead;     // chi so ghi ke tiep (vong)
    public readonly int[] WalkoutTotal;    // tong so lan bo tung quan (don dieu)

    // ---- su co dang hoat dong (SoA, tran MaxIncidents) ----
    public readonly uint[] IncId;          // 0 = o trong
    public readonly byte[] IncNumber;      // INC-xx (ma wire defCode)
    public readonly int[] IncStore;        // chi so quan (-1 = ca pho)
    public readonly long[] IncStartTick;
    public readonly long[] IncWindowEndTick;
    public readonly long[] IncEndTick;     // het hieu luc cung (INC-04: start + duration); -1 = khong co
    public readonly byte[] IncDecision;    // 0 chua quyet dinh, 1 nguoi choi, 2 tu dong (het cua so)
    public readonly byte[] IncResponse;    // IncidentResponse da chon (khi IncDecision = 1)
    /// <summary>[VS1.5B] Tick ma nguoi choi AP DUNG dong bay cong suat (ADD_STAFF that su them nguoi) cho su co nay; -1 = chua. Dat <c>tauMin = k + 10</c> (Eco 18.10.3).</summary>
    public readonly long[] IncDecisionTick;
    public readonly byte[] IncSeverity;
    public readonly byte[] IncBottleneck;
    public readonly long[] IncidentStarts = new long[10];    // so lan ket thuc/da bat dau theo INC-xx (thong ke)
    public readonly long[] IncidentCooldownUntilTick = new long[10];
    public readonly long[] IncidentResolvedCounts = new long[4]; // theo resolution (1..3)
    /// <summary>[VS1.5B, BUG-018] So phan hoi bi tu choi o dau tick vi khong co hieu ung/qua han (vd ADD_STAFF khi da du nhan vien thoi vu): KHONG ghi <c>IncDecision = Player</c>.</summary>
    public long ResponsesRejected;
    /// <summary>[VS1.5B] Tran nhan vien thoi vu/quan (= <c>StreetParams.MaxTempStaff</c>, engine dat khi <c>CreateState</c>); dung de TU CHOI SOM (dong bo) ADD_STAFF o <see cref="EnqueueResponse"/>. Cau hinh, khong vao hash.</summary>
    public int TempStaffCap = 1;

    // ---- dau vao phan hoi (RespondIncident) cho tick ke tiep ----
    public readonly uint[] PendingRespIncident = new uint[MaxPendingResponses];
    public readonly byte[] PendingRespCode = new byte[MaxPendingResponses];
    public int PendingRespCount;

    // ---- quota (D-mode) + bo tich ----
    public readonly int[] QuotaAcc;
    private readonly int[] _quotaOffset = new int[7];
    private readonly int[] _quotaLength = new int[7];
    public long DemandAccMicro;
    public bool Initialized;

    // ---- thong ke bao toan ----
    public long SpawnedCount;
    public long DespawnedCount;
    public readonly long[] OutcomeCounts = new long[7]; // theo AgentOutcome (0..6) chi dem khi Despawned

    public StreetEventScheduler Scheduler { get; private set; }

    /// <param name="maxStations">So server toi da cua OrderStation (= tran nhan vien).</param>
    /// <param name="orderServers">So server ban dau theo quan (null = 1).</param>
    /// <param name="kitchenSlots">So slot bep ban dau theo quan (null = 1).</param>
    public StreetState(int capacity, int storeCount, int maxStations, int maxSeats, int spawnNodeCount,
        int[]? orderServers = null, int[]? kitchenSlots = null, KitchenPriorityPolicy policy = KitchenPriorityPolicy.DineInPriority, int tCancelSec = 1_500)
    {
        if (capacity < 1 || storeCount < 1 || maxStations < 1 || maxSeats < 1 || spawnNodeCount < 1) throw new ArgumentOutOfRangeException(nameof(capacity));
        Capacity = capacity; StoreCount = storeCount; MaxStations = maxStations; MaxSeats = maxSeats; SpawnNodeCount = spawnNodeCount;
        AgentId = new uint[capacity]; State = new byte[capacity]; Outcome = new byte[capacity]; Persona = new byte[capacity]; Method = new byte[capacity];
        Channel = new byte[capacity]; BudgetMinor = new long[capacity]; PatienceSec = new int[capacity]; SpeedCmPerSec = new int[capacity];
        StoreIdx = new int[capacity]; AtNode = new int[capacity]; OriginNode = new int[capacity]; ExitNode = new int[capacity]; SpawnSec = new int[capacity];
        JoinSec = new int[capacity]; OrderedSec = new int[capacity]; SeatId = new int[capacity]; DwellSec = new int[capacity]; TicketId = new uint[capacity];
        AppearanceSeed = new uint[capacity]; Flags = new ushort[capacity];
        SvcMultQ16 = new int[capacity]; PlannedMakeSec = new int[capacity];
        PriceMinor = new long[capacity]; MenuVersion = new uint[capacity];
        ListedPriceMinor = new long[storeCount]; StoreMenuVersion = new uint[storeCount];
        Array.Fill(StoreMenuVersion, 1u);
        Array.Fill(StoreIdx, -1);
        Order = new OrderStation[storeCount];
        Kitchen = new KitchenQueue[storeCount];
        for (int s = 0; s < storeCount; s++)
        {
            Order[s] = new OrderStation(capacity, maxStations, orderServers?[s] ?? 1);
            Kitchen[s] = new KitchenQueue(s + 1, kitchenSlots?[s] ?? 1, policy, tCancelSec, maxStations);
        }
        TempStaff = new int[storeCount];
        SeatWaitSlots = new int[storeCount * capacity]; SeatWaitCount = new int[storeCount];
        SeatOwner = new int[storeCount * maxSeats]; Array.Fill(SeatOwner, -1);
        StoreAnnouncedOpen = new bool[storeCount];
        StoreNextToggleTick = new long[storeCount]; Array.Fill(StoreNextToggleTick, -1);
        WalkT0Sec = new int[capacity]; WalkFrom = new int[capacity]; WalkTo = new int[capacity]; JoinSeq = new long[capacity]; StationIdx = new int[capacity]; Array.Fill(StationIdx, -1);
        WalkoutSec = new int[storeCount * WalkoutRing]; WalkoutHead = new int[storeCount]; WalkoutTotal = new int[storeCount];
        IncId = new uint[MaxIncidents]; IncNumber = new byte[MaxIncidents]; IncStore = new int[MaxIncidents]; IncStartTick = new long[MaxIncidents]; IncWindowEndTick = new long[MaxIncidents];
        IncEndTick = new long[MaxIncidents]; IncDecision = new byte[MaxIncidents]; IncResponse = new byte[MaxIncidents]; IncDecisionTick = new long[MaxIncidents]; IncSeverity = new byte[MaxIncidents]; IncBottleneck = new byte[MaxIncidents];
        Array.Fill(IncStore, -1); Array.Fill(IncEndTick, -1L); Array.Fill(IncDecisionTick, -1L);

        int[] lengths = [storeCount + 1, 2, storeCount + 1, 2, 3, 5, spawnNodeCount];
        int total = 0;
        for (int i = 0; i < lengths.Length; i++) { _quotaOffset[i] = total; _quotaLength[i] = lengths[i]; total += lengths[i]; }
        QuotaAcc = new int[total];
        Scheduler = new StreetEventScheduler();
    }

    public Span<int> Quota(QuotaKind kind) => QuotaAcc.AsSpan(_quotaOffset[(int)kind], _quotaLength[(int)kind]);

    /// <summary>So agent con song (State != None).</summary>
    public int ActiveCount
    {
        get
        {
            int n = 0;
            for (int i = 0; i < Capacity; i++) if (State[i] != (byte)AgentState.None) n++;
            return n;
        }
    }

    /// <summary>Slot trong co chi so nho nhat (tat dinh), hoac -1 khi day (tran cung -- Sec 20.4: assert + canh bao van hanh, KHONG am tham cat).</summary>
    public int AllocateSlot()
    {
        for (int i = 0; i < Capacity; i++) if (State[i] == (byte)AgentState.None) return i;
        return -1;
    }

    /// <summary>Giai phong slot (reset toan bo cot ve mac dinh).</summary>
    public void FreeSlot(int slot)
    {
        AgentId[slot] = 0; State[slot] = 0; Outcome[slot] = 0; Persona[slot] = 0; Method[slot] = 0; Channel[slot] = 0; BudgetMinor[slot] = 0;
        PatienceSec[slot] = 0; SpeedCmPerSec[slot] = 0; StoreIdx[slot] = -1; AtNode[slot] = 0; OriginNode[slot] = 0; ExitNode[slot] = 0; SpawnSec[slot] = 0;
        JoinSec[slot] = 0; OrderedSec[slot] = 0; WalkT0Sec[slot] = 0; WalkFrom[slot] = 0; WalkTo[slot] = 0; JoinSeq[slot] = 0; StationIdx[slot] = -1; SeatId[slot] = 0; DwellSec[slot] = 0; TicketId[slot] = 0; AppearanceSeed[slot] = 0; Flags[slot] = 0;
        SvcMultQ16[slot] = 0; PlannedMakeSec[slot] = 0; PriceMinor[slot] = 0; MenuVersion[slot] = 0;
    }

    public bool HasFlag(int slot, AgentFlags f) => (Flags[slot] & (ushort)f) != 0;
    public void SetFlag(int slot, AgentFlags f) => Flags[slot] |= (ushort)f;
    public void ClearFlag(int slot, AgentFlags f) => Flags[slot] &= (ushort)~(ushort)f;

    // ---- hang doi goi mon FIFO (OrderStation) ----
    /// <summary>Do dai hang cho goi mon (khong gom nguoi dang o quay): <c>st.QueueCount[store]</c>.</summary>
    public StoreCountView QueueCount => new(s => Order[s].QueueCount);
    public void QueueAdd(int store, int slot) => Order[store].Enqueue(slot);
    public bool QueueRemove(int store, int slot) => Order[store].RemoveFromQueue(slot);
    public int QueueHead(int store) => Order[store].QueueHead;

    /// <summary>So nguoi NHIN THAY trong hang goi mon (gom ca nguoi dang o quay = server giu khach o trang thai Ordering): <c>sum.orderQueueLen</c> (Sec 20.8.3).</summary>
    public int VisibleQueueLen(int store)
    {
        int n = Order[store].QueueCount;
        var os = Order[store];
        for (int k = 0; k < os.MaxServers; k++)
        {
            int a = os.ServerAgent(k);
            if (a >= 0 && State[a] == (byte)AgentState.Ordering) n++;
        }
        return n;
    }

    public void SeatWaitAdd(int store, int slot) => SeatWaitSlots[store * Capacity + SeatWaitCount[store]++] = slot;
    public bool SeatWaitRemove(int store, int slot)
    {
        int baseIdx = store * Capacity;
        for (int i = 0; i < SeatWaitCount[store]; i++)
        {
            if (SeatWaitSlots[baseIdx + i] != slot) continue;
            for (int j = i; j + 1 < SeatWaitCount[store]; j++) SeatWaitSlots[baseIdx + j] = SeatWaitSlots[baseIdx + j + 1];
            SeatWaitCount[store]--;
            return true;
        }
        return false;
    }

    public int SeatWaitHead(int store) => SeatWaitCount[store] > 0 ? SeatWaitSlots[store * Capacity] : -1;

    /// <summary>Ghe trong co id nho nhat (1-based) cua quan, hoac 0.</summary>
    public int FirstFreeSeat(int store, int seats)
    {
        for (int s = 0; s < seats; s++) if (SeatOwner[store * MaxSeats + s] < 0) return s + 1;
        return 0;
    }

    // ---- INC-01 ----
    /// <summary>Ghi 1 lan khach bo ve (giay tuyet doi) vao vong cua quan; tra ve so lan bo trong <paramref name="windowSec"/> giay cuoi (tinh ca lan nay).</summary>
    public int RecordWalkout(int store, int nowSec, int windowSec)
    {
        WalkoutSec[store * WalkoutRing + WalkoutHead[store]] = nowSec + 1; // +1: 0 = o trong
        WalkoutHead[store] = (WalkoutHead[store] + 1) % WalkoutRing;
        WalkoutTotal[store]++;
        int n = 0;
        for (int i = 0; i < WalkoutRing; i++)
        {
            int t = WalkoutSec[store * WalkoutRing + i];
            if (t != 0 && nowSec - (t - 1) <= windowSec) n++;
        }
        return n;
    }

    /// <summary>
    /// <c>W_10(tau)</c> (Eco 18.10.3): so luot bo ve cua quan trong <paramref name="windowSec"/> giay gan nhat tinh den <paramref name="nowSec"/> (cung quy uoc bien voi <see cref="RecordWalkout"/>).
    /// Vong chi giu <see cref="WalkoutRing"/> luot moi nhat nen gia tri bi chan o <see cref="WalkoutRing"/>; dieu kien "= 0" luon dung vi luot MOI NHAT luon con trong vong.
    /// </summary>
    public int WalkoutsInWindow(int store, int nowSec, int windowSec)
    {
        int n = 0;
        for (int i = 0; i < WalkoutRing; i++)
        {
            int t = WalkoutSec[store * WalkoutRing + i];
            if (t != 0 && nowSec - (t - 1) <= windowSec) n++;
        }
        return n;
    }

    /// <summary>Slot su co (0..MaxIncidents-1) dang giu <paramref name="incidentId"/>, hoac -1.</summary>
    public int FindIncident(uint incidentId)
    {
        if (incidentId == 0) return -1;
        for (int i = 0; i < MaxIncidents; i++) if (IncId[i] == incidentId) return i;
        return -1;
    }

    /// <summary>Slot su co dang hoat dong cua INC <paramref name="number"/> o quan <paramref name="store"/> (-1 = ca pho), hoac -1.</summary>
    public int FindActive(int number, int store)
    {
        for (int i = 0; i < MaxIncidents; i++) if (IncId[i] != 0 && IncNumber[i] == number && IncStore[i] == store) return i;
        return -1;
    }

    /// <summary>So su co lon dang hoat dong (loai co <c>FaultInjector</c>/Street: INC-04, 05...) -- dung cho tran K=2 (Eco 18.4).</summary>
    public int ActiveIncidentCount { get { int n = 0; for (int i = 0; i < MaxIncidents; i++) if (IncId[i] != 0) n++; return n; } }

    public void ClearIncident(int i)
    {
        IncId[i] = 0; IncNumber[i] = 0; IncStore[i] = -1; IncStartTick[i] = 0; IncWindowEndTick[i] = 0; IncEndTick[i] = -1; IncDecision[i] = 0; IncResponse[i] = 0; IncDecisionTick[i] = -1; IncSeverity[i] = 0; IncBottleneck[i] = 0;
    }

    /// <summary>
    /// <b>Dau vao phan hoi su co</b> (04 Sec 20.7 <c>RespondIncident{incidentId, responseCode}</c>): xep hang de ap dung o DAU tick ke tiep (BR-055: hieu luc tu tick ke tiep, idempotent theo
    /// <c>incidentId</c>: lenh sau khi da quyet dinh/het cua so bi bo). Danh sach nam trong state (vao hash) => replay tat dinh neu cung chuoi lenh o cung tick.
    /// Goi qua <c>SimulationKernel.SubmitStreetResponse</c> (CommandApplySystem day du = VS1.7).
    /// <para><b>[VS1.5B, BUG-018] Tu choi som co ly do</b> (khong ghi gi vao hang cho): <see cref="ResponseResult.QueueFull"/>, <see cref="ResponseResult.UnknownIncident"/> (khong co su co dang mo voi id do),
    /// <see cref="ResponseResult.AlreadyDecided"/> (da co quyet dinh hoac da co lenh cho cung su co), <see cref="ResponseResult.InvalidCode"/>, <see cref="ResponseResult.NoCapacity"/> (ADD_STAFF khi quan da du
    /// nhan vien thoi vu / het slot). Het cua so phan hoi chi biet o dau tick (state khong giu tick hien tai) =&gt; engine kiem lai va dem vao <see cref="ResponsesRejected"/>.</para>
    /// <para><b>[VS1.6, BUG-022]</b> Neu caller biet tick se ap dung lenh (<paramref name="applyTick"/> &gt;= 0; <c>SimulationKernel</c> truyen <c>CurrentState.Tick + 1</c>) thi lenh co
    /// <c>applyTick &gt;= IncWindowEndTick</c> (dung dieu kien engine dung de bo o dau tick) bi tu choi NGAY: <see cref="ResponseResult.WindowClosed"/>; quyet dinh Auto (<c>IncDecision = 2</c>,
    /// chi ghi khi het cua so) cung tra <see cref="ResponseResult.WindowClosed"/>. Quyet dinh Player (= 1) van la <see cref="ResponseResult.AlreadyDecided"/>.
    /// <paramref name="applyTick"/> = -1: khong biet tick (giu hanh vi VS1.5B; engine van kiem lai o dau tick).</para>
    /// </summary>
    public ResponseResult EnqueueResponse(uint incidentId, IncidentResponse response, long applyTick = -1)
    {
        if (response == IncidentResponse.None) return ResponseResult.InvalidCode;
        if (PendingRespCount >= MaxPendingResponses) return ResponseResult.QueueFull;
        int slot = FindIncident(incidentId);
        if (slot < 0) return ResponseResult.UnknownIncident;
        if (IncDecision[slot] == 1) return ResponseResult.AlreadyDecided;
        if (IncDecision[slot] == 2) return ResponseResult.WindowClosed;
        if (IncDecision[slot] != 0) return ResponseResult.AlreadyDecided;
        if (applyTick >= 0 && applyTick >= ResponseDeadlineTick(slot)) return ResponseResult.WindowClosed;   // [VS1.6B, DEC-181] min(start+30, t_close)
        for (int i = 0; i < PendingRespCount; i++) if (PendingRespIncident[i] == incidentId) return ResponseResult.AlreadyDecided;
        if (response == IncidentResponse.AddStaff)
        {
            int store = IncStore[slot] < 0 ? 0 : IncStore[slot];
            if (TempStaff[store] >= TempStaffCap || Kitchen[store].ActiveSlots >= Kitchen[store].MaxSlots) return ResponseResult.NoCapacity;
        }
        PendingRespIncident[PendingRespCount] = incidentId; PendingRespCode[PendingRespCount] = (byte)response; PendingRespCount++;
        return ResponseResult.Accepted;
    }

    /// <summary>
    /// <b>[VS1.6B, DEC-181 / BUG-027]</b> Han chot phan hoi cua su co o <paramref name="slot"/>: <c>t_deadline = min(start + responseWindowTicks, t_close)</c>, voi <c>t_close</c> = tick quan
    /// chuyen sang dong cua (tick <c>CloseStoreIncidents</c> chay = <see cref="StoreNextToggleTick"/> khi quan dang mo). Lenh nhan khi tick ap dung <c>t_apply &lt; t_deadline</c>.
    /// Su co pham vi pho (<c>IncStore &lt; 0</c>) hoac quan khong co lich dong: chi <c>start + responseWindowTicks</c>. Chi doc state (khong them truong, khong doi hash).
    /// </summary>
    public long ResponseDeadlineTick(int slot)
    {
        long deadline = IncWindowEndTick[slot];
        int store = IncStore[slot];
        if (store >= 0 && StoreAnnouncedOpen[store] && StoreNextToggleTick[store] >= 0 && StoreNextToggleTick[store] < deadline) deadline = StoreNextToggleTick[store];
        return deadline;
    }

    /// <summary>
    /// <b>[VS1.6B, DEC-182 / BUG-028, TC-VS1-INC-15]</b> Dem nguoc hien tren the o tick dang hien thi <paramref name="visibleTick"/> (<c>v</c>, lenh gui luc nay ap o <c>v + 1</c>):
    /// <c>N(v) = t_deadline - 1 - v</c>. <c>N &gt;= 1</c> &lt;=&gt; lenh gui luc <c>v</c> duoc nhan; <c>N &lt;= 0</c> =&gt; "Het thoi gian phan hoi". Ham thuan, khong doi state.
    /// </summary>
    public static long CountdownTicks(long deadlineTick, long visibleTick) => deadlineTick - 1 - visibleTick;

    /// <summary>
    /// [VS1.6, BR-055/BR-008] Xep lenh DOI GIA niem yet cua quan <paramref name="store"/> cho DAU tick ke tiep (giong <see cref="EnqueueResponse"/>: nam trong state, vao hash => replay tat dinh).
    /// Validate V-01 (01 Sec 1.6): <c>[1.000; 10.000.000]</c> VND, boi so 500 -- vi pham => <see cref="PriceChangeResult.InvalidPrice"/>, giu gia cu, khong ghi gi. Lenh sau cung tick cho cung quan GHI DE lenh truoc
    /// (gia cuoi cung trong tick thang). Don da <c>OrderPlaced</c> giu gia da khoa (<see cref="PriceMinor"/>).
    /// </summary>
    public PriceChangeResult EnqueuePriceChange(int store, long newPriceMinor)
    {
        if ((uint)store >= (uint)StoreCount) return PriceChangeResult.UnknownStore;
        if (newPriceMinor < MinPriceMinor || newPriceMinor > MaxPriceMinor || newPriceMinor % PriceStepMinor != 0) return PriceChangeResult.InvalidPrice;
        for (int i = 0; i < PendingPriceCount; i++)
            if (PendingPriceStore[i] == store) { PendingPriceMinor[i] = newPriceMinor; return PriceChangeResult.Accepted; }
        if (PendingPriceCount >= MaxPendingPriceChanges) return PriceChangeResult.QueueFull;
        PendingPriceStore[PendingPriceCount] = store; PendingPriceMinor[PendingPriceCount] = newPriceMinor; PendingPriceCount++;
        return PriceChangeResult.Accepted;
    }

    /// <summary>[VS1.6] Ap cac lenh doi gia dang cho (goi o DAU tick boi engine). Gia khong doi => khong tang phien ban menu. Tra so quan da doi gia.</summary>
    public int ApplyPendingPriceChanges()
    {
        int changed = 0;
        for (int i = 0; i < PendingPriceCount; i++)
        {
            int s = PendingPriceStore[i];
            if (ListedPriceMinor[s] == PendingPriceMinor[i]) continue;
            ListedPriceMinor[s] = PendingPriceMinor[i];
            StoreMenuVersion[s]++;
            changed++;
        }
        PendingPriceCount = 0;
        return changed;
    }

    private StreetState(StreetState src)
    {
        Capacity = src.Capacity; StoreCount = src.StoreCount; MaxStations = src.MaxStations; MaxSeats = src.MaxSeats; SpawnNodeCount = src.SpawnNodeCount;
        AgentId = (uint[])src.AgentId.Clone(); State = (byte[])src.State.Clone(); Outcome = (byte[])src.Outcome.Clone(); Persona = (byte[])src.Persona.Clone(); Method = (byte[])src.Method.Clone();
        Channel = (byte[])src.Channel.Clone(); BudgetMinor = (long[])src.BudgetMinor.Clone(); PatienceSec = (int[])src.PatienceSec.Clone(); SpeedCmPerSec = (int[])src.SpeedCmPerSec.Clone();
        StoreIdx = (int[])src.StoreIdx.Clone(); AtNode = (int[])src.AtNode.Clone(); OriginNode = (int[])src.OriginNode.Clone(); ExitNode = (int[])src.ExitNode.Clone();
        SpawnSec = (int[])src.SpawnSec.Clone(); JoinSec = (int[])src.JoinSec.Clone(); OrderedSec = (int[])src.OrderedSec.Clone(); WalkT0Sec = (int[])src.WalkT0Sec.Clone();
        WalkFrom = (int[])src.WalkFrom.Clone(); WalkTo = (int[])src.WalkTo.Clone(); JoinSeq = (long[])src.JoinSeq.Clone(); StationIdx = (int[])src.StationIdx.Clone();
        SeatId = (int[])src.SeatId.Clone(); DwellSec = (int[])src.DwellSec.Clone(); TicketId = (uint[])src.TicketId.Clone(); AppearanceSeed = (uint[])src.AppearanceSeed.Clone();
        Flags = (ushort[])src.Flags.Clone(); SvcMultQ16 = (int[])src.SvcMultQ16.Clone(); PlannedMakeSec = (int[])src.PlannedMakeSec.Clone();
        PriceMinor = (long[])src.PriceMinor.Clone(); MenuVersion = (uint[])src.MenuVersion.Clone();
        ListedPriceMinor = (long[])src.ListedPriceMinor.Clone(); StoreMenuVersion = (uint[])src.StoreMenuVersion.Clone();
        src.PendingPriceStore.CopyTo(PendingPriceStore, 0); src.PendingPriceMinor.CopyTo(PendingPriceMinor, 0); PendingPriceCount = src.PendingPriceCount;
        Order = new OrderStation[StoreCount]; Kitchen = new KitchenQueue[StoreCount];
        for (int s = 0; s < StoreCount; s++) { Order[s] = src.Order[s].Clone(); Kitchen[s] = src.Kitchen[s].Clone(); }
        TempStaff = (int[])src.TempStaff.Clone();
        SeatWaitSlots = (int[])src.SeatWaitSlots.Clone(); SeatWaitCount = (int[])src.SeatWaitCount.Clone(); SeatOwner = (int[])src.SeatOwner.Clone();
        StoreAnnouncedOpen = (bool[])src.StoreAnnouncedOpen.Clone(); StoreNextToggleTick = (long[])src.StoreNextToggleTick.Clone(); NextJoinSeq = src.NextJoinSeq;
        WalkoutSec = (int[])src.WalkoutSec.Clone(); WalkoutHead = (int[])src.WalkoutHead.Clone(); WalkoutTotal = (int[])src.WalkoutTotal.Clone();
        IncId = (uint[])src.IncId.Clone(); IncNumber = (byte[])src.IncNumber.Clone(); IncStore = (int[])src.IncStore.Clone(); IncStartTick = (long[])src.IncStartTick.Clone();
        IncWindowEndTick = (long[])src.IncWindowEndTick.Clone(); IncEndTick = (long[])src.IncEndTick.Clone(); IncDecision = (byte[])src.IncDecision.Clone(); IncResponse = (byte[])src.IncResponse.Clone();
        IncDecisionTick = (long[])src.IncDecisionTick.Clone(); ResponsesRejected = src.ResponsesRejected; TempStaffCap = src.TempStaffCap; IncSeverity = (byte[])src.IncSeverity.Clone(); IncBottleneck = (byte[])src.IncBottleneck.Clone();
        src.IncidentStarts.CopyTo(IncidentStarts, 0); src.IncidentCooldownUntilTick.CopyTo(IncidentCooldownUntilTick, 0); src.IncidentResolvedCounts.CopyTo(IncidentResolvedCounts, 0);
        src.PendingRespIncident.CopyTo(PendingRespIncident, 0); src.PendingRespCode.CopyTo(PendingRespCode, 0); PendingRespCount = src.PendingRespCount;
        QuotaAcc = (int[])src.QuotaAcc.Clone();
        src._quotaOffset.CopyTo(_quotaOffset, 0); src._quotaLength.CopyTo(_quotaLength, 0);
        DemandAccMicro = src.DemandAccMicro; Initialized = src.Initialized; SpawnedCount = src.SpawnedCount; DespawnedCount = src.DespawnedCount;
        src.OutcomeCounts.CopyTo(OutcomeCounts, 0);
        Scheduler = src.Scheduler.Clone();
    }

    /// <summary>Ban sao sau (fork/snapshot).</summary>
    public StreetState Clone() => new(this);

    /// <summary>Bam toan bo "su that Sim" cua pho vao <paramref name="h"/> theo thu tu co dinh (xem remarks class). Doi thu tu/truong = doi golden (bump <see cref="StateSchemaTag"/>).</summary>
    public void HashInto(ref Fnv1a64 h)
    {
        h.AddI32(StateSchemaTag);
        h.AddI32(Capacity); h.AddI32(StoreCount); h.AddI32(MaxStations); h.AddI32(MaxSeats);
        h.AddI64(DemandAccMicro);
        h.AddI64(NextJoinSeq);
        h.AddByte(Initialized ? (byte)1 : (byte)0);
        h.AddI64(SpawnedCount); h.AddI64(DespawnedCount);
        foreach (long c in OutcomeCounts) h.AddI64(c);
        foreach (int q in QuotaAcc) h.AddI32(q);

        for (int i = 0; i < Capacity; i++)
        {
            if (State[i] == 0) { h.AddByte(0); continue; }
            h.AddByte(1);
            h.AddU32(AgentId[i]); h.AddByte(State[i]); h.AddByte(Outcome[i]); h.AddByte(Persona[i]); h.AddByte(Method[i]); h.AddByte(Channel[i]);
            h.AddI64(BudgetMinor[i]); h.AddI32(PatienceSec[i]); h.AddI32(SpeedCmPerSec[i]); h.AddI32(StoreIdx[i]); h.AddI32(AtNode[i]);
            h.AddI32(OriginNode[i]); h.AddI32(ExitNode[i]); h.AddI32(SpawnSec[i]); h.AddI32(JoinSec[i]); h.AddI32(OrderedSec[i]); h.AddI32(SeatId[i]);
            h.AddI32(WalkT0Sec[i]); h.AddI32(WalkFrom[i]); h.AddI32(WalkTo[i]); h.AddI64(JoinSeq[i]); h.AddI32(StationIdx[i]);
            h.AddI32(DwellSec[i]); h.AddU32(TicketId[i]); h.AddU32(AppearanceSeed[i]); h.AddU16(Flags[i]);
            h.AddI32(SvcMultQ16[i]); h.AddI32(PlannedMakeSec[i]);
            h.AddI64(PriceMinor[i]); h.AddU32(MenuVersion[i]);   // [STS5]
        }
        for (int s = 0; s < StoreCount; s++)
        {
            Order[s].HashInto(ref h);
            Kitchen[s].HashInto(ref h);
            h.AddI32(TempStaff[s]);
            h.AddI32(SeatWaitCount[s]);
            for (int i = 0; i < SeatWaitCount[s]; i++) h.AddI32(SeatWaitSlots[s * Capacity + i]);
            h.AddByte(StoreAnnouncedOpen[s] ? (byte)1 : (byte)0);
            h.AddI64(StoreNextToggleTick[s]);
            for (int i = 0; i < WalkoutRing; i++) h.AddI32(WalkoutSec[s * WalkoutRing + i]);
            h.AddI32(WalkoutHead[s]); h.AddI32(WalkoutTotal[s]);
            h.AddI64(ListedPriceMinor[s]); h.AddU32(StoreMenuVersion[s]);   // [STS5]
        }
        h.AddI32(PendingPriceCount);
        for (int i = 0; i < PendingPriceCount; i++) { h.AddI32(PendingPriceStore[i]); h.AddI64(PendingPriceMinor[i]); }
        foreach (int o in SeatOwner) h.AddI32(o);
        for (int i = 0; i < MaxIncidents; i++)
        {
            h.AddU32(IncId[i]); h.AddByte(IncNumber[i]); h.AddI32(IncStore[i]); h.AddI64(IncStartTick[i]); h.AddI64(IncWindowEndTick[i]); h.AddI64(IncEndTick[i]);
            h.AddByte(IncDecision[i]); h.AddByte(IncResponse[i]); h.AddI64(IncDecisionTick[i]); h.AddByte(IncSeverity[i]); h.AddByte(IncBottleneck[i]);
        }
        foreach (long v in IncidentStarts) h.AddI64(v);
        foreach (long v in IncidentCooldownUntilTick) h.AddI64(v);
        foreach (long v in IncidentResolvedCounts) h.AddI64(v);
        h.AddI64(ResponsesRejected);
        h.AddI32(PendingRespCount);
        for (int i = 0; i < PendingRespCount; i++) { h.AddU32(PendingRespIncident[i]); h.AddByte(PendingRespCode[i]); }
        Scheduler.HashInto(ref h);
    }
}
