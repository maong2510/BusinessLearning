namespace CapitalPulse.Sim.Domain.Time;

/// <summary>
/// Giay game tuyet doi trong Sim: <c>60 * tick + giay trong phut</c> (04_technical_architecture_spec.md Sec 20.3,
/// DEC-131). Vua <c>int</c> (259.200 tick * 60 = 15,5 trieu). Tick T xu ly cac giay [60T, 60T+59];
/// <c>TickOfDay = T % 1440</c> giu nguyen. LUU Y: day la giay GAME (1 phut game = 60 giay game), KHONG lien quan
/// <c>REAL_SECONDS_PER_TICK = 10</c> (giay thuc cua online shard).
/// </summary>
public readonly struct SimSecond : IComparable<SimSecond>, IEquatable<SimSecond>
{
    public const int SecondsPerTick = 60;

    public int Value { get; }

    private SimSecond(int value) { Value = value; }

    /// <summary>Giay bat dau cua tick (giay 0 cua phut do).</summary>
    public static SimSecond StartOfTick(long tick) => FromTick(tick, 0);

    public static SimSecond FromTick(long tick, int secondInTick)
    {
        if (tick < 0) throw new ArgumentOutOfRangeException(nameof(tick), tick, "Tick khong duoc am.");
        if ((uint)secondInTick >= SecondsPerTick)
            throw new ArgumentOutOfRangeException(nameof(secondInTick), secondInTick, "Giay trong phut phai trong [0,59].");
        return new SimSecond(checked((int)(tick * SecondsPerTick + secondInTick)));
    }

    public static SimSecond FromValue(int value)
    {
        if (value < 0) throw new ArgumentOutOfRangeException(nameof(value), value, "SimSecond khong duoc am.");
        return new SimSecond(value);
    }

    /// <summary>Tick chua giay nay.</summary>
    public long Tick => Value / SecondsPerTick;

    /// <summary>Giay trong phut, [0,59].</summary>
    public int SecondInTick => Value % SecondsPerTick;

    public SimSecond AddSeconds(int seconds) => FromValue(checked(Value + seconds));

    public int CompareTo(SimSecond other) => Value.CompareTo(other.Value);
    public bool Equals(SimSecond other) => Value == other.Value;
    public override bool Equals(object? obj) => obj is SimSecond o && Equals(o);
    public override int GetHashCode() => Value;
    public override string ToString() => $"t{Tick}+{SecondInTick:D2}s";
    public static bool operator ==(SimSecond a, SimSecond b) => a.Value == b.Value;
    public static bool operator !=(SimSecond a, SimSecond b) => a.Value != b.Value;
    public static bool operator <(SimSecond a, SimSecond b) => a.Value < b.Value;
    public static bool operator >(SimSecond a, SimSecond b) => a.Value > b.Value;
    public static bool operator <=(SimSecond a, SimSecond b) => a.Value <= b.Value;
    public static bool operator >=(SimSecond a, SimSecond b) => a.Value >= b.Value;
}
