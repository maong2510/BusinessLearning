using System.Diagnostics;
using System.Text;
using System.Text.Json;
using CapitalPulse.Presentation.Shared.Street;
using CapitalPulse.Sim.Application.Street;
using CapitalPulse.Sim.Domain.Street;
using CapitalPulse.Sim.Tests.Support;
using Xunit.Abstractions;
using C = CapitalPulse.Sim.Domain.Street.StreetEventCodes;

namespace CapitalPulse.Infrastructure.Tests;

/// <summary>
/// VS1.5/VS1.5B: golden replay <b>INC-01</b> (<c>tests/golden/street/inc01.{events,snapshots}.jsonl</c> = "khong lam gi", <c>inc01_staff.*</c> = nguoi choi goi them nhan vien) -- cung dang frame/snapshot nhu slice1 (C# va JS doc cung file),
/// them <c>IncidentStarted/Updated/Resolved</c> va <c>incidents[]</c> trong snapshot. <b>Fixture F2</b> (Eco 18.10.4: N_region = 3, I = 450, <c>SeasonBps</c> 12.500, thu Sau, Erlang-4, hat giong 130): su co 15:53 (tick 953), ket thuc 16:43 (tick 1003, luat R12),
/// hang cao nhat 9; ban "goi them nhan vien" o tick 959 (start + 6) ket thuc o tick 969 (= k + 10). Kiem: golden == chay moi, tat dinh 2 tien trinh, noi dung su co dung quy tac (cua so 30 tick, dem nguoc suy ra tu snapshot).
/// Tai sinh (chi khi co chu y): <c>CP_REGEN_GOLDEN=1 dotnet test CapitalPulse.Infrastructure.Tests --filter "StreetSliceGoldenTests|StreetInc01GoldenTests"</c>.
/// </summary>
public class StreetInc01GoldenTests(ITestOutputHelper output)
{
    private const string ChildOutEnv = "CP_INC01_CHILD_OUT";

    private static string Path(string name) => System.IO.Path.Combine(RepoPaths.GoldenStreetDir(), name);
    private static string Lf(string path) => File.ReadAllText(path).Replace("\r\n", "\n");

    internal static SliceRecording Record(bool staff = false, ulong seed = Inc01Scenario.DefaultWorldSeed)
        => SliceRecorder.RunInc01(StreetSliceGoldenTests.LoadSample(), seed, respondAtTick: staff ? Inc01Scenario.StaffResponseTick : null);

    [Theory]
    [InlineData(false, "inc01")]
    [InlineData(true, "inc01_staff")]
    public void GoldenFiles_Inc01_EqualFreshRun_OrRegenerateWhenRequested(bool staff, string name)
    {
        var rec = Record(staff);
        if (Environment.GetEnvironmentVariable("CP_REGEN_GOLDEN") == "1")
        {
            File.WriteAllText(Path(name + ".events.jsonl"), rec.EventsJsonl, new UTF8Encoding(false));
            File.WriteAllText(Path(name + ".snapshots.jsonl"), rec.SnapshotsJsonl, new UTF8Encoding(false));
            return;
        }
        Assert.True(File.Exists(Path(name + ".events.jsonl")), "Thieu golden " + name + " (CP_REGEN_GOLDEN=1 de sinh)");
        Assert.Equal(rec.EventsJsonl, Lf(Path(name + ".events.jsonl")));
        Assert.Equal(rec.SnapshotsJsonl, Lf(Path(name + ".snapshots.jsonl")));
    }

    [Fact]
    public void Inc01Replay_ShowsLongQueue_WalkoutsAndCountdown_ThenAutoResolution_DoNothing()
    {
        var rec = Record();
        var reducer = new StreetViewReducer();
        int maxQueue = 0, walkouts = 0, shown = 0; long startTick = -1, resolveTick = -1; long resolution = 0;
        int maxCountdownSeen = 0, minCountdownSeen = int.MaxValue;
        foreach (string line in rec.EventLines)
        {
            var (kind, hello, frame) = StreetFrameReader.Parse(line);
            if (kind == "hello") { reducer.ApplyHello(hello!); Assert.Equal(SliceRecorder.Inc01RulesetVersion, hello!.RulesetVersion); continue; }
            if (kind != "d") continue;
            reducer.ApplyFrame(frame!);
            foreach (var e in frame!.Events)
            {
                if (e.Code == C.IncidentStarted) { startTick = frame.Tick; Assert.Equal(30, e.Args[5]); Assert.Equal(1, e.Args[1]); }
                if (e.Code == C.IncidentResolved) { resolveTick = frame.Tick; resolution = e.Args[1]; }
                if ((e.Code == C.BalkedInQueue && e.Args[1] != 1) || e.Code == C.AbandonedWaiting || (e.Code == C.BalkedAtDoor && e.Args[2] == 2)) walkouts++;   // Eco 18.12.4: PriceTooHigh (1) khong la luot bo INC-01
            }
            maxQueue = Math.Max(maxQueue, frame.Sum.Stores[0].OrderQueueLen);
            foreach (var inc in reducer.Incidents)
            {
                shown++;
                int remaining = (int)(inc.StartTick + inc.DurationTicks - frame.Tick);     // dem nguoc client suy tu snapshot (khong co du lieu rieng)
                maxCountdownSeen = Math.Max(maxCountdownSeen, remaining); minCountdownSeen = Math.Min(minCountdownSeen, remaining);
            }
        }
        output.WriteLine($"INC-01 {startTick}->{resolveTick} (resolution {resolution}); hang cao nhat {maxQueue}; bo ve {walkouts}; dem nguoc {maxCountdownSeen}..{minCountdownSeen}");
        Assert.True(startTick > 0 && resolveTick > startTick);
        Assert.Equal(2, resolution);                                         // het cua so 30 tick ma khong lam gi => Auto (Eco 18.8.1)
        Assert.True(resolveTick - startTick > 30);
        Assert.True(maxQueue >= 6, $"hang dai nhat {maxQueue} < 6: replay khong cho thay hang dai");
        Assert.True(walkouts >= 6, $"chi {walkouts} khach bo ve");
        Assert.True(shown >= 30);
        Assert.Equal(30, maxCountdownSeen); Assert.True(minCountdownSeen < 0, "dem nguoc phai ve 0 truoc khi su co ket thuc (cua so het, van chua xong)");
        Assert.Empty(reducer.Incidents);                            // het replay: khong treo
    }

    [Fact]
    public void Inc01StaffReplay_PlayerResponse_AddsStaffNextTick_ResolvesAsPlayer_AndBeatsDoNothingOnWalkouts()
    {
        var plain = Record(false); var staff = Record(true);
        static List<(long Tick, int Code, long[] Args)> Events(SliceRecording r) => r.EventLines.Skip(1).SkipLast(1)
            .SelectMany(l => { var f = StreetFrameReader.Parse(l).Frame!; return f.Events.Select(e => (f.Tick, e.Code, e.Args)); }).ToList();
        var ps = Events(plain); var ss = Events(staff);
        var hire = ss.Single(e => e.Code == C.ShiftChanged && e.Args[1] == 2);
        Assert.Equal(Inc01Scenario.StaffResponseTick, hire.Tick);
        var res = ss.Single(e => e.Code == C.IncidentResolved && e.Args[0] == ss.First(x => x.Code == C.IncidentStarted).Args[0]);
        Assert.Equal(1, res.Args[1]);                                        // Player
        Assert.Equal(Inc01Scenario.StaffResponseTick + 10, res.Tick);         // Eco 18.10.3: ap dung dong bay o tick k => ket thuc o k + 10 (khong con 36 phut cua replay "khong lam gi")
        var started = ss.First(x => x.Code == C.IncidentStarted);
        Assert.Equal(Inc01Scenario.StaffResponseTick, started.Tick + 6);      // "o tick 6 cua su co" (Eco 18.10.3)
        int Walkouts(List<(long, int Code, long[] Args)> l) => l.Count(e => (e.Code == C.BalkedInQueue && e.Args[1] != 1) || e.Code == C.AbandonedWaiting || (e.Code == C.BalkedAtDoor && e.Args[2] == 2));
        output.WriteLine($"bo ve: khong lam gi = {Walkouts(ps)}, them 1 nhan vien = {Walkouts(ss)}");
        Assert.True(Walkouts(ss) < Walkouts(ps));
        Assert.Equal(ps.Where(e => e.Tick < Inc01Scenario.StaffResponseTick).Select(e => e.Code), ss.Where(e => e.Tick < Inc01Scenario.StaffResponseTick).Select(e => e.Code));   // truoc phan hoi: giong het
    }

    [Fact]
    public void Inc01Snapshots_ListActiveIncident_WithBottleneckAndSeverity_UntilResolved()
    {
        var rec = Record();
        var withInc = rec.SnapshotObjects.Where(s => s.Incidents.Count > 0).ToList();
        Assert.NotEmpty(withInc);
        Assert.All(withInc, s => Assert.Single(s.Incidents));
        var first = withInc[0].Incidents[0];
        Assert.Equal(1, first.DefCode); Assert.Equal(1, first.StorefrontId); Assert.Equal(30, first.DurationTicks); Assert.InRange(first.Severity, 2, 3); Assert.Equal(1, first.Bottleneck);
        Assert.Contains("\"incidents\":[[", rec.Snapshots[rec.SnapshotObjects.IndexOf(withInc[0])].SnapshotJson);
        Assert.Contains("\"incidents\":[]", rec.Snapshots[0].SnapshotJson);
    }

    [Fact]
    public void Inc01_PSnap_FoldFromStartAndKeyframes_EqualsServerSnapshot_IncludingIncidents()
    {
        long steps = 0;
        foreach (bool staff in new[] { false, true })
        {
            var rec = Record(staff);
            var byTick = rec.Snapshots.Select((s, i) => (s.Tick, s.SnapshotJson)).ToDictionary(x => x.Tick, x => x.SnapshotJson);
            var reducer = new StreetViewReducer();
            foreach (string line in rec.EventLines)
            {
                var (kind, hello, frame) = StreetFrameReader.Parse(line);
                if (kind == "hello") reducer.ApplyHello(hello!);
                else if (kind == "d") { reducer.ApplyFrame(frame!); Assert.Equal(byTick[frame!.Tick], reducer.ToSnapshot().ToCanonicalJson()); steps++; }
            }
            var frames = rec.EventLines.Skip(1).SkipLast(1).Select(l => StreetFrameReader.Parse(l).Frame!).ToList();
            for (int k = 0; k < frames.Count; k += 10)
            {
                var r = StreetViewReducer.FromSnapshot(rec.SnapshotObjects[k]);
                Assert.Equal(rec.Snapshots[k].SnapshotJson, r.ToSnapshot().ToCanonicalJson());
                for (int t = k + 1; t < frames.Count; t++) { r.ApplyFrame(frames[t]); Assert.Equal(rec.Snapshots[t].SnapshotJson, r.ToSnapshot().ToCanonicalJson()); steps++; }
            }
        }
        Assert.True(steps > 3_000, $"steps={steps}");
    }

    // ---------------- 2 tien trinh ----------------
    [Fact]
    public void ChildProcessEmitsInc01Hashes_OnlyWhenRequestedByParent()
    {
        string? outPath = Environment.GetEnvironmentVariable(ChildOutEnv);
        if (string.IsNullOrEmpty(outPath)) return;
        var r = Record();
        File.WriteAllText(outPath, $"{r.EventLogHash:x16} {r.StateHash:x16} {r.PerTickDigest:x16} {r.EventCount} {r.LastTick}");
    }

    [Fact]
    public async Task SeparateProcess_ProducesSameInc01Hashes_AsThisProcess()
    {
        string testDll = typeof(StreetInc01GoldenTests).Assembly.Location;
        string outPath = System.IO.Path.Combine(System.IO.Path.GetTempPath(), $"cp_inc01_{Environment.ProcessId}_{Stopwatch.GetTimestamp()}.txt");
        try
        {
            var psi = new ProcessStartInfo("dotnet") { RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false };
            psi.ArgumentList.Add("test"); psi.ArgumentList.Add(testDll); psi.ArgumentList.Add("--filter"); psi.ArgumentList.Add("FullyQualifiedName~ChildProcessEmitsInc01Hashes_OnlyWhenRequestedByParent");
            psi.Environment[ChildOutEnv] = outPath;
            using var proc = Process.Start(psi)!;
            Task<string> stdout = proc.StandardOutput.ReadToEndAsync(), stderr = proc.StandardError.ReadToEndAsync();
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(240));
            await proc.WaitForExitAsync(timeout.Token);
            string text = await stdout + await stderr;
            Assert.True(proc.ExitCode == 0, "process con that bai:\n" + text);
            Assert.True(File.Exists(outPath), "process con khong ghi ket qua:\n" + text);
            var r = Record();
            Assert.Equal($"{r.EventLogHash:x16} {r.StateHash:x16} {r.PerTickDigest:x16} {r.EventCount} {r.LastTick}", File.ReadAllText(outPath));
        }
        finally { if (File.Exists(outPath)) File.Delete(outPath); }
    }

    [Fact]
    public void Inc01_NoFloatsOnWire_AndSeqContinuous_AndNoOwnerChannelCodes()
    {
        var rec = Record();
        Assert.DoesNotContain(".", string.Concat(rec.EventLines.Skip(1)));
        ulong lastSeq = 0;
        foreach (string line in rec.EventLines.Skip(1).SkipLast(1))
        {
            using var doc = JsonDocument.Parse(line);
            foreach (var e in doc.RootElement.GetProperty("ev").EnumerateArray())
                Assert.True(e[0].GetInt32() < 100, "kenh public khong duoc chua ma >= 100 (BR-050)");
            var seq = doc.RootElement.GetProperty("seq");
            if (seq.GetArrayLength() == 2) { Assert.Equal(lastSeq + 1, seq[0].GetUInt64()); lastSeq = seq[1].GetUInt64(); }
        }
    }
}
