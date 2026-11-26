# CAPITAL PULSE 3D — ART BIBLE & VISUAL SPEC

| | |
| :--- | :--- |
| **Tài liệu** | Art Bible & Visual Spec (Phase 2 — Thiết kế Thị giác) |
| **Phiên bản** | v1.0 |
| **Chủ sở hữu** | Designer 3D / Art Director |
| **Ngày** | 2026-11-19 |
| **Trạng thái** | Phase 2 — đang soạn, chờ chủ dự án duyệt trước khi khóa cho Tech Lead/outsource dựng asset |
| **Tài liệu nguồn (chỉ đọc)** | `kich_ban_game.md` (PHẦN 2, PHẦN 3 Bước 3); `docs/phase1/00_ban_phac_thao_tong_hop.md`; `docs/phase1/00a_brief_the_gioi_online.md`; `docs/phase1/00e_brief_dia_ly_thuc.md`; `docs/phase1/00f_brief_da_mo_hinh_kinh_doanh.md`; `docs/phase1/04_technical_architecture_spec.md` §8, §17 |
| **Tham chiếu thị giác đã dựng** | Bộ UI "Management Tablet" 6 màn hình — `https://claude.ai/artifact/6y5YghQUtvALZ7zgPpCLZr` (tông tối-công nghệ, dùng làm đối trọng cho tông ngoài đời trong tài liệu này) |
| **Ràng buộc kỹ thuật bắt buộc tuân theo** | Performance Budget §8 của Tech Lead (triangle/draw-call/texture theo 2 cấu hình Min/Recommended); cấu trúc dữ liệu `Offering/CostComponent/CapacityUnit` §17 (ảnh hưởng cách dựng không gian theo ngành) |

---

## 0. Cách đọc tài liệu này

Tài liệu này là **nguồn chân lý duy nhất về thị giác** cho CAPITAL PULSE 3D kể từ Phase 2. Mọi asset 3D, màn hình UI mới, hiệu ứng, animation nhân vật dựng từ nay phải tham chiếu đúng mã màu hex, đúng bảng LOD, đúng mốc ưu tiên trong Mục 7. Khi có mâu thuẫn giữa tài liệu này và trực giác cá nhân của người dựng asset, tài liệu này thắng; nếu phát hiện mâu thuẫn với ngân sách hiệu năng của Tech Lead (§8 bên kia), Designer 3D phải đề xuất phương án fallback thấp hơn, không tự ý vượt ngân sách.

Nguyên tắc tối thượng xuyên suốt toàn bộ tài liệu, lấy từ điều lệ vai trò: **đọc được trong 1 giây** — màu sắc và hình khối phải truyền tải trạng thái kinh doanh trước khi người chơi mở Máy tính bảng Quản trị; và **song ngữ con số** — mọi chỉ số quan trọng luôn có một biểu hiện bằng số (trên Tablet) và một biểu hiện vật lý trong không gian 3D.

---

## 1. PHONG CÁCH TỔNG THỂ

### 1.1. Câu định vị thị giác (Visual Positioning Statement)

> **"Đô thị châu Á đương đại dưới ánh sáng tự nhiên ban ngày, đủ chi tiết để đọc được sức khỏe kinh doanh từ xa bằng mắt thường — không stylized hoạt hình, không hyper-realistic tốn hiệu năng. Thế giới ngoài đời ấm, có màu, có người; Máy tính bảng Quản trị lạnh, tối, có số."**

Diễn giải thực thi:
- **Không stylized hoạt hình**: tránh tỷ lệ nhân vật phóng đại (đầu to, mắt to kiểu mobile casual game), tránh màu bão hòa cực đại kiểu cartoon. Nhân vật và kiến trúc giữ tỷ lệ gần người thật (xem §5).
- **Không hyper-realistic**: tránh PBR chi tiết bề mặt cao (pore, rỉ sét micro-detail, raytracing phản chiếu đầy đủ) — tốn draw call/texture memory vượt ngân sách §8.1 Min spec. Vật liệu dùng PBR **đơn giản hóa 1 lớp** (Albedo + Normal nhẹ + Smoothness mask gộp 1 texture ORM), bề mặt sạch, khối rõ.
- **Đủ chi tiết để đọc dữ liệu kinh doanh từ xa**: hàng chờ dài, ghế trống, khói bếp, biển hiệu đổi màu phải nhận ra được ở khoảng cách camera Isometric chuẩn (~15-20m) mà không cần zoom.

### 1.2. Bảng màu tổng thể ngoài đời (khác hoàn toàn bảng màu UI Tablet)

Bảng màu UI Tablet (`#0A0E13` nền đen, `#141A22`/`#1B2330` panel, vàng đồng `#D4A24C`, xanh dương `#4C9FD4`, xanh lãi `#3DD68C`, đỏ lỗ `#FF6B6B`) đại diện cho **không gian trừu tượng của dữ liệu**. Không gian 3D ngoài đời phải **tương phản chủ động** — ấm hơn, bão hòa tự nhiên hơn, nhiều biến thiên theo giờ/mưa — để người chơi luôn biết ngay mình đang "sống" hay đang "quản trị" chỉ bằng cảm giác màu, không cần đọc chữ.

| Lớp | Mã màu chủ đạo | Vai trò |
| :--- | :--- | :--- |
| Trời ban ngày (base) | `#8FC7E8` → `#FFFFFF` (gradient chân trời) | Ánh sáng trung tính, không ngả tông phim màu |
| Trời giờ vàng (17:00-18:30) | `#F7A963` → `#FFD9A0` | Khung giờ cao điểm chiều, cảnh báo cảm xúc "sắp hết giờ vàng bán hàng" |
| Trời đêm đô thị | `#1B2340` (bầu trời) pha `#FFB357` (ánh đèn đường phản lên mây thấp) | Không dùng đen tuyệt đối `#000000` — đô thị châu Á luôn có quang ô nhiễm sáng (light pollution) ánh cam |
| Trời mưa | `#6B7685` xám xanh, độ bão hòa giảm 40% toàn cảnh | Đối lập trực tiếp với PHẦN 2.1 kịch bản gốc ("mưa bão giảm khách đi bộ, tăng đơn App") |
| Mặt đường nhựa | `#3A3D42` | Universal, dùng chung mọi thành phố |
| Vỉa hè bê tông | `#B8B2A6` (VN) / `#C7C9CC` (TQ, xám lạnh hơn) | Phân biệt ngay cả khi không nhìn kiến trúc |
| Cây xanh đô thị | `#4F7A3D` (lá), `#6B4A35` (thân) | Mật độ cây tỷ lệ nghịch với mật độ CBD (xem §2) |

**Palette vật liệu công trình (dùng chung, điều chỉnh tỷ trọng theo thành phố ở §2):**

| Vật liệu | Mã màu / dải màu | Ghi chú kỹ thuật |
| :--- | :--- | :--- |
| Gạch đỏ truyền thống | `#8C4A3A` đến `#A66650` | Nhà ống Hà Nội, tường cũ |
| Bê tông thô/sơn mặt tiền | `#D8D3C4`, `#C9BBA3`, `#8E9B8F` (loang ố nhẹ) | Mặt tiền tầng trệt phổ biến toàn khu vực |
| Kính cường lực văn phòng | `#4C7A8C` phản chiếu, alpha 0.65 | CBD TP.HCM, Bắc Kinh |
| Kim loại mái che/cửa cuốn | `#9BA3A8` (nhôm), `#5A4A3C` (sắt cũ sơn tróc) | Mặt tiền VN |
| Nhựa/composite biển hiệu | Màu neon bão hòa cao, xem bảng biển hiệu §2.1 | Chỉ ở biển hiệu, không lan ra tường |
| Đá granite/marble sảnh | `#E8E4DC` xám nhạt ánh vàng | Sảnh tòa nhà Chaoyang CBD, ngân hàng |

### 1.3. Ánh sáng theo khung giờ (bám PHẦN 2.1 kịch bản gốc)

| Khung giờ | Nhiệt độ màu (Kelvin tương đương) | Mô tả visual | Liên kết gameplay |
| :--- | :--- | :--- | :--- |
| Sáng sớm (06:00-08:00) | ~5500K, hơi xanh lạnh, bóng dài | Sương mỏng ở VN (mật độ hạt particle thấp), ánh sáng xiên tạo bóng dài trên phố | Giờ cao điểm CBD (PHẦN 2.1): nhân vật/NPC đi nhanh, ít dừng |
| Trưa (11:00-14:00) | ~6500K trung tính, bóng ngắn gắt | Nắng gắt, phản xạ chói trên kính/mái tôn, cường độ bóng đổ cao nhất ngày | Giờ vàng F&B toàn hệ thống |
| Chiều (15:00-17:00) | ~5800K ấm dần | Ánh sáng dịu, bóng dài trở lại theo hướng ngược sáng sớm | Khu Đại học bắt đầu đông (theo PHẦN 2.1) |
| Giờ vàng hoàng hôn (17:00-18:30) | ~3800K cam ấm | Ánh sáng rim-light cam mạnh trên mọi mặt đứng hướng Tây, hiệu ứng điện ảnh nhẹ nhưng không lạm dụng bloom | Chuyển ca, cao điểm thứ 2 |
| Tối (19:00-23:00) | ~3200K đèn vàng + `#4C9FD4` đèn biển hiệu LED lạnh xen lẫn | Biển hiệu neon là nguồn sáng chính, ánh đèn đường `#FFC97A` | Khu Đại học/Giải trí đông nhất (PHẦN 2.1) |
| Mưa (bất kỳ giờ) | Giảm bão hòa 40%, tăng phản xạ ướt (wet surface shader: tăng smoothness mặt đường) | Giọt mưa particle, vũng nước phản chiếu biển hiệu | Giảm khách đi bộ, tăng đột biến đơn App — phải thấy rõ: ít NPC đi bộ, nhiều shipper áo mưa xuất hiện |

### 1.4. Tỷ lệ, quy mô không gian & góc nhìn tham chiếu

Để mọi Designer/outsource dựng đúng cảm giác quy mô mà không cần đoán, chuẩn hóa các mốc kích thước sau (đơn vị mét, nhân vật chuẩn cao 1.7m):

| Thông số | Giá trị chuẩn | Ghi chú |
| :--- | :--- | :--- |
| Chiều cao tầng trệt (mặt tiền thương mại) | 3.2-3.6m | Đủ cao cho biển hiệu treo trong nhà + đèn trần |
| Chiều rộng mặt tiền F&B nhỏ (VN) | 3.5-5m | Khớp quy mô "nhà ống" thật |
| Chiều rộng mặt tiền văn phòng SaaS (thuê 1 phần tầng cao ốc) | 8-15m mặt kính | Đủ để nhìn thấy 6-12 bàn làm việc từ ngoài phố |
| Khoảng cách camera Isometric chuẩn | 15-20m, góc 35-45° so với mặt đất | Phải đọc được hàng chờ/ghế trống ở khoảng cách này không cần zoom (§1.1) |
| Chiều cao camera First-Person | 1.6m (ngang mắt nhân vật chuẩn) | Đồng bộ với rig nhân vật §5 |
| FOV camera First-Person | 70-75° | Tránh méo hình ở cận cảnh tương tác quầy/đàm phán |
| FOV camera Isometric | Orthographic hoặc FOV hẹp 25-30° | Giảm biến dạng góc nhìn khi đo khoảng cách layout (PHẦN 3 Bước 3: đo mét từ bếp ra quầy) |
| Độ rộng vỉa hè tham chiếu | TP.HCM 1.5-2.5m, Hà Nội phố cổ 0.5-1.2m (thường bị chiếm dụng), Bắc Kinh Chaoyang 4-6m | Trực tiếp ảnh hưởng tới cảm giác chật/rộng phân biệt 3 thành phố (§2) |

### 1.5. Nguyên tắc fallback chất lượng (theo điều lệ vai trò)

Mỗi hiệu ứng/vật liệu cao cấp phải có phương án hạ cấp được định nghĩa trước, không để Tech Lead tự quyết khi vượt ngân sách giữa chừng:

| Hiệu ứng gốc | Fallback cấp 1 (Min spec, §8.1 Tech Lead) | Fallback cấp 2 (quá tải/cloud gaming) |
| :--- | :--- | :--- |
| Kính phản chiếu thật (reflection probe) | Cubemap tĩnh bake sẵn theo giờ | Màu phẳng xanh lam `#4C7A8C` không phản chiếu |
| Particle khói/mưa chi tiết | Giảm 50% số lượng particle, tắt shadow-casting cho particle | Billboard tĩnh 2D thay animation |
| Bóng đổ động toàn NPC | Bóng đổ chỉ cho Agent đầy đủ (§8.3), Cohort dùng bóng giả (blob shadow) | Tắt bóng NPC Cohort/Analytic hoàn toàn |
| Data wall render-texture SaaS động | Cập nhật texture mỗi 5 giây thay mỗi frame | Ảnh tĩnh cập nhật khi mở lại scene |

---

## 2. NGÔN NGỮ THỊ GIÁC THEO ĐỊA LÝ THẬT (Brief #05)

Nguyên tắc theo DEC-061/065: khu vực kinh tế hư cấu (CBD/Đại học/Dân cư/Công nghiệp) của kịch bản gốc trở thành **lớp phân loại chồng lên địa danh thật**, không còn là không gian độc lập. Mục này mô tả 3 địa phương Must-have M0-M3 theo đúng thứ tự ưu tiên của Brief #05 Mục 5: TP.HCM và Hà Nội (M0-M2), Bắc Kinh (M3).

### 2.1. TP. Hồ Chí Minh — Quận 1 (đại diện CBD) + 2 khu vực khác

**Quận 1 (lõi CBD, 80% CBD / 20% Du lịch theo tỷ trọng DEC-061):**

| Đặc điểm | Mô tả cụ thể | Mã màu/vật liệu |
| :--- | :--- | :--- |
| Kiến trúc chủ đạo | Tòa nhà kính-bê tông 15-40 tầng xen giữa biệt thự Pháp cổ 2-3 tầng còn sót lại | Kính `#4C7A8C`, tường biệt thự cổ vàng kem `#E3D5A8` |
| Biển hiệu | Mật độ neon rất dày, chồng lấp theo chiều cao (tầng 1-3 đều có biển), đa ngôn ngữ (VI/EN/KR) | Neon hồng `#FF4DA6`, xanh lá `#39E676`, vàng cam `#FFB23E` |
| Vỉa hè | Hẹp, nhiều xe máy đậu lấn vỉa hè — chi tiết nhận diện tức khắc "đây là Việt Nam" | Composite xe máy density cao |
| Cây xanh | Hàng me/cổ thụ dọc trục đường lớn (Đồng Khởi-style), tạo mái che xanh | `#4F7A3D` đậm, thân to |
| Dây điện | Ít hơn Hà Nội (đã hạ thế một phần ở trục chính), nhưng vẫn có ở hẻm | Bó cáp đen `#1A1A1A` trên cột |

**Khu vực 2 — Chợ/Hẻm dân sinh (đại diện Dân cư mật độ cao):** nhà ống mặt tiền 3-4m, nhiều tầng lồi ra ban công, dây phơi đồ, quán ăn vỉa hè lấn ra giữa hẻm, mái tôn `#8C8C78` lượn sóng, màu tường pha tạp không đồng bộ (mỗi nhà tự sơn) — đối lập trực tiếp với Quận 1 chỉnh chu.

**Khu vực 3 — Khu Công nghiệp/Kho vận ngoại vi (theo PHẦN 2.1):** nhà xưởng tôn lớn, màu xám-xanh công nghiệp `#7A8A8C`, ít cây, đường rộng cho xe tải, ít biển hiệu màu sắc — không gian "lạnh" về màu dù vẫn ban ngày, báo hiệu đây không phải khu bán lẻ.

### 2.2. Hà Nội — Phố cổ Hoàn Kiếm

| Đặc điểm | Mô tả cụ thể | Mã màu/vật liệu |
| :--- | :--- | :--- |
| Mặt tiền | Nhà ống rất hẹp (2.5-4m), cao 2-4 tầng, mặt tiền kiểu "nhà ống Hà Nội" với cửa sắt kéo | Vàng cổ `#C9A86B`, xanh rêu cũ `#5E7A6B`, gạch trần `#8C4A3A` |
| Mái | Mái ngói đỏ truyền thống xen vài mái bằng hiện đại | Ngói đỏ nâu `#7A3B2E` |
| Dây điện | **Đặc trưng nhận diện số 1**: dây điện chằng chịt thành "búi tóc" trên cột, thấp hơn TP.HCM rõ rệt, bắt buộc có ở mọi tuyến phố cổ | Đen `#141414`, chảy xệ, mật độ cao gấp 2-3 lần TP.HCM |
| Biển hiệu | Nhỏ hơn, ít neon rực hơn TP.HCM, nhiều biển sơn tay/chữ Hán-Nôm hóa thạch còn sót trên tường cũ | Chữ vàng trên nền đỏ/xanh đậm, bão hòa thấp hơn TP.HCM ~20% |
| Vỉa hè | Cực hẹp hoặc không có, hàng rong chiếm trọn, ghế nhựa thấp ngồi vỉa hè (trà đá) | Ghế nhựa đỏ/xanh dương sáng — điểm nhận diện văn hóa |
| Cây xanh | Cây cổ thụ lớn (bàng, sấu) tại các ngã tư rộng hơn, không đồng đều như TP.HCM | Lá đậm `#3F6B30`, thân xù xì |

**Khác biệt thị giác bắt buộc so với TP.HCM:** mặt tiền hẹp hơn, mái ngói thay kính, dây điện dày hơn hẳn, bão hòa biển hiệu thấp hơn, khí hậu lạnh/hanh vào mùa đông (filter nhẹ xám xanh thêm cho Hà Nội khác TP.HCM quanh năm nóng).

### 2.3. Bắc Kinh — Chaoyang CBD (thành phố Must-have M3, Brief #05 Mục 5)

| Đặc điểm | Mô tả cụ thể | Mã màu/vật liệu |
| :--- | :--- | :--- |
| Quy mô | Đại lộ rộng 6-8 làn xe, khoảng lùi công trình lớn, quảng trường mở trước sảnh tòa nhà — đối lập hoàn toàn với 2 thành phố VN chật hẹp | Vỉa hè rộng `#C7C9CC`, dải phân cách cây xanh hình khối |
| Kiến trúc | Tòa tháp văn phòng 40-80 tầng, mặt dựng kính-khung kim loại hình học góc cạnh, ít họa tiết trang trí hơn TP.HCM | Kính xanh lam lạnh `#3E6A86`, khung nhôm bạc `#B0B4B8` |
| Biển hiệu | Chữ Hán giản thể lớn, đặt cao trên nóc tòa nhà (logo công ty gắn mái) thay vì chồng lấp ở mặt tiền tầng 1 như VN | Đỏ công ty `#C0392B`, trắng `#F5F5F5`, ít neon lộn xộn |
| Màu trời/không khí | Ánh sáng có thể ngả xám nhẹ hơn (hazy skyline), tạo cảm giác quy mô "siêu đô thị" | Trời xám-lam `#A8B0B8` thay `#8FC7E8` của VN vào ngày thường |
| Cây xanh | Cây trồng theo hàng hình học đều, bồn cây vuông vức, không rậm rạp tự nhiên như VN | `#4A6B3E`, cắt tỉa gọn |
| Vỉa hè & giao thông | Làn xe đạp/xe điện riêng biệt sơn xanh, vạch kẻ đường rõ ràng — trật tự hơn VN | Làn xanh `#2E8B57` kẻ vạch trắng |

**Khác biệt thị giác bắt buộc để nhận diện ngay:** quy mô đại lộ gấp 2-3 lần chiều rộng phố VN, chữ Hán thay chữ Latin/Việt, biển hiệu trên nóc thay mặt tiền, mật độ xe máy gần như = 0 (thay bằng ô tô/xe điện), bố cục hình học đều đặn thay ngẫu nhiên hữu cơ của VN.

### 2.4. Props đường phố đặc trưng từng thành phố (street furniture)

Đây là lớp chi tiết giúp người chơi nhận ra thành phố **ngay cả khi camera chỉ thấy mặt đất/vỉa hè**, không cần nhìn kiến trúc:

| Prop | TP.HCM | Hà Nội | Bắc Kinh |
| :--- | :--- | :--- | :--- |
| Phương tiện đậu | Xe máy dày đặc lấn vỉa hè, nhiều hãng/màu | Xe máy + xe đạp, đậu sát tường | Ô tô/xe điện đậu đúng ô kẻ vạch, ít xe máy |
| Ghế ngồi đường phố | Ghế nhựa thấp nhiều màu (quán nước) `#E04B4B`/`#2E8B8B` | Ghế nhựa thấp + ghế gỗ nhỏ trà đá | Ghế công cộng bằng đá/kim loại, bố trí đều theo quy hoạch |
| Cột điện/đèn đường | Cột bê tông đơn giản, ít dây | Cột gỗ/bê tông cũ, búi dây điện dày (§2.2) | Cột đèn thiết kế đồng bộ, không dây lộ |
| Thùng rác | Thùng nhỏ, không đồng bộ, nhiều rác thải tự phát quanh | Tương tự TP.HCM nhưng ít hơn | Thùng phân loại 2-3 ngăn, đồng bộ toàn tuyến |
| Mái hiên/dù che | Dù/bạt che nắng tự phát trước quán, màu sắc lộn xộn | Mái tôn đua ra từ nhà, thấp | Mái kính/kim loại thiết kế sẵn trong kiến trúc, không có dù tự phát |
| Biển chỉ dẫn công cộng | Ít, chữ nhỏ | Ít, cũ, có thể mờ | Biển lớn, rõ, chữ Hán+pinyin, thiết kế hệ thống |

### 2.5. Thời tiết & biến thể mùa theo địa phương

| Địa phương | Đặc trưng khí hậu cần thể hiện | Liên kết gameplay |
| :--- | :--- | :--- |
| TP.HCM | Nóng quanh năm, mưa rào đột ngột theo mùa (PHẦN 2.1), nắng gắt trưa | Mưa rào ngắn nhưng dữ dội — hiệu ứng particle mưa dày, nhanh tạnh |
| Hà Nội | 4 mùa rõ, mùa đông hanh lạnh (filter xám-xanh nhẹ thêm vào ánh sáng chuẩn §1.3), mùa hè nóng ẩm có mưa dầm kéo dài | Mưa dầm kéo dài nhiều ngày — khác mưa rào TP.HCM, ảnh hưởng runway nguyên liệu tươi lâu hơn |
| Bắc Kinh | Mùa đông rất lạnh, hanh khô, có thể có bụi/sương mù đô thị (thêm lớp hạt particle mù nhẹ `#C7C9CC` phủ xa) | Mùa đông ít khách đi bộ ngoài trời hơn 2 thành phố VN rõ rệt — tăng tỷ trọng đơn giao hàng |

### 2.5b. Bảng so sánh nhanh 3 thành phố (tra cứu nhanh khi dựng scene)

| Tiêu chí | TP.HCM Quận 1 | Hà Nội phố cổ | Bắc Kinh Chaoyang |
| :--- | :--- | :--- | :--- |
| Chiều rộng phố điển hình | Trung bình (8-12m lòng đường) | Hẹp (4-6m) | Rất rộng (đại lộ 6-8 làn) |
| Chiều cao công trình chủ đạo | 15-40 tầng xen biệt thự thấp | 2-4 tầng đồng nhất | 40-80 tầng |
| Mật độ biển hiệu màu | Rất cao, chồng lấp theo tầng | Trung bình, bão hòa thấp hơn ~20% | Thấp, tập trung trên nóc |
| Mật độ xe máy | Rất cao | Cao | Gần như không có |
| Dây điện lộ | Ít (đã hạ thế phần lớn) | Rất nhiều (đặc trưng số 1) | Không có (ngầm hóa hoàn toàn) |
| Cây xanh | Hàng cổ thụ dọc trục chính | Rải rác, không đều | Trồng hình học, cắt tỉa gọn |
| Cảm giác tổng thể | Sôi động, chồng lớp, "sống" | Chật, cũ, ấm cúng | Quy mô, trật tự, lạnh |

### 2.6. Nguyên tắc lớp phân loại chồng (DEC-061) khi dựng scene

Mỗi khu vực 3D phải gắn 1-2 nhãn kinh tế (CBD/Đại học/Dân cư/Công nghiệp) làm tham số điều khiển **mật độ NPC theo giờ** và **ngân sách decor**, không phải bối cảnh riêng:

| Nhãn kinh tế | Ảnh hưởng tới dựng cảnh |
| :--- | :--- |
| CBD | NPC mặc công sở (xem §5.3), cao điểm 07:00-09:00/11:30-13:30, vắng cuối tuần — decor: quán cà phê take-away nhỏ, ít bàn ghế ngồi lâu |
| Đại học/Sáng tạo | NPC trẻ, trang phục đời thường sáng màu, cao điểm chiều-đêm — decor: không gian chụp ảnh, đèn trang trí, nhiều bàn ghế ngồi lâu |
| Dân cư | NPC gia đình, trẻ em, cao điểm ổn định quanh năm — decor: cửa hàng tiện lợi, tiệm giao hàng |
| Công nghiệp/Kho vận | Rất ít NPC khách, chủ yếu NPC công nhân/xe tải — decor: nhà xưởng, ít biển hiệu màu |

---

## 3. NGÔN NGỮ THỊ GIÁC THEO MÔ HÌNH KINH DOANH (Brief #06)

Đây là lớp thiết kế **mới và khó nhất**: 5 `BusinessModel` phải phân biệt được bằng hình khối không gian, không chỉ bằng icon UI. Nguyên tắc chỉ đạo: **Economic Profile quyết định hình khối** — Margin-based (F&B/Retail/E-commerce) có không gian vật lý rõ ràng để "khách đi ngang nhìn thấy"; Capacity-based (Dịch vụ) có không gian đo được bằng ghế×giờ; Burn-based (SaaS) **không có mặt tiền theo nghĩa truyền thống** — thử thách trọng tâm của mục này.

### 3.1. Bảng tổng hợp 5 ngành

| Ngành | Economic Profile (§17 Tech Lead) | Quy mô không gian điển hình | Bài trí đặc trưng | Cách thể hiện trạng thái kinh doanh bằng hình ảnh |
| :--- | :--- | :--- | :--- | :--- |
| **F&B** | Margin-based | 25-80 m², mặt tiền mở, bếp hiện/ẩn | Quầy pha chế/bếp lộ, bàn ghế 4-12 bộ, khu chờ lấy hàng App | Hàng chờ dài/ngắn, khói bếp, bàn trống/đầy, túi giao hàng xếp chồng |
| **Retail/Tiện lợi** | Margin-based | 40-120 m², kệ hàng dày đặc | Kệ SKU cao 1.6-1.8m xếp hàng dài, tủ lạnh kính, quầy thu ngân 1-2 vị trí | Kệ đầy/trống theo SKU, hàng hết hạn gắn tem vàng, thùng hàng nhập chưa dỡ chất ở lối đi khi DIO cao |
| **Dịch vụ cá nhân** | Capacity-based | 30-100 m², chia ô/ghế cố định | Ghế/giường dịch vụ đếm được rõ (salon: ghế cắt; spa: phòng trị liệu; gym: máy tập), khu chờ có sofa | Ghế trống xếp hàng dài không ai ngồi = Utilization thấp; nhân viên đứng khoanh tay; lịch hẹn hiện trên bảng treo tường (diegetic) |
| **E-commerce** | Margin-based (có logistics) | 100-300 m² nhà kho, không cần mặt tiền đẹp | Kệ pallet cao 3-4m, băng chuyền đóng gói, xe nâng, bàn dán nhãn vận chuyển | Chiều cao chất hàng trên pallet, số đơn chờ đóng gói xếp đống trên bàn, xe tải ra/vào tần suất |
| **Tech/SaaS** | Burn-based | 15-50 m² văn phòng mở (co-working hoặc thuê riêng nhỏ) | Bàn làm việc mở (open floor), **không có khu vực khách hàng vật lý** | Xem §3.2 — thử thách riêng |

### 3.2. Thử thách SaaS — không có "mặt tiền" để khách đi ngang nhìn thấy

Vấn đề cốt lõi: F&B/Retail/Dịch vụ có khách hàng *là nhân vật 3D đi vào không gian vật lý* — người chơi khác đi ngang phố nhìn thấy quán đông/vắng ngay (PHẦN 7.2 kịch bản gốc, "Player-as-Customer"). SaaS bán cho khách hàng là **tổ chức ở xa**, không có ai "đi vào" văn phòng SaaS để mua subscription. Giải pháp thiết kế:

1. **Văn phòng mở có kính nhìn từ ngoài phố (street-level visibility)** — thuê tầng trệt hoặc tầng thấp của một cao ốc văn phòng (ví dụ Chaoyang CBD hoặc tòa nhà hạng B tại Quận 1), mặt kính lớn hướng ra phố để người chơi khác đi ngang **nhìn xuyên vào thấy số người ngồi làm việc và dàn màn hình** — đây là "mặt tiền" thay thế: không bán hàng qua cửa, nhưng quy mô đội ngũ nhìn thấy được là tín hiệu thị giác tương đương "quán đông khách".
2. **Màn hình Dashboard lớn gắn tường (diegetic data wall)** — một hoặc nhiều màn hình lớn (TV 55"-85" ảo trong scene) hiển thị biểu đồ MRR/số subscriber **thật, đồng bộ dữ liệu ledger**, đặt ở vị trí khách ghé văn phòng (nhà đầu tư, đối tác góp vốn theo PHẦN 7.1) nhìn thấy ngay khi bước vào — đây chính là "quầy thu ngân" của SaaS: nơi trạng thái kinh doanh được công khai hóa trong không gian 3D.
3. **Mật độ bàn làm việc = quy mô team = ẩn dụ sức khỏe công ty** — số bàn có người ngồi tăng/giảm theo Headcount thực tế trong ledger. Khi Burn Multiple xấu và buộc sa thải, số bàn trống tăng lên **có thể nhìn thấy từ ngoài cửa kính**, tạo hiệu ứng "mặt tiền" tiêu cực tương đương quán vắng khách của F&B.
4. **NPC "khách hàng" của SaaS xuất hiện gián tiếp qua họp đối tác/nhà đầu tư ghé văn phòng** (không phải khách mua subscription đi vào, mà là nhà đầu tư Series A/B, khách hàng doanh nghiệp B2B tới demo) — đây là luồng NPC chính thay thế "khách bước vào quán" của F&B. Lịch họp hiện trên bảng đặt phòng (diegetic booking board) giống Capacity-based nhưng dùng cho mục đích gọi vốn/demo, không phải bán dịch vụ giờ.
5. **Biển hiệu công ty nhỏ, đặt trong sảnh chung của tòa nhà** (logo trên bảng tầng, không phải biển hiệu ngoài phố) — phản ánh đúng thực tế một startup SaaS thuê 1 tầng trong cao ốc nhiều công ty, không thuê nguyên mặt tiền.

Tóm lại: SaaS "không có mặt tiền bán lẻ" nhưng **có mặt tiền thông tin** (kính nhìn vào + data wall) — nguyên tắc song ngữ con số (§0) áp dụng triệt để nhất ở ngành này vì không còn vật lý hàng hóa để thay thế, chỉ còn vật lý con người + vật lý màn hình.

### 3.3. Ghi chú riêng theo ngành (bổ sung bảng §3.1)

- **Retail**: khi Shrinkage (hao hụt) cao, kệ hàng có khoảng trống lộn xộn không đều, nhân viên đi kiểm kho cầm máy quét liên tục — tín hiệu thị giác khác hẳn F&B (F&B thể hiện hao hụt qua khói/mùi bếp, Retail thể hiện qua kệ trống bất thường).
- **E-commerce**: khi Conversion Rate thấp (nhiều traffic nhưng ít đơn), **không thể hiện qua không gian kho** (kho không biết traffic) — phải thể hiện qua **màn hình diegetic trong văn phòng vận hành nhỏ cạnh kho** (biểu đồ funnel) tương tự giải pháp SaaS ở §3.2, vì bản chất nhu cầu E-commerce không bị giới hạn theo quận/huyện (Brief #06 Mục 2).
- **Dịch vụ cá nhân**: khi giá/giờ định vị cao cấp, nội thất phải nâng cấp rõ (ghế da thay nhựa, ánh sáng ấm hơn, cây cảnh thật) để phân biệt chiến lược "tăng giá" khỏi chiến lược "tăng utilization" — hai chiến lược thắng khác nhau của Capacity-based (Brief #06 Mục 4.2) phải nhìn khác nhau trong không gian.

### 3.4. Nâng cấp không gian theo tầng CapEx (PHẦN 3 Bước 3 kịch bản gốc)

Thiết bị vận hành tiêu chuẩn/cao cấp (kịch bản gốc) phải khác nhau được bằng mắt, không chỉ bằng thông số ẩn:

| Ngành | Tầng CapEx thấp (giá rẻ, hay hỏng vặt) | Tầng CapEx cao (đắt, khấu hao lớn, siêu tốc) |
| :--- | :--- | :--- |
| F&B | Máy pha/bếp nhựa-kim loại cũ màu xám xỉn `#8A8A82`, hay có animation "khói lỗi/giật" khi hỏng vặt | Máy inox sáng `#D8DADC`, đèn LED trạng thái xanh, animation pha chế mượt, không giật |
| Retail | Kệ gỗ ép đơn giản, tủ lạnh cũ có hơi bám sương | Kệ kim loại sơn tĩnh điện, tủ lạnh kính không sương, đèn LED dải |
| Dịch vụ cá nhân | Ghế nhựa/vinyl đơn giản, ánh sáng huỳnh quang trắng lạnh | Ghế da, ánh sáng ấm 3200K, cây cảnh thật, gương viền đèn |
| E-commerce | Băng chuyền thủ công, kệ pallet gỗ | Băng chuyền tự động có đèn báo, kệ kim loại cao có robot kéo pallet (giai đoạn cuối) |
| Tech/SaaS | Bàn ghép gỗ ép, ghế văn phòng cơ bản, dây cáp lộ | Bàn đứng điều chỉnh cao, ghế ergonomic, cáp giấu gọn, màn hình đôi mỗi bàn |

Nguyên tắc: nâng cấp CapEx không chỉ đổi material mà phải đổi **animation vận hành** (tốc độ pha chế, độ ổn định máy) — người chơi phải "thấy" tốc độ phục vụ tăng, không chỉ đọc số trên Tablet.

### 3.5. Ánh xạ `CAPACITY_UNIT` (§17 Tech Lead) → hình khối 3D

Tech Lead đã định nghĩa discriminator `unit_kind: DiningTable|ServiceSeat|UnlimitedSeat` cho bảng `CAPACITY_UNIT` (§17.1). Đây là bảng ánh xạ bắt buộc để Designer dựng đúng 1 đối tượng 3D cho mỗi dòng dữ liệu, đảm bảo "song ngữ con số" áp dụng tới tận cấp thấp nhất:

| `unit_kind` | Ngành | Đối tượng 3D đại diện 1 đơn vị capacity | Hành vi khi `capacity_qty` đổi (mở rộng quy mô) |
| :--- | :--- | :--- | :--- |
| `DiningTable` | F&B | 1 bộ bàn-ghế (số ghế quy định sức chứa) | Thêm/bớt bàn vật lý trong không gian, giới hạn bởi diện tích mặt bằng đã thuê |
| `ServiceSeat` | Dịch vụ cá nhân | 1 ghế cắt/giường trị liệu/máy tập | Thêm ghế mới cần thi công (animation dựng vách ngăn mới nếu mở rộng phòng) |
| `UnlimitedSeat` | Tech/SaaS | **Không có đối tượng vật lý tương ứng** — `capacity_qty = NULL` nghĩa là vô hạn | Thay bằng tăng số bàn làm việc nhân viên (tỷ lệ với Headcount, không tỷ lệ với "sức chứa khách") — đây là lý do SaaS không dùng CapacityUnit để thể hiện giới hạn doanh thu, khác hẳn Dịch vụ cá nhân dù cùng có khái niệm "ghế" trong code |

Retail và E-commerce **không dùng `CAPACITY_UNIT` làm giới hạn doanh thu** (theo `BUSINESS_MODEL.uses_capacity_unit=false` ở các ngành Margin-based ngoài F&B) — không gian của chúng được giới hạn bởi diện tích kệ/kho (`DIO`), không bởi số ghế, nên không cần ánh xạ ở bảng này.

### 3.6. Trực quan hóa các vòng gọi vốn SaaS (Brief #06 Mục 4.4)

SaaS không theo lộ trình vay G0→G1→G2 như 4 ngành khác (Brief #06 Mục 4.4) mà theo Seed → Series A → Series B. Mỗi vòng gọi vốn phải có một **cột mốc không gian nhìn thấy được**, tương tự cách F&B có "mở chi nhánh thứ hai" làm cột mốc:

| Vòng gọi vốn | Quy mô văn phòng tương ứng | Thay đổi thị giác khi gọi vốn thành công |
| :--- | :--- | :--- |
| Seed (định giá thấp, pha loãng cao) | 1 góc nhỏ trong co-working chung (15-20m², chia sẻ không gian với công ty khác, vách ngăn tạm) | Dựng thêm vách ngăn kính ngăn khu làm việc riêng, thêm 2-4 bàn |
| Series A (cần chứng minh PMF qua MRR tăng trưởng) | Thuê riêng 1 phần tầng cao ốc (§1.4: mặt kính 8-15m) | Hiệu ứng "mở rộng văn phòng" đã liệt kê ở §7.2.D kích hoạt, data wall đầu tiên được lắp |
| Series B (cần chứng minh LTV:CAC) | Thuê nguyên 1 tầng, có phòng họp riêng cho nhà đầu tư | Sảnh riêng có logo công ty lớn hơn, nhiều data wall, khu vực demo cho khách hàng B2B (§3.2 Mục 4) |

Khi một vòng gọi vốn **thất bại hoặc bị trì hoãn** (Runway cạn trước khi đạt mốc tăng trưởng), không gian **không mở rộng thêm** và có thể co lại (trả lại 1 phần diện tích thuê) — hình ảnh "co lại" này là tín hiệu duy nhất của SaaS tương đương "đóng chi nhánh" ở F&B.

---

## 4. HỆ THỐNG PHẢN HỒI TRỰC QUAN (Visual Feedback System)

Mở rộng ý tưởng gốc của kịch bản (PHẦN 2 Mục 1.4: khách giậm chân khi thiếu nhân sự, khói bếp bốc mùi khi nguyên liệu rẻ) cho cả 5 ngành. Nguyên tắc: **mọi chỉ số Tablet quan trọng phải có một hiện tượng vật lý tương ứng**, xuất hiện trong vòng 1 chu kỳ quan sát (vài giây tới vài phút game) sau khi chỉ số đổi.

### 4.1. Bảng ánh xạ Chỉ số → Hiện tượng vật lý, theo ngành

| Ngành | Chỉ số Tablet | Trạng thái xấu | Hiện tượng vật lý 3D | Trạng thái tốt | Hiện tượng vật lý 3D |
| :--- | :--- | :--- | :--- | :--- | :--- |
| F&B | Nhân sự/giờ cao điểm | Thiếu | Khách giậm chân, thanh cảm xúc đỏ, bỏ về (đã có ở kịch bản gốc) | Đủ | Phục vụ trôi chảy, thanh cảm xúc xanh, khách gật đầu hài lòng |
| F&B | Giá vốn nguyên liệu | Rẻ/kém chất lượng | Khói bếp đậm màu xám `#6B6660`, hiệu ứng mùi (particle lượn sóng nhạt), khách ôm bụng sau ăn | Cao cấp | Khói trắng mỏng `#E8E4DC`, khách chụp ảnh món ăn |
| Retail | DIO (tồn kho) | Quá cao | Thùng hàng chất đống lối đi, nhân viên vấp/né hàng khi di chuyển | Tối ưu | Kệ gọn, lối đi thông thoáng |
| Retail | Shrinkage | Cao | Nhân viên bảo vệ xuất hiện tần suất cao hơn, biển "camera giám sát" dựng thêm | Thấp | Không gian bình thường |
| Dịch vụ cá nhân | Utilization | Thấp | **Nhiều ghế trống xếp hàng im lìm, nhân viên đứng khoanh tay/lau ghế liên tục (animation chờ việc), ánh sáng khu chờ hơi tối hơn mức chuẩn** | Cao | Ghế có khách liên tục, nhân viên di chuyển bận rộn giữa các ô dịch vụ |
| Dịch vụ cá nhân | Giá/giờ vs thị trường | Quá thấp (phá giá) | Khách đợi đông nhưng không gian xuống cấp nhanh (đồ đạc cũ không kịp thay) | Định vị cao cấp đúng | Nội thất nâng cấp dần theo doanh thu (xem §3.3) |
| E-commerce | Tỷ lệ hoàn trả (Return Rate) | Cao | Khu vực riêng chất đống hàng hoàn trả dán tem đỏ, nhân viên xử lý hoàn trả tăng ca | Thấp | Khu hoàn trả gọn, ít hoạt động |
| E-commerce | Conversion Rate | Thấp | Màn hình diegetic văn phòng (xem §3.3) hiện biểu đồ funnel đỏ, đội marketing họp khẩn (animation nhóm NPC đứng quanh bàn) | Cao | Biểu đồ xanh, không khí văn phòng thư thái |
| Tech/SaaS | Runway | Thấp (nguy hiểm) | **Ánh sáng văn phòng chuyển lạnh hơn (nhiệt độ màu từ 3200K ấm → 5500K lạnh/xanh nhợt), số bàn có người ngồi giảm dần qua các ngày (ẩn dụ sa thải), data wall hiện biểu đồ Runway màu đỏ đang đếm ngược** | Dài, lành mạnh | Ánh sáng ấm 3200K, bàn làm việc đầy, data wall xanh, thêm bàn mới khi tuyển dụng |
| Tech/SaaS | Churn Rate | Cao | NPC "khách hàng" họp demo rời sớm/thái độ hờ hững (animation rút điện thoại ra trong lúc họp) | Thấp | NPC khách hàng gật đầu, ở lại họp lâu hơn mức trung bình |
| Tech/SaaS | MRR tăng trưởng | Chững | Data wall hiện đường biểu đồ đi ngang, không có bàn mới | Tăng mạnh | Công ty "mở rộng" trực quan: thi công thêm khu văn phòng mới cạnh bên trong vài ngày game |

### 4.2. Nguyên tắc thiết kế hiệu ứng (áp dụng mọi ngành)

1. **Ngưỡng kích hoạt phải khớp với ngưỡng cảnh báo của Tablet** (ví dụ màu đỏ EP âm, Runway < 2 tháng) — không tạo ngưỡng thị giác riêng gây lệch thông tin.
2. **Hiệu ứng tăng dần theo mức độ nghiêm trọng**, không nhảy cấp bậc 2 trạng thái (bình thường/khủng hoảng) — tối thiểu 3 cấp độ cường độ cho mỗi hiệu ứng để tránh cảm giác "bật/tắt" giả tạo.
3. **Không hiệu ứng nào được gây hiểu nhầm ngành khác** — ví dụ ánh sáng lạnh của SaaS (Runway thấp) không dùng cho F&B (F&B dùng khói/hàng chờ, không dùng ánh sáng vì quán F&B luôn cần ánh sáng ấm mời khách theo §1.3).
4. **Mọi hiệu ứng phải rẻ về hiệu năng** — ưu tiên animation NPC/prop thay cho particle system nặng; particle (khói, mưa) dùng chung 1 hệ thống pool, không tạo riêng theo từng cửa hàng (xem ngân sách §7).

### 4.3. Hiệu ứng Quy trình Phá sản (PHẦN 4.4 kịch bản gốc) — 3 giai đoạn nhìn thấy được

Theo đúng 3 giai đoạn suy kiệt đã mô tả ở kịch bản gốc, mỗi giai đoạn phải có hình ảnh riêng, tăng dần mức độ nghiêm trọng, áp dụng cho mọi ngành (điều chỉnh chi tiết theo loại không gian):

| Giai đoạn | Hiện tượng vật lý chung | Biến thể theo ngành |
| :--- | :--- | :--- |
| 1. Mất thanh khoản (7 ngày ân hạn) | Biển "Đang xoay vốn" nhỏ dán góc cửa, ánh sáng giảm nhẹ 15% độ sáng chuẩn, nhân viên vẫn làm việc nhưng animation chậm hơn thường | SaaS: ánh sáng văn phòng ngả lạnh ngay từ giai đoạn này (sớm hơn ngưỡng Runway thường, vì đây là khủng hoảng thật) |
| 2. Vỡ nợ (quá 7 ngày) | Nhân viên đồng loạt animation "bỏ vị trí" (tháo tạp dề/đồng phục, đi ra khỏi khung cảnh), đèn tắt dần từng khu, biển hiệu neon nhấp nháy rồi tắt | Retail/E-commerce: hàng hóa trên kệ/pallet không được bổ sung, dần trống; SaaS: bàn làm việc trống hết, data wall hiện màn hình đen/lỗi |
| 3. Thanh lý tài sản | Niêm phong: dải băng cảnh báo màu vàng-đen chắn cửa, bảng "ĐẤU GIÁ THANH LÝ" dựng trước mặt tiền, nội thất dần biến mất theo từng lô đấu giá (animation NPC khuân đồ ra xe tải) | Không gian cuối cùng trống hoàn toàn, chỉ còn vỏ kiến trúc — mặt bằng chuyển trạng thái "Cho thuê" (biển §7.2.E) sẵn sàng cho người chơi khác thuê lại |

### 4.4. Minh họa visual cho 4 Kịch bản Ra quyết định (PHẦN 6 kịch bản gốc)

Mỗi kịch bản post-mortem phải có một hình ảnh đặc trưng đi kèm báo cáo giải phẫu bằng số, để người chơi nhớ bài học qua ký ức không gian, không chỉ qua bảng số:

| Kịch bản | Lựa chọn thất bại — hình ảnh đặc trưng | Lựa chọn thành công — hình ảnh đặc trưng |
| :--- | :--- | :--- |
| 1. Siêu Sale App | Shipper đứng kín trước cửa quán (đông bất thường), nhưng két tiền 3D hiện animation "cạn dần" khi mở Tablet cuối ngày | Combo đóng gói riêng cho App hiển thị rõ trên quầy, lượng khách tại quán và khách App cân đối, két tiền tăng ổn định |
| 2. Mở chi nhánh nóng vs Bếp B2B | Quán 2 xây hoành tráng nhưng vắng khách mùa mưa (§2.5 Hà Nội/TP.HCM mưa dầm/mưa rào), biển "Sang nhượng" xuất hiện sớm | Xưởng B2B nhỏ, ít hào nhoáng nhưng xe tải giao hàng B2B đều đặn ra vào, không phụ thuộc thời tiết |
| 3. Đứt gãy chuỗi cung ứng (CCC) | Kho trống, nhân viên đợi hàng không có gì để bán, bảng "Hết hàng tạm thời" dán tại quầy | Nhịp nhập hàng ngày (DIO=2) thấy rõ: xe giao hàng nhỏ ghé mỗi sáng, kho luôn gọn vừa đủ |
| 4. Chi phí chìm vs Pivot Cloud Kitchen | Mặt bằng lớn trang trí đẹp nhưng vắng khách, biển quảng cáo giảm giá dán chồng lớp tuyệt vọng | Bếp nhỏ trong ngõ không mặt tiền đẹp nhưng liên tục có shipper ra vào — hình ảnh "mặt tiền không cần đẹp, chỉ cần dòng tiền dương" đối lập trực tiếp với Kịch bản 2 |

---

## 5. NHÂN VẬT & NPC

### 5.1. Phong cách tạo hình

- **Tỷ lệ**: 1:1 gần người thật (7.5 đầu/thân), không phóng đại tỷ lệ đầu/mắt. Lý do: giữ đồng bộ với định vị "không stylized hoạt hình" (§1.1), và vì nhân vật người chơi xuất hiện cạnh dữ liệu tài chính thật — tỷ lệ phi thực tế sẽ làm giảm cảm giác "hậu quả thật".
- **Mức độ chi tiết khuôn mặt**: trung bình — đủ để phân biệt cảm xúc qua khung xương mặt (brow, miệng) ở khoảng cách First-Person gần, nhưng dùng texture face bake sẵn (không morph target chi tiết micro-expression) để tiết kiệm hiệu năng khi nhiều NPC cùng lúc (§8.1 Tech Lead: 40-150 NPC đồng thời).
- **Trang phục**: low-poly phân lớp (áo/quần/giày là 3 mesh riêng để hoán đổi theo vai trò, không phải full-body mesh dệt sẵn) nhằm tái sử dụng rig cho hàng trăm biến thể trang phục mà không tăng số bone.

### 5.2. Hệ thống trạng thái cảm xúc khách hàng

| Trạng thái | Icon/màu thanh cảm xúc (nổi trên đầu NPC) | Animation tương ứng |
| :--- | :--- | :--- |
| Hài lòng | Xanh lá `#3DD68C` (khớp màu lãi của UI Tablet — nhất quán ngôn ngữ màu toàn game) | Gật đầu, mỉm cười, có thể rút điện thoại chụp ảnh |
| Chờ đợi bình thường | Vàng đồng `#D4A24C` (khớp màu accent UI) | Nhìn đồng hồ/điện thoại nhẹ, đứng yên |
| Sốt ruột | Vàng cam `#F7A963` chuyển dần sang đỏ theo thời gian chờ | Giậm chân, nhìn quanh, thở dài (animation ngực phập phồng rõ) |
| Thất vọng/bỏ đi | Đỏ `#FF6B6B` (khớp màu lỗ của UI Tablet) | Quay lưng rời khỏi hàng, có thể lắc đầu trước khi đi |

**Lưu ý nhất quán màu:** việc dùng lại đúng 4 mã màu của UI Tablet (xanh lãi/vàng accent/đỏ lỗ) cho thanh cảm xúc NPC là chủ đích — người chơi học một bộ mã màu duy nhất cho toàn bộ game, không học 2 bộ riêng cho "trong thế giới" và "trên Tablet".

### 5.3. Trang phục phân biệt theo vai trò

| Vai trò | Trang phục đặc trưng | Mã màu chủ đạo |
| :--- | :--- | :--- |
| Chủ quán/Người chơi (Operator) | Tùy biến theo lựa chọn người chơi, mặc định tạp dề/áo polo đồng phục thương hiệu riêng | Tùy brand người chơi đặt (hệ thống custom logo) |
| Nhân viên Full-time (quản lý/bếp trưởng) | Đồng phục chỉnh chu hơn, có bảng tên, mũ bếp/áo vest nhẹ tùy ngành | Tông trầm theo thương hiệu quán |
| Nhân viên Part-time | Đồng phục đơn giản hơn (áo polo/tạp dề cơ bản, không phụ kiện) | Giống màu cơ bản thương hiệu, ít chi tiết |
| Nhà đầu tư/Đối tác góp vốn (ARC-02) | Trang phục công sở cao cấp (vest, túi da), NPC CBD | Đen/xám `#2E2E2E`, điểm nhấn cà vạt/khăn màu |
| Chủ nhà (ARC-03) | Trang phục đời thường lớn tuổi hơn trung bình NPC, có thể đeo túi xách hồ sơ | Màu trung tính ấm |
| Thanh tra liên ngành | Đồng phục xanh dương đậm có logo cơ quan, kẹp hồ sơ, mũ/băng tay nhận diện rõ từ xa | Xanh dương đậm `#1E3A5F`, viền vàng phản quang |
| Shipper/App giao hàng | Áo khoác đồng phục màu hãng (xanh lá/cam/đỏ theo hãng giả định trong game), mũ bảo hiểm, túi giữ nhiệt sau xe | Xanh lá `#39C46B` hoặc cam `#FF8A3D` (2 hãng giả định phân biệt) |
| KOL/Food Reviewer (ARC-06) | Trang phục thời trang nổi bật hơn NPC thường, luôn kèm điện thoại/gimbal quay video | Màu sắc cá nhân hóa nổi bật, không trùng công sở |
| NPC khách hàng thường | Trang phục đời thường đa dạng theo khu vực kinh tế (§2.4): công sở ở CBD, trẻ trung ở khu Đại học, gia đình ở khu Dân cư | Theo khu vực |

### 5.4. Ngân sách nhân vật & hệ thống crowd (đối chiếu §8.1/§8.3 Tech Lead)

| Tầng hiển thị NPC | Số lượng đồng thời mục tiêu | Yêu cầu asset tương ứng |
| :--- | :--- | :--- |
| Agent đầy đủ (trong 1 cửa hàng đang quan sát) | 40-150 (Min/Recommended, §8.1) | Rig đầy đủ + animation cá nhân + thanh cảm xúc |
| Cohort theo lô (ngoài tầm nhìn, cửa hàng mở) | 200-500 lô (§8.3) | Không cần rig cá nhân — mesh instance tối giản, không animation riêng, chỉ di chuyển theo path đơn giản |
| Analytic (không ai quan sát) | Không hiển thị | Không cần asset hình ảnh — chỉ tồn tại trong ledger |

**Quy tắc chuyển tầng không phá vỡ hình ảnh:** khi một cửa hàng chuyển từ Cohort sang Agent đầy đủ (người chơi bắt đầu quan sát), NPC phải "hiện ra" bằng hiệu ứng fade-in nhẹ (0.3s), không spawn giật cục giữa khung hình.

### 5.5. Hệ thống tùy biến thương hiệu (Brand Customization)

Người chơi đặt tên/logo thương hiệu (theo PHẦN 3 Bước 5 kịch bản gốc — menu/định giá) phải phản chiếu vào không gian 3D:

| Điểm chạm | Tùy biến được |
| :--- | :--- |
| Biển hiệu mặt tiền | Logo + tên quán (text injection vào texture emissive, §7.2.A) |
| Đồng phục nhân viên Full-time/Part-time | Màu chủ đạo theo bảng màu thương hiệu người chơi chọn (giới hạn 2 màu + 1 logo nhỏ để không vượt ngân sách texture atlas chung) |
| Túi/hộp giao hàng (F&B/Retail/E-commerce) | Logo nhỏ in trên túi giữ nhiệt của shipper khi giao đơn của quán đó |
| Data wall (SaaS) | Logo công ty + tên gói subscription hiển thị trên dashboard diegetic |

---

## 6. CAMERA & UI TRONG KHÔNG GIAN 3D

### 6.1. Hai góc nhìn và quy tắc chuyển đổi

| Góc nhìn | Khi dùng | Quy tắc chuyển đổi |
| :--- | :--- | :--- |
| **First-Person** | Đi lại ngoài phố, đứng quầy phục vụ, đàm phán trực tiếp với NPC/người chơi khác, trải nghiệm Player-as-Customer (PHẦN 7.2) | Mặc định khi nhân vật đứng/di chuyển trong không gian mở hoặc trong cửa hàng ở vai trò vận hành trực tiếp |
| **Isometric Tactical View** | Thiết kế mặt bằng (PHẦN 3 Bước 3), quan sát luồng khách toàn cửa hàng, AR Market Lens toàn khu phố | Kích hoạt bằng phím tắt riêng (không tự động), camera nâng lên góc 35-45°, giữ nguyên vị trí nhân vật hiện tại làm điểm neo |

**Quy tắc chuyển đổi cụ thể:**
1. Chuyển đổi có **transition mượt 0.4-0.6 giây** (camera lerp vị trí + góc, không cắt cứng) để không gây mất phương hướng.
2. Trong Isometric, nhân vật người chơi vẫn hiển thị (không ẩn) như một token nhỏ trên mặt bằng — để duy trì cảm giác "vẫn đang ở đó", không tách rời khỏi cơ thể vật lý.
3. Khi đang đàm phán/tương tác hội thoại với NPC hoặc người chơi khác, **hệ thống khóa về First-Person** bắt buộc — không cho phép chuyển Isometric giữa cuộc đàm phán (giữ tính "trải nghiệm chân thực" theo định vị thể loại gốc).
4. Isometric chỉ khả dụng trong phạm vi cửa hàng/mặt bằng người chơi sở hữu hoặc đang xem (observer), không dùng để "do thám" không gian riêng của người chơi khác chưa cho phép xem báo cáo.

### 6.2. AR Market Lens — áp dụng cho địa lý thật (Brief #05)

Theo PHẦN 2.2 kịch bản gốc: khi bật AR Market Lens ở First-Person, đường phố hiện heat-map xanh-đỏ biểu thị mật độ người qua lại, độ tuổi, thu nhập, bán kính cạnh tranh.

**Yêu cầu bổ sung bắt buộc theo Brief #05 (DEC-064):** heat-map không được là giá trị ngẫu nhiên trang trí — phải **phản ánh đúng mật độ dân cư/mức sống thật theo quận/huyện đã nghiên cứu** (ví dụ bảng dữ liệu ở `00e_brief_dia_ly_thuc.md` Mục 3: TP.HCM Quận 1 mật độ ~4.292 người/km² (2019), Hà Nội ~2.398 người/km², Bắc Kinh Chaoyang mật độ/thu nhập theo nguồn NBS).

| Lớp heat-map | Màu | Nguồn dữ liệu tham chiếu |
| :--- | :--- | :--- |
| Mật độ người qua lại | Xanh dương `#4C9FD4` (thấp) → Vàng `#D4A24C` → Đỏ `#FF6B6B` (rất cao) | `Region` entity §16 Tech Lead — mật độ dân số + hệ số lưu lượng theo giờ/nhãn kinh tế (§2.4) |
| Thu nhập bình quân khu vực | Xanh lá nhạt (thấp) → Tím đậm (cao) — dải màu riêng, không trùng mật độ để tránh đọc nhầm | Dữ liệu chi phí sinh hoạt/GDP đầu người theo địa phương (Brief #05 Mục 3), gắn vào `Region` |
| Bán kính cạnh tranh | Vòng tròn viền cam `#F7A963` nét đứt quanh mỗi đối thủ (người chơi/NPC) cùng ngành | Tính từ vị trí thật các `Company` active trong `Region`, bán kính theo công thức TAM/phân bổ cầu của Chuyên gia Kinh tế |

**Nguyên tắc triển khai:** mỗi `Region` (node quận/huyện thật) phải có giá trị mật độ/thu nhập **neo vào bảng tham số đã kiểm chứng của Chuyên gia Kinh tế**, không hard-code theo cảm giác thiết kế. Khi một địa phương chưa có dữ liệu đã xác minh (nhiều địa phương Should/Won't ở Brief #05 Mục 3 vẫn ghi "Thấp — cần nghiên cứu thêm"), AR Market Lens hiển thị trạng thái "Đang khảo sát" (hoa văn chéo xám, không tô màu) thay vì bịa giá trị.

### 6.3. UI tối giản khi di chuyển trong thành phố (nhắc lại PHẦN 2.2, không đổi)

- Góc trên-trái: đồng hồ World Clock, thời tiết, Chỉ số Nhiệt thị trường — dùng đúng typography/màu UI Tablet (`JetBrains Mono` cho số liệu) để nhất quán xuyên suốt dù đặt trên nền 3D.
- Góc trên-phải: 3 con số sống còn (Cash on Hand/Net Profit/Economic Profit), nền panel bán trong mờ `#141A22` ở alpha 0.75 để không che khung cảnh 3D phía sau — đây là **điểm giao duy nhất** giữa 2 tông màu (tối-công nghệ của UI chèn lên tông ấm-đời thường của thế giới), cố ý giữ panel nhỏ, không full-screen, để ranh giới 2 tông luôn rõ.

### 6.4. Camera khi mở Máy tính bảng Quản trị (Tablet HUD)

Theo PHẦN 2.2 kịch bản gốc, nhân vật "rút máy tính bảng ra" — đây là **điểm chuyển tông màu dứt khoát duy nhất** của toàn trải nghiệm, khác với panel nhỏ ở §6.3:

1. Camera giữ nguyên First-Person nhưng zoom nhẹ vào tay nhân vật đang cầm Tablet (giống động tác xem điện thoại thật), nền 3D phía sau **làm mờ (depth-of-field nhẹ, không tắt hẳn)** để vẫn cảm nhận được đang ở trong không gian vật lý, không "teleport" vào một app riêng.
2. Màu màn hình Tablet **chiếm toàn bộ khung nhìn trung tâm** bằng bảng màu UI đã dựng (`#0A0E13`/`#141A22`), ánh sáng môi trường 3D phía sau dimm xuống ~40% để mắt người chơi tập trung vào dữ liệu — đây là lúc duy nhất 2 tông màu được phép "cắt" rõ ràng thay vì chỉ chồng lớp nhỏ.
3. Đóng Tablet trả camera về trạng thái First-Person/Isometric trước đó đúng vị trí, có transition fade 0.3s tương tự §6.1.

### 6.5. Hiển thị người chơi khác trong không gian chia sẻ (Multiplayer visual cues)

| Tình huống | Cách hiển thị |
| :--- | :--- |
| Người chơi khác đang vận hành quán của họ | Hiển thị như NPC vai trò chủ quán (trang phục tùy biến §5.5) nhưng có nhãn tên nổi nhỏ phía trên đầu khi người chơi hiện tại nhìn gần, màu nhãn tên khác NPC (viền sáng `#4C9FD4` để phân biệt "đây là người thật") |
| Người chơi khác đóng vai khách (Player-as-Customer, PHẦN 7.2) | Trang phục đời thường tự chọn, cùng nhãn viền `#4C9FD4`, đánh giá họ để lại có icon "người thật" khác icon review NPC (trọng số gấp 5 lần theo PHẦN 7.2) |
| Đối thủ đang mở quán cạnh tranh gần đó | Hiển thị bình thường trong thế giới; chỉ nổi bật khi bật AR Market Lens lớp Cạnh tranh (§6.2) |
| Người chơi offline (quán vẫn vận hành theo SOP, DEC-014) | NPC tạm thời đảm nhiệm vai trò chủ quán với **viền xám nhạt** thay viền xanh dương, báo hiệu "đang vận hành tự động, chủ không có mặt" |

---

## 7. ASSET LIST THEO MODULE, LOD VÀ ƯU TIÊN M0-M10

### 7.1. Hệ LOD 3 tầng (tuân theo Performance Budget §8 Tech Lead)

| Tầng LOD | Khi áp dụng | Ngân sách tương ứng (§8.1/§8.3 Tech Lead) |
| :--- | :--- | :--- |
| **LOD0 — Full detail** | Camera First-Person gần (<10m) hoặc Isometric đang focus cửa hàng đang quan sát | Agent đầy đủ (§8.3): FSM đầy đủ, mesh chi tiết, texture full res |
| **LOD1 — Trung bình** | 10-40m, hoặc NPC ở tầng Cohort | Giảm 50% triangle, texture atlas chung, tắt normal map phụ |
| **LOD2 — Billboard/Instance gộp** | >40m hoặc NPC/decor ở tầng Analytic (cửa hàng không ai quan sát) | Billboard 2D hoặc instance mesh cực đơn giản, không animation cá nhân |

**Quy tắc cứng:** mọi asset nhân vật/prop lặp lại (bàn ghế, NPC, kệ hàng) **bắt buộc có đủ 3 tầng LOD** trước khi được chấp nhận vào build — không có ngoại lệ, vì đây là điều kiện để đạt ngân sách draw call/triangle §8.1.

### 7.2. Danh sách nhóm asset theo module

#### A. Kiến trúc theo thành phố (Modular Kitbash)

| Nhóm asset | Số lượng ước tính (biến thể module) | LOD | Định dạng/kích thước texture | Ưu tiên mốc |
| :--- | :--- | :--- | :--- | :--- |
| Mặt tiền nhà ống TP.HCM (Quận 1 kính-bê tông) | 15 module mặt tiền + 5 biệt thự cổ | 3 tầng | FBX, texture atlas 2048×2048 (albedo+ORM) | **M0** |
| Mặt tiền nhà ống Hà Nội (phố cổ) | 18 module (đa dạng màu/mái ngói) + prop dây điện 6 biến thể | 3 tầng | FBX, atlas 2048×2048 | **M0-M1** |
| Biển hiệu neon modular (VI/EN, nhiều hình dạng) | 30 biến thể hình + hệ thống text injection động | 2 tầng (LOD2 = biển tắt neon, chỉ hình khối) | Texture riêng kênh emissive 1024×1024 | **M0-M1** |
| Mặt tiền văn phòng Chaoyang CBD Bắc Kinh | 12 module tháp kính + 4 sảnh đá granite | 3 tầng | FBX, atlas 2048×2048 | **M3** |
| Biển hiệu nóc nhà + sảnh logo (TQ) | 10 biến thể | 2 tầng | Emissive 1024×1024 | **M3** |
| Nhà xưởng/kho vận (dùng chung VN+TQ) | 8 module | 2 tầng (ít cần LOD0 vì ít camera gần) | Atlas 1024×1024 | **M1** (phục vụ ARC-04 Supplier) |
| Props đường phố dùng chung (cây, cột điện, thùng rác, xe máy/xe đạp/ô tô đậu) | ~40 prop | 3 tầng, instancing bắt buộc | Atlas chung 2048×2048 toàn bộ props | **M0** |

#### B. Nội thất theo ngành (Interior Kit)

| Nhóm asset | Số lượng ước tính | LOD | Ưu tiên mốc |
| :--- | :--- | :--- | :--- |
| Nội thất F&B tiêu chuẩn (bàn/ghế/quầy/bếp/máy pha — 2 cấp giá rẻ/cao cấp theo PHẦN 3 Bước 3) | 25 món × 2 cấp = 50 | 3 tầng | **M0-M1** |
| Kệ hàng + tủ lạnh kính + quầy thu ngân Retail | 15 món | 2-3 tầng | **M7** |
| Ghế/giường/máy tập Dịch vụ cá nhân (3 biến thể salon/spa/gym) | 20 món | 2-3 tầng | **M8** |
| Kệ pallet, băng chuyền, xe nâng, bàn đóng gói E-commerce | 12 món | 2 tầng (kho ít cần LOD0 chi tiết) | **M9** |
| Bàn làm việc mở, data wall/TV diegetic, ghế văn phòng SaaS | 10 món + 1 hệ thống data-wall render-texture động | 2-3 tầng (data wall luôn LOD0 khi có observer vì là "mặt tiền thông tin", §3.2) | **M10** |

#### C. Nhân vật (Character Kit)

| Nhóm asset | Số lượng ước tính | LOD | Ưu tiên mốc |
| :--- | :--- | :--- | :--- |
| Rig cơ bản + bộ animation chuẩn (đi/chạy/đứng chờ/giậm chân/bỏ đi/gật đầu) | 1 rig dùng chung + 12 animation clip | — (rig, không LOD riêng) | **M0** |
| Trang phục NPC khách theo khu vực kinh tế (CBD/Đại học/Dân cư) × VN/TQ | 4 khu × 2 quốc gia × 6 biến thể = 48 outfit | 3 tầng | **M0 (VN) / M3 (TQ)** |
| Trang phục vai trò (nhân viên/quản lý/chủ quán đồng phục, nhà đầu tư, chủ nhà, thanh tra, shipper, KOL) | 8 bộ vai trò × 2-3 biến thể = ~20 | 3 tầng | **M0-M2** (thanh tra/KOL có thể lùi M2) |
| Thanh cảm xúc nổi đầu NPC (4 trạng thái §5.2) | 1 hệ thống sprite/billboard động | LOD2 luôn (billboard) | **M0** |

#### D. Hiệu ứng (VFX Kit)

| Nhóm asset | Số lượng ước tính | LOD | Ưu tiên mốc |
| :--- | :--- | :--- | :--- |
| Khói bếp (2 cấp màu theo chất lượng nguyên liệu §4.1) | 2 particle system pool chung | LOD2 (particle luôn billboard-based, nhẹ) | **M0** |
| Mưa + mặt ướt phản chiếu + vũng nước | 1 hệ thống toàn cục (weather system) | — | **M1** |
| Ánh sáng giờ vàng/đêm (light rig theo §1.3) | 1 hệ thống Time-of-Day chung | — | **M0** |
| Hiệu ứng "mở rộng văn phòng" SaaS (thi công nhanh khi MRR tăng, §4.1) | 1 hiệu ứng transition prop | — | **M10** |

#### E. UI 3D / Diegetic HUD

| Nhóm asset | Số lượng ước tính | LOD | Ưu tiên mốc |
| :--- | :--- | :--- | :--- |
| Bảng đặt lịch treo tường (Dịch vụ cá nhân) | 3 biến thể | 2 tầng | **M8** |
| Data wall render-texture (SaaS, MRR/Churn/Runway) | 1 hệ thống dùng chung, bind trực tiếp `KpiSnapshot.BurnBased` | LOD0 khi có observer, tắt render khi không ai nhìn (tiết kiệm GPU) | **M10** |
| Biển "Cho thuê" mặt bằng (Bước 1 kịch bản gốc) | 3 biến thể VN + 2 biến thể TQ (song ngữ) | 3 tầng | **M0** |
| AR Market Lens overlay (heat-map shader toàn cảnh, §6.2) | 1 hệ thống shader + dữ liệu `Region` | — (full-screen effect, không LOD) | **M1** (cơ bản) → **M3** (đủ dữ liệu TQ) |

### 7.3. Tổng hợp ưu tiên theo mốc (đối chiếu lộ trình M0-M10 hợp nhất)

| Mốc | Trọng tâm asset | Lý do khớp lộ trình |
| :--- | :--- | :--- |
| **M0-M1** | Kiến trúc TP.HCM Quận 1 + Hà Nội phố cổ, nội thất F&B, rig nhân vật + trang phục VN, VFX khói/ánh sáng cơ bản | Khớp Brief #05 Must M0-M2 và Brief #06 F&B Must M0-M6 |
| **M2** | Trang phục vai trò ARC-02/03/04 (đầu tư/chủ nhà/cung ứng), biển "Cho thuê" | Khớp 3 vị thế Must-have tối thiểu của Brief #01 |
| **M3** | Kiến trúc Chaoyang CBD Bắc Kinh, trang phục NPC TQ, AR Market Lens đủ dữ liệu TQ | Khớp "thị trường thứ 2 = Bắc Kinh" trong lộ trình hợp nhất §8 tổng hợp |
| **M4-M6** | Đà Nẵng/Hải Phòng/Hàng Châu/Thâm Quyến (Should), hiệu chỉnh cân bằng thị giác toàn shard | Khớp mở rộng địa phương Should |
| **M7** | Nội thất Retail/kệ hàng | Khớp Retail — ngành thứ 2 |
| **M8** | Nội thất Dịch vụ cá nhân, bảng đặt lịch diegetic | Khớp Dịch vụ cá nhân |
| **M9** | Kho vận E-commerce, màn hình funnel diegetic | Khớp E-commerce |
| **M10** | Văn phòng SaaS, data wall, hiệu ứng mở rộng/ánh sáng lạnh Runway | Khớp SaaS — ngành cuối, khác biệt nhất |

### 7.4. Quy cách xuất file cho outsource (bắt buộc kèm mọi đơn đặt asset)

| Hạng mục | Quy cách |
| :--- | :--- |
| Định dạng mesh | FBX 2020 hoặc mới hơn, đơn vị mét, trục Y-up |
| Định dạng texture | PNG (có alpha khi cần) nguồn, đóng gói runtime sang định dạng nén theo pipeline Tech Lead quyết (không phải quyết định của Designer) |
| Poly budget prop nhỏ (ghế/bàn/kệ đơn) | LOD0 ≤ 1.500 triangle, LOD1 ≤ 600, LOD2 = billboard 2 triangle |
| Poly budget mặt tiền module (1 đơn vị nhà) | LOD0 ≤ 6.000 triangle, LOD1 ≤ 2.500, LOD2 ≤ 400 |
| Poly budget nhân vật (rig đầy đủ) | LOD0 ≤ 8.000 triangle, LOD1 ≤ 3.000, LOD2 = billboard/instance tối giản |
| Số lượng bone rig nhân vật | ≤ 45 bone (không tính finger bone chi tiết — tay dùng pose đơn giản vì NPC không cần cầm nắm tinh vi) |
| Kênh texture bắt buộc | Albedo + ORM gộp (Occlusion-Roughness-Metallic 1 texture 3 kênh) + Emissive riêng cho biển hiệu/đèn |
| Kích thước texture tối đa theo nhóm | Kiến trúc/mặt tiền: 2048×2048; prop nhỏ/nhân vật: 1024×1024; billboard LOD2: 256×256 |
| Naming convention | `<Thanhpho hoac Nganh>_<LoaiAsset>_<TenMon>_LOD<0-2>` (ví dụ `HaNoi_Facade_NhaOng01_LOD0`) |
| Quy tắc animation nhân vật | Clip riêng, không bake vào 1 timeline dài; tên clip khớp trạng thái ở §5.2/§4 (ví dụ `Wait_Impatient`, `Leave_Disappointed`) |

---

## 8. THIẾT KẾ 2 MÀN HÌNH UI MỚI (Wireframe mô tả)

Hai màn hình dưới đây **chưa tồn tại** trong bộ 6 màn hình "Management Tablet" đã dựng (xem Mục metadata). Mô tả ở mức wireframe văn bản + ASCII để chủ dự án tự dựng tương tác bằng công cụ Design; không kèm code/HTML.

### 8.1. Màn "Chọn Mô hình Kinh doanh" (bước đầu tiên tuyệt đối, DEC-070)

**Vai trò:** đây là màn hình đầu tiên người chơi thấy trước cả Bước 1 "Khảo sát Thực địa" của kịch bản gốc — quyết định toàn bộ UI/công thức/HUD sau đó (Brief #06 DEC-070).

**Tông màu:** dùng nguyên bảng UI Tablet (nền `#0A0E13`, panel `#141A22`) vì đây là màn hình hệ thống/thiết lập, không phải không gian 3D sống.

```
┌──────────────────────────────────────────────────────────────────────┐
│  CAPITAL PULSE 3D            [VI | EN]              [VND | USD ▾]    │
│                                                                        │
│            CHỌN MÔ HÌNH KINH DOANH CỦA BẠN                           │
│       "Mỗi ngành dạy một bài học khởi nghiệp khác nhau."             │
│                                                                        │
│  ┌────────────┐ ┌────────────┐ ┌────────────┐ ┌────────────┐ ┌──────┐│
│  │  [icon]    │ │  [icon]    │ │  [icon]    │ │  [icon]    │ │[icon]││
│  │  F&B       │ │  RETAIL/   │ │  DỊCH VỤ   │ │  E-COMMERCE│ │ TECH/││
│  │            │ │  TIỆN LỢI  │ │  CÁ NHÂN   │ │            │ │ SAAS ││
│  │ ✓ MỞ KHÓA  │ │ 🔒 Mốc M7  │ │ 🔒 Mốc M8  │ │ 🔒 Mốc M9  │ │🔒 M10││
│  │            │ │            │ │            │ │            │ │      ││
│  │ "Lãi góp & │ │ "Tồn kho & │ │ "Công suất │ │ "Chuyển đổi│ │"Đốt  ││
│  │ Hòa vốn"   │ │ Vòng quay" │ │ không phải │ │ traffic    │ │tiền &││
│  │            │ │            │ │ bán thêm"  │ │ thành đơn" │ │Runway││
│  │ [ CHỌN ]   │ │ [ KHÓA ]   │ │ [ KHÓA ]   │ │ [ KHÓA ]   │ │[KHÓA]││
│  └────────────┘ └────────────┘ └────────────┘ └────────────┘ └──────┘│
│                                                                        │
│  Thẻ đang xem: F&B — Lãi góp & Điểm hòa vốn                          │
│  ┌──────────────────────────────────────────────────────────────┐   │
│  │ Bạn sẽ học: Contribution Margin, Break-Even Point, Cash       │   │
│  │ Conversion Cycle. Vốn khởi điểm tối đa 1.000.000.000 VNĐ.      │   │
│  │ Đơn vị kinh tế: lãi góp trên mỗi đơn hàng.                     │   │
│  │                                                 [ XÁC NHẬN ▶ ] │   │
│  └──────────────────────────────────────────────────────────────┘   │
└──────────────────────────────────────────────────────────────────────┘
```

**Chi tiết hành vi/visual:**
- 5 thẻ ngang hàng, thẻ khóa hiển thị mờ 60% opacity + icon khóa `🔒` màu vàng đồng `#D4A24C`, kèm nhãn mốc mở khóa cụ thể (M7/M8/M9/M10) lấy đúng từ lộ trình §8 bản tổng hợp — không hiển thị "Sắp ra mắt" mơ hồ.
- Thẻ F&B duy nhất có viền sáng `#3DD68C` (xanh lãi) báo hiệu đây là lựa chọn Must-have khả dụng.
- Khi hover/chọn 1 thẻ (dù khóa), panel dưới hiển thị preview câu trích dẫn bài học trung tâm của ngành đó (lấy từ Brief #06 Mục 2/4) — cho người chơi thấy trước lộ trình dài hạn của game dù chưa chơi được.
- Nút "XÁC NHẬN" chỉ active cho F&B ở giai đoạn hiện tại; với thẻ khóa, nút đổi thành "KHÓA" không bấm được, hover hiện tooltip giải thích điều kiện mở khóa (ví dụ "Mở khi server đạt Mốc M7").
- Góc trên: chuyển đổi VI/EN và VND/USD hiển thị ngay từ màn hình đầu tiên (đồng bộ 2 brief đa ngôn ngữ/đa tiền tệ).

### 8.2. Màn "Khảo sát Thực địa" (Bước 1 kịch bản gốc, bản đồ địa lý thật + heat-map)

**Vai trò:** thay thế bản đồ hư cấu bằng bản đồ địa danh thật (DEC-065), nơi người chơi chọn quận/huyện cụ thể trước khi bước vào First-Person đi khảo sát mặt bằng.

**Tông màu:** nền bản đồ dùng tông ngoài-đời (xem §1.2: vỉa hè `#B8B2A6`, mặt đường `#3A3D42`) để phân biệt với màn chọn ngành thuần UI ở §8.1; lớp heat-map và panel thông tin vẫn dùng mã màu UI Tablet để giữ nhất quán đọc dữ liệu.

```
┌──────────────────────────────────────────────────────────────────────┐
│ ◀ Quay lại        KHẢO SÁT THỰC ĐỊA — TP. HỒ CHÍ MINH      [VI|EN]   │
│                                                                        │
│  Lớp hiển thị: [●Mật độ dân cư] [○Thu nhập BQ] [○Cạnh tranh]         │
│                                                                        │
│  ┌──────────────────────────────────────────────────────────┐ ┌────┐│
│  │                                                            │ │Q.1 ││
│  │     [BẢN ĐỒ TP.HCM — ranh giới quận/huyện thật]           │ │info││
│  │                                                            │ │    ││
│  │   ▓▓▓▓ Quận 1  (đỏ đậm = mật độ rất cao)                   │ │Mật ││
│  │   ▒▒▒▒ Quận 3                                              │ │độ: ││
│  │   ░░░░ Quận Bình Thạnh                                     │ │4.292││
│  │   ▪▪▪▪ TP. Thủ Đức  (khu Đại học/Sáng tạo)                │ │ngư.││
│  │                                                            │ │/km²││
│  │     [đối thủ: ● chấm cam = công ty đối thủ đang hoạt động]│ │    ││
│  │                                                            │ │Chi ││
│  │                                                            │ │phí:││
│  │                                                            │ │Cao ││
│  │                                                            │ │nhất││
│  │                                                            │ │miền││
│  │                                                            │ │Nam ││
│  └──────────────────────────────────────────────────────────┘ └────┘│
│                                                                        │
│  Đã chọn: Quận 1 — Phường Bến Nghé                                   │
│  [ĐI BỘ KHẢO SÁT (First-Person) ▶]   [XEM MẶT BẰNG TRỐNG (12) ]      │
└──────────────────────────────────────────────────────────────────────┘
```

**Chi tiết hành vi/visual:**
- Bản đồ dùng ranh giới hành chính thật đã chốt theo Brief #05 (sau sáp nhập 2025, theo DEC quyết định ở bản tổng hợp §3), tên quận/huyện/phường là tên thật — không hư cấu hóa cấp quận, chỉ tên tuyến phố/cửa hàng cụ thể mới được hư cấu hóa nhẹ (theo DEC-065 Mục 4 Brief #05).
- 3 nút chuyển lớp heat-map ở trên cùng loại trừ lẫn nhau (radio), đúng 3 lớp đã định nghĩa ở §6.2 bảng heat-map (mật độ/thu nhập/cạnh tranh) — không hiển thị chồng nhiều lớp cùng lúc để tránh rối mắt.
- Quận/huyện chưa có dữ liệu xác minh (ví dụ nhiều địa phương "Thấp — cần nghiên cứu thêm" ở Brief #05 Mục 3) tô bằng hoa văn chéo xám `#5A5F66`, không tô theo thang màu, đúng nguyên tắc "không bịa số" (DEC-064) đã nêu ở §6.2.
- Panel bên phải hiện số liệu thật của quận đang hover/chọn (mật độ, mức chi phí) kèm nhãn độ tin cậy nếu dữ liệu ở mức "Tham khảo" (ví dụ icon ⚠ nhỏ cạnh số liệu) — minh bạch với người chơi về độ chắc chắn dữ liệu, nhất quán với cách BA/Chuyên gia Kinh tế đã làm ở Brief #05.
- Chấm cam trên bản đồ đại diện công ty đối thủ (người chơi khác hoặc NPC) đang hoạt động trong khu vực, mật độ chấm cũng là một tín hiệu heat-map ngầm (không cần bật lớp Cạnh tranh mới thấy có đối thủ tồn tại, chỉ cần bật lớp đó mới thấy bán kính ảnh hưởng chi tiết).
- Nút "ĐI BỘ KHẢO SÁT" chuyển sang First-Person đúng tại vị trí quận đã chọn trên bản đồ (bám quy tắc camera §6.1); nút "XEM MẶT BẰNG TRỐNG" mở danh sách rút gọn không cần đi bộ, dành cho người chơi muốn khảo sát nhanh.

### 8.3. Ghi chú nghiệm thu nhanh cho người dựng tương tác (cả 2 màn hình)

Để chủ dự án tự dựng bằng công cụ Design mà không bỏ sót ý đồ, checklist tối thiểu cần đạt:

**Màn Chọn Mô hình Kinh doanh:**
- [ ] 5 thẻ hiển thị đúng thứ tự F&B → Retail → Dịch vụ cá nhân → E-commerce → SaaS (khớp lộ trình M0-M10).
- [ ] Thẻ khóa hiển thị đúng mốc cụ thể (M7/M8/M9/M10), không dùng chữ mơ hồ.
- [ ] Mỗi thẻ có câu trích dẫn bài học trung tâm đúng theo Brief #06 Mục 2/4 (không tự sáng tác câu khác).
- [ ] Chuyển đổi VI/EN và VND/USD hoạt động ngay từ màn hình đầu tiên, không chờ vào game mới đổi được.

**Màn Khảo sát Thực địa:**
- [ ] Ranh giới hành chính dùng đúng quyết định "trước/sau sáp nhập 2025" mà chủ dự án/BA đã chốt (Brief #05 Mục 6 #1) — Designer không tự quyết định này.
- [ ] 3 lớp heat-map loại trừ lẫn nhau, đúng 3 lớp đã định nghĩa ở §6.2, không tự thêm lớp thứ 4.
- [ ] Quận/huyện chưa có dữ liệu xác minh hiển thị hoa văn chéo xám, tuyệt đối không tô màu suy diễn.
- [ ] Panel thông tin có nhãn độ tin cậy (⚠ Tham khảo) khi dữ liệu chưa ở mức Official, đồng bộ với cách Chuyên gia Kinh tế/BA đã đánh dấu ở Brief #05 Mục 3.

---

## 9. BẢNG MÀU TỔNG HỢP TRA CỨU NHANH (Quick Color Reference)

Tổng hợp mọi mã hex đã dùng trong tài liệu này ở một bảng duy nhất, để Designer/outsource không phải lật nhiều mục khi cần tra lại:

| Mã màu | Hex | Ý nghĩa/vị trí dùng |
| :--- | :--- | :--- |
| Nền UI Tablet | `#0A0E13` | Màn hình Tablet, màn Chọn Mô hình Kinh doanh (§8.1) |
| Panel UI Tablet đậm | `#141A22` | Panel báo cáo, panel HUD góc phải (§6.3) |
| Panel UI Tablet nhạt | `#1B2330` | Panel phụ, thẻ bị khóa |
| Vàng đồng accent | `#D4A24C` | Accent UI, cảm xúc "chờ bình thường" NPC, icon khóa |
| Xanh dương accent | `#4C9FD4` | Accent UI, viền nhãn tên người chơi thật (§6.5), heat-map mật độ thấp |
| Xanh lãi | `#3DD68C` | Cảm xúc "hài lòng" NPC, viền thẻ F&B mở khóa |
| Đỏ lỗ | `#FF6B6B` | Cảm xúc "thất vọng" NPC, heat-map mật độ rất cao |
| Trời ban ngày | `#8FC7E8` → `#FFFFFF` | Gradient chân trời chuẩn |
| Trời giờ vàng | `#F7A963` → `#FFD9A0` | Hoàng hôn 17:00-18:30 |
| Trời đêm | `#1B2340` + ánh `#FFB357` | Ban đêm đô thị |
| Mặt đường | `#3A3D42` | Universal mọi thành phố |
| Vỉa hè VN | `#B8B2A6` | TP.HCM, Hà Nội |
| Vỉa hè TQ | `#C7C9CC` | Bắc Kinh |
| Gạch đỏ truyền thống | `#8C4A3A` – `#A66650` | Hà Nội, tường cũ |
| Kính văn phòng VN | `#4C7A8C` | TP.HCM CBD |
| Kính văn phòng TQ | `#3E6A86` | Bắc Kinh CBD |
| Ngói đỏ Hà Nội | `#7A3B2E` | Mái nhà phố cổ |
| Neon TP.HCM | `#FF4DA6` / `#39E676` / `#FFB23E` | Biển hiệu CBD |
| Đồng phục Thanh tra | `#1E3A5F` | NPC vai trò tuân thủ |
| Shipper hãng 1 / hãng 2 | `#39C46B` / `#FF8A3D` | Phân biệt 2 hãng giao hàng giả định |
| Khói bếp rẻ/kém | `#6B6660` | Nguyên liệu giá rẻ (§4.1) |
| Khói bếp cao cấp | `#E8E4DC` | Nguyên liệu cao cấp (§4.1) |
| Băng cảnh báo thanh lý | Vàng-đen sọc chuẩn | Giai đoạn 3 phá sản (§4.3) |

---

## 10. VIỆC CẦN CHỦ DỰ ÁN QUYẾT TRƯỚC KHI KHÓA TÀI LIỆU CHO OUTSOURCE

| # | Vấn đề | Đề xuất của Designer 3D | Có thể hoãn tới? |
| :-- | :--- | :--- | :--- |
| 1 | Ranh giới hành chính VN dùng trước/sau sáp nhập 2025 cho bản đồ Khảo sát Thực địa (§8.2) | Dùng sau sáp nhập 2025, khớp quyết định đã ghi ở bản tổng hợp Phase 1 §3 | Trước khi dựng bản đồ thật cho M0 |
| 2 | 2 hãng giao hàng giả định (màu `#39C46B`/`#FF8A3D`, §9) có cần đổi tên/màu để tránh trùng thương hiệu thật ngoài đời | Giữ màu trung tính, không dùng tên hãng thật | Trước M0, rủi ro pháp lý thấp nhưng nên chốt sớm |
| 3 | Mức độ tùy biến thương hiệu người chơi (§5.5) — có cho tự upload logo ảnh tự do hay chỉ chọn từ bộ icon có sẵn | Đề xuất bộ icon có sẵn ở MVP (kiểm soát được nội dung không phù hợp), mở upload tự do ở milestone sau có kiểm duyệt | Trước M2 (khi ARC-01 đầy đủ) |
| 4 | Ngân sách outsource thực tế (số lượng artist, thời gian) cho khối asset M0-M1 ở §7.3 | Cần Techlead/BA xác nhận nguồn lực dựng kiến trúc modular TP.HCM+Hà Nội trước M0 | Trước khi phát đơn hàng outsource đầu tiên |
| 5 | Có cần bản địa hóa riêng ánh sáng/màu trời cho mùa đông Hà Nội và Bắc Kinh (§2.5) ngay từ M0/M3, hay chỉ áp dụng ánh sáng chuẩn 1 mùa trước, thêm biến thể mùa sau | Đề xuất chỉ dựng 1 bộ ánh sáng chuẩn (không mùa) ở M0-M3, biến thể mùa đưa vào M6 cân bằng toàn shard | Trước M6 |

---

## 11. TÓM TẮT CHO CHỦ DỰ ÁN

1. **Định vị thị giác:** đô thị châu Á đương đại, ánh sáng tự nhiên, trung bình chi tiết — đối lập có chủ đích với tông tối-công nghệ của Máy tính bảng Quản trị, để người chơi luôn phân biệt "đang sống" và "đang quản trị".
2. **3 thành phố Must-have M0-M3** đã có đặc điểm kiến trúc/màu sắc cụ thể để nhận diện không cần đọc chữ: TP.HCM Quận 1 (kính+neon dày), Hà Nội phố cổ (nhà ống hẹp+dây điện), Bắc Kinh Chaoyang (đại lộ rộng+tháp kính góc cạnh).
3. **5 ngành kinh doanh** đã có ngôn ngữ không gian riêng; thử thách khó nhất — SaaS không có mặt tiền bán lẻ — giải quyết bằng "mặt tiền thông tin" (văn phòng kính nhìn vào + data wall diegetic + mật độ bàn làm việc làm ẩn dụ quy mô/sa thải).
4. **Hệ thống phản hồi trực quan** dùng lại đúng 4 mã màu cảm xúc của UI Tablet cho NPC, đảm bảo người chơi chỉ học một bộ ngôn ngữ màu duy nhất xuyên suốt game.
5. **Asset ưu tiên cao nhất cho M0-M2:** kiến trúc modular TP.HCM Quận 1 + Hà Nội phố cổ, nội thất F&B 2 cấp giá, rig nhân vật + animation chuẩn + trang phục NPC theo khu vực kinh tế VN, biển "Cho thuê", VFX khói bếp + ánh sáng theo giờ — đây là khối asset chặn toàn bộ M0-M2 của lộ trình hợp nhất, phải hoàn thành trước khi Bắc Kinh (M3) bắt đầu.
6. **2 wireframe mới** (Chọn Mô hình Kinh doanh; Khảo sát Thực địa) đã mô tả đủ chi tiết hành vi để chủ dự án tự dựng bằng công cụ Design, nối tiếp 6 màn hình Management Tablet đã có.
