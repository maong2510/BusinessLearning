# 07 — TEST PLAN KHUNG CHO LÁT CẮT VS1 ("Phố sống động", 1 quán · ~10–15 khách · INC-01 · 1 camera)

| Trường | Giá trị |
| :--- | :--- |
| **Tài liệu** | Test Plan khung VS1 — BA giao cho Tester (việc 6.6/B-7 của `06_doi_chieu_pho_song_dong.md`) |
| **Phiên bản** | **v1.3** (2026-11-26: sau QA VS1.6 — TC-INC-10 theo hợp đồng `WindowClosed`/`IncidentEnded`; thêm TC-INC-14 (BUG-027, DEC-181), TC-INC-15 (BUG-028, DEC-182), TC-LEV-1 (`LeverChanged`, DEC-183); T3 ghi điểm đo (DEC-185), T4 bảng tay; T5 sang VS1.7, A5 sang VS1.8 (DEC-184); T-S1 khóa vector ghim `01` v0.10.6 §18.11.5; DEC-178/179 Economist đã xác nhận) · v1.2 (2026-11-26: chốt INFO-1..3 của `src/TEST_REPORT_VS1_5B.md` — T19(a) sửa chữ theo T21, điểm hòa tick đóng cửa, biên cửa sổ 600 s (DEC-178..180), thêm TC-INC-12/13; **§4.2 T-S1..T-S8** (bộ sinh tình huống, `01` §18.11.7) và **§4.3 TC-123..125** (US-123..125, Phụ lục C, `04` §20.4B); Ví dụ 6; exit VS1.7/VS1.8; ma trận US-123/124) · v1.1 (2026-11-25: oracle hàng đợi và INC-01 theo `01` v0.10.4 §18.9–§18.10 — sửa Ví dụ 4, T6/T15/T16, thêm T19–T22, INC-1/INC-4 sửa, INC-8..11 mới; fixture F1/F2/F3) · v1.0 (2026-11-23) |
| **Ngày** | 2026-11-23 (v1.0); 2026-11-25 (v1.1); 2026-11-26 (v1.2, v1.3) |
| **Chủ sở hữu** | Senior BA (khung, oracle, tiêu chí exit, DoR). **Tester** sở hữu Test Case chi tiết, dữ liệu kiểm thử và Test Summary Report; BA không tự chạy test (Điều lệ nguyên tắc 2) |
| **Căn cứ** | `03` v1.10.3 (Epic E-37, BR-047..059, Mục 11) · `01` v0.10.2 (§18.5 thang oracle, §18.7.6 T10–T12, **§18.8** dung sai và fixture) · `02` v0.8.1 (§30) · `04` v0.11 §20.5/§20.13 (bước VS1.1..VS1.8, A-1..A-6) · `phase2/02` v1.0 · `06` (DEC-143..150, trần BR-051) |
| **Phạm vi** | VS1 = bước kỹ thuật **VS1.1 … VS1.8** (`06` §3.2). VS2 trở đi: ngoài phạm vi (Mục 8) |
| **Thay đổi v1.1** | Căn cứ bổ sung: `01` v0.10.4 (§18.9–§18.10), `03` v1.10.5 (BR-053, US-102 AC6–7, US-103 AC4/4b/4c, DEC-161..163), `06` v1.1 (O-13), `src/TEST_REPORT_VS1_4_VS1_5.md` (BUG-016/017/018). **Tuyệt đối không dùng làm oracle:** 2,25 / 2,525 / 4,75 phút, 25,1%, "≈ 50% / > 95%", "kết thúc khi hàng < `L_tol`" (đều là số/luật cũ đã bị thay) |
| **Thay đổi v1.2** | Căn cứ bổ sung: `01` v0.10.5 (§18.10.3, §18.11), `03` v1.10.7 (US-123..125, BR-053/US-102 AC6 sửa, DEC-178..180), `04` §20.4B (`ScenarioSeed`, `LessonCoverage`), `06` v1.3 (§2.6 câu hỏi tên thẻ INC-01), `src/TEST_REPORT_VS1_5B.md` §10 (INFO-1..5). **Không dùng làm oracle:** chữ cũ của T19(a) "`τ_resolve ≥ t_start + 30` cho mọi sự cố" (sai khi có đòn bẩy — xem T19 mới) |
| **Thay đổi v1.3** | Căn cứ bổ sung: `01` v0.10.6 (C-80..C-84: DEC-178/179 xác nhận, T19(a)(f), một công thức hạt giống + vector ghim), `03` v1.10.8 (DEC-181..185, BR-053, US-103 AC4/AC4d/AC4e, US-107 AC2), `06` v1.4, `src/TEST_REPORT_VS1_6.md`, `src/HANDOFF_VS1_6.md`. **Không dùng làm oracle:** đếm ngược "`start + 30 − v`" (BUG-028); "lệnh áp ở tick đóng cửa được nhận" (BUG-027); đo phương thức thanh toán trên tập `OrderPlaced` |
| **Trạng thái** | Khung — Tester mở rộng thành Test Case; mọi chỗ `[GIA DINH: chủ]` là số tạm đã có chủ và mặc định, **không** chặn bắt đầu test |

---

## 1. Mục tiêu và nguyên tắc

1. **Chứng minh 3 điều** của VS1: (i) cảnh **không nói dối** — mọi con số thấy trong cảnh khớp sự kiện và Ledger (BR-047/048); (ii) mô phỏng **tất định và đúng kinh tế** — hội tụ về oracle của Economist trong dung sai tường minh; (iii) INC-01 **xảy ra đúng chỗ, có dấu vết dự báo, có phản ứng, có hệ quả tiền** (DEC-106, DEC-147).
2. **Số liệu thắng cảm tính** (Điều lệ nguyên tắc 4): mọi PASS/FAIL dựa trên oracle và dung sai ở Mục 3, không dựa trên "nhìn có vẻ đúng". Khi lệch, test **in phân rã Δ** (Economist 18.5.2) thay vì một con số.
3. **Tester độc lập:** không dùng số liệu mà chính Tech Lead sinh làm oracle duy nhất — oracle là công thức của Economist và 3 ví dụ tính tay ở Mục 4.
4. **Chế độ D** (error-diffusion, tất định) dùng cho oracle test; **chế độ S** (Poisson) dùng cho kỳ vọng/cân bằng (`01` 18.1.2; `04` §20.5).
5. **Một test, một nguyên nhân thất bại:** mỗi Test Case gắn đúng một `TC-VS1-…`, một oracle, một dung sai.

## 2. Môi trường và dữ liệu kiểm thử

### 2.1. Fixture VS1 (nguồn: `01` §18.8.7, đã ký xác nhận Economist)

| Tham số | Giá trị |
| :--- | :--- |
| Định dạng / thanh toán | `Beverage` (Quán nước/Cà phê) / `AtPickup` |
| Bối cảnh | Khu ĐH, **thứ Tư** (`d` = 0,98), `s` = 1, `ω` = 1 (nắng), `n_street` = 1, `N_region` ép = 4 ⇒ `φ` = 0,2, `I_street,day` = **360** `[GIA DINH]` |
| Nhân sự | **1 nhân viên kiêm quầy gọi/pha/thu**, `c_kitchen` = 1 (đòn bẩy VS1: +1 thời vụ) |
| Giá / bếp | `p` = 50.000 VNĐ; `t_prep` = **2,5 phút**; `θ_dine-in` = 1,00; `θ_takeaway` = 0,95 |
| Kiên nhẫn | `T_pat` = 7 phút, `θ_balk` = 0,20, `L_tol` = 4, `T_cancel` = 25 phút |
| Kênh/thanh toán | Chỉ khách đi bộ (`s_walk` = 70/96 ≈ 0,729); `τ_f` = 0,30 takeaway; tiền mặt 45% / QR 44% (110 bp) / thẻ 11% (210 bp); `η_cashless` = 5.500 bp |
| Giờ | `W_f` = 07–09h & 14–17h, `pc_f` = 35%, `H_open` = 06:00–22:00; `lastOrderMinutes` = 15; `T_grace` = 25 |
| `FitMilli[24]` | 00–05: −3000 · 06: 1776 · 07: 693 · 08: 336 · 09: 272 · 10: 390 · 11: 72 · 12: −95 · 13: 167 · 14: 154 · 15: −251 · 16: −305 · 17: −303 · 18: −169 · 19: −238 · 20: −238 · 21: 72 · 22–23: −3000 |
| Sự cố | Chỉ **INC-01** (`unlockTier` = U1, `LO-85`, `responseWindowTicks` = 30, mặc định "không làm gì"); INC-04 chỉ là bộ phun lỗi (`enabled=false` ở bản phát hành, bật trong test) |
| Trần (BR-051, VS1) | Sim 128/96 · vẽ 30 · khách nền ≤ 20 · Phố ≤ 60 draw call / 60k tam giác · 60 FPS (sàn 45) |

### 2.2. Ba fixture INC-01 và mục đích sử dụng (v1.1; `01` §18.10.4, DEC-163 — đề xuất BA, chờ O-13)

| Fixture | Cấu hình | ρ_đỉnh | % ngày có INC-01 (không phản hồi) | Đòn bẩy `ADD_STAFF` (lãi ròng/ngày) | **Dùng cho** | **Không dùng cho** |
| :-- | :-- | :-: | :-: | :-: | :-- | :-- |
| **F1** | `N_region` = 4, `I` = 360 (không đổi `layoutHash`/`sample.street.json`); thứ Tư và thứ Sáu | 0,60 / 0,75 | 40% / 74% (0,49 / 1,23 sự cố/ngày) | −28 nghìn (Tư) / +7 nghìn (Sáu) | **Nghiệm thu cơ chế**: T19, T20, T21, INC-1..INC-11; UAT; tình huống phản chứng "không nên thuê" | Replay dạy học "thêm người cứu khách" |
| **F2** | `N_region` = 3, `I` = 450 (`SeasonBps` = 12.500), thứ Sáu (`d` = 1,22), Erlang-4 | 0,94 | 96% (2,96/ngày) | +209 nghìn | **Replay dạy học và playtest LO-85** (hàng ≥ 4 chỉ ≈ 0,9% số tick: Tech Lead chọn seed có đoạn hàng ≥ 6 trong ≤ 400 hạt giống) | Oracle T15/T6 (vùng ρ ∈ [0,8; 1,2] không so với công thức đóng, `01` 18.5.3-5) |
| **F3** | `N_region` = 2, `I` = 600 (`ForcedSeasonBps` = 16.667), thứ Sáu | 1,25 | 100% (6,6/ngày, mãn tính) | +997 nghìn | **Trình diễn thuần** (chỉ khi F2 không tìm được seed đủ rõ; ghi nhãn "không đại diện") | Mọi oracle; mọi kết luận sư phạm |

Replay `inc01` hiện tại (ép I = 600, 36 tick) là loại F3: **đổi sang F2** ở VS1.5-fix (`01` §18.10.5). Hệ quả sư phạm và quyết định cần chủ dự án/Giảng viên: `06` §5 **O-13**. Golden `inc01.*`, `inc01_staff.*` sinh lại có chủ ý (đổi `rulesetVersion`; tag STS4).

### 2.3. Seed, golden, phiên bản

- Seed cố định `worldSeed` (Tester ghi vào biên bản); M = 100 hạt giống cho chế độ S; golden `tests/golden/street/*.jsonl` (Tech Lead sinh ở VS1.3; **Tester tự kiểm hash độc lập** bằng cách chạy 2 tiến trình).
- Mọi golden gắn `rulesetVersion` + `layoutHash`; đổi tham số = golden mới có chủ ý, ghi vào biên bản.
- **Baseline:** trước VS1.1, Tester chạy `dotnet test` toàn solution, ghi số test và 0 lỗi (Tech Lead nêu 166/166 — Tester xác nhận bằng số thật). Sau mỗi bước, số test cũ không giảm, 0 warning mới.

## 3. Thang oracle và danh mục kiểm thử

**Thang 3 tầng (Economist 18.5.1):** **A** đồng nhất thức kế toán — đúng tuyệt đối (0 đ, 0 khách); **B** kỳ vọng — hội tụ về công thức trong dung sai; **C** bất đẳng thức — công thức tổng hợp là cận.

**Dung sai (Economist 18.8.4), `E` = kỳ vọng, `M` = số hạt giống:** D: khách/đơn **±1** mỗi ngày/buổi/quán; CM/Ledger ≤ **2 VNĐ × N_đơn + Δ_WIP**. S, 1 hạt giống (smoke): `max(⌈3√E⌉, 3)` (E = 160 ⇒ ±38). S, M ≥ 100: `max(⌈3√(E/M)⌉, 1)` (E = 160 ⇒ ±4, ±2,4%); CM tương đối `3√((1+CV²)/(E·M))`, CV² = 0,06 ⇒ ±2,4%.

### 3.1. Tầng A — đồng nhất thức (Blocker nếu lệch)

| TC | Ràng buộc | Oracle | Bước | Nguồn BR |
| :--- | :--- | :--- | :-: | :-- |
| TC-VS1-A1 | `count(OrderPlaced)` theo kênh = số `Order`/`PendingFnbSale` theo kênh | đếm event vs `LedgerOutbox` | VS1.6 | BR-048(a) |
| TC-VS1-A2 | `Σ PaymentCompleted.amount` = doanh thu bút toán ngày, từng đồng | `DailyChannelReportReader` (InMemory **và 1 lần Postgres thật**) | VS1.6 | BR-048(b) |
| TC-VS1-A3 (= T4) | CM từng đơn từ sổ = `MarginBasedCalculator` với `CashlessShareRate ∈ {0,1}`, `PaymentFeeRate = μ_m` | **0 đ** | VS1.6 | 18.3.5 |
| TC-VS1-A4 | `#Spawned = #Despawned + #active`; mỗi `OrderPlaced` đúng 1 sự kiện kết thúc đơn | event log | VS1.3 | BR-056 |
| TC-VS1-A5 | `#BalkedAtDoor + #BalkedInQueue + #AbandonedWaiting + #PassedBy` theo `reasonCode` = số khách/đơn mất dùng cho `CMLoss`/`LostSale` | `DayReconciliationService` | **VS1.8** (v1.3, DEC-184) | BR-048(c) |
| TC-VS1-A6 (= T1) | Khách nền cosmetic: ΔLedger = ΔKPI = 0 khi đổi `ν_vis` ∈ [1;3] | 2 lần chạy cùng seed, **0** | VS1.4 | DEC-142 |
| TC-VS1-A7 | Mọi bút toán mới (L1/L2/L4): ΣNợ = ΣCó; idempotent (flush 2 lần ⇒ 0 `JournalEntry` thêm) | `ILedgerStore` + khóa `orderId` | VS1.6–7 | BR-045, DEC-095 |

### 3.2. Tầng B/C — T0 → T12 của Economist (áp dụng cho VS1)

| TC | Kiểm thử | Chế độ | Oracle (Economist) | Dung sai | Bước | Áp dụng ở VS1 |
| :--- | :--- | :-: | :--- | :--- | :-: | :--- |
| T0 | Bảo toàn ý định `Σintent = I·d·s·ω` | D / S | 18.1.2 | D < 1 khách/ngày; S (M ≥ 100) ±4 | VS1.3 / 1.7 | Có — fixture 360·0,98·0,729 ≈ 257 intent đi bộ/ngày |
| T2 | Thị phần MNL trung tính | D / S | 2.7: 23,7 / 18,8 / 45,4 / 12,1% | D ±1 khách/ngày/quán; S 3σ nhị thức | VS1.7 | Có (cấu hình 4 quán của 2.7 chạy trong test Domain, không trong cảnh) |
| T3 | Tỷ trọng kênh/phương thức (`τ_f`, `η`, 80/20 QR:thẻ). **Điểm đo (v1.3, DEC-185):** **kênh** (dine-in/takeaway, `τ_f` = 0,30) đếm trên tập `OrderPlaced` (điểm gán kênh), mẫu số = #`OrderPlaced`; **phương thức** (tiền mặt 45 / QR 44 / thẻ 11; QR:thẻ 80:20) đếm trên tập `PaymentStarted` (điểm rút phương thức), mẫu số = #`PaymentStarted`. Đại lượng kiểm: lệch lũy kế `\|đếm_k − tỷ trọng_k × mẫu số\|` của từng hạng mục **cuối mỗi ngày** (và lũy kế nhiều ngày). **Không** đo phương thức trên `OrderPlaced` (khách bỏ sau đặt, trước trả ⇒ lệch tới 1,1 — không phải lỗi). Bảng chéo kênh × phương thức (6 ô) **chỉ báo cáo** (`QuotaAllocator` chỉ bảo đảm < 1 với 2 hạng mục; 6 hạng mục đo 1,22) | D (quota) | 18.3.3–18.3.4 | D: ≤ **1** khách mỗi hạng mục (Tester VS1.6 đo ≤ 0,65 ở đúng điểm đo; 30 lượt, 503–978 đơn). Ví dụ Tech Lead (3 ngày thứ Tư, 471 đơn): mang đi 141 (kỳ vọng 141,30), tiền mặt 212 (211,95), QR 207 (207,24), thẻ 52 (51,81) | VS1.6 | Có |
| T4 = A3 | CM từng đơn. **Bảng tay (v1.3; fixture `StorefrontCostSheet.BeverageFixture`, `p` khóa tại `OrderPlaced`):** `CM = p − c_ing − c_pack − round(μ_m·p) − round(ψ·c_ing)` với `c_ing` = 16.000, ψ = 650 bp (⇒ 1.040), `c_pack` dine-in 0 / takeaway 4.000 `[GIA DINH: Economist xác nhận, E-22]`, μ tiền mặt 0 / QR 110 / thẻ 210 bp, η = 0% (tiền mặt) / 100% (QR, thẻ) theo từng khách. Ở `p` = 50.000: DineIn tiền mặt/QR/thẻ **32.960 / 32.410 / 31.910 đ**; Takeaway **28.960 / 28.410 / 27.910 đ**. Ca đổi giá: CM tính bằng giá khóa của từng đơn (đơn đặt trước, trả sau đổi giá giữ giá cũ). Điểm đo: mỗi `PaymentCompleted` ↔ 1 `PendingFnbSale` ↔ bút toán | D (+ S hạt 7, 130) | 17.2, 18.3.5 | **0 đ** mỗi đơn (Tester VS1.6: 6.816 đơn có đổi giá, lệch 0). Tổng tham chiếu: D hạt 1: 156 đơn / CM 4.897.960 đ; S hạt 7: 135 / 4.241.400; S hạt 130: 125 / 3.935.050 | VS1.6 | Có |
| T5 | CM ngày không sự cố, không vượt công suất `= ΣE[N_ch]·CM_ch` | D | 18.5.2 | ≤ 2 VNĐ × N + Δ_WIP | **VS1.7** (v1.3, DEC-184: cần cho T-S8; không phụ thuộc `DayReconciliationService`) | Có |
| T6 | `W_q` khi ρ ≤ 0,85, c = 1 (**v1.1:** P-K, `W_q = ρ/(1−ρ)·t_prep`, **không** phải `ρ²/(1−ρ)·t_prep`; `CV_s` = 1) | S | Mục 4, ví dụ 4: **3,75 phút** (mũ); Erlang-4 ×0,625 ⇒ 2,34; cố định ×0,5 ⇒ 1,875 | ±15% hoặc ±0,5 phút (lớn hơn) quanh số đúng (3,75 ⇒ ±0,56 phút); chế độ chơi ±20%. Engine: 224,2 s vs 225 s (đạt). **c ≥ 2: oracle = Erlang-C, không dùng Sakasegawa** | VS1.5 / 1.7 | Có |
| T13 | Bất biến vòng đời: đời khách ≤ `T_wait,max` + `t_make` + `t_dwell,max` + `t_pay` + `T_grace` (= 227 < 240 phút); không agent ở `WaitingSeat` > 45 phút | S, tải cao/ít ghế | `01` 18.9.5 | **0** vi phạm | VS1.5 | Có |
| T14 | Đồng hồ kiên nhẫn: không `PrepStarted` sau `t_enter + T_i`; không `OrderPlaced` nào kết thúc `BalkedInQueue(NoSeat)` | log | `01` 18.9.5 | **0** | VS1.5 | Có |
| T15 | **Xác suất bỏ hàng c = 1, Combined, `m` = 1 (`PersonaPatienceBps` = 10.000), fixture 16:00 (v1.1, oracle có phản hồi `R/(1+M)`, `01` 18.10.2).** Mũ: **13,95%**; Erlang-4: ≈ 10,8%; cố định: ≈ 9,0–9,2% (mô phỏng tham chiếu). Công thức cũ `ρ·e^{−θT_min}·β/(β+θ)` = 25,1–25,2% **chỉ còn là cận trên** ⇒ thêm `Assert bỏ ≤ cận trên`; **không** dùng làm oracle (engine đo 14,05–14,31%) | S (≥ 10⁴ khách) | `01` 18.10.2: ρ = 0,60 → 13,95%; ρ = 0,39 → 8,3%; 0,75 → 18,3%; 0,85 → 21,3% | **±1,5 điểm % tuyệt đối** (cũ ±5) | VS1.5 / 1.7 | Có |
| T16 | `W_pre` (kiên nhẫn = ∞) = `W_q + t_ord` = 3,75 + 0,275 = **4,025 phút** (241,5 s) ở fixture 16:00; E[W] = 3,75 + 2,5 = **6,25 phút** | S | `01` 18.9.3, 18.10.1 | như T6 | VS1.5 | Có |
| T17 | Chờ ghế = Erlang-B(`S_seat`, `a` = `λ_dine·t_dwell`) | S (M ≥ 100) | `01` 18.9.2-5 (14 ghế ≈ 22%; 20 ≈ 4%; 28 ≈ 0,2%) | ±1 điểm % | VS1.5 | Có |
| T18 | Tiền khi bỏ: mọi `BalkedInQueue(*)` ⇒ ΔLedger = 0; bỏ sau `PrepStarted` ⇒ đúng 1 bút toán L1 | Ledger | `01` 18.9.5 | **0 đ** | VS1.6 | Có |
| T19 | **INC-01 bất biến vòng đời** (v1.2, DEC-180 — chữ (a) sửa cho khớp T21): (a) mọi sự cố trừ `resolution=3`: `τ_resolve ≥ τ_min` và `τ_resolve > t_start`, với **`τ_min = t_start + 30` nếu không có đòn bẩy công suất được áp dụng; `τ_min = k + 10` nếu `ADD_STAFF` được áp dụng (lệnh được nhận, `effects` khác rỗng) ở tick k** — kể cả khi `k + 10 < t_start + 30` (ví dụ k = start+6 ⇒ kết thúc sớm nhất start+16, đúng T21); phản hồi không đổi công suất (Voucher, "không làm gì") và `ADD_STAFF` bị từ chối (TC-INC-9) **không** đổi `τ_min`; (b) tại `τ_resolve` (trừ `resolution=3`): `W_10 = 0` theo cửa sổ đóng `[T−600; T]` giây (DEC-179); (c) *(gộp vào (a), giữ để truy vết)* có đòn bẩy ở k ⇒ `τ_resolve ≥ k + 10`; (d) ≤ 1 INC-01 mở/quán; (e) không sự cố nào sống qua tick đóng cửa; (f) `resolution=3` chỉ khi đóng cửa **và** điều kiện kết thúc tự nhiên (a)+(b) **không** thỏa ở chính tick đó (DEC-178: hòa ⇒ Player/Auto) | S, F1 | `01` 18.10.3; DEC-178..180 | **0** vi phạm | VS1.5 / 1.7 | Có |
| T20 | **INC-01 tần suất** (không phản hồi), fixture **F1**, Erlang-4: thứ Tư **≈ 40%** ngày (0,49 sự cố/ngày); thứ Sáu **≈ 74%** (1,23/ngày). Tần suất phụ thuộc `CV_s` (bảng `01` 18.8.7): chỉ dùng số Erlang-4 ở trên làm oracle; nếu chạy chế độ khác, lấy số từ 18.8.7 | S, M ≥ 400 ngày | `01` 18.10.3–4 | ±8 điểm % (ngày có sự cố); ±25% tương đối (sự cố/ngày). **Cổng mềm** (ước lượng `[GIA DINH]`, không phải cổng cứng) | VS1.5 / 1.7 | Có |
| T21 | **Đòn bẩy `ADD_STAFF` ở tick 6 của sự cố:** thời lượng sự cố ∈ [16; 26] tick (kết thúc ở ≈ tick 16 = 6 + 10); lượt bỏ trong [6; 36) ≤ 30% so với không phản hồi (mô phỏng: −87% Tư, −88% Sáu; engine VS1.5 cũ: −54,6% — **số này không còn là oracle**, đo lại sau khi sửa luật) | S, M ≥ 300 sự cố; trung bình | `01` 18.10.3 | như cột oracle | VS1.5 / 1.7 | Có |
| T22 | **Kinh tế đòn bẩy (thông tin, KHÔNG pass/fail):** Δlượt bỏ/ngày × CM (≈ 34.500 đ) − số lần thuê × 180.000 đ (L4: 4 giờ × 1,5 × 30.000); F1 Tư ≈ −28 nghìn, F1 Sáu ≈ +7 nghìn, F2 ≈ +209 nghìn | báo cáo | `01` 18.10.4 | Tester báo cáo cho BA/Giảng viên; lệch dấu so bảng ⇒ báo Economist | VS1.7 | Có (chỉ báo cáo) |
| T7 | Vượt công suất, tải phẳng | D | 17.6.5 × (1 − T_cancel/(60·H_open)) | ±3% + nguyên hóa `c` | VS1.5 | Domain test với fixture Lẩu 140% (1.800 → ≈1.753); không chạy trong cảnh |
| T8 | Vượt công suất, hồ sơ giờ thật (`HourlyKitchenOracle`) | S | Định lý `L_H ≤ L_m` | Tầng C: `L_sim ≥ L_oracle − 3σ` và `≤ L_m` | VS1.7 | Có (Lẩu 18–21h ≈ 930 đơn/tháng) |
| T9 | Hồ sơ giờ của định dạng (`pc_f`) | S | 17.1 | ±5 điểm %, **chỉ khi `Pr_MNL,hr ≤ 0,3`** (18.8.6); quán đơn bão hòa dùng bảng giờ fixture | VS1.7 | Dùng bảng giờ fixture (Mục 4, ví dụ 4) |
| T10 | Nhu cầu theo buổi × định dạng (Sáng/Trưa/Chiều/Tối) | D / S | 18.8.7: ≈160 khách/ngày = 34,9 / 29,2 / 51,3 / 44,2 | D ±1/buổi; S `⌈3√(E_b/M)⌉` | VS1.7 | Có |
| T10b | MNL theo giờ có tập quán mở | D | 18.7.6 | như T2 | VS1.7 | Suy biến (1 quán vs `U_0`) — kiểm khi quán đóng: intent → `LostSale: ShopClosed` |
| T11 | Đổi `PeriodBoundaryMinutes` ±60 phút ⇒ ΔLedger = 0 (chỉ đổi nhãn gộp) | D | 18.7.6 | **0 đ** | VS1.4 / 1.6 | Có |
| T12 | Oracle theo buổi không dùng cho công suất | — | `L_buổi = 0 < L_H ≈ 31/ngày` (Lẩu 140%) | không dung sai | VS1.5 | Domain test (kiểm `HourlyKitchenOracle` chạy theo giờ) |

### 3.3. Kiểm thử BR/hạ tầng/INC-01/đồng hồ (không thuộc thang Economist)

| TC | Nội dung | Oracle | Bước | BR/US |
| :--- | :--- | :--- | :-: | :-- |
| TC-VS1-DET-1 | **Tất định:** cùng seed + lệnh ⇒ `StateHash` từng tick và `EventLogHash` bằng nhau giữa 2 lần chạy cùng process **và** 1 process riêng (D-06) | hash | VS1.1/1.3 | BR-047, US-099 AC5 |
| TC-VS1-DET-2 | Cap hiển thị/tốc độ/camera không đổi kinh tế: chạy `MaxRenderedAgents` 15 vs 30, 1x vs 4x ⇒ hash sự kiện và tổng Ledger **giống hệt** | hash, Σ Ledger | VS1.4/1.8 | BR-047, US-109 AC3, US-112 AC3 |
| TC-VS1-FSM-1 | FSM khách: exhaustive mọi cặp (state, trigger) hợp lệ/bất hợp lệ; 1.000 seed; mọi agent kết thúc trong `T_max` (240 phút game `[GIA DINH: BA→Economist xác nhận, P2]`) với đúng 1 `outcome` | bảng FSM `04` §20.2 | VS1.3 | BR-056, US-099 AC1 |
| TC-VS1-FSM-2 | Thứ tự `JoinedQueue → OrderPlaced → PrepStarted → PrepCompleted → Served → PaymentCompleted → LeftStore`; `tick` không giảm; `AtPickup` trả khi nhận món | log | VS1.3 | US-100 AC1 |
| TC-VS1-FSM-3 | Reneging chỉ đo thời gian chờ **trước `PrepStarted`** (18.8.6 (6)): hàng rỗng ⇒ ~0% bỏ về | thống kê S | VS1.5 | US-100 AC7 |
| TC-VS1-CLK-1 | Quét 1.440 `minuteOfDay`: đúng buổi ở 8 biên (04:59/05:00, 10:59/11:00, 13:59/14:00, 17:59/18:00), qua nửa đêm đúng, **không hở/không chồng**; `day` tăng tại 23:59→00:00 | bảng DEC-120 | VS1.1 | BR-059, US-113 |
| TC-VS1-CLK-2 | Ghi đè `Date`/đồng hồ máy +9 giờ ⇒ nhãn buổi, ánh sáng, giờ mở không đổi | so ảnh/giá trị | VS1.4/1.8 | BR-058, US-113 AC1 |
| TC-VS1-CLK-3 | `dayIndex = ⌊tick/1440⌋`; đơn vào 23:50 trả 00:05 ⇒ cầu ở ngày D, Ledger ở D+1, Δ_WIP(D)+Δ_WIP(D+1) = 0; hệ số `d` khóa theo tick sinh | 18.8.6 (1)–(4) | VS1.6 (cầu/Ledger theo ngày); **phần Δ_WIP qua `DayReconciliationService`: VS1.8** (v1.3, DEC-184) | US-116 AC3, BR-059 |
| TC-VS1-CLK-4 | Tạm dừng/1x/4x: cùng `minuteOfDay` ⇒ cùng buổi, ánh sáng đích, hash sự kiện; online không có pause/speed | hash | VS1.8 | US-109, US-117 |
| TC-VS1-INC-1 | **INC-01 xuất hiện (v1.1):** fixture **F1**, 1 nhân viên, Erlang-4 ⇒ cờ INC-01 (≥ 3 lượt bỏ về/10 phút) ở giờ cao điểm; kỳ vọng **≈ 40%** số ngày thứ Tư (0,49 sự cố/ngày), **≈ 74%** ngày thứ Sáu (`d` = 1,22; 1,23 sự cố/ngày); ±8 điểm % với M ≥ 400 ngày (= T20); cấu hình mặc định `N` = 8 ⇒ ≈ 3% (không tự phát sinh — đúng). *(Thay "≈ 50% / > 95%" của v1.0 — số cũ từ công thức `W_q` sai, BUG-016)* | `01` 18.10.3–4 `[ước lượng]` | VS1.5/1.7 | US-102 AC7 |
| TC-VS1-INC-2 | **Dấu vết dự báo trước thẻ:** hàng chờ tăng ≥ 2 phút đã vẽ **trước** `IncidentStarted`; không bật biểu tượng khi chưa có dấu vết | log + ảnh | VS1.4/1.8 | US-102 AC3b |
| TC-VS1-INC-3 | Thẻ "pull": lúc xuất hiện chỉ tên + biểu tượng + đếm ngược (≤ 1 tick); số tác động chỉ hiện khi chạm | UI | VS1.8 | US-102 AC1 (v1.10.2) |
| TC-VS1-INC-4 | **(v1.1, viết lại)** Hết `responseWindowTicks` = 30 mà không chọn ⇒ `DefaultResponse` "không làm gì", `Decision.source = Auto` (cửa sổ 30 tick **hiện đủ**: sự cố sống ≥ `start+30`); sự cố kết thúc khi **10 phút liên tiếp không có lượt bỏ** và ≥ `start+30` (không còn "hàng < `L_tol`"); `resolution=3 (Expired)` **chỉ** khi đóng cửa (kịch bản: sự cố mở lúc 21:50, đóng 22:00 ⇒ Expired đúng tick đóng cửa); không sự cố "treo" quá `T19` | log; = T19(a,b,f) | VS1.7/1.8 | BR-053, US-102 AC6 |
| TC-VS1-INC-8 | **(v1.1, BUG-017, Split)** Bếp Split còn ≥ 1 vé trong `KitchenQueue`; `ADD_STAFF` tăng `c_kitchen` ⇒ slot mới có `PrepStarted` **ngay trong tick đó** (không có slot rảnh khi còn vé chờ — bất biến "work-conserving"); vé ra khỏi hàng theo đúng policy (tie-break không phụ thuộc thứ tự chèn). Combined: không đổi. Tái hiện cũ: `qa3 splitresp2 11000034` | log `PrepStarted` + trạng thái slot | VS1.5-fix / chặn TC-INC-6 | BR-055, US-103 AC4c |
| TC-VS1-INC-9 | **(v1.1, BUG-018)** Quán đã có 1 thời vụ (`MaxTempStaff` = 1): gửi `ADD_STAFF` lần 2 ⇒ **từ chối** kèm lý do `TempStaffLimit`/"đã có nhân viên thời vụ"; **0** `Decision{source=Player}`, **0** bút toán L4, `τ_min` của sự cố **không đổi** (không tính "phản hồi thay đổi công suất"); nút ở thẻ vô hiệu kèm lý do. Kiểm thứ Sáu cao điểm: 0/128 lệnh bị nhận oan (cũ: 48/128) | log + Ledger | VS1.5-fix / chặn VS1.7 (L4) | US-103 AC4b |
| TC-VS1-INC-10 | **(v1.3 — hợp đồng mã từ chối, BUG-022 đã cài ở VS1.6; DEC-181/182)** Quy ước tick: `v` = tick đang hiển thị (tick cuối đã xử lý, `CurrentState.Tick`); lệnh gửi lúc `v` **áp dụng** ở `t_apply = v + 1`; `t_deadline = min(start + 30, t_close)`. Given INC-01 mở ở `start`, `t_close > start + 30`: (1) gửi `ADD_STAFF` ở `v = start + 28` (**`t_apply = start + 29`**) ⇒ `Accepted`, có `ShiftChanged`, `resolution = 1 (Player)`; (2) gửi ở `v = start + 29` (`t_apply = start + 30`) ⇒ **`WindowClosed` (6)** ngay khi gửi; và ở `v = start + 30` (quyết định Auto đã ghi) ⇒ `WindowClosed`; (3) gửi sau `IncidentResolved` ⇒ **`IncidentEnded` (7)**; (4) id chưa từng cấp (`≥ NextIncidentId`) ⇒ `UnknownIncident` (2); (5) đã có `Decision{Player}` ⇒ `AlreadyDecided` (3). Với (2)–(5): `PendingRespCount`, `StateHash` không đổi; 0 `Decision{Player}`; 0 `ShiftChanged`; `ResponsesRejected` không tăng; `EventLogHash`/`StateHash` cuối ngày = bản chạy không gửi lệnh từ chối. Mẫu: ≥ 100 sự cố (Tester VS1.6: 97/97 nhận ở `t_apply = start+29`, 100% `WindowClosed` ở `start+30`) | log + mã trả về | VS1.6 (đạt) / hồi quy mỗi bước | US-103 AC4 |
| TC-VS1-INC-14 | **(v1.3, BUG-027, DEC-181) Hạn chót khi đóng cửa trước `start+30`:** Given sự cố mở ở `start` với `t_close < start + 30` (F2 chế độ S hạt 10/12/18, đóng 22:00 = tick 1320 của ngày); When gửi `ADD_STAFF` ở `v = t_close − 1` (`t_apply = t_close`); Then `WindowClosed`, `TempStaff` không đổi (= 0), 0 bút toán L4 (khi L4 có ở VS1.7), sự cố kết thúc ở `t_close` theo DEC-178. Ca biên: gửi ở `v = t_close − 2` (`t_apply = t_close − 1`) ⇒ `Accepted`. Ca đối chứng `t_close > start + 30` ⇒ hạn chót là `start + 30` (= TC-INC-10). 0 sự cố nào có `Decision{Player}` với `t_apply ≥ t_close` trên ≥ 400 ngày | log + `TempStaff` + Ledger | **VS1.7, trước L4** (điều kiện exit) | BR-053, US-103 AC4d |
| TC-VS1-INC-15 | **(v1.3, BUG-028, DEC-182) Đếm ngược không nói dối:** với mọi `v` trong đời sự cố, giá trị đếm ngược hiển thị `N(v) = t_deadline − 1 − v`; **tính chất kiểm:** `N(v) ≥ 1` ⇔ lệnh gửi ở `v` (không trễ mạng) trả `Accepted`; `N(v) ≤ 0` ⇔ trả `WindowClosed`, thẻ hiện "Hết thời gian phản hồi", nút vô hiệu kèm lý do. Ca biên: `v = start + 28` ⇒ "Còn 1 phút" và lệnh được nhận; `v = start + 29` ⇒ "Hết thời gian phản hồi" (trước sửa: "Còn 1 phút" rồi bị từ chối). Ca đóng cửa: `v = t_close − 1` ⇒ hết. Tạm dừng ⇒ `N` không đổi. Online: lệnh tới sau khi tick sang ⇒ `WindowClosed` hiển thị lý do, không im lặng. Không đổi `EventLogHash`/golden | unit (hàm đếm ngược) + Edge/DOM + mã trả về | VS1.7 (hàm + mã trả về) / VS1.8 (HUD thật) | US-103 AC4e, US-102 AC1, BR-047 |
| TC-VS1-INC-11 | **(v1.1, DEC-162, chờ O-13)** Tập lái, bật tùy chọn mặc định: `IncidentStarted` ⇒ tự **tạm dừng**; `responseWindowTicks` đóng băng; lệnh xếp hàng, áp từ tick đầu sau khi tiếp tục; so cùng seed có/không pause ⇒ `EventLogHash` và Ledger **giống hệt** (DET-2); tắt tùy chọn ⇒ chỉ giảm về 1x. Online: không có pause | hash + UI | VS1.8 | US-109 AC2/AC4 |
| TC-VS1-INC-12 | **(v1.2, INFO-1, DEC-178 — Economist đã xác nhận, `01` v0.10.6 C-80)** **Điểm hòa ở tick đóng cửa:** dựng ca có sự cố mở lúc `t_start` ≤ 21:30 (để `τ_min` ≤ 22:00) mà tại đầu tick 22:00 (tick đóng cửa) `W_10 = 0` và `τ ≥ τ_min` ⇒ `IncidentResolved` **đúng tick 22:00** với `resolution = 1 (Player)` nếu có phản hồi hợp lệ trong cửa sổ, `2 (Auto)` nếu không — **không** phải `3 (Expired)`. Ca đối chứng: cùng ca nhưng có lượt bỏ trong 600 s trước 22:00 ⇒ `Expired` ở tick 22:00. Cả hai ca: 0 sự cố sống sang tick 22:01 (T19(e)). Tần suất tham chiếu (Tester VS1.5B): 5/4.500 ngày + 3 ca có đòn bẩy | log | VS1.5B / 1.7 | BR-053, US-102 AC6 |
| TC-VS1-INC-13 | **(v1.2, INFO-2, DEC-179 — Economist đã xác nhận, `01` v0.10.6 C-81)** **Biên cửa sổ 600 s:** lượt bỏ ở giây `s`, đầu tick τ ở giây `T` ⇒ lượt bỏ **được đếm** trong `W_10(τ)` khi `0 ≤ T − s ≤ 600` (cửa sổ đóng hai đầu). Ca biên: lượt bỏ cuối cùng ở đúng `T − 600` ⇒ `W_10 = 1`, sự cố **chưa** kết thúc ở τ; ở `T − 601` ⇒ `W_10 = 0`. Cùng một định nghĩa cửa sổ cho **cờ bật** (≥ 3), **severity C3** (≥ 6) và **kết thúc** (= 0) — kiểm cả ba bằng ca biên 3 lượt bỏ ở `T−600`, `T−300`, `T` ⇒ cờ bật. Chênh lệch nếu dùng `<` (Tester VS1.5B): 25/4.500 ngày | log + unit `WalkoutsInWindow` | VS1.5B / 1.7 | BR-053, US-102 AC6 |
| TC-VS1-INC-5 | Bấm lựa chọn 2 lần/gửi lại ⇒ đúng 1 `Decision` và 1 bộ bút toán (khóa `(incidentId, playerId)`) | đếm `JournalEntry` | VS1.7 | US-103 AC3 |
| TC-VS1-INC-6 | Phản ứng "gọi 1 nhân viên thời vụ": hiệu lực tick kế; L4 = 6423 Nợ / 3341 Có, đúng `1,5 × w_PT`; `Cash` không âm; thiếu tiền ⇒ lựa chọn bị vô hiệu kèm lý do | Ledger | VS1.7 | US-103 AC2/AC5, US-107 |
| TC-VS1-INC-7 | **Hai lựa chọn khác nhau** ("thêm thời vụ" vs "không làm gì") cho `CMLoss` và số khách bỏ về khác nhau và **khớp sự kiện**; bỏ sau `PrepStarted` ⇒ L1 (6323/1561) đúng | A5 + Ledger | VS1.7 | US-103, BR-049 |
| TC-VS1-LEV-1 | **(v1.3, DEC-183) `LeverChanged` cho đổi giá:** lệnh hợp lệ ở `v` ⇒ đúng 1 `LeverChanged{storefrontId, lever=Price, menuVersion, oldMinor, newMinor}` ở tick `v + 1`, `oldMinor` = giá hiện hành trước tick đó; 2 lệnh cùng tick ⇒ 1 sự kiện (giá của lệnh cuối); lệnh `InvalidPrice`/`UnknownStore` ⇒ 0 sự kiện, hash không đổi; sự kiện chỉ ở kênh owner; golden không có lệnh đổi giá ⇒ `EventLogHash` không đổi. **Điều kiện mở đòn bẩy giá cho người chơi:** luật BUG-025 của Economist đã có và có TC riêng | log + kênh | VS1.7 | US-107 AC2, BR-055 |
| TC-VS1-LED-1 | `AccountCode` có 3341, 6423 (hiện **chưa có** trong enum — kiểm sau VS1.7) | code | VS1.7 | `06` §2.1 |
| TC-VS1-LED-2 | Doanh thu thấy trong cảnh khớp từng đồng với Ledger của **đúng company** (BR-046/050); bật cả 2 nguồn cầu (Simulated + Override) ⇒ lỗi cấu hình, 0 đơn tính đôi | A2 | VS1.6 | DEC-132 |
| TC-VS1-DEM-1 | `h(hour)` là hằng số theo giờ (Σ ppm = 10⁶), không nội suy trong Sim; đường cong Spawned theo giờ khớp 18.8.7 | bảng | VS1.3 | US-106 AC2 |
| TC-VS1-DEM-2 | Region/mật độ bằng 0 hoặc thiếu ⇒ chặn chạy, không chia cho 0 (dành cho VS3; ở VS1 kiểm fixture nhập tay) | lỗi | VS1.2 | US-106 AC5 |
| TC-VS1-UI-1 | Khách vào quán, hàng đợi, quầy, đi qua: 1 camera cố định; nội suy liên tục (bước ≤ 1 chiều dài bước/khung ở 60 FPS) | unit thuần | VS1.4 | US-099, 114 |
| TC-VS1-UI-2 | HUD "đang hiển thị X / tổng Y" với Y lấy từ Sim; bỏ về/thanh toán lỗi/hết hàng luôn được vẽ; hình gộp ghi "k khách/hình" | UI | VS1.8 | US-112 AC2/AC6, BR-051(f) |
| TC-VS1-UI-3 | 4 buổi: ánh sáng/đèn/biển hiệu theo `minuteOfDay` do Sim cấp; chuyển buổi mượt (cửa sổ ≥ 30 phút game; không nhảy ΔL quá ngưỡng `[GIA DINH: Designer]`); tăng tốc 4x vẫn đủ 4 buổi | ghi hình tự động | VS1.4/1.8 | US-114 AC1–AC4 |
| TC-VS1-UI-4 | HUD hiển thị "Ngày D · HH:mm · Buổi X"; quán đóng ⇒ "Mở cửa lúc HH:mm (còn X giờ Y phút)", sai số 0 tick; nhãn theo locale vi/en | UI | VS1.8 | US-113 AC1–AC4 |
| TC-VS1-NET-1 | **2 trình duyệt** cùng xem 1 phố, cảnh giống nhau; ngắt mạng 10 s rồi nối: trạng thái = server (băm `sum`), không nhân đôi sự kiện (VS1 dùng polling `afterSeq`/WebSocket tối thiểu) | `sum`, `seq` | VS1.8 | `04` VS1.8 (đầy đủ US-111 là VS2) |
| TC-VS1-PERF-1 | Cổng cứng VS1 (desktop iGPU tham chiếu): ≤ 60 draw call, ≤ 60k tam giác, 60 FPS (≥ 45 sàn), cap vẽ 30, sim 128/96; số đo thật ghi vào báo cáo | `window.__cpPerf` | VS1.4/1.8 | BR-051 |
| TC-VS1-PERF-2 | CPU/tick thực (thay `[ƯỚC LƯỢNG]` §20.12 B3) và byte/frame, byte/s/client ghi vào báo cáo; so ngân sách 3 ms p99 và ≤ 2 KB/s | đo | VS1.3/1.8 | DEC-136 |

## 4. Ví dụ số Tester tính tay lại (độc lập với code)

Tester tự tính và đối chiếu; **lệch quá dung sai = Major** (đo oracle sai hoặc code sai — truy nguyên bằng phân rã).

**Ví dụ 1 — Λ_tick** (cấu hình `n_street` = 4, Khu ĐH, 18.1.2; **không** phải fixture VS1): `I_street,day` = 800; `h(16h)` = 0,095; `d` = 0,98 ⇒ `λ_street` = 800 × 0,095 × 0,98 = **74,48** intent/giờ ⇒ `Λ_tick` = 74,48/60 = **1,241**; `s_walk` = 70/96 = 0,729 ⇒ `Λ^walk_tick` = 1,241 × 0,729 = **0,905** khách đi bộ có ý định/phút. Khách vào quán ta: 0,905 × 0,237 = **0,2145**/phút; đơn App 1,241 × 0,271 × 0,237 = 0,0797/phút; tổng `λ_shop` = 0,2942/phút = 1,241 × 0,237 ✔. Chế độ D: tổng ngày lệch kỳ vọng < 1 khách.

**Ví dụ 2 — Pr_MNL = 23,7%** (2.7): `e^U` = 3,384 (quán ta, `U` = +1,219), 2,683 (A), 6,475 (B), `e^{U_0}` = `e^{0,55}` = 1,733 ⇒ tổng **14,275**; `Pr(quán ta)` = 3,384/14,275 = **23,7%**; A 18,8%; B 45,4%; không mua 12,1% (tổng = 100%). Dung sai chế độ D: ±1 khách/ngày/quán.

**Ví dụ 3 — Pr(balk) = 15% khi L_q = 7** (3.3): `Pr(balk)` = clamp(`θ_balk` × max(0, (L_q − L_tol)/L_tol), 0, 1) = 0,20 × (7 − 4)/4 = **0,15**. Biên: `L_q` = 4 ⇒ 0; `L_q` = 8 ⇒ 0,20; `L_q` = 24 ⇒ clamp 1,0; `L_tol` = 0 phải bị chặn bởi validator (không chia cho 0). Hệ quả vào quán: 0,30 × 0,237 × 0,85 = 6,0% (so 7,1% khi hàng chưa dài, 18.1.3).

**Ví dụ 4 — Fixture VS1 ở 16:00 (đỉnh):** khách đi bộ/giờ = 360 × 0,095 × 0,98 × 0,729 = **24,43**; `Fit(16h)` = −0,305 ⇒ `Pr_MNL` = `e^{1,219−0,305}`/(`e^{0,55}` + `e^{0,914}`) = 2,494/(1,733 + 2,494) = **0,590**; khách vào = 24,43 × 0,590 = **14,4**/giờ = 0,240/phút; ρ = λ·`t_prep` = 0,240 × 2,5 = **0,60** (c = 1); `W_q` (P-K, `CV_s` = 1; **v1.1 sửa lỗi thiếu 1/ρ**) = ρ/(1 − ρ) × `t_prep` = 0,60/0,40 × 2,5 = **3,75** phút (= 225 s; kiểm chéo Little: `L_q` = ρ²/(1−ρ) = 0,9 người, λ = 0,24/phút ⇒ 0,9/0,24 = 3,75); `W_pre` = `W_q` + `t_ord` = 3,75 + 0,275 = **4,025** phút (241,5 s); E[W] = 3,75 + 2,5 = **6,25** phút. Chế độ chơi: Erlang-4 ×0,625 ⇒ `W_q` = 2,34 phút; dịch vụ cố định ×0,5 ⇒ 1,875 phút. *(Số v1.0: 2,25 / 4,75 là `L_q × t_prep`, sai −40% — **cấm dùng**.)* Xác suất bỏ hàng (T15) ở cùng fixture: **13,95%**, tay tính bằng chuỗi `I_a` 9 số hạng (`01` 18.10.2). Khách vào ≈ 9,4/giờ lúc 08:00 (ρ = 0,39) và 14,0/giờ lúc 15:00 (ρ = 0,58). Cả ngày ≈ 160 khách; theo buổi 34,9 / 29,2 / 51,3 / 44,2.

**Ví dụ 5 — Ledger một đơn** (18.3.4; kiểm A3): `p` = 250.000 VNĐ (Lẩu): tiền mặt phí 0 đ; QR 110 bp = **2.750 đ**; thẻ 210 bp = **5.250 đ**; kỳ vọng 0,44 × 2.750 + 0,11 × 5.250 = **1.787,5 đ** = 1,3% × 55% × 250.000. Đúng khi ghi qua `PostFnbSale` với `PaymentFeeRate = μ_m` theo từng khách.

**Ví dụ 6 — ρ_đỉnh từ vector tình huống Ω (v1.2; `01` §18.11.1, §18.11.8; Khu ĐH, `N` = 8, 1 nhân viên kiêm quầy, 16:00):** `ρ_đỉnh = κ · I_eff`, `κ` = 0,095 × 0,729 × 0,59 / 60 × 2,5 = **0,0017025**. (a) Thứ Tư thường, nắng, `ω_ord` = 1: `I_eff` = 200 × 0,555 × 0,98 = **108,8** ⇒ ρ = **0,185** (lớp L, INC-01 gần như không bật). (b) Thứ Sáu ngày cao điểm `a` = 2,4, nắng, `ω_ord` = 1: 108,8 × 1,22/0,98 + 2,4 × 200 = 135,4 + 480 = **615** ⇒ ρ = **1,05** (lớp H). (c) Thứ Hai đông vừa `a` = 1,1, `d` = 0,92: 200 × 0,555 × 0,92 + 220 = **322** ⇒ ρ = **0,55** (lớp L). Kiểm chéo với fixture D: F1 thứ Tư `I_eff` = 360 × 0,98 = 352,8 ⇒ 0,601; F2 = 450 × 1,22 = 549 ⇒ 0,935. `ΔI = a · I_def` **không** nhân `d, s, ω_w` (DEC-170). Lớp tải (DEC-177): L < 0,70 ≤ M < 0,80 ≤ H. **Dung sai:** số tay ±0,5% (làm tròn bps/milli của bộ sinh, DEC-090); engine đọc `IeffMilli`/`rhoBps` từ `ScenarioDrawn` phải khớp số tay của chính vector đó **±1 đơn vị cuối**.

### 4.1. Hai loại dung sai — không được trộn (v1.2, DEC-172)

| Đối tượng kiểm | Loại | Lý do | Áp dụng |
| :-- | :-- | :-- | :-- |
| **Engine** (T0–T22, A1–A7) ở chế độ S | **Có điều kiện** theo vector Ω đã ghi trong `ScenarioDrawn` của ngày; dung sai §3 **không nới** | CV_Ω ≈ 0,91: so không điều kiện với oracle thì phương sai tình huống (≈ 0,83·E²) lấn phương sai Poisson ⇒ báo lệch giả, không bắt được lỗi nào | T-S8; mọi test engine chạy chế độ S |
| **Bộ sinh** `ScenarioGenerator` (T-S1..T-S7) | **Không điều kiện** (phân phối của chính vector Ω) | Kiểm phân phối/độc lập/bảo toàn của nguồn ngẫu nhiên | §4.2 |
| **Chế độ D** (`ScenarioMode=Fixed`, F1/F2/F3, golden) | Như v1.1, không đổi | Oracle tất định | T-S7 bảo vệ |

### 4.2. Kiểm thử bộ sinh tình huống T-S1..T-S8 (v1.2; oracle `01` §18.11.5, §18.11.7 — Economist sở hữu số)

**Điều kiện đầu vào (chặn chạy T-S1..T-S6 ở dạng cuối):** (i) `ScenarioGenerator` + sự kiện `ScenarioDrawn{dayIndex, N, arche, wIdx, ordIdx, peakIdx, midIdx, IeffMilli, rhoBps}` đã code (Tech Lead T-14, **VS1.7**; hiện **chưa có**); (ii) ~~INFO-4 đã thống nhất~~ **đạt (v1.3)** — `01` v0.10.6 §18.11.5 chốt **một** công thức = bản code `ScenarioSeed.Derive` (4 lần `Mix`, miền `"SCEN"`, khóa tick); T-S1 **khóa vector ghim** dưới đây; (iii) *(v1.3)* `ScenarioSeed.DeriveRegion` (miền `"REGN"`) đã code (T-16) — cho tới lúc đó dòng `L_r` của vector ghim là **đỏ có chủ đích/bỏ qua có ghi chú**, các dòng khác vẫn chạy.

| TC | Kiểm thử | Oracle | Dung sai / mẫu | Bước | US/AC |
| :-- | :-- | :-- | :-- | :-: | :-- |
| **T-S1** | **Tái lập + bất biến thứ tự:** cùng `(worldSeed, companyId, regionId, dayIndex)` ⇒ cùng vector Ω **giống từng bit** ở 2 tiến trình/2 luồng/2 lần chạy; tạo cùng tập công ty theo **5 hoán vị** thứ tự ⇒ vector mỗi công ty không đổi; `worldSeed + 1` ⇒ vector khác; quét nguồn `Sim`: 0 lần dùng `System.Random`, `Guid.NewGuid`, `DateTime.*`, `string.GetHashCode`, thứ tự duyệt `Dictionary/HashSet` cho rút ngẫu nhiên. **(v1.3) Vector ghim** (`01` v0.10.6 §18.11.5; `worldSeed` = 20.251.123, `companyId` = 960.001; Economist tính độc lập): `S_{c,0}` = `ForCompany` = **9755607390723110995**; `S_{c,1}` = `ForDay(…, 1)` = `ForMoment(…, 1440)` = **3773663613223255306**; `L_c` = `Derive(w, c, Load, 0)` = **3474267508174049937**; `L_r` (regionId 1, miền "REGN") = **14514522196666773222**; rút trên `L_c`: `ScnStatic` u = 223.968 ⇒ `N_0` = **7**, nguyên mẫu u = 13 ⇒ **Cân bằng**; `ScnOrd` ngày 0/1/2: u = 95.839 / 932.139 / 168.898 ⇒ chỉ số **0 / 3 / 0** (`ω_ord` = 0,75 / 1,45 / 0,75); `off_c` = **9**; ngày cao điểm trong [0; 24): **10 và 19**. Đổi công thức/hằng ⇒ đỏ. **Thêm (v1.3):** tải lại/kết nối lại giữa ngày **không** gọi `ForMoment` (chỉ ranh ngày `1440·D` gieo `S_{c,D}`) — quét code: `ForMoment` chỉ xuất hiện trong project test | `01` §18.11.5 (bảo đảm 1–5, vector ghim); DEC-165/171 | **0** vi phạm; vector khớp **từng bit** | VS1.7 | US-123 AC2, AC4 |
| **T-S2** | **Độc lập giữa công ty — I1..I7:** 200 công ty `companyId` liên tiếp × 400 ngày (I1–I3, I7); 10⁵ id liên tiếp (I4–I6). I1 Pearson chuỗi `ω_ord` 19.900 cặp: \|r̄\| ≤ 0,005, không cặp nào > 4/√n (n = 400 ⇒ 0,200). I2 chuỗi cờ ngày cao điểm: RMS tương quan ≤ 1,10 × RMS của **null thiết kế** (cùng lưới, pha/vị trí từ nguồn độc lập; không dùng max). I3 trùng ngày cao điểm 2 id liền kề: \|đo − 1/B²\| ≤ 3σ (1/144 = 0,694%). I4 χ²(10) của `N` ≤ 18,3; nguyên mẫu 50/25/25 ±0,5 điểm %. I5 tương quan `N_c`–`N_{c+1}` ≤ 0,0126. I6 lật 1 bit `companyId` ⇒ Hamming TB 32 ± 0,3 / 64. I7 thời tiết cùng vùng–cùng ngày trùng 100%; khác vùng trùng 28,8 ± 3,0% (2.000 ngày) | `01` §18.11.5 bảng I1–I7 (số đo Economist: r̄ = −0,0004; RMS 0,0512 vs 0,0512; 0,623%; χ² = 4,73; 0,0028; 31,96; 28,9%) | theo từng dòng I1–I7 | VS1.7 | US-123 AC1 |
| **T-S3** | **Khớp phân phối từng nguồn** ①–⑥: `N` (11 lớp ppm), nguyên mẫu (3), thời tiết (5), `ω_ord` (5), ngày cao điểm (biên 1/12; `a` 4 lớp), ngày đông vừa (25% trên ngày không cao điểm; `a` 3 lớp) | bảng ppm `01` §18.11.2 | χ² ≤ χ²₀,₉₉(df), M ≥ 10⁵ mẫu mỗi nguồn | VS1.7 | US-123 AC3 |
| **T-S4** | **Bảo toàn nhu cầu:** tại `N = N_def`, `d·s` = 1 ⇒ E[`I_eff`] = `I_def` (ν = 0,555 = `NuBps` 5550); đồng thời E[φ]/φ_def ∈ [0,7; 1,3] (Economist: 1,046) | `01` §18.11.2 ⑦ | ±1% (M ≥ 10⁵); nếu đỏ: báo Economist, **không** chỉnh ν tại chỗ | VS1.7 | US-123 AC3; DEC-170 |
| **T-S5** | **Phủ bài học:** bộ sinh + hàng đợi tham chiếu 1 nhân viên (Erlang-4, `m` = 1, luật R12) trên **tập `companyId` cố định ghi trong test**; cửa sổ H = 21/30/45 ngày, vị trí bắt đầu ngẫu nhiên trong lịch 26 tuần | `01` §18.11.4; DEC-173 (ngưỡng `03` US-124): chưa từng A ≤ 4% @21, ≤ 1% @30; cả A và B ≥ 83% @30; chưa từng B ≤ 16% @30, ≤ 7% @45 | **Kiểm đầu ra:** M ≥ 20.000, ước lượng điểm ≥ ngưỡng. **CI mỗi commit:** M ≥ 2.000, điểm ≥ ngưỡng − 3√(p(1−p)/M). Biên B@30 mỏng (≈ 0,4 điểm %): đỏ thì **không nới**, báo Economist (DEC-173). *(Economist ghi thêm ±3 điểm % `[GIA DINH]` cho độ bất định mô hình — chỉ dùng khi so với số mô phỏng của Economist, không dùng để nới cổng)* | VS1.7 | US-124 AC1–AC4, AC11 |
| **T-S6** | **Khoảng cách ngày cao điểm:** mọi công ty, mọi cặp ngày cao điểm liên tiếp cách ≤ 2B − 1 = **23** ngày ⇒ mọi cửa sổ 23 ngày chứa ≥ 1 ngày cao điểm; biên mỗi ngày = 1/12 ± 3σ | `01` §18.11.4 (đo: max 23, TB 11,96) | **0** vi phạm khoảng cách; ≥ 1.000 công ty × 720 ngày | VS1.7 | US-124 AC5 |
| **T-S7** | **Chế độ D không đổi:** `ScenarioMode=Fixed` ⇒ ν = 1, ΔI = 0, hạt giống legacy (`S_c := worldSeed`); golden `slice1.*`, `inc01.*`, `inc01_staff.*` giữ `EventLogHash`/`StateHash`; chế độ D không bật được ở shard online/tập lái người chơi (cờ trong `rulesetVersion`, build phát hành = S) | `01` §18.11.6; DEC-165/167 | **0** thay đổi hash | VS1.7 | US-123 AC7 |
| **T-S8** | **Đối chiếu có điều kiện:** T0 và T5 chạy ở chế độ S với `I_eff` đọc từ `ScenarioDrawn` của từng ngày, M ≥ 100 ngày-hạt giống | `01` §18.8.4, §18.11.7 | như §3 (không nới); **cấm** so trung bình M hạt giống với oracle không điều kiện | VS1.7 | US-123 AC7; DEC-172 |

### 4.3. Test Case US-123..125 (v1.2; truy vết `03` Mục 10)

| TC | Given / When / Then (đo được) | Oracle / nguồn | Bước | US/AC |
| :-- | :-- | :-- | :-: | :-- |
| **TC-123-01** | Given chế độ S, 200 công ty `companyId` liên tiếp cùng `worldSeed`; When rút Ω 400 ngày; Then **0/19.900 cặp** có chuỗi vector 30 ngày đầu trùng hoàn toàn, và T-S2 (I1–I7) đạt | T-S2 | VS1.7 | US-123 AC1 |
| **TC-123-02** | Given 5 công ty; When tạo theo 5 hoán vị thứ tự, chạy ở 2 tiến trình, có/không `Parallel.For`; Then vector Ω từng (công ty, ngày) giống từng bit; `worldSeed + 1` ⇒ khác | T-S1 | VS1.7 | US-123 AC2 |
| **TC-123-03** | Given 1 công ty chạy 30 ngày liên tiếp; Then đúng **1** `ScenarioDrawn` mỗi `dayIndex`, phát **trước** mọi sự kiện khác của tick `dayIndex × 1440`; `N` ∈ [3; 13] mọi ngày kể cả sau trôi ±1 ở mốc 30 ngày (ca biên: `N` = 3 hoặc 13 ở mốc trôi ⇒ phản xạ, không ra ngoài) | T-S3; `01` §18.11.2 ① | VS1.7 | US-123 AC3 |
| **TC-123-04** | Given ngày D đang chạy; When tải lại trang / rớt kết nối / khởi động lại shard ở 3 thời điểm trong D; Then **không** có `ScenarioDrawn` thứ hai cho D và `EventLogHash` của D giống hệt lần chạy không gián đoạn | BR-052, X4 | VS1.8 | US-123 AC4 |
| **TC-123-05** | Given 365 ngày của 100 công ty; Then **100%** ngày `a > 0` có đúng 1 sự kiện có tên hiển thị từ 05:00 cùng ngày (trước giờ đỉnh) + dấu hiệu trong cảnh; **0%** ngày `a = 0` có tên; payload client **không** chứa ρ, số khách dự kiến, nhãn lớp tải hay `ScenarioPreview` (kiểm bằng quét payload) | BR-066 | VS1.8 (HUD) | US-123 AC5 |
| **TC-123-06** | Given 2 công ty cùng `Region`, cùng ngày; Then `d(D)`, `s(D)`, `ω_w` giống 100% (mặc định `WeatherScope=Region`, O-17); `N`, nguyên mẫu, `ω_ord`, cờ cao điểm/đông vừa được phép khác | BR-064 | VS1.7 | US-123 AC6 |
| **TC-123-07** | Given cùng seed ± avatar ± camera ± tốc độ 1x/4x; Then dãy `ScenarioDrawn` và `EventLogHash` giống 100%. Given `Region` có (N_j+1) quy đổi < 2 ⇒ dùng `max(2, …)`, không chia 0; `Region` thiếu số quán ⇒ chặn chạy với lỗi "Region thiếu dữ liệu số quán" | DET-2; `01` §18.11.2 ① | VS1.7 | US-123 AC8, AC9 |
| **TC-124-01** | Given tập `companyId` cố định; When chạy T-S5; Then chưa từng A ≤ 4% @21, ≤ 1% @30; cả A và B ≥ 83% @30; chưa từng B ≤ 16% @30, ≤ 7% @45 (cổng đầu ra M ≥ 20.000; CI M ≥ 2.000 với biên 3σ). Không có cổng cho cửa sổ ≤ 14 ngày (chỉ ghi số cho O-19) | T-S5; DEC-173 | VS1.7 | US-124 AC1–AC4, AC9, AC11 |
| **TC-124-02** | Then mọi cửa sổ 23 ngày của mọi công ty có ≥ 1 ngày cao điểm | T-S6 | VS1.7 | US-124 AC5 |
| **TC-124-03** | Given bật/tắt Incident Teaching Director trên ≥ 1.000 công ty; Then chuỗi `ScenarioDrawn` và hazard giống 100% (0 vector khác); Director chỉ **đọc** `ScenarioPreview` | E-12; DEC-166 | VS1.8 | US-124 AC6 |
| **TC-124-04** | **Telemetry `LessonCoverage`:** Given mỗi `(companyId, dayIndex)`; Then ghi lớp tải theo **ngưỡng DEC-177** (L < 70% · M 70–<80% · H ≥ 80% — ca biên `rhoBps` = 6999/7000/7999/8000; **hiện code dùng High ≥ 90%**, phải đổi theo T-14 trước khi TC này chạy), INC-01 bật?, "đã thấy"?, `source=Player`?; không PII; bộ đếm **không** vào `StateHash` (bật/tắt telemetry ⇒ hash giống) | DEC-177; `04` §20.4B | VS1.8 | US-124 AC7, AC8 |
| **TC-124-05** | Given c ≥ 2 nhân viên cùng vị trí; Then lớp tải tính theo ρ/c và **không** đưa vào cổng AC1–AC4 (chỉ ghi số, nhãn `[GIA DINH: O-18]`) | O-18 | VS1.8 | US-124 AC10 |
| **TC-125-01** | Given tập lái, cùng seed + chuỗi lệnh; When chạy cùng đoạn tick ở 1x, 4x và tua nhanh; Then `EventLogHash`, `StateHash` từng tick, tổng Ledger giống 100%; số sự kiện bằng nhau (không bỏ tick) | DET-2 mở rộng | **VS2** (US-125 Should) | US-125 AC2 |
| **TC-125-02** | When "Tua tới điều kế tiếp"; Then dừng tại **tick đầu tiên** có `IncidentStarted` / 05:00 ngày có sự kiện có tên / cảnh báo thanh khoản / `Cash < 0` hoặc thanh lý; thẻ mở ở trạng thái tạm dừng; **0** `Decision{source=Auto}` phát sinh trong lúc tua; không có lựa chọn "tua tới ngày đặc biệt kế tiếp" | US-125 AC1, AC3, AC4 | VS2 | US-125 AC1, AC3, AC4 |

## 5. Tiêu chí exit

### 5.1. Exit từng bước (Tester ra Test Summary, đúng Điều lệ 4.2)

| Bước | Điều kiện exit (đo được) |
| :-- | :--- |
| VS1.1 | CLK-1 đạt; DET-1 đạt (2 process); vector xoshiro/Poisson/`Exp*` của Tech Lead đạt; baseline test xanh, 0 warning mới |
| VS1.2 | 5 file layout sai bị từ chối kèm thông báo; `layoutHash` ổn định CRLF/LF; fuzz 1.000 file không crash; đoạn mô phỏng 200 m + cửa sổ 60 m (DEC-148) |
| VS1.3 | A4, FSM-1/2, T0 (D) đạt; `EventLogHash` bằng nhau 2 process; CPU/sự kiện thật được ghi |
| VS1.4 | A6/T1, DET-2 (cap), CLK-2, UI-1, UI-3, T11 đạt; PERF-1 đạt trên máy dev; `Fold(snapshot, deltas) ≡ snapshot` 10.000 bước |
| VS1.5 | T6, T7, T12, **T15, T16, T19, T20, T21 (v1.1; T22 chỉ báo cáo)**, INC-1, INC-2, **INC-4 (mới), INC-8, INC-9, INC-10**, FSM-3 đạt; tie-break bếp không phụ thuộc thứ tự chèn; `INC-04` bật tải lại không re-roll |
| VS1.6 | **A1–A4, A6 = 0 sai khác; A7 phần bút toán bán hàng** (ΣNợ = ΣCó, flush lại bị chặn); T3 (điểm đo DEC-185), T4 (bảng tay §3.2), CLK-3 (cầu/Ledger theo ngày), LED-2, **TC-INC-10 (hợp đồng v1.3)** đạt; 1 lần chạy Postgres thật. *(v1.3, DEC-184: T5 → VS1.7; A5 + Δ_WIP của CLK-3 → VS1.8)* |
| VS1.7 | T0/T2/T6/T8/T9/T10 (S, M ≥ 100) đạt; T20/T21 (M ≥ 300–400), T22 báo cáo; INC-4..7, INC-11, **INC-12, INC-13 (v1.2)**, LED-1 đạt (**điều kiện đầu vào: BUG-017/018 đã sửa, nếu không L4 tính oan; BUG-022 đã sửa — lệnh gửi ở tick hết cửa sổ phải bị từ chối kèm lý do, không `Accepted`**); **(v1.2) T-S1..T-S8, TC-123-01/02/03/06/07, TC-124-01/02 đạt** (điều kiện: `ScenarioGenerator` đã code; INFO-4 **đã thống nhất** ở `01` v0.10.6); mọi Δ "không giải thích được" = 0 ở ngày không sự cố. **(v1.3)** T5; **TC-INC-14 và TC-INC-15 (mã trả về + hàm đếm ngược) đạt trước khi bật L4** (BUG-027/028); TC-LEV-1 đạt; **đòn bẩy giá chỉ mở cho người chơi khi luật BUG-025 của Economist đã cài và có TC đạt**; BUG-029/030 đóng |
| VS1.8 | NET-1, UI-2, UI-4, CLK-4, DET-2 (1x/4x), PERF-1/2 đạt; **(v1.2) TC-123-04, TC-123-05, TC-124-03/04/05 đạt** (`LoadBand` High đã đổi 90% → 80%, DEC-177); các test REST/Postgres cũ vẫn xanh. **(v1.3, DEC-184)** A5, Δ_WIP của CLK-3, cờ "Lệch đối chiếu" (US-108), sự kiện owner 101/111/140 (số tiền trên cảnh = Ledger từng đồng, chỉ owner thấy, 0 `ClientDesync` giả), TC-INC-15 trên HUD thật; **điều kiện đầu vào: BUG-026 đã sửa** (bút toán bán hàng nguyên tử) trước flush sống |

### 5.2. Exit VS1 (chuyển BA làm UAT)

1. 100% Test Case của mục 3 đã chạy; **0 bug Critical/Blocker mở**; Major mở ≤ 3 và đều có workaround/ghi chú (`[GIA DINH: BA]` — BA điều chỉnh sau pass đầu).
2. **Tầng A = 0** trong ≥ 3 lần chạy với 3 seed khác nhau; hash tất định bằng nhau giữa 2 process.
3. Mọi Must AC của 13 story VS1 (Mục 6) có ≥ 1 Test Case truy được (ma trận Mục 6); không AC Must nào chưa kiểm.
4. Số đo thật thay các `[ƯỚC LƯỢNG]` đã ghi: CPU/tick, byte/frame, draw call/tam giác/FPS; nằm trong trần BR-051 (Sim 128/96, vẽ 30, 60 draw call, 60k tam giác).
5. Bản đồ truy vết `LO-85 ↔ INC-01 ↔ US-102/103 ↔ TC` điền đủ (Traceability Mục 10 của `03`).
6. Gói bàn giao đủ (Điều lệ 4.2): build, lệnh chạy, dữ liệu mẫu (`slice1.events.jsonl`, `sample.street.json`), rủi ro đã biết.
7. **BA UAT** đối chiếu AC rồi ra Pass / Conditional Pass / Fail; **Playtester** chỉ nhận sau Pass (điểm nhìn thấy: VS1.4 và VS1.8).

### 5.3. Mức nghiêm trọng (theo BR)

Lệch BR-048(a)–(c), BR-050 (rò rỉ dữ liệu giữa 2 người chơi), BR-047 (số liệu đổi theo cap/tốc độ/camera), đơn tính đôi, bút toán mất cân = **Blocker/Critical**. Lệch `ε` tầng B/C (BR-048(d)), sự cố "treo", client lệch `GameClock` server = **Major**. Hard-code địa danh = Minor.

## 6. Definition of Ready và ma trận truy vết từng story VS1

DoR chung (Mục 9.1 của `03`, mục 1–7): AC dạng Given/When/Then đo được; số có nguồn (không còn `[CHỜ …]`); phụ thuộc nêu rõ; LO đã đối chiếu; edge case nêu; chuỗi hiển thị dùng translation key; **oracle xác định**. Cột "DoR" dưới đây: **✔** = đủ; ghi chú nếu còn điều kiện.

| Story | AC trọng yếu cho Test | LO | Oracle / nguồn số | Test Case | DoR |
| :-- | :--- | :-- | :--- | :--- | :-: |
| **US-099** Khách đi phố, vào/đi qua | AC1 một sự kiện cuối duy nhất; AC2 `reasonCode` luôn có khi `PassBy`; AC3 `ΣSpawned` = đã kết thúc + còn trên phố, tỷ lệ vào khớp HUD sai số 0; AC4 quán đóng ⇒ `PassBy{StoreClosed}`, không `Order`; AC5 hash tất định | LO-96, 92 | A4, T0, T2; 18.1–18.2 | A4, FSM-1, DET-1, T0, T2 | ✔ |
| **US-100** Khách trong quán | AC1 thứ tự sự kiện + `AtPickup`; AC2 `orderId` = `Order`, giá khóa tại tick đặt; AC3 đúng 1 bút toán/`orderId`; AC4 phương thức thanh toán → `t_pay`, `μ_m`; AC6 hết món; AC7 bỏ về (`θ_balk` 0,20, `L_tol` 4, `T_pat` 7; trước/sau `PrepStarted`) | LO-85 | Ví dụ 3, 4 (v1.1: 3,75/6,25 phút; 13,95%), 5; A1–A3, T3, T6, T15, T16 | FSM-2, FSM-3, A1–A3, T3, T6, T15, T16 | ✔ |
| **US-102** Thấy sự cố | AC1 thẻ "pull"; AC3 trần ≤ 2 hoạt động/≤ 1 đang dạy; AC3b dấu vết trước thẻ; AC4 chưa duyệt LO ⇒ `enabled=false`; AC5 seed; **AC6 vòng đời (v1.1); AC7 tần suất F1 (v1.1)** | LO-85 (INC-01) | 18.4 INC-01; 18.8.1 (30 tick); 18.10.3–4; T19, T20 | INC-1, INC-2, INC-3, **INC-4**, T19, T20 | ✔ |
| **US-103** Phản ứng sự cố | AC1 2–4 lựa chọn + "Không làm gì"; AC2 ≥ 1 `JournalEntry`/`CMLoss` gắn `incidentId`; AC3 idempotent; AC4 `DefaultResponse` sau 30 tick, **phản hồi muộn bị từ chối có lý do**; **AC4b `ADD_STAFF` khi đã có thời vụ bị từ chối; AC4c Split slot mới làm ngay (v1.1)**; AC5 tiền âm/chia 0; AC6 `IncidentResolved` | LO-85 | 18.3.7 L1/L2/L4; 18.10.3 (T21, T22) | INC-4, INC-5, INC-6, INC-7, **INC-8, INC-9, INC-10**, T21 | ✔ |
| **US-106** Dòng người (VS1: hồ sơ cố định) | AC2 đường cong Spawned khớp `h(hour)` trong `ε`; AC5 dữ liệu thiếu/0 không chia 0 (VS3 đủ) | LO-93, 92 | 2.3 ppm; 18.8.4, 18.8.7 | DEM-1, DEM-2, T0 | ✔ (AC1/AC3/AC4 là VS3) |
| **US-107** Đòn bẩy (VS1: số nhân sự) | AC1 lệnh qua `CommandGateway` validate như UI bảng; AC2 áp từ tick kế, `LeverChanged`; AC3 so sánh trước/sau (3 chỉ số, W = 60 tick); AC5 giảm nhân sự về 0 bị chặn | LO-91, 85/88 | 18.8.7; L4 | INC-6, INC-7 | ✔ (đòn bẩy giá/menu/kênh là VS3) |
| **US-108** "Vì sao?" (VS1: test tự động) | AC1–AC3 đối chiếu BR-048(a)–(d), huy hiệu "Lệch đối chiếu" + pipeline fail; AC4 nhãn "tạm tính" | LO-85, 91 | 18.5, 18.8.4 | A1–A7, T4, T5, CLK-3 | ✔ (UI là VS2) |
| **US-109** Tạm dừng/tốc độ (tập lái) | AC1 Tạm dừng/1x/4x, online không có; AC2 pause đóng băng `responseWindowTicks`; AC3 4x không bỏ sót sự kiện, hash bằng nhau; AC4 tự giảm 1x khi sự cố **(v1.1: mặc định tự tạm dừng, DEC-162, chờ O-13)** | LO-91 | hash | CLK-4, DET-2, **INC-11** | ✔ (AC4 mới chờ O-13) |
| **US-112** Giới hạn khách hiển thị (VS1: cap cứng) | AC1 cap 30 (VS1); AC2 "X/Y" từ Sim; AC3 cap 15 vs 30 ⇒ hash/Ledger giống hệt; AC6 bỏ về/lỗi TT/hết hàng luôn vẽ; AC4 preset khi FPS < sàn 3 s | không trực tiếp (§30.6) | BR-051; DET-2 | DET-2, UI-2, PERF-1 | ✔ (LOD đầy đủ + AC7 lớp phụ đầy đủ là VS4) |
| **US-113** Giờ game + buổi + giờ mở kế | AC1 `GameClock` từ Sim; AC2 giờ mở kế sai số 0; AC3 quy đổi thực (1 tick = 10 s); AC4 qua nửa đêm: `day` +1, nhãn Tối liền mạch, báo cáo theo `(dayIndex, period)` | LO-93, 96 | DEC-120; 18.8.6 | CLK-1, CLK-2, CLK-3, UI-4 | ✔ |
| **US-114** Cảnh đổi buổi mượt | AC1 4 bộ ánh sáng khớp Art Bible/`phase2/02` §8A; AC2 nội suy ≥ 30 phút game, không ΔL đột ngột `[GIA DINH: Designer]`; AC3 persona/trang phục/âm theo `period` Sim; AC4 không đổi hash | LO-96 | `phase2/02` §8A.3 (11 khóa) | UI-3, DET-2 | ✔ (ngưỡng ΔL: Designer chốt, không chặn test) |
| **US-115** Nhu cầu theo buổi (VS1: hồ sơ cố định) | AC1 tỷ trọng theo buổi khớp bảng Economist trong `ε`; AC3 món/quầy theo buổi; AC4 tổng 4 buổi = tổng ngày sai số 0 | LO-93, 95 | 18.7.2, 18.8.6–18.8.7 (34,9/29,2/51,3/44,2) | T10, T11, CLK-3 | ✔ (bảng `FnbFormat` × buổi đầy đủ là VS3) |
| **US-117** Tạm dừng/tăng tốc, buổi vẫn đúng | AC1 pause đóng băng `GameClock`; AC2 1x/4x cùng hash; AC3 replay (VS4) | không trực tiếp | hash | CLK-4 | ✔ |
| **US-123** Tình huống khác nhau giữa người chơi/thời điểm, tái lập được (v1.2) | AC1 0 cặp trùng + I1–I7; AC2 tái lập/hoán vị; AC3 1 `ScenarioDrawn`/ngày, χ²; AC4 tải lại không re-roll; AC5 sự kiện có tên, không lộ số; AC6 công bằng `d, s, ω_w`; AC7 chế độ D giữ golden, đối chiếu có điều kiện; AC8 avatar/camera/tốc độ; AC9 không chia 0 | LO-85, 88, 91 | `01` §18.11.1–18.11.7; Ví dụ 6 | T-S1..T-S4, T-S7, T-S8, TC-123-01..07 | **Có điều kiện:** `ScenarioGenerator` + `DeriveRegion` chưa code. *(v1.3: INFO-4 đã thống nhất, vector ghim ở T-S1)* |
| **US-124** Phủ bài học A/B (v1.2) | AC1–AC4 ngưỡng DEC-173; AC5 cửa sổ 23 ngày; AC6 Director không đổi phân phối; AC7–AC8 telemetry "xảy ra"/"đã thấy"; AC9 không cổng ≤ 14 ngày; AC10 c ≥ 2; AC11 tập id cố định, M | LO-85, 91 | `01` §18.11.4; DEC-173, DEC-177 | T-S5, T-S6, TC-124-01..05 | **Có điều kiện:** `LoadBand` High 90% → 80% (DEC-177) trước TC-124-04 |

**Chưa có Test Case VS1 cho:** US-101 (VS2), US-104, US-111 đầy đủ (VS2), US-105 (VS3), US-110 (VS3/VS4 — O-4), **US-125 (VS2; TC-125-01/02 đã viết sẵn ở §4.3, chạy ở VS2)**.

## 7. Quy trình bàn giao và báo cáo

1. Mỗi bước VS1.x Tech Lead bàn giao gói (Điều lệ 4.2): phạm vi thay đổi, lệnh chạy (`dotnet test`, `street.html?replay=…`/`?gateway=…`), dữ liệu mẫu, rủi ro đã biết, **số đo thật**. Tester chạy ngay, không đợi gom.
2. Bug Critical/Blocker **chặn bàn giao** (quyền QA); trả Tech Lead sửa rồi chạy lại hồi quy. Mọi bug ghi `BUG-xxx`, mã INC canonical, TC liên quan.
3. Test Summary Report mỗi bước gồm: tổng/đạt/hỏng, tầng A (0/0), bảng Δ phân rã nếu lệch, số đo thật, rủi ro còn mở; **không** tự nghiệm thu nghiệp vụ (BA làm UAT).
4. Tester báo BA ngay khi một oracle của Economist có vẻ sai (ví dụ số tính tay lệch) — BA chuyển Economist; không sửa oracle tại chỗ.
5. Sau VS1.4 và VS1.8: BA mời Playtester/chủ dự án xem (điểm nhìn thấy); phản hồi quay về BA.

## 8. Ngoài phạm vi và rủi ro đã biết

- **Ngoài phạm vi VS1:** click khách/panel hành trình (US-101), 2 camera (US-104), khôi phục snapshot+delta đầy đủ (US-111), Region thật, đối thủ (US-105), INC-02..09, replay (US-110), LOD đầy đủ, kênh public/owner với 60 client, mobile.
- **Rủi ro cho test:** (1) fixture `N_region` ép = 4 khác mặc định khu ĐH (`φ` = 1/9) — INC-01 không tự phát sinh nếu Tester dùng nhầm cấu hình mặc định (xem `01` 18.8.7); (2) ví dụ 1–3 thuộc cấu hình `n_street` = 4, ví dụ 4 thuộc fixture — **không trộn** hai cấu hình; (3) tỷ lệ "≈ 40% ngày thứ Tư / ≈ 74% thứ Sáu có INC-01" (F1, Erlang-4) là ước lượng `[GIA DINH]`, kiểm bằng chế độ S, không dùng làm cổng cứng (v1.0 ghi "≈ 50% / > 95%" — sai, đã bỏ); (3b) **không** dùng replay F3 (`inc01`, ép I = 600) làm bằng chứng cho trải nghiệm chơi thật — dùng F1 cho nghiệm thu, F2 cho dạy học (Mục 2.2); (4) tầng B ở chế độ S 1 hạt giống chỉ là smoke test; (5) `T_max` = 240 phút là số tạm của BA (BR-056, Economist xác nhận P2); (6) ngưỡng ΔL chuyển buổi là số tạm của Designer.
- **Điều kiện đầu vào đã có/chưa có (xem `06` §7):** O-7 (màu `styles.css`) cần trả lời trước VS1.4; O-1 (baseline nhu cầu) trước VS1.7; không điểm nào của chủ dự án chặn bắt đầu VS1.1.

---

**Changelog.** v1.2 (2026-11-26): chốt INFO-1..3 của `src/TEST_REPORT_VS1_5B.md` §10 — **T19** (a) sửa chữ: `τ_min = start+30` hoặc `k+10` khi đòn bẩy công suất áp dụng ở k (khớp T21; DEC-180), (b) cửa sổ đóng `[T−600; T]` (DEC-179), (f) hòa ở tick đóng cửa ⇒ Player/Auto (DEC-178); thêm **TC-INC-12** (điểm hòa đóng cửa) và **TC-INC-13** (biên 600 s) — DEC-178/179 chờ Economist xác nhận; **Ví dụ 6** (ρ = κ·`I_eff`, 3 tổ hợp); **§4.1** hai loại dung sai; **§4.2 T-S1..T-S8** (kèm điều kiện INFO-4); **§4.3 TC-123-01..07, TC-124-01..05, TC-125-01/02**; exit VS1.7 (thêm INC-12/13, T-S1..T-S8, BUG-022) và VS1.8; ma trận US-123/124, US-125 ghi VS2. v1.1 (2026-11-25): Ví dụ 4 (3,75 / 4,025 / 6,25 phút); T6 (số đúng, c ≥ 2 dùng Erlang-C), thêm T13–T22 (T15 = 13,95% ±1,5 điểm %, công thức cũ 25% = cận trên; T19–T22 INC-01); TC-INC-1 (≈ 40% / ≈ 74%), TC-INC-4 viết lại (kết thúc theo 10 phút không lượt bỏ + sàn 30, Expired chỉ khi đóng cửa), thêm TC-INC-8 (BUG-017), -9 (BUG-018), -10, -11; Mục 2.2 fixture F1/F2/F3; exit VS1.5/VS1.7, rủi ro (3), ma trận US-100/102/103/109. v1.0 (2026-11-23): bản đầu.

*Hết Test Plan khung VS1 v1.2. Tester mở rộng thành Test Case chi tiết (bước thực hiện, dữ liệu, kết quả mong đợi) và nộp Test Plan đầy đủ cho BA trước khi VS1.3 bàn giao.*
