# Biên bản bàn giao VS1.5 — `KitchenQueue` thật + `OrderStation` + `HourlyKitchenOracle` + INC-01 (INC-04 chỉ là bộ phun lỗi)

Từ: Tech Lead. Cho: Tester/QA, BA, Economist (mục 6 — **SPEC GAP cần trả lời**), chủ dự án (mục 7). Nguồn: `04` v0.11.5 §20.2/§20.5/§20.7/§20.8/§20.13; `01` §18.9, §18.8, §17.6; `06`; `07`; Designer `phase2/02` §5.2. Tech Lead không tự nghiệm thu. Thanh toán **chưa nối Ledger** (VS1.6/1.7). Avatar/FPP/TPP không làm (VS2.2). Mốc: `src/CHECKPOINT_VS1_5.md`.

## 1. Baseline → kết quả (số thật, từng project riêng, tuần tự; trên bản sao sạch)

| Project | Baseline (cuối VS1.4) | Sau VS1.5 |
| :--- | :-: | :-: |
| Sim.Tests | 386 | **450** (+64) |
| Demo.Tests | 11 | 11 |
| Gateway.Tests | 6 | 6 |
| Infrastructure.Tests | 62 | **82** (+20) |
| **Tổng** | **465** | **549**; 0 fail, 0 warning |

Không chạy `slnx`. `src/` build được (Sim, Sim.Tests). **Infrastructure/Gateway/Demo chạy trên bản sao sạch** vì `CapitalPulse.Web.Host.exe` (PID 32308, cổng 5173, chủ dự án đang xem) khóa `apphost.exe`: build `Infrastructure.Tests` trong `src/` (nó tham chiếu Web.Host) lỗi MSB3021 **chừng nào host còn chạy**. Một lần tôi lỡ dùng `--no-incremental` làm `obj` của Web.Host mới hơn `bin` (không hỏng tiến trình đang chạy, không đụng nguồn); khi dừng host, build lại bình thường. Không kill gì (chỉ dừng tiến trình tạm 5191 do chính tôi mở).

## 2. Phạm vi

Mới Sim: `Domain/Kitchen/{PrepTicket,KitchenQueue,OrderStation,HourlyKitchenOracle}`, `FnbFormatProfile.TPrepDineInSec`, `Domain/Street/IncidentCatalog`, `StreetParams` (+`MakeTimeSec` thay `FakeKitchenDelaySec`, `ServiceModel`, `DemandMode`, `KitchenThetaTakeawayBps`, INC-01/nhân sự), `StreetState` (STS3: `OrderStation[]`, `KitchenQueue[]`, vòng bỏ về, sự cố, lệnh phản hồi), `StreetEngine` + `StreetEngine.Incidents.cs`, `Inc01Scenario`, `SimulationKernel.EnqueueStreetResponse`, mã sự kiện 26, `CounterRng` kind `Service`. Infrastructure: `IncidentCatalogJsonLoader`, `config/streets/incidents.json`. Presentation: `StreetViewReducer` (sự cố). Web: `reducer/{canon,reducer}.js`, `incidents.js` (mới), `timeline.js`, `scene.js`, `app.js`, `street.html`, `street.css`, `selftest.js`. Test mới: `KitchenQueueTests`, `HourlyKitchenOracleTests`, `StreetKitchenOracleTests`, `StreetKitchenEngineTests`, `StreetIncidentTests`, `StreetInc01GoldenTests`, `IncidentCatalogLoaderTests` + 5 test trình duyệt. Không đụng Demo/Gateway/Ledger/`FnbOrderSystem`/`MarginBasedCalculator`/thứ tự 28 system.

## 3. Đối chiếu tiêu chí §20.13 VS1.5 và oracle (đo thật)

| # | Tiêu chí | Kết quả | Khớp |
| :-: | :--- | :--- | :-: |
| 1 | **T6** `W_q` (ρ ≤ 0,85) | ρ = 0,601 (cầu phẳng I = 230, Poisson, dịch vụ mũ): engine **224,2 s** (40 hạt giống, n = 55.293), P-K `ρ/(1−ρ)·t_prep` = **226,5 s**, mô phỏng tham chiếu độc lập 226,6 s. Công thức Eco nguyên văn `ρ²/(1−ρ)·t_prep` = **136,1 s (2,27 phút)** | **Khớp P-K; KHÔNG khớp công thức Eco (lệch +65%)** — SPEC GAP #1 |
| 2 | T6 chế độ chơi | Erlang-4: × 0,624; dịch vụ cố định: × 0,504 so M/M/1 (kỳ vọng 0,625 / 0,5) | Có |
| 3 | **T15** xác suất bỏ hàng 25,1% | engine **14,31%**, tham chiếu độc lập 14,40%; công thức Eco 25,24% | Engine = tham chiếu; **lệch 10,7 điểm** so oracle (dung sai ±5) — SPEC GAP #2 |
| 4 | **T7** tải phẳng Lẩu 140% | micro 1.770 vs `1.800×0,974 = 1.753` (dải 1.701..1.806); calculator 1.800 / 92.766.600 đ | Có |
| 5 | T8-lite/T12 `HourlyKitchenOracle` | `L_H` = 31,2 đơn/ngày ≈ 936/tháng (Eco ≈ 930), `CMLoss ≈ 48,2 tr ≤ 92,8 tr`; oracle theo buổi `L_buổi = 0` | Có |
| 6 | Balk 15% = 1.500 bps | giữ test VS1.3 | Có |
| 7 | A/B tầng A `CapacityDemand`/ρ micro = calculator | 3 kịch bản, **0 sai khác** | Có |
| 8 | Tie-break bếp không phụ thuộc thứ tự chèn | 120 hoán vị × 3 policy: cùng thứ tự và cùng hash | Có |
| 9 | INC-04 theo hàm băm, tải lại không re-roll | khởi động dựng lại độc lập khớp 100% (40 ngày); fork giữa chừng cho cùng chuỗi; tần suất 10⁶ tick trong 3σ | Có |
| 10 | Little's Law ±3% | `L` = 0,357 (lấy mẫu trạng thái) vs `λ·W` = 0,355 (từ sự kiện): lệch 0,37% | Có |
| 11 | INC-01 phái sinh | `IncidentStarted` đúng giây lần bỏ thứ 3 trong 600 s; kết thúc đúng sau 10 tick hàng < 4; dựng lại độc lập từ log khớp 100% trên 30 hạt giống; 80 lần: 3 Auto, 77 Expired | Có (xem SPEC GAP #3) |
| 12 | Đòn bẩy +1 nhân viên | tổng khách bỏ 497 → 279 (30/30 hạt giống tốt hơn); replay: 22 → 13 | Có |
| 13 | Bất biến FSM | ma trận Combined/Split × D/S × Fixed/Erlang4/Exp (mỗi tick + log từng agent: đúng 1 `Despawned`, `seq` liên tục, T_max 240'), P-SNAP (C# + JS) gồm `incidents[]` | Có |

CPU (Debug, 30 ngày game): 7,67 µs/sự kiện, 11,49 µs/tick (VS1.3: 5,9 / 8,9). Client: **22 draw call, ~19,9k tam giác** ở INC-01 (≤ 60 / ≤ 60k); FPS thật chưa đo (xem 8).

## 4. Golden đổi/mới (có chủ ý)

`slice1.*`: `rulesetVersion` `vs1.5-d`, snapshot có `incidents`, `StreetState` tag `STS3`, đơn mang đi `t_make` = 111 s (`θ = 0,95`; dine-in 117 s). Mới `inc01.*` (`vs1.5-s`; seed 248; I = 600 qua `SeasonBps` 16.667, thứ Sáu d = 1,22, Erlang-4; 15:30–18:30; INC-01 16:10→16:46, hàng cao nhất 9, 22 khách bỏ) và `inc01_staff.*` (cùng seed, +1 nhân viên lúc tick 976 ⇒ Player, 13 khách bỏ). Golden VS1.1/VS1.2 không đổi. C# và JS đọc cùng file (JS: hash từng tick khớp, 25/25).

## 5. Quyết định kỹ thuật, đánh đổi, phương án B

1. Combined = mỗi nhân viên là 1 server giữ khách end-to-end, slot bếp = server (vé luôn bắt đầu cùng giây `OrderPlaced`); Split = `OrderStation` nhả sau `t_ord`, `c_kitchen` riêng. B: một đường mã không phân biệt layout — loại vì Combined cần oracle M/G/1 đóng.
2. FSM thêm cạnh `WaitingPrep→Leaving(BalkedInQueue)` và bất biến (5) mở rộng (vé chờ bếp bị rút). B: phát `OrderPlaced` muộn đến `PrepStarted` — loại, Eco 18.9.3 coi vé tồn tại trước `PrepStarted`.
3. Hệ số dịch vụ `X` (Fixed/Erlang-4/Exp) nhân đồng thời `t_ord, t_make, t_pay` ⇒ CV tổng = CV(X). Mặc định `Fixed` giữ golden/ví dụ tay VS1.3.
4. `IncidentUpdated` (mã 26) thay vì thêm đối số (IncidentStarted đã 6/6).
5. Lệnh phản hồi nằm trong state (vào hash), qua `SimulationKernel.EnqueueStreetResponse` — chỗ nối tạm cho Command Journal VS1.7.
6. Replay ép tải nặng bằng `SeasonBps` để không đổi `layoutHash`/`sample.street.json`.
7. Hàng chờ bếp quét tuyến tính (N nhỏ) thay min-heap; hash chính tắc theo `(EnqueuedSec, TicketId)`.

## 6. SPEC GAP / mâu thuẫn (Economist/BA/Designer cần trả lời; chỉ sửa `04` §20)

1. **Eco 3.2/18.9.3 `W_q = ρ²/(1−ρ)·t_prep` thiếu "−1" ở số mũ Sakasegawa**: với c = 1 là `L_q·t_prep`, không phải thời gian chờ. Đúng: `ρ/(1−ρ)·t_prep` = 3,78 phút (không phải 2,25), `W_pre` 4,03 phút (không phải 2,525), `E[W]` 6,26 (không phải 4,75), và tần suất INC-01 ở 18.8.7 bị đánh giá thấp. **Tester: đừng dùng 2,25 phút làm oracle** — dùng P-K hoặc mô phỏng tham chiếu trong `StreetKitchenOracleTests`.
2. **T15 25,1%** là cận trên (bỏ qua phản hồi và `t_ord`); thực ~14,4%. Đề nghị đổi oracle/dung sai.
3. **INC-01 kết thúc sau đúng 10 tick ở 96% trường hợp** ("hàng < `L_tol`" chỉ hiếm khi bị phá bởi hàng ≥ 4); cửa sổ 30 tick ít tác dụng. Đề nghị điều kiện theo tốc độ bỏ về.
4. `[GIA DINH]` mới của Tech Lead: đếm `BalkedAtDoor{QueueTooLong}` là "bỏ về" cho cờ INC-01; severity C3 ≥ 6 bỏ/10 phút; nhân viên thời vụ 240 phút; `θ` chỉ áp pha làm món (lệch ≤ 1,7 s so end-to-end); `ForcedSeasonBps` 16.667 (N_region = 2, I = 600) chỉ cho replay trình diễn.
5. `PertQuantile` chưa có (INC-04 injector dùng MODE) — cần khi INC-04 hiện cho người chơi (VS3).
6. `config/street/incidents.json` (spec cũ) → đặt `config/streets/incidents.json`; `04` đã sửa.
7. Designer: "Check_Watch" chưa dựng (không có hệ animation); thay bằng vòng đệm warn→neg sau 150 s chờ `[GIA DINH]`; ghim đặt cạnh biển (trên mái nhà bên cạnh) và huy hiệu "Hàng chờ" dời sang phải mặt tiền để không che hàng.

## 7. Chủ dự án / Tester xem bằng mắt (không có GUI trong môi trường tạo)

Mở `http://localhost:5173/street.html?replay=/golden/street/inc01.events.jsonl&t=972&speed=2` (host đang chạy phục vụ trực tiếp từ đĩa; cần Internet lần đầu cho Three.js). Kiểm: (a) từ 16:10 xuất hiện ghim tam giác "!" đỏ có cung đếm ngược, thẻ góc trái chỉ có **tên + "Còn N phút game"**; (b) hàng dài tới ~9 người, vòng đệm khách đổi vàng → đỏ khi chờ lâu, vòng nhấp ở đầu hàng (điểm nghẽn "Quầy gọi món"), tam giác "!" trên đầu khách vừa bỏ về; (c) **chạm** thẻ/ghim mới hiện "Khách đã bỏ về … · Điểm nghẽn … · Tiền mất: chưa ghi sổ" (đúng nguyên tắc "pull"); (d) 16:40 đếm ngược hết, 16:46 thông báo kết thúc; (e) so với `...inc01_staff...` (nhân viên thứ 2 xuất hiện 16:16, hàng tan nhanh); (f) cảm nhận có "dễ thấy hàng dài" không — bếp/quầy nằm sau mái hiên nên đầu hàng bị che một phần ở zoom mặc định (dùng `&dist=24`). Tôi đã tự đọc ảnh chụp headless (tick 972, 985, 992, 1003) nhưng không thay được mắt người; FPS trên iGPU chưa đo (`?perf=1`).

## 8. Rủi ro đã biết

1. Oracle Eco (T6/T15) lệch — xem 6; nếu QA dùng số nguyên văn sẽ báo Major sai chỗ.
2. Hàng nhìn thấy ít khi ≥ 4 ⇒ INC-01 ngắn; kịch bản trình diễn phải ép tải (`I` = 600).
3. Chưa có Ledger (L1/L2/L4, `IncidentImpact`), chưa `PertQuantile`, chưa Delivery/`RemoteOrder`, `VOUCHER` chỉ ghi quyết định.
4. Mỗi quán tối đa 4 sự cố đồng thời trong state (tràn thì bỏ qua); `MaxStaff` 4.
5. Test trình duyệt phụ thuộc Edge; Infrastructure.Tests không build trong `src/` khi Web.Host đang chạy (xem 1).
6. CPU đo ở Debug; chưa đo Release/stress.
