namespace CapitalPulse.Sim.Domain.Simulation;

/// <summary>
/// Hang doi trong-RAM, THUAN DONG BO (khong I/O, khong async) -- Outbox Pattern (xem src/README.md
/// muc "Nối LedgerSystem vao tick loop") de 1 <see cref="ISimSystem"/> trong pipeline co the phat
/// sinh "y dinh ghi ledger" (<see cref="PendingFnbSale"/>) BEN TRONG
/// <see cref="Application.Simulation.SimulationKernel.AdvanceTick"/> MA KHONG goi truc tiep
/// <c>Application.Ledger.LedgerSystem.PostFnbSale</c> (async, co I/O thuc Postgres) -- goi truc tiep
/// nhu vay se vi pham Sec 3.2 "Bon luat tuyet doi cua vong lap tick" (khong async/I/O/doc thoi gian
/// thuc trong AdvanceTick).
///
/// <para><b>Vi sao dung <see cref="List{T}"/> (khong Queue/Dictionary/HashSet)</b>: them vao CUOI,
/// doc/xoa theo DUNG thu tu da them -- giu DETERMINISM (D-06, Sec 3.4.3 "khong iterate Dictionary/
/// HashSet"). <see cref="DrainAll"/> tra ve ban sao theo DUNG thu tu <see cref="Enqueue"/> da goi.</para>
///
/// <para><b>Vong doi 1 instance duoc CHIA SE</b> giua (a) 1 hoac nhieu <see cref="ISimSystem"/> trong
/// pipeline (nhan instance nay qua constructor cua system do, tuong tu cach <c>LedgerSystem</c> nhan
/// <c>ILedgerStore</c> qua constructor) va (b)
/// <see cref="Application.Simulation.SimulationKernel"/> (giu CUNG instance de
/// <see cref="Application.Simulation.SimulationKernel.FlushLedgerOutboxAsync"/> drain duoc dung du
/// lieu cac system do da enqueue). Caller (SimHost/test) PHAI tao 1 <see cref="LedgerOutbox"/> DUY
/// NHAT roi truyen CUNG instance do vao CA HAI noi khi lap rap pipeline + Kernel.</para>
///
/// <para><b>Vi sao la class (mutable, reference type) nam o Domain chu khong phai Application</b>:
/// giong <see cref="WorldState"/> -- day la 1 cau truc du lieu THUAN (khong tu goi port/service/
/// Domain object khac, khong dieu phoi use-case nao), chi "giu ho" danh sach <see cref="PendingFnbSale"/>
/// cho den khi mot Application orchestrator khac (SimulationKernel) doc lai. No KHONG vi pham "Domain
/// zero dependency" vi 2 kieu no tham chieu (<see cref="PendingFnbSale"/>) deu la Domain.</para>
/// </summary>
public sealed class LedgerOutbox
{
    private readonly List<PendingFnbSale> _pending = [];

    /// <summary>
    /// Goi TU BEN TRONG <see cref="ISimSystem.Execute"/> (dong bo, khong I/O, khong throw do loi
    /// nghiep vu -- chi la "ghi du lieu vao danh sach trong-RAM") khi 1 don ban F&amp;B duoc "chot"
    /// trong tick hien tai va can ghi ledger sau nay. KHONG kiem tra trung lap/idempotency o day --
    /// trach nhiem do thuoc tang luu tru thuc su (xem XML doc <c>ILedgerStore.AppendAsync</c>,
    /// DEC-095/BR-045), LedgerOutbox chi la hang doi trung chuyen.
    /// </summary>
    /// <remarks>[VS1.6] = <c>Enqueue(sale, DemandSourceMode.Override)</c> (nguon cu: FnbOrderSystem/Demo); tra false neu bi guard nguon chan.</remarks>
    public bool Enqueue(PendingFnbSale sale) => Enqueue(sale, DemandSourceMode.Override);

    // ---- [VS1.6] guard DemandSourceMode (DEC-132, 04 Sec 20.4): moi (companyId, dayIndex) chi 1 nguon PendingFnbSale ----
    private readonly List<(int CompanyId, long DayIndex, DemandSourceMode Source)> _bindings = [];
    private readonly List<DemandSourceConflict> _conflicts = [];

    /// <summary>Cac lan bi tu choi vi 2 nguon cung (company, ngay) -- "loi cau hinh" (04 Sec 20.4). Host doc de canh bao; KHONG bao gio la don duoc ghi so.</summary>
    public IReadOnlyList<DemandSourceConflict> ConfigurationErrors => _conflicts;

    /// <summary>
    /// [VS1.6] Them don tu nguon <paramref name="source"/>. Nguon dau tien enqueue cho (company, dayIndex) se KHOA cap do; nguon KHAC sau do bi TU CHOI (khong them vao outbox, ghi vao
    /// <see cref="ConfigurationErrors"/>, tra false) =&gt; bat ca 2 nguon (<c>Simulated</c> = Street, <c>Override</c> = FnbOrderSystem/Demo) KHONG bao gio tinh doi doanh thu (TC-VS1-LED-2).
    /// Khong nem ngoai le (dang o trong tick: nem se lam Kernel FAULTED).
    /// </summary>
    public bool Enqueue(PendingFnbSale sale, DemandSourceMode source)
    {
        ArgumentNullException.ThrowIfNull(sale);
        long day = CapitalPulse.Sim.Domain.Time.GameCalendar.DayIndex(sale.Tick);
        for (int i = 0; i < _bindings.Count; i++)
        {
            var b = _bindings[i];
            if (b.CompanyId != sale.CompanyId || b.DayIndex != day) continue;
            if (b.Source != source) { _conflicts.Add(new DemandSourceConflict(sale.CompanyId, day, b.Source, source, sale.OrderId)); return false; }
            _pending.Add(sale);
            return true;
        }
        _bindings.Add((sale.CompanyId, day, source));
        _pending.Add(sale);
        return true;
    }

    /// <summary>So luong item dang cho flush -- SimHost/Tester doc de giam sat outbox khong phinh to
    /// qua muc giua 2 lan flush (vi du canh bao neu vuot nguong, chua co co che tu dong o lan nay).</summary>
    public int PendingCount => _pending.Count;

    /// <summary>
    /// Lay TOAN BO item hien co THEO DUNG THU TU da <see cref="Enqueue"/> VA XOA SACH outbox trong
    /// CUNG 1 loi goi (khong co khoang ho giua "doc" va "xoa" vi tick loop la single-threaded, Sec
    /// 3.2) -- CHI duoc goi boi
    /// <see cref="Application.Simulation.SimulationKernel.FlushLedgerOutboxAsync"/>, KHONG goi truc
    /// tiep tu 1 <see cref="ISimSystem"/> (se pha vo "AdvanceTick khong I/O" neu goi lam gi khac
    /// ngoai doc).
    /// </summary>
    public IReadOnlyList<PendingFnbSale> DrainAll()
    {
        if (_pending.Count == 0) return [];
        var drained = _pending.ToArray();
        _pending.Clear();
        return drained;
    }
}

/// <summary>[VS1.6, DEC-132] Nguon <see cref="PendingFnbSale"/> cua 1 company trong 1 ngay -- loai tru nhau (04 Sec 20.4 "Hai che do nguon").</summary>
public enum DemandSourceMode : byte
{
    /// <summary><c>FnbOrderSystem</c> + <c>FnbOrderQueue</c> (nguoi dung go so don -- Demo/<c>days/advance</c>, Tester/Economist).</summary>
    Override = 0,
    /// <summary><c>StreetPosAdapter</c> (khach tren pho tra tien) -- choi that.</summary>
    Simulated = 1,
}

/// <summary>[VS1.6] 1 lan guard nguon tu choi don (cau hinh sai: 2 nguon cung company-ngay).</summary>
public sealed record DemandSourceConflict(int CompanyId, long DayIndex, DemandSourceMode BoundSource, DemandSourceMode RejectedSource, string RejectedOrderId);
