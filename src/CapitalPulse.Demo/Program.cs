using CapitalPulse.Presentation.Shared;
using CapitalPulse.Sim.Domain.Economics;
using CapitalPulse.Sim.Domain.Fnb;
using CapitalPulse.Sim.Domain.Ordering;
using CapitalPulse.Sim.Infrastructure.Persistence;

// =====================================================================================================
// CAPITAL PULSE 3D -- DEMO CONSOLE (Presentation layer, 04_technical_architecture_spec.md Sec 19)
// Muc dich: ban demo THAT dau tien nguoi dung co the tu tay tuong tac (chua co Unity client) -- MOI
// so lieu hien thi deu tinh THAT qua MarginBasedCalculator (qua LedgerSystem.PostFnbSale) va ghi
// THAT xuong Postgres qua PostgresLedgerStore, roi DOC LAI tu Postgres de hien thi (xem
// DailyChannelReportReader.cs) -- KHONG co so lieu gia/hardcode hien thi.
//
// Kien truc: Program.cs KHONG tu tinh CM/doanh thu (dung Dependency Rule, xem SKILL.md Sec 1) -- chi
// dieu phoi: doc input console -> CompanyRuntime (Application: SimulationKernel/LedgerSystem) ->
// Postgres (Infrastructure) -> doc lai bao cao (Infrastructure, Npgsql truc tiep, xem rui ro da ghi
// trong DailyChannelReportReader.cs) -> in console.
// =====================================================================================================

Console.OutputEncoding = System.Text.Encoding.UTF8;
var ct = CancellationToken.None;

PrintBanner();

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
    var applied = await runner.ApplyPendingMigrationsAsync(migrationsDir, ct);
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

Console.WriteLine();
Console.WriteLine("Dang khoi tao 2 cong ty demo (tiep tuc tu ngay da dung, neu co)...");
var hotPot = await CompanyRuntime.CreateAsync(CompanyProfiles.HotPot, connectionString, calculator, ledgerStore, ct);
var streetSnack = await CompanyRuntime.CreateAsync(CompanyProfiles.StreetSnack, connectionString, calculator, ledgerStore, ct);
Console.WriteLine("  OK.");

var selected = ChooseCompanies(hotPot, streetSnack);
if (selected.Count == 0)
{
    Console.WriteLine("Khong chon cong ty nao -- ket thuc.");
    return 0;
}

// [DEC-097, UAT Conditional Pass muc 2] CM-mix shift (Sec 17.2) va Kitchen Capacity Contention
// (Sec 17.6) la 2 co che kinh te DOC LAP -- chi doi %Delivery (giu Tong don) KHONG the hien Omega,
// phai CONG THEM don Delivery vuot Tong don mac dinh moi thay Omega tang. Xem README.md muc "2 Kich
// ban de hieu dung 2 bai hoc" (Kich ban A/B) de biet huong dan tung buoc.
Console.WriteLine();
Console.WriteLine("Meo: de thay CM-mix shift (Kich ban A), giu nguyen Tong don moi ngay, chi tang %Delivery.");
Console.WriteLine("     De thay tranh chap cong suat bep (Kich ban B, Omega tang), hay CONG THEM don Delivery");
Console.WriteLine("     tren muc Tong don cu (tang 'So don hom nay'), KHONG chi doi %Delivery -- xem README.md");
Console.WriteLine("     muc '2 Kich ban de hieu dung 2 bai hoc'.");

var trends = new Dictionary<int, List<(long SessionDay, long Revenue, long Cm, double DeliveryShare)>>();
foreach (var c in selected) trends[c.Profile.CompanyId] = [];

long sessionDay = 1;
while (true)
{
    Console.WriteLine();
    Console.WriteLine($"===== NGAY {sessionDay} (phien demo) ===== (gõ 'q' + Enter de thoat, Enter de tiep tuc)");
    var line = Console.ReadLine();
    // [FIX] line==null nghia la stdin da EOF (vi du script/redirect het input, hoac Ctrl+Z/Ctrl+D) --
    // PHAI dung lai giong 'q', neu khong ReadIntOrDefault() ben duoi se tra ve default() mai mai (vi
    // Console.ReadLine() tra null ngay lap tuc khong block them) va vong lap "chay vo han ngay voi
    // gia tri mac dinh" (da phat hien THAT khi tu kiem thu end-to-end bang stdin redirect -- xem
    // README.md muc "Rui ro da biet").
    if (line is null || line.Trim().Equals("q", StringComparison.OrdinalIgnoreCase))
        break;

    foreach (var company in selected)
    {
        Console.WriteLine();
        Console.WriteLine($"-- {company.Profile.DisplayName} (FnbFormat={company.Profile.Format}) --");

        int totalOrders = ReadIntOrDefault("  So don hom nay (Enter = 20): ", 20);
        int deliveryPercent = ReadIntOrDefault("  % don Giao hang (Enter = 40): ", 40);
        int takeawayPercent = ReadIntOrDefault("  % don Mang di/Takeaway (Enter = 10): ", 10);

        // [FIX BUG-004] Ca deliveryPercent va takeawayPercent duoc clamp ve [0,100] TRUOC KHI cong
        // (truoc day chi rebalance Takeaway, khong clamp Delivery tu than > 100 -- xem
        // OrderChannelAllocator.cs va TEST_REPORT_DEMO_PLAYABILITY.md). Moi dieu chinh deu duoc IN RA
        // ro rang cho nguoi dung, khong con am tham sua so.
        var allocation = OrderChannelAllocator.Allocate(totalOrders, deliveryPercent, takeawayPercent);
        foreach (var msg in allocation.AdjustmentMessages)
            Console.WriteLine($"  [CANH BAO] {msg}");

        int dineInCount = allocation.DineInCount;
        int takeawayCount = allocation.TakeawayCount;
        int deliveryCount = allocation.DeliveryCount;

        // Bat bien bat buoc: tong 3 kenh persist phai bang DUNG so don nguoi dung da nhap (hoac gia
        // tri mac dinh da clamp) -- khong bao gio sinh "don ao" nhu bug cu.
        System.Diagnostics.Debug.Assert(allocation.TotalPersisted == totalOrders,
            "Tong so don 3 kenh phai bang dung TotalOrders -- bat bien BUG-004 bi vi pham.");

        company.PlaceOrdersForToday(dineInCount, takeawayCount, deliveryCount, sessionDay);

        var flushResult = await company.RunOneGameDayAsync(ct);
        if (flushResult.Failed.Count > 0)
        {
            Console.WriteLine($"  [LOI] {flushResult.Failed.Count} don khong ghi duoc so:");
            foreach (var f in flushResult.Failed)
                Console.WriteLine($"    - Don #{f.Sale.OrderId}: {f.Error.Message}");
        }

        long dayIndex = company.LastRunDayIndex;
        var rows = await DailyChannelReportReader.ReadAsync(connectionString, company.Profile.CompanyId, dayIndex, ct);

        PrintChannelTable(rows);

        long totalRevenue = rows.Sum(r => r.RevenueVnd);
        long totalCm = rows.Sum(r => r.ContributionMarginVnd);
        long totalOrdersPersisted = rows.Sum(r => r.OrderCount);
        var deliveryRow = rows.FirstOrDefault(r => r.Channel == OrderChannel.Delivery);
        double deliveryShare = totalOrdersPersisted == 0 ? 0
            : (deliveryRow is null ? 0 : (double)deliveryRow.OrderCount / totalOrdersPersisted * 100.0);

        Console.WriteLine($"  Tong: Doanh thu={totalRevenue:N0}d | CM={totalCm:N0}d | %%CM={(totalRevenue == 0 ? 0 : (double)totalCm / totalRevenue * 100):N1}% | Ty trong Delivery={deliveryShare:N1}%");

        // [THAY THE CANH BAO TEXT GAN CUNG DEC-082 CU -- xem README.md "Co che KitchenCapacity THAT"]
        // Khong con 1 dong canh bao DIEN GIAI SAN nua -- thay bang SO LIEU THAT (rho/Omega/CMLoss) tu
        // KitchenCapacityCalculator (01_economic_model_spec.md Sec 17.6, DEC-091), de nguoi choi TU
        // THAY hau qua tien that qua so, khong phai qua 1 cau canh bao dien giai. CMLoss (neu > 0)
        // duoc TRU THEM vao CM tong ngay hien thi (tong hop THEM, khong sua MarginBasedCalculator/
        // ChannelReportRow da doc tu Postgres).
        var kitchenCapacity = company.ComputeKitchenCapacity(dineInCount, takeawayCount, deliveryCount);
        if (kitchenCapacity.IsApplicable)
        {
            double rhoPercent = kitchenCapacity.Utilization.Bps / 100.0;
            double omegaPercent = kitchenCapacity.Overflow.Bps / 100.0;
            Console.WriteLine($"  [Cong suat bep] CapacityDemand={kitchenCapacity.CapacityDemand} / CapacityMax={kitchenCapacity.CapacityMax} " +
                               $"=> rho={rhoPercent:N1}% | Omega={omegaPercent:N1}%");
            // [FIX BUG-006, UAT Conditional Pass muc 4] Truoc day chi kiem tra Overflow.Bps > 0 (Omega > 0)
            // truoc khi in canh bao -- nhung Omega > 0 CHUA chac co dong nao bi mat CM that (vi du dine-in
            // tu than da vuot duoi DineInPriority, Delivery/Takeaway van duoc phuc vu du, TotalCmLoss = 0).
            // In canh bao trong truong hop do gay hieu lam "co ton that" trong khi thuc te mat 0 dong.
            // Sua: BAT BUOC ca 2 dieu kien dung (Omega > 0 VA TotalCmLoss > 0) moi in canh bao.
            if (kitchenCapacity.Overflow.Bps > 0 && kitchenCapacity.TotalCmLoss.MinorUnits > 0)
            {
                long cmAfterCapacityLoss = totalCm - kitchenCapacity.TotalCmLoss.MinorUnits;
                Console.WriteLine($"  [VUOT CONG SUAT BEP] {kitchenCapacity.DeliveryOrdersMissed} don Delivery" +
                                   (kitchenCapacity.TakeawayOrdersMissed > 0 ? $" + {kitchenCapacity.TakeawayOrdersMissed} don Takeaway" : "") +
                                   $" KHONG duoc bep phuc vu kip (mat truoc khi che bien, khong ton nguyen lieu) -- " +
                                   $"mat them {kitchenCapacity.TotalCmLoss.MinorUnits:N0}d CM co hoi. " +
                                   $"CM ngay (sau dieu chinh cong suat bep) = {cmAfterCapacityLoss:N0}d (truoc dieu chinh: {totalCm:N0}d).");
            }
        }

        trends[company.Profile.CompanyId].Add((sessionDay, totalRevenue, totalCm, deliveryShare));
        PrintTrendTable(company.Profile.DisplayName, trends[company.Profile.CompanyId]);
    }

    sessionDay++;
}

Console.WriteLine();
Console.WriteLine("Ket thuc demo. Du lieu da ghi van con trong Postgres (khong tu xoa) -- xem README.md.");
return 0;

static void PrintBanner()
{
    Console.WriteLine("=========================================================");
    Console.WriteLine(" CAPITAL PULSE 3D -- DEMO CONSOLE (M0-M1 Simulation Core)");
    Console.WriteLine(" Lau Ha Noi (HotPot) vs An vat Ha Noi (StreetSnack)");
    Console.WriteLine("=========================================================");
}

static List<CompanyRuntime> ChooseCompanies(CompanyRuntime hotPot, CompanyRuntime streetSnack)
{
    Console.WriteLine();
    Console.WriteLine("Chon cong ty de chay demo:");
    Console.WriteLine("  [1] Lau Ha Noi (HotPot, deliverySuitability=Thap)");
    Console.WriteLine("  [2] An vat Ha Noi (StreetSnack, deliverySuitability=Cao)");
    Console.WriteLine("  [3] Ca hai (mac dinh, Enter)");
    Console.Write("Lua chon: ");
    var input = Console.ReadLine()?.Trim();
    return input switch
    {
        "1" => [hotPot],
        "2" => [streetSnack],
        _ => [hotPot, streetSnack],
    };
}

static int ReadIntOrDefault(string prompt, int defaultValue)
{
    Console.Write(prompt);
    var raw = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(raw)) return defaultValue;
    return int.TryParse(raw.Trim(), out var value) && value >= 0 ? value : defaultValue;
}

static void PrintChannelTable(IReadOnlyList<ChannelReportRow> rows)
{
    Console.WriteLine("  +------------+-------+---------------+---------------+--------+");
    Console.WriteLine("  | Kenh       | SoDon | DoanhThu(VND) | CM(VND)       | %CM    |");
    Console.WriteLine("  +------------+-------+---------------+---------------+--------+");
    foreach (var channel in new[] { OrderChannel.DineIn, OrderChannel.Takeaway, OrderChannel.Delivery })
    {
        var row = rows.FirstOrDefault(r => r.Channel == channel)
                  ?? new ChannelReportRow(channel, 0, 0, 0);
        Console.WriteLine(
            $"  | {channel,-10} | {row.OrderCount,5} | {row.RevenueVnd,13:N0} | {row.ContributionMarginVnd,13:N0} | {row.CmPercent,5:N1}% |");
    }
    Console.WriteLine("  +------------+-------+---------------+---------------+--------+");
}

static void PrintTrendTable(string companyName, List<(long SessionDay, long Revenue, long Cm, double DeliveryShare)> trend)
{
    Console.WriteLine($"  Xu huong {companyName} qua cac ngay da chay trong phien nay:");
    Console.WriteLine("    Ngay | DoanhThu(VND)   | CM(VND)         | %Delivery");
    foreach (var t in trend)
        Console.WriteLine($"    {t.SessionDay,4} | {t.Revenue,15:N0} | {t.Cm,15:N0} | {t.DeliveryShare,8:N1}%");
}
