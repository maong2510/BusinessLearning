# BRIEF THAY ĐỔI PHẠM VI #04 — TRẦN VỐN KHỞI ĐIỂM, TÍN DỤNG THỰC CHIẾN & NHỊP THỜI GIAN

| | |
| :--- | :--- |
| **Tài liệu** | Scope Change Brief #04 — Capital Cap, Credit-Building & World Clock |
| **Phiên bản** | v1.0 |
| **Ngày** | 2026-11-18 |
| **Nguồn yêu cầu** | Chủ dự án |
| **Mức độ ảnh hưởng** | **Cao** — thay đổi Bước 2 (Cấu trúc Vốn) của kịch bản gốc, thay đổi đường cong khó năm đầu, thay đổi hằng số thời gian xuyên toàn bộ Simulation Core |
| **Trạng thái** | Đã chốt, bắt buộc tích hợp vào Phase 1 Vòng 1D |
| **Tài liệu liên quan** | `kich_ban_game.md` PHẦN 3 Bước 2 (Cấu trúc Vốn) và PHẦN 4.1 (Nhịp độ Thời gian) — hai phần này BỊ THAY THẾ bởi brief này |

---

## 1. Phát biểu yêu cầu gốc

> Về mặt tài sản: chỉ được **max vốn ban đầu là 1 tỷ VNĐ**. Ban đầu **không thể vay gì cả**. Sau khi phát triển có **uy tín** hoặc **tài sản mua bán thêm** thì mới có thể **vay tín chấp**, hoặc **vay thế chấp tài sản** — cơ bản sẽ giống cơ chế cho vay ngoài đời thật.
>
> Thời gian: **1 ngày ngoài đời thực = 6 ngày trong game.**

## 2. Diễn giải & Quyết định — TRẦN VỐN & TÍN DỤNG THỰC CHIẾN

### 2.1. Quyết định đã chốt

| Mã | Quyết định | Lý do |
| :--- | :--- | :--- |
| **DEC-050** | **Vốn khởi điểm tối đa 1.000.000.000 VNĐ** (quy đổi sang tiền tệ chức năng khác theo PPP, không theo tỷ giá danh nghĩa — xem §2.4), không phân biệt quốc gia bắt đầu | Thống nhất xuất phát điểm, đúng số đã có trong kịch bản gốc nhưng nay là TRẦN CỨNG, không có lựa chọn "vay thêm ngay" như PHẦN 3 Bước 2 gốc |
| **DEC-051** | **HỦY** tùy chọn "Sử dụng Đòn bẩy Nợ vay (Bank Debt) ngay từ đầu" ở Bước 2 kịch bản gốc. Ở ngày 0, người chơi chỉ có 2 lựa chọn tài trợ: **Bootstrap (100% vốn tự có)** hoặc **Gọi vốn Cổ phần (Equity Crowdfunding/Angel — tức ARC-02)** | Phản ánh thực tế: ngân hàng không cho vay doanh nghiệp mới chưa có lịch sử hoạt động |
| **DEC-052** | Vay tín chấp (unsecured/`CreditScore`-based) và vay thế chấp (secured/`Collateral`-based) chỉ mở khi đạt **một trong hai điều kiện**: (a) đủ lịch sử uy tín tối thiểu, hoặc (b) sở hữu tài sản đủ điều kiện làm thế chấp | Đây chính là 2 "sản phẩm vay" khác hẳn nhau về rủi ro và lãi suất — game phải dạy sự khác biệt này |
| **DEC-053** | Hệ thống **CreditScore** (đã có trong Data Dictionary từ Brief #01) chính thức trở thành **cổng mở khóa vay tín chấp**, không chỉ là chỉ số xã hội. Tích lũy từ: số kỳ trả nợ nhà cung cấp đúng hạn, số tháng liên tiếp dòng tiền dương, không có vụ vỡ nợ/phá sản trước đó, tuổi doanh nghiệp (tối thiểu N tháng game) | Đúng mô hình "credit bureau" ngoài đời: lịch sử trả nợ là dữ liệu chính |
| **DEC-054** | Vay thế chấp mở ngay khi người chơi sở hữu **tài sản đủ điều kiện** (bất động sản mua đứt theo Brief #01 §3.1.7, thiết bị đã khấu hao thấp, cổ phần công ty khác nắm giữ) — **không cần** chờ đủ uy tín nếu có tài sản | Hai con đường độc lập tới cùng đích: "có gì để ngân hàng tin" |
| **DEC-055** | Hạn mức vay = `min(f(CreditScore), LTV × Giá trị tài sản thế chấp)`, lãi suất vay tín chấp > lãi suất vay thế chấp cùng kỳ hạn (phản ánh rủi ro không có tài sản bảo đảm) | Chuẩn tài chính thực tế: tín chấp luôn đắt hơn thế chấp |

### 2.2. Ba giai đoạn tiếp cận vốn vay (Credit Journey) — bắt buộc đưa vào Learning Design

| Giai đoạn | Mốc mở khóa `[GIA DINH]` | Sản phẩm vay khả dụng | Bài học |
| :--- | :--- | :--- | :--- |
| **G0 — Khởi nghiệp trắng tay** | Ngày 0 | Không có. Chỉ Bootstrap hoặc Equity | "Không ai cho người lạ vay tiền" — chi phí vốn cổ phần (mất quyền kiểm soát) là cái giá của việc không có lịch sử |
| **G1 — Xây uy tín** | Sau ~3 tháng game có dòng tiền dương liên tục + trả nợ nhà cung cấp đúng hạn 100% | **Vay tín chấp hạn mức nhỏ** (ví dụ ≤ 20% vốn khởi điểm), lãi suất cao | Uy tín là tài sản vô hình có giá trị tài chính thật — trả chậm 1 lần có thể đóng cửa con đường này nhiều tháng |
| **G2 — Có tài sản** | Khi mua đứt mặt bằng/thiết bị lớn, hoặc nắm cổ phần công ty khác | **Vay thế chấp hạn mức lớn** (theo LTV), lãi suất thấp hơn tín chấp | Tài sản hữu hình mở ra chi phí vốn rẻ hơn — nhưng rủi ro mất tài sản nếu vỡ nợ |

> Lưu ý quan trọng cho Giảng viên: đây là **thay đổi lớn nhất về nhịp độ khó của 3 tháng đầu game**. Trong kịch bản gốc, người chơi có thể vay ngay 50% tổng vốn đầu tư — nay với DEC-050/051, **3 tháng đầu buộc phải sống bằng đúng 1 tỷ (hoặc ít hơn, sau khi chia sẻ cổ phần)**, không có phao cứu sinh vay nợ. Đây làm Giai đoạn Sinh tồn Tối thiểu (PHẦN 4.2 kịch bản gốc) khắc nghiệt hơn đáng kể — cần đối chiếu lại với "Cash Runway" và ngưỡng phá sản đã tính ở Economic Model Spec.

### 2.3. Tác động lên các cơ chế đã thiết kế

| Hệ thống đã có | Tác động |
| :--- | :--- |
| Bước 2 Pre-Launch Setup (US viết ở Vòng 1C) | Phải sửa: bỏ lựa chọn "Bank Debt ngay đầu game" khỏi màn Cấu trúc Vốn, thêm trạng thái "khóa" có tooltip giải thích điều kiện mở |
| `CreditScore`/`ReputationScore` (Data Dictionary) | Từ "chỉ số xã hội" nâng cấp thành **điều kiện unlock chức năng** — cần business rule rõ ràng, không chỉ hiển thị |
| Cash Runway & ngưỡng phá sản (Economic Model Spec) | Phải tính lại: không còn "vay nóng lãi suất cao" như cứu cánh ở PHẦN 4.4 Bước 1 kịch bản gốc nếu người chơi chưa đủ điều kiện G1/G2 — cứu cánh duy nhất ở G0 là bán tháo tài sản hoặc gọi thêm cổ phần khẩn cấp |
| ARC-05 (chủ nợ cho vay ngang hàng — Brief #01) | Trở nên QUAN TRỌNG HƠN ở giai đoạn G0: người chơi mới có thể vẫn vay được từ NGƯỜI CHƠI KHÁC (không phải ngân hàng NPC) nếu thuyết phục được, với lãi suất/điều kiện do 2 bên tự thỏa thuận — đây là lối thoát hợp lý duy nhất ngoài equity ở G0 |
| Vay nóng (PHẦN 4.4.1 kịch bản gốc, "7 ngày ân hạn") | Chỉ khả dụng nếu người chơi đã ở G1/G2, hoặc phải vay ngang hàng từ người chơi khác (ARC-05) ở G0 |

## 3. Diễn giải & Quyết định — NHỊP THỜI GIAN

### 3.1. Vấn đề cần làm rõ trước

Dự án hiện có **hai phát biểu nhịp thời gian khác nhau** cần hợp nhất:
- Kịch bản gốc PHẦN 4.1: *"1 giờ ngoài đời thực tương đương 1 ngày trong game"* → 1 ngày thực = 24 ngày game.
- Điều lệ đội ngũ (`docs/00_dieu_le_doi_ngu.md`) đã chốt ở Vòng 1: *"1 tick = 1 phút game; 1 ngày game = 1440 tick; 1 ngày game ≈ 12 phút thực ở tốc độ 1x"* → 1 ngày thực (nếu chơi liên tục ở 1x) = 120 ngày game.

Chủ dự án nay chốt tỷ lệ thứ ba, THAY THẾ CẢ HAI:

### 3.2. Quyết định đã chốt

| Mã | Quyết định | Tính toán |
| :--- | :--- | :--- |
| **DEC-056** | **Đồng hồ thế giới chia sẻ (Shard World Clock): 1 ngày ngoài đời thực = 6 ngày trong game**, áp dụng cho shard online (chế độ chính) | $1$ ngày game $= 24/6 = 4$ giờ thực $= 240$ phút thực |
| **DEC-057** | Với tick 1 phút game đã chốt (1440 tick/ngày game), **tốc độ tick mặc định của world clock** = 1440 tick / 240 phút thực = **6 tick game mỗi 1 phút thực**, tức **1 tick = 10 giây thực** | Đây là tốc độ "nền" chạy xuyên suốt shard, độc lập với việc người chơi có đang mở game hay không |
| **DEC-058** | **Chế độ tập lái (DEC-012)** vẫn giữ tốc độ tùy chỉnh của người chơi (Tạm dừng / 1x / 4x) như đã thiết kế ở PHẦN 4.1 kịch bản gốc cho single-player — KHÔNG áp dụng tỷ lệ 1:6 cho chế độ này, vì đây là luyện tập cá nhân không cần đồng bộ ai khác | Giữ tính linh hoạt học tập đã thiết kế, tách biệt khỏi nhịp shard |
| **DEC-059** | Mốc 6 tháng game (Giai đoạn Sinh tồn Tối thiểu) ở nhịp shard mới = $6 \times 30 = 180$ ngày game $= 30$ ngày thực liên tục (nếu world clock chạy 24/7) | Thời lượng "mùa chơi" (season) thực tế hợp lý — khoảng 1 tháng thực cho 1 chu kỳ thử thách sinh tồn, phù hợp nhịp vận hành game thương mại |
| **DEC-060** | Một năm game (360 ngày) = 60 ngày thực | Dùng để tính lộ trình dài hạn, mốc nhượng quyền, vòng đời hợp đồng dài hạn |

### 3.3. Hệ quả cần tính lại

| Hạng mục đã thiết kế | Việc cần làm |
| :--- | :--- |
| Mọi tham số "theo ngày" trong Economic Model Spec (DIO/DSO/DPO, CCC, lãi suất ngày) | Không đổi đơn vị (vẫn tính bằng ngày GAME) — nhưng cần ghi rõ quy đổi sang thời gian THỰC khi hiển thị cho người chơi để họ cảm nhận được, ví dụ "nhà cung cấp cho nợ 20 ngày (game) ≈ 3,3 giờ thực" |
| Vận hành offline theo SOP (DEC-014, Brief #01) | Tính lại ngân sách mô phỏng nền: nếu người chơi offline 8 giờ thực = 48 ngày game trôi qua — đây là khoảng thời gian RẤT LỚN, cần xác nhận lại với Tech Lead rằng OfflineSimulationSystem (M-40/M-41) xử lý được biên độ này mà không cần tick từng phút game (phải dùng fast-forward/thống kê tổng hợp, không replay chi tiết) |
| Khung giờ vàng CBD 07:00-09:00 & 11:30-13:30 (kịch bản gốc PHẦN 2.1) | Một khung giờ vàng (ví dụ 2 giờ game) chỉ kéo dài 2 giờ game $\times$ (240 phút thực / 1440 phút game) $\approx$ **20 phút thực** — xác nhận lại với Designer/Tech Lead rằng độ dài này đủ để người chơi phản ứng (xếp ca, điều chỉnh giá) trong thực tế |
| Hợp đồng/khoản vay có kỳ hạn theo tháng/năm game | Giờ quy đổi rất ngắn theo thời gian thực (1 tháng game ≈ 5 ngày thực) — cảnh báo rủi ro "hợp đồng dài hạn trong game lại đến hạn rất nhanh ngoài đời", cần UI nhắc hạn rõ ràng |
| Biến động tỷ giá (Brief #02, random walk theo ngày game) | Biên độ/ngày đã thiết kế theo ngày GAME — xác nhận Economist không cần đổi tham số, chỉ Tech Lead cần đổi tốc độ tick thực thi |

## 4. Nhiệm vụ Vòng 1D cho từng vai trò

| Vai trò | Việc cần làm |
| :--- | :--- |
| **Chuyên gia Kinh tế** | Thiết kế công thức CreditScore (biến số đầu vào, ngưỡng mở G1), công thức hạn mức/lãi suất vay tín chấp vs thế chấp (LTV, risk premium), tính lại Cash Runway và đường cong lợi nhuận tháng 1-6 KHÔNG còn có "vay ngay 50%" làm phao, xác nhận vay ngang hàng (ARC-05) là lối thoát hợp lệ duy nhất ở G0, và xác nhận lại biên độ tỷ giá/sự kiện ngẫu nhiên không cần đổi theo DEC-056..060 |
| **Giảng viên** | Thiết kế LO mới cho "xây dựng tín dụng" (credit building) như một kỹ năng khởi nghiệp thật; Post-Mortem mẫu cho người chơi phá sản vì thiếu phao vay ở G0; cảnh báo quá tải vì 3 tháng đầu nay khó hơn — cần đánh giá lại đường cong "thất bại có kiểm soát"; dạy sự khác biệt lãi suất tín chấp vs thế chấp bằng 3 lớp giải thích; đánh giá tác động tâm lý của nhịp thời gian mới (hạn hợp đồng đến rất nhanh theo giờ thực) lên trải nghiệm học tập |
| **Senior BA** | Viết lại hoàn toàn Epic/Feature "Cấu trúc Vốn" (Bước 2) theo DEC-050..055: bỏ bank debt ngày 0, thêm luồng mở khóa G0→G1→G2, thêm user story cho vay tín chấp/thế chấp có AC đo được theo CreditScore/Collateral; cập nhật Business Rules (BR mới) cho điều kiện mở khóa vay; cập nhật toàn bộ mốc thời gian trong user story/AC đang viết theo ngày/giờ game sang có chú thích quy đổi giờ thực theo DEC-056/057 |
| **Tech Lead** | Đổi hằng số tick: `TICKS_PER_GAME_DAY` giữ 1440 nhưng `REAL_SECONDS_PER_TICK` đổi thành 10s (DEC-057); đánh giá lại OfflineSimulationSystem với biên độ offline dài (hàng chục ngày game/lần online lại) — cần chế độ fast-forward tổng hợp thống kê, không tick chi tiết; thiết kế schema CreditScore làm gate thật ở LoanSystem (M-xx) không chỉ là số hiển thị; đảm bảo LedgerSystem có AccountType cho Collateral/LTV; xác nhận lại ngân sách hạ tầng theo nhịp tick mới (6x nhanh hơn so với giả định "12 phút thực/ngày game" cũ — cần tính lại CPU/tick) |

## 5. Tác động lên mốc phát hành

| Mốc | Điều chỉnh |
| :--- | :--- |
| M0–M1 | World Clock chạy đúng tỷ lệ 1:6 ngay từ đầu (đổi hằng số sớm, không migrate sau); Bước 2 Cấu trúc Vốn chỉ có Bootstrap/Equity |
| M2 | CreditScore tích lũy được nhưng CHƯA mở khóa vay (cần đủ ~3 tháng game = 90 ngày game ≈ 15 ngày thực tích lũy dữ liệu) |
| M3 | Mở khóa vay tín chấp (G1) cho người chơi đủ điều kiện; vay ngang hàng giữa người chơi (ARC-05) hoạt động song song từ sớm hơn (M3 theo Brief #01) |
| M4 | Mở khóa vay thế chấp (G2) khi có tài sản/cổ phần đủ điều kiện |
| M5–M6 | Cân bằng lại toàn bộ đường cong khó theo dữ liệu playtest thật (vì đây là thay đổi lớn nhất tới độ khó 3 tháng đầu) |
