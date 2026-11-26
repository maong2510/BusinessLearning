using CapitalPulse.Sim.Application.Ledger;
using CapitalPulse.Sim.Application.Simulation;
using CapitalPulse.Sim.Domain.Economics;
using CapitalPulse.Sim.Domain.Ledger;
using CapitalPulse.Sim.Domain.Ordering;
using CapitalPulse.Sim.Domain.Simulation;
using CapitalPulse.Sim.Tests.Application.Ledger;
using CapitalPulse.Sim.Tests.Domain.Economics;

namespace CapitalPulse.Sim.Tests.Application.Simulation;

/// <summary>
/// Kiem chung nua sau cua Outbox Pattern (xem src/README.md muc "Noi LedgerSystem vao tick loop"):
/// <see cref="SimulationKernel.FlushLedgerOutboxAsync"/> goi THAT <c>LedgerSystem.PostFnbSale</c>
/// (async) cho tung <see cref="PendingFnbSale"/> trong <see cref="LedgerOutbox"/>, dung chinh sach
/// loi "skip-and-collect" (xem XML doc <see cref="LedgerOutboxFlushResult"/>/
/// <see cref="SimulationKernel.FlushLedgerOutboxAsync"/>).
/// </summary>
public class LedgerOutboxFlushTests
{
    private const int CompanyId = 777;

    /// <summary>Fake <see cref="ILedgerStore"/> MO PHONG dung hanh vi UNIQUE
    /// <c>(company_id, day_index, idempotency_key)</c> thuc su cua <c>PostgresLedgerStore</c>/migration
    /// 0002 (DEC-095/BR-045) -- KHAC <see cref="InMemoryLedgerStore"/> (fake KHONG enforce uniqueness,
    /// dung rieng de tai hien BUG-001) -- fake nay CO enforce, de test duoc chinh sach loi
    /// "skip-and-collect" cua <see cref="SimulationKernel.FlushLedgerOutboxAsync"/> MA KHONG can noi
    /// Postgres thuc (xem rieng <c>CapitalPulse.Infrastructure.Tests</c> cho integration test THAT).</summary>
    private sealed class UniqueEnforcingInMemoryLedgerStore : ILedgerStore
    {
        private readonly HashSet<(int CompanyId, int DayIndex, string IdempotencyKey)> _seenKeys = [];
        public List<(LedgerEvent LedgerEvent, JournalEntry Entry)> Appended { get; } = [];

        public Task AppendAsync(LedgerEvent ledgerEvent, JournalEntry entry, CancellationToken ct = default)
        {
            var key = (ledgerEvent.CompanyId, ledgerEvent.DayIndex, ledgerEvent.IdempotencyKey);
            if (!_seenKeys.Add(key))
            {
                throw new InvalidOperationException(
                    $"Trung idempotency_key '{ledgerEvent.IdempotencyKey}' cho company {ledgerEvent.CompanyId} " +
                    $"ngay {ledgerEvent.DayIndex} -- mo phong UNIQUE constraint (company_id, day_index, " +
                    "idempotency_key) cua migration 0002, dung theo hop dong DEC-095/BR-045.");
            }

            Appended.Add((ledgerEvent, entry));
            return Task.CompletedTask;
        }
    }

    [Fact]
    public async Task FlushLedgerOutboxAsync_AllItemsValid_PostsEveryPendingSale_AndEmptiesOutbox()
    {
        var store = new InMemoryLedgerStore();
        var calculator = new MarginBasedCalculator();
        var ledgerSystem = new LedgerSystem(calculator, store, CompanyId);
        var outbox = new LedgerOutbox();
        var kernel = new SimulationKernel(pipeline: [new TimeSystem()], ledgerOutbox: outbox);
        var inputs = MarginBasedCalculatorTests.HotPotInputs();

        outbox.Enqueue(new PendingFnbSale(CompanyId, 10, "ORD-FLUSH-1", OrderChannel.DineIn, inputs));
        outbox.Enqueue(new PendingFnbSale(CompanyId, 11, "ORD-FLUSH-2", OrderChannel.DineIn, inputs));
        Assert.Equal(2, outbox.PendingCount);

        var result = await kernel.FlushLedgerOutboxAsync(ledgerSystem);

        Assert.Equal(2, result.Succeeded.Count);
        Assert.Empty(result.Failed);
        Assert.Equal(0, outbox.PendingCount); // DrainAll da xoa sach outbox trong lan flush nay.

        // HotPot DineIn: 2 but toan/don (Sale, Cogs -- khong bao bi) x 2 don = 4.
        Assert.Equal(4, ledgerSystem.Entries.Count);
        Assert.Equal(4, store.Appended.Count);
    }

    [Fact]
    public async Task FlushLedgerOutboxAsync_OneItemFailsWithDuplicateIdempotencyKey_OtherItemsStillProcessed_SkipAndCollectPolicy()
    {
        var store = new UniqueEnforcingInMemoryLedgerStore();
        var calculator = new MarginBasedCalculator();
        var ledgerSystem = new LedgerSystem(calculator, store, CompanyId);
        var outbox = new LedgerOutbox();
        var kernel = new SimulationKernel(pipeline: [new TimeSystem()], ledgerOutbox: outbox);
        var inputs = MarginBasedCalculatorTests.HotPotInputs();

        // Item 1: don hop le "ORD-DUP" tick 10.
        outbox.Enqueue(new PendingFnbSale(CompanyId, 10, "ORD-DUP", OrderChannel.DineIn, inputs));
        // Item 2: CUNG orderId "ORD-DUP", tick 11 (CUNG ngay game, dayIndex=0) -- mo phong 1 doi don
        // hang goi lai (vi du client retry) -- PHAI loi ngay but toan "Sale" dau tien (UNIQUE
        // idempotency_key), dung DEC-095/BR-045.
        outbox.Enqueue(new PendingFnbSale(CompanyId, 11, "ORD-DUP", OrderChannel.DineIn, inputs));
        // Item 3: don hop le KHAC "ORD-OK", tick 12 -- PHAI VAN duoc xu ly du item 2 da loi (chinh
        // sach "skip-and-collect", KHONG fail-fast).
        outbox.Enqueue(new PendingFnbSale(CompanyId, 12, "ORD-OK", OrderChannel.DineIn, inputs));
        Assert.Equal(3, outbox.PendingCount);

        var result = await kernel.FlushLedgerOutboxAsync(ledgerSystem);

        Assert.Equal(0, outbox.PendingCount); // outbox van duoc drain het, du co item loi.

        Assert.Equal(2, result.Succeeded.Count); // ORD-DUP (lan dau) + ORD-OK.
        Assert.Equal("ORD-DUP", result.Succeeded[0].OrderId);
        Assert.Equal(10, result.Succeeded[0].Tick);
        Assert.Equal("ORD-OK", result.Succeeded[1].OrderId);

        Assert.Single(result.Failed); // item 2 (ORD-DUP lap lai tick 11) duy nhat bi loi.
        Assert.Equal("ORD-DUP", result.Failed[0].Sale.OrderId);
        Assert.Equal(11, result.Failed[0].Sale.Tick);
        Assert.IsType<InvalidOperationException>(result.Failed[0].Error);

        // Ledger trong-RAM: CHI 4 entries (2 don hop le x 2 but toan/don -- Sale+Cogs) -- item 2 loi
        // KHONG de lai dau vet nao (PostInternal chi them vao _entries SAU KHI AppendAsync thanh cong,
        // xem XML doc LedgerSystem.PostInternal).
        Assert.Equal(4, ledgerSystem.Entries.Count);
    }
}
