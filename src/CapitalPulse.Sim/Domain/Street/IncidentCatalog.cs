namespace CapitalPulse.Sim.Domain.Street;

/// <summary>Che do thoi gian phuc vu cua khach (04 Sec 20.4; Eco 18.3.3, 18.5.4 T6): X nhan voi t_ord/t_make/t_pay, ky vong X = 1.</summary>
public enum ServiceTimeModel : byte
{
    /// <summary>X = 1 (CV_s = 0): hanh vi VS1.3 (golden/ban tay Eco 18.9.4).</summary>
    Fixed = 0,
    /// <summary>X = tong 4 mu trung binh 1/4 (Erlang-4, CV_s = 0,5): che do CHOI (T6 chieu choi: W_q x 0,625).</summary>
    Erlang4 = 1,
    /// <summary>X ~ Exp(1) (CV_s = 1): che do ORACLE T6, M/M/1 voi Poisson den: <c>W_q = rho^2/(1-rho) x t_prep</c>.</summary>
    Exponential = 2,
}

/// <summary>Che do sinh khach (04 Sec 20.4): D = tat dinh (oracle), S = Poisson (can bang/choi).</summary>
public enum DemandMode : byte
{
    D = 0,
    S = 1,
}

public enum IncidentScope : byte
{
    Store = 0,
    Street = 1,
}

/// <summary>Cach kich hoat (04 Sec 20.7): <c>Derived</c> = phat hien mau tren trang thai, KHONG hazard rieng (INC-01); <c>HazardPpm</c> = ham bam khong trang thai (INC-04 fault injector, X4).</summary>
public enum IncidentTriggerKind : byte
{
    Derived = 0,
    HazardPpm = 1,
}

/// <summary>Ma lua chon phan hoi cua nguoi choi (04 Sec 20.7 <c>RespondIncident</c>; ma so [GIA DINH] Tech Lead, noi bo Sim - khong phai ma wire).</summary>
public enum IncidentResponse : byte
{
    None = 0,
    DoNothing = 1,
    /// <summary>"Goi them nhan vien thoi vu" (INC-01 ADD_STAFF / INC-04 HIRE_TEMP): <c>KitchenSlotsDelta +1</c>, hieu luc tu tick ke tiep (BR-055). Chi phi L4 = VS1.7.</summary>
    AddStaff = 2,
    /// <summary>"Voucher xin loi" (L2 5211): chua co primitive Ledger (VS1.7) =&gt; chi ghi quyet dinh, khong hieu ung o VS1.5.</summary>
    Voucher = 3,
}

/// <summary>Ket qua gui phan hoi su co (BUG-018): chi <see cref="Accepted"/> moi vao hang cho; con lai la TU CHOI co ly do (khong ghi quyet dinh).</summary>
public enum ResponseResult : byte
{
    Accepted = 0,
    QueueFull = 1,
    UnknownIncident = 2,
    AlreadyDecided = 3,
    InvalidCode = 4,
    /// <summary>ADD_STAFF khi quan da du nhan vien thoi vu (<c>MaxTempStaff</c>) hoac het slot: dong bay khong co hieu ung nen khong duoc tinh la quyet dinh cua nguoi choi (khong tinh L4 oan o VS1.7).</summary>
    NoCapacity = 5,
    /// <summary>[VS1.6, BUG-022, TC-VS1-INC-10] Lenh se ap dung o tick <c>&gt;= start + responseWindowTicks</c> (cua so phan hoi da dong, quyet dinh Auto da/ se duoc ghi): tu choi NGAY khi gui,
    /// khong nhan vao hang cho roi am tham bo o dau tick. Khong <c>Decision = Player</c>, khong L4.</summary>
    WindowClosed = 6,
    /// <summary>[VS1.6, TC-VS1-INC-10] Su co da <c>IncidentResolved</c> (id da tung cap, nay khong con mo): "su co da ket thuc". Khac <see cref="UnknownIncident"/> (id chua tung ton tai).</summary>
    IncidentEnded = 7,
}

/// <summary>
/// Dinh nghia 1 su co trong catalog canonical INC-01..09 (06_doi_chieu_pho_song_dong.md Sec 2; 04 Sec 20.7). Khoa on dinh = <see cref="DefCode"/> (ten); <see cref="Number"/> = INC-xx = <b>ma wire</b> (<c>defCode</c> cua
/// <c>IncidentStarted</c>, Sec 20.8.2a). <b>Chan nap</b> (Sec 20.7): thieu <c>ConsequenceKinds</c>/<c>UnlockTier</c>/<c>ApprovedLoIds</c> =&gt; <see cref="IsActive"/> = false (ep tat), bat ke <c>Enabled</c>.
/// </summary>
public sealed record IncidentDefinition(
    int Number, string DefCode, IncidentScope Scope, bool Enabled, bool FaultInjector,
    IReadOnlyList<string> ApprovedLoIds, string UnlockTier, IReadOnlyList<string> ConsequenceKinds,
    IncidentTriggerKind Trigger, int ResponseWindowTicks, IncidentResponse DefaultResponse,
    int PpmPerTick = 0, int CooldownTicks = 0, int DurationTicks = 0, int ArrivalMultiplierBps = 10_000)
{
    /// <summary>Hieu luc thuc te: bat VA co duyet LO VA co he qua do duoc VA co bac mo khoa.</summary>
    public bool IsActive => Enabled && ApprovedLoIds.Count > 0 && ConsequenceKinds.Count > 0 && !string.IsNullOrWhiteSpace(UnlockTier);
}

/// <summary>
/// Catalog su co cua 1 ban chay (Sec 20.7). Ban phat hanh VS1: <b>INC-01 bat</b> (U1, LO-85, 30 tick, mac dinh "khong lam gi", Eco 18.8.1 chinh thuc); <b>INC-04 = bo phun loi (<c>FaultInjector</c>), TAT</b>
/// (DEC-147): chi bat trong test/debug bang <see cref="WithFaultInjectorsEnabled"/>. <see cref="AssertReleaseSafe"/> = cong CI "release": khong dinh nghia bat nao la injector, khong bat thieu LO duyet.
/// </summary>
public sealed class IncidentCatalog
{
    public IReadOnlyList<IncidentDefinition> Definitions { get; }

    public IncidentCatalog(IReadOnlyList<IncidentDefinition> definitions)
    {
        ArgumentNullException.ThrowIfNull(definitions);
        var seen = new HashSet<int>();
        foreach (var d in definitions)
        {
            if (d.Number < 1 || d.Number > 9) throw new ArgumentException($"INC-{d.Number}: ma phai trong [1,9] (canonical, 06 Sec 2.2).");
            if (!seen.Add(d.Number)) throw new ArgumentException($"INC-{d.Number} bi lap.");
            if (d.ResponseWindowTicks < 0) throw new ArgumentException($"INC-{d.Number}: responseWindowTicks am.");
        }
        Definitions = definitions;
    }

    /// <summary>Dinh nghia theo ma INC-xx (null neu khong co trong catalog).</summary>
    public IncidentDefinition? Find(int number)
    {
        foreach (var d in Definitions) if (d.Number == number) return d;
        return null;
    }

    /// <summary>true neu <c>INC-number</c> co trong catalog va <see cref="IncidentDefinition.IsActive"/>.</summary>
    public bool IsActive(int number) => Find(number) is { IsActive: true };

    /// <summary>Catalog ban PHAT HANH VS1 (mac dinh cua engine).</summary>
    public static IncidentCatalog Release { get; } = new(
    [
        new IncidentDefinition(1, "QUEUE_WALKOUT", IncidentScope.Store, Enabled: true, FaultInjector: false, ["LO-85"], "U1", ["CmLoss", "Journal"],
            IncidentTriggerKind.Derived, ResponseWindowTicks: 30, IncidentResponse.DoNothing),
        // INC-04 SURGE: hazard 2,5e-4/tick (250 ppm), cooldown >= 120 tick (Eco 18.4, 04 Sec 20.7); thoi luong/cuong do = MODE cua PERT (10;20;45 phut, 1,5;2,2;4,0): bang PertQuantile CHUA co (SPEC GAP) --
        // injector chi can tai tat dinh, khong can phan phoi.
        new IncidentDefinition(4, "SURGE", IncidentScope.Street, Enabled: false, FaultInjector: true, ["LO-88"], "U3", ["CmLoss", "Journal"],
            IncidentTriggerKind.HazardPpm, ResponseWindowTicks: 10, IncidentResponse.DoNothing, PpmPerTick: 250, CooldownTicks: 120, DurationTicks: 20, ArrivalMultiplierBps: 22_000),
    ]);

    /// <summary>Ban sao voi MOI bo phun loi bat (test/debug).</summary>
    public IncidentCatalog WithFaultInjectorsEnabled()
        => new([.. Definitions.Select(d => d.FaultInjector ? d with { Enabled = true } : d)]);

    /// <summary>Ban sao voi hazard cua <c>INC-number</c> doi (test tan suat).</summary>
    public IncidentCatalog With(int number, Func<IncidentDefinition, IncidentDefinition> change)
        => new([.. Definitions.Select(d => d.Number == number ? change(d) : d)]);

    /// <summary>Cong CI release (Sec 20.7 "Chan nap"): nem <see cref="InvalidOperationException"/> neu co dinh nghia <c>Enabled</c> ma la injector, hoac thieu LO duyet/he qua/bac mo khoa.</summary>
    public void AssertReleaseSafe()
    {
        foreach (var d in Definitions)
        {
            if (d.Enabled && d.FaultInjector) throw new InvalidOperationException($"INC-{d.Number:D2} la bo phun loi nhung Enabled=true trong ban phat hanh (DEC-147).");
            if (d.Enabled && !d.IsActive) throw new InvalidOperationException($"INC-{d.Number:D2} Enabled nhung thieu approvedLoIds/consequenceKinds/unlockTier (BR-049).");
        }
    }
}
