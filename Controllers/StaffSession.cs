using System.Text.Json;

namespace Room_Radar_App.Controllers;

internal static class StaffSession
{
    public static AuthController.StaffSessionInfo? Read(HttpRequest request)
    {
        if (!request.Cookies.TryGetValue(AuthController.StaffSessionCookie, out var raw) || string.IsNullOrWhiteSpace(raw)) return null;
        try { return JsonSerializer.Deserialize<AuthController.StaffSessionInfo>(raw); }
        catch (JsonException) { return null; }
    }

    public static bool HasRole(HttpRequest request, params string[] roles)
    {
        var staff = Read(request);
        return staff is not null && roles.Contains(staff.Role, StringComparer.OrdinalIgnoreCase);
    }
}
