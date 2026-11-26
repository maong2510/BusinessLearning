using CapitalPulse.Sim.Domain.Ledger;

namespace CapitalPulse.Sim.Application.Ledger;

/// <summary>
/// Port (04_technical_architecture_spec.md Sec 19 DEC-091, Dependency Rule 4 lop) ma Application
/// layer cua bounded context "Ledger &amp; Accounting" can de PERSIST THAT mot but toan -- Domain/
/// Application KHONG duoc biet Postgres/Npgsql la gi (interface nay KHONG reference bat ky thu vien
/// cu the nao). Implementation cu the (<c>PostgresLedgerStore</c>) nam o
/// <c>CapitalPulse.Infrastructure</c>, duoc inject vao <see cref="LedgerSystem"/> qua constructor
/// (Dependency Inversion -- Application dinh nghia interface, Infrastructure implement, KHONG
/// nguoc lai).
///
/// <para><b>Hop dong bat bien (yeu cau ban giao)</b>: 1 lan goi <see cref="AppendAsync"/> = 1
/// <see cref="LedgerEvent"/> + 1 <see cref="JournalEntry"/> (voi TOAN BO <see cref="JournalLine"/>
/// cua no) duoc ghi NGUYEN TU trong CUNG 1 giao dich DB -- thanh cong het hoac khong co gi duoc ghi
/// (rollback). KHONG duoc nuot loi: neu DB tu choi (vi du FK/CHECK/UNIQUE violation du logic C# da
/// dung -- xem PostgresLedgerIntegrationTests da co), implementation PHAI de exception noi len cho
/// <see cref="LedgerSystem"/>/caller biet NGAY, KHONG duoc catch-and-ignore. Day la tang bao ve THEM
/// (khac voi guard CM trong-RAM da co) -- bao ve "khong am tham ghi so thieu/sai xuong DB thuc".
/// </para>
/// </summary>
public interface ILedgerStore
{
    /// <remarks>
    /// <b>Hop dong uniqueness (DEC-095/BR-045, <c>03_functional_spec_backlog.md</c> v1.6 — BA da
    /// nghiem thu PASS gói Ledger/Postgres voi dieu kien theo doi nay):</b> MOI implementation dung
    /// cho production/staging (môi trường co TU 1 player that tro len) PHAI tu enforce uniqueness
    /// theo <c>(companyId, dayIndex, idempotencyKey)</c> (hoac tuong duong) — xem
    /// <see cref="LedgerEvent.CompanyId"/>/<see cref="LedgerEvent.DayIndex"/>/
    /// <see cref="LedgerEvent.IdempotencyKey"/>. Day la trach nhiem HOP DONG cua tang Infrastructure
    /// (<c>PostgresLedgerStore</c> enforce bang UNIQUE <c>(company_id, day_index, idempotency_key)</c>
    /// cua migration 0002), KHONG phai invariant cua <see cref="LedgerSystem"/>/Application (DEC-095
    /// — <see cref="LedgerSystem"/> CO Y khong tu kiem tra trong-RAM "orderId nay da post chua").
    /// Implementation KHONG tu enforce duoc dieu nay (vi du fake/in-memory nhu
    /// <c>InMemoryLedgerStore</c> dung cho unit test) **KHONG DUOC dung ngoai pham vi test** — goi
    /// lai cung idempotencyKey qua 1 implementation nhu vay se ghi trung bút toan (BUG-001 o muc
    /// trong-RAM, xem <c>LedgerSystemIdempotencyTests</c>), vi pham bat bien tai chinh "khong tao/mat
    /// tien ngoai ledger" cua dieu le QA.
    /// </remarks>
    Task AppendAsync(LedgerEvent ledgerEvent, JournalEntry entry, CancellationToken ct = default);

    /// <summary>
    /// <b>[VS1.6B, BUG-026]</b> Ghi NHIEU cap (event, entry) cua CUNG 1 nghiep vu (vi du 1 don ban: Sale + Cogs + Packaging) <b>nguyen tu</b>:
    /// thanh cong het hoac KHONG co cap nao duoc ghi. Day la hop dong ma <see cref="LedgerSystem.PostFnbSale"/> dung tu VS1.6B, de "mat ket noi giua
    /// 2 but toan" khong con de lai don ghi do dang (Sale co, Cogs/Packaging khong) ma lan phat lai bi UNIQUE chan vinh vien.
    /// <para>Mac dinh (cho fake/in-memory trong test): goi lan luot <see cref="AppendAsync"/> -- KHONG nguyen tu. Moi implementation dung ngoai test
    /// (<c>PostgresLedgerStore</c>) <b>PHAI</b> ghi de bang 1 giao dich DB duy nhat. Loi (vi du 23505 o bat ky cap nao) noi len nguyen ven.</para>
    /// </summary>
    async Task AppendBatchAsync(IReadOnlyList<LedgerAppend> batch, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(batch);
        foreach (var b in batch) await AppendAsync(b.Event, b.Entry, ct).ConfigureAwait(false);
    }
}

/// <summary>1 cap (<see cref="LedgerEvent"/>, <see cref="JournalEntry"/>) trong 1 lo ghi nguyen tu (<see cref="ILedgerStore.AppendBatchAsync"/>).</summary>
public sealed record LedgerAppend(LedgerEvent Event, JournalEntry Entry);
