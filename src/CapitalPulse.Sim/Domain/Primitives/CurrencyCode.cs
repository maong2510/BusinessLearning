namespace CapitalPulse.Sim.Domain.Primitives;

/// <summary>
/// 6 dong tien duoc chon theo Scope Change Brief #02 (docs/phase1/00b_brief_da_tien_te.md,
/// DEC-020..DEC-027) va xac nhan lai o docs/00_dieu_le_doi_ngu.md Muc 6. Gia tri enum theo dung
/// 04_technical_architecture_spec.md Sec 14.1 (CurrencyCode). Them tien te moi = them 1 gia tri +
/// 1 dong trong CurrencyMeta.Table, KHONG doi kieu Money (xem Sec 14.6/14.8 cua spec).
/// </summary>
public enum CurrencyCode : byte
{
    VND = 0,
    USD = 1,
    CNY = 2,
    JPY = 3,
    KRW = 4,
    EUR = 5,
}
