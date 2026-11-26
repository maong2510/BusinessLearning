namespace CapitalPulse.Sim.Tests.Support;

/// <summary>Tim thu muc ma nguon <c>CapitalPulse.Sim</c> va thu muc <c>config/</c> (goc repo) bang cach di nguoc len tu thu muc chay test.
/// Public de CapitalPulse.Infrastructure.Tests (tham chieu project nay) dung lai.</summary>
public static class RepoPaths
{
    public static string SimProjectDir()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null)
        {
            string candidate = Path.Combine(dir.FullName, "CapitalPulse.Sim", "CapitalPulse.Sim.csproj");
            if (File.Exists(candidate)) return Path.Combine(dir.FullName, "CapitalPulse.Sim");
            dir = dir.Parent;
        }
        throw new DirectoryNotFoundException("Khong tim thay CapitalPulse.Sim tu " + AppContext.BaseDirectory);
    }

    /// <summary>Thu muc golden cua Street (<c>tests/golden/street/</c> o goc repo, Sec 20.13 VS1.3) -- tao neu chua co.</summary>
    public static string GoldenStreetDir()
    {
        string dir = Path.Combine(Directory.GetParent(ConfigDir())!.FullName, "tests", "golden", "street");
        Directory.CreateDirectory(dir);
        return dir;
    }

    /// <summary>Thu muc <c>config/</c> o goc repo (chua streets/, schema/, clock/).</summary>
    public static string ConfigDir()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null)
        {
            string candidate = Path.Combine(dir.FullName, "config", "streets", "sample.street.json");
            if (File.Exists(candidate)) return Path.Combine(dir.FullName, "config");
            dir = dir.Parent;
        }
        throw new DirectoryNotFoundException("Khong tim thay config/streets/sample.street.json tu " + AppContext.BaseDirectory);
    }
}
