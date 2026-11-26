# Biên bản QA VS1.5B (Tester, 2026-11-25)

**Kết luận:** VS1.5B (vòng sửa) = **PASS CÓ ĐIỀU KIỆN**. Không Critical/Blocker. 3 bug Minor mới (BUG-022..024) + 7 mục INFO. BUG-017..021 đóng thật với đúng kịch bản QA cũ (019/020 còn lỗ hổng mới = BUG-024/023).

## 1. Số test thật
Sim.Tests 475/475 (tại `src/`), Demo 11, Gateway 6, Infrastructure 87 (`CP_REQUIRE_BROWSER=1`, bản sao sạch) = 579, khớp tự khai. Build rebuild 0 warning/0 error. Web.Host (PID 32308, cổng 5173) không bị chạm. Phần kiểm độc lập dùng công cụ riêng (`scratchpad\qa4`), dựng lại chỉ từ luồng sự kiện thô.

## 2. INC-01 luật mới (Eco §18.10.3), 0 lệch log so mô hình độc lập (~6.850 sự cố)
| | Ngày có INC-01 | Sự cố/ngày | Thời lượng tick: trung vị / P90 / >30 |
| :-- | :-: | :-: | :-: |
| F1 thứ Tư | 39,6% (Eco ≈ 40%) | 0,48 | 30 / 33 / 13% |
| F1 thứ Sáu | 75,5% (Eco 74%) | 1,22 | 30 / 37 / 22% |
| F2 thứ Sáu | 96,6% | 2,87 | 30 / 40 / 32% |
Mặc định N = 8 (I = 200, thứ Tư): 2,6% ngày có sự cố (Eco ≈ 3%). Dấu vết dự báo 95–98% (TC-INC-2 đạt). T19: 0 vi phạm.
ADD_STAFF ở start+6 (600 ngày/loại): lượt bỏ trong [k, k+30) giảm 90,0% (F1 thứ Tư), 89,8% (F1 thứ Sáu), 84,7% (F2); thời lượng trung vị 16 tick; lãi ròng T22: −31 / −1 / +163 nghìn đ/ngày (Tech Lead −30/−1/+170; Eco −28/+7/+209). DoNothing/Voucher ở start+4: 568/568 kết thúc Player, 0 sự cố dưới 30 tick. Fork khi có lệnh chờ: StateHash bằng nhau.

## 3. Oracle
- **T6** tay: ρ = 0,6, t = 150 s → W_q = 225 s (3,75 phút); Erlang-4 ×0,625 = 140,6 s; cố định ×0,5 = 112,5 s. Engine (40 seed × 6 ngày): Exp 232,0 ± 6,0 s (+2,4% so P-K), Erlang-4 140,9 s (−0,5%), cố định 114,1 s (+0,7%). W_pre mũ 249,2 s (P-K + t_ord = 243,5 s). Little lệch −0,37% / +0,08%.
- **T15:** điểm bất động độc lập 13,947% (λ = 0,24, t = 2,5); engine Exp 14,02%, Erlang-4 10,71%, cố định 9,21% (Eco 14,0 / 10,8 / 9,0), khớp ±1,5 điểm. Công thức cũ 25% chỉ còn là cận trên.

## 4. BUG-017..021
017 ĐÓNG (Split 2 quầy/1 bếp, 600 ngày: 0 vi phạm; đột biến bỏ `TryStartKitchen` → 28 và 9 vi phạm). 018 ĐÓNG (192 Accepted = 192 lần staff tăng thật, 13 NoCapacity; đột biến → 205 vs 192). 019 đóng cho ca đã báo (8 đột biến rò số: 5 đỏ đúng, 3 vẫn xanh → BUG-024). 020 đóng cho mẫu cũ (còn lỗ → BUG-023). 021 ĐÓNG (chữ "CÀ PHÊ · A6" có dấu ở 34 m; `t=abc`/`t=-100`/`dist=0`/`dist=999`/`speed=abc` không treo; replay không tồn tại báo "LỖI: Failed to fetch").

## 5. Phụ lục C (ngẫu nhiên theo công ty)
SplitMix64 tự viết lại khớp vector chuẩn. `ForCompany(20251123, 960001)` = 9755607390723110995 (tay = engine); `ForMoment(…,1440)` = 3773663613223255306. 200.000 bộ ngẫu nhiên 0 lệch. 900.195 tổ hợp 0 trùng; Hamming trung bình 32,05/64. Hai tiến trình riêng cho cùng (world, công ty) → cùng EventLogHash `f721d5c9bfb39fac`/StateHash `69d9952d8ba01ee3`; công ty/ngày/world khác → khác. Không phụ thuộc thứ tự/song song. ρ_đỉnh engine 60,48/75,29/94,12/125,49% (Eco 60/75/94/125). LessonCoverage: `BandOf` đúng ở 6999/7000/8999/9000; 150 công ty × 14 ngày: 83% gặp cả hai bài học.

## 6. Replay F2 seed 130 (Edge headless, đã xem 16 ảnh)
`inc01`: sự cố 15:53 → 16:43, severity 2, hàng tối đa 9, 18 lượt bỏ, đếm ngược về 0 lúc 16:23. `inc01_staff`: nhân viên thứ 2 lúc 15:59, kết thúc 16:09 (Player), 11 lượt bỏ. Ghim "!" + cung đếm ngược; thẻ chỉ tên + "Còn 28 phút game"; biển có dấu; 20–22 draw call, 16,1k–19,6k tam giác (cổng ≤ 60 / ≤ 60k). `street-selftest` 25/25; hash C# từng tick slice1 147/147, inc01 181/181, inc01_staff 181/181.

## 7. Golden
`slice1.events.jsonl` chỉ đổi `rulesetVersion` (→ `vs1.5b-d`) và `end.stateHash` (`cf7526df2b65b89f` → `e0077335e0020dfa`); eventLogHash không đổi; snapshot giống từng byte. `inc01.*`/`inc01_staff.*` sinh lại (`vs1.5b-s`, worldSeed 130). INC-04: bản phát hành 365 ngày 0 sự cố; bật injector 95 lần, khớp hàm băm độc lập.

## 8. Soak
360 lượt, 1.472.239 agent, 10.229.663 sự kiện, 0 vi phạm; đồng thời tối đa 90; trần 128 ném lỗi rõ.

## 9. Bug mới
| ID | Mức | Nội dung |
| :-: | :-: | :--- |
| BUG-022 | Minor (chặn VS1.7 nếu không xử lý) | `SimulationKernel.SubmitStreetResponse` trả `Accepted` cho lệnh sẽ bị bỏ ở đầu tick vì hết cửa sổ (tại X = start+30). Mong đợi: từ chối kèm lý do (TC-INC-10, ví dụ `WindowClosed`). Hợp đồng sai cho L4. |
| BUG-023 | Minor (test) | Bộ quét no-float còn lọt: `using static System.Math;` + `Sqrt(16)`, alias `using M = System.Math`, `.Average()` trên tập int, `System.Double`, `System.Numerics.BigInteger.Log`. Mã hiện tại chưa vi phạm. |
| BUG-024 | Minor (test) | Test Edge BUG-019 chỉ so `textContent`; 3/8 đột biến xanh: số trong `aria-label` của ghim, `title` của thẻ, toast hiển thị trước chạm. |

## 10. INFO cần người quyết
1. **Điểm hòa kết thúc/đóng cửa:** khi điều kiện kết thúc tự nhiên rơi đúng tick đóng cửa (22:00) engine ghi Player/Auto thay vì Expired (5/4.500 ngày + 3 ca có đòn bẩy). Eco §18.10.3 chưa nói rõ; BA chốt.
2. **Biên cửa sổ 600 s:** engine tính tuổi ≤ 600 s còn trong cửa sổ; nếu coi < 600 thì lệch 25/4.500 ngày. Eco/BA chốt.
3. **Mâu thuẫn T19(a) và T21** (`01` §18.10.3 và `07`): T19(a) viết "τ ≥ start+30 trừ Expired", còn T21/T19(c) cho phép kết thúc ở k+10. Engine theo T21 (đúng ý Eco). BA sửa chữ T19(a).
4. **Phụ lục C: spec ≠ code:** `01` §18.11.5 viết `S_c = Derive(worldSeed ^ "COMPANY1", companyId)` khóa theo `dayIndex`; code dùng 4 lần Mix với Domain "SCEN" và khóa theo tick. Chưa nối engine. Economist/Tech Lead thống nhất trước VS1.8. T-S2 (I1–I7) chưa có trong code.
5. **UX/sư phạm:** trong tick INC-01 đang mở, hàng nhìn thấy bằng 0 chiếm 78%/69%/61% (F1 thứ Tư/F1 thứ Sáu/F2); thẻ vẫn ghi "Hàng dài & khách bỏ về" khi quán không có hàng; ở F2 sự cố sống tới 91 tick. Designer/Giảng viên cân nhắc đổi tên thẻ hoặc thêm dấu hiệu "khách bỏ đi".
6. **Hiệu chỉnh:** T20 thứ Sáu 75,5% (Tech Lead nêu 72,4%) và T22 khác Eco — phụ thuộc bảng Fit(h) `[GIA DINH]` ngoài 16:00.
7. `incidents.json` chưa được đọc ở đường chạy runtime (VS1.8).

## 11. Điều kiện
Trước VS1.7: sửa BUG-022. BA/Economist: INFO-1..3 và `S_c` (INFO-4). Giảng viên/Designer: INFO-5. Tech Lead (VS1.6, Minor): mở rộng bộ quét (BUG-023) và test Edge (BUG-024).

## 12. Chỉ người mới nhìn được
FPS thật trên iGPU (`?perf=1`, cổng 60/sàn 45); nhịp nhấp 1 Hz của ghim; cảm nhận "sự cố mãn tính" 30–90 phút game (30–90 giây thực ở 1x; nửa phút đến 9 phút ở online); cảm giác tên thẻ "Hàng dài" khi hàng trống; chữ biển ở DPI thật; chữ "gì" mồ côi xuống dòng trong thẻ; chạm bằng chuột/ngón tay thật; màu 4 token (O-7 chưa trả lời); lần đầu cần Internet để tải Three.js.

Công cụ/ảnh ở scratchpad: `qa4`, `qa4mut`, `vs15mut4`, `qa4shots`, `vs15bqa`.
