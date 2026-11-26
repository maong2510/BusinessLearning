---
name: capital-pulse-architecture
description: Dùng skill này mỗi khi viết hoặc sửa code trong src/ (hoặc bất kỳ project .NET nào thuộc CAPITAL PULSE 3D), để tuân thủ Clean Architecture 4 lớp + DDD (Bounded Context/Aggregate Root) + convention thống nhất của dự án (Money nguyên không float, rounding policy, không viết lại công thức kinh tế). Áp dụng trước khi tạo file mới, trước khi đặt namespace, và trước khi báo cáo build/test đã xong.
---

# CAPITAL PULSE 3D — Kiến trúc & Convention bắt buộc

Nguồn gốc: `docs/phase1/04_technical_architecture_spec.md` §19 (v0.9, DEC-091/092/093), §2.1/§2.3,
§3.1-3.4, §6; `docs/phase1/01_economic_model_spec.md` §17 (DEC-089/090). Khi có mâu thuẫn, tài liệu
nguồn (có số DEC) luôn thắng skill này — skill này chỉ là bản tóm tắt thực thi nhanh.

## 1. Dependency Rule 4 lớp (DEC-091) — BẮT BUỘC, không thương lượng

```
Infrastructure ──┐
                 ├──▶ Application ──▶ Domain
Presentation ────┘
```

| Lớp | Được chứa gì | KHÔNG được chứa gì | Namespace |
| :--- | :--- | :--- | :--- |
| **Domain** | Entity, Value Object (Money/Rate/GameCalendar...), Aggregate Root (Company, JournalEntry), Domain Service thuần (MarginBasedCalculator), Domain Event, `ISimSystem` + system thuần (TimeSystem) | Reference tới Application/Infrastructure/Presentation; `UnityEngine`; I/O; `DateTime.Now`/`Stopwatch`; `float`/`double`/`decimal` cho tiền | `CapitalPulse.Sim.Domain.<NhómNghiệpVụ>` (ví dụ `Domain.Primitives`, `Domain.Ledger`, `Domain.Catalog`, `Domain.Fnb`, `Domain.Ordering`, `Domain.Economics`, `Domain.Simulation`, `Domain.Time`) |
| **Application** | Use-case/orchestrator điều phối NHIỀU Domain object (SimulationKernel, LedgerSystem), gọi port/interface chưa biết implementation | Tự định nghĩa công thức kinh tế mới; business rule thuộc Domain | `CapitalPulse.Sim.Application.<NhómUseCase>` (ví dụ `Application.Simulation`, `Application.Ledger`) |
| **Infrastructure** | Adapter cụ thể: Postgres repo, Redis cache, `IDeliveryPlatformAdapter` mock, MessagePack serializer | Business rule | `CapitalPulse.Sim.Infrastructure.<Adapter>` (chưa có code ở M0) |
| **Presentation** | ASP.NET Gateway, Unity client — chỉ đọc ReadModel, format/render, gửi Command | Tự tính kinh tế (`price - cost` ở UI là BUG, không phải style) | `CapitalPulse.Gateway.*`, `CapitalPulse.Client.*` (project riêng, ngoài `CapitalPulse.Sim`) |

**Trước khi tạo file mới:** tự hỏi "object này có Zero dependency không, hay nó điều phối nhiều object khác?" — nếu thuần (entity/VO/1 phép tính không gọi port nào) → Domain; nếu điều phối/orchestrate → Application. Đặt sai namespace là vi phạm nghiêm trọng, không phải "tiểu tiết".

## 2. Bounded Context + Aggregate Root đã chốt (DEC-092, §19.2)

| Bounded Context | Aggregate Root | Ghi chú bắt buộc |
| :--- | :--- | :--- |
| Identity & Player | `Player` (chưa code) | Tách microservice thật (§19.3) — không code trong `CapitalPulse.Sim` |
| Company Operations | `Company` | 1 Aggregate Root DUY NHẤT cho mọi `BusinessModel` (FnB/Retail/PersonalService/Ecommerce/SaaS) — KHÔNG tạo 5 aggregate riêng theo ngành |
| Ledger & Accounting | `JournalEntry` | **Độc lập hoàn toàn** với `Company` — KHÔNG thêm property tham chiếu ngược `Company`/`CompanyId` trực tiếp vào `JournalEntry`/`JournalLine`. Giao tiếp qua Domain Event (`OrderPlaced`, `JournalPosted`) hoặc qua Application orchestrator (`LedgerSystem`), không qua object reference |
| Contract & Market | `Contract` (chưa code) | Phần cưỡng chế (escrow/auto-debit/penalty) PHẢI chạy cùng tick với Ledger (D-11) — không tách network cho phần này |
| Realtime & Notification | `NotificationChannel` (chưa code) | Tách microservice thật — thuần fan-out, không chứa business rule |

Mọi Aggregate Root MỚI phải khai báo rõ thuộc Bounded Context nào trong XML doc, và không được 2 context cùng sở hữu 1 Aggregate Root.

## 3. Microservice — ranh giới hybrid (DEC-093, §19.3)

- `SimHost` (tick loop 28 system, §3.3) là **modular monolith theo shard** — KHÔNG đề xuất tách network cho bất kỳ phần nào chạy trong `AdvanceTick()` (DemandSystem/PricingSystem/LedgerSystem/KpiEngine...). Lý do: phá determinism (D-06) và ngân sách hiệu năng (§8.2).
- Chỉ các context KHÔNG nằm trên tick nóng (Identity, phần CRUD của Contract, Notification, Matchmaking) được thiết kế như microservice thật, giao tiếp qua gRPC/message queue — KHÔNG qua shared DB trực tiếp.
- Khi viết code trong `CapitalPulse.Sim/Domain` hoặc `Application`, giữ ranh giới Bounded Context sạch (namespace đúng, không gọi tắt qua namespace khác) để sau này đổi Infrastructure (in-process → network) mà không phải viết lại Domain/Application.

## 4. Convention bắt buộc đã có trong code — không tự sáng tạo cách khác

1. **Tiền tệ:** chỉ dùng `Money` (bọc `long`, có `CurrencyCode`). **Cấm tuyệt đối** `float`/`double`/`decimal` cho bất kỳ giá trị tiền hoặc công thức kinh tế nào trong `Domain`/`Application`. Mọi phép chia/áp tỷ lệ phải qua `Rate.ApplyTo(Money, Rounding)` hoặc `IntMath.MulDiv(...)` — không viết `/`/`*` trần cho tiền.
2. **Rounding policy (DEC-090):** làm tròn **độc lập từng số hạng** ngay sau khi tính (`Rounding.HalfAwayFromZero` cho hầu hết phép tính tiền), KHÔNG làm tròn một lần ở kết quả cuối. Lý do: mỗi số hạng tương ứng 1 dòng ledger riêng, phải là số nguyên VNĐ độc lập để `ΣDr=ΣCr` không bị vi phạm.
3. **Không viết lại công thức kinh tế ở nơi khác.** Công thức CM (margin-based) chỉ sống trong `Domain/Economics/MarginBasedCalculator.cs`. Bất kỳ nơi nào cần CM (LedgerSystem, ReadModel Builder, KpiEngine...) phải **gọi lại** `MarginBasedCalculator`, không tự viết `price - cost - ...`. Nếu cần breakdown từng số hạng (như `LedgerSystem.PostFnbSale`), phải dùng lại đúng các `Rate.ApplyTo(...)` cùng cách mà calculator dùng, và thêm một guard đối chiếu kết quả cuối với calculator (xem `Application/Ledger/LedgerSystem.cs` làm ví dụ mẫu) — KHÔNG âm thầm để 2 nơi tính CM lệch nhau.
4. **Double-entry bất biến (V-05):** mọi `JournalEntry` phải qua constructor của `Domain/Ledger/JournalEntry.cs` — nó tự throw `LedgerViolationException` nếu `ΣDr≠ΣCr`. Không tạo bút toán bằng cách nào khác (không có "shortcut" cộng thẳng vào số dư).
5. **Determinism (D-06):** không `DateTime.Now`/`Stopwatch`/`System.Random`/`Guid.NewGuid()`/iterate `Dictionary`/`HashSet` trong `Domain`/`Application` của Simulation Core. Không `async`/`Task`/thread pool trong bất kỳ thứ gì chạy trong `AdvanceTick()`.
6. **Mọi số liệu/quyết định kiến trúc quan trọng phải tham chiếu DEC-xxx có trong `01_economic_model_spec.md` hoặc `04_technical_architecture_spec.md`.** Không tự chốt số (tỷ lệ, hằng số, account code mới...) mà không có nguồn — nếu phải tạm đặt một giá trị chưa có DEC, đánh dấu rõ `[GIA DINH]` trong XML doc + ghi vào `src/README.md` mục "cần Economist/BA xác nhận lại", giống cách `AccountCode.PaymentProcessingFee`/`ShippingExpenseMerchant` đã làm.

## 5. Build/test thật trước khi báo cáo xong

- Luôn chạy thật `dotnet build` và `dotnet test` từ `src/` sau khi sửa code — KHÔNG báo cáo "đã xong"/"pass" nếu chưa thực sự chạy và đọc kết quả.
- Nếu tái cấu trúc namespace/folder, phải sửa hết lỗi reference phát sinh ở cả `CapitalPulse.Sim` và `CapitalPulse.Sim.Tests` trước khi coi là hoàn tất.
- Báo cáo số liệu thật (số test pass/fail, số warning) — không ước lượng, không giả định "chắc sẽ pass".
- Khi thêm `ISimSystem` mới vào pipeline, không tự đổi thứ tự 28 system đã chốt ở §3.3 nếu không có lý do + review (đổi thứ tự = đổi golden-master = đổi kết quả kinh tế).
