using CapitalPulse.Sim.Domain.Primitives;

namespace CapitalPulse.Sim.Domain.Simulation;

/// <summary>
/// State hash FNV-1a 64 moi tick (04_technical_architecture_spec.md Sec 3.2 "<c>StateHasher.Compute</c>", Sec 3.4.4).
/// Hash TUAN TU, LITTLE-ENDIAN, theo thu tu truong co dinh duoi day (KHONG phai reflection/BinaryFormatter =>
/// on dinh giua process/may/phien ban runtime). <see cref="WorldState.StateHash"/> KHONG nam trong dau vao.
/// DOI thu tu/truong = DOI golden (can review + bump <see cref="SchemaTag"/>).
/// </summary>
public static class StateHasher
{
    /// <summary>Tien to phien ban khuon dang hash (doi khi doi thu tu/tap truong).</summary>
    public const uint SchemaTag = 0x31485343; // "CSH1" little-endian

    public static ulong Compute(in WorldState s)
    {
        var h = Fnv1a64.Create();
        h.AddU32(SchemaTag);
        h.AddI64(s.Tick);
        h.AddI64(s.Calendar.Tick);
        h.AddI32(s.Calendar.TickOfDay);
        h.AddI64(s.Calendar.DayIndex);
        h.AddI32(s.Clock.Day);
        h.AddI32(s.Clock.MinuteOfDay);
        h.AddByte((byte)s.Clock.Period);
        h.AddU64(s.WorldSeed);
        h.AddU32(s.NextAgentId);
        h.AddU32(s.NextTicketId);
        h.AddU32(s.NextIncidentId);
        h.AddU64(s.NextEventSeq);
        h.AddU64(s.EventLogHash);

        Span<ulong> rng = stackalloc ulong[RngStreams.StateWordCount];
        s.Rng.CopyStateTo(rng);
        for (int i = 0; i < rng.Length; i++) h.AddU64(rng[i]);
        // [VS1.3] Trang thai canh: CHI them vao hash khi co pho (khong co pho => hash KHONG doi so voi VS1.1/1.2, golden cu giu nguyen).
        if (s.Street is not null) { h.AddByte(1); s.Street.HashInto(ref h); }
        return h.Value;
    }
}

/// <summary>
/// Hash chuoi su kien (golden-master) -- <c>EventLogHash(T) = FNV1a64(EventLogHash(T-1) || canonicalBytes(events cua T))</c>,
/// schema <b>v1 chot o v0.11.2 (BUG-009)</b>, little-endian, KHONG phai chuoi JSON (hash khong phu thuoc cach in JSON):
/// <code>
/// u32 SchemaTag ("ELH1")
/// u64 previousHash
/// u32 eventCount                      (ranh gioi tick khong nham lan; tick rong van co dau vet)
/// moi su kien:
///   u64 seq                           (VAO HASH - xem ben duoi)
///   u16 code, u8 sec, u32 agentId
///   u8  argCount (0..6), i64 x argCount     (so doi so la mot phan cua noi dung)
///   u16 pathLen, u16 x pathLen              (payload bien do dai nodePath; 0 neu khong co)
/// </code>
/// <para><b>Vi sao <c>seq</c> vao hash</b> (khac ban nhap Sec 20.8 "khong co seq"): Sec 20.8.6 R1 yeu cau tai sinh sau su co cho
/// CUNG <c>seq</c> (client dedupe theo seq) va BR-052 "seq lien tuc khong lo". Neu seq nam ngoai hash, trung/lech seq chi lo
/// qua <c>NextEventSeq</c> trong StateHash (tong), khong theo tung su kien. Doi lai hash phu thuoc bo dem seq cua shard
/// (da la 1 phan cua state tat dinh nen khong them rui ro). <c>argCount</c> + <c>pathLen</c> + <c>eventCount</c> duoc bam de hai
/// chuoi khac cau truc khong the trung byte.</para>
/// Doi dinh dang nay = doi golden (bump <see cref="SchemaTag"/> o day). Hash khoi dau (T=0) = 0.
/// </summary>
public static class EventLogHasher
{
    public const uint SchemaTag = 0x31484C45; // "ELH1"

    public static ulong Chain(ulong previous, ReadOnlySpan<SimEvent> events)
    {
        var h = Fnv1a64.Create();
        h.AddU32(SchemaTag);
        h.AddU64(previous);
        h.AddU32((uint)events.Length);
        for (int i = 0; i < events.Length; i++)
        {
            ref readonly var e = ref events[i];
            h.AddU64(e.Seq);
            h.AddU16(e.Code);
            h.AddByte(e.Sec);
            h.AddU32(e.AgentId);
            h.AddByte(e.ArgCount);
            for (int a = 0; a < e.ArgCount; a++) h.AddI64(e.GetArg(a));
            ushort[]? path = e.NodePath;
            h.AddU16((ushort)(path?.Length ?? 0));
            if (path != null)
                for (int p = 0; p < path.Length; p++) h.AddU16(path[p]);
        }
        return h.Value;
    }
}
