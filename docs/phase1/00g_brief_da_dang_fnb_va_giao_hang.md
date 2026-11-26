# Scope Change Brief #07 — Đa dạng định dạng F&B & Kênh phục vụ linh hoạt (Dine-in / Mang đi / Giao hàng)

**Ngày:** 2026-11-19
**Trạng thái:** Đã chốt — phát cho Chuyên gia Kinh tế, Senior BA, Tech Lead, Giảng viên tích hợp vào tài liệu sống.

## 1. Phát biểu yêu cầu gốc (nguyên văn chủ dự án)

> "Tôi cần thêm các mô hình về quán ăn nữa như. Quản lẩu, quán nước, quán ăn vặt, quán cơm, phở văn phòng vì như này sẽ phụ thuộc nhiều vào khá lớn đến sự lựa chọn mặt bằng hoặc cách thức hoạt động. Hình thức phục vụ sẽ có cả giao hàng và ăn tại chỗ chứ k cố định ăn tại chỗ. Giao hàng thì sẽ thêm các chi phí về nền tảng, đồ mang kèm, phí giao hàng.. các chi phí như ngoài thật"

## 2. Diễn giải phạm vi

Đây **không phải** một `BusinessModel` mới (F&B vẫn là 1 trong 5 mô hình đã chốt ở Brief #06) mà là **tổng quát hóa bên trong F&B** theo 2 trục độc lập, áp dụng cho mọi thành phố/mô hình F&B hiện có:

- **Trục A — Định dạng F&B (`FnbFormat`):** một thuộc tính của công ty F&B, chọn lúc thành lập, ảnh hưởng đến yêu cầu mặt bằng, cơ cấu chi phí, và độ phù hợp với từng kênh phục vụ.
- **Trục B — Kênh phục vụ (`OrderChannel`):** một thuộc tính của **từng đơn hàng**, không phải của công ty — một quán có thể vừa bán tại chỗ vừa giao hàng cùng lúc, tỷ lệ kênh (channel mix) là quyết định vận hành người chơi điều chỉnh liên tục, không khóa cứng lúc thành lập.

## 3. Quyết định đã chốt (DEC-xxx)

| # | Quyết định |
| :-- | :--- |
| DEC-080 | Thêm thực thể `FnbFormat` (bắt buộc chọn 1 khi thành lập công ty F&B, không đổi được sau khi thành lập — giống `BusinessModel`): **Quán lẩu, Quán nước/Cà phê, Quán ăn vặt, Quán cơm, Phở văn phòng**, cộng `Khác/Tự do` (giữ nguyên tham số hiện có của `kich_ban_game.md` làm baseline, không ràng buộc thêm) để không phá vỡ các kịch bản gốc đã kiểm toán. |
| DEC-081 | Mỗi `FnbFormat` có bộ tham số định hướng (Economist chịu trách nhiệm số chính xác, đây là **chủ ý thiết kế** không phải số cuối): độ nhạy mặt bằng (foot-traffic vs lưu trú), m²/chỗ ngồi tối thiểu, thời gian chiếm bàn trung bình, biên độ giá vé trung bình, độ tập trung theo giờ (peak concentration), **độ phù hợp giao hàng (`deliverySuitability`: Thấp/Trung bình/Cao)**. |
| DEC-082 | Quán lẩu: `deliverySuitability = Thấp` (món cần nấu tại bàn, khó đóng gói nguyên trạng) — không cấm giao hàng nhưng mô hình phải tự chịu hệ quả (CM giao hàng thấp hơn hẳn, tỷ lệ hủy đơn/khách phàn nàn cao hơn nếu ép tỷ trọng giao hàng cao). Không hard-lock, dạy bằng hệ quả số liệu, đúng nguyên tắc "số liệu thắng cảm tính" của điều lệ. |
| DEC-083 | Kênh phục vụ (`OrderChannel`): **Ăn tại chỗ (Dine-in) / Mang đi tự lấy (Takeaway) / Giao hàng (Delivery)**. Tỷ lệ giữa 3 kênh là biến vận hành người chơi thấy & điều chỉnh theo thời gian thực (ví dụ bật/tắt nhận đơn 1 hoặc nhiều nền tảng giao hàng), không phải lựa chọn một lần. |
| DEC-084 | Chi phí phát sinh riêng cho kênh Giao hàng, tách bạch khỏi P&L dine-in trong báo cáo (CM theo kênh phải hiển thị riêng, không gộp — đúng tinh thần Mục 16 của Economist về Economic Profile theo mô hình): <br>1. **Phí nền tảng (Platform Commission):** % trên giá bán, theo đối tác giao hàng (mô phỏng kiểu GrabFood/ShopeeFood/BeFood ngoài đời — khoảng 20-27%, Economist chốt số chính xác kèm nguồn). <br>2. **Chi phí bao bì mang đi/giao hàng (Packaging Cost):** chi phí biến đổi/đơn, cộng vào COGS, khác bao bì dine-in (thường bằng 0). <br>3. **Phí vận chuyển (Shipping Fee):** có thể do quán chịu toàn bộ, khách chịu toàn bộ, hoặc chia sẻ (đồng khuyến mãi "miễn phí ship" làm giảm biên) — người chơi cấu hình được, giống chính sách thật ngoài đời. |
| DEC-085 | Ràng buộc vận hành dùng chung bếp (shared kitchen capacity): đơn giao hàng và đơn tại chỗ **cạnh tranh cùng một hàng đợi bếp** (không phải 2 line sản xuất tách biệt trừ khi người chơi đầu tư "Khu bếp giao hàng riêng" — nâng cấp trả phí ở M-sau). Đây là cơ chế dạy về đánh đổi công suất (capacity trade-off), nối với Mục 16 Capacity-based đã có cho Dịch vụ cá nhân. |
| DEC-086 | Không bắt buộc tích hợp ngay toàn bộ nền tảng giao hàng thật ở M0-M2; dùng **"Nhà cung cấp nền tảng giao hàng" mô phỏng** (named mock, không dùng thương hiệu thật ngoài game để tránh vấn đề pháp lý/nhái thương hiệu) với tham số commission/SLA cấu hình được. |
| DEC-087 | `FnbFormat` không thay số nền của các Kịch bản 1-4 đã kiểm toán trong `01_economic_model_spec.md` — các kịch bản đó coi như `FnbFormat = Khác/Tự do`, số liệu giữ nguyên, không hồi tố. |

## 4. Mô tả 5 định dạng F&B mới (định hướng, Economist tinh chỉnh số)

| Định dạng | Phụ thuộc mặt bằng | Thời gian chiếm bàn | Giao hàng | Đặc điểm vận hành |
| :--- | :--- | :--- | :--- | :--- |
| **Quán lẩu** | Cao — cần không gian lớn, hút mùi/thông gió, bàn nhóm | Dài (60-120 phút), khách theo nhóm | Thấp | Ticket trung bình cao, tập trung giờ tối/cuối tuần, tồn kho nguyên liệu tươi rủi ro cao |
| **Quán nước/Cà phê** | Trung bình — vị trí mặt phố quan trọng hơn diện tích | Trung bình-dài (khách ở lại làm việc) | Cao | Biên lợi nhuận gộp cao, chi phí nguyên liệu thấp, cạnh tranh theo thương hiệu/trải nghiệm |
| **Quán ăn vặt** | Thấp — có thể là kiosk/xe đẩy, diện tích nhỏ | Ngắn, khách vãng lai | Cao | Ticket thấp, vòng quay nhanh, vốn mở thấp, dễ nhái/cạnh tranh trực tiếp |
| **Quán cơm** | Trung bình — gần khu dân cư/công sở | Ngắn-trung bình, peak trưa rất gắt | Trung bình-Cao | Áp lực chi phí nguyên liệu theo ngày, định suất (portion costing), nhạy cảm giá với khách lặp lại |
| **Phở văn phòng** | Cao (vị trí) — bắt buộc gần cụm văn phòng, peak sáng/trưa cực hẹp | Ngắn, quay vòng rất nhanh | Trung bình-Cao | Rủi ro tập trung theo giờ cực cao (over/under-staff), vị trí quyết định 80% thành công |

## 5. Nhiệm vụ Vòng 1G cho từng vai trò

- **Chuyên gia Kinh tế** (`01_economic_model_spec.md` → v0.9): chốt số tham số cho 5 `FnbFormat` (bảng ở Mục 4, thay định hướng bằng số thật có căn cứ hoặc giả định rõ ràng `[GIA DINH]`); công thức CM theo kênh (`CM_dinein` vs `CM_delivery` vs `CM_takeaway`), ví dụ số minh họa phí nền tảng 23% + bao bì 8.000₫/đơn + ship do quán chịu 50%; cảnh báo rủi ro nếu người chơi đẩy quán lẩu lên >40% tỷ trọng giao hàng.
- **Senior BA** (`03_functional_spec_backlog.md` → v1.5): thêm Epic mới (vd E-36 "Định dạng F&B & Kênh phục vụ"), entity `FnbFormat`, `OrderChannel`, `DeliveryPlatformProfile` vào Data Dictionary; user stories cho chọn định dạng lúc thành lập, bật/tắt nền tảng giao hàng, cấu hình chính sách ship-phí; business rule cho shared kitchen queue (DEC-085); cập nhật Decision Log DEC-080..087.
- **Tech Lead** (`04_technical_architecture_spec.md` → v0.7): thiết kế `FnbFormat` theo đúng pattern class-table đã dùng cho `BusinessModel` (không phá dữ liệu F&B hiện có); `Order.channel` field + `DeliveryPlatformAdapter` (mock, commission/SLA cấu hình); mô hình hàng đợi bếp dùng chung (capacity contention) giữa kênh dine-in/delivery; cập nhật `KpiSetId`/HUD để hiển thị CM tách theo kênh.
- **Giảng viên** (`02_learning_design_spec.md` → v0.7): mục tiêu học tập mới về "kênh phân phối thay đổi biên lợi nhuận" — vì sao một số định dạng (lẩu) không nên đuổi theo giao hàng, đánh đổi công suất bếp dùng chung, bài học về chính sách ai chịu phí ship.

## 6. Việc KHÔNG làm ở vòng này (giữ phạm vi gọn)

- Không tích hợp API nền tảng giao hàng thật (GrabFood/ShopeeFood...) — chỉ mock có tham số thật.
- Không mở định dạng F&B theo múi giờ/vùng khác ngoài 17 địa phương đã chốt ở Brief #05.
- Không đổi số nền Kịch bản 1-4 gốc trong `kich_ban_game.md` (DEC-087).
