using System.Security.Cryptography;
using System.Text;
using CapitalPulse.Sim.Domain.Fnb;

namespace CapitalPulse.Sim.Domain.Street;

public enum LotKind : byte { PlayerStore = 0, NpcStore = 1, Vacant = 2 }

public sealed record RegionRef(int RegionId, string AdminBoundaryVersion);
public sealed record Segment(int StartXCm, int EndXCm)
{
    public int LengthCm => EndXCm - StartXCm;
}
public sealed record StreetLimits(int MaxSimulatedAgents, int SoftSimulatedAgents, int MaxRenderedAgents);
public sealed record Lot(ushort Id, int OrderIndex, int FrontageCm, int AreaSqmTenth, LotKind Kind);

/// <summary>Mat tien quan (view cong khai cua Street, Sec 20.1). <c>FnbFormat</c> la CHUOI (Street khong biet <c>FnbFormat</c> cua Company Operations, Sec 20.1 ly do #3);
/// loader/validator doi chieu voi tap ten hop le do ben goi cung cap. Khong co truong tien (BR-050).</summary>
public sealed record Storefront(ushort Id, ushort LotId, ushort DoorNode, string FnbFormat, int Seats, int OrderStations, StoreSchedule Schedule);

public sealed record PedestrianFlow(int IntentPerDay, int IotaBps, int NuVisBps, string HourPpmRef, IReadOnlyList<int> HourPpm, string Source);

/// <summary>Ngoai le nap layout: gom TAT CA loi (co duong dan truong) de nguoi sua file thay het mot lan (Sec 20.11 "sai =&gt; tu choi nap").</summary>
public sealed class StreetLayoutValidationException(IReadOnlyList<string> errors)
    : Exception("Layout pho khong hop le (" + errors.Count + " loi): " + string.Join(" | ", errors))
{
    public IReadOnlyList<string> Errors { get; } = errors;
}

/// <summary>Ngu canh kiem tra layout: tap ten <c>fnbFormat</c> hop le (do Application/Infrastructure cung cap tu <c>FnbFormat</c>), tran Sim cua lat cat
/// (128 o VS1-VS2, 256 tu VS3 -- 06_doi_chieu §4.2) va tham so Little.</summary>
public sealed record StreetLayoutRules(IReadOnlyCollection<string> KnownFnbFormats, int SliceSimCap, LittleParams Little)
{
    public const int SimCapVs1ToVs2 = 128;
    public const int SimCapFromVs3 = 256;

    /// <summary>Quy tac VS1/VS2 (tran Sim 128).</summary>
    public static StreetLayoutRules ForVs1(IReadOnlyCollection<string> knownFnbFormats)
        => new(knownFnbFormats, SimCapVs1ToVs2, new LittleParams());
}

/// <summary>
/// <b>Layout pho BAT BIEN sau khi nap</b> (04_technical_architecture_spec.md Sec 20.11, DEC-138; Aggregate Root "Street" cua context Street &amp; Pedestrians, DEC-130).
/// Tao DUY NHAT qua <see cref="Create"/> (Domain thuan, KHONG I/O): kiem tra toan bo hop le roi dung <see cref="Navigation"/> + tinh <see cref="LayoutHash"/>.
/// Layout khong chua tien/Ledger (BR-050). <c>n_street</c> = so quan mo phong = <c>Storefronts.Count</c> (DEC-148).
/// </summary>
public sealed class StreetLayout
{
    public int SchemaVersion => 1;
    public ushort StreetId { get; }
    public RegionRef Region { get; }
    public string NameKey { get; }
    public Segment SimSegment { get; }
    public Segment PresentationWindow { get; }
    public StreetLimits Limits { get; }
    public IReadOnlyList<NavNode> Nodes { get; }
    public IReadOnlyList<NavEdge> Edges { get; }
    public IReadOnlyList<Lot> Lots { get; }
    public IReadOnlyList<Storefront> Storefronts { get; }
    public PedestrianFlow Flow { get; }
    public NavGraph Navigation { get; }
    /// <summary>SHA-256 (hex thuong, 64 ky tu) cua JSON CHUAN TAC (khoa sap xep, so nguyen, khong khoang trang) -- khong phu thuoc CRLF/LF hay thu tu khoa/thu tu mang thuc the.</summary>
    public string LayoutHash { get; }
    public LittleEstimate Little { get; }

    private StreetLayout(ushort streetId, RegionRef region, string nameKey, Segment sim, Segment window, StreetLimits limits,
        NavNode[] nodes, NavEdge[] edges, Lot[] lots, Storefront[] storefronts, PedestrianFlow flow, NavGraph nav, LittleEstimate little)
    {
        StreetId = streetId; Region = region; NameKey = nameKey; SimSegment = sim; PresentationWindow = window; Limits = limits;
        Nodes = nodes; Edges = edges; Lots = lots; Storefronts = storefronts; Flow = flow; Navigation = nav; Little = little;
        LayoutHash = ComputeHash(this);
    }

    /// <summary>Quan mo phong theo id, hoac null.</summary>
    public Storefront? FindStorefront(ushort id) => Storefronts.FirstOrDefault(s => s.Id == id);

    public static StreetLayout Create(StreetLayoutDraft? draft, StreetLayoutRules rules)
    {
        ArgumentNullException.ThrowIfNull(rules);
        var errors = new List<string>();
        if (draft is null) throw new StreetLayoutValidationException(["layout rong (null)."]);

        // ---- 1. Dau trang ----
        if (draft.SchemaVersion != 1) errors.Add($"schemaVersion: phai = 1 (dang {(draft.SchemaVersion?.ToString() ?? "thieu")}).");
        ushort streetId = 0;
        if (draft.StreetId is null) errors.Add("streetId: thieu.");
        else if (draft.StreetId < 1 || draft.StreetId > ushort.MaxValue) errors.Add($"streetId={draft.StreetId} ngoai [1,65535].");
        else streetId = (ushort)draft.StreetId.Value;
        if (string.IsNullOrWhiteSpace(draft.NameKey)) errors.Add("nameKey: thieu (ten pho doc tu Region/i18n, khong hard-code).");

        RegionRef? region = null;
        if (draft.RegionRef is null) errors.Add("regionRef: thieu (regionId la diem noi duy nhat toi Region, BR-057).");
        else
        {
            if (draft.RegionRef.RegionId is null) errors.Add("regionRef.regionId: thieu (BR-057 -- khong co Region thi khong co mat do dan cu).");
            else if (draft.RegionRef.RegionId < 0) errors.Add($"regionRef.regionId={draft.RegionRef.RegionId} am.");
            if (string.IsNullOrWhiteSpace(draft.RegionRef.AdminBoundaryVersion)) errors.Add("regionRef.adminBoundaryVersion: thieu.");
            if (draft.RegionRef.RegionId is >= 0 && !string.IsNullOrWhiteSpace(draft.RegionRef.AdminBoundaryVersion))
                region = new RegionRef(draft.RegionRef.RegionId.Value, draft.RegionRef.AdminBoundaryVersion!);
        }

        // ---- 2. Doan mo phong, cua so trinh dien, gioi han ----
        Segment? sim = ReadSegment(draft.SimSegment, "simSegment", errors);
        Segment? window = ReadSegment(draft.PresentationWindow, "presentationWindow", errors);
        if (sim != null && window != null && (window.StartXCm < sim.StartXCm || window.EndXCm > sim.EndXCm))
            errors.Add($"presentationWindow [{window.StartXCm},{window.EndXCm}] khong nam tron trong simSegment [{sim.StartXCm},{sim.EndXCm}].");

        StreetLimits? limits = null;
        if (draft.Limits is null) errors.Add("limits: thieu.");
        else
        {
            var l = draft.Limits;
            bool ok = true;
            if (l.MaxSimulatedAgents is null || l.SoftSimulatedAgents is null || l.MaxRenderedAgents is null)
            { errors.Add("limits: thieu maxSimulatedAgents/softSimulatedAgents/maxRenderedAgents."); ok = false; }
            else
            {
                if (l.MaxSimulatedAgents < 1 || l.MaxSimulatedAgents > rules.SliceSimCap)
                { errors.Add($"limits.maxSimulatedAgents={l.MaxSimulatedAgents} ngoai [1,{rules.SliceSimCap}] (tran Sim cua lat cat)."); ok = false; }
                if (l.SoftSimulatedAgents < 1 || l.SoftSimulatedAgents > l.MaxSimulatedAgents)
                { errors.Add($"limits.softSimulatedAgents={l.SoftSimulatedAgents} phai trong [1,maxSimulatedAgents={l.MaxSimulatedAgents}]."); ok = false; }
                if (l.MaxRenderedAgents < 1)
                { errors.Add($"limits.maxRenderedAgents={l.MaxRenderedAgents} phai >= 1."); ok = false; }
            }
            if (ok) limits = new StreetLimits(l.MaxSimulatedAgents!.Value, l.SoftSimulatedAgents!.Value, l.MaxRenderedAgents!.Value);
        }

        // ---- 3. Nut, canh ----
        var nodes = new List<NavNode>();
        var nodeIds = new HashSet<int>();
        if (draft.Nodes is null || draft.Nodes.Count == 0) errors.Add("nodes: thieu hoac rong.");
        else
        {
            for (int i = 0; i < draft.Nodes.Count; i++)
            {
                var n = draft.Nodes[i];
                string path = $"nodes[{i}]";
                if (n is null) { errors.Add($"{path}: null."); continue; }
                bool ok = true;
                if (n.Id is null || n.Id < 0 || n.Id > ushort.MaxValue) { errors.Add($"{path}.id={(n.Id?.ToString() ?? "thieu")} ngoai [0,65535]."); ok = false; }
                else if (!nodeIds.Add(n.Id.Value)) { errors.Add($"{path}.id={n.Id} trung (id phai duy nhat)."); ok = false; }
                if (n.XCm is null || n.YCm is null) { errors.Add($"{path}: thieu xCm/yCm."); ok = false; }
                if (!IsIdentifier(n.Tag)) { errors.Add($"{path}.tag='{n.Tag}' khong hop le (chu cai dau, chi chu/so)."); ok = false; }
                if (ok && sim != null && (n.XCm < sim.StartXCm || n.XCm > sim.EndXCm))
                { errors.Add($"{path}.xCm={n.XCm} ngoai doan mo phong [{sim.StartXCm},{sim.EndXCm}]."); ok = false; }
                if (ok) nodes.Add(new NavNode((ushort)n.Id!.Value, n.XCm!.Value, n.YCm!.Value, n.Tag!));
            }
        }

        var edges = new List<NavEdge>();
        if (draft.Edges is null || draft.Edges.Count == 0) errors.Add("edges: thieu hoac rong.");
        else
        {
            var pairs = new HashSet<(int, int)>();
            for (int i = 0; i < draft.Edges.Count; i++)
            {
                var e = draft.Edges[i];
                string path = $"edges[{i}]";
                if (e is null) { errors.Add($"{path}: null."); continue; }
                if (e.A is null || e.B is null || e.LenCm is null) { errors.Add($"{path}: thieu a/b/lenCm."); continue; }
                bool ok = true;
                if (!nodeIds.Contains(e.A.Value)) { errors.Add($"{path}.a={e.A} khong ton tai trong nodes."); ok = false; }
                if (!nodeIds.Contains(e.B.Value)) { errors.Add($"{path}.b={e.B} khong ton tai trong nodes."); ok = false; }
                if (e.A == e.B) { errors.Add($"{path}: a == b ({e.A}) (khuyen)."); ok = false; }
                if (e.LenCm <= 0) { errors.Add($"{path}.lenCm={e.LenCm} phai > 0."); ok = false; }
                if (!IsIdentifier(e.Kind)) { errors.Add($"{path}.kind='{e.Kind}' khong hop le."); ok = false; }
                if (!ok) continue;
                int a = Math.Min(e.A.Value, e.B.Value), b = Math.Max(e.A.Value, e.B.Value);
                if (!pairs.Add((a, b))) { errors.Add($"{path}: canh {a}-{b} bi khai bao trung."); continue; }
                var na = nodes.FirstOrDefault(n => n.Id == a);
                var nb = nodes.FirstOrDefault(n => n.Id == b);
                if (na.Tag != null && nb.Tag != null)
                {
                    long dx = na.XCm - nb.XCm, dy = na.YCm - nb.YCm;
                    if ((long)e.LenCm.Value * e.LenCm.Value < dx * dx + dy * dy)
                    { errors.Add($"{path}.lenCm={e.LenCm} ngan hon khoang cach thang giua 2 nut (dx={dx}, dy={dy}) -- vo ly."); continue; }
                }
                edges.Add(new NavEdge((ushort)a, (ushort)b, e.LenCm.Value, e.Kind!));
            }
        }

        // ---- 4. Lo ----
        var lots = new List<Lot>();
        var lotIds = new Dictionary<int, LotKind>(); // chi de tra cuu, khong duyet
        var orderIdx = new HashSet<int>();
        if (draft.Lots is null || draft.Lots.Count == 0) errors.Add("lots: thieu hoac rong.");
        else
        {
            for (int i = 0; i < draft.Lots.Count; i++)
            {
                var l = draft.Lots[i];
                string path = $"lots[{i}]";
                if (l is null) { errors.Add($"{path}: null."); continue; }
                bool ok = true;
                if (l.Id is null || l.Id < 1 || l.Id > ushort.MaxValue) { errors.Add($"{path}.id={(l.Id?.ToString() ?? "thieu")} ngoai [1,65535]."); ok = false; }
                else if (lotIds.ContainsKey(l.Id.Value)) { errors.Add($"{path}.id={l.Id} trung."); ok = false; }
                if (l.OrderIndex is null || l.OrderIndex < 0) { errors.Add($"{path}.orderIndex thieu hoac am."); ok = false; }
                else if (!orderIdx.Add(l.OrderIndex.Value)) { errors.Add($"{path}.orderIndex={l.OrderIndex} trung."); ok = false; }
                if (l.FrontageCm is null || l.FrontageCm <= 0) { errors.Add($"{path}.frontageCm phai > 0."); ok = false; }
                if (l.AreaSqmTenth is null || l.AreaSqmTenth <= 0) { errors.Add($"{path}.areaSqmTenth phai > 0."); ok = false; }
                LotKind kind = default;
                if (!TryParseLotKind(l.Kind, out kind)) { errors.Add($"{path}.kind='{l.Kind}' phai la PlayerStore|NpcStore|Vacant."); ok = false; }
                if (!ok) continue;
                lotIds[l.Id!.Value] = kind;
                lots.Add(new Lot((ushort)l.Id.Value, l.OrderIndex!.Value, l.FrontageCm!.Value, l.AreaSqmTenth!.Value, kind));
            }
        }

        // ---- 5. Quan ----
        var storefronts = new List<Storefront>();
        var sfIds = new HashSet<int>();
        var lotsWithStore = new HashSet<int>();
        if (draft.Storefronts is null || draft.Storefronts.Count == 0) errors.Add("storefronts: thieu hoac rong (n_street >= 1, DEC-148).");
        else
        {
            for (int i = 0; i < draft.Storefronts.Count; i++)
            {
                var s = draft.Storefronts[i];
                string path = $"storefronts[{i}]";
                if (s is null) { errors.Add($"{path}: null."); continue; }
                bool ok = true;
                if (s.Id is null || s.Id < 1 || s.Id > ushort.MaxValue) { errors.Add($"{path}.id={(s.Id?.ToString() ?? "thieu")} ngoai [1,65535]."); ok = false; }
                else if (!sfIds.Add(s.Id.Value)) { errors.Add($"{path}.id={s.Id} trung."); ok = false; }
                if (s.LotId is null || !lotIds.TryGetValue(s.LotId.Value, out var lk)) { errors.Add($"{path}.lotId={(s.LotId?.ToString() ?? "thieu")} khong ton tai trong lots."); ok = false; }
                else
                {
                    if (lk == LotKind.Vacant) { errors.Add($"{path}.lotId={s.LotId} la lo Vacant nhung co quan."); ok = false; }
                    if (!lotsWithStore.Add(s.LotId.Value)) { errors.Add($"{path}.lotId={s.LotId} da co quan khac (1 lo toi da 1 quan)."); ok = false; }
                }
                if (s.DoorNode is null || !nodeIds.Contains(s.DoorNode.Value)) { errors.Add($"{path}.doorNode={(s.DoorNode?.ToString() ?? "thieu")} khong ton tai trong nodes."); ok = false; }
                if (string.IsNullOrWhiteSpace(s.FnbFormat) || !rules.KnownFnbFormats.Contains(s.FnbFormat, StringComparer.Ordinal))
                { errors.Add($"{path}.fnbFormat='{s.FnbFormat}' khong hop le (hop le: {string.Join(", ", rules.KnownFnbFormats)})."); ok = false; }
                if (s.Seats is null || s.Seats < 1) { errors.Add($"{path}.seats phai >= 1."); ok = false; }
                if (s.OrderStations is null || s.OrderStations < 1) { errors.Add($"{path}.orderStations phai >= 1."); ok = false; }
                StoreSchedule? schedule = ReadSchedule(s.OpeningHours, path + ".openingHours", errors);
                if (schedule is null) ok = false;
                if (ok) storefronts.Add(new Storefront((ushort)s.Id!.Value, (ushort)s.LotId!.Value, (ushort)s.DoorNode!.Value, s.FnbFormat!, s.Seats!.Value, s.OrderStations!.Value, schedule!));
            }
        }
        foreach (var lot in lots)
            if (lot.Kind != LotKind.Vacant && !lotsWithStore.Contains(lot.Id))
                errors.Add($"lots: lo id={lot.Id} loai {lot.Kind} nhung khong co storefront.");

        // ---- 6. Luu luong ----
        PedestrianFlow? flow = ReadFlow(draft.PedestrianFlow, errors);

        // ---- 7. Kiem tra do thi + Little (chi khi du lieu nen hop le) ----
        NavGraph? graph = null;
        LittleEstimate? little = null;
        if (draft.Nodes?.Count > 0 && draft.Edges?.Count > 0 && nodes.Count == draft.Nodes.Count && edges.Count == draft.Edges.Count)
        {
            graph = new NavGraph(nodes, edges);
            ushort first = nodes.Min(n => n.Id);
            var reachable = graph.ReachableFrom(first);
            if (reachable.Count != graph.NodeCount)
            {
                var missing = nodes.Select(n => n.Id).Except(reachable).ToArray();
                errors.Add($"do thi khong lien thong: nut [{string.Join(",", missing)}] khong toi duoc tu nut {first}.");
            }
            var spawns = nodes.Where(n => n.IsSpawn).Select(n => n.Id).ToArray();
            if (spawns.Length == 0) errors.Add("do thi khong co nut Spawn* nao (tag bat dau bang 'Spawn').");
            foreach (var sf in storefronts)
                if (spawns.Length > 0 && !spawns.Any(sp => graph.Distance(sp, sf.DoorNode) >= 0))
                    errors.Add($"storefront id={sf.Id}: doorNode={sf.DoorNode} khong toi duoc tu nut Spawn* nao.");

            if (errors.Count == 0 && limits != null && flow != null)
            {
                little = LittleLoadEstimator.Estimate(graph, storefronts, flow, limits.MaxSimulatedAgents, rules.Little);
                if (!little.Within)
                    errors.Add($"Little: tai uoc luong {FormatMilli(little.LoadMilliPersons)} (flow {FormatMilli(little.FlowMilliPersons)} + ghe {FormatMilli(little.SeatsMilliPersons)}) > 0,8 x tran Sim {limits.MaxSimulatedAgents} = {FormatMilli(little.LimitMilliPersons)}.");
            }
        }

        if (errors.Count > 0) throw new StreetLayoutValidationException(errors);

        return new StreetLayout(streetId, region!, draft.NameKey!, sim!, window!, limits!,
            [.. nodes.OrderBy(n => n.Id)], [.. edges.OrderBy(e => e.A).ThenBy(e => e.B)], [.. lots.OrderBy(l => l.Id)],
            [.. storefronts.OrderBy(s => s.Id)], flow!, graph!, little!);
    }


    /// <summary>milli-nguoi -> "x.y" bang so nguyen (khong float), chi de in thong bao.</summary>
    private static string FormatMilli(long milli) => $"{milli / 1000}.{milli % 1000 / 100}";

    private static Segment? ReadSegment(SegmentDraft? d, string path, List<string> errors)
    {
        if (d is null) { errors.Add($"{path}: thieu."); return null; }
        if (d.StartXCm is null || d.EndXCm is null) { errors.Add($"{path}: thieu startXCm/endXCm."); return null; }
        if (d.StartXCm >= d.EndXCm) { errors.Add($"{path}: startXCm={d.StartXCm} phai < endXCm={d.EndXCm}."); return null; }
        return new Segment(d.StartXCm.Value, d.EndXCm.Value);
    }

    private static StoreSchedule? ReadSchedule(List<OpeningDraft>? hours, string path, List<string> errors)
    {
        if (hours is null || hours.Count == 0) { errors.Add($"{path}: thieu hoac rong (moi quan can lich mo cua)."); return null; }
        var intervals = new List<OpeningInterval>();
        bool ok = true;
        for (int i = 0; i < hours.Count; i++)
        {
            var h = hours[i];
            string p = $"{path}[{i}]";
            if (h is null) { errors.Add($"{p}: null."); ok = false; continue; }
            int dow;
            if (h.Dow == "*") dow = OpeningInterval.AllDays;
            else if (h.Dow is { Length: 1 } && h.Dow[0] is >= '0' and <= '6') dow = h.Dow[0] - '0';
            else { errors.Add($"{p}.dow='{h.Dow}' phai la \"*\" hoac \"0\"..\"6\"."); ok = false; continue; }
            if (h.OpenMin is null || h.CloseMin is null) { errors.Add($"{p}: thieu openMin/closeMin."); ok = false; continue; }
            var iv = new OpeningInterval(dow, h.OpenMin.Value, h.CloseMin.Value);
            string? err = StoreSchedule.Validate(iv);
            if (err != null) { errors.Add($"{p}: {err}"); ok = false; continue; }
            intervals.Add(iv);
        }
        if (!ok) return null;
        try { return new StoreSchedule(intervals); }
        catch (ArgumentException ex) { errors.Add($"{path}: {ex.Message}"); return null; }
    }

    private static PedestrianFlow? ReadFlow(PedestrianFlowDraft? f, List<string> errors)
    {
        if (f is null) { errors.Add("pedestrianFlow: thieu."); return null; }
        bool ok = true;
        if (f.IntentPerDay is null || f.IntentPerDay < 1 || f.IntentPerDay > 6000)
        { errors.Add($"pedestrianFlow.intentPerDay={(f.IntentPerDay?.ToString() ?? "thieu")} phai trong [1,6000] (Region thieu mat do hoac = 0 => tu choi, BR-057)."); ok = false; }
        if (f.IotaBps is null || f.IotaBps < 1500 || f.IotaBps > 4500)
        { errors.Add($"pedestrianFlow.iotaBps={(f.IotaBps?.ToString() ?? "thieu")} ngoai [1500,4500] (Eco V-18-3)."); ok = false; }
        if (f.NuVisBps is null || f.NuVisBps < 10_000 || f.NuVisBps > 30_000)
        { errors.Add($"pedestrianFlow.nuVisBps={(f.NuVisBps?.ToString() ?? "thieu")} ngoai [10000,30000] (nu_vis in [1;3], Sec 20.4)."); ok = false; }
        if (string.IsNullOrWhiteSpace(f.Source)) { errors.Add("pedestrianFlow.source: thieu (nguon + asOf, DEC-064)."); ok = false; }
        if (f.HourPpm is null || f.HourPpm.Count != 24) { errors.Add($"pedestrianFlow.hourPpm phai co dung 24 gia tri (dang {f.HourPpm?.Count.ToString() ?? "thieu"})."); ok = false; }
        else
        {
            long sum = 0;
            foreach (int v in f.HourPpm)
            {
                if (v < 0 || v > 1_000_000) { errors.Add($"pedestrianFlow.hourPpm co gia tri {v} ngoai [0,1000000]."); ok = false; }
                sum += v;
            }
            if (sum != 1_000_000) { errors.Add($"pedestrianFlow.hourPpm: tong = {sum}, phai = 1.000.000 (Eco 2.3)."); ok = false; }
        }
        return ok ? new PedestrianFlow(f.IntentPerDay!.Value, f.IotaBps!.Value, f.NuVisBps!.Value, f.HourPpmRef ?? "", [.. f.HourPpm!], f.Source!) : null;
    }

    private static bool IsIdentifier(string? s)
    {
        if (string.IsNullOrEmpty(s) || !(s[0] is >= 'A' and <= 'Z' or >= 'a' and <= 'z')) return false;
        foreach (char c in s) if (!(c is >= 'A' and <= 'Z' or >= 'a' and <= 'z' or >= '0' and <= '9')) return false;
        return true;
    }

    private static bool TryParseLotKind(string? s, out LotKind kind)
    {
        switch (s)
        {
            case "PlayerStore": kind = LotKind.PlayerStore; return true;
            case "NpcStore": kind = LotKind.NpcStore; return true;
            case "Vacant": kind = LotKind.Vacant; return true;
            default: kind = default; return false;
        }
    }

    // ---- JSON chuan tac + hash ----

    /// <summary>JSON chuan tac cua layout (khoa sap theo thu tu ordinal, so nguyen, khong khoang trang; mang thuc the sap theo id).</summary>
    public string ToCanonicalJson() => CanonicalJson(this);

    private static string ComputeHash(StreetLayout l)
        => Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(CanonicalJson(l))));

    private static string CanonicalJson(StreetLayout l)
    {
        var root = new SortedDictionary<string, object>(StringComparer.Ordinal)
        {
            ["schemaVersion"] = 1L,
            ["streetId"] = (long)l.StreetId,
            ["regionRef"] = Obj(("regionId", (long)l.Region.RegionId), ("adminBoundaryVersion", l.Region.AdminBoundaryVersion)),
            ["nameKey"] = l.NameKey,
            ["simSegment"] = Obj(("startXCm", (long)l.SimSegment.StartXCm), ("endXCm", (long)l.SimSegment.EndXCm)),
            ["presentationWindow"] = Obj(("startXCm", (long)l.PresentationWindow.StartXCm), ("endXCm", (long)l.PresentationWindow.EndXCm)),
            ["limits"] = Obj(("maxSimulatedAgents", (long)l.Limits.MaxSimulatedAgents), ("softSimulatedAgents", (long)l.Limits.SoftSimulatedAgents), ("maxRenderedAgents", (long)l.Limits.MaxRenderedAgents)),
            ["nodes"] = l.Nodes.OrderBy(n => n.Id).Select(n => (object)Obj(("id", (long)n.Id), ("xCm", (long)n.XCm), ("yCm", (long)n.YCm), ("tag", n.Tag))).ToList(),
            ["edges"] = l.Edges.OrderBy(e => e.A).ThenBy(e => e.B).Select(e => (object)Obj(("a", (long)e.A), ("b", (long)e.B), ("lenCm", (long)e.LenCm), ("kind", e.Kind))).ToList(),
            ["lots"] = l.Lots.OrderBy(x => x.Id).Select(x => (object)Obj(("id", (long)x.Id), ("orderIndex", (long)x.OrderIndex), ("frontageCm", (long)x.FrontageCm), ("areaSqmTenth", (long)x.AreaSqmTenth), ("kind", x.Kind.ToString()))).ToList(),
            ["storefronts"] = l.Storefronts.OrderBy(s => s.Id).Select(s => (object)Obj(
                ("id", (long)s.Id), ("lotId", (long)s.LotId), ("doorNode", (long)s.DoorNode), ("fnbFormat", s.FnbFormat), ("seats", (long)s.Seats), ("orderStations", (long)s.OrderStations),
                ("openingHours", s.Schedule.Intervals.OrderBy(i => i.DayOfWeek).ThenBy(i => i.OpenMin).ThenBy(i => i.CloseMin)
                    .Select(i => (object)Obj(("dow", i.DayOfWeek == OpeningInterval.AllDays ? "*" : i.DayOfWeek.ToString()), ("openMin", (long)i.OpenMin), ("closeMin", (long)i.CloseMin))).ToList()))).ToList(),
            ["pedestrianFlow"] = Obj(("intentPerDay", (long)l.Flow.IntentPerDay), ("iotaBps", (long)l.Flow.IotaBps), ("nuVisBps", (long)l.Flow.NuVisBps),
                ("hourPpmRef", l.Flow.HourPpmRef), ("hourPpm", l.Flow.HourPpm.Select(v => (object)(long)v).ToList()), ("source", l.Flow.Source)),
        };
        var sb = new StringBuilder();
        WriteCanonical(sb, root);
        return sb.ToString();
    }

    private static SortedDictionary<string, object> Obj(params (string Key, object Value)[] pairs)
    {
        var d = new SortedDictionary<string, object>(StringComparer.Ordinal);
        foreach (var (k, v) in pairs) d[k] = v;
        return d;
    }

    private static void WriteCanonical(StringBuilder sb, object value)
    {
        switch (value)
        {
            case long n: sb.Append(n); break; // so nguyen, khong dinh dang theo culture
            case string s: WriteString(sb, s); break;
            case SortedDictionary<string, object> obj:
                sb.Append('{');
                bool first = true;
                foreach (var kv in obj) // SortedDictionary duyet theo khoa (ordinal) -- tat dinh
                {
                    if (!first) sb.Append(',');
                    first = false;
                    WriteString(sb, kv.Key);
                    sb.Append(':');
                    WriteCanonical(sb, kv.Value);
                }
                sb.Append('}');
                break;
            case List<object> list:
                sb.Append('[');
                for (int i = 0; i < list.Count; i++)
                {
                    if (i > 0) sb.Append(',');
                    WriteCanonical(sb, list[i]);
                }
                sb.Append(']');
                break;
            default: throw new InvalidOperationException("Kieu khong ho tro trong JSON chuan tac: " + value.GetType());
        }
    }

    private static void WriteString(StringBuilder sb, string s)
    {
        sb.Append('"');
        foreach (char c in s)
        {
            if (c == '"') sb.Append("\\\"");
            else if (c == '\\') sb.Append("\\\\");
            else if (c < 0x20 || c > 0x7E) sb.Append("\\u").Append(((int)c).ToString("x4", System.Globalization.CultureInfo.InvariantCulture));
            else sb.Append(c);
        }
        sb.Append('"');
    }
}
