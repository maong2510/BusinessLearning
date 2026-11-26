namespace CapitalPulse.Presentation.Shared;

/// <summary>
/// Nap connection string Postgres cho Presentation (console demo HOAC Gateway API) -- cung co che voi
/// <c>CapitalPulse.Infrastructure.Tests/EnvLocalLoader.cs</c> (bien moi truong
/// <c>CAPITALPULSE_DB_CONNECTION_STRING</c> neu co, hoac doc truc tiep "src/.env.local" tren may dev
/// local, KHONG commit file do -- xem .gitignore). KHONG dung lai class cua Infrastructure.Tests vi
/// class do la <c>internal</c> trong 1 project TEST (khong phai API cong khai de Presentation tham
/// chieu) -- lop nay tu co 1 ban sao nho, cung logic, giu dung Dependency Rule (Presentation khong nen
/// ProjectReference toi 1 project *.Tests).
///
/// <para><b>[CHUYEN TU CapitalPulse.Demo/DemoEnvLoader.cs, Brief #08/DEC-101 bo sung]</b> Doi ten tu
/// <c>DemoEnvLoader</c> sang <c>EnvLoader</c> va chuyen sang <c>CapitalPulse.Presentation.Shared</c> vi
/// Gateway cung can doc dung 1 connection string nay -- khong con "chi danh cho Demo".</para>
/// </summary>
public static class EnvLoader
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
            "Xem src/CapitalPulse.Demo/README.md hoac src/CapitalPulse.Gateway/README.md muc " +
            "'Yeu cau truoc khi chay'.");
    }

    /// <summary>Doi lui tu thu muc chay (bin/Debug/net10.0/...) len cay thu muc source de tim
    /// "src/.env.local" -- tim bang dau hieu thu muc chua "CapitalPulse.slnx" canh file .env.local
    /// (cung thuat toan voi PostgresMigrationRunner.ResolveMigrationsDirectory).</summary>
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
            "Khong tim thay 'src/.env.local' (doi lui tu thu muc chay). " +
            $"AppContext.BaseDirectory = {AppContext.BaseDirectory}. " +
            "File nay KHONG duoc commit -- tao thu cong theo huong dan trong README.md.");
    }
}
