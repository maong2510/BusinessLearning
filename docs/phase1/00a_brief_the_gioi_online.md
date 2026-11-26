# BRIEF THAY ĐỔI PHẠM VI — THẾ GIỚI ONLINE & NGƯỜI CHƠI LÀ CHỦ THỂ KINH TẾ

| | |
| :--- | :--- |
| **Tài liệu** | Scope Change Brief #01 — Player-as-Economic-Actor |
| **Phiên bản** | v1.0 |
| **Ngày** | 2026-11-18 |
| **Nguồn yêu cầu** | Chủ dự án |
| **Mức độ ảnh hưởng** | **Cao** — thay đổi kiến trúc, cân bằng kinh tế, thiết kế giáo dục và backlog |
| **Trạng thái** | Đã chốt, bắt buộc tích hợp vào Phase 1 Vòng 1B |

---

## 1. Phát biểu yêu cầu gốc

> Game là game online. Toàn bộ người chơi join vào đều có thể đóng vai **đối tác kêu gọi hợp tác với mô hình của họ**, hoặc **tạo cạnh tranh**, hoặc **tác động lẫn nhau qua các tình huống giống ngoài đời thực**.

### 1.1. Diễn giải thiết kế (Design Interpretation)

Người chơi khác **không phải là nội dung trang trí** mà là **nguồn gốc của phần lớn biến cố kinh tế**. Hệ quả thiết kế:

1. Mọi người chơi trong cùng một thế giới chia sẻ **một nền kinh tế duy nhất**: cùng quỹ nhu cầu (TAM), cùng thị trường mặt bằng, cùng thị trường nguyên liệu, cùng thị trường lao động, cùng thị trường vốn.
2. Một người chơi **không chỉ là một chủ quán**. Họ có thể chọn vị thế trong chuỗi giá trị: chủ quán, nhà đầu tư, chủ nhà, nhà cung cấp, bếp trung tâm, KOL, môi giới, chủ nợ.
3. Hành động của người chơi A phải **đi vào báo cáo tài chính của người chơi B** qua các kênh có thể đo đếm được: giá, nhu cầu, chi phí, công nợ, nhân sự, uy tín.
4. Cơ chế tương tác phải **phản chiếu đời thực**, không phải PvP kiểu game: đòn tấn công là hợp đồng, giá cả, thông tin và tốc độ, không phải sát thương.

### 1.2. Quyết định phạm vi (thay thế DEC trước đó)

| Mã | Quyết định | Lý do |
| :--- | :--- | :--- |
| DEC-001 (huỷ) | ~~MVP là chơi đơn, multiplayer để Phase 3~~ | Mâu thuẫn với tầm nhìn sản phẩm |
| **DEC-010** | **Kiến trúc server-authoritative, multiplayer-first ngay từ dòng code đầu tiên** | Gắn multiplayer vào sau sẽ phải viết lại Simulation Core, ledger và chống gian lận |
| **DEC-011** | MVP = **1 thế giới chia sẻ (shard) cho 1 quận, 24–60 người chơi đồng thời**, không phải MMO toàn thành phố | Đủ để sinh ra áp lực cạnh tranh và nhu cầu hợp tác thật, vẫn kiểm soát được rủi ro kỹ thuật và cân bằng |
| **DEC-012** | **Chế độ chơi đơn vẫn tồn tại nhưng là "chế độ tập lái"**: cùng Simulation Core, các vai trò người chơi khác do NPC-AI đảm nhiệm | Người mới cần nơi an toàn để học; đồng thời là môi trường test deterministic cho QA |
| **DEC-013** | **NPC đóng thế (NPC Fill)**: mọi vị thế kinh tế chưa có người chơi nắm giữ đều do NPC đảm nhiệm theo cùng luật | Server ít người vẫn phải có nền kinh tế đầy đủ; tránh "thế giới trống" |
| **DEC-014** | **Quán vẫn vận hành khi người chơi offline** theo SOP và ngân sách đã thiết lập, với hiệu suất suy giảm có kiểm soát | Công bằng theo múi giờ và thời gian rảnh; chống cơ chế "ai online nhiều hơn thì thắng" |

---

## 2. Bảy vị thế người chơi trong chuỗi giá trị (Player Archetypes)

Mỗi người chơi chọn một vị thế chính, có thể kiêm nhiệm khi đủ vốn và uy tín. Mỗi vị thế có bảng cân đối, dòng tiền và bài học kinh tế riêng.

| Mã | Vị thế | Nguồn thu chính | Rủi ro đặc trưng | Bài học kinh tế trọng tâm |
| :--- | :--- | :--- | :--- | :--- |
| ARC-01 | **Chủ quán / Nhà vận hành (Operator)** | Lãi góp từ bán hàng | Đứt dòng tiền, bão hòa thị trường | CM, BEP, CCC, unit economics |
| ARC-02 | **Nhà đầu tư / Đối tác góp vốn (Investor / Angel)** | Cổ tức, chênh lệch định giá khi thoái vốn | Đầu tư vào mô hình lỗ, bị pha loãng, mất quyền kiểm soát | Định giá, due diligence, cấu trúc cổ phần, IRR |
| ARC-03 | **Chủ nhà / Nhà đầu tư mặt bằng (Landlord)** | Tiền thuê, tăng giá khi khu phố lên giá | Mặt bằng trống, khách thuê phá sản | Dòng tiền thụ động, chi phí cơ hội của tài sản, định giá BĐS theo yield |
| ARC-04 | **Nhà cung cấp / Bếp trung tâm (Supplier / Central Kitchen)** | Bán nguyên liệu, bán thành phẩm B2B | Phụ thuộc vài khách lớn, tồn kho hư hỏng, bị nợ xấu | Kinh tế quy mô, công nợ, quản trị tồn kho, rủi ro tập trung khách hàng |
| ARC-05 | **Chủ nợ / Nhà cho vay ngang hàng (Private Lender)** | Lãi vay, phí thu xếp | Vỡ nợ của bên vay, tài sản thế chấp mất giá | Rủi ro tín dụng, lãi suất theo rủi ro, tài sản bảo đảm |
| ARC-06 | **KOL / Food Reviewer** | Phí truyền thông, hợp đồng quảng bá | Mất uy tín nếu quảng bá quán tệ | CAC, giá trị thương hiệu, bất đối xứng thông tin |
| ARC-07 | **Môi giới / Tư vấn (Broker / Consultant)** | Hoa hồng kết nối, phí tư vấn | Mất uy tín, hết việc khi thị trường đóng băng | Giá trị của thông tin, chi phí giao dịch, mạng quan hệ |

> Yêu cầu cho BA: ARC-01 là bắt buộc trong MVP. ARC-02, ARC-03, ARC-04 là Must-have ở mức tối thiểu (vì chúng trực tiếp tạo ra 3 loại tương tác: vốn, mặt bằng, cung ứng). ARC-05, ARC-06, ARC-07 có thể bắt đầu bằng NPC và mở cho người chơi ở milestone sau.

---

## 3. Năm kênh tác động giữa người chơi (Player Impact Channels)

Mọi tương tác phải đi qua đúng một trong năm kênh dưới đây và phải để lại dấu vết trong sổ kế toán của cả hai bên.

| Mã | Kênh | Cơ chế | Tác động định lượng lên đối phương |
| :--- | :--- | :--- | :--- |
| CH-01 | **Thị trường hàng hóa** | Giá bán, chất lượng, vị trí, thương hiệu | Phân bổ lại nhu cầu trong hàm chọn quán; giảm sản lượng, tăng CAC |
| CH-02 | **Thị trường yếu tố đầu vào** | Mặt bằng, nguyên liệu, nhân sự | Tăng định phí, tăng giá vốn, mất nhân sự chủ chốt |
| CH-03 | **Thị trường vốn** | Góp vốn, cho vay, M&A, cổ tức | Thay đổi cấu trúc vốn, WACC, quyền kiểm soát, áp lực trả nợ |
| CH-04 | **Thông tin & uy tín** | Đánh giá, review, truyền thông, tư vấn | Thay đổi hệ số thương hiệu, lưu lượng khách, CAC |
| CH-05 | **Hợp đồng & tuân thủ** | Hợp đồng cung ứng, độc quyền, tố cáo thanh tra, kiện vi phạm | Phí phạt, gián đoạn vận hành, chi phí tuân thủ |

### 3.1. Danh mục tình huống thật phải có (Real-World Interaction Catalog)

Hợp tác:
- Kêu gọi góp vốn: người chơi A thuyết trình mô hình, mở sổ sách đã kiểm toán, B góp vốn lấy cổ phần, chia cổ tức theo kỳ.
- Liên minh thu mua: nhiều quán gộp đơn để đạt bậc giá rẻ hơn và kéo dài DPO.
- Hợp đồng cung ứng dài hạn có điều khoản bao tiêu và phạt vi phạm.
- Nhượng quyền (franchise): người chơi A bán công thức, SOP, thương hiệu cho B, thu phí ban đầu và phí hàng tháng theo doanh thu.
- Cho vay ngang hàng có tài sản bảo đảm; đồng tài trợ một dự án mặt bằng lớn.
- Thuê lại một phần mặt bằng (sublease), chia sẻ bếp (shared kitchen), bán chéo sản phẩm.
- Thuê KOL quảng bá theo hợp đồng hiệu suất (trả theo số khách mới thực tế).

Cạnh tranh:
- Mở quán cùng ngành trong bán kính cạnh tranh, chia lại nhu cầu.
- Chiến tranh giá và bán phá giá dưới giá vốn; phòng vệ bằng loyalty và hạ định phí.
- Thâu tóm mặt bằng khi hợp đồng của đối thủ sắp hết hạn.
- Săn nhân sự chủ chốt bằng lương cao hơn.
- Giành suất ưu tiên hiển thị trên app giao hàng (ngân sách đấu giá vị trí).
- Mua gom nguồn cung khan hiếm để đẩy giá vốn của đối thủ.
- Tố cáo vi phạm vệ sinh; bên tố cáo sai bị phạt, bên tuân thủ tốt được lợi.
- Đấu giá tài sản thanh lý của quán phá sản.

### 3.2. Nguyên tắc: mọi đòn đều có cơ chế phòng vệ bằng quản trị

| Đòn tấn công | Phòng vệ chính đáng | Chỉ số quyết định ai thắng |
| :--- | :--- | :--- |
| Phá giá | Giữ khách ruột, hạ định phí, giữ tiền mặt | Cash Runway và %CM của hai bên |
| Săn nhân sự | Chia sẻ lợi nhuận, SOP chuẩn hóa, hợp đồng đào tạo | Mức độ phụ thuộc cá nhân ngôi sao |
| Thâu tóm mặt bằng | Hợp đồng dài hạn, quyền ưu tiên gia hạn, mua đứt | FCF tích lũy |
| Review bẩn | Chỉ số tuân thủ, hồ sơ chứng từ, chất lượng thực | Điểm vệ sinh và tỷ lệ khách quay lại |
| Chèn ép công nợ | Đa dạng hóa nhà cung cấp, nén CCC, hạn mức tín dụng | CCC và hạn mức dự phòng |

---

## 4. Hệ thống Hợp đồng là trung tâm của tương tác

Tất cả hợp tác giữa người chơi đều đi qua **Contract Engine** thay vì lời hứa bằng chat. Đây đồng thời là nội dung giáo dục quan trọng nhất của chế độ online: người chơi học đọc và viết điều khoản.

Thành phần bắt buộc của một hợp đồng:
- Các bên, đối tượng, thời hạn, giá/phí, kỳ thanh toán.
- Điều kiện kích hoạt và điều kiện chấm dứt.
- Điều khoản phạt vi phạm và cơ chế cưỡng chế (ký quỹ, tài sản bảo đảm, trừ tự động từ tài khoản).
- Quyền và nghĩa vụ thông tin (bên góp vốn được xem báo cáo nào, tần suất nào).
- Hồ sơ lịch sử: mọi hợp đồng và mức độ thực hiện được ghi vào **Credit & Trust Score** công khai của người chơi.

Loại hợp đồng tối thiểu cho MVP: thuê mặt bằng, cung ứng nguyên liệu, lao động, vay có bảo đảm, góp vốn cổ phần, nhượng quyền, quảng bá theo hiệu suất.

> Nguyên tắc chống lừa đảo: hệ thống **cưỡng chế thực hiện** thay vì tin vào thiện chí. Nếu một hợp đồng có thể bị bên mạnh hơn lạm dụng, điều khoản đó phải được hiển thị cảnh báo đỏ trước khi ký, kèm diễn giải hậu quả bằng số.

---

## 5. Yêu cầu công bằng và chống lạm dụng (phải giải quyết ở Vòng 1B)

| Mã | Vấn đề | Yêu cầu thiết kế |
| :--- | :--- | :--- |
| RISK-M01 | Người chơi online nhiều giờ áp đảo người chơi ít thời gian | Vận hành offline theo SOP; trần hiệu suất theo giờ chơi; phần thưởng dựa trên chất lượng quyết định, không dựa trên số lần bấm |
| RISK-M02 | Lệch múi giờ: khung giờ vàng của khu phố trùng giờ ngủ của một số người | Lịch nhu cầu theo giờ game, không theo giờ thực; nhiều shard theo múi giờ |
| RISK-M03 | Tài khoản phụ (multi-account) để tự góp vốn, tự thổi giá, tự review | Phát hiện cụm tài khoản, giới hạn giao dịch với tài khoản mới, cần uy tín tối thiểu để ký hợp đồng lớn |
| RISK-M04 | Thông đồng độc quyền nhóm (collusion) để làm giá cả khu phố | Cho phép nhưng có hệ quả thật: cơ quan quản lý trong game điều tra, phạt, và nhu cầu dịch chuyển sang khu khác |
| RISK-M05 | Người chơi mới vào thị trường đã bị người cũ chiếm hết mặt bằng tốt | Vòng đời mặt bằng: hợp đồng hết hạn, quán kém bị đào thải, khu phố mới mở định kỳ; trợ lực cho người mới ở mức vốn, không ở mức luật |
| RISK-M06 | Lạm phát/giảm phát do tiền trong server tăng vô hạn | Thiết kế faucet và sink rõ ràng: thuế, phí, khấu hao, hao hụt, đấu giá, chi phí tuân thủ |
| RISK-M07 | Griefing thuần phá hoại không mang tính kinh tế | Mọi đòn tấn công phải có chi phí thật cho bên tấn công và đều hiện trong P&L của họ |
| RISK-M08 | Người chơi bỏ game giữa hợp đồng dài hạn | NPC tiếp quản vị thế theo đúng điều khoản; cơ chế chuyển nhượng và thanh lý tự động |
| RISK-M09 | Mua bán tài sản game bằng tiền thật (RMT) | Chính sách cấm, giới hạn chuyển tiền một chiều, log giao dịch bất thường |
| RISK-M10 | Người chơi mạnh tổng kiểm soát chuỗi cung ứng của cả shard | Chống tích tụ: thuế lũy tiến theo quy mô, chi phí quản trị tăng theo số điểm bán, giới hạn thị phần trước khi bị điều tra |

---

## 6. Nhiệm vụ bổ sung cho từng vai trò ở Vòng 1B

| Vai trò | Phải bổ sung vào tài liệu của mình |
| :--- | :--- |
| **Chuyên gia Kinh tế** | Mô hình nhu cầu nhiều người bán (phân bổ TAM theo hàm chọn quán khi có N đối thủ là người chơi); mô hình thị trường mặt bằng, lao động, nguyên liệu với giá hình thành từ cung cầu người chơi; mô hình thị trường vốn và định giá khi giao dịch giữa người chơi; thiết kế faucet/sink chống lạm phát; điều kiện cân bằng khi số người chơi thay đổi từ 5 đến 60; chỉ số sức khỏe nền kinh tế server mà vận hành viên phải theo dõi |
| **Giảng viên** | Mục tiêu học tập bổ sung cho các vị thế ARC-02 đến ARC-07; dạy đọc và đàm phán hợp đồng; dạy due diligence khi được kêu gọi góp vốn; dạy nhận diện thương vụ xấu; đạo đức kinh doanh và hệ quả của thông đồng; thiết kế Post-Mortem cho thất bại có nguyên nhân từ người chơi khác (phải chỉ rõ bạn mất khách vì đối thủ làm gì, theo số liệu) |
| **Senior BA** | Cập nhật scope MVP sang shared world; backlog cho Contract Engine, hồ sơ uy tín/tín dụng, sàn gọi vốn, sàn mặt bằng, thị trường lao động, chợ nguyên liệu, đấu giá thanh lý; luồng đàm phán và ký hợp đồng; quy tắc nghiệp vụ cưỡng chế hợp đồng; luồng xử lý người chơi offline và bỏ game; yêu cầu UX cho việc xem và so sánh báo cáo của đối tác |
| **Tech Lead** | Kiến trúc server-authoritative, đồng bộ thời gian toàn shard, mô hình tick trên server với client dự đoán giới hạn; nơi lưu ledger của nhiều người chơi; chống gian lận và xác thực mọi giao dịch ở server; mô hình dữ liệu hợp đồng và cưỡng chế tự động; xử lý người chơi offline (mô phỏng nền); quy mô 60 người chơi đồng thời với hàng nghìn NPC; chiến lược shard, migration, chống cheat, rate limit, và test đồng thời |

---

## 7. Tác động lên mốc phát hành

| Mốc | Nội dung đã điều chỉnh |
| :--- | :--- |
| M0–M1 | Simulation Core deterministic chạy headless **trên server**, ledger, thời gian, nhu cầu một người bán |
| M2 | Vận hành một quán đầy đủ, báo cáo 4 cấp, Post-Mortem; vẫn chỉ 1 người chơi nhưng đã chạy qua hạ tầng server |
| M3 | **Nhu cầu nhiều người bán + Contract Engine**: 2–8 người chơi trong cùng khu phố, hợp đồng thuê và cung ứng |
| M4 | Thị trường vốn giữa người chơi (góp vốn, cho vay), hồ sơ uy tín, playtest shard 24 người |
| M5 | Thị trường mặt bằng và lao động mở, đấu giá thanh lý, các vị thế ARC-03/04 cho người chơi |
| M6 | Cân bằng kinh tế server, chống lạm dụng, NPC Fill hoàn chỉnh, playtest 60 người |
