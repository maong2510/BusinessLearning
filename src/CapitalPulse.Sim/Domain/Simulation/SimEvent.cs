namespace CapitalPulse.Sim.Domain.Simulation;

/// <summary>Ma su kien (wire <c>u16</c>) dung chung bang ma cua 04_technical_architecture_spec.md Sec 20.8.2.
/// Chi liet ke nhung ma da hien thuc o Domain.Simulation; ma Street (Spawned, JoinedQueue...) la VS1.3.</summary>
public static class SimEventCodes
{
    /// <summary>[VS1.1] Ma 24 <c>PeriodChanged</c>, kenh public: <c>args = (day, period)</c>, agentId = 0, sec 0 cua tick dau buoi moi.</summary>
    public const ushort PeriodChanged = 24;
}

/// <summary>
/// 1 su kien Sim bat bien, schema v1 theo 04_technical_architecture_spec.md Sec 20.8 (chot o BUG-009, v0.11.2):
/// <c>[code, sec, agentId, ...args(0..6), [nodePath]]</c>.
/// <list type="bullet">
/// <item><c>Seq</c> = bo dem tang don dieu cua shard (<see cref="WorldState.NextEventSeq"/>), VAO hash (xem <see cref="EventLogHasher"/>).</item>
/// <item><c>Sec</c> = giay trong tick, [0,59] (khop <c>u8</c> cua wire).</item>
/// <item><c>ArgCount</c> in [0, <see cref="MaxArgs"/>] va <c>Arg0..Arg5</c> (i64): so doi so la mot phan cua su kien (IncidentStarted = 6,
/// OrderPlaced = 4...). Doi so ngoai <c>ArgCount</c> luon = 0 (bat bien, nen hai su kien khac do dai khong the trung noi dung).</item>
/// <item><c>NodePath</c> = payload bien do dai (<c>ushort</c> nodeId, Sec 20.8.1) cho <c>Spawned</c>/<c>Walk</c>; null/rong = khong co.
/// Mang KHONG duoc sua sau khi gan vao su kien (quy uoc bat bien).</item>
/// </list>
/// Khong chua tien/Ledger o kenh public (BR-050). Tao qua <see cref="Create"/> (kiem tra mien).
/// </summary>
public readonly struct SimEvent : IEquatable<SimEvent>
{
    public const int MaxArgs = 6;

    public ulong Seq { get; }
    public ushort Code { get; }
    public byte Sec { get; }
    public uint AgentId { get; }
    public byte ArgCount { get; }
    public long Arg0 { get; }
    public long Arg1 { get; }
    public long Arg2 { get; }
    public long Arg3 { get; }
    public long Arg4 { get; }
    public long Arg5 { get; }
    public ushort[]? NodePath { get; }

    private SimEvent(ulong seq, ushort code, byte sec, uint agentId, byte argCount,
        long a0, long a1, long a2, long a3, long a4, long a5, ushort[]? nodePath)
    {
        Seq = seq; Code = code; Sec = sec; AgentId = agentId; ArgCount = argCount;
        Arg0 = a0; Arg1 = a1; Arg2 = a2; Arg3 = a3; Arg4 = a4; Arg5 = a5;
        NodePath = nodePath is { Length: 0 } ? null : nodePath; // chuan hoa: rong == null
    }

    /// <summary>Tao su kien; <paramref name="args"/> co 0..6 phan tu; <paramref name="sec"/> in [0,59].</summary>
    public static SimEvent Create(ulong seq, ushort code, byte sec, uint agentId, ReadOnlySpan<long> args, ushort[]? nodePath = null)
    {
        if (sec > 59) throw new ArgumentOutOfRangeException(nameof(sec), sec, "sec phai trong [0,59].");
        if (args.Length > MaxArgs) throw new ArgumentOutOfRangeException(nameof(args), args.Length, "Toi da 6 doi so (Sec 20.8).");
        if (nodePath is { Length: > ushort.MaxValue }) throw new ArgumentOutOfRangeException(nameof(nodePath), "nodePath qua dai (u16 do dai).");
        return new SimEvent(seq, code, sec, agentId, (byte)args.Length,
            args.Length > 0 ? args[0] : 0, args.Length > 1 ? args[1] : 0, args.Length > 2 ? args[2] : 0,
            args.Length > 3 ? args[3] : 0, args.Length > 4 ? args[4] : 0, args.Length > 5 ? args[5] : 0,
            nodePath);
    }

    /// <summary>Doi so thu <paramref name="index"/> (0..<see cref="ArgCount"/>-1).</summary>
    public long GetArg(int index)
    {
        if ((uint)index >= ArgCount) throw new ArgumentOutOfRangeException(nameof(index));
        return index switch { 0 => Arg0, 1 => Arg1, 2 => Arg2, 3 => Arg3, 4 => Arg4, _ => Arg5 };
    }

    public bool Equals(SimEvent o)
        => Seq == o.Seq && Code == o.Code && Sec == o.Sec && AgentId == o.AgentId && ArgCount == o.ArgCount
        && Arg0 == o.Arg0 && Arg1 == o.Arg1 && Arg2 == o.Arg2 && Arg3 == o.Arg3 && Arg4 == o.Arg4 && Arg5 == o.Arg5
        && (NodePath ?? []).AsSpan().SequenceEqual((o.NodePath ?? []).AsSpan());

    public override bool Equals(object? obj) => obj is SimEvent e && Equals(e);

    // Tat dinh (khong dung HashCode.Combine: ngau nhien hoa theo process). Chi dung cho bang bam, khong anh huong thu tu.
    public override int GetHashCode() => unchecked((int)(Seq * 31 + Code) ^ (int)(Arg0 * 17 + Arg1));

    public static bool operator ==(SimEvent a, SimEvent b) => a.Equals(b);
    public static bool operator !=(SimEvent a, SimEvent b) => !a.Equals(b);

    public override string ToString() => $"#{Seq} code={Code} sec={Sec} agent={AgentId} args={ArgCount}";
}
