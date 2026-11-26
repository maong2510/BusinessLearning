namespace CapitalPulse.Sim.Domain.Primitives;

/// <summary>
/// Tien co mang theo dong tien (DEC-022/023, 04_technical_architecture_spec.md Sec 14.1). Don vi
/// noi bo: 1 don vi nho nhat (minor unit) CUA DUNG MOT CurrencyCode -- vi du Money.Of(50_000, VND)
/// = 50.000 dong; Money.Of(450, USD) = $4.50 (450 cent). KHONG dung float/double/decimal (D-03).
/// Immutable: moi phep toan tra ve gia tri Money moi, khong sua gia tri hien co.
///
/// [GIA DINH pham vi] Chua gan attribute serialization (MessagePack [MessagePackObject]/[Key] theo
/// Sec 1.4/14.1 cua spec) vi lan nay chua dong goi package MessagePack-CSharp (thuoc pham vi
/// Persistence/SaveGame, chua lam -- xem src/README.md "Chua code"). Them attribute sau khong pha
/// vo shape cua struct nay.
/// </summary>
public readonly struct Money : IEquatable<Money>, IComparable<Money>
{
    public readonly long MinorUnits;
    public readonly CurrencyCode Currency;

    public Money(long minorUnits, CurrencyCode currency)
    {
        MinorUnits = minorUnits;
        Currency = currency;
    }

    public static Money Zero(CurrencyCode c) => new(0, c);

    public static Money Of(long minorUnits, CurrencyCode c) => new(minorUnits, c);

    public bool IsZero => MinorUnits == 0;
    public bool IsNegative => MinorUnits < 0;
    public bool IsPositive => MinorUnits > 0;

    /// <summary>Nem MoneyCurrencyMismatchException neu khac Currency -- day la hang rao runtime
    /// cuoi cung; hang rao chinh la Roslyn analyzer CP0004 chan luc compile (xem src/README.md,
    /// chua lam o lan nay).</summary>
    public static Money operator +(Money a, Money b)
    {
        RequireSameCurrency(a, b, "operator +");
        return new Money(checked(a.MinorUnits + b.MinorUnits), a.Currency);
    }

    public static Money operator -(Money a, Money b)
    {
        RequireSameCurrency(a, b, "operator -");
        return new Money(checked(a.MinorUnits - b.MinorUnits), a.Currency);
    }

    public static Money operator -(Money a) => new(checked(-a.MinorUnits), a.Currency);

    public static Money operator *(Money a, long qty) => new(checked(a.MinorUnits * qty), a.Currency);

    public static bool operator ==(Money a, Money b) => a.Equals(b);
    public static bool operator !=(Money a, Money b) => !a.Equals(b);

    public static bool operator <(Money a, Money b)
    {
        RequireSameCurrency(a, b, "operator <");
        return a.MinorUnits < b.MinorUnits;
    }

    public static bool operator >(Money a, Money b)
    {
        RequireSameCurrency(a, b, "operator >");
        return a.MinorUnits > b.MinorUnits;
    }

    public static bool operator <=(Money a, Money b)
    {
        RequireSameCurrency(a, b, "operator <=");
        return a.MinorUnits <= b.MinorUnits;
    }

    public static bool operator >=(Money a, Money b)
    {
        RequireSameCurrency(a, b, "operator >=");
        return a.MinorUnits >= b.MinorUnits;
    }

    /// <summary>Ap dung mot Rate (basis point) len so tien nay, lam tron theo <paramref name="mode"/>.
    /// Dung IntMath.MulDiv (128-bit trung gian) -- khong bao gio nhan/chia truc tiep bang long tran.</summary>
    public Money ApplyRate(Rate r, Rounding mode) => new(IntMath.MulDiv(MinorUnits, r.Bps, 10_000, mode), Currency);

    private static void RequireSameCurrency(Money a, Money b, string op)
    {
        if (a.Currency != b.Currency)
            throw new MoneyCurrencyMismatchException(a.Currency, b.Currency, op);
    }

    public bool Equals(Money other) => MinorUnits == other.MinorUnits && Currency == other.Currency;

    public override bool Equals(object? obj) => obj is Money m && Equals(m);

    public override int GetHashCode() => HashCode.Combine(MinorUnits, Currency);

    public int CompareTo(Money other)
    {
        RequireSameCurrency(this, other, "CompareTo");
        return MinorUnits.CompareTo(other.MinorUnits);
    }

    public override string ToString() => $"{MinorUnits} {Currency}"; // chi dung debug; UI phai dung formatter rieng (GA6)
}

/// <summary>Nem khi hai gia tri Money o hai dong tien khac nhau bi cong/tru/so sanh truc tiep.
/// Phai quy doi qua IFxRateProvider truoc (chua lam o lan nay, xem src/README.md).</summary>
public sealed class MoneyCurrencyMismatchException : InvalidOperationException
{
    public CurrencyCode Left { get; }
    public CurrencyCode Right { get; }

    public MoneyCurrencyMismatchException(CurrencyCode left, CurrencyCode right, string operation)
        : base($"Khong duoc {operation} giua {left} va {right}. Dung IFxRateProvider de quy doi truoc.")
    {
        Left = left;
        Right = right;
    }
}
