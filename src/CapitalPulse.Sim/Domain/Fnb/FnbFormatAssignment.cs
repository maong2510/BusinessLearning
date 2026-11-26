using CapitalPulse.Sim.Domain.Catalog;

namespace CapitalPulse.Sim.Domain.Fnb;

/// <summary>
/// Bang con 1-1 gan FnbFormat vao Company (Sec 18.1 FNB_FORMAT_ASSIGNMENT) -- CHI ap dung khi
/// Company.BusinessModel == FnB (DEC-080). Immutable sau khi tao: khong co setter, moi truong gan
/// qua constructor va khong doi duoc sau do (DEC-080 "chon 1 lan luc thanh lap, khong doi sau thanh
/// lap"). Day la ly do kieu nay la readonly record, khong phai class co the mutate.
/// </summary>
public sealed record FnbFormatAssignment
{
    public int CompanyId { get; }
    public FnbFormat Format { get; }

    /// <summary>= founded_tick cua company, khong doi sau do (Sec 18.1).</summary>
    public long AssignedTick { get; }

    public FnbFormatAssignment(Company company, FnbFormat format, long assignedTick)
    {
        if (company.BusinessModel != BusinessModel.FnB)
        {
            throw new InvalidOperationException(
                $"FnbFormatAssignment chi hop le cho Company.BusinessModel = FnB (DEC-080). " +
                $"Company {company.CompanyId} co BusinessModel = {company.BusinessModel}.");
        }

        CompanyId = company.CompanyId;
        Format = format;
        AssignedTick = assignedTick;
    }

    public FnbFormatProfile Profile => FnbFormatProfile.Of(Format);
}
