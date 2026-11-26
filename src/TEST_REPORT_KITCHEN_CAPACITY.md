# Test Summary Report — `KitchenCapacityCalculator`

**Người kiểm thử:** QA Engineer (độc lập, không tin đặc tả/code, tự tính tay oracle trước khi so
sánh). **Phạm vi:** cơ chế `KitchenCapacityCalculator` (thay thế cảnh báo text DEC-082 cũ), nối vào
`CompanyRuntime`/`CapitalPulse.Demo`, theo bàn giao của Tech Lead (159/159 test tự khai).

---

## 1. Build & Test — xác nhận độc lập

```
dotnet build CapitalPulse.slnx -> Build succeeded. 0 Warning(s). 0 Error(s). (6 project)
dotnet test  CapitalPulse.slnx (lần 1):
  CapitalPulse.Sim.Tests            131/131 PASS
  CapitalPulse.Demo.Tests            11/11  PASS
  CapitalPulse.Infrastructure.Tests  17/17  PASS
  Tổng 159/159 PASS
```

Chạy lại riêng `CapitalPulse.Infrastructure.Tests` lần 2 (kiểm tra rủi ro flaky #9 đã biết, liên
quan `QaLedgerOutboxCompanyMismatchPostgresIntegrationTests` chạy chung solution) — **17/17 PASS**,
không gặp flaky lần nào trong 2 lần chạy của QA. Kết luận: **xác nhận đúng 159/159 như Tech Lead tự
khai**, không phát hiện sai lệch số lượng test.

## 2. Verify tay oracle quan trọng nhất (kịch bản Lẩu Ω=0,40, 1.800 đơn miss)

Tính tay độc lập (không đọc code trước):

```
1.800 × 51.537,5 = 1.800 × 51.537 + 1.800 × 0,5
                 = 92.766.600 + 900
                 = 92.767.500 đ
```

**Khớp tuyệt đối** với oracle Economist §17.6.5 (92.767.500đ). Giá trị `Money` nguyên code trả về
là 92.766.600đ (do CM_delivery đã làm tròn xuống 51.537đ trước khi nhân, mất 900đ = 0,5đ × 1.800
đơn) — đúng y hệt giải thích trong comment test, sai lệch CHỈ do làm tròn Money/long (DEC-090), KHÔNG
phải sai công thức. **Oracle khớp.**

Đã đọc `KitchenCapacityCalculator.cs` dòng-theo-dòng (không chỉ tin test pass): công thức
`CapacityDemand=ΣN_ch×θ_ch`, `CapacityMax=BaselineDineInOrders/U_base`, `ρ=Demand/Max`,
`Ω=max(0,ρ-1)` đúng §17.6.3; phân bổ tổn thất dưới `DineInPriority` (dine-in luôn phục vụ đủ, phần
dư dồn Takeaway rồi Delivery theo tỷ trọng) đúng §17.6.4; CMLoss dùng CM_delivery THƯỜNG (không dùng
CM^eff) đúng DEC-091 bổ sung (C-50, v0.9.3) — khớp XML doc tự khai của Tech Lead.

## 3. Demo thật — 2 kịch bản Playtester (output thật, copy nguyên văn)

### 3a. Theo ĐÚNG kịch bản Tech Lech đã tự chạy trong README (dine-in giữ 20, CỘNG THÊM delivery)

Input: HotPot, Ngày 1 = 20 đơn (0% delivery), Ngày 2 = 28 đơn (8 delivery CỘNG THÊM, dine-in vẫn 20),
Ngày 3 = 40 đơn (20 delivery CỘNG THÊM, dine-in vẫn 20):

```
Ngay 1: DineIn=20, Delivery=0  -> CapacityDemand=20/CapacityMax=20 => rho=100.0% | Omega=0.0%
        CM=2.940.740d (khong dieu chinh)
Ngay 2: DineIn=20, Delivery=8  -> CapacityDemand=28/CapacityMax=20 => rho=140.0% | Omega=40.0%
        [VUOT CONG SUAT BEP] 8 don Delivery mat trang -- mat them 412.296d CM co hoi.
        CM ngay (sau dieu chinh cong suat bep) = 2.940.740d (truoc dieu chinh: 3.353.036d).
Ngay 3: DineIn=20, Delivery=20 -> CapacityDemand=40/CapacityMax=20 => rho=200.0% | Omega=100.0%
        [VUOT CONG SUAT BEP] 20 don Delivery mat trang -- mat them 1.030.740d CM co hoi.
        CM ngay (sau dieu chinh cong suat bep) = 2.940.740d (truoc dieu chinh: 3.971.480d).
```

**Xác nhận ĐÚNG như README:** CM sau điều chỉnh "khóa cứng" ở đúng 2.940.740đ (= CM thuần dine-in) từ
Ngày 2 trở đi — khớp 100% với bảng Tech Lead đã công bố. Đã tự chạy lại, không chỉ tin số liệu
README.

StreetSnack cùng kịch bản (dine-in giữ 20, cộng thêm delivery 0→8→20):

```
Ngay 1: Delivery=0  -> CapacityDemand=20/CapacityMax=31 => Omega=0.0% | CM=434.080d
Ngay 2: Delivery=8  -> CapacityDemand=22/CapacityMax=31 => Omega=0.0% | CM=508.528d (TANG)
Ngay 3: Delivery=20 -> CapacityDemand=26/CapacityMax=31 => Omega=0.0% | CM=620.200d (TANG tiep)
```

**Xác nhận ĐÚNG:** CM Ăn vặt tiếp tục TĂNG qua từng mốc cộng thêm delivery, KHÔNG bị khóa (đúng do
θ_delivery=0,30 thấp + U_base=65% cao hơn hẳn Lẩu) — khớp bảng Tech Lead.

### 3b. [PHÁT HIỆN QUAN TRỌNG] Kịch bản "tự nhiên" nhất của người chơi (giữ nguyên Tổng đơn = 20
mặc định, chỉ tăng %Delivery) — ĐÂY MỚI LÀ ĐÚNG NGHĨA ĐEN yêu cầu nhiệm vụ "Lẩu tăng dần %Delivery
tới >40%"

Input: HotPot, mỗi ngày Tổng đơn = 20 (mặc định, người chơi bấm Enter), chỉ tăng %Delivery 20% →
40% → 41% → 50% → 60% → 80%:

```
Ngay 1 (%Delivery=20%): DineIn=16,Delivery=4  -> CapacityDemand=20/CapacityMax=20 => Omega=0.0%
Ngay 2 (%Delivery=40%): DineIn=12,Delivery=8  -> CapacityDemand=20/CapacityMax=20 => Omega=0.0%
Ngay 4 (%Delivery=50%): DineIn=10,Delivery=10 -> CapacityDemand=20/CapacityMax=20 => Omega=0.0%
Ngay 6 (%Delivery=80%): DineIn=4, Delivery=16 -> CapacityDemand=20/CapacityMax=20 => Omega=0.0%
```

**Ω LUÔN = 0,0% ở MỌI mức %Delivery** (kể cả 80%) khi Tổng đơn giữ nguyên 20 — vì θ_dinein=θ_delivery
=1,00 cho HotPot (bảng số Economist), nên `CapacityDemand = ΣN_ch×θ_ch = TổngĐơn` **không phụ thuộc
tỷ trọng kênh nào cả**, chỉ phụ thuộc TỔNG số đơn. Xem `TestReport §6 BUG-005` bên dưới.

## 4. Kiểm tra biên — ρ=100% đúng ngưỡng

Xác nhận tại Ngày 1 mục 3a (DineIn=20=CapacityMax=20): `rho=100.0% | Omega=0.0%` — **không off-by-one**
(Ω không âm, không dương giả ở biên ρ=100%). Thử thêm biên vừa vượt 1 đơn (DineIn=21, Delivery=0,
Enter %Delivery=4% nhưng do làm tròn số nguyên 4%×21=0,84→0 đơn delivery thực tế, toàn bộ 21 đơn là
dine-in):

```
DineIn=21, Delivery=0 -> CapacityDemand=21/CapacityMax=20 => rho=105.0% | Omega=5.0%
[VUOT CONG SUAT BEP] 0 don Delivery... mat them 0d CM co hoi. CM sau = 3.087.777d (truoc = 3.087.777d).
```

Biên đúng về SỐ (Ω=5,0% đúng công thức `(21-20)/20`), nhưng phát hiện 1 vấn đề UX ở đây — xem BUG-006.

## 5. Kiểm tra "cả hai" cùng lúc — company-mismatch (liên quan BUG-003 cũ)

Chạy chọn `[3]` (cả hai công ty), cùng 1 vòng lặp. Kết quả: HotPot báo đúng CMLoss 412.296đ (CM
Delivery/đơn HotPot = 51.537đ), StreetSnack báo CMLoss khác hẳn dùng đúng CM/đơn của chính nó
(không lẫn giá trị 51.537đ của HotPot). Đã đọc code cấu trúc: mỗi `CompanyRuntime` sở hữu
`_kitchenCapacityCalculator`/`_marginCalculator`/`Profile.BuildInputs` RIÊNG (không instance/state
dùng chung giữa 2 company) — **KHÔNG có đường dẫn nào để trộn CM giữa 2 company**, khác hẳn cơ chế
`LedgerOutbox` cũ (BUG-003) vốn dùng CHUNG 1 outbox giữa nhiều company. **Kết luận: KitchenCapacityCalculator
KHÔNG có lỗi company-mismatch kiểu BUG-003.**

## 6. Bug phát hiện

### BUG-005 — Major — Kịch bản "tự nhiên" nhất của người chơi KHÔNG tái hiện được bài học cốt lõi mà tính năng này được xây để chứng minh

- **Mức độ:** Major (không phải lỗi tính toán — công thức/Money đều ĐÚNG — nhưng phá mục tiêu thiết
  kế chính của tính năng).
- **Tái hiện:** `dotnet run --project CapitalPulse.Demo --no-build`, chọn `[1]` Lẩu Hà Nội, mỗi ngày
  giữ nguyên "Số đơn hôm nay" = Enter (mặc định 20), chỉ tăng "%Delivery" từ 20%→40%→41%→50%→60%→80%,
  "%Takeaway"=0. Input file dùng để tái hiện: 6 vòng lặp `20 / <percent> / 0`.
- **Kết quả thực tế:** `Omega=0.0%` ở MỌI mức %Delivery (kể cả 80%) — cơ chế `KitchenCapacityCalculator`
  KHÔNG BAO GIỜ kích hoạt.
- **Kết quả kỳ vọng:** Theo đúng mục tiêu bàn giao ("Playtester phát hiện bản demo trước đó... người
  chơi không tự 'ngộ ra' được từ số liệu" — mục đích của lượt này là SỬA đúng vấn đề đó), người chơi
  tăng %Delivery theo cách TỰ NHIÊN NHẤT (giữ nguyên Tổng đơn mặc định, chỉ kéo thanh %Delivery lên)
  phải tự thấy hậu quả CM giảm/mất qua số liệu Ω/CMLoss thật.
- **Nguyên nhân gốc:** với HotPot, `θ_dinein = θ_delivery = 1,00` (bảng số Economist, hợp lý về mặt
  kinh tế — 1 suất lẩu tốn đúng 1 suất bếp dù ăn tại chỗ hay giao hàng) → `CapacityDemand = ΣN_ch×θ_ch
  = Tổng số đơn`, hoàn toàn KHÔNG phụ thuộc tỷ trọng kênh. Ω chỉ thay đổi khi TỔNG số đơn thay đổi,
  không phải khi %Delivery thay đổi (trong khi Tổng đơn giữ nguyên). README đã TỰ NHẬN rủi ro này ở
  mục 5 ("BaselineDineInOrdersPerDay=20... nếu dùng 150/ngày Ω sẽ KHÔNG BAO GIỜ kích hoạt") nhưng diễn
  giải SAI bản chất vấn đề thật: vấn đề không chỉ là baseline quá cao, mà là Ω **không hề phụ thuộc
  %Delivery** với bộ θ hiện tại của HotPot ở BẤT KỲ baseline nào — chỉ khi người chơi CHỦ ĐỘNG tăng
  TỔNG số đơn (không phải %Delivery) thì Ω mới tăng. Bảng minh họa "khóa cứng" mà Tech Lead tự chạy
  trong README (mục 3a ở trên) dùng kịch bản "dine-in giữ nguyên 20, CỘNG THÊM delivery" — đây là
  thao tác người chơi phải tự tăng CẢ "Số đơn hôm nay" LẪN %Delivery đồng bộ với nhau (không hiển
  nhiên/không được hướng dẫn trong UI prompt) — khác hẳn thao tác tự nhiên nhất (chỉ kéo %Delivery,
  giữ Tổng đơn mặc định) mà một người chơi mới chắc chắn sẽ thử trước — đúng kịch bản mà
  `PLAYTEST_DEMO_REPORT.md` trước đây đã mô tả người chơi sẽ làm.
- **Tác động:** Mục tiêu bàn giao ("thay cảnh báo text DEC-082 cũ bằng cơ chế SỐ LIỆU THẬT để người
  chơi tự ngộ ra") **không đạt được cho thao tác chơi tự nhiên nhất** — cùng một kiểu trải nghiệm thất
  bại như playtest trước đó đã ghi nhận, chỉ khác là bây giờ không còn cả dòng cảnh báo text để "cứu".
- **Dữ liệu tái hiện đầy đủ:** xem mục 3b ở trên, copy nguyên văn output thật.
- **Khuyến nghị:** KHÔNG phải lỗi code (công thức/`θ` đúng theo bảng Economist) — cần Economist/BA
  xem lại liệu `θ_dinein = θ_delivery = 1,00` của HotPot có đúng ý định hay không (nếu giao hàng lẩu
  THỰC SỰ tốn suất bếp tương đương dine-in thì đúng là Ω sẽ không đổi theo %mix — đây có thể là SỰ
  THẬT kinh tế, không phải bug), và nếu đúng vậy thì UI/hướng dẫn chơi PHẢI đổi cách dẫn dắt người
  chơi tăng TỔNG số đơn thay vì chỉ %Delivery để thấy hiệu ứng, chứ không thể dựa vào đúng thao tác
  "tăng dần %Delivery" như nhiệm vụ yêu cầu kiểm thử.

### BUG-006 — Minor — Dòng cảnh báo "[VUOT CONG SUAT BEP]" hiển thị dù 0 đơn mất / 0đ CMLoss

- **Mức độ:** Minor (cosmetic/UX, không sai số liệu).
- **Tái hiện:** HotPot, 1 ngày duy nhất, Tổng đơn=21, %Delivery=4% (→ làm tròn 0 đơn delivery, toàn
  bộ 21 đơn là DineIn), %Takeaway=0.
- **Kết quả thực tế:**
  ```
  [Cong suat bep] CapacityDemand=21 / CapacityMax=20 => rho=105.0% | Omega=5.0%
  [VUOT CONG SUAT BEP] 0 don Delivery KHONG duoc bep phuc vu kip ... mat them 0d CM co hoi.
  CM ngay (sau dieu chinh cong suat bep) = 3.087.777d (truoc dieu chinh: 3.087.777d).
  ```
- **Kết quả kỳ vọng:** Khi `DeliveryOrdersMissed=0` VÀ `TakeawayOrdersMissed=0` VÀ `TotalCmLoss=0`
  (trường hợp vượt công suất thuần do CHÍNH dine-in gây ra, dưới `DineInPriority` — dine-in luôn được
  phục vụ đủ nên không có kênh nào thực sự mất đơn), KHÔNG nên in dòng cảnh báo "[VUOT CONG SUAT BEP]"
  (gây hiểu lầm có tổn thất trong khi CM trước/sau hoàn toàn bằng nhau).
- **Nguyên nhân:** `Program.cs` chỉ kiểm tra `kitchenCapacity.Overflow.Bps > 0` trước khi in cảnh báo,
  không kiểm tra thêm `TotalCmLoss.IsZero` — đây đúng là hệ quả của giới hạn đã tự khai #3 trong XML
  doc (`DineInOrdersMissed`/balking dine-in CHƯA được mô hình hóa, luôn 0), nhưng UI chưa xử lý đúng
  trường hợp "Ω>0 nhưng không kênh nào mất đơn".
- **Khuyến nghị:** Tech Lead thêm điều kiện `kitchenCapacity.TotalCmLoss.MinorUnits > 0` (hoặc
  `DeliveryOrdersMissed + TakeawayOrdersMissed > 0`) trước khi in khối cảnh báo trong `Program.cs`.

## 7. Kết luận

- Build/test: **159/159 PASS**, xác nhận độc lập đúng như Tech Lead tự khai, không flaky trong các
  lần QA tự chạy.
- Oracle toán học quan trọng nhất (92.767.500đ): **khớp tuyệt đối khi tính tay**, sai lệch Money
  (900đ/1.800 đơn) đúng là do làm tròn, không phải sai công thức.
- Biên ρ=100%: đúng, không off-by-one.
- Company-mismatch kiểu BUG-003 cũ: **không tái diễn** ở `KitchenCapacityCalculator` (kiến trúc mỗi
  company 1 instance riêng).
- Phát hiện **BUG-005 (Major)** — mục tiêu cốt lõi của tính năng (người chơi "tự ngộ ra" qua số liệu
  khi tăng %Delivery) **không đạt được** với bộ `θ` hiện tại của HotPot khi người chơi chỉ tăng
  %Delivery (giữ Tổng đơn mặc định) — đúng là thao tác tự nhiên nhất một người chơi mới sẽ thử, và
  đúng là kịch bản nhiệm vụ yêu cầu QA tái hiện ("Lẩu tăng dần %Delivery tới >40%"). Đây không phải
  lỗi code/công thức mà là khoảng cách giữa "chứng minh được bằng kịch bản tay chọn cẩn thận" (README,
  cộng thêm cả Tổng đơn LẪN %Delivery) và "hành vi thật khi chơi tự nhiên" (chỉ tăng %Delivery).
- Phát hiện **BUG-006 (Minor)** — cảnh báo UI sai ngữ cảnh khi Ω>0 nhưng không ai thực sự mất đơn.

**Kết luận cuối: CONDITIONAL PASS.** Không có bug Critical/Blocker (toàn bộ phép tính CM/Ledger/Money
đều đúng, có thể bàn giao cho BA xem xét số liệu), nhưng **chặn việc coi tính năng "đã đạt mục tiêu
thiết kế"** cho tới khi BUG-005 được Economist/BA xác nhận rõ (nếu θ_dinein=θ_delivery=1,00 là đúng ý
kinh tế, cần sửa lại cách HƯỚNG DẪN/trình bày UI để người chơi tăng đúng biến ảnh hưởng Ω, không chỉ
%Delivery) và BUG-006 được Tech Lead fix (dễ, 1 điều kiện). Khuyến nghị BA tự chạy lại đúng kịch bản
mục 3b trước khi duyệt bàn giao, không chỉ đọc bảng số README (vốn chỉ demo đúng 1 kịch bản tay chọn
sẵn, không phải thao tác tự nhiên nhất).
