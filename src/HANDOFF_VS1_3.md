# Biên bản bàn giao VS1.3 — Agent FSM + scheduler + cầu D + quầy/bếp giả + log vàng

Từ: Tech Lead. Cho: Tester/QA (kiểm VS1.2 + VS1.3 cùng lượt). Nguồn: `docs/phase1/04_technical_architecture_spec.md` §20.2/20.3/20.4/20.13 (v0.11.2); `07_test_plan_vs1.md` (TC-VS1-A4, FSM-1/2, DET-1, DEM-1, PERF-2, T0); `01_economic_model_spec.md` §18.1–18.3, 18.8.5–18.8.7, 2.7, 2.8, 3.3.
Tech Lead không tự nghiệm thu. Thanh toán **chưa nối Ledger** (VS1.7): chỉ phát sự kiện `PaymentCompleted` (không số tiền, BR-050).

## 1. Baseline → kết quả (số thật, từng project riêng, tuần tự)

| Project | Baseline (cuối VS1.2) | Sau VS1.3 |
| :--- | :-: | :-: |
| Sim.Tests | 305 | **373** (+68) |
| Demo.Tests | 11 | 11 |
| Gateway.Tests | 6 | 6 |
| Infrastructure.Tests | 45 | **52** (+7) |
| **Tổng** | **367** | **442** = 367 + 75; 0 fail |

0 warning, 0 error (`--no-incremental`). `CapitalPulse.Gateway.exe` (PID 25116, từ 2026-11-20) vẫn khóa `Gateway\bin` nên không build `slnx` trong `src/`; **không kill**. Sim/Demo/Infrastructure build+test sạch trong `src/`; cả 4 project + `dotnet build CapitalPulse.slnx` xác nhận trên **bản sao sạch** (`src` + `config` + `tests`): 0 warning/0 error, Gateway 6/6.

## 2. Phạm vi

Mới: `Domain/Street/{AgentStateMachine, StreetMath, StreetParams, StreetState, StreetEventCodes}`, `Domain/Fnb/PaymentTiming` (+ trường tùy chọn `FnbFormatProfile.PaymentTiming`), `Application/Street/{StreetEngine, ICustomerChoiceModel(+FixedChoiceModel), StreetParamsFactory(+Slice1Scenario)}`, `Infrastructure/Street/StreetEventJsonEncoder`, `tests/golden/street/slice1.events.jsonl`.
Sửa ADDITIVE: `WorldState.Street`, `SimulationKernel(street:)` + `Street`/`CaptureStreet()`, `StateHasher` (khối street chỉ khi có), `StreetEventScheduler.Clone/HashInto`. **Golden VS1.1/VS1.2 không đổi** (hash cũ giữ nguyên vì khối street chỉ thêm khi có).
Không đụng: `FnbOrderSystem`, Demo, Gateway, Web, `LedgerSystem`, `MarginBasedCalculator`, `AccountCode`, thứ tự 28 system, `docs/`.

## 3. Cách chạy

```
cd src
dotnet test CapitalPulse.Sim.Tests
dotnet test CapitalPulse.Demo.Tests
dotnet test CapitalPulse.Gateway.Tests          # tắt Gateway.exe cũ trước, hoặc chạy trên bản sao sạch
dotnet test CapitalPulse.Infrastructure.Tests   # cần Postgres cho các test Postgres cũ; test VS1.2/1.3 không cần
# tái sinh golden (chỉ khi cố ý đổi hành vi):  CP_REGEN_GOLDEN=1 dotnet test CapitalPulse.Infrastructure.Tests --filter StreetSliceGoldenTests
```

## 4. Đối chiếu tiêu chí §20.13 VS1.3

| # | Tiêu chí | Bằng chứng |
| :-: | :--- | :--- |
| 1 | Test **exhaustive** mọi cặp (state, trigger) hợp lệ/bất hợp lệ | `AgentStateMachineTests`: 11 state × 23 trigger = **253 cặp** so bảng độc lập (23 cạnh hợp lệ = 20 cạnh sơ đồ với 2 cạnh gộp 2 trigger + 1 cạnh SPEC GAP); không state bẫy (BFS tới `Retired`); 2.000 hành trình ngẫu nhiên đúng 1 outcome |
| 2 | Bất biến FSM 1–6 trên 1.000 seed | `ThousandSeeds_FsmInvariants_AndT0Conservation_Slice`: đúng 1 `Despawned`/agent; `#Spawned = #Despawned + #active` (kiểm tính nhất quán StreetState **mỗi tick**, mỗi 10 seed, và cuối mọi seed); thời gian không giảm; mọi OrderPlaced đúng 1 sự kiện kết thúc; `Seq` liên tục không lỗ; outcome khớp log |
| 3 | Mọi agent kết thúc trong `T_max` | `AssertAgentLogs` dùng T_max = 240 phút game (test plan TC-VS1-FSM-1, `[GIA DINH: BA→Economist]`); công thức §20.2 (3×patience+dwell+travel) không kiểm riêng |
| 4 | Cùng seed ⇒ `EventLogHash` bằng nhau 2 process | `StreetSliceGoldenTests.SeparateProcess_*` (`dotnet test` con; so `eventLogHash`, `stateHash`, digest hash từng tick) |
| 5 | **T0 (D)**: Σ intent/ngày lệch < 1 so `I·d·s·ω` | `T0_FullDay_*`: 257 vs 257,2858; `T0_ThreeDays_*`; slice: đúng 18 agent mọi seed (45 tick × 0,407331 = 18,33) |
| — | TC-VS1-FSM-2 thứ tự sự kiện, AtPickup trả khi nhận món | `Slice_AtPickup_Beverage_FsmTwoOrder_*` (Served và PaymentStarted cùng giây; dine-in: PaymentCompleted trước Seated) |
| — | TC-VS1-DEM-1 `h(hour)` hằng số theo giờ | `DemandCalculator`: ppm theo giờ, Σ ppm = 10⁶ (VS1.2); đường cong Λ theo giờ ở `StreetMathTests` |
| — | Đo CPU/sự kiện thật (TC-VS1-PERF-2) | xem mục 6 |

## 5. Số ví dụ tay (Tester tính lại)

* `Λ^walk_tick` khu ĐH `I=800`, 16h, thứ Tư: Λ_tick = 1.241 milli; **Λ^walk = 0,905**; F_ped = 3.017; khách nền 2.112 (`StreetMathTests`). Fixture `I=360`: Λ_tick = 558.600 micro, Λ^walk = 407.331 micro.
* `Pr_MNL` (Eco 2.7, 3 quán + U0): **23,7%** (2.371 bps) / 18,8 / 45,4 / 12,1; fixture 16h (U=1,219−0,305, U0=0,55): **59,0%** (5.900 bps, Eco 18.8.7: 0,590).
* `Pr(balk)` = **15%** (1.500 bps) khi `Lq`=7, `L_tol`=4, θ=0,20.
* Chu trình dịch vụ: gọi món 17 s (0,275 phút = 16,5 s làm tròn), bếp giả 117 s (t_s^eff = 1,957 phút), thanh toán 20/13/16 s (tiền mặt/QR/thẻ = 0,275×1,20/0,80/1,00 ÷ 1,002).
* Quota D: kênh takeaway 30% (±2), phương thức 45/44/11 (±2), phân khúc 42/18/22/12/6 (±3) trên 2 ngày.

## 6. Golden và đo thật

* **Golden slice** (`slice1.events.jsonl`, seed 20251123, 16:00–16:45 sinh khách, chạy tới khi hết agent): **18 agent (11 vào quán hoàn tất, 7 đi ngang), 164 sự kiện, tick cuối 1106**; footer `eventLogHash = 40a69ff373ff944b`, `stateHash = 15090a4c99dbf02e`; `layoutHash` trong header = hash của `sample.street.json` (`e8a4e5db…bd080`). Dòng tick: `{"t","clk":{"d","m","p"},"h","ev":[[code,sec,agentId,...args,[nodePath]]]}`.
* **CPU thật** (Debug, 30 ngày game × 1.440 tick, kernel `[TimeSystem, StreetEngine]`, gồm hash toàn state, không gồm I/O): **~5,9 µs/sự kiện**, **~8,9 µs/tick** (~2.158 sự kiện/ngày game). Ngân sách §20.12 B3 là 3 ms p99/tick ⇒ dư rất lớn ở tải fixture (1 quán, 257 intent/ngày); **chưa đo** tải stress 100–160 agent, Release, hay nhiều phố.
* Ghi chú: golden đổi khi đổi tham số/thứ tự rút RNG (`CounterRng` kind/counter), quota, `StreetParams` mặc định, thứ tự phát sự kiện, hoặc cấu hình `Slice1Scenario`. Đổi có chủ ý ⇒ tái sinh + ghi vào biên bản.

## 7. Phép đơn giản hóa có chủ ý (đúng §20.2 / §20.13)

Bếp giả (độ trễ cố định, tài nguyên vô hạn; `KitchenQueue` thật = VS1.5); L1 (bỏ sau `PrepStarted`) tắt mặc định, có cờ `EnableAbandonAfterPrep` để test; thanh toán lỗi (INC-03) tắt (VS3.1); không có `OutOfStock` (chưa mô hình kho); `PassBy` là agent đầy đủ (Batch/SoftCap = VS2.1); `ShiftChanged`/`StorefrontState` phát theo lịch mở cửa (staffOnDuty = 1 khi mở `[GIA DINH]`, đổi ca thật = VS1.7).
Trigger FSM **không** do engine phát ở VS1.3: `OutOfStock`, `PaymentFailedExit` (có trong bảng + test vét cạn); `AbandonedWaiting` và `BalkedAtDoorReSearch` chỉ khi cờ/ ≥ 2 quán.

## 8. Điểm spec thiếu / mâu thuẫn (không sửa `docs/` ở bước này — chờ chủ sở hữu)

1. **§20.2 sơ đồ thiếu cạnh vào `Seated` cho định dạng `AtPickup` dine-in:** có `Seated → Leaving: DwellDone_AtPickup` nhưng không cạnh nào đưa agent AtPickup vào `Seated` (WaitingPrep→Seated chỉ AfterDwell; Paying→Leaving). Cà phê dwell 90 phút (nền tảng của ước lượng Little §20.12) cần ghế bị chiếm sau khi trả tiền. **Đã thêm** trigger `PaymentCompletedSit` (`Paying → Seated`), đánh dấu SPEC GAP trong code/test. Cần cập nhật sơ đồ §20.2 (BA/Tech Lead).
2. **§20.8.2 không gán số cho `reasonCode`, `channel`, `method`, `emotion`:** `ReasonCode` (1 PriceTooHigh … 8 NoSeat), `channel` = `OrderChannel` sẵn có (0 DineIn, 1 Takeaway), `method` (0 Cash, 1 QR, 2 Card), `emotion` = điểm hài lòng bps (Eco 18.2(d): 0,80 − 0,5·max(0, w−0,5)) — Tech Lead tạm đặt, cần chốt vào §20.8.2 trước VS1.4 (client đọc).
3. **§20.4 `ICustomerChoiceModel.Choose(ctx, rng)`:** quota D là trạng thái ⇒ model chỉ trả xác suất theo quán; engine rút (D: quota; S: `CounterRng`). Cần cập nhật bản nháp.
4. **§20.4 đơn vị `Λ` milli** làm T0 có thể lệch tới ~0,7 khách/ngày do làm tròn từng giờ; dùng **micro-intent** (chính xác `I×ppm`). Cần ghi vào §20.4.
5. **Eco 18.8.6(6)** ("chờ trước `PrepStarted`" vs "bắt đầu được phục vụ"): hiểu là đồng hồ kiên nhẫn từ lúc vào hàng, không bỏ khi đang ở quầy, sau `PrepStarted` theo `T_i + t_prep` (cờ). Economist xác nhận.
6. **Eco 2.8 `t_dwell × 2,2`** (sống ảo) chưa có chuẩn hóa giữ TB 90 phút ⇒ chưa áp; **dwell ±jitter** (§20.2 không có số) tạm ±20% `[GIA DINH]`.
7. **Eco 18.8.7** (`t_prep` 2,5 = t_s^eff + t_c cho 1 nhân viên kiêm quầy) vs mô hình tách **OrderStation** và bếp ở §20.5: ở VS1.3 chu trình là 17 s (quầy) + 117 s (bếp giả) + trả tiền; hiệu ứng "1 nhân viên làm cả 3" (ρ = 0,60 ở 16h) chỉ có khi `KitchenQueue` thật (VS1.5, T6).
8. **BudgetMinor / FixedChoiceModel** (§20.4 `[GIA DINH]`): `U[10.000; 20.000]` bps × giá tham chiếu; cần Economist thay bằng phân phối giá giỏ (Eco 18.1.4) ở VS1.7.
9. **Phụ thuộc namespace:** `WorldState` (Domain.Simulation) giữ `StreetState` (Domain.Street) theo §20.3; ngược lại `Street` dùng `RngStreams`/`SimEvent` của Simulation ⇒ vòng phụ thuộc **trong cùng assembly** (không cấm ở §19 nhưng nên ghi).

## 9. Rủi ro đã biết

* Test 2 tiến trình (`dotnet test` lồng, ~1–3 s) cần `dotnet` trong PATH.
* CPU đo ở Debug, tải thấp; số `µs/sự kiện` chưa phản ánh Release hoặc stress.
* `StreetEngine` cấp phát nhỏ mỗi sự kiện (mảng args); chưa tối ưu (chưa cần).
* Slot agent tối đa = `Limits.MaxSimulatedAgents` (128): tràn ⇒ **ném lỗi** (đúng §20.4 "assert + cảnh báo vận hành, không âm thầm cắt"); chưa có Batch.
* Golden đổi mỗi lần đổi thứ tự rút RNG/quota (có chủ ý).
* `NavGraph.Route` được tính sẵn trong constructor engine cho mọi cặp cần dùng; tìm lại sau balk gọi `Route` trực tiếp (hiếm).

## 10. Việc còn lại (VS1.4, không làm ở bước này)

`StreetViewReducer` (C#) + trang `street.html`/`street/view/*.js` đọc `slice1.events.jsonl`, nội suy §20.10, ánh sáng theo `clk`, P-SNAP 10.000 bước, `tests/golden/street/*.jsonl` đọc bởi cả C# và JS; chốt mã số `reasonCode/channel/method/emotion` (mục 8.2); O-7 (4 token màu) cần chủ dự án trả lời trước VS1.4.
