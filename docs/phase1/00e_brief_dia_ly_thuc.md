# BRIEF THAY ĐỔI PHẠM VI #05 — NEO VÀO ĐỊA LÝ THẬT (VIỆT NAM & TRUNG QUỐC)

| | |
| :--- | :--- |
| **Tài liệu** | Scope Change Brief #05 — Real-World Geography Grounding |
| **Phiên bản** | v1.0 |
| **Ngày** | 2026-11-18 |
| **Nguồn yêu cầu** | Chủ dự án |
| **Mức độ ảnh hưởng** | **Rất cao** — thay thế toàn bộ khái niệm "khu phố hư cấu" (CBD/University Hub/Suburban/Industrial) của kịch bản gốc bằng địa danh thật; thay đổi ưu tiên quốc gia MVP (bỏ Nhật Bản, chỉ VN + Trung Quốc trong giai đoạn hiện tại) |
| **Trạng thái** | Đã chốt, bắt buộc tích hợp vào Phase 1 Vòng 1E |
| **Siêu quyết định bị thay thế** | DEC-024 (`Việt Nam + Nhật Bản Must-have`) — nay là **Việt Nam + Trung Quốc**; kiến trúc 6 tiền tệ (DEC-021) vẫn giữ, nhưng chỉ VND/CNY được phát triển dữ liệu đầy đủ ở giai đoạn này |

---

## 1. Phát biểu yêu cầu gốc

> Sửa tiếp tài liệu: các khu vực chọn kinh doanh, khởi nghiệp sẽ căn cứ vào **đúng địa chỉ thật** tại đất nước đó. Hiện tại làm chỉ phát triển cho **Việt Nam và Trung Quốc**. **Mức sống, mật độ dân cư phải thật giống với số liệu ngoài đời thực.**

Khi được hỏi cụ thể, chủ dự án chốt danh sách địa phương:
- **Việt Nam (11 địa phương):** Hà Nội, Hồ Chí Minh, Đà Nẵng, Hải Phòng, Quảng Ninh, Nha Trang, Hưng Yên, Cần Thơ, Vũng Tàu, Đồng Nai, Bắc Ninh.
- **Trung Quốc (6 địa phương):** Bắc Kinh, Thượng Hải, Trùng Khánh, Chiết Giang, Quảng Đông, Vân Nam.

## 2. Quyết định đã chốt

| Mã | Quyết định | Lý do |
| :--- | :--- | :--- |
| **DEC-061** | **Huỷ mô hình khu phố hư cấu** (CBD/University Hub/Suburban/Industrial — PHẦN 2.1 kịch bản gốc) làm đơn vị KHÔNG GIAN DUY NHẤT. Thay bằng **địa danh thật** (thành phố/tỉnh → quận/huyện → tuyến phố) làm khung tọa độ chính; 4 loại hình khu vực kinh tế của kịch bản gốc (CBD, Đại học, Dân cư, Công nghiệp) trở thành **lớp phân loại chồng lên** địa danh thật (một quận thật có thể vừa là CBD vừa có khu đại học) | Giữ được giá trị thiết kế gameplay gốc (4 kiểu hành vi khách hàng) nhưng gắn vào tọa độ có thật, đo lường được |
| **DEC-062** | **Thay DEC-024:** MVP giai đoạn hiện tại chỉ phát triển đầy đủ dữ liệu cho **Việt Nam và Trung Quốc**. Nhật Bản/Hàn Quốc/Mỹ/Eurozone (đã có kiến trúc từ Brief #02) **tạm hoãn vô thời hạn**, không còn nằm trong lộ trình M3-M6 đã định; kiến trúc đa tiền tệ/đa quốc gia (DEC-021, 6 tiền tệ) giữ nguyên để không phải sửa code, chỉ dữ liệu tham số của 4 quốc gia còn lại chưa được phát triển | Tập trung nguồn lực hiệu chỉnh 2 quốc gia cho thật chính xác, thay vì 6 quốc gia hời hợt |
| **DEC-063** | **17 địa phương đã chốt** (11 VN + 6 CN) là **DANH SÁCH ĐÍCH (target list)** của giai đoạn phát triển VN+CN — không phải toàn bộ phải có trong MVP đầu tiên. BA chịu trách nhiệm xếp Must/Should/Won't cho thứ tự xây dựng thật (xem Mục 5) | 17 địa phương cùng lúc là khối lượng dữ liệu rất lớn; cần thứ tự ưu tiên để không trì hoãn M0-M2 |
| **DEC-064** | Mỗi địa phương trong danh sách đích phải có **bộ tham số thật, có nguồn, phân biệt rõ dữ liệu chính thức (official) và dữ liệu tham khảo cần xác minh thêm (reference, cần kiểm chứng)** — không được bịa số | Yêu cầu trực tiếp của chủ dự án: "mức sống, mật độ dân cư phải thật giống ngoài đời thực" |
| **DEC-065** | Khi người chơi "khảo sát thực địa" (Bước 1 kịch bản gốc), bản đồ hiển thị phải là **địa danh thật** (tên quận/huyện/tuyến phố thật của địa phương đã chọn), không phải tên hư cấu | Đúng yêu cầu "căn cứ vào đúng địa chỉ thật" |

## 3. Dữ liệu thật đã thu thập (baseline nghiên cứu — CẦN THẨM ĐỊNH TRƯỚC KHI KHÓA SỐ)

> **Cảnh báo về độ tin cậy:** Dữ liệu dưới đây được tổng hợp từ tìm kiếm web, pha trộn nguồn chính thức (Tổng cục Thống kê VN — GSO, Cục Thống kê Quốc gia Trung Quốc — NBS) và nguồn thứ cấp/blog thương mại (độ tin cậy thấp hơn, đã đánh dấu). **Trước khi khóa tham số cân bằng game, Chuyên gia Kinh tế phải xác minh lại bằng nguồn chính thức** (GSO: nso.gov.vn; NBS: stats.gov.cn). Đây là baseline để bắt đầu, không phải số liệu cuối.

### 3.1. Việt Nam — 11 địa phương

| Địa phương | Dân số `[THAM KHAO]` | Mật độ dân số `[THAM KHAO]` | Mức sống/chi phí sinh hoạt | Độ tin cậy |
| :--- | :--- | :--- | :--- | :--- |
| TP. Hồ Chí Minh | ~9 triệu (nội thành cũ) / ~14 triệu (sau sáp nhập với Bình Dương, Bà Rịa-Vũng Tàu) | ~4.292 người/km² (2019, trước sáp nhập) | Đắt đỏ nhất phía Nam; thuê 1 phòng ngủ trung tâm ~15,9 triệu₫/tháng; chi phí toàn phần ~28,9 triệu₫/tháng | Trung bình — số liệu sáp nhập 2025 chưa kiểm chứng chéo |
| Hà Nội | ~8,8 triệu (sau sáp nhập) | ~2.398 người/km² (2019) | Theo khảo sát 2025, Hà Nội là địa phương đắt đỏ nhất cả nước, cao hơn TP.HCM ~3%; lương kỹ năng trung bình ~9,8 triệu₫/tháng (Talentnet 2025); thuê 1PN trung tâm ~14 triệu₫/tháng | Trung bình-Cao |
| Đà Nẵng | ~3,07 triệu (sau sáp nhập với Quảng Nam) | ~1.883 người/km² (2019, trước sáp nhập) | Xếp hạng 5 cả nước về chi phí sinh hoạt (2025), đã tăng mạnh, không còn "rẻ" như trước; thuê 1PN trung tâm ~9,7 triệu₫/tháng; nhiều lao động thu nhập <10 triệu₫/tháng đang chịu áp lực giá nhà tăng | Trung bình |
| Hải Phòng | ~4,66 triệu (sau sáp nhập với Hải Dương) | Chưa xác định | Xếp hạng 3 cả nước về chi phí sinh hoạt (2025, theo cùng khảo sát xếp Đà Nẵng hạng 5) | Thấp — cần GSO xác minh |
| Cần Thơ | ~4,2 triệu (sau sáp nhập với Sóc Trăng, Hậu Giang) | Chưa xác định | Chưa có dữ liệu riêng | Thấp — cần nghiên cứu thêm |
| Bắc Ninh | ~3,62 triệu (sau sáp nhập với Bắc Giang) | Chưa xác định | Trung tâm công nghiệp (Samsung, điện tử) — mức lương công nghiệp cao hơn mặt bằng nông nghiệp lân cận | Thấp — cần nghiên cứu thêm |
| Hưng Yên | ~3,57 triệu (sau sáp nhập với Thái Bình) | Chưa xác định | Chưa có dữ liệu riêng | Thấp — cần nghiên cứu thêm |
| Quảng Ninh | Chưa xác định | Chưa xác định | Xếp hạng 2 cả nước về chi phí sinh hoạt (2025) — du lịch (Hạ Long) kéo giá lên | Thấp — cần nghiên cứu thêm |
| Nha Trang | ~535.000 (số liệu cũ, chưa rõ năm) | Diện tích ~251 km² | Thuê 1PN trung tâm ~11,3 triệu₫/tháng; chi phí toàn phần ~22,3 triệu₫/tháng; kinh tế du lịch chi phối | Thấp |
| Vũng Tàu | Chưa xác định (nay thuộc TP.HCM sau sáp nhập) | Chưa xác định | Chưa có dữ liệu riêng; du lịch biển, gần công nghiệp dầu khí | Thấp |
| Đồng Nai | Chưa xác định; một nguồn (chưa xác minh) nói Đồng Nai lên thành phố trực thuộc trung ương 30/4/2026 | Chưa xác định | Trung tâm công nghiệp lớn (gần TP.HCM) | Thấp — cần xác minh cả quy chế hành chính |

> **Lưu ý hành chính quan trọng:** Việt Nam đã sáp nhập tỉnh/thành năm 2025, làm thay đổi ranh giới hành chính của nhiều địa phương trong danh sách (TP.HCM sáp nhập Bình Dương + Bà Rịa-Vũng Tàu; Hải Phòng sáp nhập Hải Dương; Cần Thơ sáp nhập Sóc Trăng + Hậu Giang; Bắc Ninh sáp nhập Bắc Giang; Hưng Yên sáp nhập Thái Bình; Đà Nẵng sáp nhập Quảng Nam). Game cần quyết định dùng ranh giới hành chính **trước hay sau sáp nhập** — ảnh hưởng trực tiếp tới việc chọn "quận/huyện" cụ thể để mô phỏng. Đây là một xung đột mở cần chủ dự án/BA quyết (xem Mục 6).

### 3.2. Trung Quốc — 6 địa phương

| Địa phương | Dân số/GDP đầu người `[THAM KHAO]` | Chi phí sinh hoạt (so sánh) | Độ tin cậy |
| :--- | :--- | :--- | :--- |
| Bắc Kinh | GDP đầu người cao nhất cả nước (~31.723 USD, 2024); lương trung bình ~15.701 CNY/tháng (số liệu 2023, 2024 chưa công bố đầy đủ) | Đắt nhất cùng Thượng Hải; thuê 1PN trung tâm 6.000-15.000+ CNY/tháng | Trung bình |
| Thượng Hải | Thu nhập khả dụng đầu người cao nhất cùng Bắc Kinh, >85.000 CNY/năm (2024); lương trung bình ~12.434 CNY/tháng (2023) | Đắt nhất cả nước theo chỉ số sinh hoạt (39,1 so với thang tham khảo) | Trung bình |
| Trùng Khánh | Dân số ~32 triệu (do diện tích hành chính rất lớn); GDP đầu người thấp hơn các siêu đô thị do dân số đông | Thấp hơn đáng kể Bắc Kinh/Thượng Hải (chỉ số tham khảo ~1.180 so với Bắc Kinh ~1.740) | Thấp-Trung bình |
| Chiết Giang (tỉnh) | GDP tỉnh 2024 vượt GDP cả nước Hà Lan (quy mô rất lớn) | Chưa có số liệu đầu người riêng đáng tin; thủ phủ Hàng Châu có mức sinh hoạt ~32,8 theo thang tham khảo | Thấp — cần chọn thành phố cụ thể trong tỉnh |
| Quảng Đông (tỉnh) | Tổng GDP lớn nhất Trung Quốc (134,9 nghìn tỷ CNY); dân số 126,57 triệu kéo GDP đầu người xuống thấp hơn vẻ ngoài; lương Quảng Châu ~13.704 CNY/tháng (2023) | Quảng Châu/Thâm Quyến mức sinh hoạt cao (35,3-36,3 theo thang tham khảo) nhưng thấp hơn Bắc Kinh/Thượng Hải | Thấp — cần chọn thành phố cụ thể (Quảng Châu hay Thâm Quyến) |
| Vân Nam (tỉnh) | Không tìm được số liệu GDP tỉnh 2024 đáng tin; thủ phủ Côn Minh có GDP thành phố ~786,4 tỷ CNY (2024) | Một nguồn (độ tin cậy thấp) nói Côn Minh thấp hơn Bắc Kinh ~45%, thấp hơn Thượng Hải ~55% | Thấp — cần nghiên cứu thêm, nguồn hiện tại không đủ tin cậy |

> **Lưu ý cấp hành chính:** 3 địa phương đầu (Bắc Kinh, Thượng Hải, Trùng Khánh) là **thành phố trực thuộc trung ương** (municipality, tương đương cấp tỉnh) — có thể mô phỏng trực tiếp như 1 đơn vị "thành phố/quốc gia-con". 3 địa phương sau (Chiết Giang, Quảng Đông, Vân Nam) là **tỉnh**, cần chọn **1 thành phố cụ thể đại diện** trong tỉnh đó để mô phỏng mức sống/mật độ ở cấp quận/huyện (ví dụ Chiết Giang → Hàng Châu; Quảng Đông → Quảng Châu hoặc Thâm Quyến; Vân Nam → Côn Minh) — đây là quyết định cần chốt (xem Mục 6).

## 4. Yêu cầu kỹ thuật & nghiệp vụ

| Hạng mục | Yêu cầu |
| :--- | :--- |
| Mô hình dữ liệu địa lý | Thêm thực thể `Region` (quốc gia → tỉnh/thành → quận/huyện), mỗi node có tọa độ tham chiếu thật, mật độ dân số, chỉ số chi phí sinh hoạt, GDP/thu nhập đầu người — thay cho `Country` đơn tầng hiện có (Brief #02) |
| Lớp phân loại khu kinh tế | Giữ 4 nhãn CBD/Đại học/Dân cư/Công nghiệp từ kịch bản gốc nhưng gắn làm **thuộc tính của quận/huyện thật**, không phải khu hư cấu riêng — một quận thật có thể có >1 nhãn theo tỷ trọng (ví dụ Quận 1 TP.HCM: 80% CBD, 20% Du lịch) |
| Hiệu chỉnh tham số theo địa phương | Mỗi địa phương Must-have (xem Mục 5) cần Chuyên gia Kinh tế tự nghiên cứu/xác minh: giá thuê mặt bằng F&B theo m², lương lao động phổ thông/có kỹ năng, giá bán đồ uống phổ biến, mật độ dân cư quận trung tâm — không dùng số của thành phố lớn áp cho địa phương nhỏ |
| Bản đồ khảo sát thực địa (Bước 1 kịch bản gốc) | Tên đường/quận hiển thị trong game phải khớp tên thật của địa phương đã chọn (có thể hư cấu hóa nhẹ tên cụ thể của một tuyến phố/cửa hàng để tránh nhắm vào địa điểm/doanh nghiệp thật ngoài đời, nhưng cấu trúc quận/khu vực phải là thật) |

## 5. Đề xuất thứ tự xây dựng (BA xác nhận/sửa ở Vòng 1E)

| Bậc | Địa phương | Lý do ưu tiên |
| :--- | :--- | :--- |
| **Must (M0-M2)** | TP. Hồ Chí Minh, Hà Nội (Việt Nam) | Dữ liệu sẵn có nhiều nhất, đủ đối lập (CBD cực đắt vs các quận khác), đúng tinh thần kịch bản gốc |
| **Must (M3)** | 1 thành phố Trung Quốc (đề xuất Bắc Kinh HOẶC Thượng Hải — dữ liệu sẵn có nhất) | Mở quốc gia thứ 2 đúng theo DEC-062, dữ liệu đáng tin cậy nhất trong 6 địa phương CN |
| **Should (M4-M5)** | Đà Nẵng, Hải Phòng (VN); Trùng Khánh hoặc 1 thành phố đại diện tỉnh Quảng Đông/Chiết Giang (CN) | Dữ liệu tồn tại nhưng cần nghiên cứu thêm trước khi hiệu chỉnh |
| **Should/Won't (M6+)** | Nha Trang, Cần Thơ, Quảng Ninh, Bắc Ninh, Hưng Yên, Vũng Tàu, Đồng Nai (VN); Vân Nam/Côn Minh và tỉnh còn lại (CN) | Dữ liệu hiện tại quá mỏng, cần nghiên cứu riêng cho từng địa phương trước khi đưa vào |

## 6. Việc cần quyết định trước khi khóa Mục 3 thành tham số chính thức

| # | Vấn đề | Ai quyết |
| :-- | :--- | :--- |
| 1 | Dùng ranh giới hành chính Việt Nam **trước hay sau sáp nhập 2025** cho 11 địa phương | Chủ dự án/BA |
| 2 | Chọn thành phố đại diện cụ thể cho 3 tỉnh Trung Quốc (Chiết Giang, Quảng Đông, Vân Nam) | Chủ dự án/Chuyên gia Kinh tế |
| 3 | Chốt 1 thành phố CN để Must-have ở M3 (Bắc Kinh hay Thượng Hải) | Chủ dự án |
| 4 | Xác minh toàn bộ số liệu Mục 3 bằng nguồn chính thức (GSO, NBS) trước khi hiệu chỉnh game — khối lượng nghiên cứu lớn, cần phân bổ thời gian riêng | Chuyên gia Kinh tế |

## 7. Nhiệm vụ Vòng 1E cho từng vai trò

| Vai trò | Việc cần làm |
| :--- | :--- |
| **Chuyên gia Kinh tế** | Thiết kế thực thể `Region` 3 tầng; viết lại bảng tham số quốc gia (Mục 5, Brief #02) thành bảng tham số **theo địa phương thật** cho ít nhất TP.HCM, Hà Nội và 1 thành phố Trung Quốc Must-have; đánh dấu rõ nguồn/độ tin cậy từng số; thiết kế framework để BA/vận hành viên tự thêm địa phương mới sau này theo cùng khung |
| **Giảng viên** | Xác nhận không có xung đột sư phạm lớn (địa lý thật giúp bài học thật hơn); nếu có, nêu — ví dụ: cần cảnh báo khi số liệu game khác số liệu thật ngoài đời vì đã đơn giản hóa |
| **Senior BA** | Cập nhật Scope Map theo Mục 5 (thứ tự Must/Should/Won't 17 địa phương); cập nhật Data Dictionary (`Region` thay/mở rộng `Country`); cập nhật user story khảo sát thực địa (Bước 1) dùng tên quận/phố thật; quyết định sơ bộ Mục 6 #1 nếu chủ dự án chưa phản hồi kịp, ghi rõ là tạm |
| **Tech Lead** | Thiết kế schema `Region` (3 tầng, mở rộng được), nguồn dữ liệu tọa độ/ranh giới thật (geo data) cho dựng bản đồ, không cần độ chính xác GIS tuyệt đối nhưng phải đúng tên và vị trí tương đối |
