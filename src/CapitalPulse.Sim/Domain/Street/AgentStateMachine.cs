namespace CapitalPulse.Sim.Domain.Street;

/// <summary>Trang thai hanh trinh cua <c>CustomerAgent</c> (04_technical_architecture_spec.md Sec 20.2). Ma wire BYTE co dinh (chi them o CUOI).
/// <c>None</c> (0) = slot trong/chua sinh.</summary>
public enum AgentState : byte
{
    None = 0,
    Walking = 1,
    AtDoor = 2,
    QueuedOrder = 3,
    Ordering = 4,
    WaitingSeat = 5,
    WaitingPrep = 6,
    Seated = 7,
    Paying = 8,
    Leaving = 9,
    Retired = 10,
}

/// <summary><c>outcome</c> cua agent (dung 1 gia tri, BR-056; khop Data Dictionary 7.6). <c>None</c> = chua ket thuc.</summary>
public enum AgentOutcome : byte
{
    None = 0,
    Completed = 1,
    PassedBy = 2,
    BalkedAtDoor = 3,
    BalkedInQueue = 4,
    AbandonedWaiting = 5,
    PaymentFailedExit = 6,
}

/// <summary>Su kien/trigger chuyen trang thai (ten theo nhan canh cua so do Sec 20.2). Ma byte do Tech Lead chot o VS1.3.</summary>
public enum AgentTrigger : byte
{
    Spawn = 1,                  // [*] -> Walking
    PassByDecided = 2,          // Walking -> Leaving (quyet dinh luc spawn)
    ReachDoor = 3,              // Walking -> AtDoor
    JoinedQueue = 4,            // AtDoor -> QueuedOrder
    BalkedAtDoorReSearch = 5,   // AtDoor -> Walking (tim lai toi da 1 lan)
    BalkedAtDoorGiveUp = 6,     // AtDoor -> Leaving
    CashierFree = 7,            // QueuedOrder -> Ordering
    BalkedInQueue = 8,          // QueuedOrder -> Leaving (het kien nhan)
    NoSeat = 9,                 // Ordering -> WaitingSeat
    SeatFree = 10,              // WaitingSeat -> Ordering
    ConvertTakeaway = 11,       // WaitingSeat -> Ordering (doi kenh)
    SeatPatienceExpired = 12,   // WaitingSeat -> Leaving
    OrderPlaced = 13,           // Ordering -> WaitingPrep
    OutOfStock = 14,            // Ordering -> Leaving
    ServedAtPickup = 15,        // WaitingPrep -> Paying
    ServedAfterDwell = 16,      // WaitingPrep -> Seated
    AbandonedWaiting = 17,      // WaitingPrep -> Leaving
    DwellDoneAfterDwell = 18,   // Seated -> Paying
    DwellDoneAtPickup = 19,     // Seated -> Leaving
    PaymentCompleted = 20,      // Paying -> Leaving
    PaymentFailedExit = 21,     // Paying -> Leaving
    /// <summary>[Da them vao so do Sec 20.2 o v0.11.4] Paying -&gt; Seated: dine-in o dinh dang <c>AtPickup</c> tra tai quay roi NGOI (dwell 90 phut o ca phe,
    /// Sec 20.4 uoc luong Little). So do Sec 20.2 co canh <c>Seated -&gt; Leaving: DwellDone_AtPickup</c> nhung KHONG co canh nao dua agent AtPickup vao
    /// <c>Seated</c> (WaitingPrep -&gt; Seated chi cho AfterDwell; Paying -&gt; Leaving) =&gt; canh do khong toi duoc. Canh nay noi cho dung; cho Tech Lead/BA cap nhat so do.</summary>
    PaymentCompletedSit = 22,
    Despawn = 23,               // Leaving -> Retired
}

/// <summary>Ma ly do (reasonCode) -- <c>DecisionReason</c> cua Sec 20.4 + ly do bo ve cua Sec 20.8.2. <b>[GIA DINH]</b> so ma do Tech Lead dat (spec chua gan so).</summary>
public enum ReasonCode : byte
{
    None = 0,
    PriceTooHigh = 1,
    QueueTooLong = 2,
    OutOfStock = 3,
    NotInterested = 4,
    CompetitorPreferred = 5,
    StoreClosed = 6,
    WaitedTooLong = 7,
    NoSeat = 8,
}

/// <summary>Phuong thuc thanh toan (Eco 18.3.4). <b>[GIA DINH]</b> ma so 0/1/2 do Tech Lead dat (spec chua gan so).</summary>
public enum PaymentMethod : byte
{
    Cash = 0,
    Qr = 1,
    Card = 2,
}

/// <summary>
/// Bang chuyen trang thai THUAN cua agent (04_technical_architecture_spec.md Sec 20.2, BR-056): <see cref="TryApply"/> la nguon su that duy nhat cho
/// "(state, trigger) hop le?", trang thai ke tiep va <c>outcome</c> (neu canh vao <see cref="AgentState.Leaving"/>). Moi cap khong liet ke = KHONG hop le
/// (khong doi state). Test VET CAN moi cap (11 state x 23 trigger) doi chieu voi danh sach canh doc lap viet tu so do.
/// </summary>
public static class AgentTransitions
{
    private readonly record struct Edge(AgentState From, AgentTrigger Trigger, AgentState To, AgentOutcome Outcome);

    private static readonly Edge[] Edges =
    [
        new(AgentState.None, AgentTrigger.Spawn, AgentState.Walking, AgentOutcome.None),
        new(AgentState.Walking, AgentTrigger.PassByDecided, AgentState.Leaving, AgentOutcome.PassedBy),
        new(AgentState.Walking, AgentTrigger.ReachDoor, AgentState.AtDoor, AgentOutcome.None),
        // EnterConfirmed (qua balk tai cua): dong ho kien nhan bat dau (Eco 18.9.1). Dine-in giu CHO NGOI truoc khi vao hang (Eco 18.9.2).
        new(AgentState.AtDoor, AgentTrigger.JoinedQueue, AgentState.QueuedOrder, AgentOutcome.None),          // co ghe (dine-in) hoac mang di
        new(AgentState.AtDoor, AgentTrigger.ConvertTakeaway, AgentState.QueuedOrder, AgentOutcome.None),      // het ghe, kappa_conv = 0,4 doi sang mang di
        new(AgentState.AtDoor, AgentTrigger.NoSeat, AgentState.WaitingSeat, AgentOutcome.None),               // het ghe, 0,6 cho ghe (trong dong ho kien nhan)
        new(AgentState.AtDoor, AgentTrigger.BalkedAtDoorReSearch, AgentState.Walking, AgentOutcome.None),
        new(AgentState.AtDoor, AgentTrigger.BalkedAtDoorGiveUp, AgentState.Leaving, AgentOutcome.BalkedAtDoor),
        new(AgentState.WaitingSeat, AgentTrigger.SeatFree, AgentState.QueuedOrder, AgentOutcome.None),        // co ghe -> vao hang goi mon
        new(AgentState.WaitingSeat, AgentTrigger.SeatPatienceExpired, AgentState.Leaving, AgentOutcome.BalkedInQueue),
        new(AgentState.QueuedOrder, AgentTrigger.CashierFree, AgentState.Ordering, AgentOutcome.None),
        new(AgentState.QueuedOrder, AgentTrigger.BalkedInQueue, AgentState.Leaving, AgentOutcome.BalkedInQueue),
        new(AgentState.Ordering, AgentTrigger.OrderPlaced, AgentState.WaitingPrep, AgentOutcome.None),        // = PrepStarted (Combined: nhan khach + t_ord)
        new(AgentState.Ordering, AgentTrigger.BalkedInQueue, AgentState.Leaving, AgentOutcome.BalkedInQueue), // het kien nhan khi dang o quay (don goi do bi huy)
        new(AgentState.Ordering, AgentTrigger.OutOfStock, AgentState.Leaving, AgentOutcome.BalkedInQueue),
        // [VS1.5, bo cuc Split] OrderPlaced xay ra khi roi quay nhung PrepStarted = DequeueNext co the DEN SAU: ve con trong hang cho bep => dong ho kien nhan VAN CHAY (Eco 18.9.1, dung o PrepStarted);
        // het kien nhan luc nay = BalkedInQueue (truoc PrepStarted: khong but toan, ve bi rut khoi KitchenQueue). Combined: khong the xay ra (PrepStarted cung giay OrderPlaced).
        new(AgentState.WaitingPrep, AgentTrigger.BalkedInQueue, AgentState.Leaving, AgentOutcome.BalkedInQueue),
        new(AgentState.WaitingPrep, AgentTrigger.ServedAtPickup, AgentState.Paying, AgentOutcome.None),
        new(AgentState.WaitingPrep, AgentTrigger.ServedAfterDwell, AgentState.Seated, AgentOutcome.None),
        new(AgentState.WaitingPrep, AgentTrigger.AbandonedWaiting, AgentState.Leaving, AgentOutcome.AbandonedWaiting),
        new(AgentState.Seated, AgentTrigger.DwellDoneAfterDwell, AgentState.Paying, AgentOutcome.None),
        new(AgentState.Seated, AgentTrigger.DwellDoneAtPickup, AgentState.Leaving, AgentOutcome.Completed),
        new(AgentState.Paying, AgentTrigger.PaymentCompleted, AgentState.Leaving, AgentOutcome.Completed),
        new(AgentState.Paying, AgentTrigger.PaymentFailedExit, AgentState.Leaving, AgentOutcome.PaymentFailedExit),
        new(AgentState.Paying, AgentTrigger.PaymentCompletedSit, AgentState.Seated, AgentOutcome.None),       // AtPickup dine-in: tra tai quay roi ngoi (sua so do v0.11.4)
        new(AgentState.Leaving, AgentTrigger.Despawn, AgentState.Retired, AgentOutcome.None),
    ];

    /// <summary>So canh hop le (de test/tai lieu).</summary>
    public static int EdgeCount => Edges.Length;

    /// <summary>Ap dung trigger; <c>false</c> neu cap (state, trigger) khong hop le (khi do <paramref name="next"/> = <paramref name="state"/>, outcome None).</summary>
    public static bool TryApply(AgentState state, AgentTrigger trigger, out AgentState next, out AgentOutcome outcome)
    {
        foreach (var e in Edges)
        {
            if (e.From == state && e.Trigger == trigger)
            {
                next = e.To;
                outcome = e.Outcome;
                return true;
            }
        }
        next = state;
        outcome = AgentOutcome.None;
        return false;
    }

    /// <summary>Ap dung trigger hoac nem <see cref="InvalidOperationException"/> (loi lap trinh: engine khong duoc di canh bat hop le).</summary>
    public static AgentState Apply(AgentState state, AgentTrigger trigger, out AgentOutcome outcome)
    {
        if (!TryApply(state, trigger, out var next, out outcome))
            throw new InvalidOperationException($"Chuyen trang thai bat hop le: {state} --{trigger}--> ?");
        return next;
    }
}
