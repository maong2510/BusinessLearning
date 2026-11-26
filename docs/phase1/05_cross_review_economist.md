# CAPITAL PULSE 3D — CROSS-REVIEW: CHUYÊN GIA KINH TẾ (Vòng 2)

| Trường | Giá trị |
| :--- | :--- |
| **Tài liệu** | Cross-Review — Chuyên gia Kinh tế (phản biện chéo Vòng 2 Phase 1) |
| **Phiên bản** | v1.0 |
| **Ngày** | 2026-11-18 |
| **Vòng** | Vòng 2 Phase 1 — Phản biện chéo |
| **Người viết** | Chuyên gia Kinh tế (chủ sở hữu `01_economic_model_spec.md` v0.3) |
| **Tài liệu đọc** | `01_economic_model_spec.md` v0.3 (của tôi), `02_learning_design_spec.md` v0.3, `03_functional_spec_backlog.md` v1.0, `04_technical_architecture_spec.md` v0.3 |
| **Mục đích** | Ra quyết định dứt khoát cho các xung đột do Tech Lead/BA/Giảng viên nêu liên quan đến mô hình kinh tế, và tự chốt các câu hỏi mở (Q-01..Q-03) của chính tôi ở Vòng 1 |

---

## 1. Account Code mới — CostBehavior (phản hồi Tech Lead §14.3)

**Vấn đề:** 4 account code mới cho đa tiền tệ cần gán `CostBehavior` (`Variable | Fixed | NotApplicable | Mixed`) để `KpiEngine` tính đúng CM/BEP.

**Quyết định của tôi:**

| AccountCode | CostBehavior | Lý do 1 câu |
| :--- | :--- | :--- |
| `RealizedFxGainLoss` | **NotApplicable** | Chi phí/thu nhập tài chính phi hoạt động, không gắn với 1 đơn vị bán ra |
| `UnrealizedFxGainLoss` | **NotApplicable** | Như trên, và còn phải gắn `IsCashAccount=false` |
| `ApSupplierForeign` | **NotApplicable** | Đây là tài khoản Nợ (Balance Sheet), không phải dòng P&L — `CostBehavior` không áp dụng về bản chất, không phải "không xác định" |
| `TranslationAdjustmentOci` | **NotApplicable** | Đi thẳng vào Vốn chủ sở hữu (OCI), không qua P&L, nên không liên quan CM/BEP ở bất kỳ kỳ nào |

**Lý do kinh tế:** `CM_unit` và `FC_opex` (Mục 6 #1, #6 của tài liệu của tôi) được định nghĩa cố ý **loại trừ mọi khoản mục tài chính phi hoạt động** để tách hòa vốn hoạt động (`BEP_EBIT`) khỏi hòa vốn tài chính (`BEP_EBT`). Tỷ giá là một cú sốc ngoại sinh hoàn toàn không liên quan tới quyết định giá/menu/ca làm việc của người chơi — đưa nó vào `FC` hoặc `CM` là trộn hai loại rủi ro có nguồn gốc và cơ chế xử lý hoàn toàn khác nhau.

**Tác động cụ thể nếu xếp sai:**
- Nếu gán **Fixed**: `BEP_EBIT = FC_opex/CM` sẽ trồi sụt theo biến động tỷ giá hằng ngày (Mục 13.1: $\sigma_{daily}$ 0,10–0,35%) dù quán không hề thay đổi gì về vận hành — vi phạm chính kết luận cốt lõi #3 ở Mục 0 tài liệu của tôi (tách 3 loại BEP để không trộn rủi ro tài chính vào rủi ro hoạt động), và phá vỡ bài học "BEP ổn định, chỉ phí tài chính dao động".
- Nếu gán **Variable**: `CM_unit` mỗi đơn hàng sẽ lẫn nhiễu tỷ giá, làm hỏng công thức Lerner tối ưu giá (Mục 2.10.1) và $DOL=CM_{tot}/EBIT$ (Mục 6 #6) — người chơi sẽ thấy giá tối ưu đề xuất "nhảy" dù chi phí nguyên liệu/giá bán không đổi, dạy sai bài học về định giá.

**Việc cần làm ở vai trò khác:** Tech Lead cập nhật bảng `AccountMeta` gán 4 dòng trên `Behavior = NotApplicable`, và bổ sung một **test bất biến** (§14.7 của Tech Lead): tổng `FC` và `CM_tot` tính từ `KpiEngine` phải **không đổi** khi chạy lại cùng một ngày với 2 tỷ giá giả lập khác nhau (mọi yếu tố khác giữ nguyên).

---

## 2. AR/AP — thực thể có kỳ hạn thật hay độ trễ tiền mặt? (chốt Q-01 của tôi)

**Vấn đề:** Tôi đã tự nêu câu hỏi này ở Vòng 1 (Mục 12.3 Q-01) vì chưa rõ Tech Lead định mô phỏng AR/AP như thế nào.

**Quyết định của tôi:** **AR/AP PHẢI là thực thể có kỳ hạn thật — mỗi dòng hóa đơn/đơn hàng có ngày phát sinh và ngày đến hạn riêng (sub-ledger theo từng khoản mục)**, không phải một con số tổng cộng với một độ trễ bình quân.

**Lý do kinh tế:** Một con số tổng + độ trễ trung bình **không thể** tái hiện các cơ chế mà chính tài liệu kinh tế và backlog đã đặc tả:
- `BR-010` (cắt công nợ nếu trễ hạn ≥2 lần/90 ngày) cần biết **lần nào** trễ, không chỉ tổng dư nợ.
- `BR-002` (chiết khấu trả sớm theo điều khoản hợp đồng) là quyền của **từng hóa đơn**, không áp dụng cho một số dư gộp.
- Đánh giá lại tỷ giá cuối kỳ (`UnrealizedFxGainLoss`, §14.3 của Tech Lead) phải áp **closing rate lên từng khoản phải trả ngoại tệ còn mở riêng lẻ** theo tỷ giá lịch sử ghi nhận ban đầu của chính nó (L1/L2) — không thể làm với một số dư gộp đã trộn nhiều tỷ giá ghi nhận khác nhau.
- `RISK-M11` yêu cầu mọi vị thế ngoại tệ gắn `ImportOrder`/`ForwardContract` id cụ thể.

**Điểm quan trọng:** đọc kỹ `04_technical_architecture_spec.md` §6.3 (dòng 1641–1667), Tech Lead **đã** cài `ledger.AttachReceivableSchedule(... dueTick: tick + DSO×1440 ...)` cho `ArAppDelivery`, và Mục 4.5 bảng module nêu `M-15 PayableSystem` theo dõi `Payable[]` theo DPO với cảnh báo trễ hạn. Nghĩa là **kiến trúc kỹ thuật thực tế đã đi đúng hướng line-item**, chỉ chưa được phát biểu dứt khoát thành quyết định chính thức ở tầng đặc tả. Tôi xác nhận và **khóa quyết định này** để không ai lùi lại phương án "độ trễ gộp" sau này.

**Việc cần làm ở vai trò khác:** Tech Lead (1) áp dụng **cùng cơ chế `*Schedule` cho mọi loại AR/AP** (bao gồm `ApSupplier`, `ApSupplierForeign`, `AR_b2b` — hiện chỉ thấy minh họa cho App), (2) đảm bảo số dư GL (`ArAppDelivery`, `ApSupplier`...) luôn **bằng tổng các dòng sub-ledger còn mở** — là một bất biến kiểm tra được mỗi lần đóng sổ, tương tự V-05/V-06. Giảng viên/BA không cần hành động gì thêm — câu hỏi X-3 của Giảng viên (Mục 12.3 của tôi) coi như đã được trả lời: mô hình kế toán ở Mục 5 và 7.3 tài liệu kinh tế của tôi **là mô phỏng thật**, không phải trình diễn.

---

## 3. Sản lượng tham chiếu riêng theo quy mô quán mỗi quốc gia (chốt phát hiện của tôi ở Mục 13.6)

**Vấn đề:** Ở Mục 13.6, tôi dùng chung mốc 3.500 ly/tháng cho 6 quốc gia để tính `%Cost_total`, khiến Hoa Kỳ (109,6%) và Eurozone (107,2%) vượt 100% chi phí/doanh thu một cách giả tạo — không phải lỗi cân bằng thật, mà lỗi phương pháp quy mô tham chiếu.

**Quyết định/Đề xuất của tôi — công thức cụ thể, không chờ playtest:**

$$Q_{ref,country} = \frac{Rent_{country}}{Price_{country}\times \tau_{rent}},\qquad \tau_{rent} = 22\%\ \text{[GIA DINH]}$$

Trong đó $\tau_{rent}$ = tỷ trọng thuê mặt bằng/doanh thu **mục tiêu**, giữ **cố định** giữa các quốc gia (neo theo trung bình quan sát được ở VN 22,9% và Nhật 22,0% trong bảng 13.6 gốc — hai nước này tình cờ đã khớp quy mô tham chiếu 3.500 ly đúng theo trực giác thị trường). Nguyên tắc kinh tế: **quy mô quán (sản lượng) phải co giãn theo giá thuê địa phương, không phải ngược lại** — ở các thành phố lớn phương Tây, giá thuê cao buộc quán phải lớn hơn/đông khách hơn để duy trì cùng tỷ trọng chi phí thuê, đây chính là "kinh tế quy mô bù giá thuê" mà tôi đã nêu ở Mục 13.6 nhưng chưa định lượng.

**Kết quả áp dụng công thức (kiểm chứng lại 6 nước):**

| Nước | $Rent$ | $Price$ | $Q_{ref}$ (ly/tháng) | So với 3.500 gốc |
| :-- | :-- | :-- | :-- | :-- |
| VN | 40tr₫ | 50.000₫ | 3.636 | +3,9% |
| Nhật | ¥400.000 | ¥520 | 3.497 | −0,1% |
| Hàn | ₩3,5tr | ₩5.000 | 3.182 | −9,1% |
| Trung Quốc | ¥25.000 | ¥25 | 4.545 | +29,9% |
| Hoa Kỳ | $5.500 | $4,50 | **5.555** | **+58,7%** |
| Eurozone | €3.800 | €3,50 | **4.935** | **+41,0%** |

Thay $Q_{ref}$ mới vào lại công thức $\%Cost_{total}$ ở Mục 13.6 (giữ $\%Rent_{implied}=\tau_{rent}=22\%$ không đổi theo định nghĩa): Hoa Kỳ còn **≈97,4%** (có lãi mỏng), Eurozone còn **≈98,5%** — cả 6 nước nay nằm trong dải **89–101%**, đúng mục tiêu "không nước nào vượt trội tuyệt đối hay bị bóp nghẹt tuyệt đối" của Brief #02.

**Lý do kinh tế:** điều này tương đương nói "định phí/doanh thu là bất biến kinh tế cần giữ ổn định giữa các thị trường, sản lượng là biến điều chỉnh" — đúng với thực tế: một quán cà phê ở New York/Paris phục vụ hàng trăm khách/ngày qua mô hình to-go nhanh để bù giá thuê, chứ không mở quy mô nhỏ như quán Việt Nam rồi chịu lỗ.

**Việc cần làm ở vai trò khác:** BA cập nhật các User Story liên quan tới thiết lập quán ở Mỹ/EU (nếu có) để phản ánh $Q_{ref}$ cao hơn ngay trong tutorial/onboarding số liệu mẫu, không chờ đến M5/M6 mới phát hiện mất cân bằng qua playtest. Tech Lead: `MarketSeedConfig` theo quốc gia cần field `ReferenceMonthlyVolume` tính từ công thức trên, không hard-code 3.500 cho mọi `Country`.

---

## 4. BR-006 (khóa 180 ngày) và Profit-Sharing chống săn đầu người

### 4a. BR-006 có nên miễn trừ cho nhượng quyền bởi nhà đầu tư khác? (X-01)

**Vấn đề:** X-01 hỏi liệu vốn góp của ARC-02 trong 180 ngày đầu có nên được dùng để mở chi nhánh thứ 2 (qua hình thức nhượng quyền) hay chỉ để cải thiện vận hành quán hiện có.

**Quyết định của tôi:** **Không miễn trừ BR-006 theo loại giao dịch (nhượng quyền hay không) — miễn trừ phải dựa trên `beneficialOwnerId` (chủ sở hữu thực sự hưởng lợi), không dựa trên hình thức pháp lý.**
- Nếu quán nhượng quyền thuộc về một **Company/Player khác, độc lập, không cùng quyền kiểm soát vận hành** với người chơi gốc: đây **không phải** Store thứ 2 của Company gốc — BR-006 **không áp dụng** cho họ ngay từ định nghĩa (họ có đồng hồ 180 ngày riêng của chính họ), không cần "miễn trừ" gì cả.
- Nếu người chơi gốc (qua ARC-02 hoặc cấu trúc nhượng quyền) **vẫn giữ quyền kiểm soát vận hành thực tế** (ví dụ ký cả 2 bên, hoặc nhận >50% lợi ích kinh tế ngoài phí nhượng quyền chuẩn %DT), đây là lách luật kiểu E-13 (mở lại quán qua pháp nhân khác) — **phải bị khóa**, không được coi là "nhượng quyền hợp lệ".

**Lý do kinh tế:** Mục đích của BR-006 là buộc người chơi làm chủ đơn vị kinh tế của **1 quán** trước khi mở rộng — một mục tiêu học tập (LO), không phải một giới hạn về vốn. Nhượng quyền thật (royalty model — ARC-04/ARC-06 kiểu thu phí %DT, không điều hành) **không vi phạm** mục tiêu này vì người chơi gốc vẫn chỉ vận hành 1 quán, chỉ thu phí thụ động. Nhượng quyền giả (vẫn điều hành) thì vi phạm trực tiếp.

**Việc cần làm ở vai trò khác:** Tech Lead thêm trường `beneficialOwnerId` lên `Company` (tách khỏi `ownerId` pháp lý), dùng chung cơ chế phát hiện fingerprint/IP đã có cho E-13/E-16 để gắn cờ nhượng quyền "giả độc lập". BA cập nhật AC của `US-046` (Bán nhượng quyền) để yêu cầu franchisee phải là `Player` khác với `beneficialOwnerId` khác người nhượng quyền.

### 4b. Profit-Sharing có triệt tiêu hoàn toàn cạnh tranh "săn đầu người" không? (X-04)

**Vấn đề:** X-04 lo Profit-Sharing (US-067) làm nhân sự không bao giờ rời đi, giết chết đòn "săn đầu người" (US-044) mà kịch bản gốc coi là hợp lệ.

**Quyết định của tôi:** **Không triệt tiêu hoàn toàn — chỉ nâng chi phí đòn tấn công, theo công thức cụ thể sau, với tham số chặn trên:**

$$\Pr(\text{rời đi}\mid\text{có đề nghị}) = \Pr_{base}(\text{rời đi}) \times \Big(1-\lambda\cdot\min\big(1,\ \tfrac{PV(ProfitShare)}{Premium_{offer}}\big)\Big),\quad \lambda = 0{,}6\ \text{[GIA DINH]}$$

Trong đó $PV(ProfitShare)$ = giá trị hiện tại kỳ vọng của dòng chia sẻ lợi nhuận còn lại (biến đổi, có rủi ro, phụ thuộc $CM$ tăng thêm thực tế), $Premium_{offer}$ = mức tăng lương **cố định, chắc chắn** mà đối thủ chào. $\lambda<1$ (không phải 1) vì Profit-Sharing là thu nhập **biến đổi và rủi ro** (gắn với hiệu quả quán hiện tại), còn lời chào của đối thủ thường là lương cố định — nhân sự ác cảm rủi ro chỉ coi một phần giá trị Profit-Sharing là tương đương tiền chắc. Kết quả: nếu $Premium_{offer}$ đủ lớn (đối thủ trả giá cao), $\Pr(\text{rời đi})$ vẫn > 0 — đòn săn đầu người **vẫn khả thi**, chỉ đắt hơn.

**Khuyến nghị tham số kèm theo:** đặt trần `ProfitShare% ≤ 15%` trên **CM tăng thêm so với baseline** (không áp lên toàn bộ CM) — vừa bảo vệ cấu trúc lợi nhuận hiện tại của chủ quán (chỉ "chia phần tăng trưởng", không chia miếng bánh gốc), vừa giữ $PV(ProfitShare)$ ở mức đủ thấp để không áp đảo mọi lời chào cạnh tranh.

**Việc cần làm ở vai trò khác:** BA cập nhật AC2 của `US-067` để gắn công thức trên (hiện AC2 chỉ nói định tính "xác suất rời việc giảm"); Tech Lead cài `ProfitShareValue` là **biến ngẫu nhiên có kỳ vọng và phương sai** (không phải hằng số) khi tính `Pr(rời đi)` ở US-044, để $\lambda$ có ý nghĩa thống kê thật chứ không phải hệ số trang trí.

---

## 5. Tự chốt Q-02 và Q-03 (câu hỏi mở của chính tôi, Mục 12.3)

### Q-02 — Thuế khoán (%DT) hay VAT credit-invoice đầy đủ?

**Quyết định:** **Thuế khoán theo %doanh thu cho MVP (M0–M4)**, hoãn mô hình credit-invoice VAT đầy đủ (khấu trừ đầu vào) sang giai đoạn sau nếu cần dạy sâu hơn về thuế.

**Lý do kinh tế:** (1) Đây **đúng thực tế** đa số hộ kinh doanh/doanh nghiệp siêu nhỏ F&B Việt Nam áp dụng (thuế khoán theo ngưỡng doanh thu) — không phải một sự đơn giản hóa phi thực tế, mà là mô hình **đúng với đối tượng người chơi đang đóng vai** (chủ quán cà phê nhỏ, không phải doanh nghiệp lớn có bộ phận kế toán thuế). (2) Mô hình credit-invoice đòi hỏi theo dõi riêng VAT đầu vào/đầu ra trên từng hóa đơn mua — tăng độ phức tạp UI/kế toán không tương xứng với giá trị học tập ở 6 tháng đầu game.

### Q-03 — Lifespan trong LTV: hằng số hay suy từ churn quan sát?

**Quyết định:** **Suy từ churn quan sát được, nhưng chỉ mở khóa sau khi có ≥ 3 tháng dữ liệu vận hành thật**; trước đó hiển thị giá trị `[GIA DINH]` mặc định có nhãn rõ "ước lượng, chưa đủ dữ liệu".

**Lý do kinh tế:** Nhất quán với nguyên tắc chặn E-10 đã có trong tài liệu của tôi (`ROIC` chỉ hiển thị khi ≥6 tháng dữ liệu, Mục 7.2/9.1) — tránh để người chơi suy ra một `Lifespan` giả từ dữ liệu quá ngắn (nhiễu cao, dễ gây ảo tưởng LTV/CAC≥3 sớm). Mốc 3 tháng (ngắn hơn mốc 6 tháng của `ROIC`) vì `churn` có thể quan sát theo tháng ngay khi có ≥2 điểm dữ liệu liên tiếp, không cần chờ đủ 1 chu kỳ mùa vụ như `ROIC` thường niên hóa.

**Việc cần làm ở vai trò khác:** Giảng viên xác nhận mốc mở khóa 3 tháng này phù hợp lộ trình LO (so với mốc 6 tháng của ROIC đã thống nhất ở Mục 7.2); Tech Lead cài `churn_monthly` là trung bình trượt 3 tháng gần nhất (tránh outlier 1 tháng xấu làm `Lifespan` nhảy).

---

## 6. Phân rã nguyên nhân Post-Mortem — góc nhìn kinh tế về công thức (X-07, §19 Giảng viên)

**Vấn đề:** Giảng viên/BA đã triển khai khung "Phần 3b — Phân rã nguyên nhân" với 4 nguồn (N1 đối thủ, N2 thị trường, N3 quyết định người chơi, N4 phần dư) dùng phân rã **tuyến tính/phần dư** (ví dụ 19.4: −621/−210/−93/−42 ly, cộng đúng 100%). X-07 hỏi liệu có nên dùng Shapley value.

**Quyết định/Đề xuất của tôi:**

**(a) Giữ phân rã tuyến tính-phần dư hiện tại cho bảng SẢN LƯỢNG (N1–N4).** Đây **không cần** Shapley vì: (i) mô hình đã chạy **một lần, tại đường đi quan sát được** theo đúng yêu cầu determinism D-8 của Tech Lead ("phân rã phải do server sinh ra tại thời điểm mô phỏng, không tính lại sau") — Shapley đòi hỏi chạy lại mô hình ở **nhiều tổ hợp phản thực** (coalition), mâu thuẫn trực tiếp với D-8 nếu áp dụng cho toàn bộ phân rã; (ii) ở ví dụ 19.4, 4 nguồn đã **cộng đúng tuyệt đối 100%** (621+210+93+42=966) — không có phần dư tương tác đáng kể cần chia công bằng kiểu Shapley; (iii) mục tiêu sư phạm (§19.1) là trình bày **chuỗi nhân quả theo thời gian** (N1 xảy ra trước, N3 là *phản ứng* với N1) — một giá trị Shapley trung bình hóa theo mọi thứ tự tổ hợp sẽ **xóa mất** chính câu chuyện nhân-quả-theo-thời-gian mà Phần 4 "điểm quyết định gốc" cần kể.

**(b) Dùng Shapley 2-người đơn giản hóa, nhưng CHỈ cho bảng PHÂN RÃ LỢI NHUẬN khi có tương tác thật giữa N1 và N3** (đúng tình huống ví dụ 19.4 phần "Nguồn của khoản lỗ lợi nhuận" 65%/35%). Công thức (chỉ cần 4 lượt chạy mô phỏng phản thực, không nổ tổ hợp):

$$\phi(N1) = \tfrac{1}{2}\Big[(f(N1,\emptyset)-f(\emptyset,\emptyset)) + (f(N1,N3)-f(\emptyset,N3))\Big],\qquad \phi(N3)=\Delta_{total}-\phi(N1)$$

với $f(\cdot)$ = lợi nhuận mô phỏng tại tổ hợp (giữ/bỏ hành động của đối thủ, giữ/bỏ phản ứng giá của người chơi), $\emptyset$ = kịch bản gốc trước biến cố. **Lý do cần làm điều này:** trong ví dụ 19.4 hiện tại, toàn bộ "chi phí hạ giá 10% trên sản lượng còn lại" (35% khoản lỗ) bị gán 100% cho N3 ("quyết định của bạn"), nhưng **quyết định hạ giá đó là phản ứng trực tiếp với N1** — gán toàn bộ trách nhiệm nhân quả cho N3 có thể lệch về hướng "toxic ownership" (đúng rủi ro sư phạm mà §19.1 chính Giảng viên đã cảnh báo), vì một phần của "lỗi hạ giá" chỉ tồn tại *vì* N1 xảy ra trước. Shapley 2-người tách đúng phần "N1 gây ra tình huống buộc phải quyết định" khỏi phần "N3 chọn sai trong tình huống đó".

**Việc cần làm ở vai trò khác:** Giảng viên/BA áp dụng công thức Shapley 2-người **chỉ** cho bảng phân rã lợi nhuận (không áp cho bảng phân rã sản lượng), cần 2 lượt mô phỏng phản thực bổ sung (hiện Phần 5 "Nếu bạn làm khác" đã có các lượt phản thực tương tự — có thể tái dùng chính các con số Phản thực 1/2/3/4 đã tính, không cần hạ tầng mới). Tech Lead: xác nhận việc này không vi phạm D-8 vì chỉ chạy phản thực **sau khi** đã chốt dữ liệu thật (không thay đổi con số N1–N4 gốc), dùng cho báo cáo bổ sung, không re-run mô phỏng chính.

---

## 7. Điểm không đồng ý với tài liệu khác

### 7.1. 🔴 `04_technical_architecture_spec.md` dòng 1444: `InterestExpense = 6351 // Lai vay <-- DINH PHI` — **SAI, mâu thuẫn trực tiếp với kết luận cốt lõi #3 của chính tài liệu kinh tế**

Tech Lead gán `CostBehavior = Fixed` cho tài khoản Lãi vay (chú thích "ĐỊNH PHÍ" ngay trong code). Điều này **lặp lại chính xác lỗi** mà tài liệu kinh tế của tôi đã chỉ ra là nghiêm trọng nhất trong 5 kết luận ở Mục 0: *"BEP gốc gộp lãi vay vào định phí → trộn lẫn hòa vốn hoạt động với hòa vốn tài chính"*. Mục 4.1 của tôi nêu rõ: *"Lãi vay (nếu có nợ) = Debt×k_d/12 — **không** cộng vào FC hoạt động — xem Mục 6.1"*, và Mục 6 #1 định nghĩa $BEP_{EBIT}=FC_{opex}/CM$ loại trừ lãi vay, $BEP_{EBT}$ mới cộng thêm. Nếu `KpiEngine` cộng `InterestExpense` vào `FC` (vì `Behavior=Fixed`), toàn bộ 3 loại BEP sẽ sụp về lại thành 1 loại — đúng cái sai mà cả 2 tài liệu (kinh tế và học thuật) đã đồng thuận phải sửa.

**Cách sửa:** đổi `InterestExpense.Behavior = NotApplicable`. `KpiEngine` cần một field riêng (không gộp vào `Sum(Behavior==Fixed)`) để tính `BEP_EBT = (FC_opex + InterestExpense)/CM` và `BEP_cash` — tức là `InterestExpense` cần một **nhãn thứ 3** ngoài Variable/Fixed/NotApplicable, hoặc một cờ riêng `IsBelowEbitLine: bool` tương tự `IsCashAccount`. Đề xuất Tech Lead cân nhắc.

### 7.2. 🟡 `PayrollExpenseVariable = 6423 // Luong gio part-time <-- BIEN PHI` — phân loại không chính xác về bản chất kinh tế

Tech Lead gán lương PT là **Variable** (biến phí theo đơn vị bán). Theo Mục 4.3 tài liệu kinh tế của tôi: *"Lương PT **không** cố định tháng (khác $w_{FT}$) nhưng cũng **không** biến đổi theo từng ly bán ra — biến đổi theo **số ca** chủ quán xếp lịch. Đây là biến quyết định của người chơi, không phải hàm tự động của sản lượng."* Đây là chi phí **bán-biến đổi theo bậc (step/semi-variable)** gắn với quyết định xếp ca, không phải biến phí đơn vị (`$c_{ing}$`, hoa hồng App...) đúng nghĩa trong công thức $CM_{unit}$ ở Mục 4.2. Nếu `KpiEngine` gộp lương PT vào `Sum(Behavior==Variable)` để tính `CM_unit` bằng cách chia cho số đơn vị bán, `CM/ly` sẽ bị bóp méo theo số ca xếp — hai ngày bán **cùng 100 ly** nhưng xếp **khác số ca** sẽ ra `CM/ly` khác nhau, dù định nghĩa `CM` phải là bất biến theo đơn vị (chỉ phụ thuộc giá và chi phí biến đổi thật của chính đơn hàng đó).

**Cách sửa:** dùng đúng giá trị `CostBehavior.Mixed` (enum đã có sẵn nhưng chưa thấy dùng ở đâu trong tài liệu Tech Lead) cho `PayrollExpenseVariable`, và định nghĩa rõ: `KpiEngine` gộp `Mixed` vào `FC` cho mục đích $BEP$/$CM$ per-unit (vì trong 1 kỳ đã xếp ca xong, nó là chi phí chìm của kỳ đó), nhưng vẫn hiển thị riêng cho người chơi thấy đây là "chi phí có thể điều chỉnh được giữa các kỳ" (khác khấu hao/thuê — thực sự cố định tuyệt đối trong kỳ).

### 7.3. 🟡 `03_functional_spec_backlog.md` BR-006: thiếu định nghĩa "chi nhánh thứ 2" theo chủ sở hữu hưởng lợi

Như đã nêu ở Mục 4a, `BR-006` hiện định nghĩa theo `companyId` (dòng 878: "1 Company chỉ có 1 Store trong 180 ngày đầu"). Thiếu trường `beneficialOwnerId` khiến quy tắc này **có thể bị lách** qua nhượng quyền giả hoặc lập Company thứ 2 cùng người chơi — đúng pattern exploit E-13 mà chính tài liệu kinh tế của tôi đã liệt kê (Mục 9.1), nhưng chưa được áp dụng chéo vào `BR-006`. Đề nghị BA bổ sung điều kiện BR-006 kiểm tra theo `beneficialOwnerId`, không chỉ `companyId`.

### 7.4. 🟢 Xác nhận không có mâu thuẫn ở các điểm khác đã rà soát

Tôi đã kiểm tra chéo: (a) `BR-002/BR-004/BR-010` (công nợ, ân hạn, cắt công nợ) — khớp hoàn toàn với mô hình AR/AP line-item ở Mục 2 tài liệu này; (b) Milestone M0–M6 của Tech Lead (đa tiền tệ/đa quốc gia theo từng mốc) — không mâu thuẫn với bảng 6 quốc gia ở Mục 13.2 tài liệu kinh tế của tôi, chỉ là lịch triển khai tuần tự, không phải xung đột phạm vi; (c) `D-8` của Giảng viên (phân rã nguyên nhân do server sinh một lần, không tính lại) — **nhất quán** với yêu cầu determinism §12.1 của tôi gửi Tech Lead, và là lý do tôi giữ nguyên phân rã tuyến tính ở Mục 6a trên.

---

*Hết tài liệu — tổng 7 mục chính, các quyết định ở Mục 1–6 là dứt khoát và có thể lập trình/viết AC ngay; Mục 7 là phát hiện mới cần Tech Lead và BA xác nhận & sửa trước khi khóa M0/M1.*
