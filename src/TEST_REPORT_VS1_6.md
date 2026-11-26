# Biên bản QA VS1.6 (Tester, 2026-11-26; bản rút gọn do điều phối viên ghi)

**Kết luận:** VS1.6 = **PASS CÓ ĐIỀU KIỆN**. Không Critical/Blocker. BUG-022/023/024 và LoadBand 80% đóng thật. 6 bug mới: BUG-025..030.

## 1. Số test thật
`dotnet build CapitalPulse.slnx --no-incremental`: 0 warning, 0 error. Sim 489, Demo 11, Gateway 6, Infrastructure 89 (`CP_REQUIRE_BROWSER=1`, Edge + Postgres thật) = **595/595**.

## 2. Kiểm độc lập (công cụ riêng `scratchpad\qa6`, bản sao `vs16qa`)
- **T3:** 30 lượt, 503–978 đơn; lệch lũy kế cuối ngày ≤ 0,65 khách; phương thức theo `PaymentStarted` ≤ 0,65.
- **T4:** CM = p − 16.000 − c_pack − round(μ·p) − 1.040; D hạt 1: 156 đơn/4.897.960; S hạt 7: 135/4.241.400; S hạt 130: 125/3.935.050; 6.816 đơn có đổi giá, lệch 0.
- **BR-055/V-01:** biên giá đúng; lệnh bị từ chối không đổi hash; có/không `StreetPosAdapter` hash bằng nhau.
- **Postgres** (công ty 960951–960953): khớp bảng tay, ΣNợ = ΣCó, flush lại 295/295 bị chặn, dữ liệu demo không đổi.
- **BUG-022:** 100 sự cố; start+29 nhận 97/97, start+30 `WindowClosed`, sau kết thúc `IncidentEnded`.
- **Golden:** chỉ đổi `rulesetVersion` và `end.stateHash`.
- **Soak:** 20 công ty × 30 ngày, 67.266 đơn, 0 vi phạm.

## 3. Bug mới
| ID | Mức | Nội dung |
| :-: | :-: | :--- |
| BUG-025 | Major (Critical nếu mở đòn bẩy giá) | Giá khóa lúc `OrderPlaced` nhưng không kiểm lại ngân sách (`StreetEngine.cs` ~dòng 628, `PlaceOrder`). F2 hạt 130, công ty 960941, `Inc01Scenario.DefaultParams`: tick 947 đặt giá 10.000.000, giữ 20 tick → 3 đơn 10 triệu, doanh thu 31.350.000 thay vì 1.750.000. |
| BUG-026 | Major (sửa trước flush sống VS1.8) | `PostFnbSale` ghi 2–3 bút toán rời; mất kết nối sau Sale, flush lại bị 23505 nên Cogs/Packaging không bao giờ ghi (công ty 960953, đơn `1-0-3`, D hạt 11; CM khai cao 21.040 đ). Gốc ở `LedgerSystem`. |
| BUG-027 | Minor (Major khi có L4, VS1.7) | Lệnh áp đúng tick đóng cửa vẫn `Accepted`; F2 S hạt 10/12/18, `ADD_STAFF` ở tick 1319 → `TempStaff` = 1 suốt 240 phút khi quán đóng. Mong đợi hạn = min(start+30, đóng cửa). |
| BUG-028 | Minor (BA quyết) | Thẻ hiện "Còn 1 phút" ở tick start+29 nhưng lệnh gửi lúc đó áp ở start+30 và bị từ chối. |
| BUG-029 | Minor (test) | Bộ quét no-float lọt: raw string lệch dấu nháy, `Double`, `Sqrt`, `BitConverter.UInt64BitsToDouble`, `TotalProcessorTime.Ticks`, thư mục ngoài Domain/Application. |
| BUG-030 | Minor (test) | Test Edge chống lộ số vẫn xanh với `document.title`, `aria-live` ngoài UI sự cố, CSS `attr(data-count)`, `aria-valuenow`. |

## 4. INFO
`QuotaAllocator` chỉ đảm bảo lệch < 1 với 2 hạng mục (6 hạng mục: 1,22). T3 đo ở `OrderPlaced` lệch tới 1,1 (BA ghi rõ điểm đo). Router coi 23505 là `Failed`; bindings guard nguồn cầu nằm trong RAM, không dọn (VS1.8). Chế độ S vẫn dùng quota.

## 5. Điều kiện
Trước mở đòn bẩy giá (VS1.7): BUG-025. Trước L4 (VS1.7): BUG-027. Trước flush sống (VS1.8): BUG-026. BUG-029/030 làm cùng VS1.7. `DayReconciliationService` + T5 chưa có, chưa nghiệm thu.

## 6. Cần quyết
Economist+BA: BUG-025. BA: BUG-027, BUG-028. Tech Lead: cách sửa BUG-026.
