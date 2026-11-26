using CapitalPulse.Presentation.Shared.Street;
using CapitalPulse.Sim.Application.Street;
using CapitalPulse.Sim.Domain.Fnb;
using CapitalPulse.Sim.Domain.Street;
using CapitalPulse.Sim.Tests.Support;

namespace CapitalPulse.Infrastructure.Tests;

/// <summary>
/// VS1.4 tieu chi (1): <b>P-SNAP</b> -- <c>Fold(Snapshot(t0), Deltas(t0..t1)) == Snapshot(t1)</c> property <b>10.000 buoc</b> (04 Sec 20.8.5): moi buoc = 1 frame duoc fold roi so
/// canonical JSON cua <see cref="StreetViewReducer"/> (C#) voi snapshot do SERVER dung tu <c>StreetState</c>. Cung kiem tu-kiem (<c>sum</c>, seq) va <c>ClientDesync</c>.
/// </summary>
public class StreetViewReducerTests
{
    private static StreetViewReducer FoldFromStart(SliceRecording rec, Action<long, StreetViewReducer>? check = null)
    {
        var reducer = new StreetViewReducer();
        foreach (string line in rec.EventLines)
        {
            var (kind, hello, frame) = StreetFrameReader.Parse(line);
            if (kind == "hello") reducer.ApplyHello(hello!);
            else if (kind == "d")
            {
                reducer.ApplyFrame(frame!);
                check?.Invoke(frame!.Tick, reducer);
            }
        }
        return reducer;
    }

    private static long CheckRecording(SliceRecording rec, int keyframeEvery = 90)
    {
        long steps = 0;
        var byTick = rec.Snapshots.Select((s, i) => (s.Tick, s.SnapshotJson, Obj: rec.SnapshotObjects[i])).ToDictionary(x => x.Tick);

        // (a) Fold tu hello: moi tick == snapshot server
        FoldFromStart(rec, (tick, r) =>
        {
            Assert.Equal(byTick[tick].SnapshotJson, r.ToSnapshot().ToCanonicalJson());
            steps++;
        });

        // (b) Fold tu KEYFRAME: Fold(Snapshot(t0), Deltas(t0..t1)) == Snapshot(t1) cho moi t1 > t0
        var frames = rec.EventLines.Skip(1).SkipLast(1).Select(l => StreetFrameReader.Parse(l).Frame!).ToList();
        for (int k = 0; k < frames.Count; k += keyframeEvery)
        {
            var reducer = StreetViewReducer.FromSnapshot(rec.SnapshotObjects[k]);
            Assert.Equal(rec.Snapshots[k].SnapshotJson, reducer.ToSnapshot().ToCanonicalJson());   // round-trip Snapshot -> state -> Snapshot
            for (int t = k + 1; t < frames.Count; t++)
            {
                reducer.ApplyFrame(frames[t]);
                Assert.Equal(rec.Snapshots[t].SnapshotJson, reducer.ToSnapshot().ToCanonicalJson());
                steps++;
            }
        }
        return steps;
    }

    [Fact]
    public void PSnap_Slice1_FoldFromStartAndFromKeyframes_EqualsServerSnapshotEveryTick()
    {
        var rec = StreetSliceGoldenTests.Record();
        long steps = CheckRecording(rec, 30);
        Assert.True(steps > 500, $"steps={steps}");
    }

    [Fact]
    public void PSnap_TenThousandSteps_AcrossSlice_StressLowSeats_TwoStores_ManySeeds()
    {
        long steps = 0;
        // 1) slice mac dinh nhieu seed
        for (ulong seed = 1; seed <= 6; seed++) steps += CheckRecording(SliceRecorder.Run(StreetSliceGoldenTests.LoadSample(), seed), 15);

        // 2) tai cao + it ghe (Eco 18.9.2-5: 14 ghe, I = 5000): hang doi, balk, WaitingSeat, kien nhan, mang di
        var stress = TestLayouts.Custom(seats: 14, intentPerDay: 5000);
        var sp = StreetParamsFactory.ForFormat(FnbFormat.Beverage) with { DemandWindow = (960, 1200) };
        for (ulong seed = 21; seed < 25; seed++) steps += CheckRecording(SliceRecorder.Run(stress, seed, sp, 4000), 40);

        // 3) hai quan, quay cham -> tim lai sau balk
        var two = TestLayouts.TwoStores(intentPerDay: 3000);
        var tp = StreetParamsFactory.ForFormat(FnbFormat.Beverage) with { DemandWindow = (960, 1020), OrderServiceSec = 120 };
        steps += CheckRecording(SliceRecorder.Run(two, 7, tp, 4000), 60);

        // 4) Lau (AfterDwell) 18:00
        var hot = TestLayouts.Custom(format: "HotPot", openMin: 660, closeMin: 1380);
        Assert.True(steps >= 0);
        long before = steps;
        steps += CheckRecording(SliceRecorder.Run(hot, 9, StreetParamsFactory.ForFormat(FnbFormat.HotPot) with { DemandWindow = (960, 1005) }, 4000), 40);
        Assert.True(steps > before);

        Assert.True(steps >= 10_000, $"P-SNAP chi kiem {steps} buoc (< 10.000)");
    }

    [Fact]
    public void Reducer_DetectsSequenceGap_AndSumMismatch_AsClientDesync()
    {
        var rec = StreetSliceGoldenTests.Record();
        var frames = rec.EventLines.Skip(1).SkipLast(1).Select(l => StreetFrameReader.Parse(l).Frame!).ToList();
        var hello = StreetFrameReader.Parse(rec.EventLines[0]).Hello!;

        // lo seq: bo frame dau co su kien
        var r1 = new StreetViewReducer(); r1.ApplyHello(hello);
        var withEvents = frames.Where(f => f.Events.Count > 0).ToList();
        Assert.Throws<ClientDesyncException>(() => { r1.ApplyFrame(withEvents[1]); });

        // sum lech: sua sum.a
        var r2 = new StreetViewReducer(); r2.ApplyHello(hello);
        r2.ApplyFrame(frames[0]);
        var bad = frames[1] with { Sum = frames[1].Sum with { Active = 99 } };
        Assert.Throws<ClientDesyncException>(() => r2.ApplyFrame(bad));
    }

    [Fact]
    public void ReducerHasNoCameraOrAvatarDependency_Dec151_Rule10()
    {
        // Rao chan #10 (Sec 20.10): reducer khong biet camera/avatar/ViewState.
        string src = File.ReadAllText(Path.Combine(RepoPaths.SimProjectDir(), "..", "CapitalPulse.Presentation.Shared", "Street", "StreetViewReducer.cs"));
        foreach (string banned in new[] { "Avatar", "Fpp", "Tpp", "CameraPose", "ViewState(", "Camera" })
            Assert.DoesNotContain(banned, src.Replace("ToViewState", ""));
    }

    [Fact]
    public void ServerSnapshot_ViewStates_AreOnlyTheDocumentedSet_AndSeatOnlyWhenSeated()
    {
        var rec = StreetSliceGoldenTests.Record();
        foreach (var s in rec.SnapshotObjects)
            foreach (var a in s.Agents)
            {
                Assert.Contains(a.State, new[] { 1, 3, 5, 6, 7, 8, 9 });
                Assert.Equal(a.State == 7, a.SeatId > 0);
                Assert.Equal(120, a.Speed);
                Assert.NotNull(a.Walk);
            }
    }
}
