using System.Numerics;

namespace CapitalPulse.Sim.Tests.Support;

/// <summary>
/// THAM CHIEU DOC LAP cho bang <c>FixedMath</c> (VS1.1, 04 Sec 20.4/20.13): e^x va ln(k) bang <see cref="BigInteger"/>
/// co dinh-diem 2^220 (chuoi Taylor / atanh, hoi tu den het hang), KHONG dung <c>Math.*</c>/double. Cung la CONG CU SINH
/// OFFLINE cua bang commit trong repo (xem FixedMathTableGeneratorTests). Chi thuoc project test -- khong vao Sim.
/// </summary>
internal static class BigReference
{
    public const int PrecBits = 220;
    public static readonly BigInteger S = BigInteger.One << PrecBits;

    /// <summary>e^(num/den) * S (lam tron xuong o tung phep chia; sai so ~ 2^-200).</summary>
    public static BigInteger ExpScaled(BigInteger num, BigInteger den)
    {
        bool negative = num.Sign < 0;
        BigInteger x = BigInteger.Abs(num) * S / den;
        BigInteger term = S, sum = S;
        for (int k = 1; !term.IsZero; k++)
        {
            term = term * x / (S * k);
            sum += term;
        }
        return negative ? (S * S) / sum : sum;
    }

    /// <summary>round(scaled / S * 2^bits), lam tron nua len.</summary>
    public static BigInteger RoundToBits(BigInteger scaled, int bits) => ((scaled << bits) + (S >> 1)) >> PrecBits;

    /// <summary>round(e^(num/den) * 2^bits).</summary>
    public static BigInteger ExpRounded(BigInteger num, BigInteger den, int bits) => RoundToBits(ExpScaled(num, den), bits);

    private static BigInteger AtanhScaled(BigInteger z)
    {
        BigInteger z2 = z * z / S;
        BigInteger term = z, sum = BigInteger.Zero;
        for (int j = 0; !term.IsZero; j++)
        {
            sum += term / (2 * j + 1);
            term = term * z2 / S;
        }
        return sum;
    }

    public static readonly BigInteger Ln2Scaled = 2 * AtanhScaled(S / 3);

    /// <summary>ln(k) * S, k &gt;= 1.</summary>
    public static BigInteger LnScaled(int k)
    {
        if (k < 1) throw new ArgumentOutOfRangeException(nameof(k));
        int e = 31 - System.Numerics.BitOperations.LeadingZeroCount((uint)k); // floor(log2 k)
        BigInteger pow = BigInteger.One << e;
        BigInteger z = (k - pow) * S / (k + pow);
        return e * Ln2Scaled + 2 * AtanhScaled(z);
    }

    /// <summary>H(q) = q - q ln q (nguyen ham cua -ln q), q = kq/1024; H(0) = 0. Tra * S.</summary>
    private static BigInteger HScaled(int kq)
    {
        if (kq == 0) return BigInteger.Zero;
        BigInteger q = (BigInteger)kq * S / 1024;
        BigInteger lnq = LnScaled(kq) - 10 * Ln2Scaled;
        return q - q * lnq / S;
    }

    /// <summary>
    /// Gia tri Q16 cua bucket i (0..1023) cua quantile Exp(1): TRUNG BINH co dieu kien cua -ln(1-p) tren p in [i/1024, (i+1)/1024]
    /// = 1024 * (H(1-a) - H(1-b)) voi H(q) = q - q ln q  =>  ky vong cua phan phoi roi rac = 1 (chinh xac, truoc lam tron Q16).
    /// </summary>
    public static BigInteger ExpQuantileBucketQ16(int i)
    {
        BigInteger ha = HScaled(1024 - i);
        BigInteger hb = HScaled(1023 - i);
        BigInteger valueScaled = 1024 * (ha - hb);
        return RoundToBits(valueScaled, 16);
    }
}
