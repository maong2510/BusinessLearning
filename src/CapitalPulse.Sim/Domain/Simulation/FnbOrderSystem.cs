namespace CapitalPulse.Sim.Domain.Simulation;

/// <summary>
/// System THAT dau tien cua pipeline ngoai <see cref="TimeSystem"/> (04_technical_architecture_spec.md
/// Sec 3.2/3.3) -- "sinh don hang": doc <see cref="FnbOrderQueue"/> (lenh dat don nap tu NGOAI tick
/// loop, xem XML doc kieu do) va chuyen MOI lenh thanh 1 <see cref="PendingFnbSale"/> vao
/// <see cref="LedgerOutbox"/>, dung CHINH xac ctx.Tick cua tick hien tai (khong phai tick luc lenh
/// duoc Enqueue -- xem XML doc <see cref="FnbOrderCommand"/>).
///
/// <para><b>Vi sao la DOMAIN (khong phai Application)</b>: giong <see cref="TimeSystem"/> -- day la
/// 1 phep bien doi THUAN tren 2 cau truc du lieu Domain co san (<see cref="FnbOrderQueue"/> ->
/// <see cref="LedgerOutbox"/>), KHONG tu dieu phoi port/repo/use-case nao, KHONG I/O, KHONG async,
/// KHONG doc thoi gian thuc/Random (D-06) -- dung 4 luat tuyet doi cua Sec 3.2. Day CHINH LA
/// <see cref="ISimSystem"/> THAT dau tien duoc noi vao pipeline (truoc lan nay, pipeline chi co
/// [TimeSystem], moi ISimSystem khac deu la fake trong unit test cua Outbox Pattern -- xem
/// src/README.md rui ro #3 "CHUA co ISimSystem that nao enqueue").</para>
///
/// <para><b>KHONG tu sinh don hang/so luong/ty trong kenh</b> -- day KHONG phai DemandSystem (Sec 3.3,
/// chua code). FnbOrderSystem CHI la "bang chuyen" chuyen lenh co san (do caller ben ngoai -- console
/// demo/SimHost/NPC AI tuong lai -- quyet dinh dat may don, kenh nao, luc nao) thanh y dinh ghi ledger.
/// Moi quyet dinh "dat bao nhieu don, ty trong kenh nao" nam ben ngoai Domain/Application cua
/// Simulation Core (Presentation/console trong demo lan nay), dung dung ranh gioi "Domain khong tu
/// quyet dinh khi nao duoc goi" da neu trong XML doc <see cref="ISimSystem"/>.</para>
/// </summary>
public sealed class FnbOrderSystem : ISimSystem
{
    private readonly FnbOrderQueue _orderQueue;
    private readonly LedgerOutbox _ledgerOutbox;

    /// <param name="orderQueue">Hang doi lenh dat don -- CUNG instance ma caller ben ngoai (console/
    /// SimHost/test) se <see cref="FnbOrderQueue.Enqueue"/> vao truoc moi lan goi AdvanceTick.</param>
    /// <param name="ledgerOutbox">Outbox ma <see cref="Application.Simulation.SimulationKernel"/>
    /// dang dung -- PHAI la CUNG instance duoc truyen vao constructor cua Kernel (xem XML doc
    /// <see cref="LedgerOutbox"/>), neu khong 2 ben se khong thay nhau.</param>
    public FnbOrderSystem(FnbOrderQueue orderQueue, LedgerOutbox ledgerOutbox)
    {
        _orderQueue = orderQueue ?? throw new ArgumentNullException(nameof(orderQueue));
        _ledgerOutbox = ledgerOutbox ?? throw new ArgumentNullException(nameof(ledgerOutbox));
    }

    public void Execute(ref WorldState state, in TickContext ctx)
    {
        var commands = _orderQueue.DrainAll();
        for (int i = 0; i < commands.Count; i++)
        {
            var cmd = commands[i];
            _ledgerOutbox.Enqueue(new PendingFnbSale(cmd.CompanyId, ctx.Tick, cmd.OrderId, cmd.Channel, cmd.Inputs));
        }
    }
}
