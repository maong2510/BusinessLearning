using CapitalPulse.Sim.Domain.Fnb;
using CapitalPulse.Sim.Domain.Primitives;
using CapitalPulse.Sim.Domain.Simulation;
using CapitalPulse.Sim.Domain.Street;
using CapitalPulse.Sim.Domain.Time;
using K = CapitalPulse.Sim.Domain.Street.StreetEventCodes.Internal;

namespace CapitalPulse.Sim.Application.Street;

// ==========================================================================================================================================
// IncidentSystem (M-48, 04_technical_architecture_spec.md Sec 20.7, VS1.5) -- phan "Su co" cua composite StreetEngine, cung phan Run (cung ngu canh tick/giay/state/su kien).
//
// INC-01 "Hang dai & khach bo ve" (QUEUE_WALKOUT, U1, LO-85; DEC-147): PHAI SINH tu trang thai -- KHONG hazard rieng (Eco 18.4). Co khi >= 3 lan "bo ve" trong 10 phut game cua CUNG quan
// (BalkedInQueue{WaitedTooLong|NoSeat} -- KHONG PriceTooHigh, Eco 18.12.4/C-86 --, AbandonedWaiting, va BalkedAtDoor{QueueTooLong} neu <c>Inc01CountDoorBalks</c>): phat IncidentStarted + IncidentUpdated. Cua so phan hoi responseWindowTicks = 30 tick (Eco 18.8.1
// chinh thuc VS1); nguoi choi chon (RespondIncident) trong cua so, het cua so ma chua chon => quyet dinh tu dong DefaultResponse = "khong lam gi" (source Auto).
// [VS1.5B, Eco 18.10.3] KET THUC khi W_10 = 0 (10 phut lien tiep khong ai bo ve) VA da song toi thieu start+30 tick (hoac k+10 neu nguoi choi ap dung ADD_STAFF o tick k) => IncidentResolved:
// 1 Player / 2 Auto; 3 Expired CHI khi quan dong cua. Khong con dung L_tol/hang nhin thay de ket thuc (do mot dai luong khong tuong quan voi thu gay ra su co).
//
// INC-04 "Dong dot xuat" (SURGE): CHI la BO PHUN LOI (fault injector, DEC-147): tat o ban phat hanh (IncidentCatalog.Release); bat trong test/debug de dung tai stress tat dinh. Kich hoat bang HAM BAM KHONG
// TRANG THAI (Eco 18.4 X4: tai lai van khong re-roll): roll = CounterRng.Hash(worldSeed, Incident, (storefrontId << 8) | INC-xx, tick) mod 10^6 < ppmPerTick; xac suat theo TICK GAME (X3).
//
// Moi su co: IncidentStarted{incidentId, defCode, scope, storefrontId, severity, durationTicks} + IncidentUpdated{incidentId, bottleneck, severity}; sau do IncidentResolved. KHONG ghi so (BR-049: hau qua
// tien qua intent san co; Ledger L1/L2/L4 = VS1.7). The "pull" (Sec 20.7): kenh public chi mang ten + dem nguoc; so tac dong (IncidentImpact ma 120) la VS1.7, kenh owner.
// ==========================================================================================================================================
public sealed partial class StreetEngine
{
    /// <summary>durationTicks tren wire / snapshot: INC-01 (Derived) = responseWindowTicks; INC-04 (hazard) = thoi luong hieu luc.</summary>
    internal int IncidentDurationTicks(StreetState st, int slot)
    {
        var def = _catalog.Find(st.IncNumber[slot]);
        if (def is null) return 0;
        return def.Trigger == IncidentTriggerKind.Derived ? def.ResponseWindowTicks : def.DurationTicks;
    }

    /// <summary>
    /// <b>rho_dinh</b> (bps; 10.000 = 100%) cua quan <paramref name="store"/> theo tham so + layout + mo hinh chon hien tai: gio mo cua co <c>rho(h) = lambda_vao(h) x t_prep / c</c> LON NHAT, <c>lambda_vao = lambda_walk(h) x EnterBps(h)</c>,
    /// <c>t_prep = t_ord + t_make + t_pay</c> (tinh theo giay, Eco 18.9.3: 150,5 s o fixture), <c>c</c> = so server Combined (Split: so quay). Dung de phan dai ngay cho telemetry phu bai hoc (<see cref="LessonCoverage"/>);
    /// KHONG la oracle (khong tinh bo hang/balk; so voi Eco 18.10.4: F1 thu Tu 0,60, F1 thu Sau 0,75, F2 0,94). Ham thuan, so nguyen, khong sua state.
    /// </summary>
    public int PeakUtilizationBps(int store = 0)
    {
        var flow = _layout.Flow;
        var sch = _layout.Storefronts[store].Schedule;
        long tPrepSec = _p.OrderServiceSec + _p.MakeTimeSec + (_p.PaymentBaseDeciSec + 5) / 10;
        int servers = _p.StationLayout == StationLayout.Combined ? Math.Max(1, CombinedServers(store)) : Math.Max(1, _stations[store]);
        long best = 0;
        for (int hour = 0; hour < 24; hour++)
        {
            if (!sch.IsOpenAtTick(hour * 60L)) continue;
            DemandRates r = DemandCalculator.Compute(flow.IntentPerDay, flow.HourPpm[hour], _p.DayFactorBps, _p.SeasonBps, _p.WeatherWalkBps, _p.IncidentMultBps, _p.SWalkBps, flow.IotaBps, flow.NuVisBps);
            // lambda (khach/giay) = LambdaWalkMicro / 10^6 / 60; rho_bps = lambda x EnterBps/10^4 x t_prep / c x 10^4
            long rho = IntMath.MulDiv(IntMath.MulDiv(r.LambdaWalkMicro, _choice.EnterBps(store, hour), 10_000, Rounding.HalfAwayFromZero), tPrepSec * 10_000, 60L * 1_000_000 * servers, Rounding.HalfAwayFromZero);
            if (rho > best) best = rho;
        }
        return (int)best;
    }

    private partial struct Run
    {
        /// <summary>Boi so nhu cau do INC-04 dang hieu luc (10.000 = khong co).</summary>
        private int SurgeMultiplierBps()
        {
            long m = 10_000;
            for (int i = 0; i < StreetState.MaxIncidents; i++)
            {
                if (_st.IncId[i] == 0) continue;
                var def = _e._catalog.Find(_st.IncNumber[i]);
                if (def is { IsActive: true, Trigger: IncidentTriggerKind.HazardPpm }) m = IntMath.MulDiv(m, def.ArrivalMultiplierBps, 10_000, Rounding.HalfAwayFromZero);
            }
            return (int)m;
        }

        private int Bottleneck(int store)
        {
            if (store < 0) return 0;
            int pending = _st.Kitchen[store].PendingCount;
            return pending > 0 && pending >= _st.Order[store].QueueCount ? 2 : 1;   // 1 Quay goi, 2 Bep (Combined: bep nam trong server nen luon = Quay goi); 3 Thanh toan/4 Giao nhan chua co tai nguyen rieng (VS1)
        }

        private int SeverityOf(int store, int nowSec)
        {
            // C2 (co su co) mac dinh; C3 khi bo ve da gap doi nguong co (>= 2 x 3 = 6 trong cua so) -- "hang thua han, nguoi di ngang khong vao" (Designer 5.1). [GIA DINH] Designer.
            int n = 0;
            for (int i = 0; i < StreetState.WalkoutRing; i++)
            {
                int t = _st.WalkoutSec[store * StreetState.WalkoutRing + i];
                if (t != 0 && nowSec - (t - 1) <= _e._p.Inc01WindowSec) n++;
            }
            return n >= 2 * _e._p.Inc01MinWalkouts ? 3 : 2;
        }

        /// <summary>Ghi 1 lan "bo ve" (walkout) cua quan va phat hien mau INC-01.</summary>
        private void NoteWalkout(int store, SimSecond now)
        {
            var def = _e._catalog.Find(1);
            if (def is not { IsActive: true }) return;
            int n = _st.RecordWalkout(store, now.Value, _e._p.Inc01WindowSec);
            if (n >= _e._p.Inc01MinWalkouts && _st.FindActive(1, store) < 0) StartIncident(def, store, now);
        }

        private void StartIncident(IncidentDefinition def, int store, SimSecond now)
        {
            int slot = -1;
            for (int i = 0; i < StreetState.MaxIncidents; i++) if (_st.IncId[i] == 0) { slot = i; break; }
            if (slot < 0) return;   // tran su co dong thoi: bo qua (khong am tham sua state khac)
            uint id = State.NextIncidentId++;
            int severity = def.Trigger == IncidentTriggerKind.Derived ? SeverityOf(store, now.Value) : 1;
            _st.IncId[slot] = id; _st.IncNumber[slot] = (byte)def.Number; _st.IncStore[slot] = store;
            _st.IncStartTick[slot] = now.Tick; _st.IncWindowEndTick[slot] = now.Tick + def.ResponseWindowTicks;
            _st.IncEndTick[slot] = def.Trigger == IncidentTriggerKind.HazardPpm ? now.Tick + def.DurationTicks : -1;
            _st.IncDecision[slot] = 0; _st.IncResponse[slot] = 0; _st.IncDecisionTick[slot] = -1; _st.IncSeverity[slot] = (byte)severity; _st.IncBottleneck[slot] = (byte)Bottleneck(store);
            _st.IncidentStarts[def.Number]++;

            ushort sf = store < 0 ? (ushort)0 : _e._layout.Storefronts[store].Id;
            Emit(StreetEventCodes.IncidentStarted, now, 0, id, def.Number, (long)def.Scope, sf, severity, _e.IncidentDurationTicks(_st, slot));
            Emit(StreetEventCodes.IncidentUpdated, now, 0, id, _st.IncBottleneck[slot], severity);
            _st.Scheduler.Schedule(SimSecond.StartOfTick(_st.IncWindowEndTick[slot]), SchedulePhase.Release, K.IncWindowEnd, id, 0);
            if (_st.IncEndTick[slot] >= 0) _st.Scheduler.Schedule(SimSecond.StartOfTick(_st.IncEndTick[slot]), SchedulePhase.Release, K.SurgeEnd, id, 0);
        }

        /// <summary>
        /// Ket thuc su co. <c>resolution</c> (Eco 18.10.3): <b>3 (Expired) CHI khi quan dong cua</b> (<paramref name="storeClosed"/>); con lai 1 Player (co quyet dinh hop le cua nguoi choi) hoac 2 Auto
        /// (het cua so ma khong phan hoi, <c>DefaultResponse</c>; hoac tu tan INC-04). Ket thuc thuong chi xay ra sau <c>start + responseWindowTicks</c> hoac sau dong bay cong suat (+10), nen quyet dinh "chua co" = Auto.
        /// </summary>
        private void Resolve(int slot, SimSecond now, bool storeClosed = false)
        {
            int resolution = storeClosed ? 3 : _st.IncDecision[slot] == 1 ? 1 : 2;
            Emit(StreetEventCodes.IncidentResolved, now, 0, _st.IncId[slot], resolution);
            _st.IncidentResolvedCounts[resolution]++;
            _st.ClearIncident(slot);
        }

        private void IncidentWindowEnd(uint incidentId)
        {
            int slot = _st.FindIncident(incidentId);
            if (slot >= 0 && _st.IncDecision[slot] == 0) _st.IncDecision[slot] = 2;   // het cua so ma chua chon: DefaultResponse "khong lam gi", source = Auto (BR-053)
        }

        private void SurgeEnd(uint incidentId, SimSecond now)
        {
            int slot = _st.FindIncident(incidentId);
            if (slot >= 0) Resolve(slot, now);
        }

        /// <summary>Quan dong: su co cua quan het hieu luc (khong de "treo").</summary>
        private void CloseStoreIncidents(int store)
        {
            SimSecond now = SimSecond.StartOfTick(_tick);
            for (int i = 0; i < StreetState.MaxIncidents; i++)
                if (_st.IncId[i] != 0 && _st.IncStore[i] == store) Resolve(i, now, storeClosed: true);
        }

        private void IncidentTickStart()
        {
            SimSecond now = SimSecond.StartOfTick(_tick);

            // 1) phan hoi nguoi choi (RespondIncident) xep o tick truoc: hieu luc tu DAU tick nay (= tick ke tiep, BR-055); idempotent theo incidentId
            for (int c = 0; c < _st.PendingRespCount; c++)
            {
                int slot = _st.FindIncident(_st.PendingRespIncident[c]);
                var code = (IncidentResponse)_st.PendingRespCode[c];
                if (slot < 0 || _st.IncDecision[slot] != 0 || code == IncidentResponse.None) continue;      // da quyet dinh / su co da het: lenh thua, idempotent (BR-055), khong dem
                if (_tick >= _st.ResponseDeadlineTick(slot)) { _st.ResponsesRejected++; continue; }         // qua han min(start+30, t_close) (DEC-181): bo, khong ghi quyet dinh nguoi choi (BUG-018/027)
                if (code == IncidentResponse.AddStaff)
                {
                    // BUG-018: ADD_STAFF chi la quyet dinh cua nguoi choi khi THAT SU them duoc nguoi; khong thi tu choi (khong ghi Decision = Player vo hieu, khong tinh L4 oan o VS1.7)
                    if (!AddTempStaff(_st.IncStore[slot] < 0 ? 0 : _st.IncStore[slot], now)) { _st.ResponsesRejected++; continue; }
                    _st.IncDecisionTick[slot] = _tick;    // tauMin = k + 10 (Eco 18.10.3): quan sat 10 tick de xac nhan bang so
                }
                _st.IncDecision[slot] = 1; _st.IncResponse[slot] = (byte)code;
            }
            _st.PendingRespCount = 0;

            // 2) INC-01 (Eco 18.10.3): ket thuc khi W_10(tau) = 0 ("10 phut lien tiep khong ai bo ve") VA tau >= tauMin; tauMin = start + responseWindowTicks (30), hoac k + 10 neu nguoi choi AP DUNG ADD_STAFF o tick k.
            // Khong con dung L_tol/hang nhin thay. Quan dong cua => ket thuc ngay, resolution 3 (xem CloseStoreIncidents). Doc state cua tick truoc (Sec 20.7).
            for (int i = 0; i < StreetState.MaxIncidents; i++)
            {
                if (_st.IncId[i] == 0) continue;
                var def = _e._catalog.Find(_st.IncNumber[i]);
                if (def is not { Trigger: IncidentTriggerKind.Derived }) continue;
                int store = _st.IncStore[i];
                long tauMin = _st.IncDecisionTick[i] >= 0 ? _st.IncDecisionTick[i] + _e._p.Inc01PostLeverTicks : _st.IncStartTick[i] + def.ResponseWindowTicks;
                if (_tick > _st.IncStartTick[i] && _tick >= tauMin && _st.WalkoutsInWindow(store, now.Value, _e._p.Inc01WindowSec) == 0) { Resolve(i, now); continue; }
                int sev = SeverityOf(store, now.Value), bn = Bottleneck(store);
                if (sev != _st.IncSeverity[i] || bn != _st.IncBottleneck[i])
                {
                    _st.IncSeverity[i] = (byte)sev; _st.IncBottleneck[i] = (byte)bn;
                    Emit(StreetEventCodes.IncidentUpdated, now, 0, _st.IncId[i], bn, sev);
                }
            }

            // 3) bo phun loi (INC-04 va cac hazard khac): ham bam khong trang thai, theo tick game
            foreach (var def in _e._catalog.Definitions)
            {
                if (!def.IsActive || def.Trigger != IncidentTriggerKind.HazardPpm) continue;
                if (_st.FindActive(def.Number, -1) >= 0 || _tick < _st.IncidentCooldownUntilTick[def.Number]) continue;
                if (_st.ActiveIncidentCount >= 2) continue;               // tran K = 2 su co lon dong thoi (Eco 18.4)
                bool anyOpen = false;
                for (int s = 0; s < _e._storeCount; s++) anyOpen |= _st.StoreAnnouncedOpen[s];
                if (!anyOpen) continue;                                    // when: isOpen = 1
                uint key = (uint)((0 << 8) | def.Number);                  // storefrontId = 0 (pham vi Street)
                ulong roll = CounterRng.Hash(State.WorldSeed, StreetRngKind.Incident, key, (uint)_tick) % 1_000_000UL;
                if (roll >= (ulong)def.PpmPerTick) continue;
                _st.IncidentCooldownUntilTick[def.Number] = _tick + def.CooldownTicks;
                StartIncident(def, -1, now);
            }
        }

        // ------------------------------------------------------------------ don bay "so nhan su" (KitchenSlotsDelta +1)
        /// <summary>Them 1 nhan vien thoi vu; tra ve false (khong doi gi) neu da du <c>MaxTempStaff</c> / het slot. Co server/slot moi =&gt; khach cho duoc vao quay VA ve cho duoc lam ngay (BUG-017: Split).</summary>
        private bool AddTempStaff(int store, SimSecond now)
        {
            var os = _st.Order[store];
            var kq = _st.Kitchen[store];
            if (_st.TempStaff[store] >= _e._p.MaxTempStaff || kq.ActiveSlots >= kq.MaxSlots) return false;
            if (_e._p.StationLayout == StationLayout.Combined && os.ActiveServers >= os.MaxServers) return false;
            _st.TempStaff[store]++;
            kq.ActiveSlots++;
            if (_e._p.StationLayout == StationLayout.Combined) os.ActiveServers++;
            if (_st.StoreAnnouncedOpen[store]) Emit(StreetEventCodes.ShiftChanged, now, 0, _e._layout.Storefronts[store].Id, _e.StaffOnDuty(_st, store));
            _st.Scheduler.Schedule(now.AddSeconds(_e._p.TempStaffMinutes * 60), SchedulePhase.Release, K.TempStaffEnd, (uint)store, 0);
            TryStartStation(store, now);   // co server moi => khach dau hang vao quay ngay
            TryStartKitchen(store, now);   // BUG-017: Split tang slot bep => ve dang cho bat dau ngay (BR-055); Combined khong co ve cho nen khong doi gi
            return true;
        }

        private void TempStaffEnd(int store, SimSecond now)
        {
            if (_st.TempStaff[store] <= 0) return;
            _st.TempStaff[store]--;
            _st.Kitchen[store].ActiveSlots--;
            if (_e._p.StationLayout == StationLayout.Combined) _st.Order[store].ActiveServers--;
            if (_st.StoreAnnouncedOpen[store]) Emit(StreetEventCodes.ShiftChanged, now, 0, _e._layout.Storefronts[store].Id, _e.StaffOnDuty(_st, store));
        }
    }
}
