using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using RoomRadar.Services;

namespace Room_Radar_App.Controllers;

public class StudentController : Controller
{
    private readonly RoomAvailabilityService _availability;

    public StudentController(RoomAvailabilityService availability)
    {
        _availability = availability;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? room = null, string? filter = null, string? day = null, CancellationToken cancellationToken = default)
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

        try
        {
            var model = await _availability.GetFloorMapAsync(room, filter, day, facultyName, cancellationToken);
            return View(model);
        }
        catch (Exception ex) when (ex is System.Data.Common.DbException || ex.GetBaseException() is System.Data.Common.DbException)
        {
            return View("Unavailable");
        }
    }
}
