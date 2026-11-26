# Test Summary Report — VS1.2 (Street model) + VS1.3 (Agent FSM, scheduler, cầu D, quầy/bếp giả, log vàng)

Người kiểm thử: QA. Ngày: 2026-11-23. Đối tượng: `src/HANDOFF_VS1_2.md`, `src/HANDOFF_VS1_3.md` (v0.11.2). Khung: `docs/phase1/07_test_plan_vs1.md` §5.1 (dòng VS1.2, VS1.3), TC-VS1-A4, FSM-1/2, DET-1, DEM-1, T0.
Không sửa code thật / `docs/`. Mọi thí nghiệm phá hoại chạy trên bản sao (`...\scratchpad\vs13`, `vs13mut`). Công cụ QA độc lập: `...\scratchpad\qa2\` (Program/Rig/Vs12/Vs13/Stress/Nav.cs, `gen_nav.ps1`, `nav_oracle.txt`) và `...\scratchpad\mut.sh`.

## 1. Số test thật (chạy tuần tự, từng project, `--no-incremental`)

| Project | Kết quả | Ghi chú |
| :--- | :-: | :--- |
| Sim.Tests | 373/373 | trong `src/`, 0 warning |
| Demo.Tests | 11/11 | trong `src/` |
| Infrastructure.Tests | 52/52 | trong `src/`, Postgres local |
| Gateway.Tests | 6/6 | bản sao sạch (PID 25116 vẫn khóa DLL; không kill), 0 warning/0 error |
| **Tổng** | **442/442** | khớp tự khai; 0 warning mới |

## 2. Bug cũ VS1.1 — xác nhận đã đóng thật

| Bug | Kịch bản QA tái hiện | Kết quả |
| :--- | :--- | :-: |
| BUG-007 | k1 seed 1 chạy 300 tick (`LastTickEvents.Count=1`) → `k2 = new SimulationKernel(initialState: k1.CurrentState)` → `k2.AdvanceTick()` → `k1.LastTickEvents.Count` vẫn 1, khác buffer; `CurrentState.Events/Street == null`. Thêm bản Street: fork giữa chừng (`CaptureStreet()`), k2 chạy 400 tick, k1 không đổi, k1 chạy tiếp 400 tick ⇒ `StateHash` và `EventLogHash` == k2 | **ĐÓNG** |
| BUG-008 | Bản sao `vs13mut` + 1 file `Domain/Street/QaMut.cs`/lần: `double`, `(long)1e5`, `Convert.ToDouble` → test quét **ĐỎ cả 3**; thêm `7m`, `Int32BitsToSingle`, `Decimal` cũng bắt. Baseline sạch xanh | **ĐÓNG cho 3 ca đã báo**; còn lỗ hổng mới — xem BUG-011 |
| BUG-009 | `SimEvent` 6 đối số + `nodePath`: đổi 1 đối số, đổi độ dài (5 vs 5+"0"), bỏ/đổi 1 phần tử nodePath, đổi `seq`, đổi `sec`, ranh giới tick (2 sự kiện/1 tick vs 2 tick) ⇒ **mọi trường hợp hash khác**; 7 đối số và `sec=60` bị từ chối | **ĐÓNG** |

## 3. VS1.2 — xác minh độc lập

| Hạng mục | Cách làm | Kết quả |
| :--- | :--- | :-: |
| `layoutHash` bất biến | 6 biến thể file tự tạo: CRLF, LF, BOM+CRLF, minified, đảo ngược khóa + đảo mảng + tab, Unicode-escape chuỗi ("SpawnWest"); đảo `a`/`b` của cạnh | cả 6 = `e8a4e5db…bd080` (golden); đổi `seats` 24→25 hay `source` ⇒ hash khác (đúng). Chuỗi có U+FEFF đầu vào `LoadFromJson(string)` bị từ chối rõ ràng (BOM qua file thì OK) |
| File sai bị từ chối rõ | 27 file tự tạo gồm 5 yêu cầu: trường lạ (`extraField`), khóa trùng, kiểu sai (`"1"`, `24.5`, `7e3`, số > int), cạnh `lenCm` < khoảng cách thẳng (3249 < 3250; cửa 149 < 150), đồ thị rời (bỏ cạnh 2-4); cộng dấu phẩy thừa, comment, rác cuối file, `null`, rỗng, `[]`, NaN, lồng sâu, cạnh trùng, tự nối, ppm sai tổng, closeMin sai, doorNode lạ, tên khóa sai hoa/thường, xCm ngoài đoạn, id âm | **27/27** ném `StreetLayoutValidationException` có thông báo + đường dẫn (vd `edges[3].lenCm=3249 ngan hon khoang cach thang ... (dx=-3250)`, `do thi khong lien thong: nut [4,5] khong toi duoc tu nut 0`). Fuzz riêng 3.000 mutant (byte flip + thay giá trị rác): 2.935 từ chối gọn, 65 chấp nhận (hợp lệ), **0 ngoại lệ lạc loài** |
| `NavGraph.Route` | 30 đồ thị ngẫu nhiên (4–9 nút, id thưa, độ dài 100/200/300 để có hòa), oracle **PowerShell độc lập** (Floyd–Warshall + liệt kê mọi đường đơn giản, chọn ngắn nhất rồi nhỏ nhất theo từ điển dãy node-id), 1.218 truy vấn mọi cặp (84 cặp có ≥ 2 đường ngắn bằng nhau) | **0 lệch** (đường, độ dài, `Distance`); xáo thứ tự khai báo nút/cạnh: 0 lệch; hòa 1→4 qua 2 hoặc 3 chọn `1,2,4` |
| `StoreSchedule` | 17:00–26:00 mọi ngày (1020–1560): quét 21 ngày × 1.440 phút so bảng tay: **0 sai**; 01:50 mở, 01:59 mở, 02:00 đóng, 02:05 đóng; chỉ thứ Sáu (dow 5): mở 17:00 T6 → 02:00 T7, ngày kế 01:50 mở, 01:50 T6 **không** mở (14 ngày đúng); dow 6 vòng sang dow 0; `NextToggleTick` = 1560; closeMin = open+1440 hợp lệ, +1441 / open=1440 / dow=7 / chồng lấn qua nửa đêm bị từ chối | **KHỚP** (lưu ý INFO-2) |
| Validator Little | Tay: perHour = 360·95.000ppm → 34.200 → ×1,22 → 41.724 → ×0,7292 → 30.426 (làm tròn lên); λ = 508 milli/phút; W = ⌈10.400/120⌉ + 480 = 87 + 480 = 567 s; flow = ⌈508·567/60⌉ = 4.801; + 24 ghế = **28,8**; trần 0,8×128 = **102,4**. Code: 508 / 567 / 4.801 / 28.801 / 102.400 | **KHỚP**. 96, **97 qua** (101,8), **98 bị từ chối** (102,8 > 102,4, thông báo ghi số); trần 256 bị bác với luật VS1–VS2, nhận với luật VS3; I=6000 bị Little bác (103,8), I=6001 bị bác ở miền giá trị |
| Cửa sổ 60 m trong 200 m | file mẫu 7.000–13.000 ⊂ 0–20.000; nút ngoài đoạn bị từ chối | Đạt |

## 4. VS1.3 — xác minh độc lập

**(a) Số tay vs code.** Λ_tick(I=800, 16h, thứ Tư d=0,98) = 800·0,095·0,98/60 = 1,2413 → **Λ^walk = 0,9052** (code 905.180 micro = 905 milli), F_ped = 3.017, nền = 2.112; fixture I=360: 558.600 micro / 407.331 micro; MNL 3 quán + U0 tay (exp) = 23,70 / 18,80 / 45,36 / 12,14 % vs code 2.370/1.880/4.536/1.214 bps; fixture 16h = 59,001 % vs 5.900 bps; `Pr(balk)` θ=0,2, Lq=7, L_tol=4 = **15 %** vs 1.500 bps (Lq=4 → 0; Lq=20 → 80 %; trần 10.000). Chu trình dịch vụ: 16,5 s → 17; bếp 1,957×60 = 117,4 → 117; thanh toán tay 19,76/13,17/16,47 → code 20/13/16 s. **KHỚP toàn bộ.**

**(b) Tất định 2 tiến trình.** Hai process `dotnet` riêng (PID 53032 và 52540, build Release, khác build Debug của TL), seed 20251123: `eventLogHash 40a69ff373ff944b`, `stateHash 15090a4c99dbf02e`, 164 sự kiện, tick cuối 1106, trùng golden footer; file golden trong bản sao giống hệt file repo (`cmp`). Đổi seed: 20251124 → `7e1733ada65659e9/6b7f66e9f5a51bbe`; seed 0 → `9b19679411b9dc80/87e1a43667e5ddbb` (khác). **ĐẠT.**

**(c) Bất biến FSM, seed MỚI** (ngoài 1–1.000): slice 300 seed (1.000.001–1.000.300) + 50 (5.000–5.049) + 3 seed lớn (9·10⁹, 2⁶⁴−616…): 0 vi phạm. Thêm 7 ngày × seed 4242, 3 ngày × 777777, 60 ngày × seed 99 (15.435 agent, 129.383 sự kiện) kiểm **từng tick**: đúng 1 `Spawned` và 1 `Despawned`/agent; #Spawned = #Despawned + #active (log, bộ đếm state và quét slot); `Seq` liên tục; thời gian không giảm; mỗi agent có đơn đúng 1 `OrderPlaced` và đúng 1 sự kiện kết thúc (PaymentCompleted hoặc AbandonedWaiting); `ticketId` duy nhất, liên tục; `OutcomeCounts` khớp log; sau khi hết agent: ghế/hàng đợi/quầy/seat-wait trống, heap scheduler chỉ còn lịch đóng-mở. **ĐẠT** — nhưng xem BUG-012 (slice không đa dạng) và BUG-010 (vi phạm do tôi tự thêm bất biến "chờ ghế ≤ kiên nhẫn").

**(d) Đầu ra thật `slice1.events.jsonl`** (parse lại bằng code của QA, ngữ pháp viết tay từ sơ đồ §20.2): 18 agent, 164 sự kiện; 7 × `[Spawned, StoreDecision(PassBy, reason 4), Despawned]`, 8 × `[Spawned, StoreDecision, JoinedQueue, OrderPlaced, PrepStarted, PrepCompleted, Served, PaymentStarted, PaymentCompleted, Seated, LeftStore, Walk, Despawned]` (dine-in), 3 × như trên không `Seated` (takeaway 27 % ≈ 30 %). **0 chuỗi lạ, 0 agent kẹt, 0 hai Despawned, 0 thanh toán trước đơn, thời gian không giảm.** Thời gian dịch vụ kiểm theo giây: đặt đơn ≥ 17 s sau vào hàng, bếp đúng 117 s, thanh toán đúng 20/13/16 s theo phương thức, đi tới cửa = ⌈cm/120⌉. Ngồi 72,9–104,6 phút (±20 % của 90). Lưu ý: file **không có `seq`** (BUG-013).

**(e) Spec gap #1 (`PaymentCompletedSit`) — không tạo hành vi sai.** Ghế đặt lúc `OrderDone`, giải phóng ở `BeginLeaving`. Quan sát: 60 ngày + 3 kịch bản thiếu ghế (1, 3, 6 ghế) + tải cao: cờ `SeatReserved` chỉ ở Ordering/WaitingPrep/Paying/Seated, `Seated` luôn có ghế, **không leak ghế**, hết agent ⇒ `SeatOwner` toàn −1; ghế tối đa dùng = đúng số ghế; dwell 38,9–107,9 phút (11/299 ca < 72 phút do cắt đóng cửa; đúng thiết kế `min(dwell, T_close + 25')`); `LeftStore` muộn nhất **22:25:00** = 22:00 + 25'; `OrderPlaced` muộn nhất 21:45 (lastOrder 15'). Rủi ro còn lại là *tài liệu* (sơ đồ §20.2) — xem mục 6.

**(f) Quota D.** Σ intent/ngày: 28 ngày × 2 seed: **257 hoặc 258**, tổng 7.203 vs 7.204,0 kỳ vọng (257,2858 × 28), trung bình 257,250 — lệch tuyệt đối mỗi ngày < 1. Theo giờ khớp bảng tay (vd 16h: 25 vs 24,4; 19h: 20 vs 19,3). Kênh takeaway 30,00 % (kỳ vọng 30 ± 2), phương thức 45,0/44,0/11,0 (45/44/11 ± 2), phân khúc 42,0/18,0/22,0/12,0/6,0 (± 3). **ĐẠT.**

**(g) Tải / tràn số / trần.**
* Layout hợp lệ theo validator (Little pass) chạy 3 ngày: I=3000/30 ghế, 5000/20, 5900/20, 6000/20, 4000/40, 2000/70: `maxActive` 50–**82 / 128** (Little 63,9–99,9 ≤ 102,4 — cận trên bảo thủ đúng), hàng đợi tối đa 6, 0 leak, 0 kẹt, hết agent về 0. Cấu hình 1.200×90 ghế và 800×97 ghế bị validator bác (đúng).
* Bỏ qua validator (QA, `LittleParams` vô hiệu) để ép tràn: I=6000 + 96 ghế ⇒ `InvalidOperationException: StreetState day (128 agent): vuot tran Sim cung; khong cat am tham` — **trần 128 hoạt động, không cắt âm thầm**; cap 4 cho kết quả tương tự (xem BUG-015 về trạng thái sau ngoại lệ).
* 2 quán (thêm node/lot/storefront; 2 quầy ở quán 2; θ=0,8, L_tol=1, quầy 150 s để ép hàng đợi): 295–346 balk/ngày × 3 seed, 137–155 agent tìm lại (re-search) — 0 vi phạm bất biến, ngữ pháp đúng.
* Số nguyên: `SimSecond` là `int` nhưng dùng `checked` ⇒ tại tick 35.791.xxx (ngày game 24.855) ném `OverflowException`, không tràn âm thầm; `NextAgentId` uint; `DemandAccMicro` long; MulDiv 128-bit. Không tìm thấy tràn âm thầm.

## 5. Bug

Không có Critical / Blocker.

| ID | Mức | Tiêu đề | Tái hiện | Thực tế vs kỳ vọng |
| :-: | :-: | :--- | :--- | :--- |
| **BUG-010** | **Major** | Khách ở `WaitingSeat` **không có đồng hồ kiên nhẫn** nếu kiên nhẫn đã hết trong lúc đang ở quầy | `qa2 bug10`: sample + `intentPerDay=5000`, `seats=20` (validator Little **chấp nhận**), Beverage, seed 21, tick 1 → 4.319. Ví dụ agent 144 (tick 463–577); tổng **102/10.719 agent (0,95 %)**; `qa2 life`: 360 ý định/ngày + 1 ghế: chờ từ vào hàng tới đặt đơn **101,3 phút**, vòng đời tới 193,7 phút | `Patience` chỉ lên lịch **một lần** lúc vào hàng (`StreetEngine.ArriveDoor`), tại đó bị bỏ qua khi agent đang `Ordering`; sau đó `OrderDone → NoSeat → WaitingSeat` không còn sự kiện nào ⇒ chờ đến khi có ghế (tới ~100+ phút, FIFO ⇒ có thể vượt `T_max` 240' khi hàng chờ ghế dài). Kiên nhẫn 5–16 s (≈ 4–6 % khách do mô hình mũ + `clamp ≥ 1`) < 17 s quầy gọi món là đủ. Kỳ vọng (Eco 18.3.2(3), spec §20.2 `SeatPatienceExpired`): chờ ghế phải bị chặn bởi kiên nhẫn (hoặc quyết định tường minh "chờ ghế không giới hạn"). Hậu quả: bán hàng bị đếm thành đơn hoàn tất thay vì `BalkedInQueue(NoSeat)`, giữ slot Sim lâu ⇒ sai `CMLoss`/A5 (VS1.6) và sai ước lượng Little |
| BUG-011 | Minor | Bộ quét "không float / không tất định" còn lỗ hổng (3 lỗ cũ đã đóng) | `mut.sh` — mỗi file 1 dòng trong `Domain/Street/QaMut.cs`; test `NoFloatInVs11SourceTests` **xanh** với: `7 * .5`; `Math.Asin(1)`, `Math.Tanh(1)`, `Math.PI`; `TimeSpan.FromTicks(5).TotalSeconds`; `HashCode.Combine(1,2)` và `"abc".GetHashCode()` (ngẫu nhiên hóa theo process); `TimeProvider.System.GetUtcNow()`; `Environment.TickCount64`; `$"{1e5}"` (lỗ trong chuỗi nội suy); `System.Numerics.Vector2` | Kỳ vọng đỏ. Không có vi phạm thật trong mã hiện tại (đã grep `Domain/Street`, `Application/Street`), nên chỉ Minor; nên bổ sung danh sách `Math.*` (cấm tất cả trừ Max/Min/Clamp/Abs/Sign), `HashCode`, `GetHashCode`, `TimeProvider`, `Environment.TickCount`, regex `(?<![\w.])\.\d+`, quét lỗ nội suy, hoặc dùng Roslyn analyzer CP0001/CP0002 |
| BUG-012 | Minor (chất lượng test) | "1.000 seed" của slice VS1.3 không đa dạng: mọi seed cho đúng 11 Completed + 7 PassedBy | `qa2 fsm 1000001 300`: 5.400 agent = 300 × (11 + 7); 0 `BalkedAtDoor`, 0 `BalkedInQueue`, hàng đợi tối đa 0 | Bất biến FSM 1–6 trên slice không chạm nhánh balk/kiên nhẫn/NoSeat/re-search; chúng chỉ được các test khác của TL phủ ở số lượng nhỏ. BUG-010 lọt chính vì lỗ này. Đề nghị thêm 1 kịch bản tải/ghế ít vào bộ bất biến (QA đã có: `qa2 stress`, `qa2 multi`) |
| BUG-013 | Minor (chặn kiểm BR-052 ở VS1.4) | `slice1.events.jsonl` không mang `seq`; khác khung `Delta` mẫu §20.8.3 | Đọc file: dòng tick `{"t","clk","h","ev":[[code,sec,agentId,...]]}` | §20.8.1/20.8.3: `seq` liên tục không lỗ (BR-052), client dedupe/phát hiện lỗ theo `seq`; khung mẫu có `"k","street","tick","seq":[a,b],"sum"`. Với file hiện tại reducer/test JS không thể kiểm "không lỗ" hay dedupe; tên khóa `t` vs `tick` cũng lệch. Cần chốt trước khi sinh golden VS1.4 |
| BUG-014 | Minor | `JoinedQueue.stationId` luôn = 1 | `qa2 multi`: quán 2 có 2 quầy, mọi `JoinedQueue` có arg1 = 1 | §20.8.2: `storefrontId, stationId, queueLenAfter`. Engine gán hằng `1` (quầy chỉ biết sau `CashierFree`). Client VS1.4 vẽ khách vào quầy nào sẽ sai nếu dùng trường này; nên đổi đặc tả ("0 = chưa gán") hoặc phát quầy ở `OrderPlaced` |
| BUG-015 | Minor | Ném ngoại lệ vì chạm trần Sim để tick dở dang | `qa2 stress overflow`: cap 4, I=6000: ném ở tick 367; state sau đó `Tick=367` (đã tăng), `EventLogHash` không cộng sự kiện tick đó, sự kiện `Spawn` đã pop bị mất; gọi lại `AdvanceTick()` **không ném** và chạy tiếp | Spec: "assert + cảnh báo vận hành" — hợp lệ khi coi là lỗi chết. Nhưng nếu host bắt ngoại lệ và chạy tiếp thì replay không còn đúng. Nên đặt Kernel vào trạng thái "faulted" (chặn `AdvanceTick`) hoặc làm tick nguyên tử |

Thông tin (không phải bug): **INFO-1** `SimSecond` int tràn (có `checked`, ném) ở tick 35,79 triệu (ngày game 24.855; online shard 10 s/tick ≈ 11,3 năm thực) — comment ghi "259.200 tick"; **INFO-2** `StoreSchedule` cuộn vòng tuần ⇒ lịch qua nửa đêm của dow 6 (hoặc "mọi ngày") làm Day 0 00:00–02:00 "đang mở" dù chưa có đêm trước (tick đầu phát `StorefrontState` mở); không ảnh hưởng fixture 06–22h, cần Economist chốt khi có lịch qua đêm thật; **INFO-3** `LeftStore.emotion` luôn 8.000 trong golden (không ai chờ > 50 % kiên nhẫn) — đường cong cảm xúc chưa được golden phủ; **INFO-4** Test plan FSM-2 liệt kê thứ tự không có `Seated`; thực tế dine-in AtPickup chèn `PaymentCompleted → Seated → LeftStore` (đúng hành vi spec gap #1, cần sửa test plan).

## 6. Đánh giá 9 điểm spec gap (HANDOFF_VS1_3 §8 có 9 điểm, không phải 7; "vòng namespace" là điểm #9)

| # | Điểm | Rủi ro | VS1.4 (hiển thị) | VS1.5 (bếp thật) | VS1.7 (Ledger) | Nhận xét QA |
| :-: | :--- | :-: | :-: | :-: | :-: | :--- |
| 1 | Thiếu cạnh `Paying→Seated` AtPickup (`PaymentCompletedSit`) | Thấp–TB | **Phải sửa sơ đồ** — reducer C#/JS cài FSM từ sơ đồ, thiếu cạnh = lệch client/server | Dwell chiếm ghế quyết định công suất | Doanh thu ghi ở `PaymentCompleted` (trước `Seated`): đúng AtPickup | Hành vi **đã được kiểm thực nghiệm, không sai** (mục 4e). Việc còn lại là cập nhật §20.2 + test plan FSM-2 |
| 2 | Mã số `reasonCode/channel/method/emotion` tạm đặt | **CAO** | **Chặn**: client hiển thị biểu tượng/`reasonCode` theo số; đổi số sau = vỡ golden + client | Thấp | **Cao**: A5 (`CMLoss`/`LostSale` theo `reasonCode`), method vào bút toán | Phải chốt vào §20.8.2 **và bổ sung các mã cùng nhóm cũng đang tạm**: `Despawned.outcome` (1 Completed … 6 PaymentFailedExit), `StoreDecision.outcome` (0/1), `StorefrontState.openState`, `Spawned.persona` (0–4 theo Eco 2.8) và `emotion` (bps 0–10.000, miền/giá trị 8.000 mặc định). Cần thêm cách xử lý `reasonCode` khi PassBy nhiều quán (hiện `NotInterested` mặc định; `PriceTooHigh`/`StoreClosed` chỉ khi mọi quán loại) vì A5 dựa vào đó |
| 3 | `Choose(ctx,rng)` → `EnterBps` | Thấp | Không | TB — mô hình thật cần ctx (hàng, giá) | TB | Cập nhật bản nháp; giữ interface thuần hàm |
| 4 | Λ micro-intent thay milli | Thấp | Không | Không | Thấp | Đã kiểm: T0 < 1/ngày chỉ đạt với micro (QA 28 ngày). Ghi vào §20.4 |
| 5 | Eco 18.8.6(6) đồng hồ kiên nhẫn | **TB–Cao** | Thấp | **Cao** (TC-VS1-FSM-3: hàng rỗng ⇒ ~0 % bỏ về) | Cao (L1) | **BUG-010 liên quan trực tiếp**: định nghĩa "kiên nhẫn" chưa phủ trạng thái `WaitingSeat`. Economist phải chốt trước VS1.5 |
| 6 | Dwell ×2,2 (sống ảo), jitter ±20 % tạm | Thấp–TB | Thấp | TB (công suất ghế) | Thấp | Ngồi 72,9–104,6 phút đúng ±20 %. Little vẫn dùng ghế = cận trên nên an toàn |
| 7 | Eco 18.8.7 `t_prep` vs OrderStation + bếp tách | TB | Thấp | **Cao**: ρ = 0,60 chỉ xuất hiện khi KitchenQueue thật; INC-01 không kiểm được trước VS1.5 | TB | Chấp nhận hoãn; ghi rõ TC-VS1-INC-1 chỉ chạy được từ VS1.5 |
| 8 | Budget/Fixed choice placeholder | Thấp | Không | Thấp | **TB**: giá niêm yết ≠ tham chiếu lọc khách bằng `U[1;2]` — cần Economist thay bằng LogNormal trước khi tính `CMLoss` | |
| 9 | Vòng phụ thuộc `Simulation ↔ Street` | Thấp | Không | Thấp | Thấp–TB | Quét `using`: chỉ `WorldState.Street` (Simulation → Street) và `Street/PoissonInt.cs` (Street → Simulation) — phạm vi rất hẹp, cùng assembly nên build được, nhưng sẽ chặn tách assembly Street (VS3, nhiều phố) và LedgerSystem sẽ phải sống cùng assembly. Sửa rẻ: đưa `StreetState` ra khỏi `WorldState` (Kernel đã sở hữu và chỉ cài trong lúc chạy) hoặc `IStreetState` + chuyển `RngStream` xuống `Domain.Primitives` |

## 7. Kết luận theo tiêu chí exit (`07` §5.1)

| Giai đoạn | Tiêu chí | Kết quả |
| :--- | :--- | :-: |
| VS1.2 | 5 file layout sai bị từ chối kèm thông báo | Đạt (27/27) |
| VS1.2 | `layoutHash` ổn định CRLF/LF (+ BOM, minify, đảo khóa) | Đạt (6 biến thể) |
| VS1.2 | Fuzz 1.000 file không crash | Đạt (QA 3.000 mutant, 0 crash; TL 1.000) |
| VS1.2 | Đoạn 200 m + cửa sổ 60 m (DEC-148) | Đạt |
| VS1.2 | Little 28,8 vs 102,4; 97/98 ghế | Đạt; NavGraph 1.218 truy vấn 0 lệch; StoreSchedule đúng |
| VS1.3 | A4 (#Spawned = #Despawned + #active; mỗi đơn 1 kết thúc) | Đạt (mọi seed/kịch bản, kể cả 60 ngày và tải) |
| VS1.3 | FSM-1 (≥ 3 seed mới, 1 outcome/agent, T_max 240') | Đạt về bất biến; **BUG-010** cho thấy T_max không được bảo đảm theo thiết kế khi thiếu ghế (vòng đời tối đa quan sát 193,7') |
| VS1.3 | FSM-2 (thứ tự sự kiện, AtPickup trả khi nhận món) | Đạt (golden thật, 0 chuỗi lạ) |
| VS1.3 | T0 (D) < 1 khách/ngày | Đạt (257/258, tb 257,25 vs 257,29) |
| VS1.3 | `EventLogHash` bằng nhau 2 process | Đạt (`40a69ff373ff944b`) |
| VS1.3 | CPU/sự kiện thật được ghi | Có số của TL (~5,9 µs/sự kiện, Debug); QA chạy 60 ngày game + 129k sự kiện + kiểm từng tick trong < 1 s (Release) — nhất quán, **chưa đo p99/tick stress** (ngoài phạm vi VS1.3) |

**Kết luận: VS1.2 = PASS. VS1.3 = PASS CÓ ĐIỀU KIỆN (Conditional Pass).** Không có Critical/Blocker nên không chặn bàn giao BA/VS1.4 bắt đầu thiết kế; BUG-010 (Major) phải đóng trước khi coi kinh tế khách của VS1.5 là đáng tin.

## 8. Điều kiện phải xong trước VS1.4

1. **Chốt bảng mã §20.8.2** (spec gap #2 + `Despawned.outcome`, `StoreDecision.outcome`, `openState`, `persona`, `emotion`) và đưa vào golden; client chỉ được dùng sau khi chốt. (Chủ sở hữu: Tech Lead + BA/Economist cho `reasonCode`.)
2. **Cập nhật sơ đồ §20.2** với cạnh `Paying→Seated` (gap #1) và test plan FSM-2 (có `Seated`).
3. **BUG-013:** quyết định định dạng golden/wire (`seq`, tên khóa `t`/`tick`, `sum`) trước khi sinh `tests/golden/street/*.jsonl` dùng chung C#/JS; **BUG-014** chốt nghĩa `stationId`.
4. **BUG-010:** sửa (hoặc Economist/BA xác nhận "chờ ghế không giới hạn" là chủ ý và ghi vào spec) — bắt buộc trước VS1.5, nên làm cùng VS1.4 vì reducer sẽ vẽ trạng thái chờ ghế.
5. Bổ sung 1 kịch bản tải/ít ghế vào bộ bất biến (BUG-012) để tất cả thay đổi FSM sau này chạm được các nhánh balk/kiên nhẫn/NoSeat/re-search.
6. (Khuyến nghị, không chặn) BUG-011, BUG-015, vòng namespace (#9), O-7 (4 token màu) cần chủ dự án trả lời.
