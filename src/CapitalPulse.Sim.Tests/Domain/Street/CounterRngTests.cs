using CapitalPulse.Sim.Domain.Primitives;
using CapitalPulse.Sim.Domain.Street;

namespace CapitalPulse.Sim.Tests.Domain.Street;

/// <summary>VS1.1: <see cref="CounterRng"/> -- RNG theo bo dem, khong trang thai (04 Sec 20.2, DEC-131).</summary>
public class CounterRngTests
{
    private const ulong Seed = 20_251_117UL;

    [Fact]
    public void Hash_MatchesSpecFormulaExactly()
    {
        // Sec 20.2: Mix(Mix(Mix(worldSeed ^ kind) + agentId) + counter)
        foreach (var kind in Enum.GetValues<StreetRngKind>())
        {
            ulong expected = SplitMix64.Mix(SplitMix64.Mix(SplitMix64.Mix(Seed ^ (ulong)kind) + 77) + 5);
            Assert.Equal(expected, CounterRng.Hash(Seed, kind, 77, 5));
        }
    }

    [Fact]
    public void Hash_IsPure_SameInputsSameOutput_AnyCallOrder()
    {
        ulong a1 = CounterRng.Hash(Seed, StreetRngKind.Balk, 10, 0);
        _ = CounterRng.Hash(Seed, StreetRngKind.Patience, 11, 3); // "xu ly agent khac" xen giua
        ulong a2 = CounterRng.Hash(Seed, StreetRngKind.Balk, 10, 0);
        Assert.Equal(a1, a2);
    }

    [Fact]
    public void DifferentKindAgentCounterOrSeed_GiveDifferentHashes()
    {
        var seen = new HashSet<ulong>();
        foreach (var kind in Enum.GetValues<StreetRngKind>())
            for (uint agent = 1; agent <= 20; agent++)
                for (uint counter = 0; counter < 5; counter++)
                    Assert.True(seen.Add(CounterRng.Hash(Seed, kind, agent, counter)));
        Assert.NotEqual(CounterRng.Hash(Seed, StreetRngKind.Choice, 1, 0), CounterRng.Hash(Seed + 1, StreetRngKind.Choice, 1, 0));
    }

    [Fact]
    public void NextUInt_InRange_AndRoughlyUniform_OverCounters()
    {
        var buckets = new int[10];
        for (uint c = 0; c < 100_000; c++)
        {
            uint v = CounterRng.NextUInt(Seed, StreetRngKind.Persona, 42, c, 10);
            Assert.True(v < 10);
            buckets[v]++;
        }
        foreach (int count in buckets) Assert.InRange(count, 9_500, 10_500);
    }

    [Fact]
    public void NextUInt_ExclusiveMaxZero_Throws_AndOneAlwaysZero()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CounterRng.NextUInt(Seed, StreetRngKind.Choice, 1, 0, 0));
        Assert.Equal(0u, CounterRng.NextUInt(Seed, StreetRngKind.Choice, 1, 0, 1));
    }

    [Fact]
    public void ProcessingOrderOfTwoAgents_DoesNotChangeTheirDraws()
    {
        // Cung giay, agent 1 roi agent 2 ... hay nguoc lai: ket qua tung agent khong doi (khong co state chia se).
        uint[] forward = [CounterRng.NextUInt(Seed, StreetRngKind.Balk, 1, 0, 10_000), CounterRng.NextUInt(Seed, StreetRngKind.Balk, 2, 0, 10_000)];
        uint b2 = CounterRng.NextUInt(Seed, StreetRngKind.Balk, 2, 0, 10_000);
        uint b1 = CounterRng.NextUInt(Seed, StreetRngKind.Balk, 1, 0, 10_000);
        Assert.Equal(forward[0], b1);
        Assert.Equal(forward[1], b2);
    }

    [Fact]
    public void GoldenVectors_FrozenForRegression()
    {
        Assert.Equal(4932597578580962389UL, CounterRng.Hash(Seed, StreetRngKind.Persona, 1, 0));
        Assert.Equal(11600389709133327480UL, CounterRng.Hash(Seed, StreetRngKind.Choice, 7, 3));
        Assert.Equal(4110393092669130242UL, CounterRng.Hash(0, StreetRngKind.Incident, uint.MaxValue, uint.MaxValue));
    }
}
