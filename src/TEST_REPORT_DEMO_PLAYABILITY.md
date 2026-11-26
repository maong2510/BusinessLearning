# Test Summary Report — Trải nghiệm Demo Console (`CapitalPulse.Demo`)

**Người kiểm thử**: QA (đóng vai "người dùng thật", chủ dự án sắp tự tay chạy demo này).
**Môi trường**: Windows 11, `dotnet --version` = 11.0.100 (SDK), runtime `Microsoft.NETCore.App 10.0.15`,
Postgres 18 local (`capitalpulse_dev`), kết nối qua `src/.env.local` sẵn có trên máy.
**Phạm vi**: `src/CapitalPulse.Demo/` (Program.cs/CompanyRuntime.cs) + build/test toàn solution.
**Tiêu chí Pass**: người dùng KHÔNG rành kỹ thuật có thể tự chạy theo đúng `README.md` mà KHÔNG bị
crash/treo/hiểu nhầm nghiêm trọng — KHÔNG chỉ "unit test xanh".

## 1. Build & Test toàn solution

```
cd src
dotnet build CapitalPulse.slnx   -> Build succeeded, 0 Warning(s), 0 Error(s)
dotnet test CapitalPulse.slnx --logger "console;verbosity=normal"
  CapitalPulse.Sim.Tests.dll             -> Total: 127. Passed: 127. Failed: 0.
  CapitalPulse.Infrastructure.Tests.dll  -> Total: 17.  Passed: 17.  Failed: 0.
```

**Tổng 144/144 PASS**, chạy 1 lần duy nhất đã xanh toàn bộ — KHÔNG gặp lại vấn đề flaky nào trong
`CapitalPulse.Infrastructure.Tests` ở lượt chạy này (không cần chạy lại lần 2).

## 2. Kết quả 5 kịch bản trải nghiệm thật (stdin thật, không chỉ đọc code)

Tất cả chạy bằng `dotnet run --project CapitalPulse.Demo --no-build < <file-input>` (stdin redirect —
tương đương gõ tay từng dòng Enter). Dữ liệu demo đã tích lũy thật qua nhiều lần chạy liên tiếp (đúng
tinh thần "không tự xóa" ghi trong README) — số liệu từng kịch bản dưới đây được tính tay và đối chiếu
độc lập với output thật nhận được.

### Kịch bản A — Lẩu Hà Nội, 4 "ngày" bình thường, %Delivery thấp (15/10/20/16%)

Input gõ: chọn `1`, rồi 4 ngày với (SoDon/%Delivery/%Takeaway) = (20/15/10), (20/10/10), (20/20/10),
(25/18/10).

Output thật (trích Ngày 1, nguyên văn):
```
-- Lau Ha Noi (FnbFormat=HotPot) --
  | DineIn     |    15 |     3,750,000 |     2,205,555 |  58.8% |
  | Takeaway   |     2 |       500,000 |       294,074 |  58.8% |
  | Delivery   |     3 |       750,000 |       154,611 |  20.6% |
  Tong: Doanh thu=5,000,000d | CM=2,654,240d | %%CM=53.1% | Ty trong Delivery=15.0%
```
Kiểm tra tay: DineIn CM = 15 × 147.037đ = 2.205.555đ (khớp). Delivery CM = 3 × 51.537đ = 154.611đ
(khớp). Tổng CM = 2.205.555 + 294.074 + 154.611 = 2.654.240đ (khớp). Cả 4 ngày đều KHÔNG xuất hiện
cảnh báo DEC-082 (đúng kỳ vọng, delivery share 15/10/20/16% đều < 40%).

**Kết quả: PASS.** Số liệu đúng tuyệt đối, không cảnh báo sai, bảng xu hướng cộng dồn đúng theo từng
ngày trong phiên.

### Kịch bản B — Lẩu Hà Nội, %Delivery = 60%

Input gõ: chọn `1`, 1 ngày (20/60/0).

Output thật (nguyên văn):
```
  | DineIn     |     8 |     2,000,000 |     1,176,296 |  58.8% |
  | Takeaway   |     0 |             0 |             0 |   0.0% |
  | Delivery   |    12 |     3,000,000 |       618,444 |  20.6% |
  Tong: Doanh thu=5,000,000d | CM=1,794,740d | %%CM=35.9% | Ty trong Delivery=60.0%
  [CANH BAO DEC-082] Ty trong Delivery (60.0%) vuot nguong khuyen nghi (40%) cho dinh dang Quan lau
  (deliverySuitability=Thap). Day la hau qua SO LIEU, khong chan hanh dong (dung nguyen tac US-098 AC1).
```
Khớp tuyệt đối với ví dụ mẫu Tech Lead ghi trong README (8×147.037 + 12×51.537 = 1.794.740đ).

**Kết quả: PASS.** Cảnh báo DEC-082 xuất hiện đúng, đúng ngưỡng 40%, đúng công ty (Lẩu).

### Kịch bản C — Ăn vặt Hà Nội, %Delivery = 60% (không được cảnh báo)

Input gõ: chọn `2`, 1 ngày (20/60/0).

Output thật (nguyên văn):
```
  | DineIn     |     8 |       280,000 |       173,632 |  62.0% |
  | Takeaway   |     0 |             0 |             0 |   0.0% |
  | Delivery   |    12 |       840,000 |       111,672 |  13.3% |
  Tong: Doanh thu=1,120,000d | CM=285,304d | %%CM=25.5% | Ty trong Delivery=60.0%
```
Kiểm tra tay: DineIn CM = 8 × 21.704đ = 173.632đ (khớp). Delivery CM = 12 × 9.306đ = 111.672đ (khớp).
**KHÔNG có dòng `[CANH BAO DEC-082]`** dù Delivery = 60% — đúng kỳ vọng (cảnh báo chỉ áp dụng cho
`FnbFormat.HotPot`, StreetSnack có `deliverySuitability=Cao` nên không bị gắn cờ).

**Kết quả: PASS.** Không có cảnh báo sai (false positive).

### Kịch bản D — Input sai/biên

| # | Input thật đã gõ | Output/hành vi thật | Đánh giá |
| :-- | :-- | :-- | :-- |
| D1a | `abc`/`xyz`/`-5` (chữ, chữ, số âm) cho So don/%Delivery/%Takeaway | Dùng mặc định 20/40/10 (TryParse fail hoặc `value<0` fallback về default) — không crash | OK |
| D1b | SoDon=`-10` | Dùng mặc định 20 — không crash | OK |
| D1c | %Delivery=`120`, %Takeaway=`50` (SoDon mặc định 20) | **Xem BUG-004 bên dưới** — không crash nhưng số liệu sai | **BUG-004** |
| D2 | Enter trống cho TẤT CẢ (chọn công ty, SoDon, %Delivery, %Takeaway), rồi `q` | Mặc định "Cả hai" (3) + 20/40/10 cho từng công ty, thoát sạch exit code 0 | OK |
| D3 | Gõ `q` ngay tại prompt "So don hom nay" (giữa ngày, không phải đầu ngày) | **KHÔNG thoát** — `q` bị coi là input số không hợp lệ, tự động dùng mặc định 20 rồi tiếp tục bình thường | Minor UX (xem dưới) |
| D4 | EOF ngay lập tức (stdin trống 0 byte, mô phỏng Ctrl+Z/Ctrl+D trước khi gõ gì) | Chọn công ty mặc định "Cả hai" (switch khớp nhánh `_`), vào "NGAY 1", `Console.ReadLine()` trả `null` → thoát vòng lặp ngay, in "Ket thuc demo", **exit code 0** | OK — bug EOF cũ (Tech Lead tự báo đã fix) **xác nhận ĐÃ FIX thật**, không còn vòng lặp vô hạn |

Toàn bộ 2 phút chạy D1-D4, demo **KHÔNG CRASH, KHÔNG TREO** ở bất kỳ tổ hợp input nào, kể cả EOF trần
trụi. Không có exception thô nào văng ra console.

**Kết quả: PASS cho tiêu chí "không crash/treo"**, nhưng phát hiện 1 bug số liệu sai (BUG-004, xem
dưới) khi nhập %Delivery > 100 và 1 điểm UX dễ gây hiểu lầm (không phải bug chặn, ghi nhận riêng).

### Kịch bản E — Chạy 2 lần liên tiếp (tắt rồi mở lại), xác nhận resume đúng

Run 1: chọn `1`, 1 ngày (30/20/10) → output `Ngay 1 | 7,500,000 | 3,838,110 | 20.0%`.
Run 2 (tiến trình MỚI, sau khi Run 1 đã thoát hoàn toàn): chọn `1`, 1 ngày (35/20/10) → output
`Ngay 1 | 8,750,000 | 4,477,795 | 20.0%` — **KHÔNG có dòng `[LOI] ... don khong ghi duoc so`** (nghĩa
là không có xung đột UNIQUE `(company_id, day_index, idempotency_key)`), số liệu Run 2 khác Run 1 rõ
ràng (do input khác), chứng tỏ `day_index` thật đã tăng lên giữa 2 lần chạy, không bị trùng.

**Kết quả: PASS.** Resume qua `MAX(day_index)` hoạt động đúng, không lỗi/trùng ngày giữa 2 phiên.

## 3. Bug tìm thấy

### BUG-004 (Major, KHÔNG chặn bàn giao — nhưng khuyến nghị fix trước khi ghi hình/demo công khai)

**Mô tả**: Validate input `% don Giao hang` ở `Program.cs` (`ReadIntOrDefault`) chỉ chặn số âm
(`value >= 0`), **không có chặn trên (`<= 100`)**. Logic rebalance chỉ xử lý trường hợp
`deliveryPercent + takeawayPercent > 100` bằng cách **ép Takeaway về 0**, nhưng **không ép lại
Delivery** nếu tự bản thân Delivery đã > 100%.

**Bước tái hiện (seed/input cụ thể)**:
1. `dotnet run --project CapitalPulse.Demo --no-build`, chọn `1` (Lẩu Hà Nội).
2. Tại 1 ngày bất kỳ, nhập: `So don hom nay` = `-20` (Enter → mặc định 20 vì âm), `% don Giao hang` =
   `120`, `% don Mang di/Takeaway` = `50`.

**Kết quả THỰC TẾ** (nguyên văn):
```
  So don hom nay (Enter = 20):   % don Giao hang (Enter = 40):   % don Mang di/Takeaway (Enter = 10):   [CANH BAO] Tong %% Giao hang + Takeaway > 100 -- tu dong gioi han Takeaway=0.
  | DineIn     |     0 |             0 |             0 |   0.0% |
  | Takeaway   |     0 |             0 |             0 |   0.0% |
  | Delivery   |    24 |     6,000,000 |     1,236,888 |  20.6% |
  Tong: Doanh thu=6,000,000d | CM=1,236,888d | %%CM=20.6% | Ty trong Delivery=100.0%
  [CANH BAO DEC-082] Ty trong Delivery (100.0%) vuot nguong khuyen nghi (40%)...
```

**Kết quả KỲ VỌNG**: người dùng nhập "20 đơn hôm nay" nên tổng số đơn persist phải là 20 (dù phân bổ
kênh thế nào). Hệ thống **lặng lẽ tạo ra 24 đơn Delivery** (= 20 × 120 / 100, làm tròn xuống) — nhiều
hơn chính con số "20 đơn" người dùng vừa gõ — mà KHÔNG có cảnh báo nào về việc tổng số đơn đã bị thay
đổi. `DineInCount` tính ra âm (`20 - 24 - 0 = -4`) bị `for (i=0; i<count; i++)` âm thầm nuốt thành 0
đơn (không lỗi, không log) thay vì báo lỗi rõ ràng.

**Phân tích nguyên nhân**: `Program.cs` dòng ~95-103 — guard `deliveryPercent + takeawayPercent > 100`
chỉ sửa `takeawayPercent = 0`, chưa clamp `deliveryPercent` về tối đa 100.

**Mức độ**: Major (không phải Critical/Blocker) — vì: (1) KHÔNG crash/treo demo; (2) người dùng vẫn
nhận được 1 dòng `[CANH BAO]` (dù nội dung chưa đủ, không nói rõ Delivery cũng bị vượt trần); (3) chỉ
xảy ra khi gõ %Delivery > 100 — nằm ngoài dải giá trị README hướng dẫn (10-60% trong các ví dụ), nhưng
vẫn là lỗi dễ xảy ra do gõ nhầm thêm 1 số (ví dụ gõ "120" thay vì "20"). Khuyến nghị Tech Lead: clamp
`deliveryPercent`/`takeawayPercent` riêng từng cái về khoảng `[0, 100]` TRƯỚC khi cộng, và nếu tổng vẫn
> 100 sau khi clamp, nên từ chối/nhắc nhập lại thay vì tự "sửa" Takeaway về 0 mà giữ nguyên Delivery sai.

**Không chặn bàn giao** theo đúng tiêu chí (không phải Critical/Blocker, không ảnh hưởng đến trải
nghiệm nếu người dùng theo đúng các ví dụ % trong README).

### Ghi nhận UX (Minor, không phải bug, không chặn)

Gõ `q` tại các prompt nhập số giữa ngày (ví dụ "So don hom nay") **không thoát demo** — bị coi là input
số không hợp lệ và âm thầm dùng giá trị mặc định, demo tiếp tục chạy bình thường. README chỉ nói
`'q' + Enter để thoát` ở đầu mỗi "ngày", không nói rõ `q` KHÔNG hoạt động ở các prompt con — người dùng
không rành kỹ thuật gõ nhầm `q` ở đây có thể hơi bối rối vì ngày vẫn chạy tiếp (không phải lỗi hiển
nhiên gây hại, giá trị mặc định vẫn hợp lý) — khuyến nghị Tech Lead thêm 1 dòng chú thích ngắn trong
README hoặc trong chính output rằng "q" chỉ hoạt động ở đầu mỗi ngày.

## 4. Xác nhận các rủi ro đã biết (#14-17, README `src/README.md`)

- **#15 (Báo cáo CM là SQL ad-hoc)**: xác nhận đúng — `DailyChannelReportReader.cs` đọc lại từ Postgres
  bằng SQL thẳng, không qua Projection chính thức. Không gây lỗi số liệu trong các kịch bản đã test
  (số liệu mọi ngày đều khớp tay), chỉ là nợ kỹ thuật đã ghi nhận đúng, không phải bug ẩn giấu.
- **#16 (Dữ liệu demo không tự xóa)**: xác nhận đúng qua Kịch bản E — dữ liệu tích lũy qua nhiều lần
  chạy, đúng như tài liệu. Không gây lỗi/crash, chỉ cần người dùng biết trước (đã ghi rõ trong README).
- Bug EOF Tech Lead tự báo đã fix: **xác nhận ĐÃ FIX thật** qua Kịch bản D4 (test độc lập bằng input
  rỗng 0 byte) — không còn vòng lặp vô hạn, exit code 0 sạch.

## 5. Kết luận

**CONDITIONAL PASS** — demo ĐỦ ĐIỀU KIỆN để chủ dự án tự tay trải nghiệm theo đúng hướng dẫn
`README.md` (dùng Enter mặc định hoặc các % trong khoảng hợp lý 0-100% như các ví dụ của README):
không crash, không treo, số liệu đúng tuyệt đối đối chiếu tay ở mọi kịch bản A/B/C/E, cảnh báo DEC-082
đúng và không có cảnh báo sai. 144/144 test xanh, không phát hiện flaky.

Điều kiện: đã phát hiện **BUG-004 (Major)** khi nhập `% don Giao hang` > 100 — khuyến nghị Tech Lead
fix TRƯỚC nếu có kế hoạch ghi hình/demo trước người ngoài dự án, hoặc ít nhất CẢNH BÁO trước BA/chủ dự
án bằng miệng: "đừng gõ số % lớn hơn 100 cho phần Giao hàng, demo sẽ ra số liệu sai (không crash)".
Đây KHÔNG phải Critical/Blocker nên **không chặn** việc chủ dự án tự chạy demo lần này theo đúng dải
giá trị README hướng dẫn.

Không có bug Critical/Blocker nào được tìm thấy trong lượt kiểm thử này.
