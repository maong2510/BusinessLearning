# LEARNING DESIGN SPEC — CAPITAL PULSE 3D (Phase 1 / MVP)

| Mục | Nội dung |
| :--- | :--- |
| **Tài liệu** | Learning Design Spec — Bản thiết kế giáo dục (Instructional Design Specification) |
| **Dự án** | CAPITAL PULSE 3D — Dòng tiền sinh tử |
| **Phiên bản** | **v0.8.2** |
| **Chủ sở hữu** | Giảng viên Kinh tế / Instructional Designer |
| **Ngày** | 2026-11-20 |
| **Trạng thái** | Draft — Phase 1 Vòng 1I (tích hợp Scope Change Brief #09 "Phố sống động") |
| **Tài liệu nguồn** | `kich_ban_game.md` (Game Vision Document) — chỉ đọc, không sửa |
| **Brief ràng buộc** | `00a_brief_the_gioi_online.md` v1.0 (Scope Change #01); `00b_brief_da_tien_te.md` v1.0 (Scope Change #02); `00c_brief_ngon_ngu.md` v1.0 (Scope Change #03); `00d_brief_von_va_thoi_gian.md` v1.0 (Scope Change #04); `00f_brief_da_mo_hinh_kinh_doanh.md` v1.0 (Scope Change #06); `00g_brief_da_dang_fnb_va_giao_hang.md` v1.0 (Scope Change #07); `00i_brief_pho_song_dong.md` (Scope Change #09, DEC-103..109) — tất cả đã chốt, bắt buộc tuân thủ |
| **Tài liệu liên quan** | `01_economic_model_spec.md` v0.4, `04_technical_architecture_spec.md`, spec của BA — đối chiếu ở Vòng 2; `05_cross_review_lecturer.md` v1.0 — nguồn quyết định của bản v0.4 |

---

## CHANGELOG v0.8.2

**Nguyên nhân:** Phụ lục B của Brief #09 (2026-11-23; DEC-151..156): người chơi có avatar, chuyển được góc nhìn thứ nhất (FPP) ↔ thứ ba (TPP) ↔ camera Tổng quan. Bổ sung **§30.11 mới**: mỗi góc nhìn dạy/che gì, cách khuyến khích chuyển góc để kiểm chứng giả thuyết (không bắt buộc), chống bỏ lỡ sự cố khi ở FPP/TPP (tín hiệu ngoại vi, L0–L3 cho FPP), nhận thức và say chuyển động (giảm chuyển động), LO-98…LO-100, KN-57, T-30E, SA-30g…k, yêu cầu gửi Designer/BA/Tech Lead; ghi **DEC-123** (dải dự phòng Giảng viên). §31 thêm dòng #43–46. Các mục khác không đổi.

---

## CHANGELOG v0.8.1

**Nguyên nhân:** vòng đối chiếu của BA (`06_doi_chieu_pho_song_dong.md` §2, §3, §6.2) và Phụ lục A của Brief #09 (đồng hồ ngày–đêm; DEC-115..122). Thay đổi: (1) mã sự cố `INC-L01..08` → `INC-01..09` canonical, hàng §30.4.1 sắp lại theo mã mới, thêm cột "LO đã duyệt" (INC-01..08 = Có; INC-09 = chưa duyệt); (2) bậc `S0..S5` → `U0..U5` trong §30–§31; (3) §30.4.2 thêm hai dòng loại ("Thanh tra đến", INC-09), §30.6.3 nêu Director tối thiểu cho VS1 và thẻ sự cố "pull", §30.7.1 ghi rõ INC-02 trước INC-03, §30.9 đánh dấu telemetry tối thiểu VS1 và ý kiến về O-4; (4) **§30.10 mới**: học theo buổi trong ngày (LO-93…LO-97, KN-54…KN-56, T-30D, SA-30f), dùng đồng hồ/ánh sáng như tín hiệu quan sát trong vòng O-H-T-X; (5) §31 thêm dòng #39–42. Không dùng DEC mới (dải 123–126 dự phòng vẫn trống). §0–§29 không đổi.

---

## CHANGELOG v0.8

**Nguyên nhân:** Scope Change Brief #09 (`00i_brief_pho_song_dong.md`) chuyển trải nghiệm cốt lõi từ "nhập số rồi xem bảng" sang **quan sát một nền kinh tế đang sống** (khách đi lại, vào quán, gọi món, thanh toán, sự cố, cả dãy phố; DEC-103..109). Mục 4 của brief giao Giảng viên: mỗi sự cố dạy điều gì, cách người chơi tự rút ra bài học khi quan sát (không popup giảng giải), chống quá tải nhận thức khi màn hình đầy người, thứ tự mở khóa sự cố theo trình độ. Bổ sung **§30 (mới)**; phụ lục kiểm tra dời từ §30 → **§31**, thêm dòng kiểm tra #33–38. §0–§29 **giữ nguyên nội dung** (chỉ sửa hai tham chiếu chéo "§30" → "§31" trong §29.5 và §29.7).

| Mục mới | Nội dung | Brief nguồn |
| :--- | :--- | :--- |
| **§30** | Học qua quan sát: vòng Quan sát→Giả thuyết→Thử đòn bẩy→Xác nhận bằng số; LO-85…LO-92; danh mục 8 sự cố giáo dục (loại 3 / sửa 3 mục so với khung của Brief #09); KN-48…KN-53 (3 lớp); chống quá tải khi đông người (4 lớp thông tin, chế độ tập trung, trần sự cố đồng thời, bật/tắt lớp); thứ tự mở khóa theo bậc U0–U5 và quy tắc "một nguyên nhân – một lần gọi tên" với Thẻ Lệch Kênh/Thẻ Phân bổ Bếp; 3 tình huống đo transfer | Brief #09 |

**Lưu ý phối hợp:** mã sự cố trong §30 đã chuyển sang danh mục canonical **INC-01…INC-09** theo `06_doi_chieu_pho_song_dong.md` §2 (mỗi mã tạm `INC-L0x` cũ chỉ còn xuất hiện một lần, ở bảng §30.4.1, dạng "≙ INC-L0x"). Bậc mở khóa giáo dục đổi tên **U0…U5** (không nhầm với lát cắt sản phẩm VS1..VS5 và bước kỹ thuật VS1.1..VS4.1). Sự cố mới do bất kỳ vai trò nào đề xuất vẫn phải qua bài kiểm tra DEC-106 ở §30.4.3.

---

## CHANGELOG v0.7

**Nguyên nhân:** Scope Change Brief #07 (`00g_brief_da_dang_fnb_va_giao_hang.md`) thêm 5 định dạng F&B (Quán lẩu, Quán nước/Cà phê, Quán ăn vặt, Quán cơm, Phở văn phòng) và kênh phục vụ linh hoạt (Dine-in/Takeaway/Delivery) với chi phí riêng cho giao hàng, dùng chung hàng đợi bếp giữa các kênh. Mục 5 của brief giao Giảng viên: mục tiêu học tập về "kênh phân phối thay đổi biên lợi nhuận", thiết kế hệ quả gameplay cho Quán lẩu nếu đẩy tỷ trọng giao hàng quá cao, bài học đánh đổi công suất bếp dùng chung (nối với KN-41/§28), và bài học chính sách "ai chịu phí ship" (nối với CAC/LTV đã dạy ở KN-11/12/13). Bổ sung **§29 (mới)**; phụ lục kiểm tra cuối tài liệu dời từ §29 → **§30**, bổ sung dòng kiểm tra #29–32. §0–§28 **giữ nguyên, không sửa**.

**Nguyên nhân v0.6 (giữ lại để tham chiếu):** Scope Change Brief #06 (`00f_brief_da_mo_hinh_kinh_doanh.md`) tổng quát hóa toàn bộ mô phỏng từ "game về quán cà phê" thành nền tảng đa ngành (F&B, Retail, Dịch vụ cá nhân, Tech/SaaS, E-commerce), với 3 nhóm Economic Profile riêng (Margin-based/Capacity-based/Burn-based — DEC-072). Mục 6 của brief giao Giảng viên: mục tiêu học tập cho 2 nhóm mới (Capacity-based, Burn-based) và thiết kế chống nhầm lẫn trực giác khi người chơi mở công ty ở ngành khác.

| Mục mới | Nội dung | Brief nguồn |
| :--- | :--- | :--- |
| **§28** | Giáo dục đa mô hình kinh doanh: LO-73…LO-80 cho nhóm Capacity-based và Burn-based, cơ chế chống nhầm lẫn trực giác (reorientation prompt + mini-quiz cổng + thuật ngữ cảnh báo riêng theo ngành), 4 khái niệm mới (KN-41…44: Utilization Rate, MRR, Runway SaaS, Churn Rate) với 3 lớp giải thích, 1 Post-Mortem mẫu hoàn chỉnh (startup SaaS đốt tiền nhanh hơn kế hoạch → thất bại thật, không phải lỗ có chủ đích lành mạnh), 2 rubric năng lực mới (NL-11 Tư duy Công suất, NL-12 Tư duy Vốn mạo hiểm/Burn), và xác nhận thứ tự học đề xuất giữa các mô hình kinh doanh | Brief #06 |

Phụ lục kiểm tra cuối tài liệu (trước đây đánh số §28) được dời xuống **§29** để §28 có vị trí liền mạch trước phần kiểm tra cuối; §29 cũng được bổ sung dòng kiểm tra mới (#23–28) cho §28. §0–§27 **giữ nguyên, không sửa**.

---

## CHANGELOG v0.5

**Nguyên nhân:** Scope Change Brief #04 (`00d_brief_von_va_thoi_gian.md`) chốt trần vốn khởi điểm 1 tỷ VNĐ không có vay ngân hàng ngày 0 (DEC-050/051), hai lộ trình vay tín chấp/thế chấp theo giai đoạn G0→G1→G2 (DEC-052…055), và nhịp thời gian mới 1 ngày thực = 6 ngày game (DEC-056…060). Cả hai thay đổi đều có tác động sư phạm trực tiếp, giao nhiệm vụ cho Giảng viên ở Mục 4 của brief.

| Mục mới | Nội dung | Brief nguồn |
| :--- | :--- | :--- |
| **§27** | Giáo dục xây dựng tín dụng & nhịp thời gian mới: LO-69…LO-72, 4 khái niệm mới (KN-37…40) với 3 lớp giải thích, 1 Post-Mortem mẫu hoàn chỉnh (phá sản ở G0 vì bỏ qua phương án tài trợ hợp lệ), đánh giá lại đường cong "thất bại có kiểm soát" 3 tháng đầu, đánh giá tác động tâm lý của nhịp thời gian 1:6 kèm đề xuất UI/gia hạn phản xạ | Brief #04 |

Phụ lục kiểm tra cuối tài liệu (trước đây đánh số §27) được dời xuống **§28** để §27 có vị trí liền mạch trước phần kiểm tra cuối; §28 cũng được bổ sung 5 dòng kiểm tra mới (#23–27) cho §27. §0–§26 **giữ nguyên, không sửa**.

---

## CHANGELOG v0.4

**Nguyên nhân:** Vòng 2 (Cross-Review) đã chốt 6 quyết định cần đưa vào nội dung chính của tài liệu này — xem `05_cross_review_lecturer.md`. Bản v0.4 áp dụng các quyết định đó, không mở thêm phạm vi mới.

| Mục thay đổi | Nội dung | Nguồn quyết định |
| :--- | :--- | :--- |
| **§6.2bis** (mới) | Khuôn mẫu kỹ thuật chuẩn PostMortemRM/FormulaStepRM (khóa + Args + bảng vi/en) — áp dụng cho MỌI Post-Mortem trong tài liệu, không chỉ ví dụ minh họa | Cross-Review Mục 1 |
| **§19.2** | Thêm câu xác nhận chính thức: X-07 đã đóng bằng mô hình counterfactual tuần tự N1–N4, không dùng Shapley; bổ sung yêu cầu trình bày bằng waterfall chart + câu kết luận ngôn ngữ đơn giản | Cross-Review Mục 2 |
| **§17.4** | Thêm **TRAP-19 — "Mơ hồ xuyên ngôn ngữ"** vào Thư viện điều khoản bẫy (19 bẫy) | Cross-Review Mục 3 |
| **§17.5** | Nâng cảnh báo tĩnh xuyên locale cho hợp đồng UGC lên **Must-have**, thêm microcopy cảnh báo thứ 5 | Cross-Review Mục 3 |
| **§18.6** (mới) | Due Diligence Sandbox — đề xuất mở rộng epic nhỏ, mô tả đủ chi tiết để BA viết user story | Cross-Review Mục 4 |
| **§25.6** | Thêm dòng xác nhận: sản lượng tham chiếu Nhật Bản đã được Chuyên gia Kinh tế giải quyết ở `01_economic_model_spec.md` v0.4 — không còn là xung đột mở | Cross-Review Mục 6(b) |
| **§26.4** | Thay bảng ưu tiên mơ hồ bằng **"Cam kết dịch thuật trước M2"** — xếp hạng cứng 5 khối, có khối 4 (trap clauses) đẩy sớm hơn mốc cũ | Cross-Review Mục 5 |

---

## CHANGELOG v0.3

**Nguyên nhân:** Scope Change Brief #02 (`00b_brief_da_tien_te.md`) và Brief #03 (`00c_brief_ngon_ngu.md`), cả hai chốt cùng lúc và bắt buộc tích hợp vào Phase 1 Vòng 1C. Brief #02 mở một trụ cột giáo dục mới (rủi ro tỷ giá, tài chính đa quốc gia) chồng lên thế giới chia sẻ đã có ở v0.2. Brief #03 không thêm khái niệm kinh tế mới nhưng đặt ra yêu cầu sư phạm: mọi nội dung đã viết bằng tiếng Việt phải có đường đi rõ ràng sang tiếng Anh.

| Mục mới | Nội dung | Brief nguồn |
| :--- | :--- | :--- |
| **§25** | Giáo dục rủi ro tỷ giá & tài chính đa quốc gia: LO-63…LO-68, 6 khái niệm mới (KN-31…KN-36) với 3 lớp giải thích, thứ tự mở khóa theo M2–M6, 1 Post-Mortem mẫu hoàn chỉnh (nhập khẩu từ Nhật lỗ tỷ giá), cảnh báo quá tải nhận thức 3 tầng, rubric NL-10 | Brief #02 |
| **§26** | Thiết kế song ngữ VI/EN: nguyên tắc tương đương sư phạm, 5 mẫu song ngữ chuẩn, quy tắc giữ thuật ngữ viết tắt (DEC-035), danh sách nợ dịch thuật, hệ quả của việc ngôn ngữ UI độc lập với quốc gia kinh doanh | Brief #03 |

Phần A (§0–§14) và Phần B (§15–§24) của v0.2 **giữ nguyên, không sửa**. §25–§26 chỉ bổ sung. Phụ lục kiểm tra cuối tài liệu (trước đây đánh số §14) được dời xuống **§27** để §25–§26 có vị trí liền mạch trước phần kiểm tra cuối — số thứ tự nội bộ của §14 (Phần A) không đổi, chỉ có khối Phụ lục ở cuối file được đánh lại số.

> **Lưu ý đọc tài liệu (cập nhật):** §0–§14 = Phần A (vận hành một quán). §15–§24 = Phần B (thế giới chia sẻ). §25–§26 = **Phần C — Đa tiền tệ & Đa ngôn ngữ (v0.3)**, bổ sung cho cả Phần A và Phần B, không phủ định. §27 = Phụ lục kiểm tra cuối cùng.

---

## CHANGELOG v0.2

**Nguyên nhân:** Scope Change Brief #01 (`00a_brief_the_gioi_online.md`) huỷ DEC-001 (chơi đơn) và chốt DEC-010…DEC-014: game là **online, server-authoritative, multiplayer-first**; MVP là **1 thế giới chia sẻ (shard) cho 1 quận, 24–60 người chơi đồng thời**; chơi đơn chỉ còn là **chế độ tập lái** với NPC đóng thế. Người chơi khác trở thành **nguồn gốc của phần lớn biến cố kinh tế**, không phải nội dung trang trí.

### Những gì đã thay đổi so với v0.1

| Mục | Thay đổi | Lý do |
| :--- | :--- | :--- |
| §0.1 Phạm vi | **Viết lại toàn bộ** — từ "chơi đơn, 1 cửa hàng" sang "shard chia sẻ 1 quận, 24–60 người chơi, 7 vị thế" | DEC-010, DEC-011 |
| §0.2 Ngân sách thời gian | Thêm ràng buộc **thời gian đồng bộ toàn shard** và vận hành offline theo SOP | DEC-014, RISK-M01, RISK-M02 |
| §0.3 Nguyên lý sư phạm | Thêm 3 nguyên lý xã hội: học qua quan sát (Bandura), học bắc giàn trong vùng phát triển gần (Vygotsky ZPD), tập nghề nhận thức (cognitive apprenticeship) | Người chơi khác là nguồn học chính |
| §1 Persona | Giữ 4 persona, **thêm §1.4** về persona theo vị thế và persona "người mới vào shard đã đông" | ARC-01…ARC-07, RISK-M05 |
| §2 Learning Objectives | Giữ LO-01…LO-28 (vẫn đúng cho ARC-01), **thêm LO-29…LO-62** ở §16 | Nhiệm vụ Vòng 1B #1 |
| §8 Rubric | Giữ NL-1…NL-6, **thêm NL-7 Đàm phán & Hợp đồng, NL-8 Thẩm định & Rủi ro đối tác, NL-9 Đạo đức & Tuân thủ** (§16.8) | Nhiệm vụ #2, #3, #5 |
| §9 Classroom Mode | **Mở rộng ở §23** cho shard riêng của lớp và phân vai theo chuỗi giá trị | Nhiệm vụ #8 |
| §6 Post-Mortem | Khung 6 phần giữ nguyên, **thêm phần 3b "Phân rã nguyên nhân"** và loại PM thứ tư (PM-Tương tác) ở §19 | Nhiệm vụ #4 |
| §7 Tải nhận thức | Trần chỉ số giữ nguyên; **thêm §22.5** chống quá tải do nhiều đòn cạnh tranh cùng lúc | RISK-M05, RISK-M07 |
| §12 Telemetry & UI | **Thêm §24** với 12 event mới (T-21…T-32) và 12 thành phần UI mới (U-19…U-30) | Mọi nhiệm vụ Vòng 1B |
| §13 Xung đột | **Thêm X-18…X-31** | Vòng 2 |

### Những gì được THÊM MỚI (Phần B của tài liệu)

| Mục mới | Nội dung | Nhiệm vụ Vòng 1B |
| :--- | :--- | :--- |
| **§15** | Điều chỉnh giả định sư phạm cho thế giới chia sẻ; 13 khái niệm mới (KN-18…KN-30) và lộ trình mở khóa theo milestone M3–M6 | Nền tảng |
| **§16** | 34 mục tiêu học tập mới cho 6 vị thế ngoài chủ quán + 3 nhóm năng lực mới và rubric 4 mức | #1 |
| **§17** | Dạy đàm phán & đọc hợp đồng: lộ trình 6 bậc, 18 điều khoản bẫy, thiết kế cảnh báo không chặn | #2 |
| **§18** | Dạy due diligence: checklist 7 khối, 10 thủ thuật làm đẹp số liệu, bài học khi tin người sai | #3 |
| **§19** | Post-Mortem cho thất bại do người chơi khác + 2 ví dụ hoàn chỉnh (bị phá giá; góp vốn thua lỗ) | #4 |
| **§20** | Đạo đức kinh doanh: 3 vùng hành vi, thông đồng giá, review bẩn và phản đòn bằng tuân thủ, uy tín là tài sản | #5 |
| **§21** | Học tập xã hội: cố vấn, nhượng quyền kèm SOP, 5 bảng xếp hạng theo chất lượng quyết định, quan sát quán người khác | #6 |
| **§22** | Bảo vệ người mới: thang 4 bậc tiếp xúc, cổng năng lực ra thế giới chia sẻ, trợ lực ở mức vốn | #7 |
| **§23** | Classroom Mode online: shard của lớp, phân vai chuỗi giá trị, chấm theo chất lượng hợp đồng | #8 |
| **§24** | Telemetry và UI bổ sung cho online | Hỗ trợ BA/Tech Lead |

> **Lưu ý đọc tài liệu:** §0–§14 là **Phần A — Vận hành một quán (ARC-01)**, vẫn là xương sống giáo dục và vẫn áp dụng nguyên vẹn. §15–§24 là **Phần B — Thế giới chia sẻ**, chỉ bổ sung, không phủ định Phần A. Khi hai phần xung đột, Phần B thắng và xung đột đã được ghi vào §13.

---

## 0. PHẠM VI & GIẢ ĐỊNH ÁP DỤNG CHO TOÀN BỘ TÀI LIỆU

### 0.1. Phạm vi MVP Phase 1 (ràng buộc cứng)

| Thuộc tính | Giá trị MVP |
| :--- | :--- |
| Chế độ chơi | **Online, server-authoritative, multiplayer-first** (DEC-010). **1 thế giới chia sẻ (shard) cho 1 quận, 24–60 người chơi đồng thời** (DEC-011). Chơi đơn vẫn tồn tại nhưng là **chế độ tập lái** với NPC đóng thế (DEC-012, DEC-013) |
| Vị thế người chơi | 7 vị thế trong cùng chuỗi giá trị (ARC-01…ARC-07). **ARC-01 Chủ quán** bắt buộc; **ARC-02 Nhà đầu tư, ARC-03 Chủ nhà, ARC-04 Nhà cung cấp** là Must-have tối thiểu; ARC-05 Chủ nợ, ARC-06 KOL, ARC-07 Môi giới bắt đầu bằng NPC |
| Số cửa hàng / người chơi | 1 cửa hàng của riêng người chơi trong 6 tháng đầu — nhưng **trong một quận có 24–60 chủ thể kinh tế khác là người thật** |
| Vận hành khi offline | Quán tiếp tục chạy theo SOP và ngân sách đã thiết lập, hiệu suất suy giảm có kiểm soát (DEC-014) |
| Khu vực | Khu Phố Đại Học & Sáng Tạo (University & Youth Hub) — **thị trường chung của toàn shard** |
| Ngành | Cà phê / đồ uống (coffee & beverage) |
| Thời lượng kinh tế | 6 tháng game đầu (Giai đoạn Thử thách Sinh tồn Tối thiểu) |
| Tiền tệ | VNĐ, số nguyên, không có số thập phân |
| Nhịp mô phỏng | 1 tick = 1 phút game; 1 ngày game = 1440 tick |
| Tốc độ thực | 1 ngày game ≈ 12 phút thực ở 1x |
| Ngôn ngữ | Tiếng Việt, thuật ngữ chuyên môn kèm tiếng Anh trong ngoặc |

### 0.2. Suy ra ngân sách thời gian học (learning time budget)

Đây là con số nền tảng của mọi quyết định giáo dục trong tài liệu này:

| Mốc | Tính toán | Kết quả |
| :--- | :--- | :--- |
| 1 tuần game | 7 ngày × 12 phút | 84 phút thực @1x |
| 1 tháng game (30 ngày) | 30 × 12 phút | 6 giờ thực @1x |
| 6 tháng game (180 ngày) | 180 × 12 phút | **36 giờ thực @1x** |
| 6 tháng game @4x + pause tính toán | ước lượng hành vi thực tế | **12 – 18 giờ thực** |
| Onboarding 30 phút thực @1x | 30 / 12 | **2,5 ngày game** |

> **Cam kết giáo dục của Phase 1:** sau **12 – 18 giờ chơi**, người chơi phải tự mình (không cần tooltip) làm được 4 việc: (1) tính lãi góp của một món và biết nó âm hay dương **trước** khi bấm xác nhận giá; (2) đọc được vì sao két hết tiền dù P&L có lãi; (3) nói được điểm hòa vốn của quán mình bằng số; (4) từ chối một cơ hội "nghe hay" bằng lập luận chi phí cơ hội có số liệu.
>
> **Bổ sung v0.2 — cam kết cho thế giới chia sẻ:** thêm 3 việc nữa: (5) đọc một hợp đồng 1 trang và chỉ ra được điều khoản đắt nhất bằng số; (6) từ chối một lời kêu gọi hợp tác bằng 3 câu hỏi thẩm định cụ thể; (7) sau khi bị đối thủ hạ giá, nói được bao nhiêu phần trăm số khách mất đi là do đối thủ và bao nhiêu phần trăm là do chính mình.

#### 0.2.1. Ràng buộc thời gian mới do thế giới chia sẻ (v0.2)

| Ràng buộc | Nội dung | Hệ quả giáo dục |
| :--- | :--- | :--- |
| **Thời gian đồng bộ toàn shard** | Không còn tua nhanh 4x hay tạm dừng theo ý người chơi khi đang ở shard chia sẻ — nếu không, hai người chơi sẽ ở hai thời điểm khác nhau trong cùng một nền kinh tế | **Mất công cụ sư phạm quan trọng nhất của v0.1: "pause để tính toán".** Phải bù bằng: (a) What-If chạy trên bản sao trạng thái, không làm dừng thế giới; (b) mọi quyết định lớn có **cửa sổ suy nghĩ** (deliberation window) tính bằng ngày game, không bằng giây thực; (c) chế độ tập lái vẫn cho pause tự do để học khái niệm mới. Xem Xung đột **X-18**. |
| **Vận hành khi offline (DEC-014)** | Quán chạy theo SOP đã đặt | Dạy một năng lực mới và rất thật: **viết quy trình cho người khác thực thi** (xem LO-57, §21.3). SOP trở thành một artifact học tập. |
| **Thời lượng thực tế kéo dài** | 6 tháng game trong shard đồng bộ không thể tua → trở lại gần 36 giờ thực | Ngân sách học tập **không còn 12–18 giờ mà là 25–36 giờ**, trải trên nhiều phiên ngắn. Lộ trình khái niệm ở §3.2 vẫn đúng theo **ngày game**, nhưng mật độ học mỗi phiên thực giảm → cần **tóm tắt "Từ lần trước tới giờ"** đầu mỗi phiên. Xem Xung đột **X-19**. |
| **Lịch nhu cầu theo giờ game, không theo giờ thực** (RISK-M02) | Giờ vàng của khu phố là giờ game | Người chơi không bị buộc phải online đúng giờ thực nào → bảo toàn tính công bằng giáo dục giữa các múi giờ |

### 0.3. Nguyên lý sư phạm nền tảng (áp dụng xuyên suốt)

| Nguyên lý | Diễn giải trong game | Hệ quả thiết kế |
| :--- | :--- | :--- |
| Productive failure (Kapur) | Cho người chơi sai trước, giải thích sau | Không chặn quyết định sai, chỉ cảnh báo có mức độ |
| Experiential learning (Kolb) | Trải nghiệm → quan sát → khái niệm hóa → thử lại | Mỗi khái niệm phải có 1 vòng lặp 4 bước trong gameplay |
| Cognitive Load Theory (Sweller) | Giới hạn 5–7 thông tin đồng thời | Progressive disclosure theo mốc tháng |
| Desirable difficulty | Khó vừa đủ, không giải đáp quá sớm | What-If Simulator mở khóa sau lần sai đầu tiên |
| Discovery over lecture | Kiến thức phát hiện qua hành động | Không có slide bài giảng; mini-lecture ≤ 90 giây, chỉ bật sau hành động |
| Dual coding | Trực giác hình ảnh + ký hiệu toán | Mỗi khái niệm có 1 biểu đồ đi kèm công thức |
| Calibration | Dự đoán trước, đối chiếu sau | Prompt "Dự đoán của bạn" trước mỗi quyết định lớn |

**Ba nguyên lý bổ sung cho thế giới chia sẻ (v0.2):**

| Nguyên lý | Diễn giải trong game | Hệ quả thiết kế |
| :--- | :--- | :--- |
| **Học qua quan sát** (Bandura, social learning) | Người chơi học nhiều nhất từ việc xem quán người khác làm gì và chuyện gì xảy ra với họ | Chế độ Khách hàng, AR Lens công khai, "Giải phẫu Công khai" của quán người khác (§21.5) |
| **Vùng phát triển gần** (Vygotsky ZPD) | Người mới có thể làm được nhiều hơn khi có người giỏi hơn bắc giàn | Hệ thống cố vấn (§21.2), nhượng quyền kèm SOP (§21.3) |
| **Tập nghề nhận thức** (cognitive apprenticeship) | Học bằng cách thấy chuyên gia *suy nghĩ ra tiếng*, không chỉ thấy kết quả | Mentor có thể chia sẻ bản chụp What-If và ghi chú quyết định của mình; Post-Mortem có thể được công khai tự nguyện |

> **Cảnh báo sư phạm quan trọng nhất của v0.2:** trong chơi đơn, AI Director kiểm soát độ khó và vì thế kiểm soát được **việc bắc giàn (scaffolding)**. Trong thế giới chia sẻ, **độ khó do người chơi khác tạo ra và không ai kiểm soát được**. Toàn bộ §22 (Bảo vệ người mới) tồn tại để trả lời vấn đề này. Nếu §22 không được thực hiện, cam kết giáo dục ở §0.2 **không thể giữ** cho persona P3 (35% người chơi).

---

## 1. CHÂN DUNG NGƯỜI HỌC (LEARNER PERSONAS)

### 1.1. Bảng tổng hợp 4 persona

| Mã | Persona | Tỷ trọng ước tính (MVP) | Kiến thức nền | Động lực chính | Rào cản lớn nhất | Kỳ vọng kết quả học |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| **P1** | Sinh viên kinh tế / MBA năm 2–4 | 35% | Biết P&L, biết công thức CM, BEP ở mức lý thuyết; chưa từng thấy dòng tiền thật | Biến công thức đã học thành trực giác; làm đẹp CV; thi thử | Quen "đáp án đúng" của bài tập; sốc khi game không có một đáp án duy nhất | Giải thích được vì sao lãi mà chết; dùng CCC để ra quyết định thật |
| **P2** | Chủ quán / chủ kinh doanh thật | 20% | Trực giác vận hành rất mạnh; không biết tên công thức; không đọc được báo cáo | Tìm xem "mình đang sai ở đâu" mà không mất tiền thật | Ghét thuật ngữ, ghét báo cáo; dễ bỏ game nếu bị bắt đọc | Đặt tên được cho thứ họ đã cảm thấy; biết 3 con số phải xem mỗi tuần |
| **P3** | Gamer không nền tảng tài chính | 35% | Gần như không; biết "doanh thu", "lợi nhuận" ở mức đời thường | Thắng, tối ưu, leo bảng xếp hạng, xây đế chế | Nhìn số là thoát game; dễ bị "wall of numbers" | Từ 0 lên biết tính lãi góp, biết tiền mặt ≠ lợi nhuận |
| **P4** | Giảng viên / người đào tạo | 10% | Rất cao; cần công cụ dạy, cần dữ liệu đánh giá | Dùng game làm bài tập lớp; đo được sinh viên học gì | Không tin game nếu công thức sai; cần xuất báo cáo | Giao nhiệm vụ, so sánh kết quả, xuất điểm theo rubric |

### 1.2. Chi tiết từng persona

#### P1 — Sinh viên kinh tế ("Minh", 21 tuổi, năm 3 Tài chính)
* **Đã có:** định nghĩa CM, BEP, NPV; làm được bài tập có đủ dữ liệu; Excel cơ bản.
* **Chưa có:** cảm nhận về thời gian của tiền (DPO trễ 15 ngày đau đến mức nào), trực giác về bất định, kinh nghiệm với dữ liệu bẩn/thiếu.
* **Hành vi dự kiến:** mở bảng số nhiều nhất trong 4 persona; thích What-If Simulator; sẽ cố "giải" game như một bài toán tối ưu.
* **Thiết kế dành riêng:** cho phép bật **Chế độ Công thức (Formula Mode)** hiện đầy đủ ký hiệu toán; cho phép xuất CSV số liệu quán để làm bài tập.
* **Rủi ro giáo dục:** học sai rằng mọi bài toán kinh doanh đều có nghiệm đóng. Phải cố tình đưa vào biến cố ngẫu nhiên (mưa, đối thủ) để dạy ra quyết định dưới bất định.

#### P2 — Chủ quán thật ("Chị Hoa", 38 tuổi, 1 quán 25 chỗ)
* **Đã có:** biết khách giờ nào đông, biết nhân viên nào chậm, biết nguyên liệu nào hao.
* **Chưa có:** từ vựng ("cái tôi đang thiếu gọi là vốn lưu động"), kỷ luật đọc số định kỳ.
* **Hành vi dự kiến:** chơi góc nhìn thứ nhất nhiều, bỏ qua dashboard; chỉ đọc báo cáo khi game làm họ đau.
* **Thiết kế dành riêng:** mọi tooltip **bắt đầu bằng hiện tượng, kết thúc bằng tên gọi** (không mở đầu bằng công thức). Có chế độ "Giống quán của tôi" cho phép nhập 3 số thật (giá bán, giá vốn, tiền thuê) để game khởi tạo quán sát thực tế.
* **Rủi ro giáo dục:** tổng quát hóa quá mức từ mô hình game sang quán thật. Cần disclaimer ở Post-Mortem: "đây là mô hình đơn giản hóa, 3 giả định quan trọng là…".

#### P3 — Gamer không nền tảng ("Tuấn", 17 tuổi)
* **Đã có:** kỹ năng tối ưu hệ thống game, kiên nhẫn thử-sai, đọc UI nhanh.
* **Chưa có:** mọi thứ về tài chính; không biết "khấu hao" là gì.
* **Hành vi dự kiến:** bỏ qua chữ, bấm nhanh, học bằng phản hồi tức thì (feedback loop ngắn).
* **Thiết kế dành riêng:** lớp trực giác phải đủ mạnh để chơi được **mà không đọc một công thức nào trong 2 tuần game đầu**. Dùng ẩn dụ hình ảnh: ống nước, bình nhiên liệu, cân thăng bằng.
* **Rủi ro giáo dục:** học "mẹo thắng game" mà không chuyển giao (transfer) sang thực tế. Đối phó bằng **nhiệm vụ chuyển giao (transfer task)**: cùng cấu trúc bài toán, đổi ngành/số liệu, buộc áp dụng lại.

#### P4 — Giảng viên ("Thầy Dũng", dạy Kế toán quản trị)
* **Đã có:** toàn bộ chuyên môn; đã dùng case study chuẩn quốc tế.
* **Chưa có:** công cụ đo lường **quá trình** ra quyết định của sinh viên (process data, không chỉ kết quả).
* **Thiết kế dành riêng:** Classroom Mode (Mục 9), seed cố định để cả lớp cùng điều kiện, xuất báo cáo rubric.
* **Rủi ro giáo dục:** công thức trong game lệch giáo trình → mất uy tín. Bắt buộc có **Phụ lục Giả định** nêu rõ game dùng định nghĩa nào (xem Mục 10 và "Yêu cầu gửi Chuyên gia Kinh tế").

### 1.3. Ma trận persona × mức độ hiển thị mặc định

| Persona | Số chỉ số mặc định tuần 1 | Formula Mode | Mini-lecture tự động | Cảnh báo trước quyết định |
| :--- | :--- | :--- | :--- | :--- |
| P1 | 5 | Bật | Tắt (chỉ hiện icon) | Không |
| P2 | 3 | Tắt | Bật, ngôn ngữ hiện tượng | Có, mức nhẹ |
| P3 | 3 | Tắt | Bật, ≤ 45 giây | Có, mức nhẹ |
| P4 | 7 + bảng điều khiển lớp | Bật | Tắt | Không |

> Người chơi chọn persona qua **3 câu hỏi khởi đầu** (không gọi là "trình độ" để tránh hiệu ứng nhãn dán): "Bạn đã từng tự tay tính giá bán một món chưa?", "Bạn thấy chữ *khấu hao* quen không?", "Bạn chơi game này để học hay để thắng?".

### 1.4. Hai chân dung mới do thế giới chia sẻ sinh ra (v0.2)

Bốn persona ở §1.1 phân loại theo **nền tảng kiến thức**. Thế giới chia sẻ thêm hai trục phân loại nữa, cắt ngang 4 persona cũ.

#### Trục A — Người học theo vị thế (Archetype learner)

Người chơi chọn ARC-02…ARC-07 **không học cùng một thứ** với chủ quán. Hệ quả giáo dục quan trọng:

| Vị thế | Họ KHÔNG học gì (so với ARC-01) | Họ học gì mà ARC-01 không học | Rủi ro giáo dục riêng |
| :--- | :--- | :--- | :--- |
| ARC-02 Nhà đầu tư | Vận hành, hàng đợi, xếp ca, giá vốn hằng ngày | Định giá, thẩm định, cấu trúc cổ phần, IRR, quản lý danh mục | **Học tài chính mà không có trực giác vận hành** — nguy hiểm nhất trong 6 vị thế: dễ thành "người đọc bảng tính không hiểu quán" |
| ARC-03 Chủ nhà | Lãi góp, BEP theo đơn | Dòng tiền thụ động, yield BĐS, chi phí cơ hội của tài sản, rủi ro trống mặt bằng | Chơi quá thụ động → ít điểm quyết định → ít cơ hội học |
| ARC-04 Nhà cung cấp | Hành vi khách lẻ, CAC, thương hiệu tiêu dùng | Kinh tế quy mô, công nợ B2B, rủi ro tập trung khách hàng, quản trị tồn kho | DSO và nợ xấu là bài học trung tâm — nhưng nếu khách hàng B2B toàn là NPC thì bài học mất tính thật |
| ARC-05 Chủ nợ | Toàn bộ phía vận hành | Rủi ro tín dụng, định giá rủi ro vào lãi suất, tài sản bảo đảm, phân tích khả năng trả nợ | Dễ trở thành trò đánh cược lãi suất nếu không có công cụ phân tích tín dụng |
| ARC-06 KOL | Kế toán, dòng tiền | Bất đối xứng thông tin, giá trị uy tín, kinh tế của sự chú ý | **Nguy cơ dạy sai lớn nhất về đạo đức** — xem §20.4 |
| ARC-07 Môi giới | Sở hữu tài sản, rủi ro vốn | Giá trị của thông tin, chi phí giao dịch, mạng quan hệ, xung đột lợi ích | Có thể chơi mà không bao giờ chịu rủi ro vốn → không học được bài học quan trọng nhất của khởi nghiệp |

> **Quy tắc sư phạm bắt buộc:** mọi người chơi — bất kể vị thế chọn sau này — đều phải **đi qua Phần A (vận hành 1 quán) trong chế độ tập lái** trước khi được chọn ARC-02…ARC-07. Không có trực giác vận hành thì các khái niệm tài chính trở thành ký hiệu rỗng. Đây đồng thời là cổng năng lực ở §22.3.

#### Trục B — Thời điểm vào shard (Cohort position)

| Chân dung | Hoàn cảnh | Rào cản giáo dục | Thiết kế đối phó |
| :--- | :--- | :--- | :--- |
| **Người mở đất** (vào shard ngày 1–14) | Mặt bằng còn trống, ít đối thủ, nhu cầu dư | Học trong điều kiện quá dễ → tưởng mình giỏi; sẽ sốc ở tháng 3 khi shard đông | PM-Thành công phải nêu rõ: *"Biên an toàn 38% của bạn phần lớn đến từ việc khu phố còn 11 mặt bằng trống."* |
| **Người đến sau** (vào shard khi đã có 40+ người chơi) | Mặt bằng tốt đã bị chiếm, giá nguyên liệu đã bị người chơi lớn neo, khách đã có quán quen | **Rủi ro bỏ game cao nhất trong toàn bộ dự án.** Người học chưa có năng lực đã phải đối đầu người chơi tháng thứ 5 | Toàn bộ §22: thang 4 bậc tiếp xúc, khu tập sự, trợ lực ở mức vốn. Và RISK-M05: vòng đời mặt bằng, khu phố mới mở định kỳ |

---

## 2. BẢNG MỤC TIÊU HỌC TẬP (LEARNING OBJECTIVES)

Thang Bloom (bản chỉnh sửa 2001): **Nhớ (Remember) → Hiểu (Understand) → Áp dụng (Apply) → Phân tích (Analyze) → Đánh giá (Evaluate) → Sáng tạo (Create)**.

Quy ước đọc bảng: *Cơ chế game dạy nó* = nơi người chơi va vào khái niệm bằng hành động; *Cách đo* = bằng chứng hệ thống ghi lại được (xem telemetry ở phần cuối).

### 2.1. Nhóm A — Kinh tế đơn vị & Định giá

| Mã | Phát biểu mục tiêu (động từ đo được) | Bloom | Cơ chế game dạy nó | Cách đo đã học được |
| :--- | :--- | :--- | :--- | :--- |
| **LO-01** | **Liệt kê** đúng các thành phần biến phí của 1 ly cà phê (nguyên liệu, bao bì, hoa hồng kênh, thưởng theo đơn) | Nhớ | Bảng Định giá ở Bước 5 Pre-launch | Mini-game "Kéo chi phí vào đúng rổ": ≥ 7/8 đúng, ≤ 2 lần thử |
| **LO-02** | **Giải thích** vì sao bán thêm một ly có CM âm làm lợi nhuận giảm | Hiểu | Thanh CM đổi đỏ khi nhập giá; mỗi đơn bay ra kèm nhãn "−500đ" | Trả lời đúng prompt dự đoán trước Kịch bản 1; từ chối phương án CM âm |
| **LO-03** | **Tính** CM và %CM cho một món bằng số liệu quán mình, không dùng máy tính của game | Áp dụng | Nút "Tự tính" bị khóa 1 lần/tuần (buộc tự nhẩm) | Sai số ≤ 5% so với giá trị hệ thống, 3 lần liên tiếp |
| **LO-04** | **Tính** sản lượng và doanh thu hòa vốn (BEP) theo định phí hiện tại | Áp dụng | Thẻ BEP trong Báo cáo Tháng + đường kẻ ngang trên biểu đồ sản lượng ngày | Nhập đúng BEP vào "Thẻ Mục tiêu Tháng" với sai số ≤ 10% |
| **LO-05** | **Phân tích** tác động của chiết khấu kênh (app commission) lên CM theo hai cách tính phí (trên giá gốc vs. giá sau giảm) | Phân tích | Màn đàm phán hợp đồng App có 2 điều khoản để chọn | Chọn đúng điều khoản có lợi trong 2/3 lần đàm phán; dùng What-If trước khi ký |
| **LO-06** | **Thiết kế** một combo/bundle có %CM ≥ ngưỡng mục tiêu và được khách khu Đại Học chấp nhận | Sáng tạo | Trình tạo Combo (Bundle Builder) + phản ứng giá của NPC | Combo tự thiết kế đạt CM > 0 và sản lượng ≥ 60% dự báo trong 2 tuần game |

### 2.2. Nhóm B — Dòng tiền & Vốn lưu động

| Mã | Phát biểu mục tiêu | Bloom | Cơ chế game dạy nó | Cách đo đã học được |
| :--- | :--- | :--- | :--- | :--- |
| **LO-07** | **Phân biệt** doanh thu ghi nhận và tiền mặt thực thu trong cùng một ngày | Hiểu | Cuối ngày: 2 con số lệch nhau + hoạt ảnh "tiền đang trên đường" từ App | Trả lời đúng ≥ 4/5 lần câu hỏi ẩn "Hôm nay két tăng bao nhiêu?" |
| **LO-08** | **Tính** DIO, DSO, DPO và CCC của quán mình | Áp dụng | Thẻ Vốn lưu động trong Báo cáo Tuần; thanh timeline 3 đoạn | Nhập đúng CCC ở "Thẻ Tuần" sai số ≤ 1 ngày, 3 tuần liên tiếp |
| **LO-09** | **Giải thích** vì sao CCC tăng 15 ngày làm hụt tiền mặt mà không làm giảm lợi nhuận | Hiểu | Biến cố nhà cung cấp cắt công nợ (Kịch bản 3) | Chọn hành động nén CCC **trước** khi hệ thống phát cảnh báo đỏ |
| **LO-10** | **Tính** Cash Runway còn lại theo net burn hiện tại | Áp dụng | Đồng hồ nhiên liệu (fuel gauge) ở góc dashboard | Dự đoán đúng ngày hết tiền ± 3 ngày khi được hỏi ẩn |
| **LO-11** | **Phân tích** sai khác giữa Lợi nhuận ròng và Dòng tiền hoạt động (OCF) bằng bảng đối chiếu | Phân tích | Nút "Giải phẫu Dòng tiền" dựng bảng bridge P&L → OCF | Xác định đúng ≥ 2/3 khoản mục gây lệch trong mini-game Bridge |
| **LO-12** | **Đánh giá** đề nghị "được nợ tiền hàng 30 ngày nhưng giá vốn +8%" là nên hay không nên | Đánh giá | Màn đàm phán nhà cung cấp có trade-off DPO ↔ giá vốn | Lập luận chọn đúng theo tình trạng tiền mặt của chính quán (2 tình huống trái dấu) |

### 2.3. Nhóm C — Cấu trúc chi phí & Đòn bẩy

| Mã | Phát biểu mục tiêu | Bloom | Cơ chế game dạy nó | Cách đo đã học được |
| :--- | :--- | :--- | :--- | :--- |
| **LO-13** | **Phân loại** một khoản chi là định phí hay biến phí (và nhận ra khoản bán biến phí) | Hiểu | Khi ký hợp đồng nhân sự: Full-time (định phí) vs Part-time (biến phí) | Phân loại đúng ≥ 8/10 khoản mục trong mini-game cuối tháng 1 |
| **LO-14** | **Tính** DOL và **dự đoán** biên độ thay đổi lợi nhuận khi doanh thu ±10% | Áp dụng | Thẻ DOL + thanh trượt mô phỏng doanh thu ±% | Dự đoán đúng hướng và biên độ (lệch ≤ 20% tương đối) trong 2/3 lần |
| **LO-15** | **Đánh giá** đánh đổi giữa mặt bằng lớn (định phí cao, DOL cao) và mô hình gọn (định phí thấp) | Đánh giá | Quyết định thuê mặt bằng ở Bước 1 + cơ hội pivot tháng 4–6 | Lập luận bằng BEP và Runway trong Thẻ Quyết định, không chỉ nói "rẻ hơn" |

### 2.4. Nhóm D — Phân bổ vốn & Chi phí cơ hội

| Mã | Phát biểu mục tiêu | Bloom | Cơ chế game dạy nó | Cách đo đã học được |
| :--- | :--- | :--- | :--- | :--- |
| **LO-16** | **Nhận ra** chi phí cơ hội của vốn tự có và của thời gian chủ quán | Nhớ / Hiểu | Thẻ "Nếu bạn đi làm thuê" so sánh song song mỗi cuối tháng | Khi được hỏi ẩn "lãi 20 triệu là tốt hay chưa?", câu trả lời có đề cập OC |
| **LO-17** | **Tính** Lợi nhuận Kinh tế (Economic Profit) = Lợi nhuận kế toán − Chi phí cơ hội | Áp dụng | Thẻ EP mở khóa cuối tháng 2 | Tính đúng EP tháng hiện tại sai số ≤ 10% |
| **LO-18** | **Phân biệt** chi phí chìm (sunk) và chi phí tránh được (avoidable) trong một quyết định cắt lỗ | Phân tích | Kịch bản 4 (pivot) + bảng "Chi phí nào còn tính được" | Xếp đúng ≥ 5/6 khoản mục trong bảng kéo-thả; không viện dẫn CapEx đã chi |
| **LO-19** | **Đánh giá** một cơ hội đầu tư bằng so sánh ROIC với WACC **và** với phương án thay thế tốt nhất | Đánh giá | Màn "Hai cơ hội cùng lúc". **v0.2:** các cơ hội là **thật** — nâng cấp quán mình, góp vốn vào quán người chơi khác, cho vay có bảo đảm, hoặc mua mặt bằng (mốc M4–M5) | Chọn phương án có EP cao hơn **và** nêu được phương án bị loại là gì |
| **LO-20** | **Đánh giá** mức quỹ dự phòng tiền mặt tối thiểu cần giữ trước một khoản CapEx | Đánh giá | Trình phê duyệt CapEx có ô "Runway sau khi chi" | Không để Runway sau chi < 2 tháng trong 2 quyết định CapEx liên tiếp |

### 2.5. Nhóm E — Khách hàng & Tăng trưởng

| Mã | Phát biểu mục tiêu | Bloom | Cơ chế game dạy nó | Cách đo đã học được |
| :--- | :--- | :--- | :--- | :--- |
| **LO-21** | **Tính** CAC của một chiến dịch từ chi phí marketing và số khách mới | Áp dụng | Bảng kết quả chiến dịch (tách khách mới / khách cũ) | Tính đúng CAC sai số ≤ 10%; không đếm khách cũ vào mẫu số |
| **LO-22** | **Giải thích** vì sao LTV phải tính trên lãi góp, không tính trên doanh thu | Hiểu | Thẻ LTV có 2 chế độ xem: "theo doanh thu" (bẫy) và "theo lãi góp" (đúng) | Chọn đúng chế độ xem khi được hỏi ẩn; nhận ra con số doanh thu là bẫy |
| **LO-23** | **Đánh giá** một chiến dịch khuyến mãi bằng LTV:CAC và CAC Payback thay vì bằng doanh thu tăng thêm | Đánh giá | Post-Mortem chiến dịch + nút "Xem theo doanh thu / theo lãi góp" | Hủy hoặc không gia hạn chiến dịch có LTV:CAC < 1,5 trong ≤ 2 tuần game |
| **LO-24** | **Phân tích** nguồn gốc tăng trưởng doanh thu (giá / lượng / cơ cấu món) | Phân tích | Biểu đồ phân rã doanh thu (price-volume-mix) ở Báo cáo Tháng | Chỉ đúng cấu phần đóng góp lớn nhất trong 3/4 tháng |

### 2.6. Nhóm F — Kỷ luật ra quyết định

| Mã | Phát biểu mục tiêu | Bloom | Cơ chế game dạy nó | Cách đo đã học được |
| :--- | :--- | :--- | :--- | :--- |
| **LO-25** | **Dự đoán** kết quả định lượng của quyết định trước khi thực hiện | Áp dụng | Prompt "Dự đoán của bạn" (bắt buộc với quyết định ≥ 50.000.000 VNĐ) | Độ lệch dự đoán giảm ≥ 40% từ tháng 1 sang tháng 5 |
| **LO-26** | **Phân tích** một thất bại của chính mình thành chuỗi điểm quyết định, tách may-rủi khỏi năng lực | Phân tích | Post-Mortem Analyzer, phần 4 (Điểm quyết định) và phần 5 (Phản thực) | Bài "Tự chẩn đoán": chọn đúng điểm quyết định gốc ≥ 2/3 lần |
| **LO-27** | **Đánh giá** độ tin cậy của một lời đề nghị từ NPC bằng kiểm tra số liệu, không bằng cảm tính | Đánh giá | Mọi NPC đề nghị đều kèm số liệu; 1/3 trong đó bị thổi phồng | Dùng What-If trước khi ký ≥ 70% hợp đồng lớn từ tháng 3 |
| **LO-28** | **Sáng tạo** một kế hoạch 30 ngày phục hồi dòng tiền từ trạng thái cảnh báo đỏ | Sáng tạo | Chế độ "7 ngày ân hạn" (Illiquidity) + sổ kế hoạch | Thoát khỏi cảnh báo đỏ trong ≤ 30 ngày game mà không vay nóng |

### 2.7. Bản đồ phủ (coverage check)

| Cấp Bloom | Số LO | Tỷ trọng | Nhận xét |
| :--- | :--- | :--- | :--- |
| Nhớ | 2 | 7% | Đủ — game không nên dạy ghi nhớ |
| Hiểu | 7 | 25% | Trọng tâm 2 tháng đầu |
| Áp dụng | 9 | 32% | Trọng tâm toàn MVP |
| Phân tích | 5 | 18% | Trọng tâm tháng 3–5 |
| Đánh giá | 7 | 25% | Trọng tâm tháng 4–6 |
| Sáng tạo | 3 | 11% | Tháng 5–6 |

> **Mục cần chốt ở Vòng 2:** tổng tỷ trọng > 100% vì LO-14 và LO-16 đang được tính ở 2 cấp Bloom. Cần chốt 1 cấp/LO để tính điểm rubric nhất quán.

---

## 3. LỘ TRÌNH KHÁI NIỆM (CONCEPT PROGRESSION MAP) — 6 THÁNG GAME

### 3.1. Nguyên tắc xếp thứ tự

1. **Chu kỳ phản hồi ngắn trước, dài sau.** CM có phản hồi trong một ly bán ra (vài giây game). DCF có phản hồi sau nhiều năm. Người học không thể học từ phản hồi mà họ chưa bao giờ nhìn thấy.
2. **Khái niệm một biến trước khái niệm nhiều biến.** CM (1 món) → BEP (CM + định phí) → DOL (CM + định phí + EBIT) → ROIC (lợi nhuận + vốn + thuế).
3. **Quan sát được trước khi trừu tượng.** DIO/DSO/DPO là số ngày đếm được trong game; CCC chỉ là phép cộng-trừ của chúng.
4. **Đau trước khi có tên.** Người chơi phải bị hụt tiền một lần rồi mới mở khóa thẻ Cash Runway; nếu dạy trước, thẻ chỉ là một con số vô nghĩa.
5. **Không dạy DCF / định giá chiết khấu trong 6 tháng đầu** — lập luận ở 3.4.

### 3.2. Bảng mở khóa khái niệm theo thời gian

| Thời điểm (game) | Khái niệm mở khóa | Điều kiện tiên quyết | Trigger mở khóa | Lý do đặt ở đây |
| :--- | :--- | :--- | :--- | :--- |
| **Ngày 0 (Pre-launch)** | Định phí vs Biến phí; Tiền cọc & CapEx; Giá bán | Không | Bắt buộc theo luồng setup | Là input của mọi thứ phía sau |
| **Ngày 0** | Lãi góp (CM) ở mức trực giác, **chưa gọi tên** | Giá bán, giá vốn | Nhập giá bán lần đầu | Phản hồi tức thì nhất trong toàn game |
| **Ngày 1–3 (Onboarding)** | Tiền mặt khả dụng; Doanh thu ngày; AOV | Không | Đóng két ngày đầu | 3 số duy nhất trong onboarding |
| **Tuần 1** | CM được **gọi tên** + %CM | CM trực giác | Sau 3 ngày bán hàng | Đã có dữ liệu thật của người chơi để tính |
| **Tuần 2** | Doanh thu ≠ Tiền mặt (accrual vs cash) | Doanh thu ngày | Đơn App đầu tiên thu tiền sau 10 ngày | Lệch lần đầu xuất hiện tự nhiên |
| **Tuần 2** | DSO | Doanh thu ≠ Tiền mặt | Thẻ "tiền đang trên đường" > 0 | Chân dễ nhìn thấy nhất trong 3 chân vốn lưu động |
| **Tuần 3** | DIO; Hao hụt nguyên liệu | Nhập kho, bán hàng | Lô nguyên liệu đầu tiên hết hạn | Người chơi vừa mất tiền vì tồn kho |
| **Tuần 3** | DPO | Hợp đồng nhà cung cấp | Đến hạn trả tiền hàng lần đầu | Hoàn tất 3 chân của CCC |
| **Tuần 4** | **BEP (sản lượng & doanh thu)** | CM, Định phí | Đóng sổ tháng 1 | Cần đủ 1 tháng định phí thực để tính |
| **Tuần 4** | Net Burn; **Cash Runway** | Tiền mặt, dòng tiền tháng | Burn âm 2 tuần liên tiếp | "Đau trước khi có tên" |
| **Tháng 2, tuần 1** | **CCC** | DIO + DSO + DPO đều đã mở | Cả 3 thẻ con đã xem ≥ 1 lần | Phép trừ chỉ có nghĩa khi 3 số đã quen |
| **Tháng 2, tuần 2** | CAC | Chiến dịch marketing đầu tiên | Kết thúc chiến dịch đầu | Cần có chi phí marketing thật |
| **Tháng 2, tuần 3** | Tần suất mua lại; Lifespan khách | Dữ liệu khách quay lại 30 ngày | Có ≥ 100 khách định danh | Không thể tính lifespan khi chưa có lịch sử |
| **Tháng 2, cuối tháng** | **Chi phí cơ hội (OC)** & **Lợi nhuận Kinh tế (EP)** | Lợi nhuận kế toán tháng dương hoặc gần dương | Đóng sổ tháng 2 | Nếu mở ở tháng 1, EP luôn âm nặng do CapEx → gây tuyệt vọng, không gây học |
| **Tháng 3, tuần 1** | **LTV, LTV:CAC, CAC Payback** | CAC + Lifespan + %CM | Có đủ 60 ngày dữ liệu khách | LTV cần cả 3 đầu vào mới không thành số bừa |
| **Tháng 3, tuần 2** | OCF; đối chiếu P&L → OCF | CCC, Doanh thu ≠ Tiền mặt | Đóng sổ tháng 2 có lệch > 15% | Bridge chỉ dạy được khi đã có lệch lớn |
| **Tháng 3, tuần 3** | **DOL** | BEP, phân loại định/biến phí | Doanh thu biến động ≥ ±15% giữa 2 tháng | Cần 2 điểm dữ liệu để thấy hiệu ứng khuếch đại |
| **Tháng 4** | **FCF = OCF − CapEx** | OCF, CapEx | Đóng sổ quý 1 | Khái niệm cấp quý, cần đủ 1 quý |
| **Tháng 4** | **Chi phí chìm (Sunk Cost)** | CapEx, lỗ dòng tiền ≥ 1 tháng | AI Director kích hoạt bão hòa thị trường | Bẫy chỉ dạy được khi người chơi đã "tiếc tiền" |
| **Tháng 4** | **Biên an toàn** = (Doanh thu − BEP) / Doanh thu | BEP | Sau khi vượt BEP lần đầu | Dạy từ **thành công**, không chỉ từ thất bại |
| **Tháng 5** | **ROIC** (giản lược) vs **WACC** (cho sẵn) | Lợi nhuận hoạt động, Vốn đầu tư | Cơ hội đầu tư thứ 2 xuất hiện | Chỉ cần khi thực sự có lựa chọn phân bổ vốn |
| **Tháng 5** | Phân rã Giá – Lượng – Cơ cấu | 4 tháng dữ liệu | Đóng sổ tháng 4 | Cần chuỗi thời gian |
| **Tháng 6** | Chuẩn hóa lợi nhuận (normalized earnings); EV sơ bộ theo **bội số** | ROIC, FCF, 6 tháng dữ liệu | Mở khóa nhượng quyền ở mốc 6 tháng | Đủ dữ liệu cho ước lượng thô, chưa đủ cho DCF |
| **Hậu MVP** | DCF, Terminal Value, Burn Multiple, WACC tự tính | Toàn bộ trên + nhiều cửa hàng | Giai đoạn Đế chế | Xem 3.4 |

### 3.3. Sơ đồ phụ thuộc khái niệm (Mermaid)

```mermaid
graph TD
    subgraph S0["Ngay 0 - Pre-launch"]
        A1[Dinh phi vs Bien phi]
        A2[Gia ban va Gia von]
        A3[CapEx va Tien coc]
    end

    subgraph S1["Tuan 1-4 - Thang 1"]
        B1[CM va %CM]
        B2[Doanh thu khac Tien mat]
        B3[DSO]
        B4[DIO]
        B5[DPO]
        B6[BEP san luong va doanh thu]
        B7[Net Burn va Cash Runway]
    end

    subgraph S2["Thang 2"]
        C1[CCC]
        C2[CAC]
        C3[Tan suat mua lai va Lifespan]
        C4[Chi phi co hoi OC]
        C5[Loi nhuan Kinh te EP]
    end

    subgraph S3["Thang 3"]
        D1[LTV theo lai gop]
        D2[LTV:CAC va CAC Payback]
        D3[OCF va Bridge P&L to OCF]
        D4[DOL]
    end

    subgraph S4["Thang 4-5"]
        E1[FCF = OCF - CapEx]
        E2[Chi phi chim Sunk Cost]
        E3[Bien an toan Margin of Safety]
        E4[ROIC vs WACC]
        E5[Phan ra Gia-Luong-Co cau]
    end

    subgraph S5["Thang 6"]
        F1[Chuan hoa loi nhuan]
        F2[Dinh gia theo boi so]
    end

    subgraph S6["Hau MVP - khoa trong Phase 1"]
        G1[DCF va Terminal Value]
        G2[Burn Multiple]
        G3[WACC tu tinh]
    end

    A1 --> B1
    A2 --> B1
    A1 --> B6
    B1 --> B6
    A3 --> B7
    B2 --> B3
    A2 --> B4
    A1 --> B5
    B6 --> B7

    B3 --> C1
    B4 --> C1
    B5 --> C1
    B1 --> C2
    B2 --> C3
    A3 --> C4
    C4 --> C5
    B6 --> C5

    C2 --> D2
    C3 --> D1
    B1 --> D1
    D1 --> D2
    C1 --> D3
    B2 --> D3
    B6 --> D4
    A1 --> D4

    D3 --> E1
    A3 --> E2
    B7 --> E2
    B6 --> E3
    E1 --> E4
    C4 --> E4
    D4 --> E4
    B1 --> E5

    E4 --> F1
    E1 --> F1
    F1 --> F2

    F2 --> G1
    E1 --> G1
    E4 --> G3
    B7 --> G2

    style G1 fill:#eeeeee,stroke:#999999,stroke-dasharray: 5 5
    style G2 fill:#eeeeee,stroke:#999999,stroke-dasharray: 5 5
    style G3 fill:#eeeeee,stroke:#999999,stroke-dasharray: 5 5
```

### 3.4. Vì sao KHÔNG dạy DCF ở tháng 1 (và không dạy trong MVP)

| Lý do | Diễn giải |
| :--- | :--- |
| **Thiếu đầu vào có nghĩa** | DCF cần FCF dự báo nhiều kỳ. Quán 1 tháng tuổi có FCF âm do CapEx và chưa có chuỗi dữ liệu → mọi giá trị EV sẽ do giả định `g` và `WACC` quyết định, không do năng lực người chơi. |
| **Phản hồi học tập bằng 0** | Người học không thể kiểm chứng một con số định giá cho 5 năm tới trong 6 tháng game. Không có vòng Kolb khép kín → không học được, chỉ nhớ công thức. |
| **Tải nhận thức cực cao** | `TV = FCF(1+g)/(WACC−g)` đòi hỏi hiểu đồng thời: dòng tiền, chiết khấu, tăng trưởng vĩnh viễn, chi phí vốn — 4 khái niệm mới trong 1 công thức, vượt xa trần 2 khái niệm mới/tuần. |
| **Nguy cơ dạy sai** | `WACC − g` rất nhạy: với WACC 12%, đổi `g` từ 3% lên 5% làm EV tăng khoảng 29%. Người chơi mới sẽ học rằng "định giá là bấm số cho tới khi ra số mình thích" — đúng thứ chúng ta muốn chống. |
| **Thứ tự đúng** | Định giá là **hệ quả** của năng lực tạo FCF ổn định. Dạy FCF (tháng 4) → chuẩn hóa lợi nhuận (tháng 6) → bội số (tháng 6) → DCF (hậu MVP). |

**Quyết định cho MVP:** ở mốc 6 tháng, khi mở khóa nhượng quyền, hệ thống đưa ra **"Giá trị tham chiếu sơ bộ"**:

```
EV tham chiếu ≈ FCF chuẩn hóa 12 tháng × bội số ngành (cho sẵn, 3–5x)
```

kèm microcopy cảnh báo: *"Đây là ước lượng thô theo bội số ngành. Định giá bằng chiết khấu dòng tiền (DCF) chỉ có nghĩa khi bạn có ít nhất 12 tháng dòng tiền ổn định — công cụ đó sẽ mở ở giai đoạn sau."*

### 3.5. Mật độ khái niệm mới trên mỗi kỳ (chống dồn toa)

| Giai đoạn | Số khái niệm MỚI | Ngưỡng trần | Trạng thái |
| :--- | :--- | :--- | :--- |
| Ngày 0 – Tuần 1 | 4 (định/biến phí, CM, giá vốn, CapEx) | 4 | Đạt trần |
| Tuần 2–4 | 6 (accrual, DSO, DIO, DPO, BEP, Runway) | 6 | Đạt trần |
| Tháng 2 | 5 (CCC, CAC, Lifespan, OC, EP) | 5 | Đạt trần |
| Tháng 3 | 4 (LTV, LTV:CAC, OCF-bridge, DOL) | 5 | Dưới trần |
| Tháng 4 | 3 (FCF, Sunk Cost, Biên an toàn) | 5 | Dưới trần |
| Tháng 5 | 2 (ROIC/WACC, price-volume-mix) | 5 | Dưới trần |
| Tháng 6 | 2 (chuẩn hóa lợi nhuận, bội số) | 4 | Dưới trần — dành chỗ cho tổng hợp |

> **Quy tắc cứng:** không quá **2 khái niệm mới trong cùng 1 tuần game**, và **không mở khái niệm mới nào trong tuần người chơi đang ở cảnh báo đỏ thanh khoản** — lúc đó năng lực nhận thức đã bị chiếm hết bởi việc sinh tồn.

---

## 4. MA TRẬN MECHANIC ↔ CONCEPT ↔ MISCONCEPTION

### 4.1. Cách đọc ma trận

Mỗi cơ chế gameplay phải dạy **đúng một khái niệm chủ đạo** (primary concept) và được phép mang ≤ 2 khái niệm phụ. Nếu một cơ chế mang 4 khái niệm, nó không dạy được gì — đó là tín hiệu phải tách cơ chế.

Cột **Sai lầm điển hình được sửa** là lý do tồn tại của cơ chế: nếu không sửa được niềm tin sai nào, cơ chế chỉ là trang trí.

### 4.2. Ma trận chính (MVP Phase 1)

| # | Cơ chế gameplay | Khái niệm chủ đạo | Khái niệm phụ | LO liên quan | Sai lầm điển hình (misconception) được sửa | Bằng chứng game đưa ra để sửa |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| M-01 | **Nhập giá bán từng món** (Pricing Panel) | CM & %CM | Định phí, tâm lý giá | LO-01, LO-02, LO-03 | "Giá cao hơn giá vốn là có lãi" | Thanh CM trừ thêm bao bì + hoa hồng kênh + thưởng đơn → có trường hợp giá > giá vốn mà CM < 0 |
| M-02 | **Đàm phán mặt bằng** (Rent & Fit-out) | Định phí & BEP | Dòng tiền ra trước doanh thu | LO-04, LO-15 | "Mặt bằng đắt nhưng đông khách thì vẫn lời" | Đưa cùng lúc 2 mặt bằng: thuê 60tr/tháng ở mặt tiền vs 25tr/tháng trong ngõ; hệ thống hiện BEP tương ứng của từng phương án |
| M-03 | **Đàm phán ân hạn thi công** (Fit-out grace) | Chi phí của thời gian chết | Cash Runway | LO-10 | "Sửa quán nhanh chậm không quan trọng" | Đồng hồ "tiền thuê đang chạy nhưng doanh thu = 0" + trừ trực tiếp vào Runway |
| M-04 | **Chọn cấu trúc vốn** (Bootstrap / Nợ / Cổ phần) | Chi phí vốn & áp lực dòng tiền cố định | WACC sơ khai, pha loãng | LO-19, LO-20 | "Vay là xấu" / "Gọi vốn là tiền miễn phí" | 3 bảng dòng tiền 6 tháng song song: bootstrap cạn buffer, nợ có dòng ra cố định, cổ phần mất quyền + cổ tức |
| M-05 | **Mua thiết bị** (CapEx: tiêu chuẩn vs cao cấp) | CapEx ≠ chi phí kỳ; khấu hao | Năng suất phục vụ, DOL | LO-13, LO-20 | "Mua máy xịn là tốn tiền ngay toàn bộ" / "Khấu hao là tiền chảy ra mỗi tháng" | Tách 2 dòng: dòng tiền ra một lần (ngày mua) vs khấu hao phân bổ hàng tháng (không chạm két) |
| M-06 | **Bố trí layout 3D** (Layout Efficiency) | Năng suất & công suất (capacity) | CM thực hiện được, hủy đơn | LO-14 | "Thêm bàn là thêm doanh thu" | Đo quãng đường nhân viên (mét) → thời gian phục vụ → tỷ lệ hủy đơn giờ cao điểm |
| M-07 | **Thuê người Full-time vs Part-time** | Định phí vs Biến phí | DOL, BEP | LO-13, LO-14, LO-15 | "Nhân công là biến phí, bán ít thì trả ít" | Tháng mưa: lương full-time không giảm 1 đồng, lương part-time giảm theo giờ xếp ca |
| M-08 | **Xếp ca theo giờ** (Shift Scheduling) | Chi phí nhân công trên doanh thu | Công suất, hàng chờ | LO-13 | "Cắt người là tiết kiệm" | Cắt quá tay: hàng chờ dài → khách bỏ về → mất CM lớn hơn tiền lương tiết kiệm; hiển thị cả hai con số |
| M-09 | **Đàm phán DPO với nhà cung cấp** | DPO & CCC | Giá vốn, quan hệ cung ứng | LO-08, LO-09, LO-12 | "Trả tiền ngay để được giá rẻ luôn luôn tốt" | Bảng 2 cột: tiết kiệm giá vốn (vài trăm nghìn/ngày) vs nhu cầu vốn lưu động tăng (hàng chục triệu) khi DPO = 0 |
| M-10 | **Chọn nguyên liệu & mức trữ kho** | DIO & hao hụt | Chất lượng, điểm hài lòng | LO-08 | "Trữ nhiều cho chắc ăn" | Lô hàng hết hạn bị bỏ vào thùng rác 3D + số tiền hao hụt ghi thẳng lên màn hình |
| M-11 | **Ký hợp đồng kênh App giao hàng** | DSO & hoa hồng kênh | CM theo kênh | LO-05, LO-07 | "Bán qua App là thêm doanh thu miễn phí" | Hai thanh song song: doanh thu ghi nhận hôm nay vs tiền vào két sau 10 ngày; CM theo kênh tách riêng |
| M-12 | **Chạy khuyến mãi / giảm giá sâu** | CM âm & LTV:CAC | AOV, CAC | LO-02, LO-21, LO-23 | "Giảm giá để tăng doanh thu rồi bù bằng số lượng" | Mỗi đơn khuyến mãi hiện nhãn CM riêng; nếu âm, két tiền rút xuống **trong khi** biểu đồ doanh thu đi lên |
| M-13 | **Thiết kế Combo / Bundle** | AOV & CM hỗn hợp | Cơ cấu món (mix) | LO-06, LO-24 | "Bundle là giảm giá nên giảm lãi" | So sánh CM/đơn và CM/giờ phục vụ giữa bán lẻ và bán combo |
| M-14 | **Chạy chiến dịch marketing** | CAC | Khách mới vs khách cũ | LO-21, LO-22, LO-23 | "Khách đông là chiến dịch thành công" | Tách rạch ròi khách mới / khách cũ; CAC chỉ chia cho khách mới |
| M-15 | **Chương trình khách thân thiết** (Loyalty) | Lifespan & tần suất mua | LTV | LO-22, LO-23 | "Giữ khách cũ không tạo ra doanh thu mới" | Biểu đồ cohort: nhóm có loyalty vs không, sau 60 ngày |
| M-16 | **Đóng sổ cuối ngày** (Cash reconciliation) | Doanh thu ghi nhận ≠ tiền mặt | Hao hụt, gian lận | LO-07, LO-11 | "Doanh thu POS là tiền của tôi" | Ba con số cuối ngày: doanh thu POS / tiền thực trong két / chênh lệch và nguyên nhân |
| M-17 | **Thẻ Chi phí cơ hội cuối tháng** | OC & Economic Profit | Lương chủ, lãi tiền gửi | LO-16, LO-17 | "Có lãi là thành công" | Bảng so sánh: đi làm thuê + gửi tiết kiệm vs tự mở quán, cùng một kỳ |
| M-18 | **Trình phê duyệt CapEx** (mở rộng / nâng cấp lớn) | Quỹ dự phòng & Runway sau chi | ROIC, chi phí cơ hội | LO-19, LO-20 | "Có tiền trong két là tiền rảnh" | Ô bắt buộc: "Runway sau khi chi = ? tháng"; dưới 2 tháng thì nút xác nhận đổi màu đỏ (vẫn bấm được) |
| M-19 | **Quyết định pivot / cắt lỗ** | Chi phí chìm vs chi phí tránh được | BEP mới, thanh lý | LO-18, LO-15 | "Đã đầu tư nhiều rồi, bỏ là mất hết" | Bảng 2 cột "Còn tính được / Không còn tính được"; CapEx quá khứ nằm ở cột không còn tính được |
| M-20 | **What-If Simulator** | Dự đoán & kiểm chứng | Toàn bộ | LO-25, LO-27 | "Tính toán trước là mất thời gian" | Đối chiếu dự đoán của người chơi với kết quả thực sau 30 ngày; lưu lịch sử độ lệch |
| M-21 | **AR Market Lens (khảo sát lưu lượng)** | TAM & mật độ cạnh tranh | CAC, bão hòa | LO-23 | "Khu đông người thì chắc chắn bán được" | Heat-map lưu lượng × số đối thủ trong bán kính → ước lượng sản lượng khả thi, so với BEP |
| M-22 | **Biến cố cắt công nợ nhà cung cấp** | Cú sốc vốn lưu động | CCC, thanh khoản | LO-09, LO-12 | "Lãi thì không thể chết" | P&L tháng đó vẫn dương trong khi két âm — hai bảng đặt cạnh nhau |
| M-23 | **Biến cố thời tiết / mùa vắng** | Biến động doanh thu & DOL | Biên an toàn | LO-14, LO-15 | "Tháng tốt là năng lực, tháng xấu là số phận" | Phân rã biến động: phần do thời tiết (ngoại sinh) vs phần do quyết định của người chơi |
| M-24 | **Mốc vượt BEP lần đầu** | Biên an toàn (Margin of Safety) | DOL dương | LO-04, LO-14 | "Vượt hòa vốn là xong việc" | Post-Mortem **thành công**: vượt bao nhiêu %, nhờ giá / lượng / cơ cấu nào, mong manh ở đâu |

### 4.3. Kiểm tra độ phủ ngược (mỗi khái niệm có ít nhất 1 cơ chế?)

| Khái niệm cốt lõi | Cơ chế dạy nó | Đủ chưa? |
| :--- | :--- | :--- |
| CM / %CM | M-01, M-12, M-13 | Đủ |
| BEP | M-02, M-07, M-19, M-24 | Đủ |
| CCC | M-09, M-10, M-11, M-22 | Đủ |
| DIO | M-10 | Mỏng — cần thêm 1 cơ chế (đề xuất: dự báo nhập hàng theo thời tiết) |
| DSO | M-11, M-16 | Đủ |
| DPO | M-09, M-22 | Đủ |
| FCF | (thiếu cơ chế riêng) | **Thiếu** — hiện chỉ hiện trong báo cáo quý; đề xuất M-25 "Quyết định dùng FCF: giữ tiền / tái đầu tư / trả nợ sớm" |
| Cash Runway | M-03, M-18, M-23 | Đủ |
| Chi phí cơ hội | M-17, M-18 | Đủ |
| Lợi nhuận kinh tế | M-17 | Mỏng — cần 1 quyết định mà EP đổi dấu kết luận |
| CAC / LTV | M-12, M-14, M-15 | Đủ |
| DOL | M-07, M-23 | Đủ |
| ROIC vs WACC | M-18 | **v0.2: đã đủ** — thị trường vốn giữa người chơi (M4) tạo ra cơ hội đầu tư thật (góp vốn vào quán người khác, cho vay, mua mặt bằng), nên LO-19 không còn phải dựa vào một kịch bản giả. Xem §16.2 và Xung đột X-4 (đã được brief giải quyết) |
| Chi phí chìm | M-19 | Đủ nhưng chỉ xuất hiện 1 lần; đề xuất thêm 1 bẫy nhỏ ở tháng 2 (thiết bị đã mua nhưng không dùng) |

### 4.4. Thư viện sai lầm điển hình (Misconception Library) — dùng cho cả Post-Mortem và tooltip

| Mã | Niềm tin sai | Vì sao hấp dẫn | Cơ chế đối chứng | Câu chốt dùng trong game |
| :--- | :--- | :--- | :--- | :--- |
| MC-01 | Doanh thu tăng = kinh doanh tốt lên | Doanh thu là số dễ thấy nhất | M-12 | "Doanh thu là điểm số. Lãi góp là tiền." |
| MC-02 | Lợi nhuận = tiền trong két | Sách giáo khoa dạy P&L trước | M-16, M-22 | "Lợi nhuận là ý kiến. Tiền mặt là sự thật." |
| MC-03 | Giá bán > giá vốn là có lãi | Trực giác buôn bán truyền thống | M-01 | "Giá vốn chỉ là một phần của biến phí." |
| MC-04 | Giảm giá rồi bù bằng số lượng | Đúng khi CM còn dương; sai khi CM âm | M-12 | "Nếu lãi góp âm, bán càng nhiều lỗ càng nhanh." |
| MC-05 | Nhân công luôn là biến phí | Phần lớn quán nhỏ trả theo giờ | M-07 | "Hợp đồng quyết định chi phí là cố định hay biến đổi, không phải loại công việc." |
| MC-06 | Trả tiền ngay để lấy giá tốt luôn có lợi | Tiết kiệm giá vốn rất dễ thấy | M-09 | "Mỗi ngày nợ được là một ngày bạn không phải đi vay." |
| MC-07 | Trữ kho nhiều là an toàn | Sợ hết hàng | M-10 | "Hàng trong kho là tiền bị đóng băng, cộng thêm rủi ro hết hạn." |
| MC-08 | Tiền trong két là tiền rảnh | Nhìn số dư thấy nhiều | M-18 | "Một phần két là vốn lưu động, không phải vốn đầu tư." |
| MC-09 | Có lãi kế toán là thành công | Không ai dạy chi phí cơ hội | M-17 | "Bạn đang so với 0, hãy so với phương án tốt nhất bạn đã bỏ qua." |
| MC-10 | Đã đầu tư nhiều nên phải cố | Sợ mất mặt, tiếc tiền | M-19 | "Tiền đã chi không thể đòi lại bằng cách chi thêm." |
| MC-11 | Khách đông là marketing hiệu quả | Nhìn thấy hàng chờ | M-14 | "Đếm khách mới, rồi chia ra. Đó mới là CAC." |
| MC-12 | Định phí cao là xấu | Nghe là chi phí | M-07, M-23 | "Định phí cao là đòn bẩy: nó khuếch đại cả lãi và lỗ." |
| MC-13 | Mặt bằng đắt = vị trí tốt = đáng tiền | Tương quan có thật nhưng không tất yếu | M-02, M-21 | "Hãy hỏi: vị trí này phải bán bao nhiêu ly mới hòa vốn?" |
| MC-14 | Tháng lãi là nhờ mình giỏi | Thiên lệch quy thuộc (attribution bias) | M-23, M-24 | "Bao nhiêu phần nhờ quyết định của bạn, bao nhiêu phần nhờ trời?" |

---

## 5. THIẾT KẾ 3 LỚP GIẢI THÍCH CHO 17 KHÁI NIỆM CỐT LÕI

### 5.1. Quy ước 3 lớp

| Lớp | Tên | Vai trò | Hình thức trong game | Dành cho persona |
| :--- | :--- | :--- | :--- | :--- |
| (a) | **Trực giác / hình ảnh** | Làm khái niệm *thấy được* trước khi *tính được* | Hoạt ảnh, ẩn dụ vật lý, màu sắc, âm thanh | P2, P3 trước tiên |
| (b) | **Quy tắc ngón tay (heuristic)** | Dùng được ngay trong 5 giây ra quyết định | Một câu ≤ 15 từ, hiện ở tooltip và màn quyết định | Tất cả |
| (c) | **Công thức chính xác** | Chuẩn học thuật, kiểm chứng được | Formula Mode, Post-Mortem, xuất CSV | P1, P4 |

Microcopy tooltip: **2–3 câu**, câu 1 = hiện tượng, câu 2 = quy tắc, câu 3 (tùy chọn) = số liệu của chính người chơi. Luôn nhúng biến động `{…}` để hệ thống thay bằng số thật.

---

### KN-01. Lãi góp (Contribution Margin — CM)

* **(a) Trực giác:** mỗi ly bán ra là một **đồng xu rơi vào cái hũ "trả tiền thuê nhà"**. Hũ có mức nước = tổng định phí tháng. Ly có CM âm làm hũ **rút nước xuống** — hoạt ảnh xu màu đỏ bay ngược ra khỏi hũ.
* **(b) Quy tắc ngón tay:** *"Lấy giá khách thực trả, trừ hết mọi thứ chỉ phát sinh khi có đơn. Còn lại mới là tiền của bạn."*
* **(c) Công thức:**
  ```
  CM = Giá khách thực trả − (Giá vốn nguyên liệu + Bao bì + Hoa hồng kênh + Thưởng theo đơn)
  %CM = CM / Giá khách thực trả × 100%
  ```
  *Lưu ý học thuật:* đây là **CM theo kênh (channel contribution margin)** vì đã trừ hoa hồng kênh. Khi so sánh với giáo trình, cần nói rõ hoa hồng kênh là biến phí bán hàng.
* **Microcopy tooltip:**
  > **Lãi góp (Contribution Margin)**
  > Mỗi ly bạn bán đóng góp {CM} đồng vào việc trả tiền thuê nhà và lương cứng. Lấy giá khách thực trả trừ mọi chi phí chỉ phát sinh khi có đơn — phần còn lại là lãi góp. Hiện tại món này đóng góp {CM} đồng ({%CM}), quán bạn cần {BEP_qty} ly/tháng để hòa vốn.

---

### KN-02. Điểm hòa vốn (Break-Even Point — BEP)

* **(a) Trực giác:** **cái hũ định phí** ở KN-01 phải đầy trước khi một đồng nào chảy vào ví người chơi. Trên biểu đồ sản lượng ngày có **đường kẻ ngang màu vàng**; cột nào vượt đường đó thì đổi màu xanh.
* **(b) Quy tắc ngón tay:** *"Chia tiền phải trả mỗi tháng cho lãi góp mỗi ly. Đó là số ly bạn phải bán để không mất gì."*
* **(c) Công thức:**
  ```
  BEP (sản lượng) = Tổng định phí kỳ / CM bình quân trên 1 đơn
  BEP (doanh thu) = Tổng định phí kỳ / %CM bình quân
  Biên an toàn   = (Doanh thu thực − BEP doanh thu) / Doanh thu thực
  ```
  *Lưu ý học thuật:* cần tách **BEP vận hành** (định phí không gồm lãi vay) và **BEP toàn phần** (gồm lãi vay) — xem Mục 10, vấn đề #3.
* **Microcopy tooltip:**
  > **Điểm hòa vốn (Break-Even Point)**
  > Mỗi tháng quán bạn phải trả {FixedCost} đồng dù có khách hay không. Với lãi góp {CM}/ly, bạn phải bán {BEP_qty} ly để về mức không lỗ. Tháng này bạn đang ở {ActualQty} ly — {above_below} điểm hòa vốn {gap_pct}%.

---

### KN-03. Số ngày tồn kho (Days Inventory Outstanding — DIO)

* **(a) Trực giác:** kho lạnh 3D có **nhãn tuổi** dán trên từng lô: xanh (mới), vàng (sắp hết hạn), đỏ (phải bỏ). Mỗi lô đỏ bị kéo ra thùng rác kèm con số tiền mất.
* **(b) Quy tắc ngón tay:** *"Hàng nằm trong kho là tiền nằm ngủ. Ngủ càng lâu càng dễ chết."*
* **(c) Công thức:**
  ```
  DIO = Tồn kho bình quân / Giá vốn hàng bán mỗi ngày
  ```
* **Microcopy tooltip:**
  > **Số ngày tồn kho (DIO)**
  > Nguyên liệu của bạn nằm trong kho trung bình {DIO} ngày trước khi thành ly cà phê. Mỗi ngày tồn thêm là thêm tiền bị khóa trong kho và thêm rủi ro hết hạn. Hiện {InventoryValue} đồng đang nằm trong kho — bằng {days_of_cash} ngày tiền mặt của bạn.

---

### KN-04. Số ngày thu tiền (Days Sales Outstanding — DSO)

* **(a) Trực giác:** **băng chuyền "tiền đang trên đường"**: mỗi đơn App tạo một bao tiền chạy chậm trên băng chuyền, phải 10 ngày mới tới két. Người chơi thấy rõ một đống bao tiền đang di chuyển mà không chạm được.
* **(b) Quy tắc ngón tay:** *"Bán được chưa phải là thu được. Đếm xem bao nhiêu ngày tiền mới về."*
* **(c) Công thức:**
  ```
  DSO = Khoản phải thu bình quân / Doanh thu mỗi ngày
  ```
* **Microcopy tooltip:**
  > **Số ngày thu tiền (DSO)**
  > Bạn đang có {AR} đồng doanh thu đã bán nhưng chưa về két, trung bình mất {DSO} ngày để thu. Doanh thu đã ghi nhận không giúp bạn trả lương hôm nay. Kéo DSO xuống bằng cách khuyến khích khách trả trực tiếp hoặc đàm phán kỳ thanh toán với kênh App.

---

### KN-05. Số ngày trả tiền hàng (Days Payable Outstanding — DPO)

* **(a) Trực giác:** **cái ô che mưa**: DPO là khoảng thời gian nhà cung cấp "cho bạn trú" trước khi phải trả tiền. DPO càng dài, ô càng rộng. Khi nhà cung cấp cắt công nợ, ô sập lại và mưa (tiền ra) đổ ngay lên đầu.
* **(b) Quy tắc ngón tay:** *"Mỗi ngày được nợ tiền hàng là một ngày bạn không phải đi vay."*
* **(c) Công thức:**
  ```
  DPO = Khoản phải trả bình quân / Giá vốn hàng mua mỗi ngày
  ```
* **Microcopy tooltip:**
  > **Số ngày trả tiền hàng (DPO)**
  > Nhà cung cấp đang cho bạn nợ {DPO} ngày, tương đương {AP} đồng vốn bạn đang dùng miễn phí. Đây là nguồn vốn rẻ nhất bạn có — rẻ hơn mọi khoản vay. Nếu bị cắt về 0 ngày, bạn phải tự bỏ ra {AP} đồng ngay trong tuần.

---

### KN-06. Chu kỳ chuyển đổi tiền mặt (Cash Conversion Cycle — CCC)

* **(a) Trực giác:** **thanh thời gian 3 đoạn** nằm ngang: đoạn kho (DIO) + đoạn thu tiền (DSO) − đoạn được nợ (DPO). Nếu tổng còn dương, phần dương hiện thành **một cái hố mà người chơi phải tự lấp bằng tiền mặt**, có con số tiền ghi trong hố.
* **(b) Quy tắc ngón tay:** *"Số ngày tiền của bạn rời két trước khi quay lại. Càng ít càng sống dai."*
* **(c) Công thức:**
  ```
  CCC = DIO + DSO − DPO

  Nhu cầu vốn lưu động ≈ DIO × (COGS/ngày) + DSO × (Doanh thu/ngày) − DPO × (COGS/ngày)
  ```
  *Lưu ý học thuật quan trọng:* **không** được tính `CCC × COGS/ngày` như một con số duy nhất, vì chân DSO phải nhân với doanh thu/ngày, không phải giá vốn/ngày. Xem Mục 10, vấn đề #4 — đây là lỗi có trong tài liệu gốc.
* **Microcopy tooltip:**
  > **Chu kỳ chuyển đổi tiền mặt (CCC)**
  > Từ lúc bạn trả tiền nguyên liệu đến lúc tiền bán hàng về két mất {CCC} ngày. Trong khoảng đó, bạn đang phải tự bỏ tiền ra ứng trước — hiện khoảng {WC_need} đồng. Mỗi ngày CCC giảm được, bạn giải phóng khoảng {wc_per_day} đồng tiền mặt.

---

### KN-07. Dòng tiền tự do (Free Cash Flow — FCF)

* **(a) Trực giác:** **vòi nước ở đáy bể**: OCF là nước chảy vào bể, CapEx là nước bị múc ra để xây thêm. FCF là phần còn lại thực sự thuộc về chủ và người cho vay. Hoạt ảnh: 2 mũi tên vào/ra, phần dư đọng lại thành vũng.
* **(b) Quy tắc ngón tay:** *"Tiền từ bán hàng, trừ tiền phải chi để giữ và mở rộng quán. Phần dư mới là của bạn."*
* **(c) Công thức:**
  ```
  FCF = OCF − CapEx
  trong đó OCF = Lợi nhuận hoạt động + Khấu hao − Thuế − Thay đổi vốn lưu động
  ```
* **Microcopy tooltip:**
  > **Dòng tiền tự do (Free Cash Flow)**
  > Quý này quán tạo ra {OCF} đồng tiền từ vận hành, nhưng bạn đã chi {CapEx} đồng cho thiết bị và sửa chữa, nên dòng tiền tự do là {FCF} đồng. Đây là con số duy nhất bạn thực sự có thể giữ lại, trả nợ hoặc đầu tư tiếp. Lợi nhuận kế toán quý này là {NetIncome} — hãy để ý nó khác FCF bao nhiêu.

---

### KN-08. Đường băng tiền mặt (Cash Runway)

* **(a) Trực giác:** **đồng hồ nhiên liệu máy bay** ở góc dashboard, kèm con số "còn bay được X ngày". Khi dưới 30 ngày, kim rung và viền màn hình nhấp nháy đỏ nhạt (không che tầm nhìn).
* **(b) Quy tắc ngón tay:** *"Lấy tiền trong két chia cho số tiền mất mỗi tháng. Đó là số tháng bạn còn sống."*
* **(c) Công thức:**
  ```
  Net Burn (tháng) = Tiền chi ra − Tiền thu vào (cùng kỳ)
  Cash Runway (tháng) = Số dư tiền mặt / Net Burn
  ```
  *Lưu ý:* khi Net Burn ≤ 0 (quán tự sinh tiền), Runway là **vô hạn** — UI phải hiện biểu tượng ∞ chứ không hiện số âm hoặc chia cho 0.
* **Microcopy tooltip:**
  > **Đường băng tiền mặt (Cash Runway)**
  > Két còn {Cash} đồng, tháng vừa rồi bạn mất ròng {NetBurn} đồng, nên bạn còn khoảng {Runway} tháng trước khi hết tiền. Dưới 2 tháng là vùng nguy hiểm: mọi quyết định chi tiền lớn phải hoãn lại. Runway không phải dự báo — nó là lời cảnh báo về tốc độ hiện tại.

---

### KN-09. Chi phí cơ hội (Opportunity Cost — OC)

* **(a) Trực giác:** **hai màn hình song song** cuối tháng: màn trái là "Bạn mở quán", màn phải là "Bạn đi làm thuê + gửi tiết kiệm". Cùng khung thời gian, cùng đơn vị tiền. Màn nào sáng hơn thì thắng.
* **(b) Quy tắc ngón tay:** *"Đừng so với 0. Hãy so với phương án tốt nhất bạn đã bỏ qua."*
* **(c) Công thức (phiên bản dạy được cho MVP):**
  ```
  OC tháng = Vốn tự có đang bị khóa × Lãi suất tham chiếu tháng
           + Mức lương thị trường của công việc bạn đang tự làm
  ```
  *Ba điều kiện bắt buộc nêu kèm, nếu không sẽ dạy sai:*
  1. Lợi nhuận kế toán dùng để so sánh phải **chưa trừ lương chủ** (nếu đã trừ thì không được tính lương vào OC — tránh tính hai lần).
  2. Chỉ tính trên **vốn tự có**, không tính trên vốn vay (vốn vay đã có chi phí là lãi vay trong P&L).
  3. Lãi suất tham chiếu nên gọi là **lãi suất tham chiếu** (tiền gửi kỳ hạn), không gọi là "phi rủi ro", và phải nêu rõ rằng rủi ro kinh doanh cao hơn gửi tiết kiệm — xem Mục 10, vấn đề #2.
* **Microcopy tooltip:**
  > **Chi phí cơ hội (Opportunity Cost)**
  > Bạn đang khóa {OwnCapital} đồng vốn riêng vào quán (nếu gửi tiết kiệm được {InterestForgone} đồng/tháng) và tự làm công việc mà thị trường trả {MarketSalary} đồng/tháng. Tổng cộng, mỗi tháng mở quán "tốn" bạn {OC} đồng cơ hội. Lãi quán phải vượt con số này mới gọi là thắng.

---

### KN-10. Lợi nhuận kinh tế (Economic Profit / EVA)

* **(a) Trực giác:** **cân thăng bằng** hai bên: bên trái là lợi nhuận kế toán, bên phải là chi phí cơ hội. Cân lệch phải = đang "tự mua lấy một công việc lương thấp"; game hiện đúng câu đó.
* **(b) Quy tắc ngón tay:** *"Lãi kế toán trừ cái bạn đã bỏ qua. Dương mới là tạo giá trị."*
* **(c) Công thức:**
  ```
  EP = Lợi nhuận kế toán (trước lương chủ) − OC
  ```
* **Microcopy tooltip:**
  > **Lợi nhuận kinh tế (Economic Profit)**
  > Tháng này quán lãi {NetIncome} đồng trên sổ sách, nhưng chi phí cơ hội của bạn là {OC} đồng, nên lợi nhuận kinh tế là {EP} đồng. Số âm không có nghĩa quán sắp chết — nó có nghĩa bạn đang làm việc nhiều hơn mức được trả. Muốn EP dương: tăng lãi góp, giảm định phí, hoặc giảm số giờ bạn tự đứng quầy.

---

### KN-11. Chi phí thu hút khách hàng (Customer Acquisition Cost — CAC)

* **(a) Trực giác:** **cái phễu có giá vé**: mỗi khách mới đi qua cửa phễu, phía trên cửa hiện giá vé bạn đã trả cho khách đó. Khách cũ đi qua cửa khác, không tính vé.
* **(b) Quy tắc ngón tay:** *"Chia tiền quảng cáo cho số khách MỚI, không phải tổng khách."*
* **(c) Công thức:**
  ```
  CAC = (Chi phí marketing + Giá trị voucher đã dùng) / Số khách hàng MỚI có được
  ```
  *Cảnh báo tính hai lần:* nếu voucher giảm giá đã làm giảm giá bán (và do đó giảm CM), **không** được cộng lại vào CAC. Game phải chọn một trong hai cách và ghi rõ — xem Mục 10, vấn đề #1.
* **Microcopy tooltip:**
  > **Chi phí thu hút khách (CAC)**
  > Chiến dịch vừa rồi bạn chi {MktSpend} đồng và có {NewCustomers} khách hoàn toàn mới, nên mỗi khách mới tốn bạn {CAC} đồng. {ReturningCustomers} khách quay lại không được tính vào đây — họ vốn đã là khách của bạn. Câu hỏi tiếp theo: một khách mới mang lại cho bạn bao nhiêu lãi góp?

---

### KN-12. Giá trị vòng đời khách hàng (Lifetime Value — LTV) & LTV:CAC

* **(a) Trực giác:** **mỗi khách là một cái cây**: cây cho quả (lãi góp) mỗi lần họ ghé. Game vẽ số lần ghé dự kiến còn lại và tổng quả. CAC là giá hạt giống.
* **(b) Quy tắc ngón tay:** *"Một khách mang lại bao nhiêu LÃI GÓP trong cả quãng họ còn ghé? Phải lớn hơn tiền bạn bỏ ra để có họ."*
* **(c) Công thức (phiên bản MVP, nêu rõ giả định):**
  ```
  LTV (theo lãi góp) = AOV × Số lần mua mỗi tháng × Số tháng gắn bó × %CM
  trong đó  Số tháng gắn bó ≈ 1 / Tỷ lệ rời bỏ mỗi tháng (churn)

  LTV:CAC    = LTV / CAC
  CAC Payback (tháng) = CAC / (AOV × Số lần mua mỗi tháng × %CM)
  ```
  *Ba giả định phải hiện kèm:* (1) không chiết khấu dòng tiền tương lai — chấp nhận được vì lifespan của quán cà phê thường < 12 tháng; (2) churn giả định không đổi; (3) %CM dùng là CM của kênh mà khách đó mua. Ngưỡng `LTV:CAC ≥ 3` là **quy ước của startup SaaS**, với F&B nên trình bày là `≥ 3 (lý tưởng)`, `1,5 – 3 (chấp nhận được, cần theo dõi)`, `< 1,5 (đang mua lỗ)` — xem Mục 10, vấn đề #1.
* **Microcopy tooltip:**
  > **LTV và tỷ số LTV:CAC**
  > Một khách mới của bạn ghé khoảng {Freq} lần/tháng trong {Lifespan} tháng, mang về {LTV} đồng lãi góp — trong khi bạn chi {CAC} đồng để có họ, tức tỷ số {LTVCAC}. Dưới 1,5 là bạn đang mua khách bằng lỗ; trên 3 là mô hình thu hút khách lành mạnh. Chú ý: LTV phải tính trên lãi góp, nếu tính trên doanh thu bạn sẽ thấy con số đẹp gấp {inverse_cm} lần so với thực tế.

---

### KN-13. Thời gian hoàn vốn khách hàng (CAC Payback)

* **(a) Trực giác:** **thanh nạp pin**: mỗi lần khách ghé, pin nạp thêm một đoạn. Khi pin đầy (bằng CAC) thì khách đó bắt đầu sinh lời cho bạn.
* **(b) Quy tắc ngón tay:** *"Bao nhiêu tháng để khách trả lại tiền bạn bỏ ra lôi họ về? Dưới 3 tháng là ổn."*
* **(c) Công thức:** xem KN-12.
* **Microcopy tooltip:**
  > **Thời gian hoàn vốn khách hàng (CAC Payback)**
  > Với lãi góp {CM_per_month_per_customer} đồng/tháng từ mỗi khách, bạn cần {Payback} tháng để lấy lại {CAC} đồng đã chi. Payback dài hơn đường băng tiền mặt của bạn là một cái bẫy: khách sẽ sinh lời sau khi bạn đã hết tiền. Hãy so {Payback} tháng với Runway {Runway} tháng của bạn.

---

### KN-14. Đòn bẩy hoạt động (Degree of Operating Leverage — DOL)

* **(a) Trực giác:** **cái đòn bẩy vật lý**: doanh thu là lực ở đầu ngắn, lợi nhuận là chuyển động ở đầu dài. Định phí càng cao thì cánh tay đòn càng dài — đẩy nhẹ cũng bay lên, nhưng tụt nhẹ cũng rơi mạnh. Hoạt ảnh: kéo thanh trượt doanh thu ±10%, nhìn cột lợi nhuận nhảy.
* **(b) Quy tắc ngón tay:** *"Định phí càng cao, lãi và lỗ càng bị nhân lên. DOL = 5 nghĩa là doanh thu −10% thì lợi nhuận −50%."*
* **(c) Công thức:**
  ```
  DOL = Tổng lãi góp / Lợi nhuận hoạt động (EBIT)
  % thay đổi EBIT ≈ DOL × % thay đổi doanh thu   (quanh mức sản lượng hiện tại)
  ```
  *Lưu ý học thuật:* mẫu số là **EBIT**, nên định phí dùng để tính EBIT **không được gồm lãi vay**. Nếu định phí có lãi vay thì con số thu được là đòn bẩy tổng hợp, không phải DOL — xem Mục 10, vấn đề #3.
* **Microcopy tooltip:**
  > **Đòn bẩy hoạt động (DOL)**
  > DOL của quán bạn là {DOL}: doanh thu tăng 10% thì lợi nhuận hoạt động tăng khoảng {DOL×10}%, nhưng giảm 10% thì lợi nhuận cũng bay đi {DOL×10}%. Con số này cao vì định phí {FixedCost} đồng/tháng của bạn lớn so với lãi góp. Đòn bẩy không xấu — nhưng nó đòi bạn phải có biên an toàn và tiền dự phòng.

---

### KN-15. Hiệu quả vốn đầu tư (ROIC) so với chi phí vốn (WACC)

* **(a) Trực giác:** **máy ép nước mía**: vốn đầu tư là mía cho vào, NOPAT là nước chảy ra. ROIC là tỷ lệ nước/mía. WACC là **giá mía** — nếu nước bán ra không đủ bù giá mía, càng ép càng lỗ. Hoạt ảnh 2 vòi: vòi xanh (ROIC) cao hơn vòi xám (WACC) thì có giá trị thặng dư đọng lại.
* **(b) Quy tắc ngón tay:** *"Mỗi đồng vốn phải kiếm được nhiều hơn giá của chính đồng vốn đó. Nếu không, đừng mở thêm."*
* **(c) Công thức:**
  ```
  NOPAT = EBIT × (1 − thuế suất)
  Vốn đầu tư (Invested Capital) = Tài sản cố định ròng + Vốn lưu động hoạt động ròng
  ROIC = NOPAT / Vốn đầu tư × 100%
  Giá trị thặng dư = (ROIC − WACC) × Vốn đầu tư
  ```
  *Ba cảnh báo bắt buộc:* (1) phải dùng **NOPAT** (sau thuế), không dùng lợi nhuận ròng kế toán; (2) **vốn đầu tư phải gồm vốn lưu động**, không chỉ CapEx — nếu bỏ qua, ROIC bị thổi phồng; (3) không được annualize từ **một tháng tốt** — xem Mục 10, vấn đề #5.
* **Microcopy tooltip:**
  > **ROIC so với WACC**
  > Bạn đã bỏ {InvestedCapital} đồng vốn (gồm thiết bị, tiền cọc và vốn lưu động) và tạo ra {NOPAT} đồng lợi nhuận sau thuế trong 12 tháng gần nhất, tức ROIC {ROIC}%. Chi phí vốn của bạn là {WACC}% — khoảng cách {spread} điểm phần trăm chính là giá trị bạn tạo ra (hoặc phá hủy). ROIC tính trên một tháng đẹp sẽ nói dối: hãy dùng ít nhất 6 tháng.

---

### KN-16. Chi phí chìm (Sunk Cost)

* **(a) Trực giác:** **tấm vé đã xé**: game hiện 2 ô. Ô "Còn tính được" (tiền sẽ chi/thu từ hôm nay trở đi) sáng và kéo-thả được. Ô "Không còn tính được" (CapEx đã chi, nội thất đã làm) **bị mờ và khóa** — người chơi không thể kéo nó vào bài toán quyết định. Chính cảm giác *không bấm được* là bài học.
* **(b) Quy tắc ngón tay:** *"Tiền đã chi không đòi lại được bằng cách chi thêm. Chỉ so các dòng tiền từ hôm nay trở đi."*
* **(c) Công thức (quy tắc quyết định, không phải công thức số):**
  ```
  Chọn phương án tối đa hóa:  Σ (dòng tiền tương lai còn tránh được / còn thu được)
  CapEx đã chi: KHÔNG xuất hiện trong phép so sánh.
  Giá trị thanh lý và tiền cọc mất: CÓ xuất hiện (chúng là dòng tiền tương lai).
  ```
* **Microcopy tooltip:**
  > **Chi phí chìm (Sunk Cost)**
  > Bạn đã chi {SunkCapEx} đồng cho mặt bằng và nội thất này — số tiền đó đã đi và không quyết định được gì nữa. Phép so sánh đúng chỉ gồm những gì còn thay đổi được: {MonthlyBurn} đồng lỗ mỗi tháng nếu ở lại, so với {DepositLoss} đồng mất cọc và {SalvageValue} đồng thu về nếu rời đi. Cảm giác "tiếc" là thật, nhưng nó không nằm trong bảng tính.

---

### KN-17. Phân biệt Doanh thu — Lợi nhuận — Tiền mặt

* **(a) Trực giác:** **ba cái bình nối bằng ống có van**. Bình 1 (doanh thu) đầy nhanh; van sang bình 2 (lợi nhuận) hẹp vì chi phí; van sang bình 3 (tiền mặt) có **độ trễ** — nước chỉ chảy sau 10 ngày. Người chơi thấy bình 1 đầy mà bình 3 cạn.
* **(b) Quy tắc ngón tay:** *"Doanh thu là điểm số. Lợi nhuận là ý kiến. Tiền mặt là sự thật."*
* **(c) Công thức (bảng đối chiếu bắt buộc trong Post-Mortem):**
  ```
  Tiền mặt tăng trong kỳ = Lợi nhuận ròng
                         + Khấu hao (không chạm két)
                         − Tăng khoản phải thu
                         − Tăng tồn kho
                         + Tăng khoản phải trả
                         − CapEx
                         + Vay ròng / Góp vốn ròng
  ```
* **Microcopy tooltip:**
  > **Doanh thu, lợi nhuận và tiền mặt**
  > Tháng này bạn ghi nhận {Revenue} doanh thu, lãi {NetIncome} trên sổ sách, nhưng két chỉ tăng {CashDelta}. Phần lệch {gap} đồng đang nằm ở ba chỗ: tiền App chưa về ({AR}), hàng trong kho ({Inventory}) và tiền bạn đã chi mua thiết bị ({CapEx}). Bấm "Giải phẫu Dòng tiền" để xem từng đồng đi đâu.

---

### 5.2. Bảng tra nhanh 3 lớp (dùng cho đội UI khi dựng tooltip)

| Mã | Khái niệm | Ẩn dụ trực giác | Heuristic (hiện ở màn quyết định) | Mở khóa |
| :--- | :--- | :--- | :--- | :--- |
| KN-01 | CM | Hũ trả tiền thuê nhà | "Giá khách trả trừ mọi thứ chỉ phát sinh khi có đơn" | Tuần 1 |
| KN-02 | BEP | Đường kẻ vàng trên biểu đồ | "Định phí chia lãi góp mỗi ly" | Tuần 4 |
| KN-03 | DIO | Nhãn tuổi trên lô hàng | "Hàng trong kho là tiền đang ngủ" | Tuần 3 |
| KN-04 | DSO | Băng chuyền tiền chạy chậm | "Bán được chưa phải thu được" | Tuần 2 |
| KN-05 | DPO | Cái ô che mưa | "Mỗi ngày được nợ là một ngày không phải vay" | Tuần 3 |
| KN-06 | CCC | Thanh 3 đoạn + cái hố | "Số ngày tiền rời két trước khi quay về" | Tháng 2 |
| KN-07 | FCF | Bể nước 2 vòi | "Tiền bán hàng trừ tiền phải chi để giữ quán" | Tháng 4 |
| KN-08 | Cash Runway | Đồng hồ nhiên liệu | "Két chia cho tiền mất mỗi tháng" | Tuần 4 |
| KN-09 | OC | Hai màn hình song song | "Đừng so với 0, so với phương án đã bỏ qua" | Tháng 2 |
| KN-10 | EP | Cân thăng bằng | "Lãi kế toán trừ cái bạn đã bỏ qua" | Tháng 2 |
| KN-11 | CAC | Phễu có giá vé | "Chia cho khách MỚI" | Tháng 2 |
| KN-12 | LTV / LTV:CAC | Cây cho quả | "Lãi góp cả đời khách > tiền lôi họ về" | Tháng 3 |
| KN-13 | CAC Payback | Thanh nạp pin | "Bao nhiêu tháng để khách trả lại tiền quảng cáo" | Tháng 3 |
| KN-14 | DOL | Đòn bẩy vật lý | "Định phí cao thì lãi lỗ bị nhân lên" | Tháng 3 |
| KN-15 | ROIC vs WACC | Máy ép nước mía | "Mỗi đồng vốn phải kiếm hơn giá của nó" | Tháng 5 |
| KN-16 | Sunk Cost | Tấm vé đã xé (ô bị khóa) | "Chỉ so dòng tiền từ hôm nay trở đi" | Tháng 4 |
| KN-17 | DT/LN/Tiền | Ba bình nối ống | "Doanh thu là điểm số, tiền mặt là sự thật" | Tuần 2 |

---

## 6. THIẾT KẾ POST-MORTEM ANALYZER (TRÌNH GIẢI PHẪU HẬU KIỂM)

### 6.1. Vai trò giáo dục

Post-Mortem không phải bảng điểm. Nó là **công cụ khái niệm hóa (conceptualization)** trong vòng Kolb: người chơi vừa trải nghiệm (bán hàng), vừa quan sát (thấy két cạn), và Post-Mortem là nơi họ **đặt tên** cho cơ chế rồi mang sang kỳ sau thử lại.

Nguyên tắc tối cao: **không bao giờ nói "bạn sai" mà không chỉ ra bạn sai từ giây nào, bằng số của chính bạn, và điều gì đã khả thi vào giây đó.**

### 6.2. Khung chuẩn 6 phần

| Phần | Tên phần | Nội dung bắt buộc | Giới hạn độ dài | Lỗi phải tránh |
| :--- | :--- | :--- | :--- | :--- |
| **1** | **Ảnh chụp trước quyết định** (Baseline) | 4–6 chỉ số của quán tại thời điểm T0: doanh thu, CM, BEP, tiền mặt, Runway, CCC. Không bình luận. | 1 bảng | Không được dùng số trung bình ngành thay số của người chơi |
| **2** | **Bạn đã chọn gì & đã dự đoán gì** | Lựa chọn thực tế + con số người chơi đã nhập ở prompt "Dự đoán của bạn" + độ lệch | 3 dòng | Không chế dự đoán nếu người chơi bỏ trống |
| **3** | **Thực tế đã xảy ra** | Hai bảng song song: **(a) Lợi nhuận** và **(b) Tiền mặt**. Luôn có cả hai, vì bài học trung tâm của game nằm ở khoảng lệch giữa chúng. | 2 bảng | Không được chỉ hiện P&L |
| **4** | **Điểm quyết định gốc** | Chuỗi nhân quả ngược từ kết quả về quyết định gốc, có dấu thời gian (ngày game). Tách rõ **phần ngoại sinh** (mưa, đối thủ) và **phần nội sinh** (quyết định của bạn), kèm tỷ lệ đóng góp. | 1 sơ đồ chuỗi + 1 bảng 2 cột | Không gộp may-rủi vào năng lực; không quy mọi thứ cho người chơi |
| **5** | **Phản thực (Counterfactual)** | 2–3 nhánh "nếu bạn làm X thì…", mỗi nhánh có số. **Chỉ được dùng thông tin mà người chơi đã có vào thời điểm T0.** | 1 bảng so sánh | Không dùng thông tin hậu nghiệm (ví dụ "nếu bạn biết sẽ mưa") |
| **6** | **Một việc làm tiếp & khái niệm vừa mở** | Đúng **một** hành động cụ thể cho 7 ngày tới + tên khái niệm vừa mở khóa + 1 heuristic để nhớ | 3 dòng | Không đưa danh sách 5 việc; người chơi sẽ không làm việc nào |

### 6.2bis. Khuôn mẫu kỹ thuật chuẩn — PostMortemRM/FormulaStepRM (khóa + Args, tách khỏi câu chữ)

**Áp dụng bắt buộc (v0.4):** mọi Post-Mortem trong tài liệu này — kể cả Ví dụ hoàn chỉnh 1–4 ở §6.5, §6.6, §19.4, §19.5, Post-Mortem nhập khẩu §25.6, và mọi Post-Mortem viết thêm sau này — phải tuân theo khuôn này khi chuyển sang dữ liệu đưa vào code. Nội dung sư phạm (câu chữ tiếng Việt/tiếng Anh) vẫn do Giảng viên viết như trước; điều đổi là **câu chữ không được gán trực tiếp vào `PostMortemRM`/`FormulaStepRM`** — nó chỉ gán vào resource file theo khóa, đúng thiết kế `LabelKey`/`ExpressionKey`/`NameKey` trung lập ở §7.4 của `04_technical_architecture_spec.md` và tách T-08.

**(a) Cấu trúc khóa + tham số** — đây là những gì `PostMortemEngine` build và gửi cho UI, không chứa một câu tiếng Việt/tiếng Anh nào:

```
PostMortemRM {
  TitleKey = "postmortem.<scope>.title"
  TitleArgs = [ <tên_tham_số>: "<giá_trị>", ... ]

  Sections = [
    {
      SectionKey = "postmortem.<scope>.<section>.header"
      HeaderArgs = [ ... ]
      Rows = [
        {
          LabelKey = "postmortem.<nguồn>.label"
          BasisKey = "postmortem.<nguồn>.basis"
          BasisArgs = [ ... ]
          ImpactQty = <số>
          ImpactPct = <số>
          Controllable = <true|false|null>
        },
        ...
      ]
      ClosingKey = "postmortem.<scope>.<section>.closing"
      ClosingArgs = [ ... ]   // dùng đúng số liệu, không hard-code câu
    }
  ]

  CmBreakdown = FormulaStepRM {
    LabelKey = "formula.<tên>.breakdown"
    ExpressionKey = "formula.<tên>.expression"
    Args = [ ... ]
    Children = [
      FormulaStepRM { LabelKey = "formula.<tên>.step.<a>", Args = [ ... ] },
      FormulaStepRM { LabelKey = "formula.<tên>.step.<b>", Args = [ ... ] },
      FormulaStepRM { LabelKey = "formula.<tên>.step.result", Args = [ ... ] }
    ]
  }
}
```

**(b) Resource file — mỗi khóa ở (a) phải có đúng 1 dòng trong bảng `vi`/`en`:**

| Khóa | `vi` | `en` |
| :--- | :--- | :--- |
| `postmortem.<scope>.title` | câu tiếng Việt, tham số dạng `{<tên_tham_số>}` | câu tiếng Anh tương đương |
| `postmortem.<nguồn>.label` | tên nguồn, không phán xét (xem §6.3 nguyên tắc 6) | bản dịch tương đương |
| `postmortem.<nguồn>.basis` | câu cơ sở, tham số hóa | bản dịch tương đương |
| `formula.<tên>.step.<x>` | tên bước công thức, tham số hóa | bản dịch tương đương |

Ví dụ áp dụng đầy đủ (Ví dụ hoàn chỉnh 3 — bị đối thủ hạ giá, §19.4): xem khuôn mẫu chi tiết đã viết sẵn ở `05_cross_review_lecturer.md` Mục 1(a)/(b) — khuôn đó là bản triển khai cụ thể của mẫu tổng quát trên, dùng làm tham chiếu khi viết lại Kịch bản 1 (§6.5), Kịch bản 4 (§6.6), PM-Tương tác thứ 2 (§19.5) và Post-Mortem nhập khẩu (§25.6) theo đúng cấu trúc này.

**Quy tắc chuyển đổi (áp dụng khi viết lại các ví dụ cũ):**
1. Mọi câu trong khung 6 phần (§6.2) và Phần 3b (§19.2) chuyển thành `...Key` + resource 2 cột.
2. Mọi số liệu cụ thể (giá, %, ngày) chuyển thành `Args`, không ghép vào câu.
3. Không dùng `string.Format` trực tiếp trong `PostMortemEngine` — build qua `LocalizedText` (đúng §15.5 tài liệu kiến trúc).
4. Định nghĩa "Xong" (Definition of Done) cho nội dung Post-Mortem: **không có câu tiếng Việt/tiếng Anh cứng nào nằm trong `PostMortemRM`/`FormulaStepRM`** — chỉ khóa và `Args`.

### 6.3. Mười nguyên tắc viết Post-Mortem (dùng làm checklist QA nội dung)

| # | Nguyên tắc | Kiểm tra |
| :--- | :--- | :--- |
| 1 | **Chỉ dùng số liệu của chính người chơi** | Mọi con số phải truy được về một bản ghi telemetry |
| 2 | **Luôn có cả P&L và tiền mặt** | Hai bảng ở phần 3 |
| 3 | **Chỉ rõ điểm quyết định có dấu thời gian** | "Ngày 47, 09:12 — bạn ký hợp đồng gói đẩy hiển thị" |
| 4 | **Phản thực phải khả thi tại T0** | Không viện dẫn thông tin mà lúc đó người chơi không thể biết |
| 5 | **Tách ngoại sinh / nội sinh có định lượng** | "Doanh thu giảm 35%: 22 điểm % do mưa, 13 điểm % do bạn cắt ca giờ cao điểm" |
| 6 | **Không phán xét đạo đức** | Cấm các từ: "sai lầm ngớ ngẩn", "lẽ ra bạn phải", "tham lam" |
| 7 | **Tối đa 1 công thức/phần, tối đa 3 công thức/báo cáo** | Đếm |
| 8 | **Phải có Post-Mortem cho THÀNH CÔNG** | Mỗi mốc thành công (vượt BEP, CCC âm, EP dương) có báo cáo riêng |
| 9 | **Nêu giả định đơn giản hóa** | Một dòng cuối: "Mô hình này giả định…" (≤ 2 giả định quan trọng nhất) |
| 10 | **Độ dài tối đa 1 màn hình cuộn 1,5 lần** | Nếu dài hơn, chuyển phần phụ sang tab "Xem chi tiết" |

### 6.4. Ba loại Post-Mortem và trigger

| Loại | Trigger | Khung dùng | Tần suất tối đa |
| :--- | :--- | :--- | :--- |
| **PM-Quyết định** | Kết thúc chu kỳ đánh giá của một lựa chọn lớn (ký hợp đồng, chiến dịch, CapEx) | 6 phần đầy đủ | ≤ 2 lần/tháng game |
| **PM-Thành công** | Vượt BEP lần đầu; CCC chuyển âm; EP dương lần đầu; Runway > 6 tháng | 6 phần, phần 4 đổi thành "Vì sao bạn thắng: năng lực hay thời vận" | ≤ 1 lần/tháng game |
| **PM-Định kỳ** | Đóng sổ tháng | Rút gọn 3 phần (1, 3, 6) | 1 lần/tháng game |

> **Quy tắc chống bội thực:** tổng tối đa **3 Post-Mortem/tháng game**. Nếu nhiều sự kiện cùng đến, hệ thống xếp hàng và chọn sự kiện có **giá trị học tập cao nhất** = (khoảng cách giữa dự đoán và thực tế) × (số LO liên quan chưa đạt).

---

### 6.5. VÍ DỤ HOÀN CHỈNH 1 — Chiến dịch "Siêu Sale trên App Giao Hàng"
*(bám theo Kịch bản 1, PHẦN 6 tài liệu gốc; điều chỉnh cho MVP: 1 cửa hàng, Khu Phố Đại Học, tháng game thứ 3)*

---

> ## BÁO CÁO GIẢI PHẪU HẬU KIỂM
> ### Chiến dịch "Gói đẩy hiển thị độc quyền" — Tháng 3 (ngày 61 → ngày 90)

> ### Phần 1 — Ảnh chụp quán bạn trước khi ký (ngày 60)
>
> | Chỉ số | Giá trị | Đọc thế nào |
> | :--- | :--- | :--- |
> | Sản lượng | 3.500 ly/tháng | Ổn định 3 tuần liền |
> | Giá bán | 50.000 VNĐ/ly | Bán tại quán, thu tiền ngay |
> | Biến phí/ly | 18.000 VNĐ | Nguyên liệu + bao bì |
> | Lãi góp (CM) | 32.000 VNĐ/ly — %CM = 64% | Mỗi ly góp 32.000 vào định phí |
> | Định phí | 90.000.000 VNĐ/tháng | Thuê + lương cứng + khấu hao |
> | Điểm hòa vốn | 2.813 ly/tháng | Bạn đang trên BEP 24,4% |
> | Lợi nhuận tháng 2 | +22.000.000 VNĐ | 3.500 × 32.000 − 90.000.000 |
> | Tiền mặt đầu tháng 3 | 150.000.000 VNĐ | |
> | CCC | −10 ngày | DIO 5 + DSO 0 − DPO 15 |
>
> ### Phần 2 — Bạn đã chọn gì, và bạn đã dự đoán gì
>
> * **Ngày 61, 10:40** — bạn ký gói đẩy hiển thị: **giảm giá bán 40%**, chịu **hoa hồng App 25% tính trên giá niêm yết gốc**, App cam kết đưa sản lượng lên 9.000 ly/tháng.
> * **Dự đoán của bạn:** lợi nhuận tháng 3 ≈ **+60.000.000 VNĐ**.
> * **Thực tế:** **−109.500.000 VNĐ**. Độ lệch: **169.500.000 VNĐ** — lớn nhất trong 3 tháng bạn đã chơi.
>
> ### Phần 3 — Thực tế đã xảy ra
>
> **(a) Bảng lợi nhuận**
>
> | Khoản mục | Tính toán | Số tiền |
> | :--- | :--- | :--- |
> | Giá khách thực trả | 50.000 × (1 − 40%) | 30.000 VNĐ/ly |
> | Hoa hồng App | 50.000 × 25% *(tính trên giá gốc)* | −12.500 VNĐ/ly |
> | Biến phí nguyên liệu + bao bì | | −18.000 VNĐ/ly |
> | **Lãi góp mỗi ly** | 30.000 − 12.500 − 18.000 | **−500 VNĐ/ly** |
> | Tổng lãi góp | 9.000 ly × (−500) | −4.500.000 VNĐ |
> | Định phí | | −90.000.000 VNĐ |
> | Lương tăng ca do quá tải đơn | | −15.000.000 VNĐ |
> | **Lợi nhuận ròng tháng 3** | | **−109.500.000 VNĐ** |
>
> Doanh thu danh nghĩa của bạn **tăng từ 175.000.000 lên 270.000.000 VNĐ (+54%)**. Đó là con số bạn nhìn thấy suốt tháng.
>
> **(b) Bảng tiền mặt**
>
> | Khoản mục | Số tiền |
> | :--- | :--- |
> | Lợi nhuận ròng | −109.500.000 |
> | Cộng lại khấu hao (không chạm két) | +12.000.000 |
> | Tăng khoản phải thu từ App (DSO 0 → 10 ngày) | −52.500.000 |
> | Tăng tồn kho (COGS/ngày từ 2,1 lên 5,4 triệu) | −16.500.000 |
> | Tăng khoản phải trả nhà cung cấp (nguồn tiền) | +49.500.000 |
> | **Tiền mặt két giảm trong tháng** | **−117.000.000** |
> | Tiền mặt cuối tháng 3 | 150.000.000 − 117.000.000 = **33.000.000** |
> | **Cash Runway còn lại** | 33.000.000 / 117.000.000 = **0,28 tháng ≈ 8 ngày** |
>
> CCC của bạn đi từ **−10 ngày lên 0 ngày**: trước đây nhà cung cấp tài trợ vốn lưu động cho bạn, giờ bạn tự tài trợ.
>
> ### Phần 4 — Điểm quyết định gốc
>
> **Chuỗi nhân quả:**
>
> `Ngày 61: ký điều khoản "hoa hồng 25% trên giá GỐC"` → `Giá thực thu 30.000 nhưng phí vẫn tính trên 50.000` → `CM/ly = −500` → `Mỗi ly bán thêm làm lợi nhuận giảm 500 đồng` → `9.000 ly = −4.500.000 lãi góp` → `Đơn tăng gấp 2,6 lần gây quá tải bếp → tăng ca 15.000.000` → `Lỗ 109.500.000` → `Runway 8 ngày`
>
> | Ngoại sinh (ngoài tầm bạn) | Nội sinh (do quyết định của bạn) |
> | :--- | :--- |
> | App yêu cầu tính phí trên giá gốc — đây là điều khoản tiêu chuẩn của họ (0% kết quả) | Nhận mức giảm giá 40% **cộng dồn** với hoa hồng 25% giá gốc (**84% khoản lỗ**) |
> | Sản lượng tăng thật như App cam kết — họ không lừa bạn (0%) | Áp dụng cho **toàn bộ menu** thay vì một món/một gói thử nghiệm (**11%**) |
> | | Không xếp thêm ca bếp trước khi đơn tăng (**5%** — phần tăng ca) |
>
> **Điểm quyết định gốc: ngày 61, 10:40.** Bạn đã có đủ thông tin để tính CM/ly ngay tại màn đàm phán: cả ba con số (30.000 / 12.500 / 18.000) đều hiện trên hợp đồng. Bạn đã không bấm **What-If Simulator** trước khi ký.
>
> ### Phần 5 — Nếu bạn làm khác
>
> | Nhánh | Bạn đã có thể làm gì tại ngày 61 | Lãi góp/đơn | Lợi nhuận tháng 3 | Tiền mặt cuối tháng |
> | :--- | :--- | :--- | :--- | :--- |
> | **Thực tế (A)** | Giảm 40% toàn menu, phí 25% trên giá gốc | −500 | −109.500.000 | 33.000.000 |
> | **Phản thực 1 — Không làm gì** | Giữ nguyên giá, bỏ gói đẩy | +32.000 | +22.000.000 | ~165.000.000 |
> | **Phản thực 2 — Đàm phán lại một điều khoản** | Giữ giảm 40% nhưng yêu cầu phí 25% **trên giá sau giảm** (30.000 × 25% = 7.500) | +4.500 | 9.000 × 4.500 − 105.000.000 = **−64.500.000** | ~85.000.000 |
> | **Phản thực 3 — Đóng gói lại (Bundling)** | Combo 1 nước + 1 bánh mini, niêm yết 75.000, giảm 20% còn 60.000; giá vốn combo 24.000; phí 25% trên giá sau giảm = 15.000. Sản lượng 5.000 combo App + 2.500 ly tại quán | +21.000/combo | (2.500×32.000) + (5.000×21.000) − 90.000.000 − 10.000.000 = **+85.000.000** | ~210.000.000 |
>
> Đáng chú ý: **Phản thực 2** — chỉ đổi *một dòng* trong hợp đồng (phí tính trên giá nào) đã chuyển CM từ −500 lên +4.500, tức giảm lỗ 45.000.000 VNĐ. Nhưng nó **vẫn lỗ**, vì mức giảm giá 40% là quá sâu so với %CM 64% của bạn. Chỉ **Phản thực 3** vừa giữ CM dương vừa dùng được định phí 90.000.000 làm đòn bẩy.
>
> ### Phần 6 — Một việc làm trong 7 ngày tới
>
> * **Việc cần làm:** mở lại hợp đồng App và đổi điều khoản phí sang "tính trên giá sau giảm", hoặc rút giảm giá từ 40% xuống ≤ 20%. Bất kỳ phương án nào đưa CM/ly về trên 0 trước ngày 97 — vì Runway của bạn chỉ còn 8 ngày.
> * **Khái niệm vừa mở khóa:** *Lãi góp theo kênh (Channel Contribution Margin)* và *Doanh thu ≠ Tiền mặt*.
> * **Nhớ lấy một câu:** **"Nếu lãi góp âm, bán càng nhiều lỗ càng nhanh."**
> * *Mô hình này giả định: (1) sản lượng tại quán không bị ăn mòn bởi kênh App; (2) biến phí/ly không đổi theo quy mô.*

---

### 6.6. VÍ DỤ HOÀN CHỈNH 2 — Bẫy Chi phí Chìm vs. Cắt lỗ Pivot
*(bám theo Kịch bản 4, PHẦN 6 tài liệu gốc; điều chỉnh cho MVP: 1 cửa hàng cà phê mặt bằng lớn ở Khu Phố Đại Học, biến cố bão hòa thị trường ở tháng game thứ 4)*

---

> ## BÁO CÁO GIẢI PHẪU HẬU KIỂM
> ### Quyết định "Ở lại hay Pivot" — Tháng 5 (ngày 121 → ngày 150)

> ### Phần 1 — Ảnh chụp quán bạn trước khi quyết định (ngày 120)
>
> | Chỉ số | Giá trị | Đọc thế nào |
> | :--- | :--- | :--- |
> | CapEx đã bỏ ra (ngày 0) | 800.000.000 VNĐ | Mặt bằng lớn + nội thất + thiết bị |
> | Doanh thu tháng 4 | 180.000.000 VNĐ | Giảm từ 290.000.000 ở tháng 2 |
> | %CM bình quân | 55% | Mix: 70% tại quán, 30% kênh App |
> | Tổng lãi góp | 99.000.000 VNĐ/tháng | |
> | Định phí | 130.000.000 VNĐ/tháng | Thuê mặt bằng lớn + 8 nhân sự |
> | **Dòng tiền vận hành** | **−31.000.000 VNĐ/tháng** | Tháng thứ 2 liên tiếp âm |
> | Doanh thu hòa vốn (BEP) | 130.000.000 / 0,55 = **236.363.636 VNĐ/tháng** | Bạn đang **thiếu 24%** so với BEP |
> | Tiền mặt | 150.000.000 VNĐ | |
> | Cash Runway | 150 / 31 = **4,8 tháng** | |
> | Biến cố ngoại sinh | 6 đối thủ mới mở trong bán kính 400m từ ngày 95 | Chỉ số bão hòa khu vực: Đỏ |
>
> ### Phần 2 — Bạn đã chọn gì, và bạn đã dự đoán gì
>
> * **Ngày 121, 21:30** — bạn chọn **Lựa chọn A: ở lại mặt bằng lớn**, vay thêm 150.000.000 VNĐ để chạy quảng cáo và giảm giá sâu kéo khách trở lại. Ghi chú của bạn trong sổ quyết định: *"đã đổ 800 triệu vào đây rồi, không thể bỏ"*.
> * **Dự đoán của bạn:** doanh thu hồi về 260.000.000 VNĐ/tháng, có lãi trở lại từ tháng 6.
> * **Thực tế:** doanh thu 215.000.000 VNĐ/tháng, lỗ **−51.800.000 VNĐ/tháng**. Độ lệch dự đoán doanh thu: **−17%**; độ lệch lợi nhuận: **−90.000.000 VNĐ**.
>
> ### Phần 3 — Thực tế đã xảy ra
>
> **(a) Bảng lợi nhuận (tháng 5)**
>
> | Khoản mục | Tính toán | Số tiền |
> | :--- | :--- | :--- |
> | Doanh thu | Quảng cáo có hiệu lực, lượng khách tăng | 215.000.000 |
> | %CM sau giảm giá sâu | 55% → **48%** (giảm giá ăn trực tiếp vào lãi góp) | |
> | Tổng lãi góp | 215.000.000 × 48% | 103.200.000 |
> | Định phí | không thay đổi một đồng | −130.000.000 |
> | Chi phí marketing tháng | | −25.000.000 |
> | **Lợi nhuận ròng** | | **−51.800.000** |
> | BEP mới | 155.000.000 / 0,48 | **322.916.666 VNĐ/tháng** |
>
> Doanh thu tăng 19% nhưng **điểm hòa vốn tăng 37%**. Bạn đã chạy nhanh hơn, về phía cái đích vừa bị đẩy ra xa hơn.
>
> **(b) Bảng tiền mặt**
>
> | Khoản mục | Số tiền |
> | :--- | :--- |
> | Tiền mặt ngày 120 | 150.000.000 |
> | Vốn vay mới nhận | +150.000.000 |
> | Net burn mỗi tháng | −51.800.000 |
> | **Runway từ ngày 121** | 300.000.000 / 51.800.000 = **5,8 tháng** |
> | Trạng thái dự phóng ngày 295 | Tiền mặt ≈ 0, **nợ ngân hàng 150.000.000 còn nguyên** | |
>
> **Kinh tế khách hàng của chiến dịch:** CAC trong thị trường bão hòa = **65.000 VNĐ/khách mới**; LTV tính trên lãi góp = **80.000 VNĐ** (ghé 1,0 lần/tháng × 2,5 tháng gắn bó × AOV 65.000 × %CM 48%).
>
> ```
> LTV : CAC = 80.000 / 65.000 = 1,23
> ```
>
> Mỗi khách mới để lại **15.000 VNĐ lãi góp sau khi trừ chi phí thu hút** — và số đó **rải trên 2,5 tháng**, tức khoảng 6.000 VNĐ/tháng/khách. Với 25.000.000 VNĐ marketing/tháng bạn mua được khoảng 385 khách mới, đóng góp thêm ~2.300.000 VNĐ/tháng. Định phí của bạn là 130.000.000 VNĐ/tháng.
>
> ### Phần 4 — Điểm quyết định gốc
>
> **Chuỗi nhân quả:**
>
> `Ngày 0: chọn mặt bằng lớn → định phí 130.000.000/tháng → BEP 236.000.000` → `Ngày 95: 6 đối thủ mở, thị trường loãng, doanh thu rơi xuống 180.000.000` → `Ngày 121: tiếc 800.000.000 đã chi → chọn ở lại và vay thêm` → `Giảm giá sâu làm %CM 55% → 48%, BEP vọt lên 322.000.000` → `Lỗ nở từ −31.000.000 lên −51.800.000/tháng` → `Vay 150.000.000 chỉ mua thêm 5,8 tháng, không sửa cấu trúc`
>
> | Ngoại sinh (ngoài tầm bạn) | Nội sinh (do quyết định của bạn) |
> | :--- | :--- |
> | 6 đối thủ mới mở → doanh thu giảm 38% so với đỉnh (**phần lớn cú sốc ban đầu**) | **Ngày 0:** chọn định phí 130.000.000/tháng, đẩy BEP lên 236.000.000 trong một khu nhạy cảm về giá (**nền của mọi rắc rối**) |
> | CAC toàn khu tăng gấp 3 do mọi người cùng chạy quảng cáo | **Ngày 121:** phản ứng bằng cách tăng chi (vay + quảng cáo) thay vì giảm cấu trúc chi phí (**62% khoản lỗ phát sinh thêm**) |
> | | **Ngày 121:** giảm giá sâu khi %CM chỉ còn 55% — mỗi điểm % giảm giá lấy đi gần 2 điểm % lãi góp (**38%**) |
>
> **Điểm quyết định gốc không phải ngày 121 — mà là ngày 0.** Quyết định ngày 121 chỉ là hệ quả của một cấu trúc định phí mà bạn không còn chỗ xoay. Nhưng ngày 121 là **điểm còn sửa được**, và ở đó bạn đã dùng một lý do không có giá trị kinh tế: *800.000.000 VNĐ đã chi*.
>
> **Bảng chi phí chìm — cái gì còn tính được:**
>
> | Khoản mục | Giá trị | Có nằm trong bài toán ngày 121? |
> | :--- | :--- | :--- |
> | CapEx 800.000.000 đã chi cho nội thất | 800.000.000 | **KHÔNG** — đã chi, không đổi được bằng bất cứ quyết định nào hôm nay |
> | Tiền cọc sẽ mất nếu rời đi | 80.000.000 | **CÓ** — dòng tiền ra trong tương lai |
> | Tiền thanh lý bàn ghế thiết bị | +160.000.000 | **CÓ** — dòng tiền vào trong tương lai |
> | Chi phí di dời + lắp bếp mới | 40.000.000 | **CÓ** |
> | Định phí tránh được mỗi tháng nếu rời | 85.000.000/tháng | **CÓ** |
> | Lãi góp mất đi do mất khách tại quán | ~36% doanh thu | **CÓ** |
>
> ### Phần 5 — Nếu bạn làm khác
>
> | Nhánh | Hành động tại ngày 121 | Định phí/tháng | %CM | Doanh thu/tháng | Lợi nhuận/tháng | Tiền mặt sau 6 tháng |
> | :--- | :--- | :--- | :--- | :--- | :--- | :--- |
> | **Thực tế (A)** | Ở lại + vay 150.000.000 + giảm giá sâu | 155.000.000 | 48% | 215.000.000 | **−51.800.000** | ≈ 0, **nợ 150.000.000** |
> | **Phản thực 1 — Ở lại, không vay, cắt định phí** | Giữ mặt bằng, cắt 3 ca part-time + đàm phán giảm thuê 15% | 103.000.000 | 55% | 180.000.000 | **−4.000.000** | ≈ 126.000.000 |
> | **Phản thực 2 — Pivot sang Cloud Kitchen, GIỮ NGUYÊN giá** | Đóng mặt bằng lớn, mất cọc 80.000.000, thanh lý +160.000.000, di dời −40.000.000; thuê bếp trong ngõ 15.000.000, giữ 2 nhân sự | 45.000.000 | **38%** *(100% qua App: hoa hồng 22% + bao bì giao hàng)* | 115.000.000 | **−1.300.000** | ≈ 182.000.000 |
> | **Phản thực 3 — Pivot CÓ định giá lại theo kênh** | Như trên, **cộng thêm** tăng giá kênh App 15% để bù hoa hồng và bỏ 2 món có CM thấp nhất | 45.000.000 | **46%** | 115.000.000 | **+7.900.000** | ≈ **237.400.000** |
>
> **Ba điều cần đọc kỹ ở bảng này:**
>
> 1. **Phản thực 1 gần như cứu được bạn mà không cần pivot gì cả.** Chỉ cắt định phí từ 130 xuống 103 triệu đã đưa lỗ từ −31.000.000 về −4.000.000/tháng. Bạn chưa từng mở màn "Tái cấu trúc định phí" trong suốt tháng 4.
> 2. **Pivot không tự động thắng.** Phản thực 2 — pivot nhưng giữ nguyên giá — **vẫn lỗ nhẹ**, vì chuyển 100% sang kênh App kéo %CM từ 55% xuống 38%. Đây là cái bẫy nối tiếp: bạn hạ được định phí nhưng lại hạ cả lãi góp.
> 3. **Chỉ Phản thực 3 thắng, vì nó sửa cả hai phía.** BEP mới = 45.000.000 / 0,46 = **97.826.086 VNĐ/tháng**; với doanh thu 115.000.000 bạn có **biên an toàn 15%** — lần đầu tiên dương sau 3 tháng. Lưu ý thêm: pivot sang 100% kênh App đẩy DSO từ 3 lên 10 ngày, hút thêm khoảng **23.000.000 VNĐ vốn lưu động một lần** — cần trừ ra khỏi quỹ dự phòng.
>
> ### Phần 6 — Một việc làm trong 7 ngày tới
>
> * **Việc cần làm:** mở màn **Tái cấu trúc định phí** và đưa định phí tháng 6 xuống dưới 103.000.000 VNĐ. Đó là hành động duy nhất mà cả 3 nhánh phản thực đều yêu cầu, và nó không cần bạn đóng cửa hàng.
> * **Khái niệm vừa mở khóa:** *Chi phí chìm (Sunk Cost)* và *Chi phí tránh được (Avoidable Cost)*.
> * **Nhớ lấy một câu:** **"Tiền đã chi không đòi lại được bằng cách chi thêm."**
> * *Mô hình này giả định: (1) 64% khách quen chuyển sang kênh giao hàng khi bạn rời mặt bằng; (2) đối thủ không giảm giá thêm trong 6 tháng tới.*

---

### 6.7. Mẫu Post-Mortem THÀNH CÔNG (khung rút gọn — lấp khoảng trống của tài liệu gốc)

Tài liệu gốc chỉ có Post-Mortem cho tình huống lưỡng nan. Người chơi thắng mà không hiểu vì sao mình thắng sẽ **lặp lại hành vi sai trong lần sau** (reinforcement of luck). Khung PM-Thành công:

| Phần | Nội dung | Ví dụ microcopy |
| :--- | :--- | :--- |
| 1 | Bạn vừa đạt mốc gì | "Ngày 118: lần đầu doanh thu tháng vượt điểm hòa vốn — vượt 24.400.000 VNĐ (11% biên an toàn)." |
| 2 | Phân rã nguyên nhân: giá / lượng / cơ cấu / chi phí | "Trong 24.400.000 vượt BEP: +9.100.000 do bạn tăng giá 2 món (giá), +4.800.000 do lượng khách tăng (lượng), +12.600.000 do combo chiếm 38% đơn (cơ cấu), −2.100.000 do giá vốn sữa tăng (chi phí)." |
| 3 | **Bao nhiêu phần là năng lực, bao nhiêu phần là thời vận** | "Tháng này trời nắng 26/30 ngày — mô hình ước tính 6.200.000 trong mức vượt là do thời tiết. Phần còn lại, 18.200.000, đến từ quyết định của bạn." |
| 4 | Mô hình của bạn mong manh ở đâu | "Biên an toàn 11% nghĩa là doanh thu giảm 11% là bạn về lại hòa vốn. Với DOL = 4,2, giảm 11% doanh thu làm lợi nhuận giảm 46%." |
| 5 | Một việc để biến thắng lợi thành bền vững | "Nâng biên an toàn lên 20% bằng cách giảm định phí hoặc tăng %CM — chọn một." |
| 6 | Khái niệm vừa mở | "*Biên an toàn (Margin of Safety)* vừa được mở khóa trong Báo cáo Tháng." |

---

## 7. KIỂM SOÁT TẢI NHẬN THỨC (COGNITIVE LOAD CONTROL)

### 7.1. Ba loại tải và cách xử lý từng loại

| Loại tải | Trong game là gì | Chiến lược |
| :--- | :--- | :--- |
| **Tải nội tại** (intrinsic) — độ khó bản chất của khái niệm | CCC khó hơn CM vì có 3 biến và yếu tố thời gian | Không giảm được, chỉ **xếp thứ tự** (Mục 3) và **chia nhỏ** (dạy DIO, DSO, DPO riêng trước) |
| **Tải ngoại lai** (extraneous) — do thiết kế UI gây ra | 9 nhóm công thức hiện cùng lúc; số liệu không nhóm; màu sắc vô nghĩa | **Cắt bỏ triệt để** — đây là trọng tâm của mục này |
| **Tải hữu ích** (germane) — nỗ lực hình thành lược đồ | Prompt dự đoán, What-If, Post-Mortem | **Tăng có chủ đích**, nhưng chỉ sau khi tải ngoại lai đã về thấp |

### 7.2. Trần số chỉ số hiển thị đồng thời theo giai đoạn

Quy tắc: **tối đa 7 chỉ số trên một màn hình ở bất kỳ thời điểm nào trong MVP**, trong đó **tối đa 5 ở lớp luôn hiển thị (always-on HUD)**.

| Giai đoạn | Always-on HUD | Dashboard khi mở chủ động | Tổng tối đa cùng lúc | Danh sách chỉ số always-on |
| :--- | :--- | :--- | :--- | :--- |
| **Onboarding (ngày 1–3)** | **2** | 3 | 3 | Tiền mặt; Doanh thu hôm nay |
| **Tuần 1–2** | **3** | 5 | 5 | Tiền mặt; Doanh thu hôm nay; Lãi góp hôm nay |
| **Tuần 3–4** | **3** | 7 | 7 | Tiền mặt; Lãi góp hôm nay; **Đồng hồ Runway** |
| **Tháng 2** | **4** | 9 (chia 2 tab) | 7 trên 1 màn | + Khoảng cách tới BEP |
| **Tháng 3** | **4** | 12 (chia 3 tab) | 7 trên 1 màn | giữ nguyên 4 |
| **Tháng 4–6** | **5** | 16 (chia 4 tab) | 7 trên 1 màn | + Lợi nhuận kinh tế (EP) tháng |

> **Chốt thiết kế:** HUD không bao giờ vượt 5 con số. Mọi chỉ số còn lại nằm trong Máy tính bảng Quản trị, **chia tab theo 4 cấp chu kỳ** (Ngày / Tuần / Tháng / Quý) đúng như PHẦN 5.1 tài liệu gốc — nhưng **chỉ một tab mở tại một thời điểm**.

### 7.3. Cảnh báo "Wall of Numbers" trong thiết kế gốc và cách xử lý

| # | Vị trí trong tài liệu gốc | Vấn đề tải nhận thức | Cách xử lý đề xuất |
| :--- | :--- | :--- | :--- |
| W-1 | **PHẦN 5.2:** *"Hệ thống hiển thị trực tiếp 9 nhóm công thức nền tảng sau trên màn hình phân tích"* | 9 nhóm công thức = khoảng 20 công thức và hơn 30 biến. Vượt giới hạn 5–7 thông tin đồng thời gấp 4–6 lần. Người chơi P2/P3 sẽ đóng màn hình và không bao giờ mở lại. | **Không bao giờ hiển thị 9 nhóm cùng lúc.** Thay bằng: (a) HUD 3–5 số; (b) mỗi chỉ số có nút "Giải phẫu" mở **đúng một** công thức của chỉ số đó; (c) Formula Mode (tắt theo mặc định) mới cho xem danh sách đầy đủ; (d) công thức mở theo lịch ở Mục 3.2. |
| W-2 | **PHẦN 2.2:** 3 con số always-on gồm *Lợi nhuận ròng lũy kế* và *Lợi nhuận kinh tế* | Hai vấn đề: (1) **lệch đơn vị thời gian** — "lũy kế" so với OC tính theo tháng; (2) **EP ở ngày 1 luôn âm rất nặng** (vì CapEx và OC đã chạy nhưng doanh thu chưa có) → tạo cảm giác vô vọng chứ không tạo học tập. | HUD mặc định: **Tiền mặt / Lãi góp hôm nay / Runway**. Lợi nhuận lũy kế chuyển vào tab Tháng. **EP mở khóa cuối tháng 2** và luôn hiển thị **theo tháng**, kèm nhãn rõ "EP tháng này". |
| W-3 | **PHẦN 5.1:** bảng 4 cấp chu kỳ, mỗi cấp 5–6 chỉ số = 22 chỉ số | Nếu dựng thành 1 trang cuộn dài thì đây là wall of numbers kinh điển. | 4 tab, 1 tab mở tại một thời điểm, **mỗi tab tối đa 6 thẻ**, mỗi thẻ 1 con số lớn + 1 dòng diễn giải + 1 mũi tên xu hướng. Chỉ số chưa mở khóa hiện ổ khóa kèm điều kiện mở. |
| W-4 | **PHẦN 5.2 mục 9:** DCF + Terminal Value | 4 khái niệm mới trong 1 công thức, ở thời điểm không kiểm chứng được. | Khóa trong MVP. Thay bằng định giá theo bội số (Mục 3.4). |
| W-5 | **PHẦN 5.2 mục 8:** Burn Multiple | Khái niệm của startup công nghệ; với quán cà phê 1 điểm bán, mẫu số "doanh thu tăng trưởng ròng mới" biến động mạnh theo mùa → chỉ số nhiễu, dễ dạy sai. | Khóa trong MVP. Dùng **Cash Runway** và **Net Burn** — cùng mục đích, trực giác hơn nhiều. |
| W-6 | **PHẦN 2.2:** AR Market Lens hiện đồng thời mật độ người, độ tuổi, thu nhập, bán kính cạnh tranh | 4 lớp dữ liệu chồng lên khung nhìn 3D đang chuyển động = quá tải thị giác. | Mỗi lần chỉ bật **1 lớp**, chọn bằng bánh xe nhanh. Thêm một con số tổng hợp duy nhất: **"Sản lượng khả thi ước tính: X ly/ngày"**, so trực tiếp với BEP. |
| W-7 | **PHẦN 6:** Post-Mortem với 5–8 công thức mỗi báo cáo | Một báo cáo 8 công thức sẽ bị cuộn qua không đọc. | Trần **3 công thức/báo cáo** (Mục 6.3, nguyên tắc 7); công thức còn lại ẩn trong "Xem chi tiết". |
| W-8 | **PHẦN 8:** vòng lặp ngày yêu cầu kiểm tra *CM, BEP, CCC, LTV:CAC, OC* mỗi đêm | 5 chỉ số cấp tháng/tuần bị đưa vào nhịp hằng ngày → lặp lại vô nghĩa (chúng gần như không đổi theo ngày) và gây mệt. | Nhịp đêm chỉ gồm **3 việc**: đối chiếu két, duyệt nhập hàng ngày mai, xem 1 cảnh báo ưu tiên nhất. Các chỉ số cấp tuần/tháng xuất hiện đúng vào **đêm thứ 7** và **đêm cuối tháng**. |

### 7.4. Cơ chế Progressive Disclosure (mở dần)

| Tầng | Tên | Mô tả | Khi nào xuất hiện |
| :--- | :--- | :--- | :--- |
| **T0** | Hiện tượng | Hoạt ảnh 3D, màu sắc, âm thanh. Không có số. | Luôn |
| **T1** | Một con số | Con số lớn + 1 dòng diễn giải bằng tiếng Việt thường | Khi chỉ số đã mở khóa |
| **T2** | Diễn giải | Tooltip 2–3 câu (microcopy ở Mục 5), có số của người chơi | Khi hover / bấm icon "?" |
| **T3** | Giải phẫu | Bảng tính từng bước dẫn tới con số đó | Khi bấm "Giải phẫu Dòng tiền & Cơ hội" |
| **T4** | Công thức | Ký hiệu toán đầy đủ + định nghĩa biến | Chỉ trong Formula Mode hoặc sau 3 lần mở T3 cùng chỉ số |
| **T5** | Mini-lecture | Clip 60–90 giây, có ví dụ Việt Nam | Chỉ khi người chơi **chủ động yêu cầu**, hoặc sau khi mắc cùng một misconception 2 lần |

**Luật mở tầng:** không tầng nào tự động nhảy quá 1 bậc. Game **không bao giờ** đẩy T4 vào mặt người chơi khi họ chưa xem T2 của chỉ số đó.

### 7.5. Thiết kế Onboarding 30 phút đầu (≈ 2,5 ngày game)

Mục tiêu duy nhất của onboarding: **người chơi tự tay tính được lãi góp của một ly cà phê và cảm được rằng tiền mặt có thể cạn.** Không dạy gì khác.

| Phút thực | Ngày game | Hoạt động | Chỉ số hiển thị | LO nhắm tới | Nguyên tắc |
| :--- | :--- | :--- | :--- | :--- | :--- |
| 0–3 | — | Đi bộ trong Khu Phố Đại Học ở góc nhìn thứ nhất. Bấm đồng hồ đếm người qua lại tại 2 mặt bằng. | 1 số: lượt người/giờ | — | Nhập vai trước, số sau |
| 3–7 | — | Chọn 1 trong **2** mặt bằng (không phải 5): ngõ nhỏ 18.000.000/tháng vs mặt tiền 45.000.000/tháng. Hệ thống chỉ hỏi 1 câu: *"Mỗi tháng bạn phải trả bao nhiêu dù không có khách?"* | 2 số: tiền thuê, tiền cọc | LO-13 | Lựa chọn nhị phân; dạy định phí bằng chính câu hỏi |
| 7–10 | — | Trừ tiền cọc + 3 tháng trả trước khỏi vốn. Hoạt ảnh tiền rời két. | 1 số: tiền mặt còn lại | LO-10 | Đau trước, tên sau |
| 10–15 | — | Mua **3** món thiết bị bắt buộc (không mở catalog 20 món). Mỗi món hiện 2 dòng: "trừ két hôm nay" và "khấu hao mỗi tháng". | 2 số | LO-13 | Tách dòng tiền và chi phí ngay từ đầu |
| 15–20 | — | **Đặt giá cho 1 món duy nhất** (cà phê sữa). Thanh CM hiện realtime, đổi màu. Người chơi chơi với thanh trượt giá cho tới khi hiểu. | 3 số: giá, biến phí, CM | LO-01, LO-02 | Khoảnh khắc "aha" cốt lõi của onboarding |
| 20–24 | Ngày 1 | Mở quán. Đứng quầy ở góc nhìn thứ nhất, phục vụ tay 10 khách đầu. Mỗi ly bán ra có đồng xu CM bay vào hũ. | 3 số: tiền mặt, doanh thu hôm nay, lãi góp hôm nay | LO-01 | Dual coding: hình ảnh + số |
| 24–27 | Ngày 1 đêm | Đóng két. Hệ thống hỏi **1 câu kiểm tra ẩn**: *"Hôm nay bạn bán 92 ly. Bạn đoán hũ tiền thuê nhà đã đầy bao nhiêu phần?"* (3 lựa chọn) | 2 số | LO-04 (sơ khai) | Stealth assessment ngay ngày đầu |
| 27–30 | Ngày 2–3 | Tua nhanh 2 ngày với 1 sự cố nhỏ: máy pha hỏng 3 giờ → mất 40 ly. Game chỉ hiện: *"Bạn vừa mất 1.280.000 đồng lãi góp — bằng 7% tiền thuê tháng này."* | 2 số | LO-02 | Chuyển đổi đơn vị sang thứ người chơi đã quan tâm |

**Những thứ bị CẤM trong 30 phút đầu:** từ "khấu hao" (chỉ nói "trừ dần mỗi tháng"), từ "CCC", từ "chi phí cơ hội", bất kỳ công thức có ký hiệu toán, bất kỳ bảng nào quá 4 dòng, kênh App giao hàng (mở ở tuần 2).

### 7.6. Tín hiệu tải quá mức và phản ứng tự động của hệ thống

| Tín hiệu đo được | Ngưỡng | Phản ứng của hệ thống |
| :--- | :--- | :--- |
| Thời gian mở dashboard trung bình | < 4 giây trong 5 lần liên tiếp | Người chơi đang đóng ngay — rút dashboard về 3 thẻ, thêm 1 dòng "việc cần làm" |
| Số tooltip bị bỏ qua (hover < 1 giây) | > 70% trong 1 tuần game | Chuyển sang chế độ hiện tượng (T0–T1), tạm ẩn T2 |
| Số lần bấm "Bỏ qua" ở mini-lecture | ≥ 3 liên tiếp | Tắt mini-lecture tự động trong 2 tuần game, chỉ còn icon |
| Độ lệch dự đoán không giảm | Sau 3 tháng game | Giảm độ khó biến cố, mở lại scaffold: What-If gợi ý sẵn 2 phương án |
| Tỷ lệ pause/phút chơi | > 40% | Dấu hiệu quá tải tính toán — bật "Máy tính nhanh" trong HUD |
| Thoát game trong vòng 2 phút sau Post-Mortem | 2 lần liên tiếp | Rút Post-Mortem về khung 3 phần (1, 3, 6) |

---

## 8. HỆ THỐNG ĐÁNH GIÁ NĂNG LỰC NGƯỜI CHƠI

### 8.1. Sáu nhóm năng lực (Competency Framework)

| Mã | Nhóm năng lực | Câu hỏi năng lực cốt lõi | LO thuộc nhóm |
| :--- | :--- | :--- | :--- |
| **NL-1** | Kinh tế đơn vị & Định giá | "Một đơn vị bán ra có kiếm được tiền không?" | LO-01…LO-06 |
| **NL-2** | Dòng tiền & Vốn lưu động | "Tiền có về kịp để trả không?" | LO-07…LO-12 |
| **NL-3** | Cấu trúc chi phí & Đòn bẩy | "Cấu trúc này chịu được cú sốc bao lớn?" | LO-13…LO-15 |
| **NL-4** | Phân bổ vốn & Chi phí cơ hội | "Đồng vốn này nên đặt ở đâu?" | LO-16…LO-20 |
| **NL-5** | Khách hàng & Tăng trưởng | "Tăng trưởng này có tạo giá trị không?" | LO-21…LO-24 |
| **NL-6** | Kỷ luật ra quyết định | "Bạn quyết định bằng số hay bằng cảm xúc?" | LO-25…LO-28 |

### 8.2. Rubric 4 mức

Ký hiệu mức: **M1 Mới tập — M2 Biết làm — M3 Thành thạo — M4 Chuyên gia**.

#### NL-1 — Kinh tế đơn vị & Định giá

| Mức | Mô tả hành vi quan sát được trong game | Bằng chứng định lượng |
| :--- | :--- | :--- |
| **M1 Mới tập** | Đặt giá theo cảm tính hoặc theo giá đối thủ; không để ý CM; từng để CM âm ≥ 1 lần | CM âm xuất hiện ≥ 1 lần; tỷ lệ mở tooltip CM < 30% |
| **M2 Biết làm** | Luôn giữ CM > 0; biết tính CM khi được nhắc; nhưng chưa phân biệt CM theo kênh | Không có đơn CM âm trong 30 ngày; tính đúng CM khi bị khóa máy tính (sai số ≤ 10%) |
| **M3 Thành thạo** | Chủ động tính CM theo từng kênh trước khi ký hợp đồng; dùng %CM để chọn menu | Dùng What-If trước ≥ 70% quyết định giá; %CM bình quân tăng ≥ 5 điểm % trong 3 tháng |
| **M4 Chuyên gia** | Thiết kế cơ cấu món và bundle để tối đa CM trên **giờ công suất**, không chỉ CM trên đơn | Tự tạo ≥ 1 combo có CM/đơn và CM/giờ cao hơn bán lẻ; giữ CM dương qua 1 cú sốc giá vốn ≥ 15% |

#### NL-2 — Dòng tiền & Vốn lưu động

| Mức | Mô tả hành vi | Bằng chứng định lượng |
| :--- | :--- | :--- |
| **M1** | Coi doanh thu là tiền; bị bất ngờ khi két cạn | ≥ 1 lần vào cảnh báo đỏ thanh khoản; không mở tab Tuần |
| **M2** | Biết xem số dư và Runway; phản ứng khi được cảnh báo | Mở tab Tuần ≥ 2 lần/tháng; không để Runway < 1 tháng sau tháng 3 |
| **M3** | Chủ động quản DIO/DSO/DPO; đàm phán kỳ hạn thanh toán có mục đích | CCC giảm ≥ 5 ngày trong 2 tháng; ≥ 1 lần đàm phán DPO thành công |
| **M4** | Giữ CCC âm bền vững và vượt qua cú sốc cắt công nợ **không cần vay** | CCC ≤ 0 trong ≥ 2 tháng liên tiếp; qua biến cố DPO → 0 mà Runway không xuống dưới 2 tháng |

#### NL-3 — Cấu trúc chi phí & Đòn bẩy

| Mức | Mô tả hành vi | Bằng chứng định lượng |
| :--- | :--- | :--- |
| **M1** | Không phân biệt định phí / biến phí; thuê full-time cho mọi vị trí | Mini-game phân loại < 6/10; tỷ lệ định phí/tổng chi phí > 70% |
| **M2** | Phân loại đúng; biết cắt ca giờ vắng | Mini-game ≥ 8/10; chi phí nhân công/doanh thu giảm ≥ 3 điểm % |
| **M3** | Biết BEP và biên an toàn của mình bất kỳ lúc nào; chọn cấu trúc theo độ biến động dự kiến | Nhập đúng BEP ≥ 3 lần liên tiếp; giữ biên an toàn ≥ 10% trong 2 tháng |
| **M4** | Dùng đòn bẩy có ý thức: tăng định phí khi biên an toàn đủ dày, giảm khi thị trường loãng | ≥ 1 lần chủ động giảm định phí **trước** khi doanh thu sụt; dự đoán đúng biên độ lợi nhuận theo DOL (lệch ≤ 20%) |

#### NL-4 — Phân bổ vốn & Chi phí cơ hội

| Mức | Mô tả hành vi | Bằng chứng định lượng |
| :--- | :--- | :--- |
| **M1** | Coi tiền trong két là tiền rảnh; chi CapEx khi thấy số dư lớn | ≥ 1 lần để Runway sau CapEx < 1 tháng |
| **M2** | Biết giữ quỹ dự phòng khi được nhắc; biết chi phí cơ hội tồn tại | Runway sau CapEx ≥ 2 tháng; mở thẻ OC ≥ 1 lần/tháng |
| **M3** | So sánh các phương án bằng số trước khi chi; dùng EP thay vì lợi nhuận kế toán | ≥ 2 lần từ chối cơ hội có EP âm; nêu được phương án bị loại trong Thẻ Quyết định |
| **M4** | Nhận ra và từ bỏ bẫy chi phí chìm trong vòng ≤ 1 tháng game kể từ khi lỗ dòng tiền | Trong Kịch bản chi phí chìm: chọn phương án tối ưu hóa dòng tiền tương lai và **không** viện dẫn CapEx quá khứ trong ghi chú quyết định |

#### NL-5 — Khách hàng & Tăng trưởng

| Mức | Mô tả hành vi | Bằng chứng định lượng |
| :--- | :--- | :--- |
| **M1** | Đo chiến dịch bằng doanh thu hoặc số khách | Không mở thẻ CAC; gia hạn chiến dịch có LTV:CAC < 1 |
| **M2** | Tính được CAC; biết tách khách mới / khách cũ | Tính đúng CAC sai số ≤ 15%; dừng chiến dịch lỗ trong ≤ 4 tuần game |
| **M3** | Dùng LTV:CAC và CAC Payback để quyết định; so Payback với Runway | Dừng chiến dịch LTV:CAC < 1,5 trong ≤ 2 tuần; ≥ 1 lần nâng AOV thay vì giảm giá |
| **M4** | Tăng trưởng có lãi: nâng LTV (loyalty, tần suất) song song giữ CAC ổn định | LTV:CAC ≥ 3 trong ≥ 2 tháng; tần suất mua lại tăng ≥ 20% không nhờ giảm giá |

#### NL-6 — Kỷ luật ra quyết định

| Mức | Mô tả hành vi | Bằng chứng định lượng |
| :--- | :--- | :--- |
| **M1** | Quyết định ngay, không mô phỏng, không dự đoán | Dùng What-If < 20% quyết định lớn; bỏ trống prompt dự đoán > 60% |
| **M2** | Dùng What-If khi hệ thống nhắc | What-If 20–50%; độ lệch dự đoán trung bình 50–100% |
| **M3** | Chủ động mô phỏng trước mọi quyết định ≥ 50 triệu; đọc Post-Mortem đầy đủ | What-If ≥ 70%; độ lệch dự đoán ≤ 30%; thời gian đọc Post-Mortem ≥ 60 giây |
| **M4** | Tự chẩn đoán đúng điểm quyết định gốc **trước khi** Post-Mortem chỉ ra; tách được may-rủi khỏi năng lực | Bài "Tự chẩn đoán" đúng ≥ 80%; độ lệch dự đoán ≤ 15%; không thay đổi chiến lược sau một tháng xấu thuần ngoại sinh |

### 8.3. Cách tính mức và quy tắc chống ăn may

| Quy tắc | Nội dung |
| :--- | :--- |
| **Bằng chứng kép** | Một mức chỉ được công nhận khi có **ít nhất 2 bằng chứng độc lập** (một hành vi + một kết quả). Chỉ có kết quả tốt mà không có hành vi tương ứng → giữ mức cũ, ghi chú "có thể do thời vận". |
| **Tính bền** | Bằng chứng phải xuất hiện trong **ít nhất 2 kỳ** (2 tuần hoặc 2 tháng tùy chỉ số). |
| **Không tụt mức** | Mức đã đạt không bị tước — tránh làm người chơi sợ thử nghiệm. Nhưng hồ sơ có ghi "cần ôn lại" nếu hành vi mức thấp quay lại ≥ 2 lần. |
| **Mức trần theo tiến độ** | Không thể đạt M4 của NL-4 trước tháng 4 game, vì khái niệm chưa mở khóa. |
| **Chống khai thác (anti-gaming)** | Nếu người chơi lặp đi lặp lại cùng một hành động để farm bằng chứng (ví dụ mở What-If 50 lần/ngày), hệ thống chỉ tính 1 lần/quyết định. |

### 8.4. Chứng chỉ trong game (In-game Certification)

Chứng chỉ gắn vào **thế giới game**, không phải popup. Mỗi chứng chỉ được NPC trao tại một địa điểm 3D và **mở khóa quyền lợi gameplay** — đó là lý do người chơi muốn có nó.

| Mã | Chứng chỉ | Điều kiện (năng lực) | Nơi nhận trong game | Quyền lợi gameplay |
| :--- | :--- | :--- | :--- | :--- |
| **CC-01** | **Giấy phép Định giá** (Pricing License) | NL-1 ≥ M2 | NPC cố vấn ở Hội Doanh nhân Khu Đại Học | Mở Trình tạo Combo (Bundle Builder) |
| **CC-02** | **Chứng nhận Quản trị Két** (Cash Steward) | NL-2 ≥ M2 và chưa từng vỡ nợ | Giao dịch viên ngân hàng trong game | Mở hạn mức thấu chi 100.000.000 VNĐ, lãi ưu đãi |
| **CC-03** | **Huy hiệu Kiến trúc Chi phí** (Cost Architect) | NL-3 ≥ M3 | NPC chủ nhà khi tái đàm phán hợp đồng | Mở quyền đàm phán giảm thuê và điều khoản ưu tiên gia hạn |
| **CC-04** | **Chứng chỉ Phân bổ Vốn** (Capital Allocator) | NL-4 ≥ M3 | Nhà đầu tư thiên thần tại quán cà phê trung tâm | **v0.2:** mở quyền tham gia **Sàn gọi vốn** của shard — được xem cơ hội góp vốn vào quán của người chơi khác và chuyển sang vị thế ARC-02 (mốc M4) |
| **CC-05** | **Chứng nhận Tăng trưởng Có lãi** (Profitable Growth) | NL-5 ≥ M3 | Nhân viên kinh doanh của kênh App | Mở quyền đàm phán điều khoản hoa hồng theo bậc sản lượng |
| **CC-06** | **Danh hiệu Người Ra Quyết định** (Decision Maker) | NL-6 ≥ M3 | Hội đồng Doanh nhân, cuối tháng 6 | Mở Chế độ Khó (biến cố dày hơn, vốn khởi đầu thấp hơn) + bảng xếp hạng theo EP |
| **CC-TN** | **Giấy phép Nhượng quyền** (Franchise License) — mốc tốt nghiệp MVP | Có ≥ 4/6 chứng chỉ cốt lõi (CC-01…CC-06) **và** 6 tháng game hoàn tất với Runway ≥ 3 tháng | Toà nhà Đăng ký Kinh doanh | **v0.2:** mở quyền **bán nhượng quyền kèm SOP cho người chơi khác** (mốc M5) — tức chuyển từ người học sang người dạy, xem §21.3 |
| **CC-07** | **Chứng nhận Đàm phán** (Contract Reader) — *mới ở v0.2* | NL-7 ≥ M2 | Phòng Công chứng trong game | Mở quyền ký các loại hợp đồng bậc 4–6 (vay có bảo đảm, nhượng quyền, góp vốn) |
| **CC-08** | **Chứng nhận Thẩm định** (Due Diligence) — *mới ở v0.2* | NL-8 ≥ M2 | Công ty kiểm toán trong game | Mở quyền yêu cầu **gói dữ liệu xác thực từ ledger** của đối tác tiềm năng (§18.4) |
| **CC-09** | **Hồ sơ Tuân thủ Vàng** (Gold Compliance) — *mới ở v0.2* | NL-9 ≥ M3 và điểm vệ sinh ≥ 95% trong 3 tháng | Đoàn Thanh tra Liên ngành | Miễn nhiễm review bẩn trong 30 ngày game; phản đòn tố cáo sai (§20.4) |

> **Nguyên tắc trao chứng chỉ:** NPC trao chứng chỉ phải **đọc ra bằng chứng của chính người chơi**: *"Ba tháng liền bạn giữ chu kỳ tiền mặt âm 4 ngày và vượt qua cú cắt công nợ mà không cần vay. Cái này không phải may."*

### 8.5. Bài kiểm tra ẩn trong gameplay (Stealth Assessment)

Nguyên tắc: **mọi câu hỏi phải là một hành động người chơi dù sao cũng phải làm.** Không có màn hình nào mang tiêu đề "Câu hỏi" hay "Kiểm tra".

| Mã | Hình thức | Cài vào đâu (ngụy trang) | Đo LO/NL | Ví dụ microcopy |
| :--- | :--- | :--- | :--- | :--- |
| SA-01 | **Dự đoán trước quyết định** | Ô bắt buộc trong hợp đồng: "Ghi con số bạn kỳ vọng để đối chiếu cuối kỳ" | LO-25, NL-6 | *"Trước khi ký, ghi lại con số bạn kỳ vọng — cuối tháng hệ thống sẽ đối chiếu giúp bạn. Lợi nhuận tháng tới bạn đoán là bao nhiêu?"* |
| SA-02 | **Đặt chỉ tiêu cho nhân viên** | Họp giao ca đầu ngày: người chơi phải nhập mục tiêu ly/ngày | LO-04 (BEP) | *"Hôm nay bạn muốn giao chỉ tiêu bao nhiêu ly cho ca sáng? (Hòa vốn cả tháng cần bao nhiêu ly mỗi ngày?)"* |
| SA-03 | **Duyệt đơn nhập hàng** | Cuối ngày, chọn số lượng nhập cho mai | LO-08 (DIO) | *"Dự báo mai mưa. Bạn nhập bao nhiêu kg? Tồn hiện tại đủ cho {DIO} ngày."* |
| SA-04 | **Đối chiếu két** | Nhập số tiền thực đếm trong két trước khi hệ thống hiện số đúng | LO-07 | *"Đếm tiền trong két rồi nhập vào đây. Hệ thống sẽ so với POS."* |
| SA-05 | **Khóa máy tính nhanh 1 lần/tuần** | Thanh CM hiện dấu "?" thay vì số; người chơi tự nhẩm rồi nhập | LO-03 | *"Hôm nay bạn tự tính nhé — nhập lãi góp bạn tính được, rồi mình kiểm tra cùng nhau."* |
| SA-06 | **Phân loại chi phí khi làm ngân sách** | Màn lập ngân sách tháng: kéo khoản mục vào 2 rổ | LO-13 | *"Kéo từng khoản vào đúng rổ: 'Phải trả dù không có khách' và 'Chỉ phát sinh khi có đơn'."* |
| SA-07 | **Chọn điều khoản hợp đồng** | Mỗi hợp đồng NPC có 2–3 điều khoản, 1 trong đó bất lợi nhưng được nói hay | LO-05, LO-12, NL-6 | *"Nhà cung cấp đưa 2 phương án: giảm 6% giá vốn nếu trả ngay, hoặc giữ giá và nợ 20 ngày. Bạn chọn?"* |
| SA-08 | **Tự chẩn đoán trước Post-Mortem** | Ngay trước khi mở Post-Mortem: "Bạn nghĩ nguyên nhân chính là gì?" 4 lựa chọn | LO-26, NL-6 | *"Trước khi xem giải phẫu — theo bạn, con số nào đã quyết định kết quả tháng này?"* |
| SA-09 | **Nhiệm vụ chuyển giao** | NPC bạn chủ quán bún bò nhờ tư vấn: cùng cấu trúc bài toán, khác ngành và số liệu | Transfer của NL-1..NL-3 | *"Quán bún của anh bán 35.000/tô, nguyên liệu 16.000, thuê 20 triệu. Anh nên bán bao nhiêu tô mỗi tháng?"* |
| SA-10 | **Thang tự tin (calibration)** | Thanh trượt "mức tự tin" cạnh ô dự đoán ở SA-01 | NL-6 | *"Bạn chắc chắn bao nhiêu phần về con số này?"* |

**Tỷ lệ cài đặt:** tối đa **2 bài kiểm tra ẩn/ngày game** và **không cài vào ngày có biến cố lớn** (người chơi đang quá tải). Mỗi bài ≤ 10 giây để trả lời.

**Hồ sơ năng lực hiển thị cho người chơi:** một trang duy nhất gọi là **"Sổ tay Chủ quán"**, hiện 6 thanh năng lực dạng 4 bậc, kèm 1 dòng gợi ý duy nhất: *"Việc bạn chưa từng làm: đàm phán kỳ hạn thanh toán với nhà cung cấp."* Không hiện điểm số dạng 73/100 — tránh biến game thành bài thi.

---

## 9. CHẾ ĐỘ LỚP HỌC (CLASSROOM MODE)

### 9.1. Ba nhu cầu của giảng viên

| Nhu cầu | Mô tả | Mức ưu tiên |
| :--- | :--- | :--- |
| **Giao nhiệm vụ đồng nhất** | Cả lớp phải gặp cùng điều kiện ban đầu và cùng biến cố, nếu không thì không so sánh được | Bắt buộc cho MVP |
| **So sánh kết quả sinh viên** | Xem ai quyết định thế nào, không chỉ ai lãi nhiều | Phần cốt lõi cho MVP |
| **Xuất báo cáo học tập** | Có file mang vào bảng điểm, có bằng chứng theo rubric | MVP ở mức tối thiểu |

### 9.2. Thiết kế chức năng

| Mã | Chức năng | Mô tả | MVP Phase 1 | Để sau |
| :--- | :--- | :--- | :--- | :--- |
| **CM-01** | **Mã lớp & Seed cố định** | Giảng viên tạo mã lớp; mọi ván chơi trong lớp dùng cùng seed ngẫu nhiên → cùng thời tiết, cùng biến cố, cùng hồ sơ ứng viên | **Có** | — |
| **CM-02** | **Bài tập có cấu hình** (Assignment Preset) | Giảng viên chọn: vốn khởi đầu, mặt bằng cho sẵn hay tự chọn, số tháng (ví dụ chỉ 3 tháng), bật/tắt biến cố nào | **Có** (6 preset dựng sẵn) | Trình soạn preset tự do |
| **CM-03** | **Bắt đầu từ trạng thái cho sẵn** (Scenario Start) | Nạp sẵn một quán đang lỗ −31.000.000/tháng để cả lớp làm bài "cắt lỗ hay ở lại" trong 20 phút | **Có** (3 trạng thái: Kịch bản 1, 3, 4 của tài liệu gốc) | Trạng thái do giảng viên tự tạo từ ván chơi của mình |
| **CM-04** | **Bảng theo dõi lớp** (Class Dashboard) | Bảng N dòng: tên sinh viên, tiến độ tháng, 6 thanh năng lực, 3 chỉ số kết quả (Tiền mặt, EP, CCC), cờ cảnh báo | **Có**, dạng bảng tĩnh làm mới mỗi 60 giây | Theo dõi thời gian thực, biểu đồ phân phối lớp |
| **CM-05** | **So sánh quyết định** (Decision Diff) | Chọn 2–5 sinh viên, xem song song: họ đã chọn gì tại cùng điểm quyết định, dự đoán gì, kết quả ra sao | **Có**, giới hạn 5 sinh viên và 3 điểm quyết định | So sánh toàn lớp, phân cụm hành vi |
| **CM-06** | **Xuất báo cáo học tập** | CSV + PDF: 1 trang/sinh viên gồm mức rubric 6 năng lực + bằng chứng + độ lệch dự đoán theo tháng | **Có** (CSV bắt buộc, PDF nếu đủ thời gian) | Tích hợp LMS (SCORM/LTI), đồng bộ bảng điểm |
| **CM-07** | **Chế độ thảo luận** (Debrief Mode) | Giảng viên chiếu Post-Mortem của một sinh viên lên lớp, ẩn tên, có nút "đi tới điểm quyết định" | **Có**, bản tối giản (chỉ chiếu, ẩn tên) | Chú thích trực tiếp, bình chọn trong lớp |
| **CM-08** | **Thư viện bài tập theo LO** | Giảng viên chọn LO muốn dạy, hệ thống đề xuất preset phù hợp | **Không** | Có — cần đủ dữ liệu vận hành trước |
| **CM-09** | **Chống gian lận / chia sẻ đáp án** | Biến thiên nhẹ tham số giữa các sinh viên (±10%) nhưng giữ nguyên cấu trúc bài toán | **Có**, mức đơn giản | Phát hiện mẫu hành vi sao chép |
| **CM-10** | **Chế độ đồng đội** | 3–4 sinh viên cùng điều hành 1 quán, phân vai (thủ quỹ / vận hành / mua hàng) | **v0.2: đã khả thi** — xếp vào mốc **M4** (cùng lúc với playtest shard 24 người). Mức MVP: chia quyền theo 3 vai, mọi hành động ghi tên người thực hiện vào ledger | Phân quyền chi tiết, quy trình phê duyệt nội bộ, chấm điểm đóng góp cá nhân |
| **CM-11** | **Ghi lại & phát lại ván chơi** (Replay) | Tua lại chuỗi quyết định của sinh viên để chấm quá trình | **Không** (tốn dung lượng) | Có — ghi dạng event log, phát lại bằng mô phỏng |

### 9.3. Sáu preset bài tập dựng sẵn cho MVP

| Mã | Tên bài tập | Thời lượng thực | Cấu hình | LO đánh giá |
| :--- | :--- | :--- | :--- | :--- |
| **BT-1** | *Đặt giá cho ly cà phê đầu tiên* | 20 phút | Chỉ pre-launch + 7 ngày game; mặt bằng cho sẵn | LO-01, LO-02, LO-03 |
| **BT-2** | *Tìm điểm hòa vốn của quán bạn* | 40 phút | 1 tháng game; 2 phương án mặt bằng | LO-04, LO-13, LO-15 |
| **BT-3** | *Cú sốc công nợ* (nạp từ Kịch bản 3) | 30 phút | Bắt đầu ở ngày 90 với DPO bị cắt về 0 | LO-08, LO-09, LO-12 |
| **BT-4** | *Siêu sale có đáng không* (nạp từ Kịch bản 1) | 30 phút | Bắt đầu ở ngày 60 với đề nghị của App | LO-02, LO-05, LO-23 |
| **BT-5** | *Ở lại hay cắt lỗ* (nạp từ Kịch bản 4) | 45 phút | Bắt đầu ở ngày 120, lỗ −31.000.000/tháng | LO-15, LO-18, LO-19 |
| **BT-6** | *Sáu tháng sinh tồn* (bài tập lớn) | 12–18 giờ | Toàn bộ MVP | Toàn bộ 28 LO |

### 9.4. Mẫu báo cáo học tập xuất ra (1 trang/sinh viên)

```
BÁO CÁO HỌC TẬP — CAPITAL PULSE 3D
Lớp: KTQT-2026B   |   Bài tập: BT-6 Sáu tháng sinh tồn   |   Seed: 884213
Sinh viên: Nguyễn Văn A   |   Thời gian chơi: 14h 20m   |   Kết thúc: Ngày 180, còn hoạt động

MỨC NĂNG LỰC (M1 Mới tập → M4 Chuyên gia)
NL-1 Kinh tế đơn vị & Định giá      M3   ■■■□
NL-2 Dòng tiền & Vốn lưu động       M3   ■■■□
NL-3 Cấu trúc chi phí & Đòn bẩy     M2   ■■□□
NL-4 Phân bổ vốn & Chi phí cơ hội   M2   ■■□□
NL-5 Khách hàng & Tăng trưởng       M3   ■■■□
NL-6 Kỷ luật ra quyết định          M4   ■■■■

BẰNG CHỨNG CHÍNH
- NL-1 M3: dùng What-If trước 78% quyết định giá; %CM tăng 58% → 64% (tháng 2 → tháng 5).
- NL-2 M3: CCC giảm từ +12 xuống −3 ngày; qua biến cố cắt công nợ ngày 142 không cần vay.
- NL-3 M2: phân loại chi phí 9/10, nhưng giữ biên an toàn < 10% trong 4/6 tháng.
- NL-4 M2: 1 lần để Runway sau CapEx còn 1,4 tháng (ngày 96).
- NL-6 M4: độ lệch dự đoán 112% (tháng 1) → 11% (tháng 6); tự chẩn đoán đúng 5/6 lần.

KẾT QUẢ KINH TẾ
Tiền mặt cuối kỳ 412.000.000  |  Lợi nhuận kinh tế tháng 6 +9.300.000  |  CCC −3 ngày
Biên an toàn tháng 6: 18%     |  LTV:CAC 2,8                  |  Số lần cảnh báo đỏ: 1

GỢI Ý CHO GIẢNG VIÊN
Điểm mạnh nhất: kỷ luật dự đoán và học từ Post-Mortem.
Điểm cần kèm: quản lý định phí (NL-3) và quỹ dự phòng trước CapEx (NL-4).
Điểm quyết định nên mang ra thảo luận: ngày 96 (chi CapEx khi Runway còn 1,4 tháng).
```

---

## 10. PHẢN BIỆN GIÁO DỤC VỚI KỊCH BẢN GỐC

Phần này chỉ ra những chỗ trong `kich_ban_game.md` có **nguy cơ dạy sai, dạy quá tải, hoặc dạy thiếu**. Mỗi vấn đề nêu: vị trí, vì sao nguy hiểm về mặt giáo dục, và đề xuất xử lý. Tài liệu gốc **không bị sửa**; mọi điều chỉnh phải đi qua thảo luận Vòng 2.

### 10.1. Nhóm A — Nguy cơ DẠY SAI (ưu tiên xử lý cao nhất)

#### Vấn đề #1 — Công thức LTV và nguy cơ tính hai lần với CAC
**Vị trí:** PHẦN 5.2, mục 5.

Tài liệu gốc:
```
LTV = AOV × Tần suất mua/tháng × Số tháng khách gắn bó × %CM
CAC = (Tổng chi phí Marketing + Chi phí Voucher giảm giá) / Số khách hàng mới
```

| Vấn đề | Vì sao nguy hiểm |
| :--- | :--- |
| **Tính hai lần voucher** | Voucher giảm giá vừa được cộng vào tử số CAC, **đồng thời** đã làm giảm giá bán → giảm %CM → giảm LTV. Cùng một khoản tiền bị trừ hai lần. Người học sẽ ra quyết định quá bảo thủ với khuyến mãi, hoặc tệ hơn, mất niềm tin vào con số. |
| **"Số tháng gắn bó" không có nguồn gốc** | Công thức để lifespan là một con số nhập tay. Người học sẽ coi đó là tham số điều chỉnh được để "làm đẹp LTV". Cần neo vào `lifespan ≈ 1 / churn tháng`, với churn là **dữ liệu quan sát được** trong game. |
| **Không chiết khấu** | Chấp nhận được với F&B (lifespan ngắn), nhưng phải **nói ra** rằng đây là đơn giản hóa; nếu không, sinh viên mang công thức này sang bài tập có lifespan 5 năm thì sai nặng. |
| **Ngưỡng `LTV/CAC ≥ 3` bị trình bày như chân lý** | Đây là quy ước kinh nghiệm của **startup SaaS**, nơi biên lợi nhuận gộp ~80% và churn thấp. Với quán cà phê, một mô hình LTV:CAC = 2,0 có thể rất tốt nếu CAC Payback dưới 1 tháng. Dạy ngưỡng 3 như luật cứng sẽ khiến người học từ chối những chiến dịch tốt. |

**Đề xuất xử lý:**
1. Chọn **một** quy ước và ghi rõ trên UI: *CAC gồm chi phí marketing + giá trị voucher; LTV tính trên %CM **trước** voucher* (đề xuất của Giảng viên), hoặc *voucher chỉ nằm trong %CM, không nằm trong CAC*. Không được dùng cả hai.
2. Hiện lifespan kèm nguồn: *"Tính từ churn quan sát được 40%/tháng → lifespan ≈ 2,5 tháng."*
3. Đổi cách trình bày ngưỡng thành **ba dải**: `≥ 3` lý tưởng · `1,5 – 3` chấp nhận được, theo dõi CAC Payback · `< 1,5` đang mua lỗ.
4. Luôn đặt **CAC Payback cạnh Runway** — với quán nhỏ, Payback là chỉ số quan trọng hơn LTV:CAC.

#### Vấn đề #2 — Cách trình bày Chi phí Cơ hội
**Vị trí:** PHẦN 5.2, mục 4 và PHẦN 2.2.

Tài liệu gốc:
```
OC = Lãi suất phi rủi ro trên vốn tự có + Mức lương thị trường nếu đi làm thuê
EP = Lợi nhuận Kế toán Ròng − OC
```

| Vấn đề | Vì sao nguy hiểm |
| :--- | :--- |
| **Nguy cơ tính hai lần lương chủ** | Nếu P&L của quán **đã** có khoản lương chủ quán (rất bình thường trong kế toán quản trị), rồi lại trừ 22.000.000 lương thị trường ở OC, thì lương bị trừ hai lần và EP âm giả. Tài liệu gốc không nói P&L có lương chủ hay không. |
| **"Lãi suất phi rủi ro" dùng sai chỗ** | Lãi suất phi rủi ro là mức đền bù cho **không rủi ro**. Vốn bỏ vào quán cà phê thì rủi ro rất cao. Dùng mức phi rủi ro làm chuẩn so sánh sẽ dạy người học **đánh giá thấp** cái giá thật của vốn chủ sở hữu. |
| **OC chỉ tính trên vốn tự có?** | Không nói rõ. Nếu người chơi vay 50%, lãi vay đã nằm trong P&L; cộng OC cho cả tổng vốn là tính hai lần chi phí vốn. |
| **Lệch đơn vị thời gian trên HUD** | PHẦN 2.2 đặt "Lợi nhuận ròng **lũy kế**" cạnh "Lợi nhuận kinh tế". OC là số **theo tháng**. Nếu EP lũy kế trừ OC tháng, con số vô nghĩa; nếu EP lũy kế trừ OC lũy kế, thì ở ngày 1 nó đã âm hàng trăm triệu do CapEx — gây tuyệt vọng, không gây học tập. |

**Đề xuất xử lý:**
1. Ghi rõ trên UI và trong Post-Mortem: **"Lợi nhuận kế toán dùng ở đây CHƯA trừ lương chủ quán"**, và OC gồm lương thị trường. Chốt một chiều duy nhất.
2. Đổi tên "lãi suất phi rủi ro" thành **"lãi suất tham chiếu (tiền gửi kỳ hạn 12 tháng)"**, và thêm một dòng giáo dục: *"Lưu ý: tiền gửi gần như không rủi ro, còn mở quán thì có. Nếu bạn muốn khắt khe hơn, hãy dùng mức kỳ vọng của một nhà đầu tư cho ngành F&B."* Để dành khái niệm chi phí vốn chủ sở hữu cho hậu MVP.
3. OC chỉ tính trên **vốn tự có**, nêu rõ bằng microcopy.
4. EP **luôn theo tháng**, mở khóa cuối tháng 2 (Mục 3.2). Lợi nhuận lũy kế rời khỏi HUD.

#### Vấn đề #3 — Định phí trong BEP có lãi vay, nhưng DOL lại dùng EBIT
**Vị trí:** PHẦN 5.2, mục 1 và mục 6.

Tài liệu gốc định nghĩa định phí của BEP = *Thuê mặt bằng + Lương cứng + Khấu hao + **Lãi vay***, trong khi DOL = *Tổng CM / **EBIT***.

| Vấn đề | Vì sao nguy hiểm |
| :--- | :--- |
| Lãi vay là chi phí **tài chính**, không phải chi phí hoạt động. Đưa vào định phí của BEP thì kết quả là "BEP toàn phần" (bao gồm phục vụ nợ), còn DOL với mẫu số EBIT lại loại lãi vay ra. Hai công thức dùng hai định nghĩa định phí khác nhau mà không nói. | Sinh viên kinh tế (P1) sẽ phát hiện mâu thuẫn và mất tin tưởng. Người học không nền tảng (P3) sẽ nội hoá một định nghĩa lẫn lộn, và khi gặp bài tập chuẩn sẽ làm sai. |
| Khấu hao nằm trong định phí → BEP là **BEP kế toán**. Nhưng game lấy dòng tiền làm chủ đề trung tâm, nên cái người chơi cần hằng ngày là **BEP tiền mặt** (định phí trừ khấu hao). | Thiếu phân biệt này, người chơi sẽ tưởng mình "chưa hòa vốn" khi thực ra két đã dương, hoặc ngược lại. |

**Đề xuất xử lý:** hiện **ba** biến thể BEP, cùng một thẻ, mở dần:
```
BEP vận hành   = (Định phí hoạt động, gồm khấu hao, KHÔNG gồm lãi vay) / CM     [mở tuần 4]
BEP tiền mặt   = (Định phí hoạt động − Khấu hao + Nợ gốc phải trả) / CM          [mở tuần 4]
BEP toàn phần  = (Định phí hoạt động + Lãi vay) / CM                              [mở tháng 3]
```
Và chốt: **DOL luôn dùng định phí hoạt động không gồm lãi vay**. Nếu muốn dạy đòn bẩy tài chính, dùng tên riêng (DFL) và để hậu MVP.

#### Vấn đề #4 — Lỗi tính nhu cầu vốn lưu động trong Kịch bản 3
**Vị trí:** PHẦN 6, Kịch bản 3.

Tài liệu gốc tính:
```
Δ Vốn lưu động = 15 ngày × 6.900.000 VNĐ/ngày = 103.500.000 VNĐ
```
rồi **cộng thêm** `20 ngày × 6.000.000 = 120.000.000` nợ cũ, ra tổng 223.500.000.

| Vấn đề | Vì sao nguy hiểm |
| :--- | :--- |
| **Chân DSO bị nhân với giá vốn/ngày thay vì doanh thu/ngày.** CCC là một con số ngày **hỗn hợp**: DIO và DPO neo vào giá vốn, còn DSO neo vào doanh thu. Với doanh thu 15.000.000/ngày và giá vốn 6.900.000/ngày, chân DSO 10 ngày đáng giá 150.000.000 chứ không phải 69.000.000. Nhân cả CCC với một đơn giá duy nhất **làm hụt ước lượng gần 81.000.000 VNĐ**. | Đây là lỗi dễ lan: người học sẽ mang công thức `CCC × COGS/ngày` sang bài tập thật và **đánh giá thấp nhu cầu vốn lưu động** — đúng cái sai chết người mà game muốn dạy tránh. |
| **Nguy cơ tính hai lần.** Khoản nợ cũ 120.000.000 đến hạn **chính là** cơ chế chuyển từ mức vốn lưu động cũ sang mức mới. Cộng nó với nhu cầu steady-state 103.500.000 là trộn một dòng tiền chuyển tiếp (one-off) với một mức tồn (stock). | Người học không phân biệt được "cục tiền phải trả tuần này" và "mức vốn phải duy trì thường xuyên" — hai thứ cần hai hành động quản trị khác nhau. |

**Đề xuất xử lý:** dùng công thức tách chân, hiện ngay trên thẻ Vốn lưu động:
```
Nhu cầu vốn lưu động = DIO × (COGS/ngày) + DSO × (Doanh thu/ngày) − DPO × (COGS/ngày)
```
và trong Post-Mortem tách rõ hai dòng: **"Cục tiền phải trả trong tuần này"** và **"Mức vốn bạn phải duy trì thường xuyên từ nay"**.

#### Vấn đề #5 — Cách dùng ROIC 140%/năm trong Kịch bản 2
**Vị trí:** PHẦN 6, Kịch bản 2, phân tích Lựa chọn B.

Tài liệu gốc:
```
ROIC_B2B = (35.000.000 × 12) / 300.000.000 = 140%/năm  >>  WACC 12%/năm
```

| Vấn đề | Vì sao nguy hiểm |
| :--- | :--- |
| **Dùng lợi nhuận ròng, không dùng NOPAT.** ROIC theo định nghĩa là `NOPAT / Vốn đầu tư`. Bỏ thuế ra khỏi tử số thổi phồng ROIC khoảng 20–25%. | Sinh viên sẽ học một định nghĩa ROIC không dùng được ở bất kỳ môn tài chính nào. |
| **Vốn đầu tư thiếu vốn lưu động.** Một bếp trung tâm B2B cung cấp cho 4 khách hàng doanh nghiệp sẽ có **khoản phải thu rất lớn** (DSO 15–30 ngày) cộng tồn kho nguyên liệu. Vốn đầu tư thực tế cao hơn 300.000.000 đáng kể. | **Đây là mâu thuẫn nội tại nghiêm trọng nhất của tài liệu gốc:** cả game được xây để dạy rằng vốn lưu động hút tiền, nhưng ví dụ mẫu về ROIC lại bỏ qua đúng vốn lưu động. |
| **Annualize từ tháng đầu.** `35.000.000 × 12` lấy lợi nhuận tháng đầu nhân 12, trong khi chính kịch bản nói mô hình bán lẻ cần 3 tháng mới hòa vốn. Không có kỳ chuẩn hóa. | Dạy người học thói quen tệ nhất trong phân tích đầu tư: ngoại suy từ một kỳ tốt. |
| **140%/năm là con số không thực tế và không bền.** Nếu một mảng kinh doanh có ROIC 140% mà chỉ cần 300.000.000 vốn, mọi người chơi sẽ lao vào, và chính cơ chế bão hòa thị trường ở PHẦN 4.3 phải kéo nó về. Nhưng kịch bản lại trình bày nó như một kết luận ổn định. | Dạy rằng "có sẵn một cơ hội ROIC 140% ngoài kia, chỉ cần chọn đúng" — trái ngược với bài học cạnh tranh mà chính game muốn dạy. |
| **Bỏ qua rủi ro tập trung khách hàng.** 4 khách hàng là toàn bộ doanh thu. Mất 1 khách = −25% doanh thu. So sánh ROIC với WACC mà không nói về rủi ro là so sánh thiếu. | Người học sẽ cho rằng "ROIC > WACC thì cứ làm", bỏ qua điều chỉnh rủi ro. |

**Đề xuất xử lý:**
1. Công thức chuẩn trên UI: `NOPAT = EBIT × (1 − thuế suất)`; `Vốn đầu tư = Tài sản cố định ròng + Vốn lưu động hoạt động ròng`.
2. ROIC chỉ được hiển thị khi có **≥ 6 tháng dữ liệu**, và luôn ghi kỳ: *"ROIC 12 tháng gần nhất"*. Thẻ hiện cả `ROIC chuẩn hóa` và `ROIC kỳ vừa rồi`.
3. Giảm ROIC của mọi cơ hội đầu tư trong game xuống dải **25–45%/năm** (vẫn rất tốt, vẫn hấp dẫn, nhưng dạy đúng), và cho ROIC **giảm dần** khi có thêm người chơi/NPC vào cùng mảng.
4. Thêm một dòng bắt buộc cạnh ROIC: *"Rủi ro: {số} khách hàng chiếm {%} doanh thu của mảng này."*
5. **Lưu ý phạm vi — cập nhật v0.2:** mảng B2B của Kịch bản 2 **nay nằm trong phạm vi** dưới dạng vị thế **ARC-04 (Nhà cung cấp / Bếp trung tâm)** ở mốc M5, và khách hàng của bếp B2B là **người chơi thật**. Điều này làm lời phản biện ở trên **mạnh hơn, không yếu đi**: rủi ro tập trung khách hàng không còn là một dòng chú thích mà là một cơ chế có thể xảy ra thật (một người chơi khách hàng bỏ game hoặc phá sản → mất 25% doanh thu của bạn, xem RISK-M08). Yêu cầu bắt buộc: thẻ ROIC của ARC-04 phải hiện **vốn lưu động đã bị khách B2B chiếm dụng** và **tỷ trọng doanh thu của khách lớn nhất**.

#### Vấn đề #6 — Kịch bản 4 Lựa chọn B giữ %CM 55% sau khi pivot sang 100% giao hàng
**Vị trí:** PHẦN 6, Kịch bản 4, phân tích Lựa chọn B.

Tài liệu gốc chuyển mô hình sang Cloud Kitchen "tập trung bán giao hàng" nhưng **giữ nguyên tỷ suất lãi góp 55%** để tính BEP mới `45.000.000 / 0,55 = 81.818.181`.

| Vấn đề | Vì sao nguy hiểm |
| :--- | :--- |
| **Tự mâu thuẫn với Kịch bản 1.** Kịch bản 1 dạy rất hay rằng hoa hồng kênh App 25% ăn thẳng vào lãi góp. Kịch bản 4 lại chuyển 100% doanh thu sang kênh App mà %CM không đổi một điểm nào. Hai bài học trong cùng một tài liệu phủ định nhau. | Người học sẽ kết luận: "pivot sang giao hàng là cứ hạ định phí xuống là thắng" — và trong thực tế sẽ mất đúng phần lãi góp mà họ không tính. |
| **Bỏ sót CapEx di dời và lắp bếp mới.** Bảng tiền chỉ có mất cọc 80.000.000 và thanh lý +160.000.000. | Dạy rằng pivot là miễn phí về mặt đầu tư. |
| **Mislabel ở Lựa chọn A:** *"Mỗi khách hàng mới kéo về chỉ tạo ra 15.000 VNĐ lãi ròng sau trừ quảng cáo"*. 15.000 = LTV − CAC là **lãi góp cả vòng đời sau chi phí thu hút**, trải trên 2,5 tháng — không phải "lãi ròng" của một tháng. | Nhầm lẫn giữa giá trị vòng đời và lợi nhuận kỳ là một trong những nhầm lẫn đắt nhất trong khởi nghiệp. |

**Đề xuất xử lý:** dùng đúng phiên bản đã viết lại ở **Mục 6.6** của tài liệu này: %CM giảm 55% → 38% nếu giữ giá, và chỉ về 46% nếu **định giá lại theo kênh**. Bài học mạnh hơn hẳn: *"Pivot không tự thắng. Hạ định phí mà quên định giá lại kênh thì chỉ là di chuyển khoản lỗ."* Và bổ sung dòng CapEx di dời.

#### Vấn đề #7 — So sánh theo mức (level) thay vì theo thay đổi (delta) trong Kịch bản 1
**Vị trí:** PHẦN 6, Kịch bản 1.

Kết luận của kịch bản là "lỗ 109.500.000". Nhưng điểm so sánh đúng là **so với phương án không làm gì**: `−109.500.000 − (+22.000.000) = −131.500.000`. Ngoài ra, Lựa chọn A ngầm **từ bỏ toàn bộ 3.500 ly bán tại quán** (mỗi ly 32.000 lãi góp) mà không nói ra — một giả định rất mạnh bị để ẩn.

**Đề xuất xử lý:** mọi Post-Mortem bắt buộc có dòng **"So với không làm gì: {delta}"** (đã đưa vào khung 6 phần, phần 5, nhánh "Phản thực 1 — Không làm gì"), và phải nêu rõ giả định về việc kênh mới ăn mòn kênh cũ bao nhiêu phần trăm (cannibalization).

#### Vấn đề #8 — Định nghĩa CM trộn chi phí bán hàng theo kênh
**Vị trí:** PHẦN 5.2, mục 1.

`CM = Giá bán − (Giá vốn + Bao bì + Hoa hồng App + Thưởng theo đơn)`. Về bản chất kinh tế thì **đúng** (tất cả đều là biến phí theo đơn), và rất phù hợp để ra quyết định theo kênh. Nhưng giáo trình kế toán quản trị Việt Nam thường trình bày CM = Doanh thu − Biến phí **sản xuất và bán hàng**, và sinh viên quen tách "giá vốn hàng bán" ra riêng.

**Đề xuất xử lý:** không đổi công thức, chỉ **đổi nhãn**: gọi là **"Lãi góp theo kênh (Channel Contribution Margin)"**, và trong Formula Mode hiện thêm một dòng `Lãi góp gộp (chỉ trừ giá vốn + bao bì)` để sinh viên nối được với giáo trình.

### 10.2. Nhóm B — Nguy cơ QUÁ TẢI

| # | Vị trí | Vấn đề | Xử lý |
| :--- | :--- | :--- | :--- |
| #9 | PHẦN 5.2 mở đầu: *"hiển thị trực tiếp 9 nhóm công thức nền tảng trên màn hình phân tích"* | Khoảng 20 công thức, hơn 30 biến, cùng một lúc. Vượt trần nhận thức 4–6 lần. Đây là nguy cơ **nghiêm trọng nhất về giữ người chơi** cho P2 và P3. | Mục 7.2 và 7.3 (W-1): HUD ≤ 5 số, mỗi chỉ số một nút Giải phẫu, Formula Mode tắt mặc định, công thức mở theo lịch. |
| #10 | PHẦN 5.2 mục 9 (DCF, TV) | 4 khái niệm mới trong 1 công thức, tại thời điểm không thể kiểm chứng. Độ nhạy của `WACC − g` dạy sai thói quen. | Khóa trong MVP; thay bằng định giá theo bội số (Mục 3.4). |
| #11 | PHẦN 5.2 mục 8 (Burn Multiple) | Chỉ số của startup công nghệ; với 1 quán cà phê, mẫu số "doanh thu tăng trưởng ròng mới" nhiễu mạnh theo mùa → chỉ số vô nghĩa và dễ gây kết luận sai. | Khóa trong MVP; dùng Net Burn + Cash Runway. |
| #12 | PHẦN 8 (vòng lặp ngày): kiểm tra *CM, BEP, CCC, LTV:CAC, OC* **mỗi đêm** | 5 chỉ số cấp tuần/tháng bị đưa vào nhịp ngày. Chúng gần như không đổi theo ngày → lặp lại vô nghĩa, gây mệt và dạy sai về tần suất quản trị. | Nhịp đêm 3 việc; chỉ số tuần vào đêm thứ 7; chỉ số tháng vào đêm cuối tháng (Mục 7.3, W-8). |
| #13 | PHẦN 2.2 (AR Market Lens: 4 lớp dữ liệu cùng lúc trên khung 3D động) | Quá tải thị giác; không dẫn tới một quyết định cụ thể nào. | 1 lớp/lần + 1 con số tổng hợp "Sản lượng khả thi ước tính", so trực tiếp với BEP. |
| #14 | PHẦN 3, Bước 2 (3 phương án cấu trúc vốn ngay ngày 0) | Cấu trúc vốn là quyết định khó nhất trong game nhưng bị đặt **trước** khi người chơi hiểu dòng tiền. Người chơi chọn mù. | Giữ 3 phương án nhưng thêm **bảng dòng tiền 6 tháng mô phỏng sẵn** cho từng phương án (scaffolding), và cho phép **tái cấu trúc vốn một lần miễn phí ở cuối tháng 1** — biến quyết định mù thành quyết định học được. |

### 10.3. Nhóm C — Chỗ THIẾU (đặc biệt là "học từ thành công")

| # | Chỗ thiếu | Vì sao quan trọng về giáo dục | Đề xuất |
| :--- | :--- | :--- | :--- |
| #15 | **Không có Post-Mortem cho thành công.** PHẦN 6 chỉ có giải phẫu các tình huống lưỡng nan, và cả 4 kịch bản đều có dạng "A thất bại / B thành công". | Người chơi thắng mà không biết vì sao sẽ **củng cố hành vi may rủi** (reinforcement of luck) — một trong những thất bại học tập phổ biến nhất của game mô phỏng. Không có cơ chế quy thuộc (attribution) thì người chơi không thể tách năng lực khỏi thời vận. | Khung PM-Thành công ở **Mục 6.7**, kèm phân rã giá–lượng–cơ cấu–chi phí và dòng "bao nhiêu phần do thời tiết". Mỗi mốc thành công (vượt BEP, CCC âm, EP dương, Runway > 6 tháng) có một báo cáo. |
| #16 | **Mọi kịch bản là nhị phân A/B và luôn có một đáp án đúng.** | Dạy rằng kinh doanh có đáp án đúng. Sinh viên (P1) sẽ đi tìm đáp án thay vì tìm cách suy luận. | Thêm ít nhất **1 kịch bản không có đáp án tốt** (cả A và B đều lỗ, chỉ khác mức độ và rủi ro) và **1 kịch bản mà phương án đúng phụ thuộc vào trạng thái quán của chính người chơi** (ví dụ: đề nghị DPO dài hơn + giá vốn cao hơn — đúng hay sai tùy Runway của bạn). |
| #17 | **Không có thuế trong toàn bộ tài liệu.** | Không có thuế thì không thể dạy NOPAT, không thể dạy ROIC đúng, và bỏ mất một dòng tiền ra rất thật của quán Việt Nam (thuế khoán / VAT / TNDN). | MVP: dùng **một thuế suất phẳng cho sẵn** (ví dụ 20% trên lợi nhuận trước thuế, hiện 1 dòng trong P&L tháng). Không dạy luật thuế, chỉ cần dòng tiền ra tồn tại. |
| #18 | **Không có lương chủ quán như một khoản mục.** | Là gốc của toàn bộ nhầm lẫn ở Vấn đề #2. Cũng là bài học quan trọng nhất với persona P2. | Thêm ô **"Lương bạn tự trả cho mình"** trong màn ngân sách, mặc định 0, và một microcopy: *"Đặt là 0 cũng được — nhưng khi đó lợi nhuận trên sổ sách của bạn đang mượn tạm công sức của bạn."* |
| #19 | **Phá sản là hết ván.** PHẦN 4.4: nhân vật mang vết nhơ tín dụng và phải làm thuê tích lũy lại từ đầu. | Productive failure chỉ có tác dụng khi **chi phí thử nghiệm đủ thấp để người học dám thử lại**. Với MVP 12–18 giờ, mất toàn bộ tiến độ ở tháng 5 sẽ khiến phần lớn người chơi bỏ game trước khi học xong — và đúng những người cần học nhất (P3) sẽ bỏ trước. | Giữ toàn bộ chuỗi phá sản (nó rất giá trị về mặt trải nghiệm), nhưng thêm **"Tua lại điểm quyết định"**: 1 lần/ván cho phép quay về điểm quyết định gốc mà Post-Mortem đã chỉ ra, **sau khi** đã đọc Post-Mortem. Lần chơi lại ghi nhận riêng trong hồ sơ năng lực (không tính M4). |
| #20 | **Cơ chế phòng vệ bán phá giá thiếu điều kiện.** PHẦN 7.3.1: khuyên cầm cự vì đối thủ đang `CM < 0` nên sẽ cạn vốn trước. | Lời khuyên này **chỉ đúng khi Runway của bạn dài hơn Runway của họ**. Trình bày nó như một chiến thuật luôn thắng sẽ dạy người học cầm cự tới chết trước một đối thủ nhiều vốn hơn. | Thêm một dòng điều kiện bắt buộc trong gợi ý phòng vệ: *"So Runway của bạn ({X} tháng) với tốc độ đốt tiền ước tính của họ. Nếu bạn cạn trước, cầm cự là một cách thua chậm."* **v0.2: vấn đề này nay thuộc phạm vi MVP (mốc M3) và trở nên cấp thiết hơn nhiều, vì đối thủ là người thật.** Xem §19.4 — ví dụ Post-Mortem bị phá giá, nơi bài học chính là: đối thủ hạ 15% mà CM của họ **vẫn dương** thì đó không phải phá giá, đó là họ có cấu trúc chi phí tốt hơn bạn. |
| #21 | **Đánh giá của người chơi thật có trọng số ×5.** PHẦN 7.2. | Dạy rằng ảnh hưởng xã hội mạnh gấp 5 lần kinh tế đơn vị. Về gameplay rất hay; về giáo dục thì nguy hiểm nếu không có đối trọng. | **v0.2: nay thuộc phạm vi MVP** (kênh CH-04, vị thế ARC-06 KOL). Nguyên tắc bắt buộc: review và uy tín chỉ tác động tới **lượng khách và CAC**, **không bao giờ** tác động tới **%CM**. Nếu người chơi dùng uy tín để khoả lấp CM âm, hệ thống vẫn cho phá sản, kèm Post-Mortem chỉ rõ: *"Uy tín mang khách tới. Lãi góp mới giữ bạn sống."* Xem §20.4 và §20.5. |
| #22 | **Mốc 6 tháng chỉ đo "dòng tiền khỏe mạnh".** PHẦN 4.2. | Tiêu chí tốt nghiệp chỉ là kết quả kinh tế, không có tiêu chí **học tập**. Người chơi có thể sống sót 6 tháng nhờ may mắn mà không học được gì. | Điều kiện tốt nghiệp MVP (CC-TN, Mục 8.4) gồm **cả hai**: dòng tiền khỏe (Runway ≥ 3 tháng) **và** ≥ 4/6 chứng chỉ năng lực. |
| #23 | **Thiếu hiệu chỉnh thực tế cho bộ số nền.** Kịch bản 1: định phí 90.000.000/tháng với doanh thu 175.000.000 → định phí chiếm **51% doanh thu**. | Quán cà phê Việt Nam thường có định phí 30–40% doanh thu. Con số 51% khiến mô hình nền quá mong manh và làm người học nội hoá một cấu trúc chi phí sai. | Nhờ Chuyên gia Kinh tế hiệu chỉnh bộ số nền cho khu Phố Đại Học (xem Yêu cầu #7 ở phần cuối). |
| #24 | **Không có cơ chế nào dạy FCF bằng hành động.** FCF chỉ xuất hiện như một con số trong báo cáo quý. | Khái niệm không gắn với quyết định nào thì không được học, chỉ được đọc. | Thêm cơ chế **M-25: "Quyết định dùng dòng tiền tự do"** cuối mỗi quý — người chơi phân bổ FCF vào 3 giỏ: giữ két / tái đầu tư / trả nợ trước hạn, và nhận hậu quả ở quý sau. |

---

## 11. YÊU CẦU GỬI CHUYÊN GIA KINH TẾ

*Mục đích: những công thức/tham số cần được đơn giản hóa hoặc làm rõ để **dạy được** trong 12–18 giờ chơi, không mất tính đúng đắn.*

| # | Yêu cầu | Nội dung cụ thể cần chốt | Lý do giáo dục | Mức ưu tiên |
| :--- | :--- | :--- | :--- | :--- |
| **E-1** | **Chốt quy ước CAC ↔ voucher ↔ %CM** | Voucher nằm ở tử số CAC, hay nằm trong %CM? Chọn **một**. Viết ra công thức cuối cùng của CAC, LTV, CAC Payback để dán lên UI. | Chống tính hai lần (Vấn đề #1). Không chốt thì mọi con số Unit Economics trong game đều không bảo vệ được. | **Cao** |
| **E-2** | **Chốt quy ước Chi phí cơ hội** | (a) P&L của quán **có** hay **không có** lương chủ? (b) OC tính trên vốn tự có hay tổng vốn? (c) Lãi suất tham chiếu dùng mức nào, gọi tên gì? | Chống tính hai lần lương chủ; EP là chỉ số trung tâm của trụ cột 3 trong PHẦN 1.2 — nếu sai thì sai cả thông điệp cốt lõi. | **Cao** |
| **E-3** | **Chốt 3 biến thể BEP và định nghĩa định phí cho DOL** | Công thức chính xác của `BEP vận hành`, `BEP tiền mặt`, `BEP toàn phần`; khẳng định DOL dùng định phí **không gồm lãi vay**. | Vấn đề #3. Cần trước khi dựng thẻ BEP (tuần 4) và thẻ DOL (tháng 3). | **Cao** |
| **E-4** | **Chốt công thức nhu cầu vốn lưu động tách chân** | Xác nhận `WC = DIO×COGS/ngày + DSO×Doanh thu/ngày − DPO×COGS/ngày`, và cách tách "cục tiền one-off" khỏi "mức tồn thường xuyên". | Vấn đề #4 — lỗi có thật trong Kịch bản 3, và là lỗi dễ lan sang thực tế nhất. | **Cao** |
| **E-5** | **Chốt công thức ROIC đơn giản hóa cho 1 cửa hàng** | Định nghĩa `NOPAT`, `Vốn đầu tư` (có gồm tiền cọc mặt bằng? có gồm vốn lưu động?), thuế suất phẳng dùng bao nhiêu, và kỳ chuẩn hóa tối thiểu. | Vấn đề #5. Với MVP 1 cửa hàng, cần một phiên bản ROIC vừa đúng vừa tính được từ dữ liệu 6 tháng. | **Cao** |
| **E-6** | **Chốt mô hình LTV cho F&B** | Lifespan neo vào churn quan sát được hay tham số cố định? Dải ngưỡng LTV:CAC khuyến nghị cho F&B Việt Nam (thay cho ngưỡng 3 của SaaS)? | Vấn đề #1. Ảnh hưởng trực tiếp tới LO-22, LO-23 và rubric NL-5. | **Cao** |
| **E-7** | **Hiệu chỉnh bộ số nền cho Khu Phố Đại Học** | Dải thực tế cho: giá bán/ly, biến phí/ly, tiền thuê/m², định phí/doanh thu (%), hoa hồng kênh App (% và tính trên giá nào), DSO của các kênh App ở Việt Nam, DPO phổ biến của nhà cung cấp nguyên liệu, churn khách sinh viên/tháng. | Vấn đề #23. Nếu bộ số nền sai, mọi bài học đúng về công thức vẫn tạo ra trực giác sai. Đây là yêu cầu **có tác động lớn nhất** tới chất lượng học tập. | **Cao** |
| **E-8** | **Chốt dải ROIC cho các cơ hội đầu tư** | Thay ROIC 140% bằng dải thực tế (đề xuất 25–45%/năm), kèm cơ chế suy giảm theo mật độ cạnh tranh. | Vấn đề #5. Giữ cơ hội vẫn hấp dẫn về gameplay nhưng đúng về kinh tế. | Trung bình |
| **E-9** | **Chốt %CM theo kênh sau khi pivot sang giao hàng** | %CM thực tế của mô hình cloud kitchen 100% qua App (hoa hồng, bao bì giao hàng, hao hụt vận chuyển), và mức tăng giá kênh cần thiết để bù. | Vấn đề #6 — để Ví dụ Post-Mortem 2 ở Mục 6.6 dùng được số đúng. | Trung bình |
| **E-10** | **Chốt thuế suất phẳng và cách hiện trong P&L** | Một dòng duy nhất, một thuế suất, không dạy luật thuế. | Chỗ thiếu #17; cần cho NOPAT và ROIC. | Trung bình |
| **E-11** | **Xác nhận công thức định giá theo bội số cho mốc 6 tháng** | `EV ≈ FCF chuẩn hóa 12 tháng × bội số`; bội số ngành F&B nhỏ lẻ Việt Nam nằm trong dải nào? | Thay cho DCF trong MVP (Mục 3.4). | Trung bình |
| **E-12** | **Rà soát ngôn ngữ 17 microcopy ở Mục 5** | Đọc lại từng tooltip: có chỗ nào nói quá, nói thiếu điều kiện, hoặc dùng thuật ngữ lệch chuẩn Việt Nam? | Microcopy là nơi người chơi tiếp xúc khái niệm nhiều nhất — sai ở đây là sai nhiều nhất. | Trung bình |
| **E-13** | **Phụ lục Giả định (Assumption Appendix)** | Một trang liệt kê mọi đơn giản hóa của game (không chiết khấu LTV, thuế phẳng, không có hàng tồn kho dở dang, v.v.) để giảng viên P4 tin dùng được. | Điều kiện tiên quyết để Classroom Mode được giảng viên chấp nhận. | Trung bình |

---

## 12. YÊU CẦU GỬI BA & TECH LEAD

### 12.1. Telemetry học tập — dữ liệu hệ thống BẮT BUỘC phải ghi lại

Nguyên tắc: **mỗi dòng trong cột "Cách đo" của bảng LO (Mục 2) và cột "Bằng chứng định lượng" của rubric (Mục 8.2) phải truy được về một event dưới đây.** Nếu không ghi, LO đó không đo được và phải bị gỡ khỏi rubric.

| Mã event | Tên event | Payload tối thiểu | Dùng để đo | Tần suất ước tính |
| :--- | :--- | :--- | :--- | :--- |
| **T-01** | `decision_made` | decision_id, loại, timestamp game (ngày+tick), timestamp thực, các phương án đã hiển thị, phương án đã chọn, giá trị tiền liên quan | Toàn bộ NL; xương sống của Post-Mortem phần 4 | ~200 / ván |
| **T-02** | `prediction_submitted` | decision_id, chỉ số được dự đoán, giá trị dự đoán, mức tự tin (0–100) | LO-25, NL-6, calibration | ~40 / ván |
| **T-03** | `prediction_resolved` | decision_id, giá trị thực tế, độ lệch tuyệt đối và tương đối | LO-25, NL-6 | ~40 / ván |
| **T-04** | `whatif_run` | decision_id (nếu có), các tham số đã thay đổi, số lần chạy, có chạy trước khi quyết định hay không | LO-27, NL-6 | ~100 / ván |
| **T-05** | `tooltip_viewed` | concept_id (KN-xx), tầng (T1…T5), thời gian dừng (ms) | Tải nhận thức (Mục 7.6); độ tiếp cận khái niệm | ~500 / ván |
| **T-06** | `concept_unlocked` | concept_id, ngày game, trigger đã kích hoạt | Kiểm chứng lộ trình Mục 3.2 có đúng thực tế không | 25 / ván |
| **T-07** | `stealth_assessment_answered` | sa_id (SA-01…SA-10), câu trả lời, đáp án hệ thống, đúng/sai, độ lệch, thời gian trả lời | Toàn bộ LO cấp Áp dụng | ~150 / ván |
| **T-08** | `metric_snapshot` | ngày game, **toàn bộ** chỉ số tài chính (cash, revenue, CM, %CM, định phí, biến phí, BEP, DIO, DSO, DPO, CCC, AR, AP, inventory, OCF, CapEx, FCF, burn, runway, CAC, LTV, AOV, churn, DOL, ROIC, EP, OC) | Mọi bảng số trong Post-Mortem; xuất CSV cho P1 và P4 | 1 / ngày game = 180 / ván |
| **T-09** | `postmortem_shown` / `postmortem_closed` | pm_id, loại (PM-Quyết định / Thành công / Định kỳ), thời gian đọc, các phần đã mở rộng, có bấm "Xem chi tiết" không | Hiệu quả của Post-Mortem; tín hiệu quá tải | ~18 / ván |
| **T-10** | `self_diagnosis` | pm_id, lựa chọn của người chơi, điểm quyết định gốc theo hệ thống, đúng/sai | LO-26, NL-6 M4 | ~18 / ván |
| **T-11** | `misconception_flag` | mc_id (MC-01…MC-14), bằng chứng (event id), lần thứ mấy | Kích hoạt mini-lecture; đo tiến bộ nhận thức | ~20 / ván |
| **T-12** | `warning_shown` / `warning_dismissed` | warning_id, mức độ, người chơi có hành động trong 3 ngày game sau đó hay không | NL-2, NL-4; đo "có đọc cảnh báo hay không" | ~30 / ván |
| **T-13** | `contract_signed` | đối tác, các điều khoản đã hiển thị, điều khoản đã chọn, có chạy What-If trước không | LO-05, LO-12, SA-07 | ~15 / ván |
| **T-14** | `campaign_result` | chi phí marketing, khách mới, khách cũ, CAC tính được, doanh thu tăng thêm, CM tăng thêm | LO-21, LO-23, NL-5 | ~8 / ván |
| **T-15** | `exogenous_event` | loại (thời tiết / đối thủ / giá vốn / cắt công nợ), biên độ, tác động ước tính lên doanh thu và CM | Tách ngoại sinh / nội sinh ở Post-Mortem phần 4 — **không có event này thì không thể tách may-rủi khỏi năng lực** | ~25 / ván |
| **T-16** | `competency_level_changed` | nl_id, mức cũ, mức mới, danh sách bằng chứng (event id) | Rubric Mục 8.2; báo cáo Classroom | ~20 / ván |
| **T-17** | `certificate_awarded` | cc_id, ngày game, bằng chứng | Mục 8.4 | ≤ 7 / ván |
| **T-18** | `session_marker` | bắt đầu / kết thúc phiên, tốc độ game đang dùng, số lần pause, tổng thời gian pause | Tín hiệu quá tải (Mục 7.6); thời gian học thực tế | ~20 / ván |
| **T-19** | `rewind_used` | pm_id được tua về, ngày game trước và sau | Chỗ thiếu #19; phải loại khỏi điều kiện M4 | ≤ 1 / ván |
| **T-20** | `transfer_task_result` | task_id, câu trả lời, đúng/sai, khái niệm được chuyển giao | SA-09 — **bằng chứng duy nhất về transfer**, chỉ số giá trị nhất của toàn bộ tài liệu này | ~5 / ván |

**Yêu cầu kỹ thuật kèm theo:**

| # | Yêu cầu | Lý do |
| :--- | :--- | :--- |
| D-1 | Mọi event phải có **cả timestamp game (ngày + tick) và timestamp thực** | Post-Mortem phần 4 cần dấu thời gian game ("ngày 61, 10:40"); phân tích tải nhận thức cần thời gian thực |
| D-2 | `metric_snapshot` phải **bất biến (immutable)** và lưu đủ 180 ngày game | Post-Mortem phải dựng lại được trạng thái T0 chính xác; nếu chỉ lưu trạng thái hiện tại thì không có "Ảnh chụp trước quyết định" |
| D-3 | Mỗi event có `schema_version` | Rubric sẽ đổi giữa các vòng; cần đọc lại dữ liệu cũ |
| D-4 | Xuất CSV theo ván chơi và theo lớp | P1 làm bài tập, P4 chấm điểm (CM-06) |
| D-5 | Seed ngẫu nhiên phải lưu cùng ván chơi và tái lập được | CM-01 Classroom Mode; và để tái hiện lỗi khi QA nội dung giáo dục |
| D-6 | Tách rõ cờ `is_exogenous` trên mọi biến động doanh thu/chi phí | Không có cờ này thì phần 4 của Post-Mortem (tách may-rủi) phải bỏ — mất 1 trong 6 phần khung chuẩn |
| D-7 | Giữ `cannibalization_rate` giữa các kênh như một tham số hiển thị được | Vấn đề #7 — giả định ẩn phải thành giả định hiện |

### 12.2. UI/UX cần cho việc giảng giải

| Mã | Thành phần UI | Mô tả | Mục liên quan | MVP? |
| :--- | :--- | :--- | :--- | :--- |
| **U-01** | **HUD 5 ô cứng** | Tối đa 5 ô always-on, nội dung thay đổi theo giai đoạn (Mục 7.2). Phải cấu hình bằng dữ liệu, không hard-code. | 7.2 | Bắt buộc |
| **U-02** | **Thẻ chỉ số 3 tầng** | Mỗi thẻ: con số lớn + 1 dòng diễn giải + mũi tên xu hướng + icon "?" (T2) + nút "Giải phẫu" (T3). | 7.4 | Bắt buộc |
| **U-03** | **Bảng Giải phẫu** (Anatomy Panel) | Hiện phép tính **từng bước** dẫn tới con số, mỗi bước là một dòng có số của người chơi. Không phải hiện công thức tổng quát. | 7.4, 5.x | Bắt buộc |
| **U-04** | **Thanh Lãi góp thời gian thực** | Trên màn định giá: thanh ngang đổi màu (đỏ nếu CM ≤ 0), cập nhật theo từng ký tự người chơi nhập. | KN-01, M-01 | Bắt buộc |
| **U-05** | **Đồng hồ Runway** | Dạng đồng hồ nhiên liệu, hiện số tháng/ngày; biểu tượng ∞ khi net burn ≤ 0. | KN-08 | Bắt buộc |
| **U-06** | **Thanh timeline CCC 3 đoạn** | DIO / DSO / DPO vẽ thành 3 đoạn trên một trục thời gian, phần dương hiện thành "hố" có số tiền. | KN-06 | Bắt buộc |
| **U-07** | **Ô Dự đoán bắt buộc** | Trong mọi màn quyết định ≥ 50.000.000 VNĐ: ô số + thanh trượt tự tin. Cho phép bỏ qua nhưng mặc định là nhập. | SA-01, SA-10 | Bắt buộc |
| **U-08** | **Khung Post-Mortem 6 phần** | Template dữ liệu, 6 slot cố định, phần 3 **luôn** có 2 bảng (P&L + Tiền mặt), phần 5 **luôn** có nhánh "Không làm gì". Trần 3 công thức. | 6.2, 6.3 | Bắt buộc |
| **U-09** | **Bảng Chi phí chìm 2 cột** | Hai cột "Còn tính được" / "Không còn tính được"; cột thứ hai **bị khóa tương tác** (không kéo-thả được). Cảm giác bị khóa là bài học. | KN-16, M-19 | Bắt buộc |
| **U-10** | **What-If Simulator** | Thay đổi ≤ 4 tham số cùng lúc, hiện delta so với hiện trạng (không hiện giá trị tuyệt đối mới), lưu lịch sử lần chạy. | M-20 | Bắt buộc |
| **U-11** | **Formula Mode (toggle)** | Tắt mặc định. Khi bật: mọi thẻ hiện thêm công thức ký hiệu + định nghĩa biến. | 5.1, P1/P4 | Bắt buộc |
| **U-12** | **Sổ tay Chủ quán** | 1 trang: 6 thanh năng lực 4 bậc + 1 dòng gợi ý "việc bạn chưa từng làm" + các chứng chỉ đã nhận. Không hiện điểm số dạng x/100. | 8.5 | Bắt buộc |
| **U-13** | **Bảng phân rã Giá–Lượng–Cơ cấu** | Biểu đồ waterfall 4 cột giải thích biến động doanh thu/lợi nhuận giữa 2 kỳ. | LO-24, 6.7 | Nên có |
| **U-14** | **Bảng Bridge P&L → Tiền mặt** | Waterfall từ Lợi nhuận ròng tới Thay đổi tiền mặt, mỗi bước một khoản mục. | KN-17, LO-11 | Nên có |
| **U-15** | **Mini-lecture player** | Clip 60–90 giây, có nút tắt vĩnh viễn, đếm số lần bỏ qua. | 7.4 T5 | Nên có |
| **U-16** | **Class Dashboard + Decision Diff** | Mục 9.2 (CM-04, CM-05). Bảng tĩnh làm mới mỗi 60 giây là đủ cho MVP. | 9 | Nên có |
| **U-17** | **Nút "Tua lại điểm quyết định"** | Chỉ xuất hiện **sau khi** đã đọc Post-Mortem; 1 lần/ván; có xác nhận nêu rõ hệ quả với hồ sơ năng lực. | Chỗ thiếu #19 | Nên có |
| **U-18** | **Chế độ "Giống quán của tôi"** | 3 ô nhập (giá bán, giá vốn, tiền thuê) khởi tạo quán sát thực tế của persona P2. | 1.2 (P2) | Để sau |

### 12.3. Ba câu hỏi về dữ liệu mà BA cần trả lời trước khi dựng rubric

1. **Hệ thống có phân biệt được "khách mới" và "khách quay lại" ở mức định danh không?** Nếu không, LO-21, LO-22, LO-23 và toàn bộ NL-5 **không đo được** và phải gỡ khỏi rubric MVP.
2. **Hệ thống có mô hình hóa khoản phải thu / phải trả như các thực thể có kỳ hạn riêng, hay chỉ cộng dồn vào tiền mặt với độ trễ?** Nếu chỉ là độ trễ, CCC và bảng Bridge chỉ là trình diễn, không phải mô phỏng — khi đó Post-Mortem sẽ có số không khớp và mất toàn bộ uy tín.
3. **Biến động ngoại sinh có được ghi riêng với biên độ định lượng (cờ `is_exogenous`) không?** Nếu không, phần 4 của khung Post-Mortem và mức M4 của NL-6 phải bị gỡ.

---

## 13. XUNG ĐỘT / CÂU HỎI MỞ CẦN PHỐI HỢP (VÒNG 2)

| # | Vấn đề | Quan điểm của Giảng viên Kinh tế | Bên liên quan | Cần quyết định gì | Nếu không giải quyết thì sao | Ưu tiên |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| **X-1** | **Nhịp 12 phút thực / ngày game có đủ để học?** 6 tháng = 36 giờ @1x. Quá dài cho đa số người chơi; mà tua 4x thì người chơi bỏ qua đúng những ngày cần quan sát. | Đề xuất: giữ 12 phút/ngày nhưng thêm **nén thông minh** — tự tăng tốc khi không có gì đáng học, tự về 1x khi có biến cố hoặc điểm quyết định. | BA, Tech Lead, Game Designer | Có làm cơ chế nén thích ứng trong MVP không? | Hoặc game quá dài (bỏ giữa), hoặc người chơi tua qua phần dạy học | **Cao** |
| **X-2** | **Thuế có trong MVP không?** | Cần một thuế suất phẳng, 1 dòng trong P&L. Không có thuế thì không dạy được NOPAT/ROIC đúng. | Chuyên gia Kinh tế, BA | Có / Không, và thuế suất bao nhiêu | Phải gỡ LO-19 và NL-4 M3/M4 khỏi rubric | **Cao** |
| **X-3** | **Mô hình AR/AP: thực thể có kỳ hạn hay độ trễ tiền mặt?** | Phải là thực thể có kỳ hạn. Đây là điều kiện tiên quyết của toàn bộ trụ cột dòng tiền. | Tech Lead, BA | Chốt kiến trúc mô phỏng | CCC, Bridge, Kịch bản 3 đều thành trình diễn giả; game mất lý do tồn tại | **Cao** |
| **X-4** | **Kịch bản 2 (Bếp B2B + Quán 2) nằm ngoài MVP 1 cửa hàng.** Nhưng LO-19 (phân bổ vốn) và NL-4 M3 cần một bài toán "hai cơ hội cùng lúc". | Đề xuất biến thể 1 cửa hàng: *nâng cấp máy pha + thêm quầy takeaway (350 triệu)* vs *mở góc bán hạt rang xay cho quán khác + giữ 300 triệu dự phòng*. Giữ nguyên cấu trúc bài học, bỏ chi nhánh 2. | BA, Chuyên gia Kinh tế | Chấp nhận biến thể, hay gỡ LO-19 khỏi MVP? | Mất hẳn nhóm năng lực NL-4 ở mức M3+ trong MVP | **Cao** |
| **X-5** | **Chi phí cơ hội: P&L có lương chủ hay không?** | Không có lương chủ trong P&L; lương thị trường nằm hoàn toàn trong OC. | Chuyên gia Kinh tế, BA | Chốt một chiều | EP sai dấu trong nhiều trường hợp → thông điệp cốt lõi của game sai | **Cao** |
| **X-6** | **"Tua lại điểm quyết định" có làm hỏng tính khắc nghiệt của game?** | Productive failure cần chi phí thử nghiệm thấp. Giới hạn 1 lần/ván, chỉ sau khi đọc Post-Mortem, có ghi nhận riêng. | Game Designer, BA | Có / Không / Giới hạn khác | P3 (35% người chơi) bỏ game ở tháng 4–5, trước khi học xong | **Cao** |
| **X-7** | **EP có nên nằm trên HUD always-on như PHẦN 2.2 mô tả?** | Không trong tháng 1. Mở cuối tháng 2, luôn hiển thị theo tháng. HUD mặc định: Tiền mặt / Lãi góp hôm nay / Runway. | Game Designer, BA | Chốt nội dung HUD theo giai đoạn | EP âm nặng ngày 1 gây bỏ game; hoặc lệch đơn vị thời gian gây dạy sai | Trung bình |
| **X-8** | **DCF có hiện ở mốc 6 tháng không?** | Không. Thay bằng định giá theo bội số. | Chuyên gia Kinh tế, Game Designer | Chốt công cụ định giá cho MVP | Người chơi học rằng định giá là bấm số tới khi vừa ý | Trung bình |
| **X-9** | **Burn Multiple giữ hay bỏ trong MVP?** | Bỏ. Nhiễu mạnh với 1 quán, dễ dạy sai; Runway + Net Burn cùng mục đích và trực giác hơn. | Chuyên gia Kinh tế | Giữ / Bỏ | Thêm 1 chỉ số vào wall of numbers mà không thêm năng lực nào | Trung bình |
| **X-10** | **Classroom Mode thuộc MVP tới mức nào?** | Tối thiểu CM-01, CM-02, CM-03, CM-04, CM-06. CM-05 và CM-07 rất đáng nếu đủ nguồn lực. | BA, Tech Lead | Chốt phạm vi | Mất persona P4 — nhóm mang lại phân phối và uy tín học thuật | Trung bình |
| **X-11** | **Ai sở hữu nội dung microcopy sau Vòng 1?** | Giảng viên viết, Chuyên gia Kinh tế rà soát tính đúng, BA chốt vào backlog UI. Cần một nguồn duy nhất (single source of truth) cho chuỗi văn bản. | Tất cả | Chốt quy trình và nơi lưu | Microcopy phân mảnh trong code, không ai rà soát được tính đúng | Trung bình |
| **X-12** | **Ngưỡng LTV:CAC = 3 có giữ nguyên như tài liệu gốc?** | Đổi thành 3 dải, phù hợp F&B. Đặt CAC Payback cạnh Runway. | Chuyên gia Kinh tế | Chốt dải ngưỡng | Người chơi từ chối những chiến dịch tốt, hoặc học một quy ước sai ngành | Trung bình |
| **X-13** | **Bộ số nền của Kịch bản 1 (định phí 51% doanh thu) có giữ nguyên?** | Cần hiệu chỉnh về 35–40% để trực giác người học đúng với thực tế Việt Nam. | Chuyên gia Kinh tế, BA | Chốt bộ số nền mới cho Khu Phố Đại Học | Mọi bài học đúng công thức vẫn tạo trực giác sai về cấu trúc chi phí | Trung bình |
| **X-14** | **Trọng số đánh giá của người chơi thật ×5 (PHẦN 7.2)** | Hậu MVP. Khi làm, review chỉ được tác động tới **lượng khách**, không tác động tới **%CM**. | Game Designer | Chốt nguyên tắc khi mở multiplayer | Người chơi học rằng ảnh hưởng xã hội thắng kinh tế đơn vị | Thấp (ngoài MVP) |
| **X-15** | **Vay nóng trong 7 ngày ân hạn (PHẦN 4.4)** | Giữ, vì có thật, nhưng phải kèm Post-Mortem tính rõ chi phí thực theo năm và tỷ lệ cứu được so với không cứu được. | Game Designer, Chuyên gia Kinh tế | Chốt cách trình bày | Dạy rằng vay nóng là một công cụ quản trị bình thường | Thấp |
| **X-16** | **Số LO trong MVP: 28 có quá nhiều cho 12–18 giờ?** | Ước lượng 28 LO / 15 giờ ≈ 32 phút/LO. Khả thi nhưng sát. Nếu phải cắt, cắt theo thứ tự: LO-24, LO-06, LO-28, LO-19. | BA, Chuyên gia Kinh tế | Chốt danh sách LO cuối cùng cho MVP | Phủ nông, không LO nào đạt mức Áp dụng thật | Trung bình |
| **X-17** | **Tổng tỷ trọng Bloom > 100% do LO-14 và LO-16 được tính 2 cấp** | Chốt 1 cấp Bloom cho mỗi LO. | Giảng viên (tự xử lý Vòng 2) | Chốt bảng 2.7 | Điểm rubric không nhất quán | Thấp |

---

# PHẦN B — THẾ GIỚI CHIA SẺ (v0.2)

## 15. ĐIỀU CHỈNH GIẢ ĐỊNH SƯ PHẠM CHO THẾ GIỚI CHIA SẺ

### 15.1. Cái gì giữ nguyên, cái gì đổi

| Thành phần của v0.1 | Trạng thái ở v0.2 | Ghi chú |
| :--- | :--- | :--- |
| 28 LO của ARC-01 (§2) | **Giữ nguyên 100%** | Vận hành một quán vẫn là nền tảng; mọi người chơi phải đi qua |
| Lộ trình 17 khái niệm (§3) | **Giữ nguyên**, thêm 13 khái niệm online (§15.3) | Thứ tự theo ngày game không đổi |
| 24 cơ chế (§4) | Giữ nguyên; 9 cơ chế **đổi nguồn** từ NPC sang người chơi thật | Xem §15.2 |
| 17 khái niệm × 3 lớp + microcopy (§5) | **Giữ nguyên 100%** | |
| Khung Post-Mortem 6 phần (§6) | Giữ nguyên, **thêm phần 3b** và loại PM-Tương tác | §19 |
| Trần tải nhận thức (§7) | Giữ nguyên; **thêm trần mới cho thông tin về người chơi khác** | §15.4, §22.5 |
| Rubric 6 năng lực (§8) | Giữ nguyên; **thêm NL-7, NL-8, NL-9** | §16.8 |
| Onboarding 30 phút (§7.5) | **Chỉ còn đúng cho chế độ tập lái (bậc B0)** | §22.2 |
| 24 điểm phản biện kịch bản gốc (§10) | **Giữ nguyên toàn bộ** — các vấn đề #1…#24 vẫn chờ Vòng 2 với Chuyên gia Kinh tế | 3 mục được cập nhật phạm vi: #5, #20, #21 |

### 15.2. Chín cơ chế đổi nguồn biến cố: từ NPC sang người chơi thật

Đây là thay đổi giáo dục sâu nhất của v0.2. Cùng một cơ chế, nhưng khi đối phương là người thật thì **bài học khác đi**.

| Cơ chế (§4) | Ở v0.1 (NPC) dạy gì | Ở v0.2 (người thật) dạy thêm gì | Rủi ro mới |
| :--- | :--- | :--- | :--- |
| M-02 Đàm phán mặt bằng | Định phí và BEP | **Chủ nhà có lợi ích riêng**; giá thuê hình thành từ cung–cầu người chơi; hợp đồng hết hạn là một rủi ro có chủ thể (CH-02) | Mặt bằng tốt bị chiếm hết (RISK-M05) |
| M-04 Cấu trúc vốn | Chi phí vốn, áp lực dòng tiền | **Nhà đầu tư là người thật, có quyền giám sát và có thể pha loãng bạn**; thương lượng điều khoản | Bị lạm dụng bởi bên mạnh hơn (§17.3) |
| M-07/M-08 Nhân sự | Định phí vs biến phí | **Nhân sự chủ chốt có thể bị săn**; thị trường lao động có giá thật (CH-02) | Mất người giỏi liên tục → không học được vận hành |
| M-09 Đàm phán DPO | DPO và CCC | **Nhà cung cấp là người chơi có dòng tiền riêng**; DPO của bạn là DSO của họ — bài học đối xứng mạnh nhất của game | Người chơi lớn chèn ép công nợ |
| M-11 Hợp đồng kênh App | DSO, hoa hồng kênh | **Suất hiển thị là đấu giá giữa người chơi** → chi phí kênh nội sinh | Chiến tranh ngân sách hiển thị |
| M-12 Khuyến mãi | CM âm | **Giảm giá của bạn làm giảm doanh thu người khác** — và ngược lại; lý thuyết trò chơi về giá | Chiến tranh giá cả shard |
| M-14 Marketing | CAC | **CAC tăng vì người khác cùng đấu giá sự chú ý**; CAC là biến nội sinh của shard | CAC lạm phát làm mọi người lỗ |
| M-18 Phê duyệt CapEx | Quỹ dự phòng | Cơ hội đầu tư **thật** vào doanh nghiệp người khác → due diligence (§18) | Đầu tư vào mô hình lỗ, mất vốn thật |
| M-21 AR Market Lens | TAM, mật độ cạnh tranh | **Quan sát đối thủ là người thật trở thành học tập xã hội** (§21.5) | Rình rập, bắt chước mù |

> **Hệ quả thiết kế bắt buộc:** mọi tác động từ người chơi khác phải **đi vào sổ kế toán của bạn qua một con số có thể truy nguyên** (CH-01…CH-05 của brief). Nếu người chơi không thể chỉ ra "tôi mất bao nhiêu tiền vì ai làm gì", thì cạnh tranh chỉ gây thất vọng, không gây học tập. Đây là tiền đề của toàn bộ §19.

### 15.3. Mười ba khái niệm mới do thế giới chia sẻ sinh ra

Mỗi khái niệm vẫn tuân thủ quy ước 3 lớp của §5.1. Vì giới hạn độ dài, bảng dưới nêu trực giác + heuristic + công thức; microcopy đầy đủ nằm rải trong §17–§21.

| Mã | Khái niệm | (a) Trực giác trong game | (b) Quy tắc ngón tay | (c) Công thức / quy tắc quyết định | Mở khóa |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **KN-18** | **Hợp đồng là dòng tiền có điều kiện** | Mỗi hợp đồng vẽ thành một **ống nối** giữa hai két tiền, có van (điều kiện) và đồng hồ (thời hạn) | "Hợp đồng không phải lời hứa. Nó là một dòng tiền đã được lập trình." | `Giá trị hợp đồng = Σ (dòng tiền theo kỳ) − Σ (nghĩa vụ và phí phạt kỳ vọng)` | M3 |
| **KN-19** | **Pha loãng cổ phần (Dilution)** | Cái bánh pizza: miếng của bạn **giữ nguyên số phần trăm ghi trên giấy** nhưng bánh được chia lại khi có người mới góp | "Phần trăm của bạn chỉ giữ nguyên nếu bạn góp thêm theo tỷ lệ." | `%sau = %trước × (Pre-money mới / Post-money mới)` | M4 |
| **KN-20** | **Định giá trước và sau khi góp vốn (Pre/Post-money)** | Hai cái cân: một cân doanh nghiệp *chưa có tiền mới*, một cân *đã có* | "Tiền mới vừa là giá vừa là tài sản. Đừng đếm hai lần." | `Post-money = Pre-money + Số tiền góp`; `% nhà đầu tư = Góp / Post-money` | M4 |
| **KN-21** | **Chất lượng doanh thu (Revenue Quality)** | Doanh thu có **màu**: xanh = lặp lại, vàng = một lần, đỏ = do khuyến mãi tài trợ | "Hỏi: tháng sau doanh thu này còn không?" | `Doanh thu lặp lại = Doanh thu − Doanh thu một lần − Doanh thu do trợ giá` | M4 |
| **KN-22** | **Lợi nhuận chuẩn hóa (Normalized Earnings)** | Cái lược chải bỏ các cục bất thường khỏi dòng lợi nhuận | "Bỏ hết cái một lần ra, rồi hãy nhân 12." | `LN chuẩn hóa = LN kỳ − Khoản một lần + Chi phí còn thiếu (khấu hao, lương chủ, bảo trì)` | M4 |
| **KN-23** | **Rủi ro đối tác (Counterparty Risk)** | Mỗi đối tác có một **thanh độ tin** hiển thị lịch sử thực hiện hợp đồng, không phải lời tự giới thiệu | "Hợp đồng chỉ tốt bằng người ký nó." | `Tổn thất kỳ vọng = Số dư phải thu × Xác suất vỡ nợ × (1 − Tỷ lệ thu hồi)` | M3 |
| **KN-24** | **Rủi ro tập trung khách hàng** | Bàn 4 chân: rút một chân thì bàn đổ | "Khách lớn nhất chiếm bao nhiêu phần trăm? Trên 30% là bạn đang làm thuê cho họ." | `HHI khách hàng = Σ (tỷ trọng doanh thu từng khách)²` | M5 |
| **KN-25** | **Lợi suất bất động sản (Yield)** cho ARC-03 | Cái máy ATM gắn tường: tiền thuê ròng chảy ra mỗi tháng so với giá mua | "Tiền thuê ròng một năm chia giá mua. So nó với lãi gửi và với rủi ro trống." | `Yield ròng = (Tiền thuê năm − Chi phí sở hữu năm) / Giá trị tài sản` | M5 |
| **KN-26** | **Lãi suất theo rủi ro (Risk-based pricing)** cho ARC-05 | Cái cân: một bên là xác suất mất tiền, một bên là lãi đòi thêm | "Người càng dễ vỡ nợ, bạn càng phải đòi lãi cao — hoặc đòi tài sản bảo đảm." | `Lãi suất yêu cầu ≈ Lãi suất tham chiếu + Phần bù rủi ro + Phần bù thanh khoản` | M5 |
| **KN-27** | **Bất đối xứng thông tin** | Hai người chơi, một người nhìn thấy sổ sách, một người chỉ nhìn thấy mặt tiền quán | "Người biết nhiều hơn sẽ định giá tốt hơn. Hãy là người đó, hoặc trả tiền để biết." | Quy tắc: *không ký khi bên kia biết nhiều hơn bạn về đúng cái đang được định giá* | M4 |
| **KN-28** | **Chi phí giao dịch** | Mỗi lần ký là một lần tốn phí công chứng, phí môi giới, thời gian đàm phán | "Một thương vụ nhỏ có thể lỗ chỉ vì chi phí ký nó." | `Giá trị ròng = Lợi ích kỳ vọng − Phí giao dịch − Chi phí thời gian` | M3 |
| **KN-29** | **Uy tín là tài sản** (Credit & Trust Score) | Một con số công khai, đi theo nhân vật, mở hoặc đóng cửa | "Uy tín không làm tăng lãi góp. Nó làm giảm giá vốn của tiền và thời gian." | Dạy bằng bảng quy đổi: Trust Score → lãi vay, DPO được cấp, bội số định giá (§20.5) | M4 |
| **KN-30** | **Chi phí tuân thủ như một quyền chọn** | Cái mái che mua trước khi mưa: tốn tiền hằng tháng, cứu bạn một lần | "Tuân thủ là phí bảo hiểm. So nó với tổn thất của một lần bị đình chỉ." | `Giá trị tuân thủ = Xác suất bị kiểm tra × Tổn thất nếu vi phạm − Chi phí tuân thủ` | M3 |

### 15.4. Lộ trình mở khóa khái niệm online theo mốc phát hành

Lộ trình theo **ngày game** ở §3.2 không đổi. Bảng dưới xếp khái niệm online theo **mốc sản phẩm M3–M6** của brief, vì chúng phụ thuộc vào tính năng có sẵn hay chưa.

| Mốc | Tính năng có sẵn | Khái niệm mở | Năng lực mở | Trần thông tin về người chơi khác |
| :--- | :--- | :--- | :--- | :--- |
| **M2** | 1 người chơi qua hạ tầng server | — (toàn bộ Phần A) | NL-1…NL-6 | 0 — chưa có người chơi khác |
| **M3** | Nhu cầu nhiều người bán + Contract Engine; 2–8 người chơi | KN-18, KN-23, KN-28, KN-30 | **NL-7** (bậc hợp đồng 1–3) | **Tối đa 3 thông tin/đối thủ**: tên quán, giá niêm yết, khoảng cách |
| **M4** | Thị trường vốn, hồ sơ uy tín, shard 24 người | KN-19, KN-20, KN-21, KN-22, KN-27, KN-29 | **NL-8**, NL-7 (bậc 4–6) | **Tối đa 5**: + Trust Score, + thời gian hoạt động |
| **M5** | Thị trường mặt bằng/lao động, đấu giá, ARC-03/04 | KN-24, KN-25, KN-26 | NL-8 mức M3+ | **Tối đa 7**: + giá thuê mặt bằng công khai, + tin tuyển dụng |
| **M6** | Cân bằng server, chống lạm dụng, NPC Fill đầy đủ | — (tổng hợp) | **NL-9** | Giữ 7 |

> **Trần thông tin về người chơi khác là một quyết định sư phạm, không chỉ là cân bằng game.** Nếu hiện toàn bộ dữ liệu của 40 đối thủ cùng lúc, người chơi sẽ gặp một "wall of numbers" **nhân 40** — vượt xa mọi cảnh báo ở §7.3. Công cụ duy nhất luôn có là **một con số tổng hợp**: *"Áp lực cạnh tranh trong bán kính 400m: 6/10 (tăng từ 4/10 tháng trước)"*, bấm vào mới xem chi tiết tối đa 5 đối thủ gần nhất.

---

## 16. MỤC TIÊU HỌC TẬP BỔ SUNG THEO VỊ THẾ (LO-29 → LO-62)

Quy ước giữ nguyên §2: mã, phát biểu có động từ đo được, cấp Bloom, cơ chế game, cách đo.

### 16.1. Năng lực khác biệt của từng vị thế — bảng định hướng

| Vị thế | Câu hỏi năng lực cốt lõi | Năng lực KHÁC BIỆT so với chủ quán | Số LO mới |
| :--- | :--- | :--- | :--- |
| ARC-02 Nhà đầu tư | "Doanh nghiệp này đáng bao nhiêu, và tôi được bảo vệ thế nào?" | Định giá từ dữ liệu người khác lập; thẩm định; thiết kế điều khoản; quản lý danh mục | 6 (LO-29…34) |
| ARC-03 Chủ nhà | "Tài sản này sinh ra bao nhiêu, và ai trả được tiền thuê?" | Dòng tiền thụ động; rủi ro trống; thẩm định khả năng chi trả của khách thuê; đánh đổi giữa giá thuê cao và khách thuê bền | 5 (LO-35…39) |
| ARC-04 Nhà cung cấp | "Quy mô của tôi đến từ đâu, và ai đang giam tiền của tôi?" | Kinh tế quy mô; bán hàng B2B; quản trị nợ phải thu; rủi ro tập trung khách hàng | 5 (LO-40…44) |
| ARC-05 Chủ nợ | "Người này có trả được không, và nếu không thì tôi còn gì?" | Phân tích tín dụng; định giá rủi ro vào lãi suất; tài sản bảo đảm; thứ tự ưu tiên thanh toán | 4 (LO-45…48) |
| ARC-06 KOL | "Sự chú ý của tôi tạo ra giá trị gì, và uy tín tôi đáng bao nhiêu?" | Kinh tế của sự chú ý; định giá dịch vụ truyền thông theo hiệu suất; quản trị uy tín; xung đột lợi ích | 4 (LO-49…52) |
| ARC-07 Môi giới | "Thông tin tôi có đáng bao nhiêu với mỗi bên?" | Giá trị thông tin; chi phí giao dịch; làm trung gian giữa hai bên có lợi ích đối lập | 4 (LO-53…56) |
| **Xuyên vị thế** | "Tôi ký cái gì, với ai, và tôi còn kiểm soát được gì?" | Hợp đồng, thẩm định, đạo đức, dạy người khác | 6 (LO-57…62) |

### 16.2. ARC-02 — Nhà đầu tư / Đối tác góp vốn

| Mã | Phát biểu mục tiêu | Bloom | Cơ chế game dạy nó | Cách đo đã học được |
| :--- | :--- | :--- | :--- | :--- |
| **LO-29** | **Tính** tỷ lệ cổ phần nhận được từ số tiền góp và định giá pre/post-money | Áp dụng | Sàn gọi vốn: ô nhập số tiền góp, hệ thống hiện % tương ứng | Tính đúng % sai số ≤ 1 điểm phần trăm khi máy tính bị khóa (SA-11) |
| **LO-30** | **Phân tích** chất lượng doanh thu của đối tác: tách doanh thu lặp lại khỏi doanh thu một lần và doanh thu do trợ giá | Phân tích | Gói dữ liệu đối tác (§18.4) có 3 loại doanh thu được gắn mã màu nhưng **không** gắn nhãn sẵn | Phân loại đúng ≥ 5/7 khoản mục trong Thẻ Thẩm định |
| **LO-31** | **Tính** lợi nhuận chuẩn hóa của đối tác bằng cách loại khoản một lần và bổ sung chi phí còn thiếu | Áp dụng | Thẻ Chuẩn hóa trong bộ công cụ thẩm định | Lợi nhuận chuẩn hóa tính được lệch ≤ 15% so với giá trị hệ thống |
| **LO-32** | **Đánh giá** một mức định giá bằng bội số lợi nhuận chuẩn hóa và so với dải bội số ngành | Đánh giá | What-If định giá: trượt bội số 2x–10x, xem % cổ phần tương ứng | Từ chối hoặc đàm phán lại ≥ 2 thương vụ có bội số > 6x lợi nhuận chuẩn hóa |
| **LO-33** | **Thiết kế** bộ điều khoản bảo vệ cho khoản góp vốn (quyền thông tin, chống pha loãng, giải ngân theo mốc, ưu tiên thanh lý) | Sáng tạo | Trình soạn hợp đồng góp vốn: 8 điều khoản tùy chọn, mỗi điều khoản có giá đàm phán | Hợp đồng tự soạn có ≥ 3 điều khoản bảo vệ **và** được bên kia chấp nhận |
| **LO-34** | **Đánh giá** hiệu quả danh mục đầu tư bằng lợi suất thực nhận so với chi phí cơ hội, không bằng giá trị sổ sách | Đánh giá | Thẻ Danh mục: so cổ tức thực nhận + thay đổi giá trị với lãi suất tham chiếu | Nhận ra ≥ 1 khoản đầu tư có EP âm dù "trên giấy vẫn lãi" và nêu được lý do |

### 16.3. ARC-03 — Chủ nhà / Nhà đầu tư mặt bằng

| Mã | Phát biểu mục tiêu | Bloom | Cơ chế game dạy nó | Cách đo đã học được |
| :--- | :--- | :--- | :--- | :--- |
| **LO-35** | **Tính** lợi suất ròng của một mặt bằng sau chi phí sở hữu (thuế, bảo trì, môi giới, thời gian trống) | Áp dụng | Thẻ Tài sản: ô "lợi suất gộp" và "lợi suất ròng" lệch nhau rõ rệt | Tính đúng lợi suất ròng sai số ≤ 0,5 điểm phần trăm |
| **LO-36** | **Giải thích** vì sao một tháng trống làm giảm lợi suất năm nhiều hơn mức giảm giá thuê 8% | Hiểu | Hoạt ảnh: mặt bằng trống, tiền thuê = 0 nhưng chi phí sở hữu vẫn chạy | Chọn phương án "giảm giá giữ khách thuê" khi phép tính có lợi, trong ≥ 2/3 lần |
| **LO-37** | **Đánh giá** khả năng chi trả của người chơi muốn thuê bằng chỉ số của họ (tỷ lệ tiền thuê/doanh thu, Runway, CCC) | Đánh giá | Hồ sơ ứng viên thuê: xem được Trust Score và các chỉ số công khai | Từ chối ≥ 1 khách thuê trả giá cao nhưng Runway < 2 tháng, và nêu được lý do bằng số |
| **LO-38** | **Đánh giá** đánh đổi giữa hợp đồng ngắn hạn giá cao và hợp đồng dài hạn giá thấp hơn | Đánh giá | Trình soạn hợp đồng thuê: thời hạn × giá × điều khoản gia hạn | Lập luận bằng lợi suất kỳ vọng có tính xác suất trống, không chỉ bằng giá thuê |
| **LO-39** | **Phân tích** chi phí cơ hội của việc giữ một tài sản không cho thuê để chờ giá lên | Phân tích | Thẻ "Nếu bạn cho thuê ngay" so với "Nếu bạn chờ" | Nhận ra chi phí chờ đợi tích lũy và nêu được điểm hòa vốn của việc chờ |

### 16.4. ARC-04 — Nhà cung cấp / Bếp trung tâm

| Mã | Phát biểu mục tiêu | Bloom | Cơ chế game dạy nó | Cách đo đã học được |
| :--- | :--- | :--- | :--- | :--- |
| **LO-40** | **Tính** chi phí đơn vị theo bậc sản lượng và **giải thích** kinh tế quy mô | Áp dụng | Bảng bậc sản lượng: chi phí/kg giảm theo bậc, nhưng định phí xưởng tăng theo bậc | Chọn đúng bậc công suất cho lượng đơn hàng đã cam kết, ≥ 2/3 lần |
| **LO-41** | **Phân tích** tác động của việc cấp DPO cho khách hàng lên vốn lưu động của chính mình | Phân tích | **Bài học đối xứng:** DPO bạn cấp cho quán = DSO của bạn, hiện song song hai thẻ | Giải thích đúng trong SA-12 vì sao "cấp công nợ dài để thắng hợp đồng" làm bạn cần thêm vốn |
| **LO-42** | **Đánh giá** một đơn hàng lớn có yêu cầu công nợ 30 ngày: nhận hay từ chối | Đánh giá | Màn duyệt đơn B2B: hiện CM đơn hàng **và** nhu cầu vốn lưu động phát sinh | Từ chối hoặc đàm phán lại đơn hàng có CM dương nhưng làm Runway < 2 tháng |
| **LO-43** | **Tính** mức độ tập trung khách hàng và **đánh giá** rủi ro nếu khách lớn nhất rời đi | Đánh giá | Thẻ Cơ cấu khách hàng: biểu đồ tỷ trọng + mô phỏng "mất khách lớn nhất" | Giữ tỷ trọng khách lớn nhất ≤ 35% trong ≥ 2 tháng, hoặc nêu được kế hoạch dự phòng |
| **LO-44** | **Tính** tổn thất kỳ vọng từ nợ phải thu và **thiết kế** biện pháp bảo đảm | Sáng tạo | Lịch sử thực hiện hợp đồng của từng khách + tùy chọn ký quỹ/bảo đảm | Áp dụng ít nhất 1 biện pháp bảo đảm cho khách có Trust Score dưới ngưỡng |

### 16.5. ARC-05 — Chủ nợ / Cho vay ngang hàng

| Mã | Phát biểu mục tiêu | Bloom | Cơ chế game dạy nó | Cách đo đã học được |
| :--- | :--- | :--- | :--- | :--- |
| **LO-45** | **Phân tích** khả năng trả nợ của người vay bằng dòng tiền hoạt động, không bằng tài sản hay doanh thu | Phân tích | Hồ sơ vay: hiện cả doanh thu (hấp dẫn) và OCF (sự thật) | Dùng OCF làm căn cứ trong ≥ 70% quyết định cho vay |
| **LO-46** | **Tính** lãi suất yêu cầu từ xác suất vỡ nợ ước lượng và tỷ lệ thu hồi | Áp dụng | Bảng định giá khoản vay: trượt phần bù rủi ro, hiện lợi suất kỳ vọng | Lợi suất kỳ vọng sau tổn thất dương trong ≥ 80% khoản vay đã cấp |
| **LO-47** | **Đánh giá** giá trị thực của tài sản bảo đảm trong điều kiện thanh lý (20–30% giá gốc) | Đánh giá | Sàn đấu giá thanh lý: người chơi thấy giá thực thu khi tài sản bị bán | Định giá tài sản bảo đảm theo giá thanh lý, không theo giá mua, trong ≥ 2/3 lần |
| **LO-48** | **Giải thích** vì sao một danh mục cho vay tập trung vào một ngành hoặc một khu phố có rủi ro cao hơn tổng rủi ro từng khoản | Hiểu | Biến cố toàn khu (bão hòa, mùa thi) làm nhiều khoản vay xấu cùng lúc | Phân tán danh mục qua ≥ 3 loại người vay sau khi trải qua 1 cú sốc tương quan |

### 16.6. ARC-06 — KOL / Food Reviewer

| Mã | Phát biểu mục tiêu | Bloom | Cơ chế game dạy nó | Cách đo đã học được |
| :--- | :--- | :--- | :--- | :--- |
| **LO-49** | **Tính** số khách mới thực tế mà một chiến dịch quảng bá tạo ra, tách khỏi lượng khách tự nhiên | Áp dụng | Hợp đồng quảng bá theo hiệu suất: hệ thống đo khách mới có quy nguồn | Ước lượng của người chơi lệch ≤ 25% so với số đo thực |
| **LO-50** | **Định giá** dịch vụ quảng bá của mình theo giá trị tạo ra cho quán (giảm CAC của họ), không theo số người theo dõi | Đánh giá | Trình báo giá: hiện CAC hiện tại của quán khách hàng và CAC sau chiến dịch | Mức phí đưa ra nằm trong 20–50% giá trị CAC tiết kiệm được, trong ≥ 2/3 hợp đồng |
| **LO-51** | **Đánh giá** tác động dài hạn của việc quảng bá một quán có chất lượng kém lên uy tín của chính mình | Đánh giá | Uy tín KOL giảm khi khách do mình giới thiệu đánh giá thấp quán đó | Từ chối ≥ 1 hợp đồng trả cao từ quán có điểm chất lượng thấp, và nêu được lý do bằng số |
| **LO-52** | **Giải thích** bất đối xứng thông tin: vì sao người đọc không thể phân biệt review thật và review được trả tiền, và vì sao công bố tài trợ làm tăng giá trị dài hạn | Hiểu | Tùy chọn "công bố tài trợ": giảm hiệu lực tức thì ~20% nhưng tăng độ bền uy tín | Chọn công bố tài trợ trong ≥ 50% hợp đồng sau khi đã trải qua 1 lần mất uy tín |

### 16.7. ARC-07 — Môi giới / Tư vấn

| Mã | Phát biểu mục tiêu | Bloom | Cơ chế game dạy nó | Cách đo đã học được |
| :--- | :--- | :--- | :--- | :--- |
| **LO-53** | **Tính** giá trị của một thông tin bằng mức thay đổi quyết định mà nó tạo ra | Áp dụng | Trình báo giá tư vấn: so sánh quyết định có và không có thông tin | Mức phí tư vấn đưa ra tỷ lệ với giá trị tạo ra, trong ≥ 2/3 lần |
| **LO-54** | **Phân tích** chi phí giao dịch của một thương vụ và **đánh giá** khi nào thương vụ nhỏ không đáng ký | Phân tích | Mỗi hợp đồng có phí công chứng, phí môi giới, thời gian đàm phán tính bằng ngày game | Từ chối ≥ 1 thương vụ có lợi ích kỳ vọng nhỏ hơn chi phí giao dịch |
| **LO-55** | **Đánh giá** một xung đột lợi ích khi đại diện cho cả hai bên và **chọn** cách xử lý | Đánh giá | Tình huống: cả người thuê và chủ nhà đều trả hoa hồng cho bạn | Công bố xung đột hoặc chọn một bên; Trust Score phản ánh hệ quả |
| **LO-56** | **Thiết kế** một thương vụ ba bên tạo giá trị cho cả ba (ví dụ: liên minh thu mua giữa 3 quán) | Sáng tạo | Trình kết nối đa bên: ghép ≥ 3 người chơi vào một hợp đồng | Thương vụ ba bên được ký và cả ba bên đều có EP dương sau 1 tháng |

### 16.8. Xuyên vị thế — Hợp đồng, Thẩm định, Đạo đức, Dạy người khác

| Mã | Phát biểu mục tiêu | Bloom | Cơ chế game dạy nó | Cách đo đã học được |
| :--- | :--- | :--- | :--- | :--- |
| **LO-57** | **Sáng tạo** một bộ SOP đủ rõ để quán vận hành đạt ≥ 85% hiệu suất khi mình offline hoặc khi người khác thực thi | Sáng tạo | Trình soạn SOP + vận hành offline (DEC-014) + nhượng quyền | Hiệu suất quán khi offline ≥ 85% trong 7 ngày game liên tiếp |
| **LO-58** | **Phân tích** một hợp đồng chưa ký và **chỉ ra** điều khoản có chi phí kỳ vọng cao nhất, kèm số | Phân tích | Thẻ Tóm tắt Hợp đồng (§17.4) có nút "xếp điều khoản theo chi phí" bị khóa 1 lần/hợp đồng | Chỉ đúng điều khoản đắt nhất trong ≥ 4/6 hợp đồng (SA-13) |
| **LO-59** | **Đánh giá** độ tin cậy của số liệu do người chơi khác cung cấp bằng kiểm chứng chéo | Đánh giá | Ba mức dữ liệu đối tác (§18.4); nguồn công khai từ ledger để đối chiếu | Phát hiện ≥ 2/3 trường hợp số liệu được làm đẹp trước khi ký |
| **LO-60** | **Phân loại** một hành vi cạnh tranh vào 3 vùng (lành mạnh / gay gắt nhưng hợp pháp / phá hoại) và **nêu** hệ quả kinh tế của mỗi vùng | Phân tích | Nhật ký Cạnh tranh: mỗi hành động của mình và của người khác được xếp vùng sau khi xảy ra | Phân loại đúng ≥ 8/10 hành vi trong mini-game cuối tháng 3 |
| **LO-61** | **Đánh giá** một đề nghị thông đồng giá: lợi ích ngắn hạn, tính bất ổn nội tại, và hệ quả nếu bị điều tra | Đánh giá | Đề nghị thông đồng từ người chơi hoặc NPC, có bảng số lợi ích/rủi ro | Nêu được cả 3 yếu tố trong Thẻ Quyết định, bất kể chọn tham gia hay không |
| **LO-62** | **Sáng tạo** một lời giải thích khái niệm tài chính cho một người chơi mới sao cho họ áp dụng đúng | Sáng tạo | Hệ thống cố vấn (§21.2): mentor viết ghi chú, học viên áp dụng | Học viên của bạn đạt NL-1 ≥ M2 trong ≤ 3 tuần game kể từ khi được ghép cặp |

### 16.9. Ba nhóm năng lực mới và rubric 4 mức

| Mã | Nhóm năng lực | Câu hỏi năng lực cốt lõi | LO thuộc nhóm |
| :--- | :--- | :--- | :--- |
| **NL-7** | **Đàm phán & Hợp đồng** | "Bạn ký cái gì, và bạn hiểu nó đáng bao nhiêu?" | LO-33, LO-38, LO-54, LO-57, LO-58 |
| **NL-8** | **Thẩm định & Rủi ro đối tác** | "Bạn tin ai, dựa trên bằng chứng nào?" | LO-30, LO-31, LO-37, LO-43, LO-44, LO-45, LO-59 |
| **NL-9** | **Đạo đức & Tuân thủ** | "Bạn thắng bằng cách tạo giá trị hay bằng cách lấy của người khác?" | LO-51, LO-52, LO-55, LO-60, LO-61 |

#### NL-7 — Đàm phán & Hợp đồng

| Mức | Mô tả hành vi quan sát được | Bằng chứng định lượng |
| :--- | :--- | :--- |
| **M1 Mới tập** | Ký ngay khi thấy con số chính có lợi; bỏ qua cảnh báo điều khoản; không đàm phán lần nào | Thời gian đọc Thẻ Tóm tắt Hợp đồng < 8 giây; ≥ 1 lần ký hợp đồng có cảnh báo đỏ chưa mở xem |
| **M2 Biết làm** | Đọc hết Thẻ Tóm tắt; nhận ra ≥ 1 điều khoản bẫy khi được đánh dấu; đàm phán 1 biến (thường là giá) | Mở xem ≥ 80% cảnh báo đỏ; có ≥ 3 lượt đàm phán ngược (counter-offer) |
| **M3 Thành thạo** | Đàm phán **nhiều biến cùng lúc** (đánh đổi giá ↔ kỳ hạn ↔ phạt); biết BATNA của mình trước khi vào bàn | ≥ 2 hợp đồng được cải thiện ở ≥ 2 điều khoản; chỉ đúng điều khoản đắt nhất ≥ 4/6 lần (LO-58) |
| **M4 Chuyên gia** | **Soạn** điều khoản bảo vệ cho mình và cho đối tác, tạo thương vụ cả hai bên đều có lợi; viết SOP người khác thực thi được | ≥ 1 hợp đồng tự soạn có ≥ 3 điều khoản bảo vệ và được chấp nhận; hiệu suất offline ≥ 85% (LO-57) |

#### NL-8 — Thẩm định & Rủi ro đối tác

| Mức | Mô tả hành vi | Bằng chứng định lượng |
| :--- | :--- | :--- |
| **M1** | Tin số liệu tự khai của đối tác; quyết định dựa trên doanh thu và lời giới thiệu | Mở Thẻ Thẩm định < 30% thương vụ; ≥ 1 lần góp vốn/cho vay mà không xem sổ |
| **M2** | Mở sổ sách đối tác; xem Trust Score và lịch sử thực hiện hợp đồng | Hoàn thành ≥ 4/7 khối checklist thẩm định; đối chiếu ≥ 1 nguồn công khai |
| **M3** | Chuẩn hóa lợi nhuận và tách chất lượng doanh thu trước khi định giá; kiểm chứng chéo ≥ 2 nguồn | Hoàn thành ≥ 6/7 khối; phát hiện ≥ 2/3 trường hợp số liệu được làm đẹp (LO-59) |
| **M4** | Tự thiết kế điều kiện giải ngân theo mốc và biện pháp bảo đảm phù hợp mức rủi ro đã ước lượng | ≥ 1 thương vụ có giải ngân theo mốc; tổn thất thực tế từ đối tác ≤ 20% tổng vốn đã cam kết trong 6 tháng |

#### NL-9 — Đạo đức & Tuân thủ

| Mức | Mô tả hành vi | Bằng chứng định lượng |
| :--- | :--- | :--- |
| **M1** | Không phân biệt được cạnh tranh gay gắt và phá hoại; dùng đòn có chi phí mà không biết mình đang trả | Mini-game phân vùng < 6/10; ≥ 1 lần bị điều tra hoặc bị phạt |
| **M2** | Phân loại đúng hành vi; giữ chỉ số tuân thủ trên ngưỡng; không dùng đòn thuộc vùng phá hoại | Mini-game ≥ 8/10; điểm vệ sinh ≥ 90% trong 2 tháng; không có vi phạm bị xác nhận |
| **M3** | Dùng tuân thủ như vũ khí phòng vệ có chủ đích; công bố tài trợ/xung đột lợi ích khi có | Phản đòn thành công ≥ 1 lần trước review bẩn hoặc tố cáo sai; Trust Score ở nhóm 30% cao nhất shard |
| **M4** | Từ chối thương vụ có lợi ngắn hạn vì hệ quả dài hạn, **và nêu được phép tính** biện minh cho việc từ chối | ≥ 2 lần từ chối có ghi chú định lượng trong Thẻ Quyết định; không tham gia thông đồng dù có đề nghị có lợi, hoặc tham gia rồi rút với lập luận bằng số |

> **Cảnh báo về đo lường đạo đức:** rubric NL-9 **không chấm điểm người chơi là người tốt hay xấu**. Nó chỉ đo **năng lực nhận biết hệ quả**. Một người chơi thông đồng giá **và tính đúng rủi ro bị điều tra** vẫn đạt M3; một người chơi không bao giờ làm gì xấu nhưng không biết vì sao thì chỉ ở M1. Nếu chấm theo đạo đức, game trở thành bài giảng — vi phạm nguyên lý §0.3.

### 16.10. Tổng số LO sau v0.2 và cảnh báo về phạm vi

| Nhóm | Số LO | Áp dụng cho |
| :--- | :--- | :--- |
| Phần A (LO-01…28) | 28 | **Mọi người chơi** |
| ARC-02…ARC-07 (LO-29…56) | 28 | Chỉ người chơi chọn vị thế đó — **mỗi người chỉ gặp 4–6 LO trong số này** |
| Xuyên vị thế (LO-57…62) | 6 | **Mọi người chơi** từ mốc M3 |
| **Tổng danh mục** | **62** | |
| **Tải thực tế cho một người chơi** | **28 + 6 + 4…6 = 38–40** | |

> **Xung đột X-20:** 62 LO trong danh mục nhưng chỉ 38–40 LO cho một người chơi. Rubric và báo cáo học tập phải **tính theo vị thế**, không theo tổng danh mục — nếu không, mọi người chơi đều hiện "chưa đạt" ở 2/3 mục tiêu. Cần BA chốt cấu trúc hồ sơ năng lực theo vị thế.

---

## 17. DẠY ĐỌC VÀ ĐÀM PHÁN HỢP ĐỒNG

### 17.1. Vì sao đây là nội dung giáo dục quan trọng nhất của chế độ online

Trong Phần A, người chơi học **quản trị cái mình sở hữu**. Trong thế giới chia sẻ, phần lớn rủi ro và cơ hội đến qua **cái mình ký với người khác**. Brief đã chốt: mọi hợp tác đi qua **Contract Engine**, không qua lời hứa trong chat. Điều đó biến hợp đồng từ một thủ tục thành **artifact học tập trung tâm**.

Ba lý do sư phạm:
1. **Hợp đồng là nơi khái niệm tài chính trở thành hệ quả.** DPO không còn là một con số trong báo cáo mà là một dòng chữ bạn đã ký.
2. **Nó dạy được bằng productive failure có giới hạn tổn thất.** Một điều khoản xấu gây đau nhưng không giết ngay — đúng vùng học tập tốt nhất.
3. **Đây là năng lực chuyển giao mạnh nhất sang đời thực.** Người học sẽ không bao giờ tính DCF trong đời, nhưng sẽ ký hợp đồng thuê nhà.

### 17.2. Lộ trình 6 bậc hợp đồng

Nguyên tắc: **mỗi bậc thêm đúng một loại phức tạp mới.** Không bậc nào thêm hai thứ.

| Bậc | Loại hợp đồng | Phức tạp MỚI được thêm | Số điều khoản | Mở khóa | Điều kiện tiên quyết |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **1** | **Thuê mặt bằng (đơn giản)** | Nghĩa vụ định kỳ + tiền cọc | 5 | Ngày 0 (tập lái) | — |
| **2** | **Cung ứng nguyên liệu** | **Kỳ hạn thanh toán (DPO)** và điều kiện giá theo sản lượng | 7 | Tuần 3 / M3 | Bậc 1; đã mở KN-05 (DPO) |
| **3** | **Lao động** | **Phân biệt định phí / biến phí trong điều khoản**; điều khoản đào tạo và bồi thường | 8 | Tháng 1 / M3 | Bậc 2; đã mở LO-13 |
| **4** | **Vay có tài sản bảo đảm** | **Tài sản bảo đảm, thứ tự ưu tiên, điều kiện vi phạm (covenant)** | 11 | Tháng 3 / M4 | Bậc 3; CC-02; đã mở KN-08 (Runway) |
| **5** | **Nhượng quyền** | **Phí theo doanh thu + nghĩa vụ tuân thủ tiêu chuẩn + quyền kiểm tra** | 13 | Tháng 5 / M5 | Bậc 4; CC-TN; LO-57 (SOP) |
| **6** | **Góp vốn cổ phần** | **Pha loãng, quyền thông tin, quyền phủ quyết, ưu tiên thanh lý, giải ngân theo mốc** | 16 | Tháng 4 / M4 | Bậc 4; **CC-07 bắt buộc**; đã mở KN-19, KN-20 |

> **Luật cứng:** người chơi **không thể ký hợp đồng bậc 4–6 trước khi có CC-07 (Chứng nhận Đàm phán)**. Đây là ngoại lệ duy nhất của nguyên tắc "không chặn quyết định sai" ở §0.3 — vì tổn thất của một hợp đồng góp vốn tồi có thể xoá sạch 6 tháng học tập, và vì nó liên quan tới tài sản của **người chơi khác**. Lý do được nói rõ với người chơi: *"Hợp đồng này ràng buộc cả tiền của người khác. Hãy đọc xong 3 hợp đồng đơn giản trước."*

### 17.3. Giải phẫu một hợp đồng — năm khối người chơi phải đọc

Mọi Thẻ Tóm tắt Hợp đồng đều có đúng 5 khối, luôn cùng thứ tự, để hình thành thói quen đọc:

| Khối | Tên | Câu hỏi khối này trả lời | Hiển thị |
| :--- | :--- | :--- | :--- |
| **K1** | **Tôi được gì, khi nào** | Dòng tiền vào của tôi theo kỳ | Biểu đồ dòng tiền vào theo tháng |
| **K2** | **Tôi phải làm gì, khi nào** | Dòng tiền ra và nghĩa vụ phi tiền của tôi | Biểu đồ dòng tiền ra + danh sách nghĩa vụ |
| **K3** | **Nếu tôi không làm được thì sao** | Phí phạt, cưỡng chế, mất tài sản bảo đảm | Số tiền tối đa có thể mất, in đậm |
| **K4** | **Nếu họ không làm được thì sao** | Quyền của tôi, khả năng thu hồi thực tế | Tỷ lệ thu hồi kỳ vọng, không phải giá trị danh nghĩa |
| **K5** | **Tôi thoát ra bằng cách nào** | Điều kiện chấm dứt, thời hạn, phí thoát | Chi phí thoát ra theo từng thời điểm |

> **Phát hiện sư phạm:** người chơi mới đọc K1 rồi ký. Người chơi M3 đọc K3 và K5 trước tiên. Hệ thống đo đúng thứ tự mở khối (event T-22) và dùng nó làm bằng chứng cho NL-7 — **đây là một stealth assessment gần như hoàn hảo** vì người chơi không biết thứ tự đọc đang được ghi.

### 17.4. Thư viện 18 điều khoản bẫy (Trap Clause Library)

Nguyên tắc viết thư viện: mỗi điều khoản bẫy phải **có thật trong kinh doanh Việt Nam**, **nghe hợp lý khi đọc nhanh**, và **có hậu quả tính được bằng số**.

| Mã | Điều khoản | Xuất hiện ở | Nghe có vẻ | Hậu quả thật (ví dụ số) | Dấu hiệu nhận ra | Cách đàm phán lại |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| **TRAP-01** | Hoa hồng kênh tính **trên giá niêm yết gốc**, không trên giá sau giảm | Bậc 2, kênh App | "Vẫn 25% như thỏa thuận" | Giảm giá 40%: CM từ +32.000 xuống **−500/ly**; 9.000 ly = lỗ 109.500.000/tháng (§6.5) | Đọc kỹ cụm "tính trên giá niêm yết" | Đổi sang "trên giá thực thu"; nếu không được thì giới hạn mức giảm giá ≤ 20% |
| **TRAP-02** | Tiền thuê **tăng theo doanh thu** (phần trăm doanh thu vượt ngưỡng) | Bậc 1 | "Giá thuê cơ bản rẻ hơn 20%" | Doanh thu 300.000.000/tháng với 8% phần vượt 150.000.000 → thuê tăng thêm 12.000.000/tháng, đúng lúc bạn vừa thành công | Có cụm "doanh thu" trong điều khoản tiền thuê | Chốt trần tuyệt đối cho tiền thuê, hoặc đổi sang tăng theo CPI |
| **TRAP-03** | Không có **quyền ưu tiên gia hạn** | Bậc 1 | Không ai nói gì về nó | Tháng 11: đối thủ trả cao hơn 30%, bạn mất mặt bằng đã gây dựng tệp khách; thiệt hại = giá trị tệp khách + CapEx chưa khấu hao | Khối K5 trống ở phần gia hạn | Thêm quyền ưu tiên gia hạn cùng điều kiện, hoặc hợp đồng 3 năm |
| **TRAP-04** | **Cọc không hoàn lại** trong mọi trường hợp | Bậc 1 | "Thủ tục bình thường" | Cọc 6 tháng = 108.000.000 trở thành chi phí chìm ngay ngày ký, triệt tiêu mọi phương án pivot (§6.6) | Cụm "không hoàn lại trong mọi trường hợp" | Hoàn một phần theo thời gian còn lại, hoặc cho phép chuyển nhượng hợp đồng |
| **TRAP-05** | **Cam kết sản lượng tối thiểu** (take-or-pay) | Bậc 2 | "Giá rẻ hơn 12% nếu cam kết" | Cam kết 800kg/tháng nhưng mùa thi chỉ bán được 500kg → vẫn trả tiền 800kg: mất 5.400.000/tháng cho hàng không dùng | Cụm "tối thiểu" + "hoặc thanh toán phần thiếu" | Hạ mức cam kết xuống dưới sản lượng thấp nhất 12 tháng; thêm điều khoản chuyển kỳ |
| **TRAP-06** | **Độc quyền một nhà cung cấp** | Bậc 2 | "Để được giá tốt nhất" | Khi họ tăng giá 15% và cắt DPO (Kịch bản 3), bạn không có nguồn thay thế → CCC từ −5 lên +15 ngày, hụt hơn 100.000.000 vốn lưu động | Cụm "duy nhất", "không mua từ nguồn khác" | Giới hạn độc quyền theo nhóm hàng, hoặc cho phép 20% mua ngoài |
| **TRAP-07** | **Đơn phương điều chỉnh giá** với thông báo trước 7 ngày | Bậc 2 | "Theo biến động thị trường" | Giá vốn tăng 15% giữa tháng, bạn đã in menu và không kịp tăng giá bán → %CM giảm 6 điểm phần trăm trong 1 kỳ | Cụm "có quyền điều chỉnh" không kèm trần | Chốt trần điều chỉnh ≤ 5%/kỳ và thông báo trước 30 ngày |
| **TRAP-08** | **Bồi thường đào tạo** quá cao với nhân sự | Bậc 3 | "Bảo vệ đầu tư đào tạo" | Bạn là bên phải trả khi **mình** cho nhân viên nghỉ: 3 tháng lương × 4 người = 72.000.000 ngoài dự kiến | Điều khoản có hiệu lực hai chiều hay một chiều | Chỉ áp dụng khi nhân viên tự nghỉ trong 6 tháng đầu; giảm mức bồi thường |
| **TRAP-09** | **Covenant dòng tiền** trong hợp đồng vay | Bậc 4 | "Chỉ là chỉ tiêu theo dõi" | Vi phạm "OCF/Nợ gốc ≥ 1,2" một kỳ → **toàn bộ nợ đến hạn ngay** (acceleration): 300.000.000 phải trả trong 15 ngày khi Runway còn 1,8 tháng | Cụm "đến hạn ngay lập tức", "tăng tốc trả nợ" | Thêm thời gian khắc phục 60–90 ngày; nới ngưỡng; đổi sang chế tài tăng lãi thay vì đến hạn |
| **TRAP-10** | **Tài sản bảo đảm là toàn bộ tài sản** (không giới hạn) | Bậc 4 | "Thủ tục chuẩn của ngân hàng" | Vay 200.000.000 nhưng thế chấp toàn bộ thiết bị trị giá 600.000.000 → không thể vay thêm từ ai, và mất tất cả nếu vỡ nợ | Thiếu danh sách tài sản cụ thể | Giới hạn tài sản bảo đảm theo danh sách, giá trị ≤ 150% khoản vay |
| **TRAP-11** | **Lãi suất thả nổi không trần** | Bậc 4 | "Hiện tại chỉ 1,1%/tháng" | Lãi tăng lên 1,8%/tháng: chi phí lãi trên dư nợ 300.000.000 từ 3.300.000 lên 5.400.000/tháng, đúng lúc doanh thu giảm | Thiếu cụm "trần lãi suất" | Chốt trần, hoặc cố định 12 tháng đầu |
| **TRAP-12** | **Phí nhượng quyền theo doanh thu, không theo lợi nhuận** | Bậc 5 | "Chỉ 6% doanh thu, rất nhẹ" | Doanh thu 200.000.000 với %CM 55% và định phí 90.000.000 → lãi 20.000.000; phí 12.000.000 = **60% lợi nhuận của bạn** | So phí với lãi góp, không với doanh thu | Đổi sang phí cố định + phần trăm nhỏ, hoặc phí theo bậc lợi nhuận |
| **TRAP-13** | **Nghĩa vụ mua nguyên liệu từ bên nhượng quyền** | Bậc 5 | "Để đảm bảo chất lượng" | Giá vốn cao hơn thị trường 18% → %CM giảm từ 55% xuống 48%, BEP tăng 15% | Kết hợp TRAP-06 trong hợp đồng nhượng quyền | Chốt giá không cao hơn thị trường quá 5%, hoặc chỉ bắt buộc với 3 nguyên liệu chủ lực |
| **TRAP-14** | **Không có quyền thông tin** cho nhà đầu tư | Bậc 6 | Không ai nói gì về nó | Góp 400.000.000 lấy 30% nhưng chỉ nhận bản tự khai do bên kia chọn gửi → không phát hiện được lợi nhuận đã được làm đẹp (§19.5) | Khối K1 có cổ tức nhưng không có "báo cáo" | Yêu cầu báo cáo tháng xuất trực tiếp từ ledger + quyền yêu cầu kiểm toán 1 lần/năm |
| **TRAP-15** | **Không có chống pha loãng** | Bậc 6 | "Vòng sau sẽ cùng nhau quyết định" | Vòng sau pre-money 700.000.000, góp thêm 300.000.000 → cổ phần của bạn từ 30% xuống **21%**; giá trị từ 400.000.000 xuống 210.000.000 | Khối K1 không nói gì về vòng gọi vốn tiếp theo | Thêm quyền góp thêm theo tỷ lệ (pre-emptive right) hoặc chống pha loãng dạng broad-based |
| **TRAP-16** | **Giải ngân một lần toàn bộ** | Bậc 6 | "Để họ có đủ vốn làm nhanh" | Mất toàn bộ 400.000.000 ngay cả khi mô hình thất bại ở tháng thứ 2; so với giải ngân 2 đợt thì bảo toàn được 250.000.000 | Không có cụm "theo mốc" trong khối K2 | Chia 2–3 đợt gắn với mốc đo được (doanh thu chuẩn hóa, CCC, Runway) |
| **TRAP-17** | **Quyền phủ quyết quá rộng** cho nhà đầu tư nhỏ | Bậc 6 | "Chỉ để bảo vệ khoản đầu tư" | Cổ đông 15% phủ quyết mọi chi tiêu > 20.000.000 → bạn không thể đổi nhà cung cấp khi bị cắt công nợ, mất 7 ngày quyết định trong cơn khủng hoảng thanh khoản | Danh sách việc cần chấp thuận quá dài | Giới hạn phủ quyết vào 3–5 việc trọng yếu, nâng ngưỡng giá trị |
| **TRAP-18** | **Hoa hồng KOL trả trước, không theo hiệu suất** | Bậc 2/5 | "Phí cố định cho dễ tính" | Trả trước 25.000.000, chiến dịch mang về 180 khách mới → CAC thực 139.000/khách trong khi LTV chỉ 80.000 | Khối K2 có dòng tiền ra nhưng khối K1 không có chỉ tiêu đo | Chuyển sang trả theo khách mới có quy nguồn, hoặc trả trước ≤ 30% |
| **TRAP-19** | **Mơ hồ xuyên ngôn ngữ** (điều khoản UGC bị diễn giải khác nhau bởi 2 bên khác locale) | Mọi bậc có UGC xuyên locale (X-10) | "Điều khoản viết rõ ràng mà" — rõ với người viết, không chắc rõ với người đọc locale khác | Hai bên hiểu khác nhau về một điều khoản tự do nhập → tranh chấp; hệ thống ghi nhận và sinh Post-Mortem PM-Tương tác dùng khung 4 nguồn ở §19.2, trong đó "khác biệt ngôn ngữ" là một dòng công khai ở N1/N2 — không đổ hết cho một bên | Tác giả UGC và người xem có `LocaleCode` khác nhau trên cùng điều khoản tự do nhập | Không xóa được bằng dịch máy một mình (xem cảnh báo tĩnh ở §17.5); đàm phán lại bằng câu rõ nghĩa hơn, hoặc nhờ trọng tài trung lập đọc cả 2 bản |

### 17.5. Thiết kế cảnh báo giáo dục trước khi ký — giải thích, không chặn

**Nguyên tắc tối cao (từ §0.3):** hệ thống **giải thích hậu quả bằng số của chính người chơi, rồi để họ ký nếu họ muốn**. Chặn quyết định sai sẽ giết productive failure và biến game thành bài giảng. Ngoại lệ duy nhất: cổng CC-07 ở §17.2.

Ba mức cảnh báo:

| Mức | Khi nào | Hình thức | Có chặn? | Yêu cầu tương tác |
| :--- | :--- | :--- | :--- | :--- |
| **Xanh — Ghi nhận** | Điều khoản bình thường | Icon nhỏ cạnh dòng điều khoản | Không | Không |
| **Vàng — Lưu ý** | Điều khoản có chi phí kỳ vọng > 5% lợi nhuận tháng hiện tại | Dòng diễn giải mở sẵn, có số | Không | Không |
| **Đỏ — Cảnh báo** | Điều khoản thuộc thư viện TRAP, **hoặc** chi phí kỳ vọng xấu nhất > 1 tháng lợi nhuận, **hoặc** làm Runway sau ký < 2 tháng | Thẻ cảnh báo riêng, phải mở xem; nút ký đổi màu nhưng **vẫn bấm được** | **Không** | Phải (a) mở xem thẻ, và (b) nhập dự đoán ở ô "Bạn nghĩ điều khoản này sẽ làm bạn mất bao nhiêu nếu kịch bản xấu xảy ra?" |

**Cấu trúc nội dung của một cảnh báo đỏ** — 4 dòng, không hơn:
1. Điều khoản nói gì (viết lại bằng tiếng Việt thường, không phải ngôn ngữ hợp đồng).
2. Kịch bản xấu cụ thể, **dùng số của chính người chơi**.
3. Số tiền tối đa có thể mất, hoặc tác động lên Runway.
4. Một câu hỏi, không phải một lời khuyên.

#### Bốn microcopy cảnh báo đỏ viết sẵn

> **TRAP-01 — Hoa hồng tính trên giá gốc**
> Hợp đồng ghi phí {commission_pct}% tính trên **giá niêm yết**, không phải giá khách thực trả. Nếu bạn giảm giá {discount_pct}% như kế hoạch, mỗi ly thu về {net_price} đồng nhưng vẫn trả {commission_amount} đồng phí — lãi góp của bạn thành **{cm_result} đồng/ly**.
> Với sản lượng {projected_qty} ly/tháng mà họ cam kết, điều này làm bạn mất **{monthly_impact} đồng/tháng**, và Runway của bạn còn **{runway_after}**.
> *Bạn nghĩ mức giảm giá tối đa nào vẫn giữ được lãi góp dương?*

> **TRAP-09 — Covenant dòng tiền**
> Hợp đồng ghi: nếu dòng tiền hoạt động chia nợ gốc phải trả tụt dưới {covenant_threshold} trong **một kỳ bất kỳ**, toàn bộ khoản vay {loan_amount} đồng **đến hạn ngay lập tức**.
> Trong 6 tháng vừa qua, chỉ số này của bạn đã có {breach_count} tháng dưới ngưỡng đó. Nếu nó xảy ra lần nữa, bạn phải tìm {loan_amount} đồng trong 15 ngày, trong khi két hiện có {cash} đồng.
> Không có điều khoản thời gian khắc phục (cure period) trong hợp đồng này.
> *Bạn sẽ lấy tiền ở đâu nếu điều đó xảy ra vào tháng mưa?*

> **TRAP-15 — Không có chống pha loãng**
> Hợp đồng cho bạn {equity_pct}% cổ phần, nhưng không có điều khoản nào bảo vệ tỷ lệ đó khi doanh nghiệp gọi vốn vòng sau.
> Nếu vòng sau gọi thêm {next_round} đồng ở mức định giá trước tiền {next_premoney} đồng, tỷ lệ của bạn sẽ giảm từ {equity_pct}% xuống **{diluted_pct}%** — giá trị phần của bạn từ {current_value} xuống {diluted_value} đồng, dù bạn không làm gì sai.
> Hai điều khoản có thể sửa việc này: quyền góp thêm theo tỷ lệ, hoặc điều khoản chống pha loãng.
> *Bạn có sẵn bao nhiêu tiền để góp thêm ở vòng sau nếu cần giữ tỷ lệ?*

> **TRAP-12 — Phí nhượng quyền theo doanh thu**
> Phí {royalty_pct}% nghe nhỏ vì nó tính trên doanh thu. Nhưng doanh thu không phải tiền của bạn.
> Với doanh thu {revenue} và lợi nhuận {profit} đồng/tháng hiện tại, phí này là {royalty_amount} đồng — tức **{royalty_share_of_profit}% lợi nhuận** của bạn.
> Nếu doanh thu giảm 20% mà định phí không giảm, phí vẫn thu theo doanh thu còn lợi nhuận của bạn về {stressed_profit} đồng.
> *Bạn muốn trả theo cái bạn thu, hay theo cái bạn giữ được?*

#### Cảnh báo tĩnh xuyên locale cho hợp đồng UGC (X-10) — nâng lên Must-have (v0.4)

**Quyết định (Cross-Review Mục 3):** đây là bài học thật về rủi ro kinh doanh xuyên biên giới, không phải trở ngại UX cần loại bỏ. Phần rẻ (không cần dịch máy) nâng lên **Must-have**, triển khai ngay ở M1–M2; phần đắt (nút "dịch tham khảo" dùng dịch máy thật) **giữ Could-have**, sau M3 nếu đủ nguồn lực.

Dòng cảnh báo tĩnh này xuất hiện bất cứ khi nào người xem một điều khoản UGC tự do nhập có `LocaleCode` khác với `LocaleCode` của tác giả điều khoản đó — không phân biệt bậc hợp đồng, không cần hạ tầng dịch máy:

> **UGC xuyên locale — cảnh báo đọc trước khi ký**
> Điều khoản này do đối tác viết bằng {author_locale}. Bạn đang đọc bằng {viewer_locale}. Văn bản gốc là bản ràng buộc — hãy chắc bạn hiểu đúng trước khi ký.
> *Bạn có cần hỏi lại đối tác để chắc cả hai hiểu đúng điều khoản này theo cùng một nghĩa?*

Nếu tranh chấp phát sinh từ đúng điều khoản này, hệ thống gắn cờ TRAP-19 (§17.4) và sinh một Post-Mortem PM-Tương tác theo khung 4 nguồn ở §19.2.

### 17.6. Dạy kỹ năng đàm phán — bốn khái niệm, ba lớp

| Khái niệm | (a) Trực giác | (b) Quy tắc ngón tay | (c) Công thức / quy tắc | Cơ chế dạy |
| :--- | :--- | :--- | :--- | :--- |
| **BATNA** (phương án tốt nhất nếu không có thỏa thuận) | Một cánh cửa sau lưng, luôn hiện trên bàn đàm phán, ghi rõ "nếu không ký, bạn còn: …" | "Đừng vào bàn mà không biết mình sẽ làm gì nếu bỏ đi." | `Giá trị BATNA = giá trị phương án thay thế tốt nhất`; chỉ ký khi `giá trị thỏa thuận > BATNA + chi phí giao dịch` | Bàn đàm phán **luôn hiện BATNA của bạn ở góc trái** — ví dụ: mặt bằng thứ hai còn trống với giá thuê 28.000.000 |
| **Vùng thương lượng (ZOPA)** | Hai thanh trượt chồng nhau; phần giao nhau sáng lên là vùng có thể ký | "Nếu hai mức sàn không giao nhau thì không có thỏa thuận nào tốt cho cả hai." | `ZOPA = [giá tối thiểu bên bán, giá tối đa bên mua]`; rỗng thì nên bỏ đi | Sau khi đàm phán xong, hệ thống **hiện lại** ZOPA thực tế và chỉ ra bạn đã ký ở đâu trong vùng đó |
| **Đánh đổi nhiều biến** (multi-issue trade) | Bốn núm xoay cùng lúc: giá, kỳ hạn, thời hạn, phạt — xoay một núm làm núm khác dịch | "Đừng mặc cả một con số. Hãy đổi cái bạn ít cần lấy cái bạn cần nhất." | Quy tắc: xác định thứ tự ưu tiên của mình, đoán thứ tự ưu tiên của họ, đổi theo chênh lệch ưu tiên | Bàn đàm phán có **4 biến điều chỉnh đồng thời**, mỗi lượt được đổi tối đa 2 biến |
| **Neo giá (Anchoring)** | Con số đầu tiên hiện trên bàn để lại một vết mờ trên thanh trượt suốt phiên đàm phán | "Con số đầu tiên định hình cả phiên. Hãy cân nhắc ai nói trước." | Dạy bằng hiện tượng: hệ thống ghi lại mức neo và mức ký, hiện độ lệch sau 5 lần đàm phán | Post-Mortem đàm phán: *"Trong 5 phiên gần nhất, bạn ký trung bình cách mức neo của đối phương 7%. Khi bạn nói trước, bạn ký cách mức neo của mình 11%."* |

**Cơ chế Bàn Đàm phán (Negotiation Table):**
* Tối đa **4 biến** điều chỉnh đồng thời (giữ trong trần tải nhận thức §7.2).
* Mỗi lượt đề nghị có **chi phí thời gian tính bằng ngày game** → dạy KN-28 (chi phí giao dịch) một cách tự nhiên.
* Đối phương là người chơi thật hoặc NPC dùng **cùng một bộ luật** (DEC-013) — người mới không phân biệt được, nên trải nghiệm học tập thống nhất.
* Mọi phiên đàm phán đều kết thúc bằng **Thẻ Tóm tắt Hợp đồng 5 khối** trước khi có nút ký.

---

## 18. DẠY DUE DILIGENCE (THẨM ĐỊNH ĐỐI TÁC)

### 18.1. Vấn đề sư phạm

Khi một người chơi khác mở bảng số liệu và nói *"mô hình của tôi lãi 46 triệu/tháng, góp 400 triệu lấy 30% nhé"*, người học đối diện một tình huống mà Phần A không dạy: **đánh giá một doanh nghiệp từ dữ liệu do người khác lập, với động cơ làm nó trông đẹp.**

Điểm mấu chốt về đạo đức và sư phạm: **bên trình bày không cần gian lận.** Chọn tháng đẹp nhất để trình bày là hợp pháp và phổ biến. Nghĩa vụ kiểm tra thuộc về bên góp tiền. Game phải dạy điều này mà không biến mọi người chơi thành kẻ dối trá — nếu không, hợp tác sẽ sụp đổ và mất luôn giá trị giáo dục của §21.

### 18.2. Checklist thẩm định 7 khối (Thẻ Thẩm định)

| Khối | Tên | Câu hỏi phải trả lời | Chỉ số cần xem | Cờ đỏ |
| :--- | :--- | :--- | :--- | :--- |
| **DD-1** | **Chất lượng doanh thu** | Tháng sau doanh thu này còn không? | Tỷ lệ doanh thu lặp lại; số khách định danh quay lại; tỷ trọng doanh thu từ một hợp đồng/sự kiện một lần | > 20% doanh thu đến từ khoản một lần; khách quay lại < 25% |
| **DD-2** | **Lợi nhuận chuẩn hóa** | Lợi nhuận thật là bao nhiêu khi bỏ hết khoản bất thường? | Khoản một lần; khấu hao đã ghi hay chưa; lương chủ; chi phí bảo trì và hao hụt bình thường | Lợi nhuận chuẩn hóa < 40% lợi nhuận được trình bày |
| **DD-3** | **Chu kỳ tiền mặt (CCC)** | Doanh nghiệp này đang được tài trợ bởi ai? | DIO, DSO, DPO; xu hướng 3 tháng | DPO tăng nhanh bất thường (đang giãn nợ nhà cung cấp để trông như có tiền); DSO tăng liên tục |
| **DD-4** | **Đường băng tiền mặt** | Còn sống được bao lâu nếu không có tiền mới? | Số dư tiền mặt; net burn 3 tháng; nghĩa vụ nợ tới hạn | Runway < 2 tháng (tiền của bạn chỉ để trả nợ cũ, không để tăng trưởng) |
| **DD-5** | **Cơ cấu khách hàng / nhà cung cấp** | Rút chân nào thì bàn đổ? | Tỷ trọng khách lớn nhất; số nhà cung cấp; có hợp đồng độc quyền không | Khách lớn nhất > 30%; chỉ 1 nhà cung cấp |
| **DD-6** | **Nghĩa vụ ngoài bảng** | Còn gì chưa hiện trên báo cáo? | Hợp đồng đã ký (cam kết sản lượng, bảo lãnh, cọc); tài sản đã thế chấp; tranh chấp đang có | Có tài sản đã thế chấp mà không khai; có cam kết take-or-pay |
| **DD-7** | **Uy tín và lịch sử thực hiện** | Người này đã giữ lời bao nhiêu lần? | Credit & Trust Score; số hợp đồng đã hoàn thành / vi phạm; thời gian hoạt động trong shard | Trust Score dưới nhóm 40% thấp nhất; < 30 ngày hoạt động; có vi phạm hợp đồng đã xác nhận |

**Cơ chế gameplay:** Thẻ Thẩm định là một **checklist có thể tick**, không phải một bài kiểm tra. Người chơi tick từng khối khi đã xem; hệ thống không chấm điểm, chỉ hiện ở cuối: *"Bạn đã xem 3/7 khối. Những khối chưa xem: DD-2, DD-4, DD-5, DD-6."* Rồi để họ ký.

### 18.3. Mười thủ thuật làm đẹp số liệu (Window Dressing Library)

Dạy bằng cách **để chúng xảy ra thật** trong dữ liệu NPC và trong dữ liệu của người chơi khác (không cố ý — chỉ vì họ trình bày tháng tốt nhất).

| Mã | Thủ thuật | Số liệu trông thế nào | Dấu hiệu trong sổ | Cách kiểm chứng chéo |
| :--- | :--- | :--- | :--- | :--- |
| **WD-01** | **Chọn tháng đẹp nhất** (cherry-picking) | Lợi nhuận tháng trình bày cao gấp 2–4 lần trung bình | Chỉ cung cấp 1 kỳ, hoặc kỳ không liền nhau | Yêu cầu 6 kỳ liên tiếp từ ledger; xem độ lệch chuẩn |
| **WD-02** | **Chưa ghi khấu hao** | Lợi nhuận cao hơn thực 8–12 triệu/tháng | CapEx lớn nhưng dòng khấu hao bằng 0 hoặc rất nhỏ | Lấy CapEx chia số tháng hữu dụng, tự cộng vào chi phí |
| **WD-03** | **Lương chủ bằng 0** | Lợi nhuận cao hơn thực 15–22 triệu/tháng | Chi phí nhân sự thấp bất thường so với số giờ mở cửa | So số giờ vận hành với số nhân sự có hợp đồng |
| **WD-04** | **Doanh thu một lần tính vào xu hướng** | Doanh thu tháng tăng vọt | Một giao dịch chiếm > 10% doanh thu tháng | Xem phân bố giao dịch; hỏi tính lặp lại |
| **WD-05** | **Trợ giá từ nhà cung cấp hoặc kênh** | Chi phí thấp giả tạo hoặc doanh thu cao giả tạo | Có khoản thu/giảm trừ không định kỳ từ đối tác | Xem hợp đồng: trợ giá có thời hạn không |
| **WD-06** | **Giãn nợ nhà cung cấp để tăng số dư tiền mặt** | Tiền mặt trông dồi dào | DPO tăng vọt trong 1–2 tháng gần nhất | Xem khoản phải trả quá hạn; đối chiếu DPO với kỳ hạn hợp đồng |
| **WD-07** | **Đẩy hàng vào kênh trước kỳ báo cáo** (channel stuffing) | Doanh thu kỳ này cao, kỳ sau sụt | DSO tăng cùng lúc doanh thu tăng | So doanh thu với tiền thực thu; xem tỷ lệ trả lại |
| **WD-08** | **Hoãn chi phí bảo trì và vệ sinh** | Chi phí thấp, lợi nhuận cao | Điểm vệ sinh giảm dần; thiết bị quá hạn bảo trì | Xem lịch bảo trì và chỉ số vệ sinh, không chỉ xem P&L |
| **WD-09** | **Vốn hóa chi phí lẽ ra phải ghi ngay** | Chi phí kỳ thấp, tài sản phồng lên | Tài sản tăng không tương ứng tài sản vật lý có thật | Đếm tài sản thật trong không gian 3D — game cho phép đi xem |
| **WD-10** | **Đếm khách cũ thành khách mới** | CAC trông rất thấp, LTV:CAC trông đẹp | Số khách mới cao hơn tăng trưởng khách định danh | Đối chiếu số khách mới với tăng trưởng tệp khách thực |

> **Thiết kế dạy học:** mỗi thủ thuật xuất hiện **ít nhất một lần** trong dữ liệu NPC ở mốc M4, và **chỉ một lần cùng lúc** cho mỗi thương vụ (không bao giờ chồng 3 thủ thuật vào một hồ sơ — đó là quá tải). Sau khi người chơi ký, Post-Mortem chỉ ra chính xác thủ thuật nào đã có mặt và **nó lộ ra ở dòng nào** nếu đã xem khối DD tương ứng.

### 18.4. Ba mức dữ liệu đối tác — dạy giá trị của xác thực

| Mức | Tên | Nguồn | Độ tin | Chi phí lấy | Dạy điều gì |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **L1** | **Tự khai** (self-reported) | Bên kia tự lập bảng và gửi | Thấp — họ chọn kỳ, chọn khoản mục | Miễn phí | Thông tin miễn phí thường là thông tin có động cơ |
| **L2** | **Xác thực từ ledger** | Hệ thống xuất trực tiếp từ sổ kế toán của shard, bên kia **phải đồng ý cấp quyền** | Cao — số không sửa được, nhưng vẫn do họ chọn khoảng thời gian | Phải có **CC-08** và phải đàm phán quyền thông tin vào hợp đồng | Quyền thông tin là một điều khoản phải **đòi**, không tự có (TRAP-14) |
| **L3** | **Công khai từ shard** | Dữ liệu ai cũng thấy: giá niêm yết, Trust Score, lịch sử hợp đồng, điểm vệ sinh, số nhân sự, mặt bằng | Trung bình — đúng nhưng không đủ sâu | Miễn phí | Luôn có một lớp sự thật kiểm chứng được mà không cần xin phép |

> **Bài học trung tâm:** người chơi M3 trở lên **luôn đối chiếu L1 với L3 trước khi tốn công xin L2**. Ví dụ: bên kia khai doanh thu 240.000.000/tháng, nhưng L3 cho thấy quán có 4 nhân sự và 28 chỗ ngồi ở khu Đại Học — hệ thống không nói gì, nhưng người chơi có năng lực sẽ thấy con số không khớp với công suất.

### 18.5. Bài học khi tin người sai — productive failure có giới hạn tổn thất

Người chơi **phải** được phép tin sai và mất tiền, nếu không thì năng lực NL-8 không thể hình thành. Nhưng tổn thất phải ở mức còn học được, không ở mức bỏ game.

| Cơ chế | Nội dung | Lý do sư phạm |
| :--- | :--- | :--- |
| **Trần tổn thất cho thương vụ đầu tiên** | Thương vụ hợp tác **đầu tiên** của mỗi người chơi bị hệ thống giới hạn giá trị ở mức ≤ 25% tiền mặt khả dụng | Lần đầu tin sai là bài học đắt nhất và hiệu quả nhất; nhưng mất 100% vốn ở lần đầu thì không còn ván để áp dụng bài học |
| **Thẻ Niềm tin** (Trust Ledger cá nhân) | Ghi lại mọi lần bạn tin ai, dựa trên bằng chứng nào, kết quả thế nào | Biến trải nghiệm rời rạc thành một chuỗi có thể nhìn lại — điều kiện của việc học từ kinh nghiệm |
| **Post-Mortem Niềm tin** | Sau mỗi thương vụ thất bại: bạn đã xem bao nhiêu khối DD, thủ thuật nào đã có mặt, nó lộ ở dòng nào | Chuyển từ "tôi bị lừa" sang "tôi đã không xem khối DD-2" — từ nạn nhân sang người học |
| **Không có NPC lừa đảo trắng trợn** | Mọi hồ sơ đẹp quá mức đều do **thủ thuật trình bày hợp pháp**, không do khai sai số | Nếu game dạy "người khác sẽ lừa bạn", người chơi sẽ ngừng hợp tác và mất toàn bộ giá trị giáo dục của §21 |
| **Phục hồi uy tín cho bên bị thiệt** | Người chơi bị đối tác vỡ nợ **không** bị giảm Trust Score | Nếu bị phạt vì tin người, người chơi học cách không hợp tác — sai bài học |

#### Năm microcopy cho cờ đỏ thẩm định

> **DD-1 — Chất lượng doanh thu**
> Trong doanh thu {revenue} đồng của tháng họ trình bày, {one_off_amount} đồng ({one_off_pct}%) đến từ {one_off_source} — một khoản không lặp lại. Doanh thu bạn nên dùng để định giá là {recurring_revenue} đồng.
> *Bạn đang trả tiền cho doanh thu nào?*

> **DD-2 — Lợi nhuận chuẩn hóa**
> Họ trình bày lợi nhuận {reported_profit} đồng/tháng. Báo cáo này chưa ghi khấu hao ({depreciation} đồng/tháng) và chưa có lương cho người đang tự đứng quầy 12 giờ/ngày ({market_salary} đồng/tháng).
> Lợi nhuận chuẩn hóa: **{normalized_profit} đồng/tháng**. Ở mức định giá họ đề nghị, bạn đang trả **{multiple}× lợi nhuận chuẩn hóa** — dải thường thấy của ngành là 3–5×.
> *Bạn muốn đàm phán lại định giá, hay đàm phán lại tỷ lệ cổ phần?*

> **DD-3 — Chu kỳ tiền mặt**
> DPO của họ tăng từ {dpo_old} lên {dpo_new} ngày trong 2 tháng gần nhất, trong khi doanh thu gần như không đổi. Nghĩa là số dư tiền mặt {cash} đồng mà bạn đang thấy phần lớn là **tiền chưa trả nhà cung cấp**, không phải tiền họ kiếm được.
> *Nếu nhà cung cấp đòi đúng hạn tuần sau, két còn lại bao nhiêu?*

> **DD-4 — Đường băng tiền mặt**
> Với net burn {net_burn} đồng/tháng, Runway hiện tại của họ là **{runway} tháng**. Khoản góp {investment} đồng của bạn sẽ kéo Runway lên {runway_after} tháng.
> Trong {runway_after} tháng đó, họ phải trả {debt_due} đồng nợ đến hạn.
> *Tiền của bạn đang mua tăng trưởng, hay đang trả nợ cũ?*

> **DD-7 — Uy tín và lịch sử**
> Đối tác này đã hoạt động {days_active} ngày trong khu phố, hoàn thành {contracts_done} hợp đồng và vi phạm {contracts_breached}. Trust Score {trust_score} — nhóm {trust_percentile} của shard.
> Người chơi có Trust Score ở mức này có tỷ lệ không hoàn thành nghĩa vụ khoảng {historical_default_rate}% theo dữ liệu shard.
> *Mức lãi hoặc tỷ lệ cổ phần nào bù được rủi ro đó?*

### 18.6. Due Diligence Sandbox — cổng năng lực bằng vốn giả trước lần góp vốn thật đầu tiên (v0.4)

**Vấn đề (Cross-Review Mục 4):** cơ chế "cảnh báo tối thiểu bắt buộc xem" trước khi góp vốn lần đầu (US-034, BA quyết định #5) là lớp phòng vệ cần thiết nhưng không đủ về sư phạm — một dòng cảnh báo văn bản tác động rất yếu lên hành vi thật, và còn là một "slide", đúng điều §0.3 cấm ("mọi kiến thức phải được phát hiện qua hành động").

**Đề xuất — mở rộng nhỏ của epic E-19 đã có (không phải epic mới):**

1. **Điều kiện kích hoạt:** trước lần góp vốn **thật** đầu tiên của một tài khoản mới (`Equity_paid > 0` lần đầu, theo DEC-023/US-053), hệ thống bắt buộc một thương vụ due diligence **bằng vốn giả, không ảnh hưởng sổ sách thật** — dựng lại cơ chế CM-03 (Classroom Mode "bắt đầu từ trạng thái cho sẵn") đã có sẵn, chỉ cần 1 hồ sơ NPC dựng trước.
2. **Nội dung bài tập:** hồ sơ NPC cài sẵn **đúng 1** thủ thuật trong Thư viện 10 thủ thuật window-dressing ở §18.3 — chọn thủ thuật điển hình nhất, dễ dựng số liệu nhất (không cần thủ thuật khó nhất; Chuyên gia Kinh tế xác nhận thủ thuật cụ thể). Người chơi xem Thẻ Thẩm định 7 khối (§18.2) như thật, rồi quyết định góp vốn giả hoặc không.
3. **Phản hồi:** dù chọn gì, hệ thống cho xem ngay "Post-Mortem Niềm tin" (§18.5) chỉ đúng thủ thuật đã cài, lộ ở khối DD nào — không chấm điểm, không bắt buộc chọn đúng.
4. **Cổng năng lực:** hoàn thành bài tập (không yêu cầu chọn đúng) là điều kiện mở khóa nút góp vốn thật lần đầu, đúng khuôn "cổng năng lực" đã dùng cho NL-2 trước khi mở hợp đồng nhập khẩu (§22.3).
5. **Lớp thứ hai giữ nguyên:** dòng cảnh báo văn bản của BA (US-034) vẫn hiển thị ngay trước khi ký hợp đồng thật — rẻ, không bỏ, chạy sau sandbox.

**Lý do sư phạm:** cho người chơi trải nghiệm bị lừa (hoặc tự tránh được) với cái giá bằng 0, trước khi trả giá thật — đúng tinh thần "học qua thất bại có kiểm soát" ở mức triệt để nhất, và giảm rủi ro retention (KPI-01): người chơi mất vốn thật lần đầu vì chưa từng thấy window-dressing dễ rời game hơn người đã "diễn tập" một lần bằng tiền giả.

**Việc cần làm ở vai trò khác (để BA viết user story):**
- Thêm AC mới vào US-034 cho sandbox trên — mở rộng epic E-19 đã có, không epic mới.
- Tech Lead xác nhận `CompanyRM`/Cap Table có cờ `IsSandbox` phân biệt giao dịch vốn giả khỏi ledger thật, không rò vào báo cáo thật.
- Chuyên gia Kinh tế chọn 1 trong 10 thủ thuật window-dressing làm bài tập mở đầu.
- **Cần chủ dự án/điều phối xác nhận:** có đủ nguồn lực (thiết kế 1 hồ sơ NPC + UI tái dùng CM-03) để làm trong phạm vi epic E-19 hiện tại, hay cần dời sang mốc sau M3.

---

## 19. POST-MORTEM CHO THẤT BẠI DO NGƯỜI CHƠI KHÁC GÂY RA

### 19.1. Vấn đề sư phạm: quy thuộc (attribution) trong môi trường cạnh tranh

Khi thất bại có một **con người** đứng sau, người học mắc một trong hai lỗi, và cả hai đều chặn việc học:

| Lỗi | Biểu hiện | Hệ quả học tập | Đối phó trong thiết kế |
| :--- | :--- | :--- | :--- |
| **Quy hết cho đối thủ** (victim framing) | "Tôi thua vì nó phá giá, chả liên quan gì đến tôi" | Không rút ra bài học nào; lặp lại cùng cấu trúc chi phí mong manh ở ván sau | Phần 3b **bắt buộc định lượng phần nội sinh** và phần 6 bắt buộc có "điều bạn còn kiểm soát được" |
| **Quy hết cho mình** (toxic ownership) | "Tôi dở quá, tôi bỏ game" | Bỏ game — tổn thất giáo dục hoàn toàn | Phần 3b **bắt buộc định lượng phần ngoại sinh**, và nói rõ khi phần lớn thất bại không do người chơi |

### 19.2. Khung mở rộng — thêm phần 3b vào khung 6 phần

Khung 6 phần của §6.2 giữ nguyên. Loại Post-Mortem thứ tư được thêm vào §6.4:

| Loại | Trigger | Khung dùng | Tần suất tối đa |
| :--- | :--- | :--- | :--- |
| **PM-Tương tác** *(mới ở v0.2)* | Sản lượng, giá vốn, định phí hoặc uy tín của bạn thay đổi ≥ 15% trong 14 ngày game **và** nguyên nhân chính truy được về hành động của một chủ thể khác | 6 phần + **phần 3b bắt buộc** | ≤ 2 lần/tháng game (tính trong trần 3 PM/tháng của §6.4) |

**Phần 3b — Phân rã nguyên nhân (Attribution Breakdown):** bảng 4 nguồn, tổng phải bằng 100% của mức thay đổi:

| Nguồn | Định nghĩa | Nguồn dữ liệu | Có kiểm soát được? |
| :--- | :--- | :--- | :--- |
| **N1 — Hành động của chủ thể khác** | Đối thủ hạ giá, mở quán mới, săn người, thâu tóm mặt bằng, review | Event T-27 (`competitor_action_observed`) + mô hình phân bổ nhu cầu | Không — nhưng **phản ứng** của bạn thì có |
| **N2 — Điều kiện thị trường chung** | Mùa, thời tiết, lịch học thuật, TAM của khu phố | Event T-15 (`exogenous_event`) | Không |
| **N3 — Quyết định của chính bạn** | Giá, xếp ca, chất lượng, định phí, phản ứng với đối thủ | Event T-01 (`decision_made`) | **Có** |
| **N4 — Không giải thích được** | Phần dư của mô hình | Phần dư | — |

> **Luật trình bày:** nếu **N4 > 15%**, Post-Mortem **phải nói ra** rằng mô hình không giải thích được phần đó, thay vì chia nó cho 3 nguồn kia. Thà thừa nhận không biết còn hơn dạy một quy thuộc sai. Và nếu N3 < 10%, báo cáo phải mở đầu bằng một câu rõ ràng: *"Phần lớn chuyện này không do bạn."*

> **Xác nhận đóng X-07 (v0.4, theo Cross-Review Mục 2):** khung 4 nguồn trên **chính là** lời giải cho X-07 (backlog §14.3 — phân rã nguyên nhân thất bại nhiều tác nhân). X-07 đã đóng bằng **mô hình so sánh counterfactual tuần tự** (không phải Shapley value, ở bất kỳ mức đơn giản hóa nào) — lý do: Shapley đòi hoán vị thứ tự loại bỏ tác nhân, người chơi không tự kiểm tra lại được bằng tay, vi phạm nguyên tắc "giải thích được, không chỉ đúng hay sai". Ngưỡng "nguồn ≥60% là nguyên nhân chính" (đề xuất của BA) giữ lại làm **nhánh dự phòng**, chỉ dùng khi dữ liệu không đủ để tách đúng 4 nguồn (ví dụ sự kiện quá nhanh, log thiếu), không phải phương án chính.

**Yêu cầu trình bày (bắt buộc cho Designer 3D/UI, không chỉ cho nội dung):**
- Không hiển thị bảng 4 dòng số % như bảng kế toán đầu tiên. Hiển thị **biểu đồ thác nước (waterfall)** ngang: điểm bắt đầu "Dự kiến nếu không có biến cố" → 4 đoạn (đỏ cho N1/N2 không kiểm soát được, cam cho N3 có kiểm soát, xám cho N4) → điểm kết "Thực tế". Bảng số liệu chi tiết nằm dưới dạng "Xem chi tiết" (đúng trần 3 công thức/báo cáo ở §6.3 nguyên tắc 7).
- Câu đóng bằng ngôn ngữ đơn giản luôn đi **trước** waterfall chart, không đi sau — ví dụ: *"Phần lớn việc mất khách không do bạn ({controllable_pct}%). Nhưng phần lớn khoản lỗ lợi nhuận thì do bạn."* Câu này tách rõ hai câu hỏi khác nhau (ai làm mất khách vs. ai làm mất tiền) mà một con số % duy nhất không truyền tải được.
- Màu sắc gắn cố định với "có kiểm soát được không", không gắn với "tốt/xấu" — tránh người chơi đọc màu đỏ là "lỗi của tôi".

### 19.3. Năm nguyên tắc riêng của PM-Tương tác

| # | Nguyên tắc | Lý do |
| :--- | :--- | :--- |
| 1 | **Chỉ dùng thông tin bạn có thể biết được** — giá niêm yết, khoảng cách, thời điểm, Trust Score; **tuyệt đối không hiện sổ sách của đối thủ** | Nếu Post-Mortem tiết lộ dữ liệu riêng, nó phá vỡ bất đối xứng thông tin (KN-27) — vốn là một bài học trung tâm. Và nó khiến người chơi thấy mình bị theo dõi. |
| 2 | **Ước lượng về đối thủ phải gắn nhãn "ước lượng" và nêu nguồn suy luận** | Dạy người học phân biệt điều mình biết và điều mình đoán |
| 3 | **Nêu tên hành vi, không phán xét con người** | "Quán Gấu hạ giá 15%" — không viết "Quán Gấu chơi xấu". Việc phân vùng đạo đức thuộc §20 và do người chơi tự làm |
| 4 | **Bắt buộc có "điều bạn còn kiểm soát được"** ở phần 6 | Chống cả victim framing và toxic ownership |
| 5 | **Không gợi ý đòn báo thù** | Game không được dạy leo thang. Phản thực chỉ gồm phương án quản trị: giữ khách, hạ định phí, tái định vị, thương lượng |

---

### 19.4. VÍ DỤ HOÀN CHỈNH 3 — Bị đối thủ hạ giá trong bán kính cạnh tranh

*(Vị thế ARC-01; shard "Quận Đại Học 01"; tháng game thứ 4; đối thủ là người chơi thật)*

---

> ## BÁO CÁO GIẢI PHẪU HẬU KIỂM — TƯƠNG TÁC
> ### Sản lượng giảm 23% trong 30 ngày — Tháng 4 (ngày 100 → ngày 130)

> ### Phần 1 — Ảnh chụp quán bạn trước biến cố (ngày 100)
>
> | Chỉ số | Giá trị | Đọc thế nào |
> | :--- | :--- | :--- |
> | Giá bán chủ lực | 45.000 VNĐ/ly | |
> | Biến phí/ly | 17.000 VNĐ | |
> | Lãi góp | 28.000 VNĐ/ly — %CM 62,2% | |
> | Sản lượng | 4.200 ly/tháng | Ổn định 6 tuần |
> | Định phí | 72.000.000 VNĐ/tháng | |
> | Lợi nhuận | +45.600.000 VNĐ/tháng | 4.200 × 28.000 − 72.000.000 |
> | BEP | 2.572 ly/tháng | |
> | **Biên an toàn** | **38,8%** | Rất dày — bạn có chỗ để chịu đòn |
> | Tiền mặt | 180.000.000 VNĐ | |
> | Tỷ lệ khách quay lại | 38% | **Chương trình khách thân thiết: chưa bật** |
> | Số đối thủ trong bán kính 400m | 3 | Áp lực cạnh tranh: 4/10 |
>
> ### Phần 2 — Chuyện gì đã xảy ra và bạn đã làm gì
>
> * **Ngày 108** — "Quán Gấu" (người chơi, hoạt động 94 ngày, Trust Score 71) khai trương cách bạn **320m** và niêm yết sản phẩm tương đương ở **38.000 VNĐ** — thấp hơn bạn **15,6%**.
> * **Ngày 115, 14:20** — bạn hạ giá 10%, từ 45.000 xuống **40.500 VNĐ**. Bạn **không** chạy What-If trước. Ô "Dự đoán của bạn" để trống.
> * **Ngày 115–130** — bạn không bật chương trình khách thân thiết, không điều chỉnh định phí.
>
> ### Phần 3 — Thực tế đã xảy ra
>
> **(a) Bảng lợi nhuận**
>
> | Khoản mục | Trước (tháng 3) | Sau (tháng 4) | Thay đổi |
> | :--- | :--- | :--- | :--- |
> | Giá bán | 45.000 | 40.500 | −10,0% |
> | Lãi góp/ly | 28.000 | **23.500** | **−16,1%** |
> | %CM | 62,2% | 58,0% | −4,2 điểm |
> | Sản lượng | 4.200 ly | **3.234 ly** | **−23,0%** |
> | Tổng lãi góp | 117.600.000 | **76.000.000** | **−35,4%** |
> | Định phí | 72.000.000 | 72.000.000 | 0 |
> | **Lợi nhuận** | **+45.600.000** | **+4.000.000** | **−41.600.000** |
> | BEP | 2.572 ly | **3.064 ly** | +19,1% |
> | **Biên an toàn** | **38,8%** | **5,3%** | **−33,5 điểm** |
>
> Bạn vẫn có lãi. Nhưng biên an toàn 5,3% nghĩa là **doanh thu giảm thêm 5,3% là bạn về hòa vốn**.
>
> **(b) Bảng tiền mặt**
>
> | Khoản mục | Số tiền |
> | :--- | :--- |
> | Tiền mặt ngày 100 | 180.000.000 |
> | Dòng tiền vận hành tháng 4 | +11.500.000 *(lợi nhuận 4.000.000 + khấu hao 9.000.000 − tăng vốn lưu động 1.500.000)* |
> | Tiền mặt ngày 130 | 191.500.000 |
> | Runway | ∞ *(net burn vẫn âm — bạn chưa đốt tiền)* |
>
> **Két của bạn chưa gặp nguy hiểm. Cấu trúc lợi nhuận của bạn thì có.**
>
> ### Phần 3b — Phân rã nguyên nhân: bạn mất 966 ly, vì sao?
>
> | Nguồn | Tác động | Tỷ trọng | Cơ sở tính |
> | :--- | :--- | :--- | :--- |
> | **N1 — Quán Gấu mở cửa và hạ giá** | **−621 ly** | **64,3%** | Mô hình phân bổ nhu cầu: một quán tương đương ở 320m với giá thấp hơn 15,6% hút phần này khỏi bạn |
> | **N2 — Mùa thi giữa kỳ (ngày 104–118)** | **−210 ly** | **21,7%** | Lưu lượng khu Đại Học giảm 8% toàn khu trong 15 ngày; áp dụng cho mọi quán |
> | **N3 — Quyết định của bạn** | **−93 ly** | **9,6%** | Ngày 112–118 bạn thiếu 2 ca giờ cao điểm → 47 đơn bị hủy và hàng chờ dài, mất thêm 46 lượt khách |
> | **N4 — Không giải thích được** | **−42 ly** | **4,3%** | Phần dư của mô hình |
> | **Tổng** | **−966 ly** | 100% | |
>
> **Phần lớn việc mất khách không do bạn (86%).** Nhưng **toàn bộ việc mất 41.600.000 lợi nhuận thì phần lớn là do bạn** — vì:
>
> | Nguồn của khoản lỗ lợi nhuận | Số tiền | Tỷ trọng |
> | :--- | :--- | :--- |
> | Mất sản lượng (966 ly × 28.000 lãi góp cũ) | −27.048.000 | 65,0% |
> | **Hạ giá 10% trên toàn bộ sản lượng còn lại** (3.234 ly × 4.500) | **−14.553.000** | **35,0%** |
>
> Bạn hạ giá để giữ khách. Nhưng mức giảm giá áp lên **cả những khách vẫn sẽ đến với bạn dù không giảm giá** — và đó là một phần ba khoản lỗ.
>
> ### Phần 4 — Điểm quyết định gốc
>
> **Chuỗi nhân quả:**
>
> `Ngày 108: Quán Gấu mở, giá thấp hơn 15,6%` → `Nhu cầu chia lại, bạn mất ~621 ly` → `Ngày 115, 14:20: bạn hạ giá 10% để phản ứng` → `Lãi góp/ly giảm 16,1%, BEP tăng 19,1%` → `Biên an toàn từ 38,8% xuống 5,3%` → `Lợi nhuận từ 45,6 triệu xuống 4,0 triệu`
>
> | Ngoài tầm bạn | Trong tầm bạn |
> | :--- | :--- |
> | Quán Gấu quyết định mở ở đó và chọn giá đó (N1, 64,3% số khách mất) | **Ngày 115: chọn hạ giá thay vì giữ giá** — 35% khoản lỗ lợi nhuận |
> | Mùa thi (N2, 21,7%) | **Chưa từng bật chương trình khách thân thiết** suốt 100 ngày, dù tỷ lệ quay lại chỉ 38% |
> | | **Ngày 112–118: thiếu ca giờ cao điểm** (N3, 9,6% số khách mất) |
> | | **Không chạy What-If trước khi hạ giá** — bạn có đủ dữ liệu để thấy trước |
>
> **Điểm quyết định gốc: ngày 115, 14:20.**
>
> **Một con số đáng để bạn nhìn lâu:** giá niêm yết của Quán Gấu là 38.000. Giá nguyên liệu công khai trên chợ nguyên liệu của shard cho thấy biến phí của một sản phẩm tương đương vào khoảng **15.500–16.500 đồng** *(ước lượng, suy ra từ giá chợ công khai — không phải sổ sách của họ)*. Nghĩa là lãi góp của họ ở mức giá 38.000 vẫn khoảng **+21.500 đến +22.500 đồng/ly, tức dương**.
>
> **Đây không phải bán phá giá.** Họ không lỗ trên mỗi đơn. Họ chỉ có **cấu trúc chi phí tốt hơn bạn ở phía biến phí**. Cuộc đua giảm giá với một đối thủ có lãi góp cao hơn là cuộc đua bạn thua chậm — vì mỗi đồng giảm giá lấy đi phần trăm lợi nhuận của bạn nhiều hơn của họ.
>
> ### Phần 5 — Nếu bạn làm khác (tất cả đều khả thi tại ngày 115)
>
> | Nhánh | Hành động | Giá | Lãi góp/ly | Sản lượng ước tính | Lợi nhuận tháng 4 | Biên an toàn |
> | :--- | :--- | :--- | :--- | :--- | :--- | :--- |
> | **Thực tế** | Hạ giá 10% | 40.500 | 23.500 | 3.234 | **+4.000.000** | 5,3% |
> | **Phản thực 1 — Không làm gì** | Giữ giá 45.000 | 45.000 | 28.000 | 3.000 *(mất thêm 234 ly do chênh giá lớn hơn)* | **+12.000.000** | 14,3% |
> | **Phản thực 2 — Giữ giá + bật khách thân thiết** | Giữ giá, chi 12.000.000 cho loyalty | 45.000 | 28.000 | 3.480 *(tỷ lệ quay lại 38% → 61%)* | **+13.440.000** | 26,2% |
> | **Phản thực 3 — Giữ giá + hạ định phí** | Giữ giá, cắt 2 ca giờ vắng và giảm giờ mở sáng → định phí 63.000.000 | 45.000 | 28.000 | 3.000 | **+21.000.000** | 25,0% |
> | **Phản thực 4 — Đua tới cùng** | Hạ 20%, xuống dưới giá Quán Gấu | 36.000 | 19.000 | 4.400 | **+11.600.000** | 13,6% |
>
> **Ba điều đáng đọc kỹ:**
>
> 1. **Không làm gì cũng tốt hơn việc bạn đã làm** (+12,0 triệu so với +4,0 triệu). Khi đối thủ hạ giá, phản ứng đầu tiên theo bản năng — giảm giá theo — thường là phản ứng đắt nhất, vì nó áp lên cả những khách sẽ không bỏ bạn.
> 2. **Phản thực 3 cho lợi nhuận cao nhất** (+21,0 triệu), và nó không cần bạn tranh giành một khách nào. Hạ định phí 9.000.000 đồng/tháng giữ lại được nhiều hơn so với giành lại 234 ly.
> 3. **Phản thực 2 cho biên an toàn cao nhất** (26,2%) và là phương án duy nhất **tốt lên theo thời gian**: khách thân thiết vẫn ở lại tháng 5, trong khi mức giảm giá thì phải duy trì mãi hoặc chịu mất khách lần nữa khi tăng giá lại.
>
> ### Phần 6 — Điều bạn còn kiểm soát được
>
> * **Việc cần làm trong 7 ngày tới:** bật chương trình khách thân thiết (ngân sách ≤ 12.000.000) **và** đưa giá về 45.000 theo hai bước trong 3 tuần. Tỷ lệ quay lại 38% là con số bạn kiểm soát được; giá của Quán Gấu thì không.
> * **Bạn không kiểm soát:** việc Quán Gấu tồn tại, giá họ đặt, hay mùa thi. 86% số khách bạn mất đến từ hai thứ đó.
> * **Khái niệm vừa mở khóa:** *Biên an toàn (Margin of Safety)* dưới áp lực cạnh tranh, và *Lãi góp tương đối giữa hai đối thủ*.
> * **Nhớ lấy một câu:** **"Chỉ đua giảm giá khi lãi góp của bạn cao hơn của họ."**
> * *Mô hình này giả định: (1) biến phí của Quán Gấu ước lượng từ giá chợ nguyên liệu công khai, có thể sai ±10%; (2) tỷ lệ quay lại sau khi bật loyalty lấy từ dữ liệu trung bình của shard, chưa phải của quán bạn.*

---

### 19.5. VÍ DỤ HOÀN CHỈNH 4 — Một thương vụ góp vốn thua lỗ

*(Vị thế ARC-02 Nhà đầu tư; cùng shard; góp vốn ngày 95, báo cáo ở ngày 180)*

---

> ## BÁO CÁO GIẢI PHẪU HẬU KIỂM — THƯƠNG VỤ
> ### Khoản góp vốn vào "Trà Chanh Mộc" — ngày 95 → ngày 180

> ### Phần 1 — Ảnh chụp thương vụ tại thời điểm bạn ký (ngày 95)
>
> | Mục | Nội dung |
> | :--- | :--- |
> | Số tiền bạn góp | 400.000.000 VNĐ |
> | Cổ phần nhận | 30% |
> | Định giá sau tiền (post-money) | 400.000.000 / 0,30 = **1.333.333.333 VNĐ** |
> | Định giá trước tiền (pre-money) | 933.333.333 VNĐ |
> | **Dữ liệu bạn đã xem** | **Một bảng tự khai (mức L1), một kỳ duy nhất: tháng gần nhất** |
> | Lợi nhuận được trình bày | 46.000.000 VNĐ/tháng |
> | Bội số bạn tưởng mình trả | 1.333.333.333 / (46.000.000 × 12) = **2,4× lợi nhuận năm** — nghe rất rẻ |
> | Khối thẩm định đã xem | **DD-7 (Trust Score 78)**. Chưa xem: DD-1, DD-2, DD-3, DD-4, DD-5, DD-6 |
> | Điều khoản bảo vệ trong hợp đồng | **Không có.** Không quyền thông tin, không chống pha loãng, không giải ngân theo mốc, không ưu tiên thanh lý |
> | Tiền mặt của bạn sau khi góp | 260.000.000 VNĐ |
>
> ### Phần 2 — Bạn đã dự đoán gì
>
> * **Ngày 95, 20:10** — bạn ký hợp đồng góp vốn bậc 6. Thời gian đọc Thẻ Tóm tắt Hợp đồng: **19 giây**. Thứ tự mở khối: K1 → (ký). Khối K3, K4, K5 **chưa mở**.
> * **Dự đoán của bạn:** cổ tức khoảng 13.000.000 VNĐ/tháng; thu hồi vốn trong 30 tháng.
> * **Thực tế:** cổ tức trung bình **1.800.000 VNĐ/tháng**; giá trị phần vốn còn **210.000.000 VNĐ**. Độ lệch dự đoán cổ tức: **−86%**.
>
> ### Phần 3 — Thực tế đã xảy ra
>
> **(a) Lợi nhuận được trình bày so với lợi nhuận chuẩn hóa**
>
> | Khoản mục | Số tiền | Giải thích | Thủ thuật |
> | :--- | :--- | :--- | :--- |
> | Lợi nhuận tháng được trình bày | **46.000.000** | Tháng tốt nhất trong 5 tháng hoạt động | WD-01 |
> | − Trợ giá một lần từ nhà cung cấp | −8.000.000 | Hỗ trợ khai trương, chỉ có 2 tháng | WD-05 |
> | − Khấu hao chưa ghi | −9.000.000 | CapEx 540.000.000, chưa phân bổ dòng nào | WD-02 |
> | − Lãi góp từ một hợp đồng tiệc một lần | −13.750.000 | Doanh thu 25.000.000 một lần, %CM 55% | WD-04 |
> | − Bảo trì và hao hụt bình thường chưa phát sinh | −4.000.000 | Thiết bị mới, chưa tới kỳ | WD-08 |
> | **= Lợi nhuận chuẩn hóa** | **+11.250.000** | **24% của con số bạn đã dùng để định giá** | |
>
> **Bội số thực bạn đã trả:**
> ```
> 1.333.333.333 / (11.250.000 × 12) = 1.333.333.333 / 135.000.000 = 9,9× lợi nhuận chuẩn hóa
> ```
> Dải bội số thường thấy của F&B nhỏ lẻ: **3–5×**. Ở mức 4×, định giá sau tiền hợp lý là 540.000.000 — và 30% cổ phần đáng khoảng **162.000.000 VNĐ**.
>
> **Bạn đã trả 400.000.000 cho thứ đáng khoảng 162.000.000. Chênh lệch: 238.000.000 VNĐ.**
>
> **(b) Dòng tiền thực nhận và giá trị phần vốn**
>
> | Mốc | Sự kiện | Tác động lên bạn |
> | :--- | :--- | :--- |
> | Ngày 95 | Góp vốn | −400.000.000 |
> | Ngày 110 | Trợ giá nhà cung cấp hết hạn | Lợi nhuận quán về 12.000.000/tháng |
> | Ngày 128 | Hai quán mới mở trong bán kính 400m | Lợi nhuận quán về 6.000.000/tháng |
> | Ngày 125, 155 | Cổ tức nhận được | +1.800.000 × 2 kỳ = +3.600.000 |
> | **Ngày 150** | **Vòng gọi vốn mới**: pre-money 700.000.000, người chơi D góp 300.000.000 → post-money 1.000.000.000, D nhận 30% | **Cổ phần của bạn: 30% → 21%** |
> | Ngày 180 | Giá trị phần vốn của bạn | 21% × 1.000.000.000 = **210.000.000** |
>
> ```
> Tổng giá trị hiện tại   = 210.000.000 (phần vốn) + 3.600.000 (cổ tức đã nhận) = 213.600.000
> So với số tiền đã góp   = 400.000.000
> Lỗ chưa thực hiện       = −186.400.000  (−46,6% sau 85 ngày game)
> Lợi suất cổ tức thực    = 1.800.000 / 400.000.000 = 0,45%/tháng = 5,4%/năm
> Lãi suất tham chiếu     = 7,2%/năm  →  Lợi nhuận kinh tế của khoản đầu tư này ÂM ngay từ dòng cổ tức
> ```
>
> ### Phần 3b — Phân rã nguyên nhân khoản lỗ 186.400.000
>
> | Nguồn | Tác động | Tỷ trọng | Cơ sở |
> | :--- | :--- | :--- | :--- |
> | **N3a — Bạn định giá trên lợi nhuận chưa chuẩn hóa** | −108.000.000 | **57,9%** | Chênh lệch giữa giá trả (400tr) và giá trị hợp lý tại ngày 95 (162tr), phần đã hiện thực hóa |
> | **N3b — Bạn không đàm phán điều khoản chống pha loãng** | −45.000.000 | **24,1%** | Nếu giữ 30% ở vòng sau: 300.000.000 thay vì 210.000.000 → chênh 90.000.000, tính 50% vào phần nội sinh vì down round có nguyên nhân kép |
> | **N1/N2 — Cạnh tranh mới và trợ giá hết hạn** | −33.400.000 | **17,9%** | Hai quán mới (N1) và kết thúc hỗ trợ khai trương theo hợp đồng (N2) |
> | **N4 — Không giải thích được** | 0 | 0% | |
> | **Tổng** | **−186.400.000** | 100% | |
>
> **82% khoản lỗ này đến từ hai việc bạn đã có thể làm khác tại ngày 95**, và cả hai đều không cần biết trước tương lai.
>
> ### Phần 4 — Điểm quyết định gốc
>
> **Chuỗi nhân quả:**
>
> `Ngày 95, 20:10: xem 1 bảng tự khai 1 kỳ (mức L1), đọc hợp đồng 19 giây` → `Dùng lợi nhuận 46.000.000 chưa chuẩn hóa làm cơ sở định giá` → `Trả 9,9× lợi nhuận thật thay vì 3–5×` → `Không có quyền thông tin (TRAP-14) nên không phát hiện lợi nhuận tụt từ ngày 110` → `Không có chống pha loãng (TRAP-15) nên vòng sau cắt 30% xuống 21%` → `Giá trị phần vốn 210.000.000`
>
> **Một điểm quan trọng về đạo đức, cần nói rõ:**
>
> > Chủ quán Trà Chanh Mộc **không khai sai một con số nào**. Mọi số trong bảng họ gửi đều khớp với ledger của shard. Họ chỉ **chọn kỳ đẹp nhất để trình bày** và **không tự nguyện chuẩn hóa lợi nhuận hộ bạn** — cả hai đều hợp pháp và phổ biến. Trust Score 78 của họ không giảm, vì họ không vi phạm hợp đồng nào.
> >
> > Nghĩa vụ chuẩn hóa số liệu và nghĩa vụ đòi điều khoản bảo vệ **thuộc về bên góp tiền**. Đó là nội dung của khối DD-2 mà bạn chưa mở.
>
> | Ngoài tầm bạn | Trong tầm bạn tại ngày 95 |
> | :--- | :--- |
> | Hai quán mới mở ngày 128 | **Yêu cầu 6 kỳ liên tiếp thay vì 1 kỳ** (khối DD-1) |
> | Nhu cầu khu phố biến động | **Chuẩn hóa lợi nhuận trước khi định giá** (khối DD-2) |
> | | **Xem Runway và nợ đến hạn của họ** (khối DD-4) |
> | | **Đàm phán quyền thông tin và chống pha loãng** (TRAP-14, TRAP-15) |
> | | **Chia giải ngân theo mốc** (TRAP-16) |
>
> ### Phần 5 — Nếu bạn làm khác (mọi nhánh đều khả thi tại ngày 95)
>
> | Nhánh | Hành động tại ngày 95 | Vốn đã bỏ | Cổ phần ngày 180 | Giá trị ngày 180 | Kết quả so với góp 400tr |
> | :--- | :--- | :--- | :--- | :--- | :--- |
> | **Thực tế** | Góp 400tr, 30%, không điều khoản bảo vệ | 400.000.000 | 21% | 213.600.000 | **−186.400.000** |
> | **PT1 — Yêu cầu 6 kỳ + chuẩn hóa, rồi đàm phán lại giá** | Thấy lợi nhuận chuẩn hóa 11,25tr → đề nghị 30% ở post-money 540tr | **162.000.000** | 21% | 213.600.000 × (162/400) ≈ 86.500.000 | **−75.500.000** — mất ít hơn 110.900.000 |
> | **PT2 — Giữ 400tr nhưng đòi quyền thông tin + chống pha loãng** | Hai điều khoản, không đổi giá | 400.000.000 | **30%** | 303.600.000 | **−96.400.000** — tốt hơn 90.000.000, và bạn biết tin xấu từ ngày 110 để hành động |
> | **PT3 — Giải ngân 2 đợt theo mốc** | 150tr ngay; 250tr khi lợi nhuận chuẩn hóa ≥ 20tr/tháng trong 2 kỳ liền. Mốc không đạt → không giải ngân đợt 2 | **150.000.000** | 11,25% | 112.500.000 + 1.350.000 | **−36.150.000** — **bảo toàn 250.000.000** |
> | **PT4 — Không đầu tư** | Gửi tiền ở lãi suất tham chiếu 7,2%/năm | 0 | — | 400tr + ~6.800.000 | **+6.800.000** |
> | **PT1 + PT2 + PT3 cùng lúc** | Cả ba việc trên | 150.000.000 | 11,25% giữ nguyên nhờ chống pha loãng | ~115.000.000 | **−35.000.000** |
>
> **Ba điều đáng đọc kỹ:**
>
> 1. **PT3 là nhánh mạnh nhất và rẻ nhất để thực hiện.** Một điều khoản — giải ngân theo mốc — bảo toàn 250.000.000 đồng, tức 62,5% số vốn, mà không cần bạn dự đoán đúng bất cứ điều gì về tương lai. Nó chỉ cần bạn không đưa hết tiền một lúc.
> 2. **PT2 cho bạn thứ quý hơn tiền: thời gian.** Với quyền thông tin, bạn biết lợi nhuận tụt từ ngày 110 — 40 ngày trước vòng pha loãng. Trong 40 ngày đó bạn có thể đàm phán, góp thêm theo tỷ lệ, hoặc tìm cách thoái vốn.
> 3. **Ngay cả PT4 — không làm gì cả — vẫn tốt hơn thương vụ này 193.200.000 đồng.** Chi phí cơ hội không phải một khái niệm trang trí.
>
> ### Phần 6 — Điều bạn còn kiểm soát được
>
> * **Việc cần làm trong 7 ngày tới:** đàm phán bổ sung **quyền thông tin** vào hợp đồng hiện tại (đổi lấy việc bạn cam kết góp theo tỷ lệ ở vòng sau). Bạn không lấy lại được 186 triệu, nhưng bạn có thể thôi mù về khoản vốn còn lại 210 triệu.
> * **Trước thương vụ tiếp theo:** mở đủ 7 khối Thẻ Thẩm định. Lần này bạn mở 1/7.
> * **Khái niệm vừa mở khóa:** *Lợi nhuận chuẩn hóa (KN-22)*, *Pha loãng (KN-19)*, *Chất lượng doanh thu (KN-21)*, *Bất đối xứng thông tin (KN-27)*.
> * **Nhớ lấy một câu:** **"Đừng nhân 12 trước khi bạn đã chải sạch dòng lợi nhuận."**
> * *Mô hình này giả định: (1) bội số ngành 3–5× lấy từ dữ liệu shard, chưa hiệu chỉnh cho thương hiệu riêng; (2) các nhánh phản thực giả định bên kia vẫn chấp nhận ký — PT1 có khoảng 60% khả năng bị từ chối theo dữ liệu đàm phán của shard.*

---

## 20. ĐẠO ĐỨC KINH DOANH VÀ HỆ QUẢ

### 20.1. Ba vùng hành vi

Mục tiêu giáo dục không phải dạy người chơi "làm người tốt", mà dạy họ **phân biệt được ba vùng và biết giá của mỗi vùng**. Người chơi tự chọn; game chịu trách nhiệm làm cho hệ quả trở nên thật và đo được.

| Vùng | Định nghĩa | Ví dụ từ danh mục của brief | Hệ quả trong game | Dạy điều gì |
| :--- | :--- | :--- | :--- | :--- |
| **V1 — Cạnh tranh lành mạnh** (tạo giá trị) | Bạn thắng bằng cách làm khách hàng được lợi hơn | Hạ giá nhờ hạ được giá vốn; món mới độc quyền; phục vụ nhanh hơn; liên minh thu mua để giảm COGS 18%; nhượng quyền kèm SOP | Lợi nhuận bền; Trust Score tăng; đối thủ phải cải thiện theo | Cạnh tranh làm cả thị trường tốt lên; đây là vùng duy nhất thắng bền |
| **V2 — Gay gắt nhưng hợp pháp** (giành giá trị) | Bạn thắng bằng cách lấy phần của người khác, không tạo thêm gì, nhưng mọi hành động đều trong hợp đồng và luật của shard | Mở quán ngay cạnh đối thủ; thâu tóm mặt bằng khi hợp đồng họ sắp hết hạn; săn bếp trưởng bằng lương cao hơn 35%; đấu giá suất hiển thị; mua gom nguồn cung khan hiếm; trình bày tháng đẹp nhất cho nhà đầu tư | **Chi phí thật, hiện trong P&L của bạn**: tiền thuê cao hơn, lương cao hơn, ngân sách đấu giá, vốn bị giam trong hàng gom. Trust Score **không giảm** | **Đây là vùng khó nhất và quan trọng nhất về giáo dục:** hợp pháp không có nghĩa là có lãi. Phần lớn đòn V2 **tự thua về mặt kinh tế** nếu tính đúng chi phí |
| **V3 — Phá hoại** (phá hủy giá trị) | Bạn làm giảm giá trị của người khác nhiều hơn phần bạn nhận được, hoặc bằng cách nói sai sự thật | Review bẩn bằng tài khoản ảo; tố cáo vi phạm sai sự thật; thông đồng giá cả khu; khai sai số liệu trong hợp đồng; lập tài khoản phụ để tự thổi giá | **Chi phí + rủi ro bất đối xứng**: bị điều tra, bị phạt nặng, Trust Score sụp, bị khóa khỏi các loại hợp đồng bậc 4–6. Bên bị hại tuân thủ tốt thì **phản đòn thắng** | Hành vi phá hoại có lợi kỳ vọng âm khi đối phương có hồ sơ tuân thủ. Và quan trọng hơn: nó phá hủy chính thị trường bạn cần |

### 20.2. Khung bốn câu hỏi — công cụ người chơi tự phân vùng

Hiện trong **Nhật ký Cạnh tranh**, dùng cho cả hành động của mình và của người khác. Người chơi tự trả lời, hệ thống không chấm:

| # | Câu hỏi | Nếu "không" thì sao |
| :--- | :--- | :--- |
| 1 | **Khách hàng có được lợi gì từ việc này?** | Không ở V1 |
| 2 | **Nếu người khác biết tôi làm việc này, tôi có giải thích được không?** | Có thể ở V3 |
| 3 | **Việc này có đúng với những gì tôi đã ký và đã nói?** | Ở V3 |
| 4 | **Chi phí của việc này có hiện trong P&L của tôi không?** | Đang có chi phí ẩn hoặc đang đẩy chi phí sang người khác — kiểm tra lại |

> Câu 4 là câu quan trọng nhất và mang tính kinh tế, không mang tính đạo đức. Nó thực thi nguyên tắc RISK-M07 của brief: **mọi đòn tấn công phải có chi phí thật cho bên tấn công và đều hiện trong P&L của họ.** Nếu một hành vi không có chi phí, nó không phải cạnh tranh — nó là griefing, và thiết kế phải sửa, không phải người chơi.

### 20.3. Thông đồng giá dạy điều gì, và vì sao KHÔNG cấm cứng

Brief đã chốt ở RISK-M04: **cho phép thông đồng nhưng có hệ quả thật.** Đây là quyết định đúng về mặt giáo dục, và dưới đây là lý do cùng nội dung bài học.

**Vì sao không cấm:** nếu game chặn, người chơi học được *"hệ thống không cho"* — một bài học về luật chơi, không về kinh tế. Nếu game cho phép và để hệ quả diễn ra, người chơi học được **cấu trúc của bài toán**, và đó là kiến thức mang được ra ngoài.

**Bốn bài học từ cơ chế thông đồng:**

| # | Bài học | Cơ chế dạy nó | Số liệu người chơi thấy |
| :--- | :--- | :--- | :--- |
| 1 | **Thông đồng có lợi ngắn hạn, thật và lớn** | 4 quán cùng nâng giá 12% trong khu, sản lượng chỉ giảm 4% do không còn lựa chọn rẻ hơn | Lợi nhuận của cả 4 tăng: ví dụ từ 20.000.000 lên 41.000.000/tháng/quán |
| 2 | **Nó bất ổn từ bên trong** (cấu trúc tù nhân) | Người phá vỡ thỏa thuận đầu tiên được lợi nhiều nhất: hạ giá 5% trong khi 3 người kia giữ giá cao → hút khách ồ ạt | Bảng 2×2 hiện lợi nhuận của bạn theo 4 tình huống: cả hai giữ / bạn phá / họ phá / cả hai phá |
| 3 | **Nó chuyển chi phí sang khách hàng, và khách hàng phản ứng** | Chỉ số hài lòng khu phố giảm; một phần nhu cầu **dịch chuyển sang khu khác**; khoảng trống giá thu hút người chơi mới vào mở quán | TAM khu phố giảm 7% sau 2 tháng; 2 quán mới mở trong tháng 3 |
| 4 | **Rủi ro bị điều tra là bất đối xứng** | Cơ quan quản lý trong game điều tra khi giá cả khu biến động đồng pha bất thường; phạt theo doanh thu, không theo lợi nhuận | Phạt ví dụ 15% doanh thu 3 tháng; Trust Score sụp; bị khóa hợp đồng bậc 4–6 trong 60 ngày game |

**Microcopy khi người chơi nhận được đề nghị thông đồng:**

> **Đề nghị phối hợp giá từ {player_name}**
> Họ đề nghị cả 4 quán trong khu cùng nâng giá {price_increase}%. Với độ co giãn hiện tại, sản lượng của bạn ước giảm {volume_drop}% và lợi nhuận tăng từ {current_profit} lên **{collusion_profit}** đồng/tháng.
> Ba điều hệ thống ghi nhận lại để bạn tự xem xét: (1) nếu một trong 4 người phá vỡ thỏa thuận trước, người đó được lợi nhiều hơn cả bốn người cùng giữ; (2) giá cả khu biến động đồng pha là tín hiệu mà cơ quan quản lý theo dõi; (3) khoảng trống giá bạn tạo ra sẽ thu hút người mở quán mới.
> *Bạn định dựa vào điều gì để tin rằng 3 người kia sẽ giữ lời?*

### 20.4. Review bẩn và phản đòn bằng tuân thủ

Đây là nơi vị thế ARC-06 (KOL) và kênh CH-04 giao nhau với rủi ro giáo dục lớn nhất của chế độ online.

| Thành phần | Thiết kế | Lý do giáo dục |
| :--- | :--- | :--- |
| **Review bẩn luôn có chi phí** | Thuê tài khoản seeding tốn tiền, hiện trong P&L của bên tấn công; tài khoản mới có trọng số rất thấp (RISK-M03) | RISK-M07: không có đòn miễn phí |
| **Tuân thủ là quyền chọn mua trước** | Hồ sơ chứng từ đầy đủ, bảo trì kho lạnh định kỳ, điểm vệ sinh ≥ 95% — tốn chi phí hằng tháng, không có lợi ích thấy ngay | Dạy KN-30: chi phí tuân thủ là phí bảo hiểm, giá trị của nó chỉ hiện ra khi bị tấn công |
| **Phản đòn có điều kiện định lượng** | Khi bị tố cáo sai hoặc bị review bẩn: nếu điểm vệ sinh ≥ 95% và chứng từ đầy đủ → thanh tra cấp chứng nhận, xoá review ảo, bên tố cáo sai bị phạt. Nếu điểm dưới ngưỡng → cuộc kiểm tra thành thiệt hại thật | **Phòng vệ phải là kết quả của quản trị trước đó, không phải một nút bấm khi bị tấn công.** Đây là bài học trung tâm |
| **Uy tín không chạm vào lãi góp** | Review và Trust Score chỉ tác động tới **lượng khách và CAC**, **không bao giờ** tới %CM | Chống bài học sai đã nêu ở §10.3 #21: nếu uy tín có thể bù CM âm, cả Phần A sụp đổ |
| **KOL chịu hệ quả của việc quảng bá quán tệ** | Uy tín KOL giảm theo đánh giá thực của khách mà họ đưa tới (LO-51) | Chống việc vị thế ARC-06 trở thành máy in tiền không rủi ro |

**Microcopy — phản đòn tuân thủ thành công:**

> **Thanh tra Liên ngành: Cơ sở Đạt Chuẩn Vàng**
> Có đơn tố cáo quán bạn vi phạm an toàn thực phẩm vào {date}. Đoàn kiểm tra đã đối chiếu {invoice_count} hóa đơn nguyên liệu, {maintenance_count} lần bảo trì kho lạnh và điểm vệ sinh {hygiene_score}% của bạn trong 90 ngày qua.
> Kết quả: {fake_reviews_removed} đánh giá ảo bị xóa, uy tín quán tăng {reputation_gain} điểm, bên gửi đơn sai bị phạt {penalty_amount} đồng.
> Chi phí tuân thủ bạn đã trả trong 90 ngày: **{compliance_cost} đồng**. Thiệt hại bạn vừa tránh được: **{avoided_loss} đồng** (ước tính từ 7 ngày đình chỉ vận hành).

### 20.5. Uy tín là tài sản — bảng quy đổi Trust Score

Để Trust Score không chỉ là một con số trang trí, nó phải **đổi được thành tiền theo một bảng mà người chơi đọc được**. Đây là cách duy nhất dạy KN-29 bằng số.

| Trust Score | Lãi vay được cấp | DPO nhà cung cấp cấp cho bạn | Bội số định giá khi gọi vốn | Loại hợp đồng được ký |
| :--- | :--- | :--- | :--- | :--- |
| 0–39 | 2,2%/tháng hoặc bị từ chối | 0 ngày (tiền tươi) | 2,0–2,5× | Chỉ bậc 1–2 |
| 40–59 | 1,8%/tháng | 7 ngày | 2,5–3,0× | Bậc 1–3 |
| 60–74 | 1,4%/tháng | 15 ngày | 3,0–4,0× | Bậc 1–4 |
| 75–89 | 1,1%/tháng | 25 ngày | 4,0–5,0× | Bậc 1–6 |
| 90–100 | 0,9%/tháng | 30 ngày + ưu tiên nguồn khan | 5,0–6,0× | Tất cả + được mời vào thương vụ của người khác |

**Microcopy quy đổi:**

> **Credit & Trust Score: {trust_score}**
> Uy tín của bạn đang đổi được: lãi vay {interest_rate}%/tháng (nhóm cao nhất được {best_rate}%), công nợ nhà cung cấp {dpo} ngày, và bội số định giá {valuation_multiple}× nếu bạn gọi vốn.
> Nâng 15 điểm nữa sẽ tiết kiệm cho bạn khoảng **{interest_savings} đồng lãi vay/tháng** và thêm **{dpo_gain} ngày công nợ** — tương đương {wc_freed} đồng vốn lưu động được giải phóng.
> Uy tín không làm tăng lãi góp của bạn. Nó làm giảm giá của tiền và của thời gian.

---

## 21. HỌC TẬP XÃ HỘI (SOCIAL LEARNING)

### 21.1. Vì sao đây là đòn bẩy giáo dục lớn nhất mà chế độ online mang lại

Chế độ online mang tới nhiều rủi ro giáo dục (§22) nhưng cũng mang tới **một thứ mà chơi đơn không bao giờ có được: 24–60 ví dụ sống về cùng một bài toán.** Trong một shard, cùng một lúc có người thành công nhờ định phí thấp, người thất bại vì DPO, người đang thắng cuộc chiến giá. Đó là một **thư viện case study tự sinh**, miễn phí và luôn mới.

Ba cơ chế khai thác, theo thứ tự chi phí thực hiện tăng dần: quan sát (§21.5) → bảng xếp hạng (§21.4) → cố vấn và nhượng quyền (§21.2, §21.3).

### 21.2. Hệ thống cố vấn (Mentorship)

| Thành phần | Thiết kế | Lý do |
| :--- | :--- | :--- |
| **Điều kiện làm cố vấn** | Có ≥ 4/6 chứng chỉ cốt lõi, Trust Score ≥ 70, đã hoàn tất 1 chu kỳ 6 tháng | Chống việc người may mắn dạy người mới (xem §21.7) |
| **Cách ghép cặp** | Người mới chọn từ danh sách cố vấn (xem chuyên môn: vị thế, điểm mạnh theo rubric, số học viên đã kèm, kết quả của họ) | Người học chủ động chọn → tăng cam kết |
| **Cố vấn được quyền gì** | Xem **chỉ số** (không phải toàn bộ ledger) của học viên khi được cấp quyền; gửi ghi chú đính vào một quyết định cụ thể; chia sẻ bản chụp What-If của mình | Tập nghề nhận thức: học viên thấy cố vấn **suy nghĩ**, không chỉ thấy kết luận |
| **Cố vấn KHÔNG được quyền gì** | Không thao tác thay học viên; không chuyển tiền trực tiếp cho học viên (chống RISK-M03 và chống việc mua chiến thắng) | Nếu cố vấn làm thay, học viên không học |
| **Phần thưởng cho cố vấn** | Trust Score; danh hiệu công khai; **tiền chỉ trả theo kết quả học tập của học viên** (học viên đạt NL-1 ≥ M2 và sống qua tháng 3) — không trả theo tài sản học viên kiếm được | Nếu thưởng theo tài sản, cố vấn sẽ dạy mẹo farm; nếu thưởng theo năng lực, cố vấn phải dạy thật (LO-62) |
| **Phần thưởng cho học viên** | Mở sớm 1 bậc hợp đồng; được bảo lãnh uy tín một phần ở thương vụ đầu | Bù lại việc người mới bị bất lợi về Trust Score |
| **Chống lạm dụng** | Một cố vấn kèm tối đa 3 học viên cùng lúc; cấm quan hệ cố vấn giữa các tài khoản cùng cụm (RISK-M03); mọi ghi chú cố vấn được lưu | Chống dây tài khoản phụ |

> **Phát hiện sư phạm quan trọng:** việc **dạy lại** là cách học hiệu quả nhất cho chính cố vấn (protégé effect). LO-62 không phải một LO phụ — nó là cách đưa người chơi giỏi từ mức M3 lên M4, vì giải thích được một khái niệm cho người khác đòi hỏi tổ chức lại hiểu biết của chính mình.

### 21.3. Nhượng quyền kèm SOP — hình thức dạy học có cấu trúc nhất

Nhượng quyền (hợp đồng bậc 5) là cơ chế **dạy học có cấu trúc** mạnh nhất trong game, vì nó buộc cả hai bên học:

| Bên | Học được gì | Cơ chế |
| :--- | :--- | :--- |
| **Bên nhượng quyền** (franchisor) | **Viết quy trình cho người khác thực thi** — buộc chuyển kiến thức ẩn thành kiến thức tường minh; quản trị chất lượng ở xa; định giá dịch vụ của mình (TRAP-12) | Trình soạn SOP: định mức nguyên liệu, quy trình phục vụ, chuẩn vệ sinh, lịch nhập hàng, bảng giá |
| **Bên nhận quyền** (franchisee) | **Đọc và thực thi một hệ thống có sẵn**, rồi **so sánh kết quả của mình với chuẩn** — scaffolding hoàn hảo cho người mới | Quán chạy theo SOP đạt ~85% hiệu suất ngay; mọi sai lệch so với SOP hiện thành con số |
| **Cả hai** | Phí nhượng quyền là một bài học về định giá dịch vụ: theo doanh thu hay theo lợi nhuận (TRAP-12) | Đàm phán bậc 5 |

**Thiết kế giáo dục của SOP:**
* SOP là một **artifact có thể đọc, sửa, so sánh phiên bản**. Không phải một buff ẩn.
* Franchisee **được phép cải tiến SOP** và đề xuất ngược lên franchisor. Nếu cải tiến làm tăng %CM, cả hai được lợi và franchisor nhận một bản cập nhật. → Dạy rằng kiến thức chảy hai chiều.
* SOP cũng là cơ chế **vận hành khi offline** (DEC-014). Hiệu suất offline chính là **thước đo chất lượng SOP của bạn** — tức một bài kiểm tra ẩn hoàn hảo cho LO-57.

### 21.4. Năm bảng xếp hạng — vì sao không xếp theo tài sản

**Vấn đề:** nếu bảng xếp hạng chỉ đo tài sản, người chơi sẽ tối ưu tài sản, và việc tối ưu tài sản trong 6 tháng **thưởng cho việc chấp nhận rủi ro quá mức** (người thắng lớn là người đánh cược và may mắn). Người mới sẽ **học sai từ chính bảng xếp hạng**.

| Bảng | Đo gì | Công thức | Dạy điều gì |
| :--- | :--- | :--- | :--- |
| **BXH-1 — Hiệu quả vốn** | Lợi nhuận kinh tế trên vốn đã bỏ | `EP lũy kế / Vốn tự có bình quân` | Thắng là tạo giá trị trên vốn, không phải có nhiều tiền |
| **BXH-2 — Độ chính xác dự đoán** | Người ra quyết định tỉnh táo nhất | `1 / (độ lệch dự đoán trung bình 3 tháng)` | Kỷ luật nhận thức là một thành tích đáng công khai |
| **BXH-3 — Chất lượng quyết định** | Tỷ lệ quyết định có mô phỏng trước, có dự đoán, và không thuộc vùng V3 | Chỉ số tổng hợp từ T-01, T-02, T-04, T-25 | Quá trình quan trọng không kém kết quả |
| **BXH-4 — Uy tín & Thực hiện** | Trust Score và tỷ lệ hoàn thành hợp đồng | `Trust Score × tỷ lệ hợp đồng hoàn thành` | Hợp tác được là một năng lực |
| **BXH-5 — Người dạy tốt nhất** | Tổng tiến bộ năng lực của các học viên mình kèm | `Σ (số bậc rubric học viên tăng được)` | Biến người giỏi thành nguồn lực giáo dục của shard |

**Hai cột bắt buộc hiện kèm mọi bảng xếp hạng** (chống survivorship bias):
* **Số lần vào cảnh báo đỏ thanh khoản**
* **Biên an toàn thấp nhất đã từng chạm**

> Lý do: một người chơi đứng đầu BXH-1 nhưng đã 4 lần vào cảnh báo đỏ và từng chạm biên an toàn 2% **không phải mẫu hình để bắt chước** — họ đã thắng một ván xúc xắc. Hai cột này khiến người mới đọc bảng xếp hạng đúng cách.

### 21.5. Quan sát quán người khác như một bài học

| Cơ chế | Nội dung | Thông tin được phép hiện | Dạy điều gì |
| :--- | :--- | :--- | :--- |
| **Chế độ Khách hàng** (từ PHẦN 7.2 kịch bản gốc) | Vào quán người chơi khác, gọi món, quan sát | Giá, thời gian chờ, số nhân sự đang làm, chất lượng món, số chỗ trống, điểm vệ sinh niêm yết | Dạy đọc một mô hình kinh doanh **từ bên ngoài** — năng lực quan trọng nhất khi khảo sát đối thủ thật |
| **AR Lens công khai** | Mật độ lưu lượng, bán kính cạnh tranh, giá niêm yết của các quán | Tối đa 5 đối thủ gần nhất (trần §15.4) | Khảo sát thị trường bằng dữ liệu quan sát được |
| **Giải phẫu Công khai** (Public Anatomy) | Hệ thống dựng một **ước lượng** mô hình kinh tế của quán người khác **chỉ từ dữ liệu quan sát được**, kèm khoảng tin cậy | Ước lượng biến phí từ giá chợ nguyên liệu công khai; ước lượng định phí từ số nhân sự + giá thuê khu vực công khai; **không bao giờ** hiện số thật từ ledger của họ | **Dạy phương pháp suy luận**, không cho đáp án. Và dạy rằng ước lượng có sai số — như ở §19.4 |
| **Post-Mortem công khai tự nguyện** | Người chơi có thể chọn công khai một Post-Mortem của mình (gồm cả thất bại) | Do chủ sở hữu quyết định từng báo cáo | Chuẩn hóa việc học từ thất bại; người công khai nhận Trust Score và điểm BXH-5 |
| **Chợ phân tích** (ARC-07) | Môi giới/tư vấn bán bản phân tích thị trường cho người chơi khác | Nội dung do người chơi viết | Dạy KN-27 (bất đối xứng thông tin) và LO-53 (giá trị của thông tin) từ **cả hai phía** |

### 21.6. Hai rủi ro của học tập xã hội và cách đối phó

| Rủi ro | Biểu hiện | Đối phó |
| :--- | :--- | :--- |
| **Học sai từ người thắng nhờ may** (survivorship bias) | Người mới bắt chước người đứng đầu bảng xếp hạng, kể cả hành vi rủi ro cao | Hai cột bắt buộc ở §21.4; điều kiện làm cố vấn ở §21.2; PM-Thành công bắt buộc nêu phần do thời vận (§6.7) |
| **Bắt chước mù** (cargo-cult imitation) | Sao chép giá và menu của quán thành công mà không hiểu cấu trúc chi phí của mình khác họ | Giải phẫu Công khai luôn kèm một dòng: *"Mô hình này hoạt động với định phí {their_fixed_cost_est} của họ. Định phí của bạn là {your_fixed_cost} — BEP của bạn sẽ là {your_bep}, không phải của họ."* |

---

## 22. BẢO VỆ NGƯỜI MỚI VỀ MẶT SƯ PHẠM

### 22.1. Vấn đề

Toàn bộ §7.5 (onboarding 30 phút) được thiết kế với giả định **không có đối thủ là người thật**. Trong thế giới chia sẻ, một người mới vào shard ở ngày 150 sẽ đối đầu người chơi đã vận hành 5 tháng, có Trust Score cao, đã chiếm mặt bằng tốt, đã neo giá nguyên liệu và đã có tệp khách quen.

**Đây là rủi ro giáo dục lớn nhất của v0.2.** Không phải vì người mới sẽ thua — thua là một phần của việc học — mà vì họ sẽ **bỏ game trước khi học được gì**, và persona P3 (35% người chơi, nhóm cần học nhất) sẽ bỏ trước tiên.

### 22.2. Thang bốn bậc tiếp xúc cạnh tranh (Exposure Ladder)

| Bậc | Tên | Môi trường | Đòn cạnh tranh nào BẬT | Mục tiêu học tập | Thời lượng điển hình | Điều kiện lên bậc |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| **B0** | **Tập lái** (Driving School) | Chơi đơn, cùng Simulation Core, mọi vị thế khác do NPC đảm nhiệm (DEC-012). **Cho pause và tua nhanh tự do** | Chỉ cạnh tranh thụ động: 2 NPC cùng ngành, giá cố định, không phản ứng | LO-01…LO-12 (Phần A, nền tảng): CM, BEP, DSO/DIO/DPO, Runway | 2–3 giờ thực (≈ 1 tháng game) | Hoàn tất tháng 1 game với CM dương và không vỡ nợ |
| **B1** | **Khu tập sự** (Apprentice District) | Shard sơ cấp: **chỉ người chơi dưới 30 ngày hoạt động + NPC Fill**. Trần vốn 1,2 tỷ cho mọi người | Cạnh tranh hàng hóa (CH-01) và yếu tố đầu vào (CH-02). **Tắt**: thâu tóm mặt bằng, săn nhân sự, review bẩn, tố cáo | LO-13…LO-24, LO-58 (hợp đồng bậc 1–3) | 4–6 giờ thực (≈ 2 tháng game) | **Cổng năng lực §22.3** |
| **B2** | **Vùng đệm** (Grace Period) | **Shard chia sẻ đầy đủ**, nhưng người chơi mới có 30 ngày game được bảo vệ một phần | Toàn bộ CH-01…CH-05 **trừ**: không bị thâu tóm mặt bằng, không bị săn nhân sự chủ chốt, trọng số review âm giảm 50% | Chịu đòn thật lần đầu có hỗ trợ; LO-25…LO-28, LO-59, LO-60 | 30 ngày game | Hết 30 ngày game, hoặc người chơi tự bỏ bảo hộ để nhận thưởng uy tín |
| **B3** | **Thế giới chia sẻ đầy đủ** | Không bảo hộ | Toàn bộ | Toàn bộ danh mục; vị thế ARC-02…ARC-07 mở từ đây | Không giới hạn | — |

**Bốn luật thiết kế của thang này:**

1. **Không bậc nào thay đổi LUẬT KINH TẾ.** Mọi bậc dùng cùng Simulation Core, cùng công thức, cùng mô hình nhu cầu. Chỉ **tập đối thủ** và **tập đòn được bật** là khác. Nếu luật kinh tế khác nhau giữa các bậc, người chơi sẽ học một thứ rồi phải học lại — vi phạm nguyên lý chuyển giao.
2. **Mọi bậc đều cho phép thất bại.** Bảo vệ người mới **không** có nghĩa là không cho họ lỗ. Lỗ do mình quyết định sai là bài học; bị nghiền bởi một đòn mình chưa hiểu thì không.
3. **Người chơi luôn biết mình đang ở bậc nào và còn bao lâu.** Minh bạch; không có bảo hộ ẩn. Người chơi phải thấy *"Vùng đệm còn 11 ngày game"* để chuẩn bị.
4. **Bỏ bảo hộ sớm là một lựa chọn có thưởng.** Người chơi tự tin có thể rời vùng đệm sớm để nhận +8 Trust Score. Dạy rằng rủi ro và lợi ích đi cùng nhau — và cho persona P1/P4 một con đường nhanh.

### 22.3. Cổng năng lực ra thế giới chia sẻ (Readiness Gate)

Điều kiện lên B2 — **đo bằng năng lực, không bằng thời gian chơi**:

| # | Tiêu chí | Ngưỡng | Vì sao tiêu chí này |
| :--- | :--- | :--- | :--- |
| 1 | **NL-1 Kinh tế đơn vị** | ≥ M2 | Không giữ được CM dương thì cạnh tranh giá sẽ giết ngay |
| 2 | **NL-2 Dòng tiền** | ≥ M2 | Không đọc được Runway thì không thể chịu một đòn phá giá |
| 3 | **NL-7 Đàm phán & Hợp đồng** | ≥ M2 | Mọi tương tác đi qua hợp đồng; vào mà không đọc được hợp đồng là vào để bị lạm dụng |
| 4 | **Chứng chỉ** | Có CC-01 và CC-02 | Hai chứng chỉ nền: định giá và quản trị két |
| 5 | **Kinh nghiệm hợp đồng** | Đã ký và hoàn thành ≥ 1 hợp đồng mỗi loại ở bậc 1, 2, 3 | Đã trải qua một chu kỳ nghĩa vụ đầy đủ |
| 6 | **Đã chịu một cú sốc cạnh tranh** | Đã trải qua ≥ 1 lần đối thủ (NPC hoặc người chơi) hạ giá ≥ 10% và đã có PM-Tương tác | Lần đầu bị phá giá nên xảy ra ở nơi an toàn |
| 7 | **Biết mình không biết gì** | Đã mở xem ≥ 5/7 khối Thẻ Thẩm định ít nhất một lần | Chống việc người mới góp vốn mù ngay ngày đầu ở B3 |

> **Nếu người chơi không muốn qua cổng?** Họ vẫn được vào B2 sau **6 tháng game ở B1** — cổng là một lối đi nhanh, không phải một bức tường. Chặn người chơi vô thời hạn sẽ làm họ bỏ game, mất nhiều hơn được. Nhưng hệ thống nói rõ: *"Bạn đang ra thế giới chia sẻ mà chưa đạt 3/7 tiêu chí. Những điều bạn chưa luyện: đọc hợp đồng, thẩm định đối tác. Hai thứ đó sẽ gặp bạn trong tuần đầu."*

### 22.4. Trợ lực ở mức VỐN, không ở mức LUẬT

Brief chốt ở RISK-M05: *"trợ lực cho người mới ở mức vốn, không ở mức luật"*. Cụ thể hóa về mặt giáo dục:

| Được phép (ở mức vốn / cơ hội) | KHÔNG được phép (ở mức luật kinh tế) |
| :--- | :--- |
| Mặt bằng mới mở định kỳ ở khu phố, có suất ưu tiên cho người chơi mới | Giá thuê thấp hơn **cho cùng một mặt bằng** |
| Khoản vay khởi nghiệp lãi ưu đãi, hạn mức nhỏ | %CM cao hơn, hoặc giá vốn thấp hơn người khác |
| Bảo lãnh uy tín một phần cho thương vụ đầu (Trust Score khởi điểm 50 thay vì 0) | Nhu cầu khách được "đẩy" sang quán người mới |
| Vòng đời mặt bằng: hợp đồng hết hạn, quán kém bị đào thải → luôn có chỗ trống | Miễn nhiễm cạnh tranh vô thời hạn |
| Trần tổn thất cho thương vụ hợp tác đầu tiên (§18.5) | Hoàn tiền khi quyết định sai |
| Được ghép cố vấn miễn phí (§21.2) | Cố vấn thao tác thay hoặc chuyển tiền cho học viên |

> **Lý do sư phạm:** nếu trợ lực đi vào luật kinh tế, người mới học một mô hình kinh tế **sai** và sẽ sụp khi hết trợ lực — tệ hơn là không trợ lực. Trợ lực ở mức vốn và cơ hội chỉ cho họ **nhiều lượt thử hơn** trong cùng một mô hình đúng. Đó mới là scaffolding.

### 22.5. Chống nghiền (Anti-Steamroll) — cơ chế sư phạm

| Tín hiệu đo được | Ngưỡng | Phản ứng của hệ thống |
| :--- | :--- | :--- |
| Người chơi nhận ≥ 3 đòn cạnh tranh từ ≥ 2 chủ thể trong 14 ngày game | — | **Tạm hoãn mở khái niệm mới** (theo luật §3.5); PM-Tương tác được gộp thành **một** báo cáo thay vì 3; đề xuất ghép cố vấn |
| Sản lượng giảm > 40% trong 30 ngày game | — | Mở "Sổ tay Ứng phó": 3 phương án quản trị cụ thể với số của chính họ (giữ khách / hạ định phí / tái định vị) — **không** đề xuất đòn báo thù (§19.3 nguyên tắc 5) |
| Người chơi ở cảnh báo đỏ thanh khoản lần thứ 2 trong 60 ngày game | — | Mở quyền "Tua lại điểm quyết định" (chỗ thiếu #19) nếu chưa dùng; mở lối chuyển vị thế sang ARC-03/ARC-07 (ít thâm dụng vốn hơn) |
| Một người chơi là mục tiêu của > 50% các đòn V2/V3 trong shard | — | Cảnh báo cho vận hành viên; kiểm tra dấu hiệu nhắm mục tiêu có phối hợp (RISK-M03, RISK-M07) |
| Thoát game trong 48 giờ thực sau một PM-Tương tác | — | **Chỉ số churn giáo dục quan trọng nhất của v0.2.** Ghi lại loại đòn, bậc tiếp xúc, và năng lực tại thời điểm đó |

### 22.6. Sáu chỉ số theo dõi sức khỏe giáo dục của shard

Khác với chỉ số sức khỏe kinh tế (thuộc Chuyên gia Kinh tế), đây là chỉ số **giáo dục** mà vận hành viên phải theo dõi:

| Mã | Chỉ số | Ngưỡng cảnh báo | Nghĩa là gì |
| :--- | :--- | :--- | :--- |
| **EDU-1** | Tỷ lệ người chơi mới sống qua 60 ngày game | < 55% | Thang tiếp xúc §22.2 không hoạt động |
| **EDU-2** | Tỷ lệ bỏ game trong 48 giờ sau PM-Tương tác đầu tiên | > 20% | PM-Tương tác đang làm người chơi thấy mình là nạn nhân, không phải người học — xem lại §19.1 |
| **EDU-3** | Tỷ lệ người chơi đạt NL-1 ≥ M2 trước ngày 60 | < 70% | Cạnh tranh đang chiếm hết năng lực nhận thức, không còn chỗ cho khái niệm nền |
| **EDU-4** | Số khối Thẻ Thẩm định mở trung bình trước một thương vụ | < 3/7 | Người chơi đang ký mù; NL-8 không hình thành |
| **EDU-5** | Tỷ lệ hợp đồng có đàm phán ngược (counter-offer) | < 30% | Người chơi đang ký nguyên mẫu đề nghị đầu tiên; NL-7 không hình thành |
| **EDU-6** | Tỷ lệ hành vi vùng V3 trong tổng hành động cạnh tranh | > 15% | Chi phí của hành vi phá hoại đang bị định giá quá thấp (RISK-M07) |

---

## 23. CLASSROOM MODE TRONG BỐI CẢNH ONLINE

§9 vẫn đúng cho phần bài tập một người. Mục này mở rộng cho shard của lớp.

### 23.1. Cơ hội giáo dục mới

Chế độ online cho giảng viên một thứ mà không công cụ dạy học nào khác có: **một nền kinh tế nhỏ mà cả lớp cùng ở trong, với mọi giao dịch được ghi lại**. Thầy có thể cho 12 sinh viên đóng 5 vị thế trong cùng chuỗi giá trị rồi dạy bằng **chính hợp đồng họ đã ký với nhau**.

### 23.2. Chín chức năng bổ sung

| Mã | Chức năng | Mô tả | Mốc | Ghi chú |
| :--- | :--- | :--- | :--- | :--- |
| **CM-12** | **Shard riêng cho lớp** (Class Shard) | Giảng viên mở một shard kín, mã lớp, 12–60 slot, seed cố định, NPC Fill cho các vị thế trống | **M4** | Nền tảng của toàn bộ Classroom Mode online |
| **CM-13** | **Phân vai theo vị thế** (Role Assignment) | Giảng viên gán sinh viên vào ARC-01…ARC-07 theo tỷ lệ mình chọn (ví dụ: 6 chủ quán, 2 nhà cung cấp, 2 chủ nhà, 1 nhà đầu tư, 1 chủ nợ) | **M4** | Dạy được **cả chuỗi giá trị** trong một buổi — điều không làm được bằng case study |
| **CM-14** | **Lịch biến cố do giảng viên** (Event Scheduler) | Thầy đặt trước: ngày 30 giá vốn +15%; ngày 60 một nhà cung cấp cắt DPO; ngày 90 mùa vắng | **M4** | Biến shard thành phòng thí nghiệm có kiểm soát |
| **CM-15** | **Bảng hợp đồng của lớp** (Contract Board) | Mọi hợp đồng đã ký trong shard, hiện: các bên, loại, bậc, điều khoản bẫy có mặt, bên nào đòi được điều khoản bảo vệ | **M4** | **Công cụ chấm điểm chính của NL-7** |
| **CM-16** | **Chấm theo chất lượng quyết định** (Decision Quality Grading) | Thay vì chấm theo tiền, chấm theo: tỷ lệ quyết định có mô phỏng trước, độ lệch dự đoán, số khối DD đã mở, chất lượng điều khoản đã đàm phán, phân vùng hành vi | **M4** | Chống việc sinh viên may mắn được điểm cao |
| **CM-17** | **So sánh quyết định xuyên vị thế** (Cross-Role Diff) | Chọn 2 sinh viên ở **hai phía của cùng một hợp đồng**, xem song song: mỗi người thấy gì, dự đoán gì, kết quả ai tốt hơn và vì sao | **M5** | Dạy bất đối xứng thông tin (KN-27) bằng chính lớp học |
| **CM-18** | **Bảng giá trị tạo ra của chuỗi** (Value Chain Board) | Tổng EP của cả shard theo thời gian, tách theo vị thế. Trả lời: lớp này **tạo ra** giá trị hay chỉ **chuyển** giá trị giữa các bạn? | **M5** | Bài học cuối buổi mạnh nhất: nếu tổng EP của shard âm, cả lớp đã đua nhau xuống đáy |
| **CM-19** | **Mở sổ sau giờ học** (Post-Class Open Books) | Sau khi shard kết thúc, giảng viên bật chế độ công khai toàn bộ ledger để cả lớp cùng mổ xẻ | **M4** | Dạy được điều không thể dạy lúc đang chơi: *"Lúc đó bạn B thực sự có bao nhiêu tiền?"* |
| **CM-20** | **Chế độ đồng đội** (xếp lại từ CM-10) | 3–4 sinh viên cùng điều hành 1 chủ thể, phân vai thủ quỹ / vận hành / mua hàng; mọi hành động ghi tên người thực hiện | **M4** | Nay đã khả thi; dạy thêm quản trị nội bộ và trách nhiệm giải trình |

### 23.3. Năm preset bài tập online

| Mã | Tên bài tập | Số sinh viên | Thời lượng | Cấu hình | Năng lực đánh giá |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **BT-7** | *Chuỗi giá trị một quận* | 12 | 90 phút | 6 chủ quán, 2 nhà cung cấp, 2 chủ nhà, 1 nhà đầu tư, 1 chủ nợ; 2 tháng game | NL-1, NL-2, NL-7; CM-18 là bài học cuối |
| **BT-8** | *Bàn đàm phán ba bên* | 6 (3 cặp) | 45 phút | Mỗi cặp: 1 chủ nhà + 1 chủ quán, cùng tranh 2 mặt bằng; có 1 môi giới | NL-7 (M2→M3), LO-38, LO-54, LO-56 |
| **BT-9** | *Vòng gọi vốn* | 8 | 60 phút | 4 chủ quán trình bày, 4 nhà đầu tư thẩm định; **2 trong 4 hồ sơ có thủ thuật WD** | NL-8, LO-30, LO-31, LO-32, LO-33 |
| **BT-10** | *Chiến tranh giá có kiểm soát* | 6 | 60 phút | 6 quán cùng khu, cấu trúc chi phí khác nhau (3 định phí cao, 3 định phí thấp); giảng viên kích hoạt một người hạ giá ở ngày 15 | NL-3, LO-14, LO-15, LO-60; dùng §19.4 làm bài đọc |
| **BT-11** | *Thông đồng và điều tra* | 8 | 75 phút | 8 quán, có kênh thương lượng; cơ quan quản lý bật ở ngày 40 | NL-9, LO-61; bài học về cấu trúc tù nhân |

### 23.4. Mẫu báo cáo học tập online (cập nhật §9.4)

```
BÁO CÁO HỌC TẬP — CAPITAL PULSE 3D (Shard lớp)
Lớp: KTQT-2026B  |  Bài tập: BT-7 Chuỗi giá trị một quận  |  Shard: CLS-884213  |  Seed: 884213
Sinh viên: Trần Thị B  |  Vị thế: ARC-04 Nhà cung cấp  |  Thời gian: 1h 32m  |  Kết thúc: Ngày 60

MỨC NĂNG LỰC (M1 Mới tập → M4 Chuyên gia)
NL-1 Kinh tế đơn vị          M2  ■■□□      NL-7 Đàm phán & Hợp đồng      M3  ■■■□
NL-2 Dòng tiền & VLĐ         M3  ■■■□      NL-8 Thẩm định & Rủi ro       M2  ■■□□
NL-3 Cấu trúc chi phí        M2  ■■□□      NL-9 Đạo đức & Tuân thủ       M3  ■■■□
NL-4 Phân bổ vốn             M1  ■□□□      (NL-5, NL-6 không áp dụng cho ARC-04 trong bài này)

HỢP ĐỒNG ĐÃ KÝ (4)
1. Cung ứng — với SV Nguyễn A (ARC-01). Bậc 2. Đòi được: trần điều chỉnh giá 5%/kỳ. Bỏ sót: TRAP-05.
   → Hệ quả: ngày 44 khách hàng không đạt cam kết sản lượng, bạn mất 5.400.000 không thu được.
2. Cung ứng — với SV Lê C (ARC-01). Bậc 2. Đòi được: ký quỹ 15%. Không bỏ sót điều khoản nào.
   → Hệ quả: ngày 52 Lê C mất thanh khoản, bạn thu hồi được 82% nợ nhờ ký quỹ. Bằng chứng NL-8 M2.
3. Vay có bảo đảm — với SV Phạm D (ARC-05). Bậc 4. Chấp nhận TRAP-11 (lãi thả nổi không trần).
   → Hệ quả: lãi từ 1,1% lên 1,6%/tháng, chi phí thêm 1.500.000/tháng.
4. Liên minh thu mua — 3 bên. Bạn là bên khởi tạo. Cả 3 bên đều có EP dương sau 1 tháng. (LO-56 đạt)

CHẤT LƯỢNG QUYẾT ĐỊNH
Quyết định lớn: 14  |  Có mô phỏng trước: 11 (79%)  |  Có nhập dự đoán: 12 (86%)
Độ lệch dự đoán: tháng 1 = 64%  →  tháng 2 = 19%  (cải thiện 70%)
Khối Thẻ Thẩm định mở trung bình: 4,5/7  |  Đàm phán ngược: 9/11 điều khoản (82%)
Phân vùng hành vi: V1 = 10 hành động  |  V2 = 2  |  V3 = 0

KẾT QUẢ KINH TẾ & ĐÓNG GÓP CHUỖI
EP lũy kế: +18.400.000  |  Tỷ trọng khách lớn nhất: 41% (trên ngưỡng khuyến nghị 35%)
CCC: +11 ngày (cấp DPO 20 ngày cho 2 khách để thắng hợp đồng → tự giam vốn: bài học LO-41)
Giá trị tạo ra cho đối tác: 2/3 khách hàng của bạn có EP dương.  Trust Score: 74

GỢI Ý CHO GIẢNG VIÊN
Điểm mạnh: đàm phán điều khoản bảo đảm (hợp đồng 2 là ví dụ mẫu để chiếu cho lớp).
Điểm cần kèm: rủi ro tập trung khách hàng (LO-43) và đánh đổi DPO ↔ vốn lưu động (LO-41).
Nên mang ra thảo luận: hợp đồng 3 (TRAP-11) — đối chiếu với SV Phạm D ở phía bên kia bàn (CM-17).
```

---

## 24. BỔ SUNG TELEMETRY & UI CHO CHẾ ĐỘ ONLINE

### 24.1. Mười hai event mới (tiếp §12.1)

| Mã event | Tên event | Payload tối thiểu | Dùng để đo |
| :--- | :--- | :--- | :--- |
| **T-21** | `contract_viewed` | contract_id, loại, bậc, **thứ tự mở các khối K1…K5**, thời gian ở mỗi khối | NL-7 (§17.3) — stealth assessment mạnh nhất của v0.2 |
| **T-22** | `clause_warning_shown` / `_dismissed` | contract_id, trap_id, mức (xanh/vàng/đỏ), có mở xem không, có nhập dự đoán không | LO-58, NL-7, hiệu quả cảnh báo §17.5 |
| **T-23** | `negotiation_round` | contract_id, lượt số, biến nào được đổi, mức neo ban đầu, đề nghị của mỗi bên, ngày game tiêu tốn | NL-7 M3/M4, KN-28, LO-54 |
| **T-24** | `contract_signed_v2` | mở rộng T-13: danh sách **đầy đủ** điều khoản cuối cùng, trap_id còn lại, điều khoản bảo vệ đã đòi được, bên nào đề xuất từng điều khoản | LO-33, LO-58, CM-15 |
| **T-25** | `dd_block_opened` | deal_id, block_id (DD-1…DD-7), thời gian xem, có đối chiếu nguồn L3 không | NL-8, EDU-4 |
| **T-26** | `partner_data_requested` | deal_id, mức dữ liệu (L1/L2/L3), được cấp hay bị từ chối | LO-59, NL-8 |
| **T-27** | `competitor_action_observed` | actor_id (ẩn danh hoá nếu cần), loại hành động (CH-01…CH-05), biên độ, khoảng cách, ngày game | **Điều kiện tiên quyết của phần 3b (§19.2). Không có event này thì PM-Tương tác không tồn tại** |
| **T-28** | `demand_attribution_snapshot` | ngày game, phân rã N1/N2/N3/N4 của thay đổi sản lượng, phần dư | §19.2 — phải do **Simulation Core** sinh ra, không thể suy ngược từ client |
| **T-29** | `trust_score_changed` | giá trị cũ, mới, nguyên nhân (hoàn thành/vi phạm hợp đồng, điều tra, công khai PM) | KN-29, NL-9, BXH-4 |
| **T-30** | `mentor_interaction` | mentor_id, mentee_id, loại (ghi chú / chia sẻ What-If / cấp quyền xem), quyết định được đính kèm | LO-62, BXH-5 |
| **T-31** | `sop_published` / `sop_adopted` | sop_id, phiên bản, ai nhận, hiệu suất offline đạt được, cải tiến do bên nhận đề xuất | LO-57, §21.3 |
| **T-32** | `exposure_tier_changed` | bậc cũ, bậc mới, tiêu chí cổng nào đã đạt/chưa đạt, có bỏ bảo hộ sớm không | §22.2, §22.3, EDU-1 |

**Ba yêu cầu kỹ thuật bổ sung (tiếp §12.1 D-1…D-7):**

| # | Yêu cầu | Lý do |
| :--- | :--- | :--- |
| **D-8** | **Phân rã nguyên nhân (T-28) phải do server sinh ra tại thời điểm mô phỏng**, không tính lại sau | Mô hình phân bổ nhu cầu thay đổi theo tập đối thủ tại từng tick; tính lại sau sẽ ra số khác và Post-Mortem sẽ nói sai |
| **D-9** | **Ẩn danh hoá có kiểm soát trong Post-Mortem** | §19.3 nguyên tắc 1: hiện được tên quán và giá niêm yết (dữ liệu công khai), nhưng **không bao giờ** hiện ledger của người khác. Cần một lớp phân quyền dữ liệu rõ ràng |
| **D-10** | **Ledger phải ghi chủ thể thực hiện cho mỗi hành động** (cho CM-20 đồng đội) | Chấm điểm đóng góp cá nhân trong nhóm |

### 24.2. Mười hai thành phần UI mới (tiếp §12.2)

| Mã | Thành phần | Mô tả | Mục | MVP? |
| :--- | :--- | :--- | :--- | :--- |
| **U-19** | **Thẻ Tóm tắt Hợp đồng 5 khối** | K1…K5 cố định thứ tự; mỗi khối một con số chính; cảnh báo đỏ là thẻ riêng phải mở | §17.3, §17.5 | Bắt buộc (M3) |
| **U-20** | **Bàn Đàm phán** | Tối đa 4 biến điều chỉnh đồng thời; **BATNA của bạn luôn hiện ở góc trái**; ZOPA hiện lại sau khi kết thúc | §17.6 | Bắt buộc (M3) |
| **U-21** | **Thẻ Thẩm định 7 khối** | Checklist tick được, không chấm điểm; cuối thẻ hiện "bạn đã xem x/7"; mỗi khối có cờ đỏ riêng | §18.2 | Bắt buộc (M4) |
| **U-22** | **Thẻ Chuẩn hóa Lợi nhuận** | Bảng trừ dần từ lợi nhuận trình bày xuống lợi nhuận chuẩn hóa, mỗi dòng một khoản | §18.3, KN-22 | Bắt buộc (M4) |
| **U-23** | **Bảng phân rã nguyên nhân (phần 3b)** | 4 dòng N1…N4, tổng 100%, có cột "có kiểm soát được không" | §19.2 | Bắt buộc (M3) |
| **U-24** | **Chỉ số Áp lực Cạnh tranh** | Một con số 0–10 luôn hiện; bấm vào mở tối đa 5 đối thủ gần nhất | §15.4 | Bắt buộc (M3) |
| **U-25** | **Giải phẫu Công khai** | Ước lượng mô hình kinh tế của quán khác từ dữ liệu quan sát được, **luôn kèm khoảng sai số và dòng "BEP của bạn khác họ"** | §21.5, §21.6 | Nên có (M4) |
| **U-26** | **Nhật ký Cạnh tranh** | Dòng thời gian các hành động của mình và của người khác; 4 câu hỏi tự phân vùng V1/V2/V3 | §20.1, §20.2 | Nên có (M4) |
| **U-27** | **Bảng quy đổi Trust Score** | Trust Score → lãi vay, DPO, bội số định giá, loại hợp đồng được ký | §20.5 | Bắt buộc (M4) |
| **U-28** | **Trình soạn SOP** | Định mức, quy trình, chuẩn; có so sánh phiên bản; hiện hiệu suất offline đạt được | §21.3, LO-57 | Bắt buộc (M5) |
| **U-29** | **Thanh Bậc Tiếp xúc** | Luôn hiện bậc hiện tại và thời gian/tiêu chí còn lại; nút "bỏ bảo hộ sớm" có xác nhận | §22.2 | Bắt buộc (M3) |
| **U-30** | **Bảng điều khiển shard lớp** | CM-12…CM-20: phân vai, lịch biến cố, bảng hợp đồng, bảng giá trị chuỗi, mở sổ sau giờ học | §23.2 | Nên có (M4) |

### 24.3. Ba câu hỏi mới cho BA (tiếp §12.3)

4. **Simulation Core có xuất được phân rã N1/N2/N3/N4 của thay đổi sản lượng tại từng chu kỳ không?** Nếu không, **PM-Tương tác (§19) không thể tồn tại**, và cùng với nó mất LO-26 trong bối cảnh cạnh tranh, mức M4 của NL-6, và toàn bộ cơ chế chống victim framing. Đây là yêu cầu kỹ thuật **quan trọng nhất** của v0.2 về mặt giáo dục.
5. **Contract Engine có lưu lịch sử đàm phán (từng lượt, từng biến, mức neo) hay chỉ lưu bản ký cuối?** Nếu chỉ lưu bản cuối, NL-7 chỉ đo được ở mức M2; các mức M3/M4 (đàm phán nhiều biến, neo giá) không đo được.
6. **Hệ thống phân quyền dữ liệu có đủ mịn để Post-Mortem dùng dữ liệu công khai của người khác mà không rò rỉ ledger của họ?** Nếu không, §19.3 nguyên tắc 1 bị vi phạm và phải bỏ toàn bộ phần ước lượng về đối thủ — làm PM-Tương tác mất phần lớn giá trị.

---

## 25. GIÁO DỤC RỦI RO TỶ GIÁ & TÀI CHÍNH ĐA QUỐC GIA (tích hợp Brief #02)

> Tài liệu nguồn ràng buộc: `00b_brief_da_tien_te.md` v1.0, Mục 8 — nhiệm vụ Giảng viên. Phần này không lặp lại mô hình sinh tỷ giá hay bảng tham số quốc gia (thuộc Chuyên gia Kinh tế), chỉ thiết kế phần **dạy** người chơi về nó.

### 25.1. Vì sao đây là một trụ cột giáo dục mới, không phải một bản dịch của KN-06 (CCC)

Rủi ro tỷ giá **trông giống** một bài toán quy đổi số học, nhưng dạy sai nó sẽ tạo ra misconception nguy hiểm hơn CCC: người chơi sẽ nghĩ "lợi nhuận kế toán = sự thật duy nhất" và không hiểu vì sao hoạt động kinh doanh không đổi mà lợi nhuận bốc hơi. Ba điều phải dạy đúng thứ tự:
1. **Ba lớp rủi ro khác nhau**, không phải một — nhầm lẫn giữa chúng là misconception gốc.
2. **Phòng hộ có cái giá của nó** — không làm gì cũng là một lựa chọn có giá (chịu biến động), không phải lựa chọn "an toàn mặc định".
3. **Vay rẻ bằng ngoại tệ là một cái bẫy có hình dạng giống phần thưởng** — đây là misconception nguy hiểm nhất vì nó trông hợp lý trên bề mặt (lãi suất thấp hơn thật).

### 25.2. Mục tiêu học tập mới (LO-63 → LO-68)

| Mã | Phát biểu mục tiêu (động từ đo được) | Bloom | Cơ chế game dạy nó | Cách đo đã học được |
| :--- | :--- | :--- | :--- | :--- |
| **LO-63** | **Phân biệt** rủi ro giao dịch (transaction), rủi ro quy đổi báo cáo (translation) và rủi ro kinh tế (economic exposure) bằng ví dụ của chính quán mình | Hiểu | Thẻ "Ba lớp rủi ro tỷ giá" mở lần đầu khi có giao dịch ngoại tệ đầu tiên (nhập hàng Nhật) | Xếp đúng ≥ 5/6 tình huống vào đúng lớp rủi ro trong mini-game cuối M3 |
| **LO-64** | **Giải thích** vì sao lợi nhuận kế toán có thể biến động mạnh do tỷ giá dù sản lượng, giá bán và chi phí vận hành không đổi | Hiểu | Biểu đồ "Lợi nhuận hoạt động vs Lợi nhuận sau tỷ giá" hiện song song sau mỗi kỳ có khoản mục ngoại tệ | Trả lời đúng prompt dự đoán trước khi xem Post-Mortem nhập khẩu (§25.4): chỉ đúng phần nào do tỷ giá, phần nào do vận hành |
| **LO-65** | **Tính** lãi/lỗ tỷ giá đã thực hiện và chưa thực hiện cho một giao dịch nhập khẩu của quán mình | Áp dụng | Ledger hiện 2 dòng riêng khi có khoản phải trả ngoại tệ còn treo cuối kỳ | Tính đúng cả hai loại, sai số ≤ 5%, trong ≥ 2 kỳ liên tiếp |
| **LO-66** | **Tính** Landed Cost đầy đủ của một lô hàng nhập khẩu (FOB × tỷ giá + vận chuyển + bảo hiểm + thuế + phí hải quan + phí ngân hàng + hao hụt) | Áp dụng | Thẻ "Giải phẫu Landed Cost" bắt buộc mở trước khi xác nhận đơn nhập khẩu | Nhập đúng Landed Cost/đơn vị sai số ≤ 8%, so với giá vốn nội địa thay thế |
| **LO-67** | **Đánh giá** nên dùng phòng hộ tự nhiên, hợp đồng kỳ hạn, hay không làm gì cho một nghĩa vụ ngoại tệ cụ thể, dựa trên cấu trúc doanh thu/chi phí của quán mình | Đánh giá | Màn "Chọn cách phòng hộ" mở ra cùng mỗi đơn nhập khẩu từ M4; so sánh chi phí 3 phương án bằng số của chính quán | Chọn phương án có chi phí kỳ vọng thấp nhất **và** nêu được vì sao phương án khác bị loại, trong ≥ 2/3 quyết định |
| **LO-68** | **Đánh giá** rủi ro thật của một khoản vay bằng ngoại tệ có lãi suất thấp hơn vay nội địa | Đánh giá | Màn vay vốn có 2 lựa chọn tiền tệ, hiện song song lãi suất danh nghĩa và minh họa biến động tỷ giá lịch sử | Không chọn vay ngoại tệ khi không có nguồn thu cùng loại tiền, trừ khi đã tính và chấp nhận rủi ro bằng số trong Thẻ Quyết định |

> **Vị trí trong khung năng lực:** LO-63…LO-68 thuộc nhóm năng lực mới **NL-10** (§25.6), áp dụng cho **mọi người chơi có giao dịch xuyên quốc gia**, không phải toàn bộ người chơi — tương tự cách LO-29…LO-62 chỉ áp dụng theo vị thế (§16.10). Người chơi chỉ vận hành nội địa (ARC-01 thuần, 1 quốc gia) không bị buộc gặp các LO này trước M3.

### 25.3. Ba lớp giải thích cho 6 khái niệm mới (KN-31 → KN-36)

Theo đúng quy ước 3 lớp ở §5.1. Số liệu mẫu lấy từ ví dụ bút toán ở `00b_brief_da_tien_te.md` Mục 3.3 (nhập 2.000.000 JPY, nhận hàng khi JPY/VND = 169,33, thanh toán sau 30 ngày khi JPY/VND = 176,39).

---

#### KN-31. Lãi/lỗ tỷ giá đã thực hiện (Realized FX Gain/Loss)

* **(a) Trực giác:** giống đổi tiền ở hai quầy đổi tiền khác ngày — quầy đầu bạn ghi giá, quầy sau bạn **thực sự trả**. Nếu giá quầy sau khác giá bạn đã ghi, phần chênh là tiền thật đã ra khỏi két, không phải con số trên giấy.
* **(b) Quy tắc ngón tay:** *"Khoản này chỉ xuất hiện khi bạn thực sự trả hoặc nhận ngoại tệ. Nếu tỷ giá lúc trả khác lúc ghi sổ, phần chênh đó là lãi/lỗ thật — đã chạm tiền mặt."*
* **(c) Công thức:**
  ```
  Lãi/(Lỗ) tỷ giá đã thực hiện = (Tỷ giá ngày thanh toán − Tỷ giá ngày ghi nhận) × Số ngoại tệ của giao dịch
  ```
* **Microcopy tooltip:**
  > **Lãi/lỗ tỷ giá đã thực hiện (Realized FX G/L)**
  > Bạn đặt hàng 2.000.000 JPY khi 1 JPY = {rate_at_booking} VND, nhưng lúc trả tiền thật, 1 JPY đã lên {rate_at_payment} VND. Bạn vừa **chi thêm {realized_loss} đồng** so với số bạn ghi sổ ban đầu — khoản này đã rời két, không phải ước tính.

---

#### KN-32. Lãi/lỗ tỷ giá chưa thực hiện (Unrealized FX Gain/Loss)

* **(a) Trực giác:** một **nhãn giá tạm** dán trên khoản nợ ngoại tệ còn treo cuối kỳ. Chưa ai trả tiền thật, nhưng sổ sách phải "cân lại cân" theo giá chợ hôm nay, giống cân lại một món hàng ký gửi chưa bán.
* **(b) Quy tắc ngón tay:** *"Còn nợ hay còn giữ ngoại tệ lúc chốt sổ? Phải định giá lại theo tỷ giá hôm nay. Lỗ này chưa mất tiền thật, nhưng đã mất trên giấy — và ngân hàng vẫn nhìn vào con số trên giấy đó."*
* **(c) Công thức:**
  ```
  Lãi/(Lỗ) tỷ giá chưa thực hiện = (Tỷ giá cuối kỳ − Tỷ giá ghi nhận gần nhất) × Dư nợ/dư có ngoại tệ còn treo
  ```
* **Microcopy tooltip:**
  > **Lãi/lỗ tỷ giá chưa thực hiện (Unrealized FX G/L)**
  > Cuối tháng, bạn còn nợ nhà cung cấp Nhật 2.000.000 JPY. Tỷ giá hôm nay cao hơn lúc bạn nhận hàng, nên sổ sách phải ghi thêm **{unrealized_loss} đồng lỗ tỷ giá** — dù bạn **chưa trả một đồng nào**. Tiền mặt của bạn không đổi, nhưng lợi nhuận tháng này vừa giảm, và ngân hàng tính hạn mức vay dựa trên lợi nhuận đó.

---

#### KN-33. Chi phí trọn gói về kho (Landed Cost)

* **(a) Trực giác:** giá trên hóa đơn của nhà cung cấp chỉ là **vé vào cửa**. Trước khi hàng nằm trong kho của bạn, nó còn phải "trả phí" ở nhiều cổng: tàu/máy bay, bảo hiểm, hải quan, ngân hàng, và cả phần hao hụt trên đường — mỗi cổng cộng thêm một lớp giá.
* **(b) Quy tắc ngón tay:** *"Giá trên hóa đơn không phải giá bạn trả để có hàng trong kho. Cộng hết các cổng trước khi so với giá nội địa."*
* **(c) Công thức:**
  ```
  Landed Cost = (Giá FOB × Tỷ giá) + Vận chuyển + Bảo hiểm + Thuế nhập khẩu + Phí hải quan + Phí ngân hàng + Hao hụt vận chuyển
  ```
* **Microcopy tooltip:**
  > **Chi phí trọn gói về kho (Landed Cost)**
  > Lô cà phê hạt từ Nhật có giá hóa đơn {fob_vnd} đồng, nhưng sau vận chuyển, bảo hiểm, thuế và phí hải quan, chi phí thật về kho của bạn là **{landed_cost} đồng/kg** — cao hơn hóa đơn {landed_markup}%. So với nguồn nội địa giá {domestic_price} đồng/kg, {cheaper_source} đang rẻ hơn.

---

#### KN-34. Hợp đồng kỳ hạn (Forward Contract)

* **(a) Trực giác:** giống **đặt cọc giữ giá** một món hàng cho ngày giao tương lai, bất kể giá chợ lên hay xuống sau đó. Bạn biết chắc số tiền phải trả từ hôm nay, đổi lại bạn mất quyền hưởng lợi nếu giá chợ đi xuống.
* **(b) Quy tắc ngón tay:** *"Chốt tỷ giá hôm nay cho một khoản phải trả tương lai. Bạn hết lo nếu tỷ giá tăng, nhưng cũng hết được lợi nếu tỷ giá giảm."*
* **(c) Công thức:**
  ```
  Số tiền phải trả (đã chốt) = Số ngoại tệ × Tỷ giá kỳ hạn đã ký
  (không đổi theo tỷ giá spot thực tế tại ngày thanh toán)
  ```
* **Microcopy tooltip:**
  > **Hợp đồng kỳ hạn (Forward Contract)**
  > Bạn có thể chốt tỷ giá {forward_rate} VND/JPY ngay hôm nay cho lô hàng trả sau 30 ngày, trả một khoản phí nhỏ. Nếu tỷ giá thật lúc đó cao hơn, bạn **đã tránh được** phần chênh. Nhưng nếu tỷ giá thật thấp hơn, bạn **vẫn phải trả theo mức đã chốt** — phòng hộ không miễn phí, nó đổi sự chắc chắn lấy cơ hội.

---

#### KN-35. Phòng hộ tự nhiên (Natural Hedge)

* **(a) Trực giác:** doanh thu và chi phí cùng "chảy" bằng một loại tiền, như hai vòi nước cùng áp lực đối trọng nhau — tỷ giá tăng làm chi phí nặng hơn, nhưng doanh thu cũng nặng hơn tương ứng, không cần van điều chỉnh ở giữa.
* **(b) Quy tắc ngón tay:** *"Nếu tiền vào và tiền ra của bạn cùng một loại ngoại tệ, biến động tỷ giá tự triệt tiêu một phần — đây là cách phòng hộ không mất phí."*
* **(c) Công thức / cách đo:**
  ```
  Mức phòng hộ tự nhiên ≈ min(Tỷ trọng doanh thu bằng ngoại tệ X, Tỷ trọng chi phí bằng ngoại tệ X)
  ```
* **Microcopy tooltip:**
  > **Phòng hộ tự nhiên (Natural Hedge)**
  > Bạn nhập nguyên liệu bằng JPY, và {tourist_pct}% khách của bạn cũng trả bằng JPY (khách Nhật ở khu du lịch). Phần doanh thu JPY đó **tự bù** cho phần chi phí JPY — bạn chỉ còn rủi ro trên phần chênh, khoảng {net_exposure} JPY, không phải toàn bộ 2.000.000 JPY. Đây là phòng hộ tốt nhất: nó nằm trong cấu trúc kinh doanh, không phải một sản phẩm tài chính phải mua.

---

#### KN-36. Rủi ro vay bằng ngoại tệ (Foreign-Currency Borrowing Risk)

* **(a) Trực giác:** vay rẻ bằng ngoại tệ giống **mượn một món đồ nhẹ** nhưng nó có thể "phình to" bất ngờ trong tay bạn nếu đồng tiền đó tăng giá — lúc trả lại, nó nặng hơn lúc mượn, dù số lượng đơn vị ngoại tệ không đổi.
* **(b) Quy tắc ngón tay:** *"Lãi suất ngoại tệ rẻ chỉ thật sự rẻ nếu đồng tiền đó không tăng giá nhiều hơn phần bạn tiết kiệm được từ lãi suất."*
* **(c) Công thức:**
  ```
  Chi phí vốn thực (quy theo đồng nội tệ) ≈ Lãi suất vay ngoại tệ + % mất giá dự kiến của đồng nội tệ so với đồng vay
  So sánh kết quả này với lãi suất vay nội địa trước khi quyết định
  ```
* **Microcopy tooltip:**
  > **Rủi ro vay bằng ngoại tệ**
  > Vay JPY có lãi {jpy_rate}%/năm, trong khi vay VND có lãi {vnd_rate}%/năm — JPY nhìn rẻ hơn {rate_gap} điểm phần trăm. Nhưng nếu JPY tăng giá {fx_move}% trong năm vay, khoản vay "rẻ" của bạn **quy ra VND đắt hơn** vay nội địa. Bạn có nguồn thu bằng JPY để trả khoản này không, hay toàn bộ doanh thu của bạn là VND?

---

### 25.4. Thứ tự mở khóa theo mốc M2–M6 (không dạy forward contract ở tháng 1)

Nguyên tắc giống §17.2 (hợp đồng): **mỗi mốc thêm đúng một loại phức tạp mới**, không gộp.

| Mốc | Khái niệm mở (KN) | Vì sao đúng lúc này | Điều kiện tiên quyết |
| :--- | :--- | :--- | :--- |
| **M2** | *(chưa mở khái niệm tỷ giá nào)* — chỉ 1 quán, 1 quốc gia, 1 tiền tệ chức năng. Báo cáo bắt đầu hiện **song song** tiền tệ chức năng và USD, nhưng không giải thích vì sao hai số khác nhau — để lại một "khoảng trống nhận thức" hữu ích cho M3 | DEC-021/026 của Brief #02 yêu cầu trình bày song song từ sớm; nhưng dạy tỷ giá khi chưa có giao dịch ngoại tệ thật là dạy trên giấy — vi phạm nguyên lý §0.3 | — |
| **M3** | **KN-31** (Realized FX G/L), **KN-33** (Landed Cost) | Thị trường thứ hai (Nhật Bản) và nhập khẩu cơ bản mở ở M3 (bảng §9 Brief #02) — đây là lần đầu người chơi có giao dịch ngoại tệ **thật**, nên dạy đúng lúc va vào | Đã có LO-08 (DIO/DSO/DPO) và KN-03…05 — Landed Cost là CCC/DIO phiên bản xuyên biên giới |
| **M4** | **KN-32** (Unrealized FX G/L), **KN-34** (Forward Contract) | M4 mở đánh giá lại cuối kỳ và hợp đồng kỳ hạn theo đúng lịch của Brief #02 §9. Đây là lúc đủ: người chơi đã quen KN-31 một tháng, có nền để phân biệt "đã thực hiện" vs "chưa thực hiện" | KN-31 đã mở ≥ 1 kỳ; CC-07 (Chứng nhận Đàm phán, §8.4) vì forward là một dạng hợp đồng |
| **M5** | **KN-35** (Natural Hedge, dạy tường minh) | M5 mở khách du lịch trả ngoại tệ và báo cáo hợp nhất — lần đầu người chơi có **cả doanh thu và chi phí** cùng ngoại tệ, nên khái niệm phòng hộ tự nhiên mới có dữ liệu thật để minh họa | KN-31, KN-32, KN-34 đã mở |
| **M6** | **KN-36** (Rủi ro vay ngoại tệ) | Đặt ở mốc muộn nhất có chủ đích: đây là khái niệm **dễ hiểu sai nhất** (lãi suất thấp = tốt) và cần người chơi đã thấy đủ biến động tỷ giá thật (từ M3–M5) để không tin vào con số lãi suất một mình | Đã trải qua ≥ 1 kỳ có lãi/lỗ tỷ giá (đã hoặc chưa thực hiện) ≥ 10% lợi nhuận kỳ đó |

> **Luật cứng (tương tự §17.2):** không hiển thị bất kỳ màn hình "Hợp đồng kỳ hạn" nào trước M4, kể cả ở dạng khóa có nhìn thấy — nếu người chơi thấy một công cụ bị khóa mà không hiểu vì sao nó tồn tại, nó trở thành tải ngoại lai (§7.1) thay vì động lực học tập.

### 25.5. Cảnh báo quá tải nhận thức: ba tầng phức tạp chồng lên nhau

Đây là rủi ro giáo dục lớn nhất của toàn bộ Brief #02. Ba tầng phức tạp được thêm **đồng thời** vào kiến trúc nếu không có kỷ luật giãn thời gian:

| Tầng | Đã có từ | Độ phức tạp | Nếu chồng cả 3 cùng lúc |
| :--- | :--- | :--- | :--- |
| 1. Đa người chơi (Brief #01) | v0.2, §15 | Người khác là nguồn biến cố; cần đọc tín hiệu xã hội | |
| 2. Đa tiền tệ & tỷ giá (Brief #02) | v0.3, §25 | 3 lớp tiền tệ, biến động theo thời gian, landed cost | |
| 3. Hợp đồng (Brief #01, mở rộng ở §17) | v0.2, §17 | 6 bậc, 18 điều khoản bẫy, đàm phán đa biến | **Một hợp đồng nhập khẩu xuyên biên giới với người chơi khác là cả 3 tầng cùng lúc: đọc hợp đồng (tầng 3) + hiểu rủi ro đối tác (tầng 1) + hiểu rủi ro tỷ giá (tầng 2) trong MỘT quyết định.** Đây vượt xa trần "không quá 2 khái niệm mới/tuần" ở §7.2/Mục kiểm tra #6. |

**Cách giãn ra theo thời gian — bắt buộc, không phải đề xuất:**

| Giai đoạn | Những gì người chơi CHẠM | Những gì CHƯA chạm |
| :--- | :--- | :--- |
| **Tháng 1–2 (M1–M2)** | 1 quán, 1 quốc gia, 1 tiền tệ nội địa. Thế giới chia sẻ đã có người chơi khác (Brief #01), nhưng **mọi giao dịch với họ cùng một tiền tệ** | Không chạm tiền tệ nước ngoài; không chạm nhập khẩu; không chạm forward |
| **Tháng 3 (M3)** | Giao dịch ngoại tệ **đơn giản nhất có thể**: nhập khẩu trực tiếp từ nhà cung cấp NPC (không phải người chơi khác), chỉ Realized FX G/L + Landed Cost | Chưa giao dịch ngoại tệ với **người chơi khác**; chưa có unrealized, chưa có forward |
| **Tháng 4 (M4)** | Vẫn nhập khẩu từ NPC, nhưng thêm unrealized FX G/L và tùy chọn forward. **Lần đầu** có thể có hợp đồng xuyên biên giới với người chơi khác — nhưng hợp đồng đó **chỉ thêm một biến mới (đồng tiền thanh toán)**, không đổi cấu trúc 5 khối đã quen ở §17.3 | Chưa chạm phòng hộ tự nhiên tường minh; chưa chạm vay ngoại tệ |
| **Tháng 5+ (M5–M6)** | Khách du lịch trả ngoại tệ, phòng hộ tự nhiên, báo cáo hợp nhất, vay ngoại tệ — lúc này người chơi đã có đủ nền 2 tầng (đa người chơi + tỷ giá cơ bản) để tầng thứ 3 (hợp đồng phức tạp xuyên biên giới) không làm họ quá tải | |

> **Quy tắc kiểm tra bắt buộc trước khi mở bất kỳ tính năng đa tiền tệ nào cho một người chơi cụ thể:** hệ thống phải xác nhận người chơi đó đã đạt NL-2 (Dòng tiền & Vốn lưu động) ≥ M2 **trước khi** cho họ ký hợp đồng nhập khẩu đầu tiên — nếu người chơi còn chưa hiểu DIO/DSO/DPO bằng một loại tiền, việc dạy Landed Cost (vốn là DIO xuyên biên giới) sẽ chỉ tạo thêm một "wall of numbers" kiểu mới. Đây là một cổng năng lực, dùng đúng khuôn mẫu đã có ở §22 (Bảo vệ người mới).

### 25.6. Post-Mortem mẫu — Nhập khẩu nguyên liệu từ Nhật, lỗ vì tỷ giá

Theo khung chuẩn 6 phần ở §6.2. Số liệu đúng theo ví dụ bút toán ở `00b_brief_da_tien_te.md` Mục 3.3.

> **Xác nhận đã giải quyết (v0.4):** ở Cross-Review Vòng 2, phát hiện sản lượng tham chiếu chung (3.500 ly/tháng) khiến baseline Nhật Bản cũng vượt 100% chi phí/doanh thu (không chỉ Mỹ/EU) đã được gửi Chuyên gia Kinh tế với mức ưu tiên **Cao**. Chuyên gia Kinh tế **đã xử lý xong** trong `01_economic_model_spec.md` v0.4 (công thức sản lượng tham chiếu `Q_ref` riêng theo từng quốc gia, không dùng chung mốc Việt Nam cho Nhật Bản) — đây **không còn là xung đột mở**. %CM 58% dùng làm baseline trong ví dụ Post-Mortem dưới đây đứng vững trên cơ sở `Q_ref` đã hiệu chỉnh riêng cho Nhật Bản.

---

> ## BÁO CÁO GIẢI PHẪU HẬU KIỂM
> ### Nhập khẩu hạt cà phê từ Nhật Bản — Tháng game thứ 4 (ngày 91 → ngày 121)

> ### Phần 1 — Ảnh chụp quán bạn trước khi đặt hàng (ngày 90)
>
> | Chỉ số | Giá trị | Đọc thế nào |
> | :--- | :--- | :--- |
> | Tỷ giá USD/JPY ngày đặt hàng | 150 | Dùng để tính JPY/VND = 169,33 qua USD/VND 25.400 |
> | Giá vốn nội địa tương đương | 345.000.000 VND cho cùng lượng hạt | Phương án thay thế nếu không nhập khẩu |
> | Lãi góp bình quân (%CM) | 58% | Chưa tính tới lô hàng này |
> | Tiền mặt | 410.000.000 VND | |
> | CCC | +6 ngày | DIO 18 + DSO 2 − DPO 14 |
>
> ### Phần 2 — Bạn đã chọn gì, và bạn đã dự đoán gì
>
> * **Ngày 91** — bạn đặt 2.000.000 JPY hạt cà phê từ nhà cung cấp Nhật, thanh toán sau 30 ngày (NET-30), không mua hợp đồng kỳ hạn vì **chưa mở khóa ở tháng game thứ 4 cho quán của bạn** — hợp đồng kỳ hạn chỉ mở từ M4 và bạn vừa chạm mốc này.
> * **Dự đoán của bạn:** chi phí nguyên liệu quy đổi ≈ 338.660.000 VND, rẻ hơn nguồn nội địa 345.000.000 VND khoảng 6.340.000 VND.
> * **Thực tế:** chi phí thật khi trả tiền là **352.780.000 VND** — đắt hơn nguồn nội địa **7.780.000 VND**, ngược hẳn dự đoán.
>
> ### Phần 3 — Thực tế đã xảy ra
>
> **(a) Bảng lợi nhuận — ba bút toán theo thời gian**
>
> | Thời điểm | Bút toán | Số tiền |
> | :--- | :--- | :--- |
> | Ngày 91 (nhận hàng) | Tồn kho nguyên liệu, theo tỷ giá JPY/VND = 169,33 | 338.660.000 VND |
> | Cuối tháng (ngày 120) | **Lỗ tỷ giá chưa thực hiện** — đánh giá lại khoản phải trả 2.000.000 JPY theo tỷ giá cuối kỳ | 14.120.000 VND |
> | Ngày 121 (trả tiền) | Khoản phải trả thành **lỗ tỷ giá đã thực hiện** khi thanh toán thật, tỷ giá JPY/VND = 176,39 | 352.780.000 VND (đã trả) |
> | **Tổng lỗ tỷ giá trong kỳ** | | **14.120.000 VND** |
>
> Giá vốn tồn kho ghi sổ **vẫn là 338.660.000 VND** — không đổi, vì tồn kho là khoản mục phi tiền tệ, chỉ ghi theo tỷ giá ngày nhận hàng (quy tắc ở Mục 3.2 của brief). Khoản lỗ 14.120.000 VND **không nằm trong giá vốn hàng bán, không nằm trong định phí** — nó nằm ở một dòng riêng dưới EBIT mà bảng tính Excel ban đầu của bạn không có.
>
> **(b) Bảng tiền mặt**
>
> | Khoản mục | Số tiền |
> | :--- | :--- |
> | Tiền mặt ngày 90 | 410.000.000 |
> | Chi trả nhà cung cấp Nhật (ngày 121) | −352.780.000 |
> | Thu bán hàng trong kỳ (không đổi so với dự kiến) | +185.000.000 |
> | Chi vận hành khác | −95.000.000 |
> | **Tiền mặt ngày 121** | **146.220.000** |
>
> Lưu ý quan trọng: khoản lỗ tỷ giá **chưa thực hiện** (14.120.000 VND ghi ở cuối tháng) **không** làm giảm tiền mặt tại thời điểm ghi nhận — nó chỉ làm giảm lợi nhuận trên báo cáo. Tiền mặt chỉ thực sự giảm khi bạn trả tiền thật ở ngày 121.
>
> ### Phần 4 — Điểm quyết định gốc
>
> **Chuỗi nhân quả:**
>
> `Ngày 91: đặt hàng JPY, không mua forward vì mới mở khóa tính năng` → `30 ngày trôi qua, JPY tăng giá so với VND (USD/JPY từ 150 xuống 144 nghĩa là JPY mạnh lên)` → `Tỷ giá JPY/VND tăng từ 169,33 lên 176,39 (+4,2%)` → `Khoản phải trả tăng thêm 14.120.000 VND, không liên quan gì đến việc bạn bán được bao nhiêu cà phê` → `Chi phí nhập khẩu thật (352.780.000) vượt chi phí nội địa thay thế (345.000.000)`
>
> | Ngoại sinh (ngoài tầm bạn) | Nội sinh (do quyết định của bạn) |
> | :--- | :--- |
> | JPY tăng giá 4,2% trong 30 ngày — biến động tỷ giá thật, không ai kiểm soát được (**100% của khoản lỗ 14.120.000**) | Chọn NET-30 (trả sau 30 ngày) thay vì trả ngay khi nhận hàng — kéo dài thời gian phơi nhiễm rủi ro tỷ giá (**yếu tố làm khoản lỗ có thể xảy ra, không làm ra con số cụ thể**) |
> | | Không có nguồn thu bằng JPY để bù trừ (chưa có khách Nhật) — không phải lỗi, vì phòng hộ tự nhiên chưa mở khóa ở M4 |
>
> **Điểm quyết định gốc: ngày 91, lúc đặt hàng.** Vào thời điểm đó, hợp đồng kỳ hạn **chưa tồn tại như một lựa chọn** cho bạn (đúng theo lộ trình mở khóa ở §25.4) — nên đây **không phải** một lỗi quyết định, mà là một **bài học về việc "không làm gì" cũng có một cái giá**, đúng như nguyên tắc ở Mục 4.1 của brief: *rủi ro có cái giá của nó*.
>
> ### Phần 5 — Nếu bạn làm khác
>
> | Nhánh | Hành động tại ngày 91 | Chi phí nhập khẩu thật | So với nội địa (345.000.000) |
> | :--- | :--- | :--- | :--- |
> | **Thực tế (A)** | Đặt hàng, trả NET-30, không phòng hộ (vì chưa mở khóa) | 352.780.000 | **+7.780.000 (đắt hơn)** |
> | **Phản thực 1 — Mua nội địa** | Không nhập khẩu, mua nguồn trong nước | 345.000.000 | 0 (mức so sánh) |
> | **Phản thực 2 — Trả ngay khi nhận hàng** | Trả 2.000.000 JPY ngay ngày 91 theo tỷ giá 169,33, không chờ 30 ngày | 338.660.000 | **−6.340.000 (rẻ hơn 6.340.000)** |
>
> Bài học trung tâm: **Phản thực 2 không phải là một "công cụ tài chính" mà là một lựa chọn đàm phán đơn giản** (trả sớm đổi lấy ít rủi ro tỷ giá hơn) — nhưng bạn cần tiền mặt sẵn để trả sớm, đổi lại bạn mất đi 30 ngày "vốn miễn phí" mà NET-30 mang lại (giống DPO ở KN-05). Đây chính là **đánh đổi giữa rủi ro tỷ giá và chi phí vốn** đã nêu ở Mục 4.1 của brief — không có phương án nào miễn phí.
>
> ### Phần 6 — Một việc làm trong 7 ngày tới
>
> * **Việc cần làm:** với lô nhập khẩu tiếp theo, mở Thẻ "Chọn cách phòng hộ" (mở từ M4) và so sánh chi phí kỳ vọng của NET-30 không phòng hộ với chi phí một hợp đồng kỳ hạn, bằng số của chính quán bạn.
> * **Khái niệm vừa mở khóa:** *Lãi/lỗ tỷ giá chưa thực hiện* và *Chi phí trọn gói về kho (Landed Cost)*.
> * **Nhớ lấy một câu:** **"Giá vốn trên sổ không đổi, nhưng tiền bạn phải chi ra có thể đổi — tỷ giá là một chi phí vô hình cho đến ngày bạn trả tiền thật."**
> * *Mô hình này giả định: (1) tỷ giá JPY/VND trong ví dụ đi theo một chiều trong 30 ngày — thực tế có thể dao động cả hai chiều trong kỳ; (2) không có phí chuyển tiền quốc tế — Chuyên gia Kinh tế cần xác nhận mức phí này có đáng đưa vào Landed Cost hay bỏ qua vì quá nhỏ.*

---

### 25.7. Rubric năng lực mới — NL-10: Quản trị rủi ro tỷ giá

Theo đúng khung 4 mức ở §8.2 (M1 Mới tập — M2 Biết làm — M3 Thành thạo — M4 Chuyên gia).

| Mức | Mô tả hành vi quan sát được trong game | Bằng chứng định lượng |
| :--- | :--- | :--- |
| **M1 Mới tập** | Nhầm lẫn giá vốn ghi sổ với tiền mặt phải chi; ngạc nhiên khi lợi nhuận giảm dù bán hàng bình thường; không mở Thẻ "Ba lớp rủi ro tỷ giá" | Mở tooltip FX G/L < 30% số lần có khoản mục ngoại tệ; ≥ 1 lần hỏi "vì sao lợi nhuận giảm" ngay sau khi có biến động tỷ giá đã được cảnh báo trước |
| **M2 Biết làm** | Phân biệt được lãi/lỗ đã thực hiện và chưa thực hiện khi được nhắc; tính đúng Landed Cost cơ bản | Tính đúng Landed Cost sai số ≤ 10%; xếp đúng ≥ 4/6 tình huống vào đúng lớp rủi ro (LO-63) |
| **M3 Thành thạo** | Chủ động so sánh chi phí phòng hộ tự nhiên, forward, và không làm gì trước khi ký nhập khẩu; từ chối vay ngoại tệ không có nguồn thu cùng loại tiền | Chọn phương án phòng hộ tối ưu (chi phí kỳ vọng thấp nhất) ≥ 2/3 quyết định; không có khoản vay ngoại tệ không khớp nguồn thu trong 2 kỳ liên tiếp |
| **M4 Chuyên gia** | Thiết kế được cấu trúc kinh doanh có phòng hộ tự nhiên tích hợp (ví dụ chủ động tìm khách hàng cùng loại ngoại tệ với chi phí nhập khẩu); đọc đúng Trust Score của hợp đồng xuyên biên giới khi đồng tiền thanh toán là điều khoản đàm phán | ≥ 1 lần chủ động thương lượng đồng tiền thanh toán có lợi cho mình trong hợp đồng xuyên biên giới (gắn với T-24, §24.1); giữ net exposure ngoại tệ ≤ 20% doanh thu quy đổi trong ≥ 2 tháng liên tiếp qua ít nhất 1 cú sốc tỷ giá ≥ 5% |

> **Liên kết với RISK-M11 của brief:** NL-10 **không** đo khả năng kiếm lời từ đầu cơ tỷ giá — đo đúng một thứ: *quản trị* rủi ro gắn với nghĩa vụ thương mại thật. Một người chơi mở vị thế ngoại tệ không gắn với hợp đồng nhập khẩu hay nợ ngoại tệ thật sẽ bị hệ thống giới hạn theo Mục 7 của brief (RISK-M11), và hành vi đó **không được tính là bằng chứng M3/M4** dù có lời.

---

## 26. THIẾT KẾ SONG NGỮ VI/EN (tích hợp Brief #03)

> Tài liệu nguồn ràng buộc: `00c_brief_ngon_ngu.md` v1.0, Mục 6 — yêu cầu cho Giảng viên. Phần này không thiết kế lớp i18n kỹ thuật (thuộc Tech Lead, DEC-033/034) — chỉ thiết kế **nội dung sư phạm song ngữ** và quản lý nợ dịch thuật.

### 26.1. Nguyên tắc: tương đương sư phạm, không phải dịch máy

Toàn bộ microcopy, tooltip, mini-lecture và Post-Mortem ở §5, §6, §16–§21, §25 được viết bằng tiếng Việt với văn phong cụ thể: ẩn dụ Việt Nam (hũ tiền thuê nhà, cái ô che mưa, băng chuyền tiền), câu ngắn, số liệu nhúng. Bản tiếng Anh **không dịch từng chữ** — phải giữ đúng **ba lớp giải thích** (§5.1) và **tác dụng sư phạm** của ẩn dụ, nhưng được phép đổi ẩn dụ nếu bản dịch nghĩa đen không tự nhiên trong tiếng Anh kinh doanh.

Quy tắc viết cặp song ngữ cho mọi đơn vị nội dung mới từ nay: **mỗi khái niệm/tooltip/dòng Post-Mortem là một key** (theo DEC-033 của Tech Lead) với 2 giá trị — `vi` viết trước (vì mô hình kinh tế và ví dụ hiện có đều gốc Việt Nam), `en` viết ngay sau khi nội dung `vi` đã ổn định qua ít nhất 1 vòng phản biện nội bộ (tránh dịch một nội dung còn phải sửa lại).

### 26.2. Năm mẫu song ngữ chuẩn

Dưới đây là mẫu áp dụng cho toàn bộ phần còn lại của tài liệu. Số liệu trong `{...}` **giữ nguyên dạng placeholder** ở cả hai ngôn ngữ — chỉ câu diễn giải đổi ngôn ngữ (DEC-034).

**1. Khái niệm cốt lõi — KN-01 Lãi góp (CM), từ §5:**

| vi | en |
| :--- | :--- |
| *"Mỗi ly bạn bán đóng góp {CM} đồng vào việc trả tiền thuê nhà và lương cứng. Lấy giá khách thực trả trừ mọi chi phí chỉ phát sinh khi có đơn — phần còn lại là lãi góp. Hiện tại món này đóng góp {CM} đồng ({%CM}), quán bạn cần {BEP_qty} ly/tháng để hòa vốn."* | *"Every cup you sell puts {CM} toward rent and fixed wages. Take what the customer actually pays, subtract everything that only happens because of this one order — what's left is your Contribution Margin (CM). This item currently contributes {CM} ({%CM}), and your shop needs {BEP_qty} cups/month to break even."* |

**2. Post-Mortem — câu kết luận của Ví dụ hoàn chỉnh 1, §6.5:**

| vi | en |
| :--- | :--- |
| *"Nếu lãi góp âm, bán càng nhiều lỗ càng nhanh."* | *"When your Contribution Margin (CM) is negative, selling more just means losing faster."* |

**3. Cảnh báo hợp đồng rủi ro — TRAP-01, §17.5:**

| vi | en |
| :--- | :--- |
| *"Hợp đồng ghi phí {commission_pct}% tính trên giá niêm yết, không phải giá khách thực trả. Nếu bạn giảm giá {discount_pct}% như kế hoạch, mỗi ly thu về {net_price} đồng nhưng vẫn trả {commission_amount} đồng phí — lãi góp của bạn thành {cm_result} đồng/ly. [...] Bạn nghĩ mức giảm giá tối đa nào vẫn giữ được lãi góp dương?"* | *"The contract charges {commission_pct}% commission on the **listed** price, not what the customer actually pays. If you run your planned {discount_pct}% discount, each cup nets you {net_price} but you still owe {commission_amount} in fees — your CM becomes {cm_result}/cup. [...] What's the deepest discount you could run and still keep a positive CM?"* |

**4. Onboarding — sự cố máy pha hỏng, §7.5:**

| vi | en |
| :--- | :--- |
| *"Bạn vừa mất 1.280.000 đồng lãi góp — bằng 7% tiền thuê tháng này."* | *"You just lost 1,280,000 VND in contribution margin — that's 7% of this month's rent."* — số tiền và đơn vị tiền tệ **không đổi** theo ngôn ngữ UI (xem §26.5); chỉ câu diễn giải đổi ngôn ngữ. |

**5. Rubric / chứng chỉ — lời NPC trao chứng nhận Cash Steward, §8.4:**

| vi | en |
| :--- | :--- |
| *"Ba tháng liền bạn giữ chu kỳ tiền mặt âm 4 ngày và vượt qua cú cắt công nợ mà không cần vay. Cái này không phải may."* | *"Three months running your Cash Conversion Cycle (CCC) stayed at minus 4 days, and you survived a supplier credit cut without borrowing. That wasn't luck."* |

### 26.3. Quy tắc thuật ngữ viết tắt (xác nhận DEC-035)

**Xác nhận:** các thuật ngữ viết tắt sau giữ nguyên dạng tiếng Anh ở cả hai locale `vi-VN` và `en-US`, **chỉ câu diễn giải xung quanh đổi ngôn ngữ**: `CM`, `BEP`, `CCC`, `DIO`, `DSO`, `DPO`, `FCF`, `OCF`, `CAC`, `LTV`, `DOL`, `ROIC`, `WACC`, `EP` (Economic Profit), `OC` (Opportunity Cost), `AOV`, `BATNA`, `ZOPA`, `CapEx`, `AR`/`AP`. Lý do đã nêu ở DEC-035: đây là chuẩn ngành thật, và mục tiêu của game là người học dùng được thuật ngữ này **ngoài game**, bằng tiếng Anh, bất kể họ chơi bằng ngôn ngữ nào.

Hệ quả cho các ví dụ ở mẫu 1–5 phía trên: trong bản tiếng Việt, cụm *"lãi góp (CM)"* nêu đủ hai dạng khi khái niệm xuất hiện lần đầu trong một màn hình; các lần sau trong cùng màn hình chỉ cần `CM`. Bản tiếng Anh dùng *"Contribution Margin (CM)"* ở lần đầu, sau đó `CM`. Quy tắc này áp dụng cho mọi khái niệm mới ở §25 (ví dụ: không dịch "FX G/L", chỉ dịch câu diễn giải xung quanh nó).

### 26.4. Danh sách nợ dịch thuật (Translation Debt List)

#### 26.4.1. Cam kết dịch thuật trước M2 (xếp hạng cứng, v0.4 — thay cho "ưu tiên mơ hồ" cũ)

**Đây là thứ tự dịch, không phải mức độ quan trọng ngang nhau.** Chốt tại Cross-Review Vòng 2 (Mục 5), thay cho cách ghi "Cao/Trung bình/Thấp" không phân biệt được việc nào làm trước ở bảng cũ. Mốc M2 của Tech Lead (§18 tài liệu kiến trúc) yêu cầu cứng: *"100% UI tĩnh + quy tắc nghiệp vụ có cả 2 bản; sửa `PostMortemSystem` theo §15.5 trước khi viết nội dung Post-Mortem tiếng Anh."* 5 khối dưới đây là **cam kết cứng phải xong trước M2** — các khối còn lại trong bảng §26.4.2 được phép trễ mà không chặn mốc.

| # | Khối | Vị trí | Vì sao đứng ở vị trí này |
| :-- | :--- | :--- | :--- |
| **1** | Onboarding 30 phút đầu | §7.5 | Chặn M0, không phải M2 — màn hình MỌI người chơi gặp trước tiên, kể cả bản demo nội bộ sớm nhất. Không có bản en-US ở đây thì không thể test hot-swap locale (DEC-032) từ M0. |
| **2** | 17 khái niệm cốt lõi + microcopy | §5 | Từ vựng gốc mà mọi nội dung khác (Post-Mortem, hợp đồng, rubric) tái sử dụng tên khái niệm. Dịch sau cùng sẽ phải sửa ngược lại toàn bộ các khối khác đã dịch trước nó. |
| **3** | Khung Post-Mortem 6 phần (+ khuôn mẫu PostMortemRM/FormulaStepRM ở §6.2bis) và 2 Ví dụ hoàn chỉnh (Kịch bản 1, Kịch bản 4) | §6 | M2 của Tech Lead **nêu tên module này rõ ràng** là điều kiện ra mốc. Nội dung giáo dục quan trọng nhất của game — không thể hoãn. |
| **4** | 19 điều khoản bẫy (gồm TRAP-19 mới) + 5 cảnh báo đỏ (gồm cảnh báo xuyên locale) | §17.4–17.5 | **Đẩy sớm hơn mốc M3 đã ghi ở bảng cũ** — Contract Engine (M-37) đã sống từ M1, một người chơi en-US có thể ký hợp đồng thật từ rất sớm mà không có cảnh báo bẫy bằng tiếng Anh là rủi ro tài chính thật trong game, không chỉ rủi ro UX. |
| **5** | 10 bài kiểm tra ẩn (SA-01…SA-10) | §8.5 | Cần có trước khi M2 bắt đầu playtest mở rộng, để dữ liệu năng lực của cohort tiếng Anh và tiếng Việt **so sánh được** từ lần đo đầu tiên — nếu để sau, mọi so sánh M2 sẽ lệch vì 2 cohort được đo bằng công cụ khác nhau. |

**Dứt khoát đẩy SAU M2** (xem bảng đầy đủ §26.4.2): 9 chứng chỉ trong game, 13 khái niệm thế giới chia sẻ, 2 Post-Mortem tương tác, 6 khái niệm rủi ro tỷ giá + Post-Mortem nhập khẩu, rubric 10 nhóm năng lực.

Trách nhiệm đi kèm: Điều phối dự án chốt 5 khối trên là cam kết cứng trước M2; BA thêm "có bản en-US cho khối 1–5" vào Definition of Done của M2 (§9.2 backlog); Tech Lead không build UI cho khối nào trong 5 khối trên bằng chuỗi cứng dù bản tiếng Anh chưa có — dùng fallback locale (BR-027).

#### 26.4.2. Danh sách đầy đủ (nhật ký tiến độ dịch)

| Khối nội dung | Vị trí | Số lượng đơn vị | Trạng thái | Ưu tiên dịch |
| :--- | :--- | :--- | :--- | :--- |
| 17 khái niệm cốt lõi + microcopy | §5 | 17 tooltip × 3 lớp | Đã có mẫu cho KN-01 (§26.2.1); **16 còn nợ** | **Cứng — hạng #2 trước M2** (§26.4.1), vì đây là microcopy xuất hiện nhiều nhất trong game |
| Khung Post-Mortem 6 phần + 3 ví dụ hoàn chỉnh | §6 | 2 ví dụ hoàn chỉnh + 1 mẫu thành công, ~40 dòng diễn giải | Đã có mẫu 1 câu kết luận (§26.2.2); **toàn bộ phần còn nợ** | **Cứng — hạng #3 trước M2** (§26.4.1) theo yêu cầu kỹ thuật D-1…D-7/§12, template phải tham số hóa theo locale ngay từ đầu, không ghép chuỗi cứng |
| 19 điều khoản bẫy (Trap Clause Library, gồm TRAP-19) + 5 cảnh báo đỏ viết sẵn | §17.4–17.5 | 19 mô tả bẫy + 5 microcopy cảnh báo | Đã có mẫu TRAP-01 (§26.2.3); **18 bẫy + 4 cảnh báo còn nợ** | **Cứng — hạng #4 trước M2** (§26.4.1) — đẩy sớm hơn mốc M3 cũ |
| Onboarding 30 phút đầu | §7.5 | ~9 dòng microcopy theo mốc thời gian | Đã có mẫu 1 dòng (§26.2.4); **8 dòng còn nợ** | **Cứng — hạng #1 trước M2** (§26.4.1), M0, màn hình mọi người chơi gặp đầu tiên, DEC-032 yêu cầu hot-swap ngay cả ở đây |
| 10 bài kiểm tra ẩn (Stealth Assessment SA-01…SA-10) | §8.5 | 10 microcopy | Chưa dịch | **Cứng — hạng #5 trước M2** (§26.4.1) |
| 9 chứng chỉ trong game + lời NPC trao chứng chỉ | §8.4 | 9 mô tả + 1 mẫu lời trao | Đã có mẫu Cash Steward (§26.2.5); **8 còn nợ** | Sau M2 — M2–M3, không chặn gameplay |
| 13 khái niệm mới của thế giới chia sẻ (KN-18…30) | §15 | 13 tooltip 3 lớp | Chưa dịch | Sau M2 — M3–M4, theo đúng lịch "hoàn thiện bản tiếng Anh cho microcopy giáo dục" ở Mục 8 của brief 00c |
| 2 Post-Mortem tương tác (bị phá giá, góp vốn thua lỗ) | §19 | 2 ví dụ hoàn chỉnh | Chưa dịch | Sau M2 — M4 |
| 6 khái niệm mới rủi ro tỷ giá (KN-31…36) + 1 Post-Mortem nhập khẩu | §25 | 6 tooltip + 1 ví dụ hoàn chỉnh | **Chưa dịch — mới viết ở v0.3** | Sau M2 ở M1–M2 (chưa mở khóa), **cao từ M3** khi KN-31/33 mở khóa thật cho người chơi |
| Rubric 10 nhóm năng lực (NL-1…10), mô tả hành vi + bằng chứng | §8.2, §16.9, §25.7 | 10 nhóm × 4 mức | Chưa dịch | Sau M2 — chỉ hiển thị cho người chơi chủ động mở "Sổ tay Chủ quán"; không chặn gameplay |

> **Quy tắc cập nhật danh sách này:** mỗi khi một mục được dịch, chuyển trạng thái thành "Đã dịch — v{số phiên bản}" và **không xóa dòng khỏi bảng** — bảng này là nhật ký tiến độ dịch, không chỉ một checklist còn-thiếu.

### 26.5. Ngôn ngữ UI độc lập với quốc gia kinh doanh — hệ quả sư phạm

**Xác nhận (theo DEC-031):** một người chơi chọn quốc gia kinh doanh là Nhật Bản (tiền tệ chức năng JPY) vẫn có thể đọc toàn bộ giao diện, tooltip và Post-Mortem bằng **tiếng Việt**, và ngược lại một người chơi kinh doanh ở Việt Nam có thể đọc bằng **tiếng Anh**. Hai hệ thống — ngôn ngữ hiển thị (locale) và tiền tệ chức năng (Brief #02) — độc lập hoàn toàn.

Hệ quả sư phạm cần lưu ý:
1. **Số liệu trong microcopy không đổi theo ngôn ngữ, chỉ đổi theo tiền tệ chức năng** (DEC-034). Ví dụ: một người chơi kinh doanh ở Nhật đọc tiếng Việt vẫn thấy *"Mỗi ly bạn bán đóng góp 320 JPY..."* — số và mã tiền tệ (JPY) giữ nguyên, chỉ câu chữ là tiếng Việt. Đây là điểm dễ nhầm nhất khi viết bản dịch: **không được** tự động quy đổi số liệu trong tooltip sang VND chỉ vì đang hiển thị tiếng Việt.
2. **Ẩn dụ văn hóa trong microcopy (ví dụ "cái ô che mưa" cho DPO, số liệu giá cà phê Việt Nam trong ví dụ SA-09) không cần đổi theo quốc gia kinh doanh của người chơi** — ẩn dụ gắn với *ngôn ngữ hiển thị*, không gắn với quốc gia trong game. Một người chơi kinh doanh ở Nhật nhưng đọc tiếng Việt vẫn nên thấy ẩn dụ Việt Nam, vì ẩn dụ đó phục vụ trực giác của người đọc tiếng Việt, không phục vụ việc mô tả nước Nhật.
3. **Rủi ro cần cảnh báo Tech Lead/BA:** nếu một Post-Mortem ghép sai — lấy số liệu tiền tệ chức năng của một quốc gia nhưng dùng template microcopy viết cho quốc gia khác (ví dụ câu ví dụ nhắc "tiệm cà phê trong hẻm" cho một quán ở khu thương mại Tokyo) — bài học về *số* vẫn đúng nhưng *ẩn dụ* gây lạc đề nhận thức. Template Post-Mortem (DEC-033) nên tách rõ phần **số liệu tham số hóa** (luôn đúng ngữ cảnh) và phần **ẩn dụ minh họa** (nên trung lập quốc gia hoặc có 1–2 biến thể theo tiền tệ chức năng, không phải theo locale).

---

## 27. GIÁO DỤC XÂY DỰNG TÍN DỤNG & NHỊP THỜI GIAN MỚI (tích hợp Brief #04)

> Tài liệu nguồn ràng buộc: `00d_brief_von_va_thoi_gian.md` v1.0, Mục 4 — nhiệm vụ Giảng viên. Phần này không lặp lại công thức `CreditScore`/hạn mức/LTV (thuộc Chuyên gia Kinh tế, xem DEC-052…055 và nhiệm vụ gửi ở §27.8 dưới đây), chỉ thiết kế phần **dạy** và phần **đánh giá lại tải nhận thức/áp lực thời gian** do DEC-050…060 tạo ra.

### 27.1. Vì sao "xây dựng tín dụng" là một mục tiêu học tập riêng, không phải một tham số khó hơn

Kịch bản gốc coi vay ngân hàng là một **công cụ tài trợ** có sẵn ngay ngày 0. Brief #04 (DEC-050/051) biến nó thành một **phần thưởng phải kiếm được** — và đây là một bài học hoàn toàn khác về bản chất: *uy tín tín dụng không phải một chỉ số xã hội trang trí, nó là một loại tài sản tài chính thật, có giá quy đổi bằng tiền* (chi phí vốn thấp hơn, kỳ hạn dài hơn, hạn mức lớn hơn). Ba điều phải dạy đúng thứ tự, tương tự cách §25.1 đã làm với rủi ro tỷ giá:

1. **Không ai cho người lạ vay tiền** — đây không phải vì ngân hàng NPC "khó", mà vì doanh nghiệp mới không có **dữ liệu lịch sử** để chứng minh rủi ro. Đây là một sự thật ngoài đời, không phải một hình phạt của game.
2. **Có hai con đường độc lập để "có gì đó cho ngân hàng tin"**: xây lịch sử trả nợ đúng hạn (uy tín → vay tín chấp) **hoặc** sở hữu tài sản hữu hình (→ vay thế chấp) — misconception phổ biến nhất sẽ là nghĩ chỉ có một con đường, hoặc nghĩ hai loại vay này "giống nhau, chỉ khác tên".
3. **Vay tín chấp luôn đắt hơn vay thế chấp cùng kỳ hạn, và đây không phải bất công** — rủi ro không có tài sản bảo đảm được bù bằng lãi suất cao hơn (risk premium). Dạy sai điều này sẽ tạo misconception "lãi suất cao = ngân hàng chèn ép", che mất bài học thật: *xây uy tín hoặc tích lũy tài sản là cách duy nhất hợp lý để giảm chi phí vốn, không có đường tắt.*

### 27.2. Mục tiêu học tập mới (LO-69 → LO-72)

| Mã | Phát biểu mục tiêu (động từ đo được) | Bloom | Cơ chế game dạy nó | Cách đo đã học được |
| :--- | :--- | :--- | :--- | :--- |
| **LO-69** | **Giải thích** vì sao một doanh nghiệp mới (ngày 0) không thể vay ngân hàng dù có kế hoạch kinh doanh tốt | Hiểu | Màn Cấu trúc Vốn (Bước 2) hiện lựa chọn vay ngân hàng ở trạng thái **khóa có tooltip**, không ẩn hoàn toàn (DEC-050/051) | Trả đúng ≥ 4/5 câu hỏi "vì sao khóa" trong mini-quiz mở cùng Thẻ "Hành trình Tín dụng" lần đầu |
| **LO-70** | **Phân biệt** vay tín chấp (dựa trên `CreditScore`) và vay thế chấp (dựa trên tài sản + LTV): điều kiện mở, hạn mức, lãi suất, rủi ro khi vỡ nợ | Hiểu | Màn "Hành trình Tín dụng" (Credit Journey, §27.3) hiện song song 2 lộ trình G1/G2 ngay từ ngày 0, dù đang khóa | Xếp đúng ≥ 5/6 tình huống vào đúng loại vay trong mini-game cuối M2 |
| **LO-71** | **Tính** được hạn mức vay tín chấp ước lượng từ `CreditScore` hiện tại của quán mình, và hạn mức vay thế chấp ước lượng từ một tài sản cụ thể bằng LTV | Áp dụng | Thẻ "Ước tính hạn mức" mở cùng mốc M2 (`CreditScore` bắt đầu tích lũy được dù chưa unlock vay) | Tính đúng hạn mức ước lượng sai số ≤ 10% so với công thức thật của Chuyên gia Kinh tế, trong ≥ 2 lần thử |
| **LO-72** | **Đánh giá** được lựa chọn tài trợ đúng ở từng giai đoạn G0/G1/G2 của quán mình (bootstrap, gọi vốn cổ phần, vay ngang hàng ARC-05, vay tín chấp, vay thế chấp) dựa trên chi phí vốn và mức độ cấp thiết | Đánh giá | Thẻ Quyết định tài trợ xuất hiện tại mọi lần Runway < 30 ngày game, liệt kê **tất cả** lựa chọn khả dụng ở giai đoạn hiện tại của quán, không chỉ lựa chọn "dễ thấy nhất" | Khi Runway < 30 ngày, chọn phương án có chi phí vốn kỳ vọng thấp nhất trong số các phương án **khả dụng ở giai đoạn G hiện tại** ≥ 2/3 lần |

> **Vị trí trong khung năng lực:** LO-69…LO-72 bổ sung vào **NL-2 Dòng tiền & Vốn lưu động** (không mở nhóm năng lực mới) — vì "xây dựng tín dụng" về bản chất là một **hệ quả có chủ đích** của quản trị dòng tiền tốt, không phải một năng lực tách biệt. Ràng buộc với §22.3 (Cổng năng lực B1→B2): tiêu chí #2 (NL-2 ≥ M2) từ nay **bao gồm** việc hiểu đúng vì sao vay ngân hàng bị khóa ở G0 — một người chơi đạt NL-2 ≥ M2 mà vẫn tin "mình chỉ chưa tìm thấy nút vay" chưa đạt ngưỡng này.

### 27.3. Ba lớp giải thích cho 4 khái niệm mới (KN-37 → KN-40)

Theo đúng quy ước 3 lớp ở §5.1.

---

#### KN-37. Điểm tín nhiệm (`CreditScore`) như cổng mở khóa vay tín chấp

* **(a) Trực giác:** giống một **cuốn sổ ghi lời hứa** mà người khác (ngân hàng, nhà cung cấp, nhà đầu tư) lật ra đọc trước khi quyết định tin bạn. Mỗi lần bạn trả nợ đúng hạn, trang sổ dày thêm một chút; mỗi lần bạn trễ hạn hoặc vỡ nợ, một trang bị xé.
* **(b) Quy tắc ngón tay:** *"Mỗi kỳ trả đúng hạn là một viên gạch xây uy tín; một lần vỡ nợ có thể đập sập cả tháng gạch đã xây."*
* **(c) Công thức (khung, công thức đầy đủ do Chuyên gia Kinh tế chốt — xem §27.8):**
  ```
  CreditScore = f(Số kỳ trả nợ nhà cung cấp đúng hạn liên tiếp,
                   Số tháng liên tiếp dòng tiền hoạt động dương,
                   Không có vụ vỡ nợ/phá sản trước đó,
                   Tuổi doanh nghiệp ≥ N tháng game)
  Vay tín chấp mở khi CreditScore ≥ Ngưỡng_G1
  ```
* **Microcopy tooltip:**
  > **Điểm tín nhiệm (CreditScore)**
  > Bạn đã trả đúng hạn {on_time_streak} kỳ liên tiếp cho nhà cung cấp, và đã có {positive_cf_months} tháng dòng tiền dương. CreditScore của bạn hiện là {credit_score}/{threshold_g1} — còn {remaining} điểm để mở vay tín chấp. Một lần trễ hạn có thể làm đứt chuỗi này.

---

#### KN-38. Vay tín chấp (Unsecured / `CreditScore`-based Loan)

* **(a) Trực giác:** ngân hàng cho bạn mượn tiền chỉ dựa vào **lời hứa có bằng chứng** (lịch sử trả nợ), không giữ gì của bạn làm "vật tin". Vì không có gì để siết nếu bạn không trả, họ tính giá cao hơn cho rủi ro đó.
* **(b) Quy tắc ngón tay:** *"Không có gì để ngân hàng giữ lại nếu bạn vỡ nợ — nên bạn trả giá cao hơn bằng lãi suất, không phải bằng tài sản."*
* **(c) Công thức:**
  ```
  Hạn mức vay tín chấp = f(CreditScore)   [hàm tăng, có trần — chốt bởi Chuyên gia Kinh tế]
  Lãi suất vay tín chấp = Lãi suất cơ bản + Risk Premium(thiếu tài sản bảo đảm)
  ```
* **Microcopy tooltip:**
  > **Vay tín chấp (Vay không tài sản bảo đảm)**
  > Với CreditScore hiện tại, bạn được vay tối đa {unsecured_limit} đồng, lãi suất {unsecured_rate}%/kỳ — cao hơn vay thế chấp {rate_gap} điểm vì bạn không đưa tài sản nào làm vật bảo đảm. Trễ hạn khoản này sẽ làm CreditScore giảm mạnh hơn trễ hạn nợ nhà cung cấp.

---

#### KN-39. Vay thế chấp (Secured / Collateral-based Loan)

* **(a) Trực giác:** giống **gửi một món đồ giá trị vào tiệm cầm đồ tử tế**: ngân hàng giữ quyền với tài sản của bạn (mặt bằng, thiết bị, cổ phần) như vật bảo đảm. Vì họ có thể lấy lại nếu bạn không trả, họ cho vay nhiều hơn và tính giá rẻ hơn.
* **(b) Quy tắc ngón tay:** *"Có tài sản để ngân hàng giữ lại nếu vỡ nợ → vay được nhiều hơn, rẻ hơn. Nhưng vỡ nợ nghĩa là mất tài sản đó, không chỉ mất uy tín."*
* **(c) Công thức:**
  ```
  Hạn mức vay thế chấp = LTV × Giá trị tài sản thế chấp
  Lãi suất vay thế chấp < Lãi suất vay tín chấp cùng kỳ hạn
  ```
* **Microcopy tooltip:**
  > **Vay thế chấp (Vay có tài sản bảo đảm)**
  > Mặt bằng bạn đang sở hữu định giá {asset_value} đồng. Với LTV {ltv_pct}%, bạn vay tối đa {secured_limit} đồng, lãi suất chỉ {secured_rate}%/kỳ. Nếu vỡ nợ, ngân hàng có quyền thu hồi chính mặt bằng này — đây không phải một khoản vay "an toàn hơn" cho bạn, chỉ an toàn hơn cho ngân hàng.

---

#### KN-40. Tỷ lệ cho vay trên giá trị tài sản (Loan-to-Value — LTV)

* **(a) Trực giác:** ngân hàng không bao giờ cho vay **bằng đúng** giá trị tài sản — họ luôn giữ lại một khoảng đệm, giống việc chỉ cho mượn 70–80% giá trị món đồ cầm cố, phòng khi giá trị món đồ đó giảm trước khi họ bán lại được.
* **(b) Quy tắc ngón tay:** *"Tài sản 1 tỷ không có nghĩa là vay được 1 tỷ — LTV luôn nhỏ hơn 100% để ngân hàng có khoảng đệm nếu phải siết nợ bán lại."*
* **(c) Công thức:**
  ```
  LTV = Hạn mức vay thế chấp / Giá trị tài sản thế chấp
  Hạn mức vay thế chấp = LTV × Giá trị tài sản thế chấp   (LTV < 100%, mức cụ thể do Chuyên gia Kinh tế chốt theo loại tài sản)
  ```
* **Microcopy tooltip:**
  > **Tỷ lệ cho vay trên giá trị tài sản (LTV)**
  > Mặt bằng bạn định giá {asset_value} đồng, nhưng ngân hàng chỉ cho vay tới {ltv_pct}% giá trị đó — tức tối đa {secured_limit} đồng, không phải {asset_value} đồng. Khoảng đệm {buffer_pct}% còn lại là phần ngân hàng giữ để tự bảo vệ nếu phải bán gấp tài sản của bạn.

---

### 27.4. Post-Mortem mẫu — Phá sản ở G0 vì thiếu phao vay ngân hàng

Theo khung chuẩn 6 phần ở §6.2. Đây là ví dụ **thay thế** cho mọi giả định cũ dựa trên "vay nóng 50%" (PHẦN 4.4.1 kịch bản gốc) — tình huống này **phải** xảy ra được trong game vì nó dạy đúng hệ quả của DEC-050/051.

> **Ghi chú tuân thủ §6.2bis:** bản dưới đây viết bằng câu chữ sư phạm thuần để Vòng này xem xét nội dung; khi đưa vào content pipeline, BA/Tech Lead chuyển các nhãn/số liệu sang khóa `PostMortemRM`/`FormulaStepRM` theo đúng khuôn đã chốt ở §6.2bis, tương tự cách đã làm với Post-Mortem nhập khẩu ở §25.6.

---

> ## BÁO CÁO GIẢI PHẪU HẬU KIỂM
> ### Hết tiền ở Giai đoạn G0 — Tháng game thứ 3 (ngày 58 → ngày 86)

> ### Phần 1 — Ảnh chụp quán bạn trước khi khủng hoảng (ngày 58)
>
> | Chỉ số | Giá trị | Đọc thế nào |
> | :--- | :--- | :--- |
> | Vốn khởi điểm (Bootstrap 100%) | 1.000.000.000 VND | Không gọi vốn cổ phần để giữ 100% quyền kiểm soát |
> | Tiền mặt hiện tại | 95.000.000 VND | Đã chi cho mặt bằng, thiết bị, tồn kho ban đầu |
> | %CM | 46% | Thấp hơn trung bình ngành vì giá thuê khu vực cao |
> | CreditScore | 20/60 (ngưỡng G1) | Mới hoạt động 58 ngày game, chưa đủ lịch sử trả nợ để mở vay tín chấp |
> | Tài sản đủ điều kiện thế chấp | Không có | Mặt bằng đang thuê, không mua đứt — G2 chưa khả thi |
> | Runway | 22 ngày game | Dưới ngưỡng cảnh báo đỏ |
>
> ### Phần 2 — Bạn đã chọn gì, và bạn đã dự đoán gì
>
> * **Ngày 58** — Runway báo đỏ. Hệ thống hiện Thẻ Quyết định tài trợ, liệt kê 2 lựa chọn khả dụng ở G0: **gọi thêm cổ phần khẩn cấp** (ARC-02, mất 12% quyền kiểm soát để có 150.000.000 VND) hoặc **vay ngang hàng từ người chơi khác** (ARC-05, lãi suất và điều kiện tự thỏa thuận).
> * **Dự đoán của bạn:** "Mình sẽ cầm cự được đến khi có lô hàng bán hội chợ cuối tháng, lúc đó có tiền về, không cần vay/gọi vốn" — bạn **đóng** Thẻ Quyết định tài trợ không chọn phương án nào.
> * **Thực tế:** lô hàng hội chợ bị dời sang tháng sau do đối tác tổ chức hủy sự kiện (biến cố ngoại sinh) — khoản thu bạn trông chờ không về đúng hạn.
>
> ### Phần 3 — Thực tế đã xảy ra
>
> **(a) Bảng lợi nhuận**
>
> | Khoản mục | Số tiền |
> | :--- | :--- |
> | Doanh thu tháng (thấp hơn dự kiến do thiếu đợt hội chợ) | 68.000.000 |
> | Giá vốn + biến phí | 36.700.000 |
> | Lãi góp (CM) | 31.300.000 |
> | Định phí (thuê, lương, vận hành) | 42.000.000 |
> | **EBIT tháng** | **−10.700.000** |
>
> **(b) Bảng tiền mặt**
>
> | Khoản mục | Số tiền |
> | :--- | :--- |
> | Tiền mặt ngày 58 | 95.000.000 |
> | Thu bán hàng trong kỳ | +68.000.000 |
> | Chi định phí + vận hành | −42.000.000 |
> | Chi trả nhà cung cấp đến hạn (ngày 80) | −110.000.000 |
> | **Tiền mặt ngày 80** | **+11.000.000, nhưng không đủ trả nhà cung cấp đúng hạn** |
> | Hệ quả: vỡ nợ nhà cung cấp lần 1, phí trễ hạn + mất CreditScore | −8.000.000 |
> | Nhà cung cấp ngừng giao hàng công nợ, buộc trả tiền ngay cho lô tiếp theo | Tiền mặt cạn hoàn toàn ngày 86 |
> | **Kết quả** | **Phá sản kỹ thuật ngày 86 — không đủ tiền mặt cho nghĩa vụ đến hạn, không còn phương án tài trợ nào kịp xử lý** |
>
> ### Phần 4 — Điểm quyết định gốc
>
> **Chuỗi nhân quả:**
>
> `Ngày 58: Runway báo đỏ, hệ thống đưa ra 2 lựa chọn tài trợ hợp lệ` → `Bạn bỏ qua cả hai, chờ một khoản thu không chắc chắn` → `Khoản thu không về đúng hạn (biến cố ngoại sinh)` → `Ngày 80: không đủ tiền trả nhà cung cấp đến hạn, không có vay ngân hàng làm phao vì chưa đủ CreditScore và không có tài sản thế chấp (đúng theo DEC-050/051 — đây không phải lỗi hệ thống)` → `Vỡ nợ nhà cung cấp → mất CreditScore → nhà cung cấp siết điều kiện → phá sản ngày 86`
>
> | Ngoại sinh (ngoài tầm bạn) | Nội sinh (do quyết định của bạn) |
> | :--- | :--- |
> | Đối tác hội chợ hủy sự kiện, làm khoản thu trông chờ không về đúng hạn | **Không chọn phương án tài trợ nào trong số 2 phương án đang khả dụng ở Thẻ Quyết định ngày 58** — đây là điểm quyết định gốc, không phải thiếu lựa chọn |
> | Quán chưa đủ 58 ngày hoạt động để có CreditScore mở vay tín chấp — đúng theo thiết kế G0, không phải điều có thể tránh ở giai đoạn này | Không có một khoản "quỹ dự phòng" tối thiểu nào được giữ lại từ đầu, dù Runway đã báo đỏ từ sớm |
>
> **Điểm quyết định gốc: ngày 58, lúc đóng Thẻ Quyết định tài trợ mà không chọn phương án nào.** "Chờ vay nóng ngân hàng" như kịch bản gốc cho phép **không còn là một lựa chọn tồn tại** ở G0 (đúng DEC-051) — lối thoát đúng vào thời điểm đó là **vay ngang hàng từ người chơi khác (ARC-05)** hoặc **gọi thêm cổ phần khẩn cấp ngay khi Runway vừa báo đỏ**, không phải chờ một nguồn cứu trợ không tồn tại trong thế giới game này.
>
> ### Phần 5 — Nếu bạn làm khác
>
> | Nhánh | Hành động tại ngày 58 | Tiền mặt ngày 80 | Kết quả |
> | :--- | :--- | :--- | :--- |
> | **Thực tế (A)** | Không chọn phương án nào, chờ khoản thu không chắc chắn | 11.000.000 | Phá sản ngày 86 |
> | **Phản thực 1 — Vay ngang hàng (ARC-05)** | Vay 100.000.000 VND từ người chơi khác, lãi 2%/tháng, kỳ hạn 60 ngày game | 111.000.000 | Trả nhà cung cấp đúng hạn, giữ nguyên CreditScore, tiếp tục hoạt động |
> | **Phản thực 2 — Gọi vốn cổ phần khẩn cấp** | Gọi 150.000.000 VND, mất 12% quyền kiểm soát | 161.000.000 | Trả nhà cung cấp đúng hạn, nhưng tỷ lệ sở hữu giảm còn 88% |
>
> Bài học trung tâm: **cả hai phản thực đều có cái giá** (lãi vay ngang hàng, hoặc mất quyền kiểm soát) — nhưng cả hai cái giá đó **nhỏ hơn rất nhiều** so với cái giá thực tế đã xảy ra: phá sản. Người chơi không thua vì "không có vay ngân hàng" — họ thua vì **không dùng phương án đang có sẵn** khi hệ thống đã chủ động chỉ ra nó.
>
> ### Phần 6 — Một việc làm trong 7 ngày tới
>
> * **Việc cần làm:** ngay khi Runway < 30 ngày game lần tới, mở Thẻ Quyết định tài trợ và chọn một phương án **trong vòng 3 ngày game**, không chờ một khoản thu chưa chắc chắn.
> * **Khái niệm vừa mở khóa:** *Hành trình Tín dụng G0→G1→G2* và *Vay ngang hàng (ARC-05) là lối thoát hợp lệ ở G0*.
> * **Nhớ lấy một câu:** **"Ở giai đoạn chưa có uy tín hay tài sản, người chơi khác là ngân hàng duy nhất chịu nói chuyện với bạn."**
> * *Mô hình này giả định: (1) người chơi khác trong shard có sẵn thiện chí/thanh khoản để cho vay ngang hàng ở mức lãi suất hợp lý — Chuyên gia Kinh tế cần xác nhận cung thanh khoản ngang hàng thực tế ở M1–M2 khi shard còn ít người chơi G1/G2; (2) không tính khả năng bán tháo tài sản vì quán giả định trong ví dụ chưa có tài sản đáng kể để bán.*

---

### 27.5. Đánh giá lại đường cong "thất bại có kiểm soát" — 3 tháng đầu nay khó hơn đáng kể

**Vấn đề.** Khung "Giai đoạn Sinh tồn Tối thiểu" (PHẦN 4.2 kịch bản gốc, tháng 1–6) và các cơ chế chống nghiền ở §22 được thiết kế với giả định ngầm rằng người chơi có một **phao cứu sinh vay nợ** nếu tính sai dòng tiền tháng đầu. DEC-050/051 rút phao đó khỏi toàn bộ 3 tháng đầu (G0). Hệ quả thực tế: biên độ sai số cho phép trong các quyết định tháng 1 giảm mạnh — một lần tính nhầm Runway hoặc một cú sốc ngoại sinh nhỏ (như ở §27.4) giờ có thể dẫn thẳng tới phá sản, không còn một bước đệm "vay nóng" ở giữa.

**Đề xuất/Quyết định.**

| # | Đề xuất | Áp dụng vào |
| :--- | :--- | :--- |
| 1 | Thêm bước giới thiệu **"Hành trình Tín dụng" (Credit Journey, §27.3) ngay trong onboarding 30 phút** (§7.5/B0 Tập lái) — trước khi người chơi gặp cú sốc dòng tiền đầu tiên, không phải sau. Cụ thể: màn Cấu trúc Vốn (Bước 2) khi hiện lựa chọn vay bị khóa, phải kèm ngay 1 màn phụ "Vậy khi hết tiền thì sao?" giới thiệu 2 lối thoát hợp lệ ở G0 (ARC-05, gọi vốn khẩn cấp) | Onboarding B0, trước ngày 1 game |
| 2 | Trong B0 (Tập lái, NPC thay người chơi khác), **mô phỏng một tình huống Runway đỏ có kịch bản dẫn** buộc người chơi thực hành chọn giữa 2 lựa chọn tài trợ hợp lệ — với NPC đóng vai "người cho vay ngang hàng" sẵn có, lãi suất cố định dễ hiểu — để người chơi **tập phản xạ đúng trong môi trường an toàn** trước khi gặp tình huống thật ở B1/B2/shard | B0 Tập lái, thay cho bài tập "vay nóng" cũ đã bị DEC-051 hủy |
| 3 | Hạ ngưỡng cảnh báo Runway đỏ dành riêng cho giai đoạn G0 từ mức chung (ví dụ < 30 ngày game ở §27.2 LO-72) xuống sớm hơn, ví dụ **< 45 ngày game**, kèm mức độ cảnh báo tăng dần (vàng → đỏ → đỏ nhấp nháy có popup chặn) — vì ở G0 không có phương án "vay nhanh tự động", người chơi cần **nhiều thời gian hơn** để tự thu xếp (đàm phán với người chơi khác, hoặc gọi vốn cần vài ngày xử lý) | Hệ thống cảnh báo Runway, áp dụng riêng cho G0; trở lại ngưỡng chung khi lên G1/G2 |
| 4 | Thêm **1 chỉ số theo dõi sức khỏe giáo dục mới** vào bảng §22.6: **EDU-7 — Tỷ lệ phá sản ở G0 có Thẻ Quyết định tài trợ từng hiện nhưng bị bỏ qua** (tương tự cấu trúc ví dụ ở §27.4). Ngưỡng cảnh báo đề xuất: **> 25%** trong 60 ngày game đầu của một đợt cohort người chơi mới — nếu vượt, nghĩa là Thẻ Quyết định đang hiện đúng lúc nhưng không đủ nổi bật, cần thiết kế lại UI (không phải nới lại luật kinh tế) | §22.6 Sáu chỉ số sức khỏe giáo dục của shard |

**Lý do sư phạm.** Nguyên lý ở §22.4 vẫn đúng và **không đổi**: "trợ lực ở mức vốn/cơ hội, không ở mức luật kinh tế". Bốn đề xuất trên **không** nới lại DEC-050/051 (không trả lại "vay nóng 50%", không hạ chi phí vốn của ARC-05/Equity) — chúng chỉ đảm bảo người chơi **biết và tập dùng đúng lúc** các lối thoát hợp lệ đã tồn tại, trước khi họ cần dùng nó trong tình huống thật có hậu quả. Rủi ro giáo dục lớn nhất không phải là "3 tháng đầu khó hơn" (khó hơn và đúng với đời thật là hai việc khác nhau — ở đây chúng trùng nhau, nên **đáng giữ**), mà là người chơi **không biết mình có lựa chọn** khi khủng hoảng xảy ra — đúng kiểu thất bại mà Post-Mortem §27.4 minh họa.

**Việc cần làm ở vai trò khác.** Chuyên gia Kinh tế cần xác nhận lại Cash Runway và đường cong lợi nhuận tháng 1–6 theo đúng yêu cầu ở §4 Mục 4 của brief (đã giao, không lặp lại ở đây), đặc biệt xác nhận cung thanh khoản ngang hàng (ARC-05) thực tế đủ ở M1–M2 để phương án này **khả thi về số liệu**, không chỉ khả thi về thiết kế màn hình. Senior BA cần đưa US cho màn phụ "Vậy khi hết tiền thì sao?" (đề xuất #1) và Thẻ Quyết định tài trợ (đề xuất #3) vào Epic Cấu trúc Vốn viết lại theo nhiệm vụ đã giao ở §4 Mục 4 của brief.

### 27.6. Đánh giá tác động tâm lý của nhịp thời gian mới (1 ngày game = 4 giờ thực)

**Vấn đề.** DEC-056/057 đổi tỷ lệ thời gian xuống 1:6 (so với 1:24 ở kịch bản gốc và 1:120 ở Điều lệ đội ngũ cũ) — nghĩa là mọi kỳ hạn tính theo **ngày game** nay đến hạn rất nhanh theo **giờ thực**. Ví dụ brief đã nêu: công nợ 20 ngày game ≈ 3,3 giờ thực. Nguyên lý nền tảng của toàn bộ thiết kế giáo dục trong tài liệu này (vòng Kolb ở §6.1: trải nghiệm → quan sát → **khái niệm hóa có suy ngẫm** → thử lại) giả định người học có đủ thời gian để dừng lại, đọc Post-Mortem, và suy nghĩ trước khi quyết định tiếp. Nhịp 1:6 tạo áp lực gần giống **phản xạ thời gian thực** hơn là **học có suy ngẫm** — đặc biệt nguy hiểm cho các quyết định tài trợ ở §27.3–27.5, vì một hợp đồng vay/công nợ đến hạn trong vài giờ thực không cho người chơi "khoảng dừng" để mở Post-Mortem, đọc kỹ, rồi mới hành động ở lần sau — họ phải phản ứng trước khi kịp học.

**Đề xuất/Quyết định.**

| # | Đề xuất | Lý do cụ thể |
| :--- | :--- | :--- |
| 1 | **UI nhắc hạn theo 3 mốc, hiện sớm, bằng cả hai đơn vị thời gian cùng lúc** — ví dụ với công nợ 20 ngày game: mốc nhắc ở còn 10 ngày game (≈ 1,7 giờ thực), còn 5 ngày game (≈ 50 phút thực), còn 1 ngày game (≈ 4 giờ thực — xem lưu ý dưới). Mỗi mốc hiện cả hai đơn vị: *"Còn 5 ngày game (khoảng 50 phút nữa theo giờ thực nếu bạn không tắt game)"* | Người chơi quen nghĩ bằng ngày/giờ thực của chính họ (khi nào họ sẽ mở game lại), không phải bằng đơn vị game; thiếu quy đổi tường minh là nguyên nhân chính của việc "đến hạn bất ngờ" |
| 2 | **Không coi "tắt game" là an toàn** — vì world clock chạy nền 24/7 (DEC-056/057), một nghĩa vụ đến hạn trong 3,3 giờ thực sẽ đến hạn dù người chơi đang ngủ. Đề xuất: hệ thống gửi **thông báo đẩy ngoài game (nếu nền tảng cho phép)** hoặc tối thiểu tóm tắt rõ "những gì đã đến hạn trong lúc bạn offline" ngay khi mở lại game, đặt ở đầu danh sách, không trộn lẫn với thông báo khác | Đây không phải lỗi game nếu người chơi offline — nhưng **là lỗi thiết kế giáo dục** nếu họ không hiểu tại sao mình bị phạt trễ hạn sau khi quay lại, vì khi đó bài học biến thành "game trừng phạt tôi vì tôi không online 24/7", không phải "tôi quản trị kỳ hạn chưa tốt" |
| 3 | **Một lượt gia hạn phản xạ (reflection grace) dùng một lần cho mỗi LOẠI nghĩa vụ mới gặp lần đầu** — ví dụ lần đầu có khoản vay tín chấp, lần đầu có công nợ nhà cung cấp xuyên biên giới (§25) — cho phép trì hạn tối đa 24 giờ thực (không phải 24 ngày game) để người chơi có thời gian đọc kỹ Post-Mortem/tooltip trước khi nghĩa vụ đó đáo hạn lần đầu. **Không áp dụng tỷ lệ 1:6 cho riêng khoản gia hạn này** | Đây khác với DEC-058 (Tập lái giữ tốc độ riêng): đề xuất này là một **ngoại lệ hẹp, một lần, gắn với từng loại nghĩa vụ**, áp dụng cả trong shard chia sẻ — không phải đổi lại world clock của cả shard. Mục tiêu là bảo vệ **lần học đầu tiên** của một khái niệm mới, đúng nguyên lý "không quá 2 khái niệm mới/tuần" ở §7.2, không bảo vệ người chơi khỏi hậu quả ở các lần sau |
| 4 | **Không dùng "Tạm dừng" toàn shard** để giải quyết áp lực này — đã bị DEC-058 loại trừ cho shard chia sẻ (world clock phải đồng bộ giữa mọi người chơi) và đúng về sư phạm: thế giới không dừng lại chờ một cá nhân suy ngẫm ngoài đời thực cũng vậy. Thay vào đó, giải pháp đúng là làm **thông tin đến sớm và rõ hơn** (đề xuất #1/#2), không phải làm **thời gian chậm lại** | Phân biệt rõ hai cách bảo vệ người học: "cho thêm thời gian suy nghĩ" (đúng, nên làm) khác với "làm chậm hậu quả kinh tế của cả thế giới" (sai, phá vỡ tính server-authoritative đã chốt ở Brief #01) |

**Lý do sư phạm.** Mục tiêu giáo dục của game là dạy **tư duy quản trị kỳ hạn**, không phải đo **tốc độ phản xạ** của người chơi trước một con số đếm ngược. Nếu không can thiệp, nhịp 1:6 sẽ vô tình biến mọi bài học về DPO/DSO/kỳ hạn vay thành một bài kiểm tra "ai online đúng lúc hơn" — đây là một dạng misconception về chính cách chơi game, không phải về kinh tế, và nó đặc biệt bất công với persona P3 (bận, ít thời gian chơi liên tục) — nhóm đã được xác định ở §22.1 là **cần học nhất và dễ bỏ game nhất**.

**Việc cần làm ở vai trò khác.** Tech Lead cần xác nhận tính khả thi kỹ thuật của thông báo đẩy ngoài game (đề xuất #2) và cơ chế gia hạn phản xạ một-lần-mỗi-loại (đề xuất #3) — đây là một ngoại lệ ở tầng nghĩa vụ cá nhân của người chơi, không phải ở tầng world clock, nhưng vẫn cần `LoanSystem`/`ContractSystem` hỗ trợ một cờ "đã dùng gia hạn phản xạ cho loại nghĩa vụ X chưa". Senior BA cần viết AC cho 3 mốc nhắc hạn (đề xuất #1) vào mọi user story có trường "kỳ hạn" đang hoặc sẽ viết, kèm chú thích quy đổi giờ thực đúng theo nhiệm vụ đã giao ở §4 Mục 4 của brief.

### 27.7. Cập nhật Mục kiểm tra trước khi đóng Phase 1

| # | Mục kiểm tra | Trạng thái v0.5 |
| :--- | :--- | :--- |
| 23 | LO-69…LO-72 đều có cơ chế game dạy và cách đo bằng telemetry | Đạt — xem §27.2 (cần BA xác nhận Thẻ Quyết định tài trợ và màn Cấu trúc Vốn khóa có tooltip đã lên AC) |
| 24 | 4 khái niệm mới (KN-37…40) đều có đủ 3 lớp giải thích + microcopy | Đạt (4/4, §27.3) |
| 25 | Có Post-Mortem hoàn chỉnh cho phá sản G0 do bỏ qua phương án tài trợ hợp lệ | Đạt (§27.4) — **cần Chuyên gia Kinh tế xác nhận** cung thanh khoản ngang hàng (ARC-05) thực tế ở M1–M2 cho phương án Phản thực 1 khả thi về số liệu |
| 26 | Đường cong khó 3 tháng đầu đã được đánh giá lại sau khi rút phao vay ngân hàng, có đề xuất cụ thể không nới luật kinh tế | Đạt (§27.5) — **cần Senior BA** đưa đề xuất #1/#3 vào Epic Cấu trúc Vốn viết lại |
| 27 | Áp lực tâm lý từ nhịp thời gian mới (1:6) đã được đánh giá, có đề xuất UI/gia hạn không phá vỡ world clock đồng bộ | Đạt (§27.6) — **cần Tech Lead xác nhận** tính khả thi của thông báo đẩy ngoài game và cờ gia hạn phản xạ một-lần-mỗi-loại |

### 27.8. Nhắc lại — yêu cầu gửi Chuyên gia Kinh tế (không mở phạm vi mới ở đây)

Theo đúng phân công ở §4 Mục 4 của `00d_brief_von_va_thoi_gian.md`, các công thức CreditScore/hạn mức/lãi suất/LTV dùng trong §27.3 và các số liệu dùng trong Post-Mortem §27.4 là **giá trị minh họa cho mục đích sư phạm**, chờ Chuyên gia Kinh tế chốt công thức đầy đủ và xác nhận tính nhất quán với Cash Runway/đường cong lợi nhuận tháng 1–6 đã tính lại. Khi công thức chính thức khác biệt đáng kể với giá trị minh họa ở đây, Post-Mortem §27.4 và tooltip KN-37…40 cần cập nhật lại số (không cần đổi cấu trúc sư phạm).

---

## 28. GIÁO DỤC ĐA MÔ HÌNH KINH DOANH (tích hợp Brief #06)

> Tài liệu nguồn ràng buộc: `00f_brief_da_mo_hinh_kinh_doanh.md` v1.0, Mục 6 — nhiệm vụ Giảng viên. Phần này không lặp lại công thức Economic Profile (Capacity-based ở Mục 4.2, Burn-based ở Mục 4.3 của brief — thuộc Chuyên gia Kinh tế, xem nhiệm vụ gửi ở §28.9), chỉ thiết kế phần **dạy**, phần **chống nhầm lẫn trực giác giữa ngành**, và phần **đánh giá năng lực**.

### 28.1. Vì sao đây là rủi ro sư phạm lớn nhất của toàn brief

Toàn bộ §0–§27 của tài liệu này huấn luyện người chơi theo một trực giác duy nhất, lặp lại hàng trăm giờ chơi ở F&B: ***"Lợi nhuận Kinh tế âm kéo dài = tín hiệu xấu, phải sửa ngay."*** Đây là trực giác đúng và cố ý được khắc sâu — nó là nền của NL-6 (Kỷ luật ra quyết định) và của mọi Cảnh báo Đỏ đã thiết kế.

Brief #06 (Mục 4.3, DEC-072) tạo ra một ngành — Tech/SaaS — nơi **chính trực giác đó sai**: lỗ ròng hàng tháng kéo dài nhiều năm là chiến lược hợp lệ, miễn Runway đủ dài tới mốc tăng trưởng tiếp theo. Đây là một trường hợp **negative transfer** (chuyển giao tiêu cực) kinh điển trong khoa học học tập — kiến thức cũ càng được khắc sâu bao nhiêu ở ngành gốc, sức cản càng lớn bấy nhiêu khi áp dụng sai sang ngành mới. Một người chơi đã đạt NL-6 ≥ M3 ở F&B (phản xạ tốt: "thấy lỗ là cắt lỗ ngay") có nguy cơ cao nhất bị sai khi mở công ty SaaS thứ 2, chứ không phải người chơi mới — **kinh nghiệm F&B là một bất lợi, không phải lợi thế, ở tình huống chuyển ngành này.** Vì vậy cơ chế chống nhầm lẫn ở §28.4 không thể chỉ là một dòng tooltip; nó phải **chặn** hành vi sai trước khi gây hậu quả, tương tự cách §22.3 (Readiness Gate) đã chặn người chơi chưa đủ năng lực ra thế giới chia sẻ.

### 28.2. Mục tiêu học tập mới — nhóm Capacity-based / Dịch vụ cá nhân (LO-73 → LO-76)

| Mã | Phát biểu mục tiêu (động từ đo được) | Bloom | Cơ chế game dạy nó | Cách đo đã học được |
| :--- | :--- | :--- | :--- | :--- |
| **LO-73** | **Giải thích** vì sao doanh thu dịch vụ cá nhân bị chặn trên bởi công suất vật lý (số ghế/phòng × giờ mở), khác với F&B có thể "bán thêm" bằng tăng tốc phục vụ hoặc quay vòng bàn nhanh hơn | Hiểu | Màn "Bảng Công suất" hiện công thức Công suất khả dụng và vạch trần ngay khi người chơi thử tăng doanh thu bằng cách thêm nhân viên mà không thêm ghế/phòng — không có hiệu quả, có cảnh báo giải thích | Trả đúng ≥ 4/5 câu hỏi phân biệt "bán thêm được / không bán thêm được" giữa F&B và Dịch vụ trong mini-quiz mở Thẻ "Ngành mới — Dịch vụ cá nhân" lần đầu |
| **LO-74** | **Tính** được Tỷ lệ sử dụng (Utilization Rate) từ giờ đã bán và công suất khả dụng, và **dự đoán** đúng tác động của việc mở thêm giờ hoạt động lên Utilization | Áp dụng | Thẻ "Công suất tuần" hiện Utilization theo từng khung giờ (sáng/trưa/tối), highlight khung giờ trũng | Tính đúng Utilization sai số ≤ 5% trong ≥ 2 lần thử; dự đoán đúng chiều tăng/giảm khi mở thêm 2 giờ/ngày ≥ 2/3 lần |
| **LO-75** | **Phân tích** đánh đổi giữa định giá theo khung giờ (dynamic pricing: tăng giá/giờ, ít khách, định vị cao cấp) và tăng Utilization (giữ giá thấp hơn, nhiều khách, phổ thông) — hiểu rằng đây là 2 chiến lược thắng hợp lệ, không có chiến lược nào "đúng tuyệt đối" | Phân tích | Màn "Định giá theo khung giờ" cho phép đặt giá khác nhau theo giờ cao điểm/thấp điểm, hiển thị song song 2 kịch bản mô phỏng (giá cao/Utilization thấp vs. giá thấp/Utilization cao) trước khi chốt | Trong What-If, so sánh đúng doanh thu kỳ vọng của ≥ 2 kịch bản định giá trước khi chốt ở ≥ 70% lần đổi giá |
| **LO-76** | **Đánh giá** được khi nào nên đầu tư thêm công suất (thêm ghế/phòng/giờ mở) thay vì tiếp tục tối ưu giá/Utilization trên công suất hiện có | Đánh giá | Thẻ Quyết định Mở rộng Công suất xuất hiện khi Utilization ≥ 85% trong ≥ 2 tuần liên tiếp ở khung giờ cao điểm, so sánh CM thêm được từ công suất mới với chi phí đầu tư | Chọn đúng phương án có hoàn vốn kỳ vọng ngắn hơn trong ≥ 2/3 lần Thẻ Quyết định xuất hiện |

> **Vị trí trong khung năng lực:** LO-73…LO-76 thuộc nhóm năng lực mới **NL-11 — Tư duy Công suất** (§28.7), không gộp vào NL-1 (Kinh tế đơn vị & Định giá) vì đơn vị đo lường và chiến lược thắng khác bản chất (giờ công suất, không phải CM/đơn vị sản phẩm).

### 28.3. Mục tiêu học tập mới — nhóm Burn-based / Tech-SaaS (LO-77 → LO-80)

| Mã | Phát biểu mục tiêu (động từ đo được) | Bloom | Cơ chế game dạy nó | Cách đo đã học được |
| :--- | :--- | :--- | :--- | :--- |
| **LO-77** | **Giải thích** vì sao "lỗ có chủ đích" (burn) KHÔNG phải thất bại nếu Runway đủ dài để tới mốc tăng trưởng tiếp theo — và phân biệt nó với lỗ do mô hình kinh doanh không có đơn vị kinh tế lành mạnh | Hiểu | Thẻ "Vì sao SaaS được phép lỗ" mở ngay khi thành lập công ty SaaS đầu tiên, trước khi thấy EBIT âm tháng đầu — đi kèm mini-quiz cổng (§28.4) | Trả đúng ≥ 4/5 câu hỏi phân biệt "lỗ lành mạnh có kế hoạch" / "lỗ nguy hiểm không kế hoạch" trong mini-quiz cổng |
| **LO-78** | **Tính** được MRR, Churn Rate, Net Burn Rate và Runway (SaaS) từ dữ liệu subscriber hiện có, và phân biệt rõ Runway (SaaS) với Cash Runway (F&B) đã học ở KN-08 | Áp dụng | Thẻ "Bảng điều khiển SaaS" hiện 4 chỉ số song song, có nút "So sánh với Cash Runway F&B" giải thích sự khác biệt về công thức và ý nghĩa cảnh báo | Tính đúng Runway (SaaS) sai số ≤ 10% trong ≥ 2 lần thử; trả đúng câu hỏi phân biệt Runway SaaS/Cash Runway F&B trong mini-quiz cổng |
| **LO-79** | **Giải thích** pha loãng (dilution) qua các vòng gọi vốn Seed → Series A → Series B: vì sao tỷ lệ sở hữu giảm ở mỗi vòng, và đổi lại được gì (vốn, định giá cao hơn ở vòng sau nếu tăng trưởng đúng kế hoạch) | Hiểu | Màn "Lộ trình Gọi vốn SaaS" (theo DEC-074/Mục 4.4 của brief) hiện bảng tỷ lệ sở hữu còn lại qua từng vòng, mô phỏng trước khi chấp nhận một vòng gọi vốn | Tính đúng tỷ lệ sở hữu còn lại sau 1 vòng pha loãng cho trước sai số ≤ 2 điểm % trong ≥ 2 lần thử |
| **LO-80** | **Đánh giá** được khi một công ty SaaS đang ở trạng thái "lỗ có chủ đích lành mạnh" hay "đang thất bại thật" dựa trên quan hệ giữa tốc độ Burn thực tế so với kế hoạch, Runway còn lại, và tiến triển MRR/PMF — và khẳng định **LTV:CAC ≥ 3 vẫn là nguyên tắc chung xuyên ngành**, không bị thay thế bởi các chỉ số SaaS mới | Đánh giá | Thẻ Chẩn đoán Burn (gắn với Post-Mortem §28.6) so sánh Burn thực tế/kế hoạch và Runway còn lại mỗi khi Runway (SaaS) < 4 tháng | Phân loại đúng ≥ 4/5 tình huống mẫu "lỗ lành mạnh" vs "thất bại thật" trong bài kiểm tra cuối M10; tính đúng LTV:CAC (SaaS) và so sánh với ngưỡng 3 trong ≥ 2/3 lần Thẻ Chẩn đoán xuất hiện |

> **Vị trí trong khung năng lực:** LO-77…LO-80 thuộc nhóm năng lực mới **NL-12 — Tư duy Vốn mạo hiểm/Burn** (§28.7). LO-80 neo lại nguyên tắc LTV:CAC đã dạy ở NL-5 (Khách hàng & Tăng trưởng, LO-21…LO-24) để người chơi thấy rõ: **không phải mọi quy tắc F&B đều sai ở SaaS** — chỉ riêng cách đọc "lỗ ròng" là khác, phần còn lại (LTV:CAC, kỷ luật dữ liệu) vẫn xuyên ngành. Phân biệt rõ ràng này là một phần của chính cơ chế chống nhầm lẫn ở §28.4, không phải nội dung thừa.

### 28.4. Thiết kế cơ chế chống nhầm lẫn trực giác khi chơi nhiều ngành

Đây là nhiệm vụ trọng tâm nhất Brief #06 giao cho Giảng viên (Mục 6: *"thiết kế cách KHÔNG để người chơi nhầm lẫn 2 trực giác này khi chơi nhiều ngành"*). Ba cơ chế dưới đây **phải đi cùng nhau** — thiếu một thì hai cái còn lại không đủ:

**(a) Cảnh báo định hướng lại (Reorientation Prompt) — xuất hiện đúng một lần đầu, chặn tiến trình.**

Khi người chơi hoàn tất thành lập công ty thứ 2 ở một `BusinessModel` khác với công ty đầu tiên của mình (điều kiện đã có ở DEC-075), game **dừng lại** (modal chặn, không phải toast trôi qua) và hiện:

> ⚠️ **Bạn đang vào một ngành có bộ quy tắc thắng/thua KHÁC ngành trước.**
> Ở {ngành_cũ}, bạn đã học: *"{quy_tắc_thắng_thua_ngành_cũ}"*. Ở {ngành_mới}, quy tắc đó **{giữ_nguyên | đổi khác}**: *"{quy_tắc_thắng_thua_ngành_mới}"*.
> Dùng sai quy tắc của ngành cũ ở đây có thể khiến bạn đưa ra quyết định tai hại dù trông như đang làm đúng.

Nội dung `{...}` được điền theo đúng cặp ngành cụ thể (ví dụ F&B → SaaS: *"Lợi nhuận Kinh tế âm kéo dài là tín hiệu xấu, phải sửa ngay"* → *"Lỗ ròng kéo dài có thể là chiến lược đúng, miễn Runway đủ dài tới mốc tăng trưởng tiếp theo — KHÔNG sửa ngay bằng cách cắt chi phí tăng trưởng mù quáng"*). Prompt này được viết sẵn cho **mọi cặp ngành** trong 5 ngành đích (10 cặp có hướng, vì chuyển A→B khác chuyển B→A), không chỉ cặp F&B→SaaS.

**(b) Bài test nhanh cổng (Reorientation Gate Quiz) — 3-5 câu, phải đạt mới được tiếp tục.**

Ngay sau khi đóng Reorientation Prompt, một mini-quiz 3-5 câu tình huống (không phải câu hỏi lý thuyết) mở ra, ví dụ cho cặp F&B→SaaS:

1. "Công ty SaaS của bạn báo lỗ ròng 200 triệu/tháng nhưng Runway còn 14 tháng và MRR tăng 15%/tháng. Bạn nên làm gì?" — đáp án đúng: *tiếp tục, không cắt chi tiêu tăng trưởng* (các đáp án gây nhiễu mô phỏng đúng phản xạ F&B: "cắt ngay chi phí marketing để về có lãi").
2. "Công ty F&B của bạn báo Lợi nhuận Kinh tế âm 2 tháng liên tiếp. Bạn nên làm gì?" — đáp án đúng vẫn là *xem lại CM/giá/chi phí ngay* — câu này xác nhận người chơi KHÔNG học sai theo hướng ngược lại ("giờ cái gì lỗ cũng để mặc, SaaS dạy vậy mà").
3–5. Các biến thể khác (phân biệt Runway SaaS/Cash Runway F&B; nhận diện khi Burn là dấu hiệu thất bại thật — xem §28.6).

Người chơi phải đạt **≥ 4/5 đúng** mới được mở khóa thao tác đầu tiên ở công ty mới (tương tự cơ chế cổng năng lực ở §22.3); làm sai dưới ngưỡng không bị khóa vĩnh viễn — quiz lặp lại với câu hỏi xáo trộn, không giới hạn số lần thử, vì mục tiêu là **buộc đọc kỹ lại**, không phải sàng lọc người chơi.

**(c) Thuật ngữ cảnh báo riêng theo điều kiện kích hoạt — không dùng chung "Cảnh báo Đỏ" khi điều kiện kích hoạt khác nhau.**

| Nhóm Economic Profile | Tên cảnh báo khủng hoảng chính | Điều kiện kích hoạt | Vì sao KHÔNG dùng chung tên với nhóm khác |
| :--- | :--- | :--- | :--- |
| Margin-based (F&B, Retail, E-commerce) | **Cảnh báo Mất Thanh khoản** (đã có, §27 và trước) | Lợi nhuận Kinh tế âm kéo dài + Cash Runway ngắn | Kích hoạt khi **lợi nhuận kỳ hiện tại âm** — đúng bản chất margin |
| Capacity-based (Dịch vụ cá nhân) | **Cảnh báo Công suất Lệch** (mới) | Utilization < ngưỡng tối thiểu bền vững **trong khi vẫn có lãi/giờ dương** — đây là cảnh báo về *cấu trúc*, không phải về *lỗ* | Một quán dịch vụ có thể đang có lãi nhưng Utilization thấp (sắp không bền) — khác hoàn toàn khỏi "đang lỗ"; dùng tên "Đỏ" sẽ khiến người chơi tưởng đang lỗ |
| Burn-based (Tech/SaaS) | **Cảnh báo Cạn Vốn** (mới) | Runway (SaaS) < ngưỡng (ví dụ 4 tháng) **bất kể EBIT đang âm theo kế hoạch hay không** | Kích hoạt khi **sắp hết tiền mặt**, không phải khi đang lỗ — một công ty SaaS lỗ đúng kế hoạch với Runway dài KHÔNG được cảnh báo; chỉ cảnh báo khi Runway ngắn dù đang lỗ "đúng kế hoạch" hay "sai kế hoạch" (phân biệt hai trường hợp này là §28.6) |

> **Nguyên tắc thiết kế:** tên cảnh báo phải mô tả đúng **điều kiện kích hoạt**, không mượn màu/tên của ngành khác. HUD/Dashboard phải đọc `BusinessModel` của công ty đang xem và đổi hẳn bộ nhãn cảnh báo — đây chính là yêu cầu kỹ thuật đã nêu ở DEC-072/Mục 4.3 của brief, Giảng viên xác nhận tên và điều kiện kích hoạt cụ thể ở bảng trên, giao Tech Lead triển khai.

### 28.5. Ba lớp giải thích cho 4 khái niệm mới (KN-41 → KN-44)

Theo đúng quy ước 3 lớp ở §5.1.

---

#### KN-41. Tỷ lệ sử dụng (Utilization Rate)

* **(a) Trực giác:** giống một **rạp chiếu phim có 100 ghế** — bán hết 100 vé một suất là tối đa, không có cách nào "bán thêm" suất đó bằng cách phục vụ nhanh hơn. Utilization là tỷ lệ ghế đã bán trên tổng ghế có.
* **(b) Quy tắc ngón tay:** *"Doanh thu dịch vụ không tăng vì bạn làm nhanh hơn — nó tăng vì bạn lấp đầy nhiều giờ hơn, hoặc bán mỗi giờ đắt hơn."*
* **(c) Công thức:**
  ```
  Công suất khả dụng (giờ/tháng) = Số ghế/phòng × Giờ mở/ngày × Số ngày mở
  Utilization = Giờ đã bán / Công suất khả dụng
  ```
* **Microcopy tooltip:**
  > **Tỷ lệ sử dụng (Utilization Rate)**
  > Tháng này bạn bán được {hours_sold} giờ trên tổng {capacity_hours} giờ khả dụng — Utilization {utilization_pct}%. Thêm nhân viên không làm số này tăng; chỉ mở thêm giờ, thêm ghế, hoặc lấp đầy khung giờ vắng mới tăng được.

---

#### KN-42. Doanh thu định kỳ hàng tháng (Monthly Recurring Revenue — MRR)

* **(a) Trực giác:** giống **tổng tiền thuê nhà bạn thu được mỗi tháng từ tất cả căn hộ đang có người thuê** — không phải tổng tiền bạn nhận trong tháng (có thể gồm tiền đặt cọc một lần), mà là phần **sẽ lặp lại** tháng sau nếu không ai hủy.
* **(b) Quy tắc ngón tay:** *"MRR là doanh thu bạn có thể trông cậy vào tháng SAU, không phải doanh thu bạn vừa nhận tháng này."*
* **(c) Công thức:**
  ```
  MRR = Σ (Số subscriber mỗi gói × Giá gói/tháng)
  ```
* **Microcopy tooltip:**
  > **MRR (Doanh thu định kỳ hàng tháng)**
  > Bạn hiện có {subscriber_count} subscriber, MRR = {mrr} đồng/tháng. Đây KHÔNG tính các khoản thu một lần (phí setup, nâng cấp gói giữa kỳ) — chỉ tính phần sẽ lặp lại tháng sau nếu không ai hủy.

---

#### KN-43. Đường băng vốn (Runway — SaaS), phân biệt với Cash Runway (F&B, KN-08)

* **(a) Trực giác:** giống **bình xăng xe đi đường dài** — không quan trọng xe đang chạy nhanh hay chậm (lãi hay lỗ), quan trọng là **còn bao nhiêu km trước khi hết xăng**, và liệu trạm xăng tiếp theo (vòng gọi vốn kế tiếp) có nằm trong tầm đó không.
* **(b) Quy tắc ngón tay:** *"Runway không hỏi 'bạn có đang lỗ không' — nó hỏi 'bạn còn bao nhiêu tháng trước khi hết tiền, và mốc tăng trưởng tiếp theo có đến trước đó không'."*
* **(c) Công thức:**
  ```
  Net Burn Rate = Tổng chi phí vận hành − MRR × Gross Margin
  Runway (SaaS) = Tiền mặt hiện có / Net Burn Rate
  ```
  **So sánh trực tiếp với Cash Runway F&B (KN-08):** cả hai cùng đơn vị (tháng còn lại trước khi hết tiền), nhưng Cash Runway F&B đo trên nền một mô hình **được kỳ vọng dương** (lỗ kéo dài = bất thường cần sửa), còn Runway SaaS đo trên nền một mô hình **lỗ có chủ đích là bình thường ở giai đoạn này** — cùng công thức dạng, khác hoàn toàn ý nghĩa cảnh báo. Đây chính là điểm phải nhấn trong Reorientation Prompt (§28.4a).
* **Microcopy tooltip:**
  > **Runway (SaaS)**
  > Tiền mặt hiện có {cash} đồng, Net Burn Rate {burn}/tháng → Runway còn {runway_months} tháng. Khác với Cash Runway ở công ty F&B của bạn: Runway ngắn ở đây không tự động là tín hiệu xấu — hãy xem nó có đủ tới mốc tăng trưởng/vòng gọi vốn tiếp theo không (xem Thẻ Chẩn đoán Burn, §28.6).

---

#### KN-44. Tỷ lệ rời bỏ (Churn Rate)

* **(a) Trực giác:** giống một **cái thùng có lỗ ở đáy** — bạn đổ khách hàng mới vào trên (qua CAC), nhưng một phần luôn chảy ra qua lỗ đáy (churn) mỗi tháng. Thùng chỉ đầy lên nếu nước đổ vào nhanh hơn nước chảy ra.
* **(b) Quy tắc ngón tay:** *"Churn cao biến tăng trưởng thành chạy trên máy chạy bộ — bạn tuyển khách mới liên tục chỉ để đứng yên, không tiến lên."*
* **(c) Công thức:**
  ```
  Churn Rate (tháng) = Subscriber rời đi trong tháng / Subscriber đầu tháng
  LTV (SaaS) = (Giá gói × Gross Margin) / Churn Rate
  ```
* **Microcopy tooltip:**
  > **Tỷ lệ rời bỏ (Churn Rate)**
  > Tháng này {churned} trên {start_subscribers} subscriber đã hủy — Churn {churn_pct}%/tháng. Ở mức này, LTV mỗi khách là {ltv} đồng. Churn tăng gấp đôi sẽ làm LTV giảm một nửa — và LTV:CAC ≥ 3 (nguyên tắc chung mọi ngành, xem LO-80) khó giữ hơn rất nhiều.

---

### 28.6. Post-Mortem mẫu — Burn-based: đốt tiền nhanh hơn kế hoạch, chưa đóng được Series A

Theo khung chuẩn 6 phần ở §6.2 và khuôn kỹ thuật §6.2bis. Đây là ví dụ đối trọng **bắt buộc đi kèm** với bài học LO-77 ("lỗ có chủ đích không phải thất bại") — nếu không có ví dụ này, người chơi có thể trượt sang misconception ngược: "vậy lỗ bao nhiêu cũng được, SaaS luôn ổn". Tình huống dưới đây **là thất bại thật**, và Post-Mortem phải chỉ rõ vì sao.

---

> ## BÁO CÁO GIẢI PHẪU HẬU KIỂM
> ### Cạn Vốn ở tháng thứ 7 — Series A chưa chốt, Runway tụt xuống 2 tháng

> ### Phần 1 — Ảnh chụp công ty bạn trước khi khủng hoảng (tháng 7)
>
> | Chỉ số | Giá trị | Đọc thế nào |
> | :--- | :--- | :--- |
> | Vốn Seed đã gọi (tháng 0) | 5.000.000.000 VND | Định giá thấp, pha loãng 20% cho nhà đầu tư Seed |
> | Net Burn Rate kế hoạch (tháng 0) | 300.000.000 VND/tháng | Dự kiến Runway 15+ tháng, đủ tới Series A |
> | Net Burn Rate thực tế (tháng 7) | 700.000.000 VND/tháng | Vượt kế hoạch 133% — nguyên nhân ở Phần 2 |
> | MRR (tháng 7) | 85.000.000 VND, tăng 4%/tháng | Thấp hơn ngưỡng nhà đầu tư Series A kỳ vọng (≥ 10-15%/tháng ở giai đoạn này) |
> | Churn Rate | 6%/tháng | Cao, cho thấy chưa đạt Product-Market Fit (PMF) ổn định |
> | Tiền mặt còn lại | 1.400.000.000 VND | |
> | Runway (SaaS) | **2 tháng** | Dưới ngưỡng Cảnh báo Cạn Vốn (4 tháng) |
> | Trạng thái Series A | Đang gọi, 3 nhà đầu tư đã từ chối, chưa chốt | |
>
> ### Phần 2 — Bạn đã chọn gì, và bạn đã dự đoán gì
>
> * **Tháng 2** — Sau khi có 40 subscriber trả phí đầu tiên (chưa có tín hiệu PMF rõ ràng — Churn đã ở mức 8%/tháng ngay từ lúc đó), bạn quyết định **tuyển 12 kỹ sư cùng lúc**, dự đoán: *"Có đội lớn sẽ ra tính năng nhanh hơn, tăng MRR nhanh hơn, và nhà đầu tư Series A sẽ thấy đội ngũ mạnh là tín hiệu tốt."*
> * **Thực tế:** đội 12 kỹ sư cần 2 tháng để làm quen sản phẩm trước khi tạo ra giá trị; tốc độ ra tính năng không tăng tương ứng vì chưa có đủ tín hiệu từ khách hàng để biết **nên** xây gì (chưa có PMF) — tiền lương (phần lớn Net Burn Rate) tăng ngay lập tức, nhưng MRR tăng chậm vì vấn đề không phải "thiếu tính năng", mà là "chưa tìm đúng nhóm khách hàng sẵn sàng trả tiền".
>
> ### Phần 3 — Thực tế đã xảy ra
>
> **(a) Bảng Burn theo kế hoạch vs thực tế**
>
> | Khoản mục | Kế hoạch (tháng 0) | Thực tế (tháng 7) |
> | :--- | :--- | :--- |
> | Lương (8 người kế hoạch → 12 người thực tế từ tháng 2) | 220.000.000 | 610.000.000 |
> | Hạ tầng cloud + công cụ | 40.000.000 | 55.000.000 |
> | Marketing/CAC | 40.000.000 | 35.000.000 |
> | **Tổng chi phí vận hành** | **300.000.000** | **700.000.000** |
> | MRR × Gross Margin (giảm trừ) | — | −85.000.000 |
> | **Net Burn Rate thực tế** | 300.000.000 (kế hoạch) | **700.000.000** |
>
> **(b) Bảng tiền mặt rút ngắn Runway**
>
> | Mốc | Tiền mặt kế hoạch | Tiền mặt thực tế |
> | :--- | :--- | :--- |
> | Tháng 0 | 5.000.000.000 | 5.000.000.000 |
> | Tháng 7 (dự kiến Runway ≈ 15 tháng ở burn kế hoạch) | ≈ 2.900.000.000 | **1.400.000.000** |
> | Runway còn lại tại tháng 7 | ≈ 9,7 tháng | **2 tháng** |
>
> ### Phần 4 — Điểm quyết định gốc: đây LÀ thất bại thật, không phải lỗ có chủ đích lành mạnh
>
> **Chuỗi nhân quả:**
>
> `Tháng 2: Churn 8%/tháng, MRR tăng chậm — PMF chưa xác nhận` → `Quyết định tuyển 12 kỹ sư cùng lúc để "tăng tốc tới Series A"` → `Burn tăng gấp 2,3 lần kế hoạch NGAY LẬP TỨC, trong khi MRR không tăng tương ứng vì vấn đề thật là chưa tìm đúng khách hàng, không phải thiếu tính năng` → `Runway co lại nhanh hơn dự kiến, đến tháng 7 chỉ còn 2 tháng` → `Nhà đầu tư Series A nhìn MRR tăng 4%/tháng (dưới ngưỡng kỳ vọng) và Churn 6% (còn cao) → coi là chưa có PMF → từ chối rót vốn`
>
> **Phân biệt với "lỗ có chủ đích lành mạnh" (LO-77):** một công ty SaaS lỗ đúng kế hoạch, dùng tiền để tìm/xác nhận PMF trước khi scale, với Runway được bảo toàn đủ tới mốc tăng trưởng tiếp theo — **đó không phải là trường hợp này.** Ở đây, quyết định scale (tuyển 12 người) xảy ra **trước khi có tín hiệu PMF**, dùng tiền để mua tốc độ cho một vấn đề (thiếu tính năng) không phải vấn đề thật (thiếu đúng khách hàng) — đây là lỗi kinh điển "scaling before PMF", khiến Burn tăng nhanh hơn Runway có thể chịu, và không mang lại MRR tương xứng để thuyết phục vòng gọi vốn kế tiếp.
>
> | Ngoại sinh (ngoài tầm bạn) | Nội sinh (do quyết định của bạn) |
> | :--- | :--- |
> | Thị trường Series A năm nay khắt khe hơn với chỉ số tăng trưởng chậm (xu hướng ngành, không riêng công ty bạn) | **Tuyển 12 kỹ sư ở tháng 2 khi Churn đã báo 8%/tháng — tín hiệu PMF chưa xác nhận** — đây là điểm quyết định gốc |
> | — | Không có cổng kiểm tra PMF nội bộ trước khi quyết định scale đội ngũ (không dùng Thẻ Chẩn đoán Burn ở tháng 2 dù đã khả dụng) |
>
> **Điểm quyết định gốc: tháng 2, lúc tuyển 12 kỹ sư cùng lúc trước khi có tín hiệu PMF.** Không phải việc "có lỗ" là sai — lỗ đúng kế hoạch ở tháng 0-1 hoàn toàn hợp lệ. Sai là **tăng tốc Burn trước khi có bằng chứng rằng tăng tốc sẽ giải quyết đúng vấn đề.**
>
> ### Phần 5 — Nếu bạn làm khác
>
> | Nhánh | Hành động tại tháng 2 | Net Burn Rate | Runway tại tháng 7 |
> | :--- | :--- | :--- | :--- |
> | **Thực tế (A)** | Tuyển 12 kỹ sư ngay, bất kể Churn 8% | 700.000.000/tháng | 2 tháng |
> | **Phản thực 1 — Giữ đội nhỏ, ưu tiên tìm PMF** | Giữ 3-4 kỹ sư, dùng phần ngân sách còn lại cho nghiên cứu khách hàng/thử nghiệm phân khúc, chỉ scale đội khi Churn < 5% ổn định ≥ 2 tháng | ≈ 320.000.000/tháng | ≈ 11 tháng — đủ thời gian xác nhận PMF trước khi cần Series A |
> | **Phản thực 2 — Scale có điều kiện** | Tuyển theo mốc: thêm 3 người/lần, chỉ sau khi MRR tăng ≥ 8%/tháng ổn định 2 tháng | ≈ 450.000.000/tháng (tăng dần) | ≈ 7-8 tháng, kèm hồ sơ MRR đẹp hơn để thuyết phục nhà đầu tư |
>
> Bài học trung tâm: **"lỗ có chủ đích" có một điều kiện bắt buộc không được bỏ qua: tốc độ Burn phải tăng SAU khi có bằng chứng PMF, không phải TRƯỚC.** Cả hai phản thực không hứa hẹn thành công chắc chắn — nhưng cả hai đều giữ Runway đủ dài để công ty còn quyền được sai và sửa, thứ mà nhánh thực tế đã đánh mất.
>
> ### Phần 6 — Một việc làm trong 7 ngày tới
>
> * **Việc cần làm:** trước mọi quyết định tuyển thêm ≥ 3 người cùng lúc, mở Thẻ Chẩn đoán Burn và xác nhận Churn Rate đang ở xu hướng giảm ổn định ≥ 1 tháng trước khi scale.
> * **Khái niệm vừa mở khóa:** *Scaling-before-PMF* và *Thẻ Chẩn đoán Burn* (so sánh Burn thực tế/kế hoạch với tiến triển MRR/Churn, không chỉ nhìn số dư tiền mặt).
> * **Nhớ lấy một câu:** **"Lỗ có chủ đích là mua thời gian để tìm đúng thứ khách hàng chịu trả tiền — không phải mua tốc độ cho một vấn đề bạn chưa chắc là vấn đề thật."**
> * *Mô hình này giả định: (1) ngưỡng Churn "ổn định" dùng để cho phép scale là một tham số cần Chuyên gia Kinh tế xác nhận theo dữ liệu benchmark ngành SaaS thật; (2) phản ứng của nhà đầu tư Series A trong ví dụ là minh họa sư phạm, không phải mô hình hành vi NPC nhà đầu tư chính thức — thuộc phạm vi Mục 4.4 của brief, chờ Chuyên gia Kinh tế/BA chốt.*

---

### 28.7. Rubric năng lực mới

Theo đúng khung 4 mức ở §8.2 (M1 Mới tập — M2 Biết làm — M3 Thành thạo — M4 Chuyên gia). Hai nhóm dưới đây bổ sung vào bảng §8.1, nâng tổng số nhóm năng lực lên tám.

#### NL-11 — Tư duy Công suất (Capacity-based)

| Mức | Mô tả hành vi quan sát được trong game | Bằng chứng định lượng |
| :--- | :--- | :--- |
| **M1 Mới tập** | Cố "bán thêm" bằng cách thêm nhân viên mà không thêm ghế/giờ; không mở Thẻ "Bảng Công suất" | ≥ 1 lần tuyển thêm nhân viên khi Utilization < 70% mà không tăng công suất; mở tooltip Utilization < 30% số lần có cảnh báo |
| **M2 Biết làm** | Biết đọc Utilization và Công suất khả dụng khi được nhắc; phản ứng khi Cảnh báo Công suất Lệch xuất hiện | Tính đúng Utilization sai số ≤ 10%; không để Cảnh báo Công suất Lệch kéo dài > 2 tuần mà không hành động |
| **M3 Thành thạo** | Chủ động dùng định giá theo khung giờ để lấp giờ vắng trước khi quyết định mở thêm công suất vật lý | Dùng What-If so sánh ≥ 2 kịch bản định giá trước ≥ 70% lần đổi giá; Utilization bình quân tăng ≥ 10 điểm % trong 3 tháng mà không tăng công suất vật lý |
| **M4 Chuyên gia** | Thiết kế cơ cấu giá/lịch để tối đa CM trên giờ công suất qua cả khung giờ cao điểm và thấp điểm, và chỉ mở thêm công suất khi có bằng chứng Utilization bền vững ≥ 85% | Mở thêm công suất ≥ 1 lần đúng lúc Utilization ≥ 85% ổn định ≥ 2 tuần (theo LO-76); giữ CM/giờ dương qua ≥ 1 cú sốc cầu giảm ≥ 15% |

#### NL-12 — Tư duy Vốn mạo hiểm/Burn (Burn-based)

| Mức | Mô tả hành vi quan sát được trong game | Bằng chứng định lượng |
| :--- | :--- | :--- |
| **M1 Mới tập** | Hoảng loạn cắt mọi chi phí tăng trưởng ngay khi thấy EBIT âm (phản xạ F&B áp sai sang SaaS); hoặc ngược lại, coi mọi mức Burn đều "ổn vì SaaS được phép lỗ" | Không đạt ngưỡng 4/5 ở mini-quiz cổng (§28.4b) trong lần thử đầu; ≥ 1 lần cắt toàn bộ ngân sách tăng trưởng ngay khi EBIT âm lần đầu dù Runway còn > 10 tháng |
| **M2 Biết làm** | Phân biệt được Runway SaaS và Cash Runway F&B khi được nhắc; tính đúng MRR/Churn cơ bản | Tính đúng Runway (SaaS) sai số ≤ 10%; trả đúng câu hỏi phân biệt 2 loại Runway trong mini-quiz |
| **M3 Thành thạo** | Chủ động dùng Thẻ Chẩn đoán Burn trước khi scale đội ngũ/chi tiêu; chỉ tăng Burn sau khi có tín hiệu Churn giảm ổn định | Không có lần scale ≥ 3 người cùng lúc khi Churn đang tăng trong 2 kỳ liên tiếp; giữ LTV:CAC ≥ 3 trong ≥ 2 kỳ đo |
| **M4 Chuyên gia** | Phân loại đúng "lỗ có chủ đích lành mạnh" và "đang thất bại thật" ở công ty của chính mình trước khi nó trở thành khủng hoảng Cảnh báo Cạn Vốn; đàm phán vòng gọi vốn dựa trên pha loãng tối ưu, không chỉ số tiền nhận được | Tự phát hiện và điều chỉnh (giảm Burn hoặc gọi vốn sớm) ≥ 1 lần trước khi Runway chạm ngưỡng Cảnh báo Cạn Vốn; chọn vòng gọi vốn có pha loãng thấp hơn ở cùng mức vốn nhận được ≥ 2/3 lần có lựa chọn |

> **Liên kết LO-80:** cả hai rubric trên **không** coi LTV:CAC là nguyên tắc riêng của F&B hay SaaS — M3/M4 ở NL-12 đòi hỏi giữ LTV:CAC ≥ 3 đúng như NL-5, chỉ khác cách tính LTV (công thức SaaS ở KN-44) và cách đọc chỉ số lỗ ròng.

### 28.8. Thứ tự học đề xuất giữa các mô hình kinh doanh

Xác nhận theo đúng tinh thần DEC-074 (thứ tự xây dựng kỹ thuật) nhưng từ góc độ **thứ tự học của người chơi**, hai việc không nhất thiết trùng nhau nên cần nêu rõ riêng ở đây:

| Bậc | Mô hình | Lý do sư phạm | Điều kiện mở (đề xuất) |
| :--- | :--- | :--- | :--- |
| **1 — Bắt buộc trước** | F&B **hoặc** Retail/Tiện lợi | Dạy nền CM/BEP/CCC — bộ khái niệm dễ tiếp cận nhất vì ánh xạ trực tiếp vào trực giác "mua rẻ bán đắt" đời thường; toàn bộ §0–§27 của tài liệu này được xây trên nền này | Không điều kiện — đây là ngành mặc định cho người chơi mới |
| **2 — Biến thể gần** | Dịch vụ cá nhân (Capacity-based) | Giữ nguyên "bán một đơn vị thu một khoản tiền", chỉ đổi đơn vị (giờ, không phải sản phẩm) và thêm giới hạn công suất — mức độ lệch trực giác **trung bình**, phù hợp làm bước đệm trước khi gặp lệch trực giác lớn ở SaaS | Đã đạt NL-1 ≥ M2 ở công ty ngành Bậc 1 (đã quen CM/giá) |
| **3 — Đảo ngược trực giác, cần nền vững** | Tech/SaaS (Burn-based) | Duy nhất đảo ngược quy tắc đã khắc sâu ("lỗ = xấu"); mở ngành này trước khi người chơi có phản xạ F&B/Retail đủ vững sẽ khiến Reorientation Prompt (§28.4a) không có gì để "định hướng lại" — không có trực giác cũ thì không có gì để sửa | Đã đạt NL-6 (Kỷ luật ra quyết định) ≥ M2 ở công ty ngành Bậc 1 hoặc 2, **và** vượt mini-quiz cổng §28.4b |
| — | E-commerce | Không thuộc phạm vi mục tiêu học tập của §28 (vẫn là Margin-based, không có trực giác mới cần chống nhầm lẫn) — có thể mở bất kỳ lúc nào sau Bậc 1, không ràng buộc thứ tự với Bậc 2/3 | Đã đạt NL-1 ≥ M2 |

> **Vì sao không đề xuất SaaS làm ngành thứ 2:** nghịch lý sư phạm là người chơi *càng giỏi* ở F&B (NL-6 cao) *càng dễ áp sai* phản xạ "lỗ là xấu" sang SaaS (đã giải thích ở §28.1) — nhưng người chơi đó cũng là người **có đủ nền để nhận ra và sửa** khi được Reorientation Prompt chỉ ra, miễn họ gặp SaaS SAU khi phản xạ đó đã đủ vững để có gì mà "định hướng lại". Mở SaaS làm ngành đầu tiên hoặc thứ 2 quá sớm (trước Dịch vụ cá nhân) bỏ qua bước đệm lệch trực giác trung bình, tăng rủi ro người chơi học sai cả hai hướng: hoặc mang phản xạ SaaS ("lỗ ổn") ngược về áp sai cho F&B sau đó, hoặc không tin "lỗ ổn" ở SaaS vì chưa có đủ kỷ luật số liệu để phân biệt lỗ lành mạnh và thất bại thật (§28.6).

### 28.9. Nhắc lại — yêu cầu gửi vai trò khác (không mở phạm vi mới ở đây)

Theo đúng phân công ở Mục 6 của `00f_brief_da_mo_hinh_kinh_doanh.md`: công thức Economic Profile Capacity-based/Burn-based đầy đủ (Mục 4.2/4.3 của brief) và hệ thống gọi vốn Seed/Series A/B (Mục 4.4) thuộc Chuyên gia Kinh tế — các số liệu minh họa ở §28.2–28.6 (ngưỡng Utilization, ngưỡng Churn "ổn định" cho phép scale, số liệu Post-Mortem §28.6) chờ Chuyên gia Kinh tế chốt và xác nhận nhất quán. Senior BA cần đưa Reorientation Prompt + mini-quiz cổng (§28.4a/b) vào Epic "Chọn Mô hình Kinh doanh" đã giao ở Mục 6 của brief, và xác nhận điều kiện mở ngành theo §28.8 vào Pre-Launch Setup. Tech Lead cần xác nhận HUD đọc đúng `BusinessModel` để đổi tên/điều kiện cảnh báo theo bảng ở §28.4c (Cảnh báo Mất Thanh khoản / Cảnh báo Công suất Lệch / Cảnh báo Cạn Vốn không dùng chung logic hiển thị).

---

## 29. GIÁO DỤC ĐA DẠNG ĐỊNH DẠNG F&B & KÊNH PHỤC VỤ LINH HOẠT (tích hợp Brief #07)

> Tài liệu nguồn ràng buộc: `00g_brief_da_dang_fnb_va_giao_hang.md` v1.0, Mục 5 — nhiệm vụ Giảng viên. Phần này không lặp lại số tham số của 5 `FnbFormat` hay công thức CM theo kênh chính xác (thuộc Chuyên gia Kinh tế, DEC-081/DEC-084, nhắc lại ở §29.8), chỉ thiết kế mục tiêu học tập, ba lớp giải thích, và — quan trọng nhất — **cơ chế để người chơi tự phát hiện bài học qua hệ quả**, không qua popup giảng giải.

### 29.1. Vì sao đây là bài học về Product-Channel Fit, không phải "mở thêm một tính năng doanh thu"

Rủi ro sư phạm lớn nhất của Brief #07 không phải là người chơi không biết cách bật giao hàng — UI bật/tắt kênh rất dễ dùng. Rủi ro là người chơi **suy luận sai một bước logic**: *"Thêm kênh bán = thêm doanh thu = luôn tốt."* Đây đúng với đơn hàng biên (thêm 1 đơn giao hàng cạnh đơn dine-in sẵn có, công suất bếp còn dư) nhưng **sai** khi người chơi đẩy quá xa (tỷ trọng giao hàng cao, công suất bếp bão hòa, hoặc định dạng không phù hợp giao hàng) — lúc đó kênh mới không cộng thêm lãi góp, nó **ăn vào** lãi góp đã có qua ba đường: hoa hồng nền tảng, bao bì, và tranh chấp công suất bếp với dine-in.

Khác với §28 (negative transfer giữa hai ngành khác nhau), đây là **một dạng sai lầm quen thuộc hơn trong đời thực kinh doanh Việt Nam**: rất nhiều quán ăn/quán lẩu thật đã "lên app" theo phong trào năm 2020-2022 rồi phát hiện biên lợi nhuận giao hàng âm hoặc cận biên, trong khi vẫn tưởng mình "bán được nhiều hơn". Vì đây là sai lầm **có thể quan sát trực tiếp bằng số liệu của chính người chơi** (không cần ẩn dụ liên ngành phức tạp như SaaS), nguyên tắc "học qua thất bại có kiểm soát" áp dụng ở dạng thuần túy nhất: **cho người chơi đẩy tỷ trọng giao hàng lên, để hệ quả tự hiện ra trên các chỉ số họ đã quen nhìn, rồi mới gọi tên bài học** — không chặn trước bằng gate quiz như §28.4 (ở đây rủi ro thấp hơn phá sản ngay, không cần chặn tiến trình, chỉ cần người chơi nhìn thấy số liệu đúng lúc).

### 29.2. Mục tiêu học tập mới (LO-81 → LO-84)

| Mã | Phát biểu mục tiêu (động từ đo được) | Bloom | Cơ chế game dạy nó | Cách đo đã học được |
| :--- | :--- | :--- | :--- | :--- |
| **LO-81** | **Tính** được Lãi góp theo kênh (CM_dinein / CM_takeaway / CM_delivery) từ cùng một món, và **giải thích** vì sao CM_delivery luôn thấp hơn CM_dinein ở cùng giá bán niêm yết — đúng tinh thần mục tiêu "giao hàng thay đổi biên lợi nhuận, không phải khuyến mãi miễn phí" | Áp dụng | Màn "CM theo kênh" (§29.3, KN-45) tách 3 cột cạnh nhau cho cùng một món, trừ trực tiếp hoa hồng nền tảng + bao bì + phần ship quán chịu ngay trước mắt người chơi | Tính đúng CM_delivery sai số ≤ 5% trong ≥ 2 lần thử; liệt kê đúng cả 3 khoản ăn mòn CM trong mini-quiz mở Thẻ "CM theo kênh" lần đầu |
| **LO-82** | **Đánh giá** mức độ phù hợp giữa định dạng F&B của mình và tỷ trọng giao hàng đang vận hành, và **dự đoán** hệ quả (tỷ lệ hủy/phàn nàn, CM giao hàng) khi đẩy tỷ trọng giao hàng vượt ngưỡng phù hợp của định dạng đó | Đánh giá | Thẻ Lệch Kênh (§29.4) — xuất hiện SAU KHI hệ quả đã hiện trong dữ liệu của chính người chơi, không cảnh báo trước khi đẩy tỷ trọng | Sau khi thấy Thẻ Lệch Kênh lần đầu (ở định dạng `deliverySuitability` Thấp/Trung bình), ≥ 70% người chơi giảm tỷ trọng giao hàng hoặc đầu tư nâng cấp đóng gói trong ≤ 1 tuần game; dự đoán đúng chiều CM khi mô phỏng tăng thêm 10% tỷ trọng giao hàng trong What-If ở ≥ 2/3 lần |
| **LO-83** | **Phân tích** đánh đổi công suất khi hàng đợi bếp dùng chung giữa dine-in và delivery, nhận ra đây là một dạng **utilization trade-off** tương tự Tỷ lệ sử dụng (KN-41, §28.5) đã học ở Dịch vụ cá nhân — nhưng công suất bị chia bởi nhiều kênh cạnh tranh, không phải một loại khách duy nhất | Phân tích | Thẻ Phân bổ Bếp (§29.5) hiện % thời gian bếp bận theo kênh và thời gian chờ dine-in thực đo, tăng rõ khi tỷ trọng delivery tăng ở cùng công suất bếp | Trong What-If, dự đoán đúng chiều thời gian chờ dine-in khi tăng tỷ trọng delivery ở ≥ 2/3 lần; trả đúng câu hỏi so sánh "giống/khác gì với Utilization ở Dịch vụ cá nhân" trong mini-quiz mở Thẻ Phân bổ Bếp lần đầu |
| **LO-84** | **Đánh giá** chính sách "ai chịu phí ship" (quán chịu toàn bộ / khách chịu toàn bộ / chia sẻ) bằng cách đối chiếu phần phí ship quán tự chịu như một dạng **Chi phí thu hút khách** (CAC, KN-11) và kiểm tra **LTV:CAC** (KN-12) của nhóm khách giao hàng — không chỉ nhìn doanh thu/số đơn tăng thêm | Đánh giá | Màn Cấu hình Chính sách Ship (§29.6) có nút "Xem như CAC" tái dùng đúng công thức/microcopy LTV:CAC đã học ở KN-11/12 (M-14), áp cho nhóm khách giao hàng | Không giữ chính sách "quán chịu 100% phí ship" quá 1 tháng game nếu LTV:CAC của nhóm khách giao hàng < 1,5, ở ≥ 70% trường hợp theo dõi; tính đúng LTV:CAC nhóm khách giao hàng sai số ≤ 10% trong ≥ 2 lần thử |

> **Vị trí trong khung năng lực:** LO-81 thuộc **NL-1 (Kinh tế đơn vị & Định giá)** — mở rộng CM đã học từ "một món, một giá" sang "một món, nhiều kênh, nhiều mức CM". LO-82 thuộc **NL-6 (Kỷ luật ra quyết định)**. LO-83 thuộc **NL-11 (Tư duy Công suất, §28.7)** — đây là bằng chứng cho thấy NL-11 không chỉ áp dụng cho Dịch vụ cá nhân mà xuyên cả vào một ngành Margin-based như F&B khi có ràng buộc công suất dùng chung. LO-84 thuộc **NL-5 (Khách hàng & Tăng trưởng)**, neo lại đúng nguyên tắc LTV:CAC ≥ 3 đã dạy ở LO-21…LO-23, theo đúng tinh thần "không phải mọi quy tắc đều đổi khi đổi ngữ cảnh" đã nêu ở §28.3.

### 29.3. Ba lớp giải thích cho 3 khái niệm mới (KN-45 → KN-47)

Theo đúng quy ước 3 lớp ở §5.1.

---

#### KN-45. Lãi góp theo kênh (Channel Contribution Margin)

* **(a) Trực giác:** giống bán cùng một tô phở qua hai "cửa": một cửa khách tự đến bàn lấy (không ai đứng giữa thu phần trăm), một cửa có "người trung gian" giao hàng đứng giữa — họ thu hoa hồng, bạn phải tự mua thêm hộp đựng, và thường phải trả thêm tiền ship. Giá bán trên hóa đơn giống nhau, nhưng tiền thực về túi bạn khác nhau rõ rệt.
* **(b) Quy tắc ngón tay:** *"Giá bán giống nhau không có nghĩa lãi góp giống nhau — hỏi kênh này có 'người ăn phần trăm' ở giữa trước khi so sánh hai kênh bằng doanh thu."*
* **(c) Công thức:**
  ```
  CM_dinein    = Giá bán − COGS − Chi phí biến đổi dine-in
  CM_takeaway  = Giá bán − COGS − Bao bì mang đi
  CM_delivery  = Giá bán − COGS − Bao bì giao hàng − (Giá bán × %Hoa hồng nền tảng) − Phần phí ship quán chịu
  ```
* **Microcopy tooltip:**
  > **Lãi góp theo kênh (CM theo kênh)**
  > Món này bán {price} đồng ở mọi kênh. Dine-in giữ lại {cm_dinein} đồng. Giao hàng, sau hoa hồng nền tảng {commission_pct}%, bao bì {packaging_cost} đồng và phần ship bạn chịu {ship_subsidy} đồng, chỉ còn giữ lại {cm_delivery} đồng — **giao hàng không "miễn phí" đối với quán, dù khách không thấy khoản nào trong số này.**

---

#### KN-46. Độ phù hợp kênh — sản phẩm (Product-Channel Fit)

* **(a) Trực giác:** giống việc gửi một bát lẩu đang sôi đi 20-30 phút bằng xe máy — tới nơi nước đã nguội, rau đã ngấm mềm nhũn, khách nhận được một món khác hẳn món họ vừa đặt trên ảnh. Một món "chịu được" việc đóng hộp và di chuyển, một món không — bất kể quán có "lên app" giỏi tới đâu.
* **(b) Quy tắc ngón tay:** *"Bán được tại chỗ không có nghĩa giao hàng cũng 'bán được' đúng chất lượng — hỏi món của bạn có sống sót qua 20-30 phút trong hộp không, trước khi hỏi tới phí ship."*
* **(c) "Công thức" (ngưỡng định hướng, không phải hàm số đóng — Chuyên gia Kinh tế chốt số chính xác):**
  ```
  Tỷ lệ hủy đơn/phàn nàn giao hàng = f(Tỷ trọng giao hàng, deliverySuitability của FnbFormat)
  → f tăng dần theo tỷ trọng giao hàng; tốc độ tăng nhanh hơn hẳn ở deliverySuitability = Thấp
  ```
  Quán lẩu (`deliverySuitability = Thấp`) có ngưỡng khuyến nghị tỷ trọng giao hàng thấp hơn hẳn Quán nước/Quán ăn vặt (`Cao`) — số ngưỡng chính xác (brief #07 Mục 5 gợi ý mốc cảnh báo quanh 40% cho Quán lẩu) **[GIẢ ĐỊNH, chờ Chuyên gia Kinh tế xác nhận]**.
* **Microcopy tooltip** (chỉ hiện khi người chơi chủ động mở "Vì sao?" ở Thẻ Lệch Kênh, xem §29.4 — không chủ động đẩy xuống màn hình chính):
  > **Độ phù hợp kênh (Product-Channel Fit)**
  > Lẩu cần ăn nóng ngay, khó đóng hộp nguyên trạng — đó là lý do {format_name} của bạn được đánh giá độ phù hợp giao hàng **Thấp**. Không phải "không được giao hàng", mà là giao hàng ở đây vốn đã bất lợi hơn các định dạng khác trước khi tính đến tiền — đẩy tỷ trọng giao hàng cao sẽ lộ rõ bất lợi đó qua tỷ lệ hủy/phàn nàn, không phải lỗi vận hành của riêng bạn.

---

#### KN-47. Hàng đợi bếp dùng chung & Đánh đổi công suất liên kênh (Shared Kitchen Capacity)

* **(a) Trực giác:** giống một đầu bếp duy nhất, nhận đơn đổ về từ hai cửa cùng lúc — khách ngồi tại bàn gọi món, và đơn giao hàng cũng đổ vào đúng cùng một hàng chờ bếp đó. Không có "làn riêng": thêm một đơn giao hàng nghĩa là một khách đang ngồi tại bàn phải chờ lâu hơn một chút.
* **(b) Quy tắc ngón tay:** *"Nhận thêm đơn giao hàng không miễn phí về thời gian bếp — nó rút bớt 'suất bếp' đang dành cho khách ngồi tại quán, trừ khi bạn đầu tư bếp riêng cho giao hàng."*
* **(c) Công thức — liên hệ trực tiếp Utilization Rate (KN-41, §28.5):**
  ```
  Utilization_bếp = (Giờ bếp bận dine-in + Giờ bếp bận delivery) / Công suất bếp khả dụng
  Thời gian chờ dine-in tăng khi Utilization_bếp vượt ngưỡng bão hòa
  ```
  Đây là **cùng một họ khái niệm Capacity-based** đã học ở §28 cho Dịch vụ cá nhân, nhưng ở một biến thể mới: Dịch vụ cá nhân chia công suất (ghế/giờ) cho **một loại khách**, còn ở đây công suất bếp bị **nhiều kênh cạnh tranh cùng một nguồn lực** — người chơi cần nhận ra sự tương đồng (vẫn là utilization, vẫn có ngưỡng bão hòa) và sự khác biệt (ở đây có thể giải quyết bằng cách giới hạn một kênh, không chỉ bằng mở thêm giờ/ghế).
* **Microcopy tooltip:**
  > **Hàng đợi bếp dùng chung**
  > Bếp của bạn đang bận {utilization_pct}% thời gian, trong đó {delivery_share_of_kitchen}% là đơn giao hàng. Khách dine-in đang chờ trung bình {wait_time} phút — tăng thêm so với {wait_time_baseline} phút khi chưa nhận giao hàng. Đây không phải lỗi phục vụ chậm — bếp của bạn chỉ có một hàng đợi cho cả hai kênh.

---

### 29.4. Khoảnh khắc gameplay — Quán lẩu đẩy tỷ trọng giao hàng vượt ngưỡng

Thiết kế theo đúng nguyên tắc "không biến game thành bài giảng": bài học KHÔNG được dạy bằng cảnh báo trước khi người chơi hành động, mà bằng cách cho hệ quả hiện ra trên các chỉ số người chơi **đã quen nhìn** trước, rồi mới gọi tên nó.

1. **Không chặn, không cảnh báo trước.** Người chơi tự do kéo tỷ trọng nhận đơn giao hàng (bật/tắt nền tảng giao hàng mock) lên bất kỳ mức nào, bất kỳ lúc nào — đúng tinh thần DEC-082 ("không hard-lock, dạy bằng hệ quả số liệu").
2. **Hệ quả chảy qua đúng các màn hình đã có, không thêm UI mới ở bước này.** Khi tỷ trọng giao hàng của Quán lẩu vượt ngưỡng khuyến nghị (quanh 40% — số do Chuyên gia Kinh tế chốt, DEC-082/brief #07 Mục 5) và duy trì liên tục ≥ 3 ngày game, ba chỉ số đã quen thuộc tự thay đổi mà không có popup giải thích đi kèm ngay lúc đó:
   * Biểu đồ CM theo kênh (đã học ở LO-81) — CM_delivery tụt thêm vì tỷ lệ hoàn tiền/hủy đơn tăng;
   * Điểm đánh giá trên nền tảng giao hàng mock (sao, đã có sẵn trong HUD từ M0) — tụt do khách phàn nàn lẩu nguội/tràn nước khi tới tay;
   * Thời gian chờ dine-in (đã học ở §29.5) — tăng vì bếp bận xử lý đơn giao hàng dồn vào cùng hàng đợi.
3. **Thẻ Lệch Kênh — xuất hiện SAU hệ quả, không chặn tiến trình, tóm tắt bằng số liệu của chính người chơi** (đúng khuôn Post-Mortem rút gọn, không phải mini-lecture):
   > **Thẻ Lệch Kênh**
   > 5 ngày qua, tỷ trọng giao hàng của bạn là {delivery_share}%. Tỷ lệ hủy đơn giao hàng tăng từ {old_cancel_pct}% lên {new_cancel_pct}%. CM giao hàng giảm từ {old_cm} xuống {new_cm} đồng/đơn. Điểm đánh giá trên nền tảng giảm {rating_drop} sao.
   > [Giảm tỷ trọng nhận đơn giao hàng] · [Đầu tư Hộp giữ nhiệt cải tiến] · [Để sau]
4. **Hai hành động trực tiếp, không có hành động "chỉ đọc hiểu rồi đóng".** "Giảm tỷ trọng nhận đơn giao hàng" tác động ngay tới cấu hình nhận đơn; "Đầu tư Hộp giữ nhiệt cải tiến" là một nâng cấp trả phí nâng trần `deliverySuitability` hiệu dụng lên một bậc (không xóa bỏ hoàn toàn bất lợi, chỉ giảm tốc độ tăng tỷ lệ hủy đơn) — cả hai đều là quyết định đo được cho LO-82, không phải nút "Đã hiểu" vô nghĩa.
5. **"Vì sao?" là tùy chọn, không bắt buộc.** Chỉ người chơi muốn hiểu sâu hơn mới mở được microcopy KN-46 (Product-Channel Fit) ở cuối Thẻ — giữ đúng nguyên tắc "giải thích bao nhiêu là đủ", không ép đọc lý thuyết trước khi được hành động.
6. **Escalation nếu người chơi lặp lại hành vi (bỏ qua Thẻ ≥ 2 lần, vẫn đẩy tỷ trọng giao hàng cao):** mở một Post-Mortem đầy đủ theo khung 6 phần ở §6.2 (không soạn sẵn ở đây — dùng chính dữ liệu đã tích lũy của người chơi, đúng nguyên tắc "giải phẫu bằng số liệu của chính họ"), chỉ kích hoạt khi hệ quả đủ lớn để ảnh hưởng EBIT quán, tránh lạm dụng Post-Mortem cho sai lầm nhỏ.

### 29.5. Bài học đánh đổi công suất bếp dùng chung — Thẻ Phân bổ Bếp

Nối trực tiếp với KN-47 và khung Capacity-based đã dạy ở §28 cho Dịch vụ cá nhân, nhưng áp dụng khác: ở đây người chơi không mở thêm "ghế" mà quản lý **tỷ trọng kênh trên cùng một hàng đợi**.

* **Trigger:** Thẻ Phân bổ Bếp mở lần đầu khi Utilization_bếp (KN-47) vượt một ngưỡng bão hòa trong ≥ 2 ngày liên tiếp ở bất kỳ định dạng F&B nào có nhận giao hàng — không riêng Quán lẩu, vì đây là hệ quả của cấu trúc hàng đợi dùng chung, không phải của định dạng.
* **Nội dung Thẻ:** biểu đồ cột đôi (giờ bếp bận dine-in vs delivery) theo khung giờ trong ngày, cộng đường thời gian chờ dine-in thực đo — tái dùng đúng kiểu biểu đồ "theo khung giờ" đã dạy ở Thẻ "Công suất tuần" (§28.2, LO-74) để giảm tải nhận thức bằng cách tái dùng định dạng trực quan quen thuộc, chỉ đổi trục dữ liệu.
* **Quyết định đi kèm, không chỉ hiển thị:** 2 lựa chọn — "Giới hạn số đơn giao hàng/giờ cao điểm" (ưu tiên dine-in ở peak, nhận delivery bù vào giờ trũng — liên hệ ngược LO-75 về lấp giờ vắng) hoặc "Đầu tư Khu bếp giao hàng riêng" (nâng cấp trả phí theo DEC-085, tách 2 hàng đợi — chỉ mở khóa ở mốc sau, không phải M0-M2).
* **Mini-quiz liên ngành (không chặn, chỉ đo transfer):** sau khi mở Thẻ lần đầu, một câu hỏi duy nhất xuất hiện: *"Utilization bếp dùng chung giống và khác gì với Utilization bạn đã thấy ở quán dịch vụ cá nhân?"* — đáp án đúng xác nhận cả hai là **cùng một khái niệm ứng dụng ở hai bối cảnh**, không phải hai công thức tách biệt phải học lại từ đầu. Đây là chỉ số đo chuyển giao (transfer) bổ sung, cùng loại với SA-09/T-20 đã có ở phụ lục kiểm tra (nay §31, mục kiểm tra #10).

### 29.6. Bài học chính sách "ai chịu phí ship" — tái dùng lăng kính CAC/LTV

Cố ý **không tạo một khái niệm mới** cho phần này để kiểm soát tải nhận thức — đây là một ứng dụng của KN-11 (CAC) và KN-12 (LTV:CAC) đã học, không phải kiến thức mới cần 3 lớp giải thích riêng.

* **Màn Cấu hình Chính sách Ship:** 3 lựa chọn — Quán chịu toàn bộ / Khách chịu toàn bộ / Chia sẻ (quán chịu X%). Đổi lựa chọn, CM_delivery (KN-45) hiện lại ngay lập tức theo đúng công thức đã học — không có độ trễ, để người chơi thấy quan hệ nhân-quả tức thì.
* **Nút "Xem như CAC":** chỉ xuất hiện khi quán chịu ≥ 50% phí ship. Bật nút này tái dùng đúng UI/microcopy đã dạy ở M-14 (chiến dịch marketing, KN-11/12): phần phí ship quán tự chịu được gắn nhãn là một khoản "mua khách" tương tự chi phí marketing, và màn hình tính ngay LTV:CAC cho nhóm khách giao hàng bằng công thức đã học, không có công thức mới.
* **Vì sao tái dùng, không thiết kế mới:** nếu đây là một màn hình/khái niệm hoàn toàn mới, người chơi phải học lại từ đầu "khoản chi này có phải CAC không". Bằng cách gắn thẳng vào UI/microcopy đã quen, bài học trở thành: *"Phí ship bạn chịu để giữ khách cũng là một khoản mua khách — hỏi LTV:CAC như bạn đã hỏi với mọi chiến dịch marketing khác, đừng coi 'miễn phí ship' là một loại chi phí khác biệt, đứng ngoài kỷ luật LTV:CAC."*
* **Không popup chặn, chỉ gắn hệ quả vào đúng tooltip đã học:** nếu LTV:CAC nhóm khách giao hàng tụt dưới 1,5, tooltip hiện ra là **chính tooltip KN-12 đã học** ("Dưới 1,5 là bạn đang mua khách bằng lỗ"), không viết lại bằng từ ngữ mới — giữ tính nhất quán thuật ngữ xuyên toàn bộ tài liệu.

### 29.7. Kiểm soát tải nhận thức & thứ tự mở khóa

| Thứ tự | Nội dung mở khóa | Điều kiện | Lý do giãn |
| :--- | :--- | :--- | :--- |
| 1 | Chọn `FnbFormat` lúc thành lập + CM_dinein cơ bản (không có kênh khác) | Ngày 0 | Giữ đúng mức độ phức tạp của §0–§16 gốc — chưa giới thiệu kênh |
| 2 | Bật kênh Takeaway | Sau khi đạt NL-1 ≥ M1 (đã hiểu CM cơ bản 1 kênh) | Takeaway gần với dine-in nhất (chỉ thêm bao bì), bước đệm nhẹ trước khi vào Delivery phức tạp hơn |
| 3 | Bật kênh Delivery + Màn CM theo kênh (KN-45, LO-81) | Sau khi đạt NL-1 ≥ M2 | CM theo kênh là khái niệm chính, cần nền CM vững trước |
| 4 | Thẻ Lệch Kênh (KN-46, LO-82) và Thẻ Phân bổ Bếp (KN-47, LO-83) | Kích hoạt tự động theo hệ quả dữ liệu (§29.4/§29.5), không theo mốc thời gian cố định | Hai thẻ này KHÔNG nên bị ép xuất hiện quá sớm bằng lịch cố định — chúng chỉ có ý nghĩa khi có đủ dữ liệu hệ quả thật của người chơi, ép hiện sớm sẽ biến chúng thành popup lý thuyết khô, đi ngược chính nguyên tắc thiết kế ở §29.4 |
| 5 | Màn Cấu hình Chính sách Ship + lăng kính "Xem như CAC" (§29.6) | Sau khi đã chạy ≥ 1 chiến dịch marketing (đã học KN-11/12 ở M-14) | Bắt buộc học CAC/LTV ở ngữ cảnh gốc trước khi tái dùng ở ngữ cảnh ship — tránh học hai khái niệm "giống nhau" cùng lúc mà không biết cái nào là gốc |

> **Giới hạn always-on không đổi:** cả 3 cơ chế mới (CM theo kênh, Thẻ Lệch Kênh, Thẻ Phân bổ Bếp) đều là **thẻ/mini-report mở theo yêu cầu hoặc theo trigger**, không thêm vào nhóm chỉ số always-on (vẫn ≤ 5, theo mục kiểm tra #4 ở §31) — tránh lặp lại rủi ro "wall of numbers" đã cảnh báo ở §28.4/§28.5 khi nhiều ngành chồng lên nhau.

### 29.8. Nhắc lại — yêu cầu gửi vai trò khác (không mở phạm vi mới ở đây)

Theo đúng phân công ở Mục 5 của `00g_brief_da_dang_fnb_va_giao_hang.md`: số tham số chính xác cho 5 `FnbFormat` (độ nhạy mặt bằng, thời gian chiếm bàn, `deliverySuitability`), công thức CM theo kênh đầy đủ, ngưỡng cảnh báo tỷ trọng giao hàng cho từng định dạng (DEC-081/DEC-082/DEC-084) thuộc Chuyên gia Kinh tế — các số minh họa ở §29.2–29.6 (ngưỡng 40% cho Quán lẩu, các con số trong Thẻ Lệch Kênh) đều đánh dấu **[GIẢ ĐỊNH]** chờ xác nhận. Senior BA cần đưa Thẻ Lệch Kênh, Thẻ Phân bổ Bếp, Màn Cấu hình Chính sách Ship vào Epic "Định dạng F&B & Kênh phục vụ" (E-36) với AC cụ thể cho trigger/ngưỡng; xác nhận HUD không vượt giới hạn always-on theo §29.7. Tech Lead cần xác nhận `Order.channel`, hàng đợi bếp dùng chung (DEC-085), và `DeliveryPlatformAdapter` mock phát đúng sự kiện telemetry để trigger Thẻ Lệch Kênh/Thẻ Phân bổ Bếp theo điều kiện đã nêu ở §29.4/§29.5, không theo mốc thời gian cố định.

---

## 30. HỌC QUA QUAN SÁT TRONG "PHỐ SỐNG ĐỘNG" (tích hợp Brief #09)

> Tài liệu nguồn ràng buộc: `00i_brief_pho_song_dong.md`, Mục 3 (DEC-103 hành trình khách; DEC-104 client chỉ trình diễn; DEC-105 số liệu ngày khớp tổng sự kiện khách; **DEC-106 sự cố phải có giá trị dạy học, Giảng viên duyệt từng sự cố**; DEC-109 MVP 1 phố × 1–3 quán × vài chục khách × 5–8 loại sự cố) và Mục 4 (nhiệm vụ Giảng viên). Phần này không định nghĩa xác suất, tham số hay công thức kinh tế của sự cố (thuộc Economist, nhắc lại ở §30.9); mọi con số minh họa đánh dấu **[GIẢ ĐỊNH]**.

### 30.1. Vì sao đây là thay đổi sư phạm lớn, và người học là ai

**Cơ hội:** từ trước tới nay (§0–§29) bài học đến qua *con số* (thẻ, biểu đồ, Post-Mortem). Phố sống động cho một kênh học mới: **thị giác-hành vi** (thấy khách quay đi), trực quan hơn nhiều so với "tỷ lệ bỏ về 18%". Với người mới, nhìn thấy hàng dài và khách quay lưng gây ấn tượng hơn mọi tooltip.

**Rủi ro sư phạm (ba cái):**
1. **Xem cho vui (spectator trap):** cảnh đẹp, người chơi ngắm mà không rút ra gì. Người ngắm ≠ người hiểu.
2. **Thiên lệch nổi bật (salience bias):** cái *nhìn thấy rõ* bị coi là cái *quan trọng nhất*. Cảnh đông trông như "ăn nên làm ra" trong khi CM thấp; khách bỏ đi *trước cửa* (không bao giờ vào hàng) thì vô hình.
3. **Quá tải nhận thức:** vài chục NPC + biểu tượng + sự cố + HUD cùng lúc = "wall of numbers" phiên bản chuyển động (§7.3).

**Người chơi mục tiêu & mốc năng lực (giữ nguyên persona §1):** người mới đã qua Onboarding §7.5 (hiểu CM cơ bản, biết doanh thu ≠ tiền mặt). Không cần biết trước khái niệm tồn kho/công suất — sự cố đầu tiên chính là cách dạy chúng. **Sau ~2–3 giờ chơi tích lũy [GIẢ ĐỊNH]**, người chơi làm được: (i) chỉ ra *chỗ nghẽn* trong hành trình khách của quán mình; (ii) ước lượng được số tiền mất vì khách quay đi; (iii) nêu được một phương án dự phòng cho kênh thanh toán/nguyên liệu; (iv) chứng minh bằng số rằng đòn bẩy mình chọn có tác dụng (không chỉ "thấy có vẻ đỡ hơn").

### 30.2. Vòng học quan sát: Quan sát → Giả thuyết → Thử đòn bẩy → Xác nhận bằng số (O-H-T-X)

Áp dụng chu trình Kolb (kinh nghiệm cụ thể → quan sát phản tư → khái quát → thử nghiệm) ở nhịp **phút game**, không phải nhịp "đọc xong rồi làm".

| Bước | Người chơi làm gì | Hệ thống hỗ trợ (kéo, không đẩy) | Không được làm |
| :--- | :--- | :--- | :--- |
| **O — Quan sát** | Thấy hiện tượng lặp: hàng dài, khách quay đi, QR báo lỗi, shipper đứng chờ | Khách ở trạng thái bất thường được **nhấn nhẹ bằng chuyển động/biểu tượng cảm xúc** (xem §30.6, lớp L1); **Xem lại 60 giây game** (replay từ event stream, DEC-104) để nhìn kỹ lại điều vừa xảy ra | Không popup "Bạn có hàng dài!"; không tô đỏ tất cả mọi thứ |
| **H — Giả thuyết** | Tự hỏi "vì sao?" và (tùy chọn) **ghim một hiện tượng** vào Sổ quan sát, chọn nhãn nguyên nhân dự đoán từ danh sách 3–5 nhãn (có cả nhãn nhiễu: "giá cao", "bếp chậm", "thiếu thu ngân", "hết món", "mưa") | Sổ quan sát là một dòng ghi nhanh, không phải form dài; chọn sai **không bị phạt**, chỉ ghi nhận | Không tô sáng nhãn đúng; không tự điền giả thuyết hộ |
| **T — Thử đòn bẩy** | Đổi **một** đòn bẩy nhỏ, đảo ngược được (thêm 1 ca thu ngân, bật QR dự phòng, đặt tồn kho an toàn, đổi giá 5%) | Tua nhanh 1 giờ ca; so sánh "cùng khung giờ hôm qua" song song | Không chặn người chơi đổi 2–3 đòn bẩy cùng lúc, nhưng ghi nhận để Post-Mortem nói rõ "không tách được nguyên nhân" (xem LO-91) |
| **X — Xác nhận bằng số** | Chạm vào hiện tượng → đọc **một** con số của chính mình ("Hôm nay 7 khách quay đi ≈ 196.000đ CM mất [GIẢ ĐỊNH]"), so với ca trước | **Bộ đếm bằng chứng** 3 tầng nội dung (đếm → quy ra tiền → nguyên nhân), mở dần theo nhu cầu; số lấy từ event stream, đối chiếu khớp số liệu ngày (DEC-105) | Không hiện công thức đầy đủ ngay; không chặn tiến trình khi người chơi bỏ qua bước X |

**Ba nguyên tắc cứng của thiết kế quan sát:**
1. **Pull, not push:** thông tin số chỉ xuất hiện khi người chơi *chạm* vào hiện tượng (hoặc ở Sổ cái ngày cuối ngày). Cảnh luôn đứng trước số.
2. **Một hiện tượng – một con số – một đòn bẩy:** mỗi lần chạm chỉ trả về một đại lượng và gợi ý tối đa một nhóm đòn bẩy liên quan. Cấm nhồi thêm.
3. **Cảnh phải trung thực với dữ liệu (representativeness):** client chỉ trình diễn (DEC-104), nhưng nếu ngân sách đồ họa buộc vẽ ít khách hơn thực (LOD/culling), người chơi sẽ học sai ("quán vắng" vì bị cắt khách). Yêu cầu: (a) sự kiện **bỏ về/thanh toán lỗi/hết hàng luôn được vẽ** dù đã rút gọn đám đông nền; (b) nếu rút gọn, UI nói rõ "mỗi hình đại diện k khách" hoặc hiển thị bộ đếm thực. Đây là yêu cầu giáo dục, không chỉ kỹ thuật.

**Ba ví dụ minh họa (từ cảnh → giả thuyết → đòn bẩy → số xác nhận):**

| Cảnh quan sát | Giả thuyết tự rút ra | Đòn bẩy thử | Số xác nhận | Bài học |
| :--- | :--- | :--- | :--- | :--- |
| Giờ trưa văn phòng, hàng trước quầy dài ra, 3 khách nhìn đồng hồ rồi quay đi; sau quầy thu ngân vẫn thong thả nhưng bếp ngập phiếu | "Mình mất khách vì chờ, mà nghẽn ở bếp chứ không ở thu ngân" | Thêm 1 phụ bếp ca trưa (không thêm thu ngân) | Khách quay đi/giờ cao điểm: 7 → 2; thời gian chờ trung bình 11 → 6 phút [GIẢ ĐỊNH]; CM tăng > chi phí phụ bếp | Nút thắt cổ chai (KN-48): công suất cả hệ thống = công suất ở **bước chậm nhất** |
| Khách tới quầy trả bằng QR, màn hình xoay mãi; 2 khách móc ví không có tiền mặt, bỏ đi, 1 khách chờ rồi thanh toán trễ | "Mình phụ thuộc hoàn toàn vào QR; khi nó lỗi, tiền không vào được" | Bật máy POS/tiền mặt dự phòng, hoặc chấp nhận chuyển khoản qua ngân hàng khác | Hôm có lỗi: doanh thu mất ≈ (số phút lỗi × doanh thu/phút × % khách chỉ dùng QR); lần lỗi sau có dự phòng mất ≈ 0 | Rủi ro điểm đơn lẻ (KN-49) |
| Shipper đứng chờ trước cửa 6–8 phút trong khi bàn trong quán cũng có 3 khách đang chờ món | "Cả hai nhóm đang chờ cùng một bếp" | Giới hạn đơn giao hàng/giờ cao điểm (Thẻ Phân bổ Bếp, §29.5) | Chờ dine-in giảm, shipper chờ giảm | Hàng đợi bếp dùng chung (KN-47, đã có) — **học bằng mắt trước, số sau** |

### 30.3. Mục tiêu học tập mới (LO-85 → LO-92)

| Mã | Phát biểu mục tiêu (động từ đo được) | Bloom | Cơ chế game dạy nó | Cách đo đã học được |
| :--- | :--- | :--- | :--- | :--- |
| **LO-85** | **Chẩn đoán** nút thắt trong hành trình khách (xếp hàng / gọi món / bếp / thu ngân / bàn) từ cảnh quan sát, và **ước lượng** doanh thu/CM mất do khách bỏ về vì chờ | Phân tích | INC-01 (§30.4); Bộ đếm bằng chứng "khách quay đi" | Chọn đúng bước nghẽn ở ≥ 2/3 tình huống; ước lượng CM mất sai số ≤ 25% so với Sổ cái ngày [GIẢ ĐỊNH] |
| **LO-86** | **Đánh giá** mức rủi ro phụ thuộc vào một kênh thanh toán và **chọn** phương án dự phòng có chi phí hợp lý so với tổn thất kỳ vọng | Đánh giá | INC-03; lựa chọn dự phòng thanh toán | Sau INC-03 đầu tiên, ≥ 70% người chơi bật dự phòng hoặc giảm tỷ trọng một kênh trong ≤ 1 tuần game; tính được tổn thất kỳ vọng đúng bậc độ lớn |
| **LO-87** | **So sánh** chi phí hết hàng (mất khách/mất CM) với chi phí giữ tồn kho an toàn (hao hụt, vốn chôn) và **đặt** mức tồn kho an toàn cho món bán chạy | Áp dụng | INC-02; chỉnh mức tồn kho an toàn | Mức tồn kho đặt cho top-2 món cao hơn món ít bán ở ≥ 70% trường hợp; không đẩy DIO tăng quá ngưỡng cảnh báo (KN-03) vì "sợ hết hàng" |
| **LO-88** | **Phân biệt** hai nguyên nhân cùng triệu chứng hàng dài — nhu cầu tăng đột ngột vs. công suất giảm đột ngột — và **chọn** biện pháp đệm tương ứng (ca tạm, giới hạn kênh, dự phòng nhân sự) | Phân tích | INC-04, INC-05 | Chẩn đoán đúng nguyên nhân ở ≥ 2/3 tình huống cặp; không thuê cố định thêm người chỉ vì một cơn đỉnh đơn lẻ |
| **LO-89** | **Dự đoán** độ trễ của hậu quả uy tín (sao/đánh giá → lưu lượng khách vài ngày sau) và **giải thích** vì sao phục hồi chậm hơn suy giảm **[CHỜ E-5: bỏ vế này nếu Economist giữ độ trễ đối xứng]** | Hiểu → Phân tích | INC-07 (chuỗi chờ lâu → phàn nàn → điểm → lưu lượng) | Dự đoán đúng chiều và độ trễ (ngày) trong What-If ở ≥ 2/3 lần; không đọc "hôm nay vắng" thành "hôm nay có lỗi" khi nguyên nhân là 1–2 tuần trước |
| **LO-90** | **Nhận ra** hàng đợi bếp dùng chung từ biểu hiện thị giác (shipper chờ + khách bàn chờ cùng lúc) trước khi mở Thẻ Phân bổ Bếp | Hiểu → Áp dụng | INC-06 (nối KN-47, LO-83) | Tỷ lệ người chơi chủ động giới hạn đơn giao hàng **trước** khi Thẻ Phân bổ Bếp tự mở ≥ 40% [GIẢ ĐỊNH] |
| **LO-91** | **Vận dụng** vòng O-H-T-X: nêu giả thuyết trước khi đổi đòn bẩy, đổi từng đòn bẩy một khi có thể, và **xác nhận** bằng số của chính mình (không tin vào cảm giác "đỡ hơn") | Đánh giá | Sổ quan sát; so sánh cùng khung giờ; Bộ đếm bằng chứng | Chỉ số "Kỷ luật thử nghiệm": ≥ 60% sự cố được xử lý có giả thuyết ghi trước + ≤ 1 đòn bẩy/lần đổi + có xem số xác nhận sau [GIẢ ĐỊNH]; thuộc **NL-6** |
| **LO-92** | **Đọc** dãy phố như một phễu khách (đi qua → nhìn → vào → mua), nhận ra **khách chỉ nhìn rồi đi qua không để lại dấu vết trong sổ sách**, và phân biệt "kéo thêm người qua đường" với "tăng tỷ lệ vào quán" | Phân tích | Camera toàn phố; bộ đếm phễu (kéo, bậc U5); INC-08 | Chọn đòn bẩy nhắm đúng tầng phễu (biển hiệu/giá/hàng chờ thay vì chỉ quảng cáo) ở ≥ 2/3 tình huống; thuộc **NL-5** |

> **Vị trí trong khung năng lực:** LO-85/87/88/90 thuộc **NL-11 (Tư duy Công suất, §28.7)** và NL-1; LO-86/89 thuộc **NL-3 (Dòng tiền & rủi ro)**/NL-5; LO-91 thuộc **NL-6**; LO-92 thuộc **NL-5**. Không tạo năng lực mới; chỉ thêm *nguồn bằng chứng* (hành vi quan sát) cho các NL có sẵn, đúng quy tắc bằng chứng kép §8.3.

### 30.4. Mỗi sự cố dạy điều gì

#### 30.4.1. Danh mục sự cố giáo dục (mã tạm INC-01…INC-08, đủ cho DEC-109 "5–8 loại")

Mỗi sự cố phải có **dấu vết dự báo (foreshadow)** quan sát được trước hậu quả, và **xác suất phụ thuộc vào trạng thái của chính người chơi** (không ngẫu nhiên thuần túy) — để người chơi có thể rút ra quy luật, không phải đoán may rủi.

| Mã | Sự cố (nguồn trong Brief #09) | Điều kiện kích hoạt (Economist chốt tham số) | Dấu vết dự báo (có thể thấy) | KN / LO | **Khoảnh khắc aha** | Bậc | LO đã duyệt (BR-049) |

| :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| **INC-01** *(≙ INC-L01)* | **Hàng dài & khách bỏ về** ("chờ lâu bỏ về") | Utilization bước nghẽn cao + `θ_balk`/`L_tol` | Hàng chờ tăng dần ≥ 2 phút; khách nhìn đồng hồ, dậm chân | KN-48 / LO-85 | "Thêm người ở **chỗ khách đứng chờ**, không phải chỗ mình *tưởng* là chậm — và tôi thấy ngay 7 khách quay đi = 196.000đ" | U1 | **Có** (LO-85) |
| **INC-02** *(≙ INC-L03)* | **Hết nguyên liệu giữa ca** | Tồn kho < nhu cầu giờ cao điểm (do mức đặt hàng/tồn kho an toàn của người chơi) | Kệ/nồi nguyên liệu vơi dần, chip "sắp hết" ở khu bếp (chỉ khi người chơi nhìn bếp) | KN-50 / LO-87 | "DIO thấp trông rất đẹp, nhưng khách đòi món bán chạy nhất và nhân viên lắc đầu. **Hết hàng rẻ mà đắt**" | U2 | **Có** (LO-87) |
| **INC-03** *(≙ INC-L02)* | **Thanh toán lỗi** (QR/POS ngưng) | Xác suất lỗi theo kênh × `η_cashless`; tăng nếu chỉ có 1 kênh | Biểu tượng mạng chập chờn trên máy; vài giao dịch xoay chậm trước khi lỗi hẳn | KN-49 / LO-86 | "Khách có tiền trong tài khoản nhưng quán không nhận được. Quán mình chạy bằng **một đường duy nhất**" | U2 | **Có** (LO-86) |
| **INC-04** *(≙ INC-L04)* | **Đông đột xuất** (mưa chiều, tan ca, sự kiện lân cận) | Cú sốc cầu theo giờ/thời tiết/sự kiện (từ `h(hour)` × mật độ phố) | Dòng người đi qua dày lên *trước* khi quán đông; trời tối sầm/mưa rơi | KN-51 / LO-88 | "Công suất đủ cho ngày thường **hỏng đúng lúc có cơ hội lớn nhất** — nhưng không nên mua công suất cho cơn đỉnh hiếm" | U3 | **Có** (LO-88) |
| **INC-05** *(≙ INC-L05)* | **Nhân viên nghỉ đột xuất** | Xác suất nghỉ; nặng hơn nếu quán chỉ có 1 người ở vị trí đó | Ghế/vị trí trống, người còn lại chạy qua chạy lại | KN-51 / LO-88 | "**Cùng một hàng dài** mà lần này nguyên nhân là cung giảm chứ không phải cầu tăng — hai bài toán khác nhau, đòn bẩy khác nhau" | U3 | **Có** (LO-88) |
| **INC-06** *(≙ INC-L07)* | **Shipper chờ đơn / đơn giao trễ** — *sửa từ mục "shipper đến nhận đơn" (xem 30.4.2)* | Delivery bật, bếp dùng chung bão hòa (DEC-085) | Shipper đứng trước cửa chờ; bàn trong quán cũng chờ | KN-47 (có sẵn) / LO-90 | "Họ **cùng chờ một bếp** — không có làn riêng cho giao hàng" | U4 | **Có** (LO-90) |
| **INC-07** *(≙ INC-L06)* | **Chuỗi phản hồi uy tín** (phàn nàn → điểm đánh giá → lưu lượng giảm dần) — *thay thế mục "khách phàn nàn" chung chung* | Chờ lâu/món sai lặp lại ≥ n lần trong chu kỳ | Khách rời với biểu tượng bực; điểm sao tụt từng chút; **vài ngày sau** dòng khách vào cửa thưa dần | KN-52 / LO-89 | "Hôm qua vắng là vì **tuần trước** mình để khách chờ — hậu quả đến chậm, phục hồi còn chậm hơn" | U4 | **Có** (LO-89; cÃ´ng thá»©c KN-52(c) chá» E-5) |
| **INC-08** *(≙ INC-L08)* | **Quán bên cạnh khuyến mãi — luồng khách rẽ** — *thay mục "đối thủ/NPC" trình diễn thuần túy* | NPC/đối thủ giảm giá hoặc mở món mới trong bán kính | Biển khuyến mãi bên cạnh; một số khách dừng lại nhìn **rồi vào quán kia** | KN-53 / LO-92 (+ nối §19.4 PM-Tương tác) | "Họ đi qua cửa tôi, *nhìn*, rồi rẽ — khoản mất này **không có trong bất kỳ sổ sách nào của tôi**" | U5 | **Có** (LO-92) |
| **INC-09** | **Hỏng thiết bị** (`EQUIPMENT_FAIL`, Won't MVP, `enabled=false`) | Hazard theo thiết bị, tăng khi ρ_stn > 0,85, giảm 50% nếu có bảo trì định kỳ (Economist) | Thiết bị chập chờn/nóng trước khi dừng (đề xuất) | Biến thể của KN-49 (không phải KN-51) / chưa có LO | "Bảo trì định kỳ tốn tiền mỗi tháng; nghỉ đột xuất tốn nhiều hơn — **nếu** xác suất đủ lớn" | Sau MVP | **Chưa duyệt** (xem I-4, §30.4.2) |

#### 30.4.2. Mục bị loại hoặc sửa so với khung Brief #09 (áp dụng DEC-106)

| Mục trong Brief #09 | Quyết định | Lý do sư phạm |
| :--- | :--- | :--- |
| "Khách phàn nàn" (chung chung) | **SỬA → INC-07** | Phàn nàn một mình không dạy gì ngoài "khách bực". Chỉ có giá trị khi nối được chuỗi nhân-quả có **độ trễ** (chờ lâu → phàn nàn → điểm → lưu lượng giảm sau vài ngày). Phàn nàn **về chất lượng giao hàng** (lẩu nguội…) **không** thành sự cố cảnh: đã có Thẻ Lệch Kênh (§29.4), tránh dạy trùng. |
| "Shipper đến nhận đơn" | **LOẠI khỏi danh mục sự cố**, giữ làm **sự kiện nền (ambient)**; **SỬA → INC-06** chỉ khi shipper *phải chờ* | Shipper đến nhận đơn là chuyện bình thường, không có hệ quả dạy học. Shipper **chờ** mới có (hàng đợi dùng chung nhìn thấy được). |
| "Hết nguyên liệu" + "bếp quá tải" + "thiếu người" (điều kiện nêu ở DEC-106) | **GIỮ nhưng GỘP**: hết nguyên liệu → INC-02; thiếu người → INC-05; bếp quá tải → INC-01 (nút thắt ở bếp) + Thẻ Phân bổ Bếp | Mỗi điều kiện là *nguyên nhân*, không phải *sự cố riêng*. Tách ra thành 3 sự cố độc lập sẽ phình KN và gây trùng triệu chứng. |
| Mọi "sự việc ngẫu nhiên chỉ để sinh động" (khách đổ nước, hai khách cãi nhau, mèo chạy qua…) | **LOẠI khỏi danh mục sự cố**; chỉ được làm **hoạt cảnh nền không hiệu ứng kinh tế, không biểu tượng, không tính vào trần sự cố** | DEC-106: "không có sự cố chỉ để trang trí". Hoạt cảnh nền được phép (tạo sinh khí) nhưng không được hiển thị như thứ cần xử lý. |
| (Đề xuất sự cố "may mắn không rõ nguyên nhân" — khách VIP/đại gia ghé ngẫu nhiên) | **LOẠI** | Thưởng ngẫu nhiên không có nguyên nhân quan sát được dạy sai chiều nhân-quả ("ăn may = giỏi"). Nếu cần sự kiện tích cực, phải gắn với hành động của người chơi (INC-04 là cơ hội có điều kiện; hoặc kết quả marketing). |
| "Thanh tra đến" (đề xuất của Designer, mã cũ V08) | **LOẠI khỏi MVP** (không đạt câu 4 của §30.4.3) | Không có đòn bẩy nào người chơi chạm được ở trình độ M1–M3 (chuẩn bị giấy phép/hồ sơ chưa tồn tại trong mô hình); chỉ là biến cố "ập tới" nên dạy sai bài học "xui". Chỉ xem lại ở VS5+ nếu có đòn bẩy tuân thủ và LO được duyệt (O-10 của `06` §5). |
| INC-09 "Hỏng thiết bị" (Economist, `enabled=false`) — I-4 của `06` | **KHÔNG DUYỆT cho MVP; chấp nhận có điều kiện sau MVP như biến thể của KN-49, không phải KN-51** | Khác INC-05 (người nghỉ): đòn bẩy hợp lệ là **bảo trì định kỳ** (Economist: giảm 50% hazard), bài học là so **chi phí bảo trì dự phòng** với **tổn thất kỳ vọng** — chính là cấu trúc KN-49 áp lên thiết bị. Chỉ duyệt khi có LO riêng và `ρ_stn` nhìn thấy được trên cảnh (dấu vết dự báo: thiết bị nóng/chập chờn). Đến lúc đó INC-09 vẫn không được vượt trần sự cố lớn K của Economist. |

#### 30.4.3. Bài kiểm tra DEC-106 cho mọi sự cố mới (dành cho Economist/BA khi bổ sung)

Một sự cố chỉ được nhận nếu trả lời **có** cả 5 câu:
1. Có **một** khái niệm KN mà nó dạy (hoặc dạy lại, nối KN có sẵn) — nêu được bằng một câu?
2. Có **dấu vết dự báo** nhìn thấy được trước hậu quả?
3. Xác suất/độ nặng có **phụ thuộc quyết định của người chơi** (để học được quy luật)?
4. Có **ít nhất một đòn bẩy** người chơi chạm được để thay đổi kết quả (không phải thiên tai bất lực)?
5. Hệ quả có **đo được bằng số** trên Sổ cái/Sổ cái ngày (khớp DEC-105) để xác nhận ở bước X?

Cố ý **chưa đưa vào MVP**: thiên tai/hỏa hoạn/kiểm tra y tế (không có đòn bẩy rõ ràng ở trình độ M1–M3; câu 4 không đạt, chờ lộ trình mở rộng).

### 30.5. Ba lớp giải thích cho 6 khái niệm mới (KN-48 → KN-53)

Theo quy ước §5.1; viết gọn vì cả 6 khái niệm được **khám phá qua cảnh** trước, lớp (c) chỉ mở khi người chơi bấm "Vì sao?".

#### KN-48. Nút thắt cổ chai & Doanh thu mất do hàng đợi (Bottleneck & Lost Sales)
* **(a) Trực giác:** giống ống nước: dù ống đầu to, nước ra chỉ bằng chỗ **hẹp nhất**. Quán phở trưa: bếp ra 40 tô/giờ dù có 3 thu ngân thì khách vẫn đứng chờ.
* **(b) Quy tắc ngón tay:** *"Tìm chỗ khách đứng chờ lâu nhất — đó là chỗ cần thêm công suất, không phải chỗ bạn nghĩ nó chậm."*
* **(c) Công thức:** `Công suất hệ = min(công suất từng bước)`; `CM mất = Số khách bỏ về × CM trung bình/đơn`. Liên hệ Utilization (KN-41) cho từng bước.
* **Microcopy (chỉ khi chạm vào hiện tượng):** > Giờ trưa hôm nay có {balk_count} khách nhìn hàng rồi quay đi. Với CM trung bình {avg_cm} đồng/đơn, bạn mất khoảng {lost_cm} đồng. Bước chờ lâu nhất: **{bottleneck_step}** ({wait_min} phút).

#### KN-49. Rủi ro điểm đơn lẻ — phụ thuộc một kênh (Single Point of Failure)
* **(a) Trực giác:** như cả quán chỉ có một cái cửa; cửa kẹt thì khách giàu tiền cũng không vào được.
* **(b) Quy tắc ngón tay:** *"Tiền chảy qua một đường duy nhất thì đường đó hỏng là cả quán không thu được tiền — hãy hỏi 'Nếu nó hỏng 30 phút, mình mất bao nhiêu?'"*
* **(c) Công thức:** `Tổn thất kỳ vọng/ngày = P(lỗi/ngày) × thời lượng lỗi × doanh thu/phút × %khách không có đường khác`; so với chi phí dự phòng/ngày. Dự phòng đáng làm khi chi phí < tổn thất kỳ vọng (và/hoặc có tổn thất đuôi nặng). [Ngưỡng tỷ trọng "đáng lo": **GIẢ ĐỊNH**, Economist chốt]
* **Microcopy:** > Hôm nay hệ thống {payment_channel} ngưng {down_min} phút. {pct_only_this}% khách của bạn chỉ trả bằng kênh này; doanh thu bị lỡ ≈ {lost_revenue} đồng. Một đường dự phòng tốn {backup_cost} đồng/ngày.

#### KN-50. Chi phí hết hàng vs. chi phí giữ tồn kho (Stockout vs Holding Cost)
* **(a) Trực giác:** nồi nước dùng phở cạn lúc 12 giờ 30, đúng giờ đông nhất: ai muốn ăn phở nhất lại là người phải quay đi.
* **(b) Quy tắc ngón tay:** *"Món bán chạy nhất mà hết thì đắt nhất — đệm cho nó trước; món ít bán, hao nhanh thì đệm ít."*
* **(c) Công thức:** `Chi phí hết hàng = Số khách bị từ chối × CM món (+ phần khách chuyển sang món CM thấp hơn)` so với `Chi phí giữ = Tồn kho an toàn × giá vốn × (tỷ lệ hao hụt + chi phí vốn)`. Liên hệ DIO (KN-03): **DIO thấp không luôn tốt**.
* **Microcopy:** > {item} hết lúc {time}. {refused} khách bị từ chối, CM mất ≈ {lost_cm} đồng. Giữ thêm {buffer_qty} phần tồn kho an toàn tốn khoảng {holding_cost} đồng/ngày.

#### KN-51. Công suất đệm & Biến động cầu/cung (Capacity Buffer)
* **(a) Trực giác:** cầu thang chỉ vừa đủ chỗ cho giờ bình thường sẽ nghẽn đúng ngày hội; cũng không ai xây cầu thang rộng như sân vận động cho một ngày hội mỗi năm.
* **(b) Quy tắc ngón tay:** *"Hàng dài có hai gốc: cầu tăng hoặc cung giảm. Xác định gốc trước, rồi chọn đệm rẻ và co giãn được (ca tạm, giới hạn kênh) trước khi mua công suất cố định."*
* **(c) Công thức:** `Đệm = Công suất hiệu dụng − Nhu cầu trung bình`; `Utilization_đỉnh = Nhu cầu đỉnh / Công suất hiệu dụng` (công suất hiệu dụng đã trừ tỷ lệ vắng/nghỉ). Nối KN-41/KN-47.
* **Microcopy:** > Giờ cao điểm hôm nay công suất bị dùng {peak_util}% (bình thường {base_util}%). Nguyên nhân chính: **{cause: cầu tăng / công suất giảm}**.

#### KN-52. Độ trễ uy tín (Reputation Lag)
* **(a) Trực giác:** như uống nước đá lạnh rồi cảm lạnh vài ngày sau: nguyên nhân và triệu chứng cách nhau thời gian. Và hồi phục bao giờ cũng lâu hơn lúc bị.
* **(b) Quy tắc ngón tay:** *"Vắng khách hôm nay có thể là hậu quả của tuần trước; đừng sửa lỗi hôm nay mà chưa nhìn lại 1–2 tuần trước."*
* **(c) Công thức:** `Điểm đánh giá = trung bình trượt có trọng số`; `Lưu lượng vào(t+k) = f(điểm đánh giá(t))`, với hệ số **giảm nhanh hơn phục hồi** (bất đối xứng) — tham số do Economist chốt. Nối KN-12 (LTV, tỷ lệ quay lại). **[CHỜ E-5 của `06`: `01` 18.2d hiện dùng EMA đối xứng; nếu Economist giữ đối xứng thì bỏ cụm "giảm nhanh hơn phục hồi" ở (b), (c) và ở LO-89 (§30.3), chỉ giữ "độ trễ"]**
* **Microcopy:** > Điểm đánh giá giảm {drop} sao sau {bad_days} ngày chờ lâu; lưu lượng vào quán giảm {traffic_drop}% sau khoảng {lag_days} ngày. Phục hồi dự kiến: {recovery_days} ngày.

#### KN-53. Phễu khách trên phố (Street Conversion Funnel)
* **(a) Trực giác:** trong 100 người đi ngang trước cửa, chỉ vài người ngó vào, còn ít hơn nữa bước vào — và những người *không* bước vào không để lại tờ hóa đơn nào để bạn đếm.
* **(b) Quy tắc ngón tay:** *"Trước khi mua thêm người đi qua, hỏi: trong 100 người đi qua, mấy người vào, và vì sao những người kia không vào (giá, biển hiệu, hàng chờ nhìn thấy từ ngoài, quán bên cạnh)?"*
* **(c) Công thức:** `Doanh thu = Lưu lượng qua × Tỷ lệ dừng × Tỷ lệ vào × Tỷ lệ mua × Giá trị đơn`; tỷ lệ vào chịu ảnh hưởng giá, độ đông nhìn thấy từ ngoài, thương hiệu (mô hình vào quán của Economist, Brief #09 Mục 4).
* **Microcopy (bộ đếm phễu, chỉ mở theo yêu cầu):** > Trong {passersby} người đi qua, {entered} vào quán ({entry_pct}%). Khách đi qua nhưng không vào: {skipped}. Quán bên cạnh vào: {rival_entered}.

> **Phân biệt KN-48 và KN-53 (dễ nhầm):** KN-48 là khách *đã vào hàng* rồi bỏ về (thấy được trong Sổ cái hàng đợi); KN-53 là khách *chưa từng vào* (vô hình trong sổ sách). Cả hai đều có thể bắt nguồn từ cùng một hàng dài — INC-01 dạy mức thứ nhất, KN-53 dạy mức thứ hai ở bậc U5 sau.

### 30.6. Chống quá tải nhận thức khi màn hình đầy người

Phố + quán + vài chục NPC (DEC-109) cùng lúc rất dễ vượt giới hạn bộ nhớ làm việc. Bốn cơ chế, ưu tiên theo thứ tự.

#### 30.6.1. Bốn lớp thông tin (chỉ khách "đáng chú ý" được gắn biểu tượng)

| Lớp | Nội dung | Ai được hiển thị | Trần |
| :--- | :--- | :--- | :--- |
| **L0 — Cảnh** | Chuyển động, màu da trời, nhân vật nền; **không** biểu tượng, không số | Mọi NPC | Không trần (nhưng LOD theo Designer) |
| **L1 — Khách tiêu điểm** | **Một** biểu tượng cảm xúc/trạng thái (kiên nhẫn, bực, nhìn đồng hồ, ví rỗng…) | Chỉ khách thuộc: (a) sự cố đang bật; (b) kết thúc bất thường (bỏ về, thanh toán lỗi, bị từ chối); (c) khách người chơi đã ghim | **≤ 4 trong khung nhìn quán**; **≤ 6 trên toàn phố** [GIẢ ĐỊNH — căn cứ trần 4±1 phần tử của bộ nhớ làm việc] |
| **L2 — Hành trình 1 khách** | Chạm 1 khách → timeline hành trình (đến → vào → chờ → nhận → trả → đi) với mốc thời gian, theo DEC-103 | 1 khách tại một thời điểm | 1 |
| **L3 — Bộ đếm bằng chứng/Phễu** | Số liệu (§30.2 bước X; KN-53) | Theo yêu cầu (pull) | Không thêm chỉ số vào nhóm always-on (≤ 5, giữ nguyên) |

Quy tắc: biểu tượng L1 là **phần tử cảnh**, không phải "chỉ số HUD"; có trần riêng và **không** được dùng để lách giới hạn always-on ≤ 5.

#### 30.6.2. Chế độ tập trung (Focus Mode)

* Bật tay (1 phím/nút) hoặc **gợi ý tự động** khi một sự cố dạy bắt đầu (người chơi từ chối được; lựa chọn lưu lại).
* Khi bật: NPC không liên quan **giảm bão hòa/độ rõ**, camera chuyển/nghiêng vào khu vực liên quan (hàng chờ, quầy thu ngân, bếp, cửa ra vào), âm thanh đệm hạ; chỉ còn L0 + L1 của sự cố đang chọn.
* Thoát bằng 1 thao tác; không thay đổi dữ liệu mô phỏng (chỉ là lớp trình diễn — DEC-104).
* **Tự giảm tốc** khi sự cố dạy bắt đầu (ví dụ về tốc độ 1×) trong một khoảng ngắn, vì khoảnh khắc aha cần thời gian xử lý; người chơi nâng lại tốc độ được.

#### 30.6.3. Giới hạn số sự cố đồng thời (Incident Budget)

* **≤ 1 sự cố "đang dạy"** có biểu tượng/nhấn nhá tại một thời điểm trong một quán; **≤ 2 sự cố đang hoạt động** kể cả sự cố hậu quả chuỗi (ví dụ INC-01 kéo INC-07). Sự cố thứ 3 trở đi **xếp hàng, hoãn**, không bỏ; nếu quá hạn thì chuyển vào Sổ cái ngày dưới dạng một dòng, không hiện cảnh.
* **Giãn cách tối thiểu** giữa hai lần *đầu tiên* của hai loại sự cố khác nhau: ≥ 1 tuần game [GIẢ ĐỊNH], phù hợp trần "không quá 2 khái niệm mới/tuần" (§3.5); với KN-48…KN-53, **≤ 1 khái niệm sự cố mới/tuần**, để dành 1 suất cho các khái niệm khác của lộ trình.
* **Giãn cách chống chồng lấn với nguyên nhân người chơi vừa tự gây ra:** không kích hoạt sự cố thuộc cùng khái niệm khi người chơi đang xử lý lần trước (cooldown theo trạng thái "đã xác nhận bằng số" hoặc ≥ 2 ngày game [GIẢ ĐỊNH]).
* **Điều phối bởi một bộ điều phối giáo dục (Incident Teaching Director)** nằm ở Sim Core: chọn sự cố/thời điểm theo bậc mở khóa (§30.7) và trần ở trên; **nhưng không bóp méo nền kinh tế**: sự cố vẫn xảy ra theo xác suất của Economist, bộ điều phối chỉ quyết định *thứ tự hiển thị lớp trình diễn* trong giới hạn mô phỏng, nếu xung đột thì mô phỏng thắng (đúng DEC-104/105). **Mức tối thiểu cho VS1:** chỉ có INC-01 nên Director là **no-op** (không chọn, không hoãn); từ VS2 mới chọn thứ tự/thời điểm. **Thẻ sự cố theo nguyên tắc "pull" (khớp `06` §2.5):** lúc xuất hiện thẻ chỉ có **tên + biểu tượng + đồng hồ đếm ngược** (cần cho thời hạn phản ứng BR-053); **số tác động** ("đã mất 3 khách ≈ …đ") chỉ hiện khi người chơi **chạm** thẻ/hiện tượng.

#### 30.6.4. Bật/tắt lớp phụ

Bốn công tắc: **(1) Biểu tượng cảm xúc (L1)**, **(2) Làm nổi hàng chờ/đường đi**, **(3) Nhãn tiền (số nổi lên khi chạm)**, **(4) Dãy phố/quán khác** (đối thủ). Mặc định theo bậc: U0–U1 chỉ bật (1); U2+ bật thêm (2); (3) và (4) tắt mặc định, bật khi mở bậc tương ứng.
* **Tắt lớp không làm mất bài học:** nếu người chơi tắt L1 trong lúc sự cố xảy ra, hệ thống vẫn ghi **một dòng ở Sổ cái ngày** (không cảnh, không popup) nhưng gắn cờ "không quan sát" để rubric biết bằng chứng yếu hơn (LO-91).
* **Tín hiệu quá tải & phản ứng tự động** (mở rộng §7.6): người chơi bỏ qua/tua nhanh qua ≥ 3 sự cố liên tiếp, hoặc liên tục bật-tắt lớp phụ → giảm tần suất sự cố đang dạy một bậc và gợi ý Chế độ tập trung **một lần**, không lặp.

### 30.7. Thứ tự mở khóa sự cố & nối với các thẻ đã có

#### 30.7.1. Bậc mở khóa (đơn giản trước, theo năng lực, không theo lịch cứng)

| Bậc | Nội dung mở | Điều kiện | KN | Lý do giãn |
| :--- | :--- | :--- | :--- | :--- |
| **U0** | Phố + khách nền, hành trình khách xem được, thanh toán **tiền mặt** đơn giản; **không có sự cố** | Ngày 0 | — | Cho người chơi "đọc" cảnh trước: học nhìn, chưa học chẩn đoán. Khớp §7.5 Onboarding |
| **U1** | **INC-01** Hàng dài & bỏ về | NL-1 ≥ M1 và đã hoàn Onboarding | KN-48 | Hậu quả nhìn thấy rõ nhất, ít biến số, kết nối CM đã biết |
| **U2** | **INC-02** Hết nguyên liệu; **INC-03** Thanh toán lỗi (khi đã bật QR/thẻ, `η_cashless` > 0) | INC-01 đã "xác nhận bằng số" ≥ 1 lần; KN-03 (DIO) đã dạy | KN-50, KN-49 | INC-02 cần DIO đã quen để nghịch lý "DIO thấp mà vẫn mất khách" có ý nghĩa; INC-03 chỉ có nghĩa khi QR là một kênh thật. **INC-02 trước (VS2), INC-03 sau (VS3), cách ≥ 1 tuần game** (ở chế độ tập lái tính theo số lần xác nhận bằng số) |
| **U3** | **INC-04** Đông đột xuất; **INC-05** Nhân viên nghỉ | NL-11 ≥ M1 (Utilization đã quen) | KN-51 | Cần nền Utilization (KN-41) để phân biệt cầu tăng/cung giảm. Chẩn đoán **cặp** cầu/cung chỉ mở sau khi gặp từng cái riêng ≥ 1 lần |
| **U4** | **INC-06** Shipper chờ; **INC-07** Chuỗi uy tín | Delivery đã bật (NL-1 ≥ M2, §29.7 bậc 3); KN-12 (LTV) đã dạy | KN-47 (có sẵn), KN-52 | INC-06 phải *đi sau* Delivery; INC-07 cần LTV để thấy "khách không quay lại" là tiền. |
| **U5** | **INC-08** Quán bên cạnh khuyến mãi; bộ đếm phễu KN-53 | Có ≥ 2 quán trong cảnh (DEC-109) hoặc chế độ online; đã qua Exposure Ladder bậc cạnh tranh phù hợp (§22.2) | KN-53 | Đây là kiến thức cấp phố, nặng hơn mọi bậc trước; không mở sớm |

Số ngày/tuần cụ thể gắn với nhịp thời gian Brief #04 (1 ngày game = 4 giờ thực ở chế độ online); ở chế độ tập lái tăng tốc nên đếm theo **số lần xác nhận bằng số**, không theo ngày, để người chơi nhanh không bị ép chờ và người chơi chậm không bị dồn.

#### 30.7.2. Nối với Thẻ Lệch Kênh và Thẻ Phân bổ Bếp (§29), tránh dạy trùng

**Nguyên tắc "một nguyên nhân – một lần gọi tên":** *cảnh* phụ trách bước **Quan sát/Giả thuyết** (rẻ, trực giác, đến sớm); *thẻ* phụ trách bước **Gọi tên/Xác nhận bằng số** (có cấu trúc, đến sau). Không để hai cơ chế cùng giảng một nguyên nhân gốc trong cùng một khoảng thời gian.

| Hiện tượng | Cảnh (§30) | Thẻ có sẵn (§29) | Quy tắc tránh trùng |
| :--- | :--- | :--- | :--- |
| Bếp dùng chung bão hòa | INC-01 (khi nút thắt ở bếp) và INC-06 (shipper chờ) | **Thẻ Phân bổ Bếp** (trigger Utilization_bếp ≥ ngưỡng ≥ 2 ngày, §29.5) | Thẻ giữ nguyên trigger và mini-quiz (LO-83). Nếu người chơi **đã tự xác nhận** (chạm Bộ đếm và đổi đòn bẩy giới hạn delivery/giờ cao điểm trong 2 ngày game), thẻ **không tự mở popup**, chỉ hiện chip im lặng "Xem Thẻ Phân bổ Bếp"; mini-quiz vẫn thực hiện ở lần **mở thẻ đầu tiên** (kể cả tự mở). INC-06 **không** tạo hệ quả kinh tế khác Thẻ — chỉ là phần nhìn của cùng cơ chế |
| Giao hàng sai kênh (lẩu nguội, hủy đơn cao) | Chỉ **hoạt cảnh nền**: đơn bị trả lại/hủy tại cửa, không là sự cố | **Thẻ Lệch Kênh** (§29.4) | **Không** tạo sự cố cảnh cho nội dung này; phàn nàn giao hàng chỉ đi qua Thẻ. Cảnh có thể chiếu các đơn hủy làm bằng chứng quan sát nhưng không có biểu tượng L1 ngoài trần |
| Tín hiệu "đang mất khách vì chờ" khi chưa bật giao hàng | INC-01 | Không có thẻ (không trùng) | Gọi tên bằng Bộ đếm + Sổ cái ngày; nếu lặp ≥ 2 lần mất > ngưỡng EBIT quán thì leo thang **Post-Mortem §6.2** (không soạn sẵn; dùng dữ liệu của chính người chơi) |

**Cổng gọi tên duy nhất:** mỗi nguyên nhân gốc chỉ được **gọi tên một lần/3 ngày game** [GIẢ ĐỊNH] qua một kênh theo thứ tự ưu tiên: Thẻ đã thiết kế > Post-Mortem leo thang > chip Sổ cái ngày > Bộ đếm bằng chứng. Telemetry ghi kênh nào đã gọi tên để BA/Tech Lead kiểm trùng.

### 30.8. Đo transfer — chứng minh người chơi hiểu thật, không chỉ nhìn cho vui

Nguyên tắc: **ẩn trong gameplay** (stealth assessment §8.5), không chặn tiến trình, **không trừ điểm** khi sai; ghi để rubric và Post-Mortem dùng. Kích hoạt sau lần xử lý sự cố thứ **2** của cùng loại (lần 1 là học, lần 2 là kiểm tra).

**T-30A — "Hai quán, cùng hàng dài" (near transfer, INC-01/KN-48/LO-85, LO-91).** Một cố vấn NPC cho người chơi xem **hai đoạn replay 60 giây** của hai quán khác (không phải quán mình): cả hai đều có hàng dài và khách bỏ về; quán A bếp rảnh nhưng thu ngân thao tác chậm, quán B thu ngân nhàn mà bếp ngập phiếu. Hỏi: "Có 1 suất ngân sách thuê người cho mỗi quán — đặt ở đâu?" và "Bạn sẽ đo gì để biết quyết định đúng?" *Đạt:* chọn đúng bước nghẽn cho cả 2 quán **và** nêu được chỉ số xác nhận (khách bỏ về/giờ cao điểm hoặc thời gian chờ). *Sai điển hình:* thêm người ở khâu "trông có vẻ bận nhất".

**T-30B — "Quán không có QR" (far transfer, INC-03/KN-49/LO-86).** Bối cảnh ngành khác (tiệm làm móng chỉ nhận chuyển khoản; hoặc quán lẩu phụ thuộc duy nhất vào một app giao hàng). Cho dữ liệu: doanh thu/giờ, % khách chỉ dùng kênh đó, xác suất sập ngày, thời gian sập; 3 phương án dự phòng với chi phí khác nhau. Hỏi: tổn thất kỳ vọng/ngày và phương án nào đáng làm. *Đạt:* tính đúng bậc độ lớn tổn thất kỳ vọng **và** loại được phương án có chi phí lớn hơn tổn thất kỳ vọng. Cho thấy hiểu *nguyên lý phụ thuộc điểm đơn lẻ*, không chỉ "bật POS vì lần trước bị lỗi".

**T-30C — "Đông chưa chắc lãi" (đối kháng thiên lệch nổi bật, KN-48/KN-51/KN-53, LO-85/88/92).** Hai bảng tóm tắt (kèm đoạn cảnh minh họa) của cùng một ngày: quán X rất đông, 120 khách nhưng 25 người bỏ về và 3 món hết hàng, CM tổng 1,8 triệu; quán Y vắng hơn, 80 khách, bỏ về 3, CM tổng 2,2 triệu [GIẢ ĐỊNH]. Hỏi: "Quán nào vận hành tốt hơn trong ngày và vì sao? Nếu bạn chỉ được sửa một thứ ở quán X, sửa gì?" *Đạt:* không chọn theo độ đông; chỉ ra khoản mất vô hình (bỏ về, hết hàng, có thể cả khách không vào) và đề xuất đòn bẩy nhắm đúng chỗ.

**Chỉ số hành vi bổ sung (không cần quiz, đo từ telemetry):**

| Mã | Chỉ số | Ý nghĩa | Ngưỡng lành mạnh [GIẢ ĐỊNH] |
| :--- | :--- | :--- | :--- |
| **SA-30a** | Tỷ lệ **có giả thuyết ghi trước khi đổi đòn bẩy** | Có suy nghĩ, không phải thử bừa | ≥ 60% sự cố đã xử lý |
| **SA-30b** | **Thời gian từ lúc sự cố bắt đầu → hành động đầu tiên có chủ đích** (so sánh giữa lần 1 và lần 2) | Học được thì lần 2 nhanh hơn | Lần 2 ≤ 70% lần 1 |
| **SA-30c** | Tỷ lệ **xem số xác nhận sau khi đổi đòn bẩy** | Kỷ luật "xác nhận bằng số" | ≥ 60% |
| **SA-30d** | **Tỷ lệ người chơi "chỉ xem"**: ≥ 3 sự cố cùng loại, không có giả thuyết, không đổi đòn bẩy | Phát hiện spectator trap | Mục tiêu < 15%; khi gặp, nhắc nhẹ **một lần** "Thử một thay đổi nhỏ?" — không giảng |
| **SA-30e** | Tỷ lệ chẩn đoán đúng nguyên nhân ở cặp INC-04/INC-05 | Phân biệt cầu/cung | ≥ 2/3 |

### 30.9. Nhắc lại — yêu cầu gửi vai trò khác (không mở phạm vi mới ở đây)

* **Chuyên gia Kinh tế (`01_economic_model_spec.md`):** (1) xác nhận 8 sự cố INC-01…INC-08 có xác suất **phụ thuộc trạng thái người chơi** và hệ quả đi qua Ledger, hoặc đề xuất sửa/loại theo bài kiểm tra §30.4.3; (2) tham số: `θ_balk`/`L_tol` để "7 khách quay đi" nhất quán, `η_cashless` và xác suất/thời lượng lỗi theo kênh, mô hình hết hàng và tồn kho an toàn, cú sốc cầu theo giờ/thời tiết, xác suất nghỉ của nhân viên, hệ số **bất đối xứng** của độ trễ uy tín (suy giảm nhanh hơn phục hồi) và độ trễ k ngày, mô hình tỷ lệ dừng/vào/mua của phễu; (3) xác nhận ngưỡng trần giáo dục: 1 sự cố đang dạy/quán, 2 đồng thời, giãn cách ≥ 1 tuần game không làm méo phân phối xác suất kinh tế (§30.6.3); (4) hai nghịch lý cần số: "DIO thấp mà mất khách" và "đông ≠ lãi" phải **tái hiện được** bằng tham số thật (T-30C).
* **Senior BA (`03_functional_spec_backlog.md`):** Epic "Phố sống động": AC cho Sổ quan sát (ghim + nhãn giả thuyết, không lộ nhãn đúng), Bộ đếm bằng chứng 3 tầng (pull), Replay 60 giây, Focus Mode, 4 công tắc lớp, trần L1 (≤ 4/quán, ≤ 6/phố), Incident Budget (≤ 1 đang dạy, ≤ 2 đồng thời, hàng đợi hoãn), bậc mở khóa U0–U5 theo NL, cổng gọi tên duy nhất; (ánh xạ mã INC sang mã chính thức: **đã xong**, `06` §2.3); **ý kiến về O-4:** Giảng viên ủng hộ đưa bản "Xem lại 60 giây" chỉ đọc lên **VS3** vì bước O (quan sát) của chế độ online và T-30A phụ thuộc vào nó; đưa quy tắc "thẻ chuyển sang chip khi người chơi đã tự xác nhận" vào AC của Thẻ Phân bổ Bếp (E-36).
* **Tech Lead (`04_technical_architecture_spec.md`, §20):** telemetry (**tối thiểu cho VS1: `incident.started`, `incident.resolved`, `lever.changed`, `speed.changed`; phần còn lại từ VS2**; event name tạm): `incident.started{inc_id, tier}`, `incident.foreshadow_seen`, `scene.item_inspected{kind}`, `hypothesis.pinned{inc_id, label_chosen}`, `lever.changed{inc_id, lever, count_in_window}`, `evidence.viewed{inc_id, layer}`, `incident.resolved{inc_id, confirmed_by_numbers}`, `naming.channel_used{root_cause, channel}`, `layer.toggled{layer}`, `focus_mode.toggled{auto|manual}`, `speed.changed{during_incident}`, `transfer.item_shown/answered{T-30A|B|C}`; đảm bảo sự kiện **bỏ về/thanh toán lỗi/hết hàng** luôn có trong event stream kể cả khi client rút gọn đám đông (§30.2 nguyên tắc 3); `Incident Teaching Director` ở Sim Core không phá determinism (D-06); số trong Bộ đếm khớp Sổ cái ngày (DEC-105).
* **Designer 3D (`docs/phase2/02_pho_song_dong_visual_spec.md`):** phản hồi trực quan: biểu tượng L1 **một** loại/khách (không chồng icon), nhìn thấy **dấu vết dự báo** của từng sự cố (kệ nguyên liệu vơi, mạng chập chờn, trời mưa, ghế trống), chế độ Focus (giảm bão hòa/độ rõ NPC nền, camera nghiêng vào khu vực), âm thanh phân biệt sự cố (kênh thứ hai hỗ trợ giảm tải thị giác), hoạt cảnh nền **không** có icon, người đi qua cửa nhìn hàng chờ rồi rẽ (animation "balk trước cửa", dạy KN-53), tỷ lệ đại diện nếu rút gọn đám đông (§30.2), đọc được cả ở 2 mức camera.

### 30.10. Học theo buổi trong ngày — đồng hồ và ánh sáng là tín hiệu quan sát (tích hợp Phụ lục A của Brief #09; DEC-115..122)

> Nguồn số: `01_economic_model_spec.md` §18.7 (ranh giới 4 buổi DEC-120; $\kappa_{f,b}$ DEC-121; đối chiếu ở độ phân giải giờ DEC-122). Giảng viên **không** đặt số mới; mọi số dưới đây là số của Economist đã đánh dấu `[GIA DINH]`, chỉ trích để thiết kế bài học và phải đổi theo nếu Economist đổi. Ví dụ số minh họa ở §30 dùng bối cảnh chung; fixture VS1 là `Beverage` (đỉnh Chiều 14–17:59 ≈ 1,95× và đỉnh phụ Sáng, **không phải** "đỉnh giờ trưa" — `06` §2.5), nên khi viết bài học cho VS1 phải dùng giờ này.

#### 30.10.1. Vì sao thời gian là một bài học riêng, và rủi ro sư phạm

Người mới thường coi giờ trong ngày chỉ là "đồng hồ trang trí" và coi mọi giờ như nhau. Thực tế nhu cầu đổi theo buổi **dự đoán được** (tuần hoàn mỗi ngày) và **tùy định dạng**: cùng một buổi Chiều, cà phê ăn nên làm ra nhưng phở không có doanh thu. Rủi ro: (1) người chơi coi mọi hàng dài là "sự cố" (INC-04) trong khi đó là **đỉnh có lịch** cần xếp ca; (2) bắt chước định dạng khác ("quán cà phê mở tối nên mình mở tối"); (3) ngược lại, cảnh *đúng giờ* mà số *không đổi theo giờ* (DEC-116) sẽ dạy sai nên đòi hỏi Designer/Tech Lead phải thật sự đồng bộ.

**Nguyên tắc:** đồng hồ, ánh sáng, mật độ phố, trang phục và giờ mở cửa kế tiếp là **tín hiệu miễn phí ở lớp L0/HUD nền** (DEC-118), không phải popup. Vòng O-H-T-X (§30.2) có thêm một câu hỏi bắt buộc đặt *trước* "vì sao?": **"Bây giờ là mấy giờ, buổi nào, và định dạng của mình đỉnh vào buổi nào?"**

#### 30.10.2. Mục tiêu học tập mới (LO-93 → LO-97)

| Mã | Phát biểu mục tiêu (động từ đo được) | Bloom | Cơ chế game dạy nó | Cách đo đã học được |
| :--- | :--- | :--- | :--- | :--- |
| **LO-93** | **Đọc** hồ sơ nhu cầu theo buổi của định dạng mình ($\kappa_{f,b}$ dạng "đỉnh ở đâu, trũng ở đâu") và **dự đoán** buổi sắp tới cần nhiều hay ít người trước khi nó tới | Phân tích | Đồng hồ + ánh sáng + dòng người đi phố (L0); biểu đồ 4 cột theo buổi khi chạm đồng hồ (L3, pull; tái dùng kiểu "theo khung giờ" §29.5) | Chọn đúng buổi đỉnh của định dạng mình ở ≥ 2/3 lần hỏi ẩn; xếp thêm người **trước** buổi đỉnh (không sau khi hàng đã dài) ở ≥ 60% ngày đỉnh [GIẢ ĐỊNH] |
| **LO-94** | **Xếp** số nhân viên theo ca từ giờ cao nhất của từng buổi ($c_{req,b}=\lceil\lambda^{peak}_b\,t_s/\rho_{target}\rceil$, $\rho_{target}=0{,}85$) và **giải thích** vì sao dư người ở buổi trũng là chi phí cố định không sinh doanh thu | Áp dụng | Màn Ca nhân viên theo buổi (gợi ý của Economist, không ép); INC-05 nhìn thấy khi thiếu người | ρ hiệu dụng giờ đỉnh trong khoảng 0,6–0,85 và ρ buổi trũng không thấp quá ngưỡng định phí [GIẢ ĐỊNH] ở ≥ 70% tuần |
| **LO-95** | **Quyết định** giờ mở/đóng cửa dựa trên hồ sơ nhu cầu: **không mở** giờ có $\kappa\approx0$ (chỉ tốn định phí), **không đóng** giờ có nhu cầu thật (nhu cầu giờ đóng **bị mất, không dồn sang giờ mở** — DEC-122), và nhận ra "quán đối thủ đóng thì mình thu thêm thị phần" | Đánh giá | Đổi giờ mở (mở khóa ở bậc U2); Sổ cái ngày theo buổi hiện doanh thu/chi phí từng buổi | Sau khi đổi giờ mở, CM theo buổi không âm kéo dài ở buổi mở; không đóng buổi có $\kappa\ge0{,}5$ ở ≥ 70% ca theo dõi |
| **LO-96** | **Dùng** tín hiệu thời gian và khách (đồng hồ, ánh sáng, trang phục/đối tượng khách chủ đạo) làm **giả thuyết** về hành vi sắp tới, và **xác nhận lại bằng nhãn persona/số** do Sim cấp (không tin định kiến về trang phục) | Vận dụng | Bước O/H của vòng O-H-T-X; nhãn persona khi chạm khách (BR-058) | Giả thuyết ghi trước (SA-30a) dùng yếu tố thời gian ở ≥ 40% [GIẢ ĐỊNH]; sau khi chạm khách, thay đổi giả thuyết khi nhãn persona không khớp |
| **LO-97** | **Phân biệt** *đỉnh theo lịch* (dự đoán được, xử lý bằng xếp ca/chuẩn bị) với *cú sốc* (INC-04, xử lý bằng đệm linh hoạt), nối LO-88 | Phân tích | So sánh hôm nay với cùng buổi các ngày trước (bước T/X) | Chẩn đoán đúng "đỉnh lịch" vs "cú sốc" ở ≥ 2/3 tình huống; không gắn thẻ sự cố cho đỉnh có lịch |

> Thuộc **NL-11 (Tư duy Công suất)** cho LO-93/94/97, **NL-1** cho LO-95, **NL-6** cho LO-96; không tạo năng lực mới.

#### 30.10.3. Ba khái niệm mới (KN-54 → KN-56), 3 lớp

* **KN-54. Hồ sơ nhu cầu theo giờ & đỉnh có lịch (Demand Profile / Peak Hour)**
  * **(a) Trực giác:** như giờ tan tầm của xe buýt: cùng một con đường, 8 giờ sáng đông gấp ba lúc 10 giờ, mỗi ngày đều thế. Mỗi loại quán có "giờ tan tầm" riêng.
  * **(b) Quy tắc ngón tay:** *"Biết trước giờ đỉnh của định dạng mình thì xếp người trước giờ đó, đừng đợi hàng dài rồi mới chữa."*
  * **(c) Công thức:** $share_{f,b}=\sum_{hr\in b}h_f(hr)$; $\kappa_{f,b}=share_{f,b}/\sum_{hr\in b}h(hr)$ (Economist 18.7.2). Ví dụ (`[GIA DINH]`): Cơm dồn **71%** nhu cầu ngày vào 3 giờ Trưa ($\kappa=4{,}18$); Lẩu **69%** vào Tối ($\kappa=2{,}13$); Cà phê rải đều nhưng đỉnh Sáng ($\kappa=1{,}74$) và Chiều.
  * **Microcopy (chỉ khi chạm đồng hồ):** > {period} là buổi {period_rank} của {format_name}: {share_pct}% nhu cầu ngày dồn vào đây (gấp {kappa} lần mức trung bình).
* **KN-55. Nhân sự theo ca (Shift Staffing & Idle Capacity)**
  * **(a) Trực giác:** thuê người theo đỉnh thì giờ trũng họ đứng không; thuê theo trung bình thì giờ đỉnh khách quay đi. Lương trả theo giờ, doanh thu đến theo đỉnh.
  * **(b) Quy tắc ngón tay:** *"Xếp người theo giờ cao nhất của từng buổi, rồi hỏi buổi trũng có thể co lại bằng ca tạm/giờ làm linh hoạt không."*
  * **(c) Công thức:** $c_{req,b}=\lceil \lambda^{peak}_{shop,b}\,t_s/\rho_{target}\rceil$, $\rho_{target}=0{,}85$; chi phí ca = lương/giờ × giờ ca. Nối KN-41 và LO-75 (lấp giờ vắng).
  * **Microcopy:** > Giờ cao nhất của {period}: cần {c_req} người để ρ ≤ 85%. Bạn đang xếp {c_now} người; {idle_hours} giờ trong buổi này có ρ dưới {rho_low}%.
* **KN-56. Giờ mở cửa là quyết định, không phải mặc định (Opening Hours as a Decision)**
  * **(a) Trực giác:** đèn bật mà không ai ghé thì chỉ tốn điện; nhưng tắt đèn lúc khách đang đến thì khách đi sang quán bên cạnh, không đợi bạn.
  * **(b) Quy tắc ngón tay:** *"Giờ đóng cửa làm **mất** nhu cầu, không dồn sang giờ mở; giờ mở thêm ngoài hồ sơ định dạng gần như không có khách. Đừng bắt chước giờ mở của định dạng khác."*
  * **(c) Công thức:** $\Delta DT=-\sum_{hr\in đóng}h_f(hr)\times DT_{ngày}$ (nhu cầu mất, định phí giữ nguyên); giờ mở ngoài $H^{open}_f$ nhận khoảng $e^{-3}\approx5\%$ trọng số (clamp $Fit=-3$) (Economist 18.7.3).
  * **Microcopy:** > Mở thêm {extra_hours} giờ buổi {period}: nhu cầu thêm ≈ {gain_pct}% so với chi phí cố định {fixed_cost} đồng/giờ. Đóng sớm {closed_hours} giờ: bạn mất khoảng {lost_cm} đồng CM, không phải "dồn" sang giờ khác.

#### 30.10.4. Khoảnh khắc aha theo định dạng (người chơi tự phát hiện, không đọc)

| Định dạng | Cảnh quan sát | Aha | Bài học |
| :--- | :--- | :--- | :--- |
| **Phở văn phòng** | Chiều (đỉnh chung của phố), phố đông, nhưng quán mở mà bàn trống; số CM giờ Chiều gần 0, lương và điện vẫn chạy | "**Phố đông không có nghĩa là khách của mình đông.** Phở dồn 100% nhu cầu vào Sáng và Trưa ($\kappa_{Chiều}=0$): mở cửa Chiều–Tối chỉ tốn định phí" | KN-54/56, LO-95 |
| **Quán cơm** | Trưa 11:30–13:00 hàng dài, khách văn phòng nhìn đồng hồ rồi bỏ đi; INC-01 (và INC-02 hết suất trưa); Chiều–Tối thưa | "71% doanh thu trong 3 giờ — **dồn người vào Trưa, đừng trải đều cả ngày**" | KN-54/55, LO-93/94 |
| **Quán lẩu** | 12 giờ trưa vắng, 19 giờ đông nghẹt; sáng đóng (không có doanh thu) | "69% nhu cầu ở Tối: ca tối cần đủ người, ca trưa chỉ cần ít" | KN-55, LO-94 |
| **Cà phê** | Sáng 7–9h và Chiều đều đông (đỉnh đôi); Trưa và Tối nhẹ | "**Không có buổi nào cắt hẳn được**: nhu cầu rải nhiều buổi, nhưng ca phải co giãn theo hai đỉnh" | KN-54/55 |
| **Ăn vặt vỉa hè** | Mở 14:00–22:00, sáng/trưa không mở | "Hồ sơ vỉa hè dồn nhu cầu vào giờ mở; **mở sáng ở hồ sơ này gần như vô ích**" | KN-56, LO-95 |

**Cặp đối lập quan trọng (T-30D, §30.10.7):** "đóng cửa buổi Chiều" là quyết định **đúng** với Phở ($\kappa_{Chiều}=0$) nhưng **sai** với Cà phê (mất 26,9% nhu cầu ngày) — người chơi phải học "xem hồ sơ của định dạng mình" chứ không học "đóng chiều là tốt".

#### 30.10.5. Gắn vào vòng Quan sát → Giả thuyết → Thử → Xác nhận

| Bước | Ví dụ theo buổi (Phở, người chơi mở thử Chiều) |
| :--- | :--- |
| **O — Quan sát** | 16:00, trời chiều, phố đông sinh viên đi học về, đèn quán sáng, bàn trống; quán bên cạnh (nước/ăn vặt) có hàng |
| **H — Giả thuyết** | "Khách đông nhưng không phải khách của phở lúc này", hoặc nhãn "sai buổi" ghim vào Sổ quan sát (nhãn nhiễu: "giá cao", "thiếu người") |
| **T — Thử** | Đóng cửa từ 14:00 hôm sau (một đòn bẩy, đảo ngược được); dồn ca sang Sáng–Trưa |
| **X — Xác nhận** | Bộ đếm buổi: CM Chiều ≈ 0 so với chi phí ca Chiều; CM Sáng–Trưa không đổi (nhu cầu giờ đóng bị mất nhưng $\kappa=0$ nên không mất gì); tổng CM ngày tăng |

Tín hiệu thời gian không được dùng để đánh đố: người chơi có thể **tạm dừng/tăng tốc** (DEC-118) và đồng hồ luôn hiện **giờ + tên buổi + giờ mở kế tiếp**; replay (§30.2) giúp xem lại đỉnh vừa qua.

#### 30.10.6. Chống quá tải & thứ tự mở khóa

* **Không thêm chỉ số always-on:** đồng hồ + tên buổi + giờ mở kế tiếp (DEC-118) **gộp thành một phần tử nền** của HUD, tính là **1** trong ≤ 5 always-on (BA kiểm khi dựng HUD). Biểu đồ theo buổi, Ca nhân viên theo buổi chỉ mở khi chạm (L3, pull).
* **Đỉnh có lịch không phải sự cố:** không tính vào trần sự cố (§30.6.3), không có thẻ/biểu tượng sự cố; chỉ có đồng hồ/ánh sáng và (nếu bật) chip "sắp vào giờ đỉnh" **một dòng, một lần mỗi buổi**.
* **Giữ biểu tượng đọc được ở mọi buổi:** biểu tượng L1 phải đủ tương phản ở cảnh Tối; không phụ thuộc độ sáng cảnh (yêu cầu cho Designer).
* **Chuyển buổi mượt** (DEC-117) giúp *không* làm người chơi giật mình; nhưng tăng tốc làm "bỏ lỡ" cả buổi — khi tăng tốc, **vẫn ghi Sổ cái ngày theo buổi** và tự giảm tốc khi buổi đỉnh của định dạng đang mở bắt đầu (cho phép tắt).
* **Thứ tự mở khóa (nối §30.7.1):**

| Bậc | Nội dung theo buổi | Điều kiện | KN | Lý do |
| :--- | :--- | :--- | :--- | :--- |
| U0 | Chỉ **nhìn** đồng hồ, ánh sáng, khách theo buổi; giờ mở **khóa mặc định**; chưa có bộ đếm buổi | Ngày 0 | — | Học nhìn trước; LO-96 (tín hiệu → giả thuyết) tập ở đây, chưa cần khái niệm |
| U1 | Sau INC-01 đầu tiên: bộ đếm buổi (L3) và KN-54; **≥ 1 tuần game sau KN-48** | INC-01 đã xác nhận bằng số | KN-54 | Hàng dài ở giờ cao điểm là nơi người chơi tự hỏi "vì sao giờ này?" |
| U2 | **Mở khóa chỉnh giờ mở/đóng** và KN-56 | KN-54 đã học; ≥ 1 tuần sau KN-54 | KN-56 | Chỉ khi người chơi được đổi giờ mới có thể "mở sai buổi" |
| U3 | Màn Ca nhân viên theo buổi và KN-55, cùng INC-05 | NL-11 ≥ M1 | KN-55 | Cần nền Utilization (KN-41) và đã gặp INC-01 |

Giữ trần "**≤ 1 khái niệm sự cố mới/tuần**" (§30.6.3) và "≤ 2 khái niệm mới/tuần" (§3.5): KN-54/55/56 giãn ít nhất 1 tuần giữa các KN.

#### 30.10.7. Đo transfer theo buổi

**T-30D — "Đóng cửa buổi chiều" (đối kháng bắt chước, KN-54/56, LO-95/97).** Hai bảng nhu cầu theo giờ của hai định dạng (Phở: $\kappa_{Chiều}=0$; Cà phê: Chiều chiếm 26,9% nhu cầu ngày) cùng khẩu hiệu "quán bên cạnh đóng buổi chiều và lãi hơn". Hỏi: "Có nên đóng buổi chiều ở mỗi quán không? Mất bao nhiêu?" *Đạt:* đóng ở Phở, giữ ở Cà phê, và nêu được lý do bằng hồ sơ nhu cầu (không phải "đóng chiều tiết kiệm"). Far transfer: biến thể bằng tiệm cắt tóc/phòng gym (đỉnh sau giờ làm).

**SA-30f.** Tỷ lệ ngày đỉnh mà người chơi **xếp người trước giờ đỉnh** (thao tác ca trước khi ρ bước nghẽn vượt 0,85), so lần 1 và lần 2 gặp cùng buổi đỉnh; mục tiêu lần 2 ≥ 60% [GIẢ ĐỊNH]. Chỉ số này kết hợp SA-30b để phân biệt "học được lịch" với "may".

#### 30.10.8. Yêu cầu gửi vai trò khác cho §30.10

* **Economist:** xác nhận các ví dụ $\kappa$ dùng ở §30.10.4 (Phở $\kappa_{Chiều}=0$; Cơm 71% Trưa; Lẩu 69% Tối; Cà phê Sáng 1,74; vỉa hè $\kappa=1{,}62/1{,}47$) khớp bảng 18.7.2 sau mọi lần hiệu chỉnh; cung cấp **chi phí ca theo giờ** để T-30D/KN-55 tính được "mất bao nhiêu" bằng đồng; xác nhận tham số "giờ đóng làm mất nhu cầu" (DEC-122) tái hiện được trong simulation.
* **BA:** AC "xem được buổi" (US-113/114) gồm bộ đếm buổi theo yêu cầu, chip "sắp vào giờ đỉnh" một dòng/buổi, khóa giờ mở ở U0–U1, mở ở U2; xác nhận đồng hồ+buổi tính 1 phần tử always-on; Sổ cái ngày hiển thị theo buổi.
* **Tech Lead:** telemetry bổ sung (từ VS2): `clock.inspected{period}`, `period.stats_viewed`, `hours.changed{before,after,format,period}`, `shift.changed{period,c}`, `speed.changed{period}`, và thao tác ca *trước/sau* giờ đỉnh để tính SA-30f; Sổ cái theo buổi đối chiếu độ phân giải giờ (DEC-122).
* **Designer:** tín hiệu buổi đọc được mà không cần số: ánh sáng/màu trời/đèn/biển hiệu mở-đóng theo giờ mở thực (Phở đóng sau 14:00 phải *nhìn thấy* quán tắt đèn); trang phục/khách chủ đạo theo buổi (nhưng nhãn persona do Sim cấp, không để thiên vị trang phục); độ tương phản biểu tượng ở cảnh Tối; chuyển buổi mượt không mất dấu vết dự báo của sự cố.

### 30.11. Hai góc nhìn FPP/TPP và camera Tổng quan — góc nhìn là công cụ quan sát có thiên lệch (tích hợp Phụ lục B của Brief #09; DEC-151..156)

> Ràng buộc từ brief: avatar chỉ là phần trình diễn, **không có hệ quả kinh tế** (DEC-151); tương tác qua avatar chỉ là đường vào khác của **cùng các thẻ "pull" và lệnh** (DEC-152); **cùng một cảnh, cùng nguồn dữ liệu** ở cả 3 chế độ, chuyển ≤ 0,5 s và giữ nguyên lựa chọn (DEC-153); avatar + FPP/TPP là **VS2** (DEC-155, VS1 chỉ có Tổng quan; câu hỏi O-12 xem §30.11.7); điều khiển và chống say chuyển động theo DEC-156.

**Quyết định sư phạm (DEC-123, dải dự phòng Giảng viên; BA ghi vào `03` §13):** *Góc nhìn là lựa chọn của người chơi, không phải bước bắt buộc. Không mục tiêu học tập nào chỉ đạt được qua FPP/TPP; mọi LO của §30 đạt được chỉ với Tổng quan. Hệ thống chỉ gợi ý (nudge) có giới hạn, không khóa, không ép, không thưởng điểm vì chuyển góc.* Lý do: (1) DEC-151/153 đã bảo đảm FPP không có lợi thế thông tin kinh tế, nên ép dùng chỉ thêm tải; (2) người không dùng được FPP (say chuyển động, thiết bị yếu, hạn chế vận động) vẫn phải học đủ; (3) thưởng việc chuyển góc sẽ biến nó thành mục tiêu tự thân (gaming).

#### 30.11.1. Mỗi góc nhìn dạy gì và che gì

| Góc nhìn | **Dạy tốt** | **Che / dễ bỏ lỡ** | Thiên lệch nhận thức điển hình |
| :--- | :--- | :--- | :--- |
| **Tổng quan** (Overview) | Luồng khách qua các bước, **nút thắt** (so sánh bước nào hàng dài nhất), khác biệt theo buổi, phễu khách và quán bên cạnh (KN-53), nhiều sự cố cùng lúc | **Cảm nhận** thời gian chờ và áp lực (7 người chờ chỉ là 7 chấm nhỏ); biểu hiện khách ở xa (mặt bực, nhìn đồng hồ) bị LOD cắt; dễ coi cảnh như "bản đồ trừu tượng" | Thiên lệch trừu tượng hóa: nhìn nhanh, ít đồng cảm với trải nghiệm khách |
| **FPP** (từ vị trí khách / sau quầy) | **Cảm nhận hàng đợi và thời gian chờ như khách** ("nếu mình đứng đây 4 phút, mình có bỏ đi không?"), áp lực nhân viên, kệ nguyên liệu vơi, màn hình POS gần, chi tiết biểu hiện khách | **Toàn cảnh**: nguyên nhân ở chỗ khác (bếp sau lưng, shipper trước cửa), sự cố ngoài khung nhìn, phố bên cạnh; **tầm nhìn hẹp** (tunnel vision); phải xử lý thêm việc điều khiển | Thiên lệch vị trí: bước mình đang đứng bị coi là "nút thắt"; chờ *cảm thấy* dài hơn hoặc ngắn hơn chờ *đo được* |
| **TPP** (sau lưng avatar) | Trung gian: thấy avatar trong bối cảnh xã hội (xếp hàng, đi tới quầy/bếp), **đi tới chỗ cần xem**, tương tác (DEC-152) | Ít hơn FPP nhưng vẫn che các khu ngoài tầm; sự chú ý bị chiếm bởi điều khiển nhân vật | Thiên lệch "nhập vai": quá chú ý vào avatar thay vì quán |

**Aha ghép (cùng INC-01, 3 góc, không giảng):** *Tổng quan* cho thấy hàng ở quầy dài và bếp ngập phiếu (giả thuyết: nghẽn ở bếp, không phải thu ngân). *FPP* ở cuối hàng: "mình đứng 4 phút và đã muốn đi" (cảm nhận khớp con số khách bỏ về). Quay *Tổng quan* và chạm Bộ đếm (§30.2 bước X): số xác nhận. Công thức: **Cảnh rộng để tìm, cảnh gần để cảm, số để chốt.**

**Nguyên tắc không có "thông tin chỉ ở FPP":** mọi số, thẻ, bộ đếm mở bằng cùng thao tác ở cả 3 chế độ (DEC-152); FPP chỉ thêm *cảm nhận và chi tiết hành vi ở gần*, không thêm dữ liệu kinh tế. Thời gian chờ của một khách chỉ hiện khi **chạm** khách (L2), không tự hiện khi nhìn.

#### 30.11.2. Khuyến khích chuyển góc để kiểm chứng giả thuyết (không bắt buộc)

Gắn vào vòng O-H-T-X (§30.2): *O ở Tổng quan (tìm), H ghim giả thuyết, T/X chọn góc phù hợp để kiểm chứng.*

| Cơ chế | Mô tả | Giới hạn chống phiền |
| :--- | :--- | :--- |
| **Nút "Góc kiểm chứng" ở Sổ quan sát** | Khi người chơi ghim giả thuyết (bước H), hiện **một** nút nhỏ phù hợp góc hiện tại: đang ở Tổng quan → "Xem từ chỗ khách"; đang ở FPP/TPP → "Xem toàn cảnh". Không có văn bản dài | 1 nút, không popup |
| **Lối tắt "Đứng cuối hàng" / "Về quầy"** | Một chạm đưa avatar tới cuối hàng chờ hoặc sau quầy (chuyển ≤ 0,5 s, DEC-153) — tiết kiệm công đi bộ, giảm tải điều khiển | Hiện khi có hàng đợi/giả thuyết liên quan |
| **Chuyển giữ nguyên lựa chọn** | Khách đang theo dõi, thẻ sự cố đang mở không mất khi đổi góc (DEC-153) | Giảm chi phí chuyển |
| **Sổ quan sát ghi nhãn góc** | Mỗi giả thuyết ghi "ghim ở Tổng quan/FPP/TPP" như thông tin tự nhận biết; ở bước X hiện thêm nút "Xem lại bằng góc khác" nếu chưa đổi góc | Chỉ hiển thị, không chấm điểm |
| **Câu hỏi đoán-rồi-đo (tùy chọn)** | Ở FPP cuối hàng, thanh trượt "Mình nghĩ chờ bao lâu?" ghi giả thuyết cảm nhận; khi chạm khách, số đo hiện để đối chiếu (LO-98) | Chỉ khi người chơi chủ động mở |

**Hạn mức gợi ý:** ≤ 1 gợi ý đổi góc cho mỗi sự cố và ≤ 1 cho mỗi buổi; dừng hẳn sau khi người chơi đã **tự** đổi góc ≥ 2 lần; có công tắc tắt; **không** gợi ý trong khi đang có thẻ sự cố "đang dạy" chưa được đọc, và không gợi ý khi đang bật Giảm chuyển động nếu gợi ý đó là FPP. Không thưởng điểm, huy hiệu hay mục tiêu "đã dùng FPP".

#### 30.11.3. Chống bỏ lỡ sự cố khi đang ở FPP/TPP

**Nguyên tắc:** *sự cố không được phụ thuộc góc nhìn để được biết đến.* Thẻ sự cố theo nguyên tắc "pull" (§30.6.3; khớp `06` §2.5: tên + biểu tượng + đồng hồ đếm ngược) nằm ở **vị trí HUD cố định như nhau ở cả 3 chế độ**; số tác động chỉ hiện khi chạm. Trần sự cố đồng thời (≤ 1 đang dạy, ≤ 2 đang hoạt động) áp dụng nguyên xi, không đổi theo góc nhìn.

**Lớp thông tin L0–L3 áp dụng cho FPP:**

| Lớp | Tổng quan | FPP/TPP |
| :--- | :--- | :--- |
| L0 Cảnh | Như §30.6.1 | Như nhau; chi tiết gần hơn (DEC-154), **vẫn không có biểu tượng** |
| L1 Khách tiêu điểm | ≤ 4 trong khung nhìn quán, ≤ 6 trên phố | **Trần giữ nguyên; "trong khung nhìn" tính theo khung nhìn camera hiện tại** nên FPP (hẹp hơn) thấy ít hơn; biểu tượng/biểu hiện phải đọc rõ ở cự ly gần và không chồng lên mặt khách (1 biểu tượng/khách) |
| **L1' Tín hiệu ngoại vi** (mới, chỉ FPP/TPP) | — | Sự cố/khách tiêu điểm **ngoài khung nhìn**: **một** chỉ báo cạnh màn hình (mũi tên/viền) hướng về nguồn; **tối đa 2 cùng lúc** (khớp trần 2 sự cố đồng thời); kèm **âm thanh định hướng** phân biệt loại sự cố (kênh thứ hai, §30.9) |
| L2 Hành trình 1 khách | Chạm khách | Nhắm/chạm khách (DEC-152) |
| L3 Bộ đếm bằng chứng/Phễu | Pull | **Cùng thao tác pull**; không tự mở khi đang ở FPP |

**Quy tắc thêm:**
* **Không tự chuyển camera hộ người chơi.** Cưỡng chế đổi góc gây mất kiểm soát và say chuyển động; chỉ hiện chip "Xem" một chạm, người chơi chấp nhận thì chuyển (≤ 0,5 s) hoặc xoay hướng nhìn mượt.
* **Mỗi sự cố có tín hiệu đọc được ở ít nhất một trong hai cách:** nằm trong tầm FPP quen (hàng chờ, POS gần quầy) hoặc có tín hiệu ngoại vi. Bảng gợi ý cho Designer: INC-01 hàng trước mặt (trong khung); INC-02 kệ phía sau quầy → chip/ngoại vi; INC-03 màn POS gần quầy (trong khung); INC-04/05 dòng người qua cửa, ghế trống → ngoại vi + âm thanh; INC-06 shipper trước cửa → ngoại vi + âm thanh; INC-07 (chuỗi uy tín, nhiều ngày) không phụ thuộc góc, đi qua Sổ cái ngày; INC-08 biển khuyến mãi bên cạnh → chỉ thấy rõ ở Tổng quan/Phố, ghi nhận trong bản chất "góc nhìn có điểm mù".
* **Không thêm mini-map/radar ở MVP:** thêm phần tử HUD mới có nguy cơ vượt always-on ≤ 5; nếu Designer đề xuất thì BA phải kiểm.
* **Sổ cái ngày gắn cờ "ngoài tầm nhìn"** cho sự cố xảy ra khi nó ngoài khung nhìn của camera và người chơi không phản ứng trong thời hạn BR-053, như cờ "không quan sát" (§30.6.4): rubric biết bằng chứng yếu hơn, **không phạt**.
* **Bộ điều phối giáo dục** (§30.6.3) không cho ra sự cố "đang dạy" mới trong ~vài giây ngay sau khi đổi góc (để người chơi định hướng lại) [GIẢ ĐỊNH]; sự cố vẫn xảy ra theo xác suất kinh tế (mô phỏng thắng).

#### 30.11.4. Nhận thức và say chuyển động

* **Tải điều khiển:** FPP/TPP thêm việc di chuyển/nhìn trong bộ nhớ làm việc, nhất là mobile (joystick ảo + vuốt). Vì vậy **mặc định ở U0–U1 là Tổng quan**; avatar vẫn dùng được từ đầu, hệ thống chỉ nhớ lựa chọn sau khi người chơi đổi (DEC-123).
* **Thiên lệch cảm nhận thời gian:** ở FPP chờ thường *cảm thấy* khác con số; đây chính là bài học LO-98/KN-57, không phải lỗi.
* **Say chuyển động (mâu thuẫn thị giác–tiền đình)** do rung đầu, FOV hẹp, tăng tốc, xoay nhanh, khung hình thấp. **Giảm chuyển động (Reduced Motion)** gồm: tắt head bob (đã mặc định, DEC-156); FOV mặc định 80–90° trong thanh trượt 60–100°; giảm tốc độ xoay nhìn; **vignette** khi di chuyển; chọn **dịch chuyển tức thời (blink)** thay vì đi bộ liên tục; tắt rung camera khi sự cố; chuyển buổi và chuyển góc bằng cross-fade thay vì zoom (kể cả hoạt ảnh DEC-117); tự bật khi hệ điều hành báo `prefers-reduced-motion`; nhắc **một lần** lần đầu vào FPP ("Khó chịu? Bật Giảm chuyển động hoặc về Toàn cảnh"). Khi game tăng tốc cao ở FPP, **gợi ý** (không ép) về Tổng quan.
* **Không thiệt thòi học tập:** bật Giảm chuyển động hay không bao giờ dùng FPP **không** làm giảm điểm rubric (mọi LO đạt ở Tổng quan).

#### 30.11.5. Mục tiêu học tập và khái niệm mới (LO-98 → LO-100, KN-57)

| Mã | Phát biểu mục tiêu | Bloom | Cơ chế | Cách đo |
| :--- | :--- | :--- | :--- | :--- |
| **LO-98** | **Đối chiếu** thời gian chờ **cảm nhận** (đoán từ vị trí khách ở FPP) với thời gian chờ **đo được** và nhận ra chênh lệch | Hiểu → Đánh giá | Câu hỏi đoán-rồi-đo (tùy chọn); chạm khách | Sai số ước lượng sau 3 lần đo giảm ≥ 25% [GIẢ ĐỊNH]; nhận ra "cảm nhận ≠ đo" trong T-30E |
| **LO-99** | **Chọn** góc nhìn phù hợp câu hỏi (Tổng quan để tìm nút thắt/luồng; FPP/TPP để cảm nhận và kiểm chứng) và **kiểm chứng** giả thuyết bằng ≥ 2 góc/nguồn trước khi kết luận (mở rộng LO-91) | Đánh giá | Nút "Góc kiểm chứng"; Sổ quan sát nhãn góc | SA-30h ≥ 40% giả thuyết [GIẢ ĐỊNH]; không bắt buộc |
| **LO-100** | **Nhận biết** điểm mù của góc nhìn đang dùng và **xử lý** sự cố nằm ngoài khung nhìn bằng tín hiệu ngoại vi | Phân tích → Áp dụng | L1' tín hiệu ngoại vi + thẻ pull ở HUD | SA-30i (độ trễ phản ứng ngoài khung ≤ 1,5× trong khung) |

> Thuộc **NL-6 (Kỷ luật ra quyết định)**; không tạo năng lực mới. LO-98..100 chỉ có từ **VS2** (khi có FPP/TPP, DEC-155); VS1 chỉ đo LO-85…LO-97 bằng Tổng quan.

**KN-57. Điểm mù của góc nhìn & thiên lệch vị trí (Vantage-point Bias)** — khái niệm phương pháp luận (nối LO-91 và kiểm định giả thuyết), không phải khái niệm kinh tế mới.
* **(a) Trực giác:** đứng cuối hàng thấy hàng dài vô tận; đứng trên tầng hai thấy cả hàng lẫn cái bếp ngập phiếu. Mỗi chỗ đứng đúng *một phần*.
* **(b) Quy tắc ngón tay:** *"Đứng gần để cảm nhận, đứng xa để nhìn ra nguyên nhân; muốn chắc thì lấy cả hai, rồi chốt bằng số."*
* **(c) "Công thức":** chênh lệch cảm nhận `|W_cảm nhận − W_đo| / W_đo` với `W_đo` lấy từ Sổ cái hàng đợi (khớp DEC-105); không có công thức đóng cho thiên lệch.
* **Microcopy (Sổ quan sát, chỉ khi người chơi đã dùng ≥ 2 góc):** > Bạn ước lượng chờ {guess} phút khi đứng ở cuối hàng; số đo là {measured} phút. Bạn đang xem từ {mode}; hãy kiểm chứng bằng một góc khác hoặc bằng số.
* **Thứ tự mở:** không theo mốc cố định mà theo hành vi (đã dùng ≥ 2 góc và ghim ≥ 1 giả thuyết), sớm nhất ở **U2**, giãn ≥ 1 tuần game sau KN-56 (§30.6.3: ≤ 2 khái niệm mới/tuần).

#### 30.11.6. Đo transfer và chỉ số hành vi

**T-30E — "Hai nhân chứng" (KN-57, LO-98/99).** Cố vấn NPC A: "Tôi đứng cuối hàng thấy chờ cả nửa tiếng." NPC B: "Tôi nhìn từ tầng trên thấy hàng ngắn, chờ chắc chỉ vài phút." Kèm số đo thật (ví dụ chờ trung bình 6 phút, 3 khách bỏ về) [GIẢ ĐỊNH]. Hỏi: "Ai đúng? Bạn cần thêm gì để quyết định?" *Đạt:* nhận ra cả hai đều có điểm mù, đòi/đọc số đo, chọn đòn bẩy theo nút thắt chứ không theo cảm giác. Far transfer: đánh giá một nhà hàng chỉ qua một lần ghé hoặc chỉ qua điểm sao.

| Mã | Chỉ số (đo từ telemetry) | Ý nghĩa | Ngưỡng/ghi chú [GIẢ ĐỊNH] |
| :--- | :--- | :--- | :--- |
| **SA-30g** | Tần suất đổi góc/giờ chơi, tách **chủ động** và **do gợi ý** | Mức dùng góc nhìn. **Không dùng làm điểm** (chống gaming); chỉ để điều chỉnh UX | Dùng nhiều ≠ học tốt hơn |
| **SA-30h** | Tỷ lệ giả thuyết được kiểm chứng bằng ≥ 2 góc/nguồn trước khi đổi đòn bẩy | Kỷ luật kiểm chứng (LO-99) | ≥ 40%; **không bắt buộc**, người chỉ dùng Tổng quan + số vẫn đạt |
| **SA-30i** | Độ trễ phản ứng sự cố **ngoài** khung nhìn so với **trong** khung | Hiệu quả tín hiệu ngoại vi (LO-100) | ≤ 1,5× |
| **SA-30j** | Tỷ lệ sự cố bị bỏ lỡ (không phản ứng trong thời hạn BR-053) ở FPP/TPP so với Tổng quan | Phát hiện thiết kế gây bỏ lỡ | ≤ 1,3×; vượt ⇒ sửa thiết kế, **không** trách người chơi |
| **SA-30k** | Thoát FPP sớm (< X giây), bật Giảm chuyển động, hoặc quay lại Tổng quan ngay sau khi vào FPP | Tín hiệu say chuyển động/khó chịu | Chỉ dùng cải thiện UX, tổng hợp ẩn danh, **không** dùng chấm điểm |

#### 30.11.7. Yêu cầu gửi vai trò khác cho §30.11

* **Designer 3D:** tham số FPP/TPP (FOV 80–90° mặc định, 60–100° chỉnh được; không head bob mặc định; vignette; blink; cross-fade; Reduced Motion preset); biểu hiện khách và biểu tượng L1 đọc rõ ở cự ly gần (FPP) và không chồng; **chỉ báo cạnh màn hình + âm thanh định hướng** cho sự cố ngoài khung (tối đa 2); tín hiệu đọc được mỗi sự cố ở FPP (bảng §30.11.3); thẻ pull cùng vị trí HUD ở cả 3 chế độ; đảm bảo biểu tượng đủ tương phản ở cảnh Tối (§30.10.6) cả ở FPP; không mini-map nếu chưa qua kiểm always-on.
* **Senior BA:** AC chuyển góc không đổi lựa chọn đang chọn và ≤ 0,5 s (DEC-153); AC "**mọi LO đạt được chỉ với Tổng quan**" (tiêu chí khả dụng, không có LO nào chỉ ở FPP); AC Reduced Motion (bao gồm `prefers-reduced-motion`); hạn mức gợi ý đổi góc (§30.11.2); AC thẻ sự cố pull ở HUD cho 3 chế độ và tín hiệu ngoại vi; Sổ quan sát nhãn góc; ghi **DEC-123** vào `03` §13; **ý kiến về O-12:** Giảng viên đề nghị **giữ VS2** (DEC-155), không kéo FPP/TPP lên VS1, vì VS1 chỉ cần INC-01 đọc được ở Tổng quan và FPP làm tăng tải điều khiển ở lần chơi đầu.
* **Tech Lead:** avatar/camera/input tách khỏi Sim, vị trí/hướng nhìn avatar **không** đi vào mô phỏng (DEC-151); telemetry học tập (từ VS2.2): `camera.changed{from,to,reason: manual|hotkey|nudge,selection}`, `camera.dwell{mode}` (suy từ `camera.changed`), `avatar.interacted{target_kind,mode}` (cùng pipeline lệnh, DEC-152), `periphery.cue_shown{inc_id,type}`, `periphery.cue_acted`, `incident.offscreen{inc_id,mode}`, `reduced_motion.toggled{source: user|os}`, `fov.changed`, `fpp.exit_early{secs}`, `observation.estimate{guess,measured}`. Chỉ gửi **tổng hợp** (không lưu quỹ đạo di chuyển/hướng nhìn chi tiết), đúng tinh thần riêng tư.
* **Economist:** không có việc (DEC-151).

---

## 31. PHỤ LỤC — DANH MỤC KIỂM TRA TRƯỚC KHI ĐÓNG PHASE 1 (dành cho Vòng 2)

| # | Mục kiểm tra | Trạng thái v0.1 |
| :--- | :--- | :--- |
| 1 | 28 LO đều có cơ chế game dạy và cách đo bằng telemetry | Đạt (phụ thuộc X-2, X-3, X-4) |
| 2 | Mọi khái niệm trong lộ trình đều có đủ 3 lớp giải thích + microcopy | Đạt (17/17) |
| 3 | Mọi cơ chế gameplay đều gắn đúng 1 khái niệm chủ đạo | Đạt, trừ FCF (xem #24) và ROIC (xem X-4) |
| 4 | Số chỉ số always-on ≤ 5 ở mọi giai đoạn | Đạt |
| 5 | Không có màn hình nào hiện > 7 chỉ số | Đạt (cần Tech Lead xác nhận khi dựng) |
| 6 | Không quá 2 khái niệm mới/tuần game | Đạt |
| 7 | Khung Post-Mortem có đủ 6 phần, có cả P&L và Tiền mặt, có nhánh "Không làm gì" | Đạt |
| 8 | Có Post-Mortem cho thành công | Đạt (Mục 6.7) |
| 9 | Rubric 6 nhóm × 4 mức, mỗi mức có bằng chứng kép | Đạt |
| 10 | Có ít nhất 1 chỉ số đo chuyển giao (transfer) | Đạt (SA-09, T-20) |
| 11 | Mọi công thức đã được Chuyên gia Kinh tế rà soát | **Chưa** — 13 yêu cầu ở Mục 11 |
| 12 | Phụ lục Giả định đã được viết | **Chưa** — E-13 |
| 13 | 17 xung đột ở Mục 13 đã có quyết định | **Chưa** — Vòng 2 |

### Bổ sung kiểm tra cho v0.3 (Brief #02 và #03)

| # | Mục kiểm tra | Trạng thái v0.3 |
| :--- | :--- | :--- |
| 14 | LO-63…LO-68 đều có cơ chế game dạy và cách đo bằng telemetry | Đạt — xem §25.2 (cần Tech Lead xác nhận T-24 có lưu đồng tiền thanh toán của hợp đồng xuyên biên giới) |
| 15 | 6 khái niệm mới (KN-31…36) đều có đủ 3 lớp giải thích + microcopy | Đạt (6/6, §25.3) |
| 16 | Có Post-Mortem hoàn chỉnh cho rủi ro tỷ giá, dùng đúng số liệu bút toán mẫu của Chuyên gia Kinh tế | Đạt (§25.6) — **cần Chuyên gia Kinh tế xác nhận** mô hình sinh tỷ giá cho phép kịch bản một chiều này xảy ra ở tần suất hợp lý |
| 17 | Rubric năng lực mới có đủ 4 mức, mỗi mức có bằng chứng kép | Đạt (NL-10, §25.7) |
| 18 | Cảnh báo quá tải nhận thức khi chồng đa tiền tệ + đa người chơi + hợp đồng đã có cách giãn cụ thể theo mốc | Đạt (§25.5) — **cần BA/Tech Lead xác nhận** cổng năng lực NL-2 ≥ M2 trước hợp đồng nhập khẩu đầu tiên khả thi kỹ thuật |
| 19 | Mọi microcopy mới ở §25 đã có bản tiếng Anh | **Chưa** — xem nợ dịch thuật §26.4, ưu tiên cao từ M3 |
| 20 | 5 mẫu song ngữ chuẩn đã viết, thuật ngữ viết tắt xác nhận giữ nguyên ở 2 locale | Đạt (§26.2, §26.3) |
| 21 | Danh sách nợ dịch thuật đã liệt kê đủ các khối nội dung lớn của tài liệu | Đạt (§26.4) — cần cập nhật tiếp khi §15–§24 có bản dịch |
| 22 | Hệ quả của việc ngôn ngữ UI độc lập với quốc gia kinh doanh đã được nêu rõ cho số liệu và ẩn dụ văn hóa | Đạt (§26.5) — **cần Designer 3D xác nhận** độ co giãn UI khi hiển thị song song tiền tệ chức năng + USD + chuỗi tiếng Việt dài hơn |

### Bổ sung kiểm tra cho v0.6 (Brief #06)

| # | Mục kiểm tra | Trạng thái v0.6 |
| :--- | :--- | :--- |
| 23 | LO-73…LO-80 (Capacity-based + Burn-based) đều có cơ chế game dạy và cách đo bằng telemetry | Đạt — xem §28.2/§28.3 (cần BA xác nhận AC cho Thẻ Công suất tuần, Thẻ Lộ trình Gọi vốn SaaS) |
| 24 | 4 khái niệm mới (KN-41…44) đều có đủ 3 lớp giải thích + microcopy | Đạt (4/4, §28.5) |
| 25 | Có Post-Mortem hoàn chỉnh phân biệt "lỗ có chủ đích lành mạnh" và "thất bại thật" ở Burn-based | Đạt (§28.6) — **cần Chuyên gia Kinh tế xác nhận** ngưỡng Churn "ổn định" cho phép scale và mô hình phản ứng nhà đầu tư Series A |
| 26 | Cơ chế chống nhầm lẫn trực giác khi chơi nhiều ngành có đủ 3 lớp (Reorientation Prompt + mini-quiz cổng + thuật ngữ cảnh báo riêng theo điều kiện kích hoạt) | Đạt (§28.4) — **cần Tech Lead xác nhận** HUD đọc đúng `BusinessModel` để đổi tên/điều kiện cảnh báo (DEC-072) |
| 27 | 2 rubric năng lực mới (NL-11 Tư duy Công suất, NL-12 Tư duy Vốn mạo hiểm/Burn) có đủ 4 mức, mỗi mức có bằng chứng kép | Đạt (§28.7) |
| 28 | Thứ tự học đề xuất giữa các mô hình kinh doanh đã xác nhận, phân biệt rõ với thứ tự xây dựng kỹ thuật (DEC-074) | Đạt (§28.8) — **cần Senior BA** đưa điều kiện mở ngành vào Pre-Launch Setup/Epic "Chọn Mô hình Kinh doanh" |

### Bổ sung kiểm tra cho v0.7 (Brief #07)

| # | Mục kiểm tra | Trạng thái v0.7 |
| :--- | :--- | :--- |
| 29 | LO-81…LO-84 (kênh phân phối & CM theo kênh, product-channel fit, công suất bếp dùng chung, chính sách ship/CAC) đều có cơ chế game dạy và cách đo bằng telemetry | Đạt — xem §29.2 (cần BA xác nhận AC cho Thẻ Lệch Kênh, Thẻ Phân bổ Bếp, Màn Cấu hình Chính sách Ship) |
| 30 | 3 khái niệm mới (KN-45…47) đều có đủ 3 lớp giải thích + microcopy | Đạt (3/3, §29.3) — KN-46 cố ý chỉ hiện khi người chơi chủ động mở "Vì sao?", không đẩy vào luồng chính |
| 31 | Bài học Quán lẩu/giao hàng được dạy bằng hệ quả số liệu trước, gọi tên bài học sau — không dùng popup giảng giải trước khi người chơi hành động | Đạt (§29.4) — **cần Chuyên gia Kinh tế xác nhận** ngưỡng tỷ trọng giao hàng cảnh báo theo `FnbFormat` (hiện đánh dấu [GIẢ ĐỊNH]); **cần Tech Lead xác nhận** telemetry trigger theo hệ quả, không theo mốc thời gian cố định |
| 32 | Chính sách "ai chịu phí ship" tái dùng đúng công thức/microcopy CAC-LTV đã học (KN-11/12), không tạo khái niệm trùng lặp làm tăng tải nhận thức | Đạt (§29.6) — không có công thức mới cần Chuyên gia Kinh tế bổ sung, chỉ cần xác nhận ngưỡng LTV:CAC 1,5 áp dụng nhất quán cho nhóm khách giao hàng |

### Bổ sung kiểm tra cho v0.8 (Brief #09)

| # | Mục kiểm tra | Trạng thái v0.8 |
| :--- | :--- | :--- |
| 33 | LO-85…LO-92 (quan sát, sự cố, phễu phố) đều có cơ chế game dạy và cách đo bằng telemetry | Đạt — §30.3 (cần Tech Lead xác nhận bộ event ở §30.9; cần BA xác nhận AC Sổ quan sát/Bộ đếm bằng chứng) |
| 34 | 6 khái niệm mới (KN-48…53) đều có đủ 3 lớp + microcopy; KN-48/KN-53 phân biệt rõ | Đạt (6/6, §30.5) |
| 35 | Mỗi sự cố qua bài kiểm tra DEC-106 (1 KN, dấu vết dự báo, phụ thuộc quyết định, có đòn bẩy, đo được); mục trang trí/may rủi bị loại | Đạt cho 8 sự cố INC-01…L08 (§30.4); **cần Economist/BA** áp dụng §30.4.3 cho danh mục họ đang soạn |
| 36 | Chống quá tải: lớp L0–L3, trần L1 ≤ 4/quán và ≤ 6/phố, Focus Mode, ≤ 1 sự cố đang dạy/≤ 2 đồng thời, 4 công tắc lớp; always-on vẫn ≤ 5 (mục #4) | Đạt (§30.6) — **cần Designer/Tech Lead xác nhận** khả thi hiển thị; trần là [GIẢ ĐỊNH] cần playtest |
| 37 | Thứ tự mở khóa U0–U5 theo năng lực; không trùng lặp dạy với Thẻ Lệch Kênh/Thẻ Phân bổ Bếp (cổng gọi tên duy nhất) | Đạt (§30.7) — **cần BA** đưa vào AC E-36 và Epic Phố sống động |
| 38 | Có ≥ 2 tình huống đo transfer và chỉ số phát hiện "chỉ xem cho vui" | Đạt (T-30A/B/C, SA-30a…e, §30.8) — **cần Economist** xác nhận tham số tái hiện T-30C |

### Bổ sung kiểm tra cho v0.8.1 (vòng đối chiếu `06` + Phụ lục A Brief #09)

| # | Mục kiểm tra | Trạng thái v0.8.1 |
| :--- | :--- | :--- |
| 39 | Một bộ mã sự cố canonical INC-01..09; mỗi `INC-L0x` cũ xuất hiện ≤ 1 lần (bảng §30.4.1); không còn bậc `S0..S5` trong §30–§31 (điều kiện #2, #3 của `06` §7) | Đạt — kiểm bằng `grep -nP "\bS[0-5]\b"` và `grep -n "INC-L0"` trên §30–§31 |
| 40 | INC-01 có "LO đã duyệt" = Có (LO-85) để loader của Tech Lead không ép `enabled=false`; INC-02..08 cũng Có; INC-09 chưa duyệt, có điều kiện (§30.4.2) | Đạt (§30.4.1) — điều kiện #5 của `06` §7 |
| 41 | LO-93…LO-97 và KN-54…56 (học theo buổi) đủ cơ chế game, cách đo, 3 lớp + microcopy; có T-30D, SA-30f | Đạt (§30.10) — **cần Economist** xác nhận số $\kappa$ trích và chi phí ca theo giờ |
| 42 | Đồng hồ/buổi không làm vượt always-on ≤ 5; đỉnh có lịch không tính là sự cố; giờ mở khóa ở U0–U1 | Đạt (§30.10.6) — **cần BA/Tech Lead** xác nhận khi dựng HUD |

### Bổ sung kiểm tra cho v0.8.2 (Phụ lục B Brief #09)

| # | Mục kiểm tra | Trạng thái v0.8.2 |
| :--- | :--- | :--- |
| 43 | Mỗi góc nhìn (Tổng quan/FPP/TPP) có nêu dạy gì, che gì, thiên lệch; không mục tiêu học tập nào chỉ đạt được ở FPP (DEC-123) | Đạt (§30.11.1) — **cần BA** đưa thành AC khả dụng |
| 44 | Sự cố không phụ thuộc góc: thẻ pull ở HUD cố định cả 3 chế độ, trần L1 theo khung nhìn camera, tín hiệu ngoại vi ≤ 2, không tự chuyển camera, không thêm phần tử always-on | Đạt (§30.11.3) — **cần Designer/Tech Lead** xác nhận khả thi |
| 45 | Có Giảm chuyển động đầy đủ (FOV, vignette, blink, cross-fade, `prefers-reduced-motion`) và không phạt người không dùng FPP | Đạt (§30.11.4) |
| 46 | LO-98…100, KN-57 (3 lớp + microcopy), T-30E, SA-30g…k có cơ chế và telemetry; SA-30g/k không dùng làm điểm | Đạt (§30.11.5–6) — **cần Tech Lead** xác nhận telemetry `camera.changed`… |

---

*Hết tài liệu — Learning Design Spec v0.8.2. (Bản v0.7 trở về trước đã ghi cùng câu này.) Tài liệu này không sửa đổi `kich_ban_game.md`; mọi đề xuất điều chỉnh kịch bản gốc được nêu ở Mục 10 và chờ quyết định ở Vòng 2.*




