using CapitalPulse.Sim.Application.Ledger;
using CapitalPulse.Sim.Domain.Economics;
using CapitalPulse.Sim.Domain.Ledger;
using CapitalPulse.Sim.Domain.Ordering;
using CapitalPulse.Sim.Domain.Primitives;
using CapitalPulse.Sim.Tests.Domain.Economics;

namespace CapitalPulse.Sim.Tests.Application.Ledger;

/// <summary>
/// QA — minh chung rui ro #1 da duoc Tech Lead tu khai bao trong src/README.md "Rui ro cho Tester":
/// <see cref="LedgerSystem.PostFnbSale"/> KHONG tu kiem tra trong-RAM "orderId nay da post chua".
/// Test nay XAC NHAN hanh vi lech chuan hien tai (post trung) BANG CACH assert dung hanh vi loi do
/// xay ra -- khong phai de "fix" o tang nay, chi de ghi nhan bang chung tai hien duoc (BUG-001, xem
/// TEST_REPORT). [CAP NHAT lan "Infrastructure wiring"]: bao ve idempotency THAT da duoc them o
/// tang Postgres (UNIQUE idempotency_key, xem PostgresLedgerStore/LedgerSystem XML doc) -- nhung
/// test nay dung 1 FAKE <see cref="InMemoryLedgerStore"/> KHONG tu enforce UNIQUE nen van tai hien
/// dung y nguyen BUG-001 o muc trong-RAM. Xem
/// <c>CapitalPulse.Infrastructure.Tests.PostgresLedgerPersistenceIntegrationTests</c> cho bai test
/// idempotency THAT (noi Postgres thuc, SELECT COUNT xac nhan chi 1 bo duoc ghi).
/// </summary>
public class LedgerSystemIdempotencyTests
{
    [Fact]
    public async Task PostFnbSale_CalledTwiceWithSameOrderId_PostsDuplicateLedgerEntries_BUG001()
    {
        var calculator = new MarginBasedCalculator();
        var sut = new LedgerSystem(calculator, new InMemoryLedgerStore(), companyId: 1);
        var inputs = MarginBasedCalculatorTests.HotPotInputs();

        // Giong 1 tinh huong thuc te: client retry do mat ket noi giua request/response, goi lai
        // DUNG cung orderId "HP-DUP-001" 2 lan.
        var firstCallEntries = await sut.PostFnbSale(tick: 100, orderId: "HP-DUP-001", OrderChannel.DineIn, inputs);
        var secondCallEntries = await sut.PostFnbSale(tick: 101, orderId: "HP-DUP-001", OrderChannel.DineIn, inputs);

        // KY VONG DUNG (nghiep vu): lan goi lai cung orderId phai bi tu choi hoac no-op, Cogs chi
        // nen tang 1 lan ingredientCost.
        // HANH VI THUC TE (BUG-001, nghiem trong = Critical cho he thong tai chinh): LedgerSystem
        // khong biet "HP-DUP-001" da post roi -> ghi so LAN THU HAI, nhan doi Cogs/Doanh thu "tao
        // tien" ngoai ledger that (vi pham bat bien "khong tao/mat tien ngoai ledger" cua dieu le QA).
        Money expectedCogsIfIdempotent = inputs.IngredientCost; // ky vong DUNG neu co idempotency
        Money actualCogs = sut.NetDebitMovement(AccountCode.Cogs, CurrencyCode.VND);

        Assert.Equal(2, firstCallEntries.Count); // ghi nhan so but toan lan 1 (DineIn, khong bao bi = 2)
        Assert.Equal(firstCallEntries.Count, secondCallEntries.Count); // lan 2 post LAI y het so luong but toan

        // Day la dong chung minh BUG-001 that su xay ra: Cogs thuc te GAP DOI ky vong dung.
        Assert.Equal(expectedCogsIfIdempotent * 2, actualCogs);
        Assert.NotEqual(expectedCogsIfIdempotent, actualCogs);

        // Tong so JournalEntry trong ledger = 4 (2 but toan/don x 2 lan goi) -- xac nhan ro rang
        // KHONG co bat ky bao ve trung lap nao o tang LedgerSystem.
        Assert.Equal(4, sut.Entries.Count);
    }
}
