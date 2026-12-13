using Microsoft.AspNetCore.Mvc;
using Room_Radar_App.Models;
using Room_Radar_App.Models.ViewModels;

namespace Room_Radar_App.Controllers;

public sealed class InstructorController : Controller
{
    [HttpGet]
    public IActionResult Dashboard(string? tab = null, string? room = null, string? filter = null, string? day = null, string? scheduleId = null, string? editId = null)
    {
        if (!StaffSession.HasRole(Request, "professor")) return RedirectToAction("Login", "Auth");
        var staff = StaffSession.Read(Request)!;
        return View(PlaceholderFloorData.BuildInstructorDashboard(staff.DisplayName, tab, filter, room, scheduleId, editId, day: day));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult AddSchedule(InstructorAddScheduleForm form)
    {
        if (!StaffSession.HasRole(Request, "professor")) return RedirectToAction("Login", "Auth");
        form.Professor = StaffSession.Read(Request)!.DisplayName;
        var result = ModelState.IsValid ? PlaceholderFloorData.TryAddSchedule(form) : (false, "Complete all required schedule fields.");
        TempData[result.Item1 ? "Success" : "Error"] = result.Item2;
        return RedirectToAction(nameof(Dashboard), new { tab = "schedules" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult EditSchedule(InstructorEditScheduleForm form)
    {
        if (!StaffSession.HasRole(Request, "professor")) return RedirectToAction("Login", "Auth");
        var staff = StaffSession.Read(Request)!;
        var editable = PlaceholderFloorData.BuildInstructorDashboard(staff.DisplayName, "schedules", "all", null, null, form.ScheduleId)
            .FloorSchedules.Any(slot => slot.Id == form.ScheduleId && slot.IsMine && !slot.IsPending);
        var result = editable ? PlaceholderFloorData.TryEditSchedule(form) : (false, "You can only edit a confirmed schedule assigned to you.");
        TempData[result.Item1 ? "Success" : "Error"] = result.Item2;
        return RedirectToAction(nameof(Dashboard), new { tab = "schedules" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult RemoveSchedule(string scheduleId)
    {
        if (!StaffSession.HasRole(Request, "professor")) return RedirectToAction("Login", "Auth");
        var staff = StaffSession.Read(Request)!;
        var ownSchedule = PlaceholderFloorData.BuildInstructorDashboard(staff.DisplayName, "schedules", "all", null, scheduleId, null).SelectedSchedule;
        var result = ownSchedule?.IsMine == true
            ? PlaceholderFloorData.TryRemoveSchedule(scheduleId)
            : (false, "You can only remove a schedule assigned to you.");
        TempData[result.Item1 ? "Success" : "Error"] = result.Item2;
        return RedirectToAction(nameof(Dashboard), new { tab = "schedules" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult ApproveRequest(string requestId, int option = 1)
    {
        if (!StaffSession.HasRole(Request, "professor")) return RedirectToAction("Login", "Auth");
        var result = PlaceholderFloorData.TryApproveRequest(requestId, option);
        TempData[result.Ok ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Dashboard), new { tab = "inbox" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult DeclineRequest(string requestId)
    {
        if (!StaffSession.HasRole(Request, "professor")) return RedirectToAction("Login", "Auth");
        var result = PlaceholderFloorData.TryDeclineRequest(requestId);
        TempData[result.Ok ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Dashboard), new { tab = "inbox" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult InviteBeadle(InviteBeadleForm form)
    {
        if (!StaffSession.HasRole(Request, "professor")) return RedirectToAction("Login", "Auth");
        var result = PlaceholderFloorData.TryInviteBeadle(form);
        var inviteMessage = result.Message;
        if (result.Ok)
        {
            var token = InvitationRegistry.Create(form.Email, "beadle", form.Email.Split('@')[0]);
            inviteMessage += $" Invitation link: {Url.Action("Invite", "Auth", new { token }, Request.Scheme)}";
        }
        TempData[result.Ok ? "Success" : "Error"] = inviteMessage;
        return RedirectToAction(nameof(Dashboard), new { tab = "beadles" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult RemoveBeadle(int beadleId)
    {
        if (!StaffSession.HasRole(Request, "professor")) return RedirectToAction("Login", "Auth");
        var result = PlaceholderFloorData.TryRemoveBeadle(beadleId);
        TempData[result.Ok ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Dashboard), new { tab = "beadles" });
    }
}
