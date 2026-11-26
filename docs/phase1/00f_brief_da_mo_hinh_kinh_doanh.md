# BRIEF THAY ĐỔI PHẠM VI #06 — ĐA MÔ HÌNH KINH DOANH (NGOÀI F&B)

| | |
| :--- | :--- |
| **Tài liệu** | Scope Change Brief #06 — Multi-Business-Model Platform |
| **Phiên bản** | v1.0 |
| **Ngày** | 2026-11-19 |
| **Nguồn yêu cầu** | Chủ dự án |
| **Mức độ ảnh hưởng** | **Cực cao** — đây không phải thêm nội dung mà là **tổng quát hóa toàn bộ lõi mô phỏng** từ "game về quán cà phê" thành "nền tảng mô phỏng khởi nghiệp đa ngành", F&B chỉ còn là 1 trong N mô-đun ngành |
| **Trạng thái** | Đã chốt, bắt buộc tích hợp vào Phase 1 Vòng 1F |

---

## 1. Phát biểu yêu cầu gốc

> Các mô hình [kinh doanh] có thể đa dạng do người chơi chọn, không chỉ dừng ở F&B.

Khi được hỏi cụ thể, chủ dự án chọn 4 nhóm ngành phát triển đầu tiên (ngoài F&B đã có):
- **Bán lẻ / Cửa hàng tiện lợi**
- **Dịch vụ cá nhân** (salon/spa/gym)
- **Startup công nghệ / SaaS**
- **Bán lẻ thương mại điện tử**

→ Tổng **5 mô hình kinh doanh (Business Model)** ở danh sách đích hiện tại: F&B, Retail, Personal Services, Tech/SaaS, E-commerce.

## 2. Vì sao đây là thay đổi cấu trúc, không phải thêm tính năng

Toàn bộ Phase 1 tới giờ (Economic Model Spec, Learning Design, Backlog, Technical Architecture) được thiết kế với **giả định ngầm F&B**: có nguyên liệu (`Ingredient`), có công thức (`Recipe`), có tồn kho hao hụt, có giá vốn hàng bán (COGS), có lãi góp (CM) là khái niệm trung tâm, có khách ngồi quán/mang đi/App.

4 mô hình mới **phá vỡ giả định đó theo những cách khác nhau**:

| Mô hình | Có COGS/tồn kho? | Đơn vị "sản lượng" | Chỉ số trung tâm thay CM | Khác biệt lớn nhất với F&B |
| :--- | :--- | :--- | :--- | :--- |
| **Retail/Tiện lợi** | Có, nhưng **không có công thức/chế biến** — bán thẳng SKU mua sẵn | Số lượng SKU bán ra | CM vẫn đúng, nhưng %CM thấp hơn, DIO là chỉ số sống còn | Danh mục SKU rất lớn (hàng trăm-ngàn mã), không phải vài chục món |
| **Dịch vụ cá nhân** | **Không có COGS hàng hóa thật** (chỉ có vật tư tiêu hao nhỏ) | Giờ/suất dịch vụ đã đặt | **Công suất sử dụng (Utilization Rate)** = giờ bán được / giờ khả dụng | Doanh thu bị chặn trên bởi **số ghế × số giờ mở**, không thể "bán thêm" như hàng hóa; lịch hẹn (booking) là lõi vận hành |
| **Startup Tech/SaaS** | **Không có COGS truyền thống** (chi phí hạ tầng/cloud là biến phí nhỏ) | Số người dùng trả phí (subscribers) | **MRR/ARR, Burn Rate, Runway, LTV:CAC** — CM gần như không xuất hiện | Lỗ có chủ đích nhiều năm là chiến lược hợp lệ (không phải thất bại); gọi vốn nhiều vòng (Seed/Series A/B) là trục chính, không phải vay ngân hàng |
| **E-commerce** | Có COGS, **không có mặt bằng bán lẻ vật lý lớn** | Đơn hàng online | CM vẫn đúng nhưng cộng thêm **phí vận chuyển/hoàn trả** vào biến phí; **tỷ lệ chuyển đổi (Conversion Rate)** từ traffic → đơn hàng là chỉ số marketing trung tâm | Nhu cầu không bị giới hạn địa lý theo quận/huyện như Brief #05 — khách có thể ở bất kỳ `Region` nào trong cùng quốc gia |

**Hệ quả quan trọng nhất:** `BEP` (điểm hòa vốn), vốn là công thức trung tâm của toàn bộ Economic Model Spec hiện tại (`BEP = Định phí / CM`), **không áp dụng được nguyên dạng** cho Dịch vụ cá nhân (đơn vị là giờ, không phải sản phẩm) và **gần như vô nghĩa** cho SaaS giai đoạn đầu (định phí thấp, biến phí thấp, lỗ có chủ đích). Đây không phải lỗi cần sửa — đây CHÍNH LÀ bài học khác nhau mà mỗi ngành phải dạy.

## 3. Quyết định đã chốt

| Mã | Quyết định | Lý do |
| :--- | :--- | :--- |
| **DEC-070** | Tạo thực thể `BusinessModel` làm **lựa chọn đầu tiên** trong Pre-Launch Setup (trước cả Bước 1 khảo sát mặt bằng của kịch bản gốc) — người chơi chọn 1 trong 5 ngành khi thành lập công ty, ảnh hưởng toàn bộ UI/công thức/màn hình sau đó | Đây là ngã ba quyết định lớn nhất của toàn bộ trải nghiệm, phải hỏi đầu tiên |
| **DEC-071** | **Tổng quát hóa lõi dữ liệu**: `MenuItem`/`Recipe`/`Ingredient` (F&B-specific) trở thành **chuyên biệt hóa (specialization)** của 3 thực thể tổng quát mới: `Offering` (sản phẩm/dịch vụ bán ra), `CostComponent` (thành phần chi phí biến đổi, có thể là nguyên liệu HOẶC giờ công HOẶC phí cloud), `CapacityUnit` (đơn vị công suất: bàn ăn HOẶC ghế dịch vụ HOẶC seat phần mềm không giới hạn) | Không tổng quát hóa ngay sẽ phải viết lại toàn bộ Simulation Core khi thêm ngành thứ 2 |
| **DEC-072** | Mỗi `BusinessModel` có **bộ công thức kinh tế riêng (Economic Profile)**, không dùng chung `CM/BEP` ép buộc — F&B/Retail/E-commerce dùng nhóm công thức "Margin-based", Dịch vụ dùng nhóm "Capacity-based", SaaS dùng nhóm "Burn-based" | Ép SaaS vào khuôn CM/BEP sẽ dạy sai hoàn toàn bản chất khởi nghiệp công nghệ |
| **DEC-073** | **F&B vẫn là mô hình Must-have duy nhất đầy đủ chiều sâu ở giai đoạn MVP hiện tại** (M0-M6 như đã thiết kế). 4 mô hình mới vào danh sách đích theo thứ tự xây dựng ở Mục 5, **kiến trúc tổng quát hóa phải có từ M0** nhưng nội dung/tham số từng ngành được thiết kế dần, không làm cùng lúc | Thiết kế đủ sâu cho 5 ngành cùng lúc với cùng mức độ chi tiết như F&B là không khả thi trong 1 vòng; làm nông cả 5 sẽ phá sản chất lượng giáo dục |
| **DEC-074** | Thứ tự xây dựng 4 mô hình mới: **Retail/Tiện lợi** trước (tái dùng ~70% hạ tầng F&B: POS, kho, nhà cung cấp — chỉ khác danh mục SKU và bỏ công thức chế biến) → **Dịch vụ cá nhân** (cần thêm hệ thống đặt lịch/công suất, kiến trúc mới nhưng không cần hạ tầng chuỗi cung ứng phức tạp) → **E-commerce** (cần thêm logistics/vận chuyển, không cần không gian 3D vật lý lớn) → **Tech/SaaS** (khác biệt nhất, cần bộ công thức Burn/Runway/ARR hoàn toàn mới, nên làm cuối cùng khi đã có kinh nghiệm tổng quát hóa từ 3 ngành trước) | Giảm rủi ro kỹ thuật: học tổng quát hóa qua ngành gần nhất trước (Retail), rồi mới sang ngành khác bản chất nhất (SaaS) |
| **DEC-075** | Người chơi KHÔNG bị giới hạn 1 ngành suốt đời — có thể mở công ty thứ 2 ở ngành khác (sau khi vượt mốc 180 ngày của công ty đầu, theo đúng tinh thần BR-006 đã có) | Cho phép trải nghiệm đa ngành mà không phá vỡ bài học "đừng mở rộng trước khi kiểm chứng" |

## 4. Bộ công thức kinh tế riêng theo nhóm (Economic Profile)

### 4.1. Nhóm "Margin-based" (F&B, Retail, E-commerce) — đã có nền từ Economic Model Spec

Giữ nguyên toàn bộ công thức CM/BEP/CCC đã thiết kế. Khác biệt cần thêm:

| | Retail/Tiện lợi | E-commerce |
| :--- | :--- | :--- |
| Biến phí đặc trưng thêm | Không có chi phí chế biến/hao hụt bếp; hao hụt là mất hàng/hỏng hàng (shrinkage) | Phí vận chuyển/giao hàng, phí cổng thanh toán, tỷ lệ hoàn trả (return rate) |
| Chỉ số sống còn bổ sung | $DIO$ cực quan trọng (danh mục lớn, vốn giam trong tồn kho nhiều SKU) | Tỷ lệ chuyển đổi (Conversion Rate) = Đơn hàng / Lượt truy cập; CAC qua quảng cáo số |
| Không gian 3D | Cửa hàng vật lý, giống F&B nhưng không cần bếp | Nhà kho/trung tâm fulfillment, không cần mặt tiền đẹp — ngân sách Designer thấp hơn nhiều |

### 4.2. Nhóm "Capacity-based" (Dịch vụ cá nhân) — bộ công thức MỚI

$$\text{Công suất khả dụng (giờ/tháng)} = \text{Số ghế/phòng} \times \text{Giờ mở/ngày} \times \text{Số ngày mở}$$
$$\text{Tỷ lệ sử dụng (Utilization)} = \frac{\text{Giờ đã bán}}{\text{Công suất khả dụng}}$$
$$\text{Doanh thu} = \text{Giờ đã bán} \times \text{Giá/giờ bình quân}$$
$$\text{BEP theo giờ} = \frac{\text{Định phí}}{\text{Giá/giờ} - \text{Biến phí/giờ (vật tư tiêu hao + hoa hồng nhân viên)}}$$

Bài học trung tâm: **doanh thu bị chặn trên bởi công suất vật lý** — khác hoàn toàn F&B (có thể bán thêm bằng tăng tốc phục vụ). Chiến lược thắng là tăng giá/giờ (định vị cao cấp) hoặc tăng tỷ lệ sử dụng (marketing giờ vắng), không phải "bán nhiều hơn".

### 4.3. Nhóm "Burn-based" (Tech/SaaS) — bộ công thức MỚI, khác biệt nhất

$$MRR = \sum (\text{Số subscriber mỗi gói} \times \text{Giá gói/tháng})$$
$$\text{Churn Rate theo tháng} = \frac{\text{Subscriber rời đi trong tháng}}{\text{Subscriber đầu tháng}}$$
$$\text{Net Burn Rate} = \text{Tổng chi phí vận hành} - MRR \times \text{Gross Margin}$$
$$\text{Runway} = \frac{\text{Tiền mặt hiện có}}{\text{Net Burn Rate}}$$
$$LTV_{SaaS} = \frac{\text{Giá gói} \times \text{Gross Margin}}{\text{Churn Rate}}$$

Bài học trung tâm: **lỗ ròng hàng tháng là chiến lược có chủ đích**, không phải thất bại — miễn là $Runway$ đủ dài để đạt mốc tăng trưởng tiếp theo trước khi hết tiền, và $LTV:CAC \ge 3$ vẫn đúng nguyên tắc như F&B. Đây là mô hình DUY NHẤT mà "Lợi nhuận Kinh tế âm kéo dài" không tự động là tín hiệu thất bại — cần thiết kế lại toàn bộ cơ chế cảnh báo/HUD cho ngành này (không thể dùng cùng ngưỡng cảnh báo đỏ như F&B).

> **Cảnh báo thiết kế quan trọng nhất của toàn brief:** HUD/Dashboard hiện tại (`Main.dc.html` vừa thiết kế) hiển thị "Lợi nhuận Kinh tế" màu đỏ khi âm — đúng cho F&B/Retail/Dịch vụ, nhưng **SAI HOÀN TOÀN cho SaaS** ở giai đoạn tăng trưởng. Giao diện phải nhận biết `BusinessModel` của người chơi và đổi hẳn bộ KPI/màu sắc hiển thị, không chỉ đổi số.

### 4.4. Vay vốn/gọi vốn theo ngành (tương tác với Brief #04)

| Ngành | Kênh vốn chủ đạo | Khác biệt với lộ trình G0→G1→G2 đã thiết kế |
| :--- | :--- | :--- |
| F&B/Retail/Dịch vụ | Bootstrap → vay tín chấp/thế chấp (đã thiết kế ở Brief #04) | Giữ nguyên |
| E-commerce | Bootstrap → vay tín chấp (ít tài sản thế chấp vì không có mặt bằng/thiết bị lớn) | G2 (thế chấp) khó đạt hơn — ít tài sản hữu hình để thế chấp, cần nhấn mạnh G1 |
| **Tech/SaaS** | Bootstrap → **Gọi vốn nhiều vòng (Seed/Series A/B)**, hiếm khi vay ngân hàng vì không có tài sản đảm bảo và dòng tiền âm có chủ đích | **Không áp dụng lộ trình G0→G1→G2 nguyên dạng** — thay bằng lộ trình gọi vốn riêng: Seed (định giá thấp, pha loãng cao) → Series A (cần chứng minh PMF qua MRR tăng trưởng) → Series B (cần chứng minh đơn vị kinh tế LTV:CAC). Đây là một hệ thống mới, không phải biến thể của Brief #04 |

## 5. Thứ tự xây dựng (BA xác nhận ở Vòng 1F)

| Bậc | Mô hình | Mốc đề xuất | Ghi chú |
| :--- | :--- | :--- | :--- |
| **Must (hiện tại)** | F&B | M0-M6 (đã thiết kế đầy đủ) | Không đổi |
| **Should (sau M6)** | Retail/Tiện lợi | M7 (mốc mới) | Tái dùng hạ tầng nhiều nhất |
| **Should (sau M6)** | Dịch vụ cá nhân | M8 | Cần hệ thống đặt lịch mới |
| **Should/Could** | E-commerce | M9 | Cần logistics mới |
| **Could** | Tech/SaaS | M10 | Khác biệt nhất, cần bộ KPI/HUD riêng hoàn toàn |

> Đây là điều chỉnh LỘ TRÌNH, không rút ngắn phạm vi F&B hiện tại. M7-M10 là mốc mới nối sau M6, không chen vào giữa.

## 6. Nhiệm vụ Vòng 1F cho từng vai trò

| Vai trò | Việc cần làm |
| :--- | :--- |
| **Chuyên gia Kinh tế** | Thiết kế formal 3 nhóm "Economic Profile" (Margin-based đã có, bổ sung Capacity-based và Burn-based ở Mục 4.2/4.3 thành công thức đầy đủ + ví dụ số); thiết kế hệ thống gọi vốn nhiều vòng cho SaaS (Seed/Series A/B, định giá, pha loãng mỗi vòng); xác nhận ngưỡng cảnh báo/HUD phải khác nhau theo `BusinessModel` |
| **Giảng viên** | Mục tiêu học tập riêng cho 2 nhóm mới: Capacity-based (tư duy công suất, không phải tư duy tồn kho) và Burn-based (tư duy "lỗ có chủ đích", LTV:CAC, dilution qua các vòng gọi vốn — khác hẳn trực giác "lỗ là xấu" đã dạy ở F&B); thiết kế cách KHÔNG để người chơi nhầm lẫn 2 trực giác này khi chơi nhiều ngành |
| **Senior BA** | Thêm Epic "Chọn Mô hình Kinh doanh" làm bước đầu tiên tuyệt đối của Pre-Launch; cập nhật Data Dictionary theo DEC-071 (`BusinessModel`, `Offering`, `CostComponent`, `CapacityUnit` thay/tổng quát hóa `MenuItem`/`Recipe`/`Ingredient`); xác nhận lộ trình M7-M10; viết sơ bộ user story cho Retail (mô hình gần nhất, đủ để Tech Lead bắt đầu thiết kế tổng quát hóa) |
| **Tech Lead** | **Quan trọng nhất của vòng này:** thiết kế lại ERD/Chart of Accounts để KHÔNG gắn cứng vào F&B — mọi hệ thống hiện có (`InventorySystem`, `RecipeSystem`, `POS`, `StaffSchedulingSystem`...) phải nhận diện được chạy dưới `BusinessModel` nào và dùng đúng `Economic Profile`; xác nhận kiến trúc HUD/read-model phải đổi bộ KPI theo ngành (không hard-code "lợi nhuận kinh tế âm = đỏ") |
