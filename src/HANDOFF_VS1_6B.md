# Biên bản bàn giao VS1.6B — vòng sửa BUG-025..030 (sau QA VS1.6)

Từ: Tech Lead. Cho: Tester/QA (kiểm), BA, Economist, chủ dự án. Nguồn: `src/TEST_REPORT_VS1_6.md`; `01` v0.10.7 §18.12; `03` DEC-181..185; `07` TC-VS1-INC-10/14/15. `04` → **v0.11.8**. Mốc: `src/CHECKPOINT_VS1_6B.md`. Tech Lead **không tự nghiệm thu**. Không commit git. **Không làm VS1.7.**

## 1. Số test thật (từng project riêng, tuần tự; `dotnet build CapitalPulse.slnx --no-incremental`: 0 warning / 0 error)

| Project | VS1.6 | VS1.6B |
| :--- | :-: | :-: |
| Sim.Tests | 489 | **501** (+12) |
| Demo.Tests | 11 | 11 |
| Gateway.Tests | 6 | 6 |
| Infrastructure.Tests (`CP_REQUIRE_BROWSER=1`, Edge + Postgres thật) | 89 | **93** (+4) |
| **Tổng** | 595 | **611**, 0 fail |

Chạy tại chỗ (không có tiến trình `CapitalPulse.*` nào đang chạy; không kill gì).

## 2. Từng bug

| Bug | Sửa | Bằng chứng (số thật) |
| :-- | :-- | :-- |
| **BUG-025** (PRC-1) | `StreetEngine.OrderDone`: trước `PlaceOrder`, `ListedPriceMinor[store] > BudgetMinor[slot]` ⇒ `BalkedInQueue{PriceTooHigh, waitedSec}` + `BeginLeaving` (nhả quầy/ghế); không `TicketId`, không bút toán, **không** `NoteWalkout`. Helper đếm W_10 trong test (`StreetIncidentTests.IsInc01Walkout`, `StreetInc01GoldenTests`) bỏ `PriceTooHigh`. | `StreetPriceRulePrc1Tests` (7): **T-P1** D1/D5/S7/S130, đổi giá mỗi 3 tick trong 9 mức (45.000…10.000.000): 102/103/82/79 đơn, 11/13/8/19 khách rời vì giá, 0 vi phạm (giá khóa = giá hiệu lực tại tick `OrderPlaced` ≤ B_i; khách rời: 0 vé/`PrepStarted`/đơn sổ; `WalkoutTotal` = số lượt bỏ không gồm giá). **T-P2** (F2 hạt 130, công ty 960941, 10.000.000 ở 948..967): **N_paid = 27** (Economist ước ≈ 27), doanh thu **1.350.000** = 50.000 × 27, 0 đơn > 100.000, 5 khách rời quầy, chạy lại cùng hash. **T-P3** hạt 130: hàng 3 người tick 945, giá 10 triệu từ 946 ⇒ 6 khách rời vì giá trong 10 tick, 0 `IncidentStarted`, `WalkoutTotal` = 0. **T-P4** 96 ngày: 2.068 khách vào lúc 50.000 tới quầy lúc 55.000, rời 10,735% (kỳ vọng 9,999% ± 1,979%); từng khách: rời ⇔ B_i < 55.000. **T-P5:** golden Infra 18/18 không đổi. **Đột biến:** bỏ kiểm ⇒ 7/7 đỏ; gọi `NoteWalkout` cho giá ⇒ 7/7 đỏ (gồm T-P3). |
| **BUG-026** | Chọn **nguyên tử** (phương án A). `ILedgerStore.AppendBatchAsync(IReadOnlyList<LedgerAppend>)` (mới, mặc định lặp `AppendAsync` cho fake test); `PostgresLedgerStore` ghi cả lô trong 1 giao dịch; `LedgerSystem.PostFnbSale` dựng Sale/Cogs/Packaging rồi ghi 1 lô, `Entries` chỉ thêm khi cả lô thành công (`PostInternal` bỏ, thay bằng `Build`). | Postgres thật, `LedgerAtomicSalePostgresTests` (công ty 960981+, dọn sau test): lỗi FK ở bút toán 2 (sau khi Sale đã INSERT trong giao dịch) ⇒ **0** event/entry; phát lại ⇒ đủ 3 bút toán, CM đọc lại = calculator **30.960 đ**; phát lại lần 2 ⇒ 23505, vẫn 3. Mất ACK sau COMMIT ⇒ đơn đủ 3, phát lại bị 23505. Gọi trực tiếp lô có cặp 2 hỏng ⇒ 0 dòng của lô, đơn cũ của company giữ nguyên. Sim `LedgerAtomicBatchTests`: 1 lô/đơn, khóa `:Sale/:Cogs/:Packaging`, lỗi ⇒ `Entries` rỗng. **Đột biến** (lô Postgres ghi từng giao dịch) ⇒ 2/3 đỏ (lost-ACK xanh là đúng). |
| **BUG-027** (DEC-181) | `StreetState.ResponseDeadlineTick(slot) = min(IncWindowEndTick, StoreNextToggleTick khi quán đang mở)`; `EnqueueResponse` từ chối `WindowClosed` khi `t_apply ≥ t_deadline`; engine kiểm lại đầu tick bằng cùng hàm. Không thêm trường. | `StreetIncidentDeadlineTests` TC-INC-14: F2 thứ Sáu, **hạt 10/12/18 (đúng ca Tester)** sự cố mở 1306/1305/1296: v=1319 ⇒ `WindowClosed`, `TempStaff` = 0 suốt ngày, hash cuối = bản không gửi, kết thúc 1320 resolution 3; v=1318 ⇒ `Accepted`, `ShiftChanged` ở 1319. Khối 400 ngày: 12 sự cố còn mở lúc đóng ⇒ 12/12 `WindowClosed`, 0 nhận. **Đột biến** (bỏ t_close) ⇒ 3/3 đỏ (khối: 10 lệnh được nhận). TC-INC-10 cũ vẫn xanh. |
| **BUG-028** (DEC-182) | Hàm thuần `StreetState.CountdownTicks(deadline, v) = deadline − 1 − v`. **Không** nới cửa sổ. | TC-INC-15: 4 sự cố, 134 tick (120 hạn start+30, 14 hạn đóng cửa): `N(v) ≥ 1 ⇔ Accepted`, `N ≤ 0 ⇔ WindowClosed` (thử trên fork); N(start+28)=1, N(start+29)=0. **Thẻ JS chưa đổi** (`incidents.js` vẫn `start+dur−t`): `07` xếp HUD thật vào VS1.8. |
| **Fixture** | `BeverageFixture` c_pack mang đi 4.000 → **2.000** (C-88); `LessonCoverage` 70% dẫn §18.12.8 (C-89). | Bảng tay test: mang đi 30.960/30.410/29.910; kiểm chéo kỳ vọng ×100: 3.060.250 (= 30.602,5) / 3.260.250 (= 32.602,5). |
| **BUG-029** | Bộ quét: raw string (`"""`, `$"""`, `$$"""`, số nháy ≥ 4), `\w*BitsToDouble/…`, `DoubleTo*Bits`, `TotalProcessorTime/UserProcessorTime/ProcessorCount/WorkingSet64/System.Diagnostics`, method group `X.Sqrt;`, `Sqrt<T>(`; quét **mọi** thư mục project Sim trừ bin/obj. Allowlist thêm `ILedgerStore.cs` async/await (cài đặt mặc định, ngoài tick). | +17 mẫu xấu, +3 mẫu tốt (raw string chứa token là chuỗi, `Rounding.Floor`, `.Ticks`). **Đột biến** `CapitalPulse.Sim/ZzMut029/ZzMut029.cs` (raw string có `"` rồi `Double`, `UInt64BitsToDouble`, `TotalProcessorTime`) ⇒ đỏ đúng 4 token; đã xóa. |
| **BUG-030** | `StreetViewerBrowserTests.AssertNoSideChannelLeaks`: `<title>` phải = title tĩnh của `street.html`; mọi vùng `aria-live`/`role=status|alert|log|timer|marquee`/`aria-atomic` **ngoài** UI sự cố không chữ số (trừ `#shopBadge` phải khớp mẫu "Hàng chờ N · làm N · ngồi N"/"ĐÓNG CỬA"); cấm `attr(` trong mọi CSS (file liên kết, `<style>`, `style=`); `data-*`, `aria-valuenow/min/max` trong UI sự cố không chữ số (ngoại lệ `#incToast data-tick`). Gắn vào ca 965 chưa chạm và ca toast 1006. | Edge 16/16. Self-check (không cần Edge) trên `street.html` thật: bản sạch qua; 6 đột biến (title, aria-live, role=alert, CSS `attr(data-count)`, `style=attr()`, `aria-valuenow`) đều đỏ. **Chưa** chạy đột biến trên `app.js` bản sao trong Edge (như BUG-024) — đề nghị Tester làm. |

## 3. Golden
**Không đổi gì**: `rulesetVersion` giữ `vs1.6-d`/`vs1.6-s`, `eventLogHash`, `end.stateHash`, snapshot giống từng byte (golden Infra 18/18). Lý do giữ phiên bản: golden không có lệnh giá, p = 50.000 = min B_i nên PRC-1 luôn chấp nhận (Eco 18.12.5); DEC-181 không đổi gì khi đóng cửa sau start+30. Đề xuất tăng `rulesetVersion` ở VS1.7 cùng `LeverChanged` khi lệnh giá lên wire.

## 4. Số đổi có chủ ý (chỉ tiền Ledger, do c_pack 2.000)
T4 CM ngày: D hạt 1 **4.897.960 → 4.991.960** (+47 đơn mang đi × 2.000); S hạt 7 **4.241.400 → 4.321.400** (+40 × 2.000); S hạt 130 **3.935.050 → 4.005.050** (+35 × 2.000). Postgres `DailyChannelReportReader` Takeaway CM **1.344.270 → 1.438.270** (+47 × 2.000); DineIn giữ 3.553.690. Số đơn, doanh thu, hash không đổi.

## 5. Rủi ro / chưa làm
1. Dữ liệu dở dang ghi **trước** VS1.6B (Sale có, Cogs thiếu) không tự bù: phát lại vẫn 23505 cả lô. Phương án B nếu cần: `ON CONFLICT DO NOTHING` theo từng khóa trong cùng giao dịch + báo số bút toán bù. Chỉ ảnh hưởng DB test cũ (vd công ty 960953 của Tester).
2. `ILedgerStore.AppendBatchAsync` mặc định **không** nguyên tử — chỉ dùng cho fake; mọi store thật phải ghi đè (ghi trong XML doc).
3. Thẻ JS đếm ngược chưa theo `N(v)`; thời lượng L4 khi thuê sát giờ đóng (DEC-181 "ngoài phạm vi") chưa xử lý.
4. `LeverChanged` (DEC-183), T5, `DayReconciliationService` (DEC-184) — VS1.7/VS1.8, không thuộc vòng này.
5. Kênh phụ BUG-030 kiểm trên DOM dump: `insertRule` CSSOM không thấy trong DOM (đã chặn gián tiếp bằng cấm chữ số trong `data-*` của UI sự cố).

## 6. Việc cho vai trò khác (ghi nhận, không làm)
- **BA (phần bỏ dở):** dòng ma trận truy vết US-103/US-107 + changelog `03`; cấp DEC cho C-85/C-86/C-88 và đưa T-P1..T-P6 vào `07`; xác nhận số DEC trống tiếp theo (`03` ghi DEC-186). Bổ sung `07` TC-INC-14 điểm đo "khối": đã đo trên 12 sự cố còn mở lúc đóng / 400 ngày.
- **Economist:** thời lượng/chi phí L4 khi `ADD_STAFF` áp ở `t_close − 1` (vẫn trả đủ 4 giờ?) — câu hỏi DEC-181.
- **Tester:** kiểm lại BUG-025..030 (đột biến riêng), T-P1..T-P5, Postgres BUG-026, đột biến BUG-030 trên bản sao `app.js` trong Edge.
- **Chủ dự án:** không có gì mới để xem bằng mắt (cảnh không đổi).
