using CapitalPulse.Sim.Application.Simulation;
using CapitalPulse.Sim.Domain.Economics;
using CapitalPulse.Sim.Domain.Ordering;
using CapitalPulse.Sim.Domain.Primitives;
using CapitalPulse.Sim.Domain.Simulation;
using CapitalPulse.Sim.Tests.Domain.Economics;

namespace CapitalPulse.Sim.Tests.Application.Simulation;

/// <summary>
/// Kiem chung nua dau cua Outbox Pattern (xem src/README.md muc "Noi LedgerSystem vao tick loop"):
/// 1 <see cref="ISimSystem"/> GIA lap (<see cref="FakeFnbOrderCloseSystem"/>) enqueue vai
/// <see cref="PendingFnbSale"/> MOI tick vao <see cref="LedgerOutbox"/> dung chung voi
/// <see cref="SimulationKernel"/> -- xac nhan <see cref="SimulationKernel.AdvanceTick"/> VAN hoan
/// toan dong bo (khong await/Task nao ca, khong block) qua NHIEU tick, va outbox TICH LUY DUNG (theo
/// dung thu tu) KHONG tu flush (KHONG bi I/O/async xen vao AdvanceTick).
/// </summary>
public class LedgerOutboxPipelineTests
{
    /// <summary>Fake system GIA LAP "1 OrderSystem/FnbCloseSystem chot don hang" -- moi lan Execute
    /// enqueue DUNG 1 PendingFnbSale co OrderId gan theo tick hien tai (dong bo, khong I/O, dung
    /// luat ISimSystem).</summary>
    private sealed class FakeFnbOrderCloseSystem(LedgerOutbox outbox, int companyId, ChannelCmInputs inputs)
        : ISimSystem
    {
        public void Execute(ref WorldState state, in TickContext ctx)
        {
            outbox.Enqueue(new PendingFnbSale(
                companyId, ctx.Tick, $"ORD-{ctx.Tick}", OrderChannel.DineIn, inputs));
        }
    }

    [Fact]
    public void AdvanceTick_FakeSystemEnqueuesPendingSales_AcrossMultipleTicks_OutboxAccumulatesInOrder_WithoutBlocking()
    {
        var outbox = new LedgerOutbox();
        var inputs = MarginBasedCalculatorTests.HotPotInputs();
        var pipeline = new ISimSystem[]
        {
            new TimeSystem(),
            new FakeFnbOrderCloseSystem(outbox, companyId: 42, inputs),
        };
        var kernel = new SimulationKernel(pipeline, ledgerOutbox: outbox);

        // 5 lan AdvanceTick LIEN TIEP, HOAN TOAN DONG BO (khong co await o day ca) -- day chinh la
        // minh chung "tick loop khong bi block" (neu co I/O/await xen vao, code sau se khong compile
        // duoc neu khong co 'async', va se khong con la 1 vong for dong bo don gian nhu the nay).
        for (int i = 0; i < 5; i++)
            kernel.AdvanceTick();

        Assert.Equal(5, outbox.PendingCount);
        Assert.Same(outbox, kernel.LedgerOutbox);

        var drained = outbox.DrainAll();
        Assert.Equal(5, drained.Count);
        // Dung THU TU da enqueue (tick 1..5), xac nhan DrainAll KHONG sap xep lai (D-06 determinism).
        for (int i = 0; i < 5; i++)
        {
            Assert.Equal(42, drained[i].CompanyId);
            Assert.Equal(i + 1, drained[i].Tick);
            Assert.Equal($"ORD-{i + 1}", drained[i].OrderId);
        }

        // DrainAll da xoa sach outbox.
        Assert.Equal(0, outbox.PendingCount);
    }

    [Fact]
    public void Constructor_NoLedgerOutboxPassed_CreatesOwnEmptyOutbox()
    {
        // Pipeline hien tai production CHI co [TimeSystem] (khong system nao can outbox) -- xac nhan
        // Kernel KHONG throw neu khong truyen ledgerOutbox, tu tao 1 instance RIENG rong.
        var kernel = new SimulationKernel(pipeline: [new TimeSystem()]);

        Assert.NotNull(kernel.LedgerOutbox);
        Assert.Equal(0, kernel.LedgerOutbox.PendingCount);

        kernel.AdvanceTick();

        Assert.Equal(0, kernel.LedgerOutbox.PendingCount);
    }
}
