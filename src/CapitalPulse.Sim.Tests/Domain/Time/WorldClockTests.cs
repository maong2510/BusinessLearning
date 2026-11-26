using CapitalPulse.Sim.Domain.Time;

namespace CapitalPulse.Sim.Tests.Domain.Time;

public class WorldClockTests
{
    [Fact]
    public void OnlineShardClock_RealSecondsPerTick_Is10_PerDec057()
    {
        IOnlineShardClock clock = new OnlineShardClock();
        Assert.Equal(10, clock.RealSecondsPerTick);
    }

    [Fact]
    public void OnlineShardClock_OneGameDay_Equals240RealMinutes()
    {
        // 1440 tick/ngay x 10s/tick = 14.400s = 240 phut thuc = 4 gio thuc (Sec 3.1).
        IOnlineShardClock clock = new OnlineShardClock();
        long secondsPerGameDay = (long)GameCalendar.TicksPerGameDay * clock.RealSecondsPerTick;

        Assert.Equal(14_400, secondsPerGameDay);
        Assert.Equal(240, secondsPerGameDay / 60);
    }

    [Fact]
    public void OnlineShardClock_OneRealDay_Equals6GameDays_PerDec056()
    {
        // 1 ngay thuc = 86.400s; o 10s/tick, 1 ngay game = 14.400s thuc => 86.400/14.400 = 6 ngay game.
        IOnlineShardClock clock = new OnlineShardClock();
        long secondsPerGameDay = (long)GameCalendar.TicksPerGameDay * clock.RealSecondsPerTick;
        const long secondsPerRealDay = 24 * 60 * 60;

        Assert.Equal(6, secondsPerRealDay / secondsPerGameDay);
    }

    [Fact]
    public void OnlineShardClock_SixMonthMvp_Equals30RealDays_PerDec059()
    {
        IOnlineShardClock clock = new OnlineShardClock();
        const int mvpGameDays = 180; // 6 thang game
        long mvpTicks = (long)mvpGameDays * GameCalendar.TicksPerGameDay;
        long mvpRealSeconds = mvpTicks * clock.RealSecondsPerTick;

        Assert.Equal(259_200, mvpTicks);
        Assert.Equal(30, mvpRealSeconds / 86_400);
    }

    [Fact]
    public void TrainingModeClock_DoesNotShareConstantWithOnlineShardClock()
    {
        // Yeu cau nhiem vu: "interface tach biet, khong tron 2 co che" -- xac nhan 2 hang so doc lap.
        Assert.NotEqual(OnlineShardClock.RealSecondsPerTickConst, (int)TrainingModeClock.BaseRealSecondsPerTickAt1X);
    }

    [Theory]
    [InlineData(TrainingClockSpeed.X1, 1.0)]
    [InlineData(TrainingClockSpeed.X2, 0.5)]
    [InlineData(TrainingClockSpeed.X4, 0.25)]
    [InlineData(TrainingClockSpeed.X8, 0.125)]
    [InlineData(TrainingClockSpeed.X32, 0.03125)]
    public void TrainingModeClock_RealSecondsPerTick_ScalesInverselyWithSpeed(TrainingClockSpeed speed, double expected)
    {
        ITrainingModeClock clock = new TrainingModeClock { Speed = speed };
        Assert.Equal(expected, clock.RealSecondsPerTick);
    }

    [Fact]
    public void TrainingModeClock_Paused_HasNullRealSecondsPerTick()
    {
        ITrainingModeClock clock = new TrainingModeClock { Speed = TrainingClockSpeed.Paused };
        Assert.Null(clock.RealSecondsPerTick);
    }

    [Fact]
    public void TrainingModeClock_32x_MatchesNightlySoakBudget_PerSec9()
    {
        // 04_technical_architecture_spec.md Sec 9: "6 thang game (259.200 tick) lien tuc o che do
        // tap lai toc do 32x (~2,25 gio thuc)". Xac nhan hang so suy ra khop con so nay.
        ITrainingModeClock clock = new TrainingModeClock { Speed = TrainingClockSpeed.X32 };
        const long sixMonthTicks = 259_200;

        double totalRealSeconds = sixMonthTicks * clock.RealSecondsPerTick!.Value;
        double totalRealHours = totalRealSeconds / 3600.0;

        Assert.Equal(2.25, totalRealHours, precision: 3);
    }

    [Fact]
    public void TrainingModeClock_MaxTicksPerFrame_Is24_PerInvTime01()
    {
        Assert.Equal(24, TrainingModeClock.MaxTicksPerFrame);
    }
}
