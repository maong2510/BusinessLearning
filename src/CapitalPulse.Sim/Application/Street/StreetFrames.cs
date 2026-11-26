using System.Globalization;
using System.Text;

namespace CapitalPulse.Sim.Application.Street;

// "Khung" trinh dien cua Street (04_technical_architecture_spec.md Sec 20.8.3/20.8.5, VS1.4): TickSummary di kem MOI frame, StreetSnapshot = trang thai day du tai 1 tick.
// Day la DTO + JSON CHUAN TAC (khoa co thu tu co dinh, so nguyen, khong khoang trang) dung chung boi: server (StreetEngine.BuildSnapshot), reducer C# (Presentation.Shared) va reducer JS
// -> P-SNAP so SANH CHUOI chuan tac. Khong co float. Khong co tien (BR-050).

/// <summary>Con so HUD cap quan (BR-047: HUD khong dem model 3D): <c>[storefrontId, orderQueueLen, inPrep, pendingPrep, seated]</c>.</summary>
public readonly record struct StoreSummary(ushort StorefrontId, int OrderQueueLen, int InPrep, int PendingPrep, int Seated);

/// <summary>
/// <c>sum</c> cua frame (Sec 20.8.2 cuoi): <c>a</c> = so agent dang song, <c>b</c> = so khach Batch bi gop (VS2.1; 0 o VS1), <c>amb</c> = <c>ambientMilli</c> (khach nen, milli-nguoi/tick,
/// DEC-142: client tu sinh), <c>s</c> = theo quan.
/// </summary>
public sealed record TickSummary(int Active, int BatchPassed, long AmbientMilli, IReadOnlyList<StoreSummary> Stores)
{
    public string ToJson()
    {
        var sb = new StringBuilder(64);
        AppendJson(sb);
        return sb.ToString();
    }

    internal void AppendJson(StringBuilder sb)
    {
        sb.Append("{\"a\":").Append(Active.ToString(CultureInfo.InvariantCulture))
          .Append(",\"b\":").Append(BatchPassed.ToString(CultureInfo.InvariantCulture))
          .Append(",\"amb\":").Append(AmbientMilli.ToString(CultureInfo.InvariantCulture))
          .Append(",\"s\":[");
        for (int i = 0; i < Stores.Count; i++)
        {
            if (i > 0) sb.Append(',');
            var s = Stores[i];
            sb.Append('[').Append(s.StorefrontId.ToString(CultureInfo.InvariantCulture))
              .Append(',').Append(s.OrderQueueLen.ToString(CultureInfo.InvariantCulture))
              .Append(',').Append(s.InPrep.ToString(CultureInfo.InvariantCulture))
              .Append(',').Append(s.PendingPrep.ToString(CultureInfo.InvariantCulture))
              .Append(',').Append(s.Seated.ToString(CultureInfo.InvariantCulture)).Append(']');
        }
        sb.Append("]}");
    }
}

/// <summary>Doan di hien tai cua agent: <c>t0</c> = giay game tuyet doi (<c>60 x tick + sec</c>) luc bat dau, <c>Path</c> = nodeId (client suy vi tri tu <c>(path, t0, speed)</c>, Sec 20.10).</summary>
public sealed record WalkSnapshot(int T0Sec, IReadOnlyList<ushort> Path);

/// <summary>
/// 1 agent trong Snapshot: <c>[agentId, appearanceSeed, persona, state, storefrontId, ticketId, speed, walk, seatId]</c> (Sec 20.8.5). <c>State</c> la trang thai NHIN DUOC (view state):
/// 1 Walking(gom AtDoor), 3 QueuedOrder(gom Ordering), 5 WaitingSeat, 6 WaitingPrep, 7 Seated, 8 Paying, 9 Leaving. <c>SeatId</c> chi != 0 khi State = Seated.
/// </summary>
public sealed record AgentSnapshot(uint AgentId, uint AppearanceSeed, int Persona, int State, int StorefrontId, uint TicketId, int Speed, WalkSnapshot? Walk, int SeatId);

/// <summary>1 quan trong Snapshot: <c>OrderQueue</c> = agentId theo thu tu vao hang, DAU = dang o quay (gom ca nguoi dang goi mon); <c>NextToggleTick</c> do Sim tinh (-1 = khong doi).</summary>
public sealed record StorefrontSnapshot(ushort StorefrontId, int OpenNow, int StaffOnDuty, long NextToggleTick, IReadOnlyList<uint> OrderQueue, int InPrep, int Seated);

/// <summary>
/// 1 su co dang hoat dong trong Snapshot (Sec 20.8.5 <c>incidents[]</c>, VS1.5): <c>[incidentId, defCode, storefrontId, startTick, durationTicks, severity, bottleneck]</c>.
/// <c>DefCode</c> = INC-xx (wire); <c>DurationTicks</c> = <c>responseWindowTicks</c> (INC-01) -- client ve dem nguoc <c>startTick + durationTicks - tick</c> (the "pull": CHI ten + icon + dem nguoc;
/// so tac dong chi khi nguoi choi cham, Sec 20.7). KHONG co tien (BR-050).
/// </summary>
public sealed record IncidentSnapshot(uint IncidentId, int DefCode, int StorefrontId, long StartTick, int DurationTicks, int Severity, int Bottleneck);

/// <summary>Snapshot day du tai 1 tick (Sec 20.8.5): du de client dung lai moi thu tu <c>(nodePath, t0, speed)</c> ma khong can lich su.</summary>
public sealed record StreetSnapshot(
    long Tick, int Day, int MinuteOfDay, int Period, ulong LastSeq, string EventLogHash, string LayoutHash,
    IReadOnlyList<AgentSnapshot> Agents, IReadOnlyList<StorefrontSnapshot> Storefronts, IReadOnlyList<IncidentSnapshot> Incidents, TickSummary Sum)
{
    /// <summary>JSON CHUAN TAC (xem ghi chu dau file): thu tu khoa co dinh, agent sap theo agentId, quan theo storefrontId.</summary>
    public string ToCanonicalJson()
    {
        var sb = new StringBuilder(256 + Agents.Count * 80);
        sb.Append("{\"v\":1,\"k\":\"s\",\"tick\":").Append(Tick.ToString(CultureInfo.InvariantCulture))
          .Append(",\"clk\":{\"d\":").Append(Day.ToString(CultureInfo.InvariantCulture))
          .Append(",\"m\":").Append(MinuteOfDay.ToString(CultureInfo.InvariantCulture))
          .Append(",\"p\":").Append(Period.ToString(CultureInfo.InvariantCulture))
          .Append("},\"seq\":").Append(LastSeq.ToString(CultureInfo.InvariantCulture))
          .Append(",\"eventLogHash\":\"").Append(EventLogHash)
          .Append("\",\"layoutHash\":\"").Append(LayoutHash)
          .Append("\",\"agents\":[");
        for (int i = 0; i < Agents.Count; i++)
        {
            if (i > 0) sb.Append(',');
            var a = Agents[i];
            sb.Append('[').Append(a.AgentId.ToString(CultureInfo.InvariantCulture))
              .Append(',').Append(a.AppearanceSeed.ToString(CultureInfo.InvariantCulture))
              .Append(',').Append(a.Persona.ToString(CultureInfo.InvariantCulture))
              .Append(',').Append(a.State.ToString(CultureInfo.InvariantCulture))
              .Append(',').Append(a.StorefrontId.ToString(CultureInfo.InvariantCulture))
              .Append(',').Append(a.TicketId.ToString(CultureInfo.InvariantCulture))
              .Append(',').Append(a.Speed.ToString(CultureInfo.InvariantCulture))
              .Append(',');
            if (a.Walk is null) sb.Append("null");
            else
            {
                sb.Append("{\"t0\":").Append(a.Walk.T0Sec.ToString(CultureInfo.InvariantCulture)).Append(",\"p\":[");
                for (int p = 0; p < a.Walk.Path.Count; p++)
                {
                    if (p > 0) sb.Append(',');
                    sb.Append(a.Walk.Path[p].ToString(CultureInfo.InvariantCulture));
                }
                sb.Append("]}");
            }
            sb.Append(',').Append(a.SeatId.ToString(CultureInfo.InvariantCulture)).Append(']');
        }
        sb.Append("],\"storefronts\":[");
        for (int i = 0; i < Storefronts.Count; i++)
        {
            if (i > 0) sb.Append(',');
            var s = Storefronts[i];
            sb.Append('[').Append(s.StorefrontId.ToString(CultureInfo.InvariantCulture))
              .Append(',').Append(s.OpenNow.ToString(CultureInfo.InvariantCulture))
              .Append(',').Append(s.StaffOnDuty.ToString(CultureInfo.InvariantCulture))
              .Append(',').Append(s.NextToggleTick.ToString(CultureInfo.InvariantCulture))
              .Append(",[");
            for (int q = 0; q < s.OrderQueue.Count; q++)
            {
                if (q > 0) sb.Append(',');
                sb.Append(s.OrderQueue[q].ToString(CultureInfo.InvariantCulture));
            }
            sb.Append("],").Append(s.InPrep.ToString(CultureInfo.InvariantCulture))
              .Append(',').Append(s.Seated.ToString(CultureInfo.InvariantCulture)).Append(']');
        }
        sb.Append("],\"incidents\":[");
        for (int i = 0; i < Incidents.Count; i++)
        {
            if (i > 0) sb.Append(',');
            var n = Incidents[i];
            sb.Append('[').Append(n.IncidentId.ToString(CultureInfo.InvariantCulture))
              .Append(',').Append(n.DefCode.ToString(CultureInfo.InvariantCulture))
              .Append(',').Append(n.StorefrontId.ToString(CultureInfo.InvariantCulture))
              .Append(',').Append(n.StartTick.ToString(CultureInfo.InvariantCulture))
              .Append(',').Append(n.DurationTicks.ToString(CultureInfo.InvariantCulture))
              .Append(',').Append(n.Severity.ToString(CultureInfo.InvariantCulture))
              .Append(',').Append(n.Bottleneck.ToString(CultureInfo.InvariantCulture)).Append(']');
        }
        sb.Append("],\"sum\":");
        Sum.AppendJson(sb);
        sb.Append('}');
        return sb.ToString();
    }
}
