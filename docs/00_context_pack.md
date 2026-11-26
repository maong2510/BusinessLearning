# Gói ngữ cảnh dự án CAPITAL PULSE 3D (Context Pack)

**Mục đích:** bất kỳ agent mới nào (hoặc phiên mới) đọc tệp này + tệp được chỉ định trong prompt là đủ để làm việc đúng, không cần ai viết lại toàn bộ bối cảnh. Chủ dự án chấp nhận tạo agent mới cho mỗi việc, miễn **ngữ cảnh và yêu cầu liền mạch** (quyết định 2026-11-25). Điều phối viên cập nhật tệp này mỗi khi trạng thái đổi.

> Cập nhật lần cuối: 2026-11-26 (VS1.6 xong — Tech Lead cập nhật mục 4).

## 1. Sản phẩm trong 5 dòng
Game mô phỏng khởi nghiệp F&B (giao diện tiếng Việt, hỗ trợ vi-VN/en-US), **chơi trên Web trước, mobile sau** (Brief #08). Nhiều người chơi, server-authoritative, đa tiền tệ, địa lý thật (VN + TQ). Mục tiêu giáo dục: người chơi tự rút ra tư duy tài chính qua hệ quả (không popup giảng giải). Tầm nhìn hiện tại (Brief #09): **"Phố sống động"** — nhìn khách đi lại, vào quán, gọi món, thanh toán, sự cố phát sinh, cả dãy phố; ngày–đêm 4 buổi; sau này avatar với góc nhìn POV/TPP. Nguồn tầm nhìn gốc (chỉ đọc): `kich_ban_game.md`.

## 2. Bản đồ tài liệu (đọc đúng tệp cần, không đọc hết)
| Cần biết | Tệp (phiên bản) | Chủ |
| :--- | :--- | :--- |
| Điều lệ, RACI, quy trình, bộ giả định | `docs/00_dieu_le_doi_ngu.md` | Điều phối |
| Các Scope Change Brief #01–#09 (mọi lần đổi hướng) | `docs/phase1/00a..00i_brief_*.md` | Điều phối |
| Công thức/tham số kinh tế | `docs/phase1/01_economic_model_spec.md` (v0.10.5; §17 F&B, §18 phố sống động, §18.10 luật INC-01 + công thức hàng đợi đúng, §18.11 phân phối kịch bản ngẫu nhiên) | Economist |
| Thiết kế giáo dục (LO/KN, sự cố) | `docs/phase1/02_learning_design_spec.md` (v0.8.2; §29–§30) | Giảng viên |
| Backlog, user story, BR, DEC, Decision Log | `docs/phase1/03_functional_spec_backlog.md` (v1.10.6; US-001..125, BR-001..066) | BA |
| Kiến trúc kỹ thuật, lộ trình VS | `docs/phase1/04_technical_architecture_spec.md` (v0.11.7; §19 kiến trúc, §20 phố sống động, §20.13 trạng thái VS) | Tech Lead |
| Quyết định đối chiếu cuối (mã DEC, sự cố INC-01..09, lát cắt VS, trần số khách, O-1..O-20) | `docs/phase1/06_doi_chieu_pho_song_dong.md` (v1.2; §1 bảng dải DEC: Economist 110–114/120–122 và 168–172, Giảng viên 123, Tech Lead 130–142/157–160, BA 143–150/161–167/173–177; số trống tiếp theo từ 178 cấp qua BA) | BA |
| Kế hoạch kiểm thử VS1 | `docs/phase1/07_test_plan_vs1.md` (v1.1; BA chưa thêm TC-123..125 và T-S1..T-S8) | BA/Tester |
| Thiết kế thị giác | `docs/phase2/01_art_bible_visual_spec.md`, `docs/phase2/02_pho_song_dong_visual_spec.md` (v1.0.2) | Designer |
| Bản tổng hợp cấp cao (cũ, v3.1) | `docs/phase1/00_ban_phac_thao_tong_hop.md` | Điều phối |
| Mã nguồn + cách chạy + rủi ro | `src/README.md` | Tech Lead |
| Bàn giao từng bước kỹ thuật | `src/HANDOFF_VS1_n.md`, `src/CHECKPOINT_VS1_n.md` | Tech Lead |
| Kết quả kiểm thử / nghiệm thu / playtest | `src/TEST_REPORT_*.md`, `src/UAT_*.md`, `src/PLAYTEST_*.md` | Tester/BA/Playtester |

**Ưu tiên khi tài liệu mâu thuẫn:** Brief mới hơn > `06_doi_chieu` > tài liệu vai trò. Số kinh tế chỉ lấy từ `01`; không tự bịa số (thiếu thì ghi `[GIA DINH: chủ]`).

## 3. Quyết định nền đã chốt (đừng hỏi lại)
- **Stack:** Simulation Core .NET 10 (class library thuần, tất định, không float/double/decimal); Clean Architecture 4 lớp + DDD (6 Bounded Context); PostgreSQL 16 + TimescaleDB là CSDL chính, Redis cho hiệu năng, Mongo không bắt buộc; client web Three.js qua CDN (không Unity). Skill bắt buộc khi code: `capital-pulse-architecture` (`.claude/skills/`).
- **Tiền:** `Money{long minorUnits, currency}`, làm tròn từng số hạng độc lập (DEC-090). **Ledger** bất biến (trigger chặn UPDATE/DELETE, DEC-094), idempotency do `ILedgerStore` chịu (DEC-095), sổ sách mỗi công ty độc lập (DEC-096).
- **Thời gian:** 1 tick = 1 phút game; shard online 1 giờ game = 6 phút thực. 4 buổi: Sáng 05:00–10:59, Trưa 11:00–13:59, Chiều 14:00–17:59, Tối 18:00–04:59. `GameClock` của Sim là nguồn giờ duy nhất.
- **Hình ảnh không là nguồn sự thật** (DEC-104); client chỉ dựng lại luồng sự kiện. Avatar/camera chỉ trình diễn (DEC-151).
- **Mã:** sự cố INC-01..09 (VS1 = INC-01 "Hàng dài & khách bỏ về"); lát cắt VS1..VS5; bước kỹ thuật VS1.1…; bậc giáo dục U0..U5; dải DEC theo `06` §1.
- **Kịch bản chơi ngẫu nhiên theo từng người chơi và từng thời điểm** (DEC-164..167, Phụ lục C Brief #09): chế độ S (ngẫu nhiên) là chơi thật, chế độ D (tất định) chỉ cho oracle/replay golden; hạt giống dẫn xuất từ (worldSeed, companyId, tick), tái lập được; F1/F2/F3 chỉ là điểm mẫu của phân phối, không phải kịch bản gán cho người chơi.
- **Chủ dự án đã chọn:** avatar + FPP/TPP làm **sau VS1.5** (VS2.2). Các điểm O-1..O-13 còn lại dùng mặc định BA (`06` §5) cho tới khi chủ dự án trả lời.

## 4. Tiến độ hiện tại
VS1.1 (nền tất định) đến VS1.5 (bếp thật + sự cố INC-01) **xong**, 549 test pass; Tester: VS1.4/VS1.5 PASS có điều kiện (`src/TEST_REPORT_VS1_4_VS1_5.md`). Economist đã sửa công thức hàng đợi (`01` v0.10.4 §18.10). **VS1.5B (vòng sửa) xong:** luật kết thúc INC-01 R12 + `StreetState` STS4, BUG-017..021, replay F2 (hạt 130, `vs1.5b-*`), `ScenarioSeed`/`LessonCoverage` (Phụ lục C, `04` §20.4B); **579 test** (Sim 475, Demo 11, Gateway 6, Infrastructure 87), biên bản `src/HANDOFF_VS1_5B.md`; chờ Tester kiểm lại. **Tester VS1.5B (2026-11-26): PASS có điều kiện** (`src/TEST_REPORT_VS1_5B.md`, 579 test; BUG-022 phải sửa trước VS1.7; BUG-023/024 test; INFO-1..7). BA đã chốt INFO-1..3 (DEC-178..180, `03` v1.10.7, `06` v1.3, `07` v1.2; DEC trống tiếp theo: 181; DEC-178/179 chờ Economist xác nhận). **VS1.6 xong (Tech Lead tự báo 2026-11-26, chờ Tester):** BUG-022 (`WindowClosed`/`IncidentEnded`, TC-INC-10), BUG-023, BUG-024 sửa + đột biến đỏ đúng; `LoadBand` High ≥ 80%; thanh toán → Ledger qua `StreetPosAdapter` (giá khóa lúc `OrderPlaced`, `StreetState` STS5, η/μ theo từng khách), T3/T4/A-1/A-2 đạt (cả Postgres thật qua `DailyChannelReportReader`), guard 2 nguồn cầu, flush theo company; golden chỉ đổi `rulesetVersion` (`vs1.6-d`/`vs1.6-s`) + `end.stateHash`; **595 test** (Sim 489, Demo 11, Gateway 6, Infrastructure 89), `04` v0.11.7, biên bản `src/HANDOFF_VS1_6.md`. Còn lại của hàng VS1.6: `DayReconciliationService` + cờ "Lệch đối chiếu" + sự kiện owner 101/111/140 (đề xuất gộp VS1.8). Economist xong (`01` v0.10.6): xác nhận DEC-178/179; **INFO-4 chốt theo công thức trong code** (§18.11.5, vector ghim T-S1; cấm gieo lại hạt giống khi tải lại/kết nối lại; Tech Lead làm `DeriveRegion` "REGN" + sửa comment `ForMoment` ở VS1.7/1.8). Việc BA gom lần sau: bỏ nhãn "chờ Economist", đóng E-19/E-20, ghi vector vào T-S1 (`07`), sửa tiêu chí grep `06` §1.5. Giảng viên/Designer chưa trả lời tên thẻ INC-01 (`06` §2.6). Kế tiếp: Tester kiểm VS1.6, rồi VS1.7 (cầu S thật + đòn bẩy + Ledger L1–L5), VS1.8 (chạy sống trên Gateway), rồi VS2 (avatar FPP/TPP).

**2026-11-26, Tester VS1.6: PASS có điều kiện** (595 test, `src/TEST_REPORT_VS1_6.md`). Bug mở BUG-025..030: 025 (khai thác giá, sửa trước khi mở đòn bẩy giá) và 027 (hạn phản hồi quá giờ đóng cửa) trước VS1.7; 026 (ghi sổ dở dang) trước VS1.8. Đang làm: Economist chốt luật giá (025), BA chốt 027/028 + dọn `07`/`06`; sau đó một Tech Lead sửa 025–030. Web.Host 5173 đã tắt theo ý chủ dự án.

**ĐIỂM DỪNG 2026-11-26 (chủ dự án sắp hết hạn mức, không agent nào đang chạy):**
- Economist xong: `01` v0.10.7 §18.12. Luật PRC-1 đóng BUG-025 (giá hiện hành > `BudgetMinor` tại `OrderPlaced` ⇒ `BalkedInQueue{PriceTooHigh}`, không tính vào W_10); giữ quota ở chế độ S; bao bì mang đi Beverage 4.000 → 2.000; LoadBand 70/80 xác nhận; oracle T-P1..T-P6; việc cho vai trò khác ở §18.12.10.
- BA bị dừng khi gần xong: `03` v1.10.8, `06` v1.4, `07` v1.3 (DEC-181..185/186: hạn phản hồi = min(start+30, đóng cửa); `LeverChanged`; gộp 101/111/140 + `DayReconciliationService` + T5 vào VS1.8). **Còn thiếu:** dòng ma trận truy vết US-103/US-107 và changelog; chưa cấp DEC cho C-85/86/88 và T-P1..T-P6 thì kiểm lại; xác nhận số DEC trống tiếp theo.
- **Việc kế tiếp:** một Tech Lead sửa BUG-025..030 theo `01` §18.12 + các DEC trên + `BeverageFixture` 2.000, rồi Tester, rồi VS1.7.

**2026-11-26, Tech Lead VS1.6B xong (tự báo, chờ Tester):** BUG-025 (PRC-1 trong `OrderDone`, T-P1..T-P5; T-P2 N_paid 27, doanh thu 1.350.000), BUG-026 (bút toán bán hàng nguyên tử `ILedgerStore.AppendBatchAsync`, Postgres thật công ty 960981+), BUG-027/028 (DEC-181/182: `ResponseDeadlineTick`, `CountdownTicks`; thẻ JS để VS1.8), `BeverageFixture` mang đi 2.000, `LessonCoverage` 70% đã chốt, BUG-029/030 (bộ quét + oracle kênh phụ Edge). Golden **không đổi** (giữ `vs1.6-d/-s`). **611 test** (Sim 501, Demo 11, Gateway 6, Infrastructure 93), `04` v0.11.8, biên bản `src/HANDOFF_VS1_6B.md`, mốc `src/CHECKPOINT_VS1_6B.md`. BA vẫn còn phần bỏ dở (ma trận US-103/107, DEC cho C-85/86/88, T-P1..T-P6 vào `07`). **Kế tiếp:** Tester kiểm VS1.6B, rồi VS1.7.

**2026-11-26, Tester VS1.6B: PASS có điều kiện** (611 test, `src/TEST_REPORT_VS1_6B.md`). BUG-025..028 đóng; mở BUG-031/032 (Minor, test; sửa cùng VS1.7). Không agent nào đang chạy. **Kế tiếp:** VS1.7 (kèm BUG-031/032, `LeverChanged`, `rulesetVersion` mới); trước đó/song song: BA hoàn tất truy vết US-103/107, DEC cho C-85/86/88, T-P1..T-P6 vào `07`; Economist trả lời lương thuê người ở t_close−1.

## 5. Ràng buộc môi trường và cạm bẫy đã gặp
- Windows, PowerShell + Git Bash. **Không có Python/Node**; có Edge (kiểm headless được), .NET SDK 11 + runtime 10.
- Postgres 18 local: bí mật ở `src/.env.local` (KHÔNG commit, KHÔNG in mật khẩu).
- **Chạy test từng project riêng, tuần tự**, không dùng `dotnet test CapitalPulse.slnx` (deadlock Postgres). Gateway.Tests chạy trên bản sao sạch trong scratchpad vì tiến trình `CapitalPulse.Gateway.exe` (PID 25116, cổng 5080) khóa DLL. **Không kill** các tiến trình đang phục vụ chủ dự án: Gateway 5080, static server 8000, Web.Host 5173 (`street.html`).
- Dữ liệu test dùng dải companyId riêng (demo 920001/920002; test từ 960000 trở lên); test không được đụng dữ liệu demo.
- **Không dùng `perl -i`/`sed -i` trên tệp lớn** (đã từng làm rỗng tệp); sửa bằng Edit. `docs/` và `src/` chưa có git (chưa commit) — không xóa tệp tùy tiện.
- Agent không có trình duyệt GUI: phải nói rõ phần chưa tự nhìn bằng mắt.

## 6. Quy trình liền mạch (nghĩa vụ của MỌI agent)
1. **Bắt đầu:** đọc tệp này + tệp prompt chỉ định; nếu là việc code đọc thêm `src/CHECKPOINT_*` / `HANDOFF_*` mới nhất.
2. **Trong lúc làm:** ghi tệp mốc (CHECKPOINT) sau mỗi bước nhỏ; giữ `src/` build được.
3. **Kết thúc:** (a) cập nhật tài liệu của vai trò mình + changelog + phiên bản; (b) ghi HANDOFF/biên bản (làm gì, số liệu thật, rủi ro, spec thiếu); (c) nêu rõ trong báo cáo "điều chủ dự án/vai trò khác cần quyết".
4. **Điều phối viên** cập nhật mục 3–4 của tệp này khi có quyết định hoặc bước mới, và đưa vào prompt đúng 3 thứ: mục tiêu việc này, tệp phải đọc, tiêu chí hoàn thành.
5. Mỗi vai trò chỉ sửa tài liệu của mình; việc liên vai trò đi qua điều phối viên hoặc `06_doi_chieu_*`.
