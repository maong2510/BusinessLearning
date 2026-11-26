using CapitalPulse.Sim.Infrastructure.Persistence;

namespace CapitalPulse.Infrastructure.Tests;

/// <summary>Integration test THAT cho PostgresMigrationRunner -- xac nhan chay migration 2 lan
/// khong bi loi "doi tuong da ton tai" (idempotent, yeu cau ban giao muc 3).</summary>
public sealed class PostgresMigrationRunnerTests
{
    [Fact]
    public async Task ApplyPendingMigrationsAsync_CalledTwice_SecondCallAppliesNothingNew()
    {
        var connectionString = EnvLocalLoader.GetConnectionString();
        var runner = new PostgresMigrationRunner(connectionString);
        var migrationsDir = PostgresMigrationRunner.ResolveMigrationsDirectory();

        var firstRun = await runner.ApplyPendingMigrationsAsync(migrationsDir);
        var secondRun = await runner.ApplyPendingMigrationsAsync(migrationsDir);

        // Lan 1 co the da ap dung 0-3 file (tuy test nao chay truoc trong cung 1 lan `dotnet test`
        // -- cac test khac trong class PostgresLedgerIntegrationTests cung goi EnsureMigratedAsync).
        // Diem can xac nhan la LAN 2 chay sau LAN 1 LUON tra ve rong -- khong con gi moi de ap dung,
        // va khong throw "relation already exists".
        Assert.Empty(secondRun);
        Assert.True(firstRun.Count <= 3);
    }

    [Fact]
    public void ResolveMigrationsDirectory_FindsDirectoryContainingAllThreeMigrationFiles()
    {
        var dir = PostgresMigrationRunner.ResolveMigrationsDirectory();

        Assert.True(Directory.Exists(dir));
        Assert.True(File.Exists(Path.Combine(dir, "0001_chart_of_accounts.sql")));
        Assert.True(File.Exists(Path.Combine(dir, "0002_ledger_event_sourcing.sql")));
        Assert.True(File.Exists(Path.Combine(dir, "0003_kpi_snapshot.sql")));
    }
}
