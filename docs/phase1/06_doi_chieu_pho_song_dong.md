# 06 — ĐỐI CHIẾU "PHỐ SỐNG ĐỘNG": QUYẾT ĐỊNH TRỌNG TÀI CỦA BA

| Trường | Giá trị |
| :--- | :--- |
| **Tài liệu** | Vòng đối chiếu Brief #09 "Phố sống động" + Phụ lục A (đồng hồ ngày–đêm) |
| **Phiên bản** | **v1.4** (2026-11-26: quyết định sau QA VS1.6 `src/TEST_REPORT_VS1_6.md` — DEC-181 hạn chót phản hồi = min(`start+30`, `t_close`), mã `WindowClosed` (BUG-027); DEC-182 đếm ngược theo tick áp dụng (BUG-028); DEC-183 `LeverChanged`; DEC-184 gộp sự kiện owner + `DayReconciliationService` vào VS1.8, T5 ở VS1.7; DEC-185 điểm đo T3; DEC-178/179 Economist đã xác nhận; **E-19, E-20 đóng**; §1.5 sửa tiêu chí grep; §6.9 việc mới; BUG-025 mục chờ Economist) · v1.3 (2026-11-26: chốt INFO-1..3 của `src/TEST_REPORT_VS1_5B.md` — DEC-178 (hòa ở tick đóng cửa ⇒ Player/Auto), DEC-179 (cửa sổ `W_10` đóng `[T−600; T]`) **chờ Economist xác nhận**, DEC-180 (sàn `τ_min`, sửa chữ T19(a)); **§2.6 mới:** câu hỏi tên thẻ INC-01 khi hàng trống (INFO-5) cho Giảng viên/Designer; §6.8 việc; §8.1c) · v1.2 (2026-11-25: **bảng DEC thật sự không trùng** — Economist `01` §18.11 đổi DEC-123..127 → DEC-168..172, DEC-123 giữ cho Giảng viên (§1.4–§1.5); O-13 điểm 1 đóng (DEC-164, DEC-176); O-14..O-20 (§5); DEC-173..177 (§8.3); việc cho vai trò (§6.7)) · v1.1 (2026-11-25: I-1 và INC-01 theo `01` v0.10.4 §18.10; O-13; DEC-161..163; xác nhận DEC-157..160 là của Tech Lead) · v1.0 (2026-11-20) — xem Changelog cuối tài liệu |
| **Ngày** | 2026-11-20 (v1.0); 2026-11-25 (v1.1, v1.2) |
| **Chủ sở hữu** | Senior BA / Product Owner (trọng tài theo Điều lệ Mục 5, nguyên tắc 5: xung đột leo thang → BA phân xử) |
| **Tài liệu đã đối chiếu** | `01_economic_model_spec.md` v0.10.1 (§18, §18.7) · `02_learning_design_spec.md` v0.8 (§30) · `03_functional_spec_backlog.md` v1.10.1 (Mục 4.27, 11, 13) · `04_technical_architecture_spec.md` v0.11 (§20) · `docs/phase2/02_pho_song_dong_visual_spec.md` v1.0 · `00i_brief_pho_song_dong.md` (kể cả Phụ lục A) |
| **Trạng thái** | **Quyết định cuối** cho Mục 1–4, 6, 7 (BA đã sửa `03` lên **v1.10.2**). **Mục 5** là danh sách việc chủ dự án quyết — mỗi mục có mặc định của BA, **có hiệu lực cho tới khi chủ dự án nói khác**. |
| **Quy ước** | "Chủ sở hữu" một con số/mã = người có quyền sửa nó; người khác chỉ đề nghị. Số dòng nêu ở Mục 6 là theo phiên bản tài liệu ghi ở trên; sau khi sửa dòng sẽ dịch — dùng chuỗi tìm kiếm đi kèm. |

---

## 0. Tóm tắt quyết định

1. **DEC không trùng nữa:** giữ 103–109 (Brief), 110–114 (Economist §18), 115–119 (Phụ lục A), 120–122 (Economist §18.7); **Tech Lead đổi 120–132 → 130–142** (+10, 1-1); 123–129 để trống dự phòng cho Giảng viên/Designer *(v1.2: 123 đã được Giảng viên dùng; xem §1.4)*; BA/trọng tài dùng **143–150** (Mục 1).
2. **Một danh mục sự cố duy nhất INC-01..09**, đánh số theo **thứ tự mở khóa** của Giảng viên (U1→U5): giữ nguyên số của Economist cho 01–06 (chỉ BA đổi), 07 = Chuỗi phản hồi uy tín, 08 = Quán bên cạnh khuyến mãi, 09 = Hỏng thiết bị (`enabled=false`, Won't MVP). Designer V08 "Thanh tra" bị loại (Mục 2).
3. **Ba hệ tên không còn va nhau:** lát cắt sản phẩm **VS1..VS5** (BA), bước kỹ thuật **VS1.1..VS4.1** (Tech Lead; thay S1..S11 vì "B1..B5" đã bị §20.12 dùng), bậc mở khóa **U0..U5** (Giảng viên; thay S0..S5) (Mục 3).
4. **Trần số khách / ngân sách vẽ:** tách 3 khái niệm — *mục tiêu nội dung* (BA), *trần mô phỏng* (Tech Lead: 128/96 ở VS1–VS2, 256/192 từ VS3), *trần vẽ* (30 → 60 → 100 chỉ khi đo thật). Quy tắc: **"số ngặt hơn là cổng cho tới khi có số đo thật; nới chỉ bằng DEC mới kèm số đo"**. BR-051/052 đã sửa (Mục 4).
5. **Sự cố nghiệm thu của VS1 là INC-01** (phái sinh từ hàng đợi), không phải INC-04; fixture VS1 dùng định dạng **Beverage** (Mục 2.7).
6. **11 điểm chủ dự án quyết** (Mục 5), không điểm nào chặn VS1.1–VS1.3; O-7 cần trả lời trước VS1.4, O-1 trước VS1.7.
7. Phát hiện thêm 6 chỗ lệch ngoài danh sách đề bài (hình học phố 200 m vs 60 m; số quán; thẻ sự cố "pull"; buổi Tối qua nửa đêm; giờ mở lẩu của Designer; tên trường mật độ ambient) — đã chốt ở Mục 4.4 và Mục 6.
8. **Tiêu chí sẵn sàng code VS1** gồm 14 điều kiện đo được (Mục 7).
9. **(v1.2) DEC lại không trùng:** Economist tự cấp DEC-123..127 (§18.11) đụng DEC-123 của Giảng viên và dải dự phòng 123–129 ⇒ **giữ 123 cho Giảng viên, Economist đổi 123..127 → 168..172**; 164–167 là Phụ lục C; BA cấp 173–177; số mới từ 178 (§1.4–§1.5). **O-13 điểm 1 đã đóng** (kịch bản ngẫu nhiên theo từng người chơi, DEC-164/176); thêm **O-14..O-20**, trong đó chỉ **O-16 và O-20** cần chủ dự án (§5).
10. **(v1.3) INC-01 — ba chỗ chữ chưa rõ** từ QA VS1.5B được chốt: sàn `τ_min` (DEC-180), cửa sổ `W_10` đóng hai đầu (DEC-179), hòa ở tick đóng cửa ⇒ Player/Auto (DEC-178) — cả ba khớp engine, không đổi hash; *(v1.4)* Economist đã xác nhận 178/179 (`01` v0.10.6 C-80/C-81). **Tên thẻ INC-01 khi hàng trống** là câu hỏi cho Giảng viên/Designer (§2.6; mặc định BA "Khách bỏ về").
11. **(v1.4) Sau QA VS1.6:** hạn chót phản hồi sự cố = `min(start+30, t_close)` theo tick áp dụng, quá hạn ⇒ `WindowClosed` (DEC-181); thẻ đếm ngược `N(v) = t_deadline − 1 − v`, **không** nới cửa sổ (DEC-182); đổi giá phát `LeverChanged` (DEC-183); sự kiện owner 101/111/140 + `DayReconciliationService` sang VS1.8, T5 ở VS1.7 (DEC-184); T3 đo kênh ở `OrderPlaced`, phương thức ở `PaymentStarted` (DEC-185). BUG-025 (kiểm ngân sách khi giá khóa) **chờ Economist**, chặn mở đòn bẩy giá.

---

## 1. Bảng DEC thống nhất

### 1.1. Dải số sau thống nhất

| Dải | Chủ sở hữu | Nội dung | Trạng thái |
| :-- | :--- | :--- | :--- |
| DEC-103..109 | Brief #09 §3 (BA ghi vào `03` §13) | Hành trình khách; server-authoritative; đối chiếu ngày↔sự kiện; sự cố có giá trị dạy học; Street; nhịp thời gian; phạm vi MVP | Đã có, không đổi |
| DEC-110..114 | Economist `01` §18 | 110 bảo toàn ý định/khách nền · 111 vào quán MNL · 112 ghi sổ tại `PaymentCompleted` · 113 danh mục sự cố · 114 thang oracle | Giữ nguyên |
| DEC-115..119 | Brief #09 Phụ lục A (BA ghi vào `03` §13) | Đồng hồ ngày–đêm, hệ quả theo buổi, trình diễn theo buổi, nhịp thời gian, `GameClock` là nguồn duy nhất | Đã có, không đổi |
| DEC-120..122 | Economist `01` §18.7 | 120 ranh giới 4 buổi · 121 hệ số nhu cầu buổi × `FnbFormat` · 122 đối chiếu ở độ phân giải giờ | Giữ nguyên |
| DEC-123 | Giảng viên `02` §30.11 | **Góc nhìn là lựa chọn của người chơi** (5 lần xuất hiện trong `02`; BA ghi vào `03` §13 ở v1.10.6) | **Đã dùng — giữ** *(v1.2; trước đó ghi "Trống")* |
| DEC-124..126 | Giảng viên `02` | **Dự phòng** (chưa dùng) | Trống |
| DEC-127..129 | Designer `phase2/02` | **Dự phòng** (chưa dùng) | Trống |
| DEC-130..142 | Tech Lead `04` §20 | Xem 1.2 (đổi từ 120–132) | **Cần đổi mã** |
| DEC-143..150 | BA — trọng tài vòng đối chiếu này | Xem Mục 8 | Mới |
| DEC-151..156 | BA / Brief #09 Phụ lục B | Avatar, camera, điều khiển, lộ trình (`03` §13) | Đã có |
| DEC-157..160 | Tech Lead `04` (đề xuất số, BA **xác nhận ở v1.1**) | 157 avatar/camera ở client · 158 một scene graph/`ViewState` · 159 picking giải tích · 160 ngân sách chế độ avatar | Đã có (trước đó `03` ghi nhầm "trống tiếp theo = DEC-157") |
| DEC-161..163 | BA (v1.1) | 161 luật kết thúc INC-01 · 162 tập lái tự tạm dừng khi có sự cố · 163 phân vai fixture F1/F2/F3 | Mới |
| DEC-164..167 | Brief #09 Phụ lục C (chủ dự án; BA ghi vào `03` §13 ở v1.10.6) | 164 tình huống ngẫu nhiên, F1/F2/F3 là điểm mẫu · 165 chế độ S/D + hạt giống dẫn xuất · 166 công bằng/khả năng dạy · 167 không phá bất biến | Đã có |
| DEC-168..172 | Economist `01` §18.11 (v0.10.5) | **Đổi từ DEC-123..127** (trùng DEC-123 của Giảng viên và nằm trong dải dự phòng): 168 vector Ω một lần/(công ty, ngày) · 169 bảo đảm phủ bằng thiết kế mẫu · 170 ngày cao điểm là đám đông có sẵn + ν · 171 dẫn xuất hạt giống · 172 đối chiếu DEC-105 chế độ S | **Cần đổi mã trong `01`** (§1.5) |
| DEC-173..177 | BA (v1.2) | 173 ngưỡng phủ bài học · 174 tua nhanh tập lái · 175 mặc định O-14..O-19 · 176 cách dùng F1/F2/F3 (thay DEC-163) · 177 lớp tải L/M/H theo Economist | Mới (§8.3) |
| DEC-178..180 | BA (v1.3) | 178 hòa kết thúc tự nhiên/đóng cửa INC-01 ⇒ Player/Auto · 179 biên cửa sổ `W_10` đóng hai đầu · 180 sàn `τ_min` (sửa chữ T19(a)). 178/179 Economist đã xác nhận (`01` v0.10.6, v1.4) | Mới (§8.1c) |
| DEC-181..185 | BA (v1.4) | 181 hạn chót phản hồi = min(`start+30`, `t_close`), mã `WindowClosed` · 182 đếm ngược theo tick áp dụng, không nới cửa sổ · 183 `LeverChanged` cho đổi giá · 184 phân bước sự kiện owner/`DayReconciliationService` (VS1.8), T5 (VS1.7) · 185 điểm đo T3 | Mới (§8.1d) |
| DEC-186+ | Cấp qua BA | Ai cần số mới xin BA, ghi vào `03` §13. **Dải 124–129 chỉ dành cho Giảng viên (124–126) và Designer (127–129); vai trò khác không tự lấy.** Số tự cấp mà không qua BA sẽ bị đổi mã như lần này | — |

### 1.2. Ánh xạ 1-1 của Tech Lead (thứ tự giữ nguyên)

| Mã cũ (v0.11) | **Mã mới** | Quyết định | Mục `04` |
| :-- | :-- | :--- | :-- |
| DEC-120 | **DEC-130** | Context thứ 6 "Street & Pedestrians" | 20.1 |
| DEC-121 | **DEC-131** | Mô phỏng rời rạc trong tick, RNG bộ đếm, không phụ thuộc người quan sát | 20.3 |
| DEC-122 | **DEC-132** | Composite `StreetEngine` slot 8–12 + `StreetPosAdapter` | 20.3, 20.4 |
| DEC-123 | **DEC-133** | Thực thi thang oracle 3 tầng (D/S) + `DayReconciliationService` | 20.5 |
| DEC-124 | **DEC-134** | Schema sự kiện, ID, `seq`, hai kênh public/owner | 20.8 |
| DEC-125 | **DEC-135** | WebSocket ở Gateway + Redis; polling `afterSeq` trước | 20.9 |
| DEC-126 | **DEC-136** | 3 tầng trình diễn + cap + cổng CI | 20.12 |
| DEC-127 | **DEC-137** | Đồng hồ trình diễn trễ 1 tick; pause/speed | 20.10 |
| DEC-128 | **DEC-138** | Street model JSON + NPC cùng engine | 20.11 |
| DEC-129 | **DEC-139** | Khung `Incident` | 20.7 |
| DEC-130 | **DEC-140** | Lộ trình bước kỹ thuật (nay VS1.1..VS4.1) | 20.13 |
| DEC-131 | **DEC-141** | `GameClock` là nguồn giờ/buổi duy nhất (hiện thực hóa DEC-115..119) | 20.4A |
| DEC-132 | **DEC-142** | Intent agent vs khách nền cosmetic phía client | 20.4, 20.10 |

### 1.3. Chỗ nào phải đổi mã

| File | Chủ sở hữu | Việc | Chi tiết |
| :--- | :--- | :--- | :--- |
| `docs/phase1/04_technical_architecture_spec.md` | Tech Lead | Đổi mã DEC toàn bộ §20 + 5 chỗ ngoài §20 | **59 lần xuất hiện**, dòng (v0.11): 9, 22–28, 30–33 (changelog); **593** (ghi chú Store Tick, "DEC-121"); **2107** (ghi chú event Khách, "DEC-124"); **3529** (ghi chú 6 context, "DEC-120"); 3611, 3613, 3615–3631 (bảng 20.0 + tiêu đề), 3633, 3647, 3765, 3784, 3788, 3797, 3807, 3864, 3866, 3877, 3879, 3934, 3985, 4004, 4090, 4186, 4241, 4272, 4274, 4346, 4358, 4362, 4430, 4442, 4456, 4465, 4471, 4515. Cách an toàn (một lượt, tránh đổi chồng 120→130→140): `perl -pi -e 's/(?<!Eco-)DEC-(1(?:2\d\|3[0-2]))\b/"DEC-".($1+10)/ge'` — **không** chạm `DEC-110..119` (không nằm trong dải) và `Eco-DEC-110..114`. Sau đó sửa tay hai câu giải thích ở dòng **25** và **3611** ("số của Tech Lead bắt đầu từ DEC-120") thành "bắt đầu từ DEC-130; DEC-120..122 là của Economist §18.7". Đổi tiêu đề `### 20.0. Bản đồ quyết định DEC-120..132` → `DEC-130..142`, và dòng cuối §20.14 "Danh mục DEC mới của Tech Lead (DEC-120…132...)" → `DEC-130…142`. Dòng 3877/3879 "DEC-115..119 → DEC-131" thành "→ DEC-141". |
| `docs/phase1/03_functional_spec_backlog.md` | BA | Sửa câu "số tiếp theo trống cho BA là DEC-120" (dòng 2027) và ghi nhận DEC-120..122, DEC-130..142, thêm DEC-143..150 | **Đã làm** ở v1.10.2 (Decision Log §13) |
| `docs/phase1/01_economic_model_spec.md` | Economist | **Không đổi mã.** Chỉ thêm 1 dòng đầu §18: "Số DEC theo `06_doi_chieu_pho_song_dong.md` §1" | Việc E-12 (Mục 6.1) |
| `docs/phase1/02_learning_design_spec.md`, `docs/phase2/02_pho_song_dong_visual_spec.md` | Giảng viên, Designer | Không có DEC riêng ⇒ không cần đổi. Nếu cần DEC mới: dùng 123–126 (Giảng viên), 127–129 (Designer), ghi vào `03` §13 qua BA | — |
| Repo ngoài `docs/` | — | Đã grep: không có file nào khác dùng `DEC-120..132` | — |

### 1.4. Bảng DEC thật sự đang dùng và va chạm mới (v1.2 — quét `01`, `02`, `03`, `04`, `06`, `phase2/02`, `07`, `00i`, 2026-11-25)

**Va chạm phát hiện (1 điểm, 5 mã):** Economist (`01` v0.10.5 §18.11) tự cấp **DEC-123..127** cho 5 quyết định của mình, trong khi (i) **DEC-123** đã được Giảng viên dùng ở `02` §30.11 ("góc nhìn là lựa chọn của người chơi", **5 dòng: 19 (changelog), 4219, 4270, 4307, 4389** — `02` ghi rõ "dải dự phòng Giảng viên; BA ghi vào `03` §13"), và (ii) cả dải 123–129 BA đã dành cho Giảng viên (123–126) và Designer (127–129) ở §1.1 v1.0 (Designer `phase2/02` dòng 1142 vẫn trỏ DEC-127..129). Hai nghĩa cho cùng một số ⇒ truy vết sai (cùng loại lỗi đã xử lý ở v1.0 với DEC-120..122). Đồng thời BA xác nhận **không còn trùng nào khác**: Tech Lead dùng 130–142 và 157–160 (và chỉ *trích* 164–166); Giảng viên chỉ dùng 123 (ngoài ra trích 120–122, 151–156 của người khác); Designer không dùng DEC nào; Brief #09 dùng 103–109, 115–119, 151–156, 164–167.

**Quy tắc chốt (DEC-143 + bổ sung):** *giữ số của người đã dùng và đã công bố trước; đổi số của người viết sau*; đổi 1-1 để thứ tự giữ nguyên; số mới lấy từ số trống tiếp theo (không chen vào dải dự phòng). Ở đây Giảng viên (`02`) công bố DEC-123 trước và ghi dải 123–126 là dự phòng của họ ⇒ **giữ DEC-123 cho Giảng viên, Economist đổi 5 mã sang 168..172**. Lý do không giữ "124..127 của Economist, chỉ đổi 123": (a) 127 nằm trong dải Designer, (b) làm vỡ nguyên tắc "dải dự phòng chỉ cho chủ của dải", (c) đổi trọn bộ 5 mã giữ cho §18.11 là một khối liền, dễ grep.

**Bảng DEC cuối cùng (không trùng; DEC-010..102 xem `03` §13, không đổi):**

| Dải | Chủ | Nội dung | Tài liệu chứa | Trạng thái |
| :-- | :-- | :-- | :-- | :-- |
| 103–109 | Brief #09 §3 | Hành trình khách … phạm vi MVP | `00i`, `03` §13 | giữ |
| 110–114 | Economist | Sinh khách, MNL, hành vi, danh mục sự cố, thang oracle | `01` §18 | giữ |
| 115–119 | Brief #09 Phụ lục A | Đồng hồ ngày–đêm, 4 buổi | `00i`, `03` | giữ |
| 120–122 | Economist | Ranh giới buổi, hệ số buổi × `FnbFormat`, đối chiếu giờ | `01` §18.7 | giữ |
| **123** | **Giảng viên** | **Góc nhìn là lựa chọn của người chơi** | `02` §30.11 + changelog (5 dòng), `03` §13 (v1.10.6) | **giữ (đã dùng)** |
| 124–126 | Giảng viên | dự phòng | — | trống |
| 127–129 | Designer | dự phòng | — | trống |
| 130–142 | Tech Lead | §20 (đổi từ 120–132) | `04` §20 | giữ |
| 143–150 | BA | vòng đối chiếu v1.0 | `03` §13, `06` §8 | giữ |
| 151–156 | Brief #09 Phụ lục B | Avatar/camera | `00i`, `03`, `02`, `04`, `phase2/02` | giữ |
| 157–160 | Tech Lead | Avatar/camera phía client | `04` §20.0, §20.10A | giữ (BA ghi vào `03` ở v1.10.6) |
| 161–163 | BA | Luật INC-01 · tập lái pause · fixture (**163 bị thay bởi 176**) | `03`, `06` | giữ (163 → thay) |
| 164–167 | Brief #09 Phụ lục C | Tình huống ngẫu nhiên | `00i`, `01`, `04` §20.4B, `03` | giữ |
| **168–172** | **Economist** | **Đổi từ 123–127** | `01` §18.11 | **cần đổi mã trong `01`** |
| 173–177 | BA | v1.2 (§8.3) | `03`, `06` | mới |
| 178–180 | BA | v1.3 (§8.1c) — INC-01: hòa đóng cửa, biên cửa sổ, sàn `τ_min` | `03`, `06`, `07` | mới (178/179 Economist đã xác nhận, v1.4) |
| 181–185 | BA | v1.4 (§8.1d) — hạn chót phản hồi, đếm ngược, `LeverChanged`, phân bước VS1.7/VS1.8, điểm đo T3 | `03`, `06`, `07` | mới |
| 186+ | cấp qua BA | — | — | trống |

### 1.5. Việc đổi mã — "file – chỗ – đổi gì" (dòng theo `01` v0.10.5, `02` v0.8.x; dùng chuỗi tìm kiếm khi dòng dịch)

| File | Chủ | Chỗ (chuỗi tìm) | Đổi gì |
| :-- | :-- | :-- | :-- |
| `docs/phase1/01_economic_model_spec.md` | **Economist** | Dòng 9, ô "Trạng thái", chuỗi `DEC-123..127 của Economist` | → `DEC-168..172 của Economist` |
| `01` | Economist | Dòng 2723–2727, bảng đầu §18.11 (cột "DEC") | `DEC-123`→**`DEC-168`**, `DEC-124`→**`DEC-169`**, `DEC-125`→**`DEC-170`**, `DEC-126`→**`DEC-171`**, `DEC-127`→**`DEC-172`** (nội dung không đổi) |
| `01` | Economist | Dòng 2826, tiêu đề `#### 18.11.5 … — DEC-126` | → `— DEC-171` |
| `01` | Economist | Dòng 1956, ghi chú đầu §18 "Số DEC theo `06` §1" | thêm "…; **DEC-168..172 là của Economist ở §18.11**; DEC-123 là của Giảng viên" |
| `01` | Economist | Dòng 2717 (đầu §18.11) hoặc changelog v0.10.6 (bump patch) | ghi 1 dòng: "v0.10.6: đổi DEC-123..127 → DEC-168..172 theo `06` §1.4; không đổi số/công thức"; kiểm chứng *(v1.4 sửa — tiêu chí cũ "`grep -nP "DEC-12[3-7]"` = 0 dòng" sai vì chính ghi chú đổi mã phải nhắc số cũ)*: (a) `grep -cP "^\x7C DEC-12[3-7] \|^#{2,5} .*DEC-12[3-7]" 01_*.md` = **0** (không còn dùng 123..127 làm mã quyết định trong bảng/tiêu đề); (b) `grep -nP "DEC-12[3-7]" 01_*.md \| grep -vcP "123\.\.127"` = **0** (mọi dòng còn lại là ghi chú đổi mã "DEC-123..127 → 168..172"). BA đo trên `01` v0.10.6 (2026-11-26): (a) = 0, (b) = 0 (3 dòng ghi chú: ô trạng thái, changelog C-84, ghi chú đầu §18) — **đạt** |
| `01` | Economist | Dòng 2887, hàng BA của 18.11.8, chuỗi `ghi BR-066..` | → "BR-064..066 (đã đánh số, `03` v1.10.6)" |
| `docs/phase1/02_learning_design_spec.md` | Giảng viên | `DEC-123` (dòng 19, 4219, 4270, 4307, 4389) | **Không đổi.** (Tùy chọn: ở dòng 4219 thêm "đã ghi vào `03` §13 v1.10.6") |
| `docs/phase1/04_technical_architecture_spec.md` | Tech Lead | Mọi `DEC-130..142`, `157..160`, `164..166` | **Không đổi mã.** Việc khác (không phải đổi mã): `LoadBand` High 90% → 80% theo DEC-177 (§20.4B + `LessonCoverage.cs`) — xem §6.7 |
| `docs/phase2/02_pho_song_dong_visual_spec.md` | Designer | dòng 1142 (`DEC-127..129`) | **Không đổi** (dải 127–129 vẫn là của Designer) |
| `docs/phase1/03_functional_spec_backlog.md`, `06` | BA | — | **Đã làm** ở v1.10.6 / v1.2 |
| `docs/00_context_pack.md` | Điều phối viên | mục 2 (phiên bản `03`, `06`), mục 3 (DEC) | cập nhật phiên bản `03` v1.10.6, `06` v1.2; thêm "DEC-168..172 = Economist §18.11; DEC-123 = Giảng viên" |
| `src/` (mã nguồn) | Tech Lead | grep `DEC-12[3-7]` trong `src/` | **0 kết quả** (đã kiểm) — không có gì để đổi trong mã |

---

## 2. Danh mục sự cố chính thức duy nhất (INC-01..INC-09)

### 2.1. Nguyên tắc chốt

1. **Phán quyết sư phạm của Giảng viên thắng** (DEC-106, `02` §30.4.2–30.4.3): bếp quá tải/thiếu người/hết nguyên liệu là *nguyên nhân*, không tách thành sự cố riêng; "khách phàn nàn" chung chung → chuỗi uy tín có độ trễ; "shipper đến nhận đơn" là sự kiện nền; hoạt cảnh ngẫu nhiên và "khách VIP may mắn" không là sự cố; thiên tai/hỏa hoạn/**thanh tra** (Designer V08) chưa vào MVP vì không đạt câu 4 của bài kiểm tra DEC-106 (không có đòn bẩy người chơi chạm được).
2. **Điều kiện kích hoạt và hệ quả tiền/tài khoản theo Economist** (`01` §18.4, §18.3.7, DEC-113): xác suất theo tick game, seed băm theo tick (X3/X4), L1–L5.
3. **Đánh số theo thứ tự mở khóa** (U1→U5): vì đây cũng là thứ tự phát triển (VS1→VS5) — 5 sự cố Must (INC-01..05) liền nhau, kết quả: Economist giữ nguyên số 01–06 của mình; BA đổi 03/05/06/07; Giảng viên và Designer đổi toàn bộ sang mã mới.
4. Mã INC chỉ là **nhãn hiển thị/tra cứu**; khóa ổn định trong cấu hình là `defCode` (Tech Lead `04` §20.7).
5. **Tài khoản Ledger:** mọi hệ quả tiền chỉ dùng `AccountCode` đã có trong Chart of Accounts `04` §6.1 (đã kiểm: 1111, 1121, 1311, 1561, 1562, 3311, 3341, 5111–5113, 5211, 6321–6323, 6412–6414, 6423, 6429 **đều có trong spec**). **Việc code (không phải việc tài liệu):** enum `AccountCode` trong `src/CapitalPulse.Sim/Domain/Ledger/AccountCode.cs` hiện **thiếu 6423, 3341, 6429** (Tech Lead đã nêu) **và 3311** (BA kiểm code: cần nếu mua gấp/sửa chữa ghi nợ NCC) — thêm ở bước **VS1.7** (cũ S7) cùng `PostFnbLoss`/`PostOperatingExpense`. **VS1 bắt buộc cần 6423+3341** (đòn bẩy "gọi nhân viên thời vụ" = L4); 6429 và 3311 có thể thêm cùng lượt nhưng không chặn VS1 (INC-09, INC-02 mua chịu thuộc VS2+).

### 2.2. Bảng canonical (rút gọn; công thức/tham số đầy đủ ở `01` §18.4 — không chép lại để tránh hai nguồn)

| Mã | Tên | `defCode` | Điều kiện kích hoạt (Economist) + dấu vết dự báo (Giảng viên) | Hệ quả Ledger / KPI (chỉ tài khoản §6.1) | KN / LO | Bậc | MoSCoW | VS |
| :-- | :--- | :-- | :--- | :--- | :-- | :-: | :-: | :-: |
| **INC-01** | Hàng dài & khách bỏ về (gồm nguyên nhân "bếp quá tải" qua `bottleneckStation ∈ {Quầy gọi, Bếp, Thanh toán, Giao nhận}`) | `QUEUE_WALKOUT` | **Phái sinh từ trạng thái**, không hazard riêng: `W_thực > T_i` (3.3). Gắn cờ khi ≥ 3 lần bỏ trong 10 phút game hoặc bỏ sau `PrepStarted`. Dấu vết: hàng tăng ≥ 2 phút, khách nhìn đồng hồ | Bỏ trước `PrepStarted`: **không bút toán**, `CMLoss` (KPI) = `CM_ch` kỳ vọng. Bỏ sau `PrepStarted`: **L1** = 6323 Nợ / 1561 Có (+ 6322 / 1562 nếu đã đóng gói). Voucher xin lỗi: **L2** = 5211 / 1111 | KN-48 / LO-85 | U1 | Must | **VS1** |
| **INC-02** | Hết nguyên liệu giữa ca | `NO_STOCK` | Phái sinh: tồn `I_k` < BOM khi `PrepStarted`; xác suất cao nhất ở cao điểm. Dấu vết: chip "sắp hết" ở khu bếp (chỉ khi nhìn bếp) | Khách thay thế (σ_sub = 0,5) hoặc bỏ đi (`CMLoss`, không sổ). Mua gấp **L5** = 1561 (giá gốc) + 6321 (phụ trội π = 25%) / 1111 (hoặc 3311) | KN-50 / LO-87 | U2 | Must | VS2 |
| **INC-03** | Thanh toán lỗi (QR/POS) | `PAYMENT_FAIL` | `p_fail`: QR 1,5%, thẻ 1,0%, tiền mặt 0; mất mạng 5×10⁻⁵/tick, PERT(10;20;45) phút ⇒ QR 35%, thẻ 30%; **chỉ khi `η_cashless` > 0**. Dấu vết: biểu tượng mạng chập chờn | Sau lỗi: 55% đổi tiền mặt, 37% thử lại ⇒ `PostFnbSale` bình thường (đổi tiền mặt tiết kiệm phí 6413); 8% bỏ đi ⇒ nếu đã nhận món: **L1** (6323 / 1561), không doanh thu. Thu ngân bận thêm 1,5·`t_c` mỗi lần thử | KN-49 / LO-86 | U2 | Must | VS3 |
| **INC-04** | Đông đột xuất (cơ hội có điều kiện) | `SURGE` | Hazard ngoại sinh 2,5×10⁻⁴/tick; cường độ `m ~ PERT(1,5;2,2;4)` trong `D ~ PERT(10;20;45)` phút. Dấu vết: dòng người qua cửa dày lên **trước** khi quán đông; trời tối sầm/mưa | **Không bút toán riêng** (đi qua doanh số/COGS/L1/L2). Đủ công suất → doanh thu ↑; không đủ → chuyển thành INC-01. Gọi thời vụ: **L4** = 6423 / 3341 (1,5 × `w_PT`) | KN-51 / LO-88 | U3 | Must | VS3 |
| **INC-05** | Nhân viên nghỉ đột xuất (gồm "bỏ việc giữa ca") | `STAFF_NOSHOW` | Mỗi ca, mỗi nhân viên: `p = 0,02 + 0,03·min(1, φ/2000)` (PT × 1,5); `c_b`/`c_c` giảm 1 trong 4–8 giờ; nặng hơn khi chỉ 1 người ở vị trí. Dấu vết: ghế trống, người còn lại chạy qua chạy lại | Thay thế/tăng ca: **L4** = 6423 / 3341 (1,5 × `w_PT`); không trả lương người nghỉ; `PrepTicket` dở tái gán, không mất (BR-056) | KN-51 / LO-88 | U3 | Must | VS3 |
| **INC-06** | Shipper chờ / đơn giao trễ-hủy | `DELIVERY_STALL` | (a) hủy sau chế biến `Pr = r_cancel,del / e_ship`; (b) trễ `0,06 / e_ship`, `U(8;20)` phút; (c) quá tải: vé không `DequeueNext` sau `T_cancel` = 25 phút. Dấu vết: shipper đứng chờ trước cửa trong khi bàn trong quán cũng chờ | (a) **L1**; (b) khấu trừ/hoàn theo điều khoản nền tảng; (c) mất `CM_delivery` thường, **không** mất nguyên liệu (17.6.4, v0.9.3). Giao xong: `PostFnbSale` kênh Delivery (1311, 6412, 6414 / 5113) | KN-47 / LO-90 | U4 | Should | VS4 |
| **INC-07** | Chuỗi phản hồi uy tín (khách phàn nàn → điểm → lưu lượng giảm trễ) | `REPUTATION_CHAIN` | Mỗi khách đã phục vụ: `p_comp` (18.4); `Rep ← Rep + α(r − Rep)`; trễ vài ngày (bán rã ≈ 2,5 ngày). Dấu vết: khách rời với biểu tượng bực, sao tụt dần, vài ngày sau dòng khách vào cửa thưa | Chính sách người chơi: bỏ qua / đền bù 30%·`p` (**L2** = 5211 / 1111) / làm lại món (dạng L1: 6323 / 1561 + thời gian bếp). `Rep` ↓ ⇒ `Enter` ↓ nhiều ngày sau ⇒ `CMLoss` (KPI, gắn `incidentId`) | KN-52 / LO-89 | U4 | Should | VS4 |
| **INC-08** | Quán bên cạnh khuyến mãi — luồng khách rẽ | `NEIGHBOR_PROMO` | `Storefront` lân cận (NPC/người chơi) giảm giá hoặc mở món mới trong bán kính ⇒ số hạng giá của MNL (18.2a) ⇒ `PassBy{CompetitorPreferred}`. Dấu vết: biển khuyến mãi; khách dừng nhìn **rồi vào quán kia** | **`CMLoss` KPI/đếm sự kiện, KHÔNG có bút toán tiền** (đây chính là "aha" của Giảng viên: khoản mất không có trong sổ sách). Chi phí khuyến mãi của chính người chơi: 5211 | KN-53 / LO-92 | U5 | Could | VS5 (cần ≥ 2 quán, US-105) |
| **INC-09** | Hỏng thiết bị | `EQUIPMENT_FAIL` | Hazard theo thiết bị (tăng khi `ρ_stn` > 0,85; giảm 50% nếu bảo trì định kỳ); dừng `R ~ PERT(30;90;360)` phút ⇒ `c_kitchen` −1 | **L3** = 6429 / 1111 (hoặc 3311) | Đề xuất KN-51 (trùng INC-05) — **chờ Giảng viên** | — | **Won't (MVP)** | `enabled=false`; không tính vào "5–8 loại" |

**Đếm theo DEC-109:** MVP chạy **5 Must (INC-01..05)** ở VS3; **7** sau VS4 (thêm INC-06, 07); INC-08 ở VS5. Mọi sự cố bám BR-049 (hệ quả Ledger/KPI + LO duyệt) và BR-053 (thời hạn phản ứng + mặc định). `approvedLoIds` cho cấu hình của Tech Lead = cột LO ở trên; **Giảng viên phải ghi "Đã duyệt" tường minh** (Mục 6.2) vì loader ép `enabled=false` nếu thiếu.

### 2.3. Ánh xạ từ 4 bộ mã cũ sang mã mới

| Mã canonical | Giảng viên (`02` §30.4.1) | Designer (`phase2/02` §5) | BA cũ (`03` v1.10/1.10.1) | Economist cũ (`01` §18.4) |
| :-- | :-- | :-- | :-- | :-- |
| INC-01 | INC-L01 | V01 | INC-01 | INC-01 |
| INC-02 | INC-L03 | V02 | INC-02 | INC-02 |
| INC-03 | INC-L02 | V04 | **INC-05** | **INC-03** |
| INC-04 | INC-L04 | V03 | INC-04 | INC-04 |
| INC-05 | INC-L05 | V05 | **INC-06** | **INC-05** |
| INC-06 | INC-L07 | V06 | **INC-07** | **INC-06** |
| INC-07 | INC-L06 | V07 (hợp nhất) | **INC-03** | **INC-07** (hợp nhất, đổi tên) |
| INC-08 | INC-L08 | — (chưa có) | INC-08 | — (chưa có) |
| INC-09 | — (chưa duyệt) | — | — | **INC-08** (Hỏng thiết bị) |
| *(loại)* | "Khách phàn nàn chung chung", "shipper nhận đơn", hoạt cảnh trang trí, VIP may mắn | **V08 Thanh tra đến** | "bếp quá tải" tách riêng (gộp vào INC-01) | — |

Ghi chú: mô tả BA của Tech Lead ở `04` dòng 4088 ("BA 03 = bếp quá tải…") là phiên bản cũ; `03` v1.10 đã gộp bếp quá tải vào INC-01 từ đầu. Từ nay dòng đó bị thay bằng con trỏ tới bảng này.

### 2.4. Việc còn mở của chính danh mục (không chặn VS1)

| # | Việc | Chủ sở hữu | Cần cho |
| :-- | :--- | :--- | :-- |
| I-1 | `responseWindowTicks` + `DefaultResponse` cho mỗi INC (BR-053). **Đã chốt cho INC-01 (v1.1, `01` §18.10.3, DEC-161):** 30 tick game; mặc định "không làm gì"; **kết thúc khi 10 phút liên tiếp không còn lượt bỏ về và ≥ `start+30`** (hoặc ≥ `k+10` sau `ADD_STAFF` ở tick k); `Expired` **chỉ** khi đóng cửa. *(Đề xuất cũ "kết thúc khi hàng < `L_tol` liên tục 10 phút" **bị thay thế** — BUG-016: 95–98% sự cố kết thúc sau đúng 10 tick.)* **(v1.3)** Ba chỗ chữ chưa rõ được chốt: sàn là `τ_min` (`k+10` có thể sớm hơn `start+30`, DEC-180); cửa sổ `W_10` đóng `0 ≤ T−s ≤ 600` s (DEC-179); hòa ở tick đóng cửa ⇒ Player/Auto (DEC-178) — *(v1.4)* Economist đã xác nhận 178/179 và sửa chữ T19(a) (`01` v0.10.6 C-80..C-82). **(v1.4)** Hạn chót phản hồi = `min(start+30, t_close)` theo tick áp dụng, quá hạn ⇒ `WindowClosed` (DEC-181); đếm ngược thẻ `N(v) = t_deadline − 1 − v` (DEC-182) | Economist (đã xác nhận ở §18.10) | **VS1** |
| I-2 | Tham số INC-08 (biên độ giảm giá/món mới của NPC, phạm vi bán kính) — chưa có trong `01` | Economist | VS5 |
| I-3 | Độ trễ uy tín **bất đối xứng** (giảm nhanh hơn phục hồi) mà Giảng viên yêu cầu (KN-52(c)); `01` 18.2d hiện đối xứng (EMA một hệ số `α_rev`). Hoặc thêm `α↓ ≠ α↑`, hoặc xác nhận đối xứng và Giảng viên sửa lời | Economist ↔ Giảng viên | VS4 |
| I-4 | Duyệt/loại INC-09 (có dạy thêm gì ngoài INC-05 — chi phí bảo trì dự phòng vs tổn thất kỳ vọng?) | Giảng viên | Sau MVP |
| I-5 | Trần "sự cố lớn" của Economist (K = 2: INC-04, 05, 09, mất mạng) và "đang dạy ≤ 1, đang hoạt động ≤ 2" của Giảng viên là hai trần khác nhau; Economist xác nhận trần của Giảng viên không làm méo phân phối xác suất (`02` §30.9) | Economist | VS2 |

### 2.5. Phạm vi sự cố của VS1 (DEC-147)

> **[v1.1] Luật INC-01 và fixture (BUG-016, `01` v0.10.4 §18.10; DEC-161):** kết thúc khi 10 phút liên tiếp không lượt bỏ + sàn `start+30` (hoặc `k+10` sau `ADD_STAFF`); `Expired` chỉ khi đóng cửa; tần suất F1 ≈ **40%** ngày thứ Tư / ≈ **74%** thứ Sáu (Erlang-4, M ≥ 400 ngày; **không** còn "≈ 50% / > 95%"). Vai trò fixture F1/F2/F3: **§5 O-13** và `07` §2.2.

- **Sự cố nghiệm thu VS1 = INC-01** (phái sinh, bậc U1, KN-48/LO-85): xuất hiện ở **giờ cao điểm** của hồ sơ giờ `Beverage` (Chiều 14:00–17:59 là đỉnh ngày, `01` 18.7.1; Sáng 07–09h là đỉnh phụ) khi quầy chỉ có 1 nhân viên. *Lưu ý:* kịch bản VS1 cũ của BA nói "đỉnh giờ trưa" — **sai so với `h(hour)` của Economist** (Trưa chỉ ~1,36× TB, Chiều 1,95×); đã sửa ở `03` Mục 11.
- **INC-04 không phải sự cố của VS1.** Tech Lead được giữ mã INC-04 (hazard theo hàm băm) làm **bộ phun lỗi (fault injector)** để dựng tải stress tất định cho test T8/oracle: `enabled=false` ở cấu hình phát hành VS1, bật chỉ trong test/debug; người chơi VS1 không thấy thẻ INC-04 (trái bậc U1).
- Bậc mở khóa trong VS1 do cấu hình fixture (`unlockTier = U1`), không cần Onboarding thật.
- **Thẻ sự cố tuân thủ nguyên tắc "pull" của Giảng viên (`02` §30.2):** thẻ lúc xuất hiện chỉ có **tên + biểu tượng + đồng hồ đếm ngược** (cần cho BR-053); **số tác động** ("đã mất 3 khách ≈ …đ") chỉ hiện khi người chơi **chạm** thẻ/hiện tượng. `03` US-102 AC1 đã sửa theo (trước đây hiện số ngay).

### 2.6. Câu hỏi mở (v1.3): tên thẻ INC-01 khi quán không có hàng — INFO-5 của `src/TEST_REPORT_VS1_5B.md`

**Số đo (Tester VS1.5B, replay/engine, không phải ý kiến):** trong các tick INC-01 đang mở, **hàng nhìn thấy bằng 0** chiếm **78%** (F1 thứ Tư), **69%** (F1 thứ Sáu), **61%** (F2) số tick; thẻ vẫn ghi "Hàng dài & khách bỏ về"; ở F2 sự cố sống tới **91 tick** (mãn tính, đúng luật R12). Nguyên nhân là **thiết kế đúng**, không phải lỗi: luật kết thúc mới đo **lượt bỏ trong 10 phút**, không đo số người đứng (`01` §18.10.3 — với c = 1 khách bỏ vì kiên nhẫn *trước khi* hàng kịp dài; hàng ≥ 4 chỉ 0,1–0,9% số tick). Hệ quả: tên thẻ đang **mô tả một hiện tượng người chơi không nhìn thấy** trong phần lớn thời gian thẻ mở — trái tinh thần "cảnh không nói dối" (BR-047) và có rủi ro sư phạm: chữ "Hàng dài" **gọi sẵn nguyên nhân** (hàng) trong khi LO-85 muốn người chơi tự chẩn đoán điểm nghẽn (`bottleneckStation` ∈ Quầy gọi/Bếp/Thanh toán/Giao nhận).

**Câu hỏi cho Giảng viên (`02` §30) và Designer (`phase2/02` §5):**
1. Có đổi **tên hiển thị** của INC-01 không? (Chỉ đổi translation key hiển thị; **không** đổi mã `INC-01`, `defCode = QUEUE_WALKOUT`, luật, số, hash.)
2. Có thêm **dấu hiệu trong cảnh** cho "khách bỏ đi" khi hàng trống (ví dụ khách quay lưng ra cửa kèm biểu tượng, vết "ghế trống/ly bỏ dở" mờ dần trong 600 s — cùng cửa sổ `W_10`) để thẻ luôn có thứ để nhìn thấy?
3. Có muốn thẻ thể hiện **"đang dịu dần"** khi `W_10` giảm (chỉ trạng thái hình, không số — giữ "pull") để người chơi hiểu vì sao thẻ còn mở dù quán vắng?

**Đề xuất tên của BA (người quyết: Giảng viên + Designer; mặc định BA có hiệu lực cho tới khi họ trả lời):**

| # | vi-VN | en-US | Ưu | Nhược |
| :-: | :-- | :-- | :-- | :-- |
| **A (mặc định BA)** | **"Khách bỏ về"** | "Customers walking out" | Đúng **chính đại lượng** luật đo (lượt bỏ trong 10 phút) ⇒ luôn đúng kể cả khi hàng = 0; không gọi sẵn nguyên nhân ⇒ người chơi phải tự tìm điểm nghẽn (đúng LO-85); ngắn, vừa thẻ (giảm rủi ro chữ mồ côi xuống dòng mà Tester nêu ở `TEST_REPORT_VS1_5B` §12) | Mất chữ "hàng" — người mới có thể chưa nối ngay với hàng đợi (bù bằng dấu vết dự báo "hàng tăng ≥ 2 phút" trước thẻ, US-102 AC3b) |
| B | "Khách chờ lâu, bỏ về" | "Long waits — customers leaving" | Gợi cơ chế (chờ > kiên nhẫn) mà không khẳng định có hàng; đúng cả khi khách bỏ lúc chờ món (`WaitingPrep`) | Dài hơn; "chờ lâu" vẫn là một gợi ý nguyên nhân |
| C | "Mất khách vì quá tải" | "Losing customers — overloaded" | Nối thẳng với đòn bẩy công suất | **Gọi sẵn nguyên nhân và gợi sẵn lời giải** ("quá tải" ⇒ thuê người) — trái "pull", và **sai** ở ngày lớp L khi thuê người lỗ ròng (`01` §18.10.4) — BA **không khuyến nghị** |
| D | Giữ "Hàng dài & khách bỏ về" + đổi tên động theo hàng | — | Không đổi chữ quen | Tên đổi qua lại theo từng tick gây nhiễu; phải nối logic hiển thị với `VisibleQueueLen` — BA **không khuyến nghị** |

**Mặc định BA (có hiệu lực, không chặn VS1.6–VS1.7):** phương án **A** cho tên hiển thị từ bước có HUD thật (VS1.8); câu (2) dấu hiệu "khách bỏ đi" là việc Designer, đề xuất cùng VS1.8; câu (3) chờ Giảng viên. Hạn trả lời: **trước VS1.8** (điểm nhìn thấy số 2, playtest). Khi chốt, BA sửa tên ở §2.2, `03` §4.27.3 và chuỗi dịch; Tester cập nhật ảnh chụp/TC-INC-3. Chỉ số đánh giá ở playtest: % người chơi gọi đúng điểm nghẽn sau khi chạm thẻ (mục tiêu đặt bởi Giảng viên).

---

## 3. Quy ước tên lát cắt

### 3.1. Ba hệ thống, ba nghĩa

| Hệ | Chủ sở hữu | Nghĩa | Tên chốt |
| :-- | :--- | :--- | :--- |
| Lát cắt sản phẩm (chủ dự án xem được) | BA | Sản phẩm chạy trên web qua đủ các tầng | **VS1..VS5** (giữ nguyên) |
| Bước kỹ thuật trong lát cắt | Tech Lead | Công việc nhỏ có tiêu chí đo được | **VS1.1 … VS1.8, VS2.1, VS3.1, VS4.1** (thay S1..S11 và cột "BA-S1..S5"). Chọn `VSx.y` thay vì `B1..B11` vì `04` §20.12 đã dùng nhãn **B1–B5** cho các tiểu mục ngân sách |
| Bậc mở khóa sự cố (trình độ người chơi) | Giảng viên | Thứ tự dạy | **U0..U5** (thay S0..S5) |

Quy tắc viết: cấm dùng "S1", "S2"… đứng một mình ở bất kỳ tài liệu nào (nghĩa mơ hồ). Một bước kỹ thuật luôn viết `VSx.y`; một lát cắt luôn viết `VSx`; một bậc luôn viết `Ux`. Bước mới chen vào thì thêm hậu tố: `VS1.5a`.

### 3.2. Ánh xạ bước kỹ thuật Tech Lead ↔ lát cắt BA

| Bước cũ | **Bước mới** | Nội dung (rút gọn) | Lát cắt |
| :-- | :-- | :--- | :-: |
| S1 | **VS1.1** | Nền tất định + `GameClock` | VS1 |
| S2 | **VS1.2** | Street model JSON + `NavGraph` + lịch mở cửa | VS1 |
| S3 | **VS1.3** | Agent FSM + scheduler (bếp giả), log vàng | VS1 |
| S4 | **VS1.4** | Schema v1 + xem được lần đầu từ file (không server) — *điểm nhìn thấy số 1* | VS1 |
| S5 | **VS1.5** | `KitchenQueue` thật + `HourlyKitchenOracle` + phát hiện INC-01 | VS1 |
| S6 | **VS1.6** | Thanh toán → Ledger + đối chiếu BR-048 | VS1 |
| S7 | **VS1.7** | Cầu thật (chế độ S) + đòn bẩy + Ledger L1–L5 (thêm `AccountCode`) | VS1 |
| S8 | **VS1.8** | Sống trên Gateway — **VS1 hoàn tất**; *điểm nhìn thấy số 2* | VS1 |
| S9 | **VS2.1** | 2 camera, click khách, LOD, khách nền client, khôi phục snapshot+delta | VS2 |
| S10 | **VS3.1** | Cả dãy phố (3 quán, Region thật), Redis, kênh public/owner, 60 client | VS3 |
| S11 | **VS4.1** | Đủ MVP: Delivery, replay, LOD đầy đủ, **mobile đo số** (Mục 4) | VS4 |
| — | *(không có)* | VS5 là ngoài MVP (DEC-109), chưa có bước kỹ thuật | VS5 |

### 3.3. Bậc mở khóa (Giảng viên) — chỉ đổi chữ cái

| Bậc cũ → mới | Sự cố mở (mã canonical) | Lát cắt phát triển tương ứng |
| :-- | :--- | :-- |
| S0 → **U0** | Không sự cố; chỉ xem hành trình + tiền mặt | VS1 (nền) |
| S1 → **U1** | INC-01 | VS1 |
| S2 → **U2** | INC-02 trước, INC-03 sau (cách ≥ 1 tuần game) | VS2 (INC-02), VS3 (INC-03) |
| S3 → **U3** | INC-04, INC-05 | VS3 |
| S4 → **U4** | INC-06, INC-07 | VS4 |
| S5 → **U5** | INC-08 + bộ đếm phễu KN-53 | VS5 |

Thứ tự phát triển **trùng chiều** thứ tự mở khóa nên mỗi lát cắt test được đúng một bậc sư phạm.

---

## 4. Trần số khách và ngân sách

### 4.1. Ba khái niệm phải tách, và ai sở hữu

| Khái niệm | Câu hỏi nó trả lời | Chủ sở hữu (quyết định con số) | Phải được xác nhận bởi |
| :-- | :--- | :--- | :--- |
| **Mục tiêu nội dung** (DEC-109 "vài chục khách") | Kịch bản nào đủ để dạy và còn đọc được? | **BA** | Giảng viên (tải nhận thức; trần biểu tượng L1 ≤ 4/quán, ≤ 6/phố là trần *biểu tượng*, không phải số agent) |
| **Trần mô phỏng** `MaxActiveAgentsPerStreet`, `SoftCap` | Sim chịu được bao nhiêu intent agent? | **Tech Lead** | Economist (không bao giờ cắt intent agent — T0), BA (BR-048(a): không mất khách) |
| **Trần vẽ** `MaxRenderedAgents`, khách nền | Client vẽ chi tiết bao nhiêu hình? | **Tech Lead** đặt số cổng CI; **Designer** đề xuất và sở hữu ngân sách nội dung/asset | Giảng viên (BR-051(f): bỏ về/thanh toán lỗi/hết hàng luôn được vẽ) |

Quy tắc chung (DEC-146): **khi hai tài liệu cùng đo một đại lượng, số ngặt hơn là cổng cho tới khi có số đo thật; nới chỉ bằng DEC mới do Tech Lead đề xuất kèm số đo và BA duyệt.** Số ngặt hơn không phải là "thắng": nó là mặc định an toàn cho tới khi có bằng chứng.

### 4.2. Bảng theo lát cắt

| Đại lượng | VS1 | VS2 | VS3 | VS4 | VS5 |
| :--- | :-: | :-: | :-: | :-: | :-: |
| **Mục tiêu nội dung** — intent agent đồng thời ở đỉnh thường | 10–15 | ≤ 30 | ≤ 60 | 30–60 (+ stress đọc được) | — |
| Số quán mô phỏng trên phố (`n_street`) | 1 | 1 | **3** (1 người chơi + 2 NPC); trần MVP 4 | 3–4 | nhiều phố (ngoài MVP) |
| **Trần mô phỏng cứng / mềm** (Tech Lead) | 128 / 96 | 128 / 96 | **256 / 192** (mở cùng INC-04 stress 100–160) | 256 / 192 | xét lại bằng DEC |
| Trần vẽ — intent agent, desktop | **30** | **60** | **60** | **100**, *chỉ khi* đo thật ở VS3 đạt cổng; không thì ở lại 60 | xét lại |
| Khách nền cosmetic (client, tất định, không `agentId`) — desktop | ≤ 20 | ≤ 40 | ≤ 40 | ≤ 40 | — |
| Mobile browser | chưa hỗ trợ | **đo và ghi số, không chặn nghiệm thu** (mục tiêu agent 30, nền 16) | như VS2 | như VS2; mục tiêu agent 60 | **cổng cứng** |
| Camera Phố — draw call / tam giác (desktop) | ≤ **60** / ≤ **60k** | ≤ **120** / ≤ **120k** | ≤ 120 / ≤ 120k | ≤ 120 / ≤ 120k (nới lên 150 / 250k của Tech Lead chỉ bằng DEC + số đo) | — |
| Camera Quán — draw call / tam giác (desktop) | (VS1 chỉ 1 camera Phố) | ≤ **90** / ≤ **70k** | ≤ 90 / ≤ 70k | ≤ 90 / ≤ 70k | — |
| FPS desktop (mục tiêu / sàn) | 60 / 45 | 60 / 45 | 60 / 45 | 60 / 45 | — |
| Delta để resume (BR-052) | — | **30 tick** | 30 | 30 | — |

Các số dùng chung cho mọi lát cắt (không đổi theo VS): VRAM ≤ 96 MB desktop (≤ 48 MB mobile); tải lần đầu ≤ 1 MB mục tiêu / ≤ 2 MB trần (không tính Three.js CDN); snapshot ≤ 24 KB thô / ≤ 10 KB nén; băng thông agent-level ≤ 2 KB/s trung bình/client (`04` §20.12 B2, không đổi). Vì Three.js ≈ 0,2–0,3 MB gzip, trần 2 MB của Designer ⇒ ≈ 2,3 MB tổng, **chặt hơn** trần 3 MB của Tech Lead nên là cổng.

### 4.3. Từng số đã lệch → số chốt

| Đại lượng | Economist / BA cũ | Tech Lead (`04` §20.12) | Designer (`phase2/02` §6) | **Chốt** | Lý do |
| :--- | :-: | :-: | :-: | :-: | :--- |
| Agent mô phỏng đồng thời | BR-051 cũ: 120; Eco: ≤ 60 | cứng 256, mềm 192 | — | **128/96 → 256/192** theo VS (4.2) | Little cà phê dwell 90 ≈ 55–65 ở đỉnh thường; stress INC-04 100–160 cắt trần 120 (Tech Lead đúng); trần 60 của Eco/DEC-109 là mục tiêu nội dung. Chi phí Sim tỷ lệ số sự kiện nên nới trần gần như miễn phí, nhưng chỉ mở 256 khi có stress (VS3) để VS1–VS2 có "còi báo" rò agent (BR-056) ở mức 128 |
| Agent vẽ, desktop | BR-051 cũ: 60 | 100 | 60 (slice mục tiêu 30) | **30 → 60 → 100 có điều kiện** | Số ngặt hơn là cổng; 100 chỉ sau khi VS3 đo thật |
| Agent vẽ, mobile | — | 60 | 30 | **30** (đo, không cổng cho tới VS5) | Ngặt hơn; mobile là sau MVP desktop (DEC-098, Designer §6.1) |
| Khách nền | Eco `ν_vis` ≤ 3 | ≤ 40 / ≤ 20 | ≤ 40 / ≤ 16 | **≤ 40 desktop / ≤ 16 mobile** (VS1: ≤ 20) | Ngặt hơn |
| Draw call Phố | — | ≤ 150 / ≤ 100 (ước tính cảnh ~60–80) | ≤ 120 / ≤ 60 (ước tính ~80) | **120 / 60** (VS1: 60) | Ngặt hơn; ước tính cảnh của cả hai đều dư ≥ 1,5× |
| Tam giác Phố | — | ≤ 250k / ≤ 100k | ≤ 120k / ≤ 50k | **120k / 50k** (VS1: 60k) | Ngặt hơn |
| Camera Quán | — | ≤ 250 draw / ≤ 400k tri | ≤ 90 draw / ≤ 70k tri (mobile 50 / 30k) | **90 / 70k** (mobile 50 / 30k) | Designer sở hữu danh sách nội thất (~35 draw); ước tính 60–120 draw của Tech Lead là bảo thủ |
| JS ms/khung | — | ≤ 2 / ≤ 5 (chỉ timeline + ghi instance) | ≤ 4 / ≤ 8 (cả khung) | **Không mâu thuẫn:** 4 / 8 là tổng khung, trong đó phần timeline + instance ≤ 2 / ≤ 5 | Hai phạm vi đo khác nhau — hai chỉ tiêu cùng hiệu lực |
| Tải lần đầu | — | ≤ 3 MB gzip (gồm Three) | ≤ 1 MB (trần 2 MB), không gồm Three | **≤ 2 MB + Three** | Ngặt hơn |
| Bộ đệm delta (BR-052) | 1 ngày game | 30 tick (Resume), retention Redis 1 ngày | — | **N = 30 tick**; retention stream/replay 1 ngày game | Chấp nhận REQ-TL-BA-01; ngoài 30 tick ⇒ snapshot + tóm tắt |
| Hạ chất lượng khi FPS thấp (US-112 AC4) | FPS < 30 trong 5 s ⇒ giảm cap 25% | — | FPS < sàn 3 s ⇒ hạ 1 bậc preset (High → Med → Low), sàn 45 desktop / 24 mobile | **Cơ chế của Designer** | Có sàn FPS đúng theo thiết bị; `03` US-112 AC4 đã sửa |

### 4.4. Ba lệch về hình học/số quán được chốt luôn (DEC-148)

- **Chiều dài phố:** Economist `ℓ_seg` = **200 m** (khoảng 100–400; kiểm chứng vật lý V-18-1 dùng nó), Tech Lead đi tới cửa ≈ 100 m, Designer **60 m** (≈ 0,8 tick đi hết — mất "hành trình đi bộ" và phá thời gian cư trú). **Chốt:** *đoạn phố mô phỏng* = 200 m (`NavGraph` của Tech Lead, Economist sở hữu `ℓ_seg`); *cửa sổ trình diễn* = 60 m ở giữa (Designer). Agent ngoài cửa sổ vẫn là agent đầy đủ trong Sim nhưng **không được vẽ và không tính vào trần vẽ**; vào khung hình từ mép/ngõ A11 (không "pop-in"). Designer mô tả mép vào/ra, Tech Lead dựng `NavGraph` ≥ 200 m, Economist không đổi.
- **Số quán:** Eco bảng 18.1.1 dùng `n_street` = 4 ví dụ (1–3 quán người chơi + NPC); BA VS3 = 3; Designer mô phỏng 3 quán (A4, A6, A7), A3/A12 chỉ ambient. **Chốt:** `n_street` = số quán **mô phỏng** (có `Company` + engine); VS3 = **3**; trần MVP 4; `φ = n_street/(N_region+1)` tính lại theo cấu hình thật; quán chỉ ambient **không** tính. Designer sửa phần "3–4 quán NPC"; Economist ghi chú bảng 18.1.1 là ví dụ n = 4.
- **Tên trường mật độ khách nền:** Designer `streetDensity ∈ [0,1]` ↔ Tech Lead `ambientMilli` trong `TickSummary`. **Chốt `ambientMilli`** (số nguyên 0..1000, đúng nguyên tắc không float của Sim).

### 4.5. BR-051/052 và US-111/112 (BA đã sửa ở `03` v1.10.2)

BR-051 viết lại theo 4.1–4.2 (tách mô phỏng/vẽ/nội dung; batch chỉ cho `PassBy`; mobile đo-không-chặn); BR-052 và US-111 AC2: `N = 30 tick`; US-112 AC1/AC4 dẫn BR-051 và cơ chế preset của Designer.

---

## 5. Điểm mở thuộc về chủ dự án (không tự chốt)

Mỗi mục có **mặc định của BA — có hiệu lực ngay**, để Tech Lead không bị chặn. Đổi mặc định chỉ tốn công như ghi ở cột "Nếu đổi".

| # | Điểm cần quyết | Nguồn | **Mặc định BA** | Hệ quả nếu giữ mặc định | Nếu đổi | Cần trả lời trước |
| :-- | :--- | :--- | :--- | :--- | :--- | :-: |
| **O-1** | **Baseline nhu cầu:** mô hình phố cho ~190 khách/ngày ≈ **5.600 đơn/tháng/quán** (thứ Tư, φ = 4/9), cao hơn baseline **3.500 ly/tháng** của `01` 4.4 | `01` §18.7 câu (c) | Giữ §18.1 cho mọi fixture VS1–VS3; Kịch bản 1–4 (3.500) giữ nguyên là chế độ `Freeform`/demo, không hồi tố (DEC-087) | Hai con số cùng tồn tại; ví dụ Onboarding/Post-Mortem viết theo 3.500 sẽ lệch với cảnh phố từ VS3 (Giảng viên đổi ví dụ); mặc định `c_b` = 2 cho ρ ≈ 0,29 ⇒ INC-01 không tự phát sinh ở VS3 nếu không ép (VS1 ép bằng 1 nhân viên) | Đổi `n_street`/`N_region`/`ι` trong cấu hình + `rulesetVersion` mới; **không đổi code**; golden test sinh lại | **VS1.7** (T2 dùng φ) |
| **O-2** | **Hình dạng cuối tuần** — hệ số lệch buổi `τ_wk,b` (T7 nặng trưa–chiều, CN nhẹ sáng) chưa có nguồn | `01` §18.7.5, câu (d) | **TẮT** (Economist đã đặt mặc định tắt); chỉ dùng `d` theo thứ (T6 1,22; T7 1,12; CN 0,79); bật ở playtest sau VS4 | Cuối tuần chỉ đổi *lượng*, không đổi *hình dạng giờ*; mất bài học "cuối tuần lệch sang trưa–chiều" nhưng oracle/T0 sạch | Bật cờ cấu hình; thêm 2 test T-numbers; cần dữ liệu thật để hiệu chỉnh | Sau VS4 |
| **O-3** | **Persona theo buổi** — ma trận hạt giống 18.7.4 (SV/NV/dân cư… theo buổi) là `[GIA DINH]` chưa có nguồn | `01` §18.7.4 | Dùng ma trận hạt giống **từ VS1 không IPF** (lệch ≤ 3 điểm % so 42/18/22/12/6); **IPF/Sinkhorn từ VS3**. Nhãn persona luôn do Sim cấp (BR-058) | Trang phục/persona đổi theo buổi ngay VS1 (đáp US-114 AC3); cơ cấu phân khúc cả ngày lệch nhỏ cho tới VS3; không có test về cơ cấu phân khúc trước VS3 | Dùng một cơ cấu cố định cả ngày (42/18/22/12/6) ⇒ persona không đổi theo buổi ⇒ vi phạm DEC-116 phần "loại khách" | **VS1.7** |
| **O-4** | **Replay ngắn** ("Xem lại 60 giây", chỉ đọc) lên **VS3** hay giữ **VS4** | `03` 4.27.5; `02` §30.2 bước O, T-30A | **Lên VS3** bản rút gọn: 60 tick, chỉ đọc, quán của mình, cả online lẫn tập lái; tua đầy đủ + fork (US-110) vẫn VS4 | + 1 panel UI và nâng bộ đệm khung từ 30 lên 60 tick (Tech Lead đã có Redis Stream 1 ngày); Giảng viên chạy được bước O và T-30A từ VS3 | Giữ VS4: trước VS4, bước **O (quan sát)** chỉ dựa vào tạm dừng (tập lái) / quan sát trực tiếp; **online không xem lại được**; T-30A (hai đoạn replay 60 giây) không chạy được | Đầu VS3 |
| **O-5** | **Kênh khách trực tiếp 4%** (2.12) bị bỏ ở MVP phố | `01` §18.1.2, §18.6(a) | **Gộp vào dine-in** (đã chuẩn hóa `s_walk` = 0,729 = 70/96) | Tỷ trọng kênh trong cảnh lệch 2.12 vài điểm %; không có tài khoản doanh thu "trực tiếp" nên Ledger không đổi; T3 dùng số đã chuẩn hóa | Giữ kênh trực tiếp ⇒ thêm chế độ agent + tài khoản doanh thu mới ⇒ ngoài VS4 | VS3 |
| **O-6** | **`PaymentTiming` theo `FnbFormat`** (Designer hỏi: cà phê trả trước tại quầy, lẩu trả sau bữa) | `phase2/02` §9 #2 | **Đã được trả lời bằng thiết kế, chỉ cần chủ dự án xác nhận:** `AtPickup` = Cà phê, Ăn vặt, Phở, `Freeform`; `AfterDwell` = Lẩu, Cơm (`01` 18.3.1; `04` §20.2 trạng thái `Paying`). Economist chốt giá trị trong `FnbFormatProfile`, Tech Lead thêm trường, Designer vẽ theo cờ | Không đổi gì ngoài việc thêm 1 trường cấu hình; thứ tự DEC-103 (nhận món rồi trả) giữ cho `AtPickup`; `AfterDwell` trả sau bữa | Người chơi tự chọn "trả trước/trả sau" thành một đòn bẩy ⇒ thêm story; ngoài MVP | VS1.3 |
| **O-7** | **Đổi mã màu `styles.css`** của web client sang 4 token Art Bible (`--pos #3DD68C`, `--warn #D4A24C`, `--neg #FF6B6B`, `--blue #4C9FD4`) | `phase2/02` §0.2, §9 #6 | `street.html` dùng 4 token ngay từ VS1.4; **`styles.css` hiện có chỉ đổi giá trị 4 biến màu** (không đổi tên biến, không đổi bố cục) cùng lượt VS1.4; Demo console không đổi | Hai màn cùng dùng một bảng màu (Art Bible §5.2: "một bộ mã màu duy nhất"); trang demo cũ đổi sắc nhẹ; Tester cập nhật ảnh chụp nếu có | Giữ hai bảng màu ⇒ khi chuyển giữa bảng điều khiển và phố, cùng một nghĩa "tốt/xấu" hiện hai màu khác nhau | **VS1.4** |
| **O-8** | **Mobile browser:** Tech Lead xếp vào VS4 (cổng B4 trên 2 máy thật), BA xếp VS5 | `04` §20.13 vs `03` Mục 11, DEC-098 | **Đo và ghi số ở VS2–VS4, không chặn nghiệm thu; cổng cứng ở VS5** (Mục 4.2) | Desktop đi trước, mobile có số liệu sớm để đánh giá chi phí VAT/model thật; không trễ VS4 | Cổng cứng mobile ở VS4 ⇒ trần vẽ 30 agent/60 draw call phải đạt trước khi đủ MVP; rủi ro overdraw (R-ST-02 Cao) dồn vào cuối | Đầu VS2 |
| **O-9** | **"Vài chục khách" (DEC-109) nghĩa là gì:** mục tiêu nội dung 60 đọc được, trong khi Sim chịu được 256 | Brief #09 §3; `04` §20.12 B1 | **60 là mục tiêu nội dung/kịch bản kiểm thử**, không phải trần; khi stress 100–160 thì hiển thị gộp "k khách/hình" (BR-051(f)); không cắt intent agent | Ngày bình thường đọc được từng người; ngày stress cảnh đông nhưng số liệu đúng | Yêu cầu "≥ 100 người đọc được từng người" ⇒ cần LOD/giao diện khác, vượt tải nhận thức (Giảng viên phản đối) | VS3 |
| **O-10** | **Sự cố "Thanh tra đến" (Designer V08) và các ý tưởng bị loại** (kiểm tra y tế, thiên tai) có muốn đưa lại không | `02` §30.4.3; `phase2/02` §5 | **Loại** khỏi MVP (không đạt câu 4 DEC-106); INC-09 `enabled=false` | Danh mục gọn 8 + 1 backlog | Muốn thêm ⇒ phải có đòn bẩy người chơi chạm được (ví dụ chuẩn bị giấy phép) + LO được duyệt; đi vào VS5 | VS4 |
| **O-11** | **Tên phố hư cấu hóa nhẹ** (Designer: "TP.HCM Quận 1 kiểu Đồng Khởi/Lê Lợi") so với Brief #05 "địa danh thật" và BR-057 | `phase2/02` §1.1; `03` BR-057 | **Cấp `Region` là Quận 1 thật; tên phố trình diễn là `Street.name` dạng dữ liệu hư cấu nhẹ** (cùng tinh thần DEC-086: không dùng thương hiệu thật) | Khớp BR-057 (tên lấy từ dữ liệu, không hard-code) và tránh rủi ro pháp lý tên thật | Dùng tên đường thật ⇒ phải xác minh dữ liệu và bản quyền hình ảnh | VS3 (Region thật) |
| **O-13** *(v1.2: **điểm 1 = "(a) Fixture" ĐÃ ĐÓNG** bằng quyết định chủ dự án DEC-164 — xem hàng "O-13(a)" ngay dưới; **điểm 2 = "(b) Tập lái tự tạm dừng" còn mở**, mặc định DEC-162 giữ nguyên; phần (a) trong ô "Mặc định" bên cạnh là **bản v1.1, đã bị DEC-176 thay**)* | **(v1.1) Fixture INC-01 nào dạy LO-85, và tập lái có tự tạm dừng khi có thẻ sự cố không.** Economist §18.10.4: đòn bẩy `ADD_STAFF` chỉ có lời khi ρ_đỉnh ≳ 0,8; ở F1 thứ Tư (ρ = 0,60) thuê thêm người **lỗ ròng ≈ 28 nghìn đ/ngày** (cứu ≈ 48 nghìn, tốn ≈ 76 nghìn), F1 thứ Sáu hòa vốn (+7 nghìn), F2 (ρ = 0,94) lãi ròng +209 nghìn | `01` §18.10.3–4; `02` §30; BUG-016 | **(a) Fixture:** F1 = nghiệm thu cơ chế (T19–T21) **và** tình huống phản chứng "KHÔNG nên thuê" ở thứ Tư; **F2 = replay dạy học/playtest LO-85** ("thêm người cứu khách" chỉ được kể ở F2); F3 = trình diễn thuần, gắn nhãn "không đại diện". Không dùng F1 thứ Tư cho câu thoại "7 khách quay đi = 196.000đ". **(b) Tập lái:** tự **tạm dừng** khi có `IncidentStarted` (DEC-162), tắt được; online không có | (a) Một bài học chính xác, không mâu thuẫn số: người chơi học "hành động đúng phụ thuộc ρ_đỉnh", nhưng cần ≥ 1 cảnh có lời để thấy vòng Quan sát→Thử đòn bẩy→Xác nhận cho kết quả dương. (b) 30 tick = 30 s thực ở 1x: không kịp chạm thẻ và so lựa chọn | (a) Chọn **chỉ F1** làm bài học "đừng thuê": người chơi lý trí không bao giờ thuê ⇒ không thấy đòn bẩy hoạt động ⇒ mất LO-91; hoặc **chỉ F2**: mất bài học "lợi nhuận kế toán ≠ hành động đúng". (b) Không pause: phải kéo cửa sổ theo giây thực (đổi `01`) | Giảng viên trước khi viết kịch bản replay LO-85; chủ dự án trước VS1.8 |
| **O-13(a)** *(v1.2 — ĐÃ ĐÓNG)* | **"Dạy bằng kịch bản nào?"** — chủ dự án đã trả lời (Brief #09 Phụ lục C): "Kịch bản random cho từng người chơi và từng thời điểm có thể khác nhau" | `00i` §8 DEC-164..167; `01` §18.11; `04` §20.4B | **Đóng. Thay mặc định (a) của v1.1 bằng DEC-176:** F1/F2/F3 **không còn là kịch bản gán cho người chơi** mà là **điểm mẫu của phân phối ρ_đỉnh ở chế độ S**: F1 thứ Tư (0,60) ≈ phân vị 84% theo ngày · F1 thứ Sáu (0,75) ≈ 90% · F2 (0,94) ≈ 94% (≈ 1 ngày trong 17) · F3 (1,25) ≈ 99% (`01` §18.11.6). **Cách dùng mới:** **F1** = oracle cơ chế INC-01 (T19–T21) ở **chế độ D**, không đổi; **F2** = bản phát lại minh họa/playtest LO-85 — dựng bằng cách **chọn `(worldSeed, companyId)` cho một ngày cao điểm ρ ≈ 0,94** (vẫn chế độ S, tái lập) hoặc `Fixed` khi cần tất định tuyệt đối; **F3** = chỉ trình diễn, gắn nhãn "không đại diện". Cả bài "không nên thuê" (lớp L, ρ < 0,70) lẫn "nên thuê" (lớp H, ρ ≥ 0,80) **do phân phối sinh ra** và được bảo đảm bằng US-124, không bằng việc ép fixture; câu thoại "7 khách quay đi = 196.000đ" và bài "thêm người cứu khách" chỉ dùng khi ngày thuộc lớp H. Chế độ D **không bao giờ** chạy cho người chơi thật | Người chơi không còn một kịch bản chung để "học thuộc"; mỗi người gặp tình huống riêng nhưng tái lập được (hỗ trợ khách hàng, replay, chống gian lận). Hệ quả chi phí: ngày thường chỉ còn ≈ 54% nhu cầu oracle (O-15) và bản demo VS1 phải dùng hạt giống chọn trước | (Đã quyết.) Quay lại "chỉ F1/chỉ F2" = bỏ DEC-164 — cần chủ dự án rút lại | — (đóng) |
| **O-14** *(từ O-ECO-4)* | **"±30% của φ" áp lên kỳ vọng hay từng lần rút?** Lưu ý: "±30%" là **khoảng tin cậy `[GIA DINH]` của Economist** (`01` §18.1/18.11), **không phải chỉ thị chủ dự án** ⇒ không cần chủ dự án | `01` §18.11.9 O-ECO-4; §18.11.4 ABL1/ABL2 | **Kỳ vọng:** $\mathbb E[\varphi]/\varphi_{def}=1{,}046$ (trong ±30%); từng lần rút `N ∈ [3;13]` theo bảng ppm (84% khối lượng trong ±30%, 10% ở $N\le5$, 6% ở $N\ge12$). **Không cắt cứng** `N ∈ [6;11]` | Một số ít công ty (≈ 1% N=3; 3% N=4) bắt đầu ở thị trường rất vắng đối thủ (nhiều khách ngay từ đầu) và ≈ 6% ở thị trường rất đông (ít khách); **bù trừ bằng phủ bài học** vì phủ dựa vào ngày cao điểm, không dựa vào `N`. **Ghi chú VS3:** khi người chơi **chọn mặt bằng thật** (US-106, Region thật) thì `N` phải theo mặt bằng/Region đó, **không rút ngẫu nhiên** (vị trí là quyết định, LO-93) — Economist xác nhận trước VS3 | Cắt cứng: không có ngày cao điểm thì chỉ 13,9% gặp "nên thuê" @30 ngày (ABL2) — **với lưới ngày cao điểm Economist CHƯA mô phỏng** nên chưa biết; không chấp nhận cắt cứng cho tới khi có số A@21 ≥ 96% | **VS1.7** (Economist: mô phỏng ABL2 + lưới) |
| **O-15** *(từ O-ECO-5)* | **Ngày thường chỉ còn ≈ 54% nhu cầu oracle (ν = 0,555): có giảm nhẹ tuần đầu không?** | `01` §18.11.2 ⑦, §18.11.9 O-ECO-5 | **Không giảm nhẹ** (số liệu đã mô phỏng giữ nguyên hiệu lực); cờ cấu hình `OnboardingSoftDays` = 0 (Economist đề xuất: ngày 0–2 dùng `ω_ord`=1, ν=0,85, không cao điểm). **Đo trước khi sửa:** telemetry dòng tiền 7 ngày đầu + tỷ lệ người chơi mới hết tiền mặt ≤ 7 ngày **không do quyết định sai**; **bật** cờ nếu tỷ lệ đó **> 25% `[GIA DINH: BA]`** ở playtest | Ngày thường ρ nền ≈ 0,185 (INC-01 chỉ 0,2% ngày thường): quán yên, người chơi mới có thể thấy rất ít khách ở 1–2 tuần đầu ⇒ rủi ro nhàm/dòng tiền mỏng; bản demo VS1 không đại diện (dùng hạt giống chọn trước, xem O-13(a)) | Bật giảm nhẹ ngày 0–2: **phải Economist mô phỏng lại** — ngày cao điểm không được rơi ngày 0–2 ⇒ bảo đảm "mọi cửa sổ 23 ngày có ngày cao điểm" có thể kéo dài (ước tối đa ≈ 26 ngày cho cửa sổ bắt đầu ở ngày 0; **Economist tính lại**) hoặc phải dời lưới; A@21 có thể rời khỏi 96% | Sau playtest VS1.8 (không chặn) |
| **O-16** *(từ O-ECO-6)* **— CẦN CHỦ DỰ ÁN** | **Tần suất ngày cao điểm 1/12 (đám đông 2–3,2× phố) cao hơn thực tế. Giữ vì mục đích sư phạm, hay làm chân thực hơn?** Đây là lựa chọn giữa **tốc độ học** và **độ chân thực** của một game dạy "bằng hệ quả thật" | `01` §18.11.2 ⑤, §18.11.9 O-ECO-6 | **Giữ 1/12 (khối 12 ngày)** và gọi nó là **"sự kiện có tên"** (BR-066), **không** quảng bá "mô phỏng chân thực tần suất sự kiện"; Giảng viên/Designer chọn tên sự kiện đời thường (hội chợ, mùa thi, ngày lương). Có thể dùng 8,3% ngày là cao điểm vì **khoảng cách 1–23 ngày có nhiễu** nên người chơi không dự đoán được chu kỳ | Gần mỗi 12 ngày game (≈ 29 giờ thực trôi qua ở online, 4,8 giờ ở tập lái 1x) có một "ngày lớn" ⇒ cảm giác "sự kiện liên tục", người chơi có thể ước lượng tần suất trung bình (≈ 12 ngày) và lập kế hoạch nhân sự — vừa là bài học (đọc nhịp thị trường) vừa là rủi ro "đoán lịch" | `B = 14` ⇒ A@21 giảm còn **94,3%** (hạ AC1 US-124 xuống ≥ 94%), ν = 0,58; muốn gần thực tế hơn (≈ 1/24–1/30) thì A@21 **thấp hơn 94%** (suy luận: xác suất một cửa sổ 21 ngày chứa ngày cao điểm ≈ 21/24 ≈ 87%; `[chưa mô phỏng]`) ⇒ phải có `NewCompanyAnchor` (O-19) hoặc tua nhanh (O-20) để người chơi vẫn gặp bài học, hoặc chấp nhận LO-85 chỉ đạt ở người chơi lâu | **VS1.7** (chủ dự án) |
| **O-17** *(từ O-ECO-7)* | **Thời tiết dùng chung theo `Region` hay riêng từng `Company`?** | `01` §18.11.2 ③, §18.11.5 (7) | **Theo `Region`** (`WeatherScope=Region`): cùng vùng–cùng ngày = cùng thời tiết 100%; khác vùng = trùng ≈ 28,8% (theo bảng) | Hai công ty cùng vùng bị tương quan **duy nhất** ở thời tiết (cố ý): người chơi có thể so sánh "hôm nay mưa" với nhau và bảng xếp hạng công bằng hơn; không đổi cam kết phủ (ΔI không nhân `ω_w`) | `Company`: mỗi quán một thời tiết riêng ⇒ mất khả năng giải thích chung ("trời mưa nên vắng") và so sánh giữa người chơi cùng phố; đơn giản hóa test (không còn $S_r$) | Không chặn; trước VS3 (nhiều người chơi cùng phố) |
| **O-18** *(từ O-ECO-8)* | **$\rho/c$ cho $c \ge 2$ nhân sự có đúng không và đòn bẩy `ADD_STAFF` khi đã có ≥ 2 người ra sao?** | `01` §18.11.1, §18.11.9 O-ECO-8 | **Ngưỡng phủ và AC US-124 chỉ áp dụng cho cấu hình khởi đầu c = 1** (VS1: `MaxTempStaff` = 1). Lớp tải khi c ≥ 2 tính theo ρ/c `[GIA DINH: chưa kiểm]` và **không** đưa vào cam kết phủ | Người chơi tuyển nhân viên cố định (VS1.7+/VS3) có thể bị `LessonCoverage` phân lớp L/M/H sai (đòn bẩy "thêm 1 người" ở c = 2 có ngưỡng hòa vốn khác); số đo phủ chỉ đúng với "người chơi 1 nhân viên" | Economist mô phỏng $c = 2,3$ (hàng đợi Erlang-4 đa kênh, ngưỡng lợi ích `ADD_STAFF` theo $c$) rồi cập nhật bảng lớp tải; Tech Lead đổi `LoadBand` theo $c$ | **VS3** (trước khi mở nhiều nhân sự) |
| **O-19** *(từ O-ECO-9)* | **Bật `NewCompanyAnchor` (ngày cao điểm đầu tiên của công ty mới rơi ở ngày 4–10)?** | `01` §18.11.9 O-ECO-9 | **TẮT** (không đổi biên ổn định sau ngày 10). Đề xuất xem lại **chỉ cho tập lái/onboarding** nếu Giảng viên cần U1 trong 2 tuần đầu | Cửa sổ ngắn không có bảo đảm: 7 ngày — A 53,2%, cả hai 18,3%; 14 ngày — A 86,2%, cả hai 50,4% (`01` §18.11.4). Người chơi chơi < 14 ngày game (demo, thử) có thể không gặp "nên thuê" | Bật: A@14 ước ≈ 90% (`01`, **chưa mô phỏng**); đổi cam kết "23 ngày" ở ngày đầu; người chơi online thấy ngày cao điểm đầu **dự đoán được** (4–10); không ảnh hưởng chế độ D | Sau VS1.8; Giảng viên + Economist |
| **O-20** **— CẦN CHỦ DỰ ÁN** | **Phủ bài học đo thế nào trong thời gian chơi thật, và online có "tua ngày" không?** Hai sự thật: (1) 21 ngày game = **≈ 50 giờ thực trôi qua ở online** (≈ 2,1 ngày lịch), **8,4 giờ ở tập lái 1x**, 2,1 giờ ở 4x; (2) online chạy 24/7 nên người chơi **chỉ thấy** ngày game khi có mặt (phiên 2 giờ ≈ 0,83 ngày game ≈ 21 ngày cần ≈ 25 phiên) — phần vắng mặt tự áp `DefaultResponse` | `01` §18.11.4 mục 4; US-109, US-124, US-125 | **(a) Đo "xảy ra" (cổng nghiệm thu) và "đã thấy" (telemetry, chưa có ngưỡng);** **(b) Tập lái là nơi dạy bài học cốt lõi (U1):** thêm **tua nhanh tới điều đáng chú ý kế tiếp** (US-125, Should, VS2) — chạy Sim tốc độ tối đa, không bỏ tick, dừng ở mọi sự cố/ngày có tên/tiền âm, không lộ lịch; **(c) Online không tua** (World Clock chung, DEC-056/057), không đổi nhịp 1 giờ game = 6 phút thực | Người chơi tập lái đạt phủ A trong khoảng 1–2 giờ thực (tua) thay vì 8,4 giờ; người chơi **chỉ chơi online** có thể "xảy ra" mà không "thấy" ⇒ số đo phủ dạng "xảy ra" sẽ **lạc quan** hơn trải nghiệm; Giảng viên nên coi online là nơi **vận dụng**, tập lái là nơi **học** | Chủ dự án chọn một: **(i) mặc định trên**; **(ii)** thêm "bản tóm tắt sự cố ngày vắng mặt" ở online (Giảng viên thiết kế; chưa có story, không đổi Sim); **(iii)** tăng tốc shard (vd. 1 giờ game = 3 phút) — đổi DEC-056/057/108, ảnh hưởng Economist (nhịp), Tech Lead (tải), **không khuyến nghị** | **VS1.8** (trước khi Giảng viên viết kế hoạch đo); tua nhanh trước VS2 |

**Tóm tắt v1.2 — điểm nào thật sự cần chủ dự án:** chỉ **O-16** (độ chân thực vs tốc độ học của ngày cao điểm) và **O-20** (cách đo phủ bài học theo thời gian thật; có tua nhanh ở tập lái, online không tua); cộng **O-13(b)** (tập lái tự tạm dừng) còn mở từ v1.1. **O-14, O-15, O-17, O-18, O-19** là quyết định của BA/Economist/Giảng viên (số liệu và thiết kế sư phạm, không đụng tầm nhìn/ngân sách): mặc định có hiệu lực ngay (DEC-175). Thứ tự cần trả lời: O-14 và O-16 trước **VS1.7** (nối bộ sinh S); O-20 trước **VS1.8**; O-15, O-19 sau playtest; O-17, O-18 trước **VS3**.

---

## 6. Việc cho từng vai trò (đồng bộ tài liệu)

Ưu tiên: **P0** = trước khi Tech Lead bắt đầu VS1.1; **P1** = trước VS1.4; **P2** = trước VS2/VS3 hoặc theo ghi chú.

### 6.1. Chuyên gia Kinh tế — `docs/phase1/01_economic_model_spec.md`

| # | Mục (dòng v0.10.1) | Sửa gì | Ưu tiên |
| :-- | :--- | :--- | :-: |
| E-1 | **18.4** bảng sự cố (2086–2095) | Đổi nhãn: `INC-07` "Khách phàn nàn/đánh giá xấu" → **"Chuỗi phản hồi uy tín"** (giữ nguyên công thức `p_comp`, chính sách, `Rep`); `INC-08` "Hỏng thiết bị" → **`INC-09`** (`enabled=false`, Won't MVP); **thêm `INC-08` "Quán bên cạnh khuyến mãi"** (xem E-4). `INC-01..06` giữ nguyên số | P0 |
| E-2 | 18.4 "Quy ước chung" (2084) | Danh sách "sự cố lớn" `(INC-04, 05, 08, mất mạng)` → `(INC-04, 05, 09, mất mạng)` | P0 |
| E-3 | 18.0 DEC-113 (1911) + changelog C-54 (≈ dòng 34) | "8 sự cố khung `INC-01..08`" → "danh mục `INC-01..09` theo `06_doi_chieu_pho_song_dong.md` §2" | P0 |
| E-4 | 18.4 | Thêm cột `responseWindowTicks` + `DefaultResponse` cho mỗi INC (BR-053; REQ-ECO-08). **VS1 cần INC-01 ngay** (đề xuất BA: 30 tick, "không làm gì") ; thêm tham số INC-08 (biên giảm giá/món mới của NPC, bán kính; chỉ KPI, không Ledger) | P0 (INC-01), P2 (còn lại) |
| E-5 | 18.2d + 18.4 INC-07 | Trả lời **bất đối xứng độ trễ uy tín**: thêm `α↓ ≠ α↑` hoặc xác nhận đối xứng (để Giảng viên sửa KN-52) | P2 (VS4) |
| E-6 | 18.6 (2179) "gợi ý thứ tự mở khóa" | Xóa gợi ý riêng ("INC-01/07 → INC-03/05 → …"), thay bằng "theo bậc U0..U5 của Giảng viên, `06` §3.3" | P1 |
| E-7 | 18.0 (1904) + 18.1.1 | Ghi rõ: `n_street` = số quán **mô phỏng** (VS3 = 3, trần 4; bảng ví dụ dùng 4); "≤ 60 agent" là mục tiêu nội dung, **không** phải trần Sim (trần Sim do Tech Lead, `06` §4); `ℓ_seg` = 200 m là đoạn mô phỏng, cửa sổ vẽ 60 m (DEC-148) | P0 |
| E-8 | 18.7.3 + 17.1 | **Bảng số đơn cho fixture VS1 (`Beverage`, Khu ĐH, thứ Tư):** `t_prep`, `c_kitchen` (18.5.3), `t_s`, `T_pat`, `τ_f`, `W_f`, `H^{open}`, `FitMilli[24]`, `μ_m` — ký xác nhận (REQ-TL-ECO-02) + xác nhận `T_grace` (BA US-116 AC2; đề xuất = `T_cancel` = 25 phút), `lastOrderMinutes`, `ε` tầng B ở chế độ S (REQ-TL-ECO-01) | P0 |
| E-9 | 18.7.1 | Xác nhận bằng văn bản đã **chốt** ranh giới buổi và quy tắc `dayIndex` (ngày kế toán theo lịch) để BA bỏ nhãn `[CHỜ ECONOMIST]` ở BR-058/059 | P0 |
| E-10 | 18.6 (2181), 18.7 (2306) | Chuyển câu hỏi mở (a), (c), (d) thành tham chiếu O-1/O-2/O-3/O-5 của `06` §5, gắn nhãn `[CHỜ CHỦ DỰ ÁN]`; **không tự chốt** | P1 |
| E-11 | Đầu §18 | Thêm 1 dòng: "Số DEC theo `06` §1; DEC-110..114 và DEC-120..122 giữ nguyên" | P1 |
| E-12 | 18.4 INC-04 vs `02` §30.6.3 | Xác nhận trần Giảng viên (đang dạy ≤ 1, hoạt động ≤ 2, giãn cách ≥ 1 tuần game) không làm méo phân phối kinh tế; nêu cách Teaching Director chỉ đổi *thứ tự hiển thị* (I-5) | P2 |

### 6.2. Giảng viên — `docs/phase1/02_learning_design_spec.md`

| # | Mục (dòng v0.8) | Sửa gì | Ưu tiên |
| :-- | :--- | :--- | :-: |
| L-1 | **30.4.1** (3939–3952) | Cột Mã `INC-L01..L08` → mã canonical `INC-01..08` (Mục 2.3), **sắp lại hàng theo mã mới**, giữ một lần "(≙ INC-Lxx)"; thêm cột **"LO đã duyệt (Có/Không)"** — ghi **Có** cho INC-01/LO-85 ngay (BR-049, loader của Tech Lead ép `enabled=false` nếu thiếu) và trạng thái các INC còn lại | P0 |
| L-2 | Mọi chỗ `INC-L0x` khác: 25, 3926–3931, 3933, 3939, 3958–3962, 4015, 4041, 4059–4063, 4073, 4075, 4083, 4085, 4097, 4101–4102, 4166 | Đổi sang mã canonical (bảng 2.3). Ví dụ SA-30e (4097): "INC-L04/INC-L05" → "INC-04/INC-05"; T-30B (4085): "INC-L02" → "INC-03" | P0 |
| L-3 | Bậc `S0..S5` → **`U0..U5`**: dòng 3933 (LO-92 "bậc S5"), 3945–3952 (cột Bậc), 4015 (KN-53 "bậc S5"), 4048 (30.6.4 "S0–S1 … S2+"), 4058–4063 (30.7.1), 4102 (30.9, bullet BA), 4168 (§31 mục #37) | **Chỉ trong §30–§31**; các `S1`… ở dòng 23, 393–432 (nghĩa khác) giữ nguyên | P0 |
| L-4 | 30.7.1 bậc U2 | Ghi rõ **INC-02 trước, INC-03 sau**, cách ≥ 1 tuần game (VS2 rồi VS3) | P1 |
| L-5 | 30.4.2 | Thêm 2 dòng loại: "Thanh tra đến" (Designer V08, câu 4 không đạt) và ghi trạng thái INC-09 (chấp nhận làm biến thể KN-51 hay loại — I-4) | P1 |
| L-6 | 30.6.3 "Incident Teaching Director" | Nêu **mức tối thiểu cho VS1**: chỉ INC-01 nên Director = no-op; từ VS2 mới chọn thứ tự/thời điểm. Xác nhận **thẻ sự cố "pull"**: thẻ chỉ tên + biểu tượng + đếm ngược; số tác động hiện khi chạm (2.5) | P0 |
| L-7 | 30.9 (telemetry) | Đánh dấu **tối thiểu cho VS1**: `incident.started`, `incident.resolved`, `lever.changed`, `speed.changed`; phần còn lại VS2+ | P1 |
| L-8 | 30.5 KN-52 (c) | Chờ trả lời E-5 rồi sửa công thức/lời; nếu Economist giữ đối xứng, bỏ chữ "giảm nhanh hơn phục hồi" | P2 |
| L-9 | 30.9 BA bullet | Đánh dấu "ánh xạ mã INC-L sang mã chính thức" **đã xong** (`06` §2.3); ý kiến về O-4 (replay ngắn lên VS3) | P1 |

### 6.3. Tech Lead — `docs/phase1/04_technical_architecture_spec.md` (và code ở bước nêu)

| # | Mục (dòng v0.11) | Sửa gì | Ưu tiên |
| :-- | :--- | :--- | :-: |
| T-1 | Toàn file (Mục 1.3) | Đổi DEC-120..132 → DEC-130..142 (59 chỗ); sửa 2 câu giải thích dòng 25, 3611 | P0 |
| T-2 | **20.13** (4442–4475), bảng event 20.8 (4111–4141 cột bước), 20.0 DEC-140, 20.12 B1 (4354), 4440, 4086, 3609, 18 | Đổi `S1..S11` → **`VS1.1..VS4.1`** theo Mục 3.2 (thay **S10, S11 trước** rồi S1..S9; chỉ trong §20); cột "BA-lát cắt" và mọi `BA-S1..S5` → `VS1..VS5` (dòng 18, 3609, 3981, 4086, 4354, 4444, 4451–4458); tiêu đề "S1…S11" → "VS1.1…VS4.1". Nhãn `B1..B5` của §20.12 **giữ** | P0 |
| T-3 | **20.7** (4059–4088), event table (4123 `PaymentFailedExit … INC-05`), 4357, 4364, 4452, 4497, 4503, 36, 3733, 3737 | Mã sự cố sang canonical: `PaymentFailedExit` ↔ **INC-03**; bỏ khối "Lệch đánh số" (4088) thay bằng con trỏ `06` §2.3; REQ-TL-INC-01 → **đóng**; trong JSON thay `ecoRef`/`baRef` bằng `legacyRefs`, **thêm `unlockTier` (U1..U5), `moscow`, `vs`, `approvedLoIds` theo Mục 2.2** | P0 |
| T-4 | 20.7 dòng 4086 + bước S5→**VS1.5** | Sửa câu "Lát cắt (BA-S1): chỉ `INC-04`": **VS1 nghiệm thu bằng INC-01 (phát hiện mẫu)**; INC-04 vẫn code nhưng là **fault injector** (`enabled=false` ở bản phát hành VS1) — Mục 2.5 | P0 |
| T-5 | **20.12** B1–B4 | Cập nhật theo Mục 4.2–4.3: trần Sim 128/96 → 256/192 theo VS; trần vẽ 30/60/60/100-có-điều-kiện; Camera Quán 90/70k; Phố 120/120k (VS1 60/60k); mobile đo-không-cổng đến VS5; tải ≤ 2 MB + Three; **giữ** các số băng thông/CPU/snapshot | P0 |
| T-6 | **VS1.7** (cũ S7) | Thêm vào tiêu chí: enum `AccountCode` thêm **3341, 6423** (bắt buộc VS1) + 6429, 3311 (không chặn VS1) + `PostFnbLoss`/`PostOperatingExpense`; test mỗi bút toán mới ΣNợ = ΣCó | P0 (ghi nhận), code ở VS1.7 |
| T-7 | **VS1.2** (cũ S2) + 20.11 | `NavGraph`: đoạn mô phỏng **200 m**, ghi riêng "cửa sổ trình diễn 60 m" trong `sample.street.json`; `n_street` = số quán mô phỏng (DEC-148) | P0 |
| T-8 | 20.8 `TickSummary` | Giữ tên **`ambientMilli`** (Designer đổi theo); thêm **khách nền không click được** (US-101, REQ-TL-BA-02 — chấp nhận) | P1 |
| T-9 | 20.9 / 20.8.6 (Resume) | Xác nhận BR-052 `N = 30 tick`, retention stream 1 ngày game, và (nếu O-4 giữ mặc định) bộ đệm "xem lại 60 giây" ở VS3 | P1 |
| T-10 | 20.14 REQ-TL-* | Đóng: REQ-TL-BA-01 (chấp nhận, `03` đã sửa), REQ-TL-BA-02, REQ-TL-INC-01; chuyển REQ-TL-ECO-04 thành tham chiếu Economist 18.7 (ranh giới/persona/`activePeriods`/`lastOrder` đã trả lời; còn `T_grace`) | P1 |
| T-11 | `FnbFormatProfile` (VS1.3) | Thêm trường `PaymentTiming` (`AtPickup`/`AfterDwell`) theo O-6 (Economist cung cấp giá trị) | P1 |
| T-12 | `src/CapitalPulse.Web/styles.css` (VS1.4) | Đổi giá trị 4 biến màu sang 4 token theo O-7 (nếu chủ dự án đồng ý mặc định) | P1 |
| T-13 | Telemetry | Event tối thiểu VS1 theo L-7 (`incident.started/resolved`, `lever.changed`, `speed.changed`) | P1 |

### 6.4. Designer 3D — `docs/phase2/02_pho_song_dong_visual_spec.md`

| # | Mục (dòng v1.0) | Sửa gì | Ưu tiên |
| :-- | :--- | :--- | :-: |
| D-1 | **§5** (366–389) | `INC-V01..V08` → canonical (Mục 2.3): V01→INC-01, V02→INC-02, V04→**INC-03**, V03→**INC-04**, V05→INC-05, V06→**INC-06**, V07→**INC-07** (gộp; thêm nhìn thấy "điểm sao tụt dần + khách vào cửa thưa dần vài ngày sau"). **Bỏ V08 Thanh tra** (chuyển vào ghi chú "ý tưởng loại"). **Thêm INC-08** (biển khuyến mãi bên cạnh; khách dừng nhìn rồi rẽ — hoạt ảnh "balk trước cửa", U5/VS5) và INC-09 (tùy chọn, `enabled=false`). Thêm cột **"Dấu vết dự báo"** (Giảng viên `02` §30.4.1) cho từng INC | P0 (INC-01), P2 (còn lại) |
| D-2 | §5 quy tắc chung | Đối chiếu trần biểu tượng L1 (≤ 4/quán, ≤ 6/phố; 1 biểu tượng/khách), Focus Mode, 4 công tắc lớp (Giảng viên §30.6) và thẻ sự cố "pull" (2.5) | P1 |
| D-3 | **Phạm vi (dòng 12), A1 (29), §6.2 (407–423)** | Đổi theo Mục 4.2: trần vẽ theo VS (30 → 60 → 100 có điều kiện); "1 quán người chơi + 3–4 quán NPC" → **3 quán mô phỏng + A3/A12 chỉ ambient**; ngân sách Phố 120/120k (VS1 60/60k), Quán 90/70k thành **cổng**; mobile đo-không-chặn | P0 |
| D-4 | §1.2 (63–75) | Ghi rõ 60 m là **cửa sổ trình diễn** trong đoạn mô phỏng 200 m; mô tả mép vào/ra (ngõ A11, đầu phố) để khách xuất hiện không "pop-in" (DEC-148) | P1 |
| D-5 | **8A.1** (643) | "Đêm khuya 23:00–04:59" → **22:00–04:59** (nhãn phụ của Economist DEC-120: Tối sớm 18:00–21:59 = 24 phút thực; Đêm khuya = 42 phút thực). Khóa ánh sáng K10 (23:00) giữ vì ánh sáng không phụ thuộc nhãn | P1 |
| D-6 | **8A.5** (712, 715), **8A.6** (725, 727) | Giờ mở theo Economist 18.7.3: Lẩu **11:00–23:00** (không "đóng đến chiều/mở 17:00"), Phở 06:00–14:00 (đóng chiều–tối), Cà phê 06:00–22:00, Ăn vặt 10:00–22:00 (vỉa hè 14:00–22:00), Cơm 10:00–21:00. Sửa ví dụ DEC-116 theo (ví dụ: ăn vặt vỉa hè mở 14:00) | P1 |
| D-7 | 8A.5 (702), §9 #9 (796) | `streetDensity ∈ [0,1]` → **`ambientMilli`** (0..1000) | P1 |
| D-8 | **§9** (784–797) | Đóng/cập nhật: #1 → `06` §2; #2 → O-6 (đã trả lời bằng `AtPickup`/`AfterDwell`); #3 → Tech Lead §20.10 (server phát ý định + lịch) **đã chốt**; #4 → DEC-142 (khách `PassBy` là intent agent; ambient là cosmetic client) **đã chốt**; #5 → `06` §4; #6 → O-7; #9, #10 → đã trả lời (Tech Lead `GameClock` + `ambientMilli` + `isOpen`; Economist 18.7) | P1 |
| D-9 | §0.2 A5/§0.3 | Giữ 4 token; xác nhận O-7 (nếu chủ dự án đổi mặc định) | P1 |

### 6.5. Senior BA — `docs/phase1/03_functional_spec_backlog.md` (và tài liệu này)

**Đã làm ở v1.10.2 (lượt này):** bump phiên bản + changelog; Decision Log (sửa ghi chú DEC-110..114; ghi nhận DEC-120..122, DEC-130..142; thêm DEC-143..150); BR-051 viết lại; BR-052 và US-111 AC2 `N = 30`; US-112 AC1/AC4; đổi toàn bộ mã INC theo Mục 2 (Mục 4.27.3 dựng lại 9 hàng, US-102/103/105, Mục 7.6, Mục 11 VS1–VS5, changelog v1.10); đổi bậc `S0..S5` → `U0..U5`; Mục 11 thêm bảng bước kỹ thuật VS1.1..VS4.1 và sửa kịch bản VS1 (Beverage, INC-01 ở giờ cao điểm thật); US-102 AC1 thẻ sự cố "pull"; US-113 AC4 làm rõ Tối qua nửa đêm.

**Còn lại của BA:**

| # | Việc | Ưu tiên |
| :-- | :--- | :-: |
| B-1 | Điền các ô `[CHỜ ECONOMIST]` của story VS1 (US-099, 100, 102, 103, 106, 107, 108, 109, 112, 113, 114, 115, 117) bằng số đã có ở `01`: `ε` (T5 18.5.4), `θ_balk` = 0,20, `L_tol` = 4, `T_pat` = 7 phút, `T_cancel` = 25; sau E-4, E-8, E-9: `responseWindowTicks`, `T_grace`, bỏ nhãn CHỜ ở BR-058/059 | P0 |
| B-2 | US-101: thêm AC "khách nền cosmetic không click được (tooltip 'không có ý định mua')" (REQ-TL-BA-02, đã chấp nhận) | P1 |
| B-3 | US-116/US-113: thêm AC ca nhân viên theo thứ trong tuần (REQ-TL-BA-03) | P2 (VS2/VS3) |
| B-4 | Mục 4.27.3: thêm cột "LO đã duyệt" sau khi Giảng viên làm L-1 | P0 |
| B-5 | Mục 10 (Traceability): thêm cột INC canonical ↔ LO ↔ US ↔ TC | P1 |
| B-6 | Mục 14.3: đưa O-1..O-11 vào "Câu hỏi mở" kèm mặc định | P1 |
| B-7 | Mục 9.1 (Definition of Ready): thêm điều kiện "story thuộc lát cắt đang code không còn `[CHỜ …]`" | P0 |
| B-8 | E-36: AC chip im lặng của Thẻ Phân bổ Bếp khi người chơi đã tự xác nhận (Giảng viên §30.9) | P2 |
| B-9 | Nhắc Điều phối viên thêm dòng `06_doi_chieu_pho_song_dong.md` vào `docs/00_dieu_le_doi_ngu.md` Mục 7 (tài liệu của Điều phối viên, BA không sửa) | P1 |

### 6.6. Tester (thông tin)

**Đã có:** `07_test_plan_vs1.md` (v1.0, 2026-11-23; B-1, B-2, B-6, B-7 của BA đã xong ở `03` v1.10.3). Tester nhận Test Plan khung VS1 trước khi VS1.3 bàn giao: T0–T9 (Economist 18.5.4/18.7.6), A-1..A-6 (Tech Lead 20.13 VS1.6), BR-047..056, kiểm đồng hồ máy bị chỉnh (VS1.4/VS1.8). Test case dùng mã INC canonical.

### 6.7. Việc phát sinh ở v1.2 (Phụ lục C — tình huống ngẫu nhiên; đổi mã DEC)

| # | Vai trò | Việc | Ưu tiên |
| :-- | :-- | :-- | :-: |
| E-13 | Economist (`01`) | **Đổi mã DEC-123..127 → 168..172** (7 chỗ, §1.5) + changelog v0.10.6; đổi "BR-066.." → "BR-064..066" ở 18.11.8 | **P0** (trước khi Tech Lead/Tester trích `01` §18.11) |
| E-14 | Economist | **O-14:** mô phỏng cấu hình lưới ngày cao điểm + cắt cứng `N ∈ [6;11]` (A@21/30, cả hai @30) để chủ dự án/BA có số; **ghi nhận VS3: `N` theo mặt bằng/Region, không rút ngẫu nhiên** | P1 (trước VS1.7) |
| E-15 | Economist | **O-15/O-19:** mô phỏng tuần đầu với `OnboardingSoftDays=3` (A@21, B@30, khoảng cách ngày cao điểm lớn nhất) và `NewCompanyAnchor` (A@14); **dòng tiền 7 ngày đầu** của người chơi "không làm gì" ở ν = 0,555 | P2 (sau playtest) |
| E-16 | Economist | **O-18:** ρ/c cho c = 2, 3 (ngưỡng lợi ích `ADD_STAFF` theo c) | P2 (trước VS3) |
| E-17 | Economist | Xác nhận **độ nhạy của biên mỏng**: B@30 đo 15,6% so với ngưỡng 16% (≈ 0,4 điểm %); cho biết dao động giữa hai tập `companyId` khác nhau, và tham số nào chỉnh khi đỏ (xác suất ngày đông vừa 25%) | P1 |
| E-18 | Economist | Ghi vào `01` §18.10.4/§18.11.3 rằng **ngưỡng lớp L/M/H (0,70/0,80) là chuẩn chung** (DEC-177) | P1 |
| L-10 | Giảng viên (`02`) | (1) Rubric LO-85 theo **lớp** (thuê ở H, không thuê ở L); (2) **danh mục tên sự kiện** cho ngày cao điểm/đông vừa (BR-066), kèm quyết định có hiển thị lịch trước nhiều ngày không (mặc định: **không**, Could); (3) dạy L trước hay H trước ở U1–U2; (4) **thiết kế "bản tóm tắt sự cố ngày vắng mặt" cho online** nếu chủ dự án chọn O-20(ii); (5) xác nhận định nghĩa "đã thấy" (US-124 AC7); (6) O-13(b) (tập lái tự tạm dừng) và ý kiến về US-125 | P1 |
| T-14 | Tech Lead (`04`, code) | (1) `ScenarioGenerator` + `ScenarioDrawn` + test T-S1..T-S8 ở **VS1.7** (US-123); (2) đổi `LoadBand` **High ≥ 90% → ≥ 80%** (DEC-177, §20.4B + `LessonCoverage.cs`; đổi nhãn `MetShouldAddLesson` tương ứng; test cập nhật); (3) telemetry phủ A/B + "đã thấy" ở **VS1.8** (US-124 AC7); (4) tập `companyId` cố định cho test phủ; (5) **đo** trần vẽ 30 ở ngày cao điểm (ρ tới 1,0–1,3, hàng ≥ 6–9 người; tổng đồng thời `[CẦN ĐO]`); (6) `ScenarioPreview` chỉ phía server (BR-066); (7) đánh giá chi phí "tua nhanh" (US-125, VS2) — Sim chạy không dựng hình, mục tiêu ≤ 10 giây thực/ngày game `[GIA DINH]` | P1 (VS1.7) |
| D-10 | Designer (`phase2/02`) | **Ngày cao điểm cần dấu hiệu thị giác** (biển/đám đông sự kiện) + tên sự kiện trên HUD từ 05:00; hàng ≥ 6–9 người xuất hiện tự nhiên ở lớp H — không ép fixture; không hiển thị ρ/số dự kiến (BR-066) | P2 (VS2/VS3) |
| TS-1 | Tester (`07`) | Thêm TC-123-01/02, TC-124-01/02, TC-125-01 (`03` Mục 10) và T-S1..T-S8 của Economist; phân biệt dung sai **có điều kiện** (engine) và **không điều kiện** (bộ sinh); đo phủ dùng tập id cố định; golden chế độ D không đổi hash | P1 (BA cập nhật `07` §4) |
| B-10 | BA | Cập nhật `07` §4 (kế hoạch kiểm thử) theo US-123..125; cập nhật Mục 14.3 khi chủ dự án trả lời O-16/O-20 | P1 |
| C-1 | Điều phối viên | Cập nhật `docs/00_context_pack.md` mục 2–4 (phiên bản `03` v1.10.6, `06` v1.2; DEC-123 = Giảng viên, DEC-168..172 = Economist; O-13(a) đóng, O-14..O-20) | P0 |

### 6.8. Việc phát sinh ở v1.3 (INFO-1..5 của `src/TEST_REPORT_VS1_5B.md`)

| # | Vai trò | Việc | Ưu tiên |
| :-- | :-- | :-- | :-: |
| ~~E-19~~ **ĐÓNG (v1.4)** | Economist (`01`) | *Đã xong ở `01` v0.10.6 C-80..C-82: xác nhận DEC-178 và DEC-179, sửa chữ T19(a) theo DEC-180, thêm T19(f); khớp engine, 0 đổi hash.* Nội dung gốc: **Xác nhận hoặc bác DEC-178** (hòa ở tick đóng cửa ⇒ Player/Auto) và **DEC-179** (cửa sổ `W_10` đóng `0 ≤ T−s ≤ 600`); ghi một câu vào §18.10.3 mục 3 và định nghĩa `W_10`. **Sửa chữ T19(a)** trong bảng §18.10.3 thành "`τ_resolve ≥ τ_min`" (DEC-180, không đổi luật). Nếu bác: nêu phương án, BA mở việc Tech Lead (đổi thứ tự xét/toán tử, `rulesetVersion` mới, golden sinh lại) | **P1** (trước VS1.7) |
| ~~E-20~~ **ĐÓNG (v1.4)** | Economist ↔ Tech Lead | *Đã xong ở `01` v0.10.6 C-83 (§18.11.5): **một** công thức = bản code `ScenarioSeed.Derive` (4 lần `Mix`, miền "SCEN", khóa tick); bản `Derive(worldSeed ⊕ "COMPANY1", …)` bị bỏ; cấm gieo lại bằng `ForMoment` khi tải lại/kết nối lại; vector ghim đã ghi vào `07` T-S1 (v1.3). Việc code còn lại chuyển T-16 (§6.9).* Nội dung gốc: **INFO-4:** thống nhất công thức `S_c` (`01` §18.11.5: `Derive(worldSeed ⊕ "COMPANY1", companyId)`, khóa `dayIndex`) với code `ScenarioSeed` (`04` §20.4B: 4 lần `Mix`, miền `"SCEN"`, khóa tick); một bên sửa tài liệu/code; BA chỉ yêu cầu **một** công thức và T-S1 khóa vector cố định theo công thức đó | **P1** (trước VS1.8; chặn khóa vector T-S1) |
| L-11 | Giảng viên (`02`) | Trả lời §2.6 câu (1) và (3): tên hiển thị INC-01 (mặc định BA: "Khách bỏ về") và có thể hiện "đang dịu dần" không | P1 (trước VS1.8) |
| D-11 | Designer (`phase2/02`) | Trả lời §2.6 câu (1) và (2): tên vừa thẻ ở DPI thật + dấu hiệu "khách bỏ đi" khi hàng trống (cùng cửa sổ 600 s) | P1 (trước VS1.8) |
| T-15 | Tech Lead | (1) BUG-022 (lệnh ở tick hết cửa sổ phải bị từ chối kèm lý do) **trước VS1.7**; (2) thêm unit test biên TC-INC-13 và ca hòa TC-INC-12 vào `StreetIncidentTests` (hành vi hiện tại đã đúng theo DEC-178/179 — test chỉ khóa lại); (3) T-S2 (I1–I7) chưa có trong code — làm cùng `ScenarioGenerator` ở VS1.7 | P1 |
| TS-2 | Tester (`07` v1.2) | Chạy TC-INC-12/13 (VS1.5B kiểm lại), T19 theo chữ mới; T-S1..T-S8, TC-123/124 khi điều kiện đầu vào `07` §4.2 đạt | P1 |

### 6.9. Việc phát sinh ở v1.4 (QA VS1.6 — `src/TEST_REPORT_VS1_6.md`, `src/HANDOFF_VS1_6.md`)

| # | Vai trò | Việc | Ưu tiên |
| :-- | :-- | :-- | :-: |
| E-21 | Economist (`01`) | **BUG-025 (mục chờ, Economist quyết song song):** luật kiểm ngân sách khách khi giá khóa tại `OrderPlaced` (ví dụ tái hiện: F2 hạt 130, công ty 960941, giá 10.000.000 ở tick 947 giữ 20 tick ⇒ 3 đơn 10 triệu, doanh thu 31.350.000 thay vì 1.750.000). BA chỉ yêu cầu: luật viết thành bất đẳng thức kiểm được tại `OrderPlaced` + 1 ví dụ số, để BA viết AC và Tester viết TC. **Chặn mở đòn bẩy giá cho người chơi (VS1.7)** | **P0** (trước VS1.7) |
| E-22 | Economist | (1) Xác nhận `StorefrontCostSheet.BeverageFixture` (c_ing 16.000; c_pack takeaway 4.000 vs 2.000 ở ví dụ §4.2; ψ 650 bp) — bảng tay T4 của `07` phụ thuộc; (2) chế độ S: giữ quota hay chuyển `CounterRng` cho kênh/phương thức (đổi golden `inc01*`); (3) câu hỏi DEC-181: thuê thời vụ (L4) áp ở `t_close − 1` vẫn trả đủ ca 4 giờ — có cắt theo giờ đóng cửa không | P1 |
| T-16 | Tech Lead (code, `04`) | (1) **BUG-027** theo DEC-181: `t_deadline = min(IncWindowEndTick, t_close)` trong `EnqueueResponse`, mã `WindowClosed`; test TC-INC-14; (2) **BUG-028** theo DEC-182: đếm ngược thẻ `N(v) = t_deadline − 1 − v` (client hoặc trường `deadlineTick` trong payload thẻ), test TC-INC-15 — **không** đổi Sim/golden; (3) `LeverChanged` cho đổi giá (DEC-183) + cấp mã sự kiện ở §20.8.2; (4) T5 ở VS1.7 (DEC-184); (5) `DeriveRegion` miền "REGN" + sửa comment `ForMoment` (chỉ test) theo `01` §18.11.5 — khớp vector $L_r$ của T-S1; (6) BUG-026 (cách sửa do Tech Lead chọn) trước flush sống VS1.8; BUG-029/030 cùng VS1.7 | P0 (1)(2) trước L4 VS1.7; còn lại P1 |
| TS-3 | Tester (`07` v1.3) | Chạy TC-INC-10 theo hợp đồng mới, TC-INC-14/15 sau khi T-16 xong; T3 theo điểm đo DEC-185; T4 theo bảng tay `07` §3.2; T-S1 khóa vector ghim | P1 |
| C-2 | Điều phối viên | `docs/00_context_pack.md`: `03` v1.10.8, `06` v1.4, `07` v1.3; DEC trống tiếp theo **186**; E-19/E-20 đóng | P0 |

---

## 7. Tiêu chí sẵn sàng code VS1 (đo được)

VS1 = VS1.1..VS1.8. "Sẵn sàng" = **tất cả 14 mục dưới đây đều đạt**, kiểm trước khi Tech Lead bắt đầu VS1.1. Mục 1–4 kiểm bằng lệnh, lấy kết quả dán vào biên bản.

| # | Điều kiện | Cách kiểm (đo được) | Chủ |
| :-- | :--- | :--- | :-- |
| 1 | **DEC không trùng:** trong `04` không còn `DEC-120..122` nào ngoài `Eco-DEC-…`; đủ 13 mã `DEC-130..142` | `grep -P "(?<!Eco-)DEC-12[0-2]" 04_*.md` = **0** dòng; `grep -oP "DEC-1(3\d\|4[0-2])" 04_*.md \| sort -u \| wc -l` = **13**; `01` chỉ có `DEC-110..114`, `120..122` | Tech Lead |
| 2 | **Một bộ mã sự cố:** không còn mã cũ trong `01`, `03`, `04`, `phase2/02` | `grep -rnP "INC-L0\|INC-V0\|BA-S[1-5]" 01_* 03_* 04_* ../phase2/02_*` = **0**; trong `02` mỗi `INC-Lxx` xuất hiện **≤ 1 lần** (chỉ ở bảng ánh xạ §30.4.1) | Tất cả |
| 3 | **Một bộ tên lát cắt/bậc:** `04` không còn tên bước `S1..S11`; `02` không còn bậc `S0..S5` | `grep -nP "\bS(1[01]\|[1-9])\b" 04_*.md` trong §20 = **0**; `grep -nP "\bS[0-5]\b" 02_*.md` trong §30–§31 = **0** | Tech Lead, Giảng viên |
| 4 | **BR-051/052 khớp Mục 4:** số trần Sim/vẽ/delta trong `03`, `04` §20.12, `phase2/02` §6 giống bảng 4.2 | Đối chiếu 4 ô: Sim 128/96, vẽ 30, Phố 60 draw/60k tri, `N = 30` — **cả ba tài liệu cùng số** | BA, Tech Lead, Designer |
| 5 | **INC-01 được duyệt:** cột "LO đã duyệt" = Có cho INC-01 (LO-85) | Đọc `02` §30.4.1; `approvedLoIds = ["LO-85"]` có trong JSON mẫu của Tech Lead | Giảng viên, Tech Lead |
| 6 | **INC-01 có thời hạn phản ứng:** `responseWindowTicks` và `DefaultResponse` điền ở `01` 18.4 (hoặc BA ký đề xuất 30 tick / "không làm gì") | Có số trong `01`; BR-053 không còn `[CHỜ ECONOMIST]` cho INC-01 | Economist |
| 7 | **Bảng số fixture VS1 được ký:** `Beverage` @ Khu ĐH, thứ Tư (`d` = 0,98), `s` = 1, `ω` = 1, 1 quán, 1 nhân viên quầy: `t_prep`, `c_kitchen`, `t_s`, `T_pat`, `θ_balk`, `L_tol`, `T_cancel`, `FitMilli[24]`, `μ_m`, `PaymentTiming` | 1 bảng trong `01` (E-8); Tester tính tay lại **≥ 3 ví dụ số của Economist** khớp: `Λ_tick` = 0,905 (18.1.2), `Pr_MNL` = 23,7% (2.7), `Pr(balk)` = 15% khi `L_q` = 7 (3.3) | Economist, Tester |
| 8 | **Story VS1 không còn ô chờ:** 0 chuỗi `[CHỜ ECONOMIST]`/`[CHỜ GIẢNG VIÊN]` trong US-099, 100, 102, 103, 106, 107, 108, 109, 112, 113, 114, 115, 117 | `awk` đếm chuỗi trong khối 4.27.2 theo từng US = **0** (BA sau B-1; LO điền theo L-1) | BA |
| 9 | **Ledger:** spec §6.1 có đủ 3341, 6423 (đã kiểm ✔) và kế hoạch VS1.7 ghi rõ thêm enum + `PostFnbLoss`/`PostOperatingExpense` | `04` VS1.7 có dòng tiêu chí (T-6); `grep -n "3341\|6423" src/CapitalPulse.Sim/Domain/Ledger/AccountCode.cs` **hiện = 0** (đúng kỳ vọng, việc code) | Tech Lead |
| 10 | **Hình học khớp:** `sample.street.json` kế hoạch có đoạn mô phỏng 200 m + cửa sổ trình diễn 60 m; `n_street` = số quán mô phỏng | Mô tả trong `04` VS1.2 (T-7) và `phase2/02` §1.2 (D-4) | Tech Lead, Designer |
| 11 | **Designer có INC-01 hoàn chỉnh:** hiệu ứng + dấu vết dự báo (hàng chờ tăng, "nhìn đồng hồ") + 4 buổi + `ambientMilli` | `phase2/02` §5 hàng INC-01 đủ 3 cấp C1–C3 và cột "Dấu vết dự báo"; §8A không còn `streetDensity`, lẩu mở 11:00 | Designer |
| 12 | **Mặc định chủ dự án có hiệu lực:** mỗi O-1..O-11 có mặc định ghi trong `03` Mục 14.3; chưa có điểm nào chặn VS1.1–VS1.3 | Đọc `06` §5 cột "Cần trả lời trước"; **O-7 phải có trả lời trước VS1.4, O-1 trước VS1.7** | BA, chủ dự án |
| 13 | **Baseline test xanh:** trước khi code, `dotnet test` toàn solution ghi lại số test và 0 lỗi (Tech Lead nêu 166/166 — xác nhận lại bằng số thật) | Biên bản chạy lệnh đính vào gói bàn giao VS1.1 | Tech Lead |
| 14 | **Quy trình sẵn:** Tester đã nhận Test Plan khung VS1 (Mục 6.6); BA có DoR cho story VS1 (Mục 9.1 đã thêm điều kiện B-7) | Có file/mục Test Plan; checklist DoR từng story đã tick | Tester, BA |

---

## 8. Decision Log của vòng đối chiếu (đã ghi vào `03` §13)

| DEC | Quyết định | Lý do |
| :-- | :--- | :--- |
| **DEC-143** | Bảng DEC thống nhất: 103–109 Brief, 110–114 và 120–122 Economist, 115–119 Phụ lục A, 123–129 dự phòng Giảng viên/Designer, **130–142 Tech Lead (đổi từ 120–132, +10)**, 143–150 BA, cấp mới qua BA | Hai vai trò dùng cùng số cho hai nghĩa (DEC-120..122) ⇒ truy vết sai; cách giữ ổn định nhất là chỉ đổi dải của người viết sau cùng (Tech Lead) |
| **DEC-144** | Danh mục sự cố canonical **INC-01..09** đánh số theo thứ tự mở khóa; điều kiện/hệ quả tiền theo Economist, phán quyết sư phạm theo Giảng viên; `AccountCode` chỉ trong §6.1; INC-09 `enabled=false`; V08 loại | Bốn bộ mã lệch nhau từ INC-03; đánh số theo bậc mở khóa vừa giữ số Economist cho 01–06 vừa làm 5 Must liền nhau |
| **DEC-145** | Tên: `VS1..VS5` (lát cắt), `VS1.1..VS4.1` (bước kỹ thuật), `U0..U5` (bậc mở khóa); cấm "S" đơn lẻ | "S" mang 3 nghĩa; `B1..B5` đã bị §20.12 dùng |
| **DEC-146** | Tách mục tiêu nội dung/trần Sim/trần vẽ; mỗi số một chủ; theo VS; **số ngặt hơn là cổng cho tới khi đo thật**; BR-051/052 sửa | Ngăn "chọn số" theo cảm tính (Điều lệ nguyên tắc 4); mở dần theo bằng chứng |
| **DEC-147** | Sự cố nghiệm thu VS1 = INC-01 (phái sinh); INC-04 chỉ là fault injector; fixture VS1 = `Beverage`; thẻ sự cố theo nguyên tắc "pull" | INC-01 rẻ nhất, đúng bậc U1, không cần ngẫu nhiên; kịch bản "đỉnh giờ trưa" sai so với `h(hour)`; Giảng viên cấm đẩy số ra trước khi người chơi chạm |
| **DEC-148** | Đoạn phố mô phỏng 200 m (Economist), cửa sổ trình diễn 60 m (Designer); `n_street` = số quán mô phỏng (VS3 = 3); trường mật độ nền = `ambientMilli` | 60 m < 1 tick đi bộ; ba tài liệu dùng ba chiều dài/số quán khác nhau |
| **DEC-149** | Buổi **Tối** vắt nửa đêm: đồng hồ HUD liền mạch, `day` tăng tại 00:00; báo cáo gộp theo `(dayIndex, period)` theo ngày kế toán lịch (Economist 18.7.1: 00:00–04:59 thuộc "Tối" của chính ngày lịch đó) | US-113 AC4 ("không tách 2 ngày trên HUD") dễ bị hiểu ngược với 18.7.1; hai quy tắc áp cho hai lớp khác nhau (hiển thị vs kế toán) |
| **DEC-150** | Mặc định của O-1..O-11 (Mục 5) có hiệu lực cho tới khi chủ dự án quyết; BA không chặn Tech Lead chờ | Điều lệ Mục 5 nguyên tắc 5: ảnh hưởng tầm nhìn/ngân sách thì chủ dự án quyết, nhưng tiến độ không được đứng |

### 8.1. Bổ sung v1.1 (2026-11-25)

| DEC | Quyết định | Lý do |
| :-- | :--- | :--- |
| **DEC-161** | Luật kết thúc INC-01 = R12 của Economist (`01` §18.10.3): 10 phút liên tiếp không lượt bỏ + sàn `start+30` (hoặc `k+10` sau `ADD_STAFF`); `Expired` chỉ khi đóng cửa; bỏ "hàng < `L_tol`"; oracle tần suất F1 ≈ 40% (Tư) / ≈ 74% (Sáu) | BUG-016: luật cũ đo số người đứng, 95–98% sự cố chỉ sống 10 tick = 1 phút thực; luật mới đo chính khách bỏ về |
| **DEC-162** | Tập lái tự tạm dừng khi có `IncidentStarted` (tắt được; online không có); mặc định BA, chờ O-13 | 30 tick = 30 s thực ở 1x, không đủ đọc/chạm/so lựa chọn; pause không đổi hash |
| **DEC-163** | F1 = nghiệm thu cơ chế + phản chứng "không nên thuê" (thứ Tư); F2 = replay dạy học/playtest LO-85; F3 = chỉ trình diễn; đề xuất, chờ O-13 | Đòn bẩy `ADD_STAFF` chỉ có lời khi ρ_đỉnh ≳ 0,8 (`01` §18.10.4) |

### 8.1b. Bổ sung v1.2 (2026-11-25) — đã ghi vào `03` §13 (v1.10.6)

| DEC | Quyết định | Lý do |
| :-- | :--- | :--- |
| **DEC-173** | Phủ bài học: A = ≥ 1 ngày lớp H (ρ ≥ 0,80) có INC-01; B = ≥ 1 ngày lớp L (ρ < 0,70) có INC-01. Nghiệm thu (c = 1, "xảy ra", tập `companyId` cố định): chưa A ≤ 4% @21, ≤ 1% @30; cả hai ≥ 83% @30; chưa B ≤ 16% @30, ≤ 7% @45; mọi cửa sổ 23 ngày có ≥ 1 ngày cao điểm; không ngưỡng cho cửa sổ ≤ 14 ngày | Số đo Economist 96,9/99,4/83,8/15,6/6,5%; B nới có chủ ý vì là tình huống đối chiếu; biên B@30 mỏng ⇒ không nới khi đỏ, báo Economist |
| **DEC-174** | Tua nhanh tới điều đáng chú ý kế tiếp: chỉ tập lái, Should, VS2; dừng ở mọi sự cố/sự kiện có tên/tiền âm; không lộ lịch; online không tua | 21 ngày game = 8,4 giờ (tập lái 1x) / ≈ 50 giờ thực trôi qua (online); tua giữ hash, giữ "đã thấy" = "xảy ra" ở tập lái |
| **DEC-175** | Mặc định O-14..O-19 có hiệu lực; chỉ O-16, O-20 cần chủ dự án | Tiến độ không đứng; số liệu thuộc chuyên gia |
| **DEC-176** | Thay DEC-163: F1/F2/F3 là điểm mẫu của phân phối (F1 oracle cơ chế chế độ D; F2 minh họa bằng hạt giống chọn ngày ρ ≈ 0,94; F3 trình diễn); không gán cho người chơi; O-13 điểm 1 đóng | Chủ dự án đã quyết DEC-164 |
| **DEC-177** | Lớp tải L < 0,70 · M 0,70–<0,80 · H ≥ 0,80 theo Economist; Tech Lead `LoadBand` High 90% → 80% | Số ngưỡng lợi ích do Economist sở hữu; hai ngưỡng khác nhau làm số đo phủ không so được |

### 8.1c. Bổ sung v1.3 (2026-11-26) — đã ghi vào `03` §13 (v1.10.7)

| DEC | Quyết định | Lý do |
| :-- | :--- | :--- |
| **DEC-178** *(Economist xác nhận, `01` v0.10.6 C-80)* | Tại đầu tick τ xét điều kiện kết thúc tự nhiên của INC-01 trước; thỏa đúng tick đóng cửa ⇒ `resolution` = Player/Auto; `Expired` chỉ khi đóng cửa mà điều kiện tự nhiên chưa thỏa | Expired = "bị cắt khi hiện tượng còn diễn ra"; ghi công phản hồi của người chơi; khớp engine (0 đổi hash); 5/4.500 ngày |
| **DEC-179** *(Economist xác nhận, `01` v0.10.6 C-81)* | `W_10(τ)` đếm lượt bỏ có `0 ≤ T − s ≤ 600` s; một định nghĩa cho cờ, severity, kết thúc | Nghĩa chặt "10 phút liên tiếp"; khớp engine (`≤` ở cả hai hàm); chênh 25/4.500 ngày ≪ dung sai T20 |
| **DEC-180** | Sàn kết thúc viết là `τ_min` (= `start+30`, hoặc `k+10` khi đòn bẩy công suất áp dụng ở k, có thể sớm hơn `start+30`); sửa chữ T19(a) ở `07`, BR-053, US-102 AC6 | Đúng `01` §18.10.3 điều kiện 2 và T21 (trung vị 16 tick khi đòn bẩy ở tick 6); chỉ sửa chữ |

### 8.1d. Bổ sung v1.4 (2026-11-26) — đã ghi vào `03` §13 (v1.10.8)

| DEC | Quyết định | Lý do |
| :-- | :--- | :--- |
| **DEC-181** | Hạn chót phản hồi sự cố `t_deadline = min(start + responseWindowTicks, t_close)` tính theo **tick áp dụng** (`t_apply = v + 1`); `t_apply ≥ t_deadline` ⇒ từ chối ngay `WindowClosed` (6), không thêm mã mới (BUG-027) | Sau `t_close` sự cố chắc chắn kết thúc; lệnh nhận ở tick đóng cửa ghi `TempStaff` = 1 suốt 240 phút quán đóng ⇒ với L4 (VS1.7) người chơi trả tiền cho nhân viên không làm gì — dạy sai LO-85/88; một định nghĩa "cửa sổ" giữ đếm ngược đúng |
| **DEC-182** | "start+29" là tick áp dụng; sửa **đếm ngược** thẻ `N(v) = t_deadline − 1 − v`, `N ≤ 0` ⇒ "Hết thời gian phản hồi", nút vô hiệu; **không** nới cửa sổ (BUG-028) | Nới cửa sổ = đổi thứ tự xét đầu tick, dời quyết định Auto, đổi hash mọi golden sự cố, mở khe "kết thúc trước khi có `Decision`"; sửa đếm ngược chỉ là trình diễn (0 đổi Sim/hash), thẻ không nói dối (BR-047); mất 1/30 tick thời gian quyết định — không đổi bài học |
| **DEC-183** | Đổi giá phát `LeverChanged{storefrontId, lever=Price, menuVersion, oldMinor, newMinor, tick}` khi lệnh có hiệu lực; bị từ chối ⇒ không phát; cùng tick ⇒ 1 sự kiện; kênh owner; mã do Tech Lead cấp (§20.8.2); trước exit VS1.7 | US-107 AC2/AC3 cần mốc trước/sau (LO-91); replay phải giải thích được doanh thu đổi giữa ngày (BR-048); golden không đổi |
| **DEC-184** | Gộp sự kiện owner 101/111/140 (+130), `DayReconciliationService`, cờ "Lệch đối chiếu", A5, Δ_WIP của CLK-3 vào **VS1.8**; **T5 ở VS1.7** (cần cho T-S8). Cơ chế (Sim + `rulesetVersion` mới hay phương án B host) do Tech Lead chọn với điều kiện BR-048(b)/BR-050 và không `ClientDesync` giả | Phát vào log Sim đổi mọi golden và cần tách kênh — đúng phạm vi VS1.8; `DayReconciliationService` đọc Ledger nên chờ BUG-026; không mất điểm nhìn thấy nào trước VS1.8 |
| **DEC-185** | T3: kênh đếm trên `OrderPlaced`, phương thức trên `PaymentStarted`; D: lệch lũy kế ≤ 1 khách mỗi hạng mục cuối mỗi ngày; bảng chéo 6 ô chỉ báo cáo | Đo ở đúng điểm rút mới kiểm được bộ chia quota (Tester: ≤ 0,65 ở đúng điểm; 1,1 khi đo phương thức ở `OrderPlaced`) |

**Mục chờ (không phải quyết định BA):** BUG-025 — luật kiểm ngân sách khi giá khóa (Economist, E-21). BUG-026 — cách sửa bút toán nguyên tử (Tech Lead).

### 8.2. Changelog tài liệu

- **v1.4 (2026-11-26):** sau QA VS1.6 — §0 mục 11; §1.1/§1.4 thêm DEC-181..185, số trống tiếp theo **DEC-186**, bỏ nhãn "chờ Economist" của DEC-178/179; **§1.5 sửa tiêu chí grep** `01` (tiêu chí cũ "= 0 dòng" không thể đạt vì ghi chú đổi mã nhắc số cũ; tiêu chí mới đo được, BA đã chạy: đạt); §2.4 I-1 thêm hạn chót/đếm ngược; §6.8 **E-19, E-20 đóng**; **§6.9 mới** (E-21 BUG-025, E-22, T-16, TS-3, C-2); §8.1c bỏ nhãn chờ; **§8.1d mới**. Không đổi quyết định nào khác của v1.0–v1.3.
- **v1.3 (2026-11-26):** §1.1/§1.4 thêm DEC-178..180 (BA), số trống tiếp theo **DEC-181**; §2.4 I-1 ghi chú 3 chỗ chữ đã chốt; **§2.6 mới** — câu hỏi tên thẻ INC-01 khi hàng trống (INFO-5), đề xuất A "Khách bỏ về" (mặc định BA), B, C, D; **§6.8 mới** (E-19, E-20, L-11, D-11, T-15, TS-2); §8.1c. Không đổi quyết định nào khác của v1.0–v1.2.
- **v1.2 (2026-11-25):** §1.1 sửa dải 123 (đã dùng — Giảng viên), thêm 164–167, 168–172 (Economist, đổi mã), 173–177 (BA), 178+; **§1.4 mới** (bảng DEC thật sự đang dùng + va chạm DEC-123..127 và quy tắc giữ/đổi); **§1.5 mới** ("file – chỗ – đổi gì"); §5: O-13 điểm 1 đóng (hàng O-13(a)), thêm **O-14..O-20** + tóm tắt điểm chủ dự án; §6.7 mới (việc E-13..E-18, L-10, T-14, D-10, TS-1, B-10, C-1); §8.1b (DEC-173..177); §0 mục 9. Không đổi quyết định nào khác của v1.0/v1.1 (trừ DEC-163 bị DEC-176 thay).
- **v1.1 (2026-11-25):** I-1 (§2.4) viết lại theo luật mới; §2.5 thêm ghi chú luật INC-01/fixture; §5 thêm O-13; §1.1 xác nhận DEC-157..160 (Tech Lead) và cấp DEC-161..163; §8.1 ghi DEC mới. Không đổi quyết định nào khác của v1.0.
- **v1.0 (2026-11-20):** bản đầu.

---

*Hết tài liệu — `06_doi_chieu_pho_song_dong.md` v1.4 (xem Changelog §8.2). Tài liệu này không sửa `kich_ban_game.md`, không sửa code, không sửa tài liệu của vai trò khác; chỉ `03_functional_spec_backlog.md` (phần của BA) được sửa kèm theo (v1.10.2).*
