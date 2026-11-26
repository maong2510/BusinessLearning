using System.Diagnostics;
using System.Text;
using System.Text.Json;
using CapitalPulse.Sim.Application.Street;
using CapitalPulse.Sim.Domain.Street;
using CapitalPulse.Sim.Infrastructure.Config;
using CapitalPulse.Sim.Tests.Support;
using Xunit.Abstractions;

namespace CapitalPulse.Infrastructure.Tests;

/// <summary>
/// VS1.3/VS1.4 (04 Sec 20.13): golden <c>tests/golden/street/slice1.events.jsonl</c> (frame Delta chuan v0.11.4) + <c>slice1.snapshots.jsonl</c> (hash snapshot server tung tick + keyframe moi 30 tick),
/// <c>EventLogHash</c> bang nhau giua 2 TIEN TRINH (TC-VS1-DET-1) va do CPU/su kien THAT (TC-VS1-PERF-2). Layout lay tu <c>config/streets/sample.street.json</c> qua loader that. Khong can Postgres.
/// Tai sinh golden (chi khi co chu y doi hanh vi): <c>CP_REGEN_GOLDEN=1 dotnet test CapitalPulse.Infrastructure.Tests --filter StreetSliceGoldenTests</c>.
/// </summary>
public class StreetSliceGoldenTests(ITestOutputHelper output)
{
    private const string ChildOutEnv = "CP_STREET_CHILD_OUT";

    internal static string EventsGoldenPath => Path.Combine(RepoPaths.GoldenStreetDir(), "slice1.events.jsonl");
    internal static string SnapshotsGoldenPath => Path.Combine(RepoPaths.GoldenStreetDir(), "slice1.snapshots.jsonl");

    internal static StreetLayout LoadSample()
        => StreetLayoutJsonLoader.LoadFromFile(Path.Combine(RepoPaths.ConfigDir(), "streets", "sample.street.json"));

    internal static SliceRecording Record(ulong seed = Slice1Scenario.DefaultWorldSeed) => SliceRecorder.Run(LoadSample(), seed);

    private static string Lf(string path) => File.ReadAllText(path).Replace("\r\n", "\n");

    [Fact]
    public void GoldenFiles_Slice1_EqualFreshRun_OrRegenerateWhenRequested()
    {
        var rec = Record();
        if (Environment.GetEnvironmentVariable("CP_REGEN_GOLDEN") == "1")
        {
            File.WriteAllText(EventsGoldenPath, rec.EventsJsonl, new UTF8Encoding(false));
            File.WriteAllText(SnapshotsGoldenPath, rec.SnapshotsJsonl, new UTF8Encoding(false));
            return;
        }
        Assert.True(File.Exists(EventsGoldenPath), "Thieu golden " + EventsGoldenPath + " (chay voi CP_REGEN_GOLDEN=1 de sinh)");
        Assert.Equal(rec.EventsJsonl, Lf(EventsGoldenPath));
        Assert.Equal(rec.SnapshotsJsonl, Lf(SnapshotsGoldenPath));
    }

    [Fact]
    public void Golden_Hello_CarriesLayoutHashAndPeriodPolicy_EndMatchesRun()
    {
        var rec = Record();
        string[] lines = rec.EventsJsonl.TrimEnd('\n').Split('\n');
        Assert.Contains(LoadSample().LayoutHash, lines[0]);
        Assert.Contains("\"k\":\"hello\"", lines[0]);
        Assert.Contains("\"worldSeed\":20251123", lines[0]);
        Assert.Contains("\"periodPolicy\":[300,660,840,1080]", lines[0]);
        Assert.Contains("\"k\":\"end\"", lines[^1]);
        Assert.Contains($"\"eventLogHash\":\"{rec.EventLogHash:x16}\"", lines[^1]);
        Assert.Contains($"\"stateHash\":\"{rec.StateHash:x16}\"", lines[^1]);
        Assert.Contains($"\"events\":{rec.EventCount}", lines[^1]);
        Assert.Contains($"\"lastTick\":{rec.LastTick}", lines[^1]);
        Assert.InRange(rec.EventCount, 150, 260);
    }

    [Fact]
    public void Golden_EveryTickHasAFrame_SeqContinuous_KeysMatchSpecDeltaSample_NoFloats()
    {
        var rec = Record();
        string[] lines = rec.EventsJsonl.TrimEnd('\n').Split('\n');
        long lastTick = Slice1Scenario.StartTick - 1;
        ulong lastSeq = 0;
        int frames = 0;
        foreach (string line in lines.Skip(1).SkipLast(1))
        {
            using var doc = JsonDocument.Parse(line);
            var r = doc.RootElement;
            Assert.Equal("d", r.GetProperty("k").GetString());
            Assert.Equal(1, r.GetProperty("v").GetInt32());
            Assert.Equal(1, r.GetProperty("street").GetInt32());
            long tick = r.GetProperty("tick").GetInt64();
            Assert.Equal(lastTick + 1, tick);                              // MOI tick co frame (Sec 20.4A: clk luon co mat)
            lastTick = tick;
            Assert.Equal(tick % 1440, r.GetProperty("clk").GetProperty("m").GetInt32());
            Assert.Equal(16, r.GetProperty("h").GetString()!.Length);
            var seq = r.GetProperty("seq");
            var ev = r.GetProperty("ev");
            if (ev.GetArrayLength() == 0) Assert.Equal(0, seq.GetArrayLength());
            else
            {
                Assert.Equal(lastSeq + 1, seq[0].GetUInt64());             // seq lien tuc khong lo (BR-052)
                Assert.Equal(seq[0].GetUInt64() + (ulong)ev.GetArrayLength() - 1, seq[1].GetUInt64());
                lastSeq = seq[1].GetUInt64();
            }
            foreach (var e in ev.EnumerateArray())
            {
                Assert.True(e.GetArrayLength() >= 3);
                Assert.InRange(e[1].GetInt32(), 0, 59);
                foreach (var item in e.EnumerateArray())
                {
                    if (item.ValueKind == JsonValueKind.Number) Assert.True(item.TryGetInt64(out _));
                    else Assert.Equal(JsonValueKind.Array, item.ValueKind);
                }
            }
            var sum = r.GetProperty("sum");
            Assert.True(sum.TryGetProperty("a", out _) && sum.TryGetProperty("b", out _) && sum.TryGetProperty("amb", out _) && sum.TryGetProperty("s", out _));
            frames++;
        }
        Assert.Equal(rec.LastTick - (Slice1Scenario.StartTick - 1), frames);
        Assert.DoesNotContain(".", string.Concat(lines.Skip(1)));
    }

    // ---------------- 2 tien trinh ----------------
    [Fact]
    public void ChildProcessEmitsSliceHashes_OnlyWhenRequestedByParent()
    {
        string? outPath = Environment.GetEnvironmentVariable(ChildOutEnv);
        if (string.IsNullOrEmpty(outPath)) return;
        var r = Record();
        File.WriteAllText(outPath, $"{r.EventLogHash:x16} {r.StateHash:x16} {r.PerTickDigest:x16} {r.EventCount} {r.LastTick}");
    }

    [Fact]
    public async Task SeparateProcess_ProducesSameEventLogHashAndStateHashes_AsThisProcess()
    {
        string testDll = typeof(StreetSliceGoldenTests).Assembly.Location;
        string outPath = Path.Combine(Path.GetTempPath(), $"cp_street_{Environment.ProcessId}_{Stopwatch.GetTimestamp()}.txt");
        try
        {
            var psi = new ProcessStartInfo("dotnet") { RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false };
            psi.ArgumentList.Add("test");
            psi.ArgumentList.Add(testDll);
            psi.ArgumentList.Add("--filter");
            psi.ArgumentList.Add("FullyQualifiedName~ChildProcessEmitsSliceHashes_OnlyWhenRequestedByParent");
            psi.Environment[ChildOutEnv] = outPath;
            using var proc = Process.Start(psi)!;
            Task<string> stdout = proc.StandardOutput.ReadToEndAsync();
            Task<string> stderr = proc.StandardError.ReadToEndAsync();
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(240));
            await proc.WaitForExitAsync(timeout.Token);
            string text = await stdout + await stderr;
            Assert.True(proc.ExitCode == 0, "process con that bai:\n" + text);
            Assert.True(File.Exists(outPath), "process con khong ghi ket qua:\n" + text);

            var r = Record();
            Assert.Equal($"{r.EventLogHash:x16} {r.StateHash:x16} {r.PerTickDigest:x16} {r.EventCount} {r.LastTick}", File.ReadAllText(outPath));
        }
        finally
        {
            if (File.Exists(outPath)) File.Delete(outPath);
        }
    }

    [Fact]
    public void TwoRunsInProcess_SameSeed_SameJsonl_DifferentSeedDiffers()
    {
        Assert.Equal(Record(5).EventsJsonl, Record(5).EventsJsonl);
        Assert.NotEqual(Record(5).EventLogHash, Record(6).EventLogHash);
    }

    // ---------------- CPU / su kien THAT (TC-VS1-PERF-2) ----------------
    [Fact]
    public void Cpu_PerEventAndPerTick_Measured_UnderGenerousBudget()
    {
        var layout = LoadSample();
        var p = StreetParamsFactory.ForFormat(CapitalPulse.Sim.Domain.Fnb.FnbFormat.Beverage);
        var choice = Slice1Scenario.DefaultChoice();

        StreetRig.Run(layout, p, choice, 1, 0, 1440, check: false); // khoi dong (JIT)

        const int days = 30;
        long events = 0;
        var sw = Stopwatch.StartNew();
        for (int d = 0; d < days; d++)
        {
            var run = StreetRig.Run(layout, p, choice, (ulong)(100 + d), 0, 1440, check: false);
            events += run.Events.Count;
        }
        sw.Stop();
        double usPerEvent = sw.Elapsed.TotalMilliseconds * 1000.0 / events;
        double usPerTick = sw.Elapsed.TotalMilliseconds * 1000.0 / (days * 1440);
        output.WriteLine($"CPU THAT: {events} su kien / {days} ngay game; {usPerEvent:F2} us/su kien; {usPerTick:F2} us/tick (gom TimeSystem + hash + gom su kien vao List cua test).");
        Assert.True(events > days * 1000, $"events={events}");
        Assert.True(usPerEvent < 200, $"{usPerEvent} us/su kien vuot ngan sach rong 200 us");
        Assert.True(usPerTick < 1000, $"{usPerTick} us/tick");
    }
}
