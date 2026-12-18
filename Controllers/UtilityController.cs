using Microsoft.AspNetCore.Mvc;
using Room_Radar_App.Models;
using Room_Radar_App.Models.ViewModels;
using RoomRadar.Services;

namespace Room_Radar_App.Controllers;

public sealed class UtilityController : Controller
{
    private readonly CampusDatabase _campus;
    private readonly AccountService _accounts;
    private readonly RoomAvailabilityService _availability;
    private readonly IEmailSender _mail;
    private static readonly object AuditLock = new();
    private static readonly List<string> Audit = new();

    public UtilityController(CampusDatabase campus, AccountService accounts, RoomAvailabilityService availability, IEmailSender mail)
    {
        _campus = campus;
        _accounts = accounts;
        _availability = availability;
        _mail = mail;
    }

    [HttpGet]
    public async Task<IActionResult> Dashboard(string? tab = null, string? room = null, string? filter = null, string? day = null, string? scheduleId = null, string? editId = null, CancellationToken cancellationToken = default)
    {
        if (!StaffSession.HasRole(Request, "utility")) return RedirectToAction("Login", "Auth");
        var staff = StaffSession.Read(Request)!;
        var selectedDay = PlaceholderFloorData.SelectedDay(day);
        var floor = PlaceholderFloorData.BuildInstructorDashboard(staff.DisplayName, "schedules", filter, room, null, null);
        var classes = await _campus.SlotsForDayAsync(selectedDay.Day, staff.DisplayName, cancellationToken);
        floor.FloorSchedules = PlaceholderFloorData.WithDayClasses(floor.FloorSchedules, classes, selectedDay.Day);
        var selectedSchedule = floor.FloorSchedules.FirstOrDefault(slot => slot.Id == scheduleId);
        var editingSchedule = selectedSchedule is not null
            && string.Equals(selectedSchedule.Id, editId, StringComparison.Ordinal)
            && selectedSchedule.Id.StartsWith("sql-", StringComparison.Ordinal)
            && !selectedSchedule.IsPending;
        var history = await _campus.HistoryAsync(null, cancellationToken);
        var activeTab = NormalizeTab(tab);
        var isUtility = string.Equals(staff.Role, "utility", StringComparison.OrdinalIgnoreCase);
        if (activeTab == "approvals" && !isUtility) activeTab = "rooms";
        return View(new UtilityViewModels
        {
            ActiveTab = activeTab,
            FloorMap = await _availability.GetFloorMapAsync(room, filter, selectedDay.Short, staff.DisplayName, cancellationToken),
            Rooms = PlaceholderFloorData.GetUtilityRooms(),
            FinalApprovals = PlaceholderFloorData.GetFinalApprovalRequests(),
            Schedules = floor.FloorSchedules,
            SelectedSchedule = selectedSchedule,
            EditingScheduleId = editingSchedule ? editId : null,
            CanInviteUtility = string.Equals(staff.Role, "systemadmin", StringComparison.OrdinalIgnoreCase),
            CanInviteProfessors = string.Equals(staff.Role, "utility", StringComparison.OrdinalIgnoreCase),
            SentInvitations = InvitationWorkflow.RowsFor(staff.Email),
            Beadles = PlaceholderFloorData.ListBeadles(),
            AuditLogs = history.Concat(Audit).ToArray(),
            RoomCodes = PlaceholderFloorData.RoomCodes,
            TimeOptions = PlaceholderFloorData.GetThirtyMinuteTimeOptions()
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SetRoomStatus(UtilityRoomActionViewModel input, CancellationToken cancellationToken)
    {
        if (!StaffSession.HasRole(Request, "utility")) return RedirectToAction("Login", "Auth");
        var staff = StaffSession.Read(Request)!;
        var result = ModelState.IsValid
            ? PlaceholderFloorData.TrySetRoomMaintenance(input.Room, input.Status, input.Reason)
            : (false, "A reason and valid room action are required.");
        if (result.Item1)
        {
            await _campus.ApplyMaintenanceAsync(input.Room, input.Status, input.Reason, staff.Email, staff.DisplayName, cancellationToken);
        }
        else
        {
            await _campus.RecordAsync(staff.Email, staff.DisplayName, "rejected", result.Item2, cancellationToken);
        }
        RecordAudit(result.Item2);
        TempData[result.Item1 ? "Success" : "Error"] = result.Item2;
        return RedirectToAction(nameof(Dashboard), new { tab = "rooms" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> FinalizeRequest(string requestId, bool approve, CancellationToken cancellationToken)
    {
        if (!StaffSession.HasRole(Request, "utility")) return RedirectToAction("Login", "Auth");
        var staff = StaffSession.Read(Request)!;
        if (!string.Equals(staff.Role, "utility", StringComparison.OrdinalIgnoreCase))
        {
            TempData["Error"] = "Only utility personnel can confirm a room request.";
            return RedirectToAction(nameof(Dashboard), new { tab = "rooms" });
        }
        var linkedBefore = PlaceholderFloorData.FindSchedule(PlaceholderFloorData.LinkedScheduleId(requestId));
        if (approve && linkedBefore is not null)
        {
            var clash = await _campus.FindClashAsync(linkedBefore.Room, linkedBefore.Day, linkedBefore.StartMinutes, linkedBefore.EndMinutes, linkedBefore.SqlId, cancellationToken);
            if (clash is not null)
            {
                RecordAudit(clash);
                TempData["Error"] = clash;
                return RedirectToAction(nameof(Dashboard), new { tab = "approvals" });
            }
        }
        var result = PlaceholderFloorData.TryFinalizeRequest(requestId, approve);
        if (result.Ok && approve)
        {
            var confirmed = PlaceholderFloorData.FindSchedule(linkedBefore?.Id);
            if (confirmed is not null)
            {
                await _campus.PublishConfirmedAsync(confirmed, staff.Email, createIfMissing: true, cancellationToken);
            }
            else
            {
                await _campus.RecordAsync(staff.Email, staff.DisplayName, "request", result.Message, cancellationToken);
            }
        }
        else if (result.Ok && linkedBefore?.SqlId is int sqlId)
        {
            await _campus.RemoveScheduleAsync(sqlId, staff.Email, staff.DisplayName, result.Message, cancellationToken);
        }
        else if (result.Ok)
        {
            await _campus.RecordAsync(staff.Email, staff.DisplayName, "request", result.Message, cancellationToken);
        }
        RecordAudit(result.Message);
        TempData[result.Ok ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Dashboard), new { tab = "approvals" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EditSchedule(InstructorEditScheduleForm form, CancellationToken cancellationToken)
    {
        if (!StaffSession.HasRole(Request, "utility")) return RedirectToAction("Login", "Auth");
        var staff = StaffSession.Read(Request)!;
        if (!TryParseSqlId(form.ScheduleId, out var sqlId))
        {
            TempData["Error"] = "Only a published class can be changed here.";
            return RedirectToAction(nameof(Dashboard), new { tab = "schedules" });
        }

        var slot = await _campus.FindSqlSlotAsync(sqlId, staff.DisplayName, cancellationToken);
        var roomCode = form.Room ?? string.Empty;
        var roomProblem = PlaceholderFloorData.RoomCodes.Contains(roomCode, StringComparer.OrdinalIgnoreCase)
            ? null
            : "Select a valid room on the 5th floor.";
        var problem = slot is null
            ? "Schedule entry not found."
            : roomProblem
                ?? PlaceholderFloorData.DescribeTimeProblem(form.StartMinutes, form.EndMinutes)
                ?? PlaceholderFloorData.DescribeBookingConflict(roomCode, form.StartMinutes, form.EndMinutes, null)
                ?? await _campus.FindClashAsync(roomCode, slot?.Day ?? DayOfWeek.Friday, form.StartMinutes, form.EndMinutes, sqlId, cancellationToken);
        if (problem is null && slot is not null)
        {
            await _campus.UpdateScheduleAsync(sqlId, roomCode, form.StartMinutes, form.EndMinutes, slot.Section, slot.Subject, slot.Faculty, slot.Day, staff.Email, cancellationToken);
            TempData["Success"] = $"Updated {slot.Section} to {roomCode}.";
        }
        else
        {
            TempData["Error"] = problem;
        }

        return RedirectToAction(nameof(Dashboard), new { tab = "schedules", scheduleId = form.ScheduleId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveSchedule(string scheduleId, CancellationToken cancellationToken)
    {
        if (!StaffSession.HasRole(Request, "utility")) return RedirectToAction("Login", "Auth");
        var staff = StaffSession.Read(Request)!;
        if (!TryParseSqlId(scheduleId, out var sqlId))
        {
            TempData["Error"] = "Only a published class can be removed here.";
            return RedirectToAction(nameof(Dashboard), new { tab = "schedules" });
        }

        var slot = await _campus.FindSqlSlotAsync(sqlId, staff.DisplayName, cancellationToken);
        if (slot is null)
        {
            TempData["Error"] = "Schedule entry not found.";
            return RedirectToAction(nameof(Dashboard), new { tab = "schedules" });
        }

        var summary = $"Removed {slot.Section} from {slot.Room} ({slot.TimeLabel}).";
        await _campus.RemoveScheduleAsync(sqlId, staff.Email, staff.DisplayName, summary, cancellationToken);
        TempData["Success"] = summary;
        return RedirectToAction(nameof(Dashboard), new { tab = "schedules" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddSchedule(InstructorAddScheduleForm form, CancellationToken cancellationToken)
    {
        if (!StaffSession.HasRole(Request, "utility")) return RedirectToAction("Login", "Auth");
        var staff = StaffSession.Read(Request)!;
        var selected = PlaceholderFloorData.SelectedDay(form.Day);
        var clash = ModelState.IsValid
            ? await _campus.FindClashAsync(form.Room, selected.Day, form.StartMinutes, form.EndMinutes, null, cancellationToken)
            : null;
        var result = clash is not null
            ? (Ok: false, Message: clash, ScheduleId: (string?)null)
            : ModelState.IsValid
            ? PlaceholderFloorData.TryAddSchedule(form)
            : (Ok: false, Message: "Complete all required schedule fields.", ScheduleId: (string?)null);
        if (result.Ok)
        {
            await _campus.PublishConfirmedAsync(PlaceholderFloorData.FindSchedule(result.ScheduleId), staff.Email, createIfMissing: true, cancellationToken);
        }
        RecordAudit(result.Message);
        TempData[result.Ok ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Dashboard), new { tab = "schedules", day = selected.Short });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> InviteFaculty(UtilityFacultyInviteViewModel input, CancellationToken cancellationToken)
    {
        if (!StaffSession.HasRole(Request, "utility")) return RedirectToAction("Login", "Auth");
        var staff = StaffSession.Read(Request)!;
        if (!string.Equals(staff.Role, "utility", StringComparison.OrdinalIgnoreCase))
        {
            TempData["Error"] = "Only a utility account can invite a professor.";
            return RedirectToAction(nameof(Dashboard), new { tab = "faculty" });
        }
        var result = await SendRoleInviteAsync(staff, "professor", input.FacultyEmail, null, null, cancellationToken);
        TempData[result.Ok ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Dashboard), new { tab = "faculty" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> InviteUtility(UtilityFacultyInviteViewModel input, CancellationToken cancellationToken)
    {
        if (!StaffSession.HasRole(Request, "utility")) return RedirectToAction("Login", "Auth");
        var staff = StaffSession.Read(Request)!;
        if (!string.Equals(staff.Role, "systemadmin", StringComparison.OrdinalIgnoreCase))
        {
            TempData["Error"] = "Only the system administrator can invite a utility account.";
            return RedirectToAction(nameof(Dashboard), new { tab = "faculty" });
        }
        var result = await SendRoleInviteAsync(staff, "utility", input.FacultyEmail, null, null, cancellationToken);
        TempData[result.Ok ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Dashboard), new { tab = "faculty" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> RevokeInvitation(string id, CancellationToken cancellationToken)
    {
        if (!StaffSession.HasRole(Request, "utility")) return RedirectToAction("Login", "Auth");
        var staff = StaffSession.Read(Request)!;
        var result = InvitationWorkflow.Revoke(id, staff.Email);
        if (result.Ok)
            await _campus.RecordAsync(staff.Email, staff.DisplayName, "faculty", result.Message, cancellationToken);
        TempData[result.Ok ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Dashboard), new { tab = "faculty" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ResendInvitation(string id, CancellationToken cancellationToken)
    {
        if (!StaffSession.HasRole(Request, "utility")) return RedirectToAction("Login", "Auth");
        var staff = StaffSession.Read(Request)!;
        var result = await InvitationWorkflow.ResendAsync(_mail, Url, Request, id, staff.Email, cancellationToken);
        TempData[result.Ok ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Dashboard), new { tab = "faculty" });
    }

    private async Task<(bool Ok, string Message)> SendRoleInviteAsync(
        AuthController.StaffSessionInfo staff,
        string role,
        string? email,
        string? section,
        string? subject,
        CancellationToken cancellationToken)
    {
        email = (email ?? string.Empty).Trim().ToLowerInvariant();
        if (!email.Contains('@') || email.StartsWith('@') || email.EndsWith('@'))
            return (false, "Enter a personal email address.");
        if (string.Equals(email, staff.Email, StringComparison.OrdinalIgnoreCase))
            return (false, "Enter someone else's email.");
        if (!InvitationRegistry.CanInvite(staff.Role, role))
            return (false, "You cannot invite that role.");
        if (await _accounts.FindAsync(email, cancellationToken) is not null)
            return (false, "An account with that email already exists.");

        var issued = InvitationRegistry.Create(email, role, staff.Email, staff.DisplayName, section, subject);
        if (issued is null)
            return (false, "An open invitation already exists for that email.");

        var acceptUrl = Url.Action("Invite", "Auth", new { token = issued.RawToken }, Request.Scheme);
        var result = await InvitationWorkflow.DeliverAsync(_mail, issued, acceptUrl, cancellationToken);
        if (result.Ok)
            await _campus.RecordAsync(staff.Email, staff.DisplayName, "faculty", result.Message, cancellationToken);
        RecordAudit(result.Message);
        return result;
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> RevokeBeadle(int beadleId, CancellationToken cancellationToken)
    {
        if (!StaffSession.HasRole(Request, "utility")) return RedirectToAction("Login", "Auth");
        var staff = StaffSession.Read(Request)!;
        var result = PlaceholderFloorData.TryRevokeBeadle(beadleId);
        if (result.Ok)
            await _campus.RecordAsync(staff.Email, staff.DisplayName, "beadle", result.Message, cancellationToken);
        else
            await _campus.RecordAsync(staff.Email, staff.DisplayName, "rejected", result.Message, cancellationToken);
        RecordAudit(result.Message);
        TempData[result.Ok ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Dashboard), new { tab = "faculty" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Route("Utility/ResetSemester")]
    public async Task<IActionResult> ResetSemester(CancellationToken cancellationToken)
    {
        if (!StaffSession.HasRole(Request, "utility")) return RedirectToAction("Login", "Auth");
        var staff = StaffSession.Read(Request)!;
        await _campus.ResetAsync(staff.Email, staff.DisplayName, cancellationToken);
        PlaceholderFloorData.ResetSemester();
        RecordAudit("Semester data reset by " + staff.DisplayName);
        TempData["Success"] = "The map schedules were cleared. Add this semester's schedules when they are ready.";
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

    private static bool TryParseSqlId(string? scheduleId, out int sqlId)
    {
        sqlId = 0;
        return scheduleId is not null
            && scheduleId.StartsWith("sql-", StringComparison.Ordinal)
            && int.TryParse(scheduleId["sql-".Length..], out sqlId);
    }

    private static string NormalizeTab(string? tab) => tab?.ToLowerInvariant() switch
    {
        "approvals" or "schedules" or "faculty" or "audit" => tab.ToLowerInvariant(),
        _ => "rooms"
    };
}
