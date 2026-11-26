using CapitalPulse.Sim.Domain.Street;

namespace CapitalPulse.Sim.Tests.Domain.Street;

/// <summary>
/// VS1.3 (TC-VS1-FSM-1): test VET CAN moi cap (state x trigger) cua FSM agent (04 Sec 20.2, BR-056, US-099 AC1). Bang ky vong duoi day viet DOC LAP tu SO DO
/// Mermaid cua Sec 20.2 (khong goi <c>AgentTransitions</c> de sinh ky vong); canh <c>Paying -> Seated (PaymentCompletedSit)</c> la SPEC GAP da ghi.
/// </summary>
public class AgentStateMachineTests
{
    // (from, trigger, to, outcome) -- tu so do; moi dong 1 canh nhan.
    private static readonly (AgentState From, AgentTrigger Trigger, AgentState To, AgentOutcome Outcome)[] Expected =
    [
        (AgentState.None, AgentTrigger.Spawn, AgentState.Walking, AgentOutcome.None),                              // [*] --> Walking
        (AgentState.Walking, AgentTrigger.PassByDecided, AgentState.Leaving, AgentOutcome.PassedBy),              // Walking --> Leaving : PassBy_decided_at_spawn
        (AgentState.Walking, AgentTrigger.ReachDoor, AgentState.AtDoor, AgentOutcome.None),                       // Walking --> AtDoor : ReachDoor_of_chosen_shop
        (AgentState.AtDoor, AgentTrigger.JoinedQueue, AgentState.QueuedOrder, AgentOutcome.None),                 // AtDoor --> QueuedOrder : JoinedQueue (co ghe / mang di)
        (AgentState.AtDoor, AgentTrigger.ConvertTakeaway, AgentState.QueuedOrder, AgentOutcome.None),             // AtDoor --> QueuedOrder : NoSeat_ConvertTakeaway (kappa_conv, Eco 18.9.2)
        (AgentState.AtDoor, AgentTrigger.NoSeat, AgentState.WaitingSeat, AgentOutcome.None),                      // AtDoor --> WaitingSeat : NoSeat_DineIn (ghe giu TRUOC hang, Eco 18.9.2)
        (AgentState.AtDoor, AgentTrigger.BalkedAtDoorReSearch, AgentState.Walking, AgentOutcome.None),            // AtDoor --> Walking : BalkedAtDoor_ReSearch_once
        (AgentState.AtDoor, AgentTrigger.BalkedAtDoorGiveUp, AgentState.Leaving, AgentOutcome.BalkedAtDoor),      // AtDoor --> Leaving : BalkedAtDoor_GiveUp
        (AgentState.WaitingSeat, AgentTrigger.SeatFree, AgentState.QueuedOrder, AgentOutcome.None),               // WaitingSeat --> QueuedOrder : SeatFree
        (AgentState.WaitingSeat, AgentTrigger.SeatPatienceExpired, AgentState.Leaving, AgentOutcome.BalkedInQueue), // WaitingSeat --> Leaving : BalkedInQueue_NoSeat (het kien nhan)
        (AgentState.QueuedOrder, AgentTrigger.CashierFree, AgentState.Ordering, AgentOutcome.None),               // QueuedOrder --> Ordering : CashierFree
        (AgentState.QueuedOrder, AgentTrigger.BalkedInQueue, AgentState.Leaving, AgentOutcome.BalkedInQueue),     // QueuedOrder --> Leaving : BalkedInQueue_Patience
        (AgentState.Ordering, AgentTrigger.OrderPlaced, AgentState.WaitingPrep, AgentOutcome.None),               // Ordering --> WaitingPrep : OrderPlaced (= PrepStarted)
        (AgentState.Ordering, AgentTrigger.BalkedInQueue, AgentState.Leaving, AgentOutcome.BalkedInQueue),        // Ordering --> Leaving : BalkedInQueue_Patience (het kien nhan o quay)
        (AgentState.Ordering, AgentTrigger.OutOfStock, AgentState.Leaving, AgentOutcome.BalkedInQueue),           // Ordering --> Leaving : BalkedInQueue_OutOfStock
        (AgentState.WaitingPrep, AgentTrigger.BalkedInQueue, AgentState.Leaving, AgentOutcome.BalkedInQueue),    // WaitingPrep --> Leaving : BalkedInQueue_Patience_before_PrepStarted (v0.11.5, bo cuc Split: ve con cho bep)
        (AgentState.WaitingPrep, AgentTrigger.ServedAtPickup, AgentState.Paying, AgentOutcome.None),              // WaitingPrep --> Paying : Served_AtPickup_formats
        (AgentState.WaitingPrep, AgentTrigger.ServedAfterDwell, AgentState.Seated, AgentOutcome.None),           // WaitingPrep --> Seated : Served_AfterDwell_formats
        (AgentState.WaitingPrep, AgentTrigger.AbandonedWaiting, AgentState.Leaving, AgentOutcome.AbandonedWaiting), // WaitingPrep --> Leaving : AbandonedWaiting (sau PrepStarted, L1)
        (AgentState.Seated, AgentTrigger.DwellDoneAfterDwell, AgentState.Paying, AgentOutcome.None),              // Seated --> Paying : DwellDone_AfterDwell_formats
        (AgentState.Seated, AgentTrigger.DwellDoneAtPickup, AgentState.Leaving, AgentOutcome.Completed),          // Seated --> Leaving : DwellDone_AtPickup_formats
        (AgentState.Paying, AgentTrigger.PaymentCompleted, AgentState.Leaving, AgentOutcome.Completed),           // Paying --> Leaving : PaymentCompleted
        (AgentState.Paying, AgentTrigger.PaymentFailedExit, AgentState.Leaving, AgentOutcome.PaymentFailedExit),  // Paying --> Leaving : PaymentFailedExit
        (AgentState.Paying, AgentTrigger.PaymentCompletedSit, AgentState.Seated, AgentOutcome.None),             // Paying --> Seated : AtPickup dine-in tra roi ngoi (sua so do v0.11.4)
        (AgentState.Leaving, AgentTrigger.Despawn, AgentState.Retired, AgentOutcome.None),                        // Leaving --> [*] : Despawned
    ];

    [Fact]
    public void Exhaustive_EveryStateTimesTrigger_MatchesIndependentTable()
    {
        var states = Enum.GetValues<AgentState>();
        var triggers = Enum.GetValues<AgentTrigger>();
        Assert.Equal(11, states.Length);   // None + 10 trang thai Sec 20.2
        Assert.Equal(23, triggers.Length);

        int valid = 0, invalid = 0;
        foreach (var s in states)
            foreach (var t in triggers)
            {
                var edge = Expected.Where(e => e.From == s && e.Trigger == t).ToArray();
                Assert.True(edge.Length <= 1, $"bang ky vong co 2 canh cho ({s},{t})");
                bool ok = AgentTransitions.TryApply(s, t, out var next, out var outcome);
                if (edge.Length == 1)
                {
                    Assert.True(ok, $"({s},{t}) phai hop le");
                    Assert.Equal(edge[0].To, next);
                    Assert.Equal(edge[0].Outcome, outcome);
                    Assert.Equal(edge[0].To, AgentTransitions.Apply(s, t, out _));
                    valid++;
                }
                else
                {
                    Assert.False(ok, $"({s},{t}) phai KHONG hop le");
                    Assert.Equal(s, next);                      // khong doi state
                    Assert.Equal(AgentOutcome.None, outcome);
                    Assert.Throws<InvalidOperationException>(() => AgentTransitions.Apply(s, t, out _));
                    invalid++;
                }
            }
        Assert.Equal(Expected.Length, valid);
        Assert.Equal(11 * 23, valid + invalid);   // 253 cap, khong cap nao bi bo sot
        Assert.Equal(Expected.Length, AgentTransitions.EdgeCount);
        Assert.Equal(25, Expected.Length);        // so do Sec 20.2 v0.11.5 (VS1.5: them WaitingPrep->Leaving BalkedInQueue cho bo cuc Split; Eco 18.9: ghe giu truoc hang; Ordering->Leaving khi het kien nhan; Paying->Seated)
    }

    [Fact]
    public void EveryTrigger_IsUsedByAtLeastOneEdge_AndEveryStateIsInvolved()
    {
        foreach (var t in Enum.GetValues<AgentTrigger>()) Assert.Contains(Expected, e => e.Trigger == t);
        foreach (var s in Enum.GetValues<AgentState>())
            Assert.Contains(Expected, e => e.From == s || e.To == s);
    }

    [Fact]
    public void OutcomeIsAssignedExactlyOnTheEdgesIntoLeaving_AndRetiredHasNoExit()
    {
        foreach (var e in Expected)
        {
            if (e.To == AgentState.Leaving) Assert.NotEqual(AgentOutcome.None, e.Outcome);
            else Assert.Equal(AgentOutcome.None, e.Outcome);
        }
        Assert.DoesNotContain(Expected, e => e.From == AgentState.Retired);
    }

    [Fact]
    public void NoTrapState_EveryStateReachesRetired_BR056()
    {
        foreach (var start in Enum.GetValues<AgentState>().Where(s => s != AgentState.Retired))
        {
            var seen = new HashSet<AgentState> { start };
            var frontier = new Queue<AgentState>([start]);
            bool reached = false;
            while (frontier.Count > 0 && !reached)
            {
                var cur = frontier.Dequeue();
                foreach (var t in Enum.GetValues<AgentTrigger>())
                    if (AgentTransitions.TryApply(cur, t, out var nx, out _) && seen.Add(nx))
                    {
                        if (nx == AgentState.Retired) reached = true;
                        frontier.Enqueue(nx);
                    }
            }
            Assert.True(reached, $"state {start} la bay (khong toi duoc Retired)");
        }
    }

    [Fact]
    public void RandomWalks_FromNone_EndAtRetired_WithExactlyOneOutcome()
    {
        // Moi hanh trinh ngau nhien theo canh hop le: dung 1 lan vao Leaving (=> dung 1 outcome, BR-056). Gioi han 60 buoc (Seated<->Paying khong lap vo han: moi canh
        // lap can AfterDwell/AtPickup khac nhau, nhung bo nhiem de test khong treo).
        ulong rng = 0x1234_5678_9ABC_DEF0UL;
        var triggers = Enum.GetValues<AgentTrigger>();
        int finished = 0;
        for (int walk = 0; walk < 2000; walk++)
        {
            var state = AgentState.None;
            int outcomes = 0;
            for (int step = 0; step < 60 && state != AgentState.Retired; step++)
            {
                var candidates = triggers.Where(t => AgentTransitions.TryApply(state, t, out _, out _)).ToArray();
                Assert.NotEmpty(candidates);
                var t = candidates[(int)(Next(ref rng) % (ulong)candidates.Length)];
                AgentTransitions.TryApply(state, t, out var next, out var outcome);
                if (outcome != AgentOutcome.None) outcomes++;
                state = next;
            }
            if (state == AgentState.Retired)
            {
                Assert.Equal(1, outcomes);
                finished++;
            }
        }
        Assert.True(finished > 1900, $"qua it hanh trinh ket thuc trong 60 buoc: {finished}");
    }

    private static ulong Next(ref ulong s)
    {
        s = unchecked(s * 6364136223846793005UL + 1442695040888963407UL);
        return s >> 33;
    }

    [Fact]
    public void WireCodes_AreFrozen()
    {
        Assert.Equal(new byte[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 }, Enum.GetValues<AgentState>().Select(s => (byte)s).ToArray());
        Assert.Equal(new byte[] { 0, 1, 2, 3, 4, 5, 6 }, Enum.GetValues<AgentOutcome>().Select(s => (byte)s).ToArray());
        Assert.Equal(1, (int)AgentState.Walking);
        Assert.Equal(7, (int)AgentState.Seated);
        Assert.Equal(10, (int)AgentState.Retired);
    }
}
