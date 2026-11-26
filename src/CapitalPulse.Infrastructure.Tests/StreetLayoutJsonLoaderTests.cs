using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using CapitalPulse.Sim.Domain.Primitives;
using CapitalPulse.Sim.Domain.Street;
using CapitalPulse.Sim.Infrastructure.Config;
using CapitalPulse.Sim.Tests.Support;

namespace CapitalPulse.Infrastructure.Tests;

/// <summary>
/// VS1.2: <see cref="StreetLayoutJsonLoader"/> + <c>config/streets/sample.street.json</c> (04 Sec 20.11, 20.13). Khong can Postgres.
/// Tieu chi: (1) layoutHash giong nhau tren CRLF/LF va thu tu khoa khac nhau; (2) 5 file sai bi tu choi kem thong bao ro;
/// fuzz 1.000 file JSON ngau nhien (bien di tu file mau) khong crash -- chi ra layout hop le hoac <see cref="StreetLayoutValidationException"/>.
/// </summary>
public class StreetLayoutJsonLoaderTests
{
    private static string SamplePath => Path.Combine(RepoPaths.ConfigDir(), "streets", "sample.street.json");
    private static string SampleText => File.ReadAllText(SamplePath);

    private static StreetLayout Load(string json) => StreetLayoutJsonLoader.LoadFromJson(json);

    [Fact]
    public void SampleFile_Loads_AndMatchesTheCodeBuiltFixtureExactly()
    {
        var fromFile = StreetLayoutJsonLoader.LoadFromFile(SamplePath);
        var fromCode = StreetLayout.Create(TestLayouts.Valid(), TestLayouts.Rules);

        Assert.Equal(fromCode.LayoutHash, fromFile.LayoutHash); // file == fixture Eco 18.8.7 + Designer 1.2 viet bang ma
        Assert.Equal(20000, fromFile.SimSegment.LengthCm);       // 200 m
        Assert.Equal(6000, fromFile.PresentationWindow.LengthCm); // 60 m, nam tron trong doan mo phong
        Assert.Equal(3, fromFile.Lots.Count);
        Assert.Single(fromFile.Storefronts);
        Assert.Equal("Beverage", fromFile.Storefronts[0].FnbFormat);
        Assert.Equal(1_000_000, fromFile.Flow.HourPpm.Sum());
        Assert.True(fromFile.Little.Within);
        Assert.Equal("e8a4e5db28cd30695472e523a903846915ffe669cad1738b6d426ba52fabd080", fromFile.LayoutHash);
    }

    [Fact]
    public void LayoutHash_SameAcrossCrlfLfAndWhitespace()
    {
        string lf = SampleText.Replace("\r\n", "\n");
        string crlf = lf.Replace("\n", "\r\n");
        string minified = JsonNode.Parse(lf)!.ToJsonString(); // khong khoang trang
        string h = Load(lf).LayoutHash;
        Assert.Equal(h, Load(crlf).LayoutHash);
        Assert.Equal(h, Load(minified).LayoutHash);
    }

    [Fact]
    public void LayoutHash_SameForFileWithUtf8BomAndCrlf()
    {
        string path = Path.Combine(Path.GetTempPath(), $"cp_street_{Environment.ProcessId}_{Guid.NewGuid():N}.street.json");
        try
        {
            string crlf = SampleText.Replace("\r\n", "\n").Replace("\n", "\r\n");
            File.WriteAllText(path, crlf, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true)); // co BOM
            Assert.Equal(Load(SampleText).LayoutHash, StreetLayoutJsonLoader.LoadFromFile(path).LayoutHash);
        }
        finally { File.Delete(path); }
    }

    [Fact]
    public void LayoutHash_SameWhenObjectKeysAreInDifferentOrder_AtEveryLevel()
    {
        var node = JsonNode.Parse(SampleText)!;
        string h = Load(SampleText).LayoutHash;
        ulong seed = 7;
        for (int trial = 0; trial < 20; trial++)
        {
            string reordered = ReorderKeys(node, ref seed).ToJsonString();
            Assert.Equal(h, Load(reordered).LayoutHash);
        }
        // sap xep nguoc ten khoa
        Assert.Equal(h, Load(ReverseKeys(node).ToJsonString()).LayoutHash);
    }

    [Fact]
    public void LayoutHash_SameWhenEntityArraysAreReordered()
    {
        var node = JsonNode.Parse(SampleText)!.AsObject();
        foreach (string name in new[] { "nodes", "edges", "lots" })
        {
            var arr = node[name]!.AsArray();
            var items = arr.Select(x => x!.DeepClone()).Reverse().ToList();
            arr.Clear();
            foreach (var it in items) arr.Add(it);
        }
        Assert.Equal(Load(SampleText).LayoutHash, Load(node.ToJsonString()).LayoutHash);
    }

    // ---- 5 file sai (tieu chi 2) tu file mau ----

    private static string Mutate(Action<JsonObject> edit)
    {
        var o = JsonNode.Parse(SampleText)!.AsObject();
        edit(o);
        return o.ToJsonString();
    }

    private static void AssertRejected(string json, string fragment)
    {
        var ex = Assert.Throws<StreetLayoutValidationException>(() => Load(json));
        Assert.Contains(ex.Errors, e => e.Contains(fragment, StringComparison.Ordinal));
        Assert.False(string.IsNullOrWhiteSpace(ex.Message));
    }

    [Fact]
    public void BadFile1_DuplicateId_Rejected()
        => AssertRejected(Mutate(o => o["nodes"]![3]!["id"] = 2), "trung");

    [Fact]
    public void BadFile2_DisconnectedGraph_Rejected()
        => AssertRejected(Mutate(o => o["edges"]!.AsArray().RemoveAt(3)), "khong lien thong");

    [Fact]
    public void BadFile3_HourPpmNotOneMillion_Rejected()
        => AssertRejected(Mutate(o => o["pedestrianFlow"]!["hourPpm"]![16] = 95001), "tong = 1000001");

    [Fact]
    public void BadFile4_WrongCloseMin_Rejected()
        => AssertRejected(Mutate(o => o["storefronts"]![0]!["openingHours"]![0]!["closeMin"] = 360), "closeMin=360 phai > openMin=360");

    [Fact]
    public void BadFile5_MissingRegionId_Rejected()
        => AssertRejected(Mutate(o => o["regionRef"]!.AsObject().Remove("regionId")), "regionRef.regionId: thieu");

    // ---- Chat che cau truc ----

    [Fact]
    public void UnknownField_DuplicateKey_Comments_TrailingComma_WrongTypes_AllRejectedAsValidationErrors()
    {
        AssertRejected(Mutate(o => o["extra"] = 1), "JSON khong hop le");
        AssertRejected(Mutate(o => o["streetId"] = "1"), "JSON khong hop le");           // so dang chuoi
        AssertRejected(Mutate(o => o["pedestrianFlow"]!["intentPerDay"] = 1.5), "JSON khong hop le"); // so thuc
        AssertRejected("{\"schemaVersion\":1,\"schemaVersion\":1}", "JSON khong hop le");  // khoa trung
        AssertRejected(SampleText.Replace("\"streetId\": 1,", "// ghi chu\n\"streetId\": 1,"), "JSON khong hop le");
        AssertRejected(SampleText.Replace("\"streetId\": 1,", "\"streetId\": 1,,"), "JSON khong hop le");
        AssertRejected("", "JSON khong hop le");
        AssertRejected("null", "JSON la 'null'");
        AssertRejected("[]", "JSON khong hop le");
        AssertRejected("{\"schemaVersion\":1", "JSON khong hop le");                      // cut ngang
    }

    [Fact]
    public void MissingFile_IsAValidationError_NotAnIoCrash()
    {
        var ex = Assert.Throws<StreetLayoutValidationException>(() => StreetLayoutJsonLoader.LoadFromFile(Path.Combine(RepoPaths.ConfigDir(), "streets", "khong_co.json")));
        Assert.Contains("khong doc duoc file", ex.Errors[0]);
    }

    [Fact]
    public void RulesForVs1_UsesFnbFormatEnumNames_AndSimCap128()
    {
        var rules = StreetLayoutJsonLoader.RulesForVs1();
        Assert.Equal(128, rules.SliceSimCap);
        Assert.Contains("Beverage", rules.KnownFnbFormats);
        Assert.Contains("HotPot", rules.KnownFnbFormats);
        AssertRejected(Mutate(o => o["storefronts"]![0]!["fnbFormat"] = "NuocCafe"), "fnbFormat");
    }

    [Fact]
    public void JsonSchemaFile_IsValidJson_AndListsExactlyTheFieldsTheLoaderAccepts()
    {
        var schema = JsonNode.Parse(File.ReadAllText(Path.Combine(RepoPaths.ConfigDir(), "schema", "street.schema.json")))!.AsObject();
        var required = schema["required"]!.AsArray().Select(x => x!.GetValue<string>()).OrderBy(x => x, StringComparer.Ordinal).ToArray();
        var topLevelOfSample = JsonNode.Parse(SampleText)!.AsObject().Select(kv => kv.Key).OrderBy(x => x, StringComparer.Ordinal).ToArray();
        Assert.Equal(topLevelOfSample, required);   // schema.required == khoa cap 1 cua file mau (== cac truong ban nhap Domain)
        Assert.False(schema["additionalProperties"]!.GetValue<bool>());

        // moi khoa schema.properties phai la truong that cua ban nhap Domain (camelCase) -> khong lech ten giua schema va loader
        var draftProps = typeof(StreetLayoutDraft).GetProperties().Select(p => JsonNamingPolicy.CamelCase.ConvertName(p.Name)).OrderBy(x => x, StringComparer.Ordinal).ToArray();
        var schemaProps = schema["properties"]!.AsObject().Select(kv => kv.Key).OrderBy(x => x, StringComparer.Ordinal).ToArray();
        Assert.Equal(draftProps, schemaProps);
    }

    // ---- Fuzz 1.000 file (tieu chi: "fuzz 1.000 file JSON ngau nhien khong crash") ----

    [Fact]
    public void Fuzz_ThousandMutatedFiles_NeverCrash_OnlyLayoutOrValidationException()
    {
        string baseText = SampleText.Replace("\r\n", "\n");
        ulong state = 20_251_123UL;
        int accepted = 0, rejected = 0;
        for (int i = 0; i < 1000; i++)
        {
            string text = (i % 4 == 3) ? MutateText(baseText, ref state) : MutateTree(baseText, ref state);
            try
            {
                var layout = Load(text);
                Assert.NotNull(layout.LayoutHash);
                accepted++;
            }
            catch (StreetLayoutValidationException ex)
            {
                Assert.NotEmpty(ex.Errors);
                rejected++;
            }
            // moi ngoai le khac (NullReference, InvalidCast, Overflow, JsonException tho...) lam test do
        }
        Assert.Equal(1000, accepted + rejected);
        Assert.True(rejected >= 300, $"dot bien qua nhe: chi {rejected}/1000 bi tu choi");
    }

    private static ulong Next(ref ulong s) => SplitMix64.Next(ref s) >> 8;

    private static string MutateText(string text, ref ulong s)
    {
        var sb = new StringBuilder(text);
        int edits = 1 + (int)(Next(ref s) % 3);
        for (int e = 0; e < edits && sb.Length > 0; e++)
        {
            int pos = (int)(Next(ref s) % (ulong)sb.Length);
            switch (Next(ref s) % 4)
            {
                case 0: sb.Remove(pos, 1); break;
                case 1: sb.Insert(pos, "{[,:\"0-9x\\"[(int)(Next(ref s) % 10)]); break;
                case 2: sb.Length = pos; break;                  // cat cut
                default: sb[pos] = (char)(32 + (int)(Next(ref s) % 90)); break;
            }
        }
        return sb.ToString();
    }

    private static string MutateTree(string text, ref ulong s)
    {
        var root = JsonNode.Parse(text)!;
        int edits = 1 + (int)(Next(ref s) % 3);
        for (int e = 0; e < edits; e++)
        {
            // chon ngau nhien 1 nut (duyet DFS co thu tu on dinh)
            var all = new List<JsonNode>();
            Collect(root, all);
            var target = all[(int)(Next(ref s) % (ulong)all.Count)];
            JsonNode? replacement = (Next(ref s) % 10) switch
            {
                0 => null,
                1 => "x",
                2 => -1,
                3 => int.MaxValue,
                4 => 0,
                5 => 1.5,
                6 => new JsonArray(),
                7 => new JsonObject(),
                8 => true,
                _ => 65536,
            };
            switch (target.Parent)
            {
                case JsonObject po:
                    string key = po.First(kv => ReferenceEquals(kv.Value, target)).Key;
                    if (Next(ref s) % 4 == 0) po.Remove(key); else po[key] = replacement;
                    break;
                case JsonArray pa:
                    int idx = pa.IndexOf(target);
                    if (Next(ref s) % 4 == 0) pa.RemoveAt(idx); else pa[idx] = replacement;
                    break;
                default:
                    break; // goc: bo qua
            }
        }
        return root.ToJsonString();
    }

    private static void Collect(JsonNode n, List<JsonNode> acc)
    {
        if (n is JsonObject o) foreach (var kv in o) { if (kv.Value != null) { acc.Add(kv.Value); Collect(kv.Value, acc); } }
        else if (n is JsonArray a) foreach (var x in a) { if (x != null) { acc.Add(x); Collect(x, acc); } }
    }

    private static JsonNode ReorderKeys(JsonNode n, ref ulong s)
    {
        switch (n)
        {
            case JsonObject o:
                var pairs = new List<(string Key, JsonNode? Value)>();
                foreach (var kv in o) pairs.Add((kv.Key, kv.Value == null ? null : ReorderKeys(kv.Value, ref s)));
                for (int i = pairs.Count - 1; i > 0; i--)
                {
                    int j = (int)(Next(ref s) % (ulong)(i + 1));
                    (pairs[i], pairs[j]) = (pairs[j], pairs[i]);
                }
                var r = new JsonObject();
                foreach (var (k, v) in pairs) r[k] = v;
                return r;
            case JsonArray a:
                var arr = new JsonArray();
                foreach (var x in a) arr.Add(x == null ? null : ReorderKeys(x, ref s));
                return arr;
            default:
                return n.DeepClone();
        }
    }

    private static JsonNode ReverseKeys(JsonNode n)
    {
        switch (n)
        {
            case JsonObject o:
                var r = new JsonObject();
                foreach (var kv in o.Reverse()) r[kv.Key] = kv.Value == null ? null : ReverseKeys(kv.Value);
                return r;
            case JsonArray a:
                var arr = new JsonArray();
                foreach (var x in a) arr.Add(x == null ? null : ReverseKeys(x));
                return arr;
            default:
                return n.DeepClone();
        }
    }
}

public class DayPeriodsJsonLoaderTests
{
    private static string Path_ => Path.Combine(RepoPaths.ConfigDir(), "clock", "day_periods.json");

    [Fact]
    public void DefaultFile_Loads_WithEconomistBoundaries_And30MinuteTransition()
    {
        var cfg = DayPeriodsJsonLoader.LoadFromFile(Path_);
        Assert.Equal(new[] { 300, 660, 840, 1080 }, cfg.Policy.StartMinutes());
        Assert.Equal(30, cfg.TransitionHalfWindowMinutes);
        // buoi dung nhu mac dinh
        for (int m = 0; m < 1440; m++)
            Assert.Equal(CapitalPulse.Sim.Domain.Time.DayPeriodPolicy.Default.Of(m), cfg.Policy.Of(m));
    }

    [Fact]
    public void ShiftedBoundariesWithinSixtyMinutes_AreAccepted_AndChangeTheMapping()
    {
        var cfg = DayPeriodsJsonLoader.LoadFromJson("{\"schemaVersion\":1,\"startMinutes\":[330,660,840,1095],\"transitionHalfWindowMinutes\":15}");
        Assert.Equal(CapitalPulse.Sim.Domain.Time.DayPeriod.Morning, cfg.Policy.Of(330));
        Assert.Equal(CapitalPulse.Sim.Domain.Time.DayPeriod.Evening, cfg.Policy.Of(329));
        Assert.Equal(15, cfg.TransitionHalfWindowMinutes);
    }

    [Theory]
    [InlineData("{\"schemaVersion\":1,\"startMinutes\":[300,660,840],\"transitionHalfWindowMinutes\":30}", "startMinutes")]          // thieu moc
    [InlineData("{\"schemaVersion\":1,\"startMinutes\":[300,660,660,1080],\"transitionHalfWindowMinutes\":30}", "tang NGAT")]       // khong tang ngat
    [InlineData("{\"schemaVersion\":1,\"startMinutes\":[200,660,840,1080],\"transitionHalfWindowMinutes\":30}", "lech qua")]        // lech > 60
    [InlineData("{\"schemaVersion\":2,\"startMinutes\":[300,660,840,1080],\"transitionHalfWindowMinutes\":30}", "schemaVersion")]
    [InlineData("{\"schemaVersion\":1,\"startMinutes\":[300,660,840,1080]}", "transitionHalfWindowMinutes: thieu")]
    [InlineData("{\"schemaVersion\":1,\"startMinutes\":[300,660,840,1080],\"transitionHalfWindowMinutes\":-1}", "khong duoc am")]
    [InlineData("{\"schemaVersion\":1,\"startMinutes\":[300,660,840,1080],\"transitionHalfWindowMinutes\":30,\"x\":1}", "JSON khong hop le")]
    [InlineData("not json", "JSON khong hop le")]
    [InlineData("null", "null")]
    public void InvalidConfig_IsRejectedWithClearMessage(string json, string fragment)
    {
        var ex = Assert.Throws<ClockConfigException>(() => DayPeriodsJsonLoader.LoadFromJson(json));
        Assert.Contains(ex.Errors, e => e.Contains(fragment, StringComparison.Ordinal));
    }

    [Fact]
    public void MissingFile_IsAConfigError()
        => Assert.Throws<ClockConfigException>(() => DayPeriodsJsonLoader.LoadFromFile(Path.Combine(RepoPaths.ConfigDir(), "clock", "none.json")));

    [Fact]
    public void TransitionWindow_IsNotPartOfTheSimPolicy()
    {
        // Doi transitionHalfWindowMinutes KHONG doi chinh sach buoi cua Sim (chi la tham so trinh dien cua client, Sec 20.4A).
        var a = DayPeriodsJsonLoader.LoadFromJson("{\"schemaVersion\":1,\"startMinutes\":[300,660,840,1080],\"transitionHalfWindowMinutes\":0}");
        var b = DayPeriodsJsonLoader.LoadFromJson("{\"schemaVersion\":1,\"startMinutes\":[300,660,840,1080],\"transitionHalfWindowMinutes\":90}");
        Assert.Equal(a.Policy.StartMinutes(), b.Policy.StartMinutes());
        Assert.NotEqual(a.TransitionHalfWindowMinutes, b.TransitionHalfWindowMinutes);
    }
}
