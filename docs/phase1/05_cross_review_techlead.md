# CAPITAL PULSE 3D — CROSS-REVIEW TỪ GÓC NHÌN TECH LEAD (VÒNG 2)

| Trường | Giá trị |
| :--- | :--- |
| **Tài liệu** | Cross-Review Vòng 2 — Tech Lead đọc chéo Economist/Lecturer/BA |
| **Phiên bản** | v1.0 |
| **Chủ sở hữu** | Tech Lead |
| **Ngày** | 2026-11-18 |
| **Trạng thái** | Draft — Phase 1 Vòng 2 |
| **Tài liệu đọc chéo** | `01_economic_model_spec.md` v0.3, `02_learning_design_spec.md` v0.3, `03_functional_spec_backlog.md` v1.0 |
| **Tài liệu của chính Tech Lead** | `04_technical_architecture_spec.md` v0.3 — đã sửa trực tiếp Mục 0 và CHANGELOG v0.2 trong lượt này (xem Mục 4 dưới) |
| **Phạm vi** | Xác nhận khả thi kỹ thuật cho 2 quyết định treo của Economist (Q-01, CostBehavior FX), rà soát khớp US↔Module với BA, sửa đánh số mục nội bộ, bổ sung fallback i18n cho Lecturer, xác nhận rủi ro T-07, và liệt kê rủi ro kỹ thuật mới phát sinh từ đọc chéo. |

---

## 1. ECONOMIST Q-01 — AR/AP có kỳ hạn thật hay chỉ là độ trễ tiền mặt?

**Vấn đề.** `01_economic_model_spec.md` §13.1 (bảng "Câu hỏi cần Vòng 2") ghi: *"Q-01: AR/AP có là thực thể có kỳ hạn thật hay chỉ là độ trễ tiền mặt? — Quyết định này thuộc kiến trúc mô phỏng của Tech Lead."* Economist **chưa tự quyết** câu này ở tài liệu của họ — họ chủ động đẩy quyết định sang Tech Lead. Vì vậy phần dưới đây là **đề xuất của Tech Lead, đã khớp với code đã viết, chưa phải quyết định cuối cùng chờ ký** — nhưng mức độ "chưa phải quyết định cuối" ở đây thấp hơn bình thường, vì nó **đã được triển khai sẵn** trong kiến trúc hiện tại từ v0.1, không phải một phương án mới nghĩ ra cho cross-review này.

**Xác nhận/Quyết định kỹ thuật.** AR/AP **là thực thể có kỳ hạn thật**, không phải độ trễ tiền mặt trình diễn. Bằng chứng trong `04_technical_architecture_spec.md`:

* §6.3 (dòng 1569, 1641–1656): bút toán bán hàng qua App tạo `ReceivableSchedule` có `SettlementDays` thật (ví dụ 10 ngày), gắn `ledger.AttachReceivableSchedule(...)`; `ReceivableCollected` chỉ post khi `ReceivableSystem` (M-16) xác nhận đến hạn đối soát — không có chỗ nào "giả định độ trễ N ngày rồi tự động cộng tiền".
* §5.1 ERD (dòng 1026): entity có field `settlement_period_days` — là nguồn của DSO thật trong schema, không phải tham số ẩn.
* Module M-15 `PayableSystem`/M-16 `ReceivableSystem` (§4.1, dòng 626–627) có trách nhiệm riêng: theo dõi theo DPO/DSO, phát `PayableOverdue`, kích hoạt cắt công nợ khi trễ — đây là hành vi của một **sổ phụ (subledger) có kỳ hạn**, không phải một bộ đếm lùi đơn giản.
* §6.3 dòng 1667 mô tả chính xác hệ quả sư phạm mà Economist muốn: *"net_income tăng ngay tại tick bán, nhưng cash_balance chỉ tăng sau 14.400 tick — người chơi nhìn thấy P&L xanh trong khi két rỗng."* Hiệu ứng "lãi giả lỗ thật" chỉ dạy được nếu AR là một khoản phải thu có ngày đáo hạn xác định, có thể bị trễ, có thể bị xù nợ — không dạy được nếu chỉ là độ trễ cố định.

**Lý do.** Nếu AR/AP chỉ là độ trễ tiền mặt (ví dụ "doanh thu tick T, tiền về tick T+N không có entity gì khác"), toàn bộ Mục 5 và 7.3 của `01_economic_model_spec.md` — DSO/DPO/CCC, cắt công nợ giữa kỳ, rủi ro vỡ nợ đối tác — sẽ chỉ là số hiển thị, không phải cơ chế mô phỏng có thể bị tác động bởi quyết định người chơi (đàm phán DPO, chọn kênh bán, early payment discount). Chi phí kỹ thuật của việc làm "có kỳ hạn thật" so với "độ trễ" là nhỏ (thêm 1 bảng `ReceivableSchedule`/`PayableSchedule` thay vì 1 timer), nhưng giá trị sư phạm chênh rất lớn — đúng tinh thần D-05 (double-entry event-sourced ledger, mọi báo cáo là projection) đã chọn từ v0.1.

**Việc cần làm.**
* Economist: xác nhận lại Q-01 trong lần cập nhật kế tiếp của `01_economic_model_spec.md`, trỏ thẳng vào M-15/M-16/§6.3 của tài liệu này làm bằng chứng kỹ thuật, đóng câu hỏi mở.
* Tech Lead: không có việc mới — cơ chế đã tồn tại; chỉ cần đảm bảo `PayableSchedule` (đối xứng với `ReceivableSchedule` đã có ví dụ ở §6.3) được viết tường minh trong code thật ở M1, không chỉ suy ra từ M-15 mô tả một câu.
* BA: US-010/US-011 (DPO/DSO) đã trỏ đúng M-15/M-16/M-16 — không cần sửa; US liên quan early-payment/cắt công nợ nên tham chiếu thêm `PayableSchedule` khi viết AC định lượng.

---

## 2. COSTBEHAVIOR CỦA 3 ACCOUNT FX

**Vấn đề.** `04_technical_architecture_spec.md` §14.3 định nghĩa 3 account chênh lệch tỷ giá riêng — `RealizedFxGainLoss`, `UnrealizedFxGainLoss`, `TranslationAdjustmentOci` — nhưng không nói rõ `CostBehavior` (field bắt buộc trong `AccountMeta`, §6.1) của chúng là gì, trong khi `KpiEngine` (M-20) dùng đúng field này để gom Contribution Margin (`Behavior == Variable`) và Total Fixed Cost (`Behavior == Fixed`).

**Xác nhận.** `01_economic_model_spec.md` §13.4 đã **xác nhận đúng** phân loại Realized/Unrealized/CTA theo chuẩn IAS 21/ASC 830 đơn giản hóa — đây là xác nhận về **phân loại kế toán**, không trực tiếp nói `CostBehavior` enum. Tech Lead bổ sung quyết định kỹ thuật còn thiếu:

> **Cả 3 account FX đều có `CostBehavior = NotApplicable`.**

**Lý do.**
* Lãi/lỗ tỷ giá không phải chi phí vận hành gắn với sản lượng (không biến đổi theo số ly bán) và không phải chi phí cố định theo nghĩa "chi phí phải trả dù bán 0 hay 1000 ly" — nó phát sinh từ **vị thế tài sản/nợ ngoại tệ**, một trục hoàn toàn khác với cấu trúc chi phí vận hành mà CM/BEP mô tả.
* Nếu gán `Fixed` hoặc `Variable`, một cú sốc tỷ giá ngẫu nhiên (RNG stream riêng §14.2) sẽ kéo BEP/CM lên-xuống theo tỷ giá — phá vỡ đúng bài học CM/BEP mà Economist đã thiết kế ở `01_economic_model_spec.md` Mục 5–6 (CM/BEP phải là hàm của cấu trúc chi phí vận hành, không phải của biến động vĩ mô ngoài tầm kiểm soát trực tiếp của người chơi).
* `IsCashAccount` tách biệt với `CostBehavior`: `RealizedFxGainLoss` có `IsCashAccount = true` (đã ảnh hưởng dòng tiền thật khi thanh toán), `UnrealizedFxGainLoss` có `IsCashAccount = false` (chỉ là đánh giá lại cuối kỳ, đúng §14.3 đã viết), `TranslationAdjustmentOci` không qua P&L nên không tham gia CM/BEP/OCF theo bất kỳ nghĩa nào.

**Cập nhật mô tả `KpiEngine`/`LedgerSystem`.** `KpiEngine` (M-20) khi gom `Behavior == Variable` hoặc `Behavior == Fixed` để tính CM/Total Fixed Cost sẽ **tự động loại cả 3 account FX** khỏi hai công thức đó (vì `NotApplicable` không khớp điều kiện lọc) — không cần thêm nhánh `if (account.IsFx)` nào trong code, đúng nguyên tắc "metadata quyết định, không hard-code" đã nêu ở §6.1. Nhưng `RealizedFxGainLoss`/`UnrealizedFxGainLoss` **vẫn cộng vào Net Profit/EP** vì đó là field P&L độc lập với `CostBehavior` (EP/Net Profit gom theo `AccountType == Revenue/Expense`, không lọc theo `Behavior`). `LedgerSystem` (M-06) không cần biết `CostBehavior` khi ghi bút toán — field này chỉ được `KpiEngineSystem` đọc ở thời điểm build `KpiSnapshot`, đúng tách lớp "ghi sổ" vs "tính KPI từ sổ" đã có từ v0.1.

**Việc cần làm.**
* Tech Lead: thêm 3 dòng `AccountMeta` (`RealizedFxGainLoss`, `UnrealizedFxGainLoss`, `TranslationAdjustmentOci`) với `Behavior = NotApplicable` vào bảng Chart of Accounts thật (§6.1) khi code M3 (mốc có nhập khẩu xuyên tiền tệ theo §13).
* Economist: xác nhận bằng một dòng trong lần cập nhật kế tiếp rằng CM/BEP **không** được tính có lẫn chênh lệch tỷ giá — khớp đúng cách đọc hiện tại của họ ở §13.4, chỉ cần nói rõ thêm vì §13.4 hiện chỉ xác nhận phân loại kế toán, chưa xác nhận tường minh việc loại khỏi CM/BEP.

---

## 3. RÀ SOÁT KHỚP 70 USER STORY (BA) ↔ MODULE BREAKDOWN (TECH LEAD)

**Vấn đề.** BA tham chiếu mã `M-xx` trong cột "Module" của toàn bộ Epic (§_ nhóm E) và từng US ở `03_functional_spec_backlog.md`. Cần xác nhận không có tham chiếu "ma" (module không tồn tại ở `04_technical_architecture_spec.md` §4.1/§4.2b) và không có module tồn tại mà không ai dùng.

**Kết quả rà soát.**

1. **Không có US nào tham chiếu module không tồn tại.** Mọi mã `M-01`..`M-46` xuất hiện trong `03_functional_spec_backlog.md` đều khớp với bảng §4.1/§4.2b của `04_technical_architecture_spec.md` (M-01 đến M-46, đủ 46 module kể cả M-46 AuctionSystem mới thêm ở v0.3). Không phát hiện mã lệch kiểu `M-47`, `M-00`, hay số module đã bị đổi tên mà US còn dùng tên cũ.

2. **10 module không được bất kỳ US nào trỏ tới trực tiếp** — đây là **hạ tầng nền** (kernel, RNG, thời gian, config loader, snapshot, mạng lõi, AI-LOD), không phải lỗ hổng, vì các module này không có "tính năng người chơi thấy được" riêng — chúng được mọi US khác dùng ngầm:

   | Module | Lý do hợp lý khi không có US riêng |
   | :--- | :--- |
   | M-01 SimKernel | Hạ tầng tick, không có hành vi gameplay riêng |
   | M-03 RngSystem | Hạ tầng xác định, ẩn sau mọi hệ thống khác |
   | M-04 TimeSystem | Hạ tầng đồng hồ, ẩn sau mọi US có "ngày/tuần/tháng" |
   | M-05 ConfigDataLoader | Công cụ nội bộ cho BA/Economist, không phải tính năng người chơi |
   | M-28 SaveLoadSystem | Chỉ dùng ở chế độ tập lái offline (§2.3 R10) — US chơi đơn chưa viết ở backlog hiện tại |
   | M-31 DebugConsole | Công cụ QA/dev, chủ ý không có US người chơi |
   | M-33 ShardHost | Hạ tầng vận hành shard, không phải tính năng |
   | M-34 CommandGateway | Hạ tầng mạng, ẩn sau mọi US multiplayer |
   | M-35 ReadModelSync | Hạ tầng mạng, ẩn sau mọi US hiển thị dữ liệu |
   | M-42 AgentLodSystem | Tối ưu hiệu năng nội bộ, không đổi hành vi gameplay quan sát được |

   **Ngoại lệ cần BA lưu ý:** M-36 `SessionPresence` **có** US trỏ tới (US-028 "Module: M-37, M-36" — mất kết nối giữa lúc ký hợp đồng), nên không nằm trong danh sách trên; đây là module mạng duy nhất có US gameplay thật vì nó ảnh hưởng trực tiếp tới trải nghiệm "ký hợp đồng rồi mất mạng".

3. **Không phát hiện module nào bị "lãng phí" theo nghĩa xấu** (viết ra nhưng không phục vụ mục tiêu sản phẩm nào) — toàn bộ 10 module ở bảng trên đều nằm trên đường găng kỹ thuật (§4.3) hoặc là điều kiện tiên quyết DEC-010 (multiplayer-first).

4. **Một điểm cần BA xác nhận lại, không phải lỗi:** M-28 `SaveLoadSystem` được mô tả ở §1.4 là "không có save local trong chế độ online... chỉ dùng cho chế độ tập lái offline và replay bundle QA" — nhưng backlog 70 US hiện tại **không có US nào** mô tả chế độ tập lái offline (DEC-012/R10) từ góc nhìn người chơi (ví dụ "là người chơi mới, tôi vào chế độ tập lái để học trước khi join shard thật"). Đây là một khoảng trống nội dung thật ở backlog, không phải lỗi đánh số.

**Việc cần làm.**
* BA: thêm tối thiểu 1 US cho chế độ tập lái offline (DEC-012) ở vòng sau — Tech Lead đã có hạ tầng (`SimulationKernel` in-process, §2.3 R10) chờ sẵn, không cần chờ code mới.
* Tech Lead: không cần đổi module breakdown — kết quả rà soát xác nhận cấu trúc hiện tại nhất quán với backlog.

---

## 4. SỬA ĐÁNH SỐ MỤC Ở MỤC 0 VÀ CHANGELOG v0.2 (ĐÃ SỬA TRONG LƯỢT NÀY)

**Xác nhận đã sửa trực tiếp vào `04_technical_architecture_spec.md`** (chỉ sửa số tham chiếu mục, không đổi nội dung/phiên bản):

| Vị trí | Tham chiếu cũ (sai) | Tham chiếu mới (đúng) |
| :--- | :--- | :--- |
| CHANGELOG v0.2, dòng "Chống gian lận" | `(§14)` | `§11, module M-43 AntiCheatSentinel (§4.1/§4.2b)` |
| CHANGELOG v0.2, dòng "Performance budget" | `(§15)` | `§8` |
| Mục 0, cảnh báo #1 | `(xem §22, CF-01)` | Bỏ số mục không tồn tại; giữ `CF-01`, ghi rõ "chưa có mục riêng, mô tả đầy đủ nằm ngay ở điểm này" |
| Mục 0, cảnh báo #2 | `(§6.3, §20)` | `(§6.3)` — `§20` không tồn tại |
| Mục 0, cảnh báo #3 | `(§22, CF-02)` | Tương tự CF-01 |
| Mục 0, cảnh báo #5 | `(§15.5, §18)` | `(§11.1, module M-44 EconomyHealthMonitor, mốc M3 ở §13)` |
| §3.1 (mô hình thời gian) | `xung đột CF-01 (§22)` | `xung đột CF-01 (xem Mục 0, điểm 1)` |
| §7.5 | `xem §12.3` | `xem §7.2/§7.4/§9.4 và module M-36/M-37/M-38 (§4)` |
| Ghi chú "Lưu ý đánh số lại" (CHANGELOG v0.3) | Mô tả vấn đề còn tồn | Đổi thành ghi chú "ĐÃ SỬA ở v0.3 (Vòng 2 Cross-Review)", liệt kê đầy đủ ánh xạ đã áp dụng |

Nguyên nhân gốc: `§22`/`§20`/`§18` là số mục dự kiến từ kế hoạch soạn trước khi hai brief 00b/00c xuất hiện và tài liệu dừng ở §7.5 lúc v0.1/v0.2; khi §8–§15 được viết thêm ở v0.3, các số mục dự kiến đó **không bao giờ được tạo ra** (tài liệu hiện chỉ có tới §15) — đây không phải lỗi gõ sai số, mà là tham chiếu tới nội dung chưa từng được viết (câu hỏi mở CF-01/CF-02 chỉ tồn tại dưới dạng mô tả inline ở chính Mục 0, không có mục riêng). Đã xác nhận bằng cách dò toàn văn bản (`grep "§22|§20|§18"`) — không có mục nào trong số đó tồn tại ở bất kỳ đâu trong tài liệu.

---

## 5. NỢ DỊCH THUẬT CỦA LECTURER — FALLBACK LOCALE

**Vấn đề.** `02_learning_design_spec.md` §26.4 (Danh sách nợ dịch thuật) cho thấy tình trạng dịch thuật thật của dự án: ngay ở **M0** (ưu tiên "Cao nhất"), Onboarding 30 phút đầu còn nợ 8/9 dòng bản tiếng Anh; 16/17 tooltip khái niệm cốt lõi còn nợ; nhiều khối nội dung "Chưa dịch" hoàn toàn tới M3–M4. Nghĩa là **suốt M0–M4, game sẽ chạy ở trạng thái một phần nội dung có bản `en-US`, một phần chưa** — đây không phải trường hợp hiếm, mà là trạng thái bình thường kéo dài hàng tháng.

Trong khi đó, kiến trúc i18n ở `04_technical_architecture_spec.md` §15.4 (trước khi sửa) chỉ có **gate ở build-time** (`validate-i18n-keys` fail nếu thiếu key) — không có cơ chế **runtime fallback**. Hai điều này xung đột trực tiếp: nếu gate build-time nghiêm ngặt như viết, build sẽ đỏ liên tục từ M0 tới M4; nếu tắt gate để build xanh, không có gì đảm bảo người chơi không thấy `key` thô hoặc màn hình trắng khi chọn `en-US` trước khi bản dịch xong. `03_functional_spec_backlog.md` đã nhận ra đúng vấn đề này và viết sẵn **BR-027**: *"Fallback khi thiếu bản dịch — hiển thị theo locale mặc định hệ thống, không hiển thị key thô; hiển thị key thô là bug Blocker."*

**Xác nhận/Quyết định kỹ thuật.** Trước lượt này, kiến trúc i18n của Tech Lead **chưa** có cơ chế fallback runtime để thực thi BR-027 — đây là lỗ hổng thật, đã được bổ sung trực tiếp vào `04_technical_architecture_spec.md` §15 (mục mới **15.6**) trong lượt cross-review này: `ILocalizationResolver.Resolve` nay thử locale hiện tại trước, nếu thiếu key thì fallback về locale mặc định hệ thống (`vi-VN`, theo DEC-030), ghi nhận sự kiện fallback qua `TelemetrySystem` (M-32) để nuôi ngược bảng nợ dịch thuật §26.4 bằng dữ liệu thật, và chỉ throw exception nếu **cả locale mặc định cũng thiếu** (lỗi dữ liệu thật, không phải trạng thái bình thường). Gate build-time ở §15.4 được giữ lại làm cảnh báo sớm cho dev nhưng **không chặn build** nữa.

**Lý do.** Không hiển thị key thô hoặc crash là yêu cầu Blocker của BA (BR-027); nhưng chặn build mỗi khi thiếu 1 trong hàng trăm key trong suốt 4 tháng đầu dự án là không thực tế và sẽ khiến đội ngũ tắt hẳn CI check đó (mất luôn cả giá trị cảnh báo sớm). Fallback runtime + cảnh báo không chặn build dung hòa cả hai mục tiêu.

**Việc cần làm.**
* Tech Lead: hiện thực `TryGetString`/`MissingLocalizationKeyException`/`TelemetrySystem.RecordMissingTranslation` ở M0 (ngay khi `ILocalizationResolver` được code lần đầu) — không để tới M3 mới thêm, vì M0 đã có nợ dịch thuật ưu tiên "Cao nhất" (Onboarding).
* Lecturer: dùng số liệu `RecordMissingTranslation` (khi có từ M1) để ưu tiên lại bảng §26.4 theo đúng tần suất người chơi chạm vào key, không chỉ theo suy đoán.
* BA: cập nhật AC của US liên quan BR-027 (nếu có) để trỏ đúng cơ chế kỹ thuật này khi viết test case cho Tester.

---

## 6. RỦI RO T-07 — `CurrencyCode` PHẢI VÀO `Money` TỪ M0

**Vấn đề.** Ở vòng trước, Tech Lead tự nêu rủi ro T-07 (`04_technical_architecture_spec.md` §11.2): thêm `CurrencyCode` vào `Money` muộn sẽ phá vỡ mọi chỗ đang giả định VND ngầm. Cần xác nhận lại việc này đã được đặt đúng ngay từ đầu lộ trình module (M0), không phải một việc "sẽ làm sau".

**Xác nhận.** Đã present đủ. Bảng lộ trình M0–M6 (§13, dòng "M0") ghi rõ: *"`Money` đa tiền tệ + bảng tỷ giá deterministic + ledger 3 lớp **ngay từ đầu** (§14.1–§14.3) — không làm sau vì sẽ phải migrate toàn bộ sổ sách"* và điều kiện ra mốc M0 nêu tường minh: *"`Money` đã mang `CurrencyCode` trong mọi chữ ký hàm từ dòng đầu."* Thứ tự build M0 (§4.5) đặt `M-02 MoneyMath` là module đầu tiên tuyệt đối (thứ tự 1), đúng vị trí cần để `CurrencyCode` có mặt trước khi bất kỳ module kinh tế nào khác (M-06 Ledger, M-07 Pricing...) được viết.

**Không cần bổ sung dòng mới vào lộ trình M0–M6** — rủi ro T-07 đã được chặn đúng ở gốc (M0, module đầu tiên), không phải một khoảng trống cần vá thêm.

**Việc cần làm.**
* Tech Lead: khi code M-02 ở sprint đầu tiên thật, thêm ngay analyzer "cấm phép toán giữa `Money` khác `Currency`" (đã nêu ở §14.1, biện pháp giảm thiểu T-07) **cùng lúc** với khi `struct Money` được viết — không tách thành 2 commit, để không có khoảng thời gian nào `Money` tồn tại mà chưa có analyzer bảo vệ.

---

## 7. RỦI RO KỸ THUẬT PHÁT SINH TỪ VIỆC ĐỌC CHÉO 3 TÀI LIỆU

1. **REQ-TL-01 (BA, §14.2) — Atomicity của `ContractEngine` (M-37) giữa 2 company ở 2 shard khác nhau: KHÔNG được đảm bảo như đang viết.** §14.4 của tài liệu Tech Lead mô tả tính nguyên tử "miễn phí" nhờ cả hai `ledger.Post` chạy **trong cùng `AdvanceTick()` đơn luồng** — nhưng điều này chỉ đúng khi cả hai company thuộc **cùng một shard** (cùng process, D-08: 1 shard = 1 quận). Nếu người chơi A ở quận X và người chơi B ở quận Y (2 shard = 2 process Kubernetes khác nhau, §1.4), **không có tick chung** để hai `Post` chạy đồng bộ — đây chính xác là khoảng trống BA đã nghi ngờ khi hỏi REQ-TL-01. Góp vốn/cho vay/B2B **xuyên quận** (rất có thể xảy ra, vì US-029/US-038 không giới hạn 2 bên hợp đồng ở cùng quận) cần một trong hai phương án: (a) saga 2 bước với trạng thái `PendingCrossShard` + compensating transaction nếu phía B từ chối/time-out, hoặc (b) giới hạn MVP: **mọi hợp đồng góp vốn/cho vay ngang hàng chỉ cho phép giữa company cùng shard**, chặn ở `CommandGateway` (M-34) khi `ProposeContract` có đối tác khác shard, và ghi rõ đây là giới hạn MVP trong US-029/US-038. **Đề xuất cắt giảm:** chọn phương án (b) cho M3–M4 (ngân sách hiện tại không có chỗ cho một saga engine xuyên shard đáng tin cậy), hoãn (a) sang Phase 2 khi có nhiều hơn 2–3 shard thật cần giao dịch xuyên quận ở quy mô đáng kể.

2. **Thời lượng chơi (CF-01) chưa chốt — ảnh hưởng ngân sách hạ tầng đã tính ở §8.4.** `01_economic_model_spec.md` không đụng tới câu hỏi "6 tháng game mất bao lâu thời gian thực trong shared world" (đây là câu hỏi của riêng Tech Lead, không ai khác trả lời được), nhưng mọi tính toán 180–420 USD/tháng/shard ở §8.4 giả định tốc độ 1x cố định. Nếu CF-01 được chốt theo hướng "tăng tốc shard" (ví dụ 1 ngày game = 6 giờ thực thay vì 12 phút thực hiện tại — đọc lại §3.1), toàn bộ ngân sách CPU/tick ở §8.2 phải tính lại, vì Economy Tick sẽ dồn dập hơn. Đây là phụ thuộc ngược: quyết định thiết kế (CF-01, thuộc Game Vision/Lecturer/Economist) khoá luôn ngân sách hạ tầng kỹ thuật (Tech Lead). **Đề xuất cắt giảm:** chốt CF-01 trước khi code M-33 ShardHost (M0) thay vì để treo — nếu không chốt được kịp M0, tạm dùng giả định hiện tại (1x, 12 phút thực/ngày game) làm baseline và chấp nhận phải tính lại ngân sách ở M3 khi CF-01 có câu trả lời.

3. **Backlog 70 US của BA giả định `OfflineEfficiencyCap`, ngưỡng rời bỏ (US-032), và biên độ chuyển giá nội bộ (US-065) là số cụ thể (REQ-ECO-01/02/05) nhưng Economist chưa chốt** — điều này không trực tiếp là rủi ro kỹ thuật, nhưng nó **chặn** việc viết property test định lượng cho M-40 `OfflineOperationsSystem` và M-41 `NpcFillDirector` (cả hai đều XL, M4–M5). Nếu các số này tới trễ, hai module XL này sẽ bị test bằng giá trị giả định rồi phải viết lại property test khi số thật về — lãng phí công sức QA. **Đề xuất cắt giảm:** Tech Lead code M-40/M-41 với tham số hóa qua `Ruleset` (đã có sẵn kiến trúc ở M-05 ConfigDataLoader, §1.4) ngay từ đầu, không hard-code số giả định, để khi Economist chốt số thật chỉ cần đổi file CSV/JSON, không đổi code hay viết lại test.

4. **`PostMortemSystem` (T-08, §15.5) phải sửa trước M2 theo đúng lộ trình — nhưng nội dung Post-Mortem M1–M2 của Lecturer được viết bằng tiếng Việt thuần trước khi kiến trúc key-based tồn tại.** Nếu Lecturer tiếp tục viết nội dung mới (ví dụ 13 khái niệm KN-18..30 ở §15 của `02_learning_design_spec.md`, đã có từ M3-M4 theo §26.4) bằng cách chèn trực tiếp câu tiếng Việt vào `ExpressionKey` như mẫu cũ, lỗ hổng DEC-033 sẽ **tái diễn** ở nội dung mới thay vì chỉ ở nội dung cũ cần sửa một lần. **Đề xuất cắt giảm:** không cắt giảm phạm vi, nhưng yêu cầu thứ tự công việc ngược lại với trực giác — Tech Lead phải hoàn thành việc sửa `PostMortemEngine`/`FormulaStepRM` theo §15.5 **trước khi** Lecturer viết thêm bất kỳ nội dung Post-Mortem mới nào (bao gồm nội dung tỷ giá §25 đã note "mới viết ở v0.3, chưa dịch"), không chỉ trước M2 theo lịch hiện tại.

---

## 8. SỬA BỔ SUNG THEO PHÁT HIỆN CỦA ECONOMIST (sau khi họ đọc bản này)

Economist đọc `04_technical_architecture_spec.md` và phát hiện đúng 2 lỗi `CostBehavior` ở §6.1 (Chart of Accounts) mâu thuẫn với chính kết luận của họ ở `01_economic_model_spec.md` §6 #1/#3 (3 loại BEP). **Đã sửa trực tiếp trong lượt này:**

1. **`InterestExpense`**: đổi `CostBehavior` từ `Fixed` sang một giá trị enum mới `Financing` (tách khỏi `Fixed`/`Variable` vận hành). Lý do: nếu để `Fixed`, `KpiEngine` sẽ cộng lãi vay thẳng vào `FC_opex`, khiến `BEP_EBIT` tính ra trùng `BEP_EBT` — đúng lỗi "gộp lãi vay vào định phí" mà Economist cảnh báo ở §6 #1/#3. Sau khi sửa: `BEP_EBIT = FC_opex/CM` (không có lãi vay), `BEP_EBT = (FC_opex + Σ Financing)/CM`, `BEP_cash` cộng thêm trả gốc trừ khấu hao — đúng 3 công thức Economist đã chốt. Chi tiết đầy đủ và code mẫu đã thêm vào §6.1 của `04_technical_architecture_spec.md`.
2. **`PayrollExpenseVariable`**: đổi `CostBehavior` từ `Variable` sang `Mixed` (step-fixed theo ca, không biến đổi liên tục theo đơn hàng). `KpiEngine` nay cộng khoản này vào `FC_opex` theo kỳ (không vào `CM`/đơn vị), khớp đúng cách M-17/M-18 đã mô hình hóa lương theo ca đã lên lịch.

Cả hai sửa đổi chỉ chạm `04_technical_architecture_spec.md` §6.1 (comment trong enum `AccountCode`, enum `CostBehavior` thêm giá trị `Financing`, và đoạn diễn giải ngay sau bảng `AccountMeta`) — không đổi nội dung nào khác trong tài liệu.

---

**Tổng kết cho đội:** hai quyết định treo của Economist (Q-01, CostBehavior FX) đều có câu trả lời kỹ thuật rõ ràng và phần lớn đã nằm sẵn trong code/schema hiện tại — chỉ cần xác nhận ngược lại bằng 1-2 dòng ở tài liệu của Economist. Rà soát US↔Module không phát hiện lệch mã, chỉ phát hiện 1 khoảng trống nội dung (chế độ tập lái offline chưa có US) và xác nhận 10 module hạ tầng hợp lý khi không có US riêng. Lỗi đánh số mục ở Mục 0/CHANGELOG v0.2 đã sửa dứt điểm trong lượt này. Fallback locale (BR-027) đã được thêm vào §15.6. Rủi ro lớn nhất phát sinh từ đọc chéo là **REQ-TL-01: atomicity của ContractEngine không giữ được khi 2 company ở 2 shard khác nhau** — cần quyết định phạm vi MVP (giới hạn cùng shard) trước khi code M-37 ở M3.
