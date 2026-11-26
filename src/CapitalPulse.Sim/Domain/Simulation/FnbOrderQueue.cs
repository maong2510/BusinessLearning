namespace CapitalPulse.Sim.Domain.Simulation;

/// <summary>
/// Hang doi trong-RAM, THUAN DONG BO (khong I/O, khong async) -- noi caller BEN NGOAI tick loop
/// (SimHost/console/test) <see cref="Enqueue"/> cac <see cref="FnbOrderCommand"/> TRUOC khi goi
/// <see cref="Application.Simulation.SimulationKernel.AdvanceTick"/>, de <see cref="FnbOrderSystem"/>
/// (system BEN TRONG pipeline) <see cref="DrainAll"/> va chuyen thanh <see cref="PendingFnbSale"/> vao
/// <see cref="LedgerOutbox"/>. Cung mau thiet ke voi <see cref="LedgerOutbox"/> (xem XML doc class do
/// ve ly do dung <see cref="List{T}"/>, khong Dictionary/HashSet -- giu DETERMINISM D-06).
///
/// <para><b>Khac voi <see cref="LedgerOutbox"/> o CHIEU du lieu</b>: LedgerOutbox mang "y dinh ghi
/// ledger" TU BEN TRONG AdvanceTick RA NGOAI (de flush async sau), con FnbOrderQueue mang "lenh dat
/// don" TU BEN NGOAI AdvanceTick VAO TRONG (de <see cref="FnbOrderSystem"/> xu ly dong bo trong tick).
/// Ca hai deu la "mailbox" trong-RAM giu nguyen thu tu FIFO, chi khac huong di.</para>
///
/// <para><b>Vong doi instance</b>: giong <see cref="LedgerOutbox"/> -- caller phai tao 1 instance DUY
/// NHAT roi truyen CUNG instance do vao CA HAI noi: (a) nguoi goi <see cref="Enqueue"/> tu ben ngoai
/// (console/test) va (b) constructor cua <see cref="FnbOrderSystem"/> trong pipeline.</para>
/// </summary>
public sealed class FnbOrderQueue
{
    private readonly List<FnbOrderCommand> _pending = [];

    /// <summary>
    /// Goi TU BEN NGOAI tick loop (truoc khi goi AdvanceTick cua tick se xu ly lenh nay) -- KHONG
    /// kiem tra trung lap/idempotency o day (trach nhiem do thuoc tang luu tru thuc su qua
    /// <see cref="LedgerOutbox"/>/<see cref="Application.Ledger.ILedgerStore"/>, FnbOrderQueue chi la
    /// hang doi trung chuyen thuan tuy).
    /// </summary>
    public void Enqueue(FnbOrderCommand command) => _pending.Add(command);

    /// <summary>So luong lenh dang cho xu ly -- de caller/Tester giam sat.</summary>
    public int PendingCount => _pending.Count;

    /// <summary>
    /// Lay TOAN BO lenh hien co THEO DUNG THU TU da <see cref="Enqueue"/> VA XOA SACH hang doi trong
    /// CUNG 1 loi goi -- CHI duoc goi boi <see cref="FnbOrderSystem.Execute"/> (BEN TRONG AdvanceTick,
    /// single-threaded, Sec 3.2), khong goi tu noi khac.
    /// </summary>
    public IReadOnlyList<FnbOrderCommand> DrainAll()
    {
        if (_pending.Count == 0) return [];
        var drained = _pending.ToArray();
        _pending.Clear();
        return drained;
    }
}
