using CapitalPulse.Sim.Application.Simulation;
using CapitalPulse.Sim.Domain.Simulation;

namespace CapitalPulse.Sim.Tests.Application.Simulation;

/// <summary>
/// QA — bo sung test CHUA co trong ban giao Tech Lead: xac nhan <see cref="SimulationKernel"/> goi
/// nhieu <see cref="ISimSystem"/> ĐÚNG THỨ TỰ da khai bao trong pipeline (Sec 3.3 "mot system chi
/// duoc doc output cua system dung truoc no trong cung tick"). README tu khai rui ro #4: lan nay
/// chi co 1 system thuc (TimeSystem) nen CHUA co test nay -- dung 2 ISimSystem GIA (fake) de kiem
/// thu rieng hanh vi dieu phoi cua Kernel, KHONG phu thuoc vao co bao nhieu system kinh te thuc da
/// code (tach biet concern "Kernel dieu phoi dung thu tu" voi "co du system kinh te").
/// </summary>
public class SimulationKernelPipelineOrderTests
{
    /// <summary>Fake system ghi lai (ten system, tick hien tai luc Execute) vao list dung chung --
    /// cach don gian nhat de quan sat THU TU goi ma khong can sua WorldState (pham vi lan nay WorldState
    /// chi co Tick/Calendar).</summary>
    private sealed class RecordingSystem(string name, List<(string Name, long Tick)> log) : ISimSystem
    {
        public void Execute(ref WorldState state, in TickContext ctx) => log.Add((name, ctx.Tick));
    }

    [Fact]
    public void AdvanceTick_MultipleSystems_ExecuteInDeclaredPipelineOrder_EveryTick()
    {
        var log = new List<(string Name, long Tick)>();
        var timeSystem = new TimeSystem(); // system THUC, system duy nhat chot WorldState.Tick
        var systemB = new RecordingSystem("B", log);
        var systemC = new RecordingSystem("C", log);

        // Khai bao pipeline theo thu tu TimeSystem -> B -> C (TimeSystem PHAI dung truoc, dung Sec
        // 3.3 Phase A #1 -- xem test rieng ben duoi ve hau qua neu KHONG co system nao chot Tick).
        var kernel = new SimulationKernel(pipeline: [timeSystem, systemB, systemC]);

        kernel.AdvanceTick(); // tick 1
        kernel.AdvanceTick(); // tick 2

        Assert.Equal(4, log.Count); // 2 fake system x 2 tick (TimeSystem khong tu ghi vao log)
        Assert.Equal(
            new[] { ("B", 1L), ("C", 1L), ("B", 2L), ("C", 2L) },
            log);
    }

    /// <summary>
    /// [GHI NHAN MOI — khong co trong goi ban giao] <see cref="SimulationKernel"/> KHONG co bo dem
    /// tick noi bo rieng: no tinh <c>nextTick = _state.Tick + 1</c> tu CHINH WorldState.Tick da
    /// duoc pipeline COMMIT tu tick truoc. Neu pipeline KHONG chua bat ky system nao ghi lai
    /// <c>state.Tick</c> (vi du quen them TimeSystem, hoac mot pipeline chi gom system kinh te
    /// chua lam), <c>AdvanceTick()</c> se LAP LAI tick=1 MOI LAN GOI (khong tien len), va KHONG co
    /// canh bao/exception nao bao hieu dieu nay -- loi sai cau hinh se im lang gay dung tick/
    /// determinism. Day la rui ro kien truc nen ghi nhan ben canh rui ro #3/#4 da khai bao trong
    /// README (SimulationKernel moi co 1 system thuc) -- muc do: Medium (chua xay ra trong pham vi
    /// ban giao vi pipeline production hien tai LUON co TimeSystem, nhung se tai hien ngay khi them
    /// system thu 2 ma quen dat TimeSystem dung vi tri/dung tham chieu).
    /// </summary>
    [Fact]
    public void AdvanceTick_PipelineWithoutAnySystemCommittingTick_TickNeverAdvances_ArchitecturalRiskFinding()
    {
        var log = new List<(string Name, long Tick)>();
        var fakeOnly = new RecordingSystem("Fake", log);
        var kernel = new SimulationKernel(pipeline: [fakeOnly]); // CO Y quen TimeSystem

        kernel.AdvanceTick();
        kernel.AdvanceTick();
        kernel.AdvanceTick();

        // Hanh vi THUC TE: ctx.Tick luon = 1 vi WorldState.Tick khong bao gio duoc fake system ghi
        // lai -- xac nhan dung phat hien (khong phai de fix o day, Tech Lead can bo sung guard).
        Assert.Equal(new[] { ("Fake", 1L), ("Fake", 1L), ("Fake", 1L) }, log);
        Assert.Equal(0, kernel.CurrentState.Tick); // WorldState.Tick cong khai van dung o 0 mai
    }

    [Fact]
    public void AdvanceTick_TimeSystemBeforeFakeSystem_FakeSystemSeesCommittedCalendar()
    {
        // Xac nhan dung "mot system chi duoc doc output cua system dung truoc no" -- dat TimeSystem
        // (system thuc, system #1) truoc 1 fake system doc lai WorldState.Calendar da duoc chot.
        GameTimestampReader? observed = null;
        var readerSystem = new CalendarReadingSystem(ts => observed = ts);

        var kernel = new SimulationKernel(pipeline: [new TimeSystem(), readerSystem]);

        var state = kernel.AdvanceTick();

        Assert.NotNull(observed);
        Assert.Equal(state.Calendar, observed!.Value.Calendar);
        Assert.Equal(state.Tick, observed!.Value.Tick);
    }

    private readonly record struct GameTimestampReader(long Tick, CapitalPulse.Sim.Domain.Time.GameTimestamp Calendar);

    private sealed class CalendarReadingSystem(Action<GameTimestampReader> onExecute) : ISimSystem
    {
        public void Execute(ref WorldState state, in TickContext ctx) =>
            onExecute(new GameTimestampReader(state.Tick, state.Calendar));
    }
}
