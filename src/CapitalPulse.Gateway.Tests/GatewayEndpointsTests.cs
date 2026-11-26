using System.Net;
using System.Net.Http.Json;
using CapitalPulse.Gateway;
using CapitalPulse.Presentation.Shared;
using Microsoft.AspNetCore.Mvc.Testing;

namespace CapitalPulse.Gateway.Tests;

// =====================================================================================================
// [RUI RO DA BIET, xem src/CapitalPulse.Gateway/README.md neu co, hoac src/CapitalPulse.Web/README.md
// muc "rui ro da biet"] Test nay dung WebApplicationFactory<Program> -- chay THAT Program.cs (migration
// Postgres, DI, CORS) qua TestServer trong-bo-nho (khong mo socket thuc), nhung VAN GHI/DOC THAT xuong
// Postgres local (CAN Postgres dang chay + src/.env.local dung, giong moi integration test khac trong
// repo nay). TotalOrders dung trong test deu nho/co chu dich -- mot so test (PostAdvanceDay_*) TIEU
// THU 1 day_index THAT cua cong ty demo chia se (920001/920002, xem CompanyProfiles) moi lan chay --
// KHONG chay dong thoi voi 1 phien CapitalPulse.Demo dang mo cho CUNG cong ty (co the gay nham lan
// thu tu ngay, du KHONG gay sai SO LIEU vi moi ngay van la 1 day_index rieng, dung bat bien Postgres).
// =====================================================================================================
public class GatewayEndpointsTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public GatewayEndpointsTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetCompanies_ReturnsBothDemoCompanies()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/companies");
        response.EnsureSuccessStatusCode();

        var companies = await response.Content.ReadFromJsonAsync<List<CompanyDto>>();
        Assert.NotNull(companies);
        Assert.Equal(2, companies!.Count);
        Assert.Contains(companies, c => c.CompanyId == CompanyProfiles.HotPotCompanyId && c.DisplayName == "Lau Ha Noi");
        Assert.Contains(companies, c => c.CompanyId == CompanyProfiles.StreetSnackCompanyId && c.DisplayName == "An vat Ha Noi");
        // NextDayIndex luon = LastRunDayIndex + 1 -- bat bien hinh thuc, khong phu thuoc so ngay da chay.
        Assert.All(companies, c => Assert.Equal(c.LastRunDayIndex + 1, c.NextDayIndex));
    }

    [Fact]
    public async Task GetDayReport_ForUnknownCompany_Returns404()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/companies/1/days/0");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var error = await response.Content.ReadFromJsonAsync<ErrorResponse>();
        Assert.NotNull(error);
        Assert.Contains("companyId=1", error!.Error);
    }

    [Fact]
    public async Task GetDayReport_ForDayNeverRun_Returns404()
    {
        var client = _factory.CreateClient();

        // day_index 999_999 chac chan chua tung duoc chay cho bat ky cong ty demo nao.
        var response = await client.GetAsync($"/companies/{CompanyProfiles.HotPotCompanyId}/days/999999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task PostAdvanceDay_UnknownCompany_Returns404()
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            "/companies/1/days/advance", new AdvanceDayRequest(TotalOrders: 10, DeliveryPercent: 0, TakeawayPercent: 0));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task PostAdvanceDay_ThenGetSameDay_ReturnsConsistentTotals()
    {
        var client = _factory.CreateClient();

        // 10 don, 100% dine-in (deliveryPercent=0, takeawayPercent=0) -- du de kiem chung tong nhung
        // KHONG kich hoat canh bao cong suat bep phuc tap (tranh test phu thuoc vao trang thai
        // CapacityDemand luy ke cua cac lan chay truoc -- xem XML doc CompanyRuntime.ComputeKitchenCapacity:
        // moi ngay tinh doc lap tren SO DON CUA DUNG NGAY DO, khong luy ke, nen khong co van de flaky).
        var postResponse = await client.PostAsJsonAsync(
            $"/companies/{CompanyProfiles.StreetSnackCompanyId}/days/advance",
            new AdvanceDayRequest(TotalOrders: 10, DeliveryPercent: 0, TakeawayPercent: 0));
        postResponse.EnsureSuccessStatusCode();

        var postReport = await postResponse.Content.ReadFromJsonAsync<DayReportDto>();
        Assert.NotNull(postReport);
        Assert.Equal(CompanyProfiles.StreetSnackCompanyId, postReport!.CompanyId);
        Assert.Equal(10, postReport.Channels.Sum(c => c.OrderCount));
        Assert.Equal(0, postReport.DeliverySharePercent);
        // 10 don dine-in, gia 35.000d/don (CompanyProfiles.StreetSnack) => doanh thu = 350.000d.
        Assert.Equal(350_000, postReport.TotalRevenueVnd);
        Assert.True(postReport.TotalContributionMarginVnd > 0);
        Assert.Empty(postReport.AdjustmentMessages);

        // Doc lai DUNG ngay vua chay qua GET -- phai khop CHINH XAC voi response cua POST (tru
        // KitchenCapacity, vi GET khong tinh lai - xem XML doc KitchenCapacityDto).
        var getResponse = await client.GetAsync($"/companies/{CompanyProfiles.StreetSnackCompanyId}/days/{postReport.DayIndex}");
        getResponse.EnsureSuccessStatusCode();
        var getReport = await getResponse.Content.ReadFromJsonAsync<DayReportDto>();

        Assert.NotNull(getReport);
        Assert.Equal(postReport.DayIndex, getReport!.DayIndex);
        Assert.Equal(postReport.TotalRevenueVnd, getReport.TotalRevenueVnd);
        Assert.Equal(postReport.TotalContributionMarginVnd, getReport.TotalContributionMarginVnd);
        Assert.Null(getReport.KitchenCapacity);
    }

    [Fact]
    public async Task PostAdvanceDay_ClampsOutOfRangePercentages_AndReportsAdjustmentMessages()
    {
        var client = _factory.CreateClient();

        // 120% Delivery + 50% Takeaway -- tai hien DUNG bug QA BUG-004 (xem OrderChannelAllocator):
        // phai bi clamp Delivery->100%, Takeaway->0%, va API phai TRA VE thong bao dieu chinh (khong
        // am tham sua).
        var response = await client.PostAsJsonAsync(
            $"/companies/{CompanyProfiles.HotPotCompanyId}/days/advance",
            new AdvanceDayRequest(TotalOrders: 10, DeliveryPercent: 120, TakeawayPercent: 50));
        response.EnsureSuccessStatusCode();

        var report = await response.Content.ReadFromJsonAsync<DayReportDto>();
        Assert.NotNull(report);
        Assert.Equal(2, report!.AdjustmentMessages.Count);
        Assert.Equal(100, report.DeliverySharePercent);
        var deliveryChannel = report.Channels.Single(c => c.Channel == "Delivery");
        Assert.Equal(10, deliveryChannel.OrderCount);
    }
}
