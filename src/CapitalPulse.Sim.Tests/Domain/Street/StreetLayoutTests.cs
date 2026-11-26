using CapitalPulse.Sim.Domain.Street;
using CapitalPulse.Sim.Tests.Support;

namespace CapitalPulse.Sim.Tests.Domain.Street;

/// <summary>VS1.2: <see cref="StreetLayout.Create"/> -- tieu chi (2) 5 file sai bi tu choi kem thong bao ro, (5) validator Little, (6) cua so 60 m nam tron trong doan 200 m.</summary>
public class StreetLayoutTests
{
    private static StreetLayout Ok(StreetLayoutDraft? d = null, StreetLayoutRules? r = null) => StreetLayout.Create(d ?? TestLayouts.Valid(), r ?? TestLayouts.Rules);

    private static void AssertRejectedWith(StreetLayoutDraft d, string expectedFragment, StreetLayoutRules? r = null)
    {
        var errors = TestLayouts.Rejected(d, r);
        Assert.Contains(errors, e => e.Contains(expectedFragment, StringComparison.Ordinal));
    }

    [Fact]
    public void ValidSample_Loads_WithExpectedGeometryAndFixtureNumbers()
    {
        var l = Ok();
        Assert.Equal(1, l.StreetId);
        Assert.Equal(20000, l.SimSegment.LengthCm);                 // 200 m
        Assert.Equal(6000, l.PresentationWindow.LengthCm);          // 60 m
        Assert.Equal(7000, l.PresentationWindow.StartXCm);          // x = 70-130 m cua NavGraph (Designer 1.2)
        Assert.Equal(13000, l.PresentationWindow.EndXCm);
        Assert.Equal(3, l.Lots.Count);
        Assert.Single(l.Storefronts);                               // n_street = 1 (DEC-148)
        Assert.Equal(1, l.Lots.Count(x => x.Kind == LotKind.PlayerStore));
        Assert.Equal("Beverage", l.Storefronts[0].FnbFormat);
        Assert.Equal(360, l.Flow.IntentPerDay);                     // Eco 18.8.7: 1.800 x 0,2
        Assert.Equal(1_000_000, l.Flow.HourPpm.Sum());
        Assert.Equal(95000, l.Flow.HourPpm[16]);
        Assert.True(l.Storefronts[0].Schedule.IsOpen(0, 6 * 60));   // 06:00-22:00
        Assert.False(l.Storefronts[0].Schedule.IsOpen(0, 22 * 60));
        Assert.Equal(64, l.LayoutHash.Length);
    }

    // ---- 5 file sai bat buoc (VS1.2 tieu chi 2) ----

    [Fact]
    public void Bad1_DuplicateId_IsRejected()
    {
        var d = TestLayouts.With(x => x with
        {
            Nodes = [.. x.Nodes!.Select(n => n.Id == 4 ? n with { Id = 2 } : n)], // 2 nut cung id 2
        });
        AssertRejectedWith(d, "trung");
        var lots = TestLayouts.With(x => x with { Lots = [.. x.Lots!.Select(n => n.Id == 3 ? n with { Id = 1 } : n)] });
        AssertRejectedWith(lots, "lots[2].id=1 trung");
    }

    [Fact]
    public void Bad2_DisconnectedGraph_IsRejected_NamingTheUnreachableNodes()
    {
        var d = TestLayouts.With(x => x with { Edges = [.. x.Edges!.Where(e => !(e.A == 2 && e.B == 4))] }); // cat doan 2-4
        var errors = TestLayouts.Rejected(d);
        Assert.Contains(errors, e => e.Contains("khong lien thong") && e.Contains("4,5"));
    }

    [Fact]
    public void Bad3_HourPpmNotSummingToOneMillion_IsRejected()
    {
        var ppm = TestLayouts.UniversityHourPpm.ToList();
        ppm[16] += 1; // 1.000.001
        var d = TestLayouts.With(x => x with { PedestrianFlow = x.PedestrianFlow! with { HourPpm = ppm } });
        AssertRejectedWith(d, "tong = 1000001");
        var short24 = TestLayouts.With(x => x with { PedestrianFlow = x.PedestrianFlow! with { HourPpm = [.. TestLayouts.UniversityHourPpm.Take(23)] } });
        AssertRejectedWith(short24, "24 gia tri");
    }

    [Theory]
    [InlineData(600, 600, "closeMin=600 phai > openMin=600")]
    [InlineData(600, 500, "phai > openMin")]
    [InlineData(600, 2100, "vuot openMin+1440")]
    public void Bad4_InvalidCloseMin_IsRejected(int open, int close, string fragment)
    {
        var d = TestLayouts.With(x => x with
        {
            Storefronts = [x.Storefronts![0] with { OpeningHours = [new OpeningDraft { Dow = "*", OpenMin = open, CloseMin = close }] }],
        });
        AssertRejectedWith(d, fragment);
    }

    [Fact]
    public void Bad5_MissingRegionId_IsRejected_WithClearMessage()
    {
        var d = TestLayouts.With(x => x with { RegionRef = new RegionRefDraft { RegionId = null, AdminBoundaryVersion = "v" } });
        AssertRejectedWith(d, "regionRef.regionId: thieu");
        var noRef = TestLayouts.With(x => x with { RegionRef = null });
        AssertRejectedWith(noRef, "regionRef: thieu");
    }

    // ---- Cac kiem tra ngu nghia khac cua Sec 20.11 ----

    [Fact]
    public void AllErrorsAreCollected_NotJustTheFirst()
    {
        var d = TestLayouts.With(x => x with { StreetId = 0, NameKey = "", RegionRef = null });
        var errors = TestLayouts.Rejected(d);
        Assert.True(errors.Count >= 3, string.Join("; ", errors));
    }

    [Fact]
    public void NullDraft_IsRejected()
        => Assert.Throws<StreetLayoutValidationException>(() => StreetLayout.Create(null, TestLayouts.Rules));

    [Fact]
    public void DoorNode_MustExist_AndBeReachableFromSomeSpawn()
    {
        AssertRejectedWith(TestLayouts.With(x => x with { Storefronts = [x.Storefronts![0] with { DoorNode = 99 }] }), "doorNode=99 khong ton tai");

        // Nut cua 3 noi duoc (canh 2-3) nhung cat canh va them nut 6 lap tuc cung 1 thanh phan khong co Spawn -> khong toi duoc tu Spawn.
        var d = TestLayouts.With(x => x with
        {
            Nodes = [.. x.Nodes!, new NodeDraft { Id = 6, XCm = 9750, YCm = 300, Tag = "Door" }, new NodeDraft { Id = 7, XCm = 9750, YCm = 450, Tag = "Walk" }],
            Edges = [.. x.Edges!.Where(e => !(e.A == 2 && e.B == 3)), new EdgeDraft { A = 6, B = 7, LenCm = 150, Kind = "Door" }, new EdgeDraft { A = 3, B = 6, LenCm = 150, Kind = "Door" }],
        });
        var errors = TestLayouts.Rejected(d);
        Assert.Contains(errors, e => e.Contains("khong lien thong"));
        Assert.Contains(errors, e => e.Contains("doorNode=3 khong toi duoc tu nut Spawn"));
    }

    [Fact]
    public void GraphNeedsASpawnNode()
    {
        var d = TestLayouts.With(x => x with { Nodes = [.. x.Nodes!.Select(n => n.Tag!.StartsWith("Spawn") ? n with { Tag = "Edge" + n.Tag } : n)] });
        AssertRejectedWith(d, "khong co nut Spawn");
    }

    [Fact]
    public void EdgeValidation_SelfLoop_ZeroLength_TooShort_Duplicate_UnknownNode()
    {
        AssertRejectedWith(TestLayouts.With(x => x with { Edges = [.. x.Edges!, new EdgeDraft { A = 2, B = 2, LenCm = 10, Kind = "Sidewalk" }] }), "a == b");
        AssertRejectedWith(TestLayouts.With(x => x with { Edges = [.. x.Edges!, new EdgeDraft { A = 0, B = 5, LenCm = 0, Kind = "Sidewalk" }] }), "lenCm=0 phai > 0");
        AssertRejectedWith(TestLayouts.With(x => x with { Edges = [.. x.Edges!, new EdgeDraft { A = 0, B = 5, LenCm = 100, Kind = "Sidewalk" }] }), "ngan hon khoang cach thang");
        AssertRejectedWith(TestLayouts.With(x => x with { Edges = [.. x.Edges!, new EdgeDraft { A = 1, B = 0, LenCm = 7000, Kind = "Sidewalk" }] }), "khai bao trung");
        AssertRejectedWith(TestLayouts.With(x => x with { Edges = [.. x.Edges!, new EdgeDraft { A = 0, B = 42, LenCm = 7000, Kind = "Sidewalk" }] }), "b=42 khong ton tai");
    }

    [Fact]
    public void PresentationWindow_MustLieWithinSimSegment()
    {
        AssertRejectedWith(TestLayouts.With(x => x with { PresentationWindow = new SegmentDraft { StartXCm = 7000, EndXCm = 21000 } }), "khong nam tron");
        AssertRejectedWith(TestLayouts.With(x => x with { PresentationWindow = new SegmentDraft { StartXCm = -1, EndXCm = 6000 } }), "khong nam tron");
        AssertRejectedWith(TestLayouts.With(x => x with { PresentationWindow = new SegmentDraft { StartXCm = 9000, EndXCm = 9000 } }), "phai < endXCm");
        // Bien sat mep van hop le
        Ok(TestLayouts.With(x => x with { PresentationWindow = new SegmentDraft { StartXCm = 0, EndXCm = 20000 } }));
        Ok(TestLayouts.With(x => x with { PresentationWindow = new SegmentDraft { StartXCm = 14000, EndXCm = 20000 } }));
    }

    [Fact]
    public void LotsAndStorefronts_ConsistencyRules()
    {
        // quan tren lo Vacant
        AssertRejectedWith(TestLayouts.With(x => x with { Storefronts = [x.Storefronts![0] with { LotId = 1 }] }), "lo Vacant");
        // lo PlayerStore khong co quan
        AssertRejectedWith(TestLayouts.With(x => x with { Lots = [.. x.Lots!.Select(l => l.Id == 1 ? l with { Kind = "NpcStore" } : l)] }), "khong co storefront");
        // lotId khong ton tai
        AssertRejectedWith(TestLayouts.With(x => x with { Storefronts = [x.Storefronts![0] with { LotId = 77 }] }), "lotId=77");
        // 2 quan 1 lo
        AssertRejectedWith(TestLayouts.With(x => x with { Storefronts = [x.Storefronts![0], x.Storefronts![0] with { Id = 2 }] }), "da co quan khac");
        // kind la
        AssertRejectedWith(TestLayouts.With(x => x with { Lots = [.. x.Lots!.Select(l => l.Id == 1 ? l with { Kind = "Shop" } : l)] }), "PlayerStore|NpcStore|Vacant");
        // storefronts rong
        AssertRejectedWith(TestLayouts.With(x => x with { Storefronts = [] }), "storefronts");
    }

    [Theory]
    [InlineData("Pizza")]
    [InlineData("")]
    [InlineData("beverage")]
    public void StorefrontFormat_MustBeKnown_CaseSensitive(string format)
    {
        AssertRejectedWith(TestLayouts.With(x => x with { Storefronts = [x.Storefronts![0] with { FnbFormat = format }] }), "fnbFormat");
    }

    [Fact]
    public void SeatsAndStations_MustBePositive()
    {
        AssertRejectedWith(TestLayouts.With(x => x with { Storefronts = [x.Storefronts![0] with { Seats = 0 }] }), "seats phai >= 1");
        AssertRejectedWith(TestLayouts.With(x => x with { Storefronts = [x.Storefronts![0] with { OrderStations = 0 }] }), "orderStations phai >= 1");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(6001)]
    public void IntentPerDay_ZeroOrTooLarge_IsRejected_RegionWithoutDensity(int intent)
    {
        AssertRejectedWith(TestLayouts.With(x => x with { PedestrianFlow = x.PedestrianFlow! with { IntentPerDay = intent } }), "intentPerDay");
    }

    [Theory]
    [InlineData(1499)]
    [InlineData(4501)]
    public void IotaBps_OutsideVAndEighteenThree_IsRejected(int iota)
    {
        AssertRejectedWith(TestLayouts.With(x => x with { PedestrianFlow = x.PedestrianFlow! with { IotaBps = iota } }), "iotaBps");
        Ok(TestLayouts.With(x => x with { PedestrianFlow = x.PedestrianFlow! with { IotaBps = iota < 3000 ? 1500 : 4500 } })); // bien hop le
    }

    [Fact]
    public void NuVisAndSource_Validated()
    {
        AssertRejectedWith(TestLayouts.With(x => x with { PedestrianFlow = x.PedestrianFlow! with { NuVisBps = 9999 } }), "nuVisBps");
        AssertRejectedWith(TestLayouts.With(x => x with { PedestrianFlow = x.PedestrianFlow! with { Source = " " } }), "source");
    }

    [Fact]
    public void SchemaVersion_MustBeOne()
        => AssertRejectedWith(TestLayouts.With(x => x with { SchemaVersion = 2 }), "schemaVersion");

    [Fact]
    public void NodesOutsideSimSegment_AreRejected()
        => AssertRejectedWith(TestLayouts.With(x => x with { Nodes = [.. x.Nodes!.Select(n => n.Id == 5 ? n with { XCm = 20001 } : n)] }), "ngoai doan mo phong");

    // ---- Little (tieu chi 5) ----

    [Fact]
    public void Little_SampleFixture_HandCalculatedNumbers()
    {
        // 360 intent/ngay, gio dinh 95000 ppm, thu Sau 1,22, sWalk 7292: 34200 -> 41724 -> 30426 milli/gio (Ceil) -> 508 milli/phut.
        // W = di tu Spawn xa nhat toi cua (SpawnEast: 7000+3250+150 = 10400 cm / 120 = 87 s) + 480 s = 567 s.
        var est = Ok().Little;
        Assert.Equal(508, est.LambdaWalkMilliPerMin);
        Assert.Equal(567, est.MaxWalkAndServiceSec);
        Assert.Equal(4801, est.FlowMilliPersons);      // ceil(508 * 567 / 60) = ceil(4800,6)
        Assert.Equal(24_000, est.SeatsMilliPersons);
        Assert.Equal(28_801, est.LoadMilliPersons);
        Assert.Equal(102_400, est.LimitMilliPersons);   // 0,8 x 128
        Assert.True(est.Within);
    }

    [Fact]
    public void Little_RejectsConfigAboveEightyPercentOfSimCap_128()
    {
        // ghe 97 => 4,801 + 97 = 101,801 <= 102,4 (dat); ghe 98 => 102,801 > 102,4 (tu choi)
        StreetLayoutDraft WithSeats(int seats) => TestLayouts.With(x => x with { Storefronts = [x.Storefronts![0] with { Seats = seats }] });
        Ok(WithSeats(97));
        var errors = TestLayouts.Rejected(WithSeats(98));
        Assert.Contains(errors, e => e.StartsWith("Little:") && e.Contains("102.8") && e.Contains("102.4"));
        AssertRejectedWith(WithSeats(1000), "Little:");
    }

    [Fact]
    public void Little_HighDemandStreetIsRejected_EvenWithFewSeats()
    {
        var d = TestLayouts.With(x => x with { PedestrianFlow = x.PedestrianFlow! with { IntentPerDay = 6000 } });
        // 6000 intent/ngay: lambda_walk ~ 8,46/phut x 567 s ~ 80 nguoi + 24 ghe = 104 > 102,4
        AssertRejectedWith(d, "Little:");
    }

    [Fact]
    public void SliceSimCap_128InVs1_256FromVs3_ChangesTheAcceptedLimits()
    {
        var big = TestLayouts.With(x => x with { Limits = new LimitsDraft { MaxSimulatedAgents = 200, SoftSimulatedAgents = 150, MaxRenderedAgents = 30 } });
        AssertRejectedWith(big, "maxSimulatedAgents=200 ngoai [1,128]");
        var vs3 = new StreetLayoutRules(TestLayouts.KnownFormats, StreetLayoutRules.SimCapFromVs3, new LittleParams());
        Ok(big, vs3);
        // Cung layout hep ghe vuot 0,8 x 128 nhung hop le o tran 256
        var seats = TestLayouts.With(x => x with
        {
            Limits = new LimitsDraft { MaxSimulatedAgents = 256, SoftSimulatedAgents = 192, MaxRenderedAgents = 60 },
            Storefronts = [x.Storefronts![0] with { Seats = 150 }],
        });
        Ok(seats, vs3);
        AssertRejectedWith(seats, "ngoai [1,128]");
    }

    [Fact]
    public void Limits_SoftMustNotExceedHard_AndRenderedPositive()
    {
        AssertRejectedWith(TestLayouts.With(x => x with { Limits = new LimitsDraft { MaxSimulatedAgents = 100, SoftSimulatedAgents = 101, MaxRenderedAgents = 30 } }), "softSimulatedAgents");
        AssertRejectedWith(TestLayouts.With(x => x with { Limits = new LimitsDraft { MaxSimulatedAgents = 100, SoftSimulatedAgents = 90, MaxRenderedAgents = 0 } }), "maxRenderedAgents");
        AssertRejectedWith(TestLayouts.With(x => x with { Limits = null }), "limits");
    }

    [Fact]
    public void LittleEstimator_IsMonotone_InSeatsAndDemand_AndUsesCeilingRounding()
    {
        var g = Ok().Navigation;
        var l = Ok();
        var p = new LittleParams();
        var baseEst = LittleLoadEstimator.Estimate(g, l.Storefronts, l.Flow, 128, p);
        var moreDemand = LittleLoadEstimator.Estimate(g, l.Storefronts, l.Flow with { IntentPerDay = 720 }, 128, p);
        Assert.True(moreDemand.LoadMilliPersons > baseEst.LoadMilliPersons);
        var slower = LittleLoadEstimator.Estimate(g, l.Storefronts, l.Flow, 128, p with { ServiceAndQueueSec = 900 });
        Assert.True(slower.FlowMilliPersons > baseEst.FlowMilliPersons);
        Assert.Equal(0, LittleLoadEstimator.Estimate(g, l.Storefronts, l.Flow with { IntentPerDay = 0 }, 128, p).LambdaWalkMilliPerMin);
    }

    // ---- layoutHash / JSON chuan tac ----

    [Fact]
    public void LayoutHash_IsStable_AndIndependentOfListOrder()
    {
        var a = Ok();
        var shuffled = TestLayouts.With(x => x with
        {
            Nodes = [.. x.Nodes!.AsEnumerable().Reverse()],
            Edges = [.. x.Edges!.AsEnumerable().Reverse().Select(e => e with { A = e.B, B = e.A })], // dao ca dau canh
            Lots = [.. x.Lots!.AsEnumerable().Reverse()],
        });
        var b = Ok(shuffled);
        Assert.Equal(a.LayoutHash, b.LayoutHash);
        Assert.Equal(a.ToCanonicalJson(), b.ToCanonicalJson());
        Assert.Equal(a.LayoutHash, Ok().LayoutHash);
    }

    [Fact]
    public void LayoutHash_ChangesWhenAnyValueChanges()
    {
        string h = Ok().LayoutHash;
        Assert.NotEqual(h, Ok(TestLayouts.With(x => x with { NameKey = "street.other" })).LayoutHash);
        Assert.NotEqual(h, Ok(TestLayouts.With(x => x with { Storefronts = [x.Storefronts![0] with { Seats = 25 }] })).LayoutHash);
        Assert.NotEqual(h, Ok(TestLayouts.With(x => x with { Storefronts = [x.Storefronts![0] with { OpeningHours = [new OpeningDraft { Dow = "*", OpenMin = 361, CloseMin = 1320 }] }] })).LayoutHash);
    }

    [Fact]
    public void CanonicalJson_HasSortedKeys_NoWhitespace_AndOnlyIntegers()
    {
        string json = Ok().ToCanonicalJson();
        Assert.StartsWith("{\"edges\":[", json);
        Assert.DoesNotContain(" ", json.Replace("\"street.sample.name\"", "").Replace("Eco 01 s18.8.7 fixture VS1 (Khu DH, thu Tu, n_region=4 => I=360) [GIA DINH]; h(hour) Eco 2.3", ""));
        Assert.DoesNotContain("\n", json);
        Assert.DoesNotContain(".0", json.Replace("s18.8.7", "").Replace("Eco 2.3", ""));
        Assert.Contains("\"schemaVersion\":1", json);
    }

    [Fact]
    public void GoldenLayoutHash_SampleStreet_FrozenForRegression()
    {
        Assert.Equal("e8a4e5db28cd30695472e523a903846915ffe669cad1738b6d426ba52fabd080", Ok().LayoutHash);
    }
}
