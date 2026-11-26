namespace CapitalPulse.Infrastructure.Tests;

/// <summary>
/// Chi dung cho TEST (khong phai code san xuat/Infrastructure) -- nap connection string Postgres
/// tu bien moi truong <c>CAPITALPULSE_DB_CONNECTION_STRING</c> neu co san (vi du CI set san), hoac
/// doc truc tiep file "src/.env.local" (KHONG commit, xem .gitignore) tren may dev local. KHONG
/// bao gio ghi gia tri doc duoc ra Console/log/exception message -- chi tra ve de Npgsql dung noi
/// bo.
/// </summary>
internal static class EnvLocalLoader
{
    private const string VarName = "CAPITALPULSE_DB_CONNECTION_STRING";

    public static string GetConnectionString()
    {
        var fromEnv = Environment.GetEnvironmentVariable(VarName);
        if (!string.IsNullOrWhiteSpace(fromEnv))
            return fromEnv;

        var envFilePath = FindEnvLocalFile();
        foreach (var rawLine in File.ReadAllLines(envFilePath))
        {
            var line = rawLine.Trim();
            if (line.Length == 0 || line.StartsWith('#'))
                continue;

            var separatorIndex = line.IndexOf('=');
            if (separatorIndex <= 0)
                continue;

            var key = line[..separatorIndex].Trim();
            if (key != VarName)
                continue;

            return line[(separatorIndex + 1)..].Trim();
        }

        throw new InvalidOperationException(
            $"Khong tim thay '{VarName}' trong bien moi truong hoac trong file '{envFilePath}'. " +
            "Xem src/README.md muc 'Chay integration test Infrastructure'.");
    }

    /// <summary>Doi lui tu thu muc chay test (bin/Debug/net10.0/...) len cay thu muc source de tim
    /// "src/.env.local" -- tim bang dau hieu thu muc chua "CapitalPulse.slnx" canh file .env.local.</summary>
    private static string FindEnvLocalFile()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            var candidate = Path.Combine(dir.FullName, ".env.local");
            var slnxMarker = Path.Combine(dir.FullName, "CapitalPulse.slnx");
            if (File.Exists(candidate) && File.Exists(slnxMarker))
                return candidate;
            dir = dir.Parent;
        }

        throw new FileNotFoundException(
            "Khong tim thay 'src/.env.local' (doi lui tu thu muc chay test). " +
            $"AppContext.BaseDirectory = {AppContext.BaseDirectory}. " +
            "File nay KHONG duoc commit -- tao thu cong theo huong dan trong src/README.md neu dang chay o may moi.");
    }
}
