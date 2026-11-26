using CapitalPulse.Sim.Domain.Kitchen;
using CapitalPulse.Sim.Domain.Ordering;
using CapitalPulse.Sim.Domain.Primitives;

namespace CapitalPulse.Sim.Tests.Domain.Kitchen;

/// <summary>VS1.5 (04 Sec 20.5): <see cref="KitchenQueue"/> THAT -- DequeueNext, policy Fifo/DineInPriority/EDF, tie-break khong phu thuoc thu tu chen, T_cancel, huy ve, slot dong, hash chuan tac.</summary>
public class KitchenQueueTests
{
    private static PrepTicket T(uint id, OrderChannel ch, int enq, int prep = 100, int theta = 10_000, int? sla = null) => new(id, id, 1, ch, enq, prep, theta, sla);

    private static ulong Hash(KitchenQueue q) { var h = Fnv1a64.Create(); q.HashInto(ref h); return h.Value; }

    [Fact]
    public void DequeueNext_RespectsSlotCount_AndFreesOnComplete()
    {
        var q = new KitchenQueue(1, slots: 2);
        for (uint i = 1; i <= 4; i++) q.Enqueue(T(i, OrderChannel.DineIn, 0, prep: 100));
        Assert.True(q.TryStartNext(0, out var a)); Assert.Equal(1u, a.Ticket.TicketId); Assert.Equal(0, a.SlotIndex); Assert.Equal(100, a.EndSec);
        Assert.True(q.TryStartNext(0, out var b)); Assert.Equal(2u, b.Ticket.TicketId); Assert.Equal(1, b.SlotIndex);
        Assert.False(q.TryStartNext(0, out _));                    // het slot
        Assert.Equal(2, q.PendingCount); Assert.Equal(2, q.BusyCount);
        Assert.Equal(1u, q.Complete(0));
        Assert.True(q.TryStartNext(100, out var c)); Assert.Equal(3u, c.Ticket.TicketId); Assert.Equal(0, c.SlotIndex); Assert.Equal(200, c.EndSec);
    }

    [Fact]
    public void Policy_Fifo_OrdersByEnqueuedThenTicketId()
    {
        var q = new KitchenQueue(1, 1, KitchenPriorityPolicy.Fifo);
        q.Enqueue(T(5, OrderChannel.Delivery, 10)); q.Enqueue(T(3, OrderChannel.DineIn, 20)); q.Enqueue(T(4, OrderChannel.Takeaway, 10));
        var order = Drain(q);
        Assert.Equal([4u, 5u, 3u], order);                         // (10,#4) (10,#5) (20,#3)
    }

    [Fact]
    public void Policy_DineInPriority_ServesDineInFirst_ThenEnqueuedThenTicketId()
    {
        var q = new KitchenQueue(1, 1, KitchenPriorityPolicy.DineInPriority);
        q.Enqueue(T(1, OrderChannel.Delivery, 0)); q.Enqueue(T(2, OrderChannel.Takeaway, 5)); q.Enqueue(T(3, OrderChannel.DineIn, 50)); q.Enqueue(T(4, OrderChannel.DineIn, 40));
        Assert.Equal([4u, 3u, 1u, 2u], Drain(q));                  // dine-in (40 < 50) truoc, roi con lai theo (enq, id)
    }

    [Fact]
    public void Policy_EarliestDeadlineFirst_OrdersBySla_NullLast()
    {
        var q = new KitchenQueue(1, 1, KitchenPriorityPolicy.EarliestDeadlineFirst);
        q.Enqueue(T(1, OrderChannel.DineIn, 0)); q.Enqueue(T(2, OrderChannel.Delivery, 1, sla: 900)); q.Enqueue(T(3, OrderChannel.Delivery, 2, sla: 600)); q.Enqueue(T(4, OrderChannel.Takeaway, 0));
        Assert.Equal([3u, 2u, 1u, 4u], Drain(q));
    }

    [Theory]
    [InlineData(KitchenPriorityPolicy.Fifo)]
    [InlineData(KitchenPriorityPolicy.DineInPriority)]
    [InlineData(KitchenPriorityPolicy.EarliestDeadlineFirst)]
    public void TieBreak_DoesNotDependOnInsertionOrder_AllPermutations(KitchenPriorityPolicy policy)
    {
        // 5 ve CUNG khoa uu tien tru TicketId (cung kenh, cung EnqueuedSec, cung SLA): moi hoan vi 5! = 120 phai ra cung thu tu tang theo TicketId (Sec 3.4.4) va cung hash.
        uint[] ids = [9, 2, 7, 4, 5];
        var perms = Permutations(ids).ToList();
        Assert.Equal(120, perms.Count);
        List<uint>? expectedOrder = null; ulong? expectedHash = null;
        foreach (var perm in perms)
        {
            var q = new KitchenQueue(1, 1, policy);
            foreach (uint id in perm) q.Enqueue(T(id, OrderChannel.Delivery, 30, sla: 700));
            ulong h = Hash(q);
            var order = Drain(q);
            expectedOrder ??= order; expectedHash ??= h;
            Assert.Equal(expectedOrder, order);
            Assert.Equal(expectedHash, h);                         // hash chuan tac khong phu thuoc vi tri mang
        }
        Assert.Equal([2u, 4u, 5u, 7u, 9u], expectedOrder);
    }

    [Fact]
    public void TryCancelPending_OnlyBeforeStart_AndCountsCancelled()
    {
        var q = new KitchenQueue(1, 1);
        q.Enqueue(T(1, OrderChannel.DineIn, 0)); q.Enqueue(T(2, OrderChannel.DineIn, 1));
        Assert.True(q.TryStartNext(0, out _));                     // ve 1 da bat dau
        Assert.False(q.TryCancelPending(1));                       // khong huy duoc ve da PrepStarted
        Assert.True(q.TryCancelPending(2));
        Assert.False(q.TryCancelPending(2));
        Assert.Equal(0, q.PendingCount);
        Assert.Equal(1, q.Metrics.CancelledPending);
    }

    [Fact]
    public void ExpireOverdueDelivery_TCancel_OnlyDelivery_NotStarted_NoCostMetricsForCancelled()
    {
        var q = new KitchenQueue(1, slots: 0, tCancelSec: 1_500);  // bep dung hinh (0 slot): moi ve chi cho
        q.Enqueue(T(1, OrderChannel.Delivery, 0)); q.Enqueue(T(2, OrderChannel.DineIn, 0)); q.Enqueue(T(3, OrderChannel.Delivery, 600));
        Span<uint> expired = stackalloc uint[4];
        Assert.Equal(0, q.ExpireOverdueDelivery(1_499, expired));
        Assert.Equal(1, q.ExpireOverdueDelivery(1_500, expired)); Assert.Equal(1u, expired[0]);   // ve 1 qua 25 phut
        Assert.Equal(1, q.ExpireOverdueDelivery(2_100, expired)); Assert.Equal(3u, expired[0]);
        Assert.Equal(1, q.PendingCount);                           // dine-in khong bao gio het han vi T_cancel
        var m = q.Metrics;
        Assert.Equal(2, m.ExpiredDelivery);
        Assert.Equal(0, m.StartedByChannel[2]);                    // chua tung bat dau => chua ton c_ing/c_pack (Eco 17.6.4 diem 1)
        Assert.Equal(0, m.ThetaBpsSumByChannel.Sum());
    }

    [Fact]
    public void ExpireOverdueDelivery_UsesSlaDeadline_WhenPresent()
    {
        var q = new KitchenQueue(1, 0, tCancelSec: 1_500);
        q.Enqueue(T(1, OrderChannel.Delivery, 0, sla: 300));
        Assert.Equal(0, q.ExpireOverdueDelivery(299));
        Assert.Equal(1, q.ExpireOverdueDelivery(300));
    }

    [Fact]
    public void ActiveSlots_Increase_TakesEffectOnNextStart_Decrease_DoesNotCutRunningTicket()
    {
        var q = new KitchenQueue(1, slots: 1, maxSlots: 4);
        q.Enqueue(T(1, OrderChannel.DineIn, 0)); q.Enqueue(T(2, OrderChannel.DineIn, 0));
        Assert.True(q.TryStartNext(0, out _));
        Assert.False(q.TryStartNext(0, out _));                    // 1 slot bi chiem
        q.ActiveSlots = 2;                                         // "goi them nhan vien" => hieu luc o lan DequeueNext ke tiep
        Assert.True(q.TryStartNext(10, out var s2)); Assert.Equal(1, s2.SlotIndex);
        q.ActiveSlots = 1;                                         // giam: slot 1 dang chay KHONG bi cat
        Assert.Equal(2, q.BusyCount);
        q.Enqueue(T(3, OrderChannel.DineIn, 20));
        Assert.False(q.TryStartNext(20, out _));
        Assert.Equal(1u, q.Complete(0));
        Assert.True(q.TryStartNext(100, out var s3)); Assert.Equal(0, s3.SlotIndex);   // slot 0 (< ActiveSlots) tai dung
        Assert.Throws<ArgumentOutOfRangeException>(() => q.ActiveSlots = 5);
    }

    [Fact]
    public void CompleteDue_ReleasesInEndOrder_AndMetricsAccumulate()
    {
        var q = new KitchenQueue(1, 2);
        q.Enqueue(T(1, OrderChannel.DineIn, 0, prep: 200, theta: 10_000)); q.Enqueue(T(2, OrderChannel.Takeaway, 0, prep: 100, theta: 9_500));
        q.TryStartNext(0, out _); q.TryStartNext(0, out _);
        Span<uint> done = stackalloc uint[4];
        Assert.Equal(0, q.CompleteDue(99, done));
        Assert.Equal(1, q.CompleteDue(100, done)); Assert.Equal(2u, done[0]);
        Assert.Equal(1, q.CompleteDue(300, done)); Assert.Equal(1u, done[0]);
        var m = q.Metrics;
        Assert.Equal(300, m.BusySlotSeconds);                      // 100 + 200
        Assert.Equal(10_000, m.ThetaBpsSumByChannel[0]); Assert.Equal(9_500, m.ThetaBpsSumByChannel[1]);   // CapacityDemand = Sum theta (Eco 17.6.3)
        Assert.Equal(1, m.StartedByChannel[0]); Assert.Equal(1, m.StartedByChannel[1]);
    }

    [Fact]
    public void Clone_IsDeep_SameHash_Independent()
    {
        var q = new KitchenQueue(1, 2);
        q.Enqueue(T(1, OrderChannel.DineIn, 0)); q.Enqueue(T(2, OrderChannel.Delivery, 5));
        q.TryStartNext(0, out _);
        var c = q.Clone();
        Assert.Equal(Hash(q), Hash(c));
        c.Enqueue(T(3, OrderChannel.DineIn, 9));
        Assert.NotEqual(Hash(q), Hash(c));
        Assert.Equal(1, q.PendingCount);
    }

    [Fact]
    public void Enqueue_RejectsInvalidTickets_AndCtorRejectsBadArgs()
    {
        var q = new KitchenQueue(1, 1);
        Assert.Throws<ArgumentException>(() => q.Enqueue(T(0, OrderChannel.DineIn, 0)));
        Assert.Throws<ArgumentOutOfRangeException>(() => q.Enqueue(T(1, OrderChannel.DineIn, 0, prep: 0)));
        Assert.Throws<ArgumentOutOfRangeException>(() => new KitchenQueue(1, 9, maxSlots: 8));
        Assert.Throws<ArgumentOutOfRangeException>(() => new KitchenQueue(1, 1, maxSlots: 0));
    }

    private static List<uint> Drain(KitchenQueue q)
    {
        var order = new List<uint>();
        int now = 0;
        while (q.TryStartNext(now, out var s)) { order.Add(s.Ticket.TicketId); q.Complete(s.SlotIndex); now += 1; }
        return order;
    }

    private static IEnumerable<uint[]> Permutations(uint[] items)
    {
        if (items.Length <= 1) { yield return items; yield break; }
        for (int i = 0; i < items.Length; i++)
        {
            uint head = items[i];
            var rest = items.Where((_, j) => j != i).ToArray();
            foreach (var p in Permutations(rest)) yield return [head, .. p];
        }
    }
}

/// <summary>VS1.5: <see cref="OrderStation"/> -- FIFO + server, Combined/Split semantics o cap Domain.</summary>
public class OrderStationTests
{
    [Fact]
    public void Fifo_AndServers_AssignLowestFreeIndex()
    {
        var os = new OrderStation(agentCapacity: 8, maxServers: 3, activeServers: 2);
        os.Enqueue(5); os.Enqueue(2); os.Enqueue(7); os.Enqueue(1);
        Assert.True(os.TryBeginService(out int a, out int k0)); Assert.Equal((5, 0), (a, k0));
        Assert.True(os.TryBeginService(out int b, out int k1)); Assert.Equal((2, 1), (b, k1));
        Assert.False(os.TryBeginService(out _, out _));            // 2 server dang ban (ActiveServers = 2)
        Assert.Equal(2, os.QueueCount); Assert.Equal(7, os.QueueHead); Assert.Equal(2, os.BusyServers);
        Assert.True(os.Release(5));
        Assert.False(os.Release(5));
        Assert.True(os.TryBeginService(out int c, out int k2)); Assert.Equal((7, 0), (c, k2));
    }

    [Fact]
    public void ActiveServers_Increase_AdmitsWaiting_Decrease_LetsBusyServerFinish()
    {
        var os = new OrderStation(8, 3, 1);
        os.Enqueue(1); os.Enqueue(2);
        Assert.True(os.TryBeginService(out _, out _));
        Assert.False(os.TryBeginService(out _, out _));
        os.ActiveServers = 2;
        Assert.True(os.TryBeginService(out int who, out int k)); Assert.Equal((2, 1), (who, k));
        os.ActiveServers = 1;                                      // server 1 dang giu khach 2: khong bi cat, nhung khong nhan khach moi
        os.Enqueue(3);
        Assert.True(os.Holds(2));
        Assert.True(os.Release(1));
        Assert.True(os.TryBeginService(out int w, out int k3)); Assert.Equal((3, 0), (w, k3));
    }

    [Fact]
    public void RemoveFromQueue_KeepsOrder_ClonedIndependent_HashCoversState()
    {
        var os = new OrderStation(8, 2, 1);
        os.Enqueue(4); os.Enqueue(6); os.Enqueue(1);
        Assert.True(os.RemoveFromQueue(6));
        Assert.False(os.RemoveFromQueue(6));
        Assert.Equal(4, os.QueueAt(0)); Assert.Equal(1, os.QueueAt(1));
        var c = os.Clone();
        ulong H(OrderStation s) { var h = Fnv1a64.Create(); s.HashInto(ref h); return h.Value; }
        Assert.Equal(H(os), H(c));
        c.Enqueue(2);
        Assert.NotEqual(H(os), H(c));
        Assert.Equal(2, os.QueueCount);
        Assert.Throws<ArgumentOutOfRangeException>(() => new OrderStation(8, 2, 3));
    }
}
