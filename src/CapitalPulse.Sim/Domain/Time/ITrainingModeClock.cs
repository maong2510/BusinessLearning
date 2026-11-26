namespace CapitalPulse.Sim.Domain.Time;

/// <summary>
/// Toc do dong ho tap lai (che do choi don, DEC-012/058). Doc lap hoan toan voi
/// <see cref="OnlineShardClock.RealSecondsPerTickConst"/> cua shard online -- KHONG co gia tri nao
/// anh xa 1-1 giua 2 thang nay (01_economic_model_spec/04_technical_architecture_spec Sec 3.1:
/// "'1x' o day dung RealSecondsPerTick RIENG cua tap lai").
/// </summary>
public enum TrainingClockSpeed
{
    Paused = 0,
    X1 = 1,
    X2 = 2,
    X4 = 4,
    X8 = 8,
    X32 = 32,
}

/// <summary>
/// Dong ho che do tap lai -- interface TACH BIET voi <see cref="IOnlineShardClock"/>, khong ke
/// thua chung, khong dung lai hang so RealSecondsPerTick cua shard (dung yeu cau nhiem vu: "interface
/// tach biet, khong tron 2 co che"). Ho tro Pause/1x/2x/4x/8x/32x (Sec 3.1 bang toc do) va catch-up
/// policy INV-TIME-01 (MaxTicksPerFrame = 24, Sec 3.1).
/// </summary>
public interface ITrainingModeClock
{
    TrainingClockSpeed Speed { get; set; }

    /// <summary>So giay thuc cho 1 tick game O TOC DO HIEN TAI. Paused tra ve null (khong advance).</summary>
    double? RealSecondsPerTick { get; }

    GameTimestamp ToCalendar(long tick);
}

/// <summary>
/// Implementation tap lai. Hang so goc "1x = 1,0 giay thuc/tick" da duoc CHOT CHINH THUC la
/// DEC-088 (01_economic_model_spec.md Sec 1.1) -- Chuyen gia Kinh te tinh lai doc lap tu
/// 04_technical_architecture_spec.md Sec 9 (nightly soak: "6 thang game (259.200 tick) lien tuc o
/// che do tap lai toc do 32x (~2,25 gio thuc)"):
///   2,25 gio = 8.100 giay thuc; 259.200 tick / 8.100 giay = 32 tick/giay o 32x (chia het, khong du)
///   => o 1x: 259.200 tick / (8.100 x 32) giay = 1 tick/giay => RealSecondsPerTick(1x) = 1,0 giay.
/// Ket qua khop dung, khong lech, voi gia tri Tech Lead da tam dung truoc khi co DEC-088 -- khong
/// can sua gia tri, chi xac nhan lai nguon quyet dinh.
/// </summary>
public sealed class TrainingModeClock : ITrainingModeClock
{
    /// <summary>DEC-088 (01_economic_model_spec.md Sec 1.1) -- xem XML doc cua class. Dung double
    /// vi day la tham so dieu do (pacing) cua host/UI, KHONG phai logic kinh te trong
    /// Sim.Economics -- quy tac "khong float" (D-03) chi ap dung cho tien/cong thuc kinh te, khong
    /// ap dung cho tham so dieu do thoi gian thuc.</summary>
    public const double BaseRealSecondsPerTickAt1X = 1.0;

    /// <summary>INV-TIME-01 (Sec 3.1): van an toan chi cho che do tap lai, khong anh huong ket qua
    /// mo phong, chi anh huong thoi gian thuc de dat toi tick N.</summary>
    public const int MaxTicksPerFrame = 24;

    public TrainingClockSpeed Speed { get; set; } = TrainingClockSpeed.X1;

    public double? RealSecondsPerTick => Speed == TrainingClockSpeed.Paused
        ? null
        : BaseRealSecondsPerTickAt1X / (int)Speed;

    public GameTimestamp ToCalendar(long tick) => GameCalendar.At(tick);
}
