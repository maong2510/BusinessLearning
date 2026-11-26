# Biên bản bàn giao VS1.1 — nền tất định + đồng hồ ngày–đêm

Từ: Tech Lead. Cho: Tester. Nguồn: `docs/phase1/04_technical_architecture_spec.md` §20.13 (VS1.1), §20.2/20.3/20.4/20.4A, DEC-130/131/141;
`01_economic_model_spec.md` §18.7.1 + §18.8.6 (ranh giới buổi, dayIndex); `06_doi_chieu_pho_song_dong.md` §7 #13 (baseline).
Tech Lead **không tự nghiệm thu** — mục "Kết quả" dưới đây là số tự chạy, Tester kiểm lại độc lập.

## 1. Baseline trước khi code (checklist #13) — số thật

Chạy 2026-11-23, `dotnet build CapitalPulse.slnx` = 0 warning, 0 error; `dotnet test` **từng project riêng, tuần tự** (Postgres local đang chạy):

| Project | Passed / Total |
| :--- | :-: |
| CapitalPulse.Sim.Tests | 132 / 132 |
| CapitalPulse.Demo.Tests | 11 / 11 |
| CapitalPulse.Gateway.Tests | 6 / 6 |
| CapitalPulse.Infrastructure.Tests | 17 / 17 |
| **Tổng** | **166 / 166** (khớp kỳ vọng) |

## 2. Phạm vi thay đổi

Mới (chi tiết bảng file/layer ở `src/README.md`, mục "MỚI — VS1.1"): `Primitives/{SplitMix64, Xoshiro256StarStar, Fnv1a64, IUniformU32, FixedMath, FixedMathTables.g}`,
`Simulation/{RngStream, RngStreams, StateHasher(+EventLogHasher), SimEvent(+SimEventCodes), EventBuffer}`, `Time/{DayPeriod, DayPeriodPolicy, GameClock, SimSecond}`,
`Street/{CounterRng, PoissonInt, StreetEventScheduler}` (context "Street & Pedestrians", `Domain.Street`, DEC-130).

Sửa ADDITIVE: `WorldState` (thêm trường + `CreateSeeded`), `TimeSystem` (ctor tham số tùy chọn; chốt `Clock`, phát `PeriodChanged`),
`SimulationKernel` (ctor không đổi; thêm `LastTickEvents`; cuối tick ghi `EventLogHash` + `StateHash`). `AdvanceTick()` giữ chữ ký; thứ tự pipeline không đổi;
`TickContext` vẫn 3 trường. **Không đụng**: `FnbOrderSystem`, Demo, Gateway, Web, `LedgerSystem`, `MarginBasedCalculator`, công thức kinh tế, `AccountCode`, `docs/`.

## 3. Cách chạy

```
cd src
dotnet build CapitalPulse.slnx           # TẮT mọi CapitalPulse.Gateway.exe đang chạy trước (khóa DLL, lỗi MSB3021, không phải lỗi mã)
dotnet test CapitalPulse.Sim.Tests
dotnet test CapitalPulse.Demo.Tests
dotnet test CapitalPulse.Gateway.Tests
dotnet test CapitalPulse.Infrastructure.Tests     # cần Postgres local
```
Không dùng `dotnet test CapitalPulse.slnx` gộp (rủi ro #22). Tái sinh bảng toán (chỉ khi cố ý đổi bảng): `CP_REGEN_FIXEDMATH_TABLES=1 dotnet test CapitalPulse.Sim.Tests --filter FixedMathTableGeneratorTests`.

## 4. Kết quả tự chạy (sau khi code)

| Project | Passed / Total |
| :--- | :-: |
| CapitalPulse.Sim.Tests | **226 / 226** (132 cũ + **94 mới**) |
| CapitalPulse.Demo.Tests | 11 / 11 |
| CapitalPulse.Gateway.Tests | 6 / 6 |
| CapitalPulse.Infrastructure.Tests | 17 / 17 |
| **Tổng** | **260 / 260** = 166 + 94; 0 fail |

Build từ đầu (bản sao sạch của `src/`, không bin/obj): `dotnet build CapitalPulse.slnx` = **0 warning, 0 error**. Ghi chú trung thực: build trong chính `src/` bị lỗi sao chép DLL vì một tiến trình
`CapitalPulse.Gateway.exe` (PID 25116, khởi động từ 2026-11-20, không phải của lượt này) đang khóa `Gateway\bin`; tôi **không tắt** tiến trình đó. Vì vậy Gateway.Tests được xác nhận trên bản sao
sạch (6/6, cùng mã nguồn), còn Sim/Demo/Infrastructure chạy cả trong `src/` lẫn bản sao với cùng kết quả. Tester nên tắt Gateway cũ rồi chạy lại trong `src/`.

Đối chiếu tiêu chí §20.13 VS1.1:

| # | Tiêu chí | Bằng chứng |
| :-: | :--- | :--- |
| 1 | Vector vàng xoshiro256** khớp tham chiếu | `HashAndRngPrimitivesTests` (state {1,2,3,4}: 11520, 0, 1509978240, …; SplitMix64 seed 1234567; FNV-1a chuẩn) |
| 2 | Poisson 1e5 mẫu λ=0,905, mean ∈ [0,895; 0,915] | `PoissonIntTests` — đo thật: mean = 0,90769 (seed 20251117) |
| 3 | Bảng `Exp*` ≤ 1 ULP so BigInteger | `FixedMathTests` (4.001 + 16.385 điểm bảng + quantile 1.024; nội suy ≤ 1e-6 trên ~19,8k điểm) — thực tế 0 ULP vì bảng sinh bằng chính tham chiếu |
| 4 | Quét 1.440 phút, 8 biên, qua nửa đêm | `GameClockTests` (oracle độc lập bằng chuỗi `if`; 360/180/240/660 phút) |
| 5 | 2 lần cùng process + 1 process riêng ⇒ StateHash từng tick bằng nhau | `Vs11DeterminismGuardTests` (20.000 tick, `dotnet test` con), golden digest `0x961BD852520DF065` |
| 6 | Thêm RngStream không đổi chuỗi stream cũ | `RngStreamsTests` (golden 13 stream + stream i chỉ phụ thuộc `(seed,i)`) |
| 7 | 166/166 cũ xanh, 0 warning mới | xem trên (0 warning toàn solution) |
| — | Cấm float/double/Math.Exp trong `Domain.Street` | `NoFloatInVs11SourceTests` (test quét mã, có self-check; repo chưa có analyzer CP0001/CP0002) |

## 5. Dữ liệu mẫu / golden

* `GameClock` 3 ngày: hash chuỗi `(Day, MinuteOfDay, Period)` 4.320 tick = `0x2687673411DCEBD1` (`GameClockTests`), kèm 8 hàng tường minh.
* `PeriodChanged`: tick 300, 660, 840, 1080, 1740, 2100, 2280, 2520, 3180, 3540, 3720, 3960 (không có tại 1440: Tối → Tối).
* Seed mẫu `20_251_117`: golden `RngStreams` (13 số), `CounterRng` (3 số), `PoissonInt` λ=0,905 (20 số) trong test.

## 6. Quyết định đáng để Tester nhìn kỹ (đã ghi trong README)

1. `DayPeriodPolicy` ép V-18-6 (4 mốc tăng ngặt, mỗi mốc lệch ≤ ±60 phút so với 05/11/14/18h) — Economist §18.7.1. Thử cấu hình ngoài miền ⇒ `ArgumentException`.
2. `PeriodChanged` suy từ **hàm thuần của tick** (`Of(minute(tick-1)) ≠ Of(minute(tick))`), không từ state trước ⇒ không phụ thuộc state khởi tạo; `NextEventSeq` luôn tăng dù không có người nhận.
3. `WorldState.Events` là tham chiếu `EventBuffer` (Kernel cài), không nằm trong `StateHash`; nội dung vào `EventLogHash`. `default(WorldState)` và `new WorldState{Tick=n}` cũ vẫn chạy.
4. `RngStreams` chưa gieo (`default`) ném `InvalidOperationException` khi rút — dùng `WorldState.CreateSeeded`.
5. `StateHash` mỗi tick; chế độ "Release mỗi 1.440 tick" của §3.2 chưa làm.

## 7. Rủi ro đã biết

* Test `SeparateProcess_ProducesSameDigest` gọi `dotnet test <dll>` lồng (~3–5 s); CI cô lập không có `dotnet` trong PATH sẽ cần tách bước.
* `ExpQ32` kẹp x ngoài [−8, +8]; `PERT quantile` chưa làm (VS1.5, cần tham số sự cố).
* Build trong `src/` lỗi nếu Gateway đang chạy (xem mục 4).
* `FixedMathTables.g.cs` 273 KB sinh tự động — không sửa tay (test báo lệch).

## 8. Điểm spec thiếu / mâu thuẫn (KHÔNG sửa `docs/`, chờ chủ sở hữu)

1. **§3.4.1 vs §20.2:** `RngStreams` mẫu dùng `fixed ulong` (cần `unsafe`) và `Count = 12`; §20.2 nâng lên 13. Thực hiện bằng `[InlineArray]`, Count = 13. Nên cập nhật mã mẫu §3.4.1.
2. **§3.2 vs thực tế kernel:** mã mẫu `AdvanceTick()` trả `TickResult` và gán `_state.Tick` sau pipeline; code hiện tại trả `WorldState` và `TimeSystem` chốt `Tick` (có test kiến trúc). §20.3 đã nói giữ chữ ký — đề nghị §3.2 ghi rõ đây là bản lược giản.
3. **§20.3 "`StreetState.Events`" vs §3.2 `EventBuffer` trong Kernel:** VS1.1 chưa có `StreetState`; tôi đặt `WorldState.Events` (xem mục 6.3). Cần thống nhất khi VS1.3 thêm `StreetState`.
4. **§20.4 "Erlang-4 / PERT quantile":** PERT không có bảng tham số trong §20.7 đủ để sinh bảng ở VS1.1; chỉ làm `ExpQuantileQ16`. Cần Economist chốt `(min, mode, max)` sự cố trước VS1.5.
5. **§20.8 canonicalBytes `u8 sec`:** hiểu là giây trong phút (0..59), `Seq` không vào hash — cần BA/Tech Lead xác nhận khi thiết kế schema v1 (VS1.4).
6. **`DayPeriodPolicy` khai báo `transitionHalfWindowMinutes` (§20.4A mục 5)** nằm cùng file `day_periods.json` nhưng là tham số **trình diễn** (client); không đưa vào Sim Core — chỉ `startMinutes[4]` vào Sim + `rulesetVersion`.

## 9. Việc còn lại cho VS1.2 (không làm ở bước này)

JSON Schema + `StreetLayoutJsonLoader` + `StreetLayout.Create` + `NavGraph` (đường ngắn nhất tất định, tie-break theo node id) + `StoreSchedule` (mở/đóng cửa, qua nửa đêm, `closeMin > 1440`) + `config/streets/sample.street.json`
(1 phố, 3 lô, 1 quán Beverage; đoạn mô phỏng 200 m + cửa sổ trình diễn 60 m; `layoutHash` bất biến CRLF/LF); validator Little (trần Sim 128 ở VS1–VS2); loader `config/clock/day_periods.json` (Infrastructure) nối vào `DayPeriodPolicy`.

## 10. Cập nhật sau QA (v0.11.2, xem `HANDOFF_VS1_2.md` §2)

BUG-007/008/009 đã sửa. **Golden đổi có chủ đích:** digest 20.000 tick `0x961BD852520DF065` → `0x35A346C5A0939B02` (schema `SimEvent` v1 + `seq` vào hash). `Events` không còn nằm trong state dùng chung (Kernel sở hữu buffer). Mục 6.3 và mục 8.3 ở trên được thay bằng quy tắc mới. Số test VS1.1 sau sửa: Sim.Tests 239.
