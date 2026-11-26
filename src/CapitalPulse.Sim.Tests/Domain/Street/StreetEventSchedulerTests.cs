using CapitalPulse.Sim.Domain.Primitives;
using CapitalPulse.Sim.Domain.Street;
using CapitalPulse.Sim.Domain.Time;

namespace CapitalPulse.Sim.Tests.Domain.Street;

/// <summary>VS1.1: <see cref="StreetEventScheduler"/> -- min-heap, khoa (SimSecond, Phase, Seq) (04 Sec 20.3, DEC-131).</summary>
public class StreetEventSchedulerTests
{
    private static SimSecond S(int v) => SimSecond.FromValue(v);

    [Fact]
    public void SameSecond_ReleaseBeforeArriveBeforeDecide_RegardlessOfInsertionOrder()
    {
        var sch = new StreetEventScheduler();
        sch.Schedule(S(100), SchedulePhase.Decide, kind: 3, entityId: 1);
        sch.Schedule(S(100), SchedulePhase.Arrive, kind: 2, entityId: 2);
        sch.Schedule(S(100), SchedulePhase.Release, kind: 1, entityId: 3);

        var order = new List<ushort>();
        while (sch.TryPopDue(S(101), out var e)) order.Add(e.Kind);
        Assert.Equal(new ushort[] { 1, 2, 3 }, order);
    }

    [Fact]
    public void SameSecondAndPhase_OrderedBySeq_FifoByScheduling()
    {
        var sch = new StreetEventScheduler();
        for (uint id = 10; id < 20; id++) sch.Schedule(S(5), SchedulePhase.Arrive, 0, id);
        for (uint id = 10; id < 20; id++)
        {
            Assert.True(sch.TryPopDue(S(6), out var e));
            Assert.Equal(id, e.EntityId);
        }
        Assert.False(sch.TryPopDue(S(6), out _));
    }

    [Fact]
    public void RandomInsertions_PopInStrictKeyOrder_MatchesStableSort()
    {
        var rng = RngStreamsForTests(777);
        var sch = new StreetEventScheduler();
        var model = new List<ScheduledEvent>();
        for (int i = 0; i < 5000; i++)
        {
            int sec = (int)(NextU32(ref rng) % 600);
            var phase = (SchedulePhase)(NextU32(ref rng) % 3);
            ulong seq = sch.Schedule(S(sec), phase, (ushort)(i % 7), (uint)i, i);
            model.Add(new ScheduledEvent(S(sec), phase, seq, (ushort)(i % 7), (uint)i, i));
        }
        var expected = model.OrderBy(e => e.Sec.Value).ThenBy(e => (byte)e.Phase).ThenBy(e => e.Seq).ToList();

        var actual = new List<ScheduledEvent>();
        while (sch.TryPopDue(S(int.MaxValue), out var e)) actual.Add(e);
        Assert.Equal(expected, actual);
        Assert.Equal(0, sch.Count);
    }

    [Fact]
    public void TryPopDue_RespectsExclusiveUpperBound_ForTickProcessingLoop()
    {
        var sch = new StreetEventScheduler();
        sch.Schedule(SimSecond.FromTick(10, 59), SchedulePhase.Arrive, 0, 1); // giay cuoi cua tick 10
        sch.Schedule(SimSecond.FromTick(11, 0), SchedulePhase.Arrive, 0, 2);  // giay dau cua tick 11

        Assert.True(sch.TryPopDue(SimSecond.StartOfTick(11), out var e1));    // tick 10 xu ly [600,659]
        Assert.Equal(1u, e1.EntityId);
        Assert.False(sch.TryPopDue(SimSecond.StartOfTick(11), out _));        // su kien cua tick 11 chua den han
        Assert.True(sch.TryPopDue(SimSecond.StartOfTick(12), out var e2));
        Assert.Equal(2u, e2.EntityId);
    }

    [Fact]
    public void SnapshotSorted_ThenRestore_ProducesIdenticalFuture_IncludingNewSeq()
    {
        var original = new StreetEventScheduler();
        for (int i = 0; i < 300; i++) original.Schedule(S((i * 37) % 200), (SchedulePhase)(i % 3), (ushort)i, (uint)i);
        // rut vai su kien truoc khi chup
        for (int i = 0; i < 20; i++) original.TryPopDue(S(int.MaxValue), out _);

        var snap = original.SnapshotSorted();
        Assert.True(snap.SequenceEqual(snap.OrderBy(e => e.Sec.Value).ThenBy(e => (byte)e.Phase).ThenBy(e => e.Seq)));

        var restored = StreetEventScheduler.Restore(snap, original.NextSeq);
        Assert.Equal(original.Count, restored.Count);

        // them cung 1 su kien moi vao ca hai => Seq giong nhau; pop het => cung chuoi
        Assert.Equal(original.Schedule(S(50), SchedulePhase.Release, 999, 999), restored.Schedule(S(50), SchedulePhase.Release, 999, 999));
        while (original.TryPopDue(S(int.MaxValue), out var a))
        {
            Assert.True(restored.TryPopDue(S(int.MaxValue), out var b));
            Assert.Equal(a, b);
        }
        Assert.Equal(0, restored.Count);
    }

    [Fact]
    public void Restore_RejectsInconsistentSnapshot()
    {
        var ev = new ScheduledEvent(S(1), SchedulePhase.Arrive, Seq: 5, Kind: 0, EntityId: 0, Arg: 0);
        Assert.Throws<ArgumentException>(() => StreetEventScheduler.Restore([ev], nextSeq: 5));
    }

    [Fact]
    public void GrowsBeyondInitialCapacity_AndTryPeekDoesNotRemove()
    {
        var sch = new StreetEventScheduler();
        for (int i = 0; i < 1000; i++) sch.Schedule(S(1000 - i), SchedulePhase.Decide, 0, (uint)i);
        Assert.Equal(1000, sch.Count);
        Assert.True(sch.TryPeek(out var top));
        Assert.Equal(1, top.Sec.Value);
        Assert.Equal(1000, sch.Count);
    }

    // PRNG xorshift nho CHI cho test (khong dung System.Random de test chinh no cung tat dinh).
    private static ulong RngStreamsForTests(ulong seed) => SplitMix64.Mix(seed);
    private static uint NextU32(ref ulong state) => (uint)(SplitMix64.Next(ref state) >> 32);
}
