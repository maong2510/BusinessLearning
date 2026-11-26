# Scope Change Brief #08 — Platform mục tiêu: Web trước, Mobile sau

**Ngày:** 2026-11-20
**Trạng thái:** Đã chốt — phát cho Tech Lead đánh giá lại stack client.

## 1. Phát biểu yêu cầu gốc

> "Game này mục tiêu là chơi trên web, giai đoạn sau nếu thu hút được người dùng thì sẽ triển khai bản trên mobile."

Bối cảnh phát sinh: chủ dự án muốn dựng tới UI 3D để tự trải nghiệm. Kiểm tra máy hiện tại không có Unity Editor/Hub cài sẵn — và quan trọng hơn, mục tiêu platform thật của sản phẩm không phải desktop/Unity-native mà là **web**.

## 2. Diễn giải phạm vi

**D-01 (Engine client = Unity 6 LTS) ở `04_technical_architecture_spec.md` §1.1/§1.4, hiện hành, cần đánh giá lại** — không tự động giữ nguyên chỉ vì đã chốt trước đây, vì bối cảnh platform đã đổi căn bản (trước đó ngầm giả định desktop-first, giờ là web-first).

**KHÔNG đổi:** toàn bộ `CapitalPulse.Sim` (Simulation Core .NET 10, Clean Architecture, DDD) — đây là lớp logic nghiệp vụ độc lập platform, đã được thiết kế tách biệt khỏi Presentation từ đầu (đúng giá trị của Dependency Rule §19), không bị ảnh hưởng bởi quyết định đổi client.

**Cần quyết định lại:** lớp Presentation (client) và Gateway (API) — hiện `04_technical_architecture_spec.md` giả định Unity 6 LTS (URP) + ASP.NET Core Gateway (Minimal API + gRPC + WebSocket) cho Unity client kết nối. Nếu client đổi sang web, công nghệ client đổi (Unity → framework web 3D), nhưng Gateway API vẫn cần (web client cũng gọi API tương tự, chỉ đổi giao thức ưu tiên — có thể bỏ gRPC, giữ WebSocket/HTTP REST vì web browser native hỗ trợ tốt hơn).

## 3. Quyết định đã chốt (DEC-xxx)

| # | Quyết định |
| :-- | :--- |
| DEC-098 | Platform mục tiêu MVP: **Web (desktop + mobile browser)**. Mobile app native là **giai đoạn sau**, điều kiện là có traction người dùng — không cam kết mốc cụ thể, không chặn M0-M6. |
| DEC-099 | Tech Lead đánh giá lại D-01 (engine client) dưới ràng buộc mới: ưu tiên công nghệ **chạy thẳng trong browser, không cần cài đặt gì phía người chơi**, tải nhanh, và có đường đi hợp lý sang mobile sau (web app wrapping hoặc build lại native) mà không phải viết lại toàn bộ logic trình bày. |
| DEC-100 | `CapitalPulse.Sim` (Simulation Core) và toàn bộ lớp Domain/Application đã có **không đổi** — giá trị của việc tách lớp triệt để (Clean Architecture, DEC-091) chính là ở đây: đổi client không đòi migrate logic kinh tế. |
| DEC-101 | Gateway API (ASP.NET Core) vẫn giữ, nhưng ưu tiên lại giao thức: **HTTP REST + WebSocket** là chính (web-native), gRPC-Web chỉ xem xét nếu có nhu cầu cụ thể sau — không bắt buộc ngay. |

## 4. Nhiệm vụ cho Tech Lead

1. Viết lại/mở rộng §1 của `04_technical_architecture_spec.md`: bảng so sánh ngắn 2-3 phương án client web-3D thực tế (ví dụ: Unity WebGL build vs framework web 3D thuần như Three.js/Babylon.js/PlayCanvas), dùng đúng khung tiêu chí đã dùng ở §1.2 (Unity vs Unreal) — trọng số theo đúng ràng buộc mới (tải nhanh/không cài đặt/kích thước build/dễ tuyển dụng/chi phí/đường đi mobile sau), chọn 1 phương án, ghi rõ lý do.
2. Cập nhật D-01, bảng Stack §1.4 theo phương án đã chọn.
3. Ghi DEC-098..101 vào Decision Log (`03_functional_spec_backlog.md`, phối hợp hoặc tự ghi).
4. Xây 1 Gateway API tối thiểu (ASP.NET Core, HTTP) expose `SimulationKernel`/`LedgerSystem`/`FnbOrderSystem` đã có sẵn trong `CapitalPulse.Sim`/`CapitalPulse.Infrastructure` — không viết lại logic, chỉ bọc thêm lớp Presentation/API.
5. Xây 1 trang web 3D tối thiểu (theo công nghệ đã chọn ở bước 1) gọi Gateway API thật, hiển thị được ít nhất: chọn công ty, xem số liệu công ty (CM/ngày, Omega, cảnh báo) dưới dạng không gian 3D đơn giản (ví dụ 1 cửa hàng 3D, click để đặt đơn) — đủ để chủ dự án MỞ TRÌNH DUYỆT và thấy được.

## 5. Việc KHÔNG làm ở vòng này

- Không build Unity project thật (không có Unity Editor trên máy, và platform mục tiêu đã đổi sang web).
- Không làm mobile app native — đây là giai đoạn sau có điều kiện (DEC-098).
- Không yêu cầu đồ họa đẹp/hoàn chỉnh — mục tiêu là "chạy thật, nối Sim Core thật" giống tinh thần console demo trước đó, chỉ đổi hình thức hiển thị sang web 3D.
