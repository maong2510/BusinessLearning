using CapitalPulse.Sim.Application.Ledger;
using CapitalPulse.Sim.Domain.Ledger;
using CapitalPulse.Sim.Domain.Primitives;
using Npgsql;

namespace CapitalPulse.Sim.Infrastructure.Persistence;

/// <summary>
/// Adapter cu the (Npgsql, Postgres thuc) cho port <see cref="ILedgerStore"/> (Dependency Rule 4
/// lop, 04_technical_architecture_spec.md Sec 19 DEC-091) -- noi <c>LedgerSystem</c> (Application,
/// trong-RAM) voi Postgres thuc, dich <see cref="LedgerEvent"/>/<see cref="JournalEntry"/>/
/// <see cref="JournalLine"/> (Domain, bat bien) thanh 1 + 1 + N INSERT dung DUNG schema cua
/// migration 0001-0003 (<c>ledger_event</c>/<c>journal_entry</c>/<c>journal_line</c>) -- CA 3 loai
/// insert nam trong CUNG 1 giao dich Postgres cho 1 lan goi <see cref="AppendAsync"/>: thanh cong
/// het hoac khong co gi duoc ghi (ROLLBACK khi loi).
///
/// <para><b>Thu tu insert trong 1 giao dich</b>: (1) <c>ledger_event</c> (lay <c>event_id</c> tu
/// <c>RETURNING</c>), (2) <c>journal_entry</c> tham chieu <c>(event_id, day_index)</c> vua tao
/// (FK composite <c>fk_journal_entry_event</c>, DEC-094), (3) N dong <c>journal_line</c> tham
/// chieu <c>entry_id</c> vua tao (FK <c>journal_line.entry_id -&gt; journal_entry.entry_id</c>,
/// DEC-094) -- <c>line_no</c> gan theo THU TU cua <see cref="JournalEntry.Lines"/> (1-based, dung
/// thu tu da duoc <c>LedgerSystem</c> xay dung, KHONG sap xep lai).</para>
///
/// <para><b>Pham vi/rang buoc</b>: CHI ho tro <see cref="CurrencyCode.VND"/> -- cac cot <c>*_vnd</c>
/// trong schema la <c>BIGINT</c>, KHONG co cot luu <c>CurrencyCode</c> rieng (dung schema migration
/// 0002, KHONG tu them cot). Nem <see cref="InvalidOperationException"/> NGAY (truoc khi mo giao
/// dich) neu bat ky dong nao trong <paramref name="entry"/> khac VND, tranh am tham ghi sai dong
/// tien xuong DB. KHONG nuot loi: moi <see cref="PostgresException"/> (FK/CHECK/UNIQUE violation,
/// vi du UNIQUE <c>idempotency_key</c> khi goi lai cung orderId -- xem XML doc <c>LedgerSystem</c>)
/// deu duoc ROLLBACK roi throw lai NGUYEN VEN (khong catch-and-ignore), dung yeu cau ban giao.</para>
/// </summary>
public sealed class PostgresLedgerStore : ILedgerStore
{
    private readonly string _connectionString;

    public PostgresLedgerStore(string connectionString)
    {
        _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
    }

    public async Task AppendAsync(LedgerEvent ledgerEvent, JournalEntry entry, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(ledgerEvent);
        ArgumentNullException.ThrowIfNull(entry);
        RequireVnd(entry);

        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync(ct).ConfigureAwait(false);
        await using var tx = await conn.BeginTransactionAsync(ct).ConfigureAwait(false);
        try
        {
            long eventId = await InsertLedgerEventAsync(conn, tx, ledgerEvent, ct).ConfigureAwait(false);
            long entryId = await InsertJournalEntryAsync(conn, tx, eventId, ledgerEvent, entry, ct).ConfigureAwait(false);
            await InsertJournalLinesAsync(conn, tx, entryId, entry.Lines, ct).ConfigureAwait(false);
            await tx.CommitAsync(ct).ConfigureAwait(false);
        }
        catch
        {
            // ROLLBACK ro rang truoc khi throw lai -- transaction/connection se bi dispose ngay sau
            // do (await using), nhung ROLLBACK tuong minh giup loi (neu co) xuat hien tai diem nay
            // thay vi bi an trong Dispose. KHONG nuot exception goc -- "throw;" giu nguyen stack
            // trace, dung yeu cau ban giao "khong am tham nuot loi".
            try { await tx.RollbackAsync(ct).ConfigureAwait(false); } catch { /* ket noi co the da chet, bo qua loi rollback phu */ }
            throw;
        }
    }

    /// <summary>
    /// <b>[VS1.6B, BUG-026]</b> Ghi ca lo (vi du Sale + Cogs + Packaging cua 1 don) trong <b>1 giao dich</b>: thanh cong het hoac ROLLBACK het.
    /// Truoc VS1.6B moi but toan la 1 giao dich rieng: mat ket noi sau Sale =&gt; Sale da COMMIT, lan flush lai bi 23505 o Sale nen Cogs/Packaging
    /// khong bao gio duoc ghi (CM khai cao). Nay: loi o bat ky cap nao (23505, FK, mat ket noi, huy) =&gt; 0 dong cua lo; flush lai ghi du ca don.
    /// Kiem VND cho CA lo TRUOC khi mo giao dich.
    /// </summary>
    public async Task AppendBatchAsync(IReadOnlyList<LedgerAppend> batch, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(batch);
        foreach (var b in batch) { ArgumentNullException.ThrowIfNull(b); RequireVnd(b.Entry); }
        if (batch.Count == 0) return;

        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync(ct).ConfigureAwait(false);
        await using var tx = await conn.BeginTransactionAsync(ct).ConfigureAwait(false);
        try
        {
            foreach (var b in batch)
            {
                long eventId = await InsertLedgerEventAsync(conn, tx, b.Event, ct).ConfigureAwait(false);
                long entryId = await InsertJournalEntryAsync(conn, tx, eventId, b.Event, b.Entry, ct).ConfigureAwait(false);
                await InsertJournalLinesAsync(conn, tx, entryId, b.Entry.Lines, ct).ConfigureAwait(false);
            }
            await tx.CommitAsync(ct).ConfigureAwait(false);
        }
        catch
        {
            try { await tx.RollbackAsync(CancellationToken.None).ConfigureAwait(false); } catch { /* ket noi co the da chet, bo qua loi rollback phu */ }
            throw;
        }
    }

    private static void RequireVnd(JournalEntry entry)
    {
        foreach (var line in entry.Lines)
        {
            if (line.Debit.Currency != CurrencyCode.VND || line.Credit.Currency != CurrencyCode.VND)
            {
                throw new InvalidOperationException(
                    $"PostgresLedgerStore chi ho tro VND (cac cot *_vnd trong schema la BIGINT, " +
                    $"khong co cot CurrencyCode rieng) -- but toan #{entry.EntryId} co dong tai khoan " +
                    $"{line.Account} dong tien {line.Debit.Currency}/{line.Credit.Currency}.");
            }
        }
    }

    private static async Task<long> InsertLedgerEventAsync(
        NpgsqlConnection conn, NpgsqlTransaction tx, LedgerEvent e, CancellationToken ct)
    {
        await using var cmd = new NpgsqlCommand(
            """
            INSERT INTO ledger_event (company_id, tick, day_index, event_type, payload, idempotency_key, created_tick)
            VALUES ($1, $2, $3, $4, $5::jsonb, $6, $2)
            RETURNING event_id;
            """, conn, tx);
        cmd.Parameters.AddWithValue(e.CompanyId);
        cmd.Parameters.AddWithValue(e.Tick);
        cmd.Parameters.AddWithValue(e.DayIndex);
        cmd.Parameters.AddWithValue(e.EventType);
        cmd.Parameters.AddWithValue(e.PayloadJson);
        cmd.Parameters.AddWithValue(e.IdempotencyKey);
        return (long)(await cmd.ExecuteScalarAsync(ct).ConfigureAwait(false))!;
    }

    /// <summary>
    /// <paramref name="e"/>.DayIndex duoc dung lai (denormalize, DUNG schema migration 0002) cho ca
    /// cot <c>journal_entry.day_index</c> -- PHAI khop dung day_index cua chinh ledger_event vua tao
    /// (eventId), neu khong FK composite <c>fk_journal_entry_event</c> se chan (23503). Vi
    /// <paramref name="e"/> va <paramref name="entry"/> duoc <c>LedgerSystem.Build</c> tao ra
    /// tu CUNG 1 tick trong CUNG 1 lan goi, 2 gia tri nay LUON khop.
    /// </summary>
    private static async Task<long> InsertJournalEntryAsync(
        NpgsqlConnection conn, NpgsqlTransaction tx, long eventId, LedgerEvent e, JournalEntry entry, CancellationToken ct)
    {
        await using var cmd = new NpgsqlCommand(
            """
            INSERT INTO journal_entry (event_id, day_index, company_id, tick, memo, total_debit_vnd, total_credit_vnd)
            VALUES ($1, $2, $3, $4, $5, $6, $7)
            RETURNING entry_id;
            """, conn, tx);
        cmd.Parameters.AddWithValue(eventId);
        cmd.Parameters.AddWithValue(e.DayIndex);
        cmd.Parameters.AddWithValue(e.CompanyId);
        cmd.Parameters.AddWithValue(entry.Tick);
        cmd.Parameters.AddWithValue(entry.Memo);
        cmd.Parameters.AddWithValue(entry.TotalDebit.MinorUnits);
        cmd.Parameters.AddWithValue(entry.TotalCredit.MinorUnits);
        return (long)(await cmd.ExecuteScalarAsync(ct).ConfigureAwait(false))!;
    }

    private static async Task InsertJournalLinesAsync(
        NpgsqlConnection conn, NpgsqlTransaction tx, long entryId, IReadOnlyList<JournalLine> lines, CancellationToken ct)
    {
        for (int i = 0; i < lines.Count; i++)
        {
            var line = lines[i];
            await using var cmd = new NpgsqlCommand(
                """
                INSERT INTO journal_line (entry_id, line_no, account_code, debit_vnd, credit_vnd)
                VALUES ($1, $2, $3, $4, $5);
                """, conn, tx);
            cmd.Parameters.AddWithValue(entryId);
            cmd.Parameters.AddWithValue((short)(i + 1));
            cmd.Parameters.AddWithValue((int)line.Account);
            cmd.Parameters.AddWithValue(line.Debit.MinorUnits);
            cmd.Parameters.AddWithValue(line.Credit.MinorUnits);
            await cmd.ExecuteNonQueryAsync(ct).ConfigureAwait(false);
        }
    }
}
