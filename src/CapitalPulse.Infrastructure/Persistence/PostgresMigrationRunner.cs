using Npgsql;

namespace CapitalPulse.Sim.Infrastructure.Persistence;

/// <summary>
/// Chay cac file migration .sql thuan (khong dung EF Core migration DSL -- xem ly do chon o
/// CapitalPulse.Infrastructure.csproj) theo DUNG thu tu ten file ("0001_...", "0002_...", ...),
/// ghi lai file da ap dung vao bang <c>schema_migrations</c> de chay lai nhieu lan khong bi loi
/// "doi tuong da ton tai" (idempotent theo dung quy uoc cua skill capital-pulse-architecture --
/// tuy skill khong noi rieng ve migration, day la convention pho bien tuong tu).
///
/// <para><b>Lop Infrastructure</b> (04_technical_architecture_spec.md Sec 19, DEC-091): class nay
/// la adapter cu the (Postgres/Npgsql) -- KHONG chua business rule, KHONG duoc Domain/Application
/// cua CapitalPulse.Sim tham chieu nguoc lai.</para>
/// </summary>
public sealed class PostgresMigrationRunner
{
    private readonly string _connectionString;

    public PostgresMigrationRunner(string connectionString)
    {
        _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
    }

    /// <summary>
    /// Tim thu muc "Migrations" canh assembly nay (truong hop CopyToOutputDirectory hoat dong), hoac
    /// doi lui len cay thu muc source de tim "CapitalPulse.Infrastructure/Migrations" (truong hop
    /// chay tu bin/obj cua mot project khac tham chieu toi, vi du CapitalPulse.Infrastructure.Tests,
    /// ma MSBuild khong lan truyen None CopyToOutputDirectory qua ProjectReference).
    /// </summary>
    public static string ResolveMigrationsDirectory()
    {
        var besideAssembly = Path.Combine(AppContext.BaseDirectory, "Migrations");
        if (Directory.Exists(besideAssembly) && Directory.EnumerateFiles(besideAssembly, "*.sql").Any())
            return besideAssembly;

        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            var probe = Path.Combine(dir.FullName, "CapitalPulse.Infrastructure", "Migrations");
            if (Directory.Exists(probe) && Directory.EnumerateFiles(probe, "*.sql").Any())
                return probe;
            dir = dir.Parent;
        }

        throw new DirectoryNotFoundException(
            "Khong tim thay thu muc Migrations (da thu canh assembly va doi lui cay thu muc source). " +
            $"AppContext.BaseDirectory = {AppContext.BaseDirectory}");
    }

    /// <summary>
    /// Ap dung tat ca migration CHUA chay (so voi bang schema_migrations), theo dung thu tu ten
    /// file (sap xep chuoi, dua vao tien to so "0001_", "0002_"...). Tra ve danh sach ten file DA
    /// ap dung trong lan goi nay (rong neu khong co gi moi).
    /// </summary>
    public async Task<IReadOnlyList<string>> ApplyPendingMigrationsAsync(
        string migrationsDirectory, CancellationToken ct = default)
    {
        if (!Directory.Exists(migrationsDirectory))
            throw new DirectoryNotFoundException($"Khong tim thay thu muc migration: {migrationsDirectory}");

        var files = Directory.EnumerateFiles(migrationsDirectory, "*.sql")
            .OrderBy(f => Path.GetFileName(f), StringComparer.Ordinal)
            .ToList();

        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync(ct);

        await EnsureSchemaMigrationsTableAsync(conn, ct);

        var alreadyApplied = await LoadAppliedMigrationsAsync(conn, ct);
        var appliedThisRun = new List<string>();

        foreach (var filePath in files)
        {
            var fileName = Path.GetFileName(filePath);
            if (alreadyApplied.Contains(fileName))
                continue;

            var sql = await File.ReadAllTextAsync(filePath, ct);

            await using var tx = await conn.BeginTransactionAsync(ct);
            try
            {
                await using (var cmd = new NpgsqlCommand(sql, conn, tx))
                {
                    cmd.CommandTimeout = 60;
                    await cmd.ExecuteNonQueryAsync(ct);
                }

                await using (var recordCmd = new NpgsqlCommand(
                    "INSERT INTO schema_migrations (filename) VALUES ($1);", conn, tx))
                {
                    recordCmd.Parameters.AddWithValue(fileName);
                    await recordCmd.ExecuteNonQueryAsync(ct);
                }

                await tx.CommitAsync(ct);
                appliedThisRun.Add(fileName);
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync(ct);
                throw new InvalidOperationException(
                    $"Migration '{fileName}' loi, da ROLLBACK, cac migration truoc van giu nguyen trang thai da commit. " +
                    $"Chi tiet: {ex.Message}", ex);
            }
        }

        return appliedThisRun;
    }

    private static async Task EnsureSchemaMigrationsTableAsync(NpgsqlConnection conn, CancellationToken ct)
    {
        const string ddl = """
            CREATE TABLE IF NOT EXISTS schema_migrations (
                filename    TEXT PRIMARY KEY,
                applied_at  TIMESTAMPTZ NOT NULL DEFAULT now()
            );
            """;
        await using var cmd = new NpgsqlCommand(ddl, conn);
        await cmd.ExecuteNonQueryAsync(ct);
    }

    private static async Task<HashSet<string>> LoadAppliedMigrationsAsync(NpgsqlConnection conn, CancellationToken ct)
    {
        var result = new HashSet<string>(StringComparer.Ordinal);
        await using var cmd = new NpgsqlCommand("SELECT filename FROM schema_migrations;", conn);
        await using var reader = await cmd.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
            result.Add(reader.GetString(0));
        return result;
    }
}
