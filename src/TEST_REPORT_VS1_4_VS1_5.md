# Biên bản QA VS1.4 + VS1.5 (Tester, 2026-11-25)

**Kết luận:** VS1.4 = PASS CÓ ĐIỀU KIỆN. VS1.5 = PASS CÓ ĐIỀU KIỆN. Không Critical/Blocker. 1 Major (BUG-016, spec/hiệu chỉnh) + 5 Minor.

## 1. Số test thật (từng project, tuần tự)
Sim.Tests 450/450 (tại `src/`); Demo.Tests 11/11, Gateway.Tests 6/6, Infrastructure.Tests 82/82 (bản sao sạch, `CP_REQUIRE_BROWSER=1`). Tổng 549, khớp tự khai. Build `--no-incremental` 0 warning, 0 error.

## 2. VS1.4 (viewer `street.html`)
- Đã chụp và xem ảnh: 16:20, 16:28, 18:00/18:01, 18:20, 22:30, 23:59, 00:01, 04:30, 05:00, 05:15, 05:30, 12:00 (3 replay riêng `qa_night/qa_dawn/qa_day` cho giờ ngoài replay mẫu). Không lỗi JS; `street-selftest` 25/25.
- HUD tiếng Việt có dấu đủ; thanh 4 buổi đúng độ rộng 25/12,5/16,7/45,8% và đúng cả 8 ranh giới. Biển "CÀ PHÊ · A6" đúng dấu ở `dist=18` nhưng mất dấu ở zoom mặc định 34 m (BUG-021a).
- Ánh sáng liên tục (bước lớn nhất 0,33/255 tại 18:20; qua nửa đêm lệch 0,002); đèn đường bật 17:30–18:30, tắt 05:15–06:15.
- Perf: tối đa 24 draw call, 23.440 tam giác trên 30 mốc/3 replay (cổng ≤ 60 / ≤ 60k). FPS chưa đo (SwiftShader).
- 3 replay phát hết ở 1x và 4x, không desync; hash từng frame C#/JS khớp golden (147 + 181 + 181 frame). DET-2 (đổi `MaxRenderedAgents` không đổi hash) và T11 (dịch ranh giới buổi) đạt ở tầng Sim.
- Tham số URL xấu không treo; `?t=abc` ra màn đen HUD 00:00, `?dist=` không kẹp (BUG-021b).

## 3. INC-01 hiển thị (replay `inc01`)
Trước sự cố đã có dấu vết dự báo (huy hiệu "Hàng chờ 9"); 16:10 ghim "!" đỏ + cung đếm ngược, thẻ chỉ tên + "Còn 30 phút game"; chạm mới hiện số khách bỏ/điểm nghẽn/"Tiền mất: chưa ghi sổ"; 16:43–16:46 kết thúc đúng. Nhịp nhấp 1 Hz chỉ xác nhận bằng đọc code. Đột biến test Edge: test bắt được việc `incImpact` luôn hiện nhưng KHÔNG bắt được việc lộ số trong tên/đếm ngược trước khi chạm (BUG-019); sản phẩm thật vẫn đúng.

## 4. VS1.5 oracle độc lập (không dùng 2,25 phút)
- **T6** (ρ = 0,601): P-K tay 226,5 s; đo Lindley 60 seed × 8 ngày: Exp 234,8 ± 6,3 s, Erlang-4 144,7 s (P-K 141,6), cố định 114,3 s (P-K 113,3). Engine khớp P-K, không khớp công thức Eco cũ (136,1 s).
- **T15:** engine 14,05%; mô phỏng tham chiếu 14,3%; công thức Eco cũ 25,2% (khi tắt phản hồi 26,4%) → cận trên.
- Little lệch −0,44…−0,53% (cổng ±3%). Split (bếp riêng) so P-K/Erlang-C lệch +1,1%/+5,4%/−0,5%.
- KitchenQueue: 30.240 hoán vị × 3 policy × 2 slot đúng; fuzz 720.000 thao tác 0 lệch.
- HourlyKitchenOracle Lẩu 18–21h: tay 31,0 đơn/ngày (930/tháng, CMLoss 47.929.875 đ), oracle 31,2 (lệch 0,65%); 4.000 ca ngẫu nhiên đúng; L_buổi = 0 ≤ L_giờ = 31,2 ≤ L_tháng.
- INC-01: 270 lượt (120 tải nặng + 150 thứ Sáu) 0 lệch (lần bỏ thứ 3 trong 600 s; kết thúc sau 10 tick hàng < 4; cửa sổ phản hồi chấp nhận tới T+29). ADD_STAFF giảm khách bỏ 1.303 → 591 (−54,6%), 0 trường hợp tệ hơn.
- INC-04: bản phát hành 365 ngày không có; bật injector 95 lần/365 ngày khớp hàm băm dựng lại; fork giữa chừng hash bằng nhau 20.000 tick.
- Soak: 2.250 chạy, 9,19 triệu agent, 64,2 triệu sự kiện, 0 vi phạm bất biến; trần 128 ném lỗi rõ, `IsFaulted = true`; tràn int ném `OverflowException`.
- BUG-010 và BUG-015 đóng thật; BUG-011 đóng cho ca cũ (còn lỗ mới, BUG-020).

## 5. Bug mới
| ID | Mức | Nội dung |
| :-: | :-: | :--- |
| BUG-016 | Major (spec/hiệu chỉnh) | INC-01 ở fixture I = 360: sự cố 42,5% ngày thứ Tư (Eco ≈ 50%), 73% thứ Sáu (Eco > 95%); 95–96% sự cố kết thúc đúng sau 10 tick; lúc cờ bật hàng nhìn thấy ≥ 4 chỉ 2%; chỉ 0–1% sống > 30 tick. Cửa sổ 30 tick và DefaultResponse "Auto" gần như không bao giờ hiện; đếm ngược "30 phút" sai thực tế; phản hồi sau khi sự cố kết thúc bị bỏ im lặng. Replay `inc01` (36 tick) được chọn từ 400 seed ở tải ép I = 600. |
| BUG-017 | Minor (Split; chặn TC-INC-6 của VS1.7) | `StreetEngine.AddTempStaff` tăng slot bếp nhưng không gọi `TryStartKitchen`; slot mới đứng không ≈ 2 phút game trong khi còn vé chờ (vi phạm BR-055). Combined không bị. Tái hiện: `qa3 splitresp2 11000034`. |
| BUG-018 | Minor (chặn VS1.7) | `ADD_STAFF` khi đã có thời vụ (MaxTempStaff = 1) vẫn nhận, ghi `Decision = Player` nhưng không hiệu ứng; 48/128 lệnh (37,5%) ở thứ Sáu cao điểm; VS1.7 có thể tính L4 oan. |
| BUG-019 | Minor (test) | Test Edge `StreetHtml_Inc01_…` không bắt số lộ trước khi chạm; cần so khớp `textContent` thẻ với "tên + đếm ngược". |
| BUG-020 | Minor | Bộ quét no-float lọt `1_000.5`, `2_0f`, `{1_0e1}` trong chuỗi nội suy, `System.Numerics.Complex`, `GC.GetTotalMemory` (6/11 đột biến đỏ đúng). Mã hiện tại chưa vi phạm. |
| BUG-021 | Minor | (a) Chữ biển hiệu ở zoom mặc định mất dấu ("CA PHE"); (b) `?t=abc` màn đen, `?dist=` không kẹp. |

INFO: biên giới T+30 mã Expired (4/650 ca); `AssertReleaseSafe` chỉ chạy trong CI, engine mặc định dùng catalog viết cứng chứ không đọc `incidents.json`; HUD chưa có "Ngày D" và "(còn X giờ Y phút)" (US-113, VS1.8).

## 6. Đánh giá `[GIA DINH]` của Tech Lead
Cờ INC-01 tính cả khách bỏ ở cửa: vô hại (8 vs 2.008 lần bỏ trong hàng). Kết thúc sau 10 tick ở 96%: điểm yếu dạy học thật (BUG-016). Replay ép tải I = 600 chỉ để trình diễn, KHÔNG đại diện trải nghiệm chơi thật; người chơi thật ở fixture thấy sự cố biến mất sau ~1 phút thực (1x).

## 7. Điều kiện trước VS1.6
1. Economist/BA chốt lại điều kiện kết thúc + oracle INC-01 theo BUG-016 (Economist đã sửa ở `01` v0.10.4 §18.10).
2. BA cập nhật `07_test_plan_vs1.md` §4 Ví dụ 4 và bảng T6/T15.
3. Tech Lead sửa BUG-017, BUG-018 trước khi VS1.7 nối L4.
4. Siết test Edge (BUG-019), bịt quét float (BUG-020).
5. Xem chữ biển ở zoom mặc định (BUG-021).

## 8. Chỉ người mới nhìn được
FPS thật trên iGPU (`?perf=1`, cổng 60/sàn 45); cảm nhận "phố sống" khi chạy liên tục; nhịp nhấp 1 Hz và cung đếm ngược; độ đọc được chữ biển và vòng cảm xúc; độ tối đêm/rạng đông (04:30–05:30); chạm ghim/thẻ bằng chuột hoặc ngón tay thật; màu 4 token (O-7 chưa trả lời); lần đầu cần Internet để tải Three.js.

Công cụ và ảnh của Tester ở scratchpad (`qa3`, `qa3shots`, `vs15mut`, `mut2.sh`).
