using CapitalPulse.Sim.Application.Ledger;
using CapitalPulse.Sim.Domain.Ledger;

namespace CapitalPulse.Sim.Tests.Application.Ledger;

/// <summary>
/// Fake <see cref="ILedgerStore"/> CHI dung cho <c>CapitalPulse.Sim.Tests</c> (khong noi Postgres
/// thuc, khong can ha tang) -- chi ghi nhan lai moi lan <see cref="AppendAsync"/> vao danh sach
/// trong-RAM, luon thanh cong (<see cref="Task.CompletedTask"/>), de cac test logic nghiep vu thuan
/// (<c>LedgerSystemTests</c>/<c>LedgerSystemIdempotencyTests</c>) khong phu thuoc Postgres.
///
/// [QUAN TRONG -- khac PostgresLedgerStore thuc] Fake nay KHONG tu enforce UNIQUE idempotency_key
/// nhu Postgres migration 0002 (<c>uq_ledger_idem</c>) -- day la ly do
/// <c>LedgerSystemIdempotencyTests.PostFnbSale_CalledTwiceWithSameOrderId_PostsDuplicateLedgerEntries_BUG001</c>
/// VAN con dung (goi lai cung orderId qua fake nay van post trung, dung hanh vi cu da ghi nhan).
/// Bao ve idempotency THAT (chan duoc goi lai) CHI co khi dung <c>PostgresLedgerStore</c> thuc, xem
/// <c>CapitalPulse.Infrastructure.Tests.PostgresLedgerPersistenceIntegrationTests</c>.
/// </summary>
internal sealed class InMemoryLedgerStore : ILedgerStore
{
    public List<(LedgerEvent LedgerEvent, JournalEntry Entry)> Appended { get; } = [];

    public Task AppendAsync(LedgerEvent ledgerEvent, JournalEntry entry, CancellationToken ct = default)
    {
        Appended.Add((ledgerEvent, entry));
        return Task.CompletedTask;
    }
}
