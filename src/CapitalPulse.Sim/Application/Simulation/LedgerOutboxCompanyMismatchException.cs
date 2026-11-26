using CapitalPulse.Sim.Application.Ledger;
using CapitalPulse.Sim.Domain.Simulation;

namespace CapitalPulse.Sim.Application.Simulation;

/// <summary>
/// [MOI -- fix BUG-003] Nem ra boi <see cref="SimulationKernel.FlushLedgerOutboxAsync"/> khi 1
/// <see cref="PendingFnbSale"/> lay ra tu outbox co <see cref="PendingFnbSale.CompanyId"/> KHAC
/// <see cref="LedgerSystem.CompanyId"/> cua <see cref="LedgerSystem"/> instance duoc truyen vao
/// Flush -- TUYET DOI khong duoc goi <see cref="LedgerSystem.PostFnbSale"/> trong truong hop nay
/// (tranh ghi nham but toan tai chinh cua 1 company vao so sach cua company khac, xem BUG-003 trong
/// <c>src/TEST_REPORT_M0_LEDGER_OUTBOX.md</c>). Giong moi exception nghiep vu khac, item nay se
/// duoc gom vao <see cref="LedgerOutboxFlushResult.Failed"/> theo dung chinh sach "skip-and-collect"
/// da chot (KHONG lam dung cac item khac trong batch).
/// </summary>
public sealed class LedgerOutboxCompanyMismatchException : Exception
{
    /// <summary>CompanyId THAT cua <see cref="PendingFnbSale"/> bi tu choi (y dinh ban dau).</summary>
    public int PendingSaleCompanyId { get; }

    /// <summary>CompanyId cua <see cref="LedgerSystem"/> instance duoc truyen vao Flush (so sach SE
    /// bi ghi nham vao neu KHONG co guard nay).</summary>
    public int LedgerSystemCompanyId { get; }

    /// <summary>OrderId cua item bi tu choi -- de Tester/SimHost de dang doi chieu dung don nao.</summary>
    public string OrderId { get; }

    public LedgerOutboxCompanyMismatchException(int pendingSaleCompanyId, int ledgerSystemCompanyId, string orderId)
        : base(
            $"PendingFnbSale don #{orderId} co CompanyId={pendingSaleCompanyId} KHONG khop voi " +
            $"LedgerSystem.CompanyId={ledgerSystemCompanyId} duoc truyen vao FlushLedgerOutboxAsync -- " +
            "TU CHOI post de tranh ghi nham but toan tai chinh vao so sach cua company khac (BUG-003). " +
            "Kiem tra lai dinh tuyen outbox->LedgerSystem (vi du caller dang dung sai instance " +
            "LedgerSystem cho shard/company nay, hoac outbox dang bi dung chung sai cach cho nhieu company).")
    {
        PendingSaleCompanyId = pendingSaleCompanyId;
        LedgerSystemCompanyId = ledgerSystemCompanyId;
        OrderId = orderId;
    }
}
