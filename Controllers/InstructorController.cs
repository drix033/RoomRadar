using Microsoft.AspNetCore.Mvc;
using Room_Radar_App.Models;
using Room_Radar_App.Models.ViewModels;
using RoomRadar.Services;

namespace Room_Radar_App.Controllers;

public sealed class InstructorController : Controller
{
    private readonly CampusDatabase _campus;
    private readonly RoomAvailabilityService _availability;
    private readonly AccountService _accounts;
    private readonly IEmailSender _mail;

    public InstructorController(CampusDatabase campus, RoomAvailabilityService availability, AccountService accounts, IEmailSender mail)
    {
        _campus = campus;
        _availability = availability;
        _accounts = accounts;
        _mail = mail;
    }

    [HttpGet]
    public async Task<IActionResult> Dashboard(string? tab = null, string? room = null, string? filter = null, string? day = null, string? scheduleId = null, string? editId = null, CancellationToken cancellationToken = default)
    {
        if (!StaffSession.HasRole(Request, "professor")) return RedirectToAction("Login", "Auth");
        var staff = StaffSession.Read(Request)!;
        var storedSubjects = await _campus.StoredSubjectsAsync(staff.DisplayName, cancellationToken);
        var model = PlaceholderFloorData.BuildInstructorDashboard(staff.DisplayName, tab, filter, room, scheduleId, editId, day: day, storedSubjects: storedSubjects);
        var selectedDay = PlaceholderFloorData.SelectedDay(day);
        model.FloorMap = await _availability.GetFloorMapAsync(room, filter, selectedDay.Short, staff.DisplayName, cancellationToken);
        model.History = await _campus.HistoryAsync(staff.Email, cancellationToken);
        model.SentInvitations = InvitationWorkflow.RowsFor(staff.Email)
            .Where(invite => string.IsNullOrWhiteSpace(invite.Section)
                || PlaceholderFloorData.OwnsSubject(staff.DisplayName, invite.Section, invite.Subject, storedSubjects))
            .ToList();
        await ApplyDayBoardAsync(model, staff.DisplayName, selectedDay.Day, scheduleId, editId, cancellationToken);
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddSchedule(InstructorAddScheduleForm form, CancellationToken cancellationToken)
    {
        if (!StaffSession.HasRole(Request, "professor")) return RedirectToAction("Login", "Auth");
        var staff = StaffSession.Read(Request)!;
        form.Professor = staff.DisplayName;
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
        else
        {
            await _campus.RecordAsync(staff.Email, staff.DisplayName, "rejected", result.Message, cancellationToken);
        }
        TempData[result.Ok ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Dashboard), new { tab = "schedules", day = selected.Short });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EditSchedule(InstructorEditScheduleForm form, CancellationToken cancellationToken)
    {
        if (!StaffSession.HasRole(Request, "professor")) return RedirectToAction("Login", "Auth");
        var staff = StaffSession.Read(Request)!;
        if (TryParseSqlId(form.ScheduleId, out var sqlId))
        {
            var slot = await _campus.FindSqlSlotAsync(sqlId, staff.DisplayName, cancellationToken);
            var timeProblem = PlaceholderFloorData.DescribeTimeProblem(form.StartMinutes, form.EndMinutes);
            var roomProblem = PlaceholderFloorData.RoomCodes.Contains(form.Room ?? string.Empty, StringComparer.OrdinalIgnoreCase)
                ? null
                : "Select a valid room on the 5th floor.";
            var roomCode = form.Room ?? string.Empty;
            var bookingProblem = roomProblem ?? timeProblem
                ?? PlaceholderFloorData.DescribeBookingConflict(roomCode, form.StartMinutes, form.EndMinutes, null)
                ?? await _campus.FindClashAsync(roomCode, slot?.Day ?? DayOfWeek.Friday, form.StartMinutes, form.EndMinutes, sqlId, cancellationToken);
            var allowed = slot?.IsMine == true && bookingProblem is null;
            if (allowed)
            {
                await _campus.UpdateScheduleAsync(sqlId, roomCode, form.StartMinutes, form.EndMinutes, slot!.Section, slot.Subject, slot.Faculty, slot.Day, staff.Email, cancellationToken);
            }
            var editMessage = allowed
                ? $"Updated {slot!.Section} to {roomCode}."
                : slot?.IsMine == true ? bookingProblem! : "You can only edit a confirmed schedule assigned to you.";
            if (!allowed)
            {
                await _campus.RecordAsync(staff.Email, staff.DisplayName, "rejected", editMessage, cancellationToken);
            }
            TempData[allowed ? "Success" : "Error"] = editMessage;
            return RedirectToAction(nameof(Dashboard), new { tab = "schedules" });
        }
        var editable = PlaceholderFloorData.BuildInstructorDashboard(staff.DisplayName, "schedules", "all", null, null, form.ScheduleId)
            .FloorSchedules.Any(slot => slot.Id == form.ScheduleId && slot.IsMine && !slot.IsPending);
        var result = editable ? PlaceholderFloorData.TryEditSchedule(form) : (false, "You can only edit a confirmed schedule assigned to you.");
        if (!result.Item1)
        {
            await _campus.RecordAsync(staff.Email, staff.DisplayName, "rejected", result.Item2, cancellationToken);
        }
        else
        {
            var slot = PlaceholderFloorData.FindSchedule(form.ScheduleId);
            if (slot?.SqlId is int)
            {
                await _campus.PublishConfirmedAsync(slot, staff.Email, createIfMissing: false, cancellationToken);
            }
            else
            {
                await _campus.RecordAsync(staff.Email, staff.DisplayName, "schedule", result.Item2, cancellationToken);
            }
        }
        TempData[result.Item1 ? "Success" : "Error"] = result.Item2;
        return RedirectToAction(nameof(Dashboard), new { tab = "schedules" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveSchedule(string scheduleId, CancellationToken cancellationToken)
    {
        if (!StaffSession.HasRole(Request, "professor")) return RedirectToAction("Login", "Auth");
        var staff = StaffSession.Read(Request)!;
        if (TryParseSqlId(scheduleId, out var sqlId))
        {
            var slot = await _campus.FindSqlSlotAsync(sqlId, staff.DisplayName, cancellationToken);
            if (slot?.IsMine == true)
            {
                await _campus.RemoveScheduleAsync(sqlId, staff.Email, staff.DisplayName, $"Removed {slot.Section} from {slot.Room} ({slot.TimeLabel}).", cancellationToken);
                TempData["Success"] = $"Removed {slot.Section} from {slot.Room} ({slot.TimeLabel}).";
            }
            else
            {
                TempData["Error"] = "You can only remove a schedule assigned to you.";
            }
            return RedirectToAction(nameof(Dashboard), new { tab = "schedules" });
        }
        var ownSchedule = PlaceholderFloorData.BuildInstructorDashboard(staff.DisplayName, "schedules", "all", null, scheduleId, null).SelectedSchedule;
        var linked = PlaceholderFloorData.FindSchedule(scheduleId);
        var result = ownSchedule?.IsMine == true
            ? PlaceholderFloorData.TryRemoveSchedule(scheduleId)
            : (false, "You can only remove a schedule assigned to you.");
        if (result.Item1 && linked?.SqlId is int publishedId)
        {
            await _campus.RemoveScheduleAsync(publishedId, staff.Email, staff.DisplayName, result.Item2, cancellationToken);
        }
        else if (result.Item1)
        {
            await _campus.RecordAsync(staff.Email, staff.DisplayName, "schedule", result.Item2, cancellationToken);
        }
        TempData[result.Item1 ? "Success" : "Error"] = result.Item2;
        return RedirectToAction(nameof(Dashboard), new { tab = "schedules" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ApproveRequest(string requestId, int option = 1, CancellationToken cancellationToken = default)
    {
        if (!StaffSession.HasRole(Request, "professor")) return RedirectToAction("Login", "Auth");
        var staff = StaffSession.Read(Request)!;
        if (!await ProfessorOwnsAsync(requestId, staff, cancellationToken))
        {
            TempData["Error"] = "Only the professor for that subject can decide this request.";
            return RedirectToAction(nameof(Dashboard), new { tab = "inbox" });
        }
        var preview = PlaceholderFloorData.ReadPendingOption(requestId, option);
        if (preview is PlaceholderFloorData.PendingBooking booking)
        {
            var clash = await _campus.FindClashAsync(booking.Room, booking.Day, booking.StartMinutes, booking.EndMinutes, null, cancellationToken);
            if (clash is not null)
            {
                TempData["Error"] = clash;
                return RedirectToAction(nameof(Dashboard), new { tab = "inbox" });
            }
        }
        var result = PlaceholderFloorData.TryApproveRequest(requestId, option);
        if (result.Ok)
        {
            await _campus.RecordAsync(staff.Email, staff.DisplayName, "request", result.Message, cancellationToken);
        }
        TempData[result.Ok ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Dashboard), new { tab = "inbox" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeclineRequest(string requestId, CancellationToken cancellationToken)
    {
        if (!StaffSession.HasRole(Request, "professor")) return RedirectToAction("Login", "Auth");
        var staff = StaffSession.Read(Request)!;
        if (!await ProfessorOwnsAsync(requestId, staff, cancellationToken))
        {
            TempData["Error"] = "Only the professor for that subject can decide this request.";
            return RedirectToAction(nameof(Dashboard), new { tab = "inbox" });
        }
        var linked = PlaceholderFloorData.FindSchedule(PlaceholderFloorData.LinkedScheduleId(requestId));
        var result = PlaceholderFloorData.TryDeclineRequest(requestId);
        if (result.Ok && linked?.SqlId is int sqlId)
        {
            await _campus.RemoveScheduleAsync(sqlId, staff.Email, staff.DisplayName, result.Message, cancellationToken);
        }
        else if (result.Ok)
        {
            await _campus.RecordAsync(staff.Email, staff.DisplayName, "request", result.Message, cancellationToken);
        }
        TempData[result.Ok ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Dashboard), new { tab = "inbox" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> InviteBeadle(InviteBeadleForm form, CancellationToken cancellationToken)
    {
        if (!StaffSession.HasRole(Request, "professor")) return RedirectToAction("Login", "Auth");
        var staff = StaffSession.Read(Request)!;
        var storedSubjects = await _campus.StoredSubjectsAsync(staff.DisplayName, cancellationToken);
        var email = (form.Email ?? string.Empty).Trim().ToLowerInvariant();
        if (string.Equals(email, staff.Email, StringComparison.OrdinalIgnoreCase))
        {
            TempData["Error"] = "Enter a classmate's email. This address already holds the role.";
            return RedirectToAction(nameof(Dashboard), new { tab = "beadles" });
        }
        if (await _accounts.FindAsync(email, cancellationToken) is { } existing && !string.Equals(existing.Role, "beadle", StringComparison.OrdinalIgnoreCase))
        {
            TempData["Error"] = "That email already has a RoomRadar account with a different role.";
            return RedirectToAction(nameof(Dashboard), new { tab = "beadles" });
        }
        if (!InvitationRegistry.CanInvite(staff.Role, "beadle"))
        {
            TempData["Error"] = "You cannot invite that role.";
            return RedirectToAction(nameof(Dashboard), new { tab = "beadles" });
        }

        var result = PlaceholderFloorData.TryInviteBeadle(form, staff.DisplayName, storedSubjects);
        if (!result.Ok)
        {
            TempData["Error"] = result.Message;
            return RedirectToAction(nameof(Dashboard), new { tab = "beadles" });
        }

        if (!PlaceholderFloorData.TryReadSubjectKey(form.AssignmentKey, out var section, out var subject))
        {
            PlaceholderFloorData.RemovePendingBeadle(email, null, null);
            TempData["Error"] = "You can assign a beadle only for a subject on your schedule.";
            return RedirectToAction(nameof(Dashboard), new { tab = "beadles" });
        }

        var issued = InvitationRegistry.Create(email, "beadle", staff.Email, staff.DisplayName, section, subject);
        if (issued is null)
        {
            PlaceholderFloorData.RemovePendingBeadle(email, section, subject);
            TempData["Error"] = "An open invitation already exists for that class.";
            return RedirectToAction(nameof(Dashboard), new { tab = "beadles" });
        }

        var acceptUrl = Url.Action("Invite", "Auth", new { token = issued.RawToken }, Request.Scheme);
        var sent = await InvitationWorkflow.DeliverAsync(_mail, issued, acceptUrl, cancellationToken);
        if (!sent.Ok)
        {
            PlaceholderFloorData.RemovePendingBeadle(email, section, subject);
            TempData["Error"] = sent.Message;
            return RedirectToAction(nameof(Dashboard), new { tab = "beadles" });
        }

        await _campus.RecordAsync(staff.Email, staff.DisplayName, "beadle", sent.Message, cancellationToken);
        TempData["Success"] = sent.Message;
        return RedirectToAction(nameof(Dashboard), new { tab = "beadles" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> RevokeInvitation(string id, CancellationToken cancellationToken)
    {
        if (!StaffSession.HasRole(Request, "professor")) return RedirectToAction("Login", "Auth");
        var staff = StaffSession.Read(Request)!;
        if (!await OwnsInvitationAsync(id, staff, cancellationToken))
        {
            TempData["Error"] = "You can only change an invitation for a section assigned to you.";
            return RedirectToAction(nameof(Dashboard), new { tab = "beadles" });
        }
        var result = InvitationWorkflow.Revoke(id, staff.Email);
        TempData[result.Ok ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Dashboard), new { tab = "beadles" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ResendInvitation(string id, CancellationToken cancellationToken)
    {
        if (!StaffSession.HasRole(Request, "professor")) return RedirectToAction("Login", "Auth");
        var staff = StaffSession.Read(Request)!;
        if (!await OwnsInvitationAsync(id, staff, cancellationToken))
        {
            TempData["Error"] = "You can only change an invitation for a section assigned to you.";
            return RedirectToAction(nameof(Dashboard), new { tab = "beadles" });
        }
        var result = await InvitationWorkflow.ResendAsync(_mail, Url, Request, id, staff.Email, cancellationToken);
        TempData[result.Ok ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Dashboard), new { tab = "beadles" });
    }

    private async Task<bool> OwnsInvitationAsync(string id, AuthController.StaffSessionInfo staff, CancellationToken cancellationToken)
    {
        var invite = InvitationRegistry.FindById(id);
        if (invite is null || !string.Equals(invite.InvitedByEmail, staff.Email, StringComparison.OrdinalIgnoreCase))
            return false;
        if (string.IsNullOrWhiteSpace(invite.Section)) return true;
        var storedSubjects = await _campus.StoredSubjectsAsync(staff.DisplayName, cancellationToken);
        return PlaceholderFloorData.OwnsSubject(staff.DisplayName, invite.Section, invite.Subject ?? string.Empty, storedSubjects);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveBeadle(int beadleId, CancellationToken cancellationToken)
    {
        if (!StaffSession.HasRole(Request, "professor")) return RedirectToAction("Login", "Auth");
        var staff = StaffSession.Read(Request)!;
        var storedSubjects = await _campus.StoredSubjectsAsync(staff.DisplayName, cancellationToken);
        var result = PlaceholderFloorData.TryRemoveBeadle(beadleId, staff.DisplayName, storedSubjects);
        if (result.Ok)
        {
            await _campus.RecordAsync(staff.Email, staff.DisplayName, "beadle", result.Message, cancellationToken);
        }
        TempData[result.Ok ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Dashboard), new { tab = "beadles" });
    }

    private async Task<bool> ProfessorOwnsAsync(string requestId, AuthController.StaffSessionInfo staff, CancellationToken cancellationToken)
    {
        var subject = PlaceholderFloorData.FindRequestSubject(requestId);
        if (subject is null) return true;
        var storedSubjects = await _campus.StoredSubjectsAsync(staff.DisplayName, cancellationToken);
        var owns = PlaceholderFloorData.OwnsSubject(staff.DisplayName, subject.Value.Section, subject.Value.Subject, storedSubjects);
        if (!owns)
            await _campus.RecordAsync(staff.Email, staff.DisplayName, "rejected", "Only the professor for that subject can decide this request.", cancellationToken);
        return owns;
    }

    private async Task ApplyDayBoardAsync(InstructorViewModels model, string instructorName, DayOfWeek day, string? scheduleId, string? editId, CancellationToken cancellationToken)
    {
        var classes = await _campus.SlotsForDayAsync(day, instructorName, cancellationToken);
        model.FloorSchedules = PlaceholderFloorData.WithDayClasses(model.FloorSchedules, classes, day).ToList();
        var ownClasses = model.FloorSchedules.Where(slot => slot.IsMine).ToList();
        model.SelectedSchedule = !string.IsNullOrWhiteSpace(scheduleId)
            ? model.FloorSchedules.FirstOrDefault(slot => slot.Id == scheduleId)
            : ownClasses.FirstOrDefault(slot => slot.IsNow && !slot.IsPending)
                ?? ownClasses.FirstOrDefault(slot => !slot.IsPending);
        var editing = model.SelectedSchedule is not null
            && string.Equals(model.SelectedSchedule.Id, editId, StringComparison.Ordinal)
            && model.SelectedSchedule.IsMine
            && !model.SelectedSchedule.IsPending;
        model.EditingScheduleId = editing ? editId : null;
        if (editing && model.SelectedSchedule is not null)
        {
            model.EditForm = new InstructorEditScheduleForm
            {
                ScheduleId = model.SelectedSchedule.Id,
                Room = model.SelectedSchedule.Room,
                StartMinutes = model.SelectedSchedule.StartMinutes,
                EndMinutes = model.SelectedSchedule.EndMinutes,
                ScheduleType = model.SelectedSchedule.Kind
            };
        }
    }

    private static bool TryParseSqlId(string? scheduleId, out int sqlId)
    {
        sqlId = 0;
        return scheduleId is not null
            && scheduleId.StartsWith("sql-", StringComparison.Ordinal)
            && int.TryParse(scheduleId["sql-".Length..], out sqlId);
    }
}
