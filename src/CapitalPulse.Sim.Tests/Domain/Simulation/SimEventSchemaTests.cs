using CapitalPulse.Sim.Domain.Simulation;

namespace CapitalPulse.Sim.Tests.Domain.Simulation;

/// <summary>BUG-009 (QA VS1.1): schema SimEvent v1 theo 04 Sec 20.8 -- 0..6 doi so, payload nodePath bien do dai,
/// EventLogHasher bam ca so doi so, do dai payload, so su kien va seq (v0.11.2).</summary>
public class SimEventSchemaTests
{
    private static SimEvent E(ulong seq, ushort code, long[] args, ushort[]? path = null, byte sec = 3, uint agent = 4411)
        => SimEvent.Create(seq, code, sec, agent, args, path);

    [Fact]
    public void Create_SupportsZeroToSixArgs_AndRejectsMore()
    {
        for (int n = 0; n <= 6; n++)
        {
            var args = Enumerable.Range(1, n).Select(i => (long)i * 10).ToArray();
            var e = E(1, 99, args);
            Assert.Equal(n, e.ArgCount);
            for (int i = 0; i < n; i++) Assert.Equal(args[i], e.GetArg(i));
            Assert.Throws<ArgumentOutOfRangeException>(() => e.GetArg(n));
        }
        Assert.Throws<ArgumentOutOfRangeException>(() => E(1, 99, new long[7]));
    }

    [Fact]
    public void Create_ValidatesSecRange_AndNormalizesEmptyPath()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => E(1, 1, [], sec: 60));
        Assert.Equal(59, E(1, 1, [], sec: 59).Sec);
        Assert.Null(E(1, 1, [], []).NodePath);
        Assert.Equal(E(1, 1, [], null), E(1, 1, [], []));
    }

    [Fact]
    public void SpecExampleSpawned_ThreeArgsPlusNodePath_RoundTripsThroughAccessors()
    {
        // Sec 20.8.3 vi du: [1,3,4411,2891772,2,140,[0,1,2,3]]
        var e = E(88120, 1, [2891772, 2, 140], [0, 1, 2, 3], sec: 3, agent: 4411);
        Assert.Equal(3, e.ArgCount);
        Assert.Equal(new ushort[] { 0, 1, 2, 3 }, e.NodePath);
        Assert.Equal(2891772L, e.Arg0);
        Assert.Equal(140L, e.Arg2);
    }

    [Fact]
    public void Equality_ComparesPathContents_NotReference()
    {
        Assert.Equal(E(1, 1, [5], [1, 2]), E(1, 1, [5], [1, 2]));
        Assert.NotEqual(E(1, 1, [5], [1, 2]), E(1, 1, [5], [1, 3]));
        Assert.NotEqual(E(1, 1, [5], [1, 2]), E(1, 1, [5]));
    }

    private static ulong H(params SimEvent[] events) => EventLogHasher.Chain(0, events);

    [Fact]
    public void Hash_DistinguishesArgCount_EvenWhenTrailingArgIsZero()
    {
        // 2 doi so (7, 0) khac 1 doi so (7): neu khong bam argCount, hai su kien co the trung noi dung byte.
        Assert.NotEqual(H(E(1, 20, [7])), H(E(1, 20, [7, 0])));
        Assert.NotEqual(H(E(1, 20, [])), H(E(1, 20, [0])));
    }

    [Fact]
    public void Hash_DistinguishesPathLength_AndPathContents()
    {
        Assert.NotEqual(H(E(1, 1, [2])), H(E(1, 1, [2], [0])));
        Assert.NotEqual(H(E(1, 1, [2], [0, 1])), H(E(1, 1, [2], [0, 2])));
        // payload khong the "tran" sang doi so: (args=[1], path=[2]) khac (args=[1,2], path=null)
        Assert.NotEqual(H(E(1, 1, [1], [2])), H(E(1, 1, [1, 2])));
    }

    [Fact]
    public void Hash_IncludesSeq_AndEventCountBoundary()
    {
        Assert.NotEqual(H(E(1, 24, [0, 1])), H(E(2, 24, [0, 1])));
        // 2 su kien trong 1 tick khac voi 1 su kien o tick nay + 1 su kien o tick sau (ranh gioi tick)
        var a = E(1, 24, [0, 1]);
        var b = E(2, 24, [0, 2]);
        ulong oneTick = EventLogHasher.Chain(0, [a, b]);
        ulong twoTicks = EventLogHasher.Chain(EventLogHasher.Chain(0, [a]), [b]);
        Assert.NotEqual(oneTick, twoTicks);
        Assert.NotEqual(0UL, EventLogHasher.Chain(0, [])); // tick rong van de lai dau vet
    }

    [Fact]
    public void Hash_IsOrderSensitive_AndDeterministic()
    {
        var a = E(1, 24, [0, 1]);
        var b = E(2, 3, [2, 1, 0]);
        Assert.NotEqual(EventLogHasher.Chain(0, [a, b]), EventLogHasher.Chain(0, [b, a]));
        Assert.Equal(EventLogHasher.Chain(5, [a, b]), EventLogHasher.Chain(5, [a, b]));
    }

    [Fact]
    public void GoldenEventLogHash_V1_FrozenForRegression()
    {
        // Golden doi CO CHU DICH o v0.11.2 (schema v1: them seq/argCount/pathLen/eventCount/SchemaTag).
        ulong h = EventLogHasher.Chain(0, [
            E(88120, 1, [2891772, 2, 140], [0, 1, 2, 3]),
            E(88121, 3, [2, 1, 0]),
            E(88122, 24, [36, 3], sec: 0, agent: 0),
        ]);
        Assert.Equal(13062409904373924365UL, h);
    }

    [Fact]
    public void PeriodChangedGoldenAfterThreeDays_ThroughKernel()
    {
        var kernel = new CapitalPulse.Sim.Application.Simulation.SimulationKernel(
            pipeline: [new TimeSystem()], initialState: WorldState.CreateSeeded(1));
        ulong last = 0;
        for (int i = 0; i < 3 * 1440; i++) last = kernel.AdvanceTick().EventLogHash;
        Assert.Equal(17672442488588267448UL, last);
    }
}
