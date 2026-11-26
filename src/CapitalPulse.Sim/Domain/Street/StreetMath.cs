using CapitalPulse.Sim.Domain.Primitives;

namespace CapitalPulse.Sim.Domain.Street;

/// <summary>
/// Phan bo THUAN so nguyen, tat dinh, khong RNG (04_technical_architecture_spec.md Sec 20.4 "QuotaAllocator"; Eco 18.1.2 che do D).
/// <list type="bullet">
/// <item><see cref="Pick"/>: "error-diffusion" qua cac hang muc -- moi lan goi cong <c>weight[c]</c> vao <c>acc[c]</c>, chon hang muc co <c>acc</c> lon nhat
/// (hoa: chi so nho), tru <c>total</c> khoi hang muc duoc chon. Tong <c>acc</c> luon = 0 (neu tong weight = total); sau n lan, so lan moi hang muc lech
/// ky vong <c>n*w/total</c> &lt; 1 (2 hang muc) -- xu ly duoc trong so DOI theo thoi gian (vd quan dong/mo). Trang thai <c>acc</c> la du lieu cua StreetState (vao StateHash).</item>
/// <item><see cref="Allocate"/>: largest-remainder (Hamilton) -- chia <c>total</c> theo trong so, tong chinh xac = total, hoa theo chi so nho (DEC-090 tinh than).</item>
/// </list>
/// </summary>
public static class QuotaAllocator
{
    /// <summary>Chon 1 hang muc. <paramref name="acc"/> va <paramref name="weights"/> cung do dai &gt;= 1; <paramref name="total"/> thuong = 10.000 (bps).</summary>
    public static int Pick(Span<int> acc, ReadOnlySpan<int> weights, int total = 10_000)
    {
        if (acc.Length != weights.Length || acc.Length == 0) throw new ArgumentException("acc va weights phai cung do dai > 0.");
        int best = 0;
        for (int c = 0; c < acc.Length; c++)
        {
            acc[c] = checked(acc[c] + weights[c]);
            if (acc[c] > acc[best]) best = c;
        }
        acc[best] -= total;
        return best;
    }

    /// <summary>Largest-remainder: tra mang so nguyen &gt;= 0 co tong = <paramref name="total"/>.</summary>
    public static int[] Allocate(ReadOnlySpan<long> weights, int total)
    {
        if (weights.Length == 0) throw new ArgumentException("weights rong.", nameof(weights));
        long sum = 0;
        foreach (long w in weights)
        {
            if (w < 0) throw new ArgumentOutOfRangeException(nameof(weights), "Trong so khong duoc am.");
            sum += w;
        }
        if (sum == 0) throw new ArgumentException("Tong trong so = 0.", nameof(weights));

        var result = new int[weights.Length];
        var remainder = new long[weights.Length];
        int assigned = 0;
        for (int i = 0; i < weights.Length; i++)
        {
            long num = weights[i] * total;
            result[i] = (int)(num / sum);
            remainder[i] = num % sum;
            assigned += result[i];
        }
        for (int left = total - assigned; left > 0; left--)
        {
            int best = 0;
            for (int i = 1; i < weights.Length; i++) if (remainder[i] > remainder[best]) best = i;
            result[best]++;
            remainder[best] = -1; // da nhan phan du
        }
        return result;
    }
}

/// <summary>
/// MNL SO NGUYEN, khong float (Eco 2.7, 18.2 chuc nang trung tinh; 04 Sec 20.4 "MNL can exp -- khong float"). Dung <see cref="FixedMath.ExpQ32"/>.
/// Dau vao: utility theo <b>milli-don-vi</b> (<c>1219</c> = +1,219; tau = 1 nhu vi du 2.7). Dau ra: xac suat theo bps, tong CHINH XAC 10.000 (largest-remainder).
/// Vi du tay Eco 2.7 (3 quan + U0): U = {1219, 987, 1868}, U0 = 550 =&gt; 23,7 / 18,8 / 45,4 / 12,1 %.
/// </summary>
public static class IntegerMnl
{
    private const int MilliToQ16Num = FixedMath.OneQ16;

    /// <summary>Xac suat (bps) cua tung quan va "khong mua" o PHAN TU CUOI (do dai <c>utilitiesMilli.Length + 1</c>).</summary>
    public static int[] ProbabilitiesBps(ReadOnlySpan<int> utilitiesMilli, int outsideUtilityMilli)
    {
        var weights = new long[utilitiesMilli.Length + 1];
        for (int i = 0; i < utilitiesMilli.Length; i++) weights[i] = FixedMath.ExpQ32(ToQ16(utilitiesMilli[i]));
        weights[^1] = FixedMath.ExpQ32(ToQ16(outsideUtilityMilli));
        return QuotaAllocator.Allocate(weights, 10_000);
    }

    private static int ToQ16(int milli) => checked((int)IntMath.MulDiv(milli, MilliToQ16Num, 1000, Rounding.HalfAwayFromZero));
}

/// <summary>
/// Chuoi quy doi nhu cau Eco 18.1.2 / 04 Sec 20.4 o dang SO NGUYEN, moi buoc lam tron DOC LAP <c>HalfAwayFromZero</c> (DEC-090). Don vi noi bo la
/// <b>micro-intent/tick</b> (1e-6) thay vi milli cua ban nhap Sec 20.4: <c>I x hourPpm</c> la micro-intent/gio CHINH XAC (khong lam tron), nen tong ngay
/// lech ky vong rat nho va T0 ("&lt; 1 khach/ngay", che do D) giu duoc voi sai so lam tron tung gio (milli co the cong toi ~0,7/ngay). Doi ra milli chi de doi chieu vi du tay.
/// </summary>
public readonly record struct DemandRates(long LambdaTickMicro, long LambdaWalkMicro, long LambdaAppMicro, long FPedMicro, long CosmeticMicro)
{
    public const long Micro = 1_000_000;
    public long LambdaTickMilli => IntMath.MulDiv(LambdaTickMicro, 1, 1000, Rounding.HalfAwayFromZero);
    public long LambdaWalkMilli => IntMath.MulDiv(LambdaWalkMicro, 1, 1000, Rounding.HalfAwayFromZero);
    public long FPedMilli => IntMath.MulDiv(FPedMicro, 1, 1000, Rounding.HalfAwayFromZero);
    public long CosmeticMilli => IntMath.MulDiv(CosmeticMicro, 1, 1000, Rounding.HalfAwayFromZero);
}

public static class DemandCalculator
{
    /// <summary>
    /// <c>I_street,day</c> x <c>h(hour)</c> x d x s x omega_walk x incident / 60, roi tach phan di bo <c>s_walk</c>; <c>F_ped = Lambda_walk / iota</c>;
    /// khach nen = <c>nu_vis x F_ped - Lambda_walk</c> (CHI trinh dien, khong vao Sim). Tham so deu bps (10.000 = 1,0).
    /// </summary>
    public static DemandRates Compute(int intentPerDay, int hourPpm, int dayFactorBps, int seasonBps, int weatherWalkBps, int incidentMultBps,
        int sWalkBps, int iotaBps, int nuVisBps)
    {
        if (intentPerDay < 0 || hourPpm < 0 || hourPpm > 1_000_000) throw new ArgumentOutOfRangeException(nameof(intentPerDay));
        if (iotaBps <= 0) throw new ArgumentOutOfRangeException(nameof(iotaBps));

        long microPerHour = (long)intentPerDay * hourPpm; // = intent/ngay * ppm / 1e6 * 1e6 (micro-intent/gio), chinh xac
        microPerHour = IntMath.MulDiv(microPerHour, dayFactorBps, 10_000, Rounding.HalfAwayFromZero);
        microPerHour = IntMath.MulDiv(microPerHour, seasonBps, 10_000, Rounding.HalfAwayFromZero);
        microPerHour = IntMath.MulDiv(microPerHour, weatherWalkBps, 10_000, Rounding.HalfAwayFromZero);
        microPerHour = IntMath.MulDiv(microPerHour, incidentMultBps, 10_000, Rounding.HalfAwayFromZero);
        long perTick = IntMath.MulDiv(microPerHour, 1, 60, Rounding.HalfAwayFromZero);
        long walk = IntMath.MulDiv(perTick, sWalkBps, 10_000, Rounding.HalfAwayFromZero);
        long app = perTick - walk;
        long fped = IntMath.MulDiv(walk, 10_000, iotaBps, Rounding.HalfAwayFromZero);
        long cosmetic = IntMath.MulDiv(fped, nuVisBps, 10_000, Rounding.HalfAwayFromZero) - walk;
        return new DemandRates(perTick, walk, app, fped, cosmetic);
    }
}

/// <summary>Balk tai cua (Eco 3.3 / 18.3.2(1); 04 Sec 20.4): <c>balkBps = clamp(thetaBps * max(0, Lq - Ltol) / Ltol, 0, 10.000)</c>. <c>thetaBalkBps</c> != <c>kitchenContentionBps</c> (Eco 17.6.4).</summary>
public static class BalkPolicy
{
    public static int BalkBps(int thetaBalkBps, int queueLen, int queueTolerance)
    {
        if (queueTolerance <= 0) throw new ArgumentOutOfRangeException(nameof(queueTolerance));
        long excess = Math.Max(0, queueLen - queueTolerance);
        long bps = IntMath.MulDiv(thetaBalkBps, excess, queueTolerance, Rounding.HalfAwayFromZero);
        return (int)Math.Clamp(bps, 0, 10_000);
    }
}
