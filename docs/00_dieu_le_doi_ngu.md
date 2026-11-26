# ĐIỀU LỆ ĐỘI NGŨ 7 AGENT — CAPITAL PULSE 3D

| | |
| :--- | :--- |
| **Tài liệu** | Điều lệ đội ngũ & Quy trình phối hợp (Team Charter) |
| **Phiên bản** | v1.0 |
| **Ngày** | 2026-11-18 |
| **Tài liệu nguồn** | `kich_ban_game.md` (Game Vision Document, do chủ dự án viết — chỉ đọc) |
| **Trạng thái** | Đang thực thi Phase 1 |

---

## 1. Sơ đồ đội ngũ

```mermaid
flowchart TB
    subgraph TUDUY["Tầng Tư duy & Nội dung"]
        ECON["Chuyên gia Kinh tế<br/>econ-expert<br/>Mô hình · Công thức · Cân bằng"]
        LECT["Giảng viên Kinh tế<br/>econ-lecturer<br/>Mục tiêu học tập · Giải phẫu"]
    end
    subgraph SP["Tầng Sản phẩm"]
        BA["Senior BA / PO<br/>game-ba<br/>Backlog · AC · Nghiệm thu"]
        DES["Art Director 3D<br/>designer-3d<br/>Art Bible · UX visual"]
    end
    subgraph KT["Tầng Thực thi"]
        TL["Tech Lead<br/>techlead<br/>Kiến trúc · Coding"]
        QA["QA Engineer<br/>tester<br/>Test ngay sau mỗi module"]
    end
    subgraph TN["Tầng Kiểm chứng trải nghiệm"]
        PT["Playtester<br/>playtester<br/>Phản hồi người chơi thật"]
    end

    ECON -->|công thức, tham số| BA
    LECT -->|mục tiêu học tập, microcopy| BA
    BA -->|user story + AC| TL
    BA -->|yêu cầu UX| DES
    DES -->|spec visual, asset| TL
    TL -->|bàn giao module + build| QA
    QA -->|Test Summary Report| BA
    BA -->|UAT Pass| PT
    PT -->|Playtest Feedback| BA
    PT -->|cảm nhận độ khó| ECON
    PT -->|điểm không hiểu| LECT
    QA -->|bug| TL
```

## 2. Bảng 7 vai trò

| # | Vai trò | Mã agent | Sản phẩm sở hữu (Artifact) | Quyền quyết định cuối |
| :-- | :--- | :--- | :--- | :--- |
| 1 | Chuyên gia Kinh tế | `econ-expert` | Economic Model Spec, bộ tham số cân bằng | Công thức, tham số, tính đúng đắn kinh tế |
| 2 | Giảng viên Kinh tế | `econ-lecturer` | Learning Design Spec, Post-Mortem framework, microcopy | Mục tiêu học tập, thứ tự khái niệm, tải nhận thức |
| 3 | Art Director / Designer 3D | `designer-3d` | Art Bible, Visual & UI Spec, Asset List | Ngôn ngữ thị giác, style, bố cục màn hình |
| 4 | Senior BA / Product Owner | `game-ba` | Functional Spec, Product Backlog, Traceability Matrix | Phạm vi (scope), ưu tiên, nghiệm thu UAT, trọng tài xung đột |
| 5 | Tech Lead | `techlead` | Technical Architecture Spec, mã nguồn | Lựa chọn công nghệ, kiến trúc, performance budget |
| 6 | QA Engineer | `tester` | Test Plan, Test Case, Bug Report, Test Summary | Chặn bàn giao khi còn bug Critical/Blocker |
| 7 | Playtester | `playtester` | Playtest Feedback Report | Tiếng nói người chơi: fun, dễ hiểu, công bằng |

## 3. Ma trận RACI theo hoạt động

> R = Thực hiện · A = Chịu trách nhiệm cuối · C = Được hỏi ý kiến · I = Được thông báo

| Hoạt động | Kinh tế | Giảng viên | Designer | BA | Tech Lead | QA | Playtester |
| :--- | :-: | :-: | :-: | :-: | :-: | :-: | :-: |
| Mô hình kinh tế & công thức | **A/R** | C | I | C | C | C | I |
| Mục tiêu học tập & giảng giải | C | **A/R** | C | C | I | I | C |
| Phạm vi MVP & ưu tiên | C | C | C | **A/R** | C | I | C |
| User story & Acceptance Criteria | C | C | C | **A/R** | C | C | I |
| Art Bible & UI visual | I | C | **A/R** | C | C | I | C |
| Kiến trúc & lựa chọn công nghệ | C | I | C | C | **A/R** | C | I |
| Coding module | I | I | I | I | **A/R** | I | I |
| Kiểm thử module | C | I | I | C | C | **A/R** | I |
| Nghiệm thu UAT | C | C | C | **A/R** | C | C | C |
| Playtest & phản hồi trải nghiệm | C | C | C | C | I | I | **A/R** |
| Cân bằng độ khó sau playtest | **A/R** | C | I | C | C | C | C |

## 4. Quy trình phối hợp theo Phase

| Phase | Thành viên tham gia | Mục tiêu | Đầu ra |
| :--- | :--- | :--- | :--- |
| **Phase 1 — Phác thảo chi tiết** | Kinh tế · Giảng viên · BA · Tech Lead | Chốt nghiệp vụ, mô hình kinh tế, tính giáo dục, trải nghiệm/UI-UX và kiến trúc kỹ thuật | 4 đặc tả chuyên môn + 1 bản phác thảo tổng hợp đã giải quyết xung đột |
| **Phase 2 — Thiết kế thị giác & UX chi tiết** | Designer 3D (chủ trì) + BA + Tech Lead | Art Bible, wireframe đầy đủ, asset list nằm trong performance budget | Visual Spec, asset pipeline |
| **Phase 3 — Xây dựng theo module** | Tech Lead → QA → BA | Coding từng module, test ngay, nghiệm thu từng phần | Build chạy được + Test Summary + Biên bản UAT |
| **Phase 4 — Playtest & hiệu chỉnh** | Playtester (chủ trì) + toàn đội | Kiểm chứng fun, độ dễ hiểu, độ khó; hiệu chỉnh tham số | Playtest Report + bản cân bằng mới |

### 4.1. Phase 1 — 3 vòng làm việc

1. **Vòng 1 — Đặc tả độc lập:** 4 agent viết song song trên cùng bộ giả định chung; mỗi agent nêu "yêu cầu gửi vai trò khác" và "xung đột cần phối hợp".
2. **Vòng 2 — Phản biện chéo:** mỗi agent đọc 3 tài liệu còn lại, viết Cross-Review: điểm xung đột, đánh giá khả thi, đề xuất giải pháp dung hòa.
3. **Vòng 3 — Hợp nhất:** Điều phối viên tổng hợp thành bản phác thảo thống nhất, kèm Decision Log và danh mục vấn đề còn mở.

### 4.2. Vòng lặp thực thi của Phase 3 (bắt buộc theo đúng thứ tự)

```mermaid
sequenceDiagram
    participant BA
    participant TL as Tech Lead
    participant QA as Tester
    participant PT as Playtester
    BA->>TL: User story + AC (đạt Definition of Ready)
    TL->>TL: Code module + unit test
    TL->>QA: Gói bàn giao (build, seed, dữ liệu mẫu, rủi ro đã biết)
    QA->>QA: Test ngay lập tức theo Test Plan
    QA-->>TL: Bug Critical/Blocker nên trả lại sửa
    QA->>BA: Test Summary Report (đạt exit criteria)
    BA->>BA: UAT đối chiếu AC rồi ra Pass / Conditional / Fail
    BA->>PT: Bản playable slice
    PT->>BA: Playtest Feedback Report
```

## 5. Nguyên tắc chung (Working Agreements)

1. **Tài liệu nguồn là bất khả xâm phạm:** `kich_ban_game.md` chỉ đọc. Mọi thay đổi tầm nhìn phải ghi vào Decision Log kèm lý do và được chủ dự án duyệt.
2. **Không ai tự nghiệm thu sản phẩm của chính mình:** Tech Lead không tự test, QA không tự nghiệm thu nghiệp vụ, BA không tự phán xét trải nghiệm thay người chơi.
3. **Mỗi tính năng phải trả lời được 2 câu hỏi:** nó dạy điều gì (Giảng viên xác nhận) và nó có vui không (Playtester xác nhận). Thiếu một trong hai thì bị cắt hoặc thiết kế lại.
4. **Số liệu thắng cảm tính:** mọi tranh luận về cân bằng phải giải quyết bằng công thức, dữ liệu playtest hoặc kết quả mô phỏng, không bằng ý kiến.
5. **Xung đột leo thang theo thứ tự:** vai trò chủ sở hữu → BA làm trọng tài → chủ dự án quyết định nếu ảnh hưởng tầm nhìn hoặc ngân sách.
6. **Mọi hạng mục đều có mã để truy vết:** LO-xx (mục tiêu học tập), EP/F-xx (epic/feature), US-xxx (story), BR-xxx (quy tắc nghiệp vụ), M-xx (module), TC-xxx (test case), BUG-xxx, DEC-xxx (quyết định).
7. **Ngôn ngữ tài liệu:** tiếng Việt, thuật ngữ chuyên môn kèm tiếng Anh trong ngoặc ở lần dùng đầu tiên.

## 6. Bộ giả định chung đã chốt cho Phase 1

> **Cập nhật 2026-11-18 — Scope Change Brief #01:** game là **online, nhiều người chơi trong một thế giới chia sẻ**; người chơi khác có thể là đối tác góp vốn, nhà cung cấp, chủ nhà, hoặc đối thủ cạnh tranh. Xem [`docs/phase1/00a_brief_the_gioi_online.md`](phase1/00a_brief_the_gioi_online.md). Các dòng bị gạch bỏ dưới đây đã bị thay thế.

| Hạng mục | Giá trị chốt |
| :--- | :--- |
| Phạm vi MVP | ~~Chơi đơn~~ → **Thế giới chia sẻ (shard) 1 quận, 24–60 người chơi đồng thời**; 1 cửa hàng/người chơi, 6 tháng game |
| Mô hình kinh doanh | ~~Chỉ F&B~~ → **5 mô hình đích: F&B (Must, M0-M6) + Retail/Tiện lợi (M7) + Dịch vụ cá nhân (M8) + E-commerce (M9) + Tech/SaaS (M10)**. Lõi dữ liệu tổng quát hóa từ M0 (`BusinessModel`/`Offering`/`CostComponent`/`CapacityUnit`). Xem [Scope Change #06](phase1/00f_brief_da_mo_hinh_kinh_doanh.md) |
| Quốc gia phát triển | ~~Việt Nam + Nhật Bản~~ → **Chỉ Việt Nam + Trung Quốc** ở giai đoạn hiện tại (Nhật/Hàn/Mỹ/EU tạm hoãn). Khu vực kinh doanh neo vào **17 địa phương thật** (11 VN + 6 TQ đã chốt), không dùng khu phố hư cấu. Xem [Scope Change #05](phase1/00e_brief_dia_ly_thuc.md) |
| Kiến trúc | **Server-authoritative, multiplayer-first ngay từ đầu** |
| Chế độ chơi đơn | Giữ lại dưới dạng "chế độ tập lái" — cùng Simulation Core, các vị thế khác do NPC đảm nhiệm |
| Hoãn sang Phase sau | MMO toàn thành phố nhiều quận, ~~B2B/Central Kitchen, M&A, thị trường bất động sản giữa người chơi~~ (đã đưa vào phạm vi, theo mốc M3–M6) |
| Đơn vị tiền | ~~VNĐ, số nguyên (long)~~ → **Đa tiền tệ: VND, USD, CNY, JPY, KRW, EUR.** Tiền tệ trình bày chuẩn = USD; tiền tệ chức năng theo quốc gia kinh doanh của từng công ty. Kiểu `Money{minorUnits, currency}`, không dùng float. Xem [Scope Change #02](phase1/00b_brief_da_tien_te.md) |
| Nhịp mô phỏng | 1 tick = 1 phút game; 1 ngày game = 1440 tick |
| Tốc độ World Clock (shard online) | ~~1 ngày game ≈ 12 phút thực~~ → **1 ngày thực = 6 ngày game ⇒ 1 ngày game = 4 giờ thực = 240 phút thực ⇒ 1 tick = 10 giây thực.** Chế độ tập lái (single-player) vẫn giữ tốc độ tùy chỉnh (Tạm dừng/1x/4x), không theo tỷ lệ này. Xem [Scope Change #04](phase1/00d_brief_von_va_thoi_gian.md) |
| Vốn khởi điểm | 1.000.000.000 VNĐ — **nay là TRẦN CỨNG**, không được vay thêm ở ngày 0. Chỉ Bootstrap hoặc Equity Crowdfunding khả dụng ban đầu; vay tín chấp/thế chấp mở khóa dần theo uy tín/tài sản (lộ trình G0→G1→G2) |
| Định dạng F&B | ~~1 công thức F&B chung~~ → **5 định dạng chọn lúc thành lập: Quán lẩu, Quán nước/Cà phê, Quán ăn vặt, Quán cơm, Phở văn phòng** (+ Khác/Tự do = baseline gốc không đổi), mỗi định dạng có yêu cầu mặt bằng/thời gian chiếm bàn/độ phù hợp giao hàng riêng. Xem [Scope Change #07](phase1/00g_brief_da_dang_fnb_va_giao_hang.md) |
| Kênh phục vụ | ~~Chỉ ăn tại chỗ~~ → **Dine-in / Takeaway / Giao hàng, tỷ lệ linh hoạt theo đơn, không khóa cứng.** Giao hàng cộng thêm phí nền tảng + bao bì + phí ship (cấu hình ai chịu), dùng chung hàng đợi bếp với dine-in. Xem [Scope Change #07](phase1/00g_brief_da_dang_fnb_va_giao_hang.md) |

## 7. Danh mục tài liệu của dự án

| File | Chủ sở hữu | Nội dung |
| :--- | :--- | :--- |
| `kich_ban_game.md` | Chủ dự án | Tầm nhìn gốc (chỉ đọc) |
| `docs/00_dieu_le_doi_ngu.md` | Điều phối viên | Tài liệu này |
| `docs/phase1/00a_brief_the_gioi_online.md` | Điều phối viên | Scope Change #01: thế giới online, 7 vị thế người chơi, 5 kênh tác động, Contract Engine, chống lạm dụng |
| `docs/phase1/00b_brief_da_tien_te.md` | Điều phối viên | Scope Change #02: đa tiền tệ (VND/USD/CNY/JPY/KRW/EUR), 3 lớp tiền tệ, kế toán FX, landed cost nhập khẩu, tham số theo quốc gia |
| `docs/phase1/00c_brief_ngon_ngu.md` | Điều phối viên | Scope Change #03: đa ngôn ngữ (vi-VN/en-US), chuyển đổi tức thì, tách bạch khỏi tiền tệ |
| `docs/phase1/00d_brief_von_va_thoi_gian.md` | Điều phối viên | Scope Change #04: trần vốn khởi điểm 1 tỷ VNĐ, không vay ngày 0, lộ trình tín dụng G0→G1→G2 (tín chấp/thế chấp), nhịp world clock 1 ngày thực = 6 ngày game |
| `docs/phase1/00e_brief_dia_ly_thuc.md` | Điều phối viên | Scope Change #05: neo khu vực kinh doanh vào địa danh THẬT (11 địa phương VN + 6 địa phương TQ), bỏ Nhật Bản khỏi lộ trình gần, mật độ/mức sống phải khớp số liệu ngoài đời thực |
| `docs/phase1/00f_brief_da_mo_hinh_kinh_doanh.md` | Điều phối viên | Scope Change #06: đa mô hình kinh doanh (F&B + Retail + Dịch vụ cá nhân + SaaS + E-commerce), tổng quát hóa lõi dữ liệu, 3 nhóm công thức kinh tế (Margin/Capacity/Burn-based), lộ trình M7-M10 |
| `docs/phase1/00g_brief_da_dang_fnb_va_giao_hang.md` | Điều phối viên | Scope Change #07: 5 định dạng F&B (lẩu/nước/ăn vặt/cơm/phở văn phòng), kênh phục vụ linh hoạt Dine-in/Takeaway/Delivery, chi phí nền tảng + bao bì + ship, hàng đợi bếp dùng chung |
| `docs/phase1/00h_brief_platform_web_first.md` | Điều phối viên | Scope Change #08: platform mục tiêu Web trước/Mobile sau, đánh giá lại D-01 (engine client), Gateway API + trang web 3D tối thiểu |
| `docs/phase1/00i_brief_pho_song_dong.md` | Điều phối viên | Scope Change #09: "Phố sống động" — khách đi lại/vào quán/gọi món/thanh toán, sự cố phát sinh, nhìn cả dãy phố; DEC-103..109 |
| `docs/00_context_pack.md` + `docs/00_agent_roster.md` | Điều phối viên | Gói ngữ cảnh để agent mới làm việc liền mạch; quy ước tạo/gọi lại agent |
| `docs/phase1/01_economic_model_spec.md` | Chuyên gia Kinh tế | Mô hình kinh tế, công thức, tham số |
| `docs/phase1/02_learning_design_spec.md` | Giảng viên | Thiết kế giáo dục |
| `docs/phase1/03_functional_spec_backlog.md` | Senior BA | Đặc tả nghiệp vụ, backlog, UX |
| `docs/phase1/04_technical_architecture_spec.md` | Tech Lead | Kiến trúc kỹ thuật |
| `docs/phase1/05_cross_review_*.md` | Từng vai trò | Phản biện chéo vòng 2 |
| `docs/phase1/00_ban_phac_thao_tong_hop.md` | Điều phối viên | **Bản phác thảo hợp nhất Phase 1 v3.1 (ĐÃ HOÀN THÀNH, cập nhật sau 7 brief + khởi động Phase 3)** — tầm nhìn, phạm vi MVP cuối, Decision Log, lộ trình M0-M10, việc cần chủ dự án quyết |
| `docs/phase2/01_art_bible_visual_spec.md` | Designer 3D | Art Bible & Visual Spec: định vị thị giác, 3 thành phố, 5 ngành, hệ thống phản hồi trực quan, NPC/camera, asset list theo LOD/ngân sách |
| `src/CapitalPulse.Sim/` + `src/README.md` | Tech Lead | Phase 3 — code thật M0 Simulation Core (.NET 10), PostgreSQL+TimescaleDB+Redis theo `04_technical_architecture_spec.md` v0.8 |
