using CapitalPulse.Sim.Domain.Time;

namespace CapitalPulse.Sim.Domain.Simulation;

/// <summary>
/// State cua mo phong tai 1 tick (04_technical_architecture_spec.md Sec 3.2 "WorldState -- struct-
/// of-arrays, serializable"). Day la mutable struct CO CHU DICH (Kernel truyen "ref WorldState" cho tung
/// ISimSystem.Execute, dung nguyen tac "AdvanceTick la noi DUY NHAT thay doi state", Sec 3.2) -- KHONG
/// mutate tu ben ngoai SimulationKernel.AdvanceTick.
///
/// <para><b>M0:</b> <see cref="Tick"/>, <see cref="Calendar"/>. <b>[VS1.1 -- ADDITIVE, Sec 20.3/20.13]</b>: them
/// <see cref="Clock"/> (GameClock do TimeSystem chot), <see cref="WorldSeed"/> + <see cref="Rng"/> (13 stream
/// co trang thai), bo dem id (<see cref="NextAgentId"/>/<see cref="NextTicketId"/>/<see cref="NextIncidentId"/>,
/// khong tai dung, khoi dau 1; 0 = "khong co"), <see cref="NextEventSeq"/>, <see cref="EventLogHash"/>,
/// <see cref="StateHash"/>. <c>new WorldState { Tick = n }</c> va <c>default(WorldState)</c> cu van dung nhu cu
/// (them truong KHONG doi hanh vi hay API cu). Tham chieu <c>StreetState</c> (SoA khach) CHUA co: la VS1.3.</para>
///
/// <para>State chua gieo: <c>Rng</c> default KHONG hop le (xem <see cref="RngStreams"/>) -- dung
/// <see cref="CreateSeeded"/> cho moi duong chay can RNG. Cac bo dem id khoi dau 1 trong <see cref="CreateSeeded"/>
/// (0 duoc danh cho "khong co", vi du <c>TicketId</c>/<c>agentId = 0</c> trong su kien he thong).</para>
/// </summary>
public struct WorldState
{
    public long Tick;
    public GameTimestamp Calendar;

    // ---- [VS1.1] additive ----

    /// <summary>Do <see cref="TimeSystem"/> (slot 1) chot moi tick; moi system sau CHI DOC (Sec 20.4A).</summary>
    public GameClock Clock;

    /// <summary>Seed the gioi (vao snapshot/rulesetVersion); cung la khoa cua <c>CounterRng</c> (Sec 20.2).</summary>
    public ulong WorldSeed;

    /// <summary>13 stream xoshiro256** co trang thai, nam trong state => serialize + replay dung chuoi (Sec 3.4.1).</summary>
    public RngStreams Rng;

    /// <summary>Id ke tiep (tang don dieu, khong tai dung, Sec 3.4.4/20.2). Gia tri 0 = chua khoi tao (xem remarks).</summary>
    public uint NextAgentId;
    public uint NextTicketId;
    public uint NextIncidentId;

    /// <summary>Bo dem Seq cua <see cref="SimEvent"/> tang don dieu trong shard (Sec 20.8).</summary>
    public ulong NextEventSeq;

    /// <summary>Hash chuoi su kien den het tick hien tai (<see cref="EventLogHasher"/>).</summary>
    public ulong EventLogHash;

    /// <summary>"Cong ra" su kien cua tick DANG CHAY (Sec 20.3: su kien di qua state, khong nhet vao TickContext). BUG-007 (v0.11.2):
    /// buffer thuoc ve <c>SimulationKernel</c>, KHONG phai du lieu state -- Kernel chi cai trong luc pipeline chay va go ra
    /// (CurrentState/WorldState tra ve luon co <c>Events == null</c>) nen copy/fork state khong chia se su kien. KHONG nam trong
    /// <see cref="StateHash"/> (noi dung di vao <see cref="EventLogHash"/>). null khi state dung ngoai Kernel -- system phai chiu
    /// null (bo qua phat, van tang <see cref="NextEventSeq"/>).
    /// <para><b>Chot phan nao cua state vao <see cref="StateHash"/> (VS1.3 tro di, <c>StreetState</c>):</b> MOI du lieu la "su that Sim" va
    /// khong suy lai duoc tu phan con lai PHAI vao hash theo thu tu co dinh -- agent SoA (tat ca cot), heap <c>StreetEventScheduler</c>
    /// (<c>SnapshotSorted</c> + <c>NextSeq</c>), bo dem id, bo tich D-mode, RNG. KHONG vao hash: buffer su kien cua tick (dau ra,
    /// da di vao <see cref="EventLogHash"/>), cache trinh dien/Read-model, moi thu client-side.</para></summary>
    public EventBuffer? Events;

    /// <summary>[VS1.3] Trang thai canh cua pho (SoA khach, hang doi, scheduler...). THAM CHIEU, nhung (nhu <see cref="Events"/>) do <c>SimulationKernel</c> so huu: Kernel
    /// nhan BAN SAO SAU luc khoi tao, chi cai vao state trong luc pipeline chay + luc tinh <see cref="StateHash"/>, roi go ra (state tra ra luon <c>Street == null</c>)
    /// =&gt; fork khong chia se. VAO <see cref="StateHash"/> khi co mat (xem <c>StreetState</c>). null neu khong co pho.</summary>
    public IWorldStateExtension? Street;

    /// <summary>FNV-1a 64 cua toan bo state (tru chinh truong nay) sau moi tick, do Kernel tinh (<see cref="StateHasher"/>).</summary>
    public ulong StateHash;

    /// <summary>Tao state da gieo: Rng tu seed, id bat dau tu 1 (0 = khong co).</summary>
    public static WorldState CreateSeeded(ulong worldSeed, long tick = 0)
    {
        return new WorldState
        {
            Tick = tick,
            WorldSeed = worldSeed,
            Rng = RngStreams.FromSeed(worldSeed),
            NextAgentId = 1,
            NextTicketId = 1,
            NextIncidentId = 1,
            NextEventSeq = 1,
        };
    }
}
