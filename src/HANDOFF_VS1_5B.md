# Biên bản bàn giao VS1.5B — vòng sửa sau QA VS1.4/VS1.5 + hạt giống chế độ S theo công ty

Từ: Tech Lead. Cho: Tester/QA (kiểm lại), BA (`07` §4 Ví dụ 4, bảng T6/T15), Economist (mục 5), Giảng viên, chủ dự án (mục 6). Nguồn: QA `src/TEST_REPORT_VS1_4_VS1_5.md`; Economist `01` v0.10.4 §18.9–§18.10; Brief #09 Phụ lục C (DEC-164..167); `04` v0.11.6 §20.4B/§20.5.2/§20.7/§20.13. Tech Lead không tự nghiệm thu. Mốc: `src/CHECKPOINT_VS1_5B.md`. Không commit git.

## 1. Baseline → kết quả (từng project riêng, tuần tự)

| Project | Baseline (VS1.5) | Sau VS1.5B |
| :--- | :-: | :-: |
| Sim.Tests (chạy tại `src/`) | 450 | **475** (+25) |
| Demo.Tests | 11 | 11 |
| Gateway.Tests | 6 | 6 |
| Infrastructure.Tests (`CP_REQUIRE_BROWSER=1`, Edge thật) | 82 | **87** (+5) |
| **Tổng** | **549** | **579**; 0 fail, 0 warning |

Infrastructure/Demo/Gateway chạy trên bản sao sạch (`scratchpad/vs15b`, bỏ `bin/obj`) vì `CapitalPulse.Web.Host.exe` (PID 32308, cổng 5173) vẫn chạy: **không kill, không build vào thư mục đang chạy**. Web.Host phục vụ JS/golden trực tiếp từ đĩa nên chủ dự án chỉ cần F5. Không dùng `slnx`.

## 2. Làm gì (theo thứ tự yêu cầu)

1. **INC-01 luật mới (Eco 18.10.3 R12).** `StreetEngine.Incidents.cs`: kết thúc ở đầu tick τ khi `W₁₀(τ)=0` (10 phút không lượt bỏ, `StreetState.WalkoutsInWindow`) **và** `τ ≥ τ_min` (`start+30`; hoặc `k+10` khi ADD_STAFF thật sự áp dụng ở tick k — `Inc01PostLeverTicks`); `resolution 3` chỉ khi quán đóng; bỏ `L_tol`/`Inc01ClearTicks`. `StreetState` **STS4**: `IncClear` → `IncDecisionTick`, thêm `ResponsesRejected` (hash đổi có chủ ý). Giải thích khi đọc spec: T19(a) "≥ start+30" áp dụng khi không có đòn bẩy; có đòn bẩy thì `τ_min = k+10` (đúng T21 "[16;26] tick").
2. **Oracle** (`StreetKitchenOracleTests`): bỏ `EcoLiteralWq` và test "SPEC GAP"; T6 P-K (ví dụ tay 225 s/140,6/112,5 cứng); T15 oracle chuỗi 9 số hạng **và** tích phân số bước 1 s (13,947% = Eco 13,95%; bảng 0,39…0,94 khớp ±0,15 điểm); engine 14,31% (±1,5 quanh 14,00%), Erlang-4 **11,10%** (Eco 10,8), cố định **9,35%** (Eco 9,0), đơn điệu theo CV, công thức cũ 25,2% chỉ còn bất đẳng thức.
3. **`StreetIncidentTests` viết lại**: dựng lại độc lập start/end từ log (60 hạt giống F2), T19 (a–e, 200 ngày F1/F2/F3 với chính sách phản hồi sớm/muộn), T20 (1.000 ngày: thứ Tư **39,3%/0,47**, thứ Sáu **72,4%/1,23**; Eco 40/0,49 và 74/1,23; thời lượng trung vị 30, P90 35–38), T21 (fork tại start+5: thời lượng **16,1–16,4**, lượt bỏ [6;36) giảm **86%/83%**; Eco 87/88), T22 thông tin: lãi ròng đòn bẩy **−30 / −1 / +170 nghìn đ/ngày** (F1 Tư / F1 Sáu / F2 Sáu; Eco −28/+7/+209). T20/T21 dùng `HourlyFixtureChoice` (MNL theo giờ Fit(h), bảng lấy từ công cụ QA, `[GIA DINH]` ngoài 16:00) — với xác suất vào quán cố định 59% tần suất thấp hơn Eco ~6 điểm, nên đây là điều kiện của oracle.
4. **F2 + hạt giống + golden.** `Inc01Scenario`: F1/F2/F3 (`F2SeasonBps` 12.500 mặc định). Khảo sát 400 hạt F2: **hạt 130** (hàng cao nhất **9** ≥ 6, 1 sự cố 953→1003, 18 khách bỏ; bản staff @959 → kết thúc 969, 11 khách bỏ) → không cần F3. Golden sinh lại: `inc01.*`, `inc01_staff.*` (`vs1.5b-s`); `slice1.*` chỉ đổi `hello.rulesetVersion` (`vs1.5b-d`) + `end.stateHash` (STS4), sự kiện/snapshot/eventLogHash **không đổi**. JS `selftest.js` cập nhật (959/969/1003, `vs1.5b-s`); C# và JS vẫn đọc cùng file.
5. **BUG-017/018.** `AddTempStaff` gọi `TryStartKitchen` (Split); bất biến mới ở `StreetInvariants`: không slot bếp rảnh khi còn vé chờ. `SimulationKernel.SubmitStreetResponse` → `ResponseResult {Accepted, QueueFull, UnknownIncident, AlreadyDecided, InvalidCode, NoCapacity}` (`EnqueueStreetResponse` = `== Accepted`); kiểm lại ở đầu tick (không ghi Player, đếm `ResponsesRejected`). `StreetResponseFixTests`: 4 test tái hiện kịch bản QA (Split F2 có vé chờ + ADD_STAFF; F2 thứ Sáu phản hồi mọi sự cố: 7/115 lệnh `NoCapacity`); **đột biến**: bỏ `TryStartKitchen` ⇒ test đỏ; bỏ nhánh từ chối ⇒ đỏ.
6. **BUG-019**: `VisibleCardText` (textContent thẻ, bỏ phần `hidden`) so khớp neo `^▲ Hàng dài & khách bỏ về <đếm ngược> Chạm để xem tác động$` trước chạm (và dạng đầy đủ sau chạm); **đột biến trên bản sao** `scratchpad/vs15b` (rò `walkouts` vào tên thẻ; vào đếm ngược) — cả hai đỏ, đã khôi phục. **BUG-020**: regex dùng `\d[\d_]*` (`1_000.5`, `2_0f`, `{1_0e1}`), thêm `Complex`/`GC.*`/`GCSettings`; self-check +11 mẫu xấu, +1 mẫu tốt. **BUG-021**: biển 2048 px, cao 0,95 m, đỉnh ≤ 3,5 m (bản cao 1,15 m bị mái hiên che — đã xem ảnh chụp và sửa lại; hiện đọc được "CÀ PHÊ · A6" có dấu ở 34 m); `?t=abc`/`?dist=`/`?speed=zzz` về mặc định, `dist` kẹp 18..63 (in ra khung `?perf=1`), 5 test Edge. Draw call 20, 14.556 tam giác (không đổi).
7. **INFO QA:** `StreetEngine` tự gọi `AssertReleaseSafe()` khi dùng catalog mặc định. **`incidents.json` vẫn chưa được đọc ở đường chạy runtime** (chỉ test loader); nối vào Gateway/SimHost là **VS1.8**.
8. **Phụ lục C (DEC-164..167) — đã code, test, ghi `04` §20.4B:** `ScenarioSeed` (`Mix⁴(worldSeed⊕Domain, companyId, stream, tick)`), vector cố định, 205.800 tổ hợp không va chạm, bất biến theo thứ tự/song song, mức engine cùng (world, công ty) ⇒ cùng `EventLogHash`+`StateHash`, 10 công ty/5 ngày khác ⇒ chuỗi khác; `LessonCoverage` (đếm tổng hợp INC theo dải tải Low/Mid/High); `StreetEngine.PeakUtilizationBps` (60,5/75,3/94,1/125,5% so Eco 0,60/0,75/0,94/1,25). **Chưa nối vào engine/Gateway** (VS1.8).

## 3. Golden đổi gì
`tests/golden/street/inc01.*`, `inc01_staff.*` sinh lại (F2, hạt 130, `vs1.5b-s`); `slice1.*`: `hello.rulesetVersion` `vs1.5-d`→`vs1.5b-d` và `end.stateHash` `cf7526df2b65b89f`→`e0077335e0020dfa` (STS4). Golden VS1.1/VS1.2 không đổi. Replay mới: `http://localhost:5173/street.html?replay=/golden/street/inc01.events.jsonl&t=965&speed=2` và `inc01_staff` (cùng URL). Đếm ngược 30 → 0 ở tick 983, sự cố còn mở tới 1003 ("mãn tính", đúng luật mới).

## 4. Rủi ro đã biết
1. `HourlyFixtureChoice` Fit(h) ngoài 16:00 là `[GIA DINH]` (QA/Economist chưa xác nhận từng giờ); oracle T20 phụ thuộc nó.
2. T20 Thứ Sáu 72,4% so Eco 74%: trong ±8 điểm nhưng thấp hơn nhẹ; thời lượng >30 tick: 16–23% (Eco 15–19%).
3. Dải tải Low/Mid/High (70%/90%) của `LessonCoverage` là `[GIA DINH]` Tech Lead; phân phối tải theo người chơi (F1-like/F2-like tự nhiên) là việc Economist; phủ bài học 83% trong minh họa **không** phải chỉ tiêu.
4. Chưa có `ScenarioDirector` gieo lại theo ngày; engine nhận hạt giống qua tham số (golden không đổi). Replay F2 vẫn là điểm mẫu, không đại diện trải nghiệm thật.
5. `ResponseResult` ở tầng Kernel là chỗ nối tạm cho CommandApplySystem (VS1.7); L4 chỉ nên tính khi `Accepted` và có `ShiftChanged`.
6. FPS thật trên iGPU, nhịp nhấp 1 Hz, cảm nhận mắt người: vẫn chưa tự nhìn được (không có GUI); ảnh chụp headless đã đọc cho biển hiệu.
7. T6 chạy chậm (~45 s cả bộ Oracle); tổng Sim.Tests ~65 s.

## 5. Việc cho vai trò khác
- **BA:** cập nhật `07` §4 Ví dụ 4 (W_q = 3,75; E[W] = 6,25; W_pre = 4,025 phút) và bảng T6/T15; `06` I-1/BR-053 (luật kết thúc R12).
- **Economist:** xác nhận bảng Fit(h) fixture; phân phối tải theo người chơi; cách gieo `Load`/`Incident`.
- **Giảng viên:** ngưỡng dải tải cho "nên/không nên thêm người"; hiển thị thẻ mãn tính ở F2.
- **Tester:** kiểm lại BUG-016..021 (đặc biệt đột biến BUG-019); đừng dùng 2,25/2,525/4,75 phút/25,1% làm oracle.

## 6. Chủ dự án xem bằng mắt
Mở replay F2 (mục 3): hàng tới 9 người lúc ~15:50, ghim "!" từ 15:53, đếm ngược về 0 lúc 16:23, sự cố kết thúc 16:43; bản staff: nhân viên thứ 2 lúc 15:59, kết thúc 16:09. Kiểm chữ biển ở zoom mặc định.
