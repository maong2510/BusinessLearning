# CHECKPOINT VS1.6 (Tech Lead) - doc dau tien khi tiep tuc sau khi bi ngat

Quy uoc: DA XONG = da build + test xanh va kiem tra that; DANG DO; CHUA. Khong git. `dotnet test` TUNG project, tuan tu (KHONG slnx). Khong kill tien trinh. Khong sed -i/perl -i.

Baseline (VS1.5B): Sim 475, Demo 11, Gateway 6, Infrastructure 87 = 579.

Nguon: `src/TEST_REPORT_VS1_5B.md` (BUG-022..024), `04` S20.13 hang VS1.6, S20.4/S20.5.1 (T3/T4, A-1..A-6), S20.6 (khoa gia BR-055).

## Tien do
| # | Buoc | Trang thai | Ghi chu |
| :-: | :--- | :-: | :--- |
| 1 | BUG-022 WindowClosed/IncidentEnded + TC-INC-10 | DA XONG | ResponseResult 6/7; StreetState.EnqueueResponse(applyTick); Kernel truyen Tick+1; dot bien applyTick=-1 => 2 test do; da khoi phuc |
| 2 | BUG-023 quet no-float mo rong | DA XONG | using static, alias ngoai CapitalPulse, .Average, BigInteger.Log, ham Math khong tien to/qua alias; quet ca file goc project + csproj/Directory.Build; dot bien file ZzMut023.cs => do 4 token; da xoa |
| 3 | BUG-024 test Edge aria-label/title/toast | DA XONG | AssertNoImpactNumbersOutsideCard + test toast t=1006; dot bien tren ban sao scratchpad/vs16mut (mut024.ps1): C/D/F/H deu do; app.js ban sao da khoi phuc |
| 4 | LoadBand High >= 80% (04 S20.4B + LessonCoverage.cs) | DA XONG | HighFromBps=8000; F1 Tu/F1 Sau/F2 = Low/Mid/High khong doi |
| 5 | VS1.6 QuotaAllocator (T3) | DA XONG | T3 D 3 ngay: 471 don, mang di 141 (141,30), tien mat 212 (211,95), QR 207 (207,24), the 52 (51,81) |
| 6 | VS1.6 per-order CM identity (T4) + gia khoa luc OrderPlaced | DA XONG | STS5, StreetPos.cs (IStorefrontMenuPort/FixedStorefrontMenu/StreetPosAdapter), LedgerOutbox guard nguon, LedgerOutboxRouter; StreetLedgerVs16Tests 12 test; dot bien (gia luc tra, eta 55%) => do; da khoi phuc. Sim.Tests 489 xanh |
| 6b | Infrastructure: golden end.stateHash (STS5) + test Postgres A-2 (DailyChannelReportReader) | DA XONG | golden backup scratchpad/golden_vs15b; chi doi rulesetVersion vs1.6-d/-s + end.stateHash (slice1 87342356005d4529, inc01 3de22858b5e0c3ef, inc01_staff a4da8222c958a352); eventLogHash + snapshot giu nguyen. Postgres: 156 don, DineIn 109/5.450.000/CM 3.553.690, Takeaway 47/2.350.000/1.344.270 |
| 7a | Test that toan bo | DA XONG | rebuild slnx 0W/0E; Sim 489, Infrastructure 89 (CP_REQUIRE_BROWSER=1, tai cho - khong co tien trinh CapitalPulse nao chay), Demo 11, Gateway 6 = 595 |
| 7 | Chay lai test tung project + 04 + context pack + HANDOFF_VS1_6 | DA XONG | 04 v0.11.7 (header, changelog, 20.4B, 20.6, 20.7, 20.8.2, 20.8 golden, 20.13); README; context pack muc 2+4; HANDOFF_VS1_6.md. TOAN BO VS1.6 (pham vi vong nay) XONG; khong bat dau VS1.7 |

## Thiet ke VS1.6 da chot (Tech Lead)
- STS5: agent `PriceMinor`/`MenuVersion` (khoa luc OrderPlaced, co PriceLocked); quan `ListedPriceMinor`/`StoreMenuVersion`; hang cho doi gia (`EnqueuePriceChange`, V-01: [1.000;10.000.000], boi 500; ap dung DAU tick ke tiep, BR-055). Spawn/ReSearch dung gia hien hanh cua quan (gia tri ban dau = StreetParams.ListedPriceMinor => hanh vi + EventLogHash KHONG doi; chi end.stateHash golden doi).
- `IStorefrontMenuPort` + `FixedStorefrontMenu` (Beverage: p 50.000 [18.8.7], c_ing 16.000 [01 4.2], psi 650 [1.5], pack dine-in 0 / takeaway 4.000 [17.2 GIA DINH], mu QR 110/the 210 [18.3.4], eta 0/100% theo khach [18.3.5]).
- `StreetPosAdapter`: PayDone => PendingFnbSale(company, tick, "{sf}-{day}-{agentId}", channel, inputs gia khoa) vao LedgerOutbox (nguon Simulated). KHONG phat su kien owner 101/111/140 o VS1.6 (doi EventLogHash + can tach kenh public/owner => VS1.8).
- `LedgerOutbox.Enqueue(sale, DemandSourceMode)`: khoa nguon theo (company, dayIndex); nguon thu 2 => tu choi + ConfigurationErrors (0 don tinh doi).
- `LedgerOutboxRouter.FlushByCompanyAsync`: chia DrainAll theo CompanyId.
- Con lai cua hang VS1.6 (ghi HANDOFF): DayReconciliationService + co "Lech doi chieu" + su kien owner.
