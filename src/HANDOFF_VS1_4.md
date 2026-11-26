# Biên bản bàn giao VS1.4 — `street.html` (replay) + điều kiện QA của VS1.2/VS1.3

Từ: Tech Lead. Cho: Tester/QA (kiểm cùng lượt), BA (mục 8), chủ dự án (mục 7). Nguồn: `docs/phase1/04_technical_architecture_spec.md` v0.11.4 (§20.2, §20.8, §20.10, §20.13), `01_economic_model_spec.md` §18.9 (v0.10.3), `docs/phase2/02_pho_song_dong_visual_spec.md` v1.0.2, `src/TEST_REPORT_VS1_2_VS1_3.md`.
Tech Lead không tự nghiệm thu. Thanh toán vẫn **chưa nối Ledger** (VS1.6/1.7). Mốc làm/tiếp tục: `src/CHECKPOINT_VS1_4.md`.

## 1. Baseline → kết quả (số thật, từng project riêng, tuần tự)

| Project | Baseline (cuối VS1.3) | Sau VS1.4 |
| :--- | :-: | :-: |
| Sim.Tests | 373 | **386** (+13) |
| Demo.Tests | 11 | 11 |
| Gateway.Tests (bản sao sạch) | 6 | 6 |
| Infrastructure.Tests | 52 | **62** (+10) |
| **Tổng** | **442** | **465** = 442 + 23; 0 fail, 0 warning |

Gateway.Tests chạy trên bản sao sạch (`src` + `config` + `tests` + `docs`, không `bin/obj`) vì `CapitalPulse.Gateway.exe` (PID 25116) vẫn khóa `Gateway\bin`; **không kill**. Không chạy test trên `slnx`. Host mới `CapitalPulse.Web.Host` đã thêm vào `CapitalPulse.slnx` (build 0 warning).

## 2. Điều kiện của QA trước VS1.4 (A)

| # | Điều kiện | Kết quả |
| :-: | :--- | :--- |
| 1 | Chốt bảng mã `04` §20.8.2 | **Xong** — §20.8.2a (`reasonCode`, `channel`, `method`, `emotion`, `Despawned.outcome`, `StoreDecision.outcome`, `openState`, `persona`, `itemCode`, `stationId`); mã sự kiện mới 19 `WaitingSeat`; trường cuối `OrderPlaced.stationId`, `StorefrontState.nextToggleTick`; code khớp (`StreetEventCodes`, `StreetEventJsonEncoder`) |
| 2 | Sơ đồ §20.2 có cạnh `Paying→Seated` | **Xong** (spec v0.11.4; FSM còn 24 cạnh, `AgentStateMachineTests` đối chiếu bảng độc lập). `07` FSM-2 thuộc BA — văn bản đề xuất ở mục 8 |
| 3 | Wire/golden (BUG-013, BUG-014) | **Xong** — mỗi tick có 1 frame `d` (`seq:[từ,đến]` hoặc `[]`, khóa `tick`, `h`, `sum`); `hello`/`end`; `JoinedQueue.stationId = 0` ("chưa gán quầy", quầy gán lúc bắt đầu gọi món). Thay đổi golden ghi ở mục 4 |
| 4 | BUG-010 theo Eco §18.9 | **Xong** — đồng hồ kiên nhẫn `EnterConfirmed → PrepStarted`, `T_i = 90 s + Exp` kẹp 45 phút, ghế giữ **trước** hàng (hết ghế: `WaitingSeat` trong cùng đồng hồ; không còn "đã gọi mà chưa có ghế"), `StationLayout` Combined (1 server giữ khách đến hết) / Split, dwell ≤ 150 phút. 3 ví dụ tay (bỏ ở hàng 190 s, bỏ ở chỗ ngồi 270 s, hoàn tất) trong `StreetPatienceOracleTests` |
| 5 | BUG-012 kịch bản ít ghế | **Xong** — I=5000, 14 ghế, seed 21, 3 ngày trong bộ bất biến (`StreetInvariants.Check`: `JoinSec + PatienceSec ≥ tickEnd`, Combined độc quyền quầy, dwell ≤ 150). **Mutation check:** tắt kiên nhẫn của `WaitingSeat` ⇒ 5 test oracle đỏ (bắt đúng BUG-010); đã khôi phục engine |
| 6 | BUG-011 scanner, BUG-015 kernel fault, gap #9 | **Xong** — `NoFloatInVs11SourceTests` v2 (quét `Domain/**` + `Application/**`, bóc chuỗi/chú thích bằng máy trạng thái, allowlist, tự kiểm); `SimulationKernel.IsFaulted` (ném `InvalidOperationException` ở mọi `AdvanceTick` sau lỗi giữa tick); `StreetState` ra khỏi `WorldState` thành `IWorldStateExtension` |

## 3. VS1.4 — phạm vi và cách chạy

Mới: `Application/Street/StreetFrames.cs`; `Presentation.Shared/Street/StreetViewReducer.cs` (+ `StreetFrameReader`, `ClientDesyncException`); `CapitalPulse.Web/street.html`, `street-selftest.html`, `street/street.css`, `street/view/{reducer/canon.js, reducer/reducer.js, geometry.js, timeline.js, light.js, hud.js, ambient.js, archetypes.js, scene.js, app.js, presentationClock.js}`, `street/test/selftest.js`; `CapitalPulse.Web.Host` (host tĩnh: `/` = Web, `/config`, `/golden`; chỉ đọc); test `Infrastructure.Tests/{SliceRecorder, StreetViewReducerTests, StreetViewerBrowserTests}`. `styles.css`: chỉ **giá trị** 4 token (`--pos #3DD68C`, `--warn #D4A24C`, `--neg #FF6B6B`, `--blue #4C9FD4`) trong `body.street` (O-7: không đổi tên/bố cục; `index.html` giữ `--ok/--warn/--bad` cũ). Không đụng Demo/Gateway/`FnbOrderSystem`/Ledger/`docs/` (ngoài `04` đã được phép).

```
cd src
dotnet test CapitalPulse.Sim.Tests
dotnet test CapitalPulse.Demo.Tests
dotnet test CapitalPulse.Infrastructure.Tests      # gồm P-SNAP, golden, 2 tiến trình và StreetViewerBrowserTests (Edge headless)
# Gateway.Tests: chạy trên bản sao sạch nếu Gateway.exe cũ còn khóa bin
dotnet run --project CapitalPulse.Web.Host         # http://localhost:5173/street.html ; /street-selftest.html
# tái sinh golden (chỉ khi cố ý đổi hành vi):  CP_REGEN_GOLDEN=1 dotnet test CapitalPulse.Infrastructure.Tests --filter StreetSliceGoldenTests
```
`CP_REQUIRE_BROWSER=1` ⇒ thiếu Edge là lỗi (CI); mặc định test trình duyệt tự bỏ qua và ghi rõ.

## 4. Thay đổi golden CÓ CHỦ Ý (ghi theo yêu cầu điều phối)

`tests/golden/street/slice1.events.jsonl` và `slice1.snapshots.jsonl` đã **sinh lại**. Lý do: (1) wire v0.11.4 (frame mỗi tick, `seq` khoảng, `h`, `sum`, `hello.rulesetVersion = "vs1.4-d"`); (2) mã 19 `WaitingSeat`, `OrderPlaced` thêm `stationId`, `StorefrontState` thêm `nextToggleTick`, `JoinedQueue.stationId = 0`; (3) luồng Eco §18.9 (kiên nhẫn từ `EnterConfirmed`, ghế trước hàng, Combined) đổi chuỗi sự kiện; (4) `StateHash` có thẻ `"STS2"` cho `StreetState` mới (cột đi bộ/`JoinSeq`/`StationIdx`...). **Không đổi:** golden VS1.1 (`GameClock`) và VS1.2 (layout hash); hash cũ giữ nguyên vì khối street chỉ được băm khi có. `slice1.snapshots.jsonl` mới: mỗi tick 1 dòng `{tick, fnv}` (FNV-1a 64 của snapshot chuẩn tắc), mỗi 30 tick và tick cuối kèm snapshot đầy đủ — **C# và JS đọc cùng file** (JS tính FNV bằng BigInt, khớp từng tick).

## 5. Đối chiếu tiêu chí §20.13 VS1.4

| # | Tiêu chí | Bằng chứng |
| :-: | :--- | :--- |
| 1 | P-SNAP 10.000 bước | C#: `StreetViewReducerTests` (≥ 10.000 bước trên seed lát cắt, kịch bản ít ghế, 2 quán, HotPot; phát hiện lệch `seq`/`sum` ⇒ `ClientDesyncException`). JS: selftest "P-SNAP JS" (reducer ≡ golden từng tick + fold từ mọi keyframe) |
| 2 | Xem được 10 khách đi → xếp hàng → gọi → nhận → trả → rời, khớp log | Reducer/timeline dựng từ đúng sự kiện; **số liệu thật** qua anh chụp headless ở 16:20 / 16:28 / 18:20 (khách ngồi, vòng cảm xúc, hàng). **Con người chưa xem trực tiếp** (mục 7) |
| 3 | ≤ 60 draw call, ≤ 60k tam giác, ≤ 30 intent + ≤ 20 nền, 60 FPS | Đo `renderer.info` (tính cả pass bóng): **20 draw call, 11,9k–14,6k tam giác** (test `StreetHtml_Renders_WithinB1aBudget...` khẳng định ≤ 60/≤ 60k); cổng vẽ 30 intent + ≤ 20 nền hằng số trong `scene.js`/`ambient.js`. **FPS chưa đo trên iGPU thật** (headless dùng SwiftShader, FPS vô nghĩa) — chạy `?perf=1` trên máy dev |
| 4 | Nội suy không nhảy > 1 chiều dài bước/khung ở 60 FPS | Selftest: bước lớn nhất ≤ 0,7 m/khung ở **4x** trên toàn bộ agent của golden |
| 5 | Ghi đè `Date` +9 giờ ⇒ nhãn buổi/ánh sáng không đổi | Selftest (ghi đè `Date`); quét mã nguồn: chỉ `presentationClock.js` được chạm đồng hồ máy, reducer không biết camera/avatar/input |
| 6 | T1 khách nền không chạm sổ | Khách nền chỉ ở client (`ambient.js`, hàm thuần của `(ambientMilli, t)`), không có `agentId`/sự kiện/hash; Ledger chưa nối (VS1.6) nên T1 đúng theo cấu trúc — test Sim-Ledger của T1 thuộc VS1.6 |

Khác: HUD giờ + buổi + giờ mở cửa kế tiếp, 4 token ở vòng cảm xúc (chờ `--warn`, trả tiền `--blue`, hài lòng `--pos`, bỏ đi `--neg`; ngưỡng `emotion` 7.000/4.000 theo §20.8.2a), ánh sáng 11 khóa smoothstep (liên tục qua 18:00 và nửa đêm — selftest), pause/1x/2x/4x, telemetry `speed.changed` (mảng `window.__cpTelemetry`; `incident.*`, `lever.changed` chưa có nguồn trong replay).

## 6. Quyết định kỹ thuật, đánh đổi, phương án B

1. **Timeline: khách đi bộ từ chỗ hiện tại tới đích bằng chính tốc độ đi bộ** (Sim không có hình học nội thất) thay vì "dồn hàng 400 ms" cố định của §20.10 mục 2 — để vị trí là hàm thuần của `(sự kiện, t)` và không nhảy ở 4x. Cái giá: khách tới chỗ xếp hàng/ghế trễ tối đa `D/1,2 m/s` (≤ 12 giây game) so với giây sự kiện. B: trượt mượt cố định theo thời gian thực (cần trạng thái thời gian thực, mất tính hàm thuần). **Cần cập nhật `04` §20.10 mục 2 ở lượt tài liệu sau** (SPEC GAP, chưa sửa vì nằm ngoài §20.8/§20.2 được phép).
2. **Trình diễn không có lookahead sang tick sau**: tại giây `t` của tick T đã nạp frame ≤ T (đúng §20.10 mục 1: dữ liệu của tick đang hiển thị đã có); sự kiện có giây > `t` chưa ảnh hưởng vị trí.
3. **Replay đọc file qua host tĩnh** (ES module không chạy từ `file://`); B: nhúng JSON vào HTML (bỏ host) — loại vì phình file và lệch golden.
4. **Three.js 0.169.0 từ CDN `unpkg`** (ghim phiên bản + SRI trong importmap) — cần Internet lần đầu; B: vendor `three.module.min.js` (VS2.1). Cường độ đèn nhân π (r155+ dùng đơn vị vật lý).
5. **`ambientMilli` → số khách nền** `round(20 × milli / 1000)`, quỹ đạo là hàm thuần của `t` (không ngẫu nhiên máy).
6. Hàng ngang đáy chân trời K9/K10: spec chỉ nêu "ánh `#FFB357`"; Tech Lead pha 20%/12% vào trời đỉnh để ra màu chân trời (`#494045`, `#302C37`) — Designer nên xác nhận.

## 7. Chủ dự án / Tester cần nhìn bằng mắt (không có GUI trong môi trường tạo)

Chạy `dotnet run --project src/CapitalPulse.Web.Host`, mở `http://localhost:5173/street.html` và kiểm: (a) 16:00-18:25: ánh sáng chuyển mượt Chiều → hoàng hôn → đèn đường bật, nhãn CHIỀU→TỐI đổi lúc 18:00 mà **không giật sáng**; (b) khách đi từ mép khung vào quán, đứng hàng, ngồi ghế (vòng `--warn`/`--blue`/`--pos`), rời đi — **có đúng cảm giác "phố sống"** không; (c) nhịp đi bộ ở 1x (7,2 m/s thực do ×6 — Designer cách điệu) có chấp nhận được không; (d) đọc được vòng cảm xúc ở zoom 34 m mặc định; (e) biển hiệu "CÀ PHÊ · A6" hiển thị đủ dấu tiếng Việt (ảnh headless chụp ở một số cỡ thấy mất dấu — có thể do phông; cần xem trên trình duyệt thật); (f) FPS bằng `?perf=1` trên iGPU (cổng 60, sàn 45); (g) màu 4 token có đúng mong muốn (O-7 vẫn là **mặc định của BA, chủ dự án chưa trả lời**).

## 8. Đề xuất cho BA — `docs/phase1/07_test_plan_vs1.md` TC-VS1-FSM-2 (BA sở hữu, Tech Lead KHÔNG sửa)

Thay dòng 89 bằng:
`| TC-VS1-FSM-2 | Thứ tự theo §18.9/§20.2 v0.11.4: [WaitingSeat →] JoinedQueue → OrderPlaced → PrepStarted → PrepCompleted → Served → PaymentStarted → PaymentCompleted → (dine-in AtPickup: Seated →) LeftStore → Despawned. Ghế được giữ TRƯỚC hàng đặt món (không có trạng thái "đã gọi món mà chưa có ghế"); AfterDwell (lẩu/cơm): Seated → … → PaymentStarted/PaymentCompleted sau dwell; bỏ về chỉ trước PrepStarted (BalkedInQueue) hoặc không bao giờ trả tiền trước; tick không giảm; seq liên tục; AtPickup trả khi nhận món | log | VS1.3 | US-100 AC1 |`

## 9. Rủi ro đã biết

1. **Chưa có mắt người** trên `street.html` (mục 7); anh chụp headless đã đọc bằng công cụ xem ảnh nhưng không thay được cảm nhận.
2. FPS thực chưa đo; đo trên iGPU bằng `?perf=1`. `js ms` đo trong `window.__cpPerf`.
3. Replay chỉ 147 tick (16:00-18:26, ~10 khách): hàng đợi thường ≤ 1 người; cần kịch bản dài hơn/đông hơn để xem tràn hàng (có thể sinh `slice` khác bằng `SliceRecorder` rồi `?replay=`).
4. Chưa có `Resync`/snapshot đầu vào ở client (replay nạp từ đầu); keyframe chỉ dùng cho kiểm P-SNAP — VS1.8.
5. Chưa có tuỳ chọn chọn khách/theo dõi (VS2.1) và **không có avatar/FPP/TPP** (VS2.2, đúng phạm vi).
6. Timeout/độ ổn định Edge headless: đồng hồ ảo không tiến đều ở một số lần chạy — test "phát hết replay" thử tối đa 3 lần.
7. CPU Sim đo ở Debug (như VS1.3).
