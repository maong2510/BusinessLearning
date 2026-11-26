using CapitalPulse.Sim.Domain.Primitives;

namespace CapitalPulse.Sim.Domain.Fnb;

/// <summary>
/// Bo tham so dinh huong theo FnbFormat (01_economic_model_spec.md Sec 17.1,
/// 04_technical_architecture_spec.md Sec 18.1 FNB_FORMAT). Cac khoang goc [min,max] o Sec 17.1 van
/// la <c>[GIA DINH]</c> cua Chuyen gia Kinh te (chua co khao sat thuc te theo dinh dang) -- BA/Van
/// hanh can xac thuc lai khi co du lieu playtest. Khong sua gia tri o day neu khong co cap nhat tu
/// Economic Model Spec truoc.
///
/// Viec quy ve DUNG 1 GIA TRI DUY NHAT moi tham so (diem giua khoang, tru t_dwell cua HotPot/
/// Beverage da co so TB tuong minh san) da duoc Chuyen gia Kinh te XAC NHAN CHINH THUC la phuong
/// phap hop ly cho giai doan nay -- xem DEC-089 (01_economic_model_spec.md Sec 17.1, bang "Bang so
/// don (single-value) chinh thuc"). Bang `Table` duoi day la ban sao 1-1 cua bang chot DEC-089.
/// </summary>
public sealed record FnbFormatProfile(
    FnbFormat Format,
    int MinSqmPerSeatTenth,       // m2/cho ngoi x10 (Sec 18.1 min_sqm_per_seat_tenth)
    int AvgDwellMinutes,
    int PeakConcentrationBps,
    DeliverySuitability DeliverySuitability,
    Rate? KitchenContentionDineIn = null,   // theta_{f,dinein} (Sec 17.6.2, DEC-091) -- luon = 10_000bps
                                             // (1,00) theo DINH NGHIA don vi goc, NULL <=> Freeform (N/A)
    Rate? KitchenContentionTakeaway = null, // theta_{f,takeaway}
    Rate? KitchenContentionDelivery = null, // theta_{f,delivery}
    Rate? KitchenBaseUtilization = null,    // U_base,f -- do du cong suat bep goc khi 100% don la dine-in
    PaymentTiming PaymentTiming = PaymentTiming.AtPickup, // [VS1.3] AtPickup: Beverage/StreetSnack/OfficePho/Freeform; AfterDwell: HotPot/RiceMeal (Eco 18.3.1, 18.8.5, O-6)
    StationLayout StationLayout = StationLayout.Combined, // [VS1.3 fix, Eco 18.9.3] VS1 = Combined (1 nhan vien kiem quay+pha); Split khi co nhan su rieng (VS1.5+)
    int TPrepDineInSec = 0) // [VS1.5, 04 Sec 20.5] t_prep,f,dinein (Eco 17.6.2, [GIA DINH] cua Economist) tinh bang GIAY: Lau 90', Ca phe 2,5', An vat 15', Com 25', Pho 18'; 0 = N/A (Freeform).
                            // CHI dung cho c_kitchen,f (Eco 18.5.3, KitchenSlotsFormula) va oracle; StreetEngine van dung StreetParams.MakeTimeSec (khong doi hanh vi VS1.3).
{
    /// <summary>True neu dinh dang nay THAM GIA co che KitchenCapacityContention (Sec 17.6) -- CHI
    /// Freeform la false (DEC-091, Sec 17.6.2 dong cuoi bang: "Khong ap dung co che nay"). Dung field
    /// nay thay vi tu kiem tra null tung truong rieng le o noi goi, tranh quen 1 truong.</summary>
    public bool HasKitchenCapacityContention => KitchenContentionDineIn is not null;


    /// <summary>Nguon su thuc duy nhat -- tuong tu CurrencyMeta.Table/BusinessModelMeta.Table.</summary>
    public static readonly IReadOnlyDictionary<FnbFormat, FnbFormatProfile> Table =
        new Dictionary<FnbFormat, FnbFormatProfile>
        {
            // m2/cho: 2,8-3,5 -> diem giua 3,15 ~ 32 (x10). Dwell TB da co san (90). Peak 55-65% -> 60%.
            // Kitchen contention (Sec 17.6.2, DEC-091): noi/bep tu dung chung ca bua, giao hang KHONG
            // giam thoi gian bep -> theta_delivery = theta_dinein = 1,00 (dinh dang DUY NHAT nhu vay)
            // va U_base=100% (bep da chay sat tran o van hanh thuong, khong con khe ho).
            [FnbFormat.HotPot] = new(FnbFormat.HotPot, MinSqmPerSeatTenth: 32, AvgDwellMinutes: 90,
                PeakConcentrationBps: 6_000, DeliverySuitability.Low,
                KitchenContentionDineIn: Rate.FromBps(10_000), KitchenContentionTakeaway: Rate.FromBps(10_000),
                KitchenContentionDelivery: Rate.FromBps(10_000), KitchenBaseUtilization: Rate.FromBps(10_000),
                PaymentTiming: PaymentTiming.AfterDwell, TPrepDineInSec: 5_400),

            // m2: 1,3-1,8 -> 1,55 ~ 16. Dwell TB da co san (90). Peak 30-40% -> 35%.
            // Kitchen contention: pha che khong doi theo kenh (cung may/barista), chi bot rat nhe cong
            // doan bung ra ban -- U_base=55% (peak concentration thap -> nhieu gio ranh, du dia lon).
            [FnbFormat.Beverage] = new(FnbFormat.Beverage, MinSqmPerSeatTenth: 16, AvgDwellMinutes: 90,
                PeakConcentrationBps: 3_500, DeliverySuitability.High,
                KitchenContentionDineIn: Rate.FromBps(10_000), KitchenContentionTakeaway: Rate.FromBps(9_500),
                KitchenContentionDelivery: Rate.FromBps(9_500), KitchenBaseUtilization: Rate.FromBps(5_500), TPrepDineInSec: 150),

            // m2: 0,5-1,2 -> 0,85 ~ 9. Dwell 10-20 -> 15. Peak 40-50% -> 45%.
            // Kitchen contention: 1 basket giao hang gom 2-3 mon CUNG 1 me chien -> chi phi bep bien/don
            // giao hang thap han han 1 don dine-in rieng le (theta_delivery=0,30, thap nhat 6 dinh dang).
            [FnbFormat.StreetSnack] = new(FnbFormat.StreetSnack, MinSqmPerSeatTenth: 9, AvgDwellMinutes: 15,
                PeakConcentrationBps: 4_500, DeliverySuitability.High,
                KitchenContentionDineIn: Rate.FromBps(10_000), KitchenContentionTakeaway: Rate.FromBps(9_000),
                KitchenContentionDelivery: Rate.FromBps(3_000), KitchenBaseUtilization: Rate.FromBps(6_500), TPrepDineInSec: 900),

            // m2: 1,5-2,2 -> 1,85 ~ 19. Dwell diem giua 20-35 = 27,5 -> HalfAwayFromZero -> 28.
            // Peak: diem giua toan hoc dung 67,50% = 6.750 bps (DEC-089 sua tu 6.800 Tech Lead
            // lam tron du trong luot truoc -- bp cho phep do chinh xac 0,01%, khong can tron ve %
            // nguyen).
            // Kitchen contention: dinh suat com chuan bi gan nhu giong het du an tai cho hay mang di,
            // nhung gio trua rat hep khien bep kha sat tran dung khung gio do (U_base=70%).
            [FnbFormat.RiceMeal] = new(FnbFormat.RiceMeal, MinSqmPerSeatTenth: 19, AvgDwellMinutes: 28,
                PeakConcentrationBps: 6_750, DeliverySuitability.Medium,
                KitchenContentionDineIn: Rate.FromBps(10_000), KitchenContentionTakeaway: Rate.FromBps(9_000),
                KitchenContentionDelivery: Rate.FromBps(8_500), KitchenBaseUtilization: Rate.FromBps(7_000),
                PaymentTiming: PaymentTiming.AfterDwell, TPrepDineInSec: 1_500),

            // m2: 1,2-1,8 -> 1,5 ~ 15. Dwell diem giua 15-25 = 20.
            // Peak: diem giua toan hoc dung 77,50% = 7.750 bps (DEC-089 sua tu 7.800 Tech Lead
            // lam tron du trong luot truoc).
            // Kitchen contention: banh pho trung + chan nuoc leo nhanh, nhung peak concentration CAO
            // NHAT trong 6 dinh dang (U_base=80%, rui ro vuot cong suat cao nhat).
            [FnbFormat.OfficePho] = new(FnbFormat.OfficePho, MinSqmPerSeatTenth: 15, AvgDwellMinutes: 20,
                PeakConcentrationBps: 7_750, DeliverySuitability.Medium,
                KitchenContentionDineIn: Rate.FromBps(10_000), KitchenContentionTakeaway: Rate.FromBps(8_800),
                KitchenContentionDelivery: Rate.FromBps(8_000), KitchenBaseUtilization: Rate.FromBps(8_000), TPrepDineInSec: 1_080),

            // Baseline goc (01_economic_model_spec.md Muc 1.4/1.5, DEC-087): A=60m2, Sseat=28 =>
            // ~2,14 m2/ghe (x10 ~ 21); t_dwell = 52 phut.
            // PeakConcentrationBps=0 CHOT CHINH THUC la "N/A" (DEC-090, Sec 17.1) -- Freeform dung
            // chung duong cong gio h(hour) cua Muc 2.3, KHONG co khai niem "dinh tap trung theo
            // dinh dang" rieng. DAY KHONG PHAI "0% doanh thu gio dinh".
            // DEC-090 note: Freeform=0 nghia N/A, khong dung truc tiep trong cong thuc nhan -- xem
            // Sec 17.1. Moi logic doc PeakConcentrationBps PHAI co nhanh rieng cho Freeform goi
            // h(hour) (Muc 2.3) thay the, KHONG nhan thang 0 vao cong thuc nhu 5 dinh dang con lai
            // (nhan truc tiep se triet tieu toan bo nhu cau gio dinh cua baseline -- sai). Hien tai
            // CHUA co logic nao trong repo doc field nay de tinh toan thuc (chi khai bao) -- comment
            // nay la canh bao cho nguoi code sau khi vien h(hour)/demand curve.
            //
            // Kitchen contention (Sec 17.6.2, DEC-091): Freeform KHONG ap dung co che nay (dong cuoi
            // bang 17.6.2) -- CA 4 truong Kitchen* deu de NULL (KHONG gan 10_000bps mac dinh, khac
            // cach xu ly PeakConcentrationBps=0 o tren, vi gan theta=1 ngam se VAN kich hoat nhanh tach
            // kenh khong can thiet). Moi noi doc field nay PHAI kiem tra HasKitchenCapacityContention
            // truoc, bo qua hoan toan Freeform (xem KitchenCapacityCalculator.Calculate).
            [FnbFormat.Freeform] = new(FnbFormat.Freeform, MinSqmPerSeatTenth: 21, AvgDwellMinutes: 52,
                PeakConcentrationBps: 0, DeliverySuitability.Medium),
        };

    public static FnbFormatProfile Of(FnbFormat format) => Table[format];
}
