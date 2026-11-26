using System.Diagnostics;
using CapitalPulse.Sim.Application.Simulation;
using CapitalPulse.Sim.Domain.Primitives;
using CapitalPulse.Sim.Domain.Simulation;
using CapitalPulse.Sim.Domain.Street;
using CapitalPulse.Sim.Domain.Time;

namespace CapitalPulse.Sim.Tests.Application.Simulation;

/// <summary>
/// VS1.1 tieu chi (5): 2 lan chay cung process + 1 process rieng => <c>StateHash</c> tung tick bang nhau (mo rong
/// DeterminismGuardTests, 04 Sec 3.4.4); chuoi golden. Cung kiem PeriodChanged va EventLogHash di qua Kernel.
/// </summary>
public class Vs11DeterminismGuardTests
{
    private const ulong WorldSeed = 20_251_117UL;
    private const int TickCount = 20_000; // Sec 3.4.4: 20.000 tick
    private const string ChildOutEnv = "CP_DETERMINISM_CHILD_OUT";

    /// <summary>System gia dung RNG that o moi tick (stream co trang thai + CounterRng + bo dem id) de StateHash phu thuoc RNG.</summary>
    private sealed class RngDrawSystem : ISimSystem
    {
        public void Execute(ref WorldState state, in TickContext ctx)
        {
            int n = PoissonInt.Sample(1241, ref state.Rng, RngStream.StreetSpawn);
            state.NextAgentId += (uint)n;
            if (n > 0)
                state.NextTicketId += CounterRng.NextUInt(state.WorldSeed, StreetRngKind.Choice, state.NextAgentId, (uint)ctx.Tick, 3);
            state.Rng.NextU32(RngStream.Weather);
        }
    }

    private static SimulationKernel NewKernel(ulong seed = WorldSeed)
        => new(pipeline: [new TimeSystem(), new RngDrawSystem()], initialState: WorldState.CreateSeeded(seed));

    private static ulong[] RunHashes(int ticks, ulong seed = WorldSeed)
    {
        var kernel = NewKernel(seed);
        var hashes = new ulong[ticks];
        for (int i = 0; i < ticks; i++) hashes[i] = kernel.AdvanceTick().StateHash;
        return hashes;
    }

    private static ulong Digest(ulong[] hashes)
    {
        var h = Fnv1a64.Create();
        foreach (ulong x in hashes) h.AddU64(x);
        return h.Value;
    }

    [Fact]
    public void TwoRunsInSameProcess_StateHashEqualAtEveryTick()
    {
        ulong[] a = RunHashes(TickCount);
        ulong[] b = RunHashes(TickCount);
        Assert.Equal(a, b);
        Assert.Equal(TickCount, a.Distinct().Count()); // moi tick mot hash khac nhau (state luon doi)
    }

    [Fact]
    public void DifferentSeed_DifferentHashes()
    {
        Assert.NotEqual(RunHashes(100, 1), RunHashes(100, 2));
    }

    [Fact]
    public void GoldenDigest_Of20000TickHashes_IsStableAcrossMachinesAndRuntimes()
    {
        Assert.Equal(0x35A346C5A0939B02UL, Digest(RunHashes(TickCount)));
    }

    /// <summary>Chi chay khi duoc process cha goi (bien moi truong): ghi digest ra file de process cha doi chieu.</summary>
    [Fact]
    public void ChildProcessEmitsDigest_OnlyWhenRequestedByParent()
    {
        string? outPath = Environment.GetEnvironmentVariable(ChildOutEnv);
        if (string.IsNullOrEmpty(outPath)) return; // chay thuong: khong lam gi
        File.WriteAllText(outPath, Digest(RunHashes(TickCount)).ToString());
    }

    [Fact]
    public async Task SeparateProcess_ProducesSameDigest()
    {
        string testDll = typeof(Vs11DeterminismGuardTests).Assembly.Location;
        string outPath = Path.Combine(Path.GetTempPath(), $"cp_det_{Environment.ProcessId}_{Stopwatch.GetTimestamp()}.txt");
        try
        {
            var psi = new ProcessStartInfo("dotnet")
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
            };
            psi.ArgumentList.Add("test");
            psi.ArgumentList.Add(testDll);
            psi.ArgumentList.Add("--filter");
            psi.ArgumentList.Add("FullyQualifiedName~ChildProcessEmitsDigest_OnlyWhenRequestedByParent");
            psi.Environment[ChildOutEnv] = outPath;

            using var proc = Process.Start(psi)!;
            Task<string> stdout = proc.StandardOutput.ReadToEndAsync();
            Task<string> stderr = proc.StandardError.ReadToEndAsync();
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(180));
            await proc.WaitForExitAsync(timeout.Token);
            string output = await stdout + await stderr;
            Assert.True(proc.ExitCode == 0, "process con that bai:\n" + output);

            Assert.True(File.Exists(outPath), "process con khong ghi digest:\n" + output);
            Assert.Equal(Digest(RunHashes(TickCount)).ToString(), File.ReadAllText(outPath));
        }
        finally
        {
            if (File.Exists(outPath)) File.Delete(outPath);
        }
    }

    [Fact]
    public void KernelPeriodChanged_ExactlyFourPerDay_AtFiveElevenFourteenEighteen_WithDayAndPeriodArgs()
    {
        var kernel = new SimulationKernel(pipeline: [new TimeSystem()], initialState: WorldState.CreateSeeded(1));
        var seen = new List<(long Tick, SimEvent Event)>();
        for (int i = 0; i < 3 * 1440; i++)
        {
            var s = kernel.AdvanceTick();
            foreach (var e in kernel.LastTickEvents) seen.Add((s.Tick, e));
        }

        // tick 1..4320 => cac moc 300,660,840,1080 cua ngay 0,1,2 va 1740,... => 12 su kien (khong co o tick 1440: Toi tiep Toi)
        long[] expectedTicks = [300, 660, 840, 1080, 1740, 2100, 2280, 2520, 3180, 3540, 3720, 3960];
        Assert.Equal(expectedTicks, seen.Select(x => x.Tick).ToArray());
        DayPeriod[] cycle = [DayPeriod.Morning, DayPeriod.Noon, DayPeriod.Afternoon, DayPeriod.Evening];
        for (int i = 0; i < seen.Count; i++)
        {
            var e = seen[i].Event;
            Assert.Equal(SimEventCodes.PeriodChanged, e.Code);
            Assert.Equal(0, e.Sec);
            Assert.Equal(0u, e.AgentId);
            Assert.Equal(i / 4, e.Arg0);                   // day
            Assert.Equal((long)cycle[i % 4], e.Arg1);      // period
            if (i > 0) Assert.True(e.Seq > seen[i - 1].Event.Seq); // Seq tang don dieu
        }
    }

    [Fact]
    public void LastTickEvents_ClearedEveryTick_AndEventLogHashChangesOnlyDeterministically()
    {
        var kernel = new SimulationKernel(pipeline: [new TimeSystem()], initialState: WorldState.CreateSeeded(1));
        for (int i = 0; i < 299; i++) kernel.AdvanceTick();
        Assert.Empty(kernel.LastTickEvents);                  // tick 299 (04:59)
        kernel.AdvanceTick();                                 // tick 300 (05:00)
        Assert.Single(kernel.LastTickEvents);
        kernel.AdvanceTick();                                 // tick 301
        Assert.Empty(kernel.LastTickEvents);

        // 2 kernel cung cau hinh => cung EventLogHash o moi tick
        var k1 = new SimulationKernel(pipeline: [new TimeSystem()], initialState: WorldState.CreateSeeded(9));
        var k2 = new SimulationKernel(pipeline: [new TimeSystem()], initialState: WorldState.CreateSeeded(9));
        for (int i = 0; i < 2000; i++) Assert.Equal(k1.AdvanceTick().EventLogHash, k2.AdvanceTick().EventLogHash);
    }

    [Fact]
    public void StateHash_DoesNotDependOnWhoObserves_InvStreetObs()
    {
        // Doc LastTickEvents / lap qua buffer o 5 "subscriber" gia khong doi hash (Sec 20.3 INV-STREET-OBS).
        var plain = NewKernel();
        var observed = NewKernel();
        for (int i = 0; i < 3000; i++)
        {
            var a = plain.AdvanceTick();
            var b = observed.AdvanceTick();
            for (int sub = 0; sub < 5; sub++) foreach (var e in observed.LastTickEvents) _ = e.Seq + (ulong)sub;
            Assert.Equal(a.StateHash, b.StateHash);
            Assert.Equal(a.EventLogHash, b.EventLogHash);
        }
    }

    [Fact]
    public void AdditiveApi_DefaultStateAndPlainTimeSystemStillWork_AsBeforeVS11()
    {
        // Cach dung cu cua 166 test M0: default(WorldState), new WorldState { Tick = n }, new TimeSystem() khong tham so.
        var kernel = new SimulationKernel(pipeline: [new TimeSystem()]);
        var s = kernel.AdvanceTick();
        Assert.Equal(1, s.Tick);
        Assert.Equal(new GameClock(0, 1, DayPeriod.Evening), s.Clock);
        Assert.NotEqual(0UL, s.StateHash);

        var k2 = new SimulationKernel(pipeline: [new TimeSystem()], initialState: new WorldState { Tick = 1439 });
        var s2 = k2.AdvanceTick(); // tick 1440 = ngay 1, 00:00
        Assert.Equal(new GameClock(1, 0, DayPeriod.Evening), s2.Clock);
        Assert.Empty(k2.LastTickEvents); // Toi -> Toi, khong phai ranh gioi buoi
    }

    [Fact]
    public void TimeSystem_CustomPolicy_ShiftsPeriodChangedTicks_AndClock()
    {
        var policy = new DayPeriodPolicy([330, 660, 840, 1095]);
        var kernel = new SimulationKernel(pipeline: [new TimeSystem(policy)], initialState: WorldState.CreateSeeded(1));
        var ticks = new List<long>();
        for (int i = 0; i < 1440; i++)
        {
            var s = kernel.AdvanceTick();
            if (kernel.LastTickEvents.Count > 0) ticks.Add(s.Tick);
        }
        Assert.Equal(new long[] { 330, 660, 840, 1095 }, ticks);
    }

    [Fact]
    public void BUG007_ForkedKernelDoesNotShareEventsWithOriginal_ExactQaScenario()
    {
        // Kich ban QA: k1 chay 300 tick (tick 300 co PeriodChanged) -> k2 tu k1.CurrentState -> k2.AdvanceTick() -> k1.LastTickEvents khong doi.
        var k1 = new SimulationKernel(pipeline: [new TimeSystem()], initialState: WorldState.CreateSeeded(1));
        for (int i = 0; i < 300; i++) k1.AdvanceTick();
        Assert.Single(k1.LastTickEvents);
        SimEvent before = k1.LastTickEvents[0];

        var k2 = new SimulationKernel(pipeline: [new TimeSystem()], initialState: k1.CurrentState);
        k2.AdvanceTick();

        Assert.Single(k1.LastTickEvents);          // khong mat
        Assert.Equal(before, k1.LastTickEvents[0]);
        Assert.Empty(k2.LastTickEvents);          // tick 301 khong co PeriodChanged, buffer cua k2 rieng
        Assert.NotSame(k1.LastTickEvents, k2.LastTickEvents);
    }

    [Fact]
    public void BUG007_StatesHandedOutNeverCarryTheEventBuffer_SoCopiesCannotShareIt()
    {
        var kernel = new SimulationKernel(pipeline: [new TimeSystem()], initialState: WorldState.CreateSeeded(1));
        var returned = kernel.AdvanceTick();
        Assert.Null(returned.Events);
        Assert.Null(kernel.CurrentState.Events);

        // initialState mang san mot buffer (nguoi goi tu nghich): Kernel khong dung no.
        var foreign = new EventBuffer();
        var state = WorldState.CreateSeeded(1);
        state.Events = foreign;
        var k = new SimulationKernel(pipeline: [new TimeSystem()], initialState: state);
        for (int i = 0; i < 300; i++) k.AdvanceTick();
        Assert.Empty(foreign);
        Assert.Single(k.LastTickEvents);
    }

    [Fact]
    public void BUG007_ForkContinuesIdentically_SameHashesAsOriginalFromSameState()
    {
        var k1 = NewKernel();
        for (int i = 0; i < 500; i++) k1.AdvanceTick();
        var k2 = new SimulationKernel(pipeline: [new TimeSystem(), new RngDrawSystem()], initialState: k1.CurrentState);
        for (int i = 0; i < 500; i++)
        {
            var a = k1.AdvanceTick();
            var b = k2.AdvanceTick();
            Assert.Equal(a.StateHash, b.StateHash);
            Assert.Equal(a.EventLogHash, b.EventLogHash);
        }
    }

    [Fact]
    public void TimeSystem_WithoutEventsBuffer_StillAdvancesEventSeq_SoStateDoesNotDependOnObservation()
    {
        var state = WorldState.CreateSeeded(5); // Events == null (khong qua Kernel)
        var ts = new TimeSystem();
        ts.Execute(ref state, new TickContext(300, 300, 0));
        Assert.Equal(2UL, state.NextEventSeq);      // da cap Seq 1 du khong co noi nhan
        Assert.Equal(DayPeriod.Morning, state.Clock.Period);
    }
}
