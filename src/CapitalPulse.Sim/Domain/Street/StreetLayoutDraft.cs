namespace CapitalPulse.Sim.Domain.Street;

// "Ban nhap" cua layout pho (04_technical_architecture_spec.md Sec 20.11): cau truc THUAN du lieu, moi truong bat buoc la nullable de
// StreetLayout.Create bao dung "thieu truong X" (vd regionRef.regionId). Loader (Infrastructure) doc JSON camelCase thang vao cac kieu nay
// (khong co thuoc tinh JSON nao o Domain -- Domain khong biet JSON). Ten truong khop 1-1 voi config/schema/street.schema.json.

public sealed record StreetLayoutDraft
{
    public int? SchemaVersion { get; init; }
    public int? StreetId { get; init; }
    public RegionRefDraft? RegionRef { get; init; }
    public string? NameKey { get; init; }
    public SegmentDraft? SimSegment { get; init; }
    public SegmentDraft? PresentationWindow { get; init; }
    public LimitsDraft? Limits { get; init; }
    public List<NodeDraft>? Nodes { get; init; }
    public List<EdgeDraft>? Edges { get; init; }
    public List<LotDraft>? Lots { get; init; }
    public List<StorefrontDraft>? Storefronts { get; init; }
    public PedestrianFlowDraft? PedestrianFlow { get; init; }
}

public sealed record RegionRefDraft
{
    public int? RegionId { get; init; }
    public string? AdminBoundaryVersion { get; init; }
}

/// <summary>Doan theo truc X (cm): <c>simSegment</c> = doan pho MO PHONG (200 m = 20.000 cm), <c>presentationWindow</c> = phan duoc VE (60 m, nam tron trong doan mo phong).</summary>
public sealed record SegmentDraft
{
    public int? StartXCm { get; init; }
    public int? EndXCm { get; init; }
}

public sealed record LimitsDraft
{
    public int? MaxSimulatedAgents { get; init; }
    public int? SoftSimulatedAgents { get; init; }
    public int? MaxRenderedAgents { get; init; }
}

public sealed record NodeDraft
{
    public int? Id { get; init; }
    public int? XCm { get; init; }
    public int? YCm { get; init; }
    public string? Tag { get; init; }
}

public sealed record EdgeDraft
{
    public int? A { get; init; }
    public int? B { get; init; }
    public int? LenCm { get; init; }
    public string? Kind { get; init; }
}

public sealed record LotDraft
{
    public int? Id { get; init; }
    public int? OrderIndex { get; init; }
    public int? FrontageCm { get; init; }
    public int? AreaSqmTenth { get; init; }
    public string? Kind { get; init; }
}

public sealed record StorefrontDraft
{
    public int? Id { get; init; }
    public int? LotId { get; init; }
    public int? DoorNode { get; init; }
    public string? FnbFormat { get; init; }
    public int? Seats { get; init; }
    public int? OrderStations { get; init; }
    public List<OpeningDraft>? OpeningHours { get; init; }
}

public sealed record OpeningDraft
{
    /// <summary>"*" (moi ngay) hoac "0".."6" (<c>Day % 7</c>).</summary>
    public string? Dow { get; init; }
    public int? OpenMin { get; init; }
    public int? CloseMin { get; init; }
}

public sealed record PedestrianFlowDraft
{
    public int? IntentPerDay { get; init; }
    public int? IotaBps { get; init; }
    public int? NuVisBps { get; init; }
    public string? HourPpmRef { get; init; }
    public List<int>? HourPpm { get; init; }
    public string? Source { get; init; }
}
