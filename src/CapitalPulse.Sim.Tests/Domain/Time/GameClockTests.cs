using CapitalPulse.Sim.Domain.Primitives;
using CapitalPulse.Sim.Domain.Time;

namespace CapitalPulse.Sim.Tests.Domain.Time;

/// <summary>
/// VS1.1 tieu chi (4): quet du 1.440 phut -> dung 1 buoi, dung o 8 bien, qua nua dem dung (BR-059); golden (tick -> GameClock) 3 ngay
/// (04 Sec 20.4A; Eco 01 Sec 18.7.1 + 18.8.6).
/// </summary>
public class GameClockTests
{
    private static readonly DayPeriodPolicy Policy = DayPeriodPolicy.Default;

    /// <summary>ORACLE DOC LAP: chuoi if theo dung bang ranh gioi cua Economist 18.7.1 (Sang 300&lt;=m&lt;660, Trua 660&lt;=m&lt;840,
    /// Chieu 840&lt;=m&lt;1080, Toi m&gt;=1080 hoac m&lt;300) -- KHONG dung bang tra cua DayPeriodPolicy.</summary>
    private static DayPeriod Oracle(int m)
    {
        if (m >= 300 && m < 660) return DayPeriod.Morning;
        if (m >= 660 && m < 840) return DayPeriod.Noon;
        if (m >= 840 && m < 1080) return DayPeriod.Afternoon;
        return DayPeriod.Evening; // m >= 1080 || m < 300
    }

    [Fact]
    public void Exhaustive1440Minutes_EachMapsToExactlyOnePeriod_EqualToIndependentOracle()
    {
        var minutesPerPeriod = new int[4];
        for (int m = 0; m < 1440; m++)
        {
            DayPeriod p = Policy.Of(m);
            Assert.Equal(Oracle(m), p);
            Assert.True(Enum.IsDefined(p));
            minutesPerPeriod[(int)p]++;
        }
        // Sang 05:00-10:59 = 6h, Trua 11:00-13:59 = 3h, Chieu 14:00-17:59 = 4h, Toi 18:00-04:59 = 11h (Eco 18.7.1) => tong 24h, khong bo sot/trung.
        Assert.Equal(new[] { 360, 180, 240, 660 }, minutesPerPeriod);
        Assert.Equal(1440, minutesPerPeriod.Sum());
    }

    [Theory]
    [InlineData(299, DayPeriod.Evening)]   // 04:59
    [InlineData(300, DayPeriod.Morning)]   // 05:00
    [InlineData(659, DayPeriod.Morning)]   // 10:59
    [InlineData(660, DayPeriod.Noon)]      // 11:00
    [InlineData(839, DayPeriod.Noon)]      // 13:59
    [InlineData(840, DayPeriod.Afternoon)] // 14:00
    [InlineData(1079, DayPeriod.Afternoon)] // 17:59
    [InlineData(1080, DayPeriod.Evening)]  // 18:00
    [InlineData(1439, DayPeriod.Evening)]  // 23:59
    [InlineData(0, DayPeriod.Evening)]     // 00:00
    public void EightBoundaries_AndMidnightNeighbours_Correct(int minute, DayPeriod expected)
    {
        Assert.Equal(expected, Policy.Of(minute));
    }

    [Fact]
    public void MidnightWrap_DayIncrementsExactlyWhenMinuteWrapsToZero_PeriodStaysEvening()
    {
        // BR-059: chuyen ngay dung 1439 -> 0, Toi van la Toi.
        GameClock before = GameClock.At(1439, Policy);
        GameClock after = GameClock.At(1440, Policy);
        Assert.Equal(new GameClock(0, 1439, DayPeriod.Evening), before);
        Assert.Equal(new GameClock(1, 0, DayPeriod.Evening), after);

        for (long tick = 1; tick <= 3 * 1440; tick++)
        {
            GameClock prev = GameClock.At(tick - 1, Policy);
            GameClock cur = GameClock.At(tick, Policy);
            bool dayChanged = cur.Day != prev.Day;
            Assert.Equal(cur.MinuteOfDay == 0, dayChanged);          // Day doi <=> phut ve 0
            if (dayChanged) Assert.Equal(prev.Day + 1, cur.Day);
        }
    }

    [Fact]
    public void Tick0_IsDay0_Midnight_Evening()
    {
        Assert.Equal(new GameClock(0, 0, DayPeriod.Evening), GameClock.At(0, Policy));
    }

    [Fact]
    public void ClockIsPureFunctionOfTick_INV_TIME_02_AndMatchesGameCalendar()
    {
        for (long tick = 0; tick < 5 * 1440; tick += 7)
        {
            GameClock a = GameClock.At(tick, Policy);
            Assert.Equal(a, GameClock.At(tick, Policy));
            Assert.Equal((int)GameCalendar.DayIndex(tick), a.Day);
            Assert.Equal(GameCalendar.TickOfDay(tick), a.MinuteOfDay);
        }
        Assert.Throws<ArgumentOutOfRangeException>(() => GameClock.At(-1, Policy));
    }

    [Fact]
    public void GoldenThreeDays_SelectedRows_AndSequenceHash()
    {
        // Golden (tick -> GameClock) 3 ngay game: cac hang chon loc doc lap + hash toan chuoi 4.320 tick.
        Assert.Equal(new GameClock(0, 300, DayPeriod.Morning), GameClock.At(300, Policy));
        Assert.Equal(new GameClock(0, 660, DayPeriod.Noon), GameClock.At(660, Policy));
        Assert.Equal(new GameClock(0, 840, DayPeriod.Afternoon), GameClock.At(840, Policy));
        Assert.Equal(new GameClock(0, 1080, DayPeriod.Evening), GameClock.At(1080, Policy));
        Assert.Equal(new GameClock(1, 299, DayPeriod.Evening), GameClock.At(1440 + 299, Policy));
        Assert.Equal(new GameClock(1, 300, DayPeriod.Morning), GameClock.At(1440 + 300, Policy));
        Assert.Equal(new GameClock(2, 1439, DayPeriod.Evening), GameClock.At(3 * 1440 - 1, Policy));
        Assert.Equal(new GameClock(3, 0, DayPeriod.Evening), GameClock.At(3 * 1440, Policy));

        var h = Fnv1a64.Create();
        for (long tick = 0; tick < 3 * 1440; tick++)
        {
            var c = GameClock.At(tick, Policy);
            h.AddI32(c.Day); h.AddI32(c.MinuteOfDay); h.AddByte((byte)c.Period);
        }
        Assert.Equal(0x2687673411DCEBD1UL, h.Value);
    }

    [Fact]
    public void ChangingStartMinutes_ChangesMappingExactly()
    {
        // Sang bat dau 05:30, Toi bat dau 18:15 (trong +-60 phut cua mac dinh, V-18-6).
        var p = new DayPeriodPolicy([330, 660, 840, 1095]);
        for (int m = 0; m < 1440; m++)
        {
            DayPeriod expected = m >= 330 && m < 660 ? DayPeriod.Morning
                : m >= 660 && m < 840 ? DayPeriod.Noon
                : m >= 840 && m < 1095 ? DayPeriod.Afternoon
                : DayPeriod.Evening;
            Assert.Equal(expected, p.Of(m));
        }
        Assert.Equal(DayPeriod.Evening, p.Of(329));
        Assert.Equal(DayPeriod.Morning, p.Of(330));
        Assert.Equal(DayPeriod.Afternoon, p.Of(1094));
        Assert.Equal(DayPeriod.Evening, p.Of(1095));
        Assert.Equal(new[] { 330, 660, 840, 1095 }, p.StartMinutes());
        Assert.Equal(330, p.StartMinuteOf(DayPeriod.Morning));
    }

    [Theory]
    [InlineData(new[] { 300, 660, 840 })]               // thieu moc
    [InlineData(new[] { 300, 660, 840, 1080, 1200 })]   // thua moc
    [InlineData(new[] { 300, 660, 660, 1080 })]         // khong tang ngat
    [InlineData(new[] { 660, 300, 840, 1080 })]         // sai thu tu
    [InlineData(new[] { 239, 660, 840, 1080 })]         // lech > 60 phut so voi 300
    [InlineData(new[] { 300, 660, 840, 1141 })]         // lech > 60 phut so voi 1080
    [InlineData(new[] { -5, 660, 840, 1080 })]          // ngoai [0,1439]
    public void InvalidBoundaryConfigs_AreRejected(int[] startMinutes)
    {
        Assert.Throws<ArgumentException>(() => new DayPeriodPolicy(startMinutes));
    }

    [Fact]
    public void Of_OutOfRange_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Policy.Of(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => Policy.Of(1440));
    }

    [Fact]
    public void DayPeriodWireCodes_AreFrozen()
    {
        Assert.Equal(0, (byte)DayPeriod.Morning);
        Assert.Equal(1, (byte)DayPeriod.Noon);
        Assert.Equal(2, (byte)DayPeriod.Afternoon);
        Assert.Equal(3, (byte)DayPeriod.Evening);
    }
}
