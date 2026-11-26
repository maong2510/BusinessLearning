using CapitalPulse.Sim.Domain.Primitives;

namespace CapitalPulse.Sim.Domain.Economics;

/// <summary>
/// Tham so dau vao cho cong thuc CM_ch theo kenh (01_economic_model_spec.md Sec 17.2). Ten truong
/// bam theo dung ky hieu trong cong thuc goc de de doi chieu:
///
/// CM_ch = p - c_ing - c_pack,ch - 1[delivery]*alpha_plat*p - mu_pay*eta_cashless*p - psi*c_ing
///         - bonus_order - 1[delivery]*sigma_merchant*Fee_ship
///
/// Tat ca Money phai CUNG mot CurrencyCode (khong tu quy doi o day -- neu khac currency, Money
/// operator se nem MoneyCurrencyMismatchException, dung theo dung nguyen tac D-03/Sec 14.1).
/// </summary>
public sealed record ChannelCmInputs(
    Money Price,                        // p
    Money IngredientCost,               // c_ing
    Money PackagingCostDineIn,          // c_pack,dinein -- mac dinh Money.Zero theo Sec 17.2 (bat/dia dung lai)
    Money PackagingCostTakeaway,        // c_pack,takeaway
    Money PackagingCostDelivery,        // c_pack,delivery
    Rate PlatformCommissionRate,        // alpha_plat -- chi ap dung channel=Delivery
    Rate CashlessShareRate,             // eta_cashless
    Rate PaymentFeeRate,                // mu_pay
    Rate WasteRate,                     // psi
    Money OrderBonus,                   // bonus_order -- mac dinh Money.Zero neu khong co khuyen mai
    Money ShippingFeePerOrder,          // Fee_ship -- chi ap dung channel=Delivery
    Rate MerchantShipShareRate,         // sigma_merchant -- chi ap dung channel=Delivery
    Rate DeliveryCancellationRate);     // r_cancel,del -- chi dung cho ComputeDeliveryEffectiveContributionMargin
