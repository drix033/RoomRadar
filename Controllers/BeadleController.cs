using Microsoft.AspNetCore.Mvc;
using Room_Radar_App.Models;
using Room_Radar_App.Models.ViewModels;

namespace Room_Radar_App.Controllers;

public sealed class BeadleController : Controller
{
    [HttpGet]
    public IActionResult Dashboard(string? tab = null)
    {
        if (!StaffSession.HasRole(Request, "beadle")) return RedirectToAction("Login", "Auth");
        return View(PlaceholderFloorData.BuildBeadleDashboard(StaffSession.Read(Request)!.DisplayName, tab));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult SubmitRequest(BeadleDualRequestForm form)
    {
        if (!StaffSession.HasRole(Request, "beadle")) return RedirectToAction("Login", "Auth");
        var result = PlaceholderFloorData.TrySubmitBeadleRequest(form, StaffSession.Read(Request)!.DisplayName);
        TempData[result.Ok ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Dashboard), new { tab = "request" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult RequestHandover(BeadleHandoverForm form)
    {
        if (!StaffSession.HasRole(Request, "beadle")) return RedirectToAction("Login", "Auth");
        var result = PlaceholderFloorData.TrySubmitBeadleHandover(form.RecipientEmail, StaffSession.Read(Request)!.DisplayName);
        TempData[result.Ok ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Dashboard), new { tab = "status" });
    }
}
