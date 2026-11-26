# CAPITAL PULSE 3D — PHỐ SỐNG ĐỘNG: VISUAL SPEC CHO WEB 3D (VERTICAL SLICE)

| | |
| :--- | :--- |
| **Tài liệu** | Visual Spec "Phố sống động" (Phase 2 — phần mở rộng của Art Bible) |
| **Phiên bản** | v1.0.2 (v1.0.1 = đồng bộ vòng đối chiếu BA `06_doi_chieu_pho_song_dong.md` §6.4; v1.0.2 = Phụ lục B: avatar + FPP/TPP) |
| **Chủ sở hữu** | Designer 3D / Art Director |
| **Ngày** | 2026-11-20 |
| **Trạng thái** | Nháp để đối chiếu vòng 1I; chưa code |
| **Căn cứ** | Scope Change #09 (`docs/phase1/00i_brief_pho_song_dong.md`, DEC-103..109, Phụ lục A DEC-115..119), vòng đối chiếu BA `docs/phase1/06_doi_chieu_pho_song_dong.md` (DEC-143..150), Scope Change #08 (`00h_brief_platform_web_first.md`, DEC-098..101), `docs/phase2/01_art_bible_visual_spec.md` v1.0 |
| **Quan hệ với Art Bible** | KẾ THỪA. Chỉ khác Art Bible ở các điểm ghi tại §0.2, mỗi điểm có lý do ràng buộc web. Chỗ nào không nhắc là Art Bible v1.0 vẫn thắng |
| **Phạm vi** | 1 phố × **3 quán mô phỏng** (1 người chơi + 2 NPC; A3/A12 chỉ ambient) × trần vẽ Agent theo lát cắt (VS1 30 → VS2-VS3 60 → VS4 100 chỉ khi đo thật; §6.2) × danh mục sự cố canonical INC-01..09 (§5; 5 Must + 2 Should + 1 Could, INC-09 tắt). Chưa làm nhiều phố, đám đông lớn, 5 ngành (chỉ F&B) |
| **Thay đổi v1.0.2** | Thêm **§2A** (Phụ lục B, DEC-151..156): avatar chủ quán, camera FPP/TPP (tham số, va chạm, LOD gần, ánh sáng gần, ngân sách theo chế độ, pull, wireframe); bảng §6.2 thêm cổng cho FPP/TPP; lộ trình VS2.2 (VS1 giữ 1 camera Tổng quan) |
| **Thay đổi v1.0.1** | (1) Mã sự cố INC-V01..V08 → INC-01..09 canonical, bỏ "Thanh tra" (V08); (2) giờ mở theo Economist (lẩu 11:00-23:00...); (3) ngân sách vẽ theo lát cắt VS1..VS5, cổng cứng (§6); (4) `streetDensity` → `ambientMilli`; (5) phố mô phỏng 200 m, cửa sổ trình diễn 60 m (§1.2); (6) đóng các mục mở ở §9; token màu xác nhận O-7. Số ngặt hơn là cổng cho tới khi đo thật (DEC-146) |

---

## 0. Nguyên tắc & những điều chỉnh so với Art Bible v1.0

### 0.1. Nguyên tắc (kế thừa)

1. **Đọc được trong 1 giây** (Art Bible §0): trạng thái quán/khách phải hiện qua màu + hình khối trước khi mở Tablet.
2. **Song ngữ con số**: mỗi chỉ số có biểu hiện số (DOM/Tablet) và vật lý (hàng người, phiếu, khói, đèn).
3. **Hình ảnh không bao giờ là nguồn sự thật** (DEC-104): client chỉ vẽ lại luồng `CustomerJourneyEvent`. Mọi hiệu ứng ở tài liệu này là hệ quả của sự kiện, không tự sinh logic.
4. **Một bộ mã màu duy nhất** cho "trong thế giới" và "trên Tablet" (Art Bible §5.2).

### 0.2. Bảng điều chỉnh so với Art Bible v1.0 (do ràng buộc web)

| # | Art Bible v1.0 | Spec này (web) | Lý do |
| :-- | :--- | :--- | :--- |
| A1 | §5.4 / §8.1 Tech Lead: 40-150 NPC Agent đồng thời | **Trần VẼ Agent theo lát cắt** (DEC-146): VS1 **30**, VS2-VS3 **60**, VS4 **100 chỉ khi** đo thật ở VS3 đạt cổng (không thì ở lại 60); mobile **30**, chỉ đo, cổng cứng từ VS5 (§6.2). 60 là *mục tiêu nội dung*, trần Sim do Tech Lead (128/96 → 256/192) | Trình duyệt, GPU tích hợp, mobile; số ngặt hơn là cổng (`06` §4.1-4.3) |
| A2 | §7.4: nhân vật LOD0 ≤ 8.000 tri, ≤ 45 bone, rig + 12 clip | Slice: nhân vật **primitive ≤ 400 tri, không xương, hoạt ảnh thủ tục** (§3.4). Model thật về sau: LOD0 ≤ 2.000 tri, ≤ 25 bone | Three.js không có skinned-mesh instancing gốc; 30-60 skinned mesh sẽ vượt draw call mobile. Primitive chạy ngay, không phụ thuộc DCC |
| A3 | §7.4: atlas 2048×2048 (albedo + ORM) | Slice: texture ≤ 512×512 và chủ yếu màu phẳng; mobile về sau ≤ 1024; 2048 chỉ desktop và sau pha model thật. Vật liệu: Lambert/màu phẳng + vertex AO, không ORM | Giới hạn tải xuống + bộ nhớ GPU mobile |
| A4 | §6.1: First-Person + Isometric | **VS1: chỉ 2 mức Tổng quan (Toàn phố / Trong quán).** **VS2.2 (DEC-155): thêm avatar + FPP + TPP** (§2A) thành 3 chế độ máy ảnh | DEC-107 yêu cầu 2 mức; Phụ lục B thêm 2 góc nhìn; FPP/TPP cần LOD gần và va chạm client nên không vào VS1 |
| A10 | §1.4: FOV First-Person 70-75° (không nêu trục, kiểu Unity: FOV dọc) | FPP: **FOV ngang 90° mặc định, trượt 60-100°** (≈ FOV dọc 59.5° @16:9); chiều cao mắt 1.6 m **giữ nguyên** | DEC-156 chốt thanh trượt 60-100°; 70-75° dọc ≈ 100-105° ngang là quá rộng cho di chuyển gần và gây say |
| A5 | §5.2: 4 trạng thái cảm xúc dùng 4-5 hex (có `#F7A963` "sốt ruột") | **Đúng 4 token**: `--pos #3DD68C`, `--warn #D4A24C`, `--neg #FF6B6B`, `--blue #4C9FD4`. Sốt ruột = nội suy `--warn → --neg` trong shader, không thêm hex mới. **O-7 (mặc định BA, `06` §5): `street.html` dùng 4 token từ VS1.4; `src/CapitalPulse.Web/styles.css` chỉ đổi GIÁ TRỊ 4 biến màu (giữ tên biến, giữ bố cục) cùng lượt VS1.4; Demo console không đổi** | Theo yêu cầu brief; vẫn giữ 3 cấp cường độ (Art Bible §4.2) bằng nội suy liên tục; một bộ mã màu duy nhất (Art Bible §5.2) |
| A6 | §5.4: tầng Agent / Cohort / Analytic | Slice dùng 2 tầng hiển thị: **Agent** (khách do Sim sinh, có thể theo dõi từng người) và **Ambient** (người đi đường trang trí, tất định theo seed, ≤ 40 instance, không tương tác). Ambient = Cohort của Art Bible | Đủ cho 1 phố; Ambient không bao giờ tạo/triệt tiêu doanh thu |
| A7 | §1.3: bóng đổ động cho Agent đầy đủ | Bóng thật chỉ ở preset High desktop (1 shadow map 1024 phủ vùng đang focus). Còn lại blob shadow | Đã có trong fallback Art Bible §1.5 |
| A8 | §8.2: gradient trời, bloom nhẹ | Không post-processing mặc định. Trời = màu nền + sương mù tuyến tính | Tiết kiệm fill-rate mobile |

> Đồng bộ mã màu (O-7, mặc định BA có hiệu lực): `src/CapitalPulse.Web/styles.css` (demo Brief #08) hiện dùng hex khác (`--ok #3ddc84`, `--warn #ffb347`, `--bad #ff5c5c`, `--accent #4fb0ff`). Ở VS1.4 Tech Lead đổi **chỉ giá trị** các biến màu tương ứng sang 4 token Art Bible (`--ok→#3DD68C`, `--warn→#D4A24C`, `--bad→#FF6B6B`, `--accent→#4C9FD4`), không đổi tên biến hay bố cục. Tài liệu này không sửa file code.

### 0.3. Token màu dùng xuyên suốt tài liệu

| Token | Hex | Nghĩa trong cảnh |
| :--- | :--- | :--- |
| `--pos` | `#3DD68C` | Tốt: hài lòng, phục vụ trong SLA, đã thanh toán xong |
| `--warn` | `#D4A24C` | Chú ý: chờ bình thường, sắp quá hạn, cảnh báo nhẹ |
| `--neg` | `#FF6B6B` | Xấu: bực, quá hạn, bỏ đi, lỗi |
| `--blue` | `#4C9FD4` | Trung tính/thông tin: đang trả tiền, người chơi thật, thao tác của hệ thống |

Quy tắc: trang phục NPC dùng bảng màu **thấp bão hòa** (xám, be, nâu, xanh rêu, chàm) để 4 token trên là những màu rực nhất trong khung hình. Biển hiệu neon (Art Bible §2.1) chỉ ở mặt tiền, không cạnh tranh với NPC vì cách xa ≥ 1.5 m phía sau.

---

## 1. Bố cục dãy phố cho vertical slice

### 1.1. Chọn: TP.HCM Quận 1, đoạn phố mô phỏng 200 m với cửa sổ trình diễn 60 m, kiểu trục Đồng Khởi/Lê Lợi (tên phố là `Street.name` dữ liệu hư cấu nhẹ, cấp `Region` là Quận 1 thật; O-11)

**Lý do chọn TP.HCM thay vì Hà Nội phố cổ:**
1. Lòng đường 8-12 m và vỉa hè 1.5-2.5 m (Art Bible §1.4/§2.5b) cho camera nhìn chéo 40° **thấy được cả mặt tiền lẫn dòng người** mà không bị dây điện/mái tôn đè (phố cổ 4-6 m: khách bị che bởi xe, mái, dây).
2. Khớp nhãn CBD (80%) + Du lịch (20%) của Brief #05: có nguồn khách đa dạng (công sở, du khách) cho NPC 4-5 kiểu mẫu mà không cần nhiều trang phục.
3. Dựng bằng primitive ổn: mặt tiền kính-bê tông là hộp phẳng + biển neon; phố cổ cần mái ngói, dây điện "búi tóc" (mật độ gấp 2-3 lần) = tốn draw call/poly hơn và khó giả bằng primitive.
4. Hà Nội phố cổ là kịch bản thứ hai (M0-M1 trong Art Bible §7.3): cùng khung bố cục, chỉ thay kit mặt tiền (xem §7.3).

### 1.2. Thông số đoạn phố

| Thông số | Giá trị | Ghi chú |
| :--- | :--- | :--- |
| Chiều dài đoạn phố **mô phỏng** (`ℓ_seg`, Economist; `NavGraph` Tech Lead) | **200 m** | DEC-148: 60 m < 1 tick đi bộ nên mất "hành trình đi bộ"; Designer không đổi số này |
| **Cửa sổ trình diễn** (phần được vẽ, 12 lô A) | **60 m** (trục X, ở giữa đoạn 200 m, x = 70-130 m của `NavGraph`; trong tài liệu này dùng tọa độ cục bộ 0-60 m) | Vừa đủ vào khung hình toàn phố ở FOV 30° (§2.2). Agent ngoài cửa sổ vẫn là agent đầy đủ trong Sim nhưng **không được vẽ và không tính vào trần vẽ** |
| Lòng đường | **10 m** (2 làn hai chiều + 1 làn đỗ xe máy sát vỉa) | Art Bible: 8-12 m |
| Vỉa hè mỗi bên | **2.5 m** (1.0 m cho xe máy đậu lấn, 1.5 m cho đi bộ) | Art Bible: 1.5-2.5 m; xe máy đậu = nhận diện "Việt Nam" |
| Lô mặt bằng bên A (có tương tác) | **12 lô × 5 m** = 60 m | Mặt tiền F&B 3.5-5 m (Art Bible §1.4); chiều sâu mỗi lô 12 m |
| Bên B (đối diện, nền) | **6 khối × 10 m**, chỉ tầng trệt cao 3.6 m, mái cắt (xem §1.4) | Không vào được, không có nội thất, chỉ có khách ambient đi dọc |
| Hẻm | 1 hẻm rộng 3 m cắt ngang tại lô A11 | Điểm sinh khách + shipper |
| Tòa văn phòng nền | Tháp kính 15-20 tầng dựng sau lô A9-A10 (chỉ 3 tầng đầu có chi tiết, còn lại 1 hộp kính) | Nguồn khách công sở giờ trưa 11:30-13:30; làm "skyline" |
| Mép vào/ra cửa sổ trình diễn (do Sim quyết định, client chỉ vẽ) | S1 mép trái (x=0), S2 mép phải (x=60), S3 hẻm A11, S4 sảnh tòa văn phòng | S1/S2 là nơi agent đi vào/ra khung hình từ phần phố 200 m không vẽ; xem §1.2a |



| Lô | x (m) | Nội dung | Loại | Vai trò thị giác |
| :--- | :--- | :--- | :--- | :--- |
| A1-A2 | 0-10 | Biệt thự Pháp cổ vàng kem `#E3D5A8`, cửa đóng | Trang trí | Neo thị giác đầu phố, khác tông kính |
| A3 | 10-15 | Cửa hàng tiện lợi (đèn trắng, khách ra vào ambient) | NPC (không mô phỏng) | Nguồn sáng, nhịp sống |
| A4 | 15-20 | **Quán cà phê NPC "đối thủ 1"** | NPC có mô phỏng khách (Agent) | So sánh hàng đợi với quán người chơi |
| A5 | 20-25 | **Mặt bằng CHO THUÊ** (biển "Cho thuê" song ngữ, Art Bible §7.2.E) | Trống | Gợi hành động mở rộng/đổi quán |
| **A6** | **25-30** | **QUÁN NGƯỜI CHƠI** | Người chơi (Agent đầy đủ + nội thất) | Giữa phố, hai bên đều thấy đối thủ; viền sáng `--blue` dưới biển để nhận ra |
| A7 | 30-35 | **Quán lẩu/ăn vặt NPC "đối thủ 2"** | NPC có mô phỏng khách | Khác format, khác dòng khách |
| A8 | 35-40 | Tiệm tạp hóa / nhà thuốc | Trang trí | Nhịp mặt tiền |
| A9-A10 | 40-50 | Sảnh tòa văn phòng kính | Trang trí + spawn S4 | Nguồn khách giờ trưa |
| A11 | 50-55 | Hẻm | Spawn S3 | Shipper/khách dân cư |
| A12 | 55-60 | Quán nước vỉa hè NPC, ghế nhựa thấp `#E04B4B`/`#2E8B8B` (Art Bible §2.4) | NPC, ambient | Chi tiết văn hóa + điểm cuối phố |

- **Số quán có mô phỏng khách (`n_street`): 3** (A4, A6, A7) khớp DEC-109 (1-3 quán) và VS3 (`06` §4.4; trần MVP 4). Quán A3, A12 chỉ phát ambient ra vào theo seed, không tạo ledger, không tính vào `n_street`. VS1: chỉ 1 quán (A6) có mô phỏng.
- Quán người chơi nằm **chính giữa** để trong mọi mức zoom của overview nó nằm ở trung tâm khung hình.

### 1.4. Sơ đồ ASCII

**Mặt bằng (nhìn từ trên xuống, tỷ lệ 1 ký tự ngang ≈ 1 m, trục X từ trái sang phải)**

```
   BÊN B (nền, mái cắt 3.6 m, KHÔNG có nội thất)                     ^ Bắc
   B1[10m]    |B2[10m]    |B3[10m]    |B4[10m]    |B5[10m]    |B6[10m] |
   ===========|===========|===========|===========|===========|========  <- tường B
   ~~~~~~ vỉa hè B 2.5m (cây, xe máy đậu, khách ambient) ~~~~~~~~~~~~~~
   - - - - - - - - - - - -  làn xe 1 (->)  - - - - - - - - - - - - - - -
   = = = = = = = = = = = =  tim đường      = = = = = = = = = = = = = = =
   - - - - - - - - - - - -  làn xe 2 (<-)  - - - - - - - - - - - - - - -
   ......... làn đỗ xe máy sát vỉa A (1m) ..............................
   ~~~~~~ vỉa hè A 2.5m  [ 1.5m đi bộ | 1.0m xe máy lấn ] ~~~~~~~~~~~~~
   S1->                                              [ngõ]S3    S4   <-S2
   ┌───────┬───┬───┬────┬────┬────┬────┬───┬───────┬────┬────┐
   │ A1+A2 │A3 │A4 │ A5 │ A6 │ A7 │ A8 │...│ A9+A10│A11 │A12 │   chiều sâu 12 m
   │ biệt  │tiệ│cà │CHO │QUÁN│lẩu/│tạp │   │ sảnh  │hẻm │nước│
   │ thự   │n  │phê│THUÊ│CỦA │ăn  │hóa │   │ tòa VP│    │vỉa │
   │       │lợi│NPC│    │BẠN │vặt │    │   │ kính  │    │hè  │
   └───────┴───┴───┴────┴────┴────┴────┴───┴───────┴────┴────┘
   0       10  15  20   25   30   35  40    50     55   60  (x, m)
```

**Mặt cắt ngang phố (A–A', nhìn dọc theo trục X)**

```
                    camera Toàn phố (40°, cách 18-63 m)
                               \
                                \  FOV 30°
                                 \
   BÊN B (mái cắt)               \              BÊN A (tầng trệt 3.6m + tầng trên + tháp nền)
   ┌────┐                          \            ┌─────────────┐
   │3.6m│ cây                       \           │  tầng 2-4   │ <- kính/biển neon chồng tầng
   │    │                            \          ├─────────────┤
   │    │  xe        làn 1  làn 2  làn đỗ       │  tầng trệt  │ <- quán, biển hiệu, mái dù
───┴────┴──┴────────────────────────────────┴───┴─────────────┴──── mặt đất
   vỉa B   |<-------- lòng đường 10 m ------->| vỉa A (1.0 xe máy + 1.5 đi bộ)
   2.5 m                                          2.5 m
```

### 1.5. Điểm nhìn camera trên mặt bằng

| Điểm nhìn | Vị trí | Mục đích |
| :--- | :--- | :--- |
| Toàn phố (mặc định) | Phía Bắc, trên bên B, nhìn xuống Nam, trục xoay ở (x=30, z=lòng đường) | Thấy cả 12 lô bên A và dòng người dọc vỉa; bên B bị cắt thấp nên không che |
| Đọc lưu lượng (zoom vào) | Trượt dọc phố, khoảng cách 18-25 m | Đọc được hàng đợi trước quán (Art Bible §1.1: 15-20 m) |
| Trong quán | Phía mặt tiền quán A6, bức tường mặt tiền + trần ẩn (cutaway) | §2.4 |

---

## 2. Hai mức camera

### 2.1. Định nghĩa

| | **Mức 1 — Toàn phố (Overview)** | **Mức 2 — Trong quán (Interior)** |
| :--- | :--- | :--- |
| Câu hỏi người chơi trả lời | "Phố đang thế nào? Quán nào đông? Quán tôi so với đối thủ ra sao?" | "Vì sao quán tôi chậm/đông? Khâu nào nghẽn?" |
| Camera | Perspective **FOV 30°** (Art Bible §1.4: 25-30°), pitch **40°** (35-45°), yaw mặc định 0°, giới hạn ±25° | FOV 30°, pitch **45°** (35-55° cho phép), yaw giới hạn ±20° |
| Khoảng cách | **18-63 m**. 18 m: đọc được hàng đợi 1 quán; 63 m: thấy trọn 60 m cửa sổ trình diễn ở 16:9 | **8-11 m** từ giữa quán, thấy trọn 5 × 12 m |
| Điểm neo | Mặt đất, giữa phố; kẹp trong biên 0-60 m | Tâm sàn quán (x=27.5, độ sâu 6 m) |
| Thành phần hiển thị | Toàn phố, quán NPC ở LOD thấp | Chỉ quán người chơi LOD0 + 3 m vỉa hè trước cửa (để thấy hàng ra ngoài) |
| Phố bên ngoài | Chạy liên tục, LOD theo khoảng cách | **Ẩn/đóng băng** trừ dải trước cửa; sim vẫn chạy (không dừng), client không vẽ (tiết kiệm ngân sách, §6.4) |
| Hiển thị người của quán khác | Có (thấy hàng đợi đối thủ) | Không |

Tính khả đọc (đã kiểm tra bằng số): FOV 30° dọc, 16:9, khoảng cách 63 m, phần nhìn thấy theo chiều ngang ≈ 0.95 × 63 ≈ 60 m. Chiều cao khung hình ≈ 34 m ⇒ ở 1080p ≈ 32 px/m ⇒ một người cao 1.7 m ≈ 45-54 px: **đủ để thấy dòng người và hàng đợi; chưa đủ đọc icon nhỏ** ⇒ ở mức này icon gộp theo quán (xem §2.3), không theo từng khách.

### 2.2. Quy tắc chuyển cảnh

1. **Vào quán**: người chơi bấm vào quán A6 (tap/click) → quán được chọn (viền `--blue` sáng) → bấm nút **"Vào quán"** hoặc double-click/double-tap → chuyển. Không tự chuyển (Art Bible §6.1: kích hoạt có chủ đích).
2. **Thời gian**: **0.5 s** ease-in-out (Art Bible §6.1: 0.4-0.6 s): camera dolly từ vị trí hiện tại vào điểm neo quán; đồng thời tường mặt tiền/trần fade opacity 1 → 0 trong 0.3 s; các quán khác và phố fade xuống.
3. **Ra phố**: nút **"Ra phố"**, phím `Esc`, hoặc cử chỉ pinch-out vượt ngưỡng; ngược lại 0.5 s, camera trả đúng vị trí/zoom trước khi vào (lưu trong state).
4. **Khách đang vẽ giữa chừng**: khách đang đi qua cửa được **giữ nguyên danh tính** — khách ở lề cửa chuyển LOD tại chỗ (§6.3), không biến mất rồi sinh lại. Trong chuyển cảnh, khách **không teleport**; chỉ khách chưa được thấy từ trước (ngoài khung) mới fade-in 0.3 s (Art Bible §5.4).
5. **Mở Tablet (Art Bible §6.4)** hoạt động ở cả 2 mức: nền 3D dimm ~40% + blur; đóng Tablet trả đúng mức camera cũ.
6. **Không chặn Sim**: chuyển cảnh/zoom không làm gì với Sim Core (DEC-104). Khi tab ẩn (`visibilitychange`), client ngừng vẽ và khi quay lại **nhảy tới trạng thái hiện hành** (fast-forward từ snapshot) thay vì phát lại bù.
7. **Chỉ quán người chơi sở hữu/đang xem** được vào (Art Bible §6.1.4). Quán NPC chỉ xem bên ngoài; đối thủ không do thám được bên trong.

### 2.3. Điều khiển

| Hành động | Chuột + bàn phím (desktop) | Chạm (mobile browser) |
| :--- | :--- | :--- |
| Pan dọc phố | Kéo chuột trái trên nền; hoặc `A/D` / mũi tên | Kéo 1 ngón |
| Zoom | Cuộn chuột; `+/-` | Pinch 2 ngón |
| Xoay nhẹ (±25°) | Kéo chuột phải; `Q/E` | Không (khóa yaw, tránh nhầm với pan) |
| Chọn quán / khách | Click | Tap (vùng chạm ≥ 44 × 44 px, kể cả khi icon vẽ nhỏ hơn) |
| Vào quán | Double-click quán; nút "Vào quán"; `Enter` | Tap quán → nút "Vào quán"; double-tap |
| Ra phố | `Esc`; nút "Ra phố" | Nút "Ra phố"; pinch-out |
| Theo dõi 1 khách (follow) | Click khách → nút "Theo dõi"; `F` | Tap khách → nút "Theo dõi"; camera bám khách, thoát khi chạm nền |
| Xem chi tiết khách/quán | Hover (tooltip) | Tap (giữ ≤ 300 ms = chọn; không có hover) |
| Tốc độ thời gian | Nút 1x/2x/4x trên HUD (chế độ tập lái, DEC-108); Space = tạm dừng | Nút tương tự |
| Mở Tablet | `T` hoặc nút | Nút |

Chọn mục tiêu: **picking bằng GPU không cần** vì ≤ 60 instance Agent: dùng raycast CPU với bounding sphere (r=0.5 m) cho từng khách, bounding box cho quán; độ chính xác đủ và rẻ.

### 2.4. Thông tin nào hiện ở mức nào (giới hạn tải nhận thức)

Quy tắc chung: **mỗi lúc chỉ ≤ 4 loại ký hiệu động trong khung nhìn** và **≤ 7 vật thể có ký hiệu nổi cùng lúc ở mức Toàn phố** (gộp theo quán/nhóm). Khi vượt thì gộp và hiện số "+N".

| Tầng thông tin | Thời điểm hiện | Nội dung |
| :--- | :--- | :--- |
| **T0 — một cái nhìn (≤ 1 s)**, vật lý trong cảnh | Luôn bật, cả 2 mức | Độ dài hàng đợi (người thật xếp hàng), màu dải mái hiên quán, ghế/bàn đầy-trống, khói bếp, đèn biển hiệu; vòng đệm màu dưới chân từng khách (cảm xúc) |
| **T1 — gộp theo quán** | Mức 1, luôn bật | 1 **huy hiệu trên biển** cho mỗi quán: số khách đang chờ (≤ 2 chữ số) + màu theo trạng thái dịch vụ; 1 **ghim sự cố** nếu có (§5). Chỉ 3 quán × 2 ký hiệu ⇒ ≤ 6 |
| **T2 — theo từng khách** | Mức 2 luôn bật (≤ 12 khách trong quán → tối đa 12 icon); Mức 1 chỉ khi zoom ≤ 25 m **và** chỉ cho khách trong cửa/hàng đợi của quán được chọn hoặc khách đang được theo dõi | Biểu tượng nổi trên đầu (§3.3) |
| **T3 — chữ và số chi tiết** | Hover/tap hoặc mở Tablet | Tooltip: tên món, thời gian chờ (số), tổng tiền, kênh thanh toán; không bao giờ chữ dài trên đầu NPC |
| **T4 — Tablet** | Có chủ đích mở | Báo cáo CM/Omega, nhật ký sự kiện, đối chiếu DEC-105 |

Chống quá tải:
- **Mức 1** không vẽ icon trên đầu từng khách; chỉ vòng đệm màu dưới chân (rẻ, đọc được ở 45 px). Tổng "bức tranh" phải đọc được như tín hiệu giao thông: xanh/vàng/đỏ.
- **Mức 2** ưu tiên lọc: khi > 12 khách trong quán, chỉ icon của 12 khách có độ khẩn cấp cao nhất (`--neg` trước, rồi `--warn`); còn lại chỉ có vòng đệm.
- Hiệu ứng mới (sự cố) **không nhấp nháy quá 2 Hz**, tối đa 1 hiệu ứng "kêu" (nhấp nháy + âm) tại một thời điểm; các sự cố khác ở dạng tĩnh. Có tùy chọn giảm chuyển động (`prefers-reduced-motion`).
- Màu không phải kênh duy nhất: mỗi biểu tượng có **hình khác nhau** (vòng, dấu tích, dấu !, đồng xu) để người mù màu vẫn đọc được.

---

## 2A. Avatar chủ quán và hai góc nhìn FPP/TPP (Phụ lục B Brief #09: DEC-151..156)

**Tóm tắt:** ngoài camera **Tổng quan** (§2, toàn phố ↔ trong quán, lớp chiến lược), người chơi có **avatar chủ quán** đứng trong phố và 2 góc nhìn nhập vai: **FPP** (mắt avatar) và **TPP** (sau vai avatar). Tổng cộng **3 chế độ máy ảnh** trên **cùng một cảnh, cùng một nguồn dữ liệu** (DEC-153): chuyển chế độ không tải lại cảnh, không đổi sự kiện/mô phỏng, giữ nguyên lựa chọn đang chọn. Avatar **chỉ là phần trình diễn (client)**: vị trí/hướng nhìn không ảnh hưởng Sim, băm, Ledger hay công suất bếp (DEC-151). Tương tác qua avatar là **đường vào khác cho đúng các lệnh/đòn bẩy đã có** (DEC-152).

**Lộ trình (DEC-155, mặc định chờ chủ dự án xác nhận O-12):** **VS1 chỉ có 1 camera Tổng quan** (không avatar, không FPP/TPP). **Avatar + TPP + FPP + nút chuyển = VS2, bước kỹ thuật VS2.2** (cùng hai mức camera Tổng quan của VS2). Nếu chủ dự án kéo lên VS1 thì VS1.4 chậm hơn; số ngân sách §2A.8 chỉ có hiệu lực cổng từ VS2.2.

### 2A.1. Ba chế độ và quy tắc chuyển

| Chế độ | Phím (desktop) | Nút (mobile) | Vai trò | Hiển thị avatar | Ghi chú |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **① Tổng quan** (có sẵn, §2: Phố ↔ Quán) | `1` | biểu tượng "mắt trên cao" | Chiến lược: dòng người, quán nào đông | Token nhỏ `--blue` trên mặt đất (Art Bible §6.1.2) | Mức Phố/Quán lưu riêng, khôi phục khi quay lại |
| **② TPP** (sau vai) | `2` | biểu tượng "người + mũi tên sau" | Nhập vai, thấy bản thân, di chuyển dễ | Đầy đủ | Mặc định khi vào nhập vai lần đầu |
| **③ FPP** (mắt avatar) | `3` | biểu tượng "mắt" | Nhập vai sâu, nhìn gần quầy/khách | Ẩn thân (§2A.3) | Có cờ giảm chuyển động |
| Chuyển nhanh FPP ↔ TPP | `V` | nhấn giữ nút chế độ | — | — | — |

**Quy tắc chuyển (DEC-153):**
1. **Thời gian ≤ 0.5 s** (ease-in-out), camera lerp vị trí + slerp hướng + lerp FOV; không cắt cứng, không roll (đường chân trời luôn ngang). Với `prefers-reduced-motion`: cross-fade 0.15 s.
2. **Giữ nguyên lựa chọn:** một kho trạng thái chọn duy nhất `selection` (khách đang theo dõi, quán chọn, thẻ sự cố đang mở, thẻ pull đang mở) không bị chế độ máy ảnh đụng tới. Chỉ có **vị trí/hướng máy ảnh** đổi.
3. **Vị trí avatar bền:** avatar giữ vị trí/hướng giữa các lần chuyển. Lần đầu vào nhập vai: đặt ở **vỉa hè trước cửa quán A6** quay mặt vào quán. Nút **"Đặt avatar tại cửa quán"** (Tổng quan) dịch chuyển tức thời kèm fade 0.3 s. **Không có tự đi tới** trong MVP (đỡ dựng đường đi).
4. **Tổng quan → TPP/FPP:** camera bay từ tư thế Tổng quan tới tư thế avatar; **TPP/FPP → Tổng quan:** bay ngược về mức (Phố/Quán) đã lưu. TPP ↔ FPP: độ dài tay đòn camera 2.8 m ↔ 0 trong 0.5 s, FOV lerp; thân avatar fade khi tay đòn < 0.8 m (dither alpha), rồi ẩn hẳn ở FPP.
5. **Vào/ra quán ở chế độ avatar:** đi qua cửa; **không có cutaway** (tường mặt tiền, trần dựng thật). Mức Phố/Quán của Tổng quan không tự đổi theo vị trí avatar (người chơi có thể ở trong quán trong khi Tổng quan đang nhìn phố).
6. **Không bỏ lỡ sự cố ở chế độ avatar:** dải sự cố trên HUD (≤ 3) luôn hiện ở cả 3 chế độ; sự cố/khách đang theo dõi nằm ngoài màn hình hiện thành **mũi tên mép màn hình** (tối đa 2, icon của sự cố + khoảng cách làm tròn 5 m), bấm để quay camera về hướng đó (0.4 s). Đồng hồ ngày–đêm và 4 buổi chạy như nhau (DEC-153; §8A).

### 2A.2. Tham số camera

Ba mức FOV cần đổi trục: Three.js dùng **FOV dọc**; người chơi chỉnh theo **FOV ngang** (60-100°, DEC-156). Quy đổi: `vFOV = 2·atan(tan(hFOV/2) / aspect)`. Với 16:9, hFOV 90° ≈ vFOV 59.5°, hFOV 60° ≈ 36°, hFOV 100° ≈ 67.6°. Màn hình dọc (aspect < 1): khóa FOV dọc `vFOV = 65°` (khoảng 50-80°) để không bị méo cực.

| Tham số | **FPP** | **TPP** | Tổng quan (đã có, §2.1) |
| :--- | :--- | :--- | :--- |
| Vị trí camera | Mắt avatar: **cao 1.6 m** (avatar 1.70 m; Art Bible §1.4/§6.1) | Điểm xoay (pivot) ở ngực **1.5 m**; camera phía sau pivot | 18-63 m / 8-11 m |
| **FOV mặc định** | **hFOV 90°** (≈ vFOV 59.5° @16:9), trượt **60-100°** | **hFOV 70°** (≈ vFOV 43°), cố định 55-80° | FOV dọc 30° |
| Near / Far | **0.1 m / 120 m** | **0.2 m / 160 m** | 0.5 m / 160 m |
| Sương (fog) | tuyến tính 80-120 m | tuyến tính 100-160 m | 100-160 m |
| Khoảng cách tới pivot | — | **2.8 m** mặc định (**1.8-4.0 m**, cuộn chuột / pinch); **trong quán: 2.0 m** | — |
| Độ cao camera | — | Pivot 1.5 m + **0.4 m** (≈ 1.9 m so với mặt đất) | pitch 40°/45° |
| Độ lệch vai | — | **+0.45 m phải** (ngoài phố); **+0.30 m phải** trong quán; nút `Z` đổi vai trái/phải | — |
| Pitch (nhìn lên/xuống) | **-80° đến +80°** | **-35° đến +60°** | cố định |
| Điểm ngắm (aim) | Tâm màn hình (chấm 2 px) | Chấm ngắm cách avatar 6 m phía trước, hơi lệch vai | Con trỏ chuột |
| Rung đầu (head bob) | **TẮT mặc định**; tùy chọn "Rung bước nhẹ" = biên độ 1.5 cm, 1.8 Hz | Không có | — |
| Nhìn xoay | Không làm mượt (thô) mặc định; "làm mượt" tùy chọn 80 ms | Làm mượt 60 ms | — |
| Gia tốc di chuyển | 0.15 s tăng/giảm tốc (tránh giật) | Như FPP | — |
| Tốc độ | Đi **1.4 m/s** (bằng NPC), chạy `Shift` **2.6 m/s** | Như FPP | — |
| Roll | Cố định 0 | Cố định 0 | — |

**Kế thừa và điều chỉnh so với Art Bible:** chiều cao mắt 1.6 m **kế thừa** (§1.4). Art Bible ghi FOV First-Person "70-75°" (không nêu trục, đọc theo FOV dọc kiểu Unity ≈ 100-105° ngang, quá rộng cho thanh trượt 60-100° của DEC-156), nên web dùng **FOV ngang 90° mặc định, trượt 60-100°** (điều chỉnh A10 ở §0.2). Lý do: ràng buộc DEC-156, và hFOV 90° vừa đủ thấy cả hàng đợi và quầy trong quán rộng 5 m ở độ sâu 2-3 m.

**Tránh xuyên tường (TPP, tay đòn lò xo):**
1. Mỗi khung bắn 1 tia từ pivot tới vị trí camera mong muốn, đối chiếu **va chạm tĩnh** (tường, quầy, trần; cùng danh sách ở §2A.4), cầu camera **r = 0.25 m**; khoảng cách = `min(mong muốn, điểm chạm - 0.25 m)`.
2. **Co nhanh, giãn chậm:** co trong 1 khung, giãn lại 0.25 s (tránh nhảy).
3. Khi tay đòn < **1.0 m** thì avatar fade dither 60% (không che màn hình); < **0.6 m** ẩn thân như FPP.
4. Trong lối đi quán hẹp (1.0-1.2 m) TPP tự về **2.0 m** và độ lệch vai 0.30 m; nếu vẫn bị chắn thì tạm chuyển FPP và báo toast 2 s "đổi sang FPP do chỗ hẹp" (không đổi lựa chọn của người chơi trong cài đặt).
5. `near = 0.2 m` cộng với cầu camera r = 0.25 m: không bao giờ thấy mặt trong của tường.

### 2A.3. Avatar chủ quán

| Hạng mục | Quy cách |
| :--- | :--- |
| Hình dạng (primitive) | Thân `CapsuleGeometry` r 0.23 / dài 0.70, đầu `Sphere` r 0.13 (12×8), tóc `Sphere` nửa cầu, 2 chân `Box` 0.12×0.8×0.12, **tay 2 đoạn** (cánh tay trên + cẳng tay, 2 `Box` mỗi bên) để chỉ tay được, tạp dề `Plane` trước ngực, bàn tay `Sphere` r 0.05 |
| Kích thước | Cao **1.70 m**, mắt **1.60 m**, vai rộng 0.5 m |
| Tam giác | **≤ 520 tri** (như LOD-N, §2A.6); 3 draw call (thân, đầu+tóc, tay) |
| Màu / nhận diện | Áo polo và tạp dề theo màu thương hiệu người chơi (≤ 2 màu + logo nhỏ, Art Bible §5.5); **vòng đệm `--blue`** dưới chân (Art Bible §6.5: "người thật") ở Tổng quan/TPP; trong FPP không thấy vòng |
| Biến thể | 3 bộ tóc/áo preset, tối đa 4 (gói primitive, không DCC) |
| **Ẩn thân ở FPP** | Thân/đầu `visible = false`; để **proxy bóng** (mesh cùng hình, `colorWrite = false`, `castShadow = true`) để bóng của người chơi vẫn đổ trên sàn nhà ở desktop High |
| **Tay/công cụ ở FPP** | Mặc định **không hiện tay** (khung hình sạch). Hiện **chỉ khi cần:** (a) **chỉ tay** (cánh tay phải giơ), (b) **cầm Tablet** (Art Bible §6.4: camera zoom nhẹ vào Tablet, nền blur nhẹ, ánh sáng 3D dimm ~40%) với 1 `Box` 0.20×0.14×0.01 màn `#141A22`, (c) tay chạm POS khi bấm. Tay FPP = 2 mesh (cẳng tay + bàn tay) gắn camera, tối đa 2 draw call, vẽ sau cùng (không bị tường che) trong layer riêng, `near` 0.1 |
| Công cụ | Chỉ **Tablet** (1 box) trong MVP; không giỏ, không bút |

**Hoạt ảnh (thủ tục, tên clip theo Art Bible §7.4; không skeleton):**

| Clip | Khi nào | Chuyển động |
| :--- | :--- | :--- |
| `Avatar_Idle` | Đứng yên | Ngực phập phồng 2%, đầu quét nhẹ ±3° mỗi 4-6 s |
| `Avatar_Walk` | Di chuyển ≤ 1.4 m/s | Dùng lại `Walk` (§3.4); chân ±25°, bob thân 3 cm (ở TPP; **không bob camera ở FPP**) |
| `Avatar_Run` | `Shift` | Chân ±35°, thân nghiêng 8°, nhịp 2.6 Hz |
| `Avatar_Stop` | Thả phím | Giảm tốc 0.15 s, hai chân về cạnh nhau (settle 0.2 s) |
| `Avatar_Turn` | Chênh góc nhìn/thân > 60° (TPP) | Xoay thân về hướng nhìn 0.3 s (xoay tại chỗ, chân bước đổi) |
| `Avatar_Point` | Nhắm + bấm một đối tượng (§2A.9), tay chỉ về đích | Cánh tay phải giơ 80° trong 0.4 s, giữ 1.5 s, hạ 0.3 s; chỉ **tăng cảm giác nhập vai**, không đổi lệnh |
| `Avatar_Tablet` | Mở Tablet (`T`) | Cẳng tay trái giơ trước ngực 0.4 s, giữ Tablet; đóng thì hạ 0.3 s |

Avatar **không** va chạm với người chơi/NPC trong Sim (DEC-151), nhưng va chạm cục bộ ở client (§2A.4).

### 2A.4. Va chạm phía client và lối đi trong quán

Va chạm xử lý **hoàn toàn ở client**, 2D trên mặt phẳng XZ, **không gửi server** (DEC-156). Avatar = **hình tròn bán kính 0.28 m** (vai rộng 0.5 m + đệm), trượt dọc vật cản (tách trục X, Z).

| Loại vật cản | Hình dạng va chạm | Ghi chú |
| :--- | :--- | :--- |
| Tường (mặt tiền, tường quán, vách bếp) | Đoạn thẳng/hộp OBB | Mặt tiền quán A6 có **cửa rộng 1.2 m** (lối vào, không có cánh cửa) |
| Quầy order/thanh toán, ray bếp, tủ | Hộp OBB theo `Box` nội thất | Quầy cao 1.0 m, không leo/vượt |
| Bàn | Hộp/tròn theo mặt bàn | Bàn lẩu tròn d = 1.2 m |
| **Ghế** | **Không va chạm** (xuyên được); bố trí để ghế lệch khỏi lối đi ≥ 0.3 m, tránh xuyên thấy lỗi | Tránh kẹt do ghế nhỏ |
| Cột, cây, trụ đèn, thùng rác | Hình tròn r = 0.2-0.35 m | Cây me r 0.3 m |
| Xe máy đậu | Hộp 1.8×0.6 m | Hàng xe lấn vỉa 1.0 m để lại **vỉa đi bộ ≥ 1.5 m** |
| NPC (≤ 12 người gần nhất) | Hình tròn r = 0.30 m, **chỉ chặn avatar**, NPC không né avatar (Sim không biết avatar) | NPC có thể chạm lướt qua avatar: **bù hình ảnh cục bộ** ≤ 0.25 m (lệch ngang tạm thời, trả về trong 0.5 s) là tùy chọn; mặc định, khi NPC cách < 0.4 m ở TPP, avatar fade 40% |
| Lòng đường | **Vùng cấm** ngoài làn sang đường có vạch (zebra) | Xe máy ambient không va chạm với avatar nên không cho đi giữa lòng đường |
| Ranh giới mép cửa sổ trình diễn (x=0/60) | Trụ chắn + chậu cây (1 InstancedMesh) | Avatar không ra khỏi 60 m (cùng cơ chế che mép §1.2a) |
| Quán khác (A3, A4, A7, A12...) | Cửa đóng/kính, **không vào được** | Chỉ vào quán của mình (Art Bible §6.1.4) |

**Vùng đi được:** vỉa hè bên A (1.5 m đi bộ), nội thất quán A6, vạch sang đường tới vỉa B (chỉ nhìn). Hiệu năng: ≤ 80 vật cản tĩnh + ≤ 12 vòng tròn NPC, lưới băm ô 2 m ⇒ **< 0.1 ms/khung**.

**Lối đi tối thiểu trong quán (quán 5 m × 12 m, §4.2) — là yêu cầu bố trí nội thất, đo bằng khoảng hở giữa hai vật cản:**

| Lối đi | Rộng tối thiểu | Lý do |
| :--- | :-: | :--- |
| Cửa vào | **1.2 m** | Vừa avatar (0.56 m đường kính) + 1 NPC cùng ra vào |
| Lối chính cửa → quầy → khu bàn | **1.2 m** (cộng dải xếp hàng 1.2 m ⇒ lòng quán 2.4 m, Cà phê) | Người chơi đi được khi hàng đợi đang đầy |
| Lối giữa hai bàn / bàn - tường | **1.0 m** (Lẩu: **≥ 1.0 m** giữa 2 cột bàn 2.0 m) | Avatar r = 0.28 m cộng đệm 0.2 m mỗi bên |
| Sau quầy / khu bếp (đi vào xem ray phiếu) | **0.9 m** | Chỉ để một mình avatar đi; nhân viên đứng đúng vị trí không chặn |
| Quanh Lẩu: giữa các bàn (5 bàn 4 chỗ) | 1.0 m | Bố trí 2 cột × 2 hàng + 1 bàn gần cửa |
| Hẹp hơn 0.9 m | **Không cho phép** (nội thất không được xếp) | Tránh kẹt, bắt TPP co tay đòn quá mức |

### 2A.5. Điều khiển và chống say chuyển động

| Hành động | Desktop | Mobile browser |
| :--- | :--- | :--- |
| Di chuyển | `W/A/S/D` (+ mũi tên); `Shift` chạy | **Joystick ảo** trái, cố định, đường kính 96 px, vùng chết 10% |
| Nhìn | Chuột (Pointer Lock: bấm vào cảnh để khóa, `Esc` thả); tùy chọn đảo trục Y | Vuốt nửa phải màn hình; độ nhạy chỉnh được; **con quay hồi chuyển: tắt mặc định** |
| Đổi chế độ | `1` Tổng quan, `2` TPP, `3` FPP, `V` FPP↔TPP | 3 nút biểu tượng góc trên-phải (≥ 44×44 px) |
| Tương tác / mở thẻ chi tiết | Nhắm + `E` hoặc click (chuột trái) | Chạm đối tượng, hoặc **nút Tương tác** 56 px khi chấm ngắm trúng |
| Tablet | `T` | Nút Tablet |
| FOV (FPP) | Thanh trượt 60-100° trong Cài đặt | Thanh trượt (cùng khoảng) |
| Khoảng cách TPP | Cuộn chuột | Pinch 2 ngón |
| Đổi vai TPP | `Z` | Nút trong Cài đặt |

Màn hình dọc: joystick ở giữa-trái dưới, vùng nhìn là nửa trên-phải; **khuyến nghị nằm ngang** (toast 1 lần).

**Chống say chuyển động (DEC-156):**
1. **Không rung đầu, không rung màn hình, không motion blur, không hiệu ứng FOV theo tốc độ** (mặc định); không roll.
2. **FOV cố định khi chạy**, trượt 60-100° do người chơi, mặc định 90°.
3. **Tăng/giảm tốc 0.15 s**, tốc độ thấp (1.4 m/s, bằng NPC) để dòng chảy thị giác chậm.
4. Một **chấm ngắm cố định** làm điểm tựa; chân trời luôn ngang.
5. Chuyển chế độ ≤ 0.5 s, **không xoay trục roll**; khi `prefers-reduced-motion` đổi thành cross-fade 0.15 s.
6. Tùy chọn **"Giảm chuyển động"** (một công tắc gom): tắt bob, bật **vignette** (tối viền 25% khi di chuyển/xoay), chuyển cảnh 0.15 s, quay "bước 30°" (snap turn) thay xoay trơn trên mobile.
7. **Vignette:** mặc định **bật trên mobile, tắt trên desktop**. Giới hạn tốc độ xoay mobile 180°/s.
8. **Sàn FPS:** FPP/TPP dùng cùng sàn **45 FPS desktop** (§6.1); dưới sàn 3 giây ⇒ hạ preset (§6.5) và rút `far` FPP 120 → 80 m trước khi hạ chất lượng khác; mobile đo, mục tiêu 30 FPS ổn định (không cổng).

### 2A.6. Chi tiết gần camera (LOD theo khoảng cách, không theo chế độ; DEC-154)

Thêm **tầng LOD-N ("gần")** vào hệ 3 tầng hiện có, chọn theo khoảng cách camera → vật thể (histeresis ±1 m):

| Tầng | Khoảng cách | NPC (primitive) | Ghi chú |
| :--- | :--- | :--- | :--- |
| **LOD-N** (mới) | ≤ **6 m** | **≤ 900 tri**: thân capsule 12 radial, đầu sphere 12×8, **tóc** nửa cầu, **tay 2 đoạn** + bàn tay, chân 2 đoạn, **mặt dán 4 biểu cảm** (plane trên đầu, atlas 256² gồm trung tính/sốt ruột/bực/vui) | **Tối đa 8 NPC LOD-N** cùng lúc (xa hơn rơi về LOD0); 1 InstancedMesh thêm cho mặt (+1 draw) |
| LOD0 | 6-25 m | ≤ 400 tri (§3.2) | Như cũ |
| LOD1 | 25-45 m | ≤ 90 tri | Như cũ |
| LOD2 | > 45 m | ≤ 12 tri / billboard | Như cũ |

Camera Tổng quan ở 18-63 m không bao giờ vào LOD-N nên **ngân sách Tổng quan không đổi**.

**Làm được bằng primitive ngay (VS2.2):**
- NPC LOD-N (như bảng), hoạt ảnh thủ tục thêm `Avatar_Point` cho tay 2 đoạn.
- Mặt tiền/cửa/cửa cuốn/biển: **hộp + canvas texture**. Ở độ cao mắt 1.6 m, tầng trệt cần thêm vài chi tiết hình học (khung cửa, gờ, hiên, đèn) và texture 512² vẽ canvas (gạch, ố, kính); biển **quán của mình** canvas **1024×256** khi avatar cách < 12 m (swap texture), biển khác giữ 512².
- Quầy, POS, QR, ray phiếu, bàn, ghế, ly/dĩa (box/cylinder nhỏ), nồi lẩu (cylinder + hơi nước sprite), kệ App: đủ ở khoảng cách 1-3 m khi thêm vát cạnh `Box` (bevel nhẹ) và màu vertex AO; màn hình POS = canvas texture.
- Cây me gần: thân cylinder 8 mặt + 3 icosahedron tán chồng (≤ 250 tri/cây), chấp nhận thô.

**Cần model riêng (VS2+ đánh giá, Designer + Tech Lead; DEC-154):**

| Hạng mục | Vì sao primitive không đủ ở khoảng cách gần | Quy cách đề xuất (đặt trước cho outsource) |
| :--- | :--- | :--- |
| **NPC LOD-N** (khuôn mặt, tay, nếp áo) | Capsule/sphere lộ rõ "búp bê" ở 1-3 m | glTF, ≤ **2.500 tri**, ≤ 25 bone hoặc vertex-animation-texture để instanced; 5 kiểu khách + R1 + avatar; 1 atlas 512² mỗi kiểu (outfit palette); 4 biểu cảm |
| **Bàn tay/cẳng tay FPP** | Hai khối box thô | 2 mesh ≤ 400 tri/tay, 1 texture 256² |
| **Máy pha cà phê, nồi/bếp lẩu, POS** | Là vật nhìn rõ nhất khi đứng quầy | glTF ≤ 1.500 tri/vật, texture 512²; 2 cấp CapEx (Art Bible §3.4) |
| **Xe máy gần** | 3 hộp + 2 trụ nhìn thô ở 2-3 m | glTF ≤ 1.200 tri, 3 màu |
| **Cây me gần** | Tán tròn đơn điệu | glTF hoặc 3 billboard chéo ≤ 600 tri |
| **Mặt tiền tầng trệt Q1** | Chi tiết cửa/ban công/dây điện | Kit M-G01 (§7.3), LOD-N ≤ 3.000 tri/module |

Tất cả model riêng được thay dần (primitive làm fallback) và nạp lười (§6.6); **không chặn VS2.2**.

### 2A.7. Ánh sáng gần, bóng và biển hiệu ở tầm mắt người

| Hạng mục | Quy tắc (FPP/TPP) |
| :--- | :--- |
| Mặt trời/trời | Dùng đúng 11 khóa ánh sáng theo `minuteOfDay` (§8A.3): không đổi theo chế độ máy ảnh |
| **Bóng đổ thật (desktop High)** | 1 shadow map 1024², **hình hộp trực giao theo avatar, bán kính 20 m** (Tổng quan: 35 m); texel ≈ 4 cm; PCF mềm; tắt khi độ cao mặt trời < 8° (đã có §8A.7), mờ dần < 12° để không có bóng dài vô lý; bóng đêm tắt hẳn |
| Bóng avatar ở FPP | Proxy bóng (§2A.3): vẫn có bóng người dưới chân trên sàn |
| Preset Med/Low | **Blob shadow** (ellipse kéo giãn theo `uSunDir`) cho NPC gần; Low: bán kính 0.35 m cho LOD-N/LOD0 |
| **Đèn trần/ánh sáng trong quán** | §8A.6; ở FPP trần nhìn thấy nên tấm đèn trần emissive (InstancedMesh, ≤ 30 tấm) phải ở cao 2.8 m và có `emissiveIntensity` ≤ 1.6 để không chói; **không thêm point light** (draw call/shader) |
| **Biển hiệu neon ở mắt người** | Emissive + **vầng sáng additive** (billboard mềm, ≤ 20 vầng, cùng InstancedMesh VFX có sẵn); cường độ theo `glow` instance (quán đóng = 0) như §8A.7; không bloom; chữ biển quán mình canvas 1024×256 khi gần; neon nhấp nháy ≤ 2 Hz |
| Kính mặt tiền | Màu phẳng alpha 0.35 (không phản chiếu thật, fallback cấp 2 Art Bible §1.5); 1 lớp trong suốt duy nhất, không chồng |
| Mặt trời đối diện (giờ vàng) | Có **đĩa mặt trời** ở trời (1 quad, +1 draw nằm trong nhóm sao/trăng §8A.7); **không lens flare, không bloom**; tránh chói bằng độ sáng trời trần ≤ giá trị khóa |
| Sương gần | Ban sáng (K1-K2): fog FPP 80-120 m nên thấy rõ sương trong tầm mắt; không thêm hạt nặng |
| Tone mapping | Giữ mặc định (không tone mapping), sRGB đúng; tránh đổi theo chế độ |

### 2A.8. Ngân sách render theo chế độ (cổng; "số ngặt hơn là cổng")

Nguyên tắc (DEC-146): **không nới** cổng Tổng quan của §6.2; chế độ avatar có cổng riêng **ngặt hơn hoặc bằng** cổng Tổng quan tương ứng, vì (a) frustum nhìn ngang tầm mắt cắt bỏ phần lớn cảnh, (b) có thêm chi tiết LOD-N. Nới lên chỉ bằng DEC + số đo (Tech Lead đề xuất, BA duyệt).

| Chế độ | Draw call / Tam giác (desktop, cổng) | Ước tính | Agent vẽ | FPS (mục tiêu / sàn) | Mobile (đo, không cổng) |
| :--- | :-: | :-: | :-: | :-: | :-: |
| ① Tổng quan, Camera Phố | VS1 **≤ 60 / 60k**; VS2+ **≤ 120 / 120k** (không đổi) | 47-80 draw, 41-83k tri | theo VS (30/60/60/100 có điều kiện) | 60 / 45 | 60 / 50k |
| ① Tổng quan, Camera Quán | **≤ 90 / 70k** (không đổi) | ≈ 75 draw, 55k tri | ≤ 15 | 60 / 45 | 50 / 30k |
| **② TPP / ③ FPP, ngoài phố** | **≤ 100 / ≤ 100k** (ngặt hơn Tổng quan 120/120k) | ≈ 80 draw, 80-92k tri | ≤ 60 (VS2-VS3); LOD-N ≤ 8 | 60 / 45 | **≤ 60 / ≤ 45k**, Agent 30, LOD-N ≤ 4 |
| **② TPP / ③ FPP, trong quán** | **≤ 90 / ≤ 70k** (bằng Camera Quán) | ≈ 75 draw, 55k tri | ≤ 15; LOD-N ≤ 8 | 60 / 45 | ≤ 50 / ≤ 30k, LOD-N ≤ 4 |

Phân bổ ước tính **TPP/FPP ngoài phố** (desktop High): mặt đất 3 / 0.4k; mặt tiền A+B+tháp (LOD gần 40 m) 14 / 36k; biển + vầng 5 / 1.5k; props 8 / 11k; xe máy 3 / 6k; NPC (8 LOD-N + còn lại) 13 / 20k (+1 draw cho mặt dán); vòng đệm+icon 2 / 0.6k; VFX 4 / 1k; quán người chơi (ngoài) 10 / 14k; bóng/trời/sương 3 / 0.2k; avatar 2 / 0.5k; viền chọn + UI 3D 2 / 0.6k ⇒ **≈ 69 draw (+15% dự phòng ≈ 80), ≈ 92k tri**. Nếu vượt 100k tri: facade ở > 40 m xuống LOD1 (tiết kiệm ≈ 10k).

Phân bổ ước tính **TPP/FPP trong quán**: nội thất cận cảnh 40 / 30k; tường/sàn/trần/cửa 6 / 2k; NPC (≤ 15, 8 LOD-N) 12 / 9k; **phố nhìn qua cửa/kính chỉ vẽ trong bán kính 25 m quanh cửa**, ngoài đó ẩn: 12 / 12k; avatar 2 / 0.5k; VFX 4 / 1k; UI 3D 2 / 0.6k ⇒ **≈ 78 draw, ≈ 55k tri**.

Các số chung (không đổi): VRAM texture ≤ 96 MB desktop; tải lần đầu ≤ 2 MB không tính Three.js; texture mới ở 2A: **mặt NPC 256²**, **biển 1024×256** (1 cái, tải lười) ≤ 20 KB; JS khung ≤ 4 ms (va chạm < 0.1 ms, raycast chọn < 0.05 ms). Fallback FPP/TPP khi dưới sàn: (1) rút `far` 120 → 80 m; (2) LOD-N cap 8 → 4 → 0; (3) shadow map → blob; (4) mặt dán tắt; (5) dpr 1.25 trên mobile (§6.7).

### 2A.9. Thông tin "pull" khi nhắm/bấm (Giảng viên `02` §30; DEC-152)

Nguyên tắc pull (Giảng viên §30.2): lúc đối tượng xuất hiện chỉ có **tên + biểu tượng (+ đồng hồ đếm ngược nếu là sự cố)**; **số tác động** ("đã mất ... đ", `CMLoss`) chỉ hiện **khi người chơi chạm/chủ động bấm**. Avatar chỉ là **đường vào khác** cho cùng thẻ/lệnh (không có lệnh chỉ tồn tại ở FPP/TPP).

| Bước | FPP/TPP | Hiện gì |
| :--- | :--- | :--- |
| **0. Không ngắm** | — | Chỉ cảnh + vòng đệm/icon sẵn có (§3.3) + dải sự cố HUD |
| **1. Ngắm (hover, ≥ 0.4 s)** | Tia từ tâm (FPP) hoặc chấm ngắm TPP, **cách tối đa 6 m ngoài phố, 4 m trong quán** | **Viền sáng** trên đối tượng (inverted-hull scale 1.04, +1 draw, một đối tượng một lúc, màu `--blue`) + **thẻ pull mini** (DOM, gắn cạnh chấm ngắm, tối đa 1 thẻ): **khách** = icon trạng thái + vai (tên loại); **quầy** = tên trạm + số người xếp (số đếm, không phải số tiền); **POS/QR** = kênh + trạng thái (chạy/lỗi); **ray phiếu** = số phiếu + màu phiếu cũ nhất; **ghim sự cố** = tên + đếm ngược |
| **2. Bấm (click/`E`/tap)** | Mở **thẻ chi tiết** (DOM) | Số: thời gian chờ, tiền, `CMLoss`, lý do; **nút lệnh đúng của hệ thống** (Theo dõi khách, Gọi thời vụ, Voucher...), gửi qua cùng pipeline lệnh server-authoritative |
| **3. Hiệu ứng avatar** | `Avatar_Point` hướng về đối tượng 1.5 s | Chỉ trình diễn |

Quy tắc: tối đa **1 thẻ mini + 1 thẻ chi tiết**; di chuyển ra xa hoặc nhìn đi thì thẻ mini tắt, thẻ chi tiết giữ cho tới khi đóng (`Esc`/nút X). Không bao giờ chữ dài trên đầu NPC (§0). **Khách bị theo dõi** (US theo dõi) có viền bền (không cần ngắm) và mũi tên mép màn hình khi ra ngoài tầm nhìn. Trên mobile: thẻ chi tiết là **bottom sheet**, thẻ mini hiện sau khi chạm (không có hover).

**Bài học của người chơi nhập vai:** FPP nhìn gần nhưng **hẹp**; dải sự cố HUD + mũi tên mép màn hình (2A.1 mục 6) bảo đảm không bỏ lỡ sự cố; Tổng quan vẫn tốt hơn để thấy **dòng người và so quán**. Chi tiết lợi/hại do Giảng viên viết (Phụ lục B nhiệm vụ).

### 2A.10. Wireframe ASCII

**Chú thích chung:** `[①][②][③]` = nút chế độ (①Tổng quan, ②TPP, ③FPP, dấu `●` = đang chọn); `(+)` = chấm ngắm; `◔` cung kiên nhẫn; `▲!` bực; `✓` hài lòng; `$`/`◼` thanh toán; `✕` lỗi; `◀`/`▶` mũi tên mép màn hình.

**① FPP — trong quán, nhìn từ cửa vào quầy (Cà phê):**

```
┌───────────────────────────────────────────────────────────────────┐
│ 08:42 · SÁNG ▓▓▓░░░░          [Tablet]        [①][②][③●] [⚙]      │
│ ▲! INC-01 (◔ đếm ngược)                                            │
│ ═══ trần + tấm đèn emissive (3600K) ═════════════════════════════ │
│   [Ray phiếu ▒▒▒▒▒▒▒+4]  (bếp phía sau quầy)    ╔═══ QUẦY ═══╗    │
│                                                   ║ POS(✕) QR ◼ ║    │
│      Bàn1 ◯◯            ◔●  ◔●  ▲!●              ╚═════════════╝    │
│                          (hàng đợi, ≤ 12 icon)                      │
│                                (+)                                  │
│  ┌ thẻ pull mini ───────┐                               ◀ ⚑ 18m   │
│  │ ▲! Khách · bực       │    <- viền `--blue` quanh khách ngắm      │
│  │ [E] Chi tiết         │                                           │
│  └──────────────────────┘                    [joystick/WASD]       │
└───────────────────────────────────────────────────────────────────┘
```

**② TPP — trong quán, camera sau vai phải (tay đòn 2.0 m):**

```
┌───────────────────────────────────────────────────────────────────┐
│ 08:42 · SÁNG ▓▓▓░░░░                          [①][②●][③] [⚙]      │
│ ▲! INC-01 (◔)                                                      │
│ ═══ trần ══════════════════════════════════════════════════════════ │
│                      [Ray phiếu ▒▒▒▒▒]        ╔═══ QUẦY ═══╗        │
│                                                ║ POS  QR ◼  ║        │
│     ◔●  ◔●                                    ╚════════════╝        │
│       ◔●              (+)  <- chấm ngắm cách avatar 6 m            │
│            ☻ avatar (vòng `--blue`, tạp dề màu thương hiệu)        │
│            ↑ vai phải +0.30 m, avatar lệch trái màn hình           │
│  ┌ thẻ pull ──────────┐                          [joystick/WASD]  │
│  │ ◔ Khách · đang chờ │                                            │
│  └────────────────────┘                                            │
└───────────────────────────────────────────────────────────────────┘
```

**③ FPP — ngoài phố, đứng vỉa hè nhìn dọc phố:**

```
┌───────────────────────────────────────────────────────────────────┐
│ 12:10 · TRƯA ▓▓▓▓▓░░░         [Tablet]          [①][②][③●] [⚙]    │
│ ⚑ INC-06 Shipper ×3                                                │
│        tháp kính nền ░░░░  trời `#8FC7E8`                          │
│  ┌──────┐┌─────┐┌═══════╗┌─────┐                                    │
│  │ CÀ   ││CHO  ││ QUÁN  ║│LẨU/ │   <- mặt tiền ở tầm mắt             │
│  │ PHÊ  ││THUÊ ││ CỦA   ║│ĂN   │      biển neon + vầng sáng          │
│  │ NPC  ││     ││ BẠN ▣ ║│VẶT  │                                    │
│  └──────┘└─────┘└═══════╝└─────┘                                    │
│  ●  ◔● ●●      xe máy đậu       (+)   ●(người đi bộ gần, LOD-N)    │
│  ───────────────── vỉa hè (1.5 m đi bộ) ─────────────────────────  │
│  ◀ ▲!(sự cố ở quán sau lưng)                                       │
└───────────────────────────────────────────────────────────────────┘
```

**④ TPP — ngoài phố, camera sau vai (tay đòn 2.8 m):**

```
┌───────────────────────────────────────────────────────────────────┐
│ 12:10 · TRƯA ▓▓▓▓▓░░░                          [①][②●][③] [⚙]    │
│ ⚑ INC-06 Shipper ×3                                                │
│   tháp nền ░░░░   mặt tiền quán A4..A7 ở tầm nhìn xiên            │
│  ┌─────┐┌═══════╗┌─────┐          ●  ◔●                           │
│  │CÀ   ││QUÁN   ║│LẨU/ │        người đi bộ                       │
│  │PHÊ  ││BẠN ▣  ║│ĂN   │                                          │
│  └─────┘└═══════╝└─────┘                                           │
│            ☻ avatar (lệch trái, vòng `--blue`, bóng đổ trên vỉa)   │
│            ↑ camera cao 1.9 m, pitch -10°, tránh xuyên tường       │
│  ┌ thẻ pull mini ───┐   (+)                         [joystick]     │
│  │ ▣ Quán · 9 chờ   │                                              │
│  └──────────────────┘                                              │
└───────────────────────────────────────────────────────────────────┘
```

### 2A.11. Việc mở của Phụ lục B

| # | Vấn đề | Mặc định / ghi chú |
| :-- | :--- | :--- |
| 1 | **O-12 (chủ dự án):** diễn giải "TTP" = TPP; avatar có kéo lên VS1 không | Mặc định điều phối: VS1 1 camera Tổng quan, VS2.2 thêm avatar + TPP + FPP |
| 2 | Tech Lead: kiến trúc client camera/avatar/input tách khỏi Sim; `StreetModel` JSON cần xuất danh sách vật cản 2D và vùng đi được | Designer cung cấp quy cách §2A.4 |
| 3 | Giảng viên: lớp thông tin khi nhập vai, lợi/hại FPP so với Tổng quan, tránh bỏ lỡ sự cố | Dải sự cố HUD + mũi tên mép (2A.1) là đề xuất; Giảng viên chốt |
| 4 | BA: story/AC chuyển góc nhìn, di chuyển, tương tác, MoSCoW | Designer cung cấp số ở 2A.2, 2A.4, 2A.8 |
| 5 | Model riêng cho NPC/nội thất gần (2A.6) | Đánh giá ở đầu VS2.2 sau khi đo FPS với primitive LOD-N |

---

## 3. Nhân vật khách (NPC) tối thiểu cho web

### 3.1. Thư viện kiểu mẫu (silhouette)

Tổng cộng **5 kiểu khách + 3 vai trò + 1 phương tiện** = 9 kiểu, tất cả dựng từ primitive. Phân biệt bằng **tỷ lệ/phụ kiện/bóng đổ**, không bằng màu (màu dành cho cảm xúc, §0.3).

| # | Kiểu | Silhouette (primitive) | Nhận diện từ xa | Màu áo (thấp bão hòa, đổi theo instance) |
| :--- | :--- | :--- | :--- | :--- |
| C1 | Nhân viên văn phòng | Thân hộp hẹp cao 1.7 m, **cặp/túi** (box nhỏ bên hông) | Bóng thẳng, có túi | xám/chàm `#4A5568`, `#2E3A4A` |
| C2 | Sinh viên | Thân ngắn hơn, **ba lô** (box lớn sau lưng) | Bóng "gù" ba lô | be/xanh rêu `#8A8F6B`, `#7A8A8C` |
| C3 | Du khách | Thân bình thường, **mũ rộng vành** (cylinder dẹt) | Mũ rộng | trắng ngà `#D8D3C4`, nâu nhạt |
| C4 | Người lớn tuổi/gia đình | Thấp 1.55 m, hơi chùng vai, **nón lá** (cone) hoặc túi chợ | Chóp nón | nâu/xanh lá đục `#6B5B4A`, `#5E7A6B` |
| C5 | Trẻ em | Tỷ lệ 0.6, đi kèm C4 | Nhỏ, đi theo người lớn | màu tươi nhẹ (không dùng 4 token) |
| R1 | Nhân viên quán | Thân hộp + **tạp dề** (plane trước ngực) + mũ | Tạp dề màu thương hiệu quán | màu thương hiệu người chơi (Art Bible §5.5, ≤ 2 màu) |
| R2 | Shipper | Thân + **mũ bảo hiểm** (sphere lớn) + **túi giữ nhiệt** lớn sau lưng, **đi kèm xe máy** | Túi vuông lớn | `#39C46B` hoặc `#FF8A3D` (Art Bible §5.3; ngoại lệ cố ý: màu hãng, không phải cảm xúc) |
| R3 | Thanh tra — **HOÃN (ngoài MVP)**: sự cố "Thanh tra đến" bị loại (`06` §2.1, O-10), giữ kiểu mẫu làm ý tưởng chờ | Thân + mũ cứng + **kẹp hồ sơ** (plane nhỏ) | Áo đồng nhất khác kiểu khách | `#1E3A5F` + viền vàng `#D8C050` |
| V1 | Xe máy (người đi đường + shipper) | Box thân + 2 cylinder bánh + box ghế, đi cùng R2 | Hình khối "xe máy" | màu trung tính |

Lưu ý chống nhầm: shipper R2 dùng màu hãng (`#39C46B`/`#FF8A3D`) rất gần `--pos`; vì thế vòng cảm xúc dưới chân là **vòng đệm** (phẳng, dưới đất) còn màu hãng ở áo/túi; hơn nữa shipper luôn có xe máy + túi nên không bị nhầm với khách hài lòng. Nếu thử nghiệm cho thấy nhầm, đổi màu hãng 1 sang `#2E8B8B`.

### 3.2. Cấu trúc primitive và LOD (web)

| Bộ phận | Hình khối Three.js | Số tam giác (≈) |
| :--- | :--- | :--- |
| Thân | `CapsuleGeometry` (r=0.22, len=0.6, 4 cap seg, 8 radial) | ~96 |
| Đầu | `SphereGeometry` (r=0.13, 8×6) | ~80 |
| Chân ×2 | `BoxGeometry` 0.12×0.8×0.12 (2 chân ghép) | 24 |
| Tay ×2 | `BoxGeometry` 0.09×0.6×0.09 | 24 |
| Phụ kiện (túi, ba lô, nón...) | box/cone/cylinder thấp | 12-40 |
| **LOD0 (≤ 25 m)** | Đủ các bộ phận | **≤ 330, trần 400** |
| **LOD1 (25-45 m)** | 1 capsule 6 radial + 1 sphere nhỏ, không tay chân | **≤ 90** |
| **LOD2 (> 45 m)** | 1 capsule 5 radial thấp, hoặc billboard 2 tri (impostor) | **≤ 12** |

Tất cả dùng `InstancedMesh`; mỗi bộ phận là 1 InstancedMesh dùng chung cho mọi kiểu C1..C5, R1..R3 (kiểu khác nhau chỉ ở scale, màu instance, phụ kiện). Số `InstancedMesh` cho nhân vật ≈ **9** (thân, đầu, chân, tay, 4 loại phụ kiện, vòng đệm) ⇒ **9 draw call** cho toàn bộ NPC LOD0 (không phụ thuộc số lượng).

### 3.3. Cảm xúc: vòng đệm màu + biểu tượng nổi

Cảm xúc là **trạng thái Sim phát ra** (từ `θ_balk`, `L_tol`, thời gian chờ so với SLA); client chỉ ánh xạ sang hình.

**Vòng đệm dưới chân** (disc phẳng r=0.45 m, màu = trạng thái; có ở mọi mức camera, rẻ):

| Trạng thái Sim → hình | Màu vòng | Biểu tượng nổi (billboard 0.35 m, T2) | Hình (không phụ thuộc màu) |
| :--- | :--- | :--- | :--- |
| Chờ bình thường (đang chờ trong SLA) | `--warn #D4A24C` | **Vòng cung kiên nhẫn**: cung tròn mỏng giảm dần theo % kiên nhẫn còn lại | Cung tròn |
| Sốt ruột (kiên nhẫn < 50%) | nội suy `--warn → --neg` theo % còn lại | Cung kiên nhẫn đổi màu cùng chiều + rung nhẹ 1-2 px | Cung tròn + rung |
| Bực / sắp bỏ đi / phàn nàn | `--neg #FF6B6B` | **Dấu "!" trong hình tam giác** | Tam giác "!" |
| Hài lòng (đã nhận món, đánh giá tốt) | `--pos #3DD68C` | **Dấu tích ✓ trong vòng tròn** | Dấu tích |
| Đang trả tiền | `--blue #4C9FD4` | **Đồng xu** (tiền mặt) hoặc **ô QR** (QR) nhấp 0.4 s | Xu / ô vuông QR |
| Đi dạo, chưa vào quán / đã rời | vòng ẩn (không vẽ) hoặc xám nhạt `#8A8F9A` (không phải token trạng thái) | — | — |

- Biểu tượng chọn từ **1 atlas 256×256** (4×4 ô 64 px, dưới 20 KB PNG) vẽ bằng `InstancedMesh` + shader billboard (xoay mặt về camera), mỗi instance 1 UV offset + 1 tint. **1 draw call** cho tất cả icon.
- Cung kiên nhẫn: shader vẽ cung theo thuộc tính `patience ∈ [0,1]` (không cần texture riêng).
- Vòng đệm là cùng 1 InstancedMesh (disc) với màu theo `instanceColor`.
- Kích thước tối thiểu trên màn hình: 18 px (desktop), 24 px (mobile).
- Cường độ 3 cấp (Art Bible §4.2) tương ứng: vòng đệm tĩnh → vòng + cung dần đổi màu → vòng `--neg` + tam giác "!" nhấp 1 Hz.

### 3.4. Bộ hoạt ảnh tối thiểu (thủ tục, không clip)

Hoạt ảnh sinh từ biến đổi ma trận instance (CPU, ≤ 60 NPC × 7 phần = 420 phép cập nhật/khung, ~0.2 ms) hoặc vertex shader (sin theo `phase` per-instance). **Không dùng skeleton.** Tên clip theo quy ước Art Bible §7.4 (`Wait_Impatient`, `Leave_Disappointed`) để khi chuyển sang model thật thì map 1-1.

| Clip | Sự kiện Sim kích hoạt | Chuyển động thủ tục | Ghi chú |
| :--- | :--- | :--- | :--- |
| `Walk` | `Appear`, `WalkToShop`, `Leave*` | Chân luân phiên ±25°, thân bob 3 cm, nhịp 1.8 Hz × tốc độ | Tốc độ đi bộ nội suy giữa 2 điểm waypoint theo tick |
| `Walk_Pass` | `PassBy` (quyết định không vào) | Như Walk, không ngoái đầu | Khách "đi qua" là Agent thật (Sim đã quyết định không vào) |
| `Idle_Wait` | `Queue` (xếp hàng) | Đứng, lắc nhẹ trọng tâm ±2°, chậm 0.3 Hz | Kèm vòng đệm `--warn` |
| `Wait_Impatient` | kiên nhẫn < 50% | Giậm chân (chân đổi nhịp 1.2 Hz), quay đầu ±30° nhìn quanh, ngực phập phồng (scale thân 2%) | Art Bible §5.2 |
| `Order` | `OrderPlaced` | Tiến lại quầy, nâng tay phải 60° 0.6 s, gật đầu | Icon cung kiên nhẫn dừng |
| `Receive` | `ItemHandedOver` | Đưa 2 tay ra trước 0.5 s, đón box nhỏ (món/ly) xuất hiện ở tay | Prop "món" = box 0.1 m nhỏ theo màu món |
| `Pay` | `PaymentStarted` → `PaymentDone` | Tay đưa tiền/điện thoại ra quầy 0.6 s; icon `--blue`; xong: icon đổi sang ✓ `--pos` | QR: flash `--blue` ở ô QR 0.3 s |
| `Eat_Sit` | `SeatedDine` (dine-in) | Ngồi (hạ thân 0.45 m), đầu cúi nhẹ định kỳ | Chỉ khi có bàn |
| `Leave_Happy` | `LeaveSatisfied` | Gật đầu, quay lưng, Walk | Icon ✓ 1.5 s rồi tắt |
| `Leave_Disappointed` | `Balk` / `LeaveUnhappy` | Quay lưng rời hàng, lắc đầu 1 chu kỳ, Walk nhanh hơn 20% | Icon "!" `--neg` 1.5 s |
| `Staff_Work` | R1 đang pha chế/nấu | Tay lặp (khuấy/bấm), xoay thân 30° giữa quầy-bếp | Tốc độ ∝ năng lực bếp (Art Bible §3.4: CapEx cao mượt hơn) |
| `Staff_Run` | quá tải / đông đột xuất | Walk × 1.6, thân nghiêng 10° | Nhân viên chạy (feedback loop chuẩn) |
| `Staff_Idle` | không có việc | Khoanh tay/lau quầy | Utilization thấp, nhất quán Art Bible §4.1 |
| `Ship_Arrive`/`Ship_Wait` | `ShipperArrive`, `ShipperWaiting` | Xe máy đến, dừng sát vỉa, người xuống (chân 0.3 s), đứng ngó điện thoại; chờ lâu: lắc chân + nhìn đồng hồ | Shipper chờ = tín hiệu bếp chậm |
| `Check_Watch` | tín hiệu "hàng tăng ≥ 2 phút" của INC-01 (dấu vết dự báo) | Giơ tay trái lên cổ tay 0.8 s, nghiêng đầu nhìn xuống, rồi hạ; lặp mỗi 6-8 s thực | Biến thể nhẹ của `Wait_Impatient`, dùng cho dấu vết INC-01 |
| `Inspect` (hoãn) | — | Đi chậm 0.7×, dừng ở cửa 3 s, kẹp hồ sơ ghi 1 Hz | R3, không dựng trong MVP |

Đồng bộ với tick: 1 tick = 10 s thực (online) / tập lái tăng tốc (DEC-108). Client nhận sự kiện có `tick`, giữ **bộ đệm trễ 1 tick (10 s)** để nội suy mượt; vị trí = lerp(waypoint_k, waypoint_k+1, t_trong_tick). Nếu client chậm hơn > 3 tick: **snap** tới trạng thái hiện hành (ẩn → fade-in 0.3 s), không phát lại backlog.

### 3.5. Nhân viên quán & Shipper (tóm tắt vị trí đứng)

| Vai | Số lượng slice | Vị trí | Hành vi |
| :--- | :--- | :--- | :--- |
| Thu ngân/barista (R1) | 1-2 (theo nhân sự thật trong ledger) | Sau quầy order; pha chế ở khu bếp | `Staff_Work`, `Staff_Run`, `Staff_Idle` theo tải bếp; số R1 hiển thị = headcount ca đang làm (Art Bible nguyên tắc song ngữ) |
| Shipper (R2) | 0-4 cùng lúc | Dừng ở làn đỗ trước quán, đứng cạnh điểm "nhận đơn app" | `Ship_Arrive` → `Ship_Wait` → nhận túi → rời; số shipper đứng chờ = tồn đơn app |
| Thanh tra (R3) | **hoãn** (0 trong MVP) | Chỉ khi sự cố "Thanh tra" được đưa lại (O-10, cần đòn bẩy người chơi + LO duyệt; VS5+) | `Inspect` (hoãn) |

---

## 4. Nội thất quán tối thiểu

### 4.1. Chọn 2 FnbFormat để dựng slice

| Format | Vì sao chọn | Điều nó dạy nhìn thấy được |
| :--- | :--- | :--- |
| **Quán nước/Cà phê (chính)** | Dòng khách nhanh, mỗi ly ngắn, thanh toán ngay tại quầy, độ phù hợp giao hàng cao ⇒ thấy cả khách tại chỗ và shipper | Hàng đợi quầy, tốc độ bếp, kênh QR/tiền mặt, shipper chờ |
| **Quán lẩu (phụ)** | Đối lập hoàn toàn: ít khách, chiếm bàn lâu, bếp nặng, độ phù hợp giao hàng thấp (Brief #07: rủi ro khi > 40% giao hàng) | Bàn đầy là nút cổ chai, bếp quá tải khi trộn dine-in + giao hàng, thanh toán cuối bữa |

Hai format **dùng chung bộ khung** (cùng mặt bằng 5 × 12 m, cùng quầy, cùng hệ phiếu); chỉ khác số bàn, vị trí thanh toán và vật dụng bếp, nên chỉ ~30% asset thêm.

### 4.2. Mặt bằng nội thất (5 m × 12 m, đơn vị mét, cửa ở phía phố)

**Cà phê (mặc định), thanh toán trước tại quầy:**

```
        ← 5 m →                                  BÊN TRONG (cutaway từ phố nhìn vào)
   ┌─────────────────┐ 12 m (sâu)
   │ [Kho] [Bếp/Pha chế ▓▓▓▓]   │  y=12..8   Khu BẾP: máy pha, tủ lạnh, Ray phiếu ▒▒▒▒▒▒▒▒
   │      ╔═════ QUẦY ORDER + THANH TOÁN ═════╗ │  y=8..7   Quầy 4.0 × 0.8 m, 2 điểm: [ORDER/POS] [Nhận món]
   │      ║ [Thu ngân]  [QR]  [Tiền mặt]  [Nhận] ║ │
   │      ╚═════════════════════════════╝ │
   │  ○ Hàng đợi (xếp dọc 5-7 người) ○○○○○  │  y=7..2   Dải xếp hàng 1.2 m rộng, vạch dẫn
   │  [Bàn1] [Bàn2] [Bàn3]                   │  y=6..2   Khu bàn bên trái (3 bàn 2 chỗ)
   │  [Bàn4] [Bàn5] [Bàn6]                   │            Bên phải (3 bàn 2 chỗ)
   │  [Điểm nhận đơn App] ⚑ gần cửa         │  y=2..1   Kệ/túi chờ shipper
   └────────── CỬA (mặt phố) ──────────────┘  y=0
```
(đơn giản hóa: hàng đợi vuông góc với cửa-quầy; xem wireframe §8.2).

**Lẩu (phụ), thanh toán cuối bữa:**
- Quầy order thu gọn (đặt bàn + nhận đồ mang về), bếp lẩu sau quầy lớn hơn (nồi nước dùng + khu sơ chế), **5 bàn 4 chỗ có nồi lẩu** (cylinder + hơi nước), **điểm thanh toán gần cửa ra** (thu ngân + QR), hàng đợi chỉ ở khu chờ bàn trước cửa (3-4 người), không ở quầy.

### 4.3. Danh mục thiết bị nội thất (đều dựng được bằng primitive)

| Vật | Cà phê | Lẩu | Hình khối primitive | Ghi chú tín hiệu |
| :--- | :---: | :---: | :--- | :--- |
| **Quầy order/thanh toán** | x | x (nhỏ) | Box 4×0.8×1.0 + mặt quầy box mỏng | Chỗ nhìn thấy hàng đợi dừng; dải sáng `--blue` ở điểm POS khi có giao dịch |
| **POS/máy tính tiền** | x | x | Box nhỏ + màn plane | Nhấp `--blue` khi xử lý; `--neg` + ✕ khi lỗi (§5) |
| **Điểm QR** | x | x | Tấm đứng plane 0.15×0.15 có texture ô QR giả (canvas 64×64) | Flash `--blue` khi quét |
| **Ngăn kéo tiền mặt** | x | x | Box nhỏ mở trượt | Nhấp mở khi có thanh toán tiền mặt (tờ tiền: plane xanh/nâu nhạt) |
| **Ray phiếu bếp (ticket rail)** | x | x | Thanh ngang (box) trên tường bếp + tối đa 8 phiếu (plane 0.12×0.18) | **Thấy hàng đợi `PrepTicket`** (DEC-105): mỗi phiếu = 1 đơn; màu viền theo tuổi (`--pos` < 50% SLA, `--warn` 50-100%, `--neg` quá hạn); > 8 phiếu: huy hiệu "+N" |
| **Khu bếp/pha chế** | máy espresso (box + cylinder), tủ lạnh (box) | bếp lẩu, nồi nước dùng (cylinder lớn), khay sơ chế | Cụm primitive | Tốc độ `Staff_Work` ∝ CapEx; khói/hơi: `--` §5 |
| **Bàn** | 6 bàn 2 chỗ | 5 bàn 4 chỗ + nồi lẩu | Cylinder (mặt) + cylinder (chân), ghế = box nhỏ | Đầy/trống nhìn thấy trực tiếp (song ngữ với Occupancy); bàn chờ dọn có dĩa bẩn (box nhỏ) |
| **Ghế** | x | x | Box 0.4×0.45×0.4 (InstancedMesh) | — |
| **Vạch xếp hàng/cột chắn** | x | — | Box mỏng sát sàn, 2 cột chắn (cylinder) | Hàng vượt vạch = tràn ra phố |
| **Kệ nhận đơn App** | x | x | Kệ box + túi giao hàng (box có logo nhỏ) | Số túi xếp = tồn đơn giao; Art Bible §4.4 |
| **Biển menu** | x | x | Plane + canvas text | Hết món: gạch chéo (§5) |
| **Biển hiệu mặt tiền** | x | x | Box + canvas texture sign atlas | Tắt/nhấp theo trạng thái (Art Bible §4.3) |
| **Máy cũ vs mới (CapEx)** | xám xỉn `#8A8A82` vs inox `#D8DADC` | idem | Đổi vật liệu màu | Art Bible §3.4 |

Vị trí tiêu chuẩn từ cửa: **cửa → vạch xếp hàng → quầy order → điểm nhận món → bàn/ra cửa** (luồng chữ U). Waypoint graph cho NPC là một đồ thị tay đặt, ~30 nút trong quán, ~120 nút ngoài phố; không navmesh.

### 4.4. Nghiệp vụ → hình khối (bằng chứng "song ngữ")

| Số liệu (Tablet/DOM) | Vật lý trong quán |
| :--- | :--- |
| Hàng đợi quầy L | Số người xếp trong dải 1.2 m; > 7 người tràn ra cửa/vỉa hè |
| `KitchenQueue` độ dài | Số phiếu trên ray (≤ 8 thấy trực tiếp, còn lại "+N") |
| Thời gian chờ trung bình | Màu viền phiếu + vòng kiên nhẫn từng khách |
| Occupancy (số bàn đầy) | Bàn có người/đầy dĩa |
| Tỷ trọng giao hàng | Số túi trên kệ App + số shipper đứng chờ |
| Headcount ca | Số R1 hiện trong quán |

---

## 5. Phản hồi trực quan cho sự cố

**Phạm vi và nguồn mã (v1.0.1):** danh mục **canonical INC-01..INC-09** theo `docs/phase1/06_doi_chieu_pho_song_dong.md` §2 (DEC-144), đánh số theo thứ tự mở khóa U1..U5. Designer chỉ sở hữu *hình thức*; điều kiện kích hoạt/hệ quả Ledger do Economist, giá trị dạy học do Giảng viên. Khóa ổn định trong cấu hình là `defCode`; mã INC chỉ là nhãn tra cứu. Ánh xạ mã cũ của tài liệu này: V01→INC-01, V02→INC-02, V04→**INC-03**, V03→**INC-04**, V05→INC-05, V06→**INC-06**, V07→**INC-07** (gộp), **V08 "Thanh tra đến" bị loại** (không đạt câu 4 bài kiểm tra DEC-106: không có đòn bẩy người chơi chạm được; O-10; chuyển vào ghi chú "ý tưởng loại" cuối mục). Đếm theo DEC-109: **5 Must (INC-01..05)** ở VS3, 7 sau VS4 (thêm INC-06, 07), INC-08 ở VS5 (cần ≥ 2 quán), INC-09 `enabled=false`.

**Ưu tiên dựng (D-1):** P0 = INC-01 (sự cố nghiệm thu VS1, §5.2); P2 = các INC còn lại, theo VS ở bảng.

Quy tắc chung:
- Mỗi sự cố = **1 ghim trên biển quán (Mức 1)** + **hiệu ứng trong quán/trước quán (Mức 2)**. Không chữ dài; ≤ 3 ký tự hoặc số.
- **Thẻ sự cố "pull" (Giảng viên `02` §30.2, `06` §2.5):** lúc sự cố xuất hiện, thẻ/ghim chỉ có **tên + biểu tượng + đồng hồ đếm ngược** (cung tròn quanh ghim giảm dần theo `responseWindowTicks`, BR-053). **Số tác động** ("đã mất 3 khách ≈ …đ") chỉ hiện khi người chơi **chạm** thẻ/hiện tượng, không bao giờ hiện sẵn trên đầu.
- **Ghim** là billboard 0.5 m trên biển, hình theo loại (glyph), màu theo mức nặng: nhẹ `--warn`, nặng `--neg`, thông tin `--blue`. Chạm ghim → tooltip 1 dòng (≤ 8 từ) + nút "Xem".
- **Trần biểu tượng (D-2, Giảng viên §30.6):** L1 **≤ 4 biểu tượng/quán, ≤ 6/phố**, **1 biểu tượng/khách**; đây là trần *biểu tượng*, không phải số agent. **Focus Mode** (người chơi chọn 1 quán/1 khách: các lớp khác mờ 50%) và **4 công tắc lớp** (cảm xúc khách, sự cố, bếp/phiếu, kênh giao hàng) do Giảng viên định nghĩa; Designer vẽ theo, mặc định bật đúng các lớp của bậc U hiện tại. Vượt trần: gộp thành "+N" (§2.4). **BR-051(f):** bỏ về/thanh toán lỗi/hết hàng luôn được vẽ, không bị gộp/cắt khi đang chạm trần vẽ.
- **Âm thanh gợi ý**: Web Audio, 1 sprite file ≤ 130 KB (cộng 2 loop nền §8A.4 vẫn ≤ 250 KB), **tắt tiếng đến khi có thao tác đầu của người chơi** (chính sách autoplay), âm lượng giảm theo khoảng cách, chỉ phát ở Mức 2 và âm "ping" ngắn ở Mức 1. Âm thanh chỉ bổ trợ, không phải kênh duy nhất.
- 3 cấp cường độ (Art Bible §4.2): **C1 nhẹ** (icon + chút chuyển động), **C2 vừa** (thêm hiệu ứng vật lý), **C3 nặng** (hậu quả nhìn thấy: khách bỏ đi, đèn tắt...).
- Tối đa 1 sự cố "kêu" (nhấp nháy + âm) cùng lúc; sự cố khác xếp hàng ở dạng tĩnh (dải sự cố trên HUD). Nhấp nháy ≤ 2 Hz.
- Mỗi hiệu ứng chỉ xuất hiện khi **Sim phát `IncidentRaised(defCode, severity)`**; client không tự suy.

### 5.1. Bảng canonical

| Mã | Sự cố | Bậc / VS | Dấu vết dự báo (Giảng viên §30.4.1) | Icon (hình) / màu | Hiệu ứng nhìn thấy (Mức 2) | Gợi ý âm thanh | Tăng nặng C1 → C3 |
| :--- | :--- | :-: | :--- | :--- | :--- | :--- | :--- |
| **INC-01** | **Hàng dài & khách bỏ về** (gồm nguyên nhân bếp quá tải) | U1 / **VS1** | Hàng tăng ≥ 2 phút; khách **nhìn đồng hồ** (`Check_Watch`) | **Tam giác "!" `--neg`** trên khách; ghim tam giác trên biển; xem §5.2 | §5.2 | "Hừ" ngắn + bước chân đi xa | C1: 1 khách bỏ · C2: ≥ 3 bỏ trong 10 phút game (cờ sự cố), ghim đỏ · C3: hàng thưa hẳn, người đi ngang **không vào** (`Walk_Pass`) |
| **INC-02** | Hết nguyên liệu giữa ca | U2 / VS2 | Chip "sắp hết" ở khu bếp (chỉ thấy khi nhìn bếp) | **Ô vuông gạch chéo `--warn`** trên biển menu; ghim trên biển quán | Món gạch chéo trên biển menu, ngăn lạnh trống; nhân viên mở tủ nhìn vào, nhún vai; khách đứng quầy đổi ý hoặc thay món | "Cạch" tủ + thở dài | C1: 1 món hết · C2: ≥ 3 món · C3: biển "Tạm hết" trước cửa, hàng đợi dừng |
| **INC-03** | Thanh toán lỗi (QR/POS) | U2 / VS3 | Biểu tượng **mạng chập chờn** (nhấp nhẹ ở điểm POS/QR) | **Dấu ✕ trong khung chữ nhật `--neg`** trên điểm POS/QR | Màn POS đỏ, ô QR nhấp `--neg`; khách đưa điện thoại lên rồi lúng túng; hàng sau sốt ruột. Sau lỗi: 55% đổi tiền mặt (khách móc ví), 37% thử lại, 8% bỏ đi | "Bíp bíp" lỗi 2 tiếng | C1: 1 giao dịch · C2: quầy đứng yên, hàng dài hơn · C3: chuyển tiền mặt hàng loạt hoặc bỏ về |
| **INC-04** | Đông đột xuất (cơ hội có điều kiện) | U3 / VS3 | Dòng người qua cửa **dày lên trước** khi quán đông; trời tối sầm/mưa | **Mũi tên vào kép `--blue`** (thông tin) + hàng người dài | Nhóm người xếp hàng nhanh, tràn ra vỉa hè; nhân viên `Staff_Run`; ray phiếu đầy. Không đủ công suất → chuyển thành INC-01 | Ồn đám đông tăng dần | C1: hàng 5-7 · C2: tràn ra vỉa hè, phiếu > 8 ("+N") · C3: hàng chắn lối đi bộ, khách đi ngang né sang lòng đường. Ở VS1 chỉ là fault injector (`enabled=false` bản phát hành), không hiện thẻ |
| **INC-05** | Nhân viên nghỉ đột xuất (gồm bỏ việc giữa ca) | U3 / VS3 | **Ghế trống**, người còn lại chạy qua chạy lại | **Hình người gạch chéo `--warn`** | 1 R1 biến mất, vị trí quầy trống; R1 còn lại `Staff_Run` giữa quầy-bếp; ray phiếu dày | "Chuông điện thoại" ngắn | C1: giảm 1 vị trí · C2: bếp chậm lại rõ, hàng dài · C3: quầy 1 người, khách bỏ về, ghim đỏ |
| **INC-06** | Shipper chờ / đơn giao trễ-hủy | U4 / VS4 (Should) | Shipper **đứng chờ trước cửa** trong khi bàn trong quán cũng chờ | **Túi giao hàng `--blue`**, chuyển `--neg` khi chờ quá hạn | Shipper dừng thành hàng sát vỉa, ngó điện thoại, lắc chân (`Ship_Wait`); kệ App chất túi chưa xong | Tiếng còi xe máy nhẹ | C1: 1-2 shipper · C2: 3-4 shipper chặn làn đỗ · C3: shipper hủy đơn bỏ đi (túi bị rút khỏi kệ) |
| **INC-07** | **Chuỗi phản hồi uy tín** (khách phàn nàn → điểm → lưu lượng giảm trễ; hợp nhất V07) | U4 / VS4 (Should) | Khách rời với biểu tượng bực; **sao tụt dần**; vài ngày sau dòng khách vào cửa **thưa dần** | **Bong bóng thoại "!" `--neg`** trên khách; ghim hình ngôi sao `--warn → --neg` trên biển | Khách bước lại quầy chỉ vào ly/dĩa, nhân viên cúi đầu (cấp C1-C2); **hình ảnh trễ nhiều ngày:** dải sao trên biển tụt từng nấc theo `Rep`; số khách đi ngang rẽ vào cửa **ít dần** ở các ngày sau (mật độ `Enter` giảm, `Walk_Pass` tăng) | Giọng lớn một nhịp | C1: 1 khách phàn nàn, sao tụt 0.1 · C2: lan sang bàn lân cận, sao tụt rõ · C3: nhiều ngày liền, biển ít sao, lưu lượng vào cửa thưa hẳn (số tác động chỉ hiện khi chạm) |
| **INC-08** | Quán bên cạnh khuyến mãi — luồng khách rẽ | U5 / **VS5** (Could, cần ≥ 2 quán) | **Biển khuyến mãi** ở quán bên cạnh; khách dừng nhìn **rồi vào quán kia** | **Biển giảm giá `--blue`** (hình tem % trên biển quán lân cận); ghim thông tin trên quán mình | Biển khuyến mãi màu nổi dựng ở A4/A7; khách đi tới trước **quán mình**, **dừng, nhìn, rồi rẽ sang quán kia** (clip `Balk_Detour`: đứng 1.5 s, quay đầu, đổi hướng; không tam giác "!" vì không phải bỏ về); khoản mất **không có trong sổ** (đây là bài học) | Chuông quảng cáo nhẹ | C1: 1-2 khách rẽ · C2: ≥ 5 khách rẽ/giờ, ghim `--warn` · C3: hàng quán kia đông rõ, quán mình vắng |
| **INC-09** | Hỏng thiết bị — **`enabled=false`, Won't MVP** (tùy chọn, không tính vào "5-8 loại") | — | — | Đèn LED đỏ trên máy `--neg` | Máy pha bốc khói xám `#6B6660`, nhân viên đứng nhìn, bếp giảm 1 trạm (nếu sau này bật) | "Tách" + xì hơi | Không dựng ở MVP |

### 5.2. INC-01 chi tiết (P0, sự cố nghiệm thu VS1; fixture `Beverage`, 1 nhân viên quầy, giờ cao điểm Chiều/Sáng đỉnh phụ)

INC-01 **phái sinh từ trạng thái** (không hazard riêng): `W_thực > T_i`; gắn cờ khi **≥ 3 lần bỏ trong 10 phút game** hoặc bỏ sau `PrepStarted`. Hình ảnh đi theo đúng chuỗi dấu vết → cờ → hậu quả:

| Giai đoạn | Hình ảnh | Chi tiết dựng (primitive) |
| :--- | :--- | :--- |
| **Dấu vết** (trước sự cố, chưa có thẻ) | Hàng dài thêm ≥ 2 phút game; khách cuối hàng `Check_Watch`; vòng đệm khách dần `--warn → --neg` | Vòng đệm + cung kiên nhẫn (§3.3); **không** ghim, không số |
| **Điểm nghẽn** (`bottleneckStation ∈ {Quầy gọi, Bếp, Thanh toán, Giao nhận}`) | Một **vòng đệm lớn nhấp (1 Hz, `--warn`)** quanh trạm nghẽn: quầy gọi (POS), bếp (khu pha chế), thanh toán (điểm QR), giao nhận (điểm nhận món). Ray phiếu: phiếu viền `--warn → --neg` | InstancedMesh vòng đệm có sẵn (r = 0.9 m); 1 instance chỉ vị trí nghẽn |
| **Bỏ về (hành vi)** | Khách trước `PrepStarted`: quay lưng, lắc đầu, rời hàng (`Leave_Disappointed`), tam giác "!" `--neg` 1.5 s; sau `PrepStarted`: tay còn đưa ra rồi rút lại, món (box nhỏ) bị đặt xuống quầy chưa nhận (nhìn thấy "hao hụt") | Clip sẵn có; hộp "món" 0.1 m đặt trên quầy |
| **Cờ sự cố** (≥ 3 bỏ/10 phút) | Ghim tam giác "!" trên biển (`--neg`) + cung đếm ngược `responseWindowTicks` (đề xuất BA: **30 tick**, mặc định "không làm gì"; kết thúc khi hàng < `L_tol` liên tục 10 phút) | Thẻ "pull": tên + biểu tượng + đếm ngược; chạm → số khách bỏ và giá trị `CMLoss` |
| **Phản hồi của người chơi** | Gọi nhân viên thời vụ (đòn bẩy VS1): R1 mới bước vào, `Staff_Run` ra quầy; điểm nghẽn tắt dần; voucher xin lỗi: icon ✓ bay lên đầu khách đang chờ | R1 thứ hai từ cửa kho, 1.5 s |

Âm thanh: ping cảnh báo 1 lần khi cờ bật (Mức 1), "Hừ" nhẹ mỗi lần bỏ (Mức 2). Đồng nhất Art Bible §4.1: số khách xếp hàng = L (số), thanh cảm xúc = màu.

### 5.3. Ghi chú cho Giảng viên/BA (DEC-106)

- INC-01, INC-04, INC-06 đều khớp với `KitchenQueue`/tỷ trọng giao hàng: người chơi tự rút ra nguyên nhân khi thấy **ray phiếu + shipper chờ + hàng đợi** cùng lúc (không popup giảng giải).
- Mưa rào (modifier thời tiết, Art Bible §1.3) **không phải sự cố**; ảnh hưởng tỷ lệ khách đi bộ/shipper áo mưa.
- **Ý tưởng loại (không dựng):** "Thanh tra đến" (V08; O-10), kiểm tra y tế, thiên tai/hỏa hoạn, "khách VIP may mắn", "shipper nhận đơn" (sự kiện nền, không phải sự cố), "bếp quá tải" tách riêng (đã gộp vào INC-01 qua `bottleneckStation`).

---

## 6. Ngân sách render cho trình duyệt

Ngân sách dưới đây do Designer đề xuất, **đã đối chiếu với Tech Lead `04` §20.12 và BA `06` §4 (DEC-146)**. Nguyên tắc: *số ngặt hơn là cổng cho tới khi có số đo thật; nới chỉ bằng DEC mới do Tech Lead đề xuất kèm số đo và BA duyệt*. Ba khái niệm tách bạch: **mục tiêu nội dung** (BA), **trần mô phỏng** (Tech Lead; không bao giờ cắt intent agent), **trần vẽ** (Tech Lead đặt cổng CI, Designer sở hữu ngân sách nội dung/asset). Mọi số là cổng, đo bằng `renderer.info` trong build kiểm thử.

### 6.1. Chuẩn thiết bị và FPS mục tiêu

| Hạng mục | Desktop browser | Mobile browser (sau MVP desktop; **đo và ghi số ở VS2-VS4, không chặn nghiệm thu; cổng cứng từ VS5**, O-8) |
| :--- | :--- | :--- |
| Thiết bị tham chiếu | iGPU kiểu Intel UHD 620 / Iris Xe, 8 GB RAM, Chrome/Edge/Firefox mới nhất, WebGL 2 | Điện thoại tầm trung 2 năm tuổi (Snapdragon 7-series / A13 trở lên), Chrome Android + Safari iOS, WebGL 2 |
| FPS mục tiêu | **60** ở 1080p; **sàn 45** | **30**; **sàn 24** |
| Độ phân giải render | `devicePixelRatio` ≤ **2** | `devicePixelRatio` ≤ **1.5** (hạ 1.25 ở preset Low) |
| Thời gian khung JS (cập nhật cảnh, nội suy, hoạt ảnh) | ≤ **4 ms** (trong đó timeline + ghi instance ≤ 2 ms, Tech Lead) | ≤ **8 ms** (timeline + ghi instance ≤ 5 ms) |
| Thời gian GPU/khung | ≤ 10 ms | ≤ 25 ms |

### 6.2. Trần theo lát cắt VS1..VS5 (cổng; Mức 1 — Camera Phố là cảnh nặng nhất)

Nguồn: `06_doi_chieu_pho_song_dong.md` §4.2-4.3. Các số dùng chung (không đổi theo VS): VRAM texture ≤ 96 MB desktop / ≤ 48 MB mobile; tải lần đầu ≤ 1 MB mục tiêu / ≤ 2 MB trần không tính Three.js CDN (≈ 2.3 MB tổng gồm Three, chặt hơn trần 3 MB của Tech Lead nên là cổng); snapshot ≤ 24 KB thô / ≤ 10 KB nén; băng thông agent-level ≤ 2 KB/s/client.

| Đại lượng (desktop trừ khi ghi) | VS1 | VS2 | VS3 | VS4 | VS5 |
| :--- | :-: | :-: | :-: | :-: | :-: |
| **Mục tiêu nội dung** — intent agent ở đỉnh thường (BA) | 10-15 | ≤ 30 | ≤ 60 | 30-60 (+ stress đọc được) | — |
| Số quán mô phỏng `n_street` | 1 | 1 | **3** (trần MVP 4) | 3-4 | nhiều phố (ngoài MVP) |
| Trần mô phỏng cứng / mềm (Tech Lead; chỉ để biết, Designer không sở hữu) | 128 / 96 | 128 / 96 | 256 / 192 | 256 / 192 | xét lại bằng DEC |
| **Trần VẼ Agent (cổng)** | **30** | **60** | **60** | **100 chỉ khi đo thật ở VS3 đạt cổng; không thì 60** | xét lại |
| Khách nền cosmetic (`ambientMilli`, client, không `agentId`) | ≤ 20 | ≤ 40 | ≤ 40 | ≤ 40 | — |
| **Camera Phố — draw call / tam giác** | **≤ 60 / ≤ 60k** | **≤ 120 / ≤ 120k** | ≤ 120 / ≤ 120k | ≤ 120 / ≤ 120k (nới lên 150 / 250k của Tech Lead chỉ bằng DEC + số đo) | — |
| **Camera Quán — draw call / tam giác** | (VS1 chỉ có camera Phố) | **≤ 90 / ≤ 70k** | ≤ 90 / ≤ 70k | ≤ 90 / ≤ 70k | — |
| **TPP/FPP ngoài phố — draw / tri** (§2A.8; avatar từ VS2.2) | (không có avatar) | **≤ 100 / ≤ 100k** (ngặt hơn Tổng quan 120/120k) | ≤ 100 / ≤ 100k | ≤ 100 / ≤ 100k | — |
| **TPP/FPP trong quán — draw / tri** | (không có) | **≤ 90 / ≤ 70k** (bằng Camera Quán) | ≤ 90 / ≤ 70k | ≤ 90 / ≤ 70k | — |
| LOD-N (NPC ≤ 6 m, ≤ 900 tri) tối đa đồng thời | — | **8** (mobile 4) | 8 | 8 | — |
| FPS (mục tiêu / sàn) | 60 / 45 | 60 / 45 | 60 / 45 | 60 / 45 | — |
| **Mobile browser** | chưa hỗ trợ | **đo & ghi, không chặn**: Agent 30, nền 16, Phố 60 draw / 50k tri, Quán 50 / 30k | như VS2 | như VS2; mục tiêu Agent 60 | **cổng cứng** |
| Delta để resume | — | 30 tick | 30 | 30 | — |

Các hạng mục còn lại (desktop High / Low mobile): xe máy chạy ambient ≤ 24 / ≤ 10 (VS1: ≤ 12); chương trình shader ≤ 8 / ≤ 5; texture đang nạp ≤ 8 / ≤ 5; đèn động 1 directional + 1 hemisphere / 1 hemisphere + 1 directional không bóng; bóng 1 shadow map 1024² chỉ vùng focus / blob shadow; không post-processing; MSAA 4× / tắt (hoặc 2×); particle ≤ 400 / ≤ 120.

**Khi vượt trần vẽ** (stress 100-160 agent, O-9): không cắt intent agent (Sim vẫn đủ); client hiển thị **gộp "k khách/hình"** với agent xa/không theo dõi, ưu tiên vẽ riêng agent có sự cố/được theo dõi/đang trả tiền (BR-051(f): bỏ về, thanh toán lỗi, hết hàng luôn được vẽ). Batch gộp chỉ cho khách `PassBy`.

### 6.3. Phân bổ draw call và tam giác (Mức 1, desktop High — ước tính cho trần **VS2-VS3**: 60 Agent + 40 nền; VS1 xem bảng sau)

| Nhóm | Draw call | Tam giác (≈) | Kỹ thuật |
| :--- | :---: | :---: | :--- |
| Mặt đất (đường, vỉa hè, vạch) | 3 | 400 | Mesh gộp 3 vật liệu |
| Mặt tiền bên A (12 lô) + bên B (6 khối) + tháp nền | 14 | 28.000 | 1 mesh/vật liệu loại; `InstancedMesh` cho module lặp (cửa sổ, mái hiên, biển) |
| Biển hiệu neon, huy hiệu quán | 4 | 1.500 | Sign atlas 512²; chữ tên quán = `CanvasTexture` (cập nhật khi đổi) |
| Props (cây, cột điện, thùng rác, ghế nhựa, ghế quán nước) | 8 | 9.000 | `InstancedMesh` theo loại |
| Xe máy đậu + chạy | 3 | 6.000 | `InstancedMesh` (thân, bánh) |
| NPC LOD0/LOD1/LOD2 (60 Agent + 40 Ambient) | **9 + 3** | **≈ 24.000** (60×330 LOD0 tối đa ≈ 20k; thực tế đa số LOD1/LOD2 ở xa) | `InstancedMesh`, LOD chọn theo khoảng cách bằng cách chia instance thành 3 mesh |
| Vòng đệm + icon cảm xúc/ghim sự cố | 2 | 600 | Billboard instanced |
| VFX (khói, hơi, mưa, bụi) | 4 | 1.000 | `Points`/`InstancedMesh` quad billboard, **1 pool dùng chung** (Art Bible §4.2.4) |
| Quán người chơi (ngoài, LOD0 nhẹ) + 2 quán NPC | 10 | 12.000 | Mesh gộp theo quán + InstancedMesh chung |
| Bóng, nền trời, sương | 3 | 200 | Mặt phẳng blob instanced + `scene.fog` |
| UI 3D khác (viền chọn, mũi tên dòng người) | 4 | 500 | Mesh gộp |
| **Tổng** | **≈ 70 + 15% dự phòng ≈ 80** | **≈ 83.000** | Cổng VS2-VS4: 120 draw / 120k tri, còn dư để thêm decor |



### 6.4. Mức 2 — Trong quán (ngân sách tách riêng, vì phố ẩn; **cổng từ VS2**: ≤ 90 draw / ≤ 70k tri desktop, mobile 50 / 30k chỉ đo)

| Hạng mục | Desktop | Mobile |
| :--- | :--- | :--- |
| Draw call | ≤ 90 | ≤ 50 |
| Tam giác | ≤ 70.000 | ≤ 30.000 |
| Agent trong quán | ≤ 15 (nhân viên + khách + shipper trước cửa) | ≤ 12 |
| Phố bên ngoài | Chỉ dải 3 m trước cửa + silhouette 2 quán kề | Giống |
| Nội thất + thiết bị | ≈ 35 draw, ≈ 20.000 tri | ≈ 25 draw, ≈ 10.000 tri |

Chuyển Mức 1 ↔ Mức 2: **không nạp scene mới**, chỉ bật/tắt visibility nhóm (`Object3D.visible`) để chuyển trong 0.5 s không nạp mạng.

### 6.5. Kỹ thuật bắt buộc

| Kỹ thuật | Quy tắc |
| :--- | :--- |
| **`InstancedMesh`** | Mọi vật lặp ≥ 4 lần: NPC (theo bộ phận), ghế, bàn, xe máy, cây, cột điện, cửa sổ, phiếu, icon. Cập nhật `instanceMatrix` mỗi khung chỉ cho instance đã đổi (`setMatrixAt` + `needsUpdate`); cố định `frustumCulled=false` cho instanced đã tự cull theo vùng |
| **Texture atlas** | Slice: **sign/mặt tiền atlas 512²**, **icon atlas 256²**, **prop atlas 512²**. Màu phẳng vertex-color trước, texture sau. Về sau: tối đa 1024² mobile, 2048² desktop |
| **Billboard cho xa** | LOD2 NPC (> 45 m), icon cảm xúc, ghim sự cố, khói xa: quad xoay theo camera trong vertex shader (không CPU) |
| **LOD** | 3 tầng theo khoảng cách camera (§3.2): 25 m/45 m; histeresis ±3 m để không nhấp nháy; áp cho NPC và prop lớn (xe, cây). Mặt tiền xa dùng mesh đơn giản |
| **Culling** | Frustum culling mặc định; ẩn bên B ngoài vùng nhìn; phố ngoài quán ẩn ở Mức 2 |
| **Vật liệu** | `MeshLambertMaterial` (hoặc `MeshBasicMaterial` + vertex color cho xa); tránh `MeshStandardMaterial` trừ hero ở desktop High; không transparent chồng nhiều lớp; kính = màu phẳng (Art Bible fallback §1.5 cấp 2) |
| **Bóng** | 1 shadow map thật chỉ desktop High; còn lại blob (Art Bible §1.5) |
| **Quản lý bộ nhớ** | Không tạo `new Geometry/Material` trong vòng lặp; pool VFX; `dispose` khi đổi thành phố |
| **Vòng lặp** | `requestAnimationFrame`, tạm dừng khi tab ẩn; giới hạn 30 FPS khi pin yếu/thiết bị tiết kiệm (hạ preset) |
| **Preset tự điều chỉnh** | Cửa sổ trượt 120 khung: nếu FPS < sàn 3 giây → hạ 1 bậc (High → Med → Low); tăng lại chỉ khi người chơi chọn. Bậc: High (đủ), Med (blob shadow, Ambient ½), Low (Agent ≤ 30, bên B giản lược, dpr 1.25) |
| **Khoảng cách chuẩn** | `camera.near=0.5`, `far=160 m`; `fog` tuyến tính 100-160 m trùng màu trời (giảm vẽ xa) |

### 6.6. Dung lượng tải xuống

| Hạng mục | Trần |
| :--- | :--- |
| **Three.js qua CDN** | ~170-200 KB gzip (core, module). Ghim phiên bản + `integrity`; fallback bản local nếu CDN lỗi. Số chính xác do Tech Lead đo |
| **Mã ứng dụng + dữ liệu cảnh (JSON mô tả lô/nội thất)** | ≤ **250 KB** gzip |
| **Texture slice (3 atlas)** | ≤ **150 KB** (PNG/WebP, nén) |
| **Âm thanh (1 sprite)** | ≤ **250 KB** |
| **Tổng tải lần đầu (không tính Three CDN)** | **≤ 1 MB** mục tiêu; **≤ 2 MB** trần cứng (cổng; cộng Three.js ≈ 2.3 MB tổng, chặt hơn trần 3 MB gzip của Tech Lead). Vào được cảnh phố < 3 giây ở 4G tốt |
| **Sau khi thêm model thật (§7.3 pha 2)** | Tổng ≤ **6 MB** desktop, ≤ **4 MB** mobile; GLB dùng Draco hoặc meshopt, texture KTX2/Basis; nạp **lười** (lazy) theo thành phố/ngành |
| Nguyên tắc | Không có asset > 500 KB lẻ trong lần tải đầu; hiển thị cảnh ngay bằng primitive rồi thay model sau (progressive) |

### 6.7. Fallback (theo điều lệ vai trò)

| Hiệu ứng gốc | Fallback cấp 1 | Fallback cấp 2 |
| :--- | :--- | :--- |
| Bóng động NPC | Blob shadow instanced | Tắt hẳn |
| Khói/hơi/mưa | Giảm 50% hạt, không bóng | Billboard tĩnh |
| Icon cảm xúc từng khách ở Mức 1 | Chỉ vòng đệm | Vòng đệm gộp theo quán (đổi sang huy hiệu quán) |
| Bên B và tháp nền | Mesh 1 hộp/khối | Ẩn, thay bằng ảnh nền tĩnh |
| Hoạt ảnh tay chân | Chỉ bob thân | Trượt trong tư thế đứng (không hoạt ảnh) |
| Âm thanh | Chỉ ping cho sự cố nặng | Tắt |

---

## 7. Danh sách asset tối thiểu và thứ tự làm

### 7.1. Làm bằng primitive Three.js NGAY (không file model, không DCC)

Tất cả thuộc về pha 1; toàn bộ do 1 người code scene làm được. Tên mã `PH-` = "Phố sống động".

| Mã | Asset | Dựng bằng | Số lượng/biến thể | Ngân sách tri |
| :--- | :--- | :--- | :--- | :--- |
| PH-G01 | Mặt đường, vỉa hè, vạch kẻ, làn đỗ | Plane + texture màu/line (canvas) | 1 bộ | 400 |
| PH-G02 | Bên A: 12 lô mặt tiền | Box nhóm + biển (canvas); module: hiên, cửa kính, cửa cuốn | 6 loại mặt tiền, lắp thành 12 lô | ≤ 1.800/lô |
| PH-G03 | Bên B: 6 khối mái cắt | Box | 3 loại | ≤ 600/khối |
| PH-G04 | Tháp văn phòng nền | Box kính (màu phẳng `#4C7A8C`) | 1 | 300 |
| PH-G05 | Biệt thự cổ | Box + mái hộp + cửa sổ vòm đơn giản | 1 (A1-A2) | 900 |
| PH-G06 | Biển hiệu (neon pha) | Plane/box + `CanvasTexture` + emissive | 6 hình | 20/biển |
| PH-G07 | Biển "Cho thuê" song ngữ | Plane + canvas | 1 | 4 |
| PH-P01 | Cây me/cổ thụ | Cylinder thân + Icosahedron tán `#4F7A3D` | 2 | 150 |
| PH-P02 | Cột điện + bó cáp | Cylinder + box + ribbon | 1 | 80 |
| PH-P03 | Xe máy đậu/chạy | Box + 2 Cylinder | 3 màu | 150 |
| PH-P04 | Ghế nhựa thấp, bàn nước vỉa hè | Box/Cylinder | 2 | 80 |
| PH-P05 | Thùng rác, biển báo, dù/bạt | Box/Cone | 3 | 60 |
| PH-N01 | Khách C1-C5 | `CapsuleGeometry` + Sphere + Box (§3.2) | 5 kiểu | ≤ 330/LOD0 |
| PH-N02 | Nhân viên R1, shipper R2, xe máy V1 (R3 thanh tra **hoãn**, O-10) | như trên + phụ kiện | 2 vai + xe | ≤ 400 |
| PH-N03 | Vòng đệm cảm xúc | `CircleGeometry` 16 | 1 | 16 |
| PH-AV01 | **Avatar chủ quán** (§2A.3): thân/đầu/tóc/tay 2 đoạn/tạp dề, 3 preset màu, proxy bóng, Tablet (box), tay FPP | Capsule/Sphere/Box | 1 + 3 preset | ≤ 520 |
| PH-AV02 | NPC LOD-N (≤ 900 tri) + atlas mặt 4 biểu cảm 256² | Capsule/Sphere/Box + Plane | 5 kiểu + R1 | ≤ 900 |
| PH-AV03 | Va chạm client (danh sách OBB/tròn từ `StreetModel`), trụ chắn mép, chậu cây | Box/Cylinder (InstancedMesh) | 1 bộ | 120 |
| PH-N04 | Icon cảm xúc (4 hình) + ghim sự cố (8 glyph) + cung kiên nhẫn | Quad + atlas 256² (vẽ SVG/canvas) | 12 ô | 2 |
| PH-I01 | Quầy order/thanh toán, POS, QR, ngăn tiền | Box | 1 bộ | 150 |
| PH-I02 | Ray phiếu + phiếu | Box + Plane instanced | 1 + 8 phiếu | 100 |
| PH-I03 | Khu bếp cà phê (máy pha, tủ lạnh, kệ) | Box/Cylinder | 1 | 300 |
| PH-I04 | Khu bếp lẩu (bếp, nồi, khay) | Box/Cylinder | 1 | 400 |
| PH-I05 | Bàn + ghế (2 chỗ và 4 chỗ, nồi lẩu) | Cylinder/Box | 2 | 120/bộ |
| PH-I06 | Vạch xếp hàng, cột chắn, kệ App, túi giao hàng, biển menu | Box/Plane | 5 | 100 |
| PH-V01 | Khói bếp (2 màu: `#6B6660`, `#E8E4DC`), hơi lẩu | Sprite/Points pool | 1 pool | — |
| PH-V02 | Mưa, bụi, vệt đèn | Points | 1 pool | — |
| PH-V03 | Flash QR/POS, tia sáng thanh toán | Quad additive | 1 | 2 |
| PH-V04 | Time-of-Day: 11 khóa ánh sáng theo `minuteOfDay` từ `GameClock` (§8A.3), nội suy; 4 buổi chỉ là nhãn HUD | Hemisphere + Directional + màu nền + uniform | 11 khóa | — |
| PH-A01 | Sprite âm thanh (bước chân, chuông, bíp, ồn) | 1 file OGG | ≤ 250 KB | — |

### 7.2. Thứ tự làm (pha 1, mỗi bước chạy được và kiểm thử được)

| Bước | Nội dung | Điều kiện xong (nghiệm thu thị giác) |
| :--- | :--- | :--- |
| P1 | Mặt đất + bố cục 12 lô + camera Mức 1 (pan/zoom, giới hạn 18-63 m) | Thấy 60 m phố, đọc được ranh lô; 60 FPS trên máy tham chiếu |
| P2 | Mặt tiền bên A, bên B mái cắt, biển hiệu, quán người chơi nổi bật | Nhận ra quán mình bằng viền `--blue` ở 63 m |
| P3 | 1 kiểu NPC + `Walk`, spawn S1/S2, đi dọc phố | 10 người đi, FPS giữ nguyên |
| P4 | Vòng đệm + 4 icon cảm xúc + 5 kiểu NPC còn lại | Đọc được trạng thái từ 45 px (vòng đệm) |
| P5 | Nội thất cà phê + camera Mức 2 + chuyển cảnh 0.5 s | Thấy hàng đợi, quầy, ray phiếu, bàn, điểm thanh toán |
| P6 | Hành trình khách đầy đủ: xếp hàng → gọi món → nhận → trả → đi (nối event stream giả) | 1 khách theo dõi được xuyên suốt; ≥ 10 khách đồng thời |
| P7 | INC-03 (thanh toán lỗi), INC-06 (shipper chờ): bổ sung sau INC-01 (đã có ở P6) | Thấy hiệu ứng từ cả 2 mức |
| P8 | INC-02, INC-04, INC-05, INC-07, INC-08 (INC-08 cần ≥ 2 quán, VS5) | Đủ 8 sự cố bật (INC-09 `enabled=false`; Thanh tra đã loại) |
| P9 | Quán lẩu NPC (A7) + biến thể nội thất lẩu | 2 format chạy |
| P10 | Preset tự điều chỉnh, mobile touch, tối ưu | Đạt §6.1-6.2 |
| **P11 (VS2.2)** | Avatar + TPP + FPP + nút chuyển 3 chế độ + va chạm client + thẻ pull (§2A) | Chuyển ≤ 0.5 s giữ `selection`; avatar không xuyên tường; FPP ≥ 45 FPS trong cổng §2A.8 |

Slice đầu tiên Tech Lead yêu cầu ("1 quán, ~10 khách, 1 sự cố" = **VS1**) hoàn thành sau **P1-P6 + INC-01 (§5.2)**; sự cố nghiệm thu là INC-01, INC-04 chỉ là fault injector. Không cần P8-P10. Thứ tự P phải khớp bước kỹ thuật VS1.x của Tech Lead (P1-P4 ≈ VS1.4 "xem được lần đầu").

### 7.3. Cần model thật / asset ngoài sau (pha 2+, thay dần primitive)

| Mã | Asset | Khi nào | Ghi chú quy cách (outsource, theo Art Bible §7.4 điều chỉnh web) |
| :--- | :--- | :--- | :--- |
| M-G01 | Mặt tiền Quận 1 kính-bê tông, 15 module + 5 biệt thự cổ | Sau P10 | **glTF/GLB** (không FBX: web native), LOD0 ≤ 3.000 tri/khối, LOD1 ≤ 1.200; atlas ≤ 1024² mobile / 2048² desktop; Draco/meshopt + KTX2; đặt tên `HCM_Facade_NhaOng01_LOD0` |
| M-G02 | Phố cổ Hà Nội (kịch bản thứ hai): 18 module, mái ngói, dây điện "búi tóc" | Pha 2 | Cùng quy cách; dây điện = mesh ribbon instanced ≤ 1.500 tri/bó |
| M-N01 | Rig nhân vật thật (≤ 25 bone), 12 clip tên chuẩn §3.4, 48 trang phục (Art Bible §7.2.C) | Pha 2+ (nếu traction) | LOD0 ≤ 2.000 tri; GPU-skinning bằng texture hoạt ảnh (vertex animation texture) để instanced; mobile dùng VAT hoặc giữ primitive |
| M-I01 | Nội thất F&B 25 món × 2 cấp CapEx | Pha 2 | LOD0 ≤ 800 tri/món (Art Bible §7.4 ≤ 1.500 là mức desktop) |
| M-V01 | Particle khói/hơi bằng atlas nhiều khung | Pha 2 | Flipbook 4×4, 512² |
| M-U01 | AR Market Lens heat-map lớp phủ | Sau slice | Shader + dữ liệu `Region`, ngoài phạm vi tài liệu này |
| M-N02 | NPC LOD-N + bàn tay FPP + máy pha/POS/bếp lẩu + xe máy gần + cây gần (§2A.6) | VS2+ (đánh giá sau VS2.2) | glTF, NPC ≤ 2.500 tri, vật nội thất ≤ 1.500 tri, texture ≤ 512², nạp lười |
| M-X01 | Mặt tiền Bắc Kinh, nội thất Retail/Dịch vụ/E-com/SaaS | Theo lộ trình M3, M7-M10 của Art Bible | Ngoài slice |

---

## 8. Wireframe ASCII

### 8.1. Màn Toàn phố (Mức 1)

```
┌────────────────────────────────────────────────────────────────────────────────────┐
│ 08:42  ☀ 31°C   [▶ 1x] [2x] [4x]  [‖]            Cash 124.5tr   Lãi ngày +3.2tr  [T]│  HUD (DOM, JetBrains Mono)
│ ┌─ dải sự cố (≤3) ──────────────────────────────────────────────────────────────┐   │
│ │ ▲! INC-01 Bỏ về x2   ⚑ INC-06 Shipper 3                                            │   │
│ └────────────────────────────────────────────────────────────────────────────────┘ │
│                                                                                      │
│   tháp kính (nền, 15 tầng)   ░░░░░░░░                                               │
│   ░░░░░░░░                   ░░░░░░░░                                               │
│ ┌────────┐┌────┐┌────┐┌────┐┌══════┐┌─────┐┌────┐ ┌──────────┐ ┌──┐ ┌─────┐          │
│ │biệt thự││tiện││ CÀ │CHO ││QUÁN  ││LẨU/ ││tạp │ │ sảnh VP  │ │hẻm│ │nước │          │  <- mặt tiền bên A
│ │ cổ     ││lợi ││PHÊ ││THUÊ││CỦA   ││ĂN   ││hóa │ │ kính     │ │   │ │vỉa  │          │
│ │        ││    ││NPC ││    ││BẠN ▣ ││VẶT  ││    │ │          │ │   │ │hè   │          │
│ │        ││    ││[⑥] ││    ││[⑨ ▲!]││[②]  ││    │ │          │ │   │ │     │          │  <- huy hiệu số khách chờ + ghim sự cố
│ └────────┘└────┘└────┘└────┘└══════┘└─────┘└────┘ └──────────┘ └──┘ └─────┘          │
│  ● ● ○● ●   ● ○      ●●●●●  ○   ○○○○○ ● ● ○    ● ○ ●  ●        ●                    │  <- vỉa hè A: người, vòng đệm xanh/vàng/đỏ
│  ○ xe máy đậu  ○   ○  ○   ○  ○  ○   ○  ○  ○   ○  ○  ○                              │
│ ═════════════════════════════════════════════════════════════════════════════════  │
│  🛵→      →→        ←←   🛵→         lòng đường (xe máy ambient)            ←🛵       │
│ ═════════════════════════════════════════════════════════════════════════════════  │
│  ● ●    ○   ○ ●  cây   ●  ○  ● ● ○   cây   ○ ●   ○     bên B (mái cắt, nền)         │
│                                                                                      │
│ [Quán: ▣ QUÁN CỦA BẠN | khách chờ 9 | phiếu bếp 7 | ▲ INC-01]     [ ◀ Vào quán ▶ ]    │  khung quán được chọn
│ Zoom: ━━━━●━━ 18m ………… 63m     [Theo dõi khách]  [Hướng ⟲]                          │
└────────────────────────────────────────────────────────────────────────────────────┘
Chú giải: ● vòng đệm xanh `--pos` / vàng `--warn` / đỏ `--neg`; ○ khách đi dạo/ambient;
          ⑥ ⑨ ② huy hiệu số khách chờ (màu nền theo trạng thái); ▲! ghim sự cố `--neg`; ⚑ ghim shipper `--blue`
```

### 8.2. Màn Trong quán (Mức 2, quán cà phê)

```
┌────────────────────────────────────────────────────────────────────────────────────┐
│ 08:42  [▶ 1x][2x][4x][‖]   ◀ Ra phố (Esc)                     Cash 124.5tr  [T]     │
│ ┌─ dải sự cố ─────────────────────────────────────────────────────────────────────┐ │
│ │ ✕ INC-03 Thanh toán lỗi (POS)                                                       │ │
│ └──────────────────────────────────────────────────────────────────────────────────┘ │
│                                                                                       │
│   ┌── KHU BẾP ────────────────────────────────────────────────┐                      │
│   │ [Tủ lạnh][Máy pha]  Barista (R1) ⟲ Staff_Work  Kho         │                      │
│   │ Ray phiếu: [▒▒1][▒▒2][▒▒3][▒▒4][▒▒5][▒▒6][▒▒7][ +4 ]      │  <- phiếu viền xanh/vàng/đỏ theo tuổi
│   └────────────────────────────────────────────────────────────┘                      │
│   ╔═══════════════ QUẦY ═══════════════════════════════════════╗                     │
│   ║  [Thu ngân R1]   [POS ✕ đỏ]  [QR ◼ nhấp]  [Tiền mặt ▭]  [Nhận món]║                │
│   ╚════════════════════════════════════════════════════════════╝                     │
│   ● ← đang trả tiền ($ `--blue`)                                                     │
│   ◔● ← đang chờ, cung kiên nhẫn giảm   ◔● ◔● ▲!●(bực) ✓●(vui, rời)                  │  <- hàng đợi xếp dọc, ≤ 12 icon
│   ◔●   ◔●        [Bàn1 ◯◯]  [Bàn2 ◯]  [Bàn3 ◯◯]                                      │
│   ◔●             [Bàn4 ◯]   [Bàn5 --]  [Bàn6 ◯◯]   (bàn Bàn5 trống)                   │
│   🛵 shipper ×2 chờ (kệ App: ◻◻◻ 3 túi) ⚑                                           │
│   ┌──────────── CỬA / vỉa hè trước quán (3 m) ────────────┐                          │
│   │  người tràn ra:  ● ● ●                                  │                          │
│   └────────────────────────────────────────────────────────┘                          │
│                                                                                       │
│  [Theo dõi khách]   Thời gian chờ TB: 4' 12" (hover)        [ Mở Tablet (T) ]         │
└────────────────────────────────────────────────────────────────────────────────────┘
Chú giải: ◔ cung kiên nhẫn; ▲! bực; ✓ hài lòng; $ trả tiền (`--blue`); ✕ lỗi (`--neg`);
          viền phiếu: `--pos` trong SLA, `--warn` 50-100%, `--neg` quá hạn.
```

---

## 8A. Ngày–đêm & 4 buổi (Phụ lục A Brief #09: DEC-115..119)

**Nguồn sự thật**: giờ do Sim Core phát `GameClock{day, minuteOfDay, period}` trong snapshot/delta (DEC-119). Client **không** suy giờ từ đồng hồ máy. Mọi hiệu ứng dưới đây là hàm của `minuteOfDay`; những thứ có hệ quả kinh tế (quán mở/đóng, món theo buổi, mật độ khách, ca nhân viên) là **dữ liệu Sim đưa xuống**, client chỉ vẽ (DEC-116: không được có cảnh "đúng giờ" mà số liệu không đổi, và ngược lại).

### 8A.1. Bốn buổi, thời lượng thực và nguyên tắc tách khóa ánh sáng khỏi nhãn buổi

Ranh giới buổi theo DEC-115 (tham số cấu hình, Economist chốt cuối). Thời lượng thực theo DEC-118: **1 giờ game = 6 phút thực** (1 tick = 1 phút game = 10 giây thực trên shard online).

| Buổi | Giờ game (mặc định) | Số giờ | Thời lượng thực (shard 1 giờ = 6 phút) |
| :--- | :--- | :---: | :--- |
| **Sáng** | 05:00-10:59 | 6 | **36 phút** |
| **Trưa** | 11:00-13:59 | 3 | **18 phút** |
| **Chiều** | 14:00-17:59 | 4 | **24 phút** |
| **Tối** | 18:00-04:59 (vắt qua nửa đêm; đồng hồ HUD liền mạch, `day` tăng tại 00:00, DEC-149) | 11 | **66 phút** = Tối sớm 18:00-21:59 (24 phút) + "đêm khuya" 22:00-04:59 (42 phút) (nhãn phụ theo Economist DEC-120) |
| Cả ngày | 24 giờ | 24 | **144 phút (2 giờ 24 phút)** |

Chế độ tập lái 2x/4x chia thời lượng thực tương ứng (4x: 1 giờ game = 90 giây); tạm dừng đóng băng đồng hồ và ánh sáng.

**Quy tắc kiến trúc quan trọng:** ánh sáng/màu trời là **các khóa (keyframe) theo `minuteOfDay`**, KHÔNG gắn trực tiếp vào nhãn buổi. Nhãn buổi chỉ là chữ trên HUD. Lý do: (1) khi Economist đổi ranh giới buổi, không phải đổi lại art; (2) "giờ vàng" 17:00-18:30 của Art Bible vắt qua ranh Chiều/Tối lúc 18:00 — nhãn đổi giữa đỉnh hoàng hôn nhưng ánh sáng không bị gián đoạn.

### 8A.2. Bảng ánh sáng theo buổi (tóm tắt)

Kế thừa bảng Time-of-Day Art Bible §1.2-§1.3 (hex trời, nhiệt độ màu). Độ dài bóng tính cho người cao 1.7 m = 1.7 / tan(độ cao mặt trời).

| | **Sáng 05:00-10:59** | **Trưa 11:00-13:59** | **Chiều 14:00-17:59** | **Tối 18:00-04:59** |
| :--- | :--- | :--- | :--- | :--- |
| Mặt trời (độ cao) | Mọc 0° lúc ~05:45 → ~65° lúc 10:59 | ~70-82° (gần đỉnh đầu) | ~60° → 0° (lặn ~17:50) | Dưới chân trời; trăng nhẹ (từ ~19:00) |
| Hướng ánh sáng trên phố (trục X = Đông-Tây) | Từ **Đông** (+X), xiên dọc phố | Từ **trên cao**, hơi chếch Nam | Từ **Tây** (−X), xiên ngược chiều sáng | Trăng yếu từ phía sau camera; nguồn chính = đèn đường + biển hiệu |
| Nhiệt độ màu | 4200K lúc rạng đông → 5500K (Art Bible: ~5500K hơi xanh lạnh) | ~6500K trung tính | 5800K → 3800K lúc giờ vàng (17:00-18:30) | Đèn vàng ~3200K (`#FFC97A`) xen LED lạnh `#4C9FD4` ở biển hiệu |
| Màu trời / chân trời | `#B9D6E6` → `#8FC7E8` / `#FFE2C0` → `#EAF3F8` | `#8FC7E8` → `#FFFFFF` (Art Bible §1.2) | `#8FC7E8` → `#F7A963` → `#FFD9A0` (giờ vàng, Art Bible) | `#1B2340` + ánh `#FFB357` cam lên mây thấp (không dùng đen `#000000`) |
| Độ dài bóng người 1.7 m | 9.6 m lúc 10° → 2.4 m lúc 35° → 0.8 m lúc 65° | 0.3-0.6 m (bóng ngắn, **gắt**) | 1.4 m lúc 50° → 4.7 m lúc 20° → kẹp 8 m khi mặt trời < 12° | Không bóng mặt trời; bóng mờ từ đèn đường (blob) |
| Cường độ (directional / hemisphere) | 0.45→1.0 / 0.55→0.7 | 1.15 / 0.7 | 0.95→0.8 / 0.6→0.5 | 0 (trăng 0.25 `#4C6A9C`) / 0.35 |
| Sương / nắng | **Sương mỏng** 05:00-07:30 (fog density cao + màu `#DCE6EA`); sau đó tan | **Nắng gắt**: tương phản cao, chói phản trên kính/mái tôn (độ sáng mặt tiền +10%, saturation +5%) | Ánh dịu, hạt bụi vàng nhẹ ở giờ vàng (≤ 60 hạt, dùng pool VFX chung) | Quang ô nhiễm ánh cam; fog màu `#2A3558`; có thể thêm "đêm khuya" mịt hơn |
| Đèn đường | Tắt dần 05:15 → 06:15 | Tắt | Bật dần **17:30 → 18:30** | Bật hết; một số đèn ngõ tắt sau 23:00 |
| Biển hiệu neon | Quán mở theo Sim; neon chỉ bật 35% (ban ngày) | Như sáng | Bật dần cùng đèn đường, 100% từ 18:00 | 100% với quán đang mở; quán đóng = tắt + cửa cuốn |

Khác biệt so với Art Bible §1.3 (ghi rõ): (1) Art Bible mốc "Sáng sớm 06:00-08:00"; ở đây buổi Sáng bắt đầu **05:00** theo DEC-115 nên thêm khóa **rạng đông 05:15-06:30** (4200K, ấm hơn 5500K của Art Bible) mà Art Bible chưa có. (2) Art Bible "Tối 19:00-23:00"; ở đây Tối kéo đến 04:59 nên thêm **đêm khuya 22:00-04:59** (nhãn phụ Economist; khóa ánh sáng K10 vẫn đặt ở 23:00 vì ánh sáng không phụ thuộc nhãn: trời `#141A33`, ít khách, nhiều neon đã tắt). (3) Art Bible "Trưa 11:00-14:00" ở đây đúng 11:00-13:59, "Chiều 15:00-17:00" mở rộng thành 14:00-17:59 (gộp cả chiều sớm và giờ vàng). (4) Mưa vẫn là **modifier thời tiết** độc lập (giảm bão hòa 40%, Art Bible §1.3), nhân với bất kỳ buổi nào.

### 8A.3. Bảng khóa (keyframe) nội suy theo `minuteOfDay`

Client nội suy tuyến tính giữa hai khóa kề nhau (màu: trong không gian sRGB-tuyến tính; hướng sáng: slerp). Chỉ có **11 khóa**, mỗi khóa là 1 bản ghi tham số (JSON ≤ 3 KB tổng).

| Khóa | Giờ | Độ cao mặt trời | Nhiệt độ / màu directional | Int. dir / hemi | Trời (đỉnh → chân trời) | Fog |
| :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| K0 | 04:30 | −12° | tắt | 0 / 0.30 | `#1B2340` → `#34406A` | `#2A3558` |
| K1 | 05:30 | 4° | 4200K `#FFD2A8` | 0.45 / 0.50 | `#6F86A8` → `#F3C9A0` | `#D9DCE0` (sương dày nhất) |
| K2 | 07:00 | 25° | 5500K `#FFEEDD` | 0.85 / 0.60 | `#8FC7E8` → `#EAF3F8` | `#DCE6EA` (tan dần) |
| K3 | 09:30 | 55° | 6000K `#FFF4E8` | 1.00 / 0.70 | `#8FC7E8` → `#FFFFFF` | `#EAF3F8` |
| K4 | 12:00 | 82° | 6500K `#FFF9F2` | 1.15 / 0.70 | `#8FC7E8` → `#FFFFFF` | `#F2F6F9` |
| K5 | 15:00 | 50° (Tây) | 5800K `#FFF2E2` | 0.95 / 0.60 | `#8FC7E8` → `#FFFFFF` | `#EAF3F8` |
| K6 | 17:00 | 20° | 4300K `#FFD9B0` | 0.85 / 0.55 | `#8FC7E8` → `#FFD9A0` | `#F5E0C0` |
| K7 | 17:45 | 3° | 3800K `#FFC58F` | 0.80 / 0.50 | `#F7A963` → `#FFD9A0` | `#F7C490` (đỉnh hoàng hôn) |
| K8 | 18:30 | −6° | tắt (còn ánh trời) | 0.10 / 0.40 | `#3E3A5E` → `#F7A963` (vệt cuối) | `#3E3A5E` |
| K9 | 19:30 | — | trăng `#4C6A9C` | 0.25 / 0.35 | `#1B2340` + ánh `#FFB357` | `#2A3558` |
| K10 | 23:00 | — | trăng yếu | 0.20 / 0.30 | `#141A33` + ánh `#FFB357` thấp | `#1A2240` |
(K10 → K0 nội suy suốt đêm khuya; K0 sang K1 là bình minh.)

### 8A.4. Chuyển buổi mượt

| Quy tắc | Giá trị |
| :--- | :--- |
| Biến điều khiển | `t = minuteOfDay` thực số: client nội suy phần lẻ trong tick (lerp giữa tick k và k+1, trễ 1 tick như §3.4) ⇒ ánh sáng đổi **liên tục theo từng khung hình**, không theo bậc tick |
| Hàm làm mượt | `smoothstep` giữa hai khóa kề; không dùng ease khác |
| Thời gian chuyển thực tế (shard) | Khóa cách nhau 0.5-2.5 giờ game ⇒ **3-15 phút thực** mỗi đoạn; đoạn nhanh nhất là K7→K8 (45 phút game = 4.5 phút thực) — vẫn trên ngưỡng nhận thấy "nhảy cục" |
| Đèn đường/neon | Ramp 60 phút game (= **6 phút thực**) kèm lệch ngẫu nhiên ±10 phút game theo từng đèn (thuộc tính instance) để bật tắt tự nhiên, không đồng loạt |
| Nhãn buổi trên HUD | Đổi tức thời khi `period` từ Sim đổi, kèm toast 3 s thực (xem §8A.8); **không** kéo theo thay đổi ánh sáng đột ngột |
| Nhảy đồng hồ (kết nối lại, snapshot, tua tập lái) | Cross-fade **1.5 s thực** từ tham số ánh sáng hiện tại sang tham số đích; không nhảy cứng |
| Tăng tốc / tạm dừng (tập lái) | Ánh sáng bám đồng hồ (DEC-118); tạm dừng thì đóng băng; 4x giữ nguyên nội suy (không bỏ qua khóa) |
| Âm thanh nền | 2 loop mono ≤ 60 KB mỗi cái (**ngày**: xe cộ, chim sáng, ve trưa; **đêm**: dế, nhạc quán xa); trộn bằng gain theo độ sáng trời, cross-fade 4 s thực. Sprite sự cố giảm còn ≤ 130 KB để tổng âm thanh vẫn ≤ 250 KB (§6.6) |

### 8A.5. Mật độ, loại khách, trang phục và hoạt động ngoài phố theo buổi

**Quy tắc**: số khách là **do Sim quyết định** (`h(hour)` × mật độ phố × sức hút quán, DEC-116). Client chỉ vẽ. Ambient (trang trí, §0.2 A6) tỷ lệ với trường **`ambientMilli`** (số nguyên 0..1000, `TickSummary`, Tech Lead; DEC-148) do Sim đưa kèm snapshot: `Ambient = round(Ambient_max × ambientMilli / 1000)`. Trang phục/phụ kiện đổi theo buổi bằng **bảng mix kiểu mẫu C1-C5/R + phụ kiện** đã có (§3.1), không thêm model mới (chỉ thêm 2 phụ kiện primitive: cốc takeaway = cylinder nhỏ, ô/nón đã có).

| | **Sáng** | **Trưa** | **Chiều** | **Tối** |
| :--- | :--- | :--- | :--- | :--- |
| Mật độ người đi bộ | Vừa → cao 07:00-09:00 (đi làm/đi học); thưa 05:00-06:30 | **Cao nhất** 11:30-13:30 ở vỉa hè gần sảnh VP (A9-A10) | Vừa; cao dần 16:30-18:00 (tan tầm) | Cao 18:00-21:00 (du khách, giải trí); thưa dần, rất thưa 22:00-04:59 |
| Mix kiểu khách | C1 công sở (nhiều), C2 sinh viên (06:30-07:30), C4 người lớn tuổi tập thể dục (05:00-07:00) | C1 công sở (áp đảo), C3 du khách, ít C5 | C2 sinh viên (tan học), C4 + C5 gia đình, C1 về nhà | C3 du khách, C2 thanh niên, C1 dùng bữa tối; khuya chỉ còn R2 shipper |
| Trang phục (vẫn thấp bão hòa, §0.3) | Áo khoác mỏng, đồ thể thao, cốc takeaway cầm tay | Áo sáng màu, kính/nón/ô che nắng (gió nắng); cặp C1 | Màu ấm hơn, balo C2, túi chợ C4 | Tông tối hơn một bậc, ít nón; không dùng nón rộng vành trừ du khách |
| Xe máy ambient chạy | Cao (cao điểm 07:00-09:00) | Vừa | **Cao** (17:00-19:00) | Giảm theo giờ, rất ít khi khuya |
| Shipper (R2) | Ít (đơn sáng nhỏ) | **Đỉnh** 11:00-13:30 | Vừa | **Đỉnh thứ hai** 18:00-21:00; khuya chỉ 0-1 |
| Xe đẩy / hàng rong ngoài phố (primitive: box + 2 bánh + dù) | Xe đẩy bánh mì/xôi/cà phê ở **A11 (hẻm)** từ 05:00-09:30; nhân viên dọn phố ~05:00 | Xe nước mía/trái cây ở vỉa hè A8; cơm bình dân vỉa hè | Xe trà sữa/ăn vặt từ 15:00; **ăn vặt vỉa hè A12 mở 14:00-22:00** (ghế nhựa; Economist 18.7.3) | Xe nướng/ăn vặt và A12 sáng đèn đến **22:00**; sau 22:00 dọn dần (xe đẩy biến mất, nội suy 20 giây thực) |
| Quán trên phố (giờ mở theo Economist 18.7.3; Sim là nguồn, `isOpen`) | Phở **06:00** và cà phê **06:00** mở; **lẩu đóng đến 11:00** (cửa cuốn `#9BA3A8`, đèn tắt, không Agent); ăn vặt mở 10:00 | Lẩu **mở 11:00**; phở/cơm văn phòng đỉnh; cà phê đều | Phở **đóng 14:00** (cửa cuốn kéo xuống); cà phê, ăn vặt đông (vỉa hè 14:00); lẩu mở | Lẩu **đỉnh** 18:00-22:00, **đóng 23:00**; cà phê đóng **22:00**; ăn vặt đóng 22:00; cơm đóng 21:00; sau 23:00 gần như không quán mở |
| Hiển thị biển menu | Món sáng (ly cà phê, bánh mì ký hiệu) | Món trưa (bát cơm/phở) | Món chiều | Món tối (nồi lẩu); hình icon, không chữ dài |

Ví dụ khớp DEC-116 (đúng cả hình lẫn số): quán lẩu mở **11:00** → lúc 10:45-11:00 có thể có khách đứng chờ trước cửa, cửa cuốn kéo lên ngay khi Sim phát `ShopOpened`; ăn vặt vỉa hè mở **14:00**; phở đóng **14:00** nên khách phở sau giờ đó biến mất khỏi quán. Ngược lại, mọi giờ lẩu **đóng** theo Sim (trước 11:00, sau 23:00), hình ảnh quán **phải đóng** (cửa cuốn, đèn tắt, không Agent), không để trống hay mở lơ lửng.

### 8A.6. Ánh sáng bên trong quán theo buổi (Mức 2)

Nguyên tắc (Art Bible §4.2.3): quán F&B **luôn giữ tông ấm mời khách** — nhiệt độ màu trong quán không bao giờ lạnh hơn 4000K ban ngày và 3200K ban đêm; ánh sáng lạnh `5500K` dành riêng cho SaaS/Runway.

Cơ chế: 1 hemisphere nội thất + 1 directional "ánh trời vào cửa" (độ sáng = `daylight × 0.6`, màu lấy từ directional ngoài phố) + tấm đèn trần (InstancedMesh emissive, 1 draw call, độ sáng đặt bằng uniform). Không thêm point light.

| Buổi | Ánh trời vào qua mặt tiền | Đèn trần trong quán | Quán cà phê | Quán lẩu |
| :--- | :--- | :--- | :--- | :--- |
| **Sáng** | Xiên từ Đông, tạo vệt sáng dài lên sàn, bụi hạt nhẹ ở đầu buổi | Bật 40% (3600K) | Mở từ 06:00; sáng, thoáng, vệt nắng ngang quầy | Đóng đến 11:00: tối, đèn tắt (nhân viên chuẩn bị sau 10:00 được) |
| **Trưa** | Sáng gắt từ trên cao, vùng sáng ngoài phố tương phản với trong quán | Bật 60% (4000K, tối đa ấm trong ngưỡng) | Tương phản cao, điều hòa: hơi nước từ ly lạnh | **Mở từ 11:00**; tông ấm đồng đều |
| **Chiều** | Xiên từ Tây, ấm dần đến cam 17:45 | 70% (3600K) | Nắng chiều cam chiếu quầy, bóng người dài trong quán | Mở (từ 11:00), đèn ấm tăng dần |
| **Tối** | Gần như không; ánh phố từ biển hiệu LED nhẹ | 100% (3200K), cộng đèn nhấn quầy | Đèn vàng ấm, kính cửa phản chiếu biển neon (màu phẳng) | **Đỉnh**: đèn ấm quanh bàn, hơi lẩu bốc rõ (VFX hơi tăng 30%), mặt tiền cam sáng |
| Đêm khuya (22:00-04:59) | Không | 100% hoặc tắt theo `ShopClosed` | Đóng 22:00 (đèn trần tắt theo `ShopClosed`) | Mở đến 23:00, sau đó đóng |

### 8A.7. Ngân sách render (không thêm draw call đáng kể)

Cách làm: **không bake**, mọi thứ là uniform/preset trên đối tượng đã có.

| Hạng mục | Cách làm | Thêm draw call | Thêm tam giác | CPU/khung |
| :--- | :--- | :---: | :---: | :--- |
| Màu trời, fog, hemisphere, directional (hướng/màu/cường độ) | Cập nhật `scene.background`, `scene.fog`, 2 light từ bảng 11 khóa | 0 | 0 | < 0.05 ms |
| Bóng mặt trời | Directional đi theo; shadow map chỉ bật ban ngày (độ cao > 8°); tắt về đêm (tiết kiệm); bóng dài kẹp 8 m, fade-out ở < 12° | 0 | 0 | giảm ở ban đêm |
| Blob shadow (Low/mobile) | Kéo giãn ellipse theo `uSunDir`, tỷ lệ 1/tan(độ cao) kẹp [1, 5] | 0 | 0 | 0 |
| Đèn đường (≤ 20 cột) | Emissive của **1 vật liệu dùng chung** (`emissiveIntensity` uniform) + thuộc tính `glow`/lệch pha per-instance; vầng sáng = quad additive trong **cùng InstancedMesh icon/VFX có sẵn** | 0-1 | ≤ 40 | 0 |
| Biển hiệu neon bật/tắt | Thuộc tính instance `glow` = `isOpen(Sim) × nightFactor`; vật liệu emissive chung đã tính ở §6.3 | 0 | 0 | 0 |
| Cửa cuốn đóng/mở | Scale Y của box cửa theo `isOpen`; tween 0.8 s | 0 | 0 | 0 |
| Đèn trần trong quán | 1 InstancedMesh emissive (đã nằm trong nhóm nội thất) | 0 | ≤ 30 | 0 |
| Sao + trăng (chỉ desktop High) | 1 `Points` ≤ 80 điểm + 1 quad trăng | **+2** | 100 | ~0 |
| Sương sáng, bụi vàng chiều | Dùng pool VFX chung (§6.3: 4 draw call), tăng/giảm số hạt kích hoạt; ≤ 60 hạt | 0 | 0 | ≤ 0.1 ms |
| Xe đẩy/hàng rong theo buổi | Thêm vào `InstancedMesh` props đã có (1 loại xe đẩy ≤ 70 tri, ≤ 4 chiếc cùng lúc) | +1 (1 loại mới) | ≤ 280 | 0 |

**Tổng cộng thêm:** ≤ **+4 draw call** (đã nằm trong 15% dự phòng của §6.3, vẫn ≪ trần 120) và ≤ **+450 tam giác**; Mobile Low bỏ sao/trăng ⇒ +2 draw call. Dung lượng tải: bảng khóa JSON ≤ 3 KB; không texture mới (sao/trăng vẽ bằng màu phẳng). Không có texture lightmap, không HDR, không cubemap thay đổi theo giờ.

### 8A.8. Đồng hồ và tên buổi trên UI (DEC-118)

HUD luôn hiện **giờ game + tên buổi + giờ mở cửa kế tiếp**, không bao giờ chỉ có icon.

```
┌──────────────────────────────────────────────────────────────┐
│ ☀  08:42 · SÁNG        ▓▓▓▓▓▓▓░░░░ ░░░ ░░░░░ ░░░░░░░░░░░░░    │  <- giờ (JetBrains Mono) + tên buổi + thanh 24 giờ
│    Quán mở lại lúc: 11:00  (khi đóng)        [▶ 1x] [2x] [4x] │  <- giờ mở cửa kế tiếp; khi đang mở: "Đóng cửa: 22:30"
└──────────────────────────────────────────────────────────────┘
 Thanh 24 giờ chia 4 đoạn theo giờ game: SÁNG | TRƯA | CHIỀU | TỐI (đoạn Tối dài nhất, tách 2 nửa ở nửa đêm);
 con trỏ ▼ tại minuteOfDay hiện tại; đoạn hiện hành sáng rõ, các đoạn khác mờ 50%.
```

| Thành phần | Quy tắc |
| :--- | :--- |
| Giờ | `HH:mm` mono, cập nhật mỗi tick (1 phút game) kèm số lẻ mượt cho kim; không hiện giây |
| Tên buổi | `SÁNG / TRƯA / CHIỀU / TỐI` (EN: `MORNING / NOON / AFTERNOON / NIGHT`), lấy từ `period` do Sim gửi; i18n 2 locale |
| Icon buổi | 4 icon **hình khác nhau** (mặt trời mọc, mặt trời cao, mặt trời thấp có tia ngang, trăng) dùng nét trắng `#E7EDF3`; **không dùng 4 token màu trạng thái** (`--pos/--warn/--neg/--blue` dành cho nghĩa tốt/xấu), nên tên buổi dùng chữ trắng trung tính |
| Giờ mở cửa kế tiếp | Hiện giờ mở/đóng gần nhất của **quán đang chọn** (từ Sim); khi quán đóng hiện "Mở lại HH:mm"; khi tạm dừng hiện thêm biểu tượng ‖ |
| Đổi buổi | Toast 3 s thực ở góc: "Chiều 14:00" + icon, tắt nhanh được; thêm `aria-live="polite"` |
| Tốc độ | 1x/2x/4x + ‖ cạnh đồng hồ; đổi tốc độ không đổi cách tính ánh sáng |
| Vị trí | Góc trên-trái HUD (Art Bible §6.3), dùng panel `#141A22` alpha 0.75; ở mobile thu gọn còn "08:42 ☀" khi bấm mới mở thanh 24 giờ |

### 8A.9. Nghiệm thu thị giác theo buổi

- [ ] Cùng một cảnh, chụp 4 lần (08:00, 12:00, 16:00, 20:00): người xem đoán đúng buổi **không cần đọc HUD** (đúng ≥ 4/5 người thử).
- [ ] Bóng người dài ≈ bảng §8A.2 (±20%); không bóng mặt trời ban đêm.
- [ ] Giờ vàng 17:45: ánh cam trên mặt đứng hướng Tây, đèn đường bật dần, **không có điểm nhảy** khi nhãn đổi từ CHIỀU sang TỐI lúc 18:00.
- [ ] Quán lẩu đóng buổi sáng **cả trong hình (cửa cuốn, đèn tắt, không khách) lẫn trong số liệu Sim**; mở lại đúng giờ Sim phát `ShopOpened`.
- [ ] 4x tốc độ vẫn nội suy mượt; kết nối lại cross-fade 1.5 s, không nhảy.
- [ ] Thêm ≤ 4 draw call và ≤ 0.2 ms CPU so với cảnh không có ngày–đêm.

---

## 9. Việc cần chốt / mở (cập nhật v1.0.1 theo `06` §6.4 D-8)

| # | Vấn đề | Trạng thái | Nguồn chốt |
| :-- | :--- | :--- | :--- |
| 1 | Danh mục sự cố chính thức | **Đóng**: dùng INC-01..09 canonical, V08 loại (§5) | `06` §2 (DEC-144) |
| 2 | `PaymentTiming` theo `FnbFormat` | **Đóng bằng thiết kế**, chờ chủ dự án xác nhận O-6: `AtPickup` = Cà phê, Ăn vặt, Phở, `Freeform`; `AfterDwell` = Lẩu, Cơm. Economist chốt giá trị trong `FnbFormatProfile`, Tech Lead thêm trường (VS1.3), Designer vẽ theo cờ (cà phê trả trước tại quầy, lẩu trả sau bữa; §4.2) | `06` §5 O-6; `04` §20.2 trạng thái `Paying` |
| 3 | Sim phát tọa độ hay sự kiện logic | **Đã chốt**: server phát ý định + lịch (sự kiện logic, `QueueJoined(position)`, `SeatAssigned(table)`); client đi theo waypoint graph | Tech Lead `04` §20.10 |
| 4 | Khách "đi qua" là Agent hay ambient | **Đã chốt (DEC-142)**: khách `PassBy` là **intent agent**; ambient là cosmetic client (`ambientMilli`, không `agentId`, không click được: tooltip "không có ý định mua") | DEC-142; `06` §4.3 |
| 5 | Ngân sách §6 | **Đóng**: theo lát cắt VS1..VS5, số ngặt hơn là cổng (§6.2) | `06` §4 (DEC-146) |
| 6 | Đồng bộ token màu `styles.css` | **Mặc định có hiệu lực (O-7)**: chỉ đổi giá trị 4 biến màu ở VS1.4; trả lời trước VS1.4 | `06` §5 O-7 |
| 7 | Công cụ tạo icon/atlas | Mở (Designer): cung cấp SVG nguồn 12 icon + atlas ở P4 (4 cảm xúc + ghim sự cố INC-01..08 + cung kiên nhẫn); không cần DCC | Designer |
| 8 | Mobile: giữ primitive hay VAT cho nhân vật thật | Mở: quyết khi có số liệu traction (DEC-098); mobile đo-không-chặn đến VS4 (O-8) | Chủ dự án + Tech Lead |
| 9 | `GameClock{day, minuteOfDay, period}`, `ambientMilli`, `isOpen`/giờ mở-đóng theo quán trong snapshot/delta | **Đã trả lời**: Tech Lead `GameClock` (DEC-141) + `ambientMilli` + `isOpen` | `04` §20.4A; `06` §4.4 |
| 10 | Ranh giới 4 buổi và giờ mở mặc định theo `FnbFormat` | **Đã trả lời**: Economist 18.7 (DEC-120): Lẩu 11:00-23:00, Phở 06:00-14:00, Cà phê 06:00-22:00, Ăn vặt 10:00-22:00 (vỉa hè 14:00-22:00), Cơm 10:00-21:00 | `01` §18.7.3 |
| 11 | Mã DEC của Designer | Chưa dùng DEC nào; nếu cần dùng DEC-127..129 qua BA | `06` §1.1 |
| 12 | **O-12 (Phụ lục B):** diễn giải TPP và lộ trình avatar (VS2.2 mặc định) | Mở, chờ chủ dự án; số ngân sách §2A.8 là cổng từ VS2.2 | Chủ dự án (DEC-155) |
| 13 | Model riêng cho NPC/nội thất gần camera (§2A.6) | Mở: đánh giá sau khi đo FPS với primitive LOD-N | Designer + Tech Lead (DEC-154) |

---

## 10. Tóm tắt

1. **Bố cục:** TP.HCM Quận 1, đoạn phố mô phỏng **200 m** với **cửa sổ trình diễn 60 m** (mép vào/ra có vùng che), 12 lô × 5 m bên A (quán người chơi giữa phố tại A6, đối thủ A4 và A7, mặt bằng cho thuê A5, 5 lô trang trí/spawn), bên B nền 6 khối mái cắt; lòng đường 10 m, vỉa 2.5 m.
2. **Camera:** Toàn phố (FOV 30°, pitch 40°, 18-63 m) ↔ Trong quán (FOV 30°, pitch 45°, 8-11 m), chuyển 0.5 s, vào/ra có chủ đích; cảm xúc hiện bằng vòng đệm ở Mức 1, icon từng khách ở Mức 2.
3. **NPC:** 5 kiểu khách + 3 vai + xe máy, ≤ 400 tri, hoạt ảnh thủ tục, 4 token màu (`--pos/--warn/--neg/--blue`), 4 biểu tượng (cung kiên nhẫn, tích, tam giác "!", xu/QR).
4. **Nội thất:** Cà phê (chính) + Lẩu (phụ) trên khung 5 × 12 m; quầy, bếp có ray phiếu `PrepTicket`, bàn, điểm thanh toán QR/tiền mặt.
5. **Sự cố:** danh mục canonical INC-01..09 (INC-01 hàng dài/bỏ về là sự cố nghiệm thu VS1; 02 hết nguyên liệu; 03 thanh toán lỗi; 04 đông đột xuất; 05 nhân viên nghỉ; 06 shipper chờ; 07 chuỗi uy tín; 08 quán bên cạnh khuyến mãi; 09 tắt), thẻ "pull", mỗi sự cố có ghim + hiệu ứng + âm + 3 cấp + dấu vết dự báo; Thanh tra đã loại.
6. **Ngân sách (cổng theo lát cắt, DEC-146):** Camera Phố VS1 ≤ 60 draw / ≤ 60k tri, 30 Agent; VS2-VS4 ≤ 120 / ≤ 120k, 60 Agent (100 chỉ khi đo thật); Camera Quán ≤ 90 / ≤ 70k từ VS2; mobile chỉ đo (Agent 30, 60 draw / 50k tri) đến VS4, cổng cứng VS5; 60 FPS desktop; tải đầu ≤ 1 MB (trần 2 MB) không tính Three CDN.
7. **Asset:** toàn bộ pha 1 bằng primitive (§7.1), thứ tự P1-P10; model thật (glTF, Draco/KTX2) chỉ ở pha 2.
8. **Avatar + 3 chế độ máy ảnh (§2A, VS2.2):** Tổng quan + TPP + FPP trên cùng cảnh, chuyển ≤ 0.5 s giữ lựa chọn; FPP mắt 1.6 m, hFOV 90° (60-100°), near 0.1/far 120, không rung đầu; TPP 2.8 m, vai +0.45 m, tránh xuyên tường; avatar r 0.28 m, lối đi ≥ 1.0 m; LOD-N ≤ 900 tri, tối đa 8; cổng FPP/TPP ngoài phố ≤ 100 draw / 100k tri, trong quán ≤ 90 / 70k.
9. **Ngày–đêm (§8A):** 11 khóa ánh sáng theo `minuteOfDay` từ Sim (không phụ thuộc nhãn buổi), 1 giờ game = 6 phút thực, ngày 144 phút thực; thêm ≤ +4 draw call, không bake.
