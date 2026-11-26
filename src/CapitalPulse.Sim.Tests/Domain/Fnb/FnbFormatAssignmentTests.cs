using CapitalPulse.Sim.Domain.Catalog;
using CapitalPulse.Sim.Domain.Fnb;

namespace CapitalPulse.Sim.Tests.Domain.Fnb;

public class FnbFormatAssignmentTests
{
    [Fact]
    public void Assignment_ToFnBCompany_Succeeds()
    {
        var company = new Company(1, BusinessModel.FnB);
        var assignment = new FnbFormatAssignment(company, FnbFormat.HotPot, assignedTick: 0);

        Assert.Equal(1, assignment.CompanyId);
        Assert.Equal(FnbFormat.HotPot, assignment.Format);
        Assert.Equal(0, assignment.AssignedTick);
    }

    [Theory]
    [InlineData(BusinessModel.Retail)]
    [InlineData(BusinessModel.PersonalService)]
    [InlineData(BusinessModel.Ecommerce)]
    [InlineData(BusinessModel.SaaS)]
    public void Assignment_ToNonFnBCompany_Throws(BusinessModel model)
    {
        // DEC-080: FnbFormat chi hop le khi BusinessModel = FnB.
        var company = new Company(2, model);

        Assert.Throws<InvalidOperationException>(() => new FnbFormatAssignment(company, FnbFormat.Beverage, 0));
    }

    [Fact]
    public void Assignment_IsImmutable_NoWithExpressionCanChangeFormat()
    {
        // Properties chi co "get", khong co "init"/"set" -- `with` expression tren record se khong
        // compile duoc neu co ai thu doi Format/AssignedTick sau khi tao (DEC-080 "khong doi sau
        // thanh lap"). Day la bang chung cau truc (khong the viet code pha vo bat bien nay), khong
        // phai test runtime -- test nay xac nhan properties khong the gan lai qua reflection setter.
        var property = typeof(FnbFormatAssignment).GetProperty(nameof(FnbFormatAssignment.Format));
        Assert.NotNull(property);
        Assert.False(property!.CanWrite);
    }

    [Theory]
    [InlineData(FnbFormat.HotPot, DeliverySuitability.Low)]
    [InlineData(FnbFormat.Beverage, DeliverySuitability.High)]
    [InlineData(FnbFormat.StreetSnack, DeliverySuitability.High)]
    [InlineData(FnbFormat.RiceMeal, DeliverySuitability.Medium)]
    [InlineData(FnbFormat.OfficePho, DeliverySuitability.Medium)]
    public void Profile_DeliverySuitability_MatchesEconomicModelSpecSection17_1(FnbFormat format, DeliverySuitability expected)
    {
        var company = new Company(3, BusinessModel.FnB);
        var assignment = new FnbFormatAssignment(company, format, 0);

        Assert.Equal(expected, assignment.Profile.DeliverySuitability);
    }

    [Fact]
    public void FreeformProfile_MatchesBaselineDwellMinutes_PerDec087()
    {
        // Baseline goc 01_economic_model_spec.md Muc 1.4/1.5: t_dwell = 52 phut, khong doi boi
        // Brief #07 (DEC-087).
        Assert.Equal(52, FnbFormatProfile.Of(FnbFormat.Freeform).AvgDwellMinutes);
    }

    [Theory]
    // DEC-089 (01_economic_model_spec.md Sec 17.1, bang "Bang so don chinh thuc") -- gia tri
    // PeakConcentrationBps CHOT CHINH THUC, khong con la [GIA DINH] diem giua tuy chon cua Tech
    // Lead. RiceMeal/OfficePho duoc SUA lai dung diem giua toan hoc (6.750/7.750), khac voi so da
    // tron du 6.800/7.800 ma Tech Lead dung o luot truoc.
    [InlineData(FnbFormat.HotPot, 6_000)]
    [InlineData(FnbFormat.Beverage, 3_500)]
    [InlineData(FnbFormat.StreetSnack, 4_500)]
    [InlineData(FnbFormat.RiceMeal, 6_750)]
    [InlineData(FnbFormat.OfficePho, 7_750)]
    [InlineData(FnbFormat.Freeform, 0)] // DEC-090: 0 = N/A, KHONG phai "0% doanh thu gio dinh".
    public void Profile_PeakConcentrationBps_MatchesDec089OfficialTable(FnbFormat format, int expectedBps)
    {
        Assert.Equal(expectedBps, FnbFormatProfile.Of(format).PeakConcentrationBps);
    }
}
