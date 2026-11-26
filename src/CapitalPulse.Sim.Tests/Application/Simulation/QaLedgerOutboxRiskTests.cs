using CapitalPulse.Sim.Application.Ledger;
using CapitalPulse.Sim.Application.Simulation;
using CapitalPulse.Sim.Domain.Economics;
using CapitalPulse.Sim.Domain.Ledger;
using CapitalPulse.Sim.Domain.Ordering;
using CapitalPulse.Sim.Domain.Simulation;
using CapitalPulse.Sim.Tests.Application.Ledger;
using CapitalPulse.Sim.Tests.Domain.Economics;

namespace CapitalPulse.Sim.Tests.Application.Simulation;

/// <summary>
/// QA — test MỚI, tập trung đúng 2 rủi ro Tech Lead tự khai chưa giải quyết trong src/README.md
/// mục "MỚI LƯỢT NÀY — Nối LedgerSystem vào tick loop bằng Outbox Pattern" §5 ("Rủi ro/hạn chế đã
/// biết"):
/// <list type="number">
/// <item>Rủi ro #1 (ĐÃ FIX, BUG-003) — <see cref="SimulationKernel.FlushLedgerOutboxAsync"/> giờ ĐÃ
/// kiểm tra <see cref="PendingFnbSale.CompanyId"/> của từng item có khớp với
/// <see cref="LedgerSystem.CompanyId"/> của <see cref="LedgerSystem"/> instance truyền vào Flush hay
/// không — nếu KHÁC, item bị đưa vào <c>Failed</c> với
/// <see cref="LedgerOutboxCompanyMismatchException"/>, TUYỆT ĐỐI không gọi <c>PostFnbSale</c>. Test
/// dưới xác nhận hành vi SAU KHI FIX: KHÔNG có <see cref="LedgerEvent"/> nào được ghi (cả company
/// của item và company của <c>LedgerSystem</c> đều không có bản ghi nào từ item này) — xem BUG-003.</item>
/// <item>Rủi ro #4 — "dead-letter"/crash giữa batch: xác nhận <c>catch (Exception ex)</c> chung của
/// <see cref="SimulationKernel.FlushLedgerOutboxAsync"/> áp dụng cho MỌI loại exception (kể cả lỗi mô
/// phỏng hạ tầng như <see cref="TimeoutException"/>/<see cref="InvalidOperationException"/> không
/// phải lỗi nghiệp vụ per-item), nghĩa là chính sách "skip-and-collect" THỰC RA bảo vệ được batch
/// khỏi crash toàn bộ ngay cả với lỗi hạ tầng giả lập — khác với lo ngại README ghi "flush co the
/// crash giua batch" (ghi nhận finding, không coi là bug nếu hành vi nhất quán).</item>
/// </list>
/// </summary>
public class QaLedgerOutboxRiskTests
{
    /// <summary>Fake <see cref="ILedgerStore"/> luôn AppendAsync thành công (giống
    /// <see cref="InMemoryLedgerStore"/> nhưng public trong file này để không phải sửa fake có sẵn) —
    /// dùng cho test BUG-003 vì không cần mô phỏng UNIQUE, chỉ cần xác nhận LedgerEvent.CompanyId nào
    /// được ghi thực tế.</summary>
    private sealed class RecordingLedgerStore : ILedgerStore
    {
        public List<LedgerEvent> AppendedEvents { get; } = [];

        public Task AppendAsync(LedgerEvent ledgerEvent, JournalEntry entry, CancellationToken ct = default)
        {
            AppendedEvents.Add(ledgerEvent);
            return Task.CompletedTask;
        }
    }

    /// <summary>Fake <see cref="ILedgerStore"/> ném 1 exception KHÔNG phải lỗi nghiệp vụ (mô phỏng lỗi
    /// hạ tầng, ví dụ Postgres timeout/mất kết nối giữa batch) cho ĐÚNG 1 orderId chỉ định trước — các
    /// orderId khác AppendAsync thành công bình thường.</summary>
    private sealed class InfrastructureFaultInjectingLedgerStore : ILedgerStore
    {
        private readonly string _faultyIdempotencyKeyPrefix;
        private readonly Exception _faultToThrow;
        public List<LedgerEvent> AppendedEvents { get; } = [];

        public InfrastructureFaultInjectingLedgerStore(string faultyOrderId, Exception faultToThrow)
        {
            _faultyIdempotencyKeyPrefix = $"{faultyOrderId}:";
            _faultToThrow = faultToThrow;
        }

        public Task AppendAsync(LedgerEvent ledgerEvent, JournalEntry entry, CancellationToken ct = default)
        {
            if (ledgerEvent.IdempotencyKey.StartsWith(_faultyIdempotencyKeyPrefix, StringComparison.Ordinal))
                throw _faultToThrow;

            AppendedEvents.Add(ledgerEvent);
            return Task.CompletedTask;
        }
    }

    /// <summary>
    /// BUG-003 (Critical) — ĐÃ FIX: <see cref="SimulationKernel.FlushLedgerOutboxAsync"/> giờ ĐỐI
    /// CHIẾU <see cref="LedgerSystem.CompanyId"/> của <paramref name="ledgerSystem"/> (tham số test,
    /// qua tên biến cục bộ) với <see cref="PendingFnbSale.CompanyId"/> của TỪNG item trong outbox
    /// TRƯỚC khi gọi <c>ledgerSystem.PostFnbSale(...)</c> — nếu KHÁC, item bị đưa vào
    /// <c>Failed</c> với <see cref="LedgerOutboxCompanyMismatchException"/> (đủ 2 CompanyId + orderId
    /// để debug), TUYỆT ĐỐI KHÔNG gọi <c>PostFnbSale</c>. Test này xác nhận: KHÔNG có
    /// <see cref="LedgerEvent"/> nào được ghi từ item này — cả company 100 (của <c>ledgerSystem</c>)
    /// VÀ company 200 (của chính <see cref="PendingFnbSale"/>) đều không có bản ghi nào — loại bỏ
    /// hoàn toàn rủi ro sai lệch sổ sách tài chính "âm thầm" giữa 2 company (R3).
    /// </summary>
    [Fact]
    public async Task FlushLedgerOutboxAsync_PendingSaleCompanyIdMismatchesLedgerSystemCompany_RejectedAsFailed_NoLedgerEventWrittenToEitherCompany_BUG003Fixed()
    {
        const int ledgerSystemCompanyId = 100; // "so sach" duoc truyen vao Flush.
        const int pendingSaleCompanyId = 200;  // CompanyId THUC SU cua item trong outbox -- KHAC ledgerSystemCompanyId.

        var store = new RecordingLedgerStore();
        var calculator = new MarginBasedCalculator();
        var ledgerSystem = new LedgerSystem(calculator, store, ledgerSystemCompanyId);
        var outbox = new LedgerOutbox();
        var kernel = new SimulationKernel(pipeline: [new TimeSystem()], ledgerOutbox: outbox);
        var inputs = MarginBasedCalculatorTests.HotPotInputs();

        outbox.Enqueue(new PendingFnbSale(pendingSaleCompanyId, 10, "ORD-CROSS-COMPANY", OrderChannel.DineIn, inputs));

        var result = await kernel.FlushLedgerOutboxAsync(ledgerSystem);

        // Hanh vi SAU KHI FIX: item bi TU CHOI, dua vao Failed, KHONG duoc coi la "thanh cong".
        Assert.Empty(result.Succeeded);
        Assert.Single(result.Failed);
        Assert.Equal("ORD-CROSS-COMPANY", result.Failed[0].Sale.OrderId);
        var mismatch = Assert.IsType<LedgerOutboxCompanyMismatchException>(result.Failed[0].Error);
        Assert.Equal(pendingSaleCompanyId, mismatch.PendingSaleCompanyId);
        Assert.Equal(ledgerSystemCompanyId, mismatch.LedgerSystemCompanyId);
        Assert.Equal("ORD-CROSS-COMPANY", mismatch.OrderId);

        // KHONG co LedgerEvent nao duoc ghi -- ca company 100 (ledgerSystem) va 200 (PendingFnbSale)
        // deu KHONG co ban ghi nao tu item nay -- xac nhan guard chan DUNG truoc khi ghi, khong chi
        // chan "nhin thay loi" ma van lo ghi mot phan.
        Assert.Empty(store.AppendedEvents);
        Assert.DoesNotContain(store.AppendedEvents, e => e.CompanyId == ledgerSystemCompanyId);
        Assert.DoesNotContain(store.AppendedEvents, e => e.CompanyId == pendingSaleCompanyId);
    }

    /// <summary>
    /// Rủi ro #4 (dead-letter/crash giữa batch): mô phỏng 1 <see cref="ILedgerStore"/> mà
    /// <c>AppendAsync</c> ném <see cref="TimeoutException"/> (lỗi hạ tầng giả lập, KHÔNG phải
    /// <c>PostgresException</c>/UNIQUE như chính sách "skip-and-collect" cũ đã test) cho item thứ 2
    /// trong batch 3 item. Xác nhận hành vi THỰC TẾ của <c>catch (Exception ex)</c> chung trong
    /// <see cref="SimulationKernel.FlushLedgerOutboxAsync"/>: áp dụng cho MỌI loại <see cref="Exception"/>
    /// (không phân biệt lỗi nghiệp vụ per-item và lỗi hạ tầng) — item thứ 3 VẪN được xử lý sau khi
    /// item thứ 2 ném <see cref="TimeoutException"/>, batch KHÔNG dừng/crash giữa đường.
    /// </summary>
    [Fact]
    public async Task FlushLedgerOutboxAsync_SecondItemThrowsInfrastructureStyleException_ThirdItemStillProcessed_NoBatchCrash()
    {
        const int companyId = 300;
        var faultyStore = new InfrastructureFaultInjectingLedgerStore(
            faultyOrderId: "ORD-INFRA-FAULT",
            faultToThrow: new TimeoutException("Mo phong Postgres timeout giua batch (loi ha tang, khac loi nghiep vu)."));
        var calculator = new MarginBasedCalculator();
        var ledgerSystem = new LedgerSystem(calculator, faultyStore, companyId);
        var outbox = new LedgerOutbox();
        var kernel = new SimulationKernel(pipeline: [new TimeSystem()], ledgerOutbox: outbox);
        var inputs = MarginBasedCalculatorTests.HotPotInputs();

        outbox.Enqueue(new PendingFnbSale(companyId, 10, "ORD-BEFORE-FAULT", OrderChannel.DineIn, inputs));
        outbox.Enqueue(new PendingFnbSale(companyId, 11, "ORD-INFRA-FAULT", OrderChannel.DineIn, inputs));
        outbox.Enqueue(new PendingFnbSale(companyId, 12, "ORD-AFTER-FAULT", OrderChannel.DineIn, inputs));

        var result = await kernel.FlushLedgerOutboxAsync(ledgerSystem);

        // Ca 2 item hop le (truoc va SAU item loi) deu duoc xu ly -- batch KHONG dung/crash giua
        // duong khi gap TimeoutException (loi ha tang gia lap, khac PostgresException/UNIQUE).
        Assert.Equal(2, result.Succeeded.Count);
        Assert.Equal("ORD-BEFORE-FAULT", result.Succeeded[0].OrderId);
        Assert.Equal("ORD-AFTER-FAULT", result.Succeeded[1].OrderId);

        Assert.Single(result.Failed);
        Assert.Equal("ORD-INFRA-FAULT", result.Failed[0].Sale.OrderId);
        Assert.IsType<TimeoutException>(result.Failed[0].Error);

        // Outbox van duoc drain het (DrainAll chay truoc khi vong lap try/catch bat dau) -- item 3
        // KHONG bi "mat" du item 2 that bai vi loi ha tang.
        Assert.Equal(0, outbox.PendingCount);

        // HotPot DineIn: 2 but toan/don (Sale, Cogs). 2 don thanh cong x 2 = 4 but toan trong-RAM cua
        // LedgerSystem -- item loi (ORD-INFRA-FAULT) khong de lai dau vet nao trong _entries.
        Assert.Equal(4, ledgerSystem.Entries.Count);
    }
}
