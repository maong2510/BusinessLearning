using CapitalPulse.Sim.Domain.Fnb;
using CapitalPulse.Sim.Domain.Primitives;
using CapitalPulse.Sim.Domain.Street;
using CapitalPulse.Sim.Domain.Time;

namespace CapitalPulse.Sim.Tests.Domain.Street;

/// <summary>VS1.3: <see cref="StreetState"/> (SoA) -- slot, hang doi FIFO, ghe, clone sau, hash (quy tac Sec 20.3 v0.11.2) + PaymentTiming cua FnbFormatProfile.</summary>
public class StreetStateTests
{
    private static StreetState New() => new(capacity: 8, storeCount: 2, maxStations: 1, maxSeats: 4, spawnNodeCount: 2);

    private static ulong Hash(StreetState s)
    {
        var h = Fnv1a64.Create();
        s.HashInto(ref h);
        return h.Value;
    }

    [Fact]
    public void AllocateSlot_ReturnsLowestFreeSlot_AndFullReturnsMinusOne()
    {
        var s = New();
        for (int i = 0; i < 8; i++)
        {
            int slot = s.AllocateSlot();
            Assert.Equal(i, slot);
            s.State[slot] = (byte)AgentState.Walking;
        }
        Assert.Equal(-1, s.AllocateSlot());
        Assert.Equal(8, s.ActiveCount);
        s.FreeSlot(3);
        Assert.Equal(3, s.AllocateSlot());   // tai dung slot nho nhat (tat dinh), nhung AgentId khong tai dung (do WorldState cap)
        Assert.Equal(7, s.ActiveCount);
    }

    [Fact]
    public void FreeSlot_ResetsEveryColumn()
    {
        var s = New();
        s.AgentId[2] = 9; s.State[2] = 5; s.Outcome[2] = 3; s.Persona[2] = 2; s.Method[2] = 1; s.Channel[2] = 1; s.BudgetMinor[2] = 99; s.PatienceSec[2] = 7;
        s.SpeedCmPerSec[2] = 120; s.StoreIdx[2] = 1; s.AtNode[2] = 4; s.OriginNode[2] = 1; s.ExitNode[2] = 5; s.SpawnSec[2] = 8; s.JoinSec[2] = 9; s.OrderedSec[2] = 10;
        s.SeatId[2] = 3; s.DwellSec[2] = 100; s.TicketId[2] = 4; s.AppearanceSeed[2] = 5; s.Flags[2] = 0xFF;
        s.FreeSlot(2);
        var fresh = New();
        Assert.Equal(Hash(fresh), Hash(s));
        Assert.Equal(-1, s.StoreIdx[2]);
    }

    [Fact]
    public void Queue_IsFifo_RemoveFromMiddleKeepsOrder_PerStoreIndependent()
    {
        var s = New();
        s.QueueAdd(0, 5); s.QueueAdd(0, 2); s.QueueAdd(0, 7); s.QueueAdd(1, 1);
        Assert.Equal(5, s.QueueHead(0));
        Assert.True(s.QueueRemove(0, 2));
        Assert.False(s.QueueRemove(0, 2));
        Assert.Equal(2, s.QueueCount[0]);
        Assert.Equal(5, s.QueueHead(0));
        Assert.True(s.QueueRemove(0, 5));
        Assert.Equal(7, s.QueueHead(0));
        Assert.Equal(1, s.QueueHead(1));
        Assert.Equal(-1, New().QueueHead(0));

        s.SeatWaitAdd(1, 3); s.SeatWaitAdd(1, 4);
        Assert.Equal(3, s.SeatWaitHead(1));
        Assert.True(s.SeatWaitRemove(1, 3));
        Assert.Equal(4, s.SeatWaitHead(1));
    }

    [Fact]
    public void FirstFreeSeat_LowestIdFirst()
    {
        var s = New();
        Assert.Equal(1, s.FirstFreeSeat(0, 4));
        s.SeatOwner[0] = 3; s.SeatOwner[1] = 4;
        Assert.Equal(3, s.FirstFreeSeat(0, 4));
        s.SeatOwner[2] = 1; s.SeatOwner[3] = 2;
        Assert.Equal(0, s.FirstFreeSeat(0, 4));          // day
        Assert.Equal(1, s.FirstFreeSeat(1, 4));          // quan khac con trong
        Assert.Equal(0, s.FirstFreeSeat(0, 2));          // chi xet 2 ghe dau (quan chi co 2 ghe): da day
    }

    [Fact]
    public void Flags_SetClearHas()
    {
        var s = New();
        s.SetFlag(1, AgentFlags.SeatReserved | AgentFlags.PrepStarted);
        Assert.True(s.HasFlag(1, AgentFlags.SeatReserved));
        Assert.True(s.HasFlag(1, AgentFlags.PrepStarted));
        s.ClearFlag(1, AgentFlags.SeatReserved);
        Assert.False(s.HasFlag(1, AgentFlags.SeatReserved));
        Assert.True(s.HasFlag(1, AgentFlags.PrepStarted));
    }

    [Fact]
    public void Clone_IsDeep_EqualHash_AndIndependent()
    {
        var a = New();
        a.AgentId[0] = 1; a.State[0] = (byte)AgentState.QueuedOrder; a.QueueAdd(0, 0); a.DemandAccMicro = 123;
        a.Quota(QuotaKind.Choice)[0] = 77;
        a.Scheduler.Schedule(SimSecond.FromValue(500), SchedulePhase.Arrive, 2, 1, 0);
        var b = a.Clone();
        Assert.Equal(Hash(a), Hash(b));

        b.State[0] = (byte)AgentState.Ordering;
        Assert.NotEqual(Hash(a), Hash(b));
        Assert.Equal((byte)AgentState.QueuedOrder, a.State[0]);

        var c = a.Clone();
        c.Scheduler.TryPopDue(SimSecond.FromValue(1000), out _);
        Assert.Equal(1, a.Scheduler.Count);              // heap cua ban goc khong doi
        Assert.NotEqual(Hash(a), Hash(c));

        var d = a.Clone();
        d.Quota(QuotaKind.Channel)[1]++;
        Assert.Equal(77, a.Quota(QuotaKind.Choice)[0]);
        Assert.NotEqual(Hash(a), Hash(d));
    }

    [Fact]
    public void Hash_CoversEveryKindOfSimTruth_SingleFieldChangeChangesHash()
    {
        // Quy tac Sec 20.3 v0.11.2: cot agent, hang doi, quay, ghe, quota, bo tich nhu cau, thong ke, heap scheduler deu vao StateHash.
        var baseState = New();
        baseState.AgentId[0] = 1; baseState.State[0] = (byte)AgentState.Walking;
        ulong h0 = Hash(baseState);

        Action<StreetState>[] mutations =
        [
            s => s.AgentId[0] = 2, s => s.Outcome[0] = 1, s => s.Persona[0] = 1, s => s.Method[0] = 1, s => s.Channel[0] = 1, s => s.BudgetMinor[0] = 5,
            s => s.PatienceSec[0] = 5, s => s.SpeedCmPerSec[0] = 5, s => s.StoreIdx[0] = 0, s => s.AtNode[0] = 3, s => s.OriginNode[0] = 3, s => s.ExitNode[0] = 3,
            s => s.SpawnSec[0] = 3, s => s.JoinSec[0] = 3, s => s.OrderedSec[0] = 3, s => s.SeatId[0] = 3, s => s.DwellSec[0] = 3, s => s.TicketId[0] = 3,
            s => s.AppearanceSeed[0] = 3, s => s.Flags[0] = 3,
            s => s.QueueAdd(0, 0), s => s.SeatWaitAdd(0, 0), s => s.TempStaff[0] = 1, s => s.SeatOwner[0] = 0,
            // [VS1.5] bep that, quay, he so dich vu, su co, vong bo ve, phan hoi cho
            s => s.SvcMultQ16[0] = 77, s => s.PlannedMakeSec[0] = 5, s => s.Order[0].ActiveServers = 0, s => s.Order[1].Enqueue(1),
            s => s.Kitchen[0].Enqueue(new CapitalPulse.Sim.Domain.Kitchen.PrepTicket(1, 1, 1, CapitalPulse.Sim.Domain.Ordering.OrderChannel.DineIn, 10, 100, 10_000, null)),
            s => s.Kitchen[1].ActiveSlots = 0, s => s.WalkoutSec[0] = 5, s => s.WalkoutTotal[0] = 1, s => s.IncId[0] = 3, s => s.IncSeverity[1] = 2, s => s.IncDecisionTick[2] = 4, s => s.ResponsesRejected = 1,
            s => s.IncidentStarts[1] = 1, s => s.IncidentCooldownUntilTick[4] = 9, s => s.IncidentResolvedCounts[2] = 1, s => { s.IncId[0] = 5; s.EnqueueResponse(5, IncidentResponse.AddStaff); }, s => s.StoreAnnouncedOpen[0] = true,
            s => s.QuotaAcc[0] = 5, s => s.DemandAccMicro = 1, s => s.Initialized = true, s => s.SpawnedCount = 1, s => s.DespawnedCount = 1, s => s.OutcomeCounts[2] = 1,
            s => s.Scheduler.Schedule(SimSecond.FromValue(9), SchedulePhase.Release, 1, 1, 0),
            // [VS1.6, STS5] gia khoa theo don, gia niem yet + phien ban menu theo quan, lenh doi gia cho
            s => s.PriceMinor[0] = 50_000, s => s.MenuVersion[0] = 2, s => s.ListedPriceMinor[1] = 55_000, s => s.StoreMenuVersion[0] = 3, s => s.EnqueuePriceChange(0, 60_000),
        ];
        var seen = new HashSet<ulong> { h0 };
        foreach (var m in mutations)
        {
            var s = baseState.Clone();
            m(s);
            Assert.True(seen.Add(Hash(s)), "mot thay doi nho khong lam doi hash");
        }
    }

    [Fact]
    public void Hash_SchemaTagIsSts5_AndEnqueueResponse_GivesAReasonForEveryRejection()
    {
        Assert.Equal(0x35535453, StreetState.StateSchemaTag);   // "STS5" (little-endian: 'S','T','S','5'; VS1.6 gia khoa)
        var s = new StreetState(capacity: 8, storeCount: 2, maxStations: 4, maxSeats: 4, spawnNodeCount: 2);   // tran slot bep 4 (nhan vien thoi vu con cho)
        Assert.Equal(ResponseResult.UnknownIncident, s.EnqueueResponse(7, IncidentResponse.AddStaff));       // khong co su co
        s.IncId[0] = 7; s.IncNumber[0] = 1; s.IncStore[0] = 0;
        Assert.Equal(ResponseResult.InvalidCode, s.EnqueueResponse(7, IncidentResponse.None));
        Assert.Equal(ResponseResult.Accepted, s.EnqueueResponse(7, IncidentResponse.AddStaff));
        Assert.Equal(ResponseResult.AlreadyDecided, s.EnqueueResponse(7, IncidentResponse.Voucher));          // lenh thu 2 cung su co (cung tick)
        s.PendingRespCount = 0; s.IncDecision[0] = 1;
        Assert.Equal(ResponseResult.AlreadyDecided, s.EnqueueResponse(7, IncidentResponse.AddStaff));         // da quyet dinh
        s.IncDecision[0] = 0; s.TempStaff[0] = s.TempStaffCap;
        Assert.Equal(ResponseResult.NoCapacity, s.EnqueueResponse(7, IncidentResponse.AddStaff));             // da du nhan vien thoi vu
        Assert.Equal(ResponseResult.Accepted, s.EnqueueResponse(7, IncidentResponse.Voucher));                // dong bay khac van nhan
        for (uint id = 100; s.PendingRespCount < StreetState.MaxPendingResponses; id++) { s.PendingRespIncident[s.PendingRespCount] = id; s.PendingRespCode[s.PendingRespCount++] = 1; }
        s.PendingRespIncident[0] = 1; s.IncId[1] = 8; s.IncNumber[1] = 1;
        Assert.Equal(ResponseResult.QueueFull, s.EnqueueResponse(8, IncidentResponse.DoNothing));
    }

    [Fact]
    public void Hash_OfEmptySlots_IsCompact_AndIndependentOfStaleDataAfterFree()
    {
        var a = New();
        var b = New();
        b.AgentId[4] = 9; b.State[4] = (byte)AgentState.Paying;
        b.FreeSlot(4);
        Assert.Equal(Hash(a), Hash(b));
    }

    [Fact]
    public void Constructor_RejectsNonPositiveSizes()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new StreetState(0, 1, 1, 1, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => new StreetState(1, 0, 1, 1, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => new StreetState(1, 1, 1, 1, 0));
    }

    // ---- PaymentTiming theo FnbFormat (Eco 18.3.1, 18.8.5, O-6) ----
    [Theory]
    [InlineData(FnbFormat.Beverage, PaymentTiming.AtPickup)]
    [InlineData(FnbFormat.StreetSnack, PaymentTiming.AtPickup)]
    [InlineData(FnbFormat.OfficePho, PaymentTiming.AtPickup)]
    [InlineData(FnbFormat.Freeform, PaymentTiming.AtPickup)]
    [InlineData(FnbFormat.HotPot, PaymentTiming.AfterDwell)]
    [InlineData(FnbFormat.RiceMeal, PaymentTiming.AfterDwell)]
    public void FnbFormatProfile_PaymentTiming_PerEconomist(FnbFormat format, PaymentTiming expected)
        => Assert.Equal(expected, FnbFormatProfile.Of(format).PaymentTiming);

    [Fact]
    public void FnbFormatProfile_ExistingValuesUnchanged_ByAddingPaymentTiming()
    {
        var beverage = FnbFormatProfile.Of(FnbFormat.Beverage);
        Assert.Equal(90, beverage.AvgDwellMinutes);
        Assert.Equal(3_500, beverage.PeakConcentrationBps);
        Assert.Equal(16, beverage.MinSqmPerSeatTenth);
        Assert.Equal(6, FnbFormatProfile.Table.Count);
    }
}
