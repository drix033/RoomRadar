using System.Globalization;
using Microsoft.EntityFrameworkCore;
using RoomRadar.Data;
using RoomRadar.Models;
using RoomRadar.Models.ViewModels;
using FloorMap = Room_Radar_App.Models.ViewModels;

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
            .ToListAsync(cancellationToken);

        return rooms
            .Where(room => IsLabRoom(room.Code))
            .OrderBy(room => LabRoomOrder(room.Code))
            .Select(room => ToCard(room, now))
            .ToList();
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

    public async Task<FloorMap.StudentFloorMapViewModel> GetFloorMapAsync(
        string? selectedRoomCode,
        string? filter,
        string? day,
        string? currentFacultyName,
        CancellationToken cancellationToken = default)
    {
        var now = NowInManila();
        var selectedDay = ResolveSelectedDay(day, now);
        var activeFilter = filter?.Trim().ToLowerInvariant() switch
        {
            "available" => "available",
            "inuse" => "inuse",
            "maintenance" => "maintenance",
            _ => "all"
        };

        var rooms = await _db.Rooms
            .AsNoTracking()
            .Include(room => room.Schedules)
            .OrderBy(room => room.Code)
            .ToListAsync(cancellationToken);

        rooms = rooms
            .Where(room => IsLabRoom(room.Code))
            .OrderBy(room => LabRoomOrder(room.Code))
            .ToList();

        var chosen = rooms.FirstOrDefault(room => RoomMatches(room.Code, selectedRoomCode))
            ?? rooms.FirstOrDefault(room => DisplayCode(room.Code) == "S504")
            ?? rooms.FirstOrDefault();
        var normalizedRoom = chosen?.Code ?? string.Empty;

        var tiles = rooms
            .Select(room => BuildTile(room, normalizedRoom, activeFilter, currentFacultyName, selectedDay.Day, now))
            .ToList();

        var split = (tiles.Count + 1) / 2;
        return new FloorMap.StudentFloorMapViewModel
        {
            SelectedDay = selectedDay.Short,
            SelectedDayFullName = selectedDay.Full,
            IsLiveDay = now.DayOfWeek == selectedDay.Day,
            ActiveFilter = activeFilter,
            SnapshotTimeLabel = now.ToString("h:mm:ss tt", CultureInfo.InvariantCulture),
            AvailableCount = tiles.Count(tile => tile.Status == "available"),
            InUseCount = tiles.Count(tile => tile.Status == "inuse"),
            BrokenCount = tiles.Count(tile => tile.Status == "broken"),
            UnusableCount = tiles.Count(tile => tile.Status == "unusable"),
            LeftCorridorRooms = tiles.Take(split).ToList(),
            RightCorridorRooms = tiles.Skip(split).ToList(),
            SelectedRoom = tiles.FirstOrDefault(tile => tile.IsSelected) ?? new FloorMap.RoomTileViewModel()
        };
    }

    private static FloorMap.RoomTileViewModel BuildTile(
        Room room,
        string selectedRoomCode,
        string activeFilter,
        string? currentFacultyName,
        DayOfWeek selectedDay,
        DateTime now)
    {
        var nowTime = TimeOnly.FromDateTime(now);
        var viewingToday = now.DayOfWeek == selectedDay;
        var daySchedules = room.Schedules
            .Where(schedule => schedule.DayOfWeek == selectedDay)
            .OrderBy(schedule => schedule.StartTime)
            .ToList();

        var scheduleItems = daySchedules.Select(schedule =>
        {
            var occurring = viewingToday && schedule.StartTime <= nowTime && nowTime < schedule.EndTime;
            return new FloorMap.RoomScheduleItemViewModel
            {
                Id = schedule.Id.ToString(CultureInfo.InvariantCulture),
                TimeLabel = $"{FormatTime(schedule.StartTime)}–{FormatTime(schedule.EndTime)}",
                Section = schedule.YearSection,
                Subject = schedule.Subject,
                CourseCode = string.IsNullOrWhiteSpace(schedule.CourseCode) ? CourseCatalog.CodeFor(schedule.Subject) ?? "" : schedule.CourseCode,
                Faculty = schedule.Professor,
                Kind = "class",
                IsNow = occurring,
                Badge = occurring ? "Now" : null
            };
        }).ToList();

        string status;
        string statusLabel;
        string shortSub;
        string? untilLabel = null;
        string detailNote;
        string nextBanner;
        FloorMap.ActiveClassViewModel? currentClass = null;
        Schedule? upcoming = null;
        var visibleSchedule = (IReadOnlyList<FloorMap.RoomScheduleItemViewModel>)scheduleItems;
        var isYourClass = false;

        if (room.MaintenanceStatus == RoomMaintenanceStatus.Broken)
        {
            status = "broken";
            statusLabel = "Broken";
            shortSub = "Marked broken.";
            detailNote = "Broken rooms stay unavailable until utility staff clear the lock.";
            nextBanner = "Maintenance lock: Broken";
            visibleSchedule = Array.Empty<FloorMap.RoomScheduleItemViewModel>();
        }
        else if (room.MaintenanceStatus == RoomMaintenanceStatus.Unusable)
        {
            status = "unusable";
            statusLabel = "Unusable";
            shortSub = "Marked unusable.";
            detailNote = "Unusable rooms stay unavailable until utility staff clear the lock.";
            nextBanner = "Room unavailable";
            visibleSchedule = Array.Empty<FloorMap.RoomScheduleItemViewModel>();
        }
        else
        {
            var active = viewingToday
                ? daySchedules.FirstOrDefault(schedule => schedule.StartTime <= nowTime && nowTime < schedule.EndTime)
                : null;
            upcoming = daySchedules
                .Where(schedule => active is null || schedule.Id != active.Id)
                .Where(schedule => !viewingToday || schedule.StartTime > nowTime)
                .OrderBy(schedule => schedule.StartTime)
                .FirstOrDefault();

            if (active is not null)
            {
                status = "inuse";
                statusLabel = "In use";
                shortSub = active.Professor;
                untilLabel = $"until {FormatTime(active.EndTime)}";
                detailNote = $"{active.YearSection} · {active.Subject} ({FormatTime(active.StartTime)}–{FormatTime(active.EndTime)})";
                nextBanner = upcoming is not null
                    ? $"Next: {FormatTime(upcoming.StartTime)}–{FormatTime(upcoming.EndTime)} · {upcoming.YearSection}"
                    : $"Free after {FormatTime(active.EndTime)}";
                isYourClass = !string.IsNullOrWhiteSpace(currentFacultyName) &&
                              string.Equals(active.Professor, currentFacultyName, StringComparison.OrdinalIgnoreCase);
                currentClass = new FloorMap.ActiveClassViewModel
                {
                    Faculty = active.Professor,
                    Section = active.YearSection,
                    Subject = active.Subject,
                    CourseCode = string.IsNullOrWhiteSpace(active.CourseCode) ? CourseCatalog.CodeFor(active.Subject) ?? "" : active.CourseCode,
                    TimeRange = $"{FormatTime(active.StartTime)}–{FormatTime(active.EndTime)}"
                };
            }
            else if (!viewingToday)
            {
                status = "available";
                statusLabel = "Available";
                shortSub = upcoming is not null ? $"Next: {upcoming.Professor}" : "Open all day";
                detailNote = upcoming is not null
                    ? $"{upcoming.YearSection} · {upcoming.Subject} starts at {FormatTime(upcoming.StartTime)}."
                    : "No section is scheduled in this room on this day.";
                nextBanner = upcoming is not null
                    ? $"First: {FormatTime(upcoming.StartTime)}–{FormatTime(upcoming.EndTime)} · {upcoming.YearSection} ({upcoming.Professor})"
                    : "No classes on this day";
            }
            else
            {
                status = "available";
                statusLabel = "Available";
                shortSub = upcoming is not null
                    ? $"Next: {upcoming.Professor}"
                    : daySchedules.Count == 0 ? "Open all day" : "Free now";
                detailNote = upcoming is not null
                    ? $"Free until {FormatTime(upcoming.StartTime)}."
                    : daySchedules.Count == 0
                        ? "No section is scheduled in this room on this day."
                        : "No more section classes today.";
                nextBanner = upcoming is not null
                    ? $"Next: {FormatTime(upcoming.StartTime)}–{FormatTime(upcoming.EndTime)} · {upcoming.YearSection} ({upcoming.Professor})"
                    : "No more classes today";
            }
        }

        var isDimmed = activeFilter switch
        {
            "available" => status != "available",
            "inuse" => status != "inuse",
            "maintenance" => status is not ("broken" or "unusable"),
            _ => false
        };

        return new FloorMap.RoomTileViewModel
        {
            Code = room.Code,
            Status = status,
            StatusLabel = statusLabel,
            ShortSubtitle = shortSub,
            UntilLabel = untilLabel,
            DetailNote = detailNote,
            NextBanner = nextBanner,
            IsYourClass = isYourClass,
            IsSelected = string.Equals(room.Code, selectedRoomCode, StringComparison.OrdinalIgnoreCase),
            IsDimmed = isDimmed,
            DisplayCode = DisplayCode(room.Code),
            Spec = $"{room.Capacity} Seats · {room.Name}",
            Tag = DisplayCode(room.Code) == "S511" ? "Incomplete Equipment" : string.Empty,
            CurrentClass = currentClass,
            UpcomingClass = upcoming is null || room.MaintenanceStatus != RoomMaintenanceStatus.Operational
                ? null
                : new FloorMap.ActiveClassViewModel
                {
                    Faculty = upcoming.Professor,
                    Section = upcoming.YearSection,
                    Subject = upcoming.Subject,
                    CourseCode = string.IsNullOrWhiteSpace(upcoming.CourseCode) ? CourseCatalog.CodeFor(upcoming.Subject) ?? "" : upcoming.CourseCode,
                    TimeRange = $"{FormatTime(upcoming.StartTime)}–{FormatTime(upcoming.EndTime)}"
                },
            Schedule = visibleSchedule
        };
    }

    /// <summary>
    /// Lecture and hands-on labs, in the drawn floor order.
    /// S505, S506, and the faculty areas are not labs.
    /// </summary>
    private static readonly string[] LabRoomCodes = ["S511", "S510", "S508", "S501", "S502", "S503", "S504"];

    private static bool IsLabRoom(string code) =>
        LabRoomCodes.Contains(DisplayCode(code), StringComparer.OrdinalIgnoreCase);

    private static int LabRoomOrder(string code)
    {
        var index = Array.FindIndex(LabRoomCodes, item => string.Equals(item, DisplayCode(code), StringComparison.OrdinalIgnoreCase));
        return index < 0 ? int.MaxValue : index;
    }

    private static string DisplayCode(string code)
    {
        const string prefix = "SW5-";
        return code.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)
            ? "S" + code[prefix.Length..]
            : code;
    }

    private static bool RoomMatches(string code, string? selected) =>
        !string.IsNullOrWhiteSpace(selected) &&
        (string.Equals(code, selected.Trim(), StringComparison.OrdinalIgnoreCase) ||
         string.Equals(DisplayCode(code), selected.Trim(), StringComparison.OrdinalIgnoreCase));

    private static string FormatTime(TimeOnly time) =>
        time.ToString("h:mm tt", CultureInfo.InvariantCulture);

    private static (string Short, string Full, DayOfWeek Day) ResolveSelectedDay(string? day, DateTime now)
    {
        var known = new (string Short, string Full, DayOfWeek Day)[]
        {
            ("Mon", "Monday", DayOfWeek.Monday),
            ("Tue", "Tuesday", DayOfWeek.Tuesday),
            ("Wed", "Wednesday", DayOfWeek.Wednesday),
            ("Thu", "Thursday", DayOfWeek.Thursday),
            ("Fri", "Friday", DayOfWeek.Friday),
            ("Sat", "Saturday", DayOfWeek.Saturday)
        };

        if (!string.IsNullOrWhiteSpace(day))
        {
            foreach (var entry in known)
            {
                if (string.Equals(entry.Short, day.Trim(), StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(entry.Full, day.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    return entry;
                }
            }
        }

        foreach (var entry in known)
        {
            if (entry.Day == now.DayOfWeek)
            {
                return entry;
            }
        }

        return ("Fri", "Friday", DayOfWeek.Friday);
    }

    private static RoomCardViewModel ToCard(Room room, DateTime now) => new()
    {
        Room = room,
        Status = RoomStatusRules.Resolve(room, room.Schedules, now),
        CurrentSchedule = RoomStatusRules.FindActiveSchedule(room.Schedules, now)
    };
}
