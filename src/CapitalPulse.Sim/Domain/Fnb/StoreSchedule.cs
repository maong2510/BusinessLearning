namespace CapitalPulse.Sim.Domain.Fnb;

/// <summary>1 khoang mo cua <c>[OpenMin, CloseMin)</c> theo thu trong tuan (04_technical_architecture_spec.md Sec 20.4A muc 3, DEC-116).
/// <c>DayOfWeek</c> = <c>Day % 7</c> (0..6) hoac <see cref="AllDays"/>. <c>CloseMin</c> DUOC &gt; 1440 de bieu dien qua nua dem
/// (vi du lau 17:00-26:00 = Open 1020, Close 1560 = dong 02:00 hom sau).</summary>
public readonly record struct OpeningInterval(int DayOfWeek, int OpenMin, int CloseMin)
{
    /// <summary>Gia tri dac biet "moi ngay" (JSON <c>"dow": "*"</c>).</summary>
    public const int AllDays = -1;
}

/// <summary>
/// <c>StoreSchedule</c> (Company Operations, <c>Domain.Fnb</c> -- Sec 20.4A muc 3): lich mo/dong cua THUAN, khong I/O. <c>IsOpen</c> la ham
/// thuan cua <c>(Day, MinuteOfDay)</c> cua <c>GameClock</c> + lich. Dung bang mat na 7 x 1440 phut (10.080 bool) dung luc tao =&gt; tra cuu O(1),
/// va khoang qua nua dem tu hom truoc duoc "gap" sang ngay sau (quan 17:00-26:00 mo luc 01:50 sang hom sau, dong luc 02:05).
///
/// <para><b>Hop le (BR-057/Sec 20.11):</b> moi khoang co <c>0 &lt;= OpenMin &lt;= 1439</c>, <c>CloseMin &gt; OpenMin</c>, <c>CloseMin &lt;= OpenMin + 1440</c>;
/// dow in [0,6] hoac "moi ngay"; khong 2 khoang chong lan tren truc thoi gian vong cua tuan (ke ca phan qua nua dem). Vi pham -&gt;
/// <see cref="ArgumentException"/> (StreetLayout.Create gom thanh thong bao co duong dan). Lich RONG (khong khoang nao) = luon dong.</para>
/// <para>Luat tuan = <c>Day % 7</c> theo dac ta (Day 0 khong gan ten thu cu the o VS1.2; Economist chot anh xa thu o VS3 khi co lich that).</para>
/// </summary>
public sealed class StoreSchedule
{
    public const int MinutesPerDay = 1440;
    public const int DaysPerWeek = 7;
    private const int WeekMinutes = MinutesPerDay * DaysPerWeek;

    private readonly bool[] _openMask = new bool[WeekMinutes];
    private readonly OpeningInterval[] _intervals;

    public StoreSchedule(IEnumerable<OpeningInterval> intervals)
    {
        ArgumentNullException.ThrowIfNull(intervals);
        _intervals = intervals.ToArray();
        foreach (var iv in _intervals)
        {
            string? error = Validate(iv);
            if (error != null) throw new ArgumentException(error, nameof(intervals));
            int firstDow = iv.DayOfWeek == OpeningInterval.AllDays ? 0 : iv.DayOfWeek;
            int lastDow = iv.DayOfWeek == OpeningInterval.AllDays ? DaysPerWeek - 1 : iv.DayOfWeek;
            for (int dow = firstDow; dow <= lastDow; dow++)
            {
                for (int m = iv.OpenMin; m < iv.CloseMin; m++)
                {
                    int slot = (dow * MinutesPerDay + m) % WeekMinutes; // phan qua nua dem cuon sang ngay ke tiep (vong tuan)
                    if (_openMask[slot])
                        throw new ArgumentException($"Khoang mo cua chong lan tai dow={dow}, phut={m} (ke ca phan qua nua dem).", nameof(intervals));
                    _openMask[slot] = true;
                }
            }
        }
    }

    /// <summary>Kiem tra 1 khoang; null neu hop le, nguoc lai thong bao loi (dung chung cho StreetLayout.Create).</summary>
    public static string? Validate(OpeningInterval iv)
    {
        if (iv.DayOfWeek != OpeningInterval.AllDays && (iv.DayOfWeek < 0 || iv.DayOfWeek > 6))
            return $"dow={iv.DayOfWeek} ngoai [0,6] va khong phai \"*\".";
        if (iv.OpenMin < 0 || iv.OpenMin > MinutesPerDay - 1)
            return $"openMin={iv.OpenMin} ngoai [0,1439].";
        if (iv.CloseMin <= iv.OpenMin)
            return $"closeMin={iv.CloseMin} phai > openMin={iv.OpenMin}.";
        if (iv.CloseMin > iv.OpenMin + MinutesPerDay)
            return $"closeMin={iv.CloseMin} vuot openMin+1440={iv.OpenMin + MinutesPerDay} (toi da 24h/lan mo).";
        return null;
    }

    public IReadOnlyList<OpeningInterval> Intervals => _intervals;

    /// <summary>Mo cua tai <paramref name="minuteOfDay"/> cua ngay <paramref name="day"/> (Day = <c>GameClock.Day</c>).</summary>
    public bool IsOpen(int day, int minuteOfDay)
    {
        if (day < 0) throw new ArgumentOutOfRangeException(nameof(day), day, "day khong duoc am.");
        if ((uint)minuteOfDay >= MinutesPerDay) throw new ArgumentOutOfRangeException(nameof(minuteOfDay), minuteOfDay, "minuteOfDay phai trong [0,1439].");
        return _openMask[(day % DaysPerWeek) * MinutesPerDay + minuteOfDay];
    }

    /// <summary>Mo cua tai tick tuyet doi (Tick -&gt; Day/MinuteOfDay theo <c>GameCalendar</c>).</summary>
    public bool IsOpenAtTick(long tick)
        => IsOpen((int)Time.GameCalendar.DayIndex(tick), Time.GameCalendar.TickOfDay(tick));

    /// <summary>
    /// Tick DAU TIEN &gt; <paramref name="tick"/> ma trang thai mo/dong doi (de UI "mo cua sau X" bang phep tru 2 so nguyen, Sec 20.4A bang kenh);
    /// -1 neu lich khong bao gio doi (luon mo hoac luon dong). Quet toi da 1 tuan.
    /// </summary>
    public long NextToggleTick(long tick)
    {
        bool now = IsOpenAtTick(tick);
        for (int i = 1; i <= WeekMinutes; i++)
        {
            if (IsOpenAtTick(tick + i) != now) return tick + i;
        }
        return -1;
    }
}
