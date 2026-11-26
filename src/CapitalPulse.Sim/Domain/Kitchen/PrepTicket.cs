using CapitalPulse.Sim.Domain.Ordering;

namespace CapitalPulse.Sim.Domain.Kitchen;

/// <summary>
/// <b>PrepTicket</b> (04_technical_architecture_spec.md Sec 20.5; Eco 17.6.3 / 18.9.3) -- 1 phieu che bien cua <see cref="KitchenQueue"/>.
/// Thoi gian theo GIAY game (SimSecond.Value), KHONG tick nguyen, de khop <c>t_prep</c> le (2,5 phut = 150 s). Bounded Context Company Operations (DEC-130).
/// <para><c>PrepSec = round(tMakeSec x ThetaBps / 10.000)</c> (<c>MulDiv HalfAwayFromZero</c>, Eco 17.6.3 "EstimatedPrepTicks"); <c>ThetaBps</c> = theta_{f,ch}
/// (<b>khong phai</b> <c>thetaBalkBps</c> cua balk, Eco 17.6.4) -- luu de cong don <c>CapacityDemand = Sum N_ch x theta_ch</c>.
/// <c>SlaDeadlineSec</c> chi cho Delivery (Sec 18.3), null o cac kenh khac.</para>
/// </summary>
public readonly record struct PrepTicket(
    uint TicketId, uint CustomerSeq, int StorefrontId, OrderChannel Channel,
    int EnqueuedSec, int PrepSec, int ThetaBps, int? SlaDeadlineSec);

/// <summary>Ket qua <see cref="KitchenQueue.TryStartNext"/> (= <c>DequeueNext</c>, Eco 18.9.1: <c>PrepStarted</c> xay ra DUNG luc nay).</summary>
public readonly record struct PrepStart(PrepTicket Ticket, int SlotIndex, int StartSec, int EndSec);

/// <summary>So do bep (Sec 20.5 <c>KitchenMetrics</c>): <c>CapacityDemandBps</c> = Sum theta_ch cua cac phieu DA BAT DAU (don vi bps cua "luot-tuong duong dine-in"),
/// tach theo kenh; dung doi chieu <c>KitchenCapacityCalculator.CapacityDemand</c> (A/B kich ban Sec 20.5.1: 0 sai khac).</summary>
public sealed record KitchenMetrics(
    long BusySlotSeconds, long[] ThetaBpsSumByChannel, long[] StartedByChannel, long CancelledPending, long ExpiredDelivery, int MaxQueueLen);
