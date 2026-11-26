using CapitalPulse.Sim.Application.Ledger;
using CapitalPulse.Sim.Domain.Simulation;

namespace CapitalPulse.Sim.Application.Simulation;

/// <summary>
/// [VS1.6, R-ST-12] Host chia <see cref="LedgerOutbox.DrainAll"/> theo <c>CompanyId</c> roi goi DUNG <see cref="LedgerSystem"/> cua tung company (04 Sec 20.6 "Viec can lam VS1.6"). KHONG sua quy tac mismatch cua
/// <see cref="SimulationKernel.FlushLedgerOutboxAsync"/> (van la lop bao ve cuoi): don cua company khong co LedgerSystem =&gt; vao <c>Failed</c> voi <see cref="LedgerOutboxCompanyMismatchException"/> (skip-and-collect).
/// Thu tu ghi giu DUNG thu tu enqueue (trong va giua cac company). Chay NGOAI tick nong (async, I/O).
/// </summary>
public static class LedgerOutboxRouter
{
    public static async Task<LedgerOutboxFlushResult> FlushByCompanyAsync(LedgerOutbox outbox, IReadOnlyList<LedgerSystem> ledgers, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(outbox);
        ArgumentNullException.ThrowIfNull(ledgers);
        var pending = outbox.DrainAll();
        var succeeded = new List<PendingFnbSale>();
        var failed = new List<LedgerOutboxFlushFailure>();
        foreach (var sale in pending)
        {
            LedgerSystem? ledger = null;
            for (int i = 0; i < ledgers.Count; i++) if (ledgers[i].CompanyId == sale.CompanyId) { ledger = ledgers[i]; break; }
            try
            {
                if (ledger is null) throw new LedgerOutboxCompanyMismatchException(sale.CompanyId, -1, sale.OrderId);
                await ledger.PostFnbSale(checked((int)sale.Tick), sale.OrderId, sale.Channel, sale.Inputs, ct).ConfigureAwait(false);
                succeeded.Add(sale);
            }
            catch (Exception ex)
            {
                failed.Add(new LedgerOutboxFlushFailure(sale, ex));
            }
        }
        return new LedgerOutboxFlushResult(succeeded, failed);
    }
}
