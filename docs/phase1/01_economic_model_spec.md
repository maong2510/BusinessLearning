# CAPITAL PULSE 3D — ECONOMIC MODEL SPEC (Đặc tả Mô hình Kinh tế)

| Trường | Giá trị |
| :--- | :--- |
| **Tài liệu** | Economic Model Spec — Đặc tả Mô hình Kinh tế & Tài chính |
| **Phiên bản** | **v0.10.7** |
| **Chủ sở hữu** | Chuyên gia Kinh tế (Economic Expert) |
| **Ngày** | 2026-11-26 |
| **Trạng thái** | Draft — Phase 1 Vòng 1K-h (v0.10.7: **luật giá tại quầy PRC-1 đóng BUG-025, lượt bỏ vì giá không vào $W_{10}$, giữ quota ở chế độ S, chốt bảng chi phí Beverage ($c_{pack,takeaway}=2.000$), xác nhận ranh LoadBand 70%/80%** — §18.12) và Vòng 1K-g (v0.10.6: **xác nhận DEC-178/179, sửa chữ T19(a) theo DEC-180, thống nhất công thức hạt giống $S_c$ theo code `ScenarioSeed` (INFO-4), đổi mã DEC-123..127 → DEC-168..172** — §18.10.3, §18.11.2, §18.11.5) và Vòng 1K-f (v0.10.5: **phân phối tình huống ngẫu nhiên theo người chơi/thời điểm, bảo đảm phủ bài học, dẫn xuất hạt giống theo công ty, đối chiếu DEC-105 ở chế độ S** — Mục 18.11 mới + bổ sung 18.8.4; DEC-164..167 của Brief #09 Phụ lục C; DEC-168..172 của Economist) và Vòng 1K-e (v0.10.4: **sửa lỗi công thức hàng đợi thiếu hệ số ρ** ở 3.2/18.8.7/18.9.3, oracle T15 có phản hồi (điểm bất động), quy tắc kết thúc + fixture INC-01 — Mục 18.10 mới, trả lời SPEC GAP #1–#3 của `src/HANDOFF_VS1_5.md` §6) và Vòng 1K-c (v0.10.2: đồng bộ theo `06_doi_chieu_pho_song_dong.md` — INC-01..09, Mục 18.8) và Vòng 1K-b (v0.10.1: Mục 18.7 "Buổi trong ngày", DEC-115..119 của Brief #09 Phụ lục A, DEC-120..122 của Economist) và Vòng 1K (tích hợp Scope Change Brief #09 "Phố sống động": Mục 18 mới — mô hình sinh khách, quyết định vào quán, hành vi trong quán + thanh toán, danh mục 8 sự cố, đối chiếu DEC-105; DEC-110..114 — xem CHANGELOG v0.10) và Vòng 1J (sửa mâu thuẫn nội bộ 17.6.4 vs 17.6.5 về `CM_delivery` thường vs `CM_delivery^eff` khi tính `CMLoss_capacity,delivery` — xem CHANGELOG v0.9.3) và Vòng 1I (chốt dứt điểm việc treo ở `00_ban_phac_thao_tong_hop.md` Mục 7#6: hệ số tranh chấp hàng đợi bếp dùng chung `kitchenCapacityContention` theo từng `FnbFormat`, công thức `CapacityMax`/`CapacityDemand`/`Utilization` và hệ quả SLA-miss/balking — Mục 17.6 mới, DEC-091 — xem CHANGELOG v0.9.2) và Vòng 1H (chốt dứt điểm 4 điểm `[GIA DINH]` mà Tech Lead tự suy luận khi code `src/CapitalPulse.Sim` — xem CHANGELOG v0.9.1) và Vòng 1G (tích hợp Scope Change Brief #07 — Đa dạng định dạng F&B & Kênh phục vụ linh hoạt — vào Mục 17: tham số định hướng 5 `FnbFormat`, công thức $CM$ tách theo `OrderChannel` (Dine-in/Takeaway/Delivery), ví dụ số Quán lẩu vs Quán ăn vặt ở cùng tỷ trọng giao hàng 40%, exploit mới — xem CHANGELOG v0.9; kế thừa toàn bộ các quyết định chốt ở Vòng 1D, 1E, 1F và Vòng 2) |
| **Tài liệu nguồn** | `kich_ban_game.md` (Game Vision Document — CHỈ ĐỌC); `docs/phase1/00a_brief_the_gioi_online.md` (Scope Change Brief #01); `docs/phase1/00b_brief_da_tien_te.md` (Scope Change Brief #02); `docs/phase1/00c_brief_ngon_ngu.md` (Scope Change Brief #03); `docs/phase1/00d_brief_von_va_thoi_gian.md` (Scope Change Brief #04 — Vòng 1D); `docs/phase1/00e_brief_dia_ly_thuc.md` (Scope Change Brief #05 — Vòng 1E); `docs/phase1/00f_brief_da_mo_hinh_kinh_doanh.md` (Scope Change Brief #06 — Vòng 1F); `docs/phase1/00g_brief_da_dang_fnb_va_giao_hang.md` (Scope Change Brief #07 — Vòng 1G); `docs/phase1/02_learning_design_spec.md` (đối chứng 5 phát hiện của Giảng viên) |
| **Phạm vi** | MVP Phase 1: **thế giới chia sẻ (shared world) 1 quận, 24–60 người chơi đồng thời**, server-authoritative; ngành cà phê/đồ uống + bánh nhẹ; 6 tháng game. Chơi đơn = chế độ tập lái với NPC đóng thế. |
| **Người đọc đích** | Tech Lead (cài đặt), Tester (tính tay kiểm chứng), Giảng viên & BA (thiết kế bài học/UI), Vận hành viên shard (economy ops) |

---

## CHANGELOG v0.10.7 (Vòng 1K-h — trả lời BUG-025 và mục INFO của `src/TEST_REPORT_VS1_6.md`; 2026-11-26)

Một luật mới (PRC-1), một số đổi ($c_{pack,takeaway}$ của Beverage 4.000 → 2.000), còn lại là xác nhận. **Hành vi golden không đổi** (golden không có lệnh đổi giá ⇒ PRC-1 luôn chấp nhận; chi phí Ledger không nằm trong hash). Đề nghị BA cấp mã DEC (số trống từ 181) cho C-85, C-86, C-88.

| # | Thay đổi | Mục |
| :--- | :--- | :--- |
| C-85 | **Luật PRC-1 (đóng BUG-025):** tại `OrderPlaced`, cùng một lần đọc $p_{now}$ = giá niêm yết hiệu lực của quán: chấp nhận ⇔ $p_{now}\le B_i$ (đúng biến ngân sách dùng ở lọc lúc sinh/tìm lại) ⇒ khóa $p_{now}$; ngược lại khách rời quầy, `BalkedInQueue{PriceTooHigh}`, không vé, không bút toán. Không rút RNG, không tiêu quota. Bác phương án "khóa giá lúc vào hàng" (có lý do) | 18.12.1–18.12.3 |
| C-86 | **INC-01:** lượt rời vì `PriceTooHigh` **không** tính vào $W_{10}$ (sửa chữ "`BalkedInQueue` mọi lý do" ở 18.10.3 thành tập lý do liệt kê) | 18.10.3, 18.12.4 |
| C-87 | **Chế độ S giữ `QuotaAllocator`** cho persona/kênh/phương thức thanh toán/phía sinh/tìm lại (không đổi golden; không có lý do kinh tế để đổi); điều kiện chuyển sang `CounterRng`; dung sai T3 khi đo tại `OrderPlaced` | 18.12.6 |
| C-88 | **Bảng chi phí Beverage:** xác nhận $c_{ing}=16.000$, $\psi=650$ bp, $c_{pack,dinein}=0$, $\mu$ 110/210 bp; **sửa** $c_{pack,takeaway}$ $4.000\to\mathbf{2.000}$ (số riêng của ly nước 4.2 thắng mặc định chung 17.2) ⇒ $CM_{takeaway}=30.602{,}5$ = đúng ví dụ 4.2 | 18.12.7 |
| C-89 | **Xác nhận LoadBand:** Low $\rho<0{,}70$, Mid $[0{,}70;0{,}80)$, High $\ge0{,}80$ (= lớp L/M/H của 18.11.3); chứng minh dấu lãi ròng ở hai ranh vẫn giữ khi CM thật của fixture thấp hơn 34.500 đ | 18.12.8 |

## CHANGELOG v0.10.6 (Vòng 1K-g — trả lời E-19/E-20 của `06` §6.8 v1.3 và INFO-1..4 của `src/TEST_REPORT_VS1_5B.md` §10; 2026-11-26)

Không đổi số kinh tế, tham số hay luật nào; không đổi hash golden. Hai vector ghim mới cho T-S1 do Economist tính bằng chương trình C# độc lập (không dùng `src/`), đồng thời tái lập được hai vector ghim sẵn có của code.

| # | Thay đổi | Mục |
| :--- | :--- | :--- |
| C-80 | **Xác nhận DEC-178:** ở đầu tick đóng cửa, điều kiện kết thúc tự nhiên ($W_{10}=0\wedge\tau\ge\tau_{min}$) xét trước ⇒ Player/Auto; Expired chỉ khi điều kiện chưa thỏa. Khớp engine (`IncidentTickStart` trước `CloseStoreIncidents`), Tech Lead không phải làm gì | 18.10.3 mục 3 |
| C-81 | **Xác nhận DEC-179:** $W_{10}$ đếm lượt bỏ có $0\le T-s\le600$ s, một định nghĩa cho cờ/severity/kết thúc; ở đầu tick, cửa sổ này đúng bằng 10 tick trọn; có ví dụ số. Khớp engine | 18.10.3 |
| C-82 | **Sửa chữ T19(a) theo DEC-180:** $\tau_{resolve}\ge\tau_{min}$ ($t_{start}+30$, hoặc $k+10$ khi `ADD_STAFF` áp dụng ở $k$); thêm (f) cho DEC-178. Không đổi luật | 18.10.3 bảng T19 |
| C-83 | **INFO-4 — thống nhất công thức hạt giống:** dùng **bản code** `ScenarioSeed.Derive` = 4 lần `Mix`, miền "SCEN", khóa tick; $S_{c,D}$=`ForDay(w,c,D,Base)` (gieo lại chỉ ở ranh ngày), $L_c$=`Derive(w,c,Load,0)` cho vector kịch bản, $L_r$ miền "REGN" cho thời tiết (Tech Lead thêm). Bỏ công thức `Derive(worldSeed ⊕ "COMPANY1", companyId)` của v0.10.5 (C-77). Cấm gieo lại bằng `ForMoment` lúc tải lại/kết nối lại (lỗ hổng save-scum). Vector ghim cho T-S1 | 18.11.2 (mã tham chiếu), 18.11.5, 18.11.7 T-S1, 18.11.8 |
| C-84 | **Đổi mã DEC-123..127 → DEC-168..172** theo `06` §1.4–§1.5 (nội dung không đổi); ghi chú đầu §18; hàng BA 18.11.8 ghi BR-064..066. Kiểm: `grep "DEC-12[3-7]"` trong tệp này chỉ còn ở ghi chú đổi mã | 0, 18, 18.11 |

## CHANGELOG v0.10.5 (Vòng 1K-f — tình huống chơi ngẫu nhiên theo từng người chơi và từng thời điểm; Brief #09 Phụ lục C, DEC-164..167)

Mọi số ở Mục 18.11 do Economist **tự mô phỏng bằng chương trình C# riêng** (bộ sinh tình huống số nguyên dùng đúng `SplitMix64`/`CounterRng` của `src/`; mô phỏng hàng đợi 1 nhân viên đã **hiệu chuẩn lại đúng bảng 18.8.7/18.10.4**: ngày có INC-01 40,3% / 73,1% / 97,3% so với 40% / 74% / 96%). `[GIA DINH]` = chưa có số liệu thật.

| # | Thay đổi | Mục |
| :--- | :--- | :--- |
| C-74 | **Mô hình phân phối tình huống (S).** Mọi tình huống gói trong một vector theo (công ty, ngày): $I_{eff}=d\,[\,I_{base}(N)\,\nu\,s\,\omega_w\,\omega_{ord}\,]+\Delta I$ và $\rho_{đỉnh}=\kappa\,I_{eff}$ ($\kappa=0{,}0017025$ cho fixture VS1). Nguồn biến thiên: $N_{region}$ (11 giá trị, 3–13, kỳ vọng $\varphi$ +4,6%, 84% khối lượng trong $\varphi\pm30\%$) + trôi ±1 mỗi 30 ngày, nguyên mẫu phân khúc (3), thời tiết (5 trạng thái 2.6, dùng chung theo vùng), $\omega_{ord}$ (5 mức), **ngày cao điểm có lịch** (1/12 ngày, lưới có nhiễu) và **ngày đông vừa** (25%). Mọi bảng là số nguyên ppm/bps, không float trong Sim | 18.11.1–18.11.3 |
| C-75 | **Phát hiện: chỉ dựa $d,s,\omega_w$ và $\varphi\pm30\%$ thì KHÔNG phủ bài học.** Mô phỏng 20.000 người chơi × 45 ngày: người chơi gặp ít nhất một ngày INC-01 mà đòn bẩy `ADD_STAFF` có lời ($\rho_{đỉnh}\ge0{,}8$) chỉ **22,0%** sau 30 ngày (13,9% nếu cắt cứng $N\in[6;11]$). Lý do: mặc định $N=8\Rightarrow\rho_{đỉnh}=0{,}33$; muốn $\ge0{,}8$ cần nhu cầu gấp 2,4× — không thể từ $d$ ($\le1{,}22$), $s$ ($\le1{,}18$), $\omega_w$ ($\le1{,}05$) | 18.11.4 |
| C-76 | **Cơ chế bảo đảm phủ không đổi hazard/hạt giống:** lịch **ngày cao điểm** theo *lưới có nhiễu* (mỗi khối 12 ngày đúng 1 ngày cao điểm, vị trí rút từ hạt giống công ty) ⇒ khoảng cách giữa hai ngày cao điểm **$\le23$ ngày — bảo đảm tất định**; biên từng ngày vẫn đúng $1/12$. Kết quả: $\ge$ 1 tình huống "nên thuê" trong 21 ngày game: **96,9%** (21 ngày), **99,4%** (30 ngày) người chơi; cả hai loại tình huống trong 30 ngày: **83,8%** (86,8% khi tính INC-04), 45 ngày: **93,5%** (95,4%). Không có lưới (rút i.i.d.) chỉ 92,4% ở 30 ngày | 18.11.4 |
| C-77 | **Dẫn xuất hạt giống:** $S_c=\text{Derive}(\text{worldSeed}\oplus\text{DOM\_COMPANY},\,\text{companyId})$ cho mọi stream/`CounterRng` của công ty; thời tiết $S_r=\text{Derive}(\text{worldSeed}\oplus\text{DOM\_REGION},\,\text{regionId})$ dùng chung theo vùng; khóa thời gian = `dayIndex`. 7 loại `StreetRngKind` mới (9..15, chỉ thêm cuối). Kiểm độc lập: hệ số tương quan RMS giữa 200 công ty liền kề = 0,0512 (lý thuyết 0,0500; mô phỏng tham chiếu `System.Random` 0,0512); Hamming 31,96/64; $\chi^2(N_{region})=4{,}73$ | 18.11.5 |
| C-78 | **Đối chiếu DEC-105 chế độ S:** kiểm thử **có điều kiện theo vector tình huống đã ghi** (dung sai giữ nguyên 18.8.4); kiểm thử **không điều kiện** bắt buộc dung sai rộng hơn vì $CV_\Omega\approx0{,}91$ (đo) — thêm 4 dòng vào 18.8.4. Oracle D (F1/F2/F3) giữ nguyên; F1/F2/F3 là các điểm phân vị ≈ 84% / 94% / 99% của $\rho_{đỉnh}$ theo ngày | 18.8.4, 18.11.6–7 |
| C-79 | Việc cho Tech Lead / Giảng viên / BA / Tester; câu hỏi mở O-ECO-4..9 (trong đó **chọn ý nghĩa của "$\pm30\%$ của $\varphi$"** và **chi phí "ngày thường chỉ còn ≈ 54% nhu cầu"**) | 18.11.8–9 |

## CHANGELOG v0.10.4 (Vòng 1K-e — sửa công thức hàng đợi thiếu hệ số ρ; oracle T15 có phản hồi; quy tắc kết thúc + fixture INC-01)

Nguồn: SPEC GAP #1–#3 của `src/HANDOFF_VS1_5.md` §6 (Tech Lead đối chiếu engine / Pollaczek–Khinchine / mô phỏng tham chiếu). Economist **đã kiểm chứng độc lập** (tính tay + C# riêng, Mục 18.10.1): **Tech Lead đúng về W_q và T15**; về tần suất INC-01, nhận định "bị đánh giá thấp" **không đúng nguyên văn** (hai sai số ngược chiều — xem C-71).

| # | Thay đổi | Mục |
| :--- | :--- | :--- |
| C-68 | **SỬA LỖI công thức $W_q$.** Sakasegawa (1977) là xấp xỉ của **$L_q$** (số khách chờ), không phải $W_q$. Bản cũ đặt $L_q\,t_s/c$ làm $W_q$ nên **thiếu thừa số $1/\rho$** ⇒ $W_q^{cũ}=\rho\,W_q^{đúng}$ với **mọi $c$** (thấp hơn 40% ở ρ=0,6; 25% ở 0,75; 10% ở 0,9). Đúng: $W_q=L_q/\lambda=\dfrac{\rho^{\sqrt{2(c+1)}-1}}{c(1-\rho)}t_s^{eff}$; $c=1$ ≡ M/M/1 $\rho\,t_s/(1-\rho)$ (= Pollaczek–Khinchine với $CV_s=1$). Phát biểu "sai số <10% so với Erlang-C" chỉ đúng cho $c\le2$ ⇒ ghi lại bảng sai số thật và quy định oracle $c\ge2$ dùng **Erlang-C** | 3.2, 18.5.4 (T6), 18.10.1 |
| C-69 | **Số mới ở fixture 16:00** ($\rho=0{,}60$, $t_{prep}=2{,}5$): $W_q=\mathbf{3{,}75}$ phút (~~2,25~~), $W_{pre}=\mathbf{4{,}025}$ (~~2,525~~), $\mathbb E[W]=\mathbf{6{,}25}$ (~~4,75~~). Ví dụ 3.2 ($c=2$): $W_q=\mathbf{1{,}48}$ phút (~~0,96~~; Erlang-C đúng 1,42), $\mathbb E[W]=\mathbf{3{,}44}$ (~~2,92~~). Kiểm chéo nội bộ: $\hat W$ của 18.2(b) cho $c=1$ có $\mathbb E[\hat W]=t_s/(1-\rho)=6{,}25$ phút — khớp bản **mới**, lệch 24% với bản cũ | 3.2, 18.8.7, 18.9.3 |
| C-70 | **T15 (xác suất bỏ hàng):** công thức 18.9.3 cũ ($25{,}1\%$) là **cận trên** vì bỏ qua phản hồi "người bỏ làm hàng ngắn đi". Oracle mới = **điểm bất động của khối lượng công việc** (đóng, chuỗi hội tụ nhanh): $\mathbf{13{,}95\%}$ ở fixture (dịch vụ mũ, oracle $CV_s=1$); chế độ chơi: Erlang-4 ≈ $10{,}8\%$, cố định ≈ $9{,}0$–$9{,}2\%$ (mô phỏng tham chiếu). Dung sai **±1,5 điểm %** (thay ±5). Engine 14,31% / tham chiếu 14,40% **đạt** | 18.9.3, 18.9.5 (T15), 18.10.2 |
| C-71 | **INC-01 — quy tắc kết thúc mới** (thay "hàng $<L_{tol}$ liên tục 10 phút": với $c=1$ hàng nhìn thấy $\ge4$ chỉ ở 0,1–0,3% số tick ⇒ 95–98% sự cố kết thúc sau đúng 10 tick, **1 phút thực** ở shard online ⇒ không ai kịp phản ứng): (i) sống **tối thiểu $responseWindowTicks=30$**; (ii) kết thúc khi **không còn lượt bỏ về nào trong 10 tick gần nhất**; (iii) nếu người chơi đã chọn đòn bẩy ở tick $k$: **quan sát tối thiểu đến $k+10$**; (iv) `Expired` chỉ còn khi quán đóng cửa. **Tần suất cờ mới** (mô phỏng độc lập, $c=1$, đỉnh ρ=0,60/0,75, thứ Tư/thứ Sáu): Erlang-4 **40%/74%** ngày; dịch vụ mũ 70%/93%; cố định 26%/60% (~~"≈50% / >95%"~~ — đúng ngẫu nhiên chỉ với dịch vụ mũ). Lượt bỏ trung bình/10 phút ở đỉnh: **0,34** (~~0,60–0,67~~) | 18.8.1, 18.8.7, 18.10.3 |
| C-72 | **Fixture INC-01 hai tầng** + kinh tế đòn bẩy (+1 nhân viên thời vụ 240 phút $=180.000$ đ chỉ có lời khi $\rho_{đỉnh}\gtrsim0{,}8$): $N_{region}=4$ (I=360) giữ cho nghiệm thu **cơ chế phát sinh**; $N_{region}=3$ (I=450), thứ Sáu ($\rho_{đỉnh}=0{,}94$) cho **dạy học/replay**; $N_{region}=2$ (I=600, ρ=1,25) hạ xuống "chỉ replay trình diễn". Phát hiện: với $c=1$, balking ở cửa ($L_{tol}=4$) gần như không hoạt động (≤0,4% số lượt bỏ) | 18.8.7, 18.10.4 |
| C-73 | Danh sách việc hệ quả cho Tech Lead / Tester / BA / Giảng viên (oracle nào đổi, test nào sửa); câu hỏi mở O-ECO-1..3 | 18.10.5 |

## CHANGELOG v0.10.3 (Vòng 1K-d — chốt BUG-010 và spec gap #5, #7 của `src/TEST_REPORT_VS1_2_VS1_3.md`)

| # | Thay đổi | Mục |
| :--- | :--- | :--- |
| C-65 | **18.9 mới.** Đồng hồ kiên nhẫn: từ `EnterConfirmed` tới `PrepStarted` (gồm chờ ghế, hàng, lúc ở quầy); $T_i=T_{min}(1{,}5)+\text{Exp}$, trần 45 phút; hạn sau bắt đầu làm $t_{enter}+T_i+t_{make}$. "Chờ ghế không giới hạn" = **lỗi**. Giữ chỗ ghế **trước** quầy gọi món (loại bỏ trạng thái "đã gọi chưa có ghế"). Không bao giờ trả tiền trước ⇒ bỏ chờ không hoàn tiền/không bút toán | 18.9.1–18.9.2 |
| C-66 | `t_prep` vs trạm tách: layout **Combined** (VS1, end-to-end $t_{prep}=2{,}5$) và **Split** (bếp dùng $t_{make}=1{,}957$); `PrepStarted` = `DequeueNext`; oracle $W_{pre}=W_q+t_{ord}$ và $\Pr(\text{bỏ hàng})$ đóng (25,1% ở fixture, thay ≈28% của 18.8.7) **[v0.10.4: cả hai con số $W_q$ (2,25) và 25,1% đều SAI/cận trên — thay bằng 3,75 phút và 13,95%, xem C-68/C-70]** | 18.9.3 |
| C-67 | Ví dụ tay 3 kết cục + biến thể L1; test T13–T18; kẹp $t_{dwell}\le150$ phút; **golden VS1.3 sẽ đổi** | 18.9.4–18.9.5 |

## CHANGELOG v0.10.2 (Vòng 1K-c — đồng bộ theo `06_doi_chieu_pho_song_dong.md`, việc E-1..E-12 và B-1)

| # | Thay đổi | Mục |
| :--- | :--- | :--- |
| C-61 | Mã sự cố sang canonical **INC-01..09**: INC-07 = Chuỗi phản hồi uy tín; **INC-08 mới** = Quán bên cạnh khuyến mãi (tham số + ví dụ, chỉ KPI); Hỏng thiết bị → **INC-09** (`enabled=false`); sửa DEC-113, danh sách "sự cố lớn", gợi ý thứ tự mở khóa (nay theo U0..U5) | 18.0, 18.4, 18.6 |
| C-62 | **18.8 mới**: `responseWindowTicks` + `DefaultResponse` cho từng INC (INC-01 = 30 tick / "không làm gì"); độ trễ uy tín bất đối xứng (`α↓`=0,02, `α↑`=0,01); xác nhận trần Giảng viên không méo phân phối; ε tầng B ở chế độ D/S; `T_grace`=25 phút, `lastOrderMinutes`; **quy tắc `dayIndex`**; dung sai nhu cầu theo buổi; **bảng số fixture VS1 `Beverage`** (có `FitMilli[24]`); `PaymentTiming` theo `FnbFormat`; xác nhận giờ mở Lẩu 11:00–23:00 | 18.8 |
| C-63 | Sửa hai điểm phát hiện khi lập fixture: (i) **reneging chỉ đo trên thời gian chờ trước `PrepStarted`** (nếu đo cả thời gian chế biến thì ~30% khách bỏ về ngay cả khi hàng rỗng); (ii) tính bảo toàn tổng ngày của $Fit$ (18.2c) chỉ đúng bậc nhất khi $\Pr_{MNL}$ nhỏ — ở chế độ bão hòa (quán duy nhất, $\Pr>0{,}5$) oracle phải dùng MNL theo giờ (T10b), dung sai T9 ±5 điểm % không áp dụng | 18.8.6, 18.8.7 |
| C-64 | Ghi chú $n_{street}$ = số quán mô phỏng, "≤ 60 agent" là mục tiêu nội dung (DEC-146/148); câu hỏi mở (a),(c),(d) gắn `[CHỜ CHỦ DỰ ÁN]` O-1/O-2/O-3/O-5 | 18.0, 18.1.1 |

## CHANGELOG v0.10.1 (Vòng 1K-b — Brief #09 Phụ lục A: thời gian theo buổi Sáng/Trưa/Chiều/Tối, DEC-115..119)

| # | Thay đổi | Mục |
| :--- | :--- | :--- |
| C-57 | **18.7 Buổi trong ngày**: chốt ranh giới 4 buổi (giữ đề xuất 05–10:59 / 11–13:59 / 14–17:59 / 18–04:59, thêm nhãn phụ Tối sớm/Đêm khuya), tỷ trọng $h$ theo buổi ($18{,}2/17{,}0/32{,}5/32{,}3\%$), **DEC-120** | 18.7.1 |
| C-58 | Bảng buổi × `FnbFormat`: hệ số nhu cầu $\kappa_{f,b}$ (bảo toàn tổng ngày), giờ mở mặc định, phân khúc chủ đạo, món theo buổi, hệ số giỏ $a_b$, mật độ đi phố, tilt cuối tuần (mặc định tắt), **DEC-121** | 18.7.2–18.7.5 |
| C-59 | **Sửa lỗi bảo toàn ở 18.2(c)**: phần dư $1-pc_f$ rải trên giờ **mở cửa mặc định**, không phải $24-\|W_f\|$ giờ (bản v0.10 làm rơi nhu cầu vào giờ đóng cửa) | 18.2(c) |
| C-60 | Xác nhận đối chiếu DEC-105 theo buổi: oracle phải ở độ phân giải **giờ**; độ phân giải buổi **che mất** tràn công suất (Lẩu 140%: oracle buổi cho 0 miss, oracle giờ ≈31 đơn/ngày). Test T10–T12. **DEC-122** | 18.7.6 |

## CHANGELOG v0.10 (Vòng 1K — Tích hợp Scope Change Brief #09: "Phố sống động" — nhu cầu sinh từ mô phỏng khách)

Nguồn: `docs/phase1/00i_brief_pho_song_dong.md` (DEC-103..109). Nguyên tắc: **không thay công thức nào của Mục 2–4, 17**; Mục 18 chỉ *phân rã* nhu cầu ngày thành dòng khách theo tick và *tái dùng nguyên văn* MNL (2.7), Sakasegawa (3.2), balking (3.3), $CM_{ch}$ (17.2), $\theta_{f,ch}$ (17.6), `PostFnbSale` — để tổng sự kiện cấp khách hội tụ về kết quả cấp ngày. **Số DEC dùng DEC-110..114** (số lớn nhất *trong file này* là DEC-091, nhưng DEC-092..109 đã được các tài liệu khác/Brief cấp phát — dùng số đó sẽ trùng).

| # | Thay đổi | Mục bị ảnh hưởng |
| :--- | :--- | :--- |
| C-51 | Thêm **Mục 18.1 Mô hình sinh khách**: $\lambda_{street}(t)=T_{day}\,\varphi_{street}\,h\,d\,s\,\omega$, quy đổi mật độ thật (§15.4) → khách/tick, chuyển lưu lượng người đi đường ↔ xác suất vào quán qua $\iota$ (tỷ lệ có nhu cầu) × MNL × $(1-\Pr(balk))$; khách "nền" (cosmetic) bị cấm ảnh hưởng kinh tế. **DEC-110** | 18.1 (mới) |
| C-52 | Thêm **18.2 Quyết định vào quán**: MNL mở rộng 3 số hạng (độ phù hợp `FnbFormat`×giờ $\beta_F\,Fit_f$, danh tiếng $\beta_R(Rep-Rep_{ref})$, đông-nhìn-thấy $\beta_W\hat W$ + social proof), thoái hóa đúng về 2.7 ở chế độ trung tính. **DEC-111** | 18.2 (mới) |
| C-53 | Thêm **18.3 Hành vi trong quán + Thanh toán**: hành trình có nhãn tick, bỏ về (Exp-patience, balking 3.3), chọn kênh, chọn món, **phương thức thanh toán** (tiền mặt/QR/thẻ, phí $\mu_{pay}$ tách theo phương thức nhưng trung bình bảo toàn $=130$ bp), bảng nối Ledger từng bước (chỉ dùng `AccountCode` đã có). **DEC-112** | 18.3 (mới) |
| C-54 | Thêm **18.4 Danh mục sự cố khung** (v0.10.2: nay INC-01..09 theo `06` §2; ban đầu 8 loại) (xác suất theo trạng thái, hệ quả tiền/thời gian/danh tiếng, tài khoản Ledger). **DEC-113** | 18.4 (mới) |
| C-55 | Thêm **18.5 Đối chiếu DEC-105**: định lý "17.6 là cận trên của tổn thất theo giờ, bằng đúng khi tải phẳng", oracle giờ (`HourlyKitchenOracle`), thang kiểm thử T0–T9 với dung sai tường minh. **Phát hiện:** các con số tháng ở 17.6.5 (Lẩu 140%: 1.800 đơn miss, $92.767.500đ$) đúng cho tải **phẳng**; với đường cong giờ thật chúng là cận trên (≈ $47,9$ triệu đồng). **DEC-114** | 18.5 (mới); 17.6 giữ nguyên (không đổi code `KitchenCapacityCalculator`) |
| C-56 | Làm rõ 2 chỗ lệch tham chiếu của Brief #09: (i) $\theta_{balk}$/$L_{tol}$ nằm ở **Mục 3.3** (không phải 3.4; 3.4 là Layout/Nhân sự); (ii) $\mu_{pay}$ là **tỷ lệ phí MDR (bp)**, không phải tốc độ phục vụ — thời gian thanh toán dùng $t_{pay}$ tách từ $t_c$ (1.4). | 18.0 |

## CHANGELOG v0.9.3 (Vòng 1J — Sửa mâu thuẫn nội bộ 17.6.4 vs 17.6.5 phát hiện khi Tech Lead code `KitchenCapacityCalculator`)

| # | Thay đổi | Mục bị ảnh hưởng |
| :--- | :--- | :--- |
| C-50 | Chốt dứt điểm: `CMLoss_{capacity,delivery}` (đơn miss do `CapacityOverflow` — vé `PrepTicket` chưa từng `DequeueNext`, chưa tốn $c_{ing}$/$c_{pack}$) phải dùng $CM_{delivery}$ **thường** (giá bán trừ COGS/phí nền tảng/bao bì/ship, **không** trừ thêm $r_{cancel,del}$), **không** dùng $CM_{delivery}^{eff}$ — vì $r_{cancel,del}$ (17.2) mô tả 1 hiện tượng kinh tế khác hẳn: huỷ đơn **sau khi đã chế biến xong** (đã tốn nguyên liệu+bao bì, cần chiết khấu xác suất huỷ xuống còn giá trị kỳ vọng); áp $r_{cancel,del}$ lần nữa lên đơn **chưa từng được làm** là tự mâu thuẫn định nghĩa (chiết khấu một chi phí sunk-cost chưa hề phát sinh) và gây đếm thiếu (double-discount) tổn thất thật. Ví dụ số ở 17.6.5 (trước đây lấy nhầm $CM_{delivery}^{eff}=25.356,9đ$ của Quán lẩu) sửa lại dùng $CM_{delivery}=51.537,5đ$ ⇒ $CMLoss$ đổi từ $45.642.375đ$ thành **$92.767.500đ$/tháng**. Công thức ở 17.6.4 giữ nguyên (đã đúng từ đầu), chỉ bổ sung 1 câu cảnh báo tường minh chặn nhầm lẫn tương tự về sau. | **17.6.4, 17.6.5** |

## CHANGELOG v0.9.2 (Vòng 1I — Chốt dứt điểm `kitchenCapacityContention` theo từng `FnbFormat`, trả lời `00_ban_phac_thao_tong_hop.md` Mục 7#6)

Nguồn yêu cầu: `docs/phase1/00_ban_phac_thao_tong_hop.md` Mục 7#6 — "Hệ số tranh chấp hàng đợi bếp dùng chung (`kitchenCapacityContention`) phải khác nhau theo từng `FnbFormat`, không đồng nhất — Tech Lead/BA cần chốt số cụ thể trước khi code `KitchenQueue`". Playtester xác nhận dòng cảnh báo text gắn cứng ở demo không truyền tải được bài học — cần cơ chế thật để người chơi tự "aha" từ số liệu, không phải đọc một dòng chữ. Mục tiêu: cho Tech Lead đủ công thức + tham số để lập trình `KitchenQueue`/`PrepTicket` thật, tái dùng hạ tầng hàng đợi Sakasegawa đã có ở Mục 3.2 (không viết cơ chế hàng đợi mới) và công thức balking đã có ở Mục 3.4 — không chỉ mô tả định tính như Mục 17.3.3 (Vòng 1G) đã làm.

| # | Thay đổi | Mục bị ảnh hưởng |
| :--- | :--- | :--- |
| C-48 | Thêm **Mục 17.6 — `KitchenCapacityContention`: công thức & tham số theo từng `FnbFormat`**: định nghĩa hệ số chiếm dụng $\theta_{f,ch}$ (dine-in = 1,0 làm đơn vị gốc) cho cả 6 `FnbFormat`×3 `OrderChannel`; công thức `CapacityMax`/`CapacityDemand`/`Utilization` nối trực tiếp vào hàng đợi Sakasegawa đã có (Mục 3.2) qua $PrepTicket.EstimatedPrepTicks = t_{prep,f,dinein}\times\theta_{f,ch}$; công thức hệ quả vượt công suất tái dùng **đúng** công thức balking đã có (Mục 3.4) cho dine-in và ngưỡng $T_{cancel}$/`SlaMinutes` đã có (Mục 1.4, `04_technical_architecture_spec.md` §18.3) cho delivery — không phát minh cơ chế hàng đợi mới. | **17.6 (mới)** |
| C-49 | **DEC-091 (mới):** xác nhận cơ chế trên, khi áp đúng input ví dụ Lẩu/Ăn vặt ở Mục 17.3 (4.500 lượt/tháng, 40% giao hàng), tái lập **chính xác** kết quả đã công bố trước đây (Lẩu $-33{,}1\%$/tháng, Ăn vặt $+14{,}8\%$/tháng) — không lệch dù chỉ 1đ — vì 2 kịch bản đó không vượt `CapacityMax` ($\rho_{lau}=100\%$ đúng khớp, $\rho_{anvat}\approx72{,}8\%$ còn dư), nên nhánh "hệ quả vượt công suất" (SLA-miss/balking tăng thêm) chưa kích hoạt ở 2 ví dụ gốc. Thêm 1 ví dụ mở rộng (Lẩu ép 70% giao hàng) để minh hoạ nhánh vượt công suất thật sự kích hoạt, dùng làm test case cho Tech Lead. | **17.6.5 (mới)**, xác nhận không đổi 17.3 |

## CHANGELOG v0.9.1 (Vòng 1H — Chốt dứt điểm 4 điểm `[GIA DINH]` Tech Lead tự suy luận khi code `src/CapitalPulse.Sim`)

Nguồn yêu cầu: `src/README.md` mục "[GIA DINH] đã đưa vào code — cần Economist/BA xác nhận lại" (4 điểm, không tính điểm #5 về `DaysPerGameMonth=30` — điểm đó chưa thuộc phạm vi lượt này). Mục tiêu: không còn số nào "lửng lơ" trước khi Tech Lead viết `LedgerSystem`.

| # | Thay đổi | Mục bị ảnh hưởng |
| :--- | :--- | :--- |
| C-44 | **DEC-088 (mới):** xác nhận chính thức tốc độ gốc chế độ tập lái 1x = **1,0 giây thực/tick** — tính lại trực tiếp từ `04_technical_architecture_spec.md` §9 ("259.200 tick ở 32x ≈ 2,25 giờ thực" ⇒ $259.200/(2{,}25\times3.600)=32$ tick/giây ở 32x ⇒ $32/32=1$ tick/giây ở 1x, tức đúng 1,0 giây thực/tick, không có sai số dư). Đồng thời phát hiện và sửa **mâu thuẫn nội bộ** của tài liệu này: dòng "1 ngày ≈ 12 phút thực ở 1×" ở 1.1 (bản cũ) là tàn dư của giả định "1x = 12 phút/ngày" mà `04_technical_architecture_spec.md` đã tự nhận là **tính sai ở v0.3** — xoá, thay bằng 2 dòng tách riêng Online Shard (DEC-057/059) và Tập lái 1x (DEC-088 mới). | **1.1** |
| C-45 | Chốt bảng **số đơn (single-value) chính thức** cho `FnbFormatProfile` (6 `FnbFormat`): xác nhận phương pháp "lấy điểm giữa khoảng" của Tech Lead là hợp lý cho hầu hết tham số (khoảng gốc không có lý do kinh tế để lệch tâm), **trừ** 2 ô `PeakConcentrationBps` (Quán cơm, Phở văn phòng) Tech Lead đã làm tròn dư ra số % nguyên (68%/78%) trong khi đơn vị bp cho phép chính xác tới 0,01% — sửa lại đúng điểm giữa toán học **67,50%/77,50%** (6.750bp/7.750bp), không mất độ chính xác vô ích. | **17.1** |
| C-46 | Chốt chính sách làm tròn chính thức của công thức $CM$: **làm tròn độc lập từng số hạng** (`Rounding.HalfAwayFromZero` ngay sau khi tính mỗi thành phần: phí nền tảng, bao bì, phí quẹt thẻ, hao hụt, phí ship — rồi mới cộng/trừ) là đúng ý đồ kinh tế — không đổi sang "làm tròn 1 lần ở kết quả cuối" — vì mỗi số hạng tương ứng 1 dòng sổ kế toán (Ledger line) riêng biệt phải có giá trị nguyên VNĐ độc lập để `V-05` ($\sum Dr=\sum Cr$) không bị vi phạm khi ghép với `LedgerSystem` ở lượt sau. | **17.2** |
| C-47 | Chốt `PeakConcentrationBps = 0` cho `FnbFormat.Freeform` (Khác/Tự do) là lựa chọn kinh tế **đúng**, với lý do rõ ràng: baseline gốc (`kich_ban_game.md`, DEC-087) chưa từng mô phỏng khái niệm "đỉnh tập trung theo định dạng" — demand của baseline dùng đường cong giờ chung $h(\text{hour})$ ở 2.3, không phải hệ số riêng theo `FnbFormat`. `0` ở đây mang nghĩa **"không áp dụng" (N/A)**, không phải "0% doanh thu vào giờ đỉnh" — Tech Lead/BA phải đảm bảo logic dùng giá trị này có nhánh rẽ riêng cho `Freeform` (dùng $h(\text{hour})$ thay thế), không nhân trực tiếp `0` vào công thức như với 5 định dạng khác. | **17.1** |

## CHANGELOG v0.9 (Vòng 1G — Tích hợp Scope Change Brief #07: Đa dạng định dạng F&B & Kênh phục vụ linh hoạt)

| # | Thay đổi | Mục bị ảnh hưởng |
| :--- | :--- | :--- |
| C-39 | Thêm **Mục 17 — ĐA DẠNG ĐỊNH DẠNG F&B & KÊNH PHỤC VỤ LINH HOẠT**: bảng tham số định hướng cho 5 `FnbFormat` (Quán lẩu, Quán nước/Cà phê, Quán ăn vặt, Quán cơm, Phở văn phòng) — m²/chỗ ngồi, thời gian chiếm bàn, độ tập trung theo giờ (peak concentration), biên ticket trung bình, độ phù hợp giao hàng — toàn bộ đánh dấu `[GIA DINH]` vì chưa có số liệu chính thức theo định dạng (DEC-080/081/Brief #07 Mục 4). | **17.1 (mới)** |
| C-40 | Công thức $CM$ tách theo `OrderChannel`: $CM_{dinein}$, $CM_{takeaway}$, $CM_{delivery}$ — mở rộng $VC_{unit}$ gốc (Mục 4.2) với 3 biến phí riêng của giao hàng: phí nền tảng $\alpha_{plat}$ (tái dùng ký hiệu $\alpha_{app}$ đã có ở 1.5, dải 20–27% theo DEC-084/Brief #07), chi phí bao bì theo kênh $c_{pack,ch}$, và phí vận chuyển chia sẻ $\sigma_{merchant}\times Fee_{ship}$ (DEC-083/084). | **17.2 (mới)** |
| C-41 | Ví dụ số đầy đủ so sánh Quán lẩu (`deliverySuitability`=Thấp, DEC-082) vs Quán ăn vặt (`deliverySuitability`=Cao) cùng ép 40% đơn qua giao hàng: $CM\%$ từng kênh, hiệu ứng huỷ đơn/hao phí nguyên liệu theo `deliverySuitability`, và — quan trọng hơn $CM\%$ đơn lẻ — hiệu ứng **tranh chấp công suất bếp dùng chung** (DEC-085) làm lẩu lỗ cơ hội trực tiếp trên tổng $CM$ tháng còn ăn vặt không bị ảnh hưởng do công suất kiosk còn dư và thời gian chế biến ngắn. | **17.3 (mới)** |
| C-42 | Thêm 2 exploit mới liên quan giao hàng (E-28 "miễn phí ship" ăn mòn margin không giới hạn, E-29 lạm dụng chọn nền tảng phí thấp nhất bất kể SLA/trải nghiệm khách) vào danh sách lỗ hổng kinh tế, cơ chế chặn tương ứng. | **17.4 (mới)**, tham chiếu 9 |
| C-43 | Xác nhận dứt điểm **DEC-087**: `FnbFormat` không đổi số nền 4 Kịch bản đã kiểm toán ở Mục 7 — các kịch bản đó mặc định `FnbFormat = Khác/Tự do`, không hồi tố, không cần tính lại. | **17.5 (mới)**, xác nhận không đổi Mục 7 |

## CHANGELOG v0.8 (Vòng 1F — Tích hợp Scope Change Brief #06: Đa Mô hình Kinh doanh)

| # | Thay đổi | Mục bị ảnh hưởng |
| :--- | :--- | :--- |
| C-34 | Thêm **Mục 16 — ĐA MÔ HÌNH KINH DOANH**: xác nhận nhóm "Margin-based" (F&B/Retail/E-commerce) dùng nguyên công thức $CM/BEP/CCC$ đã có ở Mục 4-7, bổ sung công thức riêng Retail (shrinkage thay hao hụt bếp, $DIO$ danh mục SKU lớn) và E-commerce (phí vận chuyển, tỷ lệ hoàn trả, Conversion Rate, CAC quảng cáo số) kèm ví dụ số từng ngành. | **16.1 (mới)** |
| C-35 | Hoàn thiện bộ công thức MỚI nhóm "Capacity-based" (Dịch vụ cá nhân) từ 4 công thức nền ở Brief #06 Mục 4.2 thành bộ đầy đủ: thêm định giá động theo khung giờ vàng/giờ vắng, $CAC/LTV_{dichvu}$, ví dụ số đầy đủ 1 salon tóc (5 ghế) với P&L 2 mức Utilization 40%/70% minh họa "doanh thu bị chặn trên bởi công suất". | **16.2 (mới)** |
| C-36 | Hoàn thiện bộ công thức MỚI nhóm "Burn-based" (Tech/SaaS) từ 5 công thức nền ở Brief #06 Mục 4.3 thành bộ đầy đủ: thêm $CAC_{SaaS}$, bảng cap table pha loãng qua 3 vòng Seed/Series A/B, ngưỡng Churn "healthy" B2C vs B2B, ví dụ số đầy đủ 1 startup 200 subscriber (99.000đ/tháng, churn 5%/tháng, vốn Seed 2 tỷ) — $MRR$, $Net Burn$, $Runway$, thời điểm cần Series A. | **16.3 (mới)** |
| C-37 | Thiết kế lộ trình gọi vốn SaaS Seed→Series A→Series B thay thế $G0{\to}G1{\to}G2$ cho riêng ngành này, với điều kiện định lượng cụ thể (tăng trưởng $MRR$ liên tục, $LTV{:}CAC\ge3$) và dải pha loãng điển hình mỗi vòng, viết dạng business rule cho BA. | **16.4 (mới)** |
| C-38 | Xác nhận quy tắc "ngưỡng cảnh báo đỏ/vàng/xanh của HUD phải đổi theo `BusinessModel`": liệt kê 3 KPI chính thay "Lợi nhuận Kinh tế" cố định và điều kiện đổi màu cụ thể cho mỗi nhóm Margin/Capacity/Burn-based; chốt quy tắc Burn-based không đỏ chỉ vì lỗ ròng âm. | **16.5 (mới)** |

## CHANGELOG v0.7 (Vòng 1E tiếp — Thay số giả định rủi ro cao nhất bằng dữ liệu nguồn thật)

| # | Thay đổi | Mục bị ảnh hưởng |
| :--- | :--- | :--- |
| C-29 | **Mật độ/P quận trung tâm Bắc Kinh**: 24.000 → **37.000 người** (bán kính 800m, gốc Chaoyang/Triều Dương 7.300 người/km² — nguồn chính thức english.beijing.gov.cn, dân số 3.439.000/diện tích 470,8km², cuối 2024). Tăng **+54%**. Giữ Chaoyang (CBD tài chính thật) thay vì Dongcheng (16.750 người/km², phố cổ, mật độ cao hơn nhưng không phải trung tâm tài chính) — lý do nêu ở 15.3/15.4.3. | 15.4.3, 15.7 |
| C-30 | **Mật độ/P quận trung tâm Hà Nội (Hoàn Kiếm)**: 19.000 → **64.000 người** (bán kính 800m, gốc mật độ quận thật 29.500-35.000 người/km², điểm giữa 32.000 — nguồn 2018, diện tích 5,29km²/155.900 người; loại bỏ số 51.000 người/km² vì khả năng cao là số cấp phường, không phải cả quận). Tăng **+237% (~3,4×)**. | 15.4.2, 15.7 |
| C-31 | **Giá thuê F&B CBD Hoàn Kiếm**: 930.000₫ → **4.370.000₫/m²/tháng** (nguồn CBRE Q3/2025, 172,2 USD/m²/tháng trung tâm × 25.400₫/USD). Tăng **+370% (~4,7×)** — số cũ suy luận cộng dồn 2 tầng từ TP.HCM đã sai lệch nặng so với thực tế. Giá khu Cầu Giấy/Đại học cũng đổi 500.000₫ → **967.000₫/m²/tháng** (CBRE ngoài trung tâm, 38,1 USD/m²/tháng), tăng **+93%**. | 15.4.2, 15.7 |
| C-32 | Xác nhận 3 thành phố đại diện tỉnh Trung Quốc cho framework 15.6: Chiết Giang → **Hàng Châu**; Quảng Đông → **Thâm Quyến** (GDP đầu người ~195.200 CNY/2023, cao hơn Quảng Châu, dù Quảng Châu là thủ phủ hành chính); Vân Nam → **Côn Minh** (không có đối thủ cạnh tranh trong tỉnh). | 15.6 |
| C-33 | Xác nhận DEC-066 (ranh giới Việt Nam **sau sáp nhập 2025**) nay là **quyết định cuối cùng** của chủ dự án, không còn "tạm" — áp dụng cho `boundaryVersion` ở 15.2 và các dòng dân số TP.HCM/Hà Nội ở 15.4.1/15.4.2. | 15.2, 15.4.1, 15.4.2 |

## CHANGELOG v0.6 (Vòng 1E — Tích hợp Scope Change Brief #05: Neo vào Địa lý Thật)

| # | Thay đổi | Mục bị ảnh hưởng |
| :--- | :--- | :--- |
| C-26 | Thêm **Mục 15 — NEO VÀO ĐỊA LÝ THẬT**: thiết kế thực thể `Region` 3 tầng (Quốc gia → Tỉnh/Thành → Quận/Huyện) thay cho `Country` đơn tầng của Brief #02; viết lại bảng tham số theo **3 địa phương thật Must-have** (TP.HCM, Hà Nội, Bắc Kinh) thay cho bảng "6 quốc gia trừu tượng" cho giai đoạn hiện tại, mỗi số đánh dấu `[CHINH THUC]`/`[THAM KHAO]`/`[GIA DINH CUA TOI]`; gắn 4 nhãn khu kinh tế (CBD/Đại học/Dân cư/Công nghiệp) làm tỷ trọng thuộc tính của quận/huyện thật; thêm framework 7 bước thêm địa phương mới; ghi chú rủi ro số liệu cần xác minh trước. | **Mục 15 (mới)** |
| C-27 | Xác nhận theo DEC-062: **Mục 13 (6 quốc gia) và kiến trúc đa tiền tệ (Mục 11.3, 13) giữ nguyên làm tài liệu lưu trữ**, không xoá, không viết lại — chỉ Việt Nam (VND) và Trung Quốc (CNY) được phát triển dữ liệu địa phương đầy đủ ở giai đoạn này; Nhật/Hàn/Mỹ/EU **tạm hoãn vô thời hạn theo DEC-062**. | 13 (ghi chú, không sửa nội dung) |
| C-28 | Xác nhận Mục 2.2 (TAM Khu Phố Đại Học, $P=20.000$, $\rho=9\%$) và toàn bộ Mục 1–10 **không cần sửa công thức** — chúng vẫn là lớp hành vi/toán học chung; Mục 15 chỉ **gắn số liệu địa phương thật** vào các tham số $P$, $r_{m2}$, $w_{FT}$, $w_{PT}$, $\bar p$ đã có sẵn ở Mục 1.3/1.5, theo từng `Region` cụ thể thay cho giá trị mặc định dùng chung. | 15.6 (ghi chú liên kết) |

## CHANGELOG v0.2 (Vòng 1B — Tích hợp Thế giới Online)

| # | Thay đổi | Mục bị ảnh hưởng |
| :--- | :--- | :--- |
| C-01 | **Huỷ giả định "chơi đơn, 1 cửa hàng"** theo DEC-010/011/012. Mọi mô hình nay mặc định có $N$ người bán, trong đó phần lớn do người chơi điều khiển; NPC chỉ đóng thế các vị thế còn trống (DEC-013). | Toàn bộ |
| C-02 | Thêm **Mục 11 — KINH TẾ THẾ GIỚI CHIA SẺ**: nhu cầu nhiều người bán (MNL/Huff), thị trường yếu tố đầu vào nội sinh, thị trường vốn giữa người chơi, vĩ mô server (faucet/sink), quy tắc scale 5→60 người chơi, lý thuyết game cho các đòn cạnh tranh, mô hình kinh tế 6 vị thế ARC-02…ARC-07. | **Mục 11 (mới)** |
| C-03 | Giá thuê mặt bằng, lương nhân sự, giá nguyên liệu **không còn là tham số hằng** mà là **giá cân bằng nội sinh** hình thành từ hành vi người chơi. Các giá trị mặc định ở Mục 1.5 trở thành **giá khởi tạo (seed price)** và **giá NPC neo (anchor)**. | 1.5, 4.2, **11.2** |
| C-04 | $WACC$ trở thành đại lượng **phụ thuộc cấu trúc vốn do người chơi khác tham gia**; thêm công thức cho vay ngang hàng định giá theo rủi ro tín dụng. | 6.7, **11.3** |
| C-05 | Mở rộng danh sách exploit từ 15 lên **27 mục**, bổ sung 12 exploit đặc thù nhiều người chơi (tài khoản phụ, thông đồng, chuyển giá nội bộ, rửa tiền qua hợp đồng, bơm uy tín). | 9, **11.8** |
| C-06 | $TAM$ của quận trở thành **hàm co giãn theo số người bán và số người chơi đang hoạt động**, thay vì hằng số 1.800 lượt/ngày. | 2.2, 2.11, **11.5** |
| C-07 | Thêm **bộ chỉ số sức khỏe nền kinh tế server** (Gini, số quán hoạt động, giá thuê bình quân, tỷ lệ phá sản, tốc độ cung tiền) kèm ngưỡng can thiệp tự động. | **11.4** |
| C-08 | Thêm yêu cầu determinism cấp shard & chống gian lận kinh tế vào mục "Yêu cầu gửi Tech Lead". | 12 |

## CHANGELOG v0.5 (Vòng 1D — Tích hợp Scope Change Brief #04: Trần Vốn, Tín dụng Thực chiến & Nhịp Thời gian)

| # | Thay đổi | Mục bị ảnh hưởng |
| :--- | :--- | :--- |
| C-21 | Thêm **Mục 14 — TRẦN VỐN, TÍN DỤNG THỰC CHIẾN & NHỊP THỜI GIAN MỚI**: công thức `CreditIndex` (0–100, mapped vào biến $CS$ 300–850 đã có), ngưỡng mở G1 (`CreditIndex`≥65 **và** tuổi DN≥90 ngày game), hạn mức/lãi suất vay tín chấp (G1) và thế chấp (G2) theo LTV từng loại tài sản. | **Mục 14 (mới)** |
| C-22 | Tính lại Cash Runway & ngưỡng phá sản G0 theo DEC-050/051 (hủy "vay 50% TI ngay đầu game"): thanh khoản phòng thủ Ngày 0 giảm từ ~985 triệu (cũ, có hạn mức nợ dự phòng) xuống 397 triệu (mới, bootstrap/equity thuần) — giảm **~60%**; định nghĩa lại $Cash_{avail}^{G0}=Cash_{till}+Cash_{bank}$ (bỏ số hạng $OD_{limit}$ vì thấu chi cũng là tín dụng ngân hàng cần lịch sử). | **8.3 (hệ quả mới ở 14.4)** |
| C-23 | Xác nhận vay ngang hàng (ARC-05, Brief #01) là lối thoát hợp lệ **duy nhất** ở G0 ngoài gọi vốn cổ phần khẩn cấp; mở rộng công thức $k_{d,p2p}$ (Mục 11.3) cho trường hợp bên vay chưa có lịch sử tín dụng (`Spread_{noHistory}`, có/không tài sản cá nhân làm tin). | **11.3 (mở rộng ở 14.5)** |
| C-24 | Xác nhận biên độ tỷ giá (Mục 13.1) và biến cố ngẫu nhiên (Mục 10) **không cần đổi tham số** theo DEC-056..060, vì đã định nghĩa theo đơn vị ngày GAME. | 10, 13 (xác nhận ở 14.6) |
| C-25 | Thêm bảng quy đổi thời gian game↔thực cho mọi mốc ngày/kỳ hạn đã dùng trong tài liệu (DIO/DSO/DPO mẫu, kỳ hạn vay 30/60/90 ngày, ân hạn 7 ngày, mốc BizAge≥90 ngày) để Tech Lead/BA tham chiếu. | **14.7 (mới)** |

> **Lưu ý đọc tài liệu:** Mục 1–10 giữ nguyên giá trị phân tích (chúng là **lớp kinh tế của một đơn vị kinh doanh**, đúng cho cả chơi đơn và online). Mục 11 là **lớp kinh tế thị trường** chồng lên trên. Các con số ở Mục 1–10 vẫn là baseline hiệu chỉnh và vẫn là bộ số Tester dùng để kiểm chứng tay.

## CHANGELOG v0.3 (Vòng 1C — Hoàn thiện Mục 3–12 & Tích hợp Đa tiền tệ)

| # | Thay đổi | Mục bị ảnh hưởng |
| :--- | :--- | :--- |
| C-09 | Hoàn thiện toàn bộ các mục còn thiếu do bị cắt giữa dòng ở bản v0.2: Vận hành & hàng đợi, Mô hình chi phí, Hệ thống kế toán, rà soát 9 công thức gốc, kiểm chứng số liệu 4 kịch bản, cân bằng độ khó, danh sách 27 exploit, mô hình biến cố, kinh tế thế giới chia sẻ, yêu cầu gửi vai trò khác. | **Mục 3–12 (mới)** |
| C-10 | Đối chứng độc lập với 2 phát hiện của Giảng viên trong `02_learning_design_spec.md`: lỗi quy đổi $CCC\to$ tiền ở Kịch bản 3 (xác nhận đúng, tự tính lại ra 124,5tr khớp Mục 0) và $ROIC=140\%$/năm ở Kịch bản 2 (xác nhận đúng, tính lại ra ~83%/năm sau khi sửa NOPAT + vốn lưu động, vẫn kiến nghị hạ dải ROIC thiết kế game về 25–45%/năm). | **Mục 7** |
| C-11 | Thêm **Mục 13 — KINH TẾ ĐA TIỀN TỆ**: mô hình sinh tỷ giá deterministic, bảng tham số 6 quốc gia (hiệu chỉnh lại bảng `[GIA DINH]` của Brief #02), Landed Cost, 3 loại chênh lệch tỷ giá, định giá forward đơn giản hóa, kiểm chứng cân bằng không nước nào vượt trội, chuẩn hóa xếp hạng toàn cầu, chặn RISK-M11..M15. | **Mục 13 (mới)** |
| C-12 | Xác nhận Brief #03 (đa ngôn ngữ) **không** làm thay đổi bất kỳ công thức, tham số hay đơn vị đo nào trong tài liệu này — xem Mục 13 cuối (dòng xác nhận) và Mục 12. | — |

## CHANGELOG v0.4 (Vòng 2 — Áp dụng quyết định Cross-Review)

| # | Thay đổi | Mục bị ảnh hưởng |
| :--- | :--- | :--- |
| C-13 | Chốt chính thức `CostBehavior = NotApplicable` cho 4 account FX mới (`RealizedFxGainLoss`, `UnrealizedFxGainLoss`, `ApSupplierForeign`, `TranslationAdjustmentOci`) vào Chart of Accounts. | **5.1** |
| C-14 | Chốt chính thức AR/AP là **thực thể có kỳ hạn thật** (sub-ledger theo từng hóa đơn, có ngày phát sinh/đến hạn riêng) — đã xác nhận khớp với code M-15/M-16 của Tech Lead. | **5.4 (mới)** |
| C-15 | Thêm công thức sản lượng tham chiếu riêng theo quốc gia $Q_{ref}=Rent/(Price\times\tau_{rent})$, thay thế mốc 3.500 ly/tháng dùng chung; tính lại bảng %Cost_total cho cả 6 nước, **ưu tiên Cao cho Nhật Bản** (MVP Must ở M3, theo phát hiện của Giảng viên). | **13.6 (viết lại)** |
| C-16 | Xác nhận tương thích kinh tế với quyết định `beneficialOwnerId` của BA cho BR-006 (miễn trừ nhượng quyền thật, chặn nhượng quyền giả). | **9.1 (ghi chú)** |
| C-17 | Thêm công thức Profit-Sharing chống săn đầu người ($\lambda=0{,}6$, trần 15% trên CM tăng thêm) làm chính thức — đánh dấu `[GIA DINH — cần playtest hiệu chỉnh]`. | **11.9 (mới)** |
| C-18 | Chốt Q-02 (thuế khoán %DT cho MVP) và Q-03 ($Lifespan$ suy từ churn quan sát, mở khóa sau ≥3 tháng dữ liệu) — xóa khỏi danh sách câu hỏi mở Mục 12.3. | **5.1, 6 #5, 12.3** |
| C-19 | Cập nhật quan điểm phân rã Post-Mortem: **không** đề xuất Shapley cho bảng phân rã sản lượng tổng (giữ counterfactual tuần tự N1–N4 theo quyết định Giảng viên); Shapley 2-người chỉ giữ làm phương án kỹ thuật **phụ, tùy chọn** cho tương tác N1↔N3 trên bảng phân rã lợi nhuận. | **11.10 (mới)** |
| C-20 | Xác nhận: Tech Lead đã tự sửa lỗi `InterestExpense`/`PayrollExpenseVariable` trong `04_technical_architecture_spec.md` đúng theo đề xuất ở Mục 7.1/7.2 của `05_cross_review_economist.md` — không cần thay đổi gì thêm ở tài liệu này. | — |

---

## 0. TÓM TẮT ĐIỀU HÀNH (Executive Summary)

Tài liệu này đặc tả toàn bộ lớp kinh tế của CAPITAL PULSE 3D ở mức đủ để Tech Lead cài đặt không cần đoán, và Tester tính tay kiểm chứng từng con số.

**Năm kết luận phản biện quan trọng nhất đối với kịch bản gốc:**

1. **Kịch bản gốc hoàn toàn bỏ thuế (VAT + TNDN).** Mọi con số lợi nhuận trong PHẦN 6 là lợi nhuận *trước thuế và trên doanh thu gross*. Khi đưa VAT 8% và TNDN 20% vào, lợi nhuận nền của Kịch bản 1 giảm từ **+22.000.000** xuống **≈ +9.760.000 VNĐ/tháng** (giảm 56%).
2. **Công thức quy đổi $CCC$ (ngày) sang tiền là SAI về mặt toán học.** Kịch bản 3 dùng $\Delta WC = CCC \times COGS/\text{ngày}$. Đúng phải tách 3 thành phần với 3 mẫu số khác nhau ($AR$ chạy theo *doanh thu*, không phải $COGS$). Sai số thực tế: 103,5tr (gốc) so với **124,5tr** (đúng) — và việc cộng thêm 120tr nợ cũ là **đếm trùng (double counting)**, vì khoản đó đã nằm trong $\Delta NWC$.
3. **$BEP$ gốc gộp lãi vay vào định phí** → trộn lẫn hòa vốn hoạt động với hòa vốn tài chính. Phải tách **3 loại BEP** (EBIT / EBT / Tiền mặt). Với bộ số gốc, 3 ngưỡng này lệch nhau 2.719 / 2.813 / 2.750 ly/tháng.
4. **$DCF$ dùng Gordon Growth vĩnh viễn cho một cửa hàng đi thuê 3 năm là lỗ hổng exploit nguy hiểm nhất.** Tính đúng theo công thức gốc, một quán cà phê EBITDA 34,5tr/tháng được định giá **2.197 triệu VNĐ (5,3× EBITDA)** — cao gấp ~2,6 lần giá giao dịch thực tế tại Việt Nam. Phải chuyển sang chân trời hữu hạn = thời hạn thuê + exit multiple ⇒ **840 triệu (2,03× EBITDA)**.
5. **Kịch bản 4 Lựa chọn B (pivot Cloud Kitchen) sai dấu kết quả.** Kịch bản giữ nguyên $\%CM = 55\%$ sau khi chuyển 100% sang kênh giao hàng, nhưng hoa hồng App 25% + bao bì làm $\%CM$ rơi về ~25–37%. Tính lại: $115.000.000 \times 25\% - 45.000.000 = \mathbf{-16.250.000}$ VNĐ/tháng — **lỗ**, không phải lãi +18,25tr.

Chi tiết và công thức thay thế ở **Mục 6** và **Mục 7**.

---

## 1. BẢNG DANH MỤC BIẾN SỐ & THAM SỐ (Variable & Parameter Catalogue)

### 1.1. Quy ước chung (Conventions)

| Quy ước | Nội dung |
| :--- | :--- |
| Tiền tệ | VNĐ, **số nguyên** `int64` (đơn vị: đồng). Không dùng `float`/`double` cho tiền. |
| Tỷ lệ phần trăm | `int32` theo **điểm cơ bản (basis point, bp)**; $1\ bp = 0{,}01\%$; $100\%=10.000\ bp$ |
| Tỷ lệ/hệ số mô hình | `int32` theo **phần mười nghìn (per-10k)** hoặc `double` *chỉ trong* lớp hành vi khách (không chạm vào tiền) |
| Nhịp mô phỏng | 1 tick = 1 phút game; 1 ngày = 1.440 tick |
| Tháng game | 30 ngày = 43.200 tick (cố định, để kế toán khớp tay) |
| 6 tháng game | 180 ngày = 259.200 tick |
| **Quy đổi tick↔thực — Online Shard** | $RealSecondsPerTick=10s$ (DEC-057/059) ⇒ 1 ngày game = 1.440×10s = 14.400s = **4 giờ thực**; 180 ngày (259.200 tick) = 720 giờ = **30 ngày thực liên tục**, khớp `04_technical_architecture_spec.md` §9. |
| **Quy đổi tick↔thực — Chế độ Tập lái (training, DEC-088 mới)** | Ở tốc độ **1×**: $RealSecondsPerTick=1{,}0s$ ⇒ 1 ngày game = 1.440×1,0s = 1.440s = **24 phút thực**. Xem công thức xác nhận ở hộp DEC-088 ngay dưới bảng này. *(Xoá dòng "1 ngày ≈ 12 phút thực ở 1×" của bản trước — đó là tàn dư của giả định "1x = 12 phút/ngày" mà `04_technical_architecture_spec.md` §9 đã tự nhận là **tính sai ở v0.3**, nay thay bằng số đã xác nhận lại từ đầu, không kế thừa số cũ.)* |
| Ký hiệu nguồn | `[GIA DINH]` = giả định do Chuyên gia Kinh tế đặt, kèm khoảng tin cậy; `[GOC]` = lấy từ `kich_ban_game.md`; `[TK]` = tham chiếu thị trường F&B Việt Nam (cần BA xác thực lại ở vòng 2) |

> **DEC-088 — Xác nhận chính thức tốc độ gốc Chế độ Tập lái ở 1× (Vòng 1H, trả lời `src/README.md` mục [GIA DINH] #3):**
>
> Nguồn: `04_technical_architecture_spec.md` §9 — "chạy 6 tháng game (259.200 tick) liên tục ở chế độ tập lái tốc độ 32x (~2,25 giờ thực) mỗi `nightly`".
>
> Tính lại trực tiếp, không suy luận gián tiếp:
> $$\text{Tick/giây ở 32x} = \frac{259.200\ \text{tick}}{2{,}25\ \text{giờ}\times3.600\ \text{giây/giờ}} = \frac{259.200}{8.100} = 32{,}0\ \text{tick/giây}$$
> $$\text{Giây thực/tick ở 1x} = \frac{32{,}0\ \text{tick/giây (ở 32x)}}{32} \times 1\ \text{giây} = 1{,}0\ \text{giây thực/tick}$$
>
> Kết quả **khớp đúng, không lệch**, với giá trị `BaseRealSecondsPerTickAt1X = 1.0` mà Tech Lead đã tạm dùng trong `TrainingModeClock` — con số này nay được **chốt chính thức làm DEC-088**, không còn là suy luận tạm. Vì "~2,25 giờ" trong tài liệu nguồn là số đã làm tròn (hiển thị 2 chữ số thập phân), có thể còn dư luận "liệu số thật có đúng tròn 1,0 không hay chỉ gần 1,0" — câu trả lời: $259.200/8.100=32$ **chẵn, không dư**, nên 1,0 giây/tick ở 1x là số **đúng về mặt toán học theo đúng câu chữ nguồn**, không phải một giá trị làm tròn tiếp. Lưu ý phân biệt rõ: đây là **hằng số của Chế độ Tập lái** (training, không nối mạng), khác hẳn và độc lập với $RealSecondsPerTick=10s$ của **Online Shard** (DEC-057/059, dòng trên) — 2 giá trị không được gộp hay suy ra từ nhau; không có mâu thuẫn, chỉ là 2 đồng hồ khác nhau cho 2 chế độ chơi khác nhau.

### 1.2. Biến trạng thái Tiền tệ & Tài chính (Monetary State)

| Tên biến | Ký hiệu | Đơn vị | Kiểu | Miền hợp lệ | Mặc định | Nguồn |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| Tiền mặt tại két | $Cash_{till}$ | VNĐ | int64 | $[0, 10^{12}]$ | 5.000.000 | `[GIA DINH]` |
| Tiền gửi ngân hàng | $Cash_{bank}$ | VNĐ | int64 | $[-OD_{limit}, 10^{12}]$ | 495.000.000 | `[GIA DINH]` |
| Tổng tiền khả dụng | $Cash$ | VNĐ | int64 | tính toán | — | $Cash_{till}+Cash_{bank}$ |
| Hạn mức thấu chi | $OD_{limit}$ | VNĐ | int64 | $[0, 500.000.000]$ | 0 | `[GOC]` KB3 |
| Phải thu App | $AR_{app}$ | VNĐ | int64 | $[0, 10^{12}]$ | 0 | — |
| Phải thu B2B | $AR_{b2b}$ | VNĐ | int64 | $[0, 10^{12}]$ | 0 | Phase 2 |
| Tồn kho nguyên liệu | $Inv$ | VNĐ | int64 | $[0, 10^{11}]$ | 25.000.000 | `[GIA DINH]` |
| Phải trả nhà cung cấp | $AP$ | VNĐ | int64 | $[0, AP_{limit}]$ | 0 | — |
| Hạn mức công nợ NCC | $AP_{limit}$ | VNĐ | int64 | $[0, 10^{9}]$ | 120.000.000 | `[GIA DINH]` |
| Tiền cọc mặt bằng | $Dep_{rent}$ | VNĐ | int64 | $[0, 10^{9}]$ | 96.000.000 | $3 \times Rent$ |
| Chi phí trả trước | $Prepaid$ | VNĐ | int64 | $[0, 10^{9}]$ | 32.000.000 | `[GIA DINH]` |
| Nguyên giá TSCĐ | $FA_{gross}$ | VNĐ | int64 | $[0, 10^{10}]$ | 450.000.000 | `[GIA DINH]` |
| Khấu hao lũy kế | $AccDep$ | VNĐ | int64 | $[0, FA_{gross}]$ | 0 | — |
| Dư nợ vay gốc | $Debt$ | VNĐ | int64 | $[0, 0.5 \times TI]$ | 0 | `[GOC]` B2 |
| Vốn góp chủ sở hữu | $Equity_{paid}$ | VNĐ | int64 | $[0, 10^{10}]$ | 500.000.000 | `[GIA DINH]`, xem 8.1 |
| LN sau thuế chưa phân phối | $RE$ | VNĐ | int64 | $(-10^{10}, 10^{10})$ | 0 | — |
| Lỗ lũy kế được chuyển | $NOL$ | VNĐ | int64 | $[0, 10^{10}]$ | 0 | Luật TNDN |
| Điểm tín dụng | $CS$ | điểm | int32 | $[300, 850]$ | 650 | `[GIA DINH]` |

### 1.3. Tham số Thị trường & Nhu cầu (Market & Demand)

| Tên tham số | Ký hiệu | Đơn vị | Kiểu | Miền hợp lệ | Mặc định | Nguồn |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| Dân số vùng hấp dẫn (800m) | $P$ | người | int32 | $[5.000, 80.000]$ | 20.000 | `[GIA DINH]` ±25% |
| Tỷ lệ mua/ngày | $\rho$ | bp | int32 | $[200, 2.500]$ | 900 (=9%) | `[GIA DINH]` |
| TAM lượt mua/ngày | $T_{day}$ | lượt | int32 | $[500, 6.000]$ | 1.800 | $P\cdot\rho$ |
| Giá bình quân khu vực | $\bar p$ | VNĐ | int64 | $[15.000, 150.000]$ | 36.000 | `[GIA DINH]` |
| Số đối thủ trong khu | $N$ | quán | int32 | $[0, 40]$ | 8 | `[GIA DINH]` |
| Bán kính đi bộ | $R_{walk}$ | m | int32 | $[200, 1.200]$ | 600 | `[GIA DINH]` |
| Bán kính giao hàng | $R_{del}$ | m | int32 | $[1.000, 5.000]$ | 3.000 | `[TK]` |
| Kích thước tập xem xét | $K$ | quán | int32 | $[2, 8]$ | 5 | `[GIA DINH]` |
| Hệ số giá (utility) | $\beta_P$ | — | double | $[-6{,}0, -1{,}0]$ | $-3{,}2$ | `[GIA DINH]` |
| Hệ số chất lượng | $\beta_Q$ | — | double | $[0{,}5, 3{,}0]$ | $+1{,}8$ | `[GIA DINH]` |
| Hệ số khoảng cách | $\beta_D$ | /m | double | $[-0{,}006, -0{,}0005]$ | $-0{,}0022$ | `[GIA DINH]` |
| Hệ số thương hiệu | $\beta_B$ | — | double | $[0{,}3, 2{,}5]$ | $+1{,}2$ | `[GIA DINH]` |
| Hệ số thời gian chờ | $\beta_W$ | /phút | double | $[-0{,}30, -0{,}02]$ | $-0{,}09$ | `[GIA DINH]` |
| Hệ số "sống ảo"/thẩm mỹ | $\beta_V$ | — | double | $[0{,}0, 1{,}5]$ | $+0{,}8$ | `[GIA DINH]` khu ĐH |
| Hữu dụng lựa chọn ngoài | $U_0$ | — | double | $[0{,}0, 2{,}0]$ | $0{,}55$ | `[GIA DINH]` |
| Nhiệt độ logit | $\tau$ | — | double | $[0{,}5, 2{,}0]$ | $1{,}0$ | `[GIA DINH]` |
| Hệ số bão hòa | $\kappa$ | — | double | $[0{,}3, 1{,}0]$ | $0{,}62$ | `[GIA DINH]` |

### 1.4. Tham số Vận hành & Hàng đợi (Operations & Queue)

| Tên tham số | Ký hiệu | Đơn vị | Kiểu | Miền hợp lệ | Mặc định | Nguồn |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| Thời gian pha chế cơ bản | $t_s$ | phút/món | double | $[0{,}5, 4{,}0]$ | $1{,}8$ (máy chuẩn) | `[TK]` |
| — máy cao cấp 2 group | $t_s^{hi}$ | phút/món | double | $[0{,}5, 1{,}5]$ | $1{,}0$ | `[TK]` |
| Thời gian thu ngân | $t_c$ | phút/đơn | double | $[0{,}2, 1{,}5]$ | $0{,}55$ | `[GIA DINH]` |
| Số barista đang trực | $c_b$ | người | int32 | $[0, 6]$ | 2 | — |
| Số thu ngân đang trực | $c_c$ | người | int32 | $[0, 3]$ | 1 | — |
| Hệ số kỹ năng | $\sigma$ | — | double | $[0{,}70, 1{,}25]$ | $0{,}92$ | `[GIA DINH]` |
| Quãng đường chu trình | $L$ | m | double | $[4, 60]$ | 12 | Layout 3D |
| Quãng đường tham chiếu | $L_{ref}$ | m | double | cố định | 8 | `[GIA DINH]` |
| Hệ số phạt layout | $\gamma_L$ | /m | double | $[0{,}005, 0{,}03]$ | $0{,}012$ | `[GIA DINH]` |
| Mệt mỏi nhân viên | $\phi$ | bp | int32 | $[0, 4.000]$ | 0 | tính theo giờ liên tục |
| Ngưỡng chịu đựng hàng đợi | $L_{tol}$ | người | int32 | $[1, 10]$ | 4 | `[GIA DINH]` |
| Hệ số balking | $\theta$ | — | double | $[0{,}05, 0{,}60]$ | $0{,}20$ | `[GIA DINH]` |
| Kiên nhẫn trung bình | $T_{pat}$ | phút | double | $[2, 15]$ | $7{,}0$ (khu ĐH) | `[GIA DINH]` |
| Ngưỡng App tự huỷ đơn | $T_{cancel}$ | phút | int32 | $[15, 45]$ | 25 | `[TK]` |
| Số ghế | $S_{seat}$ | ghế | int32 | $[0, 120]$ | 28 | Layout 3D |
| Thời gian ngồi TB | $t_{dwell}$ | phút | int32 | $[15, 180]$ | 52 | `[GIA DINH]` |

### 1.5. Tham số Chi phí, Thuế & Vốn (Cost, Tax & Capital)

| Tên tham số | Ký hiệu | Đơn vị | Kiểu | Miền hợp lệ | Mặc định | Nguồn |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| Giá thuê/m²/tháng | $r_{m2}$ | VNĐ | int64 | $[200.000, 1.500.000]$ | 530.000 | `[TK]` khu ĐH |
| Diện tích | $A$ | m² | int32 | $[18, 250]$ | 60 | — |
| Tiền thuê/tháng | $Rent$ | VNĐ | int64 | tính toán | 31.800.000 | $r_{m2}\cdot A$ |
| Số tháng cọc | $n_{dep}$ | tháng | int32 | $[1, 6]$ | 3 | `[GOC]` B1 |
| Lương FT (gross)/người | $w_{FT}$ | VNĐ/tháng | int64 | $[5.000.000, 40.000.000]$ | 8.500.000 | `[TK]` |
| Lương PT | $w_{PT}$ | VNĐ/giờ | int64 | $[22.000, 60.000]$ | 30.000 | `[TK]` |
| BHXH+BHYT+BHTN (NSD LĐ) | $\iota_{er}$ | bp | int32 | $[0, 2.500]$ | 2.150 (=21,5%) | `[TK]` cần BA xác thực |
| BHXH+BHYT+BHTN (NLĐ) | $\iota_{ee}$ | bp | int32 | $[0, 1.500]$ | 1.050 (=10,5%) | `[TK]` |
| Thuế GTGT đầu ra | $t_{VAT}$ | bp | int32 | $[0, 1.000]$ | 800 (=8%) | `[TK]` ưu đãi; chuẩn 10% |
| Thuế TNDN | $t_{CIT}$ | bp | int32 | $[0, 2.500]$ | 2.000 (=20%) | `[TK]` |
| Lệ phí môn bài/năm | $Fee_{lic}$ | VNĐ | int64 | $\{1\text{tr},2\text{tr},3\text{tr}\}$ | 2.000.000 | `[TK]` |
| Hoa hồng App | $\alpha_{app}$ | bp | int32 | $[1.500, 3.500]$ | 2.500 (=25%) | `[GOC]` KB1 |
| DSO App | $DSO_{app}$ | ngày | int32 | $[3, 30]$ | 12 | `[GIA DINH]` |
| DPO nhà cung cấp | $DPO$ | ngày | int32 | $[0, 45]$ | 14 | `[GOC]` B5 |
| Tỷ lệ hao hụt nguyên liệu | $\psi$ | bp | int32 | $[200, 1.500]$ | 650 (=6,5%) | `[TK]` |
| Phí quẹt thẻ/ví (MDR) | $\mu_{pay}$ | bp | int32 | $[80, 250]$ | 130 | `[TK]` |
| Tỷ lệ TT không tiền mặt | $\eta_{cashless}$ | bp | int32 | $[2.000, 9.000]$ | 5.500 | `[GIA DINH]` |
| Lãi vay ngân hàng/năm | $k_d$ | bp | int32 | $[800, 2.400]$ | 1.300 (=13%) | `[TK]` SME |
| Lãi thấu chi/tháng | $k_{od}$ | bp | int32 | $[80, 250]$ | 120 (=1,2%) | `[GOC]` KB3 |
| Lãi tiền gửi/năm | $k_{dep}$ | bp | int32 | $[300, 700]$ | 550 | `[TK]` |
| Chi phí vốn chủ yêu cầu | $k_e$ | bp | int32 | $[1.500, 3.500]$ | 2.400 (=24%) | `[GIA DINH]` xem 6.7 |
| Lương thị trường của chủ | $w_{owner}$ | VNĐ/tháng | int64 | $[10, 40]\times10^6$ | 22.000.000 | `[GOC]` §5.2-4 |
| Tăng trưởng vĩnh viễn | $g$ | bp | int32 | $[0, 500]$ | 300 (=3%) | `[GIA DINH]` |
| Tỷ lệ thanh lý TSCĐ | $\lambda_{salv}$ | bp | int32 | $[1.500, 3.500]$ | 2.500 | `[GOC]` §4.4 |

### 1.6. Quy tắc kiểm tra miền giá trị (Validation Rules — bắt buộc)

| Mã | Quy tắc | Hành động khi vi phạm |
| :--- | :--- | :--- |
| `V-01` | $Price \in [1.000; 10.000.000]$ VNĐ, bội số của 500 | Từ chối input, giữ giá cũ |
| `V-02` | $Quantity \ge 0$ và $\le$ 100.000 cho mọi giao dịch | Từ chối, ghi log |
| `V-03` | $Debt \le 0{,}5 \times TI$ (Tổng mức đầu tư) | Từ chối giải ngân |
| `V-04` | $AP \le AP_{limit}$ và $AP_{limit} = \min(2 \times \overline{Purch}_{month},\ f(CS))$ | Từ chối đặt hàng công nợ |
| `V-05` | $\sum Dr = \sum Cr$ cho mọi bút toán (so sánh `int64` tuyệt đối) | **Abort transaction**, không commit |
| `V-06` | $Assets - Liabilities - Equity = 0$ sau mỗi lần đóng sổ | **Assert fail** ở debug build |
| `V-07` | $Tax = \max(0,\ t \times TaxableIncome)$ — không hoàn thuế | Clamp về 0 |
| `V-08` | Mọi phép chia tiền dùng `int128` trung gian, làm tròn tường minh | Compile error nếu dùng `/` trực tiếp trên tiền |
| `V-09` | $k_d > k_{dep} + 400\ bp$ luôn đúng (chặn carry trade) | Khóa tham số, không cho tune vi phạm |
| `V-10` | $g < WACC - 200\ bp$ trong mọi tính toán DCF | Clamp $g$, cảnh báo UI |

---

## 2. MÔ HÌNH NHU CẦU & THỊ TRƯỜNG (Demand & Market Model)

### 2.1. Kiến trúc 4 lớp

Nhu cầu được sinh theo kiến trúc nhân (multiplicative) 4 lớp, rồi phân bổ bằng mô hình lựa chọn:

$$\lambda(t) = \underbrace{T_{day}}_{\text{Lớp 1: TAM}} \times \underbrace{h(\text{hour}(t))}_{\text{Lớp 2: giờ}} \times \underbrace{d(\text{dow}(t)) \cdot s(\text{date}(t))}_{\text{Lớp 3: tuần/mùa}} \times \underbrace{\omega_{ch}(\text{weather}(t))}_{\text{Lớp 4: thời tiết}}$$

Trong đó $\lambda(t)$ = cường độ lượt mua tiềm năng của **toàn khu phố** trong giờ chứa tick $t$. Số lượt mua thực tế trong 1 tick là biến ngẫu nhiên Poisson:

$$n(t) \sim \text{Poisson}\!\left(\frac{\lambda(t)}{60}\right)$$

> **Lưu ý Tech Lead:** dùng Poisson, **không** dùng chia đều, vì cụm khách (clustering) là nguồn chính tạo ra hàng đợi và cảm giác "giờ cao điểm". Seed = `hash(world_seed, day, hour, minute, "demand")`.

### 2.2. Lớp 1 — TAM của Khu Phố Đại Học

$$T_{day} = P \times \rho$$

| Thành phần | Giá trị | Diễn giải | Nguồn |
| :--- | :--- | :--- | :--- |
| $P$ — dân số vùng hấp dẫn bán kính 800m | 20.000 | ~15.000 sinh viên + ~3.000 giảng viên/nhân viên + ~2.000 dân cư/văn phòng | `[GIA DINH]` khoảng tin cậy ±25% → $[15.000; 25.000]$ |
| $\rho$ — tỷ lệ mua đồ uống/ngày | 9,0% | Tần suất bình quân 2,7 lần/tuần trên 23% dân số có thói quen mua ngoài | `[GIA DINH]` khoảng $[6\%; 13\%]$ |
| $T_{day}$ | **1.800 lượt/ngày** | — | tính toán |
| Giá bình quân khu vực $\bar p$ | 36.000 VNĐ | — | `[GIA DINH]` |
| **TAM theo tiền** | **64.800.000 VNĐ/ngày ≈ 1,944 tỷ/tháng** | $T_{day}\cdot\bar p$ | tính toán |

**Kiểm chứng tay (Tester):** với $N=8$ đối thủ + quán của người chơi, thị phần bình quân = $1/9 = 11{,}1\%$ ⇒ 200 lượt/ngày/quán ⇒ 6.000 lượt/tháng. Quán người chơi mới mở (thương hiệu yếu) chỉ đạt ~6% thị phần ⇒ **~108 lượt/ngày ≈ 3.240 lượt/tháng** — khớp với mức nền 3.500 ly/tháng của kịch bản gốc `[GOC]` KB1. ✅ Mô hình TAM được hiệu chỉnh để tương thích ngược với kịch bản gốc.

### 2.3. Lớp 2 — Phân bổ theo giờ $h(\cdot)$ (Khu Phố Đại Học)

Lưu dưới dạng `int32` ppm (phần triệu), tổng đúng bằng 1.000.000 để không mất mát khi làm tròn.

| Giờ | $h$ | ppm | Giờ | $h$ | ppm |
| :--- | :--- | :--- | :--- | :--- | :--- |
| 00:00 | 0,002 | 2.000 | 12:00 | 0,065 | 65.000 |
| 01:00 | 0,001 | 1.000 | 13:00 | 0,050 | 50.000 |
| 02:00 | 0,000 | 0 | 14:00 | 0,060 | 60.000 |
| 03:00 | 0,000 | 0 | 15:00 | 0,090 | 90.000 |
| 04:00 | 0,000 | 0 | 16:00 | **0,095** | 95.000 |
| 05:00 | 0,002 | 2.000 | 17:00 | 0,080 | 80.000 |
| 06:00 | 0,010 | 10.000 | 18:00 | 0,070 | 70.000 |
| 07:00 | 0,035 | 35.000 | 19:00 | 0,075 | 75.000 |
| 08:00 | 0,050 | 50.000 | 20:00 | 0,075 | 75.000 |
| 09:00 | 0,045 | 45.000 | 21:00 | 0,055 | 55.000 |
| 10:00 | 0,040 | 40.000 | 22:00 | 0,035 | 35.000 |
| 11:00 | 0,055 | 55.000 | 23:00 | 0,010 | 10.000 |
| | | | **TỔNG** | **1,000** | **1.000.000** ✅ |

**Đặc trưng khu ĐH:** đỉnh chiều 15:00–17:00 (26,5% cả ngày) và đỉnh tối 19:00–21:00 (20,5%), **không** có đỉnh sáng sớm dữ dội như CBD. Đuôi đêm 22:00–01:00 tồn tại (3× cao hơn CBD) → mở ca đêm có thể sinh lời trong tuần thi.

**Ví dụ số:** ngày thứ Tư ($d=0{,}98$), học kỳ bình thường ($s=1{,}00$), nắng đẹp ($\omega=1{,}00$), giờ 16:00:
$$\lambda(16{:}00) = 1.800 \times 0{,}095 \times 0{,}98 \times 1{,}00 \times 1{,}00 = 167{,}6\ \text{lượt/giờ}$$
⇒ mỗi tick: $\text{Poisson}(167{,}6/60) = \text{Poisson}(2{,}79)$ lượt khách tiềm năng toàn khu phố.

### 2.4. Lớp 3a — Ngày trong tuần $d(\cdot)$

| Thứ | Hệ số $d$ | per-10k | Diễn giải |
| :--- | :--- | :--- | :--- |
| Thứ Hai | 0,92 | 9.200 | Khởi động tuần, sinh viên về quê chưa lên hết |
| Thứ Ba | 0,95 | 9.500 | — |
| Thứ Tư | 0,98 | 9.800 | — |
| Thứ Năm | 1,02 | 10.200 | — |
| Thứ Sáu | **1,22** | 12.200 | Đỉnh tuần: tụ tập, hẹn hò |
| Thứ Bảy | 1,12 | 11.200 | Đỉnh thứ hai, nhưng lệch sang trưa–chiều |
| Chủ Nhật | 0,79 | 7.900 | Thấp nhất: sinh viên về quê / ở nhà |
| **Trung bình** | **1,00** | — | Tổng = 7,00 ✅ |

### 2.5. Lớp 3b — Mùa & Lịch học thuật $s(\cdot)$

Đây là **rủi ro chủ đạo** của Khu Phố Đại Học và bị kịch bản gốc bỏ sót hoàn toàn.

| Giai đoạn | $s$ | Độ dài | Diễn giải |
| :--- | :--- | :--- | :--- |
| Tuần nhập học / khai giảng | 1,10 | 2 tuần | Tân sinh viên, hội nhóm |
| Học kỳ bình thường | 1,00 | ~20 tuần | Baseline |
| Tuần thi (midterm/final) | **1,18** | 2+3 tuần | Học đêm, nhu cầu caffeine + chỗ ngồi tăng; $t_{dwell}$ tăng 1,8× (bào mòn vòng quay ghế!) |
| Nghỉ Tết Nguyên đán | **0,45** | 2 tuần | Sinh viên về quê — cú sốc doanh thu −55% |
| Nghỉ hè | **0,55** | 12 tuần | Chỉ còn dân cư + học viên hè |
| Lễ 30/4–1/5, 2/9 | 0,70 | 3–4 ngày | — |

**Lịch 6 tháng MVP (đề xuất):** Tháng 1 = tháng 9 dương lịch (nhập học, $s$ cao) → Tháng 5 = tháng 1 dương lịch (Tết, $s=0{,}45$) → Tháng 6 = tháng 2 (hồi phục). Điều này tạo một **cú sốc mùa bắt buộc ở Tháng 5**, dạy người chơi phải để dành tiền mặt.

> **Phản biện kịch bản gốc:** KB2 dùng "mùa mưa 2 tháng làm doanh thu giảm 35%" như cú sốc chính. Với Khu Phố Đại Học, cú sốc lớn hơn nhiều là **nghỉ hè/Tết (−45% đến −55%)** và nó **có thể dự đoán 100%** — đây mới là bài học quản trị tiền mặt đúng đắn (lập kế hoạch cho rủi ro đã biết), thay vì rủi ro thời tiết ngẫu nhiên.

### 2.6. Lớp 4 — Thời tiết $\omega_{ch}$ (theo kênh)

| Trạng thái | $P$ | $\omega_{walk}$ | $\omega_{app}$ | Hiệu lực shipper | $\omega_{app}$ hiệu dụng | Ghi chú |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| Nắng đẹp | 0,45 | 1,00 | 1,00 | 1,00 | 1,00 | Baseline |
| Nắng nóng >35°C | 0,15 | 0,88 | 1,15 | 0,95 | 1,09 | Mix đồ lạnh +15 điểm % |
| Mây / mát | 0,20 | 1,05 | 0,95 | 1,00 | 0,95 | — |
| Mưa nhẹ | 0,14 | 0,72 | 1,35 | 0,90 | 1,22 | — |
| Mưa to / bão | 0,06 | **0,35** | 1,55 | **0,70** | 1,09 | Phí giao hàng tăng → khách huỷ |
| | $\sum=1{,}00$ ✅ | | | | | |

**Điểm thiết kế quan trọng:** khi mưa to, tổng nhu cầu *giảm*, không phải "chuyển hoàn toàn sang App" như hàm ý ở `[GOC]` §2.2. Lý do: nguồn cung shipper co lại và phí giao hàng tăng. Tổng hiệu ứng mưa to với mix kênh 70/30:
$$\omega_{blend} = 0{,}70 \times 0{,}35 + 0{,}30 \times 1{,}09 = 0{,}245 + 0{,}327 = 0{,}572$$
⇒ Doanh thu ngày mưa bão **−42,8%**. Hợp lý và khớp tinh thần `[GOC]`.

### 2.7. Hàm lựa chọn quán — Multinomial Logit (MNL)

Mỗi lượt khách $i$ có một **tập xem xét (consideration set)** $C_i$ = $K$ quán gần nhất trong bán kính $R_{walk}$ (hoặc $R_{del}$ nếu là đơn App), cộng **lựa chọn ngoài** (không mua / tự pha / ăn ở nhà).

**Hàm hữu dụng (utility):**

$$U_{ij} = \beta_P \cdot \frac{p_j - \bar p}{\bar p} \;+\; \beta_Q Q_j \;+\; \beta_D\, d_{ij} \;+\; \beta_B B_j \;+\; \beta_W \mathbb{E}[W_j] \;+\; \beta_V V_j \;+\; \xi_i^{seg}$$

**Xác suất chọn quán $j$:**

$$\Pr(j \mid C_i) = \frac{\exp(U_{ij}/\tau)}{\exp(U_0/\tau) + \sum_{k \in C_i} \exp(U_{ik}/\tau)}$$

| Ký hiệu | Ý nghĩa | Miền | Nguồn dữ liệu trong game |
| :--- | :--- | :--- | :--- |
| $p_j$ | Giá bình quân giỏ hàng của quán $j$ | VNĐ | Menu người chơi |
| $Q_j$ | Điểm chất lượng tổng hợp | $[0;1]$ | 0,45·chất lượng NL + 0,30·kỹ năng NV + 0,25·vệ sinh |
| $d_{ij}$ | Khoảng cách đi bộ | m | Pathfinding 3D |
| $B_j$ | Nhận biết thương hiệu | $[0;1]$ | Mục 2.9 |
| $\mathbb{E}[W_j]$ | Thời gian chờ kỳ vọng | phút | Mục 3.4 (quan sát hàng đợi hiện tại) |
| $V_j$ | Thẩm mỹ / "check-in được" | $[0;1]$ | Điểm trang trí từ layout 3D |
| $\xi_i^{seg}$ | Nhiễu phân khúc (sinh viên / NV văn phòng / dân cư) | $[-0{,}5;+0{,}5]$ | Mục 2.8 |

#### Ví dụ số đầy đủ (Tester kiểm chứng tay)

Khách sinh viên, $\xi=0$, tập xem xét = {Quán ta, Đối thủ A (chuỗi lớn), Đối thủ B (quán bình dân)}:

| Biến | Quán ta | Đối thủ A | Đối thủ B |
| :--- | :--- | :--- | :--- |
| $p$ (VNĐ) | 35.000 | 42.000 | 25.000 |
| $(p-\bar p)/\bar p$ với $\bar p=36.000$ | $-0{,}0278$ | $+0{,}1667$ | $-0{,}3056$ |
| $\beta_P \times$ (trên) | $+0{,}089$ | $-0{,}533$ | $+0{,}978$ |
| $Q$ → $\beta_Q Q$ | 0,70 → $+1{,}260$ | 0,80 → $+1{,}440$ | 0,45 → $+0{,}810$ |
| $d$ (m) → $\beta_D d$ | 250 → $-0{,}550$ | 400 → $-0{,}880$ | 150 → $-0{,}330$ |
| $B$ → $\beta_B B$ | 0,25 → $+0{,}300$ | 0,75 → $+0{,}900$ | 0,40 → $+0{,}480$ |
| $\mathbb{E}[W]$ (phút) → $\beta_W W$ | 4,0 → $-0{,}360$ | 6,0 → $-0{,}540$ | 3,0 → $-0{,}270$ |
| $V$ → $\beta_V V$ | 0,60 → $+0{,}480$ | 0,75 → $+0{,}600$ | 0,25 → $+0{,}200$ |
| **$U$** | **$+1{,}219$** | **$+0{,}987$** | **$+1{,}868$** |
| $e^{U}$ | 3,384 | 2,683 | 6,475 |

Lựa chọn ngoài: $e^{U_0} = e^{0{,}55} = 1{,}733$. Tổng $= 3{,}384+2{,}683+6{,}475+1{,}733 = 14{,}275$.

$$\Pr(\text{Quán ta}) = \frac{3{,}384}{14{,}275} = \mathbf{23{,}7\%};\quad \Pr(A)=18{,}8\%;\quad \Pr(B)=45{,}4\%;\quad \Pr(\text{không mua})=12{,}1\%$$

**Bài học rút ra ngay từ mô hình:** Đối thủ B thắng áp đảo **không phải** vì chất lượng (Q=0,45 thấp nhất) mà vì **giá thấp + gần**. Tại Khu Phố Đại Học, $\beta_P=-3{,}2$ nghĩa là giảm giá 10% so với trung bình khu vực cho +0,32 điểm hữu dụng — tương đương tăng chất lượng 0,18 điểm (rất khó/đắt). Đây chính là cơ chế toán học đằng sau mô tả "khách hàng nhạy cảm về giá" ở `[GOC]` §2.1.

### 2.8. Phân khúc khách hàng (Customer Segments)

| Phân khúc | Tỷ trọng | $\xi$ | Điều chỉnh hệ số | $AOV$ kỳ vọng |
| :--- | :--- | :--- | :--- | :--- |
| Sinh viên tiết kiệm | 42% | $-0{,}10$ | $\beta_P \times 1{,}35$; $\beta_V \times 1{,}2$; $T_{pat}\times1{,}3$ | 28.000 |
| Sinh viên "sống ảo" | 18% | $+0{,}20$ | $\beta_P \times 0{,}75$; $\beta_V \times 1{,}8$; $t_{dwell}\times2{,}2$ | 52.000 |
| Nhân viên văn phòng | 22% | $+0{,}15$ | $\beta_W \times 1{,}9$; $\beta_P \times 0{,}70$; $T_{pat}\times0{,}6$ | 48.000 |
| Dân cư / gia đình | 12% | $0{,}00$ | $\beta_D \times 1{,}4$; thiên về kênh App | 85.000 (giỏ nhiều món) |
| Khách vãng lai | 6% | $-0{,}25$ | $\beta_B \times 0{,}4$; không có loyalty | 35.000 |

$AOV$ bình quân khu vực $= 0{,}42(28) + 0{,}18(52) + 0{,}22(48) + 0{,}12(85) + 0{,}06(35) = 11{,}76 + 9{,}36 + 10{,}56 + 10{,}20 + 2{,}10 = \mathbf{43{,}98}$ nghìn VNĐ.

> **Cảnh báo cho BA:** $AOV = 43.980$ nhưng *giá một ly* bình quân $=36.000$ ⇒ số món/đơn bình quân $= 1{,}22$. Phải phân biệt rõ **đơn (order)** và **món (unit)** trên mọi báo cáo; kịch bản gốc dùng lẫn "ly" và "đơn hàng" trong công thức $CM$ và $BEP$ (xem Mục 6.1).

### 2.9. Động lực Nhận biết Thương hiệu $B_j$

$$B_{t+1} = B_t + \underbrace{\eta_m \cdot \frac{M_t}{M_{ref}}(1 - B_t)}_{\text{marketing}} + \underbrace{\eta_w \cdot \frac{q_t}{T_{day}}(1-B_t)}_{\text{word-of-mouth}} + \underbrace{\eta_r (Q_t - Q_{ref})(1-B_t)}_{\text{chất lượng}} - \underbrace{\delta_B B_t}_{\text{quên lãng}}$$

| Tham số | Mặc định | Diễn giải |
| :--- | :--- | :--- |
| $\eta_m$ | 0,030 /ngày | Hiệu lực marketing |
| $M_{ref}$ | 200.000 VNĐ/ngày | Ngân sách tham chiếu (≈6tr/tháng) |
| $\eta_w$ | 0,22 /ngày | Lan truyền miệng, tỷ lệ với thị phần ngày |
| $\eta_r$ | 0,045 /ngày | $Q_{ref}=0{,}65$; chất lượng dưới chuẩn làm $B$ **giảm** |
| $\delta_B$ | 0,012 /ngày | Lãng quên tự nhiên ⇒ $B$ bão hòa quanh 0,55–0,70 |

**Điểm bão hòa:** đặt $\Delta B = 0$ với $M=M_{ref}$, $q/T_{day}=0{,}08$, $Q=0{,}70$:
$$(0{,}030 + 0{,}22\cdot0{,}08 + 0{,}045\cdot0{,}05)(1-B^*) = 0{,}012 B^* \Rightarrow 0{,}04985(1-B^*) = 0{,}012B^* \Rightarrow B^* = 0{,}806$$
Cao hơn mong muốn. **Hiệu chỉnh:** tăng $\delta_B$ lên 0,030/ngày ⇒ $B^* = 0{,}624$. ✅ Dùng $\delta_B = 0{,}030$.

### 2.10. Độ co giãn của cầu theo giá (Price Elasticity)

Từ MNL, độ co giãn **giá riêng** (own-price) suy ra giải tích:

$$\epsilon_j = \frac{\partial q_j}{\partial p_j}\cdot\frac{p_j}{q_j} = \beta_P \cdot \frac{p_j}{\bar p} \cdot (1 - s_j)$$

và độ co giãn **giá chéo (cross-price)** với đối thủ $k$:

$$\epsilon_{jk} = -\beta_P \cdot \frac{p_k}{\bar p} \cdot s_k$$

**Ví dụ số:** $\beta_P=-3{,}2$, $p_j=35.000$, $\bar p=36.000$, $s_j=0{,}237$:
$$\epsilon_j = -3{,}2 \times 0{,}972 \times 0{,}763 = \mathbf{-2{,}373}$$

| Khu vực | $\beta_P$ | $\epsilon$ kỳ vọng | Nguồn |
| :--- | :--- | :--- | :--- |
| Khu Phố Đại Học | $-3{,}2$ | $[-2{,}8;\ -1{,}8]$ | `[GIA DINH]` |
| CBD / Tài chính | $-1{,}6$ | $[-1{,}4;\ -0{,}9]$ | `[GIA DINH]` Phase 2 |
| Dân cư cao cấp | $-2{,}0$ | $[-1{,}9;\ -1{,}2]$ | `[GIA DINH]` Phase 2 |

#### 2.10.1. 🔴 Phát hiện: Giá 50.000 VNĐ của kịch bản gốc có thể CAO HƠN giá tối ưu

Điều kiện Lerner cho biên lợi nhuận tối đa hóa lợi nhuận ngắn hạn (định phí đã chìm):

$$\frac{p^* - v}{p^*} = \frac{1}{|\epsilon(p^*)|} \quad\Longleftrightarrow\quad p^* = v \cdot \frac{\epsilon}{1+\epsilon}$$

Với $v = 18.000$ `[GOC]` và $\epsilon = -2{,}373$:
$$p^* = 18.000 \times \frac{-2{,}373}{1 - 2{,}373} = 18.000 \times 1{,}7298 = \mathbf{31.137\ \text{VNĐ}}$$

Biên tối ưu $\%CM^* = 1/2{,}373 = 42{,}1\%$. Kịch bản gốc đang chạy $\%CM = 64\%$ ⇒ **giá cao hơn mức tối ưu đáng kể** trong một khu phố có $\epsilon \approx -2{,}4$.

Ngoại suy (cảnh báo: elasticity hằng số chỉ đáng tin trong ±15%):
$$\Delta\ln Q = \epsilon \cdot \Delta\ln p = -2{,}373 \times \ln\frac{31.000}{50.000} = -2{,}373 \times (-0{,}4780) = +1{,}1343 \Rightarrow Q \times 3{,}11$$
$$Q: 3.500 \to 10.880\ \text{ly/tháng};\quad CM_{tot}: 112\text{tr} \to 10.880 \times 13.000 = \mathbf{141{,}4\text{tr}}$$

**Nhưng** 10.880 ly/tháng = 363 ly/ngày vượt năng lực phục vụ của 2 barista (Mục 3.3) ⇒ hàng đợi nổ, $\mathbb{E}[W]$ tăng, $\beta_W$ kéo hữu dụng xuống, balking tăng. **Kết luận thiết kế:** không dùng công thức đóng; để **What-If Simulator giải số** bằng cách quét $p$ trên MNL + hàng đợi, và đó chính là một bài học cốt lõi: *giá tối ưu bị chặn bởi năng lực phục vụ, không chỉ bởi độ co giãn*. Đây là nội dung kịch bản gốc chưa có.

### 2.11. Hiệu ứng Bão hòa khi số đối thủ tăng (Saturation)

MNL đã tự sinh hiệu ứng pha loãng, nhưng cần thêm hai cơ chế **phi-logit** để tái hiện `[GOC]` §4.3:

**(a) Mở rộng thị trường bán phần (market expansion):** thêm quán làm khu phố "sôi động hơn" nhưng với lợi suất giảm dần:

$$T_{day}^{eff}(N) = T_{day}^{base} \times \left(\frac{N+1}{N_{ref}+1}\right)^{\kappa},\quad \kappa = 0{,}62,\ N_{ref}=8$$

**(b) Lạm phát CAC do đấu giá quảng cáo (ad auction):**

$$CAC(N) = CAC_{base} \times \left(\frac{N+1}{N_{ref}+1}\right)^{\nu},\quad \nu = 1{,}45$$

| $N$ | $T_{day}^{eff}$ | Thị phần bq | Lượt/quán/ngày | $CAC$ (nếu base 22.000) | Trạng thái |
| :--- | :--- | :--- | :--- | :--- | :--- |
| 4 | 1.302 | 20,0% | 260 | 12.300 | Thị trường non |
| 6 | 1.571 | 14,3% | 224 | 17.000 | Lành mạnh |
| **8** | **1.800** | **11,1%** | **200** | **22.000** | Baseline |
| 12 | 2.196 | 7,7% | 169 | 34.300 | Cạnh tranh gắt |
| 16 | 2.534 | 5,9% | 149 | 47.900 | **Cảnh báo Vàng** |
| 20 | 2.834 | 4,8% | 135 | 62.200 | **Cảnh báo ĐỎ: Bão hòa** |
| 26 | 3.230 | 3,7% | 120 | 85.400 | Phá hủy giá trị |

**Kiểm chứng điều kiện kích hoạt "Cảnh báo Đỏ" của `[GOC]` §4.3** — kịch bản gốc nêu 3 dấu hiệu; dưới đây là định nghĩa định lượng:

| Dấu hiệu `[GOC]` | Định nghĩa định lượng đề xuất | Kiểm tra tại $N=20$ |
| :--- | :--- | :--- |
| "$CAC$ tăng gấp 3 lần" | $CAC(N)/CAC_{base} \ge 2{,}8$ | $62.200/22.000 = 2{,}83$ ✅ |
| "Sản lượng bq rơi dưới $BEP$" | $q_{avg} < BEP_{EBIT}/30$ ngày | $135 < 2.719/30 = 90{,}6$? **❌ chưa** |
| "$ROIC$ ngành $< WACC$" | $ROIC_{ind} < WACC$ | cần mô hình ngành |

🔴 **Phát hiện:** dấu hiệu thứ hai của kịch bản gốc **không tự xảy ra** ở ngưỡng $N$ mà dấu hiệu thứ nhất kích hoạt. Ba điều kiện của `[GOC]` không đồng thời thỏa. **Khuyến nghị:** dùng **chỉ số tổng hợp bão hòa** thay vì AND 3 điều kiện:

$$SI = 0{,}40 \cdot \frac{CAC(N)}{CAC_{base}\cdot 3} + 0{,}35 \cdot \frac{BEP_{EBIT}}{30\, q_{avg}} + 0{,}25 \cdot \frac{WACC}{\max(ROIC_{ind}, 0{,}01)}$$

Ngưỡng: $SI < 0{,}65$ = lành mạnh; $0{,}65 \le SI < 0{,}90$ = Vàng; $SI \ge 0{,}90$ = **ĐỎ**.

Kiểm chứng tại $N=20$ (giả định $ROIC_{ind}=9\%$, $WACC=18{,}9\%$):
$$SI = 0{,}40 \times \frac{2{,}827}{3} + 0{,}35 \times \frac{2.719}{4.050} + 0{,}25 \times \frac{0{,}189}{0{,}09} = 0{,}377 + 0{,}235 + 0{,}525 = \mathbf{1{,}137} \Rightarrow \text{ĐỎ}$$ ✅

Tại $N=12$ ($CAC$ ratio 1,56; $q_{avg}=169$; $ROIC_{ind}=19\%$):
$$SI = 0{,}40\times0{,}520 + 0{,}35\times\frac{2.719}{5.070} + 0{,}25\times\frac{0{,}189}{0{,}19} = 0{,}208+0{,}188+0{,}249 = \mathbf{0{,}645} \Rightarrow \text{Lành mạnh (sát ngưỡng)}$$ ✅

### 2.12. Phân bổ Kênh bán (Channel Split)

| Kênh | Tỷ trọng mặc định | $\%CM$ tương đối | Ghi chú |
| :--- | :--- | :--- | :--- |
| Tại quán (dine-in) | 52% | 100% (chuẩn) | Chiếm ghế, có $t_{dwell}$ |
| Mang đi (takeaway) | 18% | 96% | +bao bì, không chiếm ghế |
| App giao hàng | 26% | **54%** | $-\alpha_{app}$ 25% + bao bì + $DSO$ 12 ngày |
| Kênh trực tiếp (Zalo/web/hotline) | 4% | 92% | 0% hoa hồng — **đòn bẩy chiến lược bị `[GOC]` bỏ sót** |

Tỷ trọng kênh phản ứng theo giá & marketing:
$$share_{app} = \frac{\exp(a_0 + a_1 \ln(1+\text{promo}_{app}) + a_2 \omega_{rain})}{1 + \exp(\cdot)},\quad a_0=-1{,}05,\ a_1=0{,}62,\ a_2=0{,}88$$

---

## 3. MÔ HÌNH VẬN HÀNH & HÀNG ĐỢI (Operations & Queueing Model)

### 3.1. Năng suất phục vụ

Mỗi quầy có hai trạm nối tiếp: **pha chế** (năng suất theo $c_b$ barista) và **thu ngân** (năng suất theo $c_c$ thu ngân). Thời gian xử lý hiệu dụng của một trạm bị kéo dài bởi layout và mệt mỏi:

$$t_s^{eff} = \frac{t_s}{\sigma}\times\big(1+\gamma_L(L-L_{ref})\big)\times\frac{1}{1-\phi/10.000}$$

Năng suất (món/phút) của trạm pha chế với $c_b$ barista hoạt động song song:

$$\mu_{bar} = \frac{c_b}{t_s^{eff}}$$

Năng suất trạm thu ngân tương tự với $t_c$, $c_c$. **Nút cổ chai (bottleneck)** của quán là:

$$\mu = \min(\mu_{bar},\,\mu_{cash})$$

### 3.2. Thời gian chờ kỳ vọng — xấp xỉ Sakasegawa (G/G/c)

Dùng công thức Erlang-C đầy đủ tốn tính toán cho real-time tick 1 phút; đề xuất xấp xỉ Sakasegawa, rẻ về CPU và thiên cao (bảo thủ) — độ chính xác thật so với Erlang-C ghi ở bảng dưới (v0.10.4 sửa phát biểu "<10% khi $\rho<0{,}85$" cũ vốn chỉ đúng cho $c\le2$):

$$\boxed{W_q \approx \frac{L_q}{\lambda_{shop}}=\frac{\rho^{\sqrt{2(c+1)}-1}}{c\,(1-\rho)}\times t_s^{eff}},\qquad \rho = \frac{a}{c},\quad a=\lambda_{shop}\,t_s^{eff}=\frac{\lambda_{shop}}{\mu_{server}}$$

> **[v0.10.4 — SỬA LỖI, thay thế công thức ~~$W_q\approx\rho^{\sqrt{2(c+1)}}/(c(1-\rho))\cdot t_s$~~ của v0.1–v0.10.3].** Công thức Sakasegawa (1977) là của **số khách đang chờ**: $L_q\approx\rho^{\sqrt{2(c+1)}}/(1-\rho)$. Thời gian chờ có được từ định luật Little $W_q=L_q/\lambda$ với $\lambda=c\rho/t_s$, tức $W_q=\dfrac{\rho^{\sqrt{2(c+1)}}}{(1-\rho)\,c\rho}t_s$ — **có thêm $1/\rho$**, tương đương số mũ $\sqrt{2(c+1)}-1$. Bản cũ chia $L_q$ cho $c$ thay vì cho $c\rho$ nên $W_q^{cũ}=\rho\cdot W_q^{đúng}$. **Kiểm tra tay $c=1$ (M/M/1, chính xác):** $L_q=\rho^2/(1-\rho)$ (ρ=0,6 ⇒ 0,9 người); $\lambda=\rho/t_s=0{,}24$/phút; $W_q=L_q/\lambda=\rho\,t_s/(1-\rho)=0{,}6/0{,}4\times2{,}5=\mathbf{3{,}75}$ phút (không phải $0{,}9\times2{,}5=2{,}25$ phút — đó là $L_q\cdot t_s$, thứ không có đơn vị "thời gian chờ"). Tổng quát hóa: nhân thêm $(c_a^2+c_s^2)/2$ (Allen–Cunneen); với $c=1$, Poisson đến: $W_q=\dfrac{\rho\,(1+c_s^2)}{2(1-\rho)}t_s$ (Pollaczek–Khinchine, **chính xác**).
>
> **Độ chính xác so với Erlang-C (M/M/c, $W_q/t_s$; $\Delta\%$ = (Sakasegawa−Erlang-C)/Erlang-C; Economist tính độc lập):**
>
> | $c$ | $\rho$ | Erlang-C | Sakasegawa **mới** | $\Delta\%$ | ~~Sakasegawa cũ~~ | ~~$\Delta\%$~~ |
> | :-: | :-: | :-: | :-: | :-: | :-: | :-: |
> | 1 | mọi | $\rho/(1-\rho)$ | $=$ chính xác | **0** | $\rho^2/(1-\rho)$ | $-100(1-\rho)\%$ (−40% ở 0,6) |
> | 2 | 0,60 / 0,75 / 0,85 | 0,563 / 1,286 / 2,604 | 0,596 / 1,318 / 2,634 | +6,0 / +2,5 / +1,2 | 0,358 / 0,989 / 2,239 | −36 / −23 / −14 |
> | 3 | 0,60 / 0,75 / 0,85 | 0,296 / 0,757 / 1,623 | 0,328 / 0,788 / 1,651 | +10,8 / +4,1 / +1,7 | 0,197 / 0,591 / 1,403 | −34 / −22 / −14 |
> | 4 | 0,60 / 0,75 / 0,85 | 0,179 / 0,509 / 1,149 | 0,207 / 0,537 / 1,173 | +15,4 / +5,4 / +2,1 | 0,124 / 0,403 / 0,997 | −31 / −21 / −13 |
>
> **Quy tắc:** Sakasegawa mới luôn **thiên cao**; sai số tương đối ≤10% khi $c\le2$ ($\rho\ge0{,}5$), $c=3$ ($\rho\ge0{,}65$), $c=4$ ($\rho\ge0{,}75$); sai số tuyệt đối ≤ $0{,}04\,t_s$ với $c\le6$, $\rho\le0{,}9$ (≤ 0,1 phút ở $t_s=2{,}5$ — nhỏ hơn dung sai T6 ±0,5 phút). **Oracle kiểm thử cho $c\ge2$ dùng Erlang-C đúng** (rẻ khi chạy offline); Sakasegawa chỉ là hàm runtime. Nguồn: Sakasegawa, H. (1977), *Ann. Inst. Statist. Math.* 29, 67–75; Erlang-C/P-K: giáo trình hàng đợi chuẩn; kiểm đối chiếu bảng $c=2,\rho=0{,}5$: $L_q$ Sakasegawa 0,366 vs Erlang-C 0,333 (+9,8%).

trong đó $\lambda_{shop}$ = lưu lượng khách đến **riêng quán này** (sau MNL, không phải $\lambda(t)$ toàn khu phố), $c$ = số server (barista), $\mu_{server}=1/t_s^{eff}$. Thời gian chờ kỳ vọng tổng $\mathbb{E}[W_j] = W_q + t_s^{eff}$ — chính là biến dùng trong hàm hữu dụng MNL (2.7).

> **Điều kiện bắt buộc Tech Lead:** khi $\rho \ge 1$ công thức trên không hội tụ (hệ thống không ổn định) — phải chặn $W_q$ ở một **giá trị trần** (ví dụ $W_q^{max}=25$ phút = $T_{cancel}$) và để **hàng đợi vật lý dài ra** (khách nhìn thấy, gây balking) thay vì tính $W_q$ âm/vô hạn.

#### Ví dụ số (nối tiếp Mục 2.3 và 2.7)

Giờ 16:00, $\lambda(16{:}00)=167{,}6$ lượt/giờ toàn khu; thị phần quán ta (ví dụ 2.7) $=23{,}7\%$ ⇒ $\lambda_{shop}=39{,}72$ lượt/giờ $=0{,}662$ lượt/phút. Với $c_b=2$, $t_s=1{,}8$, $\sigma=0{,}92$, $\gamma_L=0$ (layout chuẩn), $\phi=0$:
$$t_s^{eff} = 1{,}8/0{,}92 = 1{,}957\text{ phút};\quad \mu_{server}=0{,}511\text{/phút};\quad a=0{,}662/0{,}511=1{,}296;\quad \rho=1{,}296/2=0{,}648$$
$$W_q \approx \frac{0{,}648^{\sqrt{6}-1}}{2(1-0{,}648)}\times1{,}957 = \frac{0{,}648^{1{,}449}}{0{,}704}\times1{,}957 = \frac{0{,}5334}{0{,}704}\times1{,}957 = 0{,}758\times1{,}957 \approx \mathbf{1{,}48\ \text{phút}}$$
$$\mathbb{E}[W_j] = 1{,}48 + 1{,}957 \approx \mathbf{3{,}44\ \text{phút}}$$

**[v0.10.4]** Bản cũ (số mũ $\sqrt6=2{,}449$): ~~$W_q=0{,}345/0{,}704\times1{,}957=0{,}96$ phút, $\mathbb E[W]=2{,}92$ phút~~ — thấp hơn đúng $\rho=0{,}648$ lần. Erlang-C đúng ($C=0{,}5096$; $W_q=C\,t_s/(c(1-\rho))$): $\mathbf{1{,}417}$ phút ⇒ Sakasegawa mới lệch +4,6%. Kết quả mới ($\mathbb E[W]=3{,}44$) gần hơn giá trị giả định $4{,}0$ phút của Mục 2.7 (lệch 14%, trước đây 27%)

So khớp cùng bậc độ lớn với giá trị giả định $4{,}0$ phút dùng minh họa ở Mục 2.7 (chênh lệch vì ví dụ 2.7 giả định giờ cao điểm hơn) — xác nhận mô hình hàng đợi và mô hình MNL **tự tham chiếu vòng kín** đúng như thiết kế (W ảnh hưởng $U$, $U$ ảnh hưởng $\lambda_{shop}$, $\lambda_{shop}$ ảnh hưởng $W$ — đây là lý do Mục 2.10.1 phải giải bằng mô phỏng số, không bằng công thức đóng).

### 3.3. Balking (bỏ đi trước khi vào hàng) và Reneging (bỏ hàng giữa chừng)

$$\Pr(\text{balk}) = \text{clamp}\Big(\theta \times \max\big(0,\ \frac{L_{queue}-L_{tol}}{L_{tol}}\big),\ 0,\ 1\Big)$$

trong đó $L_{queue}$ = số khách đang đứng chờ quan sát được tại thời điểm khách mới đến (biến $V_j$/$\mathbb{E}[W_j]$ trong MNL đã phản ánh phần "từ chối trước" qua hữu dụng âm; $\Pr(balk)$ là lớp **vật lý bổ sung** khi hàng đã dài, mang tính tức thời hơn kỳ vọng dài hạn).

Reneging (khách đã vào hàng rồi bỏ): mỗi khách có ngưỡng kiên nhẫn ngẫu nhiên $T_i \sim \text{Exp}(1/T_{pat})$; khách rời hàng nếu thời gian chờ thực tế $> T_i$. Với đơn App, hệ thống tự hủy ở $T_{cancel}$ bất kể $T_{pat}$.

**Ví dụ:** $L_{queue}=7$, $L_{tol}=4$, $\theta=0{,}20$: $\Pr(\text{balk}) = 0{,}20\times(7-4)/4 = 0{,}15$ — 15% khách mới đến nhìn hàng dài 7 người sẽ quay đi ngay không xếp hàng.

### 3.4. Tác động của Layout & Nhân sự lên doanh thu

Hai kênh truyền dẫn: (a) $L$ (quãng đường chu trình) → $t_s^{eff}$ → $W_q$ → $\beta_W\mathbb{E}[W]$ trong MNL → mất khách; (b) thiếu nhân sự ($c_b$ thấp) → $\mu$ thấp → $\rho$ cao → $W_q$ nổ phi tuyến (mẫu số $(1-\rho)$ tiến về 0). **Bài học thiết kế:** tăng $c_b$ từ 2 lên 3 ở giờ cao điểm rẻ hơn nhiều so với hậu quả mất khách vì hàng đợi — Tester nên kiểm chứng điểm gãy $\rho=0{,}85$ (ngưỡng $SI$ vàng, tương tự Mục 2.11) làm mốc cảnh báo UI "Cân nhắc thêm ca".

---

## 4. MÔ HÌNH CHI PHÍ (Cost Model)

### 4.1. Phân rã Định phí (Fixed Cost) — theo tháng, không đổi theo sản lượng ngắn hạn

$$FC = Rent + \sum w_{FT,i}(1+\iota_{er}) + Dep + \frac{Fee_{lic}}{12} + Ins_{fixed} + Maint_{base}$$

| Khoản | Công thức/Giá trị `[GIA DINH]` baseline (60m², 3 FT) | Ghi chú |
| :--- | :--- | :--- |
| Thuê mặt bằng | $Rent = 31.800.000$ | từ 1.5 |
| Lương cứng FT (gross×hệ số BH) | $3\times8.500.000\times1{,}215 = 30.982.500$ | 3 vị trí: quản lý, bếp trưởng, 1 FT |
| Khấu hao | $Dep = FA_{gross}/\text{đời sống TB} = 450.000.000/60\text{ tháng} = 7.500.000$ | đường thẳng, 5 năm |
| Lệ phí môn bài | $2.000.000/12 = 166.667$ | — |
| Bảo trì cơ bản | $1.500.000$ | `[GIA DINH]` |
| **$FC$ (không kể lãi vay)** | **71.949.167** | dùng cho $BEP_{EBIT}$ |
| Lãi vay (nếu có nợ) | $Debt \times k_d/12$ | **không** cộng vào $FC$ hoạt động — xem Mục 6.1 |

### 4.2. Phân rã Biến phí (Variable Cost) — theo đơn vị bán (món/đơn)

$$VC_{unit} = \underbrace{c_{ing}}_{\text{nguyên liệu}} + \underbrace{c_{pack}}_{\text{bao bì}} + \underbrace{\mathbb{1}_{app}\cdot\alpha_{app}\cdot p}_{\text{hoa hồng}} + \underbrace{\mu_{pay}\cdot\eta_{cashless}\cdot p}_{\text{phí quẹt thẻ}} + \underbrace{\psi\cdot c_{ing}}_{\text{hao hụt}} + \underbrace{bonus_{order}}_{\text{thưởng đơn}}$$

**Ví dụ số (1 ly, $p=50.000$, $c_{ing}=16.000$, $c_{pack}=2.000$, kênh tại quán):**
$$VC = 16.000 + 2.000 + 0 + (0{,}013\times0{,}55\times50.000) + (0{,}065\times16.000) + 0 = 16.000+2.000+357{,}5+1.040 = \mathbf{19.397{,}5}$$
$$CM = 50.000 - 19.397{,}5 = \mathbf{30.602{,}5};\quad \%CM = 61{,}2\%$$

So với $CM=32.000$ ở `[GOC]` KB1 (chỉ trừ nguyên liệu+bao bì=18.000): **chênh lệch 1.397,5 VNĐ/ly** chính là phí quẹt thẻ + hao hụt bị kịch bản gốc bỏ sót — nhỏ nhưng tích lũy ở quy mô 3.500 ly/tháng = **4,89 triệu VNĐ/tháng** lãi góp "biến mất" nếu không mô hình hóa.

### 4.3. Chi phí bán-biến đổi (Semi-variable) — lương PT & điện

$$Cost_{PT} = \sum_{ca} h_{ca}\times w_{PT}\times(1+\iota_{er}),\qquad Cost_{elec} \approx Cost_{base} + \delta_{elec}\times\text{giờ máy chạy cao điểm}$$

Lương PT **không** cố định tháng (khác $w_{FT}$) nhưng cũng **không** biến đổi theo từng ly bán ra — biến đổi theo **số ca** chủ quán xếp lịch. Đây là biến quyết định của người chơi (Mục 3.4), không phải hàm tự động của sản lượng.

### 4.4. P&L tháng mẫu (ráp từ 4.1–4.3, baseline 3.500 ly/tháng, không VAT/CIT)

| Dòng | Giá trị (VNĐ) |
| :--- | :--- |
| Doanh thu | 175.000.000 |
| Biến phí ($VC_{unit}\times 3.500$) | 67.891.250 |
| **Lãi góp ($CM_{tot}$)** | **107.108.750** |
| Định phí hoạt động ($FC$, mục 4.1) | 71.949.167 |
| Lương PT (2 ca/ngày × 30 ngày × 8h × 30.000 × 1,215) | 17.496.000 |
| **$EBIT$** | **17.663.583** |
| Lãi vay (nếu $Debt=0$) | 0 |
| **$EBT$** | **17.663.583** |

> So với $+22.000.000$ ở `[GOC]` KB1: chênh lệch vì mô hình chi phí đầy đủ hơn (phí quẹt thẻ, hao hụt, lương PT tách riêng khỏi "định phí 90tr" gộp của kịch bản gốc). Khuyến nghị Tester dùng bảng 4.4 làm bộ số đối chiếu tay cho module kế toán.

---

## 5. HỆ THỐNG KẾ TOÁN (Accounting Engine)

### 5.1. Chart of Accounts (giản lược, đủ cho P&L/CF/BS khớp)

| Mã | Tài khoản | Loại | Ghi chú |
| :--- | :--- | :--- | :--- |
| 111 | Tiền mặt tại két | Tài sản | $Cash_{till}$ |
| 112 | Tiền gửi ngân hàng | Tài sản | $Cash_{bank}$ |
| 131 | Phải thu App | Tài sản | $AR_{app}$ |
| 136 | Phải thu B2B/khác | Tài sản | $AR_{b2b}$ |
| 152 | Tồn kho nguyên liệu | Tài sản | $Inv$ |
| 242 | Chi phí trả trước | Tài sản | $Prepaid$ |
| 211/214 | TSCĐ / Khấu hao lũy kế | Tài sản (ghi âm) | $FA_{gross}$, $AccDep$ |
| 331 | Phải trả nhà cung cấp | Nợ | $AP$ |
| 341 | Vay ngân hàng | Nợ | $Debt$ |
| 3331 | Thuế GTGT phải nộp | Nợ | VAT khoán (5.3) |
| 3334 | Thuế TNDN phải nộp | Nợ | $t_{CIT}$ |
| 411 | Vốn góp chủ sở hữu | Vốn CSH | $Equity_{paid}$ |
| 421 | LN sau thuế chưa phân phối | Vốn CSH | $RE$ |
| 511 | Doanh thu bán hàng | Doanh thu | — |
| 632 | Giá vốn hàng bán | Chi phí | nguyên liệu + bao bì + hao hụt |
| 641 | Chi phí bán hàng | Chi phí | hoa hồng App, marketing, phí quẹt thẻ |
| 642 | Chi phí quản lý | Chi phí | lương, thuê, khấu hao, bảo trì |
| 635 | Chi phí tài chính | Chi phí | lãi vay, lãi thấu chi, lỗ tỷ giá (Mục 13) |
| 515 | Doanh thu tài chính | Doanh thu | lãi tiền gửi, lãi tỷ giá (Mục 13) |
| 821 | Chi phí thuế TNDN | Chi phí | $t_{CIT}\times EBT^+$ |

**Chốt chính thức (Vòng 2, C-13) — `CostBehavior` cho 4 account FX mới (Mục 13):**

| AccountCode | CostBehavior | Lý do |
| :--- | :--- | :--- |
| `RealizedFxGainLoss` | **NotApplicable** | Chi phí/thu nhập tài chính phi hoạt động, không gắn với 1 đơn vị bán ra |
| `UnrealizedFxGainLoss` | **NotApplicable** | Như trên; kèm `IsCashAccount=false` |
| `ApSupplierForeign` | **NotApplicable** | Là tài khoản Nợ (Balance Sheet), không phải dòng P&L — `CostBehavior` không áp dụng về bản chất |
| `TranslationAdjustmentOci` | **NotApplicable** | Đi thẳng vào OCI (Vốn chủ sở hữu), không qua P&L |

Lý do chung: $CM_{unit}$ và $FC_{opex}$ (Mục 6 #1, #6) loại trừ mọi khoản mục tài chính phi hoạt động để tách hòa vốn hoạt động ($BEP_{EBIT}$) khỏi hòa vốn tài chính ($BEP_{EBT}$) — gán `Fixed` hoặc `Variable` cho 4 account trên sẽ làm $BEP$/$CM$ trồi sụt theo biến động tỷ giá hằng ngày dù vận hành không đổi. Cùng lý do này, `InterestExpense` cũng phải ở ngoài `Sum(Behavior==Fixed)` dùng cho $BEP_{EBIT}$ (xem Mục 4.1) — Tech Lead đã tự sửa đúng hướng này trong `04_technical_architecture_spec.md` (xem Changelog v0.4, C-20).

### 5.2. Bút toán kép mẫu cho các nghiệp vụ chính

| Nghiệp vụ | Nợ | Có |
| :--- | :--- | :--- |
| Bán hàng tại quán (tiền mặt) | 111 Tiền mặt | 511 Doanh thu |
| Bán hàng qua App (ghi nhận công nợ) | 131 Phải thu App | 511 Doanh thu |
| Ghi nhận giá vốn khi bán | 632 Giá vốn | 152 Tồn kho |
| App thanh toán (trừ hoa hồng) | 111 Tiền mặt; 641 Hoa hồng | 131 Phải thu App |
| Mua nguyên liệu trả chậm | 152 Tồn kho | 331 Phải trả NCC |
| Trả nhà cung cấp | 331 Phải trả NCC | 111/112 Tiền |
| Trả lương | 642 Chi phí quản lý | 111/112 Tiền |
| Khấu hao tháng | 642 Chi phí quản lý | 214 Khấu hao lũy kế |
| Giải ngân vay | 112 Tiền gửi | 341 Vay |
| Trả lãi vay | 635 Chi phí tài chính | 111/112 Tiền |
| Trả gốc vay | 341 Vay | 111/112 Tiền |
| Trích thuế TNDN cuối kỳ | 821 Chi phí thuế | 3334 Thuế TNDN phải nộp |
| Kết chuyển lãi/lỗ | 511,515→421 ; 632,641,642,635,821→421 | — |
| Góp vốn chủ sở hữu | 111/112 Tiền | 411 Vốn góp |
| Chia cổ tức | 421 LN chưa phân phối | 111/112 Tiền |

### 5.3. Đảm bảo P&L / CF / BS khớp

Nguyên tắc triển khai bắt buộc (song song V-05/V-06 ở Mục 1.6):
1. **Mọi** thay đổi số dư tài khoản phải đi qua một bút toán kép — không có "set trực tiếp" biến trạng thái ở nơi khác trong code (single source of truth = ledger).
2. $CF$ gián tiếp = $Net Income$ + Khấu hao $-\Delta AR -\Delta Inv +\Delta AP +\Delta$(các khoản phải trả khác) $- CapEx + \Delta Debt + \Delta Equity$. Đối chiếu bằng $CF$ trực tiếp (tổng các dòng tiền mặt 111/112 thực) — hai cách phải cho **cùng một số dư cuối kỳ**, sai lệch > 1 VNĐ là lỗi hệ thống (không phải lỗi làm tròn, vì V-08 đã cấm làm tròn ẩn).
3. $BS$ đóng mỗi cuối ngày: $Assets = Liabilities + Equity$ phải đúng tuyệt đối (V-06); công cụ debug nên log "trial balance" mỗi 1.440 tick.

### 5.4. AR/AP — chốt chính thức là thực thể có kỳ hạn thật (Vòng 2, C-14)

**Quyết định:** $AR$ (131, 136) và $AP$ (331, cả `ApSupplierForeign` ngoại tệ) **phải** là thực thể có kỳ hạn thật — mỗi dòng hóa đơn/đơn hàng có ngày phát sinh và ngày đến hạn riêng (sub-ledger theo từng khoản mục), **không** phải một con số tổng cộng với một độ trễ bình quân. Đã xác nhận khớp với kiến trúc kỹ thuật hiện có: `04_technical_architecture_spec.md` §6.3 đã cài `ledger.AttachReceivableSchedule(... dueTick: tick + DSO×1440 ...)` cho `ArAppDelivery`, và `M-15 PayableSystem` theo dõi `Payable[]` theo DPO — kiến trúc đã đi đúng hướng line-item, nay được khóa dứt khoát ở tầng đặc tả kinh tế để không bị lùi về phương án "độ trễ gộp".

**Lý do kinh tế:** một con số tổng + độ trễ trung bình không thể tái hiện `BR-010` (cắt công nợ nếu trễ hạn ≥2 lần/90 ngày — cần biết *lần nào* trễ), `BR-002` (chiết khấu trả sớm theo điều khoản *từng* hóa đơn), hay đánh giá lại tỷ giá cuối kỳ (`UnrealizedFxGainLoss`, Mục 13) — vốn phải áp closing rate lên **từng khoản phải trả ngoại tệ còn mở riêng lẻ** theo tỷ giá lịch sử ghi nhận ban đầu của chính nó, không thể làm với số dư gộp đã trộn nhiều tỷ giá ghi nhận khác nhau.

**Bất biến kiểm tra được:** số dư GL (`ArAppDelivery`, `ApSupplier`, `ApSupplierForeign`...) phải luôn **bằng tổng các dòng sub-ledger còn mở**, kiểm tra mỗi lần đóng sổ, song song V-05/V-06.

### 5.5. Chốt Q-02 — Thuế khoán theo %doanh thu cho MVP (Vòng 2, C-18)

**Quyết định:** dùng **thuế khoán theo %doanh thu cho MVP (M0–M4)** (mô hình đã dùng ở 4.4/5.1), hoãn mô hình credit-invoice VAT đầy đủ (khấu trừ đầu vào) sang giai đoạn sau. Lý do: (1) đúng thực tế đa số hộ kinh doanh/doanh nghiệp siêu nhỏ F&B Việt Nam, đúng với đối tượng người chơi đang đóng vai (chủ quán nhỏ, không có bộ phận kế toán thuế); (2) credit-invoice đòi hỏi theo dõi VAT đầu vào/đầu ra trên từng hóa đơn mua — tăng độ phức tạp UI/kế toán không tương xứng với giá trị học tập ở 6 tháng đầu game. Đã xóa khỏi danh sách câu hỏi mở (xem Mục 12.3).

---

## 6. RÀ SOÁT 9 NHÓM CÔNG THỨC GỐC (PHẦN 5.2 `kich_ban_game.md`)

| # | Công thức gốc | Đánh giá | Công thức chuẩn thay thế |
| :--- | :--- | :--- | :--- |
| 1 | $CM$, $BEP = FC_{total}/CM$ với $FC_{total}$ **gồm lãi vay** | **Sai một phần.** Trộn lẫn hòa vốn hoạt động và hòa vốn tài chính; đồng thời lẫn "ly" và "đơn hàng" (Mục 2.8 cảnh báo $AOV\ne p$) | Tách 3 $BEP$: $BEP_{EBIT}=FC_{opex}/CM$; $BEP_{EBT}=(FC_{opex}+\text{Lãi vay})/CM$; $BEP_{cash}=(FC_{opex}+\text{Trả gốc}+\text{Lãi vay}-Dep)/CM$. Dùng $CM$ bình quân trên **đơn hàng** ($AOV$-based), không trên "ly" |
| 2 | $CCC=DIO+DSO-DPO$ (ngày) | **Đúng** như một chỉ số số-ngày, nhưng **sai khi quy đổi sang tiền** bằng $CCC\times COGS/\text{ngày}$ | $WC = DIO\times\frac{COGS}{30} + DSO\times\frac{Revenue}{30} - DPO\times\frac{COGS}{30}$ — ba mẫu số khác nhau; xem chứng minh số ở Mục 7.3 |
| 3 | $FCF=OCF-CapEx$; $Runway=Cash/Burn$ | **Đúng về công thức**, nhưng thiếu định nghĩa "Cash khả dụng" | $Cash_{avail}=Cash_{till}+Cash_{bank}+OD_{limit}$ (hạn mức thấu chi chưa dùng cũng là runway thật); $Runway=Cash_{avail}/Burn_{net}$ |
| 4 | $OC=$ lãi suất phi rủi ro trên vốn tự có $+$ lương thị trường; $EP=NI-OC$ | **Đúng về khái niệm**, nhưng $NI$ là lợi nhuận **sau thuế**, còn lương thị trường bỏ lỡ cũng là thu nhập **trước thuế cá nhân** của chủ — so sánh lệch chuẩn | Dùng $OC = k_{dep}\times Equity_{paid} + w_{owner}\times(1-t_{PIT,eff})$ với $t_{PIT,eff}$ `[GIA DINH]` 10% để đồng bộ nền sau-thuế; nêu rõ trong UI là ước lượng |
| 5 | $LTV=AOV\times f\times Lifespan\times\%CM$; $Payback=CAC/(AOV\times f\times\%CM)$; ngưỡng $LTV/CAC\ge3$ | **Đúng dạng naïve**, nhưng $Lifespan$ không nên là hằng số giả định | **[Chốt Q-03, Vòng 2, C-18]** $Lifespan=1/churn_{monthly}$ suy từ churn quan sát được, nhưng **chỉ mở khóa sau khi có ≥3 tháng dữ liệu vận hành thật** (nhất quán với E-10/ROIC ≥6 tháng, Mục 7.2/9.1; mốc ngắn hơn vì churn quan sát được theo tháng ngay từ ≥2 điểm liên tiếp, không cần chờ 1 chu kỳ mùa vụ); trước đó hiển thị `[GIA DINH]` mặc định có nhãn "ước lượng, chưa đủ dữ liệu". `churn_monthly` nên là trung bình trượt 3 tháng gần nhất để tránh outlier. Cân nhắc $LTV$ có discount: $LTV=\sum_{m=1}^{Lifespan}\frac{AOV\cdot f\cdot\%CM}{(1+k_e/12)^m}$ cho người chơi nâng cao (tùy chọn hiển thị, mặc định dùng bản naïve cho dễ dạy ở tháng 1–2) |
| 6 | $DOL=Total\,CM/EBIT$ | **Đúng công thức**, nhưng $EBIT$ phải dùng **cùng định nghĩa $FC_{opex}$** như mục 1 (không lãi vay) để không mâu thuẫn với $BEP$ | Giữ công thức, ép buộc dùng chung $FC_{opex}$; clamp hiển thị khi $|EBIT|<5\%\,CM_{tot}$ (gần điểm hòa vốn, $DOL\to\infty$, phải cảnh báo "không ổn định" thay vì hiện số khổng lồ |
| 7 | $ROIC=NOPAT/InvestedCapital$ | **Đúng công thức**, nhưng ví dụ áp dụng ở KB2 sai cách tính cả tử và mẫu | $NOPAT=EBIT\times(1-t_{CIT})$; $InvestedCapital = CapEx + Dep_{rent} + WC_{net}$ ($WC_{net}=Inv+AR-AP$, **không** bỏ qua); xem Mục 7.2 |
| 8 | $Burn\,Multiple = NetBurn/NetNewRevenue$ | **Đúng**, không cần sửa | giữ nguyên |
| 9 | $EV=\sum FCF_t/(1+WACC)^t + TV/(1+WACC)^n$, $TV=FCF_n(1+g)/(WACC-g)$ | **Sai khi dùng cho một cửa hàng đi thuê có kỳ hạn hữu hạn** — Gordon Growth giả định dòng tiền vĩnh viễn, không hợp với hợp đồng thuê 3 năm | Chân trời hữu hạn $n=$ số tháng còn lại của hợp đồng thuê; $TV_n = EBITDA_n\times Multiple_{exit}$ (`[TK]` 2–3× cho quán độc lập VN) thay Gordon Growth; xem ví dụ số ở Mục 0 (840tr vs 2.197tr) |

---

## 7. KIỂM CHỨNG SỐ LIỆU 4 KỊCH BẢN (PHẦN 6 `kich_ban_game.md`)

### 7.1. Kịch bản 1 (Siêu Sale App)

Tính lại độc lập Option A: $CM_{app}=30.000-(18.000+12.500)=-500$; $9.000\times(-500)=-4.500.000$; $-4.500.000-90.000.000-15.000.000=\mathbf{-109.500.000}$ — **khớp đúng** số gốc. Option B: $CM_{combo}=60.000-(24.000+15.000)=21.000$; $Tổng\,CM=2.500\times32.000+5.000\times21.000=185.000.000$; $185.000.000-90.000.000-10.000.000=\mathbf{+85.000.000}$ — **khớp đúng**. **Kết luận:** toán học của Kịch bản 1 là **đúng**, chỉ thiếu thuế (xem Mục 0 điểm 1) — áp $t_{CIT}=20\%$ vào Option B (lãi dương, chịu thuế): $NI_B=85.000.000\times0{,}8=68.000.000$; Option A lỗ nên không chịu thuế (có $NOL$ chuyển sang kỳ sau). Kết luận định hướng không đổi.

### 7.2. Kịch bản 2 — đối chứng phát hiện của Giảng viên về $ROIC=140\%$

**Giảng viên (`02_learning_design_spec.md` Vấn đề #5) kết luận:** $ROIC_{B2B}=140\%$/năm sai vì (a) dùng lợi nhuận ròng chứ không phải $NOPAT$, (b) vốn đầu tư thiếu vốn lưu động (bếp B2B có $AR$ lớn từ 4 khách doanh nghiệp), (c) 140% không bền vững và sẽ bị cơ chế bão hòa kéo về, (d) bỏ qua rủi ro tập trung khách hàng.

**Tôi xác nhận toàn bộ 4 điểm.** Tự tính lại độc lập:
$$NOPAT = 35.000.000\times(1-20\%)\times12 = 336.000.000\text{/năm}$$
Ước lượng vốn lưu động `[GIA DINH]` (kịch bản gốc không cho doanh thu bếp B2B, giả định biên lợi nhuận ròng ~30% trên doanh thu để suy ngược): doanh thu ước $\approx 115.000.000$/tháng, $COGS\approx70\%=80.500.000$/tháng $=2.683.333$/ngày.
$$AR = DSO_{15}\times\frac{115.000.000\times12/360}=20\times(115.000.000/30)=76.667.000;\quad Inv=10\times2.683.333=26.833.000$$
$$WC_{net}\approx 76.667.000+26.833.000-AP(\approx0,\text{giả định trả ngay nguyên liệu})=103.500.000$$
$$InvestedCapital = 300.000.000+103.500.000=403.500.000$$
$$ROIC_{corrected}=336.000.000/403.500.000=\mathbf{83{,}3\%/năm}$$

**Kết luận đối chứng:** con số đúng sau khi sửa phương pháp là **~83%/năm**, thấp hơn 140% đáng kể nhưng **vẫn cao bất thường** cho một hoạt động chỉ phụ thuộc 4 khách hàng. Tôi đồng thuận với kiến nghị E-8 của Giảng viên: **thiết kế lại dải $ROIC$ của mọi cơ hội đầu tư trong game về 25–45%/năm**, không dùng 83% hay 140% làm ví dụ chuẩn, và bắt buộc hiển thị dòng rủi ro tập trung khách hàng (25%/khách) cạnh mọi thẻ $ROIC$.

### 7.3. Kịch bản 3 — đối chứng phát hiện của Giảng viên về lỗi quy đổi $CCC$

**Giảng viên (KN-06, dòng 635) kết luận:** không được tính $CCC\times COGS/\text{ngày}$ vì chân $DSO$ phải nhân doanh thu/ngày, không phải giá vốn/ngày.

**Tôi xác nhận và tính lại bằng phương pháp mức tồn (stock), độc lập với cách tính của Giảng viên:**

$WC = Inv+AR-AP$, với $Inv=DIO\times COGS/ngày$, $AR=DSO\times Revenue/ngày$, $AP=DPO\times COGS/ngày$.

| | $DIO$ | $DSO$ | $DPO$ | $Inv$ | $AR$ | $AP$ | $WC$ |
| :--- | :-: | :-: | :-: | :--- | :--- | :--- | :--- |
| Trước biến cố | 5 | 10 | 20 | $5\times6{,}0tr=30tr$ | $10\times15tr=150tr$ | $20\times6{,}0tr=120tr$ | **60tr** |
| Sau biến cố (A) | 5 | 10 | 0 | $5\times6{,}9tr=34{,}5tr$ | $150tr$ | $0$ | **184,5tr** |

$$\Delta WC = 184{,}5tr - 60tr = \mathbf{124{,}5\ \text{triệu VNĐ}}$$

**Khớp chính xác với con số 124,5tr đã nêu ở Mục 0** — đối chứng thành công bằng phương pháp độc lập (mức tồn thay vì delta-CCC). Về khoản "nợ cũ 120tr": phân rã $\Delta WC=\Delta Inv-\Delta AP = 4{,}5tr-(-120tr)=124{,}5tr$ — khoản $AP_{old}=120tr$ **đã nằm sẵn trong $\Delta AP$**, cộng thêm riêng là đếm trùng, xác nhận đúng như Giảng viên và Mục 0 đã chỉ ra.

**Hệ quả quan trọng bị cả bản gốc và v0.2 chưa nêu rõ:** thiếu hụt thanh khoản thật của Option A là $124{,}5tr - 120tr\,(\text{tiền mặt sẵn có}) = \mathbf{4{,}5\ \text{triệu VNĐ}}$, **không phải** $-103{,}5tr$ (gốc) hay khủng hoảng "vỡ nợ ngay lập tức". Kịch bản gốc **phóng đại mức độ nghiêm trọng** của Option A do cộng dồn sai. Option B tính lại: $Inv=2\times6{,}9tr=13{,}8tr$, $AR=4\times15tr=60tr$, $AP=0$ ⇒ $WC_B=73{,}8tr$ ⇒ $\Delta WC_B=13{,}8tr$ — dễ dàng trang trải bằng tiền mặt sẵn có, không cần đến hạn mức thấu chi 100tr. **Kết luận giáo dục đề xuất cho Giảng viên:** bài học đúng không phải "suýt vỡ nợ, phải vay gấp" mà là "quản trị vốn lưu động chủ động giúp giảm 90% nhu cầu vốn bổ sung" — một bài học về **hiệu quả**, nhẹ nhàng hơn nhưng chính xác hơn bài học về **sinh tồn**.

### 7.4. Kịch bản 4 (Sunk Cost / Pivot)

Option A: khớp đúng về mặt số học gốc. Option B: xác nhận lại phát hiện đã nêu ở Mục 0 điểm 5 bằng tính toán độc lập. Chuyển 100% sang kênh giao hàng kéo $\%CM$ về vùng $25$–$37\%$ (hoa hồng App 25% + bao bì, theo Mục 2.12 kênh App chỉ đạt 54% $\%CM$ tương đối so với dine-in, tức $\%CM_{App}\approx0{,}54\times64\%\approx34{,}6\%$ nếu dùng $\%CM$ gốc 64%, hoặc thấp hơn nếu dùng $\%CM$ đã hiệu chỉnh 61,2% ở Mục 4.2 → $\approx33\%$):
$$NI_B = 115.000.000\times0{,}33 - 45.000.000 = 37.950.000-45.000.000=\mathbf{-7.050.000}\text{ (lỗ)}$$
Dù dùng cận trên 37%: $115tr\times0{,}37-45tr=42{,}55tr-45tr=\mathbf{-2{,}45tr}$ (vẫn lỗ). **Xác nhận: Option B đổi dấu từ lãi +18,25tr (gốc) thành lỗ nhẹ**, không phải thắng lợi rõ ràng như kịch bản gốc trình bày — đúng như Mục 0 điểm 5 đã cảnh báo. Khuyến nghị gửi BA: Option B trong game nên **vẫn tốt hơn Option A** (ít lỗ hơn, giữ được vốn) nhưng **không nên hiện màu xanh "thành công" tuyệt đối** — đây là bài học "ít tệ hơn" (lesser evil), không phải "pivot thần kỳ".

---

## 8. HIỆU CHỈNH CÂN BẰNG GAME (Difficulty Tuning)

### 8.1. Ba mức độ khó

| Tham số thay đổi | Dễ | Chuẩn (Normal) | Khó |
| :--- | :--- | :--- | :--- |
| $Equity_{paid}$ khởi điểm | 650.000.000 | 500.000.000 | 380.000.000 |
| $AP_{limit}$ | 160.000.000 | 120.000.000 | 80.000.000 |
| $\theta$ (balking) | 0,15 | 0,20 | 0,28 |
| Biên độ cú sốc mùa (5.5) | ×0,85 | ×1,00 | ×1,20 |
| $N$ đối thủ khởi điểm | 5 | 8 | 12 |
| Tần suất biến cố xấu (Mục 10) | -30% | chuẩn | +40% |
| $k_d$ lãi vay | 1.100bp | 1.300bp | 1.600bp |

Nguyên tắc: **không** chỉnh công thức giữa 3 mức, chỉ chỉnh **tham số đầu vào** — đảm bảo người chơi học đúng một mô hình kinh tế duy nhất ở mọi độ khó, chỉ khác biên độ rủi ro.

### 8.2. Đường cong lợi nhuận kỳ vọng Tháng 1–6 (mức Chuẩn, vận hành đúng)

| Tháng | $EBT$ kỳ vọng (triệu VNĐ) | Ghi chú |
| :--- | :--- | :--- |
| 1 | −15 đến −5 | Xây thương hiệu $B$ (2.9) còn thấp, $CAC$ cao |
| 2 | 0 đến +8 | Vượt $BEP_{EBIT}$ lần đầu nếu vận hành tốt |
| 3 | +8 đến +18 | $B$ bão hòa quanh $B^*=0{,}624$; $CCC$ nên âm |
| 4 | +12 đến +22 | Ổn định; cơ hội đầu tư thứ 2 (ARC-02..04) mở |
| 5 | **−30% so với Tháng 4** (cú sốc Tết, Mục 2.5) | Bắt buộc, dạy quản trị tiền mặt |
| 6 | +15 đến +25 (hồi phục) | Đủ dữ liệu 6 tháng cho $ROIC$ chuẩn hóa (Mục 6 #7) |

### 8.3. Ngưỡng thất bại (Bankruptcy Trigger)

Kế thừa `[GOC]` §4.4, định lượng hóa: **Cảnh báo Vàng** khi $Cash_{avail} < 1\times Burn_{net}$ trong 2 tuần liên tiếp; **Cảnh báo Đỏ / khởi động quy trình phá sản** khi $Cash_{avail}<0$ và không còn hạn mức thấu chi, kéo dài $>5$ ngày liên tục **hoặc** $Equity$ sổ sách $<0$ trong 2 kỳ đóng sổ liên tiếp (mất vốn — theo luật DN thực tế là ngưỡng cảnh báo pháp lý).

---

## 9. DANH SÁCH LỖ HỔNG KINH TẾ (Exploit) — 27 mục

### 9.1. Nhóm Đơn-người-chơi / Một-cửa-hàng (15 mục kế thừa, hiệu chỉnh cơ chế chặn)

| # | Exploit | Cơ chế chặn |
| :-- | :--- | :--- |
| E-01 | Bán dưới giá vốn để "mua" thị phần vô hạn (không giới hạn vốn) | $CM<0$ kéo dài $>N$ ngày → cảnh báo bắt buộc + giới hạn Runway thật (Mục 3) tự nhiên chặn |
| E-02 | Vay nợ xoay vòng để trả nợ cũ (Ponzi nội bộ 1 công ty) | $V$-03 chặn $Debt>0{,}5TI$; điểm tín dụng $CS$ giảm khi tỷ lệ nợ/EBITDA vượt ngưỡng |
| E-03 | Khai khống doanh thu bằng đơn ảo để đẩy $B_j$ (word-of-mouth) | Đơn hàng phải gắn khách NPC/người chơi thật có $Cash$ di chuyển; log phát hiện đơn giá trị 0 hoặc lặp pattern |
| E-04 | Giữ hàng tồn vượt mức để tránh ghi nhận hao hụt | $\psi$ áp dụng theo thời gian tồn (hao hụt lũy tiến theo $DIO$ thực tế, không phải hằng số) |
| E-05 | Trì hoãn trả lương để giữ tiền mặt đẹp cuối kỳ báo cáo | Lương là nghĩa vụ ghi nhận theo kỳ phát sinh (accrual), không theo kỳ chi trả — $AP_{wage}$ tích lũy vẫn hiện trong $BS$ |
| E-06 | Rửa chi phí cá nhân chủ quán vào chi phí quán (thổi phồng $FC$ để giảm thuế hiển thị nhưng vẫn giữ tiền) | $w_{owner}$ là chi phí cơ hội tách biệt (Mục 6 #4), không phải chi phí sổ sách có thể tùy chỉnh |
| E-07 | Khấu hao nhanh bất thường để giảm thuế rồi đổi tài sản | $Dep$ theo đường thẳng cố định theo đời sống tài sản chuẩn, không cho người chơi chỉnh phương pháp khấu hao ở MVP |
| E-08 | Lợi dụng $DCF$ Gordon Growth vĩnh viễn để tự định giá quán ảo cao rồi "bán" cho chính mình qua tài khoản phụ | Đã sửa ở Mục 6 #9 (chân trời hữu hạn + exit multiple); thêm giới hạn giao dịch M&A giữa các tài khoản cùng IP/device fingerprint |
| E-09 | Dùng khuyến mãi 2% tiền mặt (Kịch bản 3 Option B) liên tục vô hạn để giảm $DSO$ ảo mà không tính phí thật vào $CM$ | Khuyến mãi phải trừ trực tiếp vào $CM_{unit}$ của đơn đó, không tách riêng "chi phí marketing" |
| E-10 | Annualize $ROIC$ từ 1 tháng tốt nhất (Mục 6 #7 cảnh báo) | $ROIC$ chỉ hiển thị khi $\ge6$ tháng dữ liệu (đã xác nhận ở Mục 7.2) |
| E-11 | Gộp lãi vay vào $FC$ để $BEP$ trông thấp hơn khi quảng cáo trong game (lừa nhà đầu tư người chơi khác) | 3 loại $BEP$ (Mục 6 #1) bắt buộc hiện đồng thời trong hồ sơ công khai (due diligence) |
| E-12 | Lợi dụng làm tròn số nguyên `int64` tích lũy qua hàng triệu giao dịch | V-08: chia tiền dùng `int128` trung gian, làm tròn tường minh một chiều; kiểm tra bất biến tổng tiền mỗi N giao dịch |
| E-13 | Mở — đóng — mở lại quán liên tục để reset $B_j$ xấu và né cảnh báo bão hòa | $B_j$ gắn với **mã số thuế / pháp nhân** người chơi, không gắn với quán; mở lại giữ lại 50% $B_j$ cũ trong 90 ngày |
| E-14 | Chạy quảng cáo ảo (marketing budget) không claim để đẩy $B_j$ mà không tốn tiền thật | Mọi `$M_t` trong công thức 2.9 phải là chi tiêu thật đã trừ $Cash$, có bút toán kép |
| E-15 | Thao túng $DOL$ hiển thị bằng cách tạm ẩn $FC$ (ví dụ hoãn ghi khấu hao) để quảng cáo rủi ro thấp cho nhà đầu tư | $Dep$ ghi tự động mỗi kỳ đóng sổ, không có nút "bỏ qua kỳ này" |

> **Xác nhận tương thích kinh tế (Vòng 2, C-16):** BR-006 (khóa 180 ngày, liên quan trực tiếp E-13) đã được BA quyết định miễn trừ theo `beneficialOwnerId` (chủ sở hữu thực hưởng lợi) thay vì theo hình thức pháp lý (nhượng quyền hay không). Về kinh tế, quyết định này **tương thích hoàn toàn**: mục đích BR-006 là một mục tiêu học tập (làm chủ đơn vị kinh tế của 1 quán trước khi mở rộng), không phải một giới hạn vốn — nhượng quyền thật (royalty model, chỉ thu phí %DT, không điều hành) không vi phạm mục tiêu này, còn nhượng quyền giả (vẫn điều hành qua `beneficialOwnerId` trùng) là lách luật kiểu E-13 và phải bị chặn bằng đúng cơ chế trên. Không cần sửa công thức kinh tế nào ở tài liệu này.

### 9.2. Nhóm Nhiều-người-chơi / Thế giới chia sẻ (12 mục mới, theo C-05/Brief #01)

| # | Exploit | Cơ chế chặn |
| :-- | :--- | :--- |
| E-16 | Tài khoản phụ (alt account) tự giao dịch với nhau để tạo doanh thu/đánh giá ảo | Giới hạn giao dịch giữa các tài khoản cùng thiết bị/IP; review có trọng số giảm nếu tài khoản mới tạo <7 ngày |
| E-17 | Thông đồng giá giữa 2 người chơi để cùng ép giá nhà cung cấp thứ 3 (cartel mua) | Liên minh thu mua (7.1) có trần hoa lợi; giám sát biến động giá bất thường > 2 lần biến thiên chuẩn |
| E-18 | Chuyển giá nội bộ giữa 2 pháp nhân cùng người chơi ở 2 thị trường để dồn lợi nhuận về nơi thuế thấp | RISK-M13 (Mục 13.7): giá giao dịch nội bộ phải trong biên độ giá thị trường quan sát được, vượt biên độ bị điều tra |
| E-19 | Rửa tiền qua hợp đồng cho vay ngang hàng giả (vay rồi "mất khả năng trả" có chủ đích để chuyển tiền) | Hợp đồng vay bắt buộc có tài sản bảo đảm định giá độc lập; vỡ nợ kích hoạt audit log công khai |
| E-20 | Bơm uy tín (Trust Score) giả bằng vòng tròn review chéo | Trọng số review giảm theo mức tương quan mạng xã hội (đã từng giao dịch với nhau quá nhiều) |
| E-21 | Chủ nhà (ARC-03) tăng giá thuê đúng lúc khách thuê sắp hết hạn để ép bán rẻ tài sản | Hợp đồng thuê dài hạn có điều khoản ưu tiên gia hạn (7.3-4) là mặc định có thể mua, giới hạn mức tăng giá thuê theo chu kỳ |
| E-22 | Dùng vị thế nhà đầu tư (ARC-02) để pha loãng cổ phần người sáng lập không giới hạn | TRAP-15 nguyên gốc: bắt buộc điều khoản chống pha loãng (anti-dilution) mặc định trong template hợp đồng |
| E-23 | Giữ quyền kiểm soát bằng không công bố báo cáo cho nhà đầu tư thiểu số (TRAP-14) | Báo cáo tháng xuất trực tiếp từ ledger cho mọi cổ đông $\ge5\%$, không qua "tự khai" |
| E-24 | Thao túng $CAC(N)$ (Mục 2.11) bằng tài khoản phụ đấu giá quảng cáo ảo để đẩy chi phí marketing của đối thủ thật | Đấu giá quảng cáo giới hạn 1 vị thế thầu/pháp nhân đã KYC; phát hiện đấu giá không claim |
| E-25 | Khai thác NPC-fill (DEC-013): chiếm vị thế rồi bỏ hoạt động để NPC gánh lỗ vô hạn thay | NPC chỉ gánh theo cùng luật kinh tế thật (có thể phá sản); vị thế bỏ hoang quá 14 ngày bị thanh lý tự động |
| E-26 | Vay ngang hàng lãi suất thấp bất thường giữa 2 tài khoản cùng người chơi để tạo "lợi nhuận tài chính" ảo | V-09 ($k_d>k_{dep}+400bp$) áp cho **mọi** cặp vay, không riêng vay ngân hàng; cảnh báo cặp vay lãi suất ngoài biên độ thị trường quan sát |
| E-27 | Mua đứt toàn bộ mặt bằng khu vực (land banking) để độc quyền không cho đối thủ mới gia nhập | Hạn mức sở hữu bất động sản theo % tổng mặt bằng khu phố; thuế bất động sản để trống (vacancy tax) nếu không vận hành |

---

## 10. MÔ HÌNH BIẾN CỐ NGẪU NHIÊN (Random Event Model)

### 10.1. Kiến trúc chọn biến cố

Mỗi ngày game, tại một giờ cố định (00:00), hệ thống rút biến cố từ một **bảng trọng số theo nhóm** (không đồng xác suất), seed = `hash(world_seed, day, "event")`:

$$\Pr(\text{nhóm } g) = \frac{w_g}{\sum w_g},\qquad \Pr(\text{biến cố } e\mid g) = \frac{w_e}{\sum_{e\in g} w_e}$$

| Nhóm | Trọng số $w_g$ | Ví dụ biến cố | Biên độ tác động `[GIA DINH]` |
| :--- | :-: | :--- | :--- |
| Thời tiết (đã có ở 2.6) | liên tục mỗi giờ | — | — |
| Thị trường/cạnh tranh | 25 | Đối thủ giảm giá, KOL review, đối thủ mới mở | $\pm10\%$–$30\%$ lưu lượng cục bộ, 3–14 ngày |
| Chuỗi cung ứng | 20 | Tăng giá NCC, cắt $DPO$, thiếu hàng | giá $+5\%$ đến $+25\%$; $DPO$ giảm 5–20 ngày |
| Nhân sự | 15 | Nghỉ việc, ốm, săn đầu người | $-1$ đến $-2$ nhân sự hiệu dụng, 1–7 ngày |
| Pháp lý/tuân thủ | 10 | Thanh tra, tố cáo (7.3-3) | phạt $2$–$15$ triệu hoặc đóng cửa 1–3 ngày nếu vi phạm |
| Vĩ mô/mùa vụ (2.5) | theo lịch, không rút ngẫu nhiên | Tết, hè, tuần thi | xem bảng 2.5 |
| Tỷ giá (Mục 13) | liên tục mỗi ngày | Cú sốc tỷ giá | xem 13.1 |
| May mắn (tích cực) | 15 | Đơn sỉ bất ngờ, viral video | $+15\%$ đến $+50\%$ lưu lượng, 1–3 ngày |
| Thiên tai/khẩn cấp | 5 | Mất điện, ngập, cháy nhỏ | đóng cửa 0,5–2 ngày, thiệt hại tài sản $1$–$5\%$ $FA_{gross}$ |

### 10.2. Phân bố xác suất biên độ

Biên độ tác động trong mỗi nhóm lấy mẫu từ **Beta/PERT** (có min-mode-max, tránh đuôi dài phi thực tế của Normal/Lognormal cho một game giáo dục):
$$x \sim \text{PERT}(min, mode, max),\quad \mathbb{E}[x]=\frac{min+4\cdot mode+max}{6}$$
Ví dụ "Tăng giá NCC": $min=5\%, mode=10\%, max=25\%\Rightarrow\mathbb{E}=11{,}7\%$ — khớp tinh thần ví dụ $+15\%$ của `[GOC]` Kịch bản 3 (nằm trong khoảng hợp lý, không phải giá trị cực đoan nhất).

### 10.3. Tần suất kỳ vọng

$\lambda_{event}=1{,}0$ biến cố đáng kể/tuần ở mức Chuẩn (Mục 8.1 điều chỉnh $\pm$). Biến cố Pháp lý/thiên tai giới hạn tối đa 1 lần/30 ngày để tránh chồng chất (stacking) làm bài học bị nhiễu.

---

## 11. KINH TẾ THẾ GIỚI CHIA SẺ (Shared-World Economics)

### 11.1. Nhu cầu nhiều người bán

Đã mô hình ở Mục 2 (MNL + bão hòa 2.11); điểm bổ sung cho thế giới chia sẻ: $N$ trong 2.11 là **số pháp nhân có hoạt động**, không phải tổng số người chơi — mỗi người chơi có thể giữ nhiều vị thế (ARC-01..07) nhưng chỉ ARC-01 (Operator) cộng vào $N$ của hàm cầu người tiêu dùng.

### 11.2. Thị trường yếu tố đầu vào nội sinh

Giá thuê, lương, nguyên liệu trở thành **giá cân bằng cung-cầu giữa người chơi**, không còn là hằng số:

$$P_{factor,t+1} = P_{factor,t}\times\Big(1+\eta_{factor}\cdot\frac{D_t-S_t}{S_t}\Big),\quad \text{clamp vào } [0{,}5\times P_{anchor},\ 2{,}0\times P_{anchor}]$$

$D_t$ = tổng cầu yếu tố (số quán cần thuê mặt bằng/thuê nhân sự/mua nguyên liệu trong khu), $S_t$ = tổng cung do người chơi (chủ nhà ARC-03, nhà cung cấp ARC-04) + NPC-fill cung cấp. $P_{anchor}$ = giá NPC neo ở Mục 1.5, đóng vai trò **sàn/trần** chống shock giá quá đà khi ít người chơi (5 người) gây thị trường mỏng.

**Ví dụ:** $Rent_{anchor}=31.800.000$, $\eta_{factor}=0{,}08$, $D_t=12$ quán muốn thuê, $S_t=9$ mặt bằng trống: $Rent_{t+1}=31.800.000\times(1+0{,}08\times3/9)=31.800.000\times1{,}0267=\mathbf{32.648.000}$ — tăng nhẹ 2,7%, phản ánh thiếu cung mặt bằng mà không gây sốc giá.

### 11.3. Thị trường vốn giữa người chơi

Cho vay ngang hàng định giá theo rủi ro tín dụng (mở rộng $k_d$ cố định ở 1.5):
$$k_{d,p2p} = k_{dep} + Spread_{base} + Spread_{risk}(CS_{borrower}),\quad Spread_{risk}(CS)= \max\big(0,\ (700-CS)\times3\,bp\big)$$
$CS=650$ (trung bình) ⇒ $Spread_{risk}=150bp$; $k_{d,p2p}=550+300+150=1.000bp=10\%$/năm — hợp lý, thấp hơn ngân hàng (13%) vì không có chi phí vận hành ngân hàng, nhưng V-09 vẫn phải đảm bảo $>k_{dep}+400bp$.

### 11.4. Chỉ số sức khỏe nền kinh tế server

| Chỉ số | Công thức | Ngưỡng can thiệp |
| :--- | :--- | :--- |
| Gini thu nhập chủ quán | chuẩn (Lorenz curve trên $NOPAT$ hàng tháng) | $>0{,}55$ → tăng hỗ trợ NPC cho vay cho quán nhỏ |
| Tỷ lệ phá sản/tháng | $\#phá sản/\#quán hoạt động$ | $>8\%$ → nới $AP_{limit}$ NPC tạm thời |
| Giá thuê bình quân/$Rent_{anchor}$ | tỷ lệ | $>1{,}5$ → mở thêm mặt bằng NPC |
| Tốc độ cung tiền server ($M$) | $\Delta(\sum Cash)/\sum Cash$ | $>5\%$/tháng → tăng faucet sink (11.5) |

### 11.5. Vĩ mô server — Faucet & Sink

| Faucet (tạo tiền) | Sink (hủy tiền) |
| :--- | :--- |
| Vốn góp ban đầu người chơi mới | Thuế GTGT/TNDN (5.1) |
| Lãi tiền gửi NPC bank | Khấu hao (không mất tiền thật nhưng giảm giá trị sổ sách — không phải sink tiền mặt) |
| Thanh lý tài sản NPC mua lại | Hao hụt nguyên liệu ($\psi$) |
| — | Phí giao dịch (MDR, hoa hồng App) |
| — | Phạt vi phạm tuân thủ (10.1) |
| — | Phí thu xếp vay, lãi vay trả cho NPC bank |

$TAM$ co giãn theo số người bán & người chơi hoạt động (thay $T_{day}$ hằng số, C-06):
$$T_{day}^{world} = T_{day}^{base}\times\Big(0{,}7+0{,}3\times\frac{PlayerCount_{active}}{PlayerCount_{ref}}\Big),\quad PlayerCount_{ref}=30$$

### 11.6. Quy tắc scale 5 → 60 người chơi

| $PlayerCount$ | Điều chỉnh | Lý do |
| :-- | :--- | :--- |
| 5–14 | $N_{ref}=4$; $P_{factor}$ biên clamp hẹp $[0{,}8;1{,}2]$ | Thị trường mỏng, tránh shock giá |
| 15–30 | $N_{ref}=8$ (baseline Mục 2.11) | Vùng được hiệu chỉnh kỹ nhất |
| 31–45 | $N_{ref}=14$; mở thị trường vốn p2p đầy đủ | Đủ thanh khoản cho vay ngang hàng |
| 46–60 | $N_{ref}=20$; kích hoạt toàn bộ ARC-05..07 cho người chơi | Đủ mật độ cho vị thế môi giới/KOL có việc làm |

### 11.7. Lý thuyết game cho các đòn cạnh tranh (7.3)

Bán phá giá (Predatory Pricing) là **trò chơi chi phí chìm kiểu "chicken"**: bên vốn mỏng hơn thua nếu cả hai cùng giữ giá thấp. Điều kiện thắng của người bị tấn công (không giảm giá theo):
$$Runway_{defender} > \frac{|CM_{attacker}|\times q_{attacker}}{Burn_{attacker}}\times \text{(thời gian đối thủ chịu lỗ trước khi cạn vốn)}$$
tức phòng thủ chỉ cần **sống lâu hơn kẻ tấn công cạn vốn**, không cần thắng về giá — đúng cơ chế 7.3-1 đã thiết kế, nay có điều kiện định lượng để UI hiển thị "đối thủ còn cầm cự được ước tính X tháng" (suy từ $CM$ quan sát được và $Burn$ công khai một phần).

### 11.8. Mô hình kinh tế 6 vị thế ARC-02..07

| Vị thế | Biến trạng thái chính | Công thức lợi nhuận | Rủi ro chính |
| :--- | :--- | :--- | :--- |
| ARC-02 Nhà đầu tư | $Equity_{stake}$, $Cost_{basis}$ | $Return = Dividend + (EV_{exit}-Cost_{basis})\times stake\%$ | Pha loãng (E-22), thông tin bất cân xứng (E-23) |
| ARC-03 Chủ nhà | $RealEstate_{value}$, $Rent_t$ | $Yield = Rent_t\times12/RealEstate_{value}$ | Mặt bằng trống, khách thuê phá sản (mất $Rent$ tương lai) |
| ARC-04 Nhà cung cấp/Bếp TT | $Capacity$, $\#khách B2B$ | $NOPAT = (p_{wholesale}-c_{unit})\times Q - FC_{supplier}$ | Tập trung khách hàng (7.2), tồn kho hư hỏng |
| ARC-05 Chủ nợ P2P | $LoanBook$, $CS$ của bên vay | $Return = \sum k_{d,p2p,i}\times Loan_i - LossRate\times Loan_{defaulted}$ | Vỡ nợ, tài sản bảo đảm mất giá |
| ARC-06 KOL | $Reputation$, $\#hợp đồng$ | $Fee_{review}\times\#hợp đồng - \text{mất uy tín nếu review sai}\times Penalty$ | Quảng bá quán tệ → mất $Reputation$, giảm $Fee$ tương lai |
| ARC-07 Môi giới | $\#giao dịch$, $NetworkSize$ | $Commission\% \times GiaTriGiaoDich$ | Thị trường đóng băng → hết giao dịch |

### 11.9. Lý thuyết game — Profit-Sharing chống "săn đầu người" (Vòng 2, C-17) `[GIA DINH — cần playtest hiệu chỉnh]`

Profit-Sharing (US-067) **không triệt tiêu hoàn toàn** đòn "săn đầu người" (US-044) — chỉ nâng chi phí của đòn tấn công:

$$\Pr(\text{rời đi}\mid\text{có đề nghị}) = \Pr_{base}(\text{rời đi}) \times \Big(1-\lambda\cdot\min\big(1,\ \tfrac{PV(ProfitShare)}{Premium_{offer}}\big)\Big),\quad \lambda = 0{,}6\ \text{[GIA DINH]}$$

Trong đó $PV(ProfitShare)$ = giá trị hiện tại kỳ vọng của dòng chia sẻ lợi nhuận còn lại (biến đổi, có rủi ro, phụ thuộc $CM$ tăng thêm thực tế); $Premium_{offer}$ = mức tăng lương cố định, chắc chắn mà đối thủ chào. $\lambda<1$ vì Profit-Sharing là thu nhập biến đổi/rủi ro còn lời chào đối thủ thường cố định — nhân sự ác cảm rủi ro chỉ coi một phần giá trị Profit-Sharing tương đương tiền chắc. Nếu $Premium_{offer}$ đủ lớn, $\Pr(\text{rời đi})>0$ vẫn — đòn săn đầu người **vẫn khả thi**, chỉ đắt hơn.

**Tham số kèm theo:** trần $ProfitShare\%\le15\%$ áp lên **CM tăng thêm so với baseline** (không áp lên toàn bộ CM) — bảo vệ cấu trúc lợi nhuận gốc của chủ quán, đồng thời giữ $PV(ProfitShare)$ đủ thấp để không áp đảo mọi lời chào cạnh tranh. `ProfitShareValue` cần được cài như biến ngẫu nhiên có kỳ vọng và phương sai (không phải hằng số) để $\lambda$ có ý nghĩa thống kê thật.

### 11.10. Phân rã nguyên nhân Post-Mortem — xác nhận KHÔNG dùng Shapley cho bảng sản lượng (Vòng 2, C-19)

Theo quyết định của Giảng viên (§19.2/§2 cross-review Giảng viên): **giữ phân rã tuyến tính-phần dư (counterfactual tuần tự N1–N4)** cho bảng phân rã **sản lượng** của Post-Mortem — không đề xuất Shapley value ở bất kỳ mức đơn giản hóa nào cho bảng này, vì (i) mô hình chạy một lần tại đường đi quan sát được (D-8), còn Shapley đòi hỏi nhiều tổ hợp phản thực; (ii) 4 nguồn đã cộng đúng 100% trong ví dụ kiểm chứng, không có phần dư tương tác đáng kể; (iii) mục tiêu sư phạm là chuỗi nhân quả theo thời gian, bị Shapley (trung bình hóa theo mọi thứ tự tổ hợp) xóa mất.

**Giữ Shapley 2-người làm phương án kỹ thuật phụ, tùy chọn (optional)** — chỉ áp dụng cho bảng **phân rã lợi nhuận** (không áp cho bảng phân rã sản lượng), và chỉ khi Tech Lead thấy cần tách tương tác thật giữa N1 (hành động đối thủ) và N3 (quyết định phản ứng của người chơi):

$$\phi(N1) = \tfrac{1}{2}\Big[(f(N1,\emptyset)-f(\emptyset,\emptyset)) + (f(N1,N3)-f(\emptyset,N3))\Big],\qquad \phi(N3)=\Delta_{total}-\phi(N1)$$

Chỉ cần 4 lượt chạy mô phỏng phản thực (không nổ tổ hợp), chạy **sau khi** đã chốt dữ liệu thật — không vi phạm D-8, không re-run mô phỏng chính, chỉ dùng cho báo cáo bổ sung khi cần tách đúng phần "N1 gây ra tình huống" khỏi phần "N3 chọn sai trong tình huống đó".

---

## 12. YÊU CẦU & XUNG ĐỘT GỬI VAI TRÒ KHÁC

### 12.1. Yêu cầu gửi Tech Lead

1. Mọi phép chia tiền dùng `int128` trung gian (V-08); ledger bút toán kép là nguồn sự thật duy nhất (5.3).
2. Cài đặt Sakasegawa queueing (Mục 3.2) ở tick 1 phút, chặn $\rho\ge1$ bằng trần $W_q$, không để NaN/Infinity lan vào MNL.
3. Determinism cấp shard: mọi RNG (nhu cầu 2.1, biến cố 10.1, tỷ giá 13.1) seed từ `world_seed` + khóa ngữ cảnh, tái lập được 100% khi replay log — điều kiện tiên quyết để Post-Mortem đáng tin.
4. Chống gian lận kinh tế nhiều người chơi: phát hiện giao dịch giữa tài khoản cùng fingerprint (E-16, E-26); rate-limit giao dịch nội bộ.
5. (Mới, Brief #02) Kiểu `Money{minorUnits:int64; currency:CurrencyCode}`; cấm cộng khác tiền tệ ở compile-time; `FxRate` time-series deterministic theo seed (Mục 13.1); ledger lưu đủ 3 lớp tiền tệ (transaction/functional/presentation) ngay từ M0–M1, không migrate sau.

### 12.2. Yêu cầu gửi Giảng viên & BA

1. Xác nhận lại rubric LO-19 (ROIC vs WACC) dùng dải 25–45%/năm theo Mục 7.2, không dùng 83% hay 140% làm ví dụ chuẩn trong microcopy.
2. Viết lại tinh thần bài học Kịch bản 3 theo kết luận Mục 7.3: không phải "suýt vỡ nợ" mà là "quản trị vốn lưu động chủ động giảm 90% nhu cầu vốn bổ sung" — cần BA cập nhật nội dung Post-Mortem mẫu tương ứng.
3. Kịch bản 4 Option B nên hiển thị như "ít tệ hơn" không phải "thành công" (Mục 7.4) — BA cập nhật màu sắc/khung UI Post-Mortem.
4. (Mới, Brief #02) Giảng viên cần LO mới về rủi ro tỷ giá theo đúng thứ tự mở khóa ở Mục 13.8; BA cần Data Dictionary bổ sung `Currency, FxRate, FxPosition, ForwardContract, ImportOrder, CustomsDeclaration, Country, TaxRegime` và story cho sàn đổi tiền + hợp đồng kỳ hạn (chi tiết Mục 13.8).

### 12.3. Xung đột / Câu hỏi mở cho vòng 2

> **Đã chốt ở Vòng 2 (xem Changelog C-14/C-18), không còn là câu hỏi mở:** Q-01 ($AR/AP$ có kỳ hạn thật — Mục 5.4), Q-02 (thuế khoán %DT — Mục 5.5), Q-03 ($Lifespan$ suy từ churn, mở khóa sau ≥3 tháng — Mục 6 #5).

| Mã | Câu hỏi | Vì sao chưa tự quyết được |
| :--- | :--- | :--- |
| Q-04 | Mức hoa lợi trần cho Liên minh thu mua (E-17) là bao nhiêu % trước khi coi là cartel? | Cần BA/Vận hành viên shard cân bằng theo playtest thực tế, không phải số lý thuyết |

---

## 13. KINH TẾ ĐA TIỀN TỆ (Multi-Currency Economics — tích hợp Brief #02)

> **Ghi chú Vòng 1E (DEC-062):** Nhật Bản/Hàn Quốc/Hoa Kỳ/Eurozone trong mục này **tạm hoãn vô thời hạn** theo Scope Change Brief #05; toàn bộ nội dung dưới đây **giữ nguyên làm tài liệu lưu trữ** (archival) để mở lại khi cần, không bị xoá hay viết lại. Việt Nam + Trung Quốc là 2 nước Must-have hiện tại — xem bảng tham số theo **địa phương thật** ở Mục 15 (thay cho cách tiếp cận "quốc gia trừu tượng" của mục này).

### 13.1. Mô hình sinh tỷ giá

Random walk có xu hướng (drift) cộng cú sốc theo biến cố, theo log-giá để tránh tỷ giá âm, deterministic theo seed:

$$\ln S_{t+1} = \ln S_t + \mu_{drift} + \sigma_{daily}\cdot Z_t + J_t,\qquad Z_t = \Phi^{-1}\big(\text{hash}(world\_seed, \text{"fx"}, pair, day)\big)$$

$J_t$ = cú sốc rời rạc từ nhóm biến cố "Tỷ giá" (Mục 10.1), $J_t\sim\text{PERT}$ hai phía (âm/dương), xảy ra với $\Pr\approx8\%$/ngày. Tất cả tỷ giá lưu **so với USD** (V-xx mới, xem 13.6) rồi suy cặp chéo — đúng theo chốt của Brief #02 Mục 2.1 ("tránh bất nhất") và chặn E-captured RISK-M14.

| Cặp | $\mu_{drift}$/ngày (để ra đúng xu hướng năm của Brief) | $\sigma_{daily}$ | Biên clamp |
| :--- | :--- | :--- | :--- |
| USD/VND | $+0{,}0070\%$ (≈2,5%/năm, giữa khoảng 1–4%) | $0{,}10\%$ | $[22.000;\ 29.000]$ |
| USD/CNY | $+0{,}0011\%$ (≈0,4%/năm, biên hẹp) | $0{,}08\%$ | $[6{,}5;\ 7{,}7]$ |
| USD/JPY | $0{,}0000\%$ (không xu hướng rõ, biên rộng do $\sigma$) | $0{,}35\%$ | $[120;\ 185]$ |
| USD/KRW | $+0{,}0020\%$ | $0{,}22\%$ | $[1.150;\ 1.550]$ |
| EUR/USD | $0{,}0000\%$ | $0{,}18\%$ | $[0{,}95;\ 1{,}20]$ |

> Yêu cầu bắt buộc của Brief #02 ("biến động đủ cảm nhận nhưng không phá sản quán chỉ bán nội địa"): với $\sigma_{daily}=0{,}10\%$ (VND), biến động 30 ngày $\approx 0{,}10\%\times\sqrt{30}=0{,}55\%$ — không đủ để tự nó phá sản một quán chỉ giao dịch VND (đúng yêu cầu); nhưng với $JPY$ ($\sigma=0{,}35\%$), biến động 30 ngày $\approx1{,}92\%$ — đủ lớn để tạo bài học tỷ giá thật cho người nhập khẩu từ Nhật, đúng mục đích thiết kế.

### 13.2. Bảng tham số 6 quốc gia — hiệu chỉnh lại bảng `[GIA DINH]` của Brief #02 Mục 5

Tôi **giữ nguyên phần lớn** bảng gốc của Brief #02 vì các khoảng giá trị khớp với số liệu vĩ mô công khai ở mức hợp lý cho MVP; chỉ hiệu chỉnh 3 điểm có rủi ro mất cân bằng gameplay, kèm lập luận:

| Tham số | VN | Nhật | Hàn | Trung Quốc | Hoa Kỳ | Eurozone | Thay đổi so với Brief |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| Giá cà phê (nội tệ) | 50.000₫ | JP¥520 | ₩5.000 | CN¥25 | $4,50 | €3,50 | giữ nguyên |
| Lương PT/giờ | 30.000₫ | JP¥1.150 | ₩10.000 | CN¥25 | $15,00 | €12,50 | giữ nguyên |
| Thuê nhỏ/tháng | 40tr₫ | JP¥400.000 | ₩3.500.000 | CN¥25.000 | $5.500 | €3.800 | giữ nguyên |
| Lãi vay SME/năm | 9–12% | **1–3%→ đề xuất 2–4%** | 5–7% | 4–6% | 8–11% | 5–8% | Nâng sàn Nhật từ 1% lên 2%: lãi suất âm/cực thấp thật của Nhật là chính sách đặc biệt (BOJ), dùng 1% làm sàn game sẽ biến "vay JPY" thành chiến lược vượt trội tuyệt đối bất chấp rủi ro tỷ giá — vi phạm chính nguyên tắc cân bằng mà Brief #02 §6 muốn dạy |
| Hoa hồng App | 20–27% | 30–37% | 15–25% | 18–25% | 25–30% | 28–33% | giữ nguyên, đã có khoảng rộng tốt |
| Tỷ lệ chi phí nhân công/DT | 18–25% | 28–35% | 28–34% | 20–26% | 30–35% | 30–36% | giữ nguyên |
| Thuế TNDN | 20% | ≈30% | 19–24% | 25% | 21%+bang | 25–30% | giữ nguyên |
| Thuế GTGT/tiêu dùng | 8–10% | 10% | 10% | 6–13% | 0–10% | 19–21% | giữ nguyên |

**Lý do giữ phần còn lại:** các khoảng này đã tạo đúng hiệu ứng "không nước nào dễ" (xem kiểm chứng toán học ở 13.5) — thay đổi thêm sẽ phải hiệu chỉnh lại toàn bộ cân bằng, nên để Vòng 2 playtest thật quyết định.

### 13.3. Công thức Landed Cost — ví dụ số thứ 2 (nhập hạt cà phê từ Eurozone)

$$\text{Landed Cost} = (P_{FOB}\times FX) + Ship + Ins + Duty + CustomsFee + BankFee + Spoilage$$

Ví dụ: FOB €10.000, $EUR/USD=1{,}08$, $USD/VND=25.400$ ⇒ $EUR/VND = 1{,}08\times25.400=27.432$.

| Thành phần | Tính toán | VNĐ |
| :--- | :--- | :--- |
| $P_{FOB}\times FX$ | $10.000\times27.432$ | 274.320.000 |
| Vận chuyển | `[GIA DINH]` | 15.000.000 |
| Bảo hiểm | `[GIA DINH]` 0,5% FOB | 1.371.600 |
| Thuế nhập khẩu (hạt cà phê, 5%) | $5\%\times(274{,}32tr+15tr+1{,}37tr)$ | 14.534.580 |
| Phí hải quan | `[GIA DINH]` | 2.000.000 |
| Phí ngân hàng (LC, 0,5%) | $0{,}5\%\times274{,}32tr$ | 1.371.600 |
| Hao hụt vận chuyển (1,5%) | $1{,}5\%\times274{,}32tr$ | 4.114.800 |
| **Tổng Landed Cost** | | **312.712.580** |

So với giá FOB thuần quy đổi (274.320.000), chi phí thực tế **cao hơn 14%** — đúng cảnh báo của Brief #02 Mục 4 rằng nhập khẩu "không chỉ là quy đổi tiền".

### 13.4. Ba loại chênh lệch tỷ giá — xác nhận công thức Brief #02 Mục 3 và ví dụ số thứ 2

**Xác nhận:** phân loại Realized/Unrealized/CTA và quy tắc quy đổi (3.2 của brief) **đúng chuẩn IAS 21/ASC 830** đơn giản hóa hợp lý cho game; không cần sửa.

**Ví dụ số thứ 2 — vay ngân hàng bằng EUR cho quán ở Hàn Quốc:** vay €50.000 khi $EUR/KRW=1.080\times1.350/1=1.458.000$... (suy qua USD: $EUR/USD=1{,}08$, $USD/KRW=1.350$ ⇒ $EUR/KRW=1{,}08\times1.350=1.458$). Nhận nợ ghi: $50.000\times1.458=72.900.000$₩. Cuối quý, $EUR/USD$ tăng lên $1{,}12$ (EUR mạnh lên) ⇒ $EUR/KRW=1{,}12\times1.350=1.512$ ⇒ dư nợ đánh giá lại $=50.000\times1.512=75.600.000$₩ ⇒ **lỗ tỷ giá chưa thực hiện $2.700.000$₩** ghi vào 635/341 (tăng nợ), không ảnh hưởng tiền mặt nhưng làm xấu tỷ lệ $Debt/Equity$ và có thể kéo $CS$ xuống — đúng bài học Brief #02 muốn dạy về vay rẻ bằng ngoại tệ (đối chiếu 11.3 lãi suất p2p).

### 13.5. Định giá hợp đồng kỳ hạn (Forward) đơn giản hóa

Dùng ngang giá lãi suất (Interest Rate Parity) tuyến tính hóa cho dễ tính tay trong game:

$$F = S\times\Big(1+(i_{domestic}-i_{foreign})\times\frac{T}{360}\Big)$$

**Ví dụ:** chốt tỷ giá $USD/JPY$ kỳ hạn 90 ngày để trả tiền nhập khẩu, $S=150$, $i_{VND}$ không liên quan (đây là cặp USD/JPY) — dùng $i_{USD}=5\%$/năm, $i_{JPY}=2\%$/năm (lãi suất SME tương ứng, bảng 13.2):
$$F = 150\times\Big(1+(0{,}05-0{,}02)\times\frac{90}{360}\Big)=150\times(1+0{,}0075)=\mathbf{151{,}125}$$
JPY tăng giá kỳ hạn (số JPY/USD giảm... ở đây tăng vì JPY là "foreign" lãi thấp hơn — đồng lãi suất thấp hơn có xu hướng tăng giá kỳ hạn theo IRP, khớp lý thuyết). Phí kỳ hạn so với giao ngay: $151{,}125-150=1{,}125$ điểm $=0{,}75\%$ — đây chính là "phí phòng hộ không miễn phí" mà Brief #02 Mục 4.1 nhắc tới.

### 13.6. Cân bằng để không quốc gia nào vượt trội — kiểm chứng toán học (viết lại chính thức ở Vòng 2, C-15)

**Lỗi đã sửa:** bản v0.3 dùng chung mốc 3.500 ly/tháng cho cả 6 nước để tính $\%Rent_{implied}$, khiến Hoa Kỳ (109,6%) và Eurozone (107,2%) vượt 100% chi phí/doanh thu một cách **giả tạo** — không phải lỗi cân bằng thật, mà lỗi phương pháp quy mô tham chiếu. Giảng viên phát hiện thêm: ở cùng bảng đó, **Nhật Bản cũng vượt 100% (100,7%)**, nhưng điều này chưa được nêu tên ở bản v0.3 — nghiêm trọng hơn vì Việt Nam + **Nhật Bản là 2 nước MVP Must**, mở ở M3, trong khi Mỹ/EU chỉ Should/Won't và có thể chờ playtest tới M6. Một baseline "vận hành đúng" mà không có lợi nhuận vì lý do kết cấu (không phải vì tỷ giá hay lựa chọn người chơi) phá vỡ chính nguyên tắc "thất bại có kiểm soát" của game — vì vậy mục này được tính lại **ngay**, không chờ Vòng 2 playtest, với **Nhật Bản ưu tiên Cao**.

**Công thức chính thức — sản lượng tham chiếu riêng theo quốc gia:**

$$Q_{ref,country} = \frac{Rent_{country}}{Price_{country}\times \tau_{rent}},\qquad \tau_{rent} = 22\%\ \text{[GIA DINH]}$$

$\tau_{rent}$ = tỷ trọng thuê mặt bằng/doanh thu **mục tiêu**, giữ **cố định** giữa các quốc gia (neo theo trung bình quan sát được ở VN 22,9% và Nhật 22,0% trong bảng gốc — hai nước này tình cờ đã khớp quy mô tham chiếu 3.500 ly đúng theo trực giác thị trường). Nguyên tắc kinh tế: **quy mô quán (sản lượng) phải co giãn theo giá thuê địa phương, không phải ngược lại** — ở các thành phố lớn phương Tây hay các thị trường giá thuê cao, quán phải lớn hơn/đông khách hơn để duy trì cùng tỷ trọng chi phí thuê ("kinh tế quy mô bù giá thuê").

**Kết quả áp dụng công thức — $Q_{ref}$ cho cả 6 quốc gia:**

| Nước | $Rent$ | $Price$ | $Q_{ref}$ (ly/tháng) | So với 3.500 gốc |
| :-- | :-- | :-- | :-- | :-- |
| VN | 40tr₫ | 50.000₫ | **3.636** | +3,9% |
| **Nhật** | ¥400.000 | ¥520 | **3.497** | −0,1% |
| Hàn | ₩3,5tr | ₩5.000 | **3.182** | −9,1% |
| Trung Quốc | ¥25.000 | ¥25 | **4.545** | +29,9% |
| Hoa Kỳ | $5.500 | $4,50 | **5.556** | +58,7% |
| Eurozone | €3.800 | €3,50 | **4.935** | +41,0% |

> **Nhật Bản ($Q_{ref}=3.497$ ly/tháng):** gần như không đổi so với mốc gốc 3.500 (−0,1%) — nghĩa là baseline "vận hành đúng" của Nhật **không hề là một baseline không thể thắng**; lỗi nằm hoàn toàn ở công thức $\%Rent_{implied}$ (xem bảng dưới), không phải ở quy mô quán Nhật cần lớn hơn thực tế.

**Tính lại $\%Cost_{total}$ với $Q_{ref}$ mới (thay cho mốc 3.500 chung):** vì $Q_{ref}$ được định nghĩa để $\%Rent_{implied}=\tau_{rent}=22\%$ **đúng cho mọi nước** theo xây dựng của công thức, bảng cân bằng dưới đây dùng $\%Rent_{implied}=22\%$ thống nhất, giữ nguyên $\%COGS$, $\%Labor_{mid}$, $\%Commission\times26\%$ từ bảng gốc 13.2, tính lại $\%Tax_{eff}$:

| Nước | $\%COGS$ | $\%Labor_{mid}$ | $\%Rent_{implied}$ (mới, $=\tau_{rent}$) | $\%Comm\times26\%$ | $\%Tax_{eff}$ | **$\%Cost_{total}$** |
| :-- | :-: | :-: | :-: | :-: | :-: | :-: |
| VN | 35% | 21,5% | 22,0% | 6,1% | $20\%\times(100-84{,}6)=3{,}1\%$ | **87,7%** |
| **Nhật** | 35% | 31,5% | 22,0% | 8,7% | $30\%\times(100-97{,}2)=0{,}8\%$ | **98,0%** |
| Hàn | 35% | 31% | 22,0% | 5,2% | $21{,}5\%\times(100-93{,}2)=1{,}5\%$ | **94,7%** |
| Trung Quốc | 35% | 23% | 22,0% | 5,6% | $25\%\times(100-85{,}6)=3{,}6\%$ | **89,2%** |
| Hoa Kỳ | 35% | 32,5% | 22,0% | 7,2% | $21\%\times(100-96{,}7)=0{,}7\%$ | **97,4%** |
| Eurozone | 35% | 33% | 22,0% | 7,9% | $27{,}5\%\times(100-97{,}9)=0{,}6\%$ | **98,5%** |

✅ **Kết quả:** cả 6 nước nay nằm trong dải **87,7–98,5%** — không nước nào vượt 100% chi phí/doanh thu, đúng mục tiêu "không nước nào vượt trội tuyệt đối hay bị bóp nghẹt tuyệt đối" của Brief #02. **Nhật Bản còn ≈98,0%** (có lãi mỏng ~2% CM còn lại trước các chi phí semi-variable/tài chính khác) — baseline MVP Must không còn mang tính kết cấu "không thể thắng". Hoa Kỳ ≈97,4%, Eurozone ≈98,5% (Should/Won't, có thể hiệu chỉnh tiếp ở playtest Vòng 2 nếu mở trước M6).

**Việc cần làm ở vai trò khác (đã có ở Mục 12, nhắc lại ưu tiên):** Tech Lead thêm field `ReferenceMonthlyVolume` theo quốc gia vào `MarketSeedConfig`, tính từ công thức $Q_{ref}$ trên, không hard-code 3.500 cho mọi `Country` — **Nhật Bản phải có giá trị này trước M3** (ưu tiên Cao); Mỹ/EU có thể chờ tới M6. BA cập nhật User Story liên quan tới thiết lập quán ở Nhật (và Mỹ/EU nếu có) để phản ánh $Q_{ref}$ ngay trong tutorial/onboarding số liệu mẫu, không chờ playtest mới phát hiện.

### 13.7. Chuẩn hóa chỉ số xếp hạng toàn cầu (công bằng giữa tiền mất giá khác nhau)

Hai bảng xếp hạng song song, đúng yêu cầu Brief #02 Mục 6:

1. **Bảng USD danh nghĩa:** $NetWorth_{USD,t} = NetWorth_{functional,t}/S_{functional/USD,t}$ — dùng cho "ai giàu nhất server", chấp nhận bị ảnh hưởng bởi biến động tỷ giá (đúng thực tế).
2. **Bảng chỉ số chuẩn hóa (currency-free):** xếp hạng theo $\%CM$, $ROIC$, tăng trưởng $\%$ theo **tiền tệ chức năng** — các tỷ lệ này không đổi khi quy đổi tiền tệ, nên công bằng tuyệt đối giữa người chơi ở VN (tiền mất giá ~2,5%/năm) và Nhật/Hàn.

Đề xuất thêm **chỉ số PPP-điều chỉnh** để giảm méo do mức giá khác nhau (không chỉ tỷ giá): $Score_{PPP} = NetWorth_{USD}/PPP_i$ với $PPP_i = p_{coffee,i}^{USD}/p_{coffee,VN}^{USD}$ (chỉ số "ly cà phê" kiểu Big Mac Index). Từ bảng 13.2: $PPP_{JP}=3{,}47/1{,}97=1{,}76$ — một người chơi Nhật có $NetWorth_{USD}$ gấp 1,76 lần người chơi Việt Nam **chỉ để có sức mua tương đương**, công bố cả hai số giúp người chơi hiểu khác biệt danh nghĩa và thực.

### 13.8. Xác nhận & chặn RISK-M11..M15

| Mã | Xác nhận | Cơ chế chặn cụ thể bằng công thức/ngưỡng |
| :-- | :--- | :--- |
| RISK-M11 | Xác nhận đúng, nguy cơ cao | $Position_{FX} \le 1{,}5\times$ giá trị hợp đồng thương mại thật đang mở (nhập khẩu/nợ ngoại tệ); mọi lệnh mua ngoại tệ/forward phải gắn `ImportOrder`/`ForwardContract` id — không cho mua "khống" |
| RISK-M12 | Xác nhận đúng; đã định lượng ở 13.6 ($\%Cost_{total}$ dao động 89–101% cho 4/6 nước) | Bão hòa thị trường (2.11) áp theo **từng nước riêng** ($N_{ref}$ riêng mỗi quốc gia); phí tuân thủ tăng theo mật độ người chơi ngoại quốc trong 1 thị trường (chống "farm") |
| RISK-M13 | Xác nhận đúng | Giá giao dịch nội bộ $p_{transfer}\in[0{,}85;1{,}15]\times p_{market\,observed}$ (biên độ `[GIA DINH]` ±15%); vượt biên độ > 2 kỳ liên tiếp → cờ điều tra thuế tự động, truy thu chênh lệch $\times t_{CIT}$ |
| RISK-M14 | Xác nhận đúng; đã thiết kế sẵn ở 13.1 (mọi cặp suy từ USD) | Cấm lưu tỷ giá chéo độc lập ở DB; mọi hiển thị chéo tính runtime từ 2 tỷ giá USD + spread cố định $20bp$ |
| RISK-M15 | Xác nhận đúng, nghiêm trọng nếu bỏ sót | Quy tắc làm tròn **một chiều nhất quán** (ví dụ luôn làm tròn xuống cho số tiền hệ thống trả ra, làm tròn lên cho số tiền hệ thống thu vào — "ngân hàng luôn thắng phần lẻ"); kiểm tra bất biến $\sum Money$ trước/sau quy đổi mỗi N giao dịch (test tự động theo yêu cầu Tech Lead ở 12.1) |

### 13.9. Xác nhận tác động của Brief #03 (đa ngôn ngữ)

Đã đọc Brief #03 toàn văn. **Xác nhận: không có tác động nào tới công thức, đơn vị đo, tham số hay kiến trúc dữ liệu kinh tế trong tài liệu này** — DEC-034 của Brief #03 (số liệu không dịch, chỉ định dạng theo locale) tách bạch rõ với tiền tệ chức năng ở Mục 13, đúng đúng ranh giới mà Chuyên gia Kinh tế cần giữ.

### 13.10. Yêu cầu gửi vai trò khác (bổ sung riêng cho Mục 13)

**Tech Lead:** kiểu `Money` đa tiền tệ với số thập phân riêng theo `CurrencyCode`; bảng tỷ giá deterministic lưu dạng time-series theo seed (13.1), decimal có scale cố định (không `float`); ledger lưu đủ L1/L2/L3 ngay từ M0–M1.

**Senior BA:** story + AC cho màn đổi tiền (hiển thị spread, không cho lưu tỷ giá chéo tự chọn), hợp đồng kỳ hạn (chọn kỳ hạn 30/60/90 ngày, hệ thống tính $F$ theo 13.5 tự động, không cho người chơi tự nhập $F$), và Data Dictionary bổ sung theo đúng danh sách đã nêu ở Brief #02 Mục 8 (`Currency, FxRate, FxPosition, ForwardContract, ImportOrder, CustomsDeclaration, Country, TaxRegime`).

---

## 14. TRẦN VỐN, TÍN DỤNG THỰC CHIẾN & NHỊP THỜI GIAN MỚI (Vòng 1D — tích hợp Scope Change Brief #04)

> Mục này áp dụng DEC-050..060 (`00d_brief_von_va_thoi_gian.md`). Nó **thay thế** giả định "có thể vay Bank Debt ngay ngày 0 tới 50% TI" ngụ ý ở biến $Debt$/$V$-03 (Mục 1.2/1.6) cho giai đoạn **G0**, và bổ sung công thức chính thức cho biến $CS$ (Mục 1.2) vốn trước đây chỉ là một state variable không có công thức tích lũy rõ ràng.

### 14.1. Công thức `CreditIndex` & ngưỡng mở G1

**Biến đầu vào** (đều lấy từ ledger/kế toán đã có, không cần state mới ngoài cách tính):

| Biến | Ký hiệu | Nguồn dữ liệu trong game |
| :--- | :--- | :--- |
| Tỷ lệ trả nợ NCC đúng hạn, cửa sổ trượt 6 kỳ (tháng game) gần nhất | $OTD \in [0,1]$ | Sub-ledger $AP$ theo hóa đơn (Mục 5.4) — đếm số hóa đơn trả đúng hạn / tổng số hóa đơn đến hạn trong 6 kỳ |
| Số tháng game liên tiếp $OCF>0$ | $PosStreak$ (tháng) | Báo cáo lưu chuyển tiền tệ hàng tháng — reset về 0 ngay khi có 1 tháng $OCF\le0$ |
| Tuổi doanh nghiệp | $BizAge$ (ngày game) | Ngày đăng ký giấy phép kinh doanh (tick 0 của pháp nhân) |
| Từng vỡ nợ/phá sản trong 180 ngày game gần nhất | $Default_{penalty}\in[0,1]$ | Cờ `BankruptcyEvent`/`LoanDefault` (Mục 8.3, 9.1 E-02) — 1,0 ngay sau biến cố, giảm dần tuyến tính về 0 trong 180 ngày game tiếp theo nếu không tái phạm (giai đoạn "phục hồi") |

**Công thức tổng hợp (weighted score 0–100):**

$$CreditIndex = 35\times OTD + 25\times\min\!\Big(\frac{PosStreak}{6},1\Big) + 20\times\min\!\Big(\frac{BizAge}{180},1\Big) + 20\times(1-Default_{penalty})$$

Doanh nghiệp mới (ngày 0): $OTD=0$ (chưa có hóa đơn nào), $PosStreak=0$, $BizAge=0$, $Default_{penalty}=0$ ⇒ $CreditIndex_0 = 20$ (chỉ có điểm "chưa từng vỡ nợ" — đúng tinh thần DEC-053 "không ai cho người lạ vay tiền").

**Ánh xạ sang biến $CS\in[300,850]$ đã có** (Mục 1.2, dùng ở công thức $Spread_{risk}(CS)$ Mục 11.3), để không cần thêm biến trạng thái mới:

$$CS = 300 + 5{,}5\times CreditIndex$$

($550/100=5{,}5$ — $CreditIndex=0\Rightarrow CS=300$ (sàn); $CreditIndex=100\Rightarrow CS=850$ (trần); $CreditIndex_0=20\Rightarrow CS_0=410$, thấp hơn hẳn mặc định hiển thị 650 cũ ở Mục 1.2 — mặc định 650 **bị hủy** vì nó giả định sẵn lịch sử không tồn tại ở ngày 0; dùng công thức trên để tính $CS$ động từ ngày 0.)

**Ngưỡng mở G1 (DEC-053, bắt buộc cả hai điều kiện — AND):**

$$\textbf{G1 mở khi: } CreditIndex \ge 65 \ \big(\Leftrightarrow CS\ge657\big) \quad\textbf{VÀ}\quad BizAge \ge 90\ \text{ngày game}$$

Ví dụ đạt ngưỡng: $OTD=1{,}0$ (100% đúng hạn), $PosStreak=3$ (3 tháng dòng tiền dương liên tục, khớp mốc G1 ở Brief §2.2), $BizAge=90$: $CreditIndex = 35(1) + 25(0{,}5) + 20(0{,}5) + 20(1) = 35+12{,}5+10+20 = \mathbf{77{,}5}$ — vượt ngưỡng 65, mở khóa G1 sớm hơn mốc tối thiểu 90 ngày nếu vận hành tốt từ tháng 1.

### 14.2. Hạn mức & lãi suất vay tín chấp (G1)

**Hạn mức** — tuyến tính trong dải $[65,100]$, sàn 5% ngay khi vừa mở, trần 20% vốn khởi điểm đúng theo Brief §2.2 ("≤20% vốn khởi điểm"):

$$Limit_{unsecured}(CreditIndex) = Equity_{paid,0}\times\Big(5\% + 15\%\times\frac{CreditIndex-65}{35}\Big),\quad CreditIndex\in[65,100];\ 0\text{ nếu}<65$$

Với $Equity_{paid,0}=1.000.000.000$ (trần DEC-050):

| $CreditIndex$ | Hạn mức |
| :-- | :--- |
| 65 (vừa mở) | 50.000.000 VNĐ |
| 77,5 (ví dụ 14.1) | ≈ 118.900.000 VNĐ |
| 100 | 200.000.000 VNĐ (trần tuyệt đối) |

**Lãi suất** — lãi cơ sở $k_d=1.300bp$ (Mục 1.5) $+$ risk premium giảm tuyến tính theo $CreditIndex$:

$$k_{unsecured} = k_d + (100-CreditIndex)\times20bp$$

| $CreditIndex$ | Risk premium | $k_{unsecured}$/năm |
| :-- | :--- | :--- |
| 65 (vừa mở) | 700bp | **20,0%** |
| 77,5 | 450bp | **17,5%** |
| 100 | 0bp | 13,0% (sàn lý thuyết, hiếm gặp) |

### 14.3. Hạn mức & lãi suất vay thế chấp (G2)

**Hạn mức** $= LTV\times$ Giá trị tài sản thế chấp, $LTV$ theo loại tài sản (phản ánh thanh khoản khác nhau khi phải xử lý tài sản nếu vỡ nợ):

| Loại tài sản | $LTV$ | Lý do |
| :--- | :-: | :--- |
| Bất động sản mua đứt (Brief #01 §3.1.7) | 70% | Thanh khoản tốt nhất, giá trị ổn định |
| Thiết bị/máy móc, khấu hao lũy kế $<30\%\,FA_{gross}$ | 50% | Mất giá nhanh, thị trường thứ cấp hẹp |
| Cổ phần công ty khác nắm giữ (vị thế ARC-02) | 40% | Kém thanh khoản nhất, định giá biến động theo $EV$ (Mục 6 #9) |

$$Limit_{secured} = \min\big(LTV\times CollateralValue,\ V\text{-}03\ \text{cap}\big)$$

**Lãi suất** $=k_d+$ premium cố định theo loại tài sản (luôn **thấp hơn** tín chấp cùng kỳ hạn — đối chứng số ở cuối mục):

| Loại tài sản | Premium | $k_{secured}$/năm |
| :--- | :-: | :-: |
| Bất động sản | 150bp | **14,5%** |
| Thiết bị | 250bp | **15,5%** |
| Cổ phần | 350bp | **16,5%** |

**Chứng minh số "thế chấp luôn rẻ hơn tín chấp":** một người chơi G1 điển hình (vừa đủ mở, $CreditIndex=65$) vay tín chấp chịu $k_{unsecured}=20{,}0\%$/năm (14.2); cùng người chơi đó nếu có mặt bằng mua đứt để thế chấp chỉ chịu $k_{secured}=14{,}5\%$/năm — **rẻ hơn 550bp**, dù cùng kỳ hạn, đúng chuẩn tài chính thực tế (DEC-055) và vẫn thỏa $V$-09 ($k_d>k_{dep}+400bp\Rightarrow1.300>950$, đúng cho cả hai loại vay).

### 14.4. Cash Runway & ngưỡng phá sản G0 — tính lại KHÔNG còn "vay 50%" làm phao

**Bảng cân đối Ngày 0 mới** (DEC-050/051: chỉ Bootstrap hoặc Equity Crowdfunding, tổng vốn $\le1.000.000.000$, **không Debt**):

| Khoản mục | Giá trị | Nguồn |
| :--- | :--- | :--- |
| $Equity_{paid,0}$ | 1.000.000.000 | DEC-050 (trần cứng) |
| Chi phí/tài sản bắt buộc ngày 0: $Dep_{rent}+Prepaid+FA_{gross}+Inv$ | $96tr+32tr+450tr+25tr=603.000.000$ | Mục 1.2 (giữ nguyên định mức) |
| $Cash_{avail,0}^{G0} = Equity_{paid,0} - 603tr$ | **397.000.000 VNĐ** | Tính toán |
| $Debt_0$ | **0** (khóa cứng, DEC-051) | — |
| $OD_{limit}^{G0}$ | **0** (thấu chi cũng là tín dụng ngân hàng, cần lịch sử — xem định nghĩa lại $Cash_{avail}$ dưới đây) | Hệ quả DEC-052 |

**Định nghĩa lại $Cash_{avail}$ theo giai đoạn** (thay Mục 6 #3 cũ cho G0):

$$Cash_{avail}^{G0} = Cash_{till}+Cash_{bank}\quad\text{(bỏ số hạng }OD_{limit}\text{)};\qquad Cash_{avail}^{G1+} = Cash_{till}+Cash_{bank}+OD_{limit}\ \text{(giữ nguyên Mục 6 #3)}$$

**So sánh mức độ phòng thủ Ngày 0 — khắc nghiệt hơn đáng kể, định lượng:**

| | Mô hình cũ (v0.4, có lựa chọn Bank Debt 50% TI) | Mô hình mới (v0.5, Brief #04) | Chênh lệch |
| :--- | :--- | :--- | :--- |
| Tiền mặt sẵn có Ngày 0 | 500.000.000 | 397.000.000 | −20,6% |
| Hạn mức nợ dự phòng có thể rút ngay khi khủng hoảng | lên tới 500.000.000 (Debt chưa vay hết trong trần $V$-03) | **0** | −100% |
| **Tổng thanh khoản phòng thủ Ngày 0** | **≈985.000.000** | **397.000.000** | **−59,7% (≈ −60%)** |

**Diễn giải khắc nghiệt hơn bằng kịch bản:** với đường cong $EBT$ Tháng 1–6 ở Mục 8.2 giữ nguyên hình dạng (Tháng 1: $-15$ đến $-5tr$), nếu một biến cố xấu cộng dồn xảy ra trong Tháng 2 (ví dụ "Mưa bão" −42,8% doanh thu vài ngày — Mục 2.6 — chồng với "Tăng giá NCC" kỳ vọng +11,7% $COGS$ — Mục 10.2), $EBT$ Tháng 2 có thể rơi xuống khoảng $-40tr$ đến $-60tr$ thay vì dải nền $0$ đến $+8tr$. Ở **mô hình cũ**, người chơi có thể rút ngay phần còn lại của hạn mức nợ 500tr để bù — không bao giờ chạm Cảnh báo Đỏ (Mục 8.3) trong 3 tháng đầu dù gặp cú sốc này. Ở **mô hình mới**, $Cash_{avail}^{G0}$ giảm từ 397tr xuống còn khoảng $337$–$357tr$ sau cú sốc đó — vẫn dương, nhưng nếu một cú sốc thứ hai cùng loại rơi vào Tháng 3 (tần suất kỳ vọng biến cố $\lambda_{event}=1{,}0$/tuần, Mục 10.3, nên hoàn toàn có thể xảy ra 2 lần/90 ngày), $Cash_{avail}^{G0}$ có thể chạm 0 **trước khi** $BizAge$ đạt mốc 90 ngày mở G1 (14.1) — tức Cảnh báo Đỏ (Mục 8.3) lần đầu trong lịch sử thiết kế game này **có thể kích hoạt thật trong G0**, một rủi ro gần như không tồn tại ở mô hình cũ trong cùng khung thời gian.

**Kết luận:** 3 tháng đầu (giai đoạn G0) khắc nghiệt hơn đáng kể — **giảm ~60% thanh khoản phòng thủ Ngày 0**, và **mất hoàn toàn (100%) khả năng vay cứu nguy giữa kỳ** — đúng như Brief §2.2 cảnh báo "không có phao cứu sinh vay nợ".

### 14.5. Vay ngang hàng (ARC-05, Brief #01) — lối thoát hợp lệ duy nhất ở G0

Xác nhận theo DEC-052/Brief §2.3: ngoài gọi vốn cổ phần khẩn cấp (dilutive, chậm, cần tìm được nhà đầu tư), **vay ngang hàng giữa người chơi (ARC-05)** là cơ chế vay duy nhất còn khả dụng ở G0, vì bên cho vay là người chơi khác (không phải ngân hàng NPC) và tự định giá rủi ro bằng thỏa thuận hai bên, không cần cổng $CS$ chính thức.

Mở rộng công thức $k_{d,p2p}$ đã có ở Mục 11.3 cho trường hợp bên vay **chưa có lịch sử tín dụng** ($CreditIndex$ ở G0 chỉ phản ánh "chưa từng vỡ nợ", không phản ánh được năng lực trả nợ thật — xem 14.1):

$$k_{d,p2p}^{G0} = k_{dep} + Spread_{base} + Spread_{noHistory}$$

| Trường hợp | $Spread_{noHistory}$ | $k_{d,p2p}^{G0}$/năm | Điều kiện |
| :--- | :-: | :-: | :--- |
| Không có tài sản cá nhân làm tin — thuần niềm tin/quan hệ | **800bp** | $550+300+800=\mathbf{1.650bp}=\mathbf{16{,}5\%}$ | Lãi suất là **sàn tối thiểu đề xuất**; hai bên có thể thỏa thuận cao hơn (dạy đúng cơ chế "lãi suất cho vay người lạ cao") |
| Có tài sản cá nhân (ngoài sổ sách doanh nghiệp) làm tin, định giá độc lập | **500bp** | $550+300+500=\mathbf{1.350bp}=\mathbf{13{,}5\%}$ | Yêu cầu `CollateralPersonal` ký quỹ ảo trong hợp đồng vay P2P, định giá bởi hệ thống (không tự khai) |

Cả hai mức đều thỏa $V$-09 ($k_d>k_{dep}+400bp\Rightarrow k_{dep}+400bp=950bp$, cả 1.350bp và 1.650bp đều vượt). Hợp đồng P2P ở G0 bắt buộc có điều khoản vỡ nợ công khai (đối chứng E-19, Mục 9.2) để chặn rửa tiền qua vay giả.

### 14.6. Xác nhận biên độ tỷ giá & biến cố ngẫu nhiên — không cần đổi tham số

Xác nhận theo Brief §3.3 (dòng cuối): biên độ tỷ giá $\sigma_{daily}$ (Mục 13.1) và trọng số/biên độ các nhóm biến cố ngẫu nhiên (Mục 10.1–10.2) **không cần thay đổi** theo DEC-056..060, vì toàn bộ đã được định nghĩa theo đơn vị **ngày GAME** (không phải ngày thực) ngay từ v0.2/v0.3. Việc đổi tốc độ world clock (DEC-057) chỉ là vấn đề **tốc độ thực thi tick** của Tech Lead, không chạm vào bất kỳ công thức hay tham số kinh tế nào ở tài liệu này.

### 14.7. Bảng quy đổi thời gian game ↔ thực (tham chiếu cho Tech Lead/BA)

Theo DEC-056/057: $1$ ngày game $=4$ giờ thực $=240$ phút thực; $1$ ngày thực $=6$ ngày game.

| Mốc đã dùng trong tài liệu này | Giá trị (ngày/giờ game) | Quy đổi ra thời gian thực |
| :--- | :--- | :--- |
| $DIO$ mẫu (Mục 7.3) | 5 ngày game | 20 giờ thực |
| $DSO_{app}$ mặc định (Mục 1.5) | 12 ngày game | 48 giờ thực = 2,0 ngày thực |
| $DPO$ mặc định (Mục 1.5) | 14 ngày game | 56 giờ thực ≈ 2,33 ngày thực |
| $DPO$ mẫu trước biến cố (Mục 7.3) | 20 ngày game | 80 giờ thực ≈ 3,33 ngày thực |
| Kỳ hạn forward 30/60/90 ngày (Mục 13.8) | 30 / 60 / 90 ngày game | 5 / 10 / 15 ngày thực |
| Ân hạn vay nóng 7 ngày (`[GOC]` PHẦN 4.4.1) | 7 ngày game | 28 giờ thực ≈ 1,17 ngày thực |
| Mốc mở G1 $BizAge\ge90$ (14.1/DEC-053) | 90 ngày game | **15 ngày thực liên tục** |
| 1 tháng game (Mục 1.1) | 30 ngày game | 5 ngày thực |
| 6 tháng game — season sinh tồn (DEC-059) | 180 ngày game | 30 ngày thực |
| 1 năm game (DEC-060) | 360 ngày game | 60 ngày thực |

> **Cảnh báo UI (đã nêu ở Brief §3.3):** kỳ hạn tưởng "dài" theo ngày game (ví dụ hợp đồng vay 90 ngày) chỉ là **15 ngày thực** — cần nhắc hạn rõ ràng trên UI để người chơi không bị bất ngờ vì hợp đồng "đến hạn rất nhanh ngoài đời" dù trong game vẫn còn 3 tháng.

---

## 15. NEO VÀO ĐỊA LÝ THẬT (Vòng 1E — tích hợp Scope Change Brief #05)

> **Bối cảnh:** Brief #05 huỷ mô hình "khu phố hư cấu" (CBD/University Hub/Suburban/Industrial) làm đơn vị không gian duy nhất (DEC-061) và đổi ưu tiên quốc gia MVP sang **Việt Nam + Trung Quốc** (DEC-062, thay DEC-024). Mục này thiết kế thực thể `Region` 3 tầng thay cho `Country` đơn tầng (Brief #02 Mục 5 / Mục 13 ở trên), viết lại bảng tham số theo **địa phương thật**, và gắn 4 nhãn khu kinh tế gốc làm tỷ trọng của quận/huyện thật. Toàn bộ số liệu nguồn từ Brief #05 Mục 3 — **chưa được GSO/NBS xác minh chính thức ở Vòng 1E**, xem cảnh báo độ tin cậy ở 15.7.

### 15.1. Ký hiệu nguồn dùng riêng cho Mục 15

| Nhãn | Ý nghĩa |
| :--- | :--- |
| `[CHINH THUC]` | Có số liệu trực tiếp trong Brief #05 Mục 3, gắn nguồn GSO/NBS hoặc khảo sát đã nêu tên, độ tin cậy Brief đánh giá Trung bình hoặc cao hơn |
| `[THAM KHAO]` | Brief #05 đã đưa số nhưng tự đánh giá độ tin cậy Thấp/Trung bình-thấp, hoặc từ nguồn thứ cấp/blog thương mại — dùng tạm cho MVP, **bắt buộc xác minh lại bằng GSO (nso.gov.vn)/NBS (stats.gov.cn) trước khi khóa cân bằng chính thức** theo Brief #05 Mục 6 #4 |
| `[GIA DINH CUA TOI]` | Brief #05 không có số (ghi "chưa xác định" hoặc chỉ có ở cấp vùng khác) — tôi (Chuyên gia Kinh tế) tự suy luận có giải trình cách suy luận ngay bên dưới số liệu |

### 15.2. Thực thể `Region` 3 tầng (thay cho `Country` đơn tầng, Brief #02 Mục 5)

Thay thế hoàn toàn khái niệm `Country` làm node không gian/kinh tế duy nhất. `Region` là cây 3 tầng, mỗi tầng kế thừa field chung và override field cụ thể của tầng mình (tầng dưới override tầng trên nếu có số liệu riêng; nếu không, dùng giá trị tầng trên làm fallback).

| Tầng | Ví dụ | Thuộc tính bắt buộc |
| :--- | :--- | :--- |
| **Tầng 1 — Quốc gia** (`RegionTier=Country`) | Việt Nam, Trung Quốc | `code` (ISO-2: VN/CN); `nameReal`; `currencyCode` (VND/CNY, liên kết Mục 13); `taxRegime` (liên kết `t_{VAT}`, $t_{CIT}$ Mục 1.5); nguồn số liệu quốc gia (GSO/NBS) + `confidenceLevel` |
| **Tầng 2 — Tỉnh/Thành** (`RegionTier=Province`) | TP. Hồ Chí Minh, Hà Nội, Bắc Kinh (municipality = tương đương tầng này) | `code`; `nameReal`; `parentCountryCode`; `population` (dân số, có `asOfYear` + `boundaryVersion` = trước/sau sáp nhập 2025 cho VN); `populationDensity` (người/km²); `costOfLivingIndex` (so với neo = 100 tại 1 thành phố tham chiếu); `gdpPerCapitaOrIncomePerCapita`; `adminStatus` (tỉnh thường / thành phố trực thuộc trung ương-municipality, theo Brief #05 Mục 3.2); `source` + `confidenceLevel` riêng cho mỗi field con (không gộp 1 mức cho cả node — Brief #05 cho thấy cùng 1 tỉnh có field tin cậy khác nhau) |

> **Xác nhận v0.7 (DEC-066):** `boundaryVersion = "sau sáp nhập 2025"` cho Việt Nam nay là **quyết định cuối cùng** của chủ dự án, không còn "tạm" — không chờ xác nhận thêm, áp dụng ngay cho mọi field dân số/mật độ TP.HCM và Hà Nội ở 15.4.1–15.4.2.
| **Tầng 3 — Quận/Huyện** (`RegionTier=District`) | Quận 1, Thủ Đức, Bình Tân (TP.HCM); Hoàn Kiếm, Cầu Giấy (Hà Nội); Triều Dương/Chaoyang, Hải Điến/Haidian (Bắc Kinh) | `code`; `nameReal` (tên hiển thị trên bản đồ khảo sát thực địa — DEC-065); `parentProvinceCode`; `populationDensity` (riêng quận, dùng trực tiếp cho tham số $P$ Mục 2.2 nếu game mô phỏng ở cấp quận); `rentPerM2` (giá thuê F&B/m², override $r_{m2}$ Mục 1.5 theo quận); `economicZoneWeights` = {CBD, University, Residential, Industrial} tổng = 100% (xem 15.4); `walkRadiusPopulationBasis` (cơ sở ước tính $P$ trong bán kính 800m cho gameplay); `source` + `confidenceLevel` |

**Quan hệ với kiến trúc đa tiền tệ (Mục 13):** `Region` Tầng 1 **thay thế**, không trùng lặp, field `currencyCode`/`taxRegime` mà Brief #02 từng gắn trực tiếp vào `Country`; `FxRate`, `ForwardContract` (Mục 13.10) tiếp tục tham chiếu `currencyCode` của Tầng 1, không đổi. Tech Lead: `Country` (Data Dictionary cũ, Mục 13.10) nên đổi thành alias/view của `Region WHERE tier=Country` để không phải sửa lại toàn bộ Mục 13 và Mục 11.3 cùng lúc (giữ nguyên code hiện có theo yêu cầu "không viết lại nội dung cũ").

### 15.3. Lý do chọn Bắc Kinh làm thành phố Trung Quốc Must-have (M3)

Brief #05 Mục 5 đề xuất "Bắc Kinh HOẶC Thượng Hải", cả hai đều `confidenceLevel = Trung bình`. Tôi chọn **Bắc Kinh** vì:

1. Bắc Kinh là **điểm neo so sánh** mà Brief #05 Mục 3.2 dùng để đánh giá tương đối các địa phương khác (Trùng Khánh so với Bắc Kinh ~1.180/1.740; Côn Minh thấp hơn Bắc Kinh ~45%) — chọn Bắc Kinh làm Must-have giúp các địa phương Should/Won't mở sau (Mục 15.6) có ngay một mốc neo đã tồn tại trong dữ liệu, giảm công nghiên cứu lại.
2. Bắc Kinh có **dải giá thuê 1PN cụ thể** (6.000–15.000+ CNY/tháng) trong Brief #05 — đủ để suy luận có cơ sở ra giá thuê F&B/m² (15.5); Thượng Hải chỉ có chỉ số sinh hoạt tổng hợp (39,1) không có dải giá cụ thể tương đương, nên Bắc Kinh tốn ít `[GIA DINH CUA TOI]` hơn khi suy ra tham số gameplay.
3. Cả hai đều chưa có lương 2024 đầy đủ, nhưng Bắc Kinh có **GDP đầu người 2024** (~31.723 USD) công bố cùng kỳ, cho một cặp số liệu (GDP đầu người 2024 + lương 2023) nhất quán hơn để suy luận mức sống hiện tại, so với Thượng Hải chỉ có thu nhập khả dụng 2024 nhưng lương 2023 — tính nhất quán theo năm tương đương, không có lợi thế rõ rệt nào của Thượng Hải để đảo quyết định này.

Thượng Hải giữ vị trí Should (M4-M5 hoặc cùng đợt mở rộng CN tiếp theo) — không loại khỏi roadmap, chỉ không là lựa chọn Must đầu tiên.

### 15.4. Bảng tham số theo địa phương thật — 3 địa phương Must-have

> Toàn bộ số liệu rupee/tiền tệ giữ nguyên đơn vị gốc trong Brief #05 (VNĐ cho VN, CNY cho Bắc Kinh), quy đổi sang đơn vị chuẩn `int64` của Mục 1.1 khi Tech Lead implement, dùng $USD/CNY$ ở Mục 13.1 nếu cần hiển thị chuẩn hóa.

#### 15.4.1. TP. Hồ Chí Minh (`Region` Tầng 2, VN)

| Tham số | Giá trị | Nhãn | Cách suy luận (nếu `[GIA DINH CUA TOI]`) |
| :--- | :--- | :--- | :--- |
| Dân số | ~9 triệu (nội thành cũ, trước sáp nhập) / ~14 triệu (sau sáp nhập Bình Dương + Bà Rịa-Vũng Tàu) | `[THAM KHAO]` | Brief #05 3.1, độ tin cậy "Trung bình — số liệu sáp nhập 2025 chưa kiểm chứng chéo" |
| Mật độ dân số (toàn địa bàn, trước sáp nhập) | ~4.292 người/km² (2019) | `[THAM KHAO]` | Brief #05 3.1, số liệu cũ (2019), chưa cập nhật sau sáp nhập |
| Giá thuê 1PN trung tâm (tham chiếu mức sống, không phải giá F&B) | ~15,9 triệu₫/tháng | `[THAM KHAO]` | Brief #05 3.1 |
| **Giá thuê mặt bằng F&B/m²/tháng** ($r_{m2}$, Quận 1/CBD) | **900.000₫/m²/tháng** | `[GIA DINH CUA TOI]` | Brief #05 không cho số F&B trực tiếp. Suy luận: giá thuê căn hộ 1PN trung tâm ~15,9tr₫ cho ~35-45m² ⇒ ~380.000₫/m² dân cư; mặt bằng kinh doanh mặt tiền ở CBD thường gấp 2-2,5× giá thuê dân cư cùng khu vực (quan sát thị trường F&B VN phổ biến) ⇒ lấy hệ số 2,3× ⇒ ~880.000₫/m², làm tròn 900.000₫/m². **Cao hơn mặc định dùng chung $r_{m2}=530.000₫$ (Mục 1.5, gắn nhãn "khu ĐH") ~70%** — hợp lý vì Quận 1 đắt hơn khu đại học điển hình |
| **Giá thuê mặt bằng F&B/m²/tháng** ($r_{m2}$, Thủ Đức/Đại học) | **480.000₫/m²/tháng** | `[GIA DINH CUA TOI]` | Suy luận tương tự, lấy hệ số 1,6× giá thuê dân cư khu vực ngoài trung tâm (giả định thấp hơn CBD ~45%, theo tỷ lệ phổ biến trung tâm/ven đô ở các đô thị VN) — gần với mặc định chung 530.000₫ (Mục 1.5), xác nhận mặc định cũ phù hợp nhất cho khu Đại học hơn là CBD |
| Lương lao động phổ thông (PT, part-time) | 25.000–30.000₫/giờ | `[GIA DINH CUA TOI]` | Brief #05 không cho số riêng TP.HCM; lấy ngay dải mặc định $w_{PT}$ Mục 1.5 (30.000₫/giờ `[TK]` cũ) làm trần, đặt sàn 25.000₫ theo quan sát thị trường lao động phổ thông F&B khu vực ngoài trung tâm thấp hơn mặc định ~15-20% |
| Lương lao động có kỹ năng (barista/quản lý ca, FT) | 9–11 triệu₫/tháng | `[GIA DINH CUA TOI]` | Nội suy từ $w_{FT}$ mặc định Mục 1.5 (8,5tr₫) nâng lên ~10-15% vì TP.HCM đắt đỏ nhất phía Nam theo Brief #05 3.1 |
| Giá bán đồ uống phổ biến (ly cà phê/trà) | 35.000–45.000₫ | `[GIA DINH CUA TOI]` | Brief #05 không cho giá đồ uống; dùng $\bar p=36.000₫$ mặc định Mục 1.3 làm sàn (đã hiệu chỉnh theo kịch bản gốc), nâng trần +25% phản ánh "đắt đỏ nhất phía Nam" (Brief #05 3.1) |
| Mật độ dân cư quận trung tâm giả định cho gameplay ($P$, bán kính 800m, Quận 1) | 22.000 người | `[GIA DINH CUA TOI]` | Suy từ mật độ 4.292 người/km² (Brief #05, số toàn địa bàn cũ) × diện tích vòng bán kính 800m (~2,01 km²) ⇒ ~8.600 người dân cư thường trú; **cộng thêm** dân số "ban ngày" (văn phòng/khách vãng lai CBD, không thường trú) ước gấp ~2,5× dân cư thường trú ở khu CBD lõi theo đặc điểm đô thị nén — ra ~22.000 người. Đây là số **rủi ro cao nhất** của toàn Mục 15 (xem 15.7) |

#### 15.4.2. Hà Nội (`Region` Tầng 2, VN)

| Tham số | Giá trị | Nhãn | Cách suy luận (nếu `[GIA DINH CUA TOI]`) |
| :--- | :--- | :--- | :--- |
| Dân số (sau sáp nhập) | ~8,8 triệu | `[THAM KHAO]` | Brief #05 3.1, độ tin cậy "Trung bình-Cao" |
| Mật độ dân số (2019, trước sáp nhập) | ~2.398 người/km² | `[THAM KHAO]` | Brief #05 3.1 |
| Lương kỹ năng trung bình | ~9,8 triệu₫/tháng | `[CHINH THUC]` | Brief #05 3.1, nguồn Talentnet 2025 (khảo sát lương chuyên nghiệp, có tên tổ chức khảo sát cụ thể — đủ cụ thể để coi là chính thức cho MVP, cao hơn độ tin cậy "Trung bình" chung của dòng Hà Nội) |
| Giá thuê 1PN trung tâm | ~14 triệu₫/tháng | `[THAM KHAO]` | Brief #05 3.1 |
| Chi phí sinh hoạt so với TP.HCM | Cao hơn TP.HCM ~3% (khảo sát 2025) | `[THAM KHAO]` | Brief #05 3.1 |
| **Giá thuê mặt bằng F&B/m²/tháng** ($r_{m2}$, Hoàn Kiếm/CBD) | **4.370.000₫/m²/tháng** (v0.7, thay 930.000₫) | `[CHINH THUC]` | **Sửa ở v0.7**: dùng trực tiếp số liệu CBRE Việt Nam Q3/2025 — giá chào thuê trung bình tầng trệt/tầng 1 khu vực trung tâm Hà Nội = 172,2 USD/m²/tháng, quy đổi theo tỷ giá 25.400₫/USD (Brief #02) ⇒ 4.373.880₫, làm tròn 4.370.000₫. Số cũ (930.000₫) suy luận cộng dồn 2 tầng từ TP.HCM nên sai lệch ~4,7× so với số liệu CBRE thật (xem Changelog C-31, 15.7) |
| **Giá thuê mặt bằng F&B/m²/tháng** ($r_{m2}$, Cầu Giấy/Đại học) | **967.000₫/m²/tháng** (v0.7, thay 500.000₫) | `[CHINH THUC]` | **Sửa ở v0.7**: dùng trực tiếp số liệu CBRE Q3/2025 cho khu vực ngoài trung tâm = 38,1 USD/m²/tháng × 25.400₫/USD ⇒ 967.740₫, làm tròn 967.000₫ — thay cho chuỗi suy luận tỷ lệ cũ (480.000₫ × 1,03) nay không còn cần vì đã có số liệu CBRE trực tiếp cho khu ngoài trung tâm |
| Lương lao động phổ thông (PT) | 25.000–30.000₫/giờ | `[GIA DINH CUA TOI]` | Giữ cùng dải với TP.HCM — Brief #05 không đưa số PT riêng cho cả 2 thành phố, chênh lệch 3% chi phí sinh hoạt không đủ lớn để tách dải riêng ở mức làm tròn hiện tại |
| Lương lao động có kỹ năng (FT, barista/quản lý ca) | 9,5–11,5 triệu₫/tháng | `[GIA DINH CUA TOI]` | Suy từ lương kỹ năng trung bình Hà Nội ~9,8tr₫/tháng `[CHINH THUC]` (đây là lương "chuyên nghiệp" nói chung, không riêng F&B) chiết khấu nhẹ ~0-5% cho vị trí vận hành cửa hàng (thường thấp hơn mặt bằng lương văn phòng/kỹ thuật mà khảo sát Talentnet đo) |
| Giá bán đồ uống phổ biến | 36.000–47.000₫ | `[GIA DINH CUA TOI]` | $\bar p$ mặc định 36.000₫ làm sàn, trần +30% phản ánh Hà Nội là "địa phương đắt đỏ nhất cả nước" theo Brief #05 3.1 |
| Mật độ dân cư quận trung tâm giả định cho gameplay ($P$, bán kính 800m, Hoàn Kiếm) | **64.000 người** (v0.7, thay 19.000) | `[THAM KHAO]` | **Sửa ở v0.7**: số cũ (19.000) dùng mật độ **toàn Hà Nội** 2.398 người/km² (trung bình thành phố, pha loãng bởi ngoại thành) làm gốc — sai căn bản vì Hoàn Kiếm là 1 quận nhỏ-nén (diện tích chỉ 5,29 km²), không đại diện bởi mật độ thành phố. Thay bằng mật độ **thật của quận Hoàn Kiếm** 29.500–35.000 người/km² (điểm giữa 32.000; nguồn 2018: 155.900 người/5,29 km² ≈ 29.500; 1 nguồn khác chưa rõ năm cho ≈39.800; loại bỏ số 51.000/km² vì nghi là số cấp phường, diện tích 1,93 km² quá nhỏ cho cả quận) × bán kính 2,01 km² ⇒ ~64.300 người, làm tròn 64.000. **Không áp thêm hệ số dân số ban ngày** như công thức TP.HCM/cũ, vì mật độ quận thật ở đây đã là số đo trực tiếp cho một khu vực nhỏ-nén trùng gần hết diện tích quận (bán kính 800m ≈ 38% diện tích Hoàn Kiếm), không cần suy luận thêm 1 tầng nữa. Dải nhạy: 59.000–70.000 người tùy chọn điểm giữa 29.500–35.000. Tăng mạnh (+237%) so với số cũ là hệ quả trực tiếp của việc sửa lỗi gốc (mật độ thành phố → mật độ quận), xem Changelog C-30 và rủi ro mới ở 15.7 |

#### 15.4.3. Bắc Kinh (`Region` Tầng 2, CN)

| Tham số | Giá trị | Nhãn | Cách suy luận (nếu `[GIA DINH CUA TOI]`) |
| :--- | :--- | :--- | :--- |
| GDP đầu người | ~31.723 USD (2024) | `[THAM KHAO]` | Brief #05 3.2, độ tin cậy "Trung bình" |
| Lương trung bình | ~15.701 CNY/tháng (2023) | `[THAM KHAO]` | Brief #05 3.2, số liệu 2023 ("2024 chưa công bố đầy đủ") |
| Giá thuê 1PN trung tâm | 6.000–15.000+ CNY/tháng | `[THAM KHAO]` | Brief #05 3.2 |
| So sánh chi phí sinh hoạt | Đắt nhất cả nước cùng Thượng Hải | `[THAM KHAO]` | Brief #05 3.2 |
| **Giá thuê mặt bằng F&B/m²/tháng** ($r_{m2}$, Triều Dương/Chaoyang-CBD) | **600 CNY/m²/tháng** | `[GIA DINH CUA TOI]` | Lấy điểm giữa-trên dải thuê 1PN 6.000-15.000 CNY (≈10.500 CNY) cho một căn ~45m² ⇒ ~230 CNY/m² dân cư CBD; áp hệ số 2,6× cho mặt bằng kinh doanh mặt tiền CBD (hệ số tương tự TP.HCM, các siêu đô thị châu Á có tỷ lệ thuê TM/thuê nhà tương đồng) ⇒ ~600 CNY/m² |
| **Giá thuê mặt bằng F&B/m²/tháng** ($r_{m2}$, Hải Điến/Haidian-Đại học) | **260 CNY/m²/tháng** | `[GIA DINH CUA TOI]` | Lấy điểm dưới dải thuê 1PN (≈6.000 CNY cho ~45m² ⇒ ~133 CNY/m² dân cư khu ngoài CBD, nhiều đại học); hệ số 2,0× cho mặt bằng kinh doanh (thấp hơn CBD vì khu đại học ít cạnh tranh mặt tiền thương mại hơn) ⇒ ~260 CNY/m² |
| Lương lao động phổ thông (PT, part-time) | 25–30 CNY/giờ | `[GIA DINH CUA TOI]` | Brief #05 không có số PT riêng; suy từ lương trung bình 15.701 CNY/tháng ÷ ~22 ngày ÷ 8 giờ ≈ 89 CNY/giờ cho lao động "trung bình" (bao gồm kỹ năng cao) toàn thành phố, chiết khấu mạnh (~65-70%) cho lao động phổ thông F&B part-time — tỷ lệ chiết khấu dựa trên chênh lệch lao động phổ thông/lương bình quân toàn ngành quan sát phổ biến ở các đô thị lớn |
| Lương lao động có kỹ năng (FT, barista/quản lý ca) | 7.000–9.000 CNY/tháng | `[GIA DINH CUA TOI]` | Chiết khấu ~45-55% so với lương trung bình toàn thành phố 15.701 CNY (lương đó phản ánh nhiều ngành có kỹ năng cao hơn F&B vận hành, như tài chính/CNTT kéo trung bình lên) |
| Giá bán đồ uống phổ biến (ly trà/cà phê) | 22–30 CNY | `[GIA DINH CUA TOI]` | Không có số Brief; dùng mặc định cũ "Trung Quốc" ở Mục 13.2 ($25 CNY/ly, `[GOC]`/giữ nguyên Brief #02) làm điểm giữa, nới dải ±15% cho Bắc Kinh là thành phố đắt nhất (thay vì mức trung bình cả nước) |
| Mật độ dân cư quận trung tâm giả định cho gameplay ($P$, bán kính 800m, Chaoyang CBD) | **37.000 người** (v0.7, thay 24.000) | `[CHINH THUC]` | **Sửa ở v0.7**: số cũ (24.000) không có số liệu thật, chỉ giả định "tương đương TP.HCM". Thay bằng nguồn chính thức english.beijing.gov.cn: quận **Chaoyang/Triều Dương** (CBD tài chính thật của Bắc Kinh hiện nay) — diện tích 470,8 km², dân số thường trú cuối 2024 là 3.439.000 người ⇒ mật độ ≈ 7.300 người/km² (toàn quận, bị pha loãng vì Chaoyang có diện tích lớn gồm cả vùng ngoại vi, không chỉ lõi CBD) × bán kính 2,01 km² ⇒ ~14.670 người thường trú; áp hệ số tập trung lõi CBD tài chính 2,5× (cùng mức TP.HCM Quận 1, vì Chaoyang CBD lõi là khu văn phòng/tháp tài chính mật độ rất cao hơn hẳn mức trung bình toàn quận) ⇒ ~36.700, làm tròn 37.000. Đã xem xét quận Dongcheng/Đông Thành (phố cổ, 41,84 km², 701.000 người ⇒ ~16.750 người/km², mật độ cao hơn) nhưng **không chọn** vì Đông Thành là khu phố cổ hành chính, không phải CBD tài chính thật — xem lý do chọn Chaoyang ở 15.3. Tăng +54% so với số cũ, xem Changelog C-29 |

### 15.5. Gắn 4 nhãn khu kinh tế làm tỷ trọng quận/huyện thật (DEC-061)

4 nhãn CBD / Đại học / Dân cư / Công nghiệp từ kịch bản gốc **không còn là 4 khu vực riêng biệt**, mà là tỷ trọng (%) gắn lên từng quận/huyện thật, tổng = 100% mỗi quận. Ví dụ minh họa — TP. Hồ Chí Minh:

| Quận/khu vực thật | CBD | Đại học | Dân cư | Công nghiệp | Diễn giải |
| :--- | :-: | :-: | :-: | :-: | :--- |
| Quận 1 (trung tâm) | 80% | 5% | 15% | 0% | Trung tâm hành chính-tài chính-thương mại; ít đại học lớn, dân cư là hộ kinh doanh/condo lõi đô thị |
| Thủ Đức (TP. Thủ Đức cũ) | 10% | 55% | 30% | 5% | Khu Đại học Quốc gia TP.HCM + nhiều trường (Bách Khoa, Sư phạm Kỹ thuật, UIT...), xen lẫn dân cư mới phát triển quanh các trường |
| Bình Tân | 5% | 5% | 45% | 45% | Khu dân cư lao động đông đúc + nhiều khu công nghiệp/cụm sản xuất (giáp Khu công nghiệp Tân Tạo, Vĩnh Lộc) |

> Tất cả % trên là `[GIA DINH CUA TOI]` — Brief #05 không cho tỷ trọng kinh tế theo quận, chỉ xác nhận cấu trúc địa lý thật tồn tại (đại học, công nghiệp, CBD ở các khu nêu trên là có thật ngoài đời, nhưng tỷ trọng % là suy luận định tính của tôi dựa trên đặc điểm đô thị phổ biến được biết đến của 3 khu vực này, **không phải khảo sát số**). Game dùng các % này để trộn hành vi khách hàng (Mục 2.8 phân khúc) theo đúng tỷ trọng mỗi quận khi người chơi chọn địa điểm mở quán — ví dụ mở ở Thủ Đức thì áp 55% trọng số hành vi "sinh viên" (Mục 2.8) lên công thức nhu cầu, không áp y nguyên bộ hệ số "Khu Phố Đại Học" 100% như Mục 2.1-2.10 làm hiện tại.

### 15.6. Framework thêm 1 địa phương mới (cho BA/vận hành viên, không cần Chuyên gia Kinh tế làm lại từ đầu)

Áp dụng cho 14 địa phương còn lại trong danh sách đích (Brief #05 Mục 1): Đà Nẵng, Hải Phòng, Quảng Ninh, Nha Trang, Hưng Yên, Cần Thơ, Vũng Tàu, Đồng Nai, Bắc Ninh (VN); Thượng Hải, Trùng Khánh, Chiết Giang, Quảng Đông, Vân Nam (CN).

1. **Tạo node `Region` Tầng 2** mới: điền `code`, `nameReal`, `parentCountryCode`, `boundaryVersion` (chốt trước/sau sáp nhập 2025 nếu là VN — theo quyết định đã chốt ở Brief #05 Mục 6 #1, không tự quyết lại).
2. **Thu thập 4 số lõi bắt buộc** cho Tầng 2, đánh dấu nhãn theo 15.1 ngay khi nhập: dân số, mật độ dân số, 1 chỉ số chi phí sinh hoạt (thuê nhà hoặc chỉ số so sánh), GDP/thu nhập đầu người hoặc lương trung bình. Nếu tỉnh (không phải thành phố trực thuộc trung ương/municipality), **chọn 1 thành phố đại diện cụ thể trong tỉnh** trước khi đi tiếp (ví dụ Chiết Giang → Hàng Châu) — đây là quyết định chủ dự án/Chuyên gia Kinh tế theo Brief #05 Mục 6 #2, ghi rõ lý do chọn thành phố đó.

> **Xác nhận v0.7 — 3 thành phố đại diện tỉnh đã chốt** (quyết định chủ dự án/điều phối viên, ghi nhận để BA dùng ngay khi mở các tỉnh này): **Chiết Giang → Hàng Châu**; **Quảng Đông → Thâm Quyến** (chọn vì GDP đầu người ~195.200 CNY/2023 cao hơn Quảng Châu — một trong cao nhất Trung Quốc, đúng nghĩa "thành phố phát triển nhất" theo yêu cầu chủ dự án, dù Quảng Châu là thủ phủ hành chính của tỉnh); **Vân Nam → Côn Minh** (không có đối thủ cạnh tranh trong tỉnh).
3. **Suy ra $r_{m2}$ CBD và $r_{m2}$ Đại học** bằng công thức tỷ lệ đã dùng ở 15.4: lấy giá thuê nhà/chỉ số sinh hoạt địa phương mới, so sánh tỷ lệ % với 1 trong 3 địa phương Must-have đã có (ví dụ: "địa phương X đắt bằng ~70% Hà Nội" ⇒ nhân $r_{m2}$ CBD Hà Nội với 0,70). **Không bịa số tuyệt đối mới** — luôn neo tỷ lệ vào 1 địa phương đã hiệu chỉnh, để sai số có giới hạn và có thể truy vết.
4. **Suy ra lương PT/FT và giá bán đồ uống** bằng cùng phương pháp tỷ lệ ở bước 3, neo vào địa phương Must-have gần nhất về đặc điểm kinh tế (du lịch neo vào Nha Trang/Đà Nẵng nếu đã có; công nghiệp neo vào Bắc Ninh/Đồng Nai nếu đã có; nếu chưa có địa phương cùng loại, neo vào TP.HCM/Hà Nội/Bắc Kinh và ghi rõ đây là lựa chọn tạm).
5. **Chọn tối thiểu 3 quận/khu vực thật** đại diện cho địa phương mới, gán tỷ trọng 4 nhãn kinh tế (CBD/Đại học/Dân cư/Công nghiệp) theo đặc điểm đô thị được biết đến công khai (không cần khảo sát số liệu riêng) — theo đúng mẫu ở 15.5. Tổng mỗi quận vẫn phải = 100%.
6. **Ước tính mật độ dân cư quận trung tâm cho gameplay** ($P$, bán kính 800m) bằng công thức ở 15.4 (mật độ toàn địa bàn × diện tích vòng 800m × hệ số dân số ban ngày 1,5-2,5× tùy quy mô đô thị — đô thị nhỏ hơn dùng hệ số thấp hơn trong dải, đô thị du lịch/hành chính lớn dùng hệ số cao hơn).
7. **Gắn nhãn độ tin cậy tổng hợp cho cả `Region`** (không chỉ từng field) = mức thấp nhất trong các field con đã nhập, để BA/chủ dự án biết ngay toàn bộ địa phương này cần xác minh ở mức nào trước khi đưa vào M-nào của roadmap — không cần hỏi lại Chuyên gia Kinh tế mỗi lần muốn biết "địa phương này tin cậy tới đâu".

### 15.7. Ghi chú rủi ro — số liệu cần xác minh ưu tiên trước khi ship

Theo Mục 2.2, $T_{day}=P\times\rho$ — **TAM/nhu cầu tỷ lệ thuận tuyến tính với $P$ (mật độ dân cư giả định)**. Mọi sai số ở các số `[GIA DINH CUA TOI]` về mật độ dân cư sẽ truyền thẳng, cùng tỷ lệ %, vào TAM và doanh thu baseline toàn bộ địa phương đó — đây là nhóm rủi ro cao nhất trong Mục 15.

> **Cập nhật v0.7:** 3 số rủi ro cao nhất ở bảng dưới (trước đây 24.000 / 19.000 / 930.000₫) đã được thay bằng dữ liệu nguồn thật (official Bắc Kinh / GSO-liên quan Hoàn Kiếm / CBRE) — xem Changelog C-29, C-30, C-31. Bảng dưới giữ nguyên để lưu vết lịch sử rủi ro đã xử lý, cập nhật trạng thái ở cột cuối.

| # | Số liệu rủi ro | Vì sao rủi ro nhất (trước v0.7) | Trạng thái sau v0.7 |
| :-- | :--- | :--- | :--- |
| 1 | Mật độ dân cư quận trung tâm Bắc Kinh (24.000 người, $P$) | **Không có bất kỳ số liệu mật độ nào của Bắc Kinh trong Brief #05** để neo vào — hoàn toàn suy luận từ so sánh "tương đương TP.HCM" giữa 2 siêu đô thị khác quốc gia, khác dữ liệu gốc. | **Đã xử lý** — thay bằng 37.000 người, gốc mật độ thật quận Chaoyang (english.beijing.gov.cn, cuối 2024), nhãn nâng từ `[GIA DINH CUA TOI]` lên `[CHINH THUC]` cho phần mật độ gốc (hệ số nhân 2,5× vẫn là `[GIA DINH CUA TOI]`, rủi ro còn lại ở hệ số này, mức **Trung bình**) |
| 2 | Mật độ dân cư quận trung tâm Hà Nội (19.000 người, $P$) | Chuỗi suy luận 2 bước dùng sai mật độ **toàn thành phố** (2.398/km², pha loãng bởi ngoại thành) làm gốc cho 1 quận nhỏ-nén, cộng thêm hệ số du lịch/vãng lai tự đặt — nhiều điểm giả định chồng lên nhau hơn cả TP.HCM | **Đã xử lý phần lớn** — thay bằng mật độ thật quận Hoàn Kiếm (29.500-35.000 người/km², nhãn `[THAM KHAO]` vì 2 nguồn chưa đồng nhất năm/phương pháp) ⇒ P=64.000. Rủi ro còn lại ở mức **Trung bình**: cần xác nhận GSO chính thức cho đúng 1 trong 2 mốc (29.500 hay 39.800) trước khi khóa cân bằng M0-M2 |
| 3 | Giá thuê mặt bằng F&B Hà Nội (930.000₫/m² CBD) | Suy luận **cộng dồn 2 tầng**: dựa trên số đã suy luận của TP.HCM (vốn đã là `[GIA DINH CUA TOI]`) rồi nhân thêm hệ số "+3%" lấy từ 1 khảo sát `[THAM KHAO]` khác — sai số của bước 1 nhân thêm sai số của bước 2, rủi ro kép. Số cũ thấp hơn thực tế ~4,7× | **Đã xử lý** — thay bằng 4.370.000₫/m² (CBD) và 967.000₫/m² (ngoài trung tâm), nguồn CBRE Q3/2025 trực tiếp, không qua chuỗi suy luận TP.HCM nữa; nhãn nâng lên `[CHINH THUC]`. Rủi ro còn lại: tỷ giá 25.400₫/USD dùng để quy đổi là tỷ giá tham khảo Brief #02, không phải tỷ giá CBRE công bố trực tiếp bằng VNĐ — mức **Thấp** |

> **Khuyến nghị cho BA/chủ dự án (cập nhật v0.7):** 3 số rủi ro cao nhất đã được thay bằng nguồn thật, có thể dùng làm cơ sở hiệu chỉnh số cân bằng chính thức M0-M3, nhưng **vẫn nên đối chiếu 1 lần nữa khi khóa chính thức**: (a) chọn dứt điểm 1 mốc mật độ Hoàn Kiếm (29.500 vs 39.800 người/km²) qua GSO trực tiếp nếu có thể; (b) kiểm tra lại BEP/P&L mẫu ở Mục 6/7 — **không bị ảnh hưởng bởi thay đổi này**, vì các con số BEP/P&L mẫu hiện có trong Mục 6-7 dùng bộ số của kịch bản gốc (kich_ban_game.md), không tham chiếu $r_{m2}$ Hà Nội 930.000₫ cũ; ảnh hưởng của việc sửa giá thuê Hà Nội chỉ khoanh trong Mục 15 (TAM/chi phí theo `Region` Hà Nội), chưa có P&L mẫu riêng cho Hà Nội để phải tính lại. Các số `[GIA DINH CUA TOI]` còn lại trong 15.4 (lương, giá đồ uống) rủi ro thấp hơn vì đã neo vào dải mặc định sẵn có (Mục 1.3/1.5), chỉ bị nới/co dải theo tỷ lệ.

---

## 16. ĐA MÔ HÌNH KINH DOANH (Vòng 1F — tích hợp Scope Change Brief #06)

> **Bối cảnh:** Brief #06 tổng quát hóa toàn bộ lõi mô phỏng từ "game quán cà phê" thành "nền tảng mô phỏng khởi nghiệp đa ngành" (DEC-070..075). 5 `BusinessModel` đích: F&B (Must, đã thiết kế đầy đủ M0-M6), Retail/Tiện lợi, Dịch vụ cá nhân, Tech/SaaS, E-commerce (4 mô hình mới, M7-M10). DEC-072 chia 3 **Economic Profile** không dùng chung công thức ép buộc: **Margin-based** (F&B/Retail/E-commerce), **Capacity-based** (Dịch vụ cá nhân), **Burn-based** (Tech/SaaS). Mục này là nhiệm vụ giao cho Chuyên gia Kinh tế ở Brief #06 Mục 6: hoàn thiện formal cả 3 nhóm, thiết kế lộ trình gọi vốn SaaS, và xác nhận quy tắc HUD theo ngành.

### 16.1. Nhóm "Margin-based" (F&B, Retail, E-commerce)

**Xác nhận:** toàn bộ công thức $CM$ (Mục 4), $BEP$ 3 loại EBIT/EBT/Tiền mặt (Mục 6), $CCC=DIO+DSO-DPO$ (Mục 5/7) ở Mục 1-7 **áp dụng được nguyên dạng** cho cả 3 ngành — đây là lớp công thức chung của "đơn vị kinh doanh có giá vốn hàng bán", không đặc thù cà phê. Khác biệt chỉ ở **biến phí đặc trưng thêm** và **chỉ số sống còn bổ sung**, theo đúng bảng DEC-072/Brief #06 Mục 4.1.

#### 16.1.1. Retail/Tiện lợi

Không có công thức chế biến (`Recipe`) — bán thẳng SKU mua sẵn, nên không có hao hụt pha chế $\psi_{bep}$ (Mục 1.5) mà thay bằng **tỷ lệ mất hàng/hỏng hàng (shrinkage)** $\psi_{shrink}$, áp trực tiếp lên giá vốn tồn kho, không lên định lượng công thức:

$$COGS_{retail} = \sum_i Q_i \times Cost_i \times (1 + \psi_{shrink})$$

$$\psi_{shrink} = \frac{\text{Giá vốn hàng mất/hỏng/hết hạn trong kỳ}}{\text{Giá vốn hàng tồn đầu kỳ} + \text{Giá vốn hàng mua trong kỳ}}$$

| Tham số | Ký hiệu | Mặc định đề xuất | Nguồn |
| :--- | :--- | :--- | :--- |
| Tỷ lệ shrinkage (cửa hàng tiện lợi) | $\psi_{shrink}$ | 150–350 bp (1,5–3,5%) | `[GIA DINH]` — thấp hơn hao hụt bếp F&B ($\psi=650bp$ Mục 1.5) vì không có chế biến, chỉ có hết hạn/trộm cắp/vỡ hỏng |

$DIO$ (Mục 5/7, không đổi công thức $DIO = Inv / (COGS/\text{ngày})$) trở thành **chỉ số sống còn số 1** thay vì phụ như F&B, vì danh mục SKU lớn (hàng trăm-ngàn mã, khác hẳn vài chục món F&B) khiến vốn bị giam không đồng đều giữa SKU bán chậm và bán nhanh — cần $DIO$ tính **theo nhóm SKU (ABC analysis)**, không chỉ 1 số gộp:

$$DIO_{nhom} = \frac{Inv_{nhom}}{COGS_{nhom}/\text{ngày}},\quad \text{nhóm} \in \{A: 20\%\ SKU \to 80\%\ DT,\ B,\ C\}$$

**Ví dụ số:** cửa hàng tiện lợi 1.200 SKU, tồn kho giá vốn $Inv=180.000.000$đ, $COGS/\text{ngày}=15.000.000$đ ⇒ $DIO$ gộp $=180.000.000/15.000.000=12$ ngày (khỏe, vì vòng quay nhanh so với F&B $DIO$ thường 7-10 ngày nguyên liệu tươi). Nhưng tách nhóm C (SKU bán chậm, 60% số SKU chỉ chiếm 5% $DT$) có $Inv_C=54.000.000$đ, $COGS_C/\text{ngày}=750.000$đ ⇒ $DIO_C=72$ ngày — vốn bị giam gấp 6× mức gộp, đúng bài học "gộp 1 số $DIO$ che giấu rủi ro tồn kho chết ở Retail". $\psi_{shrink}=2,2\%$ trên $COGS_C$ tháng $(750.000\times30=22.500.000đ)$ ⇒ mất $495.000đ$/tháng do hết hạn/hỏng ở riêng nhóm C.

#### 16.1.2. E-commerce

Biến phí thêm vào mẫu số $CM$ ngoài $COGS$: **phí vận chuyển/giao hàng** $c_{ship}$, **phí cổng thanh toán** (đã có $\mu_{pay}$ Mục 1.5, dùng chung), và **tỷ lệ hoàn trả** $r_{return}$ áp vào cả doanh thu và giá vốn hoàn trả:

$$CM_{ecom} = (p - COGS - c_{ship} - p\times\mu_{pay}) \times (1 - r_{return}) - Cost_{return\_handling}\times r_{return}$$

$$\text{Conversion Rate} = \frac{\text{Số đơn hàng}}{\text{Số lượt truy cập (traffic)}}$$

$$CAC_{digital} = \frac{\text{Chi phí quảng cáo số trong kỳ}}{\text{Số khách mới có đơn hàng đầu tiên trong kỳ}}$$

| Tham số | Ký hiệu | Mặc định đề xuất | Nguồn |
| :--- | :--- | :--- | :--- |
| Phí vận chuyển/đơn | $c_{ship}$ | 15.000–35.000đ | `[GIA DINH]` tùy vùng/trọng lượng |
| Tỷ lệ hoàn trả | $r_{return}$ | 300–1.200 bp (3–12%) | `[GIA DINH]` — thời trang cao hơn, hàng tiêu dùng nhanh thấp hơn |
| Conversion Rate "khỏe" | — | 150–350 bp (1,5–3,5%) | `[TK]` benchmark e-commerce phổ biến |

**Ví dụ số:** shop online bán phụ kiện, giá bán $p=250.000đ$, $COGS=100.000đ$, $c_{ship}=25.000đ$ (shop chịu phí ship để cạnh tranh), $\mu_{pay}=1,3\%$, $r_{return}=8\%$, chi phí xử lý hàng hoàn $=20.000đ$/đơn hoàn:

$$CM_{don} = (250.000 - 100.000 - 25.000 - 250.000\times0{,}013)\times(1-0{,}08) - 20.000\times0{,}08$$
$$= (250.000-100.000-25.000-3.250)\times0{,}92 - 1.600 = 121.750\times0{,}92-1.600=112.010-1.600=110.410đ/\text{đơn}$$

So với $CM$ nếu tính kiểu F&B gộp (bỏ $c_{ship}$, $r_{return}$): $(250.000-100.000)\times(1-1,3\%)=148.050đ$ — **cao hơn giả 34%** so với $CM$ đúng 110.410đ. Đây là bài học trung tâm của nhóm E-commerce: bỏ sót phí vận chuyển + hoàn trả làm %CM nhìn "đẹp hơn thật" đáng kể.

Với traffic 5.000 lượt/tháng, Conversion Rate $=2,4\%$ ⇒ 120 đơn/tháng; chi phí quảng cáo số 6.000.000đ/tháng, 80% đơn là khách mới ⇒ $CAC_{digital}=6.000.000/96=62.500đ$/khách mới — so với $CM_{don}=110.410đ$ ⇒ $CM:CAC\approx1,77$, **dưới ngưỡng lành mạnh 3** (tương tự $LTV:CAC\ge3$ dùng cho SaaS ở 16.3) — cảnh báo đang mua khách quá đắt so với biên lợi nhuận/đơn.

### 16.2. Nhóm "Capacity-based" (Dịch vụ cá nhân) — bộ công thức đầy đủ

Mở rộng 4 công thức nền ở Brief #06 Mục 4.2 (Công suất khả dụng, Utilization, Doanh thu, $BEP$ theo giờ) thành bộ hoàn chỉnh:

#### 16.2.1. Định giá động theo khung giờ (giờ vàng/giờ vắng)

Tương tự cơ chế khung giờ vàng CBD đã có cho F&B (Mục 2.3/2.6), nhưng áp lên **giá**, không lên **nhu cầu nền** — vì công suất bị chặn trên, công cụ chính để tối ưu doanh thu là dịch chuyển khách từ giờ đông sang giờ vắng bằng giá, không phải "bán nhanh hơn":

$$Price_{hour}(h) = \overline{Price} \times m(h),\quad m(h) \in [m_{low}, m_{high}]$$

| Khung giờ | Hệ số $m(h)$ | Mục tiêu |
| :--- | :--- | :--- |
| Giờ vàng (cao điểm, VD 17h-20h cuối tuần) | 1,15–1,30 | Thu thêm biên lợi nhuận khi cầu > cung ghế, không cần giảm giá để lấp đầy |
| Giờ thường | 1,00 | Baseline |
| Giờ vắng (VD 9h-11h sáng ngày thường) | 0,70–0,85 | Kéo Utilization lên ở khung giờ thừa công suất, bù lại bằng khối lượng |

$$Doanh\ thu_{thang} = \sum_h \text{Giờ bán được}(h) \times Price_{hour}(h)$$

#### 16.2.2. $CAC$/$LTV$ cho dịch vụ cá nhân

$$Lifespan_{dichvu}\ (\text{tháng}) = \text{Số lần quay lại/tháng} \times \text{Số tháng gắn bó}$$

$$LTV_{dichvu} = (\overline{Price} - \overline{VC}/\text{lần}) \times \text{Số lần quay lại/tháng} \times \text{Số tháng gắn bó}$$

$$CAC_{dichvu} = \frac{\text{Chi phí marketing/khuyến mãi khách mới trong kỳ}}{\text{Số khách mới trong kỳ}}$$

Nguyên tắc $LTV:CAC \ge 3$ (đã dùng cho SaaS, Brief #06 Mục 4.3) áp dụng chung cho nhóm này.

#### 16.2.3. Ví dụ số đầy đủ — Salon tóc (5 ghế)

Tham số: $S_{chair}=5$ ghế, $10$ giờ/ngày, $30$ ngày/tháng (quy ước Mục 1.1); giá $150.000đ/giờ$; biến phí vật tư $15.000đ/giờ$; định phí $25.000.000đ/tháng$.

$$\text{Công suất khả dụng} = 5 \times 10 \times 30 = 1.500\ \text{giờ/tháng}$$

**$BEP$ theo giờ và Utilization hòa vốn:**

$$CM/\text{giờ} = 150.000 - 15.000 = 135.000đ/\text{giờ}$$
$$BEP_{gio} = \frac{25.000.000}{135.000} = 185{,}2\ \text{giờ/tháng}$$
$$Utilization_{BEP} = \frac{185{,}2}{1.500} = 12{,}3\%$$

⇒ Salon chỉ cần lấp đầy **12,3% công suất** để hòa vốn — biên $CM$/giờ rất cao (90%) khiến $BEP$ thấp. Bài học: ngành dịch vụ cá nhân biên lợi nhuận cao dễ hòa vốn sớm, nhưng **trần doanh thu tuyệt đối bị chặn bởi 1.500 giờ/tháng dù Utilization=100%** — không thể "mở rộng sản lượng" như bán thêm hàng hóa.

**P&L mẫu 2 mức Utilization:**

| Chỉ tiêu | Utilization 40% | Utilization 70% |
| :--- | :--- | :--- |
| Giờ bán được | $0{,}40\times1.500=600$ giờ | $0{,}70\times1.500=1.050$ giờ |
| Doanh thu | $600\times150.000=90.000.000đ$ | $1.050\times150.000=157.500.000đ$ |
| Biến phí vật tư | $600\times15.000=9.000.000đ$ | $1.050\times15.000=15.750.000đ$ |
| $CM$ | $81.000.000đ$ | $141.750.000đ$ |
| Định phí | $25.000.000đ$ | $25.000.000đ$ |
| **EBIT** | **$56.000.000đ$** | **$116.750.000đ$** |
| $CM\%$ | $90\%$ | $90\%$ |

**Bài học "doanh thu bị chặn trên bởi công suất":** Utilization tăng từ 40%→70% (×1,75 lần) làm Doanh thu tăng đúng ×1,75 lần (90tr→157,5tr) và EBIT tăng ×2,08 lần (do định phí cố định bị chia loãng) — nhưng **dù Utilization=100% (1.500 giờ), Doanh thu tối đa tuyệt đối chỉ là $1.500\times150.000=225.000.000đ$/tháng**, không thể vượt qua bằng bất kỳ chiến lược bán hàng nào trừ khi tăng giá/giờ (16.2.1) hoặc tăng công suất khả dụng (mở thêm ghế/giờ mở, cần đầu tư $FA$ mới) — khác hẳn F&B có thể tăng sản lượng bằng tăng tốc phục vụ ($t_s$, Mục 1.4) mà không cần đầu tư thêm công suất vật lý ngay.

**$CAC$/$LTV$ minh họa:** khách salon trung bình quay lại $1,5$ lần/tháng, gắn bó $8$ tháng ⇒ $Lifespan=1,5\times8=12$ "lần dịch vụ" quy đổi; $LTV=(150.000-15.000)\times1,5\times8=1.620.000đ$. Để đạt $LTV:CAC\ge3$, $CAC$ tối đa $=1.620.000/3=540.000đ$/khách mới.

### 16.3. Nhóm "Burn-based" (Tech/SaaS) — bộ công thức đầy đủ

Mở rộng 5 công thức nền ở Brief #06 Mục 4.3 ($MRR$, $Churn$, $Net\ Burn$, $Runway$, $LTV_{SaaS}$):

#### 16.3.1. $CAC$ cho SaaS qua kênh số

$$CAC_{SaaS} = \frac{\text{Tổng chi phí Sales \& Marketing trong kỳ}}{\text{Số subscriber trả phí mới trong kỳ}}$$

Nguyên tắc chuẩn ngành: $LTV_{SaaS}:CAC_{SaaS}\ge3$ là điều kiện "đơn vị kinh tế lành mạnh", đồng thời $CAC\ Payback = CAC/(Giá\ gói\times Gross\ Margin)$ nên $<12$ tháng cho SaaS B2B, $<6$ tháng cho B2C/SMB.

#### 16.3.2. Ngưỡng "healthy" Churn Rate/tháng theo chuẩn ngành

| Phân khúc | Churn/tháng "Lành mạnh" (xanh) | "Cảnh báo" (vàng) | "Nguy hiểm" (đỏ) |
| :--- | :--- | :--- | :--- |
| SaaS B2B (doanh nghiệp, hợp đồng dài) | $\le1{,}0\%$ | $1{,}0$–$2{,}0\%$ | $>2{,}0\%$ |
| SaaS B2C/SMB (cá nhân/hộ KD nhỏ, giá rẻ) | $\le3{,}0\%$ | $3{,}0$–$5{,}0\%$ | $>5{,}0\%$ |

`[TK]` benchmark ngành SaaS phổ biến (annualized B2B ~10-13%, B2C/SMB ~35-45%) — quy đổi gần đúng về tháng ở bảng trên, cần BA xác thực lại khi có dữ liệu playtest.

#### 16.3.3. Ví dụ số đầy đủ — Startup SaaS 200 subscriber

Tham số: $200$ subscriber, giá $99.000đ$/tháng, churn $5\%$/tháng, chi phí vận hành $40.000.000đ$/tháng, vốn Seed $2.000.000.000đ$. Giả định $Gross\ Margin_{SaaS}=70\%$ (hạ tầng cloud là biến phí nhỏ) `[GIA DINH]`.

$$MRR = 200\times99.000 = 19.800.000đ/\text{tháng}$$
$$Net\ Burn = 40.000.000 - 19.800.000\times0{,}70 = 40.000.000-13.860.000=26.140.000đ/\text{tháng}$$
$$Runway = \frac{2.000.000.000}{26.140.000} \approx 76{,}5\ \text{tháng}$$

Với churn $5\%$/tháng, bảng 16.3.2 xếp startup này vào **vùng vàng nếu là B2B** (churn 5% cao gấp 5× ngưỡng xanh B2B) nhưng **vùng xanh nếu là B2C/SMB** (dưới ngưỡng xanh 3%... sát ranh — thực tế $5\%>3\%$ nên vẫn rơi vào **vùng vàng B2C**) — minh họa tại sao HUD phải hỏi `BusinessModel`/phân khúc B2B-B2C trước khi tô màu, không thể dùng 1 ngưỡng chung.

**Thời điểm cần Series A để giữ Runway tối thiểu 6 tháng** (giữ nguyên Net Burn hiện tại, chưa tính thêm chi phí scale): cần bắt đầu đàm phán/đóng vòng khi tiền mặt còn lại $=6\times Net\ Burn=6\times26.140.000=156.840.000đ$, tức sau khi đã tiêu $2.000.000.000-156.840.000=1.843.160.000đ$:

$$T_{\text{cần Series A}} = \frac{1.843.160.000}{26.140.000} \approx 70{,}5\ \text{tháng kể từ ngày nhận vốn Seed}$$

> **Lưu ý thực tế (quan trọng hơn con số tuyệt đối):** 70,5 tháng là kết quả của giữ chi phí vận hành **không đổi** — không hợp lý cho một startup đang cố tăng trưởng (thực tế sẽ tăng chi tiêu sales/marketing/nhân sự để kéo $MRR$ tăng, làm $Net\ Burn$ tăng và $Runway$ ngắn lại nhiều). Ví dụ minh họa: nếu công ty quyết định tăng chi phí vận hành lên $80.000.000đ$/tháng để scale team, $Net\ Burn$ mới $=80.000.000-13.860.000=66.140.000đ$/tháng ⇒ $Runway$ mới $\approx2.000.000.000/66.140.000\approx30{,}2$ tháng, và mốc cần Series A (giữ đệm 6 tháng) rút về tháng thứ $\approx(2.000.000.000-6\times66.140.000)/66.140.000\approx24{,}2$ tháng. **Bài học trung tâm cho Giảng viên:** $Runway$ không phải hằng số — mỗi quyết định tăng tốc tăng trưởng (burn nhiều hơn) rút ngắn thời hạn phải gọi vốn tiếp, đây chính là đánh đổi "lỗ có chủ đích" mà người chơi phải quản trị.

### 16.4. Lộ trình gọi vốn SaaS — Seed → Series A → Series B (thay $G0{\to}G1{\to}G2$ cho ngành này)

Theo DEC-072/Brief #06 Mục 4.4: SaaS không dùng lộ trình vay tín chấp/thế chấp $G0{\to}G1{\to}G2$ (Mục 14) vì không có tài sản đảm bảo và dòng tiền âm có chủ đích. Thay bằng lộ trình gọi vốn cổ phần 3 vòng, điều kiện cụ thể để BA chuyển thành business rule:

| Vòng | Điều kiện mở (business rule) | Pha loãng điển hình | Định giá (ví dụ minh họa) |
| :--- | :--- | :--- | :--- |
| **Seed** | $BizAge\ge0$ ngày (ngay khi thành lập); không yêu cầu $MRR$ tối thiểu | $15$–$25\%$ | Pre-money tùy ý tưởng/founder; ví dụ: pre-money $8.000.000.000đ$ + raise $2.000.000.000đ$ = post-money $10.000.000.000đ$ ⇒ NĐT Seed sở hữu $2.000.000.000/10.000.000.000=\mathbf{20\%}$ |
| **Series A** | $MRR$ tăng trưởng trung bình $\ge15\%$/tháng liên tục trong $\ge6$ tháng gần nhất **và** Churn ở vùng xanh/vàng (bảng 16.3.2), không ở vùng đỏ | $15$–$20\%$ | Ví dụ: pre-money $75.000.000.000đ$ + raise $15.000.000.000đ$ = post-money $90.000.000.000đ$ ⇒ NĐT Series A sở hữu $15/90=\mathbf{16{,}7\%}$ |
| **Series B** | $LTV_{SaaS}:CAC_{SaaS}\ge3$ liên tục $\ge3$ tháng **và** $Runway$ hiện tại $\ge6$ tháng tại thời điểm đóng vòng (không gọi vốn trong tình trạng khẩn cấp) | $10$–$15\%$ | Ví dụ: pre-money $270.000.000.000đ$ + raise $30.000.000.000đ$ = post-money $300.000.000.000đ$ ⇒ NĐT Series B sở hữu $30/300=\mathbf{10\%}$ |

**Bảng cap table mẫu qua 3 vòng** (founder giữ 100% trước Seed; pha loãng tỷ lệ đều lên mọi cổ đông hiện hữu ở mỗi vòng mới — không có chống pha loãng/anti-dilution ở MVP):

| Cổ đông | Sau Seed | Sau Series A | Sau Series B |
| :--- | :--- | :--- | :--- |
| Founders | $80{,}0\%$ | $80{,}0\%\times(1-16{,}7\%)=66{,}7\%$ | $66{,}7\%\times(1-10\%)=60{,}0\%$ |
| NĐT Seed | $20{,}0\%$ | $20{,}0\%\times(1-16{,}7\%)=16{,}7\%$ | $16{,}7\%\times(1-10\%)=15{,}0\%$ |
| NĐT Series A | — | $16{,}7\%$ | $16{,}7\%\times(1-10\%)=15{,}0\%$ |
| NĐT Series B | — | — | $10{,}0\%$ |
| **Tổng** | **100%** | **100%** | **100%** |

> Công thức pha loãng tổng quát mỗi vòng: $\%_{sau} = \%_{truoc} \times (1 - \%_{diluted,round})$, với $\%_{diluted,round} = \text{Số tiền gọi}/\text{Post-money}$. BA dùng trực tiếp công thức này để code business rule, không cần hỏi lại Chuyên gia Kinh tế cho vòng gọi vốn tiếp theo.

### 16.5. Cảnh báo HUD theo `BusinessModel` (xác nhận quy tắc bắt buộc)

**Xác nhận:** HUD/Dashboard hiện tại (`Main.dc.html`) hard-code "Lợi nhuận Kinh tế" màu đỏ khi âm — đúng cho Margin-based và Capacity-based, **sai hoàn toàn cho Burn-based**. Quy tắc bắt buộc: **bộ KPI hiển thị và điều kiện đổi màu đỏ/vàng/xanh phải tra theo `BusinessModel` của công ty, không phải 1 bộ cố định toàn game.**

| Nhóm | 3 KPI chính thay "Lợi nhuận Kinh tế" cố định | Xanh | Vàng | Đỏ |
| :--- | :--- | :--- | :--- | :--- |
| **Margin-based** (F&B/Retail/E-commerce) | 1) $CM\%$ hoặc Lợi nhuận Kinh tế ($EP$) 2) Doanh thu/$BEP$ (tỷ lệ vượt hòa vốn) 3) $CCC$ (ngày)/Cash Runway | $EP>0$ **và** Doanh thu $\ge1,1\times BEP$ | $EP\ge0$ nhưng Doanh thu trong khoảng $[BEP; 1,1\times BEP]$ (hòa vốn mỏng), hoặc $EP<0$ 1 tháng đơn lẻ | $EP<0$ liên tục $\ge2$ tháng, **hoặc** $Cash$ dự kiến cạn trong $<1$ tháng |
| **Capacity-based** (Dịch vụ cá nhân) | 1) Utilization Rate 2) Giá/giờ bình quân thực thu (ASP, phản ánh mix giờ vàng/vắng) 3) EBIT theo giờ | $Utilization \ge 1,5\times Utilization_{BEP}$ | $Utilization_{BEP} \le Utilization < 1,5\times Utilization_{BEP}$ (hòa vốn nhưng mỏng) | $Utilization < Utilization_{BEP}$ liên tục $\ge2$ tháng (lỗ hoạt động dai dẳng) |
| **Burn-based** (Tech/SaaS) | 1) $Runway$ (tháng) 2) Tăng trưởng $MRR$ (%/tháng) 3) $LTV:CAC$ | $Runway\ge12$ tháng, **hoặc** $Runway<12$ tháng nhưng đã có vòng gọi vốn tiếp theo đang đàm phán/term sheet | $6\le Runway<12$ tháng **và** chưa có vòng tiếp theo đàm phán, **hoặc** tăng trưởng $MRR$ chậm lại dưới ngưỡng Series A (16.4) 2 tháng liên tục | $Runway<3$ tháng **VÀ** chưa có vòng gọi vốn tiếp theo đang đàm phán, **hoặc** Churn ở vùng đỏ (bảng 16.3.2) $\ge2$ tháng liên tục bất kể $Runway$ |

**Quy tắc chốt quan trọng nhất (theo đúng cảnh báo ở Brief #06 Mục 4.3):** nhóm Burn-based **không bao giờ đỏ chỉ vì lỗ ròng âm hoặc $Net\ Burn>0$** — lỗ có chủ đích là chiến lược hợp lệ của ngành này. Màu đỏ chỉ kích hoạt khi **thanh khoản thực sự nguy hiểm** ($Runway<3$ tháng và chưa có vòng vốn kế tiếp đang đàm phán) hoặc **đơn vị kinh tế hỏng** (Churn vượt ngưỡng đỏ kéo dài, báo hiệu $LTV$ không còn đủ bù $CAC$). Ngược lại, nhóm Margin-based và Capacity-based **vẫn giữ nguyên trực giác "lỗ ròng âm kéo dài = đỏ"** đã thiết kế ở Mục 6-7 — vì với 2 nhóm này, lỗ kéo dài không có cùng logic chiến lược như SaaS.

---

## 17. ĐA DẠNG ĐỊNH DẠNG F&B & KÊNH PHỤC VỤ LINH HOẠT (Vòng 1G — tích hợp Scope Change Brief #07)

> **Bối cảnh & Decision Log tham chiếu:** Brief #07 (`docs/phase1/00g_brief_da_dang_fnb_va_giao_hang.md`) tổng quát hóa F&B theo 2 trục độc lập: **Trục A — `FnbFormat`** (thuộc tính công ty, chọn 1 lần lúc thành lập: Quán lẩu, Quán nước/Cà phê, Quán ăn vặt, Quán cơm, Phở văn phòng, + `Khác/Tự do` giữ baseline gốc) và **Trục B — `OrderChannel`** (thuộc tính từng đơn hàng, linh hoạt theo thời gian thực: Dine-in/Takeaway/Delivery). File này không nhắc lại toàn văn Brief #07; tài liệu đó là nguồn — đây chỉ ghi nhận các quyết định có hệ quả công thức/tham số kinh tế:
>
> | DEC | Tóm tắt (đầy đủ ở Brief #07 Mục 3) | Hệ quả ở tài liệu này |
> | :-- | :--- | :--- |
> | DEC-080 | Thêm `FnbFormat`, 5 định dạng + `Khác/Tự do` baseline, chọn 1 lần, không đổi sau thành lập | 17.1 |
> | DEC-081 | Mỗi `FnbFormat` có bộ tham số định hướng (m²/chỗ, thời gian chiếm bàn, peak concentration, biên ticket, `deliverySuitability`), Economist chịu trách nhiệm số | 17.1 |
> | DEC-082 | Quán lẩu `deliverySuitability=Thấp` — không hard-lock, dạy bằng hệ quả số liệu (CM thấp hơn, huỷ đơn/phàn nàn cao hơn nếu ép giao hàng cao) | 17.2, 17.3 |
> | DEC-083 | `OrderChannel` = Dine-in/Takeaway/Delivery, tỷ lệ là biến vận hành thời gian thực, không khoá cứng | 17.2 |
> | DEC-084 | 3 chi phí riêng của Delivery: phí nền tảng (%), bao bì/đơn (biến phí), phí ship (ai chịu, cấu hình được) | 17.2 |
> | DEC-085 | Đơn Delivery và Dine-in **dùng chung hàng đợi bếp** (shared kitchen capacity) trừ khi đầu tư "Khu bếp giao hàng riêng" (nâng cấp trả phí, M-sau) | 17.3 |
> | DEC-086 | Dùng "Nhà cung cấp nền tảng giao hàng" mô phỏng (mock, named, không dùng thương hiệu thật), commission/SLA cấu hình được | 17.2, 17.4 (E-29) |
> | DEC-087 | `FnbFormat` **không** đổi số nền 4 Kịch bản đã kiểm toán ở Mục 7 — các kịch bản đó = `Khác/Tự do`, không hồi tố | 17.5 |
> | DEC-091 | (Vòng 1I) `kitchenCapacityContention` ($\theta_{f,ch}$) chốt số cụ thể theo từng `FnbFormat`×`OrderChannel`, nối trực tiếp vào hàng đợi Sakasegawa (Mục 3.2) đã có — trả lời việc treo ở `00_ban_phac_thao_tong_hop.md` Mục 7#6 | 17.6 |

### 17.1. Bảng tham số định hướng theo `FnbFormat`

Không có số liệu khảo sát chính thức theo định dạng ở thời điểm viết tài liệu này — toàn bộ bảng dưới là **`[GIA DINH]`** suy luận từ đặc điểm vận hành thật của từng mô hình (diện tích cần cho bếp/gas/thông gió, hành vi khách quan sát được ngoài đời, khung giờ ăn đặc trưng), có lý do kèm theo, **không phải số thật trích từ khảo sát** — BA/Vận hành cần xác thực lại khi có dữ liệu playtest hoặc đối tác dữ liệu ngành thật. `Khác/Tự do` giữ nguyên baseline gốc (Mục 1.4/1.5: $A=60m^2$, $S_{seat}=28$ ⇒ $\approx2{,}14\ m^2$/ghế; $t_{dwell}=52$ phút) theo DEC-087, không liệt kê lại trong bảng để tránh nhầm là số mới.

| `FnbFormat` | m²/chỗ ngồi tối thiểu | Thời gian chiếm bàn TB ($t_{dwell}$) | Peak concentration (% doanh thu trong khung giờ đỉnh) | Ticket TB/khách (range) | `deliverySuitability` | Lý do `[GIA DINH]` |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| **Quán lẩu** | $2{,}8$–$3{,}5\ m^2$ | $70$–$110$ phút (TB $90$) | $55$–$65\%$ DT trong 18h–21h + spike cuối tuần | $150.000$–$350.000đ$ | **Thấp** | Cần không gian bàn bếp từ/gas, hút mùi, bàn nhóm; khách ăn theo nhóm nên dwell dài; món nấu tại bàn khó tách rời khỏi trải nghiệm — đóng gói mang đi mất phần giá trị chính (DEC-082) |
| **Quán nước/Cà phê** | $1{,}3$–$1{,}8\ m^2$ | $60$–$150$ phút (TB $90$, khách ở lại làm việc) | $30$–$40\%$ DT dồn vào 2 khung giờ (sáng 7-9h + chiều 14-17h), còn lại trải đều | $35.000$–$65.000đ$ | **Cao** | Giá trị cốt lõi là đồ uống đóng gói tốt (ly có nắp), ít mất chất lượng khi giao; ticket/món không đổi theo kênh |
| **Quán ăn vặt** | $0{,}5$–$1{,}2\ m^2$ (kiosk/xe đẩy, có thể không ghế) | $10$–$20$ phút | $40$–$50\%$ DT trong 2-3 giờ chiều-tối (14h-19h, giờ ăn vặt điển hình) | $15.000$–$35.000đ$/món, basket giao hàng thường $2$–$3$ món | **Cao** | Món khô/đóng hộp đơn giản, thời gian chế biến ngắn, không cần không gian ngồi — mô hình "sinh ra để giao hàng" |
| **Quán cơm** | $1{,}5$–$2{,}2\ m^2$ | $20$–$35$ phút | $60$–$75\%$ DT trong 60-90 phút giờ trưa (11h-13h) | $30.000$–$50.000đ$ | **Trung bình-Cao** | Cơm phần đóng hộp giữ chất lượng khá tốt; rủi ro chính là định suất (portion costing) theo ngày, không phải đóng gói |
| **Phở văn phòng** | $1{,}2$–$1{,}8\ m^2$ | $15$–$25$ phút | $70$–$85\%$ DT dồn trong 2 khung giờ hẹp: sáng (7h-8h) + trưa (11h30-13h) | $40.000$–$65.000đ$ | **Trung bình-Cao** | Nước lèo tách riêng bánh phở giữ được tương đối tốt trong hộp kín ngắn hạn (<30 phút di chuyển); rủi ro chính là tập trung giờ cực hẹp (over/under-staff), không phải đóng gói |

**Bảng số đơn (single-value) chính thức — DEC-089 (Vòng 1H, trả lời `src/README.md` mục [GIA DINH] #1 và #4):**

Tech Lead cần **đúng 1 giá trị duy nhất/tham số** để dùng trong `FnbFormatProfile` — không thể lưu một khoảng `[min,max]` làm hằng số code. Xác nhận: lấy **điểm giữa toán học** của mỗi khoảng `[GIA DINH]` ở bảng trên là phương pháp hợp lý **cho giai đoạn này**, vì các khoảng đó tự thân là suy luận (không phải phân phối quan sát có hình dạng/lệch đã biết) — không có cơ sở kinh tế nào để chọn một điểm khác tâm thay cho điểm giữa (ví dụ không có lý do tin m²/chỗ hay peak concentration thật lệch hẳn về một đầu khoảng). Hai ngoại lệ:

1. **Thời gian chiếm bàn ($t_{dwell}$):** bảng gốc ở 17.1 đã cho sẵn giá trị "TB" tường minh cho Quán lẩu và Quán nước/Cà phê (90 phút cả hai) — đây **không phải** điểm giữa khoảng đầy đủ (ví dụ Cà phê 60–150 phút có điểm giữa 105, nhưng TB tường minh là 90, vì khách "làm việc" kéo dài là nhóm thiểu số, kéo trung bình lệch về phía ngắn hơn — đúng là phân phối lệch phải, không đối xứng). **Dùng số TB đã cho sẵn, không tính lại điểm giữa khoảng**, cho 2 định dạng này. Với 3 định dạng còn lại (không có TB tường minh, chỉ có khoảng), dùng điểm giữa khoảng vì không có thông tin về độ lệch.
2. **Peak concentration (bp):** đơn vị bp cho phép độ chính xác 0,01%, nên **không cần làm tròn về số % nguyên** — sửa 2 giá trị Tech Lead đã làm tròn dư (Quán cơm 68%→**67,50%**, Phở văn phòng 78%→**77,50%**) về đúng điểm giữa toán học.

| `FnbFormat` | m²/chỗ (chốt) | `MinSqmPerSeatTenth` | $t_{dwell}$ phút (chốt) | `PeakConcentrationBps` (chốt) | Ticket TB/khách (chốt, VNĐ) | `DeliverySuitability` |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| Quán lẩu | $3{,}15\ m^2$ | 32 | 90 (TB gốc, không phải điểm giữa 90 — trùng khớp vì khoảng 70–110 đối xứng quanh 90) | 6.000 (=60,00%) | 250.000 | Thấp |
| Quán nước/Cà phê | $1{,}55\ m^2$ | 16 | **90 (TB gốc tường minh — KHÔNG dùng điểm giữa khoảng 105, xem ngoại lệ #1)** | 3.500 (=35,00%) | 50.000 | Cao |
| Quán ăn vặt | $0{,}85\ m^2$ | 9 | 15 (điểm giữa 10–20) | 4.500 (=45,00%) | 25.000 | Cao |
| Quán cơm | $1{,}85\ m^2$ | 19 | 28 (điểm giữa 20–35 = 27,5, tròn `HalfAwayFromZero` → 28) | **6.750 (=67,50%)** — *sửa từ 6.800 Tech Lead đã dùng* | 40.000 | Trung bình-Cao |
| Phở văn phòng | $1{,}50\ m^2$ | 15 | 20 (điểm giữa 15–25) | **7.750 (=77,50%)** — *sửa từ 7.800 Tech Lead đã dùng* | 52.500 | Trung bình-Cao |
| `Khác/Tự do` (Freeform) | $2{,}14\ m^2$ (=$60/28$, baseline gốc Mục 1.4/1.5, **không phải `[GIA DINH]`**) | 21 | 52 (baseline gốc, **không phải `[GIA DINH]`**) | **0 (= N/A, xem lý do dưới)** | — (dùng $\bar p=36.000đ$ chung Mục 1.3, không có ticket riêng theo định dạng) | Trung bình *(giữ nguyên lựa chọn trung lập của Tech Lead — hợp lý vì baseline gốc không nghiêng hẳn về kênh nào)* |

**Lý do chốt `PeakConcentrationBps = 0` cho `Khác/Tự do` là đúng, không phải một giả định lửng lơ:** `kich_ban_game.md` (baseline, DEC-087) và Mục 1–10 của chính tài liệu này **chưa từng mô phỏng** khái niệm "đỉnh tập trung theo định dạng" — nhu cầu của baseline dùng đường cong giờ **dùng chung cho mọi quán** $h(\text{hour})$ ở Mục 2.3 (ví dụ đỉnh 16:00 = 9,5% cả ngày), không phải một hệ số riêng theo `FnbFormat` cộng dồn lên trên. Vì vậy, **không nên** lấy trung bình của 5 định dạng khác (ví dụ $\approx62\%$) làm số cho Freeform — một số như vậy sẽ **bịa ra** một hành vi tập trung giờ đỉnh mà baseline chưa từng có, vi phạm chính DEC-087 ("không hồi tố"). `0` ở đây mang nghĩa kỹ thuật **"không áp dụng khái niệm này"**, không phải "0% doanh thu giờ đỉnh" — **yêu cầu bắt buộc gửi Tech Lead:** mọi logic đọc `PeakConcentrationBps` phải có nhánh riêng cho `Freeform` dùng $h(\text{hour})$ của Mục 2.3 thay thế, không nhân `0` trực tiếp vào công thức như 5 định dạng còn lại (nhân trực tiếp sẽ triệt tiêu toàn bộ nhu cầu giờ đỉnh của baseline — sai).

**Hệ quả thiết kế trực tiếp (BA/Tech Lead cần biết):** `deliverySuitability` **không** phải một hệ số nhân thẳng vào $CM$ — nó là nhãn định hướng tổng hợp từ 3 tham số định lượng thật sẽ dùng trong công thức ở 17.2/17.3: (1) chi phí bao bì/đơn $c_{pack,del}$ cao hơn khi món nhiều thành phần dễ đổ/nguội (lẩu), (2) tỷ lệ huỷ đơn/hoàn tiền $r_{cancel}$ cao hơn khi trải nghiệm xuống cấp nặng khi đóng gói, (3) mức độ cạnh tranh công suất bếp dùng chung (DEC-085) cao hơn khi thời gian chế biến dài và dùng thiết bị chung với dine-in (bếp/nồi lẩu) so với khi thời gian chế biến ngắn và thiết bị ít cạnh tranh (chiên/kiosk).

### 17.2. Công thức $CM$ tách theo `OrderChannel`

Mở rộng trực tiếp $VC_{unit}$ gốc (Mục 4.2) — không thay công thức nền, chỉ **tham số hoá theo kênh** $ch \in \{dinein, takeaway, delivery\}$:

$$CM_{ch} = p - c_{ing} - c_{pack,ch} - \mathbb{1}_{ch=delivery}\cdot\alpha_{plat}\cdot p - \mu_{pay}\cdot\eta_{cashless}\cdot p - \psi\cdot c_{ing} - bonus_{order} - \mathbb{1}_{ch=delivery}\cdot\sigma_{merchant}\times Fee_{ship}$$

Trong đó (tham số mới, bổ sung vào Mục 1.5):

| Tham số | Ký hiệu | Đơn vị | Miền hợp lệ | Mặc định | Nguồn |
| :--- | :--- | :--- | :--- | :--- | :--- |
| Phí nền tảng giao hàng | $\alpha_{plat}$ | bp | $[2.000, 2.700]$ | $2.300$ (=23%) | `[TK]` — tái dùng ký hiệu $\alpha_{app}$ đã có ở Mục 1.5 (miền $[1.500,3.500]bp$ đã phủ khoảng này); mốc tham khảo ngoài đời: nền tảng giao hàng F&B Việt Nam phổ biến tính commission ~20–27% trên giá bán (GrabFood/ShopeeFood/BeFood-class), Economist dùng dải này làm mốc, không gắn thương hiệu thật (DEC-086) |
| Chi phí bao bì Takeaway | $c_{pack,takeaway}$ | VNĐ/đơn | $[2.000, 8.000]$ | $4.000$ | `[GIA DINH]` — hộp/túi đơn giản, khách tự cầm nên không cần chống đổ/chống sốc như giao hàng |
| Chi phí bao bì Delivery | $c_{pack,delivery}$ | VNĐ/đơn | $[5.000, 40.000]$ theo `FnbFormat` | $8.000$ (mốc chung không-lẩu) | `[GIA DINH]` — bao bì chống đổ/giữ nhiệt/nhiều ngăn; Quán lẩu cần nhiều khay/hộp tách riêng nước lèo-thịt-rau nên cao hơn hẳn (dùng $25.000$–$40.000đ$ ở ví dụ 17.3) |
| Chi phí bao bì Dine-in | $c_{pack,dinein}$ | VNĐ/đơn | $\{0\}$ | $0$ | `[GOC]`-tương đương — chén/đĩa dùng lại, không tính vào biến phí (khác $c_{pack}$ gốc Mục 4.2 vốn mặc định hoá đơn mang đi/App, nay tách rõ theo kênh) |
| Phí vận chuyển/đơn | $Fee_{ship}$ | VNĐ/đơn | $[10.000, 35.000]$ | $20.000$ | `[TK]` tùy khoảng cách, dùng chung cơ chế $R_{del}$ đã có ở Mục 1.3 |
| Tỷ trọng quán chịu phí ship | $\sigma_{merchant}$ | bp | $[0, 10.000]$ | $5.000$ (=50%, "đồng chi trả") | Cấu hình người chơi (DEC-084) — $0\%$=khách chịu hết, $100\%$="miễn phí ship" toàn phần |
| Tỷ lệ huỷ đơn/hoàn tiền Delivery | $r_{cancel,del}$ | bp | $[100, 2.500]$ theo `deliverySuitability` | Thấp: $1.500$ (15%); TB: $500$ (5%); Cao: $300$ (3%) | `[GIA DINH]` — đơn huỷ sau khi đã chuẩn bị làm mất nguyên liệu + bao bì đã dùng, không mất phí nền tảng (giả định platform hoàn commission khi huỷ trước giao, theo chính sách mock DEC-086) |

**Công thức hiệu ứng huỷ đơn áp lên $CM_{delivery}$ (dùng ở 17.3, không áp cho dine-in/takeaway vì không có khái niệm "huỷ sau khi đã chuẩn bị" với cùng xác suất):**

$$CM_{delivery}^{eff} = (1 - r_{cancel,del})\times CM_{delivery} - r_{cancel,del}\times(c_{ing}+c_{pack,delivery})$$

> Với `FnbFormat=Khác/Tự do` (DEC-087), $c_{pack,ch}$, $\alpha_{plat}$, $Fee_{ship}$, $r_{cancel,del}$ đều có thể để mặc định $=0$/baseline gốc Mục 4.2 (tương đương hợp nhất mọi đơn vào 1 công thức $VC_{unit}$ duy nhất không tách kênh) — **không hồi tố** số 4 Kịch bản ở Mục 7.

**DEC-090 — Chính sách làm tròn chính thức của công thức $CM_{ch}$ (Vòng 1H, trả lời `src/README.md` mục [GIA DINH] #2 và `MarginBasedCalculatorTests` so với số thập phân ở 17.3):**

Hai phương án kỹ thuật khác nhau cho cùng công thức:

- **(A) Làm tròn độc lập từng số hạng** — mỗi thành phần biến phí ($\alpha_{plat}\times p$, $c_{pack,ch}$, $\mu_{pay}\times\eta_{cashless}\times p$, $\psi\times c_{ing}$, $\sigma_{merchant}\times Fee_{ship}$...) được làm tròn về VNĐ nguyên (`Rounding.HalfAwayFromZero`) **ngay sau khi tính**, trước khi cộng/trừ vào $CM_{ch}$. Đây là cách `MarginBasedCalculator` hiện đã cài.
- **(B) Làm tròn một lần duy nhất ở kết quả cuối** — tính toàn bộ công thức bằng số thập phân chính xác, chỉ làm tròn $CM_{ch}$ sau cùng.

**Chốt chính thức: chọn (A) — làm tròn độc lập từng số hạng.** Lý do kinh tế/kế toán, không phải lý do tiện lợi lập trình:

1. **Mỗi số hạng của công thức tương ứng 1 dòng sổ kế toán (ledger line) riêng** khi `LedgerSystem` được viết ở lượt sau — phí nền tảng ghi vào `PlatformFeeExpense`, bao bì vào `PackagingExpense`, phí quẹt thẻ vào `PaymentProcessingFee`, hao hụt vào `IngredientWastageExpense`, phần quán chịu phí ship vào `ShippingExpenseMerchant`. Mỗi dòng đó **phải** là số nguyên VNĐ (D-03) để `V-05` ($\sum Dr=\sum Cr$ tuyệt đối, không dung sai) không bị vi phạm.
2. Nếu dùng (B), `MarginBasedCalculator` (tính $CM$ tổng) và `LedgerSystem` (ghi từng dòng) sẽ **phải làm tròn 2 lần khác nhau** cho cùng một đơn hàng — lần tính $CM$ dùng số thập phân nội bộ, lần ghi sổ dùng số nguyên từng dòng — tạo ra 2 "sự thật" số liệu khác nhau cho cùng 1 giao dịch (một dạng vi phạm nguyên tắc cân đối kép ở Mục 1.6 `V-05`/`V-06`), đúng như rủi ro #2 mà `src/README.md` đã cảnh báo ("PHẢI tái dùng đúng `MarginBasedCalculator`, không viết lại công thức").
3. Chi phí của lựa chọn (A): sai số tối đa **±1–2 VNĐ/đơn** so với số thập phân minh họa ở 17.3 (đã đo thực tế ở `MarginBasedCalculatorTests`, xem bảng đối chiếu trong `src/README.md`) — không ảnh hưởng đến bài học kinh tế ($\%CM$, hiệu ứng công suất bếp ở 17.3.3) vì sai số này nhỏ hơn 0,01 điểm % trên mọi ví dụ đã kiểm chứng.

**Hệ quả cho tài liệu:** các số thập phân ở 17.3 ($147.037,5đ$, $51.537,5đ$...) **giữ nguyên dạng thập phân** vì mục đích diễn giải tay cho Tester/Giảng viên — không đổi thành số nguyên trong tài liệu này. Khi code đối chiếu, chấp nhận lệch ±1–2 VNĐ do (A), không coi là lỗi.

### 17.3. Ví dụ số đầy đủ — Quán lẩu vs Quán ăn vặt ở cùng tỷ trọng giao hàng 40%

**Tham số dùng chung:** $\alpha_{plat}=23\%$, $\mu_{pay}=1{,}3\%$, $\eta_{cashless}=55\%$ (baseline Mục 1.5), $\psi=6{,}5\%$, $Fee_{ship}=20.000đ$, $\sigma_{merchant}=50\%$ ⇒ phần quán chịu $=10.000đ$/đơn giao hàng.

#### 17.3.1. Quán lẩu (p=250.000đ/khách, giá vốn 38%, `deliverySuitability`=Thấp)

$c_{ing}=95.000đ$; $c_{pack,delivery}=28.000đ$ (nhiều khay/hộp tách nước lèo-thịt-rau, theo 17.1); $r_{cancel,del}=15\%$.

$$CM_{dinein} = 250.000 - 95.000 - (0{,}00715\times250.000) - (0{,}065\times95.000) = 250.000-95.000-1.787{,}5-6.175 = \mathbf{147.037{,}5đ}\ (\%CM=58{,}8\%)$$

$$CM_{delivery} = 250.000-95.000-28.000-(0{,}23\times250.000)-1.787{,}5-6.175-10.000 = \mathbf{51.537{,}5đ}\ (\%CM=20{,}6\%)$$

$$CM_{delivery}^{eff} = (1-0{,}15)\times51.537{,}5 - 0{,}15\times(95.000+28.000) = 43.806{,}9 - 18.450 = \mathbf{25.356{,}9đ}\ (\%CM\approx10{,}1\%)$$

#### 17.3.2. Quán ăn vặt (dine-in p=35.000đ/khách; basket giao hàng p=70.000đ, giá vốn 35%, `deliverySuitability`=Cao)

$c_{ing,dinein}=12.250đ$; $c_{ing,del}=24.500đ$; $c_{pack,delivery}=8.000đ$ (hộp đơn giản, theo 17.1); $r_{cancel,del}=3\%$.

$$CM_{dinein} = 35.000-12.250-(0{,}00715\times35.000)-(0{,}065\times12.250) = 35.000-12.250-250{,}25-796{,}25 = \mathbf{21.703{,}5đ}\ (\%CM=62{,}0\%)$$

$$CM_{delivery} = 70.000-24.500-8.000-(0{,}23\times70.000)-(0{,}00715\times70.000)-(0{,}065\times24.500)-10.000 = \mathbf{9.307đ}\ (\%CM=13{,}3\%)$$

$$CM_{delivery}^{eff} = (1-0{,}03)\times9.307 - 0{,}03\times(24.500+8.000) = 9.027{,}8 - 975 = \mathbf{8.052{,}8đ}\ (\%CM\approx11{,}5\%)$$

> **Lưu ý trung thực về số liệu:** chỉ xét $\%CM$ đơn lẻ, mức sụt giảm dine-in→delivery của 2 định dạng khá gần nhau (lẩu $58{,}8\%\to10{,}1\%$, giảm $48{,}7$ điểm %; ăn vặt $62{,}0\%\to11{,}5\%$, giảm $50{,}5$ điểm %) — vì $\alpha_{plat}=23\%$ là chi phí chiếm tỷ trọng lớn nhất và tác động tương tự lên mọi định dạng. **$\%CM$ đơn lẻ không phải lý do chính DEC-082 cấm đẩy mạnh giao hàng ở lẩu** — lý do chính là hiệu ứng công suất ở 17.3.3 dưới đây.

#### 17.3.3. Hiệu ứng quyết định: tranh chấp công suất bếp dùng chung (DEC-085)

Giả định minh hoạ: cả 2 quán có **tổng công suất bếp cố định** 4.500 lượt/tháng (giống quy mô baseline Mục 4.4 để dễ đối chiếu).

**Quán lẩu — DEC-085 áp đầy đủ (bếp/nồi lẩu là thiết bị dùng chung, thời gian chế biến dài ~ tương đương 1 lượt bàn):** đơn giao hàng **thay thế trực tiếp** một lượt dine-in lẽ ra phục vụ được, vì cùng chiếm cùng loại tài nguyên bếp trong cùng khoảng thời gian.

| | 100% Dine-in (baseline) | Ép 40% Delivery (1.800 lượt), 60% Dine-in (2.700 lượt) |
| :--- | :--- | :--- |
| Tổng $CM$/tháng | $4.500\times147.037{,}5=\mathbf{661.668.750đ}$ | $2.700\times147.037{,}5 + 1.800\times25.356{,}9 = 397.001.250+45.642.375=\mathbf{442.643.625đ}$ |
| Thay đổi | — | $\mathbf{-219.025.125đ/tháng\ (-33{,}1\%)}$ |

**Quán ăn vặt — DEC-085 vẫn áp dụng về nguyên tắc (dùng chung 1 hàng đợi bếp), nhưng mức độ cạnh tranh thấp hơn nhiều** vì thời gian chế biến ngắn (10-20 phút so với 70-110 phút của lẩu) và dùng thiết bị ít xung đột (chiên/kiosk có biên công suất dư) — ở quy mô này, nhu cầu giao hàng tăng thêm phần lớn là **nhu cầu tăng thêm (incremental)** từ khách ở xa/không ghé quán, không giành chỗ của khách tại quán đang chờ:

| | 100% Dine-in (baseline, 4.500 lượt) | + 40% Delivery cộng thêm (1.800 lượt), giữ nguyên 4.500 Dine-in |
| :--- | :--- | :--- |
| Tổng $CM$/tháng | $4.500\times21.703{,}5=\mathbf{97.665.750đ}$ | $97.665.750 + 1.800\times8.052{,}8 = 97.665.750+14.495.022=\mathbf{112.160.772đ}$ |
| Thay đổi | — | $\mathbf{+14.495.022đ/tháng\ (+14{,}8\%)}$ |

> **Bài học trung tâm (đúng DEC-082):** cùng một tỷ trọng mục tiêu 40% giao hàng, kết quả đối lập hoàn toàn: Quán lẩu **mất 33,1% tổng $CM$ tháng** vì giao hàng cướp đúng tài nguyên bếp đắt giá nhất (dùng để phục vụ dine-in margin cao), còn Quán ăn vặt **tăng 14,8% tổng $CM$ tháng** vì giao hàng chủ yếu khai thác công suất kiosk còn dư, không đánh đổi với dine-in. Đây là lý do DEC-085 (shared kitchen queue) quan trọng hơn $\%CM$ đơn lẻ khi đánh giá chiến lược kênh theo từng `FnbFormat`. **Giả định cần nêu rõ:** mức độ "incremental vs substitutive" của cầu giao hàng theo định dạng là `[GIA DINH]` hành vi khách hàng, không phải tham số vận hành đo được trực tiếp — BA/Tech Lead nên thiết kế `kitchenCapacityContention` như một hệ số theo `FnbFormat` (cao cho lẩu, thấp cho ăn vặt/cà phê) gắn với hàng đợi bếp dùng chung, không mặc định "mọi đơn giao hàng đều cướp chỗ dine-in như nhau".

### 17.4. Cảnh báo lỗ hổng kinh tế (Exploit) mới liên quan Giao hàng

Bổ sung vào danh sách Mục 9 (nhóm 9.1, kế thừa đơn-người-chơi):

| # | Exploit | Cơ chế chặn |
| :-- | :--- | :--- |
| E-28 | "Miễn phí ship" ($\sigma_{merchant}=100\%$) dùng liên tục không giới hạn để hút khách/đẩy $B_j$, trong khi $CM_{delivery}$ thực tế đã âm hoặc cận 0 (đặc biệt format `deliverySuitability` Thấp như lẩu) — người chơi chỉ nhìn số lượt đơn/review tăng mà không đối chiếu $CM_{delivery}$ | $CM_{delivery}<0$ (hoặc $CM_{delivery}^{eff}<0$ sau huỷ đơn) kéo dài $>N$ ngày phải trả về cùng cảnh báo bắt buộc như E-01; HUD phải hiển thị $CM_{delivery}$ tách riêng khỏi $CM_{dinein}$ (không gộp, theo DEC-084), không để `σ_merchant=100%` ẩn trong "chi phí marketing" gộp |
| E-29 | Ép toàn bộ đơn qua nền tảng giao hàng có phí nền tảng $\alpha_{plat}$ thấp nhất trong các "Nhà cung cấp mock" (DEC-086), bất kể SLA/mức hài lòng khách của nền tảng đó thấp hơn — tối ưu một biến (chi phí) mà bỏ qua biến khác (chất lượng dịch vụ, $r_{cancel,del}$) | Mỗi nền tảng mock có cặp tham số ràng buộc cùng nhau (commission thấp ⇒ SLA/tốc độ giao kém hơn, $r_{cancel,del}$ cao hơn theo thiết kế nền tảng, không cấu hình tách rời được); $r_{cancel,del}$ cao vẫn kéo $CM_{delivery}^{eff}$ xuống theo đúng công thức 17.2, tự triệt tiêu lợi ích chọn phí thấp nếu chất lượng kém |

### 17.5. Xác nhận DEC-087 — Không thay đổi số nền 4 Kịch bản đã kiểm toán

**Xác nhận dứt điểm:** toàn bộ tham số và công thức mới ở Mục 17 (17.1-17.4) **không áp dụng hồi tố** lên 4 Kịch bản đã kiểm chứng số liệu ở Mục 7 (`kich_ban_game.md` Phần 6). Theo DEC-087, 4 kịch bản đó coi như `FnbFormat = Khác/Tự do`: $c_{pack,ch}$, $\alpha_{plat}$ (ngoài $\alpha_{app}$ gốc đã dùng), $Fee_{ship}$, $r_{cancel,del}$ đều **không được bật** cho các kịch bản này — số liệu P&L/CF/BS ở Mục 7 giữ nguyên nguyên trạng. `FnbFormat` và `OrderChannel` chỉ áp dụng cho công ty **mới thành lập sau khi tính năng này triển khai** (hoặc công ty chủ động chọn migrate, nếu BA thiết kế luồng đó ở Phase sau) — không tự động gán ngược cho dữ liệu đã tồn tại.

> **Yêu cầu gửi Tech Lead (bổ sung Mục 12):** kiến trúc HUD/read-model phải nhận diện `BusinessModel` của công ty hiện tại trước khi build payload KPI — bảng trên là nguồn sự thật (source of truth) cho bộ KPI + ngưỡng màu theo từng nhóm, không hard-code 1 bộ ngưỡng chung. Khi Retail/E-commerce (cùng nhóm Margin-based với F&B) được xây ở M7/M9, dùng nguyên ngưỡng Margin-based ở bảng trên, chỉ đổi số liệu $BEP$/$CM\%$ theo tham số ngành tương ứng (16.1).

### 17.6. `KitchenCapacityContention` — công thức & tham số theo từng `FnbFormat` (DEC-091, Vòng 1I)

> **Bối cảnh:** `00_ban_phac_thao_tong_hop.md` Mục 7#6 ghi nhận việc treo: Mục 17.3.3 (Vòng 1G) **mô tả đúng hiện tượng** (lẩu mất 33,1%/tháng, ăn vặt tăng 14,8%/tháng, nguyên nhân là tranh chấp công suất bếp chứ không phải $\%CM$ đơn lẻ) nhưng **chưa cho công thức/tham số lập trình được** — demo chỉ gắn cứng 1 dòng cảnh báo text. Playtester xác nhận cách này không tạo ra bài học "tự ngộ ra từ số liệu". Mục này sửa đúng lỗ hổng đó: công thức đủ để Tech Lead viết `KitchenQueue.Enqueue`/`DequeueNext` (`04_technical_architecture_spec.md` §18.3) thật, **tái dùng nguyên hàng đợi Sakasegawa đã có ở Mục 3.2 và công thức balking đã có ở Mục 3.4** — không phát minh cơ chế hàng đợi song song mới.

#### 17.6.1. Nguyên lý: `θ` (chiếm dụng) khác `U_base` (độ dư công suất) — hai biến độc lập, không gộp làm một

Hiện tượng "lẩu mất, ăn vặt được" ở 17.3.3 đến từ **2 tham số độc lập**, không phải 1:

1. **$\theta_{f,ch}$ (KitchenCapacityContention — hệ số chiếm dụng mỗi đơn):** 1 đơn kênh $ch$ của định dạng $f$ chiếm dụng bao nhiêu phần "suất bếp" so với 1 đơn dine-in (**định nghĩa $\theta_{f,dinein}=1{,}0$ làm đơn vị gốc**, không đổi theo định dạng). Đây là trả lời trực tiếp cho yêu cầu #1 của nhiệm vụ này.
2. **$U_{base,f}$ (Độ dư công suất bếp ở trạng thái vận hành gốc):** bếp định dạng $f$ đang chạy ở bao nhiêu % công suất tối đa khi 100% đơn là dine-in. Nếu $U_{base,f}\approx100\%$ (lẩu — nồi/bếp từ, thời gian chế biến dài, gắn thiết bị suốt bữa), **không còn khe hở** nào để hấp thụ đơn giao hàng thêm vào — mọi đơn giao hàng *thay thế trực tiếp* một đơn dine-in (substitutive). Nếu $U_{base,f}$ thấp (ăn vặt — kiosk/chảo chiên, thời gian chế biến ngắn), đơn giao hàng phần lớn là *cộng thêm (incremental)* vào phần công suất còn trống, không giành chỗ dine-in.

$\theta$ trả lời "1 đơn giao hàng nặng cỡ nào", $U_{base}$ trả lời "bếp còn chỗ hay không" — **cả hai cùng quyết định** liệu tăng % giao hàng có gây mất $CM$ hay không, đúng như câu kết luận đã tự ghi ở 17.3.3 ("mấu chốt là tranh chấp công suất bếp, không phải $\%CM$ đơn lẻ").

#### 17.6.2. Bảng tham số chốt theo từng `FnbFormat` (trả lời yêu cầu #1)

$t_{prep,f,dinein}$ = thời gian bếp bị chiếm dụng thực tế để hoàn tất 1 đơn dine-in (khác $t_{dwell}$ ở 17.1 với lẩu — xem lý do cột cuối). `[GIA DINH]`, Economist chịu trách nhiệm số, BA/Vận hành xác thực lại khi có playtest.

| `FnbFormat` | $t_{prep,f,dinein}$ (phút) | $\theta_{f,dinein}$ | $\theta_{f,takeaway}$ | $\theta_{f,delivery}$ | $U_{base,f}$ (độ dư công suất gốc) | Lý do |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| **Quán lẩu** | $90$ (= $t_{dwell}$ ở 17.1) | $1{,}00$ | $1{,}00$ | **$1{,}00$** | **$100\%$** | Nồi/bếp từ + sơ chế tách riêng nước lèo-thịt-rau là **thiết bị+công sức dùng chung** suốt cả bữa, không giảm đi khi mang đi/giao hàng (đóng hộp chỉ cộng thêm bao bì, không bớt thời gian bếp) — đây là định dạng duy nhất $\theta_{delivery}=\theta_{dinein}$ tuyệt đối; đồng thời bếp lẩu vốn đã chạy sát trần công suất ở vận hành thông thường (thiết bị gas/từ giới hạn số bếp cùng lúc) |
| **Quán nước/Cà phê** | $2{,}5$ (≈ $t_s=1{,}8$–$t_s^{hi}=1{,}0$ + $t_c=0{,}55$, Mục 1.4) | $1{,}00$ | $0{,}95$ | $0{,}95$ | $55\%$ | Pha chế không đổi theo kênh (cùng máy/barista), chỉ bớt rất nhẹ công đoạn bưng ra bàn; nhưng peak concentration thấp (30–40% DT dồn, 17.1) ⇒ nhiều giờ bếp/quầy rảnh, dư địa hấp thụ đơn thêm khá lớn |
| **Quán ăn vặt** | $15$ (= $t_{dwell}$ chốt ở 17.1, DEC-089) | $1{,}00$ | $0{,}90$ | **$0{,}30$** | **$65\%$** | Thời gian chế biến ngắn (chiên/nướng theo mẻ), 1 basket giao hàng gộp 2–3 món **cùng 1 mẻ chiên** nên chi phí bếp biên/đơn giao hàng thấp hơn hẳn 1 đơn dine-in riêng lẻ; thiết bị (chảo/kiosk) vốn có biên dư lớn |
| **Quán cơm** | $25$ (điểm giữa $20$–$35$ chốt ở 17.1) | $1{,}00$ | $0{,}90$ | $0{,}85$ | $70\%$ | Định suất cơm chuẩn bị gần như giống hệt dù ăn tại chỗ hay mang đi (chỉ khác hộp/khay); nhưng giờ trưa cực hẹp (60–75% DT trong 60-90 phút, 17.1) khiến bếp khá sát trần đúng khung giờ đó dù trung bình ngày còn dư |
| **Phở văn phòng** | $18$ (≈ điểm giữa $15$–$25$ chốt ở 17.1) | $1{,}00$ | $0{,}88$ | $0{,}80$ | **$80\%$** | Bánh phở trụng + chan nước lèo là thao tác nhanh, giao hàng tách bánh/nước riêng còn nhanh hơn dọn tô tại bàn; nhưng peak concentration **cao nhất trong 6 định dạng** (70–85% DT dồn 2 khung giờ hẹp, 17.1) ⇒ bếp gần như luôn sát trần đúng lúc khách đông nhất, rủi ro vượt công suất cao nhất |
| `Khác/Tự do` (Freeform) | — (N/A) | — | — | — | — | **Không áp dụng cơ chế này** (tương tự lý do `PeakConcentrationBps=0` ở 17.1): baseline gốc (DEC-087) chưa từng mô phỏng tranh chấp bếp theo kênh — tiếp tục dùng nguyên hàng đợi Sakasegawa 1-kênh (Mục 3.2) không tách `OrderChannel`, không hồi tố. Tech Lead: nhánh `if FnbFormat == Freeform` bỏ qua toàn bộ 17.6, không gán `θ=1` mặc định (khác với cách xử lý `PeakConcentrationBps`, vì gán `θ=1` ngầm vẫn kích hoạt nhánh tách kênh không cần thiết) |

#### 17.6.3. Công thức `CapacityMax`/`CapacityDemand`/`Utilization` (trả lời yêu cầu #2)

**Công thức tổng quát (khi có số liệu thiết bị/ca làm việc thật):**

$$CapacityMax_f\ (\text{lượt-tương đương dine-in/tháng}) = c_{kitchen,f} \times \frac{OpenMinutesPerMonth_f}{t_{prep,f,dinein}}$$

trong đó $c_{kitchen,f}$ = số "suất bếp" đồng thời (= `CAPACITY_UNIT.capacity_qty`, `unit_kind=KitchenStation`, hàm của thiết bị + nhân viên bếp đang ca, §18.3), $OpenMinutesPerMonth_f$ = giờ mở cửa/tháng quy ra phút. Đây là công thức Tech Lead dùng khi `Store` đã có dữ liệu `CAPACITY_UNIT`/`StaffSchedulingSystem` thật.

**Công thức rút gọn dùng cho hiệu chỉnh/kiểm chứng tay (khi chỉ có 1 kịch bản baseline, như Mục 17.3):** `[GIA DINH]`

$$CapacityMax_f = \frac{BaselineDineInOrders_f}{U_{base,f}}$$

Với $BaselineDineInOrders=4.500$ lượt/tháng (dùng lại đúng quy mô Mục 4.4 để đối chiếu 17.3): $CapacityMax_{lau}=4.500/1{,}00=\mathbf{4.500}$; $CapacityMax_{anvat}=4.500/0{,}65\approx\mathbf{6.923}$ lượt-tương đương/tháng.

**Công thức chiếm dụng mỗi đơn (dùng trực tiếp trong `PrepTicket`):**

$$PrepTicket.EstimatedPrepTicks = \text{round}(t_{prep,f,dinein}\times\theta_{f,ch})$$

**Tổng nhu cầu công suất & tỷ lệ sử dụng:**

$$CapacityDemand_f = N_{dinein}\times\theta_{f,dinein} + N_{takeaway}\times\theta_{f,takeaway} + N_{delivery}\times\theta_{f,delivery}$$

$$Utilization_f\ (\rho_f) = \frac{CapacityDemand_f}{CapacityMax_f}, \qquad \Omega_f = \max\left(0,\ \rho_f - 1\right)\ \text{(tỷ lệ vượt công suất)}$$

**Nối vào hàng đợi đã có (Mục 3.2):** khi mô phỏng theo tick, $\rho_f$ ở trên **chính là** $\rho=a/c$ của công thức Sakasegawa đã có — chỉ cần đổi $a=\lambda_{shop}$ (lưu lượng khách riêng quán) thành $a_{kitchen}=$ lưu lượng vào bếp quy đổi theo $\theta$ (đơn vị đơn-dine-in-tương đương/phút), $c=c_{kitchen,f}$, $\mu_{server}=1/t_{prep,f,dinein}$. Tech Lead **tái dùng đúng hàm `Wq` đã viết cho `QueueServiceSystem`** (M-10) — **bản đã sửa ở 3.2 (v0.10.4): số mũ $\sqrt{2(c+1)}-1$**; nếu hàm đã viết dùng số mũ $\sqrt{2(c+1)}$ thì sai thừa số $\rho$ và phải sửa —, chỉ đổi nguồn `PrepTicket` từ "chỉ dine-in" thành "mọi kênh, nhân $\theta$" — đúng tinh thần comment đã có sẵn trong code §18.3 ("mo rong... khong viet lai station Prep").

#### 17.6.4. Hệ quả khi vượt công suất — SLA-miss/balking gây mất doanh thu thật (trả lời yêu cầu #3)

Khi $\Omega_f=0$ ($\rho_f\le1$): không có hệ quả mới ngoài $Wq$ nền đã tính ở baseline — tất cả đơn được phục vụ trong hạn.

Khi $\Omega_f>0$: kitchen không thể phục vụ hết `CapacityDemand` mong muốn trong tháng/ca đó. Phân bổ phần **không phục vụ được** theo đúng `KitchenPriorityPolicy` đã code (§18.3):

$$ExcessSlots_f = CapacityDemand_f - CapacityMax_f \quad(\text{đơn vị: lượt-tương đương dine-in})$$

- **`DineInPriority`** (mặc định khuyến nghị cho F&B có dine-in làm trụ, ví dụ lẩu/cơm/phở): dine-in được phục vụ **trước**, phần thiếu hụt dồn hết vào delivery/takeaway theo thứ tự `EarliestDeadlineFirst` phụ trong nhóm còn lại:
$$N_{delivery,miss} = \min\Big(N_{delivery},\ \frac{ExcessSlots_f + \max(0,\ N_{takeaway}\times\theta_{f,takeaway}-\text{phần dư sau dine-in})}{\theta_{f,delivery}}\Big)$$
  (rút gọn cho trường hợp không có takeaway, như ví dụ 17.3: $N_{delivery,miss}=\min(N_{delivery},\ ExcessSlots_f/\theta_{f,delivery})$)
- **`Fifo`/`EarliestDeadlineFirst`**: phần dư chia theo tỷ trọng đóng góp vào `CapacityDemand` của từng kênh — $N_{ch,miss}=N_{ch}\times\frac{ExcessSlots_f}{CapacityDemand_f}$ cho mọi $ch$ (kể cả dine-in, vì không ưu tiên kênh nào).

**Hệ quả tiền tệ — phân biệt rõ 2 loại mất doanh thu, không gộp làm một (quan trọng cho `LedgerSystem` sau này):**

1. **Đơn delivery bị "miss" do vượt công suất, bị `App tự huỷ đơn` theo ngưỡng $T_{cancel}$ đã có (Mục 1.4) *trước khi* bếp kịp bắt đầu chế biến** (vé `PrepTicket` còn nằm trong `_pending`, chưa `DequeueNext`): **không** tốn $c_{ing}$/$c_{pack}$ (chưa chế biến) — đây là **mất doanh thu cơ hội thuần (pure opportunity loss)**, khác hẳn công thức huỷ-sau-khi-đã-chuẩn-bị $r_{cancel,del}$ ở 17.2 (vốn **đã** tốn nguyên liệu+bao bì):
$$CMLoss_{capacity,delivery} = N_{delivery,miss}\times CM_{delivery}\ (\text{không trừ thêm } c_{ing}+c_{pack}, \text{vì chưa phát sinh})$$

> **Chốt dứt điểm (DEC-091 bổ sung, v0.9.3):** $CM_{delivery}$ ở công thức trên **luôn là bản thường** (công thức 17.2, chưa trừ $r_{cancel,del}$) — **không** được thay bằng $CM_{delivery}^{eff}$ (17.2, đã chiết khấu theo $r_{cancel,del}$). Lý do: $r_{cancel,del}$ định lượng xác suất huỷ **sau khi đã chế biến xong** (đã tốn $c_{ing}+c_{pack}$, cần chiết khấu kỳ vọng vì phần lớn đơn vẫn giao thành công); đơn `CapacityOverflow` ở đây **chưa từng được làm**, nên áp thêm hệ số hao phí của một rủi ro ("huỷ sau chế biến") chưa hề có cơ hội xảy ra là tự mâu thuẫn định nghĩa và làm giảm ảo số lỗ thật (double-discount 2 cơ chế tổn thất độc lập vào cùng 1 đơn). Ví dụ số ở 17.6.5 đã sửa lại cho khớp quy tắc này.
2. **Đơn dine-in bị đẩy vào `Pr(balk)`** khi hàng đợi bếp kéo dài làm $L_{queue}$ (số khách thấy đang chờ) vượt $L_{tol}$ — **tái dùng nguyên văn công thức đã có ở Mục 3.4**, không đổi:
$$Pr(\text{balk}) = \text{clamp}\Big(\theta_{balk}\times\max\big(0,\ \tfrac{L_{queue}-L_{tol}}{L_{tol}}\big),\ 0,\ 1\Big),\qquad CMLoss_{capacity,dinein}=N_{dinein,balk}\times CM_{dinein}$$

> **Lưu ý đặt tên tránh nhầm lẫn:** $\theta_{balk}$ (Mục 1.4, hệ số balking $[0{,}05;0{,}60]$) và $\theta_{f,ch}$ (KitchenCapacityContention, mục này) dùng cùng ký hiệu $\theta$ ở 2 tài liệu khác mục đích — Tech Lead đặt tên biến code phân biệt rõ (`kitchenCapacityContention` vs `balkingCoefficient`), không dùng chung 1 hằng số.

#### 17.6.5. Kiểm chứng lại với đúng input Mục 17.3 — DEC-091 (trả lời yêu cầu #4)

**Quán lẩu (40% giao hàng, tổng giữ nguyên 4.500 lượt/tháng — đúng input/giả định 17.3.3):** $N_{dinein}=2.700$, $N_{delivery}=1.800$.

$$CapacityDemand_{lau} = 2.700\times1{,}00 + 1.800\times1{,}00 = 4.500 = CapacityMax_{lau}\ (\rho=100\%,\ \Omega=0)$$

$\Omega=0$ ⇒ **không có hệ quả vượt công suất mới** ⇒ công thức 17.6 tái lập **đúng nguyên văn** phép tính đã có ở 17.3.3: tổng $CM$/tháng $=442.643.625đ$, thay đổi $\mathbf{-219.025.125đ\ (-33{,}1\%)}$ — **khớp tuyệt đối, không lệch 1đ**, vì $\theta_{lau,delivery}=1{,}00$ và $U_{base,lau}=100\%$ chính là 2 con số *được hiệu chỉnh ngược (calibrate)* để tái lập đúng giả định nền "giao hàng thay thế trực tiếp dine-in" mà 17.3.3 đã mô tả bằng lời — không phải trùng hợp.

**Quán ăn vặt (40% giao hàng cộng thêm, giữ nguyên 4.500 dine-in — đúng input/giả định 17.3.3):** $N_{dinein}=4.500$, $N_{delivery}=1.800$.

$$CapacityDemand_{anvat} = 4.500\times1{,}00 + 1.800\times0{,}30 = 5.040,\qquad CapacityMax_{anvat}\approx6.923$$
$$\rho_{anvat} = 5.040/6.923 \approx 72{,}8\%\ (\Omega=0)$$

$\Omega=0$ ⇒ tái lập **đúng nguyên văn** 17.3.3: tổng $CM$/tháng $=112.160.772đ$, thay đổi $\mathbf{+14.495.022đ\ (+14{,}8\%)}$ — khớp tuyệt đối.

**Kết luận kiểm chứng:** công thức mới ở 17.6 **không thay số** của 2 kịch bản gốc 17.3 — vì cả 2 kịch bản đó nằm trong vùng $\Omega=0$ (chưa chạm trần công suất), nhánh "hệ quả vượt công suất" (17.6.4) chưa kích hoạt. Đây **không phải** trùng hợp may mắn: $\theta$ và $U_{base}$ ở 17.6.2 được chốt **có chủ đích** sao cho khớp lại đúng câu chuyện định tính "substitutive vs incremental" mà 17.3.3 đã tự rút ra bằng lời, nay biểu diễn bằng 2 tham số định lượng tường minh thay vì để "lửng lơ" trong văn bản diễn giải.

**Ví dụ mở rộng — kích hoạt nhánh vượt công suất thật (test case mới cho Tech Lead, không có trong 17.3 gốc):** Lẩu mở thêm kênh giao hàng nhưng **không** giảm dine-in (khách quen vẫn đến đều, chủ quán chỉ "mở thêm" giao hàng mà không chủ động hạn chế dine-in — tình huống thực tế dễ gặp hơn kịch bản "ép tỷ trọng cố định" của 17.3): $N_{dinein}=4.500$ (giữ nguyên), $N_{delivery}=1.800$ (cộng thêm, không phải thay thế).

$$CapacityDemand_{lau,mo-rong} = 4.500\times1{,}00+1.800\times1{,}00=6.300,\qquad CapacityMax_{lau}=4.500$$
$$\rho=6.300/4.500=140\%\ \Rightarrow\ \Omega=0{,}40\ (\text{vượt }40\%)$$

Với `KitchenPriorityPolicy.DineInPriority` (khuyến nghị mặc định cho lẩu): dine-in chiếm đủ $4.500\times1{,}00=4.500=CapacityMax$ slot, **không còn khe hở nào** cho delivery ⇒ $N_{delivery,miss}=\min(1.800,\ (6.300-4.500)/1{,}00)=1.800$ — **toàn bộ 1.800 đơn giao hàng bị miss/huỷ bởi $T_{cancel}$ trước khi bếp kịp chế biến**:

$$CMLoss_{capacity,delivery} = 1.800\times CM_{delivery,lau} = 1.800\times51.537{,}5đ = \mathbf{92.767.500đ/tháng\ \text{doanh thu cơ hội mất trắng}}$$

(dùng $CM_{delivery}$ **thường** của Quán lẩu đã tính ở 17.2 ví dụ số = $51.537,5đ$ — **không** dùng $CM_{delivery}^{eff}=25.356,9đ$, vì đơn `CapacityOverflow` chưa hề tốn $c_{ing}+c_{pack}$ nên không có lý do chiết khấu theo $r_{cancel,del}$, xem khung chốt dứt điểm ở 17.6.4.)

— đúng bằng phần $CM$ mà kịch bản "cộng thêm" lẽ ra thu được (vì không hề thu được gì, 100% miss), cho thấy trực quan: nếu chủ quán lẩu mở giao hàng mà **không** đồng thời đầu tư "Khu bếp giao hàng riêng" (nâng cấp §18.3) hoặc chủ động hạ tỷ trọng dine-in, toàn bộ khách giao hàng mới **không tạo thêm một đồng $CM$ nào**, chỉ tốn công sức vận hành — một bài học khác, bổ sung (không thay thế) bài học "-33,1%" đã có ở 17.3, và là ví dụ Tech Lead nên dùng làm unit test cho nhánh $\Omega>0$ của `KitchenQueue`.

**Yêu cầu gửi Tech Lead (bổ sung Mục 12, §18.3):** (1) `PrepTicket.EstimatedPrepTicks` phải nhân `θ_{f,ch}` đọc từ `FnbFormatProfile` mới (thêm bảng tham số 17.6.2 vào cùng chỗ đã lưu `FnbFormatProfile` ở 17.1, không tạo bảng rời); (2) `Freeform` phải có nhánh rẽ bỏ qua hoàn toàn cơ chế 17.6 (không tách kênh trong hàng đợi bếp), giữ đúng DEC-087; (3) sự kiện `DeliverySlaMissed` (đã có, §18.3) cần phân biệt 2 nguyên nhân trong payload — `CapacityOverflow` (vé chưa kịp `DequeueNext`, không tốn COGS) và `QualityHandling` (vé đã chế biến xong nhưng giao trễ/hỏng, dùng $r_{cancel,del}$ ở 17.2) — để `PostMortemSystem` (M-24) quy đúng nguyên nhân, tránh gộp 2 loại tổn thất có cấu trúc chi phí khác nhau vào 1 con số.

---

## 18. "PHỐ SỐNG ĐỘNG" — NHU CẦU SINH TỪ MÔ PHỎNG KHÁCH (Vòng 1K — tích hợp Scope Change Brief #09, DEC-103..109)

> **Số DEC theo `06_doi_chieu_pho_song_dong.md` §1** (DEC-110..114 và DEC-120..122 của Economist giữ nguyên; **DEC-168..172 là của Economist ở §18.11** (đổi từ 123..127, v0.10.6); DEC-123 là của Giảng viên; DEC-130..142 là của Tech Lead; DEC-143..150, 178..180 của BA). Mã sự cố theo `06` §2 (INC-01..09). Mục **18.8** (v0.10.2) trả lời các việc của Economist ở `06` §6.1 (E-1..E-12).

### 18.0. Nguyên tắc, phạm vi, và các DEC của Mục này

**Thay đổi triết lý, không đổi kinh tế học:** trước Mục 18, nhu cầu là số tổng hợp $\lambda(t)$ (2.3) → thị phần MNL (2.7) → hàng đợi trung bình (3.2). Từ Mục 18, nhu cầu là **dòng khách rời rạc** (mỗi khách = 1 `CustomerAgent` với chuỗi sự kiện có nhãn tick, DEC-103), nhưng mọi *kỳ vọng* phải hội tụ về công thức tổng hợp đã có — công thức đó **trở thành oracle** (Mục 18.5), không bị xóa.

**Hai làm rõ tham chiếu (C-56):** (i) $\theta_{balk}$, $L_{tol}$ nằm ở **Mục 3.3** (và bảng 1.4), không phải 3.4; (ii) $\mu_{pay}$ ở 1.5 là **tỷ lệ phí MDR (bp)** — không phải tốc độ phục vụ. Thời gian thanh toán dùng $t_{pay}$ (18.3.3).

**Phạm vi MVP (DEC-109):** 1 phố × 1–3 quán người chơi + quán NPC; 1 tick = 1 phút game (DEC-056/108). **v0.10.2 (06 §4, DEC-146/148):** "≤ 60 agent" là **mục tiêu nội dung/kịch bản kiểm thử**, KHÔNG phải trần Sim (trần Sim do Tech Lead: 128/96 ở VS1–VS2, 256/192 từ VS3; trần vẽ 30→60→100 có điều kiện — không bao giờ cắt intent agent, T0). $n_{street}$ = số quán **mô phỏng** (có `Company` + engine; VS1 = 1, VS3 = 3, trần MVP 4); quán chỉ ambient không tính. $\ell_{seg}=200$ m là **đoạn phố mô phỏng**; cửa sổ trình diễn 60 m của Designer nằm giữa đoạn (agent ngoài cửa sổ vẫn là agent đầy đủ, không vẽ).

| DEC | Quyết định (Economist) | Mục |
| :--- | :--- | :--- |
| DEC-110 | **Bảo toàn ý định (intent conservation):** chỉ "khách có ý định" (intent agent) được tính vào nhu cầu; khách nền (cosmetic) chỉ để trình diễn, **bị cấm** chạm Ledger/KPI/MNL. Tốc độ sinh intent $=T_{day}\,\varphi\,h\,d\,s\,\omega$ — đúng bằng nhu cầu ngày của Mục 2, chỉ chia nhỏ theo tick | 18.1 |
| DEC-111 | Quyết định vào quán = **MNL 2.7 mở rộng** thêm 3 số hạng ($Fit$, $Rep$, đông-nhìn-thấy) với giá trị trung tính $=0$ để thoái hóa về 2.7 (oracle) | 18.2 |
| DEC-112 | Doanh thu/giá vốn của 1 khách ghi sổ **một lần, tại sự kiện `PaymentCompleted`**, qua **đúng** `LedgerSystem.PostFnbSale`; tổn thất khác dùng bút toán trên tài khoản đã có. **Không thêm `AccountCode` nào** | 18.3 |
| DEC-113 | Danh mục sự cố `INC-01..09` theo `06_doi_chieu_pho_song_dong.md` §2 (INC-09 `enabled=false`, ngoài MVP); mỗi sự cố có xác suất theo trạng thái, hệ quả đo được và tài khoản Ledger (DEC-106: không sự cố "trang trí") | 18.4 |
| DEC-114 | Cách thực thi DEC-105: **thang oracle 3 tầng** (đồng nhất thức kế toán — kỳ vọng — bất đẳng thức) + `HourlyKitchenOracle`; công thức tháng 17.6 giữ làm oracle tải-phẳng và cận trên | 18.5 |

---

### 18.1. Mô hình sinh khách (Customer Generation)

#### 18.1.1. Từ mật độ thật (§15.4) đến số intent/ngày của 1 phố

Chuỗi quy đổi (mọi bước đều có tham số và ví dụ số):

$$\underbrace{P}_{\text{§15.4}}\ \xrightarrow{\ \times\rho\ }\ T_{day}=P\rho\ \xrightarrow{\ \times\varphi_{street}\ }\ I_{street,day}=T_{day}\,\varphi_{street},\qquad \varphi_{street}=\frac{n_{street}}{N_{region}+1}$$

- $n_{street}$ = số quán F&B **mô phỏng** trên đoạn phố (bảng dưới dùng **4** làm *ví dụ*; cấu hình thật: VS1 = 1, VS3 = 3, trần MVP 4 — `06` §4.4; $\varphi$ luôn tính lại theo cấu hình thật); $N_{region}$ = tổng số quán F&B trong vùng hấp dẫn $R_{walk}$ (1.3). Giả định: nhu cầu của vùng phân bổ theo **số quán** (F&B tụ cụm theo phố) `[GIA DINH]`, khoảng tin cậy $\varphi\pm30\%$.
- $\varphi_{street}$ là **tỷ lệ chia** của $T_{day}$, nên $\sum_{\text{phố}}I_{street,day}=T_{day}$ — không tạo cầu mới (DEC-110).

| Địa phương (§15.4) | $P$ (800 m) | $T_{day}=P\cdot9\%$ | $N_{region}$ `[GIA DINH]` | $\varphi$ ($n_{street}=4$) | $I_{street,day}$ (intent/ngày) |
| :--- | :--- | :--- | :--- | :--- | :--- |
| Khu ĐH (mặc định 1.3) | 20.000 | 1.800 | 8 | $4/9=0{,}444$ | **800** |
| TP.HCM — Quận 1 | 22.000 | 1.980 | 12 | $4/13=0{,}308$ | **609** |
| Hà Nội — Hoàn Kiếm | 64.000 | 5.760 | 25 | $4/26=0{,}154$ | **886** |
| Bắc Kinh — Chaoyang CBD | 37.000 | 3.330 | 14 | $4/15=0{,}267$ | **888** |

> **Đọc bảng (bài học, không phải lỗi):** mật độ cao kéo $T_{day}$ lên nhưng cũng kéo $N_{region}$ lên (cạnh tranh dày) nên lưu lượng *mỗi phố* chỉ ở dải 600–890 intent/ngày; khác biệt thật giữa khu đắt/rẻ nằm ở **tiền thuê** ($r_{m2}$ Hoàn Kiếm $4{,}37$ triệu₫/m² so với $0{,}53$ triệu₫/m² khu ĐH) — đúng cơ chế "mặt bằng đắt ăn hết biên lợi nhuận" mà Mục 15 muốn dạy. $N_{region}$ là `[GIA DINH]` (không có số liệu số quán F&B/vùng); BA/vận hành xác thực khi có dữ liệu điểm bán.

#### 18.1.2. Tốc độ sinh theo giờ → mỗi tick (dùng $h(\text{hour})$ của 2.3)

$$\lambda_{street}(t)=I_{street,day}\cdot h(\text{giờ}(t))\cdot d\cdot s\cdot\omega_{walk}\qquad[\text{intent/giờ}],\qquad \Lambda_{tick}(t)=\lambda_{street}(t)/60$$

- $h$: **hằng số theo từng giờ** (piecewise-constant, đúng bảng ppm 2.3, $\sum h=1$ tuyệt đối). Không nội suy tuyến tính giữa các giờ ở Sim Core (nội suy làm $\sum h\neq1$ và phá oracle); làm mượt chỉ ở client nếu cần.
- Chỉ phần **đi bộ** của intent xuất hiện trên phố: $\Lambda^{walk}_{tick}=s_{walk}\cdot\Lambda_{tick}$, với $s_{walk}=(52+18)/(52+18+26)=0{,}729$ (dine-in+takeaway, **bỏ kênh trực tiếp 4%** vì MVP chưa mô phỏng — 2.12, đã chuẩn hóa lại); phần $s_{del}=0{,}271$ sinh **đơn App ngoài phố** (18.3.6). Thời tiết dùng $\omega_{walk}$ cho khách đi bộ, $\omega_{app}^{eff}$ cho đơn App (2.6).
- Số intent sinh ở tick $t$: **Chế độ S (ngẫu nhiên)** $\sim\text{Poisson}(\Lambda^{walk}_{tick})$; **Chế độ D (xác định, cho oracle test)** dùng *error-diffusion*: $A\leftarrow A+\Lambda^{walk}_{tick}$; sinh $\lfloor A\rfloor$ khách; $A\leftarrow A-\lfloor A\rfloor$ — tổng ngày lệch kỳ vọng $<1$ khách.
- Mọi quyết định ngẫu nhiên dùng seed $=\text{hash}(\text{world\_seed},\text{shop},\text{tick},\text{customerSeq},\text{purpose})$ (D-06: tái lập, replay đúng).

**Ví dụ số (Khu ĐH, thứ Tư $d=0{,}98$, $s=1$, nắng $\omega=1$, 16:00, $\varphi=0{,}444$):**

$$I_{street,day}=800;\quad \lambda_{street}(16{:}00)=800\times0{,}095\times0{,}98=74{,}48\ \text{intent/giờ}\Rightarrow \Lambda_{tick}=1{,}241$$
$$\Lambda^{walk}_{tick}=1{,}241\times0{,}729=0{,}905\ \text{khách đi bộ có ý định/phút};\qquad \text{quán ta: }0{,}905\times\Pr_{MNL}(23{,}7\%)=0{,}2145\ \text{khách vào/phút}$$
$$\text{đơn App quán ta}=1{,}241\times0{,}271\times0{,}237=0{,}0797/\text{phút};\quad \text{tổng }\lambda_{shop}=0{,}2942\text{/phút}=1{,}241\times0{,}237\ \checkmark$$

(khớp công thức ngày của 3.2: $\lambda_{shop}=\lambda\cdot\Pr(j)$, chỉ thay $\lambda$ toàn khu bằng $\lambda\cdot\varphi$.)

#### 18.1.3. Từ lưu lượng người đi đường sang xác suất vào quán

Người đi đường ($F_{ped}$) = khách có ý định + khách "đi ngang không mua". Quy đổi:

$$F_{ped}(t)=\frac{\Lambda^{walk}_{tick}(t)}{\iota},\qquad \underbrace{\Pr(\text{vào quán }j\mid\text{người đi qua})}_{\text{1 người qua mặt tiền bước vào}}=\iota\times\Pr_{MNL}(j\mid C_i)\times\big(1-\Pr(balk)\big)$$

| Tham số | Ký hiệu | Mặc định | Miền | Nguồn / lý do |
| :--- | :--- | :--- | :--- | :--- |
| Tỷ lệ người đi qua có nhu cầu F&B | $\iota$ | $0{,}30$ | $[0{,}15;0{,}45]$ | `[GIA DINH]` ±50%. Kiểm chứng chéo vật lý (bắt buộc, V-18-1): thông lượng người đi bộ qua đoạn dài $\ell$ ở mật độ $n$ người đang đi, vận tốc TB $\bar v$: $F\approx n\bar v\ell/\pi$. Khu ĐH: $n=(20.000/2{,}01\ km^2)\times3\%=298\ /km^2$; $\bar v=1{,}2\,m/s=4{,}32\ km/h$; $\ell=0{,}2\ km$ ⇒ $F\approx82$ người/giờ; mô hình cho $F_{ped}=583/0{,}30=1.944$/ngày $\approx121$/giờ (16 giờ hoạt động) — lệch $\times1{,}5$, trong dải ±50% ⇒ chấp nhận. $f_{walk}=3\%$, $\bar v=1{,}2$ m/s là `[GIA DINH]` |
| Độ dài đoạn phố mô phỏng | $\ell_{seg}$ | 200 m | $[100;400]$ | `[GIA DINH]` — khớp cảnh MVP (DEC-107); thời gian đi hết đoạn $=200/1{,}2/60\approx2{,}8$ tick |
| Hệ số mật độ hình ảnh | $\nu_{vis}$ | 1,0 | $[1;3]$ | **Chỉ trình diễn**: số khách nền $=(\nu_{vis}\,F_{ped}-\Lambda^{walk}_{tick})$ — không ý định, không vào MNL, không Ledger (DEC-110). Bị chặn bởi trần 60 agent (DEC-109) |

**Ví dụ (16:00, quán ta):** $\Pr(\text{vào}\mid\text{qua})=0{,}30\times0{,}237\times1=7{,}1\%$ khi hàng chưa dài; nếu $L_{queue}=7>L_{tol}=4$, $\theta_{balk}=0{,}20$ ⇒ $\Pr(balk)=0{,}15$ (ví dụ 3.3) ⇒ $0{,}30\times0{,}237\times0{,}85=6{,}0\%$ — **hàng dài làm mất 15% khách định vào**, đúng 3.3.

#### 18.1.4. Thuộc tính gán cho mỗi intent agent khi sinh (rút từ 2.8)

Phân khúc $seg\sim$ bảng 2.8 (42/18/22/12/6%); suy ra $\xi_i^{seg}$, các nhân $\beta$ (2.8), kiên nhẫn $T_i\sim\text{Exp}(\text{mean}=T_{pat}\times m^{seg}_{pat})$ (3.3), kênh ưa thích. **Giá trị giỏ:** $p_i=p_j\times(AOV_{seg}/43.980)\times\varepsilon_i$, $\varepsilon_i\sim\text{LogNormal}$ chuẩn hóa $\mathbb E[\varepsilon]=1$, $\sigma=0{,}20$ ⇒ $\mathbb E[p_i]=p_j$ (giá bình quân giỏ — đúng biến mà MNL và $CM_{ch}$ dùng). Số món $\sim1+\text{Poisson}(0{,}22)$ (TB 1,22 món/đơn, cảnh báo 2.8).

---

### 18.2. Quyết định vào quán (Entry Decision) — DEC-111

Khách quyết định **một lần lúc sinh** (có thông tin trước: bảng giá treo, điểm đánh giá, "giờ đông" trên bản đồ), rồi **kiểm tra lại tại cửa** bằng balking vật lý (3.3):

$$U_{ij}^{street}=\underbrace{\beta_P\frac{p_j-p_{ref,f(j)}}{p_{ref,f(j)}}+\beta_QQ_j+\beta_Dd_{ij}+\beta_BB_j+\beta_V V_j+\xi_i^{seg}}_{\text{đúng 2.7}}+\underbrace{\beta_W\hat W_j}_{\text{chờ nhìn thấy}}+\underbrace{\beta_F\,Fit_{f(j)}(\text{giờ})}_{\text{hợp giờ/định dạng}}+\underbrace{\beta_R(Rep_j-Rep_{ref})}_{\text{danh tiếng}}+\underbrace{\beta_S\,Soc_j}_{\text{đông vừa phải}}$$

$$\Pr(j\mid C_i)=\frac{e^{U_{ij}/\tau}}{e^{U_0/\tau}+\sum_{k\in C_i}e^{U_{ik}/\tau}},\qquad C_i=\{\text{quán cùng phố}\}\ (\text{MVP})$$

**(a) Giá so với giá tham chiếu khu vực.** $p_{ref,f}=Ticket_f\times(\bar p_{region}/36.000)$, với $Ticket_f$ = ticket TB chốt (bảng DEC-089, 17.1), $\bar p_{region}$ theo 15.4; `Freeform`: $p_{ref}=\bar p$ (1.3). So sánh giá **trong cùng định dạng** (đơn giản hóa `[GIA DINH]`: chuyển đổi chéo định dạng đi qua $Fit$ và $U_0$). $\beta_P$ giữ nguyên (nhân theo phân khúc 2.8): giảm giá 10% so với $p_{ref}$ $\Rightarrow +0{,}32$ hữu dụng.

**(b) Thời gian chờ ước tính nhìn thấy** (thay $\mathbb E[W_j]$ trạng thái dừng bằng ước lượng tức thời từ hàng thật):

$$\hat W_j=t_s^{eff}\Big(1+\frac{\max(0,\ N_{sys}-c+1)}{c}\Big)\quad[\text{phút}],\ N_{sys}=\text{số khách đang trong hệ thống (đang làm + chờ)}$$

($c=c_b$ hoặc $c_{kitchen}$ của quán; $\hat W=t_s^{eff}$ khi còn server rảnh). Trung bình theo thời gian $\mathbb E[\hat W]\approx\mathbb E[W_j]$ của 3.2 (khác do phi tuyến Jensen — dung sai T2/T6). *Kiểm chéo (v0.10.4):* với $c=1$, M/M/1: $\mathbb E[\hat W]=t_s(1+\mathbb E[N_{sys}])=t_s\big(1+\tfrac{\rho}{1-\rho}\big)=\tfrac{t_s}{1-\rho}$ — **bằng đúng** $W_q+t_s$ của công thức đã sửa ở 3.2 (6,25 phút ở ρ=0,6), và **lệch 24%** so với bản cũ (4,75 phút): đây là chứng cứ độc lập thứ hai rằng bản cũ sai.

**(c) Độ phù hợp `FnbFormat` × giờ** — dùng "peak concentration" (17.1) làm hồ sơ giờ riêng của định dạng:

$$h_f(hr)=\frac{pc_f}{|W_f|}\mathbb 1[hr\in W_f]+\frac{1-pc_f}{n_f}\mathbb 1[hr\in H^{open}_f\setminus W_f],\quad n_f=|H^{open}_f\setminus W_f|,\ h_f=0\ \text{ngoài }H^{open}_f\ (\text{18.7.3}),\qquad Fit_f(hr)=\text{clamp}\Big(\ln\frac{h_f(hr)}{h(hr)},\,-3{,}0,\,+2{,}0\Big)$$

| `FnbFormat` | Cửa sổ đỉnh $W_f$ `[GIA DINH]` (từ 17.1) | $pc_f$ (DEC-089) | $\|W_f\|$ |
| :--- | :--- | :--- | :--- |
| Quán lẩu | 18–21h | 60,00% | 3 h |
| Quán nước/Cà phê | 7–9h, 14–17h | 35,00% | 5 h |
| Quán ăn vặt | 14–19h | 45,00% | 5 h |
| Quán cơm | 11–13h | 67,50% | 2 h |
| Phở văn phòng | 7–8h, 11h30–13h | 77,50% | 2,5 h |
| `Freeform` | — | — | $Fit\equiv0$ (DEC-087: không áp khái niệm đỉnh theo định dạng) |

**Vì sao $\beta_F=1{,}0$ (=$\tau$), không phải số tùy ý:** khi $\beta_F/\tau=1$ trọng số $e^{Fit}=h_f/h$, nên nhu cầu quán nhận theo giờ $\propto h\cdot(h_f/h)=h_f$ — hồ sơ giờ của quán **đúng bằng** $h_f$ (đỉnh tập trung đúng $pc_f$), còn **trung bình theo ngày** của hệ số $=\sum_{hr}h\cdot(h_f/h)=1$ nên *tổng* nhu cầu ngày không đổi so với 2.7 (không hồi tố, DEC-087). Chặn $[-3;+2]$ chỉ để tránh $\ln0$ ở giờ đóng cửa mặc định (v0.10.1: phần dư $1-pc_f$ chỉ rải trên **giờ mở cửa mặc định** $H^{open}_f$ của 18.7.3, không rải lên giờ quán đóng — bản v0.10 rải trên $24-|W_f|$ giờ làm rơi nhu cầu vào giờ đóng cửa, phá bảo toàn tổng ngày). Sai khác do mẫu số MNL ($U_0$, quán khác): kiểm tra $|pc_{thực}-pc_f|\le5$ điểm % (T9). Lưu ý: $Fit$ chỉ dịch **lựa chọn**, còn *tốc độ đến* vẫn theo $h$ (18.1.2) — không đếm hai lần.

*Ví dụ:* Lẩu 19:00: $h_f=0{,}60/3=0{,}200$, $h=0{,}075\Rightarrow Fit=\ln2{,}667=+0{,}98$; Lẩu 10:00: đóng cửa mặc định (mở 11–23h) $\Rightarrow h_f=0\Rightarrow Fit=-3$; Lẩu 14:00: $h_f=0{,}40/9=0{,}0444$, $h=0{,}060\Rightarrow Fit=-0{,}30$. Phở 12:00: $h_f=0{,}775/2{,}5=0{,}310$, $h=0{,}065\Rightarrow+1{,}56$; Phở 16:00: đóng cửa mặc định (mở 06–14h) $\Rightarrow Fit=-3$ (khách không chọn phở 16h).

**(d) Thương hiệu / đánh giá.** $B_j$ (2.9, mức nhận biết) giữ nguyên trong $\beta_BB_j$. **Danh tiếng** $Rep_j\in[0;1]$ (=(sao−1)/4) là biến **mới**, tách khỏi $B_j$: $B$ = "biết đến", $Rep$ = "trải nghiệm thực tế người khác kể":
$$Rep\leftarrow Rep+\alpha_{rev}(r_i-Rep)\quad\text{mỗi đánh giá},\qquad \Pr(\text{khách để lại đánh giá})=\omega_{rev}$$
Điểm hài lòng $r_i$: nền $0{,}80$; trừ $0{,}5\cdot\max(0,w-0{,}5)$ với $w=W_{thực}/T_i$; khiếu nại chưa xử lý $\to0{,}25$; xử lý bằng đền bù $\to0{,}65$; bỏ về $\to0{,}10$ (đánh giá với xác suất $3\omega_{rev}$).

**(e) Độ đông nhìn thấy (social proof):** $Soc_j=\min(1,\ occ_j/0{,}5)$, $occ_j$ = ghế có người $/S_{seat}$ — quán vắng hoàn toàn bị coi "chưa chắc ngon"; hàng dài đã bị phạt bởi $\hat W$ và balking nên không phạt lần thứ ba.

| Tham số | Ký hiệu | Mặc định | Miền | Nguồn / lý do |
| :--- | :--- | :--- | :--- | :--- |
| Hệ số phù hợp định dạng | $\beta_F$ | $1{,}0$ | cố định (=$\tau$) | Suy ra ở (c), không phải giả định |
| Hệ số danh tiếng | $\beta_R$ | $0{,}9$ | $[0{,}3;1{,}5]$ | `[GIA DINH]`: $Rep$ lệch $0{,}1$ ($\approx0{,}4$ sao) $\Rightarrow\Delta U=0{,}09\Rightarrow\Delta\Pr\approx\Pr(1-\Pr)\Delta U=0{,}237\times0{,}763\times0{,}09=1{,}6$ điểm % trên $23{,}7\%$ (≈ −6,8% tương đối) — cùng bậc với hiệu ứng thương hiệu $\beta_B$ |
| Danh tiếng tham chiếu | $Rep_{ref}$ | $0{,}80$ | cố định | **$=\mathbb E[r_i]$ khi vận hành không sự cố** ⇒ $Rep$ trôi về $Rep_{ref}$, số hạng $=0$ (trung tính, oracle) |
| Tốc độ cập nhật | $\alpha_{rev}$ | $0{,}01$/đánh giá | $[0{,}005;0{,}03]$ | `[GIA DINH]` — ~28 đánh giá/ngày (190 khách × $\omega_{rev}$) ⇒ bán rã ≈ 2,5 ngày |
| Tỷ lệ khách đánh giá | $\omega_{rev}$ | $0{,}15$ | $[0{,}05;0{,}30]$ | `[GIA DINH]` (khách F&B đô thị VN hay chấm điểm qua app/bản đồ) |
| Hệ số social proof | $\beta_S$ | $0{,}15$ | $[0;0{,}30]$ | `[GIA DINH]`; **bằng 0 ở chế độ oracle trung tính** |

**Chế độ trung tính (oracle):** $Fit=0$, $Rep=Rep_{ref}$, $\beta_S=0$, $\hat W:=\mathbb E[W_j]$ (3.2) ⇒ $U^{street}_{ij}\equiv U_{ij}$ (2.7) ⇒ $\Pr(j\mid C_i)$ **bằng đúng** ví dụ 2.7 ($23{,}7\%$/$18{,}8\%$/$45{,}4\%$/$12{,}1\%$). Đây là test T2.

**Kiểm tra tại cửa:** $\Pr(balk)$ = công thức 3.3 với $L_{queue}$ = số khách đứng chờ **thực** ở quầy; nếu balk, khách chạy lại MNL loại quán đó (tối đa 1 lần tìm kiếm tiếp: xác suất $0{,}5$ đi tiếp / $0{,}5$ bỏ — `[GIA DINH]`).

---

### 18.3. Hành vi trong quán, kênh, thanh toán, và nối Ledger — DEC-112

#### 18.3.1. Hành trình & sự kiện (đối ứng DEC-103)

`CustomerSpawned → StreetWalk → EntryDecision(Enter|Pass) → [Balk?] → OrderQueueJoined → OrderPlaced → PrepTicketQueued → PrepStarted → Served → [Dwell] → PaymentStarted → PaymentCompleted|PaymentFailed → Departed` — hoặc `Reneged`/`Abandoned` ở bất kỳ bước chờ nào.

**Thời điểm thanh toán:** theo thứ tự DEC-103 (nhận món rồi thanh toán). Định dạng gọi-trả-tại-quầy (cà phê, ăn vặt, phở): trả ngay khi nhận món; lẩu/cơm: trả **sau bữa** (sau $t_{dwell}$). **Sổ kế toán chỉ ghi tại `PaymentCompleted`** (không cần tài khoản "tiền ứng trước/chưa thanh toán" mới); nguyên liệu đã xuất bếp nhưng chưa ghi sổ là **WIP trong trạng thái Sim**, không phải số dư Ledger. Đơn dở lúc chốt ngày chuyển sang ngày sau (dung sai T5).

#### 18.3.2. Kiên nhẫn & bỏ về (tái dùng 3.3, không phát minh cơ chế mới)

1. **Trước khi vào hàng:** $\Pr(balk)=\text{clamp}\big(\theta_{balk}\max(0,\tfrac{L_{queue}-L_{tol}}{L_{tol}}),0,1\big)$ (3.3; $\theta_{balk}=0{,}20$, $L_{tol}=4$, 1.4).
2. **Đang chờ:** bỏ hàng khi $W_{thực}>T_i$, $T_i\sim\text{Exp}(1/T_{pat})$, $T_{pat}=7$ phút khu ĐH × nhân phân khúc 2.8. Đơn App tự hủy ở $T_{cancel}=25$ phút bất kể $T_{pat}$.
3. **Hết ghế (dine-in):** khách chờ ghế trong giới hạn $T_i$; chuyển sang takeaway với xác suất $\kappa_{conv}=0{,}4$ `[GIA DINH]`, còn lại bỏ đi.
4. **Hậu quả theo thời điểm bỏ:** *trước* `PrepStarted` ⇒ mất doanh thu cơ hội thuần (không bút toán); *sau* `PrepStarted` ⇒ nguyên liệu đã dùng ⇒ tổn thất L1 (18.3.7). **Trùng đúng** quy ước 17.6.4 (vé chưa `DequeueNext` = không tốn $c_{ing}$).
5. **[v0.10.7] Giá đổi khi đã xếp hàng:** kiểm tại `OrderPlaced` theo luật PRC-1 (18.12) — giá hiện hành $>B_i$ ⇒ rời quầy `PriceTooHigh`, thuộc trường hợp "bỏ trước `PrepStarted`" (không bút toán), **không** là lượt bỏ của INC-01.

#### 18.3.3. Chọn kênh, thời gian phục vụ, thời gian thanh toán

- **Kênh khách đi bộ:** $\Pr(takeaway\mid walk)=\tau_f$: Lẩu $0{,}05$, Cà phê $0{,}30$, Ăn vặt $0{,}70$, Cơm $0{,}35$, Phở $0{,}25$ `[GIA DINH]`; `Freeform` $18/70=0{,}257$ (2.12). Phần còn lại dine-in. Đơn App sinh riêng (18.3.6).
- **Bếp:** vé `PrepTicket` vào `KitchenQueue` với $EstimatedPrepTicks=\text{round}(t_{prep,f,dinein}\cdot\theta_{f,ch})$ (17.6.3), ưu tiên theo `KitchenPriorityPolicy` (mặc định `DineInPriority`). Thời gian phục vụ $\sim\text{Gamma}$: **chế độ oracle $CV_s=1$ (hàm mũ)** để Sakasegawa 3.2 áp dụng nguyên văn; **chế độ chơi $CV_s=0{,}5$** `[GIA DINH]`.
- **Thời gian thanh toán:** $t_c=0{,}55$ phút (1.4) tách đôi: $t_{ord}=0{,}275$ lúc gọi món, $t_{pay}^{(0)}=0{,}275$ lúc trả; thời gian trả của phương thức $m$ là $t_{pay}^{(0)}\cdot m_m$: $m_{cash}=1{,}20$ (đếm/thối tiền), $m_{QR}=0{,}80$, $m_{card}=1{,}00$. **Bảo toàn:** $\sum_m share_m m_m=0{,}45(1{,}20)+0{,}44(0{,}80)+0{,}11(1{,}00)=1{,}002\approx1$ ⇒ trung bình $=t_c$ ⇒ $\mu_{cash}=c_c/t_c$ (3.1) không đổi (Tech Lead chuẩn hóa $m_m\leftarrow m_m/1{,}002$).

#### 18.3.4. Phương thức thanh toán & phí $\mu_{pay}$ (bảo toàn trung bình)

| Phương thức $m$ | Tỷ trọng | Phí MDR $\mu_m$ (bp) | Ghi chú `[GIA DINH]` |
| :--- | :--- | :--- | :--- |
| Tiền mặt | $1-\eta_{cashless}=45\%$ | 0 | $\eta_{cashless}=5.500$ bp (1.5) |
| QR/ví điện tử | $0{,}80\,\eta=44\%$ | $110$ | Phần lớn thanh toán không tiền mặt ở VN là QR |
| Thẻ POS | $0{,}20\,\eta=11\%$ | $210$ | Phí thẻ cao hơn QR |

**Ràng buộc bảo toàn (DEC-112):** $0{,}80\times110+0{,}20\times210=130$ bp $=\mu_{pay}$ (1.5) ⇒ $\mathbb E[\text{phí}]=\mu_{pay}\,\eta_{cashless}\,p$ **đúng bằng** số hạng của $CM_{ch}$ (17.2). (110/210 là `[GIA DINH]` chỉ bị ràng buộc bởi tổng 130; đổi tỷ trọng QR/thẻ phải giải lại để giữ 130.) **Ví dụ** (Quán lẩu $p=250.000đ$): tiền mặt 0đ; QR $2.750đ$; thẻ $5.250đ$; kỳ vọng $0{,}44\times2.750+0{,}11\times5.250=1.787{,}5đ=1{,}3\%\times55\%\times250.000$ ✓. Độ lệch chuẩn/đơn $=1.779đ$; 4.500 đơn ⇒ SD tổng $\approx119$ nghìn đồng so với CM tháng $\approx661$ triệu (0,018%) — **ngẫu nhiên phương thức không làm lệch bài học**.

#### 18.3.5. Ghi sổ: `PostFnbSale` với đầu vào theo từng khách (không viết lại công thức)

Mỗi khách thanh toán xong gọi **đúng** `LedgerSystem.PostFnbSale(tick, orderId, channel, inputs)` với `inputs` = giá giỏ thật $p_i$, $c_{ing}$ thật, **`CashlessShareRate` = 0% (tiền mặt) hoặc 100% (QR/thẻ)** và **`PaymentFeeRate` = $\mu_m$** — tức hiện thực hóa kỳ vọng $\eta\cdot\mu$ thành giá trị thật từng khách. Guard "CM từ ledger $=$ CM từ `MarginBasedCalculator`" **không đổi**, là đồng nhất thức kế toán chính xác từng đơn (T4). `orderId` $=$ `{shopId}-{dayIndex}-{customerSeq}` (xác định ⇒ idempotent, DEC-094). Đề nghị cho Tech Lead (không bắt buộc MVP, không ảnh hưởng P&L): đơn không tiền mặt nên ghi nợ `BankDeposit`(1121) thay `Cash`(1111) — hiện `PostFnbSale` luôn ghi 1111; chỉ lệch cơ cấu Cash/Bank trên Balance Sheet, không lệch tổng.

#### 18.3.6. Đơn App (Delivery) — sinh ngoài phố

$\lambda_{del,shop}(t)=\lambda_{street}^{base}(t)\cdot s_{del}\cdot\Pr(j)\cdot\omega^{eff}_{app}(t)$ (2.6, 2.12; $\lambda^{base}$ tính với $\omega=1$). Mỗi đơn vào `KitchenQueue` với $\theta_{f,delivery}$; shipper đến nhận là sự kiện trình diễn gắn hiệu lực shipper $e_{ship}$ (2.6); hủy sau chế biến theo $r_{cancel,del}$ (17.2) qua INC-06. Ghi sổ khi giao thành công (`PostFnbSale` kênh Delivery). Giả định MVP `[GIA DINH]`: tập xem xét đơn App dùng chung $\Pr(j)$ của khách đi bộ (thực tế $R_{del}>R_{walk}$) — chấp nhận vì App chỉ chiếm 27%.

#### 18.3.7. Bảng nối Ledger theo từng bước (chỉ `AccountCode` đã có trong `04` §6.1)

| Bước / sự kiện | Bút toán (Nợ / Có) | Ghi chú |
| :--- | :--- | :--- |
| `CustomerSpawned`, `StreetWalk`, `Pass`, `Balk`, bỏ trước `PrepStarted` | — (chỉ KPI `LostSale`) | Mất doanh thu cơ hội $=CM_{ch}$ kỳ vọng, **không** ghi sổ |
| `PaymentCompleted` — tiền mặt | `Cash`(1111) (+ `SalesDiscount`(5211) nếu $bonus$) / `RevenueDineIn`(5111) hoặc `RevenueTakeaway`(5112); `Cogs`(6321) + `SpoilageExpense`(6323, $\psi c_{ing}$) / `InventoryRaw`(1561); (takeaway) `PackagingExpense`(6322) / `InventoryPackaging`(1562) | = `PostFnbSale`, đúng 3 bút toán Sale/Cogs/Packaging hiện hành |
| `PaymentCompleted` — QR/thẻ | như trên + `PaymentProcessingFee`(6413) $=\mu_mp$ (trừ vào số nhận) | $\mu_m\in\{110,210\}$ bp |
| Đơn App giao thành công | `ArAppDelivery`(1311), `ChannelCommission`(6412) $=\alpha_{plat}p$, `ShippingExpenseMerchant`(6414) / `RevenueAppDelivery`(5113) | = `PostFnbSale` kênh Delivery |
| **L1** Tổn thất sau `PrepStarted` (bỏ về, hủy App sau chế biến, bùng tiền) | `SpoilageExpense`(6323) $=c_{ing}$; (nếu đã đóng gói) `PackagingExpense`(6322) / `InventoryRaw`(1561), `InventoryPackaging`(1562) | Không doanh thu. Đối ứng số hạng $-r_{cancel,del}(c_{ing}+c_{pack})$ của 17.2 |
| **L2** Đền bù/hoàn tiền sau phục vụ | `SalesDiscount`(5211) / `Cash`(1111) | Contra-revenue |
| **L3** Sửa chữa thiết bị | `MaintenanceExpense`(6429) / `Cash`(1111) hoặc `ApSupplier`(3311) | Chi phí bất thường |
| **L4** Nhân sự thay thế/tăng ca | `PayrollExpenseVariable`(6423) / `AccruedPayroll`(3341) | $1{,}5\times w_{PT}$ ngày thường (`[TK]` mức tối thiểu luật lao động VN) |
| **L5** Mua nguyên liệu gấp | `InventoryRaw`(1561) $=$ giá gốc + `Cogs`(6321) $=$ phụ trội $\pi_{emerg}=25\%$ / `Cash`(1111) | `[GIA DINH]` $\pi_{emerg}\in[10;50]\%$ |

---

### 18.4. Danh mục sự cố INC-01..09 (MVP: 01–07 Must/Should, 08 ở VS5, 09 tắt) — DEC-113

**Quy ước chung:** xác suất tính **theo tick game** (1 phút), không theo thời gian thực — tăng tốc/tập lái (DEC-088) **không** được đổi tần suất theo ngày game (X3). Seed sự cố $=\text{hash}(\text{world\_seed},\text{shop},\text{tick},\text{incidentType})$ — tải lại ván lưu **không re-roll** (X4). Chống chồng chất (cùng tinh thần 10.3): tối đa 2 sự cố "lớn" (INC-04, 05, 09, mất mạng) đồng thời/quán; mỗi loại cooldown $\ge2$ giờ game. Mỗi sự cố có ≥1 hệ quả đo được (DEC-106); giá trị dạy học do Giảng viên duyệt, **không** thuộc phạm vi tài liệu này.

| ID | Sự cố | Điều kiện kích hoạt (xác suất theo trạng thái) | Hệ quả kinh tế (tiền / thời gian / danh tiếng) | Tài khoản Ledger |
| :--- | :--- | :--- | :--- | :--- |
| **INC-01** | Khách chờ quá lâu bỏ về | **Nổi lên từ trạng thái** (không hazard riêng): $W_{thực}>T_i$ (3.3). Gắn cờ sự cố khi ≥3 lần bỏ trong 10 phút hoặc bỏ sau `PrepStarted`. **Kết thúc và thời hạn: quy tắc mới ở 18.10.3 (v0.10.4)**; tần suất: 18.8.7 | Tiền: mất $CM_{ch}$ cơ hội; nếu sau chế biến mất $c_{ing}(+c_{pack})$. Danh tiếng: $r_i=0{,}10$ (đánh giá w.p. $3\omega_{rev}$) | Chỉ L1 khi bỏ sau `PrepStarted` (6323, 6322 / 1561, 1562); còn lại không ghi sổ |
| **INC-02** | Hết nguyên liệu giữa giờ cao điểm | **Từ trạng thái:** tồn $I_k<$ nhu cầu BOM khi `PrepStarted`. Tiêu thụ thật nhiễu quanh dự báo của người chơi (theo số khách) ⇒ xác suất cao nhất ở cao điểm | Khách chọn món hết: thay thế w.p. $\sigma_{sub}=0{,}5$, còn lại bỏ đi (mất $CM$); $r_i-0{,}15$ khi bị thay thế. Người chơi có thể mua gấp (L5) | L5: 1561 + 6321(phụ trội) / 1111; mất khách: không ghi sổ |
| **INC-03** | Thanh toán lỗi / QR không quét được | Mỗi lần thanh toán: $p_{fail,m}$: QR $1{,}5\%$, thẻ $1{,}0\%$, tiền mặt $0$ `[GIA DINH]`; khi **mất mạng** (khởi phát $5\times10^{-5}$/tick ≈ 1 lần/21 ngày 16h; kéo dài PERT(10,20,45) phút): QR $35\%$, thẻ $30\%$ | Thu ngân bận thêm $1{,}5\,t_c$/lần thử lại (hàng dài ra). Sau lỗi: $55\%$ đổi tiền mặt (**quán tiết kiệm phí $\mu_mp$**), $37\%$ thử lại, $8\%$ bỏ đi không trả | Đổi tiền mặt/thử lại thành công: `PostFnbSale` bình thường. Bỏ đi sau khi đã dùng/nhận món: L1 (6323 / 1561), **không** doanh thu |
| **INC-04** | Đông đột xuất (tan lớp, đoàn khách, mưa bất chợt trú mưa) | Hazard ngoại sinh $2{,}5\times10^{-4}$/tick (≈0,25 lần/ngày 16h; thuộc nhóm "may mắn/thị trường" 10.1, tính **trong** ngân sách $\lambda_{event}=1$/tuần của 10.3, không cộng thêm). Cường độ $m\sim\text{PERT}(1{,}5;2{,}2;4)$ trong $D\sim\text{PERT}(10;20;45)$ phút | Cầu ↑ trong $D$ phút ⇒ $\rho$ ↑ ⇒ $\hat W$ ↑, balking/renege ↑, nguy cơ INC-02/07. **Doanh thu tăng nếu đủ công suất, giảm nếu hàng sập** — hệ quả hai mặt | **Không bút toán riêng** — đi qua doanh số/COGS/L1/L2 thông thường (có chủ đích) |
| **INC-05** | Nhân viên nghỉ đột xuất | Mỗi ca bắt đầu, mỗi nhân viên: $p=0{,}02+0{,}03\min(1,\phi/2.000)$ (FT; PT $\times1{,}5$), $\phi$ = mệt mỏi bp (1.4) | $c_b$ hoặc $c_c$ giảm 1 trong 4–8 giờ ⇒ $\mu$ ↓ (3.1) ⇒ $\rho$ ↑ (có thể vượt $0{,}85$, 3.4). Gọi người thay/tăng ca: lương $1{,}5\times$. Không trả lương người nghỉ (tiết kiệm nhỏ so với doanh thu mất) | L4: 6423 / 3341 (khi thay thế/tăng ca) |
| **INC-06** | Shipper trễ / hủy đơn | **(a)** Hủy sau chế biến: $\Pr=r_{cancel,del,f}/e_{ship}$, $e_{ship}$ theo thời tiết (2.6: 1,00/0,95/1,00/0,90/0,70) — kỳ vọng ở $e=1$ **bằng đúng** $r_{cancel,del}$ (17.2: Lẩu 15%, TB 5%, Cao 3%). **(b)** Trễ: $\Pr=0{,}06/e_{ship}$, trễ $U(8;20)$ phút (có thể vượt $T_{cancel}$). **(c)** Quá tải: vé không kịp `DequeueNext` sau $T_{cancel}$ (17.6.4 `CapacityOverflow`) | (a) mất $c_{ing}+c_{pack}$; (c) mất $CM_{delivery}$ thường, **không** mất nguyên liệu (17.6.4, v0.9.3); $r_i=0{,}10$ khách App | (a): L1; giao xong: `PostFnbSale` kênh Delivery; (c): không ghi sổ |
| **INC-07** | Chuỗi phản hồi uy tín (khách phàn nàn → điểm → lưu lượng giảm trễ) | Mỗi khách đã phục vụ: $p_{comp}=\text{clamp}\big(0{,}015+0{,}25\max(0,w-0{,}7)+0{,}4\max(0,Q_{ref}-Q_j)+0{,}05\cdot\mathbb1_{thay\ thế}+0{,}08\cdot\mathbb1_{thử\ lại\ TT},0,0{,}6\big)$, $w=W_{thực}/T_i$, $Q_{ref}=0{,}65$ (2.9) | Người chơi chọn chính sách: *bỏ qua* ($r_i=0{,}25$, $Rep$ ↓), *đền bù* $\kappa_{comp}=30\%\,p$ ($r_i=0{,}65$), *làm lại món* ($c_{ing}$ + thời gian bếp). $Rep$ ↓ ⇒ thị phần ↓ nhiều ngày sau (18.2d) | L2 (5211 / 1111); làm lại: dạng L1 (6323 / 1561) |
| **INC-08** | Quán bên cạnh khuyến mãi — luồng khách rẽ (VS5, cần ≥ 2 quán) | Mỗi quán lân cận (NPC/người chơi) mỗi tick: hazard $2{,}1\times10^{-4}$ (≈ 0,2 lần/ngày 16h) bắt đầu khuyến mãi giảm giá $\delta\sim\text{PERT}(10\%;15\%;25\%)$ giá giỏ, kéo dài $D\sim\text{PERT}(120;240;480)$ phút, phạm vi: mọi quán cùng phố (MVP). Tác động **chỉ qua số hạng giá MNL** (18.2a): $\Delta U_{nb}=-\beta_P(-\delta)=+3{,}2\delta$ cho quán kia | Ví dụ $\delta=15\%$, $\Pr_{nb}=18{,}8\%$ (2.7): $\Delta U=+0{,}48\Rightarrow$ thị phần quán ta $23{,}7\%\to\dfrac{23{,}7\%}{1+0{,}188\,(e^{0{,}48}-1)}=21{,}2\%$ (−2,6 điểm %, −10,4% tương đối). Khách rẽ ghi `PassBy{CompetitorPreferred}`. Người chơi đáp bằng khuyến mãi riêng (chi phí $\sigma$ giảm giá ghi 5211) | **Không bút toán tiền cho phần mất khách**: `CMLoss` $=N_{rẽ}\times CM_{ch}$ kỳ vọng chỉ là KPI/đếm sự kiện (đúng "aha" của Giảng viên: khoản mất không nằm trong sổ). Khuyến mãi của chính người chơi: 5211 |
| **INC-09** | Hỏng thiết bị (`enabled=false`, Won't MVP; không tính vào "5–8 loại" của DEC-109) | Mỗi thiết bị/tick: $h=\dfrac{1+1{,}5\max(0,\rho_{stn}-0{,}85)}{MTBF\cdot T_{open}}\times(1-0{,}5\,\mathbb1_{bảo\ trì\ định\ kỳ})$; $MTBF=120$ ngày hoạt động, $T_{open}=960$ tick ⇒ $8{,}7\times10^{-6}$/tick/thiết bị `[GIA DINH]` | Thiết bị dừng $R\sim\text{PERT}(30;90;360)$ phút ⇒ $c_{kitchen}$ giảm 1 suất (17.6.3) ⇒ $\rho$ ↑, miss ↑. Chi phí sửa $\sim\text{PERT}(150\text{k};400\text{k};1{,}5\text{tr})$ | L3: 6429 / 1111 hoặc 3311 |

**Cỡ độ lớn kỳ vọng (quán ~190 khách/ngày, mức Chuẩn, `[GIA DINH]` ±50%):** INC-03 ≈ 1,4 lỗi/ngày; INC-07 ≈ 4–5 khiếu nại/ngày; INC-05 ≈ 0,12 lần/ngày; INC-09 ≈ 0,04/ngày (5 thiết bị, tắt ở MVP); INC-08 ≈ 0,2/ngày; INC-04 ≈ 0,25/ngày. Chi phí **trực tiếp** (L1–L5) chỉ cỡ vài trăm nghìn–vài triệu đồng/tháng so với CM tháng ~130 triệu; **tổn thất chủ yếu là doanh thu cơ hội và danh tiếng** — người chơi dễ đánh giá thấp chi phí gián tiếp; hiệu chỉnh bằng playtest (rủi ro: $\alpha_{rev}$, $\beta_R$).

**Chống exploit riêng Mục 18:**
- **X1 (khách ma):** khách nền không vào Ledger/KPI (DEC-110); T0/T1 kiểm tra.
- **X2 (đánh bóng danh tiếng):** đánh giá **chỉ** sinh từ khách đã phục vụ thật; người chơi không tự đánh giá/mua đánh giá; đền bù L2 chỉ 1 lần/khách và tốn $0{,}30\,p$ — lớn hơn lợi $Rep$ kỳ vọng.
- **X3 (tăng tốc):** xác suất theo tick game, không theo giờ thực.
- **X4 (reload):** seed cố định theo tick (D-06).
- **X5 (chỉ mở giờ $Fit>0$):** định phí tháng (Mục 4) vẫn chạy; doanh thu giờ thấp điểm theo $h_f$ — không có "bữa trưa miễn phí".

---

### 18.5. Đối chiếu DEC-105: cấp ngày ⟷ tổng sự kiện cấp khách — DEC-114

#### 18.5.1. Nguyên tắc & thang 3 tầng

Nguồn sự thật = **luồng sự kiện + Ledger** (agent-level). Công thức tổng hợp là **oracle**. Ba tầng đối chiếu:

| Tầng | Loại | Ví dụ | Dung sai |
| :--- | :--- | :--- | :--- |
| **A — Đồng nhất thức kế toán** | Đúng tuyệt đối (số nguyên VNĐ) | $\sum_iCM_i^{ledger}=\sum_iCM_{ch_i}^{calc}$; $\sum Dr=\sum Cr$ | **0 đ** (guard `PostFnbSale` đã có, DEC-090 (A)) |
| **B — Kỳ vọng** | Trung bình mô phỏng hội tụ về công thức | Số khách/ngày, thị phần, tỷ trọng kênh/phương thức, $W_q$ | Chế độ D: sai số làm tròn xác định; chế độ S: $\pm3\sqrt{E/M}$ ($M$ hạt giống) |
| **C — Bất đẳng thức** | Công thức tổng hợp là cận | Tổn thất theo giờ $\le$ tổn thất tháng (17.6); mô phỏng $\ge$ chất lỏng | Không dung sai (chỉ cộng ngưỡng ồn thống kê) |

#### 18.5.2. Phân rã CM ngày (cầu nối `MarginBasedCalculator`)

$$CM^{agent}_{ngày}=\underbrace{\sum_{ch}\sum_{i\in ch}CM_{ch}(p_i,\mu_{m_i})}_{\text{đồng nhất thức A, từng đơn}}\ -\ \underbrace{\sum_{k}L_k}_{L1..L5\ (18.3.7)}\qquad CM^{oracle}_{ngày}=\sum_{ch}\mathbb E[N_{ch}]\,CM_{ch}^{(17.2)}-CMLoss^{oracle}$$

Sai lệch $\Delta=CM^{agent}-CM^{oracle}$ được **quy cho đúng nguyên nhân** (để `PostMortemSystem` không gộp): $\Delta=\Delta_{mẫu}$ (Poisson, phương thức ngẫu nhiên) $+\Delta_{làm\ tròn}+\Delta_{hàng\ đợi}$ (balking/renege thực vs kỳ vọng) $+\Delta_{công\ suất}$ (18.5.3) $+\Delta_{sự\ cố}+\Delta_{WIP}$ (đơn dở lúc chốt ngày).

#### 18.5.3. Công suất bếp — phát hiện: 17.6 là oracle tải-phẳng và cận trên

17.6 tính $CapacityMax_f$ cả **tháng**. Agent-level có công suất **theo giờ** $C=c_{kitchen}/t_{prep}$ và nhu cầu **theo giờ** $\propto h_f(hr)$ (peak concentration 17.1). Vì $(\cdot)^+$ là hàm lồi, tổng-phần-dương $\ge$ phần-dương-của-tổng ⇒ hai cách tính khác nhau và phải nói rõ.

**Hiệu chỉnh bắt buộc (agent-level):** $U_{base,f}$ (17.6.2) được hiểu là **mức sử dụng trong cửa sổ đỉnh** khi 100% đơn là dine-in (bếp được dimension theo đỉnh — cách vận hành thật; dimension theo *trung bình tháng* cho $\rho_{đỉnh}\approx3$ ở Phở — bếp sập mỗi trưa, phi thực tế). Do đó:

$$c_{kitchen,f}=\frac{D^{base}_{đỉnh/giờ}}{U_{base,f}\cdot60/t_{prep,f,dinein}},\qquad D^{base}_{đỉnh/giờ}=\frac{N^{base}_{dinein}\,pc_f}{|W_f|\cdot(\text{ngày/tháng})}$$

*Lẩu* ($N^{base}=4.500$, $pc=60\%$, $|W|=3$, 30 ngày): $D=4.500\times0{,}6/90=30$ đơn/giờ; $c=30/(1{,}00\times60/90)=45$ suất bếp; $C=30$ đơn/giờ. *Ăn vặt* ($pc=45\%$, $|W|=5$, $U=0{,}65$, $t=15$): $D=13{,}5$/giờ; $c=13{,}5/(0{,}65\times4)=5{,}19\to$ lấy $c=6$ ⇒ $\rho_{đỉnh}=56\%$ — **nguyên hóa là một nguồn dung sai** (T7).

**Định lý (cận trên):** với $C$ cố định theo giờ, $s_{hr}$ = tỷ trọng nhu cầu giờ $hr$ trong tháng ($\sum s_{hr}=1$), $s_{max}=\max s_{hr}$, $x=D^{ext}/D^{base}$, $C=D^{base}s_{max}/U$:
$$L_H=D^{base}\sum_{hr}\big(x\,s_{hr}-s_{max}/U\big)^+\ \le\ D^{base}\Big(x-\tfrac1U\Big)^+=L_m\quad(\text{tổn thất tháng của 17.6})$$
*Chứng minh:* $s_{hr}\le s_{max}\Rightarrow xs_{hr}-s_{max}/U\le s_{hr}(x-1/U)$; lấy phần dương, cộng theo $hr$. Dấu bằng $\iff s_{hr}\equiv s_{max}$ (**tải phẳng**). $\blacksquare$

**Quy định (không đổi code `KitchenCapacityCalculator`):**
1. 17.6/17.6.5 **giữ nguyên là oracle tải-phẳng** (fixture $h\equiv$ phẳng trong giờ mở) và là **cận trên tổn thất** cho hồ sơ giờ khác. Các test hiện có của Tech Lead (Lẩu −33,1%, Ăn vặt +14,8%, nhánh $\Omega>0$ với $92.767.500đ$) **vẫn đúng** cho calculator cấp tháng.
2. Với hồ sơ giờ thật, oracle là **`HourlyKitchenOracle`** (chất lỏng 2 lớp ưu tiên, từng tick): lớp cao (dine-in nếu `DineInPriority`) được phục vụ trước tới $C$; lớp thấp nhận $\text{spare}_t=\max(0,C-D^H_t)$; hàng chờ lớp thấp theo đợt (cohort) đến, **hết hạn và mất** sau $T_{cancel}$ phút.
3. **Ví dụ (Lẩu mở rộng 140%, hồ sơ hình chữ nhật 18–21h):** giao hàng cộng thêm 1.800 đơn, 60% rơi vào cửa sổ đỉnh ⇒ $a_L=12$ đơn/giờ; dine-in lấp đầy $C=30$ ⇒ spare $=0$. Mỗi đơn App chờ $T_{cancel}=25$ phút rồi hủy ⇒ miss/ngày $\approx a_L(|W|-T_{cancel}/60)=12\times(3-0{,}417)=31$; $\times30=\mathbf{930}$ đơn/tháng ⇒ $CMLoss\approx930\times51.537{,}5=\mathbf{47.929.875đ}\le92.767.500đ$ (17.6.5, 1.800 đơn) — thỏa định lý, và cho thấy 17.6.5 đúng khi *giả định tải phẳng cả tháng* (cận trên). Hồ sơ giờ thật (cong) phải tính bằng oracle số, không bằng công thức đóng.
4. **Tải phẳng + mô phỏng:** $\mathbb E[N_{miss}^{sim}]=N_{miss}^{17.6}\times\big(1-T_{cancel}/(60\,H_{open})\big)$ (đơn đến trong $T_{cancel}$ cuối ngày còn được phục vụ khi đỉnh qua); $H_{open}=16$: hệ số $0{,}974$.
5. **Vùng không so sánh với công thức đóng:** $\rho_{đỉnh}\in[0{,}8;1{,}2]$ (ngẫu nhiên quyết định; Sakasegawa và chất lỏng đều lệch) — chỉ kiểm bất đẳng thức tầng C: *tổn thất mô phỏng $\ge$ tổn thất chất lỏng $-$ ồn thống kê* (phương sai chỉ làm tăng tổn thất).

#### 18.5.4. Thang kiểm thử oracle cho Tech Lead (T0–T9)

"Chế độ D" = error-diffusion (18.1.2) + phân bổ định mức (quota) cho kênh/phương thức/phân khúc; "Chế độ S" = ngẫu nhiên, $M\ge100$ hạt giống, so trung bình.

| # | Kiểm thử | Oracle | Dung sai | Nguồn sai số cho phép |
| :--- | :--- | :--- | :--- | :--- |
| **T0** | Bảo toàn ý định | $\sum_{ngày}\text{intent}=I_{street,day}\,d\,s\,\omega$ (2.3, 18.1.2) | D: $<1$ khách/ngày; S: $\pm3\sqrt{E/M}$ | làm tròn, Poisson |
| **T1** | Khách nền cosmetic | $\Delta Ledger=\Delta KPI=0$ khi đổi $\nu_{vis}\in[1;3]$ | **0** (cùng seed ⇒ cùng sổ) | — |
| **T2** | Thị phần (chế độ trung tính 18.2) | MNL 2.7 (ví dụ 23,7/18,8/45,4/12,1%) | D: $\pm1$ khách/ngày/quán; S: nhị thức $3\sigma$. Khi dùng $\hat W$ thay $\mathbb E[W]$: $\|\Delta\Pr\|\le\Pr(1-\Pr)\beta_W\Delta W/\tau$ (ví dụ $0{,}237\times0{,}763\times0{,}09\times0{,}5=0{,}8$ điểm %) | ngẫu nhiên, Jensen của $\hat W$ |
| **T3** | Tỷ trọng kênh & phương thức | 2.12/18.3.3; $\eta_{cashless}$, 80/20 QR/thẻ | D: $\pm1$; S: $3\sigma$ | — |
| **T4** | **Đồng nhất thức CM từng đơn** | $CM^{ledger}=CM^{calc}$ | **0 đ** | — |
| **T5** | CM ngày, không sự cố, không vượt công suất | $\sum_{ch}\mathbb E[N_{ch}]CM_{ch}$ | D: $\le2$ VNĐ$\times N$ (DEC-090) $+\Delta_{WIP}$ (≤ số khách trong hệ thống lúc chốt); S: SD phí thanh toán 1.779 đ/đơn ⇒ Lẩu 4.500 đơn: $\pm358$ nghìn (3σ) $=0{,}054\%$ CM | làm tròn từng số hạng (A), WIP, phương thức ngẫu nhiên |
| **T6** | $W_q$ ($\rho\le0{,}85$) | **[v0.10.4 — SỬA]** $c=1$: Pollaczek–Khinchine $\rho(1+c_s^2)t_s/(2(1-\rho))$ — chế độ oracle $CV_s=1$: $\rho\,t_s/(1-\rho)$ (**không phải** ~~$\rho^2t_s/(1-\rho)$~~); $c\ge2$: **Erlang-C** × $(c_a^2+c_s^2)/2$; Sakasegawa đã sửa (3.2) chỉ để so với runtime. Chế độ chơi ($CV_s=0{,}5$, đến Poisson): $\times0{,}625$ (Erlang-4); dịch vụ cố định $\times0{,}5$ (Allen–Cunneen; với $c=1$ là P-K chính xác). Fixture 16:00: 225 s / 140,6 s / 112,5 s | $\pm15\%$ hoặc $\pm0{,}5$ phút (lấy lớn hơn); chế độ chơi $\pm20\%$ | ồn thống kê (oracle $c=1$ chính xác; $c\ge2$ dùng Erlang-C nên không còn sai số công thức) |
| **T7** | Vượt công suất, **tải phẳng** | 17.6.4/17.6.5 $\times(1-T_{cancel}/(60H_{open}))$ | $\pm3\%$ + nguyên hóa $c_{kitchen}$ (Ăn vặt $5{,}19\to6$ đổi $\rho$ từ $65\%$ xuống $56\%$ — phải nêu khi dùng $c$ nguyên) | nguyên hóa, biên ngày |
| **T8** | Vượt công suất, **hồ sơ giờ thật** | `HourlyKitchenOracle` và định lý $L_H\le L_m$ | Tầng C: $L_{sim}\ge L_{oracle}-3\sigma$ và $L_{sim}\le L_m$ | phương sai chỉ làm tăng tổn thất |
| **T9** | Hồ sơ giờ của định dạng | $pc_f$ (17.1, DEC-089) | $\pm5$ điểm % | mẫu số MNL ($U_0$, quán khác) |

**Quy tắc "một nguồn sự thật":** báo cáo ngày hiển thị cho người chơi (`DailyChannelReportReader`) phải **cộng từ sự kiện/Ledger**, không tính lại bằng `MarginBasedCalculator`×số đơn tổng hợp; calculator dùng cho (i) từng đơn (đồng nhất thức A), (ii) dự báo/UI "nếu thế này thì sao", (iii) oracle test. Khi lệch quá dung sai ở tầng B/C, test **thất bại và in phân rã $\Delta$** (18.5.2) thay vì một con số.

---

### 18.6. Quy tắc kiểm tra miền (bổ sung 1.6) & yêu cầu gửi vai trò khác

**Validation:**
- **V-18-1:** $F_{ped}$ mô hình nằm trong $[0{,}67;2{,}0]\times$ thông lượng vật lý $n\bar v\ell/\pi$ (kiểm chứng $\iota$); ngoài khoảng ⇒ cảnh báo cấu hình vùng.
- **V-18-2:** $\sum_m(share_m/\eta)\mu_m=\mu_{pay}$ (±1 bp) và $\sum_mshare_m m_m\in[0{,}99;1{,}01]$.
- **V-18-3:** $\iota\in[0{,}15;0{,}45]$, $\varphi\in(0;1]$, $Rep\in[0;1]$, $\alpha_{rev}\in[0{,}005;0{,}03]$.
- **V-18-4:** mọi sự cố có seed xác định (D-06) và ≥1 hệ quả đo được (DEC-106).
- **V-18-5:** `FnbFormat=Freeform`: $Fit\equiv0$ và bỏ qua toàn bộ 17.6 (DEC-087) — nhánh riêng.

**Yêu cầu gửi Tech Lead (§20 mới của `04`):** (1) **Chế độ D** (error-diffusion/quota) và **chế độ S** là hai chế độ có chủ đích, chọn bằng cờ cấu hình — oracle test chạy D, cân bằng/playtest chạy S; (2) `PostFnbSale` nhận $\mu_m$ và `CashlessShareRate`$\in\{0,1\}$ theo từng khách, không đổi công thức (18.3.5); (3) thêm primitive `PostFnbLoss` (L1/L2) và các bút toán L3–L5 chỉ dùng tài khoản `04` §6.1; (4) `HourlyKitchenOracle` là lớp mới, tách khỏi `KitchenCapacityCalculator` (giữ nguyên); (5) $c_{kitchen,f}$ tính theo công thức hiệu chỉnh đỉnh 18.5.3 từ `FnbFormatProfile`; (6) `CustomerJourneyEvent` mang đủ `shopId, tick, customerSeq, state, amountVnd?` để dựng lại $\Delta$ ở 18.5.2; (7) trần 60 agent chỉ cắt khách nền — **không bao giờ** cắt intent agent (sẽ phá T0).

**Yêu cầu gửi Giảng viên/BA:** danh mục INC-01..09 ở 18.4 là **danh mục khung** để duyệt LO; thứ tự mở khóa theo bậc U0..U5 của Giảng viên (`06` §3.3). Các tham số $\alpha_{rev},\beta_R,\omega_{rev},\iota,N_{region}$ cần playtest.

**Câu hỏi mở:** (a) `[CHỜ CHỦ DỰ ÁN]` O-5 (`06` §5): kênh trực tiếp 4% (2.12) bị bỏ ở MVP street (18.1.2) — mặc định BA: gộp vào dine-in, đã chuẩn hóa $s_{walk}=0{,}729$; (b) tập xem xét đơn App dùng chung $\Pr(j)$ với khách đi bộ (18.3.6) — thay khi có nhiều phố (DEC-109 mốc sau); (c) $\mu_{QR}=110$ bp, $\mu_{card}=210$ bp chỉ bị ràng buộc bởi tổng 130 bp — cần nguồn phí thật (chưa có).

---

### 18.7. Buổi trong ngày — Sáng / Trưa / Chiều / Tối (v0.10.1, Brief #09 Phụ lục A: DEC-115..119)

Nguồn kinh tế duy nhất cho mọi hệ quả theo buổi là $h(\text{hour})$ (2.3), $d,s,\omega$ (2.4–2.6) và $h_f$ (18.2c, từ peak concentration 17.1). **Buổi không phải biến nhu cầu mới** — là phép *gộp giờ* có tên; mọi tính toán Sim Core vẫn ở độ phân giải **giờ/tick** (xem 18.7.6 vì sao không được tính ở độ phân giải buổi).

| DEC | Quyết định (Economist) | Mục |
| :--- | :--- | :--- |
| DEC-120 | Chốt ranh giới 4 buổi theo `minuteOfDay` $m$ (nguồn duy nhất: `GameClock` của Sim Core, DEC-119): **Sáng** $300\le m<660$ (05:00–10:59); **Trưa** $660\le m<840$ (11:00–13:59); **Chiều** $840\le m<1080$ (14:00–17:59); **Tối** $m\ge1080$ hoặc $m<300$ (18:00–04:59). Giữ nguyên đề xuất của Brief; thêm nhãn phụ **Tối sớm** (18:00–21:59) và **Đêm khuya** (22:00–04:59) chỉ cho ánh sáng/ca/đóng cửa | 18.7.1 |
| DEC-121 | Hệ số nhu cầu theo buổi × `FnbFormat` = **đạo hàm từ** $h_f/h$ (không tham số độc lập), bảo toàn tổng ngày; giờ mở cửa mặc định, món theo buổi, phân khúc chủ đạo và hệ số giỏ là `[GIA DINH]` chuẩn hóa để không đổi $\mathbb E[p_i]$ và cơ cấu phân khúc ngày | 18.7.2–18.7.5 |
| DEC-122 | Đối chiếu DEC-105 **bắt buộc ở độ phân giải giờ**; độ phân giải buổi chỉ dùng để *báo cáo/gộp* kết quả sự kiện. Giờ đóng cửa do người chơi chọn **làm mất** nhu cầu (không dồn sang giờ mở) | 18.7.6 |

#### 18.7.1. Ranh giới & tỷ trọng nhu cầu của 4 buổi (từ bảng $h$ 2.3)

Lý do giữ ranh giới đề xuất: (i) 11:00 và 14:00 trùng điểm chuyển của đường cong ($h$ nhảy $0{,}040\to0{,}055$ lúc 11h; $0{,}050\to0{,}060\to0{,}090$ quanh 13–15h — khoảng trũng sau trưa nằm gọn cuối buổi Trưa); (ii) 18:00 là chân đỉnh tối ($0{,}080\to0{,}070$ rồi $0{,}075$); (iii) 05:00 là mốc $h$ bắt đầu $>0$ (2.3: $0{,}002$). Buổi Tối vắt qua nửa đêm: **ngày kế toán theo lịch** (00:00–23:59, `DayIndex`) — phần 00:00–04:59 thuộc Tối **của chính ngày lịch đó** (nhãn "Tối khuya hôm trước" chỉ là hiển thị), tránh ghi hai lần.

| Buổi | Giờ | Số giờ | $\sum h$ | Mật độ nhu cầu so TB 24h ($=\sum h/(\text{giờ}/24)$) |
| :--- | :--- | :--- | :--- | :--- |
| Sáng | 05–10:59 | 6 | $0{,}182$ | $0{,}73\times$ |
| Trưa | 11–13:59 | 3 | $0{,}170$ | $1{,}36\times$ |
| Chiều | 14–17:59 | 4 | $0{,}325$ | $1{,}95\times$ (đỉnh ngày) |
| Tối | 18–04:59 | 11 | $0{,}323$ | $0{,}71\times$ — gồm Tối sớm 18–21:59: $0{,}275$ ($1{,}65\times$) và Đêm khuya 22–04:59: $0{,}048$ ($0{,}16\times$) |
| **Tổng** | | 24 | $\mathbf{1{,}000}$ ✅ | |

Ranh giới là **tham số cấu hình** (`PeriodBoundaryMinutes[4]`, miền: mỗi mốc dịch tối đa $\pm60$ phút so với mặc định; thứ tự tăng; phủ kín 24h không chồng lấn — V-18-6). Đổi ranh giới **không** đổi nhu cầu/Ledger (chỉ đổi nhãn gộp), nên không cần tính lại oracle.

#### 18.7.2. Hệ số nhu cầu buổi × `FnbFormat`

Định nghĩa: $share_{f,b}=\sum_{hr\in b}h_f(hr)$ (tỷ trọng nhu cầu ngày của quán định dạng $f$ rơi vào buổi $b$) và $\kappa_{f,b}=share_{f,b}/\sum_{hr\in b}h(hr)$ (hệ số so với đường cong chung). **Bảo toàn:** $\sum_bshare_{f,b}=1$ và $\sum_b\big(\sum_{hr\in b}h\big)\kappa_{f,b}=1$ (tổng nhu cầu ngày không đổi — DEC-087/110). Tính từ $pc_f$, $W_f$ (17.1/DEC-089) và giờ mở mặc định $H^{open}_f$ (18.7.3):

| `FnbFormat` | $share$ Sáng | Trưa | Chiều | Tối | $\kappa$ Sáng | Trưa | Chiều | Tối |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| Quán lẩu | 0 (đóng) | $13{,}3\%$ | $17{,}8\%$ | $68{,}9\%$ | 0 | $0{,}78$ | $0{,}55$ | $\mathbf{2{,}13}$ |
| Quán nước/Cà phê | $31{,}7\%$ | $17{,}7\%$ | $26{,}9\%$ | $23{,}6\%$ | $\mathbf{1{,}74}$ | $1{,}04$ | $0{,}83$ | $0{,}73$ |
| Quán ăn vặt | $7{,}9\%$ | $23{,}6\%$ | $36{,}0\%$ | $32{,}6\%$ | $0{,}43$ | $1{,}39$ | $1{,}11$ | $1{,}01$ |
| Quán cơm | $3{,}6\%$ | $\mathbf{71{,}1\%}$ | $14{,}4\%$ | $10{,}8\%$ | $0{,}20$ | $\mathbf{4{,}18}$ | $0{,}44$ | $0{,}34$ |
| Phở văn phòng | $\mathbf{47{,}4\%}$ | $\mathbf{52{,}6\%}$ | 0 (đóng) | 0 (đóng) | $2{,}60$ | $3{,}10$ | 0 | 0 |
| `Freeform` | $18{,}2\%$ | $17{,}0\%$ | $32{,}5\%$ | $32{,}3\%$ | $1{,}00$ | $1{,}00$ | $1{,}00$ | $1{,}00$ (DEC-087: không áp đỉnh theo định dạng) |

*Kiểm tra bảo toàn (Phở):* $0{,}182\times2{,}60+0{,}170\times3{,}10=0{,}474+0{,}527=1{,}000$ ✓. *(Lẩu):* $0{,}170\times0{,}78+0{,}325\times0{,}55+0{,}323\times2{,}13=0{,}133+0{,}179+0{,}688=1{,}000$ ✓. Đây là **trung bình theo buổi**; hệ số thật là $h_f(hr)/h(hr)$ **theo từng giờ** (ví dụ Lẩu Tối: $0{,}200/0{,}075=2{,}67$ lúc 19h nhưng $0{,}044/0{,}035=1{,}27$ lúc 22h) — Sim Core dùng hệ số giờ, bảng chỉ để UI/Giảng viên/BA.

**Nhất quán với peak concentration 17.1:** đỉnh của từng định dạng nằm trọn trong 1 buổi — Lẩu 18–21h $\subset$ Tối; Cà phê 7–9h $\subset$ Sáng, 14–17h $\subset$ Chiều; Cơm 11–13h $\subset$ Trưa; Phở 7–8h $\subset$ Sáng và 11h30–13h $\subset$ Trưa; riêng **Ăn vặt 14–19h vắt qua ranh giới 18:00** (4 giờ Chiều + 1 giờ Tối) — chấp nhận được vì Sim Core tính theo giờ. Kết quả đáng chú ý (dùng làm "aha" cho người chơi, Giảng viên duyệt): Phở dồn $100\%$ nhu cầu vào 2 buổi đầu ngày nên **không có doanh thu** Chiều/Tối dù Chiều là đỉnh chung ($\kappa_{Chiều}=0$ — mở cửa buổi chiều chỉ tốn định phí), Cơm $71\%$ trong 3 giờ Trưa (rủi ro công suất cao nhất, 18.7.6), Lẩu $69\%$ ở Tối (điều kiện để mở ca tối đủ người).

#### 18.7.3. Giờ mở/đóng cửa mặc định, khách chủ đạo, món theo buổi

$H^{open}_f$ là tập giờ mở mặc định; **cửa sổ đỉnh $W_f$ phải $\subset H^{open}_f$** (V-18-6). Mọi số là `[GIA DINH]`, người chơi đổi được (khác biệt — xem DEC-122 ở 18.7.6).

| `FnbFormat` | Mở–đóng mặc định ($H^{open}_f$) | Khách chủ đạo theo buổi (từ phân khúc 2.8) | Món/thực đơn theo buổi (cờ `AvailablePeriods`) |
| :--- | :--- | :--- | :--- |
| Quán lẩu | 11:00–23:00 | Trưa: NV văn phòng (nhóm nhỏ); Tối: nhóm bạn/gia đình/SV "sống ảo" | Set trưa (nồi nhỏ, ticket thấp) khác set tối (nồi nhóm, ticket cao) |
| Quán nước/Cà phê | 06:00–22:00 | Sáng: NV văn phòng + dân cư; Trưa: NV; Chiều: SV (làm việc/học nhóm); Tối: SV sống ảo | Sáng: cà phê + bánh/ăn sáng nhẹ; Chiều: trà/đồ lạnh; Tối: đồ uống + snack |
| Quán ăn vặt | 10:00–22:00 (biến thể **xe đẩy/vỉa hè**: 14:00–22:00, xem dưới) | Chiều: SV (tan học); Tối: SV + dân cư | Món chiên/nướng (Chiều–Tối); nước giải khát nhiều hơn buổi trưa nóng |
| Quán cơm | 10:00–21:00 | Trưa: NV văn phòng + SV tiết kiệm; Tối: dân cư/gia đình | Cơm phần trưa (định suất cố định, portion costing) vs cơm tối ít món hơn; hết suất trưa ⇒ INC-02 |
| Phở văn phòng | 06:00–14:00 | Sáng 7–8h và Trưa 11h30–13h: NV văn phòng (kiên nhẫn thấp: $T_{pat}\times0{,}6$, 2.8) | Phở bò/gà (cả hai buổi); đóng sau 14h (hết nước lèo) |
| `Freeform` | do người chơi (mặc định $h$ của 2.3, không áp $H^{open}$ mặc định) | Theo 2.8 | Tự do |

**Biến thể vỉa hè (DEC-116 "hàng ngoài phố chỉ chiều–tối"):** Ăn vặt xe đẩy là một **hồ sơ định dạng riêng** mở 14:00–22:00; nhu cầu rơi ngoài giờ mở được chuẩn hóa dồn tỷ lệ vào giờ mở (vì đây là đặc tính *cấu trúc* của hồ sơ, chọn một lần như DEC-080): $h_f^{vỉa\ hè}=h_f/\sum_{hr\in14\text{–}21}h_f$ ⇒ $share$ Chiều $52{,}5\%$, Tối $47{,}5\%$ ($\kappa=1{,}62$ / $1{,}47$). Ngược lại, **nếu người chơi tự rút ngắn giờ mở của hồ sơ có sẵn thì nhu cầu giờ đóng bị MẤT, không dồn sang giờ mở** (chống exploit X6): $\mathbb E[\text{DT}]$ giảm theo $\sum_{hr\ đóng}h_f$ trong khi định phí tháng giữ nguyên; giờ mở thêm ngoài $H^{open}_f$ chỉ nhận $e^{-3}\approx5\%$ trọng số (clamp $Fit=-3$) — "mở đêm" của quán cơm/phở gần như vô ích, đúng thực tế.

**Giờ đóng cửa trong mô phỏng:** quán đóng bị loại khỏi $C_i$ (tập xem xét) — intent vẫn được sinh (bảo toàn T0) nhưng chọn quán mở khác hoặc $U_0$ (ghi `LostSale: ShopClosed`, KPI, không Ledger). Hệ quả cạnh tranh: **quán mở khi đối thủ đã đóng thu thêm thị phần MNL** (mẫu số nhỏ lại) — hợp lý và phải có trong oracle (T10: MNL tính theo giờ với tập quán đang mở). Khách đang ăn lúc đóng cửa: ngừng nhận đơn mới ở $T_{close}-t_{last}$ (`LastOrder`, mặc định $=t_{prep}$ của định dạng), phục vụ nốt đơn dở (cùng cơ chế WIP, 18.3.1).

**Ca nhân viên theo buổi (gợi ý UI, không ép):** $c_{req,b}=\lceil\lambda_{shop,b}^{peak}\,t_s^{eff}/\rho_{target}\rceil$, $\rho_{target}=0{,}85$ (ngưỡng cảnh báo 3.4), $\lambda^{peak}_{shop,b}$ = giờ cao nhất trong buổi. Ví dụ Quán ta Khu ĐH thứ Tư, Chiều 16:00: $\lambda_{shop}=0{,}294$/phút, $t_s^{eff}=1{,}957$ ⇒ $a=0{,}576$, $c_{req}=\lceil0{,}576/0{,}85\rceil=1$ (mặc định $c_b=2$ cho $\rho=0{,}29$ — dư người ở quy mô $\varphi=0{,}44$; xem câu hỏi mở c).

#### 18.7.4. Phân khúc khách và giỏ hàng theo buổi (chuẩn hóa — không đổi cơ cấu ngày)

*Ma trận hạt giống cơ cấu phân khúc theo buổi* (SV tiết kiệm / SV sống ảo / NV văn phòng / Dân cư / Vãng lai, `[GIA DINH]`):

| Buổi | SV tiết kiệm | SV sống ảo | NV văn phòng | Dân cư/gia đình | Vãng lai |
| :--- | :--- | :--- | :--- | :--- | :--- |
| Sáng | 30% | 8% | 38% | 20% | 4% |
| Trưa | 38% | 10% | 40% | 6% | 6% |
| Chiều | 52% | 25% | 9% | 8% | 6% |
| Tối | 42% | 21% | 10% | 19% | 8% |

Vì cơ cấu ngày phải giữ $42/18/22/12/6\%$ (2.8) — trung bình theo $h$ của ma trận trên xấp xỉ khớp trong ±3 điểm % — Tech Lead **chuẩn hóa bằng IPF/Sinkhorn** (lặp co giãn hàng–cột) để cả biên theo buổi (mỗi hàng $=100\%$) và biên theo phân khúc (trọng số $h$) khớp chính xác. Hệ quả kinh tế dùng sẵn cơ chế 2.8: NV văn phòng giờ trưa có $\beta_W\times1{,}9$, $T_{pat}\times0{,}6$ (nhạy chờ ⇒ balking/renege cao đúng lúc quán đông nhất), SV chiều nhạy giá $\beta_P\times1{,}35$.

*Hệ số giỏ theo buổi* $a_b$ (nhân vào $p_i$ của 18.1.4) hạt giống: Sáng $0{,}90$, Trưa $1{,}00$, Chiều $0{,}95$, Tối $1{,}107$ — rồi **chuẩn hóa theo từng định dạng** $a_b\leftarrow a_b/\sum_bshare_{f,b}a_b$ để $\mathbb E[p_i]=p_j$ đúng (đồng nhất thức oracle của 18.1.4/T5 không đổi). Tối cao hơn vì bữa nhóm/gia đình, Sáng thấp vì ăn nhẹ.

#### 18.7.5. Mật độ đi phố theo buổi & cuối tuần

**Theo buổi (đã có trong mô hình — suy trực tiếp từ $h$):** ví dụ Khu ĐH thứ Tư ($I_{street,day}=800$, $d=0{,}98$ ⇒ $784$ intent/ngày; $F_{ped}=\text{intent}\times s_{walk}/\iota=\times2{,}43$):

| Buổi | Intent/giờ | Người đi đường $F_{ped}$/giờ (gồm khách không mua) |
| :--- | :--- | :--- |
| Sáng (TB) | $784\times0{,}182/6=23{,}8$ | $\approx58$ |
| Trưa | $784\times0{,}170/3=44{,}4$ | $\approx108$ |
| Chiều | $784\times0{,}325/4=63{,}7$ | $\approx155$ (đỉnh 16h: $74{,}5\to181$) |
| Tối sớm 18–21:59 | $784\times0{,}275/4=53{,}9$ | $\approx131$ |
| Đêm khuya 22–04:59 | $784\times0{,}048/7=5{,}4$ | $\approx13$ |

Hệ quả cho cảnh (DEC-116): mật độ và loại khách khác nhau rõ giữa buổi; $\nu_{vis}$ (18.1.3) có thể nhân thêm **theo buổi** cho hình ảnh nhưng vẫn chỉ cosmetic (T1).

**Cuối tuần — đã có / chưa có:** *Đã có:* hệ số $d$ theo thứ (2.4: T6 $1{,}22$, T7 $1{,}12$, CN $0{,}79$) nhân đều lên mọi giờ, và $s$ (2.5), $\omega$ (2.6). *Chưa có trong 2.4:* **hình dạng giờ** khác ở cuối tuần (2.4 chỉ ghi định tính "Thứ Bảy lệch sang trưa–chiều"). Bổ sung tùy chọn (**mặc định TẮT**, bật ở playtest; tắt ở chế độ oracle trung tính để không đổi T0): hệ số lệch theo buổi $\tau_{wk,b}$ nhân lên $h$ trong buổi rồi chuẩn hóa $\sum=1$ (bảo toàn tổng ngày $d$):

| Ngày | $\tau$ Sáng | Trưa | Chiều | Tối | Kiểm tra $\sum_b(\sum h)\tau$ |
| :--- | :--- | :--- | :--- | :--- | :--- |
| Thứ Bảy `[GIA DINH]` | $0{,}85$ | $1{,}10$ | $1{,}10$ | $0{,}93$ | $0{,}1547+0{,}1870+0{,}3575+0{,}3004=0{,}9996\approx1$ ✓ |
| Chủ Nhật `[GIA DINH]` | $0{,}90$ | $1{,}15$ | $0{,}95$ | $1{,}03$ | $0{,}1638+0{,}1955+0{,}3088+0{,}3327=1{,}0008\approx1$ ✓ |

Cuối tuần cũng dịch cơ cấu phân khúc: SV sống ảo $\times1{,}2$, dân cư/gia đình $\times1{,}3$, NV văn phòng $\times0{,}4$ (rồi IPF). Cả hai là `[GIA DINH]` ±50%, **chưa có nguồn** — cần playtest/dữ liệu.

#### 18.7.6. Xác nhận đối chiếu DEC-105 khi tải theo buổi — DEC-122

**Kết luận: §18.5 vẫn đúng**, vì buổi chỉ là phân hoạch của 24 giờ (mọi $h_f(hr)$, $\kappa$ tính từ cùng một $h_f$); các test T0–T9 giữ nguyên ở độ phân giải giờ. Ba bổ sung:

1. **Bảo toàn theo buổi (T10):** với mọi $f,b$: số khách vào quán $f$ trong buổi $b$ có kỳ vọng $=\Pr_{ngày}(j)\cdot I\,d\,s\,\omega\cdot share_{f,b}$ (khi các quán khác luôn mở và $Fit$ đã nằm trong $share$); tổng 4 buổi $=$ tổng ngày (chế độ D: $\pm1$ khách/buổi; S: $3\sqrt{E/M}$). Quán đóng: intent rơi giờ đóng vào `LostSale: ShopClosed`, tổng intent vẫn $=I\,d\,s\,\omega$ (T0).
2. **Oracle MNL theo giờ có tập quán mở (T10b):** $\Pr(j\mid C^{open}_{hr})$ tính theo từng giờ; tổng hợp lên buổi bằng trọng số $h_f$ (không dùng $\Pr$ trung bình ngày).
3. **Độ phân giải của oracle công suất — phát hiện:** `HourlyKitchenOracle` phải chạy theo giờ (hoặc tick), **không được** thay bằng oracle theo buổi. Nhờ tính lồi của $(\cdot)^+$, cùng công suất $C$ thì $\underbrace{L_{ngày}}_{(\sum x)^+}\le L_{buổi}=\sum_b\big(\sum_{hr\in b}x_{hr}\big)^+\le L_{giờ}=\sum_{hr}x_{hr}^+$, với $x_{hr}=D_{hr}-C$; kết hợp định lý 18.5.3 ($L_H\le L_m$ khi $C$ dimension theo đỉnh) ta có chuỗi $L_{buổi}\le L_H\le L_m$ — **oracle buổi là cận dưới yếu, che mất tràn công suất ở đỉnh**. *Ví dụ số (Lẩu mở rộng 140%, giờ mở 11–23h):* nhu cầu Tối $=1{,}4\times150\text{ đơn}\times68{,}9\%=144{,}7$ đơn-tương-đương/ngày; công suất buổi Tối (18–22:59, 5 giờ) $=C\times5=30\times5=150$ ⇒ $\rho_{Tối}=96\%<1$ ⇒ **$L_{buổi}=0$**, trong khi oracle giờ cho $12$/giờ $\times$ (3 giờ đỉnh $-\,25/60$) $\approx31$ đơn/ngày (18.5.3-3). Đỉnh 18–21h bị "pha loãng" bởi 2 giờ vắng 21–23h trong cùng buổi. **Quy tắc:** buổi chỉ dùng để *gộp báo cáo* kết quả sự kiện (cộng $\Delta_{công\ suất}$ theo buổi sau khi đã tính theo giờ).
4. **Cơm/Phở (đỉnh hẹp trong 1 buổi):** cửa sổ đỉnh hẹp hơn buổi (Cơm $2$ giờ trong Trưa $3$ giờ) nên sai lệch khi gộp buổi lớn hơn nữa: $\rho_{Trưa}=\dfrac{N_{Trưa}}{C\times3}$ thấp hơn $\rho_{đỉnh}$ cỡ $|W|/|buổi|=2/3$ — luôn báo cáo $\rho$ **theo giờ đỉnh**, không theo buổi.
5. **Công thức tháng 17.6 vẫn là oracle tải-phẳng** (fixture $h\equiv$ phẳng ⇒ mọi buổi cùng mật độ $1{,}0\times$): thêm kiểm tra T7 với fixture phẳng **theo buổi** (cả 4 buổi cùng $\rho$) — kết quả phải khớp 17.6 như cũ.

| # | Kiểm thử mới | Oracle | Dung sai |
| :--- | :--- | :--- | :--- |
| **T10** | Nhu cầu theo buổi × định dạng | $share_{f,b}$ (18.7.2); $\sum_b=1$ | D: $\pm1$/buổi; S: $3\sigma$; $\|share_{thực}-share_{f,b}\|\le5$ điểm % (như T9) |
| **T10b** | MNL theo giờ có tập quán mở | $\Pr(j\mid C^{open}_{hr})$ | như T2 |
| **T11** | Bảo toàn khi đổi ranh giới buổi | Đổi `PeriodBoundaryMinutes` $\pm60$ phút ⇒ $\Delta$ Ledger $=0$, $\Delta$ nhãn gộp $\ne0$ | **0 đ** |
| **T12** | Oracle buổi không được dùng cho công suất | $L_{buổi}\le L_{sim}$ và $L_{buổi}\le L_H$ (tầng C); với Lẩu 140%: $L_{buổi}=0<L_H\approx31$/ngày | không dung sai |

**Chống exploit (X6):** rút ngắn giờ mở không dồn nhu cầu sang giờ còn mở (18.7.3); đồng hồ lấy từ `GameClock` của Sim Core (DEC-119) — client không tự suy buổi ⇒ không thể đổi hệ quả bằng chỉnh đồng hồ máy; tạm dừng/tăng tốc tập lái (DEC-118) không đổi xác suất theo tick nên không đổi số ngày game.

**Validation bổ sung:** **V-18-6:** `PeriodBoundaryMinutes` tăng dần, phủ kín 1.440 phút, mỗi mốc $\pm60$ phút quanh mặc định; mọi $W_f\subset H^{open}_f$; $\sum_bshare_{f,b}=1\pm10^{-6}$ cho mọi $f$; $\sum_b(\sum_{hr\in b}h)\kappa_{f,b}=1\pm10^{-6}$.

**Yêu cầu gửi Tech Lead:** (1) hàm thuần `PeriodOf(minuteOfDay)` dùng đúng bảng DEC-120, trả về trong `GameClock{day, minuteOfDay, period}` (DEC-119); (2) lưu bảng $h_f(hr)$ 24 phần tử **tính sẵn** cho từng `FnbFormatProfile` (ppm, $\sum=10^6$ như 2.3) thay vì tính từ $pc_f$ mỗi tick; (3) cờ `AvailablePeriods` trên `MENU_ITEM`; (4) `HourlyKitchenOracle` ở độ phân giải giờ (T12 chặn dùng oracle buổi); (5) `LostSale: ShopClosed` là KPI, không Ledger.

**Câu hỏi mở bổ sung** (`[CHỜ CHỦ DỰ ÁN]` — không tự chốt; (c)=O-1, (d)=O-2 và O-3; mặc định BA có hiệu lực, `06` §5): (c) với $\varphi=0{,}44$ thì $\lambda_{shop}$ mỗi quán chỉ ~190 khách/ngày (~5.600 đơn/tháng thứ Tư) — cao hơn baseline "3.500 ly/tháng" của 4.4 và thấp hơn công suất mặc định $c_b=2$ cần: cần BA/Economist thống nhất lại baseline sau playtest (không ảnh hưởng đối chiếu DEC-105 vì cả hai phía cùng dùng $\varphi$); (d) hình dạng giờ cuối tuần $\tau_{wk,b}$ và cơ cấu phân khúc theo buổi chưa có nguồn — cần dữ liệu/playtest; (e) Giảng viên duyệt "bài học" từ việc Phở/Cơm mất toàn bộ doanh thu buổi chiều–tối.

---

### 18.8. Đồng bộ theo `06_doi_chieu_pho_song_dong.md` (v0.10.2) — trả lời việc E-1..E-12 và các ô `[CHỜ ECONOMIST]`

Mục này chỉ **thêm số/quy tắc** còn thiếu; không đổi công thức nào của 18.1–18.7 ngoài hai làm rõ ở 18.8.6 (C-63).

#### 18.8.1. Thời hạn phản ứng của từng sự cố (BR-053; E-4, I-1)

`responseWindowTicks` = số tick game kể từ lúc thẻ sự cố xuất hiện mà người chơi còn đòn bẩy hiệu quả; `DefaultResponse` = điều xảy ra nếu người chơi không làm gì (kết thúc/leo thang). **INC-01 là số chính thức cho VS1; các dòng khác là đề xuất `[GIA DINH]` (P2).**

| Mã | `responseWindowTicks` | `DefaultResponse` (không can thiệp) | Ghi chú |
| :--- | :--- | :--- | :--- |
| **INC-01** | **30** | "Không làm gì": hết 30 tick ⇒ quyết định tự động; sự cố kết thúc khi **10 phút liên tiếp không còn lượt bỏ về nào** (và đã sống ≥30 tick) — **[v0.10.4 thay thế ~~"khi hàng $<L_{tol}$ liên tục 10 phút"~~; chi tiết 18.10.3]** | **Chính thức (VS1).** 30 phút ≈ 4 lần $T_{pat}$ (7 phút): quá thời gian đó khách đã bỏ gần hết, đòn bẩy (thêm người) hết tác dụng. 1 tick = 6 s thực ở shard online (1 giờ game = 6 phút thực) ⇒ 30 tick = **3 phút thực**; (10 tick = 1 phút thực — không đủ để đọc thẻ, chọn, xác nhận) |
| INC-02 | 60 | "Không mua gấp": món hết cho tới đợt nhập kế tiếp | đủ thời gian mua gấp (L5) trước khi cao điểm qua |
| INC-03 | 20 | "Chấp nhận": 55% khách tự đổi tiền mặt | $\approx$ thời lượng PERT(10;20;45) của mất mạng |
| INC-04 | 45 | "Không làm gì" (đỉnh tự tan sau $D$) | $=$ cận trên $D$ |
| INC-05 | 120 | "Không thay thế": thiếu 1 người đến hết ca | gọi thời vụ cần ≤ 2 giờ |
| INC-06 | 30 | "Không làm gì" ($T_{cancel}$ tự hủy ở 25 phút) | $\approx T_{cancel}+5$ |
| INC-07 | 1.440 (1 ngày) | "Bỏ qua": $r_i=0{,}25$, $Rep$ ↓ | độ trễ uy tín tính theo ngày |
| INC-08 | 240 | "Không khuyến mãi lại" | $=$ mode của $D$ |
| INC-09 (tắt) | 360 | "Không sửa gấp" | $=$ cận trên PERT sửa chữa |

**INC-08 (I-2):** tham số đã ghi ở bảng 18.4 (hazard $2{,}1\times10^{-4}$/tick/quán NPC; $\delta\sim\text{PERT}(10;15;25)\%$; $D\sim\text{PERT}(120;240;480)$ phút; phạm vi = quán cùng phố; chỉ KPI, không Ledger).

#### 18.8.2. Độ trễ uy tín bất đối xứng (E-5, I-3) — chốt: **bất đối xứng**

$$Rep\leftarrow Rep+\alpha\,(r_i-Rep),\qquad \alpha=\begin{cases}\alpha^{\downarrow}=0{,}02 & r_i<Rep\\ \alpha^{\uparrow}=0{,}01 & r_i\ge Rep\end{cases}$$

(thay cho $\alpha_{rev}=0{,}01$ đối xứng của 18.2d; $\alpha^{\uparrow}=\alpha_{rev}$ cũ). Hệ quả đo được: một đánh giá xấu ($r=0{,}25$) ở $Rep=0{,}80$ làm $Rep$ giảm $0{,}02\times0{,}55=0{,}011$; phục hồi bằng đánh giá nền ($r=0{,}80$) mỗi lần chỉ $+0{,}01\times(0{,}80-Rep)$ — phục hồi chậm hơn sụt giảm cỡ 2×, và **tiệm cận dần** (không bao giờ vượt $0{,}80$ vì $r_i\le0{,}80$ trong thiết kế). Giảng viên giữ lời KN-52(c) "giảm nhanh hơn phục hồi" (L-8).

**Giữ trung tính oracle:** chế độ oracle trung tính (18.2) dùng $\alpha^{\downarrow}=\alpha^{\uparrow}=0{,}01$ (đối xứng) để $Rep\equiv Rep_{ref}$ khi không sự cố; chế độ chơi dùng bất đối xứng. Khi không sự cố, $r_i\le0{,}80=Rep_{ref}$ nên cả hai chế độ cho $Rep\in[0{,}79;0{,}80]$ ($|\beta_R\Delta Rep|\le0{,}009$ hữu dụng — nhỏ hơn dung sai T2).

#### 18.8.3. Trần của Giảng viên không làm méo phân phối kinh tế (E-12, I-5)

Trần Giảng viên (`02` §30.6.3/§30.9: đang dạy $\le1$, đang hoạt động $\le2$, giãn cách $\ge1$ tuần game) và trần Economist ($K=2$ sự cố lớn: INC-04, 05, 09, mất mạng) **tương thích** vì:

1. **Teaching Director chỉ đổi *thứ tự hiển thị/thời điểm bật* (`enabled`) theo bậc U0..U5; không được đổi hazard, seed, hay bỏ mẫu** một sự cố đã bật (giữ X3/X4). Sự cố phái sinh (INC-01, 02, 07) **không bao giờ bị chặn** — Director chỉ giới hạn việc *gắn thẻ dạy*.
2. **Trần $K=2$ không ràng buộc trên thực tế:** tỷ lệ chiếm dụng thời gian: INC-04 $\approx0{,}25\times20/960=0{,}5\%$; INC-05 $\approx0{,}12\times360/960\approx4{,}5\%$; mất mạng $\approx0{,}048\times20/960=0{,}1\%$ ⇒ xác suất 3 sự cố lớn đồng thời $\approx0{,}005\times0{,}045\times0{,}001\approx2\times10^{-7}$ tick. Do đó cap không "nuốt" mẫu nào có ý nghĩa ⇒ **tần suất kỳ vọng/ngày không đổi** so với bảng 18.4.
3. Giãn cách $\ge1$ tuần giữa lần mở INC-02 và INC-03 là lịch **bật** (`enabled`), không đổi tần suất khi đã bật.

#### 18.8.4. Dung sai $\varepsilon$ cho BR-048 / tầng B (E-8; B-1)

Với $E$ = kỳ vọng (khách vào/đơn) theo oracle, $M$ = số hạt giống:

| Chế độ | Đại lượng | $\varepsilon$ (cổng PASS nếu $\lvert\text{sim}-\text{oracle}\rvert\le\varepsilon$) |
| :--- | :--- | :--- |
| **D** (xác định) | Số khách/đơn mỗi ngày, mỗi buổi | **±1** khách |
| D | CM/Ledger mỗi ngày | $\le2$ VNĐ $\times N_{đơn}$ (DEC-090) $+\,\Delta_{WIP}$ (18.8.6) |
| **S** (1 hạt giống) | Số khách/đơn | $\varepsilon_S=\max(\lceil3\sqrt E\rceil,\,3)$ — ví dụ fixture VS1 $E=160$: **±38** (±24%) — chỉ dùng cho smoke test |
| **S** ($M\ge100$ hạt giống, so trung bình) | Số khách/đơn | $\varepsilon=\max(\lceil3\sqrt{E/M}\,\rceil,\,1)$ — $E=160,M=100$: **±4** (±2,4%) |
| S | CM tương đối | $\varepsilon_{CM}=3\sqrt{(1+CV^2)/(E\,M)}$, $CV^2=0{,}06$ `[GIA DINH]` (giá giỏ LogNormal $\sigma=0{,}2$ + phí) — $M=1$: ±24%; $M=100$: **±2,4%** |
| S | $W_q$, thị phần | như T6, T2 (18.5.4) |
| **S, có điều kiện theo tình huống** (**[v0.10.5]**, 18.11.7) | Số khách/đơn mỗi ngày khi oracle dùng **đúng vector tình huống đã ghi** $(I_{eff}$ của ngày$)$ | như hai dòng S trên ($\varepsilon_S$, $\varepsilon$ với $M$ hạt giống): **không nới** |
| **S, không điều kiện** (kiểm bộ sinh, không kiểm engine) | Số khách/ngày so với kỳ vọng $\mathbb E[I_{eff}]$ trên toàn phân phối tình huống | $\varepsilon=3\sqrt{(E+CV_\Omega^2E^2)/(M\,n_{ngày})}$, $CV_\Omega=0{,}91$ (đo, 18.11.3). Ví dụ $E=160$, $M=100$, $n=1$ ngày: **±44 (28%)** — so với ±4 khi có điều kiện; $n=30$ ngày: ±8 (5%) |
| S, tần suất lớp ngày ($\rho_{đỉnh}$, ngày cao điểm, INC-01) | Tỷ lệ theo bảng 18.11.3 | nhị thức $3\sqrt{p(1-p)/M_{người}}$ với **đơn vị = người chơi** ($M_{người}\ge2.000$), không phải ngày (các ngày của một công ty tương quan qua $N_{region}$ và lưới lịch) |
| D (F1/F2/F3, `ScenarioMode=Fixed`) | Oracle tất định | **giữ nguyên toàn bộ** (±1 khách/ngày; ±2 VNĐ/đơn): $\nu=1$, $\Delta I=0$, $\omega_{ord}=1$, hạt giống legacy |

**[v0.10.5] Quy tắc chọn dung sai ở chế độ S:** (1) mọi kiểm thử của **engine** (T0–T22) chạy **có điều kiện**: bộ sinh ghi vector tình huống của từng ngày vào luồng sự kiện (`ScenarioDrawn`), oracle đọc vector đó nên phương sai tình huống bị loại — dung sai không đổi. (2) Chỉ kiểm thử của **bộ sinh** (T-S1..T-S8, 18.11.7) dùng dung sai không điều kiện ở trên. (3) Không bao giờ so trung bình $M$ hạt giống của engine với oracle không điều kiện: sai số kỳ vọng ±28% không phát hiện được lỗi nào.

BR-048(a) "không mất khách" kiểm bằng **chế độ D** (±1); BR-048(b) đối chiếu tiền kiểm bằng D (±2 VNĐ/đơn) và S ($M\ge100$).

#### 18.8.5. Đóng cửa: `T_grace`, `lastOrderMinutes`, `PaymentTiming`, giờ mở Lẩu (E-8; O-6)

- **`T_grace` = 25 phút** (= $T_{cancel}$, 1.4). Tại $T_{close}$: không nhận khách mới (đã ngừng nhận đơn từ $T_{close}-lastOrderMinutes$); vé/khách còn đang chờ được phục vụ tới $T_{close}+T_{grace}$; hết hạn mà chưa được phục vụ ⇒ `Reneged(cause=ShopClosed)` (trước `PrepStarted`: không bút toán; sau: L1). Khách `AfterDwell` đã được phục vụ ăn nốt tới $\min(\text{hết }t_{dwell},\,T_{close}+45)$ rồi thanh toán.
- **`lastOrderMinutes`** `[GIA DINH]` (= xấp xỉ $t_{prep}$ + đệm): Lẩu **45**, Cơm **20**, Phở **15**, Cà phê **15**, Ăn vặt **10**, `Freeform` **15**.
- **`PaymentTiming` (O-6, xác nhận):** `AtPickup` = Cà phê, Ăn vặt, Phở, `Freeform`; `AfterDwell` = Lẩu, Cơm — trường mới của `FnbFormatProfile` do Economist cung cấp giá trị. Ledger vẫn ghi tại `PaymentCompleted` (18.3.1).
- **Giờ mở Lẩu = 11:00–23:00 (xác nhận 18.7.3).** Mặc định "đóng đến chiều/mở 17:00" của Designer **không dùng**: Lẩu có $share$ Trưa 13,3% và Chiều 17,8% ngày (18.7.2); mở 17:00 sẽ làm mất 31% nhu cầu ngày mà vẫn trả định phí. Cà phê 06–22h, Ăn vặt 10–22h (vỉa hè 14–22h), Cơm 10–21h, Phở 06–14h không đổi.

#### 18.8.6. Quy tắc `dayIndex`, ranh giới buổi, dung sai nhu cầu theo buổi (E-9)

**Xác nhận bằng văn bản:** ranh giới 4 buổi của **DEC-120 đã chốt** (05:00 / 11:00 / 14:00 / 18:00) và quy tắc ngày kế toán dưới đây là **cuối cùng**; BA bỏ nhãn `[CHỜ ECONOMIST]` ở BR-058/059.

1. $\text{dayIndex}=\lfloor tick/1440\rfloor$ (ngày lịch 00:00–23:59, trùng `GameCalendar.DayIndex` mà `PostFnbSale` đã dùng).
2. Khóa gộp báo cáo = `(dayIndex, period(minuteOfDay))`; **Tối của ngày $D$** gồm 00:00–04:59 **và** 18:00–23:59 của chính $D$ (hai đoạn không liền; HUD vẫn hiển thị liền mạch, `day` tăng tại 00:00 — DEC-149 của BA).
3. **Mỗi loại sự kiện thuộc ngày theo tick của chính nó:** `CustomerSpawned/EntryDecision/LostSale` theo tick sinh/vào; **Ledger theo tick của `PaymentCompleted`**. Đơn vào 23:50 ngày $D$, trả 00:05 ngày $D+1$: cầu tính ở $D$, doanh thu ở $D+1$ ⇒ $\Delta_{WIP}(D)>0$, $\Delta_{WIP}(D+1)<0$, **tổng trên các ngày liên tiếp $=0$**.
4. Hệ số ngày $d,s,\omega$ khóa theo **dayIndex của tick sinh**: 01:00 sáng thứ Bảy dùng $d_{T7}$ (không dùng $d_{T6}$ của "đêm hôm trước"). Sai lệch $<0{,}1\%$ vì $\sum_{hr=0}^{4}h=0{,}3\%$ — chấp nhận.
5. Giờ đóng vắt qua nửa đêm chỉ cho phép ở `Freeform`; các định dạng mặc định đóng $\le23{:}00$.
6. **[BỊ THAY THẾ MỘT PHẦN bởi 18.9 (v0.10.3) — đồng hồ kiên nhẫn chạy từ `EnterConfirmed` đến `PrepStarted`, gồm cả chờ ghế và lúc ở quầy gọi món; $T_i=T_{min}+\text{Exp}$]** Làm rõ reneging (C-63i): điều kiện bỏ hàng $W>T_i$ của 3.3 đo trên **thời gian chờ trước `PrepStarted`** ($W_q^{thực}$, từ khi vào hàng tới khi bắt đầu được phục vụ). Sau `PrepStarted`, khách chỉ bỏ về khi tổng thời gian chờ $>T_i+t_{prep}$ (hiếm, ⇒ L1). *Lý do:* nếu đo cả thời gian chế biến thì với $T_{pat}=7$ phút và $t_{prep}=2{,}5$ phút, khoảng $1-e^{-2{,}5/7}\approx30\%$ khách bỏ về **ngay cả khi hàng rỗng** — phi thực tế và làm INC-01 kích hoạt vô cớ. Câu "$W_{thực}$" trong 18.3.2(2), 18.2d và INC-01/INC-07 (18.4) đọc theo quy tắc này.

**Dung sai nhu cầu theo buổi (T10, thay cho "±5 điểm %" ở 18.7.6 khi $\Pr_{MNL}$ lớn):** oracle là MNL **theo giờ** (T10b) gộp lên buổi: $\mathbb E[N_b]=\sum_{hr\in b}\Lambda^{walk}_{hr}\Pr_{hr}$. Chế độ D: **±1 khách/buổi/quán**. Chế độ S: $\varepsilon_b=\lceil3\sqrt{E_b/M}\rceil$. Kiểm $|share_{thực}-share_{f,b}|\le5$ điểm % (T9) **chỉ áp dụng khi $\Pr_{MNL,hr}\le0{,}3$ ở mọi giờ** (tập nhiều quán); với quán duy nhất bão hòa (C-63ii: $\beta_F=\tau$ chỉ chính xác ở bậc nhất, $\Pr$ lớn làm $Fit$ bị "nén") dùng bảng kỳ vọng theo giờ của fixture ở 18.8.7 (daily tổng thấp hơn trung tính ≈ 6%: $160$ so với $170$ khách/ngày).

#### 18.8.7. Bảng số fixture VS1 — `Beverage` (Quán nước/Cà phê), Khu ĐH, thứ Tư (E-8; ký xác nhận REQ-TL-ECO-02)

Cấu hình: $d=0{,}98$ (thứ Tư), $s=1$, $\omega=1$, $n_{street}=1$, **1 nhân viên kiêm quầy gọi/pha/thu**, chỉ khách đi bộ (Delivery tắt ở VS1; $s_{walk}=0{,}729$). **Ghi chú $N_{region}$:** mặc định khu ĐH $N=8\Rightarrow\varphi=1/9$, $\rho_{đỉnh}\approx0{,}33$ — INC-01 không tự phát sinh; fixture **ép** $N_{region}=4\Rightarrow\varphi=0{,}2$, $I_{street,day}=1.800\times0{,}2=360$ (`[GIA DINH]`, để INC-01 xảy ra ở cao điểm đúng DEC-147; đổi chỉ bằng `rulesetVersion` mới). **[v0.10.4]** Mặc định $N=8$: INC-01 chỉ 3% số ngày (không tự phát sinh — đúng); $N=4$ giữ làm fixture **nghiệm thu cơ chế phát sinh** (40%/74% ngày thứ Tư/Sáu, bảng dưới); fixture **dạy học/replay** có thêm tầng $N_{region}=3$ — xem 18.10.4.

| Tham số | Giá trị | Nguồn |
| :--- | :--- | :--- |
| `FnbFormat` / `PaymentTiming` | `Beverage` (Quán nước/Cà phê) / `AtPickup` | 17.1, 18.8.5 |
| $Ticket_f=p_{ref}=p_j$ | $50.000$ VNĐ ($\bar p_{region}=36.000\Rightarrow$ hệ số 1) | DEC-089 |
| $t_{prep,f,dinein}$ | **2,5 phút** $=t_s^{eff}\,(1{,}957)+t_c\,(0{,}55)$ | 17.6.2, 3.1 |
| $c_{kitchen}$ | **1** (1 nhân viên; không dùng công thức 18.5.3 vì nhân sự cố định ở fixture). Công suất đỉnh $=1\times60/2{,}5=24$ đơn/giờ | 18.5.3 |
| $t_s$ / $\sigma$ / $\gamma_L$ / $\phi$ | $1{,}8$ / $0{,}92$ / $0$ / $0$ | 1.4 |
| $\theta_{f,dinein}$ / $\theta_{takeaway}$ | $1{,}00$ / $0{,}95$ | 17.6.2 |
| $T_{pat}$ / $\theta_{balk}$ / $L_{tol}$ / $T_{cancel}$ | $7$ phút / $0{,}20$ / $4$ / $25$ phút | 1.4 |
| $\tau_f=\Pr(takeaway\mid walk)$ | $0{,}30$ | 18.3.3 |
| $W_f$ / $pc_f$ / $H^{open}_f$ | 07–09h & 14–17h / $35{,}00\%$ / 06:00–22:00 | 18.2c, 18.7.3 |
| $\mu_m$: QR / thẻ; $\eta$ | $110$ / $210$ bp; $\eta=5.500$ bp (QR 44%, thẻ 11%, tiền mặt 45%) | 18.3.4 |
| `lastOrderMinutes` / $T_{grace}$ | $15$ / $25$ phút | 18.8.5 |
| $\beta_F,\beta_R,\beta_S$ | $1{,}0$ / $0{,}9$ / $0{,}15$ (tắt ở chế độ oracle trung tính) | 18.2 |
| Tập xem xét MNL | $\{$quán ta$\}$, $U_{ta}=+1{,}219$ (2.7), $U_0=0{,}55$ | 2.7 |

**`FitMilli[24]`** $=\text{round}(1000\cdot Fit_f(hr))$, $Fit=\ln(h_f/h)$ kẹp $[-3;+2]$, $h_f$: cửa sổ $0{,}07$/giờ (7,8,14,15,16h), dư $0{,}65/11=0{,}05909$/giờ (6,9–13,17–21h), đóng cửa $=-3000$:

| Giờ | 00–05 | 06 | 07 | 08 | 09 | 10 | 11 | 12 | 13 | 14 | 15 | 16 | 17 | 18 | 19 | 20 | 21 | 22–23 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `FitMilli` | −3000 | 1776 | 693 | 336 | 272 | 390 | 72 | −95 | 167 | 154 | −251 | −305 | −303 | −169 | −238 | −238 | 72 | −3000 |

**Giá trị kỳ vọng (oracle, chế độ trung tính trừ $Fit$; Tester tính tay lại):** $\Pr_{MNL}(hr)=e^{1{,}219+Fit}/(e^{0{,}55}+e^{1{,}219+Fit})$; khách đi bộ $=360\cdot h\cdot0{,}98\cdot0{,}729$.

| Giờ | Khách đi bộ/giờ | $\Pr_{MNL}$ | Khách vào/giờ | $\rho=\lambda\,t_{prep}$ ($c=1$) |
| :--- | :--- | :--- | :--- | :--- |
| 08:00 | 12,86 | 0,732 | 9,4 | 0,39 |
| 15:00 | 23,15 | 0,603 | 14,0 | 0,58 |
| **16:00 (đỉnh)** | **24,43** | **0,590** | **14,4** ($0{,}240$/phút) | **0,60** |

Ở 16:00 **[v0.10.4 — SỬA, thay số cũ ~~$W_q=\rho^2/(1-\rho)\,t_{prep}=2{,}25$ phút; $\mathbb E[W]=4{,}75$ phút; $\Pr(\text{bỏ})\approx28\%$; ≈0,67 lượt bỏ/10 phút; INC-01 ≈50% ngày thứ Tư, >95% thứ Sáu~~]**: $W_q(c=1)=\rho\,t_{prep}/(1-\rho)=0{,}6/0{,}4\times2{,}5=\mathbf{3{,}75}$ phút ($L_q=0{,}9$ người $=\lambda W_q=0{,}24\times3{,}75$ ✓ Little); $\mathbb E[W]=W_q+t_{prep}=\mathbf{6{,}25}$ phút; $W_{pre}=4{,}025$ phút. Theo giờ: 08:00 ($\rho=0{,}39$) $W_q=1{,}60$; 15:00 ($0{,}58$) $3{,}45$; 16:00 $3{,}75$ phút; thứ Sáu 16:00 ($\rho=0{,}75$) $7{,}50$ phút. $\Pr(\text{bỏ hàng})=\mathbf{13{,}95\%}$ (oracle có phản hồi, 18.10.2; dịch vụ mũ) / $\approx10{,}8\%$ (Erlang-4) / $\approx9{,}0\%$ (cố định) — **không** phải 25–28% (cận trên bỏ qua phản hồi). Lượt bỏ trung bình/10 phút ở đỉnh $=10\lambda\Pr=\mathbf{0{,}34}$ (mũ) / 0,26 (Erlang-4) / 0,22 (cố định). Vì bỏ về **tụ thành cụm** (hàng đang dài thì bỏ nhiều), cờ INC-01 ($\ge3$ lượt/10 phút) xuất hiện (mô phỏng độc lập 1.500 ngày, $c=1$, 1 nhân viên, kiên nhẫn $m=1$, cả ngày 06–22h theo $h$ và $Fit$ của bảng trên, luật kết thúc 18.10.3):

| Dịch vụ ($CV_s$) | thứ Tư ($\rho_{đỉnh}=0{,}60$): % ngày có ≥1 INC-01 / sự cố mỗi ngày | thứ Sáu ($\rho_{đỉnh}=0{,}75$): % ngày / sự cố mỗi ngày |
| :--- | :-: | :-: |
| Cố định (0; mặc định golden VS1.3) | 26% / 0,29 | 60% / 0,86 |
| **Erlang-4 (0,5; chế độ chơi)** | **40% / 0,49** | **74% / 1,23** |
| Mũ (1; chế độ oracle) | 70% / 1,10 | 93% / 2,29 |

`[GIA DINH]` $\pm$ cỡ 5 điểm % (mô hình kiên nhẫn $m=1$; engine dùng 5 phân khúc 2.8). **Kết luận:** nhận định cũ "≈50% / >95%" đúng ngẫu nhiên chỉ với dịch vụ mũ; với chế độ chơi (Erlang-4) tần suất thấp hơn (40%/74%) — hai sai số của v0.10.3 (W_q thấp 40%, P(bỏ) cao 80%) **ngược chiều** nên tần suất cờ không "bị đánh giá thấp" như báo cáo VS1.5 nêu; điều bị đánh giá thấp là **thời gian chờ** (3,75 chứ không phải 2,25 phút) và **độ dài sự cố** (18.10.3). **Khách vào theo buổi** (cả ngày $\approx160$): Sáng $34{,}9$ / Trưa $29{,}2$ / Chiều $51{,}3$ / Tối $44{,}2$ (21,9 / 18,3 / 32,1 / 27,7%) — khác $share_{f,b}$ của 18.7.2 (31,7/17,7/26,9/23,6%) vì $\Pr$ bão hòa (18.8.6).

**Ví dụ Tester tính tay (≥ 3, khu ĐH mặc định $\varphi=4/9$, 18.1.2):** $\Lambda_{tick}(16{:}00)=1{,}241$; $\Lambda^{walk}_{tick}=0{,}905$; $\Pr_{MNL}=23{,}7\%$ (2.7); $\Pr(balk)=15\%$ khi $L_{queue}=7$ (3.3). Các ví dụ này thuộc cấu hình $n_{street}=4$ của 18.1, **không** thuộc fixture $n_{street}=1$ ở trên.

---

### 18.9. Đồng hồ kiên nhẫn, chờ ghế, và `t_prep` khi quầy–bếp tách (v0.10.3 — chốt BUG-010 và spec gap #5, #7 của `src/TEST_REPORT_VS1_2_VS1_3.md`)

**Kết luận về ý đồ:** "chờ ghế không giới hạn" là **LỖI, không phải chủ ý** (trái 18.3.2(3): chờ ghế nằm *trong* giới hạn kiên nhẫn). Quy tắc dưới **thay thế** 18.3.2(1–3), 18.8.6(6) và công thức $T_i\sim\text{Exp}(1/T_{pat})$ ở 18.1.4 ở những điểm nêu rõ; mọi chỗ khác giữ nguyên.

#### 18.9.1. Đồng hồ kiên nhẫn — bắt đầu, dừng, và điều gì xảy ra khi hết (gap #5)

| Mục | Quy tắc chốt |
| :--- | :--- |
| **Bắt đầu** | Tại `EnterConfirmed`: khách đã qua quyết định vào quán (18.2) **và** kiểm tra balk tại cửa (3.3). *Không* bắt đầu "khi vào hàng" — vì chờ ghế (18.9.2) xảy ra **trước** hàng gọi món và phải nằm trong đồng hồ |
| **Chạy xuyên suốt** | Chờ ghế → chờ trong hàng → **đang ở quầy gọi món** (không tạm dừng: khách vẫn chưa nhận được gì) → chờ vé trong bếp |
| **Dừng** | Tại **`PrepStarted`** = khoảnh khắc nhân viên/bếp **bắt đầu làm món** (vé rời `KitchenQueue` bằng `DequeueNext`; Combined: bắt đầu giai đoạn pha chế sau khi gọi xong). **Không** phải lúc vé vào hàng `PrepTicketQueued` (khớp 17.6.4: vé chưa `DequeueNext` ⇒ chưa tốn $c_{ing}$) |
| **Độ dài** | $T_i=T_{min}+\text{Exp}\big(\text{mean}=m^{seg}_{pat}T_{pat}-T_{min}\big)$, $T_{min}=1{,}5$ phút `[GIA DINH]`, **trần $T_{wait,max}=45$ phút** (kẹp). Giữ nguyên **trung bình** $m^{seg}_{pat}T_{pat}$ (7 phút khu ĐH × nhân phân khúc 2.8). *Lý do $T_{min}$:* hàm mũ thuần có khối lượng lớn gần 0 — QA ghi nhận 4–6% khách có kiên nhẫn 5–16 giây, ngắn hơn 17 giây gọi món, nên bỏ về ngay tại quầy phi thực tế. Điều kiện hợp lệ: $m^{seg}_{pat}T_{pat}>T_{min}$ (NV văn phòng: $0{,}6\times7=4{,}2>1{,}5$ ✓) |
| **Hết hạn trước `PrepStarted`** | Khách rời **ngay** tại vị trí hiện tại; sự kiện `BalkedInQueue(cause=Patience)` nếu đang ở hàng/quầy/bếp, `BalkedInQueue(cause=NoSeat)` nếu đang chờ ghế. Đơn đang gọi dở bị hủy, vé trong bếp bị rút. **Không bút toán, không hoàn tiền** (chưa từng trả tiền — xem dưới). KPI `LostSale`, $CMLoss=CM_{ch}$ kỳ vọng; danh tiếng $r_i=0{,}10$ (đánh giá w.p. $3\omega_{rev}$). Nhả ghế/vị trí hàng ngay |
| **Sau `PrepStarted`** | Đồng hồ kiên nhẫn **đã dừng**; khách bỏ về chỉ khi món xong **muộn hơn hạn $\;t_{enter}+T_i+t_{make}$** ($t_{make}$ = thời gian làm món kế hoạch, 18.9.3). Tức khách chấp nhận "đúng thời gian làm dự kiến" cộng phần kiên nhẫn còn dư; chỉ vi phạm khi bếp làm lâu bất thường. Hệ quả: **L1** (6323 / 1561, + 6322 / 1562 nếu đã đóng gói) |
| **Sau `ItemReady`** | Không còn bỏ về; đi tới thanh toán (AtPickup) hoặc ngồi ăn rồi trả (AfterDwell) |

**Tiền khi bỏ ở bất kỳ điểm nào trước thanh toán:** theo DEC-112, **Ledger chỉ ghi tại `PaymentCompleted`** và MVP **không có thanh toán trước** (`PaymentTiming` chỉ là `AtPickup` hoặc `AfterDwell`, 18.8.5) ⇒ khách chờ ghế hay chờ món **chưa bao giờ trả tiền** ⇒ **không có hoàn tiền, không có tài khoản nào bị ghi**; tổn thất duy nhất là doanh thu cơ hội (KPI) và, nếu đã `PrepStarted`, nguyên liệu (L1). Một định dạng có trả trước (ngoài MVP) sẽ cần tài khoản "tiền nhận trước" chưa có trong §6.1 — không thêm ở vòng này.

#### 18.9.2. Chờ ghế — giải bằng cách chuyển *trước* quầy gọi món (BUG-010)

Lỗi gốc của BUG-010: ghế được tìm **sau** `OrderDone` ⇒ đồng hồ kiên nhẫn (chỉ đặt một lần lúc vào hàng) đã hết hạn lúc khách còn ở quầy, rồi `WaitingSeat` không có đồng hồ nào. Sửa **cấu trúc**, không vá triệu chứng:

1. **Ghế (cho khách dine-in) được giữ chỗ tại cửa, ngay sau `EnterConfirmed`, TRƯỚC khi vào hàng gọi món.** Takeaway không cần ghế.
2. Hết ghế: khách có xác suất $\kappa_{conv}=0{,}4$ chuyển ngay sang takeaway (như 18.3.2(3)); còn lại vào `WaitingSeat` (hàng FIFO chờ ghế, **nằm trong đồng hồ kiên nhẫn đang chạy**). Hết hạn ⇒ `BalkedInQueue(NoSeat)`.
3. Có ghế ⇒ giữ chỗ cho tới hết bữa (khớp $t_{dwell}$) rồi mới vào hàng gọi món. Nhờ đó **không còn trạng thái "đã gọi món mà chưa có ghế"** ⇒ không còn đơn mồ côi, không có vé bếp bị lãng phí vì khách bỏ chờ ghế.
4. **Có `T_seat_max`?** Không cần giới hạn riêng: chờ ghế bị chặn bởi $\min(T_i,\,T_{wait,max})$ của đồng hồ chung. Tổng đời khách $\le T_{wait,max}+t_{make}+t_{dwell,max}+t_{pay}+T_{grace}$; để giữ bất biến `T_max = 240'` của FSM-1, **$t_{dwell}$ (sau jitter ±20% và nhân sống ảo ×2,2) kẹp ở 150 phút** `[GIA DINH]` ($45+5+150+2+25=227<240$).
5. Oracle: $\Pr(\text{hết ghế})$ = Erlang-B $B(S_{seat},a)$ với tải $a=\lambda_{dine}\,t_{dwell}$ (mỗi khách 1 ghế); dung sai ±1 điểm % (chế độ S, $M\ge100$). Ví dụ fixture 16:00: $\lambda_{dine}=0{,}70\times0{,}240=0{,}168$/phút, $t_{dwell}=90$, $a=15{,}1$ Erlang; với 28 ghế $B\approx0{,}2\%$ (hầu như không chờ ghế); với 20 ghế $B\approx4\%$; với 14 ghế $B\approx22\%$ — dùng 14 ghế làm kịch bản "ít ghế" cho bất biến FSM (BUG-012).

*Nếu Tech Lead giữ thứ tự cũ (ghế sau gọi món)* thì phải: giữ vé trong `_pending` **không vào `KitchenQueue` cho tới khi có ghế** và đồng hồ kiên nhẫn **tiếp tục chạy** qua `WaitingSeat`; kết quả kinh tế giống hệt, nhưng hai trạng thái chờ lẫn nhau khó kiểm — **không khuyến nghị**.

#### 18.9.3. `t_prep`, `OrderStation` và bếp tách (gap #7)

Phân rã thời gian phục vụ của 1 khách: $t_{ord}$ (gọi món) $+\ t_{make}$ (làm món, **trạm bếp**) $+\ t_{pay}$ (trả/nhận), với $t_{ord}+t_{pay}=t_c$ (18.3.3: $0{,}275+0{,}275=0{,}55$ phút) và $t_{make}=t_s^{eff}=1{,}957$ phút (Beverage).

| Layout | Khi nào | Trạm & server | Thời gian bếp dùng cho `KitchenQueue` / 17.6 | `PrepStarted` | Ghi chú |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **Combined** (kiêm nhiệm) | **VS1 fixture**: 1 nhân viên làm cả quầy lẫn pha | **1 server** giữ khách **từ lúc bắt đầu gọi món tới lúc giao & thu tiền** (end-to-end, không xen kẽ khách khác) | $t_{prep}=t_{ord}+t_{make}+t_{pay}=2{,}5$ phút (đúng 17.6.2 Cà phê: $t_s+t_c$); $C=c\cdot60/t_{prep}$ | $t_{start}+t_{ord}$ ($t_{start}$ = lúc server nhận khách) | Oracle đóng được (M/G/1) |
| **Split** (quầy + bếp riêng) | Từ khi có nhân sự riêng cho quầy/bếp | `OrderStation` ($c_c$ server, phục vụ $t_{ord}$ rồi $t_{pay}$) + `KitchenQueue` ($c_{kitchen}$ server, phục vụ $t_{make}$) — chuỗi nối tiếp | Bếp dùng $t_{make}$ **không** gồm $t_c$: Beverage $t_{make}=t_{prep}-t_c=1{,}95\approx1{,}957$ phút; $C_{kitchen}=c_{kitchen}\cdot60/t_{make}$. Với 4 định dạng còn lại, $t_{prep}$ của 17.6.2 **đã là thời gian bếp** ($t_c$ không đáng kể so với 15–90 phút) nên $t_{make}=t_{prep}$ | Khi vé rời `KitchenQueue` bằng `DequeueNext` (bếp bắt đầu làm), **không** phải khi vé vào hàng | Oracle: hai hàng nối tiếp |

**Quy tắc cho `PrepTicket`:** $EstimatedPrepTicks=\text{round}(t_{make}\cdot\theta_{f,ch})$ ở Split; ở Combined là thời gian giữ server end-to-end $\text{round}(t_{prep}\cdot\theta_{f,ch})$. 17.6/18.5.3 dùng $t_{prep}$ của layout tương ứng (Combined: 2,5; Split Beverage: 1,957 — nên *cùng một quán* đổi từ Combined sang Split (thuê thêm người) làm $C$ tăng; đó là hiệu ứng kinh tế đúng của việc tách trạm, không phải sai lệch).

**Hạn kiên nhẫn sau bắt đầu làm** (18.9.1) dùng $t_{make}$ = thời gian **từ `PrepStarted` tới `ItemReady`** kế hoạch (Combined: $t_{make}=1{,}957$, không gồm $t_{pay}$ vì trả tiền diễn ra sau khi khách đã nhận món).

**Oracle không mơ hồ cho VS1.5 (Combined, $c=1$, Poisson đến, phục vụ mũ $CV_s=1$, kiên nhẫn = ∞ để đo thuần):**
$$W_q=\frac{\rho}{1-\rho}\,t_{prep},\qquad W_{pre}=W_q+t_{ord}\ [\text{từ }EnterConfirmed\text{ (nếu có ghế) đến }PrepStarted],\qquad \rho=\lambda\,t_{prep}$$
**[v0.10.4 — SỬA LỖI: bản cũ ghi ~~$W_q=\rho^2 t_{prep}/(1-\rho)$~~ (thiếu $1/\rho$; $=L_q\,t_{prep}$, xem 3.2 và 18.10.1)]** Fixture 16:00: $\rho=0{,}60$, $W_q=0{,}6/0{,}4\times2{,}5=\mathbf{3{,}75}$ phút (~~2,25~~), $W_{pre}=3{,}75+0{,}275=\mathbf{4{,}025}$ phút (~~2,525~~). Chế độ chơi: Erlang-4 $\times0{,}625$ ⇒ $W_q=2{,}34$ phút; cố định $\times0{,}5$ ⇒ $1{,}875$ phút (P-K, chính xác). Dung sai T6/T16: $\pm15\%$ hoặc $\pm0{,}5$ phút (lấy lớn hơn) — **không đổi**, nhưng nay đặt quanh số đúng (3,75 phút ⇒ ±0,56 phút).
**Xác suất bỏ hàng** (kiên nhẫn bật, M/M/1, $T_i=T_{min}+\text{Exp}(\beta)$, $\beta=1/(m T_{pat}-T_{min})$, $\theta=(1-\rho)/t_{prep}$).

**[v0.10.4 — BỊ THAY THẾ bởi oracle có phản hồi ở 18.10.2.]** Công thức cũ ~~$\Pr\approx\rho\,e^{-\theta T_{min}}\beta/(\beta+\theta)$~~ (= $\Pr(W_q^{\infty}>T_i)$, hàng M/M/1 **không có người bỏ**; ~~25,1%~~ ở fixture, ~~thay ≈28% ở 18.8.7~~) bỏ qua phản hồi: người bỏ đi **không tốn thời gian phục vụ** nên hàng ngắn hơn và người sau chờ ít hơn. Vì vậy nó là **cận trên** (25,2% so với đo thật 14,3–14,4%, lệch 10,8 điểm % > dung sai ±5 cũ). **Oracle đúng:** $\Pr(\text{bỏ trước }PrepStarted)=R/(1+M)$ với $M$, $R$ cho bởi chuỗi ở 18.10.2 — fixture 16:00 ($m=1$, dịch vụ mũ): $\mathbf{13{,}95\%}$; dung sai **±1,5 điểm % tuyệt đối**. Cờ INC-01: $\approx0{,}34$ lượt bỏ/10 phút ở đỉnh (không phải ~~0,60~~; tần suất theo $CV_s$ ở bảng 18.8.7).

#### 18.9.4. Ví dụ tính tay — 1 khách cụ thể, 3 kết cục (fixture VS1, Combined, 16:00 thứ Tư)

Khách: SV tiết kiệm (kiên nhẫn nhân $1{,}3$ ⇒ mean $9{,}1$, $T_{min}=1{,}5$), dine-in, thanh toán QR, $p=50.000$đ. **$c_{ing}=14.000$đ là số minh họa, không phải tham số**; $CM_{dinein}$ (QR) $=50.000-14.000-550-910=34.540$đ (phí QR $=1{,}1\%\times50.000=550$; hao hụt $=6{,}5\%\times14.000=910$); với tiền mặt không có phí: $50.000-14.000-910=35.090$đ. Thời gian: $t_{ord}=16{,}5$ s, $t_{make}=117{,}4$ s, $t_{pay}=16{,}5\times0{,}80=13{,}2$ s (QR).

| | **A. Bỏ tại hàng** | **B. Bỏ tại ghế** | **C. Hoàn thành** |
| :--- | :--- | :--- | :--- |
| Tình huống | Ghế còn. Vào hàng ngay; server bận tới $t=150$ s, khách phía trước giữ server thêm $150{,}4$ s | Ghế **kín**, hàng gọi món rỗng; $u=0{,}7\ge\kappa_{conv}$ ⇒ không đổi sang takeaway | Ghế còn, server rảnh |
| Kiên nhẫn rút $T_i$ | $190$ s | $270$ s | $400$ s |
| Diễn biến | Bắt đầu phục vụ lúc $150+150{,}4=300{,}4$ s ⇒ $PrepStarted=300{,}4+16{,}5=316{,}9$ s $>T_i=190$ s ⇒ **rời tại $t=190$ s** | Vào `WaitingSeat` lúc $t=0$; ghế đầu tiên được nhả lúc $t=330$ s $>270$ s ⇒ **rời tại $t=270$ s** | Giữ ghế; $t_{start}=0$; $PrepStarted=16{,}5$ s (đồng hồ dừng, $W_{pre}=16{,}5$ s $\le400$ s); `ItemReady`$=16{,}5+117{,}4=133{,}9$ s $\le$ hạn $0+400+117{,}4=517{,}4$ s ✓; `PaymentCompleted`$=133{,}9+13{,}2=147{,}1$ s |
| Sự kiện kết thúc | `BalkedInQueue(Patience)` | `BalkedInQueue(NoSeat)` | `PaymentCompleted(QR)`, rồi ngồi $t_{dwell}$ và `Departed` |
| Ledger | **Không bút toán** | **Không bút toán** (chưa gọi món, chưa trả tiền ⇒ không hoàn tiền) | `PostFnbSale`: Nợ `Cash`(1111) $=50.000-550=49.450$; Nợ `PaymentProcessingFee`(6413) $=550$; Có `RevenueDineIn`(5111) $=50.000$. Nợ `Cogs`(6321) $14.000$, `SpoilageExpense`(6323) $910$ / Có `InventoryRaw`(1561) $14.910$. $CM=34.540$ ✓ (guard) |
| KPI | `LostSale`, $CMLoss=34.540$ (giả định kênh QR; kỳ vọng dùng $CM$ trung bình) | `LostSale`, $CMLoss=CM_{dinein}$ kỳ vọng | doanh thu 50.000, CM 34.540 |
| Danh tiếng | $r_i=0{,}10$ | $r_i=0{,}10$ | $r_i=0{,}80-0{,}5\max(0,w-0{,}5)$ với $w=W_{pre}/T_i=16{,}5/400=0{,}04$ ⇒ $0{,}80$ |
| Ghế/hàng | nhả ghế lúc 190 s | rời `WaitingSeat` lúc 270 s | ghế giữ tới hết $t_{dwell}$ |

**Ghi chú v0.10.4 (đặt 3 ví dụ vào đúng tần suất; các con số thời gian của ví dụ KHÔNG đổi — chúng là kịch bản minh họa, không phải trung bình):** ở 16:00 với công thức đã sửa, $\mathbb E[W_{pre}]=241{,}5$ s (kiên nhẫn ∞), $\Pr(\text{server rảnh khi đến})=1-\rho=40\%$ (gần ví dụ **C**), $\Pr(\ge2\text{ người phía trước})=\rho^2=36\%$, và $\Pr(W_q^{\infty}>300\text{ s})=\rho\,e^{-\theta\cdot300}=0{,}6\,e^{-0{,}8}=27\%$ — nên tình huống **A** ($W_{pre}=316{,}9$ s) là trường hợp *khá phổ biến*, không phải đuôi hiếm (với số cũ $\mathbb E[W_q]=135$ s nó trông hiếm hơn thật). Tỷ lệ bỏ thật (có phản hồi, 18.10.2) là 13,95% khách vào. Ví dụ **A** vẫn đúng cơ học: $T_i=190$ s $\in[T_{min};T_{wait,max}]$ ($T_{min}=90$ s); với khách này (kiên nhẫn TB 9,1 phút ⇒ phần mũ có TB $9{,}1\times60-90=456$ s) $\Pr(T_i\le190\text{ s})=1-e^{-100/456}=20\%$.

**Biến thể D (bỏ sau `PrepStarted`, để thấy L1):** như C nhưng bếp lỗi làm món mất $400$ s (thay vì 117,4 s) ⇒ `ItemReady`$=16{,}5+400=416{,}5$ s $<517{,}4$ s: khách **vẫn chờ**; nếu mất $520$ s ⇒ $536{,}5>517{,}4$ ⇒ bỏ tại $t=517{,}4$ s, **L1**: Nợ `SpoilageExpense`(6323) $14.000$ / Có `InventoryRaw`(1561) $14.000$; không doanh thu.

#### 18.9.5. Dung sai và kiểm thử (thay/bổ sung T6, T2 cho các nhánh này)

| # | Kiểm thử | Oracle | Dung sai |
| :--- | :--- | :--- | :--- |
| **T13** | Bất biến vòng đời | Mọi khách: $\text{đời}\le T_{wait,max}+t_{make}+t_{dwell,max}+t_{pay}+T_{grace}$ (=227 phút $<240$); **không** có agent ở `WaitingSeat` quá $T_{wait,max}=45$ phút (kể cả tải/ghế ít: $S_{seat}=20$, $I=5.000$/ngày của `qa2 bug10`) | **0** vi phạm |
| **T14** | Đồng hồ kiên nhẫn | Không có `PrepStarted` sau $t_{enter}+T_i$ (trừ khách đã dừng đồng hồ); không có đơn `OrderPlaced` mà kết thúc `BalkedInQueue(NoSeat)` | **0** |
| **T15** | Xác suất bỏ hàng (c=1, Combined) — **[v0.10.4 SỬA]** | Oracle có phản hồi $R/(1+M)$ (18.10.2): fixture 16:00 mũ **13,95%**; Erlang-4 ≈10,8%; cố định ≈9,0–9,2% (mô phỏng tham chiếu). ~~$\rho\,e^{-\theta T_{min}}\beta/(\beta+\theta)$ = 25,1%~~ chỉ còn là **cận trên** (`Assert bỏ ≤ cận trên`) | **$\pm1{,}5$ điểm %** (~~±5~~) |
| **T16** | $W_{pre}$ (kiên nhẫn = ∞) — **[v0.10.4 SỬA]** | $W_q+t_{ord}$ với $W_q=\rho\,t_{prep}/(1-\rho)$ (không phải ~~$\rho^2\ldots$~~): 4,025 phút $=241{,}5$ s ở fixture | T6: $\pm15\%$ hoặc $\pm0{,}5$ phút |
| **T19–T22** | INC-01: vòng đời, tần suất phát sinh, đòn bẩy, kinh tế đòn bẩy (**mới v0.10.4**) | 18.10.3, 18.10.4 | xem 18.10.3 |
| **T17** | Chờ ghế | Erlang-B (18.9.2-5) | $\pm1$ điểm % ($M\ge100$) |
| **T18** | Tiền khi bỏ | Mọi `BalkedInQueue(*)` ⇒ $\Delta Ledger=0$; mọi bỏ sau `PrepStarted` ⇒ đúng 1 bút toán L1 $=c_{ing}(+c_{pack})$ | **0 đ** |

**Yêu cầu gửi Tech Lead:** (1) chuyển giữ chỗ ghế lên trước `OrderPlaced` (18.9.2) — thay đổi thứ tự `Seated`/`NoSeat` ở §20.2 (liên quan gap #1); (2) đồng hồ kiên nhẫn đặt tại `EnterConfirmed`, **hủy tại `PrepStarted`**, và lên lịch thêm hạn "sau bắt đầu làm" $t_{enter}+T_i+t_{make}$; (3) $T_i=T_{min}+\text{Exp}$, kẹp $T_{wait,max}$; kẹp $t_{dwell}\le150$; (4) `PrepStarted` = `DequeueNext`; (5) khai báo `StationLayout ∈ {Combined, Split}` trong `FnbFormatProfile`/cấu hình quán (VS1 = Combined); (6) thêm kịch bản "ít ghế/tải cao" vào bộ bất biến (BUG-012) và các test T13–T18. **Golden VS1.3 sẽ đổi** sau thay đổi thứ tự ghế/kiên nhẫn (đổi `eventLogHash`) — cần sinh lại golden có chủ ý.

---

### 18.10. Hiệu chỉnh v0.10.4 — công thức hàng đợi, oracle T15 có phản hồi, quy tắc và fixture INC-01 (trả lời SPEC GAP #1–#3 của `src/HANDOFF_VS1_5.md` §6)

Mọi con số dưới đây do Economist **tự tính tay và tự mô phỏng bằng chương trình C# riêng** (không dùng mã của Tech Lead; chạy 3×10⁶ khách/lần cho hàng đợi, 800–1.500 ngày/kịch bản cho INC-01); đối chiếu với engine chỉ để xác nhận. `[GIA DINH]` = giả định chưa có số liệu thật.

#### 18.10.1. Kiểm chứng độc lập lỗi $W_q$ và phạm vi của lỗi

**Chứng minh (M/M/1, $\rho=\lambda t_s<1$).** $P(N=n)=(1-\rho)\rho^n$; số khách *đang chờ* $L_q=\sum_{n\ge1}(n-1)(1-\rho)\rho^n=\rho^2/(1-\rho)$. Little: $L_q=\lambda W_q$ ⇒ $W_q=L_q/\lambda=\dfrac{\rho^2}{(1-\rho)}\cdot\dfrac{t_s}{\rho}=\dfrac{\rho}{1-\rho}t_s$. **Số:** $\rho=0{,}6$, $t_s=150$ s ⇒ $L_q=0{,}36/0{,}4=0{,}9$ người; $\lambda=\rho/t_s=0{,}6/150=0{,}004$ khách/s ($0{,}24$/phút) ⇒ $W_q=0{,}9/0{,}004=\mathbf{225}$ s $=3{,}75$ phút. Công thức cũ $\rho^2t_s/(1-\rho)=0{,}9\times150=135$ s $=L_q\cdot t_s$ — tích "số người chờ × thời gian phục vụ" *không phải* thời gian chờ: nó ngầm coi tốc độ đến là $1/t_s$ thay vì $\rho/t_s$ (Little cần chia $L_q$ cho $\lambda=\rho/t_s$, không phải nhân với $t_s$).

| Nguồn | $W_q$ (ρ=0,6, $t_s=150$ s, dịch vụ mũ, kiên nhẫn ∞) |
| :--- | :-: |
| **Công thức cũ** $\rho^2t_s/(1-\rho)$ | 135,0 s (−40%) |
| **Công thức đúng** $\rho t_s/(1-\rho)$ (P-K, $CV_s=1$) | **225,0 s** |
| Mô phỏng độc lập của Economist (M/M/1, 3×10⁶ khách) | 225,0 s |
| Mô phỏng Economist với tham số engine ($\rho=0{,}601$, $t_{prep}=150{,}48$ s, $t_{ord}=17$ s) | 226,9 s |
| P-K tại $\rho=0{,}601$ / mô phỏng tham chiếu của Tech Lead / **engine** (40 hạt giống, n=55.293) | 226,5 / 226,6 / **224,2** s |
| Kiểm chéo $\hat W$ (18.2b): $\mathbb E[\hat W]-t_s=t_s\,\rho/(1-\rho)$ | 225 s ✓ |

**Chế độ chơi** (đến Poisson; hệ số P-K $(1+c_s^2)/2$): Erlang-4 ($c_s^2=0{,}25$) $\times0{,}625$ ⇒ 140,6 s (mô phỏng 141,4 s; engine ×0,624); dịch vụ cố định ($c_s^2=0$) $\times0{,}5$ ⇒ 112,5 s (mô phỏng 113,8 s; engine ×0,504).

**Rà soát toàn bộ file (mọi chỗ có thể mang cùng lỗi thiếu $\rho$):**

| Vị trí | Có lỗi? | Xử lý |
| :--- | :-: | :--- |
| 3.2 công thức Sakasegawa + ví dụ $c=2$ (0,96 / 2,92 phút) | **Có** (số mũ thiếu "−1"; $W_q^{cũ}=\rho W_q$ với mọi $c$) | Sửa công thức, ví dụ (1,48 / 3,44), bảng sai số vs Erlang-C |
| 18.8.7 ($W_q=2{,}25$; $\mathbb E[W]=4{,}75$; 28%; 0,67/10 phút; 50%/95%) | **Có** (+ P(bỏ) cao, tần suất ngược chiều) | Thay (3,75; 6,25; 13,95%; 0,34; 40%/74% theo $CV_s$) |
| 18.9.3 oracle $W_q$, $W_{pre}$, công thức P(bỏ) 25,1% | **Có** | Sửa (3,75; 4,025; oracle 18.10.2) |
| 18.5.4 T6, 18.9.5 T15/T16 (dung sai quanh số sai) | **Có** | Sửa oracle; T15 ±1,5 điểm % |
| 17.6.3 "tái dùng hàm `Wq`" | Chỉ nếu code dùng số mũ cũ (không có số trong 17.6) | Thêm cảnh báo; không đổi 17.6.5 (không dùng $W_q$) |
| 18.2(b) $\hat W$ | Không (đồng nhất với công thức **mới** khi $c=1$) | Thêm kiểm chéo |
| 18.9.4 ví dụ tay (bỏ tại hàng 190 s…) | Không sai cơ học (kịch bản minh họa, không phải trung bình) | Thêm ghi chú đặt vào đúng tần suất (A phổ biến hơn tưởng) |
| 18.9.5 T13, T14, T17, T18; V-18-1..6; 18.8.4 | Không (không chứa $W_q$) | Không đổi |
| 3.3, 3.4, 18.5.3 ("Sakasegawa lệch ở $\rho\in[0{,}8;1{,}2]$") | Không (định tính) | Không đổi |
| 2.7 ($W=4{,}0$ phút giả định) | Không (tham số minh họa) | Không đổi (lệch với 3.2 giảm từ 27% còn 14%) |
| `07_test_plan_vs1.md` §4 Ví dụ 4; `04` §20.5.2/§20.13 (mô tả oracle) | **Có** (ngoài file này) | Việc của BA/Tech Lead — 18.10.5 |

#### 18.10.2. Oracle T15 đúng: xác suất bỏ hàng khi có phản hồi (điểm bất động của khối lượng công việc)

**Vì sao công thức cũ là cận trên.** $\rho e^{-\theta T_{min}}\beta/(\beta+\theta)=\Pr(W_q^{\infty}>T_i)$ tính trên hàng M/M/1 **mà không ai bỏ**. Thực tế người bỏ không tiêu tốn thời gian phục vụ ⇒ khối lượng công việc tồn đọng nhỏ hơn ⇒ người đến sau chờ ngắn hơn ⇒ bỏ ít hơn. Ở fixture: 25,2% (cũ) so với 14,3–14,4% (engine/mô phỏng) — chênh +10,8 điểm %, vượt dung sai ±5 cũ.

**Mô hình.** Poisson đến $\lambda$; dịch vụ mũ (TB $t_{prep}=1/\mu$); FIFO; khách bỏ nếu thời gian chờ *đến lúc bắt đầu được phục vụ* vượt $T_i$ ($\bar G(s)=\Pr(T_i>s)=1$ nếu $s<T_{min}$, $e^{-\beta(s-T_{min})}$ nếu $s\ge T_{min}$); người bỏ không tạo khối lượng. Gọi $V$ = khối lượng công việc (= thời gian chờ ảo của người đến sau; PASTA). Phương trình cắt mức: với $x>0$, $f(x)=\lambda\big[P_0\,e^{-\mu x}+\int_0^xf(v)\bar G(v)e^{-\mu(x-v)}dv\big]$ ⇒ nghiệm đóng
$$f(x)=\lambda P_0\exp\!\big(-\mu x+\lambda\Gamma(x)\big),\quad \Gamma(x)=\int_0^x\bar G(s)ds,\qquad P_0=\frac1{1+M},\ M=\int_0^\infty\!\!\frac{f}{P_0}\,dx$$
Khách đến thấy $V=v$ bỏ với xác suất $1-\bar G(v)$ ⇒ $\Pr(\text{bỏ})=\int_0^\infty f(v)\,(1-\bar G(v))\,dv$. Với $\bar G$ ở trên, **dạng chuỗi (tính tay được)**:

$$\theta=\mu-\lambda,\quad \kappa=\frac{\lambda}{\beta},\quad a=\frac{\mu}{\beta},\quad A=e^{-\theta T_{min}},\quad C_0=\kappa\,e^{\kappa}A$$
$$I_a=\sum_{n\ge0}\frac{(-\kappa)^n}{n!\,(a+n)},\qquad I_{a+1}=\frac{a\,I_a-e^{-\kappa}}{\kappa}$$
$$M=\frac{\lambda(1-A)}{\theta}+C_0I_a,\qquad R=C_0\,(I_a-I_{a+1}),\qquad \boxed{\Pr(\text{bỏ trước }PrepStarted)=\frac{R}{1+M}},\quad P_0=\frac1{1+M}=\Pr(\text{server rảnh khi khách đến})$$

(đơn vị nhất quán, ví dụ **phút**; $\mu=1/t_{prep}$; $\beta=1/(m\,T_{pat}-T_{min})$; hợp lệ với mọi $\rho$ kể cả $\rho\ge1$ vì kiên nhẫn làm hệ ổn định. Dịch vụ **không** mũ: không có công thức đóng — dùng mô phỏng tham chiếu, bảng dưới.)

**Ví dụ tay — fixture 16:00** ($\lambda=0{,}24$/phút, $t_{prep}=2{,}5\Rightarrow\mu=0{,}4$, $T_{min}=1{,}5$, $m=1\Rightarrow\beta=1/5{,}5=0{,}18182$): $\theta=0{,}16$; $\kappa=1{,}32$; $a=2{,}2$; $A=e^{-0{,}24}=0{,}78663$; $e^{\kappa}=3{,}7434\Rightarrow C_0=1{,}32\times3{,}7434\times0{,}78663=3{,}8870$. Chuỗi $I_a$: $\tfrac1{2{,}2}-\tfrac{1{,}32}{3{,}2}+\tfrac{0{,}8712}{4{,}2}-\tfrac{0{,}38333}{5{,}2}+\tfrac{0{,}12650}{6{,}2}-\tfrac{0{,}03340}{7{,}2}+\tfrac{0{,}00735}{8{,}2}-\dots=0{,}45455-0{,}41250+0{,}20743-0{,}07372+0{,}02040-0{,}00464+0{,}00090-0{,}00015+0{,}00002=\mathbf{0{,}19229}$; $e^{-\kappa}=0{,}26714\Rightarrow I_{a+1}=(2{,}2\times0{,}19229-0{,}26714)/1{,}32=0{,}11810$. $M=0{,}24\times0{,}21337/0{,}16+3{,}8870\times0{,}19229=0{,}32006+0{,}74744=1{,}0675$; $R=3{,}8870\times(0{,}19229-0{,}11810)=0{,}28838$; $\Pr=0{,}28838/2{,}0675=\mathbf{13{,}95\%}$; $P_0=48{,}4\%$ (so với $1-\rho=40\%$ khi không ai bỏ — người bỏ làm server rảnh nhiều hơn).

**Đối chiếu và dung sai.**

| $\rho$ | cũ (cận trên) | **oracle mũ (đóng)** | mô phỏng mũ | Erlang-4 (mô phỏng) | cố định (mô phỏng) |
| :-: | :-: | :-: | :-: | :-: | :-: |
| 0,39 | 11,5% | **8,3%** | 8,8% | 5,9% | 4,5% |
| 0,58 | 23,4% | **13,4%** | 13,7% | 10,3% | 8,5% |
| **0,60** | 25,1% | **13,95%** | 14,3% (Tech Lead 14,40%; **engine 14,31%**) | **10,8%** | **9,0–9,2%** |
| 0,75 | 41,6% | **18,3%** | 18,4% | 14,9% | 13,2% |
| 0,85 | 58,4% | **21,3%** | 21,3% | 17,9% | 16,2% |
| 0,94 | 80,1% | **24,0%** | 23,8% | 20,7% | 19,1% |

Oracle đóng bỏ qua một chi tiết: khách bỏ **đang ở quầy gọi món** ($t_{ord}$, đồng hồ chạy tới `PrepStarted`) — làm P(bỏ) thật cao hơn +0,3…0,5 điểm %; dịch $T_{min}\to T_{min}-t_{ord}$ cho cận trên của hiệu chỉnh này (14,7% ở fixture). **Dung sai T15: ±1,5 điểm % tuyệt đối** (bao ồn mẫu ≈ ±0,4 điểm % với ≥10⁴ khách, sai số $t_{ord}$ ≤ 0,8, và phân khúc kiên nhẫn $m\ne1$ — xem O-ECO-2). Test phải khóa $m=1$ như `StreetKitchenOracleTests` (`PersonaPatienceBps=10.000`). Với dịch vụ không mũ dùng số ở các cột Erlang-4/cố định (mô phỏng tham chiếu 3×10⁶ khách, ±0,05 điểm %) với dung sai ±1,5 điểm %. Công thức cũ vẫn dùng được làm **bất đẳng thức** (bỏ thật ≤ cận trên). Với $T_{min}=0$ ($\theta T_{min}\to0$) chuỗi suy biến đúng về M/M/1+Exp (Erlang-A với $s=1$).

#### 18.10.3. INC-01 — quy tắc kết thúc mới, thời hạn và kiểm thử (thay điều kiện "hàng $<L_{tol}$ liên tục 10 phút" ở 18.8.1/`06` I-1)

**Chẩn đoán (đo thật, không phải ý kiến).** (1) Với $c=1$, hàng *nhìn thấy* ≥ $L_{tol}=4$ chỉ ở **0,1% (thứ Tư) – 0,29% (thứ Sáu)** số tick (Erlang-4; mũ: 0,18–0,50%) vì 4 người chờ = 10 phút chờ kỳ vọng ≫ $T_{pat}$: khách **bỏ vì kiên nhẫn trước khi hàng đủ dài** — ở $c=1$, balking ở cửa (3.3) chiếm ≤0,4% số lượt bỏ. (2) Do đó điều kiện "hàng < 4 liên tục 10 tick" đúng ngay sau khi cờ bật ⇒ **95–98% sự cố kết thúc sau đúng 10 tick** (khớp báo cáo VS1.5: 96%). (3) 1 tick = 6 s thực ở shard online ⇒ 10 tick = **1 phút thực**: người chơi không kịp đọc thẻ, hiểu, chọn; cửa sổ 30 tick (3 phút thực) thành vô nghĩa. Nguyên nhân gốc: điều kiện kết thúc đo *một đại lượng không tương quan với thứ gây ra sự cố* (số người đang đứng) thay vì *chính hiện tượng* (khách bỏ về).

**Quy tắc chốt (cho VS1; thay thế bản cũ).** Giữ nguyên: định nghĩa "lượt bỏ về" của Tech Lead (`BalkedInQueue` mọi lý do **[v0.10.7 — sửa: chỉ lý do `WaitedTooLong` và `NoSeat`; `PriceTooHigh` (luật PRC-1) và lý do mới khác KHÔNG đếm, xem 18.12.4]**, `AbandonedWaiting`, `BalkedAtDoor{QueueTooLong}` — Economist **đồng ý** `[GIA DINH]` #4), cờ ≥3 lượt/10 phút, severity C3 khi ≥6 lượt/10 phút, `responseWindowTicks=30`, `DefaultResponse=DO_NOTHING`. Đặt $W_{10}(\tau)$ = số lượt bỏ trong 600 s gần nhất tại đầu tick $\tau$ (cùng vòng đếm `RecordWalkout`). **[v0.10.6 — DEC-179, Economist xác nhận]** Cửa sổ **đóng hai đầu**: với thời điểm xét $T$ (giây; đầu tick $\tau$ thì $T=60\tau$) và lượt bỏ ở giây $s$, lượt được đếm khi $0\le T-s\le600$. **Một định nghĩa duy nhất** cho cả ba chỗ: cờ bật (≥3), severity C3 (≥6) và điều kiện kết thúc (=0). Lý do kinh tế–đo lường: tại đầu tick $\tau$ (chưa có lượt bỏ nào của tick $\tau$), $0\le T-s\le600$ đếm đúng các giây $[60(\tau-10);\,60\tau-1]$ = **trọn 10 tick** $\tau-10..\tau-1$, tức "10 phút liên tiếp" khớp lưới tick; bản nửa mở $T-s<600$ sẽ bỏ sót giây đầu của tick $\tau-10$ (cửa sổ 599 s, lệch lưới). Ở lúc bật cờ (giây bất kỳ trong tick) bản đóng dài 601 s, tức +0,17% độ dài cửa sổ — tác động lên tần suất ≪ dung sai T20 (Tester đo: khác biệt 25/4.500 ngày = 0,56 điểm %, dung sai ±8 điểm %). **Ví dụ:** $\tau=970$ (16:10), $T=58.200$; lượt bỏ ở $s=57.600$ (đầu tick 960) có $T-s=600$ ⇒ **được đếm** ⇒ $W_{10}(970)\ge1$, chưa kết thúc; tick 971 thì $T-s=660$ ⇒ không đếm. **Kết thúc** tại đầu tick $\tau$ ($\tau>$ tick bắt đầu) khi **đồng thời**:

1. $W_{10}(\tau)=0$ ("10 phút liên tiếp không ai bỏ về");
2. $\tau\ge\tau_{min}$, với $\tau_{min}=t_{start}+responseWindowTicks$ ($=t_{start}+30$) nếu chưa có phản hồi *thay đổi công suất*; nếu người chơi **áp dụng** đòn bẩy công suất (`ADD_STAFF`; phản hồi có `effects` khác rỗng) ở tick $k$: $\tau_{min}=k+10$ ("quan sát 10 tick để xác nhận bằng số" — bước cuối của vòng Quan sát→Giả thuyết→Thử đòn bẩy→Xác nhận, `02` §30);
3. Quán đóng cửa ⇒ kết thúc ngay, `resolution=3 (Expired)` (**chỉ** trường hợp này còn dùng mã 3). `resolution=1 (Player)` nếu có phản hồi hợp lệ trong cửa sổ; `2 (Auto)` nếu hết cửa sổ mà không có phản hồi. **[v0.10.6 — DEC-178, Economist xác nhận] Thứ tự xét ở đầu tick $\tau$:** điều kiện kết thúc tự nhiên (1)∧(2) xét **trước**; nếu thỏa đúng tick đóng cửa ⇒ `resolution` = 1/2 (Player/Auto), **không** Expired. `Expired` chỉ khi quán đóng cửa mà (1)∧(2) **chưa** thỏa (hiện tượng còn diễn ra, *hoặc* đã hết bỏ về nhưng chưa đủ thời gian quan sát $\tau_{min}$). Lý do: Expired nghĩa là "bị giờ đóng cửa cắt ngang"; nếu 10 phút không ai bỏ về và đã qua $\tau_{min}$ thì hiện tượng đã kết thúc *trong giờ mở cửa* — gán Expired sẽ xóa công phản hồi của người chơi khỏi telemetry `LessonCoverage` (đếm Player theo lớp $\rho$) mà không có lý do kinh tế nào; không có hệ quả tiền (INC-01 không ghi sổ, BR-049). Quy mô: 5/4.500 ngày + 3 ca có đòn bẩy (Tester VS1.5B) — không đổi số nào ở bảng R12/T20/T21.

Không dùng $L_{tol}$ để kết thúc nữa ($L_{tol}$ vẫn dùng cho balking cửa, 3.3). Không có trần thời gian: ở $\rho>1$ (F3 bên dưới) sự cố kéo dài là **mãn tính** (một thẻ, severity C3, "một nguyên nhân – một lần gọi tên"); không bật INC-01 thứ hai khi đã có một cái đang mở (đã đúng ở engine). Không có dao động: sau khi kết thúc phải có ≥3 lượt bỏ **mới** trong 10 phút mới bật lại (vòng đếm vẫn giữ lượt cũ, nhưng điều kiện (1) đảm bảo chúng đã quá 10 phút).

**So sánh các luật (mô phỏng độc lập, Erlang-4, $c=1$, kiên nhẫn $m=1$, không phản hồi; thời lượng tính bằng tick).**

| Luật kết thúc | Tư $\rho=0{,}60$: trung vị / P90 / % sự cố sống >30 tick | Sáu $\rho=0{,}75$: trung vị / P90 / % >30 |
| :--- | :-: | :-: |
| R0 cũ: hàng nhìn thấy <4 liên tục 10 tick | 9 / 9 / 0% (**97%** kết thúc ở đúng tick 9–10) | 9 / 9 / 0% (**95%** kết thúc ở đúng tick 9–10) |
| R2: 10' không lượt bỏ (không sàn thời gian) | 10 / 15 / 0% | 10 / 18 / 1% |
| R8: ≤1 lượt bỏ trong 30' gần nhất | 28 / 30 / 8% | 28 / 32 / 13% |
| **R12 chốt**: $W_{10}=0$ và sống ≥30 (≥$k+10$ sau đòn bẩy) | **30 / 34 / 15%** | **30 / 36 / 19%** |

Với R12 (đòn bẩy `ADD_STAFF` ở tick 6): sự cố kết thúc ở tick **16** (=6+10) hầu như mọi lần; **lượt bỏ trong [tick 6; tick 36)** giảm từ 0,48 xuống 0,06 (thứ Tư, −87%) và từ 0,76 xuống 0,09 (thứ Sáu, −88%) — người chơi *thấy* đòn bẩy có tác dụng (nhưng xem kinh tế ở 18.10.4). Tập lái 1× (1 s thực/tick, DEC-088): 30 tick = 30 s thực — BA/Tech Lead cân nhắc "tạm dừng khi có thẻ sự cố" ở chế độ này (không phải quyết định kinh tế).

**Kiểm thử mới (tầng B/C; chế độ S, $c=1$, kiên nhẫn $m=1$ như T15; hạt giống độc lập):**

| # | Kiểm thử | Oracle | Dung sai |
| :--- | :--- | :--- | :--- |
| **T19** | Bất biến vòng đời INC-01 | (a) mọi sự cố trừ `resolution=3`: $\tau_{resolve}\ge\tau_{min}$, với $\tau_{min}=t_{start}+30$ nếu không có đòn bẩy công suất, hoặc $\tau_{min}=k+10$ nếu `ADD_STAFF` **áp dụng** ở tick $k$ (có thể sớm hơn $t_{start}+30$; DEC-180 — sửa chữ v0.10.6, luật không đổi); (b) tại $\tau_{resolve}$ (trừ `resolution=3`): $W_{10}=0$ theo định nghĩa đóng hai đầu (DEC-179); (c) nếu đòn bẩy công suất áp dụng ở $k$: $\tau_{resolve}\ge k+10$ (trường hợp riêng của (a)); (d) ≤1 INC-01 mở/quán; (e) không sự cố nào sống qua đóng cửa; (f) `resolution=3` chỉ khi tại tick đóng cửa (1)∧(2) chưa thỏa (DEC-178) | **0** vi phạm |
| **T20** | Tần suất phát sinh (không phản hồi), fixture F1 (18.10.4) | Bảng 18.8.7 và 18.10.4: thứ Tư $N=4$ Erlang-4: 40% ngày, 0,49 sự cố/ngày; thứ Sáu: 74%, 1,23 | % ngày: ±8 điểm % ($M\ge400$ ngày); sự cố/ngày ±25% tương đối |
| **T21** | Đòn bẩy `ADD_STAFF` tại tick 6 của sự cố | thời lượng $\in[16;26]$ tick; lượt bỏ trong [6;36) $\le30\%$ so với không phản hồi (mô phỏng: −87%/−88%) | $M\ge300$ sự cố; trung bình |
| **T22** | Kinh tế đòn bẩy (**thông tin, không pass/fail**) | $\Delta$lượt bỏ/ngày $\times CM$ − số lần thuê $\times$ chi phí (18.10.4) | báo cáo cho BA/Giảng viên |

#### 18.10.4. Fixture INC-01 (tải/đỉnh) và kinh tế của đòn bẩy `ADD_STAFF`

**Cách đọc.** $\varphi=n_{street}/(N_{region}+1)$, $I=1.800\varphi$ (18.1.1; $N_{region}$ `[GIA DINH]` ±30% ở $\varphi$ ⇒ **mặc định $N=8$ ($I=200$) không cho INC-01 tự phát sinh — đúng thiết kế**). $N=4$ và $N=3$ đều nằm **ngoài** khoảng tin cậy của $\varphi$ mặc định ⇒ chúng là fixture **ép** có chủ đích `[GIA DINH]` (đổi chỉ bằng `rulesetVersion` mới). Không có số liệu POS Việt Nam cho $\rho_{đỉnh}$ quán 1 người; lý do duy nhất để chọn $\rho_{đỉnh}\in[0{,}6;0{,}95]$ là: quán nhỏ 1 nhân viên ở giờ cao điểm thường vận hành ở mức sử dụng cao (và hiện tượng bỏ hàng/Erlang-A là mô hình chuẩn cho dịch vụ có khách thiếu kiên nhẫn — Garnett–Mandelbaum–Reiman 2002); mọi số cần **playtest/dữ liệu bán hàng thật**.

Mô phỏng độc lập (Erlang-4, $c=1$, 1 NV, $m=1$, 800–1.500 ngày; đòn bẩy = thuê 1 NV thời vụ 240 phút tại tick 6 của **mỗi** sự cố, chi phí $4\times1{,}5\times30.000=180.000$ đ theo L4 (18.3.7, $w_{PT}=30.000$ `[TK]`), mỗi lượt bỏ mất $CM\approx34.500$ đ `[GIA DINH]`, số minh họa của 18.9.4):

| Fixture | $N$ / $I$ / ngày | $\rho_{đỉnh}$ | % ngày có INC-01 | sự cố/ngày | lượt bỏ/ngày | lượt bỏ **sau cờ** trong 30 tick (không làm gì) | **Lãi ròng đòn bẩy**/ngày |
| :--- | :--- | :-: | :-: | :-: | :-: | :-: | :-: |
| mặc định | 8 / 200 / Tư | 0,33 | 3% | 0,03 | 2,9 | 0,25 | −4 nghìn |
| **F1 nghiệm thu cơ chế** | **4 / 360 / Tư** | 0,60 | **40%** | 0,49 | 11,6 | 0,77 | **−28 nghìn** |
| **F1** | **4 / 360 / Sáu** | 0,75 | **74%** | 1,23 | 19,6 | 1,17 | +7 nghìn |
| | 3 / 450 / Tư | 0,75 | 76% | 1,28 | 20,0 | 1,24 | +6 nghìn |
| **F2 dạy học / replay** | **3 / 450 / Sáu** | 0,94 | **96%** | 2,96 | 34,1 | 1,95 | **+209 nghìn** |
| F3 chỉ replay nặng | 2 / 600 / Sáu | 1,25 | 100% | 6,6 | 68 | 3,24 | +997 nghìn |

**Phát hiện kinh tế quan trọng cho Giảng viên/BA (đòn bẩy không luôn có lời):** ở fixture "tự nhiên" F1 thứ Tư, một sự cố INC-01 gồm 3 lượt bỏ đã mất (không cứu được) cộng $\approx0{,}77$ lượt còn tránh được trong 30 tick sau cờ ($\approx27$ nghìn đ), còn thuê thêm người **tốn 180 nghìn đ** cho 4 giờ — cả ngày cứu được 1,4 lượt bỏ ($\approx48$ nghìn đ) với 0,42 lần thuê ($\approx76$ nghìn đ) ⇒ người chơi lý trí **không** nên thuê (lãi ròng −28 nghìn/ngày); hòa vốn ở $\rho_{đỉnh}\approx0{,}75$ (thứ Sáu F1); chỉ khi $\rho_{đỉnh}\gtrsim0{,}9$ (F2) đòn bẩy mới rõ ràng có lời. Đây là bài học kinh tế **đúng** (chi phí vs doanh thu cơ hội; lợi nhuận kế toán ≠ hành động đúng), nhưng **mâu thuẫn** với câu chuyện "thêm người ⇒ cứu khách" nếu replay/UI dùng F1 thứ Tư. Mô phỏng cũng cho thấy việc bỏ về **mang tính tụ cụm** ($3+$ lượt/10 phút chỉ là *một phần* của đợt đông), nên ước lượng "CM mất" của LO-85 nên dựa trên **lượt bỏ cả ngày** chứ không riêng cửa sổ sự cố.

**Quyết định chốt (VS1):**
1. **F1 = $N_{region}=4$, $I=360$ (không đổi `layoutHash`/`sample.street.json`), thứ Tư + thứ Sáu**, dùng cho **nghiệm thu cơ chế phát sinh** (T19, T20, T21). Không ép tải bất thường: INC-01 xuất hiện ở 40%/74% số ngày với luật R12, sống ≥30 tick.
2. **F2 = $N_{region}=3$, $I=450$ ($SeasonBps=450/360=12.500$), thứ Sáu ($d=1{,}22$), Erlang-4**: dùng cho **replay dạy học và playtest LO-85** thay cho $N=2$ (ρ=1,25; 6,6 sự cố/ngày, 100% ngày — "bão hòa", không còn là *một* sự cố). Ở F2, hàng nhìn thấy ≥4 chiếm 0,9% số tick (≈9 phút/ngày) — Tech Lead chọn hạt giống (như đã làm với 248) sao cho có đoạn hàng ≥6 để Designer quay được; nếu không tìm được trong 400 hạt giống thì **chỉ khi đó** dùng F3 và ghi rõ "replay trình diễn, không đại diện".
3. **F3 = $N_{region}=2$, $I=600$ (`ForcedSeasonBps=16.667`)** hạ cấp: chỉ replay trình diễn, **không** dùng làm oracle (nằm trong vùng $\rho_{đỉnh}\in[0{,}8;1{,}2]$ không so sánh với công thức đóng, 18.5.3-5).
**[v0.10.5 — vai trò mới của F1/F2/F3, DEC-164]:** F1/F2/F3 **không còn là kịch bản gán cho người chơi**; chúng là **điểm mẫu của phân phối $\rho_{đỉnh}$ ở chế độ S** (Mục 18.11.3: F1 thứ Tư $\rho=0{,}60$ ≈ phân vị 84% theo ngày; F1 thứ Sáu 0,75 ≈ 90%; F2 0,94 ≈ 94%; F3 1,25 ≈ 99%) và là oracle/replay tất định ở chế độ D (`ScenarioMode=Fixed`). Bảng và quyết định chốt dưới đây giữ nguyên.

4. `[GIA DINH]` cần xác nhận khi có dữ liệu: $m=1$ (kiên nhẫn TB 7 phút), $CV_s=0{,}5$ (chế độ chơi), CM 34.500 đ/khách, $w_{PT}$; phân phối đến Poisson (thực tế *tụ đợt* sau giờ tan lớp — INC-04 mô phỏng đúng hiện tượng này; một mô hình đợt 35% khách/10 phút/giờ đã thử cho 72%/95% ngày ở F1 và đòn bẩy lãi ròng +57 nghìn thứ Sáu — **chưa đưa vào spec**, chờ playtest).

#### 18.10.5. Danh sách việc hệ quả

| Vai trò | Việc |
| :--- | :--- |
| **Tech Lead** (Sim) | (1) `StreetKitchenOracleTests`: T6/T16 giữ P-K (đã đúng), **bỏ** khẳng định "SPEC GAP" và hằng `EcoLiteralWq`; T15: thay "cận trên 25,2%" bằng oracle 18.10.2 (**13,95%**, ±1,5 điểm %, chạy được bằng tích phân số bước 1 s hoặc chuỗi) + giữ `bỏ ≤ cận trên`; **xóa/đổi** test `Eco_ClosedForm_Is_UpperBound…_SpecGap` (khẳng định `|bỏ−25,1%|>5%` hết ý nghĩa); thêm T15 cho Erlang-4 (10,8%) và cố định (9,0%). (2) Nếu có hàm `Wq` Sakasegawa trong `QueueServiceSystem`/Sim: số mũ phải là $\sqrt{2(c+1)}-1$ (hiện không thấy trong `src/`, `KitchenCapacityCalculator` không dùng). (3) **INC-01**: sửa `IncidentTickStart` theo 18.10.3 — bỏ `VisibleQueueLen<L_tol`/`IncClear`; thêm `IncDecisionTick` vào `StreetState` (⇒ tag **STS4**, hash đổi), kết thúc khi $W_{10}=0\wedge\tau\ge\tau_{min}$; `resolution=3` chỉ khi đóng cửa; bỏ tham số `Inc01ClearTicks` hoặc đổi nghĩa thành "10 phút không bỏ". (4) **Golden `inc01.*`, `inc01_staff.*` sinh lại** (+ `rulesetVersion` mới); `StreetIncidentTests` ("80 lần: 3 Auto/77 Expired" và bất biến liên quan) viết lại theo T19–T21; **replay** đổi sang F2 (18.10.4) và chọn lại hạt giống. (5) `HANDOFF_VS1_5` §6 #1–#3 coi như **đã trả lời**; `04` §20.5.2/§20.7/§20.13 cập nhật oracle (số mới). |
| **Tester** | **Đừng dùng 2,25 / 2,525 / 4,75 phút / 25,1%** làm oracle ở bất cứ nơi nào. Oracle mới: $W_q=3{,}75$, $W_{pre}=4{,}025$, $\mathbb E[W]=6{,}25$ phút (mũ, ρ=0,6; Erlang-4: $W_q=2{,}34$; cố định: $1{,}875$); T15 = 13,95% (mũ) ±1,5 điểm %; $c\ge2$: **Erlang-C** (không dùng Sakasegawa làm oracle). Test INC-01: T19–T21 mới; T22 chỉ báo cáo. Ví dụ tay cho T15: 18.10.2 (chuỗi $I_a$ 9 số hạng). |
| **BA** | `07_test_plan_vs1.md` §4 **Ví dụ 4** (dòng `W_q` = 2,25; E[W] = 4,75) và bảng T6/T15 → số mới; `06` §5 I-1 / BR-053 (ghi "kết thúc khi hàng < `L_tol` liên tục 10 phút") → quy tắc 18.10.3; cập nhật mô tả `03` nếu có chữ "hàng < L_tol". Quyết định **F1/F2/F3** (18.10.4) với Giảng viên. Cân nhắc "tạm dừng khi có thẻ sự cố" ở tập lái 1× (30 tick = 30 s thực). |
| **Giảng viên** (`02`) | Câu thoại INC-01 "7 khách quay đi = 196.000đ" chỉ tự nhiên ở F2/F3; ở F1 thứ Tư phần mất còn *tránh được* sau khi cờ bật chỉ ≈0,8 khách (≈27 nghìn đ/đợt; ≈48 nghìn đ/ngày) **rẻ hơn** thuê người (180 nghìn đ/lần) — chọn: (a) dạy ở F2 (đòn bẩy có lời), hoặc (b) giữ F1 làm tình huống "KHÔNG nên thuê" (đối kháng thiên lệch). KN/LO nên dựa trên lượt bỏ cả ngày. |
| **Designer** | Replay F2 có hàng cao nhất có thể thấp hơn 9 (ở F2 hàng ≥4 chỉ 0,9% số tick); không cần đổi thiết kế, chỉ đổi kỳ vọng ảnh chụp. |
| **Economist** (còn mở) | **O-ECO-1:** balking cửa $L_{tol}=4$ *tuyệt đối* vô hiệu với $c=1$ (≤0,4% lượt bỏ); đề xuất cho vòng sau: $L_{tol,eff}=\max(2,L_{tol}c/2)$ hoặc balk theo $\hat W\ge T_{pat}$ — **chưa đổi** 3.3 (cần Brief/BA vì đổi hành vi). **O-ECO-2:** oracle T15 cho hỗn hợp 5 phân khúc kiên nhẫn (2.8) = trung bình có trọng số các $\Pr_m$ nếu engine bỏ khóa $m=1$ (tổng quát hóa $\Gamma$ là phép tính số, không đổi cấu trúc). **O-ECO-3:** mô hình đến theo đợt (tan lớp) — đã thử, chưa đưa vào spec. |

---

### 18.11. Phân phối tình huống ngẫu nhiên theo từng người chơi và từng thời điểm (v0.10.5 — Brief #09 Phụ lục C, DEC-164..167)

**Mục tiêu (chủ dự án, O-13 điểm 1):** mỗi người chơi và mỗi thời điểm gặp tình huống khác nhau; vẫn (i) tái lập theo hạt giống, (ii) bảo đảm người chơi gặp bài học cốt lõi — *cả* tình huống "nên thuê thêm người" (đòn bẩy `ADD_STAFF` có lời, $\rho_{đỉnh}\gtrsim0{,}8$) *lẫn* "không nên thuê" (lỗ ròng, $\rho_{đỉnh}\lesssim0{,}7$, 18.10.4). Phạm vi: **chế độ S** (chơi thật). Chế độ D/oracle/golden **không đổi** (18.11.6).

| DEC | Quyết định (Economist) | Mục |
| :--- | :--- | :--- |
| DEC-168 | Tình huống = **một vector $\Omega(c,D)$ rút một lần cho mỗi (công ty, ngày)**, ghi vào luồng sự kiện (`ScenarioDrawn`) trước tick đầu của ngày; mọi oracle đọc vector đã ghi. Nhu cầu ngày $I_{eff}$ theo 18.11.1 — thoái hóa **đúng** về 18.1.2 khi $\nu=1,\Delta I=0,\omega_{ord}=1$ | 18.11.1 |
| DEC-169 | **Bảo đảm phủ bằng thiết kế mẫu** (lưới có nhiễu cho ngày cao điểm), **không** đổi hazard, không đổi hạt giống, không nhờ Teaching Director (E-12: Director chỉ *đọc* lịch, không sửa) | 18.11.4 |
| DEC-170 | Ngày cao điểm/đông vừa là **đám đông có mặt sẵn** (sự kiện khu phố, thi cử, hội chợ): cộng $\Delta I$ **không** nhân $d,s,\omega_w$; phần "thường" nhân thêm hằng chuẩn hóa $\nu$ để **bảo toàn nhu cầu trung bình** (DEC-110: không tạo cầu mới) | 18.11.2 |
| DEC-171 | Hạt giống dẫn xuất từ $(\text{worldSeed},\text{companyId},\text{stream},\text{tick})$ bằng **`ScenarioSeed.Derive`** (4 lần `Mix`, miền `"SCEN"` — công thức của code, thống nhất ở v0.10.6/INFO-4); khóa thời gian chỉ nhận tick đầu ngày $1440\,D$; thời tiết dùng chung theo vùng; không dùng đồng hồ máy/thứ tự kết nối; **không gieo lại khi tải lại/kết nối lại** | 18.11.5 |
| DEC-172 | Đối chiếu DEC-105 chế độ S: kiểm engine **có điều kiện** theo vector đã ghi; kiểm bộ sinh **không điều kiện** với dung sai tính theo $CV_\Omega$ | 18.8.4, 18.11.7 |

#### 18.11.1. Công thức tình huống và $\rho_{đỉnh}$

$$\boxed{\,I_{eff}(c,D)=d(D)\cdot\frac{T_{day}}{N_c+1}\cdot\nu\cdot s(D)\cdot\omega_w\cdot\omega_{ord}\;+\;\Delta I(c,D)\,},\qquad \lambda_{street}(t)=I_{eff}\cdot h(\text{giờ}(t))\ \ (\text{thay }I_{street,day}\,d\,s\,\omega\text{ của 18.1.2})$$

$d,s$: lịch xác định (2.4, 2.5; **chung cho mọi người chơi**, không ngẫu nhiên); $N_c$ = số quán cạnh tranh của công ty $c$ ở ngày $D$ (18.11.2-①); $\omega_w$ thời tiết đi bộ (2.6); $\omega_{ord}$ độ nhộn nhịp ngày thường; $\Delta I=a\cdot I_{def}$ (intent/ngày) chỉ khác 0 ở ngày cao điểm/đông vừa, $I_{def}=T_{day}\,n_{street}/(N_{def}+1)$ ($=200$ ở Khu ĐH, $n_{street}=1$). Với fixture VS1 (Beverage, 1 nhân viên kiêm quầy, 16:00, $\Pr_{MNL}=0{,}59$, $t_{prep}=2{,}5$; 18.8.7):

$$\rho_{đỉnh}=\frac{I_{eff}\,h_{16}\,s_{walk}\,\Pr_{MNL}}{60}\,t_{prep}=\kappa\,I_{eff},\qquad \kappa=\frac{0{,}095\times0{,}729\times0{,}59}{60}\times2{,}5=\mathbf{0{,}0017025}$$

*Kiểm:* F1 thứ Tư $I_{eff}=360\times0{,}98=352{,}8\Rightarrow\rho=0{,}601$ ✓ (18.8.7); F2 thứ Sáu $450\times1{,}22=549\Rightarrow0{,}935$ ✓. Đọc theo tích tải $\Pi=\rho/(3{,}0645)=\varphi\,d\,s\,\omega\cdots$: **F1/F2/F3 chỉ là các điểm của $\Pi$** — cùng một $\rho$ đạt được bằng nhiều tổ hợp (ví dụ $\rho\approx0{,}94$ = $N=3$ thứ Sáu ở chế độ D **hoặc** $N=8$ thứ Tư ngày cao điểm $a\approx2{,}2$ ở chế độ S: $108{,}8+440=548{,}8\Rightarrow0{,}934$). $\rho_{đỉnh}$ ở đây là **tại 1 nhân viên kiêm quầy**; người chơi có $c$ nhân sự: $\rho/c$ xấp xỉ `[GIA DINH]` (chưa kiểm — O-ECO-8). Mức khách nền: $\rho$ tại quầy yên tĩnh (N=8, thứ Tư, nắng, $\omega_{ord}=1$) $=0{,}0017025\times200\times0{,}555\times0{,}98=\mathbf{0{,}185}$.

#### 18.11.2. Các nguồn biến thiên, phân phối và nhãn

Mọi bảng dưới là **số nguyên** (ppm: $\sum=1.000.000$ chính xác; bps: $10^4=1{,}0$). Chọn lớp: `Pick(table, u)` $=$ chỉ số đầu tiên có tổng lũy kế $>u$, $u=\text{NextUInt}(\ldots,1.000.000)$ (multiply-shift, không chia, không float).

| # | Nguồn | Phạm vi / khóa | Phân phối (số nguyên) | Nhãn / khoảng tin cậy |
| :--- | :--- | :--- | :--- | :--- |
| ① | **Số quán cạnh tranh $N_c$** (⇒ $\varphi=n_{street}/(N+1)$) | theo công ty, rút lúc tạo; **trôi** mỗi 30 ngày | $N\in\{3,4,5,6,7,8,9,10,11,12,13\}$, ppm $=\{10.000;30.000;60.000;110.000;170.000;220.000;160.000;110.000;70.000;40.000;20.000\}$. Vùng khác: $N+1=\max(2,\text{round}(( N_j+1)(N_{def}+1)/9))$. Trôi: mỗi mốc 30 ngày, 25% đổi $\pm1$ (phản xạ ở 3 và 13) | `[GIA DINH]`. $\mathbb E[\varphi]/\varphi_{def}=\mathbf{1{,}046}$ (trong ±30% ✓), $CV(\varphi)=0{,}26$; **84%** khối lượng nằm trong $\varphi\pm30\%$ ($N\in6..11$), 10% ($N\le5$) và 6% ($N\ge12$) ở hai đuôi; $N=4$ (F1) 3%, $N=3$ (F2) 1%; $N=2$ (F3) ngoài miền ⇒ chỉ chế độ D |
| ② | **Nguyên mẫu phân khúc** (nhân phân khúc khách) | theo công ty | $\{\text{Cân bằng};\text{Thiên SV};\text{Thiên VP}\}$ ppm $\{500.000;250.000;250.000\}$. Cơ cấu SV tiết kiệm/SV ảo/NV VP/Dân cư/Vãng lai (%): $42/18/22/12/6$; $50/22/14/9/5$; $34/14/30/15/7$ (trung bình **đúng** $42/18/22/12/6$ của 2.8) | `[GIA DINH]` ±5 điểm %. Hệ quả cấp 2: AOV $43{,}98\to41{,}56/46{,}40$ nghìn (−5,5%/+5,5%), hệ số kiên nhẫn TB: cân bằng $1{,}038$, thiên SV $1{,}094$, thiên VP $0{,}982$; làm dịch ngưỡng hòa vốn đòn bẩy $\lesssim\pm0{,}01$ trong $\rho$ (CM/lượt bỏ $\pm5{,}5\%$) — **bỏ qua** trong chứng minh phủ |
| ③ | **Thời tiết $\omega_w$** | **dùng chung theo (vùng, ngày)** | 5 trạng thái của 2.6: $\omega_{walk}$ bps $\{10000;8800;10500;7200;3500\}$, ppm $\{450.000;150.000;200.000;140.000;60.000\}$; $\mathbb E=0{,}9138$. Độc lập theo ngày (không có nhớ) | **(2.6 giữ nguyên)**; i.i.d. theo ngày là đơn giản hóa `[GIA DINH]` (thực tế có cụm mưa) |
| ④ | **Độ nhộn nhịp ngày thường $\omega_{ord}$** | theo (công ty, ngày) | bps $\{7500;9500;11500;14500;18000\}$, ppm $\{250.000;300.000;250.000;150.000;50.000\}$; $\mathbb E=1{,}0675$, $CV=26{,}5\%$ | `[GIA DINH]` ±30% độ phân tán; gồm ngày lương, nghỉ học đột xuất, sự kiện nhỏ |
| ⑤ | **Ngày cao điểm có lịch** (sự kiện khu phố/hội chợ/thi cử lớn) | theo công ty, **lưới có nhiễu** khối $B=12$ ngày (18.11.4) | xác suất mỗi ngày $=1/12$ (8,3%); $a\in\{2{,}0;2{,}4;2{,}8;3{,}2\}$, ppm $\{250.000;350.000;250.000;150.000\}$ ($\mathbb E[a]=2{,}52$ ⇒ $\Delta I=400$–$640$ intent/ngày ở Khu ĐH) | **`[GIA DINH]` — thiết kế sư phạm, không có số liệu thật**; tần suất 1/12 ngày **cao hơn thực tế** (O-ECO-6) |
| ⑥ | **Ngày đông vừa** | theo (công ty, ngày), i.i.d. trên ngày không cao điểm | xác suất $25\%$; $a\in\{0{,}8;1{,}1;1{,}4\}$, ppm $\{300.000;450.000;250.000\}$ ($\mathbb E=1{,}085$) | `[GIA DINH]` — nguồn của tình huống $\rho\in[0{,}5;0{,}7]$ ("không nên thuê") |
| ⑦ | **Hằng chuẩn hóa $\nu$** | hằng theo bộ luật | $\nu=\dfrac{1-p_5\,\mathbb E[a]-(1-p_5)\,p_6\,\mathbb E[a_6]}{\mathbb E[\omega_w]\,\mathbb E[\omega_{ord}]}=\dfrac{1-0{,}2100-0{,}2487}{0{,}9138\times1{,}0675}=\mathbf{0{,}5550}$ → `NuBps=5550` | bảo toàn nhu cầu trung bình: tại $d\,s=1$, $N=N_{def}$ ⇒ $\mathbb E[I_{eff}]=I_{def}$ (kiểm giải tích; số đo trên 180 ngày lịch xem tiếp). Trên 180 ngày lịch 6 tháng: **$+3{,}1\%$** (đo) vì $\Delta I$ không nhân $d,s$; cùng $\mathbb E[\varphi]$ +4,6% ⇒ **cầu S trung bình ≈ +5,8% so với oracle D** — trong ±30% của $\varphi$ |
| ⑧ | **Mật độ khách theo khu/ngày** | xác định | $P,\ T_{day},\ N_{def}$ theo vùng (15.4, 18.1.1); $d(D)$ theo thứ (2.4); $s(D)$ theo lịch (2.5) — **không ngẫu nhiên** (công bằng bảng xếp hạng: mọi người cùng lịch); riêng cú sốc nhu cầu theo người chơi đi qua ①④⑤⑥ | `[GIA DINH]` như đã ghi ở 2.2/15.4 |
| ⑨ | Sự cố ngoại sinh (INC-04 đông đột xuất, mất mạng, …) | hazard theo tick (18.4) | **không đổi**; không tính trong bảng phủ cơ sở (chỉ làm tăng phủ "không nên thuê", 18.11.4) | — |

**Vì sao phần "thường" bị nhân $\nu=0{,}555$ (rủi ro cần biết):** để *ngày cao điểm* đủ lớn mà tổng nhu cầu không phồng, ngày thường thực sự **yên tĩnh hơn oracle ≈ 46%** (≈ 54% nhu cầu trung bình đến từ ngày thường, ≈ 46% từ ngày cao điểm/đông vừa). Đây là hệ quả **không tránh khỏi** của yêu cầu phủ (không có nó thì chỉ 22% người chơi gặp tình huống có lời, 18.11.4) — O-ECO-5.

**Mã lệnh tham chiếu (số nguyên; Tech Lead cài đặt):**

```
dayIndex = tick / 1440
// v0.10.6 (INFO-4): MỘT công thức = ScenarioSeed.Derive của code (18.11.5); NextUInt = CounterRng.NextUInt
Lc = ScenarioSeed.Derive(worldSeed, companyId, Load, 0)            // hạt giống kịch bản của công ty (= ForDay(w,c,0,Load))
Lr = ScenarioSeed.DeriveRegion(worldSeed, regionId)                // = Mix⁴ với miền "REGN" (18.11.5; Tech Lead thêm khi làm ScenarioGenerator)
N0    = NVals[Pick(NPpm, NextUInt(Lc, ScnStatic, 0, 0, 1e6))];  arche = NextUInt(Lc, ScnStatic, 0, 1, 100) -> {<50:0, <75:1, else 2}
for m in 1..dayIndex/30: if NextUInt(Lc, ScnChurn, m, 0, 100) < 25: dir = NextUInt(Lc, ScnChurn, m, 1, 2)==0 ? -1 : +1; N += dir (phản xạ nếu ra [3;13])
w     = Pick(WPpm,   NextUInt(Lr, ScnWeather, dayIndex, 0, 1e6))
ord   = Pick(OrdPpm, NextUInt(Lc, ScnOrd,     dayIndex, 0, 1e6))
off   = NextUInt(Lc, ScnPeak, 0xFFFFFFFF, 0, B);  k = (dayIndex+off)/B;  pos = NextUInt(Lc, ScnPeak, k, 0, B)
peak  = ((dayIndex+off) % B == pos);   a = peak ? APpm[Pick(.., NextUInt(Lc, ScnPeakMag, dayIndex, 0, 1e6))] : 0
mid   = !peak && NextUInt(Lc, ScnMid, dayIndex, 0, 100) < 25;  a = mid ? A6[Pick(.., NextUInt(Lc, ScnMid, dayIndex, 1, 1e6))] : a
Ieff  = d * (T_day*1000/(N+1)) * NuBps * s * wBps * ordBps (mỗi phép nhân-chia 10^4 làm tròn half-away, DEC-090) + a * Idef   // milli-intent/ngày
```

*Triển khai engine:* `IntentPerDay`$:=T_{day}/(N+1)\cdot\nu\,\omega_w\,\omega_{ord}$ đi qua `DemandCalculator` như cũ (đã nhân $d,s,h$); thêm trường **`ExtraIntentPerDay`** (milli) cộng **sau** $d\,s$ và **trước** tách theo $h(\text{giờ})$ (đây là thay đổi engine duy nhất; $\Delta I=0$ ⇒ bit-giống bản cũ).

#### 18.11.3. Phân phối $\rho_{đỉnh}$ (mô phỏng 20.000 công ty × 180 ngày, Khu ĐH, 1 nhân viên, Erlang-4)

**Đường INC-01 theo $\rho_{đỉnh}$ (hiệu chuẩn lại đúng 18.8.7/18.10.4; luật R12, cả ngày 06–22h):**

| $\rho_{đỉnh}$ | 0,2 | 0,3 | 0,4 | 0,5 | 0,6 | 0,7 | 0,75 | 0,8 | 0,9 | 1,0 | 1,1 | 1,2 |
| :--- | :-: | :-: | :-: | :-: | :-: | :-: | :-: | :-: | :-: | :-: | :-: | :-: |
| % ngày có INC-01 | 0,2 | 1,9 | 6,6 | 19,5 | 39,9 | 65,8 | 76,4 | 84,9 | 95,2 | 99,1 | 99,9 | 100 |
| INC-01/ngày | 0,00 | 0,02 | 0,07 | 0,21 | 0,49 | 0,99 | 1,29 | 1,68 | 2,57 | 3,68 | 4,93 | 6,16 |

(Đối chiếu bảng 18.10.4: 3%/40%/74%/76%/96%/100% ↔ mô phỏng này 2,9%/40,3%/73,1%/75,5%/97,3%/100%.) **Lớp lợi ích đòn bẩy** theo 18.10.4: **L (không nên thuê)** $\rho<0{,}70$ (lãi ròng ≈ −28 nghìn ở 0,60, ≈ 0 quanh 0,73); **M (hòa vốn)** $0{,}70\le\rho<0{,}80$ (+6…+7 nghìn ở 0,75); **H (nên thuê)** $\rho\ge0{,}80$ (≈ +60 nghìn ở 0,80, +209 nghìn ở 0,94).

**Phân phối theo ngày (bộ sinh đề xuất):** $\rho<0{,}5$: **76,2%** · $[0{,}5;0{,}7)$: **12,9%** · $[0{,}7;0{,}8)$: **2,4%** · $[0{,}8;1{,}3]$: **8,0%** · $>1{,}3$: **0,6%**; ngày có INC-01: **16,2%**. Xác suất vượt ngưỡng ($N$ theo ppm): $\rho\ge0{,}5$: 24,1% · $\ge0{,}6$ (F1 thứ Tư): **16,2%** · $\ge0{,}75$ (F1 thứ Sáu): **9,7%** · $\ge0{,}8$: 8,7% · $\ge0{,}94$ (F2): **6,0%** · $\ge1{,}0$: 4,8% · $\ge1{,}25$ (F3): **1,0%**. Khi ngày cao điểm: $\Pr(\rho\ge0{,}8)=\mathbf{93{,}5\%}$ (các ngày còn lại do bão/Tết/$a$ thấp). $CV_\Omega$ của $I_{eff}/I_{oracle}$ theo ngày $=0{,}91$ (đo; $N=8$ cố định 0,92).

**Số ngày $\rho\ge0{,}8$ trong 30 ngày của một người chơi:** 0 ngày: 0,4% · 1: 7,3% · 2: 43,7% · 3: 38,2% · $\ge4$: 10,5%.

#### 18.11.4. Chứng minh phủ bài học (30 ngày game) và cơ chế bảo đảm

**Định nghĩa.** Người chơi $p$ với cửa sổ $H$ ngày game bắt đầu ngẫu nhiên trong lịch 26 tuần (lịch $s$ `[GIA DINH]`: nhập học 1,10; thi 1,18 ×2 đợt; Tết 0,45; hồi phục 0,80). **A** = có ≥1 ngày với $\rho_{đỉnh}\ge0{,}8$ **và** INC-01 bật (tình huống "nên thuê" thật sự xảy ra); **B** = có ≥1 ngày với $\rho_{đỉnh}<0{,}7$ **và** INC-01 bật ("không nên thuê"). Mô phỏng: bộ sinh số nguyên 18.11.2 + hàng đợi 1 nhân viên (Erlang-4, kiên nhẫn $T_{min}+\text{Exp}$, $m=1$, $t_{ord}=17$ s, luật INC-01 R12), 20.000 người chơi, `companyId` liên tiếp.

**Bước 1 — Không đạt nếu chỉ dùng $d,s,\omega_w$, $N_{region}$ trong $\varphi\pm30\%$ (ABL1/ABL2):**

| Cấu hình (không ngày cao điểm/đông vừa) | A, $H=14$ | A, $H=30$ | A, $H=45$ | B, $H=30$ |
| :--- | :-: | :-: | :-: | :-: |
| ABL1: phân phối $N$ ở 18.11.2 + $d,s,\omega_w,\omega_{ord}$ | 15,0% | **22,0%** | 27,0% | 77,2% |
| ABL2: như ABL1 nhưng **cắt cứng** $N\in[6;11]$ ($\varphi\pm30\%$) | 7,5% | **13,9%** | 18,7% | 77,4% |

⇒ **~78–86% người chơi sẽ không bao giờ gặp tình huống "nên thuê" trong 30 ngày** (kể cả 45 ngày: 73–81%). Nguyên nhân (tính tay): $\rho=3{,}0645\,\varphi\,d\,s\,\omega$; mặc định $\varphi=1/9$ ⇒ $0{,}340\,d\,s\,\omega$; tổ hợp tốt nhất tự nhiên ($d=1{,}22$, $s=1{,}18$, $\omega_w=1{,}05$, $\varphi$ ở mép +30%) chỉ $0{,}66<0{,}8$. Phần **B** thì dễ (77%) vì ngày $\rho\in[0{,}5;0{,}7]$ tự nhiên có.

**Bước 2 — Cơ chế đề xuất (ngày cao điểm có lịch + ngày đông vừa, ⑤⑥).** *Lưới có nhiễu:* chia dòng ngày thành khối $B=12$ ngày lệch pha $\text{off}_c\in[0;12)$ riêng từng công ty; trong mỗi khối có **đúng một** ngày cao điểm tại vị trí rút ngẫu nhiên. Tính chất (kiểm bằng mô phỏng): (i) **biên mỗi ngày đúng $1/12$** (vị trí đều trong khối ⇒ không đổi kỳ vọng/hazard); (ii) khoảng cách giữa hai ngày cao điểm $\in[1;2B-1]=[1;23]$ — mô phỏng đo **max = 23, TB = 11,96** ⇒ **mọi cửa sổ $\ge23$ ngày chứa ≥1 ngày cao điểm — bảo đảm tất định**; (iii) không lưu trạng thái (hàm thuần của $S_c$, `dayIndex`); (iv) Teaching Director có thể **đọc** lịch ($\text{ScenarioPreview}$) để chọn *thẻ dạy nào bật trước* nhưng không đổi lịch/hazard/hạt giống (E-12).

**Kết quả cấu hình đề xuất ($B=12$, đông vừa 25%, $\nu=0{,}555$), % người chơi:**

| Cửa sổ $H$ (ngày game) | A | B | **cả A và B** | **chưa từng A** | chưa từng B | cả A,B khi tính thêm INC-04 |
| :--- | :-: | :-: | :-: | :-: | :-: | :-: |
| 7 | 53,2 | 35,8 | 18,3 | 46,8 | 64,2 | 20,2 |
| 14 | 86,2 | 58,3 | 50,4 | 13,8 | 41,7 | 54,0 |
| **21** | **96,9** | 72,8 | 70,6 | **3,1** | 27,2 | 74,4 |
| **30** | **99,4** | 84,4 | **83,8** | **0,6** | 15,6 | **86,8** |
| 45 | 100,0 | 93,5 | **93,5** | 0,0 | 6,5 | 95,4 |

**Ablation (cùng $H=30$):** thiếu lưới (ngày cao điểm i.i.d. Bernoulli 1/12): A **92,4%** (chưa từng A 7,6% — **không đạt** ≤5%), cả hai 77,4%; có lưới nhưng không có ngày đông vừa: A 99,8% nhưng B chỉ **51,6%**, cả hai 51,5%. ⇒ lưới là thứ **bảo đảm A**; ngày đông vừa là thứ **cho B**.

**Kết luận và ngưỡng đề xuất (`[GIA DINH]`, người chơi điển hình = người có lịch 21–45 ngày game):**

1. **Chưa từng gặp tình huống "nên thuê" (A):** $\le5\%$ ở $H=21$ (đo 3,1%) và $\le1\%$ ở $H=30$ (đo 0,6%); **tất định** $\ge$ 1 ngày cao điểm trong mọi cửa sổ 23 ngày.
2. **Chưa từng gặp "không nên thuê" (B):** $\le16\%$ ở $H=30$ (đo 15,6%; 12,7% khi tính INC-04) và $\le7\%$ ở $H=45$ (đo 6,5%; 4,6%). *Không đạt* ngưỡng 5% ở $H=30$ cho B — chấp nhận vì B là tình huống **đối chiếu** (người chơi lý trí không thuê và không mất gì); muốn $\le5\%$ ở 30 ngày phải tăng mạnh tần suất ngày đông vừa (ước $\ge40$–$45\%$, **chưa mô phỏng**) ⇒ $\nu$ xuống dưới ≈0,45 (ngày thường còn quá vắng) — **không khuyến nghị**.
3. **Cả hai loại trong 30 ngày:** **83,8%** (86,8% với INC-04); trong 45 ngày **93,5%** (95,4%). Với cửa sổ ngắn (7–14 ngày) *không thể* bảo đảm trên toàn bộ người chơi (14 ngày: A 86,2%, cả hai 50,4%) — nếu cần phủ sớm: tùy chọn `NewCompanyAnchor` (O-ECO-9).
4. **Quy đổi thời gian thật** (để BA/Giảng viên đặt "khoảng chơi hợp lý"): 1 ngày game = 24 giờ game = 144 phút thật ở shard online (1 giờ game = 6 phút) ⇒ $H=21$: **50 giờ**, $H=30$: **72 giờ** online; tập lái 1 s/tick: 1 ngày game = 24 phút ⇒ $H=21$: **8,4 giờ** (nếu tua đêm: 5,6 giờ). Đây là khoảng **rất dài** so với một phiên chơi; do đó **lịch cao điểm phải được dùng cùng tính năng "tua ngày"/nhảy tới sự kiện** (BA) nếu muốn đo phủ trong các phiên thật.

**Giới hạn của chứng minh (không che):** (a) chỉ $c=1$ (fixture VS1; $c\ge2$ xem O-ECO-8); (b) 18.10.4 gắn ngưỡng 0,7/0,8 vào mô phỏng $CM=34.500$ đ/khách, $w_{PT}=30.000$ — đổi các số này dịch ngưỡng; (c) nguyên mẫu phân khúc không có trong mô phỏng (dịch $\lesssim0{,}01$); (d) lịch mùa $s$ là `[GIA DINH]` (cú sốc Tết **không** làm hỏng phủ A vì $\Delta I$ độc lập $s$: A 99,4% trên mọi vị trí cửa sổ gồm cả Tết); (e) INC-04 chỉ được tính ở cột cuối (đó là *cận trên* phủ B; engine VS1 chưa có INC-04).

#### 18.11.5. Dẫn xuất hạt giống theo $(\text{worldSeed},\text{companyId},\text{tick})$ — DEC-171

**[v0.10.6 — INFO-4 của `src/TEST_REPORT_VS1_5B.md` §10; việc E-20 `06` §6.8] MỘT công thức duy nhất = công thức của code `ScenarioSeed` (`src/CapitalPulse.Sim/Domain/Simulation/ScenarioSeed.cs`, `04` §20.4B).** Bản v0.10.5 ($S_c=\text{SplitMix64.Derive}(\text{worldSeed}\oplus\text{"COMPANY1"},\text{companyId})$, miền `"REGION_1"`) **bị thay thế**, không dùng nữa.

**Quy tắc (hàm thuần, không trạng thái chia sẻ):**

$$\text{Derive}(w,c,\text{stream},t)=\text{Mix}\big(\text{Mix}\big(\text{Mix}\big(\text{Mix}(w\oplus\text{DOM}_{SCEN})+c\big)+\text{stream}\big)+t\big),\quad \text{DOM}_{SCEN}=\texttt{0x5343454E00000001}\ (\text{"SCEN"})$$

`Mix` = `SplitMix64.Mix` (= `Finalize(x + 0x9E3779B97F4A7C15)`), cộng modulo $2^{64}$; `stream` ∈ `ScenarioStream{Base=0, Load=1, Incident=2}` (chỉ thêm cuối). Ba hạt giống dùng trong game, **chỉ ba**:

| Ký hiệu | Công thức | Helper code | Dùng cho | Đổi khi |
| :--- | :--- | :--- | :--- | :--- |
| $S_{c,D}$ (hạt giống phố của công ty, ngày $D$) | $\text{Derive}(w,c,\text{Base},1440D)$; $S_{c,0}$ = `ForCompany(w,c)` | `ForDay(w,c,D)` | `State.WorldSeed`$:=S_{c,D}$ ⇒ `CounterRng.Hash(S_{c,D}, kind 0..8, agentId, counter=tick)` và `RngStreams.FromSeed(S_{c,D})` (stream có trạng thái: `StreetSpawn`, …) | **chỉ** ở ranh ngày tick $1440D$ (ngày đầu của công ty: $D=\lfloor tick_{tạo}/1440\rfloor$) |
| $L_c$ (hạt giống kịch bản của công ty) | $\text{Derive}(w,c,\text{Load},0)$ | `Derive(w,c,Load,0)` | vector $\Omega(c,D)$: mọi kind 9,10,12–15 ở bảng dưới; khóa thời gian đi vào `agentId` (= `dayIndex`, mốc tháng $m$, khối $k$) | không đổi suốt đời công ty |
| $L_r$ (hạt giống thời tiết của vùng) | $\text{Mix}(\text{Mix}(\text{Mix}(\text{Mix}(w\oplus\text{DOM}_{REGN})+\text{regionId})+\text{Load})+0)$, $\text{DOM}_{REGN}=\texttt{0x5245474E00000001}$ ("REGN") | **chưa có** — Tech Lead thêm `DeriveRegion` cùng họ khi làm `ScenarioGenerator` | kind 11 `ScnWeather` | không đổi |

(`ScenarioStream.Incident`: `Derive(w,c,Incident,1440D)` cho thứ tự/thời điểm gắn thẻ của bộ điều phối giáo dục — chỉ thứ tự/thời điểm, không hazard, E-12.) Kết quả mọi lần rút là hàm của $(\text{worldSeed},\text{companyId},\text{regionId},tick)$ đúng DEC-165: ở mức khách/tick khóa là `counter=tick`; ở mức vector ngày khóa là `dayIndex`$=\lfloor tick/1440\rfloor$ (rút một lần/ngày, DEC-168).

**Vì sao chọn bản code (không phải bản spec v0.10.5):** (a) đã cài đặt, đã kiểm: Tester viết lại độc lập khớp 200.000 bộ, **900.195 tổ hợp 0 trùng**, Hamming 32,05/64; Economist viết lại độc lập (chương trình C# riêng, không dùng `src/`) khớp hai vector ghim và quét 120.400 hạt giống ($S_{c,D}$ 300 công ty × 400 ngày + $L_c$ + 100 $L_r$) **0 trùng**; (b) có tách miền theo `stream` mà bản spec không có — bản v0.10.5 dùng **cùng** $S_c$ cho phố lẫn kịch bản, chỉ tách bằng `kind`; (c) miền `"SCEN"` đã được test là không trùng `SplitMix64.Derive(worldSeed,i)` của `RngStreams`; (d) hai bản đều là chuỗi finalizer SplitMix64 nên tính chất thống kê I1–I7 không có lý do để khác, nhưng **phải đo lại trên bản này** (T-S2). Giữ hai công thức = hai bộ vector ghim = lỗi truy vết; không có lợi ích kinh tế nào khi giữ bản spec.

**Vì sao không gieo lại ở thời điểm bất kỳ (chặn lỗ hổng):** `ForMoment(w,c,tick)` với `tick` = lúc tải lại/kết nối lại **bị cấm trong chơi thật**. Nếu hạt giống phụ thuộc thời điểm tải lại, người chơi tập lái có thể thoát–vào lại để *rút lại phần còn lại của ngày xấu* (tránh INC-01, đổi dòng khách) — lỗ hổng save-scum, phá DEC-166 (công bằng) và X4. Tải lại khôi phục từ snapshot (gồm trạng thái stream); chỉ ranh ngày $1440D$ được gieo $S_{c,D}$. `ForMoment` chỉ dùng trong test.

| `StreetRngKind` mới (**chỉ thêm cuối**; giá trị là hợp đồng) | Hạt giống | `agentId` | `counter` / cận | Dùng cho |
| :--- | :--- | :--- | :--- | :--- |
| 9 `ScnStatic` | $L_c$ | 0 | 0 / $10^6$; 1 / 100 | $N_0$; nguyên mẫu phân khúc |
| 10 `ScnChurn` | $L_c$ | mốc tháng $m$ | 0 / 100; 1 / 2 | trôi $N$ ±1 |
| 11 `ScnWeather` | **$L_r$** | `dayIndex` | 0 / $10^6$ | $\omega_w$ (chung vùng) |
| 12 `ScnOrd` | $L_c$ | `dayIndex` | 0 / $10^6$ | $\omega_{ord}$ |
| 13 `ScnPeak` | $L_c$ | `0xFFFFFFFF` (pha); khối $k$ | 0 / $B$ | $\text{off}_c$; vị trí ngày cao điểm |
| 14 `ScnPeakMag` | $L_c$ | `dayIndex` | 0 / $10^6$ | độ lớn $a$ |
| 15 `ScnMid` | $L_c$ | `dayIndex` | 0 / 100; 1 / $10^6$ | ngày đông vừa; độ lớn |

**Vector ghim cho T-S1** (worldSeed $=20.251.123$, companyId $=960.001$; Economist tính độc lập 2026-11-26): $S_{c,0}$ = `ForCompany` = **9755607390723110995** (khớp test code); $S_{c,1}$ = `ForDay(…,1)` = `ForMoment(…,1440)` = **3773663613223255306** (khớp test code); $L_c$ = **3474267508174049937**; $L_r$(regionId 1) = **14514522196666773222** (đề xuất, chưa có trong code). Rút trên $L_c$: `ScnStatic` $u=223.968\Rightarrow N_0=7$; nguyên mẫu $u=13\Rightarrow$ Cân bằng; `ScnOrd` ngày 0/1/2: $u=95.839/932.139/168.898\Rightarrow$ chỉ số 0/3/0 ($\omega_{ord}=0{,}75/1{,}45/0{,}75$); $\text{off}_c=9$; ngày cao điểm trong $[0;24)$: **10 và 19** (khoảng cách 9 ≤ 23 ✓).

**Bảo đảm bắt buộc:** (1) **công ty khác nhau ⇒ chuỗi khác nhau:** hàm của `companyId`, `Mix` là song ánh 64-bit; (2) **tái lập hoàn toàn:** cùng $(\text{worldSeed},\text{companyId},\text{regionId},\text{dayIndex})$ ⇒ cùng vector, trên mọi máy/luồng; (3) **không phụ thuộc thứ tự kết nối** (không có bộ đếm toàn cục "công ty thứ $k$ vào"); (4) **không đồng hồ máy** — cấm `System.Random`, `Guid.NewGuid`, `DateTime.*`, `string.GetHashCode()` (ngẫu nhiên hóa theo tiến trình trong .NET), thứ tự duyệt `Dictionary/HashSet`, id luồng; (5) **tải lại không re-roll** (X4): không gieo lại ngoài ranh ngày (xem trên); (6) `ScenarioMode=Fixed` (chế độ D, golden cũ) dùng **seed legacy** $S_{c,D}:=\text{worldSeed}$ (hằng, không gieo lại theo ngày) và vector đặt tay (không dùng $L_c,L_r$) để các golden hiện có không đổi hash (cờ vào `rulesetVersion`); (7) thời tiết chung vùng là có chủ đích (công bằng; `WeatherScope=Region|Company` cấu hình được, O-ECO-7) — **đây là chỗ duy nhất** hai công ty được phép tương quan.

**Yêu cầu độc lập thống kê giữa công ty và cách kiểm** (đã chạy trên bộ sinh tham chiếu, 200 công ty `920001..920200` × 400 ngày; 100.000 `companyId` liên tiếp):

| # | Kiểm | Tiêu chí | Kết quả đo |
| :--- | :--- | :--- | :--- |
| I1 | Tương quan Pearson từng cặp của chuỗi $\omega_{ord}$ (19.900 cặp) | $\|\bar r\|\le0{,}005$ và không cặp nào $>4/\sqrt n$ ($n=400$: 0,200) | $\bar r=-0{,}0004$; max 0,197; 0 cặp vượt |
| I2 | Tương quan chuỗi cờ ngày cao điểm (lưới làm chuỗi **không i.i.d.** ⇒ so với **null thiết kế**: cùng lưới, nhưng pha/vị trí lấy từ nguồn ngẫu nhiên độc lập) | RMS không lớn hơn null quá 10% | ours **0,0512** vs null 0,0512 (iid lý thuyết 0,0500); max 0,293 vs 0,240 *(đuôi dày do tính tuần hoàn, không dùng max làm tiêu chí)* |
| I3 | Trùng ngày cao điểm của hai id liền kề | $\|\text{đo}-1/B^2\|\le3\sigma$ | 0,623% vs 0,694% kỳ vọng ($\sigma\approx0{,}03$%; lệch 2,4σ — trong 3σ) |
| I4 | $\chi^2$ của $N_c$ trên $10^5$ id liền kề; tỷ lệ nguyên mẫu | $\chi^2(10)\le18{,}3$ (5%); nguyên mẫu 50/25/25 ±0,5 | $\chi^2=4{,}73$; 50,0/24,9/25,1% |
| I5 | Tương quan $N_c$ với $N_{c+1}$ (id liền kề) | $\le4/\sqrt{n}=0{,}0126$ | 0,0028 |
| I6 | Hiệu ứng tuyết lở: lật 1 bit `companyId` | Hamming TB $32\pm0{,}3$ / 64 | 31,96 |
| I7 | Thời tiết: cùng vùng–cùng ngày giữa hai công ty; khác vùng | cùng vùng: trùng 100%; khác vùng: trùng $=\sum p_i^2=28{,}8\pm3{,}0$% (3σ, 2.000 ngày) | 2000/2000; 28,9% (577/2000) |

Kiểm này là **test CI** (xem 18.11.7 T-S2), chạy trên chính cài đặt của Tech Lead (không chỉ trên mô phỏng của Economist).

#### 18.11.6. Quan hệ với chế độ D, F1/F2/F3 và DEC-105

- **Chế độ D / `ScenarioMode=Fixed`:** vector được *đặt tay* (ví dụ F1 $=\{N=4,\ d=0{,}98,\ \nu=1,\ \Delta I=0,\ \omega=1\}$; F2 $=\{N=3,\ d=1{,}22\}$; F3 $=\{N=2,\ d=1{,}22\}$) — **đúng** các số 18.10.4 (SeasonBps 10.000/12.500/16.667 vẫn là cách đặt trong `Inc01Scenario`). Toàn bộ oracle T0–T22, golden `inc01.*`, replay F2 **không đổi**.
- **Vị trí của F1/F2/F3 trong phân phối S:** F1 thứ Tư ($\rho=0{,}60$) ≈ phân vị 84% theo ngày; F1 thứ Sáu (0,75) ≈ 90%; **F2 (0,94) ≈ 94%**; F3 (1,25) ≈ 99%. Nghĩa là F2 — tình huống "dạy học" — **xuất hiện tự nhiên ≈ 1 ngày trong 17**, F1 thứ Tư ≈ 1 trong 6: người chơi thật gặp cả hai mà không bị gán.
- **Replay/minh họa:** chọn hạt giống $(\text{worldSeed},\text{companyId})$ sao cho bộ sinh S cho ngày cao điểm ở $\rho\approx0{,}94$ — thay vì ép fixture; vẫn là `Fixed` nếu muốn tất định tuyệt đối.

#### 18.11.7. Đối chiếu DEC-105 ở chế độ S và kiểm thử bộ sinh (T-S1..T-S8)

Dung sai engine ở chế độ S: **có điều kiện** theo vector (bảng 18.8.4 mở rộng ở trên) — vì $CV_\Omega=0{,}91$, phương sai tình huống ($0{,}83\,E^2$) lấn át phương sai Poisson ($E$) khi $E\gtrsim2$; **không so không điều kiện** với oracle. Kiểm thử **bộ sinh** (không phải engine):

| # | Kiểm thử | Oracle | Dung sai |
| :--- | :--- | :--- | :--- |
| **T-S1** | Tái lập + bất biến thứ tự | cùng $(\text{worldSeed},\text{companyId},\text{regionId},\text{dayIndex})$ ⇒ cùng vector bit-đồng; tạo công ty theo 5 hoán vị ⇒ vector không đổi; `worldSeed+1` ⇒ vector khác; **khóa vector ghim của 18.11.5** ($S_{c,0}$, $S_{c,1}$, $L_c$, $L_r$ và các lần rút $N_0$, $\omega_{ord}$ ngày 0–2, $\text{off}_c$, ngày cao điểm 10/19) — đổi công thức/hằng ⇒ đỏ | **0** vi phạm |
| **T-S2** | Độc lập giữa công ty | I1–I7 (18.11.5) | theo bảng I1–I7 |
| **T-S3** | Khớp phân phối từng nguồn | $\chi^2$ cho ①②③④⑤⑥ so với ppm | $\chi^2\le\chi^2_{0{,}99}(df)$ ($M\ge10^5$ mẫu) |
| **T-S4** | Bảo toàn nhu cầu | $\mathbb E[I_{eff}]=I_{def}\,d\,s$ tại $N=N_{def}$ (chuẩn hóa tại $ds=1$) | $\pm1\%$ ($M\ge10^5$); đồng thời $\mathbb E[\varphi]/\varphi_{def}\in[0{,}7;1{,}3]$ |
| **T-S5** | Phủ bài học | bảng 18.11.4, $H=21,30,45$ (chạy bộ sinh + hàng đợi tham chiếu $M\ge2.000$ người) | A chưa từng $\le5\%$ ($H=21$), cả hai $\ge80\%$ ($H=30$): $\pm3\sqrt{p(1-p)/M}$ + $\pm3$ điểm % do `[GIA DINH]` |
| **T-S6** | Khoảng cách ngày cao điểm | mọi cặp liên tiếp $\le2B-1=23$; biên $1/B$ ($\pm3\sigma$) | **0** vi phạm khoảng cách |
| **T-S7** | Chế độ D không đổi | golden `inc01.*`, `slice*` giữ hash; `ScenarioMode=Fixed` ⇒ $\nu=1,\Delta I=0$ | **0** |
| **T-S8** | Có điều kiện | T0/T5 chạy với $I_{eff}$ đã ghi, $M\ge100$ | như 18.8.4 (không nới) |

#### 18.11.8. Việc cho vai trò khác

| Vai trò | Việc |
| :--- | :--- |
| **Tech Lead** | (1) `ScenarioGenerator` hàm thuần theo 18.11.2/18.11.5; thêm `StreetRngKind` 9..15 (chỉ cuối enum); hạt giống theo 18.11.5 v0.10.6 (`ScenarioSeed.ForDay(…,Base)` ở ranh ngày, $L_c$=`Derive(…,Load,0)`, thêm `DeriveRegion` miền "REGN"; không gieo lại khi tải lại); `ExtraIntentPerDay`; sự kiện `ScenarioDrawn{dayIndex,N,arche,wIdx,ordIdx,peakIdx,midIdx,IeffMilli,rhoBps}` vào luồng + snapshot; cờ `ScenarioMode={Fixed,S}` + `SeedDerivation={Legacy,PerCompany}` trong `rulesetVersion` (golden cũ giữ `Legacy`). (2) Test T-S1..T-S8, đặc biệt **T-S1 (hoán vị thứ tự tạo công ty)** và **T-S2 (I1–I7)**; lint cấm `System.Random/Guid/DateTime/GetHashCode` trong `Sim`. (3) Telemetry phủ bài học: mỗi (công ty, ngày) ghi lớp $\rho$ (L/M/H), INC-01 bật?, người chơi có phản hồi?; báo cáo % người chơi theo cửa sổ 14/21/30/45 ngày. (4) `ScenarioPreview(c, D..D+H)` chỉ đọc cho Director. |
| **Giảng viên** | Rubric/KN **không gắn một fixture**: LO-85 đánh giá theo *lớp* ($\rho$ L/M/H) — "quyết định thuê phù hợp lớp" (thuê ở H, không thuê ở L), không theo kết quả một kịch bản. Chỉ số phủ bài học = telemetry (3); bài "thêm người cứu khách" chỉ kể khi ngày thuộc H; câu thoại 7 khách = 196.000đ chỉ dùng ở H. Director đổi **thứ tự/thời điểm gắn thẻ** theo `ScenarioPreview`, không đổi hazard/hạt giống. Quyết định: dạy B (L) trước hay A (H) trước ở U1–U2. |
| **BA** | AC "tình huống khác nhau giữa người chơi" (hai công ty cùng worldSeed ⇒ vector khác; một công ty tải lại ⇒ vector giống); AC phủ ($\ge96\%$ có A trong 21 ngày game; $\ge83\%$ cả hai trong 30); BR-064..066 (đã đánh số, `03` v1.10.6): cú sốc "ngày cao điểm" hiển thị cho người chơi là **sự kiện có tên** (không phải số ngẫu nhiên vô danh); quyết định **O-ECO-4..9**; cân nhắc "tua ngày/nhảy tới sự kiện" cho phiên ngắn. |
| **Tester** | T-S1..T-S8 (oracle ở bảng trên); ví dụ tay: $\rho=\kappa I_{eff}$ với $I_{eff}$ từ 3 tổ hợp (Khu ĐH, $N=8$): thứ Tư thường $=200\times0{,}555\times0{,}98=108{,}8\Rightarrow\rho=0{,}185$; thứ Sáu ngày cao điểm $a=2{,}4$ nắng $\omega_{ord}=1$: $108{,}8\times1{,}22/0{,}98+480=615\Rightarrow\rho=1{,}05$; thứ Hai đông vừa $a=1{,}1$: $(200\times0{,}555\times0{,}92)+220=322\Rightarrow\rho=0{,}55$ (kiểm máy tính). Nhớ: dung sai engine **có điều kiện**, bộ sinh **không điều kiện**. |
| **Designer** | Ngày cao điểm cần dấu hiệu thị giác (biển/đám đông sự kiện) vì $\rho$ có thể tới 1,0–1,3: hàng ≥6–9 người xuất hiện tự nhiên ở H; không cần fixture ép. |

#### 18.11.9. Câu hỏi mở và rủi ro (cho chủ dự án/BA/Giảng viên)

- **O-ECO-4 (cần chủ dự án quyết):** "±30% của $\varphi$" áp lên **kỳ vọng $\mathbb E[\varphi]$** (đề xuất: +4,6%) hay **từng lần rút**? Cắt cứng từng lần rút ⇒ chỉ 13,9% người chơi gặp tình huống "nên thuê" trong 30 ngày (18.11.4 ABL2) — **không dạy được LO-85**; chỉ giữ cắt cứng nếu chấp nhận bài học đó phụ thuộc hoàn toàn vào ngày cao điểm.
- **O-ECO-5:** ngày thường chỉ còn ≈ 54% nhu cầu oracle ($\nu=0{,}555$); tuần đầu của người chơi mới có thể quá vắng ⇒ rủi ro giữ chân/dòng tiền. Giảm nhẹ (đều **chưa mô phỏng/playtest**): ngày 0–2 của công ty dùng $\omega_{ord}=1$, $\nu=0{,}85$, không cao điểm; hoặc nới cầu trung bình S $M_0$ lên 1,10 (đo ở $B=14$: $\nu$ 0,582→0,685, +18% cho ngày thường; phủ A@30 99,4% so với 98,7%, B@30 87,0% so với 85,3% — đổi ≤2 điểm) với cái giá cầu trung bình S ≈ +16% so với oracle D.
- **O-ECO-6:** tần suất sự kiện lớn 1/12 ngày với đám đông 2–3,2× phố là **thiết kế sư phạm**, cao hơn đời thực; tăng $B$ lên 14 ⇒ phủ A@21 ngày giảm xuống 94,3% (vẫn >94%), tăng $\nu$ lên 0,58.
- **O-ECO-7:** `WeatherScope=Region` (mặc định) vs `Company`.
- **O-ECO-8:** $\rho/c$ cho $c\ge2$ nhân sự và đòn bẩy `ADD_STAFF` khi đã có 2+ người — chưa mô phỏng.
- **O-ECO-9:** tùy chọn `NewCompanyAnchor`: ngày cao điểm **đầu tiên** của công ty mới rơi ở ngày 4–10 (thay vì pha ngẫu nhiên đều) để phủ A trong 14 ngày (ước ≈ 90%, **chưa mô phỏng**); không đổi biên ổn định sau ngày 10. Mặc định TẮT.
- **Rủi ro mô hình:** kiên nhẫn $m=1$ cho mọi nguyên mẫu; i.i.d. theo ngày của thời tiết/độ nhộn nhịp (thực tế có tự tương quan); CM/lượt bỏ 34.500 đ; mọi ngưỡng $\rho$ 0,7/0,8 cần **playtest** và dữ liệu POS thật.

---

### 18.12. Giá đổi khi khách đã xếp hàng — luật PRC-1, quota chế độ S, bảng chi phí Beverage, ranh LoadBand (v0.10.7 — BUG-025 và INFO của `src/TEST_REPORT_VS1_6.md`)

**Bối cảnh (đo thật, Tester VS1.6):** ngân sách $B_i$ chỉ được so với giá **lúc sinh/tìm lại** (`StreetEngine` lọc `ListedPrice > Budget`), còn `PlaceOrder` khóa giá hiện hành **không kiểm lại**. F2 hạt 130, công ty 960941: đặt giá 10.000.000 ở tick 947, giữ 20 tick ⇒ 3 đơn 10 triệu, doanh thu ngày 31.350.000 thay vì 1.750.000. Đây là **tiền thuê từ hàng đợi bị giam** (captive-queue rent): khách đã chọn quán ở giá $p$ bị bắt trả $p'\gg B_i$. Lỗ hổng mức Critical khi mở đòn bẩy giá (VS1.7).

#### 18.12.1. Luật chốt PRC-1 ("kiểm giá tại quầy")

Tại sự kiện `OrderPlaced` của khách $i$ ở quán $s$ (hết $t_{ord}$), **đọc một lần** $p_{now}=$ `ListedPriceMinor[s]` (giá hiệu lực từ đầu tick, BR-055) và:

$$\text{chấp nhận}\iff p_{now}\le B_i\qquad\Rightarrow\qquad \text{PriceMinor}_i:=p_{now}\ (\text{khóa, như VS1.6})$$
$$p_{now}>B_i\ \Rightarrow\ \text{khách rời quầy: } \texttt{BalkedInQueue}\{\text{reason}=\texttt{PriceTooHigh},\ waitedSec\},\ \text{không vé, không } \texttt{PostFnbSale}$$

- $B_i$ = **đúng** biến `BudgetMinor` đã dùng ở bộ lọc lúc sinh (18.1.4/`StreetEngine` spawn) và lúc tìm lại (`TryReSearch`), cùng phép so `>` ⇒ ngang giá thì chấp nhận. **Một biến, một phép so, ba chỗ** (sinh, tìm lại, quầy) — không thêm tham số mới.
- Giá **giảm** sau khi khách xếp hàng ⇒ luôn chấp nhận, khóa giá thấp hơn (khách hưởng). Giá tăng nhưng $\le B_i$ ⇒ trả giá mới.
- Kiểm **chỉ ở `OrderPlaced`**: mọi con đường dẫn tới đơn (vào thẳng, chờ ghế, đổi sang mang đi, tìm lại) đều đi qua đó, nên một điểm kiểm là đủ và bất biến $\text{PriceMinor}_i\le B_i$ đúng cho **mọi** đơn. Không kiểm thêm ở cửa (giữ một luật).
- $t_{ord}$ của khách đã tiêu (đứng hỏi giá ở quầy rồi bỏ đi) **không hoàn**: đó là chi phí thật của việc đổi giá giữa giờ đông (quầy mất thời gian, khách sau chờ lâu hơn). Bố cục Combined: nhả quầy + ghế đã giữ như nhánh `BalkedInQueue` ở trạng thái `Ordering` hiện có; Split: nhả quầy. Hẹn giờ kiên nhẫn còn treo bị bỏ qua bằng kiểm trạng thái (như các lượt rời khác).
- Kế toán: thuộc "bỏ trước `PrepStarted`" (18.3.2 mục 4, 18.3.7 dòng 1) ⇒ **không bút toán**, chỉ KPI `LostSale` lý do Giá với giá trị cơ hội $=CM_{ch}$ kỳ vọng (Beverage: 32.602,5 đ tại quán / 30.602,5 đ mang đi, 18.12.7). Lợi nhuận kế toán và dòng tiền đều không đổi; lợi nhuận **kinh tế** giảm đúng bằng CM cơ hội — người chơi thấy qua doanh thu thấp hơn và khách quay đi ở quầy.

**Vì sao không "khóa giá lúc vào hàng":** (1) Ngoài đời (quán nước/cà phê gọi–trả tại quầy ở VN) khách đọc bảng giá và trả **giá tại quầy**; không có cam kết giá trước khi gọi món. (2) Khóa lúc vào hàng làm hàng đợi **miễn nhiễm** với giá: người chơi tăng giá giữa giờ cao điểm không thấy hậu quả nào với người đang đứng — mất tín hiệu co giãn, mất bài học "đổi giá giữa giờ đông làm mất khách đang chờ". (3) Phải dời điểm khóa BR-055 (thêm trường trạng thái ⇒ đổi `stateHash`) trong khi PRC-1 giữ nguyên điểm khóa và không thêm trường. Cả hai phương án đều đóng BUG-025; PRC-1 đúng kinh tế hơn và ít đổi hơn.

#### 18.12.2. Tham số (không số mới)

| Tham số | Ký hiệu / code | Giá trị | Nguồn |
| :--- | :--- | :--- | :--- |
| Ngân sách (giá chấp nhận tối đa) của khách | $B_i$ / `BudgetMinor` | $B_i=\text{round}(p_{ref}\cdot f_i/10.000)$, $f_i\sim U\{10.000..20.000\}$ bps (`CounterRng` kind Persona) ⇒ $B_i\in[50.000;100.000]$ với $p_{ref}=50.000$ | `StreetParams.BudgetFactorMin/MaxBps` — `[GIA DINH: Tech Lead]`, Economist **giữ** cho VS1.6–VS1.7 (xem lưu ý dưới) |
| Giá tham chiếu | $p_{ref}$ / `ReferencePriceMinor` | 50.000 | DEC-089, 18.8.7 |
| Giá hiện hành | $p_{now}$ / `ListedPriceMinor[s]` | đổi qua `EnqueuePriceChange`, hiệu lực đầu tick kế tiếp; miền V-01 $[1.000;10.000.000]$, bội 500 | BR-055, `04` STS5 |

**Lưu ý cho VS1.7 (không chặn PRC-1):** với $f_i$ đều, $\Pr(B\ge p)=2-p/p_{ref}$ trên $[p_{ref};2p_{ref}]$ ⇒ co giãn ngay trên $p_{ref}$ là $\epsilon=-\frac{p/p_{ref}}{2-p/p_{ref}}=-1$, **kém co giãn hơn** dải 2.10 ($[-2{,}8;-1{,}8]$ khu ĐH). Khi MNL có số hạng giá (β_P, 18.2a) được bật ở VS1.7, $B_i$ phải được định nghĩa lại là **giá đặt trước cá nhân (reservation price) nhất quán với mô hình chọn** — điều kiện bắt buộc: "vào quán ở giá $p$" ⇒ "mua ở giá $p$", và "không vào ở $p'$" ⇒ "không mua ở $p'$". Nếu vi phạm (MNL hút khách bằng giá thấp nhưng $B_i$ độc lập), người chơi có thể **câu khách rồi đổi giá** (giá thấp lúc khách chọn, giá cao lúc khách tới quầy) — kiểm bằng T-P6. PRC-1 giữ nguyên, chỉ nghĩa của $B_i$ được tinh chỉnh.

#### 18.12.3. Ví dụ tính tay (Beverage, $p_{ref}=50.000$; $B_i=5f_i$ chính xác vì $50.000/10.000=5$)

1. **BUG-025:** $p_{now}=10.000.000$; $\max B_i=5\times20.000=100.000<p_{now}$ ⇒ **mọi** khách tới quầy trong 20 tick hiệu lực đều rời `PriceTooHigh`; 3 đơn 10 triệu của báo cáo **không còn**; doanh thu từ họ $=0$ (thay vì 30.000.000). Doanh thu ngày $=50.000\times N_{paid}$ (mọi đơn khóa ở 50.000). Ước: $31.350.000-3\times10.000.000=1.350.000$ ⇒ $N_{paid}\approx27$ (thiếu 3 khách ở quầy + 5 khách bị lọc lúc sinh so với 35 của ngày không đổi giá); số thật có thể lệch vài đơn do hiệu ứng dây chuyền hàng đợi (3 người rời sớm ⇒ người sau chờ ngắn hơn, ít bỏ vì chờ hơn).
2. **Tăng 10% giữa hàng:** $p_{now}=55.000$. Khách $f_i=10.500$ ⇒ $B_i=52.500<55.000$ ⇒ rời. Khách $f_i=12.000$ ⇒ $B_i=60.000$ ⇒ trả 55.000. Tỷ lệ rời $=\#\{f\le10.999\}/10.001=1.000/10.001=\mathbf{9{,}999\%}$.
3. **Giảm giá:** $p_{now}=45.000\le B_i$ với mọi $i$ ⇒ không ai rời, khóa 45.000.
4. **Không còn tiền thuê hàng đợi:** doanh thu kỳ vọng mỗi khách ở quầy $R(p)=p\cdot\Pr(B\ge p)=p\cdot\frac{20.000-\lceil p/5\rceil+1}{10.001}$: $R(50.000)=50.000$; $R(55.000)=55.000\times0{,}90001=49.500{,}5$; $R(75.000)=75.000\times0{,}50005=37.503{,}7$; $R(10.000.000)=0$ ⇒ tăng giá với người **đang** đứng hàng không bao giờ cho doanh thu cao hơn khách mới ở cùng giá (cùng đường chấp nhận). Theo CM (dine-in, $VC=17.040+0{,}715\%p$): $\pi(p)=(0{,}99285p-17.040)\frac{100.000-p}{50.000}$, cực đại $p^*=\frac{99.285+17.040}{2\times0{,}99285}=58.581$ ($\pi=34.065$ so với 32.602,5 ở 50.000) — đây là **đòn bẩy giá hợp lệ** áp như nhau cho khách mới và khách đang chờ, không phải lỗ hổng (và là hệ quả của $B_i$ đều `[GIA DINH]`, sẽ đổi ở VS1.7 theo lưu ý 18.12.2).

#### 18.12.4. Tương tác với INC-01: lượt rời vì giá **không** vào $W_{10}$

Tập lượt bỏ đếm cho $W_{10}$ (cờ ≥3, C3 ≥6, kết thúc =0; DEC-179) **sửa** thành: `BalkedInQueue{WaitedTooLong}`, `BalkedInQueue{NoSeat}`, `AbandonedWaiting`, và `BalkedAtDoor{QueueTooLong}` khi `Inc01CountDoorBalks`. **Không đếm:** `PriceTooHigh`, và mọi lý do mới (vd. `OutOfStock`) cho tới khi Economist bổ sung.

- **Lý do kinh tế–sư phạm:** INC-01 đo *thiếu công suất* (chờ quá kiên nhẫn). Lượt rời vì giá là phản ứng *cầu theo giá* — nguyên nhân khác, đòn bẩy khác (giá, không phải `ADD_STAFF`). Đếm chung sẽ chẩn đoán sai. *Ví dụ:* 16:00, hàng 3 người, $t_{ord}=0{,}275$ phút ≈ 16,5 s/người; người chơi đặt 10.000.000 ⇒ 3 người lần lượt rời trong ≈ 50 s ⇒ nếu đếm, $W_{10}=3$ ⇒ bật thẻ "Hàng dài & khách bỏ về" và gợi ý thuê người — **sai**: thuê người không cứu được khách nào.
- **Không thành lỗ hổng "dùng giá dập sự cố":** tăng giá để đuổi hàng làm $W_{10}$ về 0 sớm hơn, nhưng (i) kết thúc vẫn cần $\tau\ge\tau_{min}=t_{start}+30$ (18.10.3), (ii) `resolution=Player` chỉ do phản hồi hợp lệ trong cửa sổ (`ADD_STAFF`/`DO_NOTHING`), đổi giá không phải phản hồi ⇒ không giả được telemetry `LessonCoverage`; (iii) chi phí: 30 tick ở F1 thứ Tư đỉnh ($\lambda=0{,}24$/phút) mất $\approx7{,}2$ khách × 32.002,5 đ $\approx230$ nghìn đ $>$ 180 nghìn đ thuê người (18.10.4) — bị **chi phối** bởi `ADD_STAFF`; INC-01 không có hệ quả tiền (BR-049) nên không có gì để "lời".

#### 18.12.5. RNG và tính tất định

- PRC-1 là **phép so số nguyên** trên trạng thái đã có ($B_i$ rút lúc sinh, $p_{now}$ trong `StreetState` STS5): **không rút RNG**, không thêm `StreetRngKind`, không tiêu quota (`Channel` đã tiêu ở cửa — như mọi lượt rời khác; `Payment` không tiêu vì không thanh toán). Không phụ thuộc observer/adapter.
- Giống hệt ở chế độ D và S. Lượt rời làm dịch chuỗi quota `Payment` của các khách **sau** so với lần chạy không đổi giá — tất định, giống mọi lượt rời hiện có.
- **Golden:** golden không có lệnh đổi giá và $p_{now}=50.000=\min B_i$ ⇒ PRC-1 luôn chấp nhận ⇒ `EventLogHash` và `end.stateHash` **không đổi**; tăng `rulesetVersion` hay không là quy ước của Tech Lead (nghĩa luật đổi, hành vi golden không đổi).

#### 18.12.6. Chế độ S: **giữ `QuotaAllocator`** (không đổi sang `CounterRng`) — trả lời INFO

Đề xuất mặc định: **giữ nguyên** quota ở chế độ S cho persona, kênh, phương thức thanh toán, phía sinh, tìm lại/chọn lại. Lý do:
1. **Không có đòn bẩy theo từng khách** phụ thuộc kênh/phương thức trong VS1–VS1.7 ⇒ tính dự đoán được của quota không khai thác được.
2. **Biến thiên của các tỷ trọng này không mang bài học:** phương thức thanh toán đổi phí trung bình rất ít (18.3.4: SD 0,018% CM tháng); quota làm tỷ trọng ngày bám sát kỳ vọng ⇒ đối chiếu DEC-105 chặt hơn, không cần nới dung sai.
3. Tính "khác nhau theo người chơi/thời điểm" (DEC-164) do sinh Poisson, vector kịch bản (18.11), lựa chọn Bernoulli, thời gian phục vụ, kiên nhẫn đảm nhiệm — quota không làm mất nó (pha quota phụ thuộc chuỗi khách của từng công ty).
4. Không đổi golden `vs1.6-s`.

**Điều kiện phải đổi sang `CounterRng` (kèm `rulesetVersion` mới):** khi có đòn bẩy hay giá **theo kênh/phương thức** (phụ phí thẻ, giá mang đi riêng, khuyến mãi QR) hoặc khi người chơi nhìn thấy chuỗi phương thức từng khách — khi đó quota cho phép đoán khách kế tiếp. **Dung sai T3 khi đo tại `OrderPlaced`:** chấp nhận lệch số đơn mỗi hạng mục so với kỳ vọng **≤ 2 đơn/ngày** `[GIA DINH: Economist]` (đo được 1,1–1,22 với 6 hạng mục; `QuotaAllocator` chỉ bảo đảm < 1 với 2 hạng mục). Tác động tiền tối đa: 2 đơn × chênh phí thẻ–tiền mặt $2{,}1\%\times50.000=1.050$ đ = 2.100 đ/ngày — không đáng kể.

#### 18.12.7. Bảng chi phí `Beverage` (fixture phố VS1) — chốt

| Khoản | Code VS1.6 | Chốt v0.10.7 | Nguồn / lý do |
| :--- | :-: | :-: | :--- |
| $c_{ing}$ | 16.000 | **16.000 ✓** | Ví dụ 1 ly 4.2 ($p=50.000$) |
| $\psi$ (hao hụt) | 650 bp | **650 bp ✓** | 1.5 `[TK]`, 4.2 |
| $c_{pack,dinein}$ | 0 | **0 ✓** | 17.2 (ly/cốc dùng lại) |
| $c_{pack,takeaway}$ | 4.000 | **2.000 (sửa)** | 4.2: bao bì 1 ly gốc (KB1: nguyên liệu + bao bì = 18.000) là số **riêng của ly nước**; 4.000 của 17.2 là mặc định chung cho hộp/túi đồ ăn. Số riêng theo định dạng thắng mặc định chung; 2.000 nằm trong miền 17.2 $[2.000;8.000]$. `[GIA DINH]` khoảng tin cậy $[1.500;3.000]$ (ly nhựa + nắp + ống hút + túi) |
| $\mu_{QR}/\mu_{thẻ}$ | 110/210 bp | **110/210 ✓** | 18.3.4 (ràng buộc 130 bp) |

**Kiểm chéo (tính tay, DEC-090 làm tròn từng số hạng):** tại quán, tiền mặt: $50.000-16.000-0-0-1.040=\mathbf{32.960}$; QR: $-550\Rightarrow32.410$; thẻ: $-1.050\Rightarrow31.910$; kỳ vọng $32.960-357{,}5=\mathbf{32.602{,}5}$. Mang đi (2.000): kỳ vọng $\mathbf{30.602{,}5}$ = **đúng** $CM$ của ví dụ 4.2 (bằng chứng 4.2 là số mang đi). Trộn $\tau_f=0{,}30$: $0{,}7\times32.602{,}5+0{,}3\times30.602{,}5=\mathbf{32.002{,}5}$ đ/khách (nếu giữ 4.000: 31.402,5). Ảnh hưởng: chỉ số tiền Ledger/T3/T4 mang đi (+2.000 đ/đơn); **không** đổi hash golden (adapter ngoài hash). Tech Lead đổi `StorefrontCostSheet.BeverageFixture` ở VS1.7 cùng `rulesetVersion` mới và bỏ nhãn `[GIA DINH: Economist xác nhận]`.

#### 18.12.8. Ranh `LoadBand`: **xác nhận** Low $<70\%$, Mid $[70\%;80\%)$, High $\ge80\%$

Đúng lớp L/M/H của 18.11.3 (L: lãi ròng `ADD_STAFF` ≈ −28 nghìn ở 0,60, ≈ 0 quanh 0,73; M: +6…+7 nghìn ở 0,75; H: ≈ +60 nghìn ở 0,80). Ranh 70% bỏ nhãn `[GIA DINH: Tech Lead]`, thay bằng tham chiếu 18.11.3. **Độ bền khi CM thật thấp hơn 34.500 đ:** CM fixture $=32.002{,}5$ ($-7{,}24\%$) làm phần "cứu được" $S$ giảm 7,24%. Ở $\rho=0{,}80$: lãi ròng $=S-C=+60$ nghìn; số lần thuê/ngày ≤ số sự cố/ngày $=1{,}68$ (18.11.3) ⇒ $C\le1{,}68\times180=302{,}4$ nghìn ⇒ $S\le362{,}4$ nghìn ⇒ $\Delta S\le26{,}2$ nghìn ⇒ lãi ròng $\ge+33{,}8$ nghìn $>0$ ⇒ H vẫn "nên thuê". Ở $\rho<0{,}70$ lãi ròng đã ≤ 0 và chỉ giảm thêm ⇒ L vẫn "không nên thuê". Điểm hòa vốn dịch lên trong vùng M (đo bằng T22), **không đổi ranh**.

#### 18.12.9. Oracle cho Tester

| # | Kiểm thử | Oracle | Dung sai |
| :--- | :--- | :--- | :--- |
| **T-P1** | Bất biến giá–ngân sách | Mọi `OrderPlaced` được chấp nhận và mọi `PendingFnbSale`: $\text{PriceMinor}\le B_i$ và $\text{PriceMinor}=$ `ListedPriceMinor` hiệu lực tại tick `OrderPlaced`. Mọi khách có $p_{now}>B_i$ tại `OrderPlaced`: đúng 1 `BalkedInQueue{PriceTooHigh}`, không `TicketId` mới, không `PrepStarted`, không bút toán | **0** vi phạm |
| **T-P2** | Tái hiện BUG-025 | F2 hạt 130, công ty 960941, `Inc01Scenario.DefaultParams`, 10.000.000 gửi tick 947 (hiệu lực 948), giữ 20 tick: **0** đơn có giá > 100.000; doanh thu ngày $=50.000\times N_{paid}$ chính xác; mọi khách tới quầy trong 20 tick hiệu lực rời `PriceTooHigh`. Ghi lại $N_{paid}$ (ước ≈ 27, thông tin) | 0 vi phạm; $N_{paid}$ không pass/fail |
| **T-P3** | Không vào $W_{10}$ | Dựng hàng ≥3 người, không lượt bỏ vì chờ trong 10 phút trước, đặt giá $>100.000$: $W_{10}$ không tăng, **không** `IncidentStarted`; đột biến "đếm `PriceTooHigh`" phải làm test đỏ | 0 |
| **T-P4** | Tăng 10% | Đặt 55.000 giữa giờ đông: từng khách rời ⇔ $f_i\le10.999$ (đọc $B_i$ từ trạng thái); tỷ lệ gộp ≈ 9,999% | từng khách: chính xác; gộp $\pm3\sqrt{p(1-p)/M}$ |
| **T-P5** | Golden không đổi | `slice*`, `inc01*`, `vs1.6-d/s`: `EventLogHash`, `end.stateHash` bằng VS1.6 | **0** |
| **T-P6** | (VS1.7, khi MNL có giá) Không câu khách–đổi giá | Bot đổi giá xen kẽ thấp/cao theo tick `OrderPlaced`: CM ngày ≤ CM ngày ở giá cố định tốt nhất | dung sai thống kê ($M\ge200$ ngày); vi phạm ⇒ định nghĩa $B_i$ sai (18.12.2) |

#### 18.12.10. Việc cho vai trò khác

| Vai trò | Việc |
| :--- | :--- |
| **Tech Lead** | Cài PRC-1 trong `PlaceOrder` (đọc `ListedPriceMinor` một lần, so với `BudgetMinor`, rời trước khi cấp `TicketId`), dùng lại sự kiện `BalkedInQueue` mã 6 với `ReasonCode.PriceTooHigh` (client không đổi); **không** gọi `NoteWalkout` cho lý do này; `BeverageFixture` $c_{pack,takeaway}$ 4.000 → 2.000 ở VS1.7; bỏ nhãn `[GIA DINH]` của ranh Low 70% (`LessonCoverage`). |
| **BA** | Cấp DEC cho C-85/C-86/C-88; BR-055 thêm câu "kiểm ngân sách tại `OrderPlaced`"; đưa T-P1..T-P6 vào `07`; sửa định nghĩa lượt bỏ INC-01 trong `03`/`06` (tập lý do liệt kê). |
| **Tester** | T-P1..T-P5 trước khi mở đòn bẩy giá (VS1.7); T-P6 khi MNL có số hạng giá. |
| **Giảng viên/Designer** | Khách rời quầy vì giá là phản hồi trực quan của co giãn giá (không popup); cần hoạt ảnh/biểu tượng khác "bỏ vì chờ" để người chơi không nhầm hai nguyên nhân. |
