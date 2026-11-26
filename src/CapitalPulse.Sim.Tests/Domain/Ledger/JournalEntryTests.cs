using CapitalPulse.Sim.Domain.Ledger;
using CapitalPulse.Sim.Domain.Primitives;

namespace CapitalPulse.Sim.Tests.Domain.Ledger;

/// <summary>
/// QA — test bien/loi cho <see cref="JournalEntry"/> CHUA co trong goi ban giao Tech Lead
/// (LedgerSystemTests chi test duong happy-path qua PostFnbSale, luon tao but toan can bang).
/// Muc tieu: ep thang bat bien "Sum(Debit) == Sum(Credit)" va cac rao L1 khac phai THAT SU chan
/// duoc, khong am tham post sai (04_technical_architecture_spec.md Sec 6.4).
/// </summary>
public class JournalEntryTests
{
    private static JournalLine Dr(AccountCode a, long amount) => JournalLine.Dr(a, Money.Of(amount, CurrencyCode.VND));
    private static JournalLine Cr(AccountCode a, long amount) => JournalLine.Cr(a, Money.Of(amount, CurrencyCode.VND));

    [Fact]
    public void Constructor_SumDebitNotEqualSumCredit_ThrowsLedgerViolationException()
    {
        // Co tinh lam lech: Dr 100.000 nhung Cr chi 90.000 -- PHAI bi chan tai constructor, khong
        // duoc phep ton tai du 1 tick (R Sec 6.4 "L1 -- Constructor").
        var lines = new List<JournalLine>
        {
            Dr(AccountCode.Cash, 100_000),
            Cr(AccountCode.RevenueDineIn, 90_000),
        };

        var ex = Assert.Throws<LedgerViolationException>(() => new JournalEntry(1, tick: 1, memo: "test lech", lines));
        Assert.Contains("Lech but toan", ex.Message);
    }

    [Fact]
    public void Constructor_SingleLine_ThrowsBecauseLessThanTwoLines()
    {
        var lines = new List<JournalLine> { Dr(AccountCode.Cash, 100_000) };

        Assert.Throws<LedgerViolationException>(() => new JournalEntry(1, tick: 1, memo: "test 1 dong", lines));
    }

    [Fact]
    public void Constructor_LineWithBothDebitAndCreditNonZero_Throws()
    {
        // Mot dong KHONG duoc ghi ca 2 ben -- co tinh tao 1 JournalLine vi pham truc tiep (bo qua
        // factory Dr/Cr) de kiem tra rao L1 co that su chan truong hop nay.
        var badLine = new JournalLine(AccountCode.Cash, Money.Of(50_000, CurrencyCode.VND), Money.Of(50_000, CurrencyCode.VND));
        var lines = new List<JournalLine> { badLine, Cr(AccountCode.RevenueDineIn, 50_000) };

        Assert.Throws<LedgerViolationException>(() => new JournalEntry(1, tick: 1, memo: "test ca 2 ben", lines));
    }

    [Fact]
    public void Constructor_NegativeAmount_Throws()
    {
        var badLine = new JournalLine(AccountCode.Cash, Money.Of(-10_000, CurrencyCode.VND), Money.Zero(CurrencyCode.VND));
        var lines = new List<JournalLine> { badLine, Cr(AccountCode.RevenueDineIn, 10_000) };

        Assert.Throws<LedgerViolationException>(() => new JournalEntry(1, tick: 1, memo: "test am", lines));
    }

    [Fact]
    public void Constructor_AllLinesZero_Throws()
    {
        var lines = new List<JournalLine> { Dr(AccountCode.Cash, 0), Cr(AccountCode.RevenueDineIn, 0) };

        Assert.Throws<LedgerViolationException>(() => new JournalEntry(1, tick: 1, memo: "test 0", lines));
    }

    /// <summary>
    /// [GHI NHAN QUAN TRONG — KHONG PHAI BUG] 2 JournalLine khac CurrencyCode trong CUNG 1
    /// JournalEntry PHAI bi chan (dung DEC-022/023, Money chi +/- cung currency). Tuy nhien co che
    /// chan la <see cref="MoneyCurrencyMismatchException"/> tu phep toan Money.operator+ BEN TRONG
    /// constructor JournalEntry, KHONG PHAI <see cref="LedgerViolationException"/> nhu cac vi pham
    /// double-entry khac o tren. Day la nuance can luu y cho Tester/Caller: bat ca 2 loai exception
    /// neu muon "khong de JournalEntry nao sai thoat" (xem XML doc JournalEntry dong 17-18 da ghi
    /// ro dieu nay, nhung chua co test xac nhan truoc khi QA them).
    /// </summary>
    [Fact]
    public void Constructor_MixedCurrencyLines_ThrowsMoneyCurrencyMismatchException_NotLedgerViolationException()
    {
        var lines = new List<JournalLine>
        {
            JournalLine.Dr(AccountCode.Cash, Money.Of(100_000, CurrencyCode.VND)),
            JournalLine.Cr(AccountCode.RevenueDineIn, Money.Of(100_000, CurrencyCode.USD)),
        };

        var ex = Assert.Throws<MoneyCurrencyMismatchException>(
            () => new JournalEntry(1, tick: 1, memo: "test khac tien te", lines));

        // Xac nhan RO: day KHONG phai LedgerViolationException -- caller chi bat
        // LedgerViolationException se bi lot qua loai exception nay.
        Assert.IsNotType<LedgerViolationException>(ex);
    }

    [Fact]
    public void Constructor_BalancedTwoLines_DoesNotThrow_AndTotalsMatch()
    {
        var lines = new List<JournalLine> { Dr(AccountCode.Cash, 100_000), Cr(AccountCode.RevenueDineIn, 100_000) };

        var entry = new JournalEntry(1, tick: 1, memo: "ok", lines);

        Assert.Equal(Money.Of(100_000, CurrencyCode.VND), entry.TotalDebit);
        Assert.Equal(entry.TotalDebit, entry.TotalCredit);
    }
}
