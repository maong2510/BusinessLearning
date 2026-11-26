using CapitalPulse.Sim.Domain.Primitives;

namespace CapitalPulse.Sim.Domain.Ledger;

/// <summary>
/// Mot dong but toan (04_technical_architecture_spec.md Sec 6.2). Chi mot ben (Debit XOR Credit)
/// co gia tri khac 0 -- enforce o <see cref="JournalEntry"/> constructor, khong o day (JournalLine
/// ban than la mot Value Object thuan, khong tu validate bat bien cross-cutting cua ca but toan).
///
/// [Pham vi lan nay] KHONG co truong CostCenter/Dimension (store/channel/menuItem) nhu ban day du
/// cua spec -- bao cao theo chieu (store/channel) thuoc KpiEngineSystem, ngoai pham vi nhiem vu nay
/// (chi can "Post 1 don ban F&amp;B theo kenh" + kiem bat bien double-entry).
/// </summary>
public readonly record struct JournalLine(AccountCode Account, Money Debit, Money Credit)
{
    public static JournalLine Dr(AccountCode account, Money amount) => new(account, amount, Money.Zero(amount.Currency));

    public static JournalLine Cr(AccountCode account, Money amount) => new(account, Money.Zero(amount.Currency), amount);
}
