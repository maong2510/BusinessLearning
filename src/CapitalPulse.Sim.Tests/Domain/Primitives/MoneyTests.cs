using CapitalPulse.Sim.Domain.Primitives;

namespace CapitalPulse.Sim.Tests.Domain.Primitives;

public class MoneyTests
{
    [Fact]
    public void Addition_SameCurrency_SumsMinorUnits()
    {
        var a = Money.Of(100_000, CurrencyCode.VND);
        var b = Money.Of(50_000, CurrencyCode.VND);

        Assert.Equal(Money.Of(150_000, CurrencyCode.VND), a + b);
    }

    [Fact]
    public void Subtraction_SameCurrency_SubtractsMinorUnits()
    {
        var a = Money.Of(100_000, CurrencyCode.VND);
        var b = Money.Of(30_000, CurrencyCode.VND);

        Assert.Equal(Money.Of(70_000, CurrencyCode.VND), a - b);
    }

    [Fact]
    public void Addition_DifferentCurrency_Throws()
    {
        var vnd = Money.Of(100_000, CurrencyCode.VND);
        var usd = Money.Of(100_000, CurrencyCode.USD);

        Assert.Throws<MoneyCurrencyMismatchException>(() => _ = vnd + usd);
    }

    [Fact]
    public void Subtraction_DifferentCurrency_Throws()
    {
        var vnd = Money.Of(100_000, CurrencyCode.VND);
        var cny = Money.Of(100_000, CurrencyCode.CNY);

        Assert.Throws<MoneyCurrencyMismatchException>(() => _ = vnd - cny);
    }

    [Fact]
    public void Comparison_DifferentCurrency_Throws()
    {
        var vnd = Money.Of(100_000, CurrencyCode.VND);
        var usd = Money.Of(100_000, CurrencyCode.USD);

        Assert.Throws<MoneyCurrencyMismatchException>(() => _ = vnd > usd);
    }

    [Fact]
    public void Equality_SameMinorUnitsAndCurrency_AreEqual()
    {
        Assert.Equal(Money.Of(1_000, CurrencyCode.VND), Money.Of(1_000, CurrencyCode.VND));
        Assert.True(Money.Of(1_000, CurrencyCode.VND) == Money.Of(1_000, CurrencyCode.VND));
    }

    [Fact]
    public void Equality_SameMinorUnitsDifferentCurrency_AreNotEqual()
    {
        // 1.000 VND khac 1.000 USD-cent -- Money phai phan biet theo CA 2 truong, khong chi MinorUnits.
        Assert.NotEqual(Money.Of(1_000, CurrencyCode.VND), Money.Of(1_000, CurrencyCode.USD));
    }

    [Theory]
    [InlineData(1_000_000_000, 2_300, Rounding.HalfAwayFromZero, 230_000_000)] // 23% x 1 ty = 230 trieu (DEC-084 alpha_plat)
    [InlineData(95_000, 650, Rounding.HalfAwayFromZero, 6_175)]                 // psi 6,5% x 95.000 = 6.175 (Sec 17.3.1)
    [InlineData(12_250, 650, Rounding.HalfAwayFromZero, 796)]                    // psi x 12.250 = 796,25 -> 796 (round down vi <,5)
    [InlineData(24_500, 650, Rounding.HalfAwayFromZero, 1_593)]                  // psi x 24.500 = 1.592,5 -> 1.593 (half away from zero)
    public void ApplyRate_MatchesHandComputedEconomicExamples(long minorUnits, long bps, Rounding mode, long expected)
    {
        var money = Money.Of(minorUnits, CurrencyCode.VND);
        var rate = Rate.FromBps(bps);

        Assert.Equal(Money.Of(expected, CurrencyCode.VND), money.ApplyRate(rate, mode));
    }

    [Fact]
    public void ApplyRate_HalfAwayFromZero_RoundsExactHalfUp()
    {
        // 500,5 -> 501 (khong phai banker's rounding ve so chan, day la "half AWAY FROM ZERO")
        var money = Money.Of(38_500, CurrencyCode.VND);
        var rate = Rate.FromBps(130); // 1,3%

        Assert.Equal(Money.Of(501, CurrencyCode.VND), money.ApplyRate(rate, Rounding.HalfAwayFromZero));
    }

    [Fact]
    public void ApplyRate_Ceil_NeverRoundsDown()
    {
        var money = Money.Of(100, CurrencyCode.VND);
        var rate = Rate.FromBps(1); // 0,01% x 100 = 0,01 -> ceil = 1

        Assert.Equal(Money.Of(1, CurrencyCode.VND), money.ApplyRate(rate, Rounding.Ceil));
    }

    [Fact]
    public void ApplyRate_Floor_NeverRoundsUp()
    {
        var money = Money.Of(199, CurrencyCode.VND);
        var rate = Rate.FromBps(5_000); // 50% x 199 = 99,5 -> floor = 99

        Assert.Equal(Money.Of(99, CurrencyCode.VND), money.ApplyRate(rate, Rounding.Floor));
    }

    [Fact]
    public void Operator_Minus_Unary_NegatesValue()
    {
        var money = Money.Of(500, CurrencyCode.VND);
        Assert.Equal(Money.Of(-500, CurrencyCode.VND), -money);
    }

    [Fact]
    public void Multiply_ByQuantity_ScalesMinorUnits()
    {
        var unitPrice = Money.Of(35_000, CurrencyCode.VND);
        Assert.Equal(Money.Of(140_000, CurrencyCode.VND), unitPrice * 4);
    }

    [Fact]
    public void CurrencyMeta_MinorUnitDigits_MatchesScopeChangeBrief02()
    {
        Assert.Equal(0, CurrencyMeta.MinorUnitDigits(CurrencyCode.VND));
        Assert.Equal(0, CurrencyMeta.MinorUnitDigits(CurrencyCode.JPY));
        Assert.Equal(0, CurrencyMeta.MinorUnitDigits(CurrencyCode.KRW));
        Assert.Equal(2, CurrencyMeta.MinorUnitDigits(CurrencyCode.USD));
        Assert.Equal(2, CurrencyMeta.MinorUnitDigits(CurrencyCode.CNY));
        Assert.Equal(2, CurrencyMeta.MinorUnitDigits(CurrencyCode.EUR));
    }
}
