namespace CapitalPulse.Sim.Domain.Time;

/// <summary>
/// Anh xa <c>minuteOfDay</c> -> <see cref="DayPeriod"/>: HAM THUAN cua 4 ranh gioi cau hinh
/// (<c>startMinutes[4]</c>), KHONG hard-code trong logic (04_technical_architecture_spec.md Sec 20.4A,
/// DEC-141; Brief #09 DEC-115 "Economist chot cuoi" -> Eco-DEC-120, 01_economic_model_spec.md 18.7.1 + 18.8.6).
///
/// <para><b>Mac dinh (Economist chot cuoi, 18.8.6):</b> Sang 05:00-10:59 (start 300), Trua 11:00-13:59 (660),
/// Chieu 14:00-17:59 (840), Toi 18:00-04:59 (1080; <b>vat qua nua dem</b>: phut &lt; start[0] thuoc Toi).</para>
///
/// <para><b>Rang buoc cau hinh (V-18-6, 18.7.1):</b> dung 4 moc, tang NGAT, moi moc trong [0,1439] va lech
/// toi da +-<see cref="MaxShiftFromDefaultMinutes"/> phut so voi mac dinh (phu kin 24h khong chong lan). Vi pham
/// -&gt; <see cref="ArgumentException"/>. Doi ranh gioi = doi golden (vao rulesetVersion, Sec 3.5.3) nhung KHONG doi
/// nhu cau/Ledger (buoi chi la nhan, 18.7.1).</para>
///
/// <para>Bat bien: moi minuteOfDay trong [0,1439] thuoc DUNG 1 buoi (bang tra 1440 dung tai ham tao,
/// <see cref="Of"/> la O(1); co test exhaustive 1440 gia tri).</para>
/// </summary>
public sealed class DayPeriodPolicy
{
    public const int MinutesPerDay = GameCalendar.TicksPerGameDay; // 1 tick = 1 phut game (DEC-056/057)
    public const int PeriodCount = 4;
    /// <summary>Moi moc duoc dich toi da +-60 phut so voi mac dinh (V-18-6, 01 Sec 18.7.1).</summary>
    public const int MaxShiftFromDefaultMinutes = 60;

    private static readonly int[] DefaultStartMinutes = [300, 660, 840, 1080];

    /// <summary>Mac dinh Economist chot: 05:00 / 11:00 / 14:00 / 18:00.</summary>
    public static DayPeriodPolicy Default { get; } = new(DefaultStartMinutes);

    private readonly int[] _startMinutes;
    private readonly byte[] _lookup;

    /// <param name="startMinutes">4 moc bat dau [Sang, Trua, Chieu, Toi], tang ngat, 0..1439, lech &lt;= 60 phut so mac dinh.</param>
    public DayPeriodPolicy(ReadOnlySpan<int> startMinutes)
    {
        if (startMinutes.Length != PeriodCount)
            throw new ArgumentException($"startMinutes phai co dung {PeriodCount} phan tu (Sang/Trua/Chieu/Toi).", nameof(startMinutes));

        for (int i = 0; i < PeriodCount; i++)
        {
            if (startMinutes[i] < 0 || startMinutes[i] >= MinutesPerDay)
                throw new ArgumentException($"startMinutes[{i}]={startMinutes[i]} ngoai [0,{MinutesPerDay - 1}].", nameof(startMinutes));
            if (i > 0 && startMinutes[i] <= startMinutes[i - 1])
                throw new ArgumentException("startMinutes phai tang NGAT (V-18-6: phu kin 24h, khong chong lan).", nameof(startMinutes));
            if (Math.Abs(startMinutes[i] - DefaultStartMinutes[i]) > MaxShiftFromDefaultMinutes)
                throw new ArgumentException(
                    $"startMinutes[{i}]={startMinutes[i]} lech qua +-{MaxShiftFromDefaultMinutes} phut so mac dinh {DefaultStartMinutes[i]} (V-18-6, 01 Sec 18.7.1).",
                    nameof(startMinutes));
        }

        _startMinutes = startMinutes.ToArray();
        _lookup = new byte[MinutesPerDay];
        for (int m = 0; m < MinutesPerDay; m++)
        {
            // Buoi cua moc bat dau lon nhat <= m; neu m < start[0] => Toi (vat qua nua dem).
            byte period = (byte)DayPeriod.Evening;
            for (int i = PeriodCount - 1; i >= 0; i--)
            {
                if (_startMinutes[i] <= m) { period = (byte)i; break; }
            }
            _lookup[m] = period;
        }
    }

    /// <summary>Ban sao 4 moc bat dau (de ghi vao Hello/rulesetVersion; khong lo mang noi bo).</summary>
    public int[] StartMinutes() => (int[])_startMinutes.Clone();

    /// <summary>Moc bat dau (phut trong ngay) cua <paramref name="period"/>.</summary>
    public int StartMinuteOf(DayPeriod period)
    {
        int i = (int)period;
        if ((uint)i >= PeriodCount) throw new ArgumentOutOfRangeException(nameof(period));
        return _startMinutes[i];
    }

    /// <summary>Buoi cua <paramref name="minuteOfDay"/> in [0,1439].</summary>
    public DayPeriod Of(int minuteOfDay)
    {
        if ((uint)minuteOfDay >= MinutesPerDay)
            throw new ArgumentOutOfRangeException(nameof(minuteOfDay), minuteOfDay, "minuteOfDay phai trong [0,1439].");
        return (DayPeriod)_lookup[minuteOfDay];
    }
}
