using CapitalPulse.Sim.Application.Ledger;
using CapitalPulse.Sim.Domain.Simulation;
using CapitalPulse.Sim.Domain.Time;

namespace CapitalPulse.Sim.Application.Simulation;

/// <summary>
/// SimulationKernel -- Application layer orchestrator (04_technical_architecture_spec.md Sec 3.2,
/// Sec 19 DEC-091/093). Day la "use case" duy nhat cua Simulation Core: "tien dung 1 tick". KHONG
/// chua logic kinh te (logic do thuoc ve tung <see cref="ISimSystem"/> trong Domain/Simulation) --
/// Kernel CHI dieu phoi: (1) giu pipeline co dinh, (2) tinh <see cref="TickContext"/> thuan tu so
/// tick ke tiep (qua <see cref="GameCalendar"/>, Domain), (3) goi tung system theo DUNG thu tu,
/// (4) tra ve WorldState moi. Day chinh la vai tro "Application orchestrate Domain object, khong
/// tu chua business rule" ma Sec 19 yeu cau.
///
/// <see cref="IOnlineShardClock"/>/<see cref="ITrainingModeClock"/> KHONG duoc doc BEN TRONG
/// AdvanceTick (Sec 3.2 "Khong doc thoi gian thuc") -- SimulationKernel nhan 1 trong 2 qua
/// constructor CHI de SimHost/UI ben ngoai hoi "bao nhieu giay thuc cho 1 tick o che do nay" (vi du
/// de quyet dinh KHI NAO goi AdvanceTick()), KHONG dung chung de tinh toan state. Day la ly do
/// tham so nay optional va KHONG xuat hien trong than AdvanceTick.
///
/// PHAM VI: pipeline toi thieu [TimeSystem]. CommandQueue/EventBus (Sec 3.2 ban day du) CHUA code --
/// xem src/README.md "Chua code". Them ISimSystem khac sau nay CHI can truyen vao constructor qua tham so
/// <c>pipeline</c>, KHONG sua AdvanceTick.
///
/// <para><b>[VS1.1 -- ADDITIVE; BUG-007 v0.11.2]</b> Kernel them: (a) mot <see cref="EventBuffer"/> RIENG cua tung Kernel
/// (su kien cua tick thuoc ve Kernel, KHONG phai state): cai vao <c>WorldState.Events</c> chi trong luc pipeline chay de
/// system phat su kien (TimeSystem: PeriodChanged), roi go ra =&gt; fork/snapshot state khong chia se su kien va hash khong
/// doi theo cau hinh quan sat (INV-STREET-OBS); Kernel xoa buffer o DAU moi tick, doc qua
/// <see cref="LastTickEvents"/>; (b) cuoi tick: <c>EventLogHash</c> (chuoi FNV-1a, Sec 20.8) va <c>StateHash</c>
/// (FNV-1a 64 toan state, Sec 3.2) ghi vao WorldState. Chu ky <see cref="AdvanceTick"/> KHONG doi; thu tu pipeline
/// KHONG doi (Kernel khong chen system nao). StateHash tinh MOI tick (build Debug/CI); che do "Release moi 1440 tick"
/// cua Sec 3.2 chua lam (xem HANDOFF_VS1_1.md).</para>
///
/// <para><b>[MOI -- Outbox Pattern noi LedgerSystem vao tick loop]</b> Kernel gio CON so huu 1
/// <see cref="Domain.Simulation.LedgerOutbox"/> (truyen qua constructor hoac tu tao moi neu khong
/// truyen) -- CUNG instance nay PHAI duoc truyen vao constructor cua bat ky <see cref="ISimSystem"/>
/// nao trong <c>pipeline</c> can enqueue <see cref="Domain.Simulation.PendingFnbSale"/> (xem XML doc
/// <see cref="LedgerOutbox"/> ve ly do phai chia se CUNG 1 instance). <see cref="AdvanceTick"/> VAN
/// hoan toan dong bo/khong I/O (KHONG doi gi) -- viec THAT SU goi
/// <c>LedgerSystem.PostFnbSale</c> (async, co I/O Postgres) chi xay ra trong
/// <see cref="FlushLedgerOutboxAsync"/>, mot phuong thuc RIENG, goi NGOAI tick nong (xem XML doc
/// phuong thuc do ve ly do thiet ke + danh doi).</para>
/// </summary>
public sealed class SimulationKernel
{
    private readonly ISimSystem[] _pipeline;
    private readonly EventBuffer _events;
    private Exception? _fault;
    private readonly CapitalPulse.Sim.Domain.Street.StreetState? _street;
    private WorldState _state;

    /// <param name="pipeline">Danh sach system theo DUNG thu tu se chay moi tick (Sec 3.3) -- phai
    /// co it nhat 1 system.</param>
    /// <param name="onlineShardClock">Metadata toc do khi chay o shard online (DEC-057) -- KHONG
    /// dung trong AdvanceTick, chi expose cho ben ngoai hoi.</param>
    /// <param name="trainingModeClock">Metadata toc do khi chay o che do tap lai (DEC-058/088) --
    /// KHONG dung trong AdvanceTick, chi expose cho ben ngoai hoi.</param>
    /// <param name="initialState">State khoi tao, mac dinh Tick=0.</param>
    /// <param name="ledgerOutbox">[MOI] Instance <see cref="LedgerOutbox"/> CHIA SE voi cac
    /// <see cref="ISimSystem"/> trong <paramref name="pipeline"/> can enqueue ban ghi ledger (xem
    /// XML doc class) -- neu khong truyen, Kernel tu tao 1 instance RIENG (hop ly khi KHONG co system
    /// nao trong pipeline can ghi ledger, vi du pipeline hien tai chi co [TimeSystem]).</param>
    public SimulationKernel(
        IReadOnlyList<ISimSystem> pipeline,
        IOnlineShardClock? onlineShardClock = null,
        ITrainingModeClock? trainingModeClock = null,
        WorldState initialState = default,
        LedgerOutbox? ledgerOutbox = null,
        CapitalPulse.Sim.Domain.Street.StreetState? street = null)
    {
        if (pipeline is null || pipeline.Count == 0)
            throw new ArgumentException("Pipeline phai co it nhat 1 ISimSystem.", nameof(pipeline));

        _pipeline = pipeline is ISimSystem[] array ? array : [.. pipeline];
        OnlineShardClock = onlineShardClock;
        TrainingModeClock = trainingModeClock;
        _state = initialState;
        LedgerOutbox = ledgerOutbox ?? new LedgerOutbox();
        // [BUG-007] Buffer su kien thuoc ve TUNG KERNEL (rieng, moi lan khoi tao) -- KHONG lay tu initialState, de fork/snapshot
        // (new SimulationKernel(initialState: other.CurrentState)) khong chia se trang thai su kien. State luu tru khong bao gio
        // giu tham chieu buffer (xem AdvanceTick: chi cai trong luc pipeline chay).
        _events = new EventBuffer();
        _state.Events = null;
        _state.Street = null;
        _street = street?.Clone(); // [VS1.3] BAN SAO SAU: fork khong chia se trang thai canh
    }

    /// <summary>Chi de ben ngoai AdvanceTick hoi metadata toc do (xem XML doc tren class) -- co the
    /// null neu SimHost chay che do khong can thong tin nay.</summary>
    public IOnlineShardClock? OnlineShardClock { get; }

    /// <summary>Tuong tu OnlineShardClock nhung cho che do tap lai -- khong bao gio ca 2 cung non-
    /// null trong 1 SimHost thuc (1 process chi chay 1 che do), nhung Kernel KHONG tu kiem tra dieu
    /// nay (trach nhiem cau hinh thuoc SimHost, ngoai pham vi lop nay).</summary>
    public ITrainingModeClock? TrainingModeClock { get; }

    /// <summary>State hien tai, CHI DOC -- moi thay doi phai qua <see cref="AdvanceTick"/> (nguyen
    /// tac R3/R4, Sec 2.3: mutate state chi qua 1 duong duy nhat).</summary>
    public WorldState CurrentState => _state;

    /// <summary>[MOI] Outbox trong-RAM dung chung voi cac <see cref="ISimSystem"/> trong pipeline cho
    /// Outbox Pattern (xem XML doc class) -- expose public de caller lap rap pipeline (truyen CUNG
    /// instance nay vao constructor cua system can enqueue) VA de Tester doc
    /// <see cref="Domain.Simulation.LedgerOutbox.PendingCount"/> sau <see cref="AdvanceTick"/> ma
    /// khong can goi <see cref="FlushLedgerOutboxAsync"/>.</summary>
    public LedgerOutbox LedgerOutbox { get; }

    /// <summary>
    /// Tien CHINH XAC 1 tick. Tuan thu "Bon luat tuyet doi" (Sec 3.2): khong async/await/Task,
    /// khong I/O, khong doc thoi gian thuc, chay dong bo don luong. Day la ham DUY NHAT thay doi
    /// <see cref="CurrentState"/>.
    /// </summary>
    public WorldState AdvanceTick()
    {
        if (_fault is not null)
            throw new InvalidOperationException("SimulationKernel da FAULTED o tick " + _state.Tick + " (ngoai le truoc do bi nuot): khong the tiep tuc, can khoi phuc tu snapshot (BUG-015).", _fault);

        long nextTick = _state.Tick + 1;
        var ctx = new TickContext(nextTick, GameCalendar.TickOfDay(nextTick), GameCalendar.DayIndex(nextTick));

        _events.Clear();

        // Cai buffer + trang thai canh cua Kernel vao state CHI trong luc pipeline chay + tinh hash roi go ra:
        // CurrentState/WorldState tra ve khong bao gio mang tham chieu buffer/StreetState => copy/fork state khong the chia se (BUG-007).
        _state.Events = _events;
        _state.Street = _street;
        try
        {
            for (int i = 0; i < _pipeline.Length; i++)
                _pipeline[i].Execute(ref _state, in ctx);

            _state.EventLogHash = EventLogHasher.Chain(_state.EventLogHash, _events.AsSpan());
            _state.StateHash = StateHasher.Compute(in _state); // gom StreetState neu co (quy tac Sec 20.3 v0.11.2)
        }
        catch (Exception ex)
        {
            // [BUG-015] Tick dang do khong the khoi phuc (state da bi sua nua chung): dat Kernel vao trang thai FAULTED, chan AdvanceTick tiep (replay khong con dung).
            _fault = ex;
            throw;
        }
        finally
        {
            _state.Events = null;
            _state.Street = null;
        }

        return _state;
    }

    /// <summary>[VS1.3] Trang thai canh SONG cua Kernel (chi doc theo quy uoc; chi AdvanceTick duoc sua). null neu Kernel khong co pho.</summary>
    public CapitalPulse.Sim.Domain.Street.StreetState? Street => _street;

    /// <summary>
    /// [VS1.5] Gui phan hoi su co (<c>RespondIncident{incidentId, responseCode}</c>, 04 Sec 20.7) cho tick KE TIEP (BR-055): ket qua nam trong <c>StreetState</c> (vao <c>StateHash</c>), nen cung chuoi lenh
    /// o cung tick ⇒ cung ket qua (replay tat dinh). Day la mot <b>cho noi tam</b> cho <c>CommandApplySystem</c> + Command Journal day du (VS1.7); idempotent theo <c>incidentId</c> (lenh sau khi da quyet dinh/het cua so bi bo).
    /// Tra ve false neu kernel khong co pho hoac hang cho lenh day.
    /// </summary>
    public bool EnqueueStreetResponse(uint incidentId, CapitalPulse.Sim.Domain.Street.IncidentResponse response)
        => SubmitStreetResponse(incidentId, response) == CapitalPulse.Sim.Domain.Street.ResponseResult.Accepted;

    /// <summary>
    /// [VS1.5B, BUG-018] Nhu <see cref="EnqueueStreetResponse"/> nhung tra <b>ly do</b> tu choi (<c>ResponseResult</c>): ADD_STAFF khi quan da co nhan vien thoi vu bi TU CHOI (<c>NoCapacity</c>) thay vi
    /// ghi <c>Decision = Player</c> vo hieu. Kernel khong co pho =&gt; <c>UnknownIncident</c>.
    /// <para><b>[VS1.6, BUG-022 / TC-VS1-INC-10]</b> Lenh ap dung o tick ke tiep <c>CurrentState.Tick + 1</c>: neu tick do &gt;= het cua so phan hoi =&gt; <c>WindowClosed</c> (khong con
    /// "Accepted roi bi bo o dau tick"); id da tung cap (<c>1 &lt;= id &lt; NextIncidentId</c>) nhung khong con mo =&gt; <c>IncidentEnded</c> ("su co da ket thuc"); id chua tung cap =&gt; <c>UnknownIncident</c>.
    /// Ham chi doc state (khong doi hash neu bi tu choi).</para>
    /// </summary>
    public CapitalPulse.Sim.Domain.Street.ResponseResult SubmitStreetResponse(uint incidentId, CapitalPulse.Sim.Domain.Street.IncidentResponse response)
    {
        if (_street is null) return CapitalPulse.Sim.Domain.Street.ResponseResult.UnknownIncident;
        var r = _street.EnqueueResponse(incidentId, response, applyTick: _state.Tick + 1);
        if (r == CapitalPulse.Sim.Domain.Street.ResponseResult.UnknownIncident && incidentId >= 1 && incidentId < _state.NextIncidentId)
            return CapitalPulse.Sim.Domain.Street.ResponseResult.IncidentEnded;
        return r;
    }

    /// <summary>
    /// [VS1.6, BR-055/BR-008] Gui lenh doi gia niem yet cua quan <paramref name="storefrontId"/> (id layout): hieu luc tu DAU tick ke tiep; don da <c>OrderPlaced</c> giu gia khoa.
    /// Validate V-01 (<c>[1.000; 10.000.000]</c>, boi 500) =&gt; <c>InvalidPrice</c>, giu gia cu. Kernel khong co pho / quan khong ton tai =&gt; <c>UnknownStore</c>. Cho noi tam cho CommandApplySystem (VS1.7).
    /// </summary>
    public CapitalPulse.Sim.Domain.Street.PriceChangeResult SubmitPriceChange(ushort storefrontId, long newPriceMinor, CapitalPulse.Sim.Domain.Street.StreetLayout layout)
    {
        ArgumentNullException.ThrowIfNull(layout);
        if (_street is null) return CapitalPulse.Sim.Domain.Street.PriceChangeResult.UnknownStore;
        int idx = -1;
        for (int i = 0; i < layout.Storefronts.Count; i++) if (layout.Storefronts[i].Id == storefrontId) { idx = i; break; }
        return idx < 0 ? CapitalPulse.Sim.Domain.Street.PriceChangeResult.UnknownStore : _street.EnqueuePriceChange(idx, newPriceMinor);
    }

    /// <summary>[VS1.3] Ban SAO SAU cua trang thai canh (de fork: <c>new SimulationKernel(pipeline, initialState: k.CurrentState, street: k.CaptureStreet())</c>).</summary>
    public CapitalPulse.Sim.Domain.Street.StreetState? CaptureStreet() => _street?.Clone();

    /// <summary>[VS1.1] Su kien Sim phat trong tick VUA chay (thu tu Append = thu tu tat dinh cua pipeline; vd
    /// <see cref="TimeSystem"/> PeriodChanged). Hop le toi lan <see cref="AdvanceTick"/> ke tiep (buffer bi xoa).</summary>
    public IReadOnlyList<SimEvent> LastTickEvents => _events;

    /// <summary>[BUG-015] true neu 1 tick da nem ngoai le giua chung (vd cham tran Sim cung): Kernel chan AdvanceTick, khong chay tiep voi state do dang.</summary>
    public bool IsFaulted => _fault is not null;

    /// <summary>
    /// [MOI -- Outbox Pattern, "dong vong" LedgerSystem vao tick loop] Phuong thuc RIENG, async, GOI
    /// NGOAI tick nong (KHONG tu goi tu <see cref="AdvanceTick"/>) -- lay het
    /// <see cref="Domain.Simulation.PendingFnbSale"/> dang cho trong <see cref="LedgerOutbox"/> (qua
    /// <see cref="Domain.Simulation.LedgerOutbox.DrainAll"/>, xoa sach outbox NGAY khi doc) roi goi
    /// THAT <paramref name="ledgerSystem"/>.PostFnbSale (async, co I/O Postgres thuc qua
    /// <see cref="ILedgerStore"/>) cho TUNG item THEO DUNG THU TU da enqueue.
    ///
    /// <para><b>Vi sao la 1 phuong thuc RIENG tren SimulationKernel, khong phai 1 ISimSystem moi
    /// trong pipeline ("LedgerFlushSystem")</b>: <see cref="ISimSystem.Execute"/> chay BEN TRONG
    /// <see cref="AdvanceTick"/> va PHAI dong bo/khong I/O (Sec 3.2 "Bon luat tuyet doi"). Flush THAT
    /// SU can <c>await</c> <see cref="ILedgerStore.AppendAsync"/> (I/O Postgres thuc) -- NEU bien no
    /// thanh 1 <c>ISimSystem</c> trong pipeline, se buoc phai: (a) chan <c>AdvanceTick</c> cho I/O
    /// hoan tat (vi pham luat tuyet doi), HOAC (b) doi <c>ISimSystem.Execute</c> thanh fire-and-forget
    /// async-void (mat kha nang bat loi/await ket qua, nguy hiem cho 1 he thong tai chinh). Ca 2 huong
    /// deu te hon giu <c>AdvanceTick</c> 100% dong bo va tach rieng 1 phuong thuc async ngoai tick --
    /// day la phuong an (a) trong 2 phuong an da neu trong nhiem vu ban giao, CHON vi no giu dung
    /// nguyen tac kien truc da chot (Sec 3.2/SKILL.md Sec 4.5) ma KHONG phai doi <see cref="ISimSystem"/>
    /// (interface dung chung cho MOI system hien co, vi du <c>TimeSystem</c>) chi de phuc vu 1 use-case
    /// rieng cua Ledger. <b>Phuong an B</b> (ĐÃ XEM XÉT, KHONG chon o lan nay): tach 1 class dieu phoi
    /// rieng <c>LedgerOutboxFlusher</c> trong <c>Application/Ledger</c> (thay vi la method cua
    /// SimulationKernel) de SimulationKernel (Application/Simulation) KHONG can reference truc tiep
    /// <see cref="LedgerSystem"/> (Application/Ledger) -- giam coupling giua 2 bounded context qua
    /// tang Application. Chon dat tren SimulationKernel vi nhiem vu ban giao yeu cau ro ten
    /// <c>SimulationKernel.FlushLedgerOutboxAsync</c> va o quy mo hien tai (1 loai PendingFnbSale duy
    /// nhat) do rui ro coupling con thap -- neu sau nay co THEM loai "pending" khac (vi du KPI
    /// snapshot, Payroll...) deu can flush, nen tach lai theo Phuong an B de SimulationKernel khong
    /// phai biet tat ca Application orchestrator khac.</para>
    ///
    /// <para><b>Chinh sach loi -- "skip-and-collect" (xem XML doc <see cref="LedgerOutboxFlushResult"/>)</b>:
    /// 1 item loi (vi du UNIQUE idempotency_key trung, DEC-095/BR-045) KHONG lam dung flush cac item
    /// con lai -- loi duoc gom vao <see cref="LedgerOutboxFlushResult.Failed"/>, KHONG bi nuot
    /// (caller/SimHost tu quyet dinh log/alert/retry).</para>
    ///
    /// <para><b>[FIX BUG-003 -- guard doi chieu CompanyId]</b> TRUOC khi goi
    /// <c>ledgerSystem.PostFnbSale</c> cho TUNG item, phuong thuc nay DOI CHIEU
    /// <see cref="Domain.Simulation.PendingFnbSale.CompanyId"/> cua item do voi
    /// <see cref="LedgerSystem.CompanyId"/> cua <paramref name="ledgerSystem"/> (1 instance = 1
    /// company). Neu KHAC -- TUYET DOI KHONG goi <c>PostFnbSale</c> (tranh ghi nham but toan tai
    /// chinh vao so sach cua company khac) -- item bi gom vao
    /// <see cref="LedgerOutboxFlushResult.Failed"/> voi
    /// <see cref="LedgerOutboxCompanyMismatchException"/> (co du 2 CompanyId + orderId de debug),
    /// theo DUNG chinh sach "skip-and-collect" da chot (item KHAC trong batch van duoc xu ly tiep,
    /// KHONG bi chan). Xem BUG-003 trong <c>src/TEST_REPORT_M0_LEDGER_OUTBOX.md</c> (QA phat hien)
    /// va test chong hoi quy trong <c>QaLedgerOutboxRiskTests.cs</c>. Neu outbox dung chung cho
    /// nhieu company trong 1 shard, caller PHAI tu loc/dinh tuyen dung <paramref name="ledgerSystem"/>
    /// truoc khi goi (hoac goi 1 lan Flush rieng cho moi nhom CompanyId) -- guard nay CHI bao ve
    /// khoi ghi SAI am tham, KHONG tu dinh tuyen dung ho caller.</para>
    /// </summary>
    public async Task<LedgerOutboxFlushResult> FlushLedgerOutboxAsync(
        LedgerSystem ledgerSystem, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(ledgerSystem);

        var pending = LedgerOutbox.DrainAll();
        if (pending.Count == 0)
            return new LedgerOutboxFlushResult([], []);

        var succeeded = new List<Domain.Simulation.PendingFnbSale>();
        var failed = new List<LedgerOutboxFlushFailure>();

        foreach (var sale in pending)
        {
            try
            {
                if (sale.CompanyId != ledgerSystem.CompanyId)
                {
                    throw new LedgerOutboxCompanyMismatchException(
                        sale.CompanyId, ledgerSystem.CompanyId, sale.OrderId);
                }

                await ledgerSystem.PostFnbSale(
                    checked((int)sale.Tick), sale.OrderId, sale.Channel, sale.Inputs, ct)
                    .ConfigureAwait(false);
                succeeded.Add(sale);
            }
            catch (Exception ex)
            {
                failed.Add(new LedgerOutboxFlushFailure(sale, ex));
            }
        }

        return new LedgerOutboxFlushResult(succeeded, failed);
    }
}
