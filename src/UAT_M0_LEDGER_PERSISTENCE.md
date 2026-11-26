# Biên bản Nghiệm thu (UAT) — M0 Ledger Persistence (`ILedgerStore`/`PostgresLedgerStore`)

**Người nghiệm thu**: Senior BA / Product Owner. **Căn cứ**: `src/TEST_REPORT_M0_LEDGER_PERSISTENCE.md`
(Tester, Conditional Pass, 131/131 test), `src/README.md` mục "MỚI LƯỢT NÀY — đóng vòng Clean
Architecture", code `ILedgerStore.cs`/`LedgerSystem.cs`, `docs/phase1/03_functional_spec_backlog.md`
v1.6 (`DEC-095`, `BR-045` mới thêm trong lượt này). Biên bản này **chỉ đối chiếu nghiệp vụ** — không
lặp lại nội dung kỹ thuật QA đã làm (build/test, race condition, rollback atomicity).

## 1. Đối chiếu Acceptance Criteria / User Story liên quan

Đã rà toàn bộ `docs/phase1/03_functional_spec_backlog.md` (Mục 4, Mục 5) tìm user story mô tả "ghi
sổ/post đơn hàng/ledger". Kết quả: **không có user story nào mô tả trực tiếp hành vi "post 1 đơn
hàng xuống ledger" ở mức UI/player-facing** — `LedgerSystem.PostFnbSale` là hạ tầng sổ sách
(Application/Infrastructure layer) nằm *dưới* các user story player-facing (ví dụ US-xxx "xem Daily
POS report" đối chiếu được tới `JournalEntry` gốc — Mục 4, AC1: "mọi số liệu drill-down được tới
từng bút toán (`JournalEntry`) gốc"). Quy tắc nghiệp vụ liên quan trực tiếp nhất đã có từ trước:

- **BR-009** ("Bất biến kế toán — `∑Nợ = ∑Có` cho mọi bút toán... Abort transaction / assert fail...
  không commit bút toán lệch"): đối chiếu code — `JournalEntry` constructor tự enforce ngay
  (`LedgerViolationException`), **CÒN** enforce thêm ở tầng Postgres (`ck_entry_balanced`). **Đạt,
  đạt ở cả 2 tầng** (độc lập với gói UAT này, nhưng gói này là lần đầu tiên tầng Postgres thật được
  nối vào, nên đây là lần đối chiếu BR-009 đầu tiên có bằng chứng DB thật — QA §2.2a/mục cũ của
  README đã xác nhận).

Vì không có US player-facing riêng cho gói hạ tầng này, nghiệm thu của BA tập trung vào: (a) gói có
đúng thực hiện lời hứa kiến trúc đã ghi trong `04_technical_architecture_spec.md` §19 (DEC-091,
Dependency Rule 4 lớp) không; (b) quyết định kiến trúc mới phát sinh (idempotency ủy thác cho
Infrastructure) có hợp lý về nghiệp vụ và có được ghi nhận đúng quy trình (DEC số) không — đây
chính là điều kiện duy nhất Tester đặt ra để chuyển Conditional Pass → Pass.

## 2. Đánh giá quyết định kiến trúc "idempotency là trách nhiệm của `ILedgerStore`"

**Đồng ý, có điều kiện ràng buộc đi kèm.** Lý do:

1. **Đúng ranh giới Bounded Context/Clean Architecture đã chốt (DEC-091/092)**: `LedgerSystem`
   (Application) chỉ có nhiệm vụ sinh đúng *ý nghĩa nghiệp vụ* của "trùng đơn" — khóa
   `IdempotencyKey = "{orderId}:{eventKind}"`, xác định duy nhất cho 1 yêu cầu giống nhau, không
   nhúng tick để bắt được cả retry lệch tick trong cùng ngày game. Việc *đảm bảo tính duy nhất vật
   lý* của khóa này là trách nhiệm hạ tầng lưu trữ — đúng pattern event-sourcing/exactly-once-at-
   the-boundary chuẩn, không phải tuỳ tiện né việc.
2. **Có bằng chứng kiểm chứng thật, không chỉ lý thuyết**: QA đã test riêng nguyên nhân kiến trúc
   (`LedgerIdempotencyIsStoreResponsibilityTests`) và hậu quả khi KHÔNG có store enforce (BUG-001
   tái hiện đúng với `InMemoryLedgerStore`), đồng thời xác nhận `PostgresLedgerStore` chặn đúng
   100% dưới race condition thật (`QaLedgerPersistenceRiskTests` §2.2b, chạy lại 4 lần, không
   flaky). Đây không phải "chấp nhận trên giấy" mà có test chống hồi quy hai chiều.
3. **Rủi ro duy nhất của thiết kế này** — một `ILedgerStore` mới trong tương lai quên enforce UNIQUE
   — là rủi ro *quy trình/review*, không phải rủi ro *logic hiện tại*. Rủi ro quy trình xử lý được
   bằng cách biến nó thành **ràng buộc nghiệp vụ chính thức** (`BR-045`) + ghi rõ vào hợp đồng code
   (`<remarks>` của `ILedgerStore.AppendAsync`), không để nằm im trong XML doc của `LedgerSystem`
   (nơi một Tech Lead viết `ILedgerStore` implementation mới có thể không đọc tới).

**Điều kiện bắt buộc đi kèm sự đồng ý này** (đã ghi vào `DEC-095`/`BR-045`,
`docs/phase1/03_functional_spec_backlog.md` v1.6):

- Mọi `ILedgerStore` dùng cho môi trường có ≥1 player thật (production/staging) PHẢI enforce
  uniqueness theo `(companyId, dayIndex, idempotencyKey)` hoặc tương đương.
- `InMemoryLedgerStore`/mọi fake dùng trong unit test KHÔNG được dùng cho production/staging — vi
  phạm điều này là **Blocker** theo `BR-045`, không phải Minor.
- Tech Lead PHẢI bổ sung `<remarks>` cảnh báo hợp đồng này trực tiếp vào XML doc của
  `ILedgerStore.AppendAsync` (`src/CapitalPulse.Sim/Application/Ledger/ILedgerStore.cs`) ở lượt code
  kế tiếp, trước khi thêm bất kỳ `ILedgerStore` implementation mới nào — đây là điều kiện **theo
  dõi, không chặn bàn giao gói hiện tại** (131/131 test đã pass, hành vi hiện tại đúng như thiết kế;
  đây là nợ tài liệu/code-doc, không phải nợ logic).

## 3. Các rủi ro khác đã biết (không thuộc điều kiện Pass/Fail của gói này)

- Rủi ro #1 (`PostFnbSale` chưa wire vào `AdvanceTick()`) và rủi ro #3 (connection-per-call chưa
  load-test): giữ nguyên là nợ kỹ thuật đã biết, BA xác nhận đồng ý với Tester — không thuộc phạm vi
  US nào đã cam kết ở Phase hiện tại, PHẢI giải quyết trước khi `LedgerSystem` được gọi từ tick loop
  thật hoặc trước khi tăng tải sản xuất (giữ nguyên điều kiện Tester đã nêu, mục 5 của
  `TEST_REPORT_M0_LEDGER_PERSISTENCE.md`).
- BUG-002 (Observation, `AccountCode` không validate sớm ở tầng Domain/Application) — BA đồng ý với
  QA: không chặn bàn giao, theo dõi cho lượt sau nếu `AccountCode` được mở rộng động.
- 2 `AccountCode` mới (`PaymentProcessingFee`=6413, `ShippingExpenseMerchant`=6414) và
  `CostBehavior`/`DefaultLtvBps` [GIA ĐỊNH] trong Chart of Accounts: vẫn đang chờ Chuyên gia Kinh tế
  xác nhận lại (đã ghi nhận từ lượt trước, không phải phát sinh mới của gói này) — không chặn bàn
  giao gói Ledger Persistence, nhưng PHẢI xác nhận trước khi `LoanSystem` (gate G2) dùng tới
  `DefaultLtvBps`.

## 4. Kết luận nghiệm thu

**PASS** (chuyển từ Conditional Pass → Pass hoàn toàn), vì:

- 131/131 test pass, không bug Critical/Blocker/Major mới (QA xác nhận độc lập).
- Điều kiện duy nhất Tester đặt ra ("BA/Tech Lead xác nhận chính thức bằng DEC số rằng idempotency là
  trách nhiệm của `ILedgerStore`, không phải của `LedgerSystem`") đã được thực hiện: **`DEC-095`**
  (`docs/phase1/03_functional_spec_backlog.md` v1.6, Mục 13) + **`BR-045`** (Mục 5.10) — không chỉ
  đóng dấu theo yêu cầu, BA đã tự đánh giá và xác nhận thiết kế này hợp lý về kiến trúc/nghiệp vụ
  (Mục 2 biên bản này).
- BUG-001 trong báo cáo Tester **không còn được coi là Critical chưa fix** — đã được xác nhận là
  quyết định kiến trúc có chủ đích, có ràng buộc nghiệp vụ chính thức kèm theo (`BR-045`) để ngăn nó
  trở thành lỗ hổng âm thầm khi hệ thống mở rộng `ILedgerStore` implementation trong tương lai.

**Điều kiện theo dõi (không chặn bàn giao, PHẢI làm trước lượt code thêm `ILedgerStore`
implementation mới)**: Tech Lead bổ sung `<remarks>` hợp đồng uniqueness vào XML doc của
`ILedgerStore.AppendAsync` — xem Mục 2 biên bản này và `DEC-095`.

**Quyết định này được ghi vào Decision Log chính thức, không phải comment/chat** — tham chiếu
`docs/phase1/03_functional_spec_backlog.md` v1.6, Mục 13 (`DEC-095`) và Mục 5.10 (`BR-045`).

---
*Biên bản lập bởi Senior BA/Product Owner, ngày 2026-11-19. Không sửa bất kỳ file code nào trong
`src/` khi lập biên bản này (đúng phạm vi vai trò BA/nghiệm thu).*
