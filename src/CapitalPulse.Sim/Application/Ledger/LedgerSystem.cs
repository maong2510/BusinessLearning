using System.Text.Json;
using CapitalPulse.Sim.Domain.Economics;
using CapitalPulse.Sim.Domain.Ledger;
using CapitalPulse.Sim.Domain.Ordering;
using CapitalPulse.Sim.Domain.Primitives;
using CapitalPulse.Sim.Domain.Time;

namespace CapitalPulse.Sim.Application.Ledger;

/// <summary>
/// LedgerSystem -- Application layer cua bounded context "Ledger &amp; Accounting"
/// (04_technical_architecture_spec.md Sec 6, Sec 19 DEC-092/093). Day la USE CASE orchestrator:
/// no DIEU PHOI 2 Domain object co san (<see cref="Domain.Ledger.JournalEntry"/>/
/// <see cref="JournalLine"/> cua chinh context nay, va <see cref="MarginBasedCalculator"/> cua
/// context "Company Operations") de thuc hien nghiep vu "ghi so 1 don ban F&amp;B" -- KHONG tu
/// dinh nghia lai cong thuc CM (R: "luon goi lai calculator co san", xem SKILL.md). Tu luot
/// "Infrastructure wiring" nay, LedgerSystem CON dieu phoi them 1 port <see cref="ILedgerStore"/>
/// (Dependency Rule 4 lop, DEC-091) de PERSIST THAT xuong Postgres -- Application van KHONG biet
/// Postgres/Npgsql la gi, chi biet interface.
///
/// <para><b>Nguyen tac dong tien duy nhat cho CM</b> (yeu cau ban giao): <see cref="PostFnbSale"/>
/// goi <see cref="MarginBasedCalculator.ComputeContributionMargin"/> LAM TRONG TAI, roi DOI CHIEU
/// voi CM suy ra tu cac so hang trung gian da tinh. Vi cac so hang trung gian (phi nen tang, phi
/// quet the, hao hut, phan phi ship quan chiu) khong duoc <see cref="MarginBasedCalculator"/> expose
/// rieng (no chi tra CM TONG), LedgerSystem phai tu tinh lai CHINH XAC cac so hang nay bang cung
/// <c>Rate.ApplyTo(Money, Rounding.HalfAwayFromZero)</c> ma calculator dung noi bo -- day la tai su
/// dung 1 primitive da test (<see cref="Rate.ApplyTo"/>), KHONG phai viet lai "cong thuc CM".
///
/// [THAY DOI lan nay] Guard doi chieu CM gio chay TRUOC khi goi <see cref="ILedgerStore.AppendAsync"/>
/// bat ky dong nao (truoc day chay SAU khi da post het cac but toan vao danh sach trong-RAM, nhung
/// van CHI doc bien cuc bo, KHONG doc lai tu entries da post -- nen doi thu tu KHONG lam sai lech
/// bat ky gia tri ky vong nao da duoc Tester doi chieu truoc day). Ly do doi: tang 1 Postgres
/// (ledger_event/journal_entry/journal_line) la APPEND-ONLY, bi trigger reject_mutation() (DEC-094)
/// chan UPDATE/DELETE o MUC BANG cho MOI role -- neu guard phat hien lech SAU KHI da ghi xuong DB,
/// KHONG CON CACH NAO xoa/sua ban ghi sai do nua (chi co the ghi bu bang entry moi, phuc tap va de
/// nham). Kiem TRUOC khi ghi loai bo hoan toan rui ro nay.</para>
///
/// <para><b>Pham vi LAN NAY</b> (xem src/README.md "Rui ro cho Tester"): CHI <see cref="PostFnbSale"/>
/// cho 1 don hang don le, theo dung 4 nhom but toan yeu cau (Doanh thu, Gia von, Phi nen tang,
/// Bao bi+Ship) CONG THEM PaymentProcessingFee/SpoilageExpense/SalesDiscount(bonus_order) de bao
/// dam bat bien "CM tu ledger == CM tu MarginBasedCalculator" dung TUYET DOI (khong chi gan dung)
/// voi vi du Sec 17.3 (Lau/An vat co PaymentFeeRate/WasteRate > 0). CHUA lam: lich AR/DSO,
/// EventSourcing/EventBus day du o muc CONSUME (SimHost chua doc lai ledger_event), TrialBalance
/// toan cuc nhieu don, CostCenter dimension, huy don giao hang (ComputeDeliveryEffectiveContributionMargin)
/// -- tat ca ngoai pham vi "post 1 don" cua nhiem vu nay.</para>
///
/// <para><b>[GIA DINH/THIET KE MOI -- idempotency THAT nam o tang Postgres, KHONG o LedgerSystem]</b>:
/// LedgerSystem van KHONG tu kiem tra "orderId nay da post chua" trong-RAM (giu nguyen hanh vi cu,
/// xem <c>LedgerSystemIdempotencyTests.PostFnbSale_CalledTwiceWithSameOrderId_PostsDuplicateLedgerEntries_BUG001</c>
/// -- test nay VAN con dung y nguyen voi 1 fake <see cref="ILedgerStore"/> khong tu enforce UNIQUE).
/// Bao ve idempotency THAT nam o <see cref="ILedgerStore"/> thuc (<c>PostgresLedgerStore</c>): moi
/// but toan tao ra 1 <see cref="LedgerEvent.IdempotencyKey"/> dang <c>"{orderId}:{Sale|Cogs|Packaging}"</c>
/// (CO Y khong nhung tick vao key -- khac convention vi du trong migration 0002 -- de 1 doi don hang
/// goi lai o tick KHAC trong CUNG ngay game van bi UNIQUE (company_id, day_index, idempotency_key)
/// chan dung, khong chi khi trung ca tick). Khi goi lai cung orderId, lan ghi dau tien (but toan
/// "Sale") se bi Postgres chan boi UNIQUE (SqlState 23505) NGAY LAP TUC -- exception noi thang len
/// tu <see cref="ILedgerStore.AppendAsync"/>, KHONG bi nuot o day (yeu cau ban giao), nen cac but
/// toan sau ("Cogs"/"Packaging") cua lan goi lai KHONG BAO GIO duoc thu ghi.</para>
/// </summary>
public sealed class LedgerSystem
{
    private readonly List<JournalEntry> _entries = [];
    private readonly MarginBasedCalculator _marginCalculator;
    private readonly ILedgerStore _store;
    private readonly int _companyId;
    private long _nextEntryId = 1;

    public LedgerSystem(MarginBasedCalculator marginCalculator, ILedgerStore store, int companyId)
    {
        _marginCalculator = marginCalculator ?? throw new ArgumentNullException(nameof(marginCalculator));
        _store = store ?? throw new ArgumentNullException(nameof(store));
        _companyId = companyId;
    }

    /// <summary>Toan bo but toan da ghi THANH CONG (persist thanh cong qua <see cref="ILedgerStore"/>),
    /// theo DUNG thu tu ghi (append-only, Sec 5.3 "event sourcing cho Ledger"). Mot but toan that
    /// bai luc persist (DB tu choi) se KHONG xuat hien o day, dung "khong de trang thai trong-RAM
    /// vuot truoc trang thai da ghi duoc o DB" (xem <see cref="PostFnbSale"/>: chi them sau khi CA LO ghi thanh cong).</summary>
    public IReadOnlyList<JournalEntry> Entries => _entries;

    /// <summary>[MOI -- fix BUG-003] CompanyId THAT cua "so sach" ma instance nay dai dien (duoc gan
    /// 1 lan duy nhat o constructor, KHONG BAO GIO doi) -- expose public de caller (vi du
    /// <see cref="Application.Simulation.SimulationKernel.FlushLedgerOutboxAsync"/>) doi chieu voi
    /// <see cref="Domain.Simulation.PendingFnbSale.CompanyId"/> cua tung item TRUOC khi goi
    /// <see cref="PostFnbSale"/>, tranh ghi nham but toan cua 1 company vao so sach cua company
    /// khac (xem XML doc <see cref="Application.Simulation.SimulationKernel.FlushLedgerOutboxAsync"/>).</summary>
    public int CompanyId => _companyId;

    /// <summary>
    /// Ghi so 1 don ban F&amp;B theo kenh (DineIn/Takeaway/Delivery) -- vua tao <see cref="JournalEntry"/>
    /// trong-RAM (bat bien double-entry duoc constructor cua JournalEntry tu enforce), vua PERSIST
    /// THAT qua <see cref="ILedgerStore"/> (Postgres thuc qua <c>PostgresLedgerStore</c>, hoac fake
    /// trong-RAM trong unit test). Tra ve danh sach JournalEntry DA PERSIST THANH CONG (2-3 but toan,
    /// xem than ham). Nem <see cref="LedgerViolationException"/> NGAY TU DAU (TRUOC khi ghi bat ky
    /// dong nao) neu CM suy ra tu cac so hang trung gian lech CM cua <see cref="MarginBasedCalculator"/>
    /// (bao ve dong tien duy nhat, xem XML doc cua class). Nem lai (khong nuot) bat ky exception nao
    /// tu <see cref="ILedgerStore.AppendAsync"/> (vi du FK/CHECK/UNIQUE violation o DB).
    /// </summary>
    public async Task<IReadOnlyList<JournalEntry>> PostFnbSale(
        int tick, string orderId, OrderChannel channel, ChannelCmInputs inputs, CancellationToken ct = default)
    {
        var currency = inputs.Price.Currency;
        bool isDelivery = channel == OrderChannel.Delivery;

        Money packaging = channel switch
        {
            OrderChannel.DineIn => inputs.PackagingCostDineIn,
            OrderChannel.Takeaway => inputs.PackagingCostTakeaway,
            OrderChannel.Delivery => inputs.PackagingCostDelivery,
            _ => throw new ArgumentOutOfRangeException(nameof(channel), channel, "OrderChannel khong hop le"),
        };

        // Cac so hang trung gian -- dung CHINH XAC cung Rate.ApplyTo(..., HalfAwayFromZero) ma
        // MarginBasedCalculator dung noi bo (xem XML doc cua class ve ly do day KHONG phai "viet
        // lai cong thuc").
        Money commission = isDelivery
            ? inputs.PlatformCommissionRate.ApplyTo(inputs.Price, Rounding.HalfAwayFromZero)
            : Money.Zero(currency);

        Money cashlessPortion = inputs.CashlessShareRate.ApplyTo(inputs.Price, Rounding.HalfAwayFromZero);
        Money paymentFee = inputs.PaymentFeeRate.ApplyTo(cashlessPortion, Rounding.HalfAwayFromZero);

        Money waste = inputs.WasteRate.ApplyTo(inputs.IngredientCost, Rounding.HalfAwayFromZero);

        Money shipMerchant = isDelivery
            ? inputs.MerchantShipShareRate.ApplyTo(inputs.ShippingFeePerOrder, Rounding.HalfAwayFromZero)
            : Money.Zero(currency);

        Money bonus = inputs.OrderBonus;

        Money netReceivable = inputs.Price - bonus - commission - paymentFee - shipMerchant;

        var revenueAccount = channel switch
        {
            OrderChannel.DineIn => AccountCode.RevenueDineIn,
            OrderChannel.Takeaway => AccountCode.RevenueTakeaway,
            OrderChannel.Delivery => AccountCode.RevenueAppDelivery,
            _ => throw new ArgumentOutOfRangeException(nameof(channel), channel, "OrderChannel khong hop le"),
        };
        var receivableAccount = isDelivery ? AccountCode.ArAppDelivery : AccountCode.Cash;

        // --- Guard doi chieu CM: kiem TRUOC KHI ghi bat ky dong nao xuong DB (xem XML doc class ve
        // ly do doi thu tu so voi luot truoc -- tang 1 Postgres la append-only, khong sua duoc sau
        // khi ghi). CHI doc bien cuc bo, KHONG doc lai tu _entries -- giong HOAN TOAN cong thuc cu. ---
        Money ledgerDerivedCm = inputs.Price - bonus - commission - paymentFee - shipMerchant
                                 - inputs.IngredientCost - waste - packaging;
        Money calculatorCm = _marginCalculator.ComputeContributionMargin(inputs, channel);
        if (ledgerDerivedCm != calculatorCm)
        {
            throw new LedgerViolationException(
                $"CM tu ledger ({ledgerDerivedCm}) lech CM tu MarginBasedCalculator ({calculatorCm}) " +
                $"cho don #{orderId} tick {tick}, kenh {channel}. Hai noi tinh CM da lech nhau -- " +
                "kiem tra lai cong thuc o MarginBasedCalculator va breakdown o LedgerSystem, " +
                "KHONG duoc bo qua canh bao nay.");
        }

        // --- But toan 1: Doanh thu + Phi nen tang (+ bonus/phi quet the/ship, de can bang) ---
        var saleLines = new List<JournalLine> { JournalLine.Dr(receivableAccount, netReceivable) };
        if (!bonus.IsZero) saleLines.Add(JournalLine.Dr(AccountCode.SalesDiscount, bonus));
        if (!commission.IsZero) saleLines.Add(JournalLine.Dr(AccountCode.ChannelCommission, commission));
        if (!paymentFee.IsZero) saleLines.Add(JournalLine.Dr(AccountCode.PaymentProcessingFee, paymentFee));
        if (!shipMerchant.IsZero) saleLines.Add(JournalLine.Dr(AccountCode.ShippingExpenseMerchant, shipMerchant));
        saleLines.Add(JournalLine.Cr(revenueAccount, inputs.Price));

        // [VS1.6B, BUG-026] Dung DU 2-3 but toan cua don TRUOC, roi ghi 1 LO NGUYEN TU (ILedgerStore.AppendBatchAsync):
        // mat ket noi/loi DB giua chung => khong but toan nao cua don duoc ghi => phat lai (flush lai) ghi du ca don.
        // Phat lai don DA ghi du => 23505 o but toan dau, ca lo rollback => van 0 but toan them (DEC-095 giu nguyen).
        var batch = new List<LedgerAppend>(3)
        {
            Build(tick, orderId, "Sale", "FnbSaleRevenue", $"Ban don #{orderId} kenh {channel}", saleLines),
        };

        // --- But toan 2: Gia von (+ hao hut, cung xuat kho nguyen lieu) ---
        var cogsLines = new List<JournalLine> { JournalLine.Dr(AccountCode.Cogs, inputs.IngredientCost) };
        if (!waste.IsZero) cogsLines.Add(JournalLine.Dr(AccountCode.SpoilageExpense, waste));
        cogsLines.Add(JournalLine.Cr(AccountCode.InventoryRaw, inputs.IngredientCost + waste));
        batch.Add(Build(tick, orderId, "Cogs", "FnbSaleCogs", $"Gia von don #{orderId}", cogsLines));

        // --- But toan 3 (tuy chon): Bao bi -- chi ghi neu kenh nay co chi phi bao bi > 0 ---
        if (!packaging.IsZero)
        {
            batch.Add(Build(tick, orderId, "Packaging", "FnbSalePackaging", $"Bao bi don #{orderId}",
                [
                    JournalLine.Dr(AccountCode.PackagingExpense, packaging),
                    JournalLine.Cr(AccountCode.InventoryPackaging, packaging),
                ]));
        }

        await _store.AppendBatchAsync(batch, ct).ConfigureAwait(false);
        // CHI them vao _entries SAU KHI ca lo ghi thanh cong (trang thai trong-RAM khong vuot truoc DB)
        var postedEntries = new List<JournalEntry>(batch.Count);
        foreach (var b in batch) { _entries.Add(b.Entry); postedEntries.Add(b.Entry); }
        return postedEntries;
    }

    /// <summary>Tao 1 cap (event, entry) -- bat bien double-entry duoc constructor <see cref="JournalEntry"/> enforce NGAY, truoc bat ky IO.
    /// [THIET KE] Idempotency key <c>"{orderId}:{kind}"</c> KHONG nhung tick (khac vi du convention trong migration 0002): chan ca retry o 1 tick KHAC trong CUNG ngay game.
    /// KHONG bat/nuot exception tu store (yeu cau ban giao "khong am tham nuot loi").</summary>
    private LedgerAppend Build(int tick, string orderId, string eventKind, string eventType, string memo, IReadOnlyList<JournalLine> lines)
    {
        var entry = new JournalEntry(_nextEntryId++, tick, memo, lines);
        int dayIndex = checked((int)GameCalendar.DayIndex(tick));
        string idempotencyKey = $"{orderId}:{eventKind}";
        string payloadJson = JsonSerializer.Serialize(new { orderId, eventKind, tick });
        return new LedgerAppend(new LedgerEvent(_companyId, tick, dayIndex, eventType, payloadJson, idempotencyKey), entry);
    }


    /// <summary>Tong Debit - Tong Credit cua 1 tai khoan tren TOAN BO entries DA PERSIST THANH CONG
    /// tu truoc den nay -- dung de Tester doi chieu tay (vi du NetDebitMovement(Cogs) phai bang tong
    /// IngredientCost cua moi don da post).</summary>
    public Money NetDebitMovement(AccountCode account, CurrencyCode currency)
    {
        Money total = Money.Zero(currency);
        foreach (var entry in _entries)
            foreach (var line in entry.Lines)
                if (line.Account == account)
                    total += line.Debit - line.Credit;
        return total;
    }
}
