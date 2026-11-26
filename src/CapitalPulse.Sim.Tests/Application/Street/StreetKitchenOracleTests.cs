using CapitalPulse.Sim.Application.Simulation;
using CapitalPulse.Sim.Application.Street;
using CapitalPulse.Sim.Domain.Fnb;
using CapitalPulse.Sim.Domain.Simulation;
using CapitalPulse.Sim.Domain.Street;
using CapitalPulse.Sim.Domain.Time;
using CapitalPulse.Sim.Tests.Support;
using Xunit.Abstractions;
using C = CapitalPulse.Sim.Domain.Street.StreetEventCodes;

namespace CapitalPulse.Sim.Tests.Application.Street;

/// <summary>
/// VS1.5 -- oracle HANG DOI (Eco 18.9.3/18.9.5: T6, T13-T16, T18) chay tren <b>engine that</b> (bep that + quay that + Poisson + phan phoi dich vu), fixture <c>Beverage</c> Combined, c = 1.
/// Dung <b>cau PHANG</b> (06:00-22:00 deu) de co trang thai dung: <c>I x ppm</c> co dinh = 14,375 khach vao/gio (rho = 0,60 voi t_prep nhan thuc = 150,48 s). Moi so ky vong tinh tu tham so thuc cua run, khong tu engine.
///
/// <para><b>Oracle theo Eco v0.10.4 (18.10.1-18.10.2; Economist da tra loi SPEC GAP #1/#2 cua VS1.5):</b> <c>W_q</c> (T6/T16) = <b>Pollaczek-Khinchine</b> <c>rho (1 + CV_s^2)/(2 (1 - rho)) x t_prep</c> (M/M/1: <c>rho/(1-rho) x t_prep</c> = 3,75 phut
/// o rho = 0,6, t_s = 150 s); <b>T15</b> (xac suat bo hang truoc <c>PrepStarted</c>) = <b>diem bat dong cua khoi luong cong viec</b> (18.10.2: 13,95% o fixture cho dich vu mu; Erlang-4 10,8%; co dinh 9,0%), dung sai <b>+-1,5 diem %</b>;
/// cong thuc cu <c>rho e^(-theta T_min) beta/(beta+theta)</c> (25,2%) chi con la <b>bat dang thuc can tren</b> (nguoi bo khong ton thoi gian phuc vu nen bo thuc te &lt;= cong thuc, bo qua phan hoi). Oracle T15 duoc tinh DOC LAP
/// hai cach (chuoi 18.10.2 va tich phan so buoc 1 s) va doi chieu voi mo phong tham chieu (Lindley, khong dung engine) truoc khi so voi engine.</para>
/// </summary>
public class StreetKitchenOracleTests(ITestOutputHelper output)
{
    private const int Intent = 230;                                       // I = 230 => 14,375 khach vao/gio tren cau phang
    private static readonly double TPrepSec = 17 + 117 + (0.45 * 20 + 0.44 * 13 + 0.11 * 16);   // t_ord + t_make + t_pay(TB theo phuong thuc) = 150,48 s
    private const double LambdaPerSec = Intent * 62_500.0 / 1_000_000 / 3600;

    private static int[] FlatPpm()
    {
        var a = new int[24];
        for (int h = 6; h < 22; h++) a[h] = 62_500;      // 16 gio mo cua x 62.500 = 10^6
        return a;
    }

    private static StreetLayout FlatLayout(int intentPerDay)
    {
        var d = TestLayouts.Valid();
        d = d with { PedestrianFlow = d.PedestrianFlow! with { IntentPerDay = intentPerDay, HourPpm = [.. FlatPpm()] } };
        return StreetLayout.Create(d, TestLayouts.Rules);
    }

    /// <summary>Tham so oracle: Poisson (S), moi khach mang di (khong ghe, theta = 1), khong balk o cua, vao quan 100%, he so ngay/mua/s_walk = 1 =&gt; lambda_walk = I x ppm/10^6 khach/gio.</summary>
    private static StreetParams OracleParams(ServiceTimeModel model, bool patience)
    {
        var p = StreetParamsFactory.ForFormat(FnbFormat.Beverage) with
        {
            DemandMode = DemandMode.S, ServiceModel = model,
            DayFactorBps = 10_000, SWalkBps = 10_000, TakeawayBps = 10_000, KitchenThetaTakeawayBps = 10_000,
            ThetaBalkBps = 0,
            PersonaPatienceBps = [10_000, 10_000, 10_000, 10_000, 10_000],      // m_seg = 1 (Eco 18.9.3 fixture: "m = 1")
        };
        return patience ? p : p with { PatienceOverrideSec = 1_900_000, MaxPatienceSec = 1_900_000 };
    }

    private sealed record Waits(long Joined, long Prepped, double MeanWpreSec, double MeanWqSec, double MeanTPrepSec, long Balked, double BalkRate, long Completed);

    /// <summary>Chay <paramref name="days"/> ngay x <paramref name="seeds"/> seed; do tren khach vao hang 08:00-20:00 (bo qua khoi dong/doan cuoi ngay).</summary>
    private Waits Measure(StreetParams p, int intentPerDay, int seeds, int days)
    {
        var layout = FlatLayout(intentPerDay);
        long joined = 0, prepped = 0, balked = 0, completed = 0;
        double sumWpre = 0, sumSvc = 0; long nSvc = 0;
        for (ulong seed = 1; seed <= (ulong)seeds; seed++)
        {
            var run = StreetRig.Run(layout, p, new FixedChoiceModel(10_000), seed, 0, days * 1440 + 300, check: false);
            foreach (var (_, list) in run.ByAgent())
            {
                var codes = list.Select(x => x.Event.Code).ToList();
                int jq = codes.IndexOf(C.JoinedQueue);
                if (jq < 0) continue;
                long joinT = list[jq].Tick * 60 + list[jq].Event.Sec;
                long minuteOfDay = list[jq].Tick % 1440;
                if (minuteOfDay < 8 * 60 || minuteOfDay >= 20 * 60) continue;
                joined++;
                int ps = codes.IndexOf(C.PrepStarted);
                if (ps >= 0)
                {
                    prepped++;
                    sumWpre += list[ps].Tick * 60 + list[ps].Event.Sec - joinT;
                    int pc = codes.IndexOf(C.PaymentCompleted);
                    if (pc >= 0)
                    {
                        int op = codes.IndexOf(C.OrderPlaced);
                        sumSvc += list[pc].Tick * 60 + list[pc].Event.Sec - (list[op].Tick * 60 + list[op].Event.Sec) + p.OrderServiceSec;
                        nSvc++; completed++;
                    }
                }
                if (codes.Contains(C.BalkedInQueue)) balked++;
            }
        }
        double meanWpre = prepped > 0 ? sumWpre / prepped : 0;
        double meanSvc = nSvc > 0 ? sumSvc / nSvc : 0;
        return new Waits(joined, prepped, meanWpre, meanWpre - p.OrderServiceSec, meanSvc, balked, joined > 0 ? (double)balked / joined : 0, completed);
    }

    // ------------------------------------------------------------------ oracle
    /// <summary>Pollaczek-Khinchine (M/G/1 chinh xac): <c>W_q = rho (1 + CV_s^2)/(2 (1 - rho)) x t_s</c>. CV_s^2 = 1 (mu), 0,25 (Erlang-4), 0 (co dinh). Cung la Sakasegawa chuan voi c = 1.</summary>
    private static double PollaczekKhinchineWq(double rho, double cs2, double tS) => rho * (1 + cs2) / (2 * (1 - rho)) * tS;

    /// <summary>Cong thuc CU (Eco 18.9.3 v0.10.3, <b>chi con la can tren</b>): <c>P(W_q^{vo han} &gt; T_i) = rho e^(-theta T_min) beta/(beta + theta)</c> (tinh tren hang M/M/1 KHONG ai bo). Don vi nhat quan (phut).</summary>
    private static double OldClosedFormUpperBound(double lambda, double meanS, double tMin, double meanPatience)
    {
        double rho = lambda * meanS, theta = 1 / meanS - lambda, beta = 1 / (meanPatience - tMin);
        return rho * Math.Exp(-theta * tMin) * beta / (beta + theta);
    }

    /// <summary>Oracle T15 (Eco 18.10.2, dang CHUOI): xac suat bo truoc <c>PrepStarted</c> o M/M/1 + kien nhan <c>T_min + Exp</c>, nguoi bo khong tao khoi luong. Phut. Tra ve (Pr(bo), P0 = Pr(server ranh)).</summary>
    private static (double Renege, double P0) ClosedFormRenege(double lambda, double meanS, double tMin, double meanPatience)
    {
        double mu = 1 / meanS, beta = 1 / (meanPatience - tMin), theta = mu - lambda, kappa = lambda / beta, a = mu / beta;
        double aExp = Math.Exp(-theta * tMin), c0 = kappa * Math.Exp(kappa) * aExp;
        double ia = 0, term = 1;                                                       // I_a = sum (-kappa)^n / (n! (a + n))
        for (int n = 0; n < 80; n++) { ia += term / (a + n); term *= -kappa / (n + 1); }
        double ia1 = (a * ia - Math.Exp(-kappa)) / kappa;                              // I_{a+1}
        double m = lambda * (1 - aExp) / theta + c0 * ia, r = c0 * (ia - ia1);
        return (r / (1 + m), 1 / (1 + m));
    }

    /// <summary>Cung oracle nhung bang <b>tich phan so</b> (buoc 1 s, hinh thang) cua nghiem <c>f(x) = lambda P0 exp(-mu x + lambda Gamma(x))</c> -- kiem cheo cong thuc chuoi (18.10.2 "chay duoc bang tich phan so buoc 1 s").</summary>
    private static (double Renege, double P0) NumericRenege(double lambda, double meanS, double tMin, double meanPatience)
    {
        double mu = 1 / meanS, beta = 1 / (meanPatience - tMin), dx = 1.0 / 60;
        double Gbar(double s) => s < tMin ? 1 : Math.Exp(-beta * (s - tMin));
        double Gamma(double x) => x < tMin ? x : tMin + (1 - Math.Exp(-beta * (x - tMin))) / beta;
        double mSum = 0, rSum = 0;
        for (double x = 0; x < 400; x += dx)
        {
            double g0 = lambda * Math.Exp(-mu * x + lambda * Gamma(x)), g1 = lambda * Math.Exp(-mu * (x + dx) + lambda * Gamma(x + dx));
            mSum += 0.5 * (g0 + g1) * dx;
            rSum += 0.5 * (g0 * (1 - Gbar(x)) + g1 * (1 - Gbar(x + dx))) * dx;
        }
        double p0 = 1 / (1 + mSum);
        return (rSum * p0, p0);
    }

    /// <summary>Mo phong THAM CHIEU doc lap (khong dung engine): hang doi 1 server, den Poisson, dich vu theo <paramref name="shape"/> (1 = mu, 4 = Erlang-4, 0 = co dinh), ve moi o quay chiem <paramref name="ordFrac"/> cua S,
    /// kien nhan T = T_min + Exp, bo khi chua <c>PrepStarted</c> (= het t_ord) o thoi diem a + T; bo khi dang o quay thi nha server luc do. Tra ve (ty le bo, W_pre trung binh, W_q trung binh). double: CHI trong test.</summary>
    private static (double Renege, double MeanWpre, double MeanWq) ReferenceSim(double lambda, double meanS, double ordFrac, double tMin, double meanExtra, bool patience, int n, int seed, int shape = 1)
    {
        var rng = new Random(seed);
        double Exp(double mean) => -mean * Math.Log(1 - rng.NextDouble());
        double Service() => shape == 0 ? meanS : shape == 1 ? Exp(meanS) : Enumerable.Range(0, shape).Sum(_ => Exp(meanS / shape));
        double t = 0, free = 0, wSum = 0; int served = 0, reneged = 0; double wqSum = 0;
        for (int i = 0; i < n; i++)
        {
            t += Exp(1 / lambda);
            double s = Math.Max(t, free), svc = Service(), prep = s + svc * ordFrac;
            double limit = patience ? t + tMin + Exp(meanExtra) : double.PositiveInfinity;
            if (s >= limit) { reneged++; continue; }
            if (prep > limit) { reneged++; free = limit; continue; }
            free = s + svc; wSum += prep - t; wqSum += s - t; served++;
        }
        return ((double)reneged / n, wSum / served, wqSum / served);
    }

    // ------------------------------------------------------------------ T6 / T16
    [Fact]
    public void T6_T16_Exponential_Rho06_EngineMatchesPollaczekKhinchine_AndIndependentReferenceSim_WithinT6Tolerance()
    {
        var r = Measure(OracleParams(ServiceTimeModel.Exponential, patience: false), Intent, seeds: 16, days: 5);
        double rho = LambdaPerSec * TPrepSec;
        double wqPk = PollaczekKhinchineWq(rho, 1.0, TPrepSec);
        var (_, refWpre, refWq) = ReferenceSim(LambdaPerSec, TPrepSec, 17 / TPrepSec, 90, 330, patience: false, n: 600_000, seed: 7);
        output.WriteLine($"rho={rho:F4}  t_prep nhan thuc={r.MeanTPrepSec:F2}s (oracle {TPrepSec:F2}s)");
        output.WriteLine($"W_q:  P-K rho/(1-rho)*t = {wqPk:F1}s ({wqPk / 60:F3} phut) | mo phong tham chieu = {refWq:F1}s | ENGINE = {r.MeanWqSec:F1}s ({r.MeanWqSec / 60:F3} phut), n={r.Prepped}");
        output.WriteLine($"W_pre: P-K + t_ord = {wqPk + 17:F1}s | tham chieu = {refWpre:F1}s | ENGINE = {r.MeanWpreSec:F1}s");
        Assert.InRange(rho, 0.59, 0.61);
        Assert.InRange(r.MeanTPrepSec, TPrepSec * 0.97, TPrepSec * 1.03);                        // dich vu thuc co ky vong = t_prep (X co trung binh 1)
        double tol = Math.Max(0.15 * (wqPk + 17), 30);                                           // T6/T16: +-15% hoac +-0,5 phut (lay lon hon)
        Assert.InRange(r.MeanWpreSec, wqPk + 17 - tol, wqPk + 17 + tol);                         // oracle DUNG (P-K): dat
        Assert.InRange(r.MeanWqSec, wqPk - Math.Max(0.15 * wqPk, 30), wqPk + Math.Max(0.15 * wqPk, 30));
        Assert.InRange(r.MeanWpreSec, refWpre * 0.90, refWpre * 1.10);                           // khop mo phong tham chieu doc lap (+-12%: ruoc sai so mau)
    }

    [Fact]
    public void T6_HandExample_Eco18_10_1_RhoPoint6_Ts150s_PkGives225s_And_PlayModeFactors()
    {
        // Eco 18.10.1 ve du tay: rho = 0,6, t_s = 150 s => L_q = rho^2/(1-rho) = 0,9; lambda = rho/t_s = 0,004/s; W_q = L_q/lambda = 225 s = 3,75 phut (Little) = rho/(1-rho) x t_s (P-K, CV_s = 1).
        const double rho = 0.6, ts = 150;
        double lq = rho * rho / (1 - rho), lambda = rho / ts;
        Assert.Equal(0.9, lq, 12);
        Assert.Equal(225.0, lq / lambda, 9);
        Assert.Equal(225.0, PollaczekKhinchineWq(rho, 1.0, ts), 9);
        Assert.Equal(140.625, PollaczekKhinchineWq(rho, 0.25, ts), 9);                         // Erlang-4: x 0,625 (Eco: 140,6 s)
        Assert.Equal(112.5, PollaczekKhinchineWq(rho, 0.0, ts), 9);                             // co dinh: x 0,5
        Assert.Equal(375.0, PollaczekKhinchineWq(rho, 1.0, ts) + ts, 9);                        // E[W] = W_q + t_s = 6,25 phut
        Assert.Equal(241.5, PollaczekKhinchineWq(rho, 1.0, ts) + 16.5, 9);                      // W_pre = W_q + t_ord = 4,025 phut
    }

    [Fact]
    public void T6_PlayMode_Erlang4_And_Fixed_FollowPollaczekKhinchine_0p625_And_0p5_OfMM1()
    {
        // Eco 18.5.4 T6: che do choi (CV_s = 0,5, den Poisson) = M/M/1 x (c_a^2 + c_s^2)/2 = 0,625; dich vu co dinh (CV_s = 0): x 0,5 (M/D/1). Dung sai +-20% (che do choi), P-K chinh xac.
        double rho = LambdaPerSec * TPrepSec;
        double wqExp = PollaczekKhinchineWq(rho, 1.0, TPrepSec);
        var erlang = Measure(OracleParams(ServiceTimeModel.Erlang4, false), Intent, 8, 8);
        var fixedM = Measure(OracleParams(ServiceTimeModel.Fixed, false), Intent, 8, 8);
        output.WriteLine($"Wq M/M/1 (P-K) = {wqExp:F1}s | Erlang-4: {erlang.MeanWqSec:F1}s (x{erlang.MeanWqSec / wqExp:F3}, ky vong 0,625) | co dinh: {fixedM.MeanWqSec:F1}s (x{fixedM.MeanWqSec / wqExp:F3}, ky vong 0,5)");
        double e = PollaczekKhinchineWq(rho, 0.25, TPrepSec), f = PollaczekKhinchineWq(rho, 0.0, TPrepSec);
        Assert.InRange(e / wqExp, 0.6249, 0.6251);
        Assert.InRange(erlang.MeanWqSec, e - Math.Max(0.20 * e, 30), e + Math.Max(0.20 * e, 30));
        Assert.InRange(fixedM.MeanWqSec, f - Math.Max(0.20 * f, 30), f + Math.Max(0.20 * f, 30));
        Assert.True(fixedM.MeanWqSec < erlang.MeanWqSec);                                       // CV lon hon => cho lau hon (don dieu theo CV_s)
    }

    // ------------------------------------------------------------------ T15: xac suat bo hang (Eco 18.10.2)
    [Fact]
    public void T15_ClosedFormOracle_SeriesEqualsNumericIntegral_AndReproducesEcoHandExample_13p95Percent()
    {
        // Ve du tay Eco 18.10.2 (fixture 16:00; phut): lambda = 0,24, t_prep = 2,5, T_min = 1,5, T_pat = 7 (m = 1)  =>  Pr(bo) = 13,95%, P0 = 48,4% (so voi 1 - rho = 40% khi khong ai bo).
        var (renege, p0) = ClosedFormRenege(0.24, 2.5, 1.5, 7.0);
        var (rn, p0n) = NumericRenege(0.24, 2.5, 1.5, 7.0);
        output.WriteLine($"Eco ve du tay: chuoi = {renege:P3} (P0 {p0:P2}); tich phan buoc 1 s = {rn:P3} (P0 {p0n:P2}); cong thuc cu (can tren) = {OldClosedFormUpperBound(0.24, 2.5, 1.5, 7.0):P2}");
        Assert.InRange(renege, 0.1390, 0.1400);
        Assert.InRange(p0, 0.483, 0.485);
        Assert.Equal(renege, rn, 4);                                                           // hai cach tinh doc lap khop nhau
        Assert.Equal(p0, p0n, 4);
        Assert.InRange(OldClosedFormUpperBound(0.24, 2.5, 1.5, 7.0), 0.250, 0.253);            // cong thuc cu o fixture = 25,1-25,2%: la CAN TREN (> oracle dung)
        // bang doi chieu 18.10.2 (oracle mu): rho 0,39 -> 8,3%; 0,58 -> 13,4%; 0,75 -> 18,3%; 0,85 -> 21,3%; 0,94 -> 24,0% (t_prep = 2,5, lambda = rho / 2,5)
        foreach (var (rho, expect) in new[] { (0.39, 0.083), (0.58, 0.134), (0.75, 0.183), (0.85, 0.213), (0.94, 0.240) })
        {
            double got = ClosedFormRenege(rho / 2.5, 2.5, 1.5, 7.0).Renege;
            Assert.InRange(got, expect - 0.0015, expect + 0.0015);
            Assert.True(got < OldClosedFormUpperBound(rho / 2.5, 2.5, 1.5, 7.0));
        }
        Assert.Equal(ClosedFormRenege(0.9 / 2.5, 2.5, 1.5, 7.0).Renege, NumericRenege(0.9 / 2.5, 2.5, 1.5, 7.0).Renege, 4);   // cung dung khi rho -> 1 (kien nhan lam he on dinh)
        Assert.True(ClosedFormRenege(1.2 / 2.5, 2.5, 1.5, 7.0).Renege is > 0.2 and < 0.5);   // rho > 1 van hop le
    }

    [Fact]
    public void T15_PatienceOn_Exponential_EngineRenegeProbability_Matches_Eco18_10_2_Oracle_Within1p5Points_AndBelowOldUpperBound()
    {
        // Oracle dung (18.10.2): diem bat dong cua khoi luong cong viec, M/M/1 + kien nhan T_min + Exp, m = 1 (PersonaPatienceBps khoa 10.000). Tinh voi THAM SO THUC cua engine (lambda, t_prep nhan thuc).
        double rho = LambdaPerSec * TPrepSec;
        var (oracle, p0) = ClosedFormRenege(LambdaPerSec, TPrepSec, 90, 420);
        double upper = OldClosedFormUpperBound(LambdaPerSec, TPrepSec, 90, 420);
        var r = Measure(OracleParams(ServiceTimeModel.Exponential, patience: true), Intent, seeds: 8, days: 8);
        var (refRenege, _, _) = ReferenceSim(LambdaPerSec, TPrepSec, 17 / TPrepSec, 90, 330, patience: true, n: 600_000, seed: 11);
        output.WriteLine($"rho={rho:F4} | oracle 18.10.2 = {oracle:P2} (P0 {p0:P1}; Eco 13,95% tai lambda 0,24/t 2,5) | mo phong tham chieu = {refRenege:P2} (Eco 14,3%) | ENGINE = {r.BalkRate:P2} (bo {r.Balked}/{r.Joined}; Eco 14,31%) | cong thuc cu (can tren) = {upper:P2}");
        Assert.InRange(oracle, 0.135, 0.150);
        Assert.InRange(r.BalkRate, oracle - 0.015, oracle + 0.015);                            // T15: +-1,5 diem % tuyet doi (Eco 18.10.2)
        Assert.InRange(refRenege, oracle - 0.015, oracle + 0.015);                            // mo phong tham chieu (co t_ord) cung nam trong dung sai
        Assert.True(r.BalkRate <= upper, "cong thuc cu la CAN TREN: bo that phai <= cong thuc cu");
    }

    [Theory]
    [InlineData(ServiceTimeModel.Erlang4, 4, 0.108)]
    [InlineData(ServiceTimeModel.Fixed, 0, 0.090)]
    public void T15_PatienceOn_PlayModes_EngineRenegeProbability_Matches_Eco18_10_2_Table_Within1p5Points(ServiceTimeModel model, int shape, double ecoTable)
    {
        // Dich vu KHONG mu: khong co cong thuc dong -- dung bang Eco 18.10.2 (mo phong tham chieu 3x10^6 khach: Erlang-4 10,8%; co dinh 9,0-9,2% o rho 0,60) va mo phong tham chieu cua test.
        var r = Measure(OracleParams(model, patience: true), Intent, seeds: 8, days: 8);
        var (refRenege, _, _) = ReferenceSim(LambdaPerSec, TPrepSec, 17 / TPrepSec, 90, 330, patience: true, n: 800_000, seed: 21, shape: shape);
        double upper = OldClosedFormUpperBound(LambdaPerSec, TPrepSec, 90, 420);
        output.WriteLine($"{model}: Eco bang = {ecoTable:P1} | mo phong tham chieu = {refRenege:P2} | ENGINE = {r.BalkRate:P2} (bo {r.Balked}/{r.Joined}) | can tren cu = {upper:P1}");
        Assert.InRange(r.BalkRate, ecoTable - 0.015, ecoTable + 0.015);
        Assert.InRange(refRenege, ecoTable - 0.015, ecoTable + 0.015);
        Assert.True(r.BalkRate < upper);
    }

    [Fact]
    public void T15_OldClosedForm25p2_IsOnlyAnUpperBound_RenegeIsMonotoneInCvAndBelowItForEveryServiceModel()
    {
        // Bat dang thuc (Eco 18.10.2): co dinh <= Erlang-4 <= mu <= cong thuc cu (25,2%); don dieu theo CV_s (dich vu bien dong hon => bo nhieu hon). Khong con khang dinh "|bo - 25,1%| > 5%" (het y nghia).
        var fixedR = Measure(OracleParams(ServiceTimeModel.Fixed, true), Intent, 6, 6).BalkRate;
        var erl = Measure(OracleParams(ServiceTimeModel.Erlang4, true), Intent, 6, 6).BalkRate;
        var exp = Measure(OracleParams(ServiceTimeModel.Exponential, true), Intent, 6, 6).BalkRate;
        double upper = OldClosedFormUpperBound(LambdaPerSec, TPrepSec, 90, 420);
        output.WriteLine($"bo hang: co dinh {fixedR:P2} < Erlang-4 {erl:P2} < mu {exp:P2} < cong thuc cu {upper:P2}");
        Assert.InRange(upper, 0.24, 0.26);
        Assert.True(fixedR < erl && erl < exp && exp < upper);
    }

    // ------------------------------------------------------------------ Little's Law (tieu chi M-10 / 04 Sec 20.13 VS1.5): L = lambda x W (+-3%)
    [Fact]
    public void LittlesLaw_TimeAverageVisibleQueue_EqualsArrivalRateTimesMeanSojourn_Within3Percent()
    {
        // L do bang LAY MAU TRANG THAI (StreetState.VisibleQueueLen moi tick), lambda va W do bang SU KIEN (JoinedQueue -> PrepStarted/BalkedInQueue) => hai phep do doc lap.
        var layout = FlatLayout(Intent);
        var p = OracleParams(ServiceTimeModel.Erlang4, patience: true);
        double sumL = 0; long ticks = 0; long joined = 0; double sumW = 0;
        for (ulong seed = 1; seed <= 12; seed++)
        {
            var engine = new StreetEngine(layout, p, new FixedChoiceModel(10_000));
            var kernel = new SimulationKernel([new TimeSystem(), engine], initialState: WorldState.CreateSeeded(seed, 0), street: engine.CreateState());
            var run = new StreetRun { Kernel = kernel, Engine = engine };
            for (int i = 0; i < 4 * 1440 + 300; i++)
            {
                StreetRig.Step(run, check: false);
                long mod = run.LastTick % 1440;
                if (mod >= 8 * 60 && mod < 20 * 60) { sumL += run.Street.VisibleQueueLen(0); ticks++; }
            }
            foreach (var (_, list) in run.ByAgent())
            {
                var codes = list.Select(x => x.Event.Code).ToList();
                int jq = codes.IndexOf(C.JoinedQueue);
                if (jq < 0 || list[jq].Tick % 1440 < 8 * 60 || list[jq].Tick % 1440 >= 20 * 60) continue;
                int end = codes.IndexOf(C.PrepStarted); if (end < 0) end = codes.IndexOf(C.BalkedInQueue);
                if (end < 0) continue;
                joined++; sumW += (list[end].Tick * 60 + list[end].Event.Sec) - (list[jq].Tick * 60 + list[jq].Event.Sec);
            }
        }
        double L = sumL / ticks;                                      // nguoi (trung binh theo tick)
        double lambda = (double)joined / (ticks * 60.0);              // khach vao hang / giay
        double W = sumW / joined;                                     // giay
        output.WriteLine($"Little: L = {L:F3} nguoi | lambda x W = {lambda * W:F3} (lambda {lambda * 60:F4}/phut, W {W:F1}s, n={joined}) | lech {(L - lambda * W) / L:P2}");
        Assert.InRange(Math.Abs(L - lambda * W) / L, 0, 0.03);
    }

    // ------------------------------------------------------------------ FSM-3 / do don dieu
    [Fact]
    public void T6_RhoSweep_WaitIsMonotoneIncreasing_AndNearZeroRenegingWhenQueueEmpty_FSM3()
    {
        // TC-VS1-FSM-3: hang rong => ~0% bo ve (reneging chi do cho TRUOC PrepStarted). rho thap => cho ~ t_ord, bo ~ 0; rho cao hon => cho tang don dieu.
        double[] wait = new double[3]; double lowBalk = 0;
        int[] intents = [60, 150, 230];
        for (int k = 0; k < 3; k++)
        {
            var r = Measure(OracleParams(ServiceTimeModel.Erlang4, patience: true), intents[k], 6, 5);
            wait[k] = r.MeanWpreSec;
            if (k == 0) lowBalk = r.BalkRate;
        }
        output.WriteLine($"W_pre theo rho tang: {wait[0]:F1}s {wait[1]:F1}s {wait[2]:F1}s; bo o rho thap = {lowBalk:P2}");
        Assert.True(wait[0] < wait[1] && wait[1] < wait[2]);
        Assert.InRange(wait[0], 17, 45);       // gan nhu chi mat t_ord = 17 s
        Assert.True(lowBalk < 0.03, $"hang gan nhu rong ma bo ve {lowBalk:P2}");
    }

    // ------------------------------------------------------------------ T18 (cau truc): bo ve khong tien
    [Fact]
    public void T18_Structural_BalkedAgents_NeverPayAndNeverHaveAPaymentEvent_LedgerNotInvolved()
    {
        var layout = FlatLayout(330);
        var p = OracleParams(ServiceTimeModel.Erlang4, patience: true);
        int balkedAgents = 0;
        for (ulong seed = 1; seed <= 6; seed++)
        {
            var run = StreetRig.Run(layout, p, new FixedChoiceModel(10_000), seed, 7 * 60 - 1, 16 * 60, check: true);
            StreetEngineTests.AssertAgentLogs(run, 250 * 60);
            foreach (var (_, list) in run.ByAgent())
            {
                var codes = list.Select(x => x.Event.Code).ToList();
                if (!codes.Contains(C.BalkedInQueue)) continue;
                balkedAgents++;
                Assert.DoesNotContain(C.PaymentStarted, codes);
                Assert.DoesNotContain(C.PaymentCompleted, codes);
                Assert.DoesNotContain(C.PrepCompleted, codes);                 // bo TRUOC PrepStarted (L1 tat)
                Assert.Equal((long)AgentOutcome.BalkedInQueue, list[^1].Event.Arg0);
            }
            Assert.Equal(0, run.Kernel.LedgerOutbox.PendingCount);            // VS1.5: Street CHUA noi Ledger (VS1.6/1.7)
        }
        Assert.True(balkedAgents > 10, $"balkedAgents={balkedAgents}");
    }
}
