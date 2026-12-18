using Microsoft.EntityFrameworkCore;
using RoomRadar.Data;
using RoomRadar.Models;

namespace RoomRadar.Services;

public class CampusDatabase
{
    private readonly AppDbContext _db;

    public CampusDatabase(AppDbContext db)
    {
        _db = db;
    }

    public async Task ApplyMaintenanceAsync(string displayCode, string status, string reason, string actorEmail, string actorName, CancellationToken cancellationToken = default)
    {
        var stored = ToStoredCode(displayCode);
        var room = await _db.Rooms.FirstOrDefaultAsync(item => item.Code == stored, cancellationToken);
        if (room is null) return;

        var usable = status is "none" or "repaired" or "usable" or "available";
        var previous = room.MaintenanceStatus.ToString();
        room.MaintenanceStatus = usable
            ? RoomMaintenanceStatus.Operational
            : status == "broken" ? RoomMaintenanceStatus.Broken : RoomMaintenanceStatus.Unusable;
        _db.ChangeLogs.Add(new ChangeLog
        {
            ActorEmail = actorEmail.Trim().ToLowerInvariant(),
            ActorName = actorName,
            Area = "room",
            Summary = usable ? $"Marked {displayCode} usable." : $"Marked {displayCode} {status}. {reason}",
            OldValue = previous,
            NewValue = room.MaintenanceStatus.ToString()
        });
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<int?> AddScheduleAsync(string roomCode, int startMinutes, int endMinutes, string section, string subject, string professor, string actorEmail, DayOfWeek day = DayOfWeek.Friday, string? courseCode = null, CancellationToken cancellationToken = default)
    {
        var stored = ToStoredCode(roomCode);
        var room = await _db.Rooms.FirstOrDefaultAsync(item => item.Code == stored, cancellationToken);
        if (room is null) return null;
        var schedule = new Schedule
        {
            RoomId = room.Id,
            Subject = subject,
            CourseCode = string.IsNullOrWhiteSpace(courseCode) ? CourseCatalog.CodeFor(subject) : courseCode.Trim().ToUpperInvariant(),
            Professor = professor,
            YearSection = section,
            DayOfWeek = day,
            StartTime = TimeOnly.FromTimeSpan(TimeSpan.FromMinutes(startMinutes)),
            EndTime = TimeOnly.FromTimeSpan(TimeSpan.FromMinutes(endMinutes))
        };
        _db.Schedules.Add(schedule);
        _db.ChangeLogs.Add(new ChangeLog
        {
            ActorEmail = actorEmail.Trim().ToLowerInvariant(),
            ActorName = professor,
            Area = "schedule",
            Summary = $"Added {section} · {subject} in {roomCode}.",
            NewValue = $"{day} {startMinutes}-{endMinutes}"
        });
        await _db.SaveChangesAsync(cancellationToken);
        return schedule.Id;
    }

    public async Task UpdateScheduleAsync(int sqlId, string roomCode, int startMinutes, int endMinutes, string section, string subject, string professor, DayOfWeek day, string actorEmail, CancellationToken cancellationToken = default)
    {
        var schedule = await _db.Schedules.FirstOrDefaultAsync(item => item.Id == sqlId, cancellationToken);
        var room = await _db.Rooms.FirstOrDefaultAsync(item => item.Code == ToStoredCode(roomCode), cancellationToken);
        if (schedule is null || room is null) return;

        var previousRoom = await _db.Rooms.AsNoTracking().FirstOrDefaultAsync(item => item.Id == schedule.RoomId, cancellationToken);
        var previous = $"{ToDisplayCode(previousRoom?.Code ?? "")} {schedule.DayOfWeek} {(int)schedule.StartTime.ToTimeSpan().TotalMinutes}-{(int)schedule.EndTime.ToTimeSpan().TotalMinutes}";
        schedule.RoomId = room.Id;
        schedule.Subject = subject;
        schedule.CourseCode = string.IsNullOrWhiteSpace(schedule.CourseCode) ? CourseCatalog.CodeFor(subject) : schedule.CourseCode;
        schedule.Professor = professor;
        schedule.YearSection = section;
        schedule.DayOfWeek = day;
        schedule.StartTime = TimeOnly.FromTimeSpan(TimeSpan.FromMinutes(startMinutes));
        schedule.EndTime = TimeOnly.FromTimeSpan(TimeSpan.FromMinutes(endMinutes));
        _db.ChangeLogs.Add(new ChangeLog
        {
            ActorEmail = actorEmail.Trim().ToLowerInvariant(),
            ActorName = professor,
            Area = "schedule",
            Summary = $"Updated {section} · {subject} in {roomCode}.",
            OldValue = previous,
            NewValue = $"{ToDisplayCode(roomCode)} {day} {startMinutes}-{endMinutes}"
        });
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoveScheduleAsync(int sqlId, string actorEmail, string actorName, string summary, CancellationToken cancellationToken = default)
    {
        var schedule = await _db.Schedules.FirstOrDefaultAsync(item => item.Id == sqlId, cancellationToken);
        if (schedule is null) return;
        _db.Schedules.Remove(schedule);
        _db.ChangeLogs.Add(new ChangeLog
        {
            ActorEmail = actorEmail.Trim().ToLowerInvariant(),
            ActorName = actorName,
            Area = "schedule",
            Summary = summary,
            OldValue = $"{schedule.YearSection} · {schedule.Subject}",
            NewValue = "removed"
        });
        await _db.SaveChangesAsync(cancellationToken);
    }

    public Task<IReadOnlyList<Room_Radar_App.Models.ViewModels.TimetableSlotViewModel>> FridaySlotsAsync(string instructorName, CancellationToken cancellationToken = default) =>
        SlotsForDayAsync(DayOfWeek.Friday, instructorName, cancellationToken);

    public async Task<Room_Radar_App.Models.ViewModels.TimetableSlotViewModel?> FindSqlSlotAsync(int sqlId, string instructorName, CancellationToken cancellationToken = default)
    {
        var schedule = await _db.Schedules.AsNoTracking()
            .Include(item => item.Room)
            .FirstOrDefaultAsync(item => item.Id == sqlId, cancellationToken);
        return schedule?.Room is null ? null : MapSlot(schedule, instructorName);
    }

    public async Task<IReadOnlyList<Room_Radar_App.Models.ViewModels.TimetableSlotViewModel>> SlotsForDayAsync(DayOfWeek day, string instructorName, CancellationToken cancellationToken = default)
    {
        var rows = await _db.Schedules.AsNoTracking()
            .Include(schedule => schedule.Room)
            .Where(schedule => schedule.DayOfWeek == day && schedule.Room != null)
            .ToListAsync(cancellationToken);

        return rows
            .Select(schedule => MapSlot(schedule, instructorName))
            .Where(slot => Room_Radar_App.Models.PlaceholderFloorData.RoomCodes.Contains(slot.Room, StringComparer.OrdinalIgnoreCase))
            .ToList();
    }

    private static Room_Radar_App.Models.ViewModels.TimetableSlotViewModel MapSlot(Schedule schedule, string instructorName)
    {
        var now = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TimeZoneInfo.FindSystemTimeZoneById("Asia/Manila"));
        var nowMinutes = now.Hour * 60 + now.Minute;
        var room = ToDisplayCode(schedule.Room!.Code);
        var start = (int)schedule.StartTime.ToTimeSpan().TotalMinutes;
        var end = (int)schedule.EndTime.ToTimeSpan().TotalMinutes;
        var occurring = now.DayOfWeek == schedule.DayOfWeek && start <= nowMinutes && nowMinutes < end;
        return new Room_Radar_App.Models.ViewModels.TimetableSlotViewModel
        {
            Id = "sql-" + schedule.Id,
            Room = room,
            StartCol = (start - 420) / 30,
            SpanCols = Math.Max(1, (end - 420) / 30 - (start - 420) / 30),
            StartMinutes = start,
            EndMinutes = end,
            TimeLabel = $"{FormatClock(start)}–{FormatClock(end)}",
            DateLabel = schedule.DayOfWeek.ToString(),
            Day = schedule.DayOfWeek,
            Section = schedule.YearSection,
            Subject = schedule.Subject,
            CourseCode = string.IsNullOrWhiteSpace(schedule.CourseCode) ? CourseCatalog.CodeFor(schedule.Subject) : schedule.CourseCode,
            Faculty = schedule.Professor,
            Kind = "permanent",
            IsMine = string.Equals(schedule.Professor, instructorName, StringComparison.OrdinalIgnoreCase),
            IsNow = occurring,
            Badge = occurring ? "Now" : null
        };
    }

    public Task<string?> FindFridayClashAsync(string roomCode, int startMinutes, int endMinutes, int? excludeSqlId, CancellationToken cancellationToken = default) =>
        FindClashAsync(roomCode, DayOfWeek.Friday, startMinutes, endMinutes, excludeSqlId, cancellationToken);

    public async Task<string?> FindClashAsync(string roomCode, DayOfWeek day, int startMinutes, int endMinutes, int? excludeSqlId, CancellationToken cancellationToken = default)
    {
        var display = ToDisplayCode(roomCode);
        var room = await _db.Rooms.FirstOrDefaultAsync(item => item.Code == ToStoredCode(display), cancellationToken);
        if (room is null) return "Select a valid room on the 5th floor.";
        if (room.MaintenanceStatus is RoomMaintenanceStatus.Broken or RoomMaintenanceStatus.Unusable)
        {
            return $"{display} is marked {room.MaintenanceStatus.ToString().ToLowerInvariant()} and cannot be booked.";
        }

        var schedules = await _db.Schedules.AsNoTracking()
            .Where(item => item.RoomId == room.Id && item.DayOfWeek == day)
            .ToListAsync(cancellationToken);
        foreach (var schedule in schedules)
        {
            if (excludeSqlId == schedule.Id) continue;
            var start = (int)schedule.StartTime.ToTimeSpan().TotalMinutes;
            var end = (int)schedule.EndTime.ToTimeSpan().TotalMinutes;
            if (!ScheduleOverlap.Conflicts(startMinutes, endMinutes, start, end)) continue;
            return $"{display} is occupied on {day} by {schedule.YearSection} ({FormatClock(start)}–{FormatClock(end)}).";
        }

        return null;
    }

    public async Task PublishConfirmedAsync(Room_Radar_App.Models.PlaceholderFloorData.PublishedSchedule? slot, string actorEmail, bool createIfMissing, CancellationToken cancellationToken = default)
    {
        if (slot is null || slot.IsPending) return;
        if (slot.SqlId is int existing)
        {
            await UpdateScheduleAsync(existing, slot.Room, slot.StartMinutes, slot.EndMinutes, slot.Section, slot.Subject, slot.Faculty, slot.Day, actorEmail, cancellationToken);
            return;
        }

        if (!createIfMissing) return;

        var created = await AddScheduleAsync(slot.Room, slot.StartMinutes, slot.EndMinutes, slot.Section, slot.Subject, slot.Faculty, actorEmail, slot.Day, slot.CourseCode, cancellationToken);
        if (created is int sqlId)
        {
            Room_Radar_App.Models.PlaceholderFloorData.RememberSqlId(slot.Id, sqlId);
        }
    }

    public async Task ResetAsync(string actorEmail, string actorName, CancellationToken cancellationToken = default)
    {
        var schedules = await _db.Schedules.ToListAsync(cancellationToken);
        _db.Schedules.RemoveRange(schedules);
        var rooms = await _db.Rooms.ToListAsync(cancellationToken);
        foreach (var room in rooms)
        {
            room.MaintenanceStatus = RoomMaintenanceStatus.Operational;
        }

        _db.ChangeLogs.Add(new ChangeLog
        {
            ActorEmail = actorEmail.Trim().ToLowerInvariant(),
            ActorName = actorName,
            Area = "reset",
            Summary = $"Cleared {schedules.Count} map schedule{(schedules.Count == 1 ? "" : "s")} for the new semester and released room locks.",
            OldValue = schedules.Count.ToString(),
            NewValue = "0"
        });
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task RecordAsync(string actorEmail, string actorName, string area, string summary, CancellationToken cancellationToken = default)
    {
        _db.ChangeLogs.Add(new ChangeLog
        {
            ActorEmail = actorEmail.Trim().ToLowerInvariant(),
            ActorName = actorName,
            Area = area,
            Summary = summary
        });
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task SaveWorkflowAsync(CancellationToken cancellationToken = default)
    {
        var json = Room_Radar_App.Models.PlaceholderFloorData.ExportJson();
        var row = await _db.WorkflowStates.OrderBy(item => item.Id).FirstOrDefaultAsync(cancellationToken);
        if (row is null)
        {
            _db.WorkflowStates.Add(new WorkflowState { Json = json });
        }
        else
        {
            row.Json = json;
        }

        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task LoadWorkflowAsync(CancellationToken cancellationToken = default)
    {
        var row = await _db.WorkflowStates.AsNoTracking().OrderBy(item => item.Id).FirstOrDefaultAsync(cancellationToken);
        if (row is null || string.IsNullOrWhiteSpace(row.Json))
        {
            await SaveWorkflowAsync(cancellationToken);
        }
        else
        {
            Room_Radar_App.Models.PlaceholderFloorData.ImportJson(row.Json);
        }

        foreach (var roomState in Room_Radar_App.Models.PlaceholderFloorData.MaintenanceSnapshot())
        {
            var stored = ToStoredCode(roomState.Code);
            var room = await _db.Rooms.FirstOrDefaultAsync(item => item.Code == stored, cancellationToken);
            if (room is null) continue;
            room.MaintenanceStatus = roomState.Status switch
            {
                "broken" => RoomMaintenanceStatus.Broken,
                "unusable" => RoomMaintenanceStatus.Unusable,
                _ => RoomMaintenanceStatus.Operational
            };
        }

        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<string>> HistoryAsync(string? actorEmail, CancellationToken cancellationToken = default)
    {
        var query = _db.ChangeLogs.AsNoTracking().OrderByDescending(item => item.AtUtc).AsQueryable();
        if (!string.IsNullOrWhiteSpace(actorEmail))
        {
            var email = actorEmail.Trim().ToLowerInvariant();
            query = query.Where(item => item.ActorEmail == email);
        }

        var rows = await query.ToListAsync(cancellationToken);
        return rows.Select(item =>
        {
            var change = string.IsNullOrWhiteSpace(item.OldValue) && string.IsNullOrWhiteSpace(item.NewValue)
                ? ""
                : $" [{item.OldValue ?? "—"} → {item.NewValue ?? "—"}]";
            return $"{item.AtUtc.ToLocalTime():yyyy-MM-dd HH:mm} · {item.ActorName}: {item.Summary}{change}";
        }).ToList();
    }

    public async Task<IReadOnlyList<(string Section, string Subject)>> StoredSubjectsAsync(string professorName, CancellationToken cancellationToken = default)
    {
        var name = professorName.Trim().ToLowerInvariant();
        var rows = await _db.Schedules.AsNoTracking()
            .Where(item => item.Professor.ToLower() == name)
            .Select(item => new { item.YearSection, item.Subject })
            .ToListAsync(cancellationToken);
        return rows
            .Select(item => (item.YearSection.Trim(), item.Subject.Trim()))
            .Distinct()
            .ToList();
    }

    public static string ToDisplayCode(string storedCode)
    {
        var code = (storedCode ?? string.Empty).Trim().ToUpperInvariant();
        return code.StartsWith("SW5-") ? "S" + code["SW5-".Length..] : code;
    }

    private static string FormatClock(int minutes)
    {
        var clock = TimeOnly.FromTimeSpan(TimeSpan.FromMinutes(minutes));
        return clock.ToString("h:mm tt", System.Globalization.CultureInfo.InvariantCulture);
    }

    public static string ToStoredCode(string displayCode)
    {
        var code = (displayCode ?? string.Empty).Trim().ToUpperInvariant();
        if (code.StartsWith("SW5-")) return code;
        if (code.StartsWith('S') && code.Length == 4) return "SW5-" + code[1..];
        return code;
    }
}
