using System.Numerics;
using CapitalPulse.Sim.Domain.Primitives;
using CapitalPulse.Sim.Domain.Simulation;
using CapitalPulse.Sim.Tests.Support;

namespace CapitalPulse.Sim.Tests.Domain.Primitives;

/// <summary>VS1.1 tieu chi (3): bang <c>Exp*</c> &lt;= 1 ULP so voi tham chieu BigInteger doc lap; noi suy ExpQ32 sai so tuong doi &lt;= 1e-6;
/// quantile mu dung ky vong/do lech chuan trong +-0,5% (04 Sec 20.4).</summary>
public class FixedMathTests
{
    [Fact]
    public void ExpNegQ32_AllFourThousandOnePoints_WithinOneUlpOfBigInteger()
    {
        for (int m = 0; m <= 4000; m++)
        {
            BigInteger exact = BigReference.ExpRounded(-m, 1000, 32);
            long diff = (long)BigInteger.Abs(exact - FixedMath.ExpNegQ32(m));
            Assert.True(diff <= 1, $"m={m}: lech {diff} ULP");
        }
    }

    [Fact]
    public void ExpNegQ32_Endpoints_AndMonotoneDecreasing()
    {
        Assert.Equal(1L << 32, FixedMath.ExpNegQ32(0)); // e^0 = 1 chinh xac
        for (int m = 1; m <= 4000; m++)
            Assert.True(FixedMath.ExpNegQ32(m) < FixedMath.ExpNegQ32(m - 1), $"khong giam tai m={m}");
        Assert.Throws<ArgumentOutOfRangeException>(() => FixedMath.ExpNegQ32(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => FixedMath.ExpNegQ32(4001));
    }

    [Fact]
    public void ExpQ32_AllSixteenThousandThreeEightyFiveTablePoints_WithinOneUlpOfBigInteger()
    {
        for (int j = 0; j <= 16384; j++)
        {
            int xQ16 = FixedMath.ExpMinXQ16 + j * 64;
            BigInteger exact = BigReference.ExpRounded(j - 8192, 1024, 32);
            long diff = (long)BigInteger.Abs(exact - FixedMath.ExpQ32(xQ16));
            Assert.True(diff <= 1, $"j={j}: lech {diff} ULP");
        }
    }

    [Fact]
    public void ExpQ32_InterpolatedPoints_RelativeErrorAtMostOneMillionth_AgainstBigInteger()
    {
        // Mau 1 / 53 gia tri Q16 tren [-8, 8] (~19.8k diem) + 2 dau mut: sai so tuong doi <= 1e-6 (Sec 20.4).
        // |approx*S - E*2^32| * 1e6 <= E * 2^32   (E = e^x * S)
        for (int x = FixedMath.ExpMinXQ16; x <= FixedMath.ExpMaxXQ16; x += 53)
            AssertRelativeError(x);
        AssertRelativeError(FixedMath.ExpMaxXQ16);
        AssertRelativeError(FixedMath.ExpMaxXQ16 - 1);
        AssertRelativeError(FixedMath.ExpMinXQ16 + 1);
    }

    private static void AssertRelativeError(int xQ16)
    {
        BigInteger e = BigReference.ExpScaled(xQ16, 65536);
        BigInteger approx = FixedMath.ExpQ32(xQ16);
        BigInteger err = BigInteger.Abs(approx * BigReference.S - e * (BigInteger.One << 32));
        Assert.True(err * 1_000_000 <= e * (BigInteger.One << 32), $"xQ16={xQ16}: sai so tuong doi > 1e-6");
    }

    [Fact]
    public void ExpQ32_KnownValues_ZeroIsOne_AndClampsOutsideDomain()
    {
        Assert.Equal(1L << 32, FixedMath.ExpQ32(0));
        Assert.Equal(FixedMath.ExpQ32(FixedMath.ExpMaxXQ16), FixedMath.ExpQ32(int.MaxValue));
        Assert.Equal(FixedMath.ExpQ32(FixedMath.ExpMinXQ16), FixedMath.ExpQ32(int.MinValue));
        // e^1 * 2^32 = 11674931554.9...; Q16 1.0 = 65536 la diem bang (j = 8192 + 1024).
        Assert.Equal(11_674_931_555L, FixedMath.ExpQ32(65536));
    }

    [Fact]
    public void ExpQ32_Monotone_OverWholeDomain()
    {
        long prev = FixedMath.ExpQ32(FixedMath.ExpMinXQ16);
        for (int x = FixedMath.ExpMinXQ16 + 1; x <= FixedMath.ExpMaxXQ16; x++)
        {
            long cur = FixedMath.ExpQ32(x);
            Assert.True(cur >= prev, $"khong tang tai xQ16={x}");
            prev = cur;
        }
    }

    [Fact]
    public void ExpQuantileQ16_TableBuckets_AgainstBigInteger_WithinOneUnit()
    {
        for (int i = 0; i < 1024; i++)
        {
            BigInteger exact = BigReference.ExpQuantileBucketQ16(i);
            long diff = (long)BigInteger.Abs(exact - FixedMath.ExpQuantileQ16((uint)i << 22));
            Assert.True(diff <= 1, $"bucket {i}: lech {diff}");
        }
    }

    [Fact]
    public void ExpQuantileQ16_DiscreteDistribution_MeanAndStdDevWithinHalfPercent_ExactFromTable()
    {
        // Phan phoi roi rac deu tren 1024 bucket: tinh ky vong/phuong sai CHINH XAC tu bang (khong lay mau).
        long sum = 0;
        long sumSq = 0;
        for (int i = 0; i < 1024; i++)
        {
            long v = FixedMath.ExpQuantileQ16((uint)i << 22);
            sum += v;
            sumSq += v * v;
        }
        // mean (Q16) = sum/1024 ; ly thuyet 65536 -> |sum - 1024*65536| <= 0.5% * 1024*65536
        Assert.InRange(sum, 1024L * 65536 * 995 / 1000, 1024L * 65536 * 1005 / 1000);
        // var = E[v^2] - mean^2 ; ly thuyet (Q16)^2 = 65536^2. Do lech chuan +-0,5% <=> phuong sai trong [0,990; 1,010] (bac nhat).
        // 1024^2 * var = 1024*sumSq - sum^2
        Int128 var1024Sq = (Int128)1024 * sumSq - (Int128)sum * sum;
        Int128 expected = (Int128)65536 * 65536 * 1024 * 1024;
        Assert.True(var1024Sq >= expected * 990 / 1000 && var1024Sq <= expected * 1010 / 1000,
            $"phuong sai lech: {(double)var1024Sq / (double)expected}");
    }

    [Fact]
    public void ExpQuantileQ16_OneMillionSamples_MeanAndStdDevWithinHalfPercent()
    {
        // 1e6 mau tu stream co seed co dinh (tat dinh): ky vong +-0,5%; do lech chuan +-0,5% (Sec 20.4).
        var rng = RngStreams.FromSeed(20_251_117UL);
        const int n = 1_000_000;
        long sum = 0;
        long sumSq = 0;
        for (int i = 0; i < n; i++)
        {
            long v = FixedMath.ExpQuantileQ16(rng.NextU32(RngStream.CustomerPersona));
            sum += v;
            sumSq += v * v;
        }
        Assert.InRange(sum, (long)n * 65536 * 995 / 1000, (long)n * 65536 * 1005 / 1000);
        // sd = sqrt(sumSq/n - mean^2); +-0,5% <=> sd^2 trong [0,990; 1,010] * 65536^2.
        Int128 varN2 = (Int128)n * sumSq - (Int128)sum * sum; // = n^2 * var
        Int128 expected = (Int128)65536 * 65536 * n * n;
        Assert.True(varN2 >= expected * 990 / 1000 && varN2 <= expected * 1010 / 1000,
            $"do lech chuan lech: var/ly thuyet = {(double)varN2 / (double)expected}");
    }
}
