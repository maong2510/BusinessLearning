using CapitalPulse.Sim.Domain.Primitives;
using CapitalPulse.Sim.Domain.Street;
using CapitalPulse.Sim.Tests.Support;

namespace CapitalPulse.Sim.Tests.Domain.Street;

/// <summary>VS1.2 tieu chi (3): duong ngan nhat TAT DINH (lap lai 100%), tie-break theo node id (04 Sec 20.13).</summary>
public class NavGraphTests
{
    private static NavNode N(int id, int x = 0) => new((ushort)id, x, 0, "Walk");
    private static NavEdge E(int a, int b, int len) => new((ushort)Math.Min(a, b), (ushort)Math.Max(a, b), len, "Sidewalk");

    [Fact]
    public void SampleStreet_RouteFromSpawnToDoor_IsTheStraightSidewalkPath()
    {
        var g = StreetLayout.Create(TestLayouts.Valid(), TestLayouts.Rules).Navigation;
        var west = g.Route(0, 3)!;
        Assert.Equal(new ushort[] { 0, 1, 2, 3 }, west.Nodes);
        Assert.Equal(7000 + 2750 + 150, west.LengthCm);
        var east = g.Route(5, 3)!;
        Assert.Equal(new ushort[] { 5, 4, 2, 3 }, east.Nodes);
        Assert.Equal(7000 + 3250 + 150, east.LengthCm);
        Assert.Equal(20000, g.Distance(0, 5));
        Assert.Equal(0, g.Distance(2, 2));
    }

    [Fact]
    public void RouteIsRepeatable_OneHundredTimes_IdenticalResult()
    {
        var g = StreetLayout.Create(TestLayouts.Valid(), TestLayouts.Rules).Navigation;
        var first = g.Route(0, 5)!;
        for (int i = 0; i < 100; i++)
        {
            var again = g.Route(0, 5)!;
            Assert.Equal(first.Nodes, again.Nodes);
            Assert.Equal(first.LengthCm, again.LengthCm);
        }
    }

    [Fact]
    public void TieBreak_EqualLengthPaths_PicksSmallestNodeIdsLexicographically()
    {
        // Kim cuong: 0-1-3 va 0-2-3 deu dai 20 => chon 0-1-3 (nut 1 < nut 2).
        var g = new NavGraph([N(0), N(1), N(2), N(3)], [E(0, 1, 10), E(0, 2, 10), E(1, 3, 10), E(2, 3, 10)]);
        Assert.Equal(new ushort[] { 0, 1, 3 }, g.Route(0, 3)!.Nodes);
        Assert.Equal(new ushort[] { 3, 1, 0 }, g.Route(3, 0)!.Nodes);   // chieu nguoc: 3->1->0 (1 < 2)
    }

    [Fact]
    public void TieBreak_UsesNodeIdNotDeclarationOrder_ShuffledInputGivesSameRoute()
    {
        NavNode[] nodes = [N(7), N(3), N(9), N(1), N(5)];
        NavEdge[] edges = [E(1, 3, 4), E(1, 7, 4), E(3, 9, 4), E(7, 9, 4), E(5, 9, 100), E(1, 5, 100)];
        var reference = new NavGraph(nodes, edges).Route(1, 9)!;
        Assert.Equal(new ushort[] { 1, 3, 9 }, reference.Nodes); // 1-3-9 va 1-7-9 cung 8 => 3 < 7

        var rng = 99UL;
        for (int trial = 0; trial < 50; trial++)
        {
            var n = Shuffle(nodes, ref rng);
            var e = Shuffle(edges, ref rng);
            var route = new NavGraph(n, e).Route(1, 9)!;
            Assert.Equal(reference.Nodes, route.Nodes);
            Assert.Equal(reference.LengthCm, route.LengthCm);
        }
    }

    [Fact]
    public void ShorterPathWinsOverSmallerIds()
    {
        // 0-1-3 dai 30; 0-2-3 dai 20 => chon 0-2-3 du id lon hon.
        var g = new NavGraph([N(0), N(1), N(2), N(3)], [E(0, 1, 15), E(1, 3, 15), E(0, 2, 10), E(2, 3, 10)]);
        Assert.Equal(new ushort[] { 0, 2, 3 }, g.Route(0, 3)!.Nodes);
        Assert.Equal(20, g.Distance(0, 3));
    }

    [Fact]
    public void Unreachable_OrUnknownNode_ReturnsNullAndMinusOne()
    {
        var g = new NavGraph([N(0), N(1), N(2)], [E(0, 1, 5)]);
        Assert.Null(g.Route(0, 2));
        Assert.Equal(-1, g.Distance(0, 2));
        Assert.Null(g.Route(0, 99));
        Assert.Equal(-1, g.Distance(99, 0));
        Assert.Equal(new ushort[] { 2 }, g.Route(2, 2)!.Nodes);
        Assert.Equal(new ushort[] { 0, 1 }, g.ReachableFrom(0).ToArray());
    }

    [Fact]
    public void RandomGraphs_MatchFloydWarshallDistance_AndRouteIsLexicographicallySmallestShortest()
    {
        ulong state = 12345;
        for (int trial = 0; trial < 150; trial++)
        {
            int n = 3 + (int)(Next(ref state) % 6);                 // 3..8 nut
            var nodes = Enumerable.Range(0, n).Select(i => N(i * 3 + 1)).ToArray(); // id khong lien tuc
            var edgeSet = new Dictionary<(int, int), int>();
            for (int i = 0; i < n; i++)
                for (int j = i + 1; j < n; j++)
                    if (Next(ref state) % 100 < 45) edgeSet[(i, j)] = 1 + (int)(Next(ref state) % 4); // do dai nho -> nhieu hoa
            var edges = edgeSet.Select(kv => E(nodes[kv.Key.Item1].Id, nodes[kv.Key.Item2].Id, kv.Value)).ToArray();
            var g = new NavGraph(nodes, edges);

            // Floyd-Warshall tham chieu
            const int Inf = int.MaxValue / 4;
            var d = new int[n, n];
            for (int i = 0; i < n; i++) for (int j = 0; j < n; j++) d[i, j] = i == j ? 0 : Inf;
            foreach (var kv in edgeSet) { d[kv.Key.Item1, kv.Key.Item2] = kv.Value; d[kv.Key.Item2, kv.Key.Item1] = kv.Value; }
            for (int k = 0; k < n; k++) for (int i = 0; i < n; i++) for (int j = 0; j < n; j++) d[i, j] = Math.Min(d[i, j], d[i, k] + d[k, j]);

            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                {
                    var route = g.Route(nodes[i].Id, nodes[j].Id);
                    if (d[i, j] >= Inf) { Assert.Null(route); continue; }
                    Assert.NotNull(route);
                    Assert.Equal(d[i, j], route!.LengthCm);
                    Assert.Equal(d[i, j], g.Distance(nodes[i].Id, nodes[j].Id));
                    // Duong hop le: moi buoc la canh that, tong = do dai
                    int total = 0;
                    for (int s = 0; s + 1 < route.Nodes.Length; s++)
                    {
                        int a = Array.FindIndex(nodes, x => x.Id == route.Nodes[s]), b = Array.FindIndex(nodes, x => x.Id == route.Nodes[s + 1]);
                        Assert.True(edgeSet.TryGetValue((Math.Min(a, b), Math.Max(a, b)), out int w));
                        total += w;
                    }
                    Assert.Equal(d[i, j], total);
                    // Nho nhat theo tu dien trong moi duong ngan nhat (do rieng bang DFS)
                    var best = LexSmallestShortest(nodes, edgeSet, d, i, j);
                    Assert.Equal(best, route.Nodes.Select(x => (int)x).ToArray());
                }
        }
    }

    private static int[] LexSmallestShortest(NavNode[] nodes, Dictionary<(int, int), int> edges, int[,] d, int from, int to)
    {
        var path = new List<int> { nodes[from].Id };
        int u = from;
        while (u != to)
        {
            int bestV = -1;
            for (int v = 0; v < nodes.Length; v++)
            {
                if (!edges.TryGetValue((Math.Min(u, v), Math.Max(u, v)), out int w)) continue;
                if (u == v || w + d[v, to] != d[u, to]) continue;
                if (bestV < 0 || nodes[v].Id < nodes[bestV].Id) bestV = v;
            }
            path.Add(nodes[bestV].Id);
            u = bestV;
        }
        return [.. path];
    }

    [Theory]
    [InlineData(0, 120, 0)]
    [InlineData(1, 120, 1)]
    [InlineData(120, 120, 1)]
    [InlineData(121, 120, 2)]
    [InlineData(10400, 120, 87)]    // 86,67 -> 87 (ceil, Sec 20.2)
    public void TravelSeconds_IsCeilOfLengthOverSpeed(int len, int speed, int expected)
        => Assert.Equal(expected, NavGraph.TravelSeconds(len, speed));

    [Fact]
    public void TravelSeconds_RejectsBadInput()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => NavGraph.TravelSeconds(-1, 120));
        Assert.Throws<ArgumentOutOfRangeException>(() => NavGraph.TravelSeconds(10, 0));
    }

    private static ulong Next(ref ulong s) => SplitMix64.Next(ref s) >> 16;

    private static T[] Shuffle<T>(T[] src, ref ulong rng)
    {
        var a = (T[])src.Clone();
        for (int i = a.Length - 1; i > 0; i--)
        {
            int j = (int)(Next(ref rng) % (ulong)(i + 1));
            (a[i], a[j]) = (a[j], a[i]);
        }
        return a;
    }
}
