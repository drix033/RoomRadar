using Microsoft.AspNetCore.Mvc;
using Room_Radar_App.Models;
using Room_Radar_App.Models.ViewModels;
using RoomRadar.Services;

namespace Room_Radar_App.Controllers;

public sealed class BeadleController : Controller
{
    private readonly CampusDatabase _campus;

    public BeadleController(CampusDatabase campus)
    {
        _campus = campus;
    }

    [HttpGet]
    public async Task<IActionResult> Dashboard(string? tab = null, CancellationToken cancellationToken = default)
    {
        if (!StaffSession.HasRole(Request, "beadle")) return RedirectToAction("Login", "Auth");
        var staff = StaffSession.Read(Request)!;
        var model = PlaceholderFloorData.BuildBeadleDashboard(staff.DisplayName, tab);
        var friday = await _campus.FridaySlotsAsync(staff.DisplayName, cancellationToken);
        model.FloorSchedules = PlaceholderFloorData.WithFridayClasses(model.FloorSchedules, friday);
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SubmitRequest(BeadleDualRequestForm form, CancellationToken cancellationToken)
    {
        if (!StaffSession.HasRole(Request, "beadle")) return RedirectToAction("Login", "Auth");
        var clash = await DescribeRequestClashAsync(form, cancellationToken);
        var staff = StaffSession.Read(Request)!;
        var result = clash is null
            ? PlaceholderFloorData.TrySubmitBeadleRequest(form, staff.DisplayName)
            : (Ok: false, Message: clash);
        if (!result.Ok)
        {
            await _campus.RecordAsync(staff.Email, staff.DisplayName, "rejected", result.Message, cancellationToken);
        }
        TempData[result.Ok ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Dashboard), new { tab = "schedule" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult RequestHandover(BeadleHandoverForm form)
    {
        if (!StaffSession.HasRole(Request, "beadle")) return RedirectToAction("Login", "Auth");
        var staff = StaffSession.Read(Request)!;
        var result = PlaceholderFloorData.TrySubmitBeadleHandover(form.RecipientEmail, staff.DisplayName, form.AssignmentKey);
        TempData[result.Ok ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Dashboard), new { tab = "handover" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> WithdrawRequest(string requestId, CancellationToken cancellationToken)
    {
        if (!StaffSession.HasRole(Request, "beadle")) return RedirectToAction("Login", "Auth");
        var staff = StaffSession.Read(Request)!;
        var linked = PlaceholderFloorData.FindSchedule(PlaceholderFloorData.LinkedScheduleId(requestId));
        var result = PlaceholderFloorData.TryWithdrawRequest(requestId, staff.DisplayName);
        if (result.Ok && linked?.SqlId is int sqlId)
        {
            await _campus.RemoveScheduleAsync(sqlId, staff.Email, staff.DisplayName, result.Message, cancellationToken);
        }
        else if (result.Ok)
        {
            await _campus.RecordAsync(staff.Email, staff.DisplayName, "request", result.Message, cancellationToken);
        }
        TempData[result.Ok ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Dashboard), new { tab = "requests" });
    }

    private async Task<string?> DescribeRequestClashAsync(BeadleDualRequestForm form, CancellationToken cancellationToken)
    {
        if (form.Opt1StartMinutes is int start && form.Opt1EndMinutes is int end && !string.IsNullOrWhiteSpace(form.Opt1Room))
        {
            var clash = await _campus.FindClashAsync(form.Opt1Room, PlaceholderFloorData.DayOfLabel(form.Opt1Date), start, end, null, cancellationToken);
            if (clash is not null) return $"Option 1: {clash}";
        }

        if (form.Opt2StartMinutes is int start2 && form.Opt2EndMinutes is int end2 && !string.IsNullOrWhiteSpace(form.Opt2Room))
        {
            var clash = await _campus.FindClashAsync(form.Opt2Room, PlaceholderFloorData.DayOfLabel(form.Opt2Date), start2, end2, null, cancellationToken);
            if (clash is not null) return $"Option 2: {clash}";
        }

        return null;
    }
}
