using System.Text.Json;
using CapitalPulse.Sim.Domain.Street;

namespace CapitalPulse.Sim.Infrastructure.Config;

public sealed class IncidentConfigException(IReadOnlyList<string> errors)
    : Exception("Cau hinh su co khong hop le: " + string.Join(" | ", errors))
{
    public IReadOnlyList<string> Errors { get; } = errors;
}

/// <summary>Ket qua nap: catalog + canh bao (vd "INC-xx thieu approvedLoIds => ep enabled=false").</summary>
public sealed record IncidentCatalogLoadResult(IncidentCatalog Catalog, IReadOnlyList<string> Warnings);

/// <summary>
/// Bo nap <c>config/streets/incidents.json</c> (04 Sec 20.7, VS1.5): danh muc su co canonical INC-01..09. Doc cac truong Sim can (code, defCode, scope, enabled, faultInjector, approvedLoIds, unlockTier, consequenceKinds,
/// trigger{kind, ppmPerTick, cooldownTicks}, responseWindowTicks, defaultResponse, duration.mode, effects[ArrivalMultiplierBps].mode); cac truong khac (legacyRefs, moscow, vs, responses...) duoc bo qua (tra cuu/UI).
/// <b>Chan nap (BR-049, Sec 20.7):</b> dinh nghia thieu <c>approvedLoIds</c>/<c>consequenceKinds</c>/<c>unlockTier</c> bi <b>ep <c>enabled=false</c></b> + canh bao (khong nem loi, giong "ep tat"). Thoi luong/cuong do cua bo phun loi
/// lay <b>MODE</b> cua PERT (bang <c>PertQuantile</c> chua co - SPEC GAP); phan hoi mac dinh phai la <c>DO_NOTHING</c> (BR-053, Eco 18.8.1).
/// <b>Cong CI release:</b> <see cref="IncidentCatalog.AssertReleaseSafe"/> tren catalog nap duoc (khong co injector nao bat).
/// </summary>
public static class IncidentCatalogJsonLoader
{
    public static IncidentCatalogLoadResult LoadFromFile(string path)
    {
        ArgumentException.ThrowIfNullOrEmpty(path);
        try { return LoadFromJson(File.ReadAllText(path)); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new IncidentConfigException([$"khong doc duoc file '{path}': {ex.Message}"]);
        }
    }

    public static IncidentCatalogLoadResult LoadFromJson(string json)
    {
        ArgumentNullException.ThrowIfNull(json);
        JsonDocument doc;
        try { doc = JsonDocument.Parse(json, new JsonDocumentOptions { AllowTrailingCommas = false, MaxDepth = 16 }); }
        catch (JsonException ex) { throw new IncidentConfigException([$"JSON khong hop le: {ex.Message}"]); }

        using (doc)
        {
            var errors = new List<string>(); var warnings = new List<string>();
            var root = doc.RootElement;
            if (root.ValueKind != JsonValueKind.Object) throw new IncidentConfigException(["goc phai la object."]);
            if (!root.TryGetProperty("schemaVersion", out var sv) || sv.ValueKind != JsonValueKind.Number || sv.GetInt32() != 1) errors.Add("schemaVersion phai = 1.");
            if (!root.TryGetProperty("incidents", out var arr) || arr.ValueKind != JsonValueKind.Array) { errors.Add("incidents: thieu hoac khong phai mang."); throw new IncidentConfigException(errors); }

            var defs = new List<IncidentDefinition>();
            int index = 0;
            foreach (var el in arr.EnumerateArray())
            {
                string label = $"incidents[{index++}]";
                var def = ParseOne(el, label, errors, warnings);
                if (def is not null) defs.Add(def);
            }
            if (errors.Count > 0) throw new IncidentConfigException(errors);
            try { return new IncidentCatalogLoadResult(new IncidentCatalog(defs), warnings); }
            catch (ArgumentException ex) { throw new IncidentConfigException([ex.Message]); }
        }
    }

    private static IncidentDefinition? ParseOne(JsonElement el, string label, List<string> errors, List<string> warnings)
    {
        string? code = Str(el, "code");
        if (code is null || !code.StartsWith("INC-", StringComparison.Ordinal) || !int.TryParse(code.AsSpan(4), out int number) || number is < 1 or > 9)
        {
            errors.Add($"{label}.code phai la 'INC-01'..'INC-09' (dang {(code ?? "thieu")}).");
            return null;
        }
        label = code;
        string? defCode = Str(el, "defCode");
        if (string.IsNullOrWhiteSpace(defCode)) errors.Add($"{label}.defCode: thieu.");
        IncidentScope scope = IncidentScope.Store;
        switch (Str(el, "scope"))
        {
            case "Store": scope = IncidentScope.Store; break;
            case "Street": scope = IncidentScope.Street; break;
            default: errors.Add($"{label}.scope phai la Store|Street."); break;
        }
        bool enabled = Bool(el, "enabled");
        bool injector = Bool(el, "faultInjector");
        var lo = StrList(el, "approvedLoIds"); var cons = StrList(el, "consequenceKinds"); string tier = Str(el, "unlockTier") ?? "";

        IncidentTriggerKind kind = IncidentTriggerKind.Derived; int ppm = 0, cooldown = 0;
        if (el.TryGetProperty("trigger", out var trig) && trig.ValueKind == JsonValueKind.Object)
        {
            switch (Str(trig, "kind"))
            {
                case "Derived": kind = IncidentTriggerKind.Derived; break;
                case "HazardPpm": kind = IncidentTriggerKind.HazardPpm; ppm = Int(trig, "ppmPerTick"); cooldown = Int(trig, "cooldownTicks"); break;
                default: errors.Add($"{label}.trigger.kind phai la Derived|HazardPpm (PerShift: VS3)."); break;
            }
            if (kind == IncidentTriggerKind.HazardPpm && (ppm < 1 || ppm > 1_000_000)) errors.Add($"{label}.trigger.ppmPerTick ngoai [1, 10^6].");
            if (kind == IncidentTriggerKind.HazardPpm && cooldown < 120) errors.Add($"{label}.trigger.cooldownTicks phai >= 120 (>= 2 gio game, Eco 18.4).");
        }
        else errors.Add($"{label}.trigger: thieu.");

        int window = Int(el, "responseWindowTicks");
        if (window < 0) errors.Add($"{label}.responseWindowTicks khong duoc am.");
        IncidentResponse def0 = IncidentResponse.DoNothing;
        string? dr = Str(el, "defaultResponse");
        if (dr != "DO_NOTHING") errors.Add($"{label}.defaultResponse phai la DO_NOTHING (BR-053, Eco 18.8.1).");

        int duration = 0, mult = 10_000;
        if (el.TryGetProperty("duration", out var d) && d.ValueKind == JsonValueKind.Object) duration = Int(d, "mode");
        if (el.TryGetProperty("effects", out var effs) && effs.ValueKind == JsonValueKind.Array)
            foreach (var ef in effs.EnumerateArray())
                if (Str(ef, "kind") == "ArrivalMultiplierBps") mult = Int(ef, "mode");
        if (kind == IncidentTriggerKind.HazardPpm && duration < 1) errors.Add($"{label}.duration.mode phai >= 1 (thoi luong, phut game).");

        // Chan nap: thieu LO duyet / he qua / bac mo khoa => ep tat (khong nem loi)
        if (enabled && (lo.Count == 0 || cons.Count == 0 || string.IsNullOrWhiteSpace(tier)))
        {
            warnings.Add($"{label}: enabled=true nhung thieu approvedLoIds/consequenceKinds/unlockTier => ep enabled=false (BR-049).");
            enabled = false;
        }
        if (errors.Count > 0 && (defCode is null)) return null;
        return new IncidentDefinition(number, defCode ?? "", scope, enabled, injector, lo, tier, cons, kind, window, def0, ppm, cooldown, duration, mult);
    }

    private static string? Str(JsonElement el, string name) => el.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;
    private static bool Bool(JsonElement el, string name) => el.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.True;
    private static int Int(JsonElement el, string name) => el.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.Number && v.TryGetInt32(out int i) ? i : -1;
    private static List<string> StrList(JsonElement el, string name)
    {
        var list = new List<string>();
        if (el.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.Array)
            foreach (var x in v.EnumerateArray()) if (x.ValueKind == JsonValueKind.String && x.GetString() is { Length: > 0 } s) list.Add(s);
        return list;
    }
}
