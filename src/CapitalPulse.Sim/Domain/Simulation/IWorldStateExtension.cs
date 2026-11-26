using CapitalPulse.Sim.Domain.Primitives;

namespace CapitalPulse.Sim.Domain.Simulation;

/// <summary>
/// Diem mo rong cua <see cref="WorldState"/> cho "su that Sim" do 1 bounded context rieng so huu (VS1.3: <c>StreetState</c> cua Street &amp; Pedestrians). Domain.Simulation CHI biet
/// interface nay, KHONG biet <c>Domain.Street</c> (go phu thuoc vong Simulation&lt;-&gt;Street, gap #9 cua QA VS1.3): state mo rong tu bam minh vao <c>StateHash</c> theo thu tu co dinh
/// (quy tac Sec 20.3 v0.11.2). Doi tuong do <c>SimulationKernel</c> so huu va chi cai vao state trong luc pipeline chay + tinh hash.
/// </summary>
public interface IWorldStateExtension
{
    void HashInto(ref Fnv1a64 h);
}
