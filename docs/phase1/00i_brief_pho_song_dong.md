# Scope Change Brief #09 — "Phố sống động": nhìn thấy khách, đơn hàng, thanh toán, sự cố và cả dãy phố

**Ngày:** 2026-11-20
**Trạng thái:** Đã chốt hướng — phát cho Economist, BA, Giảng viên, Tech Lead, Designer 3D làm tài liệu trước, code sau.

## 1. Phát biểu yêu cầu gốc (nguyên văn chủ dự án)

> "game phải được thiết kế theo kiểu người dùng nhìn được người đi lại trong khung hình vào quán order rồi thanh toán tiền lúc rồi các sự việc phát sinh ở đó. rồi có thể nhìn cả dãy phố"

## 2. Diễn giải

Trải nghiệm cốt lõi là **quan sát một nền kinh tế đang sống**, không phải nhập số rồi xem bảng:
- Thấy **từng khách** (NPC) xuất hiện trên phố, đi bộ/đi xe, quyết định có vào quán hay không, vào quán, xếp hàng, gọi món, chờ, nhận đồ, **thanh toán**, rồi rời đi.
- Thấy **sự việc phát sinh** tại quán (khách phàn nàn, chờ lâu bỏ về, hết nguyên liệu, shipper đến nhận đơn, đông đột xuất, thanh toán lỗi, nhân viên nghỉ đột xuất...).
- Thấy **cả dãy phố**: quán của mình cạnh các quán khác (đối thủ/NPC/người chơi khác), lưu lượng người đi đường, và zoom từ toàn phố vào bên trong quán.

Hệ quả thiết kế: bản demo hiện tại (người dùng GÕ số đơn/ngày) chỉ là bản thay thế tạm. Trong game thật, **nhu cầu sinh ra từ mô phỏng khách** (DemandSystem), người chơi điều khiển các đòn bẩy (giá, thực đơn, nhân sự, kênh bán, mặt bằng, marketing) và quan sát hệ quả.

## 3. Quyết định đã chốt (DEC-xxx, Tech Lead/BA điều chỉnh số mã nếu trùng)

| # | Quyết định |
| :-- | :--- |
| DEC-103 | Hành trình khách (Customer Journey) là thực thể mô phỏng hạng nhất: Xuất hiện → Đi trên phố → Quyết định vào quán (hay đi qua) → Xếp hàng → Gọi món → Chờ chế biến → Nhận món → Thanh toán → Rời đi (hoặc bỏ đi giữa chừng). Mỗi bước là **sự kiện có nhãn thời gian tick**, không phải con số tổng hợp. |
| DEC-104 | **Server-authoritative + client chỉ trình diễn**: mô phỏng chạy trong Sim Core; client nhận **luồng sự kiện** (event stream) và vẽ lại (nội suy chuyển động giữa các tick). Hình ảnh KHÔNG bao giờ là nguồn sự thật — mọi đồng tiền vẫn đi qua Ledger (DEC-095/096 không đổi). |
| DEC-105 | Tính nhất quán số liệu: kết quả **cấp ngày** (CM, Omega, CMLoss của `MarginBasedCalculator`/`KitchenCapacityCalculator`) phải **khớp với tổng các sự kiện cấp khách**. Agent-level queue chính là `KitchenQueue`/`PrepTicket` thật (§18.3 kiến trúc) thay cho tính tổng hợp theo ngày; công thức tổng hợp còn lại dùng làm oracle/kiểm chứng chéo. Economist + Tech Lead cùng chốt cách đối chiếu. |
| DEC-106 | **Sự cố phát sinh (Incident)** là hệ thống có danh mục, xác suất theo điều kiện (đông, thiếu người, bếp quá tải, hết hàng...), hệ quả kinh tế qua Ledger và **giá trị dạy học** rõ ràng (Giảng viên duyệt từng sự cố). Không có sự cố "chỉ để trang trí". |
| DEC-107 | **Dãy phố (Street)** là đơn vị cảnh: 1 đoạn phố thật theo Region đã chốt (Brief #05), nhiều lô mặt bằng, quán của người chơi + quán NPC/đối thủ, dòng người đi đường có mật độ lấy từ dữ liệu mật độ dân cư thật. Có ≥ 2 mức camera: toàn phố ↔ trong quán. |
| DEC-108 | Nhịp thời gian giữ nguyên DEC-056/057 (1 tick = 1 phút game; shard online 1 tick = 10 giây thực). Chuyển động nhìn thấy được **nội suy** trong khoảng tick; chế độ tập lái có thể tăng tốc. Tech Lead phải chứng minh khả thi về băng thông/CPU/GPU trên web (Three.js, instancing) trong ngân sách. |
| DEC-109 | Phạm vi MVP của tính năng: **1 phố × 1–3 quán F&B × vài chục khách đồng thời**, 1 nhóm sự cố nhỏ (5–8 loại). Mở rộng quy mô (nhiều phố, đám đông lớn) là mốc sau, ghi rõ lộ trình. |

## 4. Nhiệm vụ Vòng 1I cho từng vai trò

- **Chuyên gia Kinh tế** (`01_economic_model_spec.md` → bump): mô hình **sinh khách** (tốc độ đến theo giờ `h(hour)` §2.3 × mật độ phố × sức hút quán), **quyết định vào quán** (giá, thời gian chờ, độ đông, thương hiệu), **hành vi trong quán** (kiên nhẫn/bỏ về theo `θ_balk`, `L_tol` §3.4), **kênh thanh toán** (tiền mặt/QR/thẻ → `μ_pay`, `η_cashless`), và **tham số + tác động kinh tế của danh mục sự cố**. Chốt cách **đối chiếu** tổng-hợp-ngày vs tổng-sự-kiện-khách (DEC-105).
- **Senior BA** (`03_functional_spec_backlog.md` → bump): Epic mới "Phố sống động" — user story + AC cho: xem khách đi lại, theo dõi 1 khách cụ thể, xem sự cố và phản ứng, zoom phố↔quán, điều khiển đòn bẩy và thấy hệ quả; danh mục sự cố khung (phối hợp Giảng viên/Economist); Data Dictionary (CustomerAgent, CustomerJourneyEvent, Incident, Street, Lot...). Ghi DEC-103..109.
- **Giảng viên** (`02_learning_design_spec.md` → bump): mỗi sự cố dạy điều gì (LO), cách người chơi **tự rút ra** bài học khi quan sát (không popup giảng giải), chống quá tải nhận thức khi màn hình đầy người, thứ tự mở khóa sự cố theo trình độ.
- **Tech Lead** (`04_technical_architecture_spec.md` → bump, §20 mới): kiến trúc **Customer Agent simulation** trong Sim Core (deterministic, D-06), **event stream** (schema sự kiện, WebSocket, snapshot + delta, replay), **ngân sách** (số agent, băng thông, tick 10s thật vs nội suy), cách **KitchenQueue thật** thay thế tính tổng hợp mà vẫn khớp oracle (DEC-105), vai trò Gateway (REST → thêm WebSocket), client Three.js (instancing, LOD, camera 2 mức) — và **tách lộ trình code theo lát cắt nhỏ chạy được** (vertical slice đầu tiên: 1 quán, ~10 khách, 1 sự cố).
- **Designer 3D** (`docs/phase2/` → file mới `02_pho_song_dong_visual_spec.md`): đặc tả cảnh phố + NPC cho **web 3D** (Three.js): bố cục dãy phố (TP.HCM/Hà Nội trước), thư viện nhân vật tối thiểu (low-poly, nhận diện hành vi qua màu/biểu tượng cảm xúc theo Art Bible đã có), nội thất quán trong khung nhìn, phản hồi trực quan cho sự cố, 2 mức camera, ngân sách polygon/draw-call cho trình duyệt (kể cả mobile browser sau này), danh sách asset tối thiểu cho vertical slice.

## 5. Không làm ở vòng này
- Chưa code. Vòng này chỉ làm tài liệu; sau khi 5 vai trò xong sẽ có vòng đối chiếu rồi mới giao Tech Lead code theo lát cắt.
- Chưa mở rộng nhiều phố/đám đông lớn/thế giới nhiều người chơi trong cảnh (DEC-109).

---

## 6. Phụ lục A (2026-11-20) — Thời gian trong game phải thể hiện đúng theo các buổi Sáng / Trưa / Chiều / Tối

**Yêu cầu gốc (chủ dự án):** "Thời gian trôi qua trong game phải đúng hiệu ứng theo các buổi sáng trưa chiều tối"

| # | Quyết định |
| :-- | :--- |
| DEC-115 | **Đồng hồ ngày–đêm là hệ thống hạng nhất, hiển thị được và có hệ quả mô phỏng**, không chỉ là đổi màu trời. Mỗi tick (1 phút game) có giờ trong ngày; bốn buổi chuẩn: **Sáng (≈ 05:00–10:59), Trưa (11:00–13:59), Chiều (14:00–17:59), Tối (18:00–04:59)**; ranh giới là tham số cấu hình, Economist chốt cuối. |
| DEC-116 | **Hệ quả mô phỏng theo buổi** (nguồn: `h(hour)` §2.3 + `peak concentration` theo FnbFormat §17.1): mật độ/loại khách đi phố, nhu cầu theo định dạng quán (ví dụ phở văn phòng đỉnh sáng/trưa, lẩu đỉnh tối, cà phê rải đều), giờ mở/đóng cửa quán, ca nhân viên, món bán theo buổi, hàng ngoài phố (quán vỉa hè chỉ buổi chiều–tối...). Cảnh KHÔNG được "đúng giờ" mà số liệu không đổi theo giờ, và ngược lại. |
| DEC-117 | **Hệ quả trình diễn theo buổi**: ánh sáng/màu trời/bóng đổ/đèn đường và biển hiệu bật–tắt, mật độ & trang phục khách, âm thanh nền, thời tiết (nếu có) — khớp bảng ánh sáng Time-of-Day đã có trong Art Bible §1 và phần mới của Designer. Chuyển buổi phải **mượt** (nội suy), không nhảy cục. |
| DEC-118 | Nhịp thời gian không đổi (DEC-056/057/108): shard online 1 giờ game = 6 phút thực nên 1 buổi chỉ kéo dài vài chục phút thực. Giao diện phải luôn cho biết **giờ game hiện tại + tên buổi + giờ mở cửa kế tiếp**; chế độ tập lái cho tạm dừng/tăng tốc mà hiệu ứng buổi vẫn đúng. |
| DEC-119 | Mọi hệ quả theo buổi dùng **giờ của Sim Core làm nguồn duy nhất** (deterministic, DEC-104): client nhận `GameClock{day, minuteOfDay, period}` trong snapshot/delta, KHÔNG tự suy ra bằng đồng hồ máy. |

**Nhiệm vụ bổ sung:** Economist (ranh giới buổi + bảng nhu cầu/loại khách/mở cửa theo buổi × FnbFormat; nhất quán h(hour) §18), BA (story + AC "nhìn thấy buổi trong ngày", edge case qua nửa đêm/đóng cửa), Giảng viên (bài học theo buổi: đỉnh giờ, công suất, nhân sự theo ca), Tech Lead (`GameClock` trong snapshot/delta, ca/lịch mở cửa, không phụ thuộc đồng hồ client), Designer (ánh sáng/màu trời/đèn/biển hiệu/khách theo 4 buổi, chuyển buổi mượt, ngân sách).

---

## 7. Phụ lục B (2026-11-23) — Hai góc nhìn: Góc nhìn thứ nhất (POV/FPP) và Góc nhìn thứ ba (TPP), chuyển đổi được

**Yêu cầu gốc (chủ dự án):** "Game sẽ switch được 2 góc nhìn là Góc nhìn thứ nhất POV và góc nhìn thứ 3 TTP" (TTP hiểu là TPP — Third-Person).

**Diễn giải (mặc định điều phối viên, chờ chủ dự án xác nhận ở O-12):** người chơi có một **nhân vật (avatar) chủ quán** đứng trong phố. Hai góc nhìn avatar — **POV/FPP** (mắt nhân vật, cao ~1,6 m) và **TPP** (camera sau/vai nhân vật) — chuyển đổi tức thì bằng một phím/nút. Camera **Tổng quan–Quản lý** hiện có (toàn phố ↔ trong quán, Designer §2) **vẫn giữ** như lớp chiến lược; hai góc nhìn mới là lớp "nhập vai". Tức là có 3 chế độ máy ảnh; người chơi luôn chuyển giữa chúng được.

| # | Quyết định |
| :-- | :--- |
| DEC-151 | **Avatar là phần trình diễn (client), không phải thực thể kinh tế** ở MVP: vị trí/hướng nhìn avatar KHÔNG ảnh hưởng mô phỏng, băm, Ledger hay công suất bếp (giữ DEC-104). "Người chơi làm nhân viên phục vụ/đứng quầy" (avatar có tác động kinh tế) là tính năng sau, cần Brief riêng. |
| DEC-152 | **Tương tác qua avatar chỉ là đường vào khác cho cùng các lệnh/đòn bẩy đã có** (xem khách, mở thẻ sự cố, đổi nhân sự/giá…): bấm/nhắm vào khách, quầy, POS, ray phiếu bếp → mở đúng thẻ thông tin "pull" (Giảng viên §30) và gửi cùng pipeline lệnh server-authoritative. Không có lệnh đặc biệt nào chỉ tồn tại ở FPP/TPP. |
| DEC-153 | **Cùng một cảnh, cùng một nguồn dữ liệu cho cả 3 chế độ máy ảnh:** chuyển góc nhìn không làm đổi dữ liệu/sự kiện/độ phân giải mô phỏng; không tải lại cảnh; chuyển mượt (≤ 0,5 s) và giữ nguyên lựa chọn đang chọn (khách đang theo dõi, sự cố đang mở). Đồng hồ ngày–đêm và 4 buổi (Phụ lục A) hoạt động như nhau ở cả 3 chế độ. |
| DEC-154 | **Chất lượng hình ảnh theo khoảng cách:** FPP/TPP nhìn gần nên NPC/nội thất cần chi tiết hơn camera tổng quan; chiến lược LOD theo khoảng cách tới camera (không theo "chế độ"), có ngân sách riêng cho từng chế độ (Designer chốt số). Hình khối nguyên thủy VS1 là đủ cho Overview; nhân vật gần camera có thể cần model riêng ở VS2+ (Designer + Tech Lead đánh giá). |
| DEC-155 | **Lộ trình:** VS1 (lần đầu nhìn thấy, VS1.4) giữ **1 camera Tổng quan** để không làm chậm kết quả nhìn thấy sớm. **Avatar + TPP + FPP + nút chuyển là VS2** (cùng 2 mức camera), thêm bước kỹ thuật **VS2.2**. Chủ dự án có thể kéo lên VS1 nếu muốn (O-12), đổi lại VS1.4 chậm hơn. |
| DEC-156 | **Điều khiển & khả dụng:** desktop (WASD + chuột, nhìn tự do, chuyển góc bằng phím), mobile browser (joystick ảo + vuốt nhìn, nút chuyển góc); va chạm với tường/nội thất xử lý ở client (không gửi server); chống say chuyển động ở FPP (không rung đầu mặc định, trượt FOV 60–100°, tùy chọn giảm chuyển động); avatar ẩn thân ở FPP (chỉ thấy tay/công cụ nếu cần). |

**Nhiệm vụ bổ sung:** Designer (camera FPP/TPP: tham số, FOV, chiều cao mắt, va chạm, ánh sáng gần, ngân sách theo chế độ, avatar), BA (story + AC chuyển góc nhìn/di chuyển/tương tác; MoSCoW; O-12), Giảng viên (học khi nhập vai: lớp thông tin, lợi/hại của FPP so với Tổng quan, tránh bỏ lỡ sự cố khi đang ở FPP), Tech Lead (kiến trúc client camera/avatar/input, tách khỏi Sim; bước VS2.2; không đổi Sim Core). Economist: không có việc (avatar không có hệ quả kinh tế, DEC-151).

---

## 8. Phụ lục C (2026-11-25) — Kịch bản ngẫu nhiên theo từng người chơi và từng thời điểm

**Yêu cầu gốc (chủ dự án, trả lời O-13 điểm 1):** "Kịch bản random cho từng người chơi và từng thời điểm có thể khác nhau"

| # | Quyết định |
| :-- | :--- |
| DEC-164 | **Tình huống chơi là ngẫu nhiên, không cố định một fixture.** Mức tải, thời điểm đỉnh, sự cố nào xảy ra và khi nào đều có thể khác nhau giữa các người chơi và giữa các thời điểm của cùng một người chơi. Các fixture F1/F2/F3 (Economist §18.10.4) chỉ còn là **điểm mẫu của phân phối** để nghiệm thu và để dựng bản phát lại minh họa, không phải kịch bản người chơi thật bị gán. |
| DEC-165 | **Hai chế độ sinh ngẫu nhiên giữ nguyên vai trò:** chế độ **S** (ngẫu nhiên, nhiều hạt giống) là chế độ chơi thật; chế độ **D** (tất định error-diffusion) chỉ dùng cho oracle test và replay golden. Hạt giống cho chế độ S được **dẫn xuất từ (worldSeed, companyId, tick)** nên mỗi công ty/người chơi có chuỗi riêng, nhưng **tái lập được** (cùng đầu vào → cùng kết quả; replay, hỗ trợ khách hàng, cân bằng và chống gian lận đều dựa vào điều này). Không dùng đồng hồ máy hay thứ tự kết nối làm nguồn ngẫu nhiên. |
| DEC-166 | **Tính công bằng và khả năng dạy:** ngẫu nhiên không được làm một người chơi không bao giờ gặp bài học cốt lõi. Phân phối tải/sự cố phải được thiết kế để, trong một khoảng chơi hợp lý, người chơi gặp cả tình huống "nên thêm người" lẫn "không nên thêm người" (ρ_đỉnh thấp và cao). Bộ điều phối giáo dục (Incident Teaching Director, Giảng viên §30) chỉ được đổi **thứ tự/thời điểm bật** sự cố, KHÔNG đổi hazard hay hạt giống (Economist E-12); tỷ lệ gặp bài học theo người chơi được đo bằng telemetry. |
| DEC-167 | **Không phá bất biến:** ngẫu nhiên không làm vỡ tính tất định theo hạt giống, các golden, hay bất biến sổ sách (BR-047/048/060). Đối chiếu DEC-105 ở chế độ S dùng dung sai thống kê (ε theo số hạt giống) như đã chốt (§18.8.4). |

**Nhiệm vụ bổ sung:** Economist (mô hình phân phối tình huống: hệ số mùa/ngày/sự kiện theo người chơi và thời điểm, phân phối ρ_đỉnh để cả F1-like lẫn F2-like xuất hiện tự nhiên; cách dẫn xuất hạt giống; kiểm chứng phủ bài học), Giảng viên (rubric và đo lường không dựa vào một kịch bản cố định; chiến lược phủ bài học), BA (DEC-164..167, story/AC "tình huống khác nhau giữa người chơi", O-13 điểm 1 đóng), Tech Lead (dẫn xuất hạt giống theo công ty, test tái lập, telemetry phủ bài học).
