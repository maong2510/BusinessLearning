namespace CapitalPulse.Sim.Domain.Primitives;

/// <summary>
/// Ty le bieu dien bang basis point (bps), co so 10_000 = 100%. Dung long thay vi float/double
/// (D-03, khong dung so thuc cho logic kinh te). Vi du: 23% = 2_300 bps; 1,3% = 130 bps.
/// </summary>
public readonly record struct Rate(long Bps)
{
    public static readonly Rate Zero = new(0);
    public static readonly Rate OneHundredPercent = new(10_000);

    public static Rate FromBps(long bps) => new(bps);

    /// <summary>Rate phan con lai sau khi tru ty le nay khoi 100% -- dung cho cong thuc
    /// "(1 - r_cancel) x CM" o 01_economic_model_spec.md Sec 17.2.</summary>
    public Rate Complement() => new(10_000 - Bps);

    /// <summary>Ap dung ty le nay len mot so tien, lam tron theo <paramref name="mode"/>.
    /// Tuong duong Money.ApplyRate(Rate, Rounding) o 04_technical_architecture_spec.md Sec 14.1,
    /// viet duoi dang extension-style tren Rate de doc cong thuc kinh te de doi chieu hon:
    /// <c>input.PlatformCommissionRate.ApplyTo(price, Rounding.HalfAwayFromZero)</c>.</summary>
    public Money ApplyTo(Money amount, Rounding mode) => amount.ApplyRate(this, mode);

    public override string ToString() => $"{Bps / 100.0:0.##}%"; // chi dung hien thi debug, khong dung trong tinh toan
}
