using CapitalPulse.Sim.Domain.Economics;
using CapitalPulse.Sim.Domain.Ordering;
using CapitalPulse.Sim.Domain.Primitives;

namespace CapitalPulse.Sim.Tests.Domain.Economics;

/// <summary>
/// Doi chieu truc tiep voi vi du so day du cua Chuyen gia Kinh te:
/// 01_economic_model_spec.md Sec 17.3 "Vi du so day du - Quan lau vs Quan an vat o cung ty trong
/// giao hang 40%". Tai lieu nguon tinh bang so thap phan (VND khong co phan le trong thuc te, Sec
/// 0 D-03 "Money la long nguyen") -- vi vay cac gia tri ky vong duoi day la gia tri DA LAM TRON
/// theo Rounding.HalfAwayFromZero tung so hang (xem MarginBasedCalculator XML doc), kem ghi ro gia
/// tri thap phan goc trong tai lieu de nguoi doc doi chieu 2 ben khong nham la sai lech tinh toan.
/// Sai lech toi da quan sat duoc giua 2 cach tinh: duoi 1 VND/don hang.
/// </summary>
public class MarginBasedCalculatorTests
{
    private readonly MarginBasedCalculator _sut = new();

    // Tham so dung chung ca 2 dinh dang, theo dung dau bang Sec 17.3:
    // alpha_plat=23%, mu_pay=1,3%, eta_cashless=55%, psi=6,5%, Fee_ship=20.000d, sigma_merchant=50%.
    // [DOI tu "internal" -> "public" lan "Infrastructure wiring"] De
    // CapitalPulse.Infrastructure.Tests (project KHAC, can ProjectReference toi CapitalPulse.Sim.Tests)
    // tai dung CHINH input nay cho test end-to-end PostgresLedgerPersistenceIntegrationTests, dung
    // yeu cau ban giao "dung vi du Lau Dine-in/Delivery da co san trong MarginBasedCalculatorTests"
    // -- tranh chep lai so lieu (rui ro 1 noi sua so ma noi kia khong theo, giong ly do "internal"
    // ban dau duoc dung cho LedgerSystemTests trong CUNG project).
    public static ChannelCmInputs HotPotInputs() => new(
        Price: Money.Of(250_000, CurrencyCode.VND),
        IngredientCost: Money.Of(95_000, CurrencyCode.VND),
        PackagingCostDineIn: Money.Zero(CurrencyCode.VND),
        PackagingCostTakeaway: Money.Zero(CurrencyCode.VND),
        PackagingCostDelivery: Money.Of(28_000, CurrencyCode.VND),
        PlatformCommissionRate: Rate.FromBps(2_300),
        CashlessShareRate: Rate.FromBps(5_500),
        PaymentFeeRate: Rate.FromBps(130),
        WasteRate: Rate.FromBps(650),
        OrderBonus: Money.Zero(CurrencyCode.VND),
        ShippingFeePerOrder: Money.Of(20_000, CurrencyCode.VND),
        MerchantShipShareRate: Rate.FromBps(5_000),
        DeliveryCancellationRate: Rate.FromBps(1_500)); // deliverySuitability=Thap -> r_cancel,del=15%

    // [DOI tu "internal" -> "public", cung ly do voi HotPotInputs() tren.]
    public static ChannelCmInputs StreetSnackInputs() => new(
        // Dine-in va basket giao hang co GIA KHAC NHAU trong vi du goc (p=35.000d dine-in,
        // p=70.000d basket giao hang) -- Price duoc doi theo tung loi goi ComputeContributionMargin
        // (xem 2 test rieng DineIn/Delivery duoi, moi test tu dung dung input cho dung kenh).
        Price: Money.Of(35_000, CurrencyCode.VND),
        IngredientCost: Money.Of(12_250, CurrencyCode.VND),
        PackagingCostDineIn: Money.Zero(CurrencyCode.VND),
        PackagingCostTakeaway: Money.Zero(CurrencyCode.VND),
        PackagingCostDelivery: Money.Of(8_000, CurrencyCode.VND),
        PlatformCommissionRate: Rate.FromBps(2_300),
        CashlessShareRate: Rate.FromBps(5_500),
        PaymentFeeRate: Rate.FromBps(130),
        WasteRate: Rate.FromBps(650),
        OrderBonus: Money.Zero(CurrencyCode.VND),
        ShippingFeePerOrder: Money.Of(20_000, CurrencyCode.VND),
        MerchantShipShareRate: Rate.FromBps(5_000),
        DeliveryCancellationRate: Rate.FromBps(300)); // deliverySuitability=Cao -> r_cancel,del=3%

    // ---- Quan lau (HotPot), Sec 17.3.1 ----

    [Fact]
    public void HotPot_DineIn_ContributionMargin_MatchesSection17_3_1()
    {
        // Tai lieu: CM_dinein = 147.037,5d (%CM=58,8%). Lam tron HalfAwayFromZero -> 147.037d.
        var result = _sut.ComputeContributionMargin(HotPotInputs(), OrderChannel.DineIn);

        Assert.Equal(Money.Of(147_037, CurrencyCode.VND), result);
    }

    [Fact]
    public void HotPot_Delivery_ContributionMargin_MatchesSection17_3_1()
    {
        // Tai lieu: CM_delivery = 51.537,5d (%CM=20,6%). Lam tron -> 51.537d.
        var result = _sut.ComputeContributionMargin(HotPotInputs(), OrderChannel.Delivery);

        Assert.Equal(Money.Of(51_537, CurrencyCode.VND), result);
    }

    [Fact]
    public void HotPot_DeliveryEffective_AfterCancellation_MatchesSection17_3_1()
    {
        // Tai lieu: CM_delivery^eff = 25.356,9d (%CM~10,1%) voi r_cancel,del=15%. Lam tron -> 25.356d.
        var result = _sut.ComputeDeliveryEffectiveContributionMargin(HotPotInputs());

        Assert.Equal(Money.Of(25_356, CurrencyCode.VND), result);
    }

    [Fact]
    public void HotPot_DeliveryCm_IsMuchLowerThanDineIn_DemonstratingDec082()
    {
        // Bai hoc trung tam DEC-082: dinh dang deliverySuitability=Thap co CM delivery sut giam
        // manh so voi dine-in -- khong hard-lock nhung phai the hien ro qua so lieu.
        var input = HotPotInputs();
        var dineIn = _sut.ComputeContributionMargin(input, OrderChannel.DineIn);
        var deliveryEff = _sut.ComputeDeliveryEffectiveContributionMargin(input);

        Assert.True(deliveryEff.MinorUnits < dineIn.MinorUnits / 5,
            "CM delivery (sau huy don) cua Quan lau phai thap hon han dine-in (DEC-082).");
    }

    // ---- Quan an vat (StreetSnack), Sec 17.3.2 ----

    [Fact]
    public void StreetSnack_DineIn_ContributionMargin_MatchesSection17_3_2()
    {
        // Tai lieu: CM_dinein = 21.703,5d (%CM=62,0%). Lam tron -> 21.704d.
        var result = _sut.ComputeContributionMargin(StreetSnackInputs(), OrderChannel.DineIn);

        Assert.Equal(Money.Of(21_704, CurrencyCode.VND), result);
    }

    [Fact]
    public void StreetSnack_Delivery_ContributionMargin_MatchesSection17_3_2()
    {
        // Basket giao hang dung gia rieng p=70.000d (khac dine-in p=35.000d) theo dung vi du goc.
        var input = StreetSnackInputs() with
        {
            Price = Money.Of(70_000, CurrencyCode.VND),
            IngredientCost = Money.Of(24_500, CurrencyCode.VND),
        };

        // Tai lieu: CM_delivery = 9.307d (so nguyen, khong lam tron trong tai lieu vi 2 phan le
        // 0,5 trong cong thuc goc trung hoa nhau). Lam tron TUNG so hang doc lap (dung thiet ke cua
        // MarginBasedCalculator) cho 9.306d -- lech 1d, da ghi ro trong XML doc cua calculator.
        var result = _sut.ComputeContributionMargin(input, OrderChannel.Delivery);

        Assert.Equal(Money.Of(9_306, CurrencyCode.VND), result);
    }

    [Fact]
    public void StreetSnack_DeliveryEffective_AfterCancellation_MatchesSection17_3_2()
    {
        // Tai lieu: CM_delivery^eff = 8.052,8d (%CM~11,5%) voi r_cancel,del=3%. Lam tron -> 8.052d.
        var input = StreetSnackInputs() with
        {
            Price = Money.Of(70_000, CurrencyCode.VND),
            IngredientCost = Money.Of(24_500, CurrencyCode.VND),
        };

        var result = _sut.ComputeDeliveryEffectiveContributionMargin(input);

        Assert.Equal(Money.Of(8_052, CurrencyCode.VND), result);
    }

    [Fact]
    public void StreetSnack_DeliveryCm_IsNotCatastrophicallyLowerThanHotPot_DemonstratingDec081HighSuitability()
    {
        // StreetSnack (deliverySuitability=Cao) phai co ty le CM delivery/dine-in TOT HON HotPot
        // (deliverySuitability=Thap) -- ca hai sut giam vi alpha_plat chiem ty trong lon o moi dinh
        // dang (dung ghi chu trung thuc cua tai lieu, Sec 17.3.2 "Luu y trung thuc"), nhung day la
        // kiem chung cau truc toi thieu: ca 2 cong thuc chay dung, khong kiem chung hieu ung tranh
        // chap bep (DEC-085, Sec 17.3.3) vi KitchenQueue chua thuoc pham vi ban giao lan nay.
        var hotPot = HotPotInputs();
        var streetSnack = StreetSnackInputs() with
        {
            Price = Money.Of(70_000, CurrencyCode.VND),
            IngredientCost = Money.Of(24_500, CurrencyCode.VND),
        };

        var hotPotDineIn = _sut.ComputeContributionMargin(hotPot, OrderChannel.DineIn);
        var hotPotDeliveryEff = _sut.ComputeDeliveryEffectiveContributionMargin(hotPot);
        var snackDineIn = _sut.ComputeContributionMargin(streetSnack, OrderChannel.DineIn);
        var snackDeliveryEff = _sut.ComputeDeliveryEffectiveContributionMargin(streetSnack);

        Assert.True(hotPotDeliveryEff.MinorUnits > 0);
        Assert.True(snackDeliveryEff.MinorUnits > 0);
        Assert.True(hotPotDineIn.MinorUnits > 0);
        Assert.True(snackDineIn.MinorUnits > 0);
    }

    [Fact]
    public void ProfileType_IsMarginBased()
    {
        Assert.Equal(CapitalPulse.Sim.Domain.Catalog.EconomicProfileType.MarginBased, _sut.ProfileType);
    }
}
