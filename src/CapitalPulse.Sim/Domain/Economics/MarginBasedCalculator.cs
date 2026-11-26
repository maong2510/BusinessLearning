using CapitalPulse.Sim.Domain.Catalog;
using CapitalPulse.Sim.Domain.Ordering;
using CapitalPulse.Sim.Domain.Primitives;

namespace CapitalPulse.Sim.Domain.Economics;

/// <summary>
/// F&amp;B/Retail/Ecommerce (DEC-072). Phan tinh CM theo <see cref="OrderChannel"/> hien thuc hoa
/// dung cong thuc 01_economic_model_spec.md Sec 17.2, giu nguyen THU TU cac phep tru nhu cong thuc
/// goc de de doi chieu tung buoc voi vi du so Sec 17.3.
///
/// [Clean Architecture, Sec 19 DEC-091] Day la DOMAIN SERVICE thuan (stateless, khong dieu phoi
/// repository/port nao, chi phep tinh tren Value Object co san: Money/Rate/ChannelCmInputs) --
/// vi vay o Domain/Economics, KHONG o Application, du no duoc Application (LedgerSystem) GOI LAI
/// nhu nguon su thuc duy nhat cho CM (khong viet lai cong thuc o Application).
///
/// Lam tron: moi so hang nhan voi 1 Rate (alpha_plat*p, mu_pay*eta_cashless*p, psi*c_ing,
/// sigma_merchant*Fee_ship) duoc lam tron DOC LAP bang Rounding.HalfAwayFromZero NGAY SAU KHI
/// tinh, roi moi tru vao CM. Day la phuong an (A) trong DEC-090 (01_economic_model_spec.md Sec
/// 17.2) -- CHOT CHINH THUC boi Chuyen gia Kinh te (ly do: moi so hang tuong ung 1 dong ledger
/// rieng khi LedgerSystem ghi so, phai la so nguyen VND de V-05 Sum Dr = Sum Cr khong bi vi pham;
/// khac voi vi du minh hoa thap phan trong tai lieu kinh te vi VND la don vi khong co phan thap
/// phan trong production -- Money la long nguyen, Sec 0 D-03). Ket qua lam tron co the lech vai
/// dong (toi da ~1-2 VND moi don) so voi so thap phan minh hoa trong tai lieu -- DEC-090 xac nhan
/// day KHONG phai loi, khong anh huong bai hoc kinh te. Cac unit test doi chieu gia tri DA LAM
/// TRON, khong phai so thap phan goc, va ghi ro ca hai trong comment test.
/// </summary>
public sealed class MarginBasedCalculator : IEconomicProfileCalculator
{
    public EconomicProfileType ProfileType => EconomicProfileType.MarginBased;

    /// <summary>mu_pay*eta_cashless*p duoc tinh theo 2 buoc (eta_cashless ap dung cho p truoc, roi
    /// mu_pay ap dung cho ket qua) de tranh phai bieu dien ty le ghep co phan thap phan cua bps (vi
    /// du 1,3% x 55% = 0,715% = 71,5 bps -- KHONG phai so nguyen bps). Ap dung lan luot 2 Rate
    /// nguyen bps (vd 5.500 bps roi 130 bps) cho ket qua giong het ve toan hoc, nhung giu duoc moi
    /// buoc trung gian la Rate bps nguyen hop le.</summary>
    public Money ComputeContributionMargin(ChannelCmInputs input, OrderChannel channel)
    {
        Money packaging = channel switch
        {
            OrderChannel.DineIn => input.PackagingCostDineIn,
            OrderChannel.Takeaway => input.PackagingCostTakeaway,
            OrderChannel.Delivery => input.PackagingCostDelivery,
            _ => throw new ArgumentOutOfRangeException(nameof(channel), channel, "OrderChannel khong hop le"),
        };

        Money result = input.Price - input.IngredientCost - packaging;

        if (channel == OrderChannel.Delivery)
        {
            Money platformCommission = input.PlatformCommissionRate.ApplyTo(input.Price, Rounding.HalfAwayFromZero);
            result -= platformCommission;
        }

        Money cashlessPortion = input.CashlessShareRate.ApplyTo(input.Price, Rounding.HalfAwayFromZero);
        Money paymentFee = input.PaymentFeeRate.ApplyTo(cashlessPortion, Rounding.HalfAwayFromZero);
        result -= paymentFee;

        Money waste = input.WasteRate.ApplyTo(input.IngredientCost, Rounding.HalfAwayFromZero);
        result -= waste;

        result -= input.OrderBonus;

        if (channel == OrderChannel.Delivery)
        {
            Money merchantShipShare = input.MerchantShipShareRate.ApplyTo(input.ShippingFeePerOrder, Rounding.HalfAwayFromZero);
            result -= merchantShipShare;
        }

        return result;
    }

    /// <summary>CM_delivery^eff = (1 - r_cancel,del) x CM_delivery - r_cancel,del x (c_ing + c_pack,delivery)
    /// (Sec 17.2). Chi co nghia cho channel Delivery -- goi <see cref="ComputeContributionMargin"/>
    /// voi channel=Delivery truoc de co CM_delivery dau vao.</summary>
    public Money ComputeDeliveryEffectiveContributionMargin(ChannelCmInputs input)
    {
        Money cmDelivery = ComputeContributionMargin(input, OrderChannel.Delivery);

        Money kept = input.DeliveryCancellationRate.Complement().ApplyTo(cmDelivery, Rounding.HalfAwayFromZero);
        Money lostCost = input.DeliveryCancellationRate.ApplyTo(
            input.IngredientCost + input.PackagingCostDelivery, Rounding.HalfAwayFromZero);

        return kept - lostCost;
    }
}
