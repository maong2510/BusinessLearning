using CapitalPulse.Sim.Domain.Catalog;

namespace CapitalPulse.Sim.Domain.Economics;

/// <summary>
/// Strategy pattern theo DEC-072 / 04_technical_architecture_spec.md Sec 17.2: moi BusinessModel
/// map toi dung 1 implementation, KpiEngineSystem (M-20, chua code o lan nay) se delegate cho
/// dung calculator theo <see cref="EconomicProfileType"/> cua company.
///
/// [GIA DINH pham vi] Chu ky dau day du cua spec la
/// <c>KpiSnapshot Compute(CompanyLedgerView ledger, PeriodBoundary period)</c> -- KHONG code o lan
/// nay vi CompanyLedgerView/PeriodBoundary/KpiSnapshot (Sec 5.4, 6) thuoc LedgerSystem/KpiEngineSystem,
/// chua co dac ta du lieu on dinh duoc ban giao trong task nay. Interface duoi day la BAN TOI GIAN,
/// chi bam sat dung pham vi "tinh CM theo OrderChannel" theo 01_economic_model_spec.md Sec 17.2 --
/// se mo rong them phuong thuc Compute(ledger, period) day du khi LedgerSystem duoc code (xem
/// src/README.md "Chua code").
///
/// [Clean Architecture, Sec 19 DEC-091] Day la mot DOMAIN SERVICE interface (khong phai Application
/// use-case): no khong dieu phoi repository/infra nao, chi dinh nghia mot phep tinh thuan tren Value
/// Object cua Domain -- vi vay nam trong Domain/Economics, khong phai Application.
/// </summary>
public interface IEconomicProfileCalculator
{
    EconomicProfileType ProfileType { get; }
}
