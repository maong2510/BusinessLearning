# BRIEF THAY ĐỔI PHẠM VI #02 — ĐA TIỀN TỆ & RỦI RO TỶ GIÁ

| | |
| :--- | :--- |
| **Tài liệu** | Scope Change Brief #02 — Multi-Currency & FX Risk |
| **Phiên bản** | v1.0 |
| **Ngày** | 2026-11-18 |
| **Nguồn yêu cầu** | Chủ dự án |
| **Mức độ ảnh hưởng** | **Rất cao** — thay đổi cách biểu diễn tiền trong code, hệ thống kế toán, cân bằng kinh tế theo quốc gia, và bổ sung một trụ cột giáo dục mới |
| **Trạng thái** | Đã chốt, bắt buộc tích hợp vào Phase 1 Vòng 1C |
| **Tài liệu liên quan** | `00a_brief_the_gioi_online.md` (Scope Change #01) |

---

## 1. Phát biểu yêu cầu gốc

> Đơn vị tiền tệ để thống nhất là **USD**. Nhưng trong game có thể trả nhiều loại tiền, phát triển trước cho **6 loại: VND, USD, CNY, JPY, KRW, EUR**. Người chơi có thể chọn đơn vị tiền tệ phù hợp với quốc gia họ kinh doanh, và khách ở đó sẽ chủ yếu trả bằng tiền đó. Có trường hợp phải **nhập hàng từ nước ngoài thì phải quy đổi tiền để nhập khẩu**.

### 1.1. Diễn giải thiết kế

Yêu cầu này tạo ra **ba lớp tiền tệ** khác nhau — đây là khái niệm then chốt, nếu nhầm lẫn ba lớp này thì toàn bộ báo cáo tài chính trong game sẽ sai:

| Lớp | Tên | Định nghĩa | Ví dụ |
| :--- | :--- | :--- | :--- |
| L1 | **Tiền tệ giao dịch** (Transaction Currency) | Loại tiền của chính giao dịch đó, đúng như nó xảy ra | Khách Hà Nội trả 50.000 VND; nhà cung cấp Nhật xuất hóa đơn 180.000 JPY |
| L2 | **Tiền tệ chức năng** (Functional Currency) | Loại tiền chính của doanh nghiệp, do quốc gia kinh doanh quyết định; sổ sách vận hành ghi bằng tiền này | Quán ở Việt Nam ghi sổ bằng VND |
| L3 | **Tiền tệ trình bày** (Reporting / Presentation Currency) | **USD** — dùng để so sánh, xếp hạng, hợp nhất tập đoàn đa quốc gia và định giá toàn cầu | Bảng xếp hạng, giá trị doanh nghiệp (EV), tài sản ròng của người chơi |

**Nguyên tắc vàng:** mọi giao dịch được ghi nhận ở L1 kèm tỷ giá tại thời điểm phát sinh, quy đổi sang L2 để lên báo cáo của doanh nghiệp, và quy đổi tiếp sang L3 (USD) chỉ ở tầng trình bày. **Không bao giờ ghi sổ trực tiếp bằng USD cho một quán ở Việt Nam** — làm vậy sẽ xóa mất rủi ro tỷ giá, tức là xóa mất chính bài học cần dạy.

### 1.2. Quyết định đã chốt

| Mã | Quyết định | Lý do |
| :--- | :--- | :--- |
| **DEC-020** | Tiền tệ trình bày chuẩn toàn hệ thống: **USD**. Mọi bảng xếp hạng, so sánh giữa người chơi, định giá doanh nghiệp đều quy về USD | Cần một thước đo duy nhất để so sánh người chơi ở 6 quốc gia |
| **DEC-021** | Hỗ trợ 6 tiền tệ ngay từ đầu: **VND, USD, CNY, JPY, KRW, EUR** | Theo yêu cầu chủ dự án |
| **DEC-022** | **Huỷ DEC về biểu diễn tiền trước đây** (`long` đơn vị đồng). Thay bằng kiểu `Money { long minorUnits; CurrencyCode currency; }` với số chữ số thập phân riêng theo từng tiền tệ | VND/JPY/KRW không có phần thập phân, USD/EUR/CNY có 2 — một kiểu `long` duy nhất sẽ sai |
| **DEC-023** | Người chơi chọn **quốc gia kinh doanh** khi thành lập doanh nghiệp; quốc gia quyết định tiền tệ chức năng, mức giá, lương, thuế, hành vi khách hàng | Theo yêu cầu chủ dự án |
| **DEC-024** | Thế giới chia sẻ gồm nhiều **thị trường quốc gia**; MVP mở **2 thị trường** (Việt Nam + 1 thị trường phát triển, đề xuất Nhật Bản), kiến trúc và dữ liệu sẵn cho cả 6 | Mở 6 thị trường cùng lúc thì không đủ nguồn lực hiệu chỉnh cân bằng; 2 thị trường đã đủ sinh ra toàn bộ nghiệp vụ tỷ giá và nhập khẩu |
| **DEC-025** | **Rủi ro tỷ giá là cơ chế gameplay thật**, không phải con số trang trí: tỷ giá biến động theo thời gian game, sinh từ RNG có seed, và tạo ra lãi/lỗ tỷ giá trong P&L | Nếu tỷ giá cố định thì nhập khẩu chỉ là phép nhân vô nghĩa |
| **DEC-026** | Người chơi có thể **chọn tiền tệ hiển thị** trên HUD (tiền tệ chức năng hoặc USD) nhưng hệ thống luôn ghi sổ bằng tiền tệ chức năng | Dễ dùng mà không làm sai kế toán |
| **DEC-027** | Hợp đồng giữa hai người chơi khác quốc gia phải có điều khoản **đồng tiền thanh toán** — bên nào chịu rủi ro tỷ giá là nội dung đàm phán | Đây là tình huống thật và là bài học quan trọng |

---

## 2. Bảng 6 tiền tệ

| ISO | Tên | Số chữ số thập phân | Đơn vị nhỏ nhất (minor unit) | Định dạng hiển thị | Ví dụ giá 1 ly cà phê bán lẻ |
| :--- | :--- | :-: | :--- | :--- | :--- |
| `VND` | Đồng Việt Nam | 0 | 1 đồng | `50.000 ₫` | 50.000 ₫ |
| `USD` | Đô la Mỹ | 2 | 1 cent | `$4.50` | $4.50 |
| `CNY` | Nhân dân tệ | 2 | 1 phân | `¥25.00` | ¥25.00 |
| `JPY` | Yên Nhật | 0 | 1 yên | `¥520` | ¥520 |
| `KRW` | Won Hàn Quốc | 0 | 1 won | `₩5,000` | ₩5,000 |
| `EUR` | Euro | 2 | 1 cent | `€3.50` | €3.50 |

> **Bẫy kỹ thuật phải chặn ngay:** `JPY` và `CNY` cùng ký hiệu `¥` nhưng khác giá trị hơn 20 lần. Hiển thị bắt buộc kèm mã ISO khi trong cùng một màn hình có nhiều tiền tệ (ví dụ `JP¥520` / `CN¥25.00`).

### 2.1. Tỷ giá cơ sở ban đầu (baseline, cần Chuyên gia Kinh tế hiệu chỉnh)

Lưu dưới dạng tỷ giá so với USD, mọi cặp khác suy ra qua USD (cross rate) để tránh bất nhất.

| Cặp | Tỷ giá cơ sở `[GIA DINH]` | Biến động năm dự kiến `[GIA DINH]` |
| :--- | :--- | :--- |
| USD/VND | 25.400 | thấp, có xu hướng mất giá nhẹ đều (1–4%/năm) |
| USD/CNY | 7,10 | thấp, biên độ hẹp |
| USD/JPY | 150 | **cao**, biên độ rộng |
| USD/KRW | 1.350 | trung bình–cao |
| EUR/USD | 1,08 | trung bình |

> Chuyên gia Kinh tế chốt mô hình sinh tỷ giá (ví dụ random walk có xu hướng + cú sốc theo biến cố), biên độ và tần suất cú sốc. Yêu cầu bắt buộc: deterministic theo seed, và biến động đủ lớn để người chơi cảm nhận được nhưng không đủ lớn để phá sản một quán chỉ bán nội địa.

---

## 3. Kế toán đa tiền tệ (chuẩn tham chiếu: IAS 21 / ASC 830, đơn giản hóa cho game)

### 3.1. Ba loại chênh lệch tỷ giá phải tách bạch

| Loại | Phát sinh khi | Vào đâu | Ví dụ trong game |
| :--- | :--- | :--- | :--- |
| **Lãi/lỗ tỷ giá đã thực hiện** (Realized FX G/L) | Thanh toán thật một khoản mục bằng ngoại tệ, tỷ giá đã khác lúc ghi nhận | P&L, dòng riêng dưới EBIT | Đặt hàng Nhật khi USD/JPY = 150, trả tiền khi = 158 |
| **Lãi/lỗ tỷ giá chưa thực hiện** (Unrealized FX G/L) | Đánh giá lại cuối kỳ các khoản mục tiền tệ còn dư (tiền ngoại tệ, phải trả/phải thu ngoại tệ, nợ vay ngoại tệ) | P&L, nhưng **không** ảnh hưởng dòng tiền | Còn nợ nhà cung cấp Nhật 2 triệu JPY vào cuối tháng |
| **Chênh lệch quy đổi báo cáo** (Translation Adjustment / CTA) | Quy đổi báo cáo của công ty con sang USD để hợp nhất | Vốn chủ sở hữu (OCI), **không** vào P&L | Tập đoàn có quán ở Việt Nam và Nhật, hợp nhất lên USD |

> Đây chính là nơi game dạy được một bài học hiếm có: **lợi nhuận kế toán có thể bốc hơi vì tỷ giá dù hoạt động kinh doanh không đổi**, và **lỗ tỷ giá chưa thực hiện không làm mất tiền mặt ngay nhưng làm hỏng chỉ số và hạn mức vay**.

### 3.2. Quy tắc quy đổi

| Khoản mục | Tỷ giá áp dụng |
| :--- | :--- |
| Doanh thu, chi phí, giao dịch phát sinh | Tỷ giá ngày giao dịch (spot tại thời điểm tick) |
| Khoản mục tiền tệ (tiền, phải thu, phải trả, nợ vay) | Tỷ giá cuối kỳ (closing rate), sinh ra chênh lệch đánh giá lại |
| Khoản mục phi tiền tệ (tài sản cố định, tồn kho, trả trước) | Tỷ giá ngày phát sinh (historical rate), **không** đánh giá lại |
| Vốn chủ sở hữu | Tỷ giá ngày góp vốn |
| Báo cáo hợp nhất sang USD | Tài sản/nợ theo closing rate, P&L theo tỷ giá bình quân kỳ, chênh lệch vào CTA |

### 3.3. Bút toán mẫu — nhập khẩu nguyên liệu từ Nhật cho quán Việt Nam

Giả định: đặt 2.000.000 JPY, tỷ giá ngày nhận hàng JPY/VND = 169,33 (từ USD/VND 25.400 và USD/JPY 150), thanh toán sau 30 ngày khi JPY/VND = 176,39 (USD/JPY = 144).

| Thời điểm | Bút toán | Nợ | Có |
| :--- | :--- | :--- | :--- |
| Nhận hàng | Tồn kho nguyên liệu (theo tỷ giá ngày nhận) | 338.660.000 VND | |
| | Phải trả nhà cung cấp (ngoại tệ: 2.000.000 JPY) | | 338.660.000 VND |
| Cuối tháng | Lỗ tỷ giá chưa thực hiện (đánh giá lại khoản phải trả) | 14.120.000 VND | |
| | Phải trả nhà cung cấp | | 14.120.000 VND |
| Ngày trả | Phải trả nhà cung cấp | 352.780.000 VND | |
| | Tiền (chi thực tế) | | 352.780.000 VND |

Kết quả bài học: giá vốn tồn kho vẫn là 338,66 triệu, nhưng **tiền mặt chi ra là 352,78 triệu** — thêm 14,12 triệu lỗ tỷ giá không nằm trong giá vốn, không nằm trong định phí, và không ai thấy nó trong bảng tính Excel ban đầu.

---

## 4. Nhập khẩu: chi phí trọn gói về kho (Landed Cost)

Nhập khẩu không chỉ là quy đổi tiền. Công thức bắt buộc đưa vào game:

$$\text{Landed Cost} = (P_{FOB} \times FX) + \text{Vận chuyển} + \text{Bảo hiểm} + \text{Thuế nhập khẩu} + \text{Phí hải quan} + \text{Phí ngân hàng} + \text{Hao hụt vận chuyển}$$

VAT nhập khẩu được hoàn/khấu trừ nên **không** nằm trong giá vốn, nhưng **vẫn chiếm dụng tiền mặt** khi thông quan — một bẫy dòng tiền kinh điển cần đưa vào game.

| Yếu tố | Tác động gameplay |
| :--- | :--- |
| **Thời gian vận chuyển dài** (ví dụ 21–45 ngày đường biển vs 3–5 ngày đường không, chi phí gấp 4–6 lần) | Đẩy $DIO$ tăng mạnh, kéo $CCC$ dương, hút tiền mặt |
| **Số lượng đặt tối thiểu (MOQ) lớn** | Giam vốn vào tồn kho, tăng rủi ro hết hạn |
| **Rủi ro tỷ giá giữa lúc đặt và lúc trả** | Lãi/lỗ tỷ giá thật trong P&L |
| **Thuế nhập khẩu theo nhóm hàng** | Giá vốn nội địa có thể thắng dù giá FOB cao hơn |
| **Rủi ro chậm thông quan / kiểm hóa** | Hết nguyên liệu giữa kỳ, mất doanh thu |
| **Lựa chọn thay thế: mua nội địa đắt hơn nhưng giao 2 ngày** | Bài học đánh đổi giữa giá vốn và vốn lưu động — trọng tâm giáo dục |

### 4.1. Công cụ phòng hộ rủi ro tỷ giá cho người chơi

| Công cụ | Cơ chế | Chi phí | Bài học |
| :--- | :--- | :--- | :--- |
| Không làm gì (để mở) | Chịu biến động hoàn toàn | 0 | Rủi ro có cái giá của nó |
| **Hợp đồng kỳ hạn (Forward)** | Chốt tỷ giá cho một ngày thanh toán tương lai | Phí/điểm kỳ hạn theo chênh lệch lãi suất | Phòng hộ không miễn phí; chốt tỷ giá cũng có thể chốt luôn phần bất lợi |
| **Thanh toán trước bằng ngoại tệ** | Mua ngoại tệ sẵn, giữ trong ví ngoại tệ | Mất chi phí cơ hội của tiền, vẫn lỗ nếu ngoại tệ giảm giá | Đánh đổi giữa rủi ro tỷ giá và chi phí vốn |
| **Phòng hộ tự nhiên (Natural Hedge)** | Có doanh thu cùng loại tiền với chi phí (ví dụ nhận khách nước ngoài, xuất khẩu B2B) | 0 | Phòng hộ tốt nhất là cấu trúc kinh doanh, không phải sản phẩm tài chính |
| **Vay bằng đồng tiền có doanh thu** | Khớp tiền tệ của nợ với tiền tệ của dòng tiền vào | Lãi suất khác nhau giữa các nước | Hiểu vì sao lãi suất rẻ bằng ngoại tệ là cái bẫy |
| **Chuyển rủi ro vào hợp đồng** | Đàm phán hợp đồng ghi giá bằng tiền tệ của mình, hoặc có điều khoản điều chỉnh khi tỷ giá vượt ngưỡng | Đối tác sẽ đòi bù giá | Rủi ro không mất đi, chỉ chuyển sang người khác và có giá |

---

## 5. Tham số theo quốc gia (baseline, Chuyên gia Kinh tế hiệu chỉnh)

Mỗi thị trường quốc gia là một bộ tham số hoàn chỉnh. Không được quy đổi tham số của Việt Nam sang nước khác bằng tỷ giá — phải theo mức giá thực tế của nước đó (sức mua khác nhau).

| Tham số `[GIA DINH]` | Việt Nam | Nhật Bản | Hàn Quốc | Trung Quốc | Hoa Kỳ | Khu vực Euro |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| Giá 1 ly cà phê phổ thông | 50.000 ₫ | JP¥520 | ₩5.000 | CN¥25 | $4,50 | €3,50 |
| Quy ra USD | ≈ $1,97 | ≈ $3,47 | ≈ $3,70 | ≈ $3,52 | $4,50 | ≈ $3,78 |
| Lương nhân viên bán thời gian / giờ | 30.000 ₫ | JP¥1.150 | ₩10.000 | CN¥25 | $15,00 | €12,50 |
| Thuê mặt bằng nhỏ / tháng | 40.000.000 ₫ | JP¥400.000 | ₩3.500.000 | CN¥25.000 | $5.500 | €3.800 |
| Tỷ lệ chi phí nhân công / doanh thu điển hình | 18–25% | 28–35% | 28–34% | 20–26% | 30–35% | 30–36% |
| Thuế GTGT / tiêu dùng | 8–10% | 10% | 10% | 6–13% | 0–10% theo bang | 19–21% |
| Thuế thu nhập doanh nghiệp | 20% | ≈ 30% | 19–24% | 25% | 21% + bang | 25–30% |
| Lãi suất vay doanh nghiệp nhỏ | 9–12%/năm | 1–3%/năm | 5–7%/năm | 4–6%/năm | 8–11%/năm | 5–8%/năm |
| Hoa hồng app giao hàng | 20–27% | 30–37% | 15–25% | 18–25% | 25–30% | 28–33% |
| Tỷ lệ thanh toán tiền mặt | cao | trung bình | rất thấp | rất thấp | thấp | trung bình |

**Hệ quả gameplay quan trọng:** Nhật Bản có lãi suất vay cực thấp nhưng chi phí nhân công và hoa hồng app rất cao; Việt Nam ngược lại. Người chơi học được rằng **không có quốc gia dễ**, chỉ có cấu trúc chi phí khác nhau — và chiến lược thắng ở nước này sẽ phá sản ở nước khác.

### 5.1. Khách du lịch trả bằng ngoại tệ

Một tỷ lệ nhỏ khách (theo khu phố, ví dụ 3–15% ở khu trung tâm/du lịch) trả bằng ngoại tệ hoặc thẻ quốc tế:
- Trả tiền mặt ngoại tệ: người chơi phải quyết định tỷ giá niêm yết tại quán (niêm yết xấu thì mất khách, niêm yết tốt thì mất lãi), chịu phí đổi tiền tại ngân hàng.
- Thẻ quốc tế: phí thanh toán cao hơn (ví dụ 2,5–3,5% so với 1–1,5% nội địa) và tiền về chậm hơn, làm tăng $DSO$.

---

## 6. Tác động lên tương tác giữa người chơi (kết hợp với Brief #01)

| Tình huống | Vấn đề tiền tệ phát sinh | Nội dung đàm phán |
| :--- | :--- | :--- |
| Người chơi Nhật cung ứng nguyên liệu cho người chơi Việt | Hóa đơn bằng JPY, VND hay USD? | Đồng tiền thanh toán, ai chịu rủi ro tỷ giá, điều khoản điều chỉnh giá khi tỷ giá vượt ±5% |
| Nhà đầu tư Mỹ góp vốn vào quán ở Hàn Quốc | Góp bằng USD, ghi sổ bằng KRW; định giá bằng USD | Tỷ giá quy đổi lúc góp vốn, cổ tức trả bằng tiền gì, ai chịu CTA |
| Cho vay xuyên biên giới | Lãi suất JPY 2%/năm hấp dẫn hơn VND 11%/năm | Bài học: vay rẻ bằng ngoại tệ, nếu JPY tăng giá 15% thì khoản vay "rẻ" đắt hơn vay nội địa |
| Nhượng quyền sang nước khác | Phí nhượng quyền theo % doanh thu bằng tiền địa phương | Quy đổi, kỳ thanh toán, trần/sàn tỷ giá |
| Bảng xếp hạng toàn server | Người chơi ở nước có tiền mất giá bị thiệt khi quy ra USD | Hệ thống phải công bố cả chỉ số chuẩn hóa (%CM, ROIC, tăng trưởng theo tiền tệ chức năng) bên cạnh giá trị USD |

---

## 7. Rủi ro lạm dụng mới (bổ sung vào RISK-M)

| Mã | Rủi ro | Yêu cầu thiết kế |
| :--- | :--- | :--- |
| RISK-M11 | **Đầu cơ tỷ giá thay vì kinh doanh**: người chơi bỏ bán cà phê để chơi forex | Giới hạn: chỉ được mua ngoại tệ/forward gắn với nghĩa vụ thương mại thật (hợp đồng nhập khẩu, nợ ngoại tệ); đặt trần vị thế theo doanh thu |
| RISK-M12 | **Chọn quốc gia dễ để farm**: tất cả dồn vào nước có tham số có lợi nhất | Cân bằng để mỗi nước có lợi thế và điểm yếu riêng; bão hòa thị trường theo từng nước; thuế và chi phí tuân thủ khác nhau |
| RISK-M13 | **Chuyển giá (transfer pricing)** giữa các công ty của cùng một người chơi ở 2 nước để lách thuế | Giá giao dịch nội bộ phải trong biên độ giá thị trường; vượt biên độ thì bị cơ quan thuế trong game điều tra và truy thu |
| RISK-M14 | **Arbitrage tỷ giá chéo**: khai thác bất nhất giữa các cặp tiền | Mọi tỷ giá chéo phải suy ra từ tỷ giá so với USD, cộng spread; không lưu tỷ giá chéo độc lập |
| RISK-M15 | **Lợi dụng làm tròn** để tạo tiền (rounding exploit) | Quy tắc làm tròn một chiều, nhất quán; kiểm tra bất biến tổng tiền sau mọi lần quy đổi |

---

## 8. Nhiệm vụ bổ sung cho từng vai trò ở Vòng 1C

| Vai trò | Phải bổ sung |
| :--- | :--- |
| **Chuyên gia Kinh tế** | Mô hình sinh tỷ giá (dạng hàm, xu hướng, biên độ, cú sốc, seed); bảng tham số đầy đủ cho 6 quốc gia (giá, lương, thuê, thuế, lãi suất, hoa hồng app, hành vi thanh toán); công thức Landed Cost và định giá hợp đồng kỳ hạn; cách tính 3 loại chênh lệch tỷ giá; cân bằng để không nước nào vượt trội; chuẩn hóa chỉ số để xếp hạng công bằng giữa các nước; chặn 5 exploit RISK-M11..M15 |
| **Giảng viên** | LO mới về rủi ro tỷ giá (phân biệt rủi ro giao dịch / quy đổi / kinh tế), phòng hộ tự nhiên, vay ngoại tệ, landed cost, vì sao lợi nhuận kế toán biến động vì tỷ giá; 3 lớp giải thích + microcopy cho các khái niệm mới; Post-Mortem mẫu cho một thương vụ nhập khẩu lỗ vì tỷ giá; thứ tự mở khóa (không dạy forward ở tháng 1); cảnh báo quá tải nhận thức khi thêm tiền tệ |
| **Senior BA** | Story + AC cho: chọn quốc gia và tiền tệ khi thành lập, ví đa tiền tệ, màn đổi tiền, hợp đồng nhập khẩu (MOQ, lead time, Incoterms đơn giản hóa), thông quan và thuế, hợp đồng kỳ hạn, hiển thị song song tiền tệ chức năng và USD, báo cáo hợp nhất đa quốc gia, điều khoản đồng tiền thanh toán trong hợp đồng giữa người chơi, xếp hạng theo USD; quy tắc nghiệp vụ về làm tròn, tỷ giá áp dụng, và giới hạn vị thế ngoại tệ; Data Dictionary bổ sung (Currency, FxRate, FxPosition, ForwardContract, ImportOrder, CustomsDeclaration, Country, TaxRegime) |
| **Tech Lead** | Kiểu `Money` có mã tiền tệ và số thập phân riêng; cấm cộng khác tiền tệ ở mức kiểu dữ liệu; biểu diễn tỷ giá (số thập phân có scale cố định, không float) và quy tắc làm tròn nửa lên/bankers; lưu trữ tỷ giá dạng time-series deterministic theo seed; ledger lưu cả số tiền gốc L1, tỷ giá, số quy đổi L2; projection sang USD ở tầng read-model; i18n và định dạng tiền theo locale; test bất biến cho quy đổi và làm tròn; migration khi thêm tiền tệ thứ 7 |

---

## 9. Tác động lên mốc phát hành

| Mốc | Điều chỉnh |
| :--- | :--- |
| M0–M1 | Kiểu `Money` đa tiền tệ, bảng tỷ giá deterministic, ledger lưu 3 lớp tiền tệ **ngay từ đầu** (gắn sau sẽ phải migrate toàn bộ sổ sách) |
| M2 | Một quán, một quốc gia, một tiền tệ; báo cáo có dòng trình bày song song tiền tệ chức năng và USD |
| M3 | Thị trường thứ hai (Nhật Bản) + nhập khẩu cơ bản + lãi/lỗ tỷ giá đã thực hiện |
| M4 | Đánh giá lại cuối kỳ, lỗ tỷ giá chưa thực hiện, hợp đồng kỳ hạn, hợp đồng xuyên biên giới giữa người chơi |
| M5 | Khách du lịch trả ngoại tệ, thanh toán thẻ quốc tế, báo cáo hợp nhất đa quốc gia + CTA |
| M6 | Mở thêm 4 thị trường còn lại theo mức độ hiệu chỉnh xong; cân bằng xếp hạng toàn cầu |
