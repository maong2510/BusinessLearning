# Test Summary Report — M0 Ledger/SimulationKernel (Clean Architecture refactor)

Người kiểm thử: QA/Test Engineer. Ngày: 2026-11-19. Môi trường: `dotnet --version` = 11.0.100 (SDK),
Windows 11, cùng máy Tech Lead báo cáo. Đã `rm -rf bin obj` cả 2 project trước khi build lại để loại
trừ cache cũ, không tin số liệu tự khai của Tech Lead mà chạy lại độc lập.

## 1. Xác nhận độc lập build/test tự khai của Tech Lead

```
dotnet build  -> Build succeeded. 0 Warning(s). 0 Error(s).
dotnet test   -> Total tests: 105. Passed: 105. Failed: 0.
```

**Kết luận mục 1: ĐÚNG như Tech Lead tự khai.** 105/105 test cũ pass, build 0 lỗi/0 warning, xác
nhận độc lập (không chỉ tin báo cáo).

## 2. Phạm vi đã test thêm (code mới chưa có test của Tech Lead)

Đọc trực tiếp: `Domain/Ledger/{AccountCode.cs, JournalLine.cs, JournalEntry.cs,
LedgerViolationException.cs}`, `Application/Ledger/LedgerSystem.cs`, `Domain/Primitives/Money.cs`,
`Domain/Simulation/{ISimSystem.cs, TimeSystem.cs, WorldState.cs, TickContext.cs}`,
`Application/Simulation/SimulationKernel.cs`. Test mới thêm (11 test case, tất cả PASS sau khi chạy
thật, không tính tay sai):

- `CapitalPulse.Sim.Tests/Domain/Ledger/JournalEntryTests.cs` (7 test) — biên/lỗi của bất biến
  double-entry tại constructor `JournalEntry` (L1 — Sec 6.4): ΣDr≠ΣCr, 1 dòng duy nhất, 1 dòng ghi
  cả 2 bên, số âm, tổng bằng 0, 2 dòng khác `CurrencyCode` trong cùng 1 `JournalEntry`, và 1 test
  đường happy-path xác nhận không throw khi hợp lệ.
- `CapitalPulse.Sim.Tests/Application/Ledger/LedgerSystemIdempotencyTests.cs` (1 test) — minh
  chứng cụ thể Rủi ro #2 (xem BUG-001 dưới).
- `CapitalPulse.Sim.Tests/Application/Simulation/SimulationKernelPipelineOrderTests.cs` (3 test) —
  pipeline nhiều `ISimSystem` (2 fake + `TimeSystem` thật) chạy đúng thứ tự đã khai báo, và 1 test
  phát hiện thêm (xem BUG-002/finding kiến trúc dưới).

Chạy riêng các test mới (10 lần, không flake):

```
dotnet test --filter "FullyQualifiedName~JournalEntryTests | FullyQualifiedName~LedgerSystemIdempotencyTests | FullyQualifiedName~SimulationKernelPipelineOrderTests"
-> Total tests: 11. Passed: 11. Failed: 0.
```

Chạy lại toàn bộ (105 cũ + 11 mới):

```
dotnet test -> Total tests: 116. Passed: 116. Failed: 0.
```

## 3. Bug/finding tìm thấy thật

### BUG-001 — `LedgerSystem.PostFnbSale` không có idempotency, post trùng khi gọi lại cùng `orderId`

- **Mức độ: Critical** (hệ thống ledger tài chính — post trùng tạo ra Doanh thu/Cogs "ảo" ngoài số
  liệu thật, vi phạm trực tiếp bất biến "không tạo/mất tiền ngoài ledger" của điều lệ QA). Mức độ
  kỹ thuật/phạm vi: Tech Lead ĐÃ tự khai báo rủi ro này trước (README "Rủi ro #1"), nên đây là
  **xác nhận có bằng chứng tái hiện được**, không phải phát hiện bất ngờ — nhưng QA vẫn giữ nguyên
  mức Critical theo đúng tác động nghiệp vụ nếu đưa vào production mà chưa fix, không hạ nhẹ vì đã
  được báo trước.
- **Bước tái hiện**: gọi `LedgerSystem.PostFnbSale(tick: 100, orderId: "HP-DUP-001", OrderChannel.DineIn, inputs)`,
  sau đó gọi lại **đúng** `PostFnbSale(tick: 101, orderId: "HP-DUP-001", OrderChannel.DineIn, inputs)`
  (cùng `inputs` = `MarginBasedCalculatorTests.HotPotInputs()`, không seed RNG vì logic thuần
  deterministic).
- **Kỳ vọng (tính tay)**: nếu có idempotency theo `orderId`, `NetDebitMovement(Cogs, VND)` sau 2 lần
  gọi phải vẫn bằng đúng 1 lần `IngredientCost` của đơn Lẩu (95.000đ theo `HotPotInputs()`).
- **Thực tế**: `sut.Entries.Count == 4` (2 bút toán/đơn × 2 lần gọi) và
  `NetDebitMovement(Cogs, VND) == IngredientCost × 2` (190.000đ) — ghi số gấp đôi, không có cảnh
  báo/exception nào ngăn chặn.
- **Dữ liệu/seed tái hiện**: test `PostFnbSale_CalledTwiceWithSameOrderId_PostsDuplicateLedgerEntries_BUG001`
  trong `CapitalPulse.Sim.Tests/Application/Ledger/LedgerSystemIdempotencyTests.cs` — không dùng
  RNG, 100% tái hiện được mọi lần chạy.
- **Khuyến nghị**: Tech Lead lượt sau cần idempotency key (ví dụ `HashSet<string> _postedOrderIds`
  hoặc tốt hơn là tra cứu theo `orderId` trước khi post, ném exception/no-op nếu đã tồn tại) trước
  khi `LedgerSystem` được dùng cho bất kỳ luồng có khả năng retry (mất kết nối giữa request/response
  là tình huống rất thực tế trong multiplayer online).

### Finding kiến trúc mới (chưa từng được khai báo) — `SimulationKernel` không có bộ đếm tick nội tại, phụ thuộc hoàn toàn vào pipeline để "chốt" `WorldState.Tick`

- **Mức độ: Medium** (chưa gây lỗi trong phạm vi bàn giao vì pipeline production hiện tại luôn có
  đúng 1 `TimeSystem`, nhưng là lỗ hổng kiến trúc không có guard, sẽ tái hiện ngay khi thêm system
  thứ 2 mà quên đặt `TimeSystem` hoặc quên thêm nó vào pipeline).
- **Mô tả kỹ thuật**: `SimulationKernel.AdvanceTick()` tính `nextTick = _state.Tick + 1` dựa **hoàn
  toàn** vào giá trị `WorldState.Tick` mà một system nào đó trong pipeline đã tự ghi lại ở tick
  trước (hiện tại chỉ `TimeSystem` làm việc này). Nếu pipeline không chứa bất kỳ system nào ghi lại
  `state.Tick`, mỗi lần gọi `AdvanceTick()` đều tính lại `nextTick = 0 + 1 = 1` — `TickContext.Tick`
  bị "đứng im" ở giá trị 1 mãi mãi, không có exception/cảnh báo nào báo hiệu, có thể gây sai lệch
  determinism âm thầm nếu lượt sau ai đó thêm system kinh tế trước khi thêm lại `TimeSystem` đúng
  vị trí.
- **Bước tái hiện**: tạo `SimulationKernel(pipeline: [mộtFakeSystemKhôngGhiLạiTick])`, gọi
  `AdvanceTick()` 3 lần liên tiếp — `TickContext.Tick` nhận được ở cả 3 lần đều là `1`, và
  `kernel.CurrentState.Tick` sau 3 lần gọi vẫn là `0`.
- **Dữ liệu tái hiện**: test
  `AdvanceTick_PipelineWithoutAnySystemCommittingTick_TickNeverAdvances_ArchitecturalRiskFinding`
  trong `CapitalPulse.Sim.Tests/Application/Simulation/SimulationKernelPipelineOrderTests.cs`.
- **Khuyến nghị**: không chặn bàn giao lần này (nằm ngoài phạm vi đã khai — chỉ có 1 system), nhưng
  nên được Tech Lead ghi nhận làm rủi ro #7 bổ sung khi thêm system thứ 2 trở lên (D-06
  determinism), ví dụ thêm 1 `Debug.Assert`/guard trong `SimulationKernel` xác nhận `state.Tick`
  thực sự tăng sau mỗi `AdvanceTick()`.

### Ghi nhận kỹ thuật (không phải bug) — loại exception khi 2 `JournalLine` khác `CurrencyCode` trong cùng 1 `JournalEntry`

Đã kiểm tra: **bị chặn đúng** theo DEC-022/023 (Money chỉ +/- cùng currency), nhưng cơ chế chặn là
`MoneyCurrencyMismatchException` phát sinh từ `Money.operator+` bên trong constructor của
`JournalEntry`, KHÔNG phải `LedgerViolationException` như các vi phạm double-entry khác. Hành vi
đúng, nhưng cần lưu ý cho caller: bắt `LedgerViolationException` một mình sẽ không bắt được trường
hợp lệch currency. Đã có test xác nhận rõ (`Constructor_MixedCurrencyLines_Throws...`).

## 4. Bất biến hệ thống đã kiểm tra

- ΣDebit = ΣCredit cho mọi `JournalEntry` — đúng, có rào chặn tại constructor (test cũ + test mới
  biên/lỗi).
- Không ghi số âm, không ghi 1 dòng cả 2 bên, không bút toán <2 dòng, không bút toán tổng 0 — đúng,
  đều throw `LedgerViolationException`.
- Không cộng/trừ 2 Money khác `CurrencyCode` — đúng (qua `MoneyCurrencyMismatchException`, xem ghi
  nhận ở mục 3).
- CM suy ra từ ledger khớp tuyệt đối với `MarginBasedCalculator` (not chỉ xấp xỉ) — đúng, giữ
  nguyên từ test Tech Lead, đã chạy lại xác nhận pass.
- "Không tạo/mất tiền ngoài ledger" — **VI PHẠM khi retry cùng `orderId`** → xem BUG-001.

## 5. Phạm vi KHÔNG test (nằm ngoài gói bàn giao, không phải QA bỏ sót)

- 2 `AccountCode` mới (`PaymentProcessingFee`/`ShippingExpenseMerchant`) chưa được Economist xác
  nhận chính thức — QA không tự nghiệm thu nghiệp vụ/đặt tên tài khoản, việc này thuộc BA/Economist.
  QA chỉ xác nhận phần kỹ thuật (mã không trùng, dùng đúng 1 chỗ, dễ sửa) đã đúng như Tech Lead khai.
- Roslyn analyzer ép Dependency Rule lúc compile — chưa có, đúng như README tự khai, không phải lỗi
  phát sinh mới, nằm ngoài phạm vi 1 class library.
- Test determinism multi-tick với nhiều `ISimSystem` kinh tế thật (Demand/Pricing/Order/...) —
  chưa thể test vì các system đó chưa được code (đúng như Rủi ro #3/#4 Tech Lead khai); QA chỉ test
  được hành vi điều phối pipeline bằng fake system (mục 2), không test được tương tác kinh tế thật.

## 6. Kết luận

**CONDITIONAL PASS** — cho mục đích bàn giao sang BA để nghiệm thu nghiệp vụ scope hẹp của lượt này
(Domain/Application layering, `JournalEntry`/`LedgerSystem` cho 1 đơn F&B đơn lẻ, `SimulationKernel`
pipeline tối thiểu), với điều kiện:

1. BUG-001 (Critical) **PHẢI** được Tech Lead fix (thêm idempotency key) **trước khi** bất kỳ luồng
   nào có khả năng gọi lại `PostFnbSale` với cùng `orderId` được đưa vào production/SimHost thật.
   Trong phạm vi lượt này (class library in-memory, chưa có SimHost/network retry thật), QA
   **không** coi đây là Blocker tuyệt đối cho việc bàn giao code sang BA xem xét kiến trúc/nghiệp vụ
   — nhưng đây LÀ Blocker cho bất kỳ lượt tích hợp Gateway/SimHost thật kế tiếp.
2. Finding kiến trúc (Medium) về `SimulationKernel` không có guard tick nên được Tech Lead ghi nhận
   làm rủi ro chính thức cho lượt thêm system thứ 2.
3. Hai `AccountCode` mới vẫn cần Economist/kế toán xác nhận chính thức trước khi dùng cho báo cáo
   thuế/production thật — QA không nghiệm thu nội dung này (việc của BA/Economist), chỉ nhắc lại để
   BA không bỏ qua khi nhận bàn giao.

Không có bug Blocker chặn hoàn toàn việc bàn giao; có đúng 1 bug Critical (BUG-001) nhưng đã được
Tech Lead tự khai báo trước và nằm ngoài khả năng khai thác trong phạm vi code hiện tại (chưa có
SimHost/network thật để retry) — QA quyết định KHÔNG chặn bàn giao sang BA lúc này, nhưng ghi nhận
rõ ràng để BA/Tech Lead không nghiệm thu nhầm là "đã sẵn sàng production".
