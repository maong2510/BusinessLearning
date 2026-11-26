# CHECKPOINT VS1.4 (Tech Lead) - doc dau tien khi tiep tuc sau khi bi ngat

Quy uoc: DA XONG = da build + test xanh va kiem tra that; DANG DO = co file nhung chua kiem; CHUA = chua lam.
Moi buoc xong => cap nhat file nay NGAY. Khong dung git (khong commit). Chay `dotnet test` tung project, tuan tu.

Xac minh gan nhat (2026-11-25): Sim.Tests 386 xanh; Infrastructure.Tests (loc Street) 27 xanh; golden `tests/golden/street/slice1.{events,snapshots}.jsonl` ton tai (147 tick, 149 dong events).

## A. Dieu kien QA truoc VS1.4

| # | Buoc | Trang thai | Bang chung / ghi chu |
| :-: | :--- | :-: | :--- |
| A1 | Chot bang ma `04` Sec 20.8.2 (+ Sec 20.8.2a) va ma khop | DA XONG | spec `04` v0.11.4; StreetEventCodes, StreetEventJsonEncoder |
| A2 | Sua so do Sec 20.2 (canh Paying->Seated) | DA XONG | `04` v0.11.4; AgentStateMachineTests 24 canh |
| A2b | Dua van ban de xuat FSM-2 cho BA vao HANDOFF | DA XONG | `src/HANDOFF_VS1_4.md` muc 8 (khong sua `07`) |
| A3 | Chot wire/golden (BUG-013 seq/tick/sum; BUG-014 stationId) | DA XONG | StreetSliceGoldenTests, golden da sinh lai (thay doi co chu y, ghi HANDOFF) |
| A4 | BUG-010 theo Eco 18.9 (dong ho kien nhan EnterConfirmed->PrepStarted, T_i=90s+Exp<=45', giu ghe truoc hang, Combined/Split, dwell<=150') | DA XONG | StreetPatienceOracleTests (3 vi du tay A/B/C); mutation check bat duoc |
| A5 | BUG-012 kich ban it ghe (I=5000, 14 ghe, seed 21) | DA XONG | StreetPatienceOracleTests; bat BUG-010 khi vo hieu hoa patience |
| A6 | BUG-011 (scanner v2), BUG-015 (kernel fault), gap #9 (StreetState ngoai WorldState) | DA XONG | NoFloatInVs11SourceTests, SimulationKernel.IsFaulted, IWorldStateExtension |

## B. VS1.4

| # | Buoc | Trang thai | Ghi chu |
| :-: | :--- | :-: | :--- |
| B1 | `StreetViewReducer` C# + P-SNAP >= 10.000 buoc | DA XONG | Presentation.Shared/Street; StreetViewReducerTests |
| B2 | JS: canon.js (FNV-1a 64 BigInt + canonical) + reducer.js | DA XONG | `src/CapitalPulse.Web/street/view/reducer/`; selftest 18/18 (Edge headless, 2026-11-25) khop golden tung tick |
| B3 | JS: geometry.js, timeline.js (di bo toi o, khong glide co dinh), light.js (11 khoa), presentationClock.js, hud.js, ambient.js | DA XONG | selftest: lien tuc <= 0,7 m/khung o 4x; anh sang lien tuc |
| B4 | Host tinh ASP.NET toi thieu `src/CapitalPulse.Web.Host` + them vao slnx | DA XONG | build 0 warning; `dotnet run --project CapitalPulse.Web.Host -- --port 5173` |
| B5 | `street-selftest.html` + Edge headless + test C# tu dong | DA XONG | `Infrastructure.Tests/StreetViewerBrowserTests.cs` (4 test, xanh): selftest 18/18, street.html draw<=60/tri<=60k, host chi doc |
| B6 | `street.html` + `street/view/{scene,app}.js` + `street/street.css` | DA XONG (can tinh chinh) | 20 draw call, ~14k tam giac; da xem anh chup (Read) 3 thoi diem |
| B7 | `styles.css`: 4 token (O-7) trong `body.street` | DA XONG | selftest kiem getComputedStyle |
| B8 | Anh chup headless + doc bang Read | DA XONG | luu o thu muc Temp (street_*.png) |
| B9 | Test phat lai het replay o 4x khong loi | DA XONG | StreetViewerBrowserTests (thu toi da 3 lan do dong ho ao Edge khong deu) |
| B10 | Viec chu du an phai nhin bang mat | DA XONG | HANDOFF muc 7 |

## C. Dong goi

| # | Buoc | Trang thai |
| :-: | :--- | :-: |
| C1 | Test tung project tuan tu | DA XONG | Sim 386, Demo 11, Gateway 6 (ban sao sach), Infrastructure 62 = 465 (baseline 442), 0 fail |
| C2 | Cap nhat `src/README.md` | DA XONG | muc "MOI - VS1.4" |
| C3 | Viet `src/HANDOFF_VS1_4.md` | DA XONG | |

TOAN BO A, B, C DA XONG (2026-11-25). Con lai (khong chan): chu du an xem bang mat (HANDOFF muc 7); cap nhat `04` Sec 20.10 muc 2 ve cach di bo thay "don hang 400 ms" (SPEC GAP, luot tai lieu sau); BA sua `07` FSM-2.

## Ghi chu thiet ke cho luot sau (B2..B6)

- Toa do: X dong, A-side o z am (camera o z duong nhin ve -z de +X o ben phai). worldX = xCm/100 (cua so 70..130 m), worldZ = -yCm/100. Cua quan = node 3 (97.5, -1.5). Quan A6 x 95..100.
- Timeline: moi agent co danh sach doan {t0, kind walk(path,speed) | hold(x,z)} + startPose; pos = lerp(startPose, raw, smoothstep((t-t0)/glideSec)); glideSec = 0.4 s thuc * gameSecPerRealSec. Hang doi: vi tri = ham cua chi so trong mang; khi hang doi doi, agent con lai nhan doan hold moi (don hang).
- Vi tri/tien do: khong dung float cho tien; JS khong cong/tru tien; gio/buoi chi lay tu `clk` (khong `Date`).
- Ma trang thai agent: 1 Walking, 2 AtDoor, 3 QueuedOrder, 4 Ordering, 5 WaitingSeat, 6 WaitingPrep, 7 Seated, 8 Paying, 9 Leaving.
- Ma su kien: xem `StreetEventCodes.cs`; reducer JS phai khop `StreetViewReducer.cs` (da doc).
