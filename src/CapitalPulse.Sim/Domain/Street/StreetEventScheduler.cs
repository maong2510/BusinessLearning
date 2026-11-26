using CapitalPulse.Sim.Domain.Time;

namespace CapitalPulse.Sim.Domain.Street;

/// <summary>Pha trong cung 1 giay (04_technical_architecture_spec.md Sec 20.3): giai phong tai nguyen chay TRUOC khi
/// nhan => khong co race tu nhien (bep xong/quay ranh/ban trong truoc, roi moi co khach toi/quyet dinh).</summary>
public enum SchedulePhase : byte
{
    Release = 0,
    Arrive = 1,
    Decide = 2,
}

/// <summary>1 su kien da len lich. <c>Kind</c> la ma noi bo cua Street (khong phai ma wire). <c>Seq</c> do scheduler cap luc dat lich.</summary>
public readonly record struct ScheduledEvent(SimSecond Sec, SchedulePhase Phase, ulong Seq, ushort Kind, uint EntityId, long Arg);

/// <summary>
/// Bo lap lich su kien roi rac, do phan giai GIAY game (04_technical_architecture_spec.md Sec 20.3, DEC-131), Bounded
/// Context "Street &amp; Pedestrians" (DEC-130). Min-heap tren MANG; khoa sap xep TOAN PHAN
/// <c>(SimSecond, Phase, Seq)</c> -- <c>Seq</c> la bo dem tang luc dat lich nen khong co 2 su kien cung khoa =&gt; thu tu pop
/// la TAT DINH va doc lap voi bo cuc noi bo cua heap. KHONG dung <c>Dictionary</c>. <c>O(log N)</c>/su kien.
/// <see cref="SnapshotSorted"/> + <see cref="Restore"/> cho snapshot/replay (ghi heap theo thu tu khoa).
/// Khong thread-safe (Sim don luong).
/// </summary>
public sealed class StreetEventScheduler
{
    private ScheduledEvent[] _heap = new ScheduledEvent[64];
    private int _count;
    private ulong _nextSeq;

    public int Count => _count;

    /// <summary>Seq se cap cho su kien ke tiep (dua vao snapshot de replay tiep tuc dung).</summary>
    public ulong NextSeq => _nextSeq;

    /// <summary>Dat lich 1 su kien; tra ve Seq da cap.</summary>
    public ulong Schedule(SimSecond sec, SchedulePhase phase, ushort kind, uint entityId, long arg = 0)
    {
        if ((byte)phase > (byte)SchedulePhase.Decide) throw new ArgumentOutOfRangeException(nameof(phase));
        ulong seq = _nextSeq++;
        Push(new ScheduledEvent(sec, phase, seq, kind, entityId, arg));
        return seq;
    }

    public bool TryPeek(out ScheduledEvent next)
    {
        if (_count == 0) { next = default; return false; }
        next = _heap[0];
        return true;
    }

    /// <summary>Lay su kien som nhat NEU giay cua no &lt; <paramref name="beforeExclusive"/> (vong lap cua 1 tick:
    /// <c>while (TryPopDue(StartOfTick(T+1), out e))</c>).</summary>
    public bool TryPopDue(SimSecond beforeExclusive, out ScheduledEvent due)
    {
        if (_count == 0 || _heap[0].Sec >= beforeExclusive) { due = default; return false; }
        due = Pop();
        return true;
    }

    /// <summary>Toan bo su kien theo thu tu khoa tang dan (ban sao; khong doi scheduler).</summary>
    public ScheduledEvent[] SnapshotSorted()
    {
        var copy = new ScheduledEvent[_count];
        Array.Copy(_heap, copy, _count);
        Array.Sort(copy, Compare); // khoa toan phan (Seq duy nhat) => sort khong can on dinh van tat dinh
        return copy;
    }

    /// <summary>Dung lai scheduler tu snapshot (moi phan tu giu nguyen Seq) + <paramref name="nextSeq"/>.</summary>
    public static StreetEventScheduler Restore(IEnumerable<ScheduledEvent> events, ulong nextSeq)
    {
        ArgumentNullException.ThrowIfNull(events);
        var s = new StreetEventScheduler { _nextSeq = nextSeq };
        foreach (var e in events)
        {
            if (e.Seq >= nextSeq) throw new ArgumentException("Seq cua su kien >= nextSeq: snapshot khong nhat quan.", nameof(nextSeq));
            s.Push(e);
        }
        return s;
    }


    /// <summary>Ban sao sau (heap + <see cref="NextSeq"/>) -- fork/snapshot khong chia se trang thai.</summary>
    public StreetEventScheduler Clone()
    {
        var c = new StreetEventScheduler { _heap = (ScheduledEvent[])_heap.Clone(), _count = _count, _nextSeq = _nextSeq };
        return c;
    }

    private ScheduledEvent[] _scratch = new ScheduledEvent[64];
    private static readonly Comparer<ScheduledEvent> KeyComparer = Comparer<ScheduledEvent>.Create(Compare);

    /// <summary>
    /// Bam NOI DUNG heap theo THU TU KHOA (khong phu thuoc bo cuc noi bo cua heap) vao <paramref name="h"/>: <c>NextSeq</c>, so phan tu, roi tung su kien
    /// (<c>sec, phase, seq, kind, entityId, arg</c>). Dung cho <c>StateHash</c> (quy tac Sec 20.3 v0.11.2: heap scheduler la "su that Sim"). Khong cap phat o trang thai on dinh.
    /// </summary>
    public void HashInto(ref Primitives.Fnv1a64 h)
    {
        h.AddU64(_nextSeq);
        h.AddU32((uint)_count);
        if (_scratch.Length < _count) _scratch = new ScheduledEvent[Math.Max(_count, _scratch.Length * 2)];
        Array.Copy(_heap, _scratch, _count);
        Array.Sort(_scratch, 0, _count, KeyComparer);
        for (int i = 0; i < _count; i++)
        {
            ref readonly var e = ref _scratch[i];
            h.AddI32(e.Sec.Value);
            h.AddByte((byte)e.Phase);
            h.AddU64(e.Seq);
            h.AddU16(e.Kind);
            h.AddU32(e.EntityId);
            h.AddI64(e.Arg);
        }
    }
    public static int Compare(ScheduledEvent a, ScheduledEvent b)
    {
        int c = a.Sec.Value.CompareTo(b.Sec.Value);
        if (c != 0) return c;
        c = ((byte)a.Phase).CompareTo((byte)b.Phase);
        if (c != 0) return c;
        return a.Seq.CompareTo(b.Seq);
    }

    private void Push(in ScheduledEvent e)
    {
        if (_count == _heap.Length) Array.Resize(ref _heap, _heap.Length * 2);
        int i = _count++;
        while (i > 0)
        {
            int parent = (i - 1) >> 1;
            if (Compare(e, _heap[parent]) >= 0) break;
            _heap[i] = _heap[parent];
            i = parent;
        }
        _heap[i] = e;
    }

    private ScheduledEvent Pop()
    {
        var top = _heap[0];
        var last = _heap[--_count];
        _heap[_count] = default;
        if (_count > 0)
        {
            int i = 0;
            while (true)
            {
                int l = 2 * i + 1;
                if (l >= _count) break;
                int r = l + 1;
                int smallest = (r < _count && Compare(_heap[r], _heap[l]) < 0) ? r : l;
                if (Compare(_heap[smallest], last) >= 0) break;
                _heap[i] = _heap[smallest];
                i = smallest;
            }
            _heap[i] = last;
        }
        return top;
    }
}
