namespace CapitalPulse.Gateway;

// =====================================================================================================
// DTO cho Gateway API (HTTP REST + JSON, DEC-101 bo sung) -- tat ca cac truong tien/ty le o day la
// GIA TRI DA DUOC TINH SAN boi CapitalPulse.Sim (qua MarginBasedCalculator/KitchenCapacityCalculator,
// doc lai THAT tu Postgres qua DailyChannelReportReader) -- Gateway/Presentation KHONG tu tinh lai
// (dung R2, Sec 2.3 "UI chi doc ReadModel"). Don vi tien: so nguyen VND (minor unit = 1 VND, xem
// Money.MinorUnits), KHONG dung float/decimal cho JSON tra ve.
// =====================================================================================================

/// <summary>1 cong ty demo tra ve cho web client chon (<c>GET /companies</c>).</summary>
public sealed record CompanyDto(
    int CompanyId,
    string DisplayName,
    string Format,
    long LastRunDayIndex,   // -1 neu chua chay ngay nao
    long NextDayIndex);     // ngay se chay neu goi POST .../days/advance tiep theo

/// <summary>Body cho <c>POST /companies/{id}/days/advance</c> -- hinh thuc giong input console demo
/// (Program.cs ReadIntOrDefault): tong so don hom nay + ty trong % theo kenh Delivery/Takeaway, phan
/// con lai la DineIn. Validate HINH THUC (so am, >100%) do <c>OrderChannelAllocator</c> (Domain-adjacent
/// thuan, dung chung Demo/Gateway) dam nhiem, KHONG validate nghiep vu o day (R5, Sec 2.3).</summary>
public sealed record AdvanceDayRequest(int TotalOrders, int DeliveryPercent, int TakeawayPercent);

/// <summary>1 dong bao cao theo kenh -- anh xa 1:1 tu <c>ChannelReportRow</c>
/// (CapitalPulse.Presentation.Shared), chi doi ten kieu du lieu de co JSON on dinh cho web client
/// (khong rang buoc web client vao kieu C# noi bo).</summary>
public sealed record ChannelReportDto(
    string Channel,
    long OrderCount,
    long RevenueVnd,
    long CostVnd,
    long ContributionMarginVnd,
    double CmPercent);

/// <summary>Ket qua <c>KitchenCapacityCalculator.Calculate</c> da "dich" sang ty le % (tu bps) va Money
/// sang long (VND) de web client khong can biet kieu <c>Rate</c>/<c>Money</c> noi bo cua Domain -- CHI
/// co mat trong response cua <c>POST .../days/advance</c> (vi can biet dung so don 3 kenh cua CHINH
/// ngay vua chay de tinh, xem XML doc <c>CompanyRuntime.ComputeKitchenCapacity</c>); <c>null</c> trong
/// response cua <c>GET .../days/{dayIndex}</c> (xem/doc lai 1 ngay da chay) vi khong con luu lai so don
/// dau vao cua ngay do o Postgres (chi luu ket qua ledger, xem README.md muc "rui ro da biet").</summary>
public sealed record KitchenCapacityDto(
    bool IsApplicable,
    long CapacityDemand,
    long CapacityMax,
    double UtilizationPercent,   // rho, co the > 100
    double OverflowPercent,      // Omega = max(0, rho - 1)
    int DeliveryOrdersMissed,
    int TakeawayOrdersMissed,
    long TotalCmLossVnd);

/// <summary>Response chung cho ca <c>POST .../days/advance</c> va <c>GET .../days/{dayIndex}</c> --
/// 1 bao cao "CM theo kenh" cho dung 1 (companyId, dayIndex), doc THAT tu Postgres.</summary>
public sealed record DayReportDto(
    int CompanyId,
    long DayIndex,
    IReadOnlyList<ChannelReportDto> Channels,
    long TotalRevenueVnd,
    long TotalContributionMarginVnd,
    double DeliverySharePercent,
    KitchenCapacityDto? KitchenCapacity,
    long TotalContributionMarginAfterCapacityLossVnd,
    IReadOnlyList<string> AdjustmentMessages);

/// <summary>Response loi chuan (khong dung ProblemDetails de don gian cho web client toi thieu nay).</summary>
public sealed record ErrorResponse(string Error);
