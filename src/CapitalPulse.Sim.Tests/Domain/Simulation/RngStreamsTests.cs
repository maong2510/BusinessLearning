using CapitalPulse.Sim.Domain.Primitives;
using CapitalPulse.Sim.Domain.Simulation;

namespace CapitalPulse.Sim.Tests.Domain.Simulation;

/// <summary>VS1.1: <see cref="RngStreams"/> (xoshiro256** nhieu stream doc lap, 04 Sec 3.4.1) -- tieu chi (1) va (6).</summary>
public class RngStreamsTests
{
    private const ulong Seed = 20_251_117UL;

    /// <summary>Golden: so 64-bit DAU TIEN cua tung stream 0..12 voi seed co dinh. Stream 0..11 la stream "cu" (Sec 3.4.1) --
    /// gia tri nay KHONG DUOC doi khi them stream o cuoi (tieu chi 6). Doi => golden-master vo.</summary>
    private static readonly ulong[] GoldenFirstOutput =
    [
        8945441860101984405UL, 1676459565149781842UL, 11977653601342287131UL, 4544315060891583786UL, 2084353240581036844UL,
        8166321924949978562UL, 12192343702072215256UL, 1213436256785504851UL, 18335799911467158302UL, 16676696427957233183UL,
        11505516267273299135UL, 16085628819434273597UL, 3918806482198665330UL,
    ];

    [Fact]
    public void ExistingStreamsUnchangedAfterAddingStreams_FirstOutputsMatchFrozenGolden()
    {
        var rng = RngStreams.FromSeed(Seed);
        for (int i = 0; i < RngStreams.Count; i++)
            Assert.Equal(GoldenFirstOutput[i], rng.NextU64((RngStream)i));
    }

    [Fact]
    public void ExistingStreamsUnchangedAfterAddingStreams_StreamStateDependsOnlyOnSeedAndIndex_NotOnCount()
    {
        // Stream i duoc gieo tu SplitMix64.Derive(worldSeed, i) => khong phu thuoc so stream (Count). Tai tao doc lap tung stream
        // roi doi chieu voi RngStreams => them stream 12 (hay 13, 14...) khong the doi chuoi cua stream 0..11.
        var rng = RngStreams.FromSeed(Seed);
        Span<ulong> independent = stackalloc ulong[4];
        for (int i = 0; i < RngStreams.Count; i++)
        {
            Xoshiro256StarStar.Seed(independent, SplitMix64.Derive(Seed, (ulong)i));
            for (int k = 0; k < 50; k++)
                Assert.Equal(Xoshiro256StarStar.Next(independent), rng.NextU64((RngStream)i));
        }
    }

    [Fact]
    public void Streams_AreIndependent_DrawingFromOneDoesNotShiftAnother()
    {
        var a = RngStreams.FromSeed(Seed);
        var b = RngStreams.FromSeed(Seed);

        // b rut rat nhieu tu StreetSpawn va WhatIfSandbox; a thi khong.
        for (int i = 0; i < 1000; i++) { b.NextU64(RngStream.StreetSpawn); b.NextU64(RngStream.WhatIfSandbox); }

        for (int i = 0; i < 100; i++)
        {
            Assert.Equal(a.NextU64(RngStream.CustomerArrival), b.NextU64(RngStream.CustomerArrival));
            Assert.Equal(a.NextU64(RngStream.EquipmentFailure), b.NextU64(RngStream.EquipmentFailure));
        }
    }

    [Fact]
    public void FromSeed_SameSeedSameSequence_DifferentSeedDiffers()
    {
        var a = RngStreams.FromSeed(1);
        var b = RngStreams.FromSeed(1);
        var c = RngStreams.FromSeed(2);
        bool anyDiff = false;
        for (int i = 0; i < 100; i++)
        {
            ulong x = a.NextU64(RngStream.StreetSpawn);
            Assert.Equal(x, b.NextU64(RngStream.StreetSpawn));
            if (x != c.NextU64(RngStream.StreetSpawn)) anyDiff = true;
        }
        Assert.True(anyDiff);
    }

    [Fact]
    public void NewStreamStreetSpawn_HasValue12_AndCountIs13()
    {
        Assert.Equal(12, (int)RngStream.StreetSpawn);
        Assert.Equal(13, RngStreams.Count);
        Assert.Equal(52, RngStreams.StateWordCount);
    }

    [Fact]
    public void CopyingStruct_ForksState_AsWhatIfSandboxNeeds()
    {
        var original = RngStreams.FromSeed(Seed);
        original.NextU64(RngStream.Weather);
        var copy = original; // copy theo gia tri (InlineArray, khong chia se mang)

        ulong fromCopy = copy.NextU64(RngStream.Weather);
        ulong fromOriginal = original.NextU64(RngStream.Weather);
        Assert.Equal(fromOriginal, fromCopy); // ca hai tiep tuc dung chuoi
        copy.NextU64(RngStream.Weather);
        Assert.NotEqual(copy.NextU64(RngStream.Weather), original.NextU64(RngStream.Weather)); // nhung da tach roi
    }

    [Fact]
    public void Unseeded_Default_ThrowsInsteadOfSilentlyReturningZero()
    {
        RngStreams rng = default;
        Assert.False(rng.IsSeeded);
        Assert.Throws<InvalidOperationException>(() => rng.NextU64(RngStream.CustomerArrival));
        Assert.True(RngStreams.FromSeed(7).IsSeeded);
    }

    [Fact]
    public void NextUInt_StaysBelowExclusiveMax_RoughlyUniform_AndRejectsZero()
    {
        var rng = RngStreams.FromSeed(Seed);
        var buckets = new int[10];
        for (int i = 0; i < 100_000; i++)
        {
            uint v = rng.NextUInt(RngStream.CustomerChoice, 10);
            Assert.True(v < 10);
            buckets[v]++;
        }
        foreach (int c in buckets) Assert.InRange(c, 9_500, 10_500); // +-5% (>= 5 sigma)
        Assert.Throws<ArgumentOutOfRangeException>(() => rng.NextUInt(RngStream.CustomerChoice, 0));
        Assert.Equal(0u, rng.NextUInt(RngStream.CustomerChoice, 1));
    }

    [Fact]
    public void InvalidStream_Throws()
    {
        var rng = RngStreams.FromSeed(Seed);
        Assert.Throws<ArgumentOutOfRangeException>(() => rng.NextU64((RngStream)13));
    }
}
