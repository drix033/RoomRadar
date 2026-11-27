using Microsoft.AspNetCore.Mvc;
using RoomRadar.Services;

namespace RoomRadar.Controllers;

public class RoomsController : Controller
{
    private readonly RoomAvailabilityService _availability;

    public RoomsController(RoomAvailabilityService availability)
    {
        _availability = availability;
    }

    // GET /Rooms
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var rooms = await _availability.GetOverviewAsync(cancellationToken);
        return View(rooms);
    }

    // GET /Rooms/Details/5
    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var room = await _availability.GetDetailsAsync(id, cancellationToken);

        if (room is null)
        {
            return NotFound();
        }

        return View(room);
    }
}
