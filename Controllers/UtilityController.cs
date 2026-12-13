using Microsoft.AspNetCore.Mvc;
using Room_Radar_App.Models;
using Room_Radar_App.Models.ViewModels;

namespace Room_Radar_App.Controllers;

public sealed class UtilityController : Controller
{
    private static readonly object AuditLock = new();
    private static readonly List<string> Audit = new();
    private static readonly List<string> FacultyInvites = new();

    [HttpGet]
    public IActionResult Dashboard(string? tab = null, string? room = null, string? filter = null, string? day = null)
    {
        if (!StaffSession.HasRole(Request, "utility")) return RedirectToAction("Login", "Auth");
        var staff = StaffSession.Read(Request)!;
        var floor = PlaceholderFloorData.BuildInstructorDashboard(staff.DisplayName, "schedules", filter, room, null, null);
        return View(new UtilityViewModels
        {
            ActiveTab = NormalizeTab(tab),
            FloorMap = PlaceholderFloorData.BuildStudentFloorMap(room, filter, day ?? "Fri", staff.DisplayName),
            Rooms = PlaceholderFloorData.GetUtilityRooms(),
            FinalApprovals = PlaceholderFloorData.GetFinalApprovalRequests(),
            Schedules = floor.FloorSchedules,
            FacultyInvites = FacultyInvites.ToArray(),
            AuditLogs = Audit.ToArray(),
            RoomCodes = PlaceholderFloorData.RoomCodes,
            TimeOptions = PlaceholderFloorData.GetThirtyMinuteTimeOptions()
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult SetRoomStatus(UtilityRoomActionViewModel input)
    {
        if (!StaffSession.HasRole(Request, "utility")) return RedirectToAction("Login", "Auth");
        var result = ModelState.IsValid
            ? PlaceholderFloorData.TrySetRoomMaintenance(input.Room, input.Status, input.Reason)
            : (false, "A reason and valid room action are required.");
        RecordAudit(result.Item2);
        TempData[result.Item1 ? "Success" : "Error"] = result.Item2;
        return RedirectToAction(nameof(Dashboard), new { tab = "rooms" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult FinalizeRequest(string requestId, bool approve)
    {
        if (!StaffSession.HasRole(Request, "utility")) return RedirectToAction("Login", "Auth");
        var result = PlaceholderFloorData.TryFinalizeRequest(requestId, approve);
        RecordAudit(result.Message);
        TempData[result.Ok ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Dashboard), new { tab = "approvals" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult AddSchedule(InstructorAddScheduleForm form)
    {
        if (!StaffSession.HasRole(Request, "utility")) return RedirectToAction("Login", "Auth");
        var result = ModelState.IsValid ? PlaceholderFloorData.TryAddSchedule(form) : (false, "Complete all required schedule fields.");
        RecordAudit(result.Item2);
        TempData[result.Item1 ? "Success" : "Error"] = result.Item2;
        return RedirectToAction(nameof(Dashboard), new { tab = "schedules" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult InviteFaculty(UtilityFacultyInviteViewModel input)
    {
        if (!StaffSession.HasRole(Request, "utility")) return RedirectToAction("Login", "Auth");
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Enter a valid faculty email.";
            return RedirectToAction(nameof(Dashboard), new { tab = "faculty" });
        }
        var display = input.FacultyEmail.Split('@')[0].Replace('.', ' ');
        var result = PlaceholderFloorData.TryInviteFaculty(input.FacultyEmail, display);
        if (result.Ok)
        {
            var token = InvitationRegistry.Create(input.FacultyEmail, "professor", display);
            FacultyInvites.Insert(0, Url.Action("Invite", "Auth", new { token }, Request.Scheme) ?? $"Invitation token {token}");
        }
        RecordAudit(result.Message);
        TempData[result.Ok ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Dashboard), new { tab = "faculty" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Route("Utility/ResetSemester")]
    public IActionResult ResetSemester()
    {
        if (!StaffSession.HasRole(Request, "utility")) return RedirectToAction("Login", "Auth");
        PlaceholderFloorData.ResetSemester();
        RecordAudit("Semester data reset by " + StaffSession.Read(Request)!.DisplayName);
        TempData["Success"] = "Semester schedules and requests have been reset.";
        return RedirectToAction(nameof(Dashboard), new { tab = "audit" });
    }

    private void RecordAudit(string action)
    {
        lock (AuditLock)
        {
            Audit.Insert(0, $"{DateTimeOffset.Now:yyyy-MM-dd HH:mm} · {StaffSession.Read(Request)?.DisplayName}: {action}");
            if (Audit.Count > 100) Audit.RemoveAt(Audit.Count - 1);
        }
    }

    private static string NormalizeTab(string? tab) => tab?.ToLowerInvariant() switch
    {
        "approvals" or "schedules" or "faculty" or "audit" => tab.ToLowerInvariant(),
        _ => "rooms"
    };
}
