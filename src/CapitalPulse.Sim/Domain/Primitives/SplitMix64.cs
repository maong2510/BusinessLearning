namespace CapitalPulse.Sim.Domain.Primitives;

/// <summary>
/// SplitMix64 (Steele/Lea/Flood; ban tham chieu Vigna, https://prng.di.unimi.it/splitmix64.c) --
/// tien ich BAM/SEED THUAN so nguyen, khong state chia se (VS1.1, 04_technical_architecture_spec.md
/// Sec 3.4.1 <c>SplitMix64.Derive</c> + Sec 20.2 <c>CounterRng</c>). Khong float, khong doc thoi gian.
///
/// <para>Hop dong dau ra (co test vector vang): voi seed S, <see cref="Next"/> lap lai cho dung day so cua
/// ban tham chieu C (vi du seed 1234567 -> 6457827717110365317, 3203168211198807973, ...).
/// <see cref="Mix"/>(x) = ban tham chieu o state x (tuc <c>Finalize(x + Gamma)</c>), nen
/// <c>Mix(0) = 0xE220A8397B1DCDAF</c>.</para>
/// </summary>
public static class SplitMix64
{
    /// <summary>Hang so 0x9E3779B97F4A7C15 (phi * 2^64, le).</summary>
    public const ulong Gamma = 0x9E3779B97F4A7C15UL;

    /// <summary>Bo tron (finalizer) cua SplitMix64 -- hoan vi 64-bit tot, khong co diem co dinh dang chu y.</summary>
    public static ulong Finalize(ulong z)
    {
        unchecked
        {
            z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
            z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
            return z ^ (z >> 31);
        }
    }

    /// <summary>Ham bam khong state: <c>Finalize(x + Gamma)</c> (= dau ra dau tien cua SplitMix64 khoi tao tai x).</summary>
    public static ulong Mix(ulong x) => Finalize(unchecked(x + Gamma));

    /// <summary>Tien state va tra ve so ke tiep (dung de gieo xoshiro256** tu 1 seed 64-bit).</summary>
    public static ulong Next(ref ulong state)
    {
        unchecked { state += Gamma; }
        return Finalize(state);
    }

    /// <summary>
    /// Tach seed con tat dinh cho stream <paramref name="index"/> tu <paramref name="worldSeed"/>
    /// (Sec 3.4.1): <c>Mix(Mix(worldSeed) + index)</c>. Chi phu thuoc (worldSeed, index) =>
    /// them stream moi o CUOI KHONG doi seed stream cu (golden-master cu khong vo).
    /// </summary>
    public static ulong Derive(ulong worldSeed, ulong index) => Mix(unchecked(Mix(worldSeed) + index));
}
