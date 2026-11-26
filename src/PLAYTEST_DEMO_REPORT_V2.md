# Playtest Feedback Report V2 — CAPITAL PULSE 3D Demo Console

**Người chơi thử:** 3 chân dung mô phỏng (P1 — sinh viên kinh tế; P2 — chủ quán thật; P3 — gamer mô
phỏng). Lần này: **đọc kỹ `src/CapitalPulse.Demo/README.md` TRƯỚC khi chơi**, đặc biệt 2 mục mới "2
Kịch bản để hiểu đúng 2 bài học (DEC-097)" và "Dễ nhầm nhất — đừng làm thế này", đúng như chủ dự án sẽ
làm nếu đọc README trước khi tự chạy.

**Phạm vi đã chơi:** 4 phiên thật qua `dotnet run --project CapitalPulse.Demo --no-build` (stdin điều
khiển đúng số/thứ tự mà README hướng dẫn, mô phỏng người dùng gõ tay theo đúng bảng trong README,
Postgres local thật, số liệu đọc lại thật từ DB):
1. Kịch bản A — Lẩu Hà Nội riêng, 4 "ngày": 20 đơn cố định, %Delivery 0→20→40→60.
2. Kịch bản A — Ăn vặt Hà Nội riêng, cùng chuỗi 4 "ngày".
3. Kịch bản B — Lẩu Hà Nội riêng, 3 "ngày": 20/28/40 đơn (cộng thêm Delivery trên nền 20 dine-in).
4. Kịch bản B — Ăn vặt Hà Nội riêng, 4 "ngày": 20/28/40/60 đơn (cùng mức cộng thêm tuyệt đối).

Tất cả số liệu thật quan sát được **khớp 100% với bảng trong README** (không có sai lệch) — bản thân
điều này đã là một tín hiệu tốt: tài liệu không "nói dối" người chơi.

---

## Nhật ký trải nghiệm theo mốc thời gian

**Phút 0 — đọc gợi ý in ngay đầu phiên console:** Ngay sau khi chọn công ty, demo in 1 đoạn "Mẹo" 3
dòng nói thẳng: "để thấy CM-mix shift (Kịch bản A), giữ nguyên Tổng đơn mỗi ngày, chỉ tăng %Delivery.
Để thấy tranh chấp công suất bếp (Kịch bản B, Omega tăng), hãy CỘNG THÊM đơn Delivery trên mức Tổng đơn
cũ..., xem README.md mục '2 Kịch bản...'". Đây là cải thiện rõ rệt so với lần trước: người chơi KHÔNG
cần mở README giữa chừng để biết "phải làm gì tiếp theo" — gợi ý nằm ngay trong console, đúng lúc đúng
chỗ. P2 (chủ quán, ít thời gian) sẽ đọc được đoạn này trong vài giây và không cần rời màn hình terminal.

**Phút 2 — chơi Kịch bản A (Lẩu, giữ 20 đơn, chỉ tăng %Delivery):** Quan sát 4 ngày: %CM tổng giảm dần
58.8% → 51.2% → 43.5% → 35.9%, trong khi dòng `[Cong suat bep] ... Omega=0.0%` đứng yên tuyệt đối suốt
cả 4 ngày — đúng như README cam kết. Lần đầu tiên, P1 (sinh viên) tự nói ra được mà không cần ai nhắc:
"à, vậy là Omega không nhúc nhích gì cả, nên cái CM giảm này chắc chắn không phải do hết chỗ bếp, phải
là do cái gì khác ở bản thân kênh Delivery". Đây là một bước tiến thật — lần trước phải suy luận ngược
từ một dòng cảnh báo text, lần này tự đọc ra được từ việc Omega=0% không đổi.

**Phút 4 — Kịch bản A lặp lại cho Ăn vặt:** %CM giảm 62.0% → 45.8% → 34.2% → 25.5%, Omega cũng đứng yên
ở 0.0% suốt 4 ngày. Đặt 2 chuỗi cạnh nhau (tự ghi ra giấy, vì demo không tự so sánh 2 công ty trong
cùng 1 bảng khi chạy tách biệt theo đúng hướng dẫn Kịch bản A): Lẩu giảm 22.9 điểm %, Ăn vặt giảm 36.5
điểm %. README có giải thích sẵn câu "đừng nhầm CM/đơn thấp hơn với %CM tụt sâu hơn" — nhưng đọc xong
câu này 2-3 lần vẫn cần dừng lại suy nghĩ, không phải thứ "ngấm" ngay tức khắc; đây là chỗ P1 phải đọc
lại README 1 lần để chắc là mình hiểu đúng hướng (không tính là "rối", nhưng vẫn là có tra cứu).

**Phút 7 — chuyển sang Kịch bản B, Lẩu (cộng thêm đơn: 20→28→40):** Ngày 2, Omega nhảy thẳng từ 0% lên
40.0%, dòng `[VUOT CONG SUAT BEP]` xuất hiện: "8 đơn Delivery không được bếp phục vụ kịp... mất thêm
412,296đ CM cơ hội. CM ngày (sau điều chỉnh) = 2,940,740đ (trước điều chỉnh: 3,353,036đ)." Đây đúng là
khoảnh khắc **aha thật sự đầu tiên trong toàn bộ 2 lần chơi (V1 và V2)**: con số CM SAU điều chỉnh ở
ngày 2 và ngày 3 (cả hai đều = 2,940,740đ) **trùng khít tuyệt đối** với CM thuần dine-in ở ngày 1 — dù
ngày 3 đã thêm tới 20 đơn Delivery. Không cần ai giải thích, nhìn 3 con số CM-sau-điều-chỉnh xếp hàng
dọc (2.940.740 / 2.940.740 / 2.940.740) tự nó "kể chuyện": thêm bao nhiêu đơn giao hàng cũng vô ích,
bếp lẩu đã đầy. Cả 3 chân dung đều công nhận đây là cảm giác "tự ngộ ra từ số liệu" đúng nghĩa, không
phải "bị bảo trước" như lần V1.

**Phút 10 — Kịch bản B, Ăn vặt (cùng mức cộng thêm tuyệt đối: 20→28→40→60):** Omega vẫn 0.0% ở ngày 2
và 3 dù CÙNG mức +8, +20 đơn Delivery như Lẩu — và CM SAU điều chỉnh tiếp tục TĂNG đều (434.080 →
508.528 → 620.200), không hề "khóa cứng". Chỉ tới ngày 4 (+40 đơn, %Delivery 66.7%, cao hơn cả mức Lẩu
từng đạt), Omega mới nhích lên 3.2%, mất vỏn vẹn 3/40 đơn (~27.918đ) — một vết trầy nhỏ so với cú "mất
trắng" của Lẩu. Đặt 2 kết quả cạnh nhau (tự so sánh bằng cách nhớ lại số Lẩu vừa chơi), sự tương phản
rất rõ: cùng một "liều" delivery cộng thêm, một bên CM đứng yên tuyệt đối (Lẩu), một bên CM vẫn tăng
(Ăn vặt). Đây là điểm khác biệt mà cả 3 chân dung đều thấy dễ nhớ và dễ kể lại cho người khác hơn nhiều
so với việc chỉ nhìn bảng %CM đơn thuần ở Kịch bản A.

**Phút 13 — dừng lại tổng kết, không có màn hình "đúc kết 2 bài học" nào ở cuối phiên:** Sau khi gõ
`q`, demo chỉ in "Kết thúc demo. Dữ liệu đã ghi vẫn còn trong Postgres..." — giống hệt lần trước, không
có dòng nào tóm tắt lại "bạn vừa thấy 2 cơ chế: A và B". Người chơi phải tự nhớ và tự ghép 2 phiên lại
với nhau trong đầu (hoặc trên giấy) vì demo chạy 2 kịch bản ở 2 lần khởi động riêng biệt — không có
cách nào trong 1 phiên để "replay" cả 2 kịch bản liền mạch và thấy chúng xếp cạnh nhau trên cùng 1 màn
hình.

---

## So sánh với lần chơi trước (V1)

**Đã cải thiện rõ:**
1. **Gợi ý trong console** (dòng "Mẹo..." in ngay sau khi chọn công ty) giải quyết đúng vấn đề V1 từng
   nêu "chỉ 'ngấm' qua 1 dòng cảnh báo cố định" — giờ người chơi được dẫn hướng NGAY TRONG LÚC CHƠI, 
   không cần rời màn hình để tra README giữa ván, dù vẫn cần đọc trước README 1 lần đầu tiên để biết
   "Kịch bản A/B" nghĩa là gì cụ thể (gợi ý trong console chỉ nhắc lại, không giải thích từ đầu).
2. **Dòng cảnh báo diễn giải sẵn `[CANH BAO DEC-082]` đã biến mất, thay bằng số liệu thật** (`rho`,
   `Omega`, `CMLoss`) — không còn cảm giác "bị mớm đáp án". Khoảnh khắc "aha" ở Kịch bản B (phút 7, Lẩu)
   là một aha THẬT, tự rút ra từ việc thấy 3 con số CM trùng khít nhau, mạnh hơn hẳn cảm giác "aha vì bị
   bảo trước" mà V1 từng ghi nhận.
3. **Không còn bị dẫn tới kết luận NGƯỢC.** V1 từng kết luận sai (nghĩ Ăn vặt mới đáng sợ giao hàng).
   Lần này, nhờ chơi đúng tách biệt 2 kịch bản, không còn bị trộn lẫn 2 hiện tượng — kết luận rút ra
   đúng hướng với bài học dự kiến ở CẢ 2 kịch bản.

**Chưa cải thiện / vấn đề cũ vẫn còn:**
1. Prompt nhập liệu 3 câu hỏi vẫn dính cục trên 1 dòng (không xuống dòng) trước khi bảng kết quả hiện
   ra — y hệt V1, chưa có thay đổi.
2. Thuật ngữ nội bộ vẫn lộ ra màn hình người chơi (`deliverySuitability=Thap/Cao`, `%%CM`, mã
   `DEC-097`/`DEC-091` xuất hiện trong README dù không còn trong console) — tuy đã bớt vì không còn mã
   `DEC-082` in thẳng ra console nữa, nhưng README (thứ người chơi BẮT BUỘC phải đọc trước ở lần chơi
   này) vẫn dày đặc thuật ngữ/mã quyết định nội bộ, không phải ngôn ngữ người chơi thông thường.
3. Không có tổng kết cuối phiên, không có cách "xem lại 2 kịch bản cạnh nhau trong 1 màn hình" — vẫn
   phải tự ghép nối trong đầu người chơi.

---

## Trả lời trực tiếp 5 câu hỏi được giao

**1. Kịch bản A có rõ không?** Có rõ về mặt SỐ LIỆU (Omega=0% không đổi, đúng như cam kết) — nhưng bài
học ("vì sao %CM Ăn vặt tụt sâu hơn dù CM/đơn kênh Delivery của nó thấp hơn Lẩu") vẫn cần đọc lại 1 câu
giải thích trong README ("đừng nhầm CM/đơn thấp hơn với %CM tụt sâu hơn, 2 chuyện khác nhau") để chắc
chắn hiểu đúng — tự nhìn 2 bảng số không đủ để "tự nó kể chuyện" 100%, vẫn cần 1 câu dẫn.

**2. Kịch bản B có rõ không?** Rõ, và đây là phần MẠNH NHẤT của cả bản demo V2. Prompt console đủ để
biết "phải cộng thêm đơn, không chỉ đổi %". 3 con số CM-sau-điều-chỉnh trùng khít của Lẩu (khóa cứng)
đối lập với CM tiếp tục tăng của Ăn vặt (cùng mức cộng thêm tuyệt đối) là thứ tự nó "kể chuyện" mà
không cần đọc thêm gì, kể cả với P1 chưa từng kinh doanh.

**3. Tổng thể sau cả 2 kịch bản, có tự tin giải thích đúng 2 lý do tách bạch không?** Có — cả 3 chân
dung đều có thể kể lại được: "(1) Lẩu giao hàng tốn phí kênh làm CM/đơn đã thấp hơn dine-in [chung với
Ăn vặt, chỉ khác mức độ]; (2) RIÊNG Lẩu còn bị thêm vấn đề bếp chung 1 nồi/sơ chế không giãn được, nên
hễ tổng đơn vượt trần là MẤT TRẮNG CM của phần vượt, trong khi Ăn vặt (chiên mẻ hàng loạt) co giãn tốt
hơn nhiều." Mức tự tin này THẬT SỰ cao hơn hẳn V1 (lúc đó còn kết luận ngược hoàn toàn).

**4. Độ phức tạp — có làm demo NẶNG hơn không?** Có, rõ ràng có. Để đạt được sự tự tin ở câu 3, người
chơi phải: đọc 1 đoạn README dài (mục "2 Kịch bản" + bảng số liệu mẫu, dài hơn 100 dòng), tự chạy tối
thiểu 2 phiên riêng biệt (không gộp được), và tự ghép kết quả 2 phiên lại trong đầu vì demo không tổng
hợp sẵn. Đây không còn là "mở lên bấm Enter vài lần là cảm được sản phẩm" nữa — nó đã trở thành một bài
tập có cấu trúc, cần làm đúng thứ tự thì mới ra kết luận đúng. Nếu chủ dự án tự chạy MÀ KHÔNG đọc kỹ
README trước (chỉ dựa vào dòng "Mẹo" ngắn in trong console), rất dễ rơi lại đúng lỗi "Dễ nhầm nhất" mà
README đã cảnh báo: nhập theo kiểu Kịch bản A rồi kỳ vọng thấy Omega tăng, thấy Omega=0% mãi sẽ tưởng
tính năng chưa hoạt động/bị lỗi, hoặc nhập trộn lẫn 2 kiểu và không biết đang quan sát hiện tượng nào.
Dòng gợi ý trong console tuy đã giúp nhiều nhưng CHỈ nhắc "phải làm gì", không giải thích đủ "tại sao"
để người chưa đọc README hiểu ngay — vẫn cần ít nhất lướt qua README 1 lần.

**5. Kết luận riêng cho câu hỏi 5 (dặn dò trước khi chủ dự án tự chạy):** Nên dặn trước, không nên để
họ tự mò — xem khuyến nghị cụ thể ở phần Kết luận bên dưới.

---

## Điểm tốt (giữ người chơi lại)

1. Khoảnh khắc aha ở Kịch bản B (CM khóa cứng của Lẩu trùng khít CM dine-in thuần) là trải nghiệm tự
   khám phá THẬT, mạnh, dễ nhớ, dễ kể lại — chất lượng cao hơn hẳn bất kỳ điều gì V1 ghi nhận được.
2. Dòng gợi ý trong console đúng lúc, đúng chỗ, không bắt rời màn hình để tra cứu giữa ván.
3. Số liệu tuyệt đối nhất quán, khớp với README, tạo niềm tin "đây là hạ tầng thật, không bịa".
4. Không còn kết luận NGƯỢC — rủi ro nghiêm trọng nhất của V1 đã được xử lý.

## Điểm cần cải thiện (không đổi giải pháp kỹ thuật, chỉ mô tả cảm xúc/vấn đề)

1. Không có nơi nào trong 1 phiên chơi để thấy cả 2 kịch bản xếp cạnh nhau — người chơi phải tự ghép
   nối trong đầu hoặc trên giấy, tăng gánh nặng nhận thức.
2. README là văn bản kỹ thuật dài, nhiều mã quyết định (DEC-097, DEC-091, §17.x) — người chơi thường
   (không phải BA/QA) sẽ thấy ngợp trước khi kịp đọc tới đúng đoạn "2 Kịch bản" cần thiết để chơi đúng.
3. Prompt nhập liệu dính cục 1 dòng vẫn còn, dễ bấm nhầm khi gõ tay thật (không redirect từ file).
4. Không có tổng kết cuối phiên để chốt lại 2 bài học vừa trải qua.

## Khó-nhưng-hấp-dẫn vs. khó-vì-thiếu-thông-tin

- Việc phải tự so sánh 2 chuỗi số liệu của Lẩu và Ăn vặt trong Kịch bản B (CM khóa cứng vs CM tiếp tục
  tăng) là dạng khó **hấp dẫn** — đúng kiểu "tự mình phát hiện ra quy luật", cảm giác thưởng rõ ràng.
- Việc phải đọc trước một README dài, nhớ đúng công thức nhập liệu (`%Delivery` tính sao cho DineIn=20
  không đổi) để kích hoạt đúng Kịch bản B là khó **vì thiếu thông tin tại chỗ** — nếu không có bảng số
  mẫu trong README cầm tay chỉ việc, người chơi rất dễ nhập sai công thức và không hiểu vì sao Omega
  không tăng như kỳ vọng.

## Đo lường nhanh

- **Thời gian tới "aha" đầu tiên:** ~phút 7 (Kịch bản B, Lẩu, ngày 2) — nhanh hơn và THẬT hơn so với V1
  (V1 không có aha thật, chỉ có "bị bảo trước" ở phút 5).
- **Số lần phải tra cứu/đọc lại README trong lúc chơi:** ít nhất 2 lần — (1) đọc trước để biết công
  thức nhập Kịch bản B (`%Delivery` = sao cho DineIn giữ nguyên), (2) đọc lại câu giải thích "CM/đơn
  thấp hơn khác %CM tụt sâu hơn" để chắc hiểu đúng Kịch bản A. Giảm so với V1 (V1 cũng 2 lần nhưng vì
  lý do khác — hiểu thuật ngữ và giải thích mâu thuẫn số liệu).
- **Mức độ muốn chơi lại:** P3 (gamer) hào hứng nhất với Kịch bản B, muốn thử thêm các mức CapacityMax
  khác nếu có thể chỉnh — nhưng demo hiện tại không cho chỉnh thông số đó trong lúc chơi. P2 (chủ quán)
  vẫn là người ít hào hứng nhất — thấy hữu ích hơn V1 (vì giờ hiểu đúng bài học) nhưng than phiền phải
  "làm bài tập" (đọc README, nhớ công thức) trước khi chơi được đúng cách, đi ngược kỳ vọng "chơi nhẹ
  nhàng để cảm nhận sản phẩm" của họ.

---

## Kết luận

So với lần chơi trước, bản demo V2 đã **giải quyết đúng vấn đề nghiêm trọng nhất** của V1 (kết luận
NGƯỢC bài học) bằng cách tách rõ 2 cơ chế kinh tế thành 2 kịch bản chơi riêng biệt, và tạo ra được một
khoảnh khắc aha THẬT (không còn "bị mớm đáp án") ở Kịch bản B. Về mục tiêu "cảm được hạ tầng thật", demo
đã đạt rất tốt — mọi số liệu khớp đúng công thức, đọc lại thật từ Postgres, không có gì giả. Về mục tiêu
"cảm được bài học thiết kế", demo đã đạt được NẾU người chơi đọc đúng README trước và làm đúng tuần tự —
nhưng đây chính là điều kiện ("nếu") đáng lo: cái giá phải trả để đạt được sự rõ ràng này là demo không
còn đơn giản như mục tiêu ban đầu. Nó đã chuyển từ "bấm Enter vài lần để cảm nhận sản phẩm" sang "làm
đúng theo hướng dẫn 2 bước mới ra kết luận đúng, làm sai thứ tự hoặc trộn lẫn 2 kiểu nhập liệu sẽ ra
kết luận mơ hồ hoặc sai". Dòng gợi ý trong console là một tấm lưới an toàn tốt nhưng không thay thế
được việc đọc README trước.

**Khuyến nghị cụ thể — câu dặn dò tôi sẽ nói trực tiếp với chủ dự án trước khi họ tự chạy:**

> "Trước khi anh/chị tự gõ số, hãy đọc đúng mục '2 Kịch bản để hiểu đúng 2 bài học' trong README trước
> — đây không phải 1 kịch bản, mà là 2 cách nhập liệu khác nhau cho 2 bài học khác nhau: nếu anh/chị chỉ
> đổi %Giao hàng mà giữ nguyên Tổng đơn, sẽ KHÔNG BAO GIỜ thấy dòng cảnh báo công suất bếp xuất hiện (đó
> là đúng thiết kế, không phải lỗi) — muốn thấy nó, phải tăng Tổng đơn (cộng thêm, không thay thế). Nếu
> không đọc trước, rất dễ nghĩ tính năng công suất bếp 'không hoạt động'."

Nếu mục tiêu lâu dài vẫn là "1 bản demo đơn giản để cảm nhận sản phẩm", đội nên cân nhắc: liệu mức độ
phức tạp 2-kịch-bản này có nên ở lại trong demo throwaway hiện tại, hay chỉ nên tồn tại dưới dạng tài
liệu/kịch bản UAT nội bộ — còn bản demo mà chủ dự án/người ngoài tự tay chạy lần đầu nên được tối giản
hơn nữa (BA/Designer tự quyết định cách xử lý, không nằm trong phạm vi báo cáo playtest này).
