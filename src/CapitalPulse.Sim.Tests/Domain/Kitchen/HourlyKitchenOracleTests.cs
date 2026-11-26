using CapitalPulse.Sim.Domain.Economics;
using CapitalPulse.Sim.Domain.Fnb;
using CapitalPulse.Sim.Domain.Kitchen;
using CapitalPulse.Sim.Domain.Ordering;
using CapitalPulse.Sim.Domain.Primitives;
using CapitalPulse.Sim.Domain.Time;
using CapitalPulse.Sim.Tests.Domain.Economics;

namespace CapitalPulse.Sim.Tests.Domain.Kitchen;

/// <summary>
/// VS1.5 (04 Sec 20.5.1; Eco 18.5.3, 18.5.4): <see cref="HourlyKitchenOracle"/> (cong suat THEO GIO) + doi chieu voi <see cref="KitchenCapacityCalculator"/> (oracle tai phang / can tren).
/// T7 (tai phang, vi mo = <see cref="KitchenQueue"/> that), T8-lite (L_H &lt;= L_m, vi du Lau 18-21h ~ 930 don/thang), T12 (oracle theo buoi cho L_buoi = 0 &lt; L_H), c_kitchen hieu chinh dinh (Lau 45, An vat 5,19 -&gt; 6),
/// A/B (Sec 20.5.1 tang A: CapacityDemand/rho micro = calculator, 0 sai khac).
/// </summary>
public class HourlyKitchenOracleTests(Xunit.Abstractions.ITestOutputHelper output)
{
    private const long Micro = 1_000_000;

    // ---------------------------------------------------------------- c_kitchen,f (Eco 18.5.3)
    [Fact]
    public void KitchenSlots_PeakCorrected_HotPot45_StreetSnack5p19Rounded6()
    {
        var hotpot = FnbFormatProfile.Of(FnbFormat.HotPot);
        long dHotPot = KitchenSlotsFormula.PeakDemandPerHourMilli(4_500, hotpot.PeakConcentrationBps, peakHours: 3, daysPerMonth: 30);
        Assert.Equal(30_000, dHotPot);                                                                   // D = 4.500 x 60% / (3 x 30) = 30 don/gio
        long cMilli = KitchenSlotsFormula.RequiredSlotsMilli(dHotPot, hotpot.TPrepDineInSec, (int)hotpot.KitchenBaseUtilization!.Value.Bps);
        Assert.Equal(45_000, cMilli);                                                                    // c = 30 / (1,00 x 60/90) = 45
        Assert.Equal(45, KitchenSlotsFormula.RoundedUpSlots(cMilli));

        var snack = FnbFormatProfile.Of(FnbFormat.StreetSnack);
        long dSnack = KitchenSlotsFormula.PeakDemandPerHourMilli(4_500, snack.PeakConcentrationBps, peakHours: 5, daysPerMonth: 30);
        Assert.Equal(13_500, dSnack);                                                                    // 4.500 x 45% / (5 x 30) = 13,5
        long cs = KitchenSlotsFormula.RequiredSlotsMilli(dSnack, snack.TPrepDineInSec, (int)snack.KitchenBaseUtilization!.Value.Bps);
        Assert.InRange(cs, 5_190, 5_195);                                                                // 13,5 / (0,65 x 4) = 5,19
        Assert.Equal(6, KitchenSlotsFormula.RoundedUpSlots(cs));                                         // nguyen hoa len 6: nguon dung sai T7 (Eco 18.5.4)
        Assert.Equal(30_000_000, KitchenSlotsFormula.CapacityPerHourMicro(45, hotpot.TPrepDineInSec));  // C = 30 don/gio
    }

    [Fact]
    public void TPrepDineInSec_PerEco176_Table()
    {
        Assert.Equal(5_400, FnbFormatProfile.Of(FnbFormat.HotPot).TPrepDineInSec);
        Assert.Equal(150, FnbFormatProfile.Of(FnbFormat.Beverage).TPrepDineInSec);       // 2,5 phut = t_s^eff 1,957 + t_c 0,55
        Assert.Equal(900, FnbFormatProfile.Of(FnbFormat.StreetSnack).TPrepDineInSec);
        Assert.Equal(1_500, FnbFormatProfile.Of(FnbFormat.RiceMeal).TPrepDineInSec);
        Assert.Equal(1_080, FnbFormatProfile.Of(FnbFormat.OfficePho).TPrepDineInSec);
        Assert.Equal(0, FnbFormatProfile.Of(FnbFormat.Freeform).TPrepDineInSec);         // N/A (17.6.2 dong cuoi)
    }

    // ---------------------------------------------------------------- vi du Eco 18.5.3: Lau 140%, hinh chu nhat 18-21h
    private static (long[] high, long[] low) HotPotRectangular()
    {
        // dine-in lap day C = 30 don/gio trong cua so 18-21h; ngoai cua so: 40% con lai cua 4.500/thang tren 9 gio mo con lai (11-18h, 21-23h)
        var high = new long[24]; var low = new long[24];
        for (int h = 18; h < 21; h++) high[h] = 30 * Micro;
        long outsideHigh = 1_800L * Micro / 30 / 9;           // 1.800 luot/thang ngoai cua so / 30 ngay / 9 gio
        long outsideLow = 720L * Micro / 30 / 9;              // 40% cua 1.800 don giao hang ngoai cua so
        for (int h = 11; h < 23; h++) if (h is < 18 or >= 21) { high[h] = outsideHigh; low[h] = outsideLow; }
        for (int h = 18; h < 21; h++) low[h] = 12 * Micro;   // a_L = 12 don/gio: 1.800 x 60% / (3 gio x 30 ngay)
        return (high, low);
    }

    [Fact]
    public void T8lite_HotPotExpansion_HourlyLoss_About31PerDay_930PerMonth_BelowMonthlyUpperBound()
    {
        var (high, low) = HotPotRectangular();
        long c = KitchenSlotsFormula.CapacityPerHourMicro(45, 5_400);   // 30 don/gio
        var r = HourlyKitchenOracle.ComputeDay(high, low, c, tCancelMinutes: 25, openFromMinute: 11 * 60, openToMinute: 23 * 60);

        // ky vong dong (Eco 18.5.3 quy dinh 3): a_L x (|W| - T_cancel/60) = 12 x (3 - 25/60) = 31,0 don/ngay; oracle phut roi rac (tuoi >= 25' bi huy) cho 12 x 156/60 = 31,2
        output.WriteLine($"T8-lite: LowLostMicro={r.LowLostMicro} (= {r.LowLostMicro / 1e6:F3} don/ngay); LowLostOrders={r.LowLostOrders}");
        Assert.InRange(r.LowLostMicro, 30_800_000, 31_300_000);
        Assert.InRange(r.LowLostOrders, 31, 31);
        long month = r.LowLostMicro * 30 / Micro;
        Assert.InRange(month, 924, 940);                                // ~930 don/thang (Eco)
        Assert.All(r.LowLostByHourMicro.Select((v, h) => (v, h)).Where(x => x.h is < 18 or > 20), x => Assert.Equal(0, x.v)); // chi mat o cua so dinh 18-21h

        // CMLoss ~ 930 x 51.537,5 d = 47.929.875 d <= 92.767.500 d (calculator cap thang, Eco 17.6.5): dinh ly L_H <= L_m
        long cm = 51_537; // lam tron xuong tung don (don vi VND nguyen); sai khac so voi 51.537,5 < 0,001%
        long lossH = month * cm;
        Assert.InRange(lossH, 47_000_000, 49_000_000);
        long lossMonthly = 1_800L * 51_537;                                  // 92.766.600 d (calculator, tai phang; oracle thap phan 92.767.500)
        Assert.True(lossH <= 92_767_500 && lossMonthly >= lossH);
    }

    [Fact]
    public void HotPotExpansion_CalculatorGivesFlatUpperBound_1800Orders_92767500()
    {
        var cmDelivery = new MarginBasedCalculator().ComputeContributionMargin(MarginBasedCalculatorTests.HotPotInputs(), OrderChannel.Delivery);
        var r = new KitchenCapacityCalculator().Calculate(FnbFormat.HotPot, 4_500, new KitchenOrderVolume(4_500, 0, 1_800), Money.Zero(CurrencyCode.VND), cmDelivery);
        Assert.Equal(1_800, r.DeliveryOrdersMissed);                        // tai phang: mat het (Eco 17.6.5)
        Assert.Equal(92_766_600L, r.DeliveryCmLoss.MinorUnits);                  // = 1.800 x 51.537 d (Money lam tron; oracle thap phan 92.767.500 d, lech <= 1.800 d) -- calculator cap thang van dung
    }

    [Fact]
    public void T12_PeriodAveragedProfile_GivesZeroLoss_HourlyProfileDoesNot_NeverUsePeriodForCapacity()
    {
        var (high, low) = HotPotRectangular();
        long c = KitchenSlotsFormula.CapacityPerHourMicro(45, 5_400);
        var hourly = HourlyKitchenOracle.ComputeDay(high, low, c, 25, 660, 1_380);
        var policy = DayPeriodPolicy.Default.StartMinutes();             // 05:00 / 11:00 / 14:00 / 18:00
        var highP = HourlyKitchenOracle.AverageByPeriod(high, policy);
        var lowP = HourlyKitchenOracle.AverageByPeriod(low, policy);
        // trung binh buoi Toi (18:00-04:59 = 11 gio) lam phang dinh 18-21h thanh ~ 8,2 don/gio << C=30 => khong mat gi
        var byPeriod = HourlyKitchenOracle.ComputeDay(highP, lowP, c, 25, 660, 1_380);
        Assert.Equal(0, byPeriod.LowLostMicro);                          // L_buoi = 0
        Assert.True(hourly.LowLostMicro > 30_000_000);                   // L_H ~ 31/ngay
        Assert.True(byPeriod.LowLostMicro < hourly.LowLostMicro);        // oracle theo buoi bo sot dinh => KHONG dung tinh cong suat (18.7.6, T12)
        Assert.Equal(24, highP.Length);
    }

    [Fact]
    public void FlatProfile_HourlyOracleEqualsUpperBound_Theorem_LH_LessEqualLm_DinhLyTaiPhang()
    {
        // Dau bang cua dinh ly (Eco 18.5.3): tai phang s_hr = s_max => L_H = L_m. Phang 16 gio (06-22h), dine-in = C, giao hang 4 don/gio.
        var high = new long[24]; var low = new long[24];
        for (int h = 6; h < 22; h++) { high[h] = 10 * Micro; low[h] = 4 * Micro; }
        var r = HourlyKitchenOracle.ComputeDay(high, low, 10 * Micro, 25, 360, 1_320);
        long arrivals = 4L * 16 * Micro;
        // L_m (tai phang) = arrivals; L_H = arrivals x (1 - 25/960) (Eco 18.5.3 quy dinh 4: don den trong T_cancel cuoi ngay con duoc phuc vu khi dinh qua)
        Assert.InRange(r.LowLostMicro, arrivals * 97 / 100, arrivals);
        Assert.True(r.LowLostMicro <= arrivals);
        long expected = arrivals * (960 - 25) / 960;
        Assert.InRange(r.LowLostMicro, expected - 700_000, expected + 700_000);
    }

    [Fact]
    public void LowTraffic_NoOverflow_NoLoss_AndInputValidation()
    {
        var high = new long[24]; var low = new long[24];
        for (int h = 6; h < 22; h++) { high[h] = 3 * Micro; low[h] = 2 * Micro; }
        var r = HourlyKitchenOracle.ComputeDay(high, low, 10 * Micro, 25, 360, 1_320);
        Assert.Equal(0, r.LowLostMicro);
        Assert.Equal(0, r.HighUnservedMicro);
        Assert.Equal(16 * 2 * Micro, r.LowServedMicro);
        Assert.Throws<ArgumentException>(() => HourlyKitchenOracle.ComputeDay(new long[23], low, 1, 25));
        Assert.Throws<ArgumentOutOfRangeException>(() => HourlyKitchenOracle.ComputeDay(high, low, 1, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => HourlyKitchenOracle.ComputeDay(high, low, 1, 25, 800, 700));
    }

    // ---------------------------------------------------------------- T7: tai phang, vi mo = KitchenQueue that
    [Fact]
    public void T7_FlatLoad_HotPotExpansion_MicroMiss_Is1800Times0p974_Within3Percent_CalculatorGives1800()
    {
        // Chuan hoa 1 slot (Eco 18.5.4 T7: "nguyen hoa c_kitchen la nguon dung sai"): bep co dung CapacityMax = 150 luot dine-in/ngay (t_prep 384 s = 6,4 phut x 150 = 960 phut mo cua),
        // dine-in 150/ngay (moi 384 s) => rho = 100% (tai phang, Omega = 0 cho dine-in); giao hang cong them 60/ngay (= 1.800/thang, moi 960 s), T_cancel = 25' = 1.500 s, DineInPriority.
        const int openSec = 960 * 60, prep = 384, cancel = 1_500;
        var q = new KitchenQueue(1, slots: 1, KitchenPriorityPolicy.DineInPriority, tCancelSec: cancel);
        uint id = 0; int deliverySeen = 0, deliveryStarted = 0, dineStarted = 0;
        var startedDelivery = new HashSet<uint>(); Span<uint> doneBuf = stackalloc uint[2];
        for (int t = 0; t < openSec + 4_000; t++)
        {
            q.CompleteDue(t, doneBuf);
            q.ExpireOverdueDelivery(t);
            if (t < openSec && t % prep == 0) q.Enqueue(new PrepTicket(++id, id, 1, OrderChannel.DineIn, t, prep, 10_000, null));
            if (t < openSec && t % 960 == 0) { q.Enqueue(new PrepTicket(++id, id, 1, OrderChannel.Delivery, t, prep, 10_000, null)); deliverySeen++; }
            while (q.TryStartNext(t, out var ps))
            {
                if (ps.Ticket.Channel == OrderChannel.Delivery) { deliveryStarted++; startedDelivery.Add(ps.Ticket.TicketId); } else dineStarted++;
            }
        }
        Assert.Equal(60, deliverySeen);
        Assert.Equal(150, dineStarted);                                  // dine-in khong mat (uu tien)
        int missPerDay = deliverySeen - deliveryStarted;
        long missMonth = missPerDay * 30L;
        double ratio = missMonth / 1800.0; output.WriteLine($"T7: giao hang den {deliverySeen}/ngay, bat dau {deliveryStarted}, miss {missPerDay}/ngay = {missMonth}/thang (ky vong dong {1800.0 * (1 - 25.0 / 960):F1}); dine-in bat dau {dineStarted}");
        Assert.InRange(missMonth, 1_800 * 970 / 1000, 1_800 * 980 / 1000 + 30);   // he so 1 - T_cancel/(60 H_open) = 0,974 ~ 1.753 (+-3%: 1.701..1.806)
        Assert.InRange(missMonth, 1_701, 1_806);
        Assert.True(ratio < 1.0, "micro phai THAP hon calculator (1.800): don den trong T_cancel cuoi ngay con duoc phuc vu");
        // calculator van cho 1.800 (HotPotExpansion_Calculator...), chenh co giai thich: 1 - 25/960 = 0,974
        Assert.InRange(1_800.0 * (1 - 25.0 / 960), 1_753, 1_754);
    }
}
