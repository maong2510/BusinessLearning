namespace CapitalPulse.Sim.Domain.Primitives;

/// <summary>
/// xoshiro256** (Blackman &amp; Vigna, https://prng.di.unimi.it/xoshiro256starstar.c) -- PRNG DUY NHAT cho
/// stream co trang thai (04_technical_architecture_spec.md Sec 3.4.1). Ham thuan tren 4 tu state
/// (<c>Span&lt;ulong&gt;</c> do dai 4) -- khong cap phat, khong float. Test vector vang: state {1,2,3,4} ->
/// 11520, 0, 1509978240, 1215971899390074240, ... (xem Xoshiro256StarStarTests).
/// </summary>
public static class Xoshiro256StarStar
{
    private static ulong Rotl(ulong x, int k) => (x << k) | (x >> (64 - k));

    /// <summary>Sinh so 64-bit ke tiep va tien <paramref name="s"/> (do dai PHAI = 4).</summary>
    public static ulong Next(Span<ulong> s)
    {
        unchecked
        {
            ulong result = Rotl(s[1] * 5, 7) * 9;
            ulong t = s[1] << 17;
            s[2] ^= s[0];
            s[3] ^= s[1];
            s[1] ^= s[2];
            s[0] ^= s[3];
            s[2] ^= t;
            s[3] = Rotl(s[3], 45);
            return result;
        }
    }

    /// <summary>Gieo 4 tu state tu 1 seed 64-bit bang SplitMix64 (khuyen nghi cua tac gia). Khong bao gio tra ra state toan 0.</summary>
    public static void Seed(Span<ulong> s, ulong seed)
    {
        ulong sm = seed;
        for (int i = 0; i < 4; i++) s[i] = SplitMix64.Next(ref sm);
        if ((s[0] | s[1] | s[2] | s[3]) == 0) s[0] = 1; // xac suat ~2^-256; giu bat bien "state != 0"
    }
}
