using CapitalPulse.Sim.Domain.Fnb;
using CapitalPulse.Sim.Domain.Primitives;

namespace CapitalPulse.Sim.Domain.Kitchen;

/// <summary>
/// Thu tu uu tien khi <see cref="KitchenCapacityCalculator"/> phai phan bo tinh trang vuot cong suat
/// (01_economic_model_spec.md Sec 17.6.4; 04_technical_architecture_spec.md Sec 18.3 -- GIU NGUYEN
/// ten/gia tri enum voi pseudo-code da co trong tai lieu kien truc de khong lech tai lieu khi
/// <c>KitchenQueue</c>/<c>PrepTicket</c> (hang doi THAT theo tick) duoc code o lan sau).
/// </summary>
public enum KitchenPriorityPolicy : byte
{
    Fifo = 0,
    DineInPriority = 1,
    EarliestDeadlineFirst = 2,
}

/// <summary>So luong don THEO KENH trong 1 batch/ky bao cao (vi du 1 ngay game, hoac 1 thang nhu cac
/// vi du kiem chung cua Chuyen gia Kinh te o Sec 17.6.5) -- KHONG phai 1 don le (xem XML doc
/// <see cref="KitchenCapacityCalculator"/> ve ly do co che nay hoat dong o CAP TONG HOP).</summary>
public readonly record struct KitchenOrderVolume(int DineInOrders, int TakeawayOrders, int DeliveryOrders);

/// <summary>
/// Ket qua 1 lan goi <see cref="KitchenCapacityCalculator.Calculate"/>. Cac truong *Missed/*CmLoss chi
/// khac 0 khi <see cref="Overflow"/> &gt; 0 (Omega_f &gt; 0, Sec 17.6.4) -- khi Omega=0, <c>Calculate</c>
/// tra ve nguyen ban KHONG co he qua moi (dung ket luan kiem chung Sec 17.6.5 "Omega=0 => tai lap dung
/// nguyen van phep tinh da co o 17.3.3").
///
/// <para><b>CHUA lam (ngoai pham vi ban giao nay, xem XML doc class)</b>: <c>DineInOrdersMissed</c>
/// qua co che balking rieng (Pr(balk), Sec 3.4/17.6.4 diem 2) -- can <c>QueueServiceSystem</c> (M-10)
/// that theo tick, hien tai LUON = 0/Money.Zero duoi moi policy (ke ca Fifo/EarliestDeadlineFirst, du
/// cong thuc 17.6.4 diem 2 cho phep dine-in cung bi mat theo ty trong dong gop) -- danh dau ro de
/// khong ai nham day la "dine-in khong bao gio bi anh huong".</para>
/// </summary>
public readonly record struct KitchenCapacityResult(
    FnbFormat Format,
    bool IsApplicable,       // false <=> Freeform (Sec 17.6.2 dong cuoi bang) -- moi truong khac = 0/mac dinh
    long CapacityDemand,     // Sigma N_ch * theta_ch, don vi "luot-tuong duong dine-in" (Sec 17.6.3)
    long CapacityMax,        // cung don vi -- cong thuc rut gon BaselineDineInOrders/U_base (Sec 17.6.3)
    Rate Utilization,        // rho_f = CapacityDemand/CapacityMax (CO THE > 10_000bps/100%)
    Rate Overflow,           // Omega_f = max(0, rho_f - 1)
    int DineInOrdersMissed,  // xem <remarks> tren -- LUON 0 o pham vi ban giao nay
    int TakeawayOrdersMissed,
    int DeliveryOrdersMissed,
    Money DineInCmLoss,
    Money TakeawayCmLoss,
    Money DeliveryCmLoss)
{
    public Money TotalCmLoss => DineInCmLoss + TakeawayCmLoss + DeliveryCmLoss;

    /// <summary>Dung cho Freeform (Sec 17.6.2: "khong ap dung co che nay") -- tra ve 1 ket qua trung
    /// tinh, KHONG gan Omega=0 "gia" theo nghia "da tinh va khong vuot cong suat" (vi thuc ra chua he
    /// tinh) -- IsApplicable=false la co bien phan biet 2 truong hop nay cho caller.</summary>
    public static KitchenCapacityResult NotApplicable(FnbFormat format, CurrencyCode currency) => new(
        format, IsApplicable: false, CapacityDemand: 0, CapacityMax: 0,
        Utilization: Rate.Zero, Overflow: Rate.Zero,
        DineInOrdersMissed: 0, TakeawayOrdersMissed: 0, DeliveryOrdersMissed: 0,
        DineInCmLoss: Money.Zero(currency), TakeawayCmLoss: Money.Zero(currency), DeliveryCmLoss: Money.Zero(currency));
}

/// <summary>
/// Domain Service thuan (Bounded Context "Company Operations", cung muc voi
/// <see cref="Fnb.FnbFormatProfile"/>/<see cref="Economics.MarginBasedCalculator"/> -- KHONG phai
/// Aggregate Root moi, khong can khai bao them trong SKILL.md Sec 2) hien thuc hoa cong thuc
/// <c>KitchenCapacityContention</c> (01_economic_model_spec.md Sec 17.6, DEC-091).
///
/// <para><b>Vi sao dat o day (namespace rieng <c>Domain.Kitchen</c>), khong gop vao
/// <c>Domain.Fnb</c>/<c>Domain.Economics</c>, va khong phai Bounded Context "Ledger &amp; Accounting"</b>:
/// (1) KHONG gop <c>Domain.Fnb</c> vi FnbFormatProfile la BANG THAM SO tinh (khong hanh vi), con class
/// nay la 1 PHEP TINH co logic ranh (policy switch) -- tach ro "du lieu" vs "hanh vi tinh tren du lieu
/// do", giong cach <c>MarginBasedCalculator</c> (hanh vi) tach khoi <c>ChannelCmInputs</c> (du lieu) du
/// cung Bounded Context; (2) KHONG dat o "Ledger &amp; Accounting" vi class nay KHONG tao
/// <see cref="Ledger.JournalEntry"/>/khong ghi so -- no la 1 lop DIEU CHINH o cap TONG HOP (ngay/batch)
/// ap dung SAU KHI CM moi don da duoc <c>MarginBasedCalculator</c> tinh xong, y het tinh chat cua
/// <c>ChannelContributionRM</c> (04_technical_architecture_spec.md Sec 18.4) -- thuoc "Company
/// Operations" (noi so huu <c>FnbFormat</c>/<c>Company</c>), khong thuoc "Ledger &amp; Accounting" (noi
/// so huu but toan); (3) dat namespace RIENG <c>Domain.Kitchen</c> (khac ten file
/// <c>CapitalPulse.Sim/Kitchen/KitchenQueue.cs</c> trong pseudo-code Sec 18.3) de khop convention THUC
/// cua repo hien tai (<c>Domain.&lt;NhomNghiepVu&gt;</c>, SKILL.md Sec 1) thay vi mot folder ngoai
/// Domain/Application/Infrastructure/Presentation khong ro lop nao. <b>Phuong an B da xem xet, KHONG
/// chon</b>: gop thang vao <c>Domain.Fnb</c> (don gian hon, it namespace moi hon) -- khong chon vi se
/// lam <c>FnbFormatProfile.cs</c> (hien tai la 1 bang tham so THUAN, khong co class hanh vi nao) lan
/// voi logic tinh toan, kho doc khi Sec 17.6 mo rong them (vi du them <c>KitchenQueue</c>/<c>PrepTicket</c>
/// theo tick o M-sau, Sec 18.3) -- namespace rieng tao san "noi" cho nhom tinh nang nay lon len ma
/// khong phai don <c>Domain.Fnb</c>.</para>
///
/// <para><b>Vi sao hoat dong o CAP TONG HOP (ngay/batch), khong phai tung don rieng le</b>: dung yeu
/// cau ban giao -- day la hieu ung TRANH CHAP CONG SUAT giua NHIEU don trong CUNG 1 ky (tick/ngay/
/// thang), khong phai thuoc tinh cua 1 don don le (khac <c>MarginBasedCalculator.ComputeContributionMargin</c>,
/// von tinh CM cho DUNG 1 don). Goi 1 LAN cho TONG so don theo kenh cua ca ky, KHONG goi lap lai cho
/// tung don -- xem XML doc tham so <see cref="Calculate"/>.</para>
///
/// <para><b>CMLoss dung CM Money nao -- DA CHOT DUT DIEM (DEC-091 bo sung, C-50, v0.9.3)</b>: Sec 17.6.4
/// diem 1 noi ro "dung CM_delivery (KHONG tru them c_ing+c_pack, vi chua phat sinh)" -- nghia la
/// CM_delivery THUONG (<c>MarginBasedCalculator.ComputeContributionMargin</c>), KHONG phai
/// CM_delivery^eff sau huy don (<c>ComputeDeliveryEffectiveContributionMargin</c>, Sec 17.2). Vi du so
/// kiem chung o Sec 17.6.5 TRUOC DAY (v0.9.2) co nhap nhang dung nham CM_delivery^eff (25.356,9d) --
/// Chuyen gia Kinh te da SUA LAI o v0.9.3 (CHANGELOG C-50): CM_delivery^eff danh cho 1 hien tuong kinh
/// te KHAC han (huy don SAU KHI da che bien, da ton c_ing+c_pack); don <c>CapacityOverflow</c> o day
/// CHUA TUNG duoc che bien (chua <c>DequeueNext</c>), nen ap them r_cancel,del la tu mau thuan dinh
/// nghia va double-discount ton that that. Oracle Sec 17.6.5 DA SUA tu 45.642.375d thanh
/// <b>92.767.500d</b> (dung CM_delivery THUONG = 51.537,5d). Tham so <see cref="Calculate"/>
/// <c>contributionMarginDelivery</c> PHAI luon duoc caller truyen CM THUONG cho truong hop
/// CapacityOverflow (class nay KHONG tu goi calculator nao ben trong, chi nhan Money san) --
/// <c>KitchenCapacityCalculatorTests</c> va <c>CompanyRuntime.ComputeKitchenCapacity</c> (Demo) nay DA
/// NHAT QUAN 100%, deu dung CM_delivery THUONG. Khong con mau thuan can Economist xac nhan lai.</para>
///
/// <para><b>CHUA lam (ngoai pham vi)</b>: (1) balking dine-in (Pr(balk), Sec 17.6.4 diem 2) -- can
/// L_queue/L_tol that tu <c>QueueServiceSystem</c> (M-10, theo tick), KHONG the tinh o cap tong hop
/// ngay/batch nhu class nay; (2) phan biet <c>CapacityOverflow</c> vs <c>QualityHandling</c> qua event
/// <c>DeliverySlaMissed</c> (Sec 17.6, yeu cau #3 cho Tech Lead) -- CHUA co EventBus/ISimSystem theo
/// tick cho <c>KitchenQueue</c>/<c>PrepTicket</c> that (Sec 18.3) trong pham vi ban giao nay, class nay
/// CHI tra ve so lieu tong hop (DeliveryOrdersMissed/DeliveryCmLoss), KHONG phat event.</para>
/// </summary>
public sealed class KitchenCapacityCalculator
{
    /// <param name="format">Dinh dang F&amp;B cua Company -- doc <see cref="FnbFormatProfile"/> tuong
    /// ung de lay theta/U_base. Neu Freeform, tra ve ngay <see cref="KitchenCapacityResult.NotApplicable"/>
    /// (Sec 17.6.2), KHONG tinh gi them.</param>
    /// <param name="baselineDineInOrders">BaselineDineInOrders_f (Sec 17.6.3) -- so luot dine-in cong
    /// ty nay phuc vu duoc trong 1 ky NEU 100% don la dine-in (tham so quy mo cong ty, KHONG phai so
    /// don THUC cua ky dang tinh) -- dung cong thuc RUT GON <c>CapacityMax=BaselineDineInOrders/U_base</c>
    /// (Sec 17.6.3, [GIA DINH] cua Chuyen gia Kinh te danh cho truong hop chua co <c>CAPACITY_UNIT</c>
    /// thuc, dung cong thuc tong quat <c>c_kitchen*OpenMinutes/t_prep</c> thay the khi co du lieu
    /// <c>StaffSchedulingSystem</c> that).</param>
    /// <param name="volume">So don THEO KENH cua CA KY dang tinh (vi du 1 ngay game, hoac 1 thang nhu
    /// vi du Sec 17.6.5) -- PHAI cung don vi ky voi <paramref name="baselineDineInOrders"/>.</param>
    /// <param name="contributionMarginTakeaway">CM/don kenh Takeaway (da tinh san qua
    /// <see cref="Economics.MarginBasedCalculator.ComputeContributionMargin"/>, class nay KHONG tu
    /// goi lai calculator do -- xem XML doc class ve ly do tach).</param>
    /// <param name="contributionMarginDelivery">CM/don kenh Delivery -- PHAI la CM_delivery THUONG
    /// (<see cref="Economics.MarginBasedCalculator.ComputeContributionMargin"/>), KHONG duoc truyen
    /// CM_delivery^eff sau huy don -- xem <remarks> tren class (DEC-091 bo sung, C-50, v0.9.3).</param>
    /// <param name="policy">Mac dinh <see cref="KitchenPriorityPolicy.DineInPriority"/> (khuyen nghi
    /// cua Chuyen gia Kinh te cho F&amp;B co dine-in lam tru, Sec 17.6.4) -- dung CHINH policy nay
    /// trong vi du kiem chung Sec 17.6.5.</param>
    public KitchenCapacityResult Calculate(
        FnbFormat format,
        long baselineDineInOrders,
        KitchenOrderVolume volume,
        Money contributionMarginTakeaway,
        Money contributionMarginDelivery,
        KitchenPriorityPolicy policy = KitchenPriorityPolicy.DineInPriority)
    {
        var currency = contributionMarginDelivery.Currency;
        var profile = FnbFormatProfile.Of(format);

        if (!profile.HasKitchenCapacityContention)
            return KitchenCapacityResult.NotApplicable(format, currency);

        if (baselineDineInOrders < 0)
            throw new ArgumentOutOfRangeException(nameof(baselineDineInOrders), baselineDineInOrders,
                "BaselineDineInOrders khong duoc am.");
        if (volume.DineInOrders < 0 || volume.TakeawayOrders < 0 || volume.DeliveryOrders < 0)
            throw new ArgumentOutOfRangeException(nameof(volume), volume, "So don theo kenh khong duoc am.");

        Rate thetaDineIn = profile.KitchenContentionDineIn!.Value;
        Rate thetaTakeaway = profile.KitchenContentionTakeaway!.Value;
        Rate thetaDelivery = profile.KitchenContentionDelivery!.Value;
        Rate uBase = profile.KitchenBaseUtilization!.Value;

        // --- CapacityMax_f = BaselineDineInOrders_f / U_base,f (cong thuc rut gon, Sec 17.6.3) ---
        long capacityMax = IntMath.MulDiv(baselineDineInOrders, 10_000, uBase.Bps, Rounding.HalfAwayFromZero);

        // --- CapacityDemand_f = Sigma N_ch*theta_ch -- lam tron DOC LAP tung so hang (DEC-090) ---
        long dineInDemand = IntMath.MulDiv(volume.DineInOrders, thetaDineIn.Bps, 10_000, Rounding.HalfAwayFromZero);
        long takeawayDemand = IntMath.MulDiv(volume.TakeawayOrders, thetaTakeaway.Bps, 10_000, Rounding.HalfAwayFromZero);
        long deliveryDemand = IntMath.MulDiv(volume.DeliveryOrders, thetaDelivery.Bps, 10_000, Rounding.HalfAwayFromZero);
        long capacityDemand = dineInDemand + takeawayDemand + deliveryDemand;

        // --- rho_f = CapacityDemand/CapacityMax, Omega_f = max(0, rho_f - 1) (Sec 17.6.3) ---
        Rate utilization = Rate.FromBps(IntMath.MulDiv(capacityDemand, 10_000, capacityMax, Rounding.HalfAwayFromZero));
        Rate overflow = Rate.FromBps(Math.Max(0, utilization.Bps - 10_000));

        if (overflow.Bps == 0)
        {
            // Omega=0 -- khong co he qua vuot cong suat moi (Sec 17.6.4 "khong co he qua moi ngoai Wq
            // nen da tinh o baseline"), tai lap dung nguyen van 17.3.3 (Sec 17.6.5 xac nhan).
            return new KitchenCapacityResult(
                format, IsApplicable: true, capacityDemand, capacityMax, utilization, overflow,
                DineInOrdersMissed: 0, TakeawayOrdersMissed: 0, DeliveryOrdersMissed: 0,
                DineInCmLoss: Money.Zero(currency), TakeawayCmLoss: Money.Zero(currency), DeliveryCmLoss: Money.Zero(currency));
        }

        int dineInMissed = 0, takeawayMissed = 0, deliveryMissed = 0;
        Money dineInLoss = Money.Zero(currency), takeawayLoss = Money.Zero(currency), deliveryLoss = Money.Zero(currency);
        long excessSlots = capacityDemand - capacityMax; // > 0 (da xac nhan overflow.Bps > 0 o tren)

        switch (policy)
        {
            case KitchenPriorityPolicy.DineInPriority:
                // Dine-in LUON duoc phuc vu du (khong "mat" qua co che nay -- balking la co che RIENG,
                // Sec 17.6.4 diem 2, ngoai pham vi, xem XML doc class). Phan con lai cua cong suat (neu
                // con) danh cho Takeaway roi Delivery; phan KHONG du cho ca hai don het vao Delivery
                // (don vi thap nhat trong 2, cung tinh than cong thuc rut gon "khong co takeaway" cua
                // Sec 17.6.4 -- tong quat hoa: Takeaway chia se "tier" voi Delivery trong
                // KitchenQueue.DequeueNext that (Sec 18.3, ca hai cung muc uu tien 1, FIFO giua chung),
                // nen phan bo ty trong theo dung ty trong dong gop cua TUNG kenh vao phan vuot, GIU
                // BAT BIEN tong excess duoc giai thich het bang Takeaway+Delivery).
                long leftoverAfterDineIn = Math.Max(0, capacityMax - dineInDemand);
                long nonDineInDemand = takeawayDemand + deliveryDemand;
                long nonDineInExcess = Math.Max(0, nonDineInDemand - leftoverAfterDineIn);

                if (nonDineInExcess > 0 && nonDineInDemand > 0)
                {
                    // Chia ty trong CHINH XAC (so hang con lai danh het cho Delivery de tong luon khop
                    // nonDineInExcess tuyet doi, tranh sai so lam tron cong don khi chia 2 lan).
                    long takeawayExcessSlots = IntMath.MulDiv(nonDineInExcess, takeawayDemand, nonDineInDemand, Rounding.HalfAwayFromZero);
                    long deliveryExcessSlots = nonDineInExcess - takeawayExcessSlots;

                    takeawayMissed = (int)Math.Clamp(
                        IntMath.MulDiv(takeawayExcessSlots, 10_000, thetaTakeaway.Bps, Rounding.HalfAwayFromZero),
                        0, volume.TakeawayOrders);
                    deliveryMissed = (int)Math.Clamp(
                        IntMath.MulDiv(deliveryExcessSlots, 10_000, thetaDelivery.Bps, Rounding.HalfAwayFromZero),
                        0, volume.DeliveryOrders);
                }
                break;

            case KitchenPriorityPolicy.Fifo:
            case KitchenPriorityPolicy.EarliestDeadlineFirst:
                // Khong uu tien kenh nao -- phan vuot chia theo ty trong dong gop vao CapacityDemand
                // cua TUNG kenh (Sec 17.6.4 "Fifo/EarliestDeadlineFirst"), KE CA dine-in. [GHI CHU]
                // o cap TONG HOP nay, Fifo va EarliestDeadlineFirst cho CUNG 1 ket qua -- khac biet thu
                // tu phuc vu giua 2 policy nay CHI the hien o cap TUNG DON theo tick (KitchenQueue.
                // DequeueNext that, Sec 18.3), ngoai pham vi tinh toan batch cua class nay.
                // 2 buoc IntMath.MulDiv rieng (KHONG bao gio */` tran cho ty le, SKILL.md Sec 4.1):
                // buoc 1 quy excessSlots ve "slot" rieng cua tung kenh theo ty trong dong gop, buoc 2
                // quy doi "slot" do ve so don (chia theta).
                long dineInExcessSlots = IntMath.MulDiv(excessSlots, dineInDemand, Math.Max(1, capacityDemand), Rounding.HalfAwayFromZero);
                long takeawayExcessSlotsFifo = IntMath.MulDiv(excessSlots, takeawayDemand, Math.Max(1, capacityDemand), Rounding.HalfAwayFromZero);
                long deliveryExcessSlotsFifo = IntMath.MulDiv(excessSlots, deliveryDemand, Math.Max(1, capacityDemand), Rounding.HalfAwayFromZero);

                dineInMissed = (int)Math.Clamp(
                    IntMath.MulDiv(dineInExcessSlots, 10_000, thetaDineIn.Bps, Rounding.HalfAwayFromZero),
                    0, volume.DineInOrders);
                takeawayMissed = (int)Math.Clamp(
                    IntMath.MulDiv(takeawayExcessSlotsFifo, 10_000, thetaTakeaway.Bps, Rounding.HalfAwayFromZero),
                    0, volume.TakeawayOrders);
                deliveryMissed = (int)Math.Clamp(
                    IntMath.MulDiv(deliveryExcessSlotsFifo, 10_000, thetaDelivery.Bps, Rounding.HalfAwayFromZero),
                    0, volume.DeliveryOrders);
                break;

            default:
                throw new ArgumentOutOfRangeException(nameof(policy), policy, "KitchenPriorityPolicy khong hop le");
        }

        // dine-in CMLoss qua co che nay LUON 0 (xem XML doc field KitchenCapacityResult.DineInOrdersMissed
        // tren) -- chi Fifo/EarliestDeadlineFirst moi co the cho dineInMissed > 0, nhung ham nay KHONG
        // nhan CM_dinein lam tham so (ngoai pham vi nhiem vu nay, chi DineInPriority duoc doi chieu
        // oracle) -- [GIA DINH] tam KHONG tinh CMLoss cho dine-in o day, chi bao cao so don
        // (DineInOrdersMissed) de khong lam gia ket qua bang 1 CM_dinein chua duoc truyen vao ham.
        if (takeawayMissed > 0) takeawayLoss = contributionMarginTakeaway * takeawayMissed;
        if (deliveryMissed > 0) deliveryLoss = contributionMarginDelivery * deliveryMissed;

        return new KitchenCapacityResult(
            format, IsApplicable: true, capacityDemand, capacityMax, utilization, overflow,
            dineInMissed, takeawayMissed, deliveryMissed, dineInLoss, takeawayLoss, deliveryLoss);
    }
}
