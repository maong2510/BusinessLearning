using CapitalPulse.Sim.Domain.Primitives;
using CapitalPulse.Sim.Domain.Simulation;

namespace CapitalPulse.Sim.Domain.Street;

/// <summary>
/// Poisson SO NGUYEN, khong float, khong <c>Math.Exp</c> (04_technical_architecture_spec.md Sec 20.4 "PoissonInt").
/// Knuth tren bang <see cref="FixedMath.ExpNegQ32"/> (e^(-m/1000) Q32, m = 0..4000, sinh offline bang so huu ti/BigInteger):
/// <c>L = ExpNegQ32[m]; p = 2^32; k = 0; do { k++; p = (p * U32) &gt;&gt; 32 } while (p &gt; L); return k - 1</c>.
/// <c>lambda &gt; 4,000</c> tach thanh tong cac Poisson &lt;= 4,000 (cong tinh Poisson => dung phan phoi).
/// <c>lambdaMilli == 0</c> tra 0 va KHONG tieu thu so ngau nhien. Sai lech cua phep cat <c>&gt;&gt; 32</c> ~ k * 2^-32 (bo qua duoc).
/// Hai kenh nguon: stream co trang thai (<see cref="RngStream.StreetSpawn"/>, che do S) hoac <see cref="CounterRng"/>.
/// </summary>
public static class PoissonInt
{
    /// <summary>Gioi han tung manh Knuth: 4,000 (= 4,0 ky vong) -- bang <c>ExpNegQ32</c> co 4001 diem.</summary>
    public const int MaxChunkMilli = 4000;

    /// <summary>Rut Poisson(lambdaMilli/1000) tu 1 stream co trang thai cua <paramref name="rng"/>.</summary>
    public static int Sample(int lambdaMilli, ref RngStreams rng, RngStream stream)
        => SampleCore(lambdaMilli, new StreamSource(ref rng, stream));

    /// <summary>Rut Poisson tu <see cref="CounterRng"/>: moi lan rut tieu thu 1 gia tri <paramref name="counter"/> (tang len).</summary>
    public static int Sample(int lambdaMilli, ulong worldSeed, StreetRngKind kind, uint agentId, ref uint counter)
        => SampleCore(lambdaMilli, new CounterSource(worldSeed, kind, agentId, ref counter));

    /// <summary>Loi Poisson tren nguon <see cref="IUniformU32"/> bat ky (dung cho test voi nguon gia).</summary>
    public static int SampleCore<TSource>(int lambdaMilli, TSource source)
        where TSource : IUniformU32, allows ref struct
    {
        if (lambdaMilli < 0) throw new ArgumentOutOfRangeException(nameof(lambdaMilli), lambdaMilli, "lambdaMilli khong duoc am.");

        int total = 0;
        int remaining = lambdaMilli;
        while (remaining > 0)
        {
            int chunk = remaining > MaxChunkMilli ? MaxChunkMilli : remaining;
            total = checked(total + Knuth(chunk, ref source));
            remaining -= chunk;
        }
        return total;
    }

    private static int Knuth<TSource>(int lambdaMilli, ref TSource source)
        where TSource : IUniformU32, allows ref struct
    {
        ulong limit = (ulong)FixedMath.ExpNegQ32(lambdaMilli);
        ulong p = 1UL << 32;
        int k = 0;
        do
        {
            k++;
            p = (p * source.NextU32()) >> 32; // p <= 2^32, U32 < 2^32 => khong tran ulong
        }
        while (p > limit);
        return k - 1;
    }

    private ref struct StreamSource(ref RngStreams owner, RngStream stream) : IUniformU32
    {
        private ref RngStreams _owner = ref owner;
        public uint NextU32() => _owner.NextU32(stream);
    }

    private ref struct CounterSource(ulong worldSeed, StreetRngKind kind, uint agentId, ref uint counter) : IUniformU32
    {
        private ref uint _counter = ref counter;
        public uint NextU32()
        {
            uint c = _counter;
            _counter = unchecked(c + 1);
            return CounterRng.NextU32(worldSeed, kind, agentId, c);
        }
    }
}
