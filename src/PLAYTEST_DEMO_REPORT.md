# Playtest Feedback Report — CAPITAL PULSE 3D Demo Console

**Người chơi thử:** 3 chân dung mô phỏng (P1 — sinh viên kinh tế; P2 — chủ quán thật; P3 — gamer mô
phỏng). Chơi qua terminal thật, có Postgres local thật, không đọc trước code nghiệp vụ
(`MarginBasedCalculator`, `LedgerSystem`) trước khi chơi — chỉ đọc đúng README trước khi chạy.

**Phạm vi đã chơi:** 3 phiên qua `dotnet run --project CapitalPulse.Demo` (stdin điều khiển, không
gõ tay, nhưng mô phỏng đúng luồng người dùng thật sẽ gõ):
1. Chỉ Lẩu Hà Nội — 5 "ngày", tỷ trọng Delivery tăng dần 10% → 20% → 40% → 60% → 80%.
2. Chỉ Ăn vặt Hà Nội — 5 "ngày", cùng chuỗi tỷ trọng Delivery 10% → 80%.
3. Cả hai công ty song song (chọn `[3]`) — 3 "ngày" ở 10%/60%/80% để so sánh trực tiếp hai bảng cạnh
   nhau trong cùng một màn hình, giống cách người dùng thật chắc chắn sẽ thử trước (so sánh ngay lập
   tức thay vì chạy 2 phiên tách rời).

---

## Nhật ký trải nghiệm theo mốc thời gian

**Phút 0 — khởi động:** Gõ đúng lệnh trong README, không cần cài thêm gì (Postgres + migration tự
chạy). Điểm cộng lớn: không có bước setup nào làm nản trước khi chạm được vào sản phẩm. Dòng
"Dang khoi tao 2 cong ty demo..." và "OK." trấn an được là mọi thứ đang chạy thật, không bị treo.

**Phút 1 — màn hình chọn công ty:** Rõ ràng, có số thứ tự, có tên kèm chú thích kỹ thuật
`(HotPot, deliverySuitability=Thấp)`. Đây là nơi P1 (sinh viên) khựng lại đầu tiên: "deliverySuitability"
là thuật ngữ nội bộ lộ ra màn hình — một người chơi bình thường sẽ không tự suy ra được "Thấp" nghĩa là
"không nên đẩy giao hàng", chỉ đoán được nhờ... đọc README trước (vốn không phải ai cũng làm).

**Phút 2 — ngày đầu tiên, nhập liệu:** 3 câu hỏi (Số đơn / %Giao hàng / %Mang đi) in dính liền nhau
trên cùng 1 dòng không xuống dòng rõ ràng trước khi bảng kết quả hiện ra (`So don hom nay (Enter = 20):
% don Giao hang (Enter = 40): % don Mang di/Takeaway (Enter = 10): +------------+...`). Khi gõ tay thật
(không redirect từ file), 3 câu hỏi dồn cục làm người chơi dễ bấm nhầm Enter cho câu hỏi tiếp theo thay
vì câu hỏi hiện tại — đây là điểm P2 (chủ quán, ít thời gian, không kiên nhẫn) chắc chắn sẽ than phiền
đầu tiên.

**Phút 3 — bảng kết quả ngày 1 (Delivery 10%):** %CM tổng 55.0% cho Lẩu, 53.2% cho Ăn vặt — khá gần
nhau, chưa có gì gây ấn tượng. Đây là baseline, chưa phải lúc "aha".

**Phút 5 — đẩy Delivery lên 60% cho cả hai, xem song song:** Đây là khoảnh khắc được kỳ vọng là "aha"
theo mục tiêu bài học — nhưng thực tế gây **hoang mang nhiều hơn là hiểu ra**:
- Lẩu: %CM tổng rơi từ 55.0% → 35.9% (giảm 19.1 điểm %), có dòng cảnh báo đỏ chữ to
  `[CANH BAO DEC-082]`.
- Ăn vặt: %CM tổng rơi từ 53.2% → 25.5% (giảm **27.7 điểm %** — giảm MẠNH HƠN Lẩu), **không có** cảnh
  báo nào.

Nhìn 2 bảng cạnh nhau, phản ứng tự nhiên của người chơi (cả 3 chân dung) là: *"Ủa, Ăn vặt mới là chỗ
càng giao hàng càng tệ, sao Ăn vặt lại không bị cảnh báo mà Lẩu lại bị?"* Mổ xẻ thêm số liệu kênh
Delivery riêng: %CM kênh Delivery của Lẩu là **20.6%**, còn %CM kênh Delivery của Ăn vặt chỉ **13.3%**
— tức là xét thuần theo con số hiển thị, kênh Delivery của Lẩu "lời hơn" (theo %) so với kênh Delivery
của Ăn vặt. Đây đi NGƯỢC câu chuyện nền "Lẩu không phù hợp giao hàng, Ăn vặt phù hợp giao hàng" mà
README đặt làm bài học trung tâm. Không có dòng giải thích nào trong demo nói tại sao Lẩu lại bị cảnh
báo trong khi %CM kênh Delivery của nó cao hơn Ăn vặt — người chơi phải tự suy luận hoặc tra README mới
biết đây là do ngưỡng CỐ ĐỊNH 40% chỉ áp cho Lẩu (một luật nghiệp vụ đã chốt sẵn), chứ không phải do
%CM/CM tuyệt đối tự thân "kể chuyện" ra điều đó.

→ Đây là **điểm gãy quan trọng nhất** của phiên chơi: bài học không "ngấm" qua trải nghiệm số liệu, mà
chỉ "ngấm" qua một dòng cảnh báo text cố định — nếu bỏ dòng cảnh báo đi, người chơi hoàn toàn không tự
suy ra được kết luận đúng từ bảng số, thậm chí có thể rút ra kết luận NGƯỢC.

**Phút 8 — đẩy tiếp lên 80% cho cả hai:** %CM Lẩu còn 28.3%, Ăn vặt còn 18.7%. Xu hướng giảm tuyến
tính, dễ đoán trước, không có bất ngờ hay "điểm gãy" (breakpoint) nào trong đường cong — tức là về mặt
cảm giác chơi, không có cảm giác "vượt ngưỡng thì rơi xuống vực", chỉ là một đường dốc đều đều. Với vai
P3 (gamer thích tối ưu), đây là chỗ nhàm nhất: không có cơ chế rủi ro/thưởng nào khác ngoài một con số
giảm dần, không có lựa chọn chiến thuật nào để "thắng" ngoài việc đừng tăng %Delivery.

**Phút 10 — kết thúc phiên, gõ `q`:** Thoát êm, có nhắc dữ liệu vẫn còn trong Postgres. Không có tổng
kết/điểm số cuối cùng nào ("bạn đã làm tốt/tệ ra sao qua 5 ngày") — với P1 và P3 vốn quen cảm giác
"thắng/thua" của game, đây là chỗ hụt hẫng nhẹ, thấy giống đang chạy một script báo cáo hơn là chơi
một ván game.

---

## Điểm tốt (giữ người chơi lại)

1. **Không có rào cản kỹ thuật nào trước khi chạm vào gameplay** — chạy đúng 1 lệnh, không phải tự
   setup Postgres/migration tay. Với P2 (ít thời gian) đây là yếu tố sống còn để không bỏ ngay phút
   đầu.
2. **Số liệu nhất quán, không "nhảy" vô lý giữa các ngày cùng input** — chạy lại với cùng %Delivery
   luôn ra đúng cùng 1 con số CM/đơn, tạo cảm giác tin tưởng "đây là số thật, không phải random cho
   vui".
3. **Dòng cảnh báo đỏ (`[CANH BAO DEC-082]`) là điểm nhấn thị giác tốt** — giữa một rừng số, đây là
   dòng duy nhất "nói chuyện" trực tiếp với người chơi bằng ngôn ngữ gần người thường, không chỉ là
   bảng số.
4. **Bảng "xu hướng" tích lũy theo ngày** giúp nhìn ra đường cong giảm dần mà không cần tự ghi chép lại
   — đỡ phải tra cứu/tính tay.
5. **Chế độ "cả hai" (`[3]`) cho so sánh trực tiếp cạnh nhau** là trải nghiệm tốt nhất trong 3 phiên đã
   chơi — chỉ tiếc là chính việc so sánh này lại làm lộ ra mâu thuẫn ở mục điểm cần cải thiện #1 bên
   dưới.

## Điểm cần cải thiện (ưu tiên theo mức ảnh hưởng tới lần chủ dự án tự chạy đầu tiên)

1. **[Quan trọng nhất] Bài học cốt lõi không tự "ngấm" qua số liệu, thậm chí số liệu gây hiểu lầm
   ngược lại.** Khi đặt 2 bảng Delivery cạnh nhau, %CM kênh Delivery của Lẩu (20.6%) cao hơn Ăn vặt
   (13.3%), và %CM tổng của Ăn vặt rơi mạnh hơn Lẩu khi cùng tăng %Delivery — một người chơi không đọc
   trước README hoàn toàn có thể kết luận ngược: "Ăn vặt mới là chỗ sợ giao hàng, Lẩu thì ổn". Chỉ có
   dòng cảnh báo cố định (gắn cứng cho Lẩu) mới "cứu" được kết luận đúng, chứ bản thân con số không tự
   kể câu chuyện đó. Đây là cảm giác "số liệu nhảy không giải thích được tại sao" mà nhiệm vụ đã cảnh
   báo trước — và nó xảy ra đúng như vậy khi chơi thật.
2. **Prompt nhập liệu 3 câu hỏi dồn cục trên 1 dòng, không tách dòng rõ ràng** trước khi bảng kết quả
   hiện ra — dễ gây bấm nhầm khi gõ tay thật (không phải vấn đề khi dùng input redirect, nhưng chủ dự
   án gõ tay sẽ gặp ngay).
3. **Thuật ngữ nội bộ lộ ra UI người chơi** (`deliverySuitability=Thap/Cao`, `%%CM`, các mã
   `DEC-082`/`US-098` trong dòng cảnh báo) — người không rành kế toán/dự án sẽ không hiểu các mã này
   là gì, chỉ đọc được phần tiếng Việt thường đi kèm. Không nguy hiểm nhưng gây cảm giác "đây là log
   debug" hơn là "đây là game".
4. **Không có tổng kết/đánh giá cuối phiên** (ví dụ: bạn đã giữ %CM trung bình bao nhiêu, có bao nhiêu
   ngày vượt ngưỡng) — kết thúc bằng dòng kỹ thuật "Dữ liệu đã ghi vẫn còn trong Postgres" thay vì một
   câu chốt mang tính người chơi ("Hôm nay cậu đã làm tốt/chưa tốt ra sao"). Làm giảm cảm giác "mình
   vừa chơi xong một ván", tăng cảm giác "mình vừa chạy xong một script".
5. **Đường cong %CM giảm tuyến tính đều, không có cảm giác "vượt ngưỡng là rơi mạnh"** — về mặt cảm xúc
   chơi, ngưỡng 40% hiện tại chỉ là một dòng chữ xuất hiện thêm, không đi kèm một cú rơi số liệu bất
   thường tại đúng điểm đó để người chơi "cảm" được ranh giới nguy hiểm, chỉ thấy nó "khó hơn dần đều"
   suốt từ ngày 1.

## Khó-nhưng-hấp-dẫn vs. khó-vì-thiếu-thông-tin

- Việc phải tự tính xem "tăng Delivery thì mất bao nhiêu CM" là dạng khó **hấp dẫn** nếu được trình bày
  đúng (kiểu bài toán tối ưu) — nhưng ở bản demo này nó rơi vào khó **vì thiếu thông tin**: không có
  bước nào trong lúc chơi giải thích tại sao %CM kênh Delivery lại thấp hơn Dine-in (chi phí gì khác
  nhau), nên người chơi chỉ thấy "số giảm" chứ không xây dựng được mô hình nhân quả trong đầu.
- Thuật ngữ `deliverySuitability` và các mã quyết định (`DEC-082`) thuộc dạng khó vì thiếu thông tin
  thuần túy (rò rỉ thuật ngữ nội bộ), không mang lại giá trị học tập nào.

## Đo lường nhanh

- **Thời gian tới khoảnh khắc "aha" đầu tiên:** không đạt được một cách chắc chắn trong cả 3 phiên —
  gần nhất là lúc thấy dòng cảnh báo đỏ xuất hiện (~phút 5), nhưng đó là "aha vì bị bảo trước", không
  phải "aha vì tự hiểu ra từ số liệu".
- **Số lần phải tra cứu/đọc lại README hoặc suy luận thêm ngoài màn hình chơi:** ít nhất 2 lần quan
  trọng — (1) hiểu `deliverySuitability` là gì, (2) giải thích vì sao %CM kênh Delivery của Lẩu cao hơn
  Ăn vặt mà Lẩu vẫn là bên bị cảnh báo.
- **Mức độ muốn chơi lại:** P2 (chủ quán) nhiều khả năng dừng sau phiên đầu vì không thấy liên hệ trực
  tiếp tới vận hành thật của họ (không có chi phí nhân sự, mặt bằng, giờ cao điểm...). P1 và P3 có thể
  thử thêm 1-2 phiên nữa vì tò mò muốn "phá" ngưỡng cảnh báo, nhưng sẽ nhạt dần vì không có cơ chế mới
  xuất hiện sau ngày đầu — mọi "ngày" sau đó chỉ là lặp lại đúng 1 kiểu tương tác.

## Kết luận

Bản demo **đủ để chủ dự án "cảm" được là lõi tính toán chạy thật, có nối Postgres, không bịa số, và
luồng nhập liệu cơ bản hoạt động** — mục tiêu kỹ thuật ở mức M0-M1 đạt được. Nhưng về mục tiêu thiết kế
("bài học trung tâm của Brief #07 phải ngấm qua trải nghiệm"), bản demo **chưa đủ**: khi tự chơi và so
sánh 2 công ty cạnh nhau — đúng kịch bản tự nhiên nhất một người mới sẽ thử — con số có thể dẫn tới kết
luận ngược với bài học dự kiến, và chỉ được "chữa" bởi một dòng cảnh báo cố định gắn cứng cho một công
ty, chứ bản thân cơ chế tính CM không tự kể được câu chuyện "tại sao Lẩu không hợp giao hàng". Khuyến
nghị chủ dự án nên tự chơi ít nhất kịch bản so sánh song song (chọn `[3]`, đẩy cả hai công ty lên
60-80% Delivery cùng lúc) trước khi trình diễn cho người ngoài xem, để tự đánh giá xem mức độ "ngấm"
này có chấp nhận được cho giai đoạn hiện tại hay cần bổ sung thêm diễn giải trong lúc chơi.
