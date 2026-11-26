# BRIEF THAY ĐỔI PHẠM VI #03 — ĐA NGÔN NGỮ (EN/VI)

| | |
| :--- | :--- |
| **Tài liệu** | Scope Change Brief #03 — Localization (i18n) |
| **Phiên bản** | v1.0 |
| **Ngày** | 2026-11-18 |
| **Nguồn yêu cầu** | Chủ dự án |
| **Mức độ ảnh hưởng** | Trung bình — chạm mọi chuỗi văn bản, không đổi mô hình kinh tế hay kiến trúc dữ liệu cốt lõi |
| **Trạng thái** | Đã chốt, bắt buộc tích hợp vào Phase 1 Vòng 1C (cùng Brief #02) |
| **Tài liệu liên quan** | `00a_brief_the_gioi_online.md`, `00b_brief_da_tien_te.md` |

---

## 1. Phát biểu yêu cầu gốc

> Cho chọn ngôn ngữ. Hiện tại sẽ chỉ làm duy nhất **tiếng Anh và tiếng Việt**. Người dùng có thể **switch qua lại giữa 2 ngôn ngữ**.

## 2. Quyết định đã chốt

| Mã | Quyết định | Lý do |
| :--- | :--- | :--- |
| **DEC-030** | Hỗ trợ 2 locale ở MVP: `vi-VN`, `en-US`. Kiến trúc i18n tổng quát để thêm locale sau mà không phải sửa code hiển thị | Theo yêu cầu; dự án đa quốc gia (Brief #02) chắc sẽ cần thêm `ja-JP`, `ko-KR`, `zh-CN` sau |
| **DEC-031** | **Ngôn ngữ UI độc lập với tiền tệ/quốc gia kinh doanh.** Người chơi ở Nhật vẫn có thể đọc game bằng tiếng Việt, và ngược lại | Ngôn ngữ là lựa chọn người dùng, không phải thuộc tính công ty trong game (khác với tiền tệ chức năng ở Brief #02, vốn gắn với quốc gia doanh nghiệp) |
| **DEC-032** | Chuyển ngôn ngữ **tức thì, không cần tải lại game** (hot-swap toàn bộ string đang hiển thị) | Trải nghiệm mượt, đúng yêu cầu "switch qua lại" |
| **DEC-033** | Toàn bộ chuỗi văn bản động do hệ thống sinh ra (microcopy giảng dạy, Post-Mortem, tên biến cố, thông báo lỗi nghiệp vụ) phải lấy từ **key tra cứu (translation key)**, không hard-code chuỗi gốc một ngôn ngữ trong logic | Nếu hard-code tiếng Việt trong Simulation Core, chuyển sang tiếng Anh sẽ thiếu nội dung quan trọng nhất của game — Post-Mortem |
| **DEC-034** | **Số liệu không dịch, chỉ định dạng theo locale hiển thị** (dấu phân cách nghìn, vị trí ký hiệu tiền tệ) — tách bạch khỏi Brief #02 (tiền tệ chức năng/giao dịch không đổi khi đổi ngôn ngữ UI) | Tránh nhầm "đổi ngôn ngữ" với "đổi tiền tệ" — đây là lỗi điển hình |
| **DEC-035** | Thuật ngữ chuyên môn (CM, BEP, CCC, DIO/DSO/DPO...) giữ nguyên dạng viết tắt tiếng Anh ở cả 2 locale, chỉ dịch phần diễn giải | Đây là chuẩn ngành thật; game dạy người chơi thuật ngữ dùng được ngoài đời |

## 3. Phạm vi chuỗi văn bản cần dịch

| Nhóm | Ví dụ | Ghi chú |
| :--- | :--- | :--- |
| UI tĩnh | Nhãn nút, menu, tiêu đề màn hình, nhãn cột báo cáo | Khối lượng lớn nhất, ít rủi ro nhất |
| Microcopy giáo dục | Tooltip 3 lớp, mini-lecture, cảnh báo điều khoản hợp đồng rủi ro | Do Giảng viên sở hữu nội dung gốc (hiện viết tiếng Việt) — cần bản tiếng Anh tương đương về sư phạm, không dịch máy từng chữ |
| Post-Mortem Analyzer | Toàn bộ 6 phần, mọi câu diễn giải nguyên nhân | Sinh ra **động** từ dữ liệu người chơi → template phải tham số hóa theo locale, không ghép chuỗi tiếng Việt cứng |
| Tên thực thể trong game | Tên khu phố, tên NPC, tên sự kiện ngẫu nhiên, tên đối thủ AI | Cần quyết định: dịch hẳn hay giữ tên gốc + phụ đề (ví dụ "Khu Phố Đại Học (University Hub)") |
| Nội dung do người chơi tạo (UGC) | Tên công ty, tên món, điều khoản hợp đồng tự do nhập | **Không dịch** — hiển thị nguyên văn như người chơi nhập, không phụ thuộc locale |
| Thông báo lỗi & quy tắc nghiệp vụ | "Không đủ tiền mặt để trả lương", cảnh báo mất thanh khoản | Phải nhất quán thuật ngữ với báo cáo tài chính |

## 4. Yêu cầu kỹ thuật (cho Tech Lead)

1. Mọi chuỗi hiển thị đi qua một **lớp resolve key → string theo locale hiện tại**; không nối chuỗi bằng string gốc trong code nghiệp vụ.
2. Template có tham số (ví dụ Post-Mortem: *"Bạn mất {percent}% khách vì đối thủ {name} giảm giá {discount}%"*) phải hỗ trợ **thứ tự từ khác nhau giữa 2 ngôn ngữ** — không ghép chuỗi bằng `+`, dùng placeholder có tên.
3. Số và tiền tệ định dạng theo **locale hiển thị** (dấu phân cách) nhưng **giá trị và mã tiền tệ** lấy từ tiền tệ chức năng của Brief #02 — hai hệ thống (locale ngôn ngữ và tiền tệ chức năng) độc lập nhưng cùng chạy qua tầng formatting.
4. Cờ ngôn ngữ là **thuộc tính của tài khoản/thiết bị người dùng**, lưu phía client + đồng bộ hồ sơ; không phải thuộc tính của shard hay company.
5. Chuẩn bị sẵn cấu trúc cho locale thứ 3+ (file resource theo mã ISO, không gắn cứng "2 ngôn ngữ" vào kiểu dữ liệu).
6. Kiểm tra độ dài chuỗi: tiếng Việt có dấu thường dài hơn tiếng Anh 15–30%; UI không được vỡ layout khi đổi ngôn ngữ (liên quan Designer).

## 5. Yêu cầu cho BA

- Thêm feature "Chọn & chuyển đổi ngôn ngữ" vào Scope Map (Must-have, chi phí thấp, rủi ro thấp).
- User story: đổi ngôn ngữ trong Settings, đổi ngay tại màn hình onboarding lần đầu, mặc định theo ngôn ngữ hệ điều hành nếu được hỗ trợ (vi/en) hoặc tiếng Anh nếu không.
- Quy tắc: không được trộn 2 ngôn ngữ trên cùng 1 màn hình (trừ UGC và thuật ngữ viết tắt theo DEC-035).
- Bổ sung Data Dictionary: `LocaleCode` trên hồ sơ người dùng.

## 6. Yêu cầu cho Giảng viên

- Mọi microcopy, tooltip, Post-Mortem viết ở Vòng 1B bằng tiếng Việt cần một **bản đối chiếu tiếng Anh tương đương về mặt sư phạm** (không bắt buộc dịch ngay toàn bộ ở Phase 1, nhưng phải thiết kế mỗi đơn vị nội dung dưới dạng cặp key + 2 bản, và nêu rõ đơn vị nào đã có bản tiếng Anh, đơn vị nào còn nợ).
- Xác nhận thuật ngữ viết tắt (CM, BEP, CCC...) giữ nguyên ở cả hai ngôn ngữ theo DEC-035.

## 7. Yêu cầu cho Designer 3D

- Chừa khoảng trống UI co giãn được cho chuỗi tiếng Việt dài hơn tiếng Anh ~15–30%; không dùng layout cố định pixel cho nhãn text.
- Cờ chọn ngôn ngữ hiển thị ở màn hình Settings và màn onboarding đầu tiên; mô tả vị trí trong wireframe.

## 8. Tác động lên mốc phát hành

| Mốc | Điều chỉnh |
| :--- | :--- |
| M0 | Lớp i18n (key→string, 2 locale) có mặt từ dòng code đầu tiên của UI, không làm sau |
| M1–M2 | 100% UI tĩnh và quy tắc nghiệp vụ có cả 2 bản; Post-Mortem bắt đầu bằng tiếng Việt, bản tiếng Anh song song khi nội dung ổn định |
| M3–M6 | Hoàn thiện bản tiếng Anh cho toàn bộ microcopy giáo dục và Post-Mortem; QA kiểm tra không còn chuỗi hard-code |
