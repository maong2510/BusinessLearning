namespace CapitalPulse.Sim.Domain.Primitives;

/// <summary>
/// Bang toan hoc SO NGUYEN cho Sim (04_technical_architecture_spec.md Sec 20.4, VS1.1): thay <c>Math.Exp</c>/<c>Math.Log</c>
/// (double, co the khac nhau giua CPU/runtime => pha D-06) bang bang tra sinh OFFLINE + noi suy tuyen tinh so nguyen.
/// Khong float/double/decimal trong file nay. Cac bang (<see cref="FixedMathTables"/>, file sinh <c>FixedMathTables.g.cs</c>)
/// duoc sinh bang BigInteger/so huu ti trong bo test (<c>FixedMathTableGeneratorTests</c>, che do env
/// <c>CP_REGEN_FIXEDMATH_TABLES</c>) va test doi chieu lai &lt;= 1 ULP voi tham chieu BigInteger doc lap.
/// </summary>
public static class FixedMath
{
    /// <summary>Q32: gia tri 1,0 = 2^32.</summary>
    public const long OneQ32 = 1L << 32;

    /// <summary>Q16: gia tri 1,0 = 65536.</summary>
    public const int OneQ16 = 1 << 16;

    /// <summary>Mien cua <see cref="ExpQ32"/>: x trong [-8, +8] (dau vao Q16 ngoai mien bi KEP vao mien -- thiet ke cho utility MNL, Sec 20.4).</summary>
    public const int ExpMinXQ16 = -8 * OneQ16;
    public const int ExpMaxXQ16 = 8 * OneQ16;

    /// <summary>So diem bang <c>ExpNegQ32</c>: m = 0..4000 (lambda 0,000..4,000 buoc 0,001).</summary>
    public const int ExpNegTableSize = 4001;

    /// <summary>So diem bang <c>ExpQ32</c>: 16.385 diem, buoc 1/1024 tren [-8,+8].</summary>
    public const int ExpTableSize = 16385;

    /// <summary>So bucket cua bang quantile mu (U &gt;&gt; 22).</summary>
    public const int QuantileBuckets = 1024;

    /// <summary><c>round(e^(-lambdaMilli/1000) * 2^32)</c>, lambdaMilli in [0,4000] (bang tra truc tiep, sai so &lt;= 1/2 ULP).</summary>
    public static long ExpNegQ32(int lambdaMilli)
    {
        if ((uint)lambdaMilli >= ExpNegTableSize)
            throw new ArgumentOutOfRangeException(nameof(lambdaMilli), lambdaMilli, "lambdaMilli phai trong [0,4000].");
        return FixedMathTables.ExpNegQ32[lambdaMilli];
    }

    /// <summary>
    /// <c>e^x * 2^32</c> voi <paramref name="xQ16"/> = x * 2^16, x trong [-8,8] (ngoai mien -&gt; kep). Bang 16.385 diem buoc 1/1024
    /// + noi suy tuyen tinh SO NGUYEN (lam tron gan nhat). Sai so tuong doi &lt;= 1e-6 (diem bang: &lt;= 1/2 ULP). Tra <c>long</c>
    /// (max ~ e^8 * 2^32 = 1,28e13, vua long).
    /// </summary>
    public static long ExpQ32(int xQ16)
    {
        if (xQ16 < ExpMinXQ16) xQ16 = ExpMinXQ16;
        else if (xQ16 > ExpMaxXQ16) xQ16 = ExpMaxXQ16;

        int offset = xQ16 - ExpMinXQ16; // 0 .. 2^20
        int index = offset >> 6;        // 64 don vi Q16 = 1/1024
        int frac = offset & 63;
        var table = FixedMathTables.ExpQ32;
        long t0 = table[index];
        if (frac == 0) return t0;
        long t1 = table[index + 1];
        return t0 + (((t1 - t0) * frac + 32) >> 6);
    }

    /// <summary>
    /// Quantile cua Exp(1) o dang Q16 (gia tri * 65536) cho so deu 32-bit <paramref name="u"/>: <c>bang[u &gt;&gt; 22]</c> (1024 bucket
    /// xac suat bang nhau; moi gia tri = TRUNG BINH co dieu kien cua bucket => ky vong mau = 1 chinh xac). Nhan voi tham so
    /// bang <c>IntMath.MulDiv</c> de co Exp(mean) (kien nhan T_pat..., Sec 20.4). Khong <c>Math.Log</c>.
    /// </summary>
    public static int ExpQuantileQ16(uint u) => FixedMathTables.ExpQuantileQ16[(int)(u >> 22)];
}
