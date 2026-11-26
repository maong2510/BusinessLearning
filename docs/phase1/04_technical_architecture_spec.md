# CAPITAL PULSE 3D — TECHNICAL ARCHITECTURE SPEC

| Trường | Giá trị |
| :--- | :--- |
| **Tài liệu** | Technical Architecture Spec — CAPITAL PULSE 3D |
| **Phiên bản** | **v0.11.8** *(VS1.6B, 2026-11-26: vòng sửa BUG-025..030 — PRC-1, bút toán bán hàng nguyên tử, hạn phản hồi DEC-181/182, `BeverageFixture` 2.000; xem CHANGELOG v0.11.8)* · v0.11.7 *(VS1.6, 2026-11-26: thanh toán → Ledger qua `StreetPosAdapter`, giá khóa lúc `OrderPlaced` + `StreetState` STS5, T3/T4, guard nguồn cầu, flush theo company; BUG-022..024; `LoadBand` High ≥ 80%; xem CHANGELOG v0.11.7)* |
| **Chủ sở hữu** | Tech Lead |
| **Ngày** | 2026-11-20 |
| **Trạng thái** | Draft - Phase 1 Vòng 1K, **v0.11.1 = áp quyết định trọng tài `06_doi_chieu_pho_song_dong.md`** (DEC-130..142, bước VS1.1..VS4.1, INC-01..09, trần theo VS) (Scope Change Brief #09 — "Phố sống động": **§20 mới** Customer Agent Simulation + Event Stream + Street View, DEC-130..142; **chỉ tài liệu, chưa code**). *(Vòng 1J trước đó: Brief #08 — Platform Web trước/Mobile sau; Gateway + Web client tối thiểu đã code thật.)* |
| **Tài liệu nguồn** | `kich_ban_game.md` (Game Vision Document) — chỉ đọc, không sửa |
| **Brief ràng buộc** | `docs/phase1/00a_brief_the_gioi_online.md` v1.0 (DEC-010..DEC-014); `docs/phase1/00b_brief_da_tien_te.md` v1.0 (DEC-020..DEC-027); `docs/phase1/00c_brief_ngon_ngu.md` v1.0 (DEC-030..DEC-035); `docs/phase1/00d_brief_von_va_thoi_gian.md` v1.0 (DEC-050..DEC-060); `docs/phase1/00e_brief_dia_ly_thuc.md` v1.0 (DEC-061..DEC-065); `docs/phase1/00f_brief_da_mo_hinh_kinh_doanh.md` v1.0 (DEC-070..DEC-075); `docs/phase1/00g_brief_da_dang_fnb_va_giao_hang.md` v1.0 (DEC-080..DEC-087); `docs/phase1/00h_brief_platform_web_first.md` v1.0 (DEC-098..DEC-102); `docs/phase1/00i_brief_pho_song_dong.md` v1.0 (DEC-103..DEC-109) |
| **Phạm vi** | **MVP: thế giới chia sẻ server-authoritative, 1 shard = 1 quận, 24–60 người chơi đồng thời, hàng nghìn NPC**, ngành cà phê/đồ uống. Chơi đơn = "chế độ tập lái" chạy cùng Simulation Core với NPC đóng thế. |

---

## CHANGELOG v0.11.8 (VS1.6B — vòng sửa sau QA VS1.6, Tech Lead, đã code & test: `src/HANDOFF_VS1_6B.md`)
1. **PRC-1 (`01` §18.12.1, BUG-025):** `StreetEngine.OrderDone` đọc `ListedPriceMinor` một lần trước khi cấp `TicketId`; `> BudgetMinor` ⇒ `BalkedInQueue{PriceTooHigh}` (mã 6, client không đổi), không vé/bút toán, **không** `NoteWalkout` (C-86: không vào W_10). Không RNG, không trường mới ⇒ golden/hash không đổi; **giữ `rulesetVersion` `vs1.6-d/-s`** (golden không có lệnh giá; tăng phiên bản cùng `LeverChanged` ở VS1.7 khi lệnh giá lên wire).
2. **Bút toán bán hàng nguyên tử (BUG-026):** `ILedgerStore.AppendBatchAsync(IReadOnlyList<LedgerAppend>)` — `PostgresLedgerStore` ghi cả đơn (Sale+Cogs+Packaging) trong **1 giao dịch**; cài đặt mặc định (lặp `AppendAsync`) chỉ cho fake test. `LedgerSystem.PostFnbSale` dựng đủ rồi ghi 1 lô; `Entries` chỉ thêm sau khi cả lô thành công. Phát lại đơn đã ghi ⇒ 23505, cả lô rollback (DEC-095 giữ). Phương án B (không làm): `INSERT … ON CONFLICT DO NOTHING` theo từng khóa để bù bút toán thiếu — cần nếu có dữ liệu dở dang từ trước VS1.6B.
3. **Hạn phản hồi (DEC-181/182, BUG-027/028):** `StreetState.ResponseDeadlineTick(slot) = min(IncWindowEndTick, StoreNextToggleTick khi quán mở)`, dùng ở `EnqueueResponse` và kiểm lại đầu tick; `StreetState.CountdownTicks(deadline, v) = deadline − 1 − v` (hàm thuần cho thẻ). Không thêm trường ⇒ không đổi hash. Thẻ JS chưa đổi (HUD thật = VS1.8, TC-INC-15).
4. **`StorefrontCostSheet.BeverageFixture`** c_pack mang đi 4.000 → **2.000** (`01` §18.12.7, C-88); `LessonCoverage` ranh 70% dẫn §18.12.8 (bỏ `[GIA DINH]`). Không đổi hash (adapter ngoài hash).
5. **Test:** bộ quét no-float (BUG-029: raw string, `*BitsToDouble`, `TotalProcessorTime`, method group, mọi thư mục Sim); oracle kênh phụ Edge (BUG-030: `document.title`, `aria-live` ngoài UI sự cố, CSS `attr()`, `aria-value*`). **611 test** (Sim 501, Demo 11, Gateway 6, Infrastructure 93).

## CHANGELOG v0.11.7 (bước VS1.6 + điều kiện QA VS1.5B — Tech Lead, đã code & test: `src/HANDOFF_VS1_6.md`)

| # | Thay đổi trong `04` (chỉ §20) | Mục |
| :-: | :--- | :-- |
| 1 | **Giá khóa tại `OrderPlaced`** (BR-055): `StreetState` **STS5** thêm `PriceMinor`/`MenuVersion` theo khách (cờ `PriceLocked`), `ListedPriceMinor`/`StoreMenuVersion` theo quán, hàng chờ đổi giá (`SimulationKernel.SubmitPriceChange`, V-01: [1.000; 10.000.000], bội 500; hiệu lực đầu tick kế); MNL tạm dùng giá **hiện hành** của quán | §20.6, §20.13 |
| 2 | **`IStorefrontMenuPort` + `FixedStorefrontMenu` + `StreetPosAdapter`** (thanh toán ⇒ đúng 1 `PendingFnbSale`, `orderId = {sf}-{day}-{agentId}`, η = 0/100% và μ_m theo từng khách); **không phát sự kiện owner 101/111/140 ở VS1.6** (đổi `EventLogHash` + cần tách kênh public/owner ⇒ VS1.8) | §20.6, §20.8.2 |
| 3 | **Guard `DemandSourceMode`** trong `LedgerOutbox` (khóa nguồn theo `(company, dayIndex)`, nguồn thứ hai bị chặn + `ConfigurationErrors`); **`LedgerOutboxRouter.FlushByCompanyAsync`** (R-ST-12) | §20.4, §20.6 |
| 4 | Kết quả T3/T4/A-1/A-2/A-4 + idempotency replay (Sim + Postgres thật); `DayReconciliationService` + cờ "Lệch đối chiếu" **chưa làm** (còn lại của hàng VS1.6) | §20.13 |
| 5 | **BUG-022:** `SubmitStreetResponse` từ chối ngay `WindowClosed` (lệnh áp dụng ở tick ≥ `start+30`) và `IncidentEnded` (sự cố đã kết thúc), TC-VS1-INC-10 | §20.7 |
| 6 | `LoadBand` High **≥ 80%** (trước ≥ 90%) | §20.4B |
| 7 | Golden: chỉ `hello.rulesetVersion` (`vs1.6-d`/`vs1.6-s`) + `end.stateHash` (STS5); sự kiện/`eventLogHash`/snapshot **không đổi** | §20.8 |

## CHANGELOG v0.11.6 (vòng sửa VS1.5B — sau QA `src/TEST_REPORT_VS1_4_VS1_5.md` + Economist `01` v0.10.4 §18.10; Tech Lead, `src/HANDOFF_VS1_5B.md`)

| # | Thay đổi trong `04` (chỉ §20) | Mục |
| :-: | :--- | :-- |
| 1 | Oracle T6/T15 đổi theo Economist: P-K, điểm bất động (13,95% ±1,5; Erlang-4 10,8%; cố định 9,0%), công thức cũ chỉ là cận trên; SPEC GAP #1/#2/#3 ghi **đã trả lời** | §20.5.2, §20.7, §20.13 |
| 2 | **Luật kết thúc INC-01 R12** (`W₁₀ = 0` ∧ `τ ≥ start+30` hoặc `k+10`; `Expired` chỉ khi đóng cửa); `IncDecisionTick` thay `IncClear` ⇒ **STS4**; fixture F1/F2/F3; replay F2 hạt giống 130 | §20.7 |
| 3 | BUG-017 (`AddTempStaff` gọi `TryStartKitchen`), BUG-018 (`ResponseResult`, `NoCapacity`, không ghi `Decision = Player` vô hiệu, `ResponsesRejected`) | §20.7 |
| 4 | Golden: `inc01.*`/`inc01_staff.*` sinh lại, `slice1.*` đổi `rulesetVersion` + `stateHash` | §20.8 |
| 5 | **§20.4B mới (Phụ lục C, DEC-164..167):** `ScenarioSeed` (hạt giống chế độ S dẫn xuất từ `(worldSeed, companyId, stream, tick)`), test tái lập, `LessonCoverage` + `StreetEngine.PeakUtilizationBps` (telemetry phủ bài học tổng hợp); chưa nối vào engine/Gateway (VS1.8) | §20.4B |
| 6 | Nhỏ: `StreetEngine` tự `AssertReleaseSafe` khi dùng catalog mặc định (INFO QA); BUG-019/020/021 phía test/Web (không đổi spec §20) | — |

---

## CHANGELOG v0.11.5 (bước VS1.5 — `KitchenQueue` thật + `OrderStation` + `HourlyKitchenOracle` + INC-01/INC-04; Tech Lead, đã code & test: `src/HANDOFF_VS1_5.md`)

| # | Thay đổi trong `04` | Mục |
| :-: | :--- | :-- |
| 1 | **§20.2 FSM thêm cạnh** `WaitingPrep → Leaving : BalkedInQueue` (vé còn chờ bếp, chưa `PrepStarted` — bố cục **Split**; FSM 24 → **25 cạnh**, 11 × 23 = 253 cặp không đổi); bất biến (5) mở rộng: đơn đã đặt mà hết kiên nhẫn trước `PrepStarted` kết thúc bằng `BalkedInQueue` (không bút toán, vé bị rút khỏi `KitchenQueue`) | §20.2 |
| 2 | **§20.5 đã code:** `PrepTicket`/`KitchenQueue`/`OrderStation`/`HourlyKitchenOracle`/`KitchenSlotsFormula` (Domain.Kitchen), `FnbFormatProfile.TPrepDineInSec`; Combined = mỗi nhân viên 1 server giữ khách end-to-end (slot bếp = server), Split = `OrderStation` giữ `t_ord` rồi nhả, bếp `c_kitchen` riêng; `PrepStarted` = `DequeueNext`; `θ` áp lên pha làm món (`PrepSec = round(t_make·θ·X)`); `ServiceTimeModel {Fixed, Exponential(CV 1, oracle), Erlang4(CV 0,5, chơi)}` + `DemandMode {D, S}` | §20.5, §20.3 |
| 3 | **§20.5.2 mới — SPEC GAP cho Economist (T6/T15):** công thức đóng `W_q = ρ²/(1−ρ)·t_prep` (Eco 3.2/18.9.3) **thiếu "−1" ở số mũ Sakasegawa** — với c = 1 nó bằng `L_q·t_prep`, không phải `W_q`; `W_q` đúng (P-K, M/M/1) = `ρ/(1−ρ)·t_prep` (3,78 phút ≠ 2,25 phút ở ρ = 0,60). Xác suất bỏ hàng 25,1% là **cận trên** (bỏ qua phản hồi); engine = mô phỏng tham chiếu độc lập = **14,3–14,4%** | §20.5.2 |
| 4 | **§20.7 INC-01 đã code** (phái sinh, cờ ≥ 3 bỏ/10 phút game của 1 quán; cửa sổ 30 tick; mặc định "không làm gì" = Auto; kết thúc khi hàng nhìn thấy < `L_tol` liên tục 10 tick; `resolution` 1 Player / 2 Auto / 3 Expired), `INC-04` chỉ là **bộ phun lỗi** (hàm băm không trạng thái, tắt ở bản phát hành; `AssertReleaseSafe` = cổng CI), đòn bẩy "gọi thêm nhân viên" (`RespondIncident{ADD_STAFF}` +1 slot, hiệu lực tick kế, hết sau 240 phút `[GIA DINH]`), `config/streets/incidents.json` + loader (ép `enabled=false` khi thiếu LO/hệ quả/bậc) | §20.7 |
| 5 | **§20.8.2/§20.8.2a:** sự kiện `IncidentStarted` (20) / `IncidentResolved` (22) **đã phát**; **mã mới 26 `IncidentUpdated`** `{incidentId, bottleneck, severity}` (cuối bảng — `IncidentStarted` đã đủ 6 đối số tối đa); bảng mã số `defCode`/`scope`/`severity`/`resolution`/`bottleneck`; **snapshot thêm `incidents[]`** (`[incidentId, defCode, storefrontId, startTick, durationTicks, severity, bottleneck]`, giữa `storefronts` và `sum`) | §20.8 |
| 6 | **Golden đổi CÓ CHỦ Ý:** `slice1.*` (rulesetVersion `vs1.5-d`, takeaway `PrepSec` 111 s do `θ = 0,95`, snapshot có `incidents`, `StreetState` tag `STS3`); **mới** `inc01.*` (`vs1.5-s`, "không làm gì") và `inc01_staff.*` (gọi thêm nhân viên lúc 16:16); golden VS1.1/VS1.2 **không đổi** | §20.8.3 |
| 7 | **§20.13 VS1.5:** đối chiếu từng tiêu chí (kết quả đo thật ở `src/HANDOFF_VS1_5.md`); `PertQuantile` **chưa có** (INC-04 injector dùng MODE của PERT) — SPEC GAP, cần khi INC-04 hiện cho người chơi (VS3) | §20.13 |

---

## CHANGELOG v0.11.4 (sau QA VS1.2/VS1.3 + Economist §18.9: BUG-010..015, spec gap #1/#2/#5/#7; Tech Lead)

| # | Thay đổi trong `04` | Mục |
| :-: | :--- | :-- |
| 1 | **§20.2 FSM đổi theo Economist §18.9 (v0.10.3):** đồng hồ kiên nhẫn từ `EnterConfirmed` đến `PrepStarted` (xuyên chờ ghế → hàng → quầy), `T_i = 1,5 phút + Exp`, trần 45 phút; **ghế giữ TRƯỚC hàng gọi món** (hết ghế: `κ_conv`=0,4 đổi mang đi, còn lại `WaitingSeat` trong đồng hồ chung); `dwell ≤ 150 phút`; Combined: 1 server giữ khách end-to-end (`StationLayout` trong `FnbFormatProfile`); cạnh mới `AtDoor→WaitingSeat`, `AtDoor→QueuedOrder (ConvertTakeaway)`, `WaitingSeat→QueuedOrder`, `Ordering→Leaving (Patience)`, **`Paying→Seated`** (sửa SPEC GAP #1); bỏ `Ordering→WaitingSeat`, `WaitingSeat→Ordering`. 24 cạnh | §20.2 |
| 2 | **§20.8.2a bảng mã số chốt** (`reasonCode`, `channel`, `method`, `emotion`, `Despawned.outcome`, `StoreDecision.outcome`, `openState`, `persona`, `itemCode`, `stationId`) + quy tắc `reasonCode` của `PassBy`; sự kiện **mới** mã 19 `WaitingSeat`; thêm trường cuối `OrderPlaced.stationId`, `StorefrontState.nextToggleTick`; `JoinedQueue.stationId = 0` (BUG-014) | §20.8 |
| 3 | **Định dạng frame/golden chốt (BUG-013):** `hello`/`d`/`end`, khóa `tick`, `seq:[từ,đến]` (liên tục), `h`, `sum`; mọi tick có frame; snapshot chuẩn tắc + quy tắc reducer + trạng thái nhìn được; golden `slice1.events.jsonl` + `slice1.snapshots.jsonl` | §20.8.3 |
| 4 | Code (không đổi spec): `StreetState` đưa ra khỏi `WorldState` qua `IWorldStateExtension` (gap #9); Kernel **faulted** khi tick dở (BUG-015); bộ quét "không float" mở rộng (BUG-011) | — |
| 5 | **Golden đổi có chủ ý:** `slice1.events.jsonl` (đổi định dạng + hành vi Combined/ghế trước) và hằng hash của `StreetState` (`STS2`); golden VS1.1/VS1.2 **không đổi** | — |

---

## CHANGELOG v0.11.3 (Phụ lục B Brief #09 — avatar chủ quán + 3 chế độ camera POV/FPP ↔ TPP ↔ Tổng quan, DEC-151..156; **chỉ tài liệu, không sửa `src/`**, không đụng VS1.3)

| # | Thay đổi trong `04` | Mục |
| :-: | :--- | :-- |
| 1 | **§20.10A mới** "Avatar chủ quán và 3 chế độ camera": kiến trúc client (Presentation) tách khỏi Sim; 1 scene graph + 1 `StreetViewReducer` + `ViewState` riêng; bộ test `TC-VS2-AVA-1..5` bảo đảm DEC-151 (cùng seed ± avatar ⇒ cùng `EventLogHash`/`StateHash`); va chạm/điều hướng ở client; tương tác ngắm/bấm → cùng pipeline lệnh (DEC-152); telemetry `camera.changed`; ngân sách theo chế độ + LOD theo khoảng cách camera + picking giải tích; mobile; chọn **tự viết controller** (không addons/thư viện) | §20.10A |
| 2 | **DEC-157..160 của Tech Lead** (đề xuất số; Brief B chiếm DEC-151..156): 157 avatar/camera/input/va chạm 100% client, 0 bề mặt server · 158 một scene, một reducer, `ViewState` tách rời, chuyển chế độ không tải lại · 159 picking giải tích + cùng `CommandBus`, lệnh không mang thông tin camera · 160 ngân sách chế độ avatar dùng cổng sẵn có (Phố/Quán, kiểm ở FOV 100°), không nới; controller tự viết | §20.0, §20.10A |
| 3 | **Bước kỹ thuật VS2.2** (avatar + FPP/TPP + chuyển góc; DEC-155) vào lộ trình; **VS2.1–VS2.2 = VS2** | §20.13 |
| 4 | Rào chắn "hình ảnh không là nguồn sự thật" thêm #9 (avatar/camera không có bề mặt server) và #10 (camera không đổi dữ liệu); cổng B1a/B4 thêm quy tắc chế độ avatar (không nới số); rủi ro R-ST-15..18; điểm cần thống nhất REQ-TL-DES-02, REQ-TL-BA-04, REQ-TL-LEC-02, O-12 | §20.10, §20.12, §20.14 |
| 5 | **Cam kết kiểm tra:** thêm camera avatar **không được đổi bất kỳ golden nào** (`tests/golden/**`, digest/hash ghim trong test C#, `layoutHash`) — cổng CI theo đường dẫn + `git diff --exit-code` | §20.10A.7 |

---

## CHANGELOG v0.11.2 (sau VS1.1 — đồng bộ spec với code đã chạy; QA `src/TEST_REPORT_VS1_1.md`: BUG-007/008/009; Tech Lead)

| # | Thay đổi | Mục |
| :-: | :--- | :-- |
| 1 | **BUG-009 — chốt schema `SimEvent` v1:** `[code, sec, agentId, ...args(0..6), [nodePath]]`; `nodePath` = payload biến độ dài `ushort[]` (nodeId); `canonicalBytes` băm thêm **`u8 argCount`, `u16 pathLen`, `u32 eventCount`/tick, `u32 SchemaTag`** và **`u64 seq` VÀO hash** (bản nháp ghi "không có seq"). Golden `EventLogHash` VS1.1 đổi có chủ đích | §20.8.2, §20.8.3 |
| 2 | **BUG-007 — sở hữu sự kiện:** `EventBuffer` thuộc **từng `SimulationKernel`** (không phải dữ liệu state); Kernel chỉ cài vào `WorldState.Events` trong lúc pipeline chạy rồi gỡ; state trả ra/`CurrentState` luôn có `Events == null` ⇒ fork/snapshot không chia sẻ sự kiện. Chốt phần của state vào `StateHash` (xem §20.3 cuối mục) | §20.3 |
| 3 | **6 điểm lệch spec ↔ code (HANDOFF VS1.1 §8), đã sửa tại chỗ:** (a) §3.4.1 mã mẫu `fixed ulong`/`Count=12` → `[InlineArray]`, `Count=13` (`StreetSpawn=12`); (b) §3.2 mã mẫu `AdvanceTick` là bản lược giản (code trả `WorldState`, `TimeSystem` chốt `Tick`); (c) §20.3 `StreetState.Events` ↔ `WorldState.Events` — thay bằng quy tắc #2; (d) §20.4 PERT: chưa có bảng, chờ tham số sự cố (Economist) trước VS1.5, VS1.1 chỉ có `ExpQuantileQ16`; (e) §20.8 `u8 sec` = giây trong tick `[0,59]`, `seq` vào hash (#1); (f) §20.4A `transitionHalfWindowMinutes` là tham số **trình diễn** (client), **không** vào Sim/`rulesetVersion`; chỉ `startMinutes[4]` | §3.2, §3.4.1, §20.3, §20.4, §20.8, §20.4A |
| 4 | **BUG-008:** cổng "không float/double/decimal/`Math.Exp`" mở rộng thành test quét **toàn bộ `Domain/**` + `Application/**`** (kể cả literal mũ `1e5`, `Convert.ToDouble`, `Half`); ngoại lệ có lý do duy nhất: `ITrainingModeClock` (metadata tốc độ đồng hồ thực, ngoài `AdvanceTick`) | §3.4.2 |

---

## CHANGELOG v0.11.1 (áp `06_doi_chieu_pho_song_dong.md` — quyết định trọng tài của BA; chỉ tài liệu, không sửa `src/`)

| # | Thay đổi trong `04` (§20 + vài dòng ngoài §20) | Nguồn `06` |
| :-: | :--- | :-- |
| 1 | **DEC của Tech Lead đổi 120..132 → 130..142** (1-1, một lượt `perl`; không chạm `Eco-DEC-…`, DEC-110..119, Eco-DEC-120..122); cập nhật cả 3 dòng ngoài §20 (§3.1 `DEC-131`, §7.3 `DEC-134`, §19.2 `DEC-130`) và 2 câu giải thích dải số | §1.2–§1.3, T-1 |
| 2 | **Bước kỹ thuật `S1..S11` → `VS1.1..VS1.8, VS2.1, VS3.1, VS4.1`**; `BA-S1..S5` → `VS1..VS5`; nhãn `B1..B5` của §20.12 giữ nguyên | §3, T-2 |
| 3 | **Danh mục sự cố canonical `INC-01..09`** (khóa ổn định `defCode`, thêm `legacyRefs`, `unlockTier`, `moscow`, `vs`, `approvedLoIds`); `PaymentFailedExit` ↔ INC-03; bỏ khối "Lệch đánh số", đóng REQ-TL-INC-01; **VS1 nghiệm thu bằng INC-01** (phái sinh), INC-04 = fault injector `enabled=false` ở VS1; thẻ sự cố "pull" | §2, T-3, T-4 |
| 4 | **Trần theo lát cắt (§20.12 B1a/B4)**: Sim 128/96 (VS1–VS2) → 256/192 (VS3+); vẽ 30 → 60 → 60 → 100-có-điều-kiện; Phố 60/60k (VS1) → 120/120k; Quán 90/70k; mobile đo-không-cổng tới VS5; tải ≤ 2 MB + Three; JS 4/8 ms (con ≤ 2/5); preset FPS của Designer; **"số ngặt hơn là cổng" (DEC-146)**. Số băng thông/CPU/snapshot giữ nguyên | §4, T-5 |
| 5 | **`AccountCode` còn thiếu: 3341, 6423, 6429 và 3311** (3311 BA kiểm code thêm) — VS1.7 (3341+6423 bắt buộc; 6429, 3311 không chặn VS1) cùng `PostFnbLoss`/`PostOperatingExpense` | §2.1 (5), T-6 |
| 6 | VS1.2: đoạn phố mô phỏng **200 m** + cửa sổ trình diễn **60 m**, `n_street` = số quán mô phỏng (DEC-148); VS1.3: trường `PaymentTiming` (AtPickup/AfterDwell, O-6); VS1.4: `street.html` + `styles.css` 4 token màu (O-7) + telemetry VS1; `ambientMilli` giữ tên; `closingGraceMin` = `T_grace` (đề xuất 25 phút); Tối vắt nửa đêm (DEC-149); replay 60 giây lên VS3 (O-4, mặc định BA); đóng REQ-TL-BA-01/02, REQ-TL-INC-01, chuyển REQ-TL-ECO-04 sang Eco 18.7 | T-7..T-13, §5 |

Việc **code** nêu ở `06` (thêm enum/`PostFnbLoss` ở VS1.7, `styles.css`, `PaymentTiming`, xác nhận baseline `dotnet test` trước VS1.1) **chưa làm** — chỉ ghi vào kế hoạch VS (§20.13).

---

## CHANGELOG v0.11

Tích hợp `docs/phase1/00i_brief_pho_song_dong.md` (Scope Change Brief #09 — "Phố sống động": người chơi **nhìn thấy** khách đi lại, vào quán, gọi món, thanh toán, sự cố, và cả dãy phố; DEC-103..109) và đối chiếu với phần BA đã viết (`03_functional_spec_backlog.md` v1.10: Epic E-37, BR-047..057, Data Dictionary §7.6, lát cắt VS1..VS5). Toàn bộ nội dung mới nằm ở **§20 (mới)**; **Mục 1–19 không đổi** ngoài 3 dòng `[GHI CHÚ v0.11]` additive (§3.1, §7.3, §19.2) để trỏ tới §20. Vòng này **chỉ tài liệu — không sửa `src/`**.

| Mục | Nội dung | Mức độ |
| :--- | :--- | :--- |
| §20.1 | Bounded Context thứ 6 **"Street & Pedestrians"** (DEC-130) — `Street`/`CustomerAgent`/`Incident` là Aggregate Root của context mới; `KitchenQueue`/`PrepTicket` ở lại Company Operations; nối nhau bằng port + Domain Event | **Mở rộng DEC-092** (5 → 6 context) |
| §20.2–§20.4 | `CustomerAgent` FSM (DEC-103), `DemandSystem` số nguyên (λ, Poisson, balk — không float), mô phỏng **rời rạc theo sự kiện bên trong Economy Tick** với độ phân giải giây game (DEC-131), RNG theo bộ đếm theo-agent, composite `StreetEngine` chiếm slot 8–12 của §3.3 (DEC-132) | Mới — **không đổi thứ tự 28 system** |
| §20.4A | **Đồng hồ ngày–đêm** (Phụ lục A Brief #09, DEC-115..119 → **DEC-141**): `GameClock{day, minuteOfDay, period}` từ `TimeSystem`, nằm trong **mọi** snapshot/delta; `DayPeriodPolicy` ranh giới cấu hình (Sáng/Trưa/Chiều/Tối, qua nửa đêm); lịch mở/đóng cửa + ca nhân viên theo giờ là sự kiện Sim có giây; `h(hour)` hằng số theo giờ (không nội suy trong Sim); client chỉ nội suy ánh sáng, cấm dùng đồng hồ máy; tạm dừng/tăng tốc tập lái giữ đúng hiệu ứng buổi | Mới |
| §20.4 (DEC-142) | Đối chiếu Economist §18 (v0.10, đã tồn tại): quyết định vào quán MNL **một lần lúc spawn**; chế độ sinh khách **D/S**; **khách nền cosmetic do client sinh** (Eco-DEC-110); **DEC của Tech Lead nằm ở DEC-130..142** (đổi từ 120..132 theo `06_doi_chieu_pho_song_dong.md` §1.2) vì DEC-110..114 + 120..122 là của Economist, DEC-115..119 là Phụ lục A, 123..129 dự phòng Giảng viên/Designer | Mới + chỉnh số |
| §20.5–§20.6 | `KitchenQueue` thật + `OrderStation` thay tính tổng hợp; **thực thi đúng thang oracle 3 tầng A/B/C + T0–T9 của Economist** (`01` §18.5, chế độ D/S), `HourlyKitchenOracle` mới, `KitchenCapacityCalculator`/`MarginBasedCalculator` giữ làm oracle (DEC-133); agent trả tiền → `PendingFnbSale` → `LedgerOutbox` → `LedgerSystem.PostFnbSale` **nguyên vẹn** (DEC-095/096 không đổi) | Mới, tái dùng code hiện có |
| §20.7 | Khung `Incident` (danh mục JSON, tác động là tập đóng, tiền chỉ đi qua intent có sẵn) (DEC-139) | Mới |
| §20.8–§20.9 | Event stream: schema `CustomerJourneyEvent` (khớp §7.6 của BA), ID ổn định, `seq`, versioning, kênh `public`/`owner` (DEC-134); snapshot+delta+resume+replay; **WebSocket trên Gateway**, SimHost publish 1 lần/tick qua Redis Pub/Sub, phương án REST polling dùng trước (DEC-135) | Mới — mở rộng §1.4/§7 |
| §20.10 | Nội suy trình diễn: server phát **ý định + lịch** (nodePath, t0, tốc độ) chứ không phát vị trí từng tick; đồng hồ trình diễn trễ 1 tick; pause/tốc độ; 6 rào chắn "hình ảnh không là nguồn sự thật" (DEC-104/137) | Mới |
| §20.11 | Street model: JSON cấu hình trong repo + JSON Schema + `layoutHash`; liên kết `Region`; quán NPC/đối thủ chạy **cùng engine** (DEC-138) | Mới |
| §20.12 | **Bảng ngân sách có số**: số agent, kích thước sự kiện, băng thông/client, CPU tick (online 10 s & tập lái nhanh), chi phí vẽ Three.js (InstancedMesh/LOD/2 camera), egress; 3 tầng trình diễn Live/Observe/Timelapse (DEC-136). Trần theo lát cắt VS1..VS4 (Sim 128/96 → 256/192; vẽ 30 → 60 → 100 có điều kiện; Phố 60/60k → 120/120k; Quán 90/70k; tải ≤ 2 MB + Three) theo `06` §4, quy tắc "số ngặt hơn là cổng" (DEC-146) | Mới — **không đổi §8.1/§8.2** (street stream nằm trong ngân sách đã có) |
| §20.13 | **Lộ trình lát cắt dọc VS1.1..VS4.1** (mỗi bước có tiêu chí đo được + test oracle), bảng tái dùng/bỏ code hiện có; Demo console + form nhập số đơn → chế độ `debug/override` (DEC-140) | Mới |
| §20.14 | Rủi ro, câu hỏi mở gửi Economist/BA/Giảng viên/Designer 3D, danh mục DEC-130..142 | Mới |
| §3.1 / §7.3 / §19.2 | 3 dòng `[GHI CHÚ v0.11]`: Store Tick 4 Hz **không dùng cho Street**; sự kiện Khách ở §7.3 ánh xạ sang tên stream của §20.8; context thứ 6 | Ghi chú additive |

**Tóm tắt phản biện kỹ thuật (Tech Lead):** (1) yêu cầu "xem từng khách" **khả thi trong ngân sách** vì chi phí mô phỏng tỷ lệ với *số sự kiện*, không với số agent sống, và băng thông ~0,1–0,2 KB/s/client ở nhịp 10 s/tick (đỉnh thường 75 B/s, stress 0,22 KB/s); (2) rủi ro thật nằm ở **web client trên mobile** (overdraw/fill-rate) và ở **tính nhất quán số ngày ↔ sự kiện** (DEC-105), không ở server; (3) một bẫy thiết kế cần chặn ngay: **không để mô phỏng phụ thuộc người quan sát** (Store Tick "chỉ cho cửa hàng có observer" ở §3.1 sẽ làm kết quả kinh tế đổi theo việc ai đang xem — vi phạm D-06/BR-047) — Street luôn chạy cho mọi quán, bất kể có người xem; (4) hoạt cảnh ở Live là **thời gian game ×6** (1 giây thật = 6 giây game), Designer phải cách điệu chu kỳ bước; (5) cap BA đề xuất (120 sim / 60 render) **thấp hơn nhu cầu stress**: đỉnh thường ~55–65 agent (cà phê dwell 90 phút), `INC-04` đẩy lên ~100–160 — đề xuất nâng lên 256 / 100 (desktop) – 60 (mobile) (§20.12).

---

## CHANGELOG v0.10

Tích hợp `docs/phase1/00h_brief_platform_web_first.md` (Scope Change Brief #08 — Platform mục tiêu: Web trước, Mobile sau, DEC-098..102). Bối cảnh phát sinh: chủ dự án muốn tự trải nghiệm UI 3D; kiểm tra thấy máy hiện tại **không có Unity Editor/Hub cài sẵn**, và quan trọng hơn, mục tiêu platform thật của sản phẩm là **web**, không phải desktop/Unity-native như D-01 gốc ngầm giả định. Đây là thay đổi **lớp Presentation/Gateway**, **KHÔNG đổi** Simulation Core (DEC-100, xác nhận bằng code thật — xem điểm 4 dưới).

| Mục | Nội dung | Mức độ |
| :--- | :--- | :--- |
| D-01 (§0), §1.4 (dòng Engine/Client) | Platform mục tiêu MVP = **Web** (DEC-098); đánh giá lại D-01 dưới ràng buộc mới (DEC-099) — chọn **Three.js qua CDN** (DEC-102), không phải Unity WebGL build (bị loại ngay vì cần Unity Editor để build, không có trên máy hiện tại) hay Babylon.js. Unity 6 LTS giữ lại làm phương án cho mobile native **sau này**, không xóa khỏi tài liệu | **Sửa quyết định** (D-01), không phá vỡ nguyên tắc Dependency Rule đã có |
| §1.2b (mới) | Bảng so sánh 3 phương án web-3D (Unity WebGL export / Three.js / Babylon.js) theo đúng khung tiêu chí §1.2, trọng số theo ràng buộc mới (tải nhanh/không cài đặt/kích thước build/hiệu năng mobile browser/tuyển dụng VN/chi phí/**dev-loop khi không có Unity Editor**) | Mới |
| §1.4 (dòng Gateway/API) | Ưu tiên lại giao thức: **HTTP REST là chính** ở bản tối thiểu (DEC-101); WebSocket (đã thiết kế ở §7) vẫn là kế hoạch bản đầy đủ; gRPC-Web hoãn tới khi có nhu cầu cụ thể | Sửa thứ tự ưu tiên, không xóa WebSocket đã thiết kế |
| Mục 19 (SKILL.md, Dependency Rule) | Xác nhận lại **không đổi** — `CapitalPulse.Gateway` (project Presentation mới) chỉ `ProjectReference` tới `CapitalPulse.Sim`/`CapitalPulse.Infrastructure`, không sửa 1 dòng nào trong 2 project đó (DEC-100) | Xác nhận, không sửa |
| Code thật (ngoài phạm vi tài liệu này, xem `src/README.md`) | `src/CapitalPulse.Gateway` (ASP.NET Core Minimal API, 3 endpoint HTTP REST + CORS), `src/CapitalPulse.Web` (HTML/CSS/JS tĩnh, Three.js qua CDN, gọi Gateway thật), `src/CapitalPulse.Presentation.Shared` (tách `CompanyRuntime`/`CompanyProfiles`/`OrderChannelAllocator`/`DailyChannelReportReader`/`EnvLoader` dùng chung giữa `CapitalPulse.Demo` và `CapitalPulse.Gateway`, trước đây `internal` chỉ trong Demo) | Mới + tái cấu trúc không đổi hành vi (166/166 test pass sau refactor, gồm 6 test Gateway mới qua `WebApplicationFactory` + Postgres thật) |

**Không đổi:** mọi công thức kinh tế (`01_economic_model_spec.md`), toàn bộ §3 (Simulation Core), §5 (Mô hình dữ liệu), §6 (LedgerSystem double-entry) — đây chính là bằng chứng giá trị của việc tách lớp triệt để đã làm từ v0.9 (DEC-091): đổi client không đòi migrate logic kinh tế (DEC-100).

---

## CHANGELOG v0.2

Brief `00a_brief_the_gioi_online.md` huỷ DEC-001 ("MVP chơi đơn, multiplayer Phase 3") và chốt DEC-010 **server-authoritative, multiplayer-first ngay từ dòng code đầu tiên**. Đây là thay đổi kiến trúc, không phải thay đổi tính năng. Toàn bộ tài liệu đã được chỉnh lại theo đó.

| Mục | v0.1 | v0.2 | Mức độ |
| :--- | :--- | :--- | :--- |
| Phạm vi MVP | Chơi đơn, 1 cửa hàng | **Shared world 1 shard/quận, 24–60 CCU**, chơi đơn thành chế độ tập lái | **Phá vỡ** |
| Vị trí Simulation Core | Chạy in-process trong client Unity | **Chạy authoritative trên server Linux**; client không có Sim Core | **Phá vỡ** |
| `ISimulationFacade` | `InProcessSimulationFacade`, Phase 3 mới có remote | **`RemoteSimulationFacade` là mặc định từ M0**; in-process chỉ dùng cho test headless và chế độ tập lái offline | **Phá vỡ** |
| Mô hình tick | 1 tick = 1 phút game, một luồng duy nhất | **Hai nhịp tick**: Economy Tick toàn shard (1 phút game) + Store Tick vận hành (chi tiết hơn, chỉ cho cửa hàng có người quan sát) | **Phá vỡ** |
| Determinism | Cùng seed + command ⇒ cùng kết quả (1 người chơi) | Mở rộng: **command từ N người chơi phải được total-order hoá** trước khi vào tick (§9.4) | Mở rộng |
| Ledger | Một company | **Phân vùng theo company; giao dịch xuyên company (B2B, góp vốn, cho vay) phải nguyên tử và cân đối kép hai bên** (§13) | Mở rộng |
| Người chơi offline | Không có khái niệm | **Background Simulation theo SOP/ngân sách, có trần hiệu suất** (§10) | Mới |
| NPC | ~150–400 khách hiển thị | **Hàng nghìn NPC khách + NPC đóng thế 7 vị thế kinh tế**, kiến trúc AI-LOD 3 tầng (§11) | Mới |
| Hợp đồng | Không có (chỉ hợp đồng NPC đơn giản) | **Contract Engine** là service riêng, có bộ máy cưỡng chế tự động, ký quỹ, escrow (§12) | Mới |
| Chống gian lận | Không đề cập | **Chương riêng** (§11, module `M-43 AntiCheatSentinel` §4.1/§4.2b): xác thực server, chống speed hack/macro, rate limit, phát hiện cụm tài khoản, chống RMT | Mới |
| Performance budget | Chỉ client (FPS, draw call) | Thêm **server budget**: tick time/shard, bandwidth/client, DB growth, chi phí hạ tầng/shard/tháng (§8) | Mở rộng |
| Module | 32 module | **45 module** (thêm M-33..M-45: mạng, contract, market, reputation, offline-sim, anti-cheat, NPC fill, matchmaking/shard) | Mở rộng |
| Milestone | M0–M6 theo lộ trình chơi đơn | **M0–M6 theo brief §7**: M3 = multi-seller + Contract Engine, M4 = thị trường vốn + playtest 24 người, M6 = playtest 60 người | Thay thế |
| Rủi ro | 15 rủi ro kỹ thuật | Thêm **12 rủi ro online** (RISK-M01..M10 của brief được quy chiếu sang biện pháp kỹ thuật) | Mở rộng |

**Điều KHÔNG đổi** — và đó là lý do thiệt hại của thay đổi phạm vi này ở mức chấp nhận được: `Money` kiểu `long` (D-03), double-entry event-sourced ledger (D-05), determinism theo seeded stream (D-06), nguyên tắc "Simulation Core không phụ thuộc engine" (D-02), và nguyên tắc "UI chỉ đọc read-model" (R2). Bốn trụ này được thiết kế từ v0.1 **chính vì** phòng trường hợp phải lên server; chúng không cần viết lại. Phần phải làm mới là transport, contract, offline sim, anti-cheat và vận hành.

---

## CHANGELOG v0.3

Hoàn thiện các mục còn thiếu của v0.2 (§8–§13, bị cắt giữa dòng sau §7.5) và tích hợp hai brief mới: `00b_brief_da_tien_te.md` (đa tiền tệ) và `00c_brief_ngon_ngu.md` (đa ngôn ngữ). **Mục 1–7 không đổi một dòng nào** — chỉ thêm tiếp §8 trở đi.

| Mục | Nội dung | Mức độ |
| :--- | :--- | :--- |
| §8 | Ngân sách hiệu năng — tổng hợp từ các mục rải rác (min spec GTX 1060, SimHost RAM, CCU/shard, catch-up policy) thành một bảng đầy đủ, thêm ngân sách client/server/hạ tầng | Mới (tổng hợp) |
| §9–§11 | Chiến lược test, quy trình bàn giao Tester, bảng rủi ro kỹ thuật tổng hợp (RISK-M01..M15) | Mới |
| §12 | Rà soát module breakdown online: 12/13 module đã có ở §4 (M-33..M-45); bổ sung **M-46 AuctionSystem** còn thiếu, chèn vào đúng vị trí bảng §4.1/§4.2b | Mở rộng §4, không viết lại |
| §13 | Lộ trình M0–M6 hợp nhất (module + đa tiền tệ + i18n) | Mới |
| §14 | **Kiến trúc đa tiền tệ** — hủy giả định "VND là tiền tệ duy nhất" ngầm trong §5.2/§6 (các mục đó vẫn đúng **cho một company có tiền tệ chức năng cố định**; §14 mở rộng `Money` để mang theo `CurrencyCode` mà không phá vỡ bất biến ∑Nợ=∑Có của §6.4) | Mở rộng, không phá vỡ §5–§6 |
| §15 | **Kiến trúc i18n** — áp nguyên tắc R2 (§2.3, §7.5) cho chuỗi văn bản: "Presentation chỉ đọc read-model" nay gồm cả "Presentation chỉ đọc translation key, không hard-code chuỗi" | Mới |

**Lưu ý đánh số lại — ĐÃ SỬA ở v0.3 (Vòng 2 Cross-Review).** Bản thảo v0.1/v0.2 có vài chỗ trong TÓM TẮT ĐIỀU HÀNH (§0) và CHANGELOG v0.2 tham chiếu số mục dự kiến trước khi hai brief 00b/00c và §8–§15 xuất hiện ("§14" cho chống gian lận, "§15" cho performance budget, "§22" cho câu hỏi mở CF-01/CF-02, "§20"/"§18" cho CommissionBase và Economy Health Dashboard, "§12.3" cho command hợp đồng/thị trường). Toàn bộ các tham chiếu này đã được **sửa trực tiếp tại chỗ** trong Mục 0 và CHANGELOG v0.2 ở trên để khớp cấu trúc mục thật của v0.3: chống gian lận → §11 + module `M-43 AntiCheatSentinel` (§4.1/§4.2b); performance budget → §8; CommissionBase → §6.3; Economy Health Dashboard → §11.1 + module `M-44 EconomyHealthMonitor` + mốc M3 (§13); CF-01/CF-02 → không có mục riêng, mô tả đầy đủ nằm ngay tại điểm nêu trong Mục 0; command hợp đồng/thị trường → §7.2/§7.4/§9.4 + module `M-36`/`M-37`/`M-38` (§4). §14 và §15 trong bản v0.3 là đa tiền tệ và i18n, theo đúng brief 00b/00c — không liên quan đến các tham chiếu cũ nói trên.

---

## CHANGELOG v0.4

Tích hợp `docs/phase1/00d_brief_von_va_thoi_gian.md` (DEC-050..DEC-060). Brief này **chốt CF-01** (câu hỏi mở lớn nhất ở §0 điểm 1 của v0.3: "tốc độ shard phải nhanh hơn 1x, hoặc 6 tháng phải định nghĩa lại") — coi như **đã trả lời**: world clock shard chạy ở tỷ lệ cố định DEC-056/057, không còn là câu hỏi mở. CF-02 (mâu thuẫn số học kịch bản gốc) cũng coi như được brief 00d thay thế hẳn bằng tỷ lệ mới, không cần đối chiếu lại kịch bản gốc nữa.

| Mục | Nội dung | Mức độ |
| :--- | :--- | :--- |
| §3.1 | Đổi toàn bộ hằng số nhịp thời gian: `REAL_SECONDS_PER_TICK` từ ngầm định 0,5 s (2 Hz, suy từ "12 phút thực/ngày game" ở Điều lệ đội ngũ Vòng 1) sang **10 s** (0,1 Hz) theo DEC-057; world clock online không còn mô tả bằng "1x" mà bằng tỷ lệ cố định 1 ngày thực = 6 ngày game (DEC-056) | **Phá vỡ** (hằng số nền tảng của mọi system) |
| §3.1, §3.5.2, D-09 (§0) | Mọi chỗ còn ghi "12 phút thực/ngày game" hoặc "500 ms/tick" (snapshot cadence, transport rationale, ví dụ minh họa) sửa thành quy đổi mới 10 s/tick = 240 phút thực/ngày game | Sửa lỗi nhất quán |
| §7.2 (M-19 LoanSystem), mới | **`ILoanEligibilityCheck`** — gate thật trước khi chấp nhận `TakeLoan`, kiểm tra điều kiện G1 (CreditScore + tuổi doanh nghiệp) và G2 (Collateral + LTV) theo DEC-052..055, thay vì chỉ hiển thị CreditScore như chỉ số xã hội | Mới (business rule, không phải UI) |
| §6.1 (Chart of Accounts) | Xác nhận/bổ sung metadata `IsPledgeable`/`DefaultLtvBps` cho `FixedAssetEquipment`, `FixedAssetFitOut`, và cổ phần công ty khác nắm giữ — nền cho hạn mức vay thế chấp theo LTV (DEC-054/055) | Mở rộng, không phá vỡ bất biến §6.4 |
| §8.2, §8.4 | Tính lại ngân sách tick time/CPU theo nhịp mới: chu kỳ Economy Tick thực tăng từ 500 ms lên **10.000 ms** (chậm đi 20 lần, KHÔNG nhanh hơn) ⇒ ngân sách CPU/tick được **nới ra**, không bị siết; số tick xử lý mỗi giờ thực giảm từ ~7.200 xuống **360** | Sửa hướng tác động (ngược lại giả định ban đầu trong brief, xem Changelog note dưới) |
| §4.1.b (mới), M-40 OfflineOperationsSystem | Xác nhận thuật toán fast-forward tổng hợp thống kê cho khoảng offline lớn, không tick chi tiết từng phút game, theo cảnh báo DEC-056..060 §3.3 của brief | Mở rộng mô tả, không đổi giao diện module |

**Lưu ý quan trọng — chiều tác động ngược lại so với nhận định ban đầu trong brief 00d §4 (dòng giao việc cho Tech Lead):** brief viết "xác nhận lại ngân sách hạ tầng theo nhịp tick mới (6x nhanh hơn so với giả định '12 phút thực/ngày game' cũ)". Sau khi tính lại (xem §8.2), **điều này SAI**: nhịp tick mới (10 s/tick) **chậm hơn** nhịp ngầm định cũ (0,5 s/tick suy từ 12 phút/ngày) **20 lần**, không nhanh hơn. Số Economy Tick SimHost phải xử lý mỗi giờ thực giảm từ ước tính cũ ~7.200 tick/giờ xuống còn **360 tick/giờ** — tải CPU tick-processing giảm, không tăng. Phần có thể tăng tải thực sự là **Background Simulation (M-40)** khi một người chơi quay lại sau một khoảng offline dài tính theo NGÀY GAME lớn hơn trước (vì world clock giờ chạy nhanh hơn theo ngày-game/ngày-thực — xem §3.3 brief và mục offline dưới), chứ không phải do tick nhanh hơn. Đã sửa lại hướng kết luận ở §8.2/§8.4 cho đúng.

---

## CHANGELOG v0.5

Tích hợp `docs/phase1/00e_brief_dia_ly_thuc.md` (Scope Change Brief #05 — neo vào địa lý thật VN+CN, DEC-061..DEC-065). Nhiệm vụ Tech Lead ở Mục 7 của brief: thiết kế schema `Region` 3 tầng mở rộng được, chọn nguồn dữ liệu geo thật cho dựng bản đồ, và xác nhận tác động lên Data Model/LedgerSystem. Toàn bộ nội dung mới nằm ở **§16 (mới)**; **Mục 1–15 không đổi một dòng nào.**

| Mục | Nội dung | Mức độ |
| :--- | :--- | :--- |
| §16.1 | Schema `Region` 3 tầng (Country → Province → District), thay thế `DISTRICT` đơn tầng hư cấu ở ERD §5.1; mở rộng thêm địa phương mới chỉ cần thêm dòng, không đổi schema | **Phá vỡ** cấu trúc không gian của §5.1 (DISTRICT), nhưng không đổi §6 (Ledger) |
| §16.2 | Nguồn dữ liệu geo thật (OpenStreetMap/GADM) cho ranh giới quận/huyện VN+CN, pipeline tải → đơn giản hóa polygon → import World Layout Tool | Mới |
| §16.3 | Rà soát tác động: `Region` không thay `CurrencyCode`/tiền tệ chức năng (§14) — tiền tệ chức năng vẫn gắn theo company, suy ra từ `Region.CountryCode` cấp cao nhất, không gắn theo `District`/`Province` | Xác nhận khả thi, không đổi bất biến §6.4/§14 |
| §16.4 | Xác nhận lại ngân sách hiệu năng/asset (§8) — không đổi, vì đây là thay đổi dữ liệu/metadata (thêm bảng `Region`, thêm polygon tĩnh để dựng bản đồ), không thêm engine/hệ thống runtime mới | Xác nhận, không mở rộng §8 |

---

## CHANGELOG v0.6

Tích hợp `docs/phase1/00f_brief_da_mo_hinh_kinh_doanh.md` (Scope Change Brief #06 — đa mô hình kinh doanh, DEC-070..DEC-075). Đây là **thay đổi cấu trúc lõi dữ liệu và lõi tính KPI**, không phải thêm nội dung — toàn bộ giả định ngầm "chỉ có F&B" trong §5 (ERD) và §6 (Chart of Accounts/KpiEngine) phải tổng quát hóa để nhận một `BusinessModel` làm tham số, **không viết lại Ledger (§6.4 giữ nguyên nguyên vẹn)**. Toàn bộ nội dung mới nằm ở **§17 (mới)**; **Mục 1–16 không đổi một dòng nào** — §5.1 (ERD) và §6.1 (Chart of Accounts) hiện tại vẫn đúng 100% cho F&B, chúng trở thành **1 trường hợp cụ thể** của khung tổng quát ở §17, không bị xóa hay viết lại.

| Mục | Nội dung | Mức độ |
| :--- | :--- | :--- |
| §17.1 | ERD tổng quát hóa theo DEC-071: `BusinessModel` (gốc), `Offering`/`CostComponent`/`CapacityUnit` (3 thực thể tổng quát) với `MenuItem`/`Recipe`/`Ingredient` của F&B (§5.1, 83 user story đã viết) trở thành bảng con kế thừa (specialization) qua discriminator — ERD mới **cộng thêm vào** §5.1, không thay thế | **Mở rộng kiến trúc** (không phá vỡ §5.1) |
| §17.2 | Economic Profile Strategy Pattern — `IEconomicProfileCalculator` + 3 implementation (Margin/Capacity/Burn-based) theo DEC-072 và Mục 4 brief; `KpiEngineSystem` (M-20) gọi đúng implementation theo `BusinessModel.EconomicProfile` của company, không hard-code công thức CM/BEP | **Phá vỡ có kiểm soát** cách M-20 hoạt động (thêm 1 lớp indirection), **không đổi** schema `KpiSnapshot` (§5.4) hay Ledger (§6) |
| §17.3 | Xác nhận InventorySystem (M-13), RecipeSystem (BOM_LINE ở §5.1), PosSystem (M-12), StaffSchedulingSystem (M-17) hoạt động thế nào ngoài F&B (Retail/Dịch vụ/SaaS) | Xác nhận + ghi chú, không đổi code hiện có cho F&B |
| §17.4 | Module MỚI `BookingSystem`/`CapacityScheduler` cho Dịch vụ cá nhân (M8) — schema `Appointment`/`CapacitySlot`, thuật toán phân bổ lịch, công thức Utilization Rate (Mục 4.2 brief) | Mới |
| §17.5 | Module MỚI `SubscriptionBillingSystem` (MRR/Churn) và `FundingRoundSystem` (thay `LoanSystem` cho SaaS — Seed/Series A/B, cap table, pha loãng) cho Tech/SaaS (M10) | Mới |
| §17.6 | HUD/read-model theo ngành — thêm `kpiSetId` vào `DashboardReadModel`, Presentation chọn bộ widget theo đó, không hard-code "Lợi nhuận Kinh tế" là KPI cố định | Mở rộng R2 (§2.3), không phá vỡ nguyên tắc "Presentation chỉ đọc read-model" |
| §17.7 | Rủi ro kỹ thuật — xác nhận Ledger/bất biến ∑Nợ=∑Có **không cần sửa**; rủi ro lớn nhất nếu tổng quát hóa sai từ M0 | Mới |

---

## CHANGELOG v0.7

Tích hợp `docs/phase1/00g_brief_da_dang_fnb_va_giao_hang.md` (Scope Change Brief #07 — đa dạng định dạng F&B + kênh phục vụ linh hoạt, DEC-080..DEC-087). Đây **không phải** `BusinessModel` thứ 6 — là tổng quát hóa **bên trong** F&B theo đúng pattern class-table đã dựng ở §17.1 cho `BusinessModel`, cộng một trường `channel` mới ở mức **đơn hàng** (không phải mức công ty). Toàn bộ nội dung mới nằm ở **§18 (mới)**; **Mục 1–17 không đổi một dòng nào** — `MENU_ITEM`/`BOM_LINE`/`CUSTOMER_ORDER`/`CHANNEL_CONTRACT` (§5.1) và `AppSalePostingRule` (§6.3) vẫn đúng 100%, §18 chỉ thêm 1 cột additive + 1 bảng con 1-1 + 1 interface mới.

| Mục | Nội dung | Mức độ |
| :--- | :--- | :--- |
| §18.1 | `FnbFormat` — bảng con 1-1 của `BUSINESS_MODEL`/`COMPANY` theo đúng pattern class-table §17.1 (DEC-080/081/087): 5 định dạng + `Khác/Tự do` baseline, FK bất biến gắn lúc thành lập, không ALTER `MENU_ITEM`/`EQUIPMENT` hiện có | **Mở rộng kiến trúc** (không phá vỡ §5.1/§17.1) |
| §18.2 | `CUSTOMER_ORDER.channel` (cột additive, enum `OrderChannel` DineIn/Takeaway/Delivery, DEC-083) tách biệt với `CHANNEL_CONTRACT.channel_id` (đối tác/nền tảng) đã có; `IDeliveryPlatformAdapter` + `DeliveryPlatformProfile` (mock, DEC-086) tái dùng khung `AppSalePostingRule` (§6.3) đã có sẵn gần như đúng hình dạng cần | Mới (interface + 1 cột), tái dùng posting rule đã có |
| §18.3 | `KitchenQueue` — resource dùng chung, mô hình hóa như 1 `CAPACITY_UNIT` (§17.1) đặc biệt (`unit_kind=KitchenStation`), dine-in và delivery cạnh tranh cùng hàng đợi qua `QueueServiceSystem` (M-10) mở rộng; cơ chế ưu tiên FIFO/EDF-theo-SLA; điểm mở rộng "bếp giao hàng riêng" (M-sau, DEC-085) | Mới, mở rộng M-10 không viết lại |
| §18.4 | `DashboardReadModel`/`KpiSetId` thêm `ChannelContributionRM[]` tách CM theo Dine-in/Takeaway/Delivery — chỉ thiết kế field, công thức do Economist cấp sau | Mở rộng read-model (§7.4/§17.6), không đổi nguyên tắc R2 |
| §18.5 | Rủi ro kỹ thuật — đồng bộ trạng thái đơn giao hàng với server-authoritative multiplayer (Brief #01); rủi ro shared-kitchen contention che lấp nguyên nhân gốc trong báo cáo | Mới |

---

## CHANGELOG v0.7.1

Nâng cấp hạ tầng runtime từ **.NET 8** sang **.NET 10** (bản mới nhất), theo yêu cầu dùng bản mới nhất của chủ dự án — môi trường build đã có sẵn runtime `Microsoft.NETCore.App 10.0.15` và SDK `11.0.100` (đủ build target `net10.0`). Đây **chỉ là** thay đổi phiên bản runtime/SDK, **không đổi** bất kỳ quyết định kiến trúc nào khác (Unity 6 LTS/URP, PostgreSQL/TimescaleDB, ASP.NET Core, double-entry ledger, determinism...). `CapitalPulse.Sim` đã được đổi `TargetFramework` sang `net10.0` và build/test lại thành công (87/87 test pass, 0 warning) — xem `src/README.md`.

| Mục | Nội dung | Mức độ |
| :--- | :--- | :--- |
| D-02 (§0, §1.1) | "Simulation Core: .NET 8 class library" → **.NET 10 class library** | Sửa phiên bản runtime, không đổi quyết định |
| §1.4 (bảng Stack) | Simulation Core, Simulation Server (SimHost): .NET 8 → **.NET 10** | Sửa phiên bản runtime |
| §2.1 (sơ đồ) | Nhãn "SIMULATION CORE — .NET 8 thuần..." → **.NET 10** | Sửa nhãn sơ đồ |

---

## CHANGELOG v0.9.2

**DEC-094** (mới, chi tiết triển khai Infrastructure — xem §19.4 mới): chốt dùng **trigger PL/pgSQL
`BEFORE UPDATE OR DELETE ... RAISE EXCEPTION`** để cưỡng chế bất biến "tầng 1 Ledger append-only"
(§5.3), thay cho `REVOKE UPDATE, DELETE ... FROM app_user` mà DDL mẫu ở §5.3 từng viết. Lý do: một
lượt code Infrastructure trước đã phát hiện thực tế trên Postgres 18.7 rằng `REVOKE UPDATE` làm cơ
chế kiểm tra FK (khóa dòng cha bằng `FOR KEY SHARE`, cần quyền `UPDATE`) luôn thất bại với lỗi
`42501`, buộc phải bỏ 2 FK `journal_entry.event_id → ledger_event`/`journal_line.entry_id →
journal_entry` để né xung đột. Trigger giải quyết được cả 2 mục tiêu cùng lúc: (1) chặn
UPDATE/DELETE ở mức bảng, áp dụng cho MỌI role kết nối (không chỉ 1 role bị revoke — ít lỗ hổng âm
thầm hơn về lâu dài); (2) không bị kích hoạt bởi khóa `FOR KEY SHARE` nội bộ của cơ chế FK check
(đó là một lệnh SELECT có lock, không phải một câu `UPDATE` thật), nên giữ được cả 2 FK nói trên.
Đây là chi tiết triển khai Infrastructure (không đổi DDL mẫu ở §5.3, không đổi quyết định nghiệp vụ
nào) — xem SQL thật đã cập nhật và kết quả test tại `src/CapitalPulse.Infrastructure/Migrations/
0002_ledger_event_sourcing.sql` + `src/README.md`.

## CHANGELOG v0.9.1

Chính thức hóa 2 `AccountCode` mà Tech Lead đã tạm thêm khi code `LedgerSystem` (xem XML doc `src/CapitalPulse.Sim/Domain/Ledger/AccountCode.cs`) để ghi đủ công thức $CM_{delivery}$ theo kênh (Brief #07/DEC-084, `01_economic_model_spec.md` §17.2): `PaymentProcessingFee = 6413` ("Phí xử lý thanh toán/nền tảng giao hàng", ứng với số hạng $\mu_{pay}\times\eta_{cashless}\times p$) và `ShippingExpenseMerchant = 6414` ("Chi phí vận chuyển quán tự chịu", ứng với số hạng $\sigma_{merchant}\times Fee_{ship}$). Chuyên gia Kinh tế xác nhận: mã số 6413/6414 **không đụng** mã nào đã dùng trong bảng (khoảng trống liền sau `ChannelCommission=6412`, trước `MarketingExpense=6418`, đúng quy ước nhóm 641x "Chi phí bán hàng" đang dùng) — giữ nguyên, không đổi số. Đây **không phải** tài khoản mới ngoài phạm vi Brief #07 — chỉ hợp thức hóa 2 dòng đã tồn tại trong code, cập nhật bảng §6.1 khớp với enum thực tế.

## CHANGELOG v0.9 (Vòng 1I — Mục 19 mới: Kiến trúc Microservice + DDD + Clean Architecture)

**Yêu cầu trực tiếp của chủ dự án (2 yêu cầu liên tiếp):** (1) "Kiến trúc phải xây theo hướng microservice để dễ bảo trì/nâng cấp; hướng nghiệp vụ dùng DDD; kiến trúc code dùng Clean Architecture." (2) "Xây dựng kiến trúc đúng với kiến trúc tổng thể yêu cầu, viết skill tuân thủ kiến trúc cũng như convention thống nhất để chạy xuyên suốt dự án."

| # | Thay đổi | Mục bị ảnh hưởng |
| :--- | :--- | :--- |
| C-48 | Thêm **Mục 19 — KIẾN TRÚC MICROSERVICE + DDD + CLEAN ARCHITECTURE**: hình thức hóa 3 lớp đã có (Simulation Core/Game Application/Presentation, §2.1) thành 4 lớp Clean Architecture chuẩn (Domain/Application/Infrastructure/Presentation) với Dependency Rule rõ ràng; xác định 5 Bounded Context + Aggregate Root theo DDD; thiết kế kiến trúc **hybrid microservice trung thực** — SimHost tiếp tục là modular monolith theo shard (KHÔNG phá DEC-010, lý do hiệu năng/determinism), chỉ các context không nằm trên tick nóng (Identity, Contract, Notification, Matchmaking) tách thành microservice độc lập thật. | **Mục 19 (mới)** |
| C-49 | **DEC-091** (mới): chốt 4 lớp Clean Architecture (Domain/Application/Infrastructure/Presentation) làm quy ước bắt buộc cho `src/CapitalPulse.Sim` và mọi service sau này — thay thế cách gọi "Simulation Core" không phân lớp nội bộ rõ ràng ở §2.1/§2.3 trước đây (§2.1/§2.3 giữ nguyên nội dung, bổ sung chú thích ánh xạ sang 4 lớp, xem §19.1). | 2.1 (chú thích), 19.1 |
| C-50 | **DEC-092** (mới): chốt 5 Bounded Context (Identity & Player, Company Operations, Ledger & Accounting, Contract & Market, Realtime & Notification) + Aggregate Root tương ứng (`Company`, `JournalEntry`, ...) — xác nhận `JournalEntry` là aggregate root **độc lập hoàn toàn** với `Company`, giao tiếp qua Domain Event, không tham chiếu ngược. | 19.2 |
| C-51 | **DEC-093** (mới): chốt kiến trúc **hybrid microservice** — bảng phân loại trung thực "việc nào tách microservice thật / việc nào giữ modular monolith + lý do hiệu năng" — xác nhận KHÔNG phá DEC-010 (D-07/D-08, SimHost stateful 1 process/shard, tick loop in-RAM không chạm DB). | 19.3 |
| C-52 | Bàn giao: tái cấu trúc `src/CapitalPulse.Sim/` theo đúng 4 lớp (Domain/Application), code `SimulationKernel` (Application) + `LedgerSystem`/`JournalEntry`/`JournalLine` (Ledger & Accounting context) + xUnit test đối chiếu `MarginBasedCalculator`; viết skill `.claude/skills/capital-pulse-architecture/SKILL.md` ép convention cho mọi lượt code sau. Chi tiết `src/README.md`. | — (code, không sửa công thức kinh tế) |

---

## CHANGELOG v0.8

**Bối cảnh — đảo ngược giữa đường, ghi lại để minh bạch quyết định:** chủ dự án ban đầu yêu cầu chuyển toàn bộ hạ tầng dữ liệu sang "hoàn toàn MongoDB và Redis, không dùng database quan hệ" (đã soạn một bản nháp theo hướng này: MongoDB thay PostgreSQL/TimescaleDB cho ledger + KPI). Ngay sau đó chủ dự án **đảo ngược quyết định**: giữ **PostgreSQL** làm CSDL quan hệ chính, **có thể kết hợp MongoDB nếu có nhu cầu cụ thể thực sự phù hợp hơn**, và bổ sung **Redis để tối ưu hiệu năng**. Bản v0.8 chốt dưới đây phản ánh đúng hướng **cuối cùng** này — bản nháp Mongo-only đã được rút lại, không còn hiệu lực.

**Những gì thực sự đổi so với v0.7.1:** không gì ở lớp CSDL transactional/time-series — **PostgreSQL 16 + TimescaleDB giữ nguyên, lý do giữ nguyên 100%** (transaction nguyên tử xuyên company, `jsonb`, partitioning — xem §1.4, lý do gốc vẫn hợp lệ). Thay đổi thật là: (1) **mở rộng vai trò Redis** từ "cache/presence/rate-limit" thành vai trò tường minh hơn cho tối ưu hiệu năng real-time (cache đọc `DashboardReadModel`, Pub/Sub fan-out ReadModel delta cho nhiều instance Gateway WebSocket, session/auth token, rate limiting) — Redis **cộng thêm vai trò**, không thay thế gì; (2) xác nhận **MongoDB không bắt buộc** nhưng được phép dùng **cục bộ, có giới hạn** cho đúng một trường hợp cụ thể đã xác định hợp lý hơn Postgres (xem bảng dưới) — **không** dùng cho ledger/kế toán hay bất kỳ dữ liệu cần ACID quan hệ.

| Mục | Nội dung | Mức độ |
| :--- | :--- | :--- |
| §1.4 (dòng Cache) | Redis 7: liệt kê rõ **Pub/Sub cho fan-out ReadModel delta tới nhiều instance Gateway WebSocket** (mới, trước đây ngụ ý qua NATS, chưa tách vai trò Redis riêng) + sorted set cho leaderboard khi cần | Mở rộng vai trò, không đổi công nghệ |
| §1.4 (dòng CSDL — transactional/time-series) | **Không đổi** — PostgreSQL 16 + TimescaleDB, lý do giữ y nguyên v0.7.1 | Xác nhận lại, không sửa |
| §1.4 (dòng Telemetry) | Ghi chú thêm: MongoDB là **phương án thay thế được phép** cho lưu trữ event telemetry thô (schema đổi theo từng loại event, không cần ACID) nếu team quan trắc thấy cần — Ledger/KPI **không** đi theo hướng này | Mới (tùy chọn hẹp, có lý do kỹ thuật) |

**Lý do kỹ thuật cho đúng một chỗ dùng MongoDB (tùy chọn, không bắt buộc):** telemetry/analytics event thô (OpenTelemetry batch từ client — "phá sản ở ngày thứ mấy", "KPI nào bị bỏ qua"...) có **shape khác nhau theo từng loại event** và **không tham gia bất biến kế toán** (không có khái niệm ∑Nợ=∑Có cho dữ liệu này) — đây là hồ sơ dữ liệu bán-cấu-trúc, ghi nhiều/đọc theo lô cho dashboard, đúng điểm mạnh của MongoDB (document tự do, không cần migration schema mỗi khi thêm loại event mới) và đúng điểm yếu nếu ép vào bảng Postgres cố định cột (sẽ phải `ALTER TABLE` hoặc dùng `jsonb` lồng — Postgres vẫn làm được qua `jsonb`, nên đây là **tùy chọn cải thiện**, không phải nhu cầu bắt buộc). Ledger (`ledger_event`/`journal_entry`/`journal_line`), Company/Contract/Player/Auth **tiếp tục dùng PostgreSQL** — đây là dữ liệu cần ACID quan hệ mạnh, khóa ngoại được DB tự ép, và `CHECK (total_debit_vnd = total_credit_vnd)` (L5, §6.4) mà MongoDB không có cơ chế tương đương chắc chắn bằng.

**Không có DEC mới cần ghi** — quyết định cuối cùng của v0.8 là **xác nhận lại** các quyết định đã chốt ở v0.1 (PostgreSQL+TimescaleDB cho ledger/KPI) và **mở rộng phạm vi áp dụng** của Redis đã có, không phải quyết định kiến trúc mới cần đánh số DEC-088/089. Nếu về sau team quan trắc thực sự triển khai MongoDB cho telemetry thô, nên ghi 1 DEC riêng vào decision log tổng (hiện `docs/phase1/` chưa có file decision log trung tâm) tại thời điểm triển khai, không ghi trước ở đây.

**Không sửa** `src/` (chưa có code DB thật ở Phase 1 hiện tại, chỉ Sim Core in-memory).

---

## 0. TÓM TẮT ĐIỀU HÀNH (EXECUTIVE SUMMARY)

Mười hai quyết định kỹ thuật được chốt. Mọi tài liệu khác của Phase 1 phải tuân theo:

| # | Quyết định | Nội dung |
| :--- | :--- | :--- |
| D-01 | **Engine/framework client** | **[SỬA v0.10, DEC-098/099, Brief #08]** **Three.js (WebGL, qua CDN/ES module) trong trang web tĩnh** — platform mục tiêu MVP là **Web** (DEC-098), không còn Unity desktop/native. Unity 6 LTS **không bị loại bỏ khỏi dự án** — giữ lại làm phương án cho giai đoạn **mobile app native sau này** (có điều kiện traction, DEC-098) nếu team quyết định build app thật thay vì PWA/wrapper web. Chi tiết đánh giá lại: §1.2b. Phương án B (web): Babylon.js. Phương án cho mobile sau: Unity 6 LTS (giữ nguyên lý do §1.2/§1.3 nếu cần crowd lớn/engine native), hoặc tiếp tục web (PWA/Capacitor wrapper) nếu không cần hiệu năng native. |
| D-02 | **Simulation Core** | Thư viện **.NET 10 class library thuần, headless, zero dependency vào UnityEngine**. Chạy **authoritative trên server Linux**; cũng chạy được trong `dotnet test` và in-process cho chế độ tập lái. |
| D-03 | **Tiền tệ** | `struct Money` bọc `long`, đơn vị **1 VNĐ**. Tuyệt đối không `float`/`double`/`decimal` trong logic kinh tế. |
| D-04 | **Thời gian** | Fixed timestep, hai nhịp: **Economy Tick** = 1 phút game (1440/ngày game) cho toàn shard; **Store Tick** = 4 lần/Economy Tick cho cửa hàng đang có người quan sát. Đồng hồ shard là nguồn duy nhất. |
| D-05 | **Sổ sách** | **Event sourcing + double-entry ledger**, phân vùng theo `company_id`. Mọi báo cáo là projection. Giao dịch xuyên company là **một transaction nguyên tử ghi bút toán cân đối ở cả hai bên**. |
| D-06 | **Determinism** | Cùng `(worldSeed, chuỗi Command đã total-order)` ⇒ cùng state hash tại mọi tick. Bắt buộc, có golden-master test bảo vệ. |
| D-07 | **Server-authoritative (DEC-010)** | **Toàn bộ logic kinh tế, ledger, hợp đồng, RNG chạy trên server.** Client không chứa Simulation Core trong build Release online. Client chỉ trình bày + dự đoán di chuyển. |
| D-08 | **Shard (DEC-011)** | **1 shard = 1 quận = 1 process giữ toàn bộ nền kinh tế quận đó trong RAM.** MVP: 24–60 CCU/shard. Không chia nhỏ hơn quận, vì nhu cầu (TAM), mặt bằng và lao động phải nằm cùng một ranh giới nhất quán. |
| D-09 | **Transport** | **gRPC (HTTP/2) cho Command + WebSocket cho ReadModel delta & event push.** Không dùng UDP: game không có yêu cầu latency kiểu FPS; tick 1 phút game = **10 giây thực** (`REAL_SECONDS_PER_TICK`, DEC-057 — sửa v0.4, cũ ghi nhầm 500 ms) là quá chậm để cần UDP. |
| D-10 | **Offline (DEC-014)** | **Background Simulation**: quán tiếp tục chạy theo SOP + ngân sách đã đặt, với **trần hiệu suất `OfflineEfficiencyCap`** và **cấm mọi quyết định mới**. Không fast-forward khi đăng nhập lại — shard chạy liên tục. |
| D-11 | **Contract Engine** | Hợp đồng là **thực thể first-class có bộ máy cưỡng chế tự động** (escrow, auto-debit, penalty trigger), đặt trong Simulation Core (không phải service ngoài) để bút toán và cưỡng chế nằm trong cùng một tick nguyên tử. |
| D-12 | **NPC Fill (DEC-013)** | Kiến trúc **AI-LOD 3 tầng**: Agent đầy đủ (chỉ trong cửa hàng đang quan sát) → Cohort theo lô (khách ngoài tầm nhìn) → Analytic (dòng khách thuần toán học). Mọi vị thế kinh tế trống đều có NPC đóng thế chạy **cùng một luật** với người chơi. |

**Năm cảnh báo lớn nhất gửi cả đội:**

1. ~~**Thời lượng chơi và nhịp thời gian shard phải chốt lại ngay.**~~ **ĐÃ CHỐT ở v0.4 (CF-01 đóng).** `docs/phase1/00d_brief_von_va_thoi_gian.md` DEC-056/057 chốt tỷ lệ thứ ba thay thế cả kịch bản gốc PHẦN 4.1 và Điều lệ đội ngũ Vòng 1: **1 ngày thực = 6 ngày game**, world clock chạy ở **1 tick = 10 giây thực** cố định, độc lập người chơi online/offline (§3.1). 6 tháng game (180 ngày) = **30 ngày thực**, không phải 36 giờ. Tốc độ 4x/8x/32x của v0.1 vẫn **không áp dụng cho chế độ online** (giữ nguyên lý do ở v0.2/v0.3) — điều đổi là tốc độ "nền" 1x giờ nhanh hơn hẳn giả định cũ, nên không cần tua thêm.
2. **Quy tắc hoa hồng App không nhất quán** trong kịch bản gốc (Lựa chọn A tính trên giá gốc, Lựa chọn B tính trên giá sau giảm). Code coi đây là tham số hợp đồng `CommissionBase`, không phải hằng số (§6.3).
3. **Mâu thuẫn số học trong kịch bản gốc**: PHẦN 4.1 ghi "1 giờ thực = 1 ngày game" và "1 tháng thực = 2.5 năm game" → thực tế 720 ngày game ≈ **1,97 năm**. Phải chốt lại (CF-02 — câu hỏi mở, chưa có mục riêng trong bản này; mô tả đầy đủ nằm ngay ở điểm này).
4. **Chi phí hạ tầng không còn bằng 0.** Chơi đơn tốn 0 đ vận hành; shared world tốn **ước tính 180–420 USD/tháng/shard** ở mức 60 CCU (§15.4). Mô hình doanh thu phải chịu được con số này trước khi mở shard thứ hai.
5. **Rủi ro kinh tế vĩ mô của server (lạm phát, tích tụ, thông đồng) là rủi ro kỹ thuật, không chỉ rủi ro thiết kế.** Nó cần công cụ quan trắc (Economy Health Dashboard) và nút điều chỉnh nóng (remote config faucet/sink) **ngay từ M3**, không để tới M6 (§11.1, module `M-44 EconomyHealthMonitor`, mốc M3 ở §13).

---

## 1. LỰA CHỌN CÔNG NGHỆ

### 1.1. Đặc tính kỹ thuật của game này (cơ sở để chọn)

Trước khi so sánh engine, cần nhìn rõ game này **là gì** về mặt kỹ thuật:

* **Nó là một ứng dụng mô phỏng dữ liệu nặng có vỏ 3D**, không phải một game hành động có vài con số. Khối lượng công việc thật nằm ở: tick kinh tế, sổ cái, hàng đợi khách, hàng trăm công thức tài chính, hàng chục bảng báo cáo.
* **UI là gameplay**. Tablet HUD với P&L, cash flow, KPI dashboard, What-If Simulator chiếm có lẽ **50–60% effort code của client**. Đây là UI dạng "ứng dụng doanh nghiệp" (bảng, biểu đồ, form nhập liệu, tooltip công thức), không phải HUD game thông thường.
* **3D ở mức stylized interior + crowd đơn giản**, không cần photoreal, không cần vật lý phức tạp, không cần hiệu ứng AAA. Phạm vi: 1 nội thất cửa hàng + 1 đoạn phố.
* **Determinism và test tự động là yêu cầu sống còn**, vì đây là game dạy kiến thức tài chính — một con số sai làm hỏng toàn bộ giá trị sản phẩm.

Kết luận sơ bộ: tiêu chí **tooling cho UI dữ liệu**, **khả năng tách logic ra khỏi engine để unit test**, và **nhân sự** nặng hơn tiêu chí **chất lượng render**.

### 1.2. Bảng so sánh Unity vs Unreal

Thang điểm 1–5 (5 = tốt nhất). Cột "Trọng số" phản ánh §1.1.

| # | Tiêu chí | Trọng số | Unity 6 LTS | Unreal Engine 5 | Diễn giải |
| :--- | :--- | :---: | :---: | :---: | :--- |
| C1 | **Mô phỏng dữ liệu nặng (deterministic sim)** | 5 | **5** | 3 | Unity: viết Sim Core bằng C# thuần trong `.csproj` riêng, `dotnet test` chạy không cần engine. Unreal: logic gắn với `UObject`/Blueprint, muốn headless test phải dựng automation trong editor hoặc viết C++ thuần tách rời rồi bind — tốn nhiều hạ tầng hơn. |
| C2 | **UI phức tạp (bảng, biểu đồ, form)** | 5 | **4** | 2 | Unity UI Toolkit (UXML/USS) là mô hình DOM/CSS — rất phù hợp UI dạng ứng dụng, data binding tốt, có thể tái dùng kỹ năng frontend. UMG của Unreal mạnh về HUD/art-driven nhưng dựng datagrid 20 cột, pivot, biểu đồ tài chính rất khổ; Slate C++ thì đắt người. |
| C3 | **Crowd / nhiều NPC** | 3 | 4 | **5** | Unreal có MassEntity + Niagara crowd, Chaos, sẵn sàng cho hàng nghìn agent. Unity cần DOTS/ECS hoặc tự viết. Nhưng nhu cầu thật của ta chỉ **150–400 agent** → cả hai đều thừa sức. Trọng số thấp. |
| C4 | **Tooling & iteration speed** | 4 | **5** | 3 | Unity: hot reload C#, domain reload nhanh, build nhỏ, editor tooling tự viết dễ (cần rất nhiều editor tool cho data kinh tế: menu, nhà cung cấp, kịch bản). Unreal: compile C++ chậm, Blueprint nhanh nhưng khó test và khó code-review. |
| C5 | **Nhân sự tại Việt Nam** | 5 | **5** | 3 | Thị trường VN: lập trình viên Unity/C# dồi dào, mức lương hợp lý, nhiều studio mobile/sim. Unreal gameplay programmer C++ hiếm và đắt hơn đáng kể; rủi ro tuyển dụng và bus-factor cao. |
| C6 | **Cloud gaming** | 3 | 4 | **5** | Unreal có Pixel Streaming sẵn (đã tích hợp, có sample). Unity cần giải pháp ngoài (CloudXR, Furioos, hoặc hạ tầng GeForce NOW/Shadow). Cả hai đều khả thi; Unreal lợi hơn nếu ta tự host streaming. |
| C7 | **Chi phí license** | 4 | **4** | 4 | Unity 6: Personal miễn phí dưới ngưỡng doanh thu, Pro theo seat/năm — chi phí **dự đoán được**, không ăn theo doanh thu. Unreal: miễn phí tới 1 triệu USD doanh thu, sau đó **5% royalty gross** — rẻ khi nhỏ, đắt khi thành công. Với game dự kiến doanh thu trung bình, Unity rẻ hơn ở dài hạn; nếu dự án không bao giờ vượt 1 triệu USD thì Unreal rẻ hơn. |
| C8 | **Chất lượng render out-of-box** | 2 | 3 | **5** | Lumen/Nanite cho chất lượng cao miễn phí công sức. Nhưng ta làm stylized, và Nanite/Lumen đẩy cấu hình tối thiểu lên cao — **xung đột với mục tiêu min spec GTX 1060**. |
| C9 | **Hệ sinh thái thư viện phi-game** | 4 | **5** | 2 | Sim Core cần: thư viện toán, serialization (MessagePack), test (xUnit/FsCheck), CSV/JSON. Toàn bộ NuGet .NET dùng được với Unity/C#. Unreal C++ phải tự port hoặc tự viết. |
| C10 | **Server authoritative (bắt buộc từ M0 — DEC-010)** | **5** | **5** | 2 | Sim Core là .NET 10 library ⇒ host trực tiếp trong worker service Linux container, **~80 MB RAM baseline, khởi động < 2 giây, không cần GPU**. Unreal dedicated server mang theo cả engine runtime: ~1,5–3 GB RAM/instance, cần driver đồ họa ngay cả ở chế độ null RHI, và logic không tái dùng được cho API/web. Với 1 shard = 1 pod và mục tiêu 180–420 USD/tháng/shard, chênh lệch này là **quyết định về giá vốn hạ tầng**, không chỉ về kỹ thuật. |
| | **Điểm có trọng số** | | **Unity ≈ 4.55** | **Unreal ≈ 3.24** | |

### 1.3. Khuyến nghị dứt khoát

> **CHỌN UNITY 6 LTS + URP, C#, với Simulation Core là .NET 10 class library tách rời hoàn toàn.**

Lý do quyết định, xếp theo mức độ ràng buộc:

1. **C10 + C1 là điểm chết của Unreal cho dự án này.** Sau DEC-010, giá trị kiến trúc lớn nhất của ta là "một Simulation Core duy nhất, test được, **chạy authoritative trên server Linux không GPU**". Với C#/.NET, đó là chuyện mặc định — cùng một DLL chạy trong `dotnet test`, trong SimHost và trong chế độ tập lái. Với Unreal, đó là một dự án hạ tầng riêng kèm giá vốn RAM gấp ~20 lần mỗi shard.
2. **C2**: khối lượng UI dữ liệu khổng lồ. Chọn Unreal là tự nguyện trả thêm 30–40% effort cho tầng UI mà không nhận lại giá trị gameplay nào.
3. **C5**: dự án dài hạn ở Việt Nam, phải tuyển và thay người được.
4. **C8 không quan trọng với ta**, và Lumen/Nanite còn phá vỡ performance budget min spec (§8).

**Đánh đổi phải chấp nhận khi chọn Unity:**

* Crowd lớn (Phase 2+, phố đông người) phải tự tối ưu: GPU instancing + animation texture baking, hoặc nâng lên Unity Entities nếu cần. Đã có kế hoạch (§8.4).
* Cloud gaming phải dựa vào nhà cung cấp bên thứ ba thay vì Pixel Streaming tự host. Chấp nhận ở Phase 1.
* Nhìn "kém sang" hơn Unreal nếu không đầu tư art direction. Đây là vấn đề của Designer 3D, không phải engine.

**PHƯƠNG ÁN B (Unreal Engine 5) — kích hoạt khi nào:**

| Trigger | Hành động |
| :--- | :--- |
| Publisher/nhà đầu tư yêu cầu hợp đồng về chất lượng hình ảnh photoreal | Chuyển Presentation sang UE5, **giữ nguyên Simulation Core**. |
| Phase 2 cần crowd > 2000 agent hiển thị đồng thời ngoài phố | Đánh giá lại: ưu tiên thử Unity Entities trước, UE5 là bước sau. |
| Cần tự host Pixel Streaming làm kênh phân phối chính | Cân nhắc UE5 cho client, hoặc dùng Unity + nhà cung cấp streaming. |

**Chi phí chuyển đổi nếu phải đổi:** vì Sim Core là .NET library thuần, chuyển sang UE5 nghĩa là viết lại Presentation + bridge (ước tính 35–45% codebase client) nhưng **0% logic kinh tế**. Đây chính là lý do kiến trúc tách lớp ở §2 không phải trang trí — nó là hợp đồng bảo hiểm cho quyết định D-01.

**[GHI CHÚ v0.10, DEC-099]** §1.1–§1.3 ở trên so sánh Unity vs Unreal — hai **engine native** cần cài đặt (Editor + build target desktop/console). Phân tích đó **vẫn đúng và được giữ lại nguyên văn**, nhưng không còn là câu trả lời trực tiếp cho D-01 ở MVP: từ Brief #08, platform mục tiêu MVP là **Web** (DEC-098), một lớp ràng buộc mà cả Unity và Unreal đều không tối ưu cho nó theo đúng nghĩa "mở trình duyệt là chơi được, không cài đặt gì". §1.3b dưới đây đánh giá lại D-01 cho đúng ràng buộc MVP hiện tại; §1.1–§1.3 **vẫn còn giá trị** làm căn cứ nếu/khi dự án bước vào giai đoạn mobile app native (DEC-098 điểm "mobile sau, có điều kiện") và cần quyết định giữa web-wrapper (Capacitor/PWA) với engine native.

### 1.3b. Đánh giá lại D-01 cho Web Client (Brief #08, DEC-099)

**Ràng buộc mới, xếp theo mức độ nặng (khác hẳn §1.1, vì đối tượng so sánh đổi từ "engine game" sang "cách dựng cảnh 3D trong browser"):**

1. **Dev-loop khi máy phát triển hiện tại KHÔNG có Unity Editor/Hub cài sẵn.** Đây là ràng buộc **thực tế, tức thời**, không phải tiêu chí lý thuyết — bất kỳ phương án nào cần Unity Editor để code/build/test sẽ **không chạy được ngay bây giờ** trên máy này, bất kể điểm kỹ thuật cao đến đâu ở các tiêu chí khác.
2. Tải nhanh/không cần cài đặt phía người chơi (đúng tinh thần "web trước" của DEC-098: mở trình duyệt là chơi được).
3. Kích thước build (băng thông, đặc biệt quan trọng cho thị trường mobile browser VN — kết nối di động không phải lúc nào cũng 4G/5G ổn định).
4. Hiệu năng mobile browser (vì DEC-098 đặt "desktop + mobile browser" làm phạm vi MVP, không chỉ desktop).
5. Dễ tuyển dụng tại VN (kế thừa đúng tinh thần tiêu chí C5 ở §1.2).
6. Chi phí (license/runtime).

**Bảng so sánh (thang điểm 1–5, 5 = tốt nhất):**

| # | Tiêu chí | Trọng số | Unity WebGL export | Three.js (CDN) | Babylon.js (CDN) | Diễn giải |
| :--- | :--- | :---: | :---: | :---: | :---: | :--- |
| W1 | **Dev-loop khi KHÔNG có Unity Editor trên máy** | **5** | **1** | **5** | **5** | Unity WebGL **bắt buộc** có Unity Editor cài sẵn để mở project/build target WebGL — không có đường nào code/build/test Unity mà không có Editor. Three.js/Babylon.js chỉ cần `<script>` tag + text editor, chạy ngay trên máy hiện tại. Đây là tiêu chí **loại trực tiếp** Unity WebGL ở vòng này, không phải điểm trừ nhẹ. |
| W2 | **Tải nhanh/không cài đặt phía người chơi** | 5 | 2 | **5** | **5** | Unity WebGL build thường 20–50+ MB (runtime engine + IL2CPP/Mono + asset), tải chậm lần đầu, cần `SharedArrayBuffer`/COOP-COEP header (một số host tĩnh đơn giản không hỗ trợ sẵn). Three.js/Babylon.js core ~150–600 KB qua CDN (có cache trình duyệt toàn cầu vì rất nhiều site dùng), scene của ta thêm vài chục KB code riêng. |
| W3 | **Kích thước build** | 4 | 2 | **5** | 4 | Giống W2 — Unity WebGL đóng gói cả runtime/GC/physics dù ta không dùng hết. Babylon.js core nhích lớn hơn Three.js một chút (nhiều module tích hợp sẵn: physics, GUI, loaders). |
| W4 | **Hiệu năng mobile browser (sau này)** | 4 | 3 | 4 | **4** | Cả Three.js và Babylon.js đều dùng WebGL/WebGPU thuần, hiệu năng mobile tốt cho scene stylized đơn giản của ta (§1.1: "1 nội thất + 1 đoạn phố", không AAA). Unity WebGL chạy qua lớp giả lập (Emscripten/IL2CPP→WASM) thường nặng hơn trên mobile browser so với code WebGL viết trực tiếp. |
| W5 | **Dễ tuyển dụng tại VN** | 4 | 3 | **5** | 3 | Three.js là framework 3D web phổ biến nhất toàn cầu và tại VN (nhiều tài liệu/cộng đồng tiếng Việt, nhiều dev frontend đã quen), dễ tuyển/thay người hơn Babylon.js (ít phổ biến hơn ở VN) hoặc Unity WebGL (dev Unity ở VN quen desktop/mobile build hơn WebGL export, vốn là một nhánh nhỏ, kém phổ biến hơn trong kỹ năng Unity). |
| W6 | **Chi phí** | 3 | 3 | **5** | **5** | Three.js/Babylon.js mã nguồn mở MIT, miễn phí hoàn toàn. Unity theo license Unity 6 (Personal/Pro theo ngưỡng doanh thu, §1.2 C7) — không đổi vì đây vẫn là cùng 1 license Unity, chỉ đổi build target. |
| W7 | **Đường đi hợp lý sang mobile sau (DEC-098)** | 3 | **4** | 3 | 3 | Nếu mobile sau là **native app thật** (hiệu năng cao nhất), Unity có đường rõ nhất (build lại cùng project sang Android/iOS, không cần viết lại Presentation). Three.js/Babylon.js đi mobile qua PWA (cài "Add to Home Screen", không cần store) hoặc wrapper (Capacitor/Cordova) — khả thi, không cần viết lại logic JS, nhưng không đạt hiệu năng/tính năng native 100% bằng Unity. Vì DEC-098 ghi rõ "có điều kiện traction" (chưa chắc xảy ra), ưu tiên W1–W6 (ràng buộc NGAY) hơn W7 (ràng buộc CÓ THỂ, sau này). |
| | **Điểm có trọng số** | | **Unity WebGL ≈ 2.43** | **Three.js ≈ 4.61** | **Babylon.js ≈ 4.32** | |

**Khuyến nghị dứt khoát (DEC-102):**

> **CHỌN Three.js (qua CDN, ES module/importmap, WebGL), KHÔNG dùng npm/build tooling, cho `CapitalPulse.Web`.**

Lý do, xếp theo mức ràng buộc:

1. **W1 loại Unity WebGL ngay lập tức, không cần đi hết bảng.** Ràng buộc "máy hiện tại không có Unity Editor" là ràng buộc *thực tế* của ngay bây giờ, không phải một kịch bản giả định — một phương án không chạy được thì mọi điểm mạnh khác (W7, crowd, tooling editor...) đều vô nghĩa ở vòng này.
2. **Three.js vs Babylon.js là lựa chọn gần hòa về năng lực kỹ thuật** (cả hai đủ cho "vài khối hình đại diện", W3/W4 sít sao) — quyết định nghiêng về **W5 (tuyển dụng VN)**: Three.js phổ biến hơn, nhiều tài liệu/cộng đồng tiếng Việt hơn, dễ tuyển/thay người hơn về dài hạn.
3. **Không npm/build tooling** (CDN + `<script type="importmap">`) là lựa chọn CHỦ Ý cho bản tối thiểu này — giữ đúng tinh thần "chạy thật, đơn giản, không cần cài Node/webpack/vite" của nhiệm vụ bàn giao. Nếu dự án lớn lên (nhiều scene, nhiều asset, cần bundling/tree-shaking), **Phương án B** là chuyển sang Vite + npm package `three` khi có nhu cầu cụ thể — không phải ngay bây giờ.

**PHƯƠNG ÁN B (Babylon.js) — kích hoạt khi nào:**

| Trigger | Hành động |
| :--- | :--- |
| Cần GUI 2D/3D tích hợp sẵn phức tạp hơn (Babylon GUI), hoặc physics engine tích hợp sẵn (Havok qua Babylon) | Cân nhắc Babylon.js — tích hợp sẵn nhiều hơn Three.js, đổi lại bundle lớn hơn một chút |
| Cần WebXR (VR/AR) sâu, Babylon.js có API WebXR trưởng thành hơn | Cân nhắc Babylon.js |

**PHƯƠNG ÁN B (mobile sau, DEC-098) — kích hoạt khi nào:** nếu traction đủ lớn để đầu tư mobile native thật (hiệu năng/tính năng vượt quá khả năng PWA), đánh giá lại Unity 6 LTS theo đúng §1.1–§1.3 (giữ nguyên giá trị) — lúc đó mới cần Unity Editor thật, và đó là thời điểm hợp lý để cài đặt nó, không phải bây giờ. **Chi phí chuyển đổi:** vì Simulation Core không đổi (DEC-100) và Gateway là HTTP REST chuẩn, client Unity mobile (nếu chọn) chỉ cần viết lại Presentation gọi cùng Gateway — **0% logic kinh tế viết lại**, giống đúng tinh thần "hợp đồng bảo hiểm kiến trúc" đã nêu ở §1.3.

### 1.4. Stack đầy đủ

| Lớp | Lựa chọn | Lý do / Ghi chú |
| :--- | :--- | :--- |
| **Engine / Client (MVP, DEC-098/099/102)** | **Three.js (WebGL)** qua CDN (`<script type="importmap">`, ES module), KHÔNG npm/build tooling; HTML/CSS/JS tĩnh (`CapitalPulse.Web`) | Web trước — mở trình duyệt là chơi được, không cài đặt. Chi tiết đánh giá: §1.3b. **[GIỮ LẠI, không xóa]** Unity 6 LTS, URP, C# (`langversion` 12) — phương án cho **mobile app native giai đoạn sau** (DEC-098, có điều kiện traction), xem §1.2/§1.3. HDRP vẫn bị loại nếu dùng Unity, vì vượt performance budget. |
| **UI (web client MVP)** | HTML form thuần + CSS thủ công (không framework) cho form nhập liệu; Three.js scene cho cảnh 3D | Bản tối thiểu, chủ ý giữ đơn giản (xem `src/CapitalPulse.Web/README.md`). Nếu Unity mobile được kích hoạt sau này: Unity UI Toolkit (UXML+USS) cho Tablet HUD, uGUI cho world-space — giữ nguyên khuyến nghị cũ. |
| **Simulation Core** | .NET 10 class library (`CapitalPulse.Sim`), `<Nullable>enable</Nullable>`, không reference `UnityEngine` | Được Unity tham chiếu qua Assembly Definition + asmdef constraint chặn ngược. |
| **Serialization** | MessagePack-CSharp (save game, snapshot) + System.Text.Json (config, export debug) | MessagePack cho nhỏ/nhanh/deterministic; JSON cho con người đọc. |
| **Dữ liệu cấu hình game** | Nguồn: file **CSV/JSON** trong repo (menu, nhà cung cấp, nhân khẩu học, kịch bản EventDirector). Unity ScriptableObject chỉ là **wrapper import**, không phải nguồn sự thật | Để BA/Chuyên gia Kinh tế sửa số liệu không cần mở Unity, và để Sim Core test được không cần Unity. |
| **Gateway / API** | **ASP.NET Core** (Minimal API) trên Linux container: auth, session, command ingress, read-model egress, rate limit, remote config. **[SỬA v0.10, DEC-101]** Ưu tiên lại giao thức cho web-first: **HTTP REST là chính** ở bản tối thiểu (`CapitalPulse.Gateway`, .NET 10, đã code thật — xem `src/CapitalPulse.Gateway`); **WebSocket** (ReadModel delta/event push, §7) vẫn là kế hoạch cho bản đầy đủ nhiều người chơi; **gRPC/gRPC-Web hoãn** tới khi có nhu cầu cụ thể (browser hỗ trợ HTTP/WebSocket tốt hơn gRPC thuần, DEC-101) | Một lớp mỏng, stateless, scale ngang. Không chứa logic kinh tế — CORS mở cho localhost vì web client chạy từ origin khác (file tĩnh/dev server). |
| **Simulation Server (SimHost)** | **.NET 10 worker service, stateful, 1 process = 1 shard**, chạy chính `CapitalPulse.Sim`; single-threaded tick loop + thread I/O riêng | Stateful có chủ ý: toàn bộ nền kinh tế quận nằm trong RAM, tick không chạm DB. DB chỉ nhận write-behind. Xem §8.3. |
| **Orchestration shard** | Kubernetes **StatefulSet** + headless service; mỗi pod = 1 shard, có PVC cho write-ahead log; router map `districtId → pod` | Chọn StatefulSet thay vì Orleans: shard của ta **thô và ít** (1–10 shard), không cần virtual actor; đơn giản hơn và dễ debug hơn. Phương án B nếu vượt 50 shard: Orleans. |
| **CSDL — transactional** | **PostgreSQL 16** | Ledger event store (append-only, partition theo `company_id` + tháng game), company, contract, player, auth. Chọn Postgres vì `jsonb`, partitioning, `BIGINT`, và **transaction nguyên tử xuyên company** (§13.2). **[Xác nhận lại v0.8]** Chủ dự án đã cân nhắc chuyển hoàn toàn sang MongoDB rồi đảo ngược quyết định (xem CHANGELOG v0.8) — giữ nguyên Postgres cho toàn bộ ledger/kế toán vì cần ACID quan hệ mạnh + khóa ngoại DB tự ép, MongoDB không có cơ chế tương đương chắc chắn bằng cho dữ liệu này. |
| **CSDL — time-series KPI** | **TimescaleDB** (extension của Postgres) | `KpiSnapshot` + `EconomyHealthMetric` là time-series thuần; hypertable + continuous aggregate. Giảm số công nghệ phải vận hành. Giữ nguyên ở v0.8 (xem CHANGELOG v0.8). |
| **Cache** | **Redis 7** | **[Mở rộng v0.8]** Read-model cache (`DashboardReadModel`, sổ sách công khai due diligence), session/auth token, **Pub/Sub cho fan-out ReadModel delta tới nhiều instance Gateway WebSocket** (tối ưu real-time, mới ghi rõ ở v0.8), rate-limit counter (token bucket), idempotency key cache, presence/session→shard routing, sorted set cho leaderboard/bảng xếp hạng khi cần. Vai trò cộng thêm, không thay thế Postgres/Timescale. |
| **Message bus** | **NATS JetStream** | Event xuyên service: `ContractSigned`, `CompanyDefaulted`, `AuctionOpened`, telemetry, anti-cheat signal. Chọn NATS vì nhẹ, at-least-once + dedupe theo message id, vận hành đơn giản hơn Kafka ở quy mô này. |
| **Write-ahead log shard** | File append-only trên PVC + upload S3 mỗi 5 phút | Nguồn hồi phục khi pod chết: snapshot gần nhất + WAL command. Xem §9.6. |
| **Object storage** | S3-compatible (MinIO self-host hoặc Cloudflare R2) | Snapshot shard, replay bundle, CSV dump cho Tester, bản build. |
| **Save game** | **Không có save local trong chế độ online** — state là của shard. File `.cpsave` chỉ dùng cho **chế độ tập lái offline** và cho **replay bundle** của QA | Đây là thay đổi lớn so với v0.1: xoá hẳn một mặt tấn công (sửa file save). Chi tiết §5.5. |
| **Secrets / config** | Kubernetes Secret + remote config service (feature flag, faucet/sink tuning, có audit log) | Cân bằng kinh tế phải đổi được **không cần redeploy** — xem §15.5. |
| **CI/CD** | **GitHub Actions**: 3 pipeline — `pr-fast` (build Sim Core + unit test + property test, < 5 phút), `nightly` (Unity build Windows + golden-master replay + soak 6 tháng game), `release` (build + sign + upload Steam/itch channel) | Unity build agent: self-hosted Windows runner (license + cache Library/). |
| **Quản lý asset lớn** | Git LFS cho model/texture/audio; Unity Accelerator cache cục bộ | Bắt buộc từ ngày 1, không để repo phình. |
| **Static analysis / chất lượng** | Roslyn analyzers + custom analyzer **"no float in Sim.Economics"** + **"no DateTime.Now in Sim"**; StyleCop; `dotnet format` ở pre-commit | Hai custom analyzer này là biện pháp kỹ thuật bảo vệ D-03 và D-06. Không dựa vào ý thức con người. |
| **Telemetry** | Client gửi batch event → **OpenTelemetry** → ClickHouse (analytics) hoặc Postgres/Timescale ở Phase 1; dashboard Grafana | Event cần cho tuning: phá sản ở ngày thứ mấy, KPI nào bị bỏ qua, chỗ nào người chơi dừng chơi. **[Ghi chú v0.8]** MongoDB là phương án thay thế **được phép, không bắt buộc** cho riêng event telemetry thô nếu team quan trắc thấy cần (schema đổi theo loại event, không cần ACID) — xem CHANGELOG v0.8; không áp dụng cho Ledger/KPI. |
| **Crash & error** | Sentry (Unity SDK) | Kèm `worldSeed` + `tickIndex` + state hash trong mỗi crash report để reproduce. |
| **Quản lý việc** | Jira/Linear; mỗi module M-xx là 1 Epic | Module breakdown §4 map 1:1 sang Epic. |

---

## 2. KIẾN TRÚC TỔNG THỂ

### 2.1. Sơ đồ nhiều lớp

```mermaid
flowchart TB
    subgraph P["PRESENTATION LAYER — phu thuoc Unity"]
        direction LR
        P1["World3D Renderer<br/>store interior, street, props"]
        P2["Agent View<br/>customer/staff visual, animation"]
        P3["Camera Rig<br/>FirstPerson / Isometric"]
        P4["Tablet HUD — UI Toolkit<br/>P&L, CashFlow, KPI, What-If"]
        P5["Layout Editor View<br/>grid placement, snapping"]
        P6["Audio / VFX / Feedback"]
    end

    subgraph GA["GAME APPLICATION LAYER — phu thuoc Unity, khong chua logic kinh te"]
        direction LR
        GA1["Input Mapper<br/>click/key -> Command"]
        GA2["Command Dispatcher<br/>validate shape, enqueue"]
        GA3["View Binder<br/>ReadModel -> UI widget"]
        GA4["Scene / Flow Manager<br/>menu, setup wizard, pause"]
        GA5["Presentation Interpolator<br/>tick state -> smooth frame"]
        GA6["Localization & Formatting<br/>Money -> '1.234.000 d'"]
    end

    subgraph SC["SIMULATION CORE — .NET 10 thuan, headless, deterministic"]
        direction TB
        SC0["Kernel: TickScheduler + CommandQueue + EventBus + SystemPipeline"]
        SC1["World State — struct-of-arrays, serializable"]
        SC2["Systems M-03..M-26 — thu tu co dinh"]
        SC3["Ledger — double-entry, event-sourced"]
        SC4["Projections / ReadModel Builder"]
        SC5["Deterministic Services: RngStreams, Money math, StableSort"]
    end

    subgraph PE["PERSISTENCE LAYER"]
        direction LR
        PE1["SaveGame Writer/Reader<br/>.cpsave MessagePack"]
        PE2["Snapshot Store<br/>ring buffer in-memory + disk"]
        PE3["Command Journal<br/>cho replay/golden-master"]
        PE4["Static Config Loader<br/>CSV/JSON -> immutable tables"]
        PE5["Telemetry Buffer -> upload"]
    end

    subgraph NW["NETWORK LAYER — HOAT DONG TU M0 (DEC-010)"]
        direction LR
        NW2["Command Gateway<br/>gRPC + auth + rate limit<br/>+ anti-cheat validate"]
        NW3["ReadModel Push<br/>WebSocket delta<br/>+ scope filter theo quyen"]
        NW1["SimHost authoritative<br/>1 process = 1 shard = 1 quan<br/>chay chinh CapitalPulse.Sim"]
        NW4["Contract Engine + Market Clearing<br/>TAM, mat bang, lao dong, von"]
        NW5["Ledger Store Postgres<br/>+ Timescale KPI + Redis cache + NATS bus"]
    end

    P1 --> GA5
    P4 --> GA3
    P5 --> GA1
    P2 --> GA5
    P3 --> GA4
    P6 --> GA5

    GA1 --> GA2
    GA2 -->|"Command DTO<br/>qua gRPC"| NW2
    NW3 -->|"ReadModel delta<br/>immutable, read-only"| GA3
    NW3 -->|"DomainEvent stream"| GA5
    NW3 -->|"DomainEvent stream"| GA3
    GA2 -.->|"CHI o che do tap lai<br/>(offline, NPC dong the)"| SC0

    SC0 --> SC2
    SC2 --> SC1
    SC2 --> SC3
    SC3 --> SC4
    SC1 --> SC4
    SC2 --> SC5
    SC3 --> SC5

    SC1 <--> PE1
    SC1 --> PE2
    GA2 --> PE3
    PE4 --> SC1
    SC0 --> PE5

    PE3 -.->|"replay"| SC0

    NW2 -->|"total-order queue"| NW1
    NW1 -->|"chay SC0 authoritative"| SC0
    NW1 --> NW3
    NW1 --> NW4
    NW1 --> NW5
    NW4 --> NW1

    classDef unity fill:#2b4c7e,stroke:#1b2f4e,color:#fff
    classDef core fill:#1f6f54,stroke:#124634,color:#fff
    classDef persist fill:#7a4a1f,stroke:#4a2c12,color:#fff
    classDef net fill:#5c3a6e,stroke:#38234a,color:#fff
    class P1,P2,P3,P4,P5,P6,GA1,GA2,GA3,GA4,GA5,GA6 unity
    class SC0,SC1,SC2,SC3,SC4,SC5 core
    class PE1,PE2,PE3,PE4,PE5 persist
    class NW1,NW2,NW3,NW4,NW5 net
```

**[Bổ sung v0.9, DEC-091 — ánh xạ sang 4 lớp Clean Architecture, chi tiết §19.1]** Sơ đồ trên dùng 5 khối (P/GA/SC/PE/NW) vì lý do lịch sử (tách theo "ai phụ thuộc Unity"). Kể từ v0.9, quy ước code bắt buộc là **4 lớp Clean Architecture**, ánh xạ 1-1 như sau — không đổi sơ đồ/code đã có, chỉ hình thức hóa tên gọi để Dependency Rule rõ ràng hơn khi review:

| Khối ở sơ đồ trên | Lớp Clean Architecture (DEC-091) | Ghi chú |
| :--- | :--- | :--- |
| `SC1`/`SC3` (WorldState thuần, JournalEntry/JournalLine) | **Domain** | Entity/VO/Aggregate, zero dependency ra ngoài. |
| `SC0`/`SC2`/`SC4` (Kernel, Systems orchestrator, Projection builder) | **Application** | Use-case/orchestrator, gọi Domain + port/interface (`ILedger`, `IDeliveryPlatformAdapter`...), không tự chứa business rule. |
| `PE1..PE5`, `NW5` (SaveGame, Postgres/Timescale/Redis/NATS), `NW4` (Contract Engine adapter ra ngoài), các adapter cụ thể | **Infrastructure** | Implementation cụ thể của port do Application định nghĩa. |
| `P1..P6`, `GA1..GA6`, `NW2`/`NW3` (Gateway/WebSocket) | **Presentation** | Unity client + ASP.NET Gateway — lớp ngoài cùng, phụ thuộc Application, không chứa business rule (R5, §2.3). |

Dependency Rule (DEC-091): **Infrastructure/Presentation → Application → Domain**; Domain không `using`/reference bất kỳ namespace nào của 3 lớp còn lại. Xem §19.1 cho namespace convention cụ thể.

### 2.2. Luồng dữ liệu một chiều (bắt buộc)

```mermaid
sequenceDiagram
    participant U as Nguoi choi
    participant UI as Client: Presentation + GameApp
    participant GW as Gateway (gRPC)
    participant Q as Shard CommandQueue
    participant K as SimHost TickScheduler
    participant S as Systems
    participant L as Ledger
    participant R as ReadModel Builder

    U->>UI: Keo thanh gia ca phe len 55.000 d
    UI->>UI: Validate HINH THUC: so nguyen, trong [min,max]
    UI->>UI: Optimistic UI: hien gia moi mo nhat + spinner
    UI->>GW: SetItemPrice{itemId, 55000, clientSeq, idempotencyKey}
    GW->>GW: Auth, rate limit, kiem tra quyen so huu company
    GW->>Q: Enqueue (serverRecvTick, gatewaySeq)
    Note over Q: Command KHONG thuc thi ngay.<br/>Doi bien gioi Economy Tick tiep theo.<br/>Total-order hoa command cua MOI nguoi choi.
    K->>Q: Drain, sap xep on dinh theo (tick, playerId, gatewaySeq)
    K->>S: Chay pipeline systems theo thu tu co dinh
    S->>L: PostJournalEntry cho moi giao dich
    L-->>S: EntryId (bat bien)
    S->>K: Phat DomainEvent
    K->>R: Rebuild/patch ReadModel theo tung nguoi choi (scope filter)
    R-->>GW: ReadModel delta
    GW-->>UI: WebSocket push (chi phan nguoi choi duoc xem)
    K-->>GW: DomainEvent stream
    GW-->>UI: Event cho VFX, am thanh, toast
    UI-->>U: Xac nhan gia moi + CM du kien + canh bao "gia vuot nguong khu vuc"
    Note over UI: Neu server REJECT: rollback optimistic UI,<br/>hien ly do tu RejectReason.
```

### 2.3. Nguyên tắc tách lớp

**R1 — Simulation Core không được tham chiếu engine.** Enforce bằng `.asmdef`: assembly `CapitalPulse.Sim` không có `UnityEngine` trong references, và một Roslyn analyzer chặn `using UnityEngine`. Lý do, theo thứ tự quan trọng:

1. **Test được.** `dotnet test` chạy 259.200 tick (6 tháng game) trong vài chục giây, trên CI runner Linux, không cần license Unity, không cần GPU. Nếu logic kinh tế nằm trong `MonoBehaviour`, mỗi test cần dựng scene, chạy Unity Test Runner, tốn 10–50× thời gian và không thể chạy trên mọi PR.
2. **Determinism được.** `UnityEngine.Random`, `Time.deltaTime`, `Physics`, thứ tự `Update()` giữa các GameObject — tất cả đều là nguồn phi-determinism hoặc phụ thuộc platform. Loại bỏ engine là loại bỏ nguyên nhân gốc.
3. **Phase 3 được.** Server authoritative chạy đúng cùng DLL. Không có nguy cơ "client tính ra 32.000 mà server tính ra 31.999".
4. **Phương án B được.** Nếu phải đổi engine (§1.3), tài sản giá trị nhất của dự án không bị ảnh hưởng.

**R2 — Presentation chỉ đọc ReadModel, không bao giờ tự tính kinh tế.** UI không được chứa biểu thức như `price - cost` để hiện Contribution Margin. Nó đọc `MenuItemReadModel.ContributionMargin` mà Core đã tính. Nếu UI tự tính, ta có hai nguồn sự thật và chắc chắn sẽ lệch. UI chỉ được làm hai việc với số: **định dạng** (`1234000` → `"1.234.000 đ"`) và **vẽ** (bar chart từ mảng số có sẵn).

**R3 — Mọi input người chơi là Command bất biến, có thứ tự.** Không có đường nào từ UI gọi trực tiếp vào state. Command được ghi vào Command Journal → đó là cơ sở của replay, của bug report, và của anti-cheat Phase 3.

**R4 — Mọi thay đổi tiền tệ đi qua Ledger.** Không có `cash += x` ở bất kỳ đâu ngoài `LedgerSystem`. Số dư tiền mặt là projection của ledger, không phải biến độc lập.

**R5 — Game Application là lớp dịch thuật mỏng.** Nó được phép biết về Unity và biết về Core, nhưng không được chứa luật chơi. Validate ở lớp này chỉ là validate **hình thức** (số nguyên? trong khoảng? field có null?), còn validate **nghiệp vụ** ("có đủ tiền không?", "hợp đồng cho phép không?") thuộc Core.

**R6 — Presentation được phép "nói dối" trong một tick để trông mượt.** Interpolator nội suy vị trí khách giữa hai tick (0.5 giây là quá lâu để giật cục). Nhưng mọi con số tiền và KPI phải là giá trị chính xác từ ReadModel, không nội suy, không animate counting-up trên giá trị tính toán — chỉ animate hiển thị.

**R7 — Server là nguồn sự thật duy nhất; client không có quyền quyết định gì có hệ quả kinh tế.** Phân chia dứt khoát:

| Chạy trên SERVER (authoritative) | Client được phép làm |
| :--- | :--- |
| Toàn bộ 45 system kinh tế, ledger, hợp đồng | Render 3D, UI, âm thanh, VFX |
| Mọi RNG (12 stream) | Nội suy vị trí khách/nhân viên giữa 2 Store Tick |
| Đồng hồ game (tick, giờ, ngày) | Dự đoán di chuyển **nhân vật của chính mình** (client-side prediction, server reconcile) |
| Giá, nhu cầu, phân bổ TAM, chọn quán của khách | Animation, lip-sync, particle, camera |
| Tồn kho, công nợ, lương, lãi vay | Dự đoán hiển thị lạc quan (optimistic UI) cho command vừa gửi, **có rollback** |
| Hợp đồng, escrow, cưỡng chế, chuyển tiền/cổ phần | Lọc/sắp xếp/định dạng dữ liệu đã nhận để hiển thị |
| Uy tín, review, điểm vệ sinh | Gợi ý UI cục bộ không ảnh hưởng state (ví dụ highlight ô layout hợp lệ) |
| Tính mọi KPI, dựng mọi báo cáo | — |

Hệ quả thực tế: **không có đường nào để client "nói" một con số tiền.** Client chỉ gửi ý định (`SetItemPrice`, `SignContract`), server tính hệ quả. Đây là nền tảng của toàn bộ §14 (chống gian lận) — anti-cheat không phải một lớp bổ sung, nó là hệ quả của R7.

**R8 — ReadModel được lọc theo quyền xem (scope filter) ở phía server, không ở client.** Người chơi A không bao giờ nhận được byte dữ liệu nào về P&L của người chơi B, **trừ khi** B đã cấp quyền qua hợp đồng (ví dụ điều khoản thông tin cho cổ đông) hoặc trừ khi đó là `PublicAuditedReportRM` mà B chủ động công khai. Gửi rồi ẩn ở UI là một lỗ hổng, không phải một cách triển khai.

**R9 — Mỗi command là idempotent qua `idempotencyKey` do client sinh.** Mạng mất, client retry; server phải áp dụng đúng một lần. Không có cái này, một lần retry khi ký hợp đồng góp vốn có thể bán 60% cổ phần thay vì 30%.

**R10 — Chế độ tập lái (DEC-012) dùng đúng `SimulationKernel`, chỉ khác transport và khác người điều khiển.** Nó chạy in-process trong client với toàn bộ 7 vị thế do NPC đảm nhiệm. Nó **không phải** một bản sim rút gọn — nếu nó là bản rút gọn, nó dạy sai và trở thành gánh nặng bảo trì thứ hai. Đổi lại, nó là môi trường test deterministic lý tưởng cho QA (§16).

---
## 3. THIẾT KẾ SIMULATION CORE

### 3.1. Mô hình thời gian

**[SỬA v0.4, theo `00d_brief_von_va_thoi_gian.md` DEC-056/057]** Toàn bộ bảng dưới đây thay thế hằng số nhịp thời gian cũ (suy từ "1 ngày game ≈ 12 phút thực" ở Điều lệ đội ngũ Vòng 1, **đã sai** và nay bị brief 00d hủy cùng với phát biểu PHẦN 4.1 kịch bản gốc). Hằng số nền tảng: `TICKS_PER_GAME_DAY = 1440` (**không đổi**), `REAL_SECONDS_PER_TICK = 10` (**mới**, DEC-057, thay cho giá trị ngầm định cũ 0,5 giây/tick).

| Đại lượng | Giá trị | Ghi chú |
| :--- | :--- | :--- |
| 1 tick | 1 phút game = **10 giây thực** (`REAL_SECONDS_PER_TICK = 10`, DEC-057) | Đơn vị nguyên tử. Không có sub-tick. |
| 1 ngày game | 1440 tick (`TICKS_PER_GAME_DAY`, không đổi) | `TickOfDay ∈ [0, 1439]`, 0 = 00:00. |
| 1 ngày game (world clock online) | **240 phút thực = 4 giờ thực** (1440 tick × 10 s) | ⇒ **0,1 Economy Tick/giây thực** (6 tick/phút thực), interval = **10.000 ms**. Thay cho giá trị cũ "720 giây thực (12 phút)" — **sai, đã xoá**. |
| 1 ngày thực (world clock online) | **6 ngày game** (DEC-056) | Đây là phát biểu gốc của brief; quy đổi tick ở trên (DEC-057) là hệ quả suy ra, không phải quyết định độc lập. |
| **Store Tick** (vận hành) | **Tách rời khỏi hệ số "4 lần/Economy Tick" cũ — SỬA v0.4** | Ở nhịp cũ, Store Tick = 4× Economy Tick = 8 Hz vì Economy Tick ngầm định 2 Hz. Ở nhịp mới, Economy Tick chỉ còn **0,1 Hz**; nếu vẫn định nghĩa "4 lần/Economy Tick" thì Store Tick rơi xuống **0,4 Hz** (1 lần/2,5 giây) — hàng đợi/di chuyển sẽ giật cục, không "trông mượt" như mục tiêu ban đầu. **Quyết định sửa:** Store Tick được định nghĩa lại là **nhịp thực cố định 4 Hz**, độc lập với Economy Tick, chạy trên SimHost chỉ cho cửa hàng có ≥1 người quan sát; nó cập nhật vị trí/hàng đợi mượt giữa hai lần Economy Tick nhưng **không ghi bút toán** — tiền vẫn chỉ chốt ở Economy Tick (giữ nguyên bất biến gốc). Presentation Interpolator (GA5, §2.1) nội suy thêm giữa các Store Tick để ra khung hình 30–60 FPS. |
| Tốc độ (chế độ **online**) | **Cố định theo world clock DEC-056/057. Không pause, không fast-forward, không còn gọi là "1x".** | Đồng hồ thuộc shard, không thuộc cá nhân — giữ nguyên nguyên tắc v0.2/v0.3. **CF-01 đã đóng** (xem Mục 0, điểm 1): tốc độ không còn là câu hỏi mở, nó là một hằng số đã chốt. |
| Tốc độ (chế độ **tập lái** offline) | Pause, 1x, 2x, 4x, 8x, 32x — **"1x" ở đây dùng `REAL_SECONDS_PER_TICK` riêng của tập lái** (giữ giá trị thực hành cũ cho luyện tập cá nhân, DEC-058), không phải world clock shard | Giữ nguyên v0.1/v0.3. Đây cũng là chế độ QA dùng để soak test. Vì DEC-058 tách tập lái khỏi tỷ lệ 1:6, hằng số `RealSecondsPerTick` cho tập lái là **tham số riêng theo tốc độ UI** (Pause/1x/2x/4x/8x/32x), không phải `REAL_SECONDS_PER_TICK = 10` của shard. |
| 1 tuần game | 7 ngày = 10.080 tick = **~28 giờ thực** (online) | Mốc báo cáo Working Capital. |
| 1 tháng game | 30 ngày = 43.200 tick = **~5 ngày thực** (online) | Chuẩn hóa 30 ngày/tháng (xem §13.1 — cần Chuyên gia Kinh tế xác nhận). Khớp DEC-059/060 của brief 00d. |
| 1 quý game | 90 ngày = 129.600 tick = **15 ngày thực** (online) | Mốc báo cáo Cash Flow & ROIC. |
| MVP Phase 1 (6 tháng game) | 180 ngày = **259.200 tick = 30 ngày thực liên tục** (online, DEC-059) | Toàn bộ soak test phải đi hết số tick này — thay cho "36 giờ thực" đã tính sai ở v0.3 Mục 0 điểm 1 (dựa trên giả định 1x = 12 phút/ngày). |
| 1 năm game (360 ngày) | 518.400 tick = **60 ngày thực** (online, DEC-060) | Dùng cho lộ trình dài hạn, nhượng quyền, hợp đồng dài kỳ. |

**[GHI CHÚ v0.11, DEC-131, Brief #09]** Dòng "Store Tick 4 Hz, chỉ cho cửa hàng có ≥ 1 observer" ở bảng trên **không được dùng cho cảnh Street** (§20): mô phỏng khách/hàng đợi/thanh toán chạy ở Economy Tick, có độ phân giải **giây game** bên trong tick, và chạy cho **mọi quán trên phố bất kể có người xem hay không** — nếu kết quả kinh tế phụ thuộc "ai đang quan sát" thì vi phạm D-06 và BR-047. Chuyển động mượt do **client nội suy** (§20.10), không do Store Tick. Store Tick vẫn là tùy chọn cho hiệu ứng thuần trình diễn không ghi state (chưa dùng).

**Catch-up policy (chế độ tập lái).** Ở 8x cần 16 tick/giây; nếu frame rate tụt, Kernel chạy nhiều tick trong một frame nhưng **tối đa `MaxTicksPerFrame = 24`**. Nếu vẫn không theo kịp, Kernel **tự hạ tốc độ** và phát `SpeedDegraded` event (UI hiện badge) thay vì để tick dồn vô hạn — tránh death spiral. Quan trọng: `MaxTicksPerFrame` không ảnh hưởng kết quả, chỉ ảnh hưởng thời gian thực để đạt tới tick N. Đây là bất biến `INV-TIME-01` có test.

**Catch-up policy (chế độ online).** SimHost **không được phép** tự hạ tốc độ — làm vậy sẽ bẻ đồng hồ chung của 60 người chơi. Nếu tick vượt ngân sách (§8.2), nó **hạ chất lượng mô phỏng** theo thứ tự đã định, không hạ tốc độ: (1) giảm Store Tick từ 4 Hz xuống 1 Hz, (2) đẩy cửa hàng không có người quan sát từ tầng Cohort xuống tầng Analytic, (3) hoãn Store Tick của cửa hàng NPC. Nếu vẫn vượt, phát alert vận hành và từ chối người chơi mới vào shard (`ShardAtCapacity`) — **không bao giờ làm chậm đồng hồ kinh tế**. Bất biến `INV-TIME-02`: hàm `tick → (ngày, giờ game)` của shard phụ thuộc **duy nhất** vào thời gian thực kể từ khi shard khởi tạo (ở tốc độ `REAL_SECONDS_PER_TICK` cố định), độc lập với tải và với số người chơi.

**Bất biến mới `INV-TIME-03` (v0.4, có test):** `REAL_SECONDS_PER_TICK` là hằng số compile-time của SimHost, không phải remote config/feature flag — đổi nó giữa các shard đang chạy sẽ làm lệch golden-master và làm người chơi ở shard khác nhau không còn chung một "ngày game = X giờ thực" để so sánh. Nếu một ngày cần đổi tỷ lệ 1:6 (ví dụ sự kiện đặc biệt), đó phải là một **shard mới** (migration có kế hoạch), không phải patch nóng tỷ lệ của shard đang sống.

### 3.2. Vòng lặp tick (fixed timestep)

```csharp
// CapitalPulse.Sim/Kernel/SimulationKernel.cs  (luoc gian)
public sealed class SimulationKernel
{
    private readonly ISimSystem[] _pipeline;      // thu tu CO DINH, set luc khoi tao
    private readonly CommandQueue _commands;
    private readonly EventBuffer _events;
    private WorldState _state;

    /// <summary>Tien chinh xac 1 tick. Ham nay la DUY NHAT cua moi thay doi state.</summary>
    public TickResult AdvanceTick()
    {
        var ctx = new TickContext(
            tick:        _state.Tick + 1,
            tickOfDay:   (int)((_state.Tick + 1) % 1440),
            dayIndex:    (int)((_state.Tick + 1) / 1440),
            rng:         _state.RngStreams,   // seeded, luu trong state
            events:      _events,
            commands:    _commands.DrainStable(_state.Tick + 1));

        _events.Clear();

        for (int i = 0; i < _pipeline.Length; i++)
            _pipeline[i].Execute(ref _state, in ctx);   // khong song song, khong async

        _state.Tick = ctx.Tick;
        _state.StateHash = StateHasher.Compute(in _state);  // FNV-1a 64-bit tren byte serialize

        return new TickResult(_state.Tick, _state.StateHash, _events.ToReadOnly());
    }
}
```

Bốn luật tuyệt đối của vòng lặp này:

* **Không `async`/`await`, không `Task`, không thread pool** bên trong `AdvanceTick`. Mọi tính toán là đồng bộ, đơn luồng. (Song song hóa, nếu cần sau này, chỉ được làm bằng job có merge deterministic — chưa làm ở Phase 1.)
* **Không I/O.** Không đọc file, không gọi mạng, không log ra đĩa trong tick. Log đi qua `ctx.events`.
* **Không đọc thời gian thực.** Không `DateTime.Now`, `Stopwatch`, `Environment.TickCount`. Thời gian duy nhất tồn tại là `ctx.Tick`.
* **State hash mỗi tick** (ở build Debug/CI; ở build Release chỉ hash mỗi 1440 tick để tiết kiệm, có cờ bật lại).

### 3.3. Thứ tự cập nhật hệ thống (System Update Order)

Thứ tự này là **một phần của hợp đồng determinism**. Đổi thứ tự = đổi kết quả = golden-master test fail. Mọi thay đổi phải qua review và cập nhật golden file có chủ ý.

| Phase | # | System | Chạy khi | Vì sao đặt ở đây |
| :--- | :---: | :--- | :--- | :--- |
| **A. Khung** | 1 | `TimeSystem` | mọi tick | Chốt `tick`, `tickOfDay`, cờ `IsDayBoundary/WeekBoundary/MonthBoundary/QuarterBoundary`, giờ mở–đóng cửa. Mọi system sau đọc cờ này, không tự tính. |
| | 2 | `CommandApplySystem` | mọi tick | Áp dụng Command đã sắp xếp ổn định. Đặt sớm để quyết định người chơi có hiệu lực **ngay trong tick này**, không trễ 1 tick. |
| | 3 | `RngSystem` | mọi tick | Chỉ advance con trỏ stream và expose API; không tự sinh số. Đặt ở đây để mọi system sau có stream sẵn, tránh lazy-init phá thứ tự. |
| | 4 | `EventDirectorSystem` | mọi tick (nội bộ tự throttle) | Quyết định biến cố (mưa, nhà cung cấp cắt công nợ, thanh tra, đối thủ mở quán) **trước** khi nhu cầu được tính, vì biến cố là modifier của nhu cầu. |
| **B. Môi trường & cầu** | 5 | `WeatherSystem` | mỗi 60 tick (giờ) | Thời tiết là input của Demand. Kịch bản gốc: mưa giảm khách đi bộ, tăng đơn App. |
| | 6 | `DemandSystem` | mỗi 15 tick | Tính `arrivalRatePerChannel` (DineIn/Takeaway/App) từ: nhân khẩu học khu vực, giờ cao điểm, thời tiết, giá so với mặt bằng, reputation, marketing, mật độ đối thủ, saturation. Output là **tỷ lệ**, không sinh khách. |
| | 7 | `PricingSystem` | mọi tick (rẻ) | Đóng băng bảng giá hiệu lực của tick này + tính `ExpectedCM` cho từng SKU/kênh. Phải chạy **sau** Command (giá có thể vừa đổi) và **trước** khi khách quyết định mua. |
| **C. Khách & phục vụ** | 8 | `CustomerSpawnSystem` | mọi tick | Biến `arrivalRate` thành số khách nguyên bằng Poisson lấy từ `RngStream.CustomerArrival`. Gán persona (price sensitivity, patience, party size). |
| | 9 | `CustomerAgentSystem` | mọi tick | FSM của khách: `Approach → Evaluate → JoinQueue/Balk → Order → Wait → Consume → Review → Leave`. Quyết định balk dựa trên độ dài hàng đợi và patience. |
| | 10 | `PathfindingSystem` | mọi tick | Cập nhật tiến độ di chuyển trên đồ thị navigation của layout (xem §4, M-26). Thuần số nguyên/fixed-point, không dùng Unity NavMesh. |
| | 11 | `QueueServiceSystem` | mọi tick | Mô hình hàng đợi nhiều station (Order → Payment → Prep → Pickup). Năng suất mỗi station = f(staff skill, equipment tier, khoảng cách layout). Sinh `ServiceCompleted`, `CustomerAbandonedQueue`. |
| | 12 | `OrderSystem` | mọi tick | Chốt giỏ hàng: SKU, số lượng, kênh, khuyến mãi/voucher áp dụng, combo. Kiểm tra khả dụng nguyên liệu → có thể `Stockout`. |
| **D. Hệ quả vật chất** | 13 | `InventorySystem` | mọi tick + day boundary | Trừ nguyên liệu theo BOM, xử lý hao hụt/hư hỏng/hết hạn (FIFO theo lô), cập nhật DIO. Day boundary: kiểm kê, hủy hàng hết hạn. |
| | 14 | `EquipmentSystem` | mọi tick | Mài mòn, xác suất hỏng (tier thấp hỏng nhiều hơn), xếp lịch sửa; khấu hao ghi ở day boundary. |
| | 15 | `PosSystem` | mọi tick | Ghi nhận giao dịch bán tại két: phương thức thanh toán, thực thu, hao hụt két, điểm loyalty. Là nguồn của Daily POS report. |
| **E. Sổ sách** | 16 | `LedgerSystem` | mọi tick | **Điểm duy nhất** biến mọi `EconomicIntent` của các system trên thành `JournalEntry` double-entry. Chi tiết §6. |
| | 17 | `ReceivableSystem` | day boundary | Công nợ App/B2B: tạo khoản phải thu theo chu kỳ đối soát của từng kênh, thu tiền khi đến hạn (`DSO`). |
| | 18 | `PayableSystem` | day boundary | Công nợ nhà cung cấp theo `DPO` đã đàm phán; phát `PayableDueSoon`, `PayableOverdue`; nhà cung cấp cắt công nợ nếu trễ. |
| | 19 | `PayrollSystem` | day + month boundary | Tích lũy lương giờ part-time theo giờ **thực làm**; lương cứng + bảo hiểm ghi nhận theo ngày (accrual) và chi trả ở kỳ lương. |
| | 20 | `LoanSystem` | day + month boundary | Lãi trên **dư nợ giảm dần** tích theo ngày, trả gốc + lãi ở kỳ hạn; thấu chi tự kích hoạt nếu được cấp hạn mức. |
| | 21 | `RentLeaseSystem` | day + month boundary | Tiền thuê, ân hạn fit-out, đặt cọc, hết hạn hợp đồng. |
| **F. Đóng kỳ & đo lường** | 22 | `StaffSchedulingSystem` | day boundary + khi có Command | Dựng lịch ca cho ngày kế tiếp từ chính sách người chơi; tính overtime, no-show, nghỉ việc do kiệt sức/bị săn đầu người. |
| | 23 | `ProcurementSystem` | day boundary | Sinh/duyệt đơn nhập theo reorder point hoặc đơn thủ công; nhận hàng, tạo payable. |
| | 24 | `KpiEngineSystem` | day/week/month/quarter boundary | Tính CM, BEP, CCC, FCF, EP, DOL, ROIC, LTV:CAC, Burn Multiple, Runway từ **ledger projection**, ghi `KpiSnapshot`. |
| | 25 | `SolvencySystem` | day boundary | Kiểm tra thanh khoản, chạy state machine phá sản 3 giai đoạn (Illiquidity 7 ngày → Default → Liquidation). |
| | 26 | `ReputationSystem` | day boundary | Tổng hợp review NPC (và Phase 3: người chơi, trọng số ×5), điểm vệ sinh, tác động tới Demand ngày sau. |
| | 27 | `PostMortemSystem` | khi kịch bản đóng / kỳ đánh giá kết thúc | Dựng báo cáo Giải phẫu Toán học từ ledger + KPI snapshot của chính kỳ đó. |
| | 28 | `ReadModelProjectionSystem` | mọi tick (incremental) + boundary (full) | Cuối cùng, luôn luôn. Build/patch ReadModel cho UI. Không system nào được chạy sau nó. |

**Lý do thứ tự này, tóm gọn:** biến cố → môi trường → cầu → giá → khách → phục vụ → tiêu thụ vật chất → ghi sổ → công nợ → đo lường → trình bày. Nguyên tắc: **một system chỉ được đọc output của system đứng trước nó trong cùng tick**; nếu cần dữ liệu của system sau, nó phải đọc giá trị của **tick trước** (và phải comment rõ `// reads previous-tick value by design`). Luật này loại bỏ hoàn toàn thứ tự ngầm và vòng phụ thuộc.

### 3.4. Cơ chế xác định (Determinism)

#### 3.4.1. Seeded RNG theo stream

Dùng **một PRNG duy nhất (`xoshiro256**`) nhưng nhiều stream độc lập**, mỗi stream có con trỏ riêng nằm trong `WorldState`:

```csharp
public enum RngStream : byte
{
    CustomerArrival   = 0,   // so khach den moi tick
    CustomerPersona   = 1,   // price sensitivity, patience, party size
    CustomerChoice    = 2,   // chon mon, chon kenh, balk
    ReviewSentiment   = 3,
    EquipmentFailure  = 4,
    InventorySpoilage = 5,
    StaffBehaviour    = 6,   // no-show, nghi viec, poaching
    Weather           = 7,
    EventDirector     = 8,
    SupplierBehaviour = 9,
    CompetitorAI      = 10,
    WhatIfSandbox     = 11,  // CHI dung trong sandbox, khong bao gio trong sim chinh
}

public struct RngStreams
{
    private const int Count = 12;
    private fixed ulong _s0[Count];  // state cua tung stream
    private fixed ulong _s1[Count];
    private fixed ulong _s2[Count];
    private fixed ulong _s3[Count];

    public static RngStreams FromSeed(ulong worldSeed)
    {
        var r = new RngStreams();
        for (int i = 0; i < Count; i++)
            r.Init(i, SplitMix64.Derive(worldSeed, (ulong)i));  // tach seed deterministic
        return r;
    }

    public uint NextUInt(RngStream s, uint exclusiveMax) { /* ... */ }
    public int  Poisson (RngStream s, int lambdaMilli)   { /* Knuth tren so nguyen */ }
}
```

**Vì sao phải tách stream:** nếu dùng một stream chung, việc thêm một lần `Next()` ở `EquipmentFailure` sẽ **dịch toàn bộ** chuỗi số của `CustomerArrival` → mọi golden-master test vỡ, mọi balancing đã tuning bị reset. Với stream tách rời, thêm logic vào một hệ thống chỉ ảnh hưởng hệ thống đó. Đây là điều kiện để team làm việc song song mà không phá nhau.

**Luật RNG:**
* Không bao giờ dùng `System.Random`, `UnityEngine.Random`, `Guid.NewGuid()`, `RandomNumberGenerator` trong Core.
* RNG state nằm trong `WorldState` ⇒ được serialize vào save ⇒ load lại tiếp tục đúng chuỗi.
* `WhatIfSandbox` stream chạy trên **bản copy** của state, không bao giờ advance stream của sim chính (§4, M-23).

#### 3.4.2. Số nguyên, không float

| Loại đại lượng | Kiểu dùng | Đơn vị | Ví dụ |
| :--- | :--- | :--- | :--- |
| Tiền | `Money` bọc `long` | 1 VNĐ | `50_000` = 50.000 đ |
| Tỷ lệ phần trăm / chiết khấu / thuế | `Rate` bọc `int` | basis point (1/10.000) | `2500` = 25,00% |
| Hệ số nhân (modifier nhu cầu, skill) | `Factor` bọc `int` | phần mười nghìn (1/10.000) | `11500` = ×1,15 |
| Khối lượng nguyên liệu | `long` | miligam / mililit | `18_000` = 18 g |
| Khoảng cách layout | `int` | centimet | `450` = 4,5 m |
| Thời lượng | `int` | tick (phút game) hoặc `tickCentis` cho sub-phút | |
| Chỉ số KPI dạng ngày (DIO/DSO/DPO/CCC) | `int` | phần mười ngày (1/10 ngày) | `150` = 15,0 ngày |
| Tỷ số không chiều (LTV:CAC, DOL, ROIC) | `int` | phần mười nghìn | `12308` = 1,2308 |

Không có `float`/`double`/`decimal` nào ở `CapitalPulse.Sim.Economics`. Một Roslyn analyzer (`CP0001`) báo lỗi build nếu phát hiện. `float` được phép **chỉ** ở Presentation (vị trí, animation, màu) và ở Core trong các hàm hiển thị đã đánh dấu `[PresentationOnly]`.

**Phép chia — nguồn lỗi số 1.** Mọi phép chia phải nêu rõ chế độ làm tròn, không dùng `/` trần:

```csharp
public static class IntMath
{
    /// <summary>Lam tron nua len, nua am lam tron ra xa 0 (HALF_AWAY_FROM_ZERO) — mac dinh cho tien.</summary>
    public static long DivRoundHalfAway(long num, long den) { /* ... */ }

    /// <summary>Lam tron xuong (FLOOR) — dung cho so luong, so suat, so ngay ton kho.</summary>
    public static long DivFloor(long num, long den) { /* ... */ }

    /// <summary>Lam tron len (CEIL) — dung cho BEP san luong: ban 2812,5 ly nghia la phai ban 2813.</summary>
    public static long DivCeil(long num, long den) { /* ... */ }

    /// <summary>num * rateBps / 10000, lam tron theo mode, KHONG tran long trung gian.</summary>
    public static Money ApplyRate(Money m, Rate bps, Rounding mode)
        => Money.FromVnd(MulDiv128(m.Vnd, bps.Bps, 10_000, mode));
}
```

`MulDiv128` dùng `Math.BigMul`/`Int128` để tránh overflow trung gian: `2_000_000_000 * 2500` đã vượt `int`, và với vốn tỷ đồng × basis point ta phải tính ở 128-bit rồi mới chia.

**Phân bổ phần dư (allocation).** Chia 500.000.000 đ gốc vay cho 12 tháng = 41.666.666,67 đ — không chia hết. Luật: dùng **largest-remainder** để tổng các kỳ **luôn bằng** số gốc, và phần dư dồn vào **kỳ cuối**:

```csharp
// 500_000_000 / 12 -> 11 ky 41_666_666 + ky cuoi 41_666_674. Tong = 500_000_000. Bat bien INV-MONEY-02.
Money[] schedule = MoneyAllocator.SplitEven(Money.FromVnd(500_000_000), parts: 12, remainderTo: RemainderPolicy.LastPart);
```

#### 3.4.3. Cấm thời gian thực

Analyzer `CP0002` chặn trong `CapitalPulse.Sim`: `DateTime.Now`, `DateTime.UtcNow`, `DateTimeOffset.*`, `Stopwatch`, `Environment.TickCount`, `Time.*`. Thời gian wall-clock chỉ tồn tại ở lớp Game Application (để quyết định "đã đến lúc gọi `AdvanceTick()` chưa") và không bao giờ đi vào tham số của Core.

#### 3.4.4. Sắp xếp ổn định (Stable ordering)

Nguồn phi-determinism âm thầm nhất. Luật:

* **Không bao giờ iterate `Dictionary<,>`/`HashSet<>`** trong Core. Dùng `SortedList`, hoặc mảng + index, hoặc dictionary **chỉ để lookup** còn iterate qua một mảng id đã sắp xếp.
* **Mọi entity có `Id` nguyên tăng dần** do bộ đếm trong `WorldState` cấp phát (không phải GUID). Iterate theo `Id` tăng dần.
* **Command** sắp xếp theo `(IssuedAtTick, SequenceNo)`, trong đó `SequenceNo` do CommandQueue cấp tuần tự. Hai command cùng tick luôn áp dụng cùng thứ tự.
* **`OrderBy` phải luôn có tie-breaker tới `Id`.** Ví dụ xếp khách theo độ ưu tiên: `OrderBy(waitTicks).ThenBy(customerId)`. `List.Sort` của .NET là **unstable** → cấm; dùng helper `StableSort.By(...)` trong Core.
* **Không dùng `Parallel.For`/LINQ `AsParallel`** trong Core.
* `GetHashCode()` mặc định của reference type (dựa vào địa chỉ) không được dùng cho bất cứ gì ảnh hưởng thứ tự.

Một test riêng (`DeterminismGuardTests`) chạy pipeline 20.000 tick hai lần trong cùng process và một lần ở process riêng, so sánh state hash từng tick.

### 3.5. Snapshot và Replay

#### 3.5.1. Định nghĩa

* **Snapshot** = toàn bộ `WorldState` đã serialize tại một tick cụ thể + `worldSeed` + `rulesetVersion` + `stateHash`. Vì `WorldState` là struct-of-arrays gồm toàn kiểu blittable và mảng, serialize là tuyến tính và deterministic.
* **Command Journal** = chuỗi `(tick, seqNo, commandType, payload)` theo đúng thứ tự áp dụng, append-only.
* **Replay** = `Snapshot(t0)` + Journal từ `t0` đến `t1` ⇒ tái tạo chính xác `State(t1)`.

```mermaid
flowchart LR
    S0["Snapshot t=0<br/>worldSeed + ruleset"] --> R["Replay Runner"]
    J["Command Journal<br/>t=0..t=259200"] --> R
    R --> H["Chuoi StateHash tung tick"]
    H --> C{"So voi<br/>golden file?"}
    C -->|"khop"| OK["PASS"]
    C -->|"lech tai tick N"| FAIL["FAIL: in ra tick N,<br/>diff state, command cuoi"]

    S0 -.-> B["Bug report tu nguoi choi<br/>= snapshot gan nhat + journal"]
    B --> R
```

#### 3.5.2. Chính sách snapshot

| Loại | Tần suất | Lưu ở đâu | Dùng để |
| :--- | :--- | :--- | :--- |
| **Autosave snapshot** | mỗi day boundary (1440 tick) | đĩa, ring buffer 14 slot | Người chơi load lại; bug report. |
| **Memory snapshot** | mỗi 60 tick (1 giờ game), ring buffer 24 slot | RAM | Rewind nhanh, What-If, "undo quyết định" nếu Designer muốn. |
| **Milestone snapshot** | mỗi month boundary | đĩa, giữ vĩnh viễn trong save | Mở lại báo cáo cũ, Post-Mortem kỳ trước. |
| **CI golden snapshot** | tick 0, 43200, 129600, 259200 | repo (`tests/golden/`) | Golden-master test §9.4. |

**Ước lượng kích thước snapshot (MVP 1 cửa hàng):** entity động (khách ~300, nhân viên ~15, lô hàng ~200, đơn ~500, thiết bị ~30) + bảng cấu hình tham chiếu bằng id ⇒ **~150–400 KB chưa nén**, ~40–100 KB sau LZ4. Ghi mỗi ngày game (**240 phút thực = 4 giờ thực**, DEC-056/057 — sửa v0.4, cũ ghi nhầm 12 phút) là hoàn toàn trong ngân sách — tần suất ghi snapshot thực tế còn **thưa hơn** giả định cũ, không phải dày hơn. Ledger event **không** nằm trong snapshot thường mà được ghi incremental (append) — xem §5.3.

#### 3.5.3. Replay dùng vào 4 việc

1. **Golden-master test (CI)**: bảo vệ determinism và bảo vệ số liệu kinh tế khỏi thay đổi vô ý.
2. **Bug reproduction**: người chơi báo lỗi → gói `.cpreplay` (snapshot + journal + version) → dev chạy headless, dừng ở tick lỗi. Không còn "không reproduce được".
3. **Post-Mortem chính xác**: `PostMortemEngine` không phải "đoán lại" — nó đọc ledger thật của kỳ đó, và nếu cần so sánh "nếu bạn chọn B thì sao", nó replay từ snapshot đầu kỳ với command khác (chạy headless, song song, ngoài tick chính).
4. **Anti-cheat Phase 3**: server lưu journal, có thể replay để xác minh client không bơm tiền.

**Giới hạn phải nói rõ:** replay chỉ đúng khi `rulesetVersion` khớp. Sau khi balance thay đổi (đổi số trong CSV), replay cũ **không còn hợp lệ** — đây là hành vi mong muốn, và Replay Runner phải fail rõ ràng (`RulesetMismatchException`) chứ không âm thầm cho kết quả khác. Golden file được regenerate có chủ ý qua lệnh `make regen-golden` kèm review diff.

---
## 4. PHÂN RÃ MODULE (MODULE BREAKDOWN)

32 module. Mã `M-01..M-32`. Mỗi module = 1 Epic trong Jira, 1 namespace, 1 bộ test riêng.

### 4.1. Bảng A — Trách nhiệm và Input/Output

| Mã | Module | Lớp | Trách nhiệm (một câu) | Input chính | Output chính |
| :--- | :--- | :--- | :--- | :--- | :--- |
| M-01 | **SimKernel** | Core | Chạy fixed-timestep tick, drain command, chạy pipeline, phát event, tính state hash. | `WorldState`, `Command[]`, pipeline cố định | `TickResult(tick, hash, events)` |
| M-02 | **MoneyMath** | Core | Cung cấp `Money`, `Rate`, `Factor`, `IntMath`, `MoneyAllocator`, `StableSort`. | — (thư viện nền) | Kiểu dữ liệu + phép toán an toàn |
| M-03 | **RngSystem** | Core | Quản lý 12 RNG stream độc lập, seed dẫn xuất từ `worldSeed`, state nằm trong save. | `worldSeed`, `RngStream` enum | `NextUInt`, `Poisson`, `WeightedPick` |
| M-04 | **TimeSystem** | Core | Chốt tick/tickOfDay/dayIndex và các cờ biên kỳ; quản lý giờ mở–đóng cửa, lịch game. | `tick` | `TimeFlags{Day,Week,Month,Quarter,IsOpenHours}` |
| M-05 | **ConfigDataLoader** | Persist | Nạp CSV/JSON (menu, BOM, nhà cung cấp, nhân khẩu học, thiết bị, kịch bản) thành bảng immutable + validate + tính `rulesetVersion` hash. | file CSV/JSON | `Ruleset` (immutable), danh sách lỗi dữ liệu |
| M-06 | **LedgerSystem** | Core | Ghi mọi giao dịch thành `JournalEntry` double-entry bất biến; giữ bất biến ∑Nợ = ∑Có; dựng số dư tài khoản. | `EconomicIntent[]` từ các system | `JournalEntry[]`, `TrialBalance`, `CashBalance` |
| M-07 | **PricingSystem** | Core | Đóng băng bảng giá hiệu lực tick, tính CM dự kiến từng SKU × kênh, kiểm tra giá so với ngưỡng tâm lý khu vực. | `SetItemPrice`, `Ruleset`, hợp đồng kênh | `EffectivePriceTable`, `ExpectedCm` |
| M-08 | **DemandSystem** | Core | Tính tỷ lệ khách đến theo kênh từ nhân khẩu học, giờ, thời tiết, giá, reputation, marketing, đối thủ, saturation. | `TimeFlags`, `Weather`, giá, reputation, marketing budget, mật độ đối thủ | `ArrivalRate` theo kênh (per-mille/tick) |
| M-09 | **CustomerAgentSystem** | Core | Spawn khách theo Poisson, gán persona, chạy FSM hành vi (evaluate/balk/order/wait/consume/review/leave). | `ArrivalRate`, `EffectivePriceTable`, độ dài hàng đợi | `Customer[]` state, `CustomerBalked`, `ReviewPosted` |
| M-10 | **QueueServiceSystem** | Core | Mô hình hàng đợi nhiều station (Order/Pay/Prep/Pickup) với năng suất = f(staff, equipment, layout distance). | `Customer[]`, lịch ca, thiết bị, layout metrics | `ServiceCompleted`, `WaitTicks`, `StationUtilization` |
| M-11 | **OrderSystem** | Core | Chốt giỏ hàng (SKU, qty, kênh, combo, voucher), kiểm tra khả dụng nguyên liệu, phát ý định kinh tế bán hàng. | persona + giá + menu khả dụng | `Order[]`, `SaleIntent`, `StockoutOccurred` |
| M-12 | **PosSystem** | Core | Ghi nhận thu tại két: phương thức thanh toán, thực thu, chênh lệch két, điểm loyalty; nguồn của Daily POS report. | `Order[]` đã hoàn tất | `PosTransaction[]`, `CashDrawerVariance` |
| M-13 | **InventorySystem** | Core | Quản lý lô nguyên liệu FIFO, trừ theo BOM, hao hụt/hư hỏng/hết hạn, giá vốn xuất kho, tính DIO. | `Order[]`, lô nhận hàng, `TimeFlags` | `CogsIntent`, `SpoilageIntent`, `InventoryValue`, `DIO` |
| M-14 | **ProcurementSystem** | Core | Sinh/duyệt đơn nhập (reorder point hoặc thủ công), nhận hàng, áp hợp đồng nhà cung cấp (giá, DPO, chất lượng, hao hụt). | tồn kho, dự báo, `CreatePurchaseOrder` | `PurchaseOrder[]`, lô nhập, `PayableCreatedIntent` |
| M-15 | **PayableSystem** | Core | Theo dõi phải trả nhà cung cấp theo DPO, thanh toán khi đến hạn, cảnh báo trễ, kích hoạt cắt công nợ. | `Payable[]`, tiền mặt khả dụng | `PaymentIntent`, `PayableOverdue`, `DPO` |
| M-16 | **ReceivableSystem** | Core | Theo dõi phải thu từ App giao hàng/B2B theo chu kỳ đối soát, thu tiền khi đến hạn, tính DSO. | `SaleIntent` kênh App/B2B, hợp đồng kênh | `CollectionIntent`, `ArBalance`, `DSO` |
| M-17 | **StaffSchedulingSystem** | Core | Dựng lịch ca theo chính sách người chơi, tính giờ thực làm, overtime, no-show, nghỉ việc, bị săn đầu người. | `SetStaffShift`, `HireStaff`, persona nhân viên | `ShiftRoster`, `HoursWorked`, `StaffLeft` |
| M-18 | **PayrollSystem** | Core | Tích lũy (accrue) lương cứng/giờ + bảo hiểm + profit-sharing theo ngày, chi trả ở kỳ lương. | `HoursWorked`, hợp đồng lao động | `PayrollAccrualIntent`, `PayrollPaymentIntent` |
| M-19 | **LoanSystem** | Core | Giải ngân, tích lãi trên dư nợ giảm dần theo ngày, lịch trả gốc+lãi, thấu chi, vay nóng, credit score. **[SỬA v0.4, DEC-052..055]** `TakeLoan` không còn chỉ kiểm hạn mức/lãi suất — nó phải đi qua cổng `ILoanEligibilityCheck` (§7.2) kiểm G0/G1/G2 **trước khi** command được chấp nhận; ở G0 (CreditScore chưa đủ, không Collateral) lệnh bị `Reject(NotEligibleForCredit)`, không rơi về nhánh "lãi suất cao hơn". | `TakeLoan`, `RepayLoan`, dư nợ | `InterestAccrualIntent`, `AmortSchedule`, `CreditScore`, `LoanRejected{reason}` |
| M-20 | **KpiEngine** | Core | Tính toàn bộ 9 nhóm công thức (CM, BEP, CCC, FCF, Runway, OC/EP, CAC/LTV, DOL, ROIC/WACC, Burn Multiple, DCF) từ ledger projection và ghi `KpiSnapshot`. | `TrialBalance`, `JournalEntry[]`, `Ruleset`, biên kỳ | `KpiSnapshot` (time-series), `KpiThresholdCrossed` |
| M-21 | **ReportingSystem** | Core | Dựng 4 cấp báo cáo (Daily POS, Weekly Working Capital, Monthly P&L, Quarterly Cash Flow) dưới dạng read-model có drill-down tới từng bút toán. | `JournalEntry[]`, `KpiSnapshot` | `DailyPosRM`, `WeeklyWcRM`, `MonthlyPnlRM`, `QuarterlyCfRM` |
| M-22 | **SolvencySystem** | Core | State machine phá sản: Illiquidity (7 ngày ân hạn) → Default → Liquidation; tính giá thanh lý 20–30%. | tiền mặt, nợ đến hạn | `LiquidityAlert`, `DefaultDeclared`, `LiquidationResult` |
| M-23 | **EventDirector** | Core | Chọn và kích hoạt biến cố/dilemma theo trạng thái người chơi (weighted, có cooldown, có điều kiện tiên quyết); áp modifier. | `WorldState` summary, bảng kịch bản, `RngStream.EventDirector` | `ScenarioOffered`, `ModifierApplied` |
| M-24 | **PostMortemEngine** | Core | Dựng Báo cáo Giải phẫu Toán học: lấy số thật từ ledger kỳ đó, hiển thị từng bước công thức, so sánh với nhánh không chọn (qua replay sandbox). | `JournalEntry[]` kỳ, `KpiSnapshot`, lựa chọn đã chọn | `PostMortemRM` (các bước công thức có số) |
| M-25 | **WhatIfSimulator** | Core | Clone state vào sandbox, áp giả định người chơi, chạy N ngày headless, trả kết quả dự phóng; không ảnh hưởng sim chính. | `WorldState` clone, `WhatIfAssumption` | `WhatIfResultRM` (P&L/CF dự phóng + delta KPI) |
| M-26 | **PathfindingSystem** | Core | Pathfinding trên đồ thị layout bằng toán số nguyên (A* trên grid 25cm), tính khoảng cách thao tác nhân viên. | `LayoutGraph`, điểm đầu/cuối | đường đi (chuỗi node), `TravelTicks`, `LayoutEfficiencyScore` |
| M-27 | **LayoutEditor** | Core + Unity | Quy tắc đặt/di chuyển/xoay thiết bị, kiểm tra hợp lệ (va chạm, lối đi tối thiểu, nguồn điện/nước), build lại `LayoutGraph`. | `PlaceEquipment`, `MoveEquipment` | `Layout` mới, `CapExIntent`, `LayoutGraph` |
| M-28 | **SaveLoadSystem** | Persist | Serialize/deserialize `WorldState` + ledger + journal; header version; CRC; migration chain. | `WorldState` | file `.cpsave`, `LoadResult` |
| M-29 | **ReadModelProjection** | Core | Build/patch toàn bộ read-model immutable cho UI; chạy cuối pipeline; hỗ trợ delta để UI không rebuild cả cây. | `WorldState`, ledger, KPI | `ReadModelSet` (immutable) |
| M-30 | **PresentationBridge** | Unity | Dịch ReadModel → widget UI Toolkit, DomainEvent → VFX/audio/toast, input → Command; nội suy vị trí agent giữa tick. | `ReadModelSet`, `DomainEvent[]` | render + `Command[]` |
| M-31 | **DebugConsole & TestHooks** | Unity + Core | Cheat console, dump state ra CSV/JSON, nhảy tick, bơm biến cố, force seed — chỉ bật ở build Dev/QA. | lệnh text | tác động test + file dump |
| M-32 | **TelemetrySystem** | Persist | Buffer + batch gửi event tuning (phá sản ngày bao nhiêu, KPI nào bị bỏ qua, chỗ dừng chơi) với privacy opt-in. | `DomainEvent[]`, KPI snapshot | batch upload OTLP |
| **— Bổ sung v0.2: lớp online —** | | | | | |
| M-33 | **ShardHost** | Server | Vòng đời 1 shard: khởi tạo từ snapshot, chạy tick loop, write-behind DB, graceful drain, hồi phục từ WAL. | snapshot + WAL + config quận | shard đang chạy, health metric |
| M-34 | **CommandGateway** | Server | Nhận command gRPC: auth, kiểm tra quyền sở hữu company, rate limit, idempotency dedupe, total-order hoá, đẩy vào queue shard. | gRPC request + session | `CommandAck`, command đã sắp thứ tự |
| M-35 | **ReadModelSync** | Server + Unity | Dựng read-model **theo từng người chơi** với scope filter theo quyền, tính delta, nén, push WebSocket; client áp patch. | `ReadModelSet` toàn shard, bảng quyền | delta per-player |
| M-36 | **SessionPresence** | Server | Đăng nhập/đăng xuất, map `playerId → shardId → pod`, heartbeat, phát hiện mất kết nối, reconnect có trạng thái. | auth token, heartbeat | `PlayerOnline/Offline`, routing table |
| M-37 | **ContractEngine** | Core | Mô hình hợp đồng + điều khoản; máy trạng thái hợp đồng; cưỡng chế tự động (escrow, auto-debit, penalty); chuyển tiền/cổ phần nguyên tử giữa 2 company. | `ProposeContract`, `SignContract`, điều kiện kích hoạt | `Contract[]`, `TransferIntent` cân đối 2 bên |
| M-38 | **MarketClearing** | Core | Hình thành giá và phân bổ lượng cho 4 thị trường: hàng hóa (phân bổ TAM theo hàm chọn quán N người bán), mặt bằng, lao động, nguyên liệu. | giá/chất lượng/vị trí của mọi người bán, cung cầu yếu tố | `DemandAllocation`, giá thị trường yếu tố |
| M-39 | **ReputationTrustSystem** | Core | Credit & Trust Score công khai: lịch sử thực hiện hợp đồng, vỡ nợ, review; trọng số review người chơi; cổng điều kiện cho hợp đồng lớn. **[SỬA v0.4, DEC-053]** `CreditScore` do module này tính **là nguồn dữ liệu đầu vào** của `ILoanEligibilityCheck.CheckG1` (M-19) — M-39 chỉ tính số, M-19 là nơi số đó trở thành gate; tách rời để M-39 vẫn dùng chung số cho cả hợp đồng (ContractEligibility) và vay (LoanEligibility) mà không trùng logic. | lịch sử hợp đồng, review, default | `TrustScore`, `CreditScore`, `ContractEligibility` |
| M-40 | **OfflineOperationsSystem** | Core | Chạy cửa hàng của người chơi offline theo SOP + ngân sách, áp `OfflineEfficiencyCap`, chặn mọi quyết định mới, cưỡng chế hợp đồng vẫn tiếp tục. **[SỬA v0.4, DEC-056]** World clock nay chạy 6 ngày game/ngày thực — khoảng offline dài tính theo NGÀY GAME lớn hơn trước ở cùng một khoảng offline THỰC. Với offline nhiều ngày thực liên tục (vài ngày đến cả tuần), số ngày-game trôi qua có thể lên tới hàng chục; M-40 **không được tick chi tiết từng phút game** cho biên độ này (xem thuật toán fast-forward tổng hợp ở §4.1.b dưới). | SOP, ngân sách, trạng thái online | quyết định tự động bị giới hạn, `OfflineDigest` |
| M-41 | **NpcFillDirector** | Core | Giữ mọi vị thế kinh tế (ARC-01..07) luôn có chủ: sinh/thu hồi NPC actor theo cùng luật người chơi; tiếp quản khi người chơi bỏ game (RISK-M08). | thống kê vị thế trống, mật độ thị trường | `NpcActor[]`, hành vi kinh tế NPC |
| M-42 | **AgentLodSystem** | Core | Chuyển khách/nhân viên giữa 3 tầng AI (Agent đầy đủ ↔ Cohort theo lô ↔ Analytic) theo số người quan sát và ngân sách CPU; bảo đảm chuyển tầng **bảo toàn khối lượng** (không mất/sinh khách, không mất doanh thu). | danh sách observer, ngân sách tick | phân bổ tầng, số liệu tổng hợp nhất quán |
| M-43 | **AntiCheatSentinel** | Server | Xác thực bất biến mỗi command, phát hiện speed hack/macro/bot, rate limit thích ứng, phát hiện cụm tài khoản phụ, chấm điểm giao dịch bất thường, hàng đợi xử lý báo cáo lạm dụng. | command stream, telemetry, đồ thị giao dịch | `CheatSignal`, hành động cưỡng chế, case cho GM |
| M-44 | **EconomyHealthMonitor** | Server | Quan trắc kinh tế vĩ mô shard: cung tiền, faucet/sink, Gini, HHI tập trung thị trường, lạm phát giá, thanh khoản; cung cấp nút điều chỉnh nóng. | `KpiSnapshot` toàn shard, ledger | metric Grafana, cảnh báo, remote config đề xuất |
| M-45 | **AuditedDisclosure** | Core | Dựng `PublicAuditedReportRM` cho due diligence: bản báo cáo đã "kiểm toán" mà chủ company chủ động công khai hoặc cấp theo điều khoản hợp đồng; chống làm giả. | ledger của company, quyền đã cấp | read-model chia sẻ được, có dấu kiểm toán |
| M-46 | **AuctionSystem** | Core | Đấu giá tài sản thanh lý (`LiquidationResult` của M-22), mặt bằng hết hạn hợp đồng (M-38 feed), tài sản vô chủ — sealed-bid hoặc English auction chạy trong tick, kết quả ghi qua `ContractEngine`/`Ledger`; là một **sink** tiền tệ chủ ý (RISK-M06, §11). | `LiquidationResult`, `PremisesExpired`, `AuctionOpened` event | `Auction[]`, `AuctionSettled`, `TransferIntent` sang người thắng |

### 4.1.b. Thuật toán Fast-Forward Offline của M-40 (MỚI v0.4, theo DEC-056..060 §3.3 brief 00d)

**Vấn đề đã xác nhận với brief:** D-10 (§0) đã chốt từ v0.2 "Không fast-forward khi đăng nhập lại — shard chạy liên tục", đúng cho bản thân **world clock** (shard không chờ ai). Nhưng điều đó **không có nghĩa** `OfflineOperationsSystem` (M-40) phải tick chi tiết từng phút game cho cửa hàng của một người chơi vắng mặt lâu — world clock đã tick xong tất cả các tick đó rồi (shard không dừng), M-40 chỉ cần **tái tạo kết quả kinh tế tương đương** cho cửa hàng đó tại các tick đã trôi qua, không phải "đuổi kịp" theo nghĩa chạy lại từng tick real-time. Với DEC-056 (6 ngày game/ngày thực), một người chơi vắng mặt nhiều ngày thực (vài ngày đến một tuần) ứng với **hàng chục ngày game** đã trôi qua cho cửa hàng của họ — tick chi tiết từng phút game (tối đa 1440×số-ngày-game tick) cho một cửa hàng không ai quan sát là lãng phí CPU không cần thiết so với độ chính xác mà M-40 thực sự cần (theo SOP, không có quyết định mới).

**Giải pháp — fast-forward theo "phiên vận hành" tổng hợp, không replay từng tick:**

1. **Chia khoảng offline thành các "phiên vận hành" theo day boundary** (1 phiên = 1 ngày game, khớp ranh giới mà `KpiEngineSystem`/`PayableSystem`/`PayrollSystem` vốn đã chốt số theo ngày — §3.3 pipeline). M-40 **không** chạy `DemandSystem`/`CustomerAgentSystem`/`QueueServiceSystem` tick-by-tick cho mỗi phiên; nó gọi một hàm tổng hợp `SimulateOfflineDay(companyState, sopConfig, rngSeedForDay)` chạy **một lần cho cả ngày**, trả về: doanh thu kỳ vọng theo kênh (từ công thức `DemandSystem` tích phân theo giờ cao điểm đã biết trước, không mô phỏng từng khách), tiêu hao nguyên liệu/nhân công theo SOP, biến động ngẫu nhiên quanh kỳ vọng (một lần rút từ `RngStream` riêng cho offline, **không dùng chung** `CustomerArrival`/`CustomerChoice` của khi online — tách stream để không phá determinism của session online kế tiếp).
2. **`OfflineEfficiencyCap`** (đã có từ D-10) áp trực tiếp lên kết quả tổng hợp của từng phiên (ví dụ doanh thu/ngày offline ≤ `Cap × doanh thu/ngày trung bình online gần nhất`), không áp lên từng tick — cách này **rẻ hơn và cho cùng bất biến kinh tế** (không ai thắng/thiệt vì chọn offline).
3. **Mọi quyết định mới vẫn bị chặn** (giữ nguyên D-10): `SimulateOfflineDay` chỉ dùng chính sách đã có lúc người chơi rời game (giá, lịch ca, reorder policy) — không tối ưu hóa, không AI tự quyết thay người chơi.
4. **Ghi Ledger đúng một lần/ngày offline** qua các `IPostingRule` sẵn có (§6.2) — kết quả tổng hợp của `SimulateOfflineDay` vẫn phải đi qua `LedgerSystem` như một ngày bình thường, chỉ khác là input đến từ công thức tổng hợp thay vì tích lũy tick-by-tick. Điều này giữ bất biến ∑Nợ=∑Có và giữ `OfflineDigest`/`PostMortemSystem` đọc được dữ liệu như mọi ngày khác — **UI/báo cáo không biết và không cần biết** một ngày là "fast-forward" hay "tick thật".
5. **Determinism giữ nguyên bằng seed theo ngày:** `rngSeedForDay = Hash(worldSeed, companyId, dayIndex)` — cùng input luôn ra cùng kết quả, test golden-master vẫn áp dụng được cho `SimulateOfflineDay` độc lập với test cho pipeline tick-by-tick online.
6. **Ngưỡng chuyển sang fast-forward:** nếu khoảng offline < 1 ngày game (tức < ~4 giờ thực ở DEC-056), M-40 **vẫn tick bình thường** khi người chơi quay lại (quá ít tick để cần tối ưu, và giữ độ mượt cho trường hợp "thoát game 10 phút"); chỉ chuyển sang chế độ tổng hợp theo ngày khi khoảng offline ≥ 1 ngày game. Đây là hằng số cấu hình `OfflineFastForwardThresholdTicks = 1440`, không hard-code.

**Hệ quả kiểm thử (RISK-M01, M-40 ở §11.2 dưới):** property test "offline N ngày game bằng fast-forward" phải cho kết quả nằm trong cùng khoảng tin cậy thống kê như "offline N ngày game chạy tick-by-tick trong môi trường tập lái" (sai lệch tổng ≤ vài % — tương tự ràng buộc đã có cho chuyển tầng AI-LOD ở §8.3), **không cần khớp tuyệt đối từng đồng** vì mục đích là tốc độ, không phải thay thế hoàn toàn simulation chi tiết.

### 4.2. Bảng B — Phụ thuộc, độ phức tạp, thứ tự build, tiêu chí test được

Độ phức tạp: **S** (≤1 tuần·người), **M** (1–2 tuần), **L** (2–4 tuần), **XL** (>4 tuần, phải chẻ nhỏ).

| Mã | Phụ thuộc | Phức tạp | Thứ tự build | Mốc | Tiêu chí "test được" (definition of testable) |
| :--- | :--- | :---: | :---: | :---: | :--- |
| M-02 | — | S | **1** | M0 | 100% branch coverage trên `IntMath`; property test: `SplitEven` luôn tổng đúng; `ApplyRate` không overflow với `long.MaxValue/2`. |
| M-01 | M-02 | M | **2** | M0 | Chạy 10.000 tick với pipeline giả, hash ổn định 3 lần chạy; `MaxTicksPerFrame` không đổi kết quả. |
| M-03 | M-02 | S | **3** | M0 | Chuỗi 1M số của mỗi stream khớp vector tham chiếu; thêm lần gọi ở stream A không đổi chuỗi stream B. |
| M-04 | M-01 | S | **4** | M0 | Bảng tick→(day,week,month,quarter) khớp expected cho 259.200 tick; cờ biên kỳ bật đúng 1 lần/kỳ. |
| M-05 | M-02 | M | **5** | M0 | Nạp bộ CSV mẫu không lỗi; 12 case CSV sai (thiếu cột, giá âm, BOM trỏ SKU không tồn tại) đều báo lỗi có dòng/cột. |
| M-06 | M-02, M-01 | **L** | **6** | M0 | Mỗi bút toán ∑Nợ=∑Có; `TrialBalance` cân sau 259.200 tick; cash từ ledger = cash tính độc lập bằng bộ cộng dồn kiểm tra. |
| M-28 | M-01, M-02, M-06 | M | **7** | M0 | Round-trip `save→load→hash` bằng nhau cho 50 state ngẫu nhiên; load save version N-1 qua migration cho hash đúng. |
| M-07 | M-05, M-02 | S | **8** | M1 | 3 case CM từ Kịch bản 1 cho đúng `+32.000 / -500 / +21.000`; `CommissionBase` đổi thì CM đổi đúng kỳ vọng. |
| M-08 | M-04, M-07, M-05 | **L** | **9** | M1 | Tổng khách/ngày nằm trong ±5% kỳ vọng trên 1000 seed; modifier mưa/giá/đối thủ có dấu đúng và đơn điệu. |
| M-09 | M-08, M-03 | **L** | **10** | M1 | FSM không có trạng thái kẹt (test exhaustive transition); tỷ lệ balk tăng đơn điệu theo độ dài hàng đợi. |
| M-11 | M-09, M-07 | M | **11** | M1 | Giỏ hàng hợp lệ 100%; stockout chặn bán; voucher/combo áp đúng; không bán quá tồn kho. |
| M-13 | M-05, M-06 | **L** | **12** | M1 | FIFO xuất đúng lô; hao hụt theo tier nhà cung cấp; DIO khớp công thức; hàng hết hạn bị hủy đúng ngày. |
| M-15 | M-13, M-06 | M | **13** | M1 | DPO=0/15/30 cho thời điểm chi tiền đúng ngày; cắt công nợ giữa kỳ tính lại đúng. |
| M-14 | M-13, M-15 | M | **14** | M1 | Reorder point sinh đơn đúng ngưỡng; nhận hàng tạo payable đúng kỳ hạn hợp đồng. |
| M-12 | M-11, M-06 | S | **15** | M1 | Tổng thu két = tổng tiền mặt tăng trong ledger cho kênh cash; `CashDrawerVariance` tái lập được. |
| M-16 | M-11, M-06 | M | **16** | M1 | Hoa hồng App khấu đúng base; DSO khớp; thu tiền đúng ngày đối soát; AR về 0 khi đóng kỳ. |
| M-21 | M-06, M-20 | M | **17** | M1 | Mỗi báo cáo drill-down về tập bút toán; tổng P&L = tổng projection ledger; 4 cấp kỳ không chồng lấn/thiếu ngày. |
| M-17 | M-04, M-05 | M | **18** | M2 | Giờ thực làm khớp roster; overtime vượt ngưỡng; no-show theo RNG lặp lại được. |
| M-18 | M-17, M-06 | M | **19** | M2 | Accrual theo ngày + chi trả kỳ lương = tổng chi phí lương tháng; bảo hiểm tính đúng %; largest-remainder không lệch đồng nào. |
| M-19 | M-06, M-02 | M | **20** | M2 | Bảng amortization dư nợ giảm dần khớp expected đến từng đồng; tổng lãi = tổng `InterestExpense` trong ledger. |
| M-20 | M-06, M-13, M-15, M-16, M-18, M-19 | **XL** | **21** | M2 | Mỗi công thức có ≥3 unit test (xem §9.2); KPI tính 2 đường (từ ledger và từ bộ đếm độc lập) phải khớp. |
| M-22 | M-20, M-06, M-19 | M | **22** | M2 | Reproduce đúng timeline Kịch bản 2: mất thanh khoản ngày 28; 7 ngày ân hạn đếm đúng; giá thanh lý trong [20%,30%]. |
| M-29 | tất cả Core | M | **23** | M2 | ReadModel là immutable (test reflection); patch-delta cho cùng kết quả như rebuild full. |
| M-30 | M-29 | **L** | **24** | M2/M3 | Smoke test UI: mọi field hiển thị có nguồn ReadModel (analyzer cấm biểu thức số học trong binder); snapshot test UI. |
| M-26 | M-02 | M | **25** | M3 | A* cho đường ngắn nhất xác định (tie-break theo node id); cùng layout → cùng đường mọi lần chạy. |
| M-10 | M-26, M-09 | **L** | **26** | M3 | Little's Law: L ≈ λ×W trong ±3% ở trạng thái dừng; thêm 1 nhân viên giảm wait đơn điệu; layout xa hơn → throughput thấp hơn. |
| M-27 | M-26 | M | **27** | M3 | Mọi layout hợp lệ sinh graph liên thông; layout chặn lối đi bị từ chối; `LayoutEfficiencyScore` đơn điệu theo tổng khoảng cách. |
| M-23 | M-03, M-08 | **L** | **28** | M4 | Cùng seed → cùng chuỗi biến cố; cooldown/điều kiện tiên quyết không bao giờ vi phạm (property test 10.000 lần). |
| M-24 | M-20, M-22 | **L** | **29** | M4 | Reproduce **từng con số** của 4 kịch bản gốc; mỗi bước công thức in ra khớp tài liệu nguồn. |
| M-25 | M-01, M-28 | **L** | **30** | M4 | Sandbox không làm đổi state chính (hash trước/sau bằng nhau); dự phóng với giả định "không đổi gì" = kết quả sim thật ±0. |
| M-31 | M-29, M-28 | M | **31** | M5 | Mọi lệnh console có test gọi được; dump CSV mở được bằng Excel/pandas, cột khớp schema. |
| M-32 | M-01 | S | **32** | M5 | Event buffer không mất dữ liệu khi offline; opt-out thì không gửi gì (test mạng). |

> **Lưu ý v0.2:** cột "Thứ tự build" trong bảng trên là thứ tự của v0.1. **Thứ tự chốt lại cho v0.2 nằm ở §4.5** — các module mạng (M-33..M-36) được đẩy lên M0 vì DEC-010 yêu cầu multiplayer-first, không gắn vào sau.

### 4.2b. Bảng B2 — Module online bổ sung

| Mã | Phụ thuộc | Phức tạp | Mốc | Tiêu chí "test được" |
| :--- | :--- | :---: | :---: | :--- |
| M-33 | M-01, M-06, M-28 | **L** | M0 | Kill -9 pod giữa tick ⇒ khởi động lại từ snapshot + WAL cho **đúng state hash**; graceful drain không mất command nào; 24h soak không rò rỉ bộ nhớ. |
| M-34 | M-33 | **L** | M0 | 60 client gửi đồng thời ⇒ total order xác định và tái lập được; retry cùng `idempotencyKey` áp dụng đúng 1 lần; command của company khác bị từ chối 100%. |
| M-36 | M-34 | M | M0 | Mất kết nối giữa lúc ký hợp đồng ⇒ không có trạng thái treo (§12.5); reconnect trong 120 s giữ nguyên session; routing đúng shard sau khi pod restart. |
| M-35 | M-34, M-29 | **XL** | M0 | Delta áp liên tiếp cho state **bằng** full rebuild (property test 10.000 bước); scope filter: fuzz test xác nhận không byte nào của company khác lọt ra; bandwidth ≤ ngân sách §15.3. |
| M-37 | M-06, M-39 | **XL** | M3 | Chuyển tiền/cổ phần giữa 2 company là nguyên tử (test chaos: kill giữa transaction); mọi hợp đồng cưỡng chế đúng điều khoản; **không** tồn tại chuỗi hành động nào tạo/xoá tiền (property test faucet/sink). |
| M-38 | M-08, M-07 | **XL** | M3 | Tổng lượng phân bổ = TAM (bảo toàn khối lượng, sai số 0); người bán rẻ hơn/gần hơn nhận nhiều hơn (đơn điệu); thêm người bán thứ N giảm sản lượng bình quân (test N = 1..20). |
| M-39 | M-37, M-06 | M | M4 | Vỡ nợ hạ score đúng công thức; cổng điều kiện hợp đồng lớn chặn đúng; score không thể tự nâng bằng giao dịch nội bộ cụm tài khoản (test với 5 tài khoản thông đồng). |
| M-40 | M-37, M-17, M-14 | **L** | M4 | Người chơi offline 7 ngày game: không phá sản nếu SOP hợp lý, không lãi hơn khi online (test cặp A/B); **không có** chuỗi hành động nào biến offline thành lợi thế kinh tế. |
| M-41 | M-38, M-37, M-39 | **XL** | M5 | Mọi vị thế luôn có chủ (property test: xoá ngẫu nhiên actor ⇒ NPC tiếp quản trong ≤1 ngày game); NPC chịu đúng ràng buộc tiền mặt như người chơi (không có ví vô hạn). |
| M-42 | M-09, M-10 | **XL** | M3 | **Bảo toàn khối lượng khi chuyển tầng**: tổng khách và tổng doanh thu của 1 ngày game sai lệch ≤ 0,5% giữa 3 tầng cho cùng seed; chuyển tầng giữa ngày không tạo nhảy số trong báo cáo. |
| M-43 | M-34, M-32 | **L** | M4 | 12 kịch bản cheat đã biết đều bị chặn (bảng §14.2); false positive ≤ 0,5% trên log playtest thật; rate limit không ảnh hưởng người chơi bình thường ở p99. |
| M-44 | M-20, M-06 | M | M3 | Cung tiền tính 2 đường (ledger và faucet−sink) phải khớp tuyệt đối; phát hiện được lạm phát nhân tạo trong soak test có chủ ý bơm tiền. |
| M-45 | M-06, M-21, M-37 | M | M4 | Báo cáo công khai khớp ledger thật; không có đường nào công khai báo cáo của company mình không sở hữu; số liệu đã công khai không sửa được hồi tố. |
| M-46 | M-22, M-38, M-06 | M | M5 | Phiên đấu giá kết thúc đúng luật (sealed-bid: người trả cao nhất thắng, tie-break theo thứ tự bid `Id`); tiền thắng giá bị trừ nguyên tử và tài sản chuyển chủ nguyên tử (không có trạng thái "đã trừ tiền nhưng chưa chuyển tài sản"); không bán được tài sản đang bị cầm cố/tranh chấp hợp đồng. |

### 4.3. Đồ thị phụ thuộc module

```mermaid
flowchart TD
    M02["M-02 MoneyMath"] --> M01["M-01 SimKernel"]
    M02 --> M03["M-03 Rng"]
    M02 --> M05["M-05 ConfigLoader"]
    M01 --> M04["M-04 Time"]
    M01 --> M06["M-06 Ledger"]
    M02 --> M06
    M06 --> M28["M-28 SaveLoad"]
    M05 --> M07["M-07 Pricing"]
    M04 --> M08["M-08 Demand"]
    M07 --> M08
    M08 --> M09["M-09 CustomerAgent"]
    M03 --> M09
    M09 --> M11["M-11 Order"]
    M11 --> M12["M-12 POS"]
    M11 --> M13["M-13 Inventory"]
    M13 --> M14["M-14 Procurement"]
    M14 --> M15["M-15 Payable"]
    M11 --> M16["M-16 Receivable"]
    M06 --> M15
    M06 --> M16
    M04 --> M17["M-17 StaffSched"]
    M17 --> M18["M-18 Payroll"]
    M06 --> M18
    M06 --> M19["M-19 Loan"]
    M06 --> M20["M-20 KpiEngine"]
    M13 --> M20
    M15 --> M20
    M16 --> M20
    M18 --> M20
    M19 --> M20
    M20 --> M21["M-21 Reporting"]
    M20 --> M22["M-22 Solvency"]
    M02 --> M26["M-26 Pathfinding"]
    M26 --> M27["M-27 LayoutEditor"]
    M26 --> M10b["M-10 QueueService"]
    M09 --> M10b
    M10b --> M11
    M03 --> M23["M-23 EventDirector"]
    M08 --> M23
    M20 --> M24["M-24 PostMortem"]
    M22 --> M24
    M28 --> M25["M-25 WhatIf"]
    M01 --> M25
    M21 --> M29["M-29 ReadModel"]
    M20 --> M29
    M29 --> M30["M-30 PresentationBridge"]
    M29 --> M31["M-31 DebugConsole"]
    M01 --> M32["M-32 Telemetry"]

    classDef found fill:#1f4f6f,stroke:#102c3e,color:#fff
    classDef econ fill:#1f6f54,stroke:#124634,color:#fff
    classDef world fill:#6f5a1f,stroke:#3e3210,color:#fff
    classDef out fill:#6f1f4f,stroke:#3e102c,color:#fff
    class M01,M02,M03,M04,M05,M28 found
    class M06,M07,M13,M14,M15,M16,M18,M19,M20,M21,M22 econ
    class M08,M09,M10b,M11,M12,M17,M23,M26,M27 world
    class M24,M25,M29,M30,M31,M32 out
```

**Đường găng (critical path):** `M-02 → M-01 → M-06 → M-13 → M-20 → M-21 → M-29`. Đây là chuỗi không thể song song hóa; mọi chậm trễ ở đây đẩy toàn bộ dự án. Hai module **XL** (`M-20 KpiEngine`, `M-23 EventDirector`) phải được chẻ thành sub-task theo từng công thức / từng kịch bản ngay ở sprint planning, không được để nguyên một ticket.

### 4.4. Đồ thị phụ thuộc lớp online

```mermaid
flowchart TD
    M33["M-33 ShardHost"] --> M34["M-34 CommandGateway"]
    M34 --> M36["M-36 SessionPresence"]
    M34 --> M35["M-35 ReadModelSync"]
    M29["M-29 ReadModel"] --> M35
    M06["M-06 Ledger"] --> M37["M-37 ContractEngine"]
    M39["M-39 Reputation/Trust"] --> M37
    M37 --> M39
    M08["M-08 Demand"] --> M38["M-38 MarketClearing"]
    M38 --> M08
    M37 --> M40["M-40 OfflineOps"]
    M17["M-17 StaffSched"] --> M40
    M38 --> M41["M-41 NpcFillDirector"]
    M37 --> M41
    M39 --> M41
    M09["M-09 CustomerAgent"] --> M42["M-42 AgentLOD"]
    M10["M-10 QueueService"] --> M42
    M34 --> M43["M-43 AntiCheatSentinel"]
    M32["M-32 Telemetry"] --> M43
    M20["M-20 KpiEngine"] --> M44["M-44 EconomyHealthMonitor"]
    M06 --> M44
    M06 --> M45["M-45 AuditedDisclosure"]
    M37 --> M45
    M22["M-22 Solvency"] --> M46["M-46 AuctionSystem"]
    M38 --> M46
    M06 --> M46

    classDef srv fill:#5c3a6e,stroke:#38234a,color:#fff
    classDef eco fill:#1f6f54,stroke:#124634,color:#fff
    class M33,M34,M35,M36,M43 srv
    class M37,M38,M39,M40,M41,M42,M44,M45,M46 eco
```

Lưu ý hai vòng phụ thuộc có chủ ý trong đồ thị trên — chúng là vòng **dữ liệu theo tick**, không phải vòng **biên dịch**:

* `M-38 MarketClearing ↔ M-08 DemandSystem`: MarketClearing cần giá/chất lượng của mọi người bán để phân bổ TAM, rồi Demand dùng kết quả phân bổ đó. Giải bằng luật §3.3: `MarketClearing` chạy **trước** `DemandSystem` trong cùng tick và đọc giá của **tick hiện tại** (đã được `PricingSystem` đóng băng), còn `DemandSystem` đọc phân bổ của MarketClearing trong cùng tick. Không có đọc ngược.
* `M-37 ContractEngine ↔ M-39 Reputation`: hợp đồng cần TrustScore làm điều kiện ký; việc thực hiện/vi phạm hợp đồng lại cập nhật TrustScore. Giải bằng: `ContractEngine` đọc TrustScore của **tick trước** (có comment `// reads previous-tick value by design`), `Reputation` chạy sau và ghi score mới.

### 4.5. Thứ tự build chốt lại (v0.2, multiplayer-first)

| Mốc | Thứ tự | Module | Lý do đặt ở mốc này |
| :--- | :--- | :--- | :--- |
| **M0** | 1–11 | M-02 MoneyMath → M-01 SimKernel → M-03 Rng → M-04 Time → M-05 ConfigLoader → M-06 Ledger → **M-33 ShardHost → M-34 CommandGateway → M-36 SessionPresence → M-35 ReadModelSync** → M-28 Snapshot/SaveLoad | DEC-010: đường ống mạng phải tồn tại **trước** khi có gameplay. M0 kết thúc bằng một shard chạy thật, 2 client kết nối, gửi command vô nghĩa và nhận delta — chưa có kinh tế nhưng đã có kiến trúc. |
| **M1** | 12–22 | M-07 Pricing → M-08 Demand → M-09 CustomerAgent → M-11 Order → M-13 Inventory → M-15 Payable → M-14 Procurement → M-12 POS → M-16 Receivable → M-21 Reporting → **M-31 DebugConsole** | Kinh tế một người bán, chạy qua hạ tầng server. DebugConsole lên sớm vì Tester cần nó từ lần bàn giao đầu. |
| **M2** | 23–30 | M-17 StaffSched → M-18 Payroll → M-19 Loan → M-20 KpiEngine → M-22 Solvency → M-29 ReadModel → M-30 PresentationBridge → M-32 Telemetry | Một quán đầy đủ + báo cáo 4 cấp. Telemetry lên đây vì tuning cân bằng cần dữ liệu thật từ playtest nội bộ. |
| **M3** | 31–37 | M-26 Pathfinding → M-10 QueueService → M-27 LayoutEditor → **M-38 MarketClearing → M-37 ContractEngine → M-42 AgentLOD → M-44 EconomyHealthMonitor** | Mốc bước ngoặt: từ 1 người bán sang **N người bán**. MarketClearing và ContractEngine là hai module XL, chiếm phần lớn M3. EconomyHealthMonitor lên đây theo cảnh báo §0.5. |
| **M4** | 38–43 | **M-39 Reputation/Trust → M-40 OfflineOps** → M-23 EventDirector → M-24 PostMortem → M-25 WhatIf → **M-43 AntiCheatSentinel** | Thị trường vốn + playtest 24 người. Offline ops và anti-cheat bắt buộc có trước khi mời người ngoài vào. |
| **M5** | 44–46 | **M-45 AuditedDisclosure → M-41 NpcFillDirector → M-46 AuctionSystem** | Thị trường mặt bằng/lao động mở cho người chơi; NPC Fill đầy đủ để shard ít người vẫn sống; Auction đóng vòng đời thanh lý/mặt bằng hết hạn đã có từ M2 (Solvency) và M3 (MarketClearing) nhưng chưa có cơ chế phân phối lại tài sản — đây là module lấp khoảng trống đó. |
| **M6** | — | Không module mới | Cân bằng kinh tế shard, chống lạm dụng, playtest 60 người, hardening. |

**Hai thay đổi quan trọng so với v0.1:**

1. **Bốn module mạng vào M0.** Đây là chi phí thẳng của DEC-010: M0 dài thêm ~3–4 tuần và kết thúc bằng một sản phẩm "không có gì để chơi". Đổi lại, ta không bao giờ phải viết lại Sim Core để nhồi multiplayer — việc đó thường tốn 3–6 tháng và là nguyên nhân chết của nhiều dự án cùng loại.
2. **`M-35 ReadModelSync` là module XL bị đánh giá thấp nhất.** Nó phải làm ba việc khó cùng lúc: scope filter theo quyền (R8), tính delta hiệu quả, và giữ bandwidth trong ngân sách với 60 client. Đề nghị phân bổ **2 người × 4 tuần** và viết property test delta-vs-full trước khi viết tối ưu.

---
## 5. MÔ HÌNH DỮ LIỆU

### 5.1. ERD

```mermaid
erDiagram
    COMPANY ||--o{ STORE : owns
    COMPANY ||--o{ LEDGER_EVENT : records
    COMPANY ||--o{ KPI_SNAPSHOT : measures
    COMPANY ||--o{ LOAN : borrows
    COMPANY ||--o{ EQUITY_STAKE : "issued to"
    COMPANY ||--|| OWNER_PROFILE : "run by"

    DISTRICT ||--o{ STORE : hosts
    DISTRICT ||--o{ DEMOGRAPHIC_PROFILE : describes
    DISTRICT ||--o{ LEASE : "has premises"

    STORE ||--|| LEASE : "rents under"
    STORE ||--|| LAYOUT : "arranged by"
    STORE ||--o{ EQUIPMENT : contains
    STORE ||--o{ STAFF_CONTRACT : employs
    STORE ||--o{ SHIFT : schedules
    STORE ||--o{ MENU_ITEM_PRICE : prices
    STORE ||--o{ INVENTORY_LOT : stocks
    STORE ||--o{ CUSTOMER_ORDER : fulfills
    STORE ||--o{ POS_TRANSACTION : "rings up"
    STORE ||--o{ PURCHASE_ORDER : issues

    LAYOUT ||--o{ LAYOUT_CELL : "made of"
    LAYOUT ||--o{ LAYOUT_NODE : "nav graph"
    EQUIPMENT }o--|| EQUIPMENT_SPEC : "instance of"
    EQUIPMENT ||--o{ DEPRECIATION_SCHEDULE : "amortized by"

    MENU_ITEM ||--o{ MENU_ITEM_PRICE : "priced per channel"
    MENU_ITEM ||--o{ BOM_LINE : "recipe"
    BOM_LINE }o--|| INGREDIENT : consumes
    INGREDIENT ||--o{ INVENTORY_LOT : "stored as"
    MENU_ITEM ||--o{ COMBO_COMPONENT : "bundled in"
    COMBO ||--o{ COMBO_COMPONENT : groups

    SUPPLIER ||--o{ SUPPLIER_CONTRACT : offers
    SUPPLIER_CONTRACT ||--o{ PURCHASE_ORDER : governs
    PURCHASE_ORDER ||--o{ PO_LINE : "has lines"
    PO_LINE }o--|| INGREDIENT : "orders"
    PURCHASE_ORDER ||--o| PAYABLE : creates

    SALES_CHANNEL ||--o{ CHANNEL_CONTRACT : "terms"
    CHANNEL_CONTRACT ||--o{ CUSTOMER_ORDER : "sold via"
    CUSTOMER_ORDER ||--o{ ORDER_LINE : "has lines"
    ORDER_LINE }o--|| MENU_ITEM : "sells"
    CUSTOMER_ORDER ||--o| RECEIVABLE : "may create"
    CUSTOMER_ORDER ||--o| POS_TRANSACTION : "may settle as"

    CUSTOMER_AGENT ||--o{ CUSTOMER_ORDER : places
    CUSTOMER_AGENT }o--|| PERSONA_ARCHETYPE : "typed as"
    CUSTOMER_AGENT ||--o{ REVIEW : writes

    STAFF_CONTRACT ||--o{ SHIFT : "assigned to"
    SHIFT ||--o{ TIMESHEET_ENTRY : "clocks"
    STAFF_CONTRACT ||--o{ PAYROLL_RUN_LINE : "paid in"
    PAYROLL_RUN ||--o{ PAYROLL_RUN_LINE : "contains"

    LOAN ||--o{ AMORT_SCHEDULE_LINE : "amortized by"

    LEDGER_EVENT ||--o{ JOURNAL_ENTRY : "materializes to"
    JOURNAL_ENTRY ||--|{ JOURNAL_LINE : "balanced by"
    JOURNAL_LINE }o--|| ACCOUNT : posts_to
    ACCOUNT ||--o{ ACCOUNT_BALANCE_PROJECTION : "projected as"

    SCENARIO ||--o{ SCENARIO_OPTION : offers
    SCENARIO_OPTION ||--o| PLAYER_DECISION : "chosen as"
    PLAYER_DECISION ||--o| POST_MORTEM_REPORT : "analyzed by"
    POST_MORTEM_REPORT ||--o{ POST_MORTEM_STEP : "explains via"

    COMMAND_JOURNAL_ENTRY }o--|| COMPANY : "issued for"
    SNAPSHOT }o--|| COMPANY : "captures"

    COMPANY {
        int    company_id PK
        string legal_name
        long   world_seed
        string ruleset_version
        long   cash_opening_vnd
        int    credit_score
        int    founded_tick
    }
    STORE {
        int  store_id PK
        int  company_id FK
        int  district_id FK
        int  opened_tick
        int  status "FitOut|Open|Closed|Liquidated"
        int  hygiene_score_bps
        int  reputation_bps
    }
    LEDGER_EVENT {
        long   event_id PK "monotonic, append-only"
        int    company_id FK
        int    tick "game tick"
        int    day_index
        string event_type
        string payload_json "chi tiet nghiep vu"
        string idempotency_key UK
        long   state_hash_before
    }
    JOURNAL_ENTRY {
        long   entry_id PK
        long   event_id FK
        int    tick
        string memo
        long   total_debit_vnd
        long   total_credit_vnd
    }
    JOURNAL_LINE {
        long entry_id FK
        int  line_no
        int  account_code FK
        long debit_vnd
        long credit_vnd
        int  cost_center "store/channel/sku dimension"
    }
    ACCOUNT {
        int    account_code PK
        string name_vi
        string type "Asset|Liability|Equity|Revenue|Expense"
        int    normal_side "1=Debit, -1=Credit"
        bool   is_cash_account
    }
    KPI_SNAPSHOT {
        int    company_id FK
        int    tick PK "time-series key"
        string period_kind "Day|Week|Month|Quarter"
        int    period_index
        long   revenue_vnd
        long   total_cm_vnd
        int    cm_ratio_bps
        long   fixed_cost_vnd
        long   bep_units
        long   bep_revenue_vnd
        int    dio_tenth_days
        int    dso_tenth_days
        int    dpo_tenth_days
        int    ccc_tenth_days
        long   ocf_vnd
        long   capex_vnd
        long   fcf_vnd
        long   net_burn_vnd
        int    runway_tenth_months
        long   opportunity_cost_vnd
        long   economic_profit_vnd
        long   cac_vnd
        long   ltv_vnd
        int    ltv_cac_ratio_bps
        int    dol_bps
        int    roic_bps
        int    wacc_bps
        int    burn_multiple_bps
        long   enterprise_value_vnd
    }
    INVENTORY_LOT {
        long lot_id PK
        int  store_id FK
        int  ingredient_id FK
        long qty_milli "mg hoac ml"
        long unit_cost_vnd_per_kilo
        int  received_tick
        int  expiry_tick
        int  received_order "FIFO tie-break"
    }
    MENU_ITEM_PRICE {
        int store_id FK
        int menu_item_id FK
        int channel_id FK
        long list_price_vnd
        int  discount_bps
        int  effective_from_tick
    }
    CHANNEL_CONTRACT {
        int  contract_id PK
        int  channel_id FK
        int  commission_bps
        int  commission_base "0=ListPrice, 1=NetPrice"
        int  settlement_period_days "nguon cua DSO"
        int  packaging_cost_vnd
        int  valid_from_tick
        int  valid_to_tick
    }
    SUPPLIER_CONTRACT {
        int  contract_id PK
        int  supplier_id FK
        int  quality_tier
        int  price_index_bps
        int  dpo_days
        int  spoilage_rate_bps
        int  min_order_vnd
        int  valid_from_tick
    }
    LOAN {
        int  loan_id PK
        int  company_id FK
        long principal_vnd
        int  annual_rate_bps
        int  term_months
        int  kind "Term|Overdraft|LoanShark"
        int  disbursed_tick
        long outstanding_vnd
    }
    COMMAND_JOURNAL_ENTRY {
        long seq_no PK
        int  tick
        string command_type
        string payload_msgpack
    }
    SNAPSHOT {
        long snapshot_id PK
        int  tick
        string ruleset_version
        long state_hash
        int  byte_size
        string storage_kind "Memory|Disk|Milestone"
    }
```

### 5.2. Kiểu dữ liệu tiền tệ

```csharp
// CapitalPulse.Sim/Primitives/Money.cs
namespace CapitalPulse.Sim.Primitives;

/// <summary>
/// Tien VND. Don vi noi bo: 1 dong (khong co phan thap phan, vi VND khong dung xu).
/// Bat buon dung struct readonly de khong cap phat heap va khong bi mutate ngam.
/// </summary>
[MessagePackObject]
public readonly struct Money : IEquatable<Money>, IComparable<Money>
{
    [Key(0)] public readonly long Vnd;

    private Money(long vnd) => Vnd = vnd;

    public static readonly Money Zero = new(0);
    public static Money FromVnd(long vnd) => new(vnd);

    /// <summary>Chi dung o bien he thong (nhap lieu CSV cua BA). Nem neu khong phai so nguyen.</summary>
    public static Money Parse(string s) => new(long.Parse(s, CultureInfo.InvariantCulture));

    // --- Phep toan an toan: cong/tru khong bao gio tran im lang ---
    public static Money operator +(Money a, Money b) => new(checked(a.Vnd + b.Vnd));
    public static Money operator -(Money a, Money b) => new(checked(a.Vnd - b.Vnd));
    public static Money operator -(Money a)          => new(checked(-a.Vnd));

    /// <summary>Nhan voi so luong nguyen (vd: 9.000 ly).</summary>
    public static Money operator *(Money a, long qty) => new(checked(a.Vnd * qty));

    /// <summary>KHONG co operator / va KHONG co operator * voi double. Chia phai goi ham co Rounding.</summary>
    public Money DivideBy(long divisor, Rounding mode) => new(IntMath.Div(Vnd, divisor, mode));

    /// <summary>Ap ty le basis point, tinh o 128-bit roi lam tron theo mode.</summary>
    public Money ApplyRate(Rate rate, Rounding mode) => new(IntMath.MulDiv(Vnd, rate.Bps, 10_000, mode));

    public bool IsZero     => Vnd == 0;
    public bool IsNegative => Vnd < 0;

    public int CompareTo(Money o) => Vnd.CompareTo(o.Vnd);
    public bool Equals(Money o)   => Vnd == o.Vnd;
    public override int GetHashCode() => Vnd.GetHashCode();

    /// <summary>CHI de debug/log. UI dung ILocalizedMoneyFormatter.</summary>
    public override string ToString() => Vnd.ToString("N0", CultureInfo.InvariantCulture);
}

/// <summary>Ty le theo basis point: 1 bps = 0,01%. 2500 = 25,00%.</summary>
[MessagePackObject]
public readonly struct Rate
{
    [Key(0)] public readonly int Bps;
    private Rate(int bps) => Bps = bps;
    public static Rate FromBps(int bps)      => new(bps);
    public static Rate FromPercent(int pct)  => new(checked(pct * 100));
    public static readonly Rate Zero = new(0);
    public static readonly Rate OneHundredPercent = new(10_000);
}

public enum Rounding
{
    HalfAwayFromZero,  // mac dinh cho tien
    Floor,             // so luong, so ngay
    Ceil,              // BEP san luong, so ca can thiet
    Truncate           // chi dung khi ke toan yeu cau cat bo
}
```

**Vì sao `long` mà không `decimal`:**

| Tiêu chí | `long` (chọn) | `decimal` |
| :--- | :--- | :--- |
| Determinism cross-platform | Tuyệt đối (số nguyên IEEE-độc lập) | Tốt, nhưng phép chia có thể khác nhau về scale |
| Hiệu năng | ~1 chu kỳ CPU, blittable, serialize thẳng | 10–20× chậm hơn, 16 byte, không blittable |
| Serialize vào snapshot | `BitConverter`, không cấp phát | Phức tạp hơn |
| Giới hạn | `long.MaxValue` ≈ 9,22 × 10^18 đ = **9,22 tỷ tỷ đồng**, dư sức cho game | — |
| Nhược điểm | Phải tự quản lý làm tròn mọi phép chia | Tự xử lý thập phân |

Nhược điểm của `long` được xử lý bằng cách **cấm `operator /`** — mọi phép chia buộc phải nêu `Rounding`. Đây là một đặc tính, không phải bất tiện: nó buộc mỗi công thức tài chính phải khai báo chính sách làm tròn của mình ngay tại chỗ, và chính sách đó review được.

### 5.3. Event sourcing cho Ledger

Ba tầng, phân biệt rõ:

```mermaid
flowchart LR
    subgraph W["1. WRITE — bat bien, append-only"]
        LE["LedgerEvent<br/>su kien nghiep vu<br/>'ban 5 combo qua GrabFood'"]
        JE["JournalEntry + JournalLine<br/>but toan ke toan double-entry"]
        LE --> JE
    end
    subgraph P["2. PROJECTION — tai tao duoc, co the xoa"]
        AB["AccountBalance<br/>so du tung tai khoan tung ngay"]
        AR["AR / AP aging"]
        INV["InventoryValue"]
        PL["P&L, CashFlow, BalanceSheet"]
        JE --> AB --> PL
        JE --> AR
        JE --> INV
    end
    subgraph R["3. READ MODEL — cho UI, immutable snapshot"]
        RM["DailyPosRM / MonthlyPnlRM / KpiDashboardRM"]
        PL --> RM
        AR --> RM
        INV --> RM
    end
```

**Nguyên tắc:** tầng 1 là **nguồn sự thật duy nhất**. Tầng 2 và 3 có thể bị xóa và dựng lại hoàn toàn từ tầng 1 bất cứ lúc nào (`LedgerRebuilder.RebuildAll()`), và **có test kiểm tra điều đó** (`ProjectionRebuildEqualityTest`). Nếu một con số trên báo cáo sai, ta không "sửa con số" — ta sửa logic projection rồi rebuild, hoặc ghi một bút toán điều chỉnh mới. Không bao giờ UPDATE/DELETE trên tầng 1.

**Schema SQL (Phase 1 local SQLite / Phase 3 PostgreSQL — cùng DDL):**

```sql
-- ===== TANG 1: BAT BIEN =====
CREATE TABLE ledger_event (
    event_id         BIGSERIAL PRIMARY KEY,
    company_id       INTEGER NOT NULL,
    tick             INTEGER NOT NULL,
    day_index        INTEGER NOT NULL,
    event_type       TEXT    NOT NULL,     -- 'SaleViaApp', 'GoodsReceived', 'PayrollAccrued', ...
    payload          JSONB   NOT NULL,     -- chi tiet nghiep vu, de truy nguyen
    idempotency_key  TEXT    NOT NULL,     -- '{tick}:{system}:{entityId}:{seq}'
    created_tick     INTEGER NOT NULL,
    CONSTRAINT uq_ledger_idem UNIQUE (company_id, idempotency_key)
) PARTITION BY RANGE (day_index);          -- partition theo thang game

CREATE TABLE journal_entry (
    entry_id         BIGSERIAL PRIMARY KEY,
    event_id         BIGINT  NOT NULL REFERENCES ledger_event(event_id),
    company_id       INTEGER NOT NULL,
    tick             INTEGER NOT NULL,
    memo             TEXT    NOT NULL,
    total_debit_vnd  BIGINT  NOT NULL,
    total_credit_vnd BIGINT  NOT NULL,
    -- BAT BIEN CUNG MUC DATABASE, khong chi trong code:
    CONSTRAINT ck_entry_balanced CHECK (total_debit_vnd = total_credit_vnd),
    CONSTRAINT ck_entry_nonzero  CHECK (total_debit_vnd > 0)
);

CREATE TABLE journal_line (
    entry_id     BIGINT  NOT NULL REFERENCES journal_entry(entry_id),
    line_no      SMALLINT NOT NULL,
    account_code INTEGER NOT NULL REFERENCES account(account_code),
    debit_vnd    BIGINT  NOT NULL DEFAULT 0,
    credit_vnd   BIGINT  NOT NULL DEFAULT 0,
    store_id     INTEGER,                  -- cost center dimension
    channel_id   INTEGER,
    menu_item_id INTEGER,
    PRIMARY KEY (entry_id, line_no),
    CONSTRAINT ck_line_one_side CHECK (
        (debit_vnd > 0 AND credit_vnd = 0) OR (credit_vnd > 0 AND debit_vnd = 0)
    )
);
-- Khong co trigger UPDATE/DELETE. Quyen cua app user chi la INSERT + SELECT.
REVOKE UPDATE, DELETE ON ledger_event, journal_entry, journal_line FROM app_user;

-- ===== TANG 2: PROJECTION (co the DROP va rebuild) =====
CREATE TABLE account_balance_daily (
    company_id    INTEGER NOT NULL,
    day_index     INTEGER NOT NULL,
    account_code  INTEGER NOT NULL,
    opening_vnd   BIGINT  NOT NULL,
    debit_vnd     BIGINT  NOT NULL,
    credit_vnd    BIGINT  NOT NULL,
    closing_vnd   BIGINT  NOT NULL,
    PRIMARY KEY (company_id, day_index, account_code)
);
CREATE INDEX ix_abd_account ON account_balance_daily (company_id, account_code, day_index);
```

### 5.4. Schema KpiSnapshot (time-series)

```sql
CREATE TABLE kpi_snapshot (
    company_id             INTEGER NOT NULL,
    tick                   INTEGER NOT NULL,
    period_kind            SMALLINT NOT NULL,   -- 1=Day 2=Week 3=Month 4=Quarter
    period_index           INTEGER NOT NULL,
    ruleset_version        TEXT    NOT NULL,    -- de biet snapshot nay tinh theo luat nao

    revenue_vnd            BIGINT NOT NULL,
    revenue_deduction_vnd  BIGINT NOT NULL,     -- giam gia, voucher
    cogs_vnd               BIGINT NOT NULL,
    variable_cost_vnd      BIGINT NOT NULL,     -- COGS + bao bi + hoa hong + thuong/don
    total_cm_vnd           BIGINT NOT NULL,
    cm_ratio_bps           INTEGER NOT NULL,
    units_sold             BIGINT NOT NULL,
    cm_per_unit_vnd        BIGINT NOT NULL,
    fixed_cost_vnd         BIGINT NOT NULL,     -- thue + luong cung + khau hao + lai vay
    bep_units              BIGINT NOT NULL,
    bep_revenue_vnd        BIGINT NOT NULL,
    ebit_vnd               BIGINT NOT NULL,
    net_income_vnd         BIGINT NOT NULL,
    dol_bps                INTEGER,             -- NULL khi EBIT = 0

    dio_tenth_days         INTEGER NOT NULL,
    dso_tenth_days         INTEGER NOT NULL,
    dpo_tenth_days         INTEGER NOT NULL,
    ccc_tenth_days         INTEGER NOT NULL,
    working_capital_vnd    BIGINT NOT NULL,

    ocf_vnd                BIGINT NOT NULL,
    capex_vnd              BIGINT NOT NULL,
    fcf_vnd                BIGINT NOT NULL,
    net_burn_vnd           BIGINT NOT NULL,
    cash_balance_vnd       BIGINT NOT NULL,
    runway_tenth_months    INTEGER,             -- NULL khi net_burn <= 0 (khong dot tien)

    opportunity_cost_vnd   BIGINT NOT NULL,
    economic_profit_vnd    BIGINT NOT NULL,

    new_customers          INTEGER NOT NULL,
    marketing_spend_vnd    BIGINT NOT NULL,
    cac_vnd                BIGINT,              -- NULL khi new_customers = 0
    aov_vnd                BIGINT NOT NULL,
    purchase_freq_centi    INTEGER NOT NULL,    -- lan/thang x100
    lifespan_tenth_months  INTEGER NOT NULL,
    ltv_vnd                BIGINT,
    ltv_cac_ratio_bps      INTEGER,
    cac_payback_tenth_mo   INTEGER,

    nopat_vnd              BIGINT NOT NULL,
    invested_capital_vnd   BIGINT NOT NULL,
    roic_bps               INTEGER,
    wacc_bps               INTEGER NOT NULL,
    burn_multiple_bps      INTEGER,
    enterprise_value_vnd   BIGINT,              -- chi tinh o period_kind = Quarter

    PRIMARY KEY (company_id, period_kind, period_index)
);

-- Phase 3: hypertable Timescale
SELECT create_hypertable('kpi_snapshot', 'tick', chunk_time_interval => 43200);
```

Ghi chú thiết kế quan trọng:

* **Mọi KPI dẫn xuất được lưu kèm cả tử số và mẫu số.** Ví dụ lưu cả `new_customers` và `marketing_spend_vnd` bên cạnh `cac_vnd`. Lý do: để Post-Mortem và Tester **đối chiếu lại phép tính** mà không phải truy ngược ledger, và để khi công thức thay đổi ta recompute được từ snapshot cũ.
* **KPI không xác định được lưu `NULL`, không lưu `0`.** `runway` khi dòng tiền dương là "vô hạn", không phải 0. `ROIC` khi `invested_capital = 0` là không xác định. Trộn lẫn hai khái niệm này là nguồn bug và nguồn gây hiểu sai cho người chơi. UI phải hiển thị `—` hoặc `∞`, không hiển thị `0`.
* **`ruleset_version` trong mỗi hàng**: sau khi balance thay đổi, biểu đồ lịch sử sẽ có hai đoạn tính theo hai luật khác nhau. Phải biết để không so sánh sai.

### 5.5. Định dạng save game và chiến lược migration

> **Cập nhật v0.2.** Trong chế độ online **không có save game của người chơi** — state thuộc shard, người chơi chỉ "rời đi và quay lại". Định dạng `.cpsave` dưới đây vẫn giữ nguyên và vẫn quan trọng, nhưng đổi vai: nó là (a) **snapshot của shard** để hồi phục pod, (b) **state của chế độ tập lái** offline, (c) **replay bundle** cho QA và bug report. Lợi ích an ninh đi kèm: xoá hẳn mặt tấn công "sửa file save" (§14.2, CHEAT-07). Trong snapshot shard, trường `company_id` phân vùng dữ liệu nhiều người chơi — xem §13.1.

**Layout file `.cpsave`:**

```
+--------------------------------------------------------------+
| HEADER (khong nen, 128 byte, doc duoc khong can giai nen)    |
|   magic            : "CPS3" (4 byte)                         |
|   formatVersion    : uint16   -- version cua CAU TRUC file   |
|   stateVersion     : uint16   -- version cua WorldState      |
|   rulesetVersion   : char[32] -- hash cua bo CSV config      |
|   buildVersion     : char[16] -- '1.2.3+abc1234'             |
|   worldSeed        : uint64                                  |
|   tick             : uint32                                  |
|   stateHash        : uint64                                  |
|   compression      : uint8    -- 0=none 1=LZ4                |
|   bodyLength       : uint32                                  |
|   bodyCrc32        : uint32                                  |
|   savedAtUtcUnix   : int64    -- CHI de hien thi, khong vao sim|
+--------------------------------------------------------------+
| BODY (LZ4, MessagePack)                                      |
|   [0] WorldState        -- entity, RNG streams, tick, config refs
|   [1] LedgerDelta       -- journal entry ke tu milestone snapshot
|   [2] MilestoneSnapshots-- snapshot dau moi thang (de xem bao cao cu)
|   [3] CommandJournal    -- toan bo command (cho replay/bug report)
|   [4] KpiSnapshots      -- time-series da tinh
|   [5] PlayerPrefs       -- cai dat khong anh huong sim
+--------------------------------------------------------------+
```

**Ước lượng kích thước sau 6 tháng game:** WorldState ~300 KB; CommandJournal (ước 3.000–8.000 command) ~200–600 KB; LedgerDelta (ước 150.000–400.000 journal line) ~6–18 MB chưa nén, ~1,5–4 MB sau LZ4; KpiSnapshots ~200 KB. **Tổng ~3–6 MB.** Hoàn toàn chấp nhận được. Nếu vượt 20 MB, chuyển LedgerDelta sang "nén theo tháng + chỉ giữ 3 tháng chi tiết, các tháng cũ giữ ở mức tổng hợp ngày" (đã có đường đi, chưa cần làm ở Phase 1).

**Chiến lược versioning — ba số version độc lập, đừng gộp:**

| Version | Đổi khi nào | Quy tắc tương thích |
| :--- | :--- | :--- |
| `formatVersion` | Đổi cấu trúc file (thêm/bỏ section, đổi nén) | Reader phải đọc được **mọi** version cũ ≥ 1. Không bao giờ bỏ. |
| `stateVersion` | Đổi schema `WorldState` (thêm field, đổi nghĩa field, đổi id) | Chuỗi migration `N → N+1` tuần tự. |
| `rulesetVersion` | Đổi số liệu trong CSV config (giá, hệ số, kịch bản) | **Không migrate.** Save vẫn load được nhưng được đánh dấu `RulesetDrift` và replay/golden-master bị vô hiệu. |

**Migration chain:**

```csharp
public interface ISaveMigration
{
    int FromVersion { get; }                      // migrate N -> N+1
    MigrationResult Apply(SaveDocument doc);      // doc la cay MessagePack da parse, con "long"
}

// Dang ky tuan tu, chay noi tiep: 3 -> 4 -> 5 -> ... -> Current
public sealed class Migration_003_to_004_AddOverdraftFacility : ISaveMigration
{
    public int FromVersion => 3;
    public MigrationResult Apply(SaveDocument doc)
    {
        // Field moi: hanh muc thau chi. Save cu khong co -> mac dinh 0, chua kich hoat.
        doc.Company["overdraftLimitVnd"] = 0L;
        doc.Company["overdraftDrawnVnd"] = 0L;
        // Loan cu khong co 'kind' -> suy ra la Term loan.
        foreach (var loan in doc.Loans) loan["kind"] ??= (int)LoanKind.Term;
        return MigrationResult.Ok(warnings: ["Hạn mức thấu chi đặt về 0 cho save cũ."]);
    }
}
```

Luật migration (bắt buộc, có test):

1. **Mỗi lần bump `stateVersion` phải kèm 1 class migration + 1 file save mẫu trong `tests/fixtures/saves/v{N}.cpsave`.** Test `AllLegacySavesLoadable` load **tất cả** file mẫu từ v1 đến hiện tại và kiểm tra: load không throw, `TrialBalance` cân, sim chạy thêm được 1440 tick.
2. **Migration chỉ được thêm/điền giá trị mặc định an toàn, không được "đoán" số tiền.** Nếu một thay đổi không migrate được không mất mát, save cũ bị từ chối với thông báo rõ ràng chứ không load ra state sai. Nguyên tắc: thà không load được còn hơn load ra một doanh nghiệp có sổ sách lệch.
3. **Ledger không bao giờ bị migration viết lại.** Nếu phải sửa cách ghi bút toán, ta thêm **phiên bản projection** mới và rebuild từ `ledger_event` — chính là lý do tầng 1 lưu `payload` nghiệp vụ đầy đủ thay vì chỉ lưu bút toán đã thành hình.
4. Trước khi migrate, ghi file `.cpsave.bak` của bản gốc.

---
## 6. THIẾT KẾ LEDGERSYSTEM DOUBLE-ENTRY (MỨC CODE)

### 6.1. Hệ thống tài khoản (Chart of Accounts)

Bám theo khung Thông tư 200/VAS để người chơi học được kiến thức dùng được ngoài đời, nhưng rút gọn còn ~30 tài khoản cho MVP.

```csharp
public enum AccountCode
{
    // ===== TAI SAN (Asset) — normal side: Debit =====
    Cash                   = 1111,  // Tien mat tai ket
    BankDeposit            = 1121,  // Tien gui ngan hang
    ArAppDelivery          = 1311,  // Phai thu — ung dung giao hang
    ArB2bCustomer          = 1312,  // Phai thu — khach doanh nghiep
    PrepaidRent            = 1421,  // Tien thue tra truoc
    RentDeposit            = 2441,  // Tien coc mat bang (dai han)
    InventoryRaw           = 1561,  // Nguyen lieu ton kho
    InventoryPackaging     = 1562,  // Bao bi
    FixedAssetEquipment    = 2111,  // TSCD — thiet bi
    FixedAssetFitOut       = 2112,  // TSCD — xay dung/noi that
    AccumDepreciation      = 2141,  // Khau hao luy ke (contra-asset, normal side Credit)

    // ===== NO PHAI TRA (Liability) — normal side: Credit =====
    ApSupplier             = 3311,  // Phai tra nguoi ban
    AccruedPayroll         = 3341,  // Phai tra nguoi lao dong
    AccruedSocialInsurance = 3383,  // Bao hiem phai tra
    AccruedUtilities       = 3351,  // Dien nuoc phai tra
    ShortTermLoan          = 3411,  // Vay ngan han
    OverdraftFacility      = 3412,  // Thau chi
    LoanSharkDebt          = 3418,  // Vay nong
    AccruedInterest        = 3352,  // Lai vay phai tra
    TaxPayable             = 3331,  // Thue phai tra

    // ===== VON CHU SO HUU (Equity) — normal side: Credit =====
    OwnerCapital           = 4111,  // Von gop chu so huu
    InvestorCapital        = 4112,  // Von gop nha dau tu
    RetainedEarnings       = 4211,  // Loi nhuan giu lai
    DividendPaid           = 4212,  // Co tuc da chia (contra-equity)

    // ===== DOANH THU (Revenue) — normal side: Credit =====
    RevenueDineIn          = 5111,  // Doanh thu tai quan
    RevenueTakeaway        = 5112,  // Doanh thu mang di
    RevenueAppDelivery     = 5113,  // Doanh thu kenh App
    RevenueB2b             = 5114,  // Doanh thu B2B
    SalesDiscount          = 5211,  // Giam gia hang ban (contra-revenue)
    OtherIncome            = 7111,  // Thu nhap khac (thanh ly tai san...)

    // ===== CHI PHI (Expense) — normal side: Debit =====
    Cogs                   = 6321,  // Gia von hang ban
    PackagingExpense       = 6322,  // Chi phi bao bi
    SpoilageExpense        = 6323,  // Hao hut/hu hong
    ChannelCommission      = 6412,  // Hoa hong App  <-- BIEN PHI, vao CM
    PaymentProcessingFee   = 6413,  // [MOI v0.9.1] Phi xu ly thanh toan/nen tang giao hang (mu_pay x eta_cashless x p)  <-- BIEN PHI, vao CM
    ShippingExpenseMerchant= 6414,  // [MOI v0.9.1] Chi phi van chuyen quan tu chiu (sigma_merchant x Fee_ship)  <-- BIEN PHI, vao CM
    MarketingExpense       = 6418,  // Quang cao, voucher
    RentExpense            = 6427,  // Tien thue mat bang  <-- DINH PHI
    PayrollExpenseFixed    = 6421,  // Luong cung  <-- DINH PHI
    PayrollExpenseVariable = 6423,  // Luong gio part-time  <-- MIXED/STEP-FIXED (sua Vong 2, xem §6.1 duoi)
    SocialInsuranceExpense = 6424,  // Bao hiem
    DepreciationExpense    = 6425,  // Khau hao  <-- DINH PHI
    UtilitiesExpense       = 6428,  // Dien nuoc
    MaintenanceExpense     = 6429,  // Sua chua thiet bi
    InterestExpense        = 6351,  // Lai vay  <-- FINANCING, KHONG thuoc FC_opex (sua Vong 2, xem §6.1 duoi)
    OtherExpense           = 8111,  // Chi phi khac (lo thanh ly...)
}
```

**[MỚI v0.9.1, chính thức hóa]** `PaymentProcessingFee=6413` và `ShippingExpenseMerchant=6414` **không phải** tài khoản mới ngoài phạm vi: đây là 2 số hạng đã có trong công thức $CM_{ch}$ tách theo kênh (`01_economic_model_spec.md` §17.2, Brief #07/DEC-084) — $\mu_{pay}\times\eta_{cashless}\times p$ (phí quẹt thẻ/nền tảng khi khách trả không tiền mặt) và $\sigma_{merchant}\times Fee_{ship}$ (phần phí vận chuyển quán tự chịu theo tỷ trọng đồng chi trả) — mà trước v0.9.1 chưa có `AccountCode` riêng trong bảng này, nên Tech Lead đã tạm gán mã số khi code `LedgerSystem` (xem XML doc `src/CapitalPulse.Sim/Domain/Ledger/AccountCode.cs`). Cả hai cùng `Behavior = Variable` (vào CM), cùng nhóm 641x "Chi phí bán hàng" với `ChannelCommission` — đặt số 6413/6414 ngay sau 6412 là đúng quy ước đánh số liên tiếp trong nhóm, không đụng mã nào đã dùng (khoảng 6413–6417 trống trước khi gặp `MarketingExpense=6418`).

**Phân loại biến phí / định phí nằm trong metadata tài khoản, không hard-code trong KpiEngine:**

```csharp
public sealed record AccountMeta(
    AccountCode  Code,
    string       NameVi,
    AccountType  Type,          // Asset | Liability | Equity | Revenue | Expense
    int          NormalSide,    // +1 = Debit, -1 = Credit
    CostBehavior Behavior,      // Variable | Fixed | NotApplicable  <-- nguon cua CM & BEP
    bool         IsCashAccount, // de dung OCF truc tiep
    bool         IsContra,
    bool         IsPledgeable = false,   // MOI v0.4, DEC-054: tai san nay co the lam the chap khong
    int          DefaultLtvBps = 0);     // MOI v0.4, DEC-055: LTV mac dinh (phan muoi nghin), 0 neu IsPledgeable=false

public enum CostBehavior { NotApplicable = 0, Variable = 1, Fixed = 2, Mixed = 3, Financing = 4 }
```

**[MỚI v0.4, DEC-054/055]** Hai trường `IsPledgeable`/`DefaultLtvBps` xác nhận ngắn gọn gate G2 (`ILoanEligibilityCheck.CheckG2`, §7.2.1) có chỗ đứng trong Chart of Accounts, không phải một khái niệm ngoài sổ sách: `FixedAssetFitOut` (bất động sản/mặt bằng mua đứt) và `FixedAssetEquipment` đã khấu hao dưới một ngưỡng (ví dụ `AccumDepreciation/GiaTriGoc < 50%` — cần Chuyên gia Kinh tế xác nhận ngưỡng) được đánh `IsPledgeable = true`; cổ phần công ty khác nắm giữ (chưa có `AccountCode` riêng ở MVP — ghi tạm qua `InvestorCapital` phía công ty được góp, cần Senior BA/Economist xác nhận có cần tách `AccountCode` riêng "EquityHeldInOtherCompany" ở phía người nắm giữ hay không, hiện chưa có). `DefaultLtvBps` lấy từ cấu hình (CSV, §1.4 `PE4`) theo loại tài sản, **không hard-code trong `LoanSystem`** — cùng nguyên tắc với `CostBehavior` ở trên. Một tài sản đã bị `CollateralLock` cho khoản vay đang hoạt động không được dùng làm thế chấp lần hai (kiểm tra ở `CheckG2`, không ở đây) — đây là lý do `AccountMeta` chỉ trả lời "tài sản NÀY có đủ điều kiện làm thế chấp theo LOẠI", còn "tài sản CỤ THỂ này có đang bị cầm cố" là state runtime theo từng `AssetId`, nằm ở `LoanSystem`/`WorldState`, không nằm ở metadata tĩnh.

Nhờ vậy, `KpiEngine` tính Contribution Margin bằng cách gom theo `Behavior == Variable`, và tính `FC_opex` (định phí **vận hành**, dùng cho `BEP_EBIT`) bằng cách gom theo `Behavior == Fixed`. Thêm một loại chi phí mới chỉ cần khai báo đúng `Behavior` — không phải sửa công thức. Đây là nơi Chuyên gia Kinh tế phải xác nhận từng dòng (§13.1).

**Sửa Vòng 2 (Cross-Review), theo phát hiện của Chuyên gia Kinh tế ở `01_economic_model_spec.md` §6 #1/#3:**

* **`InterestExpense` đổi từ `Fixed` sang `Behavior = Financing`** (giá trị enum mới, không trộn vào `Fixed`). Lý do: §6 #1/#3 của `01_economic_model_spec.md` chỉ rõ kịch bản gốc "gộp lãi vay vào định phí" là **sai một phần** — nó trộn hòa vốn hoạt động với hòa vốn tài chính, và 3 ngưỡng $BEP_{EBIT}/BEP_{EBT}/BEP_{cash}$ lệch nhau tới hàng trăm ly/tháng nếu tính nhầm. Nếu `InterestExpense` vẫn mang `Behavior = Fixed`, nó sẽ bị `KpiEngine` cộng thẳng vào `FC_opex` khi gom `Behavior == Fixed`, làm `BEP_EBIT` tính ra **chính là** `BEP_EBT` — đúng lỗi mà Economist vừa cảnh báo. Với `Behavior = Financing`:
  * `FC_opex = Σ(Behavior == Fixed)` — **không** còn chứa `InterestExpense` → `BEP_EBIT = FC_opex / CM` đúng công thức §6 #1.
  * `BEP_EBT = (FC_opex + Σ(Behavior == Financing)) / CM` — `KpiEngine` cộng riêng nhóm `Financing` ở bước này, không gộp chung với `Fixed`.
  * `BEP_cash = (FC_opex + TraGoc + Σ(Behavior == Financing) − Σ(Behavior == Fixed thuộc Khấu hao)) / CM` theo đúng công thức §6 #1 (trừ `DepreciationExpense`, cộng trả gốc — hai khoản này không nằm trong Chart of Accounts dưới dạng "chi phí" nên `KpiEngineSystem` lấy trực tiếp từ `AmortSchedule` (M-19), không qua `CostBehavior`).
  * `DOL = Total CM / EBIT` (§6 #6 của Economist) tiếp tục dùng `EBIT` tính từ `FC_opex` **không có** lãi vay — nhất quán tự động vì `Financing` đã tách khỏi `Fixed` ngay ở nguồn, không cần sửa công thức `DOL` riêng.
  * Due diligence (`AuditedDisclosure`, M-45) phải hiển thị đồng thời cả 3 `BEP` (chặn E-11 — gộp lãi vay để BEP trông thấp hơn khi gọi vốn) — `KpiSnapshot` (§5.4) cần cả 3 trường `BepEbit`/`BepEbt`/`BepCash`, không chỉ 1.

* **`PayrollExpenseVariable` đổi từ `Variable` sang `Behavior = Mixed`.** Lý do: lương giờ part-time biến đổi theo **ca** (một khối chi phí cố định trong phạm vi 1 ca khi đã lên lịch ở M-17 `StaffSchedulingSystem`), không biến đổi liên tục theo từng đơn hàng như `Cogs`/`ChannelCommission` — gán `Variable` sẽ khiến `KpiEngine` cộng nó vào tử số "biến phí/đơn vị" của `CM` như thể mỗi ly bán thêm kéo theo lương tăng tức thì, điều này sai vì lương ca đã chốt từ đầu ca bất kể bán được bao nhiêu ly trong ca đó. Cách `KpiEngine` xử lý `Mixed`: **không** gộp vào `CM` theo đơn vị sản phẩm; `PayrollExpenseVariable` được cộng vào `FC_opex` theo **từng kỳ tính KPI** (ngày/tuần) bằng tổng giờ công đã lên ca × đơn giá — tức là "cố định trong kỳ ngắn, biến đổi giữa các kỳ theo quyết định lên ca của người chơi" (step-fixed), khớp đúng cách `M-17`/`M-18` đã mô tả ở §4.1 (`HoursWorked` → `PayrollAccrualIntent` theo ngày). `BEP_EBIT` vẫn đúng vì `FC_opex` đã gom cả `Fixed` và `Mixed` cùng một nhóm mẫu số; chỉ `CM`/đơn vị bán là không bị lương PT làm méo.

### 6.2. Interface

```csharp
namespace CapitalPulse.Sim.Ledger;

/// <summary>Mot dong but toan. Chi mot ben co gia tri.</summary>
public readonly record struct JournalLine(
    AccountCode Account,
    Money       Debit,
    Money       Credit,
    CostCenter  Dimension)       // storeId / channelId / menuItemId — de bao cao theo chieu
{
    public static JournalLine Dr(AccountCode a, Money m, CostCenter d = default)
        => new(a, m, Money.Zero, d);
    public static JournalLine Cr(AccountCode a, Money m, CostCenter d = default)
        => new(a, Money.Zero, m, d);
}

/// <summary>But toan hoan chinh, bat bien sau khi tao.</summary>
public sealed class JournalEntry
{
    public long       EntryId      { get; }
    public long       EventId      { get; }
    public int        Tick         { get; }
    public string     Memo         { get; }
    public ImmutableArray<JournalLine> Lines { get; }

    public Money TotalDebit  { get; }
    public Money TotalCredit { get; }

    internal JournalEntry(long entryId, long eventId, int tick, string memo,
                          ImmutableArray<JournalLine> lines)
    {
        if (lines.Length < 2)
            throw new LedgerViolationException("But toan phai co it nhat 2 dong.");

        Money dr = Money.Zero, cr = Money.Zero;
        foreach (var l in lines)
        {
            if (l.Debit.IsNegative || l.Credit.IsNegative)
                throw new LedgerViolationException("Khong duoc ghi so am. Dao chieu but toan thay vi ghi am.");
            if (!l.Debit.IsZero && !l.Credit.IsZero)
                throw new LedgerViolationException("Mot dong chi duoc ghi mot ben.");
            dr += l.Debit;
            cr += l.Credit;
        }

        // ===== BAT BIEN TRUNG TAM CUA CA HE THONG =====
        if (dr != cr)
            throw new LedgerViolationException(
                $"Lech but toan tai tick {tick}: No={dr} Co={cr} Lech={dr - cr}. Memo='{memo}'");
        if (dr.IsZero)
            throw new LedgerViolationException("But toan gia tri 0 khong duoc ghi.");

        EntryId = entryId; EventId = eventId; Tick = tick; Memo = memo;
        Lines = lines; TotalDebit = dr; TotalCredit = cr;
    }
}

public interface ILedger
{
    /// <summary>Ghi mot su kien nghiep vu + but toan tuong ung. Nem neu lech No/Co.</summary>
    long Post(LedgerEventType type, int tick, string memo,
              ReadOnlySpan<JournalLine> lines, string idempotencyKey, object payload);

    Money BalanceOf(AccountCode account);
    Money BalanceOf(AccountCode account, int asOfDayIndex);
    Money CashOnHand { get; }                      // 1111 + 1121 - thau chi da dung
    TrialBalance BuildTrialBalance(int asOfTick);
    IReadOnlyList<JournalEntry> EntriesInRange(int fromTick, int toTick);
    IReadOnlyList<JournalEntry> EntriesForAccount(AccountCode a, int fromTick, int toTick);
}

/// <summary>
/// Cac system KHONG tu dung JournalLine. Chung phat EconomicIntent (y dinh kinh te),
/// va mot PostingRule dich intent thanh but toan. Tach the nay de:
///  - system nghiep vu khong can biet ke toan,
///  - ke toan thay doi mot cho (PostingRule) ma khong sua 20 system,
///  - PostingRule test duoc doc lap.
/// </summary>
public interface IPostingRule<in TIntent> where TIntent : IEconomicIntent
{
    void Post(ILedger ledger, int tick, in TIntent intent);
}
```

### 6.3. Ví dụ: ghi bút toán bán hàng qua App giao hàng

Dùng đúng số liệu Lựa chọn B của Kịch bản 1 (tài liệu nguồn): combo niêm yết 75.000 đ, giảm 20% còn 60.000 đ, giá vốn nguyên liệu 24.000 đ, hoa hồng App 25% **tính trên giá sau giảm** = 15.000 đ, bao bì 1.000 đ (giả định), kỳ đối soát App 10 ngày.

```csharp
public readonly record struct AppSaleIntent(
    int        OrderId,
    int        StoreId,
    int        ChannelId,
    int        MenuItemId,
    int        Quantity,
    Money      ListPricePerUnit,     // 75.000
    Rate       DiscountRate,         // 2000 bps = 20%
    Rate       CommissionRate,       // 2500 bps = 25%
    CommissionBase CommissionBase,   // NetPrice  <-- tham so HOP DONG, khong hard-code
    Money      PackagingCostPerUnit, // 1.000
    Money      CogsFromInventory,    // 24.000/unit — do InventorySystem tinh theo FIFO
    int        SettlementDays        // 10 — nguon cua DSO
) : IEconomicIntent;

public sealed class AppSalePostingRule : IPostingRule<AppSaleIntent>
{
    public void Post(ILedger ledger, int tick, in AppSaleIntent s)
    {
        var dim = new CostCenter(s.StoreId, s.ChannelId, s.MenuItemId);
        long q  = s.Quantity;

        // --- 1. Gia ca (moi phep tinh neu ro Rounding) ---
        Money gross     = s.ListPricePerUnit * q;                                  // 75.000 x 5.000 = 375.000.000
        Money discount  = gross.ApplyRate(s.DiscountRate, Rounding.HalfAwayFromZero); //  20%  =  75.000.000
        Money net       = gross - discount;                                        //         = 300.000.000

        Money commissionBase = s.CommissionBase == CommissionBase.ListPrice ? gross : net;
        Money commission     = commissionBase.ApplyRate(s.CommissionRate, Rounding.HalfAwayFromZero); // 25% x 300tr = 75.000.000
        Money receivable     = net - commission;                                   //         = 225.000.000

        Money packaging = s.PackagingCostPerUnit * q;                              //         =   5.000.000
        Money cogs      = s.CogsFromInventory    * q;                              //         = 120.000.000

        if (receivable.IsNegative)
            // Khong nem: day la truong hop hop le trong game (deal qua xau).
            // Nhung phai ghi nhan la phai TRA App, khong phai phai THU am.
            throw new NotSupportedException("Xem NegativeNetSettlementPostingRule — AR am phai ghi sang AP.");

        // --- 2. BUT TOAN 1: ghi nhan doanh thu + phai thu + hoa hong ---
        // Doanh thu ghi theo gia NIEM YET (gross), giam gia ghi rieng vao tai khoan contra-revenue
        // de bao cao nhin thay "da cho khach bao nhieu" — yeu cau cua Post-Mortem.
        ledger.Post(
            type: LedgerEventType.SaleViaAppDelivery,
            tick: tick,
            memo: $"Ban {q} x menu#{s.MenuItemId} qua kenh#{s.ChannelId} (don #{s.OrderId})",
            lines: stackalloc JournalLine[]
            {
                JournalLine.Dr(AccountCode.ArAppDelivery,     receivable, dim),  // No   225.000.000
                JournalLine.Dr(AccountCode.SalesDiscount,     discount,   dim),  // No    75.000.000  (contra-revenue)
                JournalLine.Dr(AccountCode.ChannelCommission, commission, dim),  // No    75.000.000  (bien phi -> vao CM)
                JournalLine.Cr(AccountCode.RevenueAppDelivery, gross,     dim),  // Co   375.000.000
            },
            idempotencyKey: $"{tick}:AppSale:{s.OrderId}:rev",
            payload: s);
        // Kiem tra: No = 225 + 75 + 75 = 375 | Co = 375  -> CAN

        // --- 3. BUT TOAN 2: gia von + xuat kho nguyen lieu ---
        ledger.Post(
            type: LedgerEventType.CogsRecognized,
            tick: tick,
            memo: $"Gia von {q} x menu#{s.MenuItemId} (FIFO)",
            lines: stackalloc JournalLine[]
            {
                JournalLine.Dr(AccountCode.Cogs,          cogs,      dim),  // No  120.000.000
                JournalLine.Cr(AccountCode.InventoryRaw,  cogs,      dim),  // Co  120.000.000
            },
            idempotencyKey: $"{tick}:AppSale:{s.OrderId}:cogs",
            payload: new { s.MenuItemId, q, cogs });

        // --- 4. BUT TOAN 3: bao bi (bien phi rieng, de %CM phan anh dung kich ban goc) ---
        if (!packaging.IsZero)
            ledger.Post(
                type: LedgerEventType.PackagingConsumed,
                tick: tick,
                memo: $"Bao bi {q} don",
                lines: stackalloc JournalLine[]
                {
                    JournalLine.Dr(AccountCode.PackagingExpense,   packaging, dim),  // No 5.000.000
                    JournalLine.Cr(AccountCode.InventoryPackaging, packaging, dim),  // Co 5.000.000
                },
                idempotencyKey: $"{tick}:AppSale:{s.OrderId}:pkg",
                payload: new { q, packaging });

        // --- 5. Tao khoan phai thu co ngay dao han -> nguon cua DSO.
        // KHONG ghi them but toan: AR da nam o But toan 1. Day chi la lich thu tien.
        ledger.AttachReceivableSchedule(
            account:    AccountCode.ArAppDelivery,
            amount:     receivable,
            dueTick:    tick + s.SettlementDays * 1440,
            sourceRef:  $"order#{s.OrderId}");
    }
}
```

**Bút toán thứ 4 — khi App chuyển tiền (sau 10 ngày, do `ReceivableSystem` gọi):**

```csharp
// Tick = tick_ban + 14400. Day moi la luc TIEN MAT tang.
ledger.Post(LedgerEventType.ReceivableCollected, tick,
    memo: "App #1 doi soat ky 10 ngay",
    lines: stackalloc JournalLine[]
    {
        JournalLine.Dr(AccountCode.BankDeposit,    receivable),   // No 225.000.000
        JournalLine.Cr(AccountCode.ArAppDelivery,  receivable),   // Co 225.000.000
    },
    idempotencyKey: $"{tick}:Collect:app1:{batchId}",
    payload: new { batchId, receivable });
```

Đây chính là **cơ chế kỹ thuật tạo ra bài học "lãi giả lỗ thật"** của kịch bản gốc: Bút toán 1 làm `net_income` tăng ngay tại tick bán, nhưng `cash_balance` chỉ tăng sau 14.400 tick (10 ngày game). Người chơi nhìn thấy P&L xanh trong khi két rỗng — và đó là hành vi **đúng về kế toán**, không phải bug. Khi Tester báo "lãi mà không có tiền", câu trả lời chuẩn là: kiểm tra `DSO` và lịch `ReceivableSchedule`.

### 6.4. Cách bảo đảm bất biến ∑Nợ = ∑Có

Năm lớp phòng thủ, từ ngoài vào trong:

| Lớp | Cơ chế | Phát hiện lỗi khi nào |
| :--- | :--- | :--- |
| **L1 — Constructor** | `JournalEntry` ném `LedgerViolationException` nếu `∑Dr ≠ ∑Cr`, có dòng âm, hoặc một dòng ghi cả hai bên. Không có đường nào tạo được entry lệch. | Ngay lập tức, tại tick phát sinh, kèm memo + tick + số lệch. |
| **L2 — Posting Rule test** | Mỗi `IPostingRule` có unit test riêng dùng `FakeLedger` kiểm tra tập dòng sinh ra: cân, đúng tài khoản, đúng dấu. | Trên mọi PR (CI `pr-fast`). |
| **L3 — Trial Balance mỗi ngày game** | `SolvencySystem` gọi `AssertTrialBalanceBalanced()` ở day boundary (build Debug/QA). Tổng dư Nợ toàn bộ tài khoản phải bằng tổng dư Có. | Trong 1 ngày game, dù entry lỗi do interaction giữa system. |
| **L4 — Property-based test** | Sinh ngẫu nhiên 10.000 chuỗi command, chạy sim, assert trial balance cân + `Cash(ledger) == Cash(bộ đếm độc lập)`. | Nightly CI. |
| **L5 — DB CHECK constraint** | `CHECK (total_debit_vnd = total_credit_vnd)` ở Postgres (Phase 3). Ngay cả bug ở tầng app cũng không ghi được dữ liệu lệch xuống DB. | Tại ranh giới persistence, kể cả với code chưa viết. |

```csharp
public sealed class TrialBalance
{
    public Money TotalDebit  { get; }
    public Money TotalCredit { get; }
    public ImmutableArray<(AccountCode Account, Money Debit, Money Credit)> Rows { get; }

    public bool IsBalanced => TotalDebit == TotalCredit;

    /// <summary>Goi o day boundary trong build Debug/QA. Release: moi month boundary.</summary>
    public void AssertBalanced(int tick)
    {
        if (IsBalanced) return;
        var diff = TotalDebit - TotalCredit;
        throw new LedgerViolationException(
            $"CAN DOI VO tai tick {tick} (ngay {tick / 1440}). " +
            $"No={TotalDebit} Co={TotalCredit} Lech={diff}. " +
            $"Dump: {LedgerDumper.DumpSuspectEntries(tick, diff)}");
    }
}
```

`LedgerDumper.DumpSuspectEntries` tìm các entry trong ngày có tổng lệch khớp với `diff` và in ra — giúp Tester/dev khoanh vùng trong vài giây thay vì vài giờ.

**Hai bất biến bổ sung (cũng có property test):**

* `INV-LEDGER-02`: `BalanceOf(Cash) >= 0` **trừ khi** `OverdraftFacility` đang hoạt động và trong hạn mức. Tiền mặt âm không có hạn mức = bug, không phải gameplay. Phá sản được biểu diễn bằng state machine `SolvencySystem`, không bằng số dư âm.
* `INV-LEDGER-03`: tổng `RevenueAppDelivery` trong kỳ − tổng `SalesDiscount` kênh App − tổng `ChannelCommission` kênh App = tổng `ArAppDelivery` phát sinh trong kỳ. Đây là bất biến đối soát kênh, bắt được lỗi `CommissionBase` sai.

---
## 7. HỢP ĐỒNG API GIỮA SIMULATION CORE VÀ PRESENTATION

### 7.1. Hình dạng hợp đồng

```csharp
namespace CapitalPulse.Sim.Contract;

/// <summary>
/// Be mat DUY NHAT ma Presentation duoc phep thay. Khong co API nao khac duoc public.
/// Phase 3: doi implementation tu InProcessSimulationFacade -> RemoteSimulationFacade,
/// Presentation khong doi mot dong code.
/// </summary>
public interface ISimulationFacade
{
    // --- GHI: chi mot duong duy nhat ---
    CommandAck Submit(ICommand command);

    // --- DOC: read-model bat bien ---
    ReadModelSet Current { get; }                 // snapshot hien tai, thread-safe de doc
    event Action<ReadModelDelta> ModelChanged;    // delta de UI patch thay vi rebuild

    // --- DOC: event stream cho feedback tuc thi (VFX, am thanh, toast) ---
    event Action<ReadOnlyMemory<IDomainEvent>> EventsEmitted;

    // --- DIEU KHIEN thoi gian (khong phai logic kinh te) ---
    void SetSpeed(SimSpeed speed);
    SimSpeed Speed { get; }
    int CurrentTick { get; }
}

public readonly record struct CommandAck(
    bool             Accepted,
    long             SequenceNo,
    int              WillApplyAtTick,
    RejectReason     Reason,        // None | InvalidShape | OutOfRange | NotAffordable | ContractForbids | WrongPhase | Throttled
    string?          MessageKey);   // khoa i18n, KHONG phai chuoi tieng Viet hard-code
```

### 7.2. Danh sách Command (input người chơi)

`Issuer` = ai được phát. `Khi nào` = pha chơi cho phép. Mọi command đều bất biến (`readonly record struct`), serialize được, ghi vào Command Journal.

| # | Command | Payload chính | Khi nào | Validate nghiệp vụ trong Core |
| :--- | :--- | :--- | :--- | :--- |
| **Pre-launch (PHẦN 3 kịch bản gốc)** | | | | |
| C-01 | `SurveyLocation` | `districtId, premisesId, surveyDurationTicks` | Setup | Mặt bằng còn trống; nhân vật đang ở gần. |
| C-02 | `NegotiateLease` | `premisesId, offeredRentVnd, depositMonths, prepaidMonths, fitOutGraceDays, termMonths` | Setup | Trong biên độ chủ nhà chấp nhận; đủ tiền cọc. |
| C-03 | `SignLease` | `leaseOfferId` | Setup | Offer còn hiệu lực; `Cash >= deposit + prepaid`. |
| C-04 | `ChooseCapitalStructure` | `ownerEquityVnd, debtVnd, equitySoldBps, investorId?` | Setup | `debt <= 50% tổng đầu tư` (kịch bản gốc); tổng khớp nhu cầu vốn. |
| C-05 | `PlaceEquipment` | `equipmentSpecId, cellX, cellY, rotation, tier` | Setup + Build mode | Ô trống; không chặn lối đi tối thiểu; đủ tiền ⇒ `CapExIntent`. |
| C-06 | `MoveEquipment` / `RemoveEquipment` | `equipmentId, [newCell]` | Build mode | Layout sau khi đổi vẫn liên thông. |
| C-07 | `HireStaff` | `candidateId, contractKind(FullTime/PartTime), baseSalaryVnd, hourlyRateVnd, role` | Setup + Operating | Ứng viên còn khả dụng; lương ≥ lương tối thiểu cấu hình. |
| C-08 | `SignSupplierContract` | `supplierId, qualityTier, dpoDays, minOrderVnd` | Setup + Operating | Credit score đủ cho `dpoDays` yêu cầu. |
| C-09 | `SetItemPrice` | `menuItemId, channelId, listPriceVnd` | Mọi lúc | Số nguyên > 0; trong `[minPrice, maxPrice]` cấu hình. |
| C-10 | `ConfigureCombo` | `comboId, componentItemIds[], listPriceVnd, channelIds[]` | Mọi lúc | Thành phần tồn tại; giá > tổng giá vốn (cảnh báo, không chặn). |
| C-11 | `OpenStore` | `openTick` | Setup hoàn tất | Đã có lease + ≥1 thiết bị bắt buộc + ≥1 nhân viên + ≥1 món. |
| **Vận hành hằng ngày (PHẦN 8)** | | | | |
| C-12 | `CreatePurchaseOrder` | `supplierContractId, lines[(ingredientId, qtyMilli)]` | Operating | ≥ `minOrderVnd`; đủ sức chứa kho. |
| C-13 | `ApproveAutoPurchaseOrder` | `poId, approved` | Operating | PO ở trạng thái `PendingApproval`. |
| C-14 | `SetReorderPolicy` | `ingredientId, reorderPointMilli, reorderQtyMilli, enabled` | Operating | Giá trị > 0. |
| C-15 | `SetStaffShift` | `staffId, dayOfWeek, startTickOfDay, endTickOfDay` | Operating | Không chồng ca; không vượt giờ tối đa/tuần. |
| C-16 | `SetStaffPolicy` | `overtimePolicy, profitSharingBps, trainingBudgetVnd` | Operating | `profitSharingBps <= 5000`. |
| C-17 | `FireStaff` | `staffId, reason` | Operating | Tính trợ cấp thôi việc nếu Full-time. |
| C-18 | `SetMarketingBudget` | `channelId, dailyBudgetVnd` | Operating | Đủ tiền mặt dự kiến. |
| C-19 | `LaunchPromotion` | `promotionKind, discountBps, scopeItemIds[], channelIds[], durationDays` | Operating | `discountBps <= 7000`; cảnh báo nếu CM dự kiến < 0 (cảnh báo, **không chặn** — đó là bài học của kịch bản 1). |
| C-20 | `ToggleSalesChannel` | `channelId, enabled, channelContractId` | Operating | Hợp đồng kênh còn hiệu lực. |
| C-21 | `SetLoyaltyProgram` | `tierRules[], pointValueVnd, enabled` | Operating | — |
| C-22 | `DiscardExpiredStock` | `lotIds[]` | Operating | Lô tồn tại ⇒ `SpoilageIntent`. |
| C-23 | `RepairEquipment` | `equipmentId, repairTier` | Operating | Đủ tiền; thiết bị đang hỏng/mài mòn. |
| C-24 | `RunHygieneAudit` | `budgetVnd` | Operating | — |
| **Tài chính** | | | | |
| C-25 | `TakeLoan` | `lenderId, principalVnd, termMonths, kind` | Operating | **[SỬA v0.4, DEC-052..055]** Trước khi kiểm hạn mức/`debt/total`, command phải qua `ILoanEligibilityCheck` (§7.2.1): `kind=Unsecured` yêu cầu `CheckG1` pass, `kind=Secured` yêu cầu `CheckG2` pass với `collateralAssetId` hợp lệ. Không pass ⇒ `Reject(NotEligibleForCredit)` **trước khi** tính hạn mức — không có đường nào để command này chạm Ledger nếu gate fail. |
| C-26 | `RepayLoan` | `loanId, amountVnd, isEarlyPayoff` | Operating | `amount <= outstanding`; đủ tiền mặt. |
| C-27 | `DrawOverdraft` / `RepayOverdraft` | `amountVnd` | Operating | Trong hạn mức. |
| C-28 | `PaySupplierEarly` | `payableId, amountVnd` | Operating | Đủ tiền; có thể nhận chiết khấu thanh toán sớm. |
| C-29 | `LiquidateAsset` | `equipmentId, acceptOfferedPrice` | Operating + Distress | Tài sản không bị cầm cố. |
| C-30 | `IssueEquity` | `investorId, equityBps, amountVnd` | Operating | `equityBps` còn khả dụng. |
| C-31 | `PayDividend` | `amountVnd` | Operating | `amount <= RetainedEarnings` và `<= Cash`. |
| **Meta & phân tích** | | | | |
| C-32 | `ChooseScenarioOption` | `scenarioId, optionId` | Khi có `ScenarioOffered` | Scenario còn mở; option hợp lệ. |
| C-33 | `RequestWhatIf` | `assumptions[], horizonDays` | Mọi lúc | ≤ 5 request đồng thời (throttle). |
| C-34 | `SetSpeed` | `speed` | Mọi lúc | `32x` bị từ chối nếu đang có scenario chờ quyết định. |
| C-35 | `RequestSave` / `RequestLoad` | `slotId` | Không trong lúc fast-forward | — |
| C-36 | `AcknowledgeAlert` | `alertId` | Mọi lúc | — |

**36 command cho toàn bộ MVP Phase 1.** Nếu con số này phình lên quá ~50, đó là tín hiệu Designer đang thêm cơ chế vượt scope MVP — dùng nó làm chỉ báo scope creep.

### 7.2.1. `ILoanEligibilityCheck` — gate thật, không phải hiển thị (MỚI v0.4, DEC-052..055)

Brief 00d (§2.1) chốt: `CreditScore` không còn chỉ là chỉ số xã hội hiển thị trên HUD — nó là **điều kiện unlock chức năng**, kiểm tra ở Simulation Core trước khi `TakeLoan` được chấp nhận, không phải một check tùy chọn ở UI. Interface tối giản, chạy trong `CommandApplySystem` (Phase A, §3.3) ngay khi `TakeLoan` được drain khỏi queue, **trước** khi `LoanSystem` tính hạn mức:

```csharp
namespace CapitalPulse.Sim.Loans;

/// <summary>Gate G1/G2 cho vay. Thuan ham, doc WorldState, khong ghi ledger, khong co side effect.</summary>
public interface ILoanEligibilityCheck
{
    /// <summary>G1 — vay tin chap (unsecured). DEC-053.</summary>
    LoanEligibilityResult CheckG1(CompanyId company, in WorldState state);

    /// <summary>G2 — vay the chap (secured). DEC-054. Can collateralAssetId cu the de tinh LTV.</summary>
    LoanEligibilityResult CheckG2(CompanyId company, AssetId collateralAssetId, in WorldState state);
}

public readonly record struct LoanEligibilityResult(
    bool IsEligible,
    LoanGate GateReached,          // None | G1 | G2
    Money    MaxPrincipal,         // min(f(CreditScore), LTV x GiaTriTaiSan) — DEC-055
    string?  RejectReason);        // null neu IsEligible

public enum LoanGate { None = 0, G1Unsecured = 1, G2Secured = 2 }
```

Điều kiện `CheckG1` (DEC-053): `CreditScore >= CreditScoreThresholdG1` **và** `CompanyAgeDays >= MinCompanyAgeDaysG1` (ví dụ 90 ngày game — xem brief §2.2, cần Chuyên gia Kinh tế chốt số), **và** không có vụ vỡ nợ/phá sản trước đó (đọc từ `M-39 ReputationTrustSystem`). Điều kiện `CheckG2` (DEC-054): tài sản tại `collateralAssetId` thuộc nhóm có `IsPledgeable = true` trong `AccountMeta` (§6.1 — bất động sản mua đứt, thiết bị khấu hao thấp, cổ phần công ty khác nắm giữ), **chưa** bị cầm cố cho khoản vay khác (`CollateralLock`), và `MaxPrincipal = DefaultLtvBps × GiaTriSoSach / 10000`. `TakeLoan` với `kind=Unsecured` gọi `CheckG1`; với `kind=Secured` gọi `CheckG2`; **không gọi cả hai cho một command** — người chơi chọn sản phẩm vay nào ở UI (khóa + tooltip theo DEC-050..055, việc của Senior BA ở Bước 2 Cấu trúc Vốn), Core chỉ xác nhận lại. Vì đây là pure function đọc `WorldState`, nó test được độc lập bằng property test (`CheckG1`/`CheckG2` đơn điệu theo `CreditScore`/giá trị tài sản) không cần dựng `LoanSystem` đầy đủ.

### 7.3. Danh sách Domain Event (output cho feedback tức thì)

Event dùng cho **phản ứng tức thì** (VFX, âm thanh, toast, animation), **không** dùng để UI tính số.

| Nhóm | Event | Dữ liệu | Presentation phản ứng |
| :--- | :--- | :--- | :--- |
| Thời gian | `TickAdvanced`, `DayClosed`, `WeekClosed`, `MonthClosed`, `QuarterClosed`, `SpeedDegraded` | `tick`, `periodIndex` | Đồng hồ, chuyển cảnh đóng sổ, badge tốc độ. |
| Khách | `CustomerArrived`, `CustomerJoinedQueue`, `CustomerBalked`, `CustomerServed`, `CustomerLeftAngry`, `ReviewPosted` | `customerId`, `emotionLevel`, `waitTicks` | Spawn/despawn model, thanh cảm xúc đổi màu, animation giậm chân, popup review. |
| Bán hàng | `OrderPlaced`, `OrderCompleted`, `OrderCancelled`, `StockoutOccurred` | `orderId`, `channel`, `items[]` | Hiệu ứng POS, tiếng máy in bill, biển "hết món". |
| Vật chất | `EquipmentBroken`, `EquipmentRepaired`, `StockSpoiled`, `DeliveryReceived` | `entityId` | Khói/tia lửa, icon cảnh báo trên thiết bị, xe giao hàng tới. |
| Nhân sự | `StaffClockedIn`, `StaffNoShow`, `StaffResigned`, `StaffPoached`, `StaffBurnout` | `staffId`, `reason` | Thông báo, nhân viên biến mất khỏi scene. |
| Tiền | `CashReceived`, `CashPaid`, `ReceivableCollected`, `PayableDueSoon`, `PayableOverdue`, `PayrollPaid`, `LoanInstallmentPaid` | `amountVnd`, `account` | Số tiền bay lên, tiếng két, đỏ ở HUD. |
| Khủng hoảng | `LiquidityAlert`, `GracePeriodStarted`, `DefaultDeclared`, `LiquidationStarted`, `SupplierCutCredit`, `UtilitiesCut` | `severity`, `daysRemaining` | Còi báo động, hiệu ứng toàn màn hình, nhân viên đình công. |
| Kịch bản | `ScenarioOffered`, `ScenarioResolved`, `ModifierApplied`, `WeatherChanged`, `CompetitorOpened`, `MarketSaturationAlert`, `InspectionArrived` | `scenarioId`, `options[]` | Mở hộp thoại quyết định, đổi skybox, hiện quán đối thủ. |
| Chỉ số | `KpiThresholdCrossed` | `kpiKey`, `oldValue`, `newValue`, `direction` | Badge đỏ/xanh trên tab tablet, gợi ý "Giải phẫu Dòng tiền". |
| Phân tích | `PostMortemReady`, `WhatIfCompleted` | `reportId` | Mở báo cáo. |

**[GHI CHÚ v0.11, DEC-134]** Các event nhóm **Khách** ở bảng trên là tên *domain event* logic. Với cảnh Street, luồng gửi tới client dùng schema `CustomerJourneyEvent` ở §20.8 (khớp Data Dictionary §7.6 của BA) với ánh xạ: `CustomerArrived→Spawned`, `CustomerJoinedQueue→JoinedQueue`, `CustomerBalked→BalkedAtDoor/BalkedInQueue`, `CustomerServed→Served`, `CustomerLeftAngry→AbandonedWaiting/BalkedInQueue (+emotion)`, `OrderPlaced→OrderPlaced`, `CashReceived→PaymentCompleted`. `CustomerVisualRM` (§7.4) vẫn là bản chiếu snapshot của 1 agent nhưng **không còn mang vị trí cm từng tick** — thay bằng `(nodePath, t0, speed)` (§20.10).

### 7.4. ReadModelSet (output để UI đọc)

```csharp
/// <summary>
/// Immutable. Moi field la gia tri DA TINH XONG boi Core.
/// Presentation chi duoc: dinh dang, ve, sap xep de hien thi.
/// </summary>
public sealed record ReadModelSet(
    int                       Tick,
    ClockRM                   Clock,            // ngay/tuan/thang/quy, gio, thoi tiet, nhiet thi truong
    VitalsRM                  Vitals,           // 3 con so song con o goc phai (PHAN 2.2 kich ban goc)
    StoreStatusRM             Store,            // trang thai, hygiene, reputation, so khach trong quan
    QueueRM                   Queue,            // do dai tung station, wait trung binh, utilization
    ImmutableArray<CustomerVisualRM>  Customers,// vi tri (cm), state FSM, emotion — cho Presentation noi suy
    ImmutableArray<StaffVisualRM>     Staff,
    MenuRM                    Menu,             // tung SKU x kenh: gia, CM, %CM, san luong, canh bao
    InventoryRM               Inventory,        // tung nguyen lieu: ton, DIO, ngay het han gan nhat, canh bao
    ProcurementRM             Procurement,      // PO dang mo, lich nhan hang
    PayablesRM                Payables,         // aging, ngay den han, canh bao
    ReceivablesRM             Receivables,      // aging theo kenh, ngay doi soat
    StaffingRM                Staffing,         // roster, gio/tuan, ty le nhan cong/doanh thu
    FinancingRM               Financing,        // du no, lich tra, han muc, credit score
    DailyPosRM                DailyPos,         // BAO CAO CAP 1
    WeeklyWorkingCapitalRM    WeeklyWc,         // BAO CAO CAP 2
    MonthlyPnlRM              MonthlyPnl,       // BAO CAO CAP 3
    QuarterlyCashflowRM       QuarterlyCf,      // BAO CAO CAP 4
    KpiDashboardRM            Kpi,             // 9 nhom cong thuc, co lich su time-series
    ImmutableArray<AlertRM>   Alerts,
    ScenarioRM?               PendingScenario,
    PostMortemRM?             LatestPostMortem,
    ImmutableArray<WhatIfResultRM> WhatIfResults,
    LayoutRM                  Layout);

/// <summary>Vi du mot read-model con. Luu y: KHONG co field nao can UI tinh them.</summary>
public sealed record MenuItemRM(
    int    MenuItemId,
    int    ChannelId,
    string NameKey,                 // khoa i18n
    Money  ListPrice,
    Rate   DiscountRate,
    Money  NetPrice,                // = ListPrice - discount, Core da tinh
    Money  IngredientCost,
    Money  PackagingCost,
    Money  ChannelCommission,       // da ap dung dung CommissionBase cua hop dong
    Money  PerOrderBonus,
    Money  ContributionMargin,      // CM — Core tinh, UI KHONG tru lai
    Rate   ContributionMarginRatio, // %CM — Core tinh
    long   UnitsSoldMtd,
    Money  TotalCmMtd,
    CmHealth Health,                // Negative | Thin | Healthy — Core phan loai theo nguong cau hinh
    ImmutableArray<FormulaStepRM> CmBreakdown);  // tung buoc cong thuc de hien tooltip "Giai phau"

/// <summary>
/// Moi con so quan trong di kem BREAKDOWN de phuc vu nut "Giai phau Dong tien & Co hoi"
/// (PHAN 5 kich ban goc). Day la quyet dinh kien truc: giai thich KHONG phai text tinh,
/// ma la cay buoc tinh co so thuc.
/// </summary>
public sealed record FormulaStepRM(
    string LabelKey,       // 'formula.cm.price'
    string ExpressionKey,  // 'Gia ban - (Gia von + Bao bi + Hoa hong + Thuong/don)'
    Money? MoneyValue,
    Rate?  RateValue,
    long?  CountValue,
    ImmutableArray<FormulaStepRM> Children);
```

### 7.5. Nguyên tắc "UI chỉ đọc read-model"

**Luật (enforce bằng analyzer `CP0003` trên assembly `CapitalPulse.Presentation`):**

| Được phép trong Presentation | Bị cấm trong Presentation |
| :--- | :--- |
| `label.text = fmt.Money(rm.ContributionMargin)` | `label.text = fmt.Money(rm.ListPrice - rm.IngredientCost)` |
| `bar.width = Mathf.Lerp(0, w, rm.ProgressBps / 10000f)` | `bar.width = w * (rm.Revenue / rm.BepRevenue)` khi tỷ lệ này là KPI |
| Sắp xếp danh sách để hiển thị (`OrderBy(x => x.NameKey)`) | Tính tổng/trung bình trên tập read-model |
| Nội suy vị trí agent giữa 2 tick | Nội suy/animate một giá trị KPI rồi coi giá trị trung gian là thật |
| Đổi màu theo `rm.Health` enum | Tự quyết định ngưỡng `if (cm < 5000) red` |
| Gọi `facade.Submit(new SetItemPrice(...))` | Gọi trực tiếp vào `WorldState` hay `ILedger` |

Analyzer `CP0003` cụ thể: trong namespace `CapitalPulse.Presentation`, **cấm toán tử `+ - * /` giữa hai biểu thức có kiểu `Money`, `Rate`, hoặc kiểu KPI**. Nếu UI thực sự cần một con số dẫn xuất, câu trả lời **luôn luôn** là thêm field vào read-model, không bao giờ là tính ở UI.

**Lý do không thỏa hiệp:** khi hai nơi cùng tính một con số, chúng sẽ lệch — vì khác chính sách làm tròn, khác thời điểm đọc, hoặc vì một bên được sửa mà bên kia bị quên. Với game dạy tài chính, một con số lệch 1 đồng giữa tooltip và báo cáo đủ để người chơi mất niềm tin vào toàn bộ hệ thống. Chi phí của luật này là read-model "béo" hơn; đó là một đánh đổi rẻ.

**Hai implementation của cùng một hợp đồng (v0.2):**

```csharp
// Che do ONLINE — mac dinh tu M0. Client KHONG chua Simulation Core.
services.AddSingleton<ISimulationFacade, RemoteSimulationFacade>();   // gRPC + WebSocket delta

// Che do TAP LAI (DEC-012) va moi truong test headless cua QA.
services.AddSingleton<ISimulationFacade, InProcessSimulationFacade>();
```

`RemoteSimulationFacade` thêm bốn thứ mà `InProcessSimulationFacade` không có:

| Khả năng | Mô tả |
| :--- | :--- |
| **Optimistic UI + rollback** | `Submit` trả `CommandAck` ngay ở mức "đã nhận", UI hiện trạng thái dự kiến mờ nhạt; khi tick xác nhận, UI chốt lại; khi reject, UI rollback và hiện `RejectReason`. Không áp dụng optimistic cho bất cứ gì liên quan tiền — chỉ cho giá trị cấu hình và lựa chọn UI. |
| **Reconnect có trạng thái** | Mất kết nối → client giữ `lastAppliedTick` + `lastAckedSeq`; khi reconnect, server gửi delta từ tick đó, hoặc gửi full read-model nếu khoảng cách quá lớn. Chi tiết §9.5. |
| **Scope filter** | Read-model nhận được **đã bị lọc theo quyền ở server** (R8). Client không bao giờ thấy dữ liệu của company khác trừ phần đã được công khai/cấp quyền. |
| **Idempotency** | Mỗi command mang `idempotencyKey` do client sinh (`{playerId}:{clientSeq}`); retry an toàn (R9). |

Đây là lý do `CommandAck` đã có `WillApplyAtTick` và `RejectReason` ngay từ v0.1: hình dạng API được thiết kế cho server authoritative từ đầu, nên DEC-010 **không làm thay đổi một dòng nào** trong §7.2 (danh sách command), §7.3 (event) và §7.4 (read-model). Phần phải bổ sung cho online là các command mới về hợp đồng và thị trường — xem §7.2/§7.4/§9.4 và module `M-36`/`M-37`/`M-38` (§4).

---

## 8. NGÂN SÁCH HIỆU NĂNG (PERFORMANCE BUDGET)

Mục này tổng hợp các ngân sách đã nêu rải rác ở §1 (D-10, C8, C10), §3.1 (catch-up policy) và Executive Summary (§0.5) thành một bảng tham chiếu duy nhất. Từ v0.3, **đây là mục được trích dẫn** khi tài liệu khác nói "performance budget" hoặc "§8".

### 8.1. Ngân sách Client — hai cấu hình máy

| Chỉ số | Min spec (GTX 1060, i5-8400, 8 GB RAM, HDD) | Recommended (RTX 3060, Ryzen 5 5600, 16 GB RAM, SSD) | Ghi chú |
| :--- | :--- | :--- | :--- |
| FPS mục tiêu | **30 FPS ổn định** (1% low ≥ 24) | **60 FPS ổn định** | URP Forward, không HDR tầng cao. |
| Khách hiển thị đồng thời (tầng Agent đầy đủ, §4.2b M-42) | 40–60 | 120–150 | Trong 1 cửa hàng đang quan sát; vượt ngưỡng tự rớt tầng Cohort (§3.1, M-42). |
| NPC tầng Cohort (ngoài tầm nhìn, hiển thị gộp) | 200 lô | 500 lô | Không render từng agent — billboard/instance gộp. |
| Draw call / frame | ≤ 1.200 | ≤ 2.500 | SRP Batcher + GPU instancing bắt buộc cho khách/nhân viên. |
| Triangle / frame | ≤ 1,2 triệu | ≤ 3 triệu | Nội thất 1 cửa hàng + 1 đoạn phố, LOD 3 cấp cho prop. |
| Texture memory (VRAM) | ≤ 1,5 GB | ≤ 3 GB | Atlas hóa UI Toolkit; texture streaming cho model nhân vật. |
| RAM client (ngoài VRAM) | ≤ 3 GB | ≤ 6 GB | Bao gồm ReadModel cache, không bao gồm OS/Unity Editor. |
| Thời gian load màn hình đầu | ≤ 15 s | ≤ 6 s | Từ click "Vào quán" tới khi nhận ReadModel đầy đủ đầu tiên. |
| Cloud gaming (GeForce NOW/Shadow hoặc tương đương) | Dùng preset **Min spec**, không bật shadow động cho NPC Cohort | — | Bù độ trễ mạng streaming (~30–60 ms) bằng cách **không** optimistic-UI phía cloud client (server reconcile nhanh hơn RTT người dùng cảm nhận được sự khác biệt). |

**Bốn luật ngân sách client (có test smoke trên CI nightly, §9.6):**

1. Draw call và triangle là **ngân sách cứng**, không phải mục tiêu — vượt ngân sách là build fail ở `nightly` pipeline (Unity Profiler Markers export JSON, so với threshold).
2. Mọi animation khách/nhân viên dùng GPU instancing + animation texture baking (đã nêu ở §1.3, đánh đổi của D-01) kể từ khi vượt 60 agent hiển thị đồng thời.
3. `MaxTicksPerFrame = 24` (§3.1) là van an toàn **chỉ cho chế độ tập lái**; không áp dụng ở online vì SimHost không chạy ở client.
4. Texture memory vượt ngân sách ưu tiên giảm **độ phân giải texture nhân vật NPC Cohort trước**, không giảm UI Toolkit (UI là gameplay, §1.1).

### 8.2. Ngân sách Server (SimHost, 1 pod = 1 shard)

**[SỬA v0.4 — tính lại theo DEC-057].** `REAL_SECONDS_PER_TICK` đổi từ 0,5 s (ngầm định cũ) sang **10 s**: chu kỳ thực của một Economy Tick **tăng 20 lần** (500 ms → 10.000 ms), tức SimHost phải xử lý **ít tick hơn mỗi giờ thực**, không nhiều hơn — số Economy Tick/giờ thực giảm từ ước tính cũ ~7.200 xuống **360**. Đây là kết luận ngược lại so với dự đoán ban đầu trong brief 00d §4 ("6x nhanh hơn"); đã kiểm chứng lại bằng số ở Changelog v0.4. Ngân sách CPU/tick dưới đây được **nới ra**, không bị siết.

| Chỉ số | Ngân sách | Ghi chú |
| :--- | :--- | :--- |
| Tick time (Economy Tick, 1440 tick/ngày) | ≤ 50 ms (p99), ≤ 20 ms (p50) — **không đổi**, nhưng nay chỉ chiếm 0,5% chu kỳ | Chu kỳ thực/tick nay là **10.000 ms** (DEC-057), không còn 500 ms — dự trữ cho I/O+GC tăng từ 450 ms lên **~9.950 ms**. Vượt p99 vẫn kích hoạt hạ chất lượng theo thứ tự đã định (§3.1), **không hạ tốc độ**; với biên dự trữ lớn hơn 20 lần, nguy cơ vượt ngân sách này **giảm mạnh** so với v0.3. |
| Tick time (Store Tick, **4 Hz** — sửa v0.4, không còn 8 Hz vì tách khỏi hệ số "4×Economy Tick", xem §3.1) | ≤ 10 ms mỗi lần, chỉ cho cửa hàng có observer | Ngân sách riêng, không cộng dồn vào Economy Tick. Chạy ở nhịp thực cố định độc lập tốc độ world clock. |
| RAM baseline SimHost | ~80 MB khởi động (đã nêu §1.4, D-10) | + ~1,5–3 KB/khách active + ~400 KB/cửa hàng NPC ở tầng Analytic. Ở 60 CCU + ~2.000 NPC: ước tính **250–450 MB/shard** — không đổi, vì RAM phụ thuộc số entity đang giữ trong World State, không phụ thuộc tốc độ tick. |
| CPU | 1–2 vCPU/shard (single-thread tick, 1 thread I/O) — **giữ nguyên hoặc có thể hạ**, vì tải tick-processing/giờ thực giảm 20 lần | Không scale theo số core vì tick không song song hóa (§3.2). Scale ngang = thêm shard, không thêm core/shard. Chưa hạ xuống dưới 1 vCPU vì vCPU tối thiểu của hạ tầng cloud phổ biến đã là 1; phần CPU dư ra ưu tiên dùng làm biên an toàn cho spike CCU, không trả lại để giảm giá. |
| Khởi động pod (cold start từ snapshot + WAL) | ≤ 10 s cho shard 60 CCU | Đo trong test M-33 (kill -9 → khởi động lại). Không đổi theo tốc độ tick. |
| Bandwidth/client (ReadModel delta, M-35) | ≤ 8 KB/s trung bình, ≤ 40 KB/s đỉnh (full rebuild khi reconnect) | Ngân sách cứng cho `M-35 ReadModelSync`, có test §4.2b. Không đổi — bandwidth phụ thuộc tần suất hành động người chơi, không phụ thuộc `REAL_SECONDS_PER_TICK`. |
| DB growth (ledger, Postgres) | ~6–18 MB/company/6 tháng game chưa nén (ước lượng §5.5) × số company/shard | Ở 60 company/shard: **~0,4–1,1 GB/shard/6 tháng** trước nén/partition. Không đổi — DB growth phụ thuộc số giao dịch kinh tế (hành vi người chơi/NPC), không phụ thuộc tốc độ tick thực. |
| CCU/shard | 24–60 (MVP), mục tiêu playtest M4=24, M6=60 (§4.5) | Vượt 60 → `ShardAtCapacity`, từ chối người chơi mới (§3.1). |
| **Background Simulation / Offline fast-forward (M-40)** | Chi phí CPU theo **đợt** khi người chơi reconnect, không theo tick liên tục | **Rủi ro CPU thật của v0.4 nằm ở đây, không ở Economy Tick** — xem §4.1.b (thuật toán fast-forward M-40): world clock chạy nhanh theo ngày-game/ngày-thực hơn trước (DEC-056), nên khoảng cách offline dài tính ra nhiều ngày-game hơn, đòi hỏi fast-forward tổng hợp thay vì tick chi tiết. |

### 8.3. Ngân sách AI-LOD theo tầng (M-42 AgentLodSystem)

| Tầng | Chi phí CPU/entity/tick | Khi nào dùng | Độ chính xác kinh tế |
| :--- | :--- | :--- | :--- |
| **Agent đầy đủ** | ~0,02–0,05 ms | Cửa hàng có ≥1 người quan sát | FSM đầy đủ, vị trí cm-level cho pathfinding. |
| **Cohort theo lô** | ~0,002 ms/lô (50–200 khách/lô) | Cửa hàng ngoài tầm nhìn nhưng đang mở | Phân phối xác suất, không vị trí cá nhân; vẫn chạy qua `DemandSystem`/`QueueServiceSystem` ở mức tổng hợp. |
| **Analytic** | ~0,0002 ms/cửa hàng | Shard tải cao hoặc NPC ở quận không ai quan sát | Dòng khách thuần công thức (không mô phỏng hàng đợi); kết quả vẫn ghi ledger thật. |

Ràng buộc bắt buộc (test ở M-42, §4.2b): **chuyển tầng không được tạo/mất khách hoặc doanh thu** — sai lệch tổng ≤ 0,5%/ngày game cho cùng seed.

### 8.4. Chi phí hạ tầng ước tính (180–420 USD/tháng/shard ở 60 CCU)

| Thành phần | Ước tính/tháng | Ghi chú |
| :--- | :--- | :--- |
| Pod SimHost (1–2 vCPU, 1 GB RAM, PVC WAL) | 25–45 USD | K8s node pool, giá tham chiếu cloud phổ biến khu vực APAC. |
| Postgres 16 + TimescaleDB (managed hoặc self-host) | 40–120 USD | Tăng theo DB growth §8.2; partition theo tháng để giữ chi phí tuyến tính. |
| Redis | 15–30 USD | Presence + rate-limit + read-model cache. |
| NATS JetStream | 10–25 USD (self-host trên node sẵn có nếu nhỏ) | |
| Object storage (S3-compatible) | 5–15 USD | Snapshot + WAL backup. |
| Bandwidth egress (ReadModel push, §8.2) | 10–40 USD | Tỷ lệ với CCU thực tế, không tỷ lệ với CCU tối đa. |
| Gateway/ASP.NET Core (stateless, chia sẻ nhiều shard) | 10–30 USD/shard (phân bổ) | Scale ngang, chi phí chia đều cho số shard đang chạy trên cùng cluster. |
| Quan trắc (Grafana/OTel/ClickHouse, chia sẻ) | 5–15 USD/shard (phân bổ) | |
| **Tổng** | **~115–320 USD** (chưa gồm buffer vận hành) | Dải **180–420 USD** của §0.5 gồm thêm buffer dự phòng ~30–40% cho spike CCU và chi phí NAT/egress biến động. |

**[SỬA v0.4]** Dải chi phí **không tăng** theo DEC-056/057 — **giữ nguyên 180–420 USD/tháng/shard**. Lý do: `Pod SimHost` (thành phần CPU duy nhất gắn trực tiếp với tốc độ tick) chỉ chiếm 25–45 USD/~180–420 USD tổng, và tải CPU tick-processing/giờ thực **giảm** 20 lần theo §8.2, không tăng. Các thành phần chiếm tỷ trọng lớn nhất (Postgres/Timescale 40–120 USD, bandwidth 10–40 USD) phụ thuộc **số giao dịch & hành vi người chơi**, không phụ thuộc `REAL_SECONDS_PER_TICK`. Rủi ro chi phí thật sự cần theo dõi ở v0.4 là **chi phí CPU đột biến khi fast-forward offline hàng loạt người chơi quay lại cùng lúc** (ví dụ giờ cao điểm buổi tối) — xem M-40 ở §4 và §11.1; nếu playtest cho thấy đợt fast-forward tốn CPU đáng kể, chi phí "Pod SimHost" có thể cần nới biên an toàn, không phải vì tick nhanh hơn.

**Hệ quả mô hình doanh thu:** mô hình thu phải bù được chi phí/shard **trước khi mở shard thứ hai** — đây là điều kiện tiên quyết cho M6 (playtest 60 người), không phải chuyện Phase 3.

---

## 9. CHIẾN LƯỢC KIỂM THỬ KỸ THUẬT

### 9.1. Kim tự tháp test

```mermaid
flowchart TB
    L1["Unit test — cong thuc kinh te, IntMath, Money, tung PostingRule<br/>SO LUONG LON NHAT, chay < 1 phut"]
    L2["Property-based test (FsCheck) — bat bien tren 1.000-10.000 input ngau nhien<br/>chay trong pr-fast, < 5 phut"]
    L3["Integration test — pipeline nhieu system, 1 shard gia, nhieu client gia<br/>chay trong nightly"]
    L4["Golden-master replay — 259.200 tick, so hash voi golden file<br/>chay trong nightly"]
    L5["Soak test — 6 thang game lien tuc + chaos (kill pod)<br/>chay trong nightly, bao cao rieng"]
    L1 --> L2 --> L3 --> L4 --> L5
    classDef wide fill:#1f6f54,stroke:#124634,color:#fff
    classDef narrow fill:#6f1f4f,stroke:#3e102c,color:#fff
    class L1 wide
    class L5 narrow
```

Tỷ lệ số lượng test theo tầng (mục tiêu, không phải luật cứng): **L1 ~70%, L2 ~15%, L3 ~10%, L4+L5 ~5%** nhưng chạy toàn bộ matrix tick nên thời gian wall-clock lại dồn vào L4/L5 — đây là lý do chúng chạy ở `nightly`, không ở `pr-fast`.

### 9.2. Unit test cho công thức kinh tế

**Luật bắt buộc:** mỗi công thức trong `KpiEngineSystem` (CM, BEP, CCC, FCF, EP, DOL, ROIC, LTV:CAC, Burn Multiple, DCF) phải có **tối thiểu 3 test case** (đã nêu ở §4.2, M-20):

1. **Test đối chiếu kịch bản gốc** — dùng đúng số liệu trong `kich_ban_game.md` (ví dụ CM từ Kịch bản 1: `+32.000 / -500 / +21.000`, §0 mục 2). Nếu số không khớp, hoặc công thức sai, hoặc tài liệu nguồn có mâu thuẫn (báo ngay, không tự "sửa cho khớp").
2. **Test biên** — input = 0, input âm bị từ chối đúng cách, mẫu số = 0 trả `NULL` không trả lỗi chia 0 (§5.4).
3. **Test tính hai đường độc lập** — ví dụ `Cash(ledger)` so với `Cash(bộ đếm cộng dồn thủ công trong test)`; `CAC` tính từ `KpiSnapshot` so với tính lại từ `marketing_spend_vnd / new_customers` thô.

```csharp
// Vi du khung test cho CM, dung dung so lieu Kich ban 1 / Lua chon B
[Theory]
[InlineData(/* list */ 75_000, /* discount bps */ 2000, /* cogs */ 24_000,
            /* commission bps tren net */ 2500, /* packaging */ 1_000, /* expected CM */ 21_000)]
public void ContributionMargin_MatchesScenario1_ChoiceB(
    long listVnd, int discountBps, long cogsVnd, int commissionBps, long packagingVnd, long expectedCmVnd)
{
    var net = Money.FromVnd(listVnd).ApplyRate(Rate.OneHundredPercent - Rate.FromBps(discountBps), Rounding.HalfAwayFromZero);
    var commission = net.ApplyRate(Rate.FromBps(commissionBps), Rounding.HalfAwayFromZero);
    var cm = net - commission - Money.FromVnd(cogsVnd) - Money.FromVnd(packagingVnd);
    Assert.Equal(Money.FromVnd(expectedCmVnd), cm);
}
```

### 9.3. Property-based test (FsCheck)

Bất biến phải giữ với **mọi** input hợp lệ, không chỉ case đã nghĩ ra:

| Bất biến | Phát biểu | Đã nêu ở |
| :--- | :--- | :--- |
| `INV-LEDGER-01` | ∀ `JournalEntry`: ∑Nợ = ∑Có | §6.4 L4 |
| `INV-MONEY-02` | `MoneyAllocator.SplitEven` luôn tổng đúng số gốc | §3.4.2 |
| `INV-TIME-01`/`02` | `MaxTicksPerFrame` không đổi kết quả; tick→thời gian độc lập tải | §3.1 |
| `INV-DETERMINISM-01` | Cùng seed + cùng command ⇒ cùng state hash, chạy 2 process riêng | §3.4.4 |
| `INV-MARKET-01` (mới, M-38) | ∑ phân bổ = TAM, không tạo/mất khách | §4.2b |
| `INV-MONEY-FX-01` (mới, §14) | Quy đổi khứ hồi không đổi tổng tiền | §14.7 |

Mỗi bất biến chạy 1.000–10.000 input ngẫu nhiên (seed cố định cho CI để test tái lập được khi fail — nếu FsCheck tìm input gây fail, nó in seed + input tối giản, dev chạy lại chính xác input đó).

### 9.4. Golden-master replay

Đã thiết kế cơ chế ở §3.5. Quy trình CI: `nightly` chạy Replay Runner từ `tests/golden/snapshot-t0` + journal chuẩn, so hash tại 4 mốc (tick 0, 43200, 129600, 259200) với golden file trong repo. Lệch → fail kèm diff state + command cuối trước khi lệch (§3.5.3). Golden file **chỉ** được regenerate qua `make regen-golden` kèm review diff — không bao giờ tự động ghi đè.

### 9.5. Soak test

Chạy **6 tháng game (259.200 tick)** liên tục ở chế độ tập lái tốc độ 32x (~2,25 giờ thực) mỗi `nightly`, cộng thêm kịch bản chaos riêng cho server:

* **Soak kinh tế**: không có company nào đạt `Cash < 0` ngoài state machine Solvency; `TrialBalance` cân ở mọi day boundary; không rò bộ nhớ (RSS tăng tuyến tính rồi chững, không tăng vô hạn).
* **Soak chaos server**: `kill -9` pod SimHost ngẫu nhiên giữa tick, xác nhận khởi động lại từ snapshot+WAL cho đúng state hash (M-33); ngắt kết nối 60 client ngẫu nhiên, xác nhận reconnect đúng (M-36).
* **Soak faucet/sink**: chạy kèm `EconomyHealthMonitor` (M-44), assert cung tiền tính 2 đường khớp tuyệt đối sau 259.200 tick.

### 9.6. CI — ba pipeline (đã nêu ở §1.4, chi tiết hóa)

| Pipeline | Khi chạy | Nội dung | Ngân sách thời gian |
| :--- | :--- | :--- | :--- |
| `pr-fast` | mọi PR | Build Sim Core, unit test (§9.2), property test nhanh (§9.3, n nhỏ) | < 5 phút |
| `nightly` | mỗi đêm + theo yêu cầu | Build Unity Windows, golden-master replay (§9.4), soak 6 tháng game (§9.5), smoke test client (§8.1 ngân sách), property test đầy đủ (n lớn) | < 90 phút |
| `release` | tag release | Build + sign + upload channel, chạy lại toàn bộ `nightly` trên build Release | — |

---

## 10. QUY TRÌNH BÀN GIAO CHO TESTER

### 10.1. Gói bàn giao (handoff package)

Mỗi module hoặc nhóm module hoàn thành, Tech Lead bàn giao gói gồm:

1. **Phạm vi thay đổi** — danh sách module (mã M-xx), file/namespace đã đổi, liên kết PR.
2. **Cách chạy** — lệnh `dotnet test`, lệnh build client Dev (có bật `M-31 DebugConsole`), lệnh khởi động SimHost local (`docker-compose up simhost-dev`) nếu liên quan module online.
3. **Dữ liệu mẫu** — bộ CSV/JSON cấu hình dùng để test (menu, nhà cung cấp, kịch bản), seed cụ thể để tái lập; nếu là module online, kèm `worldSeed` + 2 tài khoản test.
4. **Rủi ro đã biết** — bug đã biết nhưng chưa sửa (ví dụ do phụ thuộc module chưa build), giới hạn hiệu năng đã chấp nhận, bất biến chưa có test bảo vệ.
5. **Tiêu chí "test được"** — copy nguyên văn cột tương ứng từ bảng §4.2/§4.2b, để Tester biết chính xác kỳ vọng.
6. **Golden/replay bundle** (nếu có) — `.cpreplay` để Tester tái lập chính xác state đã dùng khi dev tự kiểm tra.

### 10.2. Cheat console (M-31 DebugConsole)

Chỉ bật ở build Dev/QA (`#if CP_DEBUG_CONSOLE`), không có trong build Release online. Lệnh tối thiểu phải có khi bàn giao:

| Lệnh | Tác dụng |
| :--- | :--- |
| `jumpTick <n>` | Chạy nhanh tới tick n (chế độ tập lái only). |
| `forceSeed <worldSeed>` | Khởi tạo lại sim với seed cụ thể. |
| `injectEvent <eventType> <params>` | Bơm biến cố cụ thể (mưa, thanh tra, đối thủ mở quán...) để test phản ứng. |
| `setCash <companyId> <amountVnd>` | Đặt tiền mặt test (chỉ Dev/QA, không khả dụng trên SimHost production). |
| `dumpState <format>` | Xuất toàn bộ `WorldState` hiện tại ra CSV/JSON (§10.3). |
| `assertTrialBalance` | Chạy ngay `TrialBalance.AssertBalanced` (§6.4) và in kết quả. |
| `replayFrom <snapshotId> <journalRange>` | Chạy Replay Runner (§3.5) ngay trong console, dừng ở tick chỉ định. |
| `killShard` / `reconnectClient <id>` | Mô phỏng chaos test (§9.5) thủ công trong môi trường QA. |

Mọi lệnh phải có **unit test gọi được** (tiêu chí "test được" của M-31, §4.2) — Tester không được là người đầu tiên phát hiện lệnh console bị lỗi.

### 10.3. Dump CSV/JSON

```
dump/
  ledger_<companyId>_<tick>.csv      -- JournalEntry + JournalLine, cot khop schema SQL §5.3
  kpi_<companyId>_<tick>.json        -- KpiSnapshot day/week/month/quarter, kem tu so/mau so (§5.4)
  worldstate_<tick>.json             -- toan bo WorldState, de doi chieu thu cong
  trialbalance_<tick>.csv            -- tung account_code + so du, de Tester tu kiem ∑No=∑Co
```

Yêu cầu bắt buộc (tiêu chí test được của M-31): **mở được bằng Excel/pandas không cần xử lý thêm**, cột khớp đúng tên trường trong schema §5. Đây là kênh chính để Tester đối chiếu số liệu với kịch bản gốc mà không cần đọc code C#.

---

## 11. BẢNG RỦI RO KỸ THUẬT

Tổng hợp rủi ro online đã nêu rải rác (brief 00a RISK-M01..M10, brief 00b RISK-M11..M15) cộng rủi ro kỹ thuật thuần của kiến trúc này.

### 11.1. Rủi ro lạm dụng/kinh tế vĩ mô (từ brief, quy chiếu sang biện pháp kỹ thuật)

| Mã | Rủi ro | Biện pháp kỹ thuật (module chịu trách nhiệm) |
| :--- | :--- | :--- |
| RISK-M01 | Người chơi online nhiều giờ áp đảo | `OfflineOperationsSystem` (M-40) + `OfflineEfficiencyCap`; phần thưởng không theo số lần bấm. |
| RISK-M02 | Lệch múi giờ giờ vàng | Lịch nhu cầu theo giờ **game** (`DemandSystem`, M-08), nhiều shard theo múi giờ thực khi scale. |
| RISK-M03 | Tài khoản phụ tự góp vốn/thổi giá/review | `ReputationTrustSystem` (M-39) phát hiện cụm tài khoản; giới hạn giao dịch tài khoản mới; test chaos 5 tài khoản thông đồng (§4.2b). |
| RISK-M04 | Thông đồng độc quyền nhóm | Cho phép về luật, nhưng `EconomyHealthMonitor` (M-44) phát hiện HHI cao bất thường → cảnh báo vận hành, không chặn cứng ở code. |
| RISK-M05 | Người mới bị chiếm hết mặt bằng tốt | Vòng đời lease có hạn (`RentLeaseSystem`, §3.3 Phase E) + `AuctionSystem` (M-46) phân phối lại khi hết hạn/thanh lý. |
| RISK-M06 | Lạm phát/giảm phát | Faucet/sink rõ ràng (thuế, phí, khấu hao, hao hụt, **đấu giá** — M-46); `EconomyHealthMonitor` (M-44) tính cung tiền 2 đường. |
| RISK-M07 | Griefing phi kinh tế | Mọi hành động tấn công có chi phí thật trong ledger của chính kẻ tấn công — hệ quả tự động của R4/R7 (§2.3), không cần cơ chế riêng. |
| RISK-M08 | Bỏ game giữa hợp đồng dài hạn | `NpcFillDirector` (M-41) tiếp quản vị thế theo đúng điều khoản `ContractEngine` (M-37). |
| RISK-M09 | RMT (mua bán tiền thật) | Giới hạn chuyển tiền một chiều, log giao dịch bất thường → `AntiCheatSentinel` (M-43). |
| RISK-M10 | Người chơi mạnh kiểm soát chuỗi cung ứng | Thuế lũy tiến theo quy mô (tham số kinh tế, không phải code cứng), `EconomyHealthMonitor` cảnh báo thị phần. |
| RISK-M11 | Đầu cơ tỷ giá thay vì kinh doanh | Chỉ cho mua forward/ngoại tệ gắn nghĩa vụ thương mại thật; trần vị thế theo doanh thu (§14.4). |
| RISK-M12 | Chọn quốc gia dễ để farm | Cân bằng tham số (Chuyên gia Kinh tế), không phải biện pháp kỹ thuật — kỹ thuật chỉ đảm bảo chỉ số chuẩn hóa đúng (§14, bảng xếp hạng). |
| RISK-M13 | Chuyển giá giữa 2 company cùng người chơi | Giá giao dịch nội bộ (B2B qua `ContractEngine`) phải trong biên độ giá thị trường (`MarketClearing`, M-38) mới được chấp nhận; vượt biên độ bị đánh dấu cho điều tra. |
| RISK-M14 | Arbitrage tỷ giá chéo | Mọi tỷ giá chéo suy ra từ tỷ giá so với USD + spread; **không lưu tỷ giá chéo độc lập** (§14.2) — loại bỏ cơ hội arbitrage bằng kiến trúc, không bằng luật chơi. |
| RISK-M15 | Lợi dụng làm tròn để tạo tiền | Quy tắc làm tròn một chiều nhất quán (`Rounding.HalfAwayFromZero` mặc định, §3.4.2); bất biến round-trip có property test (`INV-MONEY-FX-01`, §14.7). |

### 11.2. Rủi ro kỹ thuật thuần (không từ brief)

| # | Rủi ro | Hệ quả nếu xảy ra | Giảm thiểu |
| :--- | :--- | :--- | :--- |
| T-01 | `M-20 KpiEngine` và `M-23 EventDirector` là module XL, dễ trễ tiến độ | Chậm đường găng (§4.3) | Chẻ sub-task theo từng công thức/kịch bản ngay ở sprint planning (§4.3). |
| T-02 | `M-35 ReadModelSync` là module XL bị đánh giá thấp (§4.5) | Bandwidth vượt ngân sách §8.2, hoặc scope filter rò dữ liệu company khác | Phân bổ 2 người × 4 tuần; viết property test delta-vs-full **trước** khi tối ưu. |
| T-03 | Thay đổi thứ tự `ISimSystem` trong pipeline (§3.3) không được review kỹ | Vỡ golden-master âm thầm, hoặc sai số kinh tế không ai nhận ra ngay | Golden-master test chặn ở CI (§9.4); đổi thứ tự bắt buộc qua review + chủ ý cập nhật golden file. |
| T-04 | `DB growth` (§8.2) vượt dự tính nếu nhiều company hoạt động mạnh hơn kỳ vọng | Chi phí hạ tầng vượt §8.4, truy vấn chậm | Partition theo tháng game (§5.3); có đường đi nén LedgerDelta cũ (§5.5) sẵn sàng. |
| T-05 | Catch-up policy online (§3.1) hạ chất lượng mô phỏng dưới tải cao, người chơi không được báo đúng lúc | Trải nghiệm tệ mà không ai biết nguyên nhân | `SpeedDegraded`/cảnh báo tương đương phải phát event UI thấy được (M-30), không âm thầm. |
| T-06 | Hai vòng phụ thuộc dữ liệu theo tick (`M-38↔M-08`, `M-37↔M-39`, §4.4) bị code sai thành đọc-ngược | Vi phạm determinism, kết quả phụ thuộc thứ tự thực thi ngoài ý muốn | Comment bắt buộc `// reads previous-tick value by design` + test riêng xác nhận không có đọc ngược trong cùng tick. |
| T-07 (mới, §14) | Thêm `CurrencyCode` vào `Money` phá vỡ mọi chỗ đang giả định VND ngầm ở §5–§6 | Lỗi compile hàng loạt hoặc, tệ hơn, lỗi runtime âm thầm cộng nhầm 2 tiền tệ | Analyzer cấm phép toán giữa `Money` khác `Currency` (§14.1); migration tại M0–M1 trước khi có nhiều code phụ thuộc (đã nêu ở lộ trình brief 00b). |
| T-08 (mới, §15) | `PostMortemSystem` (M-24, §3.3) sinh chuỗi tiếng Việt cứng từ v0.1/v0.2, chưa thiết kế cho i18n | Bản tiếng Anh thiếu nội dung quan trọng nhất của game (DEC-033) | Xem đánh giá chi tiết ở §15.5; cần sửa trước M2 theo lộ trình i18n brief 00c. |

---

## 12. PHÂN RÃ MODULE — RÀ SOÁT LỚP MẠNG/ONLINE

Nhiệm vụ gốc yêu cầu 13 module mạng/online mới. Rà soát bảng §4.1/§4.2b (đã viết đầy đủ ở v0.2) cho thấy **12/13 đã có**, chỉ thiếu `AuctionSystem` — đã được chèn làm **M-46** trực tiếp vào §4.1, §4.2b, §4.4 và §4.5 (xem CHANGELOG v0.3). Bảng dưới là ánh xạ xác nhận, không viết lại nội dung:

| Tên yêu cầu (nhiệm vụ gốc) | Module đã có ở §4 | Trạng thái |
| :--- | :--- | :--- |
| NetworkSyncSystem | `M-33 ShardHost` + `M-34 CommandGateway` + `M-35 ReadModelSync` + `M-36 SessionPresence` | Đã có, chia thành 4 module vì 4 trách nhiệm tách biệt (vòng đời shard / ingress command / egress read-model / presence) — gộp thành một module sẽ vi phạm nguyên tắc "một module = một trách nhiệm" đã dùng cho toàn bộ §4. |
| ContractEngine | `M-37 ContractEngine` | Đã có. |
| AntiCheatSystem | `M-43 AntiCheatSentinel` | Đã có. |
| OfflineSimulationSystem | `M-40 OfflineOperationsSystem` | Đã có. |
| NpcFillSystem | `M-41 NpcFillDirector` | Đã có. |
| ReputationSystem | `M-39 ReputationTrustSystem` | Đã có (gộp Reputation + Trust/Credit vì cùng vòng phản hồi với `ContractEngine`, §4.4). |
| MarketplaceSystem (mặt bằng/lao động/nguyên liệu) | `M-38 MarketClearing` | Đã có — một module xử lý cả 4 thị trường yếu tố (hàng hóa, mặt bằng, lao động, nguyên liệu) vì đều dùng chung cơ chế phân bổ cung-cầu; tách thành 4 module riêng sẽ trùng lặp logic matching. |
| AuctionSystem | **`M-46 AuctionSystem`** (mới, v0.3) | **Thiếu, đã bổ sung.** Phụ thuộc `M-22 Solvency`, `M-38 MarketClearing`, `M-06 Ledger`; mốc M5; tiêu chí test ở §4.2b. |

**Không có module nào khác cần thêm.** `AgentLodSystem` (M-42) và `EconomyHealthMonitor` (M-44) và `AuditedDisclosure` (M-45) không nằm trong danh sách 13 module gốc nhưng đã tồn tại từ v0.2 vì lý do kiến trúc riêng (AI-LOD cho hiệu năng, quan trắc kinh tế, due diligence) — giữ nguyên.

---

## 13. LỘ TRÌNH M0–M6 (HỢP NHẤT)

Hợp nhất thứ tự build module (§4.5), lộ trình đa tiền tệ (brief 00b §9) và lộ trình i18n (brief 00c §8) vào một bảng duy nhất.

| Mốc | Module (§4.5) | Đa tiền tệ (§14) | I18n (§15) | Điều kiện ra mốc |
| :--- | :--- | :--- | :--- | :--- |
| **M0** | M-02→M-28 + 4 module mạng (M-33..M-36) | `Money` đa tiền tệ + bảng tỷ giá deterministic + ledger 3 lớp **ngay từ đầu** (§14.1–§14.3) — không làm sau vì sẽ phải migrate toàn bộ sổ sách | Lớp i18n (key→string, 2 locale) có mặt từ dòng code UI đầu tiên (§15.1) | 1 shard chạy thật, 2 client kết nối, gửi command vô nghĩa, nhận delta; `Money` đã mang `CurrencyCode` trong mọi chữ ký hàm từ dòng đầu. |
| **M1** | M-07→M-21, M-31 | — (chưa có quốc gia thứ 2) | — | Kinh tế một người bán, một quốc gia, chạy qua hạ tầng server. |
| **M2** | M-17→M-32 | Một quán, một quốc gia, một tiền tệ; báo cáo song song tiền tệ chức năng + USD (§14.3 L3) | 100% UI tĩnh + quy tắc nghiệp vụ có cả 2 bản; sửa `PostMortemSystem` theo §15.5 **trước khi** viết nội dung Post-Mortem tiếng Anh | Một quán đầy đủ + báo cáo 4 cấp, đọc được bằng 2 ngôn ngữ, ghi sổ đúng 1 tiền tệ chức năng. |
| **M3** | M-26→M-44 (MarketClearing, ContractEngine, AgentLOD, EconomyHealthMonitor) | Thị trường thứ hai (Nhật Bản) + nhập khẩu cơ bản + lãi/lỗ tỷ giá **đã thực hiện** (§14.3, ví dụ §14.6) | Post-Mortem bắt đầu tiếng Việt, bản tiếng Anh song song khi nội dung ổn định | N người bán, 2 quốc gia, hợp đồng nhập khẩu xuyên tiền tệ hoạt động nguyên tử (§14.4). |
| **M4** | M-39→M-43 (Reputation, OfflineOps, EventDirector, PostMortem, WhatIf, AntiCheat) | Đánh giá lại cuối kỳ, lỗ tỷ giá **chưa thực hiện**, hợp đồng kỳ hạn, hợp đồng xuyên biên giới giữa người chơi (§14.4, RISK-M11) | Hoàn thiện bản tiếng Anh cho microcopy giáo dục + Post-Mortem (brief 00c §8) | Thị trường vốn + playtest 24 người; offline ops và anti-cheat bắt buộc có trước khi mời người ngoài. |
| **M5** | M-45, M-41 (đầy đủ), **M-46 AuctionSystem** | Khách du lịch trả ngoại tệ, thanh toán thẻ quốc tế, báo cáo hợp nhất đa quốc gia + CTA (§14.3) | QA kiểm tra không còn chuỗi hard-code (brief 00c §8) | Thị trường mặt bằng/lao động mở; NPC Fill đầy đủ; Auction đóng vòng đời thanh lý; tiền tệ hiển thị cho khách du lịch hoạt động đúng. |
| **M6** | Không module mới — cân bằng, chống lạm dụng, playtest 60 người, hardening | Mở 4 thị trường quốc gia còn lại (CN, KR, VN đã có, EU/thêm); cân bằng xếp hạng toàn cầu | Sẵn sàng thêm locale thứ 3+ không đổi schema (§15.4) | Shard ổn định ở 60 CCU, 6 quốc gia tham số đầy đủ, kiến trúc currency/i18n không cần sửa để mở rộng tiếp. |

**Hai cảnh báo tiến độ mới (ngoài hai cảnh báo module đã nêu ở §4.5):**

1. **`Money` đa tiền tệ phải vào M0, không phải "thêm sau".** Brief 00b nói rõ: gắn `CurrencyCode` sau M1 nghĩa là migrate lại toàn bộ ledger đã viết — đúng hệ quả mà §5.5 (migration save) đã cảnh báo cho `stateVersion`. Chi phí trì hoãn ở đây lớn hơn chi phí làm đúng từ đầu.
2. **`PostMortemSystem` (M-24) phải được review/sửa kiến trúc chuỗi trước M2**, không phải trước M4. Nếu để tới M4 mới phát hiện nó hard-code tiếng Việt (xem §15.5), toàn bộ nội dung giáo dục đã viết ở M1–M3 phải viết lại cấu trúc (không phải viết lại nội dung) — lãng phí thời gian Giảng viên.

---

## 14. KIẾN TRÚC ĐA TIỀN TỆ

Tích hợp `docs/phase1/00b_brief_da_tien_te.md` (DEC-020..DEC-027). Mục này **mở rộng** §5.2 (kiểu `Money`) và §6 (Ledger) — không thay thế. Mọi nguyên tắc double-entry, event sourcing, và 5 lớp phòng thủ ∑Nợ=∑Có ở §6.4 **vẫn áp dụng y nguyên cho tiền tệ chức năng (L2) của từng company**; §14 chỉ thêm `CurrencyCode` làm một chiều dữ liệu mới, không đổi bất biến cốt lõi.

### 14.1. Kiểu `Money` đa tiền tệ

**Thay đổi so với §5.2:** `Money` không còn chỉ bọc `long` đơn vị VNĐ — nó mang theo `CurrencyCode` và số chữ số thập phân (`MinorUnitDigits`) tra theo tiền tệ (DEC-021, DEC-022). **Hủy** cách hiểu "1 `long` = 1 VNĐ" làm giả định ngầm toàn hệ thống; cách hiểu mới là "1 `long` = 1 đơn vị nhỏ nhất (minor unit) của **đúng một** `CurrencyCode`".

```csharp
// CapitalPulse.Sim/Primitives/Money.cs — v0.3, thay the hoan toan dinh nghia §5.2
namespace CapitalPulse.Sim.Primitives;

public enum CurrencyCode : byte { VND = 0, USD = 1, CNY = 2, JPY = 3, KRW = 4, EUR = 5 }
// Them tien te thu 7: chi them 1 gia tri enum + 1 dong trong CurrencyMeta.Table (§14.8). Khong doi kieu Money.

public static class CurrencyMeta
{
    public readonly record struct Meta(int MinorUnitDigits, string IsoSymbolPrefix);

    // Nguon su thuc duy nhat cho so chu so thap phan — KHONG hard-code o bat ky noi nao khac.
    public static readonly ImmutableArray<Meta> Table = ImmutableArray.Create(
        new Meta(0, "VND"),  // VND: 0 chu so, 1 dong
        new Meta(2, "USD"),  // USD: 2 chu so, 1 cent
        new Meta(2, "CNY"),  // CNY: 2 chu so
        new Meta(0, "JPY"),  // JPY: 0 chu so
        new Meta(0, "KRW"),  // KRW: 0 chu so
        new Meta(2, "EUR")); // EUR: 2 chu so

    public static int MinorUnitDigits(CurrencyCode c) => Table[(byte)c].MinorUnitDigits;
}

/// <summary>
/// Tien co ma tien te. Don vi noi bo: 1 don vi nho nhat (minor unit) CUA DUNG MOT CurrencyCode.
/// Vi du Money.Of(50_000, VND) = 50.000 dong; Money.Of(450, USD) = $4.50 (450 cent).
/// </summary>
[MessagePackObject]
public readonly struct Money : IEquatable<Money>
{
    [Key(0)] public readonly long         MinorUnits;
    [Key(1)] public readonly CurrencyCode Currency;

    private Money(long minorUnits, CurrencyCode currency) { MinorUnits = minorUnits; Currency = currency; }

    public static Money Zero(CurrencyCode c) => new(0, c);
    public static Money Of(long minorUnits, CurrencyCode c) => new(minorUnits, c);

    /// <summary>NEM MoneyCurrencyMismatchException neu khac Currency. Day la hang rao runtime cuoi cung;
    /// hang rao chinh la analyzer CP0004 (duoi) chan ngay luc compile.</summary>
    public static Money operator +(Money a, Money b)
    {
        if (a.Currency != b.Currency)
            throw new MoneyCurrencyMismatchException(a.Currency, b.Currency, "operator +");
        return new(checked(a.MinorUnits + b.MinorUnits), a.Currency);
    }
    public static Money operator -(Money a, Money b)
    {
        if (a.Currency != b.Currency)
            throw new MoneyCurrencyMismatchException(a.Currency, b.Currency, "operator -");
        return new(checked(a.MinorUnits - b.MinorUnits), a.Currency);
    }

    public static Money operator *(Money a, long qty) => new(checked(a.MinorUnits * qty), a.Currency);
    public Money ApplyRate(Rate r, Rounding mode) => new(IntMath.MulDiv(MinorUnits, r.Bps, 10_000, mode), Currency);

    public bool Equals(Money o) => MinorUnits == o.MinorUnits && Currency == o.Currency;
}

public sealed class MoneyCurrencyMismatchException : InvalidOperationException
{
    public MoneyCurrencyMismatchException(CurrencyCode a, CurrencyCode b, string op)
        : base($"Khong duoc {op} giua {a} va {b}. Dung IFxRateProvider de quy doi truoc.") { }
}
```

**Phòng thủ ở compile-time, không chỉ runtime (DEC-022 yêu cầu):** Roslyn analyzer mới **`CP0004`** (cùng họ với `CP0001`..`CP0003` đã có ở §1.4/§7.5) quét `CapitalPulse.Sim` và `CapitalPulse.Presentation`: nếu hai biểu thức `Money` ở hai bên một toán tử `+`/`-` không thể chứng minh tĩnh là cùng `CurrencyCode` (ví dụ một bên là hằng số `CurrencyCode.VND`, bên kia là field/param không gắn `[FixedCurrency(VND)]`), build fail ngay — không chờ tới runtime mới bắt được lỗi.

### 14.2. Biểu diễn tỷ giá — decimal scale cố định, time-series deterministic

**Không dùng `float`/`double`** (nhất quán với §3.4.2), và **không dùng `decimal`** (nhất quán với lý do loại `decimal` ở §5.2) cho tỷ giá — dùng `long` với scale cố định `1e-6` (micro-rate), đủ độ chính xác cho mọi cặp tiền tệ trong bảng (USD/VND ~25.400, USD/JPY ~150 đều biểu diễn chính xác ở scale này).

```csharp
/// <summary>Ty gia = soLuongTien1Dong1 doi duoc tien2, scale co dinh 1e-6 (micro-rate). KHONG phai float.</summary>
public readonly record struct FxRate(long MicroRate)
{
    public static FxRate FromDecimalString(string s) // chi dung o bien he thong (CSV baseline cua Chuyen gia Kinh te)
        => new(checked((long)(decimal.Parse(s, CultureInfo.InvariantCulture) * 1_000_000m)));

    public Money Convert(Money amount, CurrencyCode to, Rounding mode)
        => Money.Of(IntMath.MulDiv(amount.MinorUnits, MicroRate, 1_000_000, mode), to);
}

/// <summary>
/// Moi ty gia LUON suy qua USD (RISK-M14, §11.1) — khong luu ty gia cheo doc lap.
/// Time-series deterministic: sinh tu RngStream rieng, seed tu worldSeed (nhat quan voi §3.4.1).
/// </summary>
public interface IFxRateProvider
{
    /// <summary>Ty gia hieu luc tai tick nay. Doc tu time-series da sinh, KHONG sinh moi lan goi
    /// (se pha determinism neu goi nhieu lan trong 1 tick cho ket qua khac nhau).</summary>
    FxRate RateToUsd(CurrencyCode from, int tick);

    /// <summary>Ty gia cheo, LUON tinh qua USD + spread cau hinh — khong co duong nao luu truc tiep.</summary>
    FxRate CrossRate(CurrencyCode from, CurrencyCode to, int tick)
    {
        if (from == to) return new FxRate(1_000_000); // 1.000000
        var fromToUsd = RateToUsd(from, tick);
        var usdToTo   = new FxRate(1_000_000_000_000 / RateToUsd(to, tick).MicroRate); // nghich dao, 128-bit khi can
        return new FxRate(IntMath.MulDiv(fromToUsd.MicroRate, usdToTo.MicroRate, 1_000_000, Rounding.HalfAwayFromZero));
    }
}

// Them mot RngStream moi (so 12) danh rieng cho FX, KHONG dung chung voi 12 stream da co o §3.4.1
// (them 1 lan goi o day se KHONG dich chuyen chuoi CustomerArrival... dung nguyen tac tach stream).
public enum RngStreamFx : byte { FxDailyWalk = 12 }
```

`FxRateProvider` nội bộ sinh một **random-walk có xu hướng + cú sốc theo biến cố** (tham số do Chuyên gia Kinh tế chốt, DEC-025) từ `RngStreamFx.FxDailyWalk`, lưu trong `WorldState` giống mọi RNG stream khác (§3.4.1) — vì vậy tỷ giá **replay được** như mọi thứ khác trong Simulation Core, và một bug report về "lỗ tỷ giá bất thường" tái lập được 100% từ snapshot + journal.

### 14.3. Ledger đa tiền tệ — ba lớp L1/L2/L3

Mở rộng `JournalLine` (§6.2) để mang **cả giá trị gốc (L1) và giá trị quy đổi (L2)** trong cùng một dòng bút toán — không tách thành 2 bảng, để không phá vỡ bất biến ∑Nợ=∑Có đã có:

```csharp
// Mo rong §6.2. JournalLine van chi mot ben co gia tri (Dr XOR Cr), nhung gia tri do
// gio la Money CUA TIEN TE CHUC NANG cua company (L2) — dung nhu truoc, KHONG doi gi.
// Phan MOI la truong FxContext di kem, chi co khi giao dich goc KHAC tien te chuc nang.
public readonly record struct JournalLine(
    AccountCode Account,
    Money       Debit,          // L2 — tien te CHUC NANG, dung de BuildTrialBalance nhu §6.4
    Money       Credit,         // L2
    CostCenter  Dimension,
    FxContext?  Fx = null);     // null neu giao dich cung tien te chuc nang (truong hop pho bien nhat)

/// <summary>Luu lai L1 (goc) + ty gia da ap dung, CHI de truy nguyen/audit — khong tham gia ∑No=∑Co.</summary>
public readonly record struct FxContext(
    Money   OriginalAmount,     // L1 — dung tien te giao dich goc, vi du 2.000.000 JPY
    FxRate  RateApplied,        // ty gia da dung de ra so L2
    int     RateAsOfTick);      // tick lay ty gia (spot ngay giao dich hoac closing rate cuoi ky, §14.3.1)
```

**Nguyên tắc bắt buộc (không thỏa hiệp, tương tự R2/R4 ở §2.3):**

* `TrialBalance.AssertBalanced` (§6.4) **chỉ** cộng trường L2 — bất biến ∑Nợ=∑Có không bao giờ phải so sánh giá trị ở hai tiền tệ khác nhau.
* `FxContext` là **metadata audit**, không phải input của bất biến kế toán. Xóa toàn bộ `FxContext` khỏi database (hypothetically) không làm sổ sách sai, chỉ mất khả năng truy nguyên tỷ giá — đúng tinh thần "tầng 2/3 tái tạo được" của §5.3, ở đây áp dụng cho metadata FX.
* **Quy tắc tỷ giá áp dụng theo loại khoản mục (DEC "L1 ghi theo spot, khoản mục tiền tệ đánh giá lại theo closing rate")**, bám đúng bảng §3.2 của brief 00b:

| Khoản mục | Tỷ giá dùng cho L2 |
| :--- | :--- |
| Doanh thu/chi phí phát sinh | Spot tick giao dịch |
| Khoản mục tiền tệ còn dư cuối kỳ (tiền, AR, AP, nợ vay ngoại tệ) | Closing rate cuối kỳ → sinh `UnrealizedFxGainLoss` |
| Khoản mục phi tiền tệ (TSCĐ, tồn kho, trả trước) | Historical rate ngày phát sinh, **không đánh giá lại** |

* **Chênh lệch tỷ giá tách 3 loại** (đúng §3.1 brief 00b), mỗi loại một `AccountCode` riêng để `KpiEngine` (M-20) không trộn lẫn: `RealizedFxGainLoss` (vào P&L, có ảnh hưởng dòng tiền), `UnrealizedFxGainLoss` (vào P&L, **không** ảnh hưởng dòng tiền — phải gắn `IsCashAccount = false`, nhất quán với metadata §6.1), `TranslationAdjustmentOci` (vào vốn chủ sở hữu, Phase sau khi có hợp nhất đa công ty con).
* **Projection USD (L3) chỉ ở read-model**, không bao giờ ghi vào `ledger_event`/`journal_entry` (DEC "không ghi sổ trực tiếp bằng USD cho quán VN"): `ReadModelProjectionSystem` (M-29) gọi `IFxRateProvider.RateToUsd(functionalCurrency, tick)` khi build `KpiDashboardRM`/bảng xếp hạng, publish thêm field `*_Usd` song song field gốc — **không thay thế** field tiền tệ chức năng (nhất quán DEC-026: HUD hiển thị được cả 2, sổ sách luôn ghi 1).

### 14.4. Transaction xuyên company khác tiền tệ chức năng — nguyên tử 2 phía

Đây là mở rộng trực tiếp của nguyên tắc đã có ở §1 (D-05: "giao dịch xuyên company là một transaction nguyên tử ghi bút toán cân đối ở cả hai bên") và module `M-37 ContractEngine`. Khi hai company có tiền tệ chức năng khác nhau (ví dụ góp vốn USD→KRW, cho vay JPY→VND, B2B xuyên biên giới):

```csharp
// CapitalPulse.Sim/Contracts/CrossCompanyFxTransferPostingRule.cs
public sealed class CrossCompanyFxTransferPostingRule
{
    public void Post(ILedger ledgerA, ILedger ledgerB, IFxRateProvider fx, int tick,
                      CompanyId from, CompanyId to, Money amountInSettlementCurrency)
    {
        // amountInSettlementCurrency la tien te THANH TOAN da chon trong dieu khoan hop dong (DEC-027) —
        // KHONG mac dinh la tien te cua mot trong hai ben.
        var fromLeg = fx.ConvertTo(amountInSettlementCurrency, ledgerA.FunctionalCurrency, tick);
        var toLeg   = fx.ConvertTo(amountInSettlementCurrency, ledgerB.FunctionalCurrency, tick);

        // Ca hai ve ghi trong CUNG MOT scope giao dich logic (cung tick, cung EventId goc) —
        // neu mot ve nem exception, SimHost phai rollback ca hai (giong §6.4 L1 constructor
        // nhung o muc 2 ledger: dung mot EconomicIntent chung cho PostingRule nay).
        ledgerA.Post(LedgerEventType.CrossCompanyTransferOut, tick, "Chuyen tien xuyen company",
            new[] { JournalLine.Dr(AccountCode.PayableOrReceivable, fromLeg), /* Cr Cash */ },
            idempotencyKey: $"{tick}:XferOut:{from}:{to}", payload: amountInSettlementCurrency);

        ledgerB.Post(LedgerEventType.CrossCompanyTransferIn, tick, "Nhan tien xuyen company",
            new[] { /* Dr Cash */ JournalLine.Cr(AccountCode.PayableOrReceivable, toLeg) },
            idempotencyKey: $"{tick}:XferIn:{from}:{to}", payload: amountInSettlementCurrency);
    }
}
```

Vì cả hai `Post` chạy **trong cùng `AdvanceTick()` đơn luồng, đồng bộ** (§3.2 — không `async`, không thread pool), tính nguyên tử có được **miễn phí** từ kiến trúc tick: không có cửa sổ thời gian nào mà vế A đã ghi còn vế B chưa, vì không có gì khác chạy xen giữa hai lệnh `Post`. Nếu vế B ném `LedgerViolationException` (§6.2), toàn bộ tick phải được coi là chưa hoàn tất và `SimulationKernel` không tiến `_state.Tick` — đây là lý do `AdvanceTick` không được thiết kế commit-từng-phần.

### 14.5. i18n/l10n cho số — tách biệt khỏi tiền tệ chức năng

Theo DEC-034 (brief 00c): **định dạng hiển thị số** (dấu phân cách nghìn, vị trí ký hiệu) đi theo **locale ngôn ngữ UI**, còn **giá trị và mã tiền tệ** đi theo **tiền tệ chức năng** của company (Brief #02) — hai trục độc lập, cùng chạy qua một tầng formatting ở Presentation (không bao giờ ở Core, nhất quán R2 §2.3):

```csharp
// CapitalPulse.Presentation — KHONG o Core. Day la noi DUY NHAT duoc ghep "gia tri" + "cach doc".
public interface ILocalizedMoneyFormatter
{
    // locale: vi-VN hoac en-US (§15) — CHI anh huong dau phan cach/vi tri ky hieu.
    // money.Currency — CHI anh huong gia tri va ma tien te hien thi (VND, JPY, ...).
    string Format(Money money, LocaleCode locale);
    // vi du: Format(Money.Of(520, JPY), "en-US") => "JP¥520" (bang §2 brief 00b: JPY/CNY phai kem ISO)
    //        Format(Money.Of(520, JPY), "vi-VN") => "520 JP¥" (vi tri khac theo locale)
}
```

### 14.6. Ví dụ ghi bút toán nhập khẩu có tỷ giá

Dùng đúng số liệu §3.3 brief 00b: đặt 2.000.000 JPY, nhận hàng khi JPY/VND = 169,33, đánh giá lại cuối tháng khi JPY/VND tương ứng mức làm khoản phải trả tăng 14.120.000 VND, trả tiền khi JPY/VND = 176,39.

```csharp
public readonly record struct ImportGoodsReceivedIntent(
    int         CompanyId,          // company co functional currency = VND
    Money       ForeignPayable,     // L1: 2.000.000 JPY
    FxRate      RateAtReceipt,      // ty gia ngay nhan hang
    int         SupplierContractId
) : IEconomicIntent;

public sealed class ImportGoodsReceivedPostingRule : IPostingRule<ImportGoodsReceivedIntent>
{
    public void Post(ILedger ledger, int tick, in ImportGoodsReceivedIntent s)
    {
        // L2 = quy doi L1 sang VND theo ty gia ngay nhan (spot, dung quy tac §14.3)
        Money inventoryVnd = s.RateAtReceipt.Convert(s.ForeignPayable, CurrencyCode.VND, Rounding.HalfAwayFromZero);
        // = 338.660.000 VND

        ledger.Post(LedgerEventType.GoodsReceivedForeignCurrency, tick, "Nhan nguyen lieu nhap khau tu Nhat",
            lines: new[]
            {
                JournalLine.Dr(AccountCode.InventoryRaw, inventoryVnd, Fx: new FxContext(s.ForeignPayable, s.RateAtReceipt, tick)),
                JournalLine.Cr(AccountCode.ApSupplierForeign, inventoryVnd, Fx: new FxContext(s.ForeignPayable, s.RateAtReceipt, tick)),
            },
            idempotencyKey: $"{tick}:Import:{s.SupplierContractId}:receipt",
            payload: s);
        // No 338.660.000 = Co 338.660.000 -> CAN (bat bien §6.4 van dung tren L2)
    }
}

// Cuoi thang: danh gia lai khoan phai tra ngoai te theo closing rate (§14.3 bang quy tac)
public sealed class ForeignPayableRevaluationPostingRule
{
    public void Post(ILedger ledger, int tick, Money originalForeignPayable, FxRate closingRate, Money bookedVnd)
    {
        Money revaluedVnd = closingRate.Convert(originalForeignPayable, CurrencyCode.VND, Rounding.HalfAwayFromZero);
        Money unrealizedLoss = revaluedVnd - bookedVnd; // 352.780.000 - 338.660.000 = 14.120.000 (lo, No tang)

        ledger.Post(LedgerEventType.FxUnrealizedRevaluation, tick, "Danh gia lai khoan phai tra ngoai te cuoi ky",
            lines: new[]
            {
                JournalLine.Dr(AccountCode.UnrealizedFxGainLoss, unrealizedLoss), // No 14.120.000 — KHONG anh huong tien mat
                JournalLine.Cr(AccountCode.ApSupplierForeign,    unrealizedLoss), // Co 14.120.000
            },
            idempotencyKey: $"{tick}:FxRevalue:{originalForeignPayable}",
            payload: new { originalForeignPayable, closingRate });
        // Du no ApSupplierForeign sau but toan nay: 338.660.000 + 14.120.000 = 352.780.000
    }
}

// Ngay tra: tien mat thuc chi = du no da danh gia lai, KHONG phai gia goc luc nhan hang
ledger.Post(LedgerEventType.ReceivablePaid, tick, "Thanh toan nha cung cap Nhat (JPY/VND = 176,39)",
    lines: new[]
    {
        JournalLine.Dr(AccountCode.ApSupplierForeign, Money.FromVnd(352_780_000)),
        JournalLine.Cr(AccountCode.Cash,              Money.FromVnd(352_780_000)),
    },
    idempotencyKey: $"{tick}:Import:payment", payload: null);
```

Kết quả tái hiện đúng bài học của brief 00b §3.3: giá vốn tồn kho ghi nhận **338.660.000 VND** (không đổi, vì tồn kho là khoản mục phi tiền tệ, dùng historical rate), nhưng tiền mặt thực chi là **352.780.000 VND** — chênh **14.120.000 VND lỗ tỷ giá** nằm ở `UnrealizedFxGainLoss` rồi "hiện thực hóa" thành dòng tiền thật khi trả, đúng cơ chế "lãi giả lỗ thật" mà §6.3 đã dùng cho DSO — ở đây là phiên bản tỷ giá của chính bài học đó.

### 14.7. Test bất biến mới

| Bất biến | Phát biểu | Cách test |
| :--- | :--- | :--- |
| `INV-MONEY-FX-01` | Quy đổi khứ hồi (A→B→A) không đổi tổng tiền quá sai số làm tròn 1 đơn vị minor unit | Property test: ∀ `Money m`, ∀ cặp `(from, to)`, `abs(ConvertBack(Convert(m, to), from) - m) <= 1` theo đơn vị minor unit của `from`. |
| `INV-MONEY-FX-02` | Làm tròn một chiều nhất quán (chặn RISK-M15) | Property test: gọi `Convert` 1.000 lần với cùng input → luôn ra cùng kết quả (không có random trong rounding); tổng N lần quy đổi 1 đồng nhỏ không vượt quy đổi 1 lần N đồng (chặn exploit chia nhỏ để làm tròn có lợi). |
| `INV-MONEY-FX-03` | Tỷ giá chéo không lưu độc lập (RISK-M14) | Test tĩnh: không có trường `FxRate` nào trong schema lưu cặp không phải `*/USD`; `CrossRate` luôn gọi `RateToUsd` hai lần. |
| `INV-LEDGER-04` (mở rộng `INV-LEDGER-02`/`03` ở §6.4) | `TrialBalance` cân **chỉ xét L2** dù có bao nhiêu `FxContext` khác nhau trong cùng company | Property test 10.000 chuỗi command có nhập khẩu xuyên tiền tệ, assert `IsBalanced` sau mỗi tick. |

### 14.8. Migration khi thêm tiền tệ thứ 7

Nhờ `CurrencyCode` là `enum` và `CurrencyMeta.Table` là nguồn sự thật duy nhất cho số thập phân (§14.1), thêm tiền tệ thứ 7 **không đổi schema**:

1. Thêm 1 giá trị vào `enum CurrencyCode` (ví dụ `THB = 6`) + 1 dòng `Meta` trong `CurrencyMeta.Table`.
2. Thêm 1 dòng baseline tỷ giá `*/USD` cho `IFxRateProvider` (giống bảng §2.1 brief 00b) — không cần thêm tỷ giá chéo nào khác (§14.2).
3. `stateVersion` **không cần bump** nếu `WorldState` dùng `byte` cho `CurrencyCode` (đã đủ chỗ cho 256 giá trị) — nhất quán luật `stateVersion` ở §5.5 ("chỉ đổi khi đổi schema `WorldState`", và thêm 1 giá trị enum không đổi layout).
4. `rulesetVersion` **đổi** (vì bảng tham số quốc gia — §5 brief 00b — có dòng mới), kéo theo golden-master cũ bị đánh dấu `RulesetDrift` đúng cơ chế đã có ở §3.5.3 — hành vi mong muốn, không phải lỗi.

---

## 15. KIẾN TRÚC I18N

Tích hợp `docs/phase1/00c_brief_ngon_ngu.md` (DEC-030..DEC-035). Áp dụng đúng tinh thần nguyên tắc R2/R5 (§2.3) và "UI chỉ đọc read-model" (§7.5) cho **chuỗi văn bản**: Simulation Core sinh ra **ý nghĩa + tham số**, Presentation mới biến thành **chữ con người đọc được**.

### 15.1. Lớp resolve key→string theo locale hiện tại

```csharp
// CapitalPulse.Sim — KHONG tham chieu locale, CHI sinh translation key + tham so.
// Day la nguyen tac tuong duong R2 (§2.3) ap dung cho text: Core khong "noi", Core chi "nghi".
public readonly record struct LocalizedText(
    string                     Key,          // 'formula.cm.price', 'event.weather.rain_started'
    ImmutableArray<TextArg>    Args);        // tham so co TEN, khong phai vi tri (§15.2)

public readonly record struct TextArg(string Name, object Value); // Value: Money | Rate | long | string(UGC, khong dich)

// CapitalPulse.Presentation — DUY NHAT noi duoc phep resolve thanh chuoi hien thi.
public interface ILocalizationResolver
{
    LocaleCode CurrentLocale { get; }                 // §15.3: thuoc tinh tai khoan/thiet bi
    string     Resolve(LocalizedText text);           // tra chuoi da dien tham so, dung locale hien tai
    event Action<LocaleCode> LocaleChanged;           // §15.3: hot-swap
}
```

Analyzer mới **`CP0005`** (cùng họ `CP0001`..`CP0004`): cấm `string` literal có ký tự ngoài ASCII/khoảng trắng kỹ thuật xuất hiện trong assembly `CapitalPulse.Sim` ở bất kỳ API công khai nào trả về cho Presentation (ngoại lệ: `idempotencyKey`, tên biến nội bộ, log debug không ra UI) — đây là biện pháp kỹ thuật chặn DEC-033 ("không hard-code chuỗi gốc một ngôn ngữ trong logic"), tương tự cách `CP0001` chặn `float` và `CP0003` chặn UI tự tính toán.

### 15.2. Template có tham số — placeholder có tên, không ghép chuỗi

```csharp
// Resource file (xem §15.4) — placeholder CO TEN, khong phai {0} {1} vi tri,
// de ho tro thu tu tu khac nhau giua vi/en (yeu cau 2, brief 00c §4).
// vi-VN: "Bạn mất {percent}% khách vì đối thủ {competitorName} giảm giá {discount}%"
// en-US: "You lost {percent}% of customers because {competitorName} cut prices by {discount}%"
// -> CA HAI dung chinh xac 3 tham so {percent} {competitorName} {discount}, nhung vi-VN va en-US
//    co the doi THU TU xuat hien trong cau ma khong doi code sinh LocalizedText.

var text = new LocalizedText(
    Key: "postmortem.lost_customers_to_competitor",
    Args: ImmutableArray.Create(
        new TextArg("percent", lostPercent),             // Rate — Core tinh, Presentation chi dinh dang
        new TextArg("competitorName", competitorNameKey), // UGC hoac key ten, KHONG dich neu la UGC (§3 brief 00c)
        new TextArg("discount", discountRate)));
```

**Luật cấm tuyệt đối:** không có `string.Format`/`$"..."`/`+` nối chuỗi tiếng Việt hoặc tiếng Anh trong `CapitalPulse.Sim`. Nếu một system cần "nói" điều gì, nó trả `LocalizedText`, không trả `string`.

### 15.3. Cờ ngôn ngữ — thuộc tính tài khoản/thiết bị, hot-swap

Theo DEC-031/DEC-032 (brief 00c): ngôn ngữ UI **độc lập với quốc gia kinh doanh** (khác hẳn tiền tệ chức năng ở §14, vốn gắn với company) — một người chơi company tại Nhật vẫn đọc game bằng tiếng Việt được. Vì vậy `LocaleCode` **không** nằm trong `WorldState`/company, mà nằm ở:

* **Phía client**: `PlayerPrefs`/thiết bị, đồng bộ lên hồ sơ tài khoản qua Gateway (không qua SimHost — đây không phải dữ liệu kinh tế, không cần qua tick).
* **Đổi tức thì**: `LocaleChanged` event (§15.1) buộc **mọi** widget UI Toolkit/uGUI đang hiển thị `LocalizedText` tự `Resolve` lại ngay — không reload scene, không tải lại ReadModel (ReadModel không đổi, chỉ chuỗi hiển thị đổi). Về kiến trúc, đây đối xứng với cách R6 (§2.3) tách "giá trị thật" khỏi "cách trình bày" cho số tiền; ở đây áp dụng cho chữ.

### 15.4. Cấu trúc resource file theo mã ISO, mở rộng được

```
Localization/
  vi-VN/
    ui.json              -- nhan nut, menu, tieu de (DEC-035: giu CM/BEP/CCC... khong dich)
    microcopy.json        -- tooltip 3 lop, mini-lecture (so huu Giang vien)
    postmortem.json        -- template tham so hoa Post-Mortem
    errors.json           -- thong bao loi & quy tac nghiep vu
  en-US/
    ui.json
    microcopy.json
    postmortem.json
    errors.json
  _schema/
    keys.json              -- DANH SACH DAY DU moi key phai co o MOI locale — CI fail neu thieu key
```

Thêm locale thứ 3 (`ja-JP`, `ko-KR`, `zh-CN` — đúng dự báo DEC-030, khớp 6 quốc gia của brief 00b): tạo thêm 1 thư mục `{iso}/` với đúng 4 file, chạy `make validate-i18n-keys` so với `_schema/keys.json`. **Không có chỗ nào trong code gắn cứng "chỉ 2 ngôn ngữ"** — `LocaleCode` là `string` ISO hoặc `enum` mở (không phải `bool isVietnamese`), và `ILocalizationResolver.Resolve` không có `switch` theo số lượng locale.

**Kiểm tra độ dài chuỗi (yêu cầu 6, brief 00c §4):** CI chạy test `LocaleStringLengthCheck` — với mọi key có cả 2 bản, nếu bản `vi-VN` dài hơn `en-US` quá 30%, cảnh báo cho Designer 3D (không fail build, vì đây là vấn đề layout UI, không phải lỗi logic).

### 15.5. Rà soát `PostMortemSystem` (M-24, §3.3) — có sinh chuỗi tham số hóa sẵn hay giả định tiếng Việt cứng?

**Kết luận rà soát:** §3.3 và §7.4 của tài liệu này (v0.1/v0.2, viết trước khi brief 00c tồn tại) định nghĩa `PostMortemRM`/`FormulaStepRM` (§7.4) với trường `LabelKey`/`ExpressionKey` — **đã** dùng khái niệm "key", không phải chuỗi cứng. Về mặt **hình dạng dữ liệu**, `PostMortemSystem` đã tương thích i18n từ đầu nhờ nguyên tắc R2 (§2.3) áp cho số liệu.

**Nhưng có một lỗ hổng cụ thể cần sửa:** mô tả `PostMortemEngine` ở §3.3 ("dựng báo cáo Giải phẫu Toán học... hiển thị từng bước công thức") và các `ExpressionKey` ví dụ trong code mẫu hiện có (`'Gia ban - (Gia von + Bao bi + Hoa hong + Thuong/don)'`, §7.4) là **chuỗi tiếng Việt đặt trực tiếp làm giá trị của trường gọi là "Key"** — đây chính là việc DEC-033 cảnh báo: tên trường đúng kiến trúc (`...Key`) nhưng **giá trị gán vào lại là chuỗi hiển thị tiếng Việt thật**, không phải một khóa tra cứu trung lập ngôn ngữ. Nếu để nguyên, `en-US` sẽ hiển thị y nguyên tiếng Việt vì không có bước resolve nào — vi phạm DEC-033 dù tên trường "trông đúng".

**Việc phải sửa (trước M2, theo §13):**

1. Đổi mọi giá trị ví dụ/thực tế của `LabelKey`/`ExpressionKey`/`NameKey` (§7.4) từ chuỗi tiếng Việt thật sang khóa trung lập dạng `snake_case`/dot-path thực sự (ví dụ `'formula.cm.price_minus_cost_breakdown'` thay vì chuỗi câu tiếng Việt) — resource file (§15.4) mới là nơi chứa câu tiếng Việt/tiếng Anh tương ứng.
2. `FormulaStepRM` (§7.4) hiện không có trường tham số (`Args`) — cần thêm `ImmutableArray<TextArg> Args` giống `LocalizedText` (§15.1) để các bước công thức có số (ví dụ "Giảm giá {discountPercent}%") dùng được named placeholder, không ghép chuỗi.
3. `PostMortemEngine` (M-24) khi build `PostMortemRM` phải gọi qua `LocalizedText`, không gọi `string.Format` trực tiếp với câu tiếng Việt — áp đúng luật §15.1/§15.2.
4. Nội dung do Giảng viên viết ở Vòng 1B (tiếng Việt) **giữ nguyên nội dung**, chỉ đổi **cách lưu trữ**: mỗi đơn vị nội dung trở thành một cặp `(key, bản vi, bản en chưa có)` — khớp đúng yêu cầu brief 00c §6 ("thiết kế mỗi đơn vị nội dung dưới dạng cặp key + 2 bản, nêu rõ đơn vị nào còn nợ bản tiếng Anh").

Việc sửa này là thay đổi **kiến trúc lưu trữ chuỗi**, không phải thay đổi **công thức kinh tế** — không ảnh hưởng đến golden-master (§9.4) vì state hash không bao gồm text hiển thị, chỉ bao gồm giá trị số.

### 15.6. Fallback locale khi thiếu bản dịch (bổ sung v0.3 — BR-027)

§15.4 mới chỉ có **gate ở build-time** (`validate-i18n-keys` so với `_schema/keys.json`). Gate này không đủ: theo đúng thực tế nợ dịch thuật của Giảng viên (`02_learning_design_spec.md` §26.4 — hàng chục khối nội dung "chưa dịch"/"còn nợ" ngay ở M0–M4), game **sẽ chạy thật** ở trạng thái một phần nội dung có bản `en-US`, một phần chưa, trong nhiều tháng — build-time gate sẽ phải tắt hoặc luôn đỏ nếu không có fallback runtime. Bổ sung `ILocalizationResolver.Resolve` (§15.1):

```csharp
// CapitalPulse.Presentation — thực thi BR-027.
string Resolve(LocalizedText text)
{
    if (TryGetString(CurrentLocale, text.Key, out var s)) return FillArgs(s, text.Args);
    if (TryGetString(LocaleCode.Default /* vi-VN, DEC-030 */, text.Key, out var fb))
    {
        TelemetrySystem.RecordMissingTranslation(text.Key, CurrentLocale); // (M-32) nguồn cập nhật §26.4
        return FillArgs(fb, text.Args);
    }
    throw new MissingLocalizationKeyException(text.Key); // chỉ xảy ra nếu CẢ locale mặc định cũng thiếu — lỗi dữ liệu, không phải lỗi runtime bình thường
}
```

**Quy tắc:** không bao giờ hiển thị `text.Key` thô cho người chơi (đúng tiêu chí "Blocker" của BR-027). Thiếu bản dịch ở locale hiện tại → hiển thị locale mặc định hệ thống (`vi-VN`), không phải lỗi, không phải crash — chỉ ghi nhận qua `TelemetrySystem` (M-32) để nuôi lại bảng nợ dịch thuật §26.4 của Giảng viên bằng dữ liệu thật (key nào đang bị fallback nhiều nhất). CI `validate-i18n-keys` (§15.4) vẫn giữ nguyên làm cảnh báo sớm cho dev, nhưng **không chặn build** vì nợ dịch thuật là trạng thái bình thường của dự án tới M4, không phải lỗi.

---

## 16. KIẾN TRÚC ĐỊA LÝ THẬT (SCOPE CHANGE #05)

Tích hợp `docs/phase1/00e_brief_dia_ly_thuc.md` (DEC-061..DEC-065). Brief hủy mô hình "khu phố hư cấu" (CBD/Đại học/Dân cư/Công nghiệp) làm đơn vị không gian duy nhất, thay bằng địa danh thật (quốc gia → tỉnh/thành → quận/huyện) làm khung tọa độ chính; 4 nhãn kinh tế gốc trở thành **thuộc tính chồng lên** địa danh thật. Mục này mở rộng §5.1 (ERD) — thay thực thể `DISTRICT` đơn tầng bằng thực thể `REGION` 3 tầng tự tham chiếu; **không đổi** §6 (Ledger), §14 (đa tiền tệ ở cấp company) — xem lý do ở §16.3.

### 16.1. Schema `Region` 3 tầng — tự tham chiếu, mở rộng không đổi schema

**Nguyên tắc thiết kế:** một bảng duy nhất, tự tham chiếu theo `parent_region_id` (adjacency list), không phải 3 bảng cứng `COUNTRY`/`PROVINCE`/`DISTRICT` riêng. Lý do: brief yêu cầu "framework để BA/vận hành viên tự thêm địa phương mới sau này theo cùng khung" (Mục 7 brief) — thêm 1 tỉnh hoặc 1 quận mới chỉ là **thêm 1 dòng dữ liệu**, không phải ALTER TABLE hay migration `stateVersion` (nhất quán nguyên tắc đã dùng cho `CurrencyCode` ở §14.6: thêm 1 giá trị không đổi layout). Cấp bậc (`region_level`) phân biệt Quốc gia/Tỉnh-Thành/Quận-Huyện bằng `enum`, không bằng cấu trúc bảng.

```mermaid
erDiagram
    REGION ||--o{ REGION : "parent_region_id (self-ref)"
    REGION ||--o{ STORE : hosts
    REGION ||--o{ LEASE : "has premises"
    REGION ||--o{ REGION_ECONOMIC_PROFILE : "has snapshot (versioned)"
    REGION ||--o{ REGION_ZONE_TAG : "tagged as"

    REGION {
        int     region_id PK
        int     parent_region_id FK "NULL chỉ cho region_level=Country"
        int     region_level "enum: Country=0, Province=1, District=2"
        string  country_code FK "ISO-3166 alpha-2, redundant-cached — xem 16.1.1"
        string  name_native "ten hanh chinh thuc, ngon ngu goc (vi/zh)"
        string  name_key "khoa i18n hien thi, tra qua Localization/*.json (§15)"
        string  admin_boundary_version "DEC-061 Muc 6#1: 'pre-2025-merger' | 'post-2025-merger'"
        double  centroid_lat
        double  centroid_lng
        string  boundary_geojson_ref "duong dan toi file polygon don gian hoa, §16.2 — KHONG luu polygon tho trong DB giao dich"
        int     source_data_status "enum: Official=0, Reference=1, Missing=2 — DEC-064"
        bool    is_build_target "co trong 17 dia phuong dich cua brief 00e hay khong"
        string  build_tier "enum: Must|Should|WontYet|NotApplicable — Muc 5 brief, BA xac nhan"
    }
    REGION_ECONOMIC_PROFILE {
        long    profile_id PK
        int     region_id FK
        int     as_of_tick "snapshot theo thoi diem du lieu thuc, khong phai gia tri 'song'"
        long    population
        double  population_density_per_km2
        long    cost_of_living_index_bps "co so 10000 = muc tham chieu, tranh float trong gameplay (nhat quan D-03 Money=long)"
        long    avg_skilled_wage_minor_units "theo CurrencyCode cua country_code, KHONG tu quy doi — xem 16.3"
        long    avg_unskilled_wage_minor_units
        string  data_source_citation "ten nguon + URL/ma tai lieu (GSO/NBS...) — DEC-064 bat buoc"
        int     confidence_level "enum: Official=0, ReferenceVerified=1, ReferenceUnverified=2 — doc theo source_data_status nhung o muc profile (co the cai thien theo thoi gian doc lap voi Region)"
    }
    REGION_ZONE_TAG {
        int     region_id FK
        string  zone_type "enum: CBD|University|Residential|Industrial|Tourism — 4+1 nhan goc kich ban, DEC-061"
        int     weight_bps "trong so 0-10000, tong cac dong cung region_id khong bat buoc = 10000 (co the >1 nhan chinh)"
    }
```

**16.1.1. Vì sao `country_code` là trường cache dư, không chỉ suy từ đệ quy `parent_region_id`:** tra "company này đóng tại quốc gia nào" là một truy vấn **cực nóng** (mọi lần resolve `CurrencyCode` của company mới, mọi lần build `KpiDashboardRM`, §14.3) — đệ quy ngược lên gốc qua N cấp cho mỗi lần tra là chi phí không cần thiết. `country_code` được ghi đè (denormalize) ở **mọi** cấp (Country/Province/District đều tự mang `country_code` của chính nó/gốc), được tính lại bằng trigger/validation khi insert — không phải nguồn sự thật (nguồn sự thật vẫn là `parent_region_id`), chỉ là chỉ mục tăng tốc. Đây cùng kiểu đánh đổi đã dùng ở `ACCOUNT_BALANCE_PROJECTION` (§5, projection tăng tốc không phải nguồn sự thật).

**16.1.2. Thêm địa phương mới — quy trình không đổi schema (đúng yêu cầu brief Mục 7 cho Chuyên gia Kinh tế/BA):**

1. Thêm 1 dòng `REGION` (`region_level=Province` hoặc `District`, `parent_region_id` trỏ lên đúng cấp cha đã có).
2. Thêm ≥1 dòng `REGION_ECONOMIC_PROFILE` cho dòng đó, `confidence_level` ghi đúng DEC-064 (không bịa số nếu chưa có — cho phép `source_data_status=Missing`, UI ẩn hoặc hiển thị cảnh báo "dữ liệu đang được xác minh" thay vì chặn hoàn toàn tính năng, để BA có thể thêm khung sườn địa phương trước khi Chuyên gia Kinh tế hoàn thiện số).
3. Thêm 0..n dòng `REGION_ZONE_TAG`.
4. Thêm file polygon đơn giản hóa (§16.2) vào thư mục geo data, cập nhật `boundary_geojson_ref`.
5. **Không** bump `stateVersion` (§5.5) nếu các trường mới không nằm trong `WorldState` runtime — và chúng không nằm: `REGION`/`REGION_ECONOMIC_PROFILE`/`REGION_ZONE_TAG` là **dữ liệu tham chiếu tĩnh** (reference data, nạp từ DB cấu hình khi khởi động shard), không phải state tick-by-tick của Simulation Core. Chỉ `region_id` (một `int` FK) xuất hiện trong `STORE`/`WorldState` — giống cách `district_id` cũ đã làm ở §5.1, không đổi kích thước hay layout của `WorldState`.

**16.1.3. Xử lý xung đột ranh giới sáp nhập 2025 (Mục 6 #1 của brief, vẫn mở):** trường `admin_boundary_version` trên `REGION` cho phép tồn tại **song song** cả 2 tập dữ liệu (pre/post-2025-merger) trong schema mà không phải sửa lại khi chủ dự án/BA chốt — game chỉ lọc `WHERE admin_boundary_version = <giá trị đã chốt>` khi build danh sách địa phương khả dụng cho M0-M2. Tech Lead không chặn tiến độ chờ quyết định này; schema đã chịu được cả 2 khả năng.

### 16.2. Nguồn dữ liệu geo thật cho dựng bản đồ

Đúng yêu cầu brief: **không cần độ chính xác GIS tuyệt đối**, chỉ cần đúng tên và vị trí tương đối giữa các quận/huyện để Designer 3D dựng world layout đúng tỷ lệ tương đối — nên không cần dịch vụ GIS thương mại hay license trả phí.

* **Việt Nam:** [GADM](https://gadm.org) (Database of Global Administrative Areas) cấp 2/3 (tỉnh/huyện) làm nguồn chính — polygon + tên hành chính chuẩn, license phi thương mại miễn phí cho dùng nội bộ game (cần xác nhận lại điều khoản license GADM 4.x khi ký build thương mại, việc này giao BA/chủ dự án, không phải quyết định kỹ thuật). [OpenStreetMap](https://www.openstreetmap.org) (qua Overpass API hoặc export `admin_level=6/8`) làm nguồn **đối chiếu tên đường/tuyến phố** cho §16.2.2 (Bước 1 kịch bản gốc — khảo sát thực địa, DEC-065), vì GADM không có độ chi tiết cấp đường phố.
* **Trung Quốc:** GADM cấp 1/2 (tỉnh/thành phố cấp quận) cho Bắc Kinh/Thượng Hải/Trùng Khánh (thành phố trực thuộc trung ương) và Hàng Châu/Quảng Châu hoặc Thâm Quyến/Côn Minh (thành phố đại diện của Chiết Giang/Quảng Đông/Vân Nam, chờ chốt ở Mục 6 #2 brief). OSM cho tên đường tương tự VN. **Lưu ý vận hành:** OSM/Overpass có thể bị giới hạn truy cập trực tiếp từ một số hạ tầng — pipeline dưới đây tải 1 lần offline, không gọi API tại runtime game.
* **Không dùng Google Maps Platform/Mapbox cho polygon ranh giới** ở giai đoạn này: cả hai đều yêu cầu license trả phí theo lượt gọi cho dữ liệu ranh giới hành chính chi tiết, không cần thiết khi mục tiêu chỉ là tỷ lệ tương đối tĩnh, dựng 1 lần vào World Layout Tool offline, không gọi tại runtime.

**Pipeline (offline, chạy 1 lần/địa phương khi thêm mới, không phải hệ thống runtime):**

1. **Tải**: script tải shapefile/GeoJSON từ GADM (theo mã ISO quốc gia + cấp hành chính) và trích xuất `admin_level` tương ứng từ OSM Overpass export cho tên đường trong quận trung tâm Must-have.
2. **Đơn giản hóa polygon**: chạy thuật toán Douglas-Peucker (có sẵn trong `mapshaper`/`topojson-simplify`, công cụ mã nguồn mở dòng lệnh) giảm số điểm polygon xuống mức vừa đủ giữ hình dạng tương đối nhận diện được (không cần giữ độ chính xác mét) — giảm kích thước file, vì polygon chỉ dùng để **Designer 3D dựng layout tham khảo bằng tay trong World Layout Tool**, không render polygon GIS trực tiếp trong game.
3. **Import vào World Layout Tool**: xuất polygon đơn giản hóa + `centroid_lat/lng` + tên quận/huyện ra 1 file cấu hình tĩnh (`boundary_geojson_ref` trỏ tới đây) mà World Layout Tool (công cụ nội bộ Designer 3D dùng để đặt layout quận lên lưới world, đã có khái niệm ở §2/§4 cho DISTRICT) đọc làm **lớp tham chiếu dưới nền** (reference underlay) khi kéo-thả prop/building — không phải dữ liệu game runtime, không nạp vào SimHost.
4. **Gắn `region_id`**: mỗi khu vực dựng trong World Layout Tool gắn đúng 1 `region_id` (district cấp thấp nhất) — đây là điểm nối duy nhất giữa geo data tĩnh và `WorldState` runtime (qua `STORE.region_id`, thay `STORE.district_id` cũ ở §5.1).

### 16.3. Tác động tới Data Model & LedgerSystem đã có

**ERD §5.1:** thực thể `DISTRICT` (hư cấu, đơn tầng) được **thay thế** bằng `REGION` (3 tầng, §16.1). Mọi FK `district_id` ở `STORE`/`LEASE`/`DEMOGRAPHIC_PROFILE` (§5.1) đổi thành `region_id`, trỏ vào `REGION` ở `region_level=District`. `DEMOGRAPHIC_PROFILE` (hiện chưa có trường cụ thể trong tài liệu) được hợp nhất vào `REGION_ECONOMIC_PROFILE` (§16.1) — không giữ 2 thực thể trùng mục đích.

**§6 (LedgerSystem double-entry) và §14 (đa tiền tệ) — xác nhận khả thi kỹ thuật, KHÔNG cần sửa bất biến ∑Nợ=∑Có (§6.4):** tiền tệ chức năng (`CurrencyCode`, §14.1) gắn theo **company**, không theo `Region`. Brief Mục 4/7 hỏi đúng câu hỏi: tiền tệ chức năng phải suy ra từ **cấp Country** của `Region`, không phải cấp quận/huyện nơi company đặt cửa hàng — một company đặt cửa hàng tại quận Hoàn Kiếm (District) vẫn chỉ có 1 tiền tệ chức năng VND vì Hoàn Kiếm → Hà Nội (Province) → Việt Nam (Country, `country_code=VN`). Việc này **đã có sẵn** trong schema §16.1 nhờ trường cache `country_code` ở §16.1.1 — quy tắc nghiệp vụ là:

```
CurrencyCode companyFunctionalCurrency = CurrencyMeta.ByCountry(
    region.country_code  // lấy ở cấp Region của STORE đầu tiên/hội sở company — không đệ quy thủ công
);
```

Nếu nhiều cửa hàng của cùng 1 company nằm ở nhiều `Region` khác `country_code` nhau (ví dụ company mở thêm cửa hàng ở Trung Quốc) — đây **không phải** trường hợp mới do Scope Change #05 sinh ra, nó là trường hợp "công ty đa quốc gia" mà §14.4 (transaction xuyên company khác tiền tệ chức năng) đã thiết kế sẵn: company vẫn giữ **1** tiền tệ chức năng cố định tại thời điểm thành lập (gắn theo `country_code` của `Region` hội sở), cửa hàng ở quốc gia khác hạch toán qua cơ chế quy đổi FX khi ghi nhận doanh thu/chi phí (L2→L1 ở §14.3), không mở thêm tiền tệ chức năng thứ 2 cho cùng 1 `company_id` — **không cần sửa gì ở §6/§14**, Scope Change #05 chỉ làm rõ **nguồn** của `country_code` (nay từ `Region.country_code` thay vì giả định ngầm `Country` đơn tầng), không đổi **quy tắc** đã có.

Nếu Chuyên gia Kinh tế/BA cũng thiết kế một thực thể `Region` ở tài liệu của họ (Data Dictionary, Mục 7 brief giao cho BA) — thực thể đó mô tả **nghiệp vụ/tham số kinh tế** (bộ số dân số/giá thuê/lương theo địa phương), còn `REGION`/`REGION_ECONOMIC_PROFILE` ở §16.1 là **lược đồ lưu trữ kỹ thuật** hiện thực hóa nó; hai bên tham chiếu cùng khái niệm 3 tầng, không cần đối chiếu từng trường 1-1 ở vòng này — BA/Economist là nguồn giá trị, Tech Lead là nguồn lược đồ lưu trữ và FK.

### 16.4. Xác nhận ngân sách asset/hiệu năng (§8) — không đổi

**Xác nhận:** Scope Change #05 chỉ thêm dữ liệu tham chiếu tĩnh (bảng `REGION`/`REGION_ECONOMIC_PROFILE`/`REGION_ZONE_TAG` nạp 1 lần khi khởi động shard, polygon đơn giản hóa dùng ở World Layout Tool offline, không nạp vào SimHost runtime) — không thêm hệ thống/engine mới, không tăng số entity tick mỗi giây, không tăng draw call/triangle hiển thị trong game (polygon GIS không render trực tiếp, chỉ dùng làm nền tham chiếu khi Designer 3D dựng layout bằng tay). Toàn bộ ngân sách ở §8 (client §8.1, server §8.2) **giữ nguyên không đổi**.

---

## 17. KIẾN TRÚC ĐA MÔ HÌNH KINH DOANH (SCOPE CHANGE #06)

Tích hợp `docs/phase1/00f_brief_da_mo_hinh_kinh_doanh.md` (DEC-070..DEC-075). Đây là **nhiệm vụ quan trọng nhất của Vòng 1F** (Mục 6 của brief, dòng "Tech Lead"): tổng quát hóa ERD/Chart of Accounts để không gắn cứng vào F&B, mọi module hiện có phải nhận diện được `BusinessModel` đang chạy, và kiến trúc HUD/read-model phải đổi bộ KPI theo ngành. **Ràng buộc cứng xuyên suốt mục này**: 83 user story F&B đã viết, 45 module đã thiết kế (§4), và bất biến ∑Nợ=∑Có (§6.4) **không được phá vỡ** — tổng quát hóa là thêm một lớp trừu tượng **phía trên** những gì đã có, không phải viết lại chúng.

### 17.1. ERD tổng quát hóa theo DEC-071 — generalization/specialization

**Nguyên tắc thiết kế:** dùng **class-table inheritance** (bảng cha tổng quát + bảng con chuyên biệt khóa ngoại 1-1 vào bảng cha, discriminator ở bảng cha), **không** dùng single-table-inheritance (một bảng khổng lồ nhiều cột NULL) — vì mỗi ngành có đủ nhiều trường riêng (BOM cho F&B, SKU variant cho Retail, cấu hình gói cho SaaS) để single-table sẽ sinh ra hàng chục cột chỉ 1/5 ngành dùng. Bảng cha `OFFERING`/`COST_COMPONENT`/`CAPACITY_UNIT` giữ đúng các trường **mọi ngành đều có** (id, company, tên, đơn giá list, trạng thái) và một FK tới `BUSINESS_MODEL`; bảng con giữ trường đặc thù ngành. `MenuItem`/`Ingredient`/bàn ăn (`EQUIPMENT` loại bàn) của §5.1 **không đổi một cột nào** — chúng chỉ được gắn thêm 1 FK 1-1 trỏ lên bảng cha tổng quát mới.

```mermaid
erDiagram
    BUSINESS_MODEL ||--o{ COMPANY : "fixed at founding"
    BUSINESS_MODEL ||--|| ECONOMIC_PROFILE_TYPE : "maps to (DEC-072)"

    COMPANY ||--o{ OFFERING : sells
    COMPANY ||--o{ COST_COMPONENT : incurs
    COMPANY ||--o{ CAPACITY_UNIT : owns

    OFFERING ||--o| MENU_ITEM : "specializes (FnB)"
    OFFERING ||--o| RETAIL_SKU : "specializes (Retail)"
    OFFERING ||--o| SERVICE_PACKAGE : "specializes (PersonalServices)"
    OFFERING ||--o| SUBSCRIPTION_TIER : "specializes (SaaS)"
    OFFERING ||--o| ECOM_LISTING : "specializes (Ecommerce)"

    COST_COMPONENT ||--o| INGREDIENT : "specializes (FnB) -- khong doi tu 5.1"
    COST_COMPONENT ||--o| RETAIL_SKU : "specializes (Retail, 1-1 voi Offering)"
    COST_COMPONENT ||--o| LABOR_HOUR_RATE : "specializes (PersonalServices)"
    COST_COMPONENT ||--o| CLOUD_INFRA_COST : "specializes (SaaS)"

    CAPACITY_UNIT ||--o| DINING_TABLE : "specializes (FnB) -- la EQUIPMENT loai ban, 5.1"
    CAPACITY_UNIT ||--o| SERVICE_SEAT : "specializes (PersonalServices)"
    CAPACITY_UNIT ||--o| UNLIMITED_SEAT : "specializes (SaaS, vo han)"

    MENU_ITEM ||--o{ BOM_LINE : "recipe -- KHONG DOI, xem 5.1"
    BOM_LINE }o--|| INGREDIENT : consumes

    OFFERING {
        int    offering_id PK
        int    company_id FK
        string name
        long   list_price_vnd
        int    status "Active|Discontinued"
        string offering_kind "discriminator: MenuItem|RetailSku|ServicePackage|SubscriptionTier|EcomListing"
    }
    COST_COMPONENT {
        int    cost_component_id PK
        int    company_id FK
        string name
        string unit_of_measure "kg|gio_cong|vCPU-gio|don_vi"
        string component_kind "discriminator: Ingredient|RetailCogsLine|LaborHour|CloudInfra"
    }
    CAPACITY_UNIT {
        int    capacity_unit_id PK
        int    company_id FK
        string name
        long   capacity_qty "so ban|so ghe|NULL=vo han(SaaS)"
        string unit_kind "discriminator: DiningTable|ServiceSeat|UnlimitedSeat"
    }
    BUSINESS_MODEL {
        int    business_model_id PK
        string code "FnB|Retail|PersonalServices|TechSaaS|Ecommerce"
        string economic_profile_type "MarginBased|CapacityBased|BurnBased -- DEC-072"
        bool   uses_inventory
        bool   uses_recipe
        bool   uses_capacity_unit
        bool   uses_funding_round "true = SaaS, dung FundingRoundSystem thay LoanSystem"
    }
    COMPANY {
        int company_id PK
        int business_model_id FK "GAN COO VINH VIEN - DEC-070, khong doi sau khi thanh lap"
    }
```

**Vì sao F&B không bị đổi gì:** `MENU_ITEM`/`INGREDIENT`/`BOM_LINE` của §5.1 giữ nguyên PK, nguyên cột, nguyên mọi FK đang có. Phần duy nhất thêm vào là 1 dòng ở `OFFERING`/`COST_COMPONENT` tương ứng với mỗi `MenuItem`/`Ingredient` đã tồn tại (`offering_kind='MenuItem'`, FK 1-1 `MENU_ITEM.offering_id → OFFERING.offering_id`), nạp một lần qua migration dữ liệu không đổi schema `WorldState` (cùng kiểu đánh đổi đã dùng ở §16.1.2 cho `REGION`: thêm dữ liệu, không ALTER cấu trúc runtime). 83 user story F&B tham chiếu `MenuItem`/`Ingredient` **trực tiếp** vẫn hoạt động nguyên trạng vì các bảng đó không di chuyển — chúng chỉ "cũng là" một `Offering`/`CostComponent` khi nhìn từ góc tổng quát.

**Cách hệ thống dùng discriminator trong code (ví dụ `OrderSystem`/M-11 khi tính giá bán):**

```csharp
// CapitalPulse.Sim/Catalog/Offering.cs
public abstract record Offering(int OfferingId, int CompanyId, string Name, Money ListPrice);

// Khong sua MenuItem hien co — chi THEM 1 kieu wrapper/adapter de MenuItem
// cung la mot Offering duoi goc nhin tong quat cua KpiEngine/BookingSystem/SubscriptionSystem.
public sealed record MenuItemOffering(MenuItem Source) : Offering(
    Source.MenuItemId, Source.CompanyId, Source.Name, Source.ListPrice);

public sealed record RetailSkuOffering(RetailSku Source) : Offering(
    Source.SkuId, Source.CompanyId, Source.Name, Source.ListPrice);

public sealed record SubscriptionTierOffering(SubscriptionTier Source) : Offering(
    Source.TierId, Source.CompanyId, Source.Name, Source.MonthlyPrice);
```

`MenuItem` bản thân **không implement/kế thừa** `Offering` trong miền F&B hiện có — nó được **bọc (adapt)** thành `MenuItemOffering` chỉ tại các điểm cần nhìn chung (KpiEngine, Dashboard). Điều này giữ nguyên nguyên tắc "không sửa code F&B đang chạy" trong khi vẫn cho các system mới (BookingSystem, SubscriptionBillingSystem) viết một lần, dùng cho mọi ngành.

### 17.2. Economic Profile Strategy Pattern (DEC-072)

```csharp
namespace CapitalPulse.Sim.Economics;

/// <summary>
/// Moi BusinessModel map toi dung 1 implementation. KpiEngineSystem (M-20) khong
/// con tu tinh CM/BEP truc tiep — no doc EconomicProfileType cua company roi
/// delegate cho dung calculator. Them nganh moi = them 1 class, khong sua M-20.
/// </summary>
public interface IEconomicProfileCalculator
{
    EconomicProfileType ProfileType { get; }
    KpiSnapshot Compute(CompanyLedgerView ledger, PeriodBoundary period);
}

/// <summary>F&B, Retail, E-commerce — CONG THUC KHONG DOI tu 01_economic_model_spec.md.</summary>
public sealed class MarginBasedCalculator : IEconomicProfileCalculator
{
    public EconomicProfileType ProfileType => EconomicProfileType.MarginBased;

    public KpiSnapshot Compute(CompanyLedgerView l, PeriodBoundary p)
    {
        // Giu nguyen 100% logic CM/BEP/CCC da co trong KpiEngineSystem hien tai (§6.1/§6.3).
        // Day la "doi ten + tach ra class rieng", KHONG doi mot cong thuc nao.
        var cm       = l.VariableAccounts().Sum() is var vc ? l.Revenue - vc : Money.Zero;
        var bepUnits = l.FixedOpex().DivideBy(cm.Vnd == 0 ? 1 : l.CmPerUnit().Vnd, Rounding.Ceil);
        return KpiSnapshot.ForMarginBased(l, p, cm, bepUnits /* + CCC/DIO/DSO/DPO khong doi */);
    }
}

/// <summary>Dich vu ca nhan — MOI, cong thuc theo Muc 4.2 brief 00f.</summary>
public sealed class CapacityBasedCalculator : IEconomicProfileCalculator
{
    public EconomicProfileType ProfileType => EconomicProfileType.CapacityBased;

    public KpiSnapshot Compute(CompanyLedgerView l, PeriodBoundary p)
    {
        long capacityHours = l.CapacityUnits().Sum(u => u.CapacityQty)
                            * l.OpenHoursPerDay * l.OpenDaysInPeriod(p);
        long soldHours      = l.BookedHoursInPeriod(p);
        var  utilizationBps = IntMath.MulDiv(soldHours, 10_000, capacityHours, Rounding.HalfAwayFromZero);
        var  revenue         = l.RevenueFromBookings(p);
        var  variableCostPerHour = l.ConsumablePerHour() + l.StaffCommissionPerHour();
        var  bepHours        = l.FixedCost(p).DivideBy(
                                   (l.AvgPricePerHour() - variableCostPerHour).Vnd, Rounding.Ceil);
        return KpiSnapshot.ForCapacityBased(l, p, utilizationBps, revenue, bepHours);
    }
}

/// <summary>Tech/SaaS — MOI, khac biet nhat, cong thuc theo Muc 4.3 brief 00f.</summary>
public sealed class BurnBasedCalculator : IEconomicProfileCalculator
{
    public EconomicProfileType ProfileType => EconomicProfileType.BurnBased;

    public KpiSnapshot Compute(CompanyLedgerView l, PeriodBoundary p)
    {
        var mrr        = l.ActiveSubscriptions(p).Sum(s => s.MonthlyPrice);
        var churnBps   = IntMath.MulDiv(l.ChurnedSubscribers(p), 10_000, l.SubscribersAtStart(p), Rounding.HalfAwayFromZero);
        var grossMarginBps = l.GrossMarginBps(p); // doanh thu - chi phi cloud bien doi
        var netBurn    = l.TotalOpex(p) - mrr.ApplyRate(Rate.FromBps(grossMarginBps), Rounding.HalfAwayFromZero);
        var runwayMonths = netBurn.IsNegative || netBurn.IsZero
            ? (int?)null                                   // am/0 burn = "vo han", KHONG ghi 0 (cung quy tac §5.4)
            : (int)(l.CashOnHand.Vnd / Math.Max(netBurn.Vnd, 1));
        return KpiSnapshot.ForBurnBased(l, p, mrr, churnBps, netBurn, runwayMonths);
    }
}

/// <summary>Dispatcher — DUY NHAT cho tung company, khong hard-code trong M-20.</summary>
public sealed class EconomicProfileRouter
{
    private readonly Dictionary<EconomicProfileType, IEconomicProfileCalculator> _map;

    public KpiSnapshot ComputeFor(Company company, CompanyLedgerView ledger, PeriodBoundary p)
        => _map[company.BusinessModel.EconomicProfileType].Compute(ledger, p);
}
```

**Tác động tới `KpiEngineSystem` (M-20, §4 dòng 20, §9.2 test case):** M-20 đổi từ "tính trực tiếp CM/BEP" sang "gọi `EconomicProfileRouter.ComputeFor(company, ...)`". Test case hiện có cho Kịch bản 1 (3 case CM `+32.000/-500/+21.000`) **không đổi kết quả** vì `MarginBasedCalculator` chạy đúng công thức cũ — test chỉ cần thêm 1 dòng assert `company.BusinessModel.Code == "FnB"` để xác nhận đang đi qua đúng nhánh. `KpiSnapshot` (§5.4) được mở rộng thêm các trường tùy chọn (`UtilizationBps`, `MrrVnd`, `ChurnBps`, `NetBurnVnd` — tất cả `NULL`-able) chứ không xóa trường cũ; company F&B luôn có các trường Capacity/Burn là `NULL`.

### 17.3. Xác nhận module hiện có nhận diện `BusinessModel` thế nào

| Module (§4) | F&B (không đổi) | Retail (M7) | Dịch vụ cá nhân (M8) | Tech/SaaS (M10) |
| :--- | :--- | :--- | :--- | :--- |
| `InventorySystem` (M-13) | Chạy đầy đủ: FIFO lô `Ingredient`, trừ theo `BOM_LINE`, DIO | Chạy đầy đủ nhưng **`BUSINESS_MODEL.uses_recipe=false`** → `InventorySystem` trừ kho trực tiếp 1-1 theo `Offering` bán ra (`RetailSku` = `CostComponent`, không qua `BOM_LINE`) — cùng engine FIFO/DIO, bỏ qua bước "nổ công thức" | **Không chạy** (`uses_inventory=false`) — vật tư tiêu hao nhỏ (dầu gội, khăn) ghi thẳng `COGS` theo định mức/giờ dịch vụ ở `BurnBased`... thực ra `CapacityBased`, không qua `InventoryLot` | **Không chạy** (`uses_inventory=false`) — không có hàng hóa vật lý |
| `RecipeSystem` (BOM, trong M-13/M-11) | Chạy đầy đủ | **Không chạy** — Retail không có công thức, `Offering.offering_kind=RetailSku` map 1-1 `CostComponent`, không có `BOM_LINE` | Không áp dụng | Không áp dụng |
| `PosSystem` (M-12) | Chạy đầy đủ: ghi nhận thu tại két | Chạy đầy đủ, không đổi logic — chỉ đổi danh mục `Offering` quét mã | Ghi nhận thu tại thời điểm **check-in/hoàn tất `Appointment`** thay vì tại két hàng — `PosSystem` nhận `BookingSettledIntent` từ `BookingSystem` (§17.4) thay vì `Order[]` | **Không dùng `PosSystem`** — thu tiền là `SubscriptionBillingSystem` (§17.5) tự động theo kỳ, không có giao dịch điểm bán rời rạc |
| `StaffSchedulingSystem` (M-17) | Chạy đầy đủ: lịch ca theo giờ mở quán | Chạy đầy đủ, không đổi | Chạy đầy đủ **và là lõi vận hành** — lịch nhân viên phải khớp `CapacitySlot` của `BookingSystem` (nhân viên nào phục vụ giờ nào), chặt hơn F&B (ở F&B lịch ca độc lập với từng đơn hàng) | Chạy ở mức tối giản — chỉ dùng để trả lương kỹ sư/sales theo tháng (lương cứng), không có khái niệm ca/giờ công ảnh hưởng tới sản lượng |
| `LoanSystem` (M-19) | Chạy đầy đủ: vay tín chấp/thế chấp G0→G1→G2 | Chạy đầy đủ, không đổi | Chạy đầy đủ, không đổi | **Không dùng** (`uses_funding_round=true`) — thay bằng `FundingRoundSystem` (§17.5), không đi qua `ILoanEligibilityCheck` |
| `KpiEngineSystem` (M-20) | `MarginBasedCalculator` | `MarginBasedCalculator` (cùng nhánh F&B, thêm nhấn DIO) | `CapacityBasedCalculator` | `BurnBasedCalculator` |

### 17.4. Module MỚI: `BookingSystem` / `CapacityScheduler` (Dịch vụ cá nhân, M8)

**Schema:**

```sql
CREATE TABLE capacity_slot (
    slot_id        BIGSERIAL PRIMARY KEY,
    capacity_unit_id INTEGER NOT NULL REFERENCES capacity_unit(capacity_unit_id), -- ghe/phong
    slot_start_tick  INTEGER NOT NULL,
    slot_end_tick    INTEGER NOT NULL,
    status           SMALLINT NOT NULL,   -- 0=Open 1=Held 2=Booked 3=Completed 4=NoShow
    staff_contract_id INTEGER REFERENCES staff_contract(staff_contract_id) -- NULL = chua gan nhan vien
);

CREATE TABLE appointment (
    appointment_id   BIGSERIAL PRIMARY KEY,
    company_id       INTEGER NOT NULL,
    offering_id      INTEGER NOT NULL REFERENCES offering(offering_id), -- ServicePackage
    customer_agent_id INTEGER NOT NULL,
    slot_id          BIGINT  NOT NULL REFERENCES capacity_slot(slot_id),
    booked_at_tick   INTEGER NOT NULL,
    price_vnd        BIGINT  NOT NULL,
    status           SMALLINT NOT NULL    -- 0=Confirmed 1=CheckedIn 2=Completed 3=Cancelled 4=NoShow
);
CREATE UNIQUE INDEX ux_slot_single_booking ON appointment(slot_id) WHERE status NOT IN (3,4);
```

**Thuật toán phân bổ lịch (`CapacityScheduler.TryBook`):**

1. Tại `day boundary`, `CapacityScheduler` sinh `CapacitySlot` cho ngày kế tiếp từ `CapacityUnit.CapacityQty × OpenHours`, chia theo độ dài dịch vụ chuẩn của `ServicePackage` (ví dụ slot 30 phút cho gói cắt tóc 30 phút).
2. Khi nhận `Command: BookAppointment{customerId, offeringId, preferredWindow}`, scheduler tìm `CapacitySlot` còn `status=Open` khớp `preferredWindow` **và** có `staff_contract_id` khả dụng theo `ShiftRoster` (M-17) — đây là điểm nối bắt buộc với `StaffSchedulingSystem`, khác F&B (nơi lịch ca không gate việc nhận đơn).
3. Khóa nguyên tử slot (`status Open → Held` trong cùng command, tránh double-booking giữa 2 người chơi/NPC cùng lúc — cùng kiểu khóa nguyên tử đã dùng ở `M-46 AuctionSystem`, §4 dòng "không có trạng thái đã trừ tiền nhưng chưa chuyển tài sản").
4. Nếu không còn slot khớp: `Reject(NoCapacityAvailable)` — đây **chính là** bài học trung tâm Mục 4.2 brief "doanh thu bị chặn trên bởi công suất vật lý", không phải lỗi; không có nhánh "ép nhận thêm" như F&B có thể làm bằng tăng tốc phục vụ.
5. `Appointment.Completed` phát `BookingSettledIntent` → `PosSystem` ghi nhận thu (§17.3) → `LedgerSystem` ghi bút toán **không khác gì** bút toán bán hàng F&B (vẫn `Dr Cash/AR, Cr Revenue`), chỉ khác `Dimension` gắn `capacity_unit_id` thay `menu_item_id`.
6. `CapacityBasedCalculator` (§17.2) đọc `SUM(slot_end-slot_start) WHERE status=Completed` làm `soldHours`, `SUM` toàn bộ `CapacitySlot` trong kỳ làm `capacityHours` → `Utilization Rate`.

### 17.5. Module MỚI: `SubscriptionBillingSystem` và `FundingRoundSystem` (Tech/SaaS, M10)

**`SubscriptionBillingSystem` — schema tối giản:**

```sql
CREATE TABLE subscription_tier (       -- = Offering.offering_kind='SubscriptionTier'
    tier_id        INTEGER PRIMARY KEY REFERENCES offering(offering_id),
    monthly_price_vnd BIGINT NOT NULL,
    gross_margin_bps  INTEGER NOT NULL  -- 100% - ty le chi phi cloud/subscriber
);
CREATE TABLE subscription (
    subscription_id  BIGSERIAL PRIMARY KEY,
    company_id       INTEGER NOT NULL,
    customer_agent_id INTEGER NOT NULL,
    tier_id          INTEGER NOT NULL REFERENCES subscription_tier(tier_id),
    started_tick     INTEGER NOT NULL,
    churned_tick     INTEGER           -- NULL = dang active
);
```

Mỗi `day boundary`, `SubscriptionBillingSystem` quét `subscription` active, ghi nhận doanh thu định kỳ (giống `RevenueAppDelivery` nhưng không qua `PosSystem`), và chạy mô hình rời bỏ (churn) theo RNG stream riêng (cùng kiểu tách stream đã làm ở M-40 Offline, §4 dòng 702) để tính `ChurnedSubscribers`.

**`FundingRoundSystem` — thay `LoanSystem` cho SaaS, schema cap table nhiều vòng:**

```sql
CREATE TABLE funding_round (
    round_id         SERIAL PRIMARY KEY,
    company_id       INTEGER NOT NULL,
    round_kind        SMALLINT NOT NULL,  -- 0=Seed 1=SeriesA 2=SeriesB
    pre_money_valuation_vnd BIGINT NOT NULL,
    amount_raised_vnd BIGINT NOT NULL,
    investor_name     TEXT,
    closed_tick       INTEGER NOT NULL,
    dilution_bps      INTEGER NOT NULL    -- = amount_raised / post_money, theo tenth-bps
);
CREATE TABLE cap_table_entry (
    company_id    INTEGER NOT NULL,
    holder_name   TEXT NOT NULL,          -- "Founder" | ten nha dau tu
    round_id      INTEGER REFERENCES funding_round(round_id), -- NULL = von sang lap ban dau
    ownership_bps INTEGER NOT NULL,        -- % so huu SAU khi pha loang do round nay, cong don <=10000
    PRIMARY KEY (company_id, holder_name, round_id)
);
```

**Bút toán khi đóng 1 vòng gọi vốn (vẫn double-entry, không khác gì `LoanSystem` về mặt ghi sổ):**

```csharp
ledger.Post(LedgerEventType.FundingRoundClosed, tick,
    memo: $"Series A tu {investorName}, {amountRaised} VND, pre-money {preMoney}",
    lines: stackalloc JournalLine[]
    {
        JournalLine.Dr(AccountCode.BankDeposit,      amountRaised),  // No: tien ve
        JournalLine.Cr(AccountCode.InvestorCapital,  amountRaised),  // Co: von gop nha dau tu
    },
    idempotencyKey: $"{tick}:FundingRound:{roundId}",
    payload: new { roundId, amountRaised, preMoney, dilutionBps });
// Khong co Loan/AmortSchedule/InterestExpense — day la von chu so huu, khong phai no.
// Khac LoanSystem: khong co ILoanEligibilityCheck (G0/G1/G2); gate la DEC-… cua Economist
// (can MRR toi thieu cho Series A, LTV:CAC toi thieu cho Series B) o lop EconomicProfile, khong o Ledger.
```

`cap_table_entry.ownership_bps` được tính lại ở mỗi vòng đóng (`PostingRule` riêng `FundingRoundPostingRule` chạy sau bút toán trên) — founder bị pha loãng tự động, không cần `AmortSchedule` vì đây không phải nợ phải trả dần.

### 17.6. Kiến trúc HUD/read-model theo ngành

```csharp
// CapitalPulse.Sim/ReadModel/DashboardReadModel.cs
public sealed record DashboardReadModel(
    int    CompanyId,
    string KpiSetId,                 // MOI v0.6: "FnB_Margin" | "Retail_Margin" | "Service_Capacity" | "SaaS_Burn"
    ImmutableArray<KpiWidgetValue> Widgets);

public sealed record KpiWidgetValue(string WidgetKey, string DisplayValueFormatted, AlertLevel Alert);
```

`KpiSetId` được `ReadModel Builder` (SC4, §2.1) gán theo `Company.BusinessModel.EconomicProfileType` — **không phải** Presentation tự suy luận. Presentation (`GA3 View Binder`, §2.1) đọc `KpiSetId` để chọn đúng **bố cục widget đã cấu hình trước** (CSV/JSON, cùng nguồn dữ liệu tĩnh với §1.4 `PE4`): bộ `FnB_Margin`/`Retail_Margin` hiển thị "Lợi nhuận Kinh tế" màu đỏ khi âm (như hiện tại); bộ `Service_Capacity` thay bằng widget "Tỷ lệ sử dụng công suất"; bộ `SaaS_Burn` **thay hẳn ngưỡng cảnh báo** — `NetBurnVnd` âm không gắn `AlertLevel.Red` mặc định, mà so với `RunwayMonths` (đỏ chỉ khi `Runway < RunwayWarningThresholdMonths`, tham số theo ngành, không phải ngưỡng "lợi nhuận âm = đỏ" dùng chung). Đây hiện thực hóa đúng cảnh báo Mục 4.3 của brief 00f và tuân thủ R2 (§2.3): Presentation vẫn **chỉ đọc**, chỉ khác là nó đọc thêm 1 trường định tuyến (`KpiSetId`) để biết đọc **bộ nào**, không tự tính hay tự quyết định ngưỡng.

### 17.7. Rủi ro kỹ thuật

**Xác nhận: không cần viết lại `LedgerSystem`/bất biến ∑Nợ=∑Có (§6.4).** Kế toán kép đúng với mọi ngành — một bút toán bán gói dịch vụ, một bút toán ghi nhận MRR, một bút toán gọi vốn Series A đều chỉ là `Dr`/`Cr` vào đúng `AccountCode`, không khác về cấu trúc với bút toán bán combo cà phê ở §6.3. Toàn bộ 5 lớp phòng thủ ở §6.4 (constructor, posting rule test, trial balance, property test, DB check) tiếp tục áp dụng nguyên trạng cho mọi `BusinessModel`. Phần phải tổng quát hóa nằm ở **tầng phía trên Ledger**: catalog (`Offering`/`CostComponent`/`CapacityUnit`, §17.1) và tầng tính KPI (`IEconomicProfileCalculator`, §17.2) — đúng như Chart of Accounts (§6.1) đã tách `CostBehavior` ra khỏi `KpiEngine` từ trước (Sửa Vòng 2), kiến trúc đó hóa ra **đã chuẩn bị sẵn** một phần cho việc này.

**Độ phức tạp tương đối (ước lượng cho Senior BA/PM lập kế hoạch M7-M10):**

| Hạng mục | Độ phức tạp | Lý do |
| :--- | :--- | :--- |
| ERD §17.1 (Offering/CostComponent/CapacityUnit) | **Trung bình** | Thêm bảng + migration dữ liệu 1 lần, không đổi runtime `WorldState` hiện có — cùng pattern đã dùng cho `REGION` ở §16.1.2 |
| Economic Profile Router §17.2 | **Trung bình-cao** | Phải tách `KpiEngineSystem` hiện tại thành interface + 1 implementation đầu tiên (`MarginBasedCalculator`) **trước khi** viết 2 implementation còn lại — nếu M0-M6 không làm bước tách này, M7 phải refactor một module đã có 21 test case gắn chặt (§9.2 `M-20`, XL effort) |
| `BookingSystem` §17.4 | **Cao** | Module hoàn toàn mới, phải tích hợp khóa nguyên tử với `StaffSchedulingSystem` (M-17) — rủi ro double-booking tương tự đã giải ở `M-46 AuctionSystem` |
| `SubscriptionBillingSystem`/`FundingRoundSystem` §17.5 | **Cao nhất** | Không tái dùng được `LoanSystem`/`PosSystem`; cap table pha loãng nhiều vòng là logic mới hoàn toàn, cần Economist xác nhận công thức dilution trước khi code |

**Rủi ro lớn nhất nếu làm ẩu ở bước này:** nếu §17.1/§17.2 **không** được dựng đúng từ M0 (tức là nếu nhóm trì hoãn tổng quát hóa tới tận M7 khi thêm Retail), thì toàn bộ dữ liệu F&B đã tích lũy qua M0-M6 (hàng trăm nghìn `JournalEntry`, `KpiSnapshot` lịch sử, save file `.cpsave` của playtester) sẽ phải chạy qua một **migration hồi tố** gắn `business_model_id`/`offering_id` suy diễn ngược cho từng `MenuItem`/`Ingredient` đã tồn tại — đúng kiểu rủi ro đã né được ở `REGION` (§16.1.2) nhưng lần này nặng hơn vì đối tượng cần gắn lại là **hàng loạt bản ghi runtime đã sinh ra qua nhiều tháng game**, không phải dữ liệu tham chiếu tĩnh nạp 1 lần. Rủi ro thứ hai, nhẹ hơn nhưng dễ bị bỏ qua: nếu `KpiEngineSystem` không được tách interface ngay (§17.2) mà cứ cộng thêm `if (businessModel == SaaS) {...}` trực tiếp vào code cũ, mỗi ngành mới sau đó sẽ làm `KpiEngineSystem` phình thành một khối điều kiện khó test — đúng loại nợ kỹ thuật mà `CostBehavior`/`AccountMeta` (§6.1) đã cố tình tránh bằng metadata-driven design; không áp cùng nguyên tắc ở đây là tự mâu thuẫn với quyết định kiến trúc đã có.

---

## 18. ĐA DẠNG ĐỊNH DẠNG F&B & KÊNH PHỤC VỤ LINH HOẠT (SCOPE CHANGE #07)

Tích hợp `docs/phase1/00g_brief_da_dang_fnb_va_giao_hang.md` (DEC-080..DEC-087). **Ràng buộc cứng:** `MENU_ITEM`/`BOM_LINE`/`INGREDIENT`/`EQUIPMENT` loại bàn (§5.1), `CUSTOMER_ORDER`/`CHANNEL_CONTRACT` (§5.1), `AppSalePostingRule`/`AccountCode.ArAppDelivery`/`RevenueAppDelivery` (§6.3), và bất biến ∑Nợ=∑Có (§6.4) **không đổi một dòng nào**. Toàn bộ mục này cộng thêm vào lớp đã có, đúng tinh thần "tổng quát hóa là thêm trừu tượng phía trên, không viết lại" đã tuyên bố ở §17.

### 18.1. `FnbFormat` — bảng con 1-1, đúng pattern class-table §17.1 (DEC-080/081/087)

**Vì sao không mở `BusinessModel` thứ 6:** Brief §2 nói rõ đây là trục tổng quát hóa **trong** F&B, không phải mô hình kinh doanh mới — vậy `FnbFormat` không treo vào `BUSINESS_MODEL` như một giá trị `code` khác, mà là **một bảng con 1-1 của chính `COMPANY`**, kích hoạt có điều kiện khi `BusinessModel.Code = 'FnB'`. Cùng kỹ thuật đã dùng cho `OFFERING`→`MENU_ITEM` ở §17.1: bảng cha giữ trường chung, bảng con giữ trường đặc thù, discriminator ở cha, **không ALTER** bảng đang chạy.

```mermaid
erDiagram
    BUSINESS_MODEL ||--o{ COMPANY : "fixed at founding (§17.1)"
    COMPANY ||--o| FNB_FORMAT_ASSIGNMENT : "fixed at founding (DEC-080), chi khi BusinessModel=FnB"
    FNB_FORMAT_ASSIGNMENT }o--|| FNB_FORMAT : "tham chieu dinh dang"

    FNB_FORMAT {
        int    fnb_format_id PK
        string code "Lau|NuocCafe|AnVat|QuanCom|PhoVanPhong|KhacTuDo"
        int    foot_traffic_sensitivity_bps "do nhay vi tri mat pho vs luu tru"
        int    min_sqm_per_seat_tenth       "m2/cho ngoi x10, [GIA DINH] Economist chot so"
        int    avg_dwell_minutes            "thoi gian chiem ban trung binh"
        int    avg_ticket_vnd               "bien do gia ve trung binh, dinh huong"
        int    peak_concentration_bps       "do tap trung theo gio cao diem"
        int    delivery_suitability         "0=Thap 1=TrungBinh 2=Cao -- DEC-081/082"
    }
    FNB_FORMAT_ASSIGNMENT {
        int company_id      PK FK "1-1 voi COMPANY, GAN COO VINH VIEN - DEC-080"
        int fnb_format_id   FK
        int assigned_tick   "= founded_tick, khong doi sau do"
    }
```

**Vì sao tách `FNB_FORMAT_ASSIGNMENT` ra khỏi `COMPANY` thay vì thêm cột `fnb_format_id` trực tiếp vào `COMPANY`:** `COMPANY` (§5.1) đã có `business_model_id FK` dùng cho **mọi** ngành — thêm `fnb_format_id` trực tiếp vào đó sẽ là cột `NULL` cho 4/5 ngành còn lại (Retail/PersonalServices/SaaS/Ecommerce), đúng vấn đề "cột NULL hàng loạt" mà §17.1 đã nêu lý do chọn class-table thay single-table. Bảng assignment 1-1 tùy chọn giữ `COMPANY` sạch, và là đúng khuôn mẫu `OFFERING ||--o| MENU_ITEM` đã dùng.

**Migration dữ liệu (DEC-087, không hồi tố):** mọi `Company` F&B đã tồn tại trước Brief #07 (Kịch bản 1-4 đã kiểm toán) được nạp 1 dòng `FNB_FORMAT_ASSIGNMENT` với `fnb_format_id = KhacTuDo` tại migration, **không đổi số nền** — cùng chiến lược migration-cộng-dữ-liệu-không-đổi-schema-runtime đã dùng cho `REGION` (§16.1.2) và cho `MENU_ITEM→OFFERING` (§17.1). `KhacTuDo` giữ baseline gốc `kich_ban_game.md` không ràng buộc thêm (DEC-080), nên không system nào đọc `FnbFormat.delivery_suitability`/`avg_dwell_minutes` của các company này cần thay đổi hành vi.

**Tác động tới module hiện có:** `OrderSystem` (M-11)/`QueueServiceSystem` (M-10) đọc `FnbFormat.avg_dwell_minutes` của company sở hữu `Store` để tham số hóa thời gian chiếm `DiningTable` (`CAPACITY_UNIT` §17.1) — company `KhacTuDo` dùng đúng hằng số đang hard-code hiện tại (giữ qua `avg_dwell_minutes` mặc định bằng giá trị cũ, không phải số mới). `StaffSchedulingSystem` (M-17) đọc `peak_concentration_bps` để gợi ý ca giờ cao điểm (gợi ý, không gate cứng — khác `BookingSystem` §17.4 nơi lịch ca gate việc nhận đơn).

### 18.2. `OrderChannel` ở mức đơn hàng + `IDeliveryPlatformAdapter` (DEC-083/086)

**Phân biệt với `CHANNEL_CONTRACT.channel_id` đã có (§5.1):** `SALES_CHANNEL`/`CHANNEL_CONTRACT` hiện tại mô hình hóa **đối tác bán hàng** (ví dụ "App Delivery #1" với `commission_bps`/`packaging_cost_vnd`/`settlement_period_days` riêng — đúng là khuôn cho giao hàng, xem §6.3). `OrderChannel` là một trục **khác, trực giao**: nó trả lời "khách nhận hàng kiểu gì" (Dine-in/Takeaway/Delivery) ở **mức từng đơn**, không khóa theo công ty (DEC-083). Một đơn `channel=Delivery` thì **bắt buộc** có `channel_id` trỏ tới một `CHANNEL_CONTRACT` loại `SalesChannelKind=DeliveryPlatform`; đơn `channel=DineIn`/`Takeaway` thì `channel_id` trỏ tới `CHANNEL_CONTRACT` nội bộ kiểu `SalesChannelKind=Direct` (commission 0%, đã tồn tại ngầm trong dữ liệu hiện có dưới dạng "kênh tại quán").

```csharp
// CapitalPulse.Sim/Order/OrderChannel.cs — MOI, cot additive tren CUSTOMER_ORDER
public enum OrderChannel : byte { DineIn = 0, Takeaway = 1, Delivery = 2 }

// CUSTOMER_ORDER them 1 cot (ALTER TABLE ADD COLUMN, mac dinh DineIn cho du lieu cu --
// an toan vi day la tag mo ta, khong anh huong so lieu da ghi vao Ledger):
//   ALTER TABLE customer_order ADD COLUMN channel SMALLINT NOT NULL DEFAULT 0;
```

```csharp
// CapitalPulse.Sim/Delivery/DeliveryPlatformProfile.cs
// = tham so hoa cua 1 CHANNEL_CONTRACT khi SalesChannelKind=DeliveryPlatform (DEC-086).
public sealed record DeliveryPlatformProfile(
    int    ChannelContractId,
    string DisplayNameKey,      // i18n key, TEN MOCK vd "platform.quickship" -- khong dung thuong hieu thuc, DEC-086
    Rate   CommissionRate,      // 20-27%, Economist chot so, tai dung CommissionBase (§6.3)
    CommissionBase CommissionBase,
    Money  PackagingCostPerOrder,
    Money  ShippingFeePerOrder,
    Rate   ShippingFeeSharePaidByStore, // 0%=khach chiu het, 100%=quan chiu het, giua=dong khuyen mai
    int    SlaMinutes,          // thoi gian cam ket giao, nguon cua DeliverySlaMissed (§18.3)
    int    SettlementDays);     // = CHANNEL_CONTRACT.settlement_period_days, nguon DSO (khong doi §6.3)

/// <summary>
/// Diem noi 1 diem cho moi nha cung cap giao hang mo phong. KpiEngine/OrderSystem goi
/// qua interface nay, khong biet platform nao dang chay dang sau -- cung triet ly voi
/// IEconomicProfileCalculator (§17.2): them platform moi = them 1 class, khong sua OrderSystem.
/// </summary>
public interface IDeliveryPlatformAdapter
{
    DeliveryPlatformProfile Profile { get; }

    /// <summary>Tra ve bao gia da ap dung dung CommissionBase + split phi ship, DETERMINISTIC
    /// (khong goi random/wall-clock -- moi bien dong SLA/tu choi don dung RNG stream rieng
    /// theo OrderId, cung kieu tach stream da lam o M-40, §3.4.1).</summary>
    DeliveryQuote Quote(DeliveryOrderContext ctx, IRandomStream rng);
}

public readonly record struct DeliveryOrderContext(
    int OrderId, int StoreId, Money NetPrice, int RequestedTick, FnbFormatId StoreFnbFormat);

public readonly record struct DeliveryQuote(
    Money Commission, Money PackagingCost, Money ShippingFeeChargedToStore,
    Money ShippingFeeChargedToCustomer, int CommittedEtaTick);

/// <summary>Mock duy nhat o M0-M2 (DEC-086): doc het tham so tu DeliveryPlatformProfile,
/// khong goi API ngoai. Them platform thu 2 = them 1 profile + 1 instance, khong sua class nay.</summary>
public sealed class MockDeliveryPlatformAdapter : IDeliveryPlatformAdapter
{
    public DeliveryPlatformProfile Profile { get; }
    public MockDeliveryPlatformAdapter(DeliveryPlatformProfile profile) => Profile = profile;

    public DeliveryQuote Quote(DeliveryOrderContext ctx, IRandomStream rng)
    {
        var commission = ctx.NetPrice.ApplyRate(Profile.CommissionRate, Rounding.HalfAwayFromZero);
        var storeShip   = Profile.ShippingFeePerOrder.ApplyRate(Profile.ShippingFeeSharePaidByStore, Rounding.HalfAwayFromZero);
        var custShip    = Profile.ShippingFeePerOrder - storeShip;
        return new DeliveryQuote(commission, Profile.PackagingCostPerOrder, storeShip, custShip,
            ctx.RequestedTick + Profile.SlaMinutes);
    }
}
```

**Posting rule — tái dùng `AppSalePostingRule` (§6.3), không viết lại:** `AppSaleIntent` ở §6.3 **đã** có `CommissionRate`/`CommissionBase`/`PackagingCostPerUnit`/`SettlementDays` — đúng hình dạng cần cho Delivery. Phần duy nhất phải thêm là 1 dòng bút toán `ShippingFeeChargedToStore` (ghi `Dr ShippingExpense / Cr BankDeposit` hoặc trừ thẳng vào `receivable`, Economist chốt xử lý kế toán chính xác) và gắn `dim.OrderChannel` vào `CostCenter` (mở rộng `CostCenter(StoreId, ChannelId, MenuItemId)` hiện có thêm 1 trường `OrderChannel` — additive, không đổi 3 trường cũ) để `INV-LEDGER-03` (§6.4) đối soát được riêng theo kênh phục vụ, không chỉ theo đối tác. Đơn `DineIn`/`Takeaway` tiếp tục dùng `PosSystem` (M-12) ghi thu tại két như hiện tại, không qua `IDeliveryPlatformAdapter`.

### 18.3. `KitchenQueue` — hàng đợi bếp dùng chung, capacity contention (DEC-085)

**Mô hình hóa như 1 `CAPACITY_UNIT` đặc biệt, tái dùng §17.1:** `KitchenQueue` không phải một bảng mới đứng riêng — nó là một dòng trong `CAPACITY_UNIT` (§17.1) với `unit_kind = KitchenStation`, `capacity_qty` = số "suất bếp" đồng thời (hàm của `EQUIPMENT` bếp + số nhân viên bếp đang ca, do `InventorySystem`/`StaffSchedulingSystem` cấp). Điều này cho phép `KpiEngineSystem`/`CapacityBasedCalculator` (§17.2) đọc `UtilizationBps` của bếp bằng **đúng cơ chế** đã viết cho Dịch vụ cá nhân (§17.4 `CapacityScheduler`), dù F&B dùng `MarginBasedCalculator` làm KPI chính — tận dụng hạ tầng đo lường, không copy code mới.

```csharp
// CapitalPulse.Sim/Kitchen/KitchenQueue.cs
public enum KitchenPriorityPolicy : byte { Fifo = 0, DineInPriority = 1, EarliestDeadlineFirst = 2 }

public sealed record PrepTicket(
    int OrderId, int StoreId, OrderChannel Channel, int EnqueuedTick,
    int EstimatedPrepTicks, int? SlaDeadlineTick); // NULL cho DineIn/Takeaway, co gia tri cho Delivery

/// <summary>
/// Mo rong QueueServiceSystem (M-10) da co, KHONG viet lai station Prep -- chi doi nguon
/// cua PrepTicket tu "chi CUSTOMER_ORDER dine-in" thanh "CUSTOMER_ORDER bat ky channel".
/// </summary>
public sealed class KitchenQueue
{
    public int  CapacityUnitId { get; }       // FK CAPACITY_UNIT, unit_kind=KitchenStation
    public KitchenPriorityPolicy Policy { get; }
    private readonly List<PrepTicket> _pending = new();

    public void Enqueue(PrepTicket t) => _pending.Add(t);

    /// <summary>Goi moi tick tu QueueServiceSystem. Tra ve ticket ke tiep duoc phuc vu,
    /// theo policy cau hinh cho Store (nguoi choi/BA chon, khong hard-code).</summary>
    public PrepTicket? DequeueNext(int nowTick, int freeSlots)
    {
        if (_pending.Count == 0 || freeSlots <= 0) return null;
        PrepTicket chosen = Policy switch
        {
            KitchenPriorityPolicy.Fifo              => _pending.OrderBy(t => t.EnqueuedTick).First(),
            KitchenPriorityPolicy.DineInPriority     => _pending
                .OrderBy(t => t.Channel == OrderChannel.DineIn ? 0 : 1) // dine-in cham tien do truc tiep khach dang ngoi
                .ThenBy(t => t.EnqueuedTick).First(),
            KitchenPriorityPolicy.EarliestDeadlineFirst => _pending
                .OrderBy(t => t.SlaDeadlineTick ?? int.MaxValue)        // EDF: delivery sap tre duoc len truoc
                .ThenBy(t => t.EnqueuedTick).First(),
            _ => throw new NotSupportedException(),
        };
        _pending.Remove(chosen);
        return chosen;
    }
}
```

**Cơ chế SLA-miss:** khi `PrepTicket.Channel == Delivery` hoàn tất sau `SlaDeadlineTick`, hệ thống phát `DeliverySlaMissed{OrderId, OverrunTicks}` — event này (không phải bút toán) nuôi hai nơi: (1) `IDeliveryPlatformAdapter` mock có thể áp phạt (trừ thêm vào `Commission` kỳ sau, tham số hóa qua `DeliveryPlatformProfile`, Economist chốt) và (2) `CustomerAgentSystem` (M-09, §3.3 dòng 9) hạ điểm hài lòng/review — **cùng loại hậu quả bằng số liệu, không hard-lock**, đúng nguyên tắc DEC-082 "dạy bằng hệ quả". Đơn `DineIn` trễ không có `SlaDeadlineTick` nhưng vẫn cộng vào `WaitTicks`/`CustomerAbandonedQueue` đã có ở `QueueServiceSystem` — tức là **cùng một hàng đợi vật lý, hai cách đo hậu quả khác nhau theo kênh**, đúng tinh thần DEC-085.

**Điểm mở rộng "Khu bếp giao hàng riêng" (M-sau, DEC-085 — chỉ thiết kế điểm mở, không code chi tiết):** vì `KitchenQueue` đã là 1 `CAPACITY_UNIT`, nâng cấp trả phí "tách bếp giao hàng" chỉ cần: (1) `Store` sở hữu **một `CAPACITY_UNIT` thứ hai** `unit_kind=DeliveryKitchenStation` sau khi mua nâng cấp (giống cách `CapacityUnit` nhân lên khi mở thêm `DiningTable`, không đổi schema); (2) một `KitchenRoutingPolicy` ở `OrderSystem` (M-11) đọc `Order.Channel` để route `PrepTicket` vào đúng `KitchenQueue` instance theo FK `CapacityUnitId` — `Delivery` vào queue riêng, `DineIn`/`Takeaway` vào queue chính; (3) không cần đổi `PrepTicket`/`KitchenQueue` ở trên, chỉ cần **nhiều instance** của cùng class. Đây là lý do thiết kế `KitchenQueue` là 1 instance theo `CapacityUnitId` ngay từ đầu, không phải singleton theo `StoreId` — tránh phải refactor khi tính năng này mở ở M-sau.

### 18.4. `DashboardReadModel`/`KpiSetId` — CM tách theo kênh phục vụ

Mở rộng `KpiSetId="FnB_Margin"` (§17.6) để Presentation vẽ thêm breakdown theo `OrderChannel`, **chỉ thiết kế field, số do Economist cấp qua `IEconomicProfileCalculator`/`MarginBasedCalculator` (§17.2) tính ra**:

```csharp
// CapitalPulse.Sim/ReadModel/ChannelContributionRM.cs — MOI, cong vao KpiDashboardRM (§7.4)
public sealed record ChannelContributionRM(
    OrderChannel Channel,
    Money   Revenue,
    Money   VariableCost,          // gom COGS + bao bi + hoa hong + ship chiu boi quan (§18.2)
    Money   ContributionMargin,    // Core tinh, UI khong tru lai (dung nguyen tac §7.5)
    Rate    ContributionMarginRatio,
    long    OrderCount,
    int?    SlaMissRateBps,        // NULL cho DineIn/Takeaway (khong co SLA)
    CmHealth Health);

// KpiDashboardRM (§7.4, da ton tai) them 1 truong, khong doi truong cu:
//   ImmutableArray<ChannelContributionRM> ChannelBreakdown
```

`ReadModel Builder` (SC4, §2.1) điền `ChannelBreakdown` bằng cách gọi `MarginBasedCalculator` (§17.2) 3 lần với `CompanyLedgerView` đã lọc theo `Dimension.OrderChannel` (mở rộng additive của `CostCenter`, §18.2) — tái dùng đúng 1 công thức CM đã có, không viết công thức mới ở tầng read-model (đúng R2, §7.5: Presentation/ReadModel Builder không tự tính, chỉ gọi lại cùng calculator với tham số lọc khác). Widget hiển thị (bảng 3 cột Dine-in/Takeaway/Delivery, cảnh báo đỏ khi `Health=Negative` ở kênh Delivery trong khi tổng công ty vẫn dương — đúng kịch bản DEC-082 "lẩu đẩy giao hàng cao mà không biết đang lỗ ở riêng kênh đó") thuộc phạm vi Designer/BA, không thiết kế ở đây.

### 18.5. Rủi ro kỹ thuật

| Rủi ro | Mô tả | Biện pháp |
| :--- | :--- | :--- |
| **Đồng bộ trạng thái đơn giao hàng với server-authoritative (Brief #01)** | `IDeliveryPlatformAdapter.Quote` và timer SLA chạy **trên server** (SimHost) như mọi `IEconomicIntent` khác (§2.2 luồng dữ liệu một chiều) — không có client nào được tự tính ETA hay tự quyết "giao trễ". Rủi ro cụ thể: nếu client (ví dụ UI theo dõi đơn giao hàng kiểu "bản đồ shipper") nội suy vị trí/trạng thái đơn mà không có read-model tương ứng, sẽ vi phạm R2 (§7.5) và tạo lệch giữa hiển thị và sự thật server — giống class lỗi đã né ở `AppSalePostingRule` (lãi giả/lỗ thật, §6.3) nhưng ở dạng "giao hàng ảo". | `DeliveryOrderContext`/`DeliveryQuote` chỉ sinh trong Simulation Core; mọi hiển thị trạng thái đơn giao hàng phải đi qua 1 `DeliveryOrderRM` mới (cùng khuôn `CustomerVisualRM`, §7.4) — cấm Presentation tự suy ETA bằng đồng hồ client. RNG của `Quote` dùng stream riêng theo `OrderId` (cùng kiểu tách stream M-40, §3.4.1) để replay được (§3.5). |
| **Shared-kitchen contention che lấp nguyên nhân gốc trong báo cáo** | Khi `KitchenQueue` (§18.3) nghẽn do đơn Delivery tăng vọt, `WaitTicks`/`CustomerAbandonedQueue` của khách Dine-in tăng theo — nếu báo cáo không tách theo kênh (§18.4), người chơi dễ kết luận sai "bếp chậm" thay vì "đang ôm quá nhiều đơn giao hàng cùng lúc", làm lệch bài học DEC-085. | `QueueServiceSystem` (M-10) phải gắn `OrderChannel` vào mọi `ServiceCompleted`/`CustomerAbandonedQueue` event (đã có `dim`/`CostCenter` làm chỗ gắn, §18.2) để `PostMortemSystem` (M-24, §15.5) có thể quy đúng nguyên nhân theo kênh, không chỉ theo tổng thể. |
| **`FnbFormat.delivery_suitability` bị hiểu thành hard-lock thay vì tín hiệu** | DEC-082/083 chốt rõ đây là thiết kế dạy-bằng-hậu-quả, không khóa cứng; rủi ro kỹ thuật là một dev sau này vô tình chặn `Command: SetChannelMix` khi `deliverySuitability=Thấp`, phá vỡ DEC-083 ("không hard-lock"). | Mọi gate cứng (reject command) chỉ áp dụng cho ràng buộc vật lý thật (hết `KitchenQueue` capacity, hết nguyên liệu) — `delivery_suitability` **chỉ** được đọc ở tầng `CapacityBasedCalculator`/`MarginBasedCalculator`/`DeliverySlaMissed` (hậu quả số liệu), không bao giờ ở tầng validate command (`C-xx` list, §7.2). Ghi rõ nguyên tắc này vào comment tại điểm đọc field để review code bắt được vi phạm. |

---

## 19. KIẾN TRÚC MICROSERVICE + DDD + CLEAN ARCHITECTURE (Vòng 1I)

**Bối cảnh:** chủ dự án yêu cầu trực tiếp (1) kiến trúc tổng thể theo hướng **microservice** để dễ bảo trì/nâng cấp, (2) hướng nghiệp vụ theo **DDD**, (3) kiến trúc code theo **Clean Architecture**. Mục này hình thức hóa 3 yêu cầu đó thành quy ước bắt buộc, **không phá bất kỳ DEC đã chốt nào** — đặc biệt không phá DEC-010/D-07/D-08 (server-authoritative, 1 shard = 1 process stateful giữ toàn bộ nền kinh tế quận trong RAM, tick không chạm DB). Microservice hóa mù quáng (tách SimHost thành nhiều service gọi nhau qua network trên tick nóng) sẽ **phá determinism và ngân sách hiệu năng §8** — mục này chọn kiến trúc **hybrid trung thực**, nói rõ đánh đổi, không hứa suông "vừa microservice vừa giữ nguyên hiệu năng".

### 19.1. Clean Architecture — 4 lớp bắt buộc

Thay thế cách chia 3 lớp "ai phụ thuộc Unity" (§2.1 cũ) bằng 4 lớp Clean Architecture chuẩn — **DEC-091**:

| Lớp | Trách nhiệm | Được phép phụ thuộc | Ví dụ trong code hiện có | Namespace convention |
| :--- | :--- | :--- | :--- | :--- |
| **Domain** | Entity, Value Object, Aggregate Root, Domain Service thuần, Domain Event. **Zero dependency** ra ngoài (không reference Application/Infrastructure/Presentation, không reference `UnityEngine`, không I/O). | Chỉ .NET BCL + Domain khác cùng lớp. | `Money`/`Rate`/`GameCalendar` (VO), `Company`/`JournalEntry` (Aggregate Root), `MarginBasedCalculator` (Domain Service), `ISimSystem`/`TimeSystem` | `CapitalPulse.Sim.Domain.<BoundedContext hoặc nhóm>` — ví dụ `CapitalPulse.Sim.Domain.Primitives`, `CapitalPulse.Sim.Domain.Ledger`, `CapitalPulse.Sim.Domain.Catalog` |
| **Application** | Use-case/command handler, orchestrate nhiều Domain object, gọi ra port/interface (chưa biết implementation cụ thể). KHÔNG tự định nghĩa business rule/công thức kinh tế — chỉ điều phối. | Domain + interface của Infrastructure (không phải implementation cụ thể). | `SimulationKernel` (tick orchestrator), `LedgerSystem` (điều phối `JournalEntry`+`MarginBasedCalculator` để post 1 đơn bán) | `CapitalPulse.Sim.Application.<UseCaseGroup>` — ví dụ `CapitalPulse.Sim.Application.Simulation`, `CapitalPulse.Sim.Application.Ledger` |
| **Infrastructure** | Adapter cụ thể cho port do Application định nghĩa: Postgres repository, Redis cache, `IDeliveryPlatformAdapter` mock, MessagePack serializer, NATS publisher. | Application (để implement interface của nó) + Domain (để map sang/từ Domain object) + thư viện ngoài (Npgsql, StackExchange.Redis...). | **Chưa code** (xem `src/README.md` "Chưa code") — khi code, namespace `CapitalPulse.Sim.Infrastructure.<Adapter>` | `CapitalPulse.Sim.Infrastructure.<AdapterGroup>` |
| **Presentation** | ASP.NET Gateway (gRPC/WebSocket) + Unity client. Chỉ đọc ReadModel, format/render, gửi Command (R2/R5, §2.3). | Application (gọi use-case/đọc ReadModel) — **không bao giờ** gọi trực tiếp Infrastructure hay Domain. | Chưa code ở `src/` (ngoài phạm vi Sim Core thuần, xem `src/README.md`) | `CapitalPulse.Gateway.*` (project riêng, ngoài `CapitalPulse.Sim`), `CapitalPulse.Client.*` (Unity, assembly riêng) |

**Dependency Rule (bắt buộc, kiểm tra được bằng `dotnet build` + review, sau này bằng Roslyn analyzer CP-series §3.4.2):**

```
Infrastructure ──┐
                 ├──▶ Application ──▶ Domain
Presentation ────┘
```

Domain **không** có `ProjectReference`/`using` tới Application/Infrastructure/Presentation dưới bất kỳ hình thức nào — đây là điều kiện để Domain test được 100% bằng `dotnet test` không cần DB/network/Unity (R1, §2.3), và là điều kiện để sau này tách bất kỳ Bounded Context nào thành microservice thật (§19.3) mà không viết lại Domain.

**Quan hệ với §2.1 (sơ đồ 5 khối cũ):** §2.1 mô tả **ai phụ thuộc Unity** (góc nhìn hạ tầng/build), §19.1 mô tả **ai phụ thuộc ai về kiến trúc** (góc nhìn Clean Architecture) — hai góc nhìn bổ sung, không mâu thuẫn, xem bảng ánh xạ đã thêm ngay dưới sơ đồ mermaid ở §2.1.

### 19.2. DDD — Bounded Context + Aggregate Root (DEC-092)

5 Bounded Context chốt cho MVP, mỗi context sở hữu đúng 1 (hoặc nhiều, nếu nêu rõ) Aggregate Root — **không có Aggregate Root nào được 2 context cùng sở hữu**, mọi tham chiếu xuyên context đi qua id hoặc Domain Event, không qua object reference trực tiếp:

| Bounded Context | Aggregate Root | Entity/VO chính thuộc context | Module (§4) tương ứng | Ghi chú |
| :--- | :--- | :--- | :--- | :--- |
| **Identity & Player** | `Player` (chưa code) | Account, Session, Permission | M-chưa đánh số (Gateway auth) | Tách microservice thật ngay từ M0-M1 (§19.3) — không nằm trên tick nóng. |
| **Company Operations** | `Company` | `Offering`/`CostComponent`/`CapacityUnit` (class-table §17.1), `FnbFormatAssignment`, `Order` | M-04 (CompanyLifecycle), M-07..M-13 (Pricing/Inventory/Order...) | Lõi generalization §17.1 dùng chung cho FnB/Retail/PersonalService/Ecommerce/SaaS — **1 Aggregate Root `Company` cho mọi BusinessModel**, không tách 5 aggregate riêng theo ngành (tránh trùng lặp, đúng tinh thần DEC-072 strategy pattern). |
| **Ledger & Accounting** | `JournalEntry` | `JournalLine`, `AccountCode` (VO/Enum), `TrialBalance` (chưa code) | M-05 (LedgerSystem) | **Độc lập hoàn toàn với `Company`** — xem ghi chú dưới bảng. |
| **Contract & Market** | `Contract` (chưa code) | Escrow, PenaltyTrigger, MarketClearing | M-De cập (Contract Engine, §11) | Context "trên tick nóng" vì cưỡng chế hợp đồng phải cùng tick nguyên tử với Ledger (D-11) — **giữ trong SimHost monolith**, không tách microservice thật (khác với "Contract Engine" nói chung ở §19.3 — phân biệt rõ phần nào trên tick nóng, phần nào không, xem bảng §19.3). |
| **Realtime & Notification** | `NotificationChannel` (chưa code, map tới Redis Pub/Sub đã có §1.4) | Event fan-out, WebSocket session routing | NW3 (ReadModel Push) | Tách microservice thật (§19.3) — thuần hạ tầng fan-out, không chứa business rule. |

**[GHI CHÚ v0.11, DEC-130]** Bảng trên (5 context) được **mở rộng thành 6 context** bởi §20.1: thêm **Street & Pedestrians** (Aggregate Root `Street`, `CustomerAgent`, `Incident`). Không context nào trong 5 context cũ đổi Aggregate Root.

**`JournalEntry` là aggregate root riêng của Ledger & Accounting, giao tiếp với Company Operations qua Domain Event, KHÔNG tham chiếu trực tiếp ngược** (xác nhận lại, đã áp dụng đúng trong code `Domain/Ledger/JournalEntry.cs`): `JournalEntry` không giữ con trỏ tới `Company`, không có `CompanyId` property trực tiếp ở mức Domain (chỉ ở `CostCenter`/dimension khi mở rộng đầy đủ, §6.2) — lý do: nếu `JournalEntry` tham chiếu ngược `Company`, thay đổi Company Operations (ví dụ đổi shape `Offering`) sẽ buộc phải build lại/validate lại Ledger, phá vỡ tính "Ledger là nguồn sự thật độc lập, immutable, append-only" (D-05, §5.3). Company Operations phát `OrderPlaced`, Application layer (`LedgerSystem.PostFnbSale`) là nơi DUY NHẤT dịch `OrderPlaced` + `ChannelCmInputs` thành `JournalEntry` — đây chính là ranh giới Application orchestrate 2 Domain context mà Domain tự thân không biết về nhau.

**Value Object (xác nhận khớp tư duy VO, immutable, so sánh theo giá trị — đã đúng trong code hiện có, không cần sửa):**

| VO | File | Immutable? | So sánh theo giá trị? |
| :--- | :--- | :--- | :--- |
| `Money` | `Domain/Primitives/Money.cs` | `readonly struct`, mọi phép toán trả record mới | `IEquatable<Money>` theo `(MinorUnits, Currency)`, không theo reference |
| `Rate` | `Domain/Primitives/Rate.cs` | `readonly record struct` | Equality tự sinh bởi `record struct`, theo `Bps` |
| `GameCalendar`/`GameTimestamp` | `Domain/Time/GameCalendar.cs` | `GameCalendar` là `static class` (toán học thuần, không có instance state); `GameTimestamp` là `readonly record struct` | `GameTimestamp` so sánh theo `(Tick, TickOfDay, DayIndex)` |

**Domain Event (tên chuẩn hóa cho toàn dự án, một số đã có cơ chế tương đương, một số là tên MỚI cần dùng khi code use-case tương ứng sau này):**

| Domain Event | Bounded Context phát ra | Ai tiêu thụ | Trạng thái code |
| :--- | :--- | :--- | :--- |
| `OrderPlaced` | Company Operations | Application/Ledger (`LedgerSystem.PostFnbSale` nhận dữ liệu tương đương qua tham số trực tiếp, chưa qua EventBus thật) | **Chưa có EventBus thật** — `LedgerSystem.PostFnbSale` lần này nhận `ChannelCmInputs`/`OrderChannel` trực tiếp qua method call (in-process), tương đương về ngữ nghĩa nhưng chưa là "event" theo đúng nghĩa message bất đồng bộ. Khi `EventBus`/`SC0` (§2.1) được code đầy đủ, đổi thành phát `OrderPlaced` thật. |
| `JournalPosted` | Ledger & Accounting | KpiEngineSystem (chưa code), ReadModel Builder | Tương đương: `LedgerSystem.PostFnbSale` trả về `IReadOnlyList<JournalEntry>` trực tiếp cho caller — chưa phát qua EventBus. |
| `FnbFormatAssigned` | Company Operations | (chưa có consumer cụ thể — dự kiến KpiEngine/Demand khi đọc `FnbFormatProfile`) | `FnbFormatAssignment` constructor hiện tại không phát event, chỉ tạo object — ghi nhận là **việc chưa làm**, không phải lỗi, vì `EventBus`/`ctx.events` (§3.2) chưa code. |

### 19.3. Microservice — kiến trúc hybrid, trung thực về đánh đổi (DEC-093)

**Nguyên tắc tối cao: KHÔNG phá DEC-010.** `SimHost` tiếp tục là **modular monolith theo shard** — 1 process/shard, tick loop đồng bộ đơn luồng, in-RAM, không chạm DB trong tick (§3.2 "Bốn luật tuyệt đối"). Lý do giữ nguyên, nhắc lại từ D-07/D-08/§1.3 C10: tách tick loop thành nhiều service gọi nhau qua network sẽ (1) phá determinism (độ trễ network không deterministic, không replay được — phá D-06), (2) phá ngân sách hiệu năng §8.2 (mỗi network round-trip tốn hàng chục ms, một tick 10 giây thực có hạn mức xử lý rất hẹp), (3) biến "1 shard = 1 nền kinh tế nhất quán trong RAM" (D-08) thành bài toán đồng thuận phân tán không cần thiết cho quy mô 24–60 CCU/shard.

**Nhưng "modular monolith" không có nghĩa là "mọi thứ trộn lẫn".** Bên trong `SimHost`, code phải tổ chức **đúng theo ranh giới Bounded Context** ở §19.2 (namespace `Domain.Catalog`/`Domain.Ledger`/`Domain.Fnb`.../`Application.Ledger`/`Application.Simulation`...) — ranh giới này là **hợp đồng bảo hiểm**: tách thật sau này (nếu quy mô buộc phải tách) chỉ cần đổi **Infrastructure** (in-process method call → gRPC call hoặc message queue), **không viết lại Domain/Application** — đúng tinh thần Dependency Rule ở §19.1.

**Bảng phân loại trung thực — việc nào tách microservice thật / việc nào giữ modular monolith, và LÝ DO (phần quan trọng nhất của mục này):**

| Thành phần | Quyết định | Lý do (đánh đổi hiệu năng, nói thẳng) |
| :--- | :--- | :--- |
| **Tick loop kinh tế** (`SimulationKernel` + toàn bộ 28 system §3.3: Demand/Pricing/Order/Inventory/LedgerSystem/KpiEngine...) | **GIỮ modular monolith theo shard.** Đây là lõi SimHost, không tách. | Mọi system đọc/ghi cùng `WorldState` trong cùng 1 tick đồng bộ (§3.2 luật #1 "không async/Task/thread pool"). Tách thành microservice nghĩa là mỗi lần `DemandSystem` cần giá mới nhất từ `PricingSystem` phải gọi network — chi phí round-trip (ms) × 28 system × nhiều lần/tick sẽ vượt ngân sách 1 tick = vài chục ms xử lý (§8.2) hàng trăm lần. Đây là lý do kỹ thuật cứng, không phải sở thích. |
| **`LedgerSystem`/`JournalEntry`** (Ledger & Accounting) | **GIỮ modular monolith**, nhưng tổ chức rõ namespace `Application.Ledger`/`Domain.Ledger` riêng biệt (đã làm ở lượt code này). | Ghi sổ phải nằm trong cùng tick nguyên tử với system sinh ra giao dịch (D-05 "mọi thay đổi tiền qua Ledger", §6.4 L1-L4 "5 lớp phòng thủ" dựa vào việc Ledger chạy in-process, đồng bộ). Tách Ledger ra network riêng phá vỡ tính nguyên tử "nếu Post thất bại, cả tick coi như chưa hoàn tất" (§14.4). |
| **`IdentityService`** (auth, session, player profile) | **Tách microservice thật từ M0–M1.** | Không nằm trên tick nóng — login/token refresh không cần chạy trong vòng lặp 10 giây/tick của bất kỳ shard nào, và **1 Identity service dùng chung cho TẤT CẢ shard** (trong khi mỗi shard là 1 SimHost riêng) — tách ra là lựa chọn tự nhiên, không đánh đổi hiệu năng nào đáng kể (login là request hiếm, không phải hot path). |
| **`ContractService`** (phần KHÔNG cần cưỡng chế cùng tick: tạo hợp đồng nháp, duyệt điều khoản, lịch sử hợp đồng, tìm kiếm/filter hợp đồng) | **Tách microservice thật** cho phần quản trị/CRUD hợp đồng; **phần cưỡng chế thực thi (escrow, auto-debit, penalty trigger)** giữ trong SimHost (xem dòng "Contract Engine" dưới). | CRUD/tra cứu hợp đồng là use-case đọc nhiều/ghi theo người dùng, không cần chạy đồng bộ với tick kinh tế — tách ra giảm tải cho SimHost, dùng Postgres riêng của service này mà không chiếm RAM/CPU của tick loop. |
| **`Contract Engine` phần cưỡng chế** (escrow, auto-debit, penalty trigger, D-11) | **GIỮ modular monolith trong SimHost.** | D-11 đã chốt rõ lý do: "đặt trong Simulation Core để bút toán và cưỡng chế nằm trong cùng một tick nguyên tử" — đây là ràng buộc cứng, tách ra sẽ tạo khoảng hở thời gian giữa "điều kiện cưỡng chế xảy ra" và "bút toán ghi sổ", mở lỗ hổng gian lận kinh tế (ví dụ rút tiền giữa 2 bước). |
| **`NotificationService`** (fan-out ReadModel delta/event qua WebSocket tới nhiều client) | **Tách microservice thật**, dùng đúng Redis Pub/Sub đã có ở §1.4 (vai trò mở rộng v0.8) làm message bus giữa SimHost và service này. | Thuần hạ tầng fan-out (đọc event, đẩy qua WebSocket), không chứa business rule, không cần biết "tại sao" một event xảy ra — tách ra giúp scale ngang số kết nối WebSocket độc lập với số shard, đúng khuyến nghị gốc "Pub/Sub cho fan-out ReadModel delta tới nhiều instance Gateway WebSocket" đã có trong CHANGELOG v0.8. |
| **`MatchmakingService`** (chọn shard cho người chơi mới, cân bằng tải giữa các shard/quận) | **Tách microservice thật.** | Quyết định "người chơi này vào shard nào" là bài toán cân bằng tải toàn cục, cần nhìn thấy tải của NHIỀU shard cùng lúc — một SimHost (biết duy nhất về chính nó) không phải nơi hợp lý để quyết định việc này. Tách ra cũng cho phép scale/restart độc lập với bất kỳ shard cụ thể. |
| **Gateway** (`NW2`/`NW3`, gRPC + WebSocket ingress/egress) | **Giữ như đã thiết kế ở §1.4/§2.1: stateless, scale ngang, KHÔNG gộp vào SimHost, nhưng cũng KHÔNG coi là "tách mới" — đã tách sẵn từ v0.1.** | Nhắc lại cho đầy đủ bảng, không phải quyết định mới của Vòng 1I. |

**Giao tiếp giữa phần modular monolith (SimHost) và các microservice thật:** qua **message queue/gRPC** (NATS JetStream đã có ở §1.4, hoặc gRPC cho request/response đồng bộ ngắn như "lấy profile người chơi"), **không bao giờ qua shared DB trực tiếp** — ví dụ `IdentityService` và `SimHost` không cùng đọc/viết 1 bảng Postgres để "đồng bộ" trạng thái; `IdentityService` phát `PlayerAuthenticated` (hoặc SimHost gọi gRPC `GetPlayerProfile` khi cần), không join bảng SQL xuyên service. Lý do: shared DB xuyên service là anti-pattern kinh điển của microservice (tạo coupling ẩn qua schema, không ai được đổi schema một mình) — đúng tinh thần "dễ bảo trì/nâng cấp" mà chủ dự án yêu cầu.

**Rủi ro/đánh đổi phải nói rõ với chủ dự án:**

1. **Hybrid phức tạp hơn "tất cả monolith" hoặc "tất cả microservice"** — team phải vận hành ít nhất 2 kiểu hạ tầng (SimHost StatefulSet + các service stateless thường). Đây là chi phí vận hành thật, đổi lại là không phá hiệu năng/determinism của lõi kinh tế.
2. **Ranh giới Bounded Context trong SimHost chỉ là "sẵn sàng để tách", không phải "đã tách".** Nếu code sau này vô tình làm rò rỉ phụ thuộc (ví dụ `Domain.Ledger` tham chiếu ngược `Application.Catalog`), chi phí tách thật sau này sẽ tăng lại — đây là lý do SKILL.md (xem `src/README.md` và `.claude/skills/capital-pulse-architecture/SKILL.md`) phải ép convention này ở MỌI lượt code, không chỉ lượt này.
3. **Phương án B nếu quy mô vượt dự kiến** (nhiều hơn vài chục shard, hoặc 1 shard cần nhiều hơn 60 CCU): đánh giá lại có cần tách tick loop theo khu vực nhỏ hơn trong cùng shard (ví dụ sharding theo từng cụm cửa hàng) trước khi nghĩ tới tách network — tách network cho lõi tick **không** phải hướng giải quyết đầu tiên, vì lý do hiệu năng đã nêu ở dòng đầu bảng.

### 19.4. Infrastructure implementation — Ledger immutability bằng trigger, không bằng REVOKE (DEC-094)

**Bối cảnh:** §5.3 mô tả tầng 1 Ledger (`ledger_event`/`journal_entry`/`journal_line`) là bất biến,
append-only, và DDL mẫu ở đó dùng `REVOKE UPDATE, DELETE ... FROM app_user` để cưỡng chế. Khi hiện
thực hóa thật trên Postgres 18.7 (`CapitalPulse.Infrastructure`), REVOKE này xung đột trực tiếp với
cơ chế kiểm tra khóa ngoại (FK) của Postgres: FK check tự động khóa dòng cha bằng `SELECT ... FOR
KEY SHARE`, và việc khóa đó **cần quyền `UPDATE`** trên bảng cha — quyền đã bị REVOKE chính vì mục
đích bảo vệ bất biến. Hậu quả: mọi INSERT vào `journal_line`/`journal_entry` với FK trỏ tới bảng cha
bị REVOKE sẽ luôn lỗi `42501 permission denied`, bất kể dữ liệu hợp lệ.

**Quyết định (DEC-094):** thay `REVOKE UPDATE, DELETE` bằng **trigger PL/pgSQL `BEFORE UPDATE OR
DELETE` gọi một hàm chung `RAISE EXCEPTION`** trên cả 3 bảng tầng 1. So sánh:

| Tiêu chí | REVOKE privilege (DDL mẫu cũ §5.3) | Trigger `BEFORE UPDATE OR DELETE` (DEC-094) |
| :--- | :--- | :--- |
| Phạm vi chặn | Chỉ 1 role cụ thể bị revoke — role khác (hoặc superuser) vẫn UPDATE/DELETE được | Ở MỨC BẢNG — áp dụng cho MỌI role kết nối, trừ khi ai đó chủ động `DISABLE TRIGGER` (hành động đó tự nó là dấu hiệu bất thường, dễ audit) |
| Tương tác với FK check | **Xung đột**: khóa `FOR KEY SHARE` của FK check cần quyền UPDATE, bị REVOKE chặn luôn — buộc phải bỏ FK | **Không xung đột**: `FOR KEY SHARE` là một lệnh SELECT có lock, không phải câu `UPDATE` thật, nên không kích hoạt trigger `BEFORE UPDATE` — giữ được FK |
| Thông báo lỗi | `42501 insufficient_privilege` — lỗi quyền DB chung, không phân biệt được "cố ý chặn immutable" với "thiếu quyền vì lý do khác" | `RAISE EXCEPTION 'Ledger is append-only...'` — SqlState `P0001`, message rõ ràng, dễ phân biệt khi đọc log |

**Hệ quả kỹ thuật:** nhờ bỏ REVOKE, 2 FK từng phải bỏ vì xung đột (`journal_entry.event_id →
ledger_event`, `journal_line.entry_id → journal_entry`) đã được khôi phục lại đầy đủ (xem
`0002_ledger_event_sourcing.sql`), kèm thêm cột `day_index` denormalize trên `journal_entry` để FK
composite `(event_id, day_index) → ledger_event(event_id, day_index)` hợp lệ về mặt cấu trúc trên
bảng partition. Chi tiết SQL, comment giải thích đầy đủ, và kết quả test thật nằm trong
`src/CapitalPulse.Infrastructure/Migrations/0002_ledger_event_sourcing.sql` + `src/README.md` — đây
là chi tiết triển khai Infrastructure, không đổi bất kỳ quyết định nghiệp vụ nào ở §5.3/§6.



---

## 20. PHỐ SỐNG ĐỘNG: CUSTOMER AGENT SIMULATION + EVENT STREAM + STREET VIEW (SCOPE CHANGE #09, v0.11)

Tích hợp `docs/phase1/00i_brief_pho_song_dong.md` (DEC-103..DEC-109) và phần BA đã viết ở `03_functional_spec_backlog.md` v1.10 (Epic E-37 US-099..112, BR-047..057, Data Dictionary §7.6, bản đồ lát cắt VS1..VS5, REQ-TL-04). **Vòng này chỉ là tài liệu**; mọi "đã/sẽ code" ở dưới là thiết kế, chưa có dòng code nào trong `src/` cho §20 (kiểm tra ở §20.13: bảng tái dùng/bỏ).

**Quy ước nhãn số liệu trong §20:** `[ƯỚC LƯỢNG]` = Tech Lead tính tay từ giả định ghi rõ, **phải đo thật** ở bước S nêu cạnh bên; `[GIA DINH]` = tham số kinh tế/nghiệp vụ chờ Economist/BA/Giảng viên chốt (theo quy ước SKILL.md mục 4.6); `[CHỜ ECONOMIST]` = còn phụ thuộc Economist sau khi đã đọc lại `01_economic_model_spec.md` v0.10 §18 (**đã tồn tại** khi đọc lại cuối lượt: mô hình sinh khách 18.1, vào quán 18.2, hành vi/thanh toán/Ledger 18.3, 8 sự cố 18.4, đối chiếu 18.5; xem §20.14 các điểm lệch cần thống nhất). **Lưu ý đánh số DEC (tránh nhầm):** `DEC-103..109` = Brief #09 §3; `DEC-110..114` = **của Economist** (§18 file 01: 110 bảo toàn ý định/khách nền, 111 vào quán MNL, 112 ghi sổ `PaymentCompleted`, 113 danh mục sự cố, 114 thang oracle); `DEC-115..119` = Phụ lục A Brief #09 (đồng hồ ngày–đêm); `Eco-DEC-120..122` = Economist §18.7 (ranh giới 4 buổi, hệ số nhu cầu buổi × `FnbFormat`, đối chiếu độ phân giải giờ); `DEC-123..129` dự phòng Giảng viên/Designer; **số của Tech Lead trong §20 là `DEC-130..142`** (đổi từ 120..132 theo `06_doi_chieu_pho_song_dong.md` §1.2, DEC-143..150 là của BA) — ở các mục dưới viết `Eco-DEC-110..114` khi nói tới quyết định của Economist. Mọi phép tính tiền/tỷ lệ trong Sim đi qua `Money`/`Rate`/`IntMath.MulDiv` — **không float** (D-03, SKILL.md 4.1).

**Điều KHÔNG đổi (nhắc để khóa phạm vi):** (1) `LedgerSystem.PostFnbSale`, `LedgerOutbox`, `PendingFnbSale`, double-entry, bất biến ∑Nợ=∑Có (DEC-095/096); (2) `MarginBasedCalculator` là nơi duy nhất sống công thức CM; (3) thứ tự 28 system §3.3 (không chèn/đổi thứ tự — xem DEC-132 cách "đặt composite vào slot sẵn có"); (4) `REAL_SECONDS_PER_TICK = 10`, `TICKS_PER_GAME_DAY = 1440` (DEC-056/057, INV-TIME-03); (5) Dependency Rule 4 lớp (DEC-091); (6) Gateway không chứa logic kinh tế (DEC-100/101).

### 20.0. Bản đồ quyết định DEC-130..142 (đọc trước, chi tiết ở các mục sau)

| DEC | Quyết định (1 dòng) | Phương án B (khi nào đổi) | Mục |
| :--- | :--- | :--- | :--- |
| **DEC-130** | Context thứ 6 **"Street & Pedestrians"**: AR `Street`, `CustomerAgent`, `Incident`; `KitchenQueue` ở Company Operations; nối bằng port + domain event | Gộp vào Company Operations nếu chỉ có F&B và 1 quán (loại: phình `Company`, sai sở hữu — khách không thuộc công ty nào) | 20.1 |
| **DEC-131** | Mô phỏng **rời rạc theo sự kiện bên trong Economy Tick**, độ phân giải **giây game** (`SimSecond`); RNG quyết định theo agent là **bộ đếm** (counter-based); mô phỏng **không bao giờ phụ thuộc người quan sát**; không dùng Store Tick 4 Hz | Quét mọi agent mỗi tick (đơn giản hơn nhưng tốn CPU ∝ số agent sống và làm tròn thời gian về phút — hỏng oracle tầng B/T7) | 20.3 |
| **DEC-132** | Một composite `StreetEngine` (M-47) chiếm slot **8–12** của §3.3 với thứ tự pha nội bộ cố định; `StreetPosAdapter` chiếm slot 15 và đẩy `PendingFnbSale` vào `LedgerOutbox`; hai chế độ nguồn cầu `Simulated`/`Override` loại trừ nhau theo company | Tách 5 system rời (đúng bảng §3.3 nhưng phải chia sẻ scheduler liên-system → phức tạp hơn lợi ích ở MVP) | 20.3, 20.4 |
| **DEC-133** | Thực thi đối chiếu DEC-105 **đúng thang 3 tầng của Economist** (Eco-DEC-114: A đồng nhất thức kế toán / B kỳ vọng / C bất đẳng thức; T0–T9) với **hai chế độ nguồn cầu có chủ đích: D (error-diffusion, tất định, cho oracle) và S (Poisson, cho cân bằng/playtest)**; `DayReconciliationService` phân rã Δ theo 18.5.2; `KitchenCapacityCalculator` giữ nguyên + thêm `HourlyKitchenOracle`; micro **không bao giờ tính CM** | Chỉ tầng A (rẻ nhưng không bắt được lệch hành vi hàng đợi) | 20.5 |
| **DEC-134** | Schema sự kiện = `CustomerJourneyEvent` (BA §7.6); ID ổn định (`AgentId/TicketId/IncidentId/StorefrontId`), `seq` theo Street, `schemaVersion`; **hai kênh `public` và `owner`**; client nhận **ý định + lịch**, không nhận vị trí từng tick | Lọc theo client tại Gateway (CPU Gateway ↑, bỏ 2 kênh) — chấp nhận được ≤ 60 CCU | 20.8 |
| **DEC-135** | **WebSocket giữ ở Gateway**; SimHost publish **1 frame/tick/street** qua Redis Pub/Sub (+ key snapshot + Stream đệm cho resume); subprotocol `cp.street.v1+json`; MVP đầu dùng **REST polling `afterSeq`** | gRPC-Web / SSE (SSE đủ cho 1 chiều nhưng không có kênh ngược cho `Resume/Ack`) | 20.9 |
| **DEC-136** | **3 tầng trình diễn** Live / Observe / Timelapse theo `AgentViewMaxTickRate = 0,5 tick/s`; mô phỏng: trần Sim cứng/mềm **128/96 (VS1–VS2) → 256/192 (từ VS3)** (chỉ gộp *người đi qua*, **không bao giờ cắt intent agent** — Eco yêu cầu (7)); trần vẽ desktop **30 → 60 → 60 → 100 chỉ khi đo thật** (mobile: đo, không chặn tới VS5); mọi ngưỡng §20.12 là **cổng CI cứng** | Nới cap sau khi có số đo thật ở VS2.1 | 20.12 |
| **DEC-137** | Đồng hồ trình diễn client **trễ 1 tick** so với server; pause = *view-pause* (online) hoặc *sim-pause* (tập lái) phân biệt rõ; mất đồng bộ → `Resync` | Server phát trước (lookahead) — loại: lệnh người chơi có thể đổi tương lai | 20.10 |
| **DEC-138** | Street/Lot/Storefront/PedestrianFlow = **JSON trong repo + JSON Schema + `layoutHash`**; quán NPC/đối thủ là `Company` thật chạy **cùng engine** (D-12) | Nạp từ DB (khi có công cụ World Layout Tool xuất DB) | 20.11 |
| **DEC-139** | `Incident`: danh mục JSON, điều kiện/tác động là **tập đóng**, mọi hệ quả tiền đi qua intent có sẵn, `enabled=false` nếu thiếu LO Giảng viên duyệt (BR-049) | Kịch bản hóa tự do (loại: không test được, rò determinism) | 20.7 |
| **DEC-140** | Lộ trình **VS1.1..VS4.1** (§20.13); Demo console + form nhập số đơn → chế độ `debug/override`, **không xóa** | Xóa Demo sau VS1.6 (loại: mất oracle thao tác nhanh của Tester) | 20.13 |
| **DEC-141** | **`GameClock{day, minuteOfDay, period}` là nguồn duy nhất của giờ/buổi** (Phụ lục A Brief #09, DEC-115..119): sinh ở `TimeSystem` (slot 1), nằm trong **mọi** `Snapshot`/`Delta`; `period` là hàm thuần của `minuteOfDay` + ranh giới cấu hình; lịch mở cửa/ca là dữ liệu Sim, đổi trạng thái bằng **sự kiện có giây**; `h(hour)` đọc **hằng số theo giờ**, không nội suy trong Sim; client chỉ nội suy *ánh sáng* và **cấm** dùng đồng hồ máy làm giờ game | Gửi trị `daylight` dạng float từ server (loại: đẩy chi tiết trình diễn vào Sim, phá D-06) | 20.4A |
| **DEC-142** | Phân biệt **intent agent** (có hệ quả kinh tế, do Sim sinh, có hành trình đầy đủ) với **khách nền cosmetic** (Eco-DEC-110: chỉ trình diễn, **cấm** chạm Ledger/KPI/MNL): khách nền do **client sinh tất định** từ `(shardSeed, streetId, tick)` + mật độ `ambient` trong `TickSummary`; không có `agentId`, không click được hành trình, không vào event stream/hash | Sim sinh khách nền ở "làn cosmetic" riêng (tốn băng thông + RNG, không thêm giá trị kinh tế) | 20.4, 20.10 |
| **DEC-157** *(đề xuất số — Brief #09 Phụ lục B chiếm DEC-151..156; BA/điều phối xác nhận dải)* | **Avatar chủ quán, camera FPP/TPP, input và va chạm sống 100% ở client (Presentation)**; Sim, Gateway, Infrastructure, Redis, event stream, `StateHash`, `EventLogHash` **không có bề mặt nào** cho avatar/camera (không endpoint, không trường frame, không sự kiện, không khóa lưu) — thực thi DEC-151 | Gửi vị trí avatar để người chơi khác thấy ("presence"): loại ở MVP (DEC-151, băng thông, riêng tư BR-050); nếu cần sau thì là kênh **non-sim `N`** như `LedgerPostingConfirmed`, không vào hash, cần Brief riêng | 20.10A |
| **DEC-158** | **Một scene graph, một `StreetViewReducer`, một `ViewState` tách khỏi state reducer**; 3 chế độ camera (Tổng quan[Phố↔Quán] / TPP / FPP) chỉ khác **pose camera + layer mask + tham số LOD**; chuyển ≤ 0,5 s, không tải lại, giữ `selection`/`followAgentId`/thẻ sự cố (DEC-153) | 3 scene riêng theo chế độ (loại: nhân đôi bộ nhớ, mất lựa chọn, chuyển giật) | 20.10A |
| **DEC-159** | **Tương tác bằng picking giải tích** (tia ↔ hình cầu agent + hộp tương tác tĩnh, ≤ 10 Hz) — cấm `Raycaster` trên mesh/`InstancedMesh`; kết quả đi qua **cùng `InteractionRouter` + `CommandBus`** với Tổng quan; thân lệnh **không mang** thông tin camera; telemetry `camera.changed` (non-sim) | GPU picking / mesh raycast (loại: tốn, phụ thuộc thiết bị) | 20.10A |
| **DEC-160** | **Ngân sách chế độ avatar dùng cổng sẵn có, không nới** (ngoài trời ≤ cổng Camera Phố, trong quán ≤ cổng Camera Quán, kiểm ở **FOV 100°**); LOD **theo khoảng cách tới camera đang dùng** (không theo chế độ); static geometry chia **chunk 10 m**; **controller camera/avatar tự viết** trên Three.js lõi (không `three/addons`, không thư viện vật lý) | Dùng `PointerLockControls`/`OrbitControls`/engine vật lý (loại: không có mobile/joystick/chuyển pose/giữ lựa chọn/va chạm trượt; thêm request CDN + khớp phiên bản) | 20.10A |

### 20.1. Bounded Context & vị trí code (DEC-130)

**Câu hỏi:** `CustomerAgent`/`DemandSystem`/`KitchenQueue` thuộc Company Operations hay context mới? **Quyết định: context mới "Street & Pedestrians", nhưng `KitchenQueue`/`PrepTicket` giữ ở Company Operations.** Lý do, xếp theo sức nặng:

| # | Lý do | Hệ quả thiết kế |
| :--- | :--- | :--- |
| 1 | **Sở hữu.** Khách đi đường không thuộc công ty nào; họ chọn giữa nhiều công ty. Đặt `CustomerAgent` trong aggregate `Company` buộc 1 aggregate chứa/đổi dữ liệu của người ngoài → vi phạm DDD (1 AR = 1 ranh giới nhất quán) và phá DEC-092 ("1 AR không do 2 context cùng sở hữu") | `CustomerAgent` là AR của Street & Pedestrians, tham chiếu `storefrontId`/`orderId` **bằng id** |
| 2 | **Vòng đời & khối lượng.** Agent sống vài phút game, ~50 sự kiện/tick ở giờ cao điểm; `Company` sống cả ván. Nạp `Company` kèm 256 agent làm AR phình và khóa giao dịch không cần thiết | Agent lưu **struct-of-arrays** trong `StreetState` (không phải object graph), truy cập qua `AgentId` |
| 3 | **Trung lập ngành.** Dòng người dùng được cho Retail (§17, `BusinessModel` khác) — không nên nằm trong lõi F&B | `Street` không biết `FnbFormat`; chỉ biết `Storefront` + `IStorefrontServicePort` |
| 4 | **Tách để test.** Street test được với `FakeStorefrontService` (không cần bếp/ledger thật); Company Operations test bếp với `ScriptedTickets` (không cần agent) | 2 bộ test độc lập + 1 bộ tích hợp (§20.5 tầng A/B) |
| 5 | **Đường tách microservice sau này.** Street là ứng viên tách nếu có nhiều phố/đám đông lớn (DEC-109 mốc sau) — nhưng **vẫn trong SimHost** vì ghi sổ cùng tick (§19.3) | Ranh giới port giữ sạch để đổi in-process → network khi cần |

**Cái giá (nói thẳng):** thêm 1 lớp port/map giữa Street ↔ Company Operations và 1 context nữa phải giữ sạch namespace. Chấp nhận vì lợi ích 1–4 ở trên lớn hơn.

**Bảng context mở rộng (bổ sung §19.2, DEC-130):**

| Bounded Context | Aggregate Root | Thành phần chính | Namespace | Ghi chú |
| :--- | :--- | :--- | :--- | :--- |
| **Street & Pedestrians** *(mới)* | `Street`, `CustomerAgent`, `Incident` | `Lot`, `Storefront` (view công khai), `PedestrianFlow`, `NavGraph`, `Persona`, `StreetEvent` (journey events), `IncidentDefinition`, `StreetEventScheduler` | `CapitalPulse.Sim.Domain.Street` (thuần) · `CapitalPulse.Sim.Application.Street` (orchestrator) | `Street` là AR **bất biến sau khi nạp** (layout tĩnh, §20.11); `CustomerAgent`/`Incident` là AR có vòng đời. Không có trường tiền/Ledger (BR-050) |
| **Company Operations** *(giữ)* | `Company` | `KitchenQueue`, `PrepTicket`, `OrderStation` (hàng đợi quầy gọi món), `DiningTable` (`CapacityUnit`), `Order`, `FnbFormatAssignment` | `CapitalPulse.Sim.Domain.Kitchen`, `Domain.Ordering`, `Domain.Fnb` (đã có) | Hàng đợi bếp/quầy là **tài nguyên của quán**; agent chỉ *đứng trong* hàng đợi đó (trạng thái agent trỏ `ticketId`) |
| **Ledger & Accounting** *(giữ)* | `JournalEntry` | — | `Domain.Ledger`, `Application.Ledger` (đã có) | Không đổi |
| **Realtime & Notification** *(giữ, DEC-092)* | `NotificationChannel` | Nay thêm `StreetStreamFanOut` (§20.9) | `CapitalPulse.Gateway.*` (Presentation) | Thuần fan-out, không business rule |

**Sơ đồ phụ thuộc và luồng (chỉ mũi tên được phép):**

```mermaid
flowchart LR
    subgraph SIMHOST["SimHost (modular monolith, 1 shard)"]
        subgraph STREET["Street and Pedestrians (Domain.Street / Application.Street)"]
            DEM["DemandState + Poisson"]
            AG["CustomerAgent FSM"]
            SCH["StreetEventScheduler"]
            INC["IncidentSystem"]
        end
        subgraph OPS["Company Operations (Domain.Kitchen / Ordering)"]
            KQ["KitchenQueue + PrepTicket"]
            OS["OrderStation"]
            SEAT["DiningTable"]
        end
        subgraph LED["Ledger and Accounting"]
            OUT["LedgerOutbox"]
            LS["LedgerSystem.PostFnbSale"]
        end
        PORT["IStorefrontServicePort (Application.Street) - adapter o Application.Operations"]
    end
    STREET -->|"port goi, tra Ticket/Slot"| PORT --> OPS
    STREET -->|"PaymentCompleted thanh PendingFnbSale"| OUT --> LS
    STREET -->|"StreetEvent (frame/tick)"| BUS["Redis Pub/Sub"]
    BUS --> GW["Gateway WebSocket (Presentation)"] --> WEB["Web client Three.js"]
```

**Đặt code theo skill (Domain vs Application):**

| Thành phần | Lớp | Lý do |
| :--- | :--- | :--- |
| `CustomerAgentState` (enum), bảng chuyển trạng thái `AgentTransitions`, `Persona`, `StreetLayout`, `NavGraph`, `PedestrianFlow`, `StreetEventScheduler`, `CounterRng`, `PoissonInt`, `BalkPolicy`, `IncidentDefinition` | **Domain** (`Domain.Street`) | Thuần, zero dependency, không gọi port |
| `KitchenQueue`, `PrepTicket`, `OrderStation` | **Domain** (`Domain.Kitchen`) | Thuần; mở rộng cho `KitchenCapacityCalculator` đã có (oracle) |
| `StreetEngine` (composite ISimSystem), `StreetPosAdapter`, `IncidentSystem`, `IStorefrontServicePort`, `ICustomerChoiceModel`, `IStreetEventSink` | **Application** (`Application.Street`) | Điều phối nhiều Domain object + gọi port; ISimSystem là interface Domain, class Application được implement |
| `StreetLayoutJsonLoader`, `RedisStreetFrameBus`, `PostgresJourneyEventStore`, `StreetEventJsonEncoder` | **Infrastructure** (`CapitalPulse.Infrastructure.*`) | I/O, serializer |
| `StreetHub` (WebSocket), `StreetEndpoints` (REST), `StreetViewClient` (JS) | **Presentation** (`CapitalPulse.Gateway`, `CapitalPulse.Web`) | Chỉ đọc/format/render, gửi command |

**Module mới (đặt mã, đáp REQ-TL-04 / yêu cầu "Tech Lead đặt mã" của BA):** `M-47 StreetEngine` (hiện thực M-09/M-10/M-26 ở mức Street), `M-48 IncidentSystem` (gắn với M-23 EventDirector), `M-49 StreetEventStream` (EventBuffer + projector + snapshot/delta — chính là "EventStream/StreetProjector" của BA), `M-50 StreetStreamGateway` (WebSocket + fan-out, thuộc NW3), `M-51 StreetViewClient` (client Three.js). M-47 phụ thuộc M-08, M-09(khung), M-26; M-49 phụ thuộc M-47; M-50 phụ thuộc M-49, M-35.

### 20.2. `CustomerAgent` — máy trạng thái hành trình (DEC-103)

**Nguyên tắc:** agent là **thực thể mô phỏng hạng nhất**, mỗi bước là sự kiện có nhãn thời gian (DEC-103); agent **không có vị trí liên tục** trong Sim — chỉ ở trên **đồ thị điều hướng** (`NavGraph`, cạnh có độ dài cm), thời gian đi bằng `⌈lengthCm / speedCmPerSec⌉` giây (số nguyên). Chuyển động mượt là việc của client (§20.10).

```mermaid
stateDiagram-v2
    [*] --> Walking : Spawned_and_StoreDecision
    Walking --> Leaving : PassBy_decided_at_spawn
    Walking --> AtDoor : ReachDoor_of_chosen_shop
    AtDoor --> QueuedOrder : JoinedQueue_SeatHeldOrTakeaway
    AtDoor --> QueuedOrder : NoSeat_ConvertTakeaway
    AtDoor --> WaitingSeat : NoSeat_DineIn
    AtDoor --> Walking : BalkedAtDoor_ReSearch_once
    AtDoor --> Leaving : BalkedAtDoor_GiveUp
    WaitingSeat --> QueuedOrder : SeatFree
    WaitingSeat --> Leaving : BalkedInQueue_NoSeat
    QueuedOrder --> Ordering : CashierFree
    QueuedOrder --> Leaving : BalkedInQueue_Patience
    Ordering --> WaitingPrep : OrderPlaced_PrepStarted
    Ordering --> Leaving : BalkedInQueue_Patience_at_counter
    Ordering --> Leaving : BalkedInQueue_OutOfStock
    WaitingPrep --> Paying : Served_AtPickup_formats
    WaitingPrep --> Seated : Served_AfterDwell_formats
    WaitingPrep --> Leaving : AbandonedWaiting_after_PrepStarted
    WaitingPrep --> Leaving : BalkedInQueue_before_PrepStarted_Split
    Seated --> Paying : DwellDone_AfterDwell_formats
    Seated --> Leaving : DwellDone_AtPickup_formats
    Paying --> Seated : PaymentCompleted_Sit_AtPickup_DineIn
    Paying --> Leaving : PaymentCompleted
    Paying --> Leaving : PaymentFailedExit
    Leaving --> [*] : Despawned
```

**Khác bản nháp đầu của Tech Lead (đã đối chiếu `01_economic_model_spec.md` §18.2):** (1) khách quyết định vào quán **một lần lúc sinh** bằng MNL 2.7 mở rộng trên tập quán cùng phố (kể cả lựa chọn "không vào quán nào" `U_0`), rồi **kiểm tra lại tại cửa** bằng `Pr(balk)`; nếu balk, chạy lại MNL loại quán đó **tối đa 1 lần** (0,5 đi tiếp / 0,5 bỏ) — *không* có "quyết định tại từng nút cửa quán"; (2) **thời điểm thanh toán theo định dạng** (18.3.1): gọi-trả-tại-quầy (cà phê, ăn vặt, phở) ⇒ trả ngay khi nhận món (`AtPickup`); lẩu/cơm ⇒ trả **sau bữa** (`AfterDwell`); (3) hết ghế dine-in: chuyển takeaway với xác suất `κ_conv = 0,4`, còn lại chờ ghế **trong đồng hồ kiên nhẫn chung** (18.3.2 điểm 3 → **thay bằng Eco 18.9.2, v0.10.3**: ghế được giữ **trước** hàng gọi món, không còn trạng thái "đã gọi món mà chưa có ghế" — chốt BUG-010); (4) **v0.11.4:** đồng hồ kiên nhẫn chạy `EnterConfirmed → PrepStarted` (Eco 18.9.1), `T_i = 1,5 phút + Exp`, trần 45 phút; Combined = 1 server giữ khách end-to-end (Eco 18.9.3); cạnh `Paying → Seated` cho `AtPickup` dine-in.

**Bảng chuyển trạng thái (nguồn cho test exhaustive "không kẹt", BR-056 / US-099 AC1).** Mã wire của state là `byte` cố định (không đổi số khi thêm state — chỉ thêm cuối):

| Mã | State | Vào bằng trigger | Điều kiện/guard (số nguyên) | Sự kiện phát ra | Đi tới |
| :-: | :--- | :--- | :--- | :--- | :--- |
| 1 | `Walking` | tick spawn / sau `BalkedAtDoor` (tìm lại) | Lúc **spawn**: `ICustomerChoiceModel.Choose` trả `(storefrontId \| none, reasonCode)` (MNL, §20.4); quán đóng ⇒ loại khỏi tập chọn (`StoreClosed`); rút bằng `CounterRng(agent, Choice, 0)` | `Spawned` + `StoreDecision{Enter/PassBy, reasonCode}` cùng giây | `AtDoor` (tới cửa quán đã chọn) / `Leaving` (không chọn quán nào) |
| 2 | `AtDoor` | tới cửa quán *k* | `Pr(balk)` = `BalkPolicy` (Economist 3.3, số nguyên §20.4) với `L_queue` = **số người đang đứng chờ thực** ở quầy; `U < balkBps` ⇒ balk; lần balk đầu: tìm lại 1 lần (0,5/0,5) | `BalkedAtDoor{storefrontId, queueLen, reasonCode}`; qua balk = **`EnterConfirmed`** (khởi động đồng hồ kiên nhẫn, chọn kênh, dine-in **giữ ghế ngay**): `JoinedQueue` (có ghế/mang đi), hoặc `WaitingSeat` (hết ghế); nếu tìm lại thành công: `StoreDecision` mới (quán khác) | `QueuedOrder` / `WaitingSeat` / `Walking` (quán khác) / `Leaving` |
| 3 | `QueuedOrder` | `JoinedQueue` (sau khi có ghế dine-in, hoặc khách mang đi) | hàng `OrderStation` FIFO; **đồng hồ kiên nhẫn** `T_i = T_min + Exp(mean = m_seg·T_pat − T_min)`, `T_min = 90 s`, trần 45 phút (Eco **18.9.1**, v0.10.3) chạy từ `EnterConfirmed` (đã qua balk tại cửa) **xuyên suốt** chờ ghế → hàng → quầy và **dừng ở `PrepStarted`** | `JoinedQueue{storefrontId, stationId=0 (chưa gán), queueLenAfter}`; `BalkedInQueue{reason=WaitedTooLong}` khi hết kiên nhẫn | `Ordering` khi có server rảnh & đầu hàng / `Leaving` |
| 4 | `Ordering` | server rảnh (`CashierFree` — không có sự kiện riêng) | `t_ord = 0,275 phút ≈ 17 s` (Eco 18.3.3); kênh `Takeaway` w.p. `τ_f` (lẩu 0,05, cà phê 0,30, ăn vặt 0,70, cơm 0,35, phở 0,25) **chọn ở cửa**; **Combined (VS1, `StationLayout` trong `FnbFormatProfile`)**: 1 server giữ khách end-to-end từ lúc gọi món tới lúc thu tiền xong (`t_prep = t_ord + t_make + t_pay = 2,5 phút`, Eco 18.9.3); **Split**: quầy chỉ giữ `t_ord`; hết kiên nhẫn **khi đang ở quầy** ⇒ đơn gọi dở bị hủy, **không tiền, không bút toán** (Eco 18.9.1) | `OrderPlaced{storefrontId, ticketId, channel, itemCode, stationId}` + `PrepStarted` **cùng giây** (= nhận khách + `t_ord`; giá ở kênh owner, khóa tại tick — BR-055); hoặc `BalkedInQueue{WaitedTooLong / OutOfStock}` (thay thế w.p. `σ_sub = 0,5`, 18.4 INC-02) | `WaitingPrep` / `Leaving` |
| 5 | `WaitingSeat` | dine-in tới cửa mà **hết ghế** (ghế được **giữ chỗ TRƯỚC khi vào hàng gọi món**, Eco 18.9.2 — không còn "đã gọi mà chưa có ghế") | hàng FIFO chờ ghế **nằm trong đồng hồ kiên nhẫn chung**; trước khi vào `WaitingSeat`: w.p. `κ_conv = 0,4` đổi `Takeaway` và vào thẳng hàng (trigger `ConvertTakeaway`, không có sự kiện riêng — thấy qua `OrderPlaced.channel`) | `WaitingSeat{storefrontId}` (mã 19, v0.11.4); `BalkedInQueue{reason=NoSeat}` khi hết kiên nhẫn | `QueuedOrder` (có ghế, trigger `SeatFree`, phát `JoinedQueue`) / `Leaving` |
| 6 | `WaitingPrep` | `OrderPlaced` (Combined: = `PrepStarted`, cùng giây; **Split (v0.11.5): vé vào `KitchenQueue`, `PrepStarted` = `DequeueNext` có thể đến SAU — đồng hồ kiên nhẫn VẪN CHẠY tới `PrepStarted`; hết hạn lúc này = `BalkedInQueue{WaitedTooLong}`, rút vé, không bút toán)** | **đồng hồ kiên nhẫn dừng tại `PrepStarted`** (Eco 18.9.1); bỏ về chỉ khi món xong muộn hơn `t_enter + T_i + t_make` ⇒ tổn thất L1 qua `PostFnbLoss` (Eco 18.3.7; **chưa có primitive — xem ghi chú dưới bảng**; với bếp giả độ trễ cố định nhánh này không thể xảy ra vì `PrepStarted ≤ t_enter + T_i`) | `PrepStarted`, `PrepCompleted`, `Served`; hoặc `AbandonedWaiting{WaitedTooLong}` | `Paying` (AtPickup) / `Seated` (AfterDwell, DineIn) / `Leaving` |
| 7 | `Seated` | `Served` (AfterDwell, DineIn) **hoặc** `PaymentCompleted` (AtPickup, DineIn — cạnh `Paying → Seated`, **bổ sung v0.11.4**, sửa SPEC GAP VS1.3) | `dwellSec` ~ `FnbFormatProfile.AvgDwellMinutes` ± jitter, **kẹp ≤ 150 phút** (Eco 18.9.2, giữ `T_max = 240'`); ghế đã giữ từ cửa | `Seated{storefrontId, seatId}` | `Paying` (AfterDwell) / `Leaving` (AtPickup, hết dwell ⇒ `LeftStore`) |
| 8 | `Paying` | `Served` (AtPickup) hoặc hết dwell (AfterDwell) | phương thức `m ∈ {Cash 45%, QR 44%, Card 11%}` (18.3.4); `t_pay = 0,275 × m_m` phút (`m_cash=1,20, m_QR=0,80, m_card=1,00`, chuẩn hóa ÷1,002); `p_fail,m` (QR 1,5%, thẻ 1,0%) hoặc mất mạng (INC-03): 55% đổi tiền mặt / 37% thử lại / 8% bỏ | `PaymentStarted`, `PaymentCompleted{method}` → `PendingFnbSale`; `PaymentFailedExit` | `Leaving` |
| 9 | `Leaving` | mọi đường ra | đi tới nút thoát | `LeftStore` (khi `Completed`) | `Despawned` |
| 10 | `Retired` (terminal) | tới nút thoát | — | `Despawned{outcome}` | — |

`outcome` (đúng 1 giá trị, BR-056): `Completed`, `PassedBy`, `BalkedAtDoor`, `BalkedInQueue`, `AbandonedWaiting`, `PaymentFailedExit` — khớp Data Dictionary §7.6.

**Bất biến FSM (có test):** (1) mỗi agent kết thúc ở **đúng 1** `Despawned`; (2) `#Spawned = #Despawned + #active` tại mọi tick (conservation); (3) thời gian sự kiện của 1 agent không giảm; (4) không state nào là "bẫy": từ mọi state tồn tại đường tới `Retired` trong `T_max = 3 × patienceSec + dwellSec + travel` (BR-056, hệ số 3 `[CHỜ ECONOMIST]`); (5) mỗi `OrderPlaced` có đúng 1 sự kiện kết thúc đơn ∈ {`PaymentCompleted`, `AbandonedWaiting`, `PaymentFailedExit`, **`BalkedInQueue` (v0.11.5: vé còn chờ bếp ở bố cục Split)**}; (6) **bảo toàn ý định (Eco-DEC-110/T0):** `Σ intent agent trong ngày = I_street,day × d × s × ω` (D: sai < 1 khách/ngày).

> **Đơn giản hóa MVP có chủ ý, hạn chế đến VS1.7:** Economist 18.3.2(4)/18.3.7 đã định nghĩa tổn thất **L1** (bỏ sau `PrepStarted` ⇒ `SpoilageExpense 6323` / `InventoryRaw 1561`, + bao bì 6322/1562) và L2–L5 chỉ dùng `AccountCode` **đã có trong spec §6.1** (`PayrollExpenseVariable 6423`, `AccruedPayroll 3341`, `MaintenanceExpense 6429`…). Nhưng **code** `AccountCode.cs` mới có 5111/5112/5113/5211/6321/6322/6323/6412/6413/6414/1111/1121/1311/1561/1562 và `LedgerSystem` mới có `PostFnbSale` — **chưa có** `PostFnbLoss`/`PostOperatingExpense` và các enum 3341/6423/6429/3311 (3311 = phải trả NCC, BA kiểm code thêm). Cho tới VS1.7: nhánh "bỏ sau `PrepStarted`" **bị tắt** (kiên nhẫn chỉ áp tới trước `PrepStarted`, sau đó khách chờ tới `Served`). VS1.7 thêm 2 primitive + enum rồi bật nhánh (Economist yêu cầu #3, 18.6). Không đổi `PostFnbSale`.

**Dữ liệu agent (struct-of-arrays trong `StreetState`, không object graph):**

| Trường | Kiểu | Ghi chú |
| :--- | :--- | :--- |
| `AgentId` | `uint` | Bộ đếm tăng đơn điệu của shard, **không tái dùng**, lưu trong snapshot (§3.4.4). Là khóa ổn định cho client (follow camera, US-101) |
| `Mode` | `byte` | `Pedestrian`, `Batch`, `Rider`, `RemoteOrder` (khớp BA §7.6); `Rider/RemoteOrder` dành cho Delivery (S-sau) |
| `State`, `Outcome` | `byte` | Bảng trên |
| `PersonaType`, `PaymentPref` | `byte` | Từ `PedestrianFlow.personaMix` |
| `BudgetMinor` | `long` | **Tham số mô phỏng** (ngưỡng giá chấp nhận), không phải tiền thật (BA §7.6) |
| `PatienceSec`, `WalkSpeedCmPerSec`, `TOrderSec`, `TPaySec`, `DwellSec` | `int` | Rút từ `CounterRng` lúc spawn, giới hạn trong khoảng cấu hình |
| `StorefrontId`, `TicketId` | `int`/`uint` | `-1` nếu chưa có. Mã đơn = `{storefrontId}-{dayIndex}-{AgentId}` (Eco 18.3.5: `customerSeq` = `AgentId`, **không có bộ đếm `orderSeq` riêng**; mỗi agent tối đa 1 đơn) |
| `AtNode`, `ToNode`, `EdgeStartSec` | `int` | Vị trí trên `NavGraph` + thời điểm bắt đầu đi cạnh hiện tại |
| `AppearanceSeed` | `uint` | = `CounterRng(agent, Appearance)`; client chọn mô hình/màu **tất định từ seed**, server không gửi mesh |
| `SpawnSec`, `DespawnSec` | `int` | |
| `Flags` | `ushort` | bit0 = `SeatReserved`, bit1 = `PriceLocked`, bit2 = `FromBatchEnter`. **Không** có cờ "đang được theo dõi" — theo dõi là việc thuần của client, không vào state (DEC-104) |

Kích thước ≈ 96 byte/agent ⇒ 256 agent ≈ 24 KB — trong ngân sách RAM §8.2 (1,5–3 KB/khách).

**RNG theo bộ đếm (counter-based) cho quyết định theo agent (DEC-131).** §3.4.1 dùng stream trạng thái (`xoshiro256**`) — đúng cho *số khách đến* (`RngStream.CustomerArrival`). Với quyết định *của từng agent* (persona, enter?, balk?, kiên nhẫn, jitter), dùng hàm băm không trạng thái:

```csharp
// CapitalPulse.Sim/Domain/Street/CounterRng.cs  (thiet ke; chua code)
// Khong co state chia se => thu tu xu ly 2 agent cung giay KHONG lam lech so cua nhau,
// va them 1 lan rut o diem A khong dich chuyen cac lan rut o diem B (cung ly do tach stream §3.4.1, manh hon).
public static class CounterRng
{
    public static ulong Hash(ulong worldSeed, StreetRngKind kind, uint agentId, uint counter)
        => SplitMix64.Mix(SplitMix64.Mix(SplitMix64.Mix(worldSeed ^ (ulong)kind) + agentId) + counter);

    public static uint NextUInt(ulong worldSeed, StreetRngKind kind, uint agentId, uint counter, uint exclusiveMax)
        => (uint)(((Hash(worldSeed, kind, agentId, counter) >> 32) * exclusiveMax) >> 32); // multiply-shift, khong chia, khong float
}
public enum StreetRngKind : byte { Persona = 0, Appearance = 1, Choice = 2, Balk = 3, Patience = 4, Jitter = 5, Payment = 6, Incident = 7 }
```

Một `RngStream` mới có trạng thái được **thêm cuối** enum §3.4.1 (`StreetSpawn = 12`; `Count` 12→13; sự cố dùng hàm băm không trạng thái, §20.7). Thêm cuối **không đổi** seed các stream cũ vì `SplitMix64.Derive(worldSeed, i)` phụ thuộc chỉ số `i` — golden-master cũ không vỡ (có test `ExistingStreamsUnchangedAfterAddingStreams`).

### 20.3. Thời gian trong Sim: rời rạc theo sự kiện bên trong tick, độ phân giải giây game (DEC-131/132)

**Vấn đề cần giải.** 1 tick = 1 phút game, nhưng: đi hết phố ~2,4 phút game; gọi món 40 giây; pha cà phê 150 giây. Nếu làm tròn mọi thứ về phút thì (a) sai lệch hệ thống (pha 2,5 phút bị tròn 3 phút ⇒ công suất bếp giảm 17% so với oracle §17.6.2 `t_prep=2,5`) → **hỏng đối chiếu DEC-105**; (b) không có thông tin giây để client nội suy.

**Quyết định (DEC-131): giữ nhịp Economy Tick, nhưng *bên trong* mỗi tick chạy một bộ lập lịch sự kiện rời rạc (discrete-event) ở độ phân giải giây game.**

| Khái niệm | Định nghĩa |
| :--- | :--- |
| `SimSecond` | `int`: `60 × tick + giây trong phút` (259.200 tick × 60 = 15,5 triệu — vừa `int`). Tick *T* xử lý các giây `[60T, 60T+59]`; `TickOfDay = T % 1440` giữ nguyên nên tra `h(hour)` không đổi |
| Khóa sắp xếp sự kiện | `(SimSecond, Phase, Seq)`: `Phase` 0 = **giải phóng** tài nguyên (bếp xong, quầy rảnh, bàn trống), 1 = **đến** (tới nút/cửa), 2 = **quyết định**; `Seq` = bộ đếm tăng cấp lúc đặt lịch. Giải phóng chạy trước nhận ở cùng giây ⇒ không có race tự nhiên |
| `StreetEventScheduler` | Min-heap mảng, so sánh khóa trên; **không** `Dictionary` để duyệt; snapshot ghi heap theo thứ tự khóa. Độ phức tạp `O(log N)`/sự kiện, N ≤ ~1k |
| Phạm vi ảnh hưởng | Chỉ nội bộ Street + `KitchenQueue`/`OrderStation`. Phần còn lại của §3.3 vẫn tick-nguyên |

**Trình tự một tick của composite `StreetEngine` (M-47) — pha nội bộ cố định, đặt vào slot 8–12 (DEC-132):**

| Pha | Tương ứng slot §3.3 | Việc làm |
| :-: | :--- | :--- |
| P0 | — | Xóa `EventBuffer` của tick trước (kernel gọi); nạp `DemandState.LambdaMilli` do `DemandSystem` (slot 6, mỗi 15 tick) đã đặt |
| P1 | 8 `CustomerSpawnSystem` | `n` = chế độ S: `PoissonInt(Λ)` từ `RngStream.StreetSpawn`; chế độ D: error-diffusion (§20.4); với mỗi khách: cấp `AgentId`, rút persona/tốc độ bằng `CounterRng`, chọn nút spawn, `NavGraph.Route(spawn→quán đầu)`, phát `Spawned`, đặt lịch `ReachNode`. Nếu số agent sống ≥ **ngưỡng mềm 192** ⇒ **chế độ Batch** (§20.4) |
| P2 | 9 `CustomerAgentSystem` + 10 `PathfindingSystem` + 11 `QueueServiceSystem` + 12 `OrderSystem` (phần nhận đơn) | Vòng lặp `while (heap.PeekSec < 60(T+1))`: pop sự kiện, gọi hàm chuyển trạng thái **thuần** `AgentTransitions.Apply(...)`; hàm này có thể (i) đặt lịch sự kiện mới, (ii) gọi `IStorefrontServicePort` (nhận hàng đợi/bếp), (iii) phát `StreetEvent`. `KitchenQueue.TryStartNext(nowSec)` được gọi khi có ticket mới hoặc có slot giải phóng — **ngay trong giây đó** |
| P3 | 15 `PosSystem` (adapter `StreetPosAdapter`) | Mọi `PaymentCompleted` của tick → `PendingFnbSale` → `LedgerOutbox` (§20.6) |
| P4 | 28 (đầu vào của `ReadModelProjectionSystem`) | Dựng `TickSummary`, chốt `StreetEventLogHash(T)` (FNV-1a nối chuỗi), đóng `EventBuffer` |

**Vì sao 1 composite thay vì 5 system rời (DEC-132, phương án B nêu ở §20.0):** 4 system của §3.3 (8–12) cùng *tiêu thụ và sinh* một tập sự kiện có thứ tự giây; tách rời buộc chia sẻ scheduler qua trạng thái ngoài và định nghĩa lại thứ tự giây giữa các system — dễ sai tinh vi. Composite **không đổi thứ tự 28 system**: nó nằm đúng chỗ các system đó nằm, thứ tự pha nội bộ (P1→P2) tái hiện đúng "spawn → agent → path → queue → order" của §3.3. Điều kiện giữ: tài liệu này ghi rõ composite = slot 8–12; golden-master chỉ ghi **một** vị trí.

**Không phụ thuộc người quan sát (bất biến `INV-STREET-OBS`):** không có nhánh `if (hasObserver)` trong Domain/Application. Tầng serialize sự kiện sang JSON (Infrastructure) *được phép* lười (chỉ encode khi có subscriber — §20.12), vì nó là hàm thuần của `EventBuffer` và không ghi ngược vào state. Test: chạy 1 ngày game với 0 và với 5 subscriber giả ⇒ `StateHash` và `StreetEventLogHash` từng tick giống nhau.

**Thay đổi code nền cần thiết (VS1.1, mô tả để Tester biết rủi ro hồi quy):** `WorldState` (hiện chỉ có `Tick`, `Calendar`) thêm `RngStreams Rng`, `uint NextAgentId/NextTicketId/NextIncidentId`, `ulong NextEventSeq`, tham chiếu `StreetState` (SoA); `TickContext` giữ nguyên (3 trường) — dữ liệu sự kiện đi qua `StreetState.Events` thay vì nhét vào ctx; `SimulationKernel.AdvanceTick()` **giữ chữ ký** (không phá 166 test hiện có), thêm thuộc tính `LastTickEvents` và (VS1.1) tính `StateHash` FNV-1a theo §3.2. Mọi thay đổi này là additive.

**[v0.11.2 — thay thế câu "dữ liệu sự kiện đi qua `StreetState.Events`" ở trên; BUG-007]** Sự kiện của tick là **đầu ra của Kernel, không phải dữ liệu state**: mỗi `SimulationKernel` sở hữu 1 `EventBuffer` riêng; Kernel chỉ cài nó vào `WorldState.Events` trong lúc pipeline chạy rồi gỡ (state trả ra luôn `Events == null`) ⇒ fork/snapshot/what-if không chia sẻ sự kiện. **Phần của state vào `StateHash`** (khi VS1.3 thêm `StreetState`): mọi dữ liệu là "sự thật Sim" không suy lại được — cột agent SoA, heap `StreetEventScheduler` (`SnapshotSorted` + `NextSeq`), bộ đếm id, bộ tích D-mode, RNG — theo thứ tự cố định, bump `SchemaTag` khi đổi; **không** vào `StateHash`: buffer sự kiện của tick (đã vào `EventLogHash`), cache trình diễn/read-model, mọi thứ ở client.

**[v0.11.2] Mã mẫu §3.2/§3.4.1 là bản lược giản:** thực tế `AdvanceTick()` trả `WorldState` và `TimeSystem` chốt `state.Tick` (có test kiến trúc); `RngStreams` dùng `[InlineArray]` (không `unsafe fixed`) với `Count = 13` (`StreetSpawn = 12`).


### 20.4. `DemandSystem` — sinh khách (số nguyên, không float; theo Economist §18.1–18.2)

**Phân vai.** `DemandSystem` (slot 6) chỉ tính **tỷ lệ** (đọc `h(hour)` theo từng giờ — §20.4A); bước **P1** của composite mới **sinh** khách nguyên. Tech Lead cố định **dạng số nguyên** và **cổng**; giá trị tham số thuộc Economist (`01` §18, đã có).

**Chuỗi quy đổi (Eco 18.1) ở dạng số nguyên — mỗi bước làm tròn độc lập `HalfAwayFromZero` (DEC-090):**

```
I_street,day  = T_day * phi_street          // intent/ngay cua 1 pho; tu Region (15.4): Khu DH = 800   -- nap tu config/Region, KHONG tinh trong tick
lambda_hour_milli = MulDiv(I_street,day*1000, hourPpm[hour], 1_000_000) -> * dayFactorBps/10_000 -> * seasonBps/10_000 -> * weatherWalkBps/10_000 -> * incidentMultBps/10_000
Lambda_tick_milli = lambda_hour_milli / 60                       // milli-intent/tick
Lambda_walk_milli = MulDiv(Lambda_tick_milli, sWalkBps, 10_000)  // sWalkBps = 7_292 (=(52+18)/(52+18+26), Eco 18.1.2; bo kenh truc tiep 4%)
Lambda_app_milli  = Lambda_tick_milli - Lambda_walk_milli        // phan App (s_del = 0,271): sinh don RemoteOrder, KHONG co than the tren pho (VS4.1)
F_ped_milli       = MulDiv(Lambda_walk_milli, 10_000, iotaBps)   // nguoi di duong tong (iotaBps = 3_000)
Cosmetic_milli    = MulDiv(F_ped_milli, nuVisBps, 10_000) - Lambda_walk_milli   // khach nen (§20.4 muc "cosmetic")
```

**Ví dụ có số (đối chiếu từng con số với Eco 18.1.2: Khu ĐH, thứ Tư, 16:00, nắng, φ=4/9):** `I=800`; `hourPpm[16]=95.000`; `dayFactor=9.800 bps`; ⇒ `800.000 × 95.000/10⁶ = 76.000` milli/giờ ⇒ `×0,98 = 74.480` ⇒ `/60 =` **`Lambda_tick_milli = 1.241`** (Eco: 1,241 ✔) ⇒ `MulDiv(1.241, 7.292, 10.000) =` **`Lambda_walk_milli = 905`** (Eco: 0,905 ✔) ⇒ `F_ped = 905×10.000/3.000 = 3.017` milli (≈ 3,0 người/phút; 181/giờ) ⇒ khách nền `ν_vis=1,0`: `3.017 − 905 = 2.112` milli/tick (≈ 2,1 người/phút). Test: bảng `(hour, dayFactor, weather, incident) → Λ` đối chiếu từng ô tính tay; tổng ngày `Σ_h h = 1.000.000 ppm` đúng tuyệt đối (không nội suy, §20.4A).

**Hai chế độ sinh khách có chủ đích (Eco 18.1.2 + yêu cầu gửi Tech Lead (1); chọn bằng cờ cấu hình `DemandMode`, ghi vào `rulesetVersion`):**

| Chế độ | Cách sinh `n` intent ở tick | Dùng cho |
| :--- | :--- | :--- |
| **D — tất định (error-diffusion + quota)** | Bộ tích `A += Lambda_walk_milli`; `n = A / 1000`; `A -= n × 1000` (`A` lưu trong `WorldState`). Kênh/phương thức/phân khúc gán bằng **quota** (largest-remainder, `QuotaAllocator`, không RNG) | **Oracle test T0–T5, T7** (sai khác kỳ vọng < 1 khách/ngày) |
| **S — ngẫu nhiên** | `n = PoissonInt(Lambda_walk_milli)` từ `RngStream.StreetSpawn`; thuộc tính từng agent rút bằng `CounterRng` | Cân bằng, playtest, chơi thật |

**`PoissonInt` không float:** Knuth cần `e^-λ`; `Math.Exp` (double) **không** dùng trong Core (có thể khác nhau giữa CPU/runtime). Dùng bảng `ExpNegQ32[m] = round(e^(-m/1000) × 2^32)`, `m = 0..4000`, **sinh offline bằng số hữu tỉ/BigInteger, commit vào repo kèm test ≤ 1 ULP**; `λ > 4` tách thành tổng các Poisson ≤ 4. Vòng lặp `p = 2^32; k = 0; do { k++; p = (p × U32) >> 32 } while (p > L); return k − 1`. Test: 100.000 mẫu `λ=0,905` ⇒ trung bình ∈ [0,895; 0,915]; cùng seed ⇒ cùng chuỗi; 2 process ⇒ cùng hash.

**Mẫu phân phối khác — cũng bằng bảng số nguyên sinh offline (không `Math.Log/Exp`):** kiên nhẫn `T_i ~ Exp` (3.3), thời gian phục vụ `Gamma` (Eco 18.3.3: chế độ oracle `CV_s=1` ⇒ mũ, chế độ chơi `CV_s=0,5` ⇒ **Erlang-4** = tổng 4 mũ trung bình ¼ — đúng `CV=0,5`), `PERT` của sự cố (§20.7): bảng quantile `ExpQuantileQ16[1024]`, `PertQuantile[…]`; mẫu = `quantile[U >> 22]` nhân tham số bằng `MulDiv`. Test: trung bình/độ lệch chuẩn mẫu 1e6 trong ±0,5% lý thuyết. **[v0.11.2 — trạng thái code VS1.1]** đã có `ExpNegQ32` (4.001), `ExpQ32` (16.385), `ExpQuantileQ16` (1.024 bucket; giá trị bucket = trung bình có điều kiện ⇒ kỳ vọng chính xác, sd bảng = 0,9995 lý thuyết); **bảng `PertQuantile` CHƯA có** — cần `(min, mode, max)` từng sự cố (Economist, §18.4/§20.7) trước VS1.5.

**Quyết định vào quán — `ICustomerChoiceModel` (Eco-DEC-111, MNL 2.7 mở rộng), một lần lúc spawn:**

```csharp
// CapitalPulse.Sim/Application/Street/ICustomerChoiceModel.cs (thiet ke)
public interface ICustomerChoiceModel
{
    /// <summary>Thuan ham doc state. Tra quan duoc chon (hoac none) + ly do chi phoi cho reasonCode (US-099 AC2).
    /// `rng` = CounterRng(agent, Choice, counter) -- khong co state chia se.</summary>
    ChoiceResult Choose(in ChoiceContext ctx, in CounterRngHandle rng);
    ChoiceResult ReSearch(in ChoiceContext ctx, ushort excludedStorefrontId, in CounterRngHandle rng); // sau balk, toi da 1 lan
}
public readonly record struct ChoiceResult(ushort StorefrontId /*0 = none*/, DecisionReason Dominant);
// DecisionReason: PriceTooHigh | QueueTooLong | OutOfStock | NotInterested | CompetitorPreferred | StoreClosed
```

* **MNL cần `exp` — không float:** `FixedMath.ExpQ32(xQ16)` = bảng 16.385 điểm bước 1/1024 trên `x ∈ [−8, +8]` + nội suy tuyến tính **số nguyên**, sai số tương đối ≤ 1e-6, sinh offline, commit + test đối chiếu BigInteger. Xác suất `Pr(j|C_i)` tính ở Q32, đổi `bps` bằng `MulDiv`. `Fit_f(hr) = clamp(ln(h_f/h), −3, +2)` là **bảng `FitMilli[format][24]` sinh offline** từ công thức 18.2(c) (kiểm bằng test sinh lại ⇒ trùng) — không gọi `Math.Log` trong tick.
* **Chế độ trung tính (Eco 18.2, test T2):** `Fit=0, Rep=Rep_ref, β_S=0, Ŵ=E[W]` ⇒ MNL thoái hóa về 2.7 ⇒ `23,7/18,8/45,4/12,1 %` (D: ±1 khách/ngày/quán).
* **Bản tạm cho lát cắt VS1.3–VS1.6 (`FixedChoiceModel`, `[GIA DINH]`):** xác suất vào quán cấu hình theo quán (ví dụ 2.370 bps) nếu `giá niêm yết ≤ BudgetMinor`, ngược lại 0 với `Dominant=PriceTooHigh`. Đủ cho "đổi giá ⇒ dòng khách đổi" nhìn thấy được; `EconomistMnlChoiceModel` thay vào ở VS1.7 **không sửa FSM**.

**Balk (`BalkPolicy`) — Eco 3.3/18.3.2(1) sang số nguyên:** gốc `Pr(balk) = clamp(θ × max(0,(L_queue − L_tol)/L_tol), 0, 1)` với `θ` kiểu `double`. Số nguyên: `balkBps = clamp(IntMath.MulDiv(thetaBalkBps, max(0, Lq − Ltol), Ltol, HalfAwayFromZero), 0, 10_000)`, `thetaBalkBps = θ × 10.000` (θ=0,20 ⇒ 2.000). **Test oracle:** `Lq=7, Ltol=4, θ=0,20 ⇒ 15%` ⇒ `MulDiv(2000,3,4) = 1.500 bps` ✔ (và ví dụ 18.1.3: `0,30×0,237×0,85 = 6,0%`). **Đặt tên biến tách bạch** (cảnh báo Eco 17.6.4): `thetaBalkBps` ≠ `kitchenContentionBps` (`θ_{f,ch}`). Đáng chú ý: Eco 3.3 ghi `θ_balk, L_tol` ở **mục 3.3** (không phải 3.4), `μ_pay` là **phí MDR bp** chứ không phải tốc độ phục vụ (Eco 18.0 C-56) — code/XML doc dùng đúng tham chiếu này.

**Khách nền cosmetic = chỉ trình diễn, do client sinh (DEC-142, Eco-DEC-110, kiểm T1):** Economist cấm khách nền chạm Ledger/KPI/MNL. Tech Lead đi thêm một bước: khách nền **không nằm trong Sim và không có sự kiện**. Server chỉ đưa `ambientMilli = Cosmetic_milli` (đã tính theo công thức trên, nhân `nuVisBps`) vào `TickSummary`; client sinh người đi đường nền bằng PRNG tất định `(shardSeed, streetId, tick)` nên mọi client thấy cùng một đám đông, **không tốn băng thông/RNG/hash**. Chúng **không có `agentId`**, không click được (tooltip "Người đi đường — không có ý định mua" để không phá US-101), bị chặn bởi `MaxRenderedAgents` **trước** intent agent (ưu tiên hiển thị của BA BR-051(e): khách trong quán > khách theo dõi > khách liên quan sự cố > còn lại). Test T1: đổi `ν_vis ∈ [1;3]` ⇒ `StateHash`, `EventLogHash`, `Ledger` **bất biến** (vì Sim không biết `ν_vis`; nó chỉ là tham số của `TickSummary.ambientMilli`).

**Hai chế độ nguồn `PendingFnbSale` (DEC-132), loại trừ nhau theo company, đổi bằng command cấu hình (không đổi giữa ngày):**

| Chế độ | Nguồn `PendingFnbSale` | Dùng khi |
| :--- | :--- | :--- |
| `Simulated` *(mặc định cho Street)* | `StreetPosAdapter` (agent trả tiền) | Chơi thật, Street Live |
| `Override` | `FnbOrderSystem` + `FnbOrderQueue` **hiện có** (người dùng gõ số đơn/tỷ trọng kênh — Demo/`days/advance`) | Tester/Economist cần số nhanh, tái lập 4 kịch bản đã kiểm toán, đối chiếu oracle |

Hai nguồn **không bao giờ cùng bật** cho 1 `(companyId, dayIndex)`: bật cả hai ⇒ guard `DemandSourceMode` chặn `LedgerOutbox.Enqueue` từ nguồn thứ hai + phát lỗi cấu hình (tránh tính đôi doanh thu). `FnbOrderSystem` **không đổi** (không phá 166 test).

**Hạ chất lượng có kiểm soát khi vượt ngưỡng mềm (BA BR-051(d) "batch agent"; Eco yêu cầu (7): trần chỉ cắt khách nền, **không bao giờ cắt intent agent**):** vì quyết định vào quán đã rút **lúc spawn**, intent agent chọn "không vào quán nào" (`PassBy`) **không còn hệ quả kinh tế nào sau đó** ngoài việc được đếm. Khi `active ≥ SoftCap (192)`: intent `PassBy` mới **không** thành agent đầy đủ mà gộp vào sự kiện `PassedBy{count, reasonCode}` (`Mode=Batch`); intent chọn quán (`Enter`) **luôn** thành agent đầy đủ. Không agent/khách bị xóa; `T0` (bảo toàn ý định) giữ nguyên — kiểm bằng test: chạy kịch bản stress với `SoftCap=192` và `SoftCap=∞`, `StateHash` **kinh tế** (Ledger, KPI) **giống hệt**, chỉ khác số agent hiển thị. Trần cứng 256 **không có nhánh từ chối khách**: trình kiểm tra cấu hình (§20.11) chặn layout/tham số mà ước lượng Little (`Σ λ_i·W_i`, ghế + hàng đợi) > 0,8 × 256; nếu runtime vẫn chạm trần ⇒ **assert + cảnh báo vận hành**, không âm thầm cắt (sẽ phá T0).

### 20.4A. Đồng hồ ngày–đêm `GameClock`, buổi, lịch mở cửa & ca nhân viên (Phụ lục A Brief #09, DEC-115..119 → DEC-141)

Yêu cầu chủ dự án: *"Thời gian trôi qua trong game phải đúng hiệu ứng theo các buổi sáng trưa chiều tối"*. Brief #09 Phụ lục A (DEC-115..119) đặt: đồng hồ ngày–đêm **có hệ quả mô phỏng** (không chỉ đổi màu trời), **giờ của Sim Core là nguồn duy nhất**, client nhận `GameClock{day, minuteOfDay, period}` trong snapshot/delta, **không tự suy ra bằng đồng hồ máy**. Thiết kế bên dưới là **DEC-141**.

**1. `GameClock` và `DayPeriod` — hàm thuần của tick (Domain.Time, mở rộng `GameCalendar`/`GameTimestamp` đã có):**

```csharp
// CapitalPulse.Sim/Domain/Time/GameClock.cs  (thiet ke; GameCalendar.At(tick) da co TickOfDay + DayIndex)
public enum DayPeriod : byte { Morning = 0, Noon = 1, Afternoon = 2, Evening = 3 }     // Sang, Trua, Chieu, Toi (ma wire co dinh)

public readonly record struct GameClock(int Day, int MinuteOfDay, DayPeriod Period)   // Day = DayIndex(tick), MinuteOfDay = TickOfDay(tick) in [0,1439]
{
    public static GameClock At(long tick, DayPeriodPolicy policy)
        => new((int)GameCalendar.DayIndex(tick), GameCalendar.TickOfDay(tick), policy.Of(GameCalendar.TickOfDay(tick)));
}

/// <summary>Ranh gioi buoi = THAM SO CAU HINH (Brief #09 DEC-115 "Economist chot cuoi"), khong hard-code.
/// Mac dinh theo Brief: Sang 05:00-10:59, Trua 11:00-13:59, Chieu 14:00-17:59, Toi 18:00-04:59 (qua nua dem).</summary>
public sealed class DayPeriodPolicy
{
    // startMinute tang dan, vd [300, 660, 840, 1080] ung Morning/Noon/Afternoon/Evening. Evening keo dai qua 24:00 toi startMinute[0]-1.
    public DayPeriod Of(int minuteOfDay)   // period cua phut cuoi cung co start <= minute; neu minute < start[0] => Evening (wrap qua nua dem)
}
```

* `TimeSystem` (slot 1, đã có) thêm `state.Clock = GameClock.At(ctx.Tick, policy)`; mọi system sau chỉ **đọc** `state.Clock`, không tự tính giờ (đúng luật slot 1, §3.3). `DayPeriodPolicy` nạp từ `config/clock/day_periods.json` (mục `startMinutes[4]` + `transitionHalfWindowMinutes` cho Designer, xem mục 5; **v0.11.2: chỉ `startMinutes[4]` đi vào Sim Core và `rulesetVersion`; `transitionHalfWindowMinutes` là tham số trình diễn của client, loader Infrastructure đọc nhưng KHÔNG đưa vào Sim/hash**; `DayPeriodPolicy` ép V-18-6: tăng ngặt, mỗi mốc lệch ≤ ±60 phút so với 05/11/14/18h) và **vào `rulesetVersion`** — đổi ranh giới buổi = đổi golden (cùng quy ước §3.5.3).
* **Test (Domain, VS1.1):** quét đủ 1.440 phút: đúng buổi ở mỗi biên (04:59→Evening, 05:00→Morning, 10:59→Morning, 11:00→Noon, 13:59→Noon, 14:00→Afternoon, 17:59→Afternoon, 18:00→Evening, 23:59→Evening, 00:00→Evening); **không** có buổi bị bỏ sót/trùng; qua nửa đêm `Day` tăng đúng lúc `MinuteOfDay` quay về 0 và `Period` vẫn `Evening`; thay `startMinutes` ⇒ ánh xạ đổi đúng; bất biến "tick N luôn cho cùng `GameClock`" (INV-TIME-02).
* **Buổi Tối vắt nửa đêm (DEC-149 của BA; US-113 AC4 vs Eco 18.7.1):** hai quy tắc áp cho **hai lớp khác nhau**. *Hiển thị:* đồng hồ HUD liền mạch qua 00:00, `Day` tăng đúng lúc `MinuteOfDay` quay về 0, nhãn buổi vẫn `Evening`, **không** tách thành 2 ngày trên HUD. *Kế toán/báo cáo:* gộp theo `(dayIndex, period)` với `dayIndex` = **ngày lịch** của tick (00:00–04:59 thuộc "Tối" của chính ngày lịch đó, như Eco 18.7.1) — khớp cách `PostFnbSale` khóa idempotency `(company_id, day_index, key)`. Hai quy tắc không mâu thuẫn vì áp cho hiển thị và cho sổ.

**2. Đường đi tới client (không có đường nào khác):**

| Kênh | Nội dung |
| :--- | :--- |
| `Hello` | `shardEpochUnixMs`, `tickDurationMs`, `tick`, `serverUnixMs` + `periodPolicy` (4 `startMinutes`) để client biết nhãn buổi kế tiếp — **chỉ để hiển thị**, buổi hiện tại luôn lấy từ `clk` của frame |
| **Mỗi** `Snapshot` và **mỗi** `Delta` | `"clk":{"d":<Day>,"m":<MinuteOfDay>,"p":<Period>}` (≈ 24 byte/frame — ngay cả khi frame không có sự kiện, để client luôn biết giờ chính thức) |
| Sự kiện `PeriodChanged` (mã 24, public) | `{day, period}` phát **tại tick đầu tiên của buổi mới** (sec 0) — là sự thật mô phỏng (vào `EventLogHash`), để client kích hoạt chuyển cảnh/âm thanh nền; **không** thay cho `clk` |
| Sự kiện `StorefrontState` (mã 23) / `ShiftChanged` (mã 25 public, 125 owner) | Mở/đóng cửa, đổi số người trực ca — phát **đúng giây** (§20.3) |
| `Snapshot.storefronts[].schedule` | `{openNow, nextToggleTick}` Sim đã tính — để UI hiện "mở cửa sau X" (DEC-118) bằng phép trừ hai số nguyên của Sim, không tự suy luật lịch |

**Cấm ở client (rào chắn #7 của §20.10):** dùng `Date`, `Date.now()`, `performance.now()`, `Intl.DateTimeFormat` để **suy ra giờ/buổi game**. Đồng hồ máy chỉ được dùng cho **một việc**: tính tiến độ trình diễn giữa hai frame (§20.10) — đóng gói trong 1 module `presentationClock.js` duy nhất, có lint kiểm tra import. Đồng hồ máy của người chơi sai múi giờ/chỉnh tay ⇒ **không ảnh hưởng** hiển thị buổi.

**3. Lịch mở/đóng cửa và ca nhân viên — dữ liệu Sim, theo giờ (DEC-116):**

* `StoreSchedule` (Company Operations, `Domain.Fnb`): danh sách khoảng `[openMin, closeMin)` theo thứ trong tuần (`Day % 7`), `closeMin` **được phép > 1440** để biểu diễn quá nửa đêm (ví dụ lẩu 17:00–26:00 = đóng 02:00 hôm sau). `IsOpen(tick)` là hàm thuần của `GameClock` + lịch. Mặc định từ `Storefront.openingHours` trong layout JSON (§20.11, dữ liệu tĩnh), **ghi đè động** bằng lệnh của người chơi (nằm trong họ `C-11 OpenStore`/`C-15 SetStaffShift`, §7.2; áp dụng từ tick kế tiếp, BR-055).
* `StaffShift` (đã có khái niệm ở M-17/C-15): mỗi nhân viên có khoảng ca theo thứ; `staffOnDuty(tick)` quyết định `kitchenSlots` và số quầy gọi món (§20.5). Chuyển ca là **sự kiện lập lịch ở đúng giây** (`ShiftChange` trong scheduler) ⇒ slot đổi giữa tick đúng như đời thật, không trễ tới biên phút kế. INC-05 (nghỉ đột xuất) chỉ trừ `staffOnDuty`.
* **Biên "mở/đóng cửa" với khách đang trong quán (edge case qua nửa đêm — câu hỏi BA):** (a) `lastOrderMinutes` trước giờ đóng (`[GIA DINH]`, mặc định 10): cửa còn mở nhưng agent mới tới cửa ⇒ `BalkedAtDoor{StoreClosed}`/chọn lại (`StoreClosed` loại khỏi tập MNL); (b) khách đã `JoinedQueue`/`OrderPlaced` **được phục vụ xong**; (c) khách đang `Seated` có `closingGraceMin` = `T_grace` (đề xuất BA/Economist E-8: **25 phút = `T_cancel`**, chờ Economist ký; bản nháp 15 phút bị thay) rồi bị mời rời (`LeftStore`, outcome `Completed` — **không** là bỏ về); (d) doanh thu theo `PaymentCompleted.tick` ⇒ `day_index` Ledger là **ngày lịch** (`tick/1440`), nên quán mở qua nửa đêm có doanh thu ở **2 ngày Ledger** — đúng với cách `PostFnbSale` đang khóa idempotency `(company_id, day_index, key)`; báo cáo "ngày kinh doanh" là phép chiếu ở ReadModel, không đổi sổ.
* **Khách theo buổi (DEC-116):** `PedestrianFlow.personaMixByPeriod[4]` (tỷ trọng phân khúc 2.8 theo buổi, **Economist chốt**) — Sim rút phân khúc bằng bảng của `Period` hiện tại; "món bán theo buổi" và "hàng vỉa hè chỉ chiều–tối" là **`Storefront.activePeriods`** (mặt nạ buổi) áp vào tập quán `C_i` và danh mục món. Cảnh **không bao giờ** "đúng giờ mà số không đổi" và ngược lại, vì cả hai cùng đọc `GameClock` của Sim.

**4. `DemandSystem` đọc `h(hour)` — hằng số theo giờ, không nội suy trong Sim (đúng Eco 18.1.2):**

* `hour = MinuteOfDay / 60` (chia nguyên), `hourPpm[hour]` là hằng số cả giờ; **cấm** nội suy tuyến tính giữa hai giờ trong Sim Core (nội suy làm `Σh ≠ 1.000.000` và phá oracle T0). `Fit_f(hr)`, `h_f(hr)` cũng là bảng theo giờ (§20.4).
* `Lambda_*_milli` được tính lại **mỗi biên giờ** (`tick % 60 == 0`, trùng nhịp 15 tick của slot 6) và khi `weather`/`incidentMult` đổi — **không** tính lại mỗi tick (tránh sai số làm tròn tích lũy ⇒ D-mode vẫn đúng `< 1` khách/ngày). Hệ quả nhìn thấy được: lưu lượng đổi **theo bậc thang tại các biên giờ**; client **không** làm mượt số khách (đó là sự thật mô phỏng), chỉ làm mượt **ánh sáng** (mục 5).
* Test (T0): `Σ_{24 giờ} Λ_tick × 60 = I × d × s × ω` (D: sai < 1); đổi ranh giới buổi **không** đổi `h` (buổi chỉ là nhãn/mặt nạ, `h` theo giờ).

**5. Nội suy chuyển buổi mượt ở client (DEC-117) — chỉ ánh sáng/màu/đèn, không phải số liệu:**

* Client có `displayMinute` (số thực, **chỉ dùng để vẽ**) = `clk.m` của frame mới nhất + phần tiến độ trong tick từ `presentationClock` (§20.10), ép về trong `[clk.m, clk.m+1]` và **hiệu chỉnh mềm** (≤ 300 ms) nếu lệch `|displayMinute − clk.m − tiến độ| > 1` phút khi nhận frame mới. Hàm ánh sáng `Light(displayMinute)` là **hàm thuần**: nội suy `smoothstep` giữa các mốc ánh sáng của Art Bible §1 / Designer (`phase2/02_pho_song_dong_visual_spec.md`), với **cửa sổ chuyển** `±transitionHalfWindowMinutes` quanh mỗi ranh giới buổi (mặc định 30 phút game `[GIA DINH — Designer chốt]` ⇒ Live: ±3 phút thực = chuyển ~6 phút thực, không nhảy cục). Đèn đường/biển hiệu bật–tắt: ngưỡng theo `displayMinute` (cấu hình), có **hysteresis** để không nhấp nháy.
* **Nhãn buổi/giờ trên HUD** lấy **nguyên văn** `clk` (giờ:phút + tên buổi + `nextToggleTick`) — không nội suy, không suy từ ánh sáng. Nhãn có thể "đi trước" một chút so với màu trời đang chuyển (đúng ý: màu trời là hiệu ứng, nhãn là sự thật); Designer biết và thiết kế khớp.
* Mật độ/trang phục khách nền, âm thanh nền: chọn theo `clk.p` (đúng buổi hiện tại) + trộn mờ trong cửa sổ chuyển; khách nền sinh bằng PRNG tất định (DEC-142) nên chuyển buổi không làm "nhảy" đám đông.

**6. Tạm dừng/tăng tốc (tập lái) vẫn đúng hiệu ứng buổi (DEC-118):**

| Tình huống | Hành vi | Vì sao đúng |
| :--- | :--- | :--- |
| **Online (không pause, không tua)** | Tick đều 10 s; 1 giờ game = 6 phút thực ⇒ 1 buổi = vài chục phút thực (Brief DEC-118); `Hello` cho giờ neo | `GameClock` là hàm của tick; tick là hàm của `shardEpoch` (INV-TIME-02) |
| **Client tạm dừng xem (online, *view-pause*)** | Đóng băng `presentationClock` và `Light(displayMinute)`; Sim vẫn chạy; khi tiếp tục: catch-up ≤ 4× tới đuổi kịp, nếu lỡ > 6 tick ⇒ `Snapshot` mới và **nhảy** ánh sáng tới `clk` mới bằng chuyển mờ 1 s (không "tua" qua 5 buổi) | Không để người xem tưởng game dừng — nhãn "ĐANG TẠM DỪNG XEM" khác "TẬP LÁI ĐÃ DỪNG" |
| **Tập lái *sim-pause*** | Server không phát tick ⇒ `clk` không đổi ⇒ ánh sáng đứng yên, hiệu ứng đúng tại phút đó; đếm `responseWindow` sự cố đóng băng (BR-053) | Giờ chỉ tiến khi Sim tiến |
| **Tập lái Observe (≤ 0,5 tick/s, ≤ 5×)** | `TimeScale` ⇒ `presentationClock` đổi tốc độ; ánh sáng chạy nhanh hơn nhưng **cùng hàm** `Light`; 1 giờ game = 2 phút thực ở trần 0,5 tick/s (30 phút game/phút thực) ⇒ cửa sổ chuyển ±30 phút game ≈ ±1 phút thực | Cùng hàm, chỉ khác tốc độ |
| **Tập lái Timelapse (> 0,5 tick/s, tới 64 tick/s)** | Tắt lớp agent; ánh sáng lấy từ `clk` của frame tóm tắt (≤ 4 Hz) qua làm mượt mũ; **giới hạn tốc độ đổi độ sáng** (không quá ~1 mức Light-key/giây; có `ReducedMotion` tắt hẳn chu kỳ, chỉ đổi theo buổi) để tránh nhấp nháy ở 64 tick/s (1 ngày game ≈ 22 s thực) | Tránh rủi ro nhấp nháy/photosensitivity (Designer/Tester xác nhận) |
| **Tăng tốc đổi `h`?** | **Không.** Xác suất/λ tính theo **tick game**, không theo giây thực (Eco X3) — tăng tốc không đổi tần suất theo giờ game | Chống exploit tăng tốc |

**7. Test/oracle cho thời gian (VS1.1/VS1.3/VS1.4/VS1.8/VS2.1):** (a) golden: chuỗi `(tick → GameClock)` 3 ngày game; (b) `PeriodChanged` phát đúng 4 lần/ngày tại 05:00/11:00/14:00/18:00, `Day` đúng khi qua nửa đêm; (c) reducer client áp `clk` của delta **bằng** `clk` của snapshot cùng tick (property P-SNAP mở rộng); (d) test "đồng hồ máy sai": chạy viewer với `Date` bị ghi đè lệch +9 giờ ⇒ nhãn/ánh sáng **không đổi** (VS2.1, trang `street-selftest.html`); (e) tập lái: cùng một `clk` cho cùng `Light` bất kể 1×/4×/pause (so tham số ánh sáng); (f) lịch quá nửa đêm: quán 17:00–26:00, khách tới 01:50 vào được, 02:05 `StoreClosed`, `Seated` rời sau 15 phút, doanh thu rơi đúng `day_index` lịch.

### 20.4B. Kịch bản ngẫu nhiên theo từng người chơi và từng thời điểm — dẫn xuất hạt giống chế độ S + telemetry phủ bài học (Brief #09 Phụ lục C, DEC-164..167; v0.11.6, **đã code**)

**Nguyên tắc (DEC-165):** chế độ **S** (Poisson + nhiều hạt giống) = chơi thật; chế độ **D** = oracle/replay golden (hạt giống cố định, golden VS1.1–VS1.5B **không đổi**). Hạt giống chế độ S **dẫn xuất từ `(worldSeed, companyId, stream, tick)`** — không từ đồng hồ máy, thứ tự kết nối, thứ tự xử lý hay `Random`/`HashCode` (đã bị cổng quét nguồn `NoFloatInVs11SourceTests` chặn).

**`ScenarioSeed` (`Domain/Simulation/ScenarioSeed.cs`)** — hàm thuần, không trạng thái, không float:
`Derive(worldSeed, companyId, stream, tick) = Mix(Mix(Mix(Mix(worldSeed ^ Domain) + companyId) + stream) + tick)` với `Mix` = `SplitMix64.Mix` (cùng họ hàm với `SplitMix64.Derive` và `CounterRng`); `Domain = 0x5343454E_00000001` tách miền để hạt giống công ty **không trùng** các stream thế giới `SplitMix64.Derive(worldSeed, i)` (`RngStreams`) và không bằng `worldSeed`. `ScenarioStream {Base=0, Load=1, Incident=2}` (hợp đồng: chỉ thêm ở cuối; `Load` = mức tải/mùa/ngày theo phân phối của Economist, `Incident` = thứ tự/thời điểm bật sự cố của bộ điều phối giáo dục — **chỉ đổi thứ tự/thời điểm, không đổi hazard hay hạt giống, E-12**). Helper: `ForCompany(w, c)` (= `Derive(w,c,Base,0)`), `ForMoment(w, c, tick)`, `ForDay(w, c, day, stream)` (tick đầu ngày = `day × 1440`). **Cách dùng:** shard dựng Street của công ty `c` bằng `WorldState.CreateSeeded(ScenarioSeed.ForCompany(worldSeed, c), tick)`; phần kịch bản theo ngày/theo thời điểm (mức tải, thứ tự sự cố) lấy `ForDay(...Load/Incident)` ở ranh ngày. **Chưa nối vào engine/Gateway** (không có `ScenarioDirector` ở VS1.5B): việc gieo lại theo ngày và phân phối tải (Economist) là **VS1.8**; hôm nay engine nhận hạt giống qua tham số như cũ nên golden/hash không đổi.

**Test tái lập (`ScenarioSeedAndLessonCoverageTests`, Sim.Tests):** (1) công thức viết lại độc lập khớp 5 bộ giá trị biên + **vector cố định** `ForCompany(20251123, 960001) = 9755607390723110995`, `ForMoment(20251123, 960001, 1440) = 3773663613223255306` (đổi công thức/hằng ⇒ test đỏ); (2) 205.800 tổ hợp (100 công ty × ~2.057 thời điểm + luồng + world khác) **không va chạm**, bit 1 trung bình 32,00/64; (3) kết quả **không phụ thuộc thứ tự tính/thứ tự kết nối** (thứ tự xuôi/ngược/xáo, `Parallel.For`); (4) mức engine (S, F2, 15:30–18:30): **cùng (world, công ty) ⇒ cùng `EventLogHash` + `StateHash`** (6 lần song song), 10 công ty khác + 5 ngày khác ⇒ **16 chuỗi sự kiện khác nhau**.

**Telemetry phủ bài học theo người chơi (DEC-166):** `LessonCoverage(companyId)` (`Application/Street/LessonCoverage.cs`) = **bộ đếm tổng hợp**, không lưu sự kiện/khách/tiền/thời gian thực; chỉ đọc `IncidentStarted`/`IncidentResolved` + ρ_đỉnh của ngày: số ngày theo dải tải (`LoadBand`: Low < 70%, Mid 70–<80%, **High ≥ 80%** — **v0.11.7 (VS1.6): ranh High hạ từ 90% xuống 80% theo yêu cầu điều phối** (`LessonCoverage.HighFromBps = 8.000`); ranh Low 70% vẫn **`[GIA DINH]` Tech Lead** (Eco 18.10.4: hòa vốn ≈ 75%) chờ Giảng viên/Economist chốt; với 3 điểm mẫu F1 thứ Tư 60,5% / F1 thứ Sáu 75,3% / F2 94,1% phân loại Low/Mid/High **không đổi** nên số minh họa bên dưới giữ nguyên), số lần mỗi `INC-xx` bắt đầu, INC-01 theo dải tải, `resolution` (Player/Auto/Expired), INC-01 kết thúc Player theo dải; `MetShouldNotAddLesson` (gặp INC-01 ở ngày Low) / `MetShouldAddLesson` (ngày High) / `MetBothLessons`. ρ_đỉnh lấy từ `StreetEngine.PeakUtilizationBps()` (hàm thuần số nguyên: `max_h λ_vào(h)·t_prep / c`, `t_prep = t_ord + t_make + t_pay` = 150,5 s) — đối chiếu bảng Eco 18.10.4: F1 thứ Tư **60,5%** (Eco 0,60), F1 thứ Sáu **75,3%** (0,75), F2 **94,1%** (0,94), F3 **125,5%** (1,25). Minh họa đo (không phải phân phối tải chốt): 120 công ty × 14 ngày, mức tải mỗi ngày chọn bằng hàm băm `Load` trong 3 điểm F1 Tư / F1 Sáu / F2 Sáu ⇒ ngày Low/Mid/High = 561/581/538, **100/120 (83%) công ty gặp cả hai bài học**, lịch sử sự cố khác nhau giữa người chơi. Bộ đếm **không vào `StateHash`**; đẩy lên KPI/telemetry khi có đường ống ở VS1.8 (giá trị tổng hợp theo công ty, không PII).

### 20.5. `KitchenQueue` thật + `OrderStation` — thay tính tổng hợp, giữ oracle (DEC-105/133)

**Hiện trạng (v0.11.5, VS1.5 — ĐÃ CODE, `src/CapitalPulse.Sim/Domain/Kitchen/*`, `Application/Street/StreetEngine*.cs`):** `KitchenCapacityCalculator` (Domain.Kitchen) vẫn là hàm **tổng hợp theo kỳ** (oracle tải phẳng + cận trên + What-If, **không đổi**); **`KitchenQueue`/`PrepTicket`/`OrderStation`/`HourlyKitchenOracle`/`KitchenSlotsFormula` đã có code** và `StreetEngine` dùng chúng thay "bếp giả độ trễ cố định" của VS1.3. **Khác bản phác dưới đây (chỉ ghi chỗ khác):** (1) hàng chờ là mảng phẳng + quét tuyến tính tìm khóa ưu tiên nhỏ nhất (N ≤ ~100) thay vì min-heap — kết quả **không phụ thuộc thứ tự chèn** (test 120 hoán vị) và hash chính tắc theo `(EnqueuedSec, TicketId)`; (2) thêm `Complete(slot)`/`CompleteDue`/`SlotOf`/`PendingTicketIds`/`ActiveSlots` (đổi được, "gọi thêm nhân viên" = +1 từ lần `DequeueNext` kế); (3) `PrepSec = round(t_make × θ_ch)` rồi × hệ số dịch vụ `X` của khách (Q16): chỉ pha **làm món** thu hẹp theo θ (Combined: `t_ord`, `t_pay` giữ nguyên — lệch ≤ 1,7 s so với `round(t_prep·θ)` end-to-end của Eco 18.9.3, **SPEC GAP nhỏ**); (4) Combined: số slot bếp = số server (mỗi nhân viên giữ khách end-to-end ⇒ vé luôn bắt đầu cùng giây `OrderPlaced`), Split: `OrderStation` nhả server sau `t_ord`, vé vào `KitchenQueue` (`c_kitchen` riêng), thanh toán không có tài nguyên riêng. **Thiết kế gốc:** hiện thực `KitchenQueue` thật theo §18.3 nhưng chạy **theo giây trong tick** (§20.3), và giữ `KitchenCapacityCalculator` nguyên vẹn làm **oracle + What-If**.

```csharp
// CapitalPulse.Sim/Domain/Kitchen/KitchenQueue.cs  (thiet ke, mo rong §18.3; chua code)
// Khac ban phac §18.3: (1) thoi gian theo GIAY (khong tick nguyen) de khop t_prep le (2,5 phut = 150 s);
// (2) khong dung LINQ OrderBy/List.Remove tren duong nong -> min-heap voi tie-break id (§3.4.4);
// (3) so slot dong thoi c_kitchen (CapacityUnit.capacity_qty, §18.3) la mang slotFreeAtSec[].
public readonly record struct PrepTicket(
    uint TicketId, uint CustomerSeq /*= AgentId*/, int StorefrontId, OrderChannel Channel,
    int EnqueuedSec, int PrepSec,          // PrepSec = round(tPrepDineInSec * thetaBps / 10_000), MulDiv HalfAwayFromZero
    int ThetaBps,                          // theta_{f,ch} (Economist 17.6.2) -- luu de cong don CapacityDemand
    int? SlaDeadlineSec);                  // chi Delivery (§18.3)

public sealed class KitchenQueue                       // 1 instance / CapacityUnitId (§18.3: san sang bep giao hang rieng)
{
    public KitchenQueue(int capacityUnitId, int slots, KitchenPriorityPolicy policy, int tCancelSec);
    public void  Enqueue(in PrepTicket t);
    public bool  TryStartNext(int nowSec, out PrepStart started);   // started: ticket, slotIndex, startSec, endSec
    public void  CompleteDue(int nowSec, Span<uint> completed);     // giai phong slot (Phase 0 cua scheduler)
    public bool  TryCancelPending(uint ticketId);                    // CHI khi chua PrepStarted (§20.2 ghi chu MVP)
    public int   ExpireOverdueDelivery(int nowSec);                  // T_cancel (Economist 17.6.4 diem 1): huy truoc khi bep lam, KHONG ton c_ing/c_pack
    public KitchenMetrics Metrics { get; }                           // busySlotSeconds, thetaBpsSumByChannel[3], counts, maxQueueLen
    public int   PendingCount { get; }
}
// Khoa uu tien (tie-break cuoi la TicketId, §3.4.4):
//   Fifo                  : (EnqueuedSec, TicketId)
//   DineInPriority        : (Channel==DineIn ? 0 : 1, EnqueuedSec, TicketId)
//   EarliestDeadlineFirst : (SlaDeadlineSec ?? int.MaxValue, EnqueuedSec, TicketId)
```

`OrderStation` (quầy gọi món/thu ngân) là hàng đợi FIFO nhỏ cùng khuôn: `c_order` quầy, `tOrderSec` theo persona. **Thanh toán** MVP không có tài nguyên riêng (gộp vào thời gian `tPaySec` của agent) — nút thắt thu ngân là điểm mở (`[GIA DINH]`, Economist/BA quyết). Số slot bếp = hàm của nhân sự đang ca (`StaffSchedulingSystem` M-17; ở lát cắt: `kitchenSlots = staffOnShift`, cấu hình trong JSON quán), nên đòn bẩy "gọi thêm nhân viên thời vụ" (VS1) = `slots + 1` có hiệu lực từ **tick kế tiếp** (BR-055).

**Nối hàng đợi vật lý với hàng đợi dữ liệu:** *hàng người chờ nhìn thấy trong cảnh* = các agent ở state `QueuedOrder` (trỏ `OrderStation`) và `WaitingPrep` (trỏ `ticketId` trong `KitchenQueue`). Sim **không** lưu hai bản (agent + queue) lệch nhau: `OrderStation`/`KitchenQueue` giữ danh sách id có thứ tự; agent giữ id; client suy vị trí xếp hàng từ thứ tự trong `Snapshot.storefronts[].orderQueue` và các sự kiện `JoinedQueue/OrderPlaced/PrepStarted` (§20.10).

#### 20.5.1. Đối chiếu DEC-105: Tech Lead thực thi **thang 3 tầng của Economist** (Eco-DEC-114, `01` §18.5) — DEC-133

Economist đã chốt cách đối chiếu (nguồn sự thật = **luồng sự kiện + Ledger**; công thức tổng hợp = **oracle**); phần Tech Lead là **cách chạy được và kiểm được**. Bản nháp "L1/L2/L3" ban đầu của Tech Lead được **thay** bằng đúng tên tầng và bộ test T0–T9 của Economist để hai tài liệu không lệch nhau.

| Tầng (Eco 18.5.1) | Cách Tech Lead chạy | Chế độ | Dung sai | Khi nào |
| :--- | :--- | :--- | :--- | :--- |
| **A — Đồng nhất thức kế toán** (đúng tuyệt đối, số nguyên VNĐ) | Test + **runtime** `DayReconciliationService`: `Σ CM_i^{ledger} = Σ CM_{ch_i}^{calc}`, `ΣDr=ΣCr`, bảo toàn đếm/tiền (bảng bên dưới) | D hoặc S (không phụ thuộc ngẫu nhiên) | **0 đ / 0 khách** | Mỗi ngày game + mỗi PR |
| **B — Kỳ vọng** | Chạy chế độ **D** (sai khác làm tròn xác định) và chế độ **S** với `M ≥ 100` hạt giống, so trung bình với công thức | D: làm tròn; S: `±3√(E/M)` | Theo bảng T0–T9 | PR (D) / nightly (S) |
| **C — Bất đẳng thức** | Công thức tổng hợp là **cận**: tổn thất theo giờ ≤ tổn thất tháng (17.6); mô phỏng ≥ chất lỏng − ồn | S | Không dung sai (chỉ ngưỡng ồn thống kê) | Nightly |

**Tầng A — danh sách ràng buộc (mỗi dòng là 1 test; vi phạm = Blocker theo BR-048/056):**

| # | Ràng buộc | Nguồn so |
| :--- | :--- | :--- |
| A-1 | `count(OrderPlaced)` theo kênh = số `PendingFnbSale`/`Order` theo kênh | `LedgerOutbox` / `Order` |
| A-2 | `Σ amount` của `PaymentCompleted+` (owner) = tổng doanh thu bút toán ngày của company, từng đồng | `DailyChannelReportReader` (đã có) trên `InMemoryLedgerStore`/Postgres |
| A-3 (= **T4**) | CM mỗi đơn từ sổ = `MarginBasedCalculator` (guard đã có trong `LedgerSystem`), **với `CashlessShareRate ∈ {0,1}` và `PaymentFeeRate = μ_m` theo từng khách** (Eco 18.3.5) — kỳ vọng `E[phí] = μ_pay·η·p` giữ nguyên | calculator |
| A-4 | `#Spawned = #Despawned + #active`; mỗi `OrderPlaced` có đúng 1 sự kiện kết thúc đơn | event log |
| A-5 | `#BalkedAtDoor + #BalkedInQueue + #AbandonedWaiting + #PassedBy` theo `reasonCode` = số liệu dùng tính `CMLoss`/`LostSale` | `DayReconciliationService` |
| A-6 (= **T1**) | Khách nền cosmetic: `ΔLedger = ΔKPI = 0` khi đổi `ν_vis ∈ [1;3]` (DEC-142: Sim không biết `ν_vis`) | 2 lần chạy cùng seed |

**Tầng B/C — bộ test T0–T9 của Economist và nơi thực thi (đáp yêu cầu gửi Tech Lead (1)–(7), `01` §18.6):**

| # | Kiểm thử (Eco 18.5.4) | Chế độ | Thực thi ở | Ghi chú Tech Lead |
| :--- | :--- | :-: | :--- | :--- |
| **T0** | Bảo toàn ý định `Σintent = I·d·s·ω` | D / S | VS1.3 (D), VS1.7 (S) | D: sai < 1 khách/ngày; S: `±3√(E/M)`, M ≥ 100 |
| **T1** | Khách nền không chạm sổ | D | VS1.4 | A-6 |
| **T2** | Thị phần ở chế độ MNL trung tính | D / S | VS1.7 | `23,7/18,8/45,4/12,1 %`; D ±1 khách/ngày/quán |
| **T3** | Tỷ trọng kênh & phương thức (`τ_f`, `η`, 80/20 QR/thẻ) | D (quota) | VS1.6 | `QuotaAllocator` largest-remainder |
| **T4** | Đồng nhất thức CM từng đơn | D | VS1.6 | = A-3, **0 đ** |
| **T5** | CM ngày (không sự cố, không vượt công suất) `= Σ E[N_ch]·CM_ch` | D | VS1.6/VS1.7 | D: `≤ 2 VNĐ × N` + `Δ_WIP` (đơn dở lúc chốt ngày chuyển sang ngày sau) |
| **T6** | `W_q` khi `ρ ≤ 0,85` — Sakasegawa 3.2 (oracle `CV_s=1`; chơi `CV_s=0,5` ⇒ ×0,625) | S | VS1.5/VS1.7 | `±15%` hoặc `±0,5 phút`; dùng Erlang-1 vs Erlang-4 (§20.4) |
| **T7** | Vượt công suất, **tải phẳng**: `E[N_miss^{sim}] = N_miss^{17.6} × (1 − T_cancel/(60·H_open))`; ví dụ lẩu mở rộng: `1.800 × (1 − 25/960) ≈ 1.753` đơn (`H_open=16`, hệ số 0,974) | D | VS1.5 | `±3%` + nguyên hóa `c_kitchen`; `T_cancel = 25 phút`; test này **chứng minh `KitchenCapacityCalculator` giữ đúng là oracle tải-phẳng** (calculator đưa 1.800, micro đưa ~1.753 — chênh có giải thích) |
| **T8** | Vượt công suất, **hồ sơ giờ thật**: `HourlyKitchenOracle` + định lý `L_H ≤ L_m` (ví dụ lẩu 18–21h ≈ 930 đơn/tháng, `CMLoss ≈ 47.929.875 đ ≤ 92.767.500 đ`) | S | VS1.7 | Tầng C: `L_sim ≥ L_oracle − 3σ` **và** `L_sim ≤ L_m` |
| **T9** | Hồ sơ giờ theo định dạng `pc_f` (±5 điểm %) | S | VS1.7 | Mẫu số MNL (`U_0`, quán khác) |

**Lớp mới và cách tính công suất (Eco yêu cầu (4)(5)):** `HourlyKitchenOracle` (Domain.Kitchen) = chất lỏng 2 lớp ưu tiên, từng tick; **tách khỏi** `KitchenCapacityCalculator` (giữ nguyên 100%, vẫn là oracle tải-phẳng + cận trên; các test hiện có Lẩu −33,1% / Ăn vặt +14,8% / `92.767.500 đ` **vẫn đúng** cho calculator cấp tháng). `c_kitchen,f` tính theo công thức hiệu chỉnh đỉnh `c = D^{base}_{đỉnh/giờ} / (U_{base,f} × 60/t_{prep,f,dinein})` (Eco 18.5.3) từ `FnbFormatProfile` — lẩu `c=45`, ăn vặt `5,19 → 6` (nguyên hóa là **nguồn dung sai** phải nêu khi dùng `c` nguyên). Ghi chú: `FnbFormatProfile.TPrepDineInSec` **đã thêm ở VS1.5** (bảng 17.6.2, `[GIA DINH]`: Lẩu 5.400 s, Cà phê 150 s, Ăn vặt 900 s, Cơm 1.500 s, Phở 1.080 s, Freeform 0 = N/A) — **chỉ dùng cho `c_kitchen,f` (`KitchenSlotsFormula`: Lẩu 45.000 milli, Ăn vặt 5.192 milli → 6) và oracle**; `StreetParams.MakeTimeSec` (117 s, fixture Beverage) vẫn là thời gian làm món của engine cho mọi định dạng (VS1 chỉ có fixture Beverage; không đổi hành vi VS1.3).

**Phân rã Δ — `DayReconciliationService` (Application.Street, chạy cuối ngày game, cheap):** theo Eco 18.5.2, `Δ = CM^{agent} − CM^{oracle} = Δ_mẫu + Δ_làm tròn + Δ_hàng đợi + Δ_công suất + Δ_sự cố + Δ_WIP`; xuất bảng `{oracle, agent, từng thành phần Δ, unexplained}`; chỉ `unexplained` vượt dung sai mới gắn cờ **"Lệch đối chiếu"** (BA BR-048: ngày bị cờ không dùng làm cơ sở Post-Mortem) và test thất bại **in phân rã Δ** thay vì một con số. Calculator chạy cuối ngày với **số đơn thực tế theo kênh của micro** làm kiểm tra chéo. **Một nguồn sự thật:** báo cáo ngày cho người chơi (`DailyChannelReportReader`) **cộng từ Ledger/sự kiện**, không tính lại `MarginBasedCalculator × số đơn tổng hợp`; calculator chỉ dùng cho (i) từng đơn (A-3), (ii) UI "nếu thế này thì sao", (iii) oracle. Vì thế calculator không bị bỏ — chỉ đổi vai.

**Chênh có giải thích (không phải lỗi):** calculator giữ `DineInOrdersMissed = 0` dưới `DineInPriority` (chủ ý, xem XML doc `KitchenCapacityResult`), còn micro có `BalkedAtDoor/BalkedInQueue` cho dine-in (`Pr(balk)` 3.3 — cơ chế **tách biệt** với tranh chấp bếp 17.6.4 điểm 2) ⇒ rơi vào `Δ_hàng đợi`, không vào `unexplained`.

**Micro không bao giờ tính CM** — chỉ gọi `LedgerSystem.PostFnbSale` (SKILL.md 4.3); `MarginBasedCalculator` vẫn là nơi duy nhất sống công thức CM.

#### 20.5.2. Kết quả VS1.5 + VS1.5B (đo thật, `src/HANDOFF_VS1_5.md`, `src/HANDOFF_VS1_5B.md`) — oracle T6/T15 theo Economist v0.10.4 (`01` §18.10)

| Oracle | Kết quả đo | Khớp? |
| :--- | :--- | :-: |
| **T7** tải phẳng (Lẩu mở rộng 140%, 1 slot chuẩn hóa `ρ_dine = 100%`, vé thật trong `KitchenQueue`, `DineInPriority`, `T_cancel` 25') | miss = 1.770/tháng; ký hiệu Eco `1.800 × (1 − 25/960) = 1.753,1`; dải ±3% = 1.701..1.806; **calculator cấp tháng vẫn cho 1.800 / 92.766.600 đ** | **Có** (chênh `1 − T_cancel/(60·H_open)` có giải thích) |
| **T8-lite / T12** (`HourlyKitchenOracle`, Lẩu 18–21h, `c = 45`) | `L_H` = 31,2 đơn/ngày ≈ 936/tháng (Eco ≈ 930; oracle phút rời rạc "tuổi ≥ 25' bị hủy"), `CMLoss ≈ 48,2 triệu ≤ 92,77 triệu` (`L_H ≤ L_m`); oracle **theo buổi** (trung bình buổi Tối 11 giờ) cho `L_buổi = 0` — **không dùng để tính công suất** | **Có** |
| `c_kitchen,f` hiệu chỉnh đỉnh | Lẩu 45,000; Ăn vặt 5,192 → 6 (nguyên hóa là nguồn dung sai) | **Có** |
| A/B tầng A (`CapacityDemand`, `ρ` từ `KitchenQueue.Metrics` vs calculator) | Lẩu thay thế 4.500/100%; Ăn vặt cộng thêm 5.040/72,8%; Lẩu mở rộng 6.300/140% — **0 sai khác** | **Có** |
| **T6** `W_q` (c = 1, ρ = 0,60, mũ CV_s = 1) — oracle **P-K** `ρ/(1−ρ)·t_prep` | ví dụ tay Eco 18.10.1 (ρ = 0,6, t_s = 150 s): `L_q = 0,9`, `λ = 0,004/s`, `W_q = L_q/λ = 225 s` (3,75 phút; test cứng); engine (16 hạt giống × 5 ngày, ρ = 0,601): **213,3 s** (n = 13.870) / 40 hạt giống VS1.5: 224,2 s; P-K tại ρ = 0,601 = 226,5 s; mô phỏng tham chiếu Lindley độc lập 226,6 s; dung sai ±15% hoặc ±30 s | **Có** |
| T6 chế độ chơi (Erlang-4) / dịch vụ cố định | `W_q` × 0,624 / × 0,504 so M/M/1 (P-K: × 0,625 / × 0,5; ví dụ tay 140,6 s / 112,5 s) | **Có** |
| **T15** xác suất bỏ hàng (ρ = 0,60, kiên nhẫn bật, `m = 1`) — oracle **điểm bất động khối lượng công việc** (Eco 18.10.2), dung sai **±1,5 điểm %** | **mũ**: oracle = **14,00%** tại tham số engine (λ = 14,375/giờ, `t_prep` = 150,48 s; ví dụ tay Eco λ = 0,24, `t_prep` = 2,5 ⇒ **13,95%** — chuỗi 9 số hạng = tích phân số bước 1 s = 13,947%), mô phỏng tham chiếu 14,40%, **engine 14,31%**; **Erlang-4**: bảng Eco 10,8% — engine **11,10%**; **cố định**: bảng Eco 9,0% — engine **9,35%**; đơn điệu theo CV (9,26 < 11,08 < 14,44% < 25,2%); công thức cũ `ρ e^{−θT_min}β/(β+θ)` (25,2%) chỉ còn là **bất đẳng thức cận trên** (bỏ thật ≤ cận) | **Có** (engine cao hơn oracle +0,3…0,5 điểm % đúng như Eco dự báo do `t_ord` ở quầy) |

**Trạng thái SPEC GAP #1/#2 của VS1.5: ĐÃ ĐƯỢC ECONOMIST TRẢ LỜI** (`01` v0.10.4 §18.10.1–§18.10.2): `W_q` đúng = `ρ/(1−ρ)·t_s` (công thức Sakasegawa cũ thiếu "−1" ở số mũ; engine luôn đúng), `E[W]` = 6,25 phút, `W_pre` = 4,025 phút; T15 thay bằng oracle điểm bất động (13,95%). **Tester đừng dùng 2,25 / 2,525 / 4,75 phút / 25,1% làm oracle.** Với c ≥ 2 dùng **Erlang-C**, không dùng Sakasegawa làm oracle. Tech Lead không có hàm `Wq` Sakasegawa trong `src/` (`KitchenCapacityCalculator` không dùng). Test: `StreetKitchenOracleTests` (`T6_HandExample_…`, `T15_ClosedFormOracle_…`, `T15_PatienceOn_Exponential_…`, `T15_PatienceOn_PlayModes_…`, `T15_OldClosedForm25p2_IsOnlyAnUpperBound_…`).

### 20.6. Nối `PendingFnbSale` / Ledger — không đổi DEC-095/096

```mermaid
sequenceDiagram
    participant A as CustomerAgent (Street)
    participant P as StreetPosAdapter (slot 15)
    participant O as LedgerOutbox
    participant H as StreetHost (ngoai tick, async)
    participant L as LedgerSystem.PostFnbSale
    participant S as ILedgerStore (Postgres)
    A->>A: Served roi Paying (tPaySec)
    A->>P: PaymentCompleted(customerSeq=agentId, storefront, channel, method, priceLocked)
    P->>O: Enqueue(PendingFnbSale(companyId, tick, orderId, channel, inputs))
    Note over O: Trong AdvanceTick: chi them vao bo nho, khong I/O
    H->>O: DrainAll() sau moi tick
    H->>L: PostFnbSale(tick, orderId, channel, inputs) theo companyId
    L->>S: Append JournalEntry (idempotent theo company_id, day_index, orderId)
    H-->>A: (non-sim) LedgerPostingConfirmed(customerSeq) cho kenh owner
```

| Điểm | Quy tắc |
| :--- | :--- |
| `PendingFnbSale.OrderId` | `{storefrontId}-{dayIndex}-{AgentId}` — đúng định dạng Eco 18.3.5 (`customerSeq` = `AgentId`; mỗi agent tối đa 1 đơn nên **không cần bộ đếm `orderSeq` riêng**) ⇒ tất định, replay/retry không tạo đơn thứ hai (khóa idempotency Postgres `(company_id, day_index, idempotency_key)` đã có). `dayIndex` = ngày lịch của tick thanh toán |
| `PendingFnbSale.Tick` | Tick của `PaymentCompleted` (không phải tick spawn) — đúng với `checked((int)sale.Tick)` ở `FlushLedgerOutboxAsync` |
| `ChannelCmInputs` | **[v0.11.7 — đã code]** chữ ký thật: `InputsFor(storefrontId, itemCode, channel, method, lockedPriceMinor, menuVersion)` + `CompanyIdOf(storefrontId)`; giá nằm trong `StreetState` (không trong menu) và được khóa ở `OrderPlaced` (`PriceMinor`, `MenuVersion`); phương thức (η, μ_m) lấy lúc thanh toán (`PaymentStarted`) — không đổi thời điểm rút phương thức để golden giữ nguyên. Cổng `IStorefrontMenuPort.InputsFor(storefrontId, itemCode, channel, paymentMethod)`: **theo từng khách** (Eco 18.3.5) `CashlessShareRate = 0%` (tiền mặt) hoặc `100%` (QR/thẻ) và `PaymentFeeRate = μ_m` (QR 110 bp, thẻ 210 bp, ràng buộc `0,8×110+0,2×210 = 130 = μ_pay`), `Price = p_i` (giá giỏ thật, `ε_i` LogNormal). **Khóa tại `OrderPlaced`** (BR-055): ghi `priceMinor` + id bộ input vào bản ghi đơn; đổi giá giữa chừng không đổi đơn đã đặt. Công thức CM **không đổi** (guard `PostFnbSale` = `MarginBasedCalculator`). Lát cắt đọc từ cấu hình quán |
| Kênh | `DineIn`/`Takeaway` ⇒ doanh thu tức thì (`Cash`/`Bank`); `Delivery` ⇒ phải thu (`ArAppDelivery`, đã có) — Delivery không có thân thể đi bộ (BA US-100 AC5), vào VS4.1 (`RemoteOrder`, Eco 18.3.6) |
| Flush | Host (ngoài `AdvanceTick`, §3.2 "không I/O trong tick") gọi `FlushLedgerOutboxAsync` sau mỗi tick; lỗi ⇒ giữ lại, thử lại, **không** chặn tick (khác `Demo` flush cuối ngày). **Việc cần làm VS1.6:** `FlushLedgerOutboxAsync` hiện nhận **1** `LedgerSystem` và ném `LedgerOutboxCompanyMismatchException` nếu `sale.CompanyId` khác — phố có nhiều company (NPC) cần host **chia `DrainAll()` theo `CompanyId`** rồi gọi đúng `LedgerSystem` của từng company (không sửa quy tắc mismatch, chỉ thêm lớp điều phối trong host) |
| Sự cố không bút toán | Mất doanh thu cơ hội (`BalkedAtDoor`...) = bản ghi `CMLoss` trong KPI gắn `reasonCode`/`incidentId` (BR-049 loại (ii)), **không** tạo bút toán giả |
| Tổn thất/chi phí mới (Eco 18.3.7 L1–L5) | Economist đã định nghĩa bút toán **chỉ dùng `AccountCode` đã có trong spec §6.1** (L1 `SpoilageExpense 6323`/`InventoryRaw 1561` (+ 6322/1562); L2 `SalesDiscount 5211`/`Cash 1111`; L3 `MaintenanceExpense 6429`; L4 `PayrollExpenseVariable 6423`/`AccruedPayroll 3341`; L5 `InventoryRaw`+`Cogs`/`Cash`). **Code chưa có**: `AccountCode.cs` thiếu 3341/6423/6429 và 3311 (3311 = phải trả NCC, mua gấp/sửa chữa ghi nợ; không chặn VS1) và `LedgerSystem` chỉ có `PostFnbSale`. **Việc VS1.7:** thêm 4 enum (đúng số của spec §6.1 — **không** tạo mã mới, không còn `[GIA DINH]` mã tài khoản) + `LedgerSystem.PostFnbLoss` (L1/L2) và `PostOperatingExpense` (L3–L5), cùng khuôn rounding/guard; trước VS1.7 UI gắn nhãn "chưa ghi sổ" cho các chi phí này, **không** hiển thị như đã trừ tiền |

### 20.7. `Incident` — khung sự cố có danh mục (DEC-106/139)

**Thiết kế để Giảng viên/Economist chỉnh số mà không sửa code, và Tech Lead chứng minh được mỗi sự cố có hệ quả đo được (BR-049):**

```jsonc
// config/streets/incidents.json (v0.11.5: cung thu muc voi layout; truoc ghi config/street/)  -- danh muc CANONICAL INC-01..09 (06_doi_chieu_pho_song_dong.md §2.2); MOI muc co the enabled=false
// Khoa on dinh = defCode (ten); "code" INC-xx chi la nhan hien thi/tra cuu. Bac mo khoa U0..U5 do Giang vien so huu.
{ "schemaVersion": 1, "incidents": [
  { "code": "INC-01", "defCode": "QUEUE_WALKOUT", "nameKey": "incident.queueWalkout.name", "scope": "Store",
    "enabled": true, "approvedLoIds": ["LO-85"], "unlockTier": "U1", "moscow": "Must", "vs": "VS1",   // sau §20.7: thieu approvedLoIds => enabled bi ep false khi nap
    "legacyRefs": { "eco": "INC-01", "ba": "INC-01", "lecturer": "L01", "designer": "V01" },
    "trigger": { "kind": "Derived",                                                                      // phai sinh tu trang thai, KHONG hazard rieng (Eco 18.4)
                 "pattern": { "metric": "walkoutsInWindow", "windowMin": 10, "min": 3, "orAfterPrepStarted": true } },
    "responseWindowTicks": 30, "defaultResponse": "DO_NOTHING",                                          // de xuat BA I-1; Economist xac nhan (E-4)
    "responses": [ { "code": "ADD_STAFF", "effects": [ { "kind": "KitchenSlotsDelta", "value": 1 } ], "costRef": "L4_PayrollExpenseVariable" },
                   { "code": "VOUCHER",   "effects": [], "costRef": "L2_SalesDiscount" }, { "code": "DO_NOTHING", "effects": [] } ],
    "consequenceKinds": ["CmLoss", "Journal"], "ledger": ["L1:6323/1561", "L2:5211/1111", "L4:6423/3341"] },
  { "code": "INC-04", "defCode": "SURGE", "nameKey": "incident.surge.name", "scope": "Street",
    "enabled": false, "faultInjector": true,                                                            // VS1: CHI bat trong test/debug (DEC-147); unlockTier U3, moscow Must, vs VS3
    "approvedLoIds": ["LO-88"], "unlockTier": "U3", "moscow": "Must", "vs": "VS3",
    "legacyRefs": { "eco": "INC-04", "ba": "INC-04", "lecturer": "L04", "designer": "V03" },
    "trigger": { "kind": "HazardPpm", "ppmPerTick": 250, "cooldownTicks": 120,                          // Eco 18.4: 2,5e-4/tick; cooldown >= 2 gio game
                 "when": { "metric": "isOpen", "op": "eq", "a": 1 } },                                   // tap dong: metric/op co danh sach co dinh
    "duration": { "dist": "PERT", "min": 10, "mode": 20, "max": 45 }, "responseWindowTicks": 10,        // phut game; PERT = bang quantile so nguyen (§20.4)
    "effects": [ { "kind": "ArrivalMultiplierBps", "dist": "PERT", "min": 15000, "mode": 22000, "max": 40000 } ],
    "responses": [ { "code": "HIRE_TEMP", "effects": [ { "kind": "KitchenSlotsDelta", "value": 1 } ], "costRef": "L4_PayrollExpenseVariable" },
                   { "code": "DO_NOTHING", "effects": [] } ],
    "defaultResponse": "DO_NOTHING", "consequenceKinds": ["CmLoss", "Journal"] }
  // INC-02 NO_STOCK (U2, VS2) | INC-03 PAYMENT_FAIL (U2, VS3) | INC-05 STAFF_NOSHOW (U3, VS3) | INC-06 DELIVERY_STALL (U4, VS4, Should)
  // INC-07 REPUTATION_CHAIN (U4, VS4, Should) | INC-08 NEIGHBOR_PROMO (U5, VS5, Could) | INC-09 EQUIPMENT_FAIL (enabled=false, Won't MVP)
]}
```

| Thành phần | Quy tắc |
| :--- | :--- |
| **Tập đóng các `effect.kind`** | `ArrivalMultiplierBps`, `ServiceTimeMultiplierBps`, `KitchenSlotsDelta`, `PaymentMethodUnavailable{method}`, `StockCap{item, qty}`, `StorefrontClosed`. Thêm kind mới = thêm code + test (không có "script tự do") — để mọi sự cố tất định, test được, và `DEC-106` "không sự cố trang trí" kiểm được bằng máy |
| **Kích hoạt** | `trigger.kind ∈ {HazardPpm, Derived, PerShift}`: `Derived` (INC-01, INC-02) = phát hiện mẫu trên trạng thái, không có hazard riêng; `PerShift` (INC-05) = xác suất mỗi nhân viên mỗi ca. `HazardPpm` dùng **hàm băm không trạng thái** theo Eco 18.4 (X4: *tải lại ván không re-roll*): `roll = CounterRng.Hash(worldSeed, Incident, (storefrontId << 8) | defIndex, tick)`; kích hoạt nếu `roll mod 10^6 < ppmPerTick` — **không** dùng stream có trạng thái ⇒ không thêm `RngStream` cho sự cố. Xác suất tính **theo tick game** (X3: tăng tốc không đổi tần suất theo ngày game). Điều kiện `when` đọc số liệu **đã chốt của tick trước** (§3.3). Tối đa `K=2` sự cố lớn (INC-04, 05, 09, mất mạng; Eco 18.4 sau đổi mã `06` §2) đồng thời/quán (Eco 18.4, BA US-102 AC3), mỗi loại `cooldownTicks ≥ 120` |
| **Phản hồi người chơi** | Command `RespondIncident{incidentId, responseCode}` đi qua `CommandApplySystem` (slot 2, idempotent theo `(incidentId, playerId)`, BR-052); hết `responseWindowTicks` ⇒ áp `defaultResponse` với `source=Auto` (BR-053; đếm theo tick game, **đóng băng khi tập lái tạm dừng**) |
| **Hệ quả tiền** | Chỉ qua intent có sẵn: doanh thu/CM đổi tự nhiên (agent mô phỏng), chi phí mới qua `PostOperatingExpense`/`PostFnbLoss` (VS1.7; ví dụ INC-04 gọi người thời vụ = L4 `PayrollExpenseVariable 6423`/`AccruedPayroll 3341`, `1,5 × w_PT`), `CmLoss` qua KPI. `Incident` **không** tự ghi sổ. `JournalEntry.sourceIntent` mang `incidentId` (BR-049) |
| **Sự kiện** | `IncidentStarted{incidentId, defCode, scope, storefrontId, severity}`, `IncidentResolved{incidentId, resolution ∈ Player / Auto / Expired}` (xem §20.8), **kênh public** cho dấu hiệu nhìn thấy (đông, máy lỗi), **kênh owner** cho số tiền/hệ quả |
| **Chặn nạp** | Loader từ chối định nghĩa thiếu `consequenceKinds`, `unlockTier`, hoặc thiếu `approvedLoIds` (BR-049; **Giảng viên ghi "Đã duyệt" tường minh**, `06` §6.2 L-1): ép `enabled=false`; CI `release` fail nếu bản phát hành có định nghĩa `enabled=true` thiếu duyệt |

**Lát cắt (VS1) — sửa theo `06_doi_chieu_pho_song_dong.md` §2.5 (DEC-147):** sự cố nghiệm thu của VS1 là **`INC-01`** "Hàng dài & khách bỏ về" (`QUEUE_WALKOUT`, bậc U1, KN-48/LO-85): **phái sinh từ trạng thái** (Eco 18.4) — hệ thống chỉ phát `IncidentStarted{INC-01}` khi **phát hiện mẫu** (≥ 3 lần bỏ trong 10 phút game, hoặc bỏ sau `PrepStarted`), gắn `bottleneckStation ∈ {Quầy gọi, Bếp, Thanh toán, Giao nhận}`; xuất hiện ở giờ cao điểm thật của hồ sơ `Beverage` (Chiều 14:00–17:59, Sáng 07–09h) khi quầy chỉ có 1 nhân viên. `INC-04` "Đông đột xuất" (`SURGE`) **vẫn được code** nhưng là **bộ phun lỗi (fault injector)**: `enabled=false` ở cấu hình phát hành VS1, bật chỉ trong test/debug để dựng tải stress tất định (T8/oracle); người chơi VS1 **không** thấy thẻ INC-04 (trái bậc U1). **Thẻ sự cố theo nguyên tắc "pull" của Giảng viên (`02` §30.2):** lúc xuất hiện thẻ chỉ có **tên + biểu tượng + đồng hồ đếm ngược** (cần cho BR-053); **số tác động** chỉ trả khi người chơi chạm thẻ (qua kênh owner `IncidentImpact` mã 120, §20.8 — không đẩy vào thẻ lúc phát). `responseWindowTicks`/`DefaultResponse` của INC-01: đề xuất BA 30 tick / "không làm gì" (I-1), **chờ Economist xác nhận (E-4)**. Mở dần theo `06` §2.2: INC-02 (VS2) → INC-03, 04, 05 (VS3) → INC-06, 07 (VS4) → INC-08 (VS5, cần ≥ 2 quán); INC-09 `enabled=false` (Won't MVP).

**[v0.11.5 — VS1.5 ĐÃ CODE] `IncidentSystem` (phần của `StreetEngine`, `Application/Street/StreetEngine.Incidents.cs`), `IncidentCatalog`/`IncidentDefinition` (Domain.Street), `IncidentCatalogJsonLoader` (Infrastructure). Quyết định và điểm lệch spec:**

| # | Điều khoản | Hiện thực / lý do |
| :-: | :--- | :--- |
| 1 | **Phát hiện INC-01 (phái sinh)** | Sự kiện-điều khiển: mỗi lần "bỏ về" của quán ghi giây vào vòng 8 phần tử (trong `StreetState`, vào hash); khi có ≥ 3 lần trong 600 s và chưa có INC-01 của quán đó ⇒ `IncidentStarted` tại **đúng giây** lần bỏ thứ 3 (test dựng lại độc lập từ log, khớp 100% trên 30 hạt giống). "Bỏ về" = `BalkedInQueue` (mọi lý do), `AbandonedWaiting`, và `BalkedAtDoor{QueueTooLong}` (`StreetParams.Inc01CountDoorBalks`, **`[GIA DINH]` Tech Lead**: Eco 18.4 chỉ nêu `W_thực > T_i`; Designer/Test Plan nói chung "khách bỏ về"; Economist xác nhận) |
| 2 | **Cửa sổ phản hồi & mặc định** | `responseWindowTicks = 30` (Eco 18.8.1, chính thức), `DefaultResponse = DO_NOTHING`; hết cửa sổ mà chưa chọn ⇒ quyết định **Auto** (nội bộ, không sự kiện riêng — client suy đồng hồ từ `startTick + durationTicks`). **Luật kết thúc (v0.11.6, VS1.5B — Eco 18.10.3 "R12", thay luật cũ "hàng < `L_tol` liên tục 10 tick" đã gây BUG-016):** `IncidentResolved` ở **đầu tick** τ (> tick bắt đầu, đọc trạng thái cuối tick trước) khi **đồng thời** (1) `W₁₀(τ) = 0` — **10 phút liên tiếp không có lượt bỏ về nào** (`StreetState.WalkoutsInWindow`, cùng vòng đếm `RecordWalkout` và cùng biên với cờ ≥ 3 lượt) và (2) `τ ≥ τ_min`, với `τ_min = start + responseWindowTicks (30)`; nếu người chơi **áp dụng** đòn bẩy công suất (`ADD_STAFF` thật sự thêm được người) ở tick `k` thì `τ_min = k + 10` (`Inc01PostLeverTicks`; `StreetState.IncDecisionTick` — **trường mới ⇒ `StateSchemaTag` "STS4", hash đổi có chủ ý**; thay `IncClear`). Không dùng `L_tol` để kết thúc; không có trần thời gian (ở ρ > 1 sự cố **mãn tính**: một thẻ, C3). Quán đóng cửa ⇒ kết thúc ngay. `resolution`: **1 Player** (đã phản hồi hợp lệ), **2 Auto** (không phản hồi / hết cửa sổ), **3 Expired CHỈ khi quán đóng cửa**. Số đo (T20, fixture F1 `N = 4, I = 360`, 1.000 ngày, Erlang-4, Fit theo giờ): thứ Tư **39,3% ngày / 0,47 sự cố/ngày** (Eco 40% / 0,49), thứ Sáu **72,4% / 1,23** (Eco 74% / 1,23); thời lượng trung vị **30**, P90 35–38, 16–23% sống > 30 tick (luật cũ: 96% kết thúc ở đúng tick 10). Đòn bẩy `ADD_STAFF` ở tick 6 (T21): thời lượng **16,1–16,4 tick** (= 6 + 10), lượt bỏ trong [6;36) giảm **86% / 83%** (Eco 87% / 88%) |
| 3 | **`IncidentStarted` / `IncidentUpdated`** | `IncidentStarted{incidentId, defCode (= INC-xx), scope, storefrontId, severity, durationTicks}`: INC-01 `severity` 2 (C2) hoặc 3 (C3 khi ≥ 6 lần bỏ trong cửa sổ — `[GIA DINH]` Designer), `durationTicks` = `responseWindowTicks` = 30. **`IncidentUpdated` (mã 26, mới)** ngay sau `Started` cùng giây và khi `bottleneck`/`severity` đổi: `bottleneck` 1 Quầy gọi / 2 Bếp (Split: vé chờ bếp ≥ hàng quầy) / 3 Thanh toán, 4 Giao nhận (chưa có tài nguyên riêng ở VS1 nên không bao giờ chọn). `incidentId` từ `WorldState.NextIncidentId` (tăng đơn điệu, không tái dùng) |
| 4 | **Đòn bẩy VS1 = số nhân sự** | `RespondIncident{incidentId, responseCode}` ⇒ `SimulationKernel.EnqueueStreetResponse` (chỗ nối tạm cho `CommandApplySystem` + Command Journal của VS1.7; lệnh nằm trong `StreetState`, vào hash). Áp ở **đầu tick kế tiếp** (BR-055), **idempotent** theo `incidentId`. **[v0.11.6, BUG-018] Từ chối có lý do:** `SimulationKernel.SubmitStreetResponse` trả `ResponseResult` (`Accepted`, `QueueFull`, `UnknownIncident`, `AlreadyDecided` — gồm lệnh thứ 2 cùng tick và lệnh sau cửa sổ khi quyết định Auto đã ghi, `InvalidCode`, **`NoCapacity`** = `ADD_STAFF` khi quán đã có nhân viên thời vụ / hết slot); bản cũ `EnqueueStreetResponse` = `Submit == Accepted`. **[v0.11.7, BUG-022, TC-VS1-INC-10]** Kernel biết tick áp dụng (`CurrentState.Tick + 1`) nên từ chối **ngay khi gửi**: **`WindowClosed`** (tick áp dụng ≥ `start + responseWindowTicks`, hoặc quyết định Auto đã ghi — trước đây `Accepted` rồi bị bỏ ở đầu tick) và **`IncidentEnded`** (`1 ≤ id < NextIncidentId` nhưng không còn mở = "sự cố đã kết thúc"); id chưa từng cấp vẫn `UnknownIncident`; lệnh `start+29` được nhận và có hiệu lực; lệnh bị từ chối không đổi `StateHash`. Kiểm lần hai ở đầu tick (thẩm quyền): `ADD_STAFF` không thêm được người hoặc lệnh qua hạn cửa sổ ⇒ **KHÔNG ghi `Decision = Player`**, tăng `StreetState.ResponsesRejected` (vào hash) — VS1.7 không tính L4 oan (bản cũ: 48/128 = 37,5% lệnh thứ Sáu cao điểm vô hiệu mà vẫn ghi Player). `ADD_STAFF`: `KitchenSlotsDelta +1` (Combined: +1 server cũng +1 slot bếp; Split: +1 slot bếp **và gọi `TryStartKitchen` ngay — BUG-017**: vé đang chờ bắt đầu ở giây 0 của tick hiệu lực, bất biến `StreetInvariants` "không có slot bếp rảnh khi còn vé chờ"), phát `ShiftChanged{staffOnDuty}`, hết sau **240 phút `[GIA DINH]`** (`TempStaffMinutes`; chi phí L4 `6423/3341` = **VS1.7**, VS1.5 không ghi sổ). `VOUCHER` (L2) chỉ ghi quyết định, chưa hiệu ứng (chưa có primitive Ledger). Đo (VS1.5B, replay F2, 30 hạt giống 15:30–18:30): tổng khách bỏ **262 → 172** khi gọi thêm nhân viên ở tick 1 sau khi cờ bật (24 hạt giống tốt hơn, 0 xấu hơn); kinh tế cả ngày (T22, thông tin): lãi ròng đòn bẩy −30 nghìn đ/ngày (F1 thứ Tư), −1 nghìn (F1 thứ Sáu), **+170 nghìn (F2 thứ Sáu)** — Eco 18.10.4: −28 / +7 / +209 nghìn |
| 5 | **`INC-04` = bộ phun lỗi** | Tắt ở `IncidentCatalog.Release` và `incidents.json`; `AssertReleaseSafe()` (cổng CI release) ném lỗi nếu có định nghĩa `Enabled` mà là injector hoặc thiếu LO/hệ quả/bậc. Bật bằng `WithFaultInjectorsEnabled()` trong test/debug. Hazard `roll = CounterRng.Hash(worldSeed, Incident, (storefrontId << 8) \| INC-xx, tick) mod 10⁶ < 250` (**hàm băm không trạng thái ⇒ tải lại KHÔNG re-roll**; test: bản fork giữa hai lần khởi động cho đúng cùng các lần còn lại; test dựng lại độc lập khớp 100%; tần suất 10⁶ tick trong 3σ quanh 250), `cooldownTicks 120`, tối đa K = 2 sự cố lớn, chỉ khi quán mở. **Thời lượng và cường độ lấy MODE của PERT (20 phút, 22.000 bps)** vì bảng `PertQuantile` **chưa có** (**SPEC GAP**: cần khi INC-04 hiện cho người chơi, VS3). Hiệu ứng `ArrivalMultiplierBps` nhân vào `IncidentMultBps` của `DemandCalculator` khi đang hiệu lực |
| 6 | **Loader** | `config/streets/incidents.json` + `IncidentCatalogJsonLoader`: thiếu `approvedLoIds`/`consequenceKinds`/`unlockTier` ⇒ **ép `enabled=false` + cảnh báo** (BR-049); `defaultResponse` phải `DO_NOTHING`; `cooldownTicks ≥ 120`; mã `INC-01..09` không trùng |
| 7 | **SPEC GAP #3 — ĐÃ ĐƯỢC TRẢ LỜI (Eco 18.10.3) và ĐÃ SỬA ở VS1.5B** | Ở VS1.5 luật "hàng < `L_tol` = 4 liên tục 10 phút" khiến 77/80 (96%) INC-01 kết thúc `Expired` sau đúng 10 tick (hàng nhìn thấy hiếm khi ≥ 4 vì khách bỏ vì kiên nhẫn trước, BUG-016). Luật mới (hàng 2 của bảng này): kết thúc theo **chính hiện tượng** (lượt bỏ về), sống ≥ 30 tick (hoặc `k + 10` sau đòn bẩy). **Fixture (Eco 18.10.4):** **F1** `N_region = 4, I = 360` (`SeasonBps` 10.000) = nghiệm thu cơ chế (T19/T20/T21); **F2** `N_region = 3, I = 450` (`Inc01Scenario.F2SeasonBps` = 12.500; thứ Sáu `d = 1,22`, ρ_đỉnh ≈ 0,94) = **replay dạy học/playtest (mặc định)**; **F3** `N_region = 2, I = 600` (16.667) hạ cấp: chỉ trình diễn nặng, KHÔNG làm oracle. Cả ba là **ép có chủ đích `[GIA DINH]`** (`N` ngoài khoảng tin cậy của φ mặc định; mặc định `N = 8, I = 200` không bật INC-01 — đúng thiết kế). Replay F2: hạt giống **130** (chọn từ 400 hạt, không cần F3): INC-01 15:53 → 16:43 (tick 953 → 1003), hàng cao nhất **9**, 18 khách bỏ; bản `inc01_staff` (ADD_STAFF ở tick 959 = start + 6) kết thúc tick 969 (= k + 10), 11 khách bỏ. `Inc01ClearTicks` đã **bỏ**, thay `Inc01PostLeverTicks` |

> **Danh mục sự cố canonical (đóng REQ-TL-INC-01):** bốn bộ mã cũ (Economist/BA/Giảng viên/Designer) đã được BA hợp nhất thành **một** danh mục `INC-01..09` đánh số theo thứ tự mở khóa — xem bảng và ánh xạ ở `06_doi_chieu_pho_song_dong.md` §2.2–§2.3. Cấu hình dùng `defCode` ổn định theo tên; `legacyRefs` giữ tham chiếu mã cũ để tra chéo. Điều kiện/hệ quả tiền theo Economist (`01` §18.4, §18.3.7), phán quyết sư phạm theo Giảng viên, **chỉ `AccountCode` có trong spec §6.1**.

### 20.8. Event stream — schema, ID, versioning, snapshot + delta, replay (DEC-134; đáp REQ-TL-04)

#### 20.8.1. ID ổn định, thứ tự và phiên bản

| Khái niệm | Kiểu | Quy tắc |
| :--- | :--- | :--- |
| `streetId` | `ushort` | Từ file layout (§20.11), **không đổi** khi sửa layout (id chỉ thêm, không tái dùng) |
| `storefrontId`, `lotId`, `nodeId` | `ushort` | Idem — client và Sim dùng chung bảng id từ cùng `layoutHash` |
| `agentId` | `uint` | Bộ đếm tăng đơn điệu của shard; **không tái dùng**; lưu trong snapshot nên **không đổi qua restart/replay**; `0` = "không có agent" (sự cố, gộp) |
| `ticketId`, `incidentId` | `uint` | Cùng loại bộ đếm shard (đơn hàng nhận diện bằng `{storefrontId}-{dayIndex}-{agentId}`, không có bộ đếm `orderSeq`) |
| `seq` | `ulong` | **Theo `Street`**, tăng đơn điệu **liên tục không lỗ** (BA BR-052); lưu trong snapshot (`NextEventSeq`); client phát hiện lỗ ⇒ `Resync` |
| `tick`, `sec` | `int`, `byte` | `tick` = Economy Tick; `sec ∈ [0,59]` = giây trong tick (§20.3) |
| `schemaVersion` | `major.minor` | **minor** = thêm trường cuối mảng/thêm mã sự kiện mới (client cũ bỏ qua mã lạ & trường dư); **major** = đổi nghĩa/xóa ⇒ đổi subprotocol (`cp.street.v2`), server giữ phát `v1` song song ≥ 1 mốc |
| `rulesetVersion`, `layoutHash` | string, hex | Trong `Hello`/`Snapshot`; replay/viewer từ chối nếu lệch (`RulesetMismatchException`, `LayoutMismatchException` — đúng tinh thần §3.5.3) |

#### 20.8.2. Danh mục sự kiện v1 (mã `u16` ổn định; **không đổi mã đã phát hành**)

Dạng wire (§20.8.3): `[code, sec, agentId, ...args, [nodePath]?]` — `args` có **0..6** phần tử (số đối số là một phần của sự kiện), `nodePath` là mảng `nodeId` biến độ dài (chỉ `Spawned`/`Walk`); `sec` = giây trong tick `[0,59]`. Trong code: `SimEvent.Create(seq, code, sec, agentId, args, nodePath)` (v0.11.2). Cột **Kênh**: `P` = public (mọi người xem phố), `O` = owner (chỉ chủ quán, mã ≥ 100, *bổ sung* chứ không thay sự kiện public), `N` = **non-sim** (do host phát sau I/O, không vào `StateHash`/`EventLogHash`). Cột **Slice** = bước S đầu tiên cần (§20.13).

| Mã | Tên (= `CustomerJourneyEvent.type` §7.6) | `args` | Kênh | Slice | Ghi chú |
| :-: | :--- | :--- | :-: | :-: | :--- |
| 1 | `Spawned` | `appearanceSeed, persona, speedCmPerSec, [nodePath]` | P | VS1.3 | Mang **toàn bộ tuyến đi** tới cửa quán đã chọn (hoặc tới nút thoát nếu không vào quán nào); `StoreDecision` (mã 3) phát **cùng giây** — quyết định MNL rút lúc spawn (Eco 18.2); client nội suy, không chờ cập nhật |
| 2 | `Walk` | `speedCmPerSec, [nodePath]` | P | VS1.3 | Đổi tuyến (vào cửa, tới bàn, ra phố); `t0 = tick*60+sec` |
| 3 | `StoreDecision` | `storefrontId, outcome(0=PassBy,1=Enter), reasonCode` | P | VS1.3 | `reasonCode` bắt buộc khi `PassBy` (US-099 AC2) |
| 4 | `JoinedQueue` | `storefrontId, stationId, queueLenAfter` | P | VS1.3 | Vị trí xếp hàng suy từ thứ tự sự kiện. **v0.11.4 (BUG-014):** `stationId = 0` = **chưa gán quầy** (quầy chỉ biết khi server rảnh, không có sự kiện `CashierFree`); số quầy báo ở `OrderPlaced.stationId`. `queueLenAfter` = số người trong hàng gồm chính mình **trước** khi server kéo đầu hàng |
| 5 | `BalkedAtDoor` | `storefrontId, queueLen, reasonCode` | P | VS1.3 | `QueueTooLong` (rồi tìm lại ≤ 1 lần, §20.2) |
| 6 | `BalkedInQueue` | `storefrontId, reasonCode, waitedSec` | P | VS1.5 | `WaitedTooLong`/`OutOfStock` |
| 7 | `OrderPlaced` | `storefrontId, ticketId, channel, itemCode, stationId` | P | VS1.3 | Không có giá (giá ở mã 101). **v0.11.4:** thêm `stationId` (1-based, minor: thêm trường cuối). Combined: `PrepStarted` (mã 8) phát **cùng giây** |
| 8 | `PrepStarted` | `storefrontId, ticketId` | P | VS1.5 | Nhân viên "thấy đang làm". **v0.11.5 (đã phát):** = `DequeueNext` của `KitchenQueue` — Combined: cùng giây `OrderPlaced`; Split: khi có slot bếp rảnh (có thể sau `OrderPlaced`) |
| 9 | `PrepCompleted` | `storefrontId, ticketId` | P | VS1.5 | |
| 10 | `Served` | `storefrontId, ticketId` | P | VS1.3 | |
| 11 | `PaymentStarted` | `storefrontId, method` | P | VS1.3 | `method` hiện biểu tượng (US-100 AC4) |
| 12 | `PaymentCompleted` | `storefrontId, method` | P | VS1.3 | **Không có số tiền** ở kênh public (BR-050) |
| 13 | `PaymentFailedExit` | `storefrontId, method, reasonCode` | P | VS3.1 | `INC-03` (thanh toán lỗi, canonical `06` §2) |
| 14 | `AbandonedWaiting` | `storefrontId, ticketId, reasonCode, waitedSec` | P | VS1.5 | |
| 15 | `Seated` | `storefrontId, seatId` | P | VS1.3 | |
| 16 | `LeftStore` | `storefrontId, emotion` | P | VS1.3 | |
| 17 | `PassedBy` | `storefrontId, reasonCode, count` | P | VS2.1 | Chỉ cho `Mode=Batch` (`agentId=0`) |
| 18 | `Despawned` | `outcome` | P | VS1.3 | Đúng 1 lần/agent |
| 19 | `WaitingSeat` | `storefrontId` | P | VS1.3 | **Mới v0.11.4:** dine-in tới cửa hết ghế và không đổi mang đi ⇒ vào hàng chờ ghế (trong đồng hồ kiên nhẫn, Eco 18.9.2); client bỏ khách khỏi hàng gọi món tại sự kiện này |
| 20 | `IncidentStarted` | `incidentId, defCode, scope, storefrontId, severity, durationTicks` | P | VS1.5 | `agentId=0`. **v0.11.5 (đã phát):** `defCode` = số INC-xx (1 = QUEUE_WALKOUT, 4 = SURGE), `scope` 0 Store / 1 Street, `storefrontId` 0 = cả phố, `severity` 1..3 (C1..C3), `durationTicks` = `responseWindowTicks` của INC-01 (30) / thời lượng hiệu lực của INC-04. Thẻ "pull": client chỉ đọc **tên + biểu tượng + đồng hồ đếm ngược** từ đây (`startTick + durationTicks − tick`) |
| 22 | `IncidentResolved` | `incidentId, resolution(Player/Auto/Expired)` | P | VS1.5 | `agentId=0`. **v0.11.5 (đã phát):** `resolution` 1 Player / 2 Auto / 3 Expired (§20.8.2a, §20.7) |
| 23 | `StorefrontState` | `storefrontId, openState, nextToggleTick` | P | VS1.3 | Mở/đóng cửa; **v0.11.4:** thêm `nextToggleTick` (tick tuyệt đối Sim đã tính, `-1` = không đổi) để HUD hiện "mở cửa sau X" bằng phép trừ hai số nguyên, không tự suy luật lịch. Phát 1 lần ở tick đầu (trạng thái hiện tại) và tại mỗi lần đổi |
| 24 | `PeriodChanged` | `day, period(0=Sáng,1=Trưa,2=Chiều,3=Tối)` | P | VS1.1 | `agentId=0`; sec 0 của tick đầu buổi mới; **sự thật Sim** (vào hash), chỉ để client kích hoạt chuyển cảnh — buổi hiện tại luôn lấy từ `clk` (§20.4A) |
| 25 | `ShiftChanged` | `storefrontId, staffOnDuty` | P | VS1.3 | Đổi ca đúng giây; số nhân viên trực là thứ nhìn thấy được. **v0.11.5:** cũng phát khi "gọi thêm nhân viên" có hiệu lực / hết giờ (`staffOnDuty` 1 → 2 → 1); Split: `staffOnDuty` = số quầy + số slot bếp |
| 26 | `IncidentUpdated` | `incidentId, bottleneck, severity` | P | VS1.5 | **MÃ MỚI v0.11.5 (cuối bảng; minor: thêm mã).** `agentId=0`. Phát ngay sau `IncidentStarted` (cùng giây) và mỗi khi `bottleneck`/`severity` đổi; `IncidentStarted` đã đủ 6 đối số tối đa nên không thể thêm trường cuối. Client vẽ vòng đệm nhấp 1 Hz quanh trạm `bottleneck` |
| 30/31 | `ShipperArrived/PickedUp` | `storefrontId, ticketId` | P | VS4.1 | Delivery, dành chỗ |
| 101 | `OrderPlaced+` | `priceMinor, currency` | O | VS1.6 | Giá khóa tại tick đặt |
| 111 | `PaymentCompleted+` | `amountMinor, currency` | O | VS1.6 | Số tiền "bay lên" lấy từ đây |
| 108 | `PrepStarted+` | `slotIndex, pendingAfter` | O | VS1.5 | Chi tiết bếp nội bộ |
| 120 | `IncidentImpact` | `incidentId, cmLossMinor, costMinor` | O | VS1.7 | Bản sao tham chiếu từ KPI/Ledger (không là nguồn) |
| 130 | `LedgerPostingConfirmed` | `entryCount` | O,**N** | VS1.6 | Sau khi flush Ledger thành công |
| 125 | `ShiftChanged+` | `storefrontId, kitchenSlots, orderStations` | O | VS1.3 | Công suất nội bộ (không public) |
| 140 | `DayReconciled` | `dayIndex, flagBits` | O | VS1.6 | Kết quả §20.5.1 (cờ "Lệch đối chiếu") |

**[v0.11.7] Mã owner 101/111/130/140 chưa phát ở VS1.6 (quyết định Tech Lead):** phát chúng vào log Sim sẽ đổi `EventLogHash` của mọi golden và buộc client công khai thấy "lỗ" `seq` (reducer JS báo `ClientDesync` khi `seq` không liên tục) — cần tách kênh public/owner (đánh số `seq` theo kênh hoặc lọc ở Gateway) trước. Ở VS1.6 nguồn sự thật tiền là `PendingFnbSale` (giá khóa) → Ledger; A-2 đối chiếu `Σ giá khóa = doanh thu DailyChannelReportReader`. **Phương án B** (nếu BA/QA cần mã 111 sớm): phát 101/111 ở kênh owner do host sinh sau tick (cột N, ngoài hash) từ `PendingFnbSale`. Đề xuất gộp vào VS1.8.

`TickSummary` (đi kèm **mỗi frame**, không phải sự kiện) cùng `clk` (§20.4A): `{clk:{d,m,p}, active, batchPassed, ambientMilli, stores:[[storefrontId, orderQueueLen, inPrep, pendingPrep, seated]]}` — nguồn **duy nhất** cho các số HUD cấp quán (BR-047: HUD không đếm model 3D).

#### 20.8.3. Định dạng truyền (wire) và tính tất định

* **MVP: JSON, mảng theo sự kiện** (gọn ~40 byte/sự kiện, gỡ lỗi bằng mắt, không cần thư viện — hợp §1.3b "không npm/build tooling"); toàn bộ số là **số nguyên** (không có float ⇒ không có vấn đề định dạng số giữa C#/JS). Tiền (`priceMinor`, `amountMinor`) là số nguyên JSON; VND ≪ 2^53 nên `Number` JS an toàn, nhưng **client cấm cộng/trừ tiền** (§20.10 rào chắn #3). **Phương án B:** subprotocol `cp.street.v1+msgpack` (MessagePack-CSharp đã chốt ở §1.4) khi băng thông/CPU parse thành vấn đề — đàm phán qua `Sec-WebSocket-Protocol`, schema logic không đổi.
* **Băm chuỗi sự kiện (golden master):** `StreetEventLogHash(T) = FNV1a64(StreetEventLogHash(T-1) ‖ canonicalBytes(events của T))`, trong đó `canonicalBytes` là **mã hóa nhị phân cố định, little-endian** (v0.11.2, BUG-009): `u32 SchemaTag("ELH1"), u64 previousHash, u32 eventCount`, rồi mỗi sự kiện `u64 seq, u16 code, u8 sec, u32 agentId, u8 argCount, i64×argCount, u16 pathLen, u16×pathLen` — *không* phải chuỗi JSON ⇒ hash không phụ thuộc cách in JSON. **`seq` VÀO hash** (R1 §20.8.6 đòi tái sinh đúng `seq`; BR-052 "liên tục không lỗ" — nếu `seq` nằm ngoài hash thì trùng/lệch `seq` chỉ lộ qua `NextEventSeq` tổng); `argCount`, `pathLen`, `eventCount` được băm để hai chuỗi khác cấu trúc không thể trùng byte. Đổi định dạng ⇒ đổi golden + bump `SchemaTag`. Sự kiện `N` (non-sim) không vào hash.

Ví dụ frame `Delta` (rút gọn):

```json
{"v":1,"k":"d","street":1,"tick":53210,"clk":{"d":36,"m":1370,"p":3},"seq":[88120,88123],
 "ev":[[1,3,4411,2891772,2,140,[0,1,2,3]],
       [3,3,4411,2,1,0],
       [4,44,4411,2,1,3]],
 "sum":{"a":37,"b":0,"amb":2112,"s":[[2,3,1,0,6]]}}
```

**Định dạng frame CHỐT (v0.11.4, đóng BUG-013 của QA VS1.2/1.3) — dùng chung cho WebSocket, REST `events?afterSeq`, replay file `*.events.jsonl` và golden:**

| Khung | Dạng (JSON một dòng, số nguyên thuần, khóa **đúng tên này**) |
| :--- | :--- |
| `hello` | `{"v":1,"k":"hello","street":1,"worldSeed":..,"layoutHash":"..","rulesetVersion":"..","tick":T0,"periodPolicy":[300,660,840,1080]}` (§20.4A: `periodPolicy` chỉ để hiển thị nhãn buổi kế) |
| `d` (Delta) | `{"v":1,"k":"d","street":1,"tick":T,"clk":{"d":D,"m":M,"p":P},"seq":[từ,đến],"h":"<EventLogHash hex 16>","ev":[[code,sec,agentId,...args,[nodePath]?]...],"sum":{...}}` — khóa `tick` (**không** `t`); **mọi tick đều có frame** (kể cả không sự kiện: `"seq":[]`, `"ev":[]`) để client luôn biết giờ chính thức; `seq` = [seq đầu, seq cuối] của các sự kiện trong frame, liên tục không lỗ qua các frame (client phát hiện lỗ ⇒ `Resync`); `h` = `EventLogHash` sau tick (kiểm/golden, thêm vào mẫu §20.8.3) |
| `sum` | `{"a":<agent đang sống>,"b":<khách Batch gộp, 0 ở VS1>,"amb":<ambientMilli>,"s":[[storefrontId,orderQueueLen,inPrep,pendingPrep,seated],...]}` — `orderQueueLen` = số người **nhìn thấy** trong hàng gọi món **gồm cả người đang ở quầy** (đầu hàng); `inPrep` = số khách `WaitingPrep`; `pendingPrep` = vé chưa `PrepStarted` (0 với bếp giả); `seated` = số khách `Seated` |
| `end` | `{"k":"end","lastTick":..,"stateHash":"..","eventLogHash":"..","events":N}` (chỉ ở file replay) |
| Snapshot (chuẩn tắc) | `{"v":1,"k":"s","tick":T,"clk":{...},"seq":<lastSeq>,"eventLogHash":"..","layoutHash":"..","agents":[[agentId,appearanceSeed,persona,state,storefrontId,ticketId,speed,{"t0":<giây tuyệt đối>,"p":[nodePath]},seatId]...],"storefronts":[[storefrontId,openNow,staffOnDuty,nextToggleTick,[orderQueue agentIds, đầu = ở quầy],inPrep,seated]...],"incidents":[[incidentId,defCode,storefrontId,startTick,durationTicks,severity,bottleneck]...],"sum":{...}}` — agent sắp theo `agentId`, quán theo `storefrontId`, sự cố theo `incidentId` (**`incidents` thêm ở v0.11.5**, giữa `storefronts` và `sum`; không có tiền, BR-050); `walk` = **đoạn đi hiện tại** (`Spawned`/`Walk` cuối) |

*Trạng thái nhìn được trong Snapshot (`state`):* `1` Walking (gồm AtDoor) · `3` đang trong hàng gọi món (QueuedOrder **và** Ordering — không có sự kiện `CashierFree`) · `5` WaitingSeat · `6` WaitingPrep · `7` Seated · `8` Paying · `9` Leaving; `seatId` chỉ ≠ 0 khi `state = 7`. Quy tắc reducer (sự kiện → state): `Spawned`→1; `StoreDecision{Enter}`→gán quán; `StoreDecision{PassBy}`/`BalkedAtDoor`/`BalkedInQueue`/`AbandonedWaiting`/`PaymentFailedExit`/`LeftStore`→9 (bỏ khỏi hàng nếu có); `JoinedQueue`→3 (+ vào hàng); `WaitingSeat`→5 (ra khỏi hàng); `OrderPlaced`→6 (ra khỏi hàng, gán `ticketId`); `PaymentStarted`→8; `Seated`→7 (+ `seatId`); `Despawned`→xóa; **(v0.11.5)** `IncidentStarted`→thêm vào `incidents` (`startTick` = tick của frame), `IncidentUpdated`→cập nhật `bottleneck`/`severity`, `IncidentResolved`→xóa; `OrderPlaced` vẫn → 6 (kể cả Split khi vé còn chờ bếp). Golden: `tests/golden/street/slice1.events.jsonl` (frame) + `slice1.snapshots.jsonl` (FNV-1a 64 của snapshot chuẩn tắc **mỗi tick** + keyframe đầy đủ mỗi 30 tick) — cả C# và JS đọc cùng file; **v0.11.5 thêm** `inc01.*` (kịch bản INC-01 "không làm gì") và `inc01_staff.*` (cùng seed, người chơi gọi thêm nhân viên). **v0.11.6 (VS1.5B) sinh lại có chủ ý:** `inc01.*` = fixture **F2**, hạt giống 130, INC-01 tick 953 → 1003, `rulesetVersion` **`vs1.5b-s`**; `inc01_staff.*` gọi thêm nhân viên lúc tick **959** (= start + 6) ⇒ kết thúc tick 969; `slice1.*` dùng `vs1.5b-d` (sự kiện/snapshot không đổi; chỉ `hello.rulesetVersion` và `end.stateHash` đổi vì `StreetState` STS4). **[v0.11.7, VS1.6]** cả 3 golden: `rulesetVersion` → `vs1.6-d` / `vs1.6-s`, `end.stateHash` đổi vì **STS5** (giá khóa): slice1 `87342356005d4529`, inc01 `3de22858b5e0c3ef`, inc01_staff `a4da8222c958a352`; mọi dòng sự kiện, `h` từng tick, `eventLogHash` và file snapshot **giống từng byte** (hành vi không đổi).

**Bảng mã số CHỐT (§20.8.2a, v0.11.4; đóng spec gap #2 của QA — client dùng đúng bảng này):**

| Trường | Mã | Ý nghĩa |
| :--- | :-: | :--- |
| `reasonCode` | 0 / 1 / 2 / 3 / 4 / 5 / 6 / 7 / 8 | `None` / `PriceTooHigh` / `QueueTooLong` / `OutOfStock` / `NotInterested` / `CompetitorPreferred` / `StoreClosed` / `WaitedTooLong` (hết kiên nhẫn ở hàng/quầy/bếp) / `NoSeat` (hết kiên nhẫn khi chờ ghế). `StoreDecision{PassBy}`: `NotInterested` mặc định (khách rút "không vào quán nào"); `StoreClosed` nếu **mọi** quán bị loại và ít nhất một quán đóng/hết giờ nhận đơn; `PriceTooHigh` nếu mọi quán bị loại chỉ vì giá |
| `channel` | 0 / 1 / 2 | `DineIn` / `Takeaway` / `Delivery` (khớp `OrderChannel`) |
| `method` | 0 / 1 / 2 | `Cash` / `QR` / `Card` (Eco 18.3.4: 45/44/11%) |
| `emotion` (`LeftStore`) | 0..10.000 | **điểm hài lòng `r_i` theo bps** (Eco 18.2(d): `0,80 − 0,5·max(0, w − 0,5)`, `w = W_trước_PrepStarted / T_i`; bỏ về = 0,10 nhưng chỉ phát cho khách `Completed`). Ngưỡng hiển thị do Designer (`--pos` ≥ 7.000, `--warn` 4.000–6.999, `--neg` < 4.000) |
| `Despawned.outcome` | 1..6 | `Completed` / `PassedBy` / `BalkedAtDoor` / `BalkedInQueue` / `AbandonedWaiting` / `PaymentFailedExit` (0 = chưa kết thúc, không phát) |
| `StoreDecision.outcome` | 0 / 1 | `PassBy` / `Enter` |
| `openState` | 0 / 1 | đóng / mở |
| `persona` | 0..4 | Eco 2.8: 0 SV tiết kiệm · 1 SV "sống ảo" · 2 NV văn phòng · 3 dân cư/gia đình · 4 vãng lai (Designer §3.1: 0,1→C2 · 2→C1 · 3→C4 · 4→C3) |
| `itemCode` | 1 | mã món đại diện của fixture `[GIA DINH]` |
| `stationId` | 0 / 1.. | `0` ở `JoinedQueue` (chưa gán); 1-based ở `OrderPlaced` |
| `incident.defCode` | 1 / 4 | số INC-xx canonical (`06` §2.2): 1 `QUEUE_WALKOUT`, 4 `SURGE` (còn lại VS2+) — **v0.11.5** |
| `incident.scope` | 0 / 1 | Store / Street (`storefrontId = 0` khi Street) |
| `incident.severity` | 1 / 2 / 3 | C1 nhẹ / C2 vừa (cờ sự cố) / C3 nặng (Designer §5.1) |
| `IncidentResolved.resolution` | 1 / 2 / 3 | Player (đã phản hồi) / Auto (hết cửa sổ, mặc định "không làm gì") / Expired (hết hiệu lực trước quyết định, hoặc quán đóng) |
| `IncidentUpdated.bottleneck` | 0..4 | 0 (cả phố) / 1 Quầy gọi / 2 Bếp / 3 Thanh toán / 4 Giao nhận |

#### 20.8.4. Hai kênh `public` / `owner` — lọc theo quyền (R8, BR-050)

Quán của người chơi A **không được** lộ cho người chơi B: doanh thu, giá nội bộ, mã đơn, độ sâu hàng đợi bếp, ngưỡng nội bộ. Giải pháp: frame public **không bao giờ chứa** mã ≥ 100; frame owner chỉ chứa mã ≥ 100 của **đúng company** (kênh `street:{id}:co:{companyId}`). Client đăng ký public + các kênh owner mà `Auth` cho phép; Gateway **kiểm quyền lúc subscribe** và tại mọi frame owner (kiểm `companyId` ∈ claim). Test fuzz (như M-35): phát 10.000 frame, khẳng định **không byte nào** mã ≥ 100 của company khác xuất hiện ở socket không có quyền. **Điểm cần BA/Economist xác nhận:** *hàng đợi và đếm khách nhìn thấy từ ngoài* là public (đúng BA §7.6 `visibleQueueLength`); tổng khách/ngày/quán KHÔNG public (BR-050) — vì client có thể tự đếm `StoreDecision{Enter}`+`Despawned` từ stream public, mức "lộ" thực tế = số khách đo bằng mắt, và **đây là chủ ý thiết kế** (trong đời thực người đứng trên phố đếm được); không lộ tiền.

#### 20.8.5. Snapshot + delta, reducer, kiểm chứng

| Khái niệm | Quy tắc |
| :--- | :--- |
| **Snapshot** | `{tick, clk:{d,m,p}, seq (= NextEventSeq−1), eventLogHash, layoutHash, agents[], storefronts[] (gồm `openNow`, `nextToggleTick`, hàng đợi, số trực ca), incidents[], sum}`; mỗi agent: `[agentId, appearanceSeed, persona, state, storefrontId, ticketId, speed, walk:{t0,[nodePath]}\|null, seatId]` — đủ để client **dựng lại vị trí tại mọi thời điểm** từ `(nodePath, t0, speed)` mà không cần lịch sử. Kích thước tối đa §20.12 (≈ 4–9 KB thô ở 65–150 agent) |
| **Keyframe** | Host dựng snapshot mỗi **30 tick** (5 phút thực ở Live) và khi có yêu cầu; lưu Redis `street:{id}:snap` (`SET` kèm `seq`) |
| **Delta** | Frame mỗi tick: `[seqFrom, seqTo]` liên tục. Client áp bằng **reducer thuần** `(state, event) → state` |
| **Resume** | Client gửi `lastSeq`. Khoảng trễ ≤ `MaxResumeTicks = 30` ⇒ server phát các delta còn thiếu từ Redis Stream (`XRANGE`); xa hơn ⇒ `Snapshot` mới + `TickSummary` tóm tắt khoảng bị bỏ (BA BR-052 "snapshot đầy đủ + bản tóm tắt"). *Phản biện nhỏ với BR-052 (N = 1 ngày game):* Redis Stream vẫn **giữ 1 ngày game (1.440 tick ≈ 1–3 MB/phố)** làm nguồn cho replay (§20.8.6) nhưng **resume bằng delta chỉ ≤ 30 tick** — gửi lại 1.440 tick (≈ 1–3 MB) vi phạm ngân sách đỉnh §8.2 (40 KB/s); snapshot ~4 KB nén rẻ hơn 2 bậc độ lớn |
| **Bất biến kiểm chứng** | **P-SNAP:** `Fold(Snapshot(t0), Deltas(t0→t1)) ≡ Snapshot(t1)` (so JSON chuẩn tắc sắp theo `agentId`) — property test **10.000 bước** (cùng tiêu chí M-35 §4.2b) ở C# bằng `StreetViewReducer` tham chiếu; JS có **bộ vector chung** `tests/golden/street/*.jsonl` (cả hai phía đọc cùng file, so cùng kết quả cuối). Kiểm JS bằng Node nếu có; chưa có Node trên máy ⇒ trang `street-selftest.html` chạy trong trình duyệt (không cần cài thêm) |
| **Tự kiểm ở client** | Mỗi frame có `sum`; reducer so số liệu của chính nó (số agent, độ dài hàng) với `sum`; lệch ⇒ gửi `Resync` + telemetry `ClientDesync` (chế độ dev: ném lỗi lên màn hình) |

#### 20.8.6. Lưu giữ & replay (đáp REQ-TL-04 "retention log và snapshot cho replay"; BA BR-054, US-110)

| Lớp lưu trữ | Nội dung | Nơi | Giữ bao lâu | Ước lượng kích thước `[ƯỚC LƯỢNG]` |
| :--- | :--- | :--- | :--- | :--- |
| **Redis Stream** (đệm resume/replay ngắn) | Frame mỗi tick | Redis 7 `XADD street:{id}:frames MAXLEN ~ 1440` | 1 ngày game (4 giờ thực ở Live) | ≈ 0,75 KB/tick ở đỉnh (trung bình ngày thấp hơn) → ≤ 1,1 MB; stress ≈ 2,2 KB/tick → ≤ 3,2 MB mỗi phố (§20.12) |
| **Snapshot keyframe** | Snapshot mỗi 30 tick | Redis key + snapshot shard §3.5.2 (mỗi ngày game, đĩa) | Ring 48 keyframe (= 1 ngày) + snapshot ngày | ≤ 24 KB thô/keyframe |
| **Journey event store** (nguồn của "xem lại hành trình" US-101, đối chiếu BR-048 sau ngày) | Mọi `CustomerJourneyEvent` (kênh public + owner) | **TimescaleDB hypertable** `customer_journey_event` (partition theo `day_index`), ghi **write-behind theo lô mỗi 10 tick** từ outbox (không trong tick) | **≥ 7 ngày game chi tiết** (BA US-101 AC5), sau đó nén/gộp thống kê | ~10.000 sự kiện/ngày/phố (≈ 800 intent × ~12 sự kiện) × ~110 B ≈ **1,1 MB/ngày** ⇒ 7,7 MB/7 ngày/phố; 180 ngày ≈ 200 MB trước nén (nén Timescale ≥ 5×) |
| **File replay QA** | `.street.jsonl` (hash + frame) | `tests/golden/street/`, object storage (§1.4) cho bundle bug report | Vĩnh viễn (golden) | KB–MB |

**[Mặc định BA O-4, `06` §5, có hiệu lực cho tới khi chủ dự án nói khác]** bản rút gọn "Xem lại 60 giây" (chỉ đọc, quán của mình, online + tập lái) **lên VS3**: bộ đệm khung phục vụ replay ngắn nâng từ 30 lên **60 tick** (Redis Stream 1 ngày game đã đủ); tua đầy đủ + fork (US-110) vẫn VS4.

**Ba loại replay (BR-054: chỉ đọc, tất định):** **R1 Replay mô phỏng** = `Snapshot(t0)` + Command Journal (§3.5) ⇒ chạy headless ⇒ tái tạo **cùng** chuỗi sự kiện, so `eventLogHash` từng tick (golden). Tính chất quan trọng: **resume-sau-sự-cố** — shard chết giữa chừng, khởi động lại từ snapshot + WAL lệnh ⇒ các tick đã phát được **tái sinh y hệt** (cùng `seq`), nên client đã thấy `seq` nào thì nhận lại đúng sự kiện đó (dedupe theo `seq`). **R2 Replay trình diễn** = phát lại frame từ Journey store/`.street.jsonl` vào client ở chế độ chỉ-đọc (cửa sổ tập lái 1.440 tick, online 60 tick quán của mình — BR-054); **không** gọi vào Sim, không ghi Ledger. **R3 Fork What-If** = chạy `WhatIfSandbox` trên **bản sao** state (Could, BA US-110), không đụng stream chính.

### 20.9. Giao thức WebSocket, nơi giữ kết nối, nhiều client cùng xem 1 shard (DEC-135)

**Quyết định nơi giữ kết nối:** **Gateway (Presentation) giữ WebSocket**, không phải SimHost. Lý do: (1) SimHost là single-thread tick, stateful, 1 shard (D-08) — gắn hàng chục socket vào đó trộn I/O mạng với tick nóng và làm lộ SimHost ra Internet; (2) Gateway đã stateless, scale ngang, đã có CORS/auth/rate-limit (§1.4); (3) đúng DEC-093: Realtime & Notification là thuần fan-out tách khỏi tick. **Cái giá:** thêm 1 hop (SimHost → Redis → Gateway ≈ vài ms) — vô nghĩa so với nhịp tick 10 s.

```mermaid
flowchart LR
    SIM["SimHost: StreetEngine (tick)"] -->|"EventBuffer bat bien sau tick"| PUB["StreetFramePublisher (thread I/O, queue co gioi han)"]
    PUB -->|"PUBLISH 1 lan/tick/street"| R[("Redis 7")]
    PUB -->|"SET snap moi 30 tick; XADD frames MAXLEN 1440"| R
    R -->|"SUBSCRIBE street:id:public, street:id:co:companyId"| GWA["Gateway A"]
    R --> GWB["Gateway B"]
    GWA --> C1["Client 1"]
    GWA --> C2["Client 2"]
    GWB --> C3["Client 3"]
```

**Nhiều client cùng xem 1 shard (đáp "cách khi nhiều client"):**

| Vấn đề | Cách xử lý |
| :--- | :--- |
| Chi phí phía SimHost | **O(1) theo số người xem**: publish đúng 1 frame public + ≤ 1 frame owner/company mỗi tick, kể cả 60 client (chủ ý: SimHost không biết ai đang xem — cũng là điều kiện của `INV-STREET-OBS`) |
| Fan-out | Mỗi Gateway chỉ `SUBSCRIBE` các kênh phố có ≥ 1 socket cục bộ (huỷ khi socket cuối đóng); ghi **cùng một `byte[]`** (đã serialize 1 lần ở host) cho N socket — không serialize lại theo client; chỉ frame owner là per-company |
| Client mới/quay lại | Gateway đọc `snap` gần nhất + `XRANGE` các frame sau `snap.seq` ⇒ gửi `Snapshot` rồi `Delta` ⇒ client đồng bộ không cần hỏi SimHost |
| Client chậm | Mỗi socket có hàng gửi giới hạn (64 frame). Tràn ⇒ **không** bỏ frame lẻ (làm hỏng reducer): đánh dấu `NeedsResync`, bỏ hàng, gửi `Resync` + `Snapshot` ở cơ hội sau. Socket vẫn chậm sau 3 lần ⇒ đóng (`Bye{reason=SlowConsumer}`) |
| Redis chết | SimHost **không bao giờ chờ Redis** (publisher ở thread I/O riêng, hàng đợi giới hạn, rớt khi đầy + đếm). Khi Redis hồi phục client thấy lỗ `seq` ⇒ `Resync`. Tick không bị ảnh hưởng (INV-TIME-02) |
| Gateway chết | Client tự nối lại (backoff có jitter), gửi `Resume{lastSeq}`; stateless nên instance khác nhận |
| SimHost restart | Replay tất định từ snapshot+WAL (§20.8.6 R1) ⇒ cùng `seq`; client `Resume` thành công nếu trong 30 tick, không thì `Snapshot` |

**Giao thức (subprotocol `cp.street.v1+json`; mọi message JSON một dòng):**

| Hướng | Message | Nội dung chính |
| :--- | :--- | :--- |
| S→C | `Hello` | `proto, schemaVersion, rulesetVersion, layoutHash, streetId, shardEpochUnixMs, tickDurationMs, tick, serverUnixMs, mode, periodPolicy(startMinutes[4])` — đủ để client tính đồng hồ trình diễn (§20.10; hàm `tick→thời gian` chỉ phụ thuộc `shardEpoch` và `REAL_SECONDS_PER_TICK`, INV-TIME-02) |
| C→S | `Subscribe` | `mode ∈ {live, observe, timelapse}`, `resumeSeq?`, `owner:[companyId...]` (Gateway kiểm quyền) |
| S→C | `Snapshot` / `Delta` | §20.8.5 |
| S→C | `TimeScale` | `fromTick, tickDurationMs` — tập lái đổi tốc độ (client neo lại đồng hồ) |
| S→C | `Resync` | `reason ∈ {SeqGap, SlowConsumer, ServerRestart}` — client bỏ state, chờ `Snapshot` |
| C↔S | `Ping`/`Pong` | Mỗi 30 s; Gateway đo RTT/2 ⇒ `clockOffsetMs` |
| S→C | `Bye` | `reason` |

**Lệnh người chơi (đòn bẩy) KHÔNG đi qua socket này ở v1** — vẫn qua REST/gRPC theo §7.2 (`CommandAck`, `idempotencyKey`) để giữ **một** đường ghi duy nhất, validate duy nhất (BR-055). Phương án B: nhận lệnh qua WS khi cần giảm độ trễ — chưa cần ở nhịp 10 s.

**Xác thực:** trình duyệt không đặt được header cho WebSocket ⇒ `POST /auth/ws-ticket` (REST, có JWT) trả **vé 1 lần dùng, TTL 60 s** (Redis) đưa vào `?ticket=`. Ở lát cắt (localhost, CORS dev như v0.10) **chưa có auth** — ghi rõ là rủi ro đã biết, không được mở ra mạng.

**Hạ tầng web tối thiểu (làm trước, không cần Redis/WebSocket) — đáp gợi ý của BA (REQ-TL-04):** Gateway thêm `GET /streets/{id}/snapshot` và `GET /streets/{id}/events?afterSeq=&limit=` (public) + `GET /streets/{id}/events/owner?...`; client **polling mỗi 1 s** — ở nhịp 10 s/tick đây là ~1 request/giây/client, hoàn toàn khả thi cho lát cắt ≤ 5 client. Cùng schema, cùng reducer; chuyển sang WebSocket chỉ là đổi *đường vận chuyển* (VS1.8), không đổi cảnh. `src/CapitalPulse.Gateway` hiện chỉ có 3 endpoint REST (xem `Program.cs`), chạy mỗi request tạo `CompanyRuntime` — Street cần **`StreetSimHost` (BackgroundService, sống lâu)**: ở lát cắt đặt **trong tiến trình Gateway** (dev composition, `IStreetFrameBus` bản in-memory); tách thành tiến trình SimHost riêng + Redis ở VS3.1 khi cần — đúng đường đi DEC-093 (đổi Infrastructure, không đổi Domain/Application).

### 20.10. Nội suy trình diễn — server phát ý định + lịch, client vẽ lại (DEC-104/137/141)

**Nguyên tắc.** Server phát theo tick (1 phút game / 10 s thực ở Live) nhưng agent thật sự di chuyển ~2,4 phút game qua phố; client phải **nội suy** để thấy chuyển động liên tục. Thiết kế để việc nội suy **không cần thông tin nào ngoài sự kiện**: Sim phát `(nodePath, t0, speed)`; vị trí tại mọi thời điểm `t` là hàm thuần `pos(t) = pointAt(path, min(len, speed × (t − t0)))` do client tính bằng `float` (Presentation được phép float, §3.4.2). **Server không bao giờ nhận vị trí từ client** và Sim không có vị trí liên tục.

**1. Đồng hồ trình diễn (`presentationClock.js`, module duy nhất được chạm đồng hồ máy):**

| Thành phần | Quy tắc |
| :--- | :--- |
| Neo | Từ `Hello`: `shardEpochUnixMs`, `tickDurationMs`; ước lượng `clockOffsetMs` bằng `Ping/Pong` (RTT/2, trung vị 5 mẫu). `serverNowTick = (clientNow + offset − epoch) / tickDurationMs` — hàm tick↔thời gian của shard (INV-TIME-02) |
| Độ trễ | `presentationGameSec = 60 × (serverNowTick − 1) + phần dư`: **trình diễn luôn trễ 1 tick (10 s ở Live)** so với server (DEC-137). Lý do: server chỉ phát tick *T* sau khi xử lý xong giây `[60T, 60T+59]`; hiển thị tick *T* trong khoảng thực `[T, T+1]` bảo đảm dữ liệu **đã có mặt** trước khi cần vẽ. Phương án B (server phát trước / lookahead) bị loại: lệnh người chơi có thể đổi tương lai → phải hủy/phát lại |
| Tốc độ | `gameSecPerRealMs = 60 / tickDurationMs`; Live: 6 giây game / giây thực (hoạt cảnh đi bộ ở Live là **thời gian game × 6** — Designer 3D cách điệu chu kỳ bước, không dùng tốc độ người thật) |
| Kẹp | `presentationGameSec ≤ 60 × (lastCompleteTick + 1)`: không bao giờ vẽ vượt dữ liệu đã nhận; kẹt > 1 s ⇒ agent đứng yên + chỉ báo "đang đệm" (không ngoại suy chuyển động) |

**2. Dựng dòng thời gian mỗi agent từ sự kiện (reducer + timeline):** mỗi agent có danh sách đoạn `{t0, t1, kind, path|seat|queueSlot}`. `Spawned`/`Walk` tạo đoạn đi; `JoinedQueue` đặt agent vào mảng hàng của quán (`storefront.orderQueue`), **vị trí xếp hàng là hàm của chỉ số trong mảng** nên khi đầu hàng rời đi **không cần sự kiện cho từng người phía sau** (client tự dồn hàng, thời lượng dồn cách điệu cố định 400 ms); `Seated`/`LeftStore`/`Despawned` đóng đoạn. Thời điểm dồn hàng/đi vào quầy có giây chính xác từ `JoinedQueue`/`OrderPlaced`, nên cảnh khớp thứ tự sự kiện.

**3. Sự kiện đến muộn / mất đồng bộ:** (a) sự kiện đến sau khi `presentationGameSec` đã qua `t` của nó (mạng chậm > 1 tick): đặt agent về trạng thái đúng bằng **chuyển mờ ≤ 300 ms**, **không** viết lại lịch sử đã vẽ; (b) `|presentationGameSec − (60·lastTick)| > 3 tick` hoặc lỗ `seq` hoặc `sum` lệch ⇒ `Resync` (đợi `Snapshot`); (c) dữ liệu trùng `seq` bị bỏ, lệch thứ tự được sắp lại theo `seq`.

**4. Tạm dừng / tốc độ khác (đối chiếu DEC-108/117/118, BA US-109):**

| Tình huống | Hành vi client | Ghi chú |
| :--- | :--- | :--- |
| Người dùng *view-pause* (online) | Đóng băng `presentationGameSec`; vẫn nhận/áp frame vào reducer (state nền đúng); nhãn **"TẠM DỪNG XEM — thế giới vẫn chạy"** | Online không pause Sim (DEC-056/057) |
| Tiếp tục sau view-pause | Đuổi kịp ≤ 4× tới khi trễ ≤ 1 tick; nếu lỡ > `MaxCatchUpTicks = 6` (60 s thực Live) ⇒ `Snapshot` mới + mờ 1 s tới hiện tại + `TickSummary` tóm tắt khoảng bỏ | Khớp BR-052/US-109 |
| *Sim-pause* (tập lái) | Server không phát tick ⇒ `presentationGameSec` đứng yên tự nhiên; ánh sáng/hiệu ứng buổi đứng yên (§20.4A mục 6) | Nhãn "TẬP LÁI — ĐÃ DỪNG" khác "TẠM DỪNG XEM" |
| Đổi tốc độ tập lái | `TimeScale{fromTick, tickDurationMs}` ⇒ neo lại đồng hồ tại biên tick đó (tránh nhảy) | Tốc độ là tham số **trình diễn** (ai tính tick nhanh/chậm = Host tập lái) |
| Observe → Timelapse (`> 0,5 tick/s`) | Tắt lớp agent, hiện tóm tắt/hàng đợi/khách đếm; thoát Timelapse ⇒ `Snapshot` | Không cố nội suy ở tốc độ không đọc được (§20.12) |

**5. Rào chắn "hình ảnh không là nguồn sự thật" (DEC-104, BR-047) — mỗi rào có cách kiểm:**

| # | Rào chắn | Kiểm bằng |
| :-: | :--- | :--- |
| 1 | Client chỉ nhận **frame** (sự kiện/snapshot/tóm tắt); không có API nhận "kết quả" từ client | Gateway chỉ có endpoint đọc + endpoint lệnh (`CommandAck`); review |
| 2 | Duy nhất đường ghi: lệnh qua REST/gRPC §7.2 (validate như UI bảng, BR-055) | Test: gửi lệnh từ trang cảnh = từ trang bảng ⇒ cùng `CommandAck` |
| 3 | **Số tiền/đếm hiển thị lấy nguyên văn từ payload**; JS **cấm cộng/trừ/nhân tiền** (tiền là số nguyên JSON, chỉ `toLocaleString`); tổng là việc của Sim/ReadModel | Lint/grep thư mục `street/view/` cấm toán tử số học trên trường `*Minor` (tương đương `CP0003` cho JS); review |
| 4 | HUD cấp quán đọc `TickSummary`/ReadModel, **không** đếm số model 3D | Test: ẩn toàn bộ lớp agent ⇒ HUD không đổi |
| 5 | Tự kiểm: `sum` của frame vs state reducer; lệch ⇒ `Resync` + telemetry `ClientDesync` | Chế độ dev ném lỗi; test P-SNAP |
| 6 | Nội suy/animation không phản hồi về Sim; click chọn agent chỉ gửi `agentId` để xin hành trình | Không có route ghi vị trí |
| 7 | **Giờ/buổi game chỉ lấy từ `clk`** (§20.4A); cấm `Date`/`Intl.DateTimeFormat` suy giờ game | Test ghi đè `Date` +9 giờ ⇒ nhãn/ánh sáng không đổi (VS1.4/VS2.1) |
| 8 | Bất biến BR-047: cùng seed + lệnh ⇒ cùng `EventLogHash` và Ledger **bất kể cap hiển thị/tốc độ/camera/số người xem** | Test: chạy 1 ngày với 0 và 5 subscriber + các `MaxRenderedAgents` khác nhau ⇒ hash bằng nhau |
| 9 | **Avatar/camera không có bề mặt server** (DEC-151/157): không route, không trường frame/lệnh, không sự kiện, không khóa Redis cho vị trí/hướng/chế độ camera; Sim/Gateway/Infrastructure không chứa các định danh `Avatar`, `Fpp`, `Tpp`, `CameraPose`, `ViewState` | Test kiến trúc quét mã nguồn (`TC-VS2-AVA-3b`) + whitelist thông điệp đi ra (`TC-VS2-AVA-3`) |
| 10 | **Camera không đổi dữ liệu** (DEC-153/158): module `street/view/reducer/*` không import `camera/*`, `avatar/*`, `input/*`; `ViewState` không nằm trong state reducer/`sum` | Kiểm đồ thị import tĩnh + `TC-VS2-AVA-2` (property 10.000 bước) |

**6. Hai mức camera và LOD (DEC-107):** *Camera Phố* (xa, chéo/đẳng cự): thân quán đóng, khách trong quán chỉ hiện qua cửa kính/đèn; agent LOD0/LOD1/LOD2 theo khoảng cách. *Camera Quán* (gần, cắt mái/tường): nội thất đầy đủ, agent trong quán LOD0, agent ngoài phố cắt khỏi khung. Chuyển camera = đổi **tập agent hiển thị** và LOD, **không đổi dữ liệu Sim**; theo dõi 1 khách (US-101) = camera bám `agentId`, nếu agent `Despawned` thì hiện nhãn "đã rời phố" và mở hành trình từ Journey store (§20.8.6). Khách nền cosmetic (DEC-142) bị cắt **trước** intent agent khi vượt `MaxRenderedAgents`.

### 20.10A. Avatar chủ quán và 3 chế độ camera — POV/FPP ↔ TPP ↔ Tổng quan (Phụ lục B Brief #09, DEC-151..156 → DEC-157..160)

**Phạm vi.** Chủ dự án muốn chuyển được giữa góc nhìn thứ nhất (POV/FPP) và thứ ba (TPP) của một **avatar chủ quán** đứng trong phố; camera Tổng quan–Quản lý (Phố ↔ Quán, §20.10 mục 6) **giữ nguyên** làm lớp chiến lược. Tổng cộng **3 chế độ camera**, người chơi chuyển qua lại được (O-12 chờ chủ dự án xác nhận diễn giải). Mục này là **thiết kế client** — Sim Core **không đổi một dòng** (DEC-151). Lát cắt: **VS2 (bước VS2.2, §20.13)**; VS1 giữ 1 camera Tổng quan (DEC-155).

#### 20.10A.1. Nguyên tắc và bốn quyết định của Tech Lead

| Nguyên tắc | Hệ quả thiết kế |
| :--- | :--- |
| Avatar **không là thực thể kinh tế** (DEC-151, giữ DEC-104): vị trí/hướng nhìn không ảnh hưởng mô phỏng, hash, Ledger, công suất bếp | Avatar là một đối tượng **chỉ có trong scene Three.js**; không có `agentId`, không có trong `StreetState`, không vào event stream |
| Tương tác qua avatar = **đường vào khác** cho cùng lệnh/đòn bẩy (DEC-152) | Một `InteractionRouter` duy nhất cho cả 3 chế độ; không có lệnh nào chỉ tồn tại ở FPP/TPP |
| Cùng một cảnh, một nguồn dữ liệu (DEC-153) | Một scene graph, một reducer; chế độ camera = pose + layer mask + tham số LOD |
| Chất lượng theo khoảng cách camera, không theo chế độ (DEC-154) | `lodBucket` tính từ **vị trí camera đang dùng** |
| Điều khiển/khả dụng (DEC-156) | Desktop WASD + chuột (pointer lock), mobile joystick + vuốt; va chạm ở client; chống say chuyển động |

DEC-157..160 (tóm tắt ở §20.0): **157** avatar/camera/input/va chạm 100% client, 0 bề mặt server · **158** một scene + một reducer + `ViewState` tách rời · **159** picking giải tích + cùng `CommandBus` · **160** ngân sách chế độ avatar dùng cổng sẵn có, controller tự viết.

#### 20.10A.2. Kiến trúc client (Presentation) — tách khỏi Sim Core

Dependency Rule §19 giữ nguyên: Presentation **chỉ đọc** (frame → reducer → view) và **chỉ ghi qua lệnh** (§7.2). Avatar/camera/input nằm trong `CapitalPulse.Web/street/view/` và **không có mũi tên đi ngược** vào Application/Domain/Infrastructure/Gateway.

```mermaid
flowchart LR
    subgraph SERVER["Server (Sim / Gateway) - KHONG biet avatar"]
        GW["Gateway frame: Snapshot / Delta / sum"]
        CMD["Lenh server-authoritative REST (par 7.2)"]
    end
    subgraph CLIENT["Client Presentation: street/view"]
        RED["StreetViewReducer: state + timeline (nguon DUY NHAT)"]
        VS["ViewState: mode, avatarPose, yaw/pitch, followAgentId, selection"]
        INP["InputMapper: keyboard / mouse / touch -> intent"]
        AV["AvatarController: kinematic + ClientCollision"]
        RIG["CameraRig: Overview Pho/Quan, TPP, FPP + chuyen pose"]
        SG["Scene graph DUY NHAT + InstancedMesh + layer mask + LOD"]
        PK["PickingService: tia vs cau/hop"]
        IR["InteractionRouter + CommandBus"]
        TEL["Telemetry: camera.changed (non-sim)"]
    end
    GW --> RED --> SG
    INP --> AV --> VS
    INP --> RIG --> VS
    VS --> SG
    VS --> PK --> IR --> CMD
    RIG --> TEL
```

| Module (`street/view/…`) | Trách nhiệm | Phụ thuộc cho phép | Không được |
| :--- | :--- | :--- | :--- |
| `reducer/*` | `(state, event) → state`, timeline agent, `sum` (đã có VS1.4) | không gì khác | import `camera/`, `avatar/`, `input/`; biết `ViewState` |
| `ViewState` | Trạng thái **chỉ để vẽ**: `mode ∈ {overviewStreet, overviewStore, tpp, fpp}`, `avatarPose{x,z,yaw}`, `pitch`, `followAgentId`, `selection`, `openIncidentId`, `fovDeg`, `reducedMotion` | — | được lưu lên server hoặc vào reducer |
| `input/InputMapper` | Pointer Events (chuột + cảm ứng) + bàn phím → **intent trừu tượng** `{moveX, moveZ, lookDX, lookDY, toggleMode, interact}` | `presentationClock` (dt) | gọi mạng |
| `avatar/AvatarController` | Tích phân chuyển động **động học** (không vật lý), tốc độ/độ cao mắt do Designer chốt (Brief: mắt ≈ 1,6 m) | `ClientCollision`, `ViewState` | đọc/ghi reducer, gọi mạng |
| `camera/CameraRig` | Máy trạng thái 3 chế độ, tính pose đích, **chuyển pose ≤ 0,5 s** (nội suy vị trí + slerp hướng, hệ số mũ theo `dt`), `layer mask` + tham số LOD theo chế độ | `ViewState`, `AvatarController` | tạo/hủy scene, tải tài nguyên |
| `collision/ClientCollision` | Lưới đi được 2D dựng **một lần** từ layout tĩnh + collider prop (§20.11, Designer) | layout tĩnh | đọc vị trí agent |
| `picking/PickingService` | Tia ↔ hình cầu agent (≤ 256) + hộp tương tác tĩnh (POS, quầy, ray phiếu bếp, cửa — ~40), **giải tích**, ≤ 10 Hz | reducer (đọc vị trí đã nội suy) | `THREE.Raycaster` trên mesh |
| `interaction/InteractionRouter` + `CommandBus` | Ánh xạ `InteractionTarget{kind,id}` → **đúng hành động của Tổng quan** (xem hành trình, mở thẻ sự cố, đòn bẩy) → REST §7.2 | — | thêm trường `camera`/`avatar` vào thân lệnh |
| `telemetry/` | `camera.changed`, `lever.changed{cameraMode}` (kênh non-sim) | — | đi qua event stream |

**Cùng scene, cùng nguồn (DEC-153/158).** Ba chế độ dùng **một** `THREE.Scene`, **một** bộ `InstancedMesh`/atlas, **một** reducer. Chuyển chế độ chỉ: (1) đổi camera đang vẽ + pose; (2) đổi `layer mask` (ví dụ ẩn thân avatar ở FPP, hiện ở TPP; cắt mái quán ở camera Quán); (3) đổi tham số `lodBucket`/`MaxRenderedAgents`. **Không** tải lại cảnh, **không** tạo lại geometry/texture; `selection`, `followAgentId`, thẻ sự cố đang mở nằm ở `ViewState` nên giữ nguyên qua mọi lần chuyển. Chuyển dùng **đường cong ease cố định** dài `transitionMs ≤ 500` (mặc định 300; `ReducedMotion` ⇒ cắt mờ ≤ 100 ms).

**Giờ client (rào chắn #7 mở rộng):** `dt` của avatar/camera/nội suy pose **chỉ** lấy từ `presentationClock.frameDtMs()` (module duy nhất được chạm đồng hồ máy; lint kiểm import). Avatar chuyển động theo **thời gian thực của người xem**, không theo giờ game; khi *view-pause* hay *sim-pause* avatar vẫn đi được (thế giới đứng/trôi, chỉ nhãn trạng thái đổi); khi vào **Timelapse (> 0,5 tick/s)** lớp agent tắt (§20.12 B5) ⇒ chế độ avatar **tự trở về Tổng quan** kèm thông báo, `camera.changed{trigger:"auto"}`; thoát Timelapse không tự quay lại FPP/TPP.

**Không bỏ lỡ sự cố khi nhập vai (đáp mối lo của Giảng viên).** Thẻ sự cố "pull", đếm ngược, hộp thông báo `IncidentStarted` và nhãn buổi/giờ là **DOM overlay độc lập camera** (§20.10 mục 6/§20.4A): hiện trong **cả 3 chế độ** trong ≤ 1 tick sau sự kiện, kèm chỉ báo hướng ngoài khung khi quán/khách liên quan nằm ngoài tầm nhìn. Test `TC-VS2-AVA-6`: ở FPP quay lưng với quán, `IncidentStarted` ⇒ thẻ + chỉ báo hiện đúng tick.

#### 20.10A.3. Bảo đảm DEC-151: avatar/camera KHÔNG đổi hash (bộ test `TC-VS2-AVA-*`)

Mệnh đề cần chứng minh: *cùng `worldSeed` + cùng chuỗi lệnh ⇒ cùng `StateHash` từng tick, cùng `EventLogHash` từng tick, cùng Ledger — bất kể avatar có tồn tại, di chuyển, đổi chế độ, nhắm/bấm hay không.* Hai lớp bằng chứng: **không có đường** (cấu trúc) và **không đổi kết quả** (chạy).

| TC | Tầng | Kiểm gì | Cách làm (tự động, trong CI) | Oracle |
| :--- | :--- | :--- | :--- | :--- |
| **AVA-1** | Host/Gateway (C#, `WebApplicationFactory` + `StreetSimHost` in-memory, từ VS1.8) | Chạy **1 ngày game** (1.440 tick) ba cấu hình: (a) 0 client, (b) 5 client chỉ đọc, (c) 5 client do `AvatarDriver` điều khiển (đi ngẫu nhiên theo seed, đổi chế độ, nhắm/bấm ⇒ gửi **đúng** các yêu cầu mà UI thật gửi: Subscribe/Resume/Ack, `GET` hành trình, lệnh) | So `StateHash` + `EventLogHash` **từng tick** và tổng Ledger giữa (a)(b)(c); với kịch bản slice so thêm golden `slice1.events.jsonl` | **bằng nhau tuyệt đối** (mở rộng `TC-VS1-DET-2`, rào chắn #8) |
| **AVA-2** | Client reducer (Node hoặc `street-selftest.html`) | Property **10.000 bước**: xen kẽ frame (từ `slice1.events.jsonl` + luồng fuzz) với hành động avatar ngẫu nhiên theo seed (di chuyển, xoay, chuyển 3 chế độ, pick, follow, mở/đóng thẻ) | `canonicalJson(reducer.state)` + `sum` sau **mỗi** frame bằng bản chạy **không** hành động avatar; thêm kiểm đồ thị import tĩnh (rào chắn #10) | bằng nhau |
| **AVA-3** | Giao vận client | Mọi thông điệp **đi ra** (mock transport ghi lại): loại ∈ whitelist `{Subscribe, Resume, Resync, Ping, Ack, CommandDto, TelemetryBatch}`; không thông điệp nào (trừ `TelemetryBatch` chỉ gồm sự kiện đã đặt tên) chứa khóa/chuỗi khớp `avatar|pose|yaw|pitch|camera|fov` | chạy `AvatarDriver` 10.000 bước + 1.000 lần đổi chế độ | 0 vi phạm |
| **AVA-3b** | Kiến trúc (C#) | Quét mã nguồn `CapitalPulse.Sim/**`, `Infrastructure/**`, `Gateway/**` (không quét `Web`): **cấm** định danh `Avatar`, `Fpp`, `Tpp`, `CameraPose`, `ViewState`, `Pov` (cùng cơ chế `NoFloatInVs11SourceTests`, có self-check) | chạy mỗi PR | 0 vi phạm |
| **AVA-4** | Tương đương lệnh (DEC-152) | Cùng một hành động (đổi giá/thuê nhân viên thời vụ/đóng thẻ sự cố) thực hiện từ bảng, từ Tổng quan, từ TPP, từ FPP | **thân yêu cầu HTTP giống từng byte** và `CommandAck` giống; hash sau lệnh giống | bằng nhau |
| **AVA-5** | Telemetry | 3 lần chuyển chế độ ⇒ đúng 3 `camera.changed{from,to,trigger,serverTick,durationMs}`; **không** sự kiện nào của telemetry đi vào `EventBuffer`/frame/hash (đối chiếu AVA-1) | selftest + AVA-1 | đúng 3 / hash bằng |
| **AVA-6** | Không bỏ lỡ sự cố | xem 20.10A.2 | selftest | thẻ hiện ≤ 1 tick |

**Cổng "không đổi golden" (yêu cầu mục 7)** — xem 20.10A.7.

#### 20.10A.4. Va chạm, điều hướng, tương tác và lệnh (client; không gửi server)

* **Va chạm.** `ClientCollision` dựng **lưới đi được 2D** (ô 25 cm) từ layout tĩnh (`layoutHash`, §20.11) + collider prop do Designer khai báo: cửa sổ trình diễn 60 m × ~40 m ≈ 240 × 160 = **~38k ô = ~38 KB** (`Uint8Array`) + lưới nội thất mỗi lô (~240 ô). Avatar là **viên nang bán kính ≈ 0,3 m** (Designer chốt), tích phân theo trục rời + **trượt dọc tường**; không bao giờ ra khỏi vùng đi được (test thuần: 10.000 bước ngẫu nhiên không xuyên tường/lô). **Avatar không va chạm với agent** (agent là kết quả nội suy từ sự kiện, không phản ứng lại — nếu avatar chắn đường thì Sim không thể biết; DEC-151). Mọi tính toán va chạm dùng `float` ở Presentation (§3.4.2); **không** cần tất định giữa các client vì không vào Sim.
* **Điều hướng.** Không có pathfinding cho avatar (người chơi tự lái); có phím/nút **"đi tới quán"** (dịch chuyển mượt tới điểm neo trước cửa — Designer chốt vị trí) như hành động UI, vẫn chỉ ở client. Giới hạn vùng: cửa sổ trình diễn + nội thất quán; **không** đi vào phần phố 200 m không vẽ.
* **Tương tác (DEC-152/159).** Mỗi khung hình hover, `PickingService` (≤ **10 Hz**) bắn tia: FPP từ tâm màn hình (chấm ngắm), TPP/Tổng quan từ con trỏ. Ứng viên theo thứ tự ưu tiên: sự cố đang hiển thị → agent (hình cầu) → hộp tương tác tĩnh (POS, quầy, ray phiếu bếp, cửa) → mặt đất. Tầm tương tác avatar `interactRangeM` (mặc định 6 m `[GIA DINH — Designer]`) chỉ là **trải nghiệm** (mờ/khóa nút), **không bao giờ** là điều kiện hợp lệ của lệnh: server validate lệnh y như khi bấm từ bảng (BR-055). `InteractionTarget{kind,id}` → `InteractionRouter` gọi **cùng** hàm với Tổng quan: `openAgentJourney(agentId)` (đọc, §20.8.6), `openIncidentCard(incidentId)`, `openLever(storefrontId, lever)` → `CommandBus.send(CommandDto)` (§7.2). `CommandDto` **không có** trường camera/avatar (AVA-4).
* **Telemetry** (non-sim, kênh `N`, gom lô, `fire-and-forget`): `camera.changed{from, to, trigger ∈ {key, button, auto, incident}, serverTick, durationMs}` (`serverTick` lấy từ `clk`, không từ đồng hồ máy), thêm trường `cameraMode` vào `lever.changed` đã có (VS1.4). Dùng để Giảng viên/BA đo "bao lâu ở FPP, có bỏ lỡ sự cố không" mà **không** chạm hash.

#### 20.10A.5. Ngân sách kỹ thuật theo chế độ (điều chỉnh §20.12 B1a/B4; "số ngặt hơn là cổng", DEC-146)

Nguyên tắc: **không thêm cổng nới hơn**. Chế độ avatar dùng lại cổng đã có; Designer (`phase2/02`) chốt số chi tiết, nếu số của Designer **ngặt hơn** thì đó là cổng.

| Chế độ / tình huống | Draw call | Tam giác | Ghi chú |
| :--- | :-: | :-: | :--- |
| Tổng quan — Phố | ≤ 120 (VS2+) | ≤ 120k | không đổi (B1a) |
| Tổng quan — Quán | ≤ 90 | ≤ 70k | không đổi |
| **TPP / FPP ngoài trời** (avatar ở phố) | **≤ 120** (cổng Phố) | **≤ 120k** | đo ở **FOV 100°** (tầm nhìn rộng nhất, DEC-156) và ở vị trí đông nhất |
| **TPP / FPP trong quán** (tâm viên nang trong lô) | **≤ 90** (cổng Quán) | **≤ 70k** | phố chỉ vẽ qua **cổng nhìn** (cửa + cửa sổ): `layer mask` + LOD2 + cắt phần ngoài cửa sổ nhìn |
| Chuyển chế độ (≤ 0,5 s) | không khung nào > 33 ms | — | không tạo/hủy geometry, texture, chương trình shader (kiểm `renderer.info.memory`/`programs` không đổi trước/sau) |

Ước lượng ảnh hưởng (`[ƯỚC LƯỢNG]`, **đo thật ở VS2.2**):

| Yếu tố | Tác động | Biện pháp |
| :--- | :--- | :--- |
| Static geometry hiện **hợp nhất theo vật liệu** (tốt cho Tổng quan: ít draw) nhưng **không cắt được theo khung nhìn** ở FPP | FPP nhìn ~½ phố ⇒ vẫn vẽ cả khối | Chia static theo **chunk 10 m** (6 chunk × ~4 vật liệu ≈ +20 draw ở Tổng quan: ~60–80 → ~80–100, vẫn ≤ 120) — **chỉ làm ở VS2.2** (VS1 giữ 1 khối vì cổng VS1 = 60); `Object3D.frustumCulled = true` cho chunk, ngược lại `false` cho `InstancedMesh` agent (đã phân bucket thủ công) |
| Nhìn gần cần chi tiết hơn (DEC-154) | Thêm bậc **LOD0+** (≤ 8 agent trong ≤ 6 m, ~1.200 tam giác/agent ≈ 10k) | +4 draw (4 biến thể `InstancedMesh`), +~10k tam giác; tổng FPP ngoài trời ước ~65–85 draw / 70–100k tam giác ⇒ dưới cổng |
| LOD theo khoảng cách camera, không theo chế độ | cùng hàm cho cả 3 chế độ | ngưỡng tham số hóa: LOD0+ < 6 m, LOD0 < 18 m, LOD1 < 45 m, LOD2 còn lại (Designer chốt); mỗi bucket giữ trần số lượng hiện có (25/60) lấy theo **gần nhất trước**; vượt `MaxRenderedAgents` cắt khách nền trước (§20.4) |
| Picking | tia ↔ ≤ 256 hình cầu + ~40 hộp ≈ 300 phép thử | **≤ 0,2 ms/khung desktop, ≤ 0,5 ms mobile**, throttle 10 Hz ⇒ trung bình ≪ 0,1 ms; **cấm** `Raycaster` trên mesh (với `InstancedMesh` quét từng tam giác của mọi instance) và GPU picking |
| Va chạm lưới | ≤ 4 tra cứu ô/khung | ≤ 0,05 ms |
| JS thời gian/khung (B4: ≤ **4 ms** desktop / ≤ **8 ms** mobile **tổng**) | phần avatar+camera+va chạm+picking | **≤ 0,5 ms desktop / ≤ 1 ms mobile** trong tổng đó (timeline + ghi instance vẫn ≤ 2/5 ms) — không nới tổng |
| VRAM ≤ 96 MB (mobile ≤ 48 MB) | texture cận cảnh nhân vật/nội thất | **không nới**: Designer phải nhét vào atlas 2048² sẵn có; LOD0+ dùng chung atlas |
| Tải lần đầu ≤ 2 MB + Three.js | mô hình LOD0+ + avatar + collider | nằm trong 2 MB; controller là mã nhỏ (~vài KB gz) |
| Shadow | FPP/TPP dễ đòi bóng | giữ **bóng giả (blob)**, **không** shadow map ở mobile (B4); desktop shadow map = quyết định riêng bằng DEC + số đo |

Phép đo cổng ở VS2.2: `?perf=1` (`window.__cpPerf`, B4) ghi **riêng từng chế độ** (Overview-Phố, Overview-Quán, TPP-ngoài, TPP-trong, FPP-ngoài, FPP-trong) × `fovDeg ∈ {60, 100}`, ở cảnh đông nhất (≥ 60 agent vẽ + ≥ 40 khách nền), trên **2 thiết bị tham chiếu** (B4). Số thật thay `[ƯỚC LƯỢNG]` ở bảng trên; vượt cổng ⇒ giảm prop/LOD0+, **không** nới cổng.

#### 20.10A.6. Mobile browser (DEC-156)

* **Điều khiển:** joystick ảo **nửa trái** (di chuyển, vùng chết 10%, tốc độ tối đa = tốc độ avatar desktop), **nửa phải kéo** để nhìn (độ nhạy theo cm màn hình, tùy chọn đảo trục), nút **chuyển góc** (chu kỳ Tổng quan → TPP → FPP) và nút **tương tác** (kích hoạt đối tượng đang ngắm/gần nhất); chạm trực tiếp vào agent/quầy vẫn mở thẻ (giống Tổng quan). Pointer Events hợp nhất chuột/cảm ứng; `touch-action: none` trên canvas; mục tiêu chạm ≥ 44 CSS px; tôn trọng safe-area; ưu tiên **ngang**.
* **Không có pointer lock, không dùng cảm biến con quay** (tránh quyền + say chuyển động).
* **Giới hạn/đo:** mobile **chưa là cổng cứng tới VS5** (`06` O-8); VS2.2 **đo và ghi số** (B4: ≤ 60 draw / ≤ 50k tam giác, 30/24 FPS, DPR ≤ 1,5, MSAA tắt, không post-processing). Nếu thăm dò hiệu năng lúc nạp (trung vị 120 khung ở Tổng quan > 33 ms) ⇒ `avatarModesEnabled=false`: chỉ còn Tổng quan, hiện lý do; nếu FPS < 24 liên tục 5 s ở FPP/TPP ⇒ tự về Tổng quan + `camera.changed{trigger:"auto"}`.
* **Say chuyển động (cả desktop):** không rung đầu mặc định; trượt FOV **60–100°**; `ReducedMotion` ⇒ chuyển cắt mờ ≤ 100 ms, tắt làm mượt xoay; FPP ẩn thân avatar (chỉ tay/công cụ nếu Designer cần, `layer mask`).

#### 20.10A.7. Lộ trình, tiêu chí đo được và cam kết "không đổi golden"

Bước **VS2.2** (hàng mới ở §20.13): phạm vi, tiêu chí, oracle ở đó. Cam kết (yêu cầu mục 7): **thêm camera avatar không được làm đổi bất kỳ golden nào**. Danh sách golden bị khóa:

* `tests/golden/street/*.jsonl` (gồm `slice1.events.jsonl`: footer `eventLogHash`/`stateHash`, `layoutHash` của `sample.street.json`);
* hằng số hash ghim trong test C# (digest 20.000 tick VS1.1, `EventLogHash` 3 ngày, golden `GameClock`, golden RNG/Poisson/`CounterRng`, `layoutHash`);
* bất kỳ golden nào sinh sau (VS1.4 reducer vector, VS1.6 Ledger).

Cơ chế (bắt buộc cho mọi PR của VS2.2): (1) **cổng theo đường dẫn** — PR gắn nhãn VS2.2 chỉ được sửa `CapitalPulse.Web/street/view/**`, `tests/street-view/**`, `config/` (nếu thêm tham số client) và tài liệu; chạm `CapitalPulse.Sim/**`, `CapitalPulse.Infrastructure/**`, `CapitalPulse.Gateway/**` (ngoài allowlist telemetry non-sim, nếu có, **kèm AVA-1 xanh**) hoặc `tests/golden/**` ⇒ CI **đỏ**; (2) job `golden-guard`: chạy **toàn bộ** test golden (C# từng project riêng tuần tự + selftest JS) rồi `git diff --exit-code -- tests/golden` (không file nào đổi); (3) `TC-VS2-AVA-1/2` là điều kiện merge. Đổi golden vì lý do khác (VS2.x khác) tách PR riêng, có DEC.

#### 20.10A.8. Controller camera/avatar: tự viết hay dùng thư viện? (DEC-160)

| Phương án | Ưu | Nhược | Kết luận |
| :--- | :--- | :--- | :--- |
| **A. Tự viết** trên Three.js lõi (~300–500 dòng: `InputMapper`, `AvatarController`, `CameraRig`, `ClientCollision`, `PickingService`) | Đúng nhu cầu (3 chế độ + joystick/vuốt + chuyển pose + giữ lựa chọn + va chạm trượt + `ReducedMotion`); **hàm thuần** (pose, va chạm, ease) kiểm bằng Node/selftest, property test; không thêm request/phiên bản CDN; kích thước nhỏ nhất (cổng ≤ 2 MB + Three) | Tự gánh lỗi biên (cuộn góc, kẹp pitch ±85°, khung hình chậm, chuyển pose giữa 2 camera); ~2–3 ngày công | **Chọn** |
| B. `three/addons` (`PointerLockControls`, `OrbitControls`) qua CDN | Có sẵn nhìn tự do (FPP) và quỹ đạo (Tổng quan) | Không có di chuyển/joystick/mobile, không va chạm, không chuyển pose giữa chế độ, không giữ lựa chọn; mỗi addon thêm 1 request + ghim phiên bản/SRI khớp lõi Three; khó kiểm thuần | Loại (chỉ tham khảo thuật toán) |
| C. Thư viện vật lý/avatar (Rapier/cannon, `three-pathfinding`…) | Va chạm/di chuyển "xịn" | Nặng (trăm KB–MB), nhiều lõi WASM, vượt cổng tải; thừa vì avatar không vào Sim và không cần tất định; thêm bề mặt chuỗi cung ứng | Loại |

Ghi chú thực hiện: góc `yaw/pitch` (không dùng quaternion tích lũy), làm mượt `1 − exp(−dt/τ)` theo `dt` từ `presentationClock`, TPP dùng **tay đòn lò xo** có co lại khi chạm lưới va chạm (2D), nội suy chuyển chế độ bằng cặp pose (vị trí lerp, hướng slerp) — tất cả là hàm thuần. Three.js ghim phiên bản + SRI như `street.html` (VS1.4).

**Rủi ro bước này (đưa vào §20.14):** R-ST-15 say chuyển động ở FPP; R-ST-16 chunk static làm tăng draw Tổng quan sát cổng; R-ST-17 người chơi bỏ lỡ sự cố khi nhập vai; R-ST-18 gate bằng "khoảng cách avatar" bị dùng nhầm làm điều kiện hợp lệ lệnh (phải chỉ là UX).

### 20.11. Street model — dữ liệu tĩnh, nạp từ JSON, liên kết `Region` (DEC-138)

**Ba tầng dữ liệu (đừng nhầm):** (1) **layout tĩnh** (hình học phố, lô, mặt tiền, nút/cạnh điều hướng, lưu lượng) — **JSON trong repo**, bất biến lúc chạy; (2) **trạng thái động** (ai đang thuê lô nào, quán mở/đóng, giá niêm yết, nhân sự) — thuộc Company Operations/`Lease`, trong `WorldState`; (3) **trạng thái cảnh** (agent, hàng đợi) — `StreetState`. Layout không chứa trường tiền (BR-050).

```mermaid
erDiagram
    REGION ||--o{ STREET : "region_id (level=District, BR-057)"
    STREET ||--|{ LOT : "street_id"
    LOT ||--o| STOREFRONT : "lot_id (null neu Vacant)"
    STREET ||--|| PEDESTRIAN_FLOW : "street_id"
    STREET ||--|{ NAV_NODE : "street_id"
    NAV_NODE ||--o{ NAV_EDGE : "from_node / to_node"
    STOREFRONT }o--o| COMPANY : "company_id (Player hoac NPC, dong co that)"
    LOT }o--o| LEASE : "lease_id (E-21, chi doc o MVP)"
    STREET {
        ushort street_id PK
        int    region_id FK "Region cap District"
        string layout_version
        string layout_hash "FNV/SHA canonical JSON"
        int    length_cm
        int    max_rendered_agents
        int    max_simulated_agents
    }
    LOT {
        ushort lot_id PK
        int    order_index
        int    frontage_cm
        int    area_sqm_tenth
        string lot_kind "PlayerStore|NpcStore|Vacant"
    }
    STOREFRONT {
        ushort storefront_id PK "id ON DINH, khong tai su dung"
        ushort lot_id FK
        ushort door_node FK
        string fnb_format
        string opening_hours "cau hinh mac dinh (§20.4A)"
        int    seats
        int    order_stations
    }
    PEDESTRIAN_FLOW {
        ushort street_id PK
        int    intent_per_day "I_street,day (Eco 18.1.1)"
        int    iota_bps
        int    nu_vis_bps
        string hour_ppm_ref "h(hour) 24 gia tri tong 1.000.000"
        string persona_mix_by_period "4 buoi x phan khuc, Economist"
        string source_as_of "nguon+asOfDate (DEC-064)"
    }
```

**Định dạng nạp (`config/streets/*.street.json` + `config/schema/street.schema.json`; đúng "config CSV/JSON trong repo" §1.4):**

```jsonc
{ "schemaVersion": 1, "streetId": 1, "regionRef": { "regionId": 0, "adminBoundaryVersion": "..." },   // regionId = diem noi duy nhat (BR-057)
  "nameKey": "street.sample.name",                                    // ten duong that doc tu Region/i18n, KHONG hard-code trong UI/code
  "nodes": [ { "id": 0, "xCm": 0, "yCm": 0, "tag": "SpawnWest" }, { "id": 1, "xCm": 5000, "yCm": 0, "tag": "Door" }, ... ],
  "edges": [ { "a": 0, "b": 1, "lenCm": 5000, "kind": "Sidewalk" }, ... ],                              // do dai cm, so nguyen
  "lots": [ { "id": 1, "orderIndex": 0, "frontageCm": 600, "areaSqmTenth": 480, "kind": "PlayerStore" }, ... ],
  "storefronts": [ { "id": 1, "lotId": 1, "doorNode": 1, "fnbFormat": "Beverage", "seats": 24, "orderStations": 1,
                     "openingHours": [ { "dow": "*", "openMin": 420, "closeMin": 1380 } ] } ],          // closeMin > 1440 duoc phep (qua nua dem)
  "pedestrianFlow": { "intentPerDay": 800, "iotaBps": 3000, "nuVisBps": 10000, "hourPpmRef": "h.universityDistrict",
                      "personaMixByPeriod": "mix.universityDistrict", "source": "Eco 18.1.1 Khu DH" } }
```

**Bộ nạp (Infrastructure → Domain thuần):** `StreetLayoutJsonLoader` (Infrastructure, đọc JSON, `System.Text.Json`) → `StreetLayoutDto` → `StreetLayout.Create(...)` (Domain, **không I/O**, toàn bộ kiểm tra hợp lệ) → bất biến `StreetLayout`. `layoutHash` = hash của **JSON chuẩn tắc** (khóa sắp xếp, số nguyên, không khoảng trắng) nên không phụ thuộc CRLF/LF hay thứ tự khóa; có trong `Hello`/`Snapshot` (§20.8.1); đổi layout ⇒ phát `LayoutMismatchException` khi replay.

**Trình kiểm tra hợp lệ lúc nạp (đáp BR-057 + Eco V-18-1..5; sai ⇒ từ chối nạp, không chạy `Street`):** đồ thị liên thông; mọi `doorNode` tồn tại và tới được từ ít nhất 1 nút `Spawn*`; id không trùng, **id chỉ thêm — không đổi nghĩa/không tái dùng** (layout cũ vẫn replay được); `Σ hourPpm = 1.000.000`; `Region` thiếu mật độ hoặc = 0 ⇒ từ chối (BR-057 "Major"); `iotaBps ∈ [1.500; 4.500]`; `F_ped` mô hình nằm trong `[0,67; 2,0] ×` thông lượng vật lý `n·v̄·ℓ/π` (Eco V-18-1, cảnh báo cấu hình); Little: `Σ λ_i·W_i + ghế ≤ 0,8 × MaxSimulated` (§20.4); mọi quán có `fnbFormat` hợp lệ và `seats ≥ 1`; lịch mở cửa hợp lệ (`closeMin > openMin`, `≤ openMin + 1440`).

**Liên kết `Region` đã có (§16):** `regionRef.regionId` trỏ `REGION.region_id` level=District; `intentPerDay` suy từ chuỗi Eco 18.1.1 `P → T_day = P·ρ → I_street,day = T_day·φ_street` (`P` ở `REGION_ECONOMIC_PROFILE.population_density × diện tích 800 m`, `ρ` ở 1.3, `φ = n_street/(N_region+1)`); ở lát cắt đầu giá trị là hằng ghi kèm `source` ("Eco 18.1.1 Khu ĐH = 800"), từ VS3.1 công cụ nạp tính từ `REGION_ECONOMIC_PROFILE` (cùng `confidence_level`, DEC-064 — thiếu số ⇒ không chạy, hiện cảnh báo). Bảng DB mỏng `street`/`lot`/`storefront` (id + `layout_hash`) được **seed từ JSON** bằng migration/import để `lease.lot_id`/`store.storefront_id` có FK; **JSON là nguồn sự thật**, bảng là bản chiếu (đúng cách `REGION` tĩnh được xử lý ở §16.1.2).

**Quán NPC/đối thủ chạy chung engine (D-12, DEC-010 tinh thần):** `Storefront` của NPC trỏ tới một `Company` **thật** (NPC company) có Ledger riêng, `FnbFormatAssignment`, `KitchenQueue` riêng — khách chọn giữa quán người chơi và NPC bằng **cùng** `ICustomerChoiceModel`, được phục vụ qua **cùng** `IStorefrontServicePort`, ghi sổ vào **Ledger của company NPC** qua **cùng** `PostFnbSale`. NPC khác người chơi chỉ ở **nguồn lệnh**: `NpcPolicy` (cấu hình JSON: giá, số nhân sự, giờ mở) phát command qua `CommandApplySystem` như người chơi (cùng validate), không sửa state trực tiếp. Hệ quả: đối thủ **không có đặc quyền** và tổng nhu cầu phố vẫn bảo toàn (`φ_street` chia theo số quán, Eco-DEC-110). Khi shard có người chơi thật vào lô `Vacant`/thay NPC, `Storefront.company_id` đổi — layout không đổi.

### 20.12. Ngân sách kỹ thuật có số (DEC-136) — server, băng thông, client, rủi ro ước lượng

**Cơ sở số liệu (từ Economist 18.1, Khu ĐH, thứ Tư, 16:00 — giờ đỉnh):** `I_street,day=800`, `Λ_walk = 0,905 intent/phút`, 4 quán, `F_ped = 3,0 người/phút`, khách nền `2,1/phút` (client). Thời gian cư trú/khách `[ƯỚC LƯỢNG]`: đi tới cửa ~1,4 phút (100 m ÷ 1,2 m/s), hàng + gọi món ~2 phút, bếp 2,5–15 phút theo định dạng, ngồi `dwell` 15–90 phút (`FnbFormatProfile`), `1−τ_f` dine-in (cà phê 0,70). Số agent đồng thời suy theo **Little: `L = λ × W`**.

#### B1. Số agent đồng thời (DEC-109, BA BR-051 phản biện)

| Kịch bản | Cách tính `[ƯỚC LƯỢNG]` | Intent agent đồng thời | Ghi chú |
| :--- | :--- | :-: | :--- |
| Lát cắt VS1 (VS1.3–VS1.8) | 1 quán, kịch bản ~10 khách | **~10–15** | Đúng "1 quán + ~10 khách" |
| Đỉnh thường, định dạng dwell ngắn (ăn vặt/phở, dwell 15–20) | `0,905 × (1,4+2+6+(1−τ_f)×dwell)`, dwell 15–20 | **~12–22** | |
| Đỉnh thường, **cà phê dwell 90** | ngồi `0,905 × 0,70 × 90 = 57` + phục vụ `0,905 × 6 = 5` + đi `0,905 × 1,4 = 1` | **~55–65** | Chạm trần **60** của Eco/DEC-109 ⇒ trần 60 *không* được dùng làm cap Sim (xem dưới) |
| Stress dựng bằng **fault injector `INC-04`** (`m≈4`, 20–45 phút; chỉ test/debug ở VS1–VS2) trên cà phê dwell 90 | Λ ×4 ⇒ thêm ~`2,7 × (6 + 0,7×45)` ≈ 100 (bị giới hạn bởi số ghế) | **~100–160** | Trần BA 120 sẽ **cắt** ở stress |
| Khách nền cosmetic (client, DEC-142) | `2,1/phút × 2,8 phút` | ~6 (`ν_vis=1`) – 18 (`ν_vis=3`) | Không vào Sim |

**Phản biện BR-051 của BA — đã được BA phân xử (`06_doi_chieu_pho_song_dong.md` §4, DEC-146):** (i) 120 đủ cho đỉnh thường nhưng không đủ cho stress; chi phí Sim tỷ lệ với *số sự kiện* (B3) nên nới trần gần như miễn phí ⇒ trần Sim **tăng dần theo lát cắt** (bảng B1a), để VS1–VS2 có "còi báo" rò agent (BR-056) ở mức thấp; (ii) "trần 60" của Economist/DEC-109 là **mục tiêu nội dung**, không phải giới hạn Sim, và Eco yêu cầu (7) cấm cắt intent agent; (iii) trần vẽ **mở dần 30 → 60 → 100 chỉ khi đo thật**. Quy tắc chung **DEC-146 (BA): "số ngặt hơn là cổng cho tới khi có số đo thật; nới chỉ bằng DEC mới do Tech Lead đề xuất kèm số đo và BA duyệt."** — bản nháp 100 desktop / 60 mobile / 150 draw call / 250k tam giác / ≤ 3 MB trước đó của Tech Lead **bị thay** bằng bảng dưới (số của Designer ngặt hơn là cổng). Nếu 100 agent vẫn quá tải nhận thức (US-112), giảm ở **tầng hiển thị** (gộp theo cụm/biểu tượng, BR-051(f)) — không giảm Sim.

#### B1a. Trần theo lát cắt — **cổng cứng** (nguồn: `06` §4.2–§4.3; Tech Lead sở hữu trần Sim và số cổng CI, Designer đề xuất ngân sách vẽ/asset, BA sở hữu mục tiêu nội dung)

| Đại lượng | VS1 | VS2 | VS3 | VS4 | VS5 |
| :--- | :-: | :-: | :-: | :-: | :-: |
| Mục tiêu nội dung — intent agent ở đỉnh thường (BA) | 10–15 | ≤ 30 | ≤ 60 | 30–60 (+ stress đọc được) | — |
| Số quán mô phỏng `n_street` (có `Company` + engine; quán ambient **không** tính) | 1 | 1 | **3** (trần MVP 4) | 3–4 | nhiều phố |
| **Trần mô phỏng cứng / mềm** (`MaxActiveAgentsPerStreet`/`SoftCap`) | **128 / 96** | 128 / 96 | **256 / 192** (mở cùng stress `INC-04` fault injector) | 256 / 192 | xét lại bằng DEC |
| Trần vẽ — intent agent, desktop | **30** | **60** | **60** | **100** *chỉ khi* đo thật ở VS3 đạt cổng, không thì ở lại 60 | xét lại |
| Khách nền cosmetic (client) — desktop | ≤ 20 | ≤ 40 | ≤ 40 | ≤ 40 | — |
| Mobile browser | chưa hỗ trợ | **đo và ghi số, không chặn nghiệm thu** (mục tiêu agent 30, nền ≤ 16) | như VS2 | như VS2; mục tiêu agent 60 | **cổng cứng** |
| Camera Phố — draw call / tam giác (desktop) | ≤ **60** / ≤ **60k** | ≤ **120** / ≤ **120k** | ≤ 120 / ≤ 120k | ≤ 120 / ≤ 120k (nới 150 / 250k chỉ bằng DEC + số đo) | — |
| Camera Quán — draw call / tam giác (desktop) | (VS1 chỉ 1 camera) | ≤ **90** / ≤ **70k** | ≤ 90 / ≤ 70k | ≤ 90 / ≤ 70k | — |
| FPS desktop (mục tiêu / sàn) | 60 / 45 | 60 / 45 | 60 / 45 | 60 / 45 | — |
| Delta để resume (BR-052) | — | **30 tick** | 30 | 30 | — |

**Số dùng chung mọi lát cắt (không đổi theo VS):** VRAM ≤ **96 MB** desktop (≤ 48 MB mobile); tải lần đầu **≤ 2 MB + Three.js** (mục tiêu ≤ 1 MB, không tính Three CDN ~0,2–0,3 MB gzip ⇒ ≈ 2,3 MB tổng — chặt hơn 3 MB nháp cũ); snapshot ≤ 24 KB thô / ≤ 10 KB nén; băng thông agent-level ≤ 2 KB/s trung bình/client (B2, không đổi). **JS ms/khung:** 4 / 8 ms (desktop/mobile) là **tổng khung**, trong đó phần timeline + ghi instance ≤ 2 / ≤ 5 ms — hai chỉ tiêu cùng hiệu lực. **Hạ chất lượng khi FPS thấp (US-112 AC4) dùng cơ chế preset của Designer**: FPS < sàn (45 desktop / 24 mobile) liên tục 3 s ⇒ hạ 1 bậc preset (High → Med → Low); **không** dùng "giảm cap 25%" của bản nháp. **Hình học (DEC-148):** *đoạn phố mô phỏng* = **200 m** (`NavGraph`; Economist sở hữu `ℓ_seg`), *cửa sổ trình diễn* = **60 m** ở giữa (Designer) — agent ngoài cửa sổ vẫn là agent đầy đủ trong Sim nhưng **không vẽ và không tính vào trần vẽ**, vào khung hình từ mép/ngõ (không pop-in). **Tên trường mật độ khách nền: `ambientMilli`** (số nguyên 0..1000 trong `TickSummary`; Designer đổi theo).

**Chế độ avatar (VS2.2, v0.11.3, §20.10A.5):** TPP/FPP **không có cổng riêng nới hơn** — ngoài trời dùng cổng **Camera Phố**, trong quán dùng cổng **Camera Quán**, đo ở **FOV 100°**; picking ≤ 0,2/0,5 ms (desktop/mobile) và phần avatar+camera+va chạm ≤ 0,5/1 ms nằm **trong** tổng JS 4/8 ms (không nới). Static geometry chia chunk 10 m (+~20 draw ở Tổng quan, vẫn ≤ 120). Designer ngặt hơn ⇒ số của Designer là cổng (DEC-146).

#### B2. Sự kiện/tick và băng thông (DEC-134/135)

| Đại lượng | Đỉnh thường | Stress (`INC-04`) | Cách tính / ghi chú |
| :--- | :-: | :-: | :--- |
| Sự kiện/intent agent | ~12 | ~12 | Spawned, StoreDecision, JoinedQueue, OrderPlaced, PrepStarted, PrepCompleted, Served, PaymentStarted, PaymentCompleted, Seated, LeftStore, Despawned |
| Sự kiện/tick | **~11–15** (0,905 × 12) | **~50** | Ngoài giờ cao điểm ≤ 3 |
| Byte/sự kiện (JSON mảng) | ~40 B | ~40 B | MVP JSON; MessagePack ≈ 0,6× |
| Frame/tick (sự kiện + `clk` + `sum` + khung) | **~0,75 KB** | **~2,2 KB** | `clk` ≈ 24 B; `sum` ≈ 20 B/quán × 4 + khung ≈ 150 B |
| **Băng thông/client — Live (0,1 tick/s)** | **~75 B/s** | **~0,22 KB/s** | |
| Băng thông/client — Observe (≤ 0,5 tick/s) | ~0,4 KB/s | ~1,1 KB/s | Trần tầng agent |
| Băng thông/client — Timelapse (tới 64 tick/s) | ~1,4 KB/s | ~1,4 KB/s | Frame tóm tắt ≤ 4 Hz, mỗi frame gộp ≤ 16 tick (~350 B) |
| `Snapshot` | **4–9 KB** thô (65–150 agent × ~60 B + quán) | ≤ **17 KB** thô ở 256 agent | Nén deflate ≈ 3× ⇒ **~2–6 KB** |
| **Ngân sách (cổng CI)** | stream agent-level ≤ **2 KB/s** trung bình/client; snapshot ≤ **24 KB thô / 10 KB nén**; tổng với ReadModel delta vẫn trong **§8.2 (≤ 8 KB/s TB, ≤ 40 KB/s đỉnh khi resync)** — **không đổi §8.2** | | Dư địa ≥ 2× ở Observe-stress |
| Egress shard (60 viewer) | ~4,5 KB/s (đỉnh) ⇒ ~12 GB/tháng ở 100% duty | | ≈ **1 USD/tháng**/shard (§8.4 dành 10–40 USD cho egress) |
| Redis | 1 `PUBLISH`/tick/phố (+ ≤ 1/company) ≈ 0,1 msg/s; Stream 1 ngày ≤ 1,1 MB (≤ 3,2 MB stress); `snap` ≤ 24 KB | | Không đáng kể |
| Journey store | ~1,1 MB/ngày game/phố; 7 ngày ≈ 7,7 MB; 180 ngày ≈ 200 MB trước nén | | TimescaleDB, write-behind 10 tick |

#### B3. CPU/RAM server — tick online 10 s thật (DEC-108) và tập lái nhanh `[ƯỚC LƯỢNG]`

| Đại lượng | Giá trị | Cách tính |
| :--- | :-: | :--- |
| Chi phí/sự kiện (heap + chuyển trạng thái thuần + ghi buffer) | 3–6 µs | Số nguyên, không cấp phát trên đường nóng |
| `StreetEngine` tick thường (đỉnh) | **~0,1–0,2 ms** | 15 sự kiện × 5 µs + spawn + Poisson + hash |
| `StreetEngine` tick stress | **~0,3–1 ms** | 50 sự kiện |
| **Ngân sách đặt (p99)** | **≤ 3 ms ở 256 agent** (≈ 6% ngân sách tick 50 ms của §8.2) | Dư địa 3–10× so với ước lượng |
| Chiếm dụng chu kỳ online | **≤ 0,03%** của 10.000 ms | `3 ms / 10.000 ms` |
| Dựng `Snapshot` keyframe (30 tick/lần) | ~0,3 ms | 256 agent, 1 lần/30 tick + khi cần (cache theo tick) |
| Mã hóa JSON frame | ~50 µs | Ở thread I/O ngoài tick, **lười** khi 0 subscriber (hash dùng mã hóa nhị phân chuẩn tắc, không phải JSON) |
| RAM | `StreetState` ~ 24 KB (256 agent × ~96 B) + heap ~ 30 KB + ring frame 1 ngày ≤ 3,2 MB | Trong 1,5–3 KB/khách của §8.2 |
| **Tập lái headless (golden/soak)** | kế hoạch **bảo thủ 1,5 ms/tick** ⇒ **~650 tick/s** ⇒ 1 ngày game ≈ **2,2 s**, 180 ngày ≈ **6,6 phút** (ước lượng đo thật cho 0,1–0,3 ms ⇒ ≥ 3.000 tick/s) | Phù hợp `pr-fast` (< 5 phút) cho golden 1–3 ngày; soak 180 ngày ở `nightly` |
| **Tập lái Timelapse 64 tick/s (32×)** | `64 × 1,5 ms = 96 ms/s ≈ 10%` một lõi (bảo thủ) | Frame tóm tắt, không mã hóa sự kiện từng khách khi không ai xem agent-level |
| Đồng hồ ngày–đêm/lịch/ca (§20.4A) | `< 5 µs/tick` | Hàm thuần + vài sự kiện lập lịch |

**Điều kiện giữ số này (đánh đổi nói thẳng):** chi phí **tỷ lệ số sự kiện, không tỷ lệ số agent sống** vì agent ngồi/đang chờ không tốn CPU (heap chỉ đánh thức khi có sự kiện). Nếu về sau thêm hành vi "quét mỗi tick" (ví dụ va chạm đám đông trong Sim), con số trên mất hiệu lực — đó là lý do **va chạm đám đông chỉ ở client** (§20.10).

#### B4. Vẽ trên web — Three.js (DEC-107/136) `[ƯỚC LƯỢNG]`, thiết bị tham chiếu (số cổng theo B1a)

*Desktop tham chiếu:* iGPU Intel Iris Xe/UHD 630, Chrome, 1080p. *Mobile tham chiếu:* Android tầm trung (Snapdragon 6-series / Mali-G57), Chrome, DPR ≤ 1,5. Ngân sách web **chặt hơn §8.1** (bảng §8.1 là Unity desktop) vì WebGL, không SRP Batcher, trình duyệt giới hạn bộ nhớ.

| Chỉ số (cổng cứng — chi tiết theo VS ở **B1a**) | Desktop | Mobile browser | Ghi chú |
| :--- | :-: | :-: | :--- |
| FPS mục tiêu / sàn | **60 / 45** | 30 / 24 (đo, không cổng tới VS5) | Sàn kích hoạt hạ preset (Designer) |
| Draw call / frame — Camera Phố | ≤ **60** (VS1) → ≤ **120** (VS2+) | ≤ **60** (đo) | Số của Designer ngặt hơn 150/100 của nháp Tech Lead ⇒ là cổng |
| Tam giác / frame — Camera Phố | ≤ **60k** (VS1) → ≤ **120k** (VS2+) | ≤ **50k** (đo) | idem |
| Camera Quán — draw call / tam giác | ≤ **90 / 70k** (VS2+) | ≤ 50 / 30k (đo) | Designer sở hữu danh sách nội thất (~35 draw) |
| Agent vẽ (intent) + khách nền | **30 + ≤ 20** (VS1) → **60 + ≤ 40** (VS2–VS3) → 100 chỉ khi đo thật | mục tiêu 30 + ≤ 16 | LOD2 chiếm đa số ở Camera Phố |
| VRAM (texture + geometry) | ≤ **96 MB** | ≤ **48 MB** | atlas 2048² ≈ 21 MB (có mip) |
| JS heap | ≤ 150 MB | ≤ 100 MB | |
| JS thời gian/khung | ≤ **4 ms** tổng (timeline + ghi instance ≤ **2 ms**) | ≤ **8 ms** (≤ **5 ms**) | 256 agent × ~16 float ghi/frame ≈ 4k float |
| Tải lần đầu (gzip) | ≤ **2 MB + Three.js** | ≤ 2 MB + Three.js | Mục tiêu ≤ 1 MB; Three ~0,2–0,3 MB gz |

**Ước lượng thành phần (đối chiếu từng hàng với trần trên):**

| Thành phần | Draw call | Tam giác | Ghi chú kỹ thuật |
| :--- | :-: | :-: | :--- |
| Nền phố + 4 mặt tiền + vỉa hè + đường | ~40 | ~30k | Hợp nhất hình học theo vật liệu; atlas |
| Agent LOD0 (≤ 25 gần) | 4 biến thể × `InstancedMesh` = **4** | 25 × 400 = 10k | `InstancedMesh`, `instanceColor`, thuộc tính pha bước (`InstancedBufferAttribute`) + `onBeforeCompile` bob/đung đưa tay chân trong vertex shader — **không** skeleton/animation clip |
| Agent LOD1 (≤ 60 giữa) | **4** | 60 × 80 = 5k | |
| Agent LOD2 (billboard/impostor, phần còn lại) | **1** | 2 tam giác/agent | Một `InstancedMesh` quad |
| Biểu tượng cảm xúc/phương thức thanh toán trên đầu | **1** | 2/agent | Atlas sprite instanced, billboard trong shader |
| Bóng giả (blob shadow) | **1** | 2/agent | **Không** shadow map ở mobile |
| Nội thất quán (Camera Quán) | ~60–120 | 40–80k | Nhóm prop thành `InstancedMesh` |
| UI HTML/DOM overlay (HUD, nhãn buổi, panel hành trình) | 0 (DOM) | 0 | Nhãn chỉ cho agent được chọn |
| **Tổng Camera Phố** | **~60–80** (đầy đủ VS2+) / **~35–45** (VS1: 1 quán, ≤ 30 agent) | **~50–70k** / **~30–40k** | Đạt cổng VS2+ 120/120k (dư ≥ 1,5×); VS1 ước lượng **sát** cổng 60/60k ⇒ đo thật ở VS1.4, nếu vượt thì giảm prop, **không** nới cổng (DEC-146) |

Chọn `InstancedMesh` + 3 bậc LOD **bucket theo khoảng cách tính trên CPU mỗi frame** (256 phép tính khoảng cách — không đáng kể) và đặt `mesh.count` theo bucket (Three.js không cắt từng instance theo frustum ⇒ ta tự phân bucket). Picking = tia vs hình cầu bao (256 hình cầu). Tối ưu mobile: DPR ≤ 1,5, MSAA tắt, không post-processing, vật liệu `MeshBasic/Lambert` đơn giản, đèn: ánh sáng suy theo `Light(displayMinute)` (§20.4A) — **một** `HemisphereLight` + **một** `DirectionalLight` không đổ bóng; đèn đường là **emissive** vật liệu (không thêm `PointLight`). Hiện `index.html` nạp `three.module.js` (bản không nén); **VS2.1 đổi sang `three.module.min.js`** (giảm ~3–4×).

**Rủi ro vẽ lớn nhất (không phải số agent):** *fill-rate/overdraw* trên mobile do sprite trong suốt + kính cửa quán; *kích thước bundle/thời gian tải* trên 4G yếu; *GC pause* nếu tạo object mỗi frame (quy tắc: tái dùng mảng/`Matrix4` tạm, không cấp phát trong vòng render). Cổng kiểm: trang `?perf=1` xuất `renderer.info` (calls, triangles, geometries, textures) + trung vị/1% low frame time vào `window.__cpPerf` (đọc bằng tay hoặc Playwright); **ngưỡng desktop ở B1a/B4 là cổng CI cứng (từ VS1.4); mobile chỉ đo và ghi số tới VS5** (build fail nếu vượt, đúng tinh thần §8.1 luật #1).

#### B5. Ba tầng trình diễn (DEC-136) — chỗ nào "vẽ từng khách" còn khả thi

| Tầng | Nhịp tick | Game-giây / thực-giây | Lớp agent | Băng thông | Dùng cho |
| :--- | :-: | :-: | :-: | :-: | :--- |
| **Live** (online, DEC-108) | 0,1/s | ×6 | Bật | ~0,1–0,2 KB/s | Chơi thật |
| **Observe** (tập lái 1×–5×) | ≤ **0,5/s** (`AgentViewMaxTickRate`) | ≤ ×30 | Bật (đi qua phố 200 m ≈ 5 s thực ở trần) | ≤ ~1,1 KB/s | Tập lái, xem kỹ |
| **Timelapse** (> 0,5/s tới 64/s) | tới 64/s | tới ×3.840 | **Tắt** (không đọc được) | ~1,4 KB/s | Tua nhanh; hiện hàng đợi/đếm/ngày-đêm |

Lý do ngưỡng 0,5 tick/s: ở tập lái cũ "1×" = 2 tick/s (DEC-058, 0,5 s/tick), một khách đi hết phố trong ~1,2 s thực — **không thể xem**; vì vậy "xem từng khách" chỉ có nghĩa ở Live/Observe và **tập lái nhanh là chế độ tổng hợp** (Sim vẫn chạy agent-level từng tick để oracle/hash đúng — chỉ phần *trình diễn* tắt).

**Tổng hợp rủi ro ngân sách (xếp theo mức):** (1) overdraw/băng thông tải mobile — **Cao**, đo ở VS2.1; (2) tính đúng Little cho dwell 90 phút — **Trung bình**, đã có validator; (3) CPU/băng thông server — **Thấp** (dư ≥ 3×); (4) mọi số trong B1–B4 là `[ƯỚC LƯỢNG]` — **bắt buộc đo và ghi lại số thật** vào báo cáo bàn giao VS1.3 (CPU/sự kiện), VS1.5 (kitchen), VS1.8 (băng thông thật), VS2.1 (vẽ).

### 20.13. Lộ trình lát cắt dọc VS1.1…VS4.1 — code được ngay, nhỏ nhất nhìn thấy được (DEC-140)

**Nguyên tắc:** mỗi bước nhỏ, **kết thúc bằng thứ chạy/đo được**, có **test oracle** nêu rõ; không bước nào đổi thứ tự 28 system hay công thức kinh tế. Ký hiệu **VS1..VS5** = lát cắt sản phẩm của BA (`03` Mục 11); bước kỹ thuật `VS1.1…VS4.1` dưới đây **cấu thành** chúng: **VS1.1–VS1.8 = VS1** ("1 quán, ~10 khách, 1 sự cố, 1 camera", chủ dự án xem được ở VS1.4 qua replay và ở VS1.8 trực tiếp); **VS2.1–VS2.2 = VS2** (VS2.2 = avatar + FPP/TPP, DEC-155, v0.11.3); **VS3.1 = VS3**; **VS4.1 = VS4**. Hai điểm "nhìn thấy": **VS1.4** (cảnh chạy từ file replay, không cần server) và **VS1.8** (sống, trên Gateway).

| Bước | Làm gì (nhỏ nhất) | Tiêu chí hoàn thành **đo được** | Test oracle / bằng chứng | Lát cắt |
| :-: | :--- | :--- | :--- | :-: |
| **VS1.1** | **Nền tất định + đồng hồ**: `RngStreams` (xoshiro256\*\*, `SplitMix64.Derive`), `CounterRng`, `FixedMath` (bảng `ExpNegQ32`, `ExpQ32`, quantile; công cụ sinh offline + test), `PoissonInt`, `StateHasher` FNV-1a, `SimSecond` + `StreetEventScheduler`, **`GameClock`/`DayPeriodPolicy`** + `PeriodChanged`; `WorldState` thêm trường (additive), `Kernel.LastTickEvents`; analyzer/grep cấm `float/double/Math.Exp` trong `Domain.Street` | (1) vector vàng xoshiro256\*\* khớp bản tham chiếu; (2) Poisson 1e5 mẫu `λ=0,905` trung bình ∈ [0,895; 0,915]; (3) bảng `Exp*` ≤ 1 ULP so BigInteger; (4) quét 1.440 phút: đúng buổi ở 8 biên, qua nửa đêm đúng; (5) 2 lần chạy cùng process + 1 process riêng ⇒ `StateHash` từng tick bằng nhau (mở rộng `DeterminismGuardTests` §3.4.4); (6) thêm `RngStream` không đổi chuỗi stream cũ; (7) **166/166 test cũ vẫn xanh**, 0 warning mới | `dotnet test`; golden `(tick→GameClock)` 3 ngày | VS1 |
| **VS1.2** | **Street model**: JSON Schema + `StreetLayoutJsonLoader` + `StreetLayout.Create` + `NavGraph` (đường ngắn nhất tất định, tie-break theo node id) + `StoreSchedule` (mở/đóng cửa, qua nửa đêm); file mẫu `config/streets/sample.street.json` (1 phố, 3 lô, **1 quán mô phỏng** người chơi — Beverage; `n_street` = số quán mô phỏng, DEC-148): `NavGraph` đoạn phố mô phỏng **200 m** + khai báo riêng **cửa sổ trình diễn 60 m** ở giữa (agent ngoài cửa sổ là agent đầy đủ trong Sim nhưng không vẽ/không tính trần vẽ; mép vào/ra khớp ngõ của Designer) | (1) `layoutHash` giống nhau trên CRLF/LF và thứ tự khóa khác nhau; (2) 5 file sai (id trùng, đồ thị rời, `Σppm≠10^6`, `closeMin` sai, `regionId` thiếu) bị từ chối kèm thông báo rõ; (3) đường ngắn nhất lặp lại 100%; (4) quán 17:00–26:00: `IsOpen` đúng 01:50 và 02:05; (5) validator Little từ chối cấu hình `> 0,8 ×` trần Sim của lát cắt (**128 ở VS1–VS2, 256 từ VS3**); (6) cửa sổ trình diễn 60 m nằm trọn trong đoạn 200 m | test Domain; fuzz 1.000 file JSON ngẫu nhiên không crash | VS1 |
| **VS1.3** | **Agent FSM + scheduler (chưa bếp thật)**: bảng chuyển trạng thái, `DemandMode.D` (error-diffusion) + kịch bản ~10 khách, `FixedChoiceModel`, quầy gọi món + bếp *giả* (độ trễ cố định), `ShiftChanged`/`StorefrontState`; **`FnbFormatProfile` thêm trường `PaymentTiming` (`AtPickup`: Beverage, StreetSnack, OfficePho, Freeform; `AfterDwell`: HotPot, RiceMeal — Eco 18.3.1, O-6; Economist chốt giá trị)**; sinh **log sự kiện** + `slice1.events.jsonl` vàng; console in dòng thời gian ASCII (dev) | (1) test **exhaustive** mọi cặp (state, trigger): hợp lệ/bất hợp lệ; (2) bất biến FSM 1–6 (§20.2) trên 1.000 seed; (3) mọi agent kết thúc trong `T_max`; (4) cùng seed ⇒ `EventLogHash` bằng nhau 2 process; (5) **T0 (D)**: `Σ intent/ngày` lệch `< 1` so `I·d·s·ω` | Golden `.jsonl` + hash; đo **CPU/sự kiện thật** để thay `[ƯỚC LƯỢNG]` B3 | VS1 |
| **VS1.4** | **Schema v1 + xem được lần đầu (không server)**: `StreetEventJsonEncoder`, `StreetViewReducer` (C#), trang `street.html` + `street/view/*.js` (ES module, Three.js CDN): đọc `slice1.events.jsonl` → vẽ **1 quán + ~10 khách + 1 camera**, nội suy theo §20.10, **ánh sáng theo `clk`** (4 mốc buổi, chuyển mượt), nhãn giờ/buổi; khung `?perf=1`; **`street.html` dùng 4 token màu Art Bible (`--pos #3DD68C`, `--warn #D4A24C`, `--neg #FF6B6B`, `--blue #4C9FD4`) và `styles.css` hiện có chỉ đổi giá trị 4 biến màu (không đổi tên/bố cục) cùng lượt — mặc định O-7 của BA, chủ dự án phải trả lời trước VS1.4**; telemetry tối thiểu VS1 (`incident.started`, `incident.resolved`, `lever.changed`, `speed.changed`) | (1) P-SNAP: `Fold(snapshot, deltas) ≡ snapshot` property **10.000 bước**; (2) xem được: 10 khách đi → xếp hàng → gọi → nhận → trả → rời, khớp log; (3) `renderer.info.render.calls ≤ 60` **và tam giác ≤ 60k** ở camera Phố (cổng VS1, B1a), **≤ 30 intent agent vẽ + ≤ 20 khách nền**, **60 FPS** (sàn 45) trên máy dev iGPU; (4) bước nội suy liên tục: hàm timeline không nhảy > 1 chiều dài bước/frame ở 60 FPS (unit test thuần); (5) ghi đè `Date` +9 giờ ⇒ nhãn buổi/ánh sáng không đổi; (6) T1 (khách nền không chạm sổ) | `tests/golden/street/*.jsonl` đọc bởi cả C# và JS; trang tự kiểm | **VS1 phần xem được** |
| **VS1.5** | **`KitchenQueue` thật + `OrderStation` + `HourlyKitchenOracle` + sự cố đầu**: policy FIFO/DineIn/EDF, `TryCancelPending`, `T_cancel`; `TPrepDineInSec` vào `FnbFormatProfile`; `BalkedInQueue`/`AbandonedWaiting` (trước `PrepStarted`); **phát hiện mẫu `INC-01` (sự cố nghiệm thu VS1, DEC-147)** + `INC-04` chỉ làm **fault injector** (`enabled=false` ở bản phát hành VS1, bật trong test/debug); `IncidentStarted/Resolved` | (1) **T6** `W_q` (ρ ≤ 0,85) trong ±15% hoặc ±0,5 phút; (2) **T7** lẩu mở rộng: `miss ≈ 1.753` ±3% (calculator cho 1.800 — chênh có giải thích); (3) ví dụ Eco **15%** balk = 1.500 bps; (4) kịch bản A/B (§20.5.1) `CapacityDemand`/ρ micro = calculator, **0 sai khác**; (5) tie-break bếp không phụ thuộc thứ tự chèn; (6) `INC-04` kích hoạt theo hàm băm: tải lại không re-roll | Test oracle Domain; Little's Law `L≈λW` ±3% (tiêu chí M-10 §4.2) | VS1 |
| **VS1.6** | **Thanh toán → Ledger + đối chiếu**: `StreetPosAdapter`, `IStorefrontMenuPort` (đầu vào theo khách: phương thức, `μ_m`), `DemandSourceMode` guard (Simulated/Override), host chia `DrainAll()` theo `CompanyId`, `DayReconciliationService` (phân rã Δ), cờ "Lệch đối chiếu" | **A-1…A-6 = 0 sai khác**; (1) `Σ PaymentCompleted+.amount` = doanh thu `DailyChannelReportReader` (cùng `InMemoryLedgerStore` và 1 test Postgres thật); (2) CM từng đơn = `MarginBasedCalculator` (T4, 0 đ); (3) flush 2 lần ⇒ 0 `JournalEntry` thêm (idempotent); (4) T3 (tỷ trọng kênh/phương thức, D) và T5 (CM ngày) trong dung sai; (5) bật cả 2 nguồn ⇒ lỗi cấu hình, **0 đơn tính đôi**; (6) `Override` + Demo vẫn chạy y như trước | Test tích hợp; `DailyChannelReportReader` đã có | VS1 |
| **VS1.7** | **Cầu thật (chế độ S) + đòn bẩy + Ledger L1–L5**: `EconomistMnlChoiceModel` số nguyên (`FitMilli`, `ExpQ32`), chế độ S 100 seed, lệnh `HireTempStaff` (+1 slot, hiệu lực tick kế), enum `AccountCode` **3341, 6423 (bắt buộc cho VS1: đòn bẩy "gọi nhân viên thời vụ" = L4)** + 6429, 3311 (cùng lượt, không chặn VS1; 3311 = ghi nợ NCC khi mua gấp/sửa chữa) + `PostFnbLoss`/`PostOperatingExpense`, bật nhánh "bỏ sau `PrepStarted`", `IncidentImpact` | **T0/T2/T6/T8/T9** (S, M ≥ 100): thị phần `23,7/18,8/45,4/12,1 %` ±3σ; **T8** tầng C `L_sim ≥ L_oracle − 3σ` và `≤ L_m`; ví dụ gọi người thời vụ ghi L4 đúng `1,5×w_PT`; mọi bút toán mới `ΣDr=ΣCr`; `Δ` unexplained = 0 trong ngày không sự cố | FsCheck: balk đơn điệu theo `Lq`; thêm 1 nhân viên giảm `W` đơn điệu | VS1 |
| **VS1.8** | **Sống trên Gateway**: `StreetSimHost` (BackgroundService, tick 10 s) **trong tiến trình Gateway** (dev), `GET /streets/{id}/snapshot` + `events?afterSeq` (polling 1 s), rồi **WebSocket** `cp.street.v1+json` với `IStreetFrameBus` in-memory (Hello/Subscribe/Snapshot/Delta/Resume/Resync/Ping), đồng hồ trình diễn + `clk` thật | (1) **2 trình duyệt** cùng xem phố, cảnh giống nhau; (2) ngắt mạng 10 s rồi nối: trạng thái = server (băm `sum`), không nhân đôi sự kiện; (3) độ trễ hiển thị ≈ 1 tick + < 1 s; (4) **đo thật**: CPU/tick, byte/frame, byte/s/client ⇒ so B2/B3; (5) test Gateway cũ (REST, Postgres) vẫn xanh; (6) `GameClock` hiển thị đúng khi đồng hồ máy bị chỉnh | Test `WebApplicationFactory`; selftest trình duyệt | **VS1 hoàn tất** |
| **VS2.1** | **Quan sát & truy nguyên (VS2)**: **2 camera** (Phố ↔ Quán), click-chọn khách → panel hành trình + lý do (US-101), `InstancedMesh` + LOD 3 bậc, **khách nền client** (DEC-142), Batch/SoftCap, tầng Observe/Timelapse + ánh sáng ngày-đêm đủ (chuyển buổi mượt, ReducedMotion), 2 sự cố nữa, `three.module.min.js`, trang `street-selftest.html` | **Cổng CI cứng B4**: draw call/tam giác/FPS/JS-ms/VRAM trên **2 thiết bị tham chiếu**, số thật ghi vào báo cáo; `SoftCap=192` vs `∞` ⇒ Ledger/KPI giống hệt; Timelapse 64 tick/s không nhấp nháy (đổi độ sáng ≤ ngưỡng); view-pause/tiếp tục/`MaxCatchUpTicks` đúng | Playwright hoặc kiểm tay + `window.__cpPerf`; BR-051/052 | VS2 |
| **VS2.2** | **Avatar chủ quán + FPP/TPP + chuyển góc (VS2; DEC-151..160, §20.10A)**: toàn bộ ở **client** — `InputMapper` (desktop WASD+chuột pointer-lock; mobile joystick+vuốt), `AvatarController` động học + `ClientCollision` (lưới 25 cm), `CameraRig` 3 chế độ (Tổng quan[Phố↔Quán]/TPP/FPP, chuyển ≤ 0,5 s, giữ `selection`/`followAgentId`/thẻ sự cố), `PickingService` giải tích + `InteractionRouter`/`CommandBus` dùng chung, `ViewState` tách khỏi reducer, telemetry `camera.changed`, static chunk 10 m + LOD0+ theo khoảng cách camera, tự động về Tổng quan khi Timelapse; **Sim/Gateway/Infrastructure không đổi dòng nào** | (1) **`TC-VS2-AVA-1`**: 1 ngày game với 0/5 client chỉ đọc/5 client do `AvatarDriver` điều khiển ⇒ `StateHash` + `EventLogHash` từng tick + Ledger **bằng nhau tuyệt đối**; (2) **AVA-2** property 10.000 bước: `canonicalJson(reducer.state)` + `sum` bằng bản không avatar; (3) **AVA-3/3b/4/5/6**: whitelist thông điệp đi ra, quét kiến trúc, thân lệnh FPP = Tổng quan từng byte, đúng 3 `camera.changed` cho 3 lần chuyển, thẻ sự cố hiện ≤ 1 tick khi quay lưng; (4) chuyển chế độ: p95 ≤ **500 ms**, không khung > 33 ms, `renderer.info.memory`/`programs` + số request mạng **không đổi** trước/sau (không tải lại); (5) **cổng vẽ theo chế độ** ở FOV 60 và 100°: ngoài trời ≤ 120/120k, trong quán ≤ 90/70k, **60 FPS (sàn 45)** iGPU; JS ≤ 4 ms tổng (avatar+camera+va chạm+picking ≤ **0,5 ms**, picking ≤ **0,2 ms**); (6) va chạm: 10.000 bước ngẫu nhiên không xuyên tường/lô, không ra vùng đi được; (7) mobile: **đo và ghi** số (không cổng); (8) **golden không đổi**: `git diff --exit-code -- tests/golden` + cổng đường dẫn (§20.10A.7) | Test C# `WebApplicationFactory` + selftest JS/Node (`street-selftest.html`); `?perf=1` theo chế độ; CI `golden-guard`; chờ **Designer** (FOV, độ cao mắt, collider, LOD0+, ngân sách theo chế độ), **BA** (story/AC chuyển góc), **Giảng viên** (không bỏ lỡ sự cố), **O-12** (chủ dự án) | **VS2** |
| **VS3.1** | **Cả dãy phố (VS3)**: 3–4 quán (1 người chơi + NPC có `NpcPolicy`), `Region` thật → `intentPerDay`, **SimHost tiến trình riêng + Redis** (`Pub/Sub` + `snap` + Stream), kênh **public/owner**, load test **60 client**, `INC` thanh toán lỗi/nghỉ đột xuất/hết nguyên liệu, `PaymentFailedExit` | (1) fuzz 10.000 frame: **0 byte** mã ≥ 100 của company khác lọt ra socket không quyền; (2) 60 WebSocket: p99 trễ phát ≤ 1 s, SimHost CPU không đổi theo số client (O(1)); (3) Redis chết ⇒ tick không chậm, client `Resync` khi hồi phục; (4) NPC cạnh tranh: tổng nhu cầu phố bảo toàn (T0) | k6/script tải; test rò rỉ | VS3 |
| **VS4.1** | **Đủ MVP (VS4)**: Delivery `RemoteOrder` + `ShipperArrived/PickedUp`, `HourlyKitchenOracle` đầy đủ T8, **replay R2** + Journey store Timescale, hao hụt đầy đủ, LOD đầy đủ, mobile browser | UAT BR-047..056 (BA); replay 1 giờ cao điểm khớp hash; mobile đạt B4 | UAT + golden | VS4 |

**Trạng thái VS1.6 (v0.11.7; Tech Lead tự báo — chưa nghiệm thu; số đo: `src/HANDOFF_VS1_6.md`):** **đã làm** — `StreetPosAdapter` + `IStorefrontMenuPort`/`FixedStorefrontMenu` (Beverage: p 50.000 [18.8.7], c_ing 16.000 [01 §4.2], ψ 650 bp, c_pack 0/4.000 [17.2, `[GIA DINH]`], μ QR 110/thẻ 210 bp [18.3.4], η 0/100% theo khách [18.3.5]); **giá khóa tại `OrderPlaced`** (STS5, `SubmitPriceChange`); guard `DemandSourceMode` (bật cả 2 nguồn ⇒ nguồn thứ hai bị chặn, `ConfigurationErrors`, 0 đơn tính đôi); `LedgerOutboxRouter.FlushByCompanyAsync`. **Đo:** **T4/A-3** CM sổ = `MarginBasedCalculator` = bảng tay (DineIn tiền mặt/QR/thẻ 32.960/32.410/31.910 đ; Takeaway 28.960/28.410/27.910 đ) cho **mọi đơn**, 0 đ (D + 2 hạt S, 125–156 đơn/ngày); **T3** (D, 3 ngày, 471 đơn): mang đi 141 (kỳ vọng 141,30), tiền mặt 212 (211,95), QR 207 (207,24), thẻ 52 (51,81) — lệch < 1; **A-1/A-2** trên Postgres thật qua `DailyChannelReportReader`: DineIn 109 đơn / 5.450.000 đ / CM 3.553.690 đ, Takeaway 47 / 2.350.000 / 1.344.270 — khớp từng đồng tổng giá khóa và tổng calculator; **(3)** chạy lại cùng ngày + flush lần 2 ⇒ 156 đơn bị UNIQUE chặn, **0** bút toán thêm; **(5)** cả 2 nguồn ⇒ mọi đơn phố bị chặn, Kernel không FAULTED; adapter **không đổi** `StateHash`/`EventLogHash`. **Chưa làm (còn lại của hàng VS1.6):** `DayReconciliationService` + cờ "Lệch đối chiếu" + sự kiện owner `101/111/140` (cần tách kênh public/owner — đề xuất làm cùng VS1.8); T5 (CM ngày vs oracle) chưa có test; chế độ S vẫn gán kênh/phương thức bằng quota (ít phương sai hơn thực — Economist xem).

**Trạng thái VS1.5B (v0.11.6, vòng sửa sau QA; Tech Lead tự báo — chưa nghiệm thu):** oracle T6/T15 **theo Economist v0.10.4** (§20.5.2: P-K 225 s ở ví dụ tay, T15 13,95% ±1,5 điểm %, Erlang-4 10,8%, cố định 9,0%; công thức 25,2% chỉ là cận trên); **luật kết thúc INC-01 R12** (§20.7 bảng hàng 2) + `StreetState` **STS4**; **T19–T22** (bất biến vòng đời trên ngày đầy đủ F1/F2/F3 thứ Sáu, tần suất F1 ±8 điểm % / ±25%, đòn bẩy tick 6, kinh tế thông tin); BUG-017 (Split) / BUG-018 (`ResponseResult`) sửa kèm test tái hiện + đột biến; replay đổi F2 hạt giống 130, `rulesetVersion` `vs1.5b-d` / `vs1.5b-s`; golden `slice1.*` chỉ đổi `hello.rulesetVersion` + `end.stateHash` (STS4), `inc01.*`/`inc01_staff.*` sinh lại. Số đo chi tiết: `src/HANDOFF_VS1_5B.md`.

**Trạng thái VS1.5 (v0.11.5, Tech Lead tự báo — chưa nghiệm thu, Tester/BA làm việc đó; các số T6/T15/INC-01 dưới đây là của VS1.5, đã được thay bởi đoạn VS1.5B ngay trên):** (1) **T6** đạt theo P-K (224,2 s vs 226,5 s) và mô phỏng tham chiếu độc lập; ~~không đạt công thức nguyên văn Economist (SPEC GAP #1)~~ — công thức Eco đã được **sửa ở v0.10.4**; (2) **T7** đạt: micro 1.770 vs 1.753 (dải ±3% = 1.701..1.806), calculator 1.800; (3) balk **15% = 1.500 bps** (`BalkPolicy`, test từ VS1.3 giữ nguyên); (4) A/B tầng A **0 sai khác**; (5) tie-break bếp không phụ thuộc thứ tự chèn (120 hoán vị × 3 policy); (6) `INC-04` kích hoạt theo hàm băm, **tải lại không re-roll** (fork cho cùng chuỗi). Thêm: T15 (xem SPEC GAP #2), T8-lite/T12, ma trận bất biến FSM (Combined/Split × D/S × 3 mô hình dịch vụ), INC-01 dựng lại độc lập từ log trên 30 hạt giống, đòn bẩy +1 nhân viên giảm khách bỏ (497 → 279). **Chưa làm (đúng phạm vi):** Ledger L1/L2/L4 và `IncidentImpact` (VS1.6/1.7), `PertQuantile`, chế độ Delivery/`RemoteOrder` (VS4.1). **Little's Law đạt:** `L` (lấy mẫu `VisibleQueueLen` mỗi tick) = 0,357 vs `λ·W` (đo từ sự kiện) = 0,355, lệch 0,37% (≤ 3%).

**Phần code hiện có — tái dùng / bỏ (đã đọc `src/`):**

| Thành phần hiện có | Quyết định | Ghi chú |
| :--- | :--- | :--- |
| `SimulationKernel`, `TimeSystem`, `ISimSystem`, `TickContext`, `GameCalendar` | **Tái dùng, mở rộng additive** (VS1.1) | `AdvanceTick()` giữ chữ ký; thêm trường `WorldState`, `LastTickEvents`, `GameClock` |
| `FnbOrderSystem`, `FnbOrderQueue`, `FnbOrderCommand` | **Giữ nguyên → chế độ `Override`/debug** (DEC-132) | Không sửa; guard `DemandSourceMode` chặn tính đôi |
| `LedgerOutbox`, `PendingFnbSale`, `LedgerSystem.PostFnbSale`, `JournalEntry`, `PostgresLedgerStore` | **Tái dùng nguyên vẹn**; **thêm** (VS1.7) `PostFnbLoss`/`PostOperatingExpense` + enum 3341/6423/6429/3311 | DEC-095/096 không đổi; host chia outbox theo company (VS1.6) |
| `KitchenCapacityCalculator`, `FnbFormatProfile`, `MarginBasedCalculator` | **Giữ nguyên làm oracle**; `FnbFormatProfile` thêm `TPrepDineInSec` (VS1.5) | Vai trò đổi: oracle/What-If/kiểm chéo, không phải nguồn số hiển thị |
| `CompanyRuntime`, `CompanyProfiles`, `OrderChannelAllocator`, `DailyChannelReportReader` (Presentation.Shared) | **Tái dùng** (đầu vào menu/CM, đọc báo cáo, Override); `CompanyProfiles` thêm profile **Beverage** (quán nước/cà phê, số từ Eco 1.4/17.1, `[GIA DINH]`) cho lát cắt | `CompanyRuntime` (mỗi request) **không** dùng cho Street: Street cần `StreetSimHost` sống lâu |
| `CapitalPulse.Gateway` (3 endpoint REST, CORS localhost) | **Tái dùng + thêm** endpoint Street, WebSocket, `StreetSimHost` (dev in-process) | Không đổi 3 endpoint cũ; vẫn không chứa logic kinh tế |
| `CapitalPulse.Web` (`index.html`, `app.js`, bảng + khối Three.js) | **Giữ làm bảng điều khiển/debug**; **thêm** `street.html` + `street/view/*.js` | Form nhập số đơn/ngày = **chế độ debug/override**, không còn là trải nghiệm chính (Brief #09 §2) |
| `CapitalPulse.Demo` (console) | **Đóng băng**, giữ làm công cụ Tester/Economist (Override); **không** thêm tính năng | Không xóa (DEC-140): oracle thao tác nhanh |
| `Sim.Tests`, `Gateway.Tests`, `Infrastructure.Tests`, `Demo.Tests` | **Giữ**; thêm bộ test Street (Domain/Application) + bộ vàng `tests/golden/street/` | 166/166 phải xanh sau VS1.1 |
| Chưa có | `Domain.Street`, `Domain.Kitchen.KitchenQueue`, `Application.Street`, `StreetEventStream`, `config/`, `tests/golden/street/` | Toàn bộ là việc mới từ VS1.1 |

**Gói bàn giao mỗi bước cho Tester (đúng §10):** phạm vi thay đổi, lệnh chạy (`dotnet test`, mở `street.html?replay=...` hoặc `?gateway=...`), dữ liệu mẫu (`slice1.events.jsonl`, `sample.street.json`), **rủi ro đã biết**, và **số đo thật** thay cho `[ƯỚC LƯỢNG]` của §20.12. Tech Lead **không tự nghiệm thu** (nguyên tắc làm việc); sau VS1.4 và VS1.8 mời Playtester/chủ dự án xem.

### 20.14. Rủi ro, điểm cần thống nhất, và danh mục DEC

**Rủi ro kỹ thuật (xếp theo mức):**

| ID | Rủi ro | Mức | Biện pháp |
| :--- | :--- | :-: | :--- |
| R-ST-01 | **Số liệu ngày lệch tổng sự kiện** (làm cảnh "nói dối" bảng) — mất niềm tin | Cao | Tầng A bằng 0 trong CI mỗi PR; `DayReconciliationService` runtime; cờ "Lệch đối chiếu"; một nguồn sự thật (§20.5.1) |
| R-ST-02 | **Mobile browser**: overdraw/băng thông tải/GC | Cao | Ngân sách B4 là cổng CI cứng; `InstancedMesh`+LOD+impostor; đo trên 2 máy thật ở VS2.1 |
| R-ST-03 | **Phụ thuộc người quan sát** lọt vào Sim (Store Tick, mã hóa lười có tác dụng phụ) | Cao | `INV-STREET-OBS` + test 0/5 subscriber; encode là hàm thuần ngoài Sim |
| R-ST-04 | **Sai số số học**: float lọt vào Core (`Math.Exp/Log` cho MNL/Poisson) làm hash khác nhau giữa CPU | Cao | Bảng sinh offline + test BigInteger; analyzer `CP0001` mở rộng cho `Domain.Street`; golden 2 process |
| R-ST-04b | **Rò rỉ thông tin giữa 2 người chơi** (doanh thu/giá nội bộ qua stream) | Cao | Hai kênh public/owner; fuzz rò rỉ (VS3.1); mã ≥ 100 chỉ ở owner |
| R-ST-05 | **Đồng hồ máy người chơi** làm sai buổi/giờ | Trung bình | `clk` mọi frame; module `presentationClock.js` duy nhất; test ghi đè `Date` (§20.4A) |
| R-ST-06 | **Phụ thuộc tham số Economist chưa chốt** (`N_region`, ranh giới buổi, `ε`, bảng persona theo buổi, `t_prep` theo định dạng) | Trung bình | Config JSON + `[GIA DINH]`; đổi số không sửa code; golden đổi có chủ ý qua `rulesetVersion` |
| R-ST-07 | **Replay vỡ khi đổi layout/ruleset/ranh giới buổi** | Trung bình | `layoutHash`+`rulesetVersion` bắt buộc; id chỉ thêm; `LayoutMismatchException` |
| R-ST-08 | **Quá tải nhận thức** (đám đông + sự cố + đổi buổi) | Trung bình | Giảm ở tầng hiển thị (gộp/ẩn), không ở Sim; Giảng viên/Designer chốt; Timelapse cấm nhấp nháy |
| R-ST-09 | **Hoạt cảnh ×6 thời gian thực** nhìn "chạy" | Thấp–TB | Designer cách điệu chu kỳ bước; Observe ≤ 0,5 tick/s |
| R-ST-10 | **Client chậm/mạng xấu** gây lệch | Thấp–TB | Hàng gửi giới hạn → `Resync`; `Resume ≤ 30 tick`; `MaxCatchUpTicks=6` |
| R-ST-11 | **Redis/Gateway chết** | Thấp | Sim không chờ Redis; client `Resync`; stateless Gateway |
| R-ST-12 | **Ledger nhiều company trên 1 phố**: `FlushLedgerOutboxAsync` hiện 1 company | Thấp | Host chia outbox theo `CompanyId` (VS1.6), không đổi quy tắc mismatch |
| R-ST-13 | **Auth WebSocket** chưa có ở lát cắt | Thấp (dev) | Vé 1 lần dùng (VS3.1); lát cắt chỉ localhost, **không mở ra mạng** |
| R-ST-14 | **Mật độ/dwell làm vượt trần** (cà phê dwell 90 + `INC-04`) | Trung bình | B1 + validator Little + cap 256 + cảnh báo vận hành, không cắt intent |
| R-ST-15 | **Say chuyển động ở FPP** (người chơi khó chịu/bỏ tính năng) | Trung bình | Không rung đầu mặc định, FOV 60–100°, `ReducedMotion`, chuyển cắt mờ; Designer/Tester kiểm (§20.10A.6) |
| R-ST-16 | **Chunk static (VS2.2) làm tăng draw call Tổng quan sát cổng 120** | Trung bình | Ước +~20 draw (60–80 → 80–100); đo ở VS2.2; vượt ⇒ gộp chunk lớn hơn/giảm prop, **không** nới cổng (DEC-146) |
| R-ST-17 | **Bỏ lỡ sự cố khi nhập vai** (FPP quay lưng) làm hỏng bài học (mối lo Giảng viên) | Trung bình | Thẻ/đếm ngược/chỉ báo hướng là **DOM overlay độc lập camera**, ≤ 1 tick (AVA-6); `camera.changed` để đo |
| R-ST-18 | **Dùng khoảng cách avatar làm điều kiện hợp lệ của lệnh** (lệch DEC-152; tạo "đường ghi" mới) | Thấp–TB | `interactRangeM` chỉ là UX; server validate lệnh như bảng; AVA-4 (thân lệnh giống từng byte) |

**Điểm cần thống nhất với vai trò khác (để vòng đối chiếu):**

| Mã | Gửi | Nội dung |
| :--- | :--- | :--- |
| REQ-TL-INC-01 | Economist + BA | **ĐÃ ĐÓNG** — BA hợp nhất danh mục canonical `INC-01..09` (`06` §2); Tech Lead dùng `defCode` + `legacyRefs`, `unlockTier`, `moscow`, `vs`, `approvedLoIds` (§20.7) |
| REQ-TL-ECO-01 | Economist | Thang oracle đã thực thi đúng T0–T9 (§20.5.1); cần chốt `ε` cho tầng B ở chế độ S, và `H_open`/`T_cancel` mặc định cho T7 |
| REQ-TL-ECO-02 | Economist | **Bảng số nguyên sinh offline**: `FitMilli[format][24]`, `ExpQ32`, `ExpQuantile`, `PertQuantile` — Tech Lead viết công cụ sinh; Economist xác nhận các tham số đầu vào (`β_*`, `τ`, `Rep_ref`…) |
| REQ-TL-ECO-03 | Economist | Mở khóa nhánh "bỏ sau `PrepStarted`" cần `PostFnbLoss` (L1) — Tech Lead làm ở VS1.7 dùng đúng tài khoản 6323/1561/6322/1562 |
| REQ-TL-ECO-04 | Economist | **Phần lớn đã trả lời bởi Economist 18.7** (ranh giới 4 buổi Eco-DEC-120, hệ số nhu cầu theo buổi Eco-DEC-121, `activePeriods`, `lastOrderMinutes`); **còn lại `T_grace`** (= `closingGraceMin`, đề xuất 25 phút) và `personaMixByPeriod` (O-3: ma trận hạt giống từ VS1, IPF từ VS3) |
| REQ-TL-BA-01 | BA | BR-051: **ĐÃ ĐÓNG** (BA sửa BR-051/052 ở `03` v1.10.2; `06` §4): trần Sim 128/96 → 256/192 theo VS, trần vẽ 30 → 60 → 100 có điều kiện, `N` resume bằng delta = **30 tick** (retention Redis 1 ngày game) |
| REQ-TL-BA-02 | BA | **ĐÃ CHẤP NHẬN** (BA thêm AC ở US-101, B-2): khách nền cosmetic **không click được**; kênh trực tiếp 4% gộp vào dine-in (O-5, mặc định BA) |
| REQ-TL-BA-03 | BA | Đồng hồ ngày–đêm: AC "nhìn thấy buổi", **ca nhân viên/lịch mở cửa theo thứ**, edge qua nửa đêm và đóng cửa (đáp §20.4A mục 3) — BA xếp P2 (VS2/VS3, B-3) |
| REQ-TL-DES-01 | Designer 3D | Ngân sách B4 (draw call/tam giác/VRAM/FPS) là **đề xuất Tech Lead**, chờ `phase2/02_pho_song_dong_visual_spec.md` (chưa có khi viết) để đối chiếu; `transitionHalfWindowMinutes`; chu kỳ bước cách điệu ×6; quy tắc ReducedMotion/nhấp nháy |
| REQ-TL-LEC-01 | Giảng viên | Mọi `IncidentDefinition` `enabled=true` cần `approvedLoIds` (BR-049); chống quá tải nhận thức ở tầng hiển thị |
| REQ-TL-TST-01 | Tester | Quy trình kiểm đồng hồ máy sai, tải 60 client, rò rỉ kênh owner, đo hiệu năng 2 thiết bị |
| REQ-TL-DES-02 | Designer 3D | Cho VS2.2 (§20.10A): FOV mặc định/dải (60–100°), độ cao mắt (~1,6 m), bán kính viên nang, collider nội thất/lô, vị trí điểm neo "đi tới quán", `interactRangeM`, ngưỡng LOD0+/LOD0/LOD1 và trần agent mỗi bucket, **ngân sách vẽ theo từng chế độ** (nếu ngặt hơn §20.10A.5 thì là cổng), avatar (thân/tay FPP), ánh sáng cận cảnh; phím chuyển góc |
| REQ-TL-BA-04 | BA | Story + AC cho chuyển góc/di chuyển/tương tác (DEC-151..156); MoSCoW; xác nhận **dải DEC Tech Lead 157..160**; O-12 (diễn giải POV/TPP, kéo lên VS1 hay giữ VS2) |
| REQ-TL-LEC-02 | Giảng viên | Lớp thông tin khi nhập vai, lợi/hại FPP so Tổng quan; chấp nhận cơ chế "thẻ sự cố + chỉ báo hướng độc lập camera" (R-ST-17) và telemetry `camera.changed` làm số đo |

**Danh mục DEC mới của Tech Lead (DEC-130…142; bảng 1 dòng ở §20.0):** DEC-130 context "Street & Pedestrians" · DEC-131 mô phỏng rời rạc trong tick + RNG bộ đếm + không phụ thuộc người quan sát · DEC-132 composite `StreetEngine` slot 8–12 + `StreetPosAdapter` + chế độ nguồn cầu · DEC-133 thực thi thang oracle Eco-DEC-114 (D/S) + `DayReconciliationService` · DEC-134 schema sự kiện/ID/`seq`/versioning/hai kênh · DEC-135 WebSocket ở Gateway + Redis + polling trước · DEC-136 ba tầng trình diễn + cap + cổng CI · DEC-137 đồng hồ trình diễn trễ 1 tick, pause/speed · DEC-138 Street model JSON + NPC cùng engine · DEC-139 khung `Incident` · DEC-140 lộ trình VS1.1..VS4.1 · **DEC-141 `GameClock` là nguồn giờ/buổi duy nhất (Phụ lục A, DEC-115..119)** · DEC-142 intent agent vs khách nền cosmetic phía client (Eco-DEC-110).

**DEC của Tech Lead cho Phụ lục B Brief #09 (v0.11.3; đề xuất số, chờ BA xác nhận dải):** DEC-157 avatar/camera/input/va chạm 100% client, 0 bề mặt server · DEC-158 một scene + một reducer + `ViewState` tách rời · DEC-159 picking giải tích + cùng `CommandBus` · DEC-160 ngân sách chế độ avatar dùng cổng sẵn có, controller tự viết (§20.0, §20.10A). **O-12** (chủ dự án: diễn giải avatar chủ quán + POV/TPP; kéo lên VS1 hay giữ VS2) **không chặn VS1.x**; nếu kéo lên VS1 thì VS1.4 chậm hơn và cổng Camera Phố VS1 (60 draw/60k) trở thành cổng cho cả TPP/FPP ngoài trời.

**Điểm chủ dự án (O-1..O-11, `06` §5) ảnh hưởng Tech Lead — mặc định BA có hiệu lực ngay, không chặn VS1.1–VS1.3:** **O-1** (baseline nhu cầu ~190 khách/ngày ≈ 5.600 đơn/tháng/quán vs 3.500 ly/tháng): trả lời trước **VS1.7** (T2 dùng φ); **O-3** persona theo buổi: ma trận hạt giống từ VS1, IPF từ VS3; **O-4** replay 60 giây lên VS3 (§20.8.6); **O-5** kênh trực tiếp 4% gộp dine-in; **O-6** `PaymentTiming` (VS1.3); **O-7** 4 token màu `styles.css` (trả lời trước **VS1.4**); **O-8** mobile đo-không-cổng tới VS5 (§20.12 B1a); **O-9** "vài chục khách" = mục tiêu nội dung 60, không phải trần Sim. **Quyết định BA áp dụng trực tiếp vào §20:** DEC-146 ("số ngặt hơn là cổng cho tới khi đo thật; nới chỉ bằng DEC mới kèm số đo"), DEC-147 (sự cố nghiệm thu VS1 = INC-01; INC-04 chỉ là fault injector; fixture `Beverage`; thẻ sự cố "pull"), DEC-148 (đoạn phố 200 m / cửa sổ 60 m / `n_street` / `ambientMilli`), DEC-149 (Tối vắt nửa đêm), DEC-150 (mặc định O-1..O-11 có hiệu lực).
**Còn lại là việc của vòng sau (không làm ở vòng tài liệu này):** toàn bộ code VS1.1…VS4.1; cập nhật `src/README.md` khi bắt đầu VS1.1; vòng đối chiếu 5 vai trò (Economist/BA/Giảng viên/Designer/Tech Lead) trước khi giao Tech Lead code theo lát cắt (Brief #09 §5).
