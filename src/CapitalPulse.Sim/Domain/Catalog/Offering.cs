using CapitalPulse.Sim.Domain.Primitives;

namespace CapitalPulse.Sim.Domain.Catalog;

/// <summary>Discriminator cua bang cha OFFERING (Sec 17.1).</summary>
public enum OfferingKind
{
    MenuItem = 0,         // FnB
    RetailSku = 1,        // Retail
    ServicePackage = 2,   // PersonalService
    SubscriptionTier = 3, // SaaS
    EcomListing = 4,       // Ecommerce
}

/// <summary>
/// Bang cha tong quat OFFERING (class-table inheritance, Sec 17.1): giu CAC TRUONG MOI NGANH DEU
/// CO. Bang con chuyen biet (MenuItem, RetailSku, ...) KHONG duoc code o lan nay (chua co dac ta
/// day du tu BA/Data Dictionary cho tung nganh ngoai F&B) -- xem src/README.md. Day la abstract
/// record de cac bang con sau nay ke thua/adapt dung pattern da mo ta trong spec (vi du
/// MenuItemOffering(MenuItem Source) : Offering(...)).
/// </summary>
public abstract record Offering(
    int OfferingId,
    int CompanyId,
    string Name,
    Money ListPrice,
    OfferingKind OfferingKind);

/// <summary>Discriminator cua bang cha COST_COMPONENT (Sec 17.1).</summary>
public enum CostComponentKind
{
    Ingredient = 0,    // FnB
    RetailCogsLine = 1, // Retail
    LaborHour = 2,      // PersonalService
    CloudInfra = 3,     // SaaS
}

/// <summary>Bang cha tong quat COST_COMPONENT (Sec 17.1). Bang con chuyen biet chua code (xem
/// README) -- F&B Ingredient/BOM_LINE thuoc pham vi RecipeSystem/InventorySystem, chua co trong
/// backlog cua lan ban giao nay.</summary>
public abstract record CostComponent(
    int CostComponentId,
    int CompanyId,
    string Name,
    string UnitOfMeasure,
    CostComponentKind CostComponentKind);

/// <summary>Discriminator cua bang cha CAPACITY_UNIT (Sec 17.1).</summary>
public enum CapacityUnitKind
{
    DiningTable = 0,   // FnB
    ServiceSeat = 1,   // PersonalService
    UnlimitedSeat = 2, // SaaS (vo han, CapacityQty = null)
}

/// <summary>Bang cha tong quat CAPACITY_UNIT (Sec 17.1). <paramref name="CapacityQty"/> = null
/// nghia la vo han (SaaS, UnlimitedSeat) -- dung nguyen tac khong ghi 0 cho "vo han" (cung quy tac
/// da dung cho RunwayMonths null o BurnBasedCalculator, Sec 17.2).</summary>
public abstract record CapacityUnit(
    int CapacityUnitId,
    int CompanyId,
    string Name,
    long? CapacityQty,
    CapacityUnitKind CapacityUnitKind);
