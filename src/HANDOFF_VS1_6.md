# Biên bản bàn giao VS1.6 — thanh toán → Ledger, giá khóa lúc `OrderPlaced`, T3/T4 + điều kiện QA VS1.5B

Từ: Tech Lead. Cho: Tester/QA (kiểm), BA (`07`), Economist (mục 5), Giảng viên, chủ dự án (mục 6). Nguồn: `src/TEST_REPORT_VS1_5B.md` (BUG-022..024); `04` v0.11.7 §20.4/§20.5.1/§20.6/§20.13 (hàng VS1.6); `01` §1.6 (V-01), §4.2, §17.2, §18.3.4–18.3.5, §18.5.4 (T3/T4), §18.8.7. Tech Lead **không tự nghiệm thu**. Mốc: `src/CHECKPOINT_VS1_6.md`. Không commit git.

## 1. Baseline → kết quả (từng project riêng, tuần tự; `dotnet build CapitalPulse.slnx --no-incremental`: 0 warning / 0 error)

| Project | VS1.5B | VS1.6 |
| :--- | :-: | :-: |
| Sim.Tests (tại `src/`) | 475 | **489** (+14) |
| Demo.Tests | 11 | 11 |
| Gateway.Tests | 6 | 6 |
| Infrastructure.Tests (`CP_REQUIRE_BROWSER=1`, Edge thật, Postgres thật) | 87 | **89** (+2) |
| **Tổng** | 579 | **595**, 0 fail |

Lần này chạy **tại chỗ** (không có tiến trình `CapitalPulse.*` nào đang chạy: Gateway 5080 và Web.Host 5173 đều tắt; không kill gì). Đột biến web chạy trên bản sao `scratchpad/vs16mut`.

## 2. Điều kiện QA VS1.5B

| Bug | Sửa | Bằng chứng |
| :-- | :-- | :-- |
| **BUG-022** | `ResponseResult` thêm **`WindowClosed` (6)** và **`IncidentEnded` (7)**. `StreetState.EnqueueResponse(id, code, applyTick = -1)`; `SimulationKernel.SubmitStreetResponse` truyền `CurrentState.Tick + 1` ⇒ lệnh áp dụng ở tick ≥ `IncWindowEndTick` (đúng điều kiện engine bỏ ở đầu tick) bị từ chối **ngay**, Auto đã ghi cũng `WindowClosed`; id đã cấp (`< NextIncidentId`) nhưng không còn mở ⇒ `IncidentEnded`; Player đã quyết ⇒ `AlreadyDecided`. Engine vẫn kiểm lần hai ở đầu tick (phòng thủ). | Test mới `TC_INC_10_...` (start+29 nhận + có `ShiftChanged` + resolution Player; start+30 `WindowClosed` ×2, `PendingRespCount`/`StateHash` không đổi; sau kết thúc `IncidentEnded` ×2; id chưa cấp `UnknownIncident`; `EventLogHash`/`StateHash` cuối = bản không gửi lệnh). Test cũ `RespondIncident_IsIdempotent_...` (b) cập nhật: start+30/31 ⇒ `WindowClosed`, `ResponsesRejected = 0`. **Đột biến** `applyTick: -1` ⇒ 2 test đỏ; đã khôi phục. |
| **BUG-023** | Quét no-float thêm: `using static`, alias ngoài `CapitalPulse.*` (`using M = System.Math`), `.Average`, `BigInteger.Log*/Exp`, hàm kiểu Math gọi không tiền tố hoặc qua alias/kiểu bất kỳ (`Sqrt( Exp( Log( Pow( Round( Floor(`…); quét cả `.cs` ở gốc project (GlobalUsings) + test mới cấm `<Using Static/Alias>` trong csproj/`Directory.Build.*`. `System.Double` vốn đã bị `\bDouble\b` bắt — thêm vào tự kiểm để chốt. | Tự kiểm +17 mẫu xấu (5 mẫu QA + biến thể) + 3 mẫu tốt (alias nội bộ `K = CapitalPulse...`, `AverageByPeriod`, `ExpQ32`, `using var`). **Đột biến** đặt file `Domain/ZzMut023.cs` chứa `using static System.Math; Sqrt(16); .Average(); BigInteger.Log(5)` ⇒ test đỏ đúng 4 token; đã xóa. Mã hiện tại 0 vi phạm. |
| **BUG-024** | `StreetViewerBrowserTests.AssertNoImpactNumbersOutsideCard`: trước khi chạm, **không chữ số** trong mọi thuộc tính người đọc/nghe được (`aria-label`, `title`, `alt`, `aria-description/valuetext/roledescription`, `placeholder`, `data-tooltip/title`) của toàn bộ UI sự cố (ghim → toast), không chữ số trong nội dung ghim (vd `<title>` SVG); toast phải **ẩn** khi sự cố đang mở; toast hiện (bất kỳ lúc nào) không có chữ số. Test mới: toast sau khi kết thúc (t=1006) hiện "Sự cố đã kết thúc — …", không số. | **Đột biến** trên bản sao (`scratchpad/mut024.ps1`): C (số vào `aria-label` ghim), D (`title` thẻ), F (toast hiện số khi sự cố mở), H (số vào toast kết thúc) — **cả 4 đỏ**; `app.js` bản sao khôi phục giống từng byte. |

Ngoài ra: **`LoadBand` High ≥ 80%** (`LessonCoverage.HighFromBps = 8.000`, `LowUpperBps = 7.000`), `04` §20.4B; 3 điểm mẫu F1 Tư 60,5% / F1 Sáu 75,3% / F2 94,1% vẫn Low/Mid/High nên số minh họa 83% không đổi.

## 3. VS1.6 (04 §20.13) — đã làm

1. **Giá khóa tại `OrderPlaced` (BR-055).** `StreetState` **STS5**: theo khách `PriceMinor`, `MenuVersion` (+ cờ `PriceLocked`); theo quán `ListedPriceMinor` (khởi tạo = `StreetParams.ListedPriceMinor`), `StoreMenuVersion`; hàng chờ `EnqueuePriceChange` (V-01: [1.000; 10.000.000] VND, bội 500 ⇒ `InvalidPrice`; quán lạ ⇒ `UnknownStore`; cùng tick ghi đè; hiệu lực **đầu tick kế**). Lối vào: `SimulationKernel.SubmitPriceChange(storefrontId, price, layout)` (chỗ nối tạm, CommandApplySystem = VS1.7). Spawn/tìm lại dùng giá **hiện hành** của quán (`PriceTooHigh` theo ngân sách).
2. **`IStorefrontMenuPort` / `FixedStorefrontMenu` / `StorefrontCostSheet.BeverageFixture`** (`Application/Street/StreetPos.cs`): η = 0% (tiền mặt) / 100% (QR, thẻ), μ_m QR 110 / thẻ 210 bp; c_ing 16.000, ψ 650 bp, c_pack dine-in 0 / takeaway 4.000 `[GIA DINH]`; Delivery ⇒ `NotSupportedException` (VS4.1).
3. **`StreetPosAdapter`**: `PaymentCompleted` ⇒ đúng 1 `PendingFnbSale(company, tickTrả, "{sf}-{day}-{agentId}", kênh, inputs với giá khóa)`. Chỉ ghi ra outbox ⇒ **không đổi** `StateHash`/`EventLogHash` (test).
4. **Guard `DemandSourceMode`** (`LedgerOutbox.Enqueue(sale, source)`; `Enqueue(sale)` cũ = `Override`): nguồn đầu tiên khóa `(company, dayIndex)`; nguồn khác bị chặn, ghi `ConfigurationErrors`, trả false, **không ném** (tránh FAULTED trong tick).
5. **`LedgerOutboxRouter.FlushByCompanyAsync(outbox, ledgers)`**: chia theo `CompanyId`, giữ thứ tự; company không có sổ ⇒ `Failed` (`LedgerOutboxCompanyMismatchException`), không ghi.

**Số đo thật (`StreetLedgerVs16Tests`, `StreetLedgerPostgresVs16Tests`):**
- **T4 / A-3 (0 đ):** mọi đơn, CM sổ = `MarginBasedCalculator` = **bảng tay độc lập**: DineIn tiền mặt/QR/thẻ **32.960 / 32.410 / 31.910 đ**, Takeaway **28.960 / 28.410 / 27.910 đ**. D hạt 1: 156 đơn, doanh thu 7.800.000 đ, CM 4.897.960 đ; S hạt 7: 135 đơn, CM 4.241.400 đ; S hạt 130: 125 đơn, CM 3.935.050 đ. Kiểm tay DEC-112: E[phí] = 0,44×550 + 0,11×1.050 = 357,5 đ = μ_pay·η·p.
- **A-1/A-4:** #OrderPlaced = #PaymentCompleted = #PendingFnbSale, cùng kênh từng đơn, `orderId` duy nhất, `Tick` = tick trả. **A-2:** Σ giá khóa = doanh thu sổ.
- **Postgres thật + `DailyChannelReportReader`:** DineIn **109 đơn / 5.450.000 đ / CM 3.553.690 đ**, Takeaway **47 / 2.350.000 / 1.344.270** — khớp từng đồng với Sim; 359 bút toán, 960 dòng, ΣNợ = ΣCó.
- **(3) idempotent:** chạy lại cùng ngày + flush lần 2 ⇒ 156/156 bị UNIQUE chặn, **0** bút toán thêm (Postgres và kho trong RAM có UNIQUE).
- **T3 (D, 3 ngày thứ Tư, 471 đơn):** mang đi 141 (kỳ vọng 141,30), tiền mặt 212 (211,95), QR 207 (207,24), thẻ 52 (51,81), QR:thẻ 207:52 — lệch < 1 ở mọi hạng mục và lũy kế từng ngày. (Đo bound quota thanh toán 45/44/11 trên 200.000 lượt: lệch tối đa 0,65 khách.)
- **BR-055:** F2 hạt 130, đổi 50.000 → 55.000 trước tick 960: 9 đơn giá cũ (gồm **1 đơn đặt trước, trả sau** vẫn 50.000), 22 đơn giá mới; 4 lệnh sai V-01/quán lạ bị từ chối, không đổi hash; chạy lại ⇒ cùng danh sách đơn. Tăng giá lên 100.500 (> mọi ngân sách) ⇒ từ tick đó 0 khách vào, `PriceTooHigh`.
- **(5) hai nguồn:** `FnbOrderSystem` (Override, 1 đơn) + phố cùng company/ngày ⇒ mọi đơn phố bị chặn (`Rejected` = số lần trả), outbox chỉ còn 1 đơn Override, Kernel không FAULTED; ngày khác/company khác không bị ảnh hưởng.
- **Đột biến:** khóa giá lúc trả (thay lúc đặt) ⇒ test BR-055 đỏ; η = 55% thay 0/100% ⇒ 4 test T4/bảng tay đỏ. Đã khôi phục.

## 4. Golden đổi gì (có chủ ý)
Cả 3 golden: `hello.rulesetVersion` `vs1.5b-d`/`vs1.5b-s` → **`vs1.6-d`/`vs1.6-s`**, và `end.stateHash` (STS5): slice1 `e0077335e0020dfa` → **`87342356005d4529`**, inc01 `461b79081c745c76` → **`3de22858b5e0c3ef`**, inc01_staff `bdd44cdbb53db251` → **`a4da8222c958a352`**. Mọi dòng sự kiện, `h` từng tick, `eventLogHash` (`1fef09217ac84d64` / `54ca49ded6178c49` / `5e323e7c3b3c4eb0`) và 3 file snapshot **giống từng byte** ⇒ hành vi không đổi. Bản cũ lưu ở `scratchpad/golden_vs15b`. JS `selftest.js` đổi chuỗi `vs1.6-s`.

## 5. Chưa làm / rủi ro đã biết
1. **Còn lại của hàng VS1.6:** `DayReconciliationService` (phân rã Δ) + cờ "Lệch đối chiếu" + sự kiện owner `101 OrderPlaced+`, `111 PaymentCompleted+`, `130`, `140`. Lý do: phát vào log Sim đổi `EventLogHash` mọi golden và cần tách kênh public/owner (reducer JS báo `ClientDesync` khi `seq` có lỗ). Đề xuất gộp VS1.8; phương án B: host sinh 101/111 sau tick từ `PendingFnbSale` (cột N, ngoài hash). **T5** (CM ngày vs oracle) chưa có test.
2. Chế độ S vẫn gán kênh/phương thức bằng **quota** (phương sai thấp hơn thực tế; T3 S "3σ" đạt hiển nhiên). Economist quyết có đổi sang `CounterRng` không (đổi golden `inc01*`).
3. Phương thức thanh toán vẫn rút lúc `PaymentStarted` (không phải lúc đặt) — giữ golden; không ảnh hưởng giá khóa.
4. V-01 cài cho VND (bội 500); đa tiền tệ (bội 0,10 USD…) chưa có.
5. Đơn không tiền mặt vẫn ghi Nợ `Cash` 1111 (Eco 18.3.5 đề nghị `BankDeposit` 1121 — không bắt buộc MVP).
6. `SubmitPriceChange` chưa phát `LeverChanged` (US-099 AC2/§7.2 — mã sự kiện chưa có trong §20.8.2).
7. Chưa nối `StreetPosAdapter` vào Gateway/SimHost (VS1.8); Demo/Gateway (Override) không đổi.

## 6. Việc cho vai trò khác / chủ dự án
- **Economist:** xác nhận `BeverageFixture` (c_ing 16.000; c_pack takeaway 4.000 vs 2.000 của ví dụ §4.2; ψ 650); quota vs `CounterRng` cho kênh/phương thức ở chế độ S; ranh Low 70% của `LoadBand`.
- **BA:** thêm/ghi TC-VS1-INC-10 theo hợp đồng mới (`WindowClosed`, `IncidentEnded`); T3/T4 trong `07`; chốt có cần sự kiện `LeverChanged` cho đổi giá và mã sự kiện; xác nhận gộp 101/111/140 + `DayReconciliationService` vào VS1.8.
- **Tester:** kiểm BUG-022..024 (đột biến), T3/T4, BR-055, guard 2 nguồn, Postgres A-2; đối chiếu golden chỉ đổi 2 trường.
- **Chủ dự án:** không có gì mới để xem bằng mắt (cảnh không đổi; chỉ F5 nếu muốn thấy `vs1.6-*`). Quyết định: có muốn thấy "tiền bay lên" (mã 111) trước VS1.8 không.
