# CHECKPOINT VS1.5 (Tech Lead) - doc dau tien khi tiep tuc sau khi bi ngat

Quy uoc: DA XONG = da build + test xanh va kiem tra that; DANG DO = co file nhung chua kiem; CHUA = chua lam.
Moi buoc xong => cap nhat file nay NGAY. Khong dung git (khong commit). Chay `dotnet test` TUNG project, tuan tu (KHONG slnx). Gateway.Tests chay tren ban sao sach (PID 25116 khoa Gateway\bin, KHONG kill). Web.Host (cong 5173) dang chay: KHONG kill, KHONG build Web.Host vao thu muc dang chay (neu can: `-o` ra thu muc khac).

Baseline (cuoi VS1.4): Sim 386, Demo 11, Gateway 6, Infrastructure 62 = 465. Xac minh 2026-11-25 truoc khi sua: Sim.Tests 386 xanh.

## Thiet ke da chot (de lan sau khong phai doc lai spec)

- `Domain/Kitchen`: `PrepTicket`, `KitchenQueue` (DequeueNext/TryStartNext, slot dong, policy Fifo/DineInPriority/EDF da co o KitchenCapacityCalculator.cs, tie-break TicketId), `OrderStation` (FIFO + server), `HourlyKitchenOracle` (chat long 2 lop theo GIO, T8/T12), `KitchenSlotsFormula` (Eco 18.5.3).
- `FnbFormatProfile.TPrepDineInSec` (Eco 17.6.2: Lau 5400, Beverage 150, AnVat 900, Com 1500, Pho 1080, Freeform 0). Chi dung cho oracle/c_kitchen; Street engine van dung MakeTimeSec=117 (Beverage fixture) cho moi dinh dang (khong doi VS1.3).
- `StreetParams`: `MakeTimeSec` (thay FakeKitchenDelaySec), `ServiceModel {Fixed, Exponential(oracle CV=1), Erlang4(choi CV=0,5)}`, `DemandMode {D, S}`, `KitchenThetaTakeawayBps`, `MaxStaff`, INC-01 (cua so 10', >=3 bo, L_tol, clear 10', responseWindow 30), `TempStaffMinutes`.
- Combined: moi nhan vien = 1 server end-to-end (quay + bep); kitchen slots = servers. Split: OrderStation (so quay layout) giu t_ord roi nha; KitchenQueue slots = `KitchenSlots[store]` (c_kitchen) giu t_make; PrepStarted = DequeueNext (co the sau OrderPlaced); dong ho kien nhan chi dung o PrepStarted => FSM them canh WaitingPrep --BalkedInQueue--> Leaving (chi khi chua PrepStarted).
- INC-01 phai sinh: dem bo (BalkedInQueue + AbandonedWaiting + BalkedAtDoor{QueueTooLong}) trong 10 phut >= 3 => `IncidentStarted`(20) + `IncidentUpdated`(26, ma moi: bottleneck/severity); cua so 30 tick; mac dinh "khong lam gi"; ket thuc khi hang < L_tol lien tuc 10 tick => `IncidentResolved`(22) resolution 1 Player / 2 Auto (het cua so khong phan hoi) / 3 Expired (het hieu luc truoc khi co quyet dinh, hoac quan dong).
- INC-04: fault injector hazard theo ham bam `CounterRng.Hash(seed, Incident, (store<<8)|defIdx, tick) % 10^6 < 250ppm`, cooldown 120, duration/muc = mode co dinh (bang PertQuantile CHUA co => SPEC GAP, khong can cho injector). Tat o ban phat hanh (catalog + test `IncidentCatalog`).
- Don bay: `RespondIncident` (ADD_STAFF: KitchenSlots +1 hieu luc tick ke, het sau TempStaffMinutes) qua `SimulationKernel.EnqueueStreetResponse`. Chi phi L4 = VS1.7 (khong ghi so).
- Wire: ma 20 IncidentStarted, 22 IncidentResolved, 26 IncidentUpdated (MOI, cuoi bang); Snapshot them `incidents[]`; StreetState tag "STS3"; hello.rulesetVersion `vs1.5-d` / `vs1.5-s` (replay INC-01).
- Replay INC-01: `Inc01Scenario` (Beverage, thu Sau d=1,22 Eco 18.8.7, che do S Poisson + Erlang4, 1 nhan vien, I=360 [GIA DINH N_region=4 theo E-8]) -> `tests/golden/street/inc01.{events,snapshots}.jsonl`.

## Tien do

| # | Buoc | Trang thai | Ghi chu |
| :-: | :--- | :-: | :--- |
| 0 | Doc spec/code, chot thiet ke | DA XONG | |
| A1 | Domain.Kitchen: PrepTicket, KitchenQueue, OrderStation (+test) | DA XONG | KitchenQueueTests/OrderStationTests; tie-break 120 hoan vi |
| A2 | HourlyKitchenOracle + KitchenSlotsFormula + TPrepDineInSec (+test T7/T8-lite/T12/A-B) | DA XONG | HourlyKitchenOracleTests, StreetKitchenEngineTests (A/B) |
| B1 | StreetParams + StreetState (STS3) + FSM canh moi + StreetEngine (bep that, S-mode, service model, Split) | DA XONG | Sim.Tests 449 xanh (386 cu + 63 moi) |
| B2 | IncidentSystem (INC-01/INC-04) + IncidentCatalog + loader JSON (`config/streets/incidents.json`) | DA XONG | StreetIncidentTests 11 + IncidentCatalogLoaderTests 7 |
| C1 | Sua test cu cho khop, Sim.Tests xanh | DA XONG | 3 test cu doi (117/111 s, FSM 25 canh, Split 3 slot) + invariants StreetRig |
| D1 | Test moi: T6, T15, 15% balk, INC-01/04, tie-break, determinism | DA XONG | StreetKitchenOracleTests (+PHAT HIEN: Eco 3.2 thieu -1 o so mu => W_q Eco = rho x W_q dung) |
| E1 | Wire: StreetFrames incidents, StreetViewReducer C#, SliceRecorder + golden slice1 + inc01 + inc01_staff | DA XONG | StreetInc01GoldenTests, P-SNAP; golden sinh lai |
| F1 | JS: reducer/canon/timeline/incidents.js/scene/app/html/css + selftest | DA XONG | selftest 25/25 |
| F2 | Edge headless: selftest + street.html (<=60 draw call/60k tri) + anh chup INC-01 | DA XONG | 22 draw call, ~19,9k tam giac; da doc anh chup (the pull, vong nghen, tam giac !) |
| G1 | Spec `04` S20 (v0.11.5) cap nhat | DA XONG | |
| G2 | README muc VS1.5 + HANDOFF_VS1_5 + chay lai test sach | DA XONG | Sim 450, Demo 11, Gateway 6, Infrastructure 82 = 549 (ban sao sach) |

## Phat hien / quyet dinh phai nho (cap nhat 2026-11-25)

1. **Oracle W_q cua Economist (Eco 3.2 / 18.9.3 `rho^2/(1-rho) x t_prep` = 2,25 phut) SAI mot he so rho**: thieu "-1" o so mu Sakasegawa; = L_q x t_prep. W_q dung (P-K, M/M/1) = `rho/(1-rho) x t_prep` = 3,78 phut. Engine khop P-K (40 seed: 224,2 s vs 226,5 s) va mo phong tham chieu doc lap. Test dung P-K; so Eco nguyen van chi duoc IN. Tuong tu T15: cong thuc dong 25,1% la CAN TREN (bo qua phan hoi bo hang); engine/tham chieu = 14,3-14,4% (chenh 10,7 diem, ngoai dung sai +-5). => HANDOFF muc SPEC GAP, bao Economist.
2. INC-01 voi `L_tol = 4` va hang "nhin thay" (gom nguoi o quay): ~96% su co ket thuc `Expired` sau dung 10 tick (hang < 4 ngay sau khi co), chi ~4% song > 30 tick (`Auto`). Kich ban trinh dien dung `ForcedSeasonBps = 16.667` (I = 600, N_region = 2, [GIA DINH]), thu Sau d = 1,22, Erlang-4, che do S.
3. Bat bien FSM (5) mo rong: don da dat ma ve con cho bep (Split) het kien nhan => `BalkedInQueue` la su kien ket thuc don.
4. `Slice` golden se doi: hello.rulesetVersion, snapshot co `incidents`, takeaway make = 111 s (theta 0,95), STS3.

Luu y moi truong: KHONG dung `--no-incremental`/build Infrastructure.Tests trong `src/` khi Web.Host (PID 32308, cong 5173) dang chay (khoa apphost) => chay Infrastructure/Gateway/Demo/Sim tren ban sao sach `scratchpad/vs15copy` (robocopy src/config/tests/docs, bo bin/obj). Little's Law da dat (0,37%).
\nTOAN BO DA XONG (2026-11-25). Con lai: Tester nghiem thu, Economist tra loi SPEC GAP (HANDOFF muc 6), chu du an xem bang mat (muc 7).
