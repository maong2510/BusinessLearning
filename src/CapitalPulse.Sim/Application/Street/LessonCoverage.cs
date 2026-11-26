using CapitalPulse.Sim.Domain.Simulation;
using CapitalPulse.Sim.Domain.Street;

namespace CapitalPulse.Sim.Application.Street;

/// <summary>Dai tai dinh (rho_dinh) cua 1 ngay de do phu bai hoc: <b>Low</b> (&lt; 70%: "KHONG nen them nguoi", Eco 18.10.4 dong bay lo), <b>Mid</b> (70-&lt;80%: quanh hoa von ~75%), <b>High</b> (&gt;= 80%: "nen them nguoi").
/// [VS1.6] Ranh High doi tu 90% xuong <b>80%</b> theo yeu cau dieu phoi VS1.6 (04 Sec 20.4B). [VS1.6B] Ranh Low 70% / Mid [70%;80%) / High &gt;= 80% da duoc Economist XAC NHAN
/// (<c>01</c> v0.10.7 Sec 18.12.8, C-89: dung lop L/M/H cua 18.11.3; dau lai rong o hai ranh giu ca khi CM fixture 32.002,5 d &lt; 34.500 d).</summary>
public enum LoadBand : byte { Low = 0, Mid = 1, High = 2 }

/// <summary>
/// <b>Telemetry phu bai hoc theo nguoi choi</b> (DEC-166; Brief #09 Phu luc C): bo dem TONG HOP cho MOT cong ty -- da gap INC nao, o ngay thuoc dai rho_dinh nao, phan hoi ra sao. KHONG luu su kien/khach/tien/thoi gian that,
/// khong dinh danh ngoai <c>CompanyId</c> (khoa gom nhom). Ham thuan tren du lieu Sim (<c>SimEvent</c> IncidentStarted/Resolved + rho_dinh cua ngay), khong float, khong I/O; vao telemetry/KPI o VS1.8, KHONG vao <c>StateHash</c>.
/// </summary>
public sealed class LessonCoverage(long companyId)
{
    public long CompanyId { get; } = companyId;
    /// <summary>So ngay da quan sat theo dai tai.</summary>
    public long[] DaysByBand { get; } = new long[3];
    /// <summary>So lan <c>IncidentStarted</c> theo <c>defCode</c> (INC-xx, 1..9).</summary>
    public long[] StartedByIncident { get; } = new long[10];
    /// <summary>So lan INC-01 bat dau theo dai tai cua NGAY do (ca hai bai hoc: Low = "khong nen thue", High = "nen thue").</summary>
    public long[] Inc01StartedByBand { get; } = new long[3];
    /// <summary>So <c>IncidentResolved</c> theo resolution (1 Player, 2 Auto, 3 Expired).</summary>
    public long[] ResolvedByResolution { get; } = new long[4];
    /// <summary>INC-01 ket thuc kieu Player trong ngay thuoc dai tai nao (nguoi choi da thu don bay trong dai do).</summary>
    public long[] Inc01PlayerByBand { get; } = new long[3];

    private LoadBand _band = LoadBand.Low;
    private readonly Dictionary<uint, byte> _openInc01Band = [];

    /// <summary>Dai tai tu rho_dinh (bps; 10.000 = 100%).</summary>
    public static LoadBand BandOf(int peakRhoBps) => peakRhoBps < LowUpperBps ? LoadBand.Low : peakRhoBps < HighFromBps ? LoadBand.Mid : LoadBand.High;

    /// <summary>Ranh tren dai Low (bps, loai tru): 7.000 = 70% (Eco 18.12.8 / 18.11.3, C-89).</summary>
    public const int LowUpperBps = 7_000;
    /// <summary>[VS1.6] Ranh duoi dai High (bps, bao gom): 8.000 = 80% (truoc VS1.6: 9.000).</summary>
    public const int HighFromBps = 8_000;

    /// <summary>Goi o dau moi ngay game (rho_dinh cua ngay do, vd <see cref="StreetEngine.PeakUtilizationBps"/>).</summary>
    public void ObserveDayStart(int peakRhoBps)
    {
        _band = BandOf(peakRhoBps);
        DaysByBand[(int)_band]++;
    }

    /// <summary>Quan sat 1 su kien Sim; chi dung <c>IncidentStarted</c> (20) va <c>IncidentResolved</c> (22), bo qua con lai.</summary>
    public void Observe(in SimEvent e)
    {
        if (e.Code == StreetEventCodes.IncidentStarted)
        {
            int def = (int)e.Arg1;
            if ((uint)def >= (uint)StartedByIncident.Length) return;
            StartedByIncident[def]++;
            if (def == 1) { Inc01StartedByBand[(int)_band]++; _openInc01Band[(uint)e.Arg0] = (byte)_band; }
        }
        else if (e.Code == StreetEventCodes.IncidentResolved)
        {
            int res = (int)e.Arg1;
            if ((uint)res < (uint)ResolvedByResolution.Length) ResolvedByResolution[res]++;
            if (_openInc01Band.Remove((uint)e.Arg0, out byte band) && res == 1) Inc01PlayerByBand[band]++;
        }
    }

    /// <summary>Da gap INC-01 o ngay tai THAP (bai hoc "khong nen them nguoi" co co hoi xuat hien).</summary>
    public bool MetShouldNotAddLesson => Inc01StartedByBand[(int)LoadBand.Low] > 0;
    /// <summary>Da gap INC-01 o ngay tai CAO (bai hoc "nen them nguoi").</summary>
    public bool MetShouldAddLesson => Inc01StartedByBand[(int)LoadBand.High] > 0;
    /// <summary>Da gap CA HAI bai hoc doi lap (DEC-166).</summary>
    public bool MetBothLessons => MetShouldNotAddLesson && MetShouldAddLesson;
}
