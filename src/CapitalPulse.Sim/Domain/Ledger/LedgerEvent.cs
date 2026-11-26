namespace CapitalPulse.Sim.Domain.Ledger;

/// <summary>
/// Value Object dai dien DUNG 1 dong bang <c>ledger_event</c> (04_technical_architecture_spec.md
/// Sec 5.3 "Event sourcing cho Ledger", migration <c>0002_ledger_event_sourcing.sql</c>). Day la
/// NGUON THAT cho moi <see cref="JournalEntry"/> duoc ghi xuong Postgres: quan he 1-1
/// (<c>fk_journal_entry_event</c>) -- 1 LedgerEvent sinh ra DUNG 1 JournalEntry.
///
/// [Pham vi lan nay] Field o day CHI gom dung cac cot BAT BUOC (NOT NULL, khong DEFAULT) cua bang
/// <c>ledger_event</c> ma <see cref="JournalEntry"/>/<see cref="JournalLine"/> KHONG tu co san:
/// <list type="bullet">
/// <item><see cref="CompanyId"/> -- ledger_event co cot nay nhung JournalEntry/JournalLine CO Y
/// KHONG co (DEC-092, Sec 19.2: "Ledger &amp; Accounting" DOC LAP voi aggregate Company, khong
/// tham chieu nguoc). CompanyId chi xuat hien o day, tai bien gioi persist, KHONG lam JournalEntry
/// pha vo bien gioi Bounded Context.</item>
/// <item><see cref="DayIndex"/> -- partition key cua ledger_event (PARTITION BY RANGE), suy tu
/// <see cref="Tick"/> qua <see cref="Domain.Time.GameCalendar.DayIndex"/> (toan hoc thuan, deterministic,
/// khong doc thoi gian thuc).</item>
/// <item><see cref="EventType"/>/<see cref="PayloadJson"/>/<see cref="IdempotencyKey"/> -- chi tiet
/// nghiep vu cua 1 lan ghi so, dung de truy nguyen (payload) va chong trung lap (idempotency key,
/// doi chieu UNIQUE (company_id, day_index, idempotency_key) cua migration 0002).</item>
/// </list>
/// KHONG tu them cot nao ngoai bang goc (cot <c>created_tick</c> cua ledger_event KHONG co field
/// rieng o day -- PostgresLedgerStore dung lai chinh <see cref="Tick"/> cho ca 2 cot, vi pham vi
/// lan nay "post 1 don" khong co khai niem "event duoc tao lai/amend tu tick khac", xem XML doc
/// PostgresLedgerStore).
/// </summary>
public sealed record LedgerEvent(
    int CompanyId,
    int Tick,
    int DayIndex,
    string EventType,
    string PayloadJson,
    string IdempotencyKey);
