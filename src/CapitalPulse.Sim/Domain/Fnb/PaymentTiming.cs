namespace CapitalPulse.Sim.Domain.Fnb;

/// <summary>
/// Thoi diem thanh toan theo <see cref="FnbFormat"/> (01_economic_model_spec.md Sec 18.3.1, 18.8.5; 06_doi_chieu O-6; 04 Sec 20.13 VS1.3):
/// <c>AtPickup</c> = goi-tra-tai-quay, tra ngay khi nhan mon (Ca phe, An vat, Pho, Freeform); <c>AfterDwell</c> = tra SAU bua an (Lau, Com).
/// So Ledger CHI ghi o <c>PaymentCompleted</c> (khong doi). Gia tri do Economist chot (O-6 xac nhan, chu du an con xac nhan).
/// </summary>
public enum PaymentTiming : byte
{
    AtPickup = 0,
    AfterDwell = 1,
}

/// <summary>
/// Bo cuc quay-bep (01_economic_model_spec.md Sec 18.9.3, v0.10.3; 04 Sec 20.5/20.13): <c>Combined</c> = 1 server (nhan vien kiem nhiem) GIU khach end-to-end tu luc bat dau goi mon toi luc
/// giao &amp; thu tien (VS1 fixture, <c>t_prep = t_ord + t_make + t_pay = 2,5 phut</c>; <c>PrepStarted</c> = nhan khach + <c>t_ord</c>); <c>Split</c> = <c>OrderStation</c> (t_ord) va bep tach roi (t_make).
/// </summary>
public enum StationLayout : byte
{
    Combined = 0,
    Split = 1,
}
