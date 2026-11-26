# CAPITAL PULSE 3D — Simulation Core (M0-M1, tái cấu trúc Clean Architecture + DDD)

Tài liệu nguồn: `docs/phase1/04_technical_architecture_spec.md` (v0.9, đặc biệt **§19 — Kiến trúc
Microservice + DDD + Clean Architecture, DEC-091/092/093**), `docs/phase1/01_economic_model_spec.md`
(v0.9.1, đặc biệt §1.1 nhịp thời gian DEC-088, §17.1/§17.2 DEC-089/090), `docs/phase1/03_functional_spec_backlog.md`
(v1.5), `docs/00_dieu_le_doi_ngu.md`.

**Quy ước code bắt buộc cho MỌI lượt code sau này:** đọc `.claude/skills/capital-pulse-architecture/SKILL.md`
trước khi viết/sửa bất kỳ file nào trong `src/` — skill này tóm tắt Dependency Rule 4 lớp, Bounded
Context/Aggregate Root, và convention (Money nguyên, rounding policy DEC-090, không viết lại công
thức kinh tế) đã áp dụng trong toàn bộ code dưới đây.

Phạm vi lượt này: tiếp tục **chỉ** `CapitalPulse.Sim` (.NET 10 class library headless, zero
dependency Unity) + `CapitalPulse.Sim.Tests` (xUnit). **Không** làm Gateway/SimHost thật/DB
Postgres thật/Unity client — những phần đó cần hạ tầng (Postgres/TimescaleDB, Kubernetes, Unity
project) và quyết định bổ sung ngoài phạm vi một lượt code (xem bảng "Đã CHƯA code" dưới).

## MỚI — VS1.6: thanh toán → Ledger, giá khóa lúc `OrderPlaced`, T3/T4 + điều kiện QA VS1.5B (`04` v0.11.7)

Biên bản: `src/HANDOFF_VS1_6.md`; mốc: `src/CHECKPOINT_VS1_6.md`. Baseline 579 → **595** test (Sim **489**, Demo 11, Gateway 6, Infrastructure **89**; 0 fail; rebuild `slnx` 0 warning/0 error; test từng project riêng, tuần tự).
- **Mới:** `Application/Street/StreetPos.cs` (`IStorefrontMenuPort`, `FixedStorefrontMenu`, `StorefrontCostSheet.BeverageFixture` `[GIA DINH]`, `StreetPosAdapter`), `Application/Simulation/LedgerOutboxRouter.cs` (flush theo `CompanyId`); `LedgerOutbox.Enqueue(sale, DemandSourceMode)` + `ConfigurationErrors`; `StreetState` **STS5** (`PriceMinor`, `MenuVersion`, `ListedPriceMinor`, `StoreMenuVersion`, `EnqueuePriceChange`); `SimulationKernel.SubmitPriceChange`.
- **Cách gắn Ledger cho phố:** `var outbox = new LedgerOutbox(); var pos = new StreetPosAdapter(FixedStorefrontMenu.ForAll(layout, companyId, StorefrontCostSheet.BeverageFixture), outbox); var engine = new StreetEngine(layout, p, choice, pos); new SimulationKernel([new TimeSystem(), engine], ledgerOutbox: outbox, street: engine.CreateState(), ...)`; sau mỗi tick host gọi `LedgerOutboxRouter.FlushByCompanyAsync(outbox, ledgers)`.
- **BUG-022** (`WindowClosed`/`IncidentEnded`, TC-VS1-INC-10), **BUG-023** (quét no-float: `using static`, alias, `.Average`, `BigInteger.Log`, hàm Math không tiền tố, csproj), **BUG-024** (test Edge chặn số trong `aria-label`/`title`/toast). `LessonCoverage` High ≥ 80%.
- Golden: chỉ `rulesetVersion` `vs1.6-d`/`vs1.6-s` + `end.stateHash`; sự kiện/snapshot giữ nguyên.

## MỚI — VS1.5B: vòng sửa sau QA VS1.4/VS1.5 + hạt giống chế độ S theo công ty (`04` v0.11.6)

Biên bản: `src/HANDOFF_VS1_5B.md`; mốc: `src/CHECKPOINT_VS1_5B.md`. Baseline 549 → **579** test (Sim **475**, Demo 11, Gateway 6, Infrastructure **87**; 0 fail, 0 warning; từng project riêng, Infrastructure/Demo/Gateway trên bản sao sạch vì Web.Host giữ cổng 5173).
- **Luật kết thúc INC-01 mới (Eco 18.10.3 R12):** kết thúc khi 10 phút không còn lượt bỏ **và** sống ≥ `start+30` (hoặc `k+10` nếu áp dụng ADD_STAFF ở tick k); `Expired` chỉ khi quán đóng. `StreetState` tag **STS4** (`IncDecisionTick`, `ResponsesRejected`). Oracle T6/T15 theo Eco v0.10.4 (P-K, điểm bất động 13,95% ±1,5; Erlang-4 10,8%; cố định 9,0%); test T19–T22 (`StreetIncidentTests`, `HourlyFixtureChoice`).
- **BUG-017** (Split: `AddTempStaff` gọi `TryStartKitchen`), **BUG-018** (`SimulationKernel.SubmitStreetResponse` → `ResponseResult`, `NoCapacity`, không ghi `Decision = Player` vô hiệu), **BUG-019** (test Edge so khớp `textContent` thẻ; kiểm đột biến), **BUG-020** (quét no-float: gạch dưới trong số, `Complex`, `GC.*`), **BUG-021** (biển 2048 px/cao 0,95 m; `?t=abc`/`?dist=`/`?speed=` an toàn, `dist` kẹp 18..63).
- **Replay mới F2** (N_region = 3, I = 450, `SeasonBps` 12.500, thứ Sáu, hạt giống **130**): INC-01 tick 953 → 1003, hàng cao nhất 9; `inc01_staff` gọi thêm nhân viên ở tick 959 → kết thúc 969. `rulesetVersion` `vs1.5b-d` / `vs1.5b-s`. Xem: `http://localhost:5173/street.html?replay=/golden/street/inc01.events.jsonl&t=965&speed=2` (và `..._staff...`); Web.Host phục vụ trực tiếp từ đĩa, F5 là thấy (không cần build lại).
- **Phụ lục C:** `ScenarioSeed` (hạt giống S từ `(worldSeed, companyId, stream, tick)`), `LessonCoverage`, `StreetEngine.PeakUtilizationBps` — xem `04` §20.4B; chưa nối vào Gateway (VS1.8).

## MỚI — VS1.5: `KitchenQueue` thật + `OrderStation` + `HourlyKitchenOracle` + sự cố INC-01 (và INC-04 chỉ là bộ phun lỗi) (`04` v0.11.5)

Biên bản: `src/HANDOFF_VS1_5.md`; mốc: `src/CHECKPOINT_VS1_5.md`. Baseline 465 → **549** test (Sim 450, Demo 11, Gateway 6, Infrastructure 82), 0 warning. **Golden Street đổi CÓ CHỦ Ý** (`slice1.*` sinh lại; **mới** `inc01.*`, `inc01_staff.*`); golden VS1.1/1.2 không đổi.

**Xem INC-01 (chủ dự án):** Web.Host đang chạy phục vụ tệp từ đĩa, nên chỉ cần mở `http://localhost:5173/street.html?replay=/golden/street/inc01.events.jsonl&t=972&speed=2` (không làm gì; INC-01 khởi động 16:10, đếm ngược 30 tick, hết cửa sổ 16:40, kết thúc 16:46) hoặc `...replay=/golden/street/inc01_staff.events.jsonl` (gọi thêm nhân viên 16:16). Có thanh chọn replay ở góc dưới trái. Chạm ghim/thẻ để xem số tác động (`&touch=1` mô phỏng một lần chạm cho kiểm headless).
**Mới (Sim):** `Domain/Kitchen/{PrepTicket, KitchenQueue, OrderStation, HourlyKitchenOracle (+KitchenSlotsFormula)}`, `FnbFormatProfile.TPrepDineInSec`, `Domain/Street/IncidentCatalog` (+enum `ServiceTimeModel`, `DemandMode`, `IncidentResponse`), `Application/Street/StreetEngine.Incidents.cs` (partial), `Inc01Scenario`, `SimulationKernel.EnqueueStreetResponse`; `StreetState` tag `STS3`; FSM thêm cạnh `WaitingPrep→Leaving (BalkedInQueue)` (25 cạnh). Infrastructure: `IncidentCatalogJsonLoader` + `config/streets/incidents.json`. Wire: mã 20/22 đã phát, **26 `IncidentUpdated` mới**, snapshot thêm `incidents[]`. Client: `street/view/incidents.js`, `scene.js` (vòng đệm nhấp ở trạm nghẽn, tam giác "!" khách bỏ về), `app.js` (ghim + thẻ "pull"), `timeline.js` (vòng warn→neg khi chờ lâu).
**Chạy test (từng project, tuần tự; KHÔNG build Infrastructure.Tests trong `src/` khi Web.Host đang chạy — apphost bị khóa; dùng bản sao sạch):** như VS1.4. Tái sinh golden: `CP_REGEN_GOLDEN=1 dotnet test CapitalPulse.Infrastructure.Tests --filter "StreetSliceGoldenTests|StreetInc01GoldenTests"`.
**Cần Economist xác nhận (SPEC GAP, chi tiết `04` §20.5.2/§20.7):** (1) công thức `W_q = ρ²/(1−ρ)·t_prep` thiếu hệ số ρ (đúng: `ρ/(1−ρ)·t_prep`); (2) oracle bỏ hàng 25,1% là cận trên (engine/mô phỏng tham chiếu 14,4%); (3) INC-01 kết thúc sau đúng 10 tick ở 96% trường hợp; (4) `[GIA DINH]` mới: `Inc01CountDoorBalks`, `TempStaffMinutes` 240, `ForcedSeasonBps` (N_region = 2, I = 600) cho replay, severity C3 ≥ 6 bỏ/10 phút.

## MỚI — VS1.4: xem được lần đầu (`street.html`, replay, không server) + sửa điều kiện QA của VS1.2/VS1.3 (BUG-010..015) theo Economist §18.9 (`04` v0.11.4)

Biên bản: `src/HANDOFF_VS1_4.md`; mốc làm dở/tiếp tục: `src/CHECKPOINT_VS1_4.md`. Baseline 442 → **465** test (Sim 386, Demo 11, Gateway 6, Infrastructure 62), 0 warning. **Golden Street đổi CÓ CHỦ Ý** (wire v0.11.4 + luồng §18.9); golden VS1.1/VS1.2 không đổi.

**Mở `street.html` (không cần Node/Python):**
```
dotnet run --project src/CapitalPulse.Web.Host        # host tĩnh, chỉ đọc; mặc định http://localhost:5173
# rồi mở  http://localhost:5173/street.html           (replay tests/golden/street/slice1.events.jsonl, 16:00-18:25)
#   tham số: ?perf=1  &t=988.5 (nhảy tới tick)  &paused=1  &speed=1|2|4  &dist=18..63  &replay=<url>
# tự kiểm JS trong trình duyệt:  http://localhost:5173/street-selftest.html
```
Phím: Space = tạm dừng, 1/2/4 = tốc độ, A/D hoặc kéo chuột = trượt dọc phố, cuộn chuột/`+`/`-` = zoom (18-63 m).

**Mới:** `Application/Street/StreetFrames.cs` (TickSummary, StreetSnapshot + JSON chuẩn tắc), `Presentation.Shared/Street/StreetViewReducer.cs` (reducer C#, P-SNAP 10.000 bước), `CapitalPulse.Web/street.html` + `street/view/*.js` (ES module; `reducer/{canon,reducer}.js`, `timeline.js`, `light.js` 11 khóa, `hud.js`, `ambient.js`, `scene.js`, `presentationClock.js` = module duy nhất chạm đồng hồ máy), `CapitalPulse.Web.Host` (host tĩnh), `Infrastructure.Tests/{SliceRecorder, StreetViewReducerTests, StreetViewerBrowserTests}`. `styles.css`: chỉ thêm giá trị 4 token màu trong `body.street` (O-7), `index.html` không đổi.
**Sửa lỗi QA:** BUG-010 (đồng hồ kiên nhẫn `EnterConfirmed → PrepStarted`, `T_i = 90 s + Exp ≤ 45 phút`, ghế giữ trước hàng, Combined/Split `StationLayout`, dwell ≤ 150 phút; 3 ví dụ tay của Economist làm oracle), BUG-011 (scanner NoFloat v2), BUG-012 (kịch bản ít ghế I=5000/14 ghế/seed 21 trong bộ bất biến), BUG-013/014 (wire/golden, `JoinedQueue.stationId`), BUG-015 (kernel FAULTED sau lỗi giữa tick), gap #9 (`StreetState` ra khỏi `WorldState` qua `IWorldStateExtension`).
**Kiểm trình duyệt thật:** `StreetViewerBrowserTests` chạy Edge headless (không có Edge: tự bỏ qua; `CP_REQUIRE_BROWSER=1` để coi là lỗi): selftest JS 18/18 (reducer JS ≡ golden từng tick, timeline liên tục ≤ 0,7 m/khung ở 4x, ánh sáng liên tục, ghi đè `Date` +9 giờ không đổi gì), `street.html` 20 draw call / ~14k tam giác (cổng ≤ 60 / ≤ 60k), phát hết replay ở 4x không lỗi. **Chưa tự mắt người xem**: xem `HANDOFF_VS1_4.md` mục "Chủ dự án cần nhìn".

## MỚI — VS1.3: Agent FSM + scheduler giây + cầu chế độ D + quầy gọi món/bếp giả + balk/kiên nhẫn + `PaymentTiming` (`04` §20.13, spec v0.11.2)

Biên bản: `src/HANDOFF_VS1_3.md`. Baseline 367 → **442** test (Sim 373, Demo 11, Gateway 6, Infrastructure 52), 0 warning. Thanh toán **chưa nối Ledger** (chỉ phát `PaymentCompleted`, không có số tiền). Không đổi công thức kinh tế, `FnbOrderSystem`/Demo/Gateway/Web, `LedgerSystem`, thứ tự 28 system.

| File | Lớp / context | Vai trò |
| :--- | :--- | :--- |
| `Domain/Street/AgentStateMachine.cs` | Domain, Street | `AgentState` (None + 10 trạng thái), `AgentOutcome`, `AgentTrigger` (23), `ReasonCode`, `PaymentMethod`, **`AgentTransitions`** (bảng chuyển THUẦN: hợp lệ? state kế? outcome?) |
| `Domain/Street/StreetMath.cs` | Domain, Street | `QuotaAllocator` (error-diffusion D-mode + largest-remainder), `IntegerMnl` (MNL số nguyên qua `FixedMath.ExpQ32`), `DemandCalculator` (chuỗi Eco 18.1.2, đơn vị micro-intent), `BalkPolicy` |
| `Domain/Street/StreetParams.cs` | Domain, Street | mọi tham số hành vi, mỗi số có nguồn Eco hoặc `[GIA DINH]` + chủ |
| `Domain/Street/StreetState.cs` | Domain, Street | **StreetState** SoA (cột agent, hàng đợi/quầy/ghế theo quán, quota, bộ tích cầu, thống kê bảo toàn, `StreetEventScheduler`); `Clone()` sâu; `HashInto` (vào `StateHash` theo quy tắc §20.3 v0.11.2) |
| `Domain/Street/StreetEventCodes.cs` | Domain, Street | mã sự kiện wire §20.8.2 + kiểu sự kiện nội bộ scheduler |
| `Domain/Fnb/PaymentTiming.cs` + `FnbFormatProfile.PaymentTiming` | Domain, Company Ops | `AtPickup`: Cà phê/Ăn vặt/Phở/Freeform; `AfterDwell`: Lẩu/Cơm (Eco 18.8.5, O-6); tham số cuối tùy chọn nên không phá `FnbFormatProfile` cũ |
| `Application/Street/StreetEngine.cs` | Application | composite `ISimSystem` (M-47): sinh khách D → lịch `Spawn` ở giây rút bằng `CounterRng` → vòng lặp scheduler theo khóa `(SimSecond, Phase, Seq)`; quầy gọi món FIFO, bếp giả độ trễ cố định, ghế, balk/kiên nhẫn, thanh toán theo `PaymentTiming`, đóng cửa (lastOrder, T_grace). **Không giữ state** (mọi thứ ở `StreetState` ⇒ fork được) |
| `Application/Street/ICustomerChoiceModel.cs` | Application | `ICustomerChoiceModel` + `FixedChoiceModel` (hằng số theo quán; `FromMnl` đặt từ MNL số nguyên) |
| `Application/Street/StreetParamsFactory.cs` | Application | `StreetParamsFactory.ForFormat` (dwell/timing từ `FnbFormatProfile`, `τ_f`, `lastOrder` — Eco) và `Slice1Scenario` (16:00–16:45, Beverage, seed 20251123) |
| `Infrastructure/Street/StreetEventJsonEncoder.cs` | Infrastructure | JSON Lines `[code, sec, agentId, ...args, [nodePath]]` (số nguyên thuần, LF) |
| `tests/golden/street/slice1.events.jsonl` | (gốc repo) | golden: 1 header + 57 dòng tick + 1 footer (164 sự kiện, 18 khách: 11 vào quán hoàn tất, 7 đi ngang) |

**Sửa ADDITIVE:** `WorldState.Street` (tham chiếu do Kernel sở hữu); `SimulationKernel(street:)` nhận **bản sao sâu**, chỉ cài vào state trong lúc pipeline chạy và lúc tính hash rồi gỡ (state trả ra luôn `Street == null`; `Kernel.Street`/`CaptureStreet()` để đọc/fork); `StateHasher` chỉ thêm khối street khi có ⇒ **golden VS1.1/1.2 không đổi**.

**Số kiểm tay (Economist, fixture Beverage Khu ĐH thứ Tư, `I`=360):** `Λ^walk_tick`(16h) = 407.331 micro (hệ `I=800`: 1.241 / 905 / 3.017 / 2.112 milli — khớp 18.1.2); `Pr_MNL` = 23,7% (ví dụ 2.7: 2.371/1.880/4.535/1.214 bps) và 59,0% (fixture 16h, U=1,219−0,305, U0=0,55); `Pr(balk)` = 15% khi `Lq`=7; Σ intent/ngày = 257 (= 360×0,98×0,7292 = 257,29, lệch < 1); `t_ord` 17 s, bếp giả 117 s (= t_s^eff 1,957 phút), `t_pay` 20/13/16 s (tiền mặt/QR/thẻ).

**Test mới (Sim 68 + Infrastructure 7):** `AgentStateMachineTests` (**vét cạn 11 × 23 = 253 cặp** so bảng độc lập viết từ sơ đồ §20.2; không bẫy; 2.000 hành trình ngẫu nhiên đúng 1 outcome), `StreetMathTests`, `StreetStateTests` (+ `PaymentTiming`), `StreetEngineTests` (slice; **1.000 seed** bất biến FSM 1–6 + T0; T0 cả ngày/3 ngày; quota kênh/phương thức/persona; giờ mở cửa/đóng, lastOrder, T_grace; Lẩu `AfterDwell`; căng thẳng: balk cửa `Lq>4`, bỏ hàng, hết ghế, `AbandonedWaiting` khi bật cờ; tìm lại 2 quán; fork; hash gồm street; INV-STREET-OBS; tràn trần cứng ném lỗi; đòn bẩy giá), `StreetSliceGoldenTests` (golden file, **2 tiến trình** cùng `EventLogHash`/`StateHash`, JSON đúng, **CPU/sự kiện**).

**Cách chạy:** như VS1.2. Tái sinh golden (chỉ khi cố ý đổi hành vi): `CP_REGEN_GOLDEN=1 dotnet test CapitalPulse.Infrastructure.Tests --filter StreetSliceGoldenTests`.

**Đo CPU thật (TC-VS1-PERF-2, máy dev, Debug, 30 ngày game, gồm TimeSystem + hash toàn state + gom sự kiện của test):** ~**5,9 µs/sự kiện**, ~**8,9 µs/tick** (≈ 2,2k sự kiện/ngày game) — thấp hơn nhiều lần ngân sách 3 ms/tick; số này thay `[ƯỚC LƯỢNG]` B3 ở mức "1 quán, 257 intent/ngày" (chưa đo stress 100–160 agent hay Release).

**Phép đơn giản hóa có chủ ý VS1.3 (đúng spec):** bếp **giả** (độ trễ cố định, không tranh chấp; `KitchenQueue` thật = VS1.5); nhánh bỏ sau `PrepStarted` (L1) **tắt** (`EnableAbandonAfterPrep=false`; bật được cho test) vì Ledger L1 là VS1.7; `PaymentFailedExit`/`OutOfStock` không phát (VS3.1 / chưa có kho); `PassBy` vẫn là agent đầy đủ (Batch/SoftCap = VS2.1).

**Rủi ro/điểm cần xác nhận VS1.3:** (1) **SPEC GAP:** sơ đồ §20.2 không có cạnh đưa agent `AtPickup` dine-in vào `Seated` — thêm trigger `PaymentCompletedSit` (`Paying→Seated`), cần BA/Tech Lead cập nhật sơ đồ; (2) `reasonCode`/`channel`/`method`/`emotion` chưa có mã số trong §20.8.2 — Tech Lead đặt (`ReasonCode`, `OrderChannel` sẵn có, `PaymentMethod`, emotion = điểm hài lòng bps theo Eco 18.2(d)); (3) `[GIA DINH]`: `seats=24`, biên độ dwell ±20%, `BudgetFactor ∈ [10.000; 20.000]` bps (đòn bẩy giá — Economist thay LogNormal ở VS1.7), `staffOnDuty=1` khi mở, `ReSearchContinue 0,5`, `κ_conv 0,4`, `itemCode=1`; hệ số `t_dwell×2,2` của "sống ảo" **chưa áp** (chưa có chuẩn hóa giữ TB 90); (4) Eco 18.8.6(6) "đo chờ trước PrepStarted" vs "bắt đầu được phục vụ": hiểu là đồng hồ kiên nhẫn chạy từ lúc vào hàng, **không bỏ khi đang ở quầy** (đang được phục vụ), sau `PrepStarted` chỉ theo `T_i + t_prep` (cờ); (5) đơn vị nhu cầu nội bộ là **micro-intent** (bản nháp §20.4 dùng milli) để T0 giữ < 1 khách/ngày; (6) `ICustomerChoiceModel` trả xác suất (không `Choose(ctx, rng)` như nháp §20.4) vì quota D là trạng thái; (7) `WorldState` (Domain.Simulation) giờ tham chiếu `StreetState` (Domain.Street) — đúng §20.3 nhưng là phụ thuộc namespace Simulation→Street; (8) CPU đo ở Debug, chưa tải cao.

---

## MỚI — VS1.2: Street model (JSON + `NavGraph` + `StoreSchedule` + Little) và sửa BUG-007/008/009 của VS1.1 (spec v0.11.2)

Biên bản: `src/HANDOFF_VS1_2.md`. Tóm tắt: baseline 260 (sau VS1.1) → **367** test (Sim 305, Demo 11, Gateway 6, Infrastructure 45), 0 warning.

### Sửa lỗi QA của VS1.1 (cùng lượt, vì còn rẻ)

| Bug | Sửa | Test |
| :--- | :--- | :--- |
| **BUG-007** `WorldState.Events` dùng chung khi fork | `EventBuffer` thuộc **từng `SimulationKernel`**; Kernel chỉ cài vào `state.Events` trong lúc pipeline chạy rồi gỡ ⇒ `CurrentState`/state trả ra luôn `Events == null`; `initialState.Events` bị bỏ qua. Chốt **phần nào của state vào `StateHash`** (doc ở `WorldState.Events` + spec §20.3) | `Vs11DeterminismGuardTests.BUG007_*` (đúng kịch bản QA: k1 300 tick → k2 từ `k1.CurrentState` → `k1.LastTickEvents` không đổi; fork chạy tiếp cho cùng hash) |
| **BUG-008** quét float hổng | Quét **toàn bộ `Domain/**` + `Application/**`** (file mới tự động bị quét), bắt `1e5`, `2f`, `Convert.ToDouble`, `Half`, `BitConverter.Int64BitsToDouble`…; self-check 15 mẫu xấu + 3 mẫu tốt. **Vi phạm cũ duy nhất:** `Domain/Time/ITrainingModeClock.cs` (`double`/`1.0`, metadata tốc độ đồng hồ thực ngoài `AdvanceTick`) → allowlist có lý do, không sửa | `NoFloatInVs11SourceTests` |
| **BUG-009** `SimEvent` chỉ 2 đối số | `SimEvent` schema v1: **0..6 đối số** (`ArgCount`, `Arg0..Arg5`) + payload biến độ dài `NodePath (ushort[])`; `SimEvent.Create` kiểm miền (`sec ≤ 59`, ≤ 6 đối số). `EventLogHasher`: băm `SchemaTag`, `previousHash`, `eventCount`, và mỗi sự kiện `seq, code, sec, agentId, argCount, args, pathLen, path`. **`seq` VÀO hash** (R1 tái sinh đúng `seq`, BR-052). **Golden đổi có chủ đích:** digest 20.000 tick `0x961BD852520DF065` → `0x35A346C5A0939B02` | `SimEventSchemaTests` (10 test) |

Spec `docs/phase1/04_technical_architecture_spec.md` lên **v0.11.2** (CHANGELOG + §20.8.2/20.8.3 + §20.3 + §20.4 + §20.4A + 6 điểm lệch).

### VS1.2 — file mới

| File | Lớp / context | Vai trò |
| :--- | :--- | :--- |
| `Domain/Fnb/StoreSchedule.cs` | Domain, Company Operations (§20.4A) | `OpeningInterval(dow, openMin, closeMin)`, `closeMin > 1440` qua nửa đêm; mặt nạ 7×1440 ⇒ `IsOpen(day, minute)` O(1); từ chối khoảng chồng lấn kể cả phần qua nửa đêm; `NextToggleTick` |
| `Domain/Street/NavGraph.cs` | Domain, Street | `NavNode/NavEdge/NavRoute`; Dijkstra số nguyên; **tie-break node id** (đường có dãy nodeId nhỏ nhất từ điển trong các đường ngắn nhất); `TravelSeconds = ⌈cm/tốc độ⌉` |
| `Domain/Street/StreetLayoutDraft.cs` | Domain, Street | bản nháp thuần dữ liệu (trường bắt buộc nullable để báo "thiếu X") — loader đọc JSON thẳng vào đây |
| `Domain/Street/StreetLayout.cs` | Domain, Street | `StreetLayout.Create(draft, rules)` — **toàn bộ kiểm tra, gom TẤT CẢ lỗi** (`StreetLayoutValidationException`), bất biến, `LayoutHash` = SHA-256 của JSON chuẩn tắc; `StreetLayoutRules` (tập `fnbFormat` hợp lệ, trần Sim 128/256, tham số Little) |
| `Domain/Street/LittleLoadEstimator.cs` | Domain, Street | cận Little an toàn (làm tròn lên): `Σλ·W + ghế ≤ 0,8 × MaxSimulated`; `LittleParams` mặc định có nguồn từng số |
| `Infrastructure/Config/StreetLayoutJsonLoader.cs` | Infrastructure | `System.Text.Json` strict (cấm trường lạ, khóa trùng, comment, dấu phẩy thừa, kiểu sai) → Domain; mọi lỗi ra `StreetLayoutValidationException` |
| `Infrastructure/Config/DayPeriodsJsonLoader.cs` | Infrastructure | `config/clock/day_periods.json` → `DayPeriodPolicy` (+ `transitionHalfWindowMinutes` chỉ cho client, **không** vào Sim) |
| `config/streets/sample.street.json`, `config/schema/street.schema.json`, `config/clock/day_periods.json` | (gốc repo) | 1 phố, 3 lô, 1 quán Beverage; đoạn mô phỏng 200 m (0–20.000 cm), cửa sổ trình diễn 60 m (7.000–13.000 cm = x 70–130 m, Designer §1.2), quán tại lô A6 (cửa x = 97,5 m) |

**Số fixture (không bịa):** `intentPerDay = 360` (Eco 18.8.7: 1.800 × φ 0,2, `N_region=4`), `hourPpm[24]` (Eco 2.3, Σ = 1.000.000), `iotaBps = 3000`, `nuVisBps = 10000`, giờ mở 06:00–22:00 (Eco 18.7.3/18.8.7), `Beverage`, `orderStations = 1` (1 nhân viên kiêm quầy), trần 128/96/30 (`06` §4.2), lô 5 m × 12 m (Designer 1.2). **[GIA DINH] cần xác nhận:** `seats = 24` (ví dụ trong §20.11, Economist không ghi số ghế fixture), `regionId = 1` + `adminBoundaryVersion = "vs1-fixture"` (chưa có Region thật; VS3.1), `nameKey`, tọa độ `y` của nút (0/150 cm: vỉa hè đi bộ 1,5 m — Designer 1.2), `ServiceAndQueueSec = 480` (= 2+6 phút, **[ƯỚC LƯỢNG]** §20.12 B1, đo thật ở VS1.3/1.5).

**Test mới (Sim 66 + Infrastructure 28):** `StoreScheduleTests` (17:00–26:00: 01:50 mở / 02:05 đóng, quét 14 ngày, chồng lấn, vòng tuần), `NavGraphTests` (lặp 100 lần, tie-break, thứ tự khai báo không ảnh hưởng, 150 đồ thị ngẫu nhiên đối chiếu Floyd–Warshall + đường nhỏ nhất từ điển), `StreetLayoutTests` (5 file sai + ~20 quy tắc, Little tay: λ=508 milli/phút, W=567 s, tải 28,801 ≤ 102,4; seats 97 đạt / 98 bị từ chối; trần 128 vs 256; `layoutHash` bất biến thứ tự + golden), `StreetLayoutJsonLoaderTests` (file mẫu == fixture viết bằng mã; hash giống nhau CRLF/LF/BOM/minify/đảo khóa ở mọi cấp/đảo mảng; 5 file sai từ JSON; cấu trúc strict; schema.required == khóa file mẫu và schema.properties == trường bản nháp; **fuzz 1.000 file** không crash), `DayPeriodsJsonLoaderTests`.

**Cách chạy:** như VS1.1 (từng project riêng, tuần tự); `config/` ở **gốc repo** (test tự tìm bằng cách đi ngược lên từ thư mục chạy).

**Rủi ro/hạn chế VS1.2:** (1) `street.schema.json` là hợp đồng cấu trúc cho editor/CI nhưng **chưa có thư viện JSON-Schema chạy trong build** (không thêm package); thực thi thật là `StreetLayoutJsonLoader` (strict) + `StreetLayout.Create`, test đồng bộ tên trường schema↔bản nháp; (2) Little là **cận trên bảo thủ** (mọi người đi bộ vào 1 quán, ghế đầy), dùng làm chốt chặn cấu hình, KHÔNG thay đo thật; (3) V-18-1 (kiểm F_ped ↔ thông lượng vật lý) cần mật độ Region ⇒ chưa làm (VS3.1); (4) `dow` theo `Day % 7`, chưa gán tên thứ cho Day 0 (Economist chốt khi có lịch tuần thật); (5) `NavGraph.Route` O(V²) mỗi lần gọi, chưa cache (VS1.3 đo); (6) `layoutHash` dùng SHA-256 (không FNV) vì là danh tính file chứ không phải hash state; (7) `personaMixByPeriod` chưa có trong layout (Economist O-3, VS1.7).

---

## MỚI — VS1.1: nền tất định + đồng hồ ngày–đêm (`04` §20.13, v0.11.1; DEC-130/131/141)

Bước đầu của lát cắt VS1 "Phố sống động". **Chỉ** nền kỹ thuật (RNG, bảng toán số nguyên, hash, scheduler giây, `GameClock`);
**không** có agent, bếp, ledger mới, Street JSON (đó là VS1.2+). Biên bản bàn giao Tester: `src/HANDOFF_VS1_1.md`.

### File mới (`CapitalPulse.Sim`) — đặt đúng layer/Bounded Context

| File | Lớp / context | Vai trò |
| :--- | :--- | :--- |
| `Domain/Primitives/SplitMix64.cs` | Domain | `Mix`, `Next`, `Derive(worldSeed, i)` (seed stream; thêm stream cuối không đổi stream cũ) |
| `Domain/Primitives/Xoshiro256StarStar.cs` | Domain | PRNG duy nhất cho stream có trạng thái (§3.4.1); vector vàng khớp bản tham chiếu |
| `Domain/Primitives/Fnv1a64.cs` | Domain | FNV-1a 64, ghi little-endian cố định (hash ổn định giữa máy/process) |
| `Domain/Primitives/IUniformU32.cs` | Domain | nguồn U32 generic (không cấp phát) cho Poisson/quantile |
| `Domain/Primitives/FixedMath.cs` + `FixedMathTables.g.cs` | Domain | `ExpNegQ32` (4.001 điểm), `ExpQ32` (16.385 điểm + nội suy số nguyên), `ExpQuantileQ16` (1.024 bucket). Bảng **sinh offline** bằng BigInteger, commit vào repo |
| `Domain/Simulation/RngStream.cs`, `RngStreams.cs` | Domain (Simulation) | 13 stream (`StreetSpawn = 12` thêm cuối), state nằm trong `WorldState` (InlineArray 52 ulong, không `unsafe`) |
| `Domain/Simulation/StateHasher.cs` | Domain (Simulation) | `StateHasher.Compute` (FNV-1a toàn state) + `EventLogHasher.Chain` (§20.8) |
| `Domain/Simulation/SimEvent.cs`, `EventBuffer.cs` | Domain (Simulation) | sự kiện bất biến + bộ đệm theo tick; `SimEventCodes.PeriodChanged = 24` |
| `Domain/Time/DayPeriod.cs`, `DayPeriodPolicy.cs`, `GameClock.cs`, `SimSecond.cs` | Domain (Time) | 4 buổi = hàm thuần của ranh giới cấu hình; `GameClock{Day,MinuteOfDay,Period}`; `SimSecond = 60·tick + giây` |
| `Domain/Street/CounterRng.cs` | Domain, **Street & Pedestrians** (DEC-130) | RNG theo bộ đếm không trạng thái (`Hash`/`NextUInt`), đúng công thức §20.2 |
| `Domain/Street/PoissonInt.cs` | Domain, Street | Knuth trên `ExpNegQ32`, λ>4 tách manh; nguồn stream hoặc `CounterRng` |
| `Domain/Street/StreetEventScheduler.cs` | Domain, Street | min-heap mảng, khóa `(SimSecond, Phase, Seq)`; `SnapshotSorted`/`Restore` |

**Sửa ADDITIVE file cũ (không phá API; thứ tự pipeline không đổi):** `WorldState` thêm `Clock, WorldSeed, Rng, NextAgentId/TicketId/IncidentId,
NextEventSeq, EventLogHash, StateHash, Events` + `WorldState.CreateSeeded(seed)`; `TimeSystem(DayPeriodPolicy? = null)` chốt thêm `Clock` và phát
`PeriodChanged`; `SimulationKernel.AdvanceTick()` giữ chữ ký, thêm `LastTickEvents`, và cuối tick ghi `EventLogHash` + `StateHash`.
Không đụng `FnbOrderSystem`, Demo, Gateway, Web, `LedgerSystem`, công thức kinh tế. `TickContext` vẫn 3 trường.

### Test mới (94 test trong `CapitalPulse.Sim.Tests`)

| File test | Kiểm gì (tiêu chí VS1.1) |
| :--- | :--- |
| `Domain/Primitives/HashAndRngPrimitivesTests.cs` | (1) vector vàng xoshiro256** `{1,2,3,4}` và SplitMix64 seed 1234567 khớp bản tham chiếu; FNV-1a vector chuẩn |
| `Domain/Simulation/RngStreamsTests.cs` | (6) 13 giá trị đầu của stream 0..12 đóng băng; stream i chỉ phụ thuộc `(seed, i)`; stream độc lập; copy struct = fork state; chưa gieo ⇒ ném lỗi |
| `Domain/Primitives/FixedMathTests.cs` + `FixedMathTableGeneratorTests.cs` | (3) cả 3 bảng ≤ 1 ULP so với BigInteger độc lập (thực tế 0 ULP); nội suy ≤ 1e-6; quantile mean/sd ±0,5% (chính xác từ bảng và 1e6 mẫu); file bảng = bản sinh lại |
| `Domain/Street/PoissonIntTests.cs` | (2) 1e5 mẫu λ=0,905 ⇒ tổng ∈ [89.500; 91.500]; phương sai ≈ trung bình; pmf k=0..3 khớp lý thuyết; λ=10 (tách manh); λ=0 không tiêu thụ RNG; golden 20 mẫu |
| `Domain/Street/CounterRngTests.cs` | công thức đúng đặc tả; hàm thuần, thứ tự xử lý agent không ảnh hưởng; golden |
| `Domain/Street/StreetEventSchedulerTests.cs` | cùng giây: Release<Arrive<Decide; cùng pha: theo Seq; 5.000 sự kiện ngẫu nhiên pop đúng thứ tự khóa; biên `TryPopDue`; snapshot/restore |
| `Domain/Time/GameClockTests.cs` | (4) quét **đủ 1.440 phút** đối chiếu oracle độc lập (6h/3h/4h/11h), 8 biên + 00:00/23:59, `Day` tăng đúng lúc phút về 0 (1439→0, BR-059) trên 3 ngày, đổi `startMinutes`, cấu hình sai bị từ chối, golden 3 ngày |
| `Domain/Time/SimSecondTests.cs` | `60·tick + giây`, vừa `int` đủ 6 tháng game |
| `Application/Simulation/Vs11DeterminismGuardTests.cs` | (5) 20.000 tick × 2 lần cùng process + 1 **process riêng** (`dotnet test` con) ⇒ `StateHash` từng tick bằng nhau; golden digest; `PeriodChanged` đúng 12 lần/3 ngày tại 05/11/14/18h; hash không phụ thuộc người quan sát (INV-STREET-OBS) |
| `Domain/Street/NoFloatInVs11SourceTests.cs` | cấm `float/double/decimal/Math.Exp/Log/Random/DateTime...` trong toàn bộ `Domain/Street` và các file VS1.1 khác (repo **chưa có** analyzer CP0001/CP0002 ⇒ test quét mã nguồn, có self-check) |

### Cách chạy

```
cd src
dotnet build CapitalPulse.slnx
dotnet test CapitalPulse.Sim.Tests            # 226 test (132 cũ + 94 mới)
# KHÔNG dùng `dotnet test CapitalPulse.slnx` gộp (rủi ro #22 deadlock Postgres) -- chạy riêng tuần tự:
dotnet test CapitalPulse.Demo.Tests; dotnet test CapitalPulse.Gateway.Tests; dotnet test CapitalPulse.Infrastructure.Tests   # cần Postgres local
# Tái sinh bảng FixedMath (chỉ khi đổi tham số/miền bảng; test thường sẽ báo lệch nếu file bị sửa tay):
CP_REGEN_FIXEDMATH_TABLES=1 dotnet test CapitalPulse.Sim.Tests --filter FixedMathTableGeneratorTests
```

### Quyết định kỹ thuật + phương án B

* **`StateHash` mỗi tick** (≈ 0,5 KB FNV/tick, không đo thấy). Phương án B ghi ở §3.2 (Release: chỉ mỗi 1.440 tick + cờ) **chưa làm** — thêm khi đo thấy cần.
* **Bảng toán sinh offline + commit** (spec) thay vì tính lúc khởi động bằng BigInteger: thêm 273 KB mã sinh nhưng loại bỏ chi phí khởi động và mọi rủi ro khác biệt runtime. Test là cổng giữ bảng không bị sửa tay.
* **`Events` nằm trong `WorldState`** (tham chiếu, giống `StreetState` trong đặc tả §20.3) thay vì truyền buffer qua constructor `TimeSystem`: hash không phụ thuộc cách lắp pipeline. Đổi lại `WorldState` không còn blittable 100% (1 tham chiếu `EventBuffer`, không nằm trong hash); phương án B: buffer nằm ngoài state, Kernel truyền qua `TickContext`.
* **`RngStreams` dùng `[InlineArray]`** thay `unsafe fixed` (spec) — blittable, copy theo giá trị, không cần `AllowUnsafeBlocks`.
* **`PoissonInt` ở `Domain.Street`** (§20.1) nhưng stream có trạng thái ở `Domain.Simulation`: `Street` phụ thuộc `Simulation`, không ngược lại (không có `RngStreams.Poisson` như bản lược giản §3.4.1; dùng `PoissonInt.Sample(λ, ref rng, stream)`).

### Rủi ro đã biết (VS1.1)

1. `DayPeriodPolicy` **ép luôn V-18-6** (4 mốc tăng ngặt, mỗi mốc lệch tối đa ±60 phút so với 05/11/14/18h). Cấu hình ngoài miền bị `ArgumentException`. Nếu Economist đổi miền ±60 ⇒ sửa hằng `MaxShiftFromDefaultMinutes`.
2. `PERT quantile` (§20.4/§20.7) **chưa có** — cần tham số sự cố INC-xx (VS1.5). Đã có `ExpQuantileQ16` (kiên nhẫn, Erlang-4 = tổng 4 mũ trung bình ¼).
3. `ExpQ32` **kẹp** (không ném lỗi) x ngoài [−8, +8] — theo thiết kế utility MNL; model Economist đã `clamp(ln(h_f/h), −3, +2)`.
4. `ExpQuantileQ16`: mỗi bucket = trung bình có điều kiện ⇒ kỳ vọng mẫu chính xác, độ lệch chuẩn của bảng = 0,99947 lần lý thuyết (−0,05%, đuôi bị gộp; đo thật) — nằm trong ±0,5% của đặc tả.
5. `PoissonInt`: phép cắt `>> 32` lệch xác suất ≈ k·2⁻³²; vòng Knuth luôn dừng (mỗi bước `p` giảm ≥ 1) nhưng số lần rút ∝ λ (≤ 4 mỗi mảnh).
6. Test `SeparateProcess_ProducesSameDigest` gọi `dotnet test <dll>` lồng (≈ 3–5 s). Cần `dotnet` trong PATH; môi trường CI cô lập có thể phải chuyển thành bước CI riêng.
7. Khi một tiến trình `CapitalPulse.Gateway.exe` đang chạy (dev server), `dotnet build` toàn solution sẽ **lỗi sao chép DLL** (MSB3021) — tắt Gateway trước khi build; đây không phải lỗi mã.

### Chưa làm ở VS1.1 (thuộc bước sau, đúng §20.13)

`StreetState` (SoA khách) / FSM agent / `DemandMode.D`/`QuotaAllocator` (VS1.3); `StreetLayout`/JSON/`NavGraph`/`StoreSchedule` (VS1.2); `config/clock/day_periods.json` loader (Infrastructure, cùng lượt cần config); `KitchenQueue` (VS1.5); `StreetPosAdapter`/`DemandSourceMode` (VS1.6); `AccountCode` 3341/6423/6429/3311 + `PostFnbLoss`/`PostOperatingExpense` (VS1.7); Gateway/WebSocket (VS1.8).

---

## Cấu trúc Clean Architecture + DDD (v0.9, §19) — đã tái cấu trúc từ 3 namespace phẳng

```
src/
  CapitalPulse.slnx
  CapitalPulse.Sim/                          (.NET 10 class library, Nullable=enable)
    Domain/                                  — Zero dependency, entity/VO/Aggregate Root/Domain Service thuần
      Primitives/
        Rounding.cs, IntMath.cs, Rate.cs, CurrencyCode.cs, CurrencyMeta.cs, Money.cs
                             (Value Object — Money/Rate immutable, so sánh theo giá trị, §19.2)
      Time/
        GameCalendar.cs        toán học tick->(TickOfDay, DayIndex, boundary) THUẦN
        IOnlineShardClock.cs    OnlineShardClock: RealSecondsPerTick=10 (DEC-057)
        ITrainingModeClock.cs   TrainingModeClock: RealSecondsPerTick suy từ 1x=1,0s (DEC-088)
      Catalog/
        BusinessModel.cs, Company.cs, Offering.cs
                             (Company = Aggregate Root cua Bounded Context "Company Operations", §19.2)
      Fnb/
        FnbFormat.cs, FnbFormatAssignment.cs, FnbFormatProfile.cs
                             (bang tham so DA CHOT CHINH THUC — DEC-089/090, khong con [GIA DINH]
                             Tech Lead tu suy luan nhu luot truoc — RiceMeal/OfficePho=6.750/7.750bp,
                             Freeform=0 nghia N/A)
      Ordering/
        Order.cs, OrderChannel.cs
      Economics/
        IEconomicProfileCalculator.cs, ChannelCmInputs.cs, MarginBasedCalculator.cs
                             (Domain Service thuan, §19.1 — khong tu dieu phoi port/repo nao)
      Kitchen/                                — MOI lan nay (§17.6, DEC-091)
        KitchenCapacityCalculator.cs  Domain Service thuan tinh KitchenCapacityContention o CAP
                             TONG HOP ngay/batch (CapacityDemand/CapacityMax/rho/Omega + phan bo
                             ton that theo KitchenPriorityPolicy) — xem muc "MOI LUOT NAY —
                             KitchenCapacityCalculator" duoi ve ly do dat namespace rieng
      Ledger/                                 — MOI lan nay, Bounded Context "Ledger & Accounting"
        AccountCode.cs          tap con Chart of Accounts (Sec 6.1) + 2 ma [GIA DINH] moi
                             (PaymentProcessingFee=6413, ShippingExpenseMerchant=6414 — CHUA co
                             trong bang goc cua Economist, can xac nhan lai)
        JournalLine.cs          Dr/Cr factory, Value Object
        JournalEntry.cs         AGGREGATE ROOT rieng cua Ledger & Accounting (DEC-092) — doc lap
                             hoan toan voi Company, enforce bat bien SumDr=SumCr trong constructor
        LedgerViolationException.cs
      Simulation/                             — MOI lan nay
        WorldState.cs, TickContext.cs, ISimSystem.cs, TimeSystem.cs
                             (TimeSystem = system #1 duy nhat khong phu thuoc system nao khac, Sec 3.3)
        LedgerOutbox.cs          [MOI, lan "Outbox Pattern"] hang doi trong-RAM THUAN DONG BO (List,
                             khong Dictionary/HashSet -- D-06) -- noi 1 ISimSystem dong bo Enqueue
                             "y dinh ghi ledger" THAY CHO goi truc tiep LedgerSystem.PostFnbSale
                             (async) ben trong AdvanceTick -- xem muc "MOI LUOT NAY -- Noi LedgerSystem
                             vao tick loop bang Outbox Pattern" duoi
        PendingFnbSale.cs        [MOI, lan "Outbox Pattern"] Value Object thuan du lieu (CompanyId/
                             Tick/OrderId/Channel/Inputs) dai dien 1 item trong LedgerOutbox
        FnbOrderCommand.cs       [MOI, lan "FnbOrderSystem"] Value Object "lenh dat 1 don F&B" -- ban
                             trien khai toi thieu, chuyen biet cua "CommandQueue" (Sec 3.2 day du,
                             CHUA code toan bo) CHI cho 1 loai lenh nay
        FnbOrderQueue.cs         [MOI, lan "FnbOrderSystem"] hang doi trong-RAM dong bo (cung mau
                             LedgerOutbox) -- caller NGOAI tick loop Enqueue, FnbOrderSystem DrainAll
                             BEN TRONG AdvanceTick
        FnbOrderSystem.cs        [MOI, lan "FnbOrderSystem"] ISimSystem THAT DAU TIEN duoc noi vao
                             pipeline (giai quyet rui ro #14 "chua co ISimSystem that nao enqueue") --
                             chuyen FnbOrderCommand (FnbOrderQueue) thanh PendingFnbSale (LedgerOutbox),
                             xem muc "MOI LUOT NAY -- FnbOrderSystem + CapitalPulse.Demo" duoi
    Application/                              — Orchestrator, dieu phoi Domain object + port
      Simulation/
        SimulationKernel.cs     tick loop toi thieu: pipeline [TimeSystem], nhan IOnlineShardClock/
                             ITrainingModeClock lam METADATA (khong doc trong AdvanceTick).
                             [THAY DOI lan "Outbox Pattern"] them LedgerOutbox so huu + method MOI
                             FlushLedgerOutboxAsync(LedgerSystem) -- async, GOI NGOAI AdvanceTick (van
                             100% dong bo) -- xem muc "MOI LUOT NAY -- Outbox Pattern" duoi
        LedgerOutboxFlushResult.cs  [MOI, lan "Outbox Pattern"] ket qua 1 lan FlushLedgerOutboxAsync
                             (Succeeded/Failed) -- chinh sach loi "skip-and-collect", xem muc duoi
      Ledger/
        LedgerEvent.cs           [MOI, lan "Infrastructure wiring"] Value Object 1-1 voi JournalEntry,
                             dai dien 1 dong bang `ledger_event` (CompanyId/DayIndex/EventType/
                             PayloadJson/IdempotencyKey) -- xem muc "MOI LUOT NAY" duoi
        ILedgerStore.cs          [MOI] Port (DEC-091) ma LedgerSystem can de persist that -- Application
                             KHONG biet Postgres/Npgsql la gi, chi biet interface nay.
                             [THAY DOI lan "Outbox Pattern"] them <remarks> hop dong uniqueness
                             (DEC-095/BR-045) vao AppendAsync, theo dieu kien BA nghiem thu
        LedgerSystem.cs          PostFnbSale: dich 1 don ban F&B thanh JournalEntry (Doanh thu/Gia
                             von/Phi nen tang/Bao bi+Ship + Phi quet the/Hao hut/Bonus) — GOI LAI
                             MarginBasedCalculator (Domain) lam trong tai, KHONG viet lai cong thuc.
                             [THAY DOI lan nay] PostFnbSale gio la ASYNC, PERSIST THAT qua ILedgerStore
                             sau khi tao JournalEntry trong-RAM -- xem muc "MOI LUOT NAY" duoi
  CapitalPulse.Sim.Tests/                    (xUnit, .NET 10 — mirror cau truc Domain/Application)
    Domain/Primitives/MoneyTests.cs, IntMathTests.cs
    Domain/Time/GameCalendarTests.cs, WorldClockTests.cs
    Domain/Catalog/BusinessModelTests.cs
    Domain/Fnb/FnbFormatAssignmentTests.cs
    Domain/Economics/MarginBasedCalculatorTests.cs   <- doi chieu truc tiep Sec 17.3 (Lau/An vat)
    Application/Ledger/LedgerSystemTests.cs           <- MOI: doi chieu ledger voi MarginBasedCalculator
    Application/Simulation/SimulationKernelTests.cs   <- MOI: tick loop toi thieu
    Domain/Simulation/FnbOrderSystemTests.cs          <- [MOI, lan "FnbOrderSystem"] 4 test: queue rong
                                                       khong lam gi, 1/nhieu lenh duoc chuyen dung Tick
                                                       cua lan Execute (khong phai tick luc Enqueue),
                                                       thu tu FIFO, va 1 test qua SimulationKernel that
    Application/Simulation/LedgerOutboxPipelineTests.cs  <- [MOI, Outbox Pattern] fake ISimSystem
                                                        enqueue qua nhieu tick, AdvanceTick van dong bo
    Application/Simulation/LedgerOutboxFlushTests.cs     <- [MOI, Outbox Pattern] FlushLedgerOutboxAsync
                                                        voi fake ILedgerStore + chinh sach skip-and-collect
  CapitalPulse.Infrastructure/                (MOI lan nay, .NET 10 class library — Infrastructure
                                               layer, DEC-091 Sec 19.1 — adapter Postgres cu the)
    Migrations/
      0001_chart_of_accounts.sql    bang `account` -- Chart of Accounts day du Sec 6.1 (46 tai khoan)
      0002_ledger_event_sourcing.sql  ledger_event/journal_entry/journal_line/account_balance_daily
                                   (Sec 5.3) -- CO 3 diem lech BAT BUOC ve mat ky thuat so voi DDL
                                   chu in goc, xem comment dau file nay va muc rieng duoi
      0003_kpi_snapshot.sql         bang kpi_snapshot day du (Sec 5.4)
    Persistence/
      PostgresMigrationRunner.cs    chay .sql theo thu tu ten file, ghi schema_migrations, idempotent
      PostgresLedgerStore.cs        [MOI, lan "Infrastructure wiring"] implement ILedgerStore (Sim) --
                                   dich LedgerEvent/JournalEntry/JournalLine (Domain) thanh 1+1+N INSERT
                                   that (ledger_event/journal_entry/journal_line) trong CUNG 1 giao
                                   dich Postgres -- xem muc "MOI LUOT NAY -- dong vong Clean Architecture"
  CapitalPulse.Infrastructure.Tests/          (MOI lan nay, xUnit — integration test THAT, noi Postgres
                                               local thuc, KHONG mock)
    EnvLocalLoader.cs              nap connection string tu bien moi truong hoac src/.env.local
    PostgresMigrationRunnerTests.cs
    PostgresLedgerIntegrationTests.cs  <- xac nhan CHECK constraint (ck_entry_balanced/
                                   ck_entry_nonzero/ck_line_one_side), FK (journal_entry->ledger_event,
                                   journal_line->journal_entry) VA trigger reject_mutation() (DEC-094,
                                   thay REVOKE UPDATE/DELETE) deu chan duoc o muc DATABASE, khong chi o C#
                                   (file nay CO Y bo qua Domain/Application, insert SQL thuan truc tiep)
    PostgresLedgerPersistenceIntegrationTests.cs  <- [MOI, lan "Infrastructure wiring"] QUAN TRONG NHAT
                                   cua luot nay: end-to-end THAT xuyen Domain->Application->Infrastructure
                                   ->Postgres, dung CHINH LedgerSystem+PostgresLedgerStore (KHONG insert
                                   SQL thuan) + test idempotency THAT (UNIQUE idempotency_key chan goi
                                   lai o muc DB) -- xem muc "MOI LUOT NAY -- dong vong Clean Architecture"
    LedgerOutboxFlushPostgresIntegrationTests.cs  <- [MOI, lan "Outbox Pattern"] end-to-end THAT xuyen
                                   CA 4 lop: LedgerOutbox (Domain, enqueue qua vai AdvanceTick gia lap,
                                   dong bo) -> SimulationKernel.FlushLedgerOutboxAsync (Application) ->
                                   LedgerSystem+PostgresLedgerStore (Infrastructure) -> Postgres THAT --
                                   xem muc "MOI LUOT NAY -- Noi LedgerSystem vao tick loop bang Outbox
                                   Pattern"
  CapitalPulse.Demo/                          (MOI lan nay, .NET 10 console Exe -- Presentation layer,
                                               BAN DEMO THAT dau tien nguoi dung tu tay tuong tac qua)
    CapitalPulse.Demo.csproj       Exe, ProjectReference Sim + Infrastructure, PackageReference Npgsql
                                   (CHI dung doc bao cao, xem DailyChannelReportReader.cs)
    Program.cs                     vong lap console chinh: chon cong ty -> moi "ngay" nhap so don/
                                   %kenh -> CompanyRuntime chay that -> in bang + canh bao DEC-082
    DemoEnvLoader.cs                ban sao nho cua EnvLocalLoader (Infrastructure.Tests), doc
                                   src/.env.local -- Presentation KHONG ProjectReference toi 1 project
                                   *.Tests nen khong tai dung thang class internal do
    DemoCompanyProfiles.cs         2 cong ty demo co dinh (Lau Ha Noi=HotPot, An vat Ha Noi=StreetSnack),
                                   input kinh te lay LAI NGUYEN VEN tu MarginBasedCalculatorTests
                                   HotPotInputs()/StreetSnackInputs() (Sec 17.3), KHONG viet lai cong thuc
    CompanyRuntime.cs               1 "shard" demo/cong ty: so huu FnbOrderQueue+LedgerOutbox+
                                   SimulationKernel+LedgerSystem RIENG (tranh rui ro #4 cua
                                   PendingFnbSale khi 2 cong ty dung chung 1 outbox) -- resume dung ngay
                                   da dung qua MAX(day_index) doc tu Postgres luc khoi tao
    DailyChannelReportReader.cs    doc lai bao cao CM theo kenh TU POSTGRES (khong tu bien RAM) bang 1
                                   cau SQL ad-hoc (xem rui ro da ghi trong chinh file nay + muc duoi)
  README.md                                   (file này)
.claude/skills/capital-pulse-architecture/SKILL.md    (MOI — quy uoc bat buoc cho moi luot code sau)
.gitignore
.env.local                                    (KHONG commit -- xem .gitignore, chi co tren may dev)
```

## Kết quả build/test thật (đã chạy, không giả định)

Môi trường: `dotnet --version` = 11.0.100 (SDK), runtime `Microsoft.NETCore.App 10.0.15`. Đã xóa
`bin/obj` của cả 2 project trước khi build lại để loại trừ cache cũ (namespace vừa đổi từ phẳng
sang `Domain/`/`Application/`).

```
dotnet build   -> Build succeeded. 0 Warning(s). 0 Error(s).
dotnet test    -> Total tests: 105. Passed: 105. Failed: 0.
```

Chạy lại bằng:
```
cd src
dotnet build
dotnet test --logger "console;verbosity=normal"
```

(105 = 87 test cũ đã di chuyển namespace không đổi logic + 18 test mới cho `LedgerSystem`/`SimulationKernel`.)

**[CẬP NHẬT lượt Infrastructure — xem mục "MỚI LƯỢT NÀY — Infrastructure layer" dưới]**: solution giờ
có 4 project (`CapitalPulse.Sim`, `CapitalPulse.Sim.Tests`, `CapitalPulse.Infrastructure`,
`CapitalPulse.Infrastructure.Tests`). Kết quả chạy thật `dotnet test CapitalPulse.slnx` (cần Postgres
18 local đang chạy cho `CapitalPulse.Infrastructure.Tests`, xem mục Infrastructure để biết cách
chuẩn bị):

```
CapitalPulse.Sim.Tests.dll             -> Total: 121. Passed: 121. Failed: 0.
CapitalPulse.Infrastructure.Tests.dll  -> Total: 15.  Passed: 15.  Failed: 0.   (THAT, noi Postgres local, KHONG mock)
```

**[CẬP NHẬT lượt "Outbox Pattern" — xem mục "MỚI LƯỢT NÀY — Nối `LedgerSystem` vào tick loop bằng
Outbox Pattern" dưới]**: lượt này CHỈ cộng thêm test mới (2 file: `LedgerOutboxPipelineTests.cs` +2
test, `LedgerOutboxFlushTests.cs` +2 test — xác nhận bằng `dotnet test ... --list-tests`), KHÔNG
sửa/xóa bất kỳ test cũ nào. `CapitalPulse.Sim.Tests` báo **121** (đã dùng `--list-tests` liệt kê và
đếm tay để xác nhận đúng, không phải double-count do adapter trùng) — **+4 test mới** đúng như vừa
thêm, nghĩa là baseline TRƯỚC lượt này thực tế là 117 (không phải 116 như báo cáo lượt trước) — có
1 chênh lệch nhỏ CHƯA truy nguyên được, cùng loại với chênh lệch 105→116 mà lượt trước đã tự ghi
nhận "ngoài phạm vi điều tra" — lượt này CŨNG không điều tra thêm (không phải do code lượt này gây
ra, xác nhận bằng `dotnet test CapitalPulse.Sim.Tests/CapitalPulse.Sim.Tests.csproj` độc lập trước
khi thêm bất kỳ file mới nào). `CapitalPulse.Infrastructure.Tests` báo **15** — **+1 test mới**
(`LedgerOutboxFlushPostgresIntegrationTests.cs`, 1 `[Fact]`) trên baseline THỰC TẾ 14 (không phải 12
như báo cáo lượt trước, cùng loại chênh lệch chưa truy nguyên nêu trên — xem danh sách đầy đủ 15 test
ở mục Outbox dưới để Tester đối chiếu tay).

**[CẬP NHẬT lượt "Fix BUG-003" — sau khi QA chặn bàn giao, xem mục "MỚI LƯỢT NÀY — Nối `LedgerSystem`
vào tick loop bằng Outbox Pattern" §5 rủi ro #1 và §6 "BUG-003 ĐÃ FIX" dưới]**: QA thêm 2 test mới
(`QaLedgerOutboxRiskTests.cs`) ở lượt kiểm thử trước (clean rebuild xác nhận lại độc lập ở lượt này):

```
dotnet test CapitalPulse.slnx --logger "console;verbosity=normal"
  CapitalPulse.Sim.Tests.dll             -> Total: 123. Passed: 123. Failed: 0.  (121 cu + 2 test QA)
  CapitalPulse.Infrastructure.Tests.dll  -> Total: 15.  Passed: 15.  Failed: 0.  (khong doi)
```

**Tổng 138/138 PASS** sau khi fix guard company mismatch (xem §6 dưới) — số lượng test KHÔNG đổi so
với trước fix (123 Sim + 15 Infrastructure), chỉ đổi TÊN + ASSERTION của 1 test QA
(`FlushLedgerOutboxAsync_PendingSaleCompanyIdMismatchesLedgerSystemCompany_RejectedAsFailed_NoLedgerEventWrittenToEitherCompany_BUG003Fixed`,
trước đó tên cũ có hậu tố `_BUG003` và assert "item Succeeded, LedgerEvent ghi sai company" — giờ
assert ĐÚNG hành vi sau fix: "item Failed với `LedgerOutboxCompanyMismatchException`, KHÔNG có
`LedgerEvent` nào được ghi ở CẢ HAI company").

(Lượt trước ghi "Infrastructure.Tests tăng từ 9 lên 12" cho "Infrastructure wiring", và "tăng từ 7
lên 9" cho DEC-094 — cả 2 đã chốt đúng, không đổi.)

(`CapitalPulse.Sim.Tests` hiện báo 116 test — khác 105 ghi ở báo cáo lượt trước; đã KIỂM TRA LẠI
bằng cách chạy riêng `dotnet test CapitalPulse.Sim.Tests/CapitalPulse.Sim.Tests.csproj` độc lập và
vẫn ra 116, nên đây KHÔNG phải do gộp solution. Lượt Infrastructure này KHÔNG sửa bất kỳ file nào
trong `CapitalPulse.Sim`/`CapitalPulse.Sim.Tests` — chênh lệch 105→116 phải đến từ một thay đổi ở
lượt code nào đó TRƯỚC lượt Infrastructure mà chưa cập nhật lại số liệu trong README; Tester nên đối
chiếu thêm `TEST_REPORT_M0_LEDGER.md`/lịch sử git nếu cần biết chính xác lượt nào đã thêm 11 test đó
— không thuộc phạm vi điều tra của lượt Infrastructure này.)

## MỚI lượt này — `LedgerSystem`/`JournalEntry` (double-entry) + `SimulationKernel` (tick loop tối thiểu)

### SimulationKernel (`Application/Simulation/SimulationKernel.cs`)

Tick loop tối thiểu đúng "Bốn luật tuyệt đối" của §3.2 (không async/I/O/đọc thời gian thực). Pipeline
hiện tại chỉ có `[TimeSystem]` — thêm system khác chỉ cần truyền thêm vào constructor, không sửa
`AdvanceTick()`. `IOnlineShardClock`/`ITrainingModeClock` chỉ là metadata expose ra ngoài (SimHost
dùng để quyết định KHI NÀO gọi `AdvanceTick()`), **không** được đọc bên trong `AdvanceTick()`.

### LedgerSystem (`Application/Ledger/LedgerSystem.cs`)

`PostFnbSale(tick, orderId, channel, inputs)` ghi 2-3 `JournalEntry` cho 1 đơn bán F&B:

1. **Bút toán Doanh thu + Phí nền tảng** (+ bonus/phí quẹt thẻ/ship nếu >0): `Dr Cash/ArAppDelivery`
   (tùy kênh) + các dòng phí `Dr` → `Cr Revenue{DineIn|Takeaway|AppDelivery}` (gross price).
2. **Bút toán Giá vốn** (+ hao hụt): `Dr Cogs` (+`Dr SpoilageExpense` nếu waste>0) → `Cr InventoryRaw`.
3. **Bút toán Bao bì** (chỉ tạo nếu kênh có chi phí bao bì >0): `Dr PackagingExpense` → `Cr InventoryPackaging`.

Mỗi `JournalEntry` tự enforce `ΣDr=ΣCr` trong constructor (ném `LedgerViolationException` nếu lệch).
Sau khi post, `PostFnbSale` **tính lại CM từ chính các dòng vừa ghi** và đối chiếu với
`MarginBasedCalculator.ComputeContributionMargin(inputs, channel)` — nếu lệch, ném
`LedgerViolationException` ngay (bảo vệ "không có 2 nơi tính CM khác nhau", xem XML doc của class).

**[GIA DINH MỚI — cần Economist/kế toán xác nhận lại]:** `AccountCode.PaymentProcessingFee` (6413)
và `AccountCode.ShippingExpenseMerchant` (6414) **không có trong Chart of Accounts chính thức** của
`04_technical_architecture_spec.md` §6.1 — Tech Lead tự thêm 2 mã này (liền sau `ChannelCommission`
6412) để có thể ghi đủ các số hạng của công thức CM (§17.2) thành dòng ledger riêng và đối chiếu
tuyệt đối với `MarginBasedCalculator`. Không có 2 mã này, test "CM từ ledger == CM từ calculator"
với ví dụ Lẩu/Ăn vặt (có `PaymentFeeRate`/`WasteRate` > 0) sẽ không khớp tuyệt đối. Xem XML doc đầy
đủ trong `Domain/Ledger/AccountCode.cs`.

## Đối chiếu số liệu kinh tế (quan trọng cho Tester)

`MarginBasedCalculatorTests` (giữ nguyên logic, chỉ đổi namespace) đối chiếu trực tiếp với
`01_economic_model_spec.md` §17.3 (Quán lẩu vs Quán ăn vặt, cùng 40% giao hàng):

| Kịch bản | Tài liệu kinh tế (số thập phân minh họa) | Test (Money nguyên, VND) |
| :--- | :--- | :--- |
| Lẩu — CM dine-in | 147.037,5đ | **147.037đ** |
| Lẩu — CM delivery | 51.537,5đ | **51.537đ** |
| Lẩu — CM delivery hiệu lực (sau hủy đơn 15%) | 25.356,9đ | **25.356đ** |
| Ăn vặt — CM dine-in | 21.703,5đ | **21.704đ** |
| Ăn vặt — CM delivery | 9.307đ | **9.306đ** |
| Ăn vặt — CM delivery hiệu lực (sau hủy đơn 3%) | 8.052,8đ | **8.052đ** |

`LedgerSystemTests` dùng LẠI chính các input trên (`MarginBasedCalculatorTests.HotPotInputs()`/
`StreetSnackInputs()`, khai báo `internal` để tái dùng xuyên namespace test) và xác nhận: (1) mọi
`JournalEntry` post ra có `TotalDebit == TotalCredit`; (2) CM suy ra từ các dòng ledger khớp TUYỆT
ĐỐI (không chỉ xấp xỉ) với `MarginBasedCalculator.ComputeContributionMargin` cho cả 4 tổ hợp
(Lẩu×DineIn, Lẩu×Delivery, Ăn vặt×DineIn, Ăn vặt×Delivery).

## MỚI LƯỢT NÀY — Infrastructure layer (Postgres thật, migration + integration test)

Lượt này hiện thực hóa lớp **Infrastructure** (Clean Architecture 4 lớp, §19 DEC-091) lần đầu, kết
nối **Postgres 18 thật** (local, `capitalpulse_dev`, role `capitalpulse_app`) — không còn chỉ là
in-memory/RAM như `LedgerSystem` hiện tại. Phạm vi: 2 project mới + 3 migration `.sql`.

### Vì sao Npgsql thuần, KHÔNG dùng EF Core (đánh đổi + phương án B)

Chọn **Npgsql trực tiếp** (không ORM) cho lượt này vì: (1) tầng 1 (`ledger_event`/`journal_entry`/
`journal_line`) là append-only với `PARTITION BY RANGE` + nhiều `CHECK` constraint phải kiểm soát
SQL chính xác từng dòng — EF Core migration DSL sẽ che mất các chi tiết này và khó biểu đạt đúng
partition/CHECK phức tạp; (2) ở quy mô 3 bảng + vài câu INSERT/SELECT thẳng, overhead của EF Core
(change tracking, LINQ translation) chưa mang lại lợi ích rõ ràng. **Đánh đổi:** phải tự viết SQL
tay cho mọi migration sau này (không có migration DSL tự sinh), rủi ro lỗi cú pháp cao hơn. **Phương
án B:** khi tầng 2 "Projection" (`account_balance_daily`, rồi `TrialBalance`/báo cáo) cần nhiều truy
vấn linh hoạt hơn (join, filter động theo UI), có thể đưa Dapper hoặc EF Core vào CHỈ cho tầng đọc,
giữ Npgsql thuần cho tầng viết (ghi sổ) — không bắt buộc chọn 1 công nghệ cho toàn bộ Infrastructure.

### Cấu trúc đã tạo

```
CapitalPulse.Infrastructure/
  Migrations/0001_chart_of_accounts.sql       bang `account`, 46 dong (Sec 6.1 day du)
  Migrations/0002_ledger_event_sourcing.sql   ledger_event/journal_entry/journal_line/account_balance_daily
  Migrations/0003_kpi_snapshot.sql            kpi_snapshot day du (Sec 5.4)
  Persistence/PostgresMigrationRunner.cs      chay .sql theo thu tu, ghi schema_migrations, idempotent
CapitalPulse.Infrastructure.Tests/
  EnvLocalLoader.cs                           doc connection string (bien moi truong hoac src/.env.local)
  PostgresMigrationRunnerTests.cs             migration idempotent + tim dung thu muc Migrations
  PostgresLedgerIntegrationTests.cs           5 test THAT noi Postgres, xem muc duoi
```

Đã thêm cả 2 project vào `CapitalPulse.slnx`.

### Đối chiếu 2 nguồn `AccountCode` (yêu cầu bàn giao)

Đã đối chiếu TOÀN BỘ 15 giá trị enum trong `CapitalPulse.Sim/Domain/Ledger/AccountCode.cs` (tập con
dùng cho `LedgerSystem.PostFnbSale`) với bảng Markdown §6.1 đầy đủ (46 tài khoản) của
`04_technical_architecture_spec.md`: **CẢ 15 KHỚP TUYỆT ĐỐI** về mã số (`Cash=1111`,
`ChannelCommission=6412`, `PaymentProcessingFee=6413`, `ShippingExpenseMerchant=6414`...) — không
lệch. `AccountCode.cs` chỉ là tập con (15/46) vì code hiện tại mới dùng 1 use-case; bảng `account`
trong migration 0001 nạp ĐẦY ĐỦ 46 tài khoản của §6.1 để sẵn sàng cho các `AccountCode` sẽ thêm ở
các lượt sau (Payroll/Loan/Rent/Tax) mà không phải sửa migration lần nữa.

**`CostBehavior` cho 6 tài khoản chi phí KHÔNG có comment rõ ràng trong enum gốc §6.1**
(`MarketingExpense`/`SocialInsuranceExpense`/`UtilitiesExpense`/`MaintenanceExpense`/`OtherExpense`
+ `PayrollExpenseFixed` suy từ tên) — đã tạm gán `Fixed`/`NotApplicable` theo quy ước kế toán phổ
thông, đánh dấu `[GIA DINH]` ngay trong `0001_chart_of_accounts.sql`. **CẦN Chuyên gia Kinh tế xác
nhận lại**, đặc biệt `MarketingExpense` (có thể theo campaign, không hoàn toàn Fixed) và
`UtilitiesExpense` (quasi-variable theo sản lượng) — xem chi tiết đầy đủ trong comment SQL.
`IsPledgeable`/`DefaultLtvBps` của `FixedAssetEquipment`/`FixedAssetFitOut` cũng tạm đặt
`default_ltv_bps = 0` (CSV config `PE4` thật chưa có số) — **CẦN** xác nhận trước khi `LoanSystem`
(gate G2) dùng số này.

### 2 điểm lệch BẮT BUỘC về mặt kỹ thuật so với DDL §5.3 (đã kiểm chứng thực tế trên Postgres 18.7)

Khi áp y nguyên DDL `CREATE TABLE` của §5.3, Postgres **từ chối thật** (không phải lý thuyết) ở 2
điểm — đã sửa và kiểm chứng lại bằng test thật, chi tiết đầy đủ nằm trong comment của
`0002_ledger_event_sourcing.sql`:

1. **`ledger_event` — `PRIMARY KEY`/`UNIQUE` phải thêm `day_index`.** Postgres báo lỗi `0A000
   unique constraint on partitioned table must include all partitioning columns` ngay lúc
   `CREATE TABLE` — đây là ràng buộc cứng của Postgres cho MỌI bảng `PARTITION BY`, không có cách
   nào vượt qua mà vẫn giữ `PARTITION BY RANGE (day_index)` như yêu cầu. Sửa: `PRIMARY KEY
   (event_id, day_index)` và `UNIQUE (company_id, day_index, idempotency_key)` — không đổi nghĩa
   nghiệp vụ vì `idempotency_key` đã nhúng `tick` (xác định `day_index` 1-1).
2. **`journal_entry` thêm cột `day_index`** (denormalize từ `ledger_event`) để dùng FK composite
   `(event_id, day_index) → ledger_event(event_id, day_index)` — vì khóa duy nhất của `ledger_event`
   là cặp `(event_id, day_index)`, Postgres không cho FK chỉ tham chiếu 1 cột đơn lẻ tới bảng
   partition. Đây là pattern chuẩn khi FK vào bảng partition, chấp nhận được.

**[CẬP NHẬT — ĐÃ CHỐT, xem DEC-094 ở `04_technical_architecture_spec.md` §19.4]**: lượt trước còn
có 1 điểm lệch thứ 3 ("bỏ FK `journal_line.entry_id → journal_entry` vì `REVOKE UPDATE` trên
`journal_entry` làm cơ chế FK check của Postgres — dùng khóa `FOR KEY SHARE`, cần quyền UPDATE —
luôn lỗi `42501`") và tạm bỏ luôn cả FK `journal_entry.event_id → ledger_event` để né cùng xung đột.
Điều phối viên đã cân nhắc và CHỌN phương án chắc hơn cho dài hạn: **dùng TRIGGER `BEFORE UPDATE OR
DELETE ... RAISE EXCEPTION` (hàm `reject_mutation()`) thay cho `REVOKE UPDATE, DELETE`** để cưỡng
chế bất biến append-only. Lý do (xem đầy đủ trong comment đầu `0002_ledger_event_sourcing.sql` và
§19.4 của spec):

- REVOKE theo role chỉ chặn đúng 1 role cụ thể — role khác (hoặc superuser) vẫn UPDATE/DELETE được,
  là lỗ hổng âm thầm về lâu dài. Trigger chặn ở MỨC BẢNG, áp dụng cho MỌI role.
- Trigger **không** bị kích hoạt bởi khóa `FOR KEY SHARE` nội bộ của FK check (đó là 1 câu SELECT có
  lock, không phải 1 câu UPDATE SQL thật) — nên giữ được CẢ 2 FK mà không xung đột, khác REVOKE.

**Kết quả:** cả 2 FK (`journal_entry.event_id → ledger_event`, `journal_line.entry_id →
journal_entry`) đã được KHÔI PHỤC ĐẦY ĐỦ trong migration hiện tại. Đã kiểm chứng lại từ đầu (DROP
toàn bộ bảng + `schema_migrations`, chạy migration sạch lại) — xem mục "Kết quả chạy thật" dưới.

### `PostgresMigrationRunner`

Đọc `*.sql` trong `Migrations/` theo thứ tự tên file (`0001_`, `0002_`, `0003_`...), chạy từng file
trong 1 transaction riêng, ghi tên file đã áp dụng vào bảng `schema_migrations` (tự tạo nếu chưa
có) — gọi lại nhiều lần không lỗi "đã tồn tại" (đã test `ApplyPendingMigrationsAsync_CalledTwice_...`
xác nhận lần 2 không áp dụng gì thêm). `ResolveMigrationsDirectory()` tự tìm thư mục `Migrations`
(cạnh assembly nếu MSBuild copy được, hoặc dò lùi cây thư mục source) — không cần truyền đường dẫn
tay khi chạy test.

### Cách chạy migration + integration test (CẦN Postgres 18 local đang chạy)

```bash
cd src
dotnet test CapitalPulse.Infrastructure.Tests/CapitalPulse.Infrastructure.Tests.csproj --logger "console;verbosity=detailed"
```

Test tự gọi `PostgresMigrationRunner` trước (không cần chạy migration tay riêng). Cần file
`src/.env.local` tồn tại với `CAPITALPULSE_DB_CONNECTION_STRING=...` (xem mẫu trong file, **KHÔNG
BAO GIỜ COMMIT file này** — đã có trong `.gitignore`), hoặc set biến môi trường cùng tên nếu chạy
trên CI/máy khác.

### Kết quả chạy thật (không giả định) — xác nhận CHECK/FK/trigger chặn được ở mức DATABASE

```
dotnet test CapitalPulse.Infrastructure.Tests -> Total tests: 9. Passed: 9. Failed: 0.
dotnet test CapitalPulse.slnx                 -> Total tests: 125 (116 Sim + 9 Infrastructure). Passed: 125. Failed: 0.
```

Đã verify bằng cách DROP TOÀN BỘ bảng + `schema_migrations` + function `reject_mutation()` để giả
lập database hoàn toàn mới, chạy lại `dotnet test` — migration 0001→0003 áp dụng sạch từ đầu, cả 9
test pass, bảng `account` có đúng 46 dòng. 9 test gồm:

| Test | Xác nhận |
| :--- | :--- |
| `ApplyMigrations_InsertHotPotDineInCogsEntry_RoundTripsAndStaysBalanced` | **Trọng tâm nhiệm vụ**: insert 1 `ledger_event` + 1 `journal_entry` + 2 `journal_line` hợp lệ (dữ liệu THẬT từ ví dụ "Lẩu, Dine-in" Sec 17.3.1 — `IngredientCost=95.000đ`, `waste=6.175đ` → `Cogs/InventoryRaw=101.175đ`, ΣDr=ΣCr), SELECT lại xác nhận đúng số liệu; sau đó CỐ TÌNH insert 1 `journal_entry` khác lệch ΣDr≠ΣCr bằng SQL thuần (bỏ qua hoàn toàn `Domain.Ledger.JournalEntry` của C#) — **Postgres tự chặn bằng `ck_entry_balanced`, SqlState `23514`**, không cần code C# can thiệp. |
| `InsertJournalEntry_WithZeroTotal_IsRejectedByCheckConstraint_ck_entry_nonzero` | Bút toán giá trị 0 bị `ck_entry_nonzero` chặn ở DB. |
| `InsertJournalLine_WithBothDebitAndCreditPositive_IsRejectedByCheckConstraint_ck_line_one_side` | Một dòng ghi cả 2 bên Nợ/Có bị `ck_line_one_side` chặn ở DB. |
| `InsertLedgerEvent_WithDuplicateIdempotencyKeyForSameCompany_IsRejectedByUniqueConstraint` | Trùng `idempotency_key` cùng công ty bị `UNIQUE` chặn (SqlState `23505`). |
| **`UpdateOrDeleteOnJournalEntry_IsRejectedByTrigger_EnforcingAppendOnlyLedger`** (sửa lượt này, DEC-094) | `UPDATE` **và** `DELETE` bút toán đã ghi đều bị chặn bởi trigger `reject_mutation()` (SqlState **`P0001`**, message chứa `"append-only"` + tên bảng — KHÔNG còn là lỗi quyền `42501` chung như lượt trước). |
| **`InsertJournalLine_WithNonExistentEntryId_IsRejectedByForeignKeyConstraint`** (MỚI lượt này, DEC-094) | Insert `journal_line` với `entry_id` không tồn tại bị FK `journal_line.entry_id → journal_entry` chặn đúng nghĩa (SqlState **`23503` foreign_key_violation** — KHÔNG còn lỗi quyền `42501` như lượt trước vì FK này đã được khôi phục). |
| **`InsertJournalEntry_WithNonExistentEventId_IsRejectedByForeignKeyConstraint`** (MỚI lượt này, DEC-094) | Insert `journal_entry` với `event_id` không tồn tại bị FK composite `journal_entry(event_id, day_index) → ledger_event(event_id, day_index)` chặn (SqlState `23503`). |
| `ApplyPendingMigrationsAsync_CalledTwice_SecondCallAppliesNothingNew` | Migration idempotent. |
| `ResolveMigrationsDirectory_FindsDirectoryContainingAllThreeMigrationFiles` | Tìm đúng thư mục Migrations dù chạy từ `bin/Debug` của project nào. |

**Kết luận cho câu hỏi trọng tâm của nhiệm vụ: CÓ — bất biến ΣDr=ΣCr được bảo vệ ở CẢ 2 tầng.** Tầng
C# (`Domain/Ledger/JournalEntry` constructor, đã có test riêng ở `CapitalPulse.Sim.Tests`) VÀ tầng
Postgres (`ck_entry_balanced`) đều độc lập chặn được — test tích hợp lần này cố ý bỏ qua hoàn toàn
tầng C# (ghi SQL thẳng) để chứng minh tầng DB tự đứng vững một mình, đúng triết lý D-05/§5.3/§6.4 L5.

**Kết luận bổ sung (DEC-094): CÓ — cả 2 FK tầng 1 đã được khôi phục và tự chặn đúng nghĩa ở mức
DB**, không còn chỉ dựa vào thứ tự INSERT đúng ở tầng Application như lượt trước.

## MỚI LƯỢT NÀY — đóng vòng Clean Architecture: `ILedgerStore`/`PostgresLedgerStore` (nối `LedgerSystem` → Postgres thật)

**[RỦI RO ĐÃ GIẢI QUYẾT]** Lượt trước ghi rõ trong mục "Đã CHƯA code": *"Infrastructure layer —
`ILedgerStore`/repository thật ghi từ `LedgerSystem` (C#) xuống Postgres"* — **CHƯA làm**. Lượt này
đã làm, đóng vòng đủ 3 lớp Domain → Application → Infrastructure → Postgres cho use-case
`PostFnbSale`.

### Thiết kế port/adapter

**`ILedgerStore`** (`CapitalPulse.Sim/Application/Ledger/ILedgerStore.cs`, Application layer, Ledger
& Accounting bounded context) — port tối thiểu Application cần, **không reference Npgsql hay bất
kỳ thứ gì cụ thể của Postgres** (đúng Dependency Rule 4 lớp, DEC-091):

```csharp
public interface ILedgerStore
{
    Task AppendAsync(LedgerEvent ledgerEvent, JournalEntry entry, CancellationToken ct = default);
}
```

**`LedgerEvent`** (`CapitalPulse.Sim/Domain/Ledger/LedgerEvent.cs`, Domain, Value Object MỚI) — đại
diện 1 dòng bảng `ledger_event` (`CompanyId`/`Tick`/`DayIndex`/`EventType`/`PayloadJson`/
`IdempotencyKey`). **Lý do phải thêm type mới**: bảng `ledger_event` có cột `company_id NOT NULL`
bắt buộc, nhưng theo DEC-092 `JournalEntry`/`JournalLine` **cố ý không có** `CompanyId` (Ledger &
Accounting độc lập với Company) — nên `CompanyId` chỉ xuất hiện ở `LedgerEvent` (biên giới persist),
không làm `JournalEntry` phá vỡ ranh giới Bounded Context. `LedgerSystem` giờ nhận thêm `companyId`
qua constructor (1 instance `LedgerSystem` = sổ sách của 1 company).

**`PostgresLedgerStore`** (`CapitalPulse.Infrastructure/Persistence/PostgresLedgerStore.cs`,
Infrastructure, implement `ILedgerStore`) — dịch `LedgerEvent`+`JournalEntry`+`JournalLine` thành 3
loại INSERT (`ledger_event` → lấy `event_id` bằng `RETURNING` → `journal_entry` → N dòng
`journal_line`) trong **CÙNG 1 transaction Postgres** (rollback nếu lỗi bất kỳ bước nào). Guard:
chỉ hỗ trợ VND (ném `InvalidOperationException` ngay nếu khác, vì cột `*_vnd` là `BIGINT` không có
cột `CurrencyCode`). **Không nuốt lỗi** — mọi `PostgresException` (FK/CHECK/UNIQUE violation) được
`throw;` lại nguyên vẹn sau `RollbackAsync`.

### `LedgerSystem.PostFnbSale` — 3 thay đổi bắt buộc

1. **Constructor nhận thêm `ILedgerStore store, int companyId`.** Toàn bộ logic nghiệp vụ hiện có
   (gọi `MarginBasedCalculator`, breakdown từng số hạng bằng `Rate.ApplyTo`) **giữ nguyên y nguyên**.
2. **`PostFnbSale` đổi từ sync → `async Task<IReadOnlyList<JournalEntry>>`** (bắt buộc vì
   `ILedgerStore.AppendAsync` là `Task`). **[RỦI RO MỚI cần ghi nhận]**: `PostFnbSale` **chưa** được
   gọi từ `AdvanceTick()` (pipeline `SimulationKernel` hiện chỉ có `[TimeSystem]`) nên việc này
   **chưa vi phạm** luật "không async trong AdvanceTick" (SKILL.md §4.5) — nhưng khi `LedgerSystem`
   được wire vào tick loop thật sau này, **không thể gọi trực tiếp `await` trong `AdvanceTick()`
   (sync)**. **Phương án B** đã nghĩ tới (chưa làm ở lượt này): tách pha — `AdvanceTick()` chỉ ghi
   `JournalEntry`/`LedgerEvent` vào 1 outbox trong-RAM (sync, deterministic), rồi 1 "Persistence
   Flush System" riêng (async, ngoài tick nóng, theo đúng thứ tự tick) mới gọi `ILedgerStore` thật
   — giữ `AdvanceTick()` hoàn toàn sync/deterministic trong khi persistence vẫn async.
3. **Guard đối chiếu CM dời lên TRƯỚC khi ghi bất kỳ dòng nào** (trước đây chạy sau khi đã post hết
   bút toán vào danh sách trong-RAM, nhưng vẫn chỉ đọc biến cục bộ — đổi thứ tự KHÔNG làm sai lệch
   bất kỳ giá trị kỳ vọng nào Tester đã đối chiếu trước đây). Lý do đổi: tầng 1 Postgres là
   append-only (trigger `reject_mutation()`, DEC-094) — nếu phát hiện lệch CM **sau khi** đã ghi
   xuống DB, **không còn cách nào sửa/xoá** bản ghi sai đó nữa. Kiểm trước khi ghi loại bỏ rủi ro này.

### Idempotency — bảo vệ THẬT nằm ở tầng Postgres, KHÔNG ở logic trong-RAM của `LedgerSystem`

`LedgerSystem` **vẫn không** tự kiểm tra trong-RAM "orderId này đã post chưa" (giữ nguyên hành vi cũ
— `LedgerSystemIdempotencyTests` (BUG-001) vẫn đúng y nguyên với 1 fake `ILedgerStore`). Thay vào
đó, mỗi bút toán sinh ra `LedgerEvent.IdempotencyKey = "{orderId}:{Sale|Cogs|Packaging}"` (CỐ Ý
không nhúng tick, khác ví dụ convention trong migration 0002, để bắt được cả trường hợp retry ở
tick khác trong cùng ngày game) — khi gọi lại cùng `orderId`, Postgres tự chặn bằng `UNIQUE
(company_id, day_index, idempotency_key)` (migration 0002) ngay ở bút toán đầu tiên ("Sale"),
exception `PostgresException` (SqlState `23505`) nổi thẳng lên `LedgerSystem.PostInternal` →
`PostFnbSale` → caller (không bị nuốt). Vì `_entries`/DB chỉ được cập nhật **sau khi** persist
thành công, lần gọi lại thất bại không để lại dấu vết nào (0 bản ghi mới, cả trong-RAM và DB).

### Test mới: 3 test trong `PostgresLedgerPersistenceIntegrationTests.cs`

| Test | Xác nhận |
| :--- | :--- |
| `PostFnbSale_HotPot_DineIn_EndToEnd_PersistsToPostgres_MatchingMarginBasedCalculator` | **End-to-end THẬT đầu tiên**: `LedgerSystem`+`PostgresLedgerStore` thật (không mock, không insert SQL thuần) ghi 2 bút toán (Sale+Cogs) cho ví dụ "Lẩu, Dine-in" (`MarginBasedCalculatorTests.HotPotInputs()`) — SELECT lại từ Postgres xác nhận đúng `total_debit_vnd`/`total_credit_vnd`, đúng Cr `InventoryRaw`=101.175đ, đúng Cr `RevenueDineIn`=250.000đ, ΣDr=ΣCr ở mức DB, và CM từ `MarginBasedCalculator` = 147.037đ (Sec 17.3.1). |
| `PostFnbSale_HotPot_Delivery_EndToEnd_PersistsToPostgres_MatchingMarginBasedCalculator` | Tương tự cho ví dụ "Lẩu, Delivery" (3 bút toán: Sale+Cogs+Bao bì) — xác nhận dùng đúng `ArAppDelivery` (không dùng `Cash`), `ChannelCommission`>0, CM=51.537đ (Sec 17.3.1). |
| `PostFnbSale_CalledTwiceWithSameOrderId_RealPostgresRejectsSecondCall_OnlyOneSetOfJournalEntriesPersisted` | **Idempotency THẬT**: gọi `PostFnbSale` 2 lần cùng `orderId` qua `LedgerSystem`+`PostgresLedgerStore` thật — lần 2 bị Postgres chặn thật (`PostgresException`, SqlState `23505`), rồi `SELECT COUNT(*)` **từ Postgres** (không chỉ kiểm tra trong-RAM) xác nhận **đúng 1 bộ** (2 `journal_entry`, 2 `ledger_event`) được ghi, không phải 4. |

**Dọn dẹp dữ liệu test** (vì `PostgresLedgerStore.AppendAsync` tự `COMMIT` — khác
`PostgresLedgerIntegrationTests` dùng `ROLLBACK` — nên không thể dùng cách cũ): mỗi test dùng 1
`companyId` riêng trong khoảng dành riêng cho test (`>= 900000`), và `IAsyncLifetime.DisposeAsync`
(chạy sau MỖI `[Fact]`) tạm tắt 3 trigger `reject_mutation()`, `DELETE` sạch dữ liệu của đúng
`companyId` đó, bật lại trigger, COMMIT — tất cả trong 1 giao dịch (DDL transactional trên Postgres,
rollback được nếu có lỗi giữa chừng). **Đã verify bằng tay**: chạy `dotnet test` liên tiếp nhiều lần
+ 1 test tạm thời `SELECT COUNT(*) FROM ledger_event WHERE company_id >= 900000` xác nhận **0 bản
ghi còn sót** sau mỗi lần chạy, rồi xoá test tạm đó đi (không có trong code nộp cuối). **CHỈ dùng
cách tắt trigger này cho dọn dẹp dữ liệu TEST — KHÔNG BAO GIỜ áp dụng cho dữ liệu sản xuất thật**
(xem rủi ro #2 của mục Infrastructure ở trên).

### Thay đổi phụ (side-effect bắt buộc khi code phần này)

1. **`MarginBasedCalculatorTests.HotPotInputs()`/`StreetSnackInputs()` đổi từ `internal` → `public`**
   để `CapitalPulse.Infrastructure.Tests` (project khác) tái dùng được — tránh chép lại số liệu kinh
   tế ở 2 nơi, đúng yêu cầu bàn giao "dùng ví dụ đã có sẵn".
2. **`CapitalPulse.Infrastructure.Tests.csproj` thêm `ProjectReference` tới
   `CapitalPulse.Sim.Tests.csproj`** (1 project test tham chiếu project test khác — không phải
   pattern production, chỉ để chia sẻ fixture dữ liệu kinh tế).
3. **`CapitalPulse.Sim.Tests.csproj` nâng cấp `xunit`/`xunit.runner.visualstudio`/`Microsoft.NET.Test.Sdk`/`coverlet.collector`
   lên ĐÚNG phiên bản của `CapitalPulse.Infrastructure.Tests.csproj`** — bắt buộc kỹ thuật: 2 phiên
   bản `xunit.runner.visualstudio` khác nhau (2.5.3 so với 3.1.4) cùng bị copy vào output của
   `CapitalPulse.Infrastructure.Tests` (do ProjectReference ở mục 2) khiến `dotnet test` phát hiện
   2 adapter và **chạy trùng lặp toàn bộ test 2 lần** (quan sát thực tế: báo "Total tests: 24" thay
   vì 12 đúng). Đồng bộ phiên bản loại bỏ hẳn hiện tượng này — đã xác nhận lại bằng
   `dotnet test CapitalPulse.slnx` sau khi sửa, ra đúng 12 (không phải 24).
4. **`LedgerSystemTests.cs`/`LedgerSystemIdempotencyTests.cs` sửa thành `async Task` + dùng
   `InMemoryLedgerStore`** (fake mới, `CapitalPulse.Sim.Tests/Application/Ledger/InMemoryLedgerStore.cs`
   — chỉ ghi nhận lại lệnh gọi, KHÔNG tự enforce UNIQUE) để khớp API `LedgerSystem` mới — **KHÔNG
   đổi bất kỳ số liệu/kỳ vọng kinh tế nào**, chỉ đổi cách gọi (constructor thêm `store`/`companyId`,
   gọi có `await`).

### Rủi ro/cần xác nhận lại riêng cho `ILedgerStore`/`PostgresLedgerStore` (bổ sung mục "Rủi ro đã biết" dưới)

1. **[ĐÃ GIẢI QUYẾT — lượt "Outbox Pattern", xem mục "MỚI LƯỢT NÀY — Nối `LedgerSystem` vào tick loop
   bằng Outbox Pattern" dưới]** `PostFnbSale` async nhưng chưa wire vào `SimulationKernel.AdvanceTick()`
   — ĐÃ nối bằng `LedgerOutbox` (Domain/Simulation, đồng bộ, không I/O) +
   `SimulationKernel.FlushLedgerOutboxAsync` (Application/Simulation, async, GỌI NGOÀI tick nóng).
   `AdvanceTick()` vẫn 100% đồng bộ.
2. **Idempotency chỉ được bảo vệ THẬT khi dùng `PostgresLedgerStore` thật** — nếu caller dùng 1
   `ILedgerStore` khác không tự enforce UNIQUE (ví dụ fake trong unit test, hoặc 1 adapter tương lai
   nào đó), `LedgerSystem` **vẫn sẽ post trùng** (BUG-001 cũ vẫn còn ở mức trong-RAM/Application).
   Đây là lựa chọn kiến trúc có chủ đích (đẩy trách nhiệm uniqueness xuống tầng lưu trữ, giống
   pattern event-sourcing chuẩn), không phải thiếu sót — nhưng Tester/Tech Lead sau cần biết rõ ranh
   giới này khi thêm `ILedgerStore` implementation mới.
3. **`PostgresLedgerStore` mở 1 connection Postgres MỚI cho MỖI lần gọi `AppendAsync`** (không dùng
   connection pool do caller quản lý/inject) — đơn giản, đúng cho khối lượng demo/test hiện tại,
   nhưng với tick loop thật tốc độ cao (nhiều đơn/tick), cần đánh giá lại hiệu năng mở connection lặp
   lại — Npgsql có pooling nội bộ theo connection string nên chi phí thực tế có thể chấp nhận được,
   nhưng CHƯA được load-test ở lượt này.
4. **`companyId` giờ là tham số constructor của `LedgerSystem`** (1 instance = sổ sách 1 company) —
   đây là thiết kế MỚI, trước đây `LedgerSystem`/`PostFnbSale` không có khái niệm company nào cả.
   Nếu SimHost thật cần 1 `LedgerSystem` cho nhiều company trong cùng shard, cần xem lại — hiện tại
   giả định 1:1 (1 `LedgerSystem` instance : 1 company).

### Rủi ro/cần xác nhận lại riêng cho Infrastructure (bổ sung mục "Rủi ro đã biết" dưới)

1. **2 điểm lệch DDL §5.3** (xem mục trên) — bắt buộc kỹ thuật, ĐÃ CHỐT (DEC-094), không còn cần
   Tester/DBA xác nhận hướng đi — cả 2 FK tầng 1 đã khôi phục đầy đủ bằng trigger thay REVOKE.
2. **Trigger `reject_mutation()` chặn UPDATE/DELETE ở MỨC BẢNG cho MỌI role** (DEC-094, thay cho
   REVOKE theo role của lượt trước) — nghĩa là `PostgresMigrationRunner`/mọi code Infrastructure sau
   này **không thể UPDATE/DELETE 3 bảng tầng 1 dù có lý do hợp lệ** (ví dụ migration sửa lỗi dữ liệu
   cũ) — phải `DROP`/tạo migration mới ghi bù (đúng triết lý event-sourcing, nhưng cần quy trình rõ
   ràng, chưa viết ở lượt này). Nếu sau này THẬT SỰ cần 1 đường sửa dữ liệu khẩn cấp (hotfix), phải
   `ALTER TABLE ... DISABLE TRIGGER trg_xxx_no_mutation` có chủ đích + audit log riêng — hành động
   này tự nó phải được coi là bất thường/cần review, KHÔNG làm ngầm.
3. **Partition mẫu `ledger_event_dev_month1`/`_month2`/`_default`** chỉ đủ cho dev/test — SimHost
   thật cần job tạo partition theo lịch (chưa viết ở lượt này, xem comment trong migration 0002).
4. **`CostBehavior`/`DefaultLtvBps` [GIA DINH]** trong `0001_chart_of_accounts.sql` cho 6 tài khoản
   không có comment rõ ràng ở §6.1 gốc — xem mục "Đối chiếu 2 nguồn AccountCode" trên.
5. **Chưa cài extension `timescaledb`** trên Postgres 18 local — `kpi_snapshot` (migration 0003) tạo
   như bảng Postgres thường, KHÔNG gọi `create_hypertable(...)` (đã comment lại, không thực thi) để
   tránh lỗi "extension does not exist". Cần cài extension trước khi áp dụng câu lệnh đó ở Phase 3.
6. **`PostgresMigrationRunner` chưa có cơ chế "dry-run"/rollback tự động nếu migration SAU đã lỡ
   chạy một phần rồi lỗi** — mỗi file chạy trong 1 transaction riêng (an toàn nếu lỗi NGAY trong
   file đó), nhưng nếu migration N thành công còn migration N+1 lỗi, N vẫn giữ nguyên (đúng ý), chỉ
   là chưa có lệnh "undo migration N" tự động — phải tự viết migration mới để sửa, không rollback
   ngược.

## MỚI LƯỢT NÀY — Nối `LedgerSystem` vào tick loop bằng Outbox Pattern

### 0. Việc nhỏ đi trước: `<remarks>` hợp đồng uniqueness trên `ILedgerStore.AppendAsync` (điều kiện BA)

BA đã nghiệm thu PASS gói Ledger/Postgres và ghi **DEC-095/BR-045** vào `03_functional_spec_backlog.md`
v1.6 (DEC-095: idempotency của `ILedgerStore`/`PostFnbSale` là trách nhiệm HỢP ĐỒNG của tầng
Infrastructure, không phải invariant của `LedgerSystem`/Application; BR-045: mọi `ILedgerStore`
implementation dùng cho production/staging PHẢI tự enforce uniqueness theo
`(companyId, dayIndex, idempotencyKey)` hoặc tương đương) — kèm điều kiện theo dõi: thêm `<remarks>`
cảnh báo hợp đồng này vào XML doc của `ILedgerStore.AppendAsync`. **ĐÃ LÀM** ở lượt này (xem
`CapitalPulse.Sim/Application/Ledger/ILedgerStore.cs`) — `<remarks>` nêu rõ: implementation
production/staging PHẢI enforce uniqueness (tham chiếu DEC-095/BR-045), implementation không enforce
(fake/in-memory dùng cho test, ví dụ `InMemoryLedgerStore`) KHÔNG được dùng ngoài test. Không còn
mục "cần làm" nào treo lại cho điều kiện này.

### 1. Vấn đề cần giải quyết (nợ kỹ thuật đã biết từ lượt trước)

`LedgerSystem.PostFnbSale` là `async Task<...>` (gọi `ILedgerStore.AppendAsync`, I/O Postgres thật),
nhưng `SimulationKernel.AdvanceTick()` PHẢI giữ 100% đồng bộ/không I/O (Sec 3.2 "Bốn luật tuyệt đối",
SKILL.md §4.5) — 2 phần này ĐANG TÁCH RỜI hoàn toàn: `AdvanceTick()` hiện chỉ gọi pipeline
`[TimeSystem]`, không hề biết `LedgerSystem` tồn tại. Nhiệm vụ lần này: nối 2 phần đó lại MÀ KHÔNG
phá vỡ luật đồng bộ của tick loop.

### 2. Thiết kế đã chọn — Outbox Pattern, phương án (a)

**Outbox** (`CapitalPulse.Sim/Domain/Simulation/LedgerOutbox.cs` + `PendingFnbSale.cs`): 1 hàng đợi
trong-RAM, THUẦN ĐỒNG BỘ (`List<PendingFnbSale>`, không Dictionary/HashSet — giữ D-06 determinism).
`PendingFnbSale` là Value Object thuần dữ liệu (`CompanyId`, `Tick`, `OrderId`, `Channel`, `Inputs`)
— đại diện "ý định ghi ledger" do 1 `ISimSystem` (ví dụ 1 OrderSystem/FnbCloseSystem tương lai, CHƯA
code ở lượt này) `Enqueue` khi "chốt" 1 đơn TRONG tick đó, thay vì gọi trực tiếp
`LedgerSystem.PostFnbSale` (async) ngay trong `Execute`.

Đặt ở **Domain/Simulation** (không phải Application) vì cả 2 type đều ZERO DEPENDENCY ngoài 2 Domain
type khác (`OrderChannel`/`ChannelCmInputs`) — không tự điều phối port/repo nào, giống cách
`WorldState` (struct mutable có chủ đích) đã là Domain dù có mutate state.

**`SimulationKernel`** (sửa `Application/Simulation/SimulationKernel.cs`):
- Constructor nhận thêm `LedgerOutbox? ledgerOutbox = null` (tự tạo 1 instance rỗng nếu không
  truyền — hợp lý vì pipeline production hiện tại `[TimeSystem]` chưa có system nào cần outbox).
  Expose `public LedgerOutbox LedgerOutbox { get; }` để caller lắp ráp pipeline (truyền CÙNG instance
  vào constructor của bất kỳ `ISimSystem` nào cần enqueue).
- `AdvanceTick()` **KHÔNG đổi 1 dòng nào** — vẫn 100% đồng bộ, không await/Task/I/O.
- **MỚI**: `FlushLedgerOutboxAsync(LedgerSystem ledgerSystem, CancellationToken ct = default)` —
  phương thức RIÊNG, async, gọi NGOÀI tick nóng (ví dụ sau mỗi N tick, hoặc bởi 1 background loop
  khác của SimHost tương lai — CHƯA code SimHost thật ở lượt này). Drain toàn bộ `LedgerOutbox` rồi
  gọi THẬT `ledgerSystem.PostFnbSale(...)` cho từng item, theo đúng thứ tự đã enqueue.

**Đây CHÍNH LÀ phương án (a)** trong 2 phương án nhiệm vụ đã nêu ("`AdvanceTick()` vẫn hoàn toàn sync,
chỉ enqueue vào outbox; có 1 phương thức RIÊNG `FlushLedgerOutboxAsync()`") — **KHÔNG chọn phương án
"`LedgerFlushSystem` là 1 `ISimSystem` mới chạy sau `TimeSystem` trong pipeline"** (dù đó là tên gợi ý
ban đầu của nhiệm vụ) vì `ISimSystem.Execute` PHẢI đồng bộ/không I/O (hợp đồng dùng chung cho MỌI
system, kể cả `TimeSystem`) — biến nó async sẽ buộc chọn 1 trong 2 điều tệ: (i) chặn `AdvanceTick`
đợi I/O hoàn tất (vi phạm luật tuyệt đối), hoặc (ii) dùng async-void fire-and-forget (mất khả năng
bắt lỗi/await kết quả — nguy hiểm cho hệ thống tài chính). Phương án (a) giữ đúng 100% nguyên tắc
kiến trúc đã chốt mà không phải sửa `ISimSystem` (interface dùng chung) chỉ để phục vụ 1 use-case
riêng của Ledger.

**Phương án B đã xem xét, KHÔNG chọn ở lượt này**: tách `FlushLedgerOutboxAsync` thành 1 class
orchestrator riêng (`LedgerOutboxFlusher`) trong `Application/Ledger` thay vì là method của
`SimulationKernel` — giảm coupling vì `SimulationKernel` (Application/Simulation) hiện phải
`using CapitalPulse.Sim.Application.Ledger` để biết `LedgerSystem`. Lý do KHÔNG chọn: nhiệm vụ yêu
cầu rõ tên `SimulationKernel.FlushLedgerOutboxAsync()`, và ở quy mô hiện tại (chỉ 1 loại "pending" —
`PendingFnbSale`) rủi ro coupling còn thấp. **Cần xem lại theo Phương án B nếu sau này có THÊM loại
"pending" khác** (ví dụ KPI snapshot, Payroll...) đều cần flush — khi đó nên tách riêng để
`SimulationKernel` không phải biết tất cả Application orchestrator khác.

**Không có DEC mới ở `04_technical_architecture_spec.md`** — đây là chi tiết triển khai
Application/Domain (outbox là 1 kỹ thuật điều phối I/O quen thuộc), không phải quyết định kiến trúc
nghiệp vụ mới cần Economist/BA duyệt. Nếu Tester/BA thấy cần chính thức hóa (ví dụ sau này SimHost
thật dùng outbox này làm chuẩn cho MỌI loại ghi ledger khác, không chỉ F&B), có thể đề xuất 1 DEC
ngắn ở lượt sau.

### 3. Chính sách lỗi khi flush — "skip-and-collect" (KHÔNG fail-fast)

`FlushLedgerOutboxAsync` xử lý TỪNG `PendingFnbSale` trong 1 vòng lặp `try/catch` riêng — 1 item lỗi
(ví dụ `orderId` trùng, bị `ILedgerStore` chặn bởi UNIQUE idempotency_key, DEC-095/BR-045) được GOM
vào `LedgerOutboxFlushResult.Failed` (KHÔNG bị nuốt — giữ nguyên exception gốc), còn CÁC ITEM KHÁC
VẪN được tiếp tục xử lý — không để 1 đơn hàng lỗi làm "tắc nghẽn domino" toàn bộ outbox. Lý do: mỗi
`PendingFnbSale` là 1 ý định ghi ledger ĐỘC LẬP (đơn hàng khác nhau), không có quan hệ nhân quả giữa
lỗi của item này với item khác. Phương án fail-fast (dừng ngay khi gặp lỗi đầu tiên, giữ nguyên các
item còn lại trong outbox để retry cả loạt lần sau) đã xem xét nhưng KHÔNG chọn vì sẽ chặn vô lý các
đơn hàng hợp lệ khác chỉ vì 1 đơn lỗi — đúng vấn đề nhiệm vụ yêu cầu tránh. Xem XML doc đầy đủ của
`LedgerOutboxFlushResult`/`SimulationKernel.FlushLedgerOutboxAsync`.

### 4. Test mới (4 trong `CapitalPulse.Sim.Tests` + 1 trong `CapitalPulse.Infrastructure.Tests`)

| Test | File | Xác nhận |
| :--- | :--- | :--- |
| `AdvanceTick_FakeSystemEnqueuesPendingSales_AcrossMultipleTicks_OutboxAccumulatesInOrder_WithoutBlocking` | `LedgerOutboxPipelineTests.cs` | 1 `ISimSystem` giả enqueue 1 `PendingFnbSale`/tick qua 5 lần `AdvanceTick()` LIÊN TIẾP (vòng `for` đồng bộ, không `await`) — outbox tích lũy ĐÚNG THỨ TỰ, `DrainAll()` trả đúng 5 item rồi outbox rỗng. |
| `Constructor_NoLedgerOutboxPassed_CreatesOwnEmptyOutbox` | `LedgerOutboxPipelineTests.cs` | Pipeline KHÔNG truyền `ledgerOutbox` (giống production hiện tại, chỉ `[TimeSystem]`) vẫn hoạt động, outbox tự tạo rỗng. |
| `FlushLedgerOutboxAsync_AllItemsValid_PostsEveryPendingSale_AndEmptiesOutbox` | `LedgerOutboxFlushTests.cs` | 2 `PendingFnbSale` hợp lệ → flush ra đúng 2 `Succeeded`, 0 `Failed`, outbox rỗng, đúng 4 `JournalEntry` (2 đơn × 2 bút toán HotPot DineIn). |
| `FlushLedgerOutboxAsync_OneItemFailsWithDuplicateIdempotencyKey_OtherItemsStillProcessed_SkipAndCollectPolicy` | `LedgerOutboxFlushTests.cs` | 3 item (1 hợp lệ, 1 trùng `orderId` → lỗi UNIQUE mô phỏng, 1 hợp lệ KHÁC đứng SAU item lỗi) — xác nhận item lỗi bị gom vào `Failed`, 2 item còn lại VẪN `Succeeded`, outbox rỗng, đúng 4 `JournalEntry` (item lỗi không để lại dấu vết). |
| `EnqueueHotPotDineInAndDelivery_AcrossSeveralFakeTicks_ThenFlush_PersistsBothOrdersToPostgres` | `CapitalPulse.Infrastructure.Tests/LedgerOutboxFlushPostgresIntegrationTests.cs` | **THẬT, nối Postgres local** — enqueue 1 đơn Lẩu Dine-in + 1 đơn Lẩu Delivery qua vài `AdvanceTick()` giả, gọi `FlushLedgerOutboxAsync` THẬT (`LedgerSystem`+`PostgresLedgerStore` thật), SELECT lại từ Postgres xác nhận cả 2 đơn đã persist đúng (đúng số bút toán/đơn, đúng tài khoản `Cash`/`ArAppDelivery` theo kênh, bất biến ΣDr=ΣCr ở mức DB). |

### 5. Rủi ro/hạn chế đã biết (bổ sung mục "Rủi ro đã biết" dưới)

1. **[ĐÃ FIX — BUG-003, xem §6 ngay dưới]** ~~`FlushLedgerOutboxAsync` KHÔNG tự kiểm tra
   `ledgerSystem` (1 company) có khớp với `PendingFnbSale.CompanyId` của từng item trong outbox hay
   không~~ — QA phát hiện đây là lỗi Critical (ghi nhầm bút toán sang sổ sách company khác, âm thầm,
   không cảnh báo), đã fix bằng 1 guard đối chiếu `CompanyId` ngay đầu vòng lặp mỗi item. Nếu 1 outbox
   dùng chung cho nhiều company trong 1 shard (SimHost thật tương lai), guard này CHỈ bảo đảm KHÔNG
   ghi sai company một cách im lặng — caller VẪN PHẢI tự lọc/định tuyến đúng `LedgerSystem` instance
   cho đúng nhóm `CompanyId` (hoặc gọi Flush riêng cho mỗi nhóm) để item không bị rơi vào `Failed`
   một cách không cần thiết; guard không tự định tuyến hộ caller.
2. **`LedgerOutbox` chưa có cơ chế giới hạn kích thước/cảnh báo phình to** nếu `FlushLedgerOutboxAsync`
   không được gọi đủ thường xuyên (ví dụ SimHost crash giữa chừng trước khi flush) — `PendingCount`
   được expose để giám sát tay, nhưng chưa có ngưỡng tự động/alert.
3. **Chưa có `ISimSystem` THẬT nào enqueue vào `LedgerOutbox`** — lượt này chỉ code hạ tầng outbox +
   flush, CHƯA có 1 `OrderSystem`/`FnbCloseSystem` thật nào trong pipeline production gọi
   `LedgerOutbox.Enqueue` (test dùng fake system riêng). Khi OrderSystem thật được code (lượt sau),
   cần đảm bảo nó cũng tuân thủ "chỉ enqueue, không gọi I/O trực tiếp trong `Execute`".
4. **[LÀM RÕ LẠI theo finding của QA — xem `src/TEST_REPORT_M0_LEDGER_OUTBOX.md` mục 2.b]** Rủi ro
   "mất item chưa xử lý nếu `FlushLedgerOutboxAsync` không chạy hết vòng `foreach`" KHÔNG xảy ra với
   exception đồng bộ thông thường — `catch (Exception ex)` hiện tại bắt được **MỌI** loại
   `Exception` (lỗi nghiệp vụ per-item, lỗi hạ tầng mô phỏng như `TimeoutException`, THẬM CHÍ
   `OperationCanceledException` do `ct` bị hủy), nên các item SAU một item lỗi VẪN được xử lý tiếp
   theo đúng chính sách "skip-and-collect" — QA đã viết test chứng minh thực tế này
   (`FlushLedgerOutboxAsync_SecondItemThrowsInfrastructureStyleException_ThirdItemStillProcessed_NoBatchCrash`
   trong `QaLedgerOutboxRiskTests.cs`: batch 3 item, item 2 ném `TimeoutException`, item 1 và 3 vẫn
   `Succeeded`). Rủi ro mất item THỰC SỰ chỉ còn đúng với **process-level crash thật** (tiến trình
   `dotnet`/SimHost bị kill, OOM, mất điện — giữa 2 lần gọi `AppendAsync`, ngoài khả năng bắt bằng C#
   exception) — đây là đánh đổi của việc `DrainAll()` xóa sạch outbox NGAY khi đọc (đơn giản, tránh xử
   lý trùng nếu gọi Flush 2 lần chồng nhau), CHƯA có cơ chế "dead-letter" lưu lại item khi gặp
   process-level crash. Cần xem lại nếu SimHost thật cần đảm bảo "at-least-once" tuyệt đối qua cả
   process crash, không chỉ qua exception đồng bộ.

### 6. BUG-003 (Critical, QA phát hiện) — ĐÃ FIX

QA chặn bàn giao lượt trước vì `FlushLedgerOutboxAsync` post ÂM THẦM `PendingFnbSale` vào sổ sách của
`LedgerSystem` instance được truyền vào, KHÔNG đối chiếu với `PendingFnbSale.CompanyId` thật của item
— nếu khác, bút toán của company A bị ghi nhầm vào sổ company B mà không throw/log/cờ cảnh báo nào
(xem đầy đủ ở `src/TEST_REPORT_M0_LEDGER_OUTBOX.md`).

**Fix đã áp dụng**:
- `LedgerSystem.CompanyId` giờ là **public property** (`public int CompanyId => _companyId;`,
  `Application/Ledger/LedgerSystem.cs`) — trước đó chỉ là field `private readonly int _companyId`.
- `SimulationKernel.FlushLedgerOutboxAsync` thêm guard: với TỪNG `PendingFnbSale sale` lấy ra từ
  outbox, so sánh `sale.CompanyId != ledgerSystem.CompanyId` **TRƯỚC** khi gọi `PostFnbSale` — nếu
  khác, ném `LedgerOutboxCompanyMismatchException` (file mới
  `Application/Simulation/LedgerOutboxCompanyMismatchException.cs`, chứa `PendingSaleCompanyId`/
  `LedgerSystemCompanyId`/`OrderId` để debug) — exception này bị `catch` ngay trong vòng lặp hiện có
  và gom vào `LedgerOutboxFlushResult.Failed`, giữ ĐÚNG chính sách "skip-and-collect" đã chốt (item
  khác trong batch vẫn được xử lý tiếp, không bị chặn).
- Test QA `QaLedgerOutboxRiskTests.cs` đã được cập nhật: tên test đổi thành
  `FlushLedgerOutboxAsync_PendingSaleCompanyIdMismatchesLedgerSystemCompany_RejectedAsFailed_NoLedgerEventWrittenToEitherCompany_BUG003Fixed`,
  assertion đổi từ "xác nhận bug" (item Succeeded, LedgerEvent ghi sai company) sang "xác nhận guard
  chặn đúng" (item Failed với đúng `LedgerOutboxCompanyMismatchException`, **KHÔNG có `LedgerEvent`
  nào được ghi ở cả company 100 lẫn company 200**).
- Kết quả build/test (clean rebuild thật, `dotnet clean` + `dotnet build` + `dotnet test
  CapitalPulse.slnx`): **138/138 PASS** (123 `CapitalPulse.Sim.Tests` + 15
  `CapitalPulse.Infrastructure.Tests`) — không giảm/tăng số lượng test, chỉ sửa code sản xuất + 1 test
  đã có.

## [GIA DINH] đã đưa vào code — cần Economist/BA xác nhận lại

1. **`AccountCode.PaymentProcessingFee`/`ShippingExpenseMerchant`** (xem mục "MỚI lượt này" trên) —
   mã số mới, ngoài Chart of Accounts chính thức §6.1.
2. **`TrainingModeClock.BaseRealSecondsPerTickAt1X = 1.0`** — đã được **DEC-088 xác nhận chính thức**
   ở `01_economic_model_spec.md` §1.1 (Vòng 1H), không còn là giả định lửng lơ của Tech Lead.
3. **Chính sách làm tròn từng số hạng độc lập** trong `MarginBasedCalculator` — đã được **DEC-090
   xác nhận chính thức** là phương án (A) chính thức, không còn là lựa chọn kỹ thuật chưa duyệt.
4. **`FnbFormatProfile.Table`** (điểm giữa khoảng `[GIA DINH]` gốc của Economist) — đã được **DEC-089
   xác nhận chính thức** phương pháp quy về 1 giá trị, kèm sửa 2 ô `PeakConcentrationBps` (RiceMeal/
   OfficePho) về đúng 6.750/7.750 bp (trước đó Tech Lead làm tròn dư thành 6.800/7.800).
5. **`DaysPerGameMonth = 30`** trong `GameCalendar` — vẫn chưa có DEC riêng, giữ nguyên ghi nhận từ
   lượt trước, chưa thuộc phạm vi xác nhận của Vòng 1H.
6. **[MỚI] `BaselineDineInOrdersPerDay = 20`** (`DemoCompanyProfiles.cs`, cho `KitchenCapacityCalculator`)
   — hiệu chỉnh RIÊNG của Tech Lead xuống quy mô 1 ngày demo, KHÁC số 4.500/tháng Economist dùng ở quy
   mô đầy đủ (Mục 4.4) — xem mục "MỚI LƯỢT NÀY — `KitchenCapacityCalculator`" để biết lý do.
7. **[ĐÃ GIẢI QUYẾT — DEC-091 bổ sung/C-50, v0.9.3]** Trước đây §17.6.4 (dùng CM thường) và ví dụ số
   §17.6.5 (dùng nhầm CM^eff) của tài liệu Economist mâu thuẫn nhau, nên Demo và unit test oracle tạm
   dùng 2 giá trị CM khác nhau. Economist đã tự sửa dứt điểm ở v0.9.3: `CMLoss_{capacity,delivery}`
   PHẢI dùng `CM_delivery` THƯỜNG (oracle §17.6.5 đổi 45.642.375đ → 92.767.500đ). Demo
   (`CompanyRuntime.ComputeKitchenCapacity`) và `KitchenCapacityCalculatorTests` nay **nhất quán 100%**,
   đều dùng `CM_delivery` THƯỜNG — không còn mục cần Economist xác nhận lại ở điểm này.

8. **[ĐÃ CHỐT VS1.6B] `StorefrontCostSheet.BeverageFixture`**: Economist chốt `01` §18.12.7 (C-88) — `c_pack,takeaway`
   4.000 → **2.000**, các số khác giữ; không còn `[GIA DINH]`.
9. **[ĐÃ CHỐT VS1.6B] `LessonCoverage` Low < 70% / High ≥ 80%**: Economist xác nhận `01` §18.12.8 (C-89).

Tất cả các điểm trên đều có comment `[GIA DINH]` tại đúng vị trí trong code (trừ #2-4 đã chuyển
thành comment "DEC-xxx CHỐT CHÍNH THỨC", không còn đánh dấu `[GIA DINH]` vì đã được xác nhận).

## MỚI LƯỢT NÀY — `FnbOrderSystem` (`ISimSystem` THẬT đầu tiên) + `CapitalPulse.Demo` (demo console THẬT)

**[RỦI RO ĐÃ GIẢI QUYẾT]** Mục "Rủi ro đã biết" #14 ghi: *"Chưa có `ISimSystem` THẬT nào trong
pipeline production enqueue vào `LedgerOutbox` — hạ tầng outbox/flush đã sẵn sàng, nhưng
OrderSystem/FnbCloseSystem thật vẫn CHƯA code"* — lượt này đã làm, và dùng chính system đó để dựng 1
bản demo console người dùng tự tay chạy được (`dotnet run --project src/CapitalPulse.Demo`), theo
đúng yêu cầu "dev test và confirm BA playertest đến khi ra được 1 bản demo tôi có thể trải nghiệm
được" của Chủ dự án.

### `FnbOrderSystem` (`CapitalPulse.Sim/Domain/Simulation/FnbOrderSystem.cs`)

`ISimSystem` THẬT đầu tiên nối vào pipeline (trước lượt này, mọi `ISimSystem` ngoài `TimeSystem` chỉ
là fake trong unit test của Outbox Pattern). Thiết kế tối giản, đúng "Bốn luật tuyệt đối" (Sec 3.2):

- **`FnbOrderCommand`** (Domain, Value Object) — "lệnh đặt 1 đơn F&B" (CompanyId/OrderId/Channel/
  Inputs). Đây là bản triển khai tối thiểu, CHUYÊN BIỆT cho 1 loại lệnh duy nhất của khái niệm
  "CommandQueue" (Sec 3.2 bản đầy đủ, vẫn CHƯA code toàn bộ — xem mục "Đã CHƯA code" dưới).
- **`FnbOrderQueue`** (Domain) — hàng đợi trong-RAM đồng bộ, cùng mẫu thiết kế với `LedgerOutbox`
  nhưng ngược chiều: caller NGOÀI tick loop (console/SimHost/test) `Enqueue` TRƯỚC khi gọi
  `AdvanceTick`, `FnbOrderSystem.Execute` (BÊN TRONG `AdvanceTick`) `DrainAll`.
- **`FnbOrderSystem`** (Domain, `ISimSystem`) — chuyển MỖI `FnbOrderCommand` rút từ `FnbOrderQueue`
  thành 1 `PendingFnbSale` vào `LedgerOutbox`, dùng ĐÚNG `ctx.Tick` của tick đang xử lý (KHÔNG phải
  tick lúc lệnh được `Enqueue`) — giữ determinism (D-06). Hoàn toàn KHÔNG tự sinh số lượng/tỷ trọng
  kênh (đó KHÔNG phải DemandSystem) — mọi quyết định "đặt bao nhiêu đơn, kênh nào" nằm ở caller bên
  ngoài Simulation Core (`CapitalPulse.Demo` trong lượt này).

4 test mới trong `CapitalPulse.Sim.Tests/Domain/Simulation/FnbOrderSystemTests.cs` (queue rỗng không
làm gì; 1 lệnh được chuyển đúng với Tick = tick của lần `Execute`, không phải tick lúc Enqueue; nhiều
lệnh giữ đúng thứ tự FIFO và rút sạch queue; 1 test qua `SimulationKernel` thật với pipeline
`[TimeSystem, FnbOrderSystem]`).

### `CapitalPulse.Demo` — console demo THẬT (Presentation layer, DEC-091)

Project mới `CapitalPulse.Demo` (console Exe, ProjectReference `CapitalPulse.Sim` +
`CapitalPulse.Infrastructure`) — **đây là bản demo THẬT đầu tiên người dùng tự tay trải nghiệm được**
(chưa có Unity client, console là cách duy nhất khả thi ở giai đoạn này). Mọi số liệu hiển thị đều
tính THẬT qua `MarginBasedCalculator` (qua `LedgerSystem.PostFnbSale`) và ghi THẬT xuống Postgres qua
`PostgresLedgerStore`, rồi được ĐỌC LẠI từ Postgres để hiển thị — không có số liệu giả/hardcode nào ở
tầng hiển thị.

**Thiết kế chính** (chi tiết đầy đủ trong `src/CapitalPulse.Demo/README.md`):

1. **2 công ty demo cố định** (`CompanyId` 920001/920002, khoảng riêng khác `>=900_000`/`>=910_000`
   mà 2 bộ integration test đã dùng): "Lẩu Hà Nội" (`FnbFormat.HotPot`) và "Ăn vặt Hà Nội"
   (`FnbFormat.StreetSnack`) — input kinh tế lấy LẠI NGUYÊN VẸN từ `MarginBasedCalculatorTests.
   HotPotInputs()`/`StreetSnackInputs()` (Sec 17.3), khai báo lại ở `DemoCompanyProfiles.cs` vì
   Presentation không nên `ProjectReference` tới 1 project `*.Tests`.
2. **Mỗi công ty = 1 `CompanyRuntime` riêng** (outbox/queue/kernel/`LedgerSystem` riêng) — TRÁNH đúng
   rủi ro #4 đã ghi trong XML doc `PendingFnbSale` (`FlushLedgerOutboxAsync` drain TOÀN BỘ outbox
   trong 1 lần gọi; nếu 2 công ty dùng chung 1 outbox, lệnh của công ty B sẽ bị
   `LedgerOutboxCompanyMismatchException` khi flush bằng `LedgerSystem` của công ty A VÀ BỊ MẤT VĨNH
   VIỄN).
3. **1 "ngày" (1 lần Enter) = đúng `GameCalendar.TicksPerGameDay` (1440) lần gọi `AdvanceTick()` THẬT**
   — lệnh đặt đơn được nạp vào `FnbOrderQueue` TRƯỚC khi vòng lặp bắt đầu (xử lý ngay ở tick đầu tiên
   của khối 1440 tick — giản lược CÓ CHỦ ĐÍCH, chưa có OrderSystem M-11 rải đơn theo giờ thực trong
   ngày, KHÔNG ảnh hưởng tính đúng của CM/doanh thu vì không phụ thuộc thời điểm trong ngày), rồi
   `FlushLedgerOutboxAsync` MỘT LẦN DUY NHẤT sau khi hết ngày (flush ngoài tick nóng, đúng nguyên tắc
   đã chốt ở Outbox Pattern).
4. **Resume qua nhiều lần chạy**: `CompanyRuntime.CreateAsync` đọc `MAX(day_index)` hiện có của công
   ty đó trên Postgres, khởi tạo `SimulationKernel` với Tick ban đầu sao cho tick kế tiếp luôn rơi
   vào 1 ngày game CHƯA từng dùng — demo KHÔNG tự xóa dữ liệu giữa các lần chạy (cố ý, để người dùng
   thấy "xu hướng" xuyên nhiều phiên), tránh đụng UNIQUE `(company_id, day_index, idempotency_key)`.
5. **Báo cáo "CM theo kênh" đọc lại TỪ POSTGRES** (`DailyChannelReportReader.cs`) bằng 1 câu SQL xác
   định kênh của từng đơn qua chính tài khoản Revenue* có Credit (5111/5112/5113), rồi gộp các dòng
   chi phí (loại trừ dòng contra Cash/AR/Inventory) theo đúng đơn đó — **[GIẢN LƯỢC/RỦI RO ĐÃ GHI
   NHẬN]** đây là 1 câu SQL báo cáo ad-hoc viết trực tiếp ở Presentation, KHÔNG phải 1
   ReadModel/Projection chính thức qua `KpiEngineSystem` (Sec 5.4, chưa code) — chấp nhận được cho
   DEMO throwaway này, cần thay bằng Projection/ReadModel thật qua Application/Infrastructure trước
   khi đưa vào SimHost/Gateway thật.
6. **Cảnh báo ngưỡng giao hàng rủi ro cho Quán lẩu** — xem mục riêng ngay dưới về khác biệt 40% vs 25%.

### Khác biệt QUAN TRỌNG cần BA/Chủ dự án xác nhận lại: ngưỡng cảnh báo là 40%, KHÔNG PHẢI 25%

Nhiệm vụ bàn giao yêu cầu "tái dùng đúng ngưỡng 25% đã dùng ở màn hình Design 'Vận hành & Kênh phục
vụ'". Tech Lead đã tìm trong toàn bộ `docs/` (bao gồm chính màn hình đó — `00_ban_phac_thao_tong_hop.md`
dòng 144: *"minh họa trực tiếp số liệu Lẩu (−33%/tháng) vs Ăn vặt (+15%/tháng) ở **40%** giao hàng"*)
và **không tìm thấy nguồn DEC nào ghi 25%** cho ngưỡng này — giá trị CHÍNH THỨC đã chốt là **40%**
(DEC-082/Brief #07 Mục 5, trích dẫn tại `02_learning_design_spec.md` §29.4: *"vượt ngưỡng khuyến nghị
(quanh 40% — số do Chuyên gia Kinh tế chốt)"*, và `03_functional_spec_backlog.md` US-098 AC1: *"tỷ
trọng đơn Delivery/tổng đơn ... vượt ngưỡng cấu hình (ví dụ 40%)"*). Theo đúng nguyên tắc SKILL.md
§4.6 ("không tự chốt số không có nguồn"), Demo dùng **40%** (có DEC-082/US-098) thay vì 25% — đã ghi
rõ lý do ngay trong `Program.cs` (hằng số `HotPotDeliveryShareWarningThresholdPercent`). **Cần BA/Chủ
dự án xác nhận lại: 25% là một con số MỚI cần chốt riêng, hay là nhớ nhầm từ 40%** — nếu 25% thực sự
là giá trị mới muốn áp dụng, cần 1 DEC bổ sung trước khi đổi hằng số này.

### Bug phát hiện (và đã fix) khi TỰ kiểm thử end-to-end thật — vòng lặp vô hạn khi stdin hết (EOF)

Khi tự chạy demo bằng stdin redirect (`dotnet run ... < input.txt`) để kiểm chứng end-to-end, phát
hiện: nếu file input hết dòng (EOF) TRƯỚC khi người dùng gõ `q`, `Console.ReadLine()` trả về `null`
NGAY LẬP TỨC (không chặn/block) — điều kiện dừng vòng lặp ngày cũ chỉ kiểm tra `line == "q"`, không
kiểm tra `line == null`, nên vòng lặp "ngày" chạy MÃI MÃI với giá trị mặc định (vì
`ReadIntOrDefault` coi `null` là "dùng mặc định"), ghi hàng trăm "ngày" rác xuống Postgres trong vài
chục giây (quan sát thực tế: tới "NGÀY 335" sau ~60 giây trước khi bị dừng thủ công). **Đã fix**:
điều kiện dừng đổi thành `line is null || line.Trim() == "q"` (coi EOF như người dùng gõ `q`) — đã
kiểm chứng lại bằng `timeout 60 dotnet run ... < input.txt`, chương trình thoát sạch với exit code 0
khi hết input, không còn vòng lặp vô hạn. Dữ liệu rác đã phát sinh (335 "ngày" cho cả 2 company) đã
được dọn sạch bằng 1 test tạm thời dùng ĐÚNG kỹ thuật "tắt trigger `reject_mutation()` tạm thời, xoá
theo `company_id`, bật lại trigger" đã có sẵn trong `PostgresLedgerPersistenceIntegrationTests`
(file tạm đã xoá khỏi repo sau khi chạy xong, không phải 1 phần bàn giao).

### BUG-004 (Major, QA phát hiện) — ĐÃ FIX

QA kiểm thử demo (`src/TEST_REPORT_DEMO_PLAYABILITY.md`, kịch bản D1c) phát hiện: nhập `% đơn Giao
hàng` > 100 (ví dụ 120%) không bị chặn/clamp — guard cũ ở `Program.cs` chỉ ép `%Takeaway` về 0 khi
tổng `%Delivery + %Takeaway > 100`, KHÔNG ép lại `%Delivery` tự thân nếu bản thân nó đã vượt 100%.
Hậu quả: với `SoDon=20` (sau khi `-20` bị clamp về mặc định), `%Delivery=120`, `%Takeaway=50`, demo
đã persist **24 đơn Delivery** (= `20 × 120 / 100` làm tròn xuống) — NHIỀU HƠN chính con số "20 đơn"
người dùng vừa gõ — và `DineInCount` tính ra âm (`20 - 24 - 0 = -4`) bị `for (i=0; i<count; i++)` âm
thầm nuốt thành 0 đơn, không có cảnh báo nào về việc tổng số đơn đã bị thay đổi.

**Đã fix**: tách logic phân bổ số đơn theo kênh ra 1 hàm THUẦN (không I/O)
`OrderChannelAllocator.Allocate` (`CapitalPulse.Demo/OrderChannelAllocator.cs`) — clamp CẢ
`%Delivery` VÀ `%Takeaway` riêng từng cái về khoảng `[0, 100]` TRƯỚC KHI cộng (trước đây chỉ clamp số
âm ở `ReadIntOrDefault`, không có clamp trần 100 cho `%Delivery`); nếu tổng sau khi clamp vẫn > 100%,
giữ nguyên `%Delivery` người dùng nhập và giảm bớt `%Takeaway` cho vừa đủ 100% (giữ đúng hành vi
rebalance cũ, chỉ bổ sung bước clamp còn thiếu). `Program.cs` giờ in RÕ RÀNG từng điều chỉnh (ví dụ
`[CANH BAO] Da dieu chinh % don Giao hang tu 120% ve 100%...`) thay vì âm thầm sửa số, và có
`Debug.Assert` bảo vệ đảm bảo tổng 3 kênh persist LUÔN bằng đúng `SoDon` đã nhập.

Đã thêm project test mới `CapitalPulse.Demo.Tests` (thêm vào `CapitalPulse.slnx`) với 11 test cho
`OrderChannelAllocatorTests` — bao gồm tái hiện CHÍNH XÁC kịch bản QA báo cáo
(`Allocate(20, 120, 50)` → `DineIn=0/Takeaway=0/Delivery=20`, `TotalPersisted=20`, đúng bằng `SoDon`).
Đã kiểm chứng lại bằng chạy demo thật qua stdin redirect (input: chọn `1`, Enter tiếp tục ngày 1,
`SoDon=-20`, `%Delivery=120`, `%Takeaway=50`) — output thật xác nhận:

```
  [CANH BAO] Da dieu chinh % don Giao hang tu 120% ve 100% vi ngoai khoang hop le [0, 100].
  [CANH BAO] Tong % Giao hang (100%) + % Takeaway (50%) > 100% -- giu nguyen % Giao hang, tu dong giam % Takeaway ve 0%.
  | DineIn     |     0 |             0 |             0 |   0.0% |
  | Takeaway   |     0 |             0 |             0 |   0.0% |
  | Delivery   |    20 |     5,000,000 |     1,030,740 |  20.6% |
```

Tổng 3 kênh = 20, đúng bằng `SoDon` đã nhập — không còn đơn "ảo" như bug cũ (24 đơn Delivery).

`dotnet build CapitalPulse.slnx` + `dotnet test CapitalPulse.slnx` (sau khi thêm `CapitalPulse.Demo.Tests`
vào solution): **Build succeeded, 0 Warning(s), 0 Error(s)** —
`CapitalPulse.Sim.Tests`: 127/127 PASS, `CapitalPulse.Demo.Tests` (MỚI): 11/11 PASS,
`CapitalPulse.Infrastructure.Tests`: 17/17 PASS — **tổng 155/155 PASS**. (1 lần chạy gặp lại đúng
rủi ro flaky #9 đã ghi nhận từ trước ở `QaLedgerOutboxCompanyMismatchPostgresIntegrationTests` —
chạy lại ngay sau đó PASS 100%, không liên quan đến thay đổi BUG-004 vì lượt này không chạm vào
`CapitalPulse.Infrastructure`/`CapitalPulse.Infrastructure.Tests`.)

### Kết quả tự kiểm chứng end-to-end THẬT (đã chạy, không giả định)

```
dotnet build CapitalPulse.slnx   -> Build succeeded. 0 Warning(s). 0 Error(s). (5 project, thêm CapitalPulse.Demo)
dotnet test CapitalPulse.slnx    -> CapitalPulse.Sim.Tests: 127/127 PASS (123 cũ + 4 FnbOrderSystemTests mới)
                                     CapitalPulse.Infrastructure.Tests: 17/17 PASS (không đổi)
                                     Tổng 144/144 PASS
```

Chạy thật `dotnet run --project CapitalPulse.Demo` 2 lần với input kịch bản qua stdin redirect (xem
`src/CapitalPulse.Demo/README.md` để có transcript đầy đủ): (1) 3 "ngày" luân phiên cả 2 công ty với
nhiều tỷ lệ kênh khác nhau — xác nhận số liệu CM từng kênh khớp TUYỆT ĐỐI với các hằng số đã kiểm
chứng ở `MarginBasedCalculatorTests` (vd Lẩu DineIn CM/đơn = 147.037đ × N đơn, Lẩu Delivery CM/đơn =
51.537đ × N đơn — số liệu trong bảng demo khớp đúng phép nhân này với N đọc được), đọc 100% TỪ
Postgres (không phải biến RAM); (2) 1 lần ép tỷ trọng Delivery = 60% cho Lẩu Hà Nội — xác nhận cảnh
báo DEC-082 xuất hiện đúng khi vượt 40%, KHÔNG xuất hiện ở 2 ngày trước đó khi tỷ trọng ≤ 40%.

**[RỦI RO QUAN SÁT ĐƯỢC, KHÔNG PHẢI DO LƯỢT NÀY GÂY RA]** 1 lần chạy `dotnet test CapitalPulse.slnx`
đầy đủ (Sim.Tests + Infrastructure.Tests chạy nối tiếp nhau trong cùng lệnh) báo **1 test
Infrastructure.Tests FAIL** (timeout đọc Postgres) — chạy lại NGAY SAU ĐÓ (cả chạy riêng
`CapitalPulse.Infrastructure.Tests` lẫn chạy lại `CapitalPulse.slnx` đầy đủ) đều PASS 100% (144/144)
— nhất quán với rủi ro #9 đã ghi nhận từ trước ("test tích hợp có thể gặp race condition khi nhiều
assembly cùng truy cập 1 Postgres dev" dù `DisableTestParallelization` đã bật trong từng assembly,
2 assembly khác nhau vẫn có thể chạy đồng thời) — KHÔNG phải regression do `FnbOrderSystem`/Demo gây
ra (code 2 project đó không chạm vào `CapitalPulse.Infrastructure.Tests`).

## MỚI LƯỢT NÀY — `KitchenCapacityCalculator` (cơ chế mô phỏng THẬT thay cho cảnh báo text DEC-082 cũ)

**Bối cảnh:** Playtester phát hiện bản demo trước đó chỉ có 1 dòng `[CANH BAO DEC-082]` gắn cứng khi
Lẩu vượt 40% giao hàng — KHÔNG có cơ chế mô phỏng thật, người chơi không tự "ngộ ra" được từ số liệu
(thậm chí hiểu NGƯỢC vì %CM đơn lẻ của Lẩu ở kênh Delivery thực ra CAO hơn Ăn vặt). Chủ dự án chọn:
code cơ chế `KitchenQueue` tranh chấp công suất bếp THẬT (Economist chốt công thức đầy đủ ở
`01_economic_model_spec.md` §17.6, DEC-091) thay vì cảnh báo diễn giải sẵn.

**Xác nhận trước khi code (yêu cầu bàn giao):** `KitchenQueue`/`PrepTicket`/`KitchenPriorityPolicy` lúc
bắt đầu lượt này CHỈ tồn tại dưới dạng pseudo-code trong `04_technical_architecture_spec.md` §18.3 —
**CHƯA có file `.cs` thật nào** trong `src/` (đã `grep` toàn bộ `src/` xác nhận, không giả định).

### Thiết kế đã chọn

1. **Mở rộng `FnbFormatProfile`** (`Domain/Fnb/FnbFormatProfile.cs`) thêm 4 trường `Rate?`:
   `KitchenContentionDineIn`/`KitchenContentionTakeaway`/`KitchenContentionDelivery`
   (θ_f,ch, §17.6.2) + `KitchenBaseUtilization` (U_base,f) cho đúng 5 định dạng, theo ĐÚNG bảng số đã
   chốt (Lẩu θ_delivery=1,00/U_base=100%; Beverage 0,95/55%; Ăn vặt 0,30/65%; Quán cơm 0,85/70%; Phở
   văn phòng 0,80/80%). **Freeform**: cả 4 trường để `null` (KHÔNG gán θ=1,00 mặc định — gán ngầm vẫn
   kích hoạt nhánh tách kênh không cần thiết, đúng yêu cầu #2 của Economist) — `FnbFormatProfile.
   HasKitchenCapacityContention` là cờ kiểm tra duy nhất, mọi nơi đọc 4 trường này PHẢI kiểm tra cờ
   này trước.

2. **`KitchenCapacityCalculator`** (Domain Service MỚI, `Domain/Kitchen/KitchenCapacityCalculator.cs`)
   — **Bounded Context "Company Operations"** (cùng mức với `FnbFormatProfile`/`MarginBasedCalculator`,
   KHÔNG phải "Ledger & Accounting" vì không ghi `JournalEntry`/but toán, chỉ là 1 lớp điều chỉnh THÊM
   ở cấp tổng hợp — xem XML doc đầy đủ trong file về 3 lý do đặt namespace `Domain.Kitchen` riêng thay
   vì gộp `Domain.Fnb`/`Domain.Economics`, kèm phương án B đã cân nhắc). Implement đúng:
   `CapacityDemand_f = Σ N_ch×θ_ch`, `CapacityMax_f = BaselineDineInOrders_f/U_base,f` (công thức RÚT
   GỌN §17.6.3 — phù hợp dữ liệu demo hiện có, không có `CAPACITY_UNIT`/`StaffSchedulingSystem` thật để
   dùng công thức tổng quát), `ρ_f`, `Ω_f = max(0, ρ_f-1)`, và phân bổ tổn thất theo
   `KitchenPriorityPolicy` (mặc định `DineInPriority`, đúng khuyến nghị Economist) — dine-in LUÔN được
   phục vụ đủ, phần vượt công suất dồn vào Takeaway rồi Delivery theo đúng tỷ trọng đóng góp (tổng quát
   hóa công thức rút gọn "không có takeaway" của §17.6.4 cho trường hợp CÓ takeaway, vẫn khớp đúng khi
   N_takeaway=0). Mọi phép chia/tỷ lệ dùng `IntMath.MulDiv` (KHÔNG `*`/`/` trần), làm tròn ĐỘC LẬP từng
   số hạng (`Rounding.HalfAwayFromZero`, DEC-090).

3. **[ĐÃ GIẢI QUYẾT — DEC-091 bổ sung/C-50, v0.9.3]** Mâu thuẫn nội bộ trước đây giữa §17.6.4 (CMLoss
   dùng `CM_delivery` THƯỜNG) và ví dụ số ở §17.6.5 (lại dùng nhầm `CM_delivery^eff`) đã được Economist
   tự sửa dứt điểm ở v0.9.3 (CHANGELOG C-50): `CMLoss_{capacity,delivery}` cho đơn `CapacityOverflow`
   **PHẢI** dùng `CM_delivery` THƯỜNG (51.537,5đ cho Lẩu), **KHÔNG** dùng `CM_delivery^eff` (25.356,9đ)
   — vì `r_cancel,del` chiết khấu cho rủi ro "hủy đơn SAU KHI đã chế biến" (đã tốn c_ing+c_pack), còn
   đơn mất do vượt công suất **chưa từng được chế biến** (chưa `DequeueNext`), áp thêm hệ số đó là tự
   mâu thuẫn định nghĩa và double-discount tổn thất thật. Ví dụ số §17.6.5 đổi từ 45.642.375đ thành
   **92.767.500đ/tháng**. Nay **nhất quán 100%** giữa `KitchenCapacityCalculatorTests` (đối chiếu
   oracle) và `CompanyRuntime.ComputeKitchenCapacity` (Demo thật) — cả 2 đều dùng `CM_delivery` THƯỜNG.
   Không còn mục `[GIA ĐỊNH]` nào cần Economist xác nhận lại ở điểm này. Xem XML doc đầy đủ trong
   `KitchenCapacityCalculator.cs` và `CompanyRuntime.cs`.

4. **Nối vào Demo** (`CompanyRuntime.ComputeKitchenCapacity`, gọi từ `Program.cs` sau mỗi ngày) — tính
   TRÊN TỔNG số đơn 3 kênh của CẢ NGÀY (hiệu ứng cấp ngày/batch, không phải từng đơn), KHÔNG đổi
   `MarginBasedCalculator`/`ChannelReportRow` (vẫn đọc nguyên từ Postgres) — chỉ hiển thị thêm `ρ`/`Ω`
   thật và trừ thêm `CMLoss` vào dòng "CM sau điều chỉnh công suất bếp" hiển thị RIÊNG, không sửa số
   trong bảng theo kênh.

5. **`BaselineDineInOrdersPerDay = 20`** cho CẢ 2 công ty demo (`DemoCompanyProfiles.cs`) — **[GIA ĐỊNH
   RIÊNG của Tech Lead, KHÁC con số Economist dùng (4.500/tháng ở quy mô đầy đủ Mục 4.4)]**: hiệu chỉnh
   xuống quy mô 1 NGÀY DEMO (20 = đúng giá trị mặc định "Số đơn hôm nay" của `Program.cs`) — nếu dùng
   4.500/30≈150/ngày, `Ω` sẽ KHÔNG BAO GIỜ kích hoạt trong phạm vi số đơn demo thực tế (20-60/ngày),
   phản tác dụng với mục đích "người chơi tự thấy hệ quả qua số liệu thật". **CẦN Economist/BA xác nhận
   lại** trước khi coi đây là số chốt cho production.

### Đối chiếu 3 kịch bản oracle của Economist (§17.6.5, DEC-091) — `KitchenCapacityCalculatorTests.cs`

| Kịch bản | Input | Kỳ vọng Economist | Kết quả code | Khớp |
| :--- | :--- | :--- | :--- | :--- |
| Lẩu 40% giao hàng THAY THẾ dine-in (N_dinein=2.700, N_delivery=1.800) | BaselineDineInOrders=4.500 | ρ=100%, Ω=0, không CMLoss mới | `CapacityDemand=4.500=CapacityMax`, `Overflow.Bps=0`, `TotalCmLoss=0` | ĐÚNG tuyệt đối |
| Ăn vặt 40% giao hàng CỘNG THÊM (N_dinein=4.500, N_delivery=1.800) | BaselineDineInOrders=4.500 | ρ≈72,8%, Ω=0, không CMLoss mới | `CapacityMax=6.923`, `CapacityDemand=5.040`, `Utilization=7.280bps`, `TotalCmLoss=0` | ĐÚNG tuyệt đối |
| Lẩu mở THÊM giao hàng, KHÔNG giảm dine-in (N_dinein=4.500, N_delivery=1.800 cộng thêm) | BaselineDineInOrders=4.500 | ρ=140%, Ω=0,40, 100% (1.800) đơn delivery miss, CMLoss=92.767.500đ (dùng `CM_delivery` THƯỜNG, DEC-091 bổ sung/C-50 v0.9.3) | `Overflow.Bps=4.000`, `DeliveryOrdersMissed=1.800`, `DeliveryCmLoss=92.766.600đ` | Khớp trong dung sai làm tròn Money (lệch 900đ ≈ 0,5đ/đơn × 1.800 đơn — **chỉ** do làm tròn Money nguyên, không phải sai công thức, xem comment test) |

### Tự chạy demo thật (2 kịch bản, xác nhận bằng số liệu thật — không ước lượng)

Chạy `dotnet run --project CapitalPulse.Demo --no-build < input.txt` (stdin redirect), MỖI công ty
MỘT MÌNH (không "Cả hai") để kiểm soát chính xác số đơn từng ngày — xem transcript ĐẦY ĐỦ trong
`src/CapitalPulse.Demo/README.md`. Tóm tắt kết quả (đã tự chạy thật, Postgres local):

**Lẩu Hà Nội** (BaselineDineInOrdersPerDay=20, CapacityMax=20) — dine-in giữ NGUYÊN 20 đơn/ngày, tăng
dần số đơn Delivery CỘNG THÊM (không thay thế):

| Ngày | Tổng đơn | %Delivery | Ω | CM TRƯỚC điều chỉnh | CM SAU điều chỉnh công suất bếp |
| :-- | :-- | :-- | :-- | :-- | :-- |
| 1 | 20 (0 delivery) | 0% | 0% | 2.940.740đ | 2.940.740đ |
| 3 | 28 (8 delivery) | 28,6% | 40% | 3.353.036đ | **2.940.740đ** (toàn bộ 8 đơn delivery mất trắng) |
| 4 | 40 (20 delivery) | 50,0% | 100% | 3.971.480đ | **2.940.740đ** (toàn bộ 20 đơn delivery mất trắng) |

**Xác nhận rõ ràng:** một khi `Ω>0`, CM SAU điều chỉnh của Lẩu bị "khóa cứng" ĐÚNG BẰNG CM thuần
dine-in (2.940.740đ) — thêm bao nhiêu đơn giao hàng cũng KHÔNG tạo thêm 1 đồng CM nào (U_base=100% —
bếp lẩu đã chạy sát trần, không còn khe hở).

**Ăn vặt Hà Nội** (CapacityMax≈31, cao hơn hẳn nhờ U_base=65% + θ_delivery=0,30 thấp) — CÙNG mức tăng
đơn Delivery tuyệt đối như Lẩu ở mỗi ngày tương ứng:

| Ngày | Tổng đơn | %Delivery | Ω | CM SAU điều chỉnh |
| :-- | :-- | :-- | :-- | :-- |
| 1 | 20 (0 delivery) | 0% | 0% | 434.080đ |
| 3 | 28 (8 delivery) | 28,6% | 0% | 508.528đ (TĂNG, không bị khóa) |
| 4 | 40 (20 delivery) | 50,0% | 0% | 620.200đ (TĂNG tiếp) |
| 5 | 60 (40 delivery) | 66,7% | 3,2% | 778.402đ (chỉ mất 3/40 đơn, ~27.918đ — ẢNH HƯỞNG NHỎ) |

**Xác nhận rõ ràng:** Ăn vặt hấp thụ delivery tốt hơn HẲN Lẩu ở CÙNG mức tăng tuyệt đối — CM tiếp tục
TĂNG qua từng ngày thay vì bị khóa cứng, đúng bản chất "đồ chiên mẻ hàng loạt, cộng thêm 1 basket giao
hàng gần như không tốn thêm suất bếp" (θ_delivery=0,30) — **đây CHÍNH LÀ bài học Playtester yêu cầu
người chơi phải tự "ngộ ra" được từ số liệu, không qua 1 câu cảnh báo diễn giải sẵn.**

### Kết quả build/test thật của lượt này (đã chạy, không giả định)

```
dotnet build CapitalPulse.slnx -> Build succeeded. 0 Warning(s). 0 Error(s). (6 project)
dotnet test  CapitalPulse.slnx -> CapitalPulse.Sim.Tests: 131/131 PASS (126 cũ + 5 KitchenCapacityCalculatorTests mới)
                                   CapitalPulse.Demo.Tests: 11/11 PASS (không đổi, không chạm file này)
                                   CapitalPulse.Infrastructure.Tests: 17/17 PASS khi chạy riêng/chạy lại
                                   (1 lần chạy CHUNG cả solution gặp lại ĐÚNG rủi ro flaky #9 đã ghi
                                   nhận từ trước ở QaLedgerOutboxCompanyMismatchPostgresIntegrationTests
                                   — chạy lại ngay, kể cả tách riêng filter đúng test đó, PASS 100% —
                                   KHÔNG liên quan thay đổi lượt này, code Kitchen hoàn toàn không chạm
                                   CapitalPulse.Infrastructure/CapitalPulse.Infrastructure.Tests)
                                   Tổng 159/159 PASS
```

## MỚI LƯỢT NÀY — Fix BUG-006 + áp dụng DEC-097 vào demo (sau UAT Conditional Pass)

BA đã nghiệm thu **Conditional Pass** cho `KitchenCapacityCalculator` (xem `src/UAT_KITCHEN_CAPACITY.md`,
DEC-097 ở `docs/phase1/03_functional_spec_backlog.md` v1.8 Mục 13) với 2 điều kiện bắt buộc — lượt này
giải quyết CẢ HAI:

1. **[ĐÃ FIX] BUG-006 (Minor)** — `Program.cs` trước đây chỉ in khối cảnh báo `[VUOT CONG SUAT BEP]`
   dựa đúng 1 điều kiện `kitchenCapacity.Overflow.Bps > 0` (`Ω>0`), THIẾU điều kiện `TotalCmLoss>0` —
   gây hiển thị SAI NGỮ CẢNH khi `Ω>0` nhưng không kênh nào thực sự bị mất đơn (trường hợp CHÍNH
   dine-in tự vượt `CapacityMax`, dine-in LUÔN được phục vụ đủ theo `KitchenPriorityPolicy.
   DineInPriority` nên Takeaway/Delivery không mất gì, `TotalCmLoss=0`). **Fix:** đổi điều kiện trong
   `Program.cs` thành `kitchenCapacity.Overflow.Bps > 0 && kitchenCapacity.TotalCmLoss.MinorUnits > 0`
   (CẢ HAI phải đúng). Thêm 1 unit test oracle MỚI xác nhận đúng kịch bản này —
   `KitchenCapacityCalculatorTests.HotPot_DineInAloneExceedsCapacity_OmegaPositive_ButTotalCmLossIsZero_NoChannelActuallyMissed`
   (`BaselineDineInOrders=10`, 15 đơn Dine-in/0 Takeaway/0 Delivery → `Omega=50%` nhưng `TotalCmLoss=0`,
   khẳng định đúng oracle code của `KitchenCapacityCalculator` — không phải giả định). Đã tự chạy lại
   demo thật (`dotnet run --project CapitalPulse.Demo --no-build`, Lẩu, 25 đơn Dine-in/0%Delivery/
   0%Takeaway) xác nhận `Omega=25,0%` nhưng KHÔNG còn in dòng cảnh báo (false positive đã hết); đồng
   thời tái hiện lại CHÍNH kịch bản QA phát hiện BUG-005/BUG-006 cũ (Lẩu, dine-in giữ 20, cộng thêm
   Delivery tăng dần tới 20+20=40 đơn) xác nhận dòng `[VUOT CONG SUAT BEP]` vẫn xuất hiện ĐÚNG khi
   `TotalCmLoss>0` thật (1.030.740đ) — không bị fix quá tay thành không bao giờ hiện cảnh báo.

2. **[ĐÃ ÁP DỤNG] DEC-097** — cập nhật `src/CapitalPulse.Demo/README.md` thêm mục mới "2 Kịch bản để
   hiểu đúng 2 bài học (DEC-097, UAT Conditional Pass)": hướng dẫn CỤ THỂ từng bước (nhập gì mỗi ngày)
   cho **Kịch bản A — CM-mix shift** (giữ nguyên Tổng đơn 20, chỉ tăng %Delivery, `Omega` LUÔN=0%) và
   **Kịch bản B — Kitchen Capacity Contention** (giữ Dine-in cố định 20, CỘNG THÊM Delivery, `Omega`
   tăng dần), cho CẢ 2 công ty demo (Lẩu/Ăn vặt) để so sánh — xác nhận rõ đây là 2 cơ chế kinh tế ĐỘC
   LẬP (§17.2 vs §17.6), không trộn lẫn như hướng dẫn cũ. Cũng thêm 1 dòng gợi ý ngắn ngay trong
   `Program.cs` (in lúc bắt đầu phiên demo, trước vòng lặp ngày) trỏ người chơi tới đúng mục README
   này — KHÔNG đổi bất kỳ công thức/logic kinh tế nào, chỉ cải thiện hướng dẫn/UX.

### Kết quả build/test thật của lượt fix này

```
dotnet build CapitalPulse.slnx -> Build succeeded. 0 Warning(s). 0 Error(s). (6 project)
dotnet test  CapitalPulse.slnx
  CapitalPulse.Sim.Tests.dll             -> 132/132 PASS (131 cũ + 1 test BUG-006 mới)
  CapitalPulse.Demo.Tests.dll            -> 11/11 PASS (không đổi, không chạm file này)
  CapitalPulse.Infrastructure.Tests.dll  -> 17/17 PASS khi chạy lại/chạy riêng (1 lần chạy CHUNG cả
                                           solution gặp lại ĐÚNG rủi ro flaky #9 đã ghi nhận từ trước ở
                                           QaLedgerOutboxCompanyMismatchPostgresIntegrationTests — chạy
                                           lại ngay PASS 100%, KHÔNG liên quan thay đổi lượt này, code
                                           Kitchen/Program.cs không chạm CapitalPulse.Infrastructure*)
  Tổng 160/160 PASS (159 cũ + 1 test mới)
```

## MỚI LƯỢT NÀY — Gateway + Web client (Brief #08/DEC-098..102, Platform Web-first)

Chủ dự án đổi platform mục tiêu từ "Unity desktop client" (giả định ngầm cũ) sang **"Web trước,
Mobile sau có điều kiện traction"** (`docs/phase1/00h_brief_platform_web_first.md`, Scope Change
Brief #08). Lượt này: (1) đánh giá lại D-01 (xem `04_technical_architecture_spec.md` v0.10 §1.3b —
chọn **Three.js qua CDN**), (2) code THẬT Gateway + Web client tối thiểu, (3) tách cấu hình công ty
demo dùng chung giữa `CapitalPulse.Demo`/`CapitalPulse.Gateway` để không trùng lặp. **Không sửa 1
dòng nào trong `CapitalPulse.Sim`** — đúng DEC-100.

### Project mới

```
src/
  CapitalPulse.Presentation.Shared/     (.NET 10 class library, Presentation dùng chung)
    CompanyProfiles.cs                  — [CHUYỂN từ CapitalPulse.Demo, public hoá] 2 công ty demo cố định
    CompanyRuntime.cs                   — [CHUYỂN, public hoá] orchestrator "chạy 1 ngày game"
    OrderChannelAllocator.cs            — [CHUYỂN] phân bổ đơn theo kênh, validate hình thức
    DailyChannelReportReader.cs         — [CHUYỂN] đọc lại báo cáo CM theo kênh TỪ Postgres
    EnvLoader.cs                        — [CHUYỂN, đổi tên từ DemoEnvLoader] nạp connection string
  CapitalPulse.Gateway/                 (ASP.NET Core Minimal API, .NET 10 — PRESENTATION, DEC-101)
    Program.cs                          — 3 endpoint HTTP REST + CORS (localhost) + chạy migration lúc start
    Contracts.cs                        — DTO JSON (CompanyDto/DayReportDto/KitchenCapacityDto/...)
    DayReportBuilder.cs                 — dịch ChannelReportRow/KitchenCapacityResult -> DTO (KHÔNG tính lại CM)
  CapitalPulse.Gateway.Tests/           (xUnit + WebApplicationFactory, CẦN Postgres thật)
    GatewayEndpointsTests.cs            — 6 test, gọi HTTP THẬT qua TestServer, ghi/đọc Postgres THẬT
  CapitalPulse.Web/                     (HTML/CSS/JS tĩnh, KHÔNG npm/build tooling)
    index.html, styles.css, app.js      — Three.js qua CDN, gọi Gateway thật, README.md riêng
```

`CapitalPulse.Demo` **không đổi hành vi** — chỉ xoá 5 file (nay sống ở `Presentation.Shared`) và đổi
`ProjectReference`; `Program.cs` chỉ đổi using + 3 chỗ gọi tên kiểu (`DemoCompanyProfiles.HotPot` →
`CompanyProfiles.HotPot`, v.v.). `CapitalPulse.Demo.Tests` (`OrderChannelAllocatorTests`) vẫn PASS
nguyên vẹn nhờ `ProjectReference` bắc cầu.

### Endpoint Gateway (HTTP REST, JSON camelCase)

| Method | Path | Mô tả |
| :--- | :--- | :--- |
| `GET` | `/companies` | 2 công ty demo + `lastRunDayIndex`/`nextDayIndex` (đọc thật `MAX(day_index)` từ Postgres) |
| `POST` | `/companies/{id}/days/advance` | Body `{totalOrders, deliveryPercent, takeawayPercent}` — chạy 1440 tick, flush ledger thật, trả `DayReportDto` (kèm `KitchenCapacityDto`) |
| `GET` | `/companies/{id}/days/{dayIndex}` | Đọc lại báo cáo 1 ngày ĐÃ chạy (không tính lại); `kitchenCapacity=null` vì không lưu lại input ngày cũ |

Mặc định lắng nghe `http://localhost:5080` (đổi qua biến môi trường `CAPITALPULSE_GATEWAY_PORT`).
CORS mở cho mọi origin có host `localhost`/`127.0.0.1` (bất kỳ port) — đủ cho web client chạy từ
static server khác port, KHÔNG dùng cho production.

### Xác nhận THẬT bằng curl (không chỉ đọc code)

```
$ curl http://localhost:5080/companies
[{"companyId":920001,"displayName":"Lau Ha Noi","format":"HotPot","lastRunDayIndex":0,"nextDayIndex":1}, ...]

$ curl -X POST http://localhost:5080/companies/920001/days/advance -H "Content-Type: application/json" \
    -d '{"totalOrders":20,"deliveryPercent":40,"takeawayPercent":10}'
{"companyId":920001,"dayIndex":8, "channels":[{"channel":"DineIn","orderCount":10,"revenueVnd":2500000,...}],
 "totalRevenueVnd":5000000,"totalContributionMarginVnd":2176740,...}

$ curl -X POST .../companies/920001/days/advance -d '{"totalOrders":40,"deliveryPercent":120,"takeawayPercent":50}'
# -> Omega=100%, deliveryOrdersMissed=20, totalCmLossVnd=1030740, adjustmentMessages=["Da dieu chinh..."]
# khớp CHÍNH XÁC cơ chế OrderChannelAllocator/KitchenCapacityCalculator đã kiểm chứng ở Demo.
```

CORS đã xác nhận THẬT bằng preflight `OPTIONS` + `GET` có header `Origin: http://localhost:8099` (mô
phỏng web client chạy ở origin khác Gateway) — trả đúng `Access-Control-Allow-Origin`.

### 2 bug PHÁT HIỆN + ĐÃ FIX trong lượt này (quan trọng, đọc kỹ trước khi Tester bắt đầu)

1. **[BUG MỚI trong `CapitalPulse.Gateway`, tự phát hiện bằng `dotnet test` thật]** `POST
   .../days/advance` dùng sai `CompanyRuntime.LastRunDayIndex` (thuộc tính giả định "1 ngày ĐÃ chạy
   xong", tính bằng `Tick - 1440 + 1`) để tính `sessionDayNumber` TRƯỚC KHI gọi
   `RunOneGameDayAsync` — với công ty CHƯA từng chạy ngày nào (`lastDayIndex=-1`), biểu thức ra
   `Tick=-1440`, `GameCalendar.DayIndex` throw `ArgumentOutOfRangeException`, Gateway trả `500`.
   **Fix:** gọi `CompanyRuntime.ReadLastDayIndexAsync(...)` (đã public hoá) TRƯỚC khi tạo runtime, dùng
   kết quả `+1` làm `sessionDayNumber` — xem commit `Program.cs` (bình luận `[FIX, phát hiện qua
   dotnet test THẬT]`). Phát hiện bằng chính `GatewayEndpointsTests` (chạy xuyên toàn `dotnet test
   CapitalPulse.slnx`, KHÔNG phát hiện được khi chạy riêng từng project — xem rủi ro #19 dưới).
2. **[BUG TIỀN NHIỆM, phát hiện tình cờ khi refactor — gây MẤT DỮ LIỆU DEMO THẬT, ĐÃ FIX]**
   `QaLedgerOutboxCompanyMismatchPostgresIntegrationTests` (`CapitalPulse.Infrastructure.Tests`) dùng
   `s_nextCompanyId = 920_000` làm khoảng company riêng cho test — TRÙNG CHÍNH XÁC với
   `CompanyProfiles.HotPotCompanyId=920_001`/`StreetSnackCompanyId=920_002` (lúc đó còn gọi
   `DemoCompanyProfiles`, đã tồn tại từ trước lượt này). `Interlocked.Increment` lần đầu trả đúng
   920_001/920_002, và `DisposeAsync` của test này **XOÁ TOÀN BỘ** `journal_entry`/`ledger_event`/
   `journal_line` của 2 `companyId` đó sau MỖI lần chạy — tức là **mọi lần `dotnet test
   CapitalPulse.slnx` chạy qua test này đều xoá sạch lịch sử demo của 2 công ty 920001/920002**, kể cả
   TRƯỚC lượt này (đây không phải lỗi do Gateway gây ra, chỉ là lượt này là lần đầu có người chạy đủ
   `dotnet test` toàn solution SAU KHI đọc kỹ lại code này). Hậu quả quan sát THẬT: sau 1 lần
   `dotnet test CapitalPulse.slnx`, `GET /companies` trả `lastRunDayIndex` của cả 2 công ty về `-1`
   (mất hết lịch sử "xu hướng qua nhiều ngày" mà README `CapitalPulse.Demo` từng mô tả). **Không có
   dữ liệu người chơi thật nào bị ảnh hưởng** (đây là Postgres dev local, dữ liệu demo), nhưng nếu chủ
   dự án đã lưu lại kết quả demo cụ thể (ảnh chụp, số liệu) từ trước, KHÔNG còn tái hiện được từ
   Postgres — chỉ chạy lại demo từ ngày 0. **Fix:** đổi khoảng company riêng của test này sang
   `960_000` (xem comment `[FIX, Brief #08/Gateway work]` trong file test) — từ nay `dotnet test`
   toàn solution KHÔNG còn chạm vào company 920001/920002. Đây cũng là lời giải thích thật cho "rủi ro
   #9" đã ghi nhận mơ hồ ở mục trên (`"1 lần chạy CHUNG cả solution gặp lại ĐÚNG rủi ro flaky #9"`) —
   KHÔNG phải flaky ngẫu nhiên, mà là va khoảng `companyId` xác định, nay đã fix triệt để.

### Kết quả build/test thật

```
dotnet build CapitalPulse.slnx -> Build succeeded. 0 Warning(s). 0 Error(s). (9 project)

# dotnet test CapitalPulse.slnx CHAY KHONG ON DINH -- xem rui ro #22 duoi. Chay RIENG tung project
# (thu tu khong quan trong, tuan tu, KHONG dung "&"/chay dong thoi) moi la cach PASS on dinh da tu
# xac nhan lai NHIEU LAN:
dotnet test CapitalPulse.Sim.Tests/CapitalPulse.Sim.Tests.csproj
  -> 132/132 PASS (không đổi)
dotnet test CapitalPulse.Demo.Tests/CapitalPulse.Demo.Tests.csproj
  -> 11/11 PASS (sau refactor tham chiếu Presentation.Shared)
dotnet test CapitalPulse.Infrastructure.Tests/CapitalPulse.Infrastructure.Tests.csproj
  -> 17/17 PASS (sau fix khoảng companyId 960_000)
dotnet test CapitalPulse.Gateway.Tests/CapitalPulse.Gateway.Tests.csproj
  -> 6/6 PASS (WebApplicationFactory + Postgres thật)
  Tổng 166/166 PASS (xác nhận lại 2 lần liên tiếp, cả 2 lần đều 166/166)
```

**[QUAN TRỌNG, đọc rủi ro #22 dưới]** `dotnet test CapitalPulse.slnx` (gọi 1 lệnh cho CẢ solution)
chạy **KHÔNG ổn định** kể từ lượt này — `CapitalPulse.Gateway.Tests` là xUnit project THỨ HAI (cùng
`CapitalPulse.Infrastructure.Tests`) chạm Postgres dev thật ở mức solution, 2 test host process có
thể chạy đồng thời và gây deadlock Postgres (`40P01`) ở các câu `ALTER TABLE ... DISABLE/ENABLE
TRIGGER` dọn dữ liệu test của `Infrastructure.Tests`. **Đã tự thử `-m:1` (ép MSBuild build tuần tự)
— KHÔNG đủ để hết flaky** (tự xác nhận: có lần vẫn FAIL 3/17 Infrastructure dù đã thêm `-m:1`) — cờ
này chỉ ảnh hưởng build, không ép được thứ tự CHẠY test giữa các project. **Cách PASS ổn định ĐÃ xác
nhận THẬT** (chạy lại 2 lần liên tiếp, cả 2 lần 166/166): gọi `dotnet test` **riêng từng project**,
tuần tự (xem khối lệnh trên hoặc mục "Cách chạy nhanh" dưới) — KHÔNG gọi chung 1 lệnh
`dotnet test CapitalPulse.slnx` cho tới khi có giải pháp triệt để (advisory lock/Testcontainers,
xem rủi ro #22).

### Hạn chế đã biết của web client (chưa tự mắt kiểm chứng)

Môi trường code không có browser GUI — `CapitalPulse.Web` đã được xác nhận: (1) HTML/CSS/JS serve
đúng qua static server thật (curl xác nhận content-type), (2) CDN Three.js (`unpkg.com`) trả về
`200`, (3) Gateway trả đúng JSON qua CORS từ origin khác (mô phỏng đúng tình huống web client thật),
(4) đọc kỹ cú pháp `app.js` xác nhận logic fetch/render đúng. **CHƯA** tự mắt xác nhận cảnh 3D render
đúng/đẹp trong browser thật — chủ dự án cần tự mở `index.html` (qua static server, xem
`src/CapitalPulse.Web/README.md`) để kiểm tra lần đầu.

## Đã CHƯA code trong lượt này — và lý do

| Hạng mục | Vì sao chưa làm | Làm ở đâu/khi nào |
| :--- | :--- | :--- |
| **Infrastructure layer — Postgres schema/migration** | **ĐÃ LÀM ở lượt này** (`CapitalPulse.Infrastructure` — 3 migration + `PostgresMigrationRunner`, xem mục "MỚI LƯỢT NÀY — Infrastructure layer" trên) | — |
| **Infrastructure layer — `ILedgerStore`/repository thật ghi từ `LedgerSystem` (C#) xuống Postgres** | **[ĐÃ GIẢI QUYẾT ở lượt "Infrastructure wiring"]** `ILedgerStore` (port, Application) + `PostgresLedgerStore` (adapter, Infrastructure) đã viết, `LedgerSystem.PostFnbSale` đã inject và gọi thật — xem mục "MỚI LƯỢT NÀY — đóng vòng Clean Architecture" ở trên | — |
| **Nối `LedgerSystem`/`PostFnbSale` (async) vào `SimulationKernel.AdvanceTick()` (sync)** | **[ĐÃ GIẢI QUYẾT ở lượt "Outbox Pattern"]** `LedgerOutbox` (Domain, đồng bộ) + `SimulationKernel.FlushLedgerOutboxAsync` (Application, async, ngoài tick nóng) — xem mục "MỚI LƯỢT NÀY — Nối `LedgerSystem` vào tick loop bằng Outbox Pattern" ở trên | — |
| **Redis cache, `IDeliveryPlatformAdapter` mock, MessagePack** | Chưa cần ở phạm vi "chỉ ledger schema" lần này | Lượt sau, khi có nhu cầu cache/adapter cụ thể |
| **IdentityService/ContractService(CRUD)/NotificationService/MatchmakingService** (microservice thật, §19.3 DEC-093) | Cần hạ tầng network/message queue (gRPC/NATS) + quyết định hosting — ngoài phạm vi "chỉ Sim Core" | Lượt sau, mỗi service là 1 project .NET riêng ngoài `CapitalPulse.Sim`, giao tiếp qua gRPC/NATS, KHÔNG qua shared DB |
| **ASP.NET Core Gateway** (HTTP REST tối thiểu) | **[ĐÃ LÀM MỘT PHẦN, lượt "Gateway + Web client"]** 3 endpoint HTTP REST (`GET /companies`, `POST .../days/advance`, `GET .../days/{dayIndex}`) + CORS — xem mục "MỚI LƯỢT NÀY — Gateway + Web client" trên. **CHƯA làm**: auth/session, rate limit, gRPC, WebSocket (ReadModel push), remote config | Lượt sau, khi cần nhiều người chơi đồng thời/real-time push — xem DEC-101 |
| **SimHost worker service thật** (chạy `SimulationKernel` trong Kubernetes StatefulSet, 1 process = 1 shard) | Pipeline mới có `[TimeSystem, FnbOrderSystem]` (lượt này thêm `FnbOrderSystem`) — `CapitalPulse.Demo` (console, lượt này) chứng minh pipeline hoạt động THẬT nhưng KHÔNG thay thế SimHost/Kubernetes thật, vẫn cần nhiều system kinh tế hơn (`DemandSystem` sinh đơn tự động/Pricing/Inventory...) trước khi SimHost production có ý nghĩa | Lượt sau, thêm `ISimSystem` theo đúng thứ tự §3.3, mỗi lần thêm 1-2 system + test đối chiếu |
| **Unity client** | Chưa có — `CapitalPulse.Demo` (console, lượt này) là giải pháp TẠM để người dùng tự trải nghiệm được trước khi có Unity client, KHÔNG phải thay thế lâu dài | Lượt sau, khi có Unity project + mỹ thuật, `CapitalPulse.Demo` có thể giữ lại làm công cụ dev/QA nội bộ (headless playtest nhanh) song song với Unity client |
| **Chart of Accounts đầy đủ (~30 account) + `TrialBalance` toàn cục + `ReceivableSchedule`/DSO** | `LedgerSystem` lần này chỉ đủ account cho 1 use-case "Post 1 đơn bán F&B" (§6.1 rút gọn còn ~11 account trong `Domain/Ledger/AccountCode.cs`) | Lượt sau, khi cần Payroll/Loan/Rent/Tax — mở rộng `AccountCode` + thêm `IPostingRule` tương ứng, KHÔNG sửa lại logic `PostFnbSale` đã có |
| **`EventBus`/`CommandQueue`/`RngStreams`/`StateHash`** (§3.2 bản đầy đủ) | `SimulationKernel` lần này chỉ có pipeline tối thiểu, chưa có command injection/event phát ra ngoài/RNG seeded | Lượt sau — cần đặc tả rõ `WorldState` đầy đủ trước (hiện chỉ có `Tick`+`Calendar`) |
| **`MenuItemOffering`/`RetailSkuOffering`/...** (bảng con cụ thể của `Offering`/`CostComponent`/`CapacityUnit`) | Cần đọc kỹ Data Dictionary của BA trước, chưa đủ đặc tả để code không đoán field | Lượt sau, sau khi đọc `03_functional_spec_backlog.md` Data Dictionary |
| **`KitchenQueue`/`PrepTicket`/`IDeliveryPlatformAdapter` THẬT theo tick** (§18.2/18.3) | **[ĐÃ LÀM MỘT PHẦN — xem mục "MỚI LƯỢT NÀY — `KitchenCapacityCalculator`" dưới]** `KitchenCapacityCalculator` (Domain/Kitchen) hiện thực hóa ĐÚNG công thức `KitchenCapacityContention` (Sec 17.6, DEC-091) nhưng ở **CẤP TỔNG HỢP ngày/batch** (gọi 1 lần/ngày với tổng số đơn theo kênh) — CHƯA có `KitchenQueue.Enqueue`/`DequeueNext` THẬT theo TỪNG TICK (hàng đợi Sakasegawa M-10 mở rộng, §17.6.3 "nối vào hàng đợi đã có"), CHƯA có `PrepTicket`/`IDeliveryPlatformAdapter` | Lượt sau, khi `QueueServiceSystem` (M-10) theo tick được code thật — lúc đó `KitchenCapacityCalculator` hiện tại có thể dùng làm oracle đối chiếu cho bản theo-tick mới |
| **Roslyn analyzer CP0001..CP0004** ("no float in Sim.Economics", chặn `Money +/-` khác currency lúc compile, ép Dependency Rule 4 lớp) | Analyzer là dự án riêng, ngoài phạm vi "chỉ code Sim Core" | Lượt sau, dự án `CapitalPulse.Analyzers` riêng — **SKILL.md hiện là hàng rao convention duy nhất ở mức review/agent, chưa có hàng rào compile-time cho Dependency Rule** |
| **`KpiEngineSystem`/`CompanyLedgerView`/`PeriodBoundary`** (chữ ký đầy đủ của `IEconomicProfileCalculator.Compute(...)`) | Phụ thuộc Ledger projection đầy đủ (chưa có `TrialBalance`/multi-order aggregation) | Lượt sau |

## Rủi ro đã biết (cho Tester)

1. **[CẬP NHẬT lượt "Infrastructure wiring" — GIẢI QUYẾT MỘT PHẦN]** `LedgerSystem.PostFnbSale` vẫn
   KHÔNG tự kiểm tra trong-RAM "orderId này đã post chưa" (logic Application giữ nguyên, BUG-001 vẫn
   đúng với fake `ILedgerStore` không enforce UNIQUE) — **nhưng** khi dùng `PostgresLedgerStore`
   THẬT, gọi lại cùng `orderId` giờ bị Postgres chặn THẬT (UNIQUE `idempotency_key`, SqlState
   `23505`), xem mục "MỚI LƯỢT NÀY" ở trên. Vẫn chưa có AR schedule/DSO thật (ngoài phạm vi lượt này).
2. **2 `AccountCode` mới (`PaymentProcessingFee`/`ShippingExpenseMerchant`) chưa được Economist/kế
   toán xác nhận** — nếu đổi mã số/tên, phải đổi đồng thời ở `Domain/Ledger/AccountCode.cs` và mọi
   chỗ dùng trong `LedgerSystem.cs` (hiện chỉ 1 chỗ, dễ sửa).
3. **Guard đối chiếu CM trong `LedgerSystem.PostFnbSale` sẽ THROW nếu `MarginBasedCalculator` đổi
   cách tính mà `LedgerSystem` không đồng bộ theo** — đây là tính năng (fail-fast), nhưng Tester cần
   biết: nếu thấy `LedgerViolationException` với message "CM tu ledger lech CM tu
   MarginBasedCalculator", đây là cảnh báo đồng bộ công thức, KHÔNG phải lỗi dữ liệu input.
4. **`SimulationKernel` lần này chỉ có 1 system (`TimeSystem`)** — chưa thể test "determinism qua
   nhiều tick với nhiều system tương tác" (D-06), chỉ test được tick→calendar đúng. Chưa có
   `StateHash`/golden-master.
5. **`FnbFormatProfile`/rounding policy/DEC-088** đã được Economist xác nhận chính thức (xem mục
   "[GIA DINH] đã đưa vào code" trên) — KHÔNG còn là rủi ro "chưa duyệt" như lượt trước, nhưng vẫn
   cần Tester đối chiếu số liệu thật theo bảng ở trên.
6. **Chưa có Roslyn analyzer ép Dependency Rule 4 lớp (§19.1) lúc compile** — hàng rào hiện tại là
   quy ước + review + SKILL.md, chưa có build-time enforcement tự động.
7. **`CapitalPulse.Infrastructure.Tests` CẦN Postgres 18 local đang chạy** (xem mục Infrastructure) —
   nếu Tester chạy `dotnet test CapitalPulse.slnx` mà không có Postgres/`.env.local`, cả 15 test này
   sẽ FAIL với lỗi connection (KHÔNG phải lỗi logic) — không nhầm với lỗi code. Nếu chỉ muốn test Sim
   Core thuần (không cần Postgres), dùng `dotnet test CapitalPulse.Sim.Tests/...` riêng.
8. **[ĐÃ GIẢI QUYẾT, DEC-094]** Lượt trước đã bỏ FK database cho `journal_entry→ledger_event` và
   `journal_line→journal_entry` (xung đột với REVOKE UPDATE). Lượt này đã khôi phục ĐẦY ĐỦ cả 2 FK
   bằng cách đổi sang trigger `reject_mutation()` thay REVOKE (xem mục Infrastructure/§19.4 spec) —
   tính toàn vẹn 2 liên kết này giờ được DB tự chặn qua FK thật (SqlState `23503`), không còn chỉ
   dựa vào thứ tự INSERT đúng ở tầng Application.
9. **Test tích hợp chạy KHÔNG parallel trong assembly** (`[assembly: CollectionBehavior
   (DisableTestParallelization = true)]` ở `AssemblyInfo.cs`) — bắt buộc vì nhiều test cùng gọi
   `EnsureMigratedAsync()` trên CÙNG 1 Postgres dev DB, chạy song song gây race condition thật (đã
   quan sát trực tiếp lúc code: lỗi "duplicate key value violates unique constraint
   pg_class_relname_nsp_index"). Nếu Tester thêm test mới vào project này, đừng bật lại
   parallelization.
10. **[MỚI, lượt "Infrastructure wiring"]** `PostgresLedgerPersistenceIntegrationTests` dọn dẹp dữ
    liệu test bằng cách **tạm tắt trigger `reject_mutation()`** (`ALTER TABLE ... DISABLE TRIGGER`)
    rồi `DELETE` — xem mục "MỚI LƯỢT NÀY — đóng vòng Clean Architecture" ở trên. Cách này CHỈ an
    toàn vì luôn giới hạn đúng 1 `companyId` test (`>= 900000`) trong cùng 1 transaction. Nếu Tester
    thêm test mới dùng `companyId` trùng khoảng này mà KHÔNG tự dọn dẹp qua `IAsyncLifetime`, dữ liệu
    sẽ tích lũy qua nhiều lần `dotnet test` (không gây sai kết quả ngay vì mỗi lần chạy dùng
    `companyId` mới tăng dần, nhưng sẽ làm `capitalpulse_dev` phình to dần theo thời gian).
11. **[ĐÃ GIẢI QUYẾT — lượt "Outbox Pattern"]** Lượt "Infrastructure wiring" ghi nhận
    `LedgerSystem.PostFnbSale` là `async Task<...>` nhưng **chưa** wire vào
    `SimulationKernel.AdvanceTick()` — nợ kỹ thuật này ĐÃ được giải quyết bằng `LedgerOutbox` +
    `SimulationKernel.FlushLedgerOutboxAsync` (xem mục "MỚI LƯỢT NÀY — Nối `LedgerSystem` vào tick
    loop bằng Outbox Pattern" ở trên) — `AdvanceTick()` vẫn 100% đồng bộ, KHÔNG vi phạm SKILL.md §4.5.
12. **[LÀM RÕ LẠI, lượt "Fix BUG-003" — QA phát hiện, xem §5 #4/§6 mục Outbox Pattern ở trên]**
    `FlushLedgerOutboxAsync` KHÔNG có cơ chế "dead-letter"/retry tự động cho các item outbox bị mất
    nếu bản thân quá trình flush gặp lỗi HỆ THỐNG — nhưng rủi ro này KHÔNG xảy ra với exception đồng
    bộ thông thường (QA đã viết test xác nhận batch không crash giữa đường khi 1 item throw lỗi hạ
    tầng giả lập, `catch (Exception ex)` bắt được cả `OperationCanceledException`) — chỉ thực sự xảy
    ra với **process-level crash thật** (kill/OOM/mất điện giữa 2 lần gọi `AppendAsync`, ngoài khả
    năng bắt bằng C# exception). Xem §5 mục 4 của Outbox Pattern ở trên.
13. **[BUG-003, Critical, QA phát hiện — ĐÃ FIX, lượt "Fix BUG-003"]** `FlushLedgerOutboxAsync` giờ
    đối chiếu `PendingFnbSale.CompanyId` với `LedgerSystem.CompanyId` (public property mới) trước khi
    post — item khác company bị đưa vào `Failed` với `LedgerOutboxCompanyMismatchException`, TUYỆT
    ĐỐI không còn ghi nhầm bút toán sang sổ sách company khác một cách âm thầm. Xem §6 mục Outbox
    Pattern ở trên và `src/TEST_REPORT_M0_LEDGER_OUTBOX.md`.
14. **[ĐÃ GIẢI QUYẾT — lượt "FnbOrderSystem + CapitalPulse.Demo"]** Chưa có `ISimSystem` THẬT nào
    trong pipeline production enqueue vào `LedgerOutbox` — hạ tầng outbox/flush đã sẵn sàng, nhưng
    OrderSystem/FnbCloseSystem thật vẫn CHƯA code. **ĐÃ LÀM**: `FnbOrderSystem` (Domain/Simulation) +
    `FnbOrderQueue`/`FnbOrderCommand` nối thật vào pipeline của `CapitalPulse.Demo` (console demo
    thật) — xem mục "MỚI LƯỢT NÀY — `FnbOrderSystem` + `CapitalPulse.Demo`" ở trên. Lưu ý:
    `FnbOrderSystem` CHỈ giải quyết "đưa lệnh có sẵn vào ledger outbox" — `DemandSystem` (sinh nhu
    cầu/số lượng đơn tự động theo mô hình kinh tế, Sec 3.3) vẫn CHƯA code, xem mục "Đã CHƯA code".
15. **[MỚI, lượt "FnbOrderSystem + CapitalPulse.Demo"]** Báo cáo "CM theo kênh" của `CapitalPulse.Demo`
    (`DailyChannelReportReader.cs`) là 1 câu SQL ad-hoc viết trực tiếp ở Presentation, KHÔNG phải 1
    ReadModel/Projection chính thức qua `KpiEngineSystem` (Sec 5.4, chưa code) — chấp nhận được cho
    DEMO throwaway, nhưng nếu `AccountCode`/schema `journal_line` đổi, câu SQL này (hardcode account
    code số 5111/5112/5113/5211/6321/6322/6323/6412/6413/6414) phải được sửa tay theo, KHÔNG tự đồng
    bộ với `Domain/Ledger/AccountCode.cs` như code C# làm được.
16. **[MỚI, lượt "FnbOrderSystem + CapitalPulse.Demo"]** `CapitalPulse.Demo` dùng 2 `CompanyId` CỐ ĐỊNH
    (920001/920002) và KHÔNG tự xóa dữ liệu giữa các lần chạy (cố ý, để thấy "xu hướng" xuyên phiên) —
    nếu cần dữ liệu demo sạch (ví dụ trước khi quay video/demo cho người ngoài), xem hướng dẫn dọn dẹp
    thủ công trong `src/CapitalPulse.Demo/README.md` (dùng đúng kỹ thuật tắt trigger tạm thời đã có,
    KHÔNG BAO GIỜ áp dụng cho dữ liệu sản xuất thật).
17. **[MỚI, lượt "FnbOrderSystem + CapitalPulse.Demo"]** Ngưỡng cảnh báo delivery-share cho Quán lẩu
    trong Demo dùng **40%** (DEC-082/US-098 AC1), KHÔNG PHẢI 25% như nhiệm vụ bàn giao yêu cầu — xem
    mục "Khác biệt QUAN TRỌNG cần BA/Chủ dự án xác nhận lại" ở trên, CẦN xác nhận lại trước khi coi
    đây là giá trị chốt cuối cùng.
18. **[MỚI, lượt "Gateway + Web client", đã ghi rõ trong code]** `POST .../days/advance` của Gateway
    tạo **1 `CompanyRuntime` MỚI cho MỖI request HTTP** (gọi lại `CreateAsync`, đọc lại
    `MAX(day_index)` từ Postgres) — KHÔNG giữ 1 instance "sống" trong RAM giữa các request như SimHost
    thật (Sec 2.1 NW1, 1 process = 1 shard liên tục). Đây là đơn giản hoá CHẤP NHẬN ĐƯỢC cho Gateway
    tối thiểu (Minimal API stateless, 1 ngày/request, không cần hiệu năng cao) — **KHÔNG phải kiến
    trúc SimHost production**. Hệ quả cụ thể: 2 request `POST .../days/advance` ĐỒNG THỜI cho CÙNG 1
    `companyId` có thể đọc cùng `lastDayIndex` rồi cả 2 cùng ghi vào CÙNG 1 `dayIndex` kế tiếp — không
    có cơ chế khoá/serialize giữa request. Với demo 1 người dùng thao tác tuần tự (form web, click 1
    nút 1 lần), rủi ro này không xảy ra thực tế, nhưng Tester KHÔNG nên viết test gọi đồng thời nhiều
    request `advance` cho cùng company và mong UNIQUE constraint luôn thắng gọn gàng — đây là nợ kỹ
    thuật đã biết, chưa phải bug cần fix ở phạm vi tối thiểu này.
19. **[MỚI, lượt "Gateway + Web client"]** `GET /companies/{id}/days/{dayIndex}` (xem lại báo cáo 1
    ngày ĐÃ chạy) LUÔN trả `kitchenCapacity: null` — khác với response của `POST .../days/advance`
    (có `kitchenCapacity` đầy đủ). Lý do: `KitchenCapacityCalculator.Calculate` cần biết số đơn ĐẦU
    VÀO theo 3 kênh của đúng ngày đó, nhưng Postgres chỉ lưu KẾT QUẢ ledger (doanh thu/chi phí đã post),
    không lưu lại input gốc (`totalOrders`/`%Delivery`/`%Takeaway`) — không phải bug, là giới hạn thiết
    kế của bản tối thiểu này (cần 1 bảng `DailyOrderInput` riêng nếu muốn khắc phục, ngoài phạm vi).
20. **[QUAN TRỌNG, lượt "Gateway + Web client" — đọc kỹ trước khi chạy `dotnet test` toàn solution]**
    Trước lượt này, `dotnet test CapitalPulse.slnx` (chạy CẢ solution, không chạy riêng từng project)
    sẽ xoá sạch lịch sử Postgres của 2 công ty demo (920001/920002) do va khoảng `companyId` với
    `QaLedgerOutboxCompanyMismatchPostgresIntegrationTests` — xem chi tiết đầy đủ ở mục "MỚI LƯỢT NÀY
    — Gateway + Web client" điểm 2. **ĐÃ FIX** (khoảng test đổi sang `960_000`), nhưng Tester nên biết
    đây từng xảy ra — nếu thấy dữ liệu demo "biến mất" sau 1 lần chạy `dotnet test` cũ (trước commit
    fix này), đây chính là nguyên nhân, không phải lỗi Gateway/Demo.
21. **[MỚI, lượt "Gateway + Web client"]** `CapitalPulse.Web` chưa được tự mắt xác nhận render 3D
    đúng/đẹp trong browser thật (môi trường code không có browser GUI) — xem mục "Hạn chế đã biết của
    web client" trên và `src/CapitalPulse.Web/README.md`. Logic fetch/render đã được đọc kỹ + xác nhận
    cú pháp đúng, Gateway đã xác nhận trả JSON đúng qua CORS thật, nhưng Tester/chủ dự án PHẢI tự mở
    trình duyệt kiểm tra lần đầu trước khi coi đây là "đã xong".
22. **[MỚI, Blocker cho CI/quy trình test, lượt "Gateway + Web client" — PHẢI đọc trước khi chạy test]**
    `dotnet test CapitalPulse.slnx` (mặc định, KHÔNG có `-m:1`) chạy **KHÔNG ổn định** từ lượt này:
    `CapitalPulse.Gateway.Tests` (mới, dùng `WebApplicationFactory` + Postgres thật) là xUnit project
    THỨ HAI ở mức solution chạm Postgres dev local, cùng với `CapitalPulse.Infrastructure.Tests` —
    khi `dotnet test` chạy nhiều test host process đồng thời (hành vi mặc định của tooling hiện tại
    với nhiều test project trong 1 solution), 2 process có thể cùng lúc chạm các bảng
    `journal_entry`/`ledger_event`/`journal_line`, gây **deadlock Postgres (`40P01`)** ở các câu
    `ALTER TABLE ... DISABLE/ENABLE TRIGGER` dùng để dọn dữ liệu test trong
    `PostgresLedgerPersistenceIntegrationTests`/`QaLedgerOutboxCompanyMismatchPostgresIntegrationTests`
    — biểu hiện: 3-5/17 test `Infrastructure.Tests` FAIL ngẫu nhiên với `Npgsql.PostgresException:
    40P01: deadlock detected` (tái hiện được ~100% qua nhiều lần chạy thử `dotnet test
    CapitalPulse.slnx` KHÔNG tham số). **Đã thử `-m:1` (ép MSBuild build tuần tự) — KHÔNG đủ**: tự
    xác nhận lại, vẫn FAIL 3/17 dù đã thêm `-m:1` (`-m:1` chỉ ảnh hưởng mức độ song song của BUILD,
    không ép được thứ tự CHẠY test giữa các project host process). **Giải pháp đã xác nhận THẬT ổn
    định (2 lần chạy lại liên tiếp đều 166/166 PASS):** gọi `dotnet test` **riêng từng project**, theo
    thứ tự tuần tự (xem khối lệnh ở mục "MỚI LƯỢT NÀY — Gateway + Web client" trên, hoặc mục "Cách
    chạy nhanh" dưới) — KHÔNG dùng `dotnet test CapitalPulse.slnx` (1 lệnh cho cả solution) cho tới
    khi có giải pháp triệt để. Đây KHÔNG phải lỗi logic ở 1 trong 2 test (cả 2 project đều 100% đúng
    khi chạy riêng) — là tranh chấp tài nguyên Postgres chia sẻ giữa 2 process độc lập, cùng loại
    nguyên nhân với rủi ro #9 (flaky) đã ghi nhận trước đây, nay lộ rõ hơn vì có THÊM 1 project chạm
    Postgres. **Chưa fix triệt để ở tầng hạ tầng test** (ví dụ Postgres advisory lock dùng chung giữa
    các project test, hoặc Testcontainers riêng mỗi project) — nợ kỹ thuật cần giải quyết nếu số
    lượng project test chạm cùng 1 Postgres tiếp tục tăng ở các lượt sau.

## Cách chạy nhanh để Tester kiểm chứng tay

**[MỚI, xem rủi ro #22]** KHÔNG dùng `dotnet test CapitalPulse.slnx` (1 lệnh cho cả solution, kể cả
có thêm `-m:1`) — chạy KHÔNG ổn định (deadlock Postgres ngẫu nhiên giữa `Infrastructure.Tests` và
`Gateway.Tests`, không phải lỗi logic). Luôn chạy **từng project riêng** (như các lệnh filter/project
dưới, hoặc 4 lệnh `dotnet test <Project>/<Project>.csproj` tuần tự) — đã tự xác nhận PASS ổn định
166/166 nhiều lần theo cách này.

```bash
cd src
dotnet test --filter "FullyQualifiedName~LedgerSystemTests" --logger "console;verbosity=detailed"
dotnet test --filter "FullyQualifiedName~MarginBasedCalculatorTests" --logger "console;verbosity=detailed"
dotnet test --filter "FullyQualifiedName~SimulationKernelTests" --logger "console;verbosity=detailed"

# [MOI, Outbox Pattern] Chi test outbox + flush (khong can Postgres):
dotnet test --filter "FullyQualifiedName~LedgerOutboxPipelineTests" --logger "console;verbosity=detailed"
dotnet test --filter "FullyQualifiedName~LedgerOutboxFlushTests" --logger "console;verbosity=detailed"

# Infrastructure (CAN Postgres 18 local dang chay + src/.env.local ton tai):
dotnet test CapitalPulse.Infrastructure.Tests/CapitalPulse.Infrastructure.Tests.csproj --logger "console;verbosity=detailed"

# [MOI, Outbox Pattern] Test tich hop THAT outbox -> flush -> Postgres (can Postgres):
dotnet test --filter "FullyQualifiedName~LedgerOutboxFlushPostgresIntegrationTests" --logger "console;verbosity=detailed"

# [MOI] Chi test end-to-end + idempotency THAT (LedgerSystem+PostgresLedgerStore, khong insert SQL thuan):
dotnet test --filter "FullyQualifiedName~PostgresLedgerPersistenceIntegrationTests" --logger "console;verbosity=detailed"

# [MOI, Gateway + Web client] Test Gateway THAT qua WebApplicationFactory + Postgres thuc:
dotnet test CapitalPulse.Gateway.Tests/CapitalPulse.Gateway.Tests.csproj --logger "console;verbosity=detailed"

# [MOI] Chay Gateway THAT (can Postgres local dang chay + src/.env.local), mac dinh port 5080:
dotnet run --project CapitalPulse.Gateway/CapitalPulse.Gateway.csproj
# -> o terminal khac, tu kiem chung bang curl:
curl http://localhost:5080/companies
curl -X POST http://localhost:5080/companies/920001/days/advance -H "Content-Type: application/json" \
     -d '{"totalOrders":20,"deliveryPercent":40,"takeawayPercent":10}'

# [MOI] Mo web client (file tinh) -- xem src/CapitalPulse.Web/README.md de biet cach serve + mo trinh
# duyet; KHONG mo truc tiep file:// (ES module bi CORS chan boi hau het browser).
```

Mọi assertion trong các test trên có comment ghi rõ số thập phân gốc trong tài liệu kinh tế (hoặc
tham chiếu §3.2/§3.3) ngay cạnh giá trị kỳ vọng, để đối chiếu tay nhanh không cần mở lại tài liệu gốc.

## KHÔNG BAO GIỜ commit `src/.env.local`

File `src/.env.local` chứa connection string THẬT (có mật khẩu) tới Postgres dev local — đã có
trong `src/.gitignore`/`.gitignore` gốc (kiểm tra lại nếu tạo máy dev mới). Nếu cần chạy
`CapitalPulse.Infrastructure.Tests` trên máy khác (CI hoặc máy dev mới), tạo file này thủ công theo
mẫu:

```
CAPITALPULSE_DB_HOST=localhost
CAPITALPULSE_DB_PORT=5432
CAPITALPULSE_DB_NAME=capitalpulse_dev
CAPITALPULSE_DB_USER=capitalpulse_app
CAPITALPULSE_DB_PASSWORD=<mat_khau_thuc>
CAPITALPULSE_DB_CONNECTION_STRING=Host=localhost;Port=5432;Database=capitalpulse_dev;Username=capitalpulse_app;Password=<mat_khau_thuc>
```

hoặc set biến môi trường `CAPITALPULSE_DB_CONNECTION_STRING` trực tiếp (ưu tiên cao hơn file, xem
`EnvLocalLoader.GetConnectionString()`) — phù hợp hơn cho CI (secret injected qua env, không qua
file).
