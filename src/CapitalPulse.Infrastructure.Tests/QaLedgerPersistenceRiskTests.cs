using CapitalPulse.Sim.Application.Ledger;
using CapitalPulse.Sim.Domain.Economics;
using CapitalPulse.Sim.Domain.Ledger;
using CapitalPulse.Sim.Domain.Ordering;
using CapitalPulse.Sim.Domain.Primitives;
using CapitalPulse.Sim.Domain.Time;
using CapitalPulse.Sim.Infrastructure.Persistence;
using CapitalPulse.Sim.Tests.Domain.Economics;
using Npgsql;

namespace CapitalPulse.Infrastructure.Tests;

/// <summary>
/// QA — test MỚI, không lặp lại test Tech Lead đã viết trong
/// <see cref="PostgresLedgerPersistenceIntegrationTests"/>. Tập trung vào 2 rủi ro Tech Lead tự khai
/// trong src/README.md mục "MỚI LƯỢT NÀY — đóng vòng Clean Architecture" / "Rủi ro đã biết":
/// <list type="number">
/// <item>Rủi ro #3 (Infrastructure): <c>PostgresLedgerStore.AppendAsync</c> thực hiện 1+1+N INSERT
/// trong 1 transaction — test này buộc INSERT thất bại Ở GIỮA (bước thứ 3, journal_line, do FK
/// account_code không tồn tại) và xác nhận TOÀN BỘ transaction rollback sạch (không sót
/// ledger_event/journal_entry "mồ côi" không có journal_line tương ứng) — bằng SELECT COUNT thật.</item>
/// <item>Race condition thật: 2 <c>LedgerSystem</c>/<c>PostgresLedgerStore</c> độc lập (giả lập 2
/// instance SimHost/API server khác nhau cùng xử lý 1 request retry đồng thời) gọi
/// <c>PostFnbSale</c> cùng lúc với CÙNG <c>orderId</c> — xác nhận UNIQUE
/// (company_id, day_index, idempotency_key) vẫn chặn đúng dù chạy song song thật (không dùng mock
/// lock/semaphore nào ở tầng C# để "giả" race — dựa hoàn toàn vào Postgres tự serialize).</item>
/// </list>
/// </summary>
public sealed class QaLedgerPersistenceRiskTests : IAsyncLifetime
{
    private static string ConnectionString => EnvLocalLoader.GetConnectionString();

    private readonly List<int> _companyIdsToCleanUp = [];
    private static int s_nextCompanyId = 950_000; // khoang RIENG, khac voi PostgresLedgerPersistenceIntegrationTests (>=900_000) de khong dung companyId giua 2 class test.

    public Task InitializeAsync()
    {
        var runner = new PostgresMigrationRunner(ConnectionString);
        var migrationsDir = PostgresMigrationRunner.ResolveMigrationsDirectory();
        return runner.ApplyPendingMigrationsAsync(migrationsDir);
    }

    public async Task DisposeAsync()
    {
        foreach (var companyId in _companyIdsToCleanUp)
            await CleanUpTestDataAsync(companyId);
    }

    private int NextTestCompanyId()
    {
        int id = Interlocked.Increment(ref s_nextCompanyId);
        _companyIdsToCleanUp.Add(id);
        return id;
    }

    /// <summary>
    /// BUG-002 (QA, Major): <c>PostgresLedgerStore.AppendAsync</c> KHÔNG kiểm tra trước (pre-flight)
    /// rằng mọi <see cref="AccountCode"/> trong <see cref="JournalEntry.Lines"/> tồn tại trong bảng
    /// `account` — lỗi chỉ phát hiện RA Ở BƯỚC INSERT journal_line (bước thứ 3 trong transaction, SAU
    /// khi đã INSERT thành công ledger_event + journal_entry bên trong CÙNG transaction đó). Test này
    /// xác nhận: dù lỗi xảy ra ở bước cuối, ROLLBACK vẫn cuốn sạch TOÀN BỘ (0 ledger_event, 0
    /// journal_entry, 0 journal_line còn sót cho company_id này) — PostgresLedgerStore XỬ LÝ ĐÚNG,
    /// không để lại bản ghi "mồ côi" vi phạm bất biến 1 LedgerEvent &lt;-&gt; 1 JournalEntry. KHÔNG
    /// phải lỗi transaction — ghi nhận ở đây để minh chứng hành vi đúng đã được kiểm chứng THẬT (trước
    /// khi test này, hành vi rollback atomic của PostgresLedgerStore CHƯA có test nào buộc lỗi xảy ra
    /// Ở GIỮA transaction, test cũ của Tech Lead chỉ test lỗi xảy ra ngay bước 1/Sale do UNIQUE).
    /// </summary>
    [Fact]
    public async Task AppendAsync_JournalLineReferencesNonExistentAccountCode_RollsBackEntireTransaction_NoPartialRowsPersisted()
    {
        int companyId = NextTestCompanyId();
        var store = new PostgresLedgerStore(ConnectionString);
        const int tick = 500;
        int dayIndex = checked((int)GameCalendar.DayIndex(tick));
        var ledgerEvent = new LedgerEvent(
            companyId, tick, dayIndex, "QaRollbackCheck", "{}", $"qa-rollback-{companyId}");

        // (AccountCode)999999 KHONG nam trong 46 tai khoan nap san o migration 0001 (xem
        // 0001_chart_of_accounts.sql) -- cast tu do (bo qua enum C# that su khong co gia tri nay) de
        // mo phong 1 JournalLine mang AccountCode khong hop le ma van qua duoc constructor cua
        // JournalEntry (constructor CHI kiem Sum Dr = Sum Cr, KHONG kiem AccountCode co hop le hay
        // khong -- do la dieu QA phat hien: khong co validation nay o tang Domain/Application, chi
        // co FK o tang DB bat duoc).
        const AccountCode invalidAccount = (AccountCode)999999;
        JournalLine[] lines =
        [
            JournalLine.Dr(invalidAccount, Money.Of(1_000, CurrencyCode.VND)),
            JournalLine.Cr(AccountCode.Cash, Money.Of(1_000, CurrencyCode.VND)),
        ];
        var entry = new JournalEntry(entryId: 1, tick, "QA rollback check - invalid account code", lines);

        var ex = await Assert.ThrowsAsync<PostgresException>(() => store.AppendAsync(ledgerEvent, entry));
        Assert.Equal("23503", ex.SqlState); // foreign_key_violation: journal_line.account_code -> account(account_code)

        await using var conn = new NpgsqlConnection(ConnectionString);
        await conn.OpenAsync();

        // Buoc 1 (ledger_event) va buoc 2 (journal_entry) cua CHINH lan goi nay DA insert thanh cong
        // TRUOC KHI buoc 3 (journal_line) that bai -- neu PostgresLedgerStore KHONG rollback dung,
        // se con sot 1 ledger_event + 1 journal_entry "mo coi" (khong co journal_line nao). Test nay
        // xac nhan KHONG con sot gi ca.
        await using (var cmd = new NpgsqlCommand("SELECT COUNT(*) FROM ledger_event WHERE company_id = $1;", conn))
        {
            cmd.Parameters.AddWithValue(companyId);
            Assert.Equal(0L, (long)(await cmd.ExecuteScalarAsync())!);
        }
        await using (var cmd = new NpgsqlCommand("SELECT COUNT(*) FROM journal_entry WHERE company_id = $1;", conn))
        {
            cmd.Parameters.AddWithValue(companyId);
            Assert.Equal(0L, (long)(await cmd.ExecuteScalarAsync())!);
        }
        await using (var cmd = new NpgsqlCommand(
            """
            SELECT COUNT(*) FROM journal_line jl JOIN journal_entry je ON je.entry_id = jl.entry_id
            WHERE je.company_id = $1;
            """, conn))
        {
            cmd.Parameters.AddWithValue(companyId);
            Assert.Equal(0L, (long)(await cmd.ExecuteScalarAsync())!);
        }
    }

    /// <summary>
    /// Race condition THẬT (không mock/giả lock) — 2 <see cref="LedgerSystem"/> độc lập (2
    /// <see cref="PostgresLedgerStore"/> độc lập, 2 connection Postgres độc lập) gọi
    /// <see cref="LedgerSystem.PostFnbSale"/> ĐỒNG THỜI với CÙNG <c>orderId</c>/<c>tick</c> — mô
    /// phỏng 2 instance SimHost/API server khác nhau cùng xử lý 1 request client retry song song
    /// (ví dụ load balancer gửi trùng request). Xác nhận: KHÔNG có race window nào khiến CẢ 2 cùng
    /// thành công — luôn đúng 1 thắng/1 bị UNIQUE chặn, dù chạy thật song song (Postgres tự serialize
    /// qua unique index, không dựa vào bất kỳ lock ở tầng C#).
    /// </summary>
    [Fact]
    public async Task PostFnbSale_TwoConcurrentLedgerSystemInstances_SameOrderId_RealPostgresUniqueConstraint_ExactlyOneWins()
    {
        int companyId = NextTestCompanyId();
        var calculator = new MarginBasedCalculator();
        var inputs = MarginBasedCalculatorTests.HotPotInputs();
        const string orderId = "HP-RACE-001";
        const int tick = 600;

        var ledgerA = new LedgerSystem(calculator, new PostgresLedgerStore(ConnectionString), companyId);
        var ledgerB = new LedgerSystem(calculator, new PostgresLedgerStore(ConnectionString), companyId);

        Task<RaceOutcome> taskA = RunAsync(ledgerA);
        Task<RaceOutcome> taskB = RunAsync(ledgerB);
        RaceOutcome[] outcomes = await Task.WhenAll(taskA, taskB);

        int successCount = outcomes.Count(o => o.Succeeded);
        int uniqueViolationCount = outcomes.Count(o => !o.Succeeded && o.SqlState == "23505");

        // DUNG 1 thanh cong, DUNG 1 bi chan boi UNIQUE -- KHONG duoc ca 2 cung thanh cong (race
        // window lach qua UNIQUE) va KHONG duoc ca 2 cung that bai vi ly do khac (loi ha tang khac).
        Assert.Equal(1, successCount);
        Assert.Equal(1, uniqueViolationCount);

        await using var conn = new NpgsqlConnection(ConnectionString);
        await conn.OpenAsync();

        // SELECT COUNT THAT xac nhan dung 1 BO (2 but toan Sale+Cogs cua HotPot DineIn) duoc ghi --
        // khong phai 4 (ca 2 lan cung thanh cong) va khong phai 0 (ca 2 lan cung that bai sai cach).
        await using (var cmd = new NpgsqlCommand("SELECT COUNT(*) FROM journal_entry WHERE company_id = $1;", conn))
        {
            cmd.Parameters.AddWithValue(companyId);
            Assert.Equal(2L, (long)(await cmd.ExecuteScalarAsync())!);
        }
        await using (var cmd = new NpgsqlCommand("SELECT COUNT(*) FROM ledger_event WHERE company_id = $1;", conn))
        {
            cmd.Parameters.AddWithValue(companyId);
            Assert.Equal(2L, (long)(await cmd.ExecuteScalarAsync())!);
        }

        async Task<RaceOutcome> RunAsync(LedgerSystem ledger)
        {
            try
            {
                var entries = await ledger.PostFnbSale(tick, orderId, OrderChannel.DineIn, inputs);
                return new RaceOutcome(true, entries.Count, null);
            }
            catch (PostgresException ex)
            {
                return new RaceOutcome(false, 0, ex.SqlState);
            }
        }
    }

    private sealed record RaceOutcome(bool Succeeded, int EntryCount, string? SqlState);

    /// <summary>Giong cach don dep cua <see cref="PostgresLedgerPersistenceIntegrationTests"/> (tam
    /// tat trigger reject_mutation(), DELETE dung pham vi companyId, bat lai, COMMIT) -- CHI dung cho
    /// don dep du lieu TEST, KHONG BAO GIO ap dung cho du lieu san xuat (xem src/README.md).</summary>
    private static async Task CleanUpTestDataAsync(int companyId)
    {
        await using var conn = new NpgsqlConnection(ConnectionString);
        await conn.OpenAsync();
        await using var tx = await conn.BeginTransactionAsync();
        try
        {
            await ExecAsync(conn, tx, "ALTER TABLE journal_line DISABLE TRIGGER trg_journal_line_no_mutation;");
            await ExecAsync(conn, tx, "ALTER TABLE journal_entry DISABLE TRIGGER trg_journal_entry_no_mutation;");
            await ExecAsync(conn, tx, "ALTER TABLE ledger_event DISABLE TRIGGER trg_ledger_event_no_mutation;");

            await ExecAsync(conn, tx,
                """
                DELETE FROM journal_line WHERE entry_id IN (
                    SELECT entry_id FROM journal_entry WHERE company_id = $1
                );
                """, companyId);
            await ExecAsync(conn, tx, "DELETE FROM journal_entry WHERE company_id = $1;", companyId);
            await ExecAsync(conn, tx, "DELETE FROM ledger_event WHERE company_id = $1;", companyId);

            await ExecAsync(conn, tx, "ALTER TABLE journal_line ENABLE TRIGGER trg_journal_line_no_mutation;");
            await ExecAsync(conn, tx, "ALTER TABLE journal_entry ENABLE TRIGGER trg_journal_entry_no_mutation;");
            await ExecAsync(conn, tx, "ALTER TABLE ledger_event ENABLE TRIGGER trg_ledger_event_no_mutation;");

            await tx.CommitAsync();
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    private static async Task ExecAsync(NpgsqlConnection conn, NpgsqlTransaction tx, string sql, object? param = null)
    {
        await using var cmd = new NpgsqlCommand(sql, conn, tx);
        if (param is not null)
            cmd.Parameters.AddWithValue(param);
        await cmd.ExecuteNonQueryAsync();
    }
}
