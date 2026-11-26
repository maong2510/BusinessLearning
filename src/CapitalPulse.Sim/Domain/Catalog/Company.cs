namespace CapitalPulse.Sim.Domain.Catalog;

/// <summary>
/// Phien ban toi gian cua COMPANY (04_technical_architecture_spec.md Sec 17.1 ERD) -- CHI du cac
/// truong can cho lop tong quat hoa BusinessModel/Offering/CostComponent/CapacityUnit va cho
/// FnbFormat (Sec 18.1). KHONG phai toan bo Data Dictionary COMPANY (Senior BA so huu, chua code o
/// lan nay -- xem src/README.md).
///
/// [DDD, Sec 19 DEC-092] Company la AGGREGATE ROOT cua bounded context "Company Operations" --
/// Offering/CostComponent/CapacityUnit/FnbFormatAssignment deu truy cap qua Company (truc tiep hoac
/// qua CompanyId), khong co entity nao trong nhom nay duoc thao tac doc lap ngoai bien gioi
/// aggregate nay.
/// </summary>
public sealed class Company
{
    public int CompanyId { get; }

    /// <summary>GAN COO VINH VIEN luc thanh lap (DEC-070) -- khong co setter, khong doi sau khoi tao.</summary>
    public BusinessModel BusinessModel { get; }

    public Company(int companyId, BusinessModel businessModel)
    {
        CompanyId = companyId;
        BusinessModel = businessModel;
    }

    public EconomicProfileType EconomicProfileType => BusinessModelMeta.EconomicProfileTypeOf(BusinessModel);
}
