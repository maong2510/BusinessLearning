using CapitalPulse.Sim.Domain.Primitives;

namespace CapitalPulse.Sim.Tests.Domain.Primitives;

public class IntMathTests
{
    [Fact]
    public void MulDiv_ExactDivision_NoRoundingNeeded()
    {
        Assert.Equal(50, IntMath.MulDiv(100, 1, 2, Rounding.HalfAwayFromZero));
    }

    [Fact]
    public void MulDiv_HalfAwayFromZero_RoundsPositiveHalfUp()
    {
        Assert.Equal(1, IntMath.MulDiv(1, 1, 2, Rounding.HalfAwayFromZero)); // 0,5 -> 1
    }

    [Fact]
    public void MulDiv_HalfAwayFromZero_RoundsNegativeHalfDown()
    {
        Assert.Equal(-1, IntMath.MulDiv(-1, 1, 2, Rounding.HalfAwayFromZero)); // -0,5 -> -1 (xa 0)
    }

    [Fact]
    public void MulDiv_LargeValues_DoNotOverflowViaInt128()
    {
        // 1 ty ty VND (gia dinh tran tich tu nhieu shard) x 9999/10000 -- phai khong overflow du
        // value*numerator vuot long.MaxValue truoc khi chia.
        long value = 1_000_000_000_000L;
        long result = IntMath.MulDiv(value, 9_999, 10_000, Rounding.Floor);
        Assert.Equal(999_900_000_000L, result);
    }

    [Fact]
    public void MulDiv_DivideByZero_Throws()
    {
        Assert.Throws<DivideByZeroException>(() => IntMath.MulDiv(100, 1, 0, Rounding.Floor));
    }

    [Theory]
    [InlineData(100, 1, 3, Rounding.Floor, 33)]
    [InlineData(100, 1, 3, Rounding.Ceil, 34)]
    [InlineData(100, 1, 3, Rounding.HalfAwayFromZero, 33)] // 33,33 -> 33
    [InlineData(200, 1, 3, Rounding.HalfAwayFromZero, 67)] // 66,67 -> 67
    public void MulDiv_RoundingModes_BehaveAsExpected(long value, long num, long den, Rounding mode, long expected)
    {
        Assert.Equal(expected, IntMath.MulDiv(value, num, den, mode));
    }
}
