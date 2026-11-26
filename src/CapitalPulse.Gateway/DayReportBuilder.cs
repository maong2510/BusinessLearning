using CapitalPulse.Presentation.Shared;
using CapitalPulse.Sim.Domain.Kitchen;
using CapitalPulse.Sim.Domain.Ordering;

namespace CapitalPulse.Gateway;

/// <summary>
/// Dich <see cref="ChannelReportRow"/> (doc THAT tu Postgres qua <see cref="DailyChannelReportReader"/>)
/// + <see cref="KitchenCapacityResult"/> (tuy chon) sang <see cref="DayReportDto"/> cho JSON tra ve --
/// KHONG tinh lai CM/doanh thu o day, chi tong hop/dinh dang (dung R2, Sec 2.3 "UI chi doc ReadModel",
/// giong cach <c>Program.cs</c> cua Demo da lam voi console). Dung CHUNG cho ca
/// <c>POST /companies/{id}/days/advance</c> VA <c>GET /companies/{id}/days/{dayIndex}</c>.
/// </summary>
internal static class DayReportBuilder
{
    /// <summary>Tra ve <c>null</c> neu khong co dong bao cao nao cho (companyId, dayIndex) -- nghia la
    /// ngay do CHUA TUNG duoc chay (dung de <c>GET .../days/{dayIndex}</c> tra ve 404).</summary>
    public static async Task<DayReportDto?> BuildAsync(
        string connectionString, int companyId, long dayIndex, KitchenCapacityResult? kitchenCapacity,
        IReadOnlyList<string> adjustmentMessages, CancellationToken ct)
    {
        var rows = await DailyChannelReportReader.ReadAsync(connectionString, companyId, dayIndex, ct)
            .ConfigureAwait(false);
        if (rows.Count == 0)
            return null;

        var channelDtos = new List<ChannelReportDto>();
        foreach (var channel in new[] { OrderChannel.DineIn, OrderChannel.Takeaway, OrderChannel.Delivery })
        {
            var row = rows.FirstOrDefault(r => r.Channel == channel)
                      ?? new ChannelReportRow(channel, 0, 0, 0);
            channelDtos.Add(new ChannelReportDto(
                channel.ToString(), row.OrderCount, row.RevenueVnd, row.CostVnd,
                row.ContributionMarginVnd, row.CmPercent));
        }

        long totalRevenue = rows.Sum(r => r.RevenueVnd);
        long totalCm = rows.Sum(r => r.ContributionMarginVnd);
        long totalOrders = rows.Sum(r => r.OrderCount);
        var deliveryRow = rows.FirstOrDefault(r => r.Channel == OrderChannel.Delivery);
        double deliveryShare = totalOrders == 0 ? 0
            : (deliveryRow is null ? 0 : (double)deliveryRow.OrderCount / totalOrders * 100.0);

        KitchenCapacityDto? capacityDto = null;
        long totalCmAfterLoss = totalCm;
        if (kitchenCapacity is { IsApplicable: true } kc)
        {
            capacityDto = new KitchenCapacityDto(
                kc.IsApplicable,
                kc.CapacityDemand,
                kc.CapacityMax,
                kc.Utilization.Bps / 100.0,
                kc.Overflow.Bps / 100.0,
                kc.DeliveryOrdersMissed,
                kc.TakeawayOrdersMissed,
                kc.TotalCmLoss.MinorUnits);
            totalCmAfterLoss = totalCm - kc.TotalCmLoss.MinorUnits;
        }

        return new DayReportDto(
            companyId, dayIndex, channelDtos, totalRevenue, totalCm, deliveryShare,
            capacityDto, totalCmAfterLoss, adjustmentMessages);
    }
}
