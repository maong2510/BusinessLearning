using CapitalPulse.Sim.Domain.Primitives;

namespace CapitalPulse.Sim.Domain.Street;

/// <summary>Nut dieu huong (toa do cm, so nguyen). <c>Tag</c> bat dau bang "Spawn" = diem sinh/thoat khach (Sec 20.11).</summary>
public readonly record struct NavNode(ushort Id, int XCm, int YCm, string Tag)
{
    public bool IsSpawn => Tag.StartsWith("Spawn", StringComparison.Ordinal);
}

/// <summary>Canh VO HUONG (do dai cm so nguyen, &gt; 0). Luu voi <c>A &lt; B</c>.</summary>
public readonly record struct NavEdge(ushort A, ushort B, int LenCm, string Kind);

/// <summary>Tuyen di ngan nhat: day nodeId tu <c>From</c> den <c>To</c> (gom ca hai dau) + tong do dai cm.</summary>
public sealed record NavRoute(ushort[] Nodes, int LengthCm)
{
    public bool Equals(NavRoute? other)
        => other is not null && LengthCm == other.LengthCm && Nodes.AsSpan().SequenceEqual(other.Nodes);
    public override int GetHashCode() => LengthCm;
}

/// <summary>
/// Do thi dieu huong bat bien cua 1 pho (04_technical_architecture_spec.md Sec 20.2/20.11, VS1.2). <b>Duong ngan nhat TAT DINH:</b> Dijkstra so nguyen
/// (khong float) + <b>tie-break theo node id</b>: giua cac duong co CUNG tong do dai, chon duong co <i>day nodeId nho nhat theo thu tu tu dien</i>
/// (so sanh tung buoc tu nut dau; nut ke co id nho hon duoc uu tien). Thuc hien bang 2 buoc: (1) Dijkstra tu <c>to</c> tinh <c>dist[v]</c> den dich;
/// (2) di tu <c>from</c>, o moi nut chon lang gieng <c>v</c> co id NHO NHAT thoa <c>w(u,v) + dist[v] == dist[u]</c>. Ket qua khong phu thuoc thu tu
/// khai bao nut/canh va khong dung Dictionary/HashSet de duyet. Do phuc tap O(V^2 + E) moi lan goi (V ~ vai chuc, Sec 20.3 N&lt;=~1k su kien);
/// VS1.3 co the cache neu do thay ton (khong tu toi uu som).
/// </summary>
public sealed class NavGraph
{
    private readonly ushort[] _ids;                    // tang dan
    private readonly NavNode[] _nodes;                 // cung thu tu voi _ids
    private readonly (int Neighbor, int LenCm)[][] _adj; // theo chi so (index), moi danh sach sap tang theo id lang gieng

    public IReadOnlyList<NavNode> Nodes => _nodes;
    public int NodeCount => _nodes.Length;

    public NavGraph(IEnumerable<NavNode> nodes, IEnumerable<NavEdge> edges)
    {
        _nodes = nodes.OrderBy(n => n.Id).ToArray();
        _ids = _nodes.Select(n => n.Id).ToArray();
        var lists = new List<(int, int)>[_nodes.Length];
        for (int i = 0; i < lists.Length; i++) lists[i] = [];
        foreach (var e in edges)
        {
            int a = IndexOf(e.A), b = IndexOf(e.B);
            if (a < 0 || b < 0) throw new ArgumentException($"Canh {e.A}-{e.B} tham chieu nut khong ton tai.");
            lists[a].Add((b, e.LenCm));
            lists[b].Add((a, e.LenCm));
        }
        _adj = lists.Select(l => l.OrderBy(x => x.Item1).ThenBy(x => x.Item2).ToArray()).ToArray();
    }

    public bool Contains(ushort nodeId) => IndexOf(nodeId) >= 0;

    private int IndexOf(ushort id)
    {
        int i = Array.BinarySearch(_ids, id);
        return i >= 0 ? i : -1;
    }

    /// <summary>Tap nut co the toi tu <paramref name="fromId"/> (theo id tang dan) -- dung cho kiem tra lien thong.</summary>
    public IReadOnlyList<ushort> ReachableFrom(ushort fromId)
    {
        int s = IndexOf(fromId);
        if (s < 0) return [];
        var seen = new bool[_nodes.Length];
        var stack = new Stack<int>();
        seen[s] = true; stack.Push(s);
        while (stack.Count > 0)
        {
            int u = stack.Pop();
            foreach (var (v, _) in _adj[u])
                if (!seen[v]) { seen[v] = true; stack.Push(v); }
        }
        var result = new List<ushort>();
        for (int i = 0; i < seen.Length; i++) if (seen[i]) result.Add(_ids[i]);
        return result;
    }

    /// <summary>Khoang cach ngan nhat (cm) tu <paramref name="from"/> den <paramref name="to"/>, hoac -1 neu khong toi duoc.</summary>
    public int Distance(ushort from, ushort to)
    {
        int s = IndexOf(from), t = IndexOf(to);
        if (s < 0 || t < 0) return -1;
        long d = DistancesTo(t)[s];
        return d == long.MaxValue ? -1 : (int)d;
    }

    /// <summary>Duong ngan nhat tat dinh tu <paramref name="from"/> den <paramref name="to"/>; <c>null</c> neu khong toi duoc / nut khong ton tai.</summary>
    public NavRoute? Route(ushort from, ushort to)
    {
        int s = IndexOf(from), t = IndexOf(to);
        if (s < 0 || t < 0) return null;
        long[] dist = DistancesTo(t);
        if (dist[s] == long.MaxValue) return null;

        var path = new List<ushort> { from };
        int u = s;
        while (u != t)
        {
            int next = -1;
            foreach (var (v, len) in _adj[u]) // da sap tang theo id => lang gieng nho nhat dau tien thoa dieu kien
            {
                if (dist[v] != long.MaxValue && len + dist[v] == dist[u]) { next = v; break; }
            }
            if (next < 0) throw new InvalidOperationException("NavGraph: khong tim duoc buoc ke tiep (loi bat bien)."); // khong the xay ra neu dist dung
            path.Add(_ids[next]);
            u = next;
        }
        return new NavRoute([.. path], checked((int)dist[s]));
    }

    /// <summary>Thoi gian di (giay game) = ceil(lenCm / speedCmPerSec) (Sec 20.2, so nguyen).</summary>
    public static int TravelSeconds(int lengthCm, int speedCmPerSec)
    {
        if (lengthCm < 0) throw new ArgumentOutOfRangeException(nameof(lengthCm));
        if (speedCmPerSec <= 0) throw new ArgumentOutOfRangeException(nameof(speedCmPerSec));
        return checked((int)IntMath.MulDiv(lengthCm, 1, speedCmPerSec, Rounding.Ceil));
    }

    // Dijkstra O(V^2) tu dich t; dist[v] = do dai ngan nhat v -> t (long.MaxValue = khong toi duoc).
    private long[] DistancesTo(int t)
    {
        int n = _nodes.Length;
        var dist = new long[n];
        Array.Fill(dist, long.MaxValue);
        var done = new bool[n];
        dist[t] = 0;
        for (int iter = 0; iter < n; iter++)
        {
            int u = -1;
            for (int i = 0; i < n; i++)
                if (!done[i] && dist[i] != long.MaxValue && (u < 0 || dist[i] < dist[u])) u = i; // hoa: chi so nho truoc (tat dinh, khong anh huong dist)
            if (u < 0) break;
            done[u] = true;
            foreach (var (v, len) in _adj[u])
            {
                long nd = dist[u] + len;
                if (nd < dist[v]) dist[v] = nd;
            }
        }
        return dist;
    }
}
