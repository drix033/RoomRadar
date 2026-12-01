using Microsoft.EntityFrameworkCore;
using RoomRadar.Data;
using RoomRadar.Models;
using RoomRadar.Models.ViewModels;

namespace RoomRadar.Services;

public class RoomAvailabilityService
{
    private static readonly TimeZoneInfo ManilaTimeZone =
        TimeZoneInfo.FindSystemTimeZoneById("Asia/Manila");

    private readonly AppDbContext _db;
    private readonly TimeProvider _timeProvider;

    public RoomAvailabilityService(AppDbContext db, TimeProvider timeProvider)
    {
        _db = db;
        _timeProvider = timeProvider;
    }

    public DateTime NowInManila() =>
        TimeZoneInfo.ConvertTimeFromUtc(_timeProvider.GetUtcNow().UtcDateTime, ManilaTimeZone);

    public async Task<IReadOnlyList<RoomCardViewModel>> GetOverviewAsync(CancellationToken cancellationToken = default)
    {
        var now = NowInManila();

        var rooms = await _db.Rooms
            .AsNoTracking()
            .Include(room => room.Schedules.Where(schedule => schedule.DayOfWeek == now.DayOfWeek))
            .OrderBy(room => room.Code)
            .ToListAsync(cancellationToken);

        return rooms.Select(room => ToCard(room, now)).ToList();
    }

    public async Task<RoomDetailsViewModel?> GetDetailsAsync(int id, CancellationToken cancellationToken = default)
    {
        var now = NowInManila();

        var room = await _db.Rooms
            .AsNoTracking()
            .Include(candidate => candidate.Schedules)
            .FirstOrDefaultAsync(candidate => candidate.Id == id, cancellationToken);

        if (room is null)
        {
            return null;
        }

        return new RoomDetailsViewModel
        {
            Room = room,
            Status = RoomStatusRules.Resolve(room, room.Schedules, now),
            CurrentSchedule = RoomStatusRules.FindActiveSchedule(room.Schedules, now),
            Schedules = room.Schedules
                .OrderBy(schedule => schedule.DayOfWeek)
                .ThenBy(schedule => schedule.StartTime)
                .ToList()
        };
    }

    private static RoomCardViewModel ToCard(Room room, DateTime now) => new()
    {
        Room = room,
        Status = RoomStatusRules.Resolve(room, room.Schedules, now),
        CurrentSchedule = RoomStatusRules.FindActiveSchedule(room.Schedules, now)
    };
}
