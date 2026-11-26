using CapitalPulse.Gateway;
using CapitalPulse.Presentation.Shared;
using CapitalPulse.Sim.Domain.Economics;
using CapitalPulse.Sim.Infrastructure.Persistence;

// =====================================================================================================
// CAPITAL PULSE 3D -- GATEWAY (Presentation layer, 04_technical_architecture_spec.md Sec 19, DEC-101
// bo sung Brief #08). Gateway toi thieu: KHONG chua logic nghiep vu -- chi dieu phoi HTTP request ->
// CompanyRuntime (Application: SimulationKernel/LedgerSystem, qua CapitalPulse.Presentation.Shared) ->
// Postgres (Infrastructure) -> doc lai bao cao (DailyChannelReportReader) -> JSON. Day CHINH LA bang
// chung "doi client (Unity -> web) khong doi 1 dong code Simulation Core nao" (DEC-100).
//
// So voi CapitalPulse.Demo (console): CUNG mot CompanyRuntime/CompanyProfiles/OrderChannelAllocator/
// DailyChannelReportReader (dung chung qua CapitalPulse.Presentation.Shared) -- chi khac "hinh thuc
// dieu khien" (HTTP JSON thay vi Console.ReadLine).
// =====================================================================================================

var builder = WebApplication.CreateBuilder(args);

// Cho phep doi port qua bien moi truong (vi du khi 5080 bi chiem) -- mac dinh 5080, KHONG dung
// https/dev-cert de don gian hoa cho web client tinh goi tu file:// hoac static server khac origin.
var port = Environment.GetEnvironmentVariable("CAPITALPULSE_GATEWAY_PORT") ?? "5080";
builder.WebHost.UseUrls($"http://localhost:{port}");

const string CorsPolicyName = "WebClientLocalhost";
builder.Services.AddCors(options =>
{
    // [DEC-101 bo sung, Brief #08 Muc 2] Web client (CapitalPulse.Web) chay tu file tinh/static server
    // KHAC origin voi Gateway -> CAN CORS. Mo RONG cho localhost bat ky port (dev tool noi bo, KHONG
    // public Internet) -- KHONG dung AllowCredentials vi khong co cookie/auth o pham vi toi thieu nay.
    options.AddPolicy(CorsPolicyName, policy => policy
        .SetIsOriginAllowed(origin =>
            Uri.TryCreate(origin, UriKind.Absolute, out var uri) &&
            (uri.Host is "localhost" or "127.0.0.1"))
        .AllowAnyMethod()
        .AllowAnyHeader());
});

var app = builder.Build();
app.UseCors(CorsPolicyName);

string connectionString;
try
{
    connectionString = EnvLoader.GetConnectionString();
}
catch (Exception ex)
{
    Console.WriteLine($"[LOI] Khong doc duoc connection string Postgres: {ex.Message}");
    return 1;
}

Console.WriteLine("Dang kiem tra/ap dung migration Postgres...");
try
{
    var migrationsDir = PostgresMigrationRunner.ResolveMigrationsDirectory();
    var runner = new PostgresMigrationRunner(connectionString);
    var applied = await runner.ApplyPendingMigrationsAsync(migrationsDir, CancellationToken.None);
    Console.WriteLine(applied.Count == 0
        ? "  Schema da day du (khong co migration moi can ap dung)."
        : $"  Da ap dung {applied.Count} migration moi: {string.Join(", ", applied)}");
}
catch (Exception ex)
{
    Console.WriteLine($"[LOI] Khong ket noi/ap dung migration duoc Postgres: {ex.Message}");
    Console.WriteLine("  Kiem tra Postgres local dang chay va src/.env.local dung thong tin (xem README.md).");
    return 1;
}

var calculator = new MarginBasedCalculator();
var ledgerStore = new PostgresLedgerStore(connectionString);

// ---------------------------------------------------------------------------------------------------
// GET /companies -- danh sach cong ty demo + ngay da chay gan nhat (de web client hien thi "tiep tuc
// tu ngay X").
// ---------------------------------------------------------------------------------------------------
app.MapGet("/companies", async (CancellationToken ct) =>
{
    var result = new List<CompanyDto>();
    foreach (var profile in CompanyProfiles.All)
    {
        long lastDayIndex = await CompanyRuntime.ReadLastDayIndexAsync(connectionString, profile.CompanyId, ct)
            .ConfigureAwait(false);
        result.Add(new CompanyDto(
            profile.CompanyId, profile.DisplayName, profile.Format.ToString(), lastDayIndex, lastDayIndex + 1));
    }

    return Results.Ok(result);
});

// ---------------------------------------------------------------------------------------------------
// POST /companies/{id}/days/advance -- chay DUNG 1 ngay game (1440 tick) voi input so don/ty trong
// kenh do nguoi dung nhap, flush ledger THAT xuong Postgres, roi doc lai bao cao THAT.
// ---------------------------------------------------------------------------------------------------
app.MapPost("/companies/{id:int}/days/advance", async (int id, AdvanceDayRequest request, CancellationToken ct) =>
{
    var profile = CompanyProfiles.All.FirstOrDefault(p => p.CompanyId == id);
    if (profile is null)
        return Results.NotFound(new ErrorResponse($"Khong tim thay cong ty companyId={id}."));

    if (request.TotalOrders < 0)
        return Results.BadRequest(new ErrorResponse("TotalOrders khong duoc am."));

    // Validate HINH THUC + phan bo kenh -- dung CHUNG ham thuan voi Demo (R5, Sec 2.3: Presentation
    // chi validate hinh thuc, KHONG tu tinh kinh te).
    var allocation = OrderChannelAllocator.Allocate(request.TotalOrders, request.DeliveryPercent, request.TakeawayPercent);

    // [FIX, phat hien qua dotnet test THAT] Phai doc lastDayIndex TRUOC khi tao CompanyRuntime (hoac
    // doc lai CHINH XAC gia tri CreateAsync da dung) de suy ra ngay SE chay -- KHONG duoc dung
    // runtime.LastRunDayIndex O DAY: thuoc tinh do gia dinh 1 ngay DA chay xong (cong thuc tru
    // nguoc tu Tick hien tai), goi truoc RunOneGameDayAsync se tra ve gia tri SAI (am 1 ngay) va, voi
    // cong ty CHUA TUNG chay ngay nao (lastDayIndex=-1), lam GameCalendar.DayIndex throw
    // ArgumentOutOfRangeException (Tick=-1440) -- da tai hien THAT qua dotnet test (xem
    // CapitalPulse.Gateway.Tests, va server log khi goi curl truc tiep).
    long lastDayIndexBeforeRun = await CompanyRuntime.ReadLastDayIndexAsync(connectionString, profile.CompanyId, ct)
        .ConfigureAwait(false);
    long dayAboutToRun = lastDayIndexBeforeRun + 1;

    var runtime = await CompanyRuntime.CreateAsync(profile, connectionString, calculator, ledgerStore, ct)
        .ConfigureAwait(false);

    // dayAboutToRun lam "sessionDayNumber" cho orderId -- xem XML doc CompanyRuntime.PlaceOrdersForToday:
    // gia tri nay CHI dung de sinh chuoi orderId duy nhat trong ngay, KHONG anh huong tinh dung ke toan
    // (unique constraint Postgres la (company_id, day_index, idempotency_key), day_index moi la khoa).
    runtime.PlaceOrdersForToday(
        allocation.DineInCount, allocation.TakeawayCount, allocation.DeliveryCount, dayAboutToRun);

    var flushResult = await runtime.RunOneGameDayAsync(ct).ConfigureAwait(false);
    if (flushResult.Failed.Count > 0)
    {
        var errors = flushResult.Failed.Select(f => $"Don #{f.Sale.OrderId}: {f.Error.Message}");
        return Results.Problem(
            detail: $"{flushResult.Failed.Count} don khong ghi duoc so: {string.Join("; ", errors)}",
            statusCode: StatusCodes.Status500InternalServerError);
    }

    long dayIndex = runtime.LastRunDayIndex;
    var kitchenCapacity = runtime.ComputeKitchenCapacity(
        allocation.DineInCount, allocation.TakeawayCount, allocation.DeliveryCount);

    var report = await DayReportBuilder.BuildAsync(
        connectionString, profile.CompanyId, dayIndex, kitchenCapacity, allocation.AdjustmentMessages, ct)
        .ConfigureAwait(false);

    // report khong the null o day: RunOneGameDayAsync da flush thanh cong >=1 don (hoac 0 don neu
    // TotalOrders=0 -- truong hop nay DailyChannelReportReader tra ve 0 dong, BuildAsync tra null).
    // Xu ly ro: TotalOrders=0 van tra ve report rong (3 kenh = 0) thay vi 404, vi ngay VAN duoc tinh
    // la "da chay" (day_index da tien) -- tra thang DayReportDto rong thay vi goi BuildAsync (vi
    // BuildAsync tra null khi 0 dong Postgres).
    report ??= new DayReportDto(
        profile.CompanyId, dayIndex,
        [new("DineIn", 0, 0, 0, 0, 0), new("Takeaway", 0, 0, 0, 0, 0), new("Delivery", 0, 0, 0, 0, 0)],
        0, 0, 0, null, 0, allocation.AdjustmentMessages);

    return Results.Ok(report);
});

// ---------------------------------------------------------------------------------------------------
// GET /companies/{id}/days/{dayIndex} -- xem lai bao cao 1 ngay DA CHAY (doc THAT tu Postgres, khong
// tinh lai). KHONG co KitchenCapacity (xem XML doc KitchenCapacityDto) vi so don dau vao cua ngay do
// khong duoc luu lai rieng -- [RUI RO DA BIET, xem README.md].
// ---------------------------------------------------------------------------------------------------
app.MapGet("/companies/{id:int}/days/{dayIndex:long}", async (int id, long dayIndex, CancellationToken ct) =>
{
    var profile = CompanyProfiles.All.FirstOrDefault(p => p.CompanyId == id);
    if (profile is null)
        return Results.NotFound(new ErrorResponse($"Khong tim thay cong ty companyId={id}."));

    var report = await DayReportBuilder.BuildAsync(connectionString, id, dayIndex, kitchenCapacity: null, adjustmentMessages: [], ct)
        .ConfigureAwait(false);

    return report is null
        ? Results.NotFound(new ErrorResponse($"Chua co du lieu cho companyId={id}, dayIndex={dayIndex} (ngay nay chua tung duoc chay)."))
        : Results.Ok(report);
});

app.Run();

return 0;

// Danh dau public de CapitalPulse.Gateway.Tests co the dung WebApplicationFactory<Program> -- top-level
// statements tu sinh 1 class "Program" internal theo mac dinh (trong global namespace, KHONG anh huong
// boi RootNamespace); khai bao lai partial class public CUNG TEN trong global namespace (khong duoc
// boc trong "namespace CapitalPulse.Gateway { }", se tao nham 1 class khac) de override do
// accessibility -- ky thuat chuan cua ASP.NET Core Minimal API khi can test qua WebApplicationFactory.
public partial class Program;
