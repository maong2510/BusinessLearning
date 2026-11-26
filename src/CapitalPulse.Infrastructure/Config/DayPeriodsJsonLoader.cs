using System.Text.Json;
using System.Text.Json.Serialization;
using CapitalPulse.Sim.Domain.Time;

namespace CapitalPulse.Sim.Infrastructure.Config;

/// <summary>Cau hinh dong ho ngay-dem da nap. <see cref="Policy"/> la phan DUY NHAT di vao Sim Core va <c>rulesetVersion</c>;
/// <see cref="TransitionHalfWindowMinutes"/> la tham so TRINH DIEN cua client (cua so chuyen buoi, Sec 20.4A muc 5) -- KHONG vao Sim/hash.</summary>
public sealed record DayPeriodsConfig(DayPeriodPolicy Policy, int TransitionHalfWindowMinutes);

public sealed class ClockConfigException(IReadOnlyList<string> errors)
    : Exception("Cau hinh dong ho khong hop le: " + string.Join(" | ", errors))
{
    public IReadOnlyList<string> Errors { get; } = errors;
}

/// <summary>
/// Bo nap <c>config/clock/day_periods.json</c> (04 Sec 20.4A muc 1, VS1.2): <c>{ "schemaVersion": 1, "startMinutes": [4 so], "transitionHalfWindowMinutes": n }</c>.
/// Mien <c>startMinutes</c> do <see cref="DayPeriodPolicy"/> (Domain) kiem tra (V-18-6: tang ngat, moi moc lech &lt;= 60 phut so mac dinh). Moi loi -&gt; <see cref="ClockConfigException"/>.
/// <c>transitionHalfWindowMinutes</c> mac dinh 30 la [GIA DINH -- Designer chot], chi can &gt;= 0; day KHONG phai tham so Sim.
/// </summary>
public static class DayPeriodsJsonLoader
{
    private sealed class Dto
    {
        public int? SchemaVersion { get; init; }
        public List<int>? StartMinutes { get; init; }
        public int? TransitionHalfWindowMinutes { get; init; }
    }

    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        AllowDuplicateProperties = false,
        NumberHandling = JsonNumberHandling.Strict,
        MaxDepth = 8,
    };

    public static DayPeriodsConfig LoadFromFile(string path)
    {
        ArgumentException.ThrowIfNullOrEmpty(path);
        try { return LoadFromJson(File.ReadAllText(path)); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new ClockConfigException([$"khong doc duoc file '{path}': {ex.Message}"]);
        }
    }

    public static DayPeriodsConfig LoadFromJson(string json)
    {
        ArgumentNullException.ThrowIfNull(json);
        Dto? dto;
        try { dto = JsonSerializer.Deserialize<Dto>(json, Options); }
        catch (Exception ex) when (ex is JsonException or NotSupportedException or InvalidOperationException)
        {
            throw new ClockConfigException([$"JSON khong hop le: {ex.Message}"]);
        }
        if (dto is null) throw new ClockConfigException(["JSON la 'null' / rong."]);

        var errors = new List<string>();
        if (dto.SchemaVersion != 1) errors.Add($"schemaVersion phai = 1 (dang {(dto.SchemaVersion?.ToString() ?? "thieu")}).");
        if (dto.StartMinutes is null) errors.Add("startMinutes: thieu.");
        if (dto.TransitionHalfWindowMinutes is null) errors.Add("transitionHalfWindowMinutes: thieu.");
        else if (dto.TransitionHalfWindowMinutes < 0) errors.Add($"transitionHalfWindowMinutes={dto.TransitionHalfWindowMinutes} khong duoc am.");

        DayPeriodPolicy? policy = null;
        if (dto.StartMinutes != null)
        {
            try { policy = new DayPeriodPolicy(dto.StartMinutes.ToArray()); }
            catch (ArgumentException ex) { errors.Add($"startMinutes: {ex.Message}"); }
        }
        if (errors.Count > 0) throw new ClockConfigException(errors);
        return new DayPeriodsConfig(policy!, dto.TransitionHalfWindowMinutes!.Value);
    }
}
