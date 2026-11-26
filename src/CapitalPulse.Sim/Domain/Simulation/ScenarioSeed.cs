using CapitalPulse.Sim.Domain.Primitives;

namespace CapitalPulse.Sim.Domain.Simulation;

/// <summary>Luong ngau nhien cua kich ban theo cong ty (hop dong: chi THEM O CUOI). Tach luong de them 1 luong moi khong doi chuoi cu.</summary>
public enum ScenarioStream : byte
{
    /// <summary>Hat giong goc cua cong ty (dung lam <c>worldSeed</c> cua Street o che do S).</summary>
    Base = 0,
    /// <summary>Muc tai/mua/ngay (Economist: phan phoi rho_dinh theo nguoi choi va thoi diem) -- dung khi co mo hinh phan phoi tai (VS1.8).</summary>
    Load = 1,
    /// <summary>Thu tu/thoi diem bat su co cua bo dieu phoi giao duc (chi doi THU TU/THOI DIEM, khong doi hazard, E-12).</summary>
    Incident = 2,
}

/// <summary>
/// <b>Dan xuat hat giong kich ban che do S theo (worldSeed, companyId, stream, tick)</b> (Brief #09 Phu luc C, DEC-165; 04 Sec 20.4B). Ham THUAN, khong trang thai, khong float, khong doc dong ho may,
/// khong phu thuoc thu tu ket noi/thu tu xu ly: <c>Mix(Mix(Mix(Mix(worldSeed ^ Domain) + companyId) + stream) + tick)</c> voi <see cref="SplitMix64.Mix"/> (cung ho ham voi <see cref="SplitMix64.Derive"/> va
/// <c>CounterRng</c>). <b>Hop dong:</b> cung dau vao =&gt; cung ket qua tren moi may/tien trinh; cong ty khac / tick khac / luong khac =&gt; chuoi khac. Hang <see cref="Domain"/> tach mien khoi <c>SplitMix64.Derive(worldSeed, i)</c>
/// (cac stream RNG cua <c>RngStreams</c>) de hat giong cong ty khong trung hat giong stream the gioi. Doi hang so/cong thuc = doi moi hat giong (golden/ruleset moi).
/// <para><b>Cach dung:</b> shard tao Street cua cong ty <c>c</c> bang <c>WorldState.CreateSeeded(ScenarioSeed.ForCompany(worldSeed, c), tick)</c> (che do S = choi that); mot "thoi diem" (dau ngay game, sau tai lai) co the lay
/// <see cref="ForMoment"/> de gieo lai phan kich ban ma KHONG pha tai lap. Che do D (oracle/golden) KHONG dung ham nay: giu hat giong co dinh (VS1.1-VS1.5 golden khong doi).</para>
/// </summary>
public static class ScenarioSeed
{
    /// <summary>Hang tach mien ("SCEN" ASCII) -- khong dung lam seed.</summary>
    public const ulong Domain = 0x5343_454E_0000_0001UL;

    public static ulong Derive(ulong worldSeed, long companyId, ScenarioStream stream, long tick)
    {
        unchecked
        {
            return SplitMix64.Mix(SplitMix64.Mix(SplitMix64.Mix(SplitMix64.Mix(worldSeed ^ Domain) + (ulong)companyId) + (ulong)stream) + (ulong)tick);
        }
    }

    /// <summary>Hat giong goc cua cong ty (khong doi theo thoi gian): <c>Derive(worldSeed, companyId, Base, 0)</c>.</summary>
    public static ulong ForCompany(ulong worldSeed, long companyId) => Derive(worldSeed, companyId, ScenarioStream.Base, 0);

    /// <summary>Hat giong cua cong ty tai 1 thoi diem (tick) -- dau ngay game, sau tai lai: <c>Derive(worldSeed, companyId, Base, tick)</c>.</summary>
    public static ulong ForMoment(ulong worldSeed, long companyId, long tick) => Derive(worldSeed, companyId, ScenarioStream.Base, tick);

    /// <summary>Hat giong cua <b>ngay game</b> <paramref name="day"/> (tick dau ngay = <c>day x 1440</c>).</summary>
    public static ulong ForDay(ulong worldSeed, long companyId, long day, ScenarioStream stream = ScenarioStream.Base)
        => Derive(worldSeed, companyId, stream, checked(day * Time.GameCalendar.TicksPerGameDay));
}
