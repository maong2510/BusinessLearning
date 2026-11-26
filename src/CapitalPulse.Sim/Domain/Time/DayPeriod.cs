namespace CapitalPulse.Sim.Domain.Time;

/// <summary>4 buoi trong ngay (04_technical_architecture_spec.md Sec 20.4A, DEC-141; Eco-DEC-120 o
/// 01_economic_model_spec.md Sec 18.7.1). Ma wire BYTE co dinh: Sang=0, Trua=1, Chieu=2, Toi=3
/// (khop <c>PeriodChanged.period</c>, Sec 20.8). Buoi la NHAN gop gio, khong phai bien nhu cau (18.7).</summary>
public enum DayPeriod : byte
{
    Morning = 0,
    Noon = 1,
    Afternoon = 2,
    Evening = 3,
}
