using System.Numerics;
using CapitalPulse.Sim.Application.Simulation;
using CapitalPulse.Sim.Application.Street;
using CapitalPulse.Sim.Domain.Primitives;
using CapitalPulse.Sim.Domain.Simulation;
using CapitalPulse.Sim.Domain.Street;
using CapitalPulse.Sim.Tests.Support;
using Xunit.Abstractions;
using C = CapitalPulse.Sim.Domain.Street.StreetEventCodes;

namespace CapitalPulse.Sim.Tests.Application.Street;

/// <summary>
/// Brief #09 Phu luc C (DEC-164..167) -- <b>kich ban ngau nhien theo tung nguoi choi va tung thoi diem, van tai lap duoc</b>: (1) <see cref="ScenarioSeed"/> = ham thuan SplitMix64 cua (worldSeed, companyId, stream, tick): cung dau vao =&gt; cung
/// ket qua, khac cong ty/tick/luong =&gt; khac, khong phu thuoc thu tu tinh/ket noi; (2) o muc engine (che do S) cung hat giong dan xuat =&gt; cung <c>EventLogHash</c>/<c>StateHash</c>, cong ty khac =&gt; chuoi khac; (3) <see cref="LessonCoverage"/>
/// = bo dem tong hop phu bai hoc theo nguoi choi (DEC-166), va <see cref="StreetEngine.PeakUtilizationBps"/> doi chieu bang rho_dinh Eco 18.10.4.
/// </summary>
public class ScenarioSeedAndLessonCoverageTests(ITestOutputHelper output)
{
    private static readonly StreetLayout Layout = StreetRig.Layout();
    private const int Wed = 9_800, Fri = 12_200;

    // ------------------------------------------------------------------ ScenarioSeed
    [Fact]
    public void ScenarioSeed_EqualsTheDocumentedSplitMixChain_AndIsPinnedByLiteralVectors()
    {
        // cong thuc tai dung DOC LAP bang cac phep tinh SplitMix64 viet lai o day (khong goi ScenarioSeed)
        static ulong Mix(ulong x) { unchecked { x += 0x9E3779B97F4A7C15UL; x = (x ^ (x >> 30)) * 0xBF58476D1CE4E5B9UL; x = (x ^ (x >> 27)) * 0x94D049BB133111EBUL; return x ^ (x >> 31); } }
        static ulong Ref(ulong w, long c, byte stream, long tick) { unchecked { return Mix(Mix(Mix(Mix(w ^ 0x5343_454E_0000_0001UL) + (ulong)c) + stream) + (ulong)tick); } }
        foreach (var (w, c, s, t) in new (ulong, long, byte, long)[] { (0, 0, 0, 0), (20_251_123, 960_001, 0, 0), (20_251_123, 960_002, 1, 1440), (ulong.MaxValue, long.MaxValue, 2, long.MaxValue), (7, -1, 0, -5) })
            Assert.Equal(Ref(w, c, s, t), ScenarioSeed.Derive(w, c, (ScenarioStream)s, t));
        Assert.Equal(ScenarioSeed.Derive(5, 9, ScenarioStream.Base, 0), ScenarioSeed.ForCompany(5, 9));
        Assert.Equal(ScenarioSeed.Derive(5, 9, ScenarioStream.Base, 1440 * 3), ScenarioSeed.ForDay(5, 9, 3));
        Assert.Equal(ScenarioSeed.Derive(5, 9, ScenarioStream.Base, 77), ScenarioSeed.ForMoment(5, 9, 77));
        // vector co dinh: doi cong thuc/hang so => test do (hat giong cu khong con tai lap)
        Assert.Equal(PinnedCompany, ScenarioSeed.ForCompany(20_251_123UL, 960_001));
        Assert.Equal(PinnedMoment, ScenarioSeed.ForMoment(20_251_123UL, 960_001, 1_440));
    }

    private const ulong PinnedCompany = 9755607390723110995UL;
    private const ulong PinnedMoment = 3773663613223255306UL;

    [Fact]
    public void ScenarioSeed_DifferentCompanyTickStreamWorld_GiveDifferentSeeds_NoCollisionsOver200kCombos_BitsBalanced()
    {
        var seen = new HashSet<ulong>();
        long ones = 0, n = 0;
        for (long c = 960_000; c < 960_100; c++)
            for (long t = 0; t < 20 * 1440; t += 14)                                   // 100 cong ty x ~2.057 thoi diem
            {
                ulong s = ScenarioSeed.ForMoment(42, c, t);
                Assert.True(seen.Add(s), $"va cham hat giong: cong ty {c}, tick {t}");
                ones += BitOperations.PopCount(s); n++;
            }
        foreach (var stream in new[] { ScenarioStream.Load, ScenarioStream.Incident }) Assert.True(seen.Add(ScenarioSeed.Derive(42, 960_000, stream, 0)));
        Assert.True(seen.Add(ScenarioSeed.ForCompany(43, 960_000)));                      // world khac
        double avgOnes = (double)ones / n;
        output.WriteLine($"{n} hat giong, khong va cham; bit 1 trung binh {avgOnes:F2}/64");
        Assert.InRange(avgOnes, 31.5, 32.5);
        // tach mien: hat giong cong ty khong trung hat giong stream the gioi SplitMix64.Derive(worldSeed, i) va khong bang worldSeed
        for (long c = 0; c < 256; c++)
        {
            Assert.NotEqual(42UL, ScenarioSeed.ForCompany(42, c));
            for (ulong i = 0; i < 16; i++) Assert.NotEqual(SplitMix64.Derive(42, i), ScenarioSeed.ForCompany(42, c));
        }
    }

    [Fact]
    public void ScenarioSeed_DoesNotDependOnEvaluationOrderOrConnectionOrder()
    {
        var companies = Enumerable.Range(0, 64).Select(i => 960_000L + i).ToList();
        var forward = companies.ToDictionary(c => c, c => ScenarioSeed.ForDay(99, c, 7));
        var shuffled = companies.OrderBy(c => ScenarioSeed.ForCompany(1, c)).ToList();   // thu tu "ket noi" khac, quyet dinh bang ham khac
        var reversed = new Dictionary<long, ulong>();
        foreach (long c in shuffled.AsEnumerable().Reverse()) reversed[c] = ScenarioSeed.ForDay(99, c, 7);
        Assert.Equal(forward, reversed);
        var parallel = new ulong[64];
        Parallel.For(0, 64, i => parallel[i] = ScenarioSeed.ForDay(99, companies[i], 7));
        Assert.Equal(companies.Select(c => forward[c]).ToArray(), parallel);
    }

    private static (ulong EventLog, ulong State, int Starts, int Walkouts) RunSMode(ulong seed)
    {
        var (kernel, _) = Inc01Scenario.Create(Layout, seed);       // che do S (Poisson) + Erlang-4; hat giong = tham so seed
        for (long t = Inc01Scenario.StartTick; t <= Inc01Scenario.ReplayLastTick; t++) kernel.AdvanceTick();
        var st = kernel.Street!;
        return (kernel.CurrentState.EventLogHash, kernel.CurrentState.StateHash, (int)st.IncidentStarts[1], (int)st.WalkoutTotal[0]);
    }

    [Fact]
    public void SModeEngine_SameCompanyAndMoment_SameEventLogHash_DifferentCompanyOrMoment_DifferentSequence_NoWallClock()
    {
        const ulong world = 20_251_123;
        var a1 = RunSMode(ScenarioSeed.ForCompany(world, 960_001));
        var a2 = RunSMode(ScenarioSeed.ForCompany(world, 960_001));
        Assert.Equal(a1, a2);                                                                   // tai lap tuyet doi (cung dau vao -> cung EventLogHash + StateHash)
        var distinct = new HashSet<ulong> { a1.EventLog };
        for (long c = 960_002; c < 960_012; c++) Assert.True(distinct.Add(RunSMode(ScenarioSeed.ForCompany(world, c)).EventLog), $"cong ty {c} trung chuoi cong ty khac");
        for (long day = 1; day < 6; day++) Assert.True(distinct.Add(RunSMode(ScenarioSeed.ForDay(world, 960_001, day)).EventLog), $"ngay {day} trung chuoi");
        output.WriteLine($"{distinct.Count} chuoi su kien khac nhau tu 1 + 10 cong ty + 5 thoi diem; cong ty 960001: {a1.Starts} su co INC-01, {a1.Walkouts} khach bo");
        // song song cung ket qua (khong phu thuoc lich luong/thu tu ket noi)
        var par = new (ulong, ulong, int, int)[6];
        Parallel.For(0, 6, i => par[i] = RunSMode(ScenarioSeed.ForCompany(world, 960_001)));
        Assert.All(par, p => Assert.Equal(a1, p));
    }

    // ------------------------------------------------------------------ rho_dinh + telemetry phu bai hoc
    private static StreetParams DayParams(int seasonBps, int dayBps) => Inc01Scenario.Params(seasonBps) with { DayFactorBps = dayBps, DemandWindow = null };

    [Theory]
    [InlineData(Inc01Scenario.F1SeasonBps, Wed, 6_000)]
    [InlineData(Inc01Scenario.F1SeasonBps, Fri, 7_500)]
    [InlineData(Inc01Scenario.F2SeasonBps, Fri, 9_400)]
    [InlineData(Inc01Scenario.F3SeasonBps, Fri, 12_500)]
    public void PeakUtilization_OfFixtures_MatchesEco18_10_4_Within0p06(int season, int dayBps, int ecoRhoBps)
    {
        var engine = new StreetEngine(Layout, DayParams(season, dayBps), new HourlyFixtureChoice());
        int rho = engine.PeakUtilizationBps();
        output.WriteLine($"season {season} d {dayBps}: rho_dinh = {rho / 100.0:F1}% (Eco {ecoRhoBps / 100.0:F0}%)");
        Assert.InRange(rho, ecoRhoBps - 600, ecoRhoBps + 600);
        Assert.Equal(rho, new StreetEngine(Layout, DayParams(season, dayBps), new HourlyFixtureChoice()).PeakUtilizationBps());   // ham thuan
    }

    [Fact]
    public void LessonCoverage_CountsIncidentsByDefAndByLoadBand_FromEventsOnly_AggregateCountersNothingElse()
    {
        var lc = new LessonCoverage(960_001);
        static SimEvent Started(long id, long def) => SimEvent.Create(1, C.IncidentStarted, 0, 0, [id, def, 0, 1, 2, 30]);
        static SimEvent Resolved(long id, long res) => SimEvent.Create(2, C.IncidentResolved, 0, 0, [id, res]);
        Assert.Equal(LoadBand.Low, LessonCoverage.BandOf(6_999)); Assert.Equal(LoadBand.Mid, LessonCoverage.BandOf(7_000));
        Assert.Equal(LoadBand.Mid, LessonCoverage.BandOf(7_999)); Assert.Equal(LoadBand.High, LessonCoverage.BandOf(8_000));   // [VS1.6] High >= 80% (truoc: 90%)
        Assert.Equal(LoadBand.High, LessonCoverage.BandOf(8_999)); Assert.Equal(8_000, LessonCoverage.HighFromBps); Assert.Equal(7_000, LessonCoverage.LowUpperBps);

        lc.ObserveDayStart(6_000);                      // ngay Low
        lc.Observe(Started(1, 1)); lc.Observe(Resolved(1, 2));
        Assert.False(lc.MetBothLessons); Assert.True(lc.MetShouldNotAddLesson); Assert.False(lc.MetShouldAddLesson);
        lc.ObserveDayStart(9_400);                      // ngay High
        lc.Observe(Started(2, 1)); lc.Observe(Resolved(2, 1)); lc.Observe(Started(3, 4)); lc.Observe(Resolved(3, 2));
        lc.Observe(SimEvent.Create(3, C.OrderPlaced, 0, 7, [1, 1, 1, 1, 1]));    // su kien khac: bo qua
        Assert.True(lc.MetBothLessons);
        Assert.Equal(new long[] { 1, 0, 1 }, lc.Inc01StartedByBand);
        Assert.Equal(1, lc.StartedByIncident[4]); Assert.Equal(2, lc.StartedByIncident[1]);
        Assert.Equal(new long[] { 0, 1, 2, 0 }, lc.ResolvedByResolution);                       // 1 Player, 2 Auto (INC-01 Low + INC-04)
        Assert.Equal(new long[] { 0, 0, 1 }, lc.Inc01PlayerByBand);                              // dong bay chi o ngay High
        Assert.Equal(new long[] { 1, 0, 1 }, lc.DaysByBand);
    }

    [Fact]
    public void LessonCoverage_OverManyCompanies_DifferentPlayersSeeDifferentLoads_MostMeetBothLessons_InformationOnly()
    {
        // 120 cong ty x 14 ngay: muc tai cua tung ngay chon BANG ham bam (ScenarioStream.Load) trong 3 diem mau F1 thu Tu / F1 thu Sau / F2 thu Sau -- minh hoa cach do (DEC-166), KHONG phai phan phoi tai chot
        // (phan phoi tai la viec cua Economist). Moi ngay chay hat giong ScenarioSeed.ForDay.
        (int Season, int Day)[] loads = [(Inc01Scenario.F1SeasonBps, Wed), (Inc01Scenario.F1SeasonBps, Fri), (Inc01Scenario.F2SeasonBps, Fri)];
        const int companies = 120, days = 14; const ulong world = 777;
        var cov = new LessonCoverage[companies];
        Parallel.For(0, companies, ci =>
        {
            long companyId = 960_000 + ci;
            var lc = new LessonCoverage(companyId);
            for (int d = 0; d < days; d++)
            {
                var (season, dayBps) = loads[(int)(ScenarioSeed.ForDay(world, companyId, d, ScenarioStream.Load) % 3)];
                var engine = new StreetEngine(Layout, DayParams(season, dayBps), new HourlyFixtureChoice());
                lc.ObserveDayStart(engine.PeakUtilizationBps());
                var kernel = new SimulationKernel([new TimeSystem(), engine], initialState: WorldState.CreateSeeded(ScenarioSeed.ForDay(world, companyId, d), 0), street: engine.CreateState());
                for (int t = 0; t < 1440; t++) { kernel.AdvanceTick(); foreach (var e in kernel.LastTickEvents) lc.Observe(e); }
            }
            cov[ci] = lc;
        });
        int both = cov.Count(c => c.MetBothLessons), noAdd = cov.Count(c => c.MetShouldNotAddLesson), add = cov.Count(c => c.MetShouldAddLesson);
        long[] daysByBand = [cov.Sum(c => c.DaysByBand[0]), cov.Sum(c => c.DaysByBand[1]), cov.Sum(c => c.DaysByBand[2])];
        output.WriteLine($"{companies} cong ty x {days} ngay: ngay theo dai tai Low/Mid/High = {string.Join("/", daysByBand)}; gap bai 'khong nen them' {noAdd}, 'nen them' {add}, CA HAI {both} ({100.0 * both / companies:F0}%); INC-01 tong {cov.Sum(c => c.StartedByIncident[1])}");
        Assert.True(daysByBand.All(x => x > 100), "ca 3 dai tai phai xuat hien");
        Assert.True(cov.Select(c => c.StartedByIncident[1]).Distinct().Count() > 5, "cac nguoi choi phai co lich su su co KHAC NHAU");
        Assert.True(both >= 0.6 * companies, $"chi {both}/{companies} cong ty gap ca hai bai hoc");
        Assert.Equal(0, cov.Sum(c => c.StartedByIncident[4]));                    // INC-04 tat o ban phat hanh
        Assert.All(cov, c => Assert.Equal(days, c.DaysByBand.Sum()));
    }
}
