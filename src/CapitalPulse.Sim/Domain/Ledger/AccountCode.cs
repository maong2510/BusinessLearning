namespace CapitalPulse.Sim.Domain.Ledger;

/// <summary>
/// Tap con cua Chart of Accounts day du (04_technical_architecture_spec.md Sec 6.1, ~30 tai khoan
/// theo khung Thong tu 200/VAS) -- CHI liet ke cac tai khoan can cho PHAM VI lan nay: ghi so 1 don
/// ban F&amp;B theo kenh (Application/Ledger/LedgerSystem.PostFnbSale). Ma so (vi du Cash=1111) giu
/// DUNG theo bang goc Sec 6.1 de khi mo rong day du sau nay khong phai doi ma, chi them gia tri enum.
///
/// [GIA DINH — Tech Lead them MOI, CHUA co trong Chart of Accounts chinh thuc Sec 6.1]:
/// <see cref="PaymentProcessingFee"/> va <see cref="ShippingExpenseMerchant"/> KHONG co trong bang
/// goc cua Economist/BA -- cong thuc CM Sec 17.2 co 2 so hang nay (mu_pay*eta_cashless*p va
/// sigma_merchant*Fee_ship) nhung Sec 6.1 chua gan AccountCode rieng cho chung. Tech Lead tam gan
/// ma so lien tiep sau ChannelCommission (6412) de khong dung ma da dung — 6413/6414 — CAN
/// Chuyen gia Kinh te/ke toan xac nhan lai ten + ma so chinh thuc truoc khi dua vao production thuc
/// (Postgres CHECK constraint, bao cao thue...). Khong co gia dinh nay, LedgerSystem khong the ghi
/// day du 2 so hang nay thanh dong so rieng va bai kiem tra "CM tu ledger = CM tu
/// MarginBasedCalculator" (yeu cau ban giao) se khong khop tuyet doi voi vi du Sec 17.3 (dinh dang
/// co PaymentFeeRate/MerchantShipShareRate > 0).
/// </summary>
public enum AccountCode
{
    // ===== TAI SAN (Asset) =====
    Cash               = 1111, // Tien mat tai ket -- dung cho DineIn/Takeaway (thu ngay)
    BankDeposit        = 1121, // Tien gui ngan hang
    ArAppDelivery      = 1311, // Phai thu -- ung dung giao hang (Delivery, thu sau ky doi soat)
    InventoryRaw       = 1561, // Nguyen lieu ton kho
    InventoryPackaging = 1562, // Bao bi

    // ===== DOANH THU (Revenue) — normal side: Credit =====
    RevenueDineIn      = 5111, // Doanh thu tai quan
    RevenueTakeaway    = 5112, // Doanh thu mang di
    RevenueAppDelivery = 5113, // Doanh thu kenh App
    SalesDiscount      = 5211, // Giam gia hang ban (contra-revenue) -- tai dung cho bonus_order

    // ===== CHI PHI (Expense) — normal side: Debit =====
    Cogs                    = 6321, // Gia von hang ban (c_ing)
    PackagingExpense        = 6322, // Chi phi bao bi (c_pack,ch)
    SpoilageExpense         = 6323, // Hao hut/hu hong (psi x c_ing)
    ChannelCommission       = 6412, // Hoa hong App (alpha_plat x p) -- bien phi, vao CM
    PaymentProcessingFee    = 6413, // [GIA DINH, xem XML doc tren] Phi quet the (mu_pay x eta_cashless x p)
    ShippingExpenseMerchant = 6414, // [GIA DINH, xem XML doc tren] Phan phi ship quan chiu (sigma_merchant x Fee_ship)
}
