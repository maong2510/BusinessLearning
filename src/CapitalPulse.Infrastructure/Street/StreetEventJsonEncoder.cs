using System.Globalization;
using System.Text;
using CapitalPulse.Sim.Application.Street;
using CapitalPulse.Sim.Domain.Simulation;
using CapitalPulse.Sim.Domain.Time;

namespace CapitalPulse.Sim.Infrastructure.Street;

/// <summary>
/// Ma hoa khung trinh dien Street sang JSON Lines (04_technical_architecture_spec.md Sec 20.8.3, v0.11.4 -- chot BUG-013): <b>cung dang</b> khung <c>Delta</c> mau cua spec
/// (<c>k, street, tick, clk, seq, ev, sum</c>), them <c>h</c> (EventLogHash sau tick, de kiem/golden). Tang Infrastructure: ham THUAN cua <see cref="SimEvent"/>/<see cref="TickSummary"/>,
/// KHONG ghi nguoc vao state (INV-STREET-OBS). So nguyen thuan -- khong float; luon '\n' + InvariantCulture =&gt; file giong nhau tren moi may (golden).
/// <list type="bullet">
/// <item><c>{"v":1,"k":"hello","street":1,"worldSeed":..,"layoutHash":"..","rulesetVersion":"..","tick":T0,"periodPolicy":[300,660,840,1080]}</c> (Sec 20.8.1/20.4A)</item>
/// <item>moi tick (KE CA tick khong co su kien, de client luon biet gio chinh thuc, Sec 20.4A): <c>{"v":1,"k":"d","street":1,"tick":T,"clk":{"d","m","p"},"seq":[tu,den],"h":"hex16","ev":[[code,sec,agentId,...args,[nodePath]]],"sum":{"a","b","amb","s"}}</c>;
/// <c>seq</c> = [seq dau, seq cuoi] cua cac su kien trong frame, <c>[]</c> neu frame rong (client giu <c>lastSeq</c>, phat hien lo theo seq)</item>
/// <item><c>{"k":"end","lastTick":..,"stateHash":"..","eventLogHash":"..","events":N}</c></item>
/// </list>
/// </summary>
public static class StreetEventJsonEncoder
{
    public static string Hello(int streetId, ulong worldSeed, string layoutHash, string rulesetVersion, long tick, IReadOnlyList<int> periodStartMinutes)
        => $"{{\"v\":1,\"k\":\"hello\",\"street\":{streetId.ToString(CultureInfo.InvariantCulture)},\"worldSeed\":{worldSeed.ToString(CultureInfo.InvariantCulture)},\"layoutHash\":\"{layoutHash}\",\"rulesetVersion\":\"{rulesetVersion}\",\"tick\":{tick.ToString(CultureInfo.InvariantCulture)},\"periodPolicy\":[{string.Join(",", periodStartMinutes.Select(m => m.ToString(CultureInfo.InvariantCulture)))}]}}";

    public static string End(long lastTick, ulong stateHash, ulong eventLogHash, long eventCount)
        => $"{{\"k\":\"end\",\"lastTick\":{lastTick.ToString(CultureInfo.InvariantCulture)},\"stateHash\":\"{stateHash:x16}\",\"eventLogHash\":\"{eventLogHash:x16}\",\"events\":{eventCount.ToString(CultureInfo.InvariantCulture)}}}";

    /// <summary>1 dong Delta cho 1 tick (luon tra ve, ke ca khong co su kien).</summary>
    public static string Frame(int streetId, long tick, GameClock clock, ulong eventLogHash, IReadOnlyList<SimEvent> events, TickSummary sum)
    {
        var sb = new StringBuilder(128 + events.Count * 40);
        sb.Append("{\"v\":1,\"k\":\"d\",\"street\":").Append(streetId.ToString(CultureInfo.InvariantCulture))
          .Append(",\"tick\":").Append(tick.ToString(CultureInfo.InvariantCulture))
          .Append(",\"clk\":{\"d\":").Append(clock.Day.ToString(CultureInfo.InvariantCulture))
          .Append(",\"m\":").Append(clock.MinuteOfDay.ToString(CultureInfo.InvariantCulture))
          .Append(",\"p\":").Append(((int)clock.Period).ToString(CultureInfo.InvariantCulture)).Append('}');
        sb.Append(",\"seq\":");
        if (events.Count == 0) sb.Append("[]");
        else sb.Append('[').Append(events[0].Seq.ToString(CultureInfo.InvariantCulture)).Append(',').Append(events[^1].Seq.ToString(CultureInfo.InvariantCulture)).Append(']');
        sb.Append(",\"h\":\"").Append(eventLogHash.ToString("x16", CultureInfo.InvariantCulture)).Append("\",\"ev\":[");
        for (int i = 0; i < events.Count; i++)
        {
            if (i > 0) sb.Append(',');
            AppendEvent(sb, events[i]);
        }
        sb.Append("],\"sum\":").Append(sum.ToJson()).Append('}');
        return sb.ToString();
    }

    public static void AppendEvent(StringBuilder sb, in SimEvent e)
    {
        sb.Append('[').Append(e.Code.ToString(CultureInfo.InvariantCulture))
          .Append(',').Append(e.Sec.ToString(CultureInfo.InvariantCulture))
          .Append(',').Append(e.AgentId.ToString(CultureInfo.InvariantCulture));
        for (int a = 0; a < e.ArgCount; a++) sb.Append(',').Append(e.GetArg(a).ToString(CultureInfo.InvariantCulture));
        if (e.NodePath is { Length: > 0 } path)
        {
            sb.Append(",[");
            for (int i = 0; i < path.Length; i++)
            {
                if (i > 0) sb.Append(',');
                sb.Append(path[i].ToString(CultureInfo.InvariantCulture));
            }
            sb.Append(']');
        }
        sb.Append(']');
    }
}
