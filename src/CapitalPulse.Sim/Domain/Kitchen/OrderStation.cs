using CapitalPulse.Sim.Domain.Primitives;

namespace CapitalPulse.Sim.Domain.Kitchen;

/// <summary>
/// <b>OrderStation</b> (04_technical_architecture_spec.md Sec 20.5; Eco 18.9.3) -- quay goi mon/thu ngan cua 1 quan: hang cho FIFO + <c>c_order</c> server.
/// Chua <b>chi so slot agent</b> (khong phai object agent: "Sim khong luu hai ban agent + queue lech nhau", Sec 20.5). Tat dinh: FIFO thuan, server trong co chi so nho nhat.
/// <list type="bullet">
/// <item><b>Combined</b> (VS1): 1 server giu khach tu luc goi mon toi luc thu tien xong (engine goi <see cref="Release"/> o cuoi) -- bep nam trong server do.</item>
/// <item><b>Split</b>: server chi giu <c>t_ord</c> roi <see cref="Release"/>; che bien do <see cref="KitchenQueue"/> rieng (tai nguyen noi tiep).</item>
/// </list>
/// <see cref="ActiveServers"/> doi duoc (nhan vien vao/ra ca): server co chi so &gt;= <see cref="ActiveServers"/> dang giu khach thi chay het khach do roi khong nhan khach moi.
/// Co <see cref="Clone"/>/<see cref="HashInto"/> (state cua StreetState).
/// </summary>
public sealed class OrderStation
{
    private readonly int[] _queue;     // chi so slot agent, FIFO; dau = [0]
    private int _count;
    private readonly int[] _server;    // [k] = slot agent dang duoc phuc vu, -1 = ranh
    private int _active;

    public int Capacity { get; }
    public int MaxServers { get; }

    public OrderStation(int agentCapacity, int maxServers, int activeServers)
    {
        if (agentCapacity < 1) throw new ArgumentOutOfRangeException(nameof(agentCapacity));
        if (maxServers < 1 || maxServers > 16) throw new ArgumentOutOfRangeException(nameof(maxServers));
        if (activeServers < 0 || activeServers > maxServers) throw new ArgumentOutOfRangeException(nameof(activeServers));
        Capacity = agentCapacity; MaxServers = maxServers; _active = activeServers;
        _queue = new int[agentCapacity];
        _server = new int[maxServers];
        Array.Fill(_server, -1);
    }

    /// <summary>c_order hien hanh (so server dang nhan khach moi).</summary>
    public int ActiveServers
    {
        get => _active;
        set
        {
            if (value < 0 || value > MaxServers) throw new ArgumentOutOfRangeException(nameof(value), value, "ActiveServers phai trong [0, MaxServers].");
            _active = value;
        }
    }

    /// <summary>So nguoi dang cho trong hang (KHONG gom nguoi dang o quay).</summary>
    public int QueueCount => _count;

    /// <summary>So server dang giu khach (ke ca server &gt;= ActiveServers dang chay not khach cuoi).</summary>
    public int BusyServers { get { int n = 0; for (int k = 0; k < MaxServers; k++) if (_server[k] >= 0) n++; return n; } }

    public int QueueAt(int i) => _queue[i];
    public int QueueHead => _count > 0 ? _queue[0] : -1;
    public int ServerAgent(int k) => _server[k];

    public void Enqueue(int agentSlot) => _queue[_count++] = agentSlot;

    public bool RemoveFromQueue(int agentSlot)
    {
        for (int i = 0; i < _count; i++)
        {
            if (_queue[i] != agentSlot) continue;
            for (int j = i; j + 1 < _count; j++) _queue[j] = _queue[j + 1];
            _count--;
            return true;
        }
        return false;
    }

    /// <summary>Neu co server ranh (chi so &lt; ActiveServers) va hang khong rong: lay nguoi dau hang, gan server, tra ve (agentSlot, serverIdx).</summary>
    public bool TryBeginService(out int agentSlot, out int serverIdx)
    {
        agentSlot = -1; serverIdx = -1;
        if (_count == 0) return false;
        int k = -1;
        for (int i = 0; i < _active; i++) if (_server[i] < 0) { k = i; break; }
        if (k < 0) return false;
        agentSlot = _queue[0];
        for (int j = 0; j + 1 < _count; j++) _queue[j] = _queue[j + 1];
        _count--;
        _server[k] = agentSlot; serverIdx = k;
        return true;
    }

    /// <summary>Nha server ma <paramref name="agentSlot"/> dang giu (neu co). true neu thuc su nha.</summary>
    public bool Release(int agentSlot)
    {
        bool released = false;
        for (int k = 0; k < MaxServers; k++) if (_server[k] == agentSlot) { _server[k] = -1; released = true; }
        return released;
    }

    public bool Holds(int agentSlot) { for (int k = 0; k < MaxServers; k++) if (_server[k] == agentSlot) return true; return false; }

    public OrderStation Clone()
    {
        var c = new OrderStation(Capacity, MaxServers, _active) { _count = _count };
        _queue.CopyTo(c._queue, 0); _server.CopyTo(c._server, 0);
        return c;
    }

    public void HashInto(ref Fnv1a64 h)
    {
        h.AddI32(Capacity); h.AddI32(MaxServers); h.AddI32(_active); h.AddI32(_count);
        for (int i = 0; i < _count; i++) h.AddI32(_queue[i]);
        for (int k = 0; k < MaxServers; k++) h.AddI32(_server[k]);
    }
}
