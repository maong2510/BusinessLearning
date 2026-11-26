namespace CapitalPulse.Sim.Domain.Primitives;

/// <summary>
/// Chinh sach bo tron khi chia so nguyen (IntMath.MulDiv) -- bat buoc phai CHON RO RANG o moi
/// diem goi, khong co gia tri mac dinh ngam. Theo 04_technical_architecture_spec.md Sec 14.1
/// (Money.ApplyRate(Rate, Rounding)) va Sec 3 (KpiEngineSystem dung Rounding.Ceil cho BEP).
/// </summary>
public enum Rounding
{
    /// <summary>Luon lam tron VE 0 (chop phan le) -- it dung trong kinh te, chi khi can "khong bao
    /// gio vuot qua gia tri ly thuyet" theo huong giam.</summary>
    Floor,

    /// <summary>Luon lam tron LEN (xa 0 hon) -- dung cho cac nguong toi thieu (vi du so don can de
    /// hoa von BEP: khong duoc lam tron xuong vi se bao sai la da hoa von som hon thuc te).</summary>
    Ceil,

    /// <summary>Lam tron den gia tri gan nhat; o giua (.5) lam tron XA 0 -- dung cho hau het phep
    /// tinh tien (hoa hong, phi, CM theo kenh). Day la "round half up" cho so duong.</summary>
    HalfAwayFromZero,
}
