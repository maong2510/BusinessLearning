using CapitalPulse.Sim.Domain.Primitives;

namespace CapitalPulse.Sim.Domain.Ledger;

/// <summary>
/// But toan hoan chinh, BAT BIEN sau khi tao (04_technical_architecture_spec.md Sec 6.2/6.4).
///
/// [DDD, Sec 19 DEC-092] JournalEntry la AGGREGATE ROOT cua bounded context "Ledger &amp; Accounting"
/// -- hoan toan DOC LAP voi aggregate Company cua bounded context "Company Operations". Hai
/// context nay giao tiep qua Domain Event (vi du JournalPosted), KHONG tham chieu truc tiep nguoc
/// lai nhau (Company khong giu danh sach JournalEntry cua minh, JournalEntry khong giu tham chieu
/// toi Company object -- chi giu id/chieu du lieu can thiet qua CostCenter/memo o ban day du).
///
/// L1 trong 5 lop phong thu Sec 6.4: constructor nem <see cref="LedgerViolationException"/> NGAY
/// LAP TUC neu Sum(Debit) != Sum(Credit), co dong am, mot dong ghi ca 2 ben, but toan it hon 2
/// dong, hoac but toan tong gia tri 0 -- KHONG CO DUONG NAO tao duoc entry lech. Kiem tra dong
/// tien cung dong tien duoc Money.operator+ tu dong enforce (nem MoneyCurrencyMismatchException
/// neu line nao khac Currency voi cac line truoc).
/// </summary>
public sealed class JournalEntry
{
    public long EntryId { get; }
    public int Tick { get; }
    public string Memo { get; }
    public IReadOnlyList<JournalLine> Lines { get; }
    public Money TotalDebit { get; }
    public Money TotalCredit { get; }

    public JournalEntry(long entryId, int tick, string memo, IReadOnlyList<JournalLine> lines)
    {
        if (lines is null || lines.Count < 2)
            throw new LedgerViolationException($"But toan #{entryId} tai tick {tick} phai co it nhat 2 dong.");

        var currency = lines[0].Debit.Currency;
        var dr = Money.Zero(currency);
        var cr = Money.Zero(currency);

        foreach (var line in lines)
        {
            if (line.Debit.IsNegative || line.Credit.IsNegative)
                throw new LedgerViolationException(
                    $"But toan #{entryId} tai tick {tick}: khong duoc ghi so am (tai khoan {line.Account}). " +
                    "Dao chieu but toan thay vi ghi am.");

            if (!line.Debit.IsZero && !line.Credit.IsZero)
                throw new LedgerViolationException(
                    $"But toan #{entryId} tai tick {tick}: dong tai khoan {line.Account} ghi ca 2 ben " +
                    "(Debit va Credit deu khac 0) -- mot dong chi duoc ghi mot ben.");

            dr += line.Debit;
            cr += line.Credit;
        }

        if (dr != cr)
            throw new LedgerViolationException(
                $"Lech but toan #{entryId} tai tick {tick}: No={dr} Co={cr} Lech={dr - cr}. Memo='{memo}'.");

        if (dr.IsZero)
            throw new LedgerViolationException($"But toan #{entryId} tai tick {tick} co tong gia tri 0, khong duoc ghi.");

        EntryId = entryId;
        Tick = tick;
        Memo = memo;
        Lines = lines is JournalLine[] array ? array : [.. lines];
        TotalDebit = dr;
        TotalCredit = cr;
    }
}
