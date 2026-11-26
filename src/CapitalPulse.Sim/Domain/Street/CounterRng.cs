using CapitalPulse.Sim.Domain.Primitives;

namespace CapitalPulse.Sim.Domain.Street;

/// <summary>Loai quyet dinh theo agent -- tach "khong gian" so ngau nhien: mot lan rut o diem A khong dich chuyen
/// cac lan rut o diem B (04_technical_architecture_spec.md Sec 20.2). Gia tri byte la HOP DONG (chi them o cuoi).</summary>
public enum StreetRngKind : byte
{
    Persona = 0,
    Appearance = 1,
    Choice = 2,
    Balk = 3,
    Patience = 4,
    Jitter = 5,
    Payment = 6,
    Incident = 7,
    /// <summary>[VS1.5] He so dich vu cua khach (ServiceTimeModel): Exp/Erlang-4, counter 0..3.</summary>
    Service = 8,
}

/// <summary>
/// RNG theo BO DEM, KHONG TRANG THAI (04_technical_architecture_spec.md Sec 20.2, DEC-131), Bounded Context
/// "Street &amp; Pedestrians" (DEC-130). <c>Hash(worldSeed, kind, agentId, counter)</c> la ham thuan => thu tu xu ly 2
/// agent cung giay KHONG lam lech so cua nhau, them 1 lan rut o diem A khong dich chuyen cac lan rut o diem B
/// (manh hon tach stream Sec 3.4.1). Cong thuc dung nguyen van dac ta:
/// <c>Mix(Mix(Mix(worldSeed ^ kind) + agentId) + counter)</c> voi <see cref="SplitMix64.Mix"/>.
/// KHONG float, KHONG chia (multiply-shift).
/// </summary>
public static class CounterRng
{
    public static ulong Hash(ulong worldSeed, StreetRngKind kind, uint agentId, uint counter)
    {
        unchecked
        {
            return SplitMix64.Mix(SplitMix64.Mix(SplitMix64.Mix(worldSeed ^ (ulong)kind) + agentId) + counter);
        }
    }

    /// <summary>32 bit cao cua <see cref="Hash"/> -- so deu 32-bit (dung voi PoissonInt/quantile).</summary>
    public static uint NextU32(ulong worldSeed, StreetRngKind kind, uint agentId, uint counter)
        => (uint)(Hash(worldSeed, kind, agentId, counter) >> 32);

    /// <summary>So deu trong [0, exclusiveMax) bang multiply-shift (khong chia, khong float).</summary>
    public static uint NextUInt(ulong worldSeed, StreetRngKind kind, uint agentId, uint counter, uint exclusiveMax)
    {
        if (exclusiveMax == 0) throw new ArgumentOutOfRangeException(nameof(exclusiveMax), "exclusiveMax phai > 0.");
        return (uint)(((ulong)NextU32(worldSeed, kind, agentId, counter) * exclusiveMax) >> 32);
    }
}
