# Biên bản Nghiệm thu (UAT) — M0 Ledger Outbox (nối `LedgerSystem` vào tick loop bằng Outbox Pattern)

**Người nghiệm thu**: Senior BA / Product Owner. **Căn cứ**: `src/TEST_REPORT_M0_LEDGER_OUTBOX.md`
(QA, vòng 1 **FAIL** do BUG-003 Critical, vòng 2 **PASS** 140/140 test có bằng chứng Postgres thật),
`src/README.md` mục "MỚI LƯỢT NÀY — Nối `LedgerSystem` vào tick loop bằng Outbox Pattern", code
`SimulationKernel.cs` (`FlushLedgerOutboxAsync`), `LedgerOutbox.cs`/`PendingFnbSale.cs`,
`docs/phase1/03_functional_spec_backlog.md` v1.7 (`DEC-096`, `BR-046` mới thêm trong lượt này).
Biên bản này **chỉ đối chiếu nghiệp vụ** — không lặp lại nội dung kỹ thuật QA đã làm (đọc code,
race condition giả định, 2 lớp bằng chứng Postgres thật).

## 1. Đối chiếu Acceptance Criteria / User Story / Business Rule liên quan

Gói này là hạ tầng (Outbox Pattern nối `LedgerSystem` vào `SimulationKernel.AdvanceTick()`) — chưa
có user story player-facing riêng (giống kết luận đã ghi ở `UAT_M0_LEDGER_PERSISTENCE.md` mục 1).
Quy tắc nghiệp vụ liên quan trực tiếp nhất đến công việc lượt này:

- **Bất biến nền tảng chưa từng được ghi minh bạch bằng 1 DEC/BR riêng**: "sổ sách mỗi công ty độc
  lập, không bao giờ lẫn giữa 2 người chơi" — hệ quả trực tiếp của mô hình nhiều người chơi trong 1
  thế giới online (Brief #01), và hệ quả của DEC-091/092 (Ledger & Accounting là Bounded Context độc
  lập với Company, biên giới persist là `LedgerEvent.CompanyId`). Trước gói này, bất biến này tồn
  tại "ngầm định" trong kiến trúc nhưng chưa có 1 guard code nào thực thi nó ở điểm nối outbox→ledger,
  và chưa có DEC/BR nào gọi thẳng tên nó.
- **BR-009** (ΣNợ=ΣCó): không liên quan trực tiếp đến BUG-003 — QA đã chỉ rõ đúng điểm mấu chốt: lỗi
  company-mismatch KHÔNG làm vi phạm ΣDr=ΣCr (bút toán vẫn cân bằng, chỉ sai *ai sở hữu* nó), nghĩa
  là BR-009 không đủ để bắt lỗi này — đây chính là lý do BA cần một business rule riêng (BR-046) chứ
  không dựa vào BR-009 đã có.

**Kết luận đối chiếu**: BUG-003 (Critical) mà QA phát hiện không chỉ là một lỗi kỹ thuật cục bộ, mà
là một lỗ hổng trực tiếp trong bất biến nền tảng nói trên — đúng mức độ nghiêm trọng QA đã gán
(Critical, không phải Major/Minor), vì hậu quả của nó (sai lệch tài chính giữa 2 người chơi, không
tự phát hiện được) tấn công trực tiếp vào lòng tin giữa người chơi trong thế giới nhiều người chơi —
giá trị cốt lõi của Brief #01.

## 2. Đối chiếu guard CompanyId mismatch với kỳ vọng nghiệp vụ

**Đồng ý — guard đáp ứng đúng kỳ vọng nghiệp vụ, không yêu cầu thêm thay đổi code cho gói này.**

1. **Đúng ngữ nghĩa bắt buộc**: kỳ vọng nghiệp vụ không phải "cố gắng tránh" company-mismatch, mà là
   "KHÔNG BAO GIỜ được xảy ra một cách âm thầm" — vì hậu quả là sai lệch sổ sách thật giữa 2 công ty
   do 2 người chơi khác nhau sở hữu. Guard hiện tại (`throw` nếu `sale.CompanyId != ledgerSystem.CompanyId`,
   item vào `Failed`) đạt đúng yêu cầu "tuyệt đối không âm thầm" — không có đường nào đi vòng qua,
   không có trường hợp "khớp gần đúng" hay fallback ngầm.
2. **Đúng thứ tự thực thi** (so với yêu cầu "không để lại dấu vết sai trước khi chặn"): QA đã xác
   nhận bằng 2 lớp bằng chứng độc lập — đọc code (so sánh `int` thuần, không `await`, nằm trước dòng
   `await PostFnbSale` duy nhất) VÀ Postgres thật (SELECT COUNT(*) = 0 ở CẢ HAI company, `journal_entry`/
   `ledger_event`/`journal_line`, cho cả trường hợp đơn lẻ và giữa batch). Đây là mức bằng chứng BA
   yêu cầu cho một bất biến tài chính nền tảng — không chấp nhận "test pass trên fake store" làm bằng
   chứng duy nhất, và QA đã tự ý thức điều này (không tin báo cáo tự khai, viết thêm lớp Postgres
   thật ở `QaLedgerOutboxCompanyMismatchPostgresIntegrationTests.cs`).
3. **Skip-and-collect không bị phá vỡ bởi guard mới**: item mismatch bị `Failed` không ảnh hưởng tới
   các item hợp lệ trước/sau trong cùng batch (xác nhận bằng Postgres thật — item 1/3 hợp lệ vẫn có
   đúng 4 bút toán, item 2 mismatch không để lại dấu vết nào ở bất kỳ company nào) — đúng kỳ vọng
   nghiệp vụ "1 đơn lỗi không được kéo sập cả batch của các công ty khác".
4. **Không yêu cầu thêm gì về code cho gói này** — guard hiện tại đã đủ cho tick loop/outbox ở mức
   hạ tầng. Việc "ai enqueue đúng CompanyId từ đầu" là trách nhiệm của các `ISimSystem` thật sẽ được
   viết ở M1 (chưa có ở M0) — ghi nhận thành `BR-046` (mục 3 dưới) để không bị quên khi lượt code đó
   tới, không phải việc phải code ngay bây giờ.

## 3. Ghi Decision Log — DEC-096 + BR-046

Đã ghi vào `docs/phase1/03_functional_spec_backlog.md` (v1.6 → **v1.7**):

- **`DEC-096`** (Mục 13): chốt chính thức bất biến "1 `PendingFnbSale` chỉ được post vào đúng
  `LedgerSystem`/company của chính nó, lệch company phải bị `Failed`, tuyệt đối không post âm thầm" —
  tham chiếu BUG-003 đã fix, test Postgres thật (140/140) đã xác nhận ở cả đọc code và bằng chứng
  DB. Nội dung đầy đủ xem bảng Decision Log, cột "Lý do" giải thích rõ vì sao đây không phải chi
  tiết triển khai mà là bất biến nền tảng gắn với Brief #01.
- **`BR-046`** (Mục 5.10, mới thêm): ràng buộc nghiệp vụ hướng tới tương lai — mọi `ISimSystem` thật
  sẽ `Enqueue` vào `LedgerOutbox` ở M1+ PHẢI gán đúng `CompanyId` của company sinh giao dịch, mọi
  điểm gọi `FlushLedgerOutboxAsync` PHẢI truyền đúng 1 `LedgerSystem` tương ứng company đang flush
  (không dùng chung 1 `LedgerSystem` cho nhiều company trong 1 lần gọi) — guard company-mismatch là
  lớp bảo vệ cuối (defense-in-depth), không thay thế việc định tuyến đúng từ đầu ở tầng điều phối.

## 4. Đánh giá 2 rủi ro còn lại (#2 ngưỡng cảnh báo outbox phình to, #3 chưa có `ISimSystem` thật enqueue)

**Quyết định: KHÔNG chặn bàn giao gói này — ghi nhận là điều kiện theo dõi bắt buộc cho M1.**

Lý do theo đúng vai trò BA (ưu tiên theo giá trị học tập/giá trị giải trí, scope kỷ luật, không giữ
gói lại vì nợ kỹ thuật chưa có hậu quả nghiệp vụ cụ thể):

- Gói M0 này **chỉ là hạ tầng Outbox** (cơ chế enqueue/flush) — chưa có bất kỳ `ISimSystem` thật nào
  trong pipeline production dùng nó (README tự khai rõ, QA xác nhận đúng). Rủi ro #2 (outbox phình
  to) và #3 (chưa có system thật enqueue) do đó **chưa có cách nào biểu hiện thành hậu quả nghiệp vụ
  đo được** ở M0 — không có use case thật để viết acceptance criteria "khi nào outbox coi là phình
  to", không có hành vi sai cụ thể để chặn.
- Giữ gói lại chỉ vì nợ kỹ thuật chưa biểu hiện hậu quả sẽ vi phạm nguyên tắc scope kỷ luật ("nếu
  một tính năng không dạy được điều gì và cũng không vui, cắt bỏ" áp dụng tương tự theo hướng ngược:
  không chặn bàn giao hạ tầng đúng vì một tính năng *chưa tồn tại* chưa có ngưỡng cảnh báo).
- Tuy nhiên, cả 2 rủi ro **PHẢI được giải quyết trước khi bất kỳ `ISimSystem` thật (ví dụ hệ thống
  đơn hàng F&B) được nối vào `LedgerOutbox` trong `AdvanceTick()` thật ở M1** — tại thời điểm đó,
  outbox sẽ nhận enqueue liên tục mỗi tick và rủi ro phình to/không ai enqueue đúng sẽ có hậu quả
  nghiệp vụ thật (backlog ledger trễ, mất đơn nếu flush không kịp). Đây là điều kiện theo dõi chính
  thức, không phải tùy chọn.

## 5. Kết luận nghiệm thu

**PASS**, vì:

- 140/140 test pass (123 Sim + 17 Infrastructure), QA xác nhận độc lập không tin báo cáo tự khai,
  bằng chứng Postgres thật (không chỉ fake store) cho cả 2 lớp: guard chặn trước I/O VÀ skip-and-collect
  không bị phá vỡ.
- BUG-003 (Critical) — đã fix đúng, guard đáp ứng đúng kỳ vọng nghiệp vụ "sổ sách mỗi công ty độc
  lập tuyệt đối" (mục 2 biên bản này), không yêu cầu thêm thay đổi code.
- Bất biến nền tảng liên quan đã được chốt chính thức vào Decision Log — **`DEC-096`** + **`BR-046`**
  (`docs/phase1/03_functional_spec_backlog.md` v1.7, Mục 13 và Mục 5.10) — không chỉ đóng dấu theo
  báo cáo QA, BA đã tự đối chiếu với Brief #01 và xác nhận mức độ nghiêm trọng Critical là đúng.
- 2 rủi ro còn lại (#2, #3) là nợ kỹ thuật đã biết, **không chặn bàn giao gói này** (chưa có hậu quả
  nghiệp vụ đo được ở M0) — chuyển thành điều kiện theo dõi bắt buộc cho M1, PHẢI giải quyết trước
  khi bất kỳ `ISimSystem` thật nào được nối vào `LedgerOutbox` trong pipeline production (mục 4 biên
  bản này).
- Finding về rủi ro #4 README (catch-all exception bắt cả `OperationCanceledException`, không phải
  bug) — QA đã ghi nhận là mô tả README rộng hơn hành vi thực tế, không ảnh hưởng quyết định Pass;
  BA đồng ý không cần hành động gì thêm cho gói này, khuyến nghị Tech Lead cập nhật lại mô tả rủi ro
  #4 trong README ở lượt code gần nhất tiện tay (không phải điều kiện bắt buộc).

**Không có điều kiện chặn bàn giao. Có 2 điều kiện theo dõi bắt buộc cho M1** (nêu ở Mục 4).

**Quyết định này được ghi vào Decision Log chính thức, không phải comment/chat** — tham chiếu
`docs/phase1/03_functional_spec_backlog.md` v1.7, Mục 13 (`DEC-096`) và Mục 5.10 (`BR-046`).

---
*Biên bản lập bởi Senior BA/Product Owner, ngày 2026-11-19. Không sửa bất kỳ file code nào trong
`src/` khi lập biên bản này (đúng phạm vi vai trò BA/nghiệm thu).*
