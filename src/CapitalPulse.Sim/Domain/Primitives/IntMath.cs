namespace CapitalPulse.Sim.Domain.Primitives;

/// <summary>
/// Toan hoc so nguyen thuan, KHONG dung float/double/decimal (D-03, 04_technical_architecture_spec.md
/// Sec 0 va Sec 3.4.2 "no float in Sim.Economics"). Dung System.Int128 lam vung tinh trung gian de
/// tranh overflow khi nhan truoc khi chia (gia tri tien VND co the toi ca nghin ty, nhan voi 10_000
/// bps truoc khi chia de khong mat do chinh xac).
/// </summary>
public static class IntMath
{
    /// <summary>Tinh (value * numerator) / denominator voi do chinh xac trung gian 128-bit, lam tron
    /// theo <paramref name="mode"/>. day la ham DUY NHAT dung de ap dung Rate/FxRate len Money trong
    /// toan bo Simulation Core -- khong tu viet phep nhan/chia o noi khac.</summary>
    public static long MulDiv(long value, long numerator, long denominator, Rounding mode)
    {
        if (denominator == 0)
            throw new DivideByZeroException("IntMath.MulDiv: denominator = 0");

        Int128 num = (Int128)value * numerator;
        Int128 den = denominator;

        // Dua ve mau so duong de logic lam tron o duoi don gian, nhat quan.
        if (den < 0) { num = -num; den = -den; }

        Int128 quotient = num / den;
        Int128 remainder = num % den; // dau cua remainder giong dau cua num (vi den > 0)

        if (remainder == 0)
            return CheckedToInt64(quotient);

        switch (mode)
        {
            case Rounding.Floor:
                // So nguyen am: can lui 1 ve phia -vo cuc neu co phan du khac 0 va num am.
                if (num < 0) quotient -= 1;
                return CheckedToInt64(quotient);

            case Rounding.Ceil:
                if (num > 0) quotient += 1;
                return CheckedToInt64(quotient);

            case Rounding.HalfAwayFromZero:
            {
                Int128 twiceRemainderAbs = (remainder < 0 ? -remainder : remainder) * 2;
                if (twiceRemainderAbs >= den)
                    quotient += (num < 0 ? -1 : 1);
                return CheckedToInt64(quotient);
            }

            default:
                throw new ArgumentOutOfRangeException(nameof(mode), mode, "Rounding mode khong duoc ho tro");
        }
    }

    private static long CheckedToInt64(Int128 value)
    {
        if (value > long.MaxValue || value < long.MinValue)
            throw new OverflowException("IntMath.MulDiv: ket qua vuot gioi han long (INV tien te).");
        return (long)value;
    }
}
