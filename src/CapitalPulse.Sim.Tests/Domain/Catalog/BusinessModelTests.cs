using CapitalPulse.Sim.Domain.Catalog;

namespace CapitalPulse.Sim.Tests.Domain.Catalog;

public class BusinessModelTests
{
    [Theory]
    [InlineData(BusinessModel.FnB, EconomicProfileType.MarginBased)]
    [InlineData(BusinessModel.Retail, EconomicProfileType.MarginBased)]
    [InlineData(BusinessModel.Ecommerce, EconomicProfileType.MarginBased)]
    [InlineData(BusinessModel.PersonalService, EconomicProfileType.CapacityBased)]
    [InlineData(BusinessModel.SaaS, EconomicProfileType.BurnBased)]
    public void EconomicProfileTypeOf_MatchesDec072Mapping(BusinessModel model, EconomicProfileType expected)
    {
        Assert.Equal(expected, BusinessModelMeta.EconomicProfileTypeOf(model));
    }

    [Fact]
    public void Company_EconomicProfileType_DerivedFromBusinessModel()
    {
        var company = new Company(companyId: 1, businessModel: BusinessModel.FnB);
        Assert.Equal(EconomicProfileType.MarginBased, company.EconomicProfileType);
    }

    [Fact]
    public void Company_BusinessModel_IsFixedAtConstruction_NoSetter()
    {
        // DEC-070: BusinessModel gan vinh vien luc thanh lap. Kiem chung bang reflection rang
        // khong co property setter public nao cho BusinessModel (bao ve bang API shape, khong chi
        // bang quy uoc).
        var property = typeof(Company).GetProperty(nameof(Company.BusinessModel));
        Assert.NotNull(property);
        Assert.False(property!.CanWrite);
    }

    [Theory]
    [InlineData(BusinessModel.FnB, true, true, true, false)]
    [InlineData(BusinessModel.Retail, true, false, false, false)]
    [InlineData(BusinessModel.PersonalService, false, false, true, false)]
    [InlineData(BusinessModel.Ecommerce, true, false, false, false)]
    [InlineData(BusinessModel.SaaS, false, false, false, true)]
    public void BusinessModelMeta_UsesFlags_MatchSec17_1Table(
        BusinessModel model, bool usesInventory, bool usesRecipe, bool usesCapacityUnit, bool usesFundingRound)
    {
        var meta = BusinessModelMeta.Of(model);

        Assert.Equal(usesInventory, meta.UsesInventory);
        Assert.Equal(usesRecipe, meta.UsesRecipe);
        Assert.Equal(usesCapacityUnit, meta.UsesCapacityUnit);
        Assert.Equal(usesFundingRound, meta.UsesFundingRound);
    }
}
