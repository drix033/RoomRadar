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
    private static readonly object AuditLock = new();
    private static readonly List<string> Audit = new();
    private static readonly List<string> FacultyInvites = new();

    public UtilityController(CampusDatabase campus, AccountService accounts, RoomAvailabilityService availability)
    {
        _campus = campus;
        _accounts = accounts;
        _availability = availability;
    }

    [HttpGet]
    public async Task<IActionResult> Dashboard(string? tab = null, string? room = null, string? filter = null, string? day = null, string? scheduleId = null, string? editId = null, CancellationToken cancellationToken = default)
    {
        if (!StaffSession.HasRole(Request, "utility")) return RedirectToAction("Login", "Auth");
        var staff = StaffSession.Read(Request)!;
        var floor = PlaceholderFloorData.BuildInstructorDashboard(staff.DisplayName, "schedules", filter, room, null, null);
        var friday = await _campus.FridaySlotsAsync(staff.DisplayName, cancellationToken);
        floor.FloorSchedules = PlaceholderFloorData.WithFridayClasses(floor.FloorSchedules, friday);
        var selectedSchedule = floor.FloorSchedules.FirstOrDefault(slot => slot.Id == scheduleId);
        var editingSchedule = selectedSchedule is not null
            && string.Equals(selectedSchedule.Id, editId, StringComparison.Ordinal)
            && selectedSchedule.Id.StartsWith("sql-", StringComparison.Ordinal)
            && !selectedSchedule.IsPending;
        var history = await _campus.HistoryAsync(null, cancellationToken);
        var pending = await _accounts.PendingAccountsAsync(cancellationToken);
        return View(new UtilityViewModels
        {
            ActiveTab = NormalizeTab(tab),
            FloorMap = await _availability.GetFloorMapAsync(room, filter, day ?? "Fri", staff.DisplayName, cancellationToken),
            Rooms = PlaceholderFloorData.GetUtilityRooms(),
            FinalApprovals = PlaceholderFloorData.GetFinalApprovalRequests(),
            Schedules = floor.FloorSchedules,
            SelectedSchedule = selectedSchedule,
            EditingScheduleId = editingSchedule ? editId : null,
            FacultyInvites = FacultyInvites.ToArray(),
            Beadles = PlaceholderFloorData.ListBeadles(),
            AuditLogs = history.Concat(Audit).ToArray(),
            PendingAccounts = pending.Select(user => new AccountApprovalItem
            {
                Id = user.Id,
                Email = user.Email,
                DisplayName = user.DisplayName,
                Role = user.Role
            }).ToArray(),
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
    public async Task<IActionResult> DecideAccount(int userId, bool approve, CancellationToken cancellationToken)
    {
        if (!StaffSession.HasRole(Request, "utility")) return RedirectToAction("Login", "Auth");
        var staff = StaffSession.Read(Request)!;
        var result = await _accounts.DecideAccountAsync(userId, approve, staff.Email, staff.DisplayName, cancellationToken);
        RecordAudit(result.Message);
        TempData[result.Ok ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Dashboard), new { tab = "accounts" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> FinalizeRequest(string requestId, bool approve, CancellationToken cancellationToken)
    {
        if (!StaffSession.HasRole(Request, "utility")) return RedirectToAction("Login", "Auth");
        var staff = StaffSession.Read(Request)!;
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
            TempData["Error"] = "Only a published Friday class can be changed here.";
            return RedirectToAction(nameof(Dashboard), new { tab = "schedules" });
        }

        var slot = (await _campus.FridaySlotsAsync(staff.DisplayName, cancellationToken)).FirstOrDefault(item => item.Id == form.ScheduleId);
        var roomCode = form.Room ?? string.Empty;
        var roomProblem = PlaceholderFloorData.RoomCodes.Contains(roomCode, StringComparer.OrdinalIgnoreCase)
            ? null
            : "Select a valid room on the 5th floor.";
        var problem = slot is null
            ? "Schedule entry not found."
            : roomProblem
                ?? PlaceholderFloorData.DescribeTimeProblem(form.StartMinutes, form.EndMinutes)
                ?? PlaceholderFloorData.DescribeBookingConflict(roomCode, form.StartMinutes, form.EndMinutes, null)
                ?? await _campus.FindFridayClashAsync(roomCode, form.StartMinutes, form.EndMinutes, sqlId, cancellationToken);
        if (problem is null && slot is not null)
        {
            await _campus.UpdateScheduleAsync(sqlId, roomCode, form.StartMinutes, form.EndMinutes, slot.Section, slot.Subject, slot.Faculty, DayOfWeek.Friday, staff.Email, cancellationToken);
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
            TempData["Error"] = "Only a published Friday class can be removed here.";
            return RedirectToAction(nameof(Dashboard), new { tab = "schedules" });
        }

        var slot = (await _campus.FridaySlotsAsync(staff.DisplayName, cancellationToken)).FirstOrDefault(item => item.Id == scheduleId);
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
        var clash = ModelState.IsValid
            ? await _campus.FindFridayClashAsync(form.Room, form.StartMinutes, form.EndMinutes, null, cancellationToken)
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
        return RedirectToAction(nameof(Dashboard), new { tab = "schedules" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> InviteFaculty(UtilityFacultyInviteViewModel input, CancellationToken cancellationToken)
    {
        if (!StaffSession.HasRole(Request, "utility")) return RedirectToAction("Login", "Auth");
        var staff = StaffSession.Read(Request)!;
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
        if (result.Ok)
        {
            await _campus.RecordAsync(staff.Email, staff.DisplayName, "faculty", result.Message, cancellationToken);
        }
        RecordAudit(result.Message);
        TempData[result.Ok ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Dashboard), new { tab = "faculty" });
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
        "approvals" or "schedules" or "faculty" or "audit" or "accounts" => tab.ToLowerInvariant(),
        _ => "rooms"
    };
}
