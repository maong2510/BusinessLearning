using CapitalPulse.Sim.Domain.Fnb;

namespace CapitalPulse.Sim.Domain.Street;

/// <summary>
/// Tham so hanh vi cua Street o VS1.3 -- MOI so deu co NGUON (01_economic_model_spec.md Sec 18/2.8; fixture Beverage Khu DH thu Tu, Sec 18.8.7) hoac
/// duoc danh dau <b>[GIA DINH]</b> + chu so huu. KHONG phai cong thuc kinh te (cong thuc CM o MarginBasedCalculator, khong doi). Don vi: giay game (SimSecond), bps, cm/s.
/// </summary>
public sealed record StreetParams
{
    // ---- Cau (Eco 18.1.2): fixture thu Tu d = 0,98; s = omega = 1; Delivery tat o VS1 (s_walk = 70/96) ----
    public int DayFactorBps { get; init; } = 9_800;
    public int SeasonBps { get; init; } = 10_000;
    public int WeatherWalkBps { get; init; } = 10_000;
    public int IncidentMultBps { get; init; } = 10_000;
    /// <summary>s_walk = (52+18)/(52+18+26) = 0,7292 (Eco 18.1.2, da bo kenh truc tiep 4%, O-5).</summary>
    public int SWalkBps { get; init; } = 7_292;

    // ---- Di chuyen: v = 1,2 m/s (Eco 18.1.3, [GIA DINH] Economist) ----
    public int WalkSpeedCmPerSec { get; init; } = 120;

    // ---- Kien nhan (Eco 1.4/18.3.2): T_pat = 7 phut khu DH, nhan theo phan khuc 2.8 ----
    public int PatienceMeanSec { get; init; } = 420;
    /// <summary>T_min = 1,5 phut = 90 s (Eco 18.9.1, [GIA DINH]): T_i = T_min + Exp(mean = m_seg x T_pat - T_min), giu nguyen trung binh.</summary>
    public int PatienceMinSec { get; init; } = 90;
    /// <summary>[CHI DE DUNG KICH BAN ORACLE, Eco 18.9.4] ep moi T_i = gia tri nay (giay); null = rut binh thuong.</summary>
    public int? PatienceOverrideSec { get; init; }
    /// <summary>Nhan T_pat theo phan khuc 2.8 (SV tiet kiem x1,3; SV "song ao" x1,0; NV van phong x0,6; dan cu x1,0; vang lai x1,0). Thu tu = persona 0..4.</summary>
    public int[] PersonaPatienceBps { get; init; } = [13_000, 10_000, 6_000, 10_000, 10_000];
    /// <summary>Ty trong phan khuc (Eco 2.8: 42/18/22/12/6 %). He so t_dwell x2,2 cua "song ao" KHONG ap o VS1.3 (chua co chuan hoa de giu t_dwell TB = 90) -- [GIA DINH] cho Economist.</summary>
    public int[] PersonaShareBps { get; init; } = [4_200, 1_800, 2_200, 1_200, 600];

    // ---- Quay goi mon / bep gia / thanh toan (Eco 18.3.3, 18.8.7) ----
    /// <summary>t_ord = 0,275 phut = 16,5 giay -&gt; 17 (HalfAway, 1 giay la do phan giai cua Sim).</summary>
    public int OrderServiceSec { get; init; } = 17;
    /// <summary>t_make = t_s^eff = 1,957 phut = 117 giay (Eco 18.8.7: t_prep = t_s^eff + t_c = 2,5; 18.9.3): thoi gian LAM MON trung binh (<c>PrepStarted -&gt; PrepCompleted</c>) o <c>KitchenQueue</c> THAT (VS1.5).
    /// <c>PrepSec = round(MakeTimeSec x theta_ch/10.000 x X)</c> (X = he so dich vu cua khach, xem <see cref="ServiceModel"/>). Thay cho "FakeKitchenDelaySec" cua VS1.3 (cung gia tri 117 => hanh vi mac dinh khong doi voi dine-in).</summary>
    public int MakeTimeSec { get; init; } = 117;
    /// <summary>theta_{f,takeaway} (Eco 17.6.2 Ca phe 0,95) = he so chiem dung bep cua don mang di; dine-in = 1,00 (don vi goc). <c>PrepSec = round(t_make x theta)</c> (Eco 17.6.3 "EstimatedPrepTicks");
    /// o Combined chi thu hep pha lam mon (t_ord, t_pay giu nguyen) -- lech &lt;= 1,7 s so voi "t_prep x theta" end-to-end cua Eco 18.9.3 (SPEC GAP nho, ghi HANDOFF).</summary>
    public int KitchenThetaTakeawayBps { get; init; } = 9_500;
    /// <summary>Chinh sach uu tien bep (Eco 17.6.4: khuyen nghi DineInPriority).</summary>
    public CapitalPulse.Sim.Domain.Kitchen.KitchenPriorityPolicy KitchenPolicy { get; init; } = CapitalPulse.Sim.Domain.Kitchen.KitchenPriorityPolicy.DineInPriority;

    // ---- Phan phoi thoi gian phuc vu + che do sinh khach (Sec 20.4; Eco 18.3.3, 18.5.4 T6) ----
    /// <summary>Phan phoi he so dich vu X cua tung khach (nhan voi t_ord, t_make, t_pay; ky vong 1): <c>Fixed</c> (X=1, nhu VS1.3: CV=0), <c>Erlang4</c> (che do CHOI: CV_s=0,5, tong 4 mu trung binh 1/4),
    /// <c>Exponential</c> (che do ORACLE: CV_s=1, M/M/1 -- dung cho T6 W_q = rho^2/(1-rho) t_prep). Quantile so nguyen sinh offline (<c>ExpQuantileQ16</c>), khong <c>Math.Log</c>.</summary>
    public ServiceTimeModel ServiceModel { get; init; } = ServiceTimeModel.Fixed;
    /// <summary>D = error-diffusion + quota (oracle T0-T5, T7); S = Poisson (<c>RngStream.StreetSpawn</c>) + chon quan Bernoulli (<c>CounterRng</c>) -- chon bang co cau hinh, ghi vao rulesetVersion (Sec 20.4).</summary>
    public DemandMode DemandMode { get; init; } = DemandMode.D;

    // ---- Su co (04 Sec 20.7; Eco 18.4, 18.8.1) ----
    /// <summary>INC-01 "Hang dai &amp; khach bo ve": cua so dem bo = 10 phut game, cho khi &gt;= 3 khach bo (Eco 18.4, DEC-147).</summary>
    public int Inc01WindowSec { get; init; } = 600;
    public int Inc01MinWalkouts { get; init; } = 3;
    /// <summary><b>[GIA DINH] Tech Lead:</b> co tinh BalkedAtDoor{QueueTooLong} (khach chung kien hang dai o cua roi bo) la "bo ve" cho co INC-01 hay khong. Eco 18.4 dinh nghia "<c>W_thuc &gt; T_i</c>" (kien nhan, trong hang);
    /// Designer 5.2 / Test Plan TC-INC-1 noi chung "khach bo ve" -- chon true (hanh vi nhin thay duoc, cung nguyen nhan hang dai); Economist xac nhan.</summary>
    public bool Inc01CountDoorBalks { get; init; } = true;
    /// <summary>[VS1.5B, Eco 18.10.3] So tick quan sat SAU khi nguoi choi ap dung dong bay cong suat (ADD_STAFF) truoc khi INC-01 duoc phep ket thuc: <c>tauMin = k + 10</c> ("quan sat 10 tick de xac nhan bang so").
    /// Thay <c>Inc01ClearTicks</c> cu (hang &lt; L_tol lien tuc 10 tick -- da bo). Luat ket thuc moi: <c>W_10 = 0</c> (<see cref="Inc01WindowSec"/>) VA <c>tau &gt;= tauMin</c>; <c>tauMin = start + responseWindowTicks</c> (30, o <see cref="IncidentCatalog"/>) neu khong co dong bay.</summary>
    public int Inc01PostLeverTicks { get; init; } = 10;
    /// <summary>Nhan vien thoi vu goi tu <c>RespondIncident(ADD_STAFF)</c> o lai bao lau (phut game). <b>[GIA DINH]</b> 240 (4 gio); chi phi L4 (6423/3341, 1,5 x w_PT) la VS1.7 (khong ghi so o VS1.5).</summary>
    public int TempStaffMinutes { get; init; } = 240;
    /// <summary>So nhan vien thoi vu toi da/quan.</summary>
    public int MaxTempStaff { get; init; } = 1;
    /// <summary>Tran so nhan vien (kitchen slot / server) toi da trong 1 quan (mang co dinh cua OrderStation/KitchenQueue).</summary>
    public int MaxStaff { get; init; } = 4;
    /// <summary>So slot bep c_kitchen ban dau o bo cuc <b>Split</b> (quay = <c>OrderStations</c> cua layout, bep rieng). Combined: slot bep = server = <see cref="StaffOnDutyWhenOpen"/>. [GIA DINH] 1.</summary>
    public int SplitKitchenSlots { get; init; } = 1;
    /// <summary>T_cancel (Eco 1.4: 25 phut): huy ve Delivery chua DequeueNext. Dung cho <c>KitchenQueue.ExpireOverdueDelivery</c>.</summary>
    public int TCancelSec { get; init; } = 1_500;

    /// <summary>Catalog su co (INC-01 bat, INC-04 = fault injector TAT o ban phat hanh). null = <see cref="IncidentCatalog.Release"/>.</summary>
    public IncidentCatalog? Incidents { get; init; }
    /// <summary>Pr(takeaway | di bo) = tau_f: Ca phe 0,30 (Eco 18.3.3).</summary>
    public int TakeawayBps { get; init; } = 3_000;
    /// <summary>Phuong thuc: Tien mat 45% / QR 44% / The 11% (Eco 18.3.4). Thu tu = <see cref="PaymentMethod"/>.</summary>
    public int[] PaymentShareBps { get; init; } = [4_500, 4_400, 1_100];
    /// <summary>He so thoi gian tra m_m x 1000: tien mat 1,20 / QR 0,80 / the 1,00 (Eco 18.3.3); chuan hoa chia 1,002.</summary>
    public int[] PaymentTimeMilli { get; init; } = [1_200, 800, 1_000];
    /// <summary>t_pay^(0) = 0,275 phut = 16,5 giay = 165 decisecond (Eco 18.3.3).</summary>
    public int PaymentBaseDeciSec { get; init; } = 165;
    /// <summary>Chuan hoa tong share*m = 1,002 (Eco 18.3.3), x1000.</summary>
    public int PaymentNormalizationMilli { get; init; } = 1_002;
    /// <summary>Thanh toan loi (QR 1,5%, the 1,0%, INC-03) -- thuoc VS3.1 (Sec 20.8.2 mã 13): TAT o VS1.3.</summary>
    public bool EnablePaymentFailure { get; init; }

    // ---- Dinh dang (FnbFormatProfile: AvgDwellMinutes Beverage = 90) ----
    public PaymentTiming PaymentTiming { get; init; } = PaymentTiming.AtPickup;
    public int DwellSec { get; init; } = 90 * 60;
    /// <summary>Dao dong dwell +- (bps cua DwellSec). <b>[GIA DINH]</b> Tech Lead (Sec 20.2 ghi "± jitter", khong co so); Economist chot.</summary>
    public int DwellJitterBps { get; init; } = 2_000;

    // ---- Balk / kien nhan (Eco 1.4, 3.3, 18.3.2) ----
    public int ThetaBalkBps { get; init; } = 2_000;
    public int QueueTolerance { get; init; } = 4;
    /// <summary>kappa_conv = 0,4: het ghe, doi sang takeaway (Eco 18.3.2(3), [GIA DINH]).</summary>
    public int ConvertTakeawayBps { get; init; } = 4_000;
    /// <summary>Sau balk: 0,5 di tiep / 0,5 bo (Eco 18.2 "Kiem tra tai cua", [GIA DINH]).</summary>
    public int ReSearchContinueBps { get; init; } = 5_000;
    /// <summary>Bo sau PrepStarted (khi tong cho &gt; T_i + t_prep) = ton that L1 cua Eco 18.3.7 -- Ledger L1 la VS1.7 nen TAT o VS1.3 (Sec 20.2 "don gian hoa co chu y").</summary>
    public bool EnableAbandonAfterPrep { get; init; }

    // ---- Dong cua (Eco 18.8.5) ----
    public int LastOrderMinutes { get; init; } = 15;
    /// <summary>T_grace = 25 phut (AtPickup, ngoi tiep sau gio dong).</summary>
    public int CloseGraceMinutes { get; init; } = 25;
    /// <summary>AfterDwell: an not toi min(het dwell, T_close + 45) (Eco 18.8.5).</summary>
    public int CloseGraceAfterDwellMinutes { get; init; } = 45;

    // ---- Gia / ngan sach (placeholder VS1.3, Sec 20.4 "FixedChoiceModel [GIA DINH]") ----
    /// <summary>Gia tham chieu Ticket_f = 50.000 VND (Eco 18.8.7, DEC-089).</summary>
    public long ReferencePriceMinor { get; init; } = 50_000;
    /// <summary>Gia niem yet. Mac dinh = tham chieu (he so gia 1).</summary>
    public long ListedPriceMinor { get; init; } = 50_000;
    /// <summary>BudgetMinor = ReferencePrice x U[min,max] bps. <b>[GIA DINH]</b> Tech Lead: [10.000; 20.000] de gia niem yet tham chieu luon duoc chap nhan, tang gia loc dan khach;
    /// Economist thay bang gia tri gio LogNormal sigma=0,20 (Eco 18.1.4) o VS1.7.</summary>
    public int BudgetFactorMinBps { get; init; } = 10_000;
    public int BudgetFactorMaxBps { get; init; } = 20_000;

    /// <summary>itemCode co dinh cua fixture (1 mon dai dien), [GIA DINH].</summary>
    public int FixtureItemCode { get; init; } = 1;
    /// <summary>staffOnDuty khi mo cua (1 nhan vien kiem quay, Eco 18.8.7) -- [GIA DINH] cho den khi co lenh HireTempStaff (VS1.7).</summary>
    public int StaffOnDutyWhenOpen { get; init; } = 1;

    /// <summary>Cua so sinh khach [startTick, endTick) -- null = ca ngay. Dung de dung kich ban "~10 khach" (Sec 20.13 VS1.3); ngoai cua so khong sinh khach moi.</summary>
    public (long StartTick, long EndTick)? DemandWindow { get; init; }

    /// <summary>iota, nu_vis lay tu layout; day chi la gioi han an toan.</summary>
    public int MaxPatienceSec { get; init; } = 45 * 60;
    /// <summary>T_wait,max = 45 phut (Eco 18.9.1): tran moi dong ho kien nhan (khai bao o day vi MaxPatienceSec ben tren la ten cu).</summary>
    public int WaitMaxSec => MaxPatienceSec;
    /// <summary>t_dwell (sau jitter va nhan phan khuc) kep toi da 150 phut (Eco 18.9.2-4, [GIA DINH]) de giu T_max = 240 phut.</summary>
    public int MaxDwellSec { get; init; } = 150 * 60;
    /// <summary>Combined (VS1): 1 server giu khach tu luc goi mon toi luc thu tien; Split: quay chi giu t_ord (Eco 18.9.3).</summary>
    public StationLayout StationLayout { get; init; } = StationLayout.Combined;
}
