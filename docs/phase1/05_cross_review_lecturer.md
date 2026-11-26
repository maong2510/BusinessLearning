# 05 — CROSS-REVIEW TỪ GÓC NHÌN GIẢNG VIÊN KINH TẾ (VÒNG 2)

| Trường | Giá trị |
| :--- | :--- |
| Vai trò | Giảng viên Kinh tế / Instructional Designer |
| Vòng phản biện | Vòng 2 — Phản biện chéo Phase 1 |
| Phiên bản | v1.0 |
| Trạng thái | Chờ phản hồi Tech Lead, BA, Chuyên gia Kinh tế |
| Tài liệu sở hữu đang được phản biện | `02_learning_design_spec.md` v0.3 |
| Tài liệu đã đọc để viết phản biện này | `01_economic_model_spec.md` v0.3 · `03_functional_spec_backlog.md` v1.0 · `04_technical_architecture_spec.md` v0.3 (§7.4, §15) |
| Phạm vi | 6 mục theo yêu cầu điều phối: i18n PostMortemRM, phân rã nguyên nhân thất bại nhiều tác nhân, hợp đồng UGC xuyên locale, due diligence giáo dục bắt buộc, ưu tiên nợ dịch thuật trước M2, tự phản biện nhịp khó Tháng 1–6 |
| Không sửa | `01_economic_model_spec.md`, `02_learning_design_spec.md`, `03_functional_spec_backlog.md`, `04_technical_architecture_spec.md`, `kich_ban_game.md` |

---

## 1. Xác nhận cho Tech Lead — tách khóa dịch khỏi nội dung Post-Mortem (§15.5, §7.4)

### Vấn đề

Tech Lead phát hiện đúng: `PostMortemRM`/`FormulaStepRM` (§7.4 của `04_technical_architecture_spec.md`) dùng tên trường `LabelKey`/`ExpressionKey`/`NameKey` — đúng hình dạng khóa trung lập — nhưng ở `02_learning_design_spec.md` v0.1–v0.3, mọi ví dụ Post-Mortem tôi viết (Ví dụ hoàn chỉnh 1–3, §25.6) đều là **câu tiếng Việt thật gán trực tiếp**, không phải khóa + tham số. Nếu Tech Lead/dev khác chép nguyên văn các ví dụ này vào code, họ sẽ vô tình hard-code tiếng Việt vào đúng những trường được thiết kế để tránh điều đó — đúng như rủi ro T-08 đã ghi.

### Quyết định/Đề xuất

Xác nhận: **nội dung sư phạm tôi viết ra là ĐÚNG về mặt giáo dục nhưng SAI về hình dạng dữ liệu khi đưa vào code.** Tôi xác nhận tách đúng theo 3 bước Tech Lead đề xuất ở §15.5 (đổi `LabelKey` sang `snake_case`/dot-path trung lập; thêm `ImmutableArray<TextArg> Args` vào `FormulaStepRM`; `PostMortemEngine` build qua `LocalizedText`, không `string.Format` trực tiếp).

Dưới đây là **khuôn mẫu đầy đủ** áp dụng cho phần Phần 3b (Phân rã nguyên nhân) của **Ví dụ hoàn chỉnh 3** (§19.4 — bị đối thủ hạ giá, tháng game thứ 4), kèm 1 `FormulaStepRM` mẫu cho bước tính lãi góp. Mọi Post-Mortem khác (Kịch bản 1, Kịch bản 4, §25.6 nhập khẩu Nhật Bản, PM-Tương tác thứ hai) phải viết lại theo đúng khuôn này trước khi Tech Lead implement M-24.

**(a) Cấu trúc khóa + tham số (những gì `PostMortemEngine` build và gửi cho UI):**

```
PostMortemRM {
  TitleKey = "postmortem.interactive.v3.title"
  TitleArgs = [ volume_drop_pct: "23", period_days: "30" ]

  Sections = [
    {
      SectionKey = "postmortem.interactive.v3.section3b.header"
      HeaderArgs = [ qty_lost: "966" ]

      Rows = [
        {
          LabelKey = "postmortem.attribution.source.competitor_action.label"
          BasisKey = "postmortem.attribution.source.competitor_action.basis"
          BasisArgs = [ distance_m: "320", price_diff_pct: "15.6" ]
          ImpactQty = -621
          ImpactPct = 64.3
          Controllable = false
        },
        {
          LabelKey = "postmortem.attribution.source.market_condition.label"
          BasisKey = "postmortem.attribution.source.market_condition.basis"
          BasisArgs = [ demand_drop_pct: "8", period_days: "15" ]
          ImpactQty = -210
          ImpactPct = 21.7
          Controllable = false
        },
        {
          LabelKey = "postmortem.attribution.source.player_decision.label"
          BasisKey = "postmortem.attribution.source.player_decision.basis"
          BasisArgs = [ missing_shifts: "2", lost_orders: "47", lost_walkins: "46" ]
          ImpactQty = -93
          ImpactPct = 9.6
          Controllable = true
        },
        {
          LabelKey = "postmortem.attribution.source.unexplained.label"
          BasisKey = "postmortem.attribution.source.unexplained.basis"
          BasisArgs = []
          ImpactQty = -42
          ImpactPct = 4.3
          Controllable = null
        }
      ]

      ClosingKey = "postmortem.interactive.v3.section3b.closing"
      ClosingArgs = [ controllable_pct: "86" ]   // N1+N2, not controllable; dùng đúng số liệu, không hard-code câu
    }
  ]

  CmBreakdown = FormulaStepRM {
    LabelKey = "formula.cm.price_minus_cost_breakdown"
    ExpressionKey = "formula.cm.expression"
    Args = [ sell_price: "40500", variable_cost: "17000", cm: "23500", cm_pct: "58.0" ]
    Children = [
      FormulaStepRM { LabelKey = "formula.cm.step.sell_price", Args = [ sell_price: "40500" ] },
      FormulaStepRM { LabelKey = "formula.cm.step.variable_cost", Args = [ variable_cost: "17000" ] },
      FormulaStepRM { LabelKey = "formula.cm.step.result", Args = [ cm: "23500", cm_pct: "58.0" ] }
    ]
  }
}
```

**(b) Resource file — 2 bản nội dung gắn vào đúng khóa trên (ví dụ rút gọn):**

| Khóa | `vi` | `en` |
| :--- | :--- | :--- |
| `postmortem.interactive.v3.title` | "Sản lượng giảm {volume_drop_pct}% trong {period_days} ngày" | "Volume dropped {volume_drop_pct}% over {period_days} days" |
| `postmortem.interactive.v3.section3b.header` | "Phân rã nguyên nhân: bạn mất {qty_lost} ly, vì sao?" | "Attribution breakdown: you lost {qty_lost} cups — why?" |
| `postmortem.attribution.source.competitor_action.label` | "Hành động của chủ thể khác" | "Another party's action" |
| `postmortem.attribution.source.competitor_action.basis` | "Mô hình phân bổ nhu cầu: một quán tương đương ở {distance_m}m với giá thấp hơn {price_diff_pct}% hút phần này khỏi bạn" | "Demand-allocation model: an equivalent shop {distance_m}m away, priced {price_diff_pct}% lower, pulled this share away from you" |
| `postmortem.attribution.source.market_condition.label` | "Điều kiện thị trường chung" | "General market conditions" |
| `postmortem.attribution.source.market_condition.basis` | "Lưu lượng khu vực giảm {demand_drop_pct}% toàn khu trong {period_days} ngày; áp dụng cho mọi quán" | "District-wide foot traffic fell {demand_drop_pct}% over {period_days} days, affecting every shop" |
| `postmortem.attribution.source.player_decision.label` | "Quyết định của bạn" | "Your own decision" |
| `postmortem.attribution.source.player_decision.basis` | "Bạn thiếu {missing_shifts} ca giờ cao điểm → {lost_orders} đơn bị hủy, mất thêm {lost_walkins} lượt khách" | "You were short {missing_shifts} peak shifts → {lost_orders} orders cancelled, plus {lost_walkins} lost walk-ins" |
| `postmortem.attribution.source.unexplained.label` | "Không giải thích được" | "Unexplained" |
| `postmortem.attribution.source.unexplained.basis` | "Phần dư của mô hình" | "Model residual" |
| `postmortem.interactive.v3.section3b.closing` | "Phần lớn việc mất khách không do bạn ({controllable_pct}%). Nhưng phần lợi nhuận mất thì phần lớn là do bạn." | "Most of the lost customers were not your fault ({controllable_pct}%). But most of the lost profit was." |
| `formula.cm.price_minus_cost_breakdown` | "Giải phẫu lãi góp" | "Contribution Margin breakdown" |
| `formula.cm.step.sell_price` | "Giá bán: {sell_price} đồng" | "Selling price: {sell_price}" |
| `formula.cm.step.variable_cost` | "Biến phí: {variable_cost} đồng" | "Variable cost: {variable_cost}" |
| `formula.cm.step.result` | "Lãi góp: {cm} đồng ({cm_pct}%)" | "Contribution Margin: {cm} ({cm_pct}%)" |

### Lý do sư phạm

Khung 6 phần + Phần 3b của Post-Mortem không phải là "bảng điểm" — nó là công cụ khái niệm hóa (§6.2). Nếu khóa và câu chữ trộn lẫn trong code, lần sửa văn phong tiếng Việt kế tiếp (chuyện chắc chắn sẽ xảy ra sau playtest) sẽ buộc phải sửa cả logic hiển thị. Tách khóa khỏi câu chữ bảo vệ đúng nguyên tắc R2 (giá trị thật tách khỏi cách trình bày) mà Tech Lead đã áp cho số tiền — nay áp cho chữ.

### Việc cần làm ở vai trò khác

- **Tech Lead:** thêm `Args` vào `FormulaStepRM` (§7.4); sửa `PostMortemEngine` (M-24) build qua `LocalizedText`. Việc này phải xong **trước M2** vì toàn bộ Post-Mortem viết ở M1 phải refactor cấu trúc nếu không (đúng cảnh báo ở dòng 2186 của chính tài liệu Tech Lead).
- **Giảng viên (tôi):** sẽ viết lại toàn bộ 2 Ví dụ hoàn chỉnh còn lại (Kịch bản 1 §6.5, Kịch bản 4 §6.6, PM-Tương tác thứ 2 §19.5, Post-Mortem nhập khẩu §25.6) theo đúng khuôn này trong vòng tiếp theo — không chờ nhắc.
- **BA:** cập nhật AC của US liên quan PostMortemEngine để kiểm tra "không có câu tiếng Việt cứng trong `PostMortemRM`" như một tiêu chí Definition of Done.

---

## 2. Trình bày phân rã nguyên nhân thất bại nhiều tác nhân (X-07) — không dùng Shapley cho người chơi thấy

### Vấn đề

X-07 (backlog §14.3) hỏi: khi thất bại có cả AI Director và người chơi khác cùng gây ra, có tách được % đóng góp không, hay chọn nguồn "nổi bật nhất" tùy ý? BA đề xuất Shapley value đơn giản hóa hoặc so sánh counterfactual tuần tự; nếu quá phức tạp, chấp nhận ngưỡng "nguồn ≥60% là nguyên nhân chính".

### Quyết định/Đề xuất

**Đóng X-07 bằng mô hình đã có sẵn ở §19.2 của chính tài liệu tôi — không triển khai Shapley value cho người chơi nhìn thấy, ở bất kỳ mức đơn giản hóa nào.** Mô hình Phần 3b hiện tại đã là dạng **so sánh counterfactual tuần tự** (không phải Shapley): 4 nguồn cố định (N1 hành động chủ thể khác, N2 điều kiện thị trường, N3 quyết định của bạn, N4 không giải thích được), server tính tại thời điểm mô phỏng (đã có D-8 ở §19 Tech Lead), tổng luôn bằng 100%, có trần "nếu N4 > 15% phải nói thẳng mô hình không giải thích được" (xem Ví dụ hoàn chỉnh 3, §19.4, kết quả thật N4 = 4,3% — dưới trần, mô hình đáng tin).

Lý do loại Shapley (dù giản lược):
1. Shapley value đòi hỏi tính trung bình trên **mọi hoán vị thứ tự loại bỏ tác nhân** — về mặt trình bày, người chơi không thể tự kiểm tra lại bằng tay, nó trở thành "máy nói sao thì tin vậy" — vi phạm trực tiếp nguyên tắc "giải thích được, không chỉ đúng hay sai" ở trách nhiệm #3 của vai trò Giảng viên.
2. Counterfactual tuần tự (đã làm) tính được bằng heuristic ngón tay: "nếu không có N1 thì sản lượng sẽ là bao nhiêu, nếu không có N2 thì sao" — đúng 3 lớp giải thích (trực giác → heuristic → công thức chính xác) mà mọi khái niệm trong game phải có.
3. Ngưỡng "≥60% là nguyên nhân chính" của BA là một fallback tốt khi **không đủ dữ liệu** để tách 4 nguồn (ví dụ sự kiện quá nhanh, log thiếu) — giữ lại như **nhánh dự phòng**, không phải phương án chính.

**Cách diễn giải bằng ngôn ngữ đơn giản + hình ảnh (bổ sung cho Tech Lead/Designer 3D):**
- Không hiển thị bảng 4 dòng số % như bảng kế toán đầu tiên. Hiển thị **biểu đồ thác nước (waterfall)** ngang: điểm bắt đầu "Dự kiến nếu không có biến cố" → 4 đoạn màu khác nhau (đỏ cho N1/N2 không kiểm soát được, cam cho N3 có kiểm soát, xám cho N4) → điểm kết "Thực tế". Bảng số liệu chi tiết nằm dưới dạng "Xem chi tiết" (giữ đúng nguyên tắc trần 3 công thức/báo cáo, §6.3 nguyên tắc 7).
- Câu đóng luôn đi trước bảng số, không đi sau: *"Phần lớn việc mất khách không do bạn (86%). Nhưng phần lớn khoản lỗ lợi nhuận thì do bạn."* — câu này tách rõ hai câu hỏi khác nhau (ai làm mất khách vs. ai làm mất tiền) mà một con số % duy nhất không bao giờ truyền tải được.
- Màu sắc gắn cố định với "có kiểm soát được không", không gắn với "tốt/xấu" — tránh người chơi đọc màu đỏ là "lỗi của tôi".

### Lý do sư phạm

Phân rã nguyên nhân chỉ có giá trị giáo dục nếu người chơi **tin** được nó và **tự kiểm tra lại** được một phần. Một thuật toán càng "công bằng về lý thuyết game" (Shapley) càng khó minh họa trực giác — đổi lấy việc không ai học được gì từ nó. Khung 4 nguồn hiện tại đã cân bằng đúng giữa tính đúng và tính trình bày được, và đã né được 2 lỗi quy thuộc kinh điển (victim framing, toxic ownership) nêu ở §19.1.

### Việc cần làm ở vai trò khác

- **BA:** cập nhật X-07 trong backlog: **Đã đóng — dùng mô hình counterfactual tuần tự §19.2, không dùng Shapley.** Ngưỡng ≥60% giữ làm fallback khi dữ liệu không đủ 4 nguồn.
- **Chuyên gia Kinh tế:** xác nhận mô hình phân bổ nhu cầu (dùng để tính N1, N2) có tính được "nếu loại N1 thì sản lượng là X" mà không cần tính tổ hợp phức tạp — nếu mô hình kinh tế cần hoán vị để tách đúng N1/N2 (tức bản chất phi tuyến mạnh giữa 2 nguồn), cần báo lại để tôi sửa nguyên tắc trình bày.
- **Designer 3D:** thiết kế waterfall chart theo đúng quy tắc màu ở trên, có trong wireframe Post-Mortem (§8.5 của BA).

---

## 3. Hợp đồng UGC xuyên locale (X-10) — đây là bài học thật, không chỉ là trở ngại UX

### Vấn đề

X-10: khi 2 người chơi khác locale giao dịch 1 hợp đồng, điều khoản UGC tự do nhập hiển thị nguyên văn — có cần dịch máy tham khảo không? BA đề xuất Could-have: nút "dịch tham khảo, không ràng buộc pháp lý".

### Quyết định/Đề xuất

**Đây là bài học thật, không phải trở ngại UX cần loại bỏ — nhưng chỉ phần rẻ của giải pháp cần nâng lên Must; phần đắt (tích hợp dịch máy thật) giữ Could-have như BA đề xuất.**

Cụ thể:
1. **Phần Must (rẻ, không cần dịch máy):** một dòng cảnh báo tĩnh, có khóa dịch sẵn, xuất hiện bất cứ khi nào người xem hợp đồng có locale khác người soạn điều khoản UGC: *"Điều khoản này do đối tác viết bằng {author_locale}. Bạn đang đọc bằng {viewer_locale}. Văn bản gốc là bản ràng buộc — hãy chắc bạn hiểu đúng trước khi ký."* Đây chỉ là 1 microcopy mới, không cần hạ tầng dịch máy, triển khai được ngay ở M1–M2.
2. **Phần Could-have (đắt, cần dịch máy):** nút "dịch tham khảo" như BA đề xuất — giữ nguyên độ ưu tiên, triển khai nếu đủ nguồn lực sau M3.
3. **Mở rộng Thư viện điều khoản bẫy (§17.4):** thêm **bẫy thứ 19 — "Mơ hồ xuyên ngôn ngữ"** (không phải lỗi cố ý của một bên, mà là rủi ro cấu trúc của giao dịch xuyên locale): khi một điều khoản UGC bị diễn giải khác nhau bởi 2 bên và dẫn đến tranh chấp, hệ thống ghi nhận biến cố này và **sinh một Post-Mortem PM-Tương tác** dùng đúng khung 4 nguồn ở Mục 2 trên — trong đó "khác biệt ngôn ngữ" là một dòng công khai trong N1/N2, không đổ hết cho một bên.

### Lý do sư phạm

Rủi ro hiểu lầm điều khoản xuyên ngôn ngữ là **có thật** trong kinh doanh quốc tế thật — một nhà cung ứng Nhật và một chủ quán Việt Nam đàm phán hợp đồng bằng 2 ngôn ngữ là chính xác tình huống Brief #02 muốn dạy (rủi ro xuyên biên giới không chỉ là tỷ giá). Loại bỏ hoàn toàn trở ngại này (ví dụ tự động dịch và coi bản dịch là ràng buộc) sẽ dạy sai một bài học nguy hiểm: "dịch máy đủ tin cậy để ký hợp đồng" — đúng điều không nên dạy. Nhưng để mặc trở ngại này không giải thích gì (như hiện trạng) cũng sai, vì người chơi không phân biệt được "tôi không hiểu được điều khoản vì khác ngôn ngữ" với "tôi bị lừa vì không đọc kỹ" — hai bài học khác nhau cần hai phản hồi khác nhau.

### Việc cần làm ở vai trò khác

- **BA:** nâng US-028 (cảnh báo điều khoản trước khi ký) để thêm AC cho dòng cảnh báo locale ở trên — Must, không đổi epic, không đổi module.
- **Tech Lead:** xác nhận `LocaleCode` của tác giả UGC được lưu cùng trường UGC (không chỉ của người xem) — cần cho microcopy `{author_locale}` hoạt động đúng.
- **Giảng viên (tôi):** viết nội dung bẫy thứ 19 vào §17.4 ở vòng tiếp theo, kèm 1 cảnh báo đỏ mẫu.

---

## 4. Due diligence giáo dục bắt buộc trước khi mất vốn lần đầu (BA quyết định #5) — chưa đủ mạnh, cần thêm một lớp trải nghiệm

### Vấn đề

BA quyết định #5 (§12 backlog): due diligence checklist (US-034) cần một mức "cảnh báo tối thiểu bắt buộc xem" trước khi góp vốn lần đầu của một tài khoản mới — không chặn giao dịch, chỉ bắt buộc đi qua 1 bước giáo dục tối thiểu, tương tự cảnh báo hút thuốc, trước khi mất tiền thật đầu tiên trong đời chơi.

### Quyết định/Đề xuất

**Cơ chế cảnh báo-đọc-trước-khi-ký là lớp phòng vệ cần thiết nhưng không đủ về sư phạm — bổ sung một "sa hình" (sandbox) thất bại bắt buộc bằng tiền giả, đặt trước lớp cảnh báo, như một cổng năng lực.**

Lý do nó không đủ: một dòng cảnh báo văn bản (giống cảnh báo trên bao thuốc) tác động rất yếu lên hành vi thật — đây là bằng chứng hành vi học đã biết, không cần giả định thêm. Game đã có nguyên tắc riêng chống đúng việc này ở §0: "mọi kiến thức phải được phát hiện qua hành động, không phải đọc slide". Một cảnh báo dạng popup là slide.

**Cơ chế đề xuất — Due Diligence Sandbox (gắn vào US-034, dùng lại khuôn cổng năng lực NL-2 đã có ở §25.5):**

1. Trước lần góp vốn **thật** đầu tiên của một tài khoản mới (`Equity_paid > 0` lần đầu, theo đúng điều kiện DEC-023/US-053), hệ thống bắt buộc một thương vụ due diligence **bằng vốn giả, không ảnh hưởng sổ sách thật**, dựng từ 1 hồ sơ NPC có cài sẵn **đúng 1 thủ thuật** trong Thư viện 10 thủ thuật (window-dressing) mà Giảng viên sở hữu (dòng tham chiếu US-034 AC2).
2. Người chơi xem checklist 7 khối (như US-034 thật), ra quyết định góp vốn giả hoặc không. **Dù chọn gì**, hệ thống cho xem ngay "Post-Mortem Niềm tin" (§17, dòng 2078) chỉ đúng thủ thuật đã cài, lộ ở khối nào.
3. Hoàn thành bài tập này (không yêu cầu chọn đúng) là điều kiện **mở khóa** nút góp vốn thật lần đầu — đúng khuôn "cổng năng lực" đã dùng cho NL-2 trước khi mở hợp đồng nhập khẩu.
4. Giữ nguyên dòng cảnh báo văn bản của BA **như lớp thứ hai**, hiển thị ngay trước khi ký hợp đồng thật — rẻ, không bỏ.

### Lý do sư phạm

Đây đúng tinh thần "học qua thất bại có kiểm soát" ở mức triệt để nhất: cho người chơi **trải nghiệm bị lừa** (hoặc tự tránh được) với **cái giá bằng 0**, trước khi họ trả giá thật. Nó cũng giải quyết đúng rủi ro retention mà BA lo (KPI-01): một người chơi mới mất vốn thật lần đầu vì chưa từng thấy thủ thuật window-dressing nào sẽ học bài học đó bằng cách rời game; một người chơi đã "diễn tập" nó một lần bằng tiền giả học đúng bài học mà không phải trả giá rời game.

### Việc cần làm ở vai trò khác

- **BA:** thêm AC mới vào US-034 cho sandbox trên; đây là mở rộng nhỏ của epic E-19 đã có (không phải epic mới) — chỉ cần 1 hồ sơ NPC dựng sẵn, dùng lại cơ chế CM-03 (Classroom Mode "bắt đầu từ trạng thái cho sẵn") đã tồn tại.
- **Tech Lead:** xác nhận `CompanyRM`/Cap Table có phân biệt được giao dịch "sandbox" (vốn giả) khỏi ledger thật — cần một cờ `IsSandbox` không rò vào báo cáo thật.
- **Chuyên gia Kinh tế:** xác nhận 1 trong 10 thủ thuật window-dressing đủ "điển hình" và dễ dựng số liệu NPC nhất để làm bài tập mở đầu — không cần thủ thuật khó nhất.

---

## 5. Ưu tiên hóa nợ dịch thuật — 5 khối phải xong TRƯỚC M2 (xếp hạng cứng)

### Vấn đề

Danh sách nợ dịch thuật đầy đủ đã có ở §26.4 của tài liệu tôi (10 khối), nhưng với áp lực M0–M6 của các vai trò khác, "mọi thứ đều quan trọng" không giúp ai lên kế hoạch. Mốc M2 của Tech Lead (§18 tài liệu kiến trúc) yêu cầu cứng: *"100% UI tĩnh + quy tắc nghiệp vụ có cả 2 bản; sửa `PostMortemSystem` theo §15.5 trước khi viết nội dung Post-Mortem tiếng Anh."*

### Quyết định/Đề xuất

Xếp hạng cứng — thứ tự dịch, không phải mức độ quan trọng ngang nhau:

| # | Khối | Vị trí | Vì sao đứng ở vị trí này |
| :-- | :--- | :--- | :--- |
| **1** | Onboarding 30 phút đầu | §7.5 | Chặn M0, không phải M2 — đây là màn hình MỌI người chơi gặp trước tiên, kể cả bản demo nội bộ sớm nhất. Không có bản en-US ở đây thì không thể test hot-swap locale (DEC-032) từ M0. |
| **2** | 17 khái niệm cốt lõi + microcopy | §5 | Từ vựng gốc mà mọi nội dung khác (Post-Mortem, hợp đồng, rubric) tái sử dụng tên khái niệm. Dịch sau cùng sẽ phải sửa ngược lại toàn bộ các khối khác đã dịch trước nó. |
| **3** | Khung Post-Mortem 6 phần + 2 Ví dụ hoàn chỉnh (Kịch bản 1, Kịch bản 4) | §6 | M2 của Tech Lead **nêu tên module này rõ ràng** là điều kiện ra mốc. Đây cũng là nội dung giáo dục quan trọng nhất của game theo chính mô tả trách nhiệm #3 của vai trò tôi — không thể hoãn. |
| **4** | 18 điều khoản bẫy + 4 cảnh báo đỏ | §17.4–17.5 | Kéo sớm hơn mốc M3 đã ghi trong bảng cũ, vì Contract Engine (M-37) đã sống từ M1 — một người chơi en-US có thể ký hợp đồng thật từ rất sớm mà không có cảnh báo bẫy bằng tiếng Anh là rủi ro tài chính thật trong game, không chỉ rủi ro UX. |
| **5** | 10 bài kiểm tra ẩn (SA-01…SA-10) | §8.5 | Cần có trước khi M2 bắt đầu playtest mở rộng, để dữ liệu năng lực của cohort tiếng Anh và tiếng Việt **so sánh được** ngay từ lần đo đầu tiên — nếu để sau, mọi so sánh M2 sẽ lệch vì 2 cohort được đo bằng công cụ khác nhau. |

**Dứt khoát đẩy SAU M2** (giữ nguyên hoặc hạ so với bảng §26.4): 9 chứng chỉ trong game (M2–M3, không chặn gameplay), 13 khái niệm thế giới chia sẻ (M3–M4), 2 Post-Mortem tương tác (M4), 6 khái niệm rủi ro tỷ giá + Post-Mortem nhập khẩu (chưa mở khóa trước M3 nên dịch sớm là lãng phí), rubric 10 nhóm năng lực (chỉ hiện khi người chơi chủ động mở Sổ tay).

### Lý do sư phạm

Dịch đúng thứ tự phụ thuộc ngược lại — dịch từ vựng gốc trước khi dịch nội dung dùng từ vựng đó — tránh việc phải sửa lại bản dịch đã chốt. Và việc đồng bộ công cụ đo (SA-01…10) giữa 2 cohort ngôn ngữ **trước** khi mở playtest mở rộng là điều kiện để mọi KPI/NL đo được ở M2 có ý nghĩa — nếu không, Chuyên gia Kinh tế và BA sẽ nhận dữ liệu không so sánh được giữa người chơi Việt và người chơi nước ngoài.

### Việc cần làm ở vai trò khác

- **Điều phối dự án:** chốt 5 khối trên là cam kết cứng trước M2; các khối còn lại được phép trễ mà không chặn mốc.
- **BA:** thêm "có bản en-US cho khối 1–5" vào Definition of Done của M2 (§9.2 backlog).
- **Tech Lead:** không build UI cho khối nào trong 5 khối trên bằng chuỗi cứng, dù bản tiếng Anh chưa có — dùng fallback locale (BR-027) thay vì hard-code.

---

## 6. Tự phản biện — nhịp khó Tháng 1–6 của Chuyên gia Kinh tế có phù hợp lộ trình sư phạm?

### Vấn đề

Đọc lại §8.2 (đường cong lợi nhuận kỳ vọng Tháng 1–6, mức Chuẩn) và §13.6 (kiểm chứng toán học đa quốc gia) của `01_economic_model_spec.md`, cần xác nhận hai việc: (a) nhịp khó theo tháng có khớp lộ trình "học qua thất bại có kiểm soát" không; (b) phát hiện của Chuyên gia Kinh tế ở §13.6 có đủ không.

### Quyết định/Đề xuất — phần (a): nhịp Tháng 1–6 nói chung PHÙ HỢP, với 2 điều chỉnh cụ thể

| Tháng | Đường cong của Chuyên gia Kinh tế | Đánh giá sư phạm |
| :--- | :--- | :--- |
| 1 | EBT −15 đến −5tr | **Phù hợp** — lỗ nhẹ (≤3% vốn chủ sở hữu khởi điểm ở mức Chuẩn), đúng mức "thất bại có kiểm soát" cho người chơi M1 Mới tập, không đe dọa sinh tồn. |
| 2 | 0 đến +8tr | **Phù hợp** — khớp đúng cơ chế "Mốc vượt BEP lần đầu" đã thiết kế là một Post-Mortem THÀNH CÔNG (§4.3 Learning Design). |
| 3 | +8 đến +18tr | **Phù hợp** — khớp thời điểm Post-Mortem mẫu Kịch bản 1 (§6.5) đặt ở tháng game thứ 3. |
| 4 | +12 đến +22tr | **Cần ghi rõ đây là kỳ vọng "vận hành đúng"** — không mâu thuẫn với các nhánh lệch (Kịch bản 4 pivot, PM-Tương tác bị hạ giá) cũng đặt ở tháng 4, vì các nhánh đó là hệ quả của lựa chọn sai, không phải đường cong mặc định. Đề nghị Chuyên gia Kinh tế thêm đúng 1 câu xác nhận điều này trong §8.2 để BA/Tech Lead không hiểu lầm là xung đột số liệu. |
| 5 | −30% so với tháng 4 (cú sốc Tết, bắt buộc) | **Cần Chuyên gia Kinh tế xác nhận một điều kiện biên ở mức Khó**: biên độ cú sốc mùa ở mức Khó là ×1,20 (§8.1) — nếu áp thêm lên trên mức sụt 30% đã "bắt buộc", người chơi mức Khó có thể chạm Cảnh báo Đỏ (§8.3) ở đúng tháng mà họ mới đạt năng lực M2–M3 (tách ngoại sinh/nội sinh), chưa chắc đã có NL-6 ở mức đủ để tự chẩn đoán đúng. **Đề xuất: biên độ ×1,20 của mức Khó không áp dụng thêm lên cú sốc mùa bắt buộc ở tháng 5** — cú sốc Tết giữ nguyên biên độ ở cả 3 mức khó, chỉ tham số khác (runway, AP limit) đổi theo độ khó. |
| 6 | +15 đến +25tr (hồi phục) | **Phù hợp** — đúng khớp điều kiện "≥6 tháng dữ liệu cho ROIC chuẩn hóa" đã xác nhận ở Mục 7.2 Economic Model. |

### Quyết định/Đề xuất — phần (b): phát hiện §13.6 của Chuyên gia Kinh tế **chưa đủ nghiêm trọng như thực tế** — Nhật Bản cũng vượt ngưỡng, không chỉ Mỹ/EU

Đây là điểm quan trọng nhất của mục này. Bảng ở §13.6 tự tính ra **Nhật Bản = 100,7% chi phí/doanh thu** ở sản lượng tham chiếu chung — nhưng phần "🔴 Phát hiện" của Chuyên gia Kinh tế chỉ nêu tên **Hoa Kỳ và Eurozone** vượt 100%, không nhắc Nhật Bản, dù con số Nhật Bản trong chính bảng đó cũng vượt 100%.

Đây không phải là chi tiết nhỏ: theo Scope Map (§2.2 backlog, DEC-024), **Việt Nam + Nhật Bản là Must cho MVP**, 4 nước còn lại là Should/Won't. Nhật Bản mở ở M3 (§25.4 Learning Design) — chính là nơi tôi đặt Post-Mortem mẫu về rủi ro tỷ giá (§25.6). Nếu baseline "vận hành đúng" ở Nhật Bản đã **không có lợi nhuận ngay từ đầu** vì lý do kết cấu (không phải vì tỷ giá, không phải vì lựa chọn của người chơi), thì:

1. Nó phá vỡ trực tiếp nguyên tắc "thất bại có kiểm soát" — thất bại ở đây không đến từ quyết định hay biến cố ngoại sinh có thể học được, mà từ một giả định tham số sai không ai thấy trước;
2. Nó khiến mọi Post-Mortem của người chơi chọn Nhật Bản **sai nguyên tắc 2 của PM-Tương tác (§19.3)**: ta sẽ phải nói "phần lớn chuyện này không do bạn" cho mọi người chơi Nhật Bản, mọi tháng — một bài học vô nghĩa vì lặp lại vô điều kiện;
3. Ví dụ Post-Mortem nhập khẩu Nhật Bản tôi viết ở §25.6 giả định quán đang có %CM 58% lành mạnh trước khi gặp rủi ro tỷ giá — con số đó không đứng vững nếu baseline Nhật Bản đã mất 100,7% doanh thu vào chi phí vận hành thuần, chưa tính tỷ giá.

**Quyết định:** đây là một yêu cầu, không phải góp ý — gửi Chuyên gia Kinh tế: **Nhật Bản phải có sản lượng tham chiếu riêng (không dùng chung mốc 3.500 ly/tháng với Việt Nam) trước M3**, cùng cách xử lý đã đề xuất cho Mỹ/EU, nhưng với mức độ ưu tiên **Cao** (ảnh hưởng MVP Must), không phải "Vòng 2 bằng playtest" (mức ưu tiên ngầm hiện tại của §13.6 áp dụng đều cho cả 2 nhóm nước). Mỹ/EU (Should/Won't) có thể thực sự chờ tới M6 như kế hoạch kỹ thuật đã ghi; Nhật Bản không thể.

### Lý do sư phạm

Toàn bộ lộ trình sư phạm Tháng 1–6 giả định một điều: thất bại luôn có thể quy về một nguyên nhân mà người chơi học được điều gì đó khi nhìn lại (quyết định, biến cố ngoại sinh có xác suất, hoặc kết hợp cả hai với tỷ trọng rõ ràng — đúng mô hình Mục 2 ở trên). Một baseline cấu trúc không thể thắng, lặp lại ở 100% người chơi chọn một quốc gia Must, không rơi vào bất kỳ nhóm nguyên nhân nào — nó phá vỡ giả định nền của toàn bộ khung Post-Mortem, không chỉ gây khó hơn mức dự tính.

### Việc cần làm ở vai trò khác

- **Chuyên gia Kinh tế:** tính lại sản lượng tham chiếu riêng cho Nhật Bản (và các nước Should/Won't khi mở sau M6); xác nhận lại bảng §13.6 với mốc mới; đưa Nhật Bản ra khỏi nhóm "có thể chờ playtest Vòng 2" trong văn bản.
- **Chuyên gia Kinh tế:** xác nhận biên độ cú sốc mùa ở mức Khó (×1,20) không áp thêm lên cú sốc Tết bắt buộc của tháng 5 (xem bảng ở trên).
- **BA:** thêm một hạng mục kiểm định mới vào Mục 14.1 backlog (REQ-ECO) yêu cầu xác nhận sản lượng tham chiếu Nhật Bản trước khi US-059/US-060 (liên quan Nhật Bản) được coi là Ready.

---

## Điểm không đồng ý với tài liệu khác

1. **Không đồng ý với cách BA đóng khung mức độ ưu tiên của X-10 (hợp đồng UGC xuyên locale) hoàn toàn ở mức Could-have.** Tôi tách: phần cảnh báo tĩnh (rẻ) nâng lên Must ngay — xem Mục 3.
2. **Không đồng ý với việc chưa đóng X-07 bằng giải pháp sẵn có.** BA/Economist đề xuất khảo sát thêm Shapley value — tôi cho rằng đây là hướng đi sai cho một hệ thống phải *trình bày được* cho người chơi; mô hình counterfactual tuần tự đã có ở §19.2 là lời giải đúng và đủ, chỉ cần đóng câu hỏi, không cần nghiên cứu thêm.
3. **Không đồng ý với cách Chuyên gia Kinh tế xếp mức độ ưu tiên của phát hiện ở §13.6.** Văn bản hiện tại coi vấn đề "sản lượng tham chiếu chung" là một việc chung cho Mỹ/EU/Nhật/Hàn/Trung Quốc, chờ "Vòng 2 bằng playtest". Tôi cho rằng Nhật Bản (MVP Must, mở ở M3) phải tách ra khỏi nhóm này và xử lý **trước M3** — xem phân tích đầy đủ ở Mục 6(b). Đây là điểm bất đồng quan trọng nhất của toàn bộ phản biện này và cần chủ dự án/điều phối viên xác nhận mức độ ưu tiên nếu Chuyên gia Kinh tế không đồng ý với cách tôi đọc số liệu của chính họ.
4. **Không đồng ý rằng một dòng cảnh báo văn bản là đủ cho due diligence lần đầu (BA quyết định #5).** Đề xuất thêm lớp sandbox trải nghiệm — xem Mục 4. Đây không phải phản đối hướng đi của BA, chỉ là đánh giá nó chưa đủ mạnh một mình.

---

*Hết tài liệu. Phản biện này không sửa đổi `02_learning_design_spec.md` — mọi thay đổi cụ thể hóa khuôn Post-Mortem (Mục 1), bẫy thứ 19 (Mục 3), sandbox due diligence (Mục 4) sẽ được đưa vào bản v0.4 của Learning Design Spec ở vòng biên tập tiếp theo, sau khi các vai trò khác phản hồi.*
