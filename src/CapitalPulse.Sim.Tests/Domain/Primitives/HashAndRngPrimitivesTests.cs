using CapitalPulse.Sim.Domain.Primitives;

namespace CapitalPulse.Sim.Tests.Domain.Primitives;

/// <summary>VS1.1 tieu chi (1): vector vang xoshiro256** (+ SplitMix64) khop ban tham chieu cong bo; FNV-1a 64 khop vector chuan.</summary>
public class HashAndRngPrimitivesTests
{
    // Ban tham chieu: https://prng.di.unimi.it/xoshiro256starstar.c voi state {1,2,3,4}
    // (dung cung vector voi test cua thu vien rand_xoshiro).
    [Fact]
    public void Xoshiro256StarStar_GoldenVector_State_1_2_3_4_MatchesReference()
    {
        Span<ulong> s = [1UL, 2UL, 3UL, 4UL];
        ulong[] expected =
        [
            11520UL, 0UL, 1509978240UL, 1215971899390074240UL, 1216172134540287360UL,
            607988272756665600UL, 16172922978634559625UL, 8476171486693032832UL,
            10595114339597558777UL, 2904607092377533576UL,
        ];
        foreach (ulong e in expected) Assert.Equal(e, Xoshiro256StarStar.Next(s));
    }

    // Ban tham chieu: https://prng.di.unimi.it/splitmix64.c voi seed 1234567 (vector cua rand_xoshiro).
    [Fact]
    public void SplitMix64_GoldenVector_Seed1234567_MatchesReference()
    {
        ulong state = 1234567UL;
        ulong[] expected =
        [
            6457827717110365317UL, 3203168211198807973UL, 9817491932198370423UL,
            4593380528125082431UL, 16408922859458223821UL,
        ];
        foreach (ulong e in expected) Assert.Equal(e, SplitMix64.Next(ref state));
    }

    [Fact]
    public void SplitMix64_MixOfZero_EqualsFirstReferenceOutputOfSeedZero()
    {
        Assert.Equal(0xE220A8397B1DCDAFUL, SplitMix64.Mix(0UL));
        ulong st = 0;
        Assert.Equal(SplitMix64.Mix(0UL), SplitMix64.Next(ref st));
    }

    [Fact]
    public void SplitMix64_Derive_DependsOnlyOnSeedAndIndex_AndSeparatesStreams()
    {
        Assert.Equal(SplitMix64.Derive(42, 3), SplitMix64.Derive(42, 3));
        var seen = new HashSet<ulong>();
        for (ulong i = 0; i < 64; i++) Assert.True(seen.Add(SplitMix64.Derive(42, i)));
        Assert.NotEqual(SplitMix64.Derive(42, 0), SplitMix64.Derive(43, 0));
    }

    [Fact]
    public void Xoshiro256StarStar_Seed_NeverProducesAllZeroState_AndIsDeterministic()
    {
        Span<ulong> a = stackalloc ulong[4];
        Span<ulong> b = stackalloc ulong[4];
        Xoshiro256StarStar.Seed(a, 0);
        Xoshiro256StarStar.Seed(b, 0);
        Assert.True(a.SequenceEqual(b));
        Assert.NotEqual(0UL, a[0] | a[1] | a[2] | a[3]);
    }

    // Vector FNV-1a 64 chuan (http://www.isthe.com/chongo/tech/comp/fnv/).
    [Theory]
    [InlineData("", 0xCBF29CE484222325UL)]
    [InlineData("a", 0xAF63DC4C8601EC8CUL)]
    [InlineData("foobar", 0x85944171F73967E8UL)]
    public void Fnv1a64_StandardVectors(string text, ulong expected)
    {
        Assert.Equal(expected, Fnv1a64.Hash(System.Text.Encoding.ASCII.GetBytes(text)));
    }

    [Fact]
    public void Fnv1a64_IntegerWriters_AreLittleEndian_RegardlessOfMachine()
    {
        var h1 = Fnv1a64.Create();
        h1.AddU32(0x04030201U);
        h1.AddU16(0x0605);
        h1.AddU64(0x0E0D0C0B0A090807UL);
        Assert.Equal(Fnv1a64.Hash([1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14]), h1.Value);

        var h2 = Fnv1a64.Create();
        h2.AddI64(-2); // 0xFFFF...FE little-endian: FE FF FF FF FF FF FF FF
        Assert.Equal(Fnv1a64.Hash([0xFE, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF]), h2.Value);
    }

    [Fact]
    public void Fnv1a64_DefaultStruct_IsValidInitialState()
    {
        Fnv1a64 h = default;
        Assert.Equal(Fnv1a64.OffsetBasis, h.Value);
        h.AddByte((byte)'a');
        Assert.Equal(0xAF63DC4C8601EC8CUL, h.Value);
    }
}
