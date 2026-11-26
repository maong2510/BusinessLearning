using CapitalPulse.Sim.Domain.Time;

namespace CapitalPulse.Sim.Domain.Simulation;

/// <summary>
/// System #1 cua pipeline (04_technical_architecture_spec.md Sec 3.3 Phase A, #1 "TimeSystem") --
/// CHI system KHONG phu thuoc system nao khac. Chot <see cref="GameTimestamp"/> cua tick hien tai vao WorldState
/// bang toan hoc THUAN (<see cref="GameCalendar"/>) -- KHONG doc DateTime.Now/Stopwatch (nguyen tac R / Sec 3.4.3).
/// Moi system chay SAU trong pipeline doc WorldState.Calendar da duoc system nay chot, khong tu
/// tinh lai (Sec 3.3 "mot system chi duoc doc output cua system dung truoc no trong cung tick").
///
/// <para><b>[VS1.1 -- ADDITIVE, Sec 20.4A DEC-141]</b> Chot them <see cref="WorldState.Clock"/> =
/// <c>GameClock.At(tick, policy)</c> (nguon duy nhat cua gio/buoi) va phat <see cref="SimEventCodes.PeriodChanged"/> vao
/// <c>state.Events</c> tai tick DAU TIEN cua buoi moi (sec 0): dieu kien <c>Of(minute(tick-1)) != Of(minute(tick))</c> la
/// HAM THUAN cua tick (khong phu thuoc state truoc) =&gt; dung 4 lan/ngay tai 05:00/11:00/14:00/18:00 voi ranh gioi mac
/// dinh, bat ke state khoi tao. <see cref="WorldState.NextEventSeq"/> tang du <c>state.Events</c> co null hay khong (state
/// khong phu thuoc cach quan sat). Constructor khong tham so van dung (policy mac dinh) nen moi noi goi <c>new TimeSystem()</c>
/// cu khong doi.</para>
/// </summary>
public sealed class TimeSystem : ISimSystem
{
    private readonly DayPeriodPolicy _policy;

    /// <param name="policy">Ranh gioi 4 buoi (mac dinh Economist chot 05/11/14/18h).</param>
    public TimeSystem(DayPeriodPolicy? policy = null)
    {
        _policy = policy ?? DayPeriodPolicy.Default;
    }

    public void Execute(ref WorldState state, in TickContext ctx)
    {
        state.Tick = ctx.Tick;
        state.Calendar = GameCalendar.At(ctx.Tick);
        state.Clock = GameClock.At(ctx.Tick, _policy);

        if (ctx.Tick > 0)
        {
            DayPeriod previous = _policy.Of(GameCalendar.TickOfDay(ctx.Tick - 1));
            if (previous != state.Clock.Period)
            {
                ulong seq = state.NextEventSeq++;
                state.Events?.Append(SimEvent.Create(
                    seq, SimEventCodes.PeriodChanged, sec: 0, agentId: 0,
                    args: [state.Clock.Day, (long)state.Clock.Period]));
            }
        }
    }
}
