using System.Diagnostics;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Room_Radar_App.Models;

namespace Room_Radar_App.Controllers;

public class HomeController : Controller
{
    [HttpGet]
    public IActionResult Index(string? room = null, string? filter = null, string? day = null)
    {
        var facultyName = GetLoggedInFacultyName();
        var model = PlaceholderFloorData.BuildStudentFloorMap(room, filter, day, facultyName);
        return View(model);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    private string? GetLoggedInFacultyName()
    {
        if (!Request.Cookies.TryGetValue(AuthController.StaffSessionCookie, out var raw) ||
            string.IsNullOrWhiteSpace(raw))
        {
            return null;
        }

        try
        {
            var staff = JsonSerializer.Deserialize<AuthController.StaffSessionInfo>(raw);
            return staff is not null && string.Equals(staff.Role, "professor", StringComparison.OrdinalIgnoreCase)
                ? staff.DisplayName
                : null;
        }
        catch
        {
            return null;
        }
    }
}
