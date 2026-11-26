# CHECKPOINT VS1.5B (Tech Lead) - "vong sua VS1.5" - doc dau tien khi tiep tuc sau khi bi ngat

Quy uoc: DA XONG = da build + test xanh va kiem tra that; DANG DO; CHUA. Moi buoc xong => cap nhat NGAY. Khong git. `dotnet test` TUNG project, tuan tu (KHONG slnx). Web.Host (cong 5173, PID 32308) KHONG kill/KHONG build vao thu muc dang chay. Infrastructure/Gateway/Demo test tren ban sao sach scratchpad neu apphost bi khoa.

Baseline: Sim 450, Demo 11, Gateway 6, Infrastructure 82 = 549.

Nguon: `docs/phase1/01_economic_model_spec.md` v0.10.4 18.9-18.10; QA `src/TEST_REPORT_VS1_4_VS1_5.md`.

## Quyet dinh thiet ke da chot
- INC-01 ket thuc (Eco 18.10.3): tai dau tick tau > start: W10(tau)=0 (600 s gan nhat khong luot bo ve) VA tau >= tauMin; tauMin = start+30 (responseWindowTicks); neu nguoi choi AP DUNG ADD_STAFF o tick k (that su them duoc nguoi) => tauMin = k+10 (thay, khong max). resolution 3 (Expired) CHI khi quan dong cua; con lai 1 Player (co quyet dinh) / 2 Auto. Khong dung L_tol, bo `Inc01ClearTicks`.
- StreetState tag STS4: `IncClear` (int[]) thay bang `IncDecisionTick` (long[], -1 = chua ap dung dong bay cong suat) + dem `ResponsesRejected`.
- BUG-018: ADD_STAFF khong them duoc (da du MaxTempStaff / het slot) => tu choi co ly do: `EnqueueResponse` tra `ResponseResult` (NoCapacity...), o dau tick van kiem lai; KHONG ghi Decision.
- BUG-017: AddTempStaff goi TryStartKitchen.

## Tien do
| # | Buoc | Trang thai | Ghi chu |
| :-: | :--- | :-: | :--- |
| 1a | Engine INC-01 luat moi + STS4 | CHUA | |
| 1b | BUG-017/018 + test tai hien QA | CHUA | |
| 1c | StreetKitchenOracleTests (T6/T15 oracle dung) | CHUA | |
| 1d | StreetIncidentTests viet lai (T19-T22) | CHUA | |
| 1e | Fixture F2 + chon hat giong + golden inc01.* sinh lai + rulesetVersion | CHUA | |
| 1f | Cap nhat 04 S20.5.2/20.7/20.13 | CHUA | |
| 3a | BUG-019 siet test Edge | CHUA | |
| 3b | BUG-020 bit lo quet no-float | CHUA | |
| 3c | BUG-021 chu bien hieu + ?t=abc + ?dist= | CHUA | |
| 4 | INFO: AssertReleaseSafe / incidents.json vao duong mac dinh hoac ghi HANDOFF | CHUA | |
| 5 | README + HANDOFF_VS1_5B + context pack muc 4-5 + chay lai test sach | CHUA | |

## Cap nhat 1 (engine)
- 1a DA SUA CODE (chua chay test day du): StreetState STS4 (IncDecisionTick, ResponsesRejected, TempStaffCap, WalkoutsInWindow, ResponseResult), StreetEngine.Incidents luat moi + BUG-017/018 (AddTempStaff -> TryStartKitchen; reject co ly do), SimulationKernel.SubmitStreetResponse, StreetParams.Inc01PostLeverTicks thay Inc01ClearTicks, Inc01Scenario F1/F2/F3 (F2 mac dinh, seed 130, staff tick 959; khao sat 400 hat: seed 130 hang cao nhat 9, 1 su co 953->1003, staff -> 969).
- Con lai cua buoc 1: sua/viet lai tests (StreetIncidentTests, StreetKitchenOracleTests, StreetKitchenEngineTests dung Inc01Scenario), golden Infrastructure, 04 S20.

## Cap nhat 2
- DA XONG (Sim.Tests 465 xanh, tren `src/`): 1a engine STS4 + luat R12; 1b BUG-017/018 (+ StreetResponseFixTests, dot bien da kiem: go TryStartKitchen -> do; bo reject -> do; StreetInvariants them "khong slot bep ranh khi con ve cho"); 1c StreetKitchenOracleTests (T6 P-K, T15 oracle chuoi/tich phan 13,95% +-1,5, Erlang-4 10,8%, co dinh 9,0%, cong thuc cu chi la can tren); 1d StreetIncidentTests viet lai (T19-T22; HourlyFixtureChoice cho nghiem thu ca ngay: F1 Tu 39,3%/0,47, F1 Sau 72,4%/1,23, T21 giam 83-86%, thoi luong 16,1-16,4).
- Hat giong F2 chon: 130 (khao sat 400 hat, khong can F3). StaffResponseTick = 959.
- CON LAI buoc 1: 1e golden Infrastructure (inc01.*, inc01_staff.*, slice1.* vi STS4 hash doi; rulesetVersion), JS selftest, 1f spec 04 S20.

## Cap nhat 3
- 1e DA XONG: golden regen (tren ban sao `scratchpad/vs15b`, copy ve `tests/golden/street`): slice1 chi doi hello.rulesetVersion `vs1.5b-d` + end.stateHash; inc01/inc01_staff = F2 seed 130 (953->1003; staff 959->969). JS selftest doi chuoi `vs1.5b-s`. CHUA chay lai Infrastructure.Tests day du + JS Edge.
- 1f DA XONG 04 S20.5.2/20.7/20.13 (con: header v0.11.6 + CHANGELOG + S20.8 golden paragraph).
- VIEC BO SUNG TU DIEU PHOI (lam SAU vong sua): Phu luc C `00i_brief` (DEC-164..167): hat giong che do S dan xuat tu (worldSeed, companyId, tick) bang CounterRng/SplitMix64, test tai lap (cung dau vao -> cung EventLogHash; cong ty khac -> chuoi khac), telemetry phu bai hoc theo nguoi choi (du lieu tong hop); ghi 04 S20 (bump patch); neu re thi code + test, khong thi ghi HANDOFF (VS1.8).

## Cap nhat 4
- DA XONG: 3a BUG-019 (VisibleCardText + dot bien A/B tren ban sao: ca hai do dung), 3b BUG-020 (regex gach duoi + Complex + GC; self-check 11 mau xau + 1 mau tot moi), 3c BUG-021 (bien 2048px, cao 0,95 m khong vuot 3,5 m [mai hien che]; ?t/?dist/?speed an toan + `dist` in o khung perf; 5 test Edge). Da doc anh chup: "CÀ PHÊ · A6" co dau o zoom 34 m. 4: StreetEngine tu AssertReleaseSafe khi dung catalog mac dinh; incidents.json van chua noi vao runtime (VS1.8) -> HANDOFF.
- Test that: Sim.Tests 465; Infrastructure 87 (CP_REQUIRE_BROWSER=1, ban sao sach vs15b). Demo/Gateway chua chay lai.
- CON LAI: README, HANDOFF_VS1_5B, context pack muc 4-5, Demo+Gateway test, VIEC BO SUNG (hat giong theo cong ty).

## Cap nhat 5 (sau khi bi ngat 5 gio; kiem tra lai trang thai that)
- Sim.Tests 475 xanh tren `src/` (465 + 10 moi: ScenarioSeedAndLessonCoverageTests). Da lam xong code Phu luc C: `Domain/Simulation/ScenarioSeed.cs` (Derive/ForCompany/ForMoment/ForDay, ScenarioStream), `Application/Street/LessonCoverage.cs` (+LoadBand), `StreetEngine.PeakUtilizationBps` (khop Eco: 60,5/75,3/94,1/125,5%). Vector co dinh: ForCompany(20251123,960001)=9755607390723110995, ForMoment(...,1440)=3773663613223255306.
- CON LAI: 04 S20.4B (ghi dan xuat hat giong + telemetry), README, HANDOFF_VS1_5B, context pack muc 4-5, chay lai Infrastructure/Demo/Gateway tren ban sao (syncb.sh trong scratchpad), bao cao.

## Cap nhat 6 - TOAN BO DA XONG (2026-11-25)
- 04 v0.11.6 (S20.4B moi, 20.5.2, 20.7, 20.8, 20.13, changelog), README, HANDOFF_VS1_5B, context pack muc 4. Test that: Sim 475, Demo 11, Gateway 6, Infrastructure 87 (CP_REQUIRE_BROWSER=1, ban sao sach) = 579; 0 fail, 0 warning. Web.Host 5173 khong dung toi.
- Con lai (khong thuoc vong nay): Tester kiem lai; BA 07 S4; Economist/Giang vien (HANDOFF_VS1_5B muc 5); VS1.8: noi incidents.json + ScenarioSeed vao Gateway.
