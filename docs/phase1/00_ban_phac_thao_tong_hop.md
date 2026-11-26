# CAPITAL PULSE 3D — BẢN PHÁC THẢO TỔNG HỢP PHASE 1

| | |
| :--- | :--- |
| **Tài liệu** | Bản phác thảo tổng hợp Phase 1 (Master Synthesis) |
| **Phiên bản** | **v3.1** — cập nhật sau 7 Scope Change Brief + khởi động Phase 3 thật |
| **Chủ sở hữu** | Điều phối viên (Claude Code), tổng hợp từ 4 vai trò chuyên môn |
| **Ngày** | 2026-11-19 |
| **Trạng thái** | Phase 1 hoàn thành vòng mở rộng thứ 3; Phase 2 có Art Bible văn bản + 9 màn hình UI tương tác; **Phase 3 đã có code thật** (`src/CapitalPulse.Sim`, .NET 10, 87/87 test pass) — tiếp tục song song với Phase 2 |
| **Tài liệu nguồn** | `kich_ban_game.md` (tầm nhìn gốc, chỉ đọc) |
| **Thay thế** | v3.0 (2026-11-19, sau Brief #07) — đã lỗi thời vì chưa có cập nhật .NET 10 + chốt lại stack dữ liệu |

---

## 1. Hành trình Phase 1 — 7 thay đổi phạm vi, không phải 1 bản phác thảo tĩnh

Phase 1 ban đầu dự kiến 3 vòng cố định (Đặc tả độc lập → Phản biện chéo → Hợp nhất). Thực tế, chủ dự án liên tục bổ sung tầm nhìn **ngay trong lúc 4 agent đang làm việc**, biến Phase 1 thành một chuỗi 7 Scope Change Brief, mỗi brief được tích hợp tức thì vào 4 tài liệu chính trước khi chuyển sang brief tiếp theo.

```mermaid
flowchart LR
    V1["Vòng 1<br/>Đặc tả độc lập"] --> B1["#01 Thế giới Online"]
    B1 --> B2["#02 Đa tiền tệ"]
    B2 --> B3["#03 Đa ngôn ngữ"]
    B3 --> V2["Vòng 2<br/>Phản biện chéo"]
    V2 --> B4["#04 Trần vốn & Tín dụng &<br/>Nhịp thời gian"]
    B4 --> B5["#05 Địa lý thật<br/>(VN + Trung Quốc)"]
    B5 --> B6["#06 Đa mô hình<br/>kinh doanh"]
    B6 --> SYN2["Vòng 3<br/>Hợp nhất v2.0"]
    SYN2 --> P2["Phase 2<br/>Thiết kế thị giác"]
    P2 --> B7["#07 Đa dạng F&B &<br/>Kênh phục vụ"]
    B7 --> SYN["Hợp nhất v3.0<br/>(tài liệu này)"]
```

| # | Brief | Nội dung cốt lõi | File |
| :-- | :--- | :--- | :--- |
| 1 | Thế giới Online | Game **online, nhiều người chơi chia sẻ 1 thế giới**; 7 vị thế kinh tế; Contract Engine là trung tâm tương tác | `00a_brief_the_gioi_online.md` |
| 2 | Đa tiền tệ | 6 tiền tệ (VND/USD/CNY/JPY/KRW/EUR); 3 lớp tiền tệ (giao dịch/chức năng/trình bày); Landed Cost | `00b_brief_da_tien_te.md` |
| 3 | Đa ngôn ngữ | vi-VN/en-US, chuyển đổi tức thì, độc lập với tiền tệ | `00c_brief_ngon_ngu.md` |
| 4 | Trần vốn & Tín dụng & Thời gian | Vốn khởi điểm tối đa 1 tỷ VNĐ, không vay ngân hàng ngày 0, lộ trình G0→G1→G2; World Clock 1 ngày thực = 6 ngày game | `00d_brief_von_va_thoi_gian.md` |
| 5 | Địa lý thật | Bỏ Nhật Bản, chỉ phát triển **Việt Nam + Trung Quốc**; 17 địa phương thật (11 VN + 6 TQ), số liệu dân số/mật độ/chi phí có nguồn kiểm chứng | `00e_brief_dia_ly_thuc.md` |
| 6 | Đa mô hình kinh doanh | Ngoài F&B: **Retail, Dịch vụ cá nhân, E-commerce, Tech/SaaS**; 3 nhóm công thức kinh tế riêng (Margin/Capacity/Burn-based) | `00f_brief_da_mo_hinh_kinh_doanh.md` |
| 7 | Đa dạng F&B & Kênh phục vụ | **5 định dạng F&B** (Lẩu/Nước-Cà phê/Ăn vặt/Cơm/Phở văn phòng) chọn lúc thành lập; kênh Dine-in/Takeaway/Delivery linh hoạt theo đơn; phí nền tảng + bao bì + ship; hàng đợi bếp dùng chung | `00g_brief_da_dang_fnb_va_giao_hang.md` |

**Sự cố đáng ghi lại:** giữa Vòng 1, cả 4 agent cùng chạm giới hạn tốc độ của model Opus cùng lúc, khiến 2 tài liệu bị cắt giữa dòng. Toàn bộ được khôi phục bằng việc chuyển sang model Sonnet — không mất nội dung đã viết tốt.

---

## 2. Tầm nhìn sản phẩm cuối Phase 1

**CAPITAL PULSE 3D** đã đi từ "game về một quán cà phê" thành **nền tảng mô phỏng khởi nghiệp đa ngành, đa quốc gia, nhiều người chơi, neo vào dữ liệu thật**:

- Người chơi khác là đối tác góp vốn, chủ nhà, nhà cung cấp, chủ nợ, hoặc đối thủ thật — mọi tương tác đi qua **Contract Engine** có cưỡng chế thật.
- Thế giới có 6 loại tiền tệ thật và **17 địa phương thật** ở Việt Nam và Trung Quốc, với số liệu mật độ dân cư/chi phí sinh hoạt được kiểm chứng bằng nguồn chính thức (cổng chính quyền Bắc Kinh, CBRE, GSO Việt Nam) — không bịa số.
- Người chơi khởi nghiệp đúng như đời thực: tối đa 1 tỷ VNĐ, không ngân hàng nào cho vay ngay, phải tự xây uy tín hoặc tài sản trước khi có đòn bẩy nợ.
- Thời gian trôi nhanh và thật: 1 ngày thực = 6 ngày game.
- **Người chơi chọn ngành kinh doanh** ngay từ bước đầu tiên — không chỉ F&B. Dịch vụ cá nhân dạy tư duy công suất (doanh thu bị chặn trên bởi số ghế×giờ mở), Tech/SaaS dạy tư duy ngược hẳn trực giác F&B ("lỗ ròng kéo dài có thể là chiến lược đúng, không phải thất bại").
- **Bên trong F&B, 5 định dạng thật** (Quán lẩu, Quán nước/Cà phê, Quán ăn vặt, Quán cơm, Phở văn phòng) và 3 kênh phục vụ linh hoạt (Dine-in/Takeaway/Delivery) dạy bài học "giao hàng không miễn phí" — số liệu cho thấy ép 40% đơn qua giao hàng làm Quán lẩu mất 33% lợi nhuận/tháng (tranh chấp bếp dùng chung) trong khi Quán ăn vặt lại tăng 15% (không cạnh tranh capacity) — cùng một chính sách, hai hệ quả ngược hẳn nhau.

---

## 3. Phạm vi MVP cuối cùng (đã chốt)

| Hạng mục | Quyết định cuối |
| :--- | :--- |
| Chế độ chơi | Shard chia sẻ 1 quận, 24–60 người chơi đồng thời, server-authoritative, multiplayer-first. Chế độ tập lái song song, NPC đóng thế, tốc độ tùy chỉnh riêng |
| **Mô hình kinh doanh** | **F&B là Must-have duy nhất đầy đủ chiều sâu (M0-M6).** Retail (M7) → Dịch vụ cá nhân (M8) → E-commerce (M9) → Tech/SaaS (M10) nối tiếp. Lõi dữ liệu (`BusinessModel`/`Offering`/`CostComponent`/`CapacityUnit`) tổng quát hóa từ M0, không phá vỡ 83+ user story F&B đã có |
| **Định dạng F&B & Kênh phục vụ** | F&B có **5 định dạng con** chọn lúc thành lập (bất biến): Quán lẩu, Quán nước/Cà phê, Quán ăn vặt, Quán cơm, Phở văn phòng (+ Khác/Tự do = baseline gốc không đổi). Mỗi đơn hàng chọn **1 trong 3 kênh** Dine-in/Takeaway/Delivery linh hoạt, không khóa theo quán. Giao hàng cộng phí nền tảng (~20-27%) + bao bì + ship (cấu hình ai chịu), và tranh chấp 1 hàng đợi bếp dùng chung với dine-in |
| **Quốc gia & địa phương** | **Việt Nam + Trung Quốc** (Nhật/Hàn/Mỹ/EU tạm hoãn). 17 địa phương thật đã chốt, thứ tự: TP.HCM + Hà Nội (M0-M2) → Bắc Kinh (M3) → Đà Nẵng/Hải Phòng/Hàng Châu/Thâm Quyến (M4-M5) → 7 địa phương VN còn lại + Trùng Khánh/Côn Minh (M6+). Ranh giới hành chính VN dùng **sau sáp nhập 2025** |
| Tiền tệ | VND/USD/CNY/JPY/KRW/EUR, USD là tiền tệ trình bày chuẩn, 3 lớp L1/L2/L3 tách biệt triệt để |
| Ngôn ngữ | vi-VN + en-US, chuyển đổi tức thì |
| Vốn & Tín dụng | Trần cứng 1 tỷ VNĐ; chỉ Bootstrap/Equity ở G0; vay tín chấp (G1) sau ~90 ngày game dòng tiền dương + trả nợ đúng hạn 100%; vay thế chấp (G2) khi có tài sản; vay ngang hàng (ARC-05) mở sớm từ **M2** — lối thoát hợp lệ duy nhất ở G0 |
| Nhịp thời gian | World Clock: 1 ngày thực = 6 ngày game (1 tick = 10 giây thực); Chế độ tập lái không theo tỷ lệ này |
| Vị thế người chơi | ARC-01 (chủ quán) Must; ARC-02/03/04 (đầu tư/chủ nhà/cung ứng) Must mức tối thiểu; ARC-05/06/07 NPC-first, mở dần M2-M6 |
| Nhượng quyền | 3 cơ chế riêng biệt: Fee-only và One-time Buyout (không khóa 180 ngày), Equity Franchise (khóa 180 ngày, giống đầu tư thật) |

**Tổng khối lượng đặc tả:** **98 user story**, **44 quy tắc nghiệp vụ**, **49 thực thể dữ liệu**, 10+ luồng nghiệp vụ, 24+ module kỹ thuật (+ `AuctionSystem`, `BookingSystem`, `SubscriptionBillingSystem`, `FundingRoundSystem`, `KitchenQueue`/`DeliveryPlatformAdapter` mới), **87+ Decision Log entries**, 4 Cross-Review phản biện chéo, **1 Art Bible & Visual Spec văn bản** (673 dòng, 11 mục), và **1 bộ thiết kế thị giác tương tác** (8 màn hình Management Tablet, xem Mục 6).

---

## 4. Bản đồ tài liệu Phase 1 + Phase 2 (18 file)

| # | File | Chủ sở hữu | Phiên bản cuối |
| :-- | :--- | :--- | :-: |
| 1 | `kich_ban_game.md` | Chủ dự án | — (chỉ đọc) |
| 2 | `docs/00_dieu_le_doi_ngu.md` | Điều phối viên | Cập nhật liên tục |
| 3-9 | `00a`–`00g_brief_*.md` | Điều phối viên | v1.0 mỗi file (7 brief) |
| 10 | `01_economic_model_spec.md` | Chuyên gia Kinh tế | **v0.9** |
| 11 | `02_learning_design_spec.md` | Giảng viên | **v0.7** |
| 12 | `03_functional_spec_backlog.md` | Senior BA | **v1.5** |
| 13 | `04_technical_architecture_spec.md` | Tech Lead | **v0.8** |
| 14-17 | `05_cross_review_{economist,lecturer,ba,techlead}.md` | 4 vai trò | v1.0 mỗi file |
| 18 | `docs/phase2/01_art_bible_visual_spec.md` | Designer 3D | v1.0 (673 dòng, 11 mục) |
| 19 | `src/CapitalPulse.Sim/` + `src/README.md` | Tech Lead | Code thật — xem Mục 6.3 |

### 4.1 Lịch sử phiên bản `04_technical_architecture_spec.md` đáng ghi nhận

v0.7 (Brief #07) → **v0.7.1** (nâng cấp runtime .NET 8 → **.NET 10**, theo yêu cầu dùng bản mới nhất, môi trường build đã có sẵn) → **v0.8** (một vòng đảo quyết định đã xử lý minh bạch: chủ dự án yêu cầu chuyển toàn bộ sang MongoDB+Redis, Tech Lead soạn thiết kế lại, rồi chủ dự án **đảo ngược** ngay sau đó — "quay lại PostgreSQL, có thể kết hợp Mongo nếu cần, dùng Redis để tối ưu hiệu năng". Kết quả cuối v0.8: **giữ nguyên PostgreSQL 16 + TimescaleDB** làm CSDL chính (lý do cũ không đổi: transaction nguyên tử xuyên company, `jsonb`, partitioning), **Redis** là lớp tối ưu hiệu năng mới bổ sung (cache `DashboardReadModel`, pub/sub real-time đa instance Gateway, session/token, rate-limit, idempotency key, leaderboard), **MongoDB không bắt buộc** — chỉ được phép dùng riêng cho telemetry thô (OpenTelemetry, schema biến đổi, không tham gia bất biến ∑Nợ=∑Có nên không cần ACID). Không có file nào khác bị ảnh hưởng bởi vòng đảo hướng này.

---

## 5. Decision Log — 10 quyết định có ảnh hưởng lớn nhất (trong 75+ đã ghi)

| Mã | Quyết định | Vì sao quan trọng |
| :--- | :--- | :--- |
| DEC-010/011/012 | Multiplayer-first ngay từ story/kiến trúc đầu tiên | Thay đổi nền tảng nhất của toàn dự án |
| DEC-022/023 | `Money{minorUnits,currency}`; tiền tệ chức năng không đổi sau giao dịch đầu | Phòng lỗi tài chính kinh điển; BA tự phát hiện nguy cơ exploit, brief không yêu cầu |
| DEC-045 | AR/AP là thực thể có kỳ hạn thật | Quyết định kiến trúc then chốt cho CCC có ý nghĩa thật |
| DEC-049 | 3 cơ chế nhượng quyền, chỉ Equity bị khóa 180 ngày | Quyết định trực tiếp của chủ dự án, logic kinh tế rõ ràng |
| DEC-050/051 | Trần vốn 1 tỷ VNĐ, không vay ngân hàng ngày 0 | Thay đổi độ khó 3 tháng đầu nhiều nhất toàn Phase 1 |
| DEC-056/057 | World Clock 1 ngày thực = 6 ngày game | Hợp nhất 2 phát biểu nhịp thời gian từng mâu thuẫn nhau |
| DEC-062 | VN + Trung Quốc thay Nhật Bản; 4 nước khác "tạm hoãn" không "Won't" | Giữ đường mở lại khi có nguồn lực, không đóng cứng |
| DEC-064 | Mọi số liệu địa lý phải có nguồn (Official/Reference), không bịa | Dẫn tới phát hiện mật độ Hà Nội bị sai lệch 237%, giá thuê sai lệch 370% trong ước lượng ban đầu |
| DEC-070/073 | `BusinessModel` là lựa chọn đầu tiên; F&B vẫn Must-have duy nhất đủ sâu ở MVP | Mở đường đa ngành mà không phá sản chất lượng giáo dục hiện có |
| DEC-071 | Tổng quát hóa `MenuItem/Ingredient` → `Offering/CostComponent/CapacityUnit` bằng kế thừa bảng, không đổi schema cũ | Tránh phải migrate hồi tố hàng trăm nghìn dòng dữ liệu vận hành khi mở ngành thứ 2 |
| DEC-080/083 | `FnbFormat` là lựa chọn phụ bất biến trong F&B (không phải `BusinessModel` mới); `OrderChannel` là thuộc tính của từng đơn hàng, tỷ lệ linh hoạt không khóa theo quán | Tránh nhầm lẫn với E-00 (5 BusinessModel), giữ đúng tinh thần "dạy bằng hệ quả, không hard-lock" |
| DEC-085 | Đơn Dine-in và Delivery dùng chung 1 hàng đợi bếp (`KitchenQueue`), không có line sản xuất riêng trừ khi mua nâng cấp (hoãn M-sau) | Là nguyên nhân thật của hệ quả kinh tế (không phải phí nền tảng) — số liệu Mục 17 cho thấy đây là biến quyết định, không phải %CM đơn lẻ |
| DEC-087 | Không hồi tố số nền 4 Kịch bản gốc đã kiểm toán trong `01_economic_model_spec.md` khi thêm `FnbFormat` | Giữ nguyên vẹn toàn bộ kiểm toán công thức đã làm trước đó, coi các kịch bản gốc là `FnbFormat = Khác/Tự do` |

Bảng đầy đủ 87+ Decision Log nằm trong `03_functional_spec_backlog.md` Mục 13 — đây là nguồn chân lý duy nhất, không sao chép lại toàn bộ ở đây để tránh lệch phiên bản.

---

## 6. Sản phẩm thị giác đã có (Phase 2 hoàn thành 2 nhánh)

### 6.1 Bộ UI tương tác "Management Tablet" — 8 màn hình

**https://claude.ai/artifact/6y5YghQUtvALZ7zgPpCLZr**

| Màn hình | Minh họa trực tiếp |
| :--- | :--- |
| Chọn Mô hình Kinh doanh (mới) | Bước Pre-Launch đầu tiên, F&B khả dụng, 4 ngành khác hiện khóa kèm mốc M7-M10 cụ thể |
| Khảo sát Thực địa (mới) | AR Market Lens: heat-map mật độ dân cư **thật** theo thành phố (TP.HCM 37.000 / Hà Nội 32.000 / Bắc Kinh 7.300 người/km²), mặt bằng trống bấm được |
| Dashboard Tổng quan | 3 KPI sống còn, chuyển đổi VI/EN và VND/USD thật, cảnh báo thanh khoản động |
| Định giá Menu | Máy tính Lãi góp sống, thanh trượt tái hiện đúng "bẫy Siêu Sale App" của Kịch bản 1 |
| Báo cáo Dòng tiền 4 cấp | Tab Ngày/Tuần/Tháng/Quý, cầu nối trực quan DIO+DSO−DPO=CCC |
| Giải phẫu Hậu kiểm | Biểu đồ waterfall tái hiện đúng số liệu Kịch bản 1 Lựa chọn A (−109,5 triệu), phân rã N1-N4, phản thực |
| Hợp đồng Góp vốn | Điều khoản "Full Ratchet" đánh dấu rủi ro cao, giải thích hậu quả bằng số nhưng không chặn ký |
| Ví Đa Tiền tệ | Quy đổi 6 loại tiền sống, ví dụ lỗ tỷ giá nhập khẩu Bắc Kinh dùng đúng số liệu Brief #02 |

### 6.2 Art Bible & Visual Spec (văn bản, `docs/phase2/01_art_bible_visual_spec.md`)

Định vị: "đô thị châu Á đương đại dưới ánh sáng ban ngày tự nhiên — đủ chi tiết để đọc sức khỏe kinh doanh từ xa bằng mắt, không hoạt hình, không hyper-realistic tốn hiệu năng." Giải bài toán "SaaS không có mặt tiền" bằng "mặt tiền thông tin" (data wall diegetic hiển thị MRR/Churn/Runway, mật độ bàn trống = ẩn dụ sa thải). Khối asset chặn M0-M2: kiến trúc modular TP.HCM Q1 + Hà Nội phố cổ, nội thất F&B 2 cấp giá, rig nhân vật + animation theo 4 khu kinh tế VN.

> **Đã làm thêm (sau v3.0):** màn hình "01b · Vận hành & Kênh phục vụ" — thanh trượt tỷ trọng giao hàng, hàng đợi bếp dùng chung, bảng CM tách theo kênh, minh họa trực tiếp số liệu Lẩu (−33%/tháng) vs Ăn vặt (+15%/tháng) ở 40% giao hàng.
>
> **Chưa làm:** màn hình riêng cho Dịch vụ cá nhân (Booking) / SaaS (MRR/Runway) ở M8/M10 — đề xuất làm tiếp nếu chọn hướng "Tiếp tục thiết kế".

### 6.3 Phase 3 — Code thật đã có (M0, lượt đầu)

`src/CapitalPulse.Sim` (.NET 10 class library headless, không reference Unity) + `src/CapitalPulse.Sim.Tests` (xUnit) — **build 0 lỗi, 87/87 test pass**, đã verify bằng clean rebuild. Đã code: `Money` (long + currency, không float), `WorldClock` (2 cơ chế tách biệt: Online Shard 10s/tick vs Chế độ tập lái), `BusinessModel`/`Offering`/`CostComponent`/`CapacityUnit` (class-table inheritance), `FnbFormat`/`FnbFormatAssignment` (bất biến), `OrderChannel`, `MarginBasedCalculator` (test đối chiếu trực tiếp ví dụ số Economist §17.3, sai lệch ±1đ do long vs số thập phân minh họa).

**4 điểm `[GIA DINH]` cần Economist/BA xác nhận lại** trước khi dùng production: tham số cụ thể `FnbFormatProfile`, tốc độ gốc chế độ tập lái (1x = 1s thực/tick), chính sách làm tròn từng bước công thức CM, `PeakConcentrationBps` của Freeform = 0.

**Việc còn lại ưu tiên tiếp theo:** `SimulationKernel` + `TimeSystem` → `LedgerSystem`/double-entry (tái dùng đúng `MarginBasedCalculator`, không viết lại công thức ở bước posting) → Gateway/SimHost thật (PostgreSQL/TimescaleDB/Redis theo v0.8) → bảng con cụ thể Offering/CostComponent → Roslyn analyzer chặn float/UnityEngine. Chi tiết đầy đủ ở `src/README.md`.

---

## 7. Việc cần chủ dự án quyết trước khi vào Phase 3 (xây dựng)

| # | Vấn đề | Có thể hoãn tới? |
| :-- | :--- | :--- |
| 1 | Due Diligence Sandbox (Giảng viên đề xuất, chưa có quyết định nguồn lực) | Trước M3 |
| 2 | Xác nhận 5 khối nội dung ưu tiên dịch tiếng Anh trước M2 là cam kết cứng | Trước M2 |
| 3 | Hệ số Profit-Sharing λ=0,6/trần 15%; τ_rent=22% cho Mỹ/EU | Chờ playtest thật, không chặn M0-M6 |
| 4 | Thành phố đại diện cho 2 tỉnh Trung Quốc còn lại khi tới lượt (nếu khác Hàng Châu/Thâm Quyến/Côn Minh đã chọn) | M6+ |
| 5 | Ngưỡng tăng trưởng MRR cụ thể để mở Series A/B (SaaS) — hiện là công thức khung, cần hiệu chỉnh bằng playtest | M10 |
| 6 | Hệ số tranh chấp hàng đợi bếp dùng chung (`kitchenCapacityContention`) phải khác nhau theo từng `FnbFormat`, không đồng nhất — Economist đã nêu rõ (Brief #07), Tech Lead/BA cần chốt số cụ thể trước khi code `KitchenQueue` | Trước M0 hoặc đầu M1 (vì ảnh hưởng trực tiếp Simulation Core F&B) |
| 7 | 4 điểm `[GIA DINH]` trong code `src/CapitalPulse.Sim` cần Economist/BA xác nhận lại: số cụ thể `FnbFormatProfile`, tốc độ gốc chế độ tập lái (1x = 1s thực/tick, suy ra từ câu chữ §9 chưa có DEC trực tiếp), chính sách làm tròn từng bước công thức CM, `PeakConcentrationBps` Freeform = 0 | Trước khi viết `LedgerSystem` (lượt code tiếp theo) |

---

## 8. Lộ trình M0–M10 hợp nhất

| Mốc | Nội dung chính |
| :--- | :--- |
| **M0–M1** | Hạ tầng server-authoritative multiplayer-first; i18n 2 locale; `Money` đa tiền tệ + ledger 3 lớp; World Clock 1:6; **lõi dữ liệu tổng quát hóa đa ngành** (`BusinessModel`/`Offering`/`CostComponent`/`CapacityUnit`) có mặt từ dòng code đầu; Simulation Core cho F&B tại TP.HCM/Hà Nội với **5 `FnbFormat`** + `OrderChannel`/`KitchenQueue` dùng chung ngay từ đầu (tránh migrate hồi tố); **không có lựa chọn vay ngân hàng ngày 0** |
| **M2** | Vận hành 1 quán F&B đầy đủ, báo cáo 4 cấp, Post-Mortem; CreditScore tích lũy; vay ngang hàng (ARC-05) mở cho người chơi; cam kết dịch thuật 5 khối tiếng Anh |
| **M3** | Thị trường thứ 2 = **Bắc Kinh**; Contract Engine cơ bản (cùng-shard); mở vay tín chấp (G1) |
| **M4** | Thị trường vốn giữa người chơi; mở vay thế chấp (G2); Đà Nẵng/Hải Phòng/Hàng Châu/Thâm Quyến mở Should |
| **M5** | Sàn mặt bằng & lao động; khách du lịch trả ngoại tệ; báo cáo hợp nhất đa quốc gia |
| **M6** | Cân bằng kinh tế toàn shard theo playtest thật; mở các địa phương VN/TQ còn lại nếu đã hiệu chỉnh xong |
| **M7** | **Retail/Cửa hàng tiện lợi** — mô hình kinh doanh thứ 2, tái dùng ~70% hạ tầng F&B |
| **M8** | **Dịch vụ cá nhân** (salon/spa/gym) — `BookingSystem`/`CapacityScheduler` mới |
| **M9** | **E-commerce** — logistics/vận chuyển mới, không cần không gian 3D vật lý lớn |
| **M10** | **Tech/SaaS** — `SubscriptionBillingSystem`/`FundingRoundSystem` mới, bộ HUD/cảnh báo hoàn toàn riêng |

---

## 9. Khuyến nghị bước tiếp theo

1. **Chủ dự án duyệt Mục 7** (ưu tiên mục 1-2, có mốc thời hạn thật trước M2-M3).
2. **Phase 2 tiếp tục**: hoàn thiện Art Bible & Visual Spec văn bản (palette, typography, asset list, ngân sách polygon) để Designer 3D dựng phần không gian 3D — bộ UI 2D đã có sẵn làm tham chiếu.
3. **Phase 3 — Xây dựng M0 (đã bắt đầu)**: tiếp tục đúng thứ tự module Tech Lead đã đề xuất — `SimulationKernel`/`TimeSystem` → `LedgerSystem` (double-entry, tái dùng `MarginBasedCalculator` có sẵn) → Gateway/SimHost thật (Postgres/TimescaleDB/Redis theo v0.8) → bảng con Offering/CostComponent → Roslyn analyzer. **Ưu tiên tuyệt đối việc tổng quát hóa đa ngành ngay từ M0** (DEC-071) — đã giữ đúng trong code hiện có.
4. Chốt 4 điểm `[GIA DINH]` ở Mục 7#7 trước khi viết `LedgerSystem`, vì công thức CM đã gắn chặt vào bước posting kế toán.
5. Giữ nguyên quy trình bàn giao Tech Lead → Tester → BA (UAT) → Playtester cho mọi module từ đây.
