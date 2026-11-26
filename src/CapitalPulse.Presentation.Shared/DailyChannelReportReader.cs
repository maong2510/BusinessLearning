using CapitalPulse.Sim.Domain.Ordering;
using Npgsql;

namespace CapitalPulse.Presentation.Shared;

/// <summary>1 dong bao cao CM theo kenh cho 1 ngay game -- TOAN BO gia tri tien (<see cref="RevenueVnd"/>/
/// <see cref="CostVnd"/>) la SO THAT doc lai TU POSTGRES (<see cref="DailyChannelReportReader"/>), KHONG
/// phai tinh lai bang MarginBasedCalculator trong RAM cua Presentation.</summary>
public sealed record ChannelReportRow(OrderChannel Channel, long OrderCount, long RevenueVnd, long CostVnd)
{
    public long ContributionMarginVnd => RevenueVnd - CostVnd;
    public double CmPercent => RevenueVnd == 0 ? 0 : (double)ContributionMarginVnd / RevenueVnd * 100.0;
}

/// <summary>
/// Doc lai bao cao "CM theo kenh" cho 1 (companyId, dayIndex) THANG TU POSTGRES (khong tu bien tam
/// trong RAM) -- day la yeu cau ban giao "moi so lieu hien thi phai doc lai tu Postgres, khong phai
/// bien tam", dung CHUNG giua CapitalPulse.Demo (console) va CapitalPulse.Gateway (API cho web client).
/// [RUI RO/GIAN LUOC DA GHI NHAN, xem CapitalPulse.Demo/README.md ban goc] day la 1 cau SQL bao cao
/// ad-hoc viet truc tiep o Presentation, KHONG phai mot ReadModel/Projection chinh thuc qua
/// KpiEngineSystem (04_technical_architecture_spec.md Sec 5.4, chua code) -- chap nhan duoc cho Demo/
/// Gateway toi thieu nay, CAN thay bang 1 Projection/ReadModel thuc qua Application/Infrastructure
/// truoc khi dua vao SimHost thuc.
///
/// <para><b>Cach xac dinh KENH cua tung don TU DU LIEU POSTGRES, khong tu danh sach trong RAM</b>:
/// mot don hang sinh 2-3 <c>ledger_event</c> (idempotency_key dang "{orderId}:Sale"/"{orderId}:Cogs"/
/// "{orderId}:Packaging", xem <c>LedgerSystem.PostInternal</c>) -- tach <c>orderId</c> bang
/// <c>split_part(idempotency_key, ':', 1)</c>, roi xac dinh kenh cua ca nhom qua account_code CO
/// CREDIT cua dong "Sale" (5111=DineIn/5112=Takeaway/5113=Delivery, <c>AccountCode</c>) -- CHI co
/// DUNG 1 dong Revenue* cho 1 don (LedgerSystem chi ghi 1 trong 3 tai khoan Revenue* moi don). Tu do
/// gop TOAN BO cac dong chi phi (SalesDiscount/ChannelCommission/PaymentProcessingFee/
/// ShippingExpenseMerchant/Cogs/SpoilageExpense/PackagingExpense) cua CA 3 but toan cung orderId vao
/// CM cua dung kenh do -- loai bo cac dong "contra"/trung chuyen (Cash/ArAppDelivery/InventoryRaw/
/// InventoryPackaging) vi chung KHONG phai chi phi (xem XML doc LedgerSystem.PostFnbSale ve 3 nhom
/// but toan).</para>
/// </summary>
public static class DailyChannelReportReader
{
    // AccountCode so (CapitalPulse.Sim/Domain/Ledger/AccountCode.cs) -- sao chep gia tri SO (khong
    // phai cong thuc) de viet dieu kien SQL; neu AccountCode doi ma so, phai sua lai day.
    private const int RevenueDineIn = 5111;
    private const int RevenueTakeaway = 5112;
    private const int RevenueAppDelivery = 5113;
    private const int SalesDiscount = 5211;
    private const int Cogs = 6321;
    private const int PackagingExpense = 6322;
    private const int SpoilageExpense = 6323;
    private const int ChannelCommission = 6412;
    private const int PaymentProcessingFee = 6413;
    private const int ShippingExpenseMerchant = 6414;

    private const string Sql = """
        WITH order_lines AS (
            SELECT
                split_part(le.idempotency_key, ':', 1) AS order_id,
                jl.account_code,
                jl.debit_vnd,
                jl.credit_vnd
            FROM ledger_event le
            JOIN journal_entry je ON je.event_id = le.event_id AND je.day_index = le.day_index
            JOIN journal_line jl ON jl.entry_id = je.entry_id
            WHERE le.company_id = $1 AND le.day_index = $2
        ),
        order_channel AS (
            SELECT order_id,
                MAX(CASE account_code
                        WHEN 5111 THEN 0  -- DineIn
                        WHEN 5112 THEN 1  -- Takeaway
                        WHEN 5113 THEN 2  -- Delivery
                    END) AS channel_code
            FROM order_lines
            GROUP BY order_id
        )
        SELECT
            oc.channel_code,
            COUNT(DISTINCT ol.order_id) AS order_count,
            SUM(CASE WHEN ol.account_code IN (5111,5112,5113) THEN ol.credit_vnd ELSE 0 END) AS revenue_vnd,
            SUM(CASE WHEN ol.account_code IN (5211,6321,6322,6323,6412,6413,6414) THEN ol.debit_vnd ELSE 0 END) AS cost_vnd
        FROM order_lines ol
        JOIN order_channel oc ON oc.order_id = ol.order_id
        GROUP BY oc.channel_code
        ORDER BY oc.channel_code;
        """;

    public static async Task<IReadOnlyList<ChannelReportRow>> ReadAsync(
        string connectionString, int companyId, long dayIndex, CancellationToken ct)
    {
        await using var conn = new NpgsqlConnection(connectionString);
        await conn.OpenAsync(ct).ConfigureAwait(false);
        await using var cmd = new NpgsqlCommand(Sql, conn);
        cmd.Parameters.AddWithValue(companyId);
        cmd.Parameters.AddWithValue(checked((int)dayIndex));

        var rows = new List<ChannelReportRow>();
        await using var reader = await cmd.ExecuteReaderAsync(ct).ConfigureAwait(false);
        while (await reader.ReadAsync(ct).ConfigureAwait(false))
        {
            var channel = (OrderChannel)reader.GetInt32(0);
            long orderCount = reader.GetInt64(1);
            long revenue = reader.GetInt64(2);
            long cost = reader.GetInt64(3);
            rows.Add(new ChannelReportRow(channel, orderCount, revenue, cost));
        }

        return rows;
    }
}
