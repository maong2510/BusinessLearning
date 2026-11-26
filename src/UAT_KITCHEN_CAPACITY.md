# Biên bản Nghiệm thu (UAT) — `KitchenCapacityCalculator`

| | |
| :--- | :--- |
| **Người nghiệm thu** | Senior Business Analyst / Product Owner (`game-ba`) |
| **Nguồn** | `src/TEST_REPORT_KITCHEN_CAPACITY.md` (QA — build/test 159/159 PASS, oracle tay khớp tuyệt đối, BUG-005 Major + BUG-006 Minor), `docs/phase1/01_economic_model_spec.md` §17.2/§17.6 (DEC-091), `src/CapitalPulse.Sim/.../KitchenCapacityCalculator.cs`, `src/CapitalPulse.Demo/Program.cs` |
| **Đối chiếu Decision Log** | DEC-082, DEC-091 (gốc) → **DEC-097 (mới, v1.8)** |

---

## 1. Phạm vi nghiệm thu

Tính năng `KitchenCapacityCalculator` — thay thế cảnh báo text tĩnh DEC-082 cũ bằng cơ chế số liệu thật (Ω/ρ/CMLoss) cho tranh chấp công suất bếp giữa các `OrderChannel`, nối vào `CompanyRuntime`/`CapitalPulse.Demo`.

## 2. Đối chiếu Acceptance Criteria / Oracle

| Hạng mục | Kết quả QA | BA xác nhận lại |
| :--- | :--- | :--- |
| Build/Test | 159/159 PASS, không flaky (2 lần chạy độc lập) | Chấp nhận — QA đã tự chạy lại độc lập, không chỉ tin khai báo của Tech Lead |
| Oracle toán học (92.767.500đ, kịch bản Lẩu Ω=0,40) | Khớp tuyệt đối khi tính tay; lệch 900đ do làm tròn Money (DEC-090), không phải sai công thức | Chấp nhận |
| Công thức `CapacityDemand`/`CapacityMax`/`ρ`/`Ω` (§17.6.3) | Đúng | Chấp nhận |
| Phân bổ tổn thất `DineInPriority` (§17.6.4) | Đúng | Chấp nhận |
| `CMLoss` dùng `CM_delivery` thường, không dùng `CM^eff` (DEC-091 bổ sung) | Đúng | Chấp nhận |
| Biên ρ=100% | Không off-by-one | Chấp nhận |
| Company-mismatch (kiểu BUG-003 cũ) | Không tái diễn — kiến trúc mỗi company 1 instance riêng | Chấp nhận |
| **Mục tiêu thiết kế cốt lõi** ("người chơi tự ngộ ra qua số liệu khi tăng %Delivery giữ nguyên Tổng đơn") | **KHÔNG đạt** ở đúng thao tác tự nhiên nhất — BUG-005 Major | **Xác nhận đúng, đã điều tra độc lập bằng công thức §17.2/§17.6 (xem Mục 3 dưới)** |
| Cảnh báo `[VUOT CONG SUAT BEP]` khi `TotalCmLoss=0` | Hiển thị sai ngữ cảnh — BUG-006 Minor | **Xác nhận đúng, là lỗi UX hợp lệ** |

## 3. Điều tra BUG-005 — kết luận nghiệp vụ của BA

Đọc trực tiếp §17.2 (công thức $CM_{ch}$ theo kênh) và §17.6 (KitchenCapacityContention, DEC-091), không chỉ tin tóm tắt QA:

- Kịch bản gốc §17.3.3 và phép kiểm chứng lại §17.6.5 dùng **đúng 1 kịch bản**: Tổng đơn giữ nguyên 4.500/tháng, chỉ đổi tỷ trọng kênh (2.700 dine-in + 1.800 delivery). Ở kịch bản này `CapacityDemand = 2.700×1,00 + 1.800×1,00 = 4.500 = CapacityMax` ⇒ `Ω=0`. §17.6.5 tự ghi rõ: *"$\theta_{lau,delivery}=1,00$ và $U_{base,lau}=100\%$ chính là 2 con số được hiệu chỉnh ngược (calibrate) để tái lập đúng giả định nền... không phải trùng hợp."*
- Vậy toàn bộ -33,1%/tháng ở ví dụ gốc đến từ **CM-mix shift** (§17.2: phí nền tảng $\alpha_{plat}$ 20-27%, bao bì $c_{pack,delivery}$, phí ship $\sigma_{merchant}\times Fee_{ship}$ làm $CM_{delivery} < CM_{dinein}$), **không phải** từ Kitchen Capacity Contention.
- Kitchen Capacity Contention (Ω>0) chỉ kích hoạt khi **TỔNG số đơn thật sự tăng thêm** vượt `CapacityMax` — đúng như Tech Lead đã tự chứng minh ở README (kịch bản 3a của QA: dine-in giữ 20, CỘNG THÊM delivery), nhưng đây KHÔNG phải thao tác tự nhiên nhất người chơi sẽ thử (chỉ kéo %Delivery, giữ Tổng đơn mặc định — kịch bản 3b của QA).
- **Kết luận: 2 cơ chế ĐỘC LẬP, cả hai đều đúng về công thức và có giá trị giáo dục riêng** — không phải lỗi code, không phải lỗi số `θ`.

**Quyết định (phương án 2a, không phải 2b):** BA **KHÔNG** yêu cầu Economist sửa `θ_dinein=θ_delivery=1,00` của Quán lẩu. Lý do đã có sẵn và hợp lý ở bảng §17.6.2/DEC-091: nồi/bếp từ + sơ chế nước lèo-thịt-rau là thiết bị+công sức dùng chung suốt cả bữa, không giảm đi khi mang đi/giao hàng — đây là **sự thật kinh tế có chủ đích**, không phải số liệu tạm. Vấn đề thật nằm ở cách demo/UI dẫn dắt người chơi thử nghiệm, ngầm định sai rằng 1 thao tác duy nhất ("tăng %Delivery") sẽ minh họa đủ cả 2 bài học kinh tế khác bản chất nhau.

**DEC-097 đã ghi vào Decision Log** (`docs/phase1/03_functional_spec_backlog.md` v1.7 → v1.8, Mục 13): xác nhận CM-mix shift (§17.2) và Kitchen Capacity Contention (§17.6/DEC-091) là 2 cơ chế kinh tế độc lập, không gộp chung; demo/UI phải dẫn dắt người chơi thử riêng 2 kịch bản:

- **Kịch bản A — CM-mix shift:** giữ nguyên Tổng đơn mặc định (ví dụ 20/ngày), chỉ tăng dần %Delivery (20%→40%→60%→80%) — quan sát `CM ngày` giảm dần dù `Omega` luôn = 0,0%. Bài học: "giao hàng không miễn phí — phí nền tảng/bao bì/ship bào mòn CM/đơn, dù bếp không hề quá tải".
- **Kịch bản B — Kitchen Capacity Contention:** giữ "Số đơn hôm nay" = dine-in cố định (ví dụ 20), CỘNG THÊM đơn delivery vào TRÊN mức đó (tổng đơn ngày sau vượt `CapacityMax`) — quan sát `rho`/`Omega` tăng, dòng `[VUOT CONG SUAT BEP]`, CM "khóa cứng" ở mức CM thuần dine-in. Bài học: "tăng trưởng mù quáng vượt công suất bếp — nhận thêm đơn không đồng nghĩa phục vụ được thêm đơn".

Yêu cầu gửi Tech Lead/README: cập nhật `src/README.md`/prompt demo `CapitalPulse.Demo` theo đúng 2 kịch bản A/B tách biệt ở trên, không trình bày gộp như hiện tại.

## 4. BUG-006 — xác nhận yêu cầu Tech Lead

Xác nhận đây là lỗi UX hợp lệ (không sai số liệu): `Program.cs` chỉ kiểm tra `kitchenCapacity.Overflow.Bps > 0` trước khi in khối cảnh báo `[VUOT CONG SUAT BEP]`, thiếu điều kiện `TotalCmLoss > 0`, gây hiển thị cảnh báo gây hiểu lầm khi `Ω>0` nhưng không kênh nào thực sự mất đơn/mất CM (vượt công suất thuần do chính dine-in gây ra, dưới `DineInPriority`).

**Yêu cầu cho Tech Lead:** thêm điều kiện `kitchenCapacity.TotalCmLoss.MinorUnits > 0` (hoặc tương đương `DeliveryOrdersMissed + TakeawayOrdersMissed > 0`) trước khi in khối cảnh báo trong `Program.cs`. Mức độ: Minor, dễ fix (1 điều kiện), không chặn logic nghiệp vụ.

## 5. Kết luận

**PASS CÓ ĐIỀU KIỆN (Conditional Pass).**

Không có bug Critical/Blocker — toàn bộ công thức/Money/kiến trúc company-isolation của `KitchenCapacityCalculator` đều đúng. BUG-005 không phải lỗi code mà là khoảng cách thiết kế giữa "chứng minh được bằng kịch bản tay chọn cẩn thận" và "hành vi thật khi chơi tự nhiên" — đã xử lý bằng quyết định nghiệp vụ DEC-097 (2 cơ chế độc lập, demo phải tách kịch bản), không sửa code/công thức.

**Điều kiện bắt buộc trước khi đóng gói hoàn toàn thành PASS:**
1. Tech Lead fix BUG-006 (thêm điều kiện `TotalCmLoss > 0` trước khi in cảnh báo `[VUOT CONG SUAT BEP]` trong `Program.cs`).
2. Cập nhật `src/README.md`/hướng dẫn demo `CapitalPulse.Demo` theo đúng Kịch bản A/B tách biệt ở Mục 3 trên (gắn với DEC-097) — không còn trình bày "tăng %Delivery" như 1 thao tác duy nhất kỳ vọng thấy cả 2 hiệu ứng.

Không yêu cầu Economist xem lại số `θ` của Quán lẩu (đã xác nhận đúng ý kinh tế theo §17.6.2/DEC-091).

**Tài liệu liên quan:**
- `docs/phase1/01_economic_model_spec.md` §17.2, §17.6 (căn cứ công thức)
- `docs/phase1/03_functional_spec_backlog.md` v1.8 — Mục 0-undecim (changelog), Mục 13 (DEC-097)
- `src/TEST_REPORT_KITCHEN_CAPACITY.md` (báo cáo QA gốc, BUG-005/BUG-006)
