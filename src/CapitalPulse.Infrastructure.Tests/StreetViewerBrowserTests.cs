using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Text.RegularExpressions;
using CapitalPulse.Web.Host;
using Microsoft.AspNetCore.Builder;
using Xunit.Abstractions;

namespace CapitalPulse.Infrastructure.Tests;

/// <summary>
/// VS1.4 (04 Sec 20.13): kiem JS trong trinh duyet THAT (Edge headless; khong co Node/Python). Host tinh <c>CapitalPulse.Web.Host</c> phuc vu <c>street-selftest.html</c> va <c>street.html</c>;
/// selftest JS doc CUNG golden voi C#. Neu may khong co Edge: test tu dong BO QUA va ghi ro (dat <c>CP_REQUIRE_BROWSER=1</c> de bien thanh LOI, dung o CI).
/// </summary>
public class StreetViewerBrowserTests(ITestOutputHelper output)
{
    private static readonly string[] EdgeCandidates =
    [
        @"C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe",
        @"C:\Program Files\Microsoft\Edge\Application\msedge.exe",
    ];

    private static string? FindEdge() => EdgeCandidates.FirstOrDefault(File.Exists);

    private static int FreePort()
    {
        var l = new TcpListener(IPAddress.Loopback, 0);
        l.Start();
        int port = ((IPEndPoint)l.LocalEndpoint).Port;
        l.Stop();
        return port;
    }

    private bool BrowserMissing()
    {
        if (FindEdge() is not null) return false;
        string msg = "Khong tim thay Edge (msedge.exe) - BO QUA test trinh duyet.";
        output.WriteLine(msg);
        Assert.False(Environment.GetEnvironmentVariable("CP_REQUIRE_BROWSER") == "1", msg + " CP_REQUIRE_BROWSER=1 nen coi la loi.");
        return true;
    }

    private static async Task<string> RunEdge(string args, TimeSpan timeout)
    {
        string profile = Path.Combine(Path.GetTempPath(), "cp_edge_" + Guid.NewGuid().ToString("N"));
        var psi = new ProcessStartInfo(FindEdge()!) { RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false, StandardOutputEncoding = System.Text.Encoding.UTF8, StandardErrorEncoding = System.Text.Encoding.UTF8 };
        psi.Arguments = "--headless=new --no-first-run --disable-extensions --use-angle=swiftshader --enable-unsafe-swiftshader --ignore-gpu-blocklist --user-data-dir=\"" + profile + "\" " + args;
        using var proc = Process.Start(psi)!;
        Task<string> stdout = proc.StandardOutput.ReadToEndAsync();
        Task<string> stderr = proc.StandardError.ReadToEndAsync();
        using var cts = new CancellationTokenSource(timeout);
        try { await proc.WaitForExitAsync(cts.Token); }
        catch (OperationCanceledException) { try { proc.Kill(true); } catch { } throw new TimeoutException("Edge qua " + timeout.TotalSeconds + " s"); }
        string result = await stdout;
        _ = await stderr;
        try { Directory.Delete(profile, true); } catch { }
        return result;
    }

    private static async Task<(WebApplication App, string BaseUrl)> StartHost()
    {
        int port = FreePort();
        string root = StreetStaticHost.FindRepoRoot(AppContext.BaseDirectory);
        var app = StreetStaticHost.Build(root, $"http://127.0.0.1:{port}");
        await app.StartAsync();
        return (app, $"http://127.0.0.1:{port}");
    }

    private static string Decode(string s) => System.Net.WebUtility.HtmlDecode(s);

    /// <summary><c>textContent</c> NHIN THAY cua the su co (<c>#incCard</c>): bo cac phan tu <c>hidden</c> (tac dong, goi y sau khi cham), bo the HTML, gop khoang trang (BUG-019).</summary>
    private static string VisibleCardText(string dom)
    {
        int a = dom.IndexOf("id=\"incCard\"", StringComparison.Ordinal), b = dom.IndexOf("id=\"incToast\"", a, StringComparison.Ordinal);
        Assert.True(a >= 0 && b > a, "khong thay #incCard/#incToast trong DOM");
        int s = dom.IndexOf('>', a) + 1, e = dom.LastIndexOf('<', b);
        string card = dom[s..e];
        card = Regex.Replace(card, @"<div id=""(?:incImpact|incHint)""[^>]*\bhidden\b[^>]*>.*?</div>", "", RegexOptions.Singleline);
        card = Regex.Replace(card, "<[^>]+>", " ");
        return Regex.Replace(Decode(card), @"\s+", " ").Trim();
    }

    /// <summary>Doan DOM cua UI su co: tu the mo <c>&lt;button id="incPin"</c> toi het <c>&lt;div id="incToast"...&gt;...&lt;/div&gt;</c>.</summary>
    private static string IncidentUiFragment(string dom)
    {
        int pin = dom.IndexOf("id=\"incPin\"", StringComparison.Ordinal);
        int toast = dom.IndexOf("id=\"incToast\"", StringComparison.Ordinal);
        Assert.True(pin >= 0 && toast > pin, "khong thay #incPin/#incToast trong DOM");
        int start = dom.LastIndexOf('<', pin);
        int end = dom.IndexOf("</div>", toast, StringComparison.Ordinal);
        return dom[start..(end + 6)];
    }

    /// <summary>Thuoc tinh NGUOI DOC/NGHE duoc (trinh doc man hinh, tooltip) -- khong gom class/style/data-*/hinh hoc SVG.</summary>
    private static readonly Regex HumanFacingAttr = new(@"\b(aria-label|aria-description|aria-valuetext|aria-roledescription|aria-placeholder|title|alt|placeholder|data-tooltip|data-title)\s*=\s*""([^""]*)""", RegexOptions.IgnoreCase);

    /// <summary>
    /// [BUG-024, VS1.6] Truoc khi cham, KHONG mot chu so nao cua tac dong duoc lo ra qua BAT KY kenh nao nguoi choi doc/nghe duoc -- khong chi <c>textContent</c> cua the (BUG-019):
    /// (1) thuoc tinh nguoi doc duoc (<c>aria-label</c> cua ghim, <c>title</c> cua the, alt...) trong toan bo UI su co; (2) chu trong ghim (vd <c>&lt;title&gt;</c> cua SVG); (3) toast:
    /// phai an khi su co dang mo, va (bat ke luc nao) noi dung toast nhin thay khong co chu so. Doi tuong dem nguoc ("Còn N phút") chi o #incCount -- da so khop nguyen van o BUG-019.
    /// </summary>
    private static void AssertNoImpactNumbersOutsideCard(string dom, bool beforeTouch, bool incidentOpen)
    {
        string ui = IncidentUiFragment(dom);
        if (beforeTouch)
        {
            foreach (Match m in HumanFacingAttr.Matches(ui))
                Assert.False(Regex.IsMatch(Decode(m.Groups[2].Value), @"\d"), $"lo so qua thuoc tinh {m.Groups[1].Value}=\"{Decode(m.Groups[2].Value)}\" truoc khi cham");
            int ps = ui.IndexOf('>') + 1, pe = ui.IndexOf("</button>", StringComparison.Ordinal);
            string pinText = Regex.Replace(Decode(Regex.Replace(ui[ps..pe], "<[^>]+>", " ")), @"\s+", " ").Trim();
            Assert.False(Regex.IsMatch(pinText, @"\d"), "lo so trong noi dung ghim truoc khi cham: " + pinText);
        }
        Match toast = Regex.Match(ui, @"<div id=""incToast""([^>]*)>(.*?)</div>", RegexOptions.Singleline);
        Assert.True(toast.Success, "khong doc duoc #incToast");
        bool toastHidden = Regex.IsMatch(toast.Groups[1].Value, @"\bhidden\b");
        if (incidentOpen) Assert.True(toastHidden, "toast phai an khi su co dang mo (the la noi duy nhat noi ve su co)");
        if (!toastHidden)
        {
            string text = Decode(Regex.Replace(toast.Groups[2].Value, "<[^>]+>", " ")).Trim();
            Assert.False(Regex.IsMatch(text, @"\d"), "toast hien chu so: " + text);
            foreach (Match m in HumanFacingAttr.Matches(toast.Value))
                Assert.False(Regex.IsMatch(Decode(m.Groups[2].Value), @"\d"), "toast lo so qua thuoc tinh " + m.Groups[1].Value);
        }
    }

    // ---------------------------------------------------------------- [BUG-030, VS1.6B] cac kenh phu ngoai the
    private static string WebDir => Path.Combine(StreetStaticHost.FindRepoRoot(AppContext.BaseDirectory), "src", "CapitalPulse.Web");
    private static readonly Regex AriaValueAttr = new(@"\b(aria-valuenow|aria-valuemin|aria-valuemax)\s*=\s*""([^""]*)""", RegexOptions.IgnoreCase);
    private static readonly Regex DataAttr = new(@"\b(data-[\w-]+)\s*=\s*""([^""]*)""", RegexOptions.IgnoreCase);
    private static readonly Regex LiveRegion = new(@"<(\w+)\b((?:[^>]*?)\b(?:aria-live\s*=\s*""(?!off"")[^""]*""|role\s*=\s*""(?:status|alert|log|timer|marquee)""|aria-atomic\s*=\s*""true"")[^>]*)>(.*?)</\1>", RegexOptions.IgnoreCase | RegexOptions.Singleline);

    /// <summary>
    /// <b>[BUG-030]</b> Truoc khi cham, so tac dong cung KHONG duoc lo qua 4 kenh phu ma <see cref="AssertNoImpactNumbersOutsideCard"/> chua kiem (Tester VS1.6):
    /// (1) <c>document.title</c> phai giu NGUYEN title tinh cua <c>street.html</c> (script khong duoc ghi vao tieu de tab);
    /// (2) vung doc tu dong (<c>aria-live</c> != off, <c>role=status|alert|log|timer|marquee</c>, <c>aria-atomic</c>) NGOAI UI su co: khong chu so -- tru <c>#shopBadge</c> phai khop dung mau trang thai quan;
    /// (3) CSS <c>attr(...)</c> (hien gia tri thuoc tinh qua <c>content:</c>) cam trong moi CSS cua trang (file lien ket + <c>&lt;style&gt;</c> + <c>style=</c>), va <c>data-*</c> trong UI su co khong chu so;
    /// (4) <c>aria-valuenow/min/max</c> trong UI su co khong chu so.
    /// </summary>
    internal static void AssertNoSideChannelLeaks(string dom, string sourceTitle, IEnumerable<string> cssSources)
    {
        Match t = Regex.Match(dom, "<title>(.*?)</title>", RegexOptions.Singleline);
        Assert.True(t.Success, "khong co <title>");
        Assert.True(Decode(sourceTitle).Trim() == Decode(t.Groups[1].Value).Trim(), $"document.title bi doi: \"{Decode(t.Groups[1].Value)}\"");

        string ui = IncidentUiFragment(dom);
        string outside = dom.Replace(ui, " ", StringComparison.Ordinal);
        foreach (Match m in LiveRegion.Matches(outside))
        {
            string id = Regex.Match(m.Groups[2].Value, @"\bid\s*=\s*""([^""]*)""").Groups[1].Value;
            string text = Regex.Replace(Decode(Regex.Replace(m.Groups[3].Value, "<[^>]+>", " ")), @"\s+", " ").Trim();
            if (id == "shopBadge") { Assert.Matches(@"^(?:|Hàng chờ \d+ · làm \d+ · ngồi \d+|ĐÓNG CỬA)$", text); continue; }
            Assert.False(Regex.IsMatch(text, @"\d"), $"vung doc tu dong ngoai UI su co (id=\"{id}\") lo chu so: {text}");
        }

        var css = cssSources.Concat(Regex.Matches(dom, @"<style\b[^>]*>(.*?)</style>", RegexOptions.Singleline | RegexOptions.IgnoreCase).Select(x => x.Groups[1].Value))
                            .Concat(Regex.Matches(dom, @"\bstyle\s*=\s*""([^""]*)""", RegexOptions.IgnoreCase).Select(x => Decode(x.Groups[1].Value)));
        foreach (string c in css)
            Assert.False(Regex.IsMatch(Regex.Replace(c, @"/\*.*?\*/", " ", RegexOptions.Singleline), @"\battr\s*\(", RegexOptions.IgnoreCase), "CSS dung attr(...) -- co the hien so tu thuoc tinh qua content:");
        // data-* co chu so chi nguy hiem khi duoc ve ra (CSS attr / CSSOM insertRule khong thay trong DOM) => cam trong UI su co; ngoai le: #incToast data-tick (moc tick de an toast, app.js -- khong phai so tac dong)
        foreach (Match m in DataAttr.Matches(Regex.Replace(ui, @"(<div id=""incToast""[^>]*?)\bdata-tick\s*=\s*""\d+""", "$1")))
            Assert.False(Regex.IsMatch(Decode(m.Groups[2].Value), @"\d"), $"UI su co co {m.Groups[1].Value}=\"{m.Groups[2].Value}\" (chu so trong data-*)");
        foreach (Match m in AriaValueAttr.Matches(ui))
            Assert.False(Regex.IsMatch(Decode(m.Groups[2].Value), @"\d"), $"UI su co lo so qua {m.Groups[1].Value}=\"{m.Groups[2].Value}\"");
    }

    private static string SourceTitle() => Regex.Match(File.ReadAllText(Path.Combine(WebDir, "street.html")), "<title>(.*?)</title>", RegexOptions.Singleline).Groups[1].Value;
    private static IEnumerable<string> StreetCss() => [File.ReadAllText(Path.Combine(WebDir, "styles.css")), File.ReadAllText(Path.Combine(WebDir, "street", "street.css"))];

    /// <summary>
    /// [BUG-030] Tu kiem oracle (khong can Edge): DOM gia lap tu <c>street.html</c> that voi su co dang mo -- ban sach phai qua; 4 dot bien cua Tester (title, aria-live ngoai UI su co,
    /// CSS <c>attr(data-count)</c>, <c>aria-valuenow</c>) + 2 bien the (role=alert, style= inline) phai do.
    /// </summary>
    [Fact]
    public void SideChannelOracle_SelfCheck_CleanPasses_FourTesterMutationsFail()
    {
        string src = File.ReadAllText(Path.Combine(WebDir, "street.html"));
        string title = SourceTitle();
        var css = StreetCss().ToList();
        string open = src.Replace("<div id=\"incCard\" class=\"inc-card\" hidden", "<div id=\"incCard\" class=\"inc-card\"", StringComparison.Ordinal)
                         .Replace("<div id=\"shopBadge\" class=\"shop-badge\" aria-live=\"polite\"></div>", "<div id=\"shopBadge\" class=\"shop-badge\" aria-live=\"polite\">Hàng chờ 6 · làm 2 · ngồi 4</div>", StringComparison.Ordinal);
        Assert.Contains("Hàng chờ 6", open);
        AssertNoSideChannelLeaks(open, title, css);   // ban sach

        var mutants = new (string Name, string Dom, List<string> Css)[]
        {
            ("document.title", Regex.Replace(open, "<title>.*?</title>", "<title>(3 khách bỏ về) CAPITAL PULSE</title>"), css),
            ("aria-live ngoai UI", open.Replace("<div class=\"legend\"", "<div aria-live=\"assertive\" class=\"sr-only\">3 khách bỏ về</div><div class=\"legend\"", StringComparison.Ordinal), css),
            ("role=alert ngoai UI", open.Replace("<div class=\"legend\"", "<p role=\"alert\">Mất 3 khách</p><div class=\"legend\"", StringComparison.Ordinal), css),
            ("CSS attr(data-count)", open.Replace("<div id=\"incHint\" class=\"inc-hint\">", "<div id=\"incHint\" class=\"inc-hint\" data-count=\"3\">", StringComparison.Ordinal), [.. css, "#incHint::after { content: attr(data-count); }"]),
            ("style= attr()", open.Replace("<div id=\"incHint\" class=\"inc-hint\">", "<div id=\"incHint\" class=\"inc-hint\" style=\"--x: attr(data-n)\">", StringComparison.Ordinal), css),
            ("aria-valuenow", open.Replace("<div id=\"incCard\" class=\"inc-card\"", "<div id=\"incCard\" class=\"inc-card\" aria-valuenow=\"3\"", StringComparison.Ordinal), css),
        };
        foreach (var (name, dom, c) in mutants)
        {
            Assert.NotEqual(open, dom);
            bool red = false;
            try { AssertNoSideChannelLeaks(dom, title, c); } catch (Xunit.Sdk.XunitException) { red = true; }
            Assert.True(red, "oracle khong bat duoc dot bien: " + name);
        }
    }

    [Fact]
    public async Task JsSelfTest_RunsInEdge_AllPass_ReducerEqualsGolden()
    {
        if (BrowserMissing()) return;
        var (app, url) = await StartHost();
        try
        {
            string dom = await RunEdge($"--virtual-time-budget=40000 --dump-dom {url}/street-selftest.html", TimeSpan.FromSeconds(180));
            Match m = Regex.Match(dom, "<pre id=\"out\">(.*?)</pre>", RegexOptions.Singleline);
            Assert.True(m.Success, "khong thay ket qua selftest trong DOM:\n" + dom[..Math.Min(dom.Length, 800)]);
            string text = Decode(m.Groups[1].Value);
            output.WriteLine(text);
            Assert.DoesNotContain("FAIL ", text);
            Assert.Contains("SELFTEST PASS", text);
            Assert.Contains("data-result=\"PASS\"", dom);
            Assert.Contains("P-SNAP JS", text);
        }
        finally { await app.StopAsync(); await app.DisposeAsync(); }
    }

    [Theory]
    [InlineData("988.5", "")]       // 16:28, khach ngoi trong quan, khach di bo, 19 khach nen
    [InlineData("1100.2", "")]      // 18:20, sau ranh Chieu -> Toi, den duong dang bat
    public async Task StreetHtml_Renders_WithinB1aBudget_NoErrors_ScreenshotWritten(string tick, string extra)
    {
        if (BrowserMissing()) return;
        var (app, url) = await StartHost();
        try
        {
            string q = $"{url}/street.html?t={tick}&paused=1&perf=1{extra}";
            string dom = await RunEdge($"--window-size=1280,720 --virtual-time-budget=20000 --dump-dom {q}", TimeSpan.FromSeconds(120));
            Match perf = Regex.Match(dom, @"id=""perf""[^>]*>draw (\d+) \| tri (\d+)");
            Assert.True(perf.Success, "khong thay khung ?perf=1 (street.html loi khi nap?):\n" + Regex.Match(dom, "id=\"status\"[^>]*>(.*?)</div>", RegexOptions.Singleline).Groups[1].Value);
            int calls = int.Parse(perf.Groups[1].Value), tris = int.Parse(perf.Groups[2].Value);
            output.WriteLine($"tick {tick}: renderer.info draw calls = {calls}, triangles = {tris} (cong VS1 B1a: <= 60 / <= 60.000, tinh ca pass bong)");
            Assert.InRange(calls, 5, 60);
            Assert.InRange(tris, 1000, 60_000);
            string status = Decode(Regex.Match(dom, "id=\"status\"[^>]*>(.*?)</div>", RegexOptions.Singleline).Groups[1].Value);
            Assert.DoesNotContain("LỖI", status);
            Assert.DoesNotContain("DESYNC", status);
            Assert.Contains("tick " + (int)double.Parse(tick, System.Globalization.CultureInfo.InvariantCulture), status);

            string shot = Path.Combine(Path.GetTempPath(), $"street_{tick}.png");
            await RunEdge($"--window-size=1280,720 --virtual-time-budget=20000 --screenshot=\"{shot}\" {q}", TimeSpan.FromSeconds(120));
            Assert.True(File.Exists(shot) && new FileInfo(shot).Length > 20_000, "anh chup thieu hoac qua nho (canvas trang?)");
            output.WriteLine("anh chup: " + shot);
        }
        finally { await app.StopAsync(); await app.DisposeAsync(); }
    }

    // ---------------------------------------------------------------- VS1.5: INC-01 hien thi (Designer 5.2, the "pull")
    [Theory]
    [InlineData("965", false)]     // 16:05: INC-01 F2 dang hoat dong (khoi dong tick 953, cua so het o 983), con ~18 tick dem nguoc, hang dai + khach vua bo ve; CHUA cham the
    [InlineData("965", true)]      // cung thoi diem, sau khi cham the (&touch=1): moi hien so tac dong
    [InlineData("995", false)]     // 16:35: da het cua so 30 tick (dem nguoc ve 0), su co chua ket thuc (luat R12: con khach bo ve, ket thuc o tick 1003)
    public async Task StreetHtml_Inc01_ShowsPinCountdownAndPullCard_NumbersOnlyAfterTouch_WithinBudget(string tick, bool touch)
    {
        if (BrowserMissing()) return;
        var (app, url) = await StartHost();
        try
        {
            string q = $"{url}/street.html?replay=/golden/street/inc01.events.jsonl&t={tick}&paused=1&perf=1{(touch ? "&touch=1" : "")}";
            string dom = await RunEdge($"--window-size=1280,720 --virtual-time-budget=20000 --dump-dom {q}", TimeSpan.FromSeconds(120));
            string status = Decode(Regex.Match(dom, "id=\"status\"[^>]*>(.*?)</div>", RegexOptions.Singleline).Groups[1].Value);
            output.WriteLine($"tick {tick} touch={touch}: {status}");
            Assert.DoesNotContain("LỖI", status); Assert.DoesNotContain("DESYNC", status);
            Match perf = Regex.Match(dom, @"id=""perf""[^>]*>draw (\d+) \| tri (\d+)");
            Assert.True(perf.Success, "khong co khung perf");
            int calls = int.Parse(perf.Groups[1].Value), tris = int.Parse(perf.Groups[2].Value);
            output.WriteLine($"  draw calls = {calls}, triangles = {tris} (cong VS1: <= 60 / <= 60.000)");
            Assert.InRange(calls, 5, 60); Assert.InRange(tris, 1000, 60_000);

            Assert.DoesNotMatch(@"id=""incPin""[^>]*\bhidden\b", dom);             // ghim hien (Sim da phat IncidentStarted)
            Assert.DoesNotMatch(@"id=""incCard""[^>]*\bhidden\b", dom);
            Assert.Contains("Hàng dài &amp; khách bỏ về", dom);                        // TEN (the "pull": ten + bieu tuong + dem nguoc)
            string count = Decode(Regex.Match(dom, "id=\"incCount\"[^>]*>(.*?)</div>", RegexOptions.Singleline).Groups[1].Value);
            output.WriteLine("  dem nguoc: " + count);
            if (tick == "995") Assert.Contains("Hết thời hạn phản ứng", count);
            else Assert.Matches(@"Còn \d+ phút game", count);

            // [BUG-019] so khop NGUYEN VAN van ban nhin thay cua the (textContent, bo phan hidden): truoc khi cham chi duoc la "ten + dem nguoc + goi y", khong chu so nao khac;
            // bat duoc viec lo so som trong ten / dem nguoc / bat ky noi nao tren the (kiem bang dot bien tren ban sao, xem HANDOFF_VS1_5B).
            string visible = VisibleCardText(dom);
            output.WriteLine("  the nhin thay: " + visible);
            const string head = "▲ Hàng dài & khách bỏ về ";
            const string countRe = "(?:Còn \\d+ phút game để phản ứng|Hết thời hạn phản ứng — mặc định \"không làm gì\")";
            if (!touch) Assert.Matches("^" + Regex.Escape(head) + countRe + " Chạm để xem tác động$", visible);
            else Assert.Matches("^" + Regex.Escape(head) + countRe + @" Khách đã bỏ về từ lúc cờ bật: \d+ · Điểm nghẽn: [^\d]+ Tiền mất \(CM\): chưa ghi sổ — Ledger nối ở VS1\.7$", visible);
            AssertNoImpactNumbersOutsideCard(dom, beforeTouch: !touch, incidentOpen: true);   // [BUG-024] aria-label/title/toast
            if (!touch) AssertNoSideChannelLeaks(dom, SourceTitle(), StreetCss());            // [BUG-030] document.title, aria-live ngoai UI, CSS attr(), aria-valuenow
            Assert.Matches(@"stroke-dashoffset: [0-9.]+", dom);                       // cung dem nguoc dang ve
            bool impactHidden = Regex.IsMatch(dom, @"id=""incImpact""[^>]*\bhidden\b");
            if (touch)
            {
                Assert.False(impactHidden, "sau khi cham the phai hien so tac dong");
                string walk = Regex.Match(dom, "id=\"incWalk\"[^>]*>(.*?)</b>", RegexOptions.Singleline).Groups[1].Value;
                Assert.True(int.Parse(walk) >= 1, "so khach bo ve phai >= 1: " + walk);
                Assert.Contains("chưa ghi sổ", dom);                                  // tien (CM) la Ledger/kenh owner: VS1.7
            }
            else Assert.True(impactHidden, "CHUA cham: KHONG duoc hien so tac dong (nguyen tac \"pull\", Sec 20.7/Giang vien 30.2)");

            string shot = Path.Combine(Path.GetTempPath(), $"street_inc01_{tick}{(touch ? "_touch" : "")}.png");
            await RunEdge($"--window-size=1280,720 --virtual-time-budget=20000 --screenshot=\"{shot}\" {q}", TimeSpan.FromSeconds(120));
            Assert.True(File.Exists(shot) && new FileInfo(shot).Length > 20_000, "anh chup thieu");
            output.WriteLine("anh chup: " + shot);
        }
        finally { await app.StopAsync(); await app.DisposeAsync(); }
    }

    /// <summary>[BUG-024] Sau khi su co ket thuc (F2 hat 130: IncidentResolved o tick 1003, Auto): toast "Sự cố đã kết thúc — ..." hien &lt;= 12 tick, KHONG co chu so; ghim/the an.</summary>
    [Fact]
    public async Task StreetHtml_Inc01_ResolvedToast_IsShown_WithoutNumbers_CardHidden()
    {
        if (BrowserMissing()) return;
        var (app, url) = await StartHost();
        try
        {
            string dom = await RunEdge($"--window-size=1280,720 --virtual-time-budget=20000 --dump-dom {url}/street.html?replay=/golden/street/inc01.events.jsonl&t=1006&paused=1&perf=1", TimeSpan.FromSeconds(120));
            string status = Decode(Regex.Match(dom, "id=\"status\"[^>]*>(.*?)</div>", RegexOptions.Singleline).Groups[1].Value);
            Assert.DoesNotContain("LỖI", status); Assert.DoesNotContain("DESYNC", status);
            Assert.Matches(@"id=""incPin""[^>]*\bhidden\b", dom);
            Assert.Matches(@"id=""incCard""[^>]*\bhidden\b", dom);
            string toast = Decode(Regex.Match(dom, @"<div id=""incToast""[^>]*>(.*?)</div>", RegexOptions.Singleline).Groups[1].Value);
            output.WriteLine("toast: " + toast);
            Assert.DoesNotMatch(@"<div id=""incToast""[^>]*\bhidden\b", dom);
            Assert.Matches(@"^Sự cố đã kết thúc — \D+$", toast);
            AssertNoImpactNumbersOutsideCard(dom, beforeTouch: true, incidentOpen: false);
            AssertNoSideChannelLeaks(dom, SourceTitle(), StreetCss());                         // [BUG-030]
        }
        finally { await app.StopAsync(); await app.DisposeAsync(); }
    }

    // ---------------------------------------------------------------- BUG-021b: tham so URL xau => mac dinh / kep, khong man hinh den
    [Theory]
    [InlineData("t=abc&dist=xyz", "tick 960", 34)]        // t khong phai so => tick dau replay (16:00); dist khong phai so => 34 m mac dinh
    [InlineData("t=&dist=", "tick 960", 34)]              // rong
    [InlineData("t=988.5&dist=999", "tick 988", 63)]      // dist ngoai dai => kep 63 m
    [InlineData("t=988.5&dist=-5", "tick 988", 18)]       // am => kep 18 m
    [InlineData("t=988.5&dist=0&speed=zzz", "tick 988", 18)]
    public async Task StreetHtml_BadUrlParameters_FallBackToDefaultsOrClamp_NeverBlackScreen(string query, string expectedTick, int expectedDist)
    {
        if (BrowserMissing()) return;
        var (app, url) = await StartHost();
        try
        {
            string dom = await RunEdge($"--window-size=1280,720 --virtual-time-budget=20000 --dump-dom {url}/street.html?{query}&paused=1&perf=1", TimeSpan.FromSeconds(120));
            string status = Decode(Regex.Match(dom, "id=\"status\"[^>]*>(.*?)</div>", RegexOptions.Singleline).Groups[1].Value);
            Match perf = Regex.Match(dom, @"id=""perf""[^>]*>draw (\d+) \| tri (\d+) \|.*?\| dist (\d+) m");
            output.WriteLine($"{query}: {status} | {perf.Value}");
            Assert.DoesNotContain("LỖI", status); Assert.DoesNotContain("DESYNC", status);
            Assert.Contains(expectedTick, status);
            Assert.True(perf.Success, "khong co khung perf (man hinh den?)");
            Assert.InRange(int.Parse(perf.Groups[1].Value), 5, 60);      // co ve (khong den)
            Assert.Equal(expectedDist, int.Parse(perf.Groups[3].Value));
        }
        finally { await app.StopAsync(); await app.DisposeAsync(); }
    }

    [Fact]
    public async Task StreetHtml_SliceReplay_HasNoIncidentUi_BeforeAnyIncidentStarted()
    {
        if (BrowserMissing()) return;
        var (app, url) = await StartHost();
        try
        {
            string dom = await RunEdge($"--window-size=1280,720 --virtual-time-budget=20000 --dump-dom {url}/street.html?t=988.5&paused=1&perf=1", TimeSpan.FromSeconds(120));
            Assert.Matches(@"id=""incPin""[^>]*\bhidden\b", dom);                      // client KHONG tu suy su co: khong IncidentStarted => khong the
            Assert.Matches(@"id=""incCard""[^>]*\bhidden\b", dom);
        }
        finally { await app.StopAsync(); await app.DisposeAsync(); }
    }

    [Fact]
    public async Task StreetHtml_PlaysToEndOfReplay_At4x_NoDesyncNoError_HudShowsEndLabel()
    {
        if (BrowserMissing()) return;
        var (app, url) = await StartHost();
        try
        {
            // Chay khong dung (khong paused) tu tick 1096 o 4x toi het replay: reducer + timeline + scene qua ranh cuoi, khong ClientDesync, khong loi JS.
            // Dong ho ao cua Edge headless khong tien deu (swiftshader): thu toi da 3 lan, moi lan bat dau sat cuoi replay (tick 1105 -> 1106).
            string status = "";
            for (int attempt = 1; attempt <= 3 && !status.Contains("Hết replay"); attempt++)
            {
                string dom = await RunEdge($"--window-size=1280,720 --virtual-time-budget=60000 --dump-dom {url}/street.html?t=1105&speed=4&perf=1", TimeSpan.FromSeconds(180));
                status = Decode(Regex.Match(dom, "id=\"status\"[^>]*>(.*?)</div>", RegexOptions.Singleline).Groups[1].Value);
                output.WriteLine($"lan {attempt}: status: " + status);
                Assert.DoesNotContain("LỖI", status);
                Assert.DoesNotContain("DESYNC", status);
            }
            Assert.DoesNotContain("LỖI", status);
            Assert.DoesNotContain("DESYNC", status);
            Assert.Contains("Hết replay", status);
        }
        finally { await app.StopAsync(); await app.DisposeAsync(); }
    }

    [Fact]
    public async Task StaticHost_ServesGoldenAndConfig_ReadOnly_NoLogicEndpoints()
    {
        var (app, url) = await StartHost();
        try
        {
            using var http = new HttpClient();
            Assert.Equal(HttpStatusCode.OK, (await http.GetAsync(url + "/golden/street/slice1.events.jsonl")).StatusCode);
            Assert.Equal(HttpStatusCode.OK, (await http.GetAsync(url + "/config/streets/sample.street.json")).StatusCode);
            Assert.Equal(HttpStatusCode.OK, (await http.GetAsync(url + "/street.html")).StatusCode);
            Assert.NotEqual(HttpStatusCode.OK, (await http.PostAsync(url + "/golden/street/slice1.events.jsonl", new StringContent("x"))).StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, (await http.GetAsync(url + "/golden/../src/CapitalPulse.Sim/Domain/Money.cs")).StatusCode);
        }
        finally { await app.StopAsync(); await app.DisposeAsync(); }
    }
}
