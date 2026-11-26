# CAPITAL PULSE 3D — CROSS-REVIEW & QUYẾT ĐỊNH TRỌNG TÀI (VÒNG 2)

| | |
| :--- | :--- |
| **Tài liệu** | Cross-Review & Quyết định Trọng tài — Vòng 2, Phase 1 |
| **Vai trò** | Senior Business Analyst / Product Owner (`game-ba`), đóng vai **Trọng tài** theo RACI `docs/00_dieu_le_doi_ngu.md` |
| **Phiên bản** | v1.0 |
| **Ngày** | 2026-11-18 |
| **Trạng thái** | Final cho Vòng 2 — áp dụng vào backlog thật sẽ thực hiện ở bước hợp nhất, KHÔNG sửa trực tiếp `03_functional_spec_backlog.md` tại đây |
| **Tài liệu nguồn đối chiếu** | `03_functional_spec_backlog.md` v0.3 (bảng xung đột X-01..X-10, Decision Log DEC-010..035); `01_economic_model_spec.md` v0.3; `02_learning_design_spec.md` v0.3; `04_technical_architecture_spec.md` v0.3 |
| **Người đọc đích** | Chuyên gia Kinh tế, Giảng viên, Tech Lead, Tester, chủ dự án/Điều phối viên |

---

## 0. CÁCH ĐỌC TÀI LIỆU NÀY

Mỗi mục xung đột theo cấu trúc: **Vấn đề** → **QUYẾT ĐỊNH TRỌNG TÀI** → **Lý do** → **Tác động lên backlog**. Trọng tài chỉ có quyền quyết với xung đột nằm trong phạm vi sở hữu của BA (scope, backlog, acceptance criteria, business rule diễn giải nghiệp vụ). Các điểm chạm tới tầm nhìn gốc của kịch bản game hoặc ngân sách đầu tư thực tế được nêu rõ là **vượt quyền trọng tài** và đẩy lên chủ dự án ở Mục 9.

### 0.1. Bảng tổng hợp phạm vi phản biện

| Mã xung đột | Nguồn | Có quyết định cuối ở Vòng 2 này? | Cần vai trò khác xác nhận thêm? |
| :--- | :--- | :--- | :--- |
| X-01 | BA tự nêu, v0.3 | Có — xem Mục 1 | Chuyên gia Kinh tế (sinh lãi `ExpansionFund` hay không) |
| X-02, X-03, X-05, X-08, X-09 | BA tự nêu, v0.3 | **Không** — ngoài phạm vi yêu cầu Vòng 2 này (BA chỉ được giao X-01/04/06/07/10 + các mục từ vai trò khác); X-09 còn vượt quyền trọng tài, xem Mục 9 | Chuyên gia Kinh tế (X-02, X-05, X-08), Tech Lead (X-03), chủ dự án (X-09) |
| X-04 | BA tự nêu, v0.3 | Có — xem Mục 2 | Chuyên gia Kinh tế (số liệu cân bằng cuối) |
| X-06 | BA tự nêu, v0.3 | Có — xem Mục 3 | Tech Lead (khả thi khóa trạng thái ý định) |
| X-07 | BA tự nêu, v0.3 | Có — áp dụng mô hình đã có của Giảng viên, xem Mục 4 | Tech Lead (phân biệt N1/N2 ở tầng dữ liệu) |
| X-10 | BA tự nêu, v0.3 | Có — xem Mục 5 | Chủ dự án (ngân sách dịch máy thật) |
| Q-01 Economist | `01_economic_model_spec.md` | Có — xác nhận dựa trên kiến trúc có sẵn, xem Mục 6 | — (đã đóng) |
| CostBehavior FX (Tech Lead) | `04_technical_architecture_spec.md` §14 | Một phần — BA đề xuất BR, chờ Economist chốt số, xem Mục 7 | Chuyên gia Kinh tế |
| Rà soát DEC liên-brief | BA tự rà soát | Có — xem Mục 8 | — |

---

## 1. X-01 — BR-006 (khóa mở chi nhánh 180 ngày) vs ARC-02 (nhu cầu mở rộng nhượng quyền của nhà đầu tư)

**Vấn đề.** `BR-006` cấm `OpenNewStore` trước ngày game thứ 180 kể từ khi mở `Store` đầu tiên (theo PHẦN 4.2 kịch bản gốc — "Giai đoạn Thử thách Sinh tồn Tối thiểu"). Nhưng Epic E-19 (Sàn gọi vốn) cho ARC-02 góp vốn cổ phần, và một nhà đầu tư hợp lý sẽ kỳ vọng vốn góp tạo ra tăng trưởng (mở rộng), không chỉ cải thiện 1 quán duy nhất. Nếu vốn góp chỉ được dùng để sửa sang quán hiện có, lợi ích của ARC-02 giống gửi tiết kiệm có rủi ro hơn là đầu tư tăng trưởng — làm giảm động lực tham gia của vai trò này.

**QUYẾT ĐỊNH TRỌNG TÀI:** Giữ nguyên `BR-006` (khóa chi nhánh thứ 2 của **cùng một `Company`** trong 180 ngày game kể từ `openedAtTick` của `Store` đầu tiên) — tinh thần "Sinh tồn Tối thiểu" của kịch bản gốc là bất khả xâm phạm trong phạm vi BA. Nhưng sửa đổi phạm vi áp dụng theo 2 điểm:
1. Vốn góp của ARC-02 trong 180 ngày đầu được phép dùng cho: (a) cải thiện vận hành/CapEx của quán hiện có (như đề xuất gốc), VÀ (b) **tích lũy vào một `ExpansionFund` có khóa riêng**, giải ngân tự động ngay khi mốc 180 ngày đạt — nhà đầu tư thấy tiền của mình "đang chờ sẵn" để mở rộng, không mất hút vào chi tiêu vận hành ngắn hạn.
2. Bổ sung một dòng diễn giải bắt buộc ở màn gọi vốn (US-033): khi công ty gọi vốn trong 180 ngày đầu, hệ thống phải hiển thị rõ ràng "Vốn góp giai đoạn này KHÔNG dùng để mở chi nhánh mới — xem chính sách Thử thách Sinh tồn Tối thiểu" trước khi nhà đầu tư ký, tránh nhà đầu tư ký mà không biết giới hạn này (nhất quán với nguyên tắc "không chặn tự do giao dịch, chỉ đảm bảo đã được thông báo" ở US-028).

**Lý do.** Xung đột không nằm ở có-hay-không BR-006 (một kịch bản khởi nghiệp dạy đúng khi buộc người chơi đi qua giai đoạn sinh tồn trước khi tăng trưởng), mà nằm ở việc ARC-02 bị mất minh bạch thông tin về giới hạn này. Giải pháp `ExpansionFund` giữ được cả bài học sinh tồn (không mở chi nhánh sớm) và giữ được giá trị gameplay của ARC-02 (tiền không biến mất, chỉ bị khóa thời gian — một bài học hợp lệ khác: "vốn kiên nhẫn" / patient capital).

**Tác động lên backlog.**
- `BR-006`: giữ nguyên điều kiện khóa, bổ sung câu "Vốn góp cổ phần trong giai đoạn khóa được định tuyến vào `ExpansionFund`, giải ngân tự động khi hết khóa, không hoàn lại nhà đầu tư trừ khi hợp đồng góp vốn có điều khoản rút vốn riêng."
- `US-033` (Đăng bản kế hoạch gọi vốn): thêm **AC3** — Given công ty đang trong 180 ngày đầu, When nhà đầu tư xem bản gọi vốn, Then màn hình hiển thị banner "Giai đoạn Sinh tồn Tối thiểu — vốn góp vào `ExpansionFund`, giải ngân sau ngày {180-elapsed}" trước nút xác nhận góp vốn.
- `US-035` (Ký hợp đồng góp vốn): thêm **AC3** — Given hợp đồng góp vốn ký trong giai đoạn khóa, When tạo `ShareTransaction`, Then dòng tiền tương ứng ghi vào `ExpansionFund` (sub-ledger riêng, không trộn với `CashBalance` vận hành) thay vì `CashOperating`.
- Data Dictionary: thêm thực thể `ExpansionFund{companyId, balance:Money, lockedUntilTick, releasedAtTick}`.
- Cần Chuyên gia Kinh tế xác nhận: `ExpansionFund` có sinh lãi/không trong thời gian khóa (đề xuất BA: không sinh lãi, giữ nguyên giá trị danh nghĩa — tránh tạo công cụ tài chính mới ngoài phạm vi MVP).

---

## 2. X-04 — Mức Profit-Sharing tối đa để không triệt tiêu "săn đầu người"

**Vấn đề.** `US-067` (Profit-Sharing) và `US-044` (săn đầu người) đối lập trực tiếp: Profit-Sharing giữ nhân viên trung thành, săn đầu người là cơ chế cạnh tranh hợp lệ theo kịch bản gốc §7.3.2. Nếu Profit-Sharing không có giới hạn trên, nó trở thành "khóa nhân viên vĩnh viễn" — loại bỏ hoàn toàn rủi ro cạnh tranh nhân sự mà kịch bản gốc muốn dạy.

**QUYẾT ĐỊNH TRỌNG TÀI:** Giới hạn `ProfitSharingRate ≤ 15%` lợi nhuận phân phối được của `Store` cho một nhân viên chủ chốt, và tác động của Profit-Sharing lên xác suất rời việc (`US-067 AC2`) được mô hình hóa như một **hệ số giảm xác suất, không phải chặn tuyệt đối**: xác suất chấp nhận `JobOffer` đối thủ giảm tối đa 50% so với baseline (không Profit-Sharing), không bao giờ về 0%. Cụ thể: `P(rời việc | offer lương cao hơn X%) = P_baseline × (1 − 0.5 × min(1, ProfitSharingRate / 15%))`.

**Lý do.** Một trần 15% giữ Profit-Sharing có ý nghĩa thật (đủ lớn để nhân viên cảm nhận được, so với lương cố định) nhưng không biến nó thành toàn bộ lợi nhuận công ty chảy ra ngoài quỹ lương — nếu không có trần, chủ quán có thể "mua đứt" lòng trung thành bằng cách hy sinh toàn bộ lợi nhuận, triệt tiêu luôn cả động lực tối ưu vận hành (một bài học sai: trung thành mua được bằng tiền vô hạn). Công thức giảm-50%-tối-đa đảm bảo săn đầu người luôn còn một xác suất thành công dương dù đối thủ có Profit-Sharing cao nhất — giữ được rủi ro cạnh tranh thật mà kịch bản gốc yêu cầu, đồng thời Profit-Sharing vẫn là một công cụ phòng vệ có tác dụng đo được.

Đây là số liệu **tạm** do BA đề xuất để không chặn tiến độ thiết kế game — **cần Chuyên gia Kinh tế xác nhận** cả trần 15% và hệ số giảm 50% có khớp với mô hình chi phí nhân công/lương thị trường đã xây ở `01_economic_model_spec.md`, vì đây là tham số cân bằng gameplay thuộc thẩm quyền chuyên môn của Economist, BA chỉ đảm bảo cơ chế có giới hạn và đo được.

**Tác động lên backlog.**
- `US-067`: sửa **AC1** cần có thêm điều kiện `ProfitSharingRate` bị chặn trong khoảng `[0%, 15%]`, UI chặn nhập giá trị ngoài khoảng với thông báo rõ lý do.
- `US-067 AC2`: viết lại theo công thức trên — "xác suất rời việc giảm tối đa 50%, không bao giờ bằng 0" thay cho câu mơ hồ hiện tại "xác suất rời việc giảm".
- Thêm `BR` mới: `BR-02X | Trần Profit-Sharing | ProfitSharingRate ≤ 15% lợi nhuận phân phối được của Store | Chặn lưu cấu hình vượt trần, không cho vượt bằng cách chia nhiều chính sách nhỏ cộng lại`.
- `US-044 AC` nên thêm dòng tham chiếu công thức giảm-50%-tối-đa để Tester viết test case định lượng được (ví dụ: nhân viên có Profit-Sharing 15% nhận offer lương +20% từ đối thủ → xác suất chấp nhận = 50% của baseline, không phải 0%).

---

## 3. X-06 — Thứ tự ưu tiên gia hạn mặt bằng vs đấu giá công bằng

**Vấn đề.** `BR-016` (đấu giá: giá cao nhất thắng) và `US-043` (quyền ưu tiên gia hạn của người thuê cũ) có thể xung đột về thứ tự: nếu người thuê cũ biết giá thắng đấu giá rồi mới quyết định khớp, họ có lợi thế thông tin không công bằng so với người trả giá khác (người trả giá khác phải cam kết mà không biết đối thủ sẽ làm gì).

**QUYẾT ĐỊNH TRỌNG TÀI:** Thứ tự xử lý cố định theo 3 bước, không có bước nào đảo được:
1. **T-30 ngày game** (còn 30 ngày tới hết hạn hợp đồng hiện tại): người thuê cũ phải **đăng ký ý định sử dụng quyền ưu tiên gia hạn** (`RenewalIntentDeclared`, có/không, không đổi được sau khi khóa). Nếu không đăng ký trong cửa sổ 7 ngày game kể từ khi nhận thông báo T-30, quyền ưu tiên **mất vĩnh viễn** cho kỳ đấu giá này.
2. **Đấu giá công khai mở** cho mọi người chơi khác (kể cả người thuê cũ nếu muốn, nhưng vị thế ưu tiên của họ không phụ thuộc hành vi đấu giá của họ ở bước này — họ không cần tham gia đấu giá để giữ quyền).
3. **Khi đấu giá kết thúc**, nếu người thuê cũ đã đăng ký ý định ở bước 1: họ có quyền khớp giá thắng cuối cùng trong vòng 24 giờ game để giữ mặt bằng; nếu không khớp (hoặc không đăng ký), mặt bằng về tay người thắng đấu giá.

**Lý do.** Đây chính là cơ chế "quyền ưu tiên mua lại chót" (right of first refusal) chuẩn trong thực tế cho thuê thương mại: nó bảo vệ người thuê cũ (giá trị học tập: ổn định vị trí kinh doanh có giá trị, không bị thâu tóm chỉ vì tới hạn hợp đồng), nhưng không cho họ lợi thế thông tin tuyệt đối trước — việc đăng ký ý định diễn ra **trước** khi biết giá thắng, nên các bên khác đấu giá biết trước là có khả năng bị "vượt mặt" ở bước 3 và định giá phần bù rủi ro đó vào giá họ trả — đây chính là hành vi thị trường thật (người trả giá cho bất động sản có bên thuê hiện hữu luôn chiết khấu một phần vì rủi ro bị right-of-first-refusal chặn). Khóa đăng ký ý định không đổi được chặn việc "chờ xem giá rồi mới quyết" mà X-06 lo ngại.

**Tác động lên backlog.**
- `US-041` (Đấu giá mặt bằng khi hợp đồng cũ hết hạn): viết lại **AC1** theo đúng 3 bước trên, thêm trạng thái `RenewalIntentDeclared{Yes/No, declaredAtTick, lockedAtTick}`.
- `US-043` (Chống thâu tóm): bổ sung AC mô tả cửa sổ 7 ngày đăng ký và hậu quả mất quyền nếu không đăng ký đúng hạn.
- `BR-016`: bổ sung câu "Người thuê cũ có quyền khớp giá thắng cuối cùng trong 24 giờ game nếu đã đăng ký `RenewalIntentDeclared=Yes` trước khi đấu giá mở; không đăng ký = không có quyền ưu tiên cho kỳ này."
- Data Dictionary: thêm trường `RenewalIntentDeclared` vào thực thể `Lease`/`LeaseAuction`.
- Cần Tech Lead xác nhận tính khả thi của việc khóa trạng thái "ý định" không cho sửa qua client — đúng như yêu cầu REQ cũ của BA đã gửi.

---

## 4. X-07 — Phân rã nguyên nhân Post-Mortem nhiều tác nhân

**Vấn đề.** Khi một thất bại do cả AI Director (biến cố ngoại sinh) và người chơi khác (hành động đối thủ) cùng gây ra trong cùng kỳ, Post-Mortem (`US-068`, Epic E-13 phần 3b) cần tách được đóng góp từng nguồn, không chọn tùy ý "nguồn nổi bật nhất".

**QUYẾT ĐỊNH TRỌNG TÀI: CHỐT áp dụng mô hình phân rã N1–N4 đã có sẵn trong `02_learning_design_spec.md` §19.2, không cần tự đề xuất công thức mới.** Mô hình đã định nghĩa rõ:
- **N1 — Hành động của chủ thể khác** (đối thủ hạ giá, mở quán mới, săn người, thâu tóm mặt bằng, review xấu) — nguồn từ `competitor_action_observed` (T-27) + mô hình phân bổ nhu cầu.
- **N2 — Điều kiện thị trường chung** (mùa, thời tiết, lịch học thuật, TAM khu phố) — nguồn từ `exogenous_event` (T-15). **Đây chính là nơi tác động của AI Director rơi vào** khi AI Director kích hoạt một biến cố vĩ mô/thị trường (không phải hành động của một người chơi cụ thể).
- **N3 — Quyết định của chính người chơi** — duy nhất nguồn "có kiểm soát được".
- **N4 — Không giải thích được** (phần dư của mô hình) — với luật trình bày bắt buộc: nếu N4 > 15%, Post-Mortem phải nói rõ "mô hình không giải thích được phần này" thay vì gán cho N1/N2/N3 một cách tùy ý.

Khi AI Director tạo ra một biến cố được một người chơi khác **chủ động lợi dụng** (ví dụ AI Director phát sinh khủng hoảng nguyên liệu, và một đối thủ nhân cơ hội đó hạ giá thâu tóm khách), tách thành 2 dòng riêng: phần "khủng hoảng nguyên liệu" vào N2 (ngoại sinh, AI Director), phần "đối thủ chủ động hạ giá nhân lúc đó" vào N1 (hành động chủ thể khác) — Simulation Core đo riêng từng `demand_attribution_snapshot` (T-28) theo đúng cơ chế đã có, không cần một mô hình Shapley mới.

**Lý do.** Giảng viên đã giải quyết bài toán này ở tầm sâu hơn những gì X-07 đặt ra ban đầu — N1-N4 không chỉ tách AI Director khỏi người chơi, mà còn tách luôn cả quyết định của chính người chơi (N3) và phần không giải thích được (N4), với một ví dụ số đầy đủ (§19.2, −966 ly phân rã 64,3%/21,7%/9,6%/4,3%) và một luật minh bạch hóa khi mô hình không đủ tin cậy (ngưỡng N4>15%). Đề xuất "chọn nguồn ≥60%" ban đầu của BA ở v0.3 bị **loại bỏ** vì kém chính xác hơn và có rủi ro dạy sai (gán toàn bộ nguyên nhân cho một nguồn khi thực tế là tổ hợp).

**Tác động lên backlog.**
- `US-068` (mở rộng PM-Tương tác cho chủ nhà/NCC là người chơi khác): cần viết lại AC để tham chiếu trực tiếp `U-23` (Bảng phân rã nguyên nhân phần 3b) và `T-28` thay vì mô tả chung "giải phẫu nguyên nhân" — removes ambiguity.
- `US-017` (Post-Mortem Analyzer chuẩn 6 phần) AC2: bổ sung câu "khi biến cố có ≥2 nguồn đóng góp, báo cáo dùng đúng khung N1–N4 của `02_learning_design_spec.md` §19.2, không gộp N1/N2 thành một dòng 'bên ngoài' chung."
- Rút REQ-LECT-02 khỏi "chờ xác nhận" — đã xác nhận đủ qua §19.2, chỉ còn REQ-TL mới: Tech Lead cần xác nhận Simulation Core sinh `demand_attribution_snapshot` (T-28) phân biệt được N1 (hành động một `actor_id` cụ thể là người chơi) với N2 (biến cố do AI Director không gắn `actor_id` người chơi) ngay trong cùng kỳ — đây là điều kiện kỹ thuật tiên quyết, không phải điều kiện công thức.

---

## 5. X-10 — Dịch máy cho UGC xuyên locale trong hợp đồng

**Vấn đề.** Khi 2 người chơi dùng locale khác nhau giao dịch cùng một hợp đồng, phần UGC tự do nhập (điều khoản đặc biệt) hiển thị nguyên văn — có rủi ro hiểu nhầm giữa 2 bên nói 2 ngôn ngữ khác nhau.

**QUYẾT ĐỊNH TRỌNG TÀI:** Không tìm thấy đề xuất trực tiếp của Giảng viên cho tình huống UGC-hợp-đồng-xuyên-locale cụ thể này trong `02_learning_design_spec.md` v0.3 (Mục 26 của tài liệu đó chỉ xử lý nội dung sư phạm hệ thống, không xử lý UGC giữa người chơi). Vì vậy BA tự quyết theo đúng đề xuất đã nêu ở v0.3, **chốt là Could-have cho MVP**: hiển thị UGC nguyên văn (bản ràng buộc duy nhất) kèm nút tùy chọn "Dịch tham khảo (không ràng buộc pháp lý)" chạy dịch máy phía client/gateway, không đi qua Simulation Core (tránh vi phạm `CP0005` — cấm chuỗi không-ASCII trong API công khai của `CapitalPulse.Sim`). Lý do xếp Could-have, không Must: độ phức tạp kỹ thuật (tích hợp dịch máy, không phải domain logic) không tỷ lệ với giá trị học tập — bài học chính của Contract Engine là đọc hiểu điều khoản và phát hiện bẫy, không phải dịch thuật; nếu thiếu thời gian, cắt bỏ không làm hỏng mục tiêu sư phạm cốt lõi.

**Lý do.** Giữ nguyên tắc "bản gốc luôn ràng buộc, dịch chỉ tham khảo" bảo vệ tính công bằng hợp đồng (không ai có thể khiếu nại "tôi hiểu sai vì bản dịch sai" để hủy nghĩa vụ) đồng thời giảm rủi ro hiểu nhầm thực sự. Đặt nó ở tầng Presentation/Gateway (không phải Simulation Core) giữ đúng ràng buộc kiến trúc đã có của Tech Lead (`CP0005`, "Simulation Core không chứa chuỗi gốc một ngôn ngữ").

**Tác động lên backlog.**
- `US-026` (Soạn hợp đồng từ mẫu): thêm **AC3 (Could)** — Given trường UGC tự do nhập trong hợp đồng, When người xem có locale khác với locale người soạn, Then nút "Dịch tham khảo" xuất hiện cạnh trường đó, kèm nhãn "không ràng buộc pháp lý" dịch đúng locale người xem.
- Scope Map §2.3: thêm 1 dòng "Dịch tham khảo UGC hợp đồng xuyên locale — **Could, hoãn nếu thiếu thời gian**".
- Vẫn cần chủ dự án xác nhận mức đầu tư cho dịch máy có xứng đáng không (ngân sách tích hợp dịch vụ bên thứ ba) — đây là quyết định ngân sách vượt quyền trọng tài của BA, chuyển sang Mục 9.

---

## 6. Q-01 của Economist — AR/AP có kỳ hạn thật hay chỉ là độ trễ tiền mặt?

**Vấn đề.** `01_economic_model_spec.md` §Q-01 ghi rõ: "Quyết định này thuộc kiến trúc mô phỏng của Tech Lead — nếu chỉ là độ trễ, toàn bộ Mục 5 và 7.3 của tài liệu [Economic Model] chỉ là trình diễn, không phải mô phỏng." Đây ảnh hưởng trực tiếp tới ~10 user story của BA về công nợ (US-006, US-009..015, US-019..022, US-038..039).

**QUYẾT ĐỊNH TRỌNG TÀI: Đọc `04_technical_architecture_spec.md` cho thấy Tech Lead đã quyết định ngầm — và BA CHỐT công khai hóa quyết định đó: AR/AP là thực thể có kỳ hạn thật, không phải độ trễ tiền mặt trình diễn.** Bằng chứng kỹ thuật cụ thể:
- `M-15 PayableSystem` và `M-16 ReceivableSystem` (04, §Module Catalog) theo dõi `Payable[]`/`CollectionIntent` với `DPO`/`DSO` thực tính từ ngày phát sinh tới ngày đến hạn, có `PayableOverdue` khi trễ — không phải một con số trễ cố định gắn vào giao dịch.
- `AppSale` record (04 §6, dòng ~1569) có trường `SettlementDays` là **tham số hợp đồng** (`SupplyAgreement`/kênh App), không hard-code — đúng tinh thần "công nợ có kỳ hạn thỏa thuận được" mà Economic Model Mục 5/7.3 giả định.
- Bút toán ghi rõ "Tạo khoản phải thu có ngày đáo hạn → nguồn của DSO. KHÔNG ghi thêm bút toán: AR đã nằm ở Bút toán 1. Đây chỉ là lịch thu tiền" (04, dòng 1641-1642) — AR được ghi nhận đầy đủ giá trị ngay khi phát sinh (đúng accrual accounting), và "lịch thu tiền" là một tiến trình riêng theo dõi theo ngày — chính xác là "kỳ hạn thật" không phải chỉ độ trễ cash.
- Read-model có `PayablesRM{aging, ngày đến hạn}` và `ReceivablesRM{aging theo kênh, ngày đối soát}` — khái niệm "aging" chỉ có ý nghĩa khi AR/AP là thực thể sống theo thời gian, không phải một hằng số độ trễ.

**Lý do.** Không có mâu thuẫn thật giữa 2 tài liệu — Economist đặt câu hỏi đúng lúc viết v0.2/v0.3 vì chưa đọc kỹ `04`; `04` đã trả lời bằng kiến trúc cụ thể trước khi câu hỏi được nêu công khai ở Vòng 2. Vai trò trọng tài của BA ở đây là xác nhận chính thức để câu hỏi không còn treo, và đảm bảo AC của các US liên quan phản ánh đúng ("có ngày đáo hạn cụ thể, DSO/DPO tính được, có trạng thái overdue") thay vì diễn đạt mơ hồ "độ trễ".

**Tác động lên backlog — các US cần sửa AC:**
- `US-006` (chọn NCC & đàm phán DPO): AC hiện tại đã đúng tinh thần (DPO là điều khoản hợp đồng) — không cần sửa, nhưng thêm chú thích liên kết `M-15`.
- `US-009` (đối soát két): không liên quan AR/AP trực tiếp — không sửa.
- `US-010` (FIFO/hao hụt): không liên quan — không sửa.
- `US-011` (Đơn App & công nợ): **AC2 cần sửa rõ** — hiện ghi "khoản AR tương ứng được thu về đúng ngày, không sớm không muộn" — cần bổ sung: "trạng thái `ArBalance` hiển thị `aging` theo ngày thực tế trước khi thu, không chỉ hiện kết quả cuối" để khớp `ReceivablesRM`.
- `US-012..015` (Báo cáo 4 cấp): AC cần thêm yêu cầu hiển thị AR/AP theo đúng cấu trúc `PayablesRM`/`ReceivablesRM` có aging, không chỉ số dư cuối kỳ.
- `US-019` (vay ngân hàng, amortization): không phải AR/AP nhưng cùng nguyên lý kỳ hạn thật — không cần sửa, đã đúng.
- `US-020..022` (Illiquidity/Default/Liquidation): **AC cần bổ sung** điều kiện kích hoạt dựa trên `PayableOverdue` thật (từ M-15) — hiện AC chỉ nói "có khoản đến hạn" một cách chung; cần nêu rõ nguồn dữ liệu là hàng đợi `Payable[]` quá hạn theo `DPO` đã ký, không phải một biến cờ trừu tượng.
- `US-038..039` (P2P Lending & vỡ nợ): AC đã giả định lịch trả nợ có hạn thật — khớp, không cần sửa.
- Data Dictionary: xác nhận `Payable`/`Receivable` là thực thể độc lập (không phải field phụ trên `Transaction`) — ghi rõ trong Data Dictionary §7 (hiện đã có nhưng cần liên kết rõ với `PayableOverdue`/`DPO`/`DSO` làm field dẫn xuất, không phải field lưu trữ).

---

## 7. Yêu cầu từ Tech Lead — CostBehavior cho 3 account FX mới

**Vấn đề.** `04_technical_architecture_spec.md` §14 (dòng ~2342) đã tạo 3 account FX mới ngoài enum `AccountCode` liệt kê ở §6.1: `RealizedFxGainLoss` (vào P&L, ảnh hưởng dòng tiền), `UnrealizedFxGainLoss` (vào P&L, **không** ảnh hưởng dòng tiền, `IsCashAccount=false`), `TranslationAdjustmentOci` (vào vốn chủ sở hữu, giai đoạn hợp nhất đa công ty con). Economist chưa xác nhận `CostBehavior` (Variable/Fixed/NotApplicable) cho 3 account này trong `01_economic_model_spec.md` v0.3 — mục này không xuất hiện trong bảng phân loại biến phí/định phí mà Economist "phải xác nhận từng dòng" theo chú thích của Tech Lead (04, dòng 1464).

**QUYẾT ĐỊNH TRỌNG TÀI:** Chưa có quyết định của Economist để xác nhận — đây **không phải xung đột đã giải quyết**, mà là một lỗ hổng cần đóng trước M4 (khi Epic E-30 Nhập khẩu & landed cost đi vào vận hành thật). BA xác nhận **BR mới cần thêm** để buộc tường minh quyết định này, với đề xuất tạm: cả 3 account đều `CostBehavior = NotApplicable` — lãi/lỗ tỷ giá là khoản mục tài chính phi hoạt động (non-operating), không nên trộn vào Contribution Margin hay Break-Even Point (CM/BEP đo hiệu quả vận hành cốt lõi — giá bán, giá vốn hàng, biến phí/định phí vận hành — không phải rủi ro tài chính vĩ mô mà người chơi không kiểm soát trực tiếp ở từng đơn bán). Việc này nhất quán với chính nguyên tắc Tech Lead đã nêu ở §14.3: "mỗi loại một AccountCode riêng để KpiEngine không trộn lẫn."

**Lý do.** Nếu để `CostBehavior` không xác định (`NotApplicable` theo mặc định enum = 0), `KpiEngine` tự động loại các account này khỏi cả CM và Total Fixed Cost — đúng ý định ban đầu của Tech Lead khi tách riêng FX G/L khỏi COGS. Gán nhầm `Variable` sẽ làm CM mỗi đơn hàng dao động theo tỷ giá dù đơn hàng đó không phải giao dịch ngoại tệ — sai bản chất; gán `Fixed` sẽ làm BEP bị méo bởi biến động tỷ giá không liên tục. `NotApplicable` là lựa chọn an toàn và đúng chuẩn kế toán (below-the-line item).

**Tác động lên backlog.**
- Thêm `BR` mới: `BR-02Y | Phân loại CostBehavior cho tài khoản FX | RealizedFxGainLoss, UnrealizedFxGainLoss, TranslationAdjustmentOci đều có CostBehavior = NotApplicable | KpiEngine loại 3 account này khỏi công thức CM và Total Fixed Cost; chỉ xuất hiện riêng ở dòng "Lãi/lỗ tỷ giá" của P&L và Quarterly CF`.
- `US-030` (bổ sung Data Dictionary §30 Epic E-30 Nhập khẩu): cần một AC xác nhận báo cáo P&L tháng (US-014) hiển thị dòng FX G/L tách biệt, không gộp vào CM.
- **Việc này vẫn cần Chuyên gia Kinh tế xác nhận chính thức** (không phải BA tự quyết được số liệu kinh tế cuối cùng) — ghi vào REQ-ECO-06 mới: "Xác nhận CostBehavior=NotApplicable cho 3 account FX, hoặc đề xuất khác kèm lý do kế toán quản trị."

---

## 8. Rà soát lại Decision Log DEC-010..035 — va chạm liên-brief chưa xử lý

Rà soát từng DEC đối chiếu 3 brief (00a Thế giới online, 00b Đa tiền tệ, 00c Ngôn ngữ) cho các trường hợp một thực thể có thể đồng thời thuộc nhiều vai trò/brief:

**8.1. Một `Company` vừa là ARC-01 (chủ quán) vừa là ARC-04 (nhà cung cấp/bếp trung tâm) — tiền tệ chức năng dùng chung hay riêng?**

`DEC-023` quy định "tiền tệ chức năng không thể đổi sau giao dịch đầu tiên" — nhưng DEC-023 được viết cho **1 company = 1 tiền tệ chức năng**, chưa xử lý trường hợp 1 người chơi sở hữu 2 `Company` pháp lý riêng biệt (một quán ARC-01 ở Việt Nam, một bếp trung tâm ARC-04 cũng ở Việt Nam hoặc ở Nhật để tận dụng chi phí) giao dịch nội bộ với nhau.

**QUYẾT ĐỊNH TRỌNG TÀI bổ sung:** Mỗi `Company` (bao gồm company đóng vai trò ARC-04 bếp trung tâm) có đúng 1 tiền tệ chức năng riêng theo `Country` đăng ký của chính nó, **độc lập hoàn toàn** với các `Company` khác cùng người chơi sở hữu — không có khái niệm "tiền tệ chức năng dùng chung giữa các company của 1 người chơi". Giao dịch giữa quán (ARC-01) và bếp trung tâm (ARC-04) do cùng người chơi sở hữu vẫn phải đi qua `SupplyAgreement` thật, ghi nhận bằng tỷ giá tại ngày giao dịch như giao dịch giữa 2 bên độc lập — đây chính là cơ chế "chuyển giá nội bộ" (transfer pricing) mà US-065 (REQ-ECO-05) đã đề cập, không phải một ngoại lệ mới.

**Lý do.** Nếu cho phép "dùng chung" tiền tệ chức năng giữa các company của cùng 1 người chơi, sẽ mở lỗ hổng: người chơi có thể chọn tiền tệ có lợi nhất rồi áp đặt lên company khác, phá vỡ tính độc lập pháp lý từng company (đã là nguyên tắc nền của toàn bộ Data Dictionary — mỗi `Company` có `ledger` riêng). Giữ độc lập hoàn toàn cũng tạo thêm bài học thật: một người chơi vận hành đa công ty xuyên biên giới phải tự quản lý rủi ro tỷ giá nội bộ giữa các thực thể của chính mình — đúng tình huống thật của doanh nghiệp đa quốc gia.

**Tác động lên backlog.** Thêm `DEC-041` (xem Mục 10). Data Dictionary: xác nhận `Company.functionalCurrency` không có trường "sharedWith"/"parentCompanyId" chi phối tiền tệ. `US-030` (landed cost) và `US-065` (chuyển giá nội bộ, nếu được viết) cần AC xác nhận giao dịch giữa 2 company cùng chủ vẫn tạo `FxConversion` nếu khác tiền tệ chức năng.

**8.2. Một người chơi vừa là ARC-02 (nhà đầu tư) của công ty A vừa là ARC-01 (chủ quán) của công ty B tự thuê mặt bằng của công ty A — xung đột lợi ích (self-dealing) có bị theo dõi không?**

Đây là một va chạm liên-ARC chưa được DEC nào xử lý. `Trust Score`/`Credit Score` (Epic E-25) theo dõi uy tín nhưng không có cơ chế phát hiện giao dịch giữa các vị thế của cùng 1 người chơi thực (cùng `playerId` nhưng khác `companyId`/vai trò).

**QUYẾT ĐỊNH TRỌNG TÀI bổ sung:** Ở MVP, **không xây dựng cơ chế phát hiện self-dealing** (chặn hoặc cảnh báo giao dịch giữa các vị thế của cùng 1 `playerId`) — đây là tính năng chống lạm dụng nâng cao, không chặn core loop và không có trong brief gốc nào. Ghi nhận là **Won't (MVP)**, nhưng flag rủi ro: nếu `AntiCheatSentinel` (Tech Lead sở hữu) phát hiện mẫu bất thường qua các chỉ số khác (ví dụ giá thuê thấp bất thường lặp lại giữa 2 company cùng IP/device fingerprint), xử lý theo quy trình chống gian lận chung, không cần business rule riêng cho self-dealing.

**Lý do.** Phạm vi MVP đã rất lớn (70 user story); một cơ chế phát hiện self-dealing đòi hỏi theo dõi quan hệ sở hữu đa cấp giữa playerId và nhiều companyId — độ phức tạp không tương xứng với giá trị học tập ở MVP (bài học về xung đột lợi ích có thể dạy tốt hơn qua kịch bản AI Director có chủ đích, không cần cơ chế hệ thống chặn tự động).

**Tác động lên backlog.** Không thêm US mới; ghi vào Mục 2 Scope Map (Won't) một dòng "Phát hiện self-dealing đa vị thế cùng người chơi — Won't (MVP), xem xét M6+".

---

## 9. VẤN ĐỀ VƯỢT QUYỀN TRỌNG TÀI CỦA BA — ĐẨY LÊN CHỦ DỰ ÁN

1. **X-09** (Nhượng quyền có bị tính là "mở chi nhánh thứ 2" theo BR-006 không) — đã được đề xuất hướng giải quyết ở v0.3 (2 company pháp lý riêng, không bị chặn, nhưng franchisor phải tự vượt mốc 180 ngày trước) nhưng **đụng trực tiếp tinh thần "Giai đoạn Thử thách Sinh tồn Tối thiểu"** của kịch bản gốc — một nguyên tắc thiết kế cốt lõi, không phải chi tiết nghiệp vụ. BA không tự quyết thay đổi tinh thần kịch bản gốc; cần chủ dự án xác nhận.
2. **X-10 (phần ngân sách)** — tích hợp dịch máy thật (không phải chỉ thiết kế luồng) đòi hỏi ngân sách dịch vụ bên thứ ba hoặc chi phí phát triển riêng — quyết định đầu tư nằm ngoài phạm vi backlog/scope mà BA sở hữu.
3. **X-01 phần mở rộng** — việc BA giữ nguyên BR-006 nhưng thêm `ExpansionFund` là một thỏa hiệp kỹ thuật trong phạm vi BA; nhưng nếu chủ dự án có ý định khác về triết lý "vốn kiên nhẫn" cho nhà đầu tư (ví dụ cho phép rút vốn sớm có phạt), cần xác nhận riêng vì ảnh hưởng tới tuyên bố giá trị ARC-02 toàn bộ sản phẩm.

---

## 10. DECISION LOG BỔ SUNG VÒNG 2 (DEC-040..)

| Mã | Quyết định | Lý do | Người đề xuất ban đầu |
| :--- | :--- | :--- | :--- |
| DEC-040 | Giữ nguyên BR-006 (khóa chi nhánh 180 ngày); vốn góp ARC-02 trong giai đoạn khóa định tuyến vào `ExpansionFund` riêng, giải ngân tự động khi hết khóa | Giữ tinh thần sinh tồn tối thiểu của kịch bản gốc nhưng không làm mất giá trị gameplay của nhà đầu tư — tiền "chờ sẵn" thay vì biến mất | BA (X-01, v0.3) |
| DEC-041 | Trần `ProfitSharingRate ≤ 15%`; xác suất rời việc giảm tối đa 50% so với baseline theo công thức tuyến tính, không bao giờ về 0% | Giữ Profit-Sharing có ý nghĩa thật nhưng không triệt tiêu cơ chế cạnh tranh săn đầu người của kịch bản gốc §7.3.2 | BA (X-04, v0.3) — chờ Chuyên gia Kinh tế xác nhận số liệu |
| DEC-042 | Thứ tự xử lý đấu giá mặt bằng: đăng ký ý định ưu tiên gia hạn TRƯỚC khi đấu giá mở (khóa, không đổi được) → đấu giá công khai → người thuê cũ khớp giá thắng cuối trong 24h nếu đã đăng ký | Loại bỏ lợi thế thông tin "chờ xem giá rồi mới quyết" mà vẫn giữ quyền ưu tiên có thật cho người thuê cũ | BA (X-06, v0.3) |
| DEC-043 | Áp dụng khung phân rã N1–N4 (02_learning_design_spec.md §19.2) cho mọi Post-Mortem có ≥2 nguồn đóng góp, bao gồm trường hợp AI Director + người chơi khác cùng kỳ; AI Director rơi vào N2 (điều kiện ngoại sinh), hành động người chơi khác rơi vào N1 | Giảng viên đã có mô hình chính xác hơn đề xuất tạm ban đầu của BA (chọn nguồn ≥60%); không cần công thức mới | Giảng viên (02, §19.2) — BA chốt áp dụng |
| DEC-044 | UGC trong hợp đồng xuyên locale: hiển thị nguyên văn (ràng buộc) + nút "Dịch tham khảo, không ràng buộc pháp lý" chạy ở tầng Presentation/Gateway, xếp Could-have MVP | Giữ công bằng hợp đồng, độ phức tạp kỹ thuật không tỷ lệ giá trị học tập cốt lõi của Contract Engine | BA (X-10, v0.3) |
| DEC-045 | Xác nhận công khai: AR/AP là thực thể có kỳ hạn thật (ngày đáo hạn, aging, overdue state) theo kiến trúc M-15/M-16 đã có, không phải độ trễ tiền mặt trình diễn | Trả lời Q-01 của Economist bằng bằng chứng kiến trúc đã tồn tại trong 04_technical_architecture_spec.md, đóng câu hỏi treo | Chuyên gia Kinh tế (Q-01) — BA xác nhận dựa trên kiến trúc Tech Lead |
| DEC-046 | Thêm BR mới: 3 account FX (`RealizedFxGainLoss`, `UnrealizedFxGainLoss`, `TranslationAdjustmentOci`) đều có `CostBehavior = NotApplicable`, loại khỏi công thức CM/BEP | Tránh lãi/lỗ tỷ giá (khoản mục phi hoạt động) làm méo chỉ số hiệu quả vận hành cốt lõi | BA, chờ Chuyên gia Kinh tế xác nhận chính thức (REQ-ECO-06) |
| DEC-047 | Mỗi `Company` có tiền tệ chức năng độc lập hoàn toàn theo `Country` của chính nó, kể cả khi 2 company (ARC-01 và ARC-04 bếp trung tâm) cùng 1 người chơi sở hữu; giao dịch nội bộ giữa chúng vẫn qua `SupplyAgreement` thật, có `FxConversion` nếu khác tiền tệ | Giữ tính độc lập pháp lý từng company, tránh lỗ hổng chọn tiền tệ có lợi áp đặt lên company khác; tạo bài học thật về quản trị rủi ro tỷ giá nội bộ đa công ty | BA (rà soát DEC-023 liên-brief) |
| DEC-048 | Phát hiện self-dealing giữa các vị thế (ARC) khác nhau của cùng 1 người chơi — Won't (MVP) | Độ phức tạp không tương xứng giá trị học tập ở MVP; xử lý qua AntiCheatSentinel chung nếu phát hiện qua tín hiệu khác | BA (rà soát liên-ARC) |

---

## 11. PHỤ LỤC A — BẢN VIẾT LẠI ACCEPTANCE CRITERIA (Given/When/Then đầy đủ)

> Phần này viết sẵn text AC để bước hợp nhất backlog chỉ cần copy vào `03_functional_spec_backlog.md`, tránh Tech Lead/Tester phải tự diễn giải lại quyết định trọng tài thành điều kiện kiểm thử được.

**US-033 — bổ sung AC3 (liên kết DEC-040):**
Given công ty của tôi đang trong 180 ngày game đầu kể từ `openedAtTick` của `Store` đầu tiên, When một nhà đầu tư mở màn xem bản gọi vốn của tôi, Then hệ thống hiển thị banner không thể tắt vĩnh viễn "Giai đoạn Sinh tồn Tối thiểu — vốn góp vào Quỹ Mở rộng (ExpansionFund), giải ngân tự động vào ngày {180 − soNgayDaTrai}" phía trên nút "Đề xuất góp vốn", và nhà đầu tư phải tick xác nhận đã đọc trước khi gửi đề xuất.

**US-035 — bổ sung AC3 (liên kết DEC-040):**
Given hợp đồng góp vốn được ký trong giai đoạn khóa 180 ngày, When `ShareTransaction` được tạo, Then toàn bộ số tiền góp vốn được ghi vào `ExpansionFund.balance` (sub-ledger riêng, `lockedUntilTick = openedAtTick + 259200 tick`), không cộng vào `CashOperating` của công ty; Cap Table vẫn cập nhật tỷ lệ sở hữu ngay (không trì hoãn quyền cổ phần, chỉ trì hoãn quyền sử dụng tiền).

**US-067 — sửa AC1 (liên kết DEC-041):**
Given tôi đang thiết lập chính sách Profit-Sharing cho một nhân viên chủ chốt, When tôi nhập `ProfitSharingRate` lớn hơn 15%, Then hệ thống chặn lưu và hiển thị "Vượt trần Profit-Sharing (15% lợi nhuận phân phối được của Store)" kèm giá trị tối đa hợp lệ; không cho vượt trần bằng cách cộng nhiều chính sách nhỏ cho cùng 1 nhân viên.

**US-067 — sửa AC2 (liên kết DEC-041):**
Given nhân viên có `ProfitSharingRate = r` (0 ≤ r ≤ 15%) nhận một `JobOffer` từ đối thủ với lương cao hơn X%, When hệ thống tính xác suất chấp nhận offer, Then `P(rời việc) = P_baseline(X%) × (1 − 0.5 × r/15%)` — tại r=15%, xác suất giảm đúng 50% so với baseline không có Profit-Sharing; tại r=0%, không có giảm; xác suất không bao giờ bằng 0 ở bất kỳ r nào.

**US-041 — sửa AC1 (liên kết DEC-042):**
Given hợp đồng thuê hiện tại còn đúng 30 ngày game và có điều khoản quyền ưu tiên gia hạn, When ngưỡng 30 ngày đạt, Then hệ thống gửi thông báo cho người thuê hiện tại kèm cửa sổ 7 ngày game để xác nhận `RenewalIntentDeclared = Yes/No`; sau 7 ngày không phản hồi, hệ thống tự ghi `RenewalIntentDeclared = No` và khóa trường này (immutable) cho kỳ đấu giá hiện tại.

**US-041 — thêm AC3 (liên kết DEC-042):**
Given đấu giá công khai đã kết thúc với giá thắng P_win, When hệ thống xử lý kết quả, Then nếu `RenewalIntentDeclared = Yes` của người thuê cũ, họ nhận được một cửa sổ 24 giờ game để khớp đúng P_win (không có chiết khấu); nếu khớp, họ giữ mặt bằng và người thắng đấu giá được hoàn lại toàn bộ tiền đặt cọc đấu giá; nếu không khớp hoặc `RenewalIntentDeclared = No`, mặt bằng chuyển cho người thắng đấu giá theo đúng BR-016.

**US-011 — sửa AC2 (liên kết DEC-045):**
Given một đơn App có `SettlementDays = 12` theo hợp đồng kênh, When đơn hoàn tất, Then hệ thống tạo `Receivable{dueAtTick = orderTick + 12×ticksPerDay, status = Open}` hiển thị trong `ReceivablesRM` với `aging` tính theo số ngày đã trôi qua kể từ `orderTick`; khi `currentTick ≥ dueAtTick` và chưa thu, `status` chuyển `Overdue` và được gắn cờ cho AI Director; khi thu tiền đúng hạn, `status` chuyển `Collected`, không có trạng thái trung gian "đã thu nhưng chưa cập nhật AR".

**US-020/US-021 — bổ sung điều kiện kích hoạt rõ nguồn dữ liệu (liên kết DEC-045):**
Given hàng đợi `Payable[]` của công ty có ít nhất 1 khoản với `status = Overdue` (sinh từ `PayableSystem`/M-15 theo đúng `DPO` đã ký, không phải một cờ trừu tượng) và `CashBalance = 0`, When hệ thống kiểm tra mỗi tick, Then trạng thái `Illiquidity` được công bố kèm danh sách chính xác các `Payable` quá hạn gây ra nó (drill-down được).

**US-026 — thêm AC3 Could (liên kết DEC-044):**
Given một trường UGC tự do nhập trong hợp đồng (ví dụ điều khoản đặc biệt), When người xem hợp đồng có `LocaleCode` khác với người soạn, Then nút "Dịch tham khảo (không ràng buộc pháp lý)" xuất hiện cạnh trường đó; khi bấm, bản dịch máy hiển thị bên dưới bản gốc, không thay thế bản gốc, và bản gốc luôn là bản dùng để xác định nghĩa vụ hợp đồng khi có tranh chấp (`Dispute`).

## 12. PHỤ LỤC B — DANH SÁCH BR MỚI CẦN THÊM VÀO MỤC 5 CỦA BACKLOG

| Mã tạm | Tên | Nội dung | Cách thực thi | Liên kết DEC |
| :--- | :--- | :--- | :--- | :--- |
| BR-028 | Định tuyến vốn góp trong giai đoạn khóa | Vốn góp cổ phần ký trong 180 ngày đầu kể từ khi mở `Store` đầu tiên định tuyến vào `ExpansionFund`, không vào `CashOperating` | Chặn ghi nhận ngược lại; `ExpansionFund` giải ngân tự động đúng tick hết khóa | DEC-040 |
| BR-029 | Trần Profit-Sharing | `ProfitSharingRate ≤ 15%` lợi nhuận phân phối được của 1 `Store`, tính tổng mọi chính sách của cùng 1 nhân viên | Chặn lưu khi vượt trần, kể cả cộng dồn nhiều chính sách nhỏ | DEC-041 |
| BR-030 | Thứ tự quyền ưu tiên gia hạn mặt bằng | Đăng ký ý định trước khi đấu giá mở, khóa không đổi; khớp giá thắng cuối cùng trong 24h sau đấu giá | Validate thứ tự timestamp: `declaredAtTick < auctionOpenTick < auctionCloseTick < matchDeadlineTick` | DEC-042 |
| BR-031 | Khung phân rã nguyên nhân đa tác nhân | Mọi Post-Mortem có ≥2 nguồn đóng góp dùng đúng khung N1–N4 của `02_learning_design_spec.md` §19.2; N4 > 15% phải hiển thị cảnh báo "không giải thích được" | `demand_attribution_snapshot` (T-28) là nguồn dữ liệu duy nhất hợp lệ, không suy ngược từ client | DEC-043 |
| BR-032 | Dịch tham khảo UGC hợp đồng | UGC hợp đồng hiển thị nguyên văn là bản ràng buộc; dịch máy chỉ tham khảo, không ảnh hưởng `Dispute` | Thực hiện ở Presentation/Gateway, không qua Simulation Core (giữ nguyên `CP0005`) | DEC-044 |
| BR-033 | CostBehavior tài khoản FX | `RealizedFxGainLoss`, `UnrealizedFxGainLoss`, `TranslationAdjustmentOci` có `CostBehavior = NotApplicable` | `KpiEngine` loại 3 account khỏi công thức CM/BEP, hiển thị riêng ở dòng "Lãi/lỗ tỷ giá" | DEC-046 |
| BR-034 | Tiền tệ chức năng độc lập theo company | Mỗi `Company` có tiền tệ chức năng riêng theo `Country` của chính nó, không chia sẻ giữa các company cùng 1 `playerId` | Giao dịch nội bộ giữa 2 company cùng chủ vẫn tạo `FxConversion` nếu khác tiền tệ | DEC-047 |

---

*Hết tài liệu. 10 mục xung đột/câu hỏi đã được xử lý: 5 quyết định trọng tài trực tiếp (X-01, X-04, X-06, X-07, X-10), 1 xác nhận kiến trúc đã tồn tại (Q-01 Economist), 1 yêu cầu bổ sung BR chờ Economist (CostBehavior FX), 2 rà soát liên-brief bổ sung (tiền tệ chức năng đa company, self-dealing), 3 điểm vượt quyền trọng tài đẩy lên chủ dự án (Mục 9). Decision Log bổ sung DEC-040..048; BR mới đề xuất BR-028..034 (Phụ lục B) — áp dụng chính thức vào `03_functional_spec_backlog.md` ở bước hợp nhất.*
