using CapitalPulse.Sim.Application.Ledger;
using CapitalPulse.Sim.Application.Simulation;
using CapitalPulse.Sim.Domain.Economics;
using CapitalPulse.Sim.Domain.Kitchen;
using CapitalPulse.Sim.Domain.Ordering;
using CapitalPulse.Sim.Domain.Primitives;
using CapitalPulse.Sim.Domain.Simulation;
using CapitalPulse.Sim.Domain.Time;
using Npgsql;

namespace CapitalPulse.Presentation.Shared;

/// <summary>
/// 1 "shard" DUY NHAT cho 1 cong ty -- goi CHINH XAC cach SimHost thuc se noi cac lop lai voi nhau
/// (Domain <see cref="FnbOrderQueue"/>/<see cref="LedgerOutbox"/> dung chung, Application
/// <see cref="SimulationKernel"/>/<see cref="LedgerSystem"/>, Infrastructure qua
/// <see cref="ILedgerStore"/> duoc inject san tu Presentation) -- day la bang chung THAT rang
/// <see cref="FnbOrderSystem"/> hoat dong dung trong 1 pipeline thuc, khong chi trong unit test.
///
/// <para><b>[CHUYEN TU CapitalPulse.Demo, Brief #08/DEC-101 bo sung]</b> Truoc day class nay la
/// <c>internal</c> trong <c>CapitalPulse.Demo</c> -- chuyen sang <c>CapitalPulse.Presentation.Shared</c>
/// va cong khai (<c>public</c>) de CA console demo VA <c>CapitalPulse.Gateway</c> (API cho web client)
/// dung CHUNG DUNG 1 orchestrator "chay 1 ngay game" (khong viet lai 2 lan logic resume-ngay/flush
/// outbox giong nhau).</para>
///
/// <para><b>Vi sao 2 cong ty = 2 CompanyRuntime rieng (khong dung chung 1 LedgerOutbox)</b>: xem XML
/// doc <c>PendingFnbSale</c> rui ro #4 -- <see cref="SimulationKernel.FlushLedgerOutboxAsync"/> DRAIN
/// TOAN BO outbox trong 1 lan goi, nen neu 2 cong ty dung chung 1 outbox, lenh cua cong ty B se bi
/// <c>LedgerOutboxCompanyMismatchException</c> khi flush bang LedgerSystem cua cong ty A VA BI MAT
/// VINH VIEN (outbox da rut sach, khong con de flush lai cho LedgerSystem cua B). Moi CompanyRuntime
/// so huu outbox/queue/kernel/LedgerSystem RIENG -- dung mo hinh "modular monolith theo shard" (DEC-093,
/// SKILL.md Sec 3) ap dung cho tung cong ty.</para>
///
/// <para><b>Tiep tuc dung so ngay da dung (resume)</b>: vi Demo/Gateway KHONG xoa du lieu giua cac lan
/// chay, <see cref="CreateAsync"/> doc <c>MAX(day_index)</c> HIEN CO cua company nay tren Postgres
/// truoc, roi khoi tao <see cref="SimulationKernel"/> voi Tick ban dau sao cho tick KE TIEP (lan
/// AdvanceTick dau tien) roi DUNG vao ngay game MOI (chua tung dung) -- tranh va UNIQUE
/// (company_id, day_index, idempotency_key) do goi lai y nguyen day_index cu giua 2 lan chay.</para>
///
/// <para><b>Luu y vong doi (Gateway, DEC-101 bo sung)</b>: Gateway hien tao 1 <see cref="CompanyRuntime"/>
/// MOI (goi lai <see cref="CreateAsync"/>, doc lai MAX(day_index)) cho MOI request HTTP
/// <c>POST /companies/{id}/days/advance</c> -- KHONG giu instance "song" giua request (stateless Minimal
/// API, khong phai SimHost that giu shard trong RAM lien tuc nhu Sec 2.1 NW1). Day la [GIA DINH] don
/// gian hoa CHAP NHAN DUOC cho Gateway toi thieu nay (1 ngay/request, khong can hieu nang cao), KHONG
/// phai kien truc SimHost production (xem src/CapitalPulse.Gateway/README.md muc rui ro).</para>
/// </summary>
public sealed class CompanyRuntime
{
    private readonly FnbOrderQueue _orderQueue;
    private readonly SimulationKernel _kernel;
    private readonly LedgerSystem _ledgerSystem;
    private readonly MarginBasedCalculator _marginCalculator;
    private readonly KitchenCapacityCalculator _kitchenCapacityCalculator = new();

    public CompanyProfile Profile { get; }

    private CompanyRuntime(
        CompanyProfile profile, SimulationKernel kernel, LedgerSystem ledgerSystem, FnbOrderQueue orderQueue,
        MarginBasedCalculator marginCalculator)
    {
        Profile = profile;
        _kernel = kernel;
        _ledgerSystem = ledgerSystem;
        _orderQueue = orderQueue;
        _marginCalculator = marginCalculator;
    }

    public static async Task<CompanyRuntime> CreateAsync(
        CompanyProfile profile, string connectionString, MarginBasedCalculator calculator,
        ILedgerStore ledgerStore, CancellationToken ct)
    {
        long lastDayIndex = await ReadLastDayIndexAsync(connectionString, profile.CompanyId, ct).ConfigureAwait(false);
        long firstFreshDayIndex = lastDayIndex + 1;
        // Tick dau tien cua "ngay moi" se la firstFreshDayIndex * TicksPerGameDay (GameCalendar.DayIndex
        // la phep chia nguyen tick/1440) -- dat initialState.Tick MOT TICK TRUOC do, de lan AdvanceTick
        // DAU TIEN cua phien nay roi dung vao tick do.
        long initialTick = checked(firstFreshDayIndex * GameCalendar.TicksPerGameDay - 1);

        var ledgerOutbox = new LedgerOutbox();
        var orderQueue = new FnbOrderQueue();
        var pipeline = new ISimSystem[] { new TimeSystem(), new FnbOrderSystem(orderQueue, ledgerOutbox) };
        var kernel = new SimulationKernel(
            pipeline,
            initialState: new WorldState { Tick = initialTick },
            ledgerOutbox: ledgerOutbox);

        var ledgerSystem = new LedgerSystem(calculator, ledgerStore, profile.CompanyId);

        return new CompanyRuntime(profile, kernel, ledgerSystem, orderQueue, calculator);
    }

    /// <summary>Doc lai day_index gan nhat da ton tai cho 1 companyId tren Postgres (dung de resume) --
    /// cong khai de Presentation (vi du Gateway <c>GET /companies</c>) co the hien thi "da chay toi
    /// ngay bao nhieu" ma khong can tao <see cref="CompanyRuntime"/> day du.</summary>
    public static async Task<long> ReadLastDayIndexAsync(string connectionString, int companyId, CancellationToken ct)
    {
        await using var conn = new NpgsqlConnection(connectionString);
        await conn.OpenAsync(ct).ConfigureAwait(false);
        await using var cmd = new NpgsqlCommand(
            "SELECT COALESCE(MAX(day_index), -1) FROM ledger_event WHERE company_id = $1;", conn);
        cmd.Parameters.AddWithValue(companyId);
        var result = await cmd.ExecuteScalarAsync(ct).ConfigureAwait(false);
        return (int)result!;
    }

    /// <summary>Nap N lenh dat don (phan bo dung theo <paramref name="deliveryCount"/>/
    /// <paramref name="takeawayCount"/>/phan con lai la DineIn) vao hang doi, CHUA xu ly (chi xu ly
    /// khi <see cref="RunOneGameDayAsync"/> goi AdvanceTick dau tien).</summary>
    public void PlaceOrdersForToday(int dineInCount, int takeawayCount, int deliveryCount, long sessionDayNumber)
    {
        int seq = 0;
        EnqueueMany(dineInCount, OrderChannel.DineIn, sessionDayNumber, ref seq);
        EnqueueMany(takeawayCount, OrderChannel.Takeaway, sessionDayNumber, ref seq);
        EnqueueMany(deliveryCount, OrderChannel.Delivery, sessionDayNumber, ref seq);
    }

    private void EnqueueMany(int count, OrderChannel channel, long sessionDayNumber, ref int seq)
    {
        for (int i = 0; i < count; i++)
        {
            string orderId = $"{Profile.CompanyId}-S{sessionDayNumber}-{channel}-{seq++}";
            var inputs = Profile.BuildInputs(channel);
            _orderQueue.Enqueue(new FnbOrderCommand(Profile.CompanyId, orderId, channel, inputs));
        }
    }

    /// <summary>
    /// Tien DUNG 1 ngay game (<see cref="GameCalendar.TicksPerGameDay"/> = 1440 tick, Sec 3.1) --
    /// goi <see cref="SimulationKernel.AdvanceTick"/> THAT nhieu lan LIEN TIEP (hoan toan dong bo,
    /// khong I/O) roi <see cref="SimulationKernel.FlushLedgerOutboxAsync"/> MOT LAN DUY NHAT sau khi
    /// het ngay (dung dung nguyen tac "flush ngoai tick nong", xem XML doc phuong thuc do). Lenh dat
    /// don da nap qua <see cref="PlaceOrdersForToday"/> duoc <see cref="FnbOrderSystem"/> xu ly NGAY
    /// tai tick DAU TIEN cua vong lap nay (vi hang doi da co du lieu truoc khi AdvanceTick dau tien
    /// duoc goi) -- day la gian luoc CO CHU DICH (chua co OrderSystem M-11 rai don theo gio trong ngay
    /// thuc su), KHONG anh huong tinh dung cua so lieu ke toan (CM/doanh thu khong phu thuoc THOI DIEM
    /// trong ngay don duoc chot, chi phu thuoc DayIndex).
    /// </summary>
    public async Task<LedgerOutboxFlushResult> RunOneGameDayAsync(CancellationToken ct)
    {
        for (int i = 0; i < GameCalendar.TicksPerGameDay; i++)
            _kernel.AdvanceTick();

        return await _kernel.FlushLedgerOutboxAsync(_ledgerSystem, ct).ConfigureAwait(false);
    }

    /// <summary>DayIndex THAT (dung de truy van bao cao) cua ngay vua chay bang <see cref="RunOneGameDayAsync"/>
    /// -- la DayIndex cua tick DAU TIEN cua khoi 1440 tick vua tien (noi don hang nam tai do).</summary>
    public long LastRunDayIndex => GameCalendar.DayIndex(_kernel.CurrentState.Tick - GameCalendar.TicksPerGameDay + 1);

    /// <summary>
    /// Tinh <see cref="KitchenCapacityResult"/> CHO CA NGAY (TREN TONG so don 3 kenh vua xu ly -- hieu
    /// ung cap batch/ngay, KHONG phai tung don rieng le, xem XML doc
    /// <see cref="KitchenCapacityCalculator"/>) -- goi SAU <see cref="RunOneGameDayAsync"/> da flush
    /// xong, dung CHINH so don thuc te da persist (<paramref name="dineInCount"/>/<paramref
    /// name="takeawayCount"/>/<paramref name="deliveryCount"/>) cua NGAY DO.
    ///
    /// <para><b>CM truyen vao <c>KitchenCapacityCalculator.Calculate</c> lay TU DAU</b>: goi lai CHINH
    /// <see cref="MarginBasedCalculator.ComputeContributionMargin"/> (dung input
    /// <see cref="CompanyProfile.BuildInputs"/> -- CUNG 1 cong thuc/dau vao da dung de ghi so that
    /// qua <see cref="LedgerSystem.PostFnbSale"/>) cho CA Takeaway VA Delivery -- dung CM_delivery
    /// THUONG, KHONG dung <see cref="MarginBasedCalculator.ComputeDeliveryEffectiveContributionMargin"/>.
    /// Xem CapitalPulse.Demo/README.md (ban goc) de biet day du ly do bo sung DEC-091/C-50.</para>
    /// </summary>
    public KitchenCapacityResult ComputeKitchenCapacity(int dineInCount, int takeawayCount, int deliveryCount)
    {
        var takeawayInputs = Profile.BuildInputs(OrderChannel.Takeaway);
        var deliveryInputs = Profile.BuildInputs(OrderChannel.Delivery);

        Money cmTakeaway = _marginCalculator.ComputeContributionMargin(takeawayInputs, OrderChannel.Takeaway);
        Money cmDelivery = _marginCalculator.ComputeContributionMargin(deliveryInputs, OrderChannel.Delivery);

        return _kitchenCapacityCalculator.Calculate(
            Profile.Format,
            Profile.BaselineDineInOrdersPerDay,
            new KitchenOrderVolume(dineInCount, takeawayCount, deliveryCount),
            cmTakeaway,
            cmDelivery);
    }
}
