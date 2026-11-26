namespace CapitalPulse.Sim.Domain.Primitives;

/// <summary>Nguon so ngau nhien deu 32-bit (generic struct de JIT inline, khong cap phat). Cai dat boi
/// adapter quanh RngStreams hoac CounterRng; dung cho PoissonInt/quantile.</summary>
public interface IUniformU32
{
    uint NextU32();
}
