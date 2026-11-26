namespace CapitalPulse.Sim.Domain.Ordering;

/// <summary>
/// Kenh phuc vu O MUC DON HANG (Scope Change Brief #07, DEC-083;
/// 04_technical_architecture_spec.md Sec 18.2 CUSTOMER_ORDER.channel). Khac voi
/// CHANNEL_CONTRACT.channel_id (doi tac/nen tang ban hang, da co trong Data Dictionary cua BA,
/// chua code o lan nay) -- day la truc TRUC GIAO, linh hoat theo tung don, khong khoa cung theo
/// cong ty (DEC-083).
/// </summary>
public enum OrderChannel : byte
{
    DineIn = 0,
    Takeaway = 1,
    Delivery = 2,
}
