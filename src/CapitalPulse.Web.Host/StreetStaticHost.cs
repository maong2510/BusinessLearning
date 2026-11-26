using Microsoft.Extensions.FileProviders;

namespace CapitalPulse.Web.Host;

/// <summary>Host tinh: <c>/</c> = <c>src/CapitalPulse.Web</c>, <c>/config</c> = <c>config/</c>, <c>/golden</c> = <c>tests/golden/</c>. Chi doc (GET/HEAD).</summary>
public static class StreetStaticHost
{
    /// <summary>Tim thu muc goc repo (co <c>config</c> va <c>src/CapitalPulse.Web</c>) tu thu muc bat dau di len.</summary>
    public static string FindRepoRoot(string startDir)
    {
        for (var d = new DirectoryInfo(startDir); d is not null; d = d.Parent)
            if (Directory.Exists(Path.Combine(d.FullName, "config")) && Directory.Exists(Path.Combine(d.FullName, "src", "CapitalPulse.Web")))
                return d.FullName;
        throw new DirectoryNotFoundException("Khong tim thay thu muc goc repo tu " + startDir);
    }

    public static WebApplication Build(string repoRoot, string url, string[]? args = null)
    {
        var builder = WebApplication.CreateBuilder(args ?? []);
        builder.WebHost.UseUrls(url);
        builder.Logging.SetMinimumLevel(LogLevel.Warning);
        var app = builder.Build();

        string web = Path.Combine(repoRoot, "src", "CapitalPulse.Web");
        var types = new Microsoft.AspNetCore.StaticFiles.FileExtensionContentTypeProvider();
        types.Mappings[".jsonl"] = "application/x-ndjson; charset=utf-8";
        types.Mappings[".js"] = "text/javascript; charset=utf-8";

        // Khong cache: file golden/JS doi thuong xuyen khi dev.
        void NoCache(Microsoft.AspNetCore.StaticFiles.StaticFileResponseContext ctx) => ctx.Context.Response.Headers.CacheControl = "no-store";

        app.UseStaticFiles(new StaticFileOptions { FileProvider = new PhysicalFileProvider(Path.Combine(repoRoot, "config")), RequestPath = "/config", ContentTypeProvider = types, OnPrepareResponse = NoCache });
        app.UseStaticFiles(new StaticFileOptions { FileProvider = new PhysicalFileProvider(Path.Combine(repoRoot, "tests", "golden")), RequestPath = "/golden", ContentTypeProvider = types, OnPrepareResponse = NoCache });
        app.UseStaticFiles(new StaticFileOptions { FileProvider = new PhysicalFileProvider(web), RequestPath = "", ContentTypeProvider = types, OnPrepareResponse = NoCache });
        app.MapGet("/", () => Results.Redirect("/street.html"));
        return app;
    }
}
