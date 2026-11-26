using CapitalPulse.Presentation.Shared;

namespace CapitalPulse.Demo.Tests;

// [FIX BUG-004] Unit test cho ham THUAN OrderChannelAllocator.Allocate (xem Program.cs: nguon goc bug
// la nhap %Delivery > 100 khong bi clamp, lam tong don persist > SoDon da nhap -- xem
// TEST_REPORT_DEMO_PLAYABILITY.md muc BUG-004).
// [Brief #08/DEC-101 bo sung] OrderChannelAllocator da CHUYEN sang CapitalPulse.Presentation.Shared
// (dung chung voi CapitalPulse.Gateway) -- test nay van chay dung vi CapitalPulse.Demo.Tests tham
// chieu CapitalPulse.Demo, ma CapitalPulse.Demo tham chieu (transitive) Presentation.Shared.
public class OrderChannelAllocatorTests
{
    // --- Kich ban tai hien CHINH XAC bug QA bao cao: SoDon=20 (sau khi -20 bi clamp ve mac dinh o
    // Program.cs), %Delivery=120, %Takeaway=50 ---
    [Fact]
    public void Allocate_WhenDeliveryPercentOver100_ClampsDeliveryTo100AndZerosTakeaway()
    {
        var result = OrderChannelAllocator.Allocate(totalOrders: 20, rawDeliveryPercent: 120, rawTakeawayPercent: 50);

        Assert.Equal(100, result.DeliveryPercent);
        Assert.Equal(0, result.TakeawayPercent);
        Assert.Equal(20, result.DeliveryCount);
        Assert.Equal(0, result.TakeawayCount);
        Assert.Equal(0, result.DineInCount);

        // Bat bien quan trong nhat cua bug: tong 3 kenh PHAI bang dung SoDon da nhap, KHONG duoc sinh
        // "don ao" (bug cu: 24 don Delivery thay vi 20).
        Assert.Equal(20, result.TotalPersisted);

        // Phai co canh bao RO RANG ve viec Delivery bi clamp (truoc day KHONG co canh bao nay).
        Assert.Contains(result.AdjustmentMessages, m => m.Contains("Giao hang") && m.Contains("120") && m.Contains("100"));
    }

    [Theory]
    [InlineData(0, 0, 0, 0, 0, 0)]
    [InlineData(20, 40, 10, 8, 2, 10)] // mac dinh README: 40% delivery, 10% takeaway, 50% dine-in
    [InlineData(20, 60, 0, 12, 0, 8)] // kich ban B trong test report QA
    [InlineData(20, 120, 50, 20, 0, 0)] // kich ban BUG-004
    [InlineData(20, 150, 150, 20, 0, 0)] // ca 2 deu vuot 100, delivery uu tien giu nguyen (sau clamp)
    [InlineData(20, -30, 10, 0, 2, 18)] // delivery am -> clamp ve 0
    [InlineData(25, 18, 10, 4, 2, 19)] // kich ban A ngay 4 trong test report QA
    public void Allocate_AlwaysSumsExactlyToTotalOrders(
        int totalOrders, int rawDeliveryPercent, int rawTakeawayPercent,
        int expectedDeliveryCount, int expectedTakeawayCount, int expectedDineInCount)
    {
        var result = OrderChannelAllocator.Allocate(totalOrders, rawDeliveryPercent, rawTakeawayPercent);

        Assert.Equal(totalOrders, result.TotalPersisted);
        Assert.Equal(expectedDeliveryCount, result.DeliveryCount);
        Assert.Equal(expectedTakeawayCount, result.TakeawayCount);
        Assert.Equal(expectedDineInCount, result.DineInCount);
    }

    [Fact]
    public void Allocate_WhenBothPercentsWithinRangeButSumOver100_KeepsDeliveryAndReducesTakeaway()
    {
        var result = OrderChannelAllocator.Allocate(totalOrders: 20, rawDeliveryPercent: 70, rawTakeawayPercent: 50);

        Assert.Equal(70, result.DeliveryPercent);
        Assert.Equal(30, result.TakeawayPercent); // 100 - 70, khong phai bi ep ve 0
        Assert.Equal(20, result.TotalPersisted);
        Assert.Contains(result.AdjustmentMessages, m => m.Contains("Takeaway"));
    }

    [Fact]
    public void Allocate_WhenInputsAlreadyValid_ProducesNoAdjustmentMessages()
    {
        var result = OrderChannelAllocator.Allocate(totalOrders: 20, rawDeliveryPercent: 40, rawTakeawayPercent: 10);

        Assert.Empty(result.AdjustmentMessages);
        Assert.Equal(20, result.TotalPersisted);
    }

    [Fact]
    public void Allocate_NegativeTotalOrders_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => OrderChannelAllocator.Allocate(-1, 40, 10));
    }
}
