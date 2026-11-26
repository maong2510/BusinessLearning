namespace CapitalPulse.Sim.Domain.Simulation;

/// <summary>
/// Ten cac stream RNG co trang thai (04_technical_architecture_spec.md Sec 3.4.1 + Sec 20.2). Gia tri
/// so la HOP DONG (seed stream = <c>SplitMix64.Derive(worldSeed, (ulong)stream)</c>): CHI duoc THEM O CUOI,
/// KHONG doi so/xoa -- neu khong golden-master cu vo. <see cref="StreetSpawn"/> = 12 duoc them o VS1.1 (Sec 20.2).
/// </summary>
public enum RngStream : byte
{
    CustomerArrival = 0,
    CustomerPersona = 1,
    CustomerChoice = 2,
    ReviewSentiment = 3,
    EquipmentFailure = 4,
    InventorySpoilage = 5,
    StaffBehaviour = 6,
    Weather = 7,
    EventDirector = 8,
    SupplierBehaviour = 9,
    CompetitorAI = 10,
    /// <summary>CHI dung trong sandbox tren BAN COPY cua state, khong bao gio advance stream cua sim chinh (Sec 3.4.1).</summary>
    WhatIfSandbox = 11,
    /// <summary>[VS1.1, Sec 20.2] So khach (intent) sinh moi tick o che do S (Poisson) cua Street.</summary>
    StreetSpawn = 12,
}
