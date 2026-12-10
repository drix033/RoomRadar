using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Room_Radar_App.Models;

namespace Room_Radar_App.Controllers;

public class StudentController : Controller
{
    [HttpGet]
    public IActionResult Index(string? room = null, string? filter = null, string? day = null)
    {
        string? facultyName = null;
        if (Request.Cookies.TryGetValue(AuthController.StaffSessionCookie, out var raw) &&
            !string.IsNullOrWhiteSpace(raw))
        {
            try
            {
                var staff = JsonSerializer.Deserialize<AuthController.StaffSessionInfo>(raw);
                if (staff is not null && string.Equals(staff.Role, "professor", StringComparison.OrdinalIgnoreCase))
                {
                    facultyName = staff.DisplayName;
                }
            }
            catch
            {
            }
        }

        var model = PlaceholderFloorData.BuildStudentFloorMap(room, filter, day, facultyName);
        return View(model);
    }
}
