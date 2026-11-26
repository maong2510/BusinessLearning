# CAPITAL PULSE 3D — Demo Console (`CapitalPulse.Demo`)

Bản demo THẬT đầu tiên người dùng có thể tự tay chạy và tương tác (chưa có Unity client — đây là
cách duy nhất khả thi ở giai đoạn M0-M1 để tự trải nghiệm simulation core). Mọi số liệu hiển thị đều
tính THẬT qua `MarginBasedCalculator` (qua `LedgerSystem.PostFnbSale`, `CapitalPulse.Sim`), ghi THẬT
xuống Postgres qua `PostgresLedgerStore` (`CapitalPulse.Infrastructure`), rồi được **đọc lại từ
Postgres** để hiển thị — không có số liệu giả/hardcode ở tầng hiển thị.

Minh họa đúng bài học trung tâm của Scope Change Brief #07 (DEC-082, `01_economic_model_spec.md`
§17.3): **Quán lẩu** (`FnbFormat.HotPot`, `deliverySuitability=Thấp`) và **Quán ăn vặt**
(`FnbFormat.StreetSnack`, `deliverySuitability=Cao`) phản ứng khác nhau khi bị đẩy tỷ trọng giao hàng
lên cao — cùng 1 công thức CM, nhưng kết quả %CM theo kênh khác hẳn nhau.

## Yêu cầu trước khi chạy

1. Postgres 18 local đang chạy, đã có database/role theo `src/.env.local` (xem mẫu ở
   `src/README.md` mục "KHÔNG BAO GIỜ commit `src/.env.local`" nếu cần tạo lại file này trên máy
   mới) — hoặc set biến môi trường `CAPITALPULSE_DB_CONNECTION_STRING` trực tiếp.
2. .NET 10 SDK (dự án build bằng SDK 11.0.100 lúc viết README này, runtime `Microsoft.NETCore.App
   10.0.15`).
3. Demo **tự động chạy migration** (`PostgresMigrationRunner`) lúc khởi động nếu schema chưa có —
   không cần chạy migration tay riêng.

## Cách chạy

```bash
cd src
dotnet run --project CapitalPulse.Demo
```

Luồng tương tác:

1. Chọn công ty: `[1]` Lẩu Hà Nội, `[2]` Ăn vặt Hà Nội, `[3]` Cả hai (mặc định, Enter).
2. Mỗi "ngày" (Enter để tiếp tục, gõ `q` + Enter để thoát) = chạy đúng 1440 tick thật qua
   `SimulationKernel.AdvanceTick()` (1 ngày game, `GameCalendar.TicksPerGameDay`). Với mỗi công ty
   đang chọn, nhập:
   - Số đơn hôm nay (Enter = 20).
   - % đơn Giao hàng (Enter = 40).
   - % đơn Mang đi/Takeaway (Enter = 10) — phần còn lại tự động là Dine-in.
3. Cuối ngày: bảng doanh thu/CM/%CM/số đơn theo từng kênh (đọc lại THẬT từ Postgres), dòng tổng, và
   số liệu công suất bếp THẬT (`ρ`/`Ω`/`CMLoss` nếu có — xem mục "Cơ chế KitchenCapacity THẬT" dưới).
4. Bảng "xu hướng" tích lũy các ngày đã chạy TRONG PHIÊN NÀY được in lại sau mỗi ngày.
5. Chạy nhiều "ngày" liên tiếp để xem xu hướng; dữ liệu **không tự xóa** giữa các lần chạy — lần sau
   mở demo lại sẽ tiếp tục từ ngày tiếp theo (xem mục "Dữ liệu demo không tự xóa" dưới).

## Cơ chế KitchenCapacity THẬT (thay cho cảnh báo text `[CANH BAO DEC-082]` cũ)

**Lịch sử:** bản demo trước đây cảnh báo bằng 1 DÒNG TEXT gắn cứng khi Quán lẩu vượt 40% tỷ trọng
Delivery (`[CANH BAO DEC-082]`, ngưỡng theo Brief #07 Mục 5/US-098 AC1) — Playtester phát hiện cách
này KHÔNG tạo ra bài học "tự ngộ ra từ số liệu" (người chơi thậm chí hiểu NGƯỢC, vì %CM đơn lẻ của
Lẩu ở kênh Delivery thực ra CAO hơn Ăn vặt). Dòng cảnh báo text đó **đã bị xóa** — thay bằng
`KitchenCapacityCalculator` (`01_economic_model_spec.md` §17.6, DEC-091): mô phỏng THẬT hiện tượng
tranh chấp công suất bếp giữa các kênh, hiển thị `ρ` (tỷ lệ sử dụng công suất)/`Ω` (tỷ lệ vượt công
suất) THẬT + trừ thêm `CMLoss` THẬT vào CM cuối ngày khi `Ω>0` — xem `src/README.md` mục "MỚI LƯỢT
NÀY — `KitchenCapacityCalculator`" để biết đầy đủ công thức/thiết kế/đối chiếu oracle Economist.

Mỗi "ngày", sau bảng CM theo kênh, demo in thêm:

```
[Cong suat bep] CapacityDemand=<N> / CapacityMax=<M> => rho=<rho>% | Omega=<omega>%
[VUOT CONG SUAT BEP] <k> don Delivery (+ <k2> don Takeaway nếu có) KHONG duoc bep phuc vu kip
(mat truoc khi che bien, khong ton nguyen lieu) -- mat them <CMLoss>d CM co hoi.
CM ngay (sau dieu chinh cong suat bep) = <CM - CMLoss>d (truoc dieu chinh: <CM>d).
```

(dòng `[VUOT CONG SUAT BEP]` chỉ xuất hiện khi **CẢ 2** đúng: `Ω>0` **VÀ** `TotalCmLoss>0`. `Freeform`
không hiển thị dòng này (không áp dụng cơ chế theo §17.6.2 — xem `FnbFormatProfile.
HasKitchenCapacityContention`).

**[ĐÃ FIX] BUG-006 (QA/BA phát hiện, Minor, UAT Conditional Pass mục 4)** — trước đây `Program.cs` chỉ
kiểm tra `Overflow.Bps > 0` (`Ω>0`) trước khi in khối cảnh báo, THIẾU điều kiện `TotalCmLoss>0` — gây
hiển thị cảnh báo SAI NGỮ CẢNH khi `Ω>0` nhưng không kênh nào thực sự bị mất đơn/mất CM (trường hợp
CHÍNH dine-in tự vượt `CapacityMax` dưới `KitchenPriorityPolicy.DineInPriority`, dine-in LUÔN được
phục vụ đủ nên Takeaway/Delivery không mất gì — `TotalCmLoss=0`). **Cách fix:** thêm điều kiện
`kitchenCapacity.TotalCmLoss.MinorUnits > 0` vào `if` trước khi in khối `[VUOT CONG SUAT BEP]` trong
`Program.cs`. Đã thêm unit test oracle xác nhận kịch bản này ở
`KitchenCapacityCalculatorTests.HotPot_DineInAloneExceedsCapacity_OmegaPositive_ButTotalCmLossIsZero_NoChannelActuallyMissed`
(`BaselineDineInOrders=10`, 15 đơn Dine-in, 0 Takeaway/Delivery → `Omega=50%` nhưng `TotalCmLoss=0`) và
đã tự chạy lại demo thật (`dotnet run --project CapitalPulse.Demo --no-build`, Lẩu, 25 đơn Dine-in/0%
Delivery/0% Takeaway, `BaselineDineInOrdersPerDay=20`) xác nhận `Omega=25,0%` nhưng KHÔNG còn in dòng
cảnh báo — đúng hành vi mới.

**`BaselineDineInOrdersPerDay=20`** cho cả 2 công ty demo (`CompanyProfiles.cs`, nay chuyển sang
`CapitalPulse.Presentation.Shared` — xem `src/README.md` mục "Gateway + Web client") — `[GIA DINH]`
hiệu chỉnh riêng của Tech Lead cho QUY MÔ 1 NGÀY DEMO (khác số 4.500/tháng Economist dùng ở quy mô
đầy đủ) — **cần Economist/BA xác nhận lại**, xem `src/README.md`.

### Ví dụ THẬT đã tự chạy — Lẩu Hà Nội (CapacityMax=20, dine-in giữ nguyên 20/ngày, Delivery CỘNG THÊM)

Chạy `dotnet run --project CapitalPulse.Demo --no-build < hotpot_input.txt` (chọn `[1]`, 4 "ngày":
20/0%/0%, 20/40%/10%, 28/29%/0%, 40/50%/0%, rồi `q`) — output THẬT (ngày 1, 3, 4; đã cắt bớt ngày 2 vì
không khác transcript "Ví dụ 1" ở trên):

```
===== NGAY 1 =====
-- Lau Ha Noi (FnbFormat=HotPot) --
  | DineIn     |    20 |     5,000,000 |     2,940,740 |  58.8% |
  | Takeaway   |     0 |             0 |             0 |   0.0% |
  | Delivery   |     0 |             0 |             0 |   0.0% |
  Tong: Doanh thu=5,000,000d | CM=2,940,740d | %%CM=58.8% | Ty trong Delivery=0.0%
  [Cong suat bep] CapacityDemand=20 / CapacityMax=20 => rho=100.0% | Omega=0.0%

===== NGAY 3 ===== (20 dine-in + 8 delivery CONG THEM, khong giam dine-in)
-- Lau Ha Noi (FnbFormat=HotPot) --
  | DineIn     |    20 |     5,000,000 |     2,940,740 |  58.8% |
  | Takeaway   |     0 |             0 |             0 |   0.0% |
  | Delivery   |     8 |     2,000,000 |       412,296 |  20.6% |
  Tong: Doanh thu=7,000,000d | CM=3,353,036d | %%CM=47.9% | Ty trong Delivery=28.6%
  [Cong suat bep] CapacityDemand=28 / CapacityMax=20 => rho=140.0% | Omega=40.0%
  [VUOT CONG SUAT BEP] 8 don Delivery KHONG duoc bep phuc vu kip (mat truoc khi che bien, khong ton
  nguyen lieu) -- mat them 412,296d CM co hoi. CM ngay (sau dieu chinh cong suat bep) = 2,940,740d
  (truoc dieu chinh: 3,353,036d).

===== NGAY 4 ===== (20 dine-in + 20 delivery CONG THEM)
-- Lau Ha Noi (FnbFormat=HotPot) --
  | DineIn     |    20 |     5,000,000 |     2,940,740 |  58.8% |
  | Takeaway   |     0 |             0 |             0 |   0.0% |
  | Delivery   |    20 |     5,000,000 |     1,030,740 |  20.6% |
  Tong: Doanh thu=10,000,000d | CM=3,971,480d | %%CM=39.7% | Ty trong Delivery=50.0%
  [Cong suat bep] CapacityDemand=40 / CapacityMax=20 => rho=200.0% | Omega=100.0%
  [VUOT CONG SUAT BEP] 20 don Delivery KHONG duoc bep phuc vu kip (mat truoc khi che bien, khong ton
  nguyen lieu) -- mat them 1,030,740d CM co hoi. CM ngay (sau dieu chinh cong suat bep) = 2,940,740d
  (truoc dieu chinh: 3,971,480d).
```

**Quan sát (tự xác nhận, không ước lượng):** một khi `Ω>0`, CM SAU điều chỉnh của Lẩu "khóa cứng"
ĐÚNG BẰNG CM thuần dine-in ngày 1 (2.940.740đ) — thêm bao nhiêu đơn Delivery (ngày 3: +8, ngày 4: +20)
cũng KHÔNG tạo thêm 1 đồng CM nào, vì toàn bộ số đơn Delivery cộng thêm đó bị kênh bếp (U_base=100%,
θ_delivery=1,00) loại bỏ 100%.

### Ví dụ THẬT đã tự chạy — Ăn vặt Hà Nội (CapacityMax≈31, CÙNG mức Delivery cộng thêm như Lẩu)

```
===== NGAY 1 ===== (20 dine-in, 0 delivery)
  Tong: Doanh thu=700,000d | CM=434,080d | %%CM=62.0% | Ty trong Delivery=0.0%
  [Cong suat bep] CapacityDemand=20 / CapacityMax=31 => rho=64.5% | Omega=0.0%

===== NGAY 3 ===== (20 dine-in + 8 delivery)
  Tong: Doanh thu=1,260,000d | CM=508,528d | %%CM=40.4% | Ty trong Delivery=28.6%
  [Cong suat bep] CapacityDemand=22 / CapacityMax=31 => rho=71.0% | Omega=0.0%

===== NGAY 4 ===== (20 dine-in + 20 delivery)
  Tong: Doanh thu=2,100,000d | CM=620,200d | %%CM=29.5% | Ty trong Delivery=50.0%
  [Cong suat bep] CapacityDemand=26 / CapacityMax=31 => rho=83.9% | Omega=0.0%

===== NGAY 5 ===== (20 dine-in + 40 delivery -- vuot qua mon hon ca Lau o NGAY 4)
  Tong: Doanh thu=3,500,000d | CM=806,320d | %%CM=23.0% | Ty trong Delivery=66.7%
  [Cong suat bep] CapacityDemand=32 / CapacityMax=31 => rho=103.2% | Omega=3.2%
  [VUOT CONG SUAT BEP] 3 don Delivery KHONG duoc bep phuc vu kip (mat truoc khi che bien, khong ton
  nguyen lieu) -- mat them 27,918d CM co hoi. CM ngay (sau dieu chinh cong suat bep) = 778,402d
  (truoc dieu chinh: 806,320d).
```

**Quan sát (tự xác nhận, không ước lượng):** Ăn vặt hấp thụ Delivery TỐT HƠN HẲN Lẩu ở CÙNG mức tăng
tuyệt đối — CM SAU điều chỉnh tiếp tục TĂNG qua từng ngày (434.080 → 508.528 → 620.200 → 778.402),
KHÔNG bị "khóa cứng" như Lẩu, kể cả khi tỷ trọng Delivery (66,7%) đã cao hơn mức Lẩu từng đạt (50%) —
chỉ mất 3/40 đơn (~3,2% công suất vượt) thay vì mất TRẮNG như Lẩu. Đây chính là bài học Playtester yêu
cầu: người chơi tự THẤY qua số liệu thật rằng Lẩu và Ăn vặt phản ứng khác hẳn nhau với cùng áp lực
giao hàng — KHÔNG qua 1 câu cảnh báo diễn giải sẵn.

## 2 Kịch bản để hiểu đúng 2 bài học (DEC-097, UAT Conditional Pass)

**Bối cảnh (BA xác nhận ở UAT, `src/UAT_KITCHEN_CAPACITY.md` Mục 3, DEC-097):** CM-mix shift (§17.2 —
phí nền tảng/bao bì/ship làm `CM_delivery < CM_dinein`) và Kitchen Capacity Contention (§17.6, DEC-091
— tranh chấp công suất bếp khi TỔNG đơn vượt `CapacityMax`) là **2 cơ chế kinh tế ĐỘC LẬP, không gộp
chung**. Thao tác "chỉ tăng %Delivery, giữ nguyên Tổng đơn" (thao tác tự nhiên nhất) **CHỈ** cho thấy
bài học 1 (CM-mix shift), KHÔNG kích hoạt bài học 2 (`Omega` luôn = 0%). Muốn thấy `Omega` tăng, PHẢI
tăng TỔNG đơn vượt `CapacityMax` (cộng thêm Delivery, không thay thế Dine-in). Dưới đây là 2 kịch bản
chơi TÁCH BIỆT, mỗi kịch bản chỉ minh họa ĐÚNG 1 bài học — chạy riêng từng kịch bản, đừng trộn.

### Kịch bản A — CM-mix shift (giữ nguyên Tổng đơn, chỉ tăng %Delivery)

**Cách nhập mỗi ngày:** "Số đơn hôm nay" **giữ cố định 20** (Enter mặc định), chỉ tăng dần "% đơn Giao
hàng", "% đơn Mang đi" giữ 0. Quan sát: `CM ngày` giảm dần, nhưng dòng `[Cong suat bep] ... Omega=`
**LUÔN LUÔN = 0,0%** suốt cả 4 ngày (vì Tổng đơn không đổi, không ai bị bếp từ chối — chỉ là CM/đơn
kênh Delivery thấp hơn Dine-in do phí nền tảng/bao bì/ship, công thức §17.2).

| Ngày | Số đơn hôm nay | %Delivery | %Takeaway | Kỳ vọng quan sát |
| :-- | :-- | :-- | :-- | :-- |
| 1 | 20 | 0 | 0 | CM cao nhất (100% dine-in), Omega=0% |
| 2 | 20 | 20 | 0 | CM giảm nhẹ, Omega vẫn 0% |
| 3 | 20 | 40 | 0 | CM giảm thêm, Omega vẫn 0% |
| 4 | 20 | 60 | 0 | CM giảm thêm nữa, Omega vẫn 0% |

Chạy riêng từng công ty (chọn `[1]` Lẩu rồi `[2]` Ăn vặt) với CÙNG bảng trên để so sánh: **cả 2 công
ty đều KHÔNG bao giờ thấy `Omega>0` ở kịch bản này** — nhưng %CM Lẩu giảm ÍT hơn %CM Ăn vặt ở cùng mức
%Delivery (vì `CM_delivery` của Lẩu/đơn thực ra CAO hơn Ăn vặt — đừng nhầm "CM/đơn thấp hơn" với
"%CM tụt sâu hơn", 2 chuyện khác nhau, xem oracle `MarginBasedCalculatorTests`).

### Kịch bản B — Kitchen Capacity Contention (giữ Dine-in cố định, CỘNG THÊM Delivery)

**Cách nhập mỗi ngày:** TĂNG DẦN "Số đơn hôm nay" trong khi GIỮ NGUYÊN số đơn Dine-in tuyệt đối (nhập
`%Delivery` sao cho số đơn Delivery = Số đơn hôm nay − 20, số đơn Dine-in LUÔN ra đúng 20) — nghĩa là
CỘNG THÊM Delivery trên nền 20 đơn Dine-in cũ, KHÔNG thay thế. Quan sát: `Omega` tăng dần từ 0% lên
>0%, và khi `Omega>0` thật sự có đơn bị mất (`TotalCmLoss>0`), dòng `[VUOT CONG SUAT BEP]` xuất hiện —
CM "khóa cứng", không tăng thêm dù thêm bao nhiêu đơn Delivery.

**Lẩu Hà Nội** (`CapacityMax=20`, bếp đã chạy sát trần với θ_delivery=1,00/U_base=100%):

| Ngày | Số đơn hôm nay | %Delivery (để DineIn=20) | Delivery cộng thêm | Kỳ vọng quan sát |
| :-- | :-- | :-- | :-- | :-- |
| 1 | 20 | 0 | +0 | Omega=0% (đúng baseline, CapacityDemand=20=CapacityMax) |
| 2 | 28 | 29 (≈8/28) | +8 | Omega=40%, `[VUOT CONG SUAT BEP]` xuất hiện, mất TOÀN BỘ 8 đơn Delivery |
| 3 | 40 | 50 (20/40) | +20 | Omega=100%, mất TOÀN BỘ 20 đơn Delivery, CM khóa cứng ĐÚNG BẰNG CM thuần dine-in ngày 1 |

**Ăn vặt Hà Nội** (`CapacityMax≈31`, hấp thụ Delivery tốt hơn hẳn nhờ θ_delivery=0,30/U_base=65%) —
CÙNG mức Delivery cộng thêm tuyệt đối như Lẩu để so sánh:

| Ngày | Số đơn hôm nay | %Delivery (để DineIn=20) | Delivery cộng thêm | Kỳ vọng quan sát |
| :-- | :-- | :-- | :-- | :-- |
| 1 | 20 | 0 | +0 | Omega=0% |
| 2 | 28 | 29 (≈8/28) | +8 | Omega=0% (CapacityMax=31 còn dư, CM TĂNG tiếp, KHÔNG bị khóa) |
| 3 | 40 | 50 (20/40) | +20 | Omega=0% (CM tiếp tục TĂNG) |
| 4 | 60 | 67 (40/60) | +40 | Omega≈3,2% — chỉ vừa vượt, mất 3/40 đơn (~27.918đ), ẢNH HƯỞNG RẤT NHỎ so với Lẩu |

**Kết luận người chơi cần tự rút ra (đúng DEC-097):** CÙNG 1 mức tăng tuyệt đối số đơn Delivery cộng
thêm, Lẩu bị "khóa cứng" CM gần như ngay lập tức (bếp lẩu dùng chung nồi/sơ chế cho mọi kênh, không
giảm khi mang đi/giao hàng — §17.6.2), còn Ăn vặt hấp thụ tốt hơn NHIỀU (đồ chiên mẻ hàng loạt, 1
basket thêm gần như không tốn thêm suất bếp) — đây CHÍNH LÀ bài học công suất bếp, HOÀN TOÀN khác bài
học CM-mix shift ở Kịch bản A.

### Dễ nhầm nhất — đừng làm thế này

Đừng nhập "giữ Tổng đơn 20, chỉ tăng %Delivery" (Kịch bản A) rồi kỳ vọng thấy `Omega>0` (BUG-005 cũ,
đã kết luận không phải lỗi code — xem `src/UAT_KITCHEN_CAPACITY.md` Mục 3). Muốn thấy `Omega`, PHẢI
tăng Tổng đơn (Kịch bản B). Ngược lại, đừng nhập theo kiểu Kịch bản B rồi kỳ vọng %CM giảm vì lý do
CM-mix shift — ở Kịch bản B, CM giảm (khi có) là vì MẤT ĐƠN (CMLoss), không phải vì CM/đơn kênh
Delivery thấp hơn.

## Dữ liệu demo không tự xóa

2 công ty demo dùng `CompanyId` cố định: **920001** (Lẩu Hà Nội) và **920002** (Ăn vặt Hà Nội) —
KHÁC khoảng `>=900_000`/`>=910_000` mà 2 bộ integration test
(`PostgresLedgerPersistenceIntegrationTests`/`LedgerOutboxFlushPostgresIntegrationTests`) đã dùng,
nên chạy demo và chạy `dotnet test` không đụng dữ liệu của nhau. Dữ liệu demo **CỐ Ý không tự xóa**
giữa các lần chạy, để người dùng thấy xu hướng xuyên nhiều phiên (mỗi lần mở demo lại sẽ tự động
tiếp tục từ ngày kế tiếp, dựa vào `MAX(day_index)` đọc được từ Postgres).

Nếu muốn dọn sạch dữ liệu demo (ví dụ trước khi ghi hình/demo cho người ngoài xem), dùng ĐÚNG kỹ
thuật "tạm tắt trigger `reject_mutation()` (DEC-094), xóa theo `company_id`, bật lại trigger" đã có
sẵn trong `CapitalPulse.Infrastructure.Tests/PostgresLedgerPersistenceIntegrationTests.cs`
(`DisposeAsync`/`CleanUpTestDataAsync`) — **KHÔNG BAO GIỜ** áp dụng cách tắt trigger này cho dữ liệu
sản xuất thật, chỉ dùng cho dữ liệu demo/test trên máy dev local.

## Ví dụ 1 phiên demo THẬT (output thật đã tự chạy, không bịa)

Chạy bằng `dotnet run --project CapitalPulse.Demo --no-build < input.txt` (stdin redirect để tự kiểm
thử không cần gõ tay) — input: chọn "cả hai" công ty, chạy 3 "ngày" với vài tổ hợp số đơn/%kênh khác
nhau, rồi thoát bằng `q`. Output dưới đây là NGUYÊN VĂN (chỉ cắt bớt phần lặp lại để gọn):

```
=========================================================
 CAPITAL PULSE 3D -- DEMO CONSOLE (M0-M1 Simulation Core)
 Lau Ha Noi (HotPot) vs An vat Ha Noi (StreetSnack)
=========================================================
Dang kiem tra/ap dung migration Postgres...
  Schema da day du (khong co migration moi can ap dung).

Dang khoi tao 2 cong ty demo (tiep tuc tu ngay da dung, neu co)...
  OK.

Chon cong ty de chay demo:
  [1] Lau Ha Noi (HotPot, deliverySuitability=Thap)
  [2] An vat Ha Noi (StreetSnack, deliverySuitability=Cao)
  [3] Ca hai (mac dinh, Enter)
Lua chon: 
===== NGAY 1 (phien demo) ===== (gõ 'q' + Enter de thoat, Enter de tiep tuc)

-- Lau Ha Noi (FnbFormat=HotPot) --
  So don hom nay (Enter = 20):   % don Giao hang (Enter = 40):   % don Mang di/Takeaway (Enter = 10):   +------------+-------+---------------+---------------+--------+
  | Kenh       | SoDon | DoanhThu(VND) | CM(VND)       | %CM    |
  +------------+-------+---------------+---------------+--------+
  | DineIn     |    10 |     2,500,000 |     1,470,370 |  58.8% |
  | Takeaway   |     2 |       500,000 |       294,074 |  58.8% |
  | Delivery   |     8 |     2,000,000 |       412,296 |  20.6% |
  +------------+-------+---------------+---------------+--------+
  Tong: Doanh thu=5,000,000d | CM=2,176,740d | %%CM=43.5% | Ty trong Delivery=40.0%
  Xu huong Lau Ha Noi qua cac ngay da chay trong phien nay:
    Ngay | DoanhThu(VND)   | CM(VND)         | %Delivery
       1 |       5,000,000 |       2,176,740 |     40.0%

-- An vat Ha Noi (FnbFormat=StreetSnack) --
  So don hom nay (Enter = 20):   % don Giao hang (Enter = 40):   % don Mang di/Takeaway (Enter = 10):   +------------+-------+---------------+---------------+--------+
  | Kenh       | SoDon | DoanhThu(VND) | CM(VND)       | %CM    |
  +------------+-------+---------------+---------------+--------+
  | DineIn     |     8 |       280,000 |       173,632 |  62.0% |
  | Takeaway   |     8 |       280,000 |       173,632 |  62.0% |
  | Delivery   |     4 |       280,000 |        37,224 |  13.3% |
  +------------+-------+---------------+---------------+--------+
  Tong: Doanh thu=840,000d | CM=384,488d | %%CM=45.8% | Ty trong Delivery=20.0%
  Xu huong An vat Ha Noi qua cac ngay da chay trong phien nay:
    Ngay | DoanhThu(VND)   | CM(VND)         | %Delivery
       1 |         840,000 |         384,488 |     20.0%

===== NGAY 2 (phien demo) ===== (gõ 'q' + Enter de thoat, Enter de tiep tuc)
[... 2 ngay tiep theo, cung dang bang, so lieu da doi chieu khop tuyet doi voi
     MarginBasedCalculatorTests (vi du Lau DineIn CM/don = 147.037d, Delivery CM/don = 51.537d;
     An vat DineIn/Takeaway CM/don = 21.704d, Delivery CM/don = 9.306d — bang tren la DUNG boi
     N_don x CM/don nay) ...]

===== NGAY 4 (phien demo) ===== (gõ 'q' + Enter de thoat, Enter de tiep tuc)

Ket thuc demo. Du lieu da ghi van con trong Postgres (khong tu xoa) -- xem README.md.
```

### Ví dụ ép Delivery = 60% cho Lẩu Hà Nội (thay cho "cảnh báo DEC-082" cũ đã xóa)

**[ĐÃ XÓA]** Dòng `[CANH BAO DEC-082]` gắn cứng trước đây đã bị xóa (xem mục "Cơ chế KitchenCapacity
THẬT" ở trên) — ví dụ dưới đây (ép Delivery=60%, SUBSTITUTION — tổng đơn giữ nguyên 20, KHÔNG cộng
thêm) giờ chỉ hiển thị `ρ`/`Ω` THẬT, KHÔNG còn câu cảnh báo diễn giải:

```
===== NGAY 1 (phien demo) ===== (gõ 'q' + Enter de thoat, Enter de tiep tuc)

-- Lau Ha Noi (FnbFormat=HotPot) --
  So don hom nay (Enter = 20):   % don Giao hang (Enter = 40):   % don Mang di/Takeaway (Enter = 10):   +------------+-------+---------------+---------------+--------+
  | Kenh       | SoDon | DoanhThu(VND) | CM(VND)       | %CM    |
  +------------+-------+---------------+---------------+--------+
  | DineIn     |     8 |     2,000,000 |     1,176,296 |  58.8% |
  | Takeaway   |     0 |             0 |             0 |   0.0% |
  | Delivery   |    12 |     3,000,000 |       618,444 |  20.6% |
  +------------+-------+---------------+---------------+--------+
  Tong: Doanh thu=5,000,000d | CM=1,794,740d | %%CM=35.9% | Ty trong Delivery=60.0%
  [Cong suat bep] CapacityDemand=20 / CapacityMax=20 => rho=100.0% | Omega=0.0%
```

(`CM = 8 × 147.037 + 12 × 51.537 = 1.176.296 + 618.444 = 1.794.740đ` — khớp đúng phép nhân với số
đơn/kênh đọc được từ bảng, xác nhận số liệu đọc từ Postgres đúng, không bịa. `Ω=0` ở đây vì đây là
kịch bản THAY THẾ — tổng 20 đơn giữ nguyên, Delivery chỉ "cướp chỗ" của Dine-in 1-1, không vượt
`CapacityMax` — khác hẳn kịch bản CỘNG THÊM ở mục "Cơ chế KitchenCapacity THẬT" phía trên, nơi `Ω`
thực sự kích hoạt. Đây chính xác là kết luận Economist đã kiểm chứng ở §17.6.5: "2 kịch bản thay thế
gốc KHÔNG kích hoạt nhánh vượt công suất" — chỉ phần CM sụt giảm 35,9% so với 58,8% thuần dine-in ở
đây đến từ CHÊNH LỆCH %CM giữa 2 kênh (mix-shift, công thức `MarginBasedCalculator` đã có từ trước),
KHÔNG phải từ tranh chấp bếp.)

## Rủi ro đã biết / giản lược (xem thêm `src/README.md`)

1. **Báo cáo "CM theo kênh" là 1 câu SQL ad-hoc ở Presentation** (`DailyChannelReportReader.cs`),
   KHÔNG phải 1 ReadModel/Projection chính thức qua `KpiEngineSystem` — chấp nhận được cho demo
   throwaway, cần thay bằng Projection thật trước khi dùng cho SimHost/Gateway production.
2. **1 "ngày" demo = xử lý TOÀN BỘ đơn ở tick đầu tiên của khối 1440 tick**, chưa rải đơn theo giờ
   trong ngày thật (OrderSystem M-11 chưa code) — không ảnh hưởng tính đúng của CM/doanh thu.
3. **[ĐÃ XÓA]** Ngưỡng cảnh báo text 40% (`[CANH BAO DEC-082]`) đã bị XÓA, thay bằng cơ chế
   `KitchenCapacityCalculator` thật — xem mục "Cơ chế KitchenCapacity THẬT" ở trên.
   `BaselineDineInOrdersPerDay=20` (tham số mới thay thế) vẫn là `[GIA ĐỊNH]` cần BA/Chủ dự án/Economist
   xác nhận lại (xem `src/README.md`).
4. **Dữ liệu demo tích lũy không giới hạn** nếu chạy nhiều lần không dọn dẹp — xem mục "Dữ liệu demo
   không tự xóa".
5. Đã phát hiện và fix 1 bug trong lúc tự kiểm thử: vòng lặp vô hạn khi stdin hết (EOF) mà chưa gõ
   `q` — xem `src/README.md` mục "Bug phát hiện (và đã fix)" để biết chi tiết kỹ thuật.
6. **[ĐÃ FIX] BUG-004 (QA phát hiện, Major)** — nhập `% đơn Giao hàng` > 100 (ví dụ 120%) trước đây
   KHÔNG bị chặn/clamp: guard cũ chỉ ép `%Takeaway` về 0 khi tổng > 100%, không ép lại `%Delivery` tự
   thân nếu bản thân nó đã vượt 100% — hậu quả là persist SAI số đơn (nhập "20 đơn" nhưng ra 24 đơn
   Delivery), `DineInCount` âm bị `for (i=0; i<count; i++)` âm thầm nuốt thành 0 không báo lỗi.
   **Cách fix**: tách logic phân bổ kênh ra hàm THUẦN `OrderChannelAllocator.Allocate` (file
   `OrderChannelAllocator.cs`) — clamp CẢ `%Delivery` VÀ `%Takeaway` riêng từng cái về `[0, 100]`
   TRƯỚC KHI cộng, nếu tổng sau clamp vẫn > 100% thì giữ nguyên `%Delivery` người dùng nhập và giảm
   bớt `%Takeaway` cho vừa đủ 100% (giữ hành vi rebalance cũ, chỉ bổ sung bước clamp còn thiếu).
   `Program.cs` giờ in RÕ RÀNG từng điều chỉnh (ví dụ `[CANH BAO] Da dieu chinh % don Giao hang tu
   120% ve 100%...`), không còn âm thầm sửa số. Có `Debug.Assert` + exception bảo vệ đảm bảo tổng 3
   kênh persist LUÔN bằng đúng `SoDon` đã nhập. Unit test đầy đủ ở
   `CapitalPulse.Demo.Tests/OrderChannelAllocatorTests.cs` (project mới `CapitalPulse.Demo.Tests`,
   đã thêm vào `CapitalPulse.slnx`), tái hiện đúng kịch bản QA (`SoDon=20, %Delivery=120,
   %Takeaway=50` → `DineIn=0/Takeaway=0/Delivery=20`, tổng đúng 20, không còn đơn "ảo"). Đã xác nhận
   lại bằng chạy demo thật qua stdin redirect (xem log kiểm chứng trong lịch sử bàn giao).
