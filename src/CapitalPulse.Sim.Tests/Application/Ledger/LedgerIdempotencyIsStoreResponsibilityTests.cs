using CapitalPulse.Sim.Application.Ledger;
using CapitalPulse.Sim.Domain.Economics;
using CapitalPulse.Sim.Domain.Ledger;
using CapitalPulse.Sim.Domain.Ordering;
using CapitalPulse.Sim.Tests.Domain.Economics;

namespace CapitalPulse.Sim.Tests.Application.Ledger;

/// <summary>
/// QA — test MỚI, bổ sung (KHÔNG lặp lại) <see cref="LedgerSystemIdempotencyTests"/>. Trọng tâm khác:
/// test cũ (BUG-001) chứng minh HẬU QUẢ (Cogs/Doanh thu bị nhân đôi khi dùng fake store không enforce
/// UNIQUE). Test này chứng minh NGUYÊN NHÂN KIẾN TRÚC ở đúng mức Tech Lead tự khai trong
/// src/README.md ("Idempotency chỉ được bảo vệ THẬT khi dùng PostgresLedgerStore thật — đây là lựa
/// chọn kiến trúc có chủ đích, đẩy trách nhiệm uniqueness xuống tầng lưu trữ"): bằng cách kiểm tra
/// TRỰC TIẾP payload mà <see cref="LedgerSystem"/> gửi xuống <see cref="ILedgerStore.AppendAsync"/>
/// qua 2 lần gọi trùng <c>orderId</c> — xác nhận <see cref="LedgerSystem"/> luôn sinh ra CÙNG
/// <see cref="LedgerEvent.IdempotencyKey"/> cho 2 lần gọi (đủ thông tin để BẤT KỲ <see cref="ILedgerStore"/>
/// nào muốn chặn trùng lặp đều CÓ THỂ chặn được), nhưng <see cref="LedgerSystem"/> KHÔNG tự đọc lại
/// <see cref="LedgerSystem.Entries"/>/gọi store để kiểm tra trùng TRƯỚC khi gọi
/// <see cref="ILedgerStore.AppendAsync"/> lần 2 — nên việc enforce "có hay không" PHỤ THUỘC HOÀN
/// TOÀN vào implementation cụ thể của <see cref="ILedgerStore"/>, không phải 1 bất biến (invariant)
/// tự thân của <see cref="LedgerSystem"/> (Application layer).
///
/// <para><b>Kết luận QA (không phải bug mới, xác nhận lại framing của BUG-001 ở góc nhìn kiến
/// trúc)</b>: Idempotency KHÔNG phải invariant của <see cref="LedgerSystem"/> — nó là một
/// RESPONSIBILITY ĐƯỢC ỦY THÁC (delegated) cho tầng Infrastructure qua hợp đồng ngầm
/// "IdempotencyKey giống nhau cho 2 request giống nhau". Hợp đồng này CHỈ được tôn trọng khi
/// implementation <see cref="ILedgerStore"/> tự enforce unique (như <c>PostgresLedgerStore</c> qua
/// UNIQUE constraint DB) — bất kỳ implementation mới nào (ví dụ 1 adapter in-memory cho dev/demo
/// không nối Postgres) PHẢI tự enforce lại unique nếu muốn an toàn, nếu không sẽ tái hiện NGUYÊN VẸN
/// BUG-001 dù chạy đúng 100% logic nghiệp vụ của <see cref="LedgerSystem"/>.</para>
/// </summary>
public sealed class LedgerIdempotencyIsStoreResponsibilityTests
{
    [Fact]
    public async Task PostFnbSale_CalledTwiceWithSameOrderId_SendsIdenticalIdempotencyKeyToStore_ButLedgerSystemNeverChecksItBeforeAppending()
    {
        var calculator = new MarginBasedCalculator();
        var store = new InMemoryLedgerStore();
        var sut = new LedgerSystem(calculator, store, companyId: 1);
        var inputs = MarginBasedCalculatorTests.HotPotInputs();
        const string orderId = "HP-DELEGATION-001";

        // Client retry: cung orderId, 2 tick KHAC NHAU (khong chi trung tick, dung dung thiet ke
        // "IdempotencyKey KHONG nhung tick" ma LedgerSystem.PostInternal da chon -- xem XML doc
        // LedgerSystem). Neu idempotency la trach nhiem cua LedgerSystem, lan goi thu 2 phai bi
        // tu choi/no-op O DAY, TRUOC KHI goi AppendAsync -- nhung khong, no cu goi thang xuong store.
        await sut.PostFnbSale(tick: 100, orderId, OrderChannel.DineIn, inputs);
        await sut.PostFnbSale(tick: 101, orderId, OrderChannel.DineIn, inputs);

        // ----- Bang chung "ha tang luu tru CO DU THONG TIN de chan trung" -----
        // Ca 2 lan goi deu sinh IdempotencyKey "{orderId}:Sale" GIONG TUYET DOI nhau cho but toan
        // "Sale" (dong dau tien duoc post) -- bat ky ILedgerStore nao muon enforce UNIQUE deu CO THE
        // lam duoc chi voi (companyId, dayIndex, idempotencyKey) nay, KHONG can sua LedgerSystem.
        var saleEvents = store.Appended
            .Where(a => a.LedgerEvent.IdempotencyKey == $"{orderId}:Sale")
            .ToList();
        Assert.Equal(2, saleEvents.Count); // CA 2 lan deu toi duoc store (khong bi chan som)
        Assert.Equal(saleEvents[0].LedgerEvent.IdempotencyKey, saleEvents[1].LedgerEvent.IdempotencyKey);
        Assert.Equal(saleEvents[0].LedgerEvent.CompanyId, saleEvents[1].LedgerEvent.CompanyId);
        Assert.Equal(saleEvents[0].LedgerEvent.DayIndex, saleEvents[1].LedgerEvent.DayIndex); // cung ngay game (DaysPerGameMonth=30, tick 100/101 cung day_index=0)

        // ----- Bang chung "LedgerSystem KHONG tu kiem tra truoc khi goi AppendAsync lan 2" -----
        // Neu LedgerSystem CO kiem tra (vi du doc lai _entries de tim orderId da post), lan goi thu 2
        // se KHONG bao gio toi duoc AppendAsync -- nhung o day store.Appended co DU 4 lan goi (2 lan x
        // 2 but toan Sale+Cogs cho HotPot DineIn), xac nhan LedgerSystem goi store VO DIEU KIEN, uy
        // thac toan bo quyet dinh "co chan hay khong" cho implementation cua ILedgerStore.
        Assert.Equal(4, store.Appended.Count);
        Assert.Equal(4, sut.Entries.Count); // InMemoryLedgerStore luon "thanh cong" -> _entries cung nhan het, dung README "BUG-001 van dung voi fake khong enforce UNIQUE"
    }
}
