# CAPITAL PULSE 3D — FUNCTIONAL SPEC & PRODUCT BACKLOG

| | |
| :--- | :--- |
| **Tài liệu** | Functional Spec & Product Backlog (Đặc tả nghiệp vụ & Backlog sản phẩm) |
| **Phiên bản** | **v1.10.8** (2026-11-26, sau QA VS1.6 `src/TEST_REPORT_VS1_6.md`: DEC-181 hạn chót phản hồi sự cố = min(`start+30`, tick đóng cửa), mã `WindowClosed` (BUG-027); DEC-182 đếm ngược theo tick áp dụng, không nới cửa sổ (BUG-028); DEC-183 `LeverChanged`; DEC-184 phân bước T5/`DayReconciliationService`/sự kiện owner; DEC-185 điểm đo T3; DEC-178/179 Economist đã xác nhận (`01` v0.10.6); BUG-025 ghi là mục chờ Economist) · v1.10.7 (chốt INFO-1..3 của `src/TEST_REPORT_VS1_5B.md`: DEC-178 điểm hòa tick đóng cửa ⇒ Player/Auto, DEC-179 cửa sổ `W_10` đóng `[T−600; T]` giây — hai mục **chờ Economist xác nhận** —, DEC-180 sửa chữ sàn `τ_min` (T19(a) khớp T21); BR-053, US-102 AC6 làm rõ; `07` v1.2 thêm T-S1..T-S8, TC-123..125) · v1.10.6 (Brief #09 Phụ lục C — tình huống ngẫu nhiên theo người chơi/thời điểm: US-123..125, BR-064..066, DEC-164..167 ghi nhận, **bảng DEC thật sự không trùng** — Economist `01` §18.11 đổi DEC-123..127 → DEC-168..172, DEC-123 giữ cho Giảng viên —, DEC-173..177, O-13 điểm 1 đóng, O-14..O-20) · v1.10.5 (BUG-016/017/018: luật kết thúc INC-01 theo `01` v0.10.4 §18.10.3 vào BR-053, US-102 AC6–7, US-103 AC4/4b/4c, US-109 AC4; DEC-161..163) · v1.10.4 (Brief #09 Phụ lục B: avatar chủ quán + 3 chế độ camera, US-118..122, BR-060..063, DEC-151..156, O-12) · v1.10.3 (điền ô chờ Economist/Giảng viên, DoR VS1, Test Plan khung `07_test_plan_vs1.md`) · v1.10.2 (vòng đối chiếu Brief #09: mã sự cố canonical INC-01..09, tên lát cắt VS/VS1.x/U, BR-051 theo lát cắt, DEC-143..150 — xem "Bản vá v1.10.2" và `06_doi_chieu_pho_song_dong.md`) · v1.10 — Scope Change Brief #09 ("Phố sống động"): thêm Epic E-37 (US-099..112), BR-047..057, 8 thực thể §7.6, danh mục 8 sự cố khung, lát cắt dọc VS1..VS5 (Mục 11), `DEC-103..109`; không đổi nội dung v1.9 trở về trước. *(v1.9 — Brief #08: `DEC-098..102`, platform Web trước, Three.js qua CDN, Gateway HTTP REST.)* |
| **Chủ sở hữu** | Senior Business Analyst / Product Owner (`game-ba`) — Mục `0-duodecim`/Decision Log `DEC-098..102` do Tech Lead tự ghi theo Brief #08 Mục 4.3, phối hợp BA sau |
| **Ngày** | 2026-11-20 |
| **Trạng thái** | Final Vòng 1G — áp dụng vào backlog chính |
| **Tài liệu nguồn** | `kich_ban_game.md` (Game Vision Document — chỉ đọc); `docs/00_dieu_le_doi_ngu.md`; `docs/phase1/00a_brief_the_gioi_online.md`; `docs/phase1/00b_brief_da_tien_te.md`; `docs/phase1/00c_brief_ngon_ngu.md`; `docs/phase1/00e_brief_dia_ly_thuc.md`; `docs/phase1/00f_brief_da_mo_hinh_kinh_doanh.md`; `docs/phase1/00g_brief_da_dang_fnb_va_giao_hang.md`; đối chiếu thuật ngữ với `docs/phase1/01_economic_model_spec.md` (v0.2/v0.6), `docs/phase1/02_learning_design_spec.md` (v0.2), `docs/phase1/04_technical_architecture_spec.md` (v0.2) |
| **Người đọc đích** | Tech Lead (triển khai), Tester (viết test case), Giảng viên & Chuyên gia Kinh tế (đối chiếu), Playtester (ngữ cảnh) |

---

## 0. CHANGELOG v1.1 (Vòng 3 — Phần A)

1. Thêm `BR-028..034` (từ Phụ lục B của `05_cross_review_ba.md`) vào Mục 5 — Quy tắc nghiệp vụ.
2. Thêm `BR-035` (giới hạn ContractEngine M-37: góp vốn/cho vay ngang hàng xuyên người chơi chỉ trong **cùng shard** tới M4 — theo REQ-TL-01 của Tech Lead), áp dụng vào AC của US-029, US-035, US-038, US-039.
3. Sửa AC theo đúng bản viết sẵn ở Phụ lục A của Vòng 2: US-011 AC2 (AR có aging/overdue thật), US-012..015 (hiển thị AR/AP theo `PayablesRM`/`ReceivablesRM` có aging), US-020/US-021 (nguồn dữ liệu `Payable[].Overdue` thật từ M-15), US-033/US-035 (banner `ExpansionFund` + định tuyến dòng tiền trong 180 ngày khóa), US-041 (3 bước: đăng ký ý định → đấu giá công khai → khớp giá thắng), US-067 AC1/AC2 (trần Profit-Sharing 15%, công thức giảm xác suất rời việc tối đa 50%).
4. Thêm Decision Log `DEC-040..048` (Vòng 2) và `DEC-049` (quyết định chủ dự án về 3 cơ chế nhượng quyền) vào Mục 13.
5. `REQ-ECO-06` (CostBehavior 3 account FX) chuyển trạng thái từ "chờ xác nhận" sang **đã xác nhận** — Chuyên gia Kinh tế xác nhận `NotApplicable` ở `01_economic_model_spec.md` v0.4.
6. Thêm US-071 (Epic E-28, chế độ tập lái offline, DEC-012/M-28 SaveLoadSystem) — lỗ hổng do Tech Lead phát hiện ở Cross-Review Vòng 2.
7. **Nhượng quyền thương hiệu — quyết định mới của chủ dự án**: thêm Epic **E-34 Nhượng quyền thương hiệu** với 3 Feature con (F-3401 Fee-only, F-3402 Equity, F-3403 One-time Buyout) và 9 user story mới US-072..080.
8. Cập nhật `BR-006`: quy tắc khóa 180 ngày (`ExpansionFund`/BR-028) **chỉ áp dụng cho Equity Franchise** (Cơ chế 2) — Fee-only (Cơ chế 1) và One-time Buyout (Cơ chế 3) không bị khóa vì không tạo sở hữu/mở rộng vốn thật của bên nhượng quyền.
9. Cập nhật Data Dictionary: `FranchiseAgreement` thêm `FranchiseType`, `BrandFeeAmount`, `EquityPercent`, `RoyaltyRate`, `SetupFeeAmount`.
10. Cập nhật Mục 3 (Danh mục Epic → Feature) và Mục 2.4 (Scope Map) để phản ánh Epic E-34.
11. Tổng số user story sau Vòng 3 Phần A: **80** (US-001..080). Tổng số BR: **35** (BR-001..035). Decision Log: DEC-010..035 (Vòng 1) + DEC-040..049 (Vòng 2/3).

## 0-bis. CHANGELOG v1.2 (Vòng 3 — Phần B, Brief #04)

1. **Viết lại hoàn toàn** US-003 (Chọn cấu trúc vốn khởi đầu, Epic E-02): bỏ hẳn lựa chọn "vay Bank Debt ngày 0" (DEC-051); chỉ còn 2 lựa chọn ở G0 — Bootstrap hoặc Gọi vốn Cổ phần; thêm AC mô tả 2 ô "Vay tín chấp"/"Vay thế chấp" ở trạng thái khóa kèm tooltip điều kiện mở khóa.
2. Thêm 3 user story mới US-081..083 (Epic E-02 bổ sung): mở khóa vay tín chấp G1 theo `CreditScore` (US-081), mở khóa vay thế chấp G2 theo `Collateral`/tài sản sở hữu (US-082), hạn mức/lãi suất vay theo công thức `min(f(CreditScore), LTV×giá trị tài sản)` và tín chấp > thế chấp (US-083).
3. Thêm `BR-036..040`: trần vốn khởi điểm 1 tỷ VNĐ (BR-036), cấm vay ngân hàng ngày 0 — chỉ Bootstrap/Equity (BR-037), điều kiện mở khóa G1 (BR-038), điều kiện mở khóa G2 (BR-039), công thức hạn mức/lãi suất vay tín chấp vs thế chấp (BR-040).
4. Cập nhật vai trò **ARC-05** (chủ nợ P2P): đẩy mốc mở cho người chơi từ M4 lên **M2** — vì đây là lối thoát vốn hợp lệ duy nhất ở G0 ngoài Equity Crowdfunding (DEC-052/Mục 2.3 Brief #04); cập nhật Mục 2.1 Scope Map và Mục 11 Lộ trình M0–M6.
5. Thêm `DEC-050..060` vào Decision Log (Mục 13).
6. Thêm Mục 0-ter — Bảng quy đổi thời gian game ↔ thực (DEC-056/057) và rà soát thêm chú thích quy đổi tại các mốc thời gian quan trọng: BR-004 (ân hạn 7 ngày mất thanh khoản), US-006/BR-002 (DPO), US-011 (DSO=12 ngày), US-020/021, US-027/US-031 (7 ngày đàm phán/thông báo chấm dứt), US-041/043 (30 ngày thông báo gia hạn, cửa sổ 7 ngày đăng ký ý định, 24h khớp giá), BR-006/US-033 (mốc 180 ngày Sinh tồn Tối thiểu).
7. Tổng số user story sau v1.2: **83** (US-001..083). Tổng số BR: **40** (BR-001..040). Decision Log: DEC-010..035, DEC-040..060.

## 0-ter. BẢNG QUY ĐỔI THỜI GIAN GAME ↔ THỰC (DEC-056/057, Brief #04)

> World Clock shard online: **1 ngày thực = 6 ngày game** ⇔ **1 ngày game = 4 giờ thực = 240 phút thực**. Tick: 1440 tick/ngày game, 1 tick = 10 giây thực (6 tick game/phút thực). **Không áp dụng cho chế độ tập lái** (US-071) — chế độ này giữ tốc độ tùy chỉnh riêng (Tạm dừng/1x/4x) theo DEC-058, không đồng bộ world clock shard.

| Đơn vị game | Quy đổi ra thời gian thực (shard online) |
| :--- | :--- |
| 1 ngày game | 4 giờ thực |
| 7 ngày game (ân hạn mất thanh khoản BR-004, cửa sổ đăng ký ý định gia hạn BR-030, thông báo chấm dứt US-031) | 28 giờ thực (≈ 1,17 ngày thực) |
| 12 ngày game (DSO App mẫu, US-011) | 48 giờ thực (2 ngày thực) |
| 24 giờ game (cửa sổ khớp giá thắng đấu giá, US-041 AC3) | 4 giờ thực |
| 30 ngày game (thông báo T-30 hết hạn thuê, US-041 AC1) | 120 giờ thực (5 ngày thực) |
| 90 ngày game (≈3 tháng game, ngưỡng G1 sơ bộ) | 360 giờ thực (15 ngày thực) |
| 180 ngày game (Giai đoạn Sinh tồn Tối thiểu, BR-006) | 720 giờ thực (30 ngày thực) |
| 360 ngày game (1 năm game) | 60 ngày thực |

---

## 0-quad. CHANGELOG v1.3 (Vòng 1E — Brief #05, neo vào địa lý thật)

1. **Thay thế siêu quyết định DEC-024** (Việt Nam + Nhật Bản Must): Scope Map §2.2 nay là **Việt Nam + Trung Quốc** cho MVP; Nhật Bản/Hàn Quốc/Mỹ/Eurozone chuyển trạng thái **"tạm hoãn vô thời hạn"** (không phải Won't vĩnh viễn, kiến trúc đa tiền tệ 6 loại giữ nguyên — DEC-062).
2. Viết lại Scope Map §2.2 theo đúng thứ tự Must/Should/Won't của **17 địa phương** (11 VN + 6 CN) từ Mục 5 Brief #05: TP.HCM + Hà Nội Must M0–M2; 1 thành phố Trung Quốc Must M3; Đà Nẵng/Hải Phòng/1 thành phố đại diện tỉnh CN Should M4–M5; 7 địa phương VN còn lại + 2 tỉnh CN còn lại Should/Won't M6+.
3. Thêm thực thể `Region` (3 tầng: Quốc gia → Tỉnh/Thành → Quận/Huyện) vào Data Dictionary §7.3, **thay cho** thực thể `Country` đơn tầng cũ của Brief #02 (giữ `Country` như alias/view tối thiểu ở tầng gốc để không phá vỡ tham chiếu `TaxRegime`/`Currency` đã có).
4. Viết lại AC của **US-001** (khảo sát lưu lượng thực địa): bản đồ hiển thị phải dùng tên quận/huyện/tuyến phố thật của địa phương đã chọn (nguồn từ `Region` entity), không hard-code chuỗi địa danh trong UI; cấm mọi tên khu phố hư cấu kiểu "CBD/Đại học/Dân cư/Công nghiệp" làm đơn vị không gian độc lập — các nhãn này nay là thuộc tính phân loại chồng lên quận/huyện thật (xem BR-041).
5. Thêm `BR-041` (Nhóm 5.7 — Địa lý thực): một quận/huyện thật có thể mang **nhiều nhãn khu kinh tế theo tỷ trọng** (ví dụ Quận 1 TP.HCM: 80% CBD, 20% Du lịch), không còn ràng buộc 1 khu = 1 nhãn duy nhất như kịch bản gốc.
6. **Quyết định DEC-066** cho Mục 6 #1 của Brief #05: dùng ranh giới hành chính Việt Nam **sau sáp nhập 2025** cho toàn bộ 11 địa phương — **chủ dự án đã xác nhận, đây là quyết định CUỐI CÙNG** (không còn tạm).
7. Thêm `DEC-061..066` vào Decision Log (Mục 13): DEC-061 (hủy mô hình khu phố hư cấu làm đơn vị không gian duy nhất), DEC-062 (thay DEC-024, VN+CN Must, 4 nước còn lại tạm hoãn), DEC-063 (17 địa phương là danh sách đích, không phải toàn bộ MVP đầu), DEC-064 (bắt buộc phân biệt dữ liệu official/reference, không bịa số), DEC-065 (bản đồ khảo sát thực địa dùng địa danh thật), DEC-066 (ranh giới sau sáp nhập 2025 — **đã chốt, chủ dự án xác nhận**).
8. **Chốt 3 thành phố đại diện cho tỉnh Trung Quốc** (chủ dự án xác nhận, điều phối viên nghiên cứu): Chiết Giang → **Hàng Châu**; Quảng Đông → **Thâm Quyến** (chọn vì GDP đầu người cao hơn Quảng Châu, đại diện đúng "thành phố phát triển nhất" dù không phải thủ phủ hành chính); Vân Nam → **Côn Minh**. Thêm `DEC-067`.
8. Cập nhật Mục 11 Lộ trình M0–M6: thứ tự mở địa phương theo đúng Mục 5 Brief #05 — TP.HCM + Hà Nội ở M0–M2, **Bắc Kinh** (đã chốt — xem ghi chú đồng bộ dưới) ở M3, Đà Nẵng/Hải Phòng/1 thành phố đại diện tỉnh CN ở M4–M5, các địa phương còn lại Should/Won't từ M6.
13. **Đồng bộ Vòng 1E (sau khi 3 agent hoàn thành song song):** Chuyên gia Kinh tế đã chốt **Bắc Kinh** (không phải Thượng Hải) làm thành phố Trung Quốc Must-have ở `01_economic_model_spec.md` v0.6 Mục 15 — lý do: dữ liệu Brief #05 dùng Bắc Kinh làm mốc so sánh cho Trùng Khánh/Côn Minh, có dải giá thuê cụ thể để suy ra giá F&B, và cặp GDP đầu người 2024 + lương 2023 nhất quán hơn Thượng Hải. Mọi tham chiếu "Bắc Kinh hoặc Thượng Hải — chờ chốt" trong tài liệu này được xác nhận là **Bắc Kinh**.
9. Cập nhật §2.4 (nhóm năng lực sản phẩm): dòng "Pre-launch" ghi rõ Bước 1 (khảo sát mặt bằng) nay bắt buộc dùng dữ liệu `Region` thật, không còn khu phố hư cấu.
10. Giữ nguyên toàn bộ Epic/Feature/US/BR không liên quan tới địa lý (E-01..E-34, US-001..083 khác US-001, BR-001..040) — v1.3 chỉ bổ sung, không xóa nội dung Vòng 1–3/Brief #04.
11. Đánh dấu rõ: toàn bộ số liệu dân số/mật độ/chi phí sinh hoạt ở Mục 3 Brief #05 là **baseline chưa thẩm định** (REQ-ECO-07 mới, gửi Chuyên gia Kinh tế — xem Mục 14.1) — BA không tự khóa số, chỉ khóa **cấu trúc dữ liệu** (`Region`) và **thứ tự xây dựng** (Scope Map).
12. Tổng số dòng sau v1.3: User story không đổi (**83**, US-001 chỉ sửa AC); BR: **41** (BR-001..041, thêm BR-041); Decision Log: DEC-010..035, DEC-040..066; Data Dictionary: **42 thực thể** (+1 `Region`).

---

## 0-quin. CHANGELOG v1.4 (Vòng 1F — Brief #06, đa mô hình kinh doanh)

> Nguồn: `docs/phase1/00f_brief_da_mo_hinh_kinh_doanh.md` — thay đổi cấu trúc **cực cao**: tổng quát hóa lõi mô phỏng từ "game F&B" thành "nền tảng mô phỏng khởi nghiệp đa ngành" (5 `BusinessModel`), nhưng **không rút ngắn phạm vi F&B M0-M6 đã có**.

1. **Thêm Epic mới E-00 "Chọn Mô hình Kinh doanh"** (Mục 3, Mục 4.0) — bước **đầu tiên tuyệt đối** của Pre-Launch Setup, trước cả Bước 1 khảo sát mặt bằng (US-001) của Epic E-01. Thêm **US-084**: người chơi chọn 1 trong 5 `BusinessModel` (F&B/Retail/Dịch vụ cá nhân/E-commerce/SaaS) khi thành lập công ty; AC nêu rõ chỉ F&B khả dụng để chơi thật ở MVP hiện tại (M0-M6), 4 ngành còn lại hiển thị trạng thái "Sắp ra mắt" kèm mốc cụ thể M7-M10 — không ẩn hoàn toàn, để không tạo kỳ vọng sai (DEC-070/073).
2. **Tổng quát hóa Data Dictionary theo DEC-071** (Mục 7.4 mới): thêm `BusinessModel`, `Offering` (tổng quát hóa `MenuItem`), `CostComponent` (tổng quát hóa `Ingredient`), `CapacityUnit` (tổng quát hóa bàn ăn/ghế). `MenuItem`/`Recipe`/`Ingredient` hiện có **KHÔNG bị xóa** — trở thành specialization/view của 3 thực thể tổng quát này khi `BusinessModel=F&B`, không phá vỡ 83 user story F&B đã có (ghi chú bổ sung ở Mục 7.2).
3. **Cập nhật Scope Map/lộ trình** (Mục 11): thêm mốc **M7 (Retail)**, **M8 (Dịch vụ cá nhân)**, **M9 (E-commerce)**, **M10 (SaaS)** nối sau M6 — mốc MỚI, không chen vào giữa M0-M6, không rút ngắn phạm vi F&B hiện tại (DEC-073/074).
4. **Thêm Epic mới E-35 "Retail/Tiện lợi"** (Mục 3, Mục 4.25) với **9 user story sơ bộ US-085..093**: chọn ngành Retail, nhập danh mục SKU lớn (khác quy trình nhập 1 công thức của F&B), bán hàng không qua chế biến, DIO cảnh báo tồn kho quá nhiều SKU, hao hụt/mất hàng (shrinkage) thay hao hụt bếp — đủ để Tech Lead bắt đầu thiết kế tổng quát hóa ngay (DEC-074).
5. Thêm `BR-042` (Mục 5.8): `BusinessModel` không đổi được sau khi thành lập công ty (giống nguyên tắc tiền tệ chức năng bất biến ở DEC-023/US-053 — tránh exploit đổi ngành giữa kỳ). Thêm `BR-043`: điều kiện mở công ty thứ 2 ở ngành khác — phải vượt mốc 180 ngày của công ty đầu (DEC-075), giữ đúng tinh thần BR-006.
6. Thêm `DEC-070..075` vào Decision Log (Mục 13).
7. **Cập nhật phần đầu tài liệu**: sửa Mục 1.1 (Tóm tắt một câu) và Mục 2.4 (nhóm năng lực sản phẩm, dòng Pre-launch) — từ ngầm định "chỉ có F&B" sang phát biểu rõ: **F&B (cà phê/đồ uống + bánh nhẹ) là mô hình Must-have duy nhất của MVP M0-M6; kiến trúc tổng quát cho 4 ngành khác (Retail/Dịch vụ cá nhân/E-commerce/SaaS) có từ M7**, theo đúng DEC-071/073.
8. Giữ nguyên toàn bộ Epic/Feature/US/BR không liên quan tới đa mô hình kinh doanh (E-01..E-34, US-001..083, BR-001..041) — v1.4 chỉ bổ sung, không xóa nội dung Vòng 1–3/Brief #04/#05.
9. Tổng số dòng sau v1.4: User story **93** (US-001..093, thêm US-084 Epic E-00 + US-085..093 Epic E-35); BR: **43** (BR-001..043, thêm BR-042/043); Decision Log: DEC-010..035, DEC-040..075; Data Dictionary: **46 thực thể** (+4: `BusinessModel`, `Offering`, `CostComponent`, `CapacityUnit`); Epic: **36** (E-00..E-35, thêm E-00 và E-35).

---

## 0-sex. CHANGELOG v1.5 (Vòng 1G — Brief #07, đa dạng định dạng F&B & kênh phục vụ linh hoạt)

> Nguồn: `docs/phase1/00g_brief_da_dang_fnb_va_giao_hang.md` — tổng quát hóa **bên trong** `BusinessModel=F&B` (không phải `BusinessModel` mới, không đụng tới Epic E-00) theo 2 trục độc lập: Trục A — định dạng cố định của công ty (`FnbFormat`, chọn 1 lần lúc thành lập), Trục B — kênh phục vụ biến đổi theo từng đơn (`OrderChannel`, điều chỉnh liên tục, không khóa cứng).

1. **Thêm Epic mới E-36 "Định dạng F&B & Kênh phục vụ"** (Mục 3, Mục 4.26) với **5 user story mới US-094..098**: chọn `FnbFormat` lúc thành lập công ty F&B ngay sau khi chọn `BusinessModel=F&B` ở US-084 (US-094, bất biến — nối tiếp chuỗi bước của E-00, không thay thế E-00); bật/tắt nhận đơn qua 1 hoặc nhiều `DeliveryPlatformProfile` (US-095); cấu hình chính sách ai chịu phí ship — quán/khách/chia đôi (US-096); xem báo cáo CM tách theo kênh Dine-in/Takeaway/Delivery (US-097); cảnh báo khi tỷ trọng giao hàng của Quán lẩu vượt ngưỡng rủi ro (US-098).
2. **Thêm entity mới vào Data Dictionary** (Mục 7.5 mới): `FnbFormat` (enum HotPot/Beverage/StreetSnack/RiceMeal/OfficePho/Freeform — thuộc tính của `Company` khi `businessModelId=F&B`, gán 1 lần, bất biến, DEC-080/081), `OrderChannel` (enum DineIn/Takeaway/Delivery — thuộc tính của từng `Order`, thay cho chuỗi tự do `channel(dine-in/takeaway/app/direct)` cũ ở §7.2, DEC-083), `DeliveryPlatformProfile` (nền tảng giao hàng mock — tên hư cấu, % hoa hồng, SLA giao hàng, DEC-086). Cập nhật ghi chú tại dòng `Order` ở §7.2 để phản chiếu `OrderChannel` thay chuỗi tự do (không xóa dòng cũ, chỉ bổ sung ghi chú tương thích).
3. **Thêm `BR-044`** (Mục 5.9 mới): hàng đợi bếp dùng chung (shared kitchen capacity contention) giữa đơn Dine-in và đơn Delivery — đơn giao hàng không có "line sản xuất riêng" trừ khi mua nâng cấp "Khu bếp giao hàng riêng" (ghi rõ đây là tính năng **hoãn**, chỉ placeholder milestone sau M6, DEC-085).
4. Thêm `DEC-080..087` vào Decision Log (Mục 13) — tóm tắt đúng nội dung đã chốt ở Brief #07 Mục 3.
5. Cập nhật Mục 2.4 (nhóm năng lực sản phẩm) và Mục 3 (Danh mục Epic → Feature) để thêm dòng/Epic E-36, có liên kết rõ tới E-00 (Chọn Mô hình Kinh doanh) — nhấn mạnh `FnbFormat` là lựa chọn **phụ, bên trong** F&B, không phải một `BusinessModel` mới, không mở rộng danh sách 5 `BusinessModel` đã chốt ở DEC-070.
6. Bổ sung AC6 vào **US-084** (Epic E-00) để nối rõ bước kế tiếp khi người chơi chọn F&B: dẫn sang US-094 (chọn `FnbFormat`) trước khi vào US-001 (khảo sát mặt bằng) — không viết lại AC1..AC5 đã hoàn thiện.
7. Giữ nguyên toàn bộ Epic/Feature/US/BR không liên quan tới đa dạng F&B/kênh phục vụ (E-00..E-35, US-001..093, BR-001..043) — v1.5 chỉ bổ sung, không xóa nội dung Vòng 1–3/Brief #04/#05/#06.
8. Tổng số dòng sau v1.5: User story **98** (US-001..098, thêm US-094..098 Epic E-36); BR: **44** (BR-001..044, thêm BR-044); Decision Log: DEC-010..035, DEC-040..087; Data Dictionary: **49 thực thể** (+3: `FnbFormat`, `OrderChannel`, `DeliveryPlatformProfile`); Epic: **37** (E-00..E-36, thêm E-36).

---

## 0-sept. CHANGELOG v1.6 (UAT M0 Ledger Persistence — nghiệm thu gói "LedgerSystem persist thật xuống Postgres qua `ILedgerStore`/`PostgresLedgerStore`")

> Nguồn: `src/TEST_REPORT_M0_LEDGER_PERSISTENCE.md` (Tester, kết luận Conditional Pass 131/131 test), `src/README.md` mục "MỚI LƯỢT NÀY — đóng vòng Clean Architecture", `src/CapitalPulse.Sim/Application/Ledger/LedgerSystem.cs`, `src/CapitalPulse.Sim/Application/Ledger/ILedgerStore.cs`. Điều kiện duy nhất Tester đặt ra để chuyển "Conditional Pass" thành "Pass" hoàn toàn là BA/Tech Lead xác nhận chính thức (DEC số) rằng thiết kế ủy thác idempotency cho tầng Infrastructure là quyết định kiến trúc đã chốt — mục này thực hiện đúng yêu cầu đó.

1. **Thêm `DEC-095` vào Decision Log (Mục 13)**: chốt chính thức "idempotency là hợp đồng bắt buộc (mandatory contract) của `ILedgerStore` implementation, không phải invariant tự thân của `LedgerSystem`/Domain/Application", kèm điều kiện bắt buộc đi cùng (xem nội dung DEC-095 trong bảng Mục 13) — BA đã tự đánh giá hợp lý về kiến trúc (pattern Application định nghĩa ý nghĩa nghiệp vụ "trùng đơn" qua `IdempotencyKey`, Infrastructure chịu trách nhiệm đảm bảo tính duy nhất vật lý qua `UNIQUE (company_id, day_index, idempotency_key)`), không chỉ đóng dấu theo yêu cầu của Tester.
2. **Thêm `BR-045` vào Mục 5.9**: ràng buộc nghiệp vụ bắt buộc đi kèm DEC-095 — mọi `ILedgerStore` implementation dùng trong môi trường có từ 1 player thật trở lên (production/staging) PHẢI tự enforce uniqueness theo `(companyId, dayIndex, idempotencyKey)` hoặc tương đương; `InMemoryLedgerStore`/mọi fake dùng trong test KHÔNG được dùng cho production/staging.
3. **Kết luận UAT**: PASS có điều kiện theo dõi (không còn Conditional Pass về mặt chất lượng kỹ thuật — 131/131 test, không bug Critical/Blocker mới) — chi tiết đầy đủ tại `src/UAT_M0_LEDGER_PERSISTENCE.md`. Điều kiện theo dõi (không chặn bàn giao gói này, nhưng PHẢI làm ở lượt code kế tiếp trước khi thêm bất kỳ `ILedgerStore` implementation mới nào): Tech Lead bổ sung `<remarks>` cảnh báo bắt buộc enforce uniqueness trực tiếp vào XML doc của `ILedgerStore.AppendAsync` (hiện hợp đồng này chỉ nằm trong XML doc của `LedgerSystem`, dễ bị implementation mới bỏ sót — đúng khuyến nghị của QA §2.1 trong `TEST_REPORT_M0_LEDGER_PERSISTENCE.md`).
4. Không đổi Epic/User Story/BR/DEC/Data Dictionary nào của v1.5 trở về trước — v1.6 chỉ bổ sung quyết định kiến trúc + ràng buộc nghiệp vụ cho hạ tầng Ledger, không phải nội dung gameplay mới.
5. Tổng số dòng sau v1.6: User story không đổi (**98**, US-001..098); BR: **45** (BR-001..045, thêm BR-045); Decision Log: DEC-010..035, DEC-040..087, **DEC-095** (DEC-088..094 thuộc `04_technical_architecture_spec.md`, không trùng lặp ở đây); Data Dictionary không đổi (**49 thực thể**); Epic không đổi (**37**, E-00..E-36).

## 0-oct. CHANGELOG v1.7 (UAT M0 Ledger Outbox — nghiệm thu gói "nối `LedgerSystem` vào tick loop bằng Outbox Pattern", BUG-003 Critical đã fix)

> Nguồn: `src/TEST_REPORT_M0_LEDGER_OUTBOX.md` (Tester, vòng 1 FAIL do BUG-003 Critical, vòng 2 PASS 140/140 test có bằng chứng Postgres thật), `src/README.md` mục "MỚI LƯỢT NÀY — Nối `LedgerSystem` vào tick loop bằng Outbox Pattern", `src/CapitalPulse.Sim/Application/Simulation/SimulationKernel.cs` (`FlushLedgerOutboxAsync`), `src/CapitalPulse.Sim/Domain/Simulation/LedgerOutbox.cs`/`PendingFnbSale.cs`.

1. **Thêm `DEC-096` vào Decision Log (Mục 13)**: chốt chính thức bất biến "1 `PendingFnbSale` chỉ được post vào đúng `LedgerSystem`/company của chính nó; nếu `PendingFnbSale.CompanyId` khác company của `LedgerSystem` instance được truyền vào `FlushLedgerOutboxAsync`, item đó PHẢI bị đưa vào `Failed` với lý do rõ ràng (`LedgerOutboxCompanyMismatchException`); tuyệt đối không được post âm thầm vào company sai" — tham chiếu trực tiếp BUG-003 (Critical, đã fix, QA xác nhận lại độc lập bằng Postgres thật, không chỉ fake store — `TEST_REPORT_M0_LEDGER_OUTBOX.md` §6.3/6.4, 140/140 test). BA xác nhận: đây là một hệ quả BẮT BUỘC của bất biến nền tảng "sổ sách mỗi công ty độc lập, không bao giờ lẫn giữa 2 người chơi" (Brief #01, thế giới online nhiều người chơi) — không phải một business rule mới tùy chọn, mà là việc làm rõ minh bạch một bất biến đã ngầm định từ DEC-091/092 (Ledger & Accounting là Bounded Context độc lập với Company, nhưng biên giới persist — `LedgerEvent.CompanyId` — phải khớp tuyệt đối với company sở hữu giao dịch).
2. **Thêm `BR-046` vào Mục 5.10**: ràng buộc nghiệp vụ cho mọi `ISimSystem` thật sẽ `Enqueue` vào `LedgerOutbox` trong các lượt code tiếp theo (M1+) — mọi `PendingFnbSale`/item outbox tương lai PHẢI mang đúng `CompanyId` của company sinh ra giao dịch đó, và mọi điểm gọi `FlushLedgerOutboxAsync` PHẢI truyền đúng `LedgerSystem` instance tương ứng với company đang được flush (không dùng chung 1 `LedgerSystem` cho nhiều company trong cùng 1 lần gọi) — guard company-mismatch trong `FlushLedgerOutboxAsync` là lớp bảo vệ cuối (defense-in-depth), KHÔNG được dùng để thay thế việc định tuyến đúng ngay từ đầu ở tầng điều phối (SimHost/sharding, chưa code ở M0).
3. **Đánh giá rủi ro còn lại (#2 ngưỡng cảnh báo outbox phình to, #3 chưa có `ISimSystem` thật enqueue)**: BA xác nhận đây là nợ kỹ thuật/thiếu tính năng đã biết, KHÔNG chặn bàn giao gói M0 này — gói này chỉ là hạ tầng Outbox (cơ chế), chưa có use case thật nào dùng nó trong production pipeline, nên "outbox phình to" và "chưa có system thật enqueue" chưa có cách nào biểu hiện thành hậu quả nghiệp vụ ở M0. Cả 2 rủi ro được chuyển thành điều kiện theo dõi bắt buộc ở M1, PHẢI giải quyết trước khi bất kỳ `ISimSystem` thật (ví dụ hệ thống đơn hàng F&B) được nối vào `LedgerOutbox` trong pipeline `AdvanceTick()` thật — xem Mục 2 `src/UAT_M0_LEDGER_OUTBOX.md`.
4. **Kết luận UAT**: **PASS** — chi tiết đầy đủ tại `src/UAT_M0_LEDGER_OUTBOX.md`. Không có điều kiện chặn bàn giao gói này; có 2 điều kiện theo dõi bắt buộc cho M1 (nêu ở mục 3 trên).
5. Không đổi Epic/User Story/BR/DEC/Data Dictionary nào của v1.6 trở về trước — v1.7 chỉ bổ sung quyết định kiến trúc + ràng buộc nghiệp vụ cho hạ tầng Ledger Outbox, không phải nội dung gameplay mới.
6. Tổng số dòng sau v1.7: User story không đổi (**98**, US-001..098); BR: **46** (BR-001..046, thêm BR-046); Decision Log: DEC-010..035, DEC-040..087, DEC-095, **DEC-096**; Data Dictionary không đổi (**49 thực thể**); Epic không đổi (**37**, E-00..E-36).

## 0-undecim. CHANGELOG v1.8 (UAT `KitchenCapacityCalculator` — nghiệm thu gói "thay cảnh báo text DEC-082 cũ bằng cơ chế Kitchen Capacity Contention số liệu thật", BUG-005 Major + BUG-006 Minor)

> Nguồn: `src/TEST_REPORT_KITCHEN_CAPACITY.md` (QA, build/test 159/159 PASS, oracle tay khớp tuyệt đối, phát hiện BUG-005 Major + BUG-006 Minor), `docs/phase1/01_economic_model_spec.md` §17.2 (CM theo `OrderChannel`), §17.6 (`KitchenCapacityContention`, DEC-091), `src/CapitalPulse.Sim/.../KitchenCapacityCalculator.cs`, `src/CapitalPulse.Demo/Program.cs`.

1. **Xác nhận độc lập của BA (đọc lại công thức, không chỉ tin tóm tắt QA):** kịch bản gốc §17.3.3 ("Quán lẩu mất 33,1%/tháng khi tăng %Delivery") và phép kiểm chứng lại ở §17.6.5 dùng ĐÚNG 1 kịch bản — tổng đơn giữ nguyên 4.500 lượt/tháng, chỉ đổi tỷ trọng kênh (2.700 dine-in + 1.800 delivery). Ở kịch bản đó `CapacityDemand = 2.700×1,00 + 1.800×1,00 = 4.500 = CapacityMax` ⇒ `ρ=100%, Ω=0` — **không có tổn thất do tranh chấp công suất bếp ở đúng kịch bản này.** §17.6.5 tự ghi rõ: "$\theta_{lau,delivery}=1,00$ và $U_{base,lau}=100\%$ chính là 2 con số được hiệu chỉnh ngược (calibrate) để tái lập đúng giả định nền... không phải trùng hợp." Vậy toàn bộ con số -33,1%/tháng đến từ **CM/đơn thấp hơn ở kênh Delivery** (công thức §17.2: phí nền tảng $\alpha_{plat}$ 20-27%, bao bì $c_{pack,delivery}$, phí ship $\sigma_{merchant}\times Fee_{ship}$ — CM-mix shift), KHÔNG phải từ Kitchen Capacity Contention. Hai cơ chế chỉ CÙNG kích hoạt khi người chơi làm TỔNG số đơn thật sự TĂNG THÊM vượt `CapacityMax` (không chỉ đổi tỷ trọng kênh) — BA xác nhận cách hiểu của QA ở BUG-005 là ĐÚNG.
2. **Quyết định nghiệp vụ (lựa chọn 2a — KHÔNG sửa số θ):** BA xác nhận `θ_{lau,dinein}=θ_{lau,delivery}=1,00` của Quán lẩu là **đúng ý kinh tế**, không phải lỗi cần Economist sửa — lý do đã có sẵn ở bảng tham số §17.6.2 ("nồi/bếp từ + sơ chế là thiết bị+công sức dùng chung suốt cả bữa, không giảm đi khi mang đi/giao hàng"). BA KHÔNG chọn phương án 2b (yêu cầu Economist đổi số) vì không có căn cứ kinh tế mới nào phủ nhận lý do đã chốt ở DEC-091. Thay vào đó, BA xác nhận: **CM-mix shift (§17.2) và Kitchen Capacity Contention (§17.6/DEC-091) là 2 cơ chế kinh tế ĐỘC LẬP**, mỗi cơ chế dạy đúng 1 bài học riêng, và vấn đề nằm ở **cách demo/UI dẫn dắt người chơi thử nghiệm**, không phải ở công thức. Thêm `DEC-097` (Mục 13) chốt chính thức quyết định này.
3. **Yêu cầu cập nhật hướng dẫn demo `CapitalPulse.Demo`** (gắn với DEC-097, áp dụng cho `src/README.md`/prompt UI của `CapitalPulse.Demo`): không được gộp chung "chỉ tăng %Delivery, giữ nguyên Tổng đơn" thành 1 thao tác rồi mong người chơi thấy CẢ 2 hiệu ứng (CM-mix VÀ Ω/CMLoss tranh chấp bếp) — đây chính là lỗi trình bày gây ra BUG-005. Hướng dẫn demo mới PHẢI tách rõ 2 kịch bản:
   - **Kịch bản A — CM-mix shift:** giữ nguyên Tổng đơn mặc định (ví dụ 20/ngày), chỉ tăng dần %Delivery (20%→40%→60%→80%) — người chơi quan sát `CM ngày` giảm dần dù `Omega` luôn = 0,0% (bài học: "giao hàng không miễn phí — phí nền tảng/bao bì/ship bào mòn CM/đơn, dù bếp không hề quá tải").
   - **Kịch bản B — Kitchen Capacity Contention:** giữ nguyên "Số đơn hôm nay" = dine-in cố định (ví dụ 20), rồi CỘNG THÊM đơn delivery vào TRÊN mức đó (tổng đơn ngày sau tăng vượt `CapacityMax`) — người chơi quan sát `rho`/`Omega` tăng, dòng `[VUOT CONG SUAT BEP]` xuất hiện, CM "khóa cứng" ở đúng mức CM thuần dine-in (bài học: "tăng trưởng mù quáng vượt công suất bếp — nhận thêm đơn không đồng nghĩa phục vụ được thêm đơn").
   - Hai kịch bản A/B PHẢI được trình bày như 2 bài tập/gợi ý TÁCH BIỆT trong README/prompt demo (không phải 1 kịch bản duy nhất "tăng %Delivery" như hiện tại), vì với `θ_dinein=θ_delivery=1,00` của Quán lẩu, kịch bản A không bao giờ tự kích hoạt kịch bản B.
4. **Xác nhận BUG-006 (Minor) là lỗi UX hợp lệ, yêu cầu Tech Lead fix:** `Program.cs` hiện chỉ kiểm tra `kitchenCapacity.Overflow.Bps > 0` trước khi in dòng cảnh báo `[VUOT CONG SUAT BEP]`, không kiểm tra thêm `TotalCmLoss > 0` — gây hiển thị cảnh báo gây hiểu lầm khi `Ω>0` nhưng không kênh nào thực sự mất đơn/mất CM (trường hợp vượt công suất thuần do chính dine-in gây ra, dưới `DineInPriority`). Yêu cầu: thêm điều kiện `kitchenCapacity.TotalCmLoss.MinorUnits > 0` (hoặc tương đương `DeliveryOrdersMissed + TakeawayOrdersMissed > 0`) trước khi in khối cảnh báo — đúng khuyến nghị của QA.
5. **Kết luận UAT:** **PASS có điều kiện** — chi tiết đầy đủ tại `src/UAT_KITCHEN_CAPACITY.md`. Điều kiện bắt buộc trước khi đóng gói hoàn toàn: (a) Tech Lead fix BUG-006 (thêm điều kiện `TotalCmLoss>0`); (b) cập nhật `src/README.md`/hướng dẫn demo theo đúng Kịch bản A/B ở mục 3 trên. Công thức/Money/`θ`/kiến trúc company-isolation của `KitchenCapacityCalculator` đều ĐÚNG, không có bug Critical/Blocker.
6. Thêm `DEC-097` vào Decision Log (Mục 13). Không đổi Epic/User Story/BR/Data Dictionary — v1.8 chỉ xác nhận một ranh giới thiết kế giữa 2 cơ chế kinh tế đã có (§17.2 và §17.6/DEC-091) và sửa cách trình bày demo, không phải nội dung gameplay mới.
7. Tổng số dòng sau v1.8: User story không đổi (**98**, US-001..098); BR không đổi (**46**, BR-001..046); Decision Log: DEC-010..035, DEC-040..087, DEC-095, DEC-096, **DEC-097**; Data Dictionary không đổi (**49 thực thể**); Epic không đổi (**37**, E-00..E-36).

---

## 0-duodecim. CHANGELOG v1.9 (Scope Change Brief #08 — Platform mục tiêu: Web trước, Mobile sau)

> Nguồn: `docs/phase1/00h_brief_platform_web_first.md` (Scope Change Brief #08, đã chốt); `04_technical_architecture_spec.md` §1 (đánh giá lại D-01, bảng so sánh web-3D mới); code thật `src/CapitalPulse.Gateway` (ASP.NET Core Minimal API mới), `src/CapitalPulse.Web` (web client Three.js mới), `src/CapitalPulse.Presentation.Shared` (tách cấu hình công ty demo dùng chung giữa `CapitalPulse.Demo` và `CapitalPulse.Gateway`, tránh trùng lặp).

1. **Thay đổi phạm vi, không phải thay đổi gameplay/kinh tế:** chủ dự án đổi platform mục tiêu từ giả định ngầm "desktop/Unity-native" sang **"Web trước, Mobile sau (có điều kiện traction)"** (DEC-098). Đây là thay đổi lớp Presentation/Gateway — **không đổi** bất kỳ công thức kinh tế, bất kỳ dòng code `CapitalPulse.Sim` nào (DEC-100, xác nhận bằng code thật).
2. Tech Lead đánh giá lại D-01 (`04_technical_architecture_spec.md` §1.2b mới) dưới ràng buộc web-first + "máy phát triển không có Unity Editor cài sẵn" (DEC-099) — chọn **Three.js qua CDN** làm framework 3D cho web client (DEC-102), loại Unity WebGL build ngay ở bước đầu (cần Unity Editor để build, không khả thi trên máy hiện tại), không chọn Babylon.js (Three.js phổ biến hơn tại VN, dễ tuyển dụng hơn).
3. Gateway API giữ ASP.NET Core Minimal API, ưu tiên lại giao thức cho web-first: **HTTP REST** là giao thức chính ở bản tối thiểu này (DEC-101) — xây dựng thật `src/CapitalPulse.Gateway`, expose `GET /companies`, `POST /companies/{id}/days/advance`, `GET /companies/{id}/days/{dayIndex}`, CORS mở cho localhost.
4. **Tái cấu trúc KHÔNG đổi hành vi:** tách `DemoCompanyProfiles`/`CompanyRuntime`/`OrderChannelAllocator`/`DailyChannelReportReader`/`DemoEnvLoader` (trước đây `internal` trong `CapitalPulse.Demo`) sang project mới `CapitalPulse.Presentation.Shared` (public), dùng CHUNG giữa `CapitalPulse.Demo` (console) và `CapitalPulse.Gateway` (API) — tránh 2 bản sao cấu hình công ty demo lệch nhau. Không đổi 1 đơn vị số liệu nào; 11/11 test `CapitalPulse.Demo.Tests` vẫn PASS sau tái cấu trúc.
5. Xây `src/CapitalPulse.Web` (HTML/CSS/JS tĩnh, Three.js qua CDN, không npm/build tooling) — gọi Gateway thật, hiển thị chọn công ty, form nhập đơn/kênh, kết quả CM/Omega/CMLoss thật, và 1 cảnh 3D tối thiểu (khối "quầy bếp" đổi màu theo Omega + khối "đơn hàng" theo kênh).
6. Thêm `DEC-098..102` vào Decision Log (Mục 13). Không đổi Epic/User Story/BR/Data Dictionary — v1.9 là thay đổi kiến trúc Presentation/Gateway, không phải nội dung gameplay/kinh tế mới.
7. Tổng số dòng sau v1.9: User story không đổi (**98**, US-001..098); BR không đổi (**46**, BR-001..046); Decision Log: DEC-010..035, DEC-040..087, DEC-095..097, **DEC-098..102**; Data Dictionary không đổi (**49 thực thể**); Epic không đổi (**37**, E-00..E-36).

---

## 0-terdecim. CHANGELOG v1.10 (Scope Change Brief #09 — "Phố sống động": nhìn thấy khách, đơn, thanh toán, sự cố và cả dãy phố)

> Nguồn: `docs/phase1/00i_brief_pho_song_dong.md` (Brief #09, đã chốt hướng), `docs/00_dieu_le_doi_ngu.md` Mục 6-7, `04_technical_architecture_spec.md` §18.3/M-08/M-09/M-10/M-35 (hiện trạng, chưa có §20 của Brief #09 tại thời điểm viết). **Đồng bộ cuối lượt:** đã đọc lại `02_learning_design_spec.md` v0.8 §30 (Giảng viên — có danh mục INC-L01..L08, bậc mở khóa U0–U5, KN-47..53/LO-85..92) và changelog `01_economic_model_spec.md` (Economist — **mới có changelog C-51..C-55 + DEC-110..114 cho §18.1..18.5, phần thân §18 chưa viết**). Vì vậy: LO/KN lấy từ §30 của Giảng viên; mọi số định lượng vẫn `[GIA DINH]`; BA đồng bộ lại khi §18 hoàn tất (**đã xong ở v1.10.3**, `01` v0.10.2 §18.8). **Đổi tên để tránh nhầm:** lát cắt phát triển của BA gọi là **VS1..VS5** (Vertical Slice), còn **U0..U5 là bậc mở khóa sự cố của Giảng viên** (§30.7; v1.10.2 đổi chữ S→U để hết nhầm với bước kỹ thuật của Tech Lead — xem `06_doi_chieu_pho_song_dong.md` §3).

1. **Thay đổi phạm vi trải nghiệm cốt lõi (DEC-103..109):** từ "nhập số rồi xem bảng" sang "quan sát một nền kinh tế đang sống" — nhu cầu sinh ra từ mô phỏng từng khách (`CustomerAgent`), người chơi điều khiển đòn bẩy rồi QUAN SÁT hệ quả trong cảnh phố. Bản demo gõ số đơn/ngày (`CapitalPulse.Demo`, DEC-097) trở thành **bản thay thế tạm**, không bị xóa cho tới khi lát cắt VS3 đối chiếu xong (Mục 11).
2. Thêm **Epic E-37 "Phố sống động / Living Street"** (Mục 4.27): 14 user story **US-099..112**, gắn MoSCoW theo DEC-109 và theo lát cắt dọc VS1..VS5.
3. Thêm **Mục 5.11: BR-047..057** (11 quy tắc): sự kiện là nguồn số liệu cấp-khách, hình ảnh không phải nguồn sự thật (BR-047); đối chiếu ngày ↔ sự kiện (BR-048); mọi sự cố có hệ quả qua Ledger/KPI + Giảng viên duyệt (BR-049); Ledger độc lập Company trong cảnh chung (BR-050, bảo toàn DEC-092/BR-046); giới hạn khách hiển thị/mô phỏng (BR-051); khôi phục sau mất kết nối bằng snapshot + delta (BR-052); thời hạn phản ứng + mặc định (BR-053); replay chỉ đọc, xác định (BR-054); lệnh đòn bẩy từ cảnh dùng chung pipeline, khóa giá tại `OrderPlaced` (BR-055); toàn vẹn đơn/khách không kẹt trạng thái (BR-056); dữ liệu phố bám `Region` thật (BR-057).
4. Thêm **Data Dictionary §7.6: 8 thực thể** — `Street`, `Lot`, `Storefront`, `PedestrianFlow`, `CustomerAgent`, `CustomerJourneyEvent`, `IncidentType`, `Incident`. Liên kết: `Street→Region(District)` (Brief #05, BR-041), `CustomerJourneyEvent→Order/OrderChannel`, `JournalEntry.sourceIntent` ← `incidentId`/`orderId`; `Incident` là specialization của `Event`/`Decision` §7.2 (không tạo bảng quyết định song song); **không tạo bất kỳ trường tiền/Ledger nào trong `Street`/`Storefront`** nên không phá DEC-092 (Ledger độc lập Company). Ghi chú nối vào `Order` §7.2.
5. Thêm **danh mục 8 sự cố khung INC-01..08** (Mục 4.27.3): điều kiện định tính, đòn bẩy phản ứng, hệ quả Ledger/KPI; số ngưỡng theo `01` §18.4/§18.8 (v1.10.3); KN/LO theo đề xuất Giảng viên §30.4 (có bảng ánh xạ INC ↔ INC-L). **BA phán quyết (trọng tài) theo đề xuất sư phạm của Giảng viên:** (a) "Bếp quá tải" **không** là sự cố riêng — gộp vào INC-01 như *nguyên nhân* (`bottleneckStation`), vẫn gọi tên bằng Thẻ Phân bổ Bếp (DEC-097 giữ nguyên); (b) "Khách phàn nàn" chung chung → thay bằng **INC-07 Chuỗi phản hồi uy tín** (hệ quả có độ trễ); (c) "Shipper đến nhận đơn" là sự kiện nền, chỉ **shipper phải chờ** mới là sự cố (INC-06); (d) hoạt cảnh ngẫu nhiên trang trí bị loại khỏi danh mục sự cố.
6. Thêm **lát cắt dọc VS1..VS5** vào Mục 11 (sau M10): VS1 = "1 quán, ~10 khách, 1 sự cố (INC-01 Hàng dài & bỏ về — đúng bậc U1 của Giảng viên), 1 mức camera".
7. Thêm `DEC-103..109` vào Decision Log (Mục 13), chép nội dung theo Brief #09 Mục 3 kèm quyết định cụ thể hóa của BA.
8. Không đổi bất kỳ công thức kinh tế, số nền Kịch bản 1-4, hay US-001..098/BR-001..046/DEC-010..102 nào.
9. Tổng số dòng sau v1.10: User story **112** (US-001..112); BR **57** (BR-001..057); Decision Log: DEC-010..035, DEC-040..087, DEC-095..102, **DEC-103..109** (+ dòng ghi nhận DEC-110..114 của Economist, chưa chép nội dung); Data Dictionary **57 thực thể** (49 + 8 mới); Epic **38** (E-00..E-37).

---

### Bản vá v1.10.1 (Phụ lục A Brief #09 — thời gian thể hiện theo buổi, DEC-115..119)

Thêm US-113..117 (đồng hồ/buổi/giờ mở cửa kế tiếp; cảnh đổi mượt; nhu cầu theo buổi; mở/đóng/nửa đêm/chuyển ngày; tạm dừng-tăng tốc), BR-058 (giờ Sim Core là nguồn duy nhất), BR-059 (ranh giới buổi/nửa đêm), DEC-115..119. Phân lát cắt: US-113, 114, 117 và nhu cầu theo buổi mức hồ sơ cố định ở **VS1**; mở/đóng cửa + qua nửa đêm ở **VS2**; bảng `FnbFormat` × buổi và ca theo giờ đầy đủ ở **VS3**. **Tổng sau bản vá:** US **117** (US-001..117), BR **59** (BR-001..059), DEC-103..109 + DEC-115..119 (+ ghi nhận 110..114 của Economist), thực thể/Epic không đổi (57/38). Số liệu theo buổi chờ Economist (`h(hour)` §18, ranh giới buổi, `T_grace`).

### Bản vá v1.10.2 (vòng đối chiếu `06_doi_chieu_pho_song_dong.md` — BA trọng tài, DEC-143..150)

(1) **Decision Log:** ghi nhận DEC-120..122 (Economist §18.7) và DEC-130..142 (Tech Lead §20, đổi từ 120–132); thêm DEC-143..150; sửa ghi chú "số tiếp theo trống". (2) **Danh mục sự cố canonical INC-01..09** đánh số theo thứ tự mở khóa — Mục 4.27.3 dựng lại; mã cũ của BA đổi: INC-03→**07** (uy tín), INC-05→**03** (thanh toán lỗi), INC-06→**05** (nhân viên nghỉ), INC-07→**06** (shipper); thêm INC-09 (hỏng thiết bị, `enabled=false`); US-102/103/105/116, §7.6, Mục 11 cập nhật; các mã INC trong changelog v1.10 ở trên được đọc theo **mã mới**. (3) **Tên lát cắt:** VS1..VS5 giữ; bước kỹ thuật `VS1.1..VS4.1` (Mục 11); bậc mở khóa `S0..S5` → `U0..U5`. (4) **BR-051 viết lại** (tách mục tiêu nội dung/trần Sim/trần vẽ theo lát cắt); BR-052 và US-111 AC2 `N` = 30 tick; US-112 AC1/AC4 theo BR-051 và cơ chế preset của Designer. (5) **Sửa nội dung:** VS1 dùng `Beverage` + giờ cao điểm thật (không "đỉnh trưa"); US-102 AC1 thẻ sự cố "pull"; US-113 AC4 làm rõ Tối qua nửa đêm. (6) Chưa đổi: các ô chờ Economist/Giảng viên của story VS1 (việc B-1 — **đã điền ở v1.10.3**). **Tổng:** US 117, BR 59, DEC-103..150 (không liên tục: 123–129 dự phòng), thực thể 57, Epic 38.

### Bản vá v1.10.3 (việc B-1, B-2, B-6, B-7 của `06` §6.5 — điền ô chờ, DoR, Test Plan khung VS1)

(1) **Điền 40 ô chờ** (`[CHỜ ECONOMIST]`/`[CHỜ GIẢNG VIÊN]`) của Epic E-37, BR-048/053/056/058/059, §7.6, Decision Log bằng số của `01` v0.10.2 §18.8 và LO/KN của `02` v0.8.1: `ε` (18.8.4), `T_grace` = 25, quy tắc `dayIndex` (18.8.6), `responseWindowTicks` (18.8.1; INC-01 = 30 là số chính thức VS1), `θ_balk` = 0,20 / `L_tol` = 4 / `T_pat` = 7 / `T_cancel` = 25, `μ_pay`/`t_pay`, hồ sơ theo buổi; **LO theo story**: US-099 LO-96/92; US-100 LO-85; US-101 LO-85/91; US-104, US-105 LO-92; US-106 LO-93/92; US-107 LO-91/85/88; US-108 LO-85/91; US-109, US-110 LO-91; US-112 không trực tiếp (§30.6); US-113 LO-93/96; US-114 LO-96; US-115 LO-93/95; US-116 LO-94/95. BR-058/059 bỏ nhãn chờ (ranh giới buổi + `dayIndex` đã chốt). (2) **Còn lại 1 ô duy nhất `[GIA DINH: BA]`:** BR-056 `T_max` = 240 phút game (Economist chưa định nghĩa; chủ: Economist xác nhận, P2, không chặn VS1); các `responseWindowTicks` ngoài INC-01 là `[GIA DINH]` của Economist (P2). **Không có ô nào cần chủ dự án** (các điểm của chủ dự án nằm ở `06` §5 và Mục 14.3 X-11). (3) **US-101 thêm AC7 (khách nền không click được); DoR (Mục 9.1) thêm điều kiện 7**; **Mục 14.3 thêm X-11** (O-1..O-11). (4) **Test Plan khung VS1 mới:** `docs/phase1/07_test_plan_vs1.md` (phạm vi, oracle thang A/B/C + T0–T12, 3 ví dụ tính tay, tiêu chí exit, DoR từng story). Không đổi công thức/số của tài liệu vai trò khác.

### Bản vá v1.10.5 (BUG-016/017/018 + `01` v0.10.4 §18.9–§18.10 — luật kết thúc INC-01, oracle hàng đợi, fixture; DEC-161..163)
(1) **BR-053** thêm điều kiện kết thúc INC-01 mới (10 phút liên tiếp không lượt bỏ + sàn `start+30`, hoặc `k+10` sau `ADD_STAFF`; `Expired` chỉ khi đóng cửa; bỏ cách hiểu "hàng < `L_tol`"). (2) **US-102** thêm AC6 (vòng đời) và AC7 (tần suất F1: ≈ 40% thứ Tư, ≈ 74% thứ Sáu; trước đây "≈ 50% / > 95%" ở các tài liệu BA). (3) **US-103** AC4 làm rõ phản hồi muộn bị từ chối có lý do; thêm AC4b (`ADD_STAFF` khi đã có thời vụ bị từ chối kèm lý do, BUG-018) và AC4c (Split: slot mới làm ngay, BUG-017). (4) **US-109** AC4: tập lái tự tạm dừng khi có sự cố (DEC-162, mặc định BA). (5) **Decision Log:** DEC-161..163 (xem Mục 13); **DEC-157..160 là của Tech Lead (`04`)** — BA xác nhận dải này đã dùng, **số trống tiếp theo: DEC-164**. (6) Điểm mở mới **O-13** (chọn F1/F2 để dạy — `06` §5). Không đổi công thức/số của `01`; số tổng US/BR không đổi (US 122, BR 63).

### Bản vá v1.10.8 (2026-11-26 — quyết định BA sau QA VS1.6, `src/TEST_REPORT_VS1_6.md` §6; DEC-181..185)

(1) **DEC-181 (BUG-027):** hạn chót phản hồi sự cố tính theo **tick áp dụng**: lệnh được nhận khi `t_apply < t_deadline = min(start + responseWindowTicks, t_close)`; lệnh áp ở `t_apply ≥ t_deadline` bị từ chối ngay với mã **`WindowClosed` (6)** — không thêm mã mới. BR-053, US-103 AC4/AC4d. (2) **DEC-182 (BUG-028):** "start+29" là **tick áp dụng**, không phải tick người chơi đang nhìn; sửa **đếm ngược** của thẻ (`N(v) = t_deadline − 1 − v`), **không** nới cửa sổ (không đổi Sim/hash/golden). US-103 AC4e. (3) **DEC-183:** cần sự kiện `LeverChanged` cho đổi giá (US-107 AC2): phát khi lệnh **được áp dụng**, không phát khi bị từ chối, kênh owner; mã sự kiện do Tech Lead cấp ở `04` §20.8.2; bắt buộc trước exit VS1.7. (4) **DEC-184:** đồng ý gộp sự kiện owner 101/111/140 (và 130 trong danh sách của Tech Lead) + `DayReconciliationService` + cờ "Lệch đối chiếu" + A5 vào **VS1.8**, **trừ T5**: T5 (CM ngày vs oracle) chạy ở **VS1.7** cùng T-S8 vì không cần `DayReconciliationService`. (5) **DEC-185:** điểm đo T3 — kênh đếm tại `OrderPlaced`, phương thức tại `PaymentStarted` (`07` §3.2). (6) **DEC-178/179:** Economist đã xác nhận (`01` v0.10.6 C-80/C-81) ⇒ bỏ nhãn chờ. (7) **Mục chờ (không phải quyết định BA):** BUG-025 — luật kiểm ngân sách khi giá khóa tại `OrderPlaced` do Economist quyết ở `01`; **chặn mở đòn bẩy giá (VS1.7)**; BR-055 ghi nhận. **Số trống tiếp theo: DEC-186.** Tổng US/BR không đổi (US 125, BR 66).

### Bản vá v1.10.7 (2026-11-26 — chốt INFO-1..3 của `src/TEST_REPORT_VS1_5B.md` §10; DEC-178..180)

(1) **DEC-178** (INFO-1, đề xuất BA, **chờ Economist xác nhận**): khi điều kiện kết thúc tự nhiên của INC-01 thỏa **đúng** tick đóng cửa, ghi `resolution` = Player/Auto (không phải Expired); `Expired` chỉ khi đóng cửa mà điều kiện tự nhiên chưa thỏa. (2) **DEC-179** (INFO-2, đề xuất BA, **chờ Economist xác nhận**): `W_10(τ)` đếm lượt bỏ có tuổi `0 ≤ T − s ≤ 600` giây (cửa sổ đóng), **một** định nghĩa cho cờ bật, severity và kết thúc. (3) **DEC-180** (INFO-3, theo ý Economist ở T21): sàn kết thúc là `τ_min` (= `start+30`, hoặc `k+10` khi đòn bẩy công suất áp dụng ở k — có thể sớm hơn `start+30`); sửa chữ ở BR-053 (cột lỗi) và US-102 AC6; `07` T19(a) sửa tương ứng. (4) `07` lên **v1.2**: T-S1..T-S8, TC-123-01..07, TC-124-01..05, TC-125-01/02, TC-INC-12/13. (5) Câu hỏi tên thẻ INC-01 khi hàng trống (INFO-5) ghi ở `06` §2.6 cho Giảng viên/Designer. Hai trạng thái đều **khớp engine hiện tại** ⇒ không đổi code/golden/hash. **Số trống tiếp theo: DEC-181.** Tổng US/BR không đổi (US 125, BR 66).

### Bản vá v1.10.6 (Brief #09 Phụ lục C — tình huống ngẫu nhiên theo từng người chơi và thời điểm; `01` v0.10.5 §18.11; DEC-164..177)

(1) **Va chạm số DEC được giải quyết** (chi tiết "file – chỗ – đổi gì": `06` §1.4–§1.5): Economist đã tự cấp DEC-123..127 trong dải BA dành cho Giảng viên/Designer, trong khi Giảng viên đã dùng **DEC-123** ("góc nhìn là lựa chọn", `02` §30.11). **Chốt:** DEC-123 giữ cho Giảng viên; Economist đổi **DEC-123..127 → DEC-168..172** (1-1); dải 124–129 trả về dự phòng Giảng viên/Designer. Decision Log (Mục 13) ghi nhận DEC-123, DEC-157..160 (Tech Lead), DEC-164..167 (Brief C), DEC-168..172 (Economist, mã mới) và cấp **DEC-173..177** (BA). (2) **Thêm US-123** (tình huống khác nhau giữa người chơi/thời điểm, tái lập theo hạt giống, ngày đặc biệt có tên), **US-124** (phủ bài học: ngưỡng đo được), **US-125** (tua nhanh tới sự kiện kế tiếp, tập lái; Should VS2). (3) **Thêm BR-064..066** (vector tình huống một lần/(công ty, ngày); phủ bài học; ngày đặc biệt hiển thị là sự kiện có tên và không lộ số); gắn BR-047/048/060. (4) **Đóng O-13 điểm 1** (chủ dự án, DEC-164): F1/F2/F3 là **điểm mẫu của phân phối**, không là kịch bản gán cho người chơi — DEC-163 được thay bằng **DEC-176**. O-13 điểm 2 (tập lái tự tạm dừng, DEC-162) **vẫn mở** với mặc định BA. (5) **Mặc định BA cho O-ECO-4..9 = O-14..O-19** (DEC-175) và **hai điểm cần chủ dự án quyết: O-16 và O-20** (`06` §5). (6) Phát hiện lệch ngưỡng lớp tải: Tech Lead `LoadBand` High ≥ 90% so với Economist H ≥ 0,80 (§18.10.4/§18.11.3) — **chốt theo Economist** (DEC-177). **Tổng sau bản vá:** US **125** (US-001..125), BR **66** (BR-001..066), DEC-103..177 (không liên tục: 124–129 dự phòng; 151..156 Brief B), thực thể 57, Epic 38. Không đổi công thức/số của `01`; không đổi mã nguồn.

### Bản vá v1.10.4 (Brief #09 Phụ lục B — avatar chủ quán và 3 chế độ camera, DEC-151..156)

(1) **Thêm US-118..122** (Mục 4.27.2; Must, VS2 bước VS2.2): chuyển 3 chế độ camera ≤ 0,5 s giữ lựa chọn; avatar di chuyển/nhìn tự do/va chạm desktop + mobile; nhắm/bấm vào khách, quầy, POS, ray phiếu mở thẻ "pull"; chống say + lưu tùy chọn; bất biến "avatar không ảnh hưởng mô phỏng" (cùng seed ± avatar ⇒ cùng `EventLogHash`). (2) **Thêm BR-060..063:** avatar/camera chỉ là trình diễn; cùng nguồn dữ liệu cho 3 chế độ; tương tác dùng chung pipeline lệnh và quyền xem; điều khiển/va chạm/khả dụng. (3) **MoSCoW + lát cắt** (Mục 4.27.1, Mục 11): VS1 giữ 1 camera Tổng quan; avatar + TPP + FPP = VS2.2; "avatar có tác động kinh tế" = Won't (cần Brief riêng); hệ quả nếu kéo lên VS1 ghi ở Mục 11 và X-12. (4) **Decision Log:** DEC-151..156 theo Phụ lục B; **số trống tiếp theo: DEC-157**. (5) **Mục 14.3 thêm X-12 = O-12** (điểm chủ dự án). (6) Mục 4.27.4 thêm REQ-DES-02, REQ-TL-05, REQ-LECT-04, REQ-ECO-09. **Tổng:** US **122** (US-001..122), BR **63** (BR-001..063), DEC-103..156 (không liên tục: 123–129 dự phòng), thực thể 57, Epic 38. Không đổi công thức/số/tài liệu vai trò khác; Test Plan `07` chưa đổi (VS1 không có avatar — nếu O-12 kéo lên VS1 thì BA cập nhật `07`).

## MỤC LỤC

1. Tóm tắt sản phẩm & KPI
2. Scope Map MoSCoW cho MVP
3. Danh mục Epic → Feature
4. User Story & Acceptance Criteria (≥60 story)
5. Quy tắc nghiệp vụ (BR-xxx)
6. Luồng nghiệp vụ (Mermaid, ≥10 luồng)
7. Data Dictionary
8. Screen Inventory & Wireframe ASCII
9. Definition of Ready / Done & quy trình bàn giao
10. Traceability Matrix mẫu
11. Lộ trình M0–M6
12. Phản biện thực chiến
13. Decision Log áp dụng (DEC-010..035)
14. Yêu cầu gửi vai trò khác & Xung đột/Câu hỏi mở vòng 2

---

## 1. TÓM TẮT SẢN PHẨM & KPI

### 1.1. Tóm tắt một câu

CAPITAL PULSE 3D là một mô phỏng kinh doanh 3D, **online nhiều người chơi trong một thế giới chia sẻ (shared world)**, nơi mỗi người chơi chọn 1 trong 5 mô hình kinh doanh (`BusinessModel`) khi thành lập công ty, không chỉ vận hành một cửa hàng mà còn chọn vị thế trong chuỗi giá trị (chủ quán, nhà đầu tư, chủ nhà, nhà cung cấp...), giao dịch bằng **tiền tệ thật của quốc gia họ kinh doanh** (VND/USD/CNY/JPY/KRW/EUR), và học tư duy khởi nghiệp thông qua hậu quả tài chính có thể kiểm chứng bằng công thức — không phải bằng điểm số trừu tượng. **F&B (cà phê/đồ uống + bánh nhẹ) là mô hình Must-have duy nhất của MVP giai đoạn M0-M6** (đã thiết kế đầy đủ chiều sâu); 4 mô hình khác — Retail/Tiện lợi, Dịch vụ cá nhân, E-commerce, Tech/SaaS — dùng kiến trúc dữ liệu tổng quát hóa có sẵn từ M0 (DEC-071) nhưng nội dung/tham số từng ngành chỉ được xây dần từ các mốc mới M7-M10 (Brief #06, DEC-073/074).

### 1.2. Tuyên bố giá trị theo 3 Scope Change Brief

| Trụ cột | Giá trị mang lại | Rủi ro nếu thiếu |
| :--- | :--- | :--- |
| Thế giới online (#01) | Người chơi khác là nguồn biến cố kinh tế thật — học đàm phán, due diligence, cạnh tranh có đạo đức | Không có #01: game chỉ là bảng tính có hình ảnh đẹp, không khác gì các game kinh doanh đơn giản khác trên thị trường |
| Đa tiền tệ (#02) | Dạy rủi ro tỷ giá — một bài học tài chính doanh nghiệp hiếm game nào dạy đúng | Không có #02: "đa quốc gia" chỉ là đổi màu cờ, không có bài học thật |
| Đa ngôn ngữ (#03) | Mở rộng tập người học, tách bạch ngôn ngữ UI khỏi tiền tệ kinh doanh | Không có #03: giới hạn thị trường người chơi nói tiếng Anh/Việt |

### 1.3. KPI sản phẩm (đo được, theo kỳ MVP 6 tháng game)

| Mã | KPI | Định nghĩa đo | Ngưỡng mục tiêu MVP | Nguồn dữ liệu |
| :--- | :--- | :--- | :--- | :--- |
| KPI-01 | **D1/D7/D30 Retention** | % người chơi quay lại sau 1/7/30 ngày thực kể từ lần chơi đầu | D1 ≥ 40%, D7 ≥ 20%, D30 ≥ 10% | `TelemetrySystem` (M-32) |
| KPI-02 | **Aha Moment Time** | Thời gian thực từ khi bắt đầu đến khi người chơi mở Post-Mortem lần đầu VÀ tick "hiểu" trong khảo sát trong-game | ≤ 25 phút thực (≈ 2,1 ngày game) | Event `PostMortemOpened` + micro-survey |
| KPI-03 | **Tỷ lệ hoàn thành mốc 6 tháng game** | % company sống sót (không bị Liquidation) đến ngày 180 game trên tổng company đã mở ≥ 30 ngày game | ≥ 35% ở chế độ tập lái; ≥ 20% ở shard online (khó hơn vì có đối thủ thật) | `KpiSnapshot` + `SolvencyState` |
| KPI-04 | **Tỷ lệ ký hợp đồng thành công giữa người chơi** | % hợp đồng được đề xuất (`ProposeContract`) đi đến `Signed` (không bị từ chối/hết hạn) trong nhóm hợp đồng góp vốn, cung ứng, thuê mặt bằng | ≥ 55% (đủ thấp để còn bài học đàm phán, đủ cao để không nản) | `ContractEngine` (M-37) event log |
| KPI-05 | **Tỷ lệ vi phạm hợp đồng dẫn tới cưỡng chế** | % hợp đồng đã ký bị `Breached` và kích hoạt cưỡng chế (escrow/penalty) | Theo dõi xu hướng, không đặt ngưỡng cứng ở MVP — dùng để hiệu chỉnh RISK-M | M-37 |
| KPI-06 | **Tỷ lệ người chơi đạt điểm hòa vốn (BEP)** | % company đạt sản lượng ≥ BEP trong ≥ 1 tháng game liên tiếp | ≥ 50% trong 6 tháng game | M-20 KpiEngine |
| KPI-07 | **Learning Transfer Score** | Điểm rubric 4 mức (Giảng viên sở hữu) đo qua stealth assessment | Tham chiếu `02_learning_design_spec.md` §8 — BA không định nghĩa lại, chỉ tiêu thụ |

### 1.4. Ngoài phạm vi KPI của BA

Cân bằng kinh tế (giá trị tham số, điều kiện exploit) thuộc quyền quyết định cuối của Chuyên gia Kinh tế; thiết kế sư phạm/rubric thuộc Giảng viên. BA tiêu thụ các đầu ra đó làm input cho Acceptance Criteria, không tự đặt lại.

---

## 2. SCOPE MAP MOSCOW CHO MVP

> Quy ước: **M**ust (bắt buộc có để MVP có nghĩa) / **S**hould (có giá trị cao, cắt được nếu hết thời gian) / **C**ould (nice-to-have) / **W**on't (loại khỏi MVP, ghi lại lý do và mốc mở lại).

### 2.1. Theo vị thế người chơi (ARC)

| Mã | Vị thế | MVP | Ghi chú phạm vi |
| :--- | :--- | :--- | :--- |
| ARC-01 | Chủ quán / Operator | **Must** | Lõi của MVP; mọi mechanic vận hành đều ưu tiên ARC-01 |
| ARC-02 | Nhà đầu tư / Investor | **Must (mức tối thiểu)** | Góp vốn cổ phần, due diligence cơ bản, cổ tức theo kỳ. Không làm: thị trường cổ phiếu thứ cấp thanh khoản cao, quyền biểu quyết phức tạp |
| ARC-03 | Chủ nhà / Landlord | **Must (mức tối thiểu)** | Niêm yết mặt bằng, đàm phán, đấu giá khi hết hạn. Không làm: xây mới bất động sản, phát triển dự án |
| ARC-04 | Nhà cung cấp / Supplier/Central Kitchen | **Must (mức tối thiểu)** | Hợp đồng cung ứng B2B 1 cấp. Không làm: chuỗi cung ứng đa cấp, xưởng rang xay chuyên sâu |
| ARC-05 | Chủ nợ / P2P Lender | **Should**, bắt đầu bằng NPC; mở cho người chơi **sớm ở M2** (v1.2, đẩy sớm từ M4 — Brief #04 Mục 2.3/4: đây là lối thoát vốn hợp lệ DUY NHẤT ở G0 ngoài Equity, vì vay ngân hàng bị cấm hoàn toàn ở G0 theo BR-037) | Có bảo đảm (collateral) tối thiểu |
| ARC-06 | KOL / Reviewer | **Should**, NPC trước; mở cho người chơi ở M5 | Hợp đồng theo hiệu suất đơn giản |
| ARC-07 | Môi giới / Broker | **Could**, NPC trước; xem xét mở ở M6 | Có thể gộp vào ARC-02/03 ở MVP nếu thiếu thời gian |

### 2.2. Theo thị trường quốc gia (Brief #02, **thay bằng Brief #05 — DEC-062**)

> **Thay DEC-024.** Siêu quyết định cũ "Việt Nam + Nhật Bản Must" bị thay bằng **"Việt Nam + Trung Quốc Must"** theo quyết định chủ dự án (Brief #05, DEC-062). Kiến trúc đa tiền tệ 6 loại (DEC-021) **giữ nguyên không đổi code**, chỉ dữ liệu tham số quốc gia của 4 thị trường còn lại chuyển trạng thái **"tạm hoãn vô thời hạn"** — khác với "Won't" vĩnh viễn: kiến trúc Country/TaxRegime data-driven vẫn sẵn sàng, chỉ chưa có lịch mở lại cụ thể, sẽ xét lại khi VN+CN đã ổn định.

| Thị trường | MVP | Ghi chú |
| :--- | :--- | :--- |
| Việt Nam (VND) | **Must** | Thị trường khởi đầu, baseline economic model; nay neo vào 11 địa phương thật (`Region`, xem §2.2-bis) thay vì khu phố hư cấu |
| Trung Quốc (CNY) | **Must** | **Nâng từ Should lên Must** (DEC-062) — thị trường thứ hai bắt buộc để sinh ra nghiệp vụ nhập khẩu, tỷ giá, hợp đồng xuyên biên giới; neo vào 6 địa phương thật |
| Nhật Bản (JPY) | **Tạm hoãn vô thời hạn** | Hạ từ Must (DEC-024 cũ) — không còn trong lộ trình M3–M6 hiện hành; kiến trúc giữ nguyên, dữ liệu quốc gia chưa phát triển thêm |
| Hàn Quốc (KRW) | **Tạm hoãn vô thời hạn** | Kiến trúc sẵn sàng (Country/TaxRegime data-driven); không còn mốc "sau M6" cụ thể, chờ xét lại sau khi VN+CN ổn định |
| Hoa Kỳ (USD) | **Tạm hoãn vô thời hạn** | USD vẫn là tiền tệ trình bày (DEC-020/026); mở thị trường kinh doanh thật tại Mỹ không còn mốc cụ thể |
| Khu vực Euro (EUR) | **Tạm hoãn vô thời hạn** | Không còn mốc "sau M6" cụ thể |

### 2.2-bis. Theo địa phương thật trong 2 thị trường Must (Brief #05 Mục 5, DEC-063)

> 17 địa phương (11 VN + 6 CN) đã chốt là **danh sách đích (target list)** của giai đoạn VN+CN — không phải toàn bộ phải có ngay ở MVP đầu tiên. Thứ tự dưới đây là xếp hạng xây dựng thật của BA (Vòng 1E), khớp đề xuất Mục 5 Brief #05.

| Bậc | Địa phương | Mốc | Lý do |
| :--- | :--- | :--- | :--- |
| **Must** | TP. Hồ Chí Minh, Hà Nội (VN) | M0–M2 | Dữ liệu sẵn có nhiều nhất, đủ đối lập (CBD cực đắt vs các quận khác), đúng tinh thần kịch bản gốc; dùng ranh giới sau sáp nhập 2025 (DEC-066, đã chốt) |
| **Must** | **Bắc Kinh** (CN) — đã chốt bởi Chuyên gia Kinh tế, `01_economic_model_spec.md` v0.6 §15, thay cho "chờ chốt" ở bản v1.2 | M3 | Mở quốc gia thứ 2 theo DEC-062; Bắc Kinh được chọn vì các địa phương CN khác (Trùng Khánh, Côn Minh) đều so sánh theo mốc Bắc Kinh, có dải giá thuê cụ thể, dữ liệu nhất quán hơn Thượng Hải |
| **Should** | Đà Nẵng, Hải Phòng (VN); Trùng Khánh, **Hàng Châu** (Chiết Giang), **Thâm Quyến** (Quảng Đông) (CN) | M4–M5 | Dữ liệu tồn tại nhưng cần Chuyên gia Kinh tế nghiên cứu/xác minh thêm trước khi hiệu chỉnh; 3 thành phố đại diện đã chốt (DEC-067) |
| **Should/Won't** | Nha Trang, Cần Thơ, Quảng Ninh, Bắc Ninh, Hưng Yên, Vũng Tàu, Đồng Nai (VN); Vân Nam/Côn Minh và tỉnh CN còn lại | M6+ | Dữ liệu hiện tại quá mỏng (xem Mục 3 Brief #05, cột "Độ tin cậy"); cần nghiên cứu riêng cho từng địa phương trước khi đưa vào, không khóa mốc cứng |

> **Ghi chú khảo sát thực địa (DEC-065):** Bước 1 Pre-Launch (US-001) hiển thị tên quận/huyện/tuyến phố **thật** của địa phương đã chọn (có thể hư cấu hóa nhẹ tên cụ thể của 1 cửa hàng/tuyến phố để tránh nhắm vào địa điểm thật ngoài đời, nhưng cấu trúc quận/khu vực phải thật) — xem US-001 AC3/AC4 mới.

### 2.3. Theo ngôn ngữ (Brief #03)

| Locale | MVP | Ghi chú |
| :--- | :--- | :--- |
| vi-VN | **Must** | |
| en-US | **Must** | |
| ja-JP, ko-KR, zh-CN | **Won't (MVP)**, kiến trúc i18n tổng quát sẵn cho các locale này (DEC-030) | Không dịch nội dung, chỉ không được chặn bởi kiểu dữ liệu |

### 2.4. Theo nhóm năng lực sản phẩm

| Nhóm | MVP | Ví dụ feature |
| :--- | :--- | :--- |
| **Chọn Mô hình Kinh doanh** *(mới v1.4, Epic E-00, Brief #06)* | **Must** | Bước **0 — đầu tiên tuyệt đối** của Pre-Launch, trước cả khảo sát mặt bằng: chọn 1 trong 5 `BusinessModel`; **chỉ F&B (cà phê/đồ uống + bánh nhẹ) khả dụng để chơi thật ở MVP M0-M6**, 4 ngành còn lại hiển thị "Sắp ra mắt M7/M8/M9/M10" (DEC-070/073, US-084) |
| Pre-launch, Capital Structure, Layout/CapEx, HR, Supply/Menu/Pricing | **Must** | 5 bước mở quán (sau Bước 0 chọn mô hình); **Bước 1 (khảo sát mặt bằng) nay bắt buộc dùng địa danh thật của `Region`** (quận/huyện/tuyến phố thật của địa phương đã chọn — DEC-065, Brief #05), không còn khu phố hư cấu kiểu "Khu Phố Đại Học"; toàn bộ 5 bước này hiện chỉ đầy đủ chiều sâu cho `BusinessModel=F&B` — kiến trúc dữ liệu tổng quát (`Offering`/`CostComponent`/`CapacityUnit`, DEC-071) đã sẵn sàng từ M0 cho 4 ngành khác, nội dung xây dần từ M7 |
| **Retail/Tiện lợi** *(mới v1.4, Epic E-35, Brief #06)* | **Should (từ M7, mốc mới)** | Tái dùng ~70% hạ tầng F&B (POS, kho, nhà cung cấp); khác danh mục SKU lớn, bỏ công thức chế biến, shrinkage thay hao hụt bếp (DEC-074, US-085..093) |
| **Định dạng F&B & Kênh phục vụ** *(mới v1.5, Epic E-36, Brief #07)* | **Must (cùng M0-M6 với F&B)** | Lựa chọn **phụ, bên trong** `BusinessModel=F&B` (không phải `BusinessModel` mới) — chọn 1 trong 5 `FnbFormat` lúc thành lập (Quán lẩu/Quán nước-Cà phê/Quán ăn vặt/Quán cơm/Phở văn phòng, + Khác/Tự do baseline); mỗi đơn hàng có `OrderChannel` riêng (Dine-in/Takeaway/Delivery) điều chỉnh liên tục, không khóa cứng; chi phí giao hàng tách bạch (nền tảng/bao bì/ship); hàng đợi bếp dùng chung giữa các kênh (DEC-080..087, US-094..098) |
| Vận hành hằng ngày, POS, Kho, Kênh App & công nợ | **Must** | Lõi gameplay loop |
| Báo cáo 4 cấp, What-If Simulator, Post-Mortem | **Must** | Lõi giáo dục |
| AI Director (biến cố) | **Must** | Nguồn tình huống ra quyết định |
| Vay vốn, Phá sản & thanh lý | **Must** | Theo kịch bản gốc PHẦN 4.4 |
| Cài đặt & ngôn ngữ | **Must** | Chi phí thấp, bắt buộc theo Brief #03 |
| Contract Engine | **Must** | Trung tâm của mọi tương tác người chơi (Brief #01 §4) |
| Sàn gọi vốn & cap table | **Must (tối thiểu)** | Gắn với ARC-02 |
| Cho vay ngang hàng | **Should** | Gắn với ARC-05, có thể NPC ở MVP sớm |
| Sàn mặt bằng & đấu giá | **Must (tối thiểu)** | Gắn với ARC-03 và RISK-M05 |
| Thị trường lao động | **Should** | Săn nhân sự là feature cạnh tranh quan trọng nhưng có thể dùng luật đơn giản ở MVP |
| Chợ nguyên liệu & liên minh thu mua | **Should** | Giá trị giáo dục cao (economies of scale) nhưng không chặn core loop |
| Nhượng quyền | **Could** | Hoãn nếu thiếu thời gian; từ v1.1 tách thành 3 cơ chế kinh tế khác nhau (Epic E-34): Fee-only/Equity/One-time Buyout — chỉ Equity bị khóa 180 ngày (BR-006 sửa), Fee-only và One-time Buyout không chặn 6 tháng game đầu vì không tạo sở hữu/mở rộng vốn thật |
| Hồ sơ uy tín/tín dụng | **Must (tối thiểu)** | Điều kiện tiên quyết để Contract Engine và chống lạm dụng hoạt động |
| Đánh giá giữa người chơi | **Must (tối thiểu)** | Trọng số 5× theo kịch bản gốc §7.2 |
| Đấu giá thanh lý | **Must (tối thiểu)** | Gắn trực tiếp với luồng phá sản đã có trong kịch bản gốc |
| Vận hành khi offline | **Must** | DEC-014, bắt buộc để công bằng múi giờ |
| Ví đa tiền tệ & đổi tiền | **Must** | Lõi của Brief #02 |
| Nhập khẩu & landed cost | **Must** | Lõi của Brief #02, gắn thị trường Nhật Bản |
| Hợp đồng kỳ hạn (Forward) | **Should** | Công cụ phòng hộ — giá trị giáo dục cao nhưng có thể xuất hiện sau M4 |
| Báo cáo hợp nhất đa quốc gia | **Should** | Chỉ có ý nghĩa khi người chơi sở hữu công ty ở ≥ 2 nước — số lượng nhỏ ở MVP |
| Chuyển đổi ngôn ngữ | **Must** | DEC-032 |

---

## 3. DANH MỤC EPIC → FEATURE

| Epic | Mã | Feature con | Vị thế/ARC liên quan | Module kỹ thuật |
| :--- | :--- | :--- | :--- | :--- |
| **E-00 Chọn Mô hình Kinh doanh** *(mới v1.4, DEC-070, Brief #06)* | F-0001 | Chọn 1/5 `BusinessModel`; hiển thị trạng thái "Sắp ra mắt" + mốc cho 4 ngành chưa khả dụng | ARC-01 | M-19, M-26 (mở rộng) |
| **E-01 Pre-launch** | F-0101..0105 | Khảo sát mặt bằng, Đàm phán thuê, Cấu trúc vốn, Layout & CapEx, HR, Supply & Menu & Pricing | ARC-01, ARC-03 | M-26, M-27, M-37 |
| **E-02 Capital Structure** | F-0201..0204 | Bootstrap, Vay ngân hàng, Gọi vốn cổ phần, Cap table | ARC-01, ARC-02 | M-19, M-37, M-06 |
| **E-03 Layout 3D & CapEx** | F-0301..0303 | Mua thiết bị, Bố trí không gian, Đo hiệu năng layout | ARC-01 | M-26, M-27 |
| **E-04 Nhân sự** | F-0401..0405 | Tuyển dụng, Ca làm việc, Lương & bảo hiểm, Chia sẻ lợi nhuận, Chống săn nhân sự | ARC-01 | M-17, M-18 |
| **E-05 Cung ứng & Menu & Định giá** | F-0501..0505 | Chọn NCC, Đàm phán DPO, Thiết kế menu, Định giá, Combo/bundle | ARC-01, ARC-04 | M-07, M-13, M-14, M-15 |
| **E-06 Vận hành hằng ngày** | F-0601..0604 | Mở/đóng ca, Giám sát hàng đợi, Xử lý sự cố, Kiểm kho đầu ngày | ARC-01 | M-08, M-09, M-10 |
| **E-07 POS** | F-0701..0703 | Thu ngân, Đối soát két, Phát hiện gian lận | ARC-01 | M-12 |
| **E-08 Kho** | F-0801..0804 | Nhập hàng, FIFO, Hao hụt/hết hạn, DIO | ARC-01, ARC-04 | M-13, M-14 |
| **E-09 Kênh App & công nợ** | F-0901..0903 | Đơn App, Hoa hồng, DSO & đối soát | ARC-01 | M-16 |
| **E-10 Marketing** | F-1001..1003 | Ngân sách quảng cáo, CAC, Loyalty | ARC-01, ARC-06 | M-08, M-20 |
| **E-11 Báo cáo 4 cấp** | F-1101..1104 | Daily POS, Weekly WC, Monthly P&L, Quarterly CF | ARC-01 | M-20, M-21 |
| **E-12 What-If Simulator** | F-1201..1202 | Mô phỏng giả định, So sánh kịch bản | ARC-01 | M-25 |
| **E-13 Post-Mortem** | F-1301..1303 | 6 phần chuẩn, PM-Tương tác (phần 3b), PM thành công | ARC-01..07 | M-24 |
| **E-14 AI Director** | F-1401..1402 | Chọn biến cố theo trạng thái, Modifier | mọi ARC | M-23 |
| **E-15 Vay vốn** | F-1501..1503 | Vay ngân hàng, Thấu chi, Vay nóng | ARC-01 | M-19 |
| **E-16 Phá sản & thanh lý** | F-1601..1604 | Illiquidity, Default, Liquidation, Đấu giá tài sản | ARC-01 | M-22 |
| **E-17 Cài đặt & ngôn ngữ** | F-1701..1703 | Chọn locale, Hot-swap, Onboarding | mọi vai trò | i18n layer (xem M-30) |
| **E-18 Contract Engine** | F-1801..1807 | Soạn, Đàm phán, Ký, Cưỡng chế, Vi phạm, Chấm dứt, Thư viện điều khoản bẫy | mọi ARC | M-37 |
| **E-19 Sàn gọi vốn & cap table** | F-1901..1904 | Đăng bản kế hoạch, Due diligence, Ký cổ phần, Chia cổ tức | ARC-01, ARC-02 | M-37, M-39, M-45 |
| **E-20 Cho vay ngang hàng** | F-2001..2003 | Đề xuất khoản vay, Tài sản bảo đảm, Xử lý vỡ nợ | ARC-05 | M-37, M-19, M-39 |
| **E-21 Sàn mặt bằng & đấu giá** | F-2101..2104 | Niêm yết, Đấu giá hết hạn, Thâu tóm, Mua đứt | ARC-03 | M-38 |
| **E-22 Thị trường lao động** | F-2201..2203 | Hồ sơ ứng viên liên-company, Săn đầu người, Hợp đồng đào tạo | ARC-01 | M-38, M-17 |
| **E-23 Chợ nguyên liệu & liên minh thu mua** | F-2301..2303 | Gộp đơn, Bậc giá theo quy mô, Chia sẻ DPO | ARC-01, ARC-04 | M-38, M-14 |
| **E-24 Nhượng quyền** | F-2401..2402 | Bán công thức/SOP, Phí theo doanh thu | ARC-01 | M-37 |
| **E-25 Hồ sơ uy tín/tín dụng** | F-2501..2503 | Trust Score, Credit Score, Cổng điều kiện | mọi ARC | M-39 |
| **E-26 Đánh giá giữa người chơi** | F-2601..2602 | Review có trọng số, Chống review bẩn | ARC-01, ARC-06 | M-09, M-39 |
| **E-27 Đấu giá thanh lý** | F-2701..2702 | Niêm yết tài sản phá sản, Đấu giá 3D | ARC-01, mọi người chơi | M-22, M-38 |
| **E-28 Vận hành khi offline** | F-2801..2802 | SOP tự động, OfflineEfficiencyCap | ARC-01 | M-40 |
| **E-29 Ví đa tiền tệ & đổi tiền** | F-2901..2904 | Ví theo tiền tệ, Đổi tiền, Hiển thị song song, Xếp hạng USD | mọi ARC | M-02, M-06 |
| **E-30 Nhập khẩu & landed cost** | F-3001..3004 | Đặt hàng quốc tế, Thông quan, Landed cost, Rủi ro tỷ giá | ARC-01, ARC-04 | M-06, M-14 |
| **E-31 Hợp đồng kỳ hạn** | F-3101..3102 | Chốt tỷ giá tương lai, Giới hạn vị thế | ARC-01 | M-37, M-06 |
| **E-32 Báo cáo hợp nhất đa quốc gia** | F-3201..3202 | Hợp nhất CTA, Chuẩn hóa xếp hạng | ARC-01 | M-21, M-45 |
| **E-33 Chuyển đổi ngôn ngữ** | F-3301..3302 | Switch tức thì, Không trộn ngôn ngữ | mọi vai trò | M-30 (i18n) |
| **E-34 Nhượng quyền thương hiệu** (v1.1, quyết định chủ dự án DEC-049) | F-3401..3403 | F-3401 Fee-only Franchise (phí thương hiệu/SOP, không sở hữu); F-3402 Equity Franchise (giữ % cổ phần, khóa 180 ngày như ARC-02); F-3403 One-time Buyout License (bán đứt thương hiệu, royalty định kỳ độc lập) | ARC-01 (franchisor/franchisee) | M-37, M-06, M-45 |
| **E-35 Retail/Tiện lợi** *(mới v1.4, DEC-074, Brief #06 — Should, từ M7)* | F-3501..3505 | Chọn ngành Retail, nhập danh mục SKU lớn, bán hàng không qua chế biến, cảnh báo DIO theo SKU, hao hụt/mất hàng (shrinkage) | ARC-01, ARC-04 | M-07, M-13, M-14, M-20 (tổng quát hóa theo DEC-071) |
| **E-36 Định dạng F&B & Kênh phục vụ** *(mới v1.5, DEC-080..087, Brief #07 — Must, liên kết trực tiếp E-00 nhưng KHÔNG phải `BusinessModel` mới)* | F-3601..3605 | Chọn `FnbFormat` lúc thành lập (nối tiếp US-084 của E-00), bật/tắt `DeliveryPlatformProfile`, cấu hình chính sách ai chịu phí ship, báo cáo CM tách theo kênh, cảnh báo tỷ trọng giao hàng rủi ro cho Quán lẩu | ARC-01 | M-07, M-09, M-10, M-16, M-20 (tổng quát hóa/mở rộng, không phải module mới) |
| **E-37 Phố sống động / Living Street** *(mới v1.10, DEC-103..109, Brief #09 — Must cho lõi "xem khách–đơn–thanh toán–sự cố", Should/Could cho phần mở rộng, phạm vi MVP 1 phố × 1–3 quán × vài chục khách × 5–8 sự cố)* | F-3701..3707 | F-3701 Khách đi trên phố & trong quán (US-099, 100); F-3702 Theo dõi 1 khách (US-101); F-3703 Sự cố & phản ứng (US-102, 103); F-3704 Camera & quán lân cận/đối thủ & dòng người (US-104..106); F-3705 Đòn bẩy → hệ quả & đối chiếu số↔cảnh (US-107, 108); F-3706 Thời gian: tạm dừng/tốc độ/replay (US-109, 110); F-3707 Kết nối & giới hạn hiển thị (US-111, 112) | ARC-01 (chính), mọi ARC cùng quan sát chung phố | M-08, M-09, M-10, M-11, M-12, M-23, M-25, M-34, M-35, M-36, M-42 + module mới "EventStream/StreetProjector" (Tech Lead đặt mã, Brief #09 §4) |

---

## 4. USER STORY & ACCEPTANCE CRITERIA

> Quy ước: **US-xxx** | Priority MoSCoW | Phụ thuộc | LO (mục tiêu học tập, tham chiếu nhóm trong `02_learning_design_spec.md`) | Module kỹ thuật (M-xx). AC viết dạng Given/When/Then, mọi ngưỡng số là ví dụ minh họa — giá trị thật do Chuyên gia Kinh tế chốt trong Economic Model Spec.

### 4.0. Epic E-00 — Chọn Mô hình Kinh doanh *(mới v1.4, DEC-070, Brief #06)*

**US-084 — Chọn mô hình kinh doanh khi thành lập công ty**
Là một người chơi mới (ARC-01) đang thành lập công ty lần đầu, tôi muốn chọn 1 trong 5 mô hình kinh doanh (`BusinessModel`: F&B/Retail/Dịch vụ cá nhân/E-commerce/SaaS) **trước cả khi khảo sát mặt bằng**, để toàn bộ UI/công thức/màn hình sau đó hiển thị đúng ngành tôi chọn, và để biết trước ngành nào chơi được thật ngay bây giờ.
- AC1: Given tôi đang ở màn thành lập công ty lần đầu (trước US-001), When màn hình mở ra, Then "Chọn Mô hình Kinh doanh" là bước đầu tiên tuyệt đối — không có đường nào bỏ qua bước này để vào thẳng khảo sát mặt bằng hoặc cấu trúc vốn.
- AC2: Given màn hình hiển thị 5 ô `BusinessModel`, When tôi xem, Then ô **F&B** hiển thị ở trạng thái khả dụng đầy đủ, có nhãn rõ "Chơi được ngay"; 4 ô còn lại (Retail, Dịch vụ cá nhân, E-commerce, SaaS) hiển thị ở trạng thái **"Sắp ra mắt"** (mờ nhưng không ẩn hoàn toàn, vẫn xem được mô tả ngắn), kèm mốc cụ thể đọc từ dữ liệu cấu hình: Retail → M7, Dịch vụ cá nhân → M8, E-commerce → M9, SaaS → M10 — không hiển thị mốc mơ hồ kiểu "sắp tới".
- AC3: Given tôi bấm vào 1 ô đang "Sắp ra mắt", When xem chi tiết, Then hệ thống hiển thị tóm tắt 2-3 dòng về điểm khác biệt chính của ngành đó (ví dụ Retail: "Không có công thức chế biến, danh mục SKU lớn") để tạo kỳ vọng đúng, không chỉ nói "chưa có".
- AC4: Given tôi chọn F&B, When xác nhận, Then hệ thống tạo `Company{businessModelId=F&B}` và chuyển sang US-001 (khảo sát mặt bằng) như luồng hiện tại, không có bước trung gian nào khác.
- AC5 *(liên kết BR-042)*: Given công ty đã có `businessModelId` gán sau khi xác nhận ở AC4, When tôi mở lại màn Chọn Mô hình Kinh doanh từ Settings hoặc bất kỳ đường dẫn khác, Then hệ thống không hiển thị tùy chọn "Đổi ngành" cho công ty đang hoạt động — chỉ hiển thị thông tin ngành hiện tại ở dạng chỉ-đọc, kèm giải thích ngắn lý do (BR-042).
- AC6 *(mới v1.5, liên kết DEC-080, Epic E-36)*: Given tôi vừa xác nhận `businessModelId=F&B` ở AC4, When hệ thống chuyển màn, Then trước khi vào US-001 (khảo sát mặt bằng), tôi phải hoàn tất US-094 (chọn `FnbFormat` — 1 trong 5 định dạng F&B hoặc Khác/Tự do); bước này KHÔNG áp dụng cho 4 `BusinessModel` khác (Retail/Dịch vụ cá nhân/E-commerce/SaaS không có khái niệm `FnbFormat`).
- Priority: Must | Phụ thuộc: — (chạy trước US-001) | LO: Nhóm D (Chi phí cơ hội — lựa chọn ngành là lựa chọn chiến lược đầu tiên) | Module: M-19, M-26

### 4.1. Epic E-01 — Pre-launch

**US-001 — Khảo sát lưu lượng thực địa (sửa v1.3 theo DEC-065/061, Brief #05)**
Là một người chơi mới (ARC-01), tôi muốn đi bộ dọc phố **thật** của địa phương tôi đã chọn (TP.HCM, Hà Nội... theo Scope Map §2.2-bis) và xem đồng hồ đếm lưu lượng người qua lại theo giờ, để chọn mặt bằng dựa trên dữ liệu thật thay vì cảm tính và thay vì khu phố hư cấu kiểu "Khu Phố Đại Học" của kịch bản gốc.
- AC1: Given nhân vật đứng trong bán kính 50m của một mặt bằng trống, When người chơi mở "Đếm lưu lượng", Then hệ thống hiển thị biểu đồ lưu lượng 24 giờ của ngày game hôm trước (dữ liệu lịch sử, không phải dự đoán).
- AC2: Given chưa quan sát đủ 1 ngày game tại vị trí đó, When mở biểu đồ, Then hệ thống hiển thị cảnh báo "Dữ liệu chưa đủ tin cậy (<24h quan sát)" thay vì số liệu giả định là chắc chắn.
- AC3 *(mới, DEC-065)*: Given người chơi đang ở màn khảo sát mặt bằng của một địa phương thuộc Scope Map §2.2-bis (ví dụ TP.HCM), When bản đồ render tên khu vực, Then mọi tên quận/huyện hiển thị được đọc trực tiếp từ node `Region` cấp District (ví dụ "Quận 1", "Quận Bình Thạnh" theo ranh giới sau sáp nhập 2025 — DEC-066, đã chốt), **không** có chuỗi tên hard-code trong mã nguồn UI; tên cụ thể của 1 tuyến phố/cửa hàng trong quận đó có thể hư cấu hóa nhẹ để tránh nhắm vào địa điểm/doanh nghiệp thật ngoài đời, nhưng tên và vị trí tương đối của quận/huyện phải khớp `Region`.
- AC4 *(mới, DEC-064/065)*: Given người chơi mở thông tin chi tiết của 1 quận/huyện (mật độ dân cư, mức sống), When xem, Then hệ thống hiển thị rõ nguồn dữ liệu kèm nhãn `Official` hoặc `Reference (cần kiểm chứng)` lấy từ `Region.population.source`/`Region.costOfLivingIndex.source` — không hiển thị số liệu không rõ nguồn như một sự thật chắc chắn.
- Priority: Must | Phụ thuộc: — | LO: Nhóm A (Unit Economics) | Module: M-08, M-30

**US-002 — Đàm phán hợp đồng thuê mặt bằng với chủ nhà (người chơi hoặc NPC)**
Là ARC-01, tôi muốn đàm phán tiền thuê, cọc, kỳ thanh toán và thời gian ân hạn thi công với Chủ nhà, để kiểm soát CapEx ban đầu và Cash Buffer.
- AC1: Given một mặt bằng đang treo biển cho thuê, When tôi đề xuất điều khoản (rent, số tháng cọc, số ngày ân hạn), Then hệ thống tạo bản dự thảo hợp đồng (Contract, state=Draft) hiển thị rõ tổng tiền phải trả ngay (cọc + trả trước) trước khi tôi xác nhận.
- AC2: Given chủ nhà là NPC, When tôi đề xuất rent thấp hơn 80% giá neo khu vực, Then NPC từ chối tự động và đề xuất ngược lại một mức trong khoảng [90%, 110%] giá neo.
- AC3: Given chủ nhà là người chơi khác, When họ chưa phản hồi trong 48 giờ game, Then đề xuất tự chuyển trạng thái Expired và tiền đặt tạm giữ (nếu có) được hoàn lại 100%.
- Priority: Must | Phụ thuộc: US-001 | LO: Nhóm B (Vốn lưu động) | Module: M-37

**US-003 — Chọn cấu trúc vốn khởi đầu (viết lại v1.2 theo DEC-050/051, Brief #04)**
Là ARC-01 mới khởi nghiệp (giai đoạn G0 — trắng tay), tôi muốn phân bổ vốn khởi đầu **chỉ giữa Bootstrap và Gọi vốn Cổ phần** (không còn vay ngân hàng ngày 0), để thấy ngay ảnh hưởng lên Cash Buffer và hiểu rằng "không ai cho người lạ vay tiền" là chi phí thật của việc chưa có lịch sử.
- AC1 *(viết lại, DEC-050/BR-036)*: Given tôi đang ở màn Cấu trúc Vốn lần đầu, When tôi nhập số vốn muốn huy động, Then hệ thống chặn mọi số vượt **1.000.000.000 VNĐ** (hoặc quy đổi PPP sang tiền tệ chức năng khác, không theo tỷ giá danh nghĩa) làm tổng vốn khởi điểm — đây là trần cứng, không có lựa chọn "vay thêm ngay" nào xuất hiện trên màn hình.
- AC2 *(viết lại, DEC-051/BR-037)*: Given tôi mở màn Cấu trúc Vốn, When xem các lựa chọn tài trợ, Then chỉ có đúng 2 ô khả dụng để chọn: **"Bootstrap (100% vốn tự có)"** và **"Gọi vốn Cổ phần (Equity Crowdfunding)"** (liên kết Epic E-19); ô **"Vay tín chấp"** và ô **"Vay thế chấp"** hiển thị ở trạng thái **KHÓA** (mờ, không bấm được), kèm tooltip giải thích rõ điều kiện mở khóa: "Vay tín chấp mở khi đạt G1 — xem BR-038" / "Vay thế chấp mở khi đạt G2 — xem BR-039"; không có ô "Vay ngân hàng ngày 0" nào tồn tại trên màn hình.
- AC3: Given tôi chọn gọi vốn cổ phần, When hoàn tất, Then hệ thống hiển thị ngay bảng mô phỏng "nếu công ty lãi X VND/tháng, cổ tức dự kiến cho nhà đầu tư là Y" trước khi ký.
- AC4 *(mới, DEC-052/Mục 2.3 Brief #04)*: Given tôi đã dùng hết Bootstrap/Equity và vẫn thiếu vốn lưu động ở G0, When tôi tìm lối thoát vốn khác, Then hệ thống hướng dẫn rõ "Vay ngang hàng từ người chơi khác (ARC-05)" là lối thoát hợp lệ duy nhất ngoài Equity ở giai đoạn G0 (liên kết US-038, mở sớm từ M2 — xem Mục 2.1 Scope Map v1.2), không gợi ý vay nóng ngân hàng (chưa khả dụng ở G0, xem BR-037).
- Priority: Must | Phụ thuộc: — | LO: Nhóm D (Chi phí cơ hội) | Module: M-19, M-37, M-39 (CreditScore gate)

**US-004 — Thiết kế layout 3D & tính hiệu quả luồng di chuyển**
Là ARC-01, tôi muốn đặt thiết bị trong không gian 3D và thấy ngay chỉ số quãng đường/hiệu suất, để tránh bố trí gây giảm năng suất giờ cao điểm.
- AC1: Given tôi di chuyển máy pha cà phê ra xa quầy thu ngân, When thả xuống, Then `LayoutEfficiencyScore` giảm hiển thị tức thì kèm số mét tăng thêm.
- AC2: Given layout chặn lối đi tối thiểu theo quy định an toàn, When đặt thiết bị, Then hệ thống từ chối đặt và hiển thị lý do bằng ngôn ngữ hiện tại của người chơi.
- Priority: Must | Phụ thuộc: — | LO: Nhóm C | Module: M-26, M-27

**US-005 — Tuyển dụng & thiết lập ca làm việc**
Là ARC-01, tôi muốn xem hồ sơ ứng viên và xếp ca Full-time/Part-time theo giờ vàng, để tối ưu chi phí nhân công trên doanh thu.
- AC1: Given tôi xếp 0 nhân viên vào giờ cao điểm đã biết trước (ví dụ 11:00–14:00), When tick giờ đó tới, Then hệ thống phát cảnh báo "Thiếu nhân sự giờ cao điểm" và mô phỏng tỷ lệ balk tăng.
- AC2: Given nhân viên Part-time làm việc, When tính lương kỳ lương, Then lương = giờ thực làm × đơn giá/giờ, có log chi tiết truy vết được tới từng ca.
- Priority: Must | Phụ thuộc: — | LO: Nhóm C | Module: M-17, M-18

**US-006 — Chọn nhà cung cấp & đàm phán DPO**
Là ARC-01, tôi muốn ký hợp đồng với nhà cung cấp (NPC hoặc người chơi ARC-04) chọn giữa giá vốn thấp/DPO ngắn và giá vốn cao/DPO dài, để quản trị CCC.
- AC1: Given hai lựa chọn nhà cung cấp hiển thị song song (giá, DPO, tỷ lệ hao hụt, chất lượng), When tôi chọn, Then hợp đồng cung ứng (SupplyAgreement) được tạo với đầy đủ điều khoản, không có điều khoản ẩn.
- AC2: Given hợp đồng đã ký có điều khoản phạt khi huỷ sớm, When tôi muốn huỷ trước thời hạn, Then hệ thống hiển thị số tiền phạt cụ thể trước khi xác nhận huỷ.
- Priority: Must | Phụ thuộc: — | LO: Nhóm B | Module: M-14, M-37

**US-007 — Thiết kế menu & định giá có phản hồi CM tức thì**
Là ARC-01, tôi muốn nhập giá bán và thấy ngay Lãi góp (CM) dự kiến và phản ứng tâm lý khách hàng khu vực.
- AC1: Given tôi đặt giá một món thấp hơn giá vốn + bao bì, When lưu, Then hệ thống hiển thị cảnh báo đỏ "CM âm: mỗi đơn bán ra đang lỗ {amount}" trước khi cho phép lưu (có thể ép lưu nhưng phải xác nhận 2 lần).
- AC2: Given tôi thay đổi giá, When xem lại, Then `%CM` và ước tính sản lượng mới (từ MNL demand model) hiển thị cùng màn hình, không cần mở màn khác.
- Priority: Must | Phụ thuộc: US-006 | LO: Nhóm A | Module: M-07

### 4.2. Epic E-06..E-11 — Vận hành, POS, Kho, App, Báo cáo

**US-008 — Giám sát hàng đợi thời gian thực**
Là ARC-01, tôi muốn quan sát hàng đợi 3D tại quầy để kịp điều chuyển nhân viên trước khi khách bỏ về (balk).
- AC1: Given hàng đợi vượt `L_tol`, When tick tiếp theo, Then UI hiển thị cảnh báo vàng tại trạm bị nghẽn kèm số khách đang chờ.
- AC2: Given tôi điều chuyển thêm 1 nhân viên vào trạm nghẽn, When xác nhận, Then thời gian chờ kỳ vọng giảm đơn điệu trong vòng 1 tick tiếp theo (theo Little's Law, M-10 §test).
- Priority: Must | Phụ thuộc: US-004, US-005 | LO: Nhóm A/C | Module: M-09, M-10

**US-009 — Đóng ca & đối soát két tiền**
Là ARC-01, tôi muốn đối chiếu tiền mặt thực thu tại két với báo cáo POS cuối ca, để phát hiện gian lận hoặc sai sót.
- AC1: Given tổng tiền trong két khác tổng giao dịch cash ghi nhận, When đóng ca, Then hệ thống hiển thị `CashDrawerVariance` khác 0 kèm gợi ý nguyên nhân (thiếu/thừa) và không tự động "làm tròn cho khớp".
- AC2: Given variance vượt ngưỡng cấu hình (ví dụ 2% doanh thu ca), When đóng ca, Then sự kiện được gắn cờ cho AI Director như một tín hiệu rủi ro nhân sự.
- Priority: Must | Phụ thuộc: US-008 | LO: Nhóm F | Module: M-12

**US-010 — Nhập hàng & theo dõi FIFO/hao hụt/hết hạn**
Là ARC-01, tôi muốn nhận hàng theo lô và để hệ thống tự xuất kho theo FIFO, để DIO phản ánh đúng thực tế.
- AC1: Given 2 lô nguyên liệu cùng SKU với ngày nhập khác nhau, When bán hàng trừ kho, Then lô nhập trước được xuất trước (FIFO), có thể truy vết lô nào đã dùng cho đơn nào.
- AC2: Given một lô nguyên liệu vượt hạn sử dụng, When tick ngày tới, Then lô đó tự động chuyển trạng thái Spoiled, trừ khỏi tồn kho khả dụng và ghi nhận `SpoilageIntent` vào P&L kỳ đó, không được bán.
- Priority: Must | Phụ thuộc: US-006 | LO: Nhóm B | Module: M-13

**US-011 — Xử lý đơn hàng qua App giao hàng & công nợ**
Là ARC-01, tôi muốn đơn hàng qua App được trừ hoa hồng đúng và ghi vào phải thu (AR) theo DSO đã thoả thuận.
- AC1: Given một đơn App giá gốc 50.000đ, hoa hồng 25%, When đơn hoàn tất, Then CM ghi nhận = giá bán thu về − (giá vốn + bao bì + hoa hồng), đúng công thức Mục 5.2.1 kịch bản gốc, có thể âm.
- AC2 *(sửa theo DEC-045)*: Given một đơn App có `SettlementDays = 12` theo hợp đồng kênh (**≈48 giờ thực**, Mục 0-ter), When đơn hoàn tất, Then hệ thống tạo `Receivable{dueAtTick = orderTick + 12×ticksPerDay, status = Open}` hiển thị trong `ReceivablesRM` với `aging` tính theo số ngày đã trôi qua kể từ `orderTick`; khi `currentTick ≥ dueAtTick` và chưa thu, `status` chuyển `Overdue` và được gắn cờ cho AI Director; khi thu tiền đúng hạn, `status` chuyển `Collected`, không có trạng thái trung gian "đã thu nhưng chưa cập nhật AR".
- Priority: Must | Phụ thuộc: US-007 | LO: Nhóm B | Module: M-16 (liên kết `M-15`/`M-16` theo DEC-045)

**US-012 — Báo cáo Daily POS**
Là ARC-01, tôi muốn xem báo cáo ngày (doanh thu, số đơn, AOV, tiền mặt thực thu, hao hụt) ngay khi đóng sổ.
- AC1: Given ngày game đã đóng sổ, When mở Daily POS report, Then mọi số liệu drill-down được tới từng bút toán (`JournalEntry`) gốc.
- AC2: Given không có giao dịch trong ngày, When mở báo cáo, Then hiển thị rõ "0 đơn hàng" thay vì lỗi hoặc màn trống không giải thích.
- AC3 *(mới, DEC-045)*: Given có `Receivable`/`Payable` đang mở trong ngày, When mở báo cáo, Then các khoản này hiển thị theo đúng cấu trúc `PayablesRM`/`ReceivablesRM` (có `aging`, `dueAtTick`, `status`), không chỉ số dư cuối kỳ.
- Priority: Must | Phụ thuộc: US-009, US-010, US-011 | LO: Nhóm F | Module: M-21

**US-013 — Báo cáo Weekly Working Capital & Unit Economics**
Là ARC-01, tôi muốn xem DIO/DSO/DPO/CAC hàng tuần để điều chỉnh tồn kho và ngân sách quảng cáo.
- AC1: Given dữ liệu 7 ngày game, When mở báo cáo tuần, Then CCC = DIO + DSO − DPO hiển thị kèm công thức từng thành phần (không chỉ con số cuối).
- AC2: Given CAC tăng vượt 20% so với tuần trước, When mở báo cáo, Then hệ thống tự gắn cảnh báo kèm liên kết tới What-If Simulator để thử giảm ngân sách quảng cáo.
- AC3 *(mới, DEC-045)*: Given DIO/DSO/DPO được tính từ `Payable[]`/`Receivable[]` thật, When mở báo cáo tuần, Then bảng chi tiết AR/AP đi kèm hiển thị `aging` theo `PayablesRM`/`ReceivablesRM`, cho phép drill-down tới từng khoản quá hạn.
- Priority: Must | Phụ thuộc: US-012 | LO: Nhóm B | Module: M-20, M-21

**US-014 — Báo cáo Monthly P&L & Chi phí cơ hội**
Là ARC-01, tôi muốn xem P&L tháng kèm Lợi nhuận Kinh tế (EP) sau khi trừ Chi phí cơ hội, để biết tôi có đang "tự mua một công việc lương thấp" không.
- AC1: Given lợi nhuận kế toán dương nhưng EP âm, When mở báo cáo tháng, Then hệ thống hiển thị rõ 2 số riêng biệt và dòng giải thích "Bạn đang lỗ kinh tế thực sự" bằng key đã dịch theo locale.
- AC2: Given người chơi bấm "Giải phẫu Dòng tiền & Cơ hội", When mở, Then từng bước công thức CM→BEP→EP hiện ra có số thật của công ty, không phải văn bản chung.
- AC3 *(mới, DEC-045)*: Given công ty có AR/AP đang mở cuối tháng, When mở báo cáo P&L tháng, Then dòng AR/AP hiển thị theo cấu trúc `PayablesRM`/`ReceivablesRM` có `aging`, không gộp thành 1 số dư cuối kỳ duy nhất.
- Priority: Must | Phụ thuộc: US-013 | LO: Nhóm D | Module: M-20, M-21, M-24

**US-015 — Báo cáo Quarterly Cash Flow & ROIC vs WACC**
Là ARC-01, tôi muốn xem FCF, Burn Multiple, ROIC so với WACC mỗi quý để quyết định chia cổ tức hay mở rộng.
- AC1: Given ROIC < WACC trong 2 quý liên tiếp, When mở báo cáo, Then hệ thống đề xuất (không tự ép) các hành động: pivot, giữ nguyên quy mô, hoặc thanh lý — kèm số liệu minh chứng.
- AC2: Given người chơi có cổ đông (ARC-02), When tới kỳ chia cổ tức theo hợp đồng góp vốn, Then hệ thống tự tính và đề xuất khoản chia dựa trên chính sách đã ký, chờ xác nhận chi trả.
- AC3 *(mới, DEC-045)*: Given báo cáo quý có AR/AP ảnh hưởng tới FCF, When mở báo cáo, Then các khoản AR/AP liên quan hiển thị theo `PayablesRM`/`ReceivablesRM` có `aging`, nhất quán với US-012/013/014.
- Priority: Must | Phụ thuộc: US-014 | LO: Nhóm D | Module: M-20, M-21

**US-016 — What-If Simulator**
Là ARC-01, tôi muốn thử một giả định (tăng giá 10%, thêm 1 nhân viên...) trong sandbox trước khi áp dụng thật.
- AC1: Given tôi chạy mô phỏng N ngày với giả định X, When kết thúc, Then kết quả P&L/CF dự phóng hiển thị kèm delta so với kịch bản "không đổi gì", và state thật của công ty không bị ảnh hưởng (hash trước/sau bằng nhau).
- AC2: Given giả định vượt năng lực phục vụ hiện tại (ví dụ tăng giá để tăng sản lượng vượt công suất barista), When xem kết quả, Then cảnh báo nghẽn năng lực hiển thị kèm mô phỏng hàng đợi, không chỉ con số doanh thu lý thuyết.
- Priority: Must | Phụ thuộc: US-014 | LO: Nhóm F | Module: M-25

**US-017 — Post-Mortem Analyzer (chuẩn 6 phần)**
Là ARC-01, tôi muốn sau mỗi quyết định lớn nhận được một báo cáo giải phẫu bằng số thật, để hiểu rõ nguyên nhân thắng/thua.
- AC1: Given tôi chọn một trong các nhánh của một dilemma do AI Director đưa ra, When hết chu kỳ đánh giá, Then Post-Mortem hiển thị đủ 6 phần theo khung chuẩn của `02_learning_design_spec.md` §6.2, dùng số liệu thật từ ledger kỳ đó.
- AC2: Given người chơi chọn nhánh thua, When mở Post-Mortem, Then báo cáo có so sánh với nhánh không chọn (qua replay sandbox M-25), không chỉ nói "bạn sai" mà chỉ rõ công thức.
- Priority: Must | Phụ thuộc: US-016 | LO: xuyên nhóm | Module: M-24

**US-018 — AI Director chọn biến cố theo trạng thái**
Là người chơi, tôi muốn gặp các tình huống tiến thoái lưỡng nan phù hợp với tình trạng tài chính hiện tại của tôi, không phải ngẫu nhiên vô nghĩa.
- AC1: Given công ty của tôi có Cash Runway < 1 tháng, When AI Director chọn biến cố, Then nhóm biến cố liên quan thanh khoản được ưu tiên trọng số cao hơn nhóm biến cố mở rộng.
- AC2: Given cùng seed thế giới, When chạy lại từ đầu với cùng hành động người chơi, Then chuỗi biến cố xuất hiện giống nhau (determinism — phục vụ QA).
- Priority: Must | Phụ thuộc: — | LO: xuyên nhóm | Module: M-23

### 4.3. Epic E-15..E-16 — Vay vốn, Phá sản & Thanh lý

**US-019 — Vay ngân hàng có lịch trả gốc + lãi**
Là ARC-01 **đã đạt G1 (vay tín chấp) hoặc G2 (vay thế chấp)** (không khả dụng ở G0 — xem US-003 AC2, BR-037), tôi muốn vay vốn với lịch trả gốc đều + lãi trên dư nợ giảm dần, để hiểu áp lực dòng tiền ra cố định hàng tháng.
- AC0 *(mới, DEC-051/052/BR-037)*: Given công ty tôi đang ở G0 (chưa đạt điều kiện BR-038/BR-039), When tôi mở màn Vay ngân hàng, Then hệ thống chặn hoàn toàn (không hiển thị form vay), chỉ hiển thị thông báo điều kiện mở khóa và liên kết tới US-081/US-082.
- AC1: Given khoản vay 300.000.000đ, lãi 13%/năm, 24 tháng (tháng = 30 ngày game, ≈ 5 ngày thực theo DEC-056/057), When xem lịch trả nợ, Then bảng amortization hiển thị khớp đến từng đồng với công thức dư nợ giảm dần.
- AC2: Given tôi trả nợ trước hạn, When xác nhận, Then lãi được tính lại chỉ trên số ngày thực còn dư nợ, không thu lãi của kỳ chưa phát sinh.
- Priority: Must | Phụ thuộc: — | LO: Nhóm D | Module: M-19

**US-020 — Kích hoạt vay nóng khi mất thanh khoản**
Là ARC-01 đang trong giai đoạn Illiquidity, tôi muốn vay nóng lãi suất cao để cầm cự trong 7 ngày ân hạn.
- AC1 *(sửa theo DEC-045, cập nhật v1.2 theo DEC-051/052)*: Given hàng đợi `Payable[]` của công ty có ít nhất 1 khoản với `status = Overdue` (sinh từ `PayableSystem`/M-15 theo đúng `DPO` đã ký, không phải một cờ trừu tượng) và `CashBalance = 0`, When hệ thống kiểm tra mỗi tick, Then trạng thái `Illiquidity` được công bố kèm danh sách chính xác các `Payable` quá hạn gây ra nó (drill-down được), và tôi có 7 ngày game (≈28 giờ thực, DEC-056/057) để chọn 1 trong các hành động: vay nóng (**chỉ khả dụng nếu công ty đã ở G1/G2** — BR-038/039; nếu còn G0, hành động này bị ẩn), vay ngang hàng từ người chơi khác (ARC-05, US-038 — lối thoát hợp lệ ở G0), bán tháo tồn kho giảm giá, kêu gọi cổ đông bơm tiền.
- AC2: Given hết 7 ngày ân hạn mà vẫn chưa thanh toán được, When tick ngày thứ 8, Then trạng thái tự động chuyển Default, không cần xác nhận thêm từ người chơi.
- Priority: Must | Phụ thuộc: US-019 | LO: Nhóm B | Module: M-22

**US-021 — Giai đoạn Default & gián đoạn vận hành**
Là người chơi ở Default, tôi cần thấy rõ hệ quả: nhân viên đình công, nhà cung cấp ngừng giao hàng, kho lạnh hỏng.
- AC1 *(bổ sung nguồn dữ liệu, DEC-045)*: Given Default được công bố (kích hoạt từ hàng đợi `Payable[]` quá hạn thật của M-15, không phải cờ trừu tượng), When tick tiếp theo, Then tất cả `SupplyAgreement` đang active chuyển trạng thái Suspended, nhân viên có `Loyalty` thấp rời vị trí trong không gian 3D.
- AC2: Given Default kéo dài quá X ngày không khắc phục (X do Economic Expert chốt), When ngưỡng đạt, Then hệ thống chuyển sang Liquidation tự động.
- Priority: Must | Phụ thuộc: US-020 | LO: Nhóm B | Module: M-22

**US-022 — Thanh lý tài sản & vết nhơ tín dụng**
Là người chơi bị Liquidation, tôi cần thấy tài sản của tôi lên sàn đấu giá 3D và Credit Score giảm mạnh.
- AC1: Given Liquidation được kích hoạt, When quy trình chạy, Then toàn bộ thiết bị/mặt bằng được đưa vào `LeaseAuction`/`MarketListing` với giá khởi điểm 20–30% giá trị ban đầu (giá trị cụ thể do Chuyên gia Kinh tế chốt).
- AC2: Given thanh lý hoàn tất, When xem hồ sơ, Then `CreditScore` giảm theo công thức đã định, và tôi chỉ có thể khởi nghiệp lại sau khi tích lũy đủ vốn làm thuê tối thiểu (ngưỡng cấu hình).
- Priority: Must | Phụ thuộc: US-021 | LO: Nhóm D/F | Module: M-22, M-39

### 4.4. Epic E-17/E-33 — Cài đặt, ngôn ngữ

**US-023 — Chọn ngôn ngữ ở onboarding lần đầu**
Là người chơi mới, tôi muốn chọn vi-VN hoặc en-US ngay ở màn onboarding, với lựa chọn mặc định hợp lý.
- AC1: Given hệ điều hành của thiết bị là tiếng Việt hoặc tiếng Anh, When mở game lần đầu, Then locale mặc định tự chọn theo hệ điều hành; nếu hệ điều hành là ngôn ngữ khác, mặc định là en-US (DEC-030).
- AC2: Given người chơi chọn một locale ở onboarding, When xác nhận, Then toàn bộ UI tiếp theo (bao gồm chính màn onboarding) hiển thị đúng locale đó ngay, không cần khởi động lại.
- Priority: Must | Phụ thuộc: — | LO: — | Module: i18n layer

**US-024 — Chuyển đổi ngôn ngữ tức thì trong Settings**
Là người chơi đang chơi, tôi muốn đổi ngôn ngữ bất kỳ lúc nào mà không mất tiến trình hoặc phải tải lại.
- AC1: Given tôi đang mở màn báo cáo P&L bằng tiếng Việt, When tôi đổi sang en-US trong Settings, Then toàn bộ chuỗi hiển thị (bao gồm cả màn đang mở) chuyển ngay sang tiếng Anh trong cùng 1 tick render, dữ liệu số không đổi.
- AC2: Given một microcopy giáo dục chưa có bản dịch tiếng Anh hoàn chỉnh, When đổi ngôn ngữ, Then hệ thống hiển thị fallback về locale mặc định của hệ thống (không hiển thị key thô như `pm.section3.title`).
- Priority: Must | Phụ thuộc: US-023 | LO: — | Module: i18n layer

**US-025 — Không trộn ngôn ngữ trên một màn hình**
Là người chơi, tôi không muốn thấy một màn hình vừa có tiếng Việt vừa có tiếng Anh (trừ UGC và thuật ngữ viết tắt).
- AC1: Given một màn hình bất kỳ không chứa UGC, When QA quét toàn bộ chuỗi hiển thị, Then 100% chuỗi hệ thống thuộc đúng 1 locale đang chọn, trừ các mã viết tắt CM/BEP/CCC/DIO/DSO/DPO giữ nguyên theo DEC-035.
- AC2: Given tên công ty do người chơi đặt bằng tiếng Việt, When người chơi khác xem với locale en-US, Then tên công ty hiển thị nguyên văn (UGC không dịch).
- Priority: Must | Phụ thuộc: US-024 | LO: — | Module: i18n layer, M-30

### 4.5. Epic E-18 — Contract Engine

**US-026 — Soạn hợp đồng từ mẫu**
Là người chơi, tôi muốn soạn một hợp đồng (thuê mặt bằng/cung ứng/lao động/vay có bảo đảm/góp vốn/nhượng quyền/quảng bá hiệu suất) từ mẫu có cấu trúc, để không bỏ sót điều khoản quan trọng.
- AC1: Given tôi chọn loại hợp đồng, When mở trình soạn, Then form hiển thị đủ các trường bắt buộc theo Brief #01 §4 (các bên, đối tượng, thời hạn, giá/phí, kỳ thanh toán, điều kiện kích hoạt/chấm dứt, điều khoản phạt, cơ chế cưỡng chế, quyền thông tin).
- AC2: Given tôi bỏ trống một trường bắt buộc, When bấm gửi đề xuất, Then hệ thống chặn gửi và chỉ rõ trường còn thiếu.
- Priority: Must | Phụ thuộc: — | LO: Nhóm hợp đồng (02_learning_design_spec §17) | Module: M-37

**US-027 — Đàm phán điều khoản qua nhiều vòng**
Là 2 người chơi, chúng tôi muốn gửi qua lại các phiên bản sửa đổi của hợp đồng trước khi ký, để mô phỏng đàm phán thật.
- AC1: Given một bên gửi bản sửa đổi, When bên kia mở, Then hệ thống hiển thị diff rõ ràng giữa bản cũ và bản mới (trường nào thay đổi, tăng/giảm bao nhiêu).
- AC2: Given quá 7 ngày game (**≈28 giờ thực**, Mục 0-ter) không có phản hồi từ cả hai bên, When ngưỡng đạt, Then đề xuất tự chuyển Expired.
- Priority: Must | Phụ thuộc: US-026 | LO: Nhóm hợp đồng | Module: M-37

**US-028 — Cảnh báo điều khoản rủi ro trước khi ký**
Là người chơi sắp ký, tôi muốn được cảnh báo nếu hợp đồng chứa điều khoản có thể bị bên mạnh hơn lạm dụng.
- AC1: Given hợp đồng chứa một điều khoản thuộc Thư viện 18 điều khoản bẫy (sở hữu bởi Giảng viên, `02_learning_design_spec.md` §17.4), When mở màn xem trước khi ký, Then điều khoản đó được highlight đỏ kèm diễn giải hậu quả bằng số (ví dụ "Nếu tỷ giá tăng 10%, bạn trả thêm X").
- AC2: Given người chơi vẫn muốn ký sau cảnh báo, When xác nhận ký, Then hệ thống ghi nhận "đã cảnh báo, người chơi tự quyết" vào log — không chặn quyền tự do giao dịch, chỉ đảm bảo đã được thông báo (nguyên tắc Brief #01 §4).
- Priority: Must | Phụ thuộc: US-026 | LO: Nhóm hợp đồng | Module: M-37

**US-029 — Ký hợp đồng & chuyển tiền/cổ phần nguyên tử**
Là 2 bên đã đồng thuận, chúng tôi muốn việc ký hợp đồng và chuyển tiền/cổ phần diễn ra đồng thời, không có trạng thái "đã chuyển tiền nhưng chưa nhận được gì".
- AC1 *(giới hạn MVP, BR-035/REQ-TL-01)*: Given cả hai bên xác nhận ký **và cùng `shardId`** (tới M4 — ContractEngine M-37 không atomic giữa 2 company ở 2 shard khác nhau), When server xử lý, Then giao dịch chuyển tiền/cổ phần hoàn tất nguyên tử (atomic) — không tồn tại trạng thái trung gian nếu tiến trình bị gián đoạn (kill giữa transaction phải rollback hoàn toàn); nếu 2 bên khác shard, hệ thống chặn ký ở bước đề xuất (US-026) và hiển thị lý do, không để lọt tới bước ký.
- AC2: Given một bên mất kết nối giữa lúc ký, When họ kết nối lại trong 120 giây, Then session khôi phục đúng trạng thái, không tạo ra hợp đồng "treo".
- Priority: Must | Phụ thuộc: US-028 | LO: Nhóm hợp đồng | Module: M-37, M-36

**US-030 — Cưỡng chế thực hiện hợp đồng (escrow/auto-debit/penalty)**
Là bên bị vi phạm, tôi muốn hệ thống tự cưỡng chế theo điều khoản đã ký, không phải chờ "thiện chí" của đối tác.
- AC1: Given hợp đồng có điều khoản ký quỹ (escrow) và bên vay không trả đúng hạn, When đến ngày đến hạn, Then hệ thống tự trừ từ escrow trước, chỉ tạo `Dispute` nếu escrow không đủ.
- AC2: Given vi phạm được xác nhận, When xử lý, Then `ReputationScore`/`CreditScore` của bên vi phạm giảm theo công thức đã định, công khai trong hồ sơ.
- Priority: Must | Phụ thuộc: US-029 | LO: Nhóm hợp đồng/Đạo đức | Module: M-37, M-39

**US-031 — Chấm dứt hợp đồng (đúng hạn, trước hạn có phạt, do vi phạm)**
Là người chơi, tôi muốn 3 đường chấm dứt hợp đồng rõ ràng: hết hạn tự nhiên, chấm dứt trước hạn có phạt theo thỏa thuận, chấm dứt do vi phạm nghiêm trọng.
- AC1: Given hợp đồng tới ngày hết hạn tự nhiên, When tick ngày đó, Then hợp đồng chuyển `Completed`, không có phạt, cả hai bên nhận thông báo trước 7 ngày game (**≈28 giờ thực**, Mục 0-ter — chú ý: thông báo đến nhanh hơn trực giác vì đây là giờ game, không phải giờ thực).
- AC2: Given một bên chủ động chấm dứt trước hạn không do vi phạm của bên kia, When xác nhận, Then phạt vi phạm (nếu có điều khoản) được trừ tự động từ escrow/tài khoản theo đúng số đã ghi trong hợp đồng.
- Priority: Must | Phụ thuộc: US-030 | LO: Nhóm hợp đồng | Module: M-37

**US-032 — Người chơi bỏ game giữa hợp đồng dài hạn**
Là hệ thống, tôi cần NPC tiếp quản vị thế của người chơi đã rời game để các hợp đồng liên quan không sụp đổ vô lý.
- AC1: Given một người chơi không đăng nhập quá X ngày game (ngưỡng do Economic Expert/Tech Lead chốt), When ngưỡng đạt, Then `NpcFillDirector` tiếp quản các hợp đồng đang active của họ theo đúng điều khoản (RISK-M08).
- AC2: Given người chơi quay lại sau khi NPC đã tiếp quản, When đăng nhập, Then họ nhận lại quyền kiểm soát với báo cáo đầy đủ những gì NPC đã làm trong thời gian tiếp quản.
- Priority: Should | Phụ thuộc: US-031 | LO: — | Module: M-41, M-37

### 4.6. Epic E-19 — Sàn gọi vốn & cap table

**US-033 — Đăng bản kế hoạch kinh doanh lên sàn gọi vốn**
Là ARC-01 cần vốn, tôi muốn đăng mô hình kinh doanh kèm báo cáo đã "kiểm toán" để thu hút nhà đầu tư.
- AC1: Given tôi đăng bản gọi vốn, When nhà đầu tư xem, Then báo cáo hiển thị là `AuditedStatement`/`PublicAuditedReportRM` lấy trực tiếp từ ledger thật, không phải số tôi tự nhập tay (chống làm giả theo M-45).
- AC2: Given tôi chưa đạt ngưỡng uy tín tối thiểu (RISK-M03), When đăng bản gọi vốn trên X tỷ, Then hệ thống chặn và yêu cầu tích lũy Trust Score trước.
- AC3 *(mới, DEC-040/BR-028)*: Given công ty của tôi đang trong 180 ngày game đầu kể từ `openedAtTick` của `Store` đầu tiên, When một nhà đầu tư mở màn xem bản gọi vốn của tôi, Then hệ thống hiển thị banner không thể tắt vĩnh viễn "Giai đoạn Sinh tồn Tối thiểu — vốn góp vào Quỹ Mở rộng (`ExpansionFund`), giải ngân tự động vào ngày {180 − soNgayDaTrai}" phía trên nút "Đề xuất góp vốn", và nhà đầu tư phải tick xác nhận đã đọc trước khi gửi đề xuất.
- Priority: Must | Phụ thuộc: US-022 (hồ sơ uy tín), US-012..015 (có báo cáo để công khai) | LO: ARC-02 (02_learning_design_spec §16.2) | Module: M-37, M-45

**US-034 — Due diligence trước khi góp vốn**
Là nhà đầu tư (ARC-02), tôi muốn xem checklist thẩm định 7 khối trước khi quyết định góp vốn, để không rơi vào thương vụ xấu.
- AC1: Given tôi mở checklist thẩm định của một công ty, When xem, Then mỗi khối (ví dụ dòng tiền, công nợ, tập trung khách hàng) hiển thị dữ liệu thật kèm mức độ tin cậy (đã kiểm toán / tự công bố / chưa xác thực).
- AC2: Given công ty mục tiêu có dấu hiệu "làm đẹp số liệu" thuộc Thư viện 10 thủ thuật (Giảng viên sở hữu), When hệ thống phát hiện mẫu bất thường (ví dụ doanh thu tăng đột biến đúng trước ngày đăng gọi vốn), Then cảnh báo gợi ý xuất hiện, không tự động từ chối.
- Priority: Must | Phụ thuộc: US-033 | LO: ARC-02, Due Diligence | Module: M-45, M-39

**US-035 — Ký hợp đồng góp vốn cổ phần & cập nhật Cap Table**
Là 2 bên đã thỏa thuận, chúng tôi muốn ký hợp đồng góp vốn và thấy Cap Table cập nhật ngay.
- AC1: Given hợp đồng góp vốn 30% lấy 500.000.000đ được ký, When xác nhận, Then `CapTable` của công ty cập nhật thêm 1 `ShareTransaction`, tổng tỷ lệ sở hữu luôn bằng 100%.
- AC2: Given nhà đầu tư ở quốc gia khác với tiền tệ chức năng khác, When ký, Then hợp đồng ghi rõ tỷ giá quy đổi áp dụng tại ngày góp vốn (liên kết Epic E-29).
- AC3 *(mới, DEC-040/BR-028)*: Given hợp đồng góp vốn được ký trong giai đoạn khóa 180 ngày, When `ShareTransaction` được tạo, Then toàn bộ số tiền góp vốn được ghi vào `ExpansionFund.balance` (sub-ledger riêng, `lockedUntilTick = openedAtTick + 259200 tick`), không cộng vào `CashOperating` của công ty; Cap Table vẫn cập nhật tỷ lệ sở hữu ngay (không trì hoãn quyền cổ phần, chỉ trì hoãn quyền sử dụng tiền).
- AC4 *(mới, BR-035/REQ-TL-01)*: Given từ M3 đến hết M4, When bên góp vốn và công ty nhận vốn ở 2 `shardId` khác nhau, Then hệ thống chặn `ProposeContract`/`SignContract` và hiển thị "Chưa hỗ trợ góp vốn xuyên server ở giai đoạn này"; giao dịch xuyên shard chỉ mở lại ở Phase 2 khi ContractEngine hỗ trợ saga/compensating transaction (REQ-TL-01).
- Priority: Must | Phụ thuộc: US-034 | LO: ARC-02 | Module: M-37, M-06

**US-036 — Chia cổ tức định kỳ theo chính sách đã ký**
Là cổ đông, tôi muốn nhận cổ tức tự động theo đúng tỷ lệ và kỳ hạn đã thỏa thuận, không phải xin.
- AC1: Given tới kỳ chia cổ tức và công ty có lãi phân phối được, When hệ thống đóng sổ kỳ đó, Then `Dividend` được tính và đề xuất theo đúng tỷ lệ cổ phần trong `CapTable`.
- AC2: Given công ty lỗ trong kỳ, When tới kỳ chia cổ tức, Then hệ thống không tạo khoản chia, hiển thị lý do rõ ràng cho cổ đông (không có cổ tức giả từ vốn).
- Priority: Must | Phụ thuộc: US-035 | LO: ARC-02 | Module: M-37, M-20

**US-037 — Giám sát cổ đông & quyền xem báo cáo đối tác**
Là cổ đông, tôi muốn có quyền xem báo cáo tài chính của công ty tôi góp vốn theo đúng tần suất đã ký, không hơn không kém.
- AC1: Given hợp đồng ghi quyền xem báo cáo hàng tháng, When cổ đông mở màn báo cáo đối tác, Then chỉ các báo cáo tới hết kỳ gần nhất hiển thị, không có quyền xem báo cáo thời gian thực nếu không được cấp.
- AC2: Given chủ công ty thu hồi quyền xem ngoài hợp đồng đã ký, When cổ đông cố mở báo cáo, Then hệ thống từ chối và đây được ghi nhận là vi phạm hợp đồng (liên kết US-030).
- Priority: Must | Phụ thuộc: US-035 | LO: ARC-02 | Module: M-45, M-37

### 4.7. Epic E-20 — Cho vay ngang hàng (P2P)

**US-038 — Đề xuất khoản vay có tài sản bảo đảm**
Là người cần vốn, tôi muốn đề xuất vay từ người chơi khác (ARC-05) với tài sản bảo đảm, để có lãi suất tốt hơn vay nóng.
- AC1: Given tôi đề xuất vay 200.000.000đ có bảo đảm bằng thiết bị trị giá 250.000.000đ, When bên vay (lender) duyệt, Then `Collateral` được khóa (không thể bán/thanh lý) trong suốt thời hạn vay.
- AC2: Given tài sản bảo đảm được định giá bởi hệ thống thấp hơn giá trị người vay khai báo, When đề xuất, Then giá trị dùng để tính hạn mức vay là giá trị hệ thống định giá, không phải giá khai báo.
- AC3 *(mới, BR-035/REQ-TL-01)*: Given từ M3 đến hết M4, When người vay và người cho vay (lender) ở 2 `shardId` khác nhau, Then hệ thống chặn đề xuất `PeerLoan` xuyên shard, hiển thị lý do kỹ thuật và hoãn sang Phase 2.
- Priority: Should | Phụ thuộc: US-026 | LO: ARC-05 | Module: M-37, M-19

**US-039 — Xử lý vỡ nợ khoản vay ngang hàng**
Là người cho vay, khi người vay vỡ nợ, tôi muốn thu hồi qua tài sản bảo đảm theo đúng cơ chế, không phải "mất trắng và kiện bằng chat".
- AC1: Given người vay không trả đúng hạn và hết 7 ngày ân hạn, When ngưỡng đạt, Then `Collateral` tự động chuyển sang `LeaseAuction`/`MarketListing` để thanh lý, số tiền thu được trả cho người cho vay tới mức dư nợ còn lại, phần dư (nếu có) trả lại người vay.
- AC2: Given giá thanh lý tài sản bảo đảm không đủ trả hết dư nợ, When xử lý xong, Then phần thiếu được ghi vào `Default` và ảnh hưởng `CreditScore` người vay, người cho vay không được truy đòi thêm ngoài tài sản bảo đảm (giới hạn trách nhiệm rõ ràng).
- Priority: Should | Phụ thuộc: US-038 | LO: ARC-05 | Module: M-37, M-39, M-22

### 4.8. Epic E-21 — Sàn mặt bằng & đấu giá

**US-040 — Niêm yết mặt bằng cho thuê (ARC-03)**
Là chủ nhà, tôi muốn niêm yết mặt bằng trống với mức giá đề xuất, để thu hút người chơi ARC-01 thuê.
- AC1: Given tôi niêm yết với giá cao hơn 150% giá neo khu vực, When niêm yết, Then hệ thống hiển thị cảnh báo "khả năng có khách thuê thấp" kèm tỷ lệ lấp đầy lịch sử của khu vực tương tự.
- AC2: Given mặt bằng đang có người thuê, When tôi cố niêm yết lại, Then hệ thống chặn và chỉ cho đặt lịch đấu giá sau ngày hết hạn hợp đồng hiện tại.
- Priority: Must | Phụ thuộc: — | LO: ARC-03 | Module: M-38

**US-041 — Đấu giá mặt bằng khi hợp đồng cũ hết hạn**
Là hệ thống, khi một hợp đồng thuê sắp hết hạn, tôi muốn mở đấu giá công khai để người thuê cũ và đối thủ cạnh tranh công bằng.
- AC1 *(viết lại theo DEC-042/BR-030)*: Given hợp đồng thuê hiện tại còn đúng 30 ngày game (**≈5 ngày thực**, Mục 0-ter) và có điều khoản quyền ưu tiên gia hạn, When ngưỡng 30 ngày đạt, Then hệ thống gửi thông báo cho người thuê hiện tại kèm cửa sổ 7 ngày game (**≈28 giờ thực**) để xác nhận `RenewalIntentDeclared = Yes/No`; sau 7 ngày không phản hồi, hệ thống tự ghi `RenewalIntentDeclared = No` và khóa trường này (immutable) cho kỳ đấu giá hiện tại.
- AC2: Given đấu giá công khai mở và có người trả giá cao hơn 30% người thuê hiện tại, When đấu giá kết thúc, Then người trả giá cao nhất thắng tạm thời (chờ xử lý quyền khớp giá ở AC3), đúng cơ chế "thâu tóm mặt bằng" ở kịch bản gốc §7.3.4.
- AC3 *(mới, DEC-042/BR-030)*: Given đấu giá công khai đã kết thúc với giá thắng P_win, When hệ thống xử lý kết quả, Then nếu `RenewalIntentDeclared = Yes` của người thuê cũ, họ nhận được một cửa sổ 24 giờ game (**≈4 giờ thực**, Mục 0-ter) để khớp đúng P_win (không có chiết khấu); nếu khớp, họ giữ mặt bằng và người thắng đấu giá được hoàn lại toàn bộ tiền đặt cọc đấu giá; nếu không khớp hoặc `RenewalIntentDeclared = No`, mặt bằng chuyển cho người thắng đấu giá theo đúng BR-016, người thuê cũ nhận thông báo trước X ngày để di dời. *(UI phải nhắc rõ các mốc giờ thực này — US-041 chạy nhanh hơn trực giác "24h = 1 ngày" quen thuộc vì đây là giờ GAME, không phải giờ thực; xem cảnh báo DEC-056/057 Mục 3.3 Brief #04)*
- Priority: Must | Phụ thuộc: US-040 | LO: ARC-03, cạnh tranh | Module: M-38

**US-042 — Mua đứt quyền sở hữu mặt bằng**
Là người thuê có FCF tích lũy đủ lớn, tôi muốn mua đứt bất động sản để biến chi phí thuê thành tài sản cố định bền vững.
- AC1: Given chủ nhà đồng ý bán, When giao dịch hoàn tất, Then `Lease` chuyển thành quyền sở hữu, không còn `Rent` hàng tháng, tài sản được ghi nhận vào `FA_gross` của công ty mua.
- AC2: Given tôi không đủ tiền mặt nhưng muốn vay để mua, When đề xuất, Then luồng này liên kết với US-019 (vay ngân hàng) với tài sản mua làm bảo đảm.
- Priority: Could | Phụ thuộc: US-041 | LO: ARC-03 | Module: M-38, M-19

**US-043 — Chống thâu tóm: quyền ưu tiên gia hạn & hợp đồng dài hạn**
Là người thuê lâu năm, tôi muốn ký hợp đồng dài hạn (3–5 năm) có điều khoản ưu tiên gia hạn, để tự bảo vệ trước đối thủ trả giá cao.
- AC1: Given hợp đồng có điều khoản ưu tiên gia hạn, When đấu giá công khai diễn ra (US-041), Then người thuê hiện tại được quyền khớp giá thắng cuối cùng trong cửa sổ 24 giờ game sau khi đấu giá kết thúc (không biết giá trước khi đấu giá mở) theo đúng thứ tự BR-030.
- AC2 *(bổ sung, DEC-042/BR-030)*: Given người thuê không đăng ký `RenewalIntentDeclared = Yes` trong cửa sổ 7 ngày game kể từ thông báo T-30 ngày, When hết hạn cửa sổ đăng ký, Then quyền ưu tiên tự động mất vĩnh viễn cho kỳ đấu giá này, đấu giá tiếp tục bình thường.
- Priority: Should | Phụ thuộc: US-041 | LO: ARC-03, cạnh tranh | Module: M-38, M-37

### 4.9. Epic E-22/E-23 — Lao động & nguyên liệu liên-company

**US-044 — Săn đầu người (talent poaching) & phòng vệ bằng SOP**
Là đối thủ, tôi muốn tiếp cận nhân viên giỏi của người chơi khác và đề nghị lương cao hơn.
- AC1: Given tôi đề nghị lương cao hơn 35% cho một nhân viên chủ chốt của đối thủ, When nhân viên đó đánh giá đề nghị (dựa trên Loyalty + chênh lệch lương), Then xác suất rời việc tăng theo công thức đã định, không phải chắc chắn 100%.
- AC2: Given người chủ cũ đã đầu tư SOP chuẩn hóa (profile `StaffSOPLevel` cao), When nhân viên mới vào thay thế, Then năng suất ban đầu của nhân viên mới đạt tối thiểu 85% baseline, giảm thiệt hại khi mất người (kịch bản gốc §7.3.2).
- Priority: Should | Phụ thuộc: US-005 | LO: ARC-01 cạnh tranh | Module: M-38, M-17

**US-045 — Liên minh thu mua (Purchasing Alliance)**
Là nhiều người chơi ARC-01 độc lập, chúng tôi muốn gộp đơn đặt hàng để đạt bậc giá rẻ hơn.
- AC1: Given 5 người chơi tham gia liên minh đặt chung 1 lô nguyên liệu, When tổng khối lượng vượt ngưỡng bậc giá, Then giá vốn áp dụng cho tất cả thành viên giảm theo đúng bậc đã công bố trước khi đặt (minh bạch giá trước khi cam kết).
- AC2: Given một thành viên rút khỏi liên minh sau khi đã cam kết khối lượng, When rút, Then hệ thống tính lại bậc giá cho các thành viên còn lại và thông báo rõ nếu bậc giá bị tụt xuống mức thấp hơn.
- Priority: Should | Phụ thuộc: US-006 | LO: Nhóm B, kinh tế quy mô | Module: M-38, M-14

### 4.10. Epic E-24..E-27 — Nhượng quyền, uy tín, review, đấu giá thanh lý

**US-046 — Bán nhượng quyền (franchise)** *(v1.1: xem Epic E-34 Mục 4.23 cho phân rã đầy đủ 3 cơ chế kinh tế — Fee-only/Equity/One-time Buyout; US-046 giữ lại như story tổng quát/giới thiệu tính năng, AC chi tiết theo từng cơ chế nằm ở US-072..080)*
Là chủ thương hiệu đã chứng minh mô hình, tôi muốn bán công thức/SOP/thương hiệu cho người chơi khác, thu phí ban đầu và phí hàng tháng theo doanh thu.
- AC1: Given tôi đăng gói nhượng quyền, When người chơi khác mua, Then `FranchiseAgreement` ghi rõ phí ban đầu, % doanh thu hàng tháng, và các SOP bắt buộc tuân theo.
- AC2: Given bên nhận nhượng quyền không đạt chuẩn vệ sinh/chất lượng tối thiểu trong hợp đồng, When kiểm tra định kỳ, Then hợp đồng có thể bị chấm dứt theo điều khoản đã ký, ảnh hưởng uy tín cả hai bên theo mức độ lỗi.
- Priority: Could | Phụ thuộc: US-012..015 (chứng minh mô hình có lãi) | LO: — | Module: M-37

**US-047 — Hồ sơ uy tín/tín dụng công khai (Trust & Credit Score)**
Là người chơi, tôi muốn xem Trust Score và Credit Score của đối tác trước khi ký hợp đồng lớn.
- AC1: Given một đối tác có lịch sử vỡ nợ, When tôi mở hồ sơ của họ trước khi ký, Then `ReputationScore`/`CreditScore` hiển thị kèm số lần vi phạm và loại vi phạm, không chỉ 1 con số trừu tượng.
- AC2: Given một công ty mới tạo (account mới), When họ cố ký hợp đồng vượt ngưỡng giá trị cấu hình, Then hệ thống chặn theo RISK-M03 cho đến khi đạt uy tín tối thiểu.
- Priority: Must | Phụ thuộc: — | LO: Đạo đức kinh doanh | Module: M-39

**US-048 — Đánh giá có trọng số giữa người chơi thật**
Là khách hàng (người chơi đóng vai khách), tôi muốn để lại đánh giá có ảnh hưởng thật đến quán, theo đúng tinh thần kịch bản gốc §7.2 (trọng số 5× so với NPC).
- AC1: Given tôi là người chơi thật để lại review 1 sao, When review được ghi, Then hệ số ảnh hưởng lên `B_j` (brand awareness) của quán đó lớn hơn review NPC theo hệ số đã định (ví dụ 5×, do Chuyên gia Kinh tế chốt).
- AC2: Given tôi chưa từng mua hàng ở quán đó trong game, When tôi cố để review, Then hệ thống chặn (chống review bẩn không gắn giao dịch thật).
- Priority: Must | Phụ thuộc: — | LO: Đạo đức kinh doanh | Module: M-09, M-39

**US-049 — Chống đòn tố cáo sai sự thật & phản đòn bằng tuân thủ**
Là chủ quán tuân thủ tốt, tôi muốn được bảo vệ khi bị đối thủ tố cáo vi phạm vệ sinh sai sự thật.
- AC1: Given tôi duy trì chỉ số vệ sinh/chứng từ trên ngưỡng (ví dụ 95%) và bị tố cáo, When thanh tra kiểm tra, Then tôi nhận "Cơ sở Đạt Chuẩn Vàng", uy tín tăng, các review ảo trước đó bị xóa/giảm trọng số.
- AC2: Given người tố cáo bị xác định tố cáo sai sự thật, When xử lý xong, Then họ bị phạt tiền và giảm Trust Score toàn thành phố theo đúng kịch bản gốc §7.3.3.
- Priority: Should | Phụ thuộc: US-047 | LO: Đạo đức kinh doanh | Module: M-39, M-23

**US-050 — Đấu giá tài sản thanh lý (Liquidation Auction)**
Là người chơi khác, tôi muốn tham gia đấu giá 3D mua lại tài sản của công ty vừa phá sản với giá rẻ.
- AC1: Given một công ty vào giai đoạn Liquidation (US-022), When tài sản lên sàn, Then mọi người chơi đủ điều kiện (không trong danh sách bị cấm giao dịch) có thể đặt giá trong không gian 3D, giá khởi điểm hiển thị rõ 20–30% giá gốc.
- AC2: Given đấu giá kết thúc không ai trả giá, When hết thời hạn, Then tài sản được NPC thanh lý thu hồi theo giá sàn, không treo vô thời hạn.
- Priority: Must | Phụ thuộc: US-022 | LO: Nhóm D | Module: M-22, M-38

### 4.11. Epic E-28 — Vận hành khi offline

**US-051 — Quán vận hành theo SOP khi người chơi offline**
Là người chơi, tôi muốn quán của tôi vẫn hoạt động theo SOP và ngân sách tôi đã thiết lập khi tôi offline, với hiệu suất suy giảm có kiểm soát, không bị thiệt hại bất công.
- AC1: Given tôi offline trong giờ vàng, When hệ thống mô phỏng, Then quán vẫn phục vụ khách theo lịch ca đã xếp trước, năng suất áp dụng `OfflineEfficiencyCap` (ví dụ tối đa 90% hiệu suất online) — không đóng cửa, không mất doanh thu hoàn toàn. *(Chú ý v1.2, DEC-056/057: ở World Clock mới, 8 giờ offline thực ≈ 48 ngày game trôi qua — một biên độ rất lớn; AC này giả định `OfflineSimulationSystem` (M-40/41) xử lý bằng fast-forward/thống kê tổng hợp, không tick chi tiết từng phút game — cần Tech Lead xác nhận lại theo Mục 3.3 Brief #04)*
- AC2: Given tôi offline 7 ngày game liên tục, When so sánh A/B với một công ty online tương đương, Then công ty offline không có lợi nhuận cao hơn công ty online (chặn exploit "càng offline càng lợi" — M-40 test).
- Priority: Must | Phụ thuộc: US-005..007 | LO: — | Module: M-40

**US-052 — Xem bản tóm tắt khi quay lại online (Offline Digest)**
Là người chơi quay lại sau khi offline, tôi muốn xem ngay những gì đã xảy ra, không phải tự lục từng báo cáo.
- AC1: Given tôi offline 3 ngày game, When đăng nhập lại, Then `OfflineDigest` hiển thị tóm tắt doanh thu, biến cố lớn, hợp đồng đến hạn, và cảnh báo nào cần xử lý ngay.
- AC2: Given trong thời gian offline có hợp đồng bị vi phạm bởi đối tác, When xem Digest, Then biến cố đó được đánh dấu ưu tiên cao nhất trong danh sách.
- Priority: Must | Phụ thuộc: US-051 | LO: — | Module: M-40, M-30

### 4.12. Epic E-29 — Ví đa tiền tệ & đổi tiền

**US-053 — Chọn quốc gia kinh doanh & tiền tệ chức năng khi thành lập công ty**
Là người chơi mới thành lập công ty, tôi muốn chọn quốc gia kinh doanh, và tiền tệ chức năng được gán tự động theo quốc gia đó.
- AC1: Given tôi chọn Nhật Bản làm quốc gia kinh doanh, When xác nhận thành lập, Then tiền tệ chức năng của công ty được đặt là JPY, không thể đổi sau khi đã có giao dịch (chỉ có thể lập công ty mới ở quốc gia khác).
- AC2: Given tôi là người chơi dùng locale vi-VN, When thành lập công ty ở Nhật, Then toàn bộ UI vẫn hiển thị tiếng Việt, chỉ số tiền hiển thị bằng JPY (minh chứng DEC-031: ngôn ngữ độc lập với tiền tệ chức năng).
- Priority: Must | Phụ thuộc: — | LO: Brief #02 LO mới | Module: M-02, M-06

**US-054 — Ví đa tiền tệ & màn đổi tiền**
Là người chơi sở hữu nhiều công ty ở nhiều quốc gia hoặc nhận thanh toán ngoại tệ, tôi muốn xem ví theo từng loại tiền tệ và đổi tiền qua ngân hàng trong game.
- AC1: Given tôi có dư JPY và VND trong ví, When mở màn ví, Then mỗi loại tiền tệ hiển thị riêng với mã ISO rõ ràng (không gộp cộng trực tiếp 2 loại tiền khác nhau thành 1 số).
- AC2: Given tôi đổi 1.000.000 JPY sang VND, When xác nhận, Then số tiền nhận được = số tiền gửi × tỷ giá hiện tại − phí đổi tiền ngân hàng, hiển thị rõ cả 2 thành phần trước khi xác nhận.
- Priority: Must | Phụ thuộc: US-053 | LO: Brief #02 | Module: M-02, M-06

**US-055 — Hiển thị song song tiền tệ chức năng và USD**
Là người chơi, tôi muốn thấy số liệu công ty tôi bằng tiền tệ chức năng (để vận hành) và quy đổi USD (để so sánh toàn cầu) cùng lúc.
- AC1: Given tôi mở báo cáo P&L của công ty tại Việt Nam, When xem, Then dòng tổng (ví dụ Lợi nhuận ròng) hiển thị cả bằng VND (chính) và USD quy đổi (phụ, nhỏ hơn, trong ngoặc), tỷ giá dùng để quy đổi được ghi rõ ngày áp dụng.
- AC2: Given 2 quán cùng loại ở Việt Nam và Nhật Bản, When xem bảng xếp hạng toàn server, Then xếp hạng dùng giá trị USD, nhưng có nút chuyển sang xem "chỉ số chuẩn hóa theo tiền tệ chức năng" (%CM, ROIC) để công bằng hơn (Brief #02 §6).
- Priority: Must | Phụ thuộc: US-054 | LO: Brief #02 | Module: M-20, M-21

**US-056 — Giới hạn vị thế ngoại tệ (chống đầu cơ)**
Là hệ thống, tôi cần chặn người chơi biến game cà phê thành sàn forex.
- AC1: Given tôi cố mua ngoại tệ không gắn với nghĩa vụ thương mại thật (không có hợp đồng nhập khẩu/nợ ngoại tệ tương ứng), When thực hiện, Then hệ thống chặn giao dịch theo RISK-M11 và hiển thị lý do.
- AC2: Given tôi có nghĩa vụ nhập khẩu 2.000.000 JPY, When tôi mua ngoại tệ phòng hộ, Then hệ thống cho phép tối đa đúng số tiền gắn với nghĩa vụ đó (không vượt trần vị thế theo doanh thu).
- Priority: Must | Phụ thuộc: US-054 | LO: Brief #02 | Module: M-02, M-37

### 4.13. Epic E-30 — Nhập khẩu & landed cost

**US-057 — Đặt hàng nhập khẩu quốc tế**
Là ARC-01/ARC-04, tôi muốn đặt hàng từ nhà cung cấp ở quốc gia khác với MOQ, lead time, và Incoterms đơn giản hóa.
- AC1: Given tôi đặt 500kg cà phê từ nhà cung cấp Nhật, When đặt hàng, Then hệ thống hiển thị rõ MOQ tối thiểu, lead time dự kiến (ví dụ 21–45 ngày đường biển), và điều kiện Incoterm đơn giản hóa (ai chịu vận chuyển/bảo hiểm tới đâu).
- AC2: Given số lượng đặt dưới MOQ, When xác nhận, Then hệ thống chặn đặt hàng và gợi ý tham gia liên minh thu mua (US-045) để đạt MOQ.
- Priority: Must | Phụ thuộc: US-006, US-054 | LO: Brief #02 | Module: M-14, M-06

**US-058 — Thông quan & thuế nhập khẩu**
Là người nhập khẩu, tôi muốn thấy rõ quy trình thông quan ảnh hưởng dòng tiền ra sao, kể cả khi chậm trễ.
- AC1: Given lô hàng tới cảng, When vào giai đoạn thông quan, Then hệ thống tính thuế nhập khẩu theo nhóm hàng + phí hải quan, và số tiền này chiếm dụng tiền mặt ngay (không chờ VAT hoàn lại).
- AC2: Given có rủi ro chậm thông quan/kiểm hóa (biến cố từ AI Director), When xảy ra, Then thời gian nhận hàng kéo dài thêm, ảnh hưởng trực tiếp tới DIO và khả năng hết nguyên liệu giữa kỳ.
- Priority: Must | Phụ thuộc: US-057 | LO: Brief #02 | Module: M-14, M-23

**US-059 — Tính Landed Cost đầy đủ**
Là người chơi, tôi muốn thấy chi phí trọn gói về kho (Landed Cost), không chỉ giá FOB quy đổi.
- AC1: Given một lô nhập khẩu, When nhận hàng, Then giá vốn tồn kho ghi nhận = FOB×FX + vận chuyển + bảo hiểm + thuế nhập khẩu + phí hải quan + phí ngân hàng + hao hụt vận chuyển, đúng công thức Brief #02 §4.
- AC2: Given tôi so sánh 2 lựa chọn (nhập khẩu rẻ hơn về giá FOB nhưng chậm, vs mua nội địa đắt hơn nhưng giao nhanh), When mở màn so sánh, Then cả 2 landed cost và tác động lên DIO/CCC hiển thị song song.
- Priority: Must | Phụ thuộc: US-058 | LO: Brief #02 | Module: M-14, M-06

**US-060 — Lãi/lỗ tỷ giá đã thực hiện và chưa thực hiện trong P&L**
Là người chơi, tôi muốn thấy rõ 2 loại chênh lệch tỷ giá tách bạch trong báo cáo, không trộn vào giá vốn.
- AC1: Given tôi còn nợ nhà cung cấp Nhật bằng JPY vào cuối tháng, When đóng sổ tháng, Then khoản phải trả được đánh giá lại theo tỷ giá cuối kỳ, chênh lệch ghi vào dòng riêng "Lỗ/Lãi tỷ giá chưa thực hiện", không vào giá vốn.
- AC2: Given tôi thanh toán thật khoản nợ đó, When thanh toán, Then chênh lệch giữa tỷ giá ghi nhận ban đầu và tỷ giá thanh toán ghi vào dòng "Lỗ/Lãi tỷ giá đã thực hiện", tách biệt khỏi dòng chưa thực hiện ở trên.
- Priority: Must | Phụ thuộc: US-059 | LO: Brief #02 | Module: M-06, M-20

### 4.14. Epic E-31 — Hợp đồng kỳ hạn (Forward)

**US-061 — Mua hợp đồng kỳ hạn để chốt tỷ giá**
Là người chơi có nghĩa vụ thanh toán ngoại tệ trong tương lai, tôi muốn chốt tỷ giá trước để tránh rủi ro biến động.
- AC1: Given tôi có khoản phải trả 2.000.000 JPY sau 30 ngày, When tôi mua hợp đồng kỳ hạn chốt tỷ giá hiện tại, Then `ForwardContract` được tạo với tỷ giá chốt và ngày đáo hạn khớp đúng ngày thanh toán thật.
- AC2: Given tỷ giá thị trường tại ngày đáo hạn khác tỷ giá đã chốt, When đáo hạn, Then tôi thanh toán đúng theo tỷ giá đã chốt trong hợp đồng, kể cả khi điều đó bất lợi hơn tỷ giá thị trường lúc đó (bài học: phòng hộ không miễn phí, Brief #02 §4.1).
- Priority: Should | Phụ thuộc: US-056, US-060 | LO: Brief #02 — phòng hộ rủi ro | Module: M-37, M-06

**US-062 — Giới hạn hợp đồng kỳ hạn gắn nghĩa vụ thật**
Là hệ thống, tôi cần đảm bảo Forward chỉ được mua gắn với nghĩa vụ thương mại thật, không phải công cụ đầu cơ.
- AC1: Given tôi không có khoản phải trả/phải thu ngoại tệ nào, When tôi cố mua Forward, Then hệ thống chặn theo RISK-M11.
- AC2: Given khoản phải trả gốc bị huỷ (ví dụ nhà cung cấp huỷ đơn), When Forward liên quan vẫn còn hiệu lực, Then hệ thống cảnh báo "Forward không còn nghĩa vụ gốc tương ứng" và yêu cầu người chơi đóng vị thế hoặc xác nhận chấp nhận rủi ro đầu cơ còn lại.
- Priority: Should | Phụ thuộc: US-061 | LO: Brief #02 | Module: M-37

### 4.15. Epic E-32 — Báo cáo hợp nhất đa quốc gia

**US-063 — Hợp nhất báo cáo công ty con đa quốc gia**
Là người chơi sở hữu công ty ở Việt Nam và Nhật Bản, tôi muốn xem báo cáo hợp nhất bằng USD.
- AC1: Given tôi mở báo cáo hợp nhất, When tạo báo cáo, Then tài sản/nợ quy đổi theo tỷ giá cuối kỳ (closing rate), P&L quy đổi theo tỷ giá bình quân kỳ, và chênh lệch quy đổi (CTA) được ghi vào vốn chủ sở hữu — không vào P&L (đúng nguyên tắc Brief #02 §3.1).
- AC2: Given tôi chỉ sở hữu 1 công ty, When mở màn báo cáo hợp nhất, Then hệ thống ẩn tính năng này hoặc hiển thị thông báo "chưa có công ty con để hợp nhất" thay vì màn trống gây nhầm lẫn.
- Priority: Should | Phụ thuộc: US-055 | LO: Brief #02 | Module: M-21, M-45

### 4.16. Epic E-25 bổ sung — chống lạm dụng tài khoản

**US-064 — Giới hạn giao dịch cho tài khoản mới**
Là hệ thống, tôi cần giới hạn quy mô giao dịch của tài khoản mới để chống tài khoản phụ tự góp vốn/tự thổi giá/tự review.
- AC1: Given một tài khoản mới tạo dưới X ngày game hoặc chưa có lịch sử giao dịch, When họ cố ký hợp đồng góp vốn/vay vượt trần cấu hình, Then hệ thống chặn và yêu cầu tích lũy uy tín tối thiểu trước (liên kết RISK-M03, US-047).
- AC2: Given hệ thống phát hiện một cụm tài khoản giao dịch qua lại chỉ với nhau theo mẫu bất thường (self-dealing), When phát hiện, Then các giao dịch đó bị gắn cờ cho GM xem xét, không tự động hủy ngay (tránh false positive chặn người chơi thật).
- Priority: Must | Phụ thuộc: — | LO: Đạo đức kinh doanh, RISK-M03/M04 | Module: M-43, M-39

**US-065 — Chuyển giá nội bộ trong biên độ thị trường**
Là người chơi sở hữu 2 công ty ở 2 quốc gia, khi tôi giao dịch nội bộ giữa chúng (ví dụ bán nguyên liệu từ công ty A cho công ty B), giá phải trong biên độ thị trường.
- AC1: Given tôi đặt giá giao dịch nội bộ lệch quá biên độ cho phép so với giá thị trường tham chiếu, When xác nhận giao dịch, Then hệ thống cảnh báo và có thể kích hoạt điều tra của "cơ quan thuế trong game" (RISK-M13).
- AC2: Given giao dịch nội bộ bị xác định vượt biên độ sau điều tra, When xử lý, Then khoản chênh lệch bị truy thu thuế tương ứng, ghi vào P&L kỳ đó như một chi phí tuân thủ.
- Priority: Should | Phụ thuộc: US-053 | LO: Brief #02 — đạo đức/tuân thủ | Module: M-44, M-37

### 4.17. Epic E-10 bổ sung — marketing & CAC

**US-066 — Theo dõi CAC/LTV theo kênh**
Là ARC-01, tôi muốn thấy CAC và LTV theo từng kênh marketing, để biết tiền quảng cáo có tạo ra giá trị dài hạn hay không.
- AC1: Given tôi tăng ngân sách marketing, When kỳ tính toán tới, Then `CAC` được tính = (chi marketing + voucher)/số khách mới, và hiển thị cùng `LTV` và tỷ lệ `LTV:CAC` ngay cạnh nhau.
- AC2: Given `LTV:CAC < 3` trong 2 kỳ liên tiếp, When mở báo cáo, Then cảnh báo "đang đốt tiền mua lỗ" xuất hiện kèm đề xuất mở What-If Simulator.
- Priority: Must | Phụ thuộc: US-013 | LO: Nhóm E | Module: M-08, M-20

### 4.18. Epic E-04 bổ sung — chia sẻ lợi nhuận chống săn nhân sự

**US-067 — Thiết lập chính sách chia sẻ lợi nhuận cho nhân sự chủ chốt**
Là ARC-01, tôi muốn thiết lập Profit-Sharing theo CM cho vị trí Bếp trưởng/Quản lý ca, để giảm rủi ro bị săn đầu người.
- AC1 *(sửa theo DEC-041/BR-029)*: Given tôi đang thiết lập chính sách Profit-Sharing cho một nhân viên chủ chốt, When tôi nhập `ProfitSharingRate` lớn hơn 15% (tổng mọi chính sách của cùng 1 nhân viên), Then hệ thống chặn lưu và hiển thị "Vượt trần Profit-Sharing (15% lợi nhuận phân phối được của Store)" kèm giá trị tối đa hợp lệ; không cho vượt trần bằng cách cộng nhiều chính sách nhỏ cho cùng 1 nhân viên. Trong khoảng `[0%, 15%]`, phần chia sẻ được tính và chi trả đúng công thức CM tăng thêm, hiển thị minh bạch cho nhân viên đó xem được.
- AC2 *(sửa theo DEC-041/BR-029)*: Given nhân viên có `ProfitSharingRate = r` (0 ≤ r ≤ 15%) nhận một `JobOffer` từ đối thủ với lương cao hơn X% (liên kết US-044), When hệ thống tính xác suất chấp nhận offer, Then `P(rời việc) = P_baseline(X%) × (1 − 0.5 × r/15%)` — tại r=15%, xác suất giảm đúng 50% so với baseline không có Profit-Sharing; tại r=0%, không có giảm; xác suất không bao giờ bằng 0 ở bất kỳ r nào.
- Priority: Should | Phụ thuộc: US-005 | LO: Nhóm C | Module: M-17, M-18

### 4.19. Epic E-13 bổ sung — Post-Mortem tương tác người chơi khác

**US-068 — Post-Mortem cho thất bại do đối thủ là người chơi khác gây ra**
Là người chơi bị mất khách vì đối thủ hạ giá, tôi muốn Post-Mortem chỉ rõ bằng số liệu hành động cụ thể của đối thủ, không nói mơ hồ "thị trường khó khăn".
- AC1: Given tôi mất 25% khách trong 1 tuần, When hệ thống phát hiện nguyên nhân chính là đối thủ X giảm giá 30% trong bán kính cạnh tranh, Then Post-Mortem hiển thị phần 3b (PM-Tương tác) nêu rõ tên đối thủ, mức giảm giá, và % khách bị hút theo đúng khung mở rộng của `02_learning_design_spec.md` §19.2.
- AC2: Given nguyên nhân thực sự là tổng hợp (mùa thấp điểm + đối thủ mới), When phân tích, Then Post-Mortem tách rõ % đóng góp của mỗi nguyên nhân bằng số, không gộp chung một lý do.
- Priority: Must | Phụ thuộc: US-017 | LO: Quy thuộc nguyên nhân (attribution) | Module: M-24, M-38

### 4.20. Epic E-06 bổ sung — đối thủ & bão hòa thị trường

**US-069 — Cảnh báo bão hòa thị trường (Market Saturation Alert)**
Là ARC-01, tôi muốn được cảnh báo khi khu phố của tôi bị quá nhiều đối thủ, để kịp tái định vị/pivot/thanh lý trước khi cạn vốn.
- AC1: Given chỉ số tổng hợp bão hòa `SI` (theo `01_economic_model_spec.md` §2.11) vượt ngưỡng Đỏ, When tính toán cuối tuần, Then toàn bộ người chơi trong khu phố đó nhận cảnh báo kèm 3 gợi ý hành động (R&D món mới, pivot kênh giao hàng, thanh lý) và số liệu minh chứng.
- AC2: Given `SI` ở ngưỡng Vàng, When hiển thị, Then cảnh báo ở mức thông tin, không chặn hành động người chơi.
- Priority: Must | Phụ thuộc: US-013 | LO: Nhóm A/E | Module: M-20, M-38

### 4.21. Epic E-02 bổ sung — mô phỏng chi phí cơ hội chủ sở hữu

**US-070 — Mô phỏng Chi phí Cơ hội cá nhân của chủ sở hữu**
Là ARC-01 tự đứng quầy/quản lý, tôi muốn thấy game nhắc tôi về chi phí cơ hội của chính thời gian và vốn tôi bỏ vào, không chỉ chi phí của doanh nghiệp.
- AC1: Given tôi tự làm quản lý 12 tiếng/ngày và lãi kế toán thấp hơn (lãi suất phi rủi ro trên vốn tự có + lương quản lý thị trường), When mở báo cáo tháng, Then hệ thống hiển thị rõ dòng "Bạn đang tự mua một công việc lương thấp" kèm số EP âm cụ thể, đúng ví dụ kịch bản gốc §5.2-4.
- AC2: Given tôi thuê quản lý thay mình, When tính lại EP, Then chi phí cơ hội giảm tương ứng (vì không còn "mất" lương quản lý cơ hội), nhưng chi phí lương thực tế tăng — hệ thống hiển thị rõ đánh đổi này.
- Priority: Must | Phụ thuộc: US-014 | LO: Nhóm D | Module: M-20

### 4.22. Epic E-28 bổ sung (v1.1) — chế độ tập lái offline (DEC-012, phát hiện của Tech Lead ở Cross-Review Vòng 2)

**US-071 — Chơi chế độ tập lái offline với NPC đóng thế đầy đủ**
Là một người chơi mới chưa quen hệ thống, tôi muốn luyện tập toàn bộ vòng lặp vận hành (mở quán, vận hành, báo cáo, Post-Mortem) ở chế độ offline hoàn toàn, với mọi vai trò đối tác (chủ nhà, nhà cung cấp, nhân viên, nhà đầu tư, đối thủ) do NPC đóng thế đầy đủ, để không bị áp lực từ người chơi thật khi còn đang học.
- AC1: Given tôi chọn "Chế độ tập lái" ở màn chọn thế giới, When vào game, Then toàn bộ đối tác (ARC-02..07) đều là NPC — không có kết nối tới shard online, không có người chơi thật xuất hiện trong bất kỳ tương tác nào (đúng DEC-012: cùng US/Epic, chỉ khác NPC Fill, không có code path riêng).
- AC2: Given tôi đang chơi chế độ tập lái, When tôi tắt ứng dụng hoặc mất kết nối giữa buổi, Then `M-28 SaveLoadSystem` lưu lại đầy đủ trạng thái (ledger, layout, hợp đồng NPC, tiến trình học) và khi mở lại, tôi tiếp tục đúng tick đã lưu, không mất tiến trình, không cần đồng bộ server (khác US-029/US-032 vốn dành cho online).
- AC3: Given tôi hoàn thành ≥1 chu kỳ Post-Mortem ở chế độ tập lái, When chuyển sang chơi shard online, Then tiến trình học (ví dụ đã mở công thức CM→BEP→EP) được giữ lại ở hồ sơ account, không phải học lại từ đầu, nhưng dữ liệu tài chính (ledger) của công ty tập lái **không** chuyển sang công ty online (tách biệt hoàn toàn 2 world state).
- Priority: Must | Phụ thuộc: US-005..007, US-017 | LO: Onboarding, xuyên nhóm | Module: M-28, M-40

### 4.23. Epic E-34 (v1.1, DEC-049) — Nhượng quyền thương hiệu: 3 cơ chế

> Quyết định chủ dự án: nhượng quyền có 3 bản chất kinh tế khác nhau, không dùng chung 1 cơ chế. Cả 3 vẫn tuân thủ nguyên tắc gốc X-09/DEC-04x: franchisor (bên nhượng quyền) phải tự vượt mốc 180 ngày của quán gốc trước khi được bán nhượng quyền dưới bất kỳ cơ chế nào — đây là điều kiện tiên quyết chung, tách biệt với câu hỏi "ai bị khóa 180 ngày ở quán mới" (xem BR-006 sửa ở Mục 5).

**F-3401 — Fee-only Franchise (nhượng quyền thu phí)**

**US-072 — Tạo đề xuất nhượng quyền thu phí**
Là chủ thương hiệu đã vượt mốc 180 ngày, tôi muốn đăng gói nhượng quyền chỉ thu phí thương hiệu/setup/SOP, không giữ cổ phần trong cửa hàng mới.
- AC1: Given quán gốc của tôi đã qua ngày game thứ 180, When tôi đăng gói Fee-only, Then form bắt buộc nhập `BrandFeeAmount` (phí thương hiệu, có thể là % doanh thu định kỳ hoặc cố định) và `SetupFeeAmount` (phí ban đầu), không có trường cổ phần/sở hữu nào xuất hiện trên form.
- AC2: Given quán gốc chưa qua ngày game thứ 180, When tôi cố đăng bất kỳ gói nhượng quyền nào (cả 3 cơ chế), Then hệ thống chặn và hiển thị số ngày còn lại tới mốc 180 (điều kiện tiên quyết chung, không phân biệt cơ chế).
- Priority: Could | Phụ thuộc: US-012..015 (chứng minh mô hình có lãi) | LO: — | Module: M-37

**US-073 — Ký hợp đồng nhượng quyền thu phí**
Là 2 bên đã thỏa thuận, chúng tôi muốn ký hợp đồng Fee-only mà không tạo bất kỳ quan hệ sở hữu nào giữa 2 company.
- AC1: Given hợp đồng Fee-only được ký, When xác nhận, Then `FranchiseAgreement{FranchiseType=FeeOnly}` được tạo, `CapTable` của company bên nhận **không** thay đổi (không có `ShareTransaction` nào sinh ra từ hợp đồng này) — khác biệt rõ với US-075 (Equity).
- AC2: Given bên nhận nhượng quyền muốn mua nguyên liệu/quy trình (SOP) theo gói đã thỏa thuận, When ký, Then điều khoản mua SOP/nguyên liệu được ghi như một `SupplyAgreement` con gắn vào `FranchiseAgreement`, có `priceFormula` riêng, không trộn vào `BrandFeeAmount`.
- Priority: Could | Phụ thuộc: US-072 | LO: — | Module: M-37

**US-074 — Vận hành & thu phí thương hiệu định kỳ (Fee-only)**
Là bên nhượng quyền, tôi muốn thu phí thương hiệu định kỳ tự động mà không phải theo dõi lãi/lỗ của cửa hàng mới, vì tôi không chịu rủi ro kinh doanh ở đó.
- AC1: Given tới kỳ thu phí theo hợp đồng, When hệ thống đóng sổ kỳ đó của bên nhận nhượng quyền, Then `BrandFeeAmount` được tính và thu tự động (theo % doanh thu hoặc mức cố định đã ký), ghi vào doanh thu dịch vụ của bên nhượng quyền — **không** xuất hiện trong P&L của bên nhượng quyền như một khoản đầu tư/cổ tức.
- AC2: Given cửa hàng nhận nhượng quyền lỗ nặng hoặc phá sản (Liquidation), When xảy ra, Then bên nhượng quyền (Fee-only) không chịu bất kỳ nghĩa vụ tài chính nào ngoài việc mất nguồn thu phí tương lai — không bị kéo vào `Liquidation`/`Default` của bên nhận (đúng bản chất quan hệ dịch vụ/cấp phép thuần, không phải sở hữu).
- Priority: Could | Phụ thuộc: US-073 | LO: — | Module: M-37, M-20

**F-3402 — Equity Franchise (nhượng quyền theo cổ phần)**

**US-075 — Tạo đề xuất nhượng quyền theo cổ phần**
Là chủ thương hiệu đã vượt mốc 180 ngày, tôi muốn đăng gói nhượng quyền giữ % cổ phần thật trong cửa hàng mới, giống một hình thức đầu tư (gần ARC-02).
- AC1: Given tôi đăng gói Equity Franchise, When nhập thông tin, Then form bắt buộc nhập `EquityPercent` (% cổ phần franchisor giữ trong company mới) và chính sách chia cổ tức — tái sử dụng đúng luồng due diligence/cap table của Epic E-19 (US-034/035).
- AC2: Given cửa hàng mới (bên nhận Equity Franchise) đang trong 180 ngày đầu kể từ `openedAtTick` của chính nó, When nhà đầu tư/franchisor xem bản đề xuất, Then hệ thống hiển thị đúng banner `ExpansionFund` như US-033 AC3 — vì đây thực chất là một dạng góp vốn cổ phần, chịu đúng BR-006/BR-028 đã sửa.
- Priority: Could | Phụ thuộc: US-072 | LO: ARC-02 | Module: M-37, M-45

**US-076 — Ký hợp đồng nhượng quyền theo cổ phần & cập nhật Cap Table**
Là 2 bên đã thỏa thuận, chúng tôi muốn ký hợp đồng Equity Franchise và Cap Table của cửa hàng mới cập nhật ngay, có chia sẻ rủi ro thật.
- AC1: Given hợp đồng Equity Franchise ký với `EquityPercent = 20%`, When xác nhận, Then `FranchiseAgreement{FranchiseType=Equity}` được tạo đồng thời với 1 `ShareTransaction` ghi 20% sở hữu cho franchisor vào `CapTable` của company mới, tổng tỷ lệ sở hữu luôn bằng 100% (đúng nguyên tắc US-035 AC1).
- AC2: Given company mới đang trong 180 ngày khóa của chính nó, When `ShareTransaction` được tạo, Then phần vốn góp tương ứng (nếu có dòng tiền thật kèm theo, không chỉ đổi SOP lấy cổ phần) định tuyến vào `ExpansionFund` của company mới theo đúng BR-028, không vào `CashOperating`.
- Priority: Could | Phụ thuộc: US-075 | LO: ARC-02 | Module: M-37, M-06

**US-077 — Chia cổ tức & chịu rủi ro cùng (Equity Franchise)**
Là franchisor giữ cổ phần, tôi muốn nhận cổ tức theo đúng % cổ phần và cùng chịu rủi ro nếu cửa hàng mới lỗ, giống một cổ đông thật.
- AC1: Given tới kỳ chia cổ tức và company nhận Equity Franchise có lãi phân phối được, When đóng sổ kỳ đó, Then `Dividend` được tính và đề xuất cho franchisor theo đúng `EquityPercent` trong `CapTable`, tái sử dụng đúng US-036.
- AC2: Given company nhận Equity Franchise vào `Liquidation`, When xảy ra, Then franchisor chịu tổn thất tương ứng tỷ lệ cổ phần (giống mọi cổ đông khác trong `CapTable`, không có đặc quyền miễn trừ) — khác hẳn US-074 AC2 (Fee-only không chịu rủi ro này).
- Priority: Could | Phụ thuộc: US-076 | LO: ARC-02 | Module: M-37, M-20, M-22

**F-3403 — One-time Buyout License (bán đứt một lần)**

**US-078 — Tạo đề xuất bán đứt quyền dùng thương hiệu**
Là chủ thương hiệu đã vượt mốc 180 ngày, tôi muốn bán đứt quyền dùng thương hiệu một lần, chấm dứt hoàn toàn liên quan tới vận hành/lãi lỗ sau đó.
- AC1: Given tôi đăng gói One-time Buyout, When nhập thông tin, Then form bắt buộc nhập `BrandFeeAmount` (số tiền bán đứt một lần) và tùy chọn `RoyaltyRate` (phí thuê thương hiệu định kỳ nếu có thỏa thuận riêng, độc lập với vận hành) — không có trường `EquityPercent` nào xuất hiện.
- AC2: Given đề xuất One-time Buyout được tạo, When hiển thị cho bên mua, Then điều khoản phải nêu rõ bằng ngôn ngữ không mơ hồ: "Sau khi hoàn tất, bên bán KHÔNG còn quyền/nghĩa vụ gì với hoạt động, lãi/lỗ của cửa hàng mới, trừ `RoyaltyRate` (nếu có) hoàn toàn độc lập với kết quả kinh doanh" — đúng nguyên tắc Brief #01 §4 (minh bạch trước khi ký).
- Priority: Could | Phụ thuộc: US-072 | LO: — | Module: M-37

**US-079 — Ký hợp đồng bán đứt & chấm dứt liên quan vận hành**
Là 2 bên đã thỏa thuận, chúng tôi muốn việc ký hợp đồng bán đứt hoàn tất một lần, không tạo bất kỳ ràng buộc Cap Table hay nghĩa vụ vận hành nào.
- AC1: Given hợp đồng One-time Buyout được ký, When xác nhận, Then `FranchiseAgreement{FranchiseType=OneTimeBuyout}` được tạo, `BrandFeeAmount` chuyển một lần từ bên mua cho bên bán (atomic, tái sử dụng cơ chế US-029 nếu cùng shard), không sinh `ShareTransaction`, không có `InformationRights` nào cấp cho bên bán trên báo cáo tài chính của cửa hàng mới.
- AC2: Given company mới (bên mua license) đang trong 180 ngày đầu kể từ `openedAtTick` của chính nó, When hợp đồng One-time Buyout được ký, Then hệ thống **không** hiển thị banner `ExpansionFund`/BR-028 cho giao dịch này — khoản `BrandFeeAmount` là chi phí mua tài sản trí tuệ (vô hình), không chịu khóa 180 ngày vì không tạo sở hữu/mở rộng vốn của bên bán (đúng BR-006 sửa).
- Priority: Could | Phụ thuộc: US-078 | LO: — | Module: M-37, M-06

**US-080 — Thu Royalty định kỳ độc lập (One-time Buyout)**
Là bên bán đã bán đứt thương hiệu, nếu có thỏa thuận `RoyaltyRate` riêng, tôi muốn thu royalty định kỳ mà hoàn toàn không liên quan tới kết quả vận hành của bên mua.
- AC1: Given hợp đồng có `RoyaltyRate` khác 0, When tới kỳ thu royalty, Then số tiền thu = `RoyaltyRate` × cơ sở tính đã thỏa thuận (ví dụ doanh thu gộp, không phải lợi nhuận) — một khoản phí thuê thương hiệu thuần, không phải chia lãi; nếu bên mua lỗ, royalty vẫn phải trả đúng như một chi phí vận hành cố định.
- AC2: Given bên mua license phá sản (`Liquidation`), When xảy ra, Then bên bán chỉ mất nguồn thu royalty tương lai (giống `Payable` thông thường nếu còn nợ kỳ trước), không chịu bất kỳ phần lỗ/nợ nào khác của bên mua — khác hẳn US-077 AC2 (Equity Franchise chịu lỗ theo tỷ lệ cổ phần).
- Priority: Could | Phụ thuộc: US-079 | LO: — | Module: M-37, M-20

### 4.24. Epic E-02 bổ sung (v1.2, Brief #04) — Tín dụng thực chiến: lộ trình G0 → G1 → G2

**US-081 — Mở khóa vay tín chấp (G1)**
Là ARC-01 đã vận hành ổn định, tôi muốn thấy rõ tiến trình xây dựng uy tín và được tự động mở khóa vay tín chấp khi đạt điều kiện, không cần xin ai.
- AC1 *(mới, DEC-053/BR-038)*: Given công ty tôi đạt đủ 90 ngày game (≈15 ngày thực, Mục 0-ter) có dòng tiền hoạt động dương liên tục từng tháng VÀ 100% kỳ trả nợ nhà cung cấp đúng hạn trong suốt 90 ngày đó, When hệ thống kiểm tra cuối mỗi tháng game, Then `CreditGate.tier1Unlocked` chuyển `true`, ô "Vay tín chấp" ở US-003/US-019 tự động mở khóa, kèm thông báo "Bạn đã xây dựng được uy tín tín dụng — Vay tín chấp đã mở".
- AC2: Given trong quá trình tích lũy 90 ngày, có 1 kỳ trả nợ nhà cung cấp bị `Overdue` (dù chỉ 1 lần), When sự kiện xảy ra, Then bộ đếm 90 ngày **reset về 0**, hiển thị rõ lý do reset cho người chơi (đúng bài học "trả chậm 1 lần đóng cửa con đường này nhiều tháng" — Mục 2.2 Brief #04).
- AC3: Given tôi chưa đạt điều kiện, When tôi mở màn Cấu trúc Vốn/Vay ngân hàng, Then hệ thống hiển thị % hoàn thành cụ thể của cả 2 điều kiện (ví dụ "Dòng tiền dương: 62/90 ngày — Trả nợ đúng hạn: 100%"), không chỉ nói "chưa đủ điều kiện".
- Priority: Must | Phụ thuộc: US-003, US-012..015 (dòng tiền), US-006 (DPO nhà cung cấp) | LO: Nhóm D, xây dựng tín dụng | Module: M-19, M-39, M-20

**US-082 — Mở khóa vay thế chấp (G2)**
Là ARC-01 đã sở hữu tài sản, tôi muốn được mở khóa vay thế chấp hạn mức lớn hơn, lãi suất thấp hơn, không cần chờ đủ uy tín G1.
- AC1 *(mới, DEC-054/BR-039)*: Given công ty tôi sở hữu ít nhất 1 trong: bất động sản mua đứt (US-042), thiết bị đã khấu hao dưới ngưỡng cấu hình, hoặc cổ phần ở company khác (`CapTable` entry), When hệ thống kiểm tra tài sản, Then `CreditGate.tier2Unlocked` chuyển `true` ngay (không cần chờ đủ 90 ngày của G1), ô "Vay thế chấp" ở US-003/US-019 mở khóa.
- AC2: Given tôi đạt cả G1 và G2, When mở màn vay, Then cả 2 sản phẩm vay (tín chấp và thế chấp) đều khả dụng song song, hệ thống khuyến nghị vay thế chấp trước (lãi thấp hơn — BR-040) nhưng không chặn chọn tín chấp nếu tôi muốn giữ tài sản không bị khóa làm `Collateral`.
- AC3: Given tài sản dùng làm thế chấp sau đó bị bán/thanh lý, When giao dịch đó xảy ra trong khi khoản vay thế chấp còn dư nợ, Then hệ thống chặn bán/thanh lý tài sản đang bị khóa làm `Collateral` (đúng US-038 AC1 áp dụng tương tự), trừ khi khoản vay được trả hết trước.
- Priority: Must | Phụ thuộc: US-042, US-081 (không bắt buộc) | LO: Nhóm D, xây dựng tín dụng | Module: M-19, M-39

**US-083 — Hạn mức & lãi suất vay theo CreditScore/LTV**
Là người vay ở G1 hoặc G2, tôi muốn thấy rõ hạn mức và lãi suất của tôi được tính minh bạch từ CreditScore hoặc giá trị tài sản, không phải một số áp đặt.
- AC1 *(mới, DEC-055/BR-040)*: Given tôi chỉ đạt G1 (chưa có tài sản thế chấp), When mở màn vay tín chấp, Then hạn mức hiển thị = `f(CreditScore)` (công thức/tham số do Chuyên gia Kinh tế chốt, ví dụ ≤ 20% vốn khởi điểm ở mức CreditScore tối thiểu), lãi suất hiển thị cao hơn lãi suất thế chấp cùng kỳ hạn, kèm giải thích 1 dòng "Lãi cao hơn vì không có tài sản bảo đảm".
- AC2: Given tôi đạt G2 với tài sản thế chấp trị giá V, When mở màn vay thế chấp, Then hạn mức hiển thị = `LTV × V` (LTV do Chuyên gia Kinh tế chốt, ví dụ 70%), lãi suất hiển thị thấp hơn lãi suất tín chấp cùng kỳ hạn.
- AC3: Given tôi đạt cả G1 và G2 và có tài sản thế chấp, When hệ thống tính hạn mức tối đa có thể vay (nếu dùng cả 2 sản phẩm), Then tổng hạn mức hiển thị tách riêng từng khoản (tín chấp riêng, thế chấp riêng), không cộng gộp thành 1 hạn mức duy nhất gây hiểu lầm về rủi ro khác nhau của 2 sản phẩm.
- Priority: Must | Phụ thuộc: US-081, US-082 | LO: Nhóm D | Module: M-19, M-39

> **Tổng kết Mục 4 (v1.2):** 71 user story cốt lõi + 9 user story Epic E-34 (US-072..080) + 3 user story tín dụng thực chiến G0→G1→G2 (US-081..083) = **83 user story** (US-001..083), vượt yêu cầu tối thiểu 60. US-003 được viết lại hoàn toàn theo DEC-050/051 (bỏ bank debt ngày 0); US-019/US-020 bổ sung điều kiện gate G0/G1/G2.

---

### 4.25. Epic E-35 — Retail/Tiện lợi *(mới v1.4, DEC-074, Brief #06 — sơ bộ cho Tech Lead bắt đầu tổng quát hóa, mốc M7)*

> 9 user story sơ bộ dưới đây đủ chi tiết để Tech Lead bắt đầu thiết kế tổng quát hóa ERD (DEC-071) ngay ở vòng này; chưa phải thiết kế đầy đủ chiều sâu như F&B (DEC-073) — sẽ hoàn thiện ở vòng riêng cho M7.

**US-085 — Chọn ngành Retail/Tiện lợi khi thành lập công ty**
Là ARC-01 đã chọn `BusinessModel=Retail` ở US-084 (khi M7 đã mở), tôi muốn màn thành lập công ty hiển thị đúng thuật ngữ bán lẻ (cửa hàng, SKU, quầy thanh toán) thay vì thuật ngữ F&B (quán, món, bếp), để không bị nhầm ngành ngay từ đầu.
- AC1: Given `Company.businessModelId = Retail`, When mở bất kỳ màn hình Pre-launch, Then mọi nhãn UI đọc từ bộ translation key theo `BusinessModel` (ví dụ `offering.label` = "SKU" cho Retail, "Món" cho F&B), không có chuỗi "món/bếp" hard-code nào xuất hiện.
- AC2: Given tôi đã xác nhận ngành Retail, When xem lại US-084, Then trạng thái hiển thị đổi từ "Sắp ra mắt M7" thành "Đang hoạt động" chỉ khi M7 đã chính thức mở (cấu hình `FeatureFlag.retailEnabled=true`), không mở sớm hơn mốc đã công bố.
- Priority: Should (M7) | Phụ thuộc: US-084 | LO: Nhóm D | Module: M-19, M-26

**US-086 — Nhập danh mục SKU lớn (khác quy trình nhập 1 công thức của F&B)**
Là ARC-01 ngành Retail, tôi muốn nhập/nhập khẩu một danh mục hàng trăm-ngàn SKU cùng lúc (CSV/bulk import), để không phải tạo tay từng `Offering` như F&B tạo từng `MenuItem`.
- AC1: Given tôi tải lên 1 file danh mục gồm ≥200 dòng (mã SKU, tên, giá bán, giá nhập, nhà cung cấp), When hệ thống xử lý, Then mỗi dòng hợp lệ tạo 1 `Offering{type=Product}` + 1 `CostComponent{type=Material}` liên kết, không yêu cầu nhập `Recipe`/công thức chế biến cho bất kỳ dòng nào.
- AC2: Given file có dòng lỗi (thiếu giá, SKU trùng), When xử lý xong, Then hệ thống hiển thị báo cáo tóm tắt "X dòng thành công / Y dòng lỗi kèm lý do cụ thể từng dòng", không âm thầm bỏ qua dòng lỗi.
- AC3: Given tôi đã nhập ≥1.000 SKU, When mở màn danh mục, Then hệ thống hỗ trợ lọc/tìm kiếm theo nhóm ngành hàng, không yêu cầu cuộn tay qua toàn bộ danh sách.
- Priority: Should (M7) | Phụ thuộc: US-085 | LO: Nhóm B (Vốn lưu động — vốn giam trong tồn kho nhiều SKU) | Module: M-07, M-13 (tổng quát hóa DEC-071)

**US-087 — Bán hàng không qua chế biến (POS Retail)**
Là ARC-01 ngành Retail, tôi muốn giao dịch bán hàng trừ kho ngay lập tức mà không qua bước "chế biến/chờ pha" như F&B, để phản ánh đúng mô hình bán thẳng SKU mua sẵn.
- AC1: Given khách quét/chọn 1 SKU tại quầy, When thanh toán hoàn tất, Then hệ thống trừ `CapacityUnit`/tồn kho của đúng `Offering` đó ngay trong cùng tick, không tạo trạng thái trung gian "đang chuẩn bị" như `OrderLine` của F&B.
- AC2: Given một giao dịch gồm 15 SKU khác nhau trong 1 đơn, When hoàn tất, Then mỗi SKU được trừ kho và ghi CM riêng theo đúng giá vốn `CostComponent` của chính nó, không dùng giá vốn trung bình gộp toàn đơn.
- Priority: Should (M7) | Phụ thuộc: US-086 | LO: Nhóm A (Unit Economics) | Module: M-12 (tổng quát hóa)

**US-088 — Cảnh báo DIO khi tồn kho quá nhiều SKU**
Là ARC-01 ngành Retail, tôi muốn được cảnh báo khi DIO tăng bất thường do tồn kho dàn trải quá nhiều SKU bán chậm, vì đây là chỉ số sống còn của Retail (khác F&B — nguyên liệu tươi tự hết hạn).
- AC1: Given một nhóm SKU có `DIO theo SKU > ngưỡng cấu hình` (ví dụ 60 ngày game) trong khi tổng DIO trung bình cửa hàng thấp hơn nhiều, When mở báo cáo tuần, Then hệ thống hiển thị danh sách "SKU tồn đọng" riêng (không bị số trung bình che khuất) kèm số tiền vốn đang giam trong nhóm đó.
- AC2: Given DIO tổng cửa hàng vượt ngưỡng cảnh báo trong 2 kỳ báo cáo liên tiếp, When mở Dashboard, Then cảnh báo đỏ xuất hiện ở đúng vị trí tương đương cảnh báo CM âm của F&B — không hạ cấp thành cảnh báo vàng chỉ vì Retail không có hao hụt hết hạn như F&B.
- Priority: Should (M7) | Phụ thuộc: US-086 | LO: Nhóm B (DIO cực quan trọng với danh mục lớn) | Module: M-20, M-21

**US-089 — Ghi nhận hao hụt/mất hàng (shrinkage) thay hao hụt bếp**
Là ARC-01 ngành Retail, tôi muốn hệ thống ghi nhận hao hụt do mất hàng/hỏng hàng (shrinkage: trộm cắp, vỡ, lỗi kiểm kê) theo đúng bản chất Retail, không dùng cơ chế `SpoilageIntent` hết hạn nguyên liệu của F&B.
- AC1: Given kiểm kê định kỳ phát hiện số lượng thực tế của 1 SKU thấp hơn số lượng hệ thống ghi nhận, When xác nhận kiểm kê, Then hệ thống tạo bút toán `ShrinkageLoss` bằng đúng chênh lệch × giá vốn `CostComponent`, đưa vào P&L kỳ đó như một dòng chi phí riêng (không gộp vào COGS bán hàng thật).
- AC2: Given `ShrinkageLoss` tích lũy trong kỳ vượt ngưỡng cấu hình (ví dụ 1,5% doanh thu kỳ), When đóng sổ kỳ, Then hệ thống gắn cờ cảnh báo cho AI Director như một tín hiệu rủi ro vận hành (tương đương BR-005/US-010 AC2 của F&B nhưng dùng cơ chế riêng).
- Priority: Should (M7) | Phụ thuộc: US-086, US-087 | LO: Nhóm B | Module: M-13, M-14 (tổng quát hóa)

**US-090 — Định giá SKU có phản hồi %CM tức thì (tổng quát hóa US-007)**
Là ARC-01 ngành Retail, tôi muốn nhập giá bán 1 SKU và thấy ngay %CM dự kiến, giống US-007 của F&B nhưng không có bước nhập công thức/nguyên liệu.
- AC1: Given tôi đặt giá bán một SKU thấp hơn giá nhập (`CostComponent.costPerUnit`), When lưu, Then hệ thống hiển thị cảnh báo đỏ "CM âm" trước khi cho phép lưu, dùng đúng cơ chế cảnh báo 2 bước xác nhận như US-007 AC1 — tái dùng component UI, không viết lại.
- Priority: Should (M7) | Phụ thuộc: US-086 | LO: Nhóm A | Module: M-07 (tổng quát hóa)

**US-091 — Đặt hàng nhập kho theo nhà cung cấp (tổng quát hóa US-006)**
Là ARC-01 ngành Retail, tôi muốn ký hợp đồng cung ứng với nhà cung cấp cho nhiều SKU cùng lúc trong 1 hợp đồng, khác F&B thường gắn 1 hợp đồng với 1 nhóm nguyên liệu hẹp.
- AC1: Given tôi chọn 1 nhà cung cấp và đính kèm danh sách ≥50 SKU với giá/DPO riêng từng SKU, When ký, Then `SupplyAgreement` lưu đúng bảng giá theo SKU, không ép toàn bộ danh sách dùng 1 giá/DPO chung.
- Priority: Should (M7) | Phụ thuộc: US-086 | LO: Nhóm B | Module: M-14, M-37 (tổng quát hóa)

**US-092 — Báo cáo Daily POS cho Retail (tổng quát hóa US-012)**
Là ARC-01 ngành Retail, tôi muốn xem báo cáo ngày hiển thị đúng thuật ngữ Retail (số SKU bán ra, không phải "số đơn/món"), với cột `ShrinkageLoss` thay cho cột hao hụt bếp.
- AC1: Given ngày game đã đóng sổ của 1 công ty Retail, When mở Daily report, Then báo cáo dùng cùng khung `KpiSnapshot`/`JournalEntry` của US-012 nhưng nhãn cột và nhóm chỉ số đổi theo `BusinessModel` (đọc từ Economic Profile "Margin-based" — xem Brief #06 Mục 4.1), không tạo bảng báo cáo riêng hoàn toàn mới.
- Priority: Should (M7) | Phụ thuộc: US-090, US-089 | LO: Nhóm F | Module: M-20, M-21

**US-093 — HUD Dashboard nhận diện đúng `BusinessModel=Retail`**
Là ARC-01 ngành Retail, tôi muốn HUD Dashboard hiển thị đúng bộ KPI Retail (ví dụ DIO nổi bật, không hiển thị "số món bán ra") thay vì tái dùng y nguyên bộ KPI F&B.
- AC1: Given `Company.businessModelId = Retail`, When mở Tablet HUD Dashboard, Then bộ 3 số sống còn (Cash/Net Profit/Economic Profit) vẫn giữ nguyên vị trí như F&B (Economic Profile "Margin-based" dùng chung CM/BEP/EP — Brief #06 Mục 4.1), nhưng khu vực cảnh báo bên dưới ưu tiên hiển thị `DIO theo SKU` (US-088) thay cho cảnh báo hao hụt bếp.
- Priority: Should (M7) | Phụ thuộc: US-088 | LO: Nhóm A/B | Module: M-20 (liên kết cảnh báo thiết kế quan trọng nhất của Brief #06 Mục 4.3 — HUD phải đổi bộ KPI theo `BusinessModel`, không chỉ đổi số)

---

### 4.26. Epic E-36 — Định dạng F&B & Kênh phục vụ *(mới v1.5, DEC-080..087, Brief #07)*

> Toàn bộ 5 story dưới đây chạy **bên trong** `BusinessModel=F&B` (không áp dụng cho Retail/Dịch vụ cá nhân/E-commerce/SaaS ở MVP). Trục A (`FnbFormat`) là lựa chọn 1 lần, bất biến, thuộc `Company`. Trục B (`OrderChannel`) là biến vận hành theo từng `Order`, điều chỉnh liên tục.

**US-094 — Chọn định dạng F&B (`FnbFormat`) lúc thành lập công ty**
Là ARC-01 vừa chọn `BusinessModel=F&B` (US-084 AC6), tôi muốn chọn 1 trong 5 định dạng F&B hoặc Khác/Tự do ngay lúc thành lập, để toàn bộ yêu cầu mặt bằng, thời gian chiếm bàn, và độ phù hợp giao hàng hiển thị đúng ngay từ Bước 1 khảo sát mặt bằng (US-001).
- AC1 *(DEC-080)*: Given tôi vừa xác nhận `businessModelId=F&B`, When màn "Chọn Định dạng F&B" mở ra, Then hệ thống hiển thị đúng 6 ô lựa chọn: **Quán lẩu, Quán nước/Cà phê, Quán ăn vặt, Quán cơm, Phở văn phòng, Khác/Tự do**; ô "Khác/Tự do" được đánh dấu rõ "Giữ nguyên baseline gốc — không có yêu cầu/ràng buộc bổ sung" để không phá vỡ các kịch bản gốc đã kiểm toán (DEC-087).
- AC2 *(DEC-081)*: Given tôi mở chi tiết 1 trong 5 định dạng mới, When xem, Then hệ thống hiển thị tối thiểu 5 thuộc tính định hướng: độ nhạy mặt bằng, m²/chỗ ngồi tối thiểu, thời gian chiếm bàn trung bình, độ tập trung theo giờ (peak concentration), và `deliverySuitability` (Thấp/Trung bình/Cao) — mọi số liệu chưa chốt hiển thị kèm nhãn `[GIA DINH]` theo đúng DoR Mục 9.1.
- AC3 *(DEC-082)*: Given tôi xem chi tiết **Quán lẩu**, When xem dòng `deliverySuitability`, Then hệ thống hiển thị **Thấp** kèm giải thích ngắn "món cần nấu tại bàn, khó đóng gói nguyên trạng — không bị cấm giao hàng nhưng CM giao hàng sẽ thấp hơn hẳn dine-in" — không hard-lock kênh Delivery cho Quán lẩu (dạy bằng hệ quả số liệu, không chặn thủ công).
- AC4 *(bất biến, tương tự BR-042)*: Given tôi đã xác nhận 1 `FnbFormat` cho công ty, When tôi mở lại màn này từ Settings sau khi công ty đã có giao dịch đầu tiên, Then hệ thống không hiển thị tùy chọn đổi định dạng — chỉ hiển thị thông tin hiện tại ở dạng chỉ-đọc kèm lý do (mở công ty mới nếu muốn đổi định dạng, tương tự BR-043).
- AC5: Given tôi xác nhận 1 định dạng, When xác nhận, Then hệ thống ghi `Company.fnbFormat` và chuyển sang US-001 (khảo sát mặt bằng) — không có bước trung gian nào khác.
- Priority: Must | Phụ thuộc: US-084 | LO: Nhóm D (Chi phí cơ hội — định dạng quyết định cả mặt bằng và vận hành) | Module: M-19, M-26

**US-095 — Bật/tắt nhận đơn qua 1 hoặc nhiều nền tảng giao hàng (`DeliveryPlatformProfile`)**
Là ARC-01, tôi muốn bật/tắt nhận đơn qua từng nền tảng giao hàng mô phỏng độc lập, để kiểm soát tỷ trọng kênh Delivery theo khả năng bếp của tôi.
- AC1 *(DEC-086)*: Given màn "Kênh Giao hàng" hiển thị danh sách `DeliveryPlatformProfile` (tên mock, không dùng thương hiệu thật ngoài game), When tôi xem từng nền tảng, Then mỗi nền tảng hiển thị rõ `commissionRate` (% hoa hồng) và `slaDeliveryMinutes` (SLA giao hàng) trước khi tôi bật.
- AC2: Given tôi bật 1 nền tảng, When xác nhận, Then Store của tôi bắt đầu nhận `Order{channel=Delivery}` gắn `platformProfileId` đó ngay từ tick tiếp theo; tôi có thể bật đồng thời nhiều nền tảng.
- AC3: Given tôi tắt 1 nền tảng đang có đơn chưa hoàn tất, When tắt, Then các đơn đang xử lý vẫn hoàn tất theo nền tảng cũ, chỉ đơn **mới** từ tick xác nhận tắt không còn đến từ nền tảng đó — không hủy đơn đang chạy.
- AC4: Given tôi chưa bật bất kỳ nền tảng nào, When khách cố đặt `Order{channel=Delivery}`, Then hệ thống chặn tạo đơn và hiển thị "Quán chưa nhận đơn giao hàng" — Dine-in/Takeaway không bị ảnh hưởng.
- Priority: Must | Phụ thuộc: US-094 | LO: Nhóm A/B (kênh phân phối thay đổi biên lợi nhuận) | Module: M-16

**US-096 — Cấu hình chính sách ai chịu phí ship**
Là ARC-01, tôi muốn chọn ai chịu phí vận chuyển (quán/khách/chia sẻ), để kiểm soát CM kênh Delivery giống chính sách thật ngoài đời (ví dụ khuyến mãi "miễn phí ship").
- AC1 *(DEC-084 #3)*: Given màn cấu hình chính sách ship, When tôi chọn 1 trong 3 chính sách — "Quán chịu toàn bộ", "Khách chịu toàn bộ", "Chia sẻ (nhập % quán chịu, 0-100%)", Then hệ thống lưu `Store.shippingFeePolicy` và áp dụng ngay cho đơn Delivery kế tiếp, không hồi tố đơn đã hoàn tất.
- AC2: Given tôi chọn "Chia sẻ" với 50% quán chịu, When một đơn Delivery hoàn tất, Then CM của đơn đó trừ đúng 50% phí ship đã cấu hình, hiển thị rõ dòng "Phí ship (phần quán chịu)" tách biệt khỏi phí nền tảng và bao bì trong chi tiết CM đơn.
- AC3: Given tôi đổi chính sách từ "Khách chịu toàn bộ" sang "Quán chịu toàn bộ" giữa kỳ báo cáo, When mở báo cáo CM theo kênh (US-097), Then biểu đồ CM Delivery thể hiện rõ điểm gãy (breakpoint) tại tick đổi chính sách, không làm mượt số liệu che giấu thay đổi.
- Priority: Must | Phụ thuộc: US-095 | LO: Nhóm A (Unit Economics — ai trả phí quyết định ai hưởng CM) | Module: M-07, M-16

**US-097 — Xem báo cáo CM tách theo kênh (Dine-in / Takeaway / Delivery)**
Là ARC-01, tôi muốn xem CM tách riêng theo từng kênh phục vụ, không gộp chung, để biết kênh nào đang nuôi quán và kênh nào đang ăn vào lãi.
- AC1 *(DEC-084)*: Given tôi mở báo cáo tuần/tháng (tổng quát hóa US-013/US-014), When xem mục "CM theo kênh", Then hệ thống hiển thị 3 cột riêng biệt `CM_dinein`, `CM_takeaway`, `CM_delivery` — mỗi cột trừ đúng chi phí đặc thù của kênh đó (Delivery trừ thêm phí nền tảng + bao bì + phần ship quán chịu theo US-096; Dine-in/Takeaway không có 3 khoản này).
- AC2: Given `CM_delivery` âm trong khi `CM_dinein` dương, When mở Dashboard, Then cảnh báo đỏ xuất hiện riêng cho kênh Delivery (không gộp vào cảnh báo CM tổng của US-007), đúng nguyên tắc "không gộp" của DEC-084.
- AC3: Given tôi mở What-If Simulator (US-016), When tôi thử giả định "tăng tỷ trọng Delivery lên X%", Then kết quả mô phỏng dùng đúng `CM_delivery` thật của Store, không dùng số CM trung bình chung.
- Priority: Must | Phụ thuộc: US-096, US-013 | LO: Nhóm A/B | Module: M-20, M-21

**US-098 — Cảnh báo tỷ trọng giao hàng vượt ngưỡng rủi ro (ưu tiên Quán lẩu)**
Là ARC-01 ngành Quán lẩu (`deliverySuitability=Thấp`), tôi muốn được cảnh báo khi tôi đẩy tỷ trọng đơn Delivery lên quá cao, để không vô tình phá vỡ unit economics của chính định dạng tôi chọn.
- AC1 *(DEC-082)*: Given `FnbFormat=HotPot` và tỷ trọng đơn `Delivery`/tổng đơn trong 7 ngày game vượt ngưỡng cấu hình (ví dụ 40%, số thật do Chuyên gia Kinh tế chốt), When hệ thống tính cuối mỗi ngày, Then cảnh báo đỏ xuất hiện trên Dashboard kèm số liệu cụ thể: tỷ trọng hiện tại, `CM_delivery` trung bình, và so sánh với `CM_dinein` cùng kỳ — không chặn hành động, chỉ cảnh báo bằng số (đúng nguyên tắc "số liệu thắng cảm tính", Mục 5 §4 `00_dieu_le_doi_ngu.md`).
- AC2: Given `FnbFormat` khác Quán lẩu (ví dụ Quán nước/Cà phê có `deliverySuitability=Cao`), When tỷ trọng Delivery tương đương vượt 40%, Then hệ thống KHÔNG hiển thị cảnh báo này — ngưỡng rủi ro là thuộc tính của từng `FnbFormat` (đọc từ `deliverySuitability`), không áp dụng đồng nhất cho mọi định dạng.
- AC3: Given cảnh báo đã xuất hiện ≥3 kỳ báo cáo liên tiếp mà người chơi không thay đổi tỷ trọng, When tính Post-Mortem kỳ tiếp theo (nếu công ty gặp khó khăn CM), Then hệ thống có đủ dữ liệu để liên kết nguyên nhân "tỷ trọng giao hàng vượt ngưỡng của định dạng Quán lẩu" vào khung phân rã N1-N4 (BR-031), không phải một lý do mơ hồ.
- Priority: Should | Phụ thuộc: US-097, US-094 | LO: Nhóm A (Unit Economics theo định dạng) | Module: M-20, M-23

### 4.27. Epic E-37 — Phố sống động / Living Street *(mới v1.10, DEC-103..109, Brief #09)*

> **Nguyên tắc (DEC-104/105):** Sim Core là nguồn sự thật; client chỉ vẽ lại luồng sự kiện. Mọi đồng tiền vẫn đi qua Ledger (DEC-095/096), sổ mỗi Company độc lập (DEC-092/BR-046/BR-050). Hình ảnh không bao giờ sinh ra con số kinh tế.
> **Phạm vi MVP (DEC-109):** 1 phố × 1–3 quán F&B × vài chục khách đồng thời (số cụ thể: BR-051) × 5–8 loại sự cố (Mục 4.27.3). Nhiều phố/đám đông lớn/nhiều người chơi cùng 1 phố ở quy mô lớn = **Won't (mốc sau)**.
> **Quy ước nhãn:** `[GIA DINH]` = số tạm do BA/Tech Lead đề xuất, chờ chốt; `[CHỜ ECONOMIST]` / `[CHỜ GIẢNG VIÊN]` = phụ thuộc tài liệu chưa có (v1.10.3: **không còn ô nào** trong Epic E-37; quy ước giữ cho story mới). Cột "Slice" tham chiếu Mục 11 (VS1..VS5). "Bài học"/"Chỉ số" là bắt buộc theo nguyên tắc BA: mỗi tính năng gắn 1 bài học khởi nghiệp + 1 chỉ số kinh tế.

#### 4.27.1. Bản đồ story × MoSCoW (DEC-109)

| Story | Tên ngắn | MoSCoW | Slice sớm nhất | Lý do xếp hạng |
| :-- | :-- | :-- | :-- | :-- |
| US-099 | Khách đi phố, vào quán hay đi qua | **Must** | VS1 | Không có thì không có "phố sống" |
| US-100 | Khách trong quán: xếp hàng → gọi → chờ → nhận → trả tiền → rời | **Must** | VS1 | Lõi yêu cầu gốc của chủ dự án |
| US-101 | Click 1 khách xem hành trình + lý do bỏ về | **Must** | VS2 | Biến "quan sát" thành "học": thấy NGUYÊN NHÂN mất khách |
| US-102 | Thấy sự cố phát sinh | **Must** | VS1 | DEC-106 |
| US-103 | Phản ứng sự cố & hệ quả | **Must** | VS1 (1 bộ lựa chọn) | Ra quyết định dưới áp lực là bài học trung tâm |
| US-104 | Zoom toàn phố ↔ trong quán | **Must** | VS2 (VS1 chỉ 1 mức) | DEC-107 yêu cầu ≥ 2 mức camera |
| US-105 | Thấy quán lân cận/đối thủ | **Should** | VS3 | MVP vẫn chơi được với 1 quán; nhưng bài học cạnh tranh cần có |
| US-106 | Dòng người đi đường theo mật độ Region thật | **Must** | VS1 (hồ sơ giờ cố định) → VS3 (Region thật) | Nguồn nhu cầu; gắn Brief #05 |
| US-107 | Điều khiển đòn bẩy trong cảnh rồi quan sát hệ quả | **Must** | VS1 (1 đòn bẩy: số nhân sự) → VS3 (đủ 4) | Yêu cầu Brief #09 §2 |
| US-108 | "Vì sao?" — đối chiếu số ngày ↔ sự kiện | **Must** | VS1 (kiểm thử tự động) → VS2 (UI) | DEC-105; không có thì cảnh và bảng lệch nhau |
| US-109 | Tạm dừng / tốc độ (tập lái) | **Must** | VS1 | Không dừng được thì không xem kịp |
| US-110 | Replay sự kiện (tập lái) | **Should** | VS4 | Có giá trị học rất cao nhưng cần snapshot + log hoàn chỉnh |
| US-111 | Mất kết nối → khôi phục snapshot + delta | **Must** | VS2 | Server-authoritative (DEC-104) bắt buộc có |
| US-112 | Giới hạn khách hiển thị / LOD | **Must** | VS1 (cap cứng) → VS4 (LOD đầy đủ) | Chống quá tải nhận thức + ngân sách web |
| US-113 | Giờ game + tên buổi + giờ mở cửa kế tiếp | **Must** | VS1 | DEC-118 |
| US-114 | Cảnh đổi ánh sáng/khách/biển hiệu mượt theo buổi | **Must** | VS1 | DEC-117 |
| US-115 | Nhu cầu đổi theo buổi × `FnbFormat` | **Must** | VS1 (cố định) → VS3 | DEC-116 |
| US-116 | Mở/đóng cửa, ca theo giờ, qua nửa đêm, chuyển ngày | **Must** | VS2 → VS3 | DEC-116, BR-059 |
| US-117 | Tạm dừng/tăng tốc, hiệu ứng buổi vẫn đúng | **Must** | VS1 | DEC-118 |
| US-118 | Chuyển 3 chế độ camera (Tổng quan · TPP · FPP) | **Must** | VS2 (VS2.2) | Yêu cầu gốc Phụ lục B; DEC-153/155. VS1 chỉ 1 camera Tổng quan |
| US-119 | Avatar chủ quán: di chuyển, nhìn tự do, va chạm | **Must** | VS2 (VS2.2) | DEC-156 |
| US-120 | Nhắm/bấm vào khách, quầy, POS, ray phiếu → thẻ "pull" | **Must** | VS2 (VS2.2) | DEC-152; giữ nguyên tắc pull của Giảng viên |
| US-121 | Chống say chuyển động + lưu tùy chọn camera | **Must** (AC1–3) / **Should** (AC4–5) | VS2 (VS2.2) | DEC-156; FPP không thoải mái thì không dùng |
| US-122 | Avatar/camera không ảnh hưởng mô phỏng (bất biến) | **Must** | VS2 (VS2.2) | DEC-151/BR-060; chặn "avatar đổi số" |
| US-123 | Tình huống khác nhau giữa người chơi và giữa các ngày (tái lập theo hạt giống, ngày đặc biệt có tên) | **Must** | VS1 (VS1.7: nối bộ sinh vào engine chế độ S) | DEC-164/165/168; không có thì mọi người chơi gặp cùng một kịch bản |
| US-124 | Phủ bài học: người chơi gặp cả "nên thuê" lẫn "không nên thuê" | **Must** | VS1 (bộ sinh + test thống kê VS1.7; telemetry VS1.8) | DEC-166/169/173; ngẫu nhiên mà không phủ thì 78% người chơi không bao giờ học được LO-85 |
| US-125 | Tua nhanh tới sự kiện kế tiếp (tập lái) | **Should** | VS2 | DEC-174; rút 21 ngày game từ ≈ 8,4 giờ (1x) xuống vài phút mà không đổi hash |
| *Avatar có tác động kinh tế (đứng quầy phục vụ, tăng công suất)* | — | **Won't** (MVP; cần Brief riêng) | — | DEC-151; O-12 |
| *Đòn bẩy marketing & mặt bằng trong cảnh* | — | **Could** | VS5 | Không nằm trong 4 đòn bẩy lõi của MVP; ghi chú US-107 AC6 |
| *Nhiều phố / nhiều người chơi cùng phố quy mô lớn* | — | **Won't** (mốc sau) | — | DEC-109 |

#### 4.27.2. User story & Acceptance Criteria

**US-099 — Xem khách xuất hiện, đi trên phố và quyết định vào quán hay đi qua**
Là ARC-01, tôi muốn thấy từng khách xuất hiện, đi dọc vỉa hè rồi rẽ vào quán tôi hoặc đi qua, để hiểu "lượng khách" là kết quả của từng quyết định chứ không phải một con số cho trước.
- AC1 *(DEC-103)*: Given 1 `Street` đang chạy, When Sim sinh 1 `CustomerAgent`, Then stream phát đúng 1 `CustomerJourneyEvent{type=Spawned}` tại tick T, và hành trình kết thúc bằng đúng 1 sự kiện cuối thuộc {`LeftStore`, `PassedBy`, `BalkedAtDoor`, `BalkedInQueue`, `AbandonedWaiting`, `PaymentFailedExit`, `Despawned`}; không có `CustomerAgent` nào có 2 sự kiện cuối hoặc 0 sự kiện cuối khi đã `Despawned`.
- AC2: Given khách đến trước cửa 1 `Storefront` đang mở, When Sim chạy quyết định, Then phát `StoreDecision{decision ∈ {Enter, PassBy}, reasonCode}`; 100% quyết định `PassBy` có `reasonCode` khác null, thuộc {`PriceTooHigh`, `QueueTooLong`, `OutOfStock`, `NotInterested`, `CompetitorPreferred`, `StoreClosed`} (danh mục mở rộng được, Giảng viên duyệt thêm).
- AC3: Given kết thúc 1 ngày game, When đối chiếu, Then `Σ Spawned = Σ(khách có sự kiện cuối) + Σ(khách còn trên phố lúc chốt ngày)` — không mất khách; tỷ lệ vào quán `Enter/(Enter+PassBy)` hiển thị trên HUD khớp 100% (sai số 0) với đếm sự kiện.
- AC4 *(edge)*: Given quán đóng cửa (ngoài giờ/nghỉ), When khách đến cửa, Then `PassBy` với `reasonCode=StoreClosed`, không tạo `Order`, không có `JournalEntry`.
- AC5 *(determinism, D-06)*: Given cùng `seed` + cùng chuỗi lệnh người chơi, When chạy 2 lần, Then hash của chuỗi `CustomerJourneyEvent` giống nhau 100%.
- Priority: **Must** | Slice: VS1 | Phụ thuộc: US-106 | LO: **LO-96, LO-92** (Giảng viên v0.8.1 §30.3/§30.10.2; nhu cầu là chuỗi quyết định, không phải hằng số; bộ đếm phễu mở ở U5) | Module: M-08, M-09 | Bài học: nhu cầu không tự có — khách chọn dựa trên giá, hàng đợi, đối thủ | Chỉ số: tỷ lệ chuyển đổi cửa quán (Enter ÷ lượt qua cửa), tỷ lệ `PassBy` theo `reasonCode`

**US-100 — Xem khách trong quán: xếp hàng, gọi món, chờ, nhận, thanh toán, rời đi**
Là ARC-01, tôi muốn thấy khách trong quán đi hết hành trình phục vụ, để thấy chỗ nghẽn thật của quầy/bếp thay vì chỉ đọc thời gian chờ trung bình.
- AC1 *(DEC-103)*: Given khách đã `Enter`, When phục vụ, Then chuỗi sự kiện đúng thứ tự `JoinedQueue → OrderPlaced → PrepStarted → PrepCompleted → Served → PaymentCompleted → LeftStore`; riêng thứ tự thanh toán (trả trước/sau khi nhận món) cấu hình theo `FnbFormat` `[GIA DINH]` nhưng `PaymentCompleted` luôn xảy ra trước `LeftStore`, và `tick` không bao giờ giảm trong 1 hành trình.
- AC2: Given `OrderPlaced`, Then payload mang `orderId` trùng 1 `Order` thật (§7.2), `channel ∈ {DineIn, Takeaway}`, các dòng `unitPrice` bằng giá niêm yết **tại tick đặt** (BR-055).
- AC3 *(DEC-095/096)*: Given `PaymentCompleted`, Then có đúng 1 bút toán doanh thu qua `LedgerOutbox → LedgerSystem` của **đúng company chủ quán** (BR-046/BR-050) với `idempotencyKey` theo `orderId`; replay/reconnect/gửi lại không tạo thêm bút toán thứ 2 (kiểm bằng đếm `JournalEntry` theo `orderId` = 1).
- AC4: Given khách chọn tiền mặt/QR/thẻ, When trả tiền, Then `PaymentCompleted.payload.method` hiển thị đúng bằng biểu tượng trên đầu khách; `method` ảnh hưởng thời gian xử lý quầy theo Economist 18.3.3–18.3.4: thời gian trả `t_pay^(0)` × `m_m` (tiền mặt 1,20; QR 0,80; thẻ 1,00), phí MDR `μ_m` (0; 110; 210 bp), tỷ trọng 45/44/11% (`η_cashless` = 5.500 bp).
- AC5 *(Delivery, DEC-085/BR-044)*: Given `Order{channel=Delivery}`, Then không có khách đi bộ vào quán; cảnh hiển thị đơn trong `KitchenQueue` dùng chung và 2 sự kiện `ShipperArrived`, `ShipperPickedUp`; `CustomerAgent.mode=RemoteOrder`.
- AC6 *(edge — hết món)*: Given món khách muốn đang `OutOfStock`, When đến lượt gọi, Then không tạo `Order`; khách phát `BalkedInQueue{reasonCode=OutOfStock}` hoặc đổi sang món khác (`OrderPlaced` với món mới) theo persona — không bao giờ bán quá tồn kho (M-11).
- AC7 *(edge — chờ quá lâu)*: Given thời gian chờ vượt kiên nhẫn của khách (`θ_balk` = 0,20, `L_tol` = 4, `T_pat` = 7 phút × nhân phân khúc 2.8, `T_cancel` = 25 phút — `01` §1.4/§3.3/§18.3.2; **chỉ đo trên thời gian chờ trước `PrepStarted`**, §18.8.6(6)), When vượt, Then `AbandonedWaiting{reasonCode=WaitedTooLong}`, `Order → Cancelled`; nếu đã `PrepStarted` thì phần nguyên liệu đã dùng ghi vào hao hụt (`JournalEntry` loại Wastage), nếu chưa thì không phát sinh chi phí.
- Priority: **Must** | Slice: VS1 | Phụ thuộc: US-099 | LO: **LO-85** (nút thắt hành trình khách; KN-48; công suất phục vụ, Little's Law) | Module: M-09, M-10, M-11, M-12 | Bài học: nút thắt phục vụ nằm ở một trạm cụ thể (quầy/bếp/thanh toán), không phải "quán chậm" chung chung | Chỉ số: thời gian chờ trung bình & P90, tỷ lệ bỏ về, độ dài hàng đợi, `StationUtilization`

**US-101 — Click 1 khách cụ thể để xem hành trình và lý do bỏ về**
Là ARC-01, tôi muốn chọn 1 khách và đọc lại cả hành trình của người đó, để biết chính xác vì sao tôi mất hoặc giữ được khách này.
- AC1: Given tôi click 1 `CustomerAgent`, When panel mở, Then hiển thị 100% `CustomerJourneyEvent` của agent đó theo thứ tự tick (tick game, loại sự kiện, `storefrontId`, `reasonCode`), trong ≤ 1 giây `[GIA DINH]`.
- AC2: Given khách có outcome bỏ về (`PassBy`/`Balk*`/`Abandoned*`/`PaymentFailedExit`), When xem panel, Then hiển thị **1 lý do chính** (`reasonCode` của sự kiện cuối) kèm **số đối chiếu đo được** từ sự kiện (ví dụ "chờ 9 phút > kiên nhẫn 7 phút", "giá niêm yết 45.000 VND > ngưỡng chấp nhận 40.000 VND", "hàng đợi nhìn thấy 8 người > ngưỡng 5") — không hiển thị câu giải thích bài học (Giảng viên: tự rút ra, không popup giảng giải).
- AC3 *(BR-050)*: Given khách của quán khác (không phải của tôi), When tôi click, Then chỉ thấy phần hành trình **công khai** (đi vào/ra quán nào, hàng đợi nhìn thấy từ ngoài, giá niêm yết) — không thấy `OrderPlaced`/`Money`/ngưỡng nội bộ của công ty khác; trường hợp khách rời quán tôi để sang đối thủ (`CompetitorPreferred`) thì thấy so sánh trên **thuộc tính công khai** của 2 quán.
- AC4: Given bảng "Lý do bỏ về trong ngày", When tôi chọn 1 lý do, Then danh sách khách bị lọc đúng theo `reasonCode`, và tổng số = đếm sự kiện (BR-048); click 1 dòng nhảy camera tới khách đó nếu còn trên phố.
- AC5 *(edge)*: Given khách đã `Despawned`, When tôi mở từ bảng lý do, Then vẫn xem được hành trình (nhãn "đã rời phố"); nhật ký lưu tối thiểu 7 ngày game `[GIA DINH]`; sau đó chỉ còn số liệu tổng hợp.
- AC6: Tên hiển thị của khách là nhãn persona + mã (ví dụ "Nhân viên văn phòng #0231"), không dùng tên người thật/UGC.
- AC7 *(v1.10.3, DEC-142; việc B-2)*: Given khách nền cosmetic (client sinh tất định, không `agentId`), When tôi click, Then **không** mở panel hành trình mà hiện tooltip "không có ý định mua"; khách nền không xuất hiện trong bảng lý do bỏ về, không có sự kiện trong stream và không vào hash.
- Priority: **Must** | Slice: VS2 | Phụ thuộc: US-099, US-100 | LO: **LO-85, LO-91** (chẩn đoán nguyên nhân gốc, vòng O-H-T-X) | Module: M-09, M-35 | Bài học: tìm nguyên nhân mất khách trước khi sửa giá/menu | Chỉ số: phân bố `reasonCode` của khách bỏ về; `CMLoss` quy theo từng lý do

**US-102 — Thấy sự cố phát sinh tại quán**
Là ARC-01, tôi muốn thấy sự việc bất ngờ xảy ra ngay trong cảnh (đông đột xuất, hết hàng, nhân viên nghỉ...), để có cảm giác điều hành thật chứ không phải xem báo cáo.
- AC1 *(DEC-106)*: Given điều kiện kích hoạt của 1 `IncidentType` đã bật được thỏa, When `EventDirector` sinh sự cố, Then phát `IncidentStarted{incidentTypeCode, severity}`; HUD hiện thẻ sự cố trong ≤ 1 tick game, có dấu hiệu gắn vị trí trong cảnh (biểu tượng tại quầy/cửa/bếp) và hiển thị: tên, biểu tượng và đồng hồ đếm ngược `responseWindowTicks` *(v1.10.8: giá trị đếm ngược = `t_deadline − 1 − v` theo US-103 AC4e, DEC-182)*. *(v1.10.2, nguyên tắc "pull" của Giảng viên §30.2)* **Số tác động đang diễn ra** (ví dụ "đã mất 3 khách ≈ …đ", số thật từ sự kiện) chỉ hiện khi người chơi **chạm** thẻ/hiện tượng, không đẩy ra sẵn.
- AC2: Given thẻ sự cố, Then chỉ nêu **sự việc và dữ kiện**; không có popup giảng giải bài học (bài học tới qua Post-Mortem E-13 và qua việc người chơi tự quan sát — theo định hướng Giảng viên Brief #09 §4).
- AC3 *(trần sự cố, Giảng viên §30.6.3)*: Given ≥ 2 sự cố đang `Active` trên 1 quán, When 1 sự cố mới đủ điều kiện, Then sự cố mới xếp hàng/hoãn; quá hạn thì chỉ ghi 1 dòng vào Sổ cái ngày (không hiện cảnh); tại 1 thời điểm chỉ ≤ 1 sự cố mang biểu tượng/nhấn nhá "đang dạy"; mỗi `IncidentType` có `cooldownTicks`; giãn cách ≥ 1 tuần game `[GIA DINH]` giữa lần xuất hiện đầu tiên của 2 loại sự cố khác nhau.
- AC3b *(dấu vết dự báo)*: Given sự cố có "dấu vết dự báo" (cột điều kiện Mục 4.27.3), Then dấu vết được vẽ **trước** `IncidentStarted` (ví dụ hàng chờ tăng dần, chip "sắp hết") — không bật biểu tượng sự cố khi chưa có dấu vết quan sát được.
- AC4 *(BR-049)*: Given 1 `IncidentType` chưa được Giảng viên duyệt LO hoặc chưa mở khóa theo giai đoạn, Then không bao giờ được sinh trong build phát hành (cờ `enabled=false`).
- AC5 *(determinism)*: Sự cố dùng `RngStream.EventDirector` theo seed; cùng seed + cùng trạng thái → cùng thời điểm kích hoạt.
- AC6 *(v1.10.5, vòng đời INC-01 — BUG-016, `01` §18.10.3)*: Given INC-01 đang `Active` tại τ, When đồng thời 10 phút liền không có lượt bỏ về **và** τ ≥ `start + 30` (hoặc ≥ `k + 10` nếu có `ADD_STAFF` áp dụng ở tick k), Then phát `IncidentResolved`; Given quán đóng cửa, Then `IncidentResolved{resolution=Expired}` ngay (và đây là trường hợp duy nhất mang mã Expired); Given sự cố đã kết thúc, Then chỉ bật lại khi có ≥ 3 lượt bỏ **mới** trong 10 phút. Đo được bằng T19 (0 vi phạm). *(v1.10.7)* Edge: (a) sàn khi có `ADD_STAFF` ở k là `k + 10` **kể cả khi sớm hơn `start + 30`** (ví dụ k = start+6 ⇒ sớm nhất start+16; DEC-180); (b) "10 phút liền" = lượt bỏ gần nhất cách đầu tick τ **hơn 600 giây** (lượt bỏ ở đúng `T − 600` vẫn tính; DEC-179, TC-INC-13); (c) Given tại tick đóng cửa điều kiện kết thúc tự nhiên cũng thỏa, Then `resolution` = Player/Auto, không Expired (DEC-178, TC-INC-12); trong mọi trường hợp 0 sự cố sống sang tick sau đóng cửa.
- AC7 *(v1.10.5, tần suất — oracle T20, fixture F1)*: Given fixture F1 (`N_region`=4, `I`=360, Erlang-4, 1 nhân viên, không phản hồi), Then INC-01 phát sinh ở ≈ **40% số ngày thứ Tư** (0,49 sự cố/ngày) và ≈ **74% số ngày thứ Sáu** (1,23 sự cố/ngày); dung sai ±8 điểm % (M ≥ 400 ngày) và ±25% tương đối cho sự cố/ngày. Cấu hình mặc định (`N`=8) **không** tự sinh INC-01 (≈ 3% ngày) — đúng thiết kế. *(v1.10.6, DEC-164/176: AC7 là **oracle chế độ D** (`ScenarioMode=Fixed`) cho cơ chế; ở chế độ S (chơi thật) không có "ngày F1" cố định — INC-01 xuất hiện theo phân phối của US-123/US-124; người chơi thật không bị gán fixture.)*
- Priority: **Must** | Slice: VS1 (1 loại: INC-01) → VS2 (2 loại) → VS3 (5 loại Must) → VS4 (7 loại) | Phụ thuộc: US-100, M-23 | LO: theo từng `IncidentType` (Mục 4.27.3; KN-47..53/LO-85..92 của Giảng viên §30) | Module: M-23, M-35 | Bài học: vận hành thật luôn có bất ngờ — dự phòng công suất/tiền mặt là chi phí có giá trị | Chỉ số: số sự cố/ngày game, thời gian từ `IncidentStarted` đến `IncidentResolved`, `CMLoss` do sự cố

**US-103 — Phản ứng sự cố và thấy hệ quả của lựa chọn**
Là ARC-01, tôi muốn chọn cách xử lý sự cố rồi thấy ngay hệ quả trong cảnh và trong sổ sách, để học đánh đổi dưới áp lực thời gian.
- AC1: Given thẻ sự cố mở, Then liệt kê 2–4 lựa chọn (`choiceCode`) của `IncidentType`, mỗi lựa chọn kèm chi phí/hệ quả dự báo dạng **khoảng** (không lộ kết quả chính xác), và luôn có lựa chọn "Không làm gì".
- AC2 *(BR-049)*: Given tôi chọn 1 phương án, When Command được xử lý, Then ghi 1 `Decision` (§7.2, `eventId` = Event của Incident); trong ≤ 1 tick phát sinh ≥ 1 `JournalEntry` (`sourceIntent` chứa `incidentId`) **hoặc** bản ghi `CMLoss` gắn `incidentId`; số trên HUD thay đổi khớp Ledger đến từng minor unit.
- AC3 *(idempotent, BR-052)*: Given tôi bấm lựa chọn 2 lần/gửi lại sau mất mạng, Then chỉ 1 `Decision` và 1 bộ bút toán được tạo (khóa `(incidentId, playerId)`).
- AC4 *(BR-053)*: Given hết `responseWindowTicks` mà tôi chưa chọn (kể cả đang offline), Then áp `DefaultResponse` của loại sự cố, `Decision.source=Auto`, thẻ hiển thị "đã tự xử lý do không phản hồi" kèm hệ quả. *(v1.10.5, BUG-016)* Vì sự cố có sàn `start+30` (US-102 AC6) nên cửa sổ 30 tick **luôn** hiện đủ; phản hồi gửi sau khi sự cố đã kết thúc (không còn `Active`) bị từ chối với lý do "sự cố đã kết thúc" — **không** bị bỏ im lặng. *(v1.10.8, hợp đồng mã từ chối — BUG-022 đã cài ở VS1.6)* Lệnh áp ở tick ≥ `t_deadline` ⇒ `WindowClosed` (6, "đã hết thời gian phản hồi"); sự cố đã `IncidentResolved` ⇒ `IncidentEnded` (7, "sự cố đã kết thúc"); id chưa từng cấp ⇒ `UnknownIncident` (2); người chơi đã quyết ⇒ `AlreadyDecided` (3). Mọi mã từ chối: 0 `Decision`, 0 bút toán, `StateHash`/`EventLogHash` không đổi.
- AC4d *(v1.10.8, BUG-027, DEC-181 — edge đóng cửa)*: Given sự cố mở lúc `start` và quán đóng cửa ở `t_close < start + 30`, When tôi gửi `ADD_STAFF` (hoặc bất kỳ phản hồi nào) sao cho tick áp dụng ≥ `t_close`, Then lệnh bị từ chối `WindowClosed`; `TempStaff` không đổi; 0 bút toán L4; sự cố kết thúc ở `t_close` theo DEC-178. Kiểm: F2 chế độ S hạt 10/12/18, gửi ở tick 1319 (áp 1320 = đóng cửa) ⇒ `WindowClosed` (trước sửa: `Accepted`, `TempStaff` = 1 suốt 240 phút quán đóng).
- AC4e *(v1.10.8, BUG-028, DEC-182 — thẻ không nói dối)*: Given tick đang hiển thị `v`, Then thẻ hiện "Còn `N` phút" với `N = t_deadline − 1 − v` (= số tick còn gửi lệnh được nhận); ở `v = t_deadline − 2` thẻ hiện "Còn 1 phút" và lệnh gửi khi đó được nhận (áp ở `t_deadline − 1`); ở `v ≥ t_deadline − 1` thẻ hiện "Hết thời gian phản hồi", mọi nút phản hồi vô hiệu kèm lý do. Online: lệnh tới server sau khi tick đã sang vẫn có thể bị `WindowClosed` — client phải hiển thị lý do, không im lặng. Tạm dừng (tập lái) ⇒ `N` đứng yên.
- AC4b *(v1.10.5, BUG-018, edge — đòn bẩy đã dùng hết)*: Given quán đã có nhân viên thời vụ đang làm và `MaxTempStaff` (=1) đã đạt, When tôi gửi `ADD_STAFF`, Then lệnh bị **từ chối** kèm lý do ("đã có nhân viên thời vụ", mã `TempStaffLimit`), **không** ghi `Decision{source=Player}`, không bút toán L4, không đổi `τ_min` của sự cố (không tính là "phản hồi thay đổi công suất"); nút ở thẻ hiển thị vô hiệu kèm lý do (cùng cơ chế AC5).
- AC4c *(v1.10.5, BUG-017, Split)*: Given bếp ở bố cục Split và còn vé chờ trong `KitchenQueue`, When `ADD_STAFF` tăng `c_kitchen` (+1 slot), Then slot mới **bắt đầu làm ngay trong tick đó** (`DequeueNext` → `PrepStarted`, BR-055); không có slot rảnh trong khi còn vé chờ.
- AC5 *(edge — tiền âm)*: Given lựa chọn tốn tiền (ví dụ gọi nhân viên thời vụ trả tăng ca) mà `Cash` khả dụng < chi phí, Then lựa chọn bị vô hiệu hóa kèm lý do "thiếu tiền mặt X VND" (không cho `Cash < 0`, trừ khi có thấu chi theo E-15); chia cho 0 (ví dụ 0 nhân viên) không gây lỗi — hiển thị "không đủ nhân lực".
- AC6: Given sự cố kết thúc, Then phát `IncidentResolved{outcome, totalCostMinor, cmLossMinor}`; dữ liệu đưa vào Post-Mortem (E-13) kèm `incidentId`, để nguyên nhân thất bại do sự cố truy ra được (bổ sung khung N1-N4, BR-031).
- Priority: **Must** | Slice: VS1 (bộ lựa chọn của INC-01) | Phụ thuộc: US-102, US-107 | LO: theo `IncidentType` (INC-01: KN-48/LO-85) | Module: M-23, M-34, M-19 (ví/Cash), M-24 | Bài học: mọi phản ứng có giá, "không làm gì" cũng là một quyết định có giá | Chỉ số: chi phí xử lý, `CMLoss` tránh được so với phương án mặc định, `Cash` sau sự cố

**US-104 — Zoom giữa toàn phố và trong quán**
Là ARC-01, tôi muốn chuyển giữa nhìn cả dãy phố và nhìn vào bên trong quán, để vừa thấy bức tranh cạnh tranh vừa thấy chỗ nghẽn trong bếp/quầy.
- AC1 *(DEC-107)*: Given đang ở mức `Street`, When tôi nhấn nút "Vào quán"/cuộn zoom vào quán của tôi, Then camera chuyển sang mức `Store` trong ≤ 1,0 giây `[GIA DINH]`; ngược lại với "Ra phố"; luôn đúng 2 mức tối thiểu.
- AC2: Given mức `Street`, Then HUD chỉ hiển thị chỉ số **công khai** của từng quán (độ dài hàng đợi nhìn thấy, rating công khai, giá niêm yết); Given mức `Store` (quán của tôi), Then hiển thị thêm chi tiết nội bộ (`KitchenQueue`, `StationUtilization`, `Omega`).
- AC3 *(BR-050)*: Given tôi zoom tới quán không phải của tôi, Then chỉ thấy mặt tiền + hàng đợi từ ngoài; không có nội thất/bếp/số nội bộ.
- AC4: Given sự cố đang `Active` ngoài khung hình, Then chỉ báo ở mép màn hình; click chỉ báo = nhảy camera tới sự cố.
- AC5 *(không đổi nghiệp vụ)*: Zoom/camera không thay đổi tick, không phát lệnh; hash trạng thái Sim trước/sau thao tác camera giống nhau.
- Priority: **Must** | Slice: VS1 (1 mức), VS2 (đủ 2 mức) | Phụ thuộc: US-099, US-100 | LO: **LO-92** (phễu phố) + §30.6 (chống quá tải nhận thức — mỗi mức chỉ hiển thị đúng thông tin cần) | Module: client Three.js (Designer 3D `phase2/02_pho_song_dong_visual_spec.md`), M-35 | Bài học: nhìn đối thủ (phố) và nhìn vận hành (quán) là 2 góc nhìn khác nhau cho 2 loại quyết định | Chỉ số: tỷ lệ thời gian ở mỗi mức camera (telemetry M-32) để Giảng viên đánh giá

**US-105 — Thấy quán lân cận / đối thủ trên phố**
Là ARC-01, tôi muốn thấy các quán bên cạnh và biết chúng đang làm gì, để hiểu vì sao khách đi qua quán tôi sang quán khác.
- AC1 *(DEC-107)*: Given mức `Street`, Then hiển thị mọi `Storefront` của phố (1–3 quán F&B ở MVP) kèm nhãn: tên (UGC hoặc NPC), `FnbFormat`, `ownerKind ∈ {Player, NPC}`, giá niêm yết trung bình, rating công khai, độ dài hàng đợi nhìn thấy; `Lot` trống hiển thị nhãn "Mặt bằng trống".
- AC2 *(BR-050)*: Không hiển thị doanh thu, CM, số khách tổng hợp, tồn kho, hay bất kỳ số Ledger nào của quán khác.
- AC3: Given đối thủ đổi giá/khuyến mãi/khai trương cạnh quán tôi, Then phát `NeighborChanged{storefrontId, change}` và cảnh hiển thị dấu hiệu trên quán đó; điều kiện này là cơ sở của `INC-08`.
- AC4: Given khách `PassBy` với `reasonCode=CompetitorPreferred`, When tôi click khách, Then thấy quán đối thủ khách đã chọn (US-101 AC3).
- AC5: HUD hiển thị chỉ số bão hòa "số quán cùng `FnbFormat` trên phố" (liên kết US mục 4.20 đối thủ & bão hòa), không có công thức riêng: số quán cùng `FnbFormat` đi vào tập xem xét `C_i` của MNL mở rộng (Economist 18.2, DEC-111) — sức hút giảm tự nhiên qua mẫu số.
- AC6 *(edge)*: Phố chỉ có 1 quán (của tôi) → panel đối thủ hiển thị "chưa có đối thủ trên phố", không lỗi, các chỉ số bão hòa = 0.
- Priority: **Should** | Slice: VS3 | Phụ thuộc: US-104, US-099 | LO: **LO-92** (cạnh tranh và định vị; INC-08/KN-53) | Module: M-08, M-35, M-38 (liên kết Lot ↔ sàn mặt bằng, chỉ đọc ở MVP) | Bài học: bão hòa thị trường và vị trí tương đối quyết định cầu | Chỉ số: tỷ lệ `PassBy(CompetitorPreferred)`, độ chênh giá niêm yết với đối thủ gần nhất

**US-106 — Dòng người đi đường theo mật độ thực của khu vực**
Là ARC-01, tôi muốn dòng người trên phố phản ánh đúng khu vực thật tôi chọn, để chọn mặt bằng có ý nghĩa thực tế.
- AC1 *(DEC-107, Brief #05)*: Given `Street` thuộc 1 `Region` cấp District, When Sim tính `PedestrianFlow`, Then mật độ nền lấy từ `Region.populationDensityPerKm2` và `economicZoneWeights[]` (BR-041, `Σ=100%`); UI hiển thị `source` (Official/Reference) và `asOfDate` của số mật độ (DEC-064).
- AC2: Given 1 ngày game, When đo `Spawned` theo giờ, Then đường cong số khách/giờ khớp `h(hour)` (`01_economic_model_spec.md` §2.3) trong sai số `ε` theo Economist 18.8.4/18.8.6: chế độ D **±1 khách/buổi/quán**; chế độ S trung bình `M` = 1000 hạt giống `ε = ⌈3√(E/M)⌉` (ví dụ E = 160 ⇒ ±1) (cùng kiểu kiểm thử M-08).
- AC3: Given `economicZoneWeights` có nhiều nhãn, Then `persona` của khách trộn theo trọng số (không chọn nhãn "nổi bật nhất" tùy ý, BR-041).
- AC4: Given đổi `Street` sang `Region` khác, Then lưu lượng và persona đổi theo; không có tên đường/quận hard-code trong UI (đọc từ `Region`/`Street.name`).
- AC5 *(edge — dữ liệu thiếu)*: Given `Region` thiếu mật độ hoặc mật độ = 0, Then chặn tạo/chạy `Street` với lỗi "Region thiếu dữ liệu mật độ", không chia cho 0, không chạy ngầm với 0 khách.
- Priority: **Must** | Slice: VS1 (hồ sơ giờ cố định `[GIA DINH]`), VS3 (nối Region thật) | Phụ thuộc: Epic E-01 (US-001), Brief #05 | LO: **LO-93, LO-92** (vị trí là chi phí cơ hội; đọc hồ sơ nhu cầu theo giờ) | Module: M-08 | Bài học: vị trí quyết định lưu lượng; tiền thuê cao chỉ hợp lý khi lưu lượng chuyển đổi được | Chỉ số: khách/giờ đi qua cửa, tỷ lệ chuyển đổi, doanh thu/m² mặt bằng

**US-107 — Điều khiển đòn bẩy ngay trong cảnh rồi quan sát hệ quả**
Là ARC-01, tôi muốn chỉnh giá, thực đơn, nhân sự, kênh bán ngay khi đang nhìn quán chạy, để thấy trực tiếp "tôi đổi gì → khách phản ứng ra sao".
- AC1 *(BR-055)*: Given panel đòn bẩy trong cảnh gồm: (1) giá từng món, (2) bật/tắt món, (3) số nhân sự trên ca (tuyển/gọi thời vụ/giảm), (4) bật/tắt kênh (`DeliveryPlatformProfile`, US-095), When tôi đổi, Then lệnh đi qua `CommandGateway` và validate **y hệt** màn UI dạng bảng (giá hợp lệ BR-008, v.v.); không có đường tắt riêng cho cảnh.
- AC2: Given đổi đòn bẩy, Then áp dụng từ tick kế tiếp; khách đã `OrderPlaced` giữ giá cũ; phát `LeverChanged{lever, old, new, tick}` hiển thị như dấu mốc trên timeline. *(v1.10.8, DEC-183)* Áp cho **cả đổi giá** (`lever = Price`, payload thêm `storefrontId`, `menuVersion`; `old`/`new` theo minor unit): phát đúng 1 lần ở tick lệnh **có hiệu lực** (đầu tick kế); lệnh bị từ chối (`InvalidPrice`, `UnknownStore`) ⇒ 0 sự kiện; nhiều lệnh cùng tick ⇒ chỉ lệnh cuối (ghi đè) phát 1 sự kiện với `old` = giá trước tick đó; kênh owner (người chơi khác chỉ thấy giá niêm yết mới qua trạng thái quán công khai). Golden không có lệnh đổi giá ⇒ không đổi hash. Mã sự kiện do Tech Lead cấp ở `04` §20.8.2. Bắt buộc trước exit VS1.7.
- AC3: Given sau `LeverChanged`, When đủ cửa sổ quan sát `W` tick `[GIA DINH: 60 tick]`, Then HUD hiển thị so sánh trước/sau (cùng khung giờ) cho 3 chỉ số: số khách `Enter`, thời gian chờ trung bình, `CM/đơn` — số tính từ sự kiện; có nhãn cảnh báo "khác khung giờ/khác thời tiết" nếu điều kiện nền lệch, không kết luận nhân quả thay người chơi.
- AC4: Hệ thống không tự tối ưu hộ và không hứa kết quả; không có nút "gợi ý tốt nhất".
- AC5 *(edge)*: giá ngoài biên → từ chối, giữ giá cũ (BR-008); tắt hết món → chặn "quán không có món bán"; giảm nhân sự về 0 khi quán đang mở → chặn; tắt platform khi còn đơn đang chạy → đơn cũ hoàn tất (US-095 AC3).
- AC6 *(Could, ngoài MVP)*: đòn bẩy marketing và mặt bằng trong cảnh chỉ ghi nhận, không triển khai ở VS1..VS4.
- Priority: **Must** | Slice: VS1 (1 đòn bẩy: số nhân sự), VS3 (đủ 4) | Phụ thuộc: US-103, US-005/007 (giá), US-095 | LO: **LO-91, LO-85/LO-88** (mỗi lần một đòn bẩy, xác nhận bằng số) | Module: M-34, M-07, M-17, M-16 | Bài học: mỗi đòn bẩy đổi một biến khác nhau của phương trình khách–giá–công suất | Chỉ số: Δ số khách vào, Δ thời gian chờ, Δ CM/đơn trước/sau

**US-108 — "Vì sao?": đối chiếu số tổng hợp ngày với sự kiện trong cảnh**
Là ARC-01, tôi muốn bấm vào một con số trong báo cáo ngày và thấy những sự kiện cấu thành nó, để tin con số và hiểu nguồn gốc nó.
- AC1 *(DEC-105/BR-048)*: Given báo cáo ngày hiển thị `CMLoss`, `Omega`, số khách, doanh thu, When tôi bấm 1 chỉ số, Then hiện danh sách `CustomerJourneyEvent`/`JournalEntry` cấu thành; tổng danh sách = đúng con số hiển thị (sai số 0 đối với đếm và `Money`).
- AC2: Given kết thúc ngày, When Sim đối chiếu, Then thỏa BR-048 (đếm, `Money`, và chênh với công thức oracle `MarginBasedCalculator`/`KitchenCapacityCalculator` trong dung sai `ε` của Economist 18.8.4: D ±1 khách, ≤ 2 VNĐ × N_đơn + Δ_WIP; S (M ≥ 100) ⌈3√(E/M)⌉ và ±2,4% CM).
- AC3: Given đối chiếu lệch, Then dashboard hiển thị huy hiệu đỏ "Lệch đối chiếu" kèm khóa ngày/quán, ghi log, **và** pipeline kiểm thử tự động fail (không thể phát hành với lệch).
- AC4: Given ngày chưa kết thúc, Then số hiển thị có nhãn "tạm tính"; không dùng để chốt báo cáo.
- AC5: Click dấu mốc sự kiện trên timeline → nhảy cảnh về đúng tick (chế độ tập lái; online chỉ trong cửa sổ lưu trữ, US-110 AC5).
- Priority: **Must** | Slice: VS1 (test tự động), VS2 (UI) | Phụ thuộc: US-100, BR-048 | LO: **LO-85, LO-91** (đọc số liệu có nguồn gốc; Bộ đếm bằng chứng khớp Sổ cái ngày) | Module: M-20, M-21, M-35 | Bài học: số liệu quản trị đáng tin khi truy được về giao dịch | Chỉ số: số ngày lệch đối chiếu (mục tiêu 0), tỷ lệ chỉ số có drill-down

**US-109 — Tạm dừng, đổi tốc độ (chế độ tập lái)**
Là ARC-01 trong chế độ tập lái, tôi muốn tạm dừng và tăng tốc, để có thời gian quan sát khi sự cố xảy ra và bỏ qua giờ vắng.
- AC1 *(DEC-108/Điều lệ Mục 6)*: Given tập lái, Then có Tạm dừng / 1x / 4x; online (shard) **không có** các điều khiển này (1 tick = 10 giây thực).
- AC2: Given tạm dừng, Then tick không tăng, `responseWindowTicks` đóng băng; tôi vẫn xoay camera, click khách, đọc thẻ sự cố; lệnh đòn bẩy được xếp hàng và áp dụng từ tick đầu tiên sau khi tiếp tục.
- AC3: Given 4x, Then số tick xử lý/giây thực gấp đúng 4 lần 1x; **không bỏ sót sự kiện** (tổng số sự kiện trong cùng 1 đoạn tick bằng nhau giữa 1x và 4x; hash chuỗi sự kiện bằng nhau); phần nội suy hình có thể gộp nhưng nhật ký đủ.
- AC4: Mặc định tự giảm về 1x khi có `IncidentStarted` mới (tắt được trong Cài đặt). *(v1.10.5, DEC-162 — BA mặc định, chờ chủ dự án/Giảng viên xác nhận, O-13)* Ở tập lái **1x = 1 s thực/tick** (DEC-088) nên cửa sổ 30 tick chỉ là 30 s thực: khi có `IncidentStarted`, tập lái mặc định **tự tạm dừng** (không chỉ giảm về 1x), thẻ sự cố mở sẵn ở trạng thái "Đã tạm dừng — chạm để xem, chọn rồi tiếp tục"; tắt được trong Cài đặt (khi tắt: chỉ giảm về 1x). Chỉ áp dụng cho tập lái; online (1 tick = 6 s thực ở shard 1 giờ game = 6 phút thực) **không** có pause. Pause không đổi tick ⇒ không đổi hash/Ledger (DET-2).
- Priority: **Must** | Slice: VS1 | Phụ thuộc: US-099, DEC-012 | LO: **LO-91** (tạm dừng để quan sát/xác nhận; Focus Mode tự giảm tốc §30.6.2) | Module: M-01 (clock), client | Bài học: ra quyết định cần thông tin — tốc độ ra quyết định là một năng lực | Chỉ số: thời gian phản ứng sự cố của người chơi (tick từ `IncidentStarted` đến `Decision`)

**US-110 — Tua lại sự kiện (replay) trong chế độ tập lái**
Là ARC-01 trong tập lái, tôi muốn xem lại một sự cố/một giờ cao điểm, để hiểu điều đã xảy ra và rút kinh nghiệm.
- AC1 *(BR-054)*: Given tập lái, When tôi chọn mốc tick trong cửa sổ lưu `R` `[GIA DINH: 1 ngày game = 1440 tick]`, Then client tải snapshot gần nhất và phát lại với tốc độ 0,25x/1x/4x.
- AC2: Given đang replay, Then banner "ĐANG XEM LẠI"; không lệnh nào được gửi, không `JournalEntry` mới.
- AC3: Given replay xong, Then hash chuỗi sự kiện replay = hash lúc chạy thật 100%.
- AC4 *(Could)*: "Thử lại từ đây" (fork) dùng What-If sandbox (M-25) trên bản sao state, không ghi Ledger thật.
- AC5 *(online)*: shard online chỉ cho xem lại cửa sổ gần nhất `60 tick` `[GIA DINH]` của **quán của mình**, chỉ đọc, không tua tương lai, không fork.
- Priority: **Should** | Slice: VS4 | Phụ thuộc: US-109, US-111 | LO: **LO-91** (bước O "Xem lại 60 giây"; T-30A) | Module: client, M-35, M-25 | Bài học: học từ sai lầm cần đúng thời điểm để nhìn lại | Chỉ số: số lần replay/sự cố; tỷ lệ người chơi đổi đòn bẩy sau replay (đo bằng telemetry)

**US-111 — Mất kết nối rồi khôi phục bằng snapshot + delta**
Là người chơi, tôi muốn khi rớt mạng và vào lại, cảnh phố trở về đúng trạng thái hiện tại của server, để không bị lệch số liệu hay mất sự cố.
- AC1 *(DEC-104/BR-052)*: Given client mất kết nối rồi kết nối lại, Then server gửi `Snapshot(tick T)` + các `Delta` có `seq > lastAckSeq`; sau khi áp dụng, hash trạng thái phố ở client = hash server tại cùng tick.
- AC2: Given khoảng offline vượt bộ đệm delta **`N` = 30 tick** (v1.10.2, `06` §4), Then server gửi snapshot đầy đủ mới và client hiển thị bản tóm tắt "trong lúc vắng mặt" (số khách, sự cố đã tự xử lý) thay vì phát lại từng khách.
- AC3: Given khôi phục thành công, When đo, Then cảnh khớp server trong ≤ 5 giây từ lúc kết nối lại `[GIA DINH]`.
- AC4: Given sự cố đang chờ phản hồi lúc mất kết nối, Then đồng hồ vẫn chạy (online); hết hạn → `DefaultResponse` (BR-053); khi vào lại thấy `Decision.source=Auto`.
- AC5: Delta trùng `seq` bị bỏ qua; delta lệch thứ tự được sắp lại theo `seq`; phát hiện khoảng trống `seq` → yêu cầu snapshot.
- AC6 *(tập lái)*: mất liên lạc với Sim host → Sim tạm dừng tự động, không tiến tick.
- Priority: **Must** | Slice: VS2 | Phụ thuộc: M-35, M-36 | LO: không có LO trực tiếp (hạ tầng; vẫn bắt buộc theo nguyên tắc server-authoritative) | Module: M-35, M-36 | Bài học: *(không có — hạ tầng bắt buộc, không phải tính năng học)* | Chỉ số: tỷ lệ khôi phục thành công, thời gian khôi phục

**US-112 — Giới hạn số khách hiển thị và chống quá tải nhận thức**
Là người chơi, tôi muốn màn hình không bị ngập người, để vẫn nhìn ra chỗ nghẽn và sự cố.
- AC1 *(BR-051)*: Given số khách trên phố vượt `MaxRenderedAgents` (theo lát cắt, BR-051: VS1 = 30, VS2–VS3 = 60, VS4 = 100 chỉ khi đo thật đạt cổng), Then khách ở xa chuyển LOD (chấm/instancing/nhóm "N người"); khách trong quán, khách đang theo dõi (US-101) và khách liên quan sự cố luôn ở chi tiết đầy đủ.
- AC2: HUD luôn hiển thị "đang hiển thị X / tổng Y" với Y lấy từ Sim, không phải số model 3D.
- AC3 *(BR-047)*: Given cùng seed, When chạy với `MaxRenderedAgents` = 20 và = 60, Then hash chuỗi sự kiện và tổng Ledger **giống nhau** — cap hiển thị không đổi kinh tế.
- AC4 *(v1.10.2, theo Designer §6.5)*: Given FPS dưới sàn (desktop 45, mobile 24) liên tục 3 giây, Then client hạ 1 bậc preset (High → Med → Low; hạ trần vẽ/khách nền) và hiển thị biểu tượng "giảm chi tiết"; chỉ tăng lại khi người chơi chọn; không đổi sim.
- AC5: Giới hạn tối đa số sự cố hiển thị đồng thời: 2 sự cố hoạt động/quán (trần Giảng viên §30.6.3), còn lại gộp "+N sự cố"/dòng Sổ cái ngày.
- AC6 *(trung thực với dữ liệu, Giảng viên §30.3)*: Given đám đông nền bị rút gọn bởi LOD/culling, Then sự kiện **bỏ về, thanh toán lỗi, hết hàng luôn được vẽ**; hình đại diện gộp ghi rõ "mỗi hình đại diện k khách" hoặc hiển thị bộ đếm thực — không để cảnh "vắng" vì bị cắt khách.
- AC7 *(lớp thông tin & chế độ tập trung, Giảng viên §30.6)*: Given HUD có 4 công tắc lớp phụ — (1) biểu tượng cảm xúc, (2) làm nổi hàng chờ/đường đi, (3) nhãn tiền khi chạm, (4) dãy phố/quán khác — và "Chế độ tập trung" (1 quán/1 khách/1 sự cố), When tôi tắt lớp trong lúc sự cố xảy ra, Then Sim vẫn chạy y nguyên và hệ thống ghi 1 dòng Sổ cái ngày gắn cờ "không quan sát" (dữ liệu cho LO-91); mặc định lớp theo bậc mở khóa U0–U5 (Giảng viên §30.6.4).
- Priority: **Must** | Slice: VS1 (cap cứng, không LOD), VS4 (LOD đầy đủ) | Phụ thuộc: US-099 | LO: không trực tiếp — thỏa §30.6 (4 lớp thông tin, trần L1 ≤ 4/quán và ≤ 6/phố; giảm tải nhận thức, Brief #09 §4) | Module: M-42 (AgentLOD), client | Bài học: tập trung vào tín hiệu (hàng đợi, sự cố) thay vì đếm đầu người | Chỉ số: FPS trung bình, tỷ lệ người chơi nhận ra sự cố trong ≤ N tick (kiểm bằng playtest)

**Bổ sung v1.10.1 — Thời gian thể hiện theo buổi (Phụ lục A Brief #09, DEC-115..119).** Bốn buổi chuẩn: Sáng ≈ 05:00–10:59, Trưa 11:00–13:59, Chiều 14:00–17:59, Tối 18:00–04:59 (ranh giới là tham số cấu hình `PeriodBoundaryMinutes`, mặc định **đã chốt** — Economist DEC-120, 18.7.1). Nhịp: 1 tick = 1 phút game; online 1 giờ game = 6 phút thực (≈ 1 buổi chỉ vài chục phút thực).

**US-113 — Thấy giờ game, tên buổi và giờ mở cửa kế tiếp**
Là người chơi, tôi muốn luôn biết đang là mấy giờ, buổi nào và khi nào quán/phố mở cửa tiếp theo, để lên kế hoạch nhân sự và hàng theo giờ.
- AC1 *(DEC-118/119, BR-058)*: Given HUD, Then luôn hiển thị `GameClock` dạng "Ngày D · HH:mm · Buổi {Sáng|Trưa|Chiều|Tối}" lấy từ `GameClock{day, minuteOfDay, period}` của snapshot/delta; đồng hồ máy người chơi không ảnh hưởng (đổi giờ hệ thống máy không làm đổi hiển thị).
- AC2: Given quán đang đóng, Then HUD hiển thị "Mở cửa lúc HH:mm (còn X giờ Y phút game)"; Given đang mở, hiển thị giờ đóng cửa kế tiếp; số X,Y khớp đúng chênh `minuteOfDay` (sai số 0 tick).
- AC3: Given online, Then kèm quy đổi thực "≈ N phút thực đến buổi kế" tính từ 1 tick = 10 giây thực (DEC-057); tập lái hiển thị theo tốc độ hiện tại.
- AC4 *(edge)*: Given qua 23:59 → 00:00, Then `day` tăng đúng 1, `minuteOfDay` về 0; buổi "Tối" tiếp tục liền mạch trên đồng hồ HUD (18:00–04:59; nhãn không bị reset ở 00:00) trong khi `day` vẫn tăng đúng tại 00:00; **báo cáo/đối chiếu gộp theo `(dayIndex, period)` theo ngày kế toán lịch** (Economist 18.7.1: 00:00–04:59 thuộc "Tối" của chính ngày lịch đó; DEC-149); ngôn ngữ nhãn buổi theo locale (DEC-030).
- Priority: **Must** | Slice: VS1 | Phụ thuộc: M-01 (clock), US-109 | LO: **LO-93, LO-96** (đỉnh giờ, nhân sự theo ca; Giảng viên §30.10) | Module: M-01, M-35 | Bài học: kinh doanh F&B là kinh doanh theo giờ | Chỉ số: số lần người chơi đổi nhân sự/đặt hàng trước buổi đỉnh (telemetry)

**US-114 — Cảnh đổi ánh sáng, khách, biển hiệu mượt theo buổi**
Là người chơi, tôi muốn thấy sáng/trưa/chiều/tối khác nhau rõ rệt và chuyển dần, để cảm nhận thời gian trôi.
- AC1 *(DEC-117)*: Given 4 buổi, Then cảnh có 4 bộ ánh sáng/màu trời/bóng đổ khớp bảng Time-of-Day Art Bible §1 và phần mới của Designer; đèn đường và biển hiệu bật/tắt theo `minuteOfDay` do Sim Core cấp (ngưỡng bật `[GIA DINH]` Designer chốt).
- AC2: Given chuyển buổi, Then các thông số trên nội suy liên tục trong cửa sổ ≥ 30 phút game quanh ranh giới `[GIA DINH]`; không có khung hình nào đổi sáng đột ngột quá ngưỡng ΔL `[GIA DINH]` (kiểm bằng ghi hình tự động).
- AC3: Given buổi đổi, Then trang phục/persona khách và âm nền đổi theo `period` (nhãn persona lấy từ Sim, BR-058), không do client tự chọn ngẫu nhiên.
- AC4 *(BR-047)*: Hiệu ứng trình diễn không đổi bất kỳ số liệu/hash sự kiện nào; tăng tốc 4x vẫn đủ 4 buổi theo đúng thứ tự (có thể nén thời gian nội suy, không bỏ buổi).
- Priority: **Must** | Slice: VS1 (4 buổi + chuyển mượt) | Phụ thuộc: US-113 | LO: **LO-96** (tín hiệu thời gian/khách làm giả thuyết) | Module: client Three.js, Designer 3D | Bài học: cảm nhận nhịp ngày giúp dự đoán đỉnh | Chỉ số: (trình diễn, không có chỉ số kinh tế trực tiếp; đo qua playtest nhận diện buổi ≥ 90% `[GIA DINH]`)

**US-115 — Số liệu nhu cầu đổi theo buổi, khớp với cảnh**
Là ARC-01, tôi muốn lượng và loại khách đổi theo buổi và theo định dạng quán, để thấy phở văn phòng đỉnh sáng/trưa, lẩu đỉnh tối, cà phê rải đều.
- AC1 *(DEC-116)*: Given `PedestrianFlow.hourlyProfile` và `FnbFormat.peakConcentration`, When đo `Spawned`/`Enter` theo buổi trên 30 ngày game, Then tỷ trọng theo buổi khớp bảng Economist (`h(hour)` §2.3/§18, §17.1) trong dung sai Economist 18.8.6/T10: chế độ D ±1 khách/buổi/quán; chế độ S `ε_b = ⌈3√(E_b/M)⌉`; kiểm `|share_thực − share_f,b| ≤ 5` điểm % (T9) chỉ khi `Pr_MNL,hr ≤ 0,3` ở mọi giờ.
- AC2: Given 3 `FnbFormat` (OfficePho, HotPot, Beverage), Then buổi đỉnh lần lượt là Sáng/Trưa, Tối, rải đều (đúng định hướng Brief; số theo Economist 18.7.2: Phở Sáng 47,4% / Trưa 52,6%; Lẩu Tối 68,9%; Cà phê 31,7 / 17,7 / 26,9 / 23,6%).
- AC3: Given món chỉ bán theo buổi hoặc hàng vỉa hè chỉ chiều–tối, Then ngoài buổi đó món/quầy không bán được (`StoreDecision`/`OrderPlaced` không phát sinh), đúng lịch cấu hình.
- AC4 *(BR-048)*: Số khách/doanh thu theo buổi trên HUD = đếm sự kiện; tổng 4 buổi = tổng ngày (sai số 0).
- Priority: **Must** | Slice: VS1 (hồ sơ giờ cố định có đỉnh trưa) → VS3 (bảng theo `FnbFormat` × buổi) | Phụ thuộc: US-106, Economist | LO: **LO-93, LO-95** | Module: M-08 | Bài học: định dạng quán quyết định giờ đỉnh và công suất cần | Chỉ số: tỷ trọng khách/doanh thu theo buổi, Utilization theo buổi

**US-116 — Quán mở/đóng cửa, ca nhân viên theo giờ, qua nửa đêm và chuyển ngày**
Là ARC-01, tôi muốn quán và ca làm việc theo lịch giờ, và vận hành đúng khi qua nửa đêm, để xử lý giờ đóng cửa và chốt ngày.
- AC1 *(DEC-116)*: Given lịch mở cửa cấu hình theo `FnbFormat`, When `minuteOfDay` chạm giờ mở/đóng, Then `Storefront.openState` đổi trong chính tick đó; biển hiệu/đèn đổi theo; khách đến khi đóng → `PassBy{StoreClosed}` (US-099 AC4).
- AC2 *(edge — đóng cửa khi còn khách)*: Given đến giờ đóng mà còn khách trong hàng/đã gọi món, Then không nhận khách mới; đơn đã `OrderPlaced` được phục vụ nốt trong `T_grace` = 25 phút game (= `T_cancel`, Economist 18.8.5; ngừng nhận đơn mới từ `T_close − lastOrderMinutes`; khách `AfterDwell` ăn nốt tới min(hết `t_dwell`, `T_close` + 45)); quá hạn → `Cancelled/Refunded` kèm bút toán (BR-056); không có đơn mồ côi sau đóng cửa.
- AC3 *(edge — qua nửa đêm)*: Given quán mở qua 00:00 (Tối kéo dài), Then ca nhân viên, đơn đang chờ và lịch mở cửa tính liền mạch; doanh thu thuộc `dayIndex` theo quy tắc **đã chốt** (Economist 18.8.6: `dayIndex = ⌊tick/1440⌋`; Ledger theo tick của `PaymentCompleted`, cầu/`LostSale` theo tick sinh; Δ_WIP ngày D và D+1 triệt tiêu nhau); không trùng/không mất bút toán ở ranh giới (idempotency BR-045).
- AC4 *(edge — nhân viên bỏ việc giữa ca/ca không đủ người)*: Given ca theo giờ thiếu người lúc chuyển buổi, Then kích hoạt đường INC-05/INC-01, lương theo giờ thực làm (BR-001, không vượt 24h/ngày).
- AC5: Given chuyển ngày, Then `GameClock.day` tăng, đối chiếu BR-048 chạy theo `dayIndex` đúng; các sự cố đang `Active` xuyên đêm giữ nguyên đồng hồ phản ứng (BR-053).
- Priority: **Must** | Slice: VS2 (mở/đóng + qua nửa đêm; ca theo giờ đầy đủ VS3) | Phụ thuộc: US-113, US-100 | LO: **LO-94, LO-95** (nhân sự theo ca; giờ mở/đóng) | Module: M-01, M-10, M-17 | Bài học: giờ mở cửa/ca là đòn bẩy chi phí cố định vs doanh thu | Chỉ số: doanh thu/giờ mở cửa, chi phí nhân sự/giờ

**US-117 — Tạm dừng và tăng tốc mà hiệu ứng buổi vẫn đúng (tập lái)**
- AC1 *(DEC-118, mở rộng US-109)*: Given tập lái tạm dừng, Then `GameClock` đứng, ánh sáng/khách đóng băng đúng buổi; tiếp tục thì chạy tiếp từ cùng `minuteOfDay`.
- AC2: Given 1x/4x, Then cùng `minuteOfDay` luôn cho cùng buổi, cùng ánh sáng đích và cùng sự kiện (hash như nhau, BR-047); online không có tạm dừng/tăng tốc.
- AC3 *(replay, US-110)*: Replay khôi phục đúng `GameClock` và ánh sáng tại tick được tua tới.
- Priority: **Must** | Slice: VS1 (cùng US-109) | Phụ thuộc: US-109, US-113 | LO: không trực tiếp | Module: M-01, client | Bài học: —(hạ tầng trình diễn) | Chỉ số: số ngày lệch hash giữa 1x và 4x (mục tiêu 0)

**Bổ sung v1.10.4 — Avatar chủ quán và 3 chế độ camera (Phụ lục B Brief #09, DEC-151..156).** Người chơi có một **avatar chủ quán** đứng trong phố; có **3 chế độ camera** chuyển được bất kỳ lúc nào: **Tổng quan** (Overview — camera chiến lược toàn phố ↔ trong quán hiện có, US-104), **TPP** (góc nhìn thứ ba, camera sau/vai avatar) và **FPP/POV** (góc nhìn thứ nhất, mắt avatar cao ~1,6 m; "TTP" trong yêu cầu gốc hiểu là TPP). Avatar chỉ là **trình diễn** (DEC-151). Mặc định lát cắt: VS1 giữ **1 camera Tổng quan**; avatar + TPP + FPP là **VS2, bước kỹ thuật VS2.2** (DEC-155; kéo lên VS1 = điểm chủ dự án **O-12**, Mục 14.3 X-12). Mọi số trong nhóm này ghi `[GIA DINH: Designer]` là số tạm có chủ (Designer chốt ở `phase2/02`, không chặn viết test).

**US-118 — Chuyển giữa 3 chế độ camera (Tổng quan · TPP · FPP)**
Là ARC-01, tôi muốn chuyển tức thì giữa camera Tổng quan, góc nhìn thứ ba và góc nhìn thứ nhất, để vừa quản lý toàn cục vừa nhập vai trong phố/quán của mình mà không mất ngữ cảnh.
- AC1 *(DEC-153)*: Given đang ở một trong 3 chế độ, When tôi nhấn phím/nút chuyển (desktop: phím chuyển TPP↔FPP và phím vòng 3 chế độ `[GIA DINH: Designer chốt phím]`; mobile: nút chuyển trên HUD), Then đạt chế độ đích trong **≤ 0,5 s**, không tải lại cảnh, không gọi mạng, không đổi tick; luôn đúng 3 chế độ và vòng được cả hai chiều.
- AC2 *(giữ lựa chọn)*: Given tôi đang theo dõi 1 khách (US-101), có thẻ sự cố đang mở (US-102), thẻ "pull" đang mở hoặc bộ lọc "lý do bỏ về" đang chọn, When chuyển chế độ, Then các lựa chọn đó **giữ nguyên** sau chuyển; đồng hồ + tên buổi + giờ mở kế (US-113) hiển thị như nhau.
- AC3 *(cùng nguồn dữ liệu, BR-061)*: Given cùng 1 tick, Then số khách, độ dài hàng đợi, sự kiện và bộ đếm "đang hiển thị X / tổng Y" (US-112 AC2) **giống hệt** ở cả 3 chế độ; nguồn là cùng event stream/ReadModel.
- AC4 *(ngày–đêm, DEC-153)*: Ánh sáng/biển hiệu/đèn theo `GameClock` của Sim như nhau ở 3 chế độ; chuyển chế độ không gây nhảy ánh sáng quá ngưỡng của US-114 AC2.
- AC5 *(không bỏ lỡ sự cố — Giảng viên §30.2/§30.6)*: Given tôi đang ở FPP/TPP và có sự cố `Active` ngoài khung nhìn, Then có chỉ báo ở mép màn hình (+ âm phân biệt) như US-104 AC4; bấm chỉ báo đưa camera tới sự cố **trong chế độ hiện tại**; thẻ vẫn chỉ hiện tên + biểu tượng + đếm ngược (US-102 AC1).
- AC6 *(edge)*: Bấm chuyển khi đang chuyển ⇒ đi tới chế độ **mới nhất**, camera không kẹt/không giật; tạm dừng/mất kết nối/replay vẫn chuyển được (thuần client); tab ẩn rồi quay lại giữ chế độ cuối.
- AC7 *(bất biến, DEC-151)*: Hash trạng thái Sim và `EventLogHash` trước/sau mỗi lần chuyển giống nhau 100% (BR-060).
- AC8 *(chất lượng theo khoảng cách, DEC-154)*: LOD chọn theo **khoảng cách tới camera**, không theo "chế độ"; khách/nội thất trong tầm gần ở FPP/TPP được vẽ chi tiết hơn Tổng quan; mỗi chế độ có ngân sách riêng `[GIA DINH: Designer chốt số]` và là cổng CI như BR-051 (vượt = fail); sự kiện bỏ về/thanh toán lỗi/hết hàng luôn được vẽ ở mọi chế độ (BR-051(f)).
- Priority: **Must** | Slice: **VS2 (VS2.2)**; VS1 chỉ Tổng quan 1 mức | Phụ thuộc: US-104, US-119 | LO: không trực tiếp — thỏa §30.6 (4 lớp thông tin, không bỏ lỡ tín hiệu); bài học nhập vai theo REQ-LECT-04 | Module: client Three.js (camera rig), M-35 | Bài học: góc nhìn chiến lược và góc nhìn nhập vai phục vụ hai loại quyết định khác nhau; FPP thấy chi tiết nhưng dễ bỏ lỡ bức tranh chung (thiên lệch nổi bật) | Chỉ số: tỷ lệ thời gian ở từng chế độ (telemetry M-32); thời gian từ `IncidentStarted` đến `Decision` theo chế độ đang ở

**US-119 — Avatar chủ quán: di chuyển, nhìn tự do, va chạm (desktop & mobile)**
Là ARC-01, tôi muốn điều khiển avatar đi lại trong phố và quán của mình và nhìn xung quanh tự do, để đứng đúng chỗ khách đứng và thấy điều khách thấy.
- AC1 *(DEC-156)*: Given TPP/FPP, When tôi điều khiển — **desktop:** WASD + chuột (nhìn tự do); **mobile browser:** joystick ảo bên trái + vuốt bên phải để nhìn — Then avatar di chuyển theo hướng nhìn với tốc độ đi bộ `[GIA DINH: Designer — đi 1,4 m/s, chạy 2,8 m/s]`; nhìn tự do yaw 360°, pitch giới hạn `±80°` `[GIA DINH: Designer]`; phản hồi input trong ≤ 1 khung hình (thuần client).
- AC2: Given FPP, Then chiều cao mắt **~1,6 m**, avatar **ẩn thân** (chỉ tay/công cụ nếu cần); Given TPP, Then camera sau/vai, **tự co lại khi sát tường** (không xuyên tường, không nhìn thấy mặt trong của vật thể).
- AC3 *(va chạm, DEC-156)*: Given avatar áp sát tường/nội thất/quầy/mặt tiền, Then **không đi xuyên**, trượt dọc bề mặt, không kẹt (thoát được bằng lùi lại); biên đoạn phố/cửa sổ trình diễn chặn avatar; va chạm tính **ở client**, không gửi server.
- AC4 *(NPC)*: Given khách NPC, Then avatar **không va chạm/đẩy** NPC và NPC **không né** avatar (không đổi mô phỏng, DEC-151); NPC trong bán kính `0,4 m` quanh camera FPP mờ dần để không che màn hình `[GIA DINH: Designer]`.
- AC5 *(quyền xem, BR-050)*: Given quán không phải của tôi, Then avatar vào được vỉa hè/trước mặt tiền nhưng **không vào nội thất/bếp** (cửa chặn bằng va chạm); thông tin thấy được chỉ là phần công khai (US-104 AC3).
- AC6 *(điểm xuất hiện)*: Given vào chế độ lần đầu, Then avatar xuất hiện tại điểm cố định trước cửa quán của tôi, hướng ra phố; chuyển Tổng quan ↔ TPP/FPP giữ nguyên vị trí avatar; **vị trí không lưu lên server** — tải lại trang về điểm xuất hiện.
- AC7 *(tập lái/online)*: Avatar di chuyển được khi tạm dừng/1x/4x/replay (client); **online: avatar người chơi khác không hiển thị** ở MVP (vị trí không gửi server, DEC-151).
- AC8 *(edge)*: Tab ẩn ⇒ ngừng nhận input, avatar không "trôi"; mất focus ⇒ nhả hết phím (không chạy mãi); mobile xoay màn hình giữ vị trí/hướng; hai input cùng lúc (phím + joystick) không cộng dồn vượt tốc độ tối đa.
- Priority: **Must** | Slice: **VS2 (VS2.2)** | Phụ thuộc: US-118 | LO: không trực tiếp (nhập vai); nối LO-96 (tín hiệu khách/thời gian) và KN-53 (khách nhìn hàng chờ từ ngoài) | Module: client Three.js (avatar controller, input, va chạm), Designer 3D | Bài học: đứng ở chỗ khách đứng để hiểu vì sao họ vào hay đi qua (hàng chờ nhìn thấy từ ngoài, giá niêm yết) | Chỉ số: thời gian ở TPP/FPP; số lần chạm khách/quầy từ avatar

**US-120 — Tương tác bằng nhắm/bấm vào khách, quầy, POS, ray phiếu bếp**
Là ARC-01, tôi muốn nhắm hoặc bấm trực tiếp vào khách, quầy, máy POS, ray phiếu bếp để xem thông tin, để vẫn "học bằng cách chạm" (pull) khi đang nhập vai.
- AC1: Given FPP, Then có tâm ngắm; Given TPP, Then dùng con trỏ chuột (mobile: chạm); đối tượng tương tác được: khách (intent agent), quầy gọi món, điểm POS/QR, ray phiếu bếp (`PrepTicket`), biển menu/giá, biển quán; đối tượng trong tầm được làm nổi `[GIA DINH: Designer — 3 m ở FPP]`; mobile: vùng chạm ≥ 44 px thay cho tâm ngắm; khách nền cosmetic ⇒ tooltip "không có ý định mua" (US-101 AC7).
- AC2 *(DEC-152, pull)*: When tôi nhắm + bấm/chạm, Then mở **đúng thẻ thông tin mà Tổng quan mở cho cùng đối tượng** — khách ⇒ hành trình + lý do (US-101); quầy/ray phiếu ⇒ `KitchenQueue`/`StationUtilization`; POS ⇒ phương thức thanh toán/`μ_pay`; sự cố ⇒ thẻ US-102 — với nội dung và con số **giống hệt**; số chỉ hiện **sau khi chạm**, không đẩy sẵn (Giảng viên §30.2).
- AC3 *(BR-062)*: Mọi lệnh phát từ thẻ (đổi nhân sự, giá, phản ứng sự cố...) đi qua `CommandGateway`, validate **y hệt** UI bảng và Tổng quan (BR-055); **không có lệnh nào chỉ tồn tại ở FPP/TPP**.
- AC4 *(BR-050)*: Khách/quán của người chơi khác ⇒ chỉ phần công khai (US-101 AC3, US-105 AC2).
- AC5 *(edge)*: Nhiều đối tượng chồng nhau ⇒ chọn đối tượng **gần nhất theo tia** từ tâm ngắm; bấm lại bỏ chọn; khách `Despawned` giữa lúc ngắm ⇒ thẻ hiện "đã rời phố", không lỗi.
- AC6: Nhắm/mở thẻ **không đổi tick, không phát lệnh**; tạm dừng vẫn tương tác được (US-109 AC2); hash Sim không đổi (BR-060).
- Priority: **Must** | Slice: **VS2 (VS2.2)** | Phụ thuộc: US-101, US-118, US-119 | LO: LO-85, LO-91 (cùng thẻ pull của US-101/102) | Module: client, M-35, M-34 | Bài học: học bằng cách chạm vào hiện tượng, ở bất kỳ góc nhìn nào | Chỉ số: số thẻ mở từ FPP/TPP so với Tổng quan; tỷ lệ chạm sau khi sự cố bắt đầu

**US-121 — Tùy chọn chống say chuyển động và lưu tùy chọn camera**
Là người chơi dễ say chuyển động (hoặc dùng mobile), tôi muốn chỉnh FOV, giảm chuyển động và lưu lại lựa chọn, để chơi FPP/TPP thoải mái.
- AC1 *(DEC-156)*: Given FPP, Then **mặc định không rung đầu (no head-bob)** và không lắc camera khi chuyển chế độ; thanh trượt **FOV 60–100°** (mặc định `75°` `[GIA DINH: Designer]`), hiệu lực ngay, kẹp ngoài miền.
- AC2: Given bật "Giảm chuyển động" (mặc định theo `prefers-reduced-motion` của trình duyệt), Then chuyển chế độ bằng cắt nhanh/fade thay vì bay camera, tắt mọi dao động và vignette chuyển động, giảm tốc độ xoay; nội suy ánh sáng theo buổi vẫn mượt, không rung.
- AC3: Độ nhạy nhìn (chuột/vuốt), đảo trục Y, tốc độ đi chỉnh được trong Cài đặt (E-17).
- AC4 *(lưu — Should)*: Chế độ camera cuối, FOV, giảm chuyển động, độ nhạy, đảo trục được **lưu** và khôi phục lần vào sau (lần đầu mặc định Overview); lưu ở client/hồ sơ người chơi `[GIA DINH: Tech Lead — localStorage ở MVP]`, **không vào Sim/Ledger/hash**.
- AC5 *(edge — Should)*: Giá trị lưu hỏng/ngoài miền ⇒ về mặc định không lỗi; đổi ngôn ngữ (DEC-030) không đổi tùy chọn.
- Priority: **Must** (AC1–AC3) / **Should** (AC4–AC5) | Slice: **VS2 (VS2.2)** | Phụ thuộc: US-118, US-119 | LO: không có (khả dụng/an toàn người chơi) | Module: client, E-17 (Cài đặt) | Bài học: *(không có — khả dụng; không làm khó người chơi vì say)* | Chỉ số: tỷ lệ người chơi bật "Giảm chuyển động"; tỷ lệ thoát FPP sớm (telemetry)

**US-122 — Avatar và camera không ảnh hưởng mô phỏng (bất biến kiểm được)**
Là chủ dự án/Tester, tôi muốn chắc chắn mọi thứ avatar và camera làm không đổi kết quả kinh tế, để giữ niềm tin vào số liệu (DEC-104, DEC-151).
- AC1 *(DEC-151)*: Given cùng `seed` + cùng chuỗi lệnh người chơi, When chạy **(A)** avatar đứng yên ở Tổng quan, **(B)** avatar đi tuần/nhìn quanh/chuyển 3 chế độ liên tục/nhắm và mở thẻ, **(C)** không có avatar, Then `EventLogHash`, `StateHash` từng tick và tổng Ledger **giống nhau 100%** cả 3 lần chạy (test bất biến chạy trong pipeline).
- AC2: Gateway/Sim **không nhận** vị trí, hướng nhìn, chế độ camera hay tùy chọn avatar; payload chứa các trường đó bị từ chối và ghi log (BR-060).
- AC3: Given avatar đứng chắn cửa quán vs đứng xa, Then số `Enter`/`PassBy`, thời gian chờ, công suất bếp và sự cố **không đổi** (NPC không né avatar).
- AC4: Avatar **không có hiệu ứng kinh tế** (không phục vụ, không nhận tiền, không tăng công suất quầy); "người chơi đứng quầy phục vụ" là **ngoài MVP**, cần Brief riêng (DEC-151, O-12).
- AC5 *(online)*: Bật/tắt/di chuyển avatar không ảnh hưởng người chơi khác trong cùng phố.
- Priority: **Must** | Slice: **VS2 (VS2.2)** (kiểm tự động từ VS2.2; mở rộng DET-2 của Test Plan) | Phụ thuộc: US-119, BR-060 | LO: không trực tiếp (hạ tầng; bảo toàn niềm tin số liệu) | Module: client, M-35, Gateway | Bài học: *(không có — bất biến hạ tầng)* | Chỉ số: số lần chạy A/B/C lệch hash (mục tiêu 0)

**US-123 — Mỗi người chơi, mỗi ngày gặp tình huống khác nhau (nhưng tái lập được)** *(mới v1.10.6, Brief #09 Phụ lục C, DEC-164/165/167/168/170/171; nguồn số: `01` §18.11)*
Là người chơi, tôi muốn mức đông, ngày đặc biệt và nhịp sự cố của quán tôi không giống hệt người khác và không lặp lại giữa các ngày, để quyết định của tôi dựa trên quan sát chứ không học thuộc một kịch bản; là Tester/hỗ trợ, tôi muốn cùng đầu vào cho đúng cùng kết quả để dựng lại mọi ca.
- AC1 *(khác nhau giữa người chơi, DEC-164/165/171)*: Given chế độ **S** (chơi thật) và 200 công ty có `companyId` liên tiếp cùng `worldSeed`, When Sim rút vector tình huống Ω của 400 ngày (`01` §18.11.2), Then (a) **0 cặp công ty** (trong 19.900 cặp) có chuỗi vector 30 ngày đầu trùng hoàn toàn; (b) đạt các kiểm độc lập **I1–I7** của Economist (`01` §18.11.5; T-S2 — ví dụ tương quan Pearson trung bình giữa chuỗi `ω_ord` của hai công ty |r̄| ≤ 0,005, lật 1 bit `companyId` thay đổi 32 ± 0,3 / 64 bit hạt giống).
- AC2 *(tái lập, DEC-165/171)*: Given cùng `(worldSeed, companyId, regionId, dayIndex)`, When rút Ω ở 2 máy/2 luồng/2 lần chạy, Then vector **giống từng bit**; tạo 5 công ty theo 5 hoán vị thứ tự ⇒ vector mỗi công ty **không đổi**; đổi `worldSeed` thêm 1 ⇒ vector đổi (T-S1: **0 vi phạm**). Không nguồn ngẫu nhiên nào ngoài `(worldSeed, companyId, dayIndex/tick)`: cấm đồng hồ máy, thứ tự kết nối, `System.Random`, `Guid.NewGuid`, `DateTime.*`, `string.GetHashCode` trong `Sim` (lint CI = 0 vi phạm).
- AC3 *(khác nhau giữa các thời điểm)*: Given 1 công ty chạy 30 ngày liên tiếp, Then vector Ω rút **đúng 1 lần/ngày**, phát `ScenarioDrawn{dayIndex, N, arche, wIdx, ordIdx, peakIdx, midIdx, IeffMilli, rhoBps}` **trước tick đầu của ngày** (tick `dayIndex × 1440`); phân phối từng nguồn khớp bảng ppm của Economist (T-S3: χ² ≤ χ²_0,99 với M ≥ 10⁵ mẫu); số quán cạnh tranh `N` luôn trong [3; 13] kể cả khi trôi ±1 mỗi 30 ngày (phản xạ ở biên).
- AC4 *(tải lại không re-roll)*: Given tải lại trang/rớt kết nối/khởi động lại shard giữa ngày D, Then vector của D **không rút lại** (đọc từ sự kiện đã ghi hoặc tính lại cho cùng kết quả); `EventLogHash` của ngày D giống hệt trước khi tải lại (kế thừa BR-052, X4 của Economist).
- AC5 *(ngày đặc biệt là sự kiện có tên — BR-066)*: Given ngày D có ngày cao điểm hoặc ngày đông vừa (`a > 0`), Then ngày đó có **đúng 1 sự kiện có tên** (ví dụ "Hội chợ khu phố", "Mùa thi" — danh mục tên do Giảng viên/Designer duyệt) hiện trên HUD/cảnh **từ 05:00 cùng ngày** (trước mọi giờ đỉnh) cùng dấu hiệu trong cảnh (biển/đám đông chờ); ngày `a = 0` **không** có tên sự kiện (không báo động giả); **không** hiển thị ρ, số khách dự kiến hay nhãn "nên thuê" (nguyên tắc "pull", `02` §30.2). Đo: 100% ngày `a > 0` có 1 tên; 0% ngày `a = 0` có tên.
- AC6 *(công bằng, BR-064)*: Given 2 người chơi cùng `Region`, cùng ngày, Then **lịch thứ/mùa `d(D)`, `s(D)` giống nhau 100%** (không ngẫu nhiên, để bảng xếp hạng so được) và thời tiết `ω_w` giống nhau 100% (mặc định `WeatherScope=Region`, O-17); chỉ `N`, nguyên mẫu phân khúc, `ω_ord`, ngày cao điểm/đông vừa khác theo công ty.
- AC7 *(chế độ S vs D, DEC-165/167)*: Given `ScenarioMode=Fixed` (chế độ **D**: oracle/replay golden, hạt giống legacy, `ν=1`, `ΔI=0`), Then golden `inc01.*`, `slice*`, replay F2 giữ nguyên hash (T-S7: **0** thay đổi) và chế độ D **không bao giờ** bật ở shard online/tập lái cho người chơi thật (cờ trong `rulesetVersion`; build phát hành = `S`). Given chế độ **S**, When đối chiếu BR-048(d), Then dùng dung sai **có điều kiện theo vector Ω đã ghi** (`01` §18.8.4, T-S8); **không** so không điều kiện với oracle (CV_Ω ≈ 0,91 ⇒ dung sai D sẽ báo lệch giả).
- AC8 *(edge — avatar/camera/tốc độ không đổi vector, BR-047/BR-060)*: Given cùng seed ± avatar ± camera ± tốc độ 1x/4x/tua nhanh, Then dãy `ScenarioDrawn` và `EventLogHash` giống 100%.
- AC9 *(edge — Region thiếu số quán / chia cho 0)*: Given `Region` có `N_j + 1` quy đổi < 2, Then dùng `max(2, …)` (`01` §18.11.2 ①), **không chia cho 0**; Given `Region` thiếu dữ liệu số quán, Then chặn chạy với lỗi "Region thiếu dữ liệu số quán" (cùng tinh thần US-106 AC5).
- Priority: **Must** | Slice: **VS1 (VS1.7)** — bộ sinh `ScenarioGenerator` + `ScenarioDrawn` + test T-S1..T-S8 nối vào engine chế độ S; `Fixed` giữ cho golden | Phụ thuộc: US-099, US-106, DEC-164..167; `01` §18.11 | LO: **LO-85, LO-88, LO-91** (quyết định thuê phù hợp *lớp* tình huống, không theo một kịch bản — `01` §18.11.8) | Module: M-08, `ScenarioGenerator`, M-35 | Bài học: thị trường không lặp lại; kinh nghiệm một ngày không áp nguyên cho ngày khác — phải đọc tình hình | Chỉ số: phân phối ρ_đỉnh theo ngày (76,2% < 0,5 · 12,9% [0,5;0,7) · 2,4% [0,7;0,8) · 8,0% [0,8;1,3] · 0,6% > 1,3 — `01` §18.11.3, `[GIA DINH]`); số cặp công ty trùng chuỗi (mục tiêu 0)

**US-124 — Phủ bài học: người chơi gặp cả tình huống "nên thuê thêm người" lẫn "không nên thuê"** *(mới v1.10.6, DEC-166/169/173)*
Là Giảng viên/BA, tôi muốn ngẫu nhiên không làm một người chơi bỏ lỡ bài học cốt lõi LO-85, để mọi người đều có cơ hội thấy đòn bẩy `ADD_STAFF` có lời một lần và lỗ một lần, và tự rút ra "hành động đúng phụ thuộc mức tải".
*Định nghĩa (số: `01` §18.10.4/§18.11.4, Economist sở hữu ngưỡng):* **lớp tải** theo ρ_đỉnh tại c = 1: **L** (không nên thuê) ρ < 0,70 · **M** (hòa vốn) 0,70 ≤ ρ < 0,80 · **H** (nên thuê) ρ ≥ 0,80. **A** = có ≥ 1 ngày lớp **H** mà INC-01 **bật** ("xảy ra"); **B** = có ≥ 1 ngày lớp **L** mà INC-01 bật. Cửa sổ `H` = số ngày game liên tiếp của công ty, vị trí bắt đầu ngẫu nhiên trong lịch 26 tuần. Người chơi điển hình là người có lịch 21–45 ngày game.
- AC1 *(A trong 21 ngày)*: Given bộ sinh S + hàng đợi tham chiếu 1 nhân viên (Erlang-4), When đo trên tập `companyId` cố định, Then **≥ 96%** công ty có A trong 21 ngày game (**chưa từng A ≤ 4%**; đo Economist: 96,9%).
- AC2 *(A trong 30 ngày)*: Then **≥ 99%** có A trong 30 ngày (**chưa từng A ≤ 1%**; đo 99,4%).
- AC3 *(cả hai loại trong 30 ngày)*: Then **≥ 83%** công ty có **cả A và B** trong 30 ngày (đo 83,8%; con số 86,8% chỉ đạt khi INC-04 bật — INC-04 **không** có ở VS1 nên **không** dùng làm cơ sở).
- AC4 *(B riêng — ngưỡng thấp hơn có chủ ý)*: Then **chưa từng B ≤ 16%** ở 30 ngày (đo 15,6%) và **≤ 7%** ở 45 ngày (đo 6,5%). Lý do chấp nhận ngưỡng lỏng hơn A: B là tình huống **đối chiếu** (người chơi lý trí không thuê và không mất gì); muốn ≤ 5% ở 30 ngày phải tăng ngày đông vừa lên ≥ 40–45% và hạ ν dưới ≈ 0,45 (ngày thường quá vắng) — **không chọn** (`01` §18.11.4; O-15).
- AC5 *(bảo đảm tất định về ngày cao điểm)*: Then **mọi** cửa sổ 23 ngày game liên tiếp của **mọi** công ty chứa ≥ 1 ngày cao điểm (khoảng cách hai ngày cao điểm ≤ 23; T-S6 **0** vi phạm); biên mỗi ngày đúng 1/12 (± 3σ). *Lưu ý:* đây là bảo đảm về **ngày cao điểm**, không phải về A (A | ngày cao điểm = 93,5%; phần còn lại do bão/Tết/độ lớn `a` thấp).
- AC6 *(Director không đổi phân phối, E-12/DEC-166)*: Given bật/tắt Incident Teaching Director, Then chuỗi `ScenarioDrawn` và hazard giống 100%; Director chỉ **đọc** `ScenarioPreview` để chọn thứ tự/thời điểm gắn thẻ (chạy thử ≥ 1.000 công ty: 0 vector khác).
- AC7 *(đo bằng telemetry, DEC-166)*: Given mỗi `(companyId, dayIndex)`, Then ghi: lớp tải (L/M/H theo ngưỡng trên), INC-01 bật?, người chơi **đã thấy** thẻ (có phiên mở ≥ 1 tick trong lúc thẻ `Active`)?, có phản hồi (`source=Player`)?; báo cáo % người chơi có A/B/cả hai theo cửa sổ 14/21/30/45 ngày; giá trị tổng hợp theo công ty, không PII, không vào `StateHash`.
- AC8 *(ngưỡng AC1–AC4 đo "xảy ra", không đo "đã thấy")*: số "đã thấy" chỉ ghi nhận; chưa có ngưỡng cho tới khi có playtest (`[GIA DINH: BA]`). Người chơi không mở game trong ngày H: sự cố tự áp `DefaultResponse` (BR-053) và **không** tính là "đã thấy".
- AC9 *(edge — cửa sổ ngắn)*: Then **không** có ngưỡng nghiệm thu cho cửa sổ ≤ 14 ngày; chỉ ghi số đo để Giảng viên quyết có bật `NewCompanyAnchor` (O-19): 7 ngày — A 53,2%, cả hai 18,3%; 14 ngày — A 86,2%, cả hai 50,4%.
- AC10 *(edge — c ≥ 2, O-18)*: Given người chơi đã có c ≥ 2 nhân viên cùng vị trí quầy, Then lớp tải tính theo ρ/c `[GIA DINH: chưa kiểm, O-18]`; AC1–AC4 **chỉ áp dụng cho cấu hình khởi đầu c = 1**.
- AC11 *(độ tin cậy của phép đo)*: Vì bộ sinh tất định, phép đo dùng **tập `companyId` cố định ghi trong test** (kết quả tái lập tuyệt đối; ngưỡng là cổng hồi quy). Kiểm đầu ra: M ≥ 20.000 công ty, ước lượng điểm ≥ ngưỡng. Kiểm CI mỗi commit: M ≥ 2.000, ước lượng điểm ≥ ngưỡng − 3√(p(1−p)/M). Biên của AC4 (B@30: 15,6% so với 16%) **mỏng ≈ 0,4 điểm %** — nếu tập cố định vượt 16% thì **không nới ngưỡng**; báo Economist chỉnh tham số (ví dụ xác suất ngày đông vừa), ghi DEC mới.
- Priority: **Must** | Slice: **VS1** (đo ngoại tuyến bằng test thống kê ở VS1.7; telemetry ở VS1.8) | Phụ thuộc: US-123, US-102, US-103, BR-065; `01` §18.11.4, T-S5 | LO: **LO-85, LO-91** | Module: `ScenarioGenerator`, `LessonCoverage` (`04` §20.4B), M-32 (telemetry) | Bài học: đòn bẩy công suất có lời hay không phụ thuộc mức tải — thuê nhầm lúc vắng là lỗ ròng, không thuê lúc đông là mất khách | Chỉ số: % người chơi có A / B / cả hai theo cửa sổ 14/21/30/45 ngày (mục tiêu: bảng AC1–AC4); % "đã thấy" ÷ "xảy ra"; tỷ lệ người chơi **thuê đúng lớp** (thuê ở H, không thuê ở L)

**US-125 — Tua nhanh tới điều đáng chú ý kế tiếp (chế độ tập lái)** *(mới v1.10.6, DEC-174; Should; xem O-20)*
Là người chơi ở chế độ tập lái, tôi muốn bỏ qua các giờ/ngày vắng để tới lúc có chuyện xảy ra mà không lỡ chuyện đó, để học đủ tình huống mà không phải ngồi nhiều giờ. *(Động cơ: một ngày game = 24 phút thực ở 1x tập lái (1 giây/tick) ⇒ 21 ngày ≈ **8,4 giờ**; ở 4x ≈ 2,1 giờ; ở shard online 1 ngày game = 144 phút thực ⇒ 21 ngày ≈ **50 giờ thời gian thực trôi qua** (≈ 2,1 ngày lịch — `01` §18.11.4); **nhưng người chơi online chỉ "thấy" ngày game khi đang có mặt**, ví dụ phiên 2 giờ chỉ qua ≈ 0,83 ngày game ⇒ cần ≈ 25 phiên để có mặt đủ 21 ngày; phần vắng mặt sự cố tự áp `DefaultResponse` — xem O-20.)*
- AC1: Given tập lái, When tôi chọn "Tua tới điều kế tiếp", Then Sim chạy liên tiếp các tick **ở tốc độ tối đa của máy, không bỏ tick nào**, và **dừng tại tick đầu tiên** xảy ra một trong: `IncidentStarted` (mọi loại); bắt đầu ngày có sự kiện có tên (05:00, US-123 AC5); cảnh báo thanh khoản (Cash khả dụng < chi phí cố định kỳ tới `[GIA DINH: Economist]`); đóng cửa/đầu ngày mới (nếu chọn "tới hết ngày"). Không có tùy chọn "tua tới ngày đặc biệt kế tiếp" (sẽ lộ lịch tình huống trước — nguyên tắc "pull").
- AC2 *(bất biến)*: Given cùng seed + chuỗi lệnh, When chạy 1x, 4x và tua nhanh trên cùng đoạn tick, Then `EventLogHash`, `StateHash` từng tick và tổng Ledger **giống 100%** (mở rộng US-109 AC3); tua nhanh không bỏ sót sự kiện nào.
- AC3 *(không tước quyền phản hồi)*: Given tua đang chạy, When `IncidentStarted`, Then tua dừng ngay ở tick đó, thẻ mở ở trạng thái tạm dừng (DEC-162); **không** áp `DefaultResponse` trong lúc tua; lệnh người chơi không nhận trong lúc tua (hàng đợi lệnh trống) trừ nút "Dừng".
- AC4 *(edge — tiền âm / phá sản)*: Given `Cash < 0` hoặc công ty vào trạng thái thanh lý khi tua, Then tua dừng ở tick đầu tiên xảy ra, hiện cảnh báo; không tua xuyên qua phá sản.
- AC5 *(edge — khách rớt kết nối/đóng tab khi tua)*: Given tập lái mất liên lạc với host, Then Sim tạm dừng (BR-052); mở lại thì tiếp tục từ tick dừng, hash không đổi.
- AC6 *(online)*: Shard online **không có** tua nhanh (World Clock chung, DEC-056/057; US-109 AC1).
- AC7 *(hiệu năng — `[GIA DINH: Tech Lead đo]`)*: 1 ngày game (1.440 tick) tua xong ≤ 10 giây thực trên máy mục tiêu (21 ngày ≈ ≤ 3,5 phút); client chỉ hiện thanh tiến độ + bộ đếm ngày/khách/tiền, không dựng cảnh.
- Priority: **Should** | Slice: **VS2** (cần US-109 + chạy Sim không dựng hình) | Phụ thuộc: US-109, US-123, US-124 | LO: **LO-91** (thời gian ra quyết định) — hạ tầng cho phủ bài học | Module: M-01 (clock), client, `StreetEngine` | Bài học: thời gian rảnh của chủ quán không có sự kiện — năng lực là biết khi nào cần nhìn | Chỉ số: số ngày game/giờ thực của người chơi tập lái; % sự cố được thấy sau tua (mục tiêu 100%, vì tua dừng ở mọi `IncidentStarted`)

#### 4.27.3. Danh mục sự cố khung (DEC-106) — 8 loại, MVP chạy 5–8

> **Khung, chưa phải số cuối.** Ngưỡng/xác suất/hệ quả định lượng: Chuyên gia Kinh tế (`01_economic_model_spec.md` §18.4, DEC-113, §18.8.1 cho `responseWindowTicks`/`DefaultResponse`; v1.10.3 đã có số). Cột KN/LO và bậc mở khóa lấy từ **đề xuất của Giảng viên** (`02_learning_design_spec.md` v0.8 §30.4/§30.7, mã tạm `INC-L01..L08`) — BA ghi nhận, Giảng viên xác nhận cuối (DEC-106). Mọi sự cố bám BR-049 (hệ quả qua Ledger/KPI) và BR-053 (thời hạn + mặc định). "Dấu vết dự báo" = tín hiệu nhìn thấy được **trước** hậu quả (Giảng viên §30.4.1), là yêu cầu hiển thị cho Designer 3D.

| Mã canonical (≙ mã Giảng viên; ánh xạ đủ 4 bộ mã cũ: `06_doi_chieu_pho_song_dong.md` §2.3) | Tên | Điều kiện kích hoạt (định tính; số: `06` §2.2 và `01` §18.4) + dấu vết dự báo | Người chơi có thể làm gì | Hệ quả (Ledger / KPI) | KN / LO (Giảng viên) | Bậc mở khóa · MoSCoW · Slice |
| :-- | :-- | :-- | :-- | :-- | :-- | :-- |
| INC-01 (≙ INC-L01) | Hàng dài & khách bỏ về *(phái sinh từ trạng thái; **gồm** nguyên nhân "bếp quá tải" qua trường `bottleneckStation ∈ {Quầy gọi, Bếp, Thanh toán, Giao nhận}`)* | Utilization bước nghẽn cao + `θ_balk`/`L_tol`; hàng chờ tăng dần (ngưỡng "≥ 2 phút" là `[GIẢ ĐỊNH]` của Giảng viên); khách nhìn đồng hồ, dậm chân | Thêm người **đúng bước nghẽn**; tạm ngắt 1 `DeliveryPlatformProfile` khi nghẽn do bếp (BR-044); rút gọn thực đơn nhanh; voucher xin lỗi; không làm gì | `CMLoss` các đơn/khách bỏ; voucher → `JournalEntry`; khi nguyên nhân là bếp: `Omega`/`CMLoss` từ `KitchenCapacityCalculator` (DEC-097 kịch bản B) | KN-48 / LO-85 | **U1** · Must · **VS1** |
| INC-02 (≙ INC-L03) | Hết nguyên liệu giữa ca | Tồn khả dụng < nhu cầu giờ cao điểm (do mức đặt/tồn an toàn của chính người chơi); chip "sắp hết" ở khu bếp (chỉ khi nhìn bếp) | Ẩn món; mua gấp giá cao; đổi món thay thế; đóng cửa sớm | Món bị chặn bán → khách đổi/bỏ (`CMLoss`); mua gấp → `Payable`/`Cash` giá premium (`JournalEntry`); đóng sớm → mất doanh thu giờ còn lại | KN-50 / LO-87 | **U2** · Must · VS2 |
| INC-03 (≙ INC-L02) | Thanh toán lỗi (QR/POS ngưng) | Xác suất lỗi theo kênh × `η_cashless`, cao hơn nếu chỉ có 1 kênh; chỉ khi đã bật QR/thẻ; biểu tượng mạng chập chờn trước khi lỗi | Chuyển sang tiền mặt; nhờ chuyển khoản thủ công; ghi nợ tạm (rủi ro thu hồi); tạm dừng quầy đó | `PaymentFailedExit` (mất đơn); chênh lệch đối soát `Payment.variance`; phí giao dịch `μ_pay` | KN-49 / LO-86 | **U2** · Must · VS3 |
| INC-04 (≙ INC-L04) | Đông đột xuất *(cơ hội có điều kiện, không phải chỉ rủi ro)* | Cú sốc cầu theo `h(hour)` × mật độ phố, thời tiết, sự kiện lân cận; dòng người qua cửa dày lên **trước** khi quán đông | Gọi nhân sự thời vụ; nâng giá nhẹ; rút gọn menu; giữ nguyên (không nên mua công suất cho cơn đỉnh hiếm) | Đủ công suất → doanh thu tăng; không đủ → chuyển thành INC-01; lương thời vụ/tăng ca → `JournalEntry` | KN-51 / LO-88 | **U3** · Must · VS3 |
| INC-05 (≙ INC-L05) | Nhân viên nghỉ đột xuất giữa ca (gồm edge "bỏ việc giữa ca") | Xác suất nghỉ theo gắn bó/ca dài/lương; nặng hơn khi chỉ có 1 người ở vị trí đó; ghế trống, người còn lại chạy qua chạy lại | Gọi người thay thời vụ; tự phục vụ thêm; rút gọn menu; đóng 1 quầy | Cung giảm → INC-01 phái sinh; lương theo giờ thực làm (BR-001); tăng ca → `JournalEntry`; `PrepTicket` làm dở tái gán, không mất đơn (BR-056) | KN-51 / LO-88 | **U3** · Must · VS3 |
| INC-06 (≙ INC-L07) | Shipper phải chờ / đơn giao trễ *(shipper chỉ đến nhận đơn bình thường = sự kiện nền, không phải sự cố)* | Delivery bật + bếp dùng chung bão hòa (BR-044); shipper đứng chờ trước cửa trong khi bàn trong quán cũng chờ; đơn chưa `PrepCompleted` quá `slaDeliveryMinutes` | Ưu tiên đơn giao (SOP ưu tiên minh bạch); bồi hoàn/xin lỗi; tạm tắt nền tảng | Nền tảng khấu trừ/hoàn tiền → `JournalEntry`; hoa hồng nền tảng `α_plat` = 23% (miền 20–27%, Economist 17.2); điểm đánh giá nền tảng giảm | KN-47 / LO-90 | **U4** · Should · VS4 |
| INC-07 (≙ INC-L06) | Chuỗi phản hồi uy tín *(hệ quả có độ trễ; thay mục "khách phàn nàn" chung chung)* | Chờ lâu/món sai lặp ≥ n lần trong chu kỳ; khách rời biểu tượng bực; sao tụt dần; **vài ngày sau** lưu lượng vào cửa thưa | Sửa nguyên nhân gốc (INC-01/02); phản hồi/bồi hoàn; khuyến mãi chuộc lại | `ReputationScore` giảm → tỷ lệ `Enter` giảm trễ → `CMLoss` (KPI, gắn `incidentId`); bồi hoàn → `JournalEntry` | KN-52 / LO-89 | **U4** · Should · VS4 |
| INC-08 (≙ INC-L08) | Quán bên cạnh khuyến mãi — luồng khách rẽ | `Storefront` lân cận (NPC/người chơi) giảm giá hoặc mở món mới trong bán kính; biển khuyến mãi; vài khách dừng nhìn **rồi vào quán kia** | Đổi giá; khuyến mãi; khác biệt hóa thực đơn; không phản ứng | Tăng `PassBy(CompetitorPreferred)` → `CMLoss` (KPI/đếm sự kiện — khoản mất **không có trong sổ sách tiền**, đúng ý "aha" của Giảng viên); chi phí khuyến mãi → `JournalEntry` | KN-53 / LO-92 (+ §19.4 PM-Tương tác) | **U5** · Could · VS5 (cần ≥ 2 quán, US-105) |
| INC-09 (Economist cũ INC-08) | Hỏng thiết bị | Hazard theo thiết bị (tăng khi `ρ_stn` > 0,85; giảm 50% nếu bảo trì định kỳ); thiết bị dừng `PERT(30;90;360)` phút ⇒ `c_kitchen` −1 (`01` §18.4) | Bảo trì định kỳ; thiết bị dự phòng; sửa gấp | L3: `MaintenanceExpense` 6429 / `Cash` hoặc 3311; `CMLoss` do công suất giảm | Đề xuất KN-51 (trùng INC-05) — **chờ Giảng viên duyệt** | — · **Won't (MVP)** · `enabled=false`, không tính vào "5–8 loại" |

- **Đếm theo DEC-109 (v1.10.2):** 9 mã (INC-01..09); MVP chạy 5–8: **5 Must (INC-01..05)** đáp ứng "nhóm nhỏ 5–8 loại"; INC-06, 07 = Should; INC-08 = Could; INC-09 = Won't (`enabled=false`); sau VS4 chạy 7 loại. Giảng viên có quyền loại loại nào không dạy được điều gì (nguyên tắc cắt scope). **Mã INC đánh số theo thứ tự mở khóa U1→U5 (DEC-144)**; hệ quả tiền theo `01` §18.4 chỉ dùng tài khoản §6.1 (code thiếu 3341/6423/6429/3311 là việc ở bước VS1.7).
- **Ánh xạ thay đổi so với khung Brief #09 (BA chấp nhận đề xuất sư phạm §30.4.2):** "bếp quá tải"/"thiếu người"/"hết nguyên liệu" là *nguyên nhân*, không tách thành 3 sự cố độc lập — bếp quá tải gộp vào INC-01, thiếu người = INC-05, hết nguyên liệu = INC-02; "khách phàn nàn" → INC-07; "shipper đến nhận đơn" → sự kiện nền, chỉ INC-06 khi shipper chờ; "thanh tra đến" (Designer V08) bị loại; **cấm** hoạt cảnh ngẫu nhiên trang trí/"khách VIP may mắn" thành sự cố (chỉ được là hoạt cảnh nền không hiệu ứng kinh tế, không biểu tượng, không tính vào trần sự cố).
- **Bài kiểm tra DEC-106 (5 câu, §30.4.3) — BA tự áp dụng:** (1) 1 KN/LO — có cột KN/LO; (2) dấu vết dự báo — có trong cột điều kiện; (3) xác suất phụ thuộc quyết định người chơi — INC-01, 02, 03, 05, 07 phụ thuộc cấu hình nhân sự/đặt hàng/kênh của chính người chơi, INC-04/06/08 là cú sốc ngoại sinh hoặc do đối tác nhưng **mức tác động** phụ thuộc công suất/giá của người chơi; (4) có đòn bẩy — có cột "làm gì"; (5) đo được bằng số — mọi dòng có hệ quả `JournalEntry` hoặc `CMLoss` (BR-049). INC-01..08 đạt trên giấy; thiên tai/hỏa hoạn/kiểm tra y tế/thanh tra **chưa vào MVP** (không đạt câu 4).
- **Trần sự cố (Giảng viên §30.6.3, trùng AC3 US-102):** ≤ 1 sự cố "đang dạy" có biểu tượng/nhấn nhá và ≤ 2 sự cố đang hoạt động mỗi quán; sự cố thứ 3+ xếp hàng, quá hạn thì chuyển thành 1 dòng ở Sổ cái ngày (không hiện cảnh); giãn cách ≥ 1 tuần game `[GIẢ ĐỊNH]` giữa lần đầu của 2 loại sự cố khác nhau.
- **Thứ tự mở khóa theo người chơi (Giảng viên §30.7, bậc U0..U5)** khác **thứ tự phát triển VS** của BA: U0 (không sự cố, chỉ xem hành trình + tiền mặt) → U1 INC-01 → U2 INC-02, INC-03 → U3 INC-04, INC-05 → U4 INC-06, INC-07 → U5 INC-08. VS (Mục 11) được chọn **trùng chiều** với bậc mở khóa để mỗi lát cắt phát triển có thể test đúng một bậc sư phạm. **Sự cố nghiệm thu VS1 = INC-01 (phái sinh); INC-04 chỉ là bộ phun lỗi cho test (DEC-147).**
- **Đồng bộ với Economist:** xem Mục 4.27.5.

#### 4.27.4. Yêu cầu gửi vai trò khác (Brief #09)

| Mã | Gửi ai | Yêu cầu |
| :-- | :-- | :-- |
| REQ-ECO-08 | Economist | Ngưỡng/xác suất/hệ quả định lượng cho INC-01..08; dung sai `ε` đối chiếu ngày ↔ sự kiện (BR-048); `h(hour)`, mô hình sinh khách, quyết định vào quán, kiên nhẫn, `μ_pay`, `η_cashless`; `responseWindowTicks` và `DefaultResponse` từng loại |
| REQ-LECT-03 | Giảng viên | LO từng sự cố (duyệt/loại), thứ tự mở khóa, cách người chơi tự rút bài học khi quan sát (không popup giảng giải), ngưỡng chống quá tải nhận thức (ảnh hưởng `MaxRenderedAgents`, số thẻ sự cố đồng thời) |
| REQ-TL-04 | Tech Lead | Schema `CustomerJourneyEvent`, `seq`/snapshot/delta (BR-052), retention log và snapshot cho replay, ngân sách số agent/băng thông (BR-051), cách `KitchenQueue` thật khớp oracle (DEC-105); vì Gateway hiện chỉ REST (DEC-101), VS1 có thể dùng polling `GET events?afterSeq=` trước khi có WebSocket |
| REQ-DES-01 | Designer 3D | Cảnh phố + NPC + phản hồi sự cố khớp danh mục `reasonCode` và INC-01..08; mức camera Street/Store; asset tối thiểu cho VS1 |
| REQ-DES-02 | Designer 3D | Camera TPP/FPP (tham số, FOV mặc định/miền, chiều cao mắt 1,6 m, tốc độ đi, va chạm, ánh sáng gần, NPC mờ gần camera); avatar chủ quán; **ngân sách vẽ riêng từng chế độ** và LOD theo khoảng cách (DEC-154); phím/nút chuyển desktop/mobile |
| REQ-TL-05 | Tech Lead | Kiến trúc client camera/avatar/input tách khỏi Sim (DEC-151, BR-060); bước **VS2.2**; kiểm bất biến hash (US-122); Gateway từ chối trường avatar/camera; lưu tùy chọn ở client; **không đổi Sim Core**; đánh giá chi phí nếu O-12 kéo lên VS1 |
| REQ-LECT-04 | Giảng viên | Bài học nhập vai: lớp thông tin ở FPP/TPP, lợi/hại FPP so với Tổng quan, cách không bỏ lỡ sự cố khi đang ở FPP (US-118 AC5), thẻ "pull" từ avatar (US-120) |
| REQ-ECO-09 | Economist | **Không có việc** — avatar không có hệ quả kinh tế (DEC-151); chỉ xem lại nếu O-12 chuyển sang "avatar có tác động kinh tế" |

#### 4.27.5. Ghi chú trạng thái đồng bộ tài liệu

Cập nhật v1.10.2 (vòng đối chiếu `06_doi_chieu_pho_song_dong.md`):
- **Giảng viên (`02` §30, v0.8):** mã `INC-L01..L08` đã ánh xạ sang INC-01..08 (Mục 4.27.3, `06` §2.3); bậc `S0..S5` đổi thành `U0..U5` (Giảng viên tự sửa tài liệu của mình theo `06` §6.2). Câu hỏi replay ngắn lên VS3: xem `06` §5 O-4 (mặc định: lên VS3 bản 60 tick chỉ đọc).
- **Economist (`01` v0.10.1 §18, §18.7):** **đã đầy đủ** (sinh khách, vào quán, hành vi + thanh toán, sự cố, đối chiếu, buổi). Việc còn lại của Economist: `06` §6.1 (E-1..E-12) — trọng yếu cho VS1: `responseWindowTicks`/`DefaultResponse` INC-01, bảng số fixture `Beverage`, `T_grace`. BA đã điền các ô của story VS1 ở v1.10.3 (việc B-1, `06` §6.5).
- **Tech Lead (`04` v0.11 §20):** **đã có**; mã DEC đổi 120–132 → 130–142, bước `S1..S11` → `VS1.1..VS4.1`, trần Sim/vẽ theo BR-051 mới (`06` §6.3). REQ-TL-BA-01 (nâng trần, `N` = 30 tick) **đã chấp nhận**; REQ-TL-BA-02 (khách nền không click được) chấp nhận, BA thêm AC ở US-101 (B-2).
- **Designer (`phase2/02` v1.0):** `INC-V01..V08` → INC-01..09 (V08 loại), trần vẽ theo lát cắt, 8A theo giờ mở của Economist (`06` §6.4).

---

## 5. QUY TẮC NGHIỆP VỤ (BR-xxx)

### 5.1. Nhóm vận hành cốt lõi

| Mã | Quy tắc | Công thức/Ngưỡng | Hành động khi vi phạm |
| :--- | :--- | :--- | :--- |
| BR-001 | Lương theo ca | Part-time: `lương = giờ thực làm × đơn giá/giờ`; Full-time: `lương = lương cứng/30 × số ngày làm + phụ cấp` | Chặn chốt lương nếu `HoursWorked` âm hoặc vượt 24h/ngày |
| BR-002 | Trả nợ nhà cung cấp theo DPO | Thanh toán đúng ngày `DeliveryDate + DPO` (DPO tính bằng ngày game; ví dụ DPO=20 ngày game ≈ 80 giờ thực theo DEC-056/057, xem Mục 0-ter); thanh toán sớm không được giảm giá tự động trừ khi hợp đồng có điều khoản sớm trả | Quá hạn → kích hoạt BR-004 (ân hạn) rồi BR-010 (cắt công nợ) |
| BR-003 | Hạn mức vay (chỉ áp dụng từ G1/G2 — xem BR-037/040) | `Debt ≤ 0.5 × TổngMứcĐầuTư` (V-03, `01_economic_model_spec.md`); **không áp dụng ở G0** vì G0 không được vay (BR-037) | Từ chối giải ngân, không cho vượt bằng chia nhỏ khoản vay |
| BR-004 | Ân hạn mất thanh khoản | 7 ngày game kể từ khi `Cash < 0` tại thời điểm có khoản đến hạn (**≈28 giờ thực** theo DEC-056/057, xem Mục 0-ter) | Hết 7 ngày không xử lý → chuyển `Default` tự động, không cần xác nhận |
| BR-005 | Hết hạn nguyên liệu | Lô nguyên liệu quá `ExpiryDate` tự động chuyển `Spoiled`, loại khỏi tồn khả dụng | Không được bán; ghi `SpoilageIntent` vào P&L kỳ đó |
| BR-006 | Khóa mở chi nhánh thứ 2 | Không cho mở `Store` thứ 2 trước ngày game thứ 180 kể từ ngày mở `Store` đầu tiên (theo kịch bản gốc PHẦN 4.2) — **≈30 ngày thực liên tục** theo World Clock mới (DEC-056/059, Mục 0-ter). **Sửa v1.1 (DEC-049, quyết định chủ dự án):** quy tắc khóa 180 ngày của vốn góp (BR-028/`ExpansionFund`) **chỉ áp dụng cho Equity Franchise** (Epic E-34, Cơ chế 2) vì đây là sở hữu/đầu tư thật của franchisor vào company mới — tương tự ARC-02 (US-075 AC2, US-076 AC2). **Fee-only Franchise** (Cơ chế 1) và **One-time Buyout License** (Cơ chế 3) KHÔNG bị khóa 180 ngày (US-074, US-079 AC2) vì không tạo quan hệ sở hữu/mở rộng vốn thật của bên nhượng quyền — đây là bán dịch vụ/tài sản trí tuệ (brand fee, SOP, royalty), không phải mở chi nhánh. Lý do kinh tế: chỉ khóa khi có rủi ro "mở rộng trước khi kiểm chứng mô hình bằng vốn/sở hữu thật"; không khóa khi chỉ bán IP/dịch vụ không gắn sở hữu. Điều kiện tiên quyết chung cho cả 3 cơ chế: franchisor phải tự vượt mốc 180 ngày của quán gốc trước khi được bán bất kỳ gói nhượng quyền nào (X-09, giữ nguyên tinh thần "Giai đoạn Thử thách Sinh tồn Tối thiểu") | Chặn hành động `OpenNewStore` và chặn đăng bất kỳ gói nhượng quyền nào trước mốc 180 ngày của quán gốc (US-072 AC2), hiển thị số ngày còn lại; riêng company **nhận** Equity Franchise còn bị khóa `ExpansionFund` theo đúng BR-028 trong 180 ngày đầu của chính nó |
| BR-007 | Hạn mức công nợ nhà cung cấp | `AP ≤ AP_limit = min(2 × BìnhQuânMuaHàngTháng, f(CreditScore))` | Từ chối đặt hàng công nợ mới vượt hạn mức |
| BR-008 | Giá bán hợp lệ | `Price` là bội số quy định của tiền tệ chức năng (ví dụ bội 500 VND, bội 0,10 USD), nằm trong khoảng hợp lý theo `01_economic_model_spec.md` §1.6 | Từ chối input, giữ giá cũ |
| BR-009 | Bất biến kế toán | `∑Nợ = ∑Có` cho mọi bút toán; `Assets − Liabilities − Equity = 0` sau mỗi lần đóng sổ | Abort transaction / assert fail ở debug build (không commit bút toán lệch) |
| BR-010 | Cắt công nợ khi vi phạm lặp lại | Nhà cung cấp có quyền chuyển `DPO → 0` (yêu cầu trả tiền tươi) nếu người mua trễ hạn ≥ 2 lần trong 90 ngày game | Hiển thị cảnh báo trước 7 ngày game khi sắp đạt ngưỡng |

### 5.2. Nhóm Contract Engine & cưỡng chế (Brief #01)

| Mã | Quy tắc | Công thức/Ngưỡng | Hành động khi vi phạm |
| :--- | :--- | :--- | :--- |
| BR-011 | Cưỡng chế qua ký quỹ trước | Khi vi phạm, hệ thống trừ `Escrow` trước khi tạo `Dispute` | Nếu escrow không đủ → `Dispute` chuyển GM/arbitration tự động theo luật đã cấu hình |
| BR-012 | Quyền xem báo cáo đối tác | Chỉ hiển thị đúng tần suất/phạm vi đã ghi trong hợp đồng (`InformationRights`) | Truy cập ngoài phạm vi → từ chối + ghi log, không có "xem lén" |
| BR-013 | Giới hạn tài khoản mới | Tài khoản dưới ngưỡng tuổi/giao dịch không được ký hợp đồng giá trị > `NewAccountCap` (cấu hình, ví dụ 10% vốn khởi điểm chuẩn) | Chặn ký, yêu cầu tích lũy Trust Score |
| BR-014 | Chống thông đồng (collusion) | Cho phép về mặt kỹ thuật nhưng mọi giao dịch giữa các bên có dấu hiệu thông đồng bị theo dõi bởi `AntiCheatSentinel`; không cấm cứng theo đúng tinh thần RISK-M04 | Phát hiện mẫu bất thường → điều tra, phạt, không tự động hủy giao dịch hợp lệ về hình thức |
| BR-015 | Trần thị phần | Company kiểm soát > X% thị phần một loại hàng trong 1 khu phố (X do Economic Expert chốt) chịu thuế lũy tiến/chi phí quản trị tăng theo RISK-M10 | Tự động áp phụ thu từ kỳ kế toán kế tiếp, không hồi tố |
| BR-016 | Quy tắc đấu giá mặt bằng/thanh lý | Giá thắng = giá cao nhất; bước giá tối thiểu = X% giá hiện tại; đấu giá tự động kết thúc nếu không có giá mới trong Y giờ game | Giá trả dưới bước tối thiểu bị từ chối ngay |
| BR-017 | Chấm dứt hợp đồng trước hạn | Phải trả phạt đúng số ghi trong điều khoản; nếu không đủ tiền mặt, trừ từ escrow trước, phần thiếu chuyển `Payable` khẩn | Không cho "huỷ miễn phí" ngoài điều khoản đã ký |
| BR-018 | Hợp đồng người chơi rời game | NPC tiếp quản đúng điều khoản hiện có trong khoảng thời gian người chơi vắng mặt (RISK-M08) | Không tạo quyền mới cho NPC ngoài phạm vi hợp đồng gốc |

### 5.3. Nhóm đa tiền tệ (Brief #02)

| Mã | Quy tắc | Công thức/Ngưỡng | Hành động khi vi phạm |
| :--- | :--- | :--- | :--- |
| BR-019 | Tỷ giá áp dụng theo loại khoản mục | Giao dịch phát sinh (doanh thu/chi phí) → tỷ giá ngày giao dịch; khoản mục tiền tệ còn dư cuối kỳ → tỷ giá cuối kỳ; khoản mục phi tiền tệ (TSCĐ, tồn kho, trả trước) → tỷ giá ngày phát sinh, không đánh giá lại | Dùng sai tỷ giá cho loại khoản mục → chặn ở tầng `LedgerSystem` (M-06), không cho ghi sổ |
| BR-020 | Giới hạn vị thế ngoại tệ | Chỉ được mua ngoại tệ/Forward gắn nghĩa vụ thương mại thật; trần vị thế theo % doanh thu (RISK-M11) | Chặn giao dịch vượt trần hoặc không gắn nghĩa vụ |
| BR-021 | Làm tròn tiền tệ | Một chiều, nhất quán (ví dụ round-half-up theo số chữ số thập phân của từng tiền tệ); mọi phép chia tiền dùng kiểu trung gian lớn hơn, không chia nổi trực tiếp | Vi phạm bất biến tổng tiền sau quy đổi → compile-time/test chặn (V-08, V-15 mở rộng theo RISK-M15) |
| BR-022 | Tỷ giá chéo luôn suy ra qua USD | Không lưu tỷ giá chéo độc lập (ví dụ JPY/VND phải tính qua USD/JPY và USD/VND) | Chặn ở tầng dữ liệu tỷ giá (RISK-M14), không cho nhập tỷ giá chéo tay |
| BR-023 | Hiển thị ký hiệu tiền tệ kèm mã ISO khi đa tiền tệ cùng màn hình | Ví dụ `JP¥520` / `CN¥25.00`, không hiển thị `¥` trần khi có cả JPY và CNY trên cùng màn hình | QA chặn release nếu phát hiện ký hiệu trùng không kèm ISO |
| BR-024 | Chuyển giá nội bộ trong biên độ thị trường | Giao dịch nội bộ giữa 2 company cùng người chơi phải nằm trong biên độ ± X% giá thị trường tham chiếu (RISK-M13) | Vượt biên độ → kích hoạt điều tra, truy thu |

### 5.4. Nhóm ngôn ngữ (Brief #03)

| Mã | Quy tắc | Công thức/Ngưỡng | Hành động khi vi phạm |
| :--- | :--- | :--- | :--- |
| BR-025 | Không trộn ngôn ngữ trên 1 màn hình | Ngoại lệ: UGC (tên công ty/món/điều khoản tự do) và thuật ngữ viết tắt chuẩn ngành (CM, BEP, CCC, DIO, DSO, DPO...) theo DEC-035 | QA quét chuỗi tự động trước release, chặn nếu phát hiện trộn ngôn ngữ ngoài ngoại lệ |
| BR-026 | Số liệu không dịch, chỉ định dạng theo locale | Giá trị và mã tiền tệ lấy từ tiền tệ chức năng (Brief #02); dấu phân cách nghìn/thập phân theo locale hiển thị | Sai định dạng số theo locale → bug UI, không phải bug nghiệp vụ nhưng vẫn chặn release |
| BR-027 | Fallback khi thiếu bản dịch | Nếu một key chưa có bản dịch ở locale hiện tại, hiển thị theo locale mặc định hệ thống (không hiển thị key thô) | Hiển thị key thô (ví dụ `pm.section3.title`) là bug Blocker |

### 5.5. Nhóm bổ sung Vòng 2/3 — áp dụng Cross-Review (`05_cross_review_ba.md`)

| Mã | Quy tắc | Công thức/Ngưỡng | Hành động khi vi phạm | Liên kết DEC |
| :--- | :--- | :--- | :--- | :--- |
| BR-028 | Định tuyến vốn góp trong giai đoạn khóa | Vốn góp cổ phần ký trong 180 ngày đầu kể từ khi mở `Store` đầu tiên định tuyến vào `ExpansionFund`, không vào `CashOperating` | Chặn ghi nhận ngược lại; `ExpansionFund` giải ngân tự động đúng tick hết khóa | DEC-040 |
| BR-029 | Trần Profit-Sharing | `ProfitSharingRate ≤ 15%` lợi nhuận phân phối được của 1 `Store`, tính tổng mọi chính sách của cùng 1 nhân viên | Chặn lưu khi vượt trần, kể cả cộng dồn nhiều chính sách nhỏ | DEC-041 |
| BR-030 | Thứ tự quyền ưu tiên gia hạn mặt bằng | Đăng ký ý định trước khi đấu giá mở, khóa không đổi; khớp giá thắng cuối cùng trong 24h sau đấu giá | Validate thứ tự timestamp: `declaredAtTick < auctionOpenTick < auctionCloseTick < matchDeadlineTick` | DEC-042 |
| BR-031 | Khung phân rã nguyên nhân đa tác nhân | Mọi Post-Mortem có ≥2 nguồn đóng góp dùng đúng khung N1–N4 của `02_learning_design_spec.md` §19.2; N4 > 15% phải hiển thị cảnh báo "không giải thích được" | `demand_attribution_snapshot` (T-28) là nguồn dữ liệu duy nhất hợp lệ, không suy ngược từ client | DEC-043 |
| BR-032 | Dịch tham khảo UGC hợp đồng | UGC hợp đồng hiển thị nguyên văn là bản ràng buộc; dịch máy chỉ tham khảo, không ảnh hưởng `Dispute` | Thực hiện ở Presentation/Gateway, không qua Simulation Core (giữ nguyên `CP0005`) | DEC-044 |
| BR-033 | CostBehavior tài khoản FX | `RealizedFxGainLoss`, `UnrealizedFxGainLoss`, `TranslationAdjustmentOci` có `CostBehavior = NotApplicable` | `KpiEngine` loại 3 account khỏi công thức CM/BEP, hiển thị riêng ở dòng "Lãi/lỗ tỷ giá" | DEC-046 |
| BR-034 | Tiền tệ chức năng độc lập theo company | Mỗi `Company` có tiền tệ chức năng riêng theo `Country` của chính nó, không chia sẻ giữa các company cùng 1 `playerId` | Giao dịch nội bộ giữa 2 company cùng chủ vẫn tạo `FxConversion` nếu khác tiền tệ | DEC-047 |
| BR-035 | Giới hạn ContractEngine cùng shard (tới M4) | `ContractEngine` (M-37) không đảm bảo atomic giữa 2 company ở 2 shard khác nhau (REQ-TL-01, Tech Lead); do đó hợp đồng **góp vốn cổ phần** (US-035) và **cho vay ngang hàng** (US-038/039) giữa 2 người chơi chỉ được phép khi `borrowerCompany.shardId = lenderCompany.shardId` / `investeeCompany.shardId = investorCompany.shardId`, áp dụng từ M3 đến hết M4 | Chặn `ProposeContract` xuyên shard với thông báo "Chưa hỗ trợ giao dịch vốn xuyên server ở giai đoạn này — xem lại ở Phase 2"; giao dịch xuyên shard hoãn sang Phase 2 khi ContractEngine có saga/compensating transaction | REQ-TL-01 (Tech Lead, Cross-Review Vòng 2) |

### 5.6. Nhóm bổ sung v1.2 — Trần vốn & Tín dụng thực chiến (Brief #04 `00d_brief_von_va_thoi_gian.md`)

| Mã | Quy tắc | Công thức/Ngưỡng | Hành động khi vi phạm | Liên kết DEC |
| :--- | :--- | :--- | :--- | :--- |
| BR-036 | Trần vốn khởi điểm | Tổng vốn khởi điểm (Bootstrap + Equity) ở G0 ≤ **1.000.000.000 VNĐ** (quy đổi PPP sang tiền tệ chức năng khác, không theo tỷ giá danh nghĩa) | Chặn nhập/xác nhận vượt trần ở màn Cấu trúc Vốn (US-003 AC1) | DEC-050 |
| BR-037 | Cấm vay ngân hàng ở G0 | Ở G0 (ngày 0, chưa đạt điều kiện BR-038/039), chỉ 2 kênh tài trợ khả dụng: Bootstrap, Gọi vốn Cổ phần (Equity Crowdfunding/ARC-02). Không có "vay ngân hàng ngay từ đầu" dưới bất kỳ hình thức nào | Ẩn/khóa hoàn toàn form vay ở US-019/US-020 nếu công ty đang G0 (US-019 AC0, US-003 AC2); lối thoát hợp lệ duy nhất ngoài Equity ở G0 là vay ngang hàng (ARC-05, US-038) | DEC-051 |
| BR-038 | Điều kiện mở khóa G1 (vay tín chấp) | Công ty đạt **cả 2** điều kiện: (a) ≥ 3 tháng game (90 ngày game) có dòng tiền hoạt động dương liên tục từng tháng; VÀ (b) 100% các kỳ trả nợ nhà cung cấp (`Payable`) trong 90 ngày game đó đúng hạn, không `Overdue` lần nào. Không tính các tháng công ty đang `Illiquidity`/`Default`/`Liquidation` | Chưa đủ điều kiện → `CreditGate.tier1Unlocked = false`, US-019/US-081 tiếp tục khóa, hiển thị tiến trình % đạt được | DEC-053 |
| BR-039 | Điều kiện mở khóa G2 (vay thế chấp) | Công ty **sở hữu** ít nhất 1 trong: (a) bất động sản đã mua đứt (US-042, không còn `Rent` hàng tháng); (b) thiết bị (`Equipment`) đã khấu hao dưới ngưỡng cấu hình (giá trị còn lại đủ lớn để làm `Collateral`); (c) cổ phần nắm giữ ở company khác (`CapTable` entry). Không cần chờ đủ điều kiện G1 — 2 con đường độc lập (uy tín HOẶC tài sản) | Chưa có tài sản đủ điều kiện → `CreditGate.tier2Unlocked = false`, US-082 tiếp tục khóa | DEC-054 |
| BR-040 | Hạn mức & lãi suất vay tín chấp vs thế chấp | Hạn mức vay = `min(f(CreditScore), LTV × Giá trị tài sản thế chấp)` (nếu chỉ đạt G1: hạn mức = `f(CreditScore)`, ví dụ ≤ 20% vốn khởi điểm theo Mục 2.2 Brief #04; nếu đạt G2: hạn mức = `LTV × Giá trị tài sản`); lãi suất vay tín chấp **luôn lớn hơn** lãi suất vay thế chấp cùng kỳ hạn | Chặn giải ngân vượt hạn mức tính theo công thức; `f(CreditScore)` và `LTV` do Chuyên gia Kinh tế chốt số (REQ-ECO mới, xem Mục 14.1) | DEC-055 |

### 5.7. Nhóm bổ sung v1.3 — Địa lý thực (Brief #05 `00e_brief_dia_ly_thuc.md`)

| Mã | Quy tắc | Công thức/Ngưỡng | Hành động khi vi phạm | Liên kết DEC |
| :--- | :--- | :--- | :--- | :--- |
| BR-041 | Nhiều nhãn khu kinh tế theo tỷ trọng trên 1 quận/huyện thật | Mỗi node `Region` cấp quận/huyện có một tập `EconomicZoneWeight[]` gồm (nhãn ∈ {CBD, Đại học, Dân cư, Công nghiệp, Du lịch,...}, tỷ trọng %), với `Σtỷ trọng = 100%`; không còn ràng buộc "1 khu = 1 nhãn duy nhất" của kịch bản gốc (ví dụ Quận 1 TP.HCM: 80% CBD, 20% Du lịch) | Chặn lưu nếu tổng tỷ trọng ≠ 100% hoặc có nhãn trùng lặp trong cùng 1 node; hành vi khách hàng (4 kiểu theo kịch bản gốc §2.1) được tính theo **trộn trọng số** của các nhãn, không chọn nhãn "nổi bật nhất" một cách tùy ý | DEC-061 |

### 5.8. Nhóm bổ sung v1.4 — Đa mô hình kinh doanh (Brief #06 `00f_brief_da_mo_hinh_kinh_doanh.md`)

| Mã | Quy tắc | Công thức/Ngưỡng | Hành động khi vi phạm | Liên kết DEC |
| :--- | :--- | :--- | :--- | :--- |
| BR-042 | `BusinessModel` bất biến sau khi thành lập công ty | `Company.businessModelId` được gán đúng 1 lần tại US-084 AC4 và **không thể đổi** trong suốt vòng đời công ty đó — giống nguyên tắc tiền tệ chức năng bất biến (DEC-023/US-053 AC1); muốn đổi ngành, người chơi phải mở công ty mới (theo BR-043) | Chặn mọi API/UI cho phép sửa `businessModelId` của company đã có giao dịch đầu tiên; màn Settings chỉ hiển thị thông tin ngành ở dạng chỉ-đọc (US-084 AC5) | DEC-072 |
| BR-043 | Điều kiện mở công ty thứ 2 ở ngành khác | Người chơi chỉ được mở `Company` thứ 2 (cùng ngành hoặc khác ngành) sau khi công ty đầu tiên của họ đã vượt mốc **180 ngày game** kể từ ngày mở `Store` đầu tiên (≈30 ngày thực theo DEC-056/059, Mục 0-ter) — đúng tinh thần BR-006 "Giai đoạn Sinh tồn Tối thiểu" | Chặn hành động `FoundCompany` (lần 2+) trước mốc 180 ngày của company đầu, hiển thị số ngày còn lại; không yêu cầu công ty đầu phải vẫn `Healthy` tại thời điểm mốc, chỉ yêu cầu đã tồn tại đủ 180 ngày game | DEC-075 |

### 5.9. Nhóm bổ sung v1.5 — Đa dạng F&B & kênh phục vụ (Brief #07 `00g_brief_da_dang_fnb_va_giao_hang.md`)

| Mã | Quy tắc | Công thức/Ngưỡng | Hành động khi vi phạm | Liên kết DEC |
| :--- | :--- | :--- | :--- | :--- |
| BR-044 | Hàng đợi bếp dùng chung (shared kitchen capacity contention) | Đơn `OrderChannel=Delivery` và đơn `OrderChannel=DineIn`/`Takeaway` của cùng 1 `Store` cạnh tranh **cùng một** `KitchenQueue` (không có 2 line sản xuất tách biệt); thứ tự xử lý mặc định là FIFO giữa các kênh, không có ưu tiên ngầm cho bất kỳ kênh nào trừ khi người chơi tự cấu hình SOP ưu tiên minh bạch (hiển thị được, không phải hành vi ẩn). **Nâng cấp "Khu bếp giao hàng riêng"** (tạo 1 `CapacityUnit` sản xuất độc lập cho kênh Delivery) là tính năng **HOÃN** — chỉ ghi nhận như placeholder milestone (dự kiến sau M6, chưa thiết kế chi tiết tham số/giá mua, Tech Lead/Economist chốt ở vòng riêng khi mở) | Khi tổng tải (Dine-in + Takeaway + Delivery) vượt công suất bếp của `Store`, thời gian chờ tăng đồng thời cho **mọi** kênh đang hoạt động — không phải chỉ kênh Delivery; cảnh báo nghẽn hiển thị theo đúng cơ chế US-008 (giám sát hàng đợi), mở rộng để liệt kê rõ tỷ trọng từng kênh đang chiếm hàng đợi tại thời điểm nghẽn, giúp người chơi quyết định tạm ngắt 1 `DeliveryPlatformProfile` (US-095) thay vì chịu balk ở cả 2 kênh | DEC-085 |

### 5.10. Nhóm bổ sung v1.6 — Hạ tầng Ledger & idempotency (UAT M0 Ledger Persistence)

| Mã | Quy tắc | Công thức/Ngưỡng | Hành động khi vi phạm | Liên kết DEC |
| :--- | :--- | :--- | :--- | :--- |
| BR-045 | Mọi `ILedgerStore` implementation dùng cho môi trường có từ 1 player thật trở lên (production/staging) PHẢI tự enforce uniqueness vật lý trên khóa `(companyId, dayIndex, idempotencyKey)` (hoặc tương đương nghiệp vụ) — `LedgerSystem`/Application KHÔNG tự kiểm tra trùng đơn trong-RAM, đây là chủ ý thiết kế (DEC-095), không phải lỗ hổng chưa fix | `PostgresLedgerStore` tham chiếu: `UNIQUE (company_id, day_index, idempotency_key)` ở bảng `ledger_event` (migration `0002_ledger_event_sourcing.sql`), chặn đúng cả dưới race condition thật (2 request đồng thời) | Nếu 1 `ILedgerStore` implementation mới KHÔNG enforce uniqueness (ví dụ 1 adapter in-memory/demo không nối Postgres thật) được dùng ở môi trường có player thật → coi là **vi phạm BR-045, Blocker**, không được triển khai; `InMemoryLedgerStore`/mọi fake test chỉ được dùng trong unit test, PHẢI chặn ở code review/CI nếu bị đưa vào cấu hình production/staging | DEC-095 |
| BR-046 | Sổ sách mỗi company độc lập tuyệt đối — không bao giờ lẫn giữa 2 người chơi khi flush `LedgerOutbox` | 1 `PendingFnbSale.CompanyId` CHỈ được post vào đúng `LedgerSystem` có `CompanyId` khớp tuyệt đối (so sánh `int` chặt, không khớp gần đúng); mọi `ISimSystem` thật `Enqueue` vào `LedgerOutbox` ở các lượt sau PHẢI gán đúng `CompanyId` của company sinh giao dịch; mọi điểm gọi `SimulationKernel.FlushLedgerOutboxAsync(ledgerSystem)` PHẢI truyền đúng 1 `LedgerSystem` instance tương ứng company đang flush trong 1 lần gọi (không dùng chung 1 `LedgerSystem` cho nhiều company) | `FlushLedgerOutboxAsync` chặn ngay đầu vòng lặp mỗi item: `if (sale.CompanyId != ledgerSystem.CompanyId) throw LedgerOutboxCompanyMismatchException` → item vào `Failed`, KHÔNG có `LedgerEvent`/`JournalEntry` nào được ghi (xác nhận bằng Postgres thật, 0 bản ghi ở cả 2 company); vi phạm được coi là **Critical/Blocker** (sai lệch tài chính giữa 2 người chơi, không tự phát hiện được bằng ΣDr=ΣCr) | DEC-096 |

### 5.11. Nhóm bổ sung v1.10 — Phố sống động (Brief #09 `00i_brief_pho_song_dong.md`)

| Mã | Quy tắc | Công thức/Ngưỡng | Hành động khi vi phạm | Liên kết DEC |
| :--- | :--- | :--- | :--- | :--- |
| BR-047 | **Sự kiện do Sim Core sinh là nguồn sự thật của mọi con số cấp-khách; hình ảnh KHÔNG là nguồn sự thật.** Mọi thay đổi trạng thái kinh tế (`Order`, `Payment`, `JournalEntry`, `CMLoss`) chỉ do Sim Core tạo; client không gửi "kết quả" lên server, chỉ gửi lệnh (đòn bẩy, phản ứng sự cố, camera không phải lệnh). Số trên HUD (đếm khách, doanh thu, hàng đợi) suy ra từ event stream/ReadModel, không từ vị trí/số model 3D hay animation | Nội suy hình giữa 2 tick và cap hiển thị (BR-051) không được đổi bất kỳ sự kiện/`Money` nào: cùng seed + cùng lệnh ⇒ cùng hash chuỗi sự kiện và cùng tổng Ledger, bất kể cap hiển thị/tốc độ 1x-4x/camera | Bất kỳ test nào cho thấy số liệu đổi theo cap hiển thị/tốc độ/camera = **Blocker**; client gửi con số kinh tế lên server = bị Gateway từ chối và ghi log | DEC-104 |
| BR-048 | **Đối chiếu số cấp-ngày ↔ tổng sự kiện cấp-khách** (cầu nối 2 mô hình, DEC-105) | Với mỗi `(companyId, dayIndex)`: (a) `count(OrderPlaced)` = số `Order` (theo kênh); (b) `Σ PaymentCompleted.amount` = tổng doanh thu bút toán Ledger của ngày, **sai số 0** (`Money` nguyên); (c) `count(Balk*/Abandoned*/PassBy)` theo `reasonCode` = số khách/đơn mất dùng để tính `CMLoss`; (d) KPI cấp-ngày của `MarginBasedCalculator`/`KitchenCapacityCalculator` (oracle) lệch so với tổng sự kiện trong dung sai `ε` của Economist 18.8.4 (D: ±1 khách, ≤ 2 VNĐ × N_đơn + Δ_WIP; S, M ≥ 100: ⌈3√(E/M)⌉ và ±2,4% CM), đối chiếu theo thang T0–T12 do Tech Lead thực thi (`04` §20.5, DEC-133); `KitchenQueue`/`PrepTicket` thật là nguồn, công thức tổng hợp là oracle. **Lưu ý từ changelog Economist (C-55/DEC-114, `01_economic_model_spec.md` §18.5 — thân mục chưa viết):** các con số tháng ở §17.6.5 đúng cho **tải phẳng** và là **cận trên** của tổn thất khi tải theo giờ thật; vì vậy oracle đối chiếu với sự kiện cấp-khách phải là oracle theo giờ (`HourlyKitchenOracle`, thang kiểm thử T0–T9 có dung sai tường minh), **không** đối chiếu thẳng với số tháng §17.6.5 (VD: ≈ 47,9 triệu đồng thay vì 92,77 triệu của ví dụ Lẩu 140%) | Lệch (a)-(c) = **Critical/Blocker**; lệch (d) vượt `ε` = **Major**; ngày bị gắn cờ "Lệch đối chiếu", không được dùng làm cơ sở Post-Mortem/báo cáo hợp nhất cho tới khi giải thích được | DEC-105 |
| BR-049 | **Không có sự cố "trang trí"; mọi sự cố có hệ quả đo được qua Ledger/KPI và có LO được Giảng viên duyệt** | Mỗi `IncidentType` phải khai báo ≥ 1 loại hệ quả: (i) dòng tiền/hao hụt/chi phí ⇒ `JournalEntry` có `sourceIntent` chứa `incidentId` (đi qua `LedgerOutbox`, BR-045/046); (ii) cơ hội bị mất không có dòng tiền ⇒ bản ghi `CMLoss` gắn `incidentId` trong KPI (không tạo bút toán giả); và ≥ 1 `loIds` được Giảng viên duyệt, `enabled=true`. Không `IncidentType` nào được sinh nếu thiếu 1 trong 2 | `IncidentType` thiếu hệ quả hoặc thiếu LO duyệt → bị chặn ở bước nạp cấu hình (`enabled=false`), build phát hành fail; `Incident` đã sinh mà không có `JournalEntry`/`CMLoss` nào sau khi `Resolved` → lỗi **Major** | DEC-106 |
| BR-050 | **Ledger độc lập Company vẫn bất biến trong cảnh phố chung** | Khách/sự cố/dòng người là **thế giới chia sẻ** trong 1 `Street`, nhưng mỗi hệ quả tiền chỉ post vào `LedgerSystem` của **company chủ quán sinh ra giao dịch** (BR-046); `Street`/`Storefront`/`Lot` **không chứa trường tiền** và không có sổ riêng. Event stream lọc theo quyền (M-35): người chơi A chỉ thấy của quán B các tín hiệu **công khai** (mặt tiền, đông/vắng, hàng đợi nhìn thấy từ ngoài, giá niêm yết, rating công khai); không thấy `Money`, doanh thu, CM, số khách tổng hợp, tồn kho, hay ngưỡng nội bộ | Sự kiện/payload chứa dữ liệu nội bộ của công ty khác bị gửi tới client không có quyền = **Critical** (rò rỉ thông tin giữa 2 người chơi); `JournalEntry` của khách quán A xuất hiện ở sổ company B = **Critical/Blocker** (BR-046) | DEC-092, DEC-096 |
| BR-051 | **Giới hạn số khách đồng thời, tách mục tiêu nội dung – mô phỏng – vẽ (v1.10.2, DEC-146, `06_doi_chieu_pho_song_dong.md` §4)** | (a) **Mô phỏng (Tech Lead sở hữu):** `MaxActiveAgentsPerStreet` cứng / ngưỡng mềm: **VS1–VS2 = 128 / 96; VS3–VS4 = 256 / 192** (mở 256 cùng INC-04 stress); trần cứng **không có nhánh từ chối khách** — validator Little ≤ 0,8 × trần chặn cấu hình; chạm trần lúc chạy ⇒ assert + cảnh báo vận hành, không âm thầm cắt; (b) **vượt ngưỡng mềm:** intent `PassBy` mới gộp thành sự kiện `PassedBy{count, reasonCode}` (batch); intent chọn quán luôn là agent đầy đủ; không khách nào bị xóa/không sinh; (c) **vẽ (Tech Lead đặt số cổng CI, Designer đề xuất):** `MaxRenderedAgents` desktop **VS1 = 30, VS2–VS3 = 60, VS4 = 100 chỉ khi đo thật ở VS3 đạt cổng** (không thì ở 60); khách nền cosmetic (client sinh tất định, không `agentId`) ≤ 20 (VS1), ≤ 40 desktop / ≤ 16 mobile (VS2+); mobile browser: đo và ghi số, **không chặn nghiệm thu** ở VS1–VS4 (mục tiêu 30), cổng cứng ở VS5; (d) khách vượt cap **vẽ** vẫn là agent đầy đủ trong Sim, chỉ LOD/gộp "k khách/hình"; agent ngoài cửa sổ trình diễn 60 m không vẽ và không tính vào cap vẽ (DEC-148); (e) ưu tiên chi tiết: khách trong quán > khách được theo dõi > khách liên quan sự cố > khách còn lại; (f) sự kiện bỏ về/thanh toán lỗi/hết hàng luôn được vẽ dù đám đông nền bị rút gọn, hình đại diện gộp phải ghi "k khách/hình" hoặc có bộ đếm thực (yêu cầu giáo dục của Giảng viên §30.3, không chỉ kỹ thuật); (g) **mục tiêu nội dung (BA, DEC-109 "vài chục")** là kịch bản kiểm thử, không phải cap: VS1 10–15, VS2 ≤ 30, VS3 ≤ 60 intent agent ở đỉnh thường; (h) quy tắc số: khi hai tài liệu đo cùng một đại lượng, **số ngặt hơn là cổng cho tới khi có số đo thật**; nới chỉ bằng DEC mới kèm số đo | Khách bị xóa/không sinh chỉ vì vượt cap mà không có `batch` = vi phạm BR-048(a) (lệch số khách) → **Blocker**; cap vẽ làm đổi hash sự kiện/Ledger = vi phạm BR-047; client vượt ngân sách §4.2 của `06` = fail cổng CI | DEC-109, DEC-104, DEC-146 |
| BR-052 | **Khôi phục khi client mất kết nối: snapshot + delta, server là nguồn** | Mỗi sự kiện có `seq` tăng đơn điệu theo `Street`; client lưu `lastAckSeq`; khi nối lại nhận `Snapshot(tick T)` + `Delta` `seq > lastAckSeq`; khoảng offline vượt bộ đệm **`N` = 30 tick** (Resume bằng delta; retention stream/replay vẫn 1 ngày game, Tech Lead §20.9) ⇒ snapshot đầy đủ + bản tóm tắt, không phát lại từng khách; sự kiện trùng `seq` bị bỏ, lệch thứ tự được sắp lại, khoảng trống `seq` ⇒ yêu cầu snapshot; lệnh người chơi idempotent theo `(commandId)`/`(incidentId, playerId)`; **online**: thế giới không dừng khi client rớt (World Clock, DEC-056/057); **tập lái**: Sim tạm dừng khi mất liên lạc với host | Trạng thái client sau khôi phục khác hash server = lỗi **Major**; lệnh bị áp 2 lần = **Critical** (kép bút toán, BR-045) | DEC-104 |
| BR-053 | **Thời hạn phản ứng sự cố và phản ứng mặc định** | Mỗi `IncidentType` có `responseWindowTicks` (Economist 18.8.1: INC-01 = 30 — chính thức VS1; INC-02 60; INC-03 20; INC-04 45; INC-05 120; INC-06 30; INC-07 1.440; INC-08 240; INC-09 360 — các dòng ngoài INC-01 là `[GIA DINH]`) và `DefaultResponse` (mặc định = SOP nếu công ty có SOP tự động theo E-28/US-071, nếu không = phương án "không làm gì"); đếm theo tick game, đóng băng khi tạm dừng (tập lái), chạy tiếp khi offline (online); hết hạn ⇒ áp `DefaultResponse` với `Decision.source=Auto`. **Điều kiện kết thúc INC-01 (v1.10.5, `01` §18.10.3 — thay mọi cách hiểu "kết thúc khi hàng < `L_tol`"):** sự cố kết thúc tại đầu tick τ khi **đồng thời** (1) **10 phút liên tiếp không còn lượt bỏ về** ($W_{10}(τ)=0$; lượt bỏ gồm `BalkedInQueue` mọi lý do, `AbandonedWaiting`, `BalkedAtDoor{QueueTooLong}`) và (2) τ ≥ `start + responseWindowTicks` (sàn 30 tick); nếu người chơi **áp dụng** đòn bẩy công suất (`ADD_STAFF`) ở tick k thì sàn là **`k + 10`** (10 tick quan sát để xác nhận bằng số). `resolution=3 (Expired)` **chỉ** khi quán đóng cửa; `1 (Player)` nếu có phản hồi hợp lệ trong cửa sổ; `2 (Auto)` nếu hết cửa sổ không phản hồi. Không có trần thời gian (ρ > 1 ⇒ sự cố mãn tính, một thẻ); ≤ 1 INC-01 mở/quán. `L_tol` chỉ còn dùng cho balking ở cửa. **(v1.10.7)** *Cửa sổ:* lượt bỏ ở giây `s` được đếm trong $W_{10}$ tại đầu tick τ (giây `T`) khi `0 ≤ T − s ≤ 600` — cùng định nghĩa cho cờ bật (≥ 3), severity C3 (≥ 6) và kết thúc (= 0) (DEC-179). *Thứ tự tại tick đóng cửa:* xét điều kiện kết thúc tự nhiên trước; thỏa ⇒ Player/Auto; chỉ khi chưa thỏa mới `Expired` (DEC-178). *Phản hồi không đổi công suất* (voucher, "không làm gì") và `ADD_STAFF` bị từ chối không đổi sàn. **(v1.10.8) Hạn chót phản hồi (DEC-181/182):** lệnh gửi khi tick đang hiển thị là `v` áp dụng ở `t_apply = v + 1`; được nhận khi `t_apply < t_deadline = min(start + responseWindowTicks, t_close)` (`t_close` = tick quán chuyển sang đóng cửa); ngược lại từ chối ngay mã `WindowClosed` (6), không vào hàng chờ, không `Decision`, không bút toán, không đổi `StateHash`. Sự cố đã kết thúc ⇒ `IncidentEnded` (7); id chưa từng cấp ⇒ `UnknownIncident` (2). Đếm ngược trên thẻ = `N(v) = t_deadline − 1 − v` phút game; `N ≤ 0` ⇒ "Hết thời gian phản hồi", nút vô hiệu | Sự cố `Active` quá `responseWindowTicks` mà không có `Decision` (kể cả Auto) = lỗi **Major** (sự cố "treo"); sự cố kết thúc trước sàn `τ_min` (= `start+30`, hoặc `k+10` nếu đòn bẩy công suất áp dụng ở tick k — **sàn này có thể sớm hơn `start+30`**, DEC-180) trừ trường hợp đóng cửa, hoặc kết thúc khi $W_{10}>0$, hoặc sống qua tick đóng cửa = lỗi **Major** (T19) | DEC-106, DEC-012 |
| BR-054 | **Replay chỉ đọc và xác định** | Replay phát lại từ snapshot + log `CustomerJourneyEvent` đã lưu, tuân theo cùng seed (D-06); không phát lệnh, không tạo `JournalEntry`; hash chuỗi sự kiện replay = hash lúc chạy thật; tập lái: cửa sổ `R` `[GIA DINH: 1440 tick]` + có thể fork (Could) qua What-If sandbox trên bản sao; online: chỉ xem lại cửa sổ `60 tick` `[GIA DINH]`, quán của mình, không tua tương lai, không tạm dừng | Replay làm đổi Ledger/state thật = **Blocker**; replay không khớp hash = **Major** | DEC-104, DEC-108 |
| BR-055 | **Đòn bẩy từ cảnh dùng chung pipeline lệnh và khóa giá tại điểm đặt hàng** | Lệnh đổi giá/thực đơn/nhân sự/kênh từ cảnh đi qua `CommandGateway` (M-34), validate như UI bảng (BR-008 giá hợp lệ, BR-007/BR-001...); áp dụng từ tick kế tiếp; `OrderLine.unitPrice` khóa tại tick `OrderPlaced` (khách đã đặt không bị đổi giá giữa chừng); đổi kênh không hủy đơn đang chạy (US-095 AC3). **(v1.10.8) Mục chờ Economist — BUG-025:** khóa giá hiện không kiểm lại ngân sách khách tại `OrderPlaced` (F2 hạt 130: giá 10.000.000 giữ 20 tick ⇒ 3 đơn 10 triệu); luật do Economist chốt ở `01`; **chặn mở đòn bẩy giá cho người chơi (VS1.7)** | Lệnh từ cảnh bỏ qua validate = **Critical**; đổi giá hồi tố cho đơn đã đặt = **Major** | DEC-104 |
| BR-056 | **Toàn vẹn khách/đơn: không kẹt, không mồ côi** | Mỗi `CustomerAgent` kết thúc với đúng 1 `outcome`; mỗi `Order` kết thúc ở đúng 1 trạng thái ∈ {Completed, Refunded, Cancelled}; nhân viên nghỉ/bỏ ca giữa lúc có `PrepTicket` ⇒ `PrepTicket` tái gán cho người khác hoặc quay lại hàng đợi, không mất; hết nguyên liệu/payment lỗi giữa chừng ⇒ khách chuyển đúng 1 outcome kết thúc, `Order` (nếu đã tạo) chuyển `Cancelled/Refunded` kèm bút toán đối ứng | FSM kẹt (test exhaustive M-09) hoặc agent/đơn không có trạng thái kết thúc sau `T_max` `[GIA DINH: BA]` = 240 phút game (≈ 2 × (dwell tối đa 90 + `T_cancel` 25); Economist chưa định nghĩa `T_max` — chủ: Economist xác nhận, mức P2, không chặn VS1) = **Major** | DEC-103 |
| BR-057 | **Dữ liệu phố bám `Region` thật, không hard-code** | `Street.regionId` trỏ đúng 1 `Region` cấp District (Brief #05); `PedestrianFlow` dùng `populationDensityPerKm2`, `economicZoneWeights[]` (BR-041) và thể hiện `source/asOfDate` (DEC-064); tên quận/đường lấy từ `Region`/`Street.name` (không chuỗi cố định trong UI); `Street` thiếu dữ liệu nền → không chạy | Chạy `Street` với `Region` thiếu mật độ (hoặc = 0) = lỗi **Major**; hard-code địa danh = lỗi **Minor** | DEC-107 |
| BR-058 | **Giờ của Sim Core là nguồn duy nhất cho mọi hệ quả theo buổi** | Mọi thứ phụ thuộc giờ (nhu cầu, mở/đóng cửa, ca nhân viên, món theo buổi, ánh sáng, biển hiệu, âm thanh, persona) đọc `GameClock{day, minuteOfDay, period}` từ snapshot/delta; client KHÔNG suy ra từ đồng hồ máy, `Date.now()` hay tự đếm; client chỉ nội suy **giữa 2 giá trị `GameClock` do server cấp**. `period` do Sim tính từ bảng ranh giới cấu hình (Sáng 05:00–10:59, Trưa 11:00–13:59, Chiều 14:00–17:59, Tối 18:00–04:59 — **đã chốt**, Economist DEC-120, 18.7.1/18.8.6) | Client hiển thị/quyết định theo giờ khác `GameClock` server = **Major**; hiệu ứng trình diễn đổi số liệu = vi phạm BR-047 (**Blocker**); đổi giờ máy làm đổi hành vi = **Major** | DEC-115, DEC-119 |
| BR-059 | **Ranh giới buổi, nửa đêm và chuyển ngày** | `period` có miền kín trên 1440 phút: Tối bao trùm 18:00→04:59 qua 00:00, mỗi `minuteOfDay` thuộc đúng 1 buổi (không hở, không chồng); chuyển ngày xảy ra đúng tại `minuteOfDay` 1439→0; chuyển buổi mượt ở lớp trình diễn không làm đổi `period` của Sim; doanh thu gán `dayIndex` theo tick giao dịch (**đã xác nhận**, Economist 18.8.6) | Có `minuteOfDay` không thuộc buổi nào/thuộc 2 buổi = **Critical** (test exhaustive 1440 giá trị); bút toán sai `dayIndex` ở ranh giới = **Critical** (BR-045/048) | DEC-115, DEC-116 |
| BR-060 | **Avatar và camera chỉ là trình diễn (client); không đổi mô phỏng** (DEC-151, DEC-104) | Vị trí, hướng nhìn, chế độ camera, va chạm, tùy chọn chống say của avatar **chỉ sống ở client**: không gửi server, không vào snapshot/delta/`StateHash`/`EventLogHash`/Ledger/KPI/công suất bếp/sự cố; NPC không né avatar. Test bất biến: cùng seed ± avatar/camera ⇒ cùng `EventLogHash`, `StateHash`, tổng Ledger (US-122). "Avatar có tác động kinh tế" (đứng quầy phục vụ) là ngoài MVP, cần Brief riêng | Hash/Ledger đổi theo avatar/camera = **Blocker**; client gửi trường avatar/camera bị Gateway từ chối + log; avatar tạo/triệt tiêu khách hay công suất = **Blocker** | DEC-151, DEC-104 |
| BR-061 | **Cùng một cảnh, cùng nguồn dữ liệu cho 3 chế độ camera** (Tổng quan · TPP · FPP) (DEC-153, DEC-154) | 3 chế độ đọc cùng event stream/ReadModel/`GameClock`; chuyển chế độ **≤ 0,5 s**, không tải lại cảnh, không đổi độ phân giải mô phỏng, **giữ lựa chọn** (khách theo dõi, sự cố/thẻ mở, bộ lọc); đồng hồ ngày–đêm và 4 buổi như nhau; LOD theo **khoảng cách tới camera** (không theo chế độ); ngân sách vẽ riêng từng chế độ (Designer chốt, cổng CI như BR-051); bỏ về/thanh toán lỗi/hết hàng luôn được vẽ (BR-051(f)) | Số liệu hiển thị khác nhau giữa chế độ trong cùng tick = **Major**; chuyển chế độ đổi hash = **Blocker** (BR-047); mất lựa chọn khi chuyển = **Minor** | DEC-153, DEC-154 |
| BR-062 | **Tương tác qua avatar chỉ là đường vào khác cho cùng lệnh/thẻ "pull" đã có** (DEC-152; mở rộng BR-055, BR-050) | Nhắm/bấm vào khách, quầy, POS, ray phiếu, biển ⇒ mở **đúng thẻ** Tổng quan mở cho đối tượng đó (số chỉ hiện sau khi chạm) và gửi lệnh qua `CommandGateway` với cùng validate; **không có lệnh nào chỉ có ở FPP/TPP**; quán/khách người chơi khác chỉ thấy phần công khai, avatar không vào nội thất quán khác | Lệnh từ FPP/TPP bỏ qua validate = **Critical** (BR-055); lộ dữ liệu nội bộ công ty khác = **Critical** (BR-050); thẻ hiện số trước khi chạm = **Minor** (nguyên tắc pull, Giảng viên §30.2) | DEC-152 |
| BR-063 | **Điều khiển, va chạm và khả dụng của avatar** (DEC-156) | Desktop WASD + chuột (nhìn tự do, phím chuyển góc); mobile browser joystick ảo + vuốt nhìn + nút chuyển góc; va chạm tường/nội thất xử lý **ở client** (không gửi server); FPP **không rung đầu mặc định**, FOV `60–100°`, tùy chọn "Giảm chuyển động"; avatar ẩn thân ở FPP; tùy chọn lưu ở client, không vào Sim | FOV ngoài miền, rung đầu bật mặc định, hoặc avatar xuyên tường/nội thất = **Minor** (ghi nhận, sửa ở bản sau); tùy chọn đi vào Sim/Ledger = **Blocker** (BR-060) | DEC-156 |
| BR-064 | **Vector tình huống: rút một lần cho mỗi (công ty, ngày), tất định theo hạt giống, không phụ thuộc người quan sát** (v1.10.6; DEC-164/165/167/168/171; mở rộng BR-047) | (a) Mọi biến thiên mức tải của công ty $c$ ở ngày $D$ (số quán cạnh tranh `N`, nguyên mẫu phân khúc, độ nhộn nhịp `ω_ord`, ngày cao điểm/đông vừa, thời tiết) nằm trong **một vector Ω** rút đúng 1 lần ở tick `D × 1440`, ghi vào event stream (`ScenarioDrawn`) trước mọi sự kiện khách của ngày; mọi oracle/đối chiếu đọc vector đã ghi; (b) hạt giống $S_c$ = `Derive(worldSeed ⊕ DOM_COMPANY, companyId)`, thời tiết $S_r$ = `Derive(worldSeed ⊕ DOM_REGION, regionId)`; khóa thời gian `dayIndex`; **cấm** đồng hồ máy, thứ tự kết nối/tạo công ty, `System.Random`, `Guid`, `DateTime`, `string.GetHashCode`, thứ tự duyệt `Dictionary/HashSet`; (c) **chế độ S** = chơi thật (build phát hành); **chế độ D** (`ScenarioMode=Fixed`, hạt giống legacy, ν=1, ΔI=0) chỉ cho oracle/replay golden và **không bao giờ** bật cho người chơi thật; cờ `ScenarioMode` + `SeedDerivation` nằm trong `rulesetVersion`; (d) lịch thứ `d(D)` và mùa `s(D)` **chung cho mọi người chơi**; thời tiết chung theo `Region` (mặc định, O-17) — đây là chỗ **duy nhất** hai công ty được phép tương quan; (e) vector **không** phụ thuộc avatar/camera/tốc độ/tua nhanh/số người xem (BR-060); tải lại không re-roll; (f) đối chiếu BR-048(d) ở chế độ S dùng dung sai **có điều kiện theo vector đã ghi** (`01` §18.8.4); kiểm bộ sinh dùng dung sai không điều kiện riêng (T-S1..T-S8) | Hai lần chạy cùng `(worldSeed, companyId, regionId, dayIndex)` cho vector khác = **Blocker**; vector đổi theo thứ tự tạo công ty/đồng hồ máy/avatar = **Blocker**; vector rút lại sau tải lại = **Critical**; chế độ D bật ở build phát hành = **Blocker**; golden VS1.1–VS1.5B đổi hash do thay đổi sinh kịch bản = **Critical** | DEC-164, DEC-165, DEC-167, DEC-168, DEC-171, DEC-104 |
| BR-065 | **Phủ bài học: ngẫu nhiên không được làm người chơi bỏ lỡ LO-85** (v1.10.6; DEC-166/169/170/173/177) | (a) Lớp tải theo ρ_đỉnh tại c = 1: **L** < 0,70 · **M** 0,70–<0,80 · **H** ≥ 0,80 (Economist `01` §18.10.4/§18.11.3 sở hữu ngưỡng; **Tech Lead `LoadBand` phải dùng 0,70/0,80**, không 70/90, DEC-177); (b) ngày cao điểm theo **lưới có nhiễu** (khối 12 ngày, đúng 1 ngày cao điểm/khối, vị trí rút từ $S_c$): khoảng cách hai ngày cao điểm ≤ 23 ngày; biên mỗi ngày 1/12; (c) ngưỡng nghiệm thu (đo "xảy ra", c = 1, tập `companyId` cố định): chưa từng A ≤ 4% @21 ngày, ≤ 1% @30; cả A và B ≥ 83% @30; chưa từng B ≤ 16% @30, ≤ 7% @45 (US-124); (d) **phủ đạt bằng thiết kế mẫu**, không bằng cách đổi hazard/hạt giống; Incident Teaching Director chỉ đổi thứ tự/thời điểm gắn thẻ (E-12); (e) cú sốc nhu cầu của ngày cao điểm/đông vừa cộng vào $I_{eff}$ **không** nhân `d, s, ω_w` và phần "thường" nhân hằng chuẩn hóa ν (`NuBps=5550`) để **bảo toàn nhu cầu trung bình** (DEC-110/170) — không tạo cầu mới; (f) đổi bất kỳ bảng ppm/ν/B của `01` §18.11 ⇒ chạy lại T-S5 và cập nhật ngưỡng bằng DEC mới | Đo ra dưới ngưỡng = **Major** (chặn UAT lát cắt có bộ sinh S); Teaching Director đổi vector/hazard = **Blocker** (E-12); `LoadBand` lệch ngưỡng Economist = **Major** | DEC-166, DEC-169, DEC-170, DEC-173, DEC-177 |
| BR-066 | **Ngày đặc biệt là sự kiện có tên, nhìn thấy trước giờ đỉnh, không lộ số** (v1.10.6; DEC-106/168/170; Giảng viên §30.2 "pull") | Ngày cao điểm hoặc đông vừa hiển thị đúng 1 tên sự kiện (danh mục do Giảng viên/Designer duyệt, nhãn do Sim cấp, BR-058) trên HUD + dấu hiệu trong cảnh từ **05:00** cùng ngày; ngày không có cú sốc không có tên; **không** hiển thị ρ, số khách dự kiến, nhãn "nên/không nên thuê"; `ScenarioPreview` (đọc vector tương lai) **chỉ cho Teaching Director phía server**, Gateway **không** phát cho client (BR-050); hiển thị lịch sự kiện nhiều ngày trước = **Could**, chờ Giảng viên (có thể làm lộ lời giải) | Ngày `a > 0` thiếu tên, hoặc ngày `a = 0` có tên = **Major**; client nhận vector/preview tương lai hoặc số ρ = **Critical** (lộ thông tin, BR-050); tên sự kiện do client tự suy = **Major** (BR-058) | DEC-106, DEC-168, DEC-170 |

---

## 6. LUỒNG NGHIỆP VỤ (MERMAID)

### 6.1. Năm bước Pre-launch

```mermaid
flowchart TD
    A[Bước 1: Khảo sát thực địa] --> B[Đàm phán thuê mặt bằng<br/>với Chủ nhà NPC/người chơi]
    B --> C{Đạt thoả thuận?}
    C -- Không --> A
    C -- Có --> D[Bước 2: Chọn cấu trúc vốn<br/>Bootstrap / Vay / Gọi vốn]
    D --> E[Bước 3: Thiết kế layout 3D<br/>& mua CapEx]
    E --> F[Bước 4: Tuyển dụng & xếp ca]
    F --> G[Bước 5: Chọn NCC, thiết kế menu,<br/>định giá]
    G --> H{Tất cả 5 bước hoàn tất?}
    H -- Chưa --> G
    H -- Rồi --> I[Cắt băng khánh thành<br/>Mở cửa vận hành]
```

### 6.2. Một ngày vận hành

```mermaid
flowchart TD
    A[06:30 Kiểm kho & duyệt đơn nhập] --> B[07:00 Họp giao ca]
    B --> C[08:00-21:00 Vận hành]
    C --> D{Khách đến theo Poisson}
    D --> E[Hàng đợi 3D: Order/Pay/Prep/Pickup]
    E --> F{Chờ vượt ngưỡng chịu đựng?}
    F -- Có --> G[Balk: khách bỏ về]
    F -- Không --> H[Hoàn tất đơn: PosTransaction]
    H --> I[Trừ kho FIFO + ghi CM]
    C --> J[Biến cố AI Director có thể xảy ra]
    J --> K[Người chơi ra quyết định]
    I --> L[21:00 Đóng ca: đối soát két]
    L --> M[23:00 Đóng sổ ngày: Daily POS report]
    M --> N[What-If Simulator nếu cần]
```

### 6.3. Đơn hàng qua App & công nợ

```mermaid
sequenceDiagram
    participant KH as Khách (App)
    participant APP as App giao hàng
    participant SIM as Simulation Core
    participant AR as ReceivableSystem
    KH->>APP: Đặt đơn
    APP->>SIM: OrderIntent (giá gốc, SKU, voucher)
    SIM->>SIM: Kiểm tra tồn kho, khóa giá hiệu lực
    SIM->>SIM: Tính CM = giá thu - (giá vốn+bao bì+hoa hồng App)
    SIM->>AR: Tạo AR_app (DSO=12 ngày)
    SIM->>SIM: Ghi PosTransaction + JournalEntry
    Note over AR: Chờ đến ngày đối soát
    AR->>SIM: Ngày đối soát đến hạn
    SIM->>SIM: Thu tiền AR_app, AR về 0
```

### 6.4. Nhập hàng nội địa

```mermaid
flowchart TD
    A[Tồn kho dưới reorder point] --> B[ProcurementSystem sinh PurchaseOrder]
    B --> C{Người chơi duyệt thủ công\nhoặc tự động theo chính sách?}
    C --> D[Gửi đơn tới NCC]
    D --> E[NCC giao hàng theo lead time]
    E --> F[Nhận hàng: tạo lô FIFO mới]
    F --> G[Tạo Payable theo DPO hợp đồng]
    G --> H{Đến ngày DPO?}
    H -- Chưa --> H
    H -- Rồi --> I[Thanh toán tự động nếu đủ tiền]
    I --> J{Đủ tiền mặt?}
    J -- Không --> K[Kích hoạt BR-004 Ân hạn 7 ngày]
    J -- Có --> L[Payable về 0, ghi JournalEntry]
```

### 6.5. Đóng sổ cuối tháng

```mermaid
flowchart TD
    A[Tick cuối cùng của tháng game] --> B[Khấu hao TSCĐ theo kỳ]
    B --> C[Tích lũy lãi vay đến ngày]
    C --> D[Đánh giá lại khoản mục tiền tệ ngoại tệ<br/>Lỗ/Lãi tỷ giá chưa thực hiện]
    D --> E[Tính thuế GTGT & TNDN kỳ]
    E --> F[KpiEngine tính 9 nhóm công thức]
    F --> G[ReportingSystem dựng Monthly P&L]
    G --> H{ROIC < WACC 2 quý liên tiếp?}
    H -- Có --> I[Đề xuất Pivot/Thanh lý/Giữ nguyên]
    H -- Không --> J[Cho phép đề xuất chia cổ tức nếu có cổ đông]
    J --> K[PostMortemEngine nếu có biến cố lớn trong kỳ]
```

### 6.6. Chuỗi mất thanh khoản → thanh lý

```mermaid
stateDiagram-v2
    [*] --> Healthy
    Healthy --> Illiquidity: Cash=0 & khoản đến hạn
    Illiquidity --> Healthy: Xoay được vốn trong 7 ngày
    Illiquidity --> Default: Hết 7 ngày ân hạn
    Default --> Default: Nhân viên đình công, NCC ngừng giao
    Default --> Liquidation: Vượt ngưỡng ngày Default
    Liquidation --> [*]: Tài sản lên LeaseAuction/MarketListing\nCreditScore giảm mạnh
```

### 6.7. Đàm phán & ký hợp đồng góp vốn (có due diligence)

```mermaid
sequenceDiagram
    participant Founder as Người chơi A (ARC-01)
    participant Invest as Người chơi B (ARC-02)
    participant DD as AuditedDisclosure
    participant CE as ContractEngine

    Founder->>CE: Đăng bản gọi vốn (PublicAuditedReportRM)
    Invest->>DD: Mở checklist thẩm định 7 khối
    DD-->>Invest: Dữ liệu đã kiểm toán + mức tin cậy
    Invest->>CE: ProposeContract (góp 500tr lấy 30%)
    CE-->>Founder: Bản dự thảo + cảnh báo điều khoản rủi ro (nếu có)
    Founder->>CE: Đề xuất sửa đổi (vòng 2)
    CE-->>Invest: Diff bản sửa đổi
    Invest->>CE: Đồng ý, SignContract
    Founder->>CE: SignContract
    CE->>CE: Chuyển tiền + cổ phần nguyên tử
    CE-->>Founder: CapTable cập nhật
    CE-->>Invest: Quyền xem báo cáo theo hợp đồng kích hoạt
```

### 6.8. Hợp đồng cung ứng B2B giữa 2 người chơi

```mermaid
flowchart TD
    A[ARC-04 niêm yết năng lực cung ứng] --> B[ARC-01 đề xuất hợp đồng cung ứng]
    B --> C[ContractEngine: điều khoản giá, DPO,\nbao tiêu, phạt vi phạm]
    C --> D{Hai bên đồng thuận?}
    D -- Không --> B
    D -- Có --> E[Ký hợp đồng]
    E --> F[Vận hành: giao hàng định kỳ theo cam kết bao tiêu]
    F --> G{Giao thiếu/trễ cam kết?}
    G -- Có --> H[Cưỡng chế: trừ escrow/penalty,\ngiảm Trust Score ARC-04]
    G -- Không --> I[Thanh toán theo DPO, tích lũy Trust Score]
```

### 6.9. Mất mặt bằng do đối thủ trả giá cao khi hết hạn

```mermaid
flowchart TD
    A[Hợp đồng thuê còn 30 ngày game] --> B{Có điều khoản ưu tiên gia hạn?}
    B -- Có --> C[Thông báo quyền ưu tiên cho người thuê hiện tại]
    B -- Không --> D[Mở đấu giá công khai ngay]
    C --> E{Người thuê phản hồi trong hạn?}
    E -- Có, khớp giá --> F[Người thuê giữ mặt bằng]
    E -- Không/Từ chối --> D
    D --> G[Đối thủ trả giá cao hơn 30%+]
    G --> H[Đấu giá kết thúc: đối thủ thắng]
    H --> I[Người thuê cũ nhận thông báo di dời trước X ngày]
    I --> J[Mất tệp khách quen đã xây dựng tại vị trí đó]
```

### 6.10. Nhập khẩu có quy đổi tỷ giá

```mermaid
flowchart TD
    A[Đặt hàng quốc tế: 2.000.000 JPY] --> B[Khóa tỷ giá ngày đặt FX1 cho ước tính]
    B --> C[Vận chuyển 21-45 ngày]
    C --> D[Nhận hàng: ghi tồn kho theo FX ngày nhận FX2]
    D --> E[Tạo Payable ngoại tệ 2.000.000 JPY]
    E --> F[Cuối kỳ kế toán trước ngày trả: đánh giá lại theo FX cuối kỳ FX3]
    F --> G[Ghi Lỗ/Lãi tỷ giá chưa thực hiện]
    G --> H[Ngày thanh toán thật: FX4]
    H --> I[Ghi Lỗ/Lãi tỷ giá đã thực hiện = Payable đã đánh giá lại - Tiền chi thật]
    I --> J[Landed Cost cuối cùng = FOB×FX2 + vận chuyển + bảo hiểm + thuế NK + phí HQ + phí NH + hao hụt]
```

---

## 7. DATA DICTIONARY

### 7.1. Quy ước

Mọi trường tiền tệ dùng kiểu `Money{minorUnits:int64, currency:CurrencyCode}` (DEC-022), không dùng `float`. Mọi khóa chính là `Guid`/`ulong` tùy chọn của Tech Lead; BA chỉ quy định ngữ nghĩa nghiệp vụ, không ép kiểu vật lý.

### 7.2. Thực thể gốc (kịch bản gốc & MVP vận hành đơn)

| Thực thể | Thuộc tính chính | Ghi chú nghiệp vụ |
| :--- | :--- | :--- |
| `Player` | id, displayName, locale(`LocaleCode`), accountCreatedAt, trustScore, creditScore | 1 Player có thể sở hữu nhiều `Company` |
| `Company` | id, ownerId, name(UGC), countryOfBusiness, functionalCurrency, foundedAtTick | `functionalCurrency` cố định sau khi có giao dịch đầu tiên (US-053). **Từ v1.5 (DEC-080, Brief #07):** khi `businessModelId=F&B`, `Company` có thêm trường `fnbFormat`(FK `FnbFormat`, §7.5) gán 1 lần tại US-094, bất biến (tương tự BR-042/043); trường này `null`/không áp dụng cho 4 `BusinessModel` khác |
| `Store` | id, companyId, address, layoutId, openedAtTick | 1 Company chỉ có 1 Store trong 180 ngày đầu (BR-006). **Từ v1.5 (DEC-084/086, Brief #07):** `Store` có thêm `enabledDeliveryPlatformIds[]`(FK `DeliveryPlatformProfile`, §7.5, US-095) và `shippingFeePolicy`(enum ShopPaysFull/CustomerPaysFull/Split{shopSharePct}, US-096) — cả hai là biến vận hành, đổi được bất kỳ lúc nào, không bất biến như `fnbFormat` |
| `Lease` | id, storeId, landlordId(Player hoặc NPC), rent(Money), depositMonths, fitOutDays, startTick, endTick, renewalPriority:bool | Có thể chuyển sang sở hữu (US-042) |
| `Employee` | id, storeId, type(FT/PT), skill, loyalty, hiredAtTick, sopLevel | `sopLevel` ảnh hưởng US-044 |
| `Shift` | id, employeeId, startTick, endTick, role | |
| `Supplier` | id, type(NPC/Player), qualityTier, defaultDpoDays, spoilageRate | |
| `PurchaseOrder` | id, supplierId, lines, orderedAtTick, moq, leadTimeDays | |
| `Ingredient` | sku, unit, shelfLifeDays, currentLotId(FIFO queue) | **Từ v1.4 (DEC-071, Brief #06): KHÔNG bị xóa** — trở thành specialization/view của `CostComponent` (§7.4) khi `BusinessModel=F&B`. Toàn bộ 83 user story F&B tham chiếu `Ingredient` giữ nguyên nguyên vẹn, không đổi tên trường |
| `MenuItem` | sku, price(Money), channelAvailability, recipeId | **Từ v1.4 (DEC-071): KHÔNG bị xóa** — trở thành specialization/view của `Offering` (§7.4) khi `BusinessModel=F&B`. US-007 và mọi US dùng `MenuItem` giữ nguyên |
| `Recipe` | id, menuItemSku, bomLines(ingredientSku,qty) | **Từ v1.4 (DEC-071): KHÔNG bị xóa** — là đặc trưng riêng CHỈ của F&B (có chế biến); không có thực thể tổng quát tương ứng vì Retail/E-commerce không có công thức (US-086 AC1), Dịch vụ/SaaS cũng không |
| `Order` | id, storeId, channel(dine-in/takeaway/app/direct), lines, placedAtTick | **Từ v1.5 (DEC-083, Brief #07):** trường `channel` nay được định kiểu chính thức bằng enum `OrderChannel` (§7.5) — `dine-in→DineIn`, `takeaway→Takeaway`, `app`/`direct→Delivery` (mọi đơn qua nền tảng giao hàng mock hoặc đặt trực tiếp để giao đều quy về `Delivery`); không còn là chuỗi tự do. Đơn `channel=Delivery` còn mang thêm `platformProfileId` (FK `DeliveryPlatformProfile`, §7.5, null nếu Store tự giao không qua nền tảng). **Từ v1.10 (DEC-103/105, Brief #09):** `Order` có thêm trường tùy chọn `sourceCustomerAgentId`(FK `CustomerAgent`, §7.6) — có giá trị khi đơn sinh từ mô phỏng khách; `null` ở bản demo gõ số đơn/ngày (`CapitalPulse.Demo`). Không đổi các trường cũ |
| `OrderLine` | orderId, menuItemSku, qty, unitPrice(Money) | |
| `Payment` | id, orderId, method, amount(Money), variance | |
| `Receivable` | id, companyId, counterparty(App/B2B), amount(Money), dueAtTick(DSO) | |
| `Payable` | id, companyId, supplierId, amount(Money), dueAtTick(DPO) | |
| `Loan` | id, companyId, principal(Money), rateBp, amortSchedule | |
| `Equipment` | id, storeId, type, tier, purchaseCost(Money), depreciationMonths | |
| `Ledger` | companyId, accounts[] | Chart of Accounts, xem `04_technical_architecture_spec.md` §6.1 |
| `JournalEntry` | id, tick, debitLines[], creditLines[], sourceIntent | Bất biến (BR-009) |
| `KpiSnapshot` | companyId, periodType, periodStart, cm, bep, ccc, fcf, roic, wacc,... | time-series |
| `Event` | id, type, tick, affectedCompanyIds, params | sinh từ `EventDirector` |
| `Decision` | id, eventId, playerId, choiceCode, decidedAtTick | input cho PostMortem |

### 7.3. Thực thể mới (Brief #01, #02, #03)

| Thực thể | Thuộc tính chính | Ghi chú nghiệp vụ |
| :--- | :--- | :--- |
| `Contract` | id, type(Lease/Supply/Labor/SecuredLoan/Equity/Franchise/PerformanceMarketing), parties[], state(Draft/Negotiating/Signed/Active/Breached/Terminated/Expired/Completed), clauses[], createdAtTick | Trung tâm toàn bộ tương tác (US-026..032) |
| `ContractClause` | id, contractId, type, params(JSON), riskFlag:bool | `riskFlag` dùng để highlight ở US-028 |
| `Escrow` | id, contractId, balance(Money), currency | Bị khóa cho đến khi điều kiện giải phóng xảy ra |
| `CapTable` | id, companyId, entries[](holderId, sharePct) | Tổng `sharePct` luôn = 100% |
| `ShareTransaction` | id, capTableId, fromHolderId, toHolderId, sharePct, priceAmount(Money), fxRateApplied | |
| `Dividend` | id, companyId, periodId, totalAmount(Money), perShareAmount | |
| `PeerLoan` | id, lenderId, borrowerId, principal(Money), rateBp, collateralId | |
| `Collateral` | id, peerLoanId, assetRef(EquipmentId/LeaseId), appraisedValue(Money), lockedUntilTick | |
| `LeaseAuction` | id, leaseId hoặc assetRef, startPrice(Money), currentBid(Money), endsAtTick, incumbentPriorityRight:bool | |
| `JobOffer` | id, fromCompanyId, targetEmployeeId, offeredWage(Money), expiresAtTick | US-044 |
| `SupplyAgreement` | id, buyerCompanyId, sellerCompanyId, priceFormula, dpoDays, bundlingClause, penaltyClause | US-006, US-030 |
| `FranchiseAgreement` | id, franchisorId, franchiseeId, upfrontFee(Money), revenueSharePct, sopRequirements, **`FranchiseType`(FeeOnly/Equity/OneTimeBuyout)** *(mới v1.1, DEC-049)*, **`BrandFeeAmount`(Money)** *(phí thương hiệu — định kỳ cho FeeOnly, một lần cho OneTimeBuyout)*, **`SetupFeeAmount`(Money)** *(phí setup ban đầu, FeeOnly)*, **`EquityPercent`** *(chỉ dùng khi `FranchiseType=Equity`, liên kết `ShareTransaction`/`CapTable`)*, **`RoyaltyRate`** *(phí thuê thương hiệu định kỳ độc lập, chỉ dùng khi `FranchiseType=OneTimeBuyout` và có thỏa thuận riêng)* | US-046, US-072..080 (Epic E-34). Chỉ `FranchiseType=Equity` sinh `ShareTransaction` và chịu BR-006/BR-028 (khóa 180 ngày); `FeeOnly`/`OneTimeBuyout` không sinh `ShareTransaction`, không chịu khóa 180 ngày |
| `ReputationScore` | playerId hoặc companyId, score, history[] | Hiển thị công khai (US-047) |
| `CreditScore` | playerId hoặc companyId, score(300-850), history[] | |
| `PlayerReview` | id, reviewerId, targetStoreId, rating, weight(5× nếu Player thật), linkedOrderId | US-048, chặn review không gắn giao dịch |
| `Dispute` | id, contractId, raisedBy, status, resolution | US-030 |
| `MarketListing` | id, type(Lease/Asset), ownerId, askPrice(Money), status | |
| `AuditedStatement` | id, companyId, periodId, snapshotRef, publishedAtTick | Nguồn cho `PublicAuditedReportRM` |
| `Shard` | id, districtName, maxConcurrentPlayers, timeZoneProfile | DEC-011 |
| `Session` | id, playerId, shardId, connectedAtTick, lastHeartbeatTick | M-36 |
| `Currency` | isoCode, decimalDigits, minorUnitName | 6 giá trị cố định MVP (Brief #02 §2) |
| `FxRate` | pair(baseIso/quoteIso qua USD), tick, rate(fixed-point), seed | BR-022: luôn qua USD |
| `FxPosition` | companyId, currency, amount(Money), linkedObligationRef | BR-020 |
| `ForwardContract` | id, companyId, currency, notional(Money), lockedRate, maturityTick, linkedObligationRef | US-061, US-062 |
| `ImportOrder` | id, buyerCompanyId, supplierId(nước ngoài), fobAmount(Money), incotermSimplified, leadTimeDays, moq | US-057 |
| `CustomsDeclaration` | importOrderId, dutyAmount(Money), vatAmount(Money, không vào giá vốn), clearanceStatus | US-058 |
| `Country` | isoCode, defaultCurrency, taxRegimeRef, laborCostBaseline, commissionAppBaseline | Brief #02 §5. **Từ v1.3 (DEC-061/DEC-062, Brief #05): giữ lại chỉ như node gốc (tầng 1) của `Region`**, không còn dùng độc lập để neo mật độ dân cư/chi phí sinh hoạt — các số đó nay thuộc node tỉnh/thành và quận/huyện của `Region` |
| `Region` *(mới v1.3, DEC-061, Brief #05 Mục 4/7)* | id, level(Country/Province/District — 3 tầng), parentRegionId(null ở tầng Country), name(tên thật, có thể có nhiều tên gọi lịch sử nếu sáp nhập hành chính), administrativeBoundaryVersion(**"post-2025-merger"** theo DEC-066, đã chốt), countryIso(FK `Country`), population{value, source(Official/Reference), asOfDate}, populationDensityPerKm2{value, source, asOfDate}, costOfLivingIndex{value, source, asOfDate}, gdpOrIncomePerCapita{value, currency, source, asOfDate}, `economicZoneWeights[]`(xem BR-041), geoReferencePoint(lat/long xấp xỉ, không cần độ chính xác GIS tuyệt đối) | Thay/mở rộng `Country` đơn tầng; mỗi số liệu (population, density, cost-of-living, GDP) đều có cặp `{source, asOfDate}` bắt buộc để phân biệt dữ liệu chính thức (Official — GSO/NBS) và tham khảo chưa kiểm chứng (Reference), theo DEC-064; UI/US-001 chỉ được đọc tên quận/huyện và mật độ từ node `Region` cấp District, không hard-code chuỗi địa danh |
| `TaxRegime` | countryIso, vatRateBp, citRateBp, licenseFee(Money) | |
| `LocaleCode` | playerId, value(vi-VN/en-US), source(OS-detected/manual) | DEC-030, thuộc tính account, không phải company |

### 7.4. Thực thể mới (Brief #06, DEC-071 — đa mô hình kinh doanh)

> Tổng quát hóa lõi dữ liệu theo DEC-071: 3 thực thể dưới đây **tổng quát hóa** `MenuItem`/`Ingredient`/"bàn ăn" của F&B để dùng chung cho 5 `BusinessModel`, không thay thế — `MenuItem`/`Recipe`/`Ingredient` giữ nguyên ở §7.2 làm specialization cho F&B (xem ghi chú tại từng dòng §7.2).

| Thực thể | Thuộc tính chính | Ghi chú nghiệp vụ |
| :--- | :--- | :--- |
| `BusinessModel` | id, type(F&B/Retail/PersonalService/Ecommerce/SaaS — enum), economicProfile(Margin/Capacity/Burn — enum, Brief #06 Mục 4), displayOrder, unlockMilestone(ví dụ "M7" cho Retail, null cho F&B vì đã Must M0) | Gán 1 lần vào `Company.businessModelId` tại US-084, bất biến (BR-042). `economicProfile` quyết định bộ công thức/KPI/HUD áp dụng (Margin-based: F&B/Retail/Ecommerce; Capacity-based: PersonalService; Burn-based: SaaS) |
| `Offering` | id, businessModelId, name(UGC), price(Money), kind(Product/Service/Subscription — enum), channelAvailability | Tổng quát hóa `MenuItem`. Với F&B: 1 `Offering{kind=Product}` ≈ 1 `MenuItem` có `recipeId` riêng (không nằm trong `Offering`, chỉ áp dụng khi cần chế biến). Với Retail: `Offering{kind=Product}` = 1 SKU, không có recipe (US-086). Với PersonalService: `kind=Service`, giá tính theo giờ/suất. Với SaaS: `kind=Subscription`, giá là `price`/kỳ |
| `CostComponent` | id, offeringId, kind(Material/Labor/CloudInfra — enum), costPerUnit(Money), unit | Tổng quát hóa `Ingredient`. F&B: `kind=Material` ≈ dòng `Recipe.bomLines` quy đổi chi phí. Retail: `kind=Material` = giá nhập SKU (US-086 AC1), không có hao hụt hết hạn mà dùng `ShrinkageLoss` riêng (US-089). PersonalService: `kind=Labor` = hoa hồng/vật tư tiêu hao nhỏ trên mỗi giờ dịch vụ. SaaS: `kind=CloudInfra` = chi phí hạ tầng/cloud biến đổi theo subscriber |
| `CapacityUnit` | id, businessModelId, kind(Table/Chair/Unlimited — enum), hoursAvailablePerDay | Tổng quát hóa bàn ăn (F&B)/ghế dịch vụ (PersonalService). F&B: `kind=Table`, giới hạn số khách đồng thời (không chặn doanh thu cứng vì có thể tăng tốc phục vụ — khác PersonalService). PersonalService: `kind=Chair`, nhân với `hoursAvailablePerDay` ra Công suất khả dụng (Brief #06 Mục 4.2). Retail/Ecommerce/SaaS: `kind=Unlimited` (không giới hạn vật lý doanh thu theo công thức này) |

### 7.5. Thực thể mới (Brief #07, DEC-080..087 — đa dạng F&B & kênh phục vụ)

> Cả 3 thực thể dưới đây nằm **bên trong** phạm vi `BusinessModel=F&B` (DEC-087: không ảnh hưởng `BusinessModel` khác, không đổi số nền Kịch bản 1-4 gốc). `FnbFormat` là thuộc tính của `Company` (Trục A, bất biến); `OrderChannel` là thuộc tính của `Order` (Trục B, biến đổi tự do); `DeliveryPlatformProfile` là danh mục nền tảng mock dùng chung toàn server.

| Thực thể | Thuộc tính chính | Ghi chú nghiệp vụ |
| :--- | :--- | :--- |
| `FnbFormat` | id, type(HotPot/Beverage/StreetSnack/RiceMeal/OfficePho/Freeform — enum), footprintSensitivity(Low/Medium/High), minAreaPerSeatSqm, avgTableOccupancyMinutes, avgTicketRange(Money,Money), peakConcentration(enum/định lượng), `deliverySuitability`(Low/Medium/High) | Gán 1 lần vào `Company.fnbFormat` tại US-094, bất biến (tương tự `BusinessModel`/DEC-023). `Freeform` = baseline gốc của `kich_ban_game.md`, không có ràng buộc bổ sung (DEC-087). Mọi tham số số (`minAreaPerSeatSqm`,...) do Chuyên gia Kinh tế chốt số thật hoặc đánh dấu `[GIA DINH]`; BA chỉ khóa cấu trúc + enum 6 giá trị (DEC-080/081) |
| `OrderChannel` | id *(enum, không có bảng riêng — giá trị: DineIn/Takeaway/Delivery)* | Thuộc tính của từng `Order` (thay cho chuỗi tự do `channel` cũ ở §7.2, DEC-083). Tỷ lệ 3 kênh là biến vận hành người chơi điều chỉnh liên tục (bật/tắt `DeliveryPlatformProfile` ở US-095), không khóa lúc thành lập — khác hẳn `FnbFormat` |
| `DeliveryPlatformProfile` | id, displayName(UGC/mock — tên hư cấu, không dùng thương hiệu thật ngoài game, DEC-086), commissionRateBp, slaDeliveryMinutes, isMockOnly:true | Danh mục dùng chung toàn server (giống `Supplier` ở cấp catalog); mỗi `Store` bật/tắt độc lập qua `Store.enabledDeliveryPlatformIds[]` (§7.2). Đơn `Order{channel=Delivery}` tham chiếu `platformProfileId` để tính đúng `commissionRateBp` cho CM đơn đó (liên kết US-097) |

### 7.6. Thực thể mới (Brief #09, DEC-103..109 — Phố sống động)

> **Nguyên tắc liên kết:** (1) `Street → Region` cấp District (Brief #05, DEC-061, BR-041/BR-057) — không tạo hệ địa lý song song; (2) hành trình khách gắn `Order`/`OrderChannel` thật (§7.2/§7.5) qua `orderId`; (3) hệ quả tiền chỉ đi qua `JournalEntry`/`LedgerEvent` của đúng Company (BR-046/BR-050): **không thực thể nào dưới đây có sổ hay trường tiền riêng** (trường `Money` chỉ để *tham chiếu/hiển thị* giá niêm yết hoặc mang bản sao giá trị đã có ở Ledger), nên không phá DEC-092; (4) `Incident` tái dùng `Event`/`Decision` §7.2, không tạo bảng quyết định song song.

| Thực thể | Thuộc tính chính | Ghi chú nghiệp vụ |
| :--- | :--- | :--- |
| `Street` | id, shardId(FK `Shard`), regionId(FK `Region` level=District), name(tên đường thật, đọc từ dữ liệu, không hard-code), lengthMeters, lotIds[], pedestrianFlowId, seed(deterministic, D-06), maxRenderedAgents, maxSimulatedAgents *(BR-051)* | Đơn vị cảnh (DEC-107). 1 `Street` thuộc đúng 1 `Region`(District) và 1 `Shard`. MVP: 1 phố (DEC-109). Không có trường tiền |
| `Lot` | id, streetId, orderIndex, frontageMeters, areaSqm, lotKind(PlayerStore/NpcStore/Vacant), leaseId(FK `Lease`, null nếu Vacant/NPC không thuê qua Lease), storefrontId(null nếu Vacant) | Lô mặt bằng trên phố. Liên kết sàn mặt bằng E-21 ở dạng chỉ đọc tại MVP. Giá thuê vẫn nằm ở `Lease.rent` (không nhân đôi) |
| `Storefront` | id, lotId, storeId(FK `Store`, null nếu quán NPC mô phỏng), npcProfileId(null nếu quán người chơi), ownerKind(Player/NPC), displayName(UGC/NPC), fnbFormat(sao chép đọc từ `Company.fnbFormat`/NPC), openState(Open/Closed/Renovating), publicPriceBoard[](menuItemSku, price Money — **chỉ giá niêm yết công khai**), publicRating, visibleQueueLength(đọc từ `KitchenQueue`/hàng đợi, chỉ số công khai) | Mặt tiền = *view công khai* của `Store`. Dữ liệu nội bộ (doanh thu, tồn kho, CM) nằm ở `Company`/`Ledger`, **không** ở `Storefront` (BR-050). Quán NPC dùng cùng cơ chế để có đối thủ khi shard ít người (DEC-010 tinh thần) |
| `PedestrianFlow` | id, streetId, baseDensitySource(FK `Region` cùng `source`/`asOfDate`), hourlyProfile[24] *(`h(hour)` ppm theo 2.3, Σ = 10⁶; hồ sơ định dạng `FitMilli[24]` theo Economist 18.8.7)*, personaMix[](personaType, weightPct — từ `economicZoneWeights` BR-041, `Σ=100%`), weatherModifierRef, maxSpawnPerTick | Nguồn nhu cầu (DemandSystem M-08). Không lưu dòng tiền; chỉ cấu hình sinh khách |
| `CustomerAgent` | id, streetId, spawnedAtTick, despawnedAtTick(null nếu còn), mode(Pedestrian/Rider/RemoteOrder/Batch), batchCount(≥1; >1 chỉ khi `mode=Batch`, BR-051), personaType(4 kiểu kịch bản gốc §2.1), budget(Money — ngưỡng giá chấp nhận, **tham số mô phỏng, không phải tiền thật**), patienceTicks(`θ_balk`/`L_tol`, Economist), paymentMethodPref(Cash/QR/Card), state(enum FSM, M-09), currentStorefrontId, orderId(FK `Order`, null cho đến `OrderPlaced`), outcome(null/Completed/PassedBy/BalkedAtDoor/BalkedInQueue/AbandonedWaiting/PaymentFailedExit), rngStreamId | Thực thể mô phỏng hạng nhất (DEC-103). Khách `RemoteOrder` (Delivery) không có thân thể trên phố, chỉ có `ShipperArrived/PickedUp`. `outcome` đúng 1 giá trị kết thúc (BR-056). Không lưu thông tin cá nhân thật |
| `CustomerJourneyEvent` | id, streetId, **seq**(tăng đơn điệu theo `Street`, BR-052), tick, customerAgentId, type(enum: `Spawned`, `StoreDecision{Enter/PassBy}`, `JoinedQueue`, `BalkedAtDoor`, `BalkedInQueue`, `OrderPlaced`, `PrepStarted`, `PrepCompleted`, `Served`, `PaymentStarted`, `PaymentCompleted`, `PaymentFailedExit`, `AbandonedWaiting`, `LeftStore`, `PassedBy`, `ShipperArrived`, `ShipperPickedUp`, `Despawned`), storefrontId(null nếu chưa chọn quán), orderId(null trước `OrderPlaced`), reasonCode(enum: PriceTooHigh/QueueTooLong/OutOfStock/WaitedTooLong/NotInterested/CompetitorPreferred/StoreClosed/PaymentUnavailable/...), count(≥1, cho `Batch`), payload(JSON có `schemaVersion`: ví dụ `method`, `amount` Money, `observedValue`/`threshold` cho lý do bỏ về), journalEntryRef(null hoặc `JournalEntry.id` khi sự kiện sinh bút toán) | Nhật ký **bất biến, chỉ ghi thêm** (append-only), nguồn của stream, replay (BR-054) và đối chiếu (BR-048). Di chuyển trên phố KHÔNG phát sự kiện mỗi tick — chỉ sự kiện đổi trạng thái/điểm mốc; client nội suy giữa các tick (DEC-108). Payload chứa số nội bộ phải được lọc theo quyền trước khi gửi (BR-050) |
| `IncidentType` | code(`INC-01..09`), legacyCodes[], nameKey(i18n), triggerConditionRef(tham chiếu điều kiện cấu hình, tham số Economist), cooldownTicks, responseWindowTicks *(BR-053)*, severityRange, responseOptions[](choiceCode, labelKey, forecastRange, effectRef), defaultResponseCode, consequenceKinds[](Journal/CmLoss/Reputation — ≥ 1, BR-049), loIds[](Giảng viên duyệt), enabled:bool, unlockTier (U0..U5) | Danh mục cấu hình (không phải dữ liệu ván chơi). `enabled=false` nếu thiếu `consequenceKinds` hoặc `loIds` (BR-049). Danh mục khung: Mục 4.27.3 |
| `Incident` | id, eventId(FK `Event` §7.2), incidentTypeCode, streetId, storefrontId, companyId(chủ quán chịu hệ quả), startedAtTick, resolvedAtTick, severity, state(Pending/Active/AwaitingResponse/Resolved/AutoResolved), decisionId(FK `Decision` §7.2, `source ∈ {Player, Auto}`), triggerSnapshot(giá trị đo được lúc kích hoạt — để giải thích "vì sao"), journalEntryIds[], cmLossMinor(Money), totalCostMinor(Money) | `Incident` = chuyên biệt hóa của `Event`; `Decision` tái dùng. `journalEntryIds[]`/`cmLossMinor` là **bản sao tham chiếu** từ Ledger/KPI để truy vết, không phải nguồn số. Mỗi `JournalEntry.sourceIntent` do sự cố mang `incidentId` (BR-049); chỉ post vào Ledger của `companyId` (BR-050) |

---

## 8. SCREEN INVENTORY & WIREFRAME ASCII

### 8.1. Danh mục màn hình (tóm tắt)

| Màn hình | Epic liên quan | Ưu tiên |
| :--- | :--- | :--- |
| Tablet HUD Dashboard | E-11 | Must |
| Màn Định giá Menu | E-05 | Must |
| Màn Báo cáo Dòng tiền (Quarterly CF) | E-11 | Must |
| Màn Post-Mortem | E-13 | Must |
| Màn Soạn/Đọc Hợp đồng | E-18 | Must |
| Màn Ví đa tiền tệ/Đổi tiền | E-29 | Must |
| (Danh sách đầy đủ 30+ màn khác do Designer 3D sở hữu ở Phase 2 — BA chỉ đưa 6 màn quan trọng nhất kèm yêu cầu UX) | | |

### 8.2. Tablet HUD Dashboard

```
+--------------------------------------------------------------+
| [Logo] CAPITAL PULSE 3D         Ngay 42 | 14:32 | Mua: Nang  |
|----------------------------------------------------------------|
| Cash on Hand: 128.400.000d   Net Profit: +22.000.000d (thang) |
| Economic Profit: -8.000.000d  [button: Giai phau Dong tien]  |
|----------------------------------------------------------------|
| [Tab: Bao cao] [Tab: Nhan su] [Tab: Hop dong] [Tab: Vi tien]  |
|----------------------------------------------------------------|
|  CANH BAO:                                                    |
|  - Cash Runway: 0,91 thang  (DO)                              |
|  - Hop dong thue mat bang het han sau 12 ngay                 |
|----------------------------------------------------------------|
|  [Camera giam sat quan]   [Cham cong]   [What-If Simulator]   |
+--------------------------------------------------------------+
```
Yêu cầu UX: 3 số sống còn (Cash/Net Profit/Economic Profit) luôn hiển thị góc trên bất kể tab nào đang mở (theo kịch bản gốc §2.2). Số tiền hiển thị theo tiền tệ chức năng, có thể bấm giữ để xem quy đổi USD (US-055). Khung chữ co giãn được cho locale dài hơn (yêu cầu gửi Designer §14).

### 8.3. Màn Định giá Menu

```
+--------------------------------------------------------------+
| MENU: Ca phe sua da          [Luu]  [Huy]                    |
|----------------------------------------------------------------|
| Gia ban:   [ 35.000 d ]  (buoc 500d)                          |
| Gia von NL:   18.000 d     Bao bi: 1.500 d                    |
| Hoa hong App (neu ban qua App): 25%                           |
|----------------------------------------------------------------|
| CM du kien (tai quan):  +15.500 d   (%CM = 44,3%)             |
| CM du kien (qua App):   -500 d      [CANH BAO DO: CM am]      |
|----------------------------------------------------------------|
| San luong du kien/thang:  3.240 ly   (MNL demand model)        |
| Phan ung khu vuc: "Gia ban cao hon 3% trung binh khu vuc"      |
+--------------------------------------------------------------+
```
Yêu cầu UX: CM hiển thị tách riêng theo từng kênh bán (US-007 AC2); nếu CM âm ở bất kỳ kênh nào, nút Lưu chuyển sang trạng thái 2 bước xác nhận.

### 8.4. Màn Báo cáo Dòng tiền (Quarterly Cash Flow)

```
+--------------------------------------------------------------+
| BAO CAO DONG TIEN - QUY 2 (nam gian)     [VND] [quy doi USD]  |
|----------------------------------------------------------------|
| OCF (Dong tien HDKD):      +145.000.000 d                     |
| CapEx:                      -40.000.000 d                     |
| FCF = OCF - CapEx:         +105.000.000 d                     |
|----------------------------------------------------------------|
| ROIC:  18,2%   vs  WACC: 18,9%   [CANH BAO: ROIC < WACC]       |
| Burn Multiple: 0,71   (tang truong hieu qua)                   |
|----------------------------------------------------------------|
| [De xuat] Pivot kenh giao hang | Giu nguyen | Thanh ly         |
| [button: Mo What-If Simulator de thu truoc]                    |
+--------------------------------------------------------------+
```

### 8.5. Màn Post-Mortem

```
+--------------------------------------------------------------+
| GIAI PHAU HAU KIEM: Chien dich Sieu Sale 50% tren App          |
|----------------------------------------------------------------|
| 1. Boi canh & du lieu dau vao        [xem chi tiet]            |
| 2. Lua chon ban da chon: Phuong an A (Chay theo doanh thu)     |
| 3. Cong thuc tung buoc:                                        |
|    CM_App = 30.000 - (18.000+12.500) = -500 d/ly               |
|    Tong CM thang = 9.000 x (-500) = -4.500.000 d               |
| 3b. [Neu co] Phan tich tac dong tu nguoi choi khac              |
| 4. So sanh voi nhanh khong chon (Phuong an B): +85.000.000 d    |
| 5. Bai hoc rut ra: [tooltip 3 lop]                              |
| 6. [button: Thu lai trong What-If Simulator]                   |
+--------------------------------------------------------------+
```
Yêu cầu UX: mọi số liệu ở bước 3 phải link được tới `JournalEntry` gốc (drill-down); nội dung sinh từ template tham số hóa theo locale (DEC-033), không ghép chuỗi cứng.

### 8.6. Màn Soạn/Đọc Hợp đồng (có cảnh báo điều khoản rủi ro)

```
+--------------------------------------------------------------+
| HOP DONG GOP VON CO PHAN           Trang thai: Dang soan       |
|----------------------------------------------------------------|
| Ben A: Quan Ca Phe Xanh (ban)   Ben B: NhaDauTu_88 (gop von)   |
| So tien gop: 500.000.000 VND    Ty le co phan: 30%             |
| Ky chia co tuc: Hang quy        Quyen xem bao cao: Hang thang  |
|----------------------------------------------------------------|
| [!] CANH BAO DIEU KHOAN RUI RO (highlight do):                 |
|     "Ben A co quyen phat hanh them co phan khong can           |
|      dong y cua Ben B" -> Neu xay ra, ty le 30% cua ban         |
|      co the bi pha loang xuong duoi 20% ma khong duoc bao.      |
|     [Xem dien giai bang so] [Yeu cau sua dieu khoan]           |
|----------------------------------------------------------------|
| [Gui de xuat]   [Luu nhap]   [Huy]                              |
+--------------------------------------------------------------+
```
Yêu cầu UX: điều khoản rủi ro luôn kèm hậu quả bằng số cụ thể cho chính hợp đồng đang xem (không phải ví dụ chung), đúng nguyên tắc Brief #01 §4 và US-028.

### 8.7. Màn Ví đa tiền tệ / Đổi tiền

```
+--------------------------------------------------------------+
| VI DA TIEN TE                                                  |
|----------------------------------------------------------------|
| VND:   128.400.000 d                                           |
| JP¥:   2.000.000 (JP¥)      [≈ $13.300 USD]                    |
|----------------------------------------------------------------|
| DOI TIEN                                                        |
| Tu:  [JP¥ 2.000.000]   Sang: [VND]                              |
| Ty gia hien tai: 1 JP¥ = 169,33 VND  (cap nhat tick 62.400)     |
| Phi doi tien ngan hang: 0,8%                                    |
| So tien nhan duoc: 335.822.280 d  (sau phi)                     |
| [Xac nhan doi tien]                                             |
+--------------------------------------------------------------+
```
Yêu cầu UX: không gộp 2 loại tiền tệ khác nhau thành 1 số trên bất kỳ dòng nào; luôn hiển thị mã ISO kèm ký hiệu khi có nguy cơ nhầm lẫn (JP¥ vs CN¥, BR-023).

---

## 9. DEFINITION OF READY / DONE & QUY TRÌNH BÀN GIAO

### 9.1. Definition of Ready (trước khi BA giao story cho Tech Lead)

1. Story có Acceptance Criteria dạng Given/When/Then, không dùng từ mơ hồ ("hợp lý", "nhanh", "đẹp").
2. Mọi ngưỡng số có nguồn: hoặc đã chốt trong Economic Model Spec, hoặc đánh dấu `[GIA DINH — cần Economic Expert xác nhận trước khi code hardcode giá trị]`.
3. Phụ thuộc (story khác, module khác) đã được liệt kê rõ.
4. Mục tiêu học tập liên quan (LO) đã được đối chiếu với Learning Design Spec — không bắt buộc LO mới do BA tự đặt.
5. Edge case tối thiểu đã nêu: giá trị âm, chia 0, nhân viên nghỉ giữa ca, mất kết nối giữa giao dịch, hai bên hợp đồng ở hai quốc gia/tiền tệ khác nhau.
6. Chuỗi hiển thị dùng translation key, không hard-code tiếng Việt/Anh trong AC mô tả logic nghiệp vụ.
7. *(v1.10.3, `06` §6.5 B-7)* Story thuộc lát cắt đang code (VS1 hiện tại) **không còn nhãn `[CHỜ …]`**: mọi số đã có nguồn hoặc ghi `[GIA DINH: chủ + mặc định]`; mỗi story VS1 có mục "Chuẩn bị nghiệm thu" trong Test Plan khung `docs/phase1/07_test_plan_vs1.md` §6 (DoR theo từng story).

### 9.2. Definition of Done (trước khi Tech Lead bàn giao cho Tester)

1. Build chạy được, unit test đạt tiêu chí "test được" ghi trong `04_technical_architecture_spec.md` §4.2/4.2b cho module liên quan.
2. Mọi AC của story đã có test case tương ứng (1-1 hoặc nhiều-1).
3. Không còn TODO/hardcode ngôn ngữ trong code đường dẫn nghiệp vụ chính.
4. Dữ liệu mẫu (seed) đủ để Tester tái lập mọi AC mà không cần debug console.
5. Rủi ro đã biết (known issues) được ghi rõ trong gói bàn giao.

### 9.3. Quy trình bàn giao Tech Lead → Tester → BA UAT

```mermaid
sequenceDiagram
    participant BA
    participant TL as Tech Lead
    participant QA as Tester
    BA->>TL: Story đạt DoR
    TL->>TL: Code + unit test
    TL->>QA: Gói bàn giao (build, seed data, known issues)
    QA->>QA: Chạy Test Plan theo AC
    QA-->>TL: Bug Critical/Blocker -> trả lại
    QA->>BA: Test Summary Report (đạt exit criteria: 0 Critical/Blocker mở)
    BA->>BA: Đối chiếu từng AC, ra quyết định
    BA->>TL: Pass / Conditional Pass (kèm điều kiện) / Fail (kèm lý do)
```

### 9.4. Mẫu Biên bản nghiệm thu (UAT Acceptance Record)

| Trường | Nội dung |
| :--- | :--- |
| Mã Story | US-xxx |
| Người nghiệm thu | Senior BA |
| Ngày | — |
| Đối chiếu AC1..ACn | Pass/Fail từng dòng, kèm bằng chứng (screenshot/log/test case id) |
| Test Summary Report liên quan | TC-xxx..TC-yyy |
| Kết luận | Pass / Conditional Pass (điều kiện: ...) / Fail (lý do: ...) |
| Hành động tiếp theo | Đóng story / Trả lại Tech Lead / Trả lại Economic Expert nếu sai tham số |
| Ký xác nhận | Senior BA (vai trò chịu trách nhiệm cuối theo RACI §3 `00_dieu_le_doi_ngu.md`) |

---

## 10. TRACEABILITY MATRIX MẪU

| LO | Mechanic (cơ chế game) | User Story | Test Case (mẫu) |
| :--- | :--- | :--- | :--- |
| Nhóm A — Contribution Margin & BEP | Màn định giá menu phản hồi CM tức thì (M-07) | US-007 | TC-007-01: giá dưới giá vốn → cảnh báo đỏ xuất hiện trước khi lưu |
| Nhóm B — Cash Conversion Cycle | Báo cáo tuần hiển thị DIO/DSO/DPO/CCC (M-20/21) | US-013 | TC-013-01: DPO cắt về 0 → CCC tăng đúng công thức |
| Nhóm D — Economic Profit | Báo cáo tháng tách Net Profit vs EP (M-20) | US-014, US-070 | TC-014-02: lãi kế toán dương, EP âm → dòng cảnh báo hiển thị đúng |
| ARC-02 — Due Diligence | Checklist thẩm định 7 khối trước khi góp vốn (M-45) | US-034 | TC-034-01: công ty có window-dressing → cảnh báo gợi ý xuất hiện |
| Hợp đồng & Đàm phán | Cảnh báo điều khoản bẫy trước khi ký (M-37) | US-028 | TC-028-01: hợp đồng chứa điều khoản pha loãng cổ phần → highlight đỏ + diễn giải bằng số |
| Đạo đức kinh doanh | Phản đòn tuân thủ khi bị tố cáo sai (M-39/23) | US-049 | TC-049-01: chỉ số vệ sinh ≥95% + bị tố cáo sai → nhận Chuẩn Vàng, bên tố cáo bị phạt |
| Brief #02 — Rủi ro tỷ giá | Đánh giá lại khoản mục ngoại tệ cuối kỳ (M-06) | US-060 | TC-060-01: Payable JPY cuối kỳ → ghi đúng dòng Lỗ tỷ giá chưa thực hiện, không vào giá vốn |
| Brief #02 — Landed Cost | Công thức Landed Cost đầy đủ (M-14) | US-059 | TC-059-01: tổng landed cost = FOB×FX + 6 thành phần, khớp tay |
| Brief #03 — i18n | Hot-swap ngôn ngữ tức thì (i18n layer) | US-024 | TC-024-01: đổi locale giữa màn đang mở → không cần reload, số liệu không đổi |
| Nhóm F — Kỷ luật ra quyết định | Post-Mortem 6 phần dùng số thật (M-24) | US-017 | TC-017-01: mọi số trong Post-Mortem drill-down về đúng JournalEntry gốc |
| LO-85/LO-91 — Công suất & đòn bẩy phụ thuộc mức tải (Phố sống động, v1.10.6) | Tình huống ngẫu nhiên theo công ty/ngày + ngày cao điểm có tên + `ADD_STAFF` (INC-01) | US-123, US-124, US-102, US-103, US-125 | TC-123-01: 200 công ty liền kề × 30 ngày ⇒ 0 cặp trùng chuỗi Ω (T-S2); TC-123-02: hoán vị thứ tự tạo công ty ⇒ vector không đổi (T-S1); TC-124-01: tập id cố định ⇒ chưa từng A ≤ 4% @21, cả hai ≥ 83% @30 (T-S5); TC-124-02: mọi cửa sổ 23 ngày có ≥ 1 ngày cao điểm (T-S6); TC-125-01: 1x = 4x = tua nhanh ⇒ cùng `EventLogHash` |

> Ma trận đầy đủ (≥1 dòng/US) là phụ lục vận hành liên tục, BA cập nhật song song với backlog thực tế; bảng trên là mẫu đại diện theo yêu cầu đầu bài.

---

## 11. LỘ TRÌNH M0–M6

> **Cập nhật v1.3 (Brief #05, DEC-061..066):** thứ tự địa phương dưới đây thay cho phát biểu cũ "thị trường quốc gia thứ hai = Nhật Bản" — nay là Việt Nam (TP.HCM, Hà Nội) ở M0–M2 và Trung Quốc ở M3, theo đúng Scope Map §2.2-bis.

| Mốc | Nội dung chốt (tổng hợp từ 4 brief) | Epic/Story tiêu biểu |
| :--- | :--- | :--- |
| **M0–M1** | Hạ tầng server-authoritative multiplayer-first (M-33..36); i18n 2 locale có mặt từ UI đầu tiên (DEC-030/032); kiểu `Money` đa tiền tệ + bảng tỷ giá deterministic + ledger lưu 3 lớp tiền tệ ngay từ đầu (DEC-022); Simulation Core 1 người bán, **1 địa phương Việt Nam (TP. Hồ Chí Minh)** với thực thể `Region` 3 tầng đã dựng khung (DEC-061) | US-001..007, US-019, US-023..025, US-053 (khung dữ liệu, chưa cần UI đầy đủ) |
| **M2** | Vận hành 1 quán đầy đủ qua hạ tầng server; báo cáo 4 cấp, Post-Mortem; **mở thêm địa phương Must thứ 2 — Hà Nội** (vẫn trong 1 quốc gia Việt Nam) với số liệu `Region` có nguồn rõ (Official/Reference — DEC-064); báo cáo đã có dòng song song tiền tệ chức năng/USD; **CreditScore bắt đầu tích lũy (chưa mở khóa vay — cần ~90 ngày game)**; **ARC-05 P2P Lending mở cho người chơi sớm (v1.2, đẩy từ M4)** vì G0 không còn vay ngân hàng | US-001 (AC3/AC4 địa danh thật), US-008..018, US-055 (khung hiển thị), US-038..039 (P2P lending, đẩy sớm từ M4) |
| **M3** | Nhu cầu nhiều người bán + Contract Engine cơ bản (2–8 người chơi/khu phố thật — xem BR-041 nhiều nhãn/quận); **mở thị trường quốc gia thứ hai = Trung Quốc (DEC-062, thay Nhật Bản)**, Must-have là **Bắc Kinh** (đã chốt, `01_economic_model_spec.md` v0.6 §15) + nhập khẩu cơ bản + lãi/lỗ tỷ giá đã thực hiện; **mở khóa vay tín chấp G1 cho người chơi đủ điều kiện** | US-026..032 (Contract Engine), US-040..043 (mặt bằng), US-057..059 (nhập khẩu), US-081 (mở khóa G1) |
| **M4–M5** | Thị trường vốn giữa người chơi (góp vốn), hồ sơ uy tín; đánh giá lại cuối kỳ + lỗ tỷ giá chưa thực hiện + hợp đồng kỳ hạn + hợp đồng xuyên biên giới; **mở khóa vay thế chấp G2**; **địa phương Should mở thêm: Đà Nẵng, Hải Phòng (VN) và Trùng Khánh, Hàng Châu, Thâm Quyến (CN)** sau khi Chuyên gia Kinh tế xác minh số liệu (Mục 6 #2/#4 Brief #05); thị trường mặt bằng/lao động mở cho người chơi (ARC-03/04), đấu giá thanh lý; nhượng quyền 3 cơ chế (Could); playtest shard 24 người | US-033..037 (góp vốn & cap table), US-060..062 (tỷ giá & forward), US-047 (Trust/Credit Score), US-082..083 (mở khóa G2), US-044..046, US-050, US-072..080 (Epic E-34) |
| **M6** | Cân bằng kinh tế server toàn diện, chống lạm dụng, NPC Fill hoàn chỉnh, playtest 60 người; **đánh giá mở các địa phương Should/Won't còn lại** (Nha Trang, Cần Thơ, Quảng Ninh, Bắc Ninh, Hưng Yên, Vũng Tàu, Đồng Nai; Vân Nam/Côn Minh và tỉnh CN còn lại — tùy chất lượng dữ liệu đã thẩm định); **đánh giá mở lại các thị trường tạm hoãn JPY/KRW/USD/EUR** (không còn mốc cứng, xem §2.2) | US-064..065 (chống lạm dụng), đánh giá mở thêm địa phương/thị trường |

> **Mốc mới M7–M10 (v1.4, Brief #06, DEC-073/074) — nối sau M6, KHÔNG rút ngắn phạm vi F&B M0-M6 hiện có.** Kiến trúc tổng quát hóa (`BusinessModel`/`Offering`/`CostComponent`/`CapacityUnit`, DEC-071) đã có từ M0 (Epic E-00, US-084); 4 mốc dưới đây chỉ là khi nội dung/tham số từng ngành thực sự chơi được.

| Mốc | Nội dung chốt | Epic/Story tiêu biểu |
| :--- | :--- | :--- |
| **M7** | **Retail/Tiện lợi** (Should) — tái dùng ~70% hạ tầng F&B (POS, kho, nhà cung cấp); chỉ khác danh mục SKU lớn và bỏ công thức chế biến; Economic Profile "Margin-based" dùng chung CM/BEP với F&B, bổ sung DIO theo SKU và shrinkage | Epic E-35, US-085..093 |
| **M8** | **Dịch vụ cá nhân** (Should) — cần hệ thống đặt lịch/booking mới + bộ công thức "Capacity-based" (Công suất khả dụng, Utilization Rate, BEP theo giờ — Brief #06 Mục 4.2); không cần hạ tầng chuỗi cung ứng phức tạp | Epic mới (chưa đánh số — chờ vòng thiết kế riêng M8) |
| **M9** | **E-commerce** (Should/Could) — cần logistics/vận chuyển mới; Economic Profile "Margin-based" + phí vận chuyển/hoàn trả, Conversion Rate làm chỉ số marketing trung tâm; không cần không gian 3D vật lý lớn (kho/fulfillment) | Epic mới (chưa đánh số — chờ vòng thiết kế riêng M9) |
| **M10** | **Tech/SaaS** (Could) — khác biệt nhất, cần bộ công thức "Burn-based" hoàn toàn mới (MRR/ARR/Churn/Burn Rate/Runway/LTV, Brief #06 Mục 4.3) và HUD/Dashboard riêng (không dùng ngưỡng cảnh báo đỏ "Lợi nhuận Kinh tế âm" của F&B); lộ trình gọi vốn Seed/Series A/B riêng, không dùng G0→G1→G2 (Brief #06 Mục 4.4) | Epic mới (chưa đánh số — chờ vòng thiết kế riêng M10) |

> **Lát cắt dọc "Phố sống động" VS1..VS5 (v1.10, Brief #09, DEC-109) — chạy SONG SONG với M0–M6, không thay mốc nào.** Mỗi lát cắt là 1 sản phẩm **chạy được trên web và chủ dự án xem được**, đi qua đủ các tầng (Sim → Ledger → event stream → cảnh 3D → HUD) thay vì xây từng tầng riêng. Điều kiện nền: Gateway/Web đã có (v1.9); VS1 chỉ cần `CustomerAgentSystem` (M-09), `DemandSystem` (M-08), `QueueServiceSystem` (M-10) mức tối thiểu, và `KitchenCapacityCalculator` đã có làm oracle (DEC-105). Số khách/camera/sự cố là **đề xuất của BA**, Tech Lead phản biện ngân sách ở §20 `04_technical_architecture_spec.md`.

| Lát cắt | Phạm vi (đo được) | Story | Tiêu chí "chủ dự án nhìn thấy" (demo ~2 phút) | Sau lát cắt này người chơi học được gì | Ghi chú/phụ thuộc |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **VS1 — Vertical slice nhỏ nhất** *(+ v1.10.1: US-113 đồng hồ/buổi, US-114 4 buổi + chuyển mượt, US-117, US-115 mức hồ sơ cố định; VS2 thêm US-116; VS3 thêm bảng `FnbFormat` × buổi)* | **1 phố tối giản, 1 quán `FnbFormat=Beverage` (v1.10.2, DEC-147), ~10–15 khách đồng thời (trần Sim 128/96, trần vẽ 30 — BR-051), 1 sự cố (INC-01 Hàng dài & khách bỏ về — phái sinh tự nhiên ở **giờ cao điểm thật của hồ sơ `Beverage`** (Chiều 14:00–17:59 là đỉnh ngày, Sáng 07–09h đỉnh phụ — Economist 18.7; *không phải* "đỉnh trưa") khi quầy chỉ có 1 nhân viên; đúng bậc U1 của Giảng viên; INC-04 chỉ là bộ phun lỗi cho test), 1 mức camera cố định** (nhìn thấy vỉa hè + cửa + hàng đợi + quầy), hồ sơ giờ `Beverage` của Economist (cố định, chưa Region thật), 1 đòn bẩy (số nhân sự), tập lái có Tạm dừng/1x/4x | US-099, 100, 102, 103 (1 bộ lựa chọn), 106 (hồ sơ cố định), 107 (1 đòn bẩy), 108 (**test tự động** BR-048, chưa UI), 109, 112 (cap cứng) | Thấy khách xuất hiện → đi → vào → xếp hàng → gọi → chờ → trả tiền → rời; hàng chờ dài dần (dấu vết dự báo) rồi thẻ sự cố "hàng dài & khách bỏ về" hiện kèm biểu tượng; chọn "gọi thêm 1 nhân viên thời vụ vào đúng quầy nghẽn" hoặc "không làm gì"; thấy số khách bỏ về và `CMLoss` khác nhau giữa 2 lựa chọn; mọi doanh thu thấy trong cảnh **khớp từng đồng** với bút toán Ledger | Chuỗi "đông ↔ năng lực ↔ bỏ về ↔ mất tiền"; "không làm gì cũng có giá" | Sim cấp-khách deterministic; event stream tối thiểu (có thể REST polling `afterSeq` trước khi có WebSocket, DEC-101); `KitchenQueue` thật khớp oracle (DEC-105); chưa cần Region thật, chưa cần click khách |
| **VS2 — Quan sát và truy nguyên** | Giữ VS1; thêm **click khách xem hành trình + lý do bỏ về**, **2 mức camera (phố ↔ quán)**, UI "Vì sao?", **khôi phục snapshot + delta**, sự cố thứ 2 (INC-02 Hết nguyên liệu — bậc U2 của Giảng viên) | US-101, 104, 108 (UI), 111; **VS2.2: US-118..122 (avatar + TPP + FPP, v1.10.4)** | Click 1 khách bỏ về → thấy "chờ 9 phút > kiên nhẫn 7 phút"; zoom ra phố rồi vào quán; rút dây mạng 10 giây rồi cắm lại, cảnh khớp server | Chẩn đoán nguyên nhân mất khách; số liệu có nguồn gốc | Cần schema `CustomerJourneyEvent` + `seq` chốt (REQ-TL-04) |
| **VS3 — Cả dãy phố** | **1 phố thật × 3 quán** (1 của người chơi + 2 NPC), `Region` thật (TP.HCM), dòng người theo mật độ + `h(hour)` thật, **đủ 4 đòn bẩy trong cảnh**, 5 sự cố Must (INC-01..05) | US-105, 106 (Region thật), 107 (đủ 4) | Thấy đối thủ bên cạnh, khách `CompetitorPreferred`; đổi giá và thấy dòng khách đổi; bật Delivery rồi thấy hàng dài do nghẽn bếp (INC-01, `bottleneckStation=Bếp`) tách bạch khỏi CM-mix (DEC-097) | Cạnh tranh, định giá, công suất bếp dùng chung, vị trí | Cần Economist chốt mô hình sinh khách/quyết định vào quán; Giảng viên duyệt 5 sự cố; **bản demo gõ số đơn/ngày có thể ngừng làm đường chính** |
| **VS4 — Đủ MVP của Brief #09** | VS3 + **7 sự cố** (thêm INC-06, 07; INC-08 ở VS5), **replay (tập lái)**, **LOD/đám đông "vài chục" khách** theo ngân sách, tinh chỉnh chống quá tải nhận thức | US-110, 112 (LOD), 102 (đủ loại) | Replay 1 giờ cao điểm; 30–60 khách trên phố mà vẫn đọc được sự cố | Học từ sai lầm có thể xem lại; đọc tín hiệu giữa đám đông | Cần số ngân sách polygon/draw-call của Designer 3D; kết quả UAT BR-047..056 |
| **VS5 — Mở rộng (ngoài MVP, DEC-109)** | Nhiều phố; đám đông lớn; INC-08 và ≥ 2 người chơi trên cùng phố; đòn bẩy marketing/mặt bằng trong cảnh; mobile browser | (backlog tương lai) | — | — | Chỉ mở khi VS4 Pass UAT và Giảng viên xác nhận lợi ích học tập; đánh giá lại băng thông/GPU (DEC-108) |

> **Bước kỹ thuật bên trong lát cắt (v1.10.2, DEC-145):** Tech Lead chia code thành các bước `VS1.1..VS1.8, VS2.1, VS3.1, VS4.1` (thay "S1..S11"); **VS1 = VS1.1..VS1.8** (hoàn tất ở VS1.8 "sống trên Gateway"; điểm nhìn thấy sớm ở VS1.4 từ file replay), **VS2 = VS2.1**, **VS3 = VS3.1**, **VS4 = VS4.1**; VS5 chưa có bước kỹ thuật. Bảng ánh xạ đầy đủ: `06_doi_chieu_pho_song_dong.md` §3.2. Trần số khách/ngân sách theo từng lát cắt: BR-051 và `06` §4.2.

> **Tình huống ngẫu nhiên theo người chơi (v1.10.6, DEC-164..167, DEC-173/174/176):** (i) **VS1.1–VS1.6 và nghiệm thu cơ chế INC-01 (T19–T21) chạy chế độ D** (fixture F1/F2; golden không đổi); (ii) **VS1.7** nối `ScenarioGenerator` (US-123) vào engine chế độ S — từ bước này người chơi thật không còn fixture cố định; test T-S1..T-S8 + phủ bài học AC1–AC4 của US-124 là **cổng exit VS1** (không phải VS1.8); (iii) **VS1.8** đẩy telemetry phủ bài học lên Gateway (US-124 AC7); (iv) **tua nhanh (US-125) = VS2**. **Hệ quả cho "demo ~2 phút" của VS1:** vì ngày thường chỉ còn ≈ 54% nhu cầu oracle (ν = 0,555, `01` §18.11.2) và ngày cao điểm chỉ ≈ 1/12, bản demo cho chủ dự án **dùng hạt giống đã chọn trước** (replay F2 `vs1.5b-*` hoặc cặp `(worldSeed, companyId)` cho ngày cao điểm ρ ≈ 0,94, `01` §18.11.6) — vẫn là chế độ S, vẫn tái lập; **không** ép fixture lên người chơi thật. Ở chế độ S, VS1 vẫn chỉ có **INC-01** (INC-04 là bộ phun lỗi, `enabled=false`); cột "cả hai loại" 86,8% (có INC-04) **không** áp dụng cho VS1.
>
> **Avatar + TPP + FPP (v1.10.4, DEC-155):** VS1 giữ **1 camera Tổng quan** (không đổi). **VS2.2** = avatar chủ quán + TPP + FPP + nút chuyển + tương tác nhắm/bấm + chống say (US-118..122), chạy **cùng VS2.1** (2 mức camera, click khách). **Nếu chủ dự án kéo lên VS1 (O-12):** (i) VS1.4 chậm hơn (khối client mới: avatar controller, 3 camera rig, input, va chạm, LOD theo khoảng cách, chi tiết gần cho NPC/nội thất); (ii) ngân sách vẽ VS1 phải thêm riêng cho FPP/TPP (Designer chốt; BR-051); (iii) cần thêm test camera/avatar/bất biến vào `07_test_plan_vs1.md` và exit VS1 lùi; (iv) US-121 AC1–AC3 (chống say) vào VS1; (v) US-104 (2 mức camera) và US-101 (click khách) vẫn VS2.

> **Lý do chọn VS1 như trên (BA):** (1) chạm đủ chuỗi DEC-103 trên 1 quán nên chủ dự án thấy ngay "người đi lại, vào quán, order, thanh toán, sự cố" — đúng yêu cầu gốc; (2) INC-01 là sự cố **phái sinh từ hàng đợi/công suất** (không cần xác suất ngẫu nhiên hay mô hình thời tiết/sự kiện riêng), tái dùng `KitchenCapacityCalculator`/`KitchenQueue` đã có, nên rẻ nhất mà vẫn có phản ứng người chơi + hệ quả Ledger; lại là bậc U1 (đơn giản nhất, hậu quả rõ nhất) trong thứ tự mở khóa của Giảng viên — nên VS1 vừa là slice kỹ thuật vừa là bậc sư phạm đầu tiên; (3) đưa BR-048 vào VS1 dưới dạng test tự động ngay từ đầu để cảnh không bao giờ lệch số; (4) cắt click khách, 2 camera, WebSocket, Region thật sang VS2/VS3 để không phình scope.

---

## 12. PHẢN BIỆN THỰC CHIẾN

Từ kinh nghiệm cả thất bại và thành công, các tình huống thực tế sau vẫn **chưa** được kịch bản gốc hoặc 3 brief xử lý đủ rõ, và tôi (BA) đã đưa vào backlog ở mức tối thiểu khả thi cho MVP:

1. **Thuế bị bỏ sót trong các ví dụ gốc.** Toàn bộ 4 kịch bản trong `kich_ban_game.md` PHẦN 6 tính lãi/lỗ trước thuế. Economic Model Spec đã phát hiện và sửa (giảm 56% lợi nhuận nền). BA đã đưa thuế vào `TaxRegime`/BR liên quan và vào mọi AC báo cáo P&L (US-014) — nhưng **chưa có story riêng cho kê khai/hoàn thuế VAT** vì đây là nghiệp vụ phức tạp có thể gây quá tải nhận thức ở MVP; đề xuất coi thuế là "chi phí tự động trừ đúng %" ở MVP, hoãn cơ chế kê khai/thanh tra thuế chi tiết sang Phase 2.
2. **Nhân viên nghỉ đột xuất (no-show) chưa có story riêng rõ ràng.** Module M-17 có nhắc `StaffLeft`/no-show nhưng chưa có US cụ thể đo lường "tác động gameplay tức thì" (ví dụ quán thiếu người giữa giờ cao điểm do ốm đột xuất). **Đề xuất bổ sung US mới ở vòng sau**: "Là ARC-01, khi nhân viên báo nghỉ đột xuất giữa ca, tôi phải có lựa chọn gọi thêm người/chấp nhận giảm năng suất trong 30 phút game." Đây là một lỗ hổng thực tế F&B rất phổ biến mà MVP hiện tại chưa có AC.
3. **Chủ nhà tăng giá thuê giữa kỳ hợp đồng cố định.** Theo BR hiện tại, `Rent` cố định trong suốt thời hạn hợp đồng — đúng với hợp đồng thuê thật. Nhưng thực tế F&B Việt Nam phổ biến "chủ nhà đòi tăng giá giữa hợp đồng bằng áp lực phi chính thức" (không đúng luật nhưng vẫn xảy ra). Đây là tình huống đạo đức xám chưa được mô hình hóa — đề xuất làm một biến cố AI Director "Chủ nhà đề nghị tăng giá giữa kỳ, đe dọa không gia hạn nếu từ chối" để dạy kỹ năng đàm phán hợp đồng dài hạn (liên kết US-043) thay vì chỉ dạy hợp đồng "sạch".
4. **Biến động tỷ giá đủ lớn để cảm nhận nhưng đủ nhỏ để không giết chết quán nội địa — đây là một ràng buộc thiết kế khó, chưa có cơ chế kiểm định tự động.** Brief #02 giao việc này cho Economic Expert nhưng BA cần một **AC kiểm định rõ ràng**: đề xuất bổ sung quy tắc "biến động tỷ giá tích lũy trong 1 tháng game không vượt X% nếu công ty không có bất kỳ giao dịch ngoại tệ nào" — nếu không, một quán chỉ bán nội địa VND vẫn có thể bị ảnh hưởng gián tiếp qua giá nguyên liệu nhập khẩu toàn thị trường, và điều này cần được công khai minh bạch, không phải "tai nạn ẩn".
5. **Đối tác lừa đảo trong góp vốn (window dressing) đã có Thư viện 10 thủ thuật ở Learning Design Spec, nhưng BA chưa thấy cơ chế "mất tổn thất có giới hạn" rõ ràng cho nhà đầu tư mới.** Một người chơi mới bị lừa mất toàn bộ vốn góp lần đầu có thể rời game vĩnh viễn (rủi ro retention KPI-01). Đề xuất: due diligence checklist (US-034) phải có mức "cảnh báo tối thiểu bắt buộc xem" trước khi góp vốn lần đầu của một tài khoản mới — không chặn giao dịch, nhưng bắt buộc đi qua 1 bước giáo dục tối thiểu (tương tự cảnh báo hút thuốc) trước khi mất tiền thật đầu tiên trong đời chơi.
6. **Hành vi "rage quit" sau một Post-Mortem thất bại nặng chưa có cơ chế phục hồi tâm lý trong backlog.** Giảng viên sở hữu nội dung sư phạm, nhưng BA đề xuất một AC bổ sung ở US-022 (thanh lý): sau Liquidation, người chơi phải được cho một con đường rõ ràng để khởi nghiệp lại (không chỉ "làm thuê tích lũy lại từ đầu" mơ hồ) — ví dụ mở sẵn vị trí nhân viên có lương rõ ràng và lộ trình tích lũy vốn hiển thị % hoàn thành, để biến thất bại thành một vòng lặp học tập tiếp theo, không phải điểm kết thúc game.

---

## 13. DECISION LOG ÁP DỤNG (DEC-010..035)

| Mã DEC | Áp dụng vào backlog như thế nào | Quyết định riêng của BA khi cụ thể hóa |
| :--- | :--- | :--- |
| DEC-010 | Mọi Epic E-18..E-32 được thiết kế multiplayer-first ngay từ story đầu tiên, không có story "chế độ đơn trước, multiplayer sau" | BA quyết định: mọi story có đối tác là người chơi khác đều viết rõ "hoặc NPC đóng thế" trong AC để story vẫn test được khi shard ít người (US-002 AC2) |
| DEC-011 | Scope Map §2.1 giới hạn MVP = 1 shard/1 quận, 24–60 người chơi | BA quyết định không viết story cho "chuyển shard"/"di cư giữa quận" ở MVP — đây là Won't rõ ràng, tránh backlog phình to |
| DEC-012 | Epic/Feature không phân biệt code path giữa "chế độ tập lái" và "online" — cùng US, chỉ khác NPC Fill | BA quyết định: AC không bao giờ viết riêng cho "chế độ đơn", tránh 2 bộ test song song không cần thiết |
| DEC-013 | Mọi US có vị thế ARC-02..07 đều viết "NPC đảm nhiệm nếu chưa có người chơi" | — |
| DEC-014 | US-051, US-052 (Epic E-28) | BA quyết định thêm AC "không lợi hơn khi offline" (US-051 AC2) vì đọc kỹ RISK-M01 thấy cần một bài test A/B cụ thể, không chỉ mô tả định tính |
| DEC-020 | Mọi báo cáo (US-012..015, US-055, US-063) hiển thị USD như tầng trình bày, không ghi sổ bằng USD | — |
| DEC-021 | Data Dictionary `Currency` cố định 6 giá trị (§7.3) | — |
| DEC-022 | Mọi trường tiền trong Data Dictionary dùng `Money{minorUnits,currency}` | BA quyết định ghi rõ quy ước này ngay đầu Mục 7, áp dụng cho toàn bộ 41 thực thể, tránh Tech Lead phải tự suy luận lại |
| DEC-023 | US-053 | BA quyết định: tiền tệ chức năng **không thể đổi sau giao dịch đầu tiên** (AC1) — một ràng buộc dữ liệu chưa được brief nêu rõ nhưng cần thiết để tránh exploit đổi quốc gia giữa kỳ kế toán |
| DEC-024 | Scope Map §2.2: Việt Nam + Nhật Bản Must, 4 nước còn lại Should/Won't | — |
| DEC-025 | US-060, US-061 | — |
| DEC-026 | US-055 AC1 | BA quyết định cụ thể: hiển thị USD "nhỏ hơn, trong ngoặc, kèm ngày tỷ giá" — một quy tắc UX cụ thể hóa DEC-026 |
| DEC-027 | BR-019, US-035 AC2 | — |
| DEC-030 | US-023, Scope Map §2.3 | — |
| DEC-031 | US-053 AC2 (minh chứng rõ ràng ngôn ngữ độc lập tiền tệ) | — |
| DEC-032 | US-024 | — |
| DEC-033 | US-017 AC2, yêu cầu gửi Tech Lead §14 | — |
| DEC-034 | BR-026 | — |
| DEC-035 | BR-025, US-025 AC1 | — |
| DEC-040 | Giữ nguyên BR-006 (khóa chi nhánh 180 ngày); vốn góp ARC-02 trong giai đoạn khóa định tuyến vào `ExpansionFund` riêng (BR-028), giải ngân tự động khi hết khóa | Giữ tinh thần sinh tồn tối thiểu của kịch bản gốc nhưng không làm mất giá trị gameplay của nhà đầu tư — tiền "chờ sẵn" thay vì biến mất. Áp dụng vào US-033 AC3, US-035 AC3 |
| DEC-041 | Trần `ProfitSharingRate ≤ 15%` (BR-029); xác suất rời việc giảm tối đa 50% so với baseline theo công thức tuyến tính, không bao giờ về 0% | Giữ Profit-Sharing có ý nghĩa thật nhưng không triệt tiêu cơ chế cạnh tranh săn đầu người của kịch bản gốc §7.3.2. Áp dụng vào US-067 AC1/AC2 |
| DEC-042 | Thứ tự xử lý đấu giá mặt bằng (BR-030): đăng ký ý định ưu tiên gia hạn TRƯỚC khi đấu giá mở (khóa, không đổi được) → đấu giá công khai → người thuê cũ khớp giá thắng cuối trong 24h nếu đã đăng ký | Loại bỏ lợi thế thông tin "chờ xem giá rồi mới quyết" mà vẫn giữ quyền ưu tiên có thật cho người thuê cũ. Áp dụng vào US-041 AC1/AC3, US-043 AC1/AC2 |
| DEC-043 | Áp dụng khung phân rã N1–N4 (`02_learning_design_spec.md` §19.2, BR-031) cho mọi Post-Mortem có ≥2 nguồn đóng góp, bao gồm trường hợp AI Director + người chơi khác cùng kỳ; AI Director rơi vào N2, hành động người chơi khác rơi vào N1 | Giảng viên đã có mô hình chính xác hơn đề xuất tạm ban đầu của BA; không cần công thức mới |
| DEC-044 | UGC trong hợp đồng xuyên locale (BR-032): hiển thị nguyên văn (ràng buộc) + nút "Dịch tham khảo, không ràng buộc pháp lý" chạy ở tầng Presentation/Gateway, xếp Could-have MVP | Giữ công bằng hợp đồng, độ phức tạp kỹ thuật không tỷ lệ giá trị học tập cốt lõi của Contract Engine |
| DEC-045 | Xác nhận công khai: AR/AP là thực thể có kỳ hạn thật (ngày đáo hạn, aging, overdue state) theo kiến trúc M-15/M-16 đã có, không phải độ trễ tiền mặt trình diễn | Trả lời Q-01 của Economist bằng bằng chứng kiến trúc đã tồn tại. Áp dụng vào US-011 AC2, US-012..015 AC3, US-020/021 AC1 |
| DEC-046 | Thêm BR-033: 3 account FX (`RealizedFxGainLoss`, `UnrealizedFxGainLoss`, `TranslationAdjustmentOci`) đều có `CostBehavior = NotApplicable`, loại khỏi công thức CM/BEP | Tránh lãi/lỗ tỷ giá (khoản mục phi hoạt động) làm méo chỉ số hiệu quả vận hành cốt lõi |
| DEC-047 | Mỗi `Company` có tiền tệ chức năng độc lập hoàn toàn theo `Country` của chính nó (BR-034), kể cả khi 2 company cùng 1 người chơi sở hữu; giao dịch nội bộ giữa chúng vẫn qua `SupplyAgreement` thật, có `FxConversion` nếu khác tiền tệ | Giữ tính độc lập pháp lý từng company, tránh lỗ hổng chọn tiền tệ có lợi áp đặt lên company khác |
| DEC-048 | Phát hiện self-dealing giữa các vị thế (ARC) khác nhau của cùng 1 người chơi — Won't (MVP) | Độ phức tạp không tương xứng giá trị học tập ở MVP; xử lý qua AntiCheatSentinel chung nếu phát hiện qua tín hiệu khác |
| DEC-050 | **Chủ dự án quyết định (v1.2, Brief #04).** Vốn khởi điểm tối đa 1.000.000.000 VNĐ (quy đổi PPP, không theo tỷ giá danh nghĩa), không phân biệt quốc gia bắt đầu — trần cứng (BR-036) | Thống nhất xuất phát điểm; đúng số kịch bản gốc nhưng nay là trần cứng, không còn lựa chọn "vay thêm ngay" |
| DEC-051 | **HỦY** tùy chọn "vay Bank Debt ngay từ đầu" ở Bước 2. Ở G0, chỉ có Bootstrap hoặc Gọi vốn Cổ phần (BR-037) | Phản ánh thực tế: ngân hàng không cho doanh nghiệp mới chưa có lịch sử vay ngay |
| DEC-052 | Vay tín chấp và vay thế chấp chỉ mở khi đạt một trong hai: (a) đủ uy tín tối thiểu (G1), hoặc (b) sở hữu tài sản đủ điều kiện thế chấp (G2) | 2 sản phẩm vay khác hẳn nhau về rủi ro/lãi suất — game phải dạy sự khác biệt này |
| DEC-053 | `CreditScore` chính thức trở thành cổng mở khóa vay tín chấp (BR-038), không chỉ là chỉ số xã hội; tích lũy từ lịch sử trả nợ đúng hạn, dòng tiền dương liên tục, không có vỡ nợ/phá sản trước đó | Đúng mô hình "credit bureau" ngoài đời: lịch sử trả nợ là dữ liệu chính |
| DEC-054 | Vay thế chấp mở ngay khi sở hữu tài sản đủ điều kiện (BR-039) — không cần chờ đủ uy tín G1 | Hai con đường độc lập tới cùng đích: "có gì để ngân hàng tin" |
| DEC-055 | Hạn mức vay = `min(f(CreditScore), LTV × Giá trị tài sản thế chấp)` (BR-040); lãi suất tín chấp > lãi suất thế chấp cùng kỳ hạn | Chuẩn tài chính thực tế: tín chấp luôn đắt hơn thế chấp |
| DEC-056 | **World Clock shard online: 1 ngày thực = 6 ngày game** ⇔ 1 ngày game = 4 giờ thực = 240 phút thực, THAY THẾ cả 2 phát biểu cũ (kịch bản gốc PHẦN 4.1 và `00_dieu_le_doi_ngu.md`) | Hợp nhất 2 phát biểu nhịp thời gian xung đột nhau thành 1 chuẩn duy nhất, do chủ dự án chốt |
| DEC-057 | Tốc độ tick world clock = 1440 tick/ngày game ÷ 240 phút thực = 6 tick game/phút thực ⇔ 1 tick = 10 giây thực | Tốc độ "nền" chạy xuyên suốt shard, độc lập việc người chơi có online hay không |
| DEC-058 | Chế độ tập lái (DEC-012/US-071) giữ tốc độ tùy chỉnh riêng (Tạm dừng/1x/4x), KHÔNG áp dụng tỷ lệ 1:6 của World Clock shard | Giữ tính linh hoạt học tập, tách biệt khỏi nhịp shard — luyện tập cá nhân không cần đồng bộ ai khác |
| DEC-059 | Mốc 180 ngày game (Giai đoạn Sinh tồn Tối thiểu, BR-006) ở nhịp shard mới = 30 ngày thực liên tục (nếu world clock chạy 24/7) | Thời lượng "mùa chơi" hợp lý — khoảng 1 tháng thực cho 1 chu kỳ thử thách sinh tồn |
| DEC-060 | 1 năm game (360 ngày) = 60 ngày thực | Dùng để tính lộ trình dài hạn, mốc nhượng quyền, vòng đời hợp đồng dài hạn |
| DEC-061 | **Hủy mô hình khu phố hư cấu** (CBD/Đại học/Dân cư/Công nghiệp, PHẦN 2.1 kịch bản gốc) làm đơn vị không gian duy nhất; thay bằng **địa danh thật** (thành phố/tỉnh → quận/huyện → tuyến phố, thực thể `Region`) làm khung tọa độ chính; 4 nhãn cũ trở thành lớp phân loại chồng lên địa danh thật, nhiều nhãn/quận theo tỷ trọng (BR-041) | Giữ giá trị gameplay gốc (4 kiểu hành vi khách hàng) nhưng gắn vào tọa độ có thật, đo lường được |
| DEC-062 | **Thay DEC-024:** Scope Map §2.2 — MVP hiện tại chỉ phát triển đầy đủ dữ liệu cho **Việt Nam và Trung Quốc** (Must); Nhật Bản/Hàn Quốc/Mỹ/Eurozone chuyển **"tạm hoãn vô thời hạn"** (không còn mốc M3–M6 cụ thể); kiến trúc đa tiền tệ 6 loại (DEC-021) giữ nguyên, chỉ dữ liệu 4 quốc gia còn lại chưa phát triển thêm | Tập trung nguồn lực hiệu chỉnh 2 quốc gia cho thật chính xác, thay vì 6 quốc gia hời hợt |
| DEC-063 | 17 địa phương (11 VN + 6 CN) là **danh sách đích (target list)** của giai đoạn VN+CN, không phải toàn bộ phải có ở MVP đầu tiên; BA xếp Must/Should/Won't theo thứ tự xây dựng thật ở Scope Map §2.2-bis | 17 địa phương cùng lúc là khối lượng dữ liệu rất lớn; cần thứ tự ưu tiên để không trì hoãn M0–M2 |
| DEC-064 | Mỗi địa phương trong danh sách đích phải có bộ tham số **có nguồn**, phân biệt rõ dữ liệu chính thức (Official) và dữ liệu tham khảo cần kiểm chứng thêm (Reference) — không được bịa số; áp dụng vào `Region.population/.costOfLivingIndex/.gdpOrIncomePerCapita` (Data Dictionary §7.3) và US-001 AC4 | Yêu cầu trực tiếp của chủ dự án: "mức sống, mật độ dân cư phải thật giống ngoài đời thực" |
| DEC-065 | Khi người chơi "khảo sát thực địa" (US-001), bản đồ hiển thị phải là **địa danh thật** (tên quận/huyện/tuyến phố thật của địa phương đã chọn, đọc từ `Region`, không hard-code trong UI), không phải tên hư cấu | Đúng yêu cầu "căn cứ vào đúng địa chỉ thật"; áp dụng vào US-001 AC3 |
| DEC-066 | **Chủ dự án đã xác nhận (quyết định cuối cùng):** dùng ranh giới hành chính Việt Nam **sau sáp nhập 2025** cho toàn bộ 11 địa phương VN, ghi nhận trong `Region.administrativeBoundaryVersion = "post-2025-merger"` | Đây là thực tế hành chính hiện hành, và baseline dữ liệu Brief #05 Mục 3 đã thu thập theo ranh giới mới |
| DEC-067 | **Chủ dự án xác nhận 3 thành phố đại diện cho tỉnh Trung Quốc** (điều phối viên nghiên cứu, chọn theo tiêu chí "phát triển nhất"): Chiết Giang → Hàng Châu; Quảng Đông → Thâm Quyến; Vân Nam → Côn Minh | Thâm Quyến được chọn thay Quảng Châu vì GDP đầu người cao hơn (~195.200 CNY/2023), đúng nghĩa "thành phố phát triển nhất" theo yêu cầu, dù Quảng Châu là thủ phủ hành chính của tỉnh |
| DEC-049 | **Chủ dự án quyết định (v1.1):** Nhượng quyền có 3 cơ chế kinh tế riêng biệt — Fee-only (dịch vụ/IP thuần, không sở hữu), Equity (đầu tư cổ phần thật, giống ARC-02), One-time Buyout (bán đứt, độc lập hoàn toàn sau giao dịch, chỉ còn royalty nếu có thỏa thuận). Khóa 180 ngày (BR-006/BR-028) **chỉ** áp dụng cho Equity Franchise; Fee-only và One-time Buyout không bị khóa. Thêm Epic E-34 với 9 user story (US-072..080) và cập nhật `FranchiseAgreement` (Data Dictionary) | Lý do kinh tế: rủi ro cần kiểm soát bằng khóa 180 ngày là "mở rộng trước khi kiểm chứng mô hình bằng vốn/sở hữu thật" — rủi ro này chỉ tồn tại khi franchisor có sở hữu/cổ phần thật (Equity). Fee-only và One-time Buyout là bán dịch vụ/tài sản trí tuệ, không tạo quan hệ sở hữu/mở rộng vốn của bên nhượng quyền, nên áp khóa lên chúng sẽ chặn nhầm một luồng doanh thu hợp lệ không liên quan tới rủi ro mà BR-006 nhắm tới. Điều kiện tiên quyết X-09 (franchisor tự vượt mốc 180 ngày của quán gốc) vẫn giữ nguyên cho cả 3 cơ chế | Chủ dự án |
| DEC-070 | **(v1.4, Brief #06)** Tạo thực thể `BusinessModel` làm lựa chọn **đầu tiên** trong Pre-Launch Setup (trước cả Bước 1 khảo sát mặt bằng) — người chơi chọn 1/5 ngành khi thành lập công ty, ảnh hưởng toàn bộ UI/công thức/màn hình sau đó. Áp dụng vào Epic E-00, US-084 | Đây là ngã ba quyết định lớn nhất của toàn bộ trải nghiệm, phải hỏi đầu tiên — Chủ dự án |
| DEC-071 | **(v1.4, Brief #06)** Tổng quát hóa lõi dữ liệu: `MenuItem`/`Recipe`/`Ingredient` (F&B-specific) trở thành specialization của 3 thực thể tổng quát mới `Offering`/`CostComponent`/`CapacityUnit`. Áp dụng vào Data Dictionary §7.4, ghi chú bổ sung ở §7.2 (không xóa thực thể cũ) | Không tổng quát hóa ngay sẽ phải viết lại toàn bộ Simulation Core khi thêm ngành thứ 2 — Chủ dự án |
| DEC-072 | **(v1.4, Brief #06)** Mỗi `BusinessModel` có bộ công thức kinh tế riêng (`economicProfile`: Margin-based/Capacity-based/Burn-based), không ép buộc dùng chung CM/BEP. Áp dụng vào `BusinessModel.economicProfile` (§7.4), BR-042 | Ép SaaS vào khuôn CM/BEP sẽ dạy sai hoàn toàn bản chất khởi nghiệp công nghệ — Chủ dự án |
| DEC-073 | **(v1.4, Brief #06)** F&B vẫn là mô hình Must-have duy nhất đầy đủ chiều sâu ở MVP M0-M6 hiện tại; 4 mô hình mới vào danh sách đích theo thứ tự DEC-074, kiến trúc tổng quát hóa phải có từ M0 nhưng nội dung/tham số từng ngành thiết kế dần. Áp dụng vào Mục 1.1, Mục 2.4, Mục 11 | Thiết kế đủ sâu cho 5 ngành cùng lúc là không khả thi trong 1 vòng; làm nông cả 5 sẽ phá sản chất lượng giáo dục — Chủ dự án |
| DEC-074 | **(v1.4, Brief #06)** Thứ tự xây dựng 4 mô hình mới: Retail/Tiện lợi (M7, tái dùng nhiều hạ tầng nhất) → Dịch vụ cá nhân (M8, cần booking/capacity mới) → E-commerce (M9, cần logistics mới) → Tech/SaaS (M10, khác biệt nhất, cần bộ KPI/HUD riêng hoàn toàn). Áp dụng vào Mục 11, Epic E-35 | Giảm rủi ro kỹ thuật: học tổng quát hóa qua ngành gần nhất trước (Retail), rồi mới sang ngành khác bản chất nhất (SaaS) — Chủ dự án |
| DEC-075 | **(v1.4, Brief #06)** Người chơi không bị giới hạn 1 ngành suốt đời — có thể mở công ty thứ 2 ở ngành khác, nhưng chỉ sau khi công ty đầu vượt mốc 180 ngày game (đúng tinh thần BR-006). Thêm BR-043 | Cho phép trải nghiệm đa ngành mà không phá vỡ bài học "đừng mở rộng trước khi kiểm chứng" — Chủ dự án |
| DEC-080 | **(v1.5, Brief #07)** Thêm thực thể `FnbFormat`: bắt buộc chọn 1 khi thành lập công ty F&B (ngay sau US-084), không đổi được sau khi thành lập (giống `BusinessModel`) — 5 định dạng mới (Quán lẩu/Quán nước-Cà phê/Quán ăn vặt/Quán cơm/Phở văn phòng) + `Khác/Tự do` giữ baseline gốc không ràng buộc thêm. Áp dụng vào Epic E-36, US-094, Data Dictionary §7.5 | Giữ nguyên các kịch bản gốc đã kiểm toán (`Freeform`), chỉ thêm chiều sâu mới không phá dữ liệu cũ — Chủ dự án |
| DEC-081 | **(v1.5, Brief #07)** Mỗi `FnbFormat` có bộ tham số định hướng (độ nhạy mặt bằng, m²/chỗ ngồi, thời gian chiếm bàn, peak concentration, `deliverySuitability`); đây là **chủ ý thiết kế**, không phải số cuối — Chuyên gia Kinh tế chịu trách nhiệm số chính xác. Áp dụng vào US-094 AC2, `FnbFormat` §7.5 | Tách rõ trách nhiệm: BA khóa cấu trúc/enum, Economist khóa số — Chủ dự án |
| DEC-082 | **(v1.5, Brief #07)** Quán lẩu có `deliverySuitability=Thấp` (món cần nấu tại bàn, khó đóng gói) — không hard-lock kênh Delivery, chỉ dạy bằng hệ quả số liệu (CM giao hàng thấp hơn hẳn, cảnh báo nếu tỷ trọng giao hàng vượt ngưỡng). Áp dụng vào US-094 AC3, US-098 | Đúng nguyên tắc "số liệu thắng cảm tính" (Mục 5 §4 `00_dieu_le_doi_ngu.md`) — không cấm hành vi, chỉ minh bạch hậu quả — Chủ dự án |
| DEC-083 | **(v1.5, Brief #07)** Thêm `OrderChannel` (Dine-in/Takeaway/Delivery) là thuộc tính của từng `Order`, biến vận hành điều chỉnh liên tục theo thời gian thực (không phải lựa chọn một lần như `FnbFormat`). Áp dụng vào Data Dictionary §7.2 (cập nhật `Order.channel`), §7.5, US-095 | Tách bạch rõ 2 trục A/B — tránh nhầm `OrderChannel` với `BusinessModel`/`FnbFormat` — Chủ dự án |
| DEC-084 | **(v1.5, Brief #07)** Chi phí riêng cho kênh Giao hàng, tách bạch khỏi P&L dine-in trong báo cáo (không gộp): (1) Phí nền tảng (% trên giá bán, theo `DeliveryPlatformProfile`, khoảng 20-27% ngoài đời — Economist chốt số); (2) Chi phí bao bì mang đi/giao hàng (biến đổi/đơn, cộng COGS, khác bao bì dine-in thường = 0); (3) Phí vận chuyển — quán/khách/chia sẻ, người chơi cấu hình được. Áp dụng vào US-096, US-097, `Store.shippingFeePolicy` | Đúng tinh thần Mục 16 Economic Profile theo mô hình — không gộp CM các kênh khác bản chất chi phí vào 1 số — Chủ dự án |
| DEC-085 | **(v1.5, Brief #07)** Ràng buộc hàng đợi bếp dùng chung (shared kitchen capacity): đơn Delivery và Dine-in cạnh tranh cùng 1 hàng đợi, không có line sản xuất riêng trừ khi mua nâng cấp "Khu bếp giao hàng riêng" — nâng cấp này là tính năng **hoãn**, chỉ placeholder milestone sau M6. Áp dụng vào BR-044 | Dạy cơ chế đánh đổi công suất (capacity trade-off), nối với Mục 16 Capacity-based đã có cho Dịch vụ cá nhân — Chủ dự án |
| DEC-086 | **(v1.5, Brief #07)** Không tích hợp ngay toàn bộ nền tảng giao hàng thật ở M0-M2; dùng "Nhà cung cấp nền tảng giao hàng" mô phỏng (named mock, không dùng thương hiệu thật ngoài game) với commission/SLA cấu hình được. Áp dụng vào `DeliveryPlatformProfile` §7.5, US-095 AC1 | Tránh vấn đề pháp lý/nhái thương hiệu; vẫn giữ đủ tham số thật để dạy đúng bài học hoa hồng nền tảng — Chủ dự án |
| DEC-087 | **(v1.5, Brief #07)** `FnbFormat` không thay số nền của các Kịch bản 1-4 đã kiểm toán trong `01_economic_model_spec.md` — các kịch bản đó coi như `FnbFormat=Freeform`, số liệu giữ nguyên, không hồi tố. Áp dụng vào US-094 AC1, `FnbFormat.type=Freeform` | Bảo toàn toàn bộ công việc cân bằng đã kiểm toán trước Brief #07, chỉ bổ sung không phá vỡ — Chủ dự án |
| DEC-095 | **(v1.6, UAT M0 Ledger Persistence)** Chốt chính thức: **idempotency của 1 bút toán ledger (`LedgerSystem.PostFnbSale` → `ILedgerStore.AppendAsync`) là trách nhiệm hợp đồng BẮT BUỘC của tầng Infrastructure (`ILedgerStore` implementation cụ thể), KHÔNG phải invariant tự thân của `LedgerSystem`/Domain/Application.** `LedgerSystem` chỉ có nghĩa vụ sinh đúng `LedgerEvent.IdempotencyKey` xác định duy nhất cho 1 yêu cầu nghiệp vụ giống nhau (`"{orderId}:{Sale\|Cogs\|Packaging}"`, không nhúng tick, đã kiểm chứng bằng test `LedgerIdempotencyIsStoreResponsibilityTests`); mọi `ILedgerStore` implementation PHẢI tự enforce uniqueness vật lý trên key này — `PostgresLedgerStore` làm đúng qua `UNIQUE (company_id, day_index, idempotency_key)` (đã kiểm chứng PASS dưới race condition thật, `QaLedgerPersistenceRiskTests` §2.2b). **Điều kiện bắt buộc đi kèm** (xem `BR-045`): (1) mọi `ILedgerStore` dùng cho môi trường có ≥1 player thật (production/staging) PHẢI enforce uniqueness theo `(companyId, dayIndex, idempotencyKey)` hoặc tương đương; (2) `InMemoryLedgerStore`/mọi fake dùng trong unit test KHÔNG được dùng cho production/staging; (3) hợp đồng này PHẢI được ghi trực tiếp vào `<remarks>` của XML doc `ILedgerStore.AppendAsync` (không chỉ ở XML doc của `LedgerSystem`) ở lượt code kế tiếp, trước khi thêm bất kỳ `ILedgerStore` implementation mới nào. Áp dụng vào `src/CapitalPulse.Sim/Application/Ledger/ILedgerStore.cs`, `LedgerSystem.cs` | Đây là pattern kiến trúc chuẩn (Domain/Application định nghĩa ý nghĩa nghiệp vụ "trùng đơn" qua khóa bất biến, Infrastructure chịu trách nhiệm đảm bảo tính duy nhất vật lý — tương tự event-sourcing/exactly-once tại biên lưu trữ), không phải lỗi bỏ sót; tách trách nhiệm đúng tầng tránh `LedgerSystem` phải tự duy trì 1 bản sao trạng thái "đã post chưa" trùng lặp với nguồn sự thật là DB, vốn dễ lệch pha khi có nhiều instance server. Điều kiện (1)(2) là bắt buộc để quyết định này không trở thành lỗ hổng âm thầm khi có `ILedgerStore` implementation mới trong tương lai không tự enforce UNIQUE — BA/Tech Lead (xác nhận UAT `src/UAT_M0_LEDGER_PERSISTENCE.md`) |
| DEC-096 | **(v1.7, UAT M0 Ledger Outbox)** Chốt chính thức bất biến: **1 `PendingFnbSale` chỉ được post vào đúng `LedgerSystem`/company của chính nó — lệch company phải bị đưa vào `Failed` với lý do rõ ràng (`LedgerOutboxCompanyMismatchException`), tuyệt đối không được post âm thầm vào company khác.** Đây là hệ quả bắt buộc của bất biến nền tảng "sổ sách mỗi công ty độc lập, không bao giờ lẫn giữa 2 người chơi" (Brief #01 — thế giới online nhiều người chơi, liên quan trực tiếp đến tin tưởng giữa người chơi) — không phải quy tắc mới tùy chọn mà là làm rõ minh bạch một bất biến đã ngầm định từ DEC-091/092. Căn cứ: BUG-003 (Critical) bị QA phát hiện ở vòng kiểm thử 1 — `FlushLedgerOutboxAsync` trước đó post âm thầm vào company của `LedgerSystem` instance (không đối chiếu `sale.CompanyId`), không throw/log/cờ cảnh báo, gây sai lệch tài chính giữa 2 company mà ΣDr=ΣCr vẫn đúng (không tự phát hiện được bằng kiểm tra cân đối sổ sách thông thường) — mức Critical đúng tinh thần R3 điều lệ QA. Tech Lead đã fix bằng guard `if (sale.CompanyId != ledgerSystem.CompanyId) throw ...` chạy TRƯỚC mọi I/O, ngay đầu vòng lặp mỗi item trong `FlushLedgerOutboxAsync`. QA xác nhận lại ĐỘC LẬP bằng Postgres thật (không chỉ fake store): 0 bản ghi `ledger_event`/`journal_entry`/`journal_line` ở CẢ HAI company khi mismatch (đơn lẻ và giữa batch), skip-and-collect vẫn đúng cho item trước/sau — 140/140 test (123 Sim + 17 Infrastructure), không flaky (`TEST_REPORT_M0_LEDGER_OUTBOX.md` §6). Áp dụng vào `src/CapitalPulse.Sim/Application/Simulation/SimulationKernel.cs` (`FlushLedgerOutboxAsync`), `src/CapitalPulse.Sim/Application/Ledger/LedgerSystem.cs` (`CompanyId` public), `BR-046` (quy tắc cho tương lai khi có nhiều `ISimSystem` thật enqueue) | Niềm tin giữa người chơi trong thế giới online nhiều người chơi phụ thuộc trực tiếp vào việc sổ sách công ty A không bao giờ bị trộn với công ty B dưới bất kỳ hình thức nào, kể cả lỗi cấu hình/định tuyến nội bộ — một lỗi "âm thầm" kiểu BUG-003 nếu lọt tới production sẽ phá hỏng lòng tin này mà không ai phát hiện được bằng các kiểm tra kế toán thông thường (ΣDr=ΣCr); chốt bất biến này thành DEC chính thức để nó không bị coi là "chi tiết triển khai" có thể bỏ qua khi outbox được mở rộng cho nhiều `ISimSystem`/nhiều company/sharding ở M1+ — BA (xác nhận UAT `src/UAT_M0_LEDGER_OUTBOX.md`) |
| DEC-097 | **(v1.8, UAT `KitchenCapacityCalculator`, BUG-005 Major)** Chốt chính thức: **CM-mix shift theo kênh (§17.2 — phí nền tảng/bao bì/ship của Delivery làm CM/đơn thấp hơn dine-in) và Kitchen Capacity Contention (§17.6, DEC-091 — tranh chấp công suất bếp khi `CapacityDemand > CapacityMax`) là 2 CƠ CHẾ KINH TẾ ĐỘC LẬP, dạy 2 BÀI HỌC KHÁC NHAU, KHÔNG được gộp chung thành 1 hiệu ứng duy nhất khi trình bày cho người chơi.** Với bộ `θ` hiện tại của Quán lẩu (`θ_dinein=θ_delivery=1,00`), thao tác "chỉ tăng %Delivery, giữ nguyên Tổng đơn" KHÔNG BAO GIỜ kích hoạt Ω>0 (đúng kịch bản calibrate ở §17.6.5 — tổng đơn không đổi nên `CapacityDemand` không đổi); con số -33,1%/tháng ở ví dụ gốc §17.3 đến thuần từ CM-mix shift. Kitchen Capacity Contention chỉ kích hoạt khi người chơi làm TỔNG số đơn thật sự TĂNG THÊM vượt `CapacityMax` (ví dụ: giữ dine-in cố định, CỘNG THÊM đơn delivery lên trên). **Demo/UI (`CapitalPulse.Demo`) PHẢI dẫn dắt người chơi thử RIÊNG BIỆT 2 kịch bản** để quan sát từng hiệu ứng: Kịch bản A (CM-mix, giữ Tổng đơn, chỉ đổi %Delivery) và Kịch bản B (Capacity Contention, cộng thêm đơn delivery vượt capacity) — không trình bày như 1 thao tác duy nhất "tăng %Delivery" và kỳ vọng thấy cả 2 hệ quả. Áp dụng vào `src/README.md`/hướng dẫn `CapitalPulse.Demo`, US-097/US-098 (Epic E-36) | `θ_dinein=θ_delivery=1,00` của Quán lẩu phản ánh đúng thực tế vận hành (nồi/bếp từ là thiết bị dùng chung suốt bữa, không giảm khi giao hàng — lý do đã chốt ở bảng §17.6.2/DEC-091), nên đây KHÔNG phải lỗi số cần Economist sửa (loại trừ phương án 2b). Vấn đề thật là UI/hướng dẫn demo trước đây ngầm định sai rằng 1 thao tác duy nhất sẽ minh họa đủ cả 2 bài học kinh tế khác bản chất nhau — sửa đúng chỗ hỏng (cách dẫn dắt người chơi), giữ nguyên toàn bộ công thức/tham số đã kiểm toán — BA (xác nhận UAT `src/UAT_KITCHEN_CAPACITY.md`, căn cứ `src/TEST_REPORT_KITCHEN_CAPACITY.md` BUG-005 Major) |
| DEC-098 | **(v1.9, Scope Change Brief #08 Mục 3)** Platform mục tiêu MVP chính thức là **Web (desktop + mobile browser)**; mobile app native là **giai đoạn sau**, điều kiện có traction người dùng thật — không cam kết mốc cụ thể, không chặn M0–M6. Áp dụng vào Mục 1.1/1.4 (Tóm tắt sản phẩm & KPI ngoài phạm vi), `04_technical_architecture_spec.md` §1 | Chủ dự án xác nhận mục tiêu phân phối thật của sản phẩm không phải desktop/Unity-native — chơi thử/kiểm chứng ban đầu phải "mở trình duyệt là chơi được", không cài đặt gì — Chủ dự án |
| DEC-099 | **(v1.9, Brief #08 Mục 3)** Giao Tech Lead đánh giá lại D-01 (engine/framework client) dưới ràng buộc mới: ưu tiên công nghệ chạy thẳng trong browser (không cài đặt phía người chơi), tải nhanh, có đường đi hợp lý sang mobile sau mà không viết lại toàn bộ lớp trình bày. Kết quả đánh giá: `04_technical_architecture_spec.md` §1.2b (bảng so sánh Unity WebGL/Three.js/Babylon.js) | Không tự động giữ Unity 6 LTS chỉ vì đã chốt trước đây — bối cảnh platform đổi căn bản (desktop-first ngầm định → web-first) phải đánh giá lại từ đầu, đúng khung tiêu chí §1.2 đã dùng — Chủ dự án giao, Tech Lead thực hiện |
| DEC-100 | **(v1.9, Brief #08 Mục 2)** Xác nhận **`CapitalPulse.Sim` (Simulation Core) và toàn bộ Domain/Application KHÔNG đổi một dòng code nào** khi đổi platform client — bằng chứng giá trị thật của Dependency Rule (DEC-091)/Clean Architecture: đổi Presentation (Unity → Three.js) không đòi migrate logic kinh tế. Xác nhận bằng code thật: `src/CapitalPulse.Gateway` (project mới) chỉ ProjectReference `CapitalPulse.Sim`/`CapitalPulse.Infrastructure`, không sửa bất kỳ file nào trong 2 project đó | Tiêu chí C1/C10 ở bảng §1.2 (Unity vs Unreal) từng viện dẫn chính xác lý do này cho quyết định D-01 gốc — Brief #08 là phép kiểm định thực tế đầu tiên cho lời hứa kiến trúc đó — Chủ dự án xác nhận, Tech Lead chứng minh bằng code |
| DEC-101 | **(v1.9, Brief #08 Mục 2)** Gateway API (ASP.NET Core) vẫn giữ nguyên vai trò, nhưng ưu tiên lại giao thức cho web-first: **HTTP REST là chính ở bản tối thiểu này**; WebSocket (ReadModel delta/event push, đã thiết kế ở §7) vẫn là kế hoạch cho bản đầy đủ; gRPC-Web chỉ xem xét nếu có nhu cầu cụ thể sau, không bắt buộc ngay (browser hỗ trợ HTTP/WebSocket tốt hơn gRPC thuần). Áp dụng vào `04_technical_architecture_spec.md` §1.4 (dòng Gateway/API), code thật `src/CapitalPulse.Gateway` (Minimal API, CORS mở cho localhost) | HTTP REST đủ cho vòng tối thiểu "chọn công ty, chạy 1 ngày, xem báo cáo" (không cần độ trễ real-time của WebSocket cho tương tác này); giữ lại khuyến nghị WebSocket cho ReadModel push khi client cần cập nhật liên tục nhiều người chơi — Chủ dự án xác nhận, Tech Lead triển khai |
| DEC-102 | **(v1.9, Brief #08 — quyết định kỹ thuật cụ thể của Tech Lead, bổ sung D-01/§1.2b)** Chọn **Three.js (qua CDN, ES module/importmap, WebGL, KHÔNG npm/build tooling)** làm framework dựng cảnh 3D cho `CapitalPulse.Web`, KHÔNG chọn Unity WebGL export hay Babylon.js ở vòng tối thiểu này. Lý do xếp theo mức ràng buộc: (1) máy phát triển hiện tại KHÔNG có Unity Editor/Hub cài sẵn — Unity WebGL **bắt buộc** có Editor để build, loại ngay lập tức, bất kể chất lượng kỹ thuật; (2) Three.js/Babylon.js đều chạy qua `<script>` tag thuần, không cần dev-loop biên dịch nặng; Three.js có cộng đồng/tài liệu/mẫu code lớn hơn tại VN cho nhu cầu tuyển dụng sau này; (3) cả hai đều đủ cho phạm vi "vài khối hình đại diện", nên tiêu chí quyết định là tooling hiện có, không phải khả năng render. Áp dụng vào `src/CapitalPulse.Web/index.html`/`app.js` | Three.js vs Babylon.js là lựa chọn gần hòa (cả 2 đều ES module qua CDN, đủ năng lực); Three.js thắng vì phổ biến hơn tại thị trường VN (dễ tuyển dụng hơn, nhiều tài liệu tiếng Việt/cộng đồng hơn Babylon.js) — xem bảng đầy đủ `04_technical_architecture_spec.md` §1.2b. Unity WebGL bị loại ở BƯỚC ĐÁNH GIÁ ĐẦU, không vào tới vòng so sánh chi tiết, vì ràng buộc cứng "không có Unity Editor trên máy" — Tech Lead |
| DEC-103 | **(v1.10, Brief #09 Mục 3)** Hành trình khách (Customer Journey) là thực thể mô phỏng hạng nhất: Xuất hiện → Đi trên phố → Quyết định vào quán (hay đi qua) → Xếp hàng → Gọi món → Chờ chế biến → Nhận món → Thanh toán → Rời đi (hoặc bỏ đi giữa chừng). Mỗi bước là **sự kiện có nhãn thời gian tick**, không phải con số tổng hợp. Áp dụng vào Epic E-37 (US-099, 100, 101), Data Dictionary §7.6 (`CustomerAgent`, `CustomerJourneyEvent`), BR-056 | **BA cụ thể hóa:** di chuyển trên phố KHÔNG phát sự kiện mỗi tick (chỉ sự kiện đổi trạng thái/điểm mốc; client nội suy) để giữ băng thông; mỗi agent có đúng 1 `outcome` kết thúc; khách Delivery là `RemoteOrder` không có thân thể trên phố. Lý do: đủ chi tiết để dạy nguyên nhân mất khách mà không phình dữ liệu — Chủ dự án (Brief #09), BA |
| DEC-104 | **(v1.10, Brief #09)** **Server-authoritative + client chỉ trình diễn**: mô phỏng chạy trong Sim Core; client nhận **luồng sự kiện** (event stream) và vẽ lại (nội suy chuyển động giữa các tick). Hình ảnh KHÔNG bao giờ là nguồn sự thật — mọi đồng tiền vẫn đi qua Ledger (DEC-095/096 không đổi). Áp dụng vào BR-047, BR-050, BR-052, BR-054, BR-055, US-111, US-112 | **BA cụ thể hóa:** (1) cap hiển thị, tốc độ, camera không được đổi hash sự kiện/tổng Ledger (test BR-047); (2) khôi phục bằng snapshot + delta theo `seq`; (3) lệnh từ cảnh dùng chung `CommandGateway` với UI bảng. Lý do: giữ bất biến "sổ sách đáng tin" đã xây ở DEC-092/095/096 khi thêm lớp trình diễn — Chủ dự án, BA |
| DEC-105 | **(v1.10, Brief #09)** Tính nhất quán số liệu: kết quả **cấp ngày** (CM, Omega, CMLoss của `MarginBasedCalculator`/`KitchenCapacityCalculator`) phải **khớp với tổng các sự kiện cấp khách**. Agent-level queue chính là `KitchenQueue`/`PrepTicket` thật (§18.3 kiến trúc) thay cho tính tổng hợp theo ngày; công thức tổng hợp còn lại dùng làm oracle/kiểm chứng chéo. Economist + Tech Lead cùng chốt cách đối chiếu. Áp dụng vào BR-048, US-108 | **BA cụ thể hóa:** đếm và `Money` đối chiếu **sai số 0**; chỉ KPI công thức (oracle) có dung sai `ε` (Economist 18.8.4). Đưa test tự động vào VS1 (trước cả UI "Vì sao?"). Không gộp CM-mix và Capacity Contention (DEC-097 vẫn hiệu lực). Lý do: nếu cảnh và bảng lệch nhau, người chơi mất niềm tin vào cả hai — Chủ dự án, BA |
| DEC-106 | **(v1.10, Brief #09)** **Sự cố phát sinh (Incident)** là hệ thống có danh mục, xác suất theo điều kiện (đông, thiếu người, bếp quá tải, hết hàng...), hệ quả kinh tế qua Ledger và **giá trị dạy học** rõ ràng (Giảng viên duyệt từng sự cố). Không có sự cố "chỉ để trang trí". Áp dụng vào BR-049, BR-053, §4.27.3, `Incident`/`IncidentType` | **BA cụ thể hóa:** danh mục khung (INC-01..08 + INC-09 backlog, v1.10.2; ánh xạ INC-L01..L08 của Giảng viên §30.4; bếp quá tải gộp vào INC-01 làm nguyên nhân), 5 Must / 2 Should / 1 Could; `IncidentType` thiếu hệ quả hoặc thiếu LO duyệt thì `enabled=false`; hệ quả không có dòng tiền (cơ hội mất) ghi `CMLoss` gắn `incidentId`, không tạo bút toán giả. Lý do: kỷ luật scope — không dạy được gì thì cắt — Chủ dự án, BA |
| DEC-107 | **(v1.10, Brief #09)** **Dãy phố (Street)** là đơn vị cảnh: 1 đoạn phố thật theo Region đã chốt (Brief #05), nhiều lô mặt bằng, quán của người chơi + quán NPC/đối thủ, dòng người đi đường có mật độ lấy từ dữ liệu mật độ dân cư thật. Có ≥ 2 mức camera: toàn phố ↔ trong quán. Áp dụng vào US-104, 105, 106, BR-057, §7.6 (`Street`, `Lot`, `Storefront`, `PedestrianFlow`) | **BA cụ thể hóa:** `Street → Region` cấp District (không tạo địa lý song song); `Storefront` là view công khai, không chứa số nội bộ/tiền (bảo toàn DEC-092); VS1 dùng hồ sơ cố định, VS3 mới nối Region thật. Lý do: tránh chạy khi dữ liệu nền chưa chốt, vẫn cho thấy vertical slice sớm — Chủ dự án, BA |
| DEC-108 | **(v1.10, Brief #09)** Nhịp thời gian giữ nguyên DEC-056/057 (1 tick = 1 phút game; shard online 1 tick = 10 giây thực). Chuyển động nhìn thấy được **nội suy** trong khoảng tick; chế độ tập lái có thể tăng tốc. Tech Lead phải chứng minh khả thi về băng thông/CPU/GPU trên web (Three.js, instancing) trong ngân sách. Áp dụng vào US-109, 110, 112, BR-054 | **BA cụ thể hóa:** online không có tạm dừng/tốc độ; tập lái có Tạm dừng/1x/4x, tăng tốc không được bỏ sót sự kiện (hash như nhau giữa 1x và 4x). Lý do: giữ đúng nhịp world clock đã chốt — Chủ dự án, BA; ngân sách do Tech Lead (§20) |
| DEC-109 | **(v1.10, Brief #09)** Phạm vi MVP của tính năng: **1 phố × 1–3 quán F&B × vài chục khách đồng thời**, 1 nhóm sự cố nhỏ (5–8 loại). Mở rộng quy mô (nhiều phố, đám đông lớn) là mốc sau, ghi rõ lộ trình. Áp dụng vào Mục 4.27.1 (MoSCoW), Mục 11 (VS1..VS5), BR-051 | **BA cụ thể hóa:** "vài chục" = `MaxRenderedAgents 60`/`MaxSimulatedAgents 120` `[GIA DINH]` Tech Lead chốt; Must=lõi quan sát/sự cố/camera/đối chiếu, Should=đối thủ+replay, Could/Won't=marketing/mặt bằng trong cảnh, nhiều phố. Vertical slice nhỏ nhất VS1 = 1 quán, ~10 khách, 1 sự cố (INC-01), 1 mức camera. Lý do: học sớm từ bản chạy được, mở dần có kỷ luật — Chủ dự án, BA |
| DEC-110..114 | **(ghi nhận, nguồn: `01_economic_model_spec.md` changelog C-51..C-55, §18 của Economist — thân mục chưa viết tại thời điểm v1.10)** Economist đã dùng dải DEC-110..114 cho: mô hình sinh khách (110), quyết định vào quán MNL mở rộng (111), hành vi trong quán + phương thức thanh toán (112), danh mục 8 sự cố khung (113), đối chiếu DEC-105 + `HourlyKitchenOracle` (114). **BA không chép nội dung** cho tới khi §18 hoàn tất; dải DEC-103..109 (Brief #09) giữ nguyên, **không trùng** DEC-110..114 | BA trọng tài số mã: giữ DEC-103..109 theo Brief; DEC-110..114 thuộc Economist; DEC-115..119 thuộc Phụ lục A Brief #09, DEC-120..122 thuộc Economist §18.7 (ghi bên dưới); **v1.10.2:** BA dùng DEC-143..150, số mới cấp qua BA (`06_doi_chieu_pho_song_dong.md` §1) — BA |
| DEC-115 | **(v1.10.1, Brief #09 Phụ lục A)** Đồng hồ ngày–đêm là hệ thống hạng nhất, hiển thị được và có hệ quả mô phỏng, không chỉ đổi màu trời. Mỗi tick (1 phút game) có giờ trong ngày; 4 buổi chuẩn: Sáng ≈ 05:00–10:59, Trưa 11:00–13:59, Chiều 14:00–17:59, Tối 18:00–04:59; ranh giới là tham số cấu hình, Economist chốt cuối. Áp dụng vào US-113, 116, BR-058, BR-059 | **BA cụ thể hóa:** Tối bao trùm nửa đêm nhưng mỗi `minuteOfDay` thuộc đúng 1 buổi (test exhaustive 1440 giá trị) — Chủ dự án, BA |
| DEC-116 | **(v1.10.1, Phụ lục A)** Hệ quả mô phỏng theo buổi (nguồn `h(hour)` §2.3 + `peak concentration` §17.1): mật độ/loại khách, nhu cầu theo định dạng (phở văn phòng đỉnh sáng/trưa, lẩu đỉnh tối, cà phê rải đều), giờ mở/đóng cửa, ca nhân viên, món theo buổi, hàng vỉa hè chiều–tối. Cảnh không được "đúng giờ" mà số liệu không đổi theo giờ, và ngược lại. Áp dụng vào US-115, 116 | **BA cụ thể hóa:** số theo buổi trên HUD = đếm sự kiện, tổng 4 buổi = tổng ngày (BR-048); đóng cửa khi còn khách có `T_grace` — Chủ dự án, BA |
| DEC-117 | **(v1.10.1, Phụ lục A)** Hệ quả trình diễn theo buổi: ánh sáng/màu trời/bóng đổ/đèn đường/biển hiệu, mật độ và trang phục khách, âm nền, thời tiết (nếu có), khớp bảng Time-of-Day Art Bible §1 và phần mới của Designer; chuyển buổi phải mượt (nội suy), không nhảy cục. Áp dụng vào US-114 | **BA cụ thể hóa:** cửa sổ nội suy ≥ 30 phút game, không đổi số liệu (BR-047) — Chủ dự án, BA |
| DEC-118 | **(v1.10.1, Phụ lục A)** Nhịp thời gian không đổi (DEC-056/057/108): online 1 giờ game = 6 phút thực nên 1 buổi chỉ vài chục phút thực. UI luôn cho biết giờ game + tên buổi + giờ mở cửa kế tiếp; chế độ tập lái cho tạm dừng/tăng tốc mà hiệu ứng buổi vẫn đúng. Áp dụng vào US-113, 117 | — Chủ dự án, BA |
| DEC-119 | **(v1.10.1, Phụ lục A)** Mọi hệ quả theo buổi dùng giờ Sim Core làm nguồn duy nhất (deterministic, DEC-104): client nhận `GameClock{day, minuteOfDay, period}` trong snapshot/delta, KHÔNG tự suy ra bằng đồng hồ máy. Áp dụng vào BR-058 | — Chủ dự án, BA |
| DEC-120..122 | **(v1.10.2, ghi nhận; nguồn: `01_economic_model_spec.md` §18.7 v0.10.1 của Economist)** 120 ranh giới 4 buổi theo `minuteOfDay` (Sáng 05:00–10:59, Trưa 11:00–13:59, Chiều 14:00–17:59, Tối 18:00–04:59; nhãn phụ Tối sớm/Đêm khuya); 121 hệ số nhu cầu buổi × `FnbFormat` đạo hàm từ `h_f/h`, bảo toàn tổng ngày; 122 đối chiếu DEC-105 bắt buộc ở độ phân giải giờ, không ở độ phân giải buổi. BA không chép công thức; áp dụng vào US-115, 116, BR-058, BR-059 | Giữ nguyên số của Economist; trùng số với bản §20 cũ của Tech Lead nên Tech Lead đổi dải (DEC-143) — BA |
| DEC-123 | **(v1.10.6, ghi nhận; nguồn: `02_learning_design_spec.md` §30.11 của Giảng viên, dải dự phòng 123–126)** **Góc nhìn là lựa chọn của người chơi, không phải bước bắt buộc**: không LO nào chỉ đạt được qua FPP/TPP (mọi LO của §30 đạt được chỉ với Tổng quan); hệ thống chỉ gợi ý (nudge) có hạn mức, không khóa, không ép, không thưởng điểm vì chuyển góc; mặc định ở U0–U1 là Tổng quan. Áp dụng vào US-118 (AC khả dụng "mọi LO đạt được chỉ với Tổng quan"), US-121 | **Giữ số 123 cho Giảng viên** (đã dùng 5 chỗ trong `02`). Economist `01` §18.11 từng tự cấp DEC-123..127 trùng số này ⇒ Economist đổi sang DEC-168..172 (xem dưới). Trước v1.10.6 `03` chưa ghi DEC này dù `02` yêu cầu — BA |
| DEC-130..142 | **(v1.10.2, ghi nhận; nguồn: `04_technical_architecture_spec.md` §20 v0.11 của Tech Lead, trước đó đánh DEC-120..132 — mã cũ → mới = +10)** 130 context "Street & Pedestrians" · 131 mô phỏng rời rạc trong tick, RNG bộ đếm · 132 composite `StreetEngine` slot 8–12 · 133 thực thi thang oracle D/S · 134 schema sự kiện/ID/`seq`/2 kênh · 135 WebSocket ở Gateway + Redis, polling trước · 136 ba tầng trình diễn + cap + cổng CI · 137 đồng hồ trình diễn trễ 1 tick · 138 Street model JSON + NPC cùng engine · 139 khung `Incident` · 140 lộ trình bước kỹ thuật (nay `VS1.1..VS4.1`) · 141 `GameClock` là nguồn giờ/buổi duy nhất · 142 intent agent vs khách nền cosmetic. BA không chép nội dung | Bảng ánh xạ 1-1: `06_doi_chieu_pho_song_dong.md` §1.2 — BA trọng tài |
| DEC-143 | **(v1.10.2, trọng tài)** Bảng DEC thống nhất: 103–109 Brief; 110–114 và 120–122 Economist; 115–119 Phụ lục A; 123–126 dự phòng Giảng viên; 127–129 dự phòng Designer; 130–142 Tech Lead (đổi từ 120–132); 143–150 BA; số mới cấp qua BA | Hai vai trò dùng cùng số cho hai nghĩa; chỉ đổi dải của người viết sau cùng, ít chỗ sửa nhất — BA |
| DEC-144 | **(v1.10.2, trọng tài)** Danh mục sự cố canonical **INC-01..09** đánh số theo thứ tự mở khóa (U1→U5): 01 Hàng dài, 02 Hết nguyên liệu, 03 Thanh toán lỗi, 04 Đông đột xuất, 05 Nhân viên nghỉ, 06 Shipper chờ/trễ-hủy, 07 Chuỗi uy tín, 08 Quán bên cạnh khuyến mãi, 09 Hỏng thiết bị (`enabled=false`, Won't MVP); thanh tra (Designer V08) loại. Phán quyết sư phạm theo Giảng viên, điều kiện/hệ quả tiền theo Economist, chỉ dùng `AccountCode` §6.1 (code thiếu 3341/6423/6429/3311 → việc VS1.7). Áp dụng Mục 4.27.3, §7.6 | Bốn bộ mã lệch nhau từ INC-03; đánh số theo bậc mở khóa giữ số Economist cho 01–06 và làm 5 Must liền nhau — BA |
| DEC-145 | **(v1.10.2, trọng tài)** Tên: lát cắt sản phẩm **VS1..VS5**; bước kỹ thuật **VS1.1..VS1.8, VS2.1, VS3.1, VS4.1** (thay S1..S11 của Tech Lead); bậc mở khóa **U0..U5** (thay S0..S5 của Giảng viên); cấm "S" đơn lẻ | "S" mang 3 nghĩa; nhãn `B1..B5` đã bị §20.12 dùng — BA |
| DEC-146 | **(v1.10.2, trọng tài)** Tách mục tiêu nội dung (BA) / trần mô phỏng (Tech Lead) / trần vẽ (Tech Lead đặt, Designer đề xuất); theo lát cắt: Sim 128/96 → 256/192 từ VS3; vẽ 30 → 60 → 100 có điều kiện; mobile đo-không-chặn tới VS5; **số ngặt hơn là cổng cho tới khi đo thật**; `N` resume = 30 tick. Áp dụng BR-051, BR-052, US-111, US-112 | Không chọn số theo cảm tính (Điều lệ nguyên tắc 4); mở dần theo bằng chứng — BA |
| DEC-147 | **(v1.10.2, trọng tài)** Sự cố nghiệm thu VS1 = INC-01 (phái sinh, U1); INC-04 chỉ là bộ phun lỗi cho test (`enabled=false` ở bản phát hành VS1); fixture VS1 = `Beverage` (giờ cao điểm thật: Chiều 14–17:59, Sáng 07–09h, không phải "đỉnh trưa"); thẻ sự cố theo nguyên tắc "pull" (số tác động chỉ hiện khi chạm). Áp dụng Mục 11, US-102 AC1 | INC-01 rẻ nhất, đúng bậc đầu tiên; "đỉnh trưa" sai so với `h(hour)`; Giảng viên cấm đẩy số trước khi người chơi chạm — BA |
| DEC-148 | **(v1.10.2, trọng tài)** Đoạn phố mô phỏng 200 m (Economist `ℓ_seg`), cửa sổ trình diễn 60 m (Designer); agent ngoài cửa sổ không vẽ, không tính trần vẽ; `n_street` = số quán mô phỏng (VS3 = 3, trần MVP 4); trường mật độ khách nền = `ambientMilli` | 60 m < 1 tick đi bộ; ba tài liệu dùng ba chiều dài/số quán khác nhau — BA |
| DEC-149 | **(v1.10.2, trọng tài)** Buổi Tối vắt nửa đêm: HUD liền mạch, `day` tăng tại 00:00; báo cáo gộp theo `(dayIndex, period)` theo ngày kế toán lịch (Economist 18.7.1). Áp dụng US-113 AC4, BR-059 | Hai quy tắc áp cho hai lớp khác nhau (hiển thị vs kế toán) — BA |
| DEC-150 | **(v1.10.2, trọng tài)** Mặc định của O-1..O-11 (`06` §5: baseline nhu cầu, cuối tuần, persona theo buổi, replay ngắn, kênh trực tiếp 4%, `PaymentTiming`, màu `styles.css`, mobile, "vài chục khách", sự cố thanh tra, tên phố) có hiệu lực cho tới khi chủ dự án quyết; không chặn Tech Lead | Điều lệ Mục 5 nguyên tắc 5: ảnh hưởng tầm nhìn/ngân sách thì chủ dự án quyết nhưng tiến độ không đứng — BA |
| DEC-151 | **(v1.10.4, Brief #09 Phụ lục B)** **Avatar là phần trình diễn (client), không phải thực thể kinh tế** ở MVP: vị trí/hướng nhìn avatar KHÔNG ảnh hưởng mô phỏng, băm, Ledger hay công suất bếp (giữ DEC-104). "Người chơi làm nhân viên phục vụ/đứng quầy" (avatar có tác động kinh tế) là tính năng sau, cần Brief riêng. Áp dụng vào US-122, BR-060 | **BA cụ thể hóa:** test bất biến A/B/C (cùng seed, avatar đứng yên / đi tuần + chuyển 3 chế độ / không avatar ⇒ cùng `EventLogHash`, `StateHash`, Ledger); NPC không né avatar; avatar người chơi khác không hiển thị ở online MVP. Lý do: giữ bất biến "sổ sách đáng tin" (DEC-092/095/096) khi thêm lớp nhập vai — Chủ dự án (Phụ lục B), BA |
| DEC-152 | **(v1.10.4, Phụ lục B)** **Tương tác qua avatar chỉ là đường vào khác cho cùng các lệnh/đòn bẩy đã có** (xem khách, mở thẻ sự cố, đổi nhân sự/giá…): bấm/nhắm vào khách, quầy, POS, ray phiếu bếp → mở đúng thẻ thông tin "pull" (Giảng viên §30) và gửi cùng pipeline lệnh server-authoritative. Không có lệnh đặc biệt nào chỉ tồn tại ở FPP/TPP. Áp dụng vào US-120, BR-062 | **BA cụ thể hóa:** thẻ và con số giống hệt Tổng quan, hiện sau khi chạm; quyền xem theo BR-050 (quán khác chỉ công khai, avatar không vào nội thất quán khác). Lý do: một pipeline lệnh, một bộ quy tắc xác thực — Chủ dự án, BA |
| DEC-153 | **(v1.10.4, Phụ lục B)** **Cùng một cảnh, cùng một nguồn dữ liệu cho cả 3 chế độ máy ảnh** (Tổng quan, TPP, FPP): chuyển góc nhìn không làm đổi dữ liệu/sự kiện/độ phân giải mô phỏng; không tải lại cảnh; chuyển mượt (≤ 0,5 s) và giữ nguyên lựa chọn đang chọn (khách đang theo dõi, sự cố đang mở). Đồng hồ ngày–đêm và 4 buổi (Phụ lục A) hoạt động như nhau ở cả 3 chế độ. Áp dụng vào US-118, BR-061 | **BA cụ thể hóa:** chỉ báo sự cố ngoài khung nhìn giữ cho FPP/TPP (không bỏ lỡ sự cố, Giảng viên §30.6). Lý do: tránh 3 phiên bản số liệu — Chủ dự án, BA |
| DEC-154 | **(v1.10.4, Phụ lục B)** **Chất lượng hình ảnh theo khoảng cách:** FPP/TPP nhìn gần nên NPC/nội thất cần chi tiết hơn camera tổng quan; chiến lược LOD theo khoảng cách tới camera (không theo "chế độ"), có ngân sách riêng cho từng chế độ (Designer chốt số). Hình khối nguyên thủy VS1 đủ cho Overview; nhân vật gần camera có thể cần model riêng ở VS2+ (Designer + Tech Lead đánh giá). Áp dụng vào US-118 AC8, BR-061 | **BA cụ thể hóa:** ngân sách theo chế độ là cổng CI như BR-051; số do Designer chốt (`[GIA DINH: Designer]`), BA/Tech Lead không tự đặt. Lý do: không để FPP "vỡ hình" hay vượt ngân sách trình duyệt — Chủ dự án, BA |
| DEC-155 | **(v1.10.4, Phụ lục B)** **Lộ trình:** VS1 (lần đầu nhìn thấy, VS1.4) giữ **1 camera Tổng quan** để không làm chậm kết quả nhìn thấy sớm. **Avatar + TPP + FPP + nút chuyển là VS2** (cùng 2 mức camera), thêm bước kỹ thuật **VS2.2**. Chủ dự án có thể kéo lên VS1 nếu muốn (O-12), đổi lại VS1.4 chậm hơn. Áp dụng vào Mục 11, 4.27.1, US-118..122 | **BA cụ thể hóa:** hệ quả nếu kéo lên VS1 ghi ở Mục 11 (ghi chú VS2.2) và X-12. Lý do: học sớm từ bản chạy được, mở dần có kỷ luật (DEC-109) — Chủ dự án, BA |
| DEC-156 | **(v1.10.4, Phụ lục B)** **Điều khiển & khả dụng:** desktop (WASD + chuột, nhìn tự do, chuyển góc bằng phím), mobile browser (joystick ảo + vuốt nhìn, nút chuyển góc); va chạm với tường/nội thất xử lý ở client (không gửi server); chống say chuyển động ở FPP (không rung đầu mặc định, trượt FOV 60–100°, tùy chọn giảm chuyển động); avatar ẩn thân ở FPP (chỉ thấy tay/công cụ nếu cần). Áp dụng vào US-119, US-121, BR-063 | **BA cụ thể hóa:** tùy chọn lưu ở client, không vào Sim; mặc định `prefers-reduced-motion` của trình duyệt. Mobile browser vẫn theo O-8 (đo, không chặn nghiệm thu cho tới VS5) — Chủ dự án, BA |
| DEC-157..160 | **(v1.10.6, ghi nhận; nguồn: `04_technical_architecture_spec.md` §20.0, §20.10A của Tech Lead; `06` v1.1 đã xác nhận dải)** 157 avatar/camera/input/va chạm 100% client, 0 bề mặt server · 158 một scene graph + một `StreetViewReducer` + `ViewState` tách rời, 3 chế độ camera chỉ khác pose/layer mask/LOD · 159 picking giải tích (không `Raycaster` trên mesh/`InstancedMesh`) + cùng `CommandBus` · 160 ngân sách chế độ avatar dùng cổng sẵn có (kiểm ở FOV 100°), LOD theo khoảng cách. BA không chép nội dung | Cụ thể hóa DEC-151..156 phía kỹ thuật; không trùng số nào khác — BA |
| DEC-161 | **(v1.10.5, trọng tài; BUG-016)** **Luật kết thúc INC-01 = luật R12 của Economist** (`01` §18.10.3): 10 phút liên tiếp không có lượt bỏ + sàn `start+30` (hoặc `k+10` sau `ADD_STAFF`); `Expired` chỉ khi đóng cửa; bỏ điều kiện "hàng < `L_tol`". Oracle tần suất F1: ≈ 40% thứ Tư / ≈ 74% thứ Sáu (thay "≈ 50% / > 95%"). Áp dụng BR-053, US-102 AC6–7, US-103 AC4, `07` T19–T22, INC-1/INC-4 | **BA cụ thể hóa:** điều kiện cũ đo "số người đứng" (không tương quan với thứ gây sự cố) nên 95–98% sự cố kết thúc sau đúng 10 tick = 1 phút thực, thẻ không đọc kịp; luật mới đo chính hiện tượng (khách bỏ về) và đảm bảo cửa sổ 30 tick hiện đủ. Số lấy từ `01`, BA không tự đặt — Economist (đo độc lập, 800–1.500 ngày/kịch bản), Tester (BUG-016), BA |
| DEC-162 | **(v1.10.5, mặc định BA, chờ O-13)** **Tập lái tự tạm dừng khi có `IncidentStarted`** (thay vì chỉ giảm về 1x); tắt được; online không có. Áp dụng US-109 AC4 | 1x ở tập lái = 1 s thực/tick ⇒ 30 tick = 30 s thực: không đủ đọc thẻ, chạm lấy số, so ≥ 2 lựa chọn (bậc "Quan sát → Giả thuyết" của `02` §30). Pause không đổi tick/hash. Lựa chọn khác: kéo dài cửa sổ theo giây thực (đổi `01`, không chọn) — BA |
| DEC-163 | **(v1.10.5, đề xuất BA, chờ O-13)** **Phân vai fixture INC-01** (`01` §18.10.4): **F1** (`N`=4, `I`=360, thứ Tư + thứ Sáu) = nghiệm thu **cơ chế** (T19–T21) và tình huống "đòn bẩy không luôn có lời"; **F2** (`N`=3, `I`=450, thứ Sáu, Erlang-4) = **replay dạy học/playtest LO-85**; **F3** (`N`=2, `I`=600) = chỉ trình diễn, không oracle. Chi tiết `06` §5 O-13, `07` §2.2 | Mỗi fixture phục vụ đúng một mục đích; F1 thứ Tư lỗ ròng −28 nghìn/ngày khi thuê thêm người nên không thể là cảnh dạy "thêm người cứu khách" — BA. *(v1.10.6: **được thay bằng DEC-176** — vai trò fixture giữ như điểm mẫu của phân phối, không gán cho người chơi.)* |
| DEC-164 | **(v1.10.6, ghi nhận; Brief #09 Phụ lục C — trả lời chủ dự án O-13 điểm 1)** **Tình huống chơi là ngẫu nhiên, không cố định một fixture**: mức tải, thời điểm đỉnh, sự cố nào xảy ra và khi nào đều có thể khác nhau giữa các người chơi và giữa các thời điểm của cùng người chơi. F1/F2/F3 chỉ còn là **điểm mẫu của phân phối** để nghiệm thu và dựng bản phát lại minh họa. Áp dụng vào US-123, US-102 AC7, DEC-176 | **BA cụ thể hóa:** chủ dự án trả lời "kịch bản random cho từng người chơi và từng thời điểm có thể khác nhau" ⇒ O-13 điểm 1 **đóng**; chế độ D còn lại chỉ cho oracle/golden/replay — Chủ dự án, BA |
| DEC-165 | **(v1.10.6, Phụ lục C)** **Hai chế độ sinh ngẫu nhiên:** **S** (ngẫu nhiên, nhiều hạt giống) = chơi thật; **D** (tất định error-diffusion) = oracle test + replay golden. Hạt giống chế độ S **dẫn xuất từ (worldSeed, companyId, tick)** nên mỗi công ty có chuỗi riêng nhưng **tái lập được**; không đồng hồ máy, không thứ tự kết nối. Áp dụng vào US-123 AC1/AC2/AC7, BR-064 | **BA cụ thể hóa:** replay, hỗ trợ khách hàng, cân bằng, chống gian lận đều dựa vào tái lập; Tech Lead đã code `ScenarioSeed` (`04` §20.4B) — Chủ dự án, BA |
| DEC-166 | **(v1.10.6, Phụ lục C)** **Công bằng và khả năng dạy:** ngẫu nhiên không được làm người chơi không bao giờ gặp bài học cốt lõi; trong khoảng chơi hợp lý người chơi gặp cả "nên thêm người" (ρ_đỉnh cao) lẫn "không nên thêm người" (ρ_đỉnh thấp). Teaching Director chỉ đổi **thứ tự/thời điểm bật** sự cố, KHÔNG đổi hazard/hạt giống (E-12); tỷ lệ phủ đo bằng telemetry. Áp dụng vào US-124, BR-065 | **BA cụ thể hóa:** "khoảng chơi hợp lý" = 21–45 ngày game; ngưỡng đo được ở US-124 AC1–AC4 (số: Economist `01` §18.11.4) — Chủ dự án, BA |
| DEC-167 | **(v1.10.6, Phụ lục C)** **Không phá bất biến:** ngẫu nhiên không làm vỡ tính tất định theo hạt giống, các golden hay bất biến sổ sách (BR-047/048/060); đối chiếu DEC-105 ở chế độ S dùng dung sai thống kê (ε theo số hạt giống, §18.8.4) | **BA cụ thể hóa:** AC7–AC8 của US-123; BR-064(e)(f) — Chủ dự án, BA |
| DEC-168 | **(v1.10.6, ghi nhận; nguồn `01` §18.11 — Economist, **số cũ DEC-123**, đổi vì trùng DEC-123 của Giảng viên)** Tình huống = **một vector Ω(c, D) rút một lần cho mỗi (công ty, ngày)**, ghi vào luồng sự kiện (`ScenarioDrawn`) trước tick đầu của ngày; mọi oracle đọc vector đã ghi; thoái hóa đúng về §18.1.2 khi ν=1, ΔI=0, ω_ord=1 | Áp dụng US-123 AC3/AC4, BR-064. Bảng đổi mã: `06` §1.4 — BA |
| DEC-169 | **(v1.10.6, ghi nhận; `01` §18.11 — **số cũ DEC-124**)** **Bảo đảm phủ bằng thiết kế mẫu** (lưới có nhiễu khối 12 ngày cho ngày cao điểm), không đổi hazard/hạt giống, không nhờ Teaching Director (E-12) | Áp dụng US-124 AC5/AC6, BR-065 — BA |
| DEC-170 | **(v1.10.6, ghi nhận; `01` §18.11 — **số cũ DEC-125**)** Ngày cao điểm/đông vừa là **đám đông có mặt sẵn** (cộng ΔI, không nhân d, s, ω_w); phần "thường" nhân hằng chuẩn hóa ν (=0,555) để **bảo toàn nhu cầu trung bình** (DEC-110: không tạo cầu mới) | Hệ quả: ngày thường ≈ 54% nhu cầu oracle (O-15). Áp dụng BR-065(e), BR-066 — BA |
| DEC-171 | **(v1.10.6, ghi nhận; `01` §18.11.5 — **số cũ DEC-126**)** Hạt giống dẫn xuất từ (worldSeed, companyId, dayIndex) bằng `SplitMix64.Derive`; thời tiết dùng chung theo vùng; không đồng hồ máy/thứ tự kết nối | Chi tiết triển khai của DEC-165. Áp dụng BR-064(b), US-123 AC2 — BA |
| DEC-172 | **(v1.10.6, ghi nhận; `01` §18.8.4, §18.11.7 — **số cũ DEC-127**)** Đối chiếu DEC-105 chế độ S: kiểm engine **có điều kiện** theo vector đã ghi; kiểm bộ sinh **không điều kiện** với dung sai tính theo CV_Ω (≈ 0,91) | Áp dụng US-123 AC7, BR-064(f) — BA |
| DEC-173 | **(v1.10.6, trọng tài)** **Phủ bài học: định nghĩa A/B, ngưỡng và cách đo.** A = ≥ 1 ngày lớp H (ρ_đỉnh ≥ 0,80) có INC-01 bật; B = ≥ 1 ngày lớp L (ρ < 0,70) có INC-01 bật. Ngưỡng nghiệm thu (c = 1, đo "xảy ra" trên tập `companyId` cố định): chưa từng A ≤ 4% @21 ngày, ≤ 1% @30; cả hai ≥ 83% @30; chưa từng B ≤ 16% @30, ≤ 7% @45; mọi cửa sổ 23 ngày có ≥ 1 ngày cao điểm. Không đặt ngưỡng cho cửa sổ ≤ 14 ngày; "đã thấy" chỉ ghi nhận. Áp dụng US-124, BR-065 | Số lấy từ `01` §18.11.4 (đo 96,9% / 99,4% / 83,8% / 15,6% / 6,5%); BA siết A@21 từ ≤ 5% (Economist đề xuất) xuống ≤ 4% vì đo 3,1% còn dư ≈ 0,9 điểm % — hạn chế: biên B@30 chỉ ≈ 0,4 điểm % nên không nới ngưỡng khi đỏ mà báo Economist — BA |
| DEC-174 | **(v1.10.6, đề xuất BA, chờ O-20)** **Tua nhanh tới điều đáng chú ý kế tiếp chỉ ở tập lái** (US-125, Should, VS2): chạy Sim ở tốc độ tối đa, không bỏ tick, dừng ở mọi `IncidentStarted`/sự kiện có tên/cảnh báo thanh khoản/tiền âm; không có "tua tới ngày đặc biệt" (lộ lịch); online không có tua. Không đổi hash | 21 ngày game ≈ 8,4 giờ ở tập lái 1x, ≈ 50 giờ ở online — quá dài để phủ bài học trong phiên thật; tua rút xuống vài phút mà vẫn dừng ở mọi sự cố nên "đã thấy" = "xảy ra" ở tập lái. Online giữ nguyên World Clock (DEC-056/057) — hệ quả nêu ở O-20 — BA |
| DEC-175 | **(v1.10.6, mặc định BA)** **Mặc định O-14..O-19 (`06` §5)** = O-ECO-4..9 của Economist có hiệu lực cho tới khi chủ dự án/Economist nói khác (cùng tinh thần DEC-150); **chỉ O-16 và O-20 cần chủ dự án** | Điều lệ Mục 5 nguyên tắc 5: tiến độ không đứng; các điểm kỹ thuật/số liệu thuộc chuyên gia sở hữu — BA |
| DEC-176 | **(v1.10.6, thay DEC-163)** **Đóng O-13 điểm 1 — cách dùng F1/F2/F3 sau DEC-164:** fixture là **điểm mẫu của phân phối ρ_đỉnh ở chế độ S**: F1 thứ Tư (ρ 0,60) ≈ phân vị 84% theo ngày, F1 thứ Sáu (0,75) ≈ 90%, F2 (0,94) ≈ 94% (xuất hiện tự nhiên ≈ 1 ngày trong 17), F3 (1,25) ≈ 99%. Vai trò: **F1** = oracle cơ chế INC-01 (T19–T21) ở chế độ D; **F2** = bản phát lại minh họa/playtest LO-85 dựng bằng cách **chọn `(worldSeed, companyId)` cho ngày cao điểm ρ ≈ 0,94** (vẫn chế độ S, tái lập) hoặc `Fixed` nếu cần tất định tuyệt đối; **F3** = chỉ trình diễn. Fixture **không** gán cho người chơi thật; câu thoại "7 khách quay đi = 196.000đ" và bài "thêm người cứu khách" chỉ dùng khi ngày thuộc lớp H. O-13 điểm 2 (tập lái tự tạm dừng, DEC-162) **vẫn mở** | Mỗi fixture giữ đúng một mục đích nhưng không còn là kịch bản — chủ dự án đã quyết (DEC-164); thay vì "ép F2 cho mọi người" cả bài học A và B do phân phối sinh ra (US-124) — Chủ dự án, BA |
| DEC-177 | **(v1.10.6, trọng tài)** **Lớp tải thống nhất theo Economist:** L < 0,70 · M 0,70–<0,80 · H ≥ 0,80 (`01` §18.10.4/§18.11.3). Tech Lead `LoadBand` hiện Low < 70% / Mid 70–<90% / High ≥ 90% (`04` §20.4B, `[GIA DINH]` Tech Lead) phải đổi **ngưỡng High 90% → 80%** (và đổi nhãn `MetShouldAddLesson` tương ứng) | Số ngưỡng lợi ích đòn bẩy do Economist sở hữu (đo: ≈ +60 nghìn ở 0,80, +209 nghìn ở 0,94); ngưỡng 90% sẽ bỏ sót ngày 0,80–0,90 và làm số đo phủ của Tech Lead không so được với bảng của Economist (96,9%/83,8%). `PeakUtilizationBps` đã chia c nên tương thích khi c = 1; c ≥ 2 xem O-18 — BA |
| DEC-178 | **(v1.10.7, đề xuất BA; Economist xác nhận ở `01` v0.10.6 C-80 — v1.10.8; INFO-1 của `src/TEST_REPORT_VS1_5B.md`)** **Điểm hòa kết thúc tự nhiên / đóng cửa của INC-01:** tại đầu tick τ, xét điều kiện kết thúc tự nhiên (`τ > t_start`, `τ ≥ τ_min`, $W_{10}(τ)=0$) **trước**; nếu thỏa ⇒ `resolution = 1 (Player)` khi có phản hồi hợp lệ trong cửa sổ, `2 (Auto)` khi không; **chỉ** khi chưa thỏa và τ là tick đóng cửa ⇒ `3 (Expired)`. Không sự cố nào sống sang tick sau đóng cửa (T19(e) giữ). Áp dụng BR-053, US-102 AC6(c), `07` T19(f), TC-INC-12 | `01` §18.10.3 mục 3 chỉ nói "quán đóng cửa ⇒ kết thúc ngay, Expired", không nói khi trùng tick. BA chọn ưu tiên kết thúc tự nhiên vì: (i) nghĩa của Expired là "bị cắt bởi đóng cửa khi hiện tượng còn diễn ra" — sự cố đã đủ tiêu chí ở cùng tick là đã hết thật; (ii) người chơi đã phản hồi được ghi công (Player), đúng tín hiệu học của vòng Quan sát→Thử→Xác nhận (`02` §30); (iii) **engine hiện làm đúng như vậy** ⇒ 0 đổi code/golden/hash; (iv) chỉ 5/4.500 ngày (≈ 0,11%) + 3 ca có đòn bẩy. Nếu Economist chọn "đóng cửa ưu tiên": Tech Lead đảo thứ tự xét, `rulesetVersion` mới, sinh lại golden có sự cố cuối ngày, telemetry `LessonCoverage` đổi vài ca Player → Expired — BA |
| DEC-179 | **(v1.10.7, đề xuất BA; Economist xác nhận ở `01` v0.10.6 C-81 — v1.10.8; INFO-2)** **Biên cửa sổ $W_{10}$:** lượt bỏ ở giây `s` được đếm tại đầu tick τ (giây `T`) khi **`0 ≤ T − s ≤ 600`** (cửa sổ đóng hai đầu). Một định nghĩa duy nhất cho cờ bật (≥ 3 lượt/10 phút), severity C3 (≥ 6) và kết thúc (= 0). Áp dụng BR-053, US-102 AC6(b), `07` T19(b), TC-INC-13 | `01` §18.10.3 viết "trong 600 s gần nhất", không nói biên. Chọn `≤`: (i) đọc đúng nghĩa chặt của "10 phút liên tiếp không ai bỏ về" — kết thúc chỉ khi lượt bỏ cuối đã **quá** 10 phút; (ii) bảo thủ cho cờ (lượt bỏ ở đúng mốc 10 phút vẫn tính); (iii) **engine đã dùng `≤` ở cả `RecordWalkout` và `WalkoutsInWindow`** (`src/CapitalPulse.Sim/Domain/Street/StreetState.cs`) ⇒ 0 đổi code/hash; (iv) chênh với `<` chỉ 25/4.500 ngày (≈ 0,56%), nhỏ hơn rất nhiều dung sai T20 (±8 điểm %). Nếu Economist chọn `<`: đổi 1 toán tử ở 2 chỗ + `rulesetVersion` mới + golden sinh lại — BA |
| DEC-180 | **(v1.10.7, trọng tài theo ý Economist; INFO-3)** **Sàn kết thúc INC-01 viết thống nhất là `τ_min`:** `τ_min = t_start + responseWindowTicks` (30) nếu chưa có đòn bẩy công suất được **áp dụng**; `τ_min = k + 10` nếu `ADD_STAFF` áp dụng ở tick k (lệnh được nhận, `effects` khác rỗng) — **kể cả khi `k + 10 < t_start + 30`**. Phản hồi không đổi công suất và `ADD_STAFF` bị từ chối (BUG-018) không đổi sàn. Sửa chữ: `07` T19(a) ("mọi sự cố `τ_resolve ≥ t_start + 30` trừ Expired" → "`τ_resolve ≥ τ_min`"), BR-053 cột lỗi, US-102 AC6(a) | `01` §18.10.3 điều kiện 2 định nghĩa `τ_min` đúng như trên và T21 kỳ vọng thời lượng [16; 26] tick khi đòn bẩy ở tick 6 (Tester VS1.5B: trung vị 16) — mâu thuẫn chỉ nằm ở chữ T19(a) của `01` và `07`. Engine theo T21 (đúng). Không đổi luật, chỉ sửa chữ. **Việc của Economist:** sửa T19(a) trong bảng `01` §18.10.3 cho cùng chữ — BA *(v1.10.8: đã sửa, `01` v0.10.6 C-82)* |
| DEC-181 | **(v1.10.8, trọng tài; BUG-027 của `src/TEST_REPORT_VS1_6.md`)** **Hạn chót phản hồi sự cố:** `t_deadline = min(start + responseWindowTicks, t_close)`, với `t_close` = tick quán chuyển sang đóng cửa (tick mà `CloseStoreIncidents` chạy). Lệnh nhận khi tick áp dụng `t_apply = v + 1 < t_deadline`; ngược lại từ chối ngay mã **`WindowClosed` (6)** — dùng lại mã có sẵn, **không** thêm mã "quán đóng cửa". Áp dụng BR-053, US-103 AC4d, `07` TC-INC-10/14. Ngoài phạm vi: thời lượng L4 khi thuê sát giờ đóng cửa (vẫn trả đủ ca 4 giờ nếu áp ở `t_close − 1`) — câu hỏi cho Economist, không chặn VS1.7 | (i) Sau `t_close` sự cố chắc chắn kết thúc (Expired hoặc Player/Auto theo DEC-178) ⇒ cửa sổ phản hồi thực tế không thể dài hơn giờ mở cửa; một định nghĩa "cửa sổ" cho cả hai giới hạn giúp thẻ đếm ngược đúng (DEC-182) mà không cần hai chuỗi lý do. (ii) Lệnh `Accepted` ở tick đóng cửa đang ghi `TempStaff` = 1 suốt 240 phút quán đóng ⇒ khi có L4 (VS1.7) người chơi bị trừ tiền cho nhân viên không làm gì = dạy sai bài học "đòn bẩy công suất" (LO-85/88). (iii) Mã riêng không đổi hành vi người chơi; số ca nhỏ (Tester: hạt 10/12/18) — BA |
| DEC-182 | **(v1.10.8, trọng tài; BUG-028)** **"start+29" là tick áp dụng, không phải tick người chơi đang nhìn.** Cách sửa: **đổi đếm ngược** của thẻ thành `N(v) = t_deadline − 1 − v` (số tick còn gửi được lệnh hợp lệ; `N ≤ 0` ⇒ "Hết thời gian phản hồi", nút vô hiệu). **Không nới cửa sổ** (không nhận lệnh áp ở `start + 30`). Áp dụng US-103 AC4e, US-102 AC1 (đếm ngược), `07` TC-INC-10/15 | Nới cửa sổ đòi đổi thứ tự xét ở đầu tick `start+30` (phản hồi trước quyết định Auto), dời quyết định Auto sang `start+31` ⇒ đổi `EventLogHash` mọi golden có sự cố, `rulesetVersion` mới, và tạo khe "sự cố kết thúc ở `τ_min = start+30` trước khi có `Decision`" (vi phạm BR-053 cột lỗi). Đổi đếm ngược chỉ là trình diễn: 0 đổi Sim/hash/golden, giữ nghĩa `responseWindowTicks = 30` của Economist. Chi phí: người chơi có 29 tick (không phải 30) để gửi lệnh vì tick sinh sự cố đã trôi qua khi thẻ hiện — chênh 3%, không đổi bài học; quan trọng hơn là thẻ **không nói dối** (BR-047) — BA |
| DEC-183 | **(v1.10.8, trọng tài; `src/HANDOFF_VS1_6.md` §5 mục 6)** **Có sự kiện `LeverChanged` cho đổi giá.** Phát 1 lần ở tick lệnh có hiệu lực; lệnh bị từ chối không phát; cùng tick nhiều lệnh ⇒ 1 sự kiện (lệnh cuối); kênh owner; payload `{storefrontId, lever=Price, menuVersion, oldMinor, newMinor, tick}`. Mã sự kiện: Tech Lead cấp trong `04` §20.8.2 (dải owner). Bắt buộc trước exit VS1.7 (khi mở đòn bẩy giá) | US-107 AC2/AC3 cần mốc thời gian để so trước/sau (LO-91 "thử đòn bẩy → xác nhận bằng số"); không có sự kiện thì replay/timeline không giải thích được vì sao doanh thu đổi giữa ngày (BR-048). Golden không có lệnh đổi giá ⇒ không đổi hash — BA |
| DEC-184 | **(v1.10.8, trọng tài; phần còn lại của hàng VS1.6)** **Đồng ý gộp vào VS1.8:** sự kiện owner 101 (`OrderPlaced+`), 111 (`PaymentCompleted+`), 140 (và 130 theo danh sách Tech Lead), `DayReconciliationService` (phân rã Δ), cờ "Lệch đối chiếu", TC-VS1-A5, phần Δ_WIP của CLK-3. Tech Lead chọn cơ chế (sinh trong Sim với `rulesetVersion` mới, hoặc phương án B: host sinh 101/111 từ `PendingFnbSale` ngoài hash) với điều kiện: số tiền trên cảnh khớp Ledger từng đồng (BR-048(b)), chỉ owner thấy (BR-050), reducer client không báo `ClientDesync` giả. **Không gộp T5:** T5 (CM ngày vs oracle, `01` §18.5.2) chạy ở **VS1.7** vì T-S8 (exit VS1.7) cần T5 và T5 chỉ cần tổng CM sổ theo ngày. Điều kiện trước flush sống VS1.8: BUG-026 sửa | Lý do của Tech Lead hợp lệ: phát vào log Sim đổi `EventLogHash` mọi golden và cần tách kênh public/owner — việc của VS1.8 (chạy sống trên Gateway). `DayReconciliationService` đọc Ledger nên phải chờ bút toán nguyên tử (BUG-026). Không có playtest trước VS1.8 ⇒ trì hoãn không làm mất điểm nhìn thấy nào. Mặc định: không làm "tiền bay lên" (111) trước VS1.8 trừ khi chủ dự án yêu cầu — BA |
| DEC-185 | **(v1.10.8, trọng tài; INFO của `src/TEST_REPORT_VS1_6.md` §4)** **Điểm đo T3:** kênh (`τ_f`) đếm trên tập `OrderPlaced` (điểm gán kênh); phương thức (tiền mặt/QR/thẻ, QR:thẻ) đếm trên tập `PaymentStarted` (điểm rút phương thức). Dung sai chế độ D: lệch lũy kế `|đếm − tỷ trọng × mẫu số| ≤ 1` khách mỗi hạng mục, cuối mỗi ngày. Không đo phương thức trên `OrderPlaced` (khách bỏ sau đặt, trước trả làm lệch tới 1,1 — không phải lỗi); bảng chéo kênh × phương thức (6 ô) chỉ báo cáo (`QuotaAllocator` 1,22 với 6 hạng mục) | Đo ở đúng điểm rút mới kiểm được bộ chia quota; số đo Tester: ≤ 0,65 ở đúng điểm — BA |

---

## 14. YÊU CẦU GỬI VAI TRÒ KHÁC & XUNG ĐỘT/CÂU HỎI MỞ VÒNG 2

### 14.1. Yêu cầu gửi Chuyên gia Kinh tế

| Mã | Yêu cầu |
| :--- | :--- |
| REQ-ECO-01 | Chốt số ngày ngưỡng "người chơi bỏ game" (X trong US-032) để `NpcFillDirector` tiếp quản — hiện để trống chờ cân bằng |
| REQ-ECO-02 | Chốt ngưỡng `OfflineEfficiencyCap` cụ thể (US-051) — BA cần một số % để viết test case định lượng, không thể để "suy giảm có kiểm soát" mãi mơ hồ |
| REQ-ECO-03 | Xác nhận công thức tính `ReputationScore`/`CreditScore` giảm bao nhiêu khi vi phạm hợp đồng (US-030 AC2) — BA cần công thức để Tester viết TC chính xác |
| REQ-ECO-04 | Chốt biên độ "giới hạn vị thế ngoại tệ theo % doanh thu" (BR-020/US-056) bằng số cụ thể |
| REQ-ECO-05 | Xác nhận điều kiện kích hoạt US-065 (chuyển giá nội bộ) — biên độ ± X% giá thị trường tham chiếu là bao nhiêu |
| REQ-ECO-07 | **(mới v1.3, Brief #05)** Xác minh toàn bộ số liệu dân số/mật độ/mức sống Mục 3 Brief #05 bằng nguồn chính thức (GSO: nso.gov.vn; NBS: stats.gov.cn) trước khi khóa tham số cân bằng game cho TP.HCM, Hà Nội và thành phố Trung Quốc Must-have ở M3; thiết kế framework `Region` để BA/vận hành viên tự thêm địa phương mới cùng khung sau này (Mục 7 Brief #05) |
| REQ-ECO-06 | **Đã xác nhận (v1.1).** CostBehavior cho 3 account FX (`RealizedFxGainLoss`, `UnrealizedFxGainLoss`, `TranslationAdjustmentOci`, `04_technical_architecture_spec.md` §14) — Chuyên gia Kinh tế xác nhận `CostBehavior = NotApplicable` cho cả 3 account trong `01_economic_model_spec.md` v0.4, khớp đề xuất tạm của BA ở Cross-Review Vòng 2 (`05_cross_review_ba.md` Mục 7). Đã chốt thành `BR-033`/`DEC-046` — trạng thái chuyển từ "chờ xác nhận" sang "đã xác nhận", không còn là câu hỏi mở |

### 14.2. Yêu cầu gửi Tech Lead & Giảng viên

| Mã | Gửi ai | Yêu cầu |
| :--- | :--- | :--- |
| REQ-TL-01 | Tech Lead | **Đã trả lời (v1.1).** Tech Lead xác nhận M-37 (ContractEngine) KHÔNG atomic giữa 2 company ở 2 shard khác nhau. BA chốt giới hạn MVP: `BR-035` — hợp đồng góp vốn/cho vay ngang hàng chỉ giữa company **cùng shard** tới hết M4; giao dịch xuyên shard hoãn sang Phase 2 khi có saga/compensating transaction. Áp dụng vào US-029 AC1, US-035 AC4, US-038 AC3 |
| REQ-TL-02 | Tech Lead | Cơ chế lưu `FxRate` time-series deterministic theo seed — BA cần biết độ trễ cập nhật tỷ giá (mỗi tick/mỗi giờ game?) để viết đúng AC cho US-054, US-060 |
| REQ-TL-03 | Tech Lead | Xác nhận khả năng rollback toàn bộ UI tức thì khi đổi locale (US-024) có ảnh hưởng hiệu năng ở màn có nhiều widget số liệu (Dashboard) không |
| REQ-LECT-01 | Giảng viên | Xác nhận Thư viện 18 điều khoản bẫy (`02_learning_design_spec.md` §17.4) đã có bản tiếng Anh tương đương chưa — nếu chưa, US-028 cần fallback locale (BR-027) khi hiển thị cảnh báo điều khoản ở en-US |
| REQ-LECT-02 | Giảng viên | Xác nhận khung PM-Tương tác (phần 3b, §19.2) có áp dụng được cho thất bại do **chủ nhà/nhà cung cấp người chơi khác** gây ra (không chỉ đối thủ cùng ngành) để US-068 mở rộng đúng phạm vi |

### 14.3. Xung đột / Câu hỏi mở cần vòng 2

| Mã | Chủ đề | Mô tả xung đột/câu hỏi | Đề xuất của BA (chờ phản biện chéo) |
| :--- | :--- | :--- | :--- |
| X-01 | BR-006 vs Epic E-19 | Kịch bản gốc khóa mở chi nhánh thứ 2 trong 180 ngày đầu, nhưng ARC-02 (nhà đầu tư) có thể muốn góp vốn để công ty **mở rộng**, không chỉ nhận cổ tức từ 1 quán duy nhất | Giữ BR-006 cho MVP; vốn góp trong 180 ngày đầu chỉ dùng để cải thiện vận hành/CapEx của quán hiện có, không dùng để mở chi nhánh — cần Chuyên gia Kinh tế xác nhận không làm giảm giá trị gameplay của ARC-02 |
| X-02 | US-038 (P2P Lending) vs RISK-M11 (giới hạn đầu cơ) | Cho vay ngang hàng bằng ngoại tệ (ví dụ vay JPY lãi thấp) có phải "nghĩa vụ thương mại thật" để được miễn trần vị thế ngoại tệ không? | Đề xuất: coi khoản vay ngoại tệ là nghĩa vụ thật (phải trả nợ gốc+lãi bằng đúng tiền đó), được miễn trần theo đúng nguyên tắc BR-020; cần Chuyên gia Kinh tế xác nhận không mở lỗ hổng "vay để đầu cơ" |
| X-03 | US-048 (Review) vs RISK-M03 (tài khoản phụ) | Trọng số review người chơi thật 5× là đòn bẩy mạnh — cùng lúc là mục tiêu tấn công của tài khoản phụ. Ngưỡng "đã từng mua hàng thật" đủ để chống gian lận không, hay cần thêm điều kiện thời gian tối thiểu giữa review liên tiếp của cùng 1 account tới cùng 1 store? | Đề xuất bổ sung: tối thiểu 24 giờ game giữa 2 review liên tiếp của cùng người review tới cùng 1 store — cần Tech Lead (AntiCheatSentinel) xác nhận khả thi |
| X-04 | US-044 (săn nhân sự) vs US-067 (profit-sharing) | Nếu Profit-Sharing quá mạnh, nhân sự gần như không bao giờ rời đi — làm mất hẳn tính năng cạnh tranh "săn đầu người" mà kịch bản gốc §7.3.2 coi là một đòn tấn công hợp lệ | Cần Chuyên gia Kinh tế chốt hệ số cụ thể để cân bằng: đủ để giảm rủi ro nhưng không triệt tiêu hoàn toàn cơ chế cạnh tranh |
| X-05 | Scope Map §2.2 (2 thị trường quốc gia) vs KPI-04 (tỷ lệ ký hợp đồng) | Với chỉ 2 thị trường quốc gia ở MVP, số lượng hợp đồng xuyên biên giới có đủ lớn để đo KPI-04 có ý nghĩa thống kê không, hay chỉ vài chục mẫu? | Đề xuất: tách KPI-04 thành 2 chỉ số phụ (hợp đồng nội địa vs xuyên biên giới), không gộp chung ở MVP — chờ Chuyên gia Kinh tế xác nhận ngưỡng mẫu tối thiểu |
| X-06 | BR-016 (quy tắc đấu giá) vs US-043 (quyền ưu tiên gia hạn) | Thứ tự xử lý: quyền ưu tiên gia hạn có áp dụng **trước** hay **sau** khi có giá thắng đấu giá? Nếu "sau", người thuê cũ có thể chờ xem giá thắng rồi mới quyết có khớp không — tạo lợi thế thông tin không công bằng cho người thuê cũ | Đề xuất: người thuê cũ phải đăng ký ý định sử dụng quyền ưu tiên **trước** khi đấu giá mở, và chỉ cần khớp giá thắng cuối cùng (không biết trước), giữ công bằng thông tin — cần Tech Lead xác nhận khả thi kỹ thuật |
| X-07 | US-018 (AI Director) vs US-068 (PM-Tương tác) | Nếu một biến cố thất bại do **cả AI Director lẫn người chơi khác** cùng gây ra trong cùng kỳ, Post-Mortem có tách được % đóng góp của từng nguồn không, hay sẽ chọn nguồn "nổi bật nhất" một cách tùy ý? | Đề xuất: Giảng viên và Chuyên gia Kinh tế cùng xác nhận một mô hình phân rã đóng góp (ví dụ Shapley value đơn giản hóa hoặc so sánh counterfactual tuần tự) — nếu quá phức tạp cho MVP, chấp nhận chọn nguồn chiếm ≥60% tác động làm nguyên nhân chính, ghi rõ giới hạn phương pháp |
| X-08 | US-059 (Landed Cost) vs US-045 (Liên minh thu mua) | Khi liên minh thu mua đặt hàng quốc tế chung, Landed Cost (bao gồm phí hải quan, bảo hiểm) được phân bổ cho từng thành viên theo khối lượng hay theo giá trị? Lựa chọn khác nhau tạo ra bài học khác nhau | Đề xuất: phân bổ theo khối lượng cho phần vận chuyển/hải quan (gắn với trọng lượng/thể tích thật), theo giá trị cho phí ngân hàng/bảo hiểm — cần Chuyên gia Kinh tế xác nhận đúng thực tế logistics |
| X-09 | Epic E-24 Nhượng quyền (Could) vs BR-006 (khóa 180 ngày) | Nhượng quyền có bị tính là "mở chi nhánh thứ 2" theo BR-006 không, vì về bản chất kinh tế bên nhận nhượng quyền là một company độc lập, không phải chi nhánh của bên nhượng quyền | Đề xuất: Nhượng quyền KHÔNG bị chặn bởi BR-006 vì là 2 company pháp lý riêng biệt, nhưng bên nhượng quyền (franchisor) phải tự đã vượt mốc 180 ngày của chính quán gốc trước khi được bán nhượng quyền — cần chủ dự án/Điều phối viên xác nhận vì đụng tới tinh thần "Giai đoạn Thử thách Sinh tồn Tối thiểu" của kịch bản gốc |
| X-10 | Brief #03 US-025 (không trộn ngôn ngữ) vs Thực thể UGC đa người chơi | Khi 2 người chơi dùng locale khác nhau giao dịch cùng 1 hợp đồng (US-026), điều khoản UGC tự do nhập (ví dụ mô tả điều kiện đặc biệt) hiển thị nguyên văn cho cả hai — nhưng cấu trúc trường cố định (nhãn, label) của form hợp đồng thì theo locale riêng của mỗi người xem. Có cần một cơ chế "đề xuất dịch máy tham khảo, không thay thế bản gốc" cho phần UGC quan trọng (điều khoản hợp đồng) để tránh hiểu nhầm giữa 2 bên nói 2 ngôn ngữ khác nhau? | Đề xuất: Could-have cho MVP — hiển thị nguyên văn UGC kèm nút "dịch tham khảo (không ràng buộc pháp lý)" dùng dịch máy; bản gốc luôn là bản ràng buộc. Cần chủ dự án xác nhận mức đầu tư cho tính năng này có xứng đáng ở MVP hay hoãn |
| X-11 | Epic E-37 vs chủ dự án (v1.10.3; B-6) | **O-1..O-11 của `06_doi_chieu_pho_song_dong.md` §5** chờ chủ dự án, mỗi điểm có mặc định đang hiệu lực (DEC-150): O-1 baseline 5.600 vs 3.500 đơn/tháng (giữ §18.1; trước VS1.7); O-2 hình dạng cuối tuần (tắt); O-3 persona theo buổi (ma trận hạt giống, IPF từ VS3); O-4 replay ngắn (lên VS3); O-5 kênh trực tiếp 4% (gộp dine-in); O-6 `PaymentTiming` (AtPickup/AfterDwell theo `FnbFormat`); O-7 màu `styles.css` (đổi giá trị 4 biến; trước VS1.4); O-8 mobile (đo VS2–VS4, cổng VS5); O-9 "vài chục khách" (60 là mục tiêu nội dung); O-10 sự cố thanh tra (loại); O-11 tên phố hư cấu nhẹ (chấp nhận) |
| X-12 | Avatar + 3 chế độ camera vs chủ dự án (v1.10.4; **O-12**, Brief #09 Phụ lục B) | **Cần chủ dự án xác nhận 3 điểm.** (a) **Diễn giải:** người chơi có avatar chủ quán; 3 chế độ camera — Tổng quan (hiện có), TPP, FPP/POV ("TTP" hiểu là TPP). Kịch bản gốc (`kich_ban_game.md` mục Góc nhìn) đã đòi "chuyển đổi giữa góc nhìn thứ nhất (đi khảo sát, **đứng quầy**, đàm phán) và góc nhìn thứ ba/trên cao". (b) **Có kéo avatar + TPP + FPP lên VS1 không?** (c) **Avatar có tác động kinh tế (đứng quầy phục vụ) hay chỉ trình diễn?** **Mặc định BA (DEC-150/151/155):** (a) đúng như trên; (b) **không** — VS1 giữ 1 camera Tổng quan, avatar + TPP + FPP ở **VS2.2**; (c) **chỉ trình diễn** (không ảnh hưởng mô phỏng/băm/Ledger). **Hệ quả nếu giữ mặc định:** chủ dự án thấy "phố sống" sớm nhất ở VS1.4 (Tổng quan), FPP/TPP đến cùng VS2 sau click khách và 2 camera; kịch bản gốc "đứng quầy phục vụ tay 10 khách đầu" **chưa** có ở MVP (avatar chỉ đứng cạnh quầy và xem); kiểm tra bất biến hash đơn giản (US-122). **Nếu kéo lên VS1:** VS1.4 (lần đầu nhìn thấy) **chậm hơn** vì thêm khối client (avatar controller, 3 camera rig, input desktop, va chạm với layout, LOD theo khoảng cách, chi tiết NPC/nội thất gần hơn hình khối nguyên thủy — DEC-154) — Tech Lead chưa ước lượng, phải đánh giá trước khi quyết; ngân sách VS1 của BR-051 (≤ 60 draw call/60k tam giác) phải thêm ngân sách riêng FPP/TPP (Designer chốt); `07_test_plan_vs1.md` phải thêm TC camera/avatar/bất biến và exit VS1 lùi; rủi ro say chuyển động buộc đưa US-121 AC1–AC3 vào VS1; VS1 mất tính "1 camera cố định". **Nếu avatar có tác động kinh tế:** đây là **tính năng khác hẳn**, cần Brief riêng — avatar thành thực thể Sim (đầu vào thời gian thực của người chơi vs tick 10 giây thực, tính tất định/replay, công suất quầy phụ thuộc người chơi); Economist phải mô hình hóa lại công suất `c_b`, Tech Lead đổi Sim Core; ngoài VS4. **Cần trả lời trước:** (b) trước khi Tech Lead bắt đầu VS1.4; (c) trước VS2.2 |
| X-13 | Tình huống ngẫu nhiên vs chủ dự án/Economist (v1.10.6; **O-13 điểm 1 đã đóng bằng DEC-164; O-14..O-20**, `06` §5) | **Mặc định BA đang hiệu lực (DEC-175):** O-14 "±30% của φ" áp lên **kỳ vọng** (không cắt cứng từng lần rút; cắt cứng chỉ 13,9% người chơi gặp "nên thuê" @30 ngày); O-15 giữ ν = 0,555 **không** giảm nhẹ tuần đầu cho tới khi playtest đo; O-16 giữ ngày cao điểm 1/12 và gọi là "sự kiện" có tên (**chủ dự án quyết**: sư phạm hay thực tế); O-17 thời tiết theo `Region`; O-18 phủ chỉ đo c = 1; O-19 `NewCompanyAnchor` TẮT; O-20 phủ bài học đo theo **ngày game**, tập lái có tua nhanh (US-125), online không tua (**chủ dự án quyết**: kỳ vọng thời gian chơi để gặp đủ bài học). **Hệ quả nếu giữ mặc định:** ngày thường vắng (≈ 54% nhu cầu oracle) ⇒ tuần đầu có thể chán/dòng tiền mỏng; ngày cao điểm (≈ 1/12) là thứ duy nhất làm bài học "nên thuê" xuất hiện được (không có nó ≈ 78% người chơi không bao giờ gặp, `01` §18.11.4); online: 21 ngày game trôi qua trong ≈ 50 giờ thực, nhưng người chơi chỉ **thấy** phần ngày có mặt (phiên 2 giờ ≈ 0,83 ngày game) ⇒ bài học "xảy ra" chưa chắc "đã thấy" — dạy cốt lõi ở tập lái (có tua nhanh) và đo "đã thấy" bằng telemetry | Xem bảng `06` §5 (cột "Mặc định / Hệ quả / Nếu đổi / Cần trả lời trước") |

---

*Hết tài liệu v1.5. Tổng số dòng nội dung chính (không gồm mục lục): phần 1–14 tương ứng đầy đủ yêu cầu đầu bài — **98 user story** (US-001..098: thêm US-084 Epic E-00 "Chọn Mô hình Kinh doanh", US-085..093 Epic E-35 "Retail/Tiện lợi", và US-094..098 Epic E-36 "Định dạng F&B & Kênh phục vụ"), **44 quy tắc nghiệp vụ** (BR-001..044, thêm BR-042/043 từ v1.4 và BR-044 hàng đợi bếp dùng chung từ v1.5), 10 luồng Mermaid, **49 thực thể dữ liệu** (+4 từ v1.4: `BusinessModel`, `Offering`, `CostComponent`, `CapacityUnit` — §7.4; +3 từ v1.5: `FnbFormat`, `OrderChannel`, `DeliveryPlatformProfile` — §7.5; `MenuItem`/`Recipe`/`Ingredient`/`Order.channel` giữ nguyên làm specialization/mở rộng tương thích), 6 wireframe màn hình quan trọng nhất, lộ trình **M0–M10** (M0-M6 giữ nguyên nội dung cũ, nay có thêm chiều sâu `FnbFormat`/`OrderChannel`; M7-M10 là mốc mới cho Retail/Dịch vụ cá nhân/E-commerce/SaaS), 5 phản biện thực chiến, Decision Log DEC-010..035 + DEC-040..087, REQ-ECO-06/REQ-TL-01 đã xác nhận, REQ-ECO-07 mở (xác minh địa lý thật), và 10 xung đột/câu hỏi mở vòng 2 (đã xử lý ở `05_cross_review_ba.md`). Thay đổi lớn nhất của v1.5: tích hợp Scope Change Brief #07 (`00g_brief_da_dang_fnb_va_giao_hang.md`) — thêm Epic E-36 với 5 `FnbFormat` mới (Quán lẩu/Quán nước-Cà phê/Quán ăn vặt/Quán cơm/Phở văn phòng, chọn 1 lần lúc thành lập, bất biến) và kênh phục vụ linh hoạt `OrderChannel` (Dine-in/Takeaway/Delivery, biến đổi theo từng đơn) với chi phí riêng cho giao hàng và hàng đợi bếp dùng chung (BR-044) — **là lựa chọn phụ bên trong F&B, không phải `BusinessModel` mới (DEC-087)**, không rút ngắn phạm vi F&B M0-M6 hay 4 ngành M7-M10 đã có.*

*Cập nhật v1.10 (Scope Change Brief #09 "Phố sống động"): tổng số hiện tại (sau bản vá v1.10.1, Phụ lục A) — **117 user story** (US-001..117, +19 của Epic E-37 US-099..117), **59 quy tắc nghiệp vụ** (BR-001..059, +13 BR-047..059), Decision Log thêm DEC-115..119, **57 thực thể dữ liệu** (+8: `Street`, `Lot`, `Storefront`, `PedestrianFlow`, `CustomerAgent`, `CustomerJourneyEvent`, `IncidentType`, `Incident` — §7.6), **38 Epic** (E-00..E-37), 9 mã sự cố INC-01..09 (5 Must), lát cắt dọc VS1..VS5 (Mục 11), Decision Log DEC-010..035 + DEC-040..087 + DEC-095..102 + **DEC-103..109**.*
