using CapitalPulse.Sim.Application.Simulation;
using CapitalPulse.Sim.Domain.Ordering;
using CapitalPulse.Sim.Domain.Simulation;
using CapitalPulse.Sim.Tests.Domain.Economics;

namespace CapitalPulse.Sim.Tests.Domain.Simulation;

/// <summary>
/// Kiem chung <see cref="FnbOrderSystem"/> -- ISimSystem THAT dau tien noi vao pipeline (xem XML doc
/// class, giai quyet rui ro #3 cua src/README.md "CHUA co ISimSystem that nao enqueue"). Doi chieu
/// 2 hanh vi chinh: (1) chuyen DUNG <see cref="FnbOrderCommand"/> thanh <see cref="PendingFnbSale"/>
/// voi Tick = ctx.Tick CUA TICK XU LY (khong phai tick luc Enqueue); (2) FnbOrderQueue duoc rut sach
/// sau Execute, giong mau <c>CapitalPulse.Sim.Tests.Application.Simulation.LedgerOutboxPipelineTests</c>
/// da kiem chung cho LedgerOutbox.
/// </summary>
public class FnbOrderSystemTests
{
    [Fact]
    public void Execute_EmptyQueue_DoesNothing_LedgerOutboxStaysEmpty()
    {
        var orderQueue = new FnbOrderQueue();
        var ledgerOutbox = new LedgerOutbox();
        var sut = new FnbOrderSystem(orderQueue, ledgerOutbox);
        var state = new WorldState();
        var ctx = new TickContext(Tick: 1, TickOfDay: 1, DayIndex: 0);

        sut.Execute(ref state, in ctx);

        Assert.Equal(0, ledgerOutbox.PendingCount);
    }

    [Fact]
    public void Execute_OneQueuedCommand_EnqueuesMatchingPendingFnbSale_WithTickOfExecuteCall()
    {
        var orderQueue = new FnbOrderQueue();
        var ledgerOutbox = new LedgerOutbox();
        var sut = new FnbOrderSystem(orderQueue, ledgerOutbox);
        var inputs = MarginBasedCalculatorTests.HotPotInputs();

        // Enqueue luc "truoc tick 7" -- FnbOrderCommand KHONG mang Tick, system phai tu gan ctx.Tick
        // CUA LAN EXECUTE NAY (7), khong phai tick nao khac.
        orderQueue.Enqueue(new FnbOrderCommand(CompanyId: 42, OrderId: "ORD-1", OrderChannel.Delivery, inputs));

        var state = new WorldState();
        var ctx = new TickContext(Tick: 7, TickOfDay: 7, DayIndex: 0);
        sut.Execute(ref state, in ctx);

        Assert.Equal(1, ledgerOutbox.PendingCount);
        var drained = ledgerOutbox.DrainAll();
        Assert.Equal(42, drained[0].CompanyId);
        Assert.Equal(7, drained[0].Tick);
        Assert.Equal("ORD-1", drained[0].OrderId);
        Assert.Equal(OrderChannel.Delivery, drained[0].Channel);
        Assert.Equal(inputs, drained[0].Inputs);
    }

    [Fact]
    public void Execute_MultipleQueuedCommands_PreservesEnqueueOrder_AndDrainsQueueCompletely()
    {
        var orderQueue = new FnbOrderQueue();
        var ledgerOutbox = new LedgerOutbox();
        var sut = new FnbOrderSystem(orderQueue, ledgerOutbox);
        var inputs = MarginBasedCalculatorTests.HotPotInputs();

        for (int i = 0; i < 3; i++)
            orderQueue.Enqueue(new FnbOrderCommand(CompanyId: 1, OrderId: $"ORD-{i}", OrderChannel.DineIn, inputs));

        Assert.Equal(3, orderQueue.PendingCount);

        var state = new WorldState();
        var ctx = new TickContext(Tick: 10, TickOfDay: 10, DayIndex: 0);
        sut.Execute(ref state, in ctx);

        // Hang doi lenh da duoc rut SACH (khong con lenh cu nam lai cho tick sau).
        Assert.Equal(0, orderQueue.PendingCount);

        var drained = ledgerOutbox.DrainAll();
        Assert.Equal(3, drained.Count);
        for (int i = 0; i < 3; i++)
            Assert.Equal($"ORD-{i}", drained[i].OrderId);
    }

    [Fact]
    public void AdvanceTick_ThroughSimulationKernel_CommandQueuedBeforeTick_LandsInLedgerOutbox_WithKernelsNextTick()
    {
        // Kiem chung o muc Kernel (giong LedgerOutboxPipelineTests) -- xac nhan FnbOrderSystem hoat
        // dong dung trong 1 pipeline THAT [TimeSystem, FnbOrderSystem], AdvanceTick van hoan toan
        // dong bo (khong await nao ca).
        var ledgerOutbox = new LedgerOutbox();
        var orderQueue = new FnbOrderQueue();
        var inputs = MarginBasedCalculatorTests.StreetSnackInputs();
        var pipeline = new ISimSystem[] { new TimeSystem(), new FnbOrderSystem(orderQueue, ledgerOutbox) };
        var kernel = new SimulationKernel(pipeline, ledgerOutbox: ledgerOutbox);

        // Enqueue TRUOC khi goi AdvanceTick dau tien -- lenh nay phai duoc xu ly O DUNG tick ke tiep
        // cua kernel (tick 1, vi kernel bat dau tu Tick=0).
        orderQueue.Enqueue(new FnbOrderCommand(CompanyId: 99, OrderId: "ORD-A", OrderChannel.Takeaway, inputs));

        kernel.AdvanceTick();
        kernel.AdvanceTick(); // tick thu 2 khong co lenh nao -- khong duoc enqueue them

        Assert.Equal(1, ledgerOutbox.PendingCount);
        var drained = ledgerOutbox.DrainAll();
        Assert.Equal(1, drained[0].Tick);
        Assert.Equal(99, drained[0].CompanyId);
        Assert.Equal("ORD-A", drained[0].OrderId);
        Assert.Equal(OrderChannel.Takeaway, drained[0].Channel);
    }
}
