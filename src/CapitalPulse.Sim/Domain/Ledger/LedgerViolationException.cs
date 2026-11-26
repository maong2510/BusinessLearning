namespace CapitalPulse.Sim.Domain.Ledger;

/// <summary>
/// Nem khi mot but toan vi pham bat bien double-entry (04_technical_architecture_spec.md Sec 6.2/
/// 6.4): Sum(Debit) != Sum(Credit), dong am, mot dong ghi ca 2 ben, but toan it hon 2 dong, hoac but
/// toan tong gia tri 0. Day la "L1 -- Constructor" trong 5 lop phong thu cua Sec 6.4 -- hang rao
/// GAN NHAT voi noi loi phat sinh, nem NGAY tai thoi diem tao JournalEntry, khong cho phep but toan
/// lech ton tai du chi 1 tick.
/// </summary>
public sealed class LedgerViolationException : InvalidOperationException
{
    public LedgerViolationException(string message) : base(message)
    {
    }
}
