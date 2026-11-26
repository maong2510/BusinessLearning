# Test Summary Report — M0 Ledger Persistence (Infrastructure wiring: `ILedgerStore`/`PostgresLedgerStore`)

**Người kiểm thử**: QA/Test Engineer. **Phạm vi bàn giao được kiểm thử**: `LedgerSystem`
(Application) giờ persist thật xuống PostgreSQL local qua `ILedgerStore`/`PostgresLedgerStore`
(Infrastructure), theo mô tả bàn giao của Tech Lead trong `src/README.md` mục "MỚI LƯỢT NÀY — đóng
vòng Clean Architecture". Báo cáo này **không ghi đè** `TEST_REPORT_M0_LEDGER.md` (báo cáo của lượt
trước, vẫn giữ nguyên).

## 1. Xác nhận độc lập kết quả build/test Tech Lead tự khai

Chạy độc lập (không tin báo cáo tự khai), môi trường: Postgres 18 local đang chạy, `src/.env.local`
có sẵn.

```
cd src
dotnet build CapitalPulse.slnx   -> Build succeeded. 0 Warning(s). 0 Error(s).
dotnet test CapitalPulse.slnx --logger "console;verbosity=normal"
  CapitalPulse.Sim.Tests.dll             -> Total: 116. Passed: 116. Failed: 0.
  CapitalPulse.Infrastructure.Tests.dll  -> Total: 12.  Passed: 12.  Failed: 0.
```

**Kết luận: XÁC NHẬN ĐÚNG 128/128 (116 Sim + 12 Infrastructure) như Tech Lead tự khai** — không có
sai lệch. Chạy lại 3 lần, không flaky.

## 2. Phạm vi QA kiểm thử bổ sung (lượt này)

Tập trung đúng 2 rủi ro Tech Lead tự khai trong mục "MỚI LƯỢT NÀY — đóng vòng Clean Architecture" /
"Rủi ro đã biết" của `src/README.md`:

1. **Rủi ro #2** (idempotency là trách nhiệm ủy thác cho Infrastructure, KHÔNG phải invariant của
   `LedgerSystem`/Domain/Application).
2. **Rủi ro #3** (`PostgresLedgerStore.AppendAsync` mở 1 connection/transaction mới mỗi lần gọi,
   chưa load-test) — mở rộng thành 2 câu hỏi QA cụ thể hơn: (a) transaction có rollback **sạch**
   khi lỗi xảy ra **giữa đường** (không phải ngay bước đầu) không? (b) UNIQUE constraint có chặn
   đúng dưới **race condition thật** (2 request đồng thời, không mock lock) không?

### 2.1. Test mới — `CapitalPulse.Sim.Tests/Application/Ledger/LedgerIdempotencyIsStoreResponsibilityTests.cs`

Test `PostFnbSale_CalledTwiceWithSameOrderId_SendsIdenticalIdempotencyKeyToStore_ButLedgerSystemNeverChecksItBeforeAppending`
(dùng `InMemoryLedgerStore`, KHÔNG dùng Postgres) — khác góc nhìn với
`LedgerSystemIdempotencyTests.PostFnbSale_CalledTwiceWithSameOrderId_PostsDuplicateLedgerEntries_BUG001`
(test cũ của Tech Lead chứng minh **hậu quả**: Cogs/Doanh thu nhân đôi). Test mới chứng minh
**nguyên nhân kiến trúc**: 2 lần gọi trùng `orderId` luôn sinh **cùng tuyệt đối**
`LedgerEvent.IdempotencyKey`/`CompanyId`/`DayIndex` (đủ thông tin để BẤT KỲ `ILedgerStore` nào muốn
chặn trùng đều làm được), nhưng `LedgerSystem` gọi `store.AppendAsync` **vô điều kiện** 4 lần (2 lần
gọi × 2 bút toán) — không hề đọc lại `_entries`/hỏi store trước khi ghi lần 2.

**Kết luận QA (xác nhận lại, không phải bug mới)**: Idempotency **không phải invariant của
`LedgerSystem`** (Application layer) — đây là **responsibility được ủy thác (delegated)** hoàn toàn
cho tầng Infrastructure qua hợp đồng ngầm "IdempotencyKey giống nhau cho request giống nhau".
`PostgresLedgerStore` tôn trọng hợp đồng này (qua UNIQUE DB), nhưng **bất kỳ `ILedgerStore`
implementation mới nào trong tương lai** (ví dụ 1 adapter in-memory cho demo không nối Postgres)
**PHẢI tự enforce lại UNIQUE** nếu muốn an toàn — nếu không, sẽ tái hiện NGUYÊN VẸN BUG-001 dù logic
nghiệp vụ của `LedgerSystem` chạy đúng 100%. Đây là **điểm cần ghi vào "contract"/XML doc chính thức
của `ILedgerStore`** (hiện chỉ có trong XML doc của `LedgerSystem`, nên dễ bị implementation mới bỏ
sót) — khuyến nghị Tech Lead thêm `<remarks>` cảnh báo bắt buộc enforce uniqueness vào chính
`ILedgerStore.AppendAsync` XML doc, không chỉ ở `LedgerSystem`.

### 2.2. Test mới — `CapitalPulse.Infrastructure.Tests/QaLedgerPersistenceRiskTests.cs`

**a) `AppendAsync_JournalLineReferencesNonExistentAccountCode_RollsBackEntireTransaction_NoPartialRowsPersisted`**

Gọi trực tiếp `PostgresLedgerStore.AppendAsync` (bỏ qua `LedgerSystem`) với 1 `JournalEntry` có 1
dòng dùng `AccountCode` không tồn tại trong bảng `account` (cast `(AccountCode)999999`, hợp lệ ở
tầng C# vì `JournalEntry`/`JournalLine` KHÔNG tự validate AccountCode có thật hay không — chỉ kiểm
ΣDr=ΣCr) — buộc lỗi xảy ra ở **bước thứ 3** (insert `journal_line`, FK `23503`), **SAU KHI** bước 1
(`ledger_event`) và bước 2 (`journal_entry`) trong CÙNG transaction đã insert thành công. SELECT
COUNT thật từ Postgres xác nhận **0 `ledger_event`, 0 `journal_entry`, 0 `journal_line`** còn sót
cho company_id test — rollback sạch, không để lại bản ghi "mồ côi".

**Kết quả: PASS — hành vi ĐÚNG đã được kiểm chứng.** Đây là bằng chứng mới (test cũ của Tech Lead
chỉ buộc lỗi xảy ra ngay bước đầu do UNIQUE, chưa có test buộc lỗi xảy ra giữa transaction) — không
phát hiện bug, nhưng đóng lại một lỗ hổng coverage (rollback atomicity khi lỗi ở bước cuối chưa được
test trước lượt này).

**Lưu ý cho Tester/Tech Lead sau**: lỗi này (`AccountCode` không tồn tại trong Chart of Accounts)
CHỈ bị chặn ở **tầng DB** (FK), KHÔNG có validation sớm (pre-flight) ở tầng Domain/Application. Với
`LedgerSystem.PostFnbSale` hiện tại (chỉ dùng `AccountCode` hard-code hợp lệ trong code), rủi ro này
hiện KHÔNG xảy ra trong thực tế — nhưng nếu tương lai `AccountCode` được mở rộng bằng dữ liệu động
(ví dụ đọc từ config/CSV `PE4` như mục "[GIA DINH]" của Chart of Accounts đã ghi trong README), lỗi
này sẽ dễ xảy ra hơn và chỉ được phát hiện ở bước ghi DB (muộn) thay vì ngay lúc build `JournalEntry`
(sớm). Không đủ nghiêm trọng để là bug (Minor/ghi nhận observation), không chặn bàn giao.

**b) `PostFnbSale_TwoConcurrentLedgerSystemInstances_SameOrderId_RealPostgresUniqueConstraint_ExactlyOneWins`**

2 `LedgerSystem` độc lập (2 `PostgresLedgerStore` độc lập, 2 connection Postgres độc lập — mô phỏng 2
instance server khác nhau cùng xử lý 1 client-retry đồng thời) gọi `PostFnbSale` **thật sự đồng
thời** (`Task.WhenAll`, không mock lock ở tầng C#) với cùng `orderId`/`tick`. Chạy lại 4 lần (1 lần
trong full suite + 3 lần filter riêng) — **luôn luôn đúng 1 thành công/1 bị chặn `23505`**, SELECT
COUNT xác nhận đúng 2 `journal_entry`/2 `ledger_event` (không phải 4 — không có race window nào lách
qua UNIQUE được, cũng không phải 0 — không có false-negative nào).

**Kết quả: PASS — không tìm thấy race window.** UNIQUE `(company_id, day_index, idempotency_key)`
của Postgres tự serialize đúng dưới tải đồng thời thật — xác nhận rủi ro #2 ("bảo vệ thật khi dùng
`PostgresLedgerStore` thật") đúng như Tech Lead tự khai, kể cả dưới concurrency thật (không chỉ
retry tuần tự như test cũ của Tech Lead).

### 2.3. Dọn dẹp dữ liệu test

Dùng đúng pattern Tech Lead đã thiết kế (`companyId` riêng khoảng `>= 950000`, khác khoảng
`>= 900000` của `PostgresLedgerPersistenceIntegrationTests` để 2 class test không tranh company_id,
`IAsyncLifetime.DisposeAsync` tạm tắt trigger `reject_mutation()`/DELETE/bật lại). Đã verify bằng
tay: chạy `SELECT COUNT(*) FROM ledger_event WHERE company_id >= 900000` sau khi chạy toàn bộ suite
nhiều lần — kết quả **0**, không còn rác (test tạm dùng để verify đã xoá khỏi code nộp, không có
trong `QaLedgerPersistenceRiskTests.cs` cuối cùng).

## 3. Kết quả chạy test sau khi thêm test QA

```
dotnet test CapitalPulse.slnx --logger "console;verbosity=normal"
  CapitalPulse.Sim.Tests.dll             -> Total: 117. Passed: 117. Failed: 0.  (116 cũ + 1 QA mới)
  CapitalPulse.Infrastructure.Tests.dll  -> Total: 14.  Passed: 14.  Failed: 0.  (12 cũ + 2 QA mới)
```

**Tổng: 131/131 PASS** (128 cũ của Tech Lead + 3 test QA mới — lưu ý: 2 test Infrastructure mới
+ 1 test Sim mới = 3, không phải 4, vì phần "idempotency delegation" chỉ thêm 1 test Sim, không
thêm test Infrastructure riêng cho mục này — xem mục 2.1).

Chạy lại test mới 3 lần riêng (`--filter "FullyQualifiedName~QaLedgerPersistenceRiskTests"`) — PASS
cả 3 lần, không flaky (thời gian 76-84ms cho test race condition, ổn định).

## 4. Bug/Finding mới (tiếp theo BUG-001 của lượt trước)

**Không phát hiện bug mới (Critical/Blocker/Major) ở phạm vi kiểm thử lượt này.**

| Mã | Mức độ | Mô tả |
| :--- | :--- | :--- |
| BUG-001 | Critical (đã ghi nhận lượt trước, **CHƯA fix, đúng theo thiết kế**) | `LedgerSystem.PostFnbSale` không tự kiểm tra trùng `orderId` trong-RAM — **vẫn đúng/tái hiện được** với `InMemoryLedgerStore` (xem test mới §2.1 — xác nhận lại từ góc nhìn "idempotency là trách nhiệm ủy thác cho Infrastructure, không phải invariant Domain/Application"). Chỉ được bảo vệ thật khi dùng `PostgresLedgerStore` thật qua UNIQUE DB (đã kiểm chứng PASS §2.2b kể cả dưới race condition thật). **Đây là quyết định kiến trúc có chủ đích (đẩy trách nhiệm xuống Infrastructure), không phải lỗi chưa fix** — nhưng QA nhắc lại: nếu BA/Tech Lead chấp nhận framing này, cần ghi rõ **"ILedgerStore implementation PHẢI enforce uniqueness"** là 1 điều kiện hợp đồng bắt buộc (contract), không chỉ là ghi chú XML doc rải rác — khuyến nghị thêm vào `ILedgerStore` XML doc trực tiếp (xem §2.1). |
| BUG-002 | **Không phải bug** — Observation/Minor, ghi nhận để theo dõi | `PostgresLedgerStore`/`JournalEntry`/`JournalLine` không validate `AccountCode` hợp lệ ở tầng Domain/Application TRƯỚC khi ghi — chỉ bị chặn ở FK tầng DB, lỗi xảy ra **muộn** (bước 3/3 trong transaction). Transaction rollback **ĐÚNG** (đã kiểm chứng PASS §2.2a), nên KHÔNG có hậu quả dữ liệu sai — chỉ là độ trễ phát hiện lỗi (DB thay vì compile/construct-time). Không chặn bàn giao; cân nhắc thêm validation sớm nếu `AccountCode` được mở rộng động trong tương lai (xem §2.2a). |

Rủi ro #1 (chưa wire `PostFnbSale` vào `AdvanceTick()`) và #4 (`companyId` 1:1 constructor) **không
thuộc phạm vi kiểm thử được bằng test tự động ở lượt này** (là nợ kỹ thuật/quyết định thiết kế chưa
có code để test — không có hành vi sai để viết test chống hồi quy) — QA xác nhận đã đọc và đồng ý
đây là rủi ro đã biết, cần theo dõi ở lượt code tiếp theo khi `LedgerSystem` được wire vào tick loop
thật.

## 5. Kết luận

**PASS (có điều kiện — Conditional Pass)**, cụ thể:

- Build/test Tech Lead tự khai (128/128) — **xác nhận đúng, độc lập**.
- 3 test QA mới (rollback atomicity khi lỗi giữa transaction, race condition UNIQUE thật, idempotency
  delegation với bằng chứng trực tiếp) — **PASS cả 3, không phát hiện bug Critical/Blocker/Major
  mới**.
- Không có bug nào đủ nghiêm trọng để **chặn bàn giao** theo tiêu chí của QA (không có Critical/
  Blocker mới; BUG-001 là rủi ro kiến trúc đã biết và được chấp nhận có chủ đích, không phải lỗi
  chưa fix bất ngờ).
- Điều kiện để chuyển "Pass" hoàn toàn (không còn "Conditional"): BA/Tech Lead xác nhận bằng văn bản
  (không chỉ comment code) rằng **"idempotency là trách nhiệm của `ILedgerStore` implementation,
  không phải của `LedgerSystem`"** là quyết định kiến trúc CHÍNH THỨC (tương tự DEC-091..094 đã có)
  — hiện mới là ghi chú/XML doc của Tech Lead, chưa có DEC số chính thức trong
  `04_technical_architecture_spec.md`. Nếu không xác nhận, BUG-001 phải được coi là Critical CHƯA
  fix và KHÔNG được bàn giao.
- Rủi ro #1 (chưa wire tick loop) và #3 (chưa load-test connection-per-call) vẫn là nợ kỹ thuật đã
  biết, không chặn bàn giao phạm vi hiện tại nhưng PHẢI giải quyết trước khi `LedgerSystem` được gọi
  từ `AdvanceTick()` thật hoặc trước khi tăng tải sản xuất.

QA **KHÔNG tự nghiệm thu nghiệp vụ** — báo cáo này chỉ xác nhận trạng thái chất lượng kỹ thuật, bàn
giao cho BA quyết định nghiệm thu cuối cùng.
