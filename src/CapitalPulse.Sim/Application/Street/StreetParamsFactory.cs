using CapitalPulse.Sim.Domain.Fnb;
using CapitalPulse.Sim.Domain.Street;
using CapitalPulse.Sim.Domain.Simulation;
using CapitalPulse.Sim.Application.Simulation;

namespace CapitalPulse.Sim.Application.Street;

/// <summary>
/// Tham so Street theo <see cref="FnbFormat"/> (Application: doc <see cref="FnbFormatProfile"/> cua Company Operations roi dien vao <see cref="StreetParams"/> -- Street khong biet
/// FnbFormat, Sec 20.1). Nguon: <c>AvgDwellMinutes</c> va <c>PaymentTiming</c> tu <see cref="FnbFormatProfile"/> (DEC-089, Eco 18.3.1/O-6); <c>tau_f</c> = Pr(takeaway|di bo)
/// (Eco 18.3.3 [GIA DINH]: Lau 0,05, Ca phe 0,30, An vat 0,70, Com 0,35, Pho 0,25, Freeform 18/70); <c>lastOrderMinutes</c> (Eco 18.8.5 [GIA DINH]: Lau 45, Com 20, Pho 15, Ca phe 15, An vat 10, Freeform 15).
/// </summary>
public static class StreetParamsFactory
{
    public static StreetParams ForFormat(FnbFormat format, StreetParams? baseParams = null)
    {
        var profile = FnbFormatProfile.Of(format);
        int tau = format switch
        {
            FnbFormat.HotPot => 500,
            FnbFormat.Beverage => 3_000,
            FnbFormat.StreetSnack => 7_000,
            FnbFormat.RiceMeal => 3_500,
            FnbFormat.OfficePho => 2_500,
            FnbFormat.Freeform => 2_571, // 18/70 = 0,2571 (Eco 2.12)
            _ => throw new ArgumentOutOfRangeException(nameof(format)),
        };
        int lastOrder = format switch
        {
            FnbFormat.HotPot => 45,
            FnbFormat.RiceMeal => 20,
            FnbFormat.OfficePho => 15,
            FnbFormat.Beverage => 15,
            FnbFormat.StreetSnack => 10,
            FnbFormat.Freeform => 15,
            _ => throw new ArgumentOutOfRangeException(nameof(format)),
        };
        return (baseParams ?? new StreetParams()) with
        {
            DwellSec = profile.AvgDwellMinutes * 60,
            PaymentTiming = profile.PaymentTiming,
            TakeawayBps = tau,
            LastOrderMinutes = lastOrder,
            StationLayout = profile.StationLayout,
        };
    }
}

/// <summary>
/// Kich ban <b>INC-01</b> de XEM duoc "hang dai + khach bo ve + dem nguoc" (VS1.5/VS1.5B, DEC-147): quan <c>Beverage</c> Khu DH, 1 nhan vien kiem quay (Combined), <b>thu Sau</b> (<c>d = 1,22</c>), che do <b>S</b>
/// (Poisson) + dich vu <b>Erlang-4</b> (CV 0,5, che do choi, Eco 18.5.4 T6) -- cung <c>FixedChoiceModel</c> MNL fixture 16:00 (59,0%). Cua so sinh khach 15:30-17:30. Thoi gian dich vu/kien nhan/bo ve: nhu <see cref="Slice1Scenario"/>.
/// <para><b>Fixture theo Eco 18.10.4 (v0.10.4):</b> <b>F1</b> = <c>N_region = 4, I = 360</c> (<c>SeasonBps = 10.000</c>, khong doi <c>layoutHash</c>) -- NGHIEM THU CO CHE (T19/T20/T21); <b>F2</b> = <c>N_region = 3, I = 450</c>
/// (<see cref="F2SeasonBps"/> = 450/360 = 12.500), thu Sau -- <b>replay day hoc / playtest LO-85 (MAC DINH cua lop nay)</b>; <b>F3</b> = <c>N_region = 2, I = 600</c> (<see cref="F3SeasonBps"/> = 16.667) -- CHI replay trinh dien nang,
/// khong dai dien, khong dung lam oracle. <c>N_region</c> la <b>[GIA DINH]</b> ep co chu dich (doi chi bang rulesetVersion moi).</para>
/// </summary>
public static class Inc01Scenario
{
    /// <summary>Seed chon bang khao sat 400 hat giong o <b>F2</b> (Eco 18.10.4; test <c>StreetIncidentTests</c> kiem bat bien tren hat khac): 1 su co INC-01 duy nhat, khoi dong 15:53 (tick 953), song 50 tick (qua cua so 30 tick
    /// =&gt; mac dinh "khong lam gi" Auto, ket thuc 16:43 khi 10 phut khong con ai bo ve), hang nhin thay dat dinh <b>9 nguoi</b> (&gt;= 6 theo yeu cau Designer), 18 khach bo ve -- de CHU DU AN XEM duoc hang dai + bo ve + dem nguoc.
    /// F3 khong can dung (tim duoc trong 400 hat). Doi seed = golden moi.</summary>
    public const ulong DefaultWorldSeed = 130UL;
    /// <summary>Tick gui phan hoi "goi them nhan vien" o replay bien the <c>inc01_staff</c> (= start + 6 = 959 = 15:59; hieu luc tu dau tick do; Eco 18.10.3 "dong bay o tick 6": ket thuc o tick 969 = k + 10).</summary>
    public const long StaffResponseTick = 959;
    public const long StartTick = 930;    // 15:30 (tick dau tien chay = 930)
    public const long EndTick = 1050;     // 17:30 (khong sinh khach tu day)
    public const long ReplayLastTick = 1110; // 18:30 (replay dung o day, sau khi INC-01 ket thuc)
    public const int FridayDayFactorBps = 12_200; // d = 1,22 (Eco 18.8.7)
    /// <summary>F1 (Eco 18.10.4): <c>N_region = 4, I = 360</c> = layout mau nguyen ban (<c>s = 1</c>).</summary>
    public const int F1SeasonBps = 10_000;
    /// <summary><b>F2 [GIA DINH]</b> (Eco 18.10.4): <c>N_region = 3 =&gt; phi = 1/4 =&gt; I = 1.800 x 1/4 = 450</c>; layout mau (I = 360) nhan <c>s = 450/360 = 1,25</c> (<c>SeasonBps</c>, Eco 18.1.2: <c>I x d x s x omega</c>)
    /// de khong doi <c>layoutHash</c>. Thu Sau (<c>d = 1,22</c>): rho_dinh ~ 0,94, 96% ngay co INC-01, ~3 su co/ngay.</summary>
    public const int F2SeasonBps = 12_500;
    /// <summary><b>F3 [GIA DINH]</b> (ha cap, Eco 18.10.4): <c>N_region = 2</c>, <c>I = 600</c>, <c>s = 600/360 = 1,6667</c>. CHI replay trinh dien nang (rho &gt; 1: "bao hoa", ~6,6 su co/ngay); VS1.5 dung gia tri nay (<c>vs1.5-s</c>).</summary>
    public const int F3SeasonBps = 16_667;

    /// <summary>Tham so kich ban voi <paramref name="seasonBps"/> (F1/F2/F3), cua so sinh khach 15:30-17:30.</summary>
    public static StreetParams Params(int seasonBps)
        => StreetParamsFactory.ForFormat(FnbFormat.Beverage) with
        {
            DemandMode = DemandMode.S, ServiceModel = ServiceTimeModel.Erlang4, DayFactorBps = FridayDayFactorBps, SeasonBps = seasonBps, DemandWindow = (StartTick, EndTick),
        };

    /// <summary>Mac dinh = <b>F2</b> (replay day hoc, Eco 18.10.4 quyet dinh #2).</summary>
    public static StreetParams DefaultParams() => Params(F2SeasonBps);

    public static FixedChoiceModel DefaultChoice() => Slice1Scenario.DefaultChoice();

    public static (SimulationKernel Kernel, StreetEngine Engine) Create(StreetLayout layout, ulong worldSeed = DefaultWorldSeed, StreetParams? parameters = null)
    {
        var engine = new StreetEngine(layout, parameters ?? DefaultParams(), DefaultChoice());
        var kernel = new SimulationKernel(
            pipeline: [new TimeSystem(), engine],
            initialState: WorldState.CreateSeeded(worldSeed, tick: StartTick - 1),
            street: engine.CreateState());
        return (kernel, engine);
    }
}

/// <summary>
/// Kich ban lat cat VS1.3 (04 Sec 20.13: "~10 khach"): quan <c>Beverage</c> Khu DH thu Tu (Eco 18.8.7), che do D, cua so sinh khach 16:00-16:45 (gio dinh, 0,2/phut vao quan),
/// <c>FixedChoiceModel</c> dat tu MNL so nguyen: U_ta = 1,219 + Fit(16h) = 1,219 - 0,305 = 0,914 va U0 = 0,55 (Eco 18.8.7) =&gt; Pr = 59,0% (5.900 bps).
/// Pipeline <c>[TimeSystem, StreetEngine]</c>, state bat dau o tick 959 (tick dau tien chay = 960 = 16:00).
/// </summary>
public static class Slice1Scenario
{
    public const ulong DefaultWorldSeed = 20_251_123UL;
    public const long StartTick = 960;   // 16:00
    public const long EndTick = 1005;    // 16:45 (khong sinh khach tu day)

    public static StreetParams DefaultParams()
        => StreetParamsFactory.ForFormat(FnbFormat.Beverage) with { DemandWindow = (StartTick, EndTick) };

    /// <summary>MNL so nguyen fixture: quan ta U = 914 milli, U0 = 550 milli (Eco 18.8.7, 16:00).</summary>
    public static FixedChoiceModel DefaultChoice() => FixedChoiceModel.FromMnl([1_219 - 305], 550);

    public static (SimulationKernel Kernel, StreetEngine Engine) Create(StreetLayout layout, ulong worldSeed = DefaultWorldSeed, StreetParams? parameters = null)
    {
        var engine = new StreetEngine(layout, parameters ?? DefaultParams(), DefaultChoice());
        var kernel = new SimulationKernel(
            pipeline: [new TimeSystem(), engine],
            initialState: WorldState.CreateSeeded(worldSeed, tick: StartTick - 1),
            street: engine.CreateState());
        return (kernel, engine);
    }
}
