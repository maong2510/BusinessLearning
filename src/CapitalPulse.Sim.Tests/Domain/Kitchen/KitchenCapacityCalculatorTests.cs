using CapitalPulse.Sim.Domain.Economics;
using CapitalPulse.Sim.Domain.Fnb;
using CapitalPulse.Sim.Domain.Kitchen;
using CapitalPulse.Sim.Domain.Ordering;
using CapitalPulse.Sim.Domain.Primitives;
using CapitalPulse.Sim.Tests.Domain.Economics;

namespace CapitalPulse.Sim.Tests.Domain.Kitchen;

/// <summary>
/// Doi chieu TRUC TIEP voi 3 kich ban kiem chung chinh thuc cua Chuyen gia Kinh te --
/// 01_economic_model_spec.md Sec 17.6.5 (DEC-091). Ca 3 kich ban dung CHINH
/// <c>BaselineDineInOrders=4.500 luot/thang</c> (dung quy mo Muc 4.4) va CHINH input
/// <c>MarginBasedCalculatorTests.HotPotInputs()</c>/<c>StreetSnackInputs()</c> (KHONG khai bao lai
/// so lieu kinh te o day -- dung nguyen tac "khong tao nguon su thuc thu hai", SKILL.md Sec 4.6).
///
/// Sai lech cho phep giua gia tri ky vong (so thap phan trong tai lieu) va gia tri Money nguyen tinh
/// ra: CHI do lam tron Money/long (DEC-090, lam tron DOC LAP tung so hang) -- xem comment tung test.
/// </summary>
public class KitchenCapacityCalculatorTests
{
    private readonly KitchenCapacityCalculator _sut = new();
    private readonly MarginBasedCalculator _marginCalculator = new();
    private const long BaselineDineInOrdersFullScale = 4_500; // Sec 17.6.3/17.6.5 -- quy mo Muc 4.4

    // ---- Kich ban 1 (Sec 17.6.5 doan 1): Lau 40% giao hang THAY THE dine-in (tong giu nguyen 4.500) ----
    [Fact]
    public void HotPot_SubstitutiveDelivery40Percent_OmegaIsZero_NoAdditionalCmLoss()
    {
        // DEC-091 (v0.9.3, Sec 17.6.4/17.6.5): CMLoss cho CapacityOverflow PHAI dung CM_delivery THUONG
        // (KHONG dung CM_delivery^eff) -- xem XML doc class KitchenCapacityCalculator.
        var cmDelivery = _marginCalculator.ComputeContributionMargin(MarginBasedCalculatorTests.HotPotInputs(), OrderChannel.Delivery);

        var result = _sut.Calculate(
            FnbFormat.HotPot,
            baselineDineInOrders: BaselineDineInOrdersFullScale,
            volume: new KitchenOrderVolume(DineInOrders: 2_700, TakeawayOrders: 0, DeliveryOrders: 1_800),
            contributionMarginTakeaway: Money.Zero(CurrencyCode.VND),
            contributionMarginDelivery: cmDelivery);

        Assert.True(result.IsApplicable);
        Assert.Equal(4_500, result.CapacityDemand);
        Assert.Equal(4_500, result.CapacityMax);
        Assert.Equal(10_000, result.Utilization.Bps); // rho = 100%
        Assert.Equal(0, result.Overflow.Bps);          // Omega = 0 -- dung xac nhan Sec 17.6.5
        Assert.Equal(0, result.DeliveryOrdersMissed);
        Assert.Equal(0, result.TakeawayOrdersMissed);
        Assert.True(result.TotalCmLoss.IsZero,
            "Omega=0 => khong co he qua vuot cong suat MOI, tai lap dung nguyen van 17.3.3 (Sec 17.6.5).");
    }

    // ---- Kich ban 2 (Sec 17.6.5 doan 2): An vat 40% giao hang CONG THEM (giu nguyen 4.500 dine-in) ----
    [Fact]
    public void StreetSnack_IncrementalDelivery40Percent_OmegaIsZero_NoAdditionalCmLoss()
    {
        var deliveryInput = MarginBasedCalculatorTests.StreetSnackInputs() with
        {
            Price = Money.Of(70_000, CurrencyCode.VND),
            IngredientCost = Money.Of(24_500, CurrencyCode.VND),
        };
        // DEC-091 (v0.9.3): CM_delivery THUONG, khong phai CM^eff (xem scenario 1).
        var cmDelivery = _marginCalculator.ComputeContributionMargin(deliveryInput, OrderChannel.Delivery);

        var result = _sut.Calculate(
            FnbFormat.StreetSnack,
            baselineDineInOrders: BaselineDineInOrdersFullScale,
            volume: new KitchenOrderVolume(DineInOrders: 4_500, TakeawayOrders: 0, DeliveryOrders: 1_800),
            contributionMarginTakeaway: Money.Zero(CurrencyCode.VND),
            contributionMarginDelivery: cmDelivery);

        Assert.True(result.IsApplicable);
        Assert.Equal(6_923, result.CapacityMax);  // 4.500/0,65 ~ 6.923 (Sec 17.6.3)
        Assert.Equal(5_040, result.CapacityDemand); // 4.500*1,00 + 1.800*0,30
        Assert.Equal(7_280, result.Utilization.Bps); // rho ~ 72,8% (Sec 17.6.5)
        Assert.Equal(0, result.Overflow.Bps);          // Omega = 0
        Assert.Equal(0, result.DeliveryOrdersMissed);
        Assert.True(result.TotalCmLoss.IsZero,
            "Omega=0 => tai lap dung nguyen van 17.3.3, khong co CMLoss moi (Sec 17.6.5).");
    }

    // ---- Kich ban 3 (Sec 17.6.5 doan 3, "vi du mo rong"): Lau mo THEM giao hang, KHONG giam dine-in ----
    [Fact]
    public void HotPot_IncrementalDeliveryWithoutReducingDineIn_OmegaExceeds_AllDeliveryMissed_MatchesOracleCmLoss()
    {
        // DEC-091 (v0.9.3, Sec 17.6.4/17.6.5, C-50): CMLoss cho don mat vi CapacityOverflow PHAI dung
        // CM_delivery THUONG (51.537,5d) -- KHONG dung CM_delivery^eff (25.356,9d). Don CapacityOverflow
        // CHUA TUNG duoc che bien (chua DequeueNext, chua ton c_ing/c_pack), nen ap them r_cancel,del
        // (he so danh cho rui ro huy SAU KHI da che bien) la chiet khau 1 rui ro chua he xay ra, tu mau
        // thuan dinh nghia va lam dem thieu (double-discount) ton that that.
        var cmDelivery = _marginCalculator.ComputeContributionMargin(MarginBasedCalculatorTests.HotPotInputs(), OrderChannel.Delivery);
        Assert.Equal(Money.Of(51_537, CurrencyCode.VND), cmDelivery); // doi chieu lai gia tri da co o MarginBasedCalculatorTests

        var result = _sut.Calculate(
            FnbFormat.HotPot,
            baselineDineInOrders: BaselineDineInOrdersFullScale,
            volume: new KitchenOrderVolume(DineInOrders: 4_500, TakeawayOrders: 0, DeliveryOrders: 1_800),
            contributionMarginTakeaway: Money.Zero(CurrencyCode.VND),
            contributionMarginDelivery: cmDelivery);

        Assert.True(result.IsApplicable);
        Assert.Equal(4_500, result.CapacityMax);
        Assert.Equal(6_300, result.CapacityDemand); // 4.500*1,00 + 1.800*1,00
        Assert.Equal(14_000, result.Utilization.Bps); // rho = 140%
        Assert.Equal(4_000, result.Overflow.Bps);      // Omega = 0,40 (Sec 17.6.5)

        // Dine-in chiem du 4.500 = CapacityMax -- khong con khe ho -> TOAN BO 1.800 don delivery mat.
        Assert.Equal(0, result.DineInOrdersMissed);
        Assert.Equal(0, result.TakeawayOrdersMissed);
        Assert.Equal(1_800, result.DeliveryOrdersMissed);

        // Oracle Sec 17.6.5 (v0.9.3, DEC-091/C-50): CMLoss = 1.800 x 51.537,5d (so THAP PHAN goc, truoc
        // khi lam tron Money) = 92.767.500d. Gia tri Money tinh ra o day dung 51.537d (DA LAM TRON, xem
        // assert tren) x 1.800 = 92.766.600d -- lech 900d (<= ~0,5d/don x 1.800 don) THUAN TUY do lam
        // tron Money (DEC-090), KHONG phai sai cong thuc -- dung "sai lech chi do lam tron long/Money"
        // theo dung yeu cau ban giao.
        long expectedOracle = 92_767_500;
        long actual = result.DeliveryCmLoss.MinorUnits;
        Assert.Equal(92_766_600, actual);
        Assert.True(Math.Abs(expectedOracle - actual) <= 1_800,
            $"CMLoss ({actual}d) lech qua xa oracle ({expectedOracle}d) -- vuot qua dung sai lam tron toi da ky vong (~1d/don x 1.800 don).");

        Assert.Equal(result.DeliveryCmLoss, result.TotalCmLoss); // takeaway/dinein khong mat gi trong kich ban nay
    }

    // ---- BUG-006 (UAT Conditional Pass, muc 4): Omega > 0 nhung TotalCmLoss = 0 khi CHINH dine-in tu
    // than da vuot CapacityMax, khong co Takeaway/Delivery nao de "mat" -- xac nhan bang code (oracle)
    // cho dieu kien hien thi canh bao [VUOT CONG SUAT BEP] trong Program.cs PHAI kiem tra CA Omega>0
    // VA TotalCmLoss>0, khong chi rieng Omega>0 (tranh hien thi gay hieu lam "co ton that" khi thuc te
    // mat 0 dong).
    [Fact]
    public void HotPot_DineInAloneExceedsCapacity_OmegaPositive_ButTotalCmLossIsZero_NoChannelActuallyMissed()
    {
        var cmDelivery = _marginCalculator.ComputeContributionMargin(MarginBasedCalculatorTests.HotPotInputs(), OrderChannel.Delivery);

        // BaselineDineInOrders=10 => CapacityMax=10 (U_base Lau = 100%). Chi co 15 don Dine-in, KHONG
        // co Takeaway/Delivery nao -- dine-in tu vuot cong suat (150%) nhung LUON duoc phuc vu du theo
        // DineInPriority (Sec 17.6.4), nen khong kenh nao bi "mat" that.
        var result = _sut.Calculate(
            FnbFormat.HotPot,
            baselineDineInOrders: 10,
            volume: new KitchenOrderVolume(DineInOrders: 15, TakeawayOrders: 0, DeliveryOrders: 0),
            contributionMarginTakeaway: Money.Zero(CurrencyCode.VND),
            contributionMarginDelivery: cmDelivery);

        Assert.True(result.IsApplicable);
        Assert.Equal(10, result.CapacityMax);
        Assert.Equal(15, result.CapacityDemand);
        Assert.True(result.Overflow.Bps > 0, "Omega phai > 0 (150% cong suat) de tai hien dung kich ban BUG-006.");
        Assert.Equal(0, result.DineInOrdersMissed);
        Assert.Equal(0, result.TakeawayOrdersMissed);
        Assert.Equal(0, result.DeliveryOrdersMissed);
        Assert.True(result.TotalCmLoss.IsZero,
            "Khong kenh nao bi mat don that (chi dine-in tu vuot, da duoc uu tien phuc vu du) => CMLoss PHAI = 0 " +
            "du Omega > 0 -- day chinh la dieu kien Program.cs phai kiem tra them (BUG-006) truoc khi in canh bao.");
    }

    [Fact]
    public void Freeform_SkipsKitchenCapacityContentionEntirely_NotApplicable()
    {
        var result = _sut.Calculate(
            FnbFormat.Freeform,
            baselineDineInOrders: BaselineDineInOrdersFullScale,
            volume: new KitchenOrderVolume(DineInOrders: 1_000, TakeawayOrders: 100, DeliveryOrders: 900),
            contributionMarginTakeaway: Money.Zero(CurrencyCode.VND),
            contributionMarginDelivery: Money.Zero(CurrencyCode.VND));

        Assert.False(result.IsApplicable);
        Assert.Equal(0, result.CapacityDemand);
        Assert.Equal(0, result.CapacityMax);
        Assert.Equal(0, result.Overflow.Bps);
        Assert.True(result.TotalCmLoss.IsZero);
    }
}
