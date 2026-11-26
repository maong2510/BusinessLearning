using CapitalPulse.Sim.Domain.Primitives;

namespace CapitalPulse.Sim.Domain.Kitchen;

/// <summary>Ket qua 1 ngay cua <see cref="HourlyKitchenOracle.ComputeDay"/>; moi so la <b>micro-don</b> (1e-6 don). <c>LowLostByHour</c> theo gio den cua phieu bi huy.</summary>
public readonly record struct HourlyOracleResult(long HighServedMicro, long HighUnservedMicro, long LowServedMicro, long LowLostMicro, long[] LowLostByHourMicro)
{
    /// <summary>So don lop thap mat/ngay (lam tron gan nhat, de doi chieu "~31 don/ngay").</summary>
    public long LowLostOrders => IntMath.MulDiv(LowLostMicro, 1, 1_000_000, Rounding.HalfAwayFromZero);
}

/// <summary>
/// <b>HourlyKitchenOracle</b> (01 Eco 18.5.3 quy dinh (2)/(3); 04 Sec 20.5 "Lop moi"; VS1.5) -- oracle CONG SUAT THEO GIO (khong theo buoi, khong theo thang):
/// chat long 2 lop uu tien, TUNG TICK (phut), thuan so nguyen, khong float. <b>Tach khoi <see cref="KitchenCapacityCalculator"/></b> (giu nguyen 100%): calculator van la oracle
/// <b>tai phang</b> va <b>can tren</b> (Eco 18.5.3 dinh ly <c>L_H &lt;= L_m</c>); cac test cu Lau -33,1% / An vat +14,8% / 92.767.500 d van dung cho calculator cap thang.
/// <para><b>Mo hinh:</b> moi phut <c>m</c> o gio <c>h = m/60</c> trong gio mo cua <c>[openFromMinute, openToMinute)</c>: lop CAO (dine-in neu <c>DineInPriority</c>) den <c>high[h]</c>, duoc phuc vu truoc toi cong suat <c>C</c>
/// (phan vuot = <c>HighUnserved</c>: ben ngoai oracle nay, la balk dine-in 17.6.4 diem 2); lop THAP (giao hang) den <c>low[h]</c> thanh 1 <b>dot (cohort)</b>, nhan <c>spare = C - high_served</c>
/// theo thu tu cu nhat truoc (= EDF, vi han huy tuyen tinh theo tuoi), dot nao tuoi <c>&gt;= T_cancel</c> phut ma chua phuc vu het thi MAT phan con lai (huy truoc khi bep lam: khong ton <c>c_ing/c_pack</c>).
/// Dot den trong <c>T_cancel</c> cuoi cua gio mo van duoc phuc vu khi dinh qua/het dine-in (he so <c>1 - T_cancel/(60 H_open)</c> o Eco 18.5.3 quy dinh 4).</para>
/// <para>Don vi noi bo: <c>micro-don x 60</c> (== micro-don/gio) nen chia 60 phut KHONG sinh du (chinh xac tuyet doi). Vi du Eco 18.5.3 (Lau 140%, chu nhat 18-21h): 31 don/ngay x 30 = 930 don/thang.</para>
/// </summary>
public static class HourlyKitchenOracle
{
    public const int MinutesPerDay = 1_440;

    /// <param name="highPerHourMicro">24 gia tri: don/gio cua lop cao, don vi micro-don/gio.</param>
    /// <param name="lowPerHourMicro">24 gia tri: don/gio cua lop thap (giao hang).</param>
    /// <param name="capacityPerHourMicro">C = c_kitchen x 60 / t_prep (don/gio, micro-don/gio) -- tinh bang <see cref="KitchenSlotsFormula"/> hoac tu c nguyen.</param>
    /// <param name="tCancelMinutes">T_cancel (Eco 1.4: 25).</param>
    /// <param name="openFromMinute">Phut bat dau nhan don (vd 11:00 = 660).</param>
    /// <param name="openToMinute">Phut ngung (khong sinh don moi); dot da cho van duoc phuc vu toi het T_cancel (dinh dang khong vat qua nua dem).</param>
    public static HourlyOracleResult ComputeDay(IReadOnlyList<long> highPerHourMicro, IReadOnlyList<long> lowPerHourMicro, long capacityPerHourMicro, int tCancelMinutes, int openFromMinute = 0, int openToMinute = MinutesPerDay)
    {
        if (highPerHourMicro.Count != 24 || lowPerHourMicro.Count != 24) throw new ArgumentException("Can dung 24 gia tri theo gio.");
        if (capacityPerHourMicro < 0 || tCancelMinutes < 1) throw new ArgumentOutOfRangeException(nameof(capacityPerHourMicro));
        if (openFromMinute < 0 || openToMinute > MinutesPerDay || openFromMinute >= openToMinute) throw new ArgumentOutOfRangeException(nameof(openFromMinute));

        long highServed = 0, highUnserved = 0, lowServed = 0, lowLost = 0;
        var lostByHour = new long[24];
        // cohort[k] = luong con lai cua dot den o phut (m - k) (k = tuoi). Cap = tCancel (tuoi >= tCancel bi huy truoc khi phuc vu).
        var cohort = new long[tCancelMinutes + 1];
        var cohortHour = new int[tCancelMinutes + 1];

        int end = Math.Min(MinutesPerDay + tCancelMinutes, openToMinute + tCancelMinutes);
        for (int m = openFromMinute; m < end; m++)
        {
            // gia tang tuoi: dich cohort 1 o (tuoi k -> k+1), cohort tuoi >= tCancel bi huy (mat phan con lai)
            long tail = cohort[tCancelMinutes - 1];
            if (tail > 0) { lowLost += tail; lostByHour[cohortHour[tCancelMinutes - 1] % 24] += tail; }
            for (int k = tCancelMinutes - 1; k > 0; k--) { cohort[k] = cohort[k - 1]; cohortHour[k] = cohortHour[k - 1]; }
            cohort[0] = 0; cohortHour[0] = 0;

            bool open = m < openToMinute;
            long highArr = open ? highPerHourMicro[(m / 60) % 24] : 0;
            long lowArr = open ? lowPerHourMicro[(m / 60) % 24] : 0;
            long hs = Math.Min(highArr, capacityPerHourMicro);
            highServed += hs; highUnserved += highArr - hs;
            long spare = capacityPerHourMicro - hs;

            cohort[0] = lowArr; cohortHour[0] = (m / 60) % 24;
            for (int k = tCancelMinutes - 1; k >= 0 && spare > 0; k--) // cu nhat truoc (EDF)
            {
                long take = Math.Min(cohort[k], spare);
                cohort[k] -= take; spare -= take; lowServed += take;
            }
        }
        // het gio: phan con trong cohort chua phuc vu = mat
        for (int k = 0; k < tCancelMinutes; k++)
            if (cohort[k] > 0) { lowLost += cohort[k]; lostByHour[cohortHour[k] % 24] += cohort[k]; }

        // don vi trong: micro-don x 60 (phut) => chia 60 de ra micro-don (chinh xac vi moi so la boi cua 60 khi nhap micro-don/gio... lam tron gan nhat neu khong)
        return new HourlyOracleResult(
            IntMath.MulDiv(highServed, 1, 60, Rounding.HalfAwayFromZero), IntMath.MulDiv(highUnserved, 1, 60, Rounding.HalfAwayFromZero),
            IntMath.MulDiv(lowServed, 1, 60, Rounding.HalfAwayFromZero), IntMath.MulDiv(lowLost, 1, 60, Rounding.HalfAwayFromZero),
            lostByHour.Select(x => IntMath.MulDiv(x, 1, 60, Rounding.HalfAwayFromZero)).ToArray());
    }

    /// <summary>
    /// Gop 24 gia tri theo gio thanh gia tri TRUNG BINH theo <b>buoi</b> (Eco 18.7: buoi la phep gop gio co ten, KHONG phai do phan giai tinh toan) roi tra lai 24 gia tri (moi gio = trung binh cua buoi chua no).
    /// Dung de chung minh T12 (Eco 18.7.6 / Test Plan T12): oracle theo buoi cho <c>L_buoi = 0 &lt; L_H</c> (khong duoc dung tinh cong suat).
    /// </summary>
    public static long[] AverageByPeriod(IReadOnlyList<long> perHourMicro, IReadOnlyList<int> periodStartMinutes)
    {
        if (perHourMicro.Count != 24) throw new ArgumentException("Can dung 24 gia tri theo gio.");
        int n = periodStartMinutes.Count;
        var result = new long[24];
        for (int p = 0; p < n; p++)
        {
            int from = periodStartMinutes[p] / 60, to = periodStartMinutes[(p + 1) % n] / 60;
            int hours = ((to - from) % 24 + 24) % 24;
            if (hours == 0) hours = 24;
            long sum = 0;
            for (int i = 0; i < hours; i++) sum += perHourMicro[(from + i) % 24];
            long avg = IntMath.MulDiv(sum, 1, hours, Rounding.HalfAwayFromZero);
            for (int i = 0; i < hours; i++) result[(from + i) % 24] = avg;
        }
        return result;
    }
}

/// <summary>
/// <c>c_kitchen,f</c> hieu chinh dinh (Eco 18.5.3): <c>c = D^base_dinh/gio / (U_base,f x 60 / t_prep,f,dinein)</c>, <c>D^base_dinh/gio = N^base_dinein x pc_f / (|W_f| x ngay/thang)</c>.
/// So nguyen (milli-suat); <b>nguyen hoa c la nguon dung sai</b> (Eco 18.5.4 T7): An vat 5,19 -&gt; 6.
/// </summary>
public static class KitchenSlotsFormula
{
    /// <summary>D^base dinh (milli-don/gio) = <c>N x pcBps / (10.000 x peakHours x days)</c> (vd Lau: 4.500 x 6.000 bps / (3 x 30) = 30 don/gio).</summary>
    public static long PeakDemandPerHourMilli(long baselineDineInOrdersPerMonth, int peakConcentrationBps, int peakHours, int daysPerMonth)
    {
        if (peakHours < 1 || daysPerMonth < 1) throw new ArgumentOutOfRangeException(nameof(peakHours));
        long num = baselineDineInOrdersPerMonth * peakConcentrationBps * 1_000L;
        return IntMath.MulDiv(num, 1, 10_000L * peakHours * daysPerMonth, Rounding.HalfAwayFromZero);
    }

    /// <summary><c>c</c> theo milli-suat = <c>D x tPrepSec / (3.600 x U)</c> (D = don/gio, U = <c>baseUtilizationBps</c>/10.000). Lau: 45.000 milli; An vat: 5.192.</summary>
    public static long RequiredSlotsMilli(long peakDemandPerHourMilli, int tPrepDineInSec, int baseUtilizationBps)
    {
        if (tPrepDineInSec < 1 || baseUtilizationBps < 1) throw new ArgumentOutOfRangeException(nameof(tPrepDineInSec));
        return IntMath.MulDiv(peakDemandPerHourMilli * tPrepDineInSec, 10_000, 3_600L * baseUtilizationBps, Rounding.HalfAwayFromZero);
    }

    /// <summary>Lam tron LEN thanh slot nguyen (khong the co 5,19 bep) -- Eco 18.5.3 "lay c=6".</summary>
    public static int RoundedUpSlots(long slotsMilli) => (int)((slotsMilli + 999) / 1_000);

    /// <summary>Cong suat C (don/gio, micro-don/gio) cua <paramref name="slots"/> slot voi <c>t_prep</c>: <c>c x 3.600 / tPrepSec</c> don/gio.</summary>
    public static long CapacityPerHourMicro(int slots, int tPrepSec)
    {
        if (tPrepSec < 1) throw new ArgumentOutOfRangeException(nameof(tPrepSec));
        return IntMath.MulDiv((long)slots * 3_600L * 1_000_000L, 1, tPrepSec, Rounding.HalfAwayFromZero);
    }
}
