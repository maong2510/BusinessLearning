namespace CapitalPulse.Sim.Domain.Time;

/// <summary>
/// Dong ho shard online (DEC-056/057). TACH BIET HOAN TOAN khoi dong ho tap lai
/// (<see cref="ITrainingModeClock"/>) theo yeu cau khong tron 2 co che. Day KHONG phai thanh phan
/// chay ben trong SimulationKernel.AdvanceTick (Kernel khong doc thoi gian thuc -- xem
/// 04_technical_architecture_spec.md Sec 3.2 "Khong doc thoi gian thuc"); day la tham so/chinh
/// sach ma SimHost (ngoai pham vi code lan nay) dung de quyet dinh KHI NAO goi AdvanceTick.
///
/// Bat bien INV-TIME-03 (Sec 3.1): RealSecondsPerTick la HANG SO compile-time, khong phai remote
/// config -- khong co setter o day.
/// </summary>
public interface IOnlineShardClock
{
    /// <summary>So giay thuc cho 1 tick game = 10 (DEC-057). Co dinh, khong doi giua cac shard
    /// dang chay (INV-TIME-03) -- muon doi phai la 1 shard moi (migration co ke hoach).</summary>
    int RealSecondsPerTick { get; }

    /// <summary>Shard online KHONG duoc tu ha toc do dong ho (bat bien INV-TIME-02): ham tick -></summary>
    GameTimestamp ToCalendar(long tick);
}

/// <summary>Implementation duy nhat cho shard online -- hang so cung theo DEC-057. 1 ngay thuc =
/// 6 ngay game (DEC-056) la HE QUA cua REAL_SECONDS_PER_TICK=10 (1440 tick/ngay x 10s = 14.400s =
/// 240 phut thuc = 4 gio thuc/ngay game; 24 gio thuc / 4 gio thuc-moi-ngay-game = 6 ngay game/ngay thuc).</summary>
public sealed class OnlineShardClock : IOnlineShardClock
{
    public const int RealSecondsPerTickConst = 10; // DEC-057, INV-TIME-03: hang so compile-time

    public int RealSecondsPerTick => RealSecondsPerTickConst;

    public GameTimestamp ToCalendar(long tick) => GameCalendar.At(tick);
}
