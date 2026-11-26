using CapitalPulse.Sim.Domain.Street;

namespace CapitalPulse.Sim.Application.Street;

/// <summary>
/// Mo hinh chon quan cua khach (Eco-DEC-111, 04_technical_architecture_spec.md Sec 20.4): cung cap <b>xac suat vao quan</b> (bps) cho tung quan; engine ap dung
/// ngoai le (quan dong / gia &gt; ngan sach) roi RUT bang quota (D-mode, tat dinh) hoac CounterRng (S-mode, VS1.7). Khac ban nhap Sec 20.4 (<c>Choose(ctx, rng)</c>):
/// viec rut chuyen sang engine vi quota la trang thai StreetState (vao hash); model giu thuan ham. Tong xac suat cac quan hop le phai &lt;= 10.000.
/// </summary>
public interface ICustomerChoiceModel
{
    /// <summary>Xac suat (bps) khach vao quan chi so <paramref name="storeIndex"/> (thu tu storefront id tang dan) luc gio <paramref name="hourOfDay"/> (0..23).</summary>
    int EnterBps(int storeIndex, int hourOfDay);
}

/// <summary>
/// <c>FixedChoiceModel</c> (Sec 20.4 "ban tam cho VS1.3-VS1.6", <b>[GIA DINH]</b>): xac suat vao quan CAU HINH THEO QUAN (hang so), khong phu thuoc gio. Khong phai
/// <c>EconomistMnlChoiceModel</c> (VS1.7: Fit theo gio, balk, social). Co <see cref="FromMnl"/> de DAT hang so tu MNL so nguyen (Eco 2.7) -- vi du tay:
/// quan ta U=1,219 trong tap 3 quan + U0 = 0,55 =&gt; 2.370 bps (23,7%).
/// </summary>
public sealed class FixedChoiceModel : ICustomerChoiceModel
{
    private readonly int[] _enterBps;

    public FixedChoiceModel(params int[] enterBpsPerStore)
    {
        ArgumentNullException.ThrowIfNull(enterBpsPerStore);
        foreach (int b in enterBpsPerStore)
            if (b < 0 || b > 10_000) throw new ArgumentOutOfRangeException(nameof(enterBpsPerStore), b, "bps phai trong [0,10000].");
        if (enterBpsPerStore.Sum() > 10_000) throw new ArgumentException("Tong xac suat vao quan > 10.000 bps.", nameof(enterBpsPerStore));
        _enterBps = (int[])enterBpsPerStore.Clone();
    }

    public int EnterBps(int storeIndex, int hourOfDay)
        => (uint)storeIndex < (uint)_enterBps.Length ? _enterBps[storeIndex] : 0;

    /// <summary>Dat hang so tu MNL so nguyen: <paramref name="utilitiesMilli"/> theo quan (milli-don-vi), <paramref name="outsideUtilityMilli"/> = U0.</summary>
    public static FixedChoiceModel FromMnl(ReadOnlySpan<int> utilitiesMilli, int outsideUtilityMilli)
    {
        int[] p = IntegerMnl.ProbabilitiesBps(utilitiesMilli, outsideUtilityMilli);
        return new FixedChoiceModel(p[..^1]);
    }
}
