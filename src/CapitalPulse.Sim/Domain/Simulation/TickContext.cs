namespace CapitalPulse.Sim.Domain.Simulation;

/// <summary>
/// Du lieu toi thieu cua 1 tick, tinh THUAN tu so tick ke tiep (04_technical_architecture_spec.md
/// Sec 3.2) -- CHUA co RngStreams/CommandQueue/EventBuffer nhu ban day du cua spec (xem
/// src/README.md "Chua code"). Them truong sau nay KHONG duoc pha vo tinh "thuan, khong doc thoi
/// gian thuc" cua kieu nay.
/// </summary>
public readonly record struct TickContext(long Tick, int TickOfDay, long DayIndex);
