namespace CapitalPulse.Sim.Domain.Time;

/// <summary>
/// <c>GameClock{day, minuteOfDay, period}</c> -- NGUON DUY NHAT cua gio/buoi (04_technical_architecture_spec.md
/// Sec 20.4A, DEC-141; Brief #09 DEC-119). Ham THUAN cua tick + <see cref="DayPeriodPolicy"/>: khong doc
/// dong ho may. <c>Day</c> = <c>GameCalendar.DayIndex(tick)</c> = floor(tick/1440) (ngay lich, Eco 18.8.6);
/// <c>MinuteOfDay</c> = tick % 1440 in [0,1439]; Day tang DUNG luc MinuteOfDay quay ve 0 (1439 -&gt; 0, BR-059),
/// buoi Toi van la Toi qua 00:00 (HUD lien mach; ke toan gop theo (dayIndex, period) cua ngay lich).
/// </summary>
public readonly record struct GameClock(int Day, int MinuteOfDay, DayPeriod Period)
{
    public static GameClock At(long tick, DayPeriodPolicy policy)
    {
        ArgumentNullException.ThrowIfNull(policy);
        int minute = GameCalendar.TickOfDay(tick);
        return new GameClock(checked((int)GameCalendar.DayIndex(tick)), minute, policy.Of(minute));
    }
}
