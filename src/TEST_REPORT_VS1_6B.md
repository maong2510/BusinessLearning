# Biên bản QA VS1.6B (Tester, 2026-11-26; bản rút gọn do điều phối viên ghi)

**Kết luận:** **PASS CÓ ĐIỀU KIỆN**. Không Critical/Blocker. BUG-025..028 đóng thật; BUG-029/030 còn lọt đột biến mới → BUG-031/032 (Minor, lỗi của test, không chặn VS1.7).

**Số test thật:** build `--no-incremental` 0 warning/0 error; Sim 501, Demo 11, Gateway 6, Infrastructure 93 = **611/611**. Golden giống từng byte.

**Kiểm lại:** 025 (F2 hạt 130: 27 đơn, 1.350.000, 0 đơn > 100.000; biên B / B+500 đúng); 026 (Postgres: lỗi giữa lô không để lại gì, phát lại đủ 3 bút toán); 027/028 (đúng tại t_close; thẻ JS để VS1.8).

## Bug mới
- **BUG-031:** bộ quét no-float lọt `System.Math .PI`, `System.Environment .TickCount64` (khoảng trắng trước dấu chấm), `BitConverter.ToHalf`. Gợi ý: regex `\.\s*`, thêm `ToHalf`.
- **BUG-032:** test chống lộ số lọt (a) `<progress value=N>` trong thẻ sự cố, (b) `<output>` ngoài UI sự cố, (c) vùng `aria-live` có div con trước con số. Script `scratchpad\qa6b_mut030.ps1`.

## Ghi chú
- `ILedgerStore.AppendBatchAsync` mặc định không nguyên tử; lớp bọc không ghi đè sẽ ghi dở dang.
- Mất ACK ⇒ flush trả 23505 mãi; VS1.8 phải coi 23505 cả lô là "đã ghi".
- Thuê người ở t_close−1/−2: `TempStaff` vẫn 1 tới hết ngày.

## Cần quyết
BA: thanh tiến trình có bị coi là lộ số không. Tech Lead: bỏ cài đặt mặc định `AppendBatchAsync`?, xử lý 23505. Economist: lương cho người thuê ở t_close−1 (DEC-181).
