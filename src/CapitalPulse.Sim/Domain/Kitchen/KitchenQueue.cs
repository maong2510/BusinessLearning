using CapitalPulse.Sim.Domain.Ordering;
using CapitalPulse.Sim.Domain.Primitives;

namespace CapitalPulse.Sim.Domain.Kitchen;

/// <summary>
/// <b>KitchenQueue</b> THAT (04_technical_architecture_spec.md Sec 20.5, VS1.5) -- thay "bep gia do tre co dinh" cua VS1.3. 1 instance / quan (= 1 <c>CapacityUnit</c>).
/// Thoi gian theo GIAY game; <c>c_kitchen</c> = so slot dong thoi (<see cref="ActiveSlots"/>, doi duoc: "goi them nhan vien" co hieu luc tu lan <see cref="TryStartNext"/> ke tiep).
/// <list type="bullet">
/// <item><b>Tat dinh, khong LINQ/List.Remove tren duong nong:</b> hang cho = mang phang; <see cref="TryStartNext"/> chon phieu co <b>khoa uu tien nho nhat</b> (quet tuyen tinh,
/// N nho) theo <see cref="KitchenPriorityPolicy"/> voi tie-break cuoi la <c>TicketId</c> (Sec 3.4.4) => ket qua <b>khong phu thuoc thu tu chen</b> (test).
/// Khoa: <c>Fifo (EnqueuedSec, TicketId)</c>; <c>DineInPriority (kenh==DineIn ? 0 : 1, EnqueuedSec, TicketId)</c>; <c>EarliestDeadlineFirst (SlaDeadlineSec ?? Max, EnqueuedSec, TicketId)</c>.</item>
/// <item><b><c>TryStartNext</c> = <c>DequeueNext</c> = <c>PrepStarted</c></b> (Eco 18.9.1): phieu roi hang cho vao 1 slot trong; <b>chi luc do</b> moi ton nguyen lieu (17.6.4: phieu chua DequeueNext thi chua ton <c>c_ing</c>).</item>
/// <item><see cref="TryCancelPending"/>: chi khi CHUA bat dau (Sec 20.2 ghi chu MVP); <see cref="ExpireOverdueDelivery"/>: <c>T_cancel</c> (Eco 17.6.4 diem 1) huy phieu Delivery chua kip bat dau, KHONG ton <c>c_ing/c_pack</c>.</item>
/// </list>
/// Khong float. Co <see cref="Clone"/> + <see cref="HashInto"/> (thu tu chuan tac theo <c>(EnqueuedSec, TicketId)</c>, KHONG theo vi tri mang) de vao <c>StateHash</c>.
/// </summary>
public sealed class KitchenQueue
{
    public const int MaxSlotsLimit = 64;

    private PrepTicket[] _pend = new PrepTicket[16];
    private int _pendCount;
    private readonly uint[] _slotTicket;   // 0 = trong
    private readonly int[] _slotStart;
    private readonly int[] _slotEnd;
    private readonly int[] _slotThetaBps;
    private readonly long[] _thetaByCh = new long[3];
    private readonly long[] _startedByCh = new long[3];
    private int _active;
    private long _busySlotSeconds;
    private long _cancelled, _expired;
    private int _maxQueueLen;

    public int CapacityUnitId { get; }
    public int MaxSlots { get; }
    public KitchenPriorityPolicy Policy { get; }
    public int TCancelSec { get; }

    /// <param name="capacityUnitId">Id don vi cong suat (bep rieng giao hang: Sec 18.3).</param>
    /// <param name="slots">So slot hieu luc ban dau (c_kitchen).</param>
    /// <param name="policy">Mac dinh DineInPriority (khuyen nghi Eco 17.6.4).</param>
    /// <param name="tCancelSec">T_cancel (Eco 1.4: 25 phut = 1.500 s) -- chi ap cho kenh Delivery.</param>
    /// <param name="maxSlots">Tran slot (mang co dinh); slot co chi so &gt;= <see cref="ActiveSlots"/> khong nhan phieu moi.</param>
    public KitchenQueue(int capacityUnitId, int slots, KitchenPriorityPolicy policy = KitchenPriorityPolicy.DineInPriority, int tCancelSec = 1_500, int maxSlots = 8)
    {
        if (maxSlots < 1 || maxSlots > MaxSlotsLimit) throw new ArgumentOutOfRangeException(nameof(maxSlots));
        if (slots < 0 || slots > maxSlots) throw new ArgumentOutOfRangeException(nameof(slots), slots, "slots phai trong [0, maxSlots].");
        if (tCancelSec < 0) throw new ArgumentOutOfRangeException(nameof(tCancelSec));
        CapacityUnitId = capacityUnitId; MaxSlots = maxSlots; Policy = policy; TCancelSec = tCancelSec; _active = slots;
        _slotTicket = new uint[maxSlots]; _slotStart = new int[maxSlots]; _slotEnd = new int[maxSlots]; _slotThetaBps = new int[maxSlots];
    }

    /// <summary>c_kitchen hien hanh. Giam xuong: slot dang ban chay het phieu roi khong nhan phieu moi (khong cat ngang).</summary>
    public int ActiveSlots
    {
        get => _active;
        set
        {
            if (value < 0 || value > MaxSlots) throw new ArgumentOutOfRangeException(nameof(value), value, "ActiveSlots phai trong [0, MaxSlots].");
            _active = value;
        }
    }

    public int PendingCount => _pendCount;
    public int BusyCount { get { int n = 0; for (int i = 0; i < MaxSlots; i++) if (_slotTicket[i] != 0) n++; return n; } }

    public KitchenMetrics Metrics => new(_busySlotSeconds, (long[])_thetaByCh.Clone(), (long[])_startedByCh.Clone(), _cancelled, _expired, _maxQueueLen);

    /// <summary>Phieu dang o slot <paramref name="slot"/> (0 = trong).</summary>
    public uint SlotTicket(int slot) => _slotTicket[slot];

    public void Enqueue(in PrepTicket t)
    {
        if (t.TicketId == 0) throw new ArgumentException("TicketId 0 = 'khong co'.", nameof(t));
        if (t.PrepSec < 1) throw new ArgumentOutOfRangeException(nameof(t), "PrepSec phai >= 1.");
        if (t.ThetaBps < 0) throw new ArgumentOutOfRangeException(nameof(t), "ThetaBps khong duoc am.");
        if (_pendCount == _pend.Length) Array.Resize(ref _pend, _pend.Length * 2);
        _pend[_pendCount++] = t;
        if (_pendCount > _maxQueueLen) _maxQueueLen = _pendCount;
    }

    /// <summary><c>DequeueNext</c> (= <c>PrepStarted</c>): neu co slot trong (&lt; <see cref="ActiveSlots"/>) va co phieu cho, lay phieu theo khoa uu tien, gan vao slot trong co chi so nho nhat.</summary>
    public bool TryStartNext(int nowSec, out PrepStart started)
    {
        started = default;
        if (_pendCount == 0) return false;
        int slot = -1;
        for (int i = 0; i < _active; i++) if (_slotTicket[i] == 0) { slot = i; break; }
        if (slot < 0) return false;

        int best = 0;
        for (int i = 1; i < _pendCount; i++) if (Before(in _pend[i], in _pend[best])) best = i;
        PrepTicket t = _pend[best];
        _pend[best] = _pend[--_pendCount];
        _pend[_pendCount] = default;

        int end = checked(nowSec + t.PrepSec);
        _slotTicket[slot] = t.TicketId; _slotStart[slot] = nowSec; _slotEnd[slot] = end; _slotThetaBps[slot] = t.ThetaBps;
        int ch = (int)t.Channel;
        _thetaByCh[ch] += t.ThetaBps; _startedByCh[ch]++;
        started = new PrepStart(t, slot, nowSec, end);
        return true;
    }

    /// <summary>Giai phong slot khi che bien xong (pha Release 0 cua scheduler). Tra ve ticketId da xong (0 neu slot da trong).</summary>
    public uint Complete(int slot)
    {
        uint id = _slotTicket[slot];
        if (id == 0) return 0;
        _busySlotSeconds += _slotEnd[slot] - _slotStart[slot];
        _slotTicket[slot] = 0; _slotStart[slot] = 0; _slotEnd[slot] = 0; _slotThetaBps[slot] = 0;
        return id;
    }

    /// <summary>Giai phong moi slot co <c>EndSec &lt;= nowSec</c> theo thu tu (EndSec, slot); ghi ticketId vao <paramref name="completed"/>; tra ve so phieu xong.</summary>
    public int CompleteDue(int nowSec, Span<uint> completed)
    {
        int n = 0;
        while (true)
        {
            int pick = -1;
            for (int i = 0; i < MaxSlots; i++)
                if (_slotTicket[i] != 0 && _slotEnd[i] <= nowSec && (pick < 0 || _slotEnd[i] < _slotEnd[pick])) pick = i;
            if (pick < 0) return n;
            uint id = Complete(pick);
            if (n < completed.Length) completed[n] = id;
            n++;
        }
    }

    /// <summary>Slot dang che bien phieu <paramref name="ticketId"/>, hoac -1.</summary>
    public int SlotOf(uint ticketId)
    {
        for (int i = 0; i < MaxSlots; i++) if (_slotTicket[i] == ticketId && ticketId != 0) return i;
        return -1;
    }

    /// <summary>Huy phieu CHUA bat dau (khong tra nguyen lieu vi chua ton). false neu khong con trong hang cho (da bat dau hoac khong ton tai).</summary>
    public bool TryCancelPending(uint ticketId)
    {
        for (int i = 0; i < _pendCount; i++)
        {
            if (_pend[i].TicketId != ticketId) continue;
            _pend[i] = _pend[--_pendCount];
            _pend[_pendCount] = default;
            _cancelled++;
            return true;
        }
        return false;
    }

    /// <summary>
    /// <c>T_cancel</c> (Eco 17.6.4 diem 1): huy phieu <b>Delivery</b> chua <c>DequeueNext</c> sau <c>TCancelSec</c> (<c>EnqueuedSec + TCancelSec &lt;= nowSec</c>, hoac qua <c>SlaDeadlineSec</c>
    /// neu co). Khong ton <c>c_ing/c_pack</c>. Tra ve so phieu huy; ticketId ghi vao <paramref name="expired"/> (tang dan) neu du cho.
    /// </summary>
    public int ExpireOverdueDelivery(int nowSec, Span<uint> expired = default)
    {
        int n = 0;
        for (int i = 0; i < _pendCount;)
        {
            ref readonly PrepTicket t = ref _pend[i];
            bool overdue = t.Channel == OrderChannel.Delivery
                && (t.SlaDeadlineSec is { } d ? nowSec >= d : nowSec - t.EnqueuedSec >= TCancelSec);
            if (!overdue) { i++; continue; }
            if (n < expired.Length) expired[n] = t.TicketId;
            n++;
            _pend[i] = _pend[--_pendCount];
            _pend[_pendCount] = default;
            _expired++;
        }
        if (n > 1 && expired.Length > 0) expired[..Math.Min(n, expired.Length)].Sort();
        return n;
    }

    /// <summary>Cac ticketId dang cho, tang dan (de test/hien thi; khong doi state).</summary>
    public uint[] PendingTicketIds()
    {
        var ids = new uint[_pendCount];
        for (int i = 0; i < _pendCount; i++) ids[i] = _pend[i].TicketId;
        Array.Sort(ids);
        return ids;
    }

    private bool Before(in PrepTicket a, in PrepTicket b)
    {
        switch (Policy)
        {
            case KitchenPriorityPolicy.DineInPriority:
            {
                int ca = a.Channel == OrderChannel.DineIn ? 0 : 1, cb = b.Channel == OrderChannel.DineIn ? 0 : 1;
                if (ca != cb) return ca < cb;
                break;
            }
            case KitchenPriorityPolicy.EarliestDeadlineFirst:
            {
                int da = a.SlaDeadlineSec ?? int.MaxValue, db = b.SlaDeadlineSec ?? int.MaxValue;
                if (da != db) return da < db;
                break;
            }
        }
        if (a.EnqueuedSec != b.EnqueuedSec) return a.EnqueuedSec < b.EnqueuedSec;
        return a.TicketId < b.TicketId;
    }

    public KitchenQueue Clone()
    {
        var c = new KitchenQueue(CapacityUnitId, _active, Policy, TCancelSec, MaxSlots)
        {
            _pend = (PrepTicket[])_pend.Clone(), _pendCount = _pendCount, _busySlotSeconds = _busySlotSeconds, _cancelled = _cancelled, _expired = _expired, _maxQueueLen = _maxQueueLen,
        };
        _slotTicket.CopyTo(c._slotTicket, 0); _slotStart.CopyTo(c._slotStart, 0); _slotEnd.CopyTo(c._slotEnd, 0); _slotThetaBps.CopyTo(c._slotThetaBps, 0);
        _thetaByCh.CopyTo(c._thetaByCh, 0); _startedByCh.CopyTo(c._startedByCh, 0);
        return c;
    }

    /// <summary>Bam noi dung theo THU TU CHUAN TAC (hang cho theo <c>(EnqueuedSec, TicketId)</c>, khong phu thuoc vi tri mang/ thu tu chen).</summary>
    public void HashInto(ref Fnv1a64 h)
    {
        h.AddI32(CapacityUnitId); h.AddI32(_active); h.AddI32(MaxSlots); h.AddByte((byte)Policy); h.AddI32(TCancelSec);
        for (int i = 0; i < MaxSlots; i++) { h.AddU32(_slotTicket[i]); h.AddI32(_slotStart[i]); h.AddI32(_slotEnd[i]); h.AddI32(_slotThetaBps[i]); }
        h.AddI32(_pendCount);
        var tmp = new PrepTicket[_pendCount];
        Array.Copy(_pend, tmp, _pendCount);
        Array.Sort(tmp, static (x, y) => x.EnqueuedSec != y.EnqueuedSec ? x.EnqueuedSec.CompareTo(y.EnqueuedSec) : x.TicketId.CompareTo(y.TicketId));
        foreach (var t in tmp)
        {
            h.AddU32(t.TicketId); h.AddU32(t.CustomerSeq); h.AddI32(t.StorefrontId); h.AddByte((byte)t.Channel);
            h.AddI32(t.EnqueuedSec); h.AddI32(t.PrepSec); h.AddI32(t.ThetaBps); h.AddI32(t.SlaDeadlineSec ?? -1);
        }
        h.AddI64(_busySlotSeconds); h.AddI64(_cancelled); h.AddI64(_expired); h.AddI32(_maxQueueLen);
        for (int c = 0; c < 3; c++) { h.AddI64(_thetaByCh[c]); h.AddI64(_startedByCh[c]); }
    }
}
