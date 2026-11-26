using CapitalPulse.Sim.Domain.Time;

namespace CapitalPulse.Sim.Tests.Domain.Time;

public class GameCalendarTests
{
    [Theory]
    [InlineData(0, 0, 0)]
    [InlineData(1, 1, 0)]
    [InlineData(1439, 1439, 0)]
    [InlineData(1440, 0, 1)]
    [InlineData(1441, 1, 1)]
    [InlineData(259_200, 0, 180)] // 6 thang game = 180 ngay = 259.200 tick (Sec 3.1, DEC-059)
    public void TickOfDayAndDayIndex_MatchFixedTimestepMath(long tick, int expectedTickOfDay, long expectedDayIndex)
    {
        Assert.Equal(expectedTickOfDay, GameCalendar.TickOfDay(tick));
        Assert.Equal(expectedDayIndex, GameCalendar.DayIndex(tick));
    }

    [Fact]
    public void NegativeTick_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => GameCalendar.TickOfDay(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => GameCalendar.DayIndex(-1));
    }

    [Theory]
    [InlineData(0, true)]
    [InlineData(1440, true)]
    [InlineData(1439, false)]
    [InlineData(2880, true)]
    public void IsDayBoundary_OnlyAtTickOfDayZero(long tick, bool expected)
    {
        Assert.Equal(expected, GameCalendar.IsDayBoundary(tick));
    }

    [Fact]
    public void IsWeekBoundary_EveryTicksPerGameDayTimesSeven()
    {
        Assert.True(GameCalendar.IsWeekBoundary(0));
        Assert.True(GameCalendar.IsWeekBoundary(7 * GameCalendar.TicksPerGameDay));
        Assert.False(GameCalendar.IsWeekBoundary(6 * GameCalendar.TicksPerGameDay));
        Assert.False(GameCalendar.IsWeekBoundary(1)); // khong phai day boundary -> khong the la week boundary
    }

    [Fact]
    public void IsMonthBoundary_EveryThirtyGameDays()
    {
        Assert.True(GameCalendar.IsMonthBoundary(0));
        Assert.True(GameCalendar.IsMonthBoundary(30L * GameCalendar.TicksPerGameDay));
        Assert.False(GameCalendar.IsMonthBoundary(29L * GameCalendar.TicksPerGameDay));
    }

    [Fact]
    public void IsQuarterBoundary_EveryNinetyGameDays()
    {
        Assert.True(GameCalendar.IsQuarterBoundary(90L * GameCalendar.TicksPerGameDay));
        Assert.False(GameCalendar.IsQuarterBoundary(89L * GameCalendar.TicksPerGameDay));
    }

    [Fact]
    public void At_ReturnsConsistentSnapshot()
    {
        var ts = GameCalendar.At(2881); // ngay 2, tick thu 1 cua ngay
        Assert.Equal(2881, ts.Tick);
        Assert.Equal(1, ts.TickOfDay);
        Assert.Equal(2, ts.DayIndex);
    }
}
