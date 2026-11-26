using CapitalPulse.Sim.Application.Ledger;
using CapitalPulse.Sim.Application.Street;
using CapitalPulse.Sim.Domain.Economics;
using CapitalPulse.Sim.Domain.Ledger;
using CapitalPulse.Sim.Domain.Ordering;
using CapitalPulse.Sim.Domain.Street;
using CapitalPulse.Sim.Tests.Support;

namespace CapitalPulse.Sim.Tests.Application.Ledger;

/// <summary>[VS1.6B, BUG-026] Hop dong: <see cref="LedgerSystem.PostFnbSale"/> giao CA DON cho store trong DUNG 1 lan <see cref="ILedgerStore.AppendBatchAsync"/>; loi =&gt; <c>Entries</c> khong doi.</summary>
public class LedgerAtomicBatchTests
{
    private sealed class BatchRecorder(bool fail) : ILedgerStore
    {
        public List<IReadOnlyList<LedgerAppend>> Batches { get; } = [];
        public int SingleCalls { get; private set; }
        public Task AppendAsync(LedgerEvent ledgerEvent, JournalEntry entry, CancellationToken ct = default) { SingleCalls++; return Task.CompletedTask; }
        public Task AppendBatchAsync(IReadOnlyList<LedgerAppend> batch, CancellationToken ct = default)
        {
            Batches.Add(batch);
            return fail ? Task.FromException(new IOException("mat ket noi (gia lap)")) : Task.CompletedTask;
        }
    }

    [Theory]
    [InlineData(OrderChannel.DineIn, 2)]
    [InlineData(OrderChannel.Takeaway, 3)]
    public async Task PostFnbSale_OneAtomicBatchPerOrder_KeysSaleCogsPackaging_FailureLeavesNoEntries(OrderChannel ch, int expected)
    {
        var layout = StreetRig.Layout();
        var inputs = FixedStorefrontMenu.ForAll(layout, 960_620, StorefrontCostSheet.BeverageFixture).InputsFor(layout.Storefronts[0].Id, 1, ch, PaymentMethod.Qr, 50_000, 1);

        var ok = new BatchRecorder(fail: false);
        var ledger = new LedgerSystem(new MarginBasedCalculator(), ok, 960_620);
        var posted = await ledger.PostFnbSale(5, "1-0-7", ch, inputs);
        var batch = Assert.Single(ok.Batches);
        Assert.Equal(0, ok.SingleCalls);
        Assert.Equal(expected, batch.Count);
        Assert.Equal(expected, posted.Count);
        Assert.Equal(new[] { "1-0-7:Sale", "1-0-7:Cogs", "1-0-7:Packaging" }.Take(expected), batch.Select(b => b.Event.IdempotencyKey));
        Assert.All(batch, b => Assert.Equal(b.Entry.TotalDebit, b.Entry.TotalCredit));
        Assert.Equal(expected, ledger.Entries.Count);

        var bad = new BatchRecorder(fail: true);
        var ledger2 = new LedgerSystem(new MarginBasedCalculator(), bad, 960_620);
        await Assert.ThrowsAsync<IOException>(() => ledger2.PostFnbSale(5, "1-0-7", ch, inputs));
        Assert.Empty(ledger2.Entries);
    }
}
