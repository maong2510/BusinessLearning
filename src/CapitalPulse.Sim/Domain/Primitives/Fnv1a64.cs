namespace CapitalPulse.Sim.Domain.Primitives;

/// <summary>
/// FNV-1a 64-bit (offset 0xCBF29CE484222325, prime 0x100000001B3) -- ham bam tich luy cho StateHash /
/// EventLogHash (04_technical_architecture_spec.md Sec 3.2, Sec 20.8). Day nhi phan LITTLE-ENDIAN co dinh
/// (khong phu thuoc endianness may) => hash on dinh giua process/may. KHONG phai ham bam mat ma.
/// Mutable struct co chu dich (tich luy tren stack, khong cap phat).
/// </summary>
public struct Fnv1a64
{
    public const ulong OffsetBasis = 0xCBF29CE484222325UL;
    public const ulong Prime = 0x100000001B3UL;

    // Luu hash XOR OffsetBasis de default(Fnv1a64) (toan 0) chinh la trang thai khoi tao hop le,
    // ma van phan biet duoc hash that su bang 0.
    private ulong _x;

    public static Fnv1a64 Create() => default;

    /// <summary>Gia tri hash hien tai (hash cua day byte da them; day rong = <see cref="OffsetBasis"/>).</summary>
    public readonly ulong Value => _x ^ OffsetBasis;

    public void AddByte(byte b)
    {
        ulong h = _x ^ OffsetBasis;
        unchecked { h = (h ^ b) * Prime; }
        _x = h ^ OffsetBasis;
    }

    public void AddBytes(ReadOnlySpan<byte> bytes)
    {
        for (int i = 0; i < bytes.Length; i++) AddByte(bytes[i]);
    }

    public void AddU16(ushort v) { AddByte((byte)v); AddByte((byte)(v >> 8)); }

    public void AddU32(uint v)
    {
        AddByte((byte)v); AddByte((byte)(v >> 8)); AddByte((byte)(v >> 16)); AddByte((byte)(v >> 24));
    }

    public void AddI32(int v) => AddU32(unchecked((uint)v));

    public void AddU64(ulong v)
    {
        AddU32((uint)v);
        AddU32((uint)(v >> 32));
    }

    public void AddI64(long v) => AddU64(unchecked((ulong)v));

    /// <summary>Hash 1 lan day byte.</summary>
    public static ulong Hash(ReadOnlySpan<byte> bytes)
    {
        var h = Create();
        h.AddBytes(bytes);
        return h.Value;
    }
}
