using CapitalPulse.Web.Host;

// Dung:  dotnet run --project src/CapitalPulse.Web.Host [-- --port 5173]
// Roi mo http://localhost:5173/street.html  (replay mac dinh: /golden/street/slice1.events.jsonl)
int port = 5173;
for (int i = 0; i < args.Length - 1; i++)
    if (args[i] == "--port" && int.TryParse(args[i + 1], out int p)) port = p;

string root = StreetStaticHost.FindRepoRoot(AppContext.BaseDirectory);
var app = StreetStaticHost.Build(root, $"http://localhost:{port}");
Console.WriteLine($"CAPITAL PULSE 3D - street host: http://localhost:{port}/street.html   (goc repo: {root})");
app.Run();
