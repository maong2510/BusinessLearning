using System.Globalization;
using CapitalPulse.Sim.Domain.Economics;
using CapitalPulse.Sim.Domain.Ordering;
using CapitalPulse.Sim.Domain.Primitives;
using CapitalPulse.Sim.Domain.Simulation;
using CapitalPulse.Sim.Domain.Street;
using CapitalPulse.Sim.Domain.Time;

namespace CapitalPulse.Sim.Application.Street;

/// <summary>
/// [VS1.6] Cong menu cua quan (04 Sec 20.6 "IStorefrontMenuPort.InputsFor(storefrontId, itemCode, channel, paymentMethod)"): tra <see cref="ChannelCmInputs"/> <b>theo tung khach</b> (Eco 18.3.5) --
/// <c>Price</c> = gia DA KHOA luc <c>OrderPlaced</c> (BR-055), <c>CashlessShareRate</c> = 0% (tien mat) / 100% (QR, the), <c>PaymentFeeRate</c> = <c>mu_m</c>. KHONG tinh CM (CM chi o <see cref="MarginBasedCalculator"/>).
/// Ham thuan, tat dinh; duoc goi BEN TRONG tick (tu <see cref="StreetPosAdapter"/>) nen cam I/O.
/// </summary>
public interface IStorefrontMenuPort
{
    /// <summary>CompanyId so huu quan (so sach doc lap moi cong ty, DEC-096).</summary>
    int CompanyIdOf(ushort storefrontId);

    /// <param name="menuVersion">Id bo dau vao menu luc dat don (<c>StreetState.MenuVersion</c>); menu co dinh VS1.6 bo qua (chi gia doi, va gia da khoa rieng).</param>
    ChannelCmInputs InputsFor(ushort storefrontId, int itemCode, OrderChannel channel, PaymentMethod method, long lockedPriceMinor, uint menuVersion);
}

/// <summary>
/// Bang chi phi 1 mon cua quan (dau vao <see cref="ChannelCmInputs"/>, KHONG phai cong thuc). Tien la minor unit cua <see cref="Currency"/>; ty le la bps.
/// </summary>
public sealed record StorefrontCostSheet(
    CurrencyCode Currency,
    long IngredientCostMinor,
    long PackagingDineInMinor,
    long PackagingTakeawayMinor,
    int WasteBps,
    int QrFeeBps,
    int CardFeeBps)
{
    /// <summary>
    /// <b>Beverage (Quan nuoc/Ca phe) fixture VS1</b> -- moi so co nguon trong <c>01_economic_model_spec.md</c>: <c>c_ing</c> = 16.000 (vi du 1 ly Sec 4.2, p = 50.000);
    /// <c>psi</c> = 650 bp (Sec 1.5/4.2); <c>c_pack,dinein</c> = 0 (Sec 17.2, chen/ly dung lai); <c>c_pack,takeaway</c> = <b>2.000</b> ([VS1.6B] Eco v0.10.7 Sec 18.12.7, C-88: so RIENG cua ly nuoc
    /// o vi du 4.2 thang mac dinh chung 4.000 cua 17.2; truoc VS1.6B: 4.000); <c>mu_QR</c> = 110 bp, <c>mu_the</c> = 210 bp (Sec 18.3.4, rang buoc 0,8x110 + 0,2x210 = 130 = mu_pay).
    /// Gia p = 50.000 KHONG o day: gia la cua quan (<c>StreetParams.ListedPriceMinor</c>, Sec 18.8.7) va khoa luc dat don. Ca bang da duoc Economist chot (18.12.7) -- het nhan [GIA DINH].
    /// Kiem cheo: CM tai quan tien mat 32.960; mang di tien mat 30.960; ky vong mang di 30.602,5 = CM vi du 4.2.
    /// </summary>
    public static StorefrontCostSheet BeverageFixture { get; } = new(CurrencyCode.VND, 16_000, 0, 2_000, 650, 110, 210);
}

/// <summary>
/// [VS1.6] Menu co dinh (cau hinh, khong doi trong ngay): moi quan -&gt; (companyId, bang chi phi). Gia KHONG nam o day (nam trong <c>StreetState</c>, khoa luc dat don).
/// Delivery chua co than the tren pho (VS4.1) =&gt; nem loi neu duoc hoi.
/// </summary>
public sealed class FixedStorefrontMenu : IStorefrontMenuPort
{
    private readonly ushort[] _ids;
    private readonly int[] _companies;
    private readonly StorefrontCostSheet[] _sheets;

    public FixedStorefrontMenu(IReadOnlyList<(ushort StorefrontId, int CompanyId, StorefrontCostSheet Sheet)> entries)
    {
        ArgumentNullException.ThrowIfNull(entries);
        if (entries.Count == 0) throw new ArgumentException("Menu rong.", nameof(entries));
        var sorted = entries.OrderBy(e => e.StorefrontId).ToArray();
        for (int i = 1; i < sorted.Length; i++)
            if (sorted[i].StorefrontId == sorted[i - 1].StorefrontId) throw new ArgumentException("storefrontId trung: " + sorted[i].StorefrontId, nameof(entries));
        _ids = sorted.Select(e => e.StorefrontId).ToArray();
        _companies = sorted.Select(e => e.CompanyId).ToArray();
        _sheets = sorted.Select(e => e.Sheet ?? throw new ArgumentNullException(nameof(entries))).ToArray();
    }

    /// <summary>Moi quan cua <paramref name="layout"/> thuoc <paramref name="companyId"/> voi cung bang chi phi (lat cat VS1: 1 quan).</summary>
    public static FixedStorefrontMenu ForAll(StreetLayout layout, int companyId, StorefrontCostSheet sheet)
        => new(layout.Storefronts.Select(s => (s.Id, companyId, sheet)).ToArray());

    private int IndexOf(ushort storefrontId)
    {
        int i = Array.BinarySearch(_ids, storefrontId);
        if (i < 0) throw new InvalidOperationException("Quan " + storefrontId.ToString(CultureInfo.InvariantCulture) + " khong co trong menu (cau hinh sai).");
        return i;
    }

    public int CompanyIdOf(ushort storefrontId) => _companies[IndexOf(storefrontId)];

    public ChannelCmInputs InputsFor(ushort storefrontId, int itemCode, OrderChannel channel, PaymentMethod method, long lockedPriceMinor, uint menuVersion)
    {
        var sheet = _sheets[IndexOf(storefrontId)];
        if (channel == OrderChannel.Delivery) throw new NotSupportedException("Delivery tren pho chua co (RemoteOrder = VS4.1).");
        if (lockedPriceMinor <= 0) throw new InvalidOperationException("Don chua khoa gia (PriceMinor = 0) -- OrderPlaced phai khoa gia truoc thanh toan (BR-055).");
        var cur = sheet.Currency;
        int cashlessBps = method == PaymentMethod.Cash ? 0 : 10_000;                                        // Eco 18.3.5: eta = 0% / 100% theo tung khach
        int feeBps = method switch { PaymentMethod.Cash => 0, PaymentMethod.Qr => sheet.QrFeeBps, PaymentMethod.Card => sheet.CardFeeBps, _ => throw new ArgumentOutOfRangeException(nameof(method)) };
        return new ChannelCmInputs(
            Price: Money.Of(lockedPriceMinor, cur),
            IngredientCost: Money.Of(sheet.IngredientCostMinor, cur),
            PackagingCostDineIn: Money.Of(sheet.PackagingDineInMinor, cur),
            PackagingCostTakeaway: Money.Of(sheet.PackagingTakeawayMinor, cur),
            PackagingCostDelivery: Money.Zero(cur),
            PlatformCommissionRate: Rate.FromBps(0),
            CashlessShareRate: Rate.FromBps(cashlessBps),
            PaymentFeeRate: Rate.FromBps(feeBps),
            WasteRate: Rate.FromBps(sheet.WasteBps),
            OrderBonus: Money.Zero(cur),
            ShippingFeePerOrder: Money.Zero(cur),
            MerchantShipShareRate: Rate.FromBps(0),
            DeliveryCancellationRate: Rate.FromBps(0));
    }
}

/// <summary>
/// [VS1.6] <b>StreetPosAdapter</b> (04 Sec 20.6, slot 15): bien <c>PaymentCompleted</c> cua khach thanh <b>dung 1</b> <see cref="PendingFnbSale"/> vao <see cref="LedgerOutbox"/> (nguon <see cref="DemandSourceMode.Simulated"/>).
/// <c>orderId = "{storefrontId}-{dayIndex}-{agentId}"</c> (Eco 18.3.5; moi agent toi da 1 don =&gt; tat dinh, replay/retry khong tao don thu hai); <c>Tick</c> = tick thanh toan; <c>dayIndex</c> = ngay lich cua tick thanh toan.
/// Chay BEN TRONG tick nhung chi GHI ra outbox trong RAM (khong I/O, khong doc/sua <c>StreetState</c>) =&gt; gan/bo adapter KHONG doi <c>StateHash</c>/<c>EventLogHash</c>.
/// Micro KHONG tinh CM: <c>LedgerSystem.PostFnbSale</c> (guard = <see cref="MarginBasedCalculator"/>) la noi duy nhat (T4).
/// </summary>
public sealed class StreetPosAdapter(IStorefrontMenuPort menu, LedgerOutbox outbox)
{
    private readonly IStorefrontMenuPort _menu = menu ?? throw new ArgumentNullException(nameof(menu));
    private readonly LedgerOutbox _outbox = outbox ?? throw new ArgumentNullException(nameof(outbox));

    public LedgerOutbox Outbox => _outbox;
    public IStorefrontMenuPort Menu => _menu;
    /// <summary>So don da dua vao outbox / bi guard nguon tu choi (cau hinh sai: 2 nguon cung company-ngay).</summary>
    public long Enqueued { get; private set; }
    public long Rejected { get; private set; }

    public static string OrderIdOf(ushort storefrontId, long dayIndex, uint agentId)
        => string.Create(CultureInfo.InvariantCulture, $"{storefrontId}-{dayIndex}-{agentId}");

    internal void OnPaymentCompleted(long tick, ushort storefrontId, uint agentId, OrderChannel channel, PaymentMethod method, int itemCode, long lockedPriceMinor, uint menuVersion)
    {
        var inputs = _menu.InputsFor(storefrontId, itemCode, channel, method, lockedPriceMinor, menuVersion);
        var sale = new PendingFnbSale(_menu.CompanyIdOf(storefrontId), tick, OrderIdOf(storefrontId, GameCalendar.DayIndex(tick), agentId), channel, inputs);
        if (_outbox.Enqueue(sale, DemandSourceMode.Simulated)) Enqueued++; else Rejected++;
    }
}
