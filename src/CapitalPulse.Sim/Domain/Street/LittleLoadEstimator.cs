using CapitalPulse.Sim.Domain.Primitives;

namespace CapitalPulse.Sim.Domain.Street;

/// <summary>
/// Tham so cua uoc luong Little (04_technical_architecture_spec.md Sec 20.4/20.11/20.12 B1). Mac dinh va NGUON tung so:
/// <c>DayFactorMaxBps</c> = 12.200 (he so thu Sau d=1,22 -- ngay dong nhat tuan, Eco 01 Sec 18.8.7 + 2.4, <b>khong phai gia dinh moi</b>);
/// <c>SWalkBps</c> = 7.292 (= 70/96, Eco 18.1.2); <c>WalkSpeedCmPerSec</c> = 120 (1,2 m/s, Sec 20.12 "100 m / 1,2 m/s");
/// <c>ServiceAndQueueSec</c> = 480 (= 2 + 6 phut hang+goi+bep o <b>[UOC LUONG] Sec 20.12 B1</b> "0,905 x (1,4+2+6+...)" -- Tech Lead uoc luong, phai do that o VS1.3/1.5;
/// <b>[GIA DINH]</b> cho den khi do). Cac so nay KHONG phai cong thuc kinh te -- chi la can an toan cau hinh (D-03: so nguyen).
/// </summary>
public sealed record LittleParams(int DayFactorMaxBps = 12_200, int SWalkBps = 7_292, int WalkSpeedCmPerSec = 120, int ServiceAndQueueSec = 480);

/// <summary>Ket qua uoc luong Little (don vi "milli-nguoi" = nguoi x 1000, so nguyen).</summary>
public sealed record LittleEstimate(
    long LambdaWalkMilliPerMin, int MaxWalkAndServiceSec, long FlowMilliPersons, long SeatsMilliPersons, long LoadMilliPersons, long LimitMilliPersons)
{
    public bool Within => LoadMilliPersons <= LimitMilliPersons;
}

/// <summary>
/// Validator Little (Sec 20.4 "Σ λ_i·W_i + ghe &lt;= 0,8 x MaxSimulated"; VS1.2 tieu chi 5). Can tren AN TOAN, lam tron LEN o moi buoc (Rounding.Ceil):
/// <list type="number">
/// <item>λ_walk (nguoi/phut) tai GIO DINH ppm lon nhat, ngay he so lon nhat: <c>I · maxPpm/10^6 · dayMax/10^4 · sWalk/10^4 / 60</c>.</item>
/// <item>Moi nguoi chon TOI DA 1 quan => <c>Σ λ_i ≤ λ_walk</c> nen <c>Σ λ_i·W_i ≤ λ_walk · max_i W_i</c> (khong cong don lap tung quan).</item>
/// <item><c>W_i</c> = thoi gian di tu nut Spawn XA NHAT toi cua quan i (<c>ceil(cm/toc do)</c>) + <c>ServiceAndQueueSec</c> (khong gom dwell).</item>
/// <item>Cong <c>Σ ghe_i</c> (so cho ngoi la cap tren dan so dwell). Tai = flow + ghe. Gioi han = 0,8 x <c>maxSimulatedAgents</c>.</item>
/// </list>
/// Khong duoc dung de thay oracle/do that: day la chot chan cau hinh; do thuc te CPU/agent thuoc VS1.3+ (Sec 20.12).
/// </summary>
public static class LittleLoadEstimator
{
    public static LittleEstimate Estimate(
        NavGraph graph, IReadOnlyList<Storefront> storefronts, PedestrianFlow flow, int maxSimulatedAgents, LittleParams p)
    {
        ArgumentNullException.ThrowIfNull(graph);
        ArgumentNullException.ThrowIfNull(storefronts);
        ArgumentNullException.ThrowIfNull(flow);
        ArgumentNullException.ThrowIfNull(p);
        if (p.WalkSpeedCmPerSec <= 0) throw new ArgumentOutOfRangeException(nameof(p));

        long maxPpm = 0;
        foreach (int ppm in flow.HourPpm) if (ppm > maxPpm) maxPpm = ppm;

        long perHourMilli = IntMath.MulDiv((long)flow.IntentPerDay * 1000, maxPpm, 1_000_000, Rounding.Ceil);
        perHourMilli = IntMath.MulDiv(perHourMilli, p.DayFactorMaxBps, 10_000, Rounding.Ceil);
        perHourMilli = IntMath.MulDiv(perHourMilli, p.SWalkBps, 10_000, Rounding.Ceil);
        long lambdaWalkMilliPerMin = IntMath.MulDiv(perHourMilli, 1, 60, Rounding.Ceil);

        int maxWalkAndService = 0;
        long seats = 0;
        foreach (var s in storefronts)
        {
            int worstWalkSec = 0;
            foreach (var node in graph.Nodes)
            {
                if (!node.IsSpawn) continue;
                int dist = graph.Distance(node.Id, s.DoorNode);
                if (dist < 0) continue;
                worstWalkSec = Math.Max(worstWalkSec, NavGraph.TravelSeconds(dist, p.WalkSpeedCmPerSec));
            }
            maxWalkAndService = Math.Max(maxWalkAndService, checked(worstWalkSec + p.ServiceAndQueueSec));
            seats += s.Seats;
        }

        // flow (milli-nguoi) = lambda(milli-nguoi/phut) * W(phut) = lambda * Wsec / 60
        long flowMilli = IntMath.MulDiv(lambdaWalkMilliPerMin, maxWalkAndService, 60, Rounding.Ceil);
        long seatsMilli = seats * 1000;
        long load = flowMilli + seatsMilli;
        long limit = IntMath.MulDiv((long)maxSimulatedAgents * 1000, 8, 10, Rounding.Floor); // 0,8 x cap
        return new LittleEstimate(lambdaWalkMilliPerMin, maxWalkAndService, flowMilli, seatsMilli, load, limit);
    }
}
