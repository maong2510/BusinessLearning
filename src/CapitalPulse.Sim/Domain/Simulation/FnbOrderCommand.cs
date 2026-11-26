using CapitalPulse.Sim.Domain.Economics;
using CapitalPulse.Sim.Domain.Ordering;

namespace CapitalPulse.Sim.Domain.Simulation;

/// <summary>
/// Value Object THUAN DU LIEU (Domain/Simulation) -- dai dien "lenh dat 1 don hang F&amp;B" ma mot
/// caller BEN NGOAI tick loop (SimHost/console/test) nap vao <see cref="FnbOrderQueue"/> TRUOC khi
/// goi <see cref="Application.Simulation.SimulationKernel.AdvanceTick"/>, de <see cref="FnbOrderSystem"/>
/// (chay BEN TRONG AdvanceTick) doc va chuyen thanh <see cref="PendingFnbSale"/>.
///
/// <para><b>Day la ban trien khai TOI THIEU, CHUYEN BIET cho 1 loai lenh duy nhat ("dat don F&amp;B")
/// cua khai niem "CommandQueue" day du o 04_technical_architecture_spec.md Sec 3.2</b> (ban day du
/// CHUA code, xem src/README.md "Chua code") -- KHONG phai mot command bus tong quat cho moi loai
/// lenh nguoi choi. Chon lam truoc pham vi hep nay vi day la nhu cau THAT cua nhiem vu ban giao lan
/// nay (demo console can 1 duong dua "lenh dat don" tu NGOAI tick loop vao trong, ma khong vi pham
/// "AdvanceTick khong I/O/khong doc input ngoai" -- doc <see cref="FnbOrderQueue"/> BEN TRONG
/// AdvanceTick la doc 1 cau truc du lieu trong-RAM da duoc nap san, khong phai doc I/O thuc).</para>
///
/// <para>KHONG mang theo <see cref="PendingFnbSale.Tick"/> rieng -- <see cref="FnbOrderSystem"/> tu
/// gan <c>ctx.Tick</c> CUA DUNG TICK ma lenh nay duoc rut ra va xu ly (khong phai tick luc Enqueue),
/// giu dung ngu nghia "lenh duoc xu ly tai tick nao thi ghi nhan tai tick do" -- deterministic, Sec
/// 3.4.3 D-06.</para>
/// </summary>
public sealed record FnbOrderCommand(
    int CompanyId,
    string OrderId,
    OrderChannel Channel,
    ChannelCmInputs Inputs);
