using CapitalPulse.Sim.Application.Street;
using CapitalPulse.Sim.Domain.Street;
using CapitalPulse.Sim.Tests.Support;

namespace CapitalPulse.Sim.Tests.Domain.Street;

/// <summary>VS1.3: QuotaAllocator (che do D), IntegerMnl (Pr_MNL 23,7%), DemandCalculator (Lambda^walk_tick 0,905), BalkPolicy (15%) -- cac vi du tay cua Economist.</summary>
public class StreetMathTests
{
    // ---------------- QuotaAllocator ----------------
    [Fact]
    public void Pick_TwoCategories_DeviationBelowOne_AndAccSumsToZero()
    {
        int[] acc = new int[2];
        int[] w = [5900, 4100];
        int[] counts = new int[2];
        for (int n = 1; n <= 20_000; n++)
        {
            counts[QuotaAllocator.Pick(acc, w)]++;
            for (int c = 0; c < 2; c++)
            {
                // |count - n*w/10000| < 1  <=>  |count*10000 - n*w| < 10000
                Assert.True(Math.Abs((long)counts[c] * 10_000 - (long)n * w[c]) < 10_000, $"n={n} c={c}");
            }
            Assert.Equal(0, acc.Sum());
        }
    }

    [Fact]
    public void Pick_PaymentMix_4500_4400_1100_ConvergesWithinTwo()
    {
        int[] acc = new int[3];
        int[] w = [4500, 4400, 1100];
        int[] counts = new int[3];
        for (int n = 1; n <= 10_000; n++)
        {
            counts[QuotaAllocator.Pick(acc, w)]++;
            for (int c = 0; c < 3; c++) Assert.True(Math.Abs((long)counts[c] * 10_000 - (long)n * w[c]) < 20_000);
        }
        Assert.Equal(new[] { 4500, 4400, 1100 }, counts);
    }

    [Fact]
    public void Pick_IsDeterministic_TiesGoToLowestIndex_AndHandlesChangingWeights()
    {
        int[] a1 = new int[3], a2 = new int[3];
        var seq1 = new List<int>(); var seq2 = new List<int>();
        for (int i = 0; i < 500; i++)
        {
            int[] w = i % 50 < 25 ? [3000, 3000, 4000] : [0, 5000, 5000];
            seq1.Add(QuotaAllocator.Pick(a1, w));
            seq2.Add(QuotaAllocator.Pick(a2, w));
        }
        Assert.Equal(seq1, seq2);
        int[] tie = new int[2];
        Assert.Equal(0, QuotaAllocator.Pick(tie, [5000, 5000])); // hoa -> chi so 0
        Assert.Equal(1, QuotaAllocator.Pick(tie, [5000, 5000]));
        Assert.Throws<ArgumentException>(() => QuotaAllocator.Pick(new int[2], [1, 2, 3]));
    }

    [Fact]
    public void Allocate_LargestRemainder_SumsExactly_TiesToLowestIndex()
    {
        Assert.Equal(new[] { 3334, 3333, 3333 }, QuotaAllocator.Allocate([1, 1, 1], 10_000));
        Assert.Equal(new[] { 5, 5 }, QuotaAllocator.Allocate([1, 1], 10));
        var r = QuotaAllocator.Allocate([3384, 2683, 6475, 1733], 10_000);
        Assert.Equal(10_000, r.Sum());
        Assert.Equal(new[] { 0, 10_000 }, QuotaAllocator.Allocate([0, 7], 10_000));
        Assert.Throws<ArgumentException>(() => QuotaAllocator.Allocate([0, 0], 10_000));
        Assert.Throws<ArgumentOutOfRangeException>(() => QuotaAllocator.Allocate([-1, 2], 10_000));
    }

    // ---------------- IntegerMnl (Eco 2.7) ----------------
    [Fact]
    public void Mnl_EcoSection27_HandExample_23_7_18_8_45_4_12_1_Percent()
    {
        // U = {quan ta 1,219; doi thu A 0,987; doi thu B 1,868}; U0 = 0,55 (tau = 1) => 23,7 / 18,8 / 45,4 / 12,1 %.
        int[] p = IntegerMnl.ProbabilitiesBps([1219, 987, 1868], 550);
        Assert.Equal(10_000, p.Sum());
        Assert.InRange(p[0], 2370 - 6, 2370 + 6);   // 23,7%
        Assert.InRange(p[1], 1880 - 6, 1880 + 6);   // 18,8%
        Assert.InRange(p[2], 4540 - 6, 4540 + 6);   // 45,4%
        Assert.InRange(p[3], 1210 - 6, 1210 + 6);   // 12,1% (khong mua)
    }

    [Fact]
    public void Mnl_Fixture16h_U914_U0_550_Gives59Percent_EcoTable1878()
    {
        int[] p = IntegerMnl.ProbabilitiesBps([1219 - 305], 550);   // Fit(16h) = -305 milli
        Assert.Equal(new[] { 5900, 4100 }, p);                      // Pr_MNL = 0,590 (Eco 18.8.7)
        // 08:00: Fit=+336 -> 0,732 ; 15:00: Fit=-251 -> 0,603
        Assert.InRange(IntegerMnl.ProbabilitiesBps([1219 + 336], 550)[0], 7320 - 10, 7320 + 10);
        Assert.InRange(IntegerMnl.ProbabilitiesBps([1219 - 251], 550)[0], 6030 - 10, 6030 + 10);
    }

    [Fact]
    public void Mnl_MonotoneInUtility_AndFixedChoiceModelFromMnl()
    {
        int last = -1;
        for (int u = -2000; u <= 3000; u += 250)
        {
            int p = IntegerMnl.ProbabilitiesBps([u], 550)[0];
            Assert.True(p >= last);
            last = p;
        }
        var model = FixedChoiceModel.FromMnl([1219, 987, 1868], 550);
        Assert.InRange(model.EnterBps(0, 16), 2364, 2376);
        Assert.InRange(model.EnterBps(2, 3), 4534, 4546);
        Assert.Equal(0, model.EnterBps(5, 3));   // ngoai tap
        Assert.Throws<ArgumentException>(() => new FixedChoiceModel(6000, 6000));
        Assert.Throws<ArgumentOutOfRangeException>(() => new FixedChoiceModel(-1));
    }

    // ---------------- DemandCalculator (Eco 18.1.2) ----------------
    [Fact]
    public void Demand_EcoHandExample_KhuDh_Wed_16h_Phi444_Lambda_0_905()
    {
        // I = 800, h[16] = 95.000 ppm, d = 0,98: Lambda_tick = 1,241 ; Lambda_walk = 0,905 ; F_ped = 3,0 ; khach nen = 2,1 (Sec 20.4 vi du co so)
        var r = DemandCalculator.Compute(800, 95_000, 9_800, 10_000, 10_000, 10_000, 7_292, 3_000, 10_000);
        Assert.Equal(1241, r.LambdaTickMilli);
        Assert.Equal(905, r.LambdaWalkMilli);
        Assert.Equal(3017, r.FPedMilli);
        Assert.Equal(2112, r.CosmeticMilli);
        Assert.Equal(r.LambdaTickMicro, r.LambdaWalkMicro + r.LambdaAppMicro);
        Assert.Equal(1_241_333, r.LambdaTickMicro);
    }

    [Fact]
    public void Demand_Fixture360_Wed_16h_And_DailyConservation_T0()
    {
        var r = DemandCalculator.Compute(360, 95_000, 9_800, 10_000, 10_000, 10_000, 7_292, 3_000, 10_000);
        Assert.Equal(558_600, r.LambdaTickMicro);        // 360 x 0,095 x 0,98 / 60
        Assert.Equal(407_331, r.LambdaWalkMicro);
        // Tong ngay: sum_h 60 x Lambda_walk(h) = I x d x s_walk = 360 x 0,98 x 0,7292 = 257,2858 intent (T0: lech < 1 khach)
        long dayMicro = 0;
        foreach (int ppm in TestLayouts.UniversityHourPpm)
            dayMicro += 60 * DemandCalculator.Compute(360, ppm, 9_800, 10_000, 10_000, 10_000, 7_292, 3_000, 10_000).LambdaWalkMicro;
        long expectedMicro = 257_285_800; // 360 x 0,98 x 0,7292 x 1e6
        Assert.InRange(dayMicro, expectedMicro - 40_000, expectedMicro + 40_000); // sai so lam tron < 0,04 intent/ngay
    }

    [Fact]
    public void Demand_FactorsAndZeroHour()
    {
        Assert.Equal(0, DemandCalculator.Compute(360, 0, 9_800, 10_000, 10_000, 10_000, 7_292, 3_000, 10_000).LambdaWalkMicro);
        var wet = DemandCalculator.Compute(360, 95_000, 9_800, 10_000, 10_000, 10_000, 7_292, 3_000, 10_000) with { };
        var rain = DemandCalculator.Compute(360, 95_000, 9_800, 10_000, 5_000, 10_000, 7_292, 3_000, 10_000);   // mua giam 50% nhu cau di bo
        Assert.Equal(279_300, rain.LambdaTickMicro);
        var inc = DemandCalculator.Compute(360, 95_000, 9_800, 10_000, 10_000, 20_000, 7_292, 3_000, 10_000);  // INC x2
        Assert.Equal(1_117_200, inc.LambdaTickMicro);
        Assert.True(wet.LambdaTickMicro > rain.LambdaTickMicro);
        Assert.Throws<ArgumentOutOfRangeException>(() => DemandCalculator.Compute(360, 95_000, 9_800, 10_000, 10_000, 10_000, 7_292, 0, 10_000));
        Assert.Throws<ArgumentOutOfRangeException>(() => DemandCalculator.Compute(360, 1_000_001, 9_800, 10_000, 10_000, 10_000, 7_292, 3_000, 10_000));
    }

    // ---------------- BalkPolicy (Eco 3.3) ----------------
    [Theory]
    [InlineData(7, 1500)]    // Lq=7, Ltol=4, theta=0,20 => 15% (vi du Eco 3.3 / Sec 20.4)
    [InlineData(4, 0)]
    [InlineData(0, 0)]
    [InlineData(5, 500)]
    [InlineData(8, 2000)]
    [InlineData(100, 10_000)] // kep tran
    public void BalkBps_EcoExample_Lq7_Is15Percent(int lq, int expected)
        => Assert.Equal(expected, BalkPolicy.BalkBps(2_000, lq, 4));

    [Fact]
    public void BalkBps_ZeroTolerance_Throws()
        => Assert.Throws<ArgumentOutOfRangeException>(() => BalkPolicy.BalkBps(2_000, 3, 0));
}
