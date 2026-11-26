namespace CapitalPulse.Sim.Domain.Catalog;

/// <summary>
/// 5 mo hinh kinh doanh dich cua MVP (docs/00_dieu_le_doi_ngu.md Muc 6; Scope Change Brief #06,
/// DEC-070..075; 04_technical_architecture_spec.md Sec 17.1 BUSINESS_MODEL.code). Gan VINH VIEN
/// vao Company luc thanh lap, khong doi sau do (DEC-070) -- xem Company.cs.
/// </summary>
public enum BusinessModel
{
    FnB = 0,
    Retail = 1,
    PersonalService = 2,
    Ecommerce = 3,
    SaaS = 4,
}

/// <summary>3 nhom cong thuc kinh te (DEC-072, Sec 17.2 IEconomicProfileCalculator). Moi
/// BusinessModel anh xa toi DUNG MOT EconomicProfileType.</summary>
public enum EconomicProfileType
{
    MarginBased = 0,   // FnB, Retail, Ecommerce
    CapacityBased = 1, // PersonalService
    BurnBased = 2,     // SaaS
}

/// <summary>
/// Bang anh xa BusinessModel -> EconomicProfileType + cac co "uses_*" (Sec 17.1 BUSINESS_MODEL
/// table). Day la du lieu tinh (khong doi runtime), tuong tu CurrencyMeta.Table.
/// </summary>
public static class BusinessModelMeta
{
    public readonly record struct Meta(
        EconomicProfileType EconomicProfileType,
        bool UsesInventory,
        bool UsesRecipe,
        bool UsesCapacityUnit,
        bool UsesFundingRound);

    private static readonly Dictionary<BusinessModel, Meta> Table = new()
    {
        [BusinessModel.FnB] = new Meta(EconomicProfileType.MarginBased,
            UsesInventory: true, UsesRecipe: true, UsesCapacityUnit: true, UsesFundingRound: false),
        [BusinessModel.Retail] = new Meta(EconomicProfileType.MarginBased,
            UsesInventory: true, UsesRecipe: false, UsesCapacityUnit: false, UsesFundingRound: false),
        [BusinessModel.PersonalService] = new Meta(EconomicProfileType.CapacityBased,
            UsesInventory: false, UsesRecipe: false, UsesCapacityUnit: true, UsesFundingRound: false),
        [BusinessModel.Ecommerce] = new Meta(EconomicProfileType.MarginBased,
            UsesInventory: true, UsesRecipe: false, UsesCapacityUnit: false, UsesFundingRound: false),
        [BusinessModel.SaaS] = new Meta(EconomicProfileType.BurnBased,
            UsesInventory: false, UsesRecipe: false, UsesCapacityUnit: false, UsesFundingRound: true),
    };

    public static Meta Of(BusinessModel model) => Table[model];

    public static EconomicProfileType EconomicProfileTypeOf(BusinessModel model) => Table[model].EconomicProfileType;
}
