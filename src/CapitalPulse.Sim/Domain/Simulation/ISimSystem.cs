namespace CapitalPulse.Sim.Domain.Simulation;

/// <summary>
/// Hop dong cua 1 system trong pipeline co dinh (04_technical_architecture_spec.md Sec 3.2/3.3).
/// Moi implementation PHAI deterministic, PHAI khong async/I/O/doc thoi gian thuc (Sec 3.2 "Bon
/// luat tuyet doi cua vong lap tick") -- day la DOMAIN logic thuan, KHONG phai Application: no chi
/// bien doi WorldState theo 1 quy tac nghiep vu co dinh, khong tu quyet dinh "khi nao" duoc goi
/// (quyet dinh "khi nao" + "theo thu tu nao" la trach nhiem cua SimulationKernel o Application).
/// </summary>
public interface ISimSystem
{
    void Execute(ref WorldState state, in TickContext ctx);
}
