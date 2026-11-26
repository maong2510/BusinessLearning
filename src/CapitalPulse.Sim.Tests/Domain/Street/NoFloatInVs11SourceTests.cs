using System.Text.RegularExpressions;
using CapitalPulse.Sim.Tests.Support;

namespace CapitalPulse.Sim.Tests.Domain.Street;

/// <summary>
/// "Khong float/double/decimal/Math.Exp trong Sim Core" (04 Sec 3.4.2 CP0001/CP0002, Sec 20.13 VS1.1; BUG-008 mo rong o VS1.2).
/// Repo CHUA co Roslyn analyzer => test quet ma nguon: bo comment + chuoi, roi cam token nguy hiem trong TOAN BO
/// <c>CapitalPulse.Sim/Domain/**</c> va <c>Application/**</c> (file moi tu dong bi quet, khong con danh sach file cung).
/// Bat ca literal mu (<c>1e5</c>), literal thap phan (<c>1.5</c>, <c>2f</c>/<c>2d</c>/<c>2m</c>), <c>Convert.ToDouble</c>,
/// <c>BitConverter.Int64BitsToDouble</c>, <c>Half</c>, <c>Math.Exp/Log/Pow/Sqrt/...</c>, nguon khong tat dinh (Random, DateTime, Guid).
/// Ngoai le (allowlist) chi cho code CU da co truoc VS1.1, moi dong co ly do; KHONG sua logic kinh te cu de lam xanh test.
/// </summary>
public class NoFloatInVs11SourceTests
{
    // (duong dan tuong doi trong CapitalPulse.Sim, token) -> ly do. Dung de chi ra vi pham co san, khong phai de che vi pham moi.
    private static readonly Dictionary<(string File, string Token), string> Allowlist = new()
    {
        // M0 (DEC-058/088): metadata toc do dong ho THUC cho SimHost/UI ben ngoai hoi "bao nhieu giay thuc moi tick" o che do tap lai
        // (0,25x..x; Paused = null). KHONG duoc doc trong AdvanceTick, KHONG la tien/cong thuc kinh te, khong vao state/hash.
        // Dua ve so nguyen (milli-giay) la viec cua tac gia (Tech Lead) khi doi ITrainingModeClock -- khong sua lam xanh test.
        [("Domain/Time/ITrainingModeClock.cs", "double")] = "metadata toc do dong ho thuc cho host, ngoai AdvanceTick (M0, DEC-088)",
        [("Domain/Time/ITrainingModeClock.cs", "1.0")] = "hang BaseRealSecondsPerTickAt1X cua metadata do (M0, DEC-088)",
        [("Domain/Primitives/Rate.cs", "100.0")] = "Rate.ToString chi de hien thi debug (khong tinh toan) -- M0",
        [("Domain/Primitives/Money.cs", "HashCode")] = "Money.GetHashCode (value semantic cho bang bam); khong anh huong thu tu/duyet -- M0",
        [("Application/Ledger/ILedgerStore.cs", "Task")] = "port I/O Ledger chay NGOAI AdvanceTick (Outbox Pattern, Sec 3.2/DEC-095) -- M0",
        [("Application/Ledger/ILedgerStore.cs", "async")] = "[VS1.6B, BUG-026] cai dat mac dinh AppendBatchAsync (lap AppendAsync cho fake test) -- cung port I/O ngoai AdvanceTick",
        [("Application/Ledger/ILedgerStore.cs", "await")] = "idem",
        [("Application/Ledger/LedgerSystem.cs", "Task")] = "LedgerSystem.PostFnbSale async (I/O Postgres) goi ngoai tick nong -- M0",
        [("Application/Ledger/LedgerSystem.cs", "async")] = "idem",
        [("Application/Ledger/LedgerSystem.cs", "await")] = "idem",
        [("Application/Simulation/SimulationKernel.cs", "Task")] = "FlushLedgerOutboxAsync tach rieng khoi AdvanceTick (Outbox Pattern, Sec 3.2) -- M0",
        [("Application/Simulation/SimulationKernel.cs", "async")] = "idem",
        [("Application/Simulation/SimulationKernel.cs", "await")] = "idem",
        [("Application/Simulation/LedgerOutboxRouter.cs", "Task")] = "[VS1.6] flush outbox theo CompanyId (host, NGOAI AdvanceTick, I/O Ledger) -- cung khuon FlushLedgerOutboxAsync",
        [("Application/Simulation/LedgerOutboxRouter.cs", "async")] = "idem",
        [("Application/Simulation/LedgerOutboxRouter.cs", "await")] = "idem",
    };

    // [BUG-011] mo rong: literal .5, moi Math.* tru (Max|Min|Clamp|Abs|Sign|BigMul|DivRem), HashCode/GetHashCode (ngau nhien hoa theo process), TimeProvider/TimeSpan/Environment/Thread/Task/Parallel/async, Vector2/3/4, lo hong trong chuoi noi suy.
    private static readonly Regex Forbidden = new(
        @"\b(float|double|decimal|Single|Double|Decimal|Half|NFloat|MathF|System\.Random|Random|RandomNumberGenerator|DateTime|DateTimeOffset|Stopwatch|Guid|TimeProvider|TimeSpan|HashCode|Vector2|Vector3|Vector4|Quaternion|Matrix4x4|Thread|Task|Parallel|async|await)\b"
        + @"|\b(ToDouble|ToSingle|ToDecimal|Int64BitsToDouble|DoubleToInt64Bits|Int32BitsToSingle|SingleToInt32Bits|TotalSeconds|TotalMilliseconds|TotalMinutes|TotalDays|TotalHours)\b"
        + @"|\bEnvironment\.\w+|\.GetHashCode\s*\("
        + @"|\bMath\.(?!(?:Max|Min|Clamp|Abs|Sign|BigMul|DivRem)\b)\w+"
        // [BUG-020] cac con so viet voi dau gach duoi (digit separators C# 7): 1_000.5, 2_0f, 1_0e1 -- truoc day `\d+` bo lot vi `_` cat so
        + @"|\b(?:Complex|GCSettings|GCMemoryInfo)\b|\bGC\.\w+"                // System.Numerics.Complex (so phuc dung double), GC.GetTotalMemory & co (phu thuoc process/moi truong)
        // [BUG-023, VS1.6] lo hong QA bat o VS1.5B:
        + @"|\busing\s+static\b"                                              // using static System.Math; => Sqrt(16) khong con tien to Math. (cam MOI static import trong Sim Core)
        + @"|\busing\s+\w+\s*=\s*(?!CapitalPulse\.)[\w.:]+"                    // alias ra ngoai CapitalPulse.*: using M = System.Math; using D = System.Double;
        + @"|\.Average\b"                                                     // Enumerable.Average tren tap int tra ve double
        + @"|\bBigInteger\s*\.\s*(?:Log\w*|Exp)\b"                            // BigInteger.Log/Log10/Log2 tra ve double
        + @"|(?<!\w)(?:Sqrt|Cbrt|Exp|Exp2|Exp10|Log|Log2|Log10|LogP1|Pow|Sin|Cos|Tan|Asin|Acos|Atan|Atan2|Sinh|Cosh|Tanh|Floor|Ceiling|Round|Truncate|Hypot|FusedMultiplyAdd|ScaleB|ILogB|IEEERemainder|ReciprocalEstimate|ReciprocalSqrtEstimate|CopySign|BitIncrement|BitDecrement)\s*[(<]" // ham kieu Math goi khong tien to (static import qua GlobalUsings/csproj) HOAC qua alias/kieu bat ky (M.Sqrt, BigInteger.Pow: dung IntMath); [BUG-029] ca method group (Func f = M.Sqrt;) va generic Sqrt<T>(
        // [BUG-029, VS1.6B] lo hong QA bat o VS1.6:
        + @"|(?<!\bRounding)\.\s*(?:Sqrt|Cbrt|Exp|Exp2|Exp10|Log|Log2|Log10|LogP1|Pow|Sin|Cos|Tan|Asin|Acos|Atan|Atan2|Sinh|Cosh|Tanh|Floor|Ceiling|Round|Truncate|Hypot|FusedMultiplyAdd|ScaleB|ILogB|IEEERemainder|CopySign)\s*(?=[,;)}\]])"   // method group qua alias/kieu: Func f = M.Sqrt; (Rounding.Floor la enum so nguyen cua du an -- duoc phep)
        + @"|\b\w*(?:BitsToDouble|BitsToSingle|BitsToHalf|DoubleTo\w*Bits|SingleTo\w*Bits|HalfTo\w*Bits)\b"   // UInt64BitsToDouble, DoubleToUInt64Bits, UInt32BitsToSingle... (bien the khong dau cua Int64BitsToDouble)
        + @"|\b(?:TotalProcessorTime|UserProcessorTime|PrivilegedProcessorTime|ProcessorCount|WorkingSet64|System\.Diagnostics)\b"   // thoi gian CPU/process: phu thuoc may, khong tat dinh
        + @"|(?<![\w.])\d[\d_]*\.\d[\d_]*(?:[eE][+-]?\d+)?[fFdDmM]?(?!\w)"   // 1.5, 1.5e3, 1.5f, 1_000.5
        + @"|(?<![\w)\].])\.\d[\d_]*(?:[eE][+-]?\d+)?[fFdDmM]?(?!\w)"       // .5, .5_0
        + @"|(?<![\w.])\d[\d_]*[eE][+-]?\d[\d_]*[fFdDmM]?(?!\w)"              // 1e5, 1_0e1 (khong khop hex 0x1E5: bi chan boi (?<![\w.]))
        + @"|(?<![\w.])\d[\d_]*[fFdDmM](?!\w)",                               // 2f, 2d, 2m, 2_0f
        RegexOptions.Compiled);

    /// <summary>Bo comment + noi dung chuoi/ky tu; voi chuoi NOI SUY (<c>$"..."</c>) GIU LAI mã trong cac lo <c>{...}</c> (ke ca chuoi long ben trong lo) -- bo lo hong <c>$"{1e5}"</c> (BUG-011).</summary>
    private static string StripCommentsAndStrings(string s)
    {
        var o = new System.Text.StringBuilder(s.Length);
        int i = 0;
        while (i < s.Length)
        {
            char c = s[i];
            if (c == '/' && i + 1 < s.Length && s[i + 1] == '/') { while (i < s.Length && s[i] != '\n') i++; o.Append(' '); continue; }
            if (c == '/' && i + 1 < s.Length && s[i + 1] == '*') { int e = s.IndexOf("*/", i + 2, StringComparison.Ordinal); i = e < 0 ? s.Length : e + 2; o.Append(' '); continue; }
            bool interp = false, verbatim = false;
            int j = i, dollars = 0;
            if (i == 0 || !(char.IsLetterOrDigit(s[i - 1]) || s[i - 1] == '_'))
                while (j < s.Length && (s[j] == '$' || s[j] == '@')) { if (s[j] == '$') { interp = true; dollars++; } else verbatim = true; j++; }
            if (j < s.Length && s[j] == '"')
            {
                int q = 0; while (j + q < s.Length && s[j + q] == '"') q++;
                // [BUG-029] raw string literal C# 11 ("""...""" , $"""...{x}...""", $$"""...{{x}}..."""): truoc day bi doc thanh "" + chuoi moi => lech dau nhay, ma that sau do bi coi la chuoi (lot token)
                i = q >= 3 ? SkipRawString(s, j, q, interp ? dollars : 0, o) : SkipString(s, j, interp, verbatim, o);
                continue;
            }
            if (c == '\'')
            {
                int k = i + 1;
                while (k < s.Length && s[k] != (char)39) k += s[k] == (char)92 ? 2 : 1;
                i = k + 1; o.Append("' '");
                continue;
            }
            o.Append(c); i++;
        }
        return o.ToString();
    }

    private static int SkipString(string s, int quote, bool interp, bool verbatim, System.Text.StringBuilder o)
    {
        int i = quote + 1;
        while (i < s.Length)
        {
            char c = s[i];
            if (c == '"')
            {
                if (verbatim && i + 1 < s.Length && s[i + 1] == '"') { i += 2; continue; }
                o.Append("\"\""); return i + 1;
            }
            if (!verbatim && c == (char)92) { i += 2; continue; }
            if (interp && c == '{')
            {
                if (i + 1 < s.Length && s[i + 1] == '{') { i += 2; continue; }   // {{ la ky tu '{'
                int depth = 1; i++;
                var hole = new System.Text.StringBuilder();
                while (i < s.Length && depth > 0)
                {
                    char h = s[i];
                    if (h == '"') { var tmp = new System.Text.StringBuilder(); i = SkipString(s, i, false, false, tmp); hole.Append(tmp); continue; }
                    if (h == '{') depth++;
                    else if (h == '}') { depth--; if (depth == 0) { i++; break; } }
                    hole.Append(h); i++;
                }
                o.Append(' ').Append(hole).Append(' ');
                continue;
            }
            i++;
        }
        return s.Length;
    }

    /// <summary>[BUG-029] Raw string: mo bang <paramref name="q"/> dau nhay, dong bang dung <paramref name="q"/> dau nhay; noi suy voi <paramref name="dollars"/> dau '$' =&gt; lo mo bang <paramref name="dollars"/> dau '{'
    /// (it hon la ky tu thuong). Ma trong lo duoc GIU LAI de quet (nhu chuoi noi suy thuong).</summary>
    private static int SkipRawString(string s, int start, int q, int dollars, System.Text.StringBuilder o)
    {
        string close = new('"', q);
        int i = start + q;
        while (i < s.Length)
        {
            if (string.CompareOrdinal(s, i, close, 0, q) == 0) { o.Append("\"\""); return i + q; }
            if (dollars > 0 && s[i] == '{')
            {
                int run = 0; while (i + run < s.Length && s[i + run] == '{') run++;
                if (run < dollars) { i += run; continue; }
                i += run; int depth = 1;
                var hole = new System.Text.StringBuilder();
                while (i < s.Length && depth > 0)
                {
                    char h = s[i];
                    if (h == '"') { var tmp = new System.Text.StringBuilder(); i = SkipString(s, i, false, false, tmp); hole.Append(tmp); continue; }
                    if (h == '{') depth++;
                    else if (h == '}') { depth--; if (depth == 0) { i++; while (i < s.Length && s[i] == '}') i++; break; } }
                    hole.Append(h); i++;
                }
                o.Append(' ').Append(hole).Append(' ');
                continue;
            }
            i++;
        }
        return s.Length;
    }

    public static IEnumerable<string> FilesToScan()
    {
        string root = RepoPaths.SimProjectDir();
        // [BUG-029] MOI thu muc cua project Sim (khong chi Domain/Application) tru bin/obj; gom ca file o goc (GlobalUsings.cs -- BUG-023)
        string bin = Path.Combine(root, "bin") + Path.DirectorySeparatorChar, obj = Path.Combine(root, "obj") + Path.DirectorySeparatorChar;
        foreach (string f in Directory.GetFiles(root, "*.cs", SearchOption.AllDirectories).Order(StringComparer.Ordinal))
            if (!f.StartsWith(bin, StringComparison.OrdinalIgnoreCase) && !f.StartsWith(obj, StringComparison.OrdinalIgnoreCase)) yield return f;
    }

    [Fact]
    public void SimCoreSources_ContainNoFloatingPointOrNonDeterministicApi()
    {
        string root = RepoPaths.SimProjectDir();
        var violations = new List<string>();
        int scanned = 0;
        foreach (string file in FilesToScan())
        {
            scanned++;
            string rel = Path.GetRelativePath(root, file).Replace(Path.DirectorySeparatorChar, '/');
            string code = StripCommentsAndStrings(File.ReadAllText(file));
            foreach (Match m in Forbidden.Matches(code))
            {
                if (Allowlist.ContainsKey((rel, m.Value))) continue;
                violations.Add($"{rel}: '{m.Value}'");
            }
        }
        Assert.True(scanned >= 50, $"quet qua it file: {scanned}");
        Assert.True(violations.Count == 0, "Co token cam trong Sim Core:\n" + string.Join("\n", violations.Distinct()));
    }

    [Fact]
    public void Scanner_ActuallyDetectsForbiddenTokens_SelfCheck()
    {
        // Chong "test xanh vi regex hong": cac mau xau (gom ca 2 lo hong QA bat o BUG-008) phai bi bat.
        string[] bad =
        [
            "double x = 1;", "float y;", "var z = 1.5;", "decimal d;", "Math.Exp(x)", "var r = new Random();", "var t = DateTime.Now;",
            "var f = 2f;", "var q = 1e5;", "var q2 = 1E-3;", "var c = Convert.ToDouble(1);", "var b = BitConverter.Int64BitsToDouble(1L);",
            "Half h;", "var m = 2.5m;", "var w = System.Math.Exp(1);",
            "var a = 7 * .5;", "Math.Asin(1)", "Math.Tanh(1)", "var p = Math.PI;", "var s = TimeSpan.FromTicks(5).TotalSeconds;", "var h = HashCode.Combine(1, 2);",
            "var g = \"abc\".GetHashCode();", "var tp = TimeProvider.System;", "var tk = Environment.TickCount64;", "var s2 = $\"{1e5}\";", "var v = new System.Numerics.Vector2();", "var r = Math.Round(x);",
            // [BUG-020] 5 lo hong QA bat o VS1.5: gach duoi trong so, trong lo cua chuoi noi suy, Complex, GC
            "var a = 1_000.5;", "var b = 2_0f;", "var s3 = $\"{1_0e1}\";", "System.Numerics.Complex c;", "var m2 = GC.GetTotalMemory(false);",
            "var d1 = 1_0.0_5;", "var d2 = 1_0e-1;", "var d3 = 3_0m;", "var d4 = .5_0;", "var k = GCSettings.IsServerGC;", "var s4 = $\"{(1_0 + 2_0e1)}\";",
            // [BUG-023] 5 lo hong QA bat o VS1.5B + bien the
            "using static System.Math;", "var r2 = Sqrt(16);", "using M = System.Math;", "var r3 = M.Sqrt(16);",
            "var avg = new[] { 1, 2, 3 }.Average();", "var avg2 = Enumerable.Average(xs);", "var dd = System.Double.MaxValue;", "var lg = System.Numerics.BigInteger.Log(n);",
            "var lg2 = BigInteger.Log10(n);", "global using static System.MathF;", "using N = global::System.Numerics.BigInteger;", "var e = Exp(2);", "var p2 = Pow(2, 3);",
            "var lg3 = Log(5);", "var rr = Round(x);", "var fl = Floor(x);", "var x2 = s.Select(v => v).Average(v => v);",
            // [BUG-029] lo hong QA bat o VS1.6: raw string lech dau nhay (ma that sau raw string bi an), Double, Sqrt, UInt64BitsToDouble, TotalProcessorTime.Ticks
            "var r = \"\"\"abc\"\"\"; var d = 1.5;", "var r = \"\"\"a \" b\"\"\"; System.Double x;", "var r = $\"\"\"{1.5}\"\"\";", "var r = $$\"\"\"{{Sqrt(2)}} {x}\"\"\";",
            "var r = \"\"\"\"q \"\"\" q\"\"\"\"; var z = Math.Sqrt(2);", "var r = \"\"\"\n  multi\n  line\n  \"\"\"; Double y;",
            "Func<long, long> f = M.Sqrt;", "var g = Sqrt<long>(4);", "var u = BitConverter.UInt64BitsToDouble(1UL);", "var u2 = BitConverter.DoubleToUInt64Bits(d);",
            "var u3 = BitConverter.UInt32BitsToSingle(1u);", "var t = Process.GetCurrentProcess().TotalProcessorTime.Ticks;", "var c = Environment.ProcessorCount;",
            "using System.Diagnostics;",
        ];
        foreach (string s in bad)
            Assert.True(Forbidden.IsMatch(StripCommentsAndStrings(s)), "khong bat duoc: " + s);

        string[] good =
        [
            "// double in comment\nvar s = \"1.5 float 1e5\"; int a = 0x1F; ulong h = 0xE220A8397B1DCDAFUL; uint u = 0x1E5u;",
            "var x = a.b.c; int[] arr = [1, 2]; long v = 1_000_000;",
            "const ulong Gamma = 0x9E3779B97F4A7C15UL;",
            "long v = 1_000_000; int w = 0xFF_EC; ulong b = 0b1010_0101UL; var s5 = $\"{1_000:N0} {v_1}\"; var a1e5 = 1; var f2 = 3; var i_0f = 2;",
            "var x = Math.Max(1, 2) + Math.Clamp(3, 1, 4) + Math.Abs(-1); var s = $\"{a:x4} {b}\"; public override int GetHashCode() => 1;",
            // [BUG-023] mau tot phai van xanh: alias noi bo, ten co chua Average/Exp/Log, using-declaration, Rounding
            "using K = CapitalPulse.Sim.Domain.Street.StreetEventCodes.Internal; using CapitalPulse.Sim.Domain.Primitives;",
            "var a = HourlyKitchenOracle.AverageByPeriod(h, p); var e = FixedMath.ExpQ32(x); long r = IntMath.MulDiv(1, 2, 3, Rounding.HalfAwayFromZero);",
            "using var scope = Open(); using (var y = Open()) { } var lr = LogRow(1); var ex = ExpNegQ32[3]; var pw = PowerOf2(3);",
            // [BUG-029] mau tot: raw string chua token cam (la chuoi, khong phai ma), raw noi suy voi lo hop le, ten co chua Ticks/Round
            "var r = \"\"\"double 1.5 Sqrt(2)\"\"\"; long n = 1;", "var r = $$\"\"\"{literal} {{n}}\"\"\"; long k = 2;", "long t = s.Ticks; var rd = Rounding.HalfAwayFromZero; var tl = TicksPerDay;",
        ];
        foreach (string s in good)
            Assert.DoesNotMatch(Forbidden, StripCommentsAndStrings(s));
    }

    /// <summary>[BUG-023] Static import/alias co the khai bao NGOAI file .cs (csproj <c>&lt;Using Include="System.Math" Static="true" /&gt;</c> hoac <c>Alias=</c>): project Sim khong duoc co.</summary>
    [Fact]
    public void SimProject_HasNoImplicitStaticOrAliasUsings_InCsproj()
    {
        string root = RepoPaths.SimProjectDir();
        foreach (string proj in Directory.GetFiles(root, "*.csproj").Concat(Directory.GetFiles(root, "Directory.Build.*")))
        {
            string xml = File.ReadAllText(proj);
            Assert.DoesNotMatch(new Regex(@"<Using\b[^>]*\b(?:Static|Alias)\s*=", RegexOptions.IgnoreCase), xml);
        }
        foreach (string up in new[] { Path.Combine(root, ".."), Path.Combine(root, "..", "..") })
            foreach (string f in Directory.GetFiles(up, "Directory.Build.*"))
                Assert.DoesNotMatch(new Regex(@"<Using\b[^>]*\b(?:Static|Alias)\s*=", RegexOptions.IgnoreCase), File.ReadAllText(f));
    }
}
