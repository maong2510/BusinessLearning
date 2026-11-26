using System.Runtime.CompilerServices;
using CapitalPulse.Sim.Domain.Primitives;

namespace CapitalPulse.Sim.Domain.Simulation;

/// <summary>Bo dem noi bo 13 stream x 4 tu state = 52 ulong, BLITTABLE, copy theo gia tri (copy
/// WorldState = copy RNG => dung cho WhatIf/snapshot). Khong dung <c>unsafe fixed</c>.</summary>
[InlineArray(RngStreams.StateWordCount)]
public struct RngStateWords
{
    private ulong _element0;
}

/// <summary>
/// Nhieu stream xoshiro256** doc lap, moi stream co state rieng nam TRONG <see cref="WorldState"/>
/// (04_technical_architecture_spec.md Sec 3.4.1 -- "them 1 lan Next() o stream A khong dich chuoi stream B").
/// Seed stream i = <see cref="SplitMix64.Derive"/>(worldSeed, i). Mutable struct co chu dich (copy theo
/// gia tri = nhan doi state; chi advance qua tham chieu duy nhat trong WorldState).
///
/// <para><b>default(RngStreams) KHONG hop le</b> (state toan 0 -> xoshiro chi ra 0): moi lan rut tren stream
/// chua gieo se nem <see cref="InvalidOperationException"/> thay vi am tham tra 0. Dung
/// <see cref="FromSeed"/>. Cac test/Demo cu dung <c>default(WorldState)</c> khong bi anh huong vi khong rut RNG.</para>
/// </summary>
public struct RngStreams
{
    /// <summary>So stream (RngStream co gia tri 0..12). Tang khi them stream o CUOI enum.</summary>
    public const int Count = 13;
    public const int StateWordCount = Count * 4;

    private RngStateWords _words;

    public static RngStreams FromSeed(ulong worldSeed)
    {
        var r = new RngStreams();
        Span<ulong> w = r._words;
        for (int i = 0; i < Count; i++)
            Xoshiro256StarStar.Seed(w.Slice(i * 4, 4), SplitMix64.Derive(worldSeed, (ulong)i));
        return r;
    }

    /// <summary>True neu moi stream da duoc gieo (khong stream nao toan 0).</summary>
    public readonly bool IsSeeded
    {
        get
        {
            for (int i = 0; i < Count; i++)
            {
                if ((_words[i * 4] | _words[i * 4 + 1] | _words[i * 4 + 2] | _words[i * 4 + 3]) == 0) return false;
            }
            return true;
        }
    }

    /// <summary>So 64-bit ke tiep cua stream <paramref name="stream"/>.</summary>
    public ulong NextU64(RngStream stream)
    {
        int i = (int)stream;
        if ((uint)i >= Count) throw new ArgumentOutOfRangeException(nameof(stream), stream, "RngStream khong hop le.");
        Span<ulong> w = _words;
        Span<ulong> s = w.Slice(i * 4, 4);
        if ((s[0] | s[1] | s[2] | s[3]) == 0)
            throw new InvalidOperationException("RngStreams chua duoc gieo: dung RngStreams.FromSeed(worldSeed).");
        return Xoshiro256StarStar.Next(s);
    }

    /// <summary>32 bit CAO cua so 64-bit ke tiep (bit cao cua xoshiro256** chat luong tot nhat).</summary>
    public uint NextU32(RngStream stream) => (uint)(NextU64(stream) >> 32);

    /// <summary>So deu trong [0, exclusiveMax) bang multiply-shift (khong chia, khong float; lech &lt; 2^-32 tuong doi).</summary>
    public uint NextUInt(RngStream stream, uint exclusiveMax)
    {
        if (exclusiveMax == 0) throw new ArgumentOutOfRangeException(nameof(exclusiveMax), "exclusiveMax phai > 0.");
        return (uint)(((ulong)NextU32(stream) * exclusiveMax) >> 32);
    }

    /// <summary>Chep 52 tu state ra <paramref name="destination"/> theo thu tu co dinh [stream*4 + k]
    /// (dung cho StateHasher/snapshot). <paramref name="destination"/> phai dai &gt;= <see cref="StateWordCount"/>.</summary>
    public readonly void CopyStateTo(Span<ulong> destination)
    {
        if (destination.Length < StateWordCount) throw new ArgumentException("Vung dich qua ngan.", nameof(destination));
        for (int i = 0; i < StateWordCount; i++) destination[i] = _words[i];
    }

}
