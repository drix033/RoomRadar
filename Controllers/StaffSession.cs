using System.Text.Json;

namespace Room_Radar_App.Controllers;

internal static class StaffSession
{
    public static readonly TimeSpan MaxLength = TimeSpan.FromHours(6);

    public static AuthController.StaffSessionInfo? Read(HttpRequest request)
    {
        if (!request.Cookies.TryGetValue(AuthController.StaffSessionCookie, out var raw) || string.IsNullOrWhiteSpace(raw)) return null;
        try
        {
            var staff = JsonSerializer.Deserialize<AuthController.StaffSessionInfo>(raw);
            if (staff is null || staff.StartedAtUtc.Add(MaxLength) <= DateTimeOffset.UtcNow) return null;
            return staff;
        }
        catch (JsonException) { return null; }
    }

    public static bool HasRole(HttpRequest request, params string[] roles)
    {
        var staff = Read(request);
        if (staff is null) return false;
        if (roles.Contains(staff.Role, StringComparer.OrdinalIgnoreCase)) return true;
        return string.Equals(staff.Role, "systemadmin", StringComparison.OrdinalIgnoreCase)
            && roles.Contains("utility", StringComparer.OrdinalIgnoreCase);
    }

    public static string HomeFor(string role) => role.ToLowerInvariant() switch
    {
        "systemadmin" or "utility" => "/Utility/Dashboard",
        "beadle" => "/Beadle/Dashboard",
        _ => "/Instructor/Dashboard"
    };

    public static string BadgeFor(string role) => role.ToLowerInvariant() switch
    {
        "systemadmin" => "SYSTEM ADMINISTRATOR",
        "utility" => "UTILITY",
        "beadle" => "BEADLE",
        _ => "PROFESSOR"
    };
}
