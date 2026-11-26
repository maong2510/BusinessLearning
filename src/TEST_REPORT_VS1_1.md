# Test Summary Report — VS1.1 (nền tất định + đồng hồ ngày–đêm)

Người kiểm thử: QA. Ngày: 2026-11-23. Đối tượng: bàn giao `src/HANDOFF_VS1_1.md`. Khung: `docs/phase1/07_test_plan_vs1.md` §5.1 (dòng VS1.1), TC-VS1-CLK-1, TC-VS1-DET-1.
Không sửa code thật / `docs/`. Mọi thí nghiệm phá hoại chạy trên bản sao sạch ở scratchpad; công cụ QA độc lập ở `...\scratchpad\qa\` (Program.cs, Fork.cs, exp.ps1, sm.ps1).

## 1. Số test thật (chạy lại độc lập, tuần tự, từng project)

| Project | Kết quả | Ghi chú |
| :--- | :-: | :--- |
| Sim.Tests | 226/226 | chạy trong `src/` |
| Demo.Tests | 11/11 | chạy trong `src/` |
| Infrastructure.Tests | 17/17 | Postgres local |
| Gateway.Tests | 6/6 | bản sao sạch (không build trong `src/` vì PID 25116 giữ DLL; không kill) |
| **Tổng** | **260/260** | khớp tự khai (166 + 94) |

Build bản sao sạch `CapitalPulse.slnx`: 0 warning, 0 error. Build/test Sim, Demo, Infrastructure trong `src/` không phát sinh warning. Khớp tự khai.

## 2. Xác minh tay (kết quả độc lập)

| # | Hạng mục | Cách làm | Kết quả |
| :-: | :--- | :--- | :-: |
| 1 | DayPeriodPolicy / GameClock | Bảng tay 5 đoạn (0-299 Tối, 300-659 Sáng, 660-839 Trưa, 840-1079 Chiều, 1080-1439 Tối) quét đủ 1440 phút (tổng phủ = 1440, không hở/chồng); 8 biên + 1439→0; quét 400 ngày x 1440 tick, `Day`/`MinuteOfDay` tính bằng bộ đếm tăng dần (không dùng `/` `%` của code); tick lớn (đến 2,88e9) tính bằng trừ lặp; `Of(-1/1440/int.Min/int.Max)` ném; tick âm ném; cấu hình lệch đúng ±60 nhận, ±61/không tăng ngặt/thiếu phần tử bị từ chối; `Day` tràn int ném `OverflowException`. `PeriodChanged` qua Kernel 3 ngày: 300,660,840,1080,1740,2100,2280,2520,3180,3540,3720,3960 (không có tại 1440) | **KHỚP** |
| 2 | Tất định | 2 tiến trình riêng, seed 20251117, 20.000 tick: digest `0x961BD852520DF065` cả hai = golden đã ghim. Đổi seed → `0xA4A622FAF2A3978C` (seed 20251118), `0x75C38230CE3C151C` (seed 0): băm đổi. (`EventLogHash` giống nhau giữa các seed là đúng vì chỉ có PeriodChanged.) | **KHỚP** |
| 3 | Không float/double/decimal/Math.Exp | grep độc lập toàn bộ `Domain/Street` + 17 file VS1.1 + `WorldState/TimeSystem/SimulationKernel`: 0 vi phạm (2 hit là chuỗi/`ExpNegQ32`). Mutation trên bản sao: thêm `double x` vào Street → test quét BẮT; `System.Math.Exp` → bắt; file Street mới có `double` → bắt. **KHÔNG bắt**: literal `1e5` trong Street; `Convert.ToDouble(1)`; `double` trong file ngoài danh sách cứng (`Domain/Time/Bad.cs` mới, `SimulationKernel.cs`). Xem BUG-008 | **ĐẠT có lỗ hổng** |
| 4 | Poisson | Luồng `StreetSpawn`, 72 seed (gồm 0, 1, 2, ulong.Max, 0x8000…, seed lẻ) x 1e5 mẫu, λ = 0,905 / 0,214 / 2,0 / 4,0 / 4,5: max abs(z) ≤ 2,94, 0 seed vượt 3σ; phương sai trong ±5% mọi trường hợp; kênh `CounterRng` mean z ≤ 1,42; chi-bình-phương pmf (6 bậc tự do) 5,8–8,9 (< 22,5). Không phụ thuộc seed cố định. Lưu ý: λ nhập theo milli nguyên nên 0,2145 phải làm tròn thành 214 hoặc 215 (sai 0,23% tương đối) — ghi nhận, không phải bug | **KHỚP** |
| 5 | `ExpNegQ32` | Tính lại bằng PowerShell BigInteger (Taylor 2^200): m = 0,1,214,905,2000,3999,4000 → 4294967296, 4290674475, 3467534910, 1737494166, 581260615, 78743774, 78665070 — trùng 100% với bảng commit | **KHỚP** |
| 6 | RngStream +StreetSpawn=12 | Cài lại SplitMix64 + xoshiro bằng PowerShell BigInteger: stream 0 first=8945441860101984405, stream 11 first=16085628819434273597, stream 12 first=3918806482198665330 và `Derive` — trùng C# (Count=13). Seed stream i chỉ phụ thuộc (seed, i) nên thêm cuối không đổi 12 luồng cũ | **KHỚP** |
| 7 | Bảng sinh lại = file commit | test `FixedMathTableGeneratorTests` xanh trong 226; 7 điểm bảng đối chiếu độc lập ở mục 5 | **KHỚP** |

## 3. Bug

| ID | Mức | Tiêu đề | Tái hiện / dữ liệu | Thực tế vs kỳ vọng |
| :-: | :-: | :--- | :--- | :--- |
| BUG-007 | **Major** (tiềm ẩn, không chặn VS1.1) | `WorldState.Events` là tham chiếu: fork/snapshot state dùng chung `EventBuffer` | `qa fork`: k1 = Kernel seed 1 chạy 300 tick (tick 300 có PeriodChanged, `LastTickEvents.Count=1`); `k2 = new SimulationKernel(initialState: k1.CurrentState)`; `k2.AdvanceTick()` ⇒ `k1.LastTickEvents.Count = 0`, `ReferenceEquals(buffer) = true` | Kỳ vọng: fork độc lập (như `RngStreams` copy-by-value, §3.4.1 sandbox "trên bản copy"). Thực tế: k2 xóa/ghi buffer của k1. Hash không hỏng (đã tính trước khi k2 chạy) nhưng sự kiện Gateway/what-if/replay bị hỏng. Sửa: Kernel luôn cấp buffer riêng khi nhận `initialState`, hoặc đưa buffer ra ngoài state |
| BUG-008 | Minor | `NoFloatInVs11SourceTests` có lỗ hổng | Mutation trên bản sao: `var q = 1e5;` / `Convert.ToDouble(1)` trong `Domain/Street/PoissonInt.cs` ⇒ test vẫn xanh; thêm `Domain/Time/Bad.cs` hoặc sửa `SimulationKernel.cs` có `double` ⇒ vẫn xanh | Kỳ vọng: bắt mọi float trong `Domain.Street` và file VS1.1. Regex không có literal mũ `\d+[eE]`, không có `ToDouble`/`Int64BitsToDouble`/`Half`; danh sách file ngoài Street là cứng, thiếu `SimulationKernel.cs` và file VS1.x mới. Đề xuất: quét cả `Domain/**` + `Application/**` hoặc dùng analyzer CP0001/CP0002 |
| BUG-009 | **Major** cho VS1.3 (không chặn VS1.1) | `SimEvent` chỉ có 2 đối số, lệch §20.8 | `SimEvent(Seq, Code, Sec, AgentId, Arg0, Arg1)`; bảng §20.8.2 có sự kiện 3–6 đối số (JoinedQueue 3, OrderPlaced 4, IncidentStarted 6, Spawned có `nodePath` biến độ dài); `EventLogHasher` chỉ băm Arg0/Arg1, không băm số đối số | VS1.3 buộc đổi cấu trúc ⇒ đổi định dạng `canonicalBytes` ⇒ golden `EventLogHash` VS1.1 vỡ, cần chốt trước khi đóng băng schema v1 |

Không có Critical/Blocker.

## 4. Đánh giá các điểm "spec thiếu/mâu thuẫn" (HANDOFF §8 thực tế có 6 điểm, không phải 7)

| # | Rủi ro cho VS1.3–1.5 | Nhận xét |
| :-: | :-: | :--- |
| 1 (§3.4.1 fixed ulong/Count 12 vs 13) | Thấp | Đã thực hiện đúng §20.2; chỉ cần cập nhật mã mẫu |
| 2 (TickResult vs WorldState) | Thấp | Chỉ cần ghi chú là bản lược giản |
| 3 (`WorldState.Events` vs `StreetState.Events`) | **Cao** | Đã chứng minh lỗi chia sẻ buffer (BUG-007). Thêm: khi VS1.3 thêm `StreetState` (SoA) cũng là tham chiếu, `StateHasher` hiện KHÔNG băm nó ⇒ phải quyết định rõ cái gì vào `StateHash` (agent SoA bắt buộc vào, buffer không). Cần chốt trước VS1.3 |
| 4 (thiếu tham số PERT) | Trung bình | Chỉ chặn VS1.5 (INC/sự cố, thời gian chuẩn bị); VS1.3–1.4 dùng bếp giả độ trễ cố định nên không vướng. Economist phải chốt trước VS1.5 hoặc đổi sang Erlang/Exp đã có |
| 5 (`u8 sec`, `Seq` không vào hash) | Trung bình | `sec` ∈ 0..59 vừa u8, hợp lý. `Seq` bỏ khỏi `EventLogHash` nghĩa là seq trùng/lệch chỉ lộ qua `NextEventSeq` trong `StateHash` (tổng) chứ không theo từng sự kiện; ảnh hưởng Resume/replay (VS1.4). Rủi ro lớn hơn là số đối số không được băm (BUG-009): hai sự kiện khác độ dài đối số có thể trùng byte. Chốt schema v1 trước VS1.4 |
| 6 (`transitionHalfWindowMinutes` ngoài Sim) | Thấp | Hợp lý (tham số trình diễn). Cần ghi vào VS1.2 loader để không lẫn vào `rulesetVersion` |
| (không có mục 7) | — | HANDOFF §8 chỉ liệt kê 6 điểm, không phải 7. Điểm liên quan nằm ở §6.5 ("StateHash mỗi tick, chưa làm chế độ Release mỗi 1.440 tick"): rủi ro thấp, chi phí chưa đo thấy |

## 5. Kết luận theo tiêu chí exit VS1.1 (`07` §5.1)

| Tiêu chí | Kết quả |
| :--- | :-: |
| CLK-1 (1440 phút, 8 biên, vắt nửa đêm, không hở/chồng, day tăng 23:59→00:00) | Đạt (test của Tech Lead + bảng tay độc lập của QA) |
| DET-1 (cùng seed, 2 lần cùng process + 1 process riêng) | Đạt (golden `0x961BD852520DF065`, đổi seed → đổi hash) |
| Vector xoshiro / Poisson / `Exp*` | Đạt (Poisson 72 seed x 5 λ; Exp 7 điểm BigInteger; stream 0/11/12 độc lập) |
| Baseline xanh, 0 warning mới | Đạt (260/260, 0 warning) |

**Kết luận: PASS CÓ ĐIỀU KIỆN (Conditional Pass).** Mọi tiêu chí exit VS1.1 đạt, không có Critical/Blocker nên không chặn bàn giao cho VS1.2. Điều kiện: (a) BUG-009 phải xử lý/chốt schema trước khi bắt đầu VS1.3 (thêm sự kiện nhiều đối số); (b) BUG-007 phải sửa trước VS1.4 (snapshot/resume/replay) và chốt hash của `StreetState` cùng lúc; (c) BUG-008 sửa cùng lượt VS1.2 (rẻ). Chưa kiểm hiệu năng/đồng thời vì ngoài phạm vi VS1.1.

Hạn chế của lượt kiểm thử này: `FixedMathTables.g.cs` chỉ đối chiếu độc lập 7/20.386 điểm (phần còn lại dựa vào test BigInteger của Tech Lead); không chạy soak > 20.000 tick.
