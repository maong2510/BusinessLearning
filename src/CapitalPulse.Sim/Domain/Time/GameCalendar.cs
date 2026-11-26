namespace CapitalPulse.Sim.Domain.Time;

/// <summary>
/// Toan hoc tick-sang-lich THUAN, deterministic, dung chung cho CA che do online lan tap lai
/// (04_technical_architecture_spec.md Sec 3.1/3.3 TimeSystem). Khong doc thoi gian thuc o day
/// (D-06/R nguyen tac "khong DateTime.Now trong Sim") -- day chi la ham toan hoc tren mot "tick"
/// da cho, khong tu advance.
///
/// Hang so nen: TicksPerGameDay = 1440 (khong doi giua online/tap lai). 1 thang game chuan hoa
/// = 30 ngay (Sec 3.1 bang quy doi, "can Chuyen gia Kinh te xac nhan" -- da dung theo DEC-059/060).
/// 1 quy game = 90 ngay (Sec 3.1).
/// </summary>
public static class GameCalendar
{
    public const int TicksPerGameDay = 1440;
    public const int DaysPerGameMonth = 30; // [GIA DINH tai dung] theo Sec 3.1, chua co DEC rieng cho so nay nhung da dung xuyen tai lieu
    public const int DaysPerGameQuarter = 90;

    public static int TickOfDay(long tick)
    {
        if (tick < 0) throw new ArgumentOutOfRangeException(nameof(tick), tick, "Tick khong duoc am.");
        return (int)(tick % TicksPerGameDay);
    }

    public static long DayIndex(long tick)
    {
        if (tick < 0) throw new ArgumentOutOfRangeException(nameof(tick), tick, "Tick khong duoc am.");
        return tick / TicksPerGameDay;
    }

    /// <summary>True tai tick DAU TIEN cua mot ngay game moi (TickOfDay == 0).</summary>
    public static bool IsDayBoundary(long tick) => TickOfDay(tick) == 0;

    public static bool IsWeekBoundary(long tick) => IsDayBoundary(tick) && DayIndex(tick) % 7 == 0;

    public static bool IsMonthBoundary(long tick) => IsDayBoundary(tick) && DayIndex(tick) % DaysPerGameMonth == 0;

    public static bool IsQuarterBoundary(long tick) => IsDayBoundary(tick) && DayIndex(tick) % DaysPerGameQuarter == 0;

    public static GameTimestamp At(long tick) => new(tick, TickOfDay(tick), DayIndex(tick));
}

/// <summary>Snapshot thoi gian game tai mot tick cu the -- immutable, khong mang theo thoi gian
/// thuc (khong co truong DateTime nao trong kieu nay, dung nguyen tac D-06).</summary>
public readonly record struct GameTimestamp(long Tick, int TickOfDay, long DayIndex);
