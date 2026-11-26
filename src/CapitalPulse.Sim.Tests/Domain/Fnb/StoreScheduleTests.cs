using CapitalPulse.Sim.Domain.Fnb;

namespace CapitalPulse.Sim.Tests.Domain.Fnb;

/// <summary>VS1.2 tieu chi (4): quan 17:00-26:00 -> IsOpen dung 01:50 va 02:05 (04 Sec 20.4A muc 3, Sec 20.13).</summary>
public class StoreScheduleTests
{
    private static int M(int h, int m) => h * 60 + m;

    private static StoreSchedule Hotpot() // 17:00-26:00 (dong 02:00 hom sau), moi ngay
        => new([new OpeningInterval(OpeningInterval.AllDays, M(17, 0), M(26, 0))]);

    [Fact]
    public void PastMidnight_17To26_OpenAt0150_ClosedAt0205_NextDay()
    {
        var s = Hotpot();
        // Ngay 3 luc 01:50: dang mo (phan qua nua dem cua ngay 2).
        Assert.True(s.IsOpen(3, M(1, 50)));
        Assert.True(s.IsOpen(3, M(1, 59)));
        Assert.False(s.IsOpen(3, M(2, 0)));   // dong dung 02:00
        Assert.False(s.IsOpen(3, M(2, 5)));   // 02:05 dong
        Assert.False(s.IsOpen(3, M(16, 59)));
        Assert.True(s.IsOpen(3, M(17, 0)));
        Assert.True(s.IsOpen(3, M(23, 59)));
        Assert.True(s.IsOpen(4, 0));          // qua nua dem van mo
    }

    [Fact]
    public void ExhaustiveWeek_MatchesIndependentOracle_ForPastMidnightSchedule()
    {
        var s = Hotpot();
        for (int day = 0; day < 14; day++)
            for (int m = 0; m < 1440; m++)
            {
                bool expected = m >= M(17, 0) || m < M(2, 0); // moi ngay deu co phan 17:00-24:00 va 00:00-02:00 (tu hom truoc)
                Assert.Equal(expected, s.IsOpen(day, m));
            }
    }

    [Fact]
    public void WeekdaySpecificInterval_WrapsAcrossWeekBoundary()
    {
        // Chi thu 6 (dow 6): 22:00 -> 26:00 => phan qua nua dem roi vao dow 0 cua tuan sau (vong tuan).
        var s = new StoreSchedule([new OpeningInterval(6, M(22, 0), M(26, 0))]);
        Assert.True(s.IsOpen(6, M(23, 0)));
        Assert.True(s.IsOpen(7, M(1, 30)));     // Day 7 -> dow 0
        Assert.False(s.IsOpen(7, M(2, 30)));
        Assert.False(s.IsOpen(5, M(23, 0)));     // dow 5 khong mo
        Assert.True(s.IsOpen(13, M(23, 0)));     // tuan sau, dow 6
        Assert.True(s.IsOpen(14, M(1, 0)));
    }

    [Fact]
    public void DailyBeverageHours_0600To2200_FixtureEco1878()
    {
        var s = new StoreSchedule([new OpeningInterval(OpeningInterval.AllDays, M(6, 0), M(22, 0))]);
        Assert.False(s.IsOpen(0, M(5, 59)));
        Assert.True(s.IsOpen(0, M(6, 0)));
        Assert.True(s.IsOpen(0, M(21, 59)));
        Assert.False(s.IsOpen(0, M(22, 0)));
        Assert.False(s.IsOpen(2, 0));
    }

    [Theory]
    [InlineData(0, 100, 100)]      // closeMin == openMin
    [InlineData(0, 100, 50)]       // closeMin < openMin
    [InlineData(0, 100, 1541)]     // > openMin + 1440
    [InlineData(0, -1, 600)]       // openMin am
    [InlineData(0, 1440, 1500)]    // openMin > 1439
    [InlineData(7, 100, 200)]      // dow ngoai [0,6]
    [InlineData(-2, 100, 200)]     // dow am (khong phai "moi ngay")
    public void InvalidInterval_IsRejected(int dow, int open, int close)
    {
        Assert.NotNull(StoreSchedule.Validate(new OpeningInterval(dow, open, close)));
        Assert.Throws<ArgumentException>(() => new StoreSchedule([new OpeningInterval(dow, open, close)]));
    }

    [Fact]
    public void ExactlyTwentyFourHours_IsAllowed_AndAlwaysOpen()
    {
        var s = new StoreSchedule([new OpeningInterval(OpeningInterval.AllDays, 0, 1440)]);
        Assert.Equal(-1, s.NextToggleTick(0));
        for (int m = 0; m < 1440; m += 37) Assert.True(s.IsOpen(5, m));
    }

    [Fact]
    public void OverlappingIntervals_AreRejected_IncludingPastMidnightPart()
    {
        // 17:00-26:00 moi ngay chong voi 01:00-03:00 (phan qua nua dem cua hom truoc).
        Assert.Throws<ArgumentException>(() => new StoreSchedule([
            new OpeningInterval(OpeningInterval.AllDays, M(17, 0), M(26, 0)),
            new OpeningInterval(OpeningInterval.AllDays, M(1, 0), M(3, 0)),
        ]));
        // Hai khoang ke nhau (khong chong) hop le.
        var ok = new StoreSchedule([
            new OpeningInterval(OpeningInterval.AllDays, M(6, 0), M(12, 0)),
            new OpeningInterval(OpeningInterval.AllDays, M(12, 0), M(22, 0)),
        ]);
        Assert.True(ok.IsOpen(0, M(12, 0)));
    }

    [Fact]
    public void EmptySchedule_IsAlwaysClosed()
    {
        var s = new StoreSchedule([]);
        Assert.False(s.IsOpen(0, 0));
        Assert.Equal(-1, s.NextToggleTick(0));
    }

    [Fact]
    public void IsOpen_RejectsBadArguments()
    {
        var s = Hotpot();
        Assert.Throws<ArgumentOutOfRangeException>(() => s.IsOpen(-1, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => s.IsOpen(0, 1440));
        Assert.Throws<ArgumentOutOfRangeException>(() => s.IsOpen(0, -1));
    }

    [Fact]
    public void IsOpenAtTick_AndNextToggleTick_AreConsistentWithMinuteTable()
    {
        var s = new StoreSchedule([new OpeningInterval(OpeningInterval.AllDays, M(6, 0), M(22, 0))]);
        Assert.Equal(M(6, 0), s.NextToggleTick(M(5, 0)));              // dong -> mo luc 06:00 (tick 360)
        Assert.Equal(M(22, 0), s.NextToggleTick(M(6, 0)));             // mo -> dong luc 22:00
        Assert.Equal(1440 + M(6, 0), s.NextToggleTick(M(22, 0)));      // dong -> mo luc 06:00 hom sau
        Assert.True(s.IsOpenAtTick(1440 + M(6, 0)));
        Assert.False(s.IsOpenAtTick(1440 + M(5, 59)));
    }

    [Fact]
    public void Hotpot_NextToggle_CrossesMidnight()
    {
        var s = Hotpot();
        Assert.Equal(1440 + M(2, 0), s.NextToggleTick(M(18, 0)));      // dang mo 18:00 -> dong 02:00 hom sau
        Assert.Equal(M(17, 0), s.NextToggleTick(M(3, 0)));
    }
}
