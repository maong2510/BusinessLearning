# Test Summary Report — M0 Ledger Outbox (Nối `LedgerSystem` vào tick loop bằng Outbox Pattern)

**Người kiểm thử**: QA/Test Engineer. **Phạm vi bàn giao được kiểm thử**: Tech Lead nối
`LedgerSystem` vào `SimulationKernel` qua Outbox Pattern (`LedgerOutbox`/`PendingFnbSale`/
`SimulationKernel.FlushLedgerOutboxAsync`), giữ `AdvanceTick()` hoàn toàn sync — theo mô tả bàn giao
trong `src/README.md` mục "MỚI LƯỢT NÀY — Nối `LedgerSystem` vào tick loop bằng Outbox Pattern".
Báo cáo này **không ghi đè** `TEST_REPORT_M0_LEDGER.md`/`TEST_REPORT_M0_LEDGER_PERSISTENCE.md` (báo
cáo 2 lượt trước, vẫn giữ nguyên).

## 1. Xác nhận độc lập kết quả build/test Tech Lead tự khai

Chạy độc lập (không tin báo cáo tự khai), môi trường: Postgres 18 local đang chạy, `src/.env.local`
có sẵn.

```
cd src
dotnet build CapitalPulse.slnx   -> Build succeeded. 0 Warning(s). 0 Error(s).
dotnet test CapitalPulse.slnx --logger "console;verbosity=normal"
  CapitalPulse.Sim.Tests.dll             -> Total: 121. Passed: 121. Failed: 0.
  CapitalPulse.Infrastructure.Tests.dll  -> Total: 15.  Passed: 15.  Failed: 0.
```

**Kết luận: XÁC NHẬN ĐÚNG 136/136 (121 Sim + 15 Infrastructure) như Tech Lead tự khai** — không có
sai lệch. Chạy lại 2 lần, không flaky.

(Về chênh lệch số liệu 105→116→117 mà Tech Lead tự ghi nhận "chưa truy nguyên được": KHÔNG thuộc
phạm vi điều tra của báo cáo này theo yêu cầu nhiệm vụ — chỉ xác nhận số liệu hiện tại 121/15 là
đúng, đã làm ở trên.)

## 2. Phạm vi QA kiểm thử bổ sung (lượt này)

Tập trung đúng 2/4 rủi ro Tech Lead tự khai trong mục "MỚI LƯỢT NÀY — Nối `LedgerSystem` vào tick
loop bằng Outbox Pattern" §5 ("Rủi ro/hạn chế đã biết") — rủi ro #1 (company mismatch, quan trọng
nhất về tính đúng nghiệp vụ) và rủi ro #4 (dead-letter/crash giữa batch). Rủi ro #2 (chưa có ngưỡng
cảnh báo outbox phình to) và #3 (chưa có `ISimSystem` thật enqueue) là nợ kỹ thuật/thiếu tính năng,
không có hành vi sai để viết test chống hồi quy — QA xác nhận đã đọc, ghi nhận, không kiểm thử thêm.

### Test mới — `CapitalPulse.Sim.Tests/Application/Simulation/QaLedgerOutboxRiskTests.cs` (2 test)

**a) `FlushLedgerOutboxAsync_PendingSaleCompanyIdMismatchesLedgerSystemCompany_SilentlyPostsIntoWrongCompanyLedger_BUG003`**

Tạo 1 `LedgerSystem` với `companyId = 100`, enqueue vào `LedgerOutbox` 1 `PendingFnbSale` có
`CompanyId = 200` (KHÁC hẳn), rồi gọi `kernel.FlushLedgerOutboxAsync(ledgerSystem)`.

**Kết quả quan sát THỰC TẾ** (đọc code xác nhận trước, sau đó chứng minh bằng test chạy thật):
- `FlushLedgerOutboxAsync` gọi `ledgerSystem.PostFnbSale(tick, orderId, channel, inputs, ct)` —
  **không truyền `sale.CompanyId` đi đâu cả**. `LedgerSystem.PostFnbSale` cũng **không nhận tham số
  `companyId`** — nó luôn dùng field riêng `_companyId` (được gán 1 lần duy nhất ở constructor của
  chính `LedgerSystem` instance, tức 100 trong test).
- Item được coi là **`Succeeded`** (không throw, không có trong `Failed`) — `result.Failed` rỗng.
- Mọi `LedgerEvent` thực sự ghi vào `ILedgerStore` đều mang `CompanyId = 100` (company của
  `ledgerSystem`) — **không có bản ghi nào mang `CompanyId = 200`** (company thật của
  `PendingFnbSale`).
- Không có exception, không có warning, không có field nào trong `LedgerOutboxFlushResult` cho biết
  có sự không khớp company.

**Kết luận: BUG-003 (Critical) — xác nhận.** `FlushLedgerOutboxAsync` **âm thầm post nhầm company**
khi `PendingFnbSale.CompanyId` khác company của `LedgerSystem` instance được truyền vào — đúng như
rủi ro #1 Tech Lead tự khai, và hành vi thực tế là **trường hợp xấu nhất có thể** (không chặn, không
cảnh báo, ghi sai sổ sách tài chính của company khác). Xem chi tiết mức độ ở mục 3 dưới.

**b) `FlushLedgerOutboxAsync_SecondItemThrowsInfrastructureStyleException_ThirdItemStillProcessed_NoBatchCrash`**

Batch 3 item (`ORD-BEFORE-FAULT`, `ORD-INFRA-FAULT`, `ORD-AFTER-FAULT`) qua 1 `ILedgerStore` giả lập
ném `TimeoutException` (lỗi hạ tầng, KHÔNG phải `PostgresException`/UNIQUE như test "skip-and-collect"
cũ của Tech Lead) đúng cho item thứ 2.

**Kết quả quan sát THỰC TẾ**: `FlushLedgerOutboxAsync` dùng `catch (Exception ex)` — bắt **MỌI** loại
exception (không phân biệt lỗi nghiệp vụ per-item và lỗi hạ tầng giả lập). Item 1 và item 3 vẫn
`Succeeded` (2/2), item 2 vào `Failed` với đúng `TimeoutException` gốc (không bị bọc lại). Outbox vẫn
drain hết (`PendingCount == 0`), không có item nào "kẹt" lại. `LedgerSystem.Entries` có đúng 4 bút
toán (2 đơn hợp lệ × 2 bút toán HotPot DineIn) — item lỗi không để lại dấu vết.

**Kết luận (finding, KHÔNG phải bug)**: Chính sách "skip-and-collect" của
`FlushLedgerOutboxAsync` **áp dụng cho MỌI loại `Exception`**, không chỉ lỗi nghiệp vụ cụ thể
(`PostgresException`/`LedgerViolationException`) — đây là do `catch (Exception ex)` không có filter
theo type. Điều này nghĩa là:
- Với lỗi "giữa batch" dạng **transient/per-call** (timeout 1 lần, 1 item cụ thể không ghi được) —
  batch **KHÔNG crash**, các item khác (bao gồm SAU item lỗi) vẫn được xử lý đúng như README mô tả
  cho lỗi nghiệp vụ. README mô tả rủi ro #4 có hơi rộng hơn thực tế: `catch` hiện tại **đã** xử lý
  được cả lỗi hạ tầng per-item dạng exception đồng bộ, không chỉ lỗi nghiệp vụ.
- Rủi ro "mất item chưa xử lý" mà README ghi nhận (rủi ro #4) chỉ còn đúng cho trường hợp
  **`FlushLedgerOutboxAsync` tự nó không chạy được tới hết vòng `foreach`** — ví dụ: (i) tiến trình
  `dotnet`/SimHost crash cứng (process kill, OOM, mất điện) giữa 2 lần gọi `AppendAsync`, hoặc (ii)
  `ct.ThrowIfCancellationRequested()`/`OperationCanceledException` do `ct` bị hủy — **vẫn bị
  `catch (Exception ex)` bắt lại** (vì `OperationCanceledException` cũng là `Exception`), nên thực
  tế **ngay cả cancellation cũng không làm dừng vòng lặp `foreach`** — các item SAU vẫn được thử xử
  lý tiếp dù `ct` đã bị hủy (không có `ct.ThrowIfCancellationRequested()` nào ở đầu mỗi lần lặp để
  dừng sớm có chủ đích). Rủi ro thực sự còn lại chỉ là **process-level crash** (ngoài khả năng
  catch được bằng C# exception), đúng như Tech Lead ghi — nhưng mô tả "OperationCanceledException
  làm crash giữa batch" trong README (rủi ro #4) là **KHÔNG đúng với code hiện tại** (code bắt được
  cả loại này, không dừng batch) — QA khuyến nghị Tech Lead cập nhật lại mô tả rủi ro #4 cho chính
  xác hơn (không phải bug, chỉ là mô tả rủi ro rộng hơn hành vi thực tế một chút).

### Dọn dẹp dữ liệu test

Cả 2 test mới đều dùng fake `ILedgerStore` trong-RAM (`RecordingLedgerStore`/
`InfrastructureFaultInjectingLedgerStore`), KHÔNG nối Postgres — không cần dọn dẹp dữ liệu DB.

## 3. Kết quả chạy test sau khi thêm test QA

```
dotnet test CapitalPulse.slnx --logger "console;verbosity=normal"
  CapitalPulse.Sim.Tests.dll             -> Total: 123. Passed: 123. Failed: 0.  (121 cũ + 2 QA mới)
  CapitalPulse.Infrastructure.Tests.dll  -> Total: 15.  Passed: 15.  Failed: 0.  (không đổi)
```

**Tổng: 138/138 PASS** (136 cũ của Tech Lead + 2 test QA mới). Chạy riêng
`--filter "FullyQualifiedName~QaLedgerOutboxRiskTests"` 2 lần — PASS cả 2 lần, không flaky
(~2-35ms/test, ổn định, không phụ thuộc Postgres).

## 4. Bug/Finding mới (tiếp theo BUG-001, BUG-002 của các lượt trước)

| Mã | Mức độ | Mô tả |
| :--- | :--- | :--- |
| **BUG-003** | **Critical** | `SimulationKernel.FlushLedgerOutboxAsync` KHÔNG đối chiếu `PendingFnbSale.CompanyId` của từng item với company thực sự của `LedgerSystem` instance được truyền vào Flush — nếu khớp sai (ví dụ outbox dùng chung cho nhiều company trong 1 shard mà caller lỡ truyền sai `LedgerSystem`, hoặc bug ở nơi điều phối/định tuyến outbox→LedgerSystem tương lai), đơn hàng của company A bị **ghi nhận ÂM THẦM vào sổ sách của company B** — không throw, không log, không có cờ cảnh báo nào trong `LedgerOutboxFlushResult`. Đây là sai lệch số liệu tài chính thật giữa 2 công ty (vi phạm bất biến "không ghi sai company", R3 điều lệ QA) — mức Critical vì hậu quả là báo cáo tài chính/KPI sai cho CẢ HAI company (company A thiếu doanh thu, company B dư doanh thu không phải của mình) mà không có cách nào tự phát hiện bằng kiểm tra ΣDr=ΣCr (bút toán vẫn cân bằng bình thường, chỉ sai *company nào* sở hữu bút toán đó). **Tái hiện**: test `FlushLedgerOutboxAsync_PendingSaleCompanyIdMismatchesLedgerSystemCompany_SilentlyPostsIntoWrongCompanyLedger_BUG003` (`CapitalPulse.Sim.Tests/Application/Simulation/QaLedgerOutboxRiskTests.cs`) — `ledgerSystem` company=100, `PendingFnbSale.CompanyId`=200, orderId="ORD-CROSS-COMPANY", tick=10, HotPot DineIn inputs, không cần seed RNG (deterministic). **Khuyến nghị fix**: `FlushLedgerOutboxAsync` nên thêm guard `if (sale.CompanyId != ledgerSystem.CompanyId) throw/collect vào Failed` ngay đầu vòng lặp mỗi item (cần expose `LedgerSystem.CompanyId` ra public trước, hiện là field private `_companyId`). |
| Finding (không phải bug) | — | Rủi ro #4 README ("flush có thể crash giữa batch do lỗi hệ thống") mô tả rộng hơn hành vi thực tế: `catch (Exception ex)` của `FlushLedgerOutboxAsync` bắt **MỌI** `Exception` (bao gồm lỗi hạ tầng giả lập như `TimeoutException`/`InvalidOperationException`, và cả `OperationCanceledException` do hủy `ct`) — batch **KHÔNG dừng/crash** giữa đường với bất kỳ loại exception đồng bộ nào, các item sau vẫn được xử lý theo đúng chính sách "skip-and-collect". Rủi ro "mất item" chỉ còn thực sự đúng với **process-level crash** (kill/OOM, ngoài khả năng bắt bằng C# exception) — khuyến nghị Tech Lead làm rõ lại mô tả rủi ro #4 trong README để không gây hiểu nhầm là code hiện tại dễ "crash giữa batch" với lỗi logic/hạ tầng thông thường. **Tái hiện**: test `FlushLedgerOutboxAsync_SecondItemThrowsInfrastructureStyleException_ThirdItemStillProcessed_NoBatchCrash` (cùng file). |

Rủi ro #2 (chưa có ngưỡng cảnh báo outbox phình to) và #3 (chưa có `ISimSystem` thật enqueue) **không
thuộc phạm vi kiểm thử được bằng test tự động ở lượt này** — là thiếu tính năng/nợ kỹ thuật, không có
hành vi sai cụ thể để viết test chống hồi quy. QA xác nhận đã đọc XML doc + README, đồng ý đây là rủi
ro đã biết, cần theo dõi ở lượt code tiếp theo.

## 5. Kết luận

**FAIL — KHÔNG đạt tiêu chí thoát để bàn giao cho BA.**

- Build/test Tech Lead tự khai (136/136) — **xác nhận đúng, độc lập**.
- 2 test QA mới (company mismatch, crash giữa batch) — cả 2 **PASS về mặt kỹ thuật** (test tự viết
  chạy đúng như kỳ vọng đã tính tay), nhưng **PHÁT HIỆN 1 BUG MỚI MỨC CRITICAL (BUG-003)**.
- Theo nguyên tắc làm việc của QA ("chặn việc bàn giao nếu còn bug Critical hoặc Blocker"), **BUG-003
  CHẶN bàn giao**. Đây không phải lỗi lý thuyết: outbox Pattern được thiết kế RÕ RÀNG để dùng chung
  1 `LedgerOutbox` cho "1 hoặc nhiều `ISimSystem`" (XML doc `LedgerOutbox`), và README mục rủi ro #1
  đã tự nhận "nếu 1 outbox dùng chung cho nhiều company trong 1 shard... CHƯA làm ở lượt này" — nghĩa
  là kịch bản multi-company KHÔNG phải trường hợp biên hiếm gặp mà là hướng mở rộng ĐƯỢC DỰ KIẾN
  trước (SimHost thật, nhiều company/shard) — và khi hướng đó xảy ra, lỗi cấu hình/định tuyến nhỏ
  (truyền sai `LedgerSystem` instance) sẽ gây sai lệch sổ sách tài chính GIỮA 2 NGƯỜI CHƠI KHÁC NHAU
  mà KHÔNG CÓ CÁCH NÀO tự phát hiện (ΣDr=ΣCr vẫn đúng, chỉ sai *ai sở hữu* bút toán).
- Finding về rủi ro #4 — không phải bug, chỉ là README mô tả rủi ro rộng hơn hành vi thực tế một
  chút; không ảnh hưởng quyết định Pass/Fail.
- **Điều kiện để chuyển "Pass"**: Tech Lead thêm guard đối chiếu `PendingFnbSale.CompanyId` với
  company của `LedgerSystem` (throw hoặc đưa vào `Failed` có lý do rõ ràng, KHÔNG được âm thầm post
  nhầm) trong `FlushLedgerOutboxAsync`, kèm test chống hồi quy riêng (có thể tái dùng chính test
  BUG-003 ở trên sau khi đổi assertion từ "chứng minh bug" thành "chứng minh guard chặn đúng"). Sau
  khi fix, QA sẽ kiểm thử lại (không coi là tự động Pass chỉ vì code đổi).

QA **KHÔNG tự nghiệm thu nghiệp vụ** — báo cáo này chỉ xác nhận trạng thái chất lượng kỹ thuật, bàn
giao cho BA quyết định cuối cùng SAU KHI BUG-003 được fix và QA xác nhận lại.

## 6. Xác nhận lần 2 sau fix (BUG-003)

Tech Lead báo đã fix BUG-003 bằng cách: expose `LedgerSystem.CompanyId` (public, chỉ đọc), thêm guard
`if (sale.CompanyId != ledgerSystem.CompanyId) throw new LedgerOutboxCompanyMismatchException(...)`
ngay đầu vòng lặp mỗi item trong `FlushLedgerOutboxAsync`, item bị chặn gom vào `Failed` theo đúng
chính sách skip-and-collect có sẵn. Tech Lead cũng tự sửa lại `QaLedgerOutboxRiskTests.cs` (đổi tên
test BUG-003 thành `..._RejectedAsFailed_NoLedgerEventWrittenToEitherCompany_BUG003Fixed`).

QA **không tin báo cáo tự khai** — xác nhận độc lập lại từ đầu, theo đúng 5 bước yêu cầu.

### 6.1. Đọc lại code — guard có thực sự chạy TRƯỚC I/O không

Đọc `src/CapitalPulse.Sim/Application/Simulation/SimulationKernel.cs`
(`FlushLedgerOutboxAsync`, dòng 166-185):

```csharp
foreach (var sale in pending)
{
    try
    {
        if (sale.CompanyId != ledgerSystem.CompanyId)
        {
            throw new LedgerOutboxCompanyMismatchException(
                sale.CompanyId, ledgerSystem.CompanyId, sale.OrderId);
        }

        await ledgerSystem.PostFnbSale(
            checked((int)sale.Tick), sale.OrderId, sale.Channel, sale.Inputs, ct)
            .ConfigureAwait(false);
        succeeded.Add(sale);
    }
    catch (Exception ex)
    {
        failed.Add(new LedgerOutboxFlushFailure(sale, ex));
    }
}
```

**Xác nhận đúng thứ tự**: so sánh `sale.CompanyId != ledgerSystem.CompanyId` là phép so sánh `int`
thuần (không `await`, không gọi phương thức nào khác) nằm **TRƯỚC** dòng `await
ledgerSystem.PostFnbSale(...)` duy nhất trong block `try`. Nếu mismatch, `throw` xảy ra ngay, dòng
`await PostFnbSale` **không bao giờ được chạy tới** (không có code nào giữa 2 dòng, không có nhánh
nào đi vòng qua check). Không có I/O nào (DB, file, network) nằm trước check này trong toàn bộ thân
vòng lặp. `LedgerSystem.CompanyId` (đọc ở
`src/CapitalPulse.Sim/Application/Ledger/LedgerSystem.cs` dòng 87: `public int CompanyId =>
_companyId;`) chỉ là property đọc field private gán 1 lần ở constructor — không side-effect.

**Kết luận đọc code: guard chạy đúng trước mọi I/O, không có kẽ hở logic nào trong đoạn code này.**

### 6.2. Đánh giá assertion test đã sửa của Tech Lead

Đọc lại `QaLedgerOutboxRiskTests.cs`
(`FlushLedgerOutboxAsync_PendingSaleCompanyIdMismatchesLedgerSystemCompany_RejectedAsFailed_NoLedgerEventWrittenToEitherCompany_BUG003Fixed`):
test này **không chỉ** kiểm tra `Failed[0].Error` là `LedgerOutboxCompanyMismatchException` đúng
loại (điều này KHÔNG tự động chứng minh không có side-effect trước đó, như nhiệm vụ đã cảnh báo) —
nó còn dùng 1 `RecordingLedgerStore` (fake, ghi lại mọi `AppendAsync` được gọi) và assert
`Assert.Empty(store.AppendedEvents)` + `Assert.DoesNotContain(..., e => e.CompanyId ==
ledgerSystemCompanyId)` + company sai — nghĩa là test **có** chứng minh "không có LedgerEvent nào
được ghi", nhưng **chỉ ở mức fake store trong RAM**, không phải Postgres thật. Đây là lý do nhiệm vụ
yêu cầu QA viết thêm 1 lớp bằng chứng độc lập mạnh hơn, không tin vào fake/mock — xem 6.3/6.4.

### 6.3+6.4. Test mới của QA — `PostgresLedgerStore` THẬT, SELECT COUNT THẬT từ Postgres

File mới: `src/CapitalPulse.Infrastructure.Tests/QaLedgerOutboxCompanyMismatchPostgresIntegrationTests.cs`
(2 test, **không sửa** test cũ của Tech Lead, Postgres local thật qua `EnvLocalLoader`,
`PostgresLedgerStore` thật — không fake):

**a) `FlushLedgerOutboxAsync_SingleMismatchedItem_RealPostgres_ZeroRowsInEitherCompany`** — 1
`PendingFnbSale` company lệch hẳn so với `LedgerSystem`, flush qua `PostgresLedgerStore` thật, rồi
SELECT COUNT(*) thật từ `journal_entry`, `ledger_event`, `journal_line` (qua JOIN) ở **CẢ HAI**
company_id (đúng và sai) → **0 ở cả 3 bảng, cả 2 company_id**. Đây là bằng chứng mạnh nhất có thể có:
không qua fake, không qua in-memory list, mà qua chính Postgres thật — xác nhận guard chặn hoàn toàn
trước khi chạm DB (nếu có bug ẩn kiểu "throw sau khi đã gọi 1 phần AppendAsync", test này sẽ phát
hiện ra vì sẽ có ít nhất 1 dòng ở 1 trong 2 company).

**b) `FlushLedgerOutboxAsync_MiddleItemMismatched_RealPostgres_SurroundingValidItemsStillPersisted`**
— batch 3 item: item 1 (`QA-PG-BATCH-BEFORE-001`) company đúng, item 2
(`QA-PG-BATCH-MISMATCH-001`) company lệch, item 3 (`QA-PG-BATCH-AFTER-001`) company đúng. Xác nhận
qua Postgres thật: `journal_entry` của company hợp lệ có đúng 4 bản ghi (2 đơn × 2 bút toán HotPot
DineIn — Sale+Cogs), đối chiếu đúng theo `idempotency_key` cho cả item 1 và item 3 (mỗi đơn đúng 2
bút toán); item 2 bị chặn **không để lại dấu vết nào** ở bất kỳ company nào (kiểm tra bằng
`idempotency_key LIKE 'QA-PG-BATCH-MISMATCH-001:%'` trả về 0 trên toàn hệ thống, và company "sai"
của item 2 có 0 bản ghi journal_entry); bất biến ΣDebit=ΣCredit ở mức database vẫn đúng cho company
hợp lệ. → **Xác nhận chính sách skip-and-collect vẫn giữ nguyên đúng sau fix**: lỗi ở giữa batch
không làm ảnh hưởng item trước/sau.

### 6.5. Kết quả chạy test thật (độc lập, Postgres local đang chạy)

```
cd src
dotnet build CapitalPulse.slnx   -> Build succeeded. 0 Warning(s). 0 Error(s).
dotnet test CapitalPulse.slnx --logger "console;verbosity=normal"
  CapitalPulse.Sim.Tests.dll             -> Total: 123. Passed: 123. Failed: 0.  (không đổi)
  CapitalPulse.Infrastructure.Tests.dll  -> Total: 17.  Passed: 17.  Failed: 0.  (15 cũ + 2 QA mới)
```

**Tổng: 140/140 PASS** (123 Sim + 17 Infrastructure). Chạy riêng
`--filter "FullyQualifiedName~QaLedgerOutboxCompanyMismatchPostgresIntegrationTests"` — PASS cả 2
test (4-47ms/test), có dọn dẹp dữ liệu test qua `DisposeAsync`/`CleanUpTestDataAsync` (dùng khoảng
company_id riêng 920000+, không đụng khoảng của các file test Postgres khác).

### 6.6. Kết luận cuối cùng

**PASS — ĐẠT tiêu chí thoát, có thể chuyển BA nghiệm thu.**

- Guard `sale.CompanyId != ledgerSystem.CompanyId` **xác nhận chạy đúng trước bất kỳ I/O nào** —
  xác nhận bằng cả đọc code (6.1) VÀ bằng chứng Postgres thật (6.3: 0 bản ghi ở cả 2 company,
  qua `PostgresLedgerStore` thật, không fake).
- Chính sách skip-and-collect (item lỗi không ảnh hưởng item trước/sau trong batch) **vẫn đúng sau
  fix**, xác nhận lại bằng Postgres thật (6.4), không chỉ bằng fake store.
- BUG-003 (Critical) — **ĐÃ FIX, xác nhận đóng**. Không phát sinh bug Critical/Blocker mới trong
  phạm vi kiểm thử lần 2 này.
- Finding về rủi ro #4 (mục 4, không phải bug) — vẫn giữ nguyên, không ảnh hưởng quyết định Pass.
- Không còn bug Critical/Blocker nào chặn bàn giao theo nguyên tắc làm việc của QA.

QA bàn giao cho BA nghiệm thu nghiệp vụ.
