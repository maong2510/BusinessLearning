namespace CapitalPulse.Sim.Domain.Street;

/// <summary>Ma su kien wire (<c>u16</c>) cua Street theo 04_technical_architecture_spec.md Sec 20.8.2 (ma da phat hanh KHONG doi). Chi liet ke ma VS1.3 phat ra;
/// <c>PeriodChanged</c> (24) o <c>SimEventCodes</c>. Ma &gt;= 100 (kenh owner) chua phat o VS1.3.</summary>
public static class StreetEventCodes
{
    public const ushort Spawned = 1;           // args: appearanceSeed, persona, speedCmPerSec ; nodePath
    public const ushort Walk = 2;              // args: speedCmPerSec ; nodePath
    public const ushort StoreDecision = 3;     // args: storefrontId, outcome(0=PassBy,1=Enter), reasonCode
    public const ushort JoinedQueue = 4;       // args: storefrontId, stationId (0 = chua gan quay), queueLenAfter  [v0.11.4]
    public const ushort BalkedAtDoor = 5;      // args: storefrontId, queueLen, reasonCode
    public const ushort BalkedInQueue = 6;     // args: storefrontId, reasonCode, waitedSec
    public const ushort OrderPlaced = 7;       // args: storefrontId, ticketId, channel, itemCode, stationId (1-based)  [v0.11.4: them arg cuoi]
    public const ushort PrepStarted = 8;       // args: storefrontId, ticketId
    public const ushort PrepCompleted = 9;     // args: storefrontId, ticketId
    public const ushort Served = 10;           // args: storefrontId, ticketId
    public const ushort PaymentStarted = 11;   // args: storefrontId, method
    public const ushort PaymentCompleted = 12; // args: storefrontId, method  (KHONG co so tien o kenh public, BR-050)
    public const ushort PaymentFailedExit = 13;// (VS3.1) khong phat o VS1.3
    public const ushort AbandonedWaiting = 14; // args: storefrontId, ticketId, reasonCode, waitedSec
    public const ushort Seated = 15;           // args: storefrontId, seatId
    public const ushort LeftStore = 16;        // args: storefrontId, emotion (= diem hai long bps, Eco 18.2(d))
    public const ushort PassedBy = 17;         // (VS2.1 batch) khong phat o VS1.3
    public const ushort Despawned = 18;        // args: outcome
    public const ushort WaitingSeat = 19;      // args: storefrontId  [v0.11.4] khach het ghe, cho ghe (trong dong ho kien nhan)
    public const ushort IncidentStarted = 20;  // args: incidentId, defCode (= INC-xx), scope(0 Store/1 Street), storefrontId (0 = ca pho), severity(1..3 = C1..C3), durationTicks (= responseWindowTicks cua INC-01)  [VS1.5]
    public const ushort IncidentResolved = 22; // args: incidentId, resolution(1 Player / 2 Auto / 3 Expired)  [VS1.5]
    public const ushort StorefrontState = 23;  // args: storefrontId, openState(0/1), nextToggleTick (-1 = khong doi)  [v0.11.4: them arg cuoi]
    public const ushort ShiftChanged = 25;     // args: storefrontId, staffOnDuty
    /// <summary>[VS1.5, MA MOI cuoi bang Sec 20.8.2] args: incidentId, bottleneck (1 Quay goi / 2 Bep / 3 Thanh toan / 4 Giao nhan), severity (1..3). Phat ngay sau <c>IncidentStarted</c> va moi khi doi
    /// (IncidentStarted da dung du 6 doi so toi da nen khong the them truong cuoi).</summary>
    public const ushort IncidentUpdated = 26;

    /// <summary>Kieu su kien NOI BO cua <see cref="StreetEventScheduler"/> (khong phai ma wire).</summary>
    public static class Internal
    {
        public const ushort Spawn = 1;
        public const ushort ArriveDoor = 2;
        public const ushort OrderDone = 3;
        public const ushort PrepDone = 4;
        public const ushort PayDone = 5;
        public const ushort DwellDone = 6;
        public const ushort Despawn = 7;
        public const ushort Patience = 8;
        public const ushort PatienceAfterPrep = 9;
        public const ushort StoreToggle = 10;
        public const ushort IncWindowEnd = 11;   // [VS1.5] het cua so phan hoi (EntityId = incidentId)
        public const ushort TempStaffEnd = 12;   // [VS1.5] nhan vien thoi vu het gio (EntityId = chi so quan)
        public const ushort SurgeEnd = 13;       // [VS1.5] INC-04 het hieu luc (EntityId = incidentId)
    }
}
