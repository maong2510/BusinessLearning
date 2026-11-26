using CapitalPulse.Sim.Application.Street;
using CapitalPulse.Sim.Domain.Street;

namespace CapitalPulse.Sim.Tests.Support;

/// <summary>
/// Mo hinh chon quan THEO GIO cua fixture Beverage Khu DH (Eco 18.8.7 / 18.2c: <c>U_ta = 1,219 + Fit(h)</c>, <c>U_0 = 0,55</c>, MNL so nguyen): bang <c>Fit(h)</c> (milli) cho quan duy nhat; gio dong cua Fit = -3.000.
/// Tai 16:00 = 914 milli =&gt; 59,0% (khop <see cref="Slice1Scenario.DefaultChoice"/>). Dung cho nghiem thu T20/T21 CA NGAY (oracle Eco 18.10.4 mo phong theo gio); replay F2 (15:30-17:30) dung <c>FixedChoiceModel</c> 59% nhu VS1.5.
/// Bang Fit lay tu cong cu doi chieu cua QA (<c>qa3/Inc.cs</c>), da doi chieu o 16:00; <b>[GIA DINH]</b> cho cac gio khac den khi Economist xac nhan bang so.
/// </summary>
public sealed class HourlyFixtureChoice : ICustomerChoiceModel
{
    private static readonly int[] FitMilli = [-3000, -3000, -3000, -3000, -3000, -3000, 1776, 693, 336, 272, 390, 72, -95, 167, 154, -251, -305, -303, -169, -238, -238, 72, -3000, -3000];
    private readonly int[] _bps = new int[24];

    public HourlyFixtureChoice()
    {
        for (int h = 0; h < 24; h++) _bps[h] = IntegerMnl.ProbabilitiesBps([1_219 + FitMilli[h]], 550)[0];
    }

    public int EnterBps(int storeIndex, int hourOfDay) => storeIndex == 0 ? _bps[hourOfDay] : 0;
}
