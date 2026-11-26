using CapitalPulse.Sim.Domain.Time;

namespace CapitalPulse.Sim.Tests.Domain.Time;

/// <summary>VS1.1: <see cref="SimSecond"/> = 60 * tick + giay trong phut, vua int (04 Sec 20.3).</summary>
public class SimSecondTests
{
    [Fact]
    public void FromTick_Is60TimesTickPlusSecond_AndRoundTrips()
    {
        var s = SimSecond.FromTick(10, 25);
        Assert.Equal(625, s.Value);
        Assert.Equal(10, s.Tick);
        Assert.Equal(25, s.SecondInTick);
        Assert.Equal(0, SimSecond.StartOfTick(0).Value);
        Assert.Equal(60, SimSecond.StartOfTick(1).Value);
    }

    [Fact]
    public void SixMonthsOfTicks_FitInInt()
    {
        // 259.200 tick (6 thang game) * 60 = 15.552.000 < int.MaxValue (Sec 20.3).
        var last = SimSecond.FromTick(259_200, 59);
        Assert.Equal(259_200 * 60 + 59, last.Value);
        Assert.Throws<OverflowException>(() => SimSecond.FromTick(40_000_000, 0));
    }

    [Fact]
    public void Validation_RejectsNegativeTickBadSecondAndNegativeValue()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => SimSecond.FromTick(-1, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => SimSecond.FromTick(0, 60));
        Assert.Throws<ArgumentOutOfRangeException>(() => SimSecond.FromTick(0, -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => SimSecond.FromValue(-1));
    }

    [Fact]
    public void Ordering_AddSeconds_AndTickBoundary()
    {
        var a = SimSecond.FromTick(5, 59);
        var b = a.AddSeconds(1);
        Assert.True(a < b);
        Assert.Equal(6, b.Tick);
        Assert.Equal(0, b.SecondInTick);
        Assert.Equal(b, SimSecond.StartOfTick(6));
        Assert.Equal("t6+00s", b.ToString());
    }
}
