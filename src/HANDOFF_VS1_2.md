# Biên bản bàn giao VS1.2 — Street model (+ sửa 3 bug QA của VS1.1)

Từ: Tech Lead. Cho: Tester/QA. Nguồn: `docs/phase1/04_technical_architecture_spec.md` §20.11/§20.13 (VS1.2) **v0.11.2**; `01_economic_model_spec.md` §18.8.7 (fixture), §2.3 (`h(hour)`); `06_doi_chieu` §4.2 (trần); `phase2/02_pho_song_dong_visual_spec.md` §1.2 (hình học); QA `src/TEST_REPORT_VS1_1.md` (BUG-007/008/009).
Tech Lead không tự nghiệm thu.

## 1. Baseline → kết quả (số thật, từng project riêng, tuần tự)

| Project | Baseline (cuối VS1.1) | Sau VS1.2 |
| :--- | :-: | :-: |
| Sim.Tests | 226 | **305** (+13 sửa bug, +66 VS1.2) |
| Demo.Tests | 11 | 11 |
| Gateway.Tests | 6 | 6 |
| Infrastructure.Tests | 17 | **45** (+28) |
| **Tổng** | **260** | **367** = 260 + 107; 0 fail |

0 warning, 0 error. Build trong `src/` vẫn bị `CapitalPulse.Gateway.exe` (PID 25116, từ 2026-11-20) khóa DLL của Gateway — **không kill**. Sim/Demo/Infrastructure build+test sạch trong `src/` (`--no-incremental`, 0 warning); **cả 4 project + `dotnet build CapitalPulse.slnx` xác nhận trên bản sao sạch** (`src` + `config`, 0 warning/0 error; Gateway 6/6).

## 2. Ba bug của QA (VS1.1) — đã sửa

* **BUG-007:** `EventBuffer` thuộc từng `SimulationKernel`, không còn trong state dùng chung (Kernel chỉ cài `state.Events` trong lúc pipeline chạy rồi gỡ). Test tái hiện đúng kịch bản QA và thêm "fork chạy tiếp cho cùng hash". Chốt phần state vào `StateHash` (agent SoA, heap scheduler + `NextSeq`, bộ đếm id, bộ tích D-mode, RNG vào; buffer sự kiện của tick, cache trình diễn không vào) — ghi ở `WorldState.Events`, spec §20.3.
* **BUG-008:** quét `Domain/**` + `Application/**`, có literal mũ/`f`/`d`/`m`, `Convert.ToDouble`, `Half`, `BitConverter.*Double`; self-check; allowlist 2 mục (cùng 1 file cũ `ITrainingModeClock.cs`: `double` + `1.0`, lý do: metadata tốc độ đồng hồ thực ngoài `AdvanceTick`). Không sửa logic cũ.
* **BUG-009:** `SimEvent` 0..6 đối số + `NodePath`; `EventLogHasher` băm `SchemaTag`, `previousHash`, `eventCount`, và mỗi sự kiện gồm `seq`, `argCount`, `pathLen`. **`seq` vào hash**, lý do: R1 §20.8.6 đòi tái sinh đúng `seq` (client dedupe theo `seq`); BR-052 "liên tục không lỗ"; nếu `seq` nằm ngoài hash, lệch `seq` chỉ lộ qua `NextEventSeq` tổng.
  **Golden đổi có chủ đích (Tester cập nhật vector đã ghi của VS1.1):** digest 20.000 tick (seed 20251117) `0x961BD852520DF065` → **`0x35A346C5A0939B02`**; `EventLogHash` sau 3 ngày (seed 1, chỉ `PeriodChanged`) = `17672442488588267448`; chuỗi 3 sự kiện mẫu (có `NodePath`) = `13062409904373924365`. `StateHash` đổi vì `EventLogHash` nằm trong state. Golden `GameClock` 3 ngày (`0x2687673411DCEBD1`) và golden RNG/Poisson/CounterRng **không đổi**.
* **Spec:** `04` lên **v0.11.2** — CHANGELOG, §20.8.2/§20.8.3 (schema + canonicalBytes + lý do `seq`), §20.3 (sở hữu sự kiện + phần vào `StateHash` + mã mẫu §3.2/§3.4.1 là bản lược giản), §20.4 (PERT chưa có), §20.4A (`transitionHalfWindowMinutes` không vào Sim; V-18-6); đủ 6 điểm lệch của HANDOFF VS1.1 §8.

## 3. Phạm vi VS1.2 (chi tiết bảng file ở `src/README.md`)

`StoreSchedule`/`OpeningInterval` (Domain.Fnb); `NavGraph`, `StreetLayout` (+ `Create`, `LayoutHash`), `StreetLayoutDraft`, `LittleLoadEstimator`, `StreetLayoutRules` (Domain.Street); `StreetLayoutJsonLoader`, `DayPeriodsJsonLoader` (Infrastructure/Config); `config/streets/sample.street.json`, `config/schema/street.schema.json`, `config/clock/day_periods.json` (gốc repo). Không đụng `FnbOrderSystem`, Demo, Gateway, Web, Ledger, công thức kinh tế, `AccountCode` (VS1.7), thứ tự 28 system.

## 4. Đối chiếu tiêu chí §20.13 VS1.2

| # | Tiêu chí | Bằng chứng |
| :-: | :--- | :--- |
| 1 | `layoutHash` giống nhau trên CRLF/LF và thứ tự khóa khác nhau | `StreetLayoutJsonLoaderTests` (CRLF, LF, BOM, minify, đảo khóa 20 hoán vị ngẫu nhiên + đảo ngược, đảo mảng nodes/edges/lots) + `StreetLayoutTests.LayoutHash_*`; golden `e8a4e5db28cd30695472e523a903846915ffe669cad1738b6d426ba52fabd080` |
| 2 | 5 file sai bị từ chối kèm thông báo rõ (id trùng, đồ thị rời, Σppm≠10⁶, closeMin sai, regionId thiếu) | cả ở Domain (`Bad1..Bad5`) và từ JSON (`BadFile1..5`), kèm fuzz 1.000 file mutate (≥ 300 bị từ chối, 0 crash) |
| 3 | Đường ngắn nhất lặp lại 100% | `NavGraphTests` (100 lần; thứ tự khai báo xáo trộn 50 lần; 150 đồ thị ngẫu nhiên vs Floyd–Warshall + đường nhỏ nhất từ điển) |
| 4 | Quán 17:00–26:00: `IsOpen` đúng 01:50 và 02:05 | `StoreScheduleTests` (+ quét 14 ngày, vòng tuần, chồng lấn) |
| 5 | Validator Little từ chối cấu hình > 0,8 × trần Sim (128 VS1–VS2, 256 từ VS3) | `StreetLayoutTests` (ghế 97 đạt / 98 từ chối; trần 128 vs 256; số tay λ/W/tải) |
| 6 | Cửa sổ trình diễn 60 m nằm trọn trong đoạn 200 m | `StreetLayoutTests.PresentationWindow_*` + file mẫu (7.000–13.000 ⊂ 0–20.000) |
| — | Loader `day_periods.json` (Infrastructure) | `DayPeriodsJsonLoaderTests` (mặc định, lệch ±60, 9 cấu hình sai, `transitionHalfWindowMinutes` không vào policy) |

## 5. Số liệu fixture và [GIA DINH] cần xác nhận

Có nguồn: `intentPerDay` 360 (Eco 18.8.7), `hourPpm` (Eco 2.3), `iotaBps` 3000, giờ mở 06–22h, `Beverage`, `orderStations` 1, trần 128/96/30, hình học 200 m/60 m/lô 5×12 m/quán A6 (Designer 1.2), hệ số thứ Sáu 12.200 bps và `sWalk` 7.292 bps (Eco) cho Little.
**[GIA DINH] (Economist/BA/Designer xác nhận):** `seats = 24` (ví dụ §20.11; Eco không ghi), `regionId = 1` + `adminBoundaryVersion = "vs1-fixture"`, `nameKey`, `y` của nút (0/150 cm), `ServiceAndQueueSec = 480` (**[ƯỚC LƯỢNG]** §20.12 B1 — đo thật ở VS1.3/1.5), giới hạn `intentPerDay ≤ 6000`, `nuVisBps ∈ [10.000; 30.000]` (từ "ν_vis ∈ [1;3]" §20.4), `lenCm ≥ khoảng cách thẳng` (kiểm tra hợp lý của Tech Lead).

## 6. Rủi ro đã biết

1. Schema JSON chưa được **máy** thực thi trong build (không thêm package); đã có test đồng bộ tên trường schema ↔ bản nháp ↔ file mẫu. Nếu muốn kiểm schema tự động trong CI cần chọn thư viện (vd `JsonSchema.Net`) — việc nhỏ, chờ quyết định.
2. Little là cận trên bảo thủ; không thay đo thật. V-18-1 (F_ped ↔ thông lượng vật lý) chưa làm (cần mật độ Region, VS3.1).
3. `dow` theo `Day % 7`, chưa gán tên thứ cho Day 0.
4. `NavGraph.Route` O(V²)/lần gọi; VS1.3 đo CPU thật rồi mới cache.
5. Test fuzz và test process riêng (VS1.1) cần `dotnet` trong PATH.
6. `personaMixByPeriod`, `lastOrderMinutes`/`T_grace` chưa có trong layout (VS1.3/VS1.7).

## 7. Việc còn lại (VS1.3 — không làm ở bước này)

Agent FSM + scheduler đã có khung (`StreetEventScheduler`) → bảng chuyển trạng thái exhaustive, `DemandMode.D` (error-diffusion/`QuotaAllocator`), `FixedChoiceModel`, quầy gọi món + bếp giả, `ShiftChanged`/`StorefrontState` (dùng `StoreSchedule.NextToggleTick`), `PaymentTiming` trong `FnbFormatProfile`, `StreetState` SoA (vào `StateHash` theo quy tắc ở §2), `slice1.events.jsonl` + `EventLogHash` vàng 2 process, đo CPU/sự kiện thật.
