using CapitalPulse.Sim.Application.Ledger;
using CapitalPulse.Sim.Domain.Economics;
using CapitalPulse.Sim.Domain.Ledger;
using CapitalPulse.Sim.Domain.Ordering;
using CapitalPulse.Sim.Domain.Primitives;
using CapitalPulse.Sim.Tests.Domain.Economics;

namespace CapitalPulse.Sim.Tests.Application.Ledger;

/// <summary>
/// Doi chieu LedgerSystem.PostFnbSale voi chinh vi du Lau/An vat da dung trong
/// MarginBasedCalculatorTests (01_economic_model_spec.md Sec 17.3) -- tai dung HELPER input (khong
/// chep lai so) de dam bao 2 bo test LUON dung chung 1 nguon du lieu, tranh truong hop 1 noi sua so
/// ma noi kia khong theo.
///
/// Muc tieu kiem chung theo yeu cau ban giao:
///  1. Sum(Debit) == Sum(Credit) cho MOI JournalEntry da post (bat bien double-entry, Sec 6.4).
///  2. CM suy ra tu cac dong ledger (Doanh thu - Gia von - Phi nen tang - Bao bi+Ship - Phi quet
///     the - Hao hut - Bonus) phai KHOP TUYET DOI voi MarginBasedCalculator.ComputeContributionMargin
///     -- day chinh la bao ve "khong co 2 noi tinh CM khac nhau" (xem XML doc LedgerSystem).
/// </summary>
public class LedgerSystemTests
{
    private readonly MarginBasedCalculator _calculator = new();
    private readonly LedgerSystem _sut;

    public LedgerSystemTests()
    {
        _sut = new LedgerSystem(_calculator, new InMemoryLedgerStore(), companyId: 1);
    }

    [Fact]
    public async Task PostFnbSale_HotPot_DineIn_AllEntriesAreBalanced()
    {
        var entries = await _sut.PostFnbSale(tick: 100, orderId: "HP-001", OrderChannel.DineIn, MarginBasedCalculatorTests.HotPotInputs());

        Assert.NotEmpty(entries);
        foreach (var entry in entries)
            Assert.Equal(entry.TotalDebit, entry.TotalCredit); // V-05: Sum Dr = Sum Cr, tung but toan
    }

    [Fact]
    public async Task PostFnbSale_HotPot_DineIn_LedgerDerivedCm_MatchesMarginBasedCalculator()
    {
        var inputs = MarginBasedCalculatorTests.HotPotInputs();
        await _sut.PostFnbSale(tick: 100, orderId: "HP-001", OrderChannel.DineIn, inputs);

        Money expectedCm = _calculator.ComputeContributionMargin(inputs, OrderChannel.DineIn);
        Money ledgerCm = ComputeLedgerDerivedCm(_sut, inputs.Price.Currency);

        // Tai lieu Sec 17.3.1: CM_dinein = 147.037,5d -> lam tron 147.037d (xem MarginBasedCalculatorTests).
        Assert.Equal(Money.Of(147_037, CurrencyCode.VND), expectedCm);
        Assert.Equal(expectedCm, ledgerCm);
    }

    [Fact]
    public async Task PostFnbSale_HotPot_Delivery_AllEntriesAreBalanced_AndCmMatches()
    {
        var inputs = MarginBasedCalculatorTests.HotPotInputs();
        var entries = await _sut.PostFnbSale(tick: 200, orderId: "HP-002", OrderChannel.Delivery, inputs);

        foreach (var entry in entries)
            Assert.Equal(entry.TotalDebit, entry.TotalCredit);

        Money expectedCm = _calculator.ComputeContributionMargin(inputs, OrderChannel.Delivery);
        Money ledgerCm = ComputeLedgerDerivedCm(_sut, inputs.Price.Currency);

        // Tai lieu Sec 17.3.1: CM_delivery = 51.537,5d -> lam tron 51.537d.
        Assert.Equal(Money.Of(51_537, CurrencyCode.VND), expectedCm);
        Assert.Equal(expectedCm, ledgerCm);

        // Kenh Delivery phai dung ArAppDelivery (phai thu), KHONG dung Cash truc tiep.
        Assert.Contains(entries[0].Lines, l => l.Account == AccountCode.ArAppDelivery && !l.Debit.IsZero);
        Assert.Contains(entries[0].Lines, l => l.Account == AccountCode.ChannelCommission && !l.Debit.IsZero);
    }

    [Fact]
    public async Task PostFnbSale_StreetSnack_DineIn_AllEntriesAreBalanced_AndCmMatches()
    {
        var inputs = MarginBasedCalculatorTests.StreetSnackInputs();
        var entries = await _sut.PostFnbSale(tick: 300, orderId: "SS-001", OrderChannel.DineIn, inputs);

        foreach (var entry in entries)
            Assert.Equal(entry.TotalDebit, entry.TotalCredit);

        Money expectedCm = _calculator.ComputeContributionMargin(inputs, OrderChannel.DineIn);
        Money ledgerCm = ComputeLedgerDerivedCm(_sut, inputs.Price.Currency);

        // Tai lieu Sec 17.3.2: CM_dinein = 21.703,5d -> lam tron 21.704d.
        Assert.Equal(Money.Of(21_704, CurrencyCode.VND), expectedCm);
        Assert.Equal(expectedCm, ledgerCm);

        // DineIn khong co bao bi (PackagingCostDineIn=0) -> KHONG duoc tao but toan bao bi rieng.
        Assert.Equal(2, entries.Count);
    }

    [Fact]
    public async Task PostFnbSale_StreetSnack_Delivery_AllEntriesAreBalanced_AndCmMatches()
    {
        var inputs = MarginBasedCalculatorTests.StreetSnackInputs() with
        {
            Price = Money.Of(70_000, CurrencyCode.VND),
            IngredientCost = Money.Of(24_500, CurrencyCode.VND),
        };
        var entries = await _sut.PostFnbSale(tick: 400, orderId: "SS-002", OrderChannel.Delivery, inputs);

        foreach (var entry in entries)
            Assert.Equal(entry.TotalDebit, entry.TotalCredit);

        Money expectedCm = _calculator.ComputeContributionMargin(inputs, OrderChannel.Delivery);
        Money ledgerCm = ComputeLedgerDerivedCm(_sut, inputs.Price.Currency);

        // Tai lieu Sec 17.3.2: CM_delivery = 9.307d -> lam tron tung so hang doc lap cho 9.306d
        // (xem MarginBasedCalculatorTests.StreetSnack_Delivery_ContributionMargin_MatchesSection17_3_2).
        Assert.Equal(Money.Of(9_306, CurrencyCode.VND), expectedCm);
        Assert.Equal(expectedCm, ledgerCm);

        // Delivery CO bao bi (8.000d) -> PHAI co but toan bao bi rieng (3 but toan: ban, gia von, bao bi).
        Assert.Equal(3, entries.Count);
    }

    [Fact]
    public async Task PostFnbSale_MultipleOrders_NetDebitMovement_OnCogs_EqualsSumOfIngredientCosts()
    {
        var hotPot = MarginBasedCalculatorTests.HotPotInputs();
        var snack = MarginBasedCalculatorTests.StreetSnackInputs();

        await _sut.PostFnbSale(tick: 10, orderId: "A", OrderChannel.DineIn, hotPot);
        await _sut.PostFnbSale(tick: 20, orderId: "B", OrderChannel.DineIn, snack);

        Money expectedCogs = hotPot.IngredientCost + snack.IngredientCost; // 95.000 + 12.250 = 107.250
        Money actualCogs = _sut.NetDebitMovement(AccountCode.Cogs, CurrencyCode.VND);

        Assert.Equal(expectedCogs, actualCogs);
    }

    [Fact]
    public async Task PostFnbSale_InvalidChannel_Throws()
    {
        var inputs = MarginBasedCalculatorTests.HotPotInputs();
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            _sut.PostFnbSale(tick: 1, orderId: "X", (OrderChannel)99, inputs));
    }

    /// <summary>Tinh lai CM THEO DUNG DINH NGHIA cua double-entry: Doanh thu (Credit) - tong cac
    /// dong Chi phi/Phi/Giam gia (Debit) lien quan truc tiep CM, tren TOAN BO entries hien co trong
    /// ledger (dung cho test don le, ledger dang trong, chi co 1 don vua post).</summary>
    private static Money ComputeLedgerDerivedCm(LedgerSystem ledger, CurrencyCode currency)
    {
        Money revenue = Money.Zero(currency);
        Money expense = Money.Zero(currency);

        foreach (var entry in ledger.Entries)
        {
            foreach (var line in entry.Lines)
            {
                switch (line.Account)
                {
                    case AccountCode.RevenueDineIn:
                    case AccountCode.RevenueTakeaway:
                    case AccountCode.RevenueAppDelivery:
                        revenue += line.Credit;
                        break;
                    case AccountCode.Cogs:
                    case AccountCode.PackagingExpense:
                    case AccountCode.SpoilageExpense:
                    case AccountCode.ChannelCommission:
                    case AccountCode.PaymentProcessingFee:
                    case AccountCode.ShippingExpenseMerchant:
                    case AccountCode.SalesDiscount:
                        expense += line.Debit;
                        break;
                }
            }
        }

        return revenue - expense;
    }
}
