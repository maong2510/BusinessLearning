using CapitalPulse.Sim.Application.Simulation;
using CapitalPulse.Sim.Domain.Simulation;
using CapitalPulse.Sim.Domain.Time;

namespace CapitalPulse.Sim.Tests.Application.Simulation;

/// <summary>
/// Kiem chung toi thieu cho SimulationKernel (04_technical_architecture_spec.md Sec 3.2) voi
/// pipeline duy nhat [TimeSystem] -- dung xac nhan "tick loop chay dung, GameTimestamp chot dung"
/// (chua kiem chung determinism/state hash day du, xem src/README.md "Chua code"/"Rui ro").
/// </summary>
public class SimulationKernelTests
{
    [Fact]
    public void AdvanceTick_FirstCall_MovesFromTickZeroToTickOne()
    {
        var kernel = new SimulationKernel(pipeline: [new TimeSystem()]);

        var state = kernel.AdvanceTick();

        Assert.Equal(1, state.Tick);
        Assert.Equal(GameCalendar.At(1), state.Calendar);
    }

    [Fact]
    public void AdvanceTick_RepeatedCalls_AccumulateTickSequentially()
    {
        var kernel = new SimulationKernel(pipeline: [new TimeSystem()]);

        WorldState last = default;
        for (int i = 0; i < 1500; i++)
            last = kernel.AdvanceTick();

        Assert.Equal(1500, last.Tick);
        Assert.Equal(GameCalendar.At(1500), last.Calendar);
        Assert.Equal(1500, kernel.CurrentState.Tick);
    }

    [Fact]
    public void AdvanceTick_CrossesDayBoundary_CalendarDayIndexIncrements()
    {
        var kernel = new SimulationKernel(pipeline: [new TimeSystem()]);

        WorldState state = default;
        for (int i = 0; i < GameCalendar.TicksPerGameDay + 1; i++)
            state = kernel.AdvanceTick();

        Assert.Equal(1, state.Calendar.DayIndex);
        Assert.Equal(1, state.Calendar.TickOfDay);
    }

    [Fact]
    public void Constructor_EmptyPipeline_Throws()
    {
        Assert.Throws<ArgumentException>(() => new SimulationKernel(pipeline: []));
    }

    [Fact]
    public void Constructor_OptionalClocks_AreExposedButNotRequired()
    {
        var onlineClock = new OnlineShardClock();
        var kernel = new SimulationKernel(pipeline: [new TimeSystem()], onlineShardClock: onlineClock);

        Assert.Same(onlineClock, kernel.OnlineShardClock);
        Assert.Null(kernel.TrainingModeClock);
    }
}
