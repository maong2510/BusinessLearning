using CapitalPulse.Sim.Infrastructure.Persistence;
using Npgsql;

namespace CapitalPulse.Infrastructure.Tests;

/// <summary>
/// Integration test THAT ket noi Postgres local (localhost:5432/capitalpulse_dev, role
/// capitalpulse_app -- xem src/.env.local, KHONG mock). Can Postgres 18 local dang chay va 3
/// migration (0001-0003) ap dung duoc -- test tu goi <see cref="PostgresMigrationRunner"/> truoc
/// khi test nen KHONG can chay migration tay truoc.
///
/// <para><b>Muc tieu quan trong nhat</b> (yeu cau ban giao): xac nhan bat bien double-entry
/// (Sum Dr = Sum Cr, Sec 6.4 D-05) duoc bao ve o CA 2 tang -- khong chi o C# (<see
/// cref="Domain.Ledger.JournalEntry"/> da co test rieng o CapitalPulse.Sim.Tests) ma CON o chinh
/// Postgres qua <c>CHECK (total_debit_vnd = total_credit_vnd)</c> (constraint
/// <c>ck_entry_balanced</c>, migration 0002). Neu mot ngay nao do co code Infrastructure khac BO
/// QUA Domain layer va ghi thang xuong DB (bug, khong phai thiet ke dung), DB VAN phai chan duoc.
/// </para>
///
/// <para><b>Don dep du lieu test:</b> tang 1 (ledger_event/journal_entry/journal_line) bi chan
/// UPDATE/DELETE boi trigger <c>reject_mutation()</c> (DEC-094, migration 0002 -- thay cho REVOKE
/// privilege cua luot truoc, xem comment dau file .sql) ap dung cho MOI role, ke ca role so huu
/// bang. Vi vay moi test duoi day dung transaction + ROLLBACK (khong bao gio COMMIT) de khong de
/// lai du lieu test trong DB dev qua nhieu lan chay -- ROLLBACK khong can quyen DELETE/UPDATE va
/// khong kich hoat trigger reject_mutation().</para>
/// </summary>
public sealed class PostgresLedgerIntegrationTests
{
    private static string ConnectionString => EnvLocalLoader.GetConnectionString();

    /// <summary>Chay migration 1 lan truoc tat ca test cua class nay (idempotent -- an toan goi
    /// nhieu lan, xem PostgresMigrationRunner).</summary>
    private static async Task EnsureMigratedAsync()
    {
        var runner = new PostgresMigrationRunner(ConnectionString);
        var migrationsDir = PostgresMigrationRunner.ResolveMigrationsDirectory();
        await runner.ApplyPendingMigrationsAsync(migrationsDir);
    }

    [Fact]
    public async Task ApplyMigrations_InsertHotPotDineInCogsEntry_RoundTripsAndStaysBalanced()
    {
        await EnsureMigratedAsync();

        // Du lieu LAY TU vi du "Quan lau, Dine-in" da dung trong
        // MarginBasedCalculatorTests.HotPotInputs() / LedgerSystemTests
        // (PostFnbSale_HotPot_DineIn_...), 01_economic_model_spec.md Sec 17.3.1:
        //   IngredientCost = 95.000d, WasteRate = 6,5% -> waste = Rate.ApplyTo(95.000, 650bps)
        //   = 6.175d (chia het, khong lam tron). Dr Cogs (95.000) + Dr/gop vao mot dong Cogs ca
        //   phan hao hut (6.175) = 101.175d, Cr InventoryRaw 101.175d -- but toan "Gia von" dung
        //   2 dong (don gian hoa so voi LedgerSystem.PostFnbSale thuc te tach SpoilageExpense
        //   rieng thanh dong thu 3 -- o day CHI de demo ΣDr=ΣCr 2-dong o muc DB, khong phai ban
        //   sao y nguyen cau truc 3-dong cua LedgerSystem).
        const long ingredientCost = 95_000;
        const long waste = 6_175;
        const long cogsTotal = ingredientCost + waste; // 101.175

        await using var conn = new NpgsqlConnection(ConnectionString);
        await conn.OpenAsync();
        await using var tx = await conn.BeginTransactionAsync();
        try
        {
            long eventId = await InsertLedgerEventAsync(conn, tx,
                companyId: 1, tick: 100, dayIndex: 0,
                eventType: "CogsRecognized",
                payloadJson: """{"orderId":"HP-DB-001","menuItem":"Lau thap cam","ingredientCost":95000,"waste":6175}""",
                idempotencyKey: "100:CogsRecognized:HP-DB-001");

            long entryId = await InsertJournalEntryAsync(conn, tx,
                eventId: eventId, dayIndex: 0, companyId: 1, tick: 100,
                memo: "Gia von don #HP-DB-001 (Lau thap cam, dine-in) - Sec 17.3.1",
                totalDebitVnd: cogsTotal, totalCreditVnd: cogsTotal);

            await InsertJournalLineAsync(conn, tx, entryId, lineNo: 1,
                accountCode: 6321 /* Cogs */, debitVnd: cogsTotal, creditVnd: 0);
            await InsertJournalLineAsync(conn, tx, entryId, lineNo: 2,
                accountCode: 1561 /* InventoryRaw */, debitVnd: 0, creditVnd: cogsTotal);

            // ----- SELECT lai xac nhan dung du lieu -----
            await using (var cmd = new NpgsqlCommand(
                "SELECT total_debit_vnd, total_credit_vnd, memo FROM journal_entry WHERE entry_id = $1;", conn, tx))
            {
                cmd.Parameters.AddWithValue(entryId);
                await using var reader = await cmd.ExecuteReaderAsync();
                Assert.True(await reader.ReadAsync());
                Assert.Equal(cogsTotal, reader.GetInt64(0));
                Assert.Equal(cogsTotal, reader.GetInt64(1));
                Assert.Contains("HP-DB-001", reader.GetString(2));
            }

            await using (var cmd = new NpgsqlCommand(
                """
                SELECT COUNT(*), COALESCE(SUM(debit_vnd), 0), COALESCE(SUM(credit_vnd), 0)
                FROM journal_line WHERE entry_id = $1;
                """, conn, tx))
            {
                cmd.Parameters.AddWithValue(entryId);
                await using var reader = await cmd.ExecuteReaderAsync();
                Assert.True(await reader.ReadAsync());
                Assert.Equal(2L, reader.GetInt64(0));          // dung 2 journal_line
                Assert.Equal(cogsTotal, reader.GetInt64(1));   // Sum(debit_vnd)
                Assert.Equal(cogsTotal, reader.GetInt64(2));   // Sum(credit_vnd)
                Assert.Equal(reader.GetInt64(1), reader.GetInt64(2)); // DB-level: Sum Dr = Sum Cr
            }

            // ----- CO TINH insert 1 journal_entry khac LECH Sum Dr != Sum Cr -----
            // Ky vong: Postgres TU CHAN boi CHECK constraint ck_entry_balanced (migration 0002),
            // KHONG phai do code C# chan (o day ta INSERT truc tiep bang SQL thuan, bo qua hoan
            // toan Domain.Ledger.JournalEntry -- gia lap dung truong hop "code Infrastructure
            // khac quen goi qua Domain layer").
            await tx.SaveAsync("before_unbalanced_insert");
            var ex = await Assert.ThrowsAsync<PostgresException>(async () =>
            {
                await InsertJournalEntryAsync(conn, tx,
                    eventId: eventId, dayIndex: 0, companyId: 1, tick: 999,
                    memo: "CO TINH lech No/Co de test ck_entry_balanced tai muc DB",
                    totalDebitVnd: cogsTotal, totalCreditVnd: cogsTotal - 1); // lech 1 dong
            });

            Assert.Equal("23514", ex.SqlState); // 23514 = check_violation (SQLSTATE chuan)
            Assert.Equal("ck_entry_balanced", ex.ConstraintName);

            await tx.RollbackAsync("before_unbalanced_insert");
        }
        finally
        {
            // KHONG COMMIT -- xem XML doc class ve ly do dung ROLLBACK de don dep thay vi DELETE.
            await tx.RollbackAsync();
        }
    }

    [Fact]
    public async Task InsertJournalEntry_WithZeroTotal_IsRejectedByCheckConstraint_ck_entry_nonzero()
    {
        await EnsureMigratedAsync();

        await using var conn = new NpgsqlConnection(ConnectionString);
        await conn.OpenAsync();
        await using var tx = await conn.BeginTransactionAsync();
        try
        {
            long eventId = await InsertLedgerEventAsync(conn, tx,
                companyId: 1, tick: 1, dayIndex: 0,
                eventType: "TestZeroEntry",
                payloadJson: "{}",
                idempotencyKey: "1:TestZeroEntry:zero-check");

            var ex = await Assert.ThrowsAsync<PostgresException>(async () =>
                await InsertJournalEntryAsync(conn, tx, eventId, dayIndex: 0, companyId: 1, tick: 1,
                    memo: "But toan gia tri 0 -- phai bi chan", totalDebitVnd: 0, totalCreditVnd: 0));

            Assert.Equal("23514", ex.SqlState);
            Assert.Equal("ck_entry_nonzero", ex.ConstraintName);
        }
        finally
        {
            await tx.RollbackAsync();
        }
    }

    [Fact]
    public async Task InsertJournalLine_WithBothDebitAndCreditPositive_IsRejectedByCheckConstraint_ck_line_one_side()
    {
        await EnsureMigratedAsync();

        await using var conn = new NpgsqlConnection(ConnectionString);
        await conn.OpenAsync();
        await using var tx = await conn.BeginTransactionAsync();
        try
        {
            long eventId = await InsertLedgerEventAsync(conn, tx,
                companyId: 1, tick: 2, dayIndex: 0,
                eventType: "TestTwoSidedLine",
                payloadJson: "{}",
                idempotencyKey: "2:TestTwoSidedLine:line-check");
            long entryId = await InsertJournalEntryAsync(conn, tx, eventId, dayIndex: 0, companyId: 1, tick: 2,
                memo: "But toan phu de test journal_line 2 ben", totalDebitVnd: 1000, totalCreditVnd: 1000);

            var ex = await Assert.ThrowsAsync<PostgresException>(async () =>
                await InsertJournalLineAsync(conn, tx, entryId, lineNo: 1,
                    accountCode: 1111 /* Cash */, debitVnd: 1000, creditVnd: 1000));

            Assert.Equal("23514", ex.SqlState);
            Assert.Equal("ck_line_one_side", ex.ConstraintName);
        }
        finally
        {
            await tx.RollbackAsync();
        }
    }

    [Fact]
    public async Task InsertLedgerEvent_WithDuplicateIdempotencyKeyForSameCompany_IsRejectedByUniqueConstraint()
    {
        await EnsureMigratedAsync();

        await using var conn = new NpgsqlConnection(ConnectionString);
        await conn.OpenAsync();
        await using var tx = await conn.BeginTransactionAsync();
        try
        {
            const string idemKey = "3:DuplicateCheck:same-key";
            await InsertLedgerEventAsync(conn, tx, companyId: 1, tick: 3, dayIndex: 0,
                eventType: "DuplicateCheck", payloadJson: "{}", idempotencyKey: idemKey);

            var ex = await Assert.ThrowsAsync<PostgresException>(async () =>
                await InsertLedgerEventAsync(conn, tx, companyId: 1, tick: 3, dayIndex: 0,
                    eventType: "DuplicateCheck", payloadJson: "{}", idempotencyKey: idemKey));

            Assert.Equal("23505", ex.SqlState); // 23505 = unique_violation
            // Postgres thuc thi UNIQUE tren bang PARTITION BY bang 1 unique index RIENG tren TUNG
            // partition con (ten tu dong sinh tu ten partition + ten cot, KHONG phai ten constraint
            // "uq_ledger_idem" khai bao tren bang cha) -- da kiem chung thuc te. Ca 2 dong trung
            // idempotency_key o day cung day_index=0 nen cung roi vao 1 partition
            // (ledger_event_dev_month1) va bi chinh unique index CUA PARTITION DO chan. Kiem tra
            // noi dung ten constraint thay vi khop tuyet doi "uq_ledger_idem".
            Assert.Contains("company_id", ex.ConstraintName);
            Assert.Contains("ledger_event_dev_month1", ex.ConstraintName);
        }
        finally
        {
            await tx.RollbackAsync();
        }
    }

    /// <summary>
    /// [DEC-094] Truoc day (REVOKE privilege) test nay ky vong SqlState "42501
    /// insufficient_privilege" -- mot loi QUYEN DB chung, khong phan biet duoc "co y chan immutable"
    /// voi "thieu quyen vi ly do khac". Nay doi sang trigger <c>reject_mutation()</c>: SqlState la
    /// "P0001" (raise_exception mac dinh cua PL/pgSQL, KHONG phai 42501) va message chua ro
    /// "append-only" + ten bang -- ro rang hon nhieu khi doc log loi thuc te.
    /// </summary>
    [Fact]
    public async Task UpdateOrDeleteOnJournalEntry_IsRejectedByTrigger_EnforcingAppendOnlyLedger()
    {
        await EnsureMigratedAsync();

        await using var conn = new NpgsqlConnection(ConnectionString);
        await conn.OpenAsync();
        await using var tx = await conn.BeginTransactionAsync();
        try
        {
            long eventId = await InsertLedgerEventAsync(conn, tx, companyId: 1, tick: 4, dayIndex: 0,
                eventType: "AppendOnlyCheck", payloadJson: "{}", idempotencyKey: "4:AppendOnlyCheck:1");
            long entryId = await InsertJournalEntryAsync(conn, tx, eventId, dayIndex: 0, companyId: 1, tick: 4,
                memo: "But toan de test trigger reject_mutation (DEC-094, Sec 5.3)", totalDebitVnd: 500, totalCreditVnd: 500);

            await tx.SaveAsync("before_update_attempt");
            var updateEx = await Assert.ThrowsAsync<PostgresException>(async () =>
            {
                await using var cmd = new NpgsqlCommand(
                    "UPDATE journal_entry SET memo = 'sua so sau khi ghi' WHERE entry_id = $1;", conn, tx);
                cmd.Parameters.AddWithValue(entryId);
                await cmd.ExecuteNonQueryAsync();
            });

            Assert.Equal("P0001", updateEx.SqlState); // P0001 = raise_exception (PL/pgSQL mac dinh)
            Assert.Contains("append-only", updateEx.MessageText, StringComparison.OrdinalIgnoreCase);
            Assert.Contains("journal_entry", updateEx.MessageText);
            await tx.RollbackAsync("before_update_attempt");

            await tx.SaveAsync("before_delete_attempt");
            var deleteEx = await Assert.ThrowsAsync<PostgresException>(async () =>
            {
                await using var cmd = new NpgsqlCommand(
                    "DELETE FROM journal_entry WHERE entry_id = $1;", conn, tx);
                cmd.Parameters.AddWithValue(entryId);
                await cmd.ExecuteNonQueryAsync();
            });

            Assert.Equal("P0001", deleteEx.SqlState);
            Assert.Contains("append-only", deleteEx.MessageText, StringComparison.OrdinalIgnoreCase);
            await tx.RollbackAsync("before_delete_attempt");
        }
        finally
        {
            await tx.RollbackAsync();
        }
    }

    /// <summary>
    /// [DEC-094] Khoi phuc FK <c>journal_line.entry_id -> journal_entry(entry_id)</c> (truoc day bi
    /// bo vi xung dot voi REVOKE UPDATE -- xem comment dau migration 0002). Insert voi
    /// <c>entry_id</c> KHONG ton tai phai bi FK chan dung nghia (SqlState 23503
    /// foreign_key_violation), KHONG con bi loi quyen 42501 chung nhu truoc.
    /// </summary>
    [Fact]
    public async Task InsertJournalLine_WithNonExistentEntryId_IsRejectedByForeignKeyConstraint()
    {
        await EnsureMigratedAsync();

        await using var conn = new NpgsqlConnection(ConnectionString);
        await conn.OpenAsync();
        await using var tx = await conn.BeginTransactionAsync();
        try
        {
            const long nonExistentEntryId = 9_999_999_999L;

            var ex = await Assert.ThrowsAsync<PostgresException>(async () =>
                await InsertJournalLineAsync(conn, tx, entryId: nonExistentEntryId, lineNo: 1,
                    accountCode: 1111 /* Cash */, debitVnd: 1000, creditVnd: 0));

            Assert.Equal("23503", ex.SqlState); // 23503 = foreign_key_violation
            Assert.Contains("journal_line", ex.ConstraintName ?? string.Empty);
        }
        finally
        {
            await tx.RollbackAsync();
        }
    }

    /// <summary>
    /// [DEC-094] Khoi phuc FK composite <c>journal_entry(event_id, day_index) ->
    /// ledger_event(event_id, day_index)</c>. Insert voi <c>event_id</c> KHONG ton tai (hoac
    /// day_index khong khop dung ledger_event thuc) phai bi FK chan.
    /// </summary>
    [Fact]
    public async Task InsertJournalEntry_WithNonExistentEventId_IsRejectedByForeignKeyConstraint()
    {
        await EnsureMigratedAsync();

        await using var conn = new NpgsqlConnection(ConnectionString);
        await conn.OpenAsync();
        await using var tx = await conn.BeginTransactionAsync();
        try
        {
            const long nonExistentEventId = 9_999_999_999L;

            var ex = await Assert.ThrowsAsync<PostgresException>(async () =>
                await InsertJournalEntryAsync(conn, tx, eventId: nonExistentEventId, dayIndex: 0,
                    companyId: 1, tick: 5, memo: "Entry voi event_id khong ton tai -- phai bi chan",
                    totalDebitVnd: 500, totalCreditVnd: 500));

            Assert.Equal("23503", ex.SqlState); // 23503 = foreign_key_violation
            Assert.Contains("journal_entry", ex.ConstraintName ?? string.Empty);
        }
        finally
        {
            await tx.RollbackAsync();
        }
    }

    private static async Task<long> InsertLedgerEventAsync(
        NpgsqlConnection conn, NpgsqlTransaction tx,
        int companyId, int tick, int dayIndex, string eventType, string payloadJson, string idempotencyKey)
    {
        await using var cmd = new NpgsqlCommand(
            """
            INSERT INTO ledger_event (company_id, tick, day_index, event_type, payload, idempotency_key, created_tick)
            VALUES ($1, $2, $3, $4, $5::jsonb, $6, $2)
            RETURNING event_id;
            """, conn, tx);
        cmd.Parameters.AddWithValue(companyId);
        cmd.Parameters.AddWithValue(tick);
        cmd.Parameters.AddWithValue(dayIndex);
        cmd.Parameters.AddWithValue(eventType);
        cmd.Parameters.AddWithValue(payloadJson);
        cmd.Parameters.AddWithValue(idempotencyKey);
        return (long)(await cmd.ExecuteScalarAsync())!;
    }

    /// <summary>
    /// [DEC-094] <paramref name="dayIndex"/> la cot MOI tren journal_entry (denormalize tu
    /// ledger_event) -- BAT BUOC phai KHOP dung day_index cua ledger_event tham chieu boi
    /// <paramref name="eventId"/>, neu khong FK composite <c>fk_journal_entry_event</c> se chan
    /// (23503), xem migration 0002.
    /// </summary>
    private static async Task<long> InsertJournalEntryAsync(
        NpgsqlConnection conn, NpgsqlTransaction tx,
        long eventId, int dayIndex, int companyId, int tick, string memo, long totalDebitVnd, long totalCreditVnd)
    {
        await using var cmd = new NpgsqlCommand(
            """
            INSERT INTO journal_entry (event_id, day_index, company_id, tick, memo, total_debit_vnd, total_credit_vnd)
            VALUES ($1, $2, $3, $4, $5, $6, $7)
            RETURNING entry_id;
            """, conn, tx);
        cmd.Parameters.AddWithValue(eventId);
        cmd.Parameters.AddWithValue(dayIndex);
        cmd.Parameters.AddWithValue(companyId);
        cmd.Parameters.AddWithValue(tick);
        cmd.Parameters.AddWithValue(memo);
        cmd.Parameters.AddWithValue(totalDebitVnd);
        cmd.Parameters.AddWithValue(totalCreditVnd);
        return (long)(await cmd.ExecuteScalarAsync())!;
    }

    private static async Task InsertJournalLineAsync(
        NpgsqlConnection conn, NpgsqlTransaction tx,
        long entryId, short lineNo, int accountCode, long debitVnd, long creditVnd)
    {
        await using var cmd = new NpgsqlCommand(
            """
            INSERT INTO journal_line (entry_id, line_no, account_code, debit_vnd, credit_vnd)
            VALUES ($1, $2, $3, $4, $5);
            """, conn, tx);
        cmd.Parameters.AddWithValue(entryId);
        cmd.Parameters.AddWithValue(lineNo);
        cmd.Parameters.AddWithValue(accountCode);
        cmd.Parameters.AddWithValue(debitVnd);
        cmd.Parameters.AddWithValue(creditVnd);
        await cmd.ExecuteNonQueryAsync();
    }
}
