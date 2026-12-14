using Microsoft.AspNetCore.Mvc;
using Room_Radar_App.Models;
using Room_Radar_App.Models.ViewModels;
using RoomRadar.Services;

namespace Room_Radar_App.Controllers;

public sealed class InstructorController : Controller
{
    private readonly CampusDatabase _campus;
    private readonly RoomAvailabilityService _availability;

    public InstructorController(CampusDatabase campus, RoomAvailabilityService availability)
    {
        _campus = campus;
        _availability = availability;
    }

    [HttpGet]
    public async Task<IActionResult> Dashboard(string? tab = null, string? room = null, string? filter = null, string? day = null, string? scheduleId = null, string? editId = null, CancellationToken cancellationToken = default)
    {
        if (!StaffSession.HasRole(Request, "professor")) return RedirectToAction("Login", "Auth");
        var staff = StaffSession.Read(Request)!;
        var storedSubjects = await _campus.StoredSubjectsAsync(staff.DisplayName, cancellationToken);
        var model = PlaceholderFloorData.BuildInstructorDashboard(staff.DisplayName, tab, filter, room, scheduleId, editId, day: day, storedSubjects: storedSubjects);
        model.FloorMap = await _availability.GetFloorMapAsync(room, filter, day, staff.DisplayName, cancellationToken);
        model.History = await _campus.HistoryAsync(staff.Email, cancellationToken);
        await ApplyFridayBoardAsync(model, staff.DisplayName, scheduleId, editId, cancellationToken);
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddSchedule(InstructorAddScheduleForm form, CancellationToken cancellationToken)
    {
        if (!StaffSession.HasRole(Request, "professor")) return RedirectToAction("Login", "Auth");
        var staff = StaffSession.Read(Request)!;
        form.Professor = staff.DisplayName;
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
        else
        {
            await _campus.RecordAsync(staff.Email, staff.DisplayName, "rejected", result.Message, cancellationToken);
        }
        TempData[result.Ok ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Dashboard), new { tab = "schedules" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EditSchedule(InstructorEditScheduleForm form, CancellationToken cancellationToken)
    {
        if (!StaffSession.HasRole(Request, "professor")) return RedirectToAction("Login", "Auth");
        var staff = StaffSession.Read(Request)!;
        if (TryParseSqlId(form.ScheduleId, out var sqlId))
        {
            var owned = await _campus.FridaySlotsAsync(staff.DisplayName, cancellationToken);
            var slot = owned.FirstOrDefault(item => item.Id == form.ScheduleId);
            var timeProblem = PlaceholderFloorData.DescribeTimeProblem(form.StartMinutes, form.EndMinutes);
            var roomProblem = PlaceholderFloorData.RoomCodes.Contains(form.Room ?? string.Empty, StringComparer.OrdinalIgnoreCase)
                ? null
                : "Select a valid room on the 5th floor.";
            var roomCode = form.Room ?? string.Empty;
            var bookingProblem = roomProblem ?? timeProblem
                ?? PlaceholderFloorData.DescribeBookingConflict(roomCode, form.StartMinutes, form.EndMinutes, null)
                ?? await _campus.FindFridayClashAsync(roomCode, form.StartMinutes, form.EndMinutes, sqlId, cancellationToken);
            var allowed = slot?.IsMine == true && bookingProblem is null;
            if (allowed)
            {
                await _campus.UpdateScheduleAsync(sqlId, roomCode, form.StartMinutes, form.EndMinutes, slot!.Section, slot.Subject, slot.Faculty, DayOfWeek.Friday, staff.Email, cancellationToken);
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
            var owned = await _campus.FridaySlotsAsync(staff.DisplayName, cancellationToken);
            var slot = owned.FirstOrDefault(item => item.Id == scheduleId);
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
        var result = PlaceholderFloorData.TryInviteBeadle(form, staff.DisplayName, storedSubjects);
        var inviteMessage = result.Message;
        if (result.Ok)
        {
            var token = InvitationRegistry.Create(form.Email, "beadle", form.Email.Split('@')[0]);
            inviteMessage += $" Invitation link: {Url.Action("Invite", "Auth", new { token }, Request.Scheme)}";
            await _campus.RecordAsync(staff.Email, staff.DisplayName, "beadle", result.Message, cancellationToken);
        }
        TempData[result.Ok ? "Success" : "Error"] = inviteMessage;
        return RedirectToAction(nameof(Dashboard), new { tab = "beadles" });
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

    private async Task ApplyFridayBoardAsync(InstructorViewModels model, string instructorName, string? scheduleId, string? editId, CancellationToken cancellationToken)
    {
        var friday = await _campus.FridaySlotsAsync(instructorName, cancellationToken);
        model.FloorSchedules = PlaceholderFloorData.WithFridayClasses(model.FloorSchedules, friday);
        model.SelectedSchedule = !string.IsNullOrWhiteSpace(scheduleId)
            ? model.FloorSchedules.FirstOrDefault(slot => slot.Id == scheduleId)
            : model.FloorSchedules.FirstOrDefault(slot => slot.IsMine && slot.IsNow && !slot.IsPending)
                ?? model.FloorSchedules.FirstOrDefault(slot => slot.IsMine && !slot.IsPending)
                ?? model.FloorSchedules.FirstOrDefault(slot => !slot.IsPending);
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
