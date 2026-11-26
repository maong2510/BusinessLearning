using System.Collections.Immutable;

namespace CapitalPulse.Sim.Domain.Primitives;

/// <summary>
/// Nguon su thuc duy nhat cho so chu so thap phan (minor unit digits) cua moi dong tien -- theo
/// DEC-021/022 va 04_technical_architecture_spec.md Sec 14.1. KHONG hard-code so chu so thap phan o
/// bat ky noi nao khac trong codebase.
/// </summary>
public static class CurrencyMeta
{
    public readonly record struct Meta(int MinorUnitDigits, string IsoSymbolPrefix);

    public static readonly ImmutableArray<Meta> Table = ImmutableArray.Create(
        new Meta(0, "VND"),  // VND: 0 chu so, don vi nho nhat = 1 dong
        new Meta(2, "USD"),  // USD: 2 chu so, don vi nho nhat = 1 cent
        new Meta(2, "CNY"),  // CNY: 2 chu so, don vi nho nhat = 1 fen
        new Meta(0, "JPY"),  // JPY: 0 chu so
        new Meta(0, "KRW"),  // KRW: 0 chu so
        new Meta(2, "EUR")); // EUR: 2 chu so

    public static int MinorUnitDigits(CurrencyCode c) => Table[(byte)c].MinorUnitDigits;

    public static string IsoSymbolPrefix(CurrencyCode c) => Table[(byte)c].IsoSymbolPrefix;
}
