using CapitalPulse.Sim.Domain.Street;

namespace CapitalPulse.Sim.Tests.Support;

/// <summary>
/// Ban nhap layout hop le dung nhu <c>config/streets/sample.street.json</c> (Eco 01 Sec 18.8.7 fixture VS1 + Designer 02 Sec 1.2: 200 m / cua so 60 m /
/// quan nguoi choi o lo A6, tam x=97,5 m) dung bang MA -- de test Domain khong phu thuoc file, va de Infrastructure.Tests doi chieu
/// <c>layoutHash</c> file == layoutHash ban nay. Public vi Infrastructure.Tests tham chieu project test nay.
/// </summary>
public static class TestLayouts
{
    public static readonly string[] KnownFormats = ["HotPot", "Beverage", "StreetSnack", "RiceMeal", "OfficePho", "Freeform"];

    public static StreetLayoutRules Rules => StreetLayoutRules.ForVs1(KnownFormats);

    public static readonly int[] UniversityHourPpm =
    [
        2000, 1000, 0, 0, 0, 2000, 10000, 35000, 50000, 45000, 40000, 55000,
        65000, 50000, 60000, 90000, 95000, 80000, 70000, 75000, 75000, 55000, 35000, 10000,
    ];

    public static StreetLayoutDraft Valid() => new()
    {
        SchemaVersion = 1,
        StreetId = 1,
        RegionRef = new RegionRefDraft { RegionId = 1, AdminBoundaryVersion = "vs1-fixture" },
        NameKey = "street.sample.name",
        SimSegment = new SegmentDraft { StartXCm = 0, EndXCm = 20000 },
        PresentationWindow = new SegmentDraft { StartXCm = 7000, EndXCm = 13000 },
        Limits = new LimitsDraft { MaxSimulatedAgents = 128, SoftSimulatedAgents = 96, MaxRenderedAgents = 30 },
        Nodes =
        [
            new() { Id = 0, XCm = 0, YCm = 0, Tag = "SpawnWest" },
            new() { Id = 1, XCm = 7000, YCm = 0, Tag = "WindowWest" },
            new() { Id = 2, XCm = 9750, YCm = 0, Tag = "Walk" },
            new() { Id = 3, XCm = 9750, YCm = 150, Tag = "Door" },
            new() { Id = 4, XCm = 13000, YCm = 0, Tag = "WindowEast" },
            new() { Id = 5, XCm = 20000, YCm = 0, Tag = "SpawnEast" },
        ],
        Edges =
        [
            new() { A = 0, B = 1, LenCm = 7000, Kind = "Sidewalk" },
            new() { A = 1, B = 2, LenCm = 2750, Kind = "Sidewalk" },
            new() { A = 2, B = 3, LenCm = 150, Kind = "Door" },
            new() { A = 2, B = 4, LenCm = 3250, Kind = "Sidewalk" },
            new() { A = 4, B = 5, LenCm = 7000, Kind = "Sidewalk" },
        ],
        Lots =
        [
            new() { Id = 1, OrderIndex = 4, FrontageCm = 500, AreaSqmTenth = 600, Kind = "Vacant" },
            new() { Id = 2, OrderIndex = 5, FrontageCm = 500, AreaSqmTenth = 600, Kind = "PlayerStore" },
            new() { Id = 3, OrderIndex = 6, FrontageCm = 500, AreaSqmTenth = 600, Kind = "Vacant" },
        ],
        Storefronts =
        [
            new()
            {
                Id = 1, LotId = 2, DoorNode = 3, FnbFormat = "Beverage", Seats = 24, OrderStations = 1,
                OpeningHours = [new() { Dow = "*", OpenMin = 360, CloseMin = 1320 }],
            },
        ],
        PedestrianFlow = new PedestrianFlowDraft
        {
            IntentPerDay = 360, IotaBps = 3000, NuVisBps = 10000, HourPpmRef = "h.universityDistrict",
            HourPpm = [.. UniversityHourPpm],
            Source = "Eco 01 s18.8.7 fixture VS1 (Khu DH, thu Tu, n_region=4 => I=360) [GIA DINH]; h(hour) Eco 2.3",
        },
    };

    /// <summary>Doi tuong hop le + sua 1 phan; dung <c>with</c>.</summary>
    public static StreetLayoutDraft With(Func<StreetLayoutDraft, StreetLayoutDraft> change) => change(Valid());

    /// <summary>Layout hop le voi so ghe / nhu cau / gio mo / dinh dang tuy chinh (dung cho kich ban cang thang va lau/com).</summary>
    public static StreetLayout Custom(int? seats = null, int? intentPerDay = null, string? format = null, int? openMin = null, int? closeMin = null, int? stations = null)
    {
        var d = Valid();
        var sf = d.Storefronts![0] with
        {
            Seats = seats ?? d.Storefronts[0].Seats,
            FnbFormat = format ?? d.Storefronts[0].FnbFormat,
            OrderStations = stations ?? d.Storefronts[0].OrderStations,
            OpeningHours = [new OpeningDraft { Dow = "*", OpenMin = openMin ?? 360, CloseMin = closeMin ?? 1320 }],
        };
        d = d with
        {
            Storefronts = [sf],
            PedestrianFlow = d.PedestrianFlow! with { IntentPerDay = intentPerDay ?? d.PedestrianFlow.IntentPerDay },
        };
        return StreetLayout.Create(d, Rules);
    }

    /// <summary>Hai quan (storefront 1 o lo A6, storefront 2 o lo A5 co cua rieng nut 6) de test tim lai sau balk.</summary>
    public static StreetLayout TwoStores(int? intentPerDay = null)
    {
        var d = Valid();
        if (intentPerDay is { } ipd) d = d with { PedestrianFlow = d.PedestrianFlow! with { IntentPerDay = ipd } };
        d = d with
        {
            Nodes = [.. d.Nodes!, new NodeDraft { Id = 6, XCm = 9250, YCm = 150, Tag = "Door" }],
            Edges = [.. d.Edges!, new EdgeDraft { A = 1, B = 6, LenCm = 2300, Kind = "Sidewalk" }],
            Lots = [.. d.Lots!.Select(l => l.Id == 1 ? l with { Kind = "NpcStore" } : l)],
            Storefronts =
            [
                .. d.Storefronts!,
                new StorefrontDraft
                {
                    Id = 2, LotId = 1, DoorNode = 6, FnbFormat = "Beverage", Seats = 24, OrderStations = 1,
                    OpeningHours = [new OpeningDraft { Dow = "*", OpenMin = 360, CloseMin = 1320 }],
                },
            ],
        };
        return StreetLayout.Create(d, Rules);
    }

    /// <summary>Tao layout, mong bi tu choi, tra ve danh sach loi.</summary>
    public static IReadOnlyList<string> Rejected(StreetLayoutDraft draft, StreetLayoutRules? rules = null)
    {
        try
        {
            StreetLayout.Create(draft, rules ?? Rules);
        }
        catch (StreetLayoutValidationException ex)
        {
            return ex.Errors;
        }
        throw new Xunit.Sdk.XunitException("Layout dang le phai bi tu choi nhung duoc chap nhan.");
    }
}
