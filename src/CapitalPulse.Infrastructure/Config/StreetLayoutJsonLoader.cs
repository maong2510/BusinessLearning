using System.Text.Json;
using System.Text.Json.Serialization;
using CapitalPulse.Sim.Domain.Fnb;
using CapitalPulse.Sim.Domain.Street;

namespace CapitalPulse.Sim.Infrastructure.Config;

/// <summary>
/// Bo nap layout pho tu JSON (04_technical_architecture_spec.md Sec 20.11, VS1.2) -- tang Infrastructure (Dependency Rule 4 lop):
/// DOC JSON (<c>System.Text.Json</c>, khong goi them thu vien) -&gt; ban nhap Domain (<see cref="StreetLayoutDraft"/>) -&gt;
/// <see cref="StreetLayout.Create"/> (Domain thuan, khong I/O, toan bo kiem tra). Loader KHONG chua luat nghiep vu.
///
/// <para><b>Chat che cau truc:</b> truong la/khong khop (<c>UnmappedMemberHandling.Disallow</c>), khoa trung (<c>AllowDuplicateProperties=false</c>),
/// dau phay thua, comment, kieu sai (so dang chuoi...) deu bi tu choi. MOI loi (cu phap hay ngu nghia) deu ra <see cref="StreetLayoutValidationException"/>
/// kem thong bao ro -- khong ngoai le nao khac thoat ra (co fuzz test 1.000 file).</para>
/// <para><b>layoutHash</b> (<see cref="StreetLayout.LayoutHash"/>) tinh tu JSON CHUAN TAC cua layout da nap nen khong phu thuoc CRLF/LF,
/// khoang trang, thu tu khoa hay thu tu phan tu mang thuc the.</para>
/// </summary>
public static class StreetLayoutJsonLoader
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        AllowDuplicateProperties = false,
        AllowTrailingCommas = false,
        ReadCommentHandling = JsonCommentHandling.Disallow,
        NumberHandling = JsonNumberHandling.Strict,
        PropertyNameCaseInsensitive = false,
        MaxDepth = 32,
    };

    /// <summary>Quy tac mac dinh cua VS1/VS2: tran Sim 128; <c>fnbFormat</c> hop le = ten cua <see cref="FnbFormat"/>.</summary>
    public static StreetLayoutRules RulesForVs1()
        => StreetLayoutRules.ForVs1(Enum.GetNames<FnbFormat>());

    public static StreetLayout LoadFromFile(string path, StreetLayoutRules? rules = null)
    {
        ArgumentException.ThrowIfNullOrEmpty(path);
        string json;
        try { json = File.ReadAllText(path); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new StreetLayoutValidationException([$"khong doc duoc file '{path}': {ex.Message}"]);
        }
        return LoadFromJson(json, rules);
    }

    public static StreetLayout LoadFromJson(string json, StreetLayoutRules? rules = null)
    {
        ArgumentNullException.ThrowIfNull(json);
        StreetLayoutDraft? draft;
        try
        {
            draft = JsonSerializer.Deserialize<StreetLayoutDraft>(json, Options);
        }
        catch (JsonException ex)
        {
            throw new StreetLayoutValidationException([$"JSON khong hop le: {ex.Message}"]);
        }
        catch (NotSupportedException ex)
        {
            throw new StreetLayoutValidationException([$"JSON khong hop le (kieu khong ho tro): {ex.Message}"]);
        }
        catch (InvalidOperationException ex)
        {
            throw new StreetLayoutValidationException([$"JSON khong hop le: {ex.Message}"]);
        }
        if (draft is null) throw new StreetLayoutValidationException(["JSON la 'null' / rong."]);
        return StreetLayout.Create(draft, rules ?? RulesForVs1());
    }
}
