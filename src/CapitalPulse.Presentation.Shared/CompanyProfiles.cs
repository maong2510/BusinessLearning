using CapitalPulse.Sim.Domain.Economics;
using CapitalPulse.Sim.Domain.Fnb;
using CapitalPulse.Sim.Domain.Ordering;
using CapitalPulse.Sim.Domain.Primitives;

namespace CapitalPulse.Presentation.Shared;

/// <summary>
/// 2 cong ty demo co san (KHONG cho nguoi dung tao cong ty moi/chinh sua tham so o pham vi demo nay)
/// -- minh hoa DUNG bai hoc trung tam DEC-082/Brief #07 Sec 17.3: Quan lau (`deliverySuitability=Thap`)
/// vs Quan an vat (`deliverySuitability=Cao`) cung bi day ty trong giao hang len cao.
///
/// <para><b>[CHUYEN TU CapitalPulse.Demo, Brief #08/DEC-101 bo sung]</b> Truoc day class nay la
/// <c>internal</c> trong <c>CapitalPulse.Demo</c> -- chuyen sang project PRESENTATION DUNG CHUNG
/// (<c>CapitalPulse.Presentation.Shared</c>) va cong khai (<c>public</c>) de CA
/// <c>CapitalPulse.Demo</c> (console) VA <c>CapitalPulse.Gateway</c> (ASP.NET Core API cho web client)
/// dung CHUNG 1 nguon cau hinh cong ty demo, tranh 2 ban sao so lieu de lech nhau. KHONG doi 1 don vi
/// so lieu nao khi di chuyen.</para>
///
/// <para><b>KHONG viet lai cong thuc kinh te</b> -- cac gia tri duoi day la DU LIEU DAU VAO
/// (gia/ty le/chi phi), lay LAI CHINH XAC tu vi du so da cong bo chinh thuc o
/// <c>01_economic_model_spec.md</c> Sec 17.3.1 (Quan lau)/Sec 17.3.2 (Quan an vat), TRUNG VOI
/// <c>MarginBasedCalculatorTests.HotPotInputs()</c>/<c>StreetSnackInputs()</c> cua
/// <c>CapitalPulse.Sim.Tests</c>. Moi phep TINH CM van hoan toan do
/// <see cref="MarginBasedCalculator"/> (qua <c>LedgerSystem.PostFnbSale</c>) thuc hien -- lop nay chi
/// cung cap input.</para>
/// </summary>
public static class CompanyProfiles
{
    /// <summary>CompanyId co dinh cho demo -- khoang rieng (920_0xx), KHAC khoang &gt;=900_000/910_000
    /// ma 2 bo integration test (<c>PostgresLedgerPersistenceIntegrationTests</c>/
    /// <c>LedgerOutboxFlushPostgresIntegrationTests</c>) da dung, tranh trung du lieu khi demo/gateway
    /// va test chay tren CUNG 1 Postgres dev. CompanyId CO DINH (khong random/tu tang) vi ca Demo va
    /// Gateway deu CO Y cho du lieu TON TAI XUYEN SUOT nhieu lan chay de nguoi dung thay XU HUONG qua
    /// nhieu phien, khac voi integration test (luon don dep sach sau moi test).</summary>
    public const int HotPotCompanyId = 920_001;
    public const int StreetSnackCompanyId = 920_002;

    /// <summary>BaselineDineInOrders_f (01_economic_model_spec.md Sec 17.6.3, dung cho
    /// <c>KitchenCapacityCalculator</c>) -- SO VOI vi du kiem chung chinh thuc cua Chuyen gia Kinh te
    /// (BaselineDineInOrders=4.500 luot/THANG o quy mo Muc 4.4), gia tri 20 duoi day la [GIA DINH]
    /// RIENG cua Tech Lead, hieu chinh xuong QUY MO 1 NGAY DEMO -- **CAN Economist/BA xac nhan lai**
    /// truoc khi coi day la gia tri chot cho production (xem src/README.md muc "can Economist xac nhan
    /// lai").</summary>
    private const long BaselineDineInOrdersPerDemoDay = 20;

    public static readonly CompanyProfile HotPot = new(
        HotPotCompanyId, "Lau Ha Noi", FnbFormat.HotPot, BuildHotPotInputs, BaselineDineInOrdersPerDemoDay);

    public static readonly CompanyProfile StreetSnack = new(
        StreetSnackCompanyId, "An vat Ha Noi", FnbFormat.StreetSnack, BuildStreetSnackInputs, BaselineDineInOrdersPerDemoDay);

    public static readonly IReadOnlyList<CompanyProfile> All = [HotPot, StreetSnack];

    // ---- Quan lau -- 01_economic_model_spec.md Sec 17.3.1 (giong HotPotInputs() cua Sim.Tests) ----
    private static ChannelCmInputs BuildHotPotInputs(OrderChannel channel) => new(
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

    // ---- Quan an vat -- 01_economic_model_spec.md Sec 17.3.2 (giong StreetSnackInputs() cua Sim.Tests)
    // Basket giao hang dung GIA RIENG (p=70.000d, c_ing=24.500d) khac dine-in/takeaway (p=35.000d,
    // c_ing=12.250d) theo DUNG vi du goc -- xem comment trong MarginBasedCalculatorTests.cs.
    private static ChannelCmInputs BuildStreetSnackInputs(OrderChannel channel)
    {
        bool isDeliveryBasket = channel == OrderChannel.Delivery;
        return new ChannelCmInputs(
            Price: isDeliveryBasket ? Money.Of(70_000, CurrencyCode.VND) : Money.Of(35_000, CurrencyCode.VND),
            IngredientCost: isDeliveryBasket ? Money.Of(24_500, CurrencyCode.VND) : Money.Of(12_250, CurrencyCode.VND),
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
    }
}

/// <summary>1 ho so cong ty demo -- gom danh tinh + 1 ham xay dung <see cref="ChannelCmInputs"/> THEO
/// KENH (vi mot so dinh dang nhu Quan an vat dung gia/gia von khac nhau giua dine-in/takeaway va
/// basket giao hang, xem <see cref="CompanyProfiles.All"/>).</summary>
public sealed record CompanyProfile(
    int CompanyId,
    string DisplayName,
    FnbFormat Format,
    Func<OrderChannel, ChannelCmInputs> BuildInputs,
    long BaselineDineInOrdersPerDay);
