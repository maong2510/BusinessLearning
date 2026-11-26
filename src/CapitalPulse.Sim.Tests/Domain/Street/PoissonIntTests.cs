using System.Numerics;
using CapitalPulse.Sim.Domain.Primitives;
using CapitalPulse.Sim.Domain.Simulation;
using CapitalPulse.Sim.Domain.Street;
using CapitalPulse.Sim.Tests.Support;

namespace CapitalPulse.Sim.Tests.Domain.Street;

/// <summary>VS1.1 tieu chi (2): Poisson 1e5 mau lambda=0,905 co trung binh trong [0,895; 0,915] (04 Sec 20.4); tat dinh theo seed.</summary>
public class PoissonIntTests
{
    private const ulong Seed = 20_251_117UL;

    [Fact]
    public void LambdaPointNineZeroFive_OneHundredThousandSamples_MeanWithinSpecTolerance()
    {
        var rng = RngStreams.FromSeed(Seed);
        const int n = 100_000;
        long sum = 0;
        for (int i = 0; i < n; i++) sum += PoissonInt.Sample(905, ref rng, RngStream.StreetSpawn);

        // trung binh in [0,895; 0,915]  <=>  tong in [89.500; 91.500]
        Assert.InRange(sum, 89_500L, 91_500L);
    }

    [Fact]
    public void LambdaPointNineZeroFive_Variance_EqualsMeanWithinFewPercent_AndPmfMatchesTheory()
    {
        var rng = RngStreams.FromSeed(Seed);
        const int n = 100_000;
        long sum = 0, sumSq = 0;
        var counts = new int[12];
        for (int i = 0; i < n; i++)
        {
            int k = PoissonInt.Sample(905, ref rng, RngStream.StreetSpawn);
            sum += k; sumSq += (long)k * k;
            counts[Math.Min(k, 11)]++;
        }
        // Phuong sai Poisson = lambda: var*n^2 = n*sumSq - sum^2  ~  0,905 * n^2 (+-5%)
        long varN2 = (long)n * sumSq - sum * sum;
        long expectedN2 = 905L * n * n / 1000;
        Assert.InRange(varN2, expectedN2 * 95 / 100, expectedN2 * 105 / 100);

        // pmf ly thuyet P(k) = e^-lambda * lambda^k / k! (BigInteger doc lap) cho k = 0..3, sai so tuyet doi < 1,0% tong so mau.
        BigInteger expNeg = BigReference.ExpScaled(-905, 1000);
        BigInteger term = expNeg; // k=0
        for (int k = 0; k <= 3; k++)
        {
            BigInteger expectedCount = term * n / BigReference.S;
            Assert.True(BigInteger.Abs(expectedCount - counts[k]) < n / 100, $"k={k}: ky vong {expectedCount}, thuc te {counts[k]}");
            term = term * 905 / (1000 * (k + 1));
        }
    }

    [Fact]
    public void LargeLambda_SplitIntoChunks_MeanStillCorrect()
    {
        var rng = RngStreams.FromSeed(Seed);
        const int n = 100_000;
        long sum = 0;
        for (int i = 0; i < n; i++) sum += PoissonInt.Sample(10_000, ref rng, RngStream.StreetSpawn); // lambda = 10,0 (3 manh 4+4+2)
        Assert.InRange(sum, 10L * n * 99 / 100, 10L * n * 101 / 100);
    }

    [Fact]
    public void ZeroLambda_ReturnsZero_AndConsumesNoRandomness()
    {
        var a = RngStreams.FromSeed(Seed);
        var b = RngStreams.FromSeed(Seed);
        Assert.Equal(0, PoissonInt.Sample(0, ref a, RngStream.StreetSpawn));
        Assert.Equal(b.NextU64(RngStream.StreetSpawn), a.NextU64(RngStream.StreetSpawn)); // stream chua bi tien
    }

    [Fact]
    public void NegativeLambda_Throws()
    {
        var rng = RngStreams.FromSeed(Seed);
        Assert.Throws<ArgumentOutOfRangeException>(() => PoissonInt.Sample(-1, ref rng, RngStream.StreetSpawn));
    }

    [Fact]
    public void SameSeed_SameSequence_ManyRuns()
    {
        int[] first = Draw();
        for (int run = 0; run < 5; run++) Assert.Equal(first, Draw());

        static int[] Draw()
        {
            var rng = RngStreams.FromSeed(Seed);
            var r = new int[1000];
            for (int i = 0; i < r.Length; i++) r[i] = PoissonInt.Sample(1241, ref rng, RngStream.StreetSpawn);
            return r;
        }
    }

    [Fact]
    public void GoldenSequence_FrozenForRegression()
    {
        var rng = RngStreams.FromSeed(Seed);
        var actual = new int[20];
        for (int i = 0; i < actual.Length; i++) actual[i] = PoissonInt.Sample(905, ref rng, RngStream.StreetSpawn);
        Assert.Equal(new int[] { 0, 0, 0, 3, 0, 0, 0, 2, 0, 0, 0, 3, 3, 1, 2, 2, 2, 1, 0, 0 }, actual);
    }

    [Fact]
    public void CounterRngVariant_MeanCorrect_AdvancesCounterByDrawsUsed_AndIsDeterministic()
    {
        const int n = 100_000;
        long sum = 0;
        uint counter = 0;
        for (int i = 0; i < n; i++) sum += PoissonInt.Sample(905, Seed, StreetRngKind.Incident, 9, ref counter);
        Assert.InRange(sum, 89_500L, 91_500L);
        Assert.True(counter >= n); // moi lan Knuth rut >= 1 gia tri

        uint c1 = 0, c2 = 0;
        Assert.Equal(PoissonInt.Sample(905, Seed, StreetRngKind.Incident, 9, ref c1), PoissonInt.Sample(905, Seed, StreetRngKind.Incident, 9, ref c2));
        Assert.Equal(c1, c2);
    }

    [Fact]
    public void ScriptedSource_KnuthLoopMatchesHandComputation()
    {
        // lambda = 0,905: L = e^-0,905 * 2^32 ~ 0,4045 * 2^32.
        // U = 0 => p = 0 ngay lan dau (<= L) => k = 1 => tra 0.
        Assert.Equal(0, PoissonInt.SampleCore(905, new ConstSource(0)));
        // U = 2^31 (0,5): p1 = 0,5*2^32 > L ; p2 = 0,25*2^32 <= L => k = 2 => tra 1.
        Assert.Equal(1, PoissonInt.SampleCore(905, new ConstSource(0x8000_0000u)));
        // U = 0xC000_0000 (0,75): p1=0,75 ; p2=0,5625 ; p3=0,4219 (> 0,4045) ; p4=0,3164 <= L => k = 4 => tra 3.
        Assert.Equal(3, PoissonInt.SampleCore(905, new ConstSource(0xC000_0000u)));
    }

    private readonly struct ConstSource(uint value) : IUniformU32
    {
        public uint NextU32() => value;
    }
}
