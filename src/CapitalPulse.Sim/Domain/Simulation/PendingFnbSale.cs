using CapitalPulse.Sim.Domain.Economics;
using CapitalPulse.Sim.Domain.Ordering;

namespace CapitalPulse.Sim.Domain.Simulation;

/// <summary>
/// Value Object THUAN DU LIEU (Domain/Simulation) -- dai dien "y dinh ghi ledger cho 1 don ban F&amp;B"
/// ma 1 <see cref="ISimSystem"/> dong bo (vi du 1 OrderSystem/FnbCloseSystem tuong lai, CHUA code o
/// lan nay) phat sinh BEN TRONG <see cref="Application.Simulation.SimulationKernel.AdvanceTick"/> khi
/// "chot" 1 don trong tick do -- CHUA duoc persist.
///
/// <para><b>Ly do kieu nay nam o Domain (khong phai Application)</b>: no KHONG dieu phoi port/repo
/// nao (zero dependency ngoai 2 Domain type khac -- <see cref="OrderChannel"/>/<see cref="ChannelCmInputs"/>),
/// chi la 1 record du lieu thuan tuy, giong cach <see cref="WorldState"/> la Domain du la struct
/// mutable co chu dich. Xem "Outbox Pattern" o src/README.md ve ly do phai tach kieu nay rieng voi
/// viec thuc su GOI <c>Application.Ledger.LedgerSystem.PostFnbSale</c> (async, co I/O thuc) -- neu
/// goi truc tiep PostFnbSale BEN TRONG AdvanceTick se vi pham Sec 3.2 "Bon luat tuyet doi cua vong
/// lap tick" (khong async/I/O trong AdvanceTick, D-06 determinism).</para>
///
/// <para><see cref="CompanyId"/> duoc nhung THANG vao day (khac <see cref="Domain.Ledger.JournalEntry"/>
/// CO Y khong co CompanyId, DEC-092) vi <see cref="PendingFnbSale"/> KHONG phai Aggregate Root cua
/// Bounded Context "Ledger &amp; Accounting" -- no la du lieu trung gian O TANG Simulation Core, noi
/// 1 <see cref="Application.Simulation.SimulationKernel"/>/outbox CO THE phuc vu NHIEU company trong
/// cung 1 shard (rui ro #4 cua LedgerSystem trong README van con -- 1 LedgerSystem instance = 1
/// company, nen caller cua <see cref="Application.Simulation.SimulationKernel.FlushLedgerOutboxAsync"/>
/// phai tu dam bao dung LedgerSystem instance khop voi CompanyId cua tung PendingFnbSale, xem XML doc
/// phuong thuc do).</para>
/// </summary>
public sealed record PendingFnbSale(
    int CompanyId,
    long Tick,
    string OrderId,
    OrderChannel Channel,
    ChannelCmInputs Inputs);
