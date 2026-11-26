using CapitalPulse.Sim.Domain.Simulation;

namespace CapitalPulse.Sim.Application.Simulation;

/// <summary>
/// Ket qua cua 1 lan goi <see cref="SimulationKernel.FlushLedgerOutboxAsync"/> -- tap hop cac
/// <see cref="PendingFnbSale"/> da post THANH CONG va cac item LOI (xem <see cref="LedgerOutboxFlushFailure"/>).
///
/// <para><b>Chinh sach loi da chon -- "skip-and-collect" (KHONG fail-fast)</b>: 1 item loi (vi du
/// <c>orderId</c> trung, bi tang luu tru chan boi UNIQUE idempotency_key, DEC-095/BR-045) KHONG duoc
/// de lam tac nghen cac item KHAC trong CUNG lan flush -- moi item deu la 1 "y dinh ghi ledger" DOC
/// LAP (cho 1 don hang khac nhau), loi cua item nay KHONG co quan he nhan qua voi item khac. Day
/// giong pattern "dead-letter" chuan cua outbox/event-sourcing: tiep tuc xu ly phan con lai, tra loi
/// VE cho caller (KHONG am tham nuot) de SimHost/giam sat quyet dinh buoc tiep theo (retry/alert/ghi
/// log). Phuong an B (fail-fast, dung NGAY khi gap item loi dau tien, giu nguyen cac item con lai
/// trong outbox de retry CA LOAT lan sau) DA XEM XET nhung KHONG chon vi: 1 don hang loi (vi du do
/// idempotency key trung vi client retry) khong co ly do nghiep vu nao de chan cac don hang KHAC
/// (hoan toan doc lap) khong duoc ghi so -- fail-fast se lam "tac nghen domino" toan outbox chi vi 1
/// item loi, dung chinh van de yeu cau nhiem vu can tranh.</para>
/// </summary>
public sealed record LedgerOutboxFlushResult(
    IReadOnlyList<PendingFnbSale> Succeeded,
    IReadOnlyList<LedgerOutboxFlushFailure> Failed);

/// <summary>1 item trong outbox da flush THAT BAI khi goi <c>LedgerSystem.PostFnbSale</c> -- giu lai
/// nguyen <see cref="Sale"/> (de SimHost/Tester biet DUNG don nao loi) va <see cref="Error"/> (nguyen
/// ven exception goc, KHONG bi bao boc lai -- vi du <c>Npgsql.PostgresException</c> SqlState 23505
/// khi trung idempotency_key, hoac <c>LedgerViolationException</c> neu CM lech).</summary>
public sealed record LedgerOutboxFlushFailure(PendingFnbSale Sale, Exception Error);
