namespace CapitalPulse.Presentation.Shared;

// =====================================================================================================
// [FIX BUG-004, CHUYEN TU CapitalPulse.Demo o Brief #08/DEC-101 bo sung] Tach logic phan bo so don
// theo kenh (DineIn/Takeaway/Delivery) ra ham THUAN (khong I/O) de: (1) co the unit test doc lap,
// (2) dam bao bat buoc tong 3 kenh LUON LUON bang dung TotalOrders nguoi dung nhap (hoac gia tri mac
// dinh da clamp), khong bao gio sinh ra don "ao" -- xem bug QA bao cao trong
// TEST_REPORT_DEMO_PLAYABILITY.md. Dung CHUNG giua CapitalPulse.Demo (console) va CapitalPulse.Gateway
// (API cho web client) -- cung 1 quy tac phan bo kenh cho ca 2 Presentation.
//
// Nguyen tac fix:
//   1. Clamp CA deliveryPercent VA takeawayPercent ve [0,100] TRUOC KHI cong (truoc chi clamp o
//      ReadIntOrDefault cho so am, khong clamp tran 100, va rebalance chi sua Takeaway ma khong sua
//      Delivery tu than > 100).
//   2. Neu tong sau khi clamp van > 100%, uu tien giu nguyen %Delivery nguoi dung nhap, giam bot
//      %Takeaway cho vua du 100% (giu dung hanh vi rebalance cu, chi them buoc clamp con thieu).
//   3. KHONG am tham sua -- tra ve thong diep ro rang moi lan gia tri bi dieu chinh de Presentation
//      in/tra ve cho nguoi dung biet (thay vi chi 1 dong canh bao chung chung nhu truoc).
// =====================================================================================================
public static class OrderChannelAllocator
{
    public readonly record struct Result(
        int TotalOrders,
        int DeliveryPercent,
        int TakeawayPercent,
        int DineInCount,
        int TakeawayCount,
        int DeliveryCount,
        IReadOnlyList<string> AdjustmentMessages)
    {
        // Bat buoc: tong 3 kenh LUON bang dung TotalOrders -- dong vai tro nhu 1 invariant assert cho
        // ca production code (Presentation chi can doc truong nay) lan unit test.
        public int TotalPersisted => DineInCount + TakeawayCount + DeliveryCount;
    }

    public static Result Allocate(int totalOrders, int rawDeliveryPercent, int rawTakeawayPercent)
    {
        if (totalOrders < 0)
            throw new ArgumentOutOfRangeException(nameof(totalOrders), totalOrders, "totalOrders khong duoc am.");

        var messages = new List<string>();

        int deliveryPercent = Math.Clamp(rawDeliveryPercent, 0, 100);
        if (deliveryPercent != rawDeliveryPercent)
        {
            messages.Add(
                $"Da dieu chinh % don Giao hang tu {rawDeliveryPercent}% ve {deliveryPercent}% vi ngoai khoang hop le [0, 100].");
        }

        int takeawayPercent = Math.Clamp(rawTakeawayPercent, 0, 100);
        if (takeawayPercent != rawTakeawayPercent)
        {
            messages.Add(
                $"Da dieu chinh % don Mang di/Takeaway tu {rawTakeawayPercent}% ve {takeawayPercent}% vi ngoai khoang hop le [0, 100].");
        }

        if (deliveryPercent + takeawayPercent > 100)
        {
            int adjustedTakeawayPercent = 100 - deliveryPercent;
            messages.Add(
                $"Tong % Giao hang ({deliveryPercent}%) + % Takeaway ({takeawayPercent}%) > 100% -- " +
                $"giu nguyen % Giao hang, tu dong giam % Takeaway ve {adjustedTakeawayPercent}%.");
            takeawayPercent = adjustedTakeawayPercent;
        }

        int deliveryCount = totalOrders * deliveryPercent / 100;
        int takeawayCount = totalOrders * takeawayPercent / 100;
        int dineInCount = totalOrders - deliveryCount - takeawayCount;

        // Bao ve bat buoc (khong nen xay ra sau cac buoc clamp o tren, nhung tuyet doi KHONG am tham
        // nuot so am neu co loi logic phat sinh sau nay -- fail on thay vi fail silent nhu bug cu).
        if (dineInCount < 0)
            throw new InvalidOperationException(
                $"Bat bien vi pham: DineInCount tinh ra am ({dineInCount}) voi TotalOrders={totalOrders}, " +
                $"DeliveryPercent={deliveryPercent}, TakeawayPercent={takeawayPercent}. Day la loi logic can fix, " +
                "KHONG duoc am tham dua ve 0.");

        return new Result(totalOrders, deliveryPercent, takeawayPercent, dineInCount, takeawayCount, deliveryCount, messages);
    }
}
