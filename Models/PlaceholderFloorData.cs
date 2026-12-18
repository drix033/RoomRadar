using System.Globalization;
using System.Text.Json;
using Room_Radar_App.Models.ViewModels;

namespace Room_Radar_App.Models;

/// <summary>
/// Thread-safe in-memory placeholder store for the South Wing 5th Floor lecture labs.
/// beadle requests, and role assignments until BE-001/BE-003/BE-006 database services are wired.
/// </summary>
public static class PlaceholderFloorData
{
    private static readonly object SyncRoot = new();
    private static readonly TimeZoneInfo ManilaTimeZone = ResolveManilaTimeZone();
    private static bool sampleDatesAligned;
    public static readonly string[] RoomCodes = ["S501", "S502", "S503", "S504", "S508", "S510", "S511"];
    private static readonly string[] LeftCodes = ["S501", "S502", "S503"];
    private static readonly string[] RightCodes = ["S504", "S508", "S510", "S511"];

    private sealed class RoomMaintRecord
    {
        public string Code { get; set; } = string.Empty;
        public string MaintenanceStatus { get; set; } = "none";
        public string MaintenanceNote { get; set; } = string.Empty;
    }

    private sealed class ScheduleRecord
    {
        public string Id { get; set; } = string.Empty;
        public string Room { get; set; } = string.Empty;
        public int StartCol { get; set; }
        public int SpanCols { get; set; }
        public int StartMin { get; set; }
        public int EndMin { get; set; }
        public string StartTimeLabel { get; set; } = string.Empty;
        public string EndTimeLabel { get; set; } = string.Empty;
        public string TimeLabel { get; set; } = string.Empty;
        public string Section { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string? CourseCode { get; set; }
        public string Faculty { get; set; } = string.Empty;
        public string Kind { get; set; } = "permanent";
        public bool IsNow { get; set; }
        public bool IsPending { get; set; }
        public string? Badge { get; set; }
        public string? DateLabel { get; set; }
        public int? SqlId { get; set; }
    }

    public sealed class PublishedSchedule
    {
        public string Id { get; init; } = string.Empty;
        public int? SqlId { get; init; }
        public string Room { get; init; } = string.Empty;
        public int StartMinutes { get; init; }
        public int EndMinutes { get; init; }
        public string Section { get; init; } = string.Empty;
        public string Subject { get; init; } = string.Empty;
        public string? CourseCode { get; init; }
        public string Faculty { get; init; } = string.Empty;
        public DayOfWeek Day { get; init; } = DayOfWeek.Friday;
        public bool IsPending { get; init; }
    }

    private sealed class RequestSlot
    {
        public string Room { get; set; } = string.Empty;
        public string DateLabel { get; set; } = string.Empty;
        public int StartCol { get; set; }
        public int SpanCols { get; set; }
        public int StartMin { get; set; }
        public int EndMin { get; set; }
        public string StartTimeLabel { get; set; } = string.Empty;
        public string EndTimeLabel { get; set; } = string.Empty;
        public string TimeLabel { get; set; } = string.Empty;
    }

    private sealed class RoomRequestRecord
    {
        public string Id { get; set; } = string.Empty;
        public string Kind { get; set; } = "room_booking";
        public string Status { get; set; } = "pending_professor";
        public string? LinkedScheduleId { get; set; }
        public string Section { get; set; } = "BSIT31D";
        public string Subject { get; set; } = "Web Development";
        public string Faculty { get; set; } = "Prof. D. Reyes";
        public string RequesterName { get; set; } = "Maria Lopez";
        public string CreatedAt { get; set; } = "Just now";
        public string Description { get; set; } = string.Empty;
        public string? HandoverEmail { get; set; }
        public RequestSlot? Option1 { get; set; }
        public RequestSlot? Option2 { get; set; }
    }

    private static readonly Dictionary<string, RoomMaintRecord> Rooms = new(StringComparer.OrdinalIgnoreCase)
    {
        ["S501"] = new() { Code = "S501", MaintenanceStatus = "none", MaintenanceNote = "" },
        ["S502"] = new() { Code = "S502", MaintenanceStatus = "none", MaintenanceNote = "" },
        ["S503"] = new() { Code = "S503", MaintenanceStatus = "none", MaintenanceNote = "" },
        ["S504"] = new() { Code = "S504", MaintenanceStatus = "none", MaintenanceNote = "" },
        ["S508"] = new() { Code = "S508", MaintenanceStatus = "unusable", MaintenanceNote = "Marked unusable." },
        ["S510"] = new() { Code = "S510", MaintenanceStatus = "none", MaintenanceNote = "" },
        ["S511"] = new() { Code = "S511", MaintenanceStatus = "none", MaintenanceNote = "" }
    };

    private static readonly List<ScheduleRecord> Schedules =
    [
        new() { Id = "sch-1", Room = "S501", StartCol = 2, SpanCols = 6, StartMin = 480, EndMin = 660, StartTimeLabel = "8:00 AM", EndTimeLabel = "11:00 AM", TimeLabel = "8:00 AM–11:00 AM", Section = "BSCS11N", Subject = "Computer Programming 1", Faculty = "Prof. L. Cruz", Kind = "permanent" },
        new() { Id = "sch-2", Room = "S501", StartCol = 12, SpanCols = 6, StartMin = 780, EndMin = 960, StartTimeLabel = "1:00 PM", EndTimeLabel = "4:00 PM", TimeLabel = "1:00–4:00 PM", Section = "BSIT22N", Subject = "Database Systems", Faculty = "Prof. M. Santos", Kind = "permanent", IsNow = true, Badge = "Now" },
        new() { Id = "sch-3", Room = "S501", StartCol = 20, SpanCols = 4, StartMin = 1020, EndMin = 1140, StartTimeLabel = "5:00 PM", EndTimeLabel = "7:00 PM", TimeLabel = "5:00–7:00 PM", Section = "BSIT41N", Subject = "Capstone Project 2", Faculty = "Prof. R. Diaz", Kind = "permanent" },

        new() { Id = "sch-4", Room = "S502", StartCol = 2, SpanCols = 4, StartMin = 480, EndMin = 600, StartTimeLabel = "8:00 AM", EndTimeLabel = "10:00 AM", TimeLabel = "8:00 AM–10:00 AM", Section = "BSCS12N", Subject = "Discrete Structures", Faculty = "Prof. A. Torres", Kind = "permanent" },
        new() { Id = "sch-5", Room = "S502", StartCol = 14, SpanCols = 4, StartMin = 840, EndMin = 960, StartTimeLabel = "2:00 PM", EndTimeLabel = "4:00 PM", TimeLabel = "2:00–4:00 PM", Section = "BSCS21N", Subject = "Algorithms", Faculty = "Prof. P. Garcia", Kind = "onetime", IsPending = true, Badge = "Pending", DateLabel = "Fri, Dec 4" },
        new() { Id = "sch-6", Room = "S502", StartCol = 22, SpanCols = 4, StartMin = 1080, EndMin = 1200, StartTimeLabel = "6:00 PM", EndTimeLabel = "8:00 PM", TimeLabel = "6:00–8:00 PM", Section = "BSIT31D", Subject = "Web Development", Faculty = "Prof. D. Reyes", Kind = "onetime", DateLabel = "Fri, Dec 4" },

        new() { Id = "sch-7", Room = "S503", StartCol = 4, SpanCols = 6, StartMin = 540, EndMin = 720, StartTimeLabel = "9:00 AM", EndTimeLabel = "12:00 PM", TimeLabel = "9:00 AM–12:00 PM", Section = "BSIT12N", Subject = "Introduction to Computing", Faculty = "Prof. C. Mendoza", Kind = "permanent" },
        new() { Id = "sch-8", Room = "S503", StartCol = 14, SpanCols = 6, StartMin = 840, EndMin = 1020, StartTimeLabel = "2:00 PM", EndTimeLabel = "5:00 PM", TimeLabel = "2:00–5:00 PM", Section = "BSCS31N", Subject = "Operating Systems", Faculty = "Prof. E. Villanueva", Kind = "permanent", IsNow = true, Badge = "Now" },

        new() { Id = "sch-9", Room = "S504", StartCol = 6, SpanCols = 4, StartMin = 600, EndMin = 720, StartTimeLabel = "10:00 AM", EndTimeLabel = "12:00 PM", TimeLabel = "10:00 AM–12:00 PM", Section = "BSCS21N", Subject = "Algorithms", Faculty = "Prof. P. Garcia", Kind = "permanent" },
        new() { Id = "sch-10", Room = "S504", StartCol = 16, SpanCols = 4, StartMin = 900, EndMin = 1020, StartTimeLabel = "3:00 PM", EndTimeLabel = "5:00 PM", TimeLabel = "3:00–5:00 PM", Section = "BSIT31D", Subject = "Web Development", Faculty = "Prof. D. Reyes", Kind = "permanent", IsNow = true, Badge = "Now" },
        new() { Id = "sch-11", Room = "S504", StartCol = 22, SpanCols = 6, StartMin = 1080, EndMin = 1260, StartTimeLabel = "6:00 PM", EndTimeLabel = "9:00 PM", TimeLabel = "6:00–9:00 PM", Section = "BSCS21N", Subject = "Data Structures", Faculty = "Prof. P. Garcia", Kind = "onetime", Badge = "Moved", DateLabel = "Fri, Dec 4" },

        new() { Id = "sch-12", Room = "S510", StartCol = 18, SpanCols = 4, StartMin = 960, EndMin = 1080, StartTimeLabel = "4:00 PM", EndTimeLabel = "6:00 PM", TimeLabel = "4:00–6:00 PM", Section = "BSIT31D", Subject = "Web Development (Makeup)", Faculty = "Prof. D. Reyes", Kind = "onetime", IsPending = true, Badge = "Pending (Opt 1)", DateLabel = "Fri, Dec 4" },
        new() { Id = "sch-13", Room = "S510", StartCol = 24, SpanCols = 4, StartMin = 1140, EndMin = 1260, StartTimeLabel = "7:00 PM", EndTimeLabel = "9:00 PM", TimeLabel = "7:00–9:00 PM", Section = "BSIT32N", Subject = "Information Assurance", Faculty = "Prof. K. Lim", Kind = "permanent" }
    ];

    private static readonly List<RoomRequestRecord> Requests =
    [
        new()
        {
            Id = "req-init-1",
            Kind = "room_booking",
            Status = "pending_professor",
            LinkedScheduleId = "sch-12",
            Section = "BSIT31D",
            Subject = "Web Development (Makeup)",
            Faculty = "Prof. D. Reyes",
            RequesterName = "Maria Lopez",
            CreatedAt = "10m ago",
            Description = "Opt 1: S510 · Fri, Dec 4 · 4:00–6:00 PM | Opt 2: S502 · Fri, Dec 4 · 10:00 AM–12:00 PM",
            Option1 = new() { Room = "S510", DateLabel = "Fri, Dec 4", StartCol = 18, SpanCols = 4, StartMin = 960, EndMin = 1080, StartTimeLabel = "4:00 PM", EndTimeLabel = "6:00 PM", TimeLabel = "4:00–6:00 PM" },
            Option2 = new() { Room = "S502", DateLabel = "Fri, Dec 4", StartCol = 6, SpanCols = 4, StartMin = 600, EndMin = 720, StartTimeLabel = "10:00 AM", EndTimeLabel = "12:00 PM", TimeLabel = "10:00 AM–12:00 PM" }
        },
        new()
        {
            Id = "req-init-2",
            Kind = "room_booking",
            Status = "pending_professor",
            LinkedScheduleId = "sch-5",
            Section = "BSCS21N",
            Subject = "Algorithms",
            Faculty = "Prof. P. Garcia",
            RequesterName = "Juan Cruz",
            CreatedAt = "1h ago",
            Description = "S502 · Fri, Dec 4 · 2:00–4:00 PM (Algorithms)",
            Option1 = new() { Room = "S502", DateLabel = "Fri, Dec 4", StartCol = 14, SpanCols = 4, StartMin = 840, EndMin = 960, StartTimeLabel = "2:00 PM", EndTimeLabel = "4:00 PM", TimeLabel = "2:00–4:00 PM" }
        },
        new()
        {
            Id = "req-init-3",
            Kind = "handover",
            Status = "pending_professor",
            Section = "BSIT31D",
            Subject = "Web Development",
            Faculty = "Prof. D. Reyes",
            RequesterName = "Maria Lopez",
            CreatedAt = "Yesterday",
            HandoverEmail = "ana.reyes@iskolarngbayan.pup.edu.ph",
            Description = "Transfer BSIT31D beadle role to ana.reyes@iskolarngbayan.pup.edu.ph."
        },
        new()
        {
            Id = "req-init-5",
            Kind = "room_booking",
            Status = "approved",
            LinkedScheduleId = "sch-6",
            Section = "BSIT31D",
            Subject = "Web Development",
            Faculty = "Prof. D. Reyes",
            RequesterName = "Maria Lopez",
            CreatedAt = "Yesterday",
            Description = "S502 · Fri, Dec 4 · 6:00–8:00 PM (Confirmed)",
            Option1 = new() { Room = "S502", DateLabel = "Fri, Dec 4", StartCol = 22, SpanCols = 4, StartMin = 1080, EndMin = 1200, StartTimeLabel = "6:00 PM", EndTimeLabel = "8:00 PM", TimeLabel = "6:00–8:00 PM" }
        },
        new()
        {
            Id = "req-init-6",
            Kind = "room_booking",
            Status = "rejected",
            Section = "BSIT31D",
            Subject = "Web Development",
            Faculty = "Prof. D. Reyes",
            RequesterName = "Maria Lopez",
            CreatedAt = "3d ago",
            Description = "S501 · Thu, Dec 3 · 1:00–3:00 PM (Declined by Prof. D. Reyes)",
            Option1 = new() { Room = "S501", DateLabel = "Thu, Dec 3", StartCol = 12, SpanCols = 4, StartMin = 780, EndMin = 900, StartTimeLabel = "1:00 PM", EndTimeLabel = "3:00 PM", TimeLabel = "1:00–3:00 PM" }
        }
    ];

    private static readonly List<BeadleAssignmentViewModel> Beadles =
    [
        new() { Id = 1, Email = "maria.lopez@iskolarngbayan.pup.edu.ph", Name = "Maria Lopez", Section = "BSIT31D", Subject = "Web Development", Status = "Active", StatusClass = "status-available", ActionLabel = "Remove" },
        new() { Id = 2, Email = "juan.cruz@iskolarngbayan.pup.edu.ph", Name = "Juan Cruz", Section = "BSCS21N", Subject = "Algorithms", Status = "Active", StatusClass = "status-available", ActionLabel = "Remove" },
        new() { Id = 3, Email = "ana.reyes@iskolarngbayan.pup.edu.ph", Name = "ana.reyes@iskolarngbayan.pup.edu.ph", Section = "BSCS21N", Subject = "Data Structures", Status = "Invite pending", StatusClass = "status-broken", ActionLabel = "Cancel" }
    ];

    private static TimeZoneInfo ResolveManilaTimeZone()
    {
        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById("Asia/Manila");
        }
        catch (TimeZoneNotFoundException)
        {
            return TimeZoneInfo.CreateCustomTimeZone("Asia/Manila", TimeSpan.FromHours(8), "Philippine Time", "Philippine Time");
        }
    }

    private static DateTime NowInManila() =>
        TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, ManilaTimeZone);

    private static string FormatClock(DateTime now) =>
        now.ToString("h:mm:ss tt", CultureInfo.InvariantCulture);

    public static (string Short, string Full, DayOfWeek Day) SelectedDay(string? day) =>
        ResolveSelectedDay(day, NowInManila());

    private static (string Short, string Full, DayOfWeek Day) ResolveSelectedDay(string? day, DateTime now)
    {
        var requested = day?.Trim();
        var known = new (string Short, string Full, DayOfWeek Day)[]
        {
            ("Mon", "Monday", DayOfWeek.Monday),
            ("Tue", "Tuesday", DayOfWeek.Tuesday),
            ("Wed", "Wednesday", DayOfWeek.Wednesday),
            ("Thu", "Thursday", DayOfWeek.Thursday),
            ("Fri", "Friday", DayOfWeek.Friday),
            ("Sat", "Saturday", DayOfWeek.Saturday)
        };

        if (!string.IsNullOrWhiteSpace(requested))
        {
            foreach (var entry in known)
            {
                if (string.Equals(entry.Short, requested, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(entry.Full, requested, StringComparison.OrdinalIgnoreCase))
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

    public readonly record struct PendingBooking(string Room, int StartMinutes, int EndMinutes, DayOfWeek Day);

    public static DayOfWeek DayOfLabel(string? label) => WeekdayOfLabel(label) ?? DayOfWeek.Friday;

    public static PendingBooking? ReadPendingOption(string? requestId, int option)
    {
        if (string.IsNullOrWhiteSpace(requestId)) return null;
        lock (SyncRoot)
        {
            var request = Requests.FirstOrDefault(item => item.Id == requestId && item.Status == "pending_professor");
            if (request is null || request.Kind == "handover") return null;
            var chosen = option == 2 && request.Option2 is not null ? request.Option2 : request.Option1;
            return chosen is null ? null : new PendingBooking(chosen.Room, chosen.StartMin, chosen.EndMin, DayOfLabel(chosen.DateLabel));
        }
    }

    private static DayOfWeek? WeekdayOfLabel(string? label)
    {
        if (string.IsNullOrWhiteSpace(label))
        {
            return null;
        }

        var prefix = label.Split(',')[0].Trim();
        return prefix switch
        {
            "Mon" => DayOfWeek.Monday,
            "Tue" => DayOfWeek.Tuesday,
            "Wed" => DayOfWeek.Wednesday,
            "Thu" => DayOfWeek.Thursday,
            "Fri" => DayOfWeek.Friday,
            "Sat" => DayOfWeek.Saturday,
            "Sun" => DayOfWeek.Sunday,
            _ => null
        };
    }

    private static bool AppliesToDay(ScheduleRecord schedule, DayOfWeek day)
    {
        if (string.Equals(schedule.Kind, "permanent", StringComparison.OrdinalIgnoreCase))
        {
            return day == DayOfWeek.Friday;
        }

        return WeekdayOfLabel(schedule.DateLabel) == day;
    }

    private static bool IsOccurringNow(ScheduleRecord schedule, DateTime now, DayOfWeek selectedDay)
    {
        if (schedule.IsPending || now.DayOfWeek != selectedDay || !AppliesToDay(schedule, selectedDay))
        {
            return false;
        }

        var minutes = now.Hour * 60 + now.Minute;
        return schedule.StartMin <= minutes && minutes < schedule.EndMin;
    }

    private static string UpcomingFridayLabel(DateTime now)
    {
        var delta = ((int)DayOfWeek.Friday - (int)now.DayOfWeek + 7) % 7;
        return now.Date.AddDays(delta).ToString("ddd, MMM d", CultureInfo.InvariantCulture);
    }

    private static void AlignSampleDates(DateTime now)
    {
        if (sampleDatesAligned)
        {
            return;
        }

        var friday = UpcomingFridayLabel(now);
        foreach (var schedule in Schedules)
        {
            if (!string.IsNullOrWhiteSpace(schedule.DateLabel) &&
                schedule.DateLabel.StartsWith("Fri", StringComparison.OrdinalIgnoreCase))
            {
                schedule.DateLabel = friday;
            }
        }

        foreach (var request in Requests)
        {
            if (request.Option1 is not null &&
                request.Option1.DateLabel.StartsWith("Fri", StringComparison.OrdinalIgnoreCase))
            {
                request.Option1.DateLabel = friday;
            }

            if (request.Option2 is not null &&
                request.Option2.DateLabel.StartsWith("Fri", StringComparison.OrdinalIgnoreCase))
            {
                request.Option2.DateLabel = friday;
            }

            if (!string.IsNullOrWhiteSpace(request.Description))
            {
                request.Description = request.Description
                    .Replace("Fri, Dec 4", friday, StringComparison.Ordinal);
            }
        }

        sampleDatesAligned = true;
    }

    private static List<DateChoiceViewModel> BuildDateChoices(DateTime now)
    {
        var choices = new List<DateChoiceViewModel>();
        for (var cursor = now.Date; choices.Count < 12; cursor = cursor.AddDays(1))
        {
            if (cursor.DayOfWeek == DayOfWeek.Sunday)
            {
                continue;
            }

            choices.Add(new DateChoiceViewModel
            {
                Key = cursor.ToString("ddd, MMM d", CultureInfo.InvariantCulture),
                WeekLabel = choices.Count < 6 ? "This week" : "Next week",
                DayShort = cursor.ToString("ddd", CultureInfo.InvariantCulture),
                DayNum = cursor.Day.ToString(CultureInfo.InvariantCulture)
            });
        }

        return choices;
    }

    public static IReadOnlyList<TimeOptionViewModel> GetThirtyMinuteTimeOptions()
    {
        var list = new List<TimeOptionViewModel>();
        for (var m = 450; m <= 1260; m += m == 450 ? 30 : 60)
        {
            list.Add(new TimeOptionViewModel
            {
                Minutes = m,
                Label = FormatMinutesToTimeLabel(m)
            });
        }
        return list;
    }

    public static string FormatMinutesToTimeLabel(int totalMinutes)
    {
        var h24 = totalMinutes / 60;
        var mins = totalMinutes % 60;
        var period = h24 >= 12 ? "PM" : "AM";
        var h12 = h24 == 0 ? 12 : h24 > 12 ? h24 - 12 : h24;
        return $"{h12}:{mins:D2} {period}";
    }

    private static int MinutesToGridCol(int totalMinutes) => (totalMinutes - 420) / 30;

    public static StudentFloorMapViewModel BuildStudentFloorMap(
        string? selectedRoomCode,
        string? filter,
        string? day,
        string? currentFacultyName = null)
    {
        lock (SyncRoot)
        {
            var now = NowInManila();
            AlignSampleDates(now);
            var selectedDay = ResolveSelectedDay(day, now);
            var normalizedFilter = NormalizeFilter(filter);
            var requestedRoom = (selectedRoomCode ?? string.Empty).Trim().ToUpperInvariant();
            var normalizedRoom = LeftCodes.Concat(RightCodes).Contains(requestedRoom, StringComparer.OrdinalIgnoreCase)
                ? requestedRoom
                : "S504";

            var allTiles = new Dictionary<string, RoomTileViewModel>(StringComparer.OrdinalIgnoreCase);
            foreach (var code in LeftCodes.Concat(RightCodes))
            {
                allTiles[code] = BuildRoomTileUnlocked(code, normalizedRoom, normalizedFilter, currentFacultyName, selectedDay.Day, now);
            }

            var allList = allTiles.Values.ToList();
            return new StudentFloorMapViewModel
            {
                SelectedDay = selectedDay.Short,
                SelectedDayFullName = selectedDay.Full,
                IsLiveDay = now.DayOfWeek == selectedDay.Day,
                ActiveFilter = normalizedFilter,
                SnapshotTimeLabel = FormatClock(now),
                AvailableCount = allList.Count(r => r.Status == "available"),
                InUseCount = allList.Count(r => r.Status == "inuse"),
                BrokenCount = allList.Count(r => r.Status == "broken"),
                UnusableCount = allList.Count(r => r.Status == "unusable"),
                LeftCorridorRooms = LeftCodes.Select(c => allTiles[c]).ToList(),
                RightCorridorRooms = RightCodes.Select(c => allTiles[c]).ToList(),
                SelectedRoom = allTiles[normalizedRoom]
            };
        }
    }

    public static InstructorViewModels BuildInstructorDashboard(
        string instructorName,
        string? tab,
        string? filter,
        string? room,
        string? scheduleId,
        string? editId,
        string? prefillRoom = null,
        string? day = null,
        IReadOnlyCollection<(string Section, string Subject)>? storedSubjects = null)
    {
        lock (SyncRoot)
        {
            var normalizedTab = tab?.Trim().ToLowerInvariant() switch
            {
                "schedule" or "schedules" or "add" => tab.Trim().ToLowerInvariant() == "add" ? "add" : "schedules",
                "inbox" => "inbox",
                "beadles" => "beadles",
                "history" => "history",
                "status" => "status",
                _ => "status"
            };

            var now = NowInManila();
            AlignSampleDates(now);
            var floorMap = BuildStudentFloorMap(room, filter, string.IsNullOrWhiteSpace(day) ? "Fri" : day, instructorName);
            var floorSchedules = Schedules
                .OrderBy(s => s.Room)
                .ThenBy(s => s.StartCol)
                .Select(s => new TimetableSlotViewModel
                {
                    Id = s.Id,
                    Room = s.Room,
                    StartCol = s.StartCol,
                    SpanCols = s.SpanCols,
                    StartMinutes = s.StartMin,
                    EndMinutes = s.EndMin,
                    TimeLabel = s.TimeLabel,
                    DateLabel = s.DateLabel ?? "Friday",
                    Section = s.Section,
                    Subject = s.Subject,
                    CourseCode = CourseCodeFor(s.CourseCode, s.Subject),
                    Faculty = s.Faculty,
                    Kind = s.Kind,
                    IsMine = string.Equals(s.Faculty, instructorName, StringComparison.OrdinalIgnoreCase),
                    IsPending = s.IsPending,
                    IsNow = IsOccurringNow(s, now, DayOfWeek.Friday),
                    Badge = IsOccurringNow(s, now, DayOfWeek.Friday) ? "Now" : s.Badge
                })
                .ToList();

            var selectedSched = !string.IsNullOrWhiteSpace(scheduleId)
                ? floorSchedules.FirstOrDefault(s => s.Id == scheduleId)
                : floorSchedules.FirstOrDefault(s => s.IsMine && s.IsNow && !s.IsPending)
                    ?? floorSchedules.FirstOrDefault(s => s.IsMine && !s.IsPending);

            var editingSched = !string.IsNullOrWhiteSpace(editId)
                ? floorSchedules.FirstOrDefault(s => s.Id == editId && s.IsMine && !s.IsPending)
                : null;

            var owned = OwnedSubjectChoices(instructorName, storedSubjects);
            bool Owns(string section, string subject) =>
                owned.Any(item => string.Equals(item.Section, section, StringComparison.OrdinalIgnoreCase) &&
                                  string.Equals(item.Subject, subject, StringComparison.OrdinalIgnoreCase));

            var inbox = Requests
                .Where(r => r.Status == "pending_professor" && Owns(r.Section, r.Subject))
                .Select(r => new PendingInboxRequestViewModel
                {
                    Id = r.Id,
                    Kind = r.Kind,
                    Section = r.Section,
                    Subject = r.Subject,
                    RequesterName = r.RequesterName,
                    CreatedAt = r.CreatedAt,
                    Description = r.Description,
                    HandoverEmail = r.HandoverEmail,
                    Option1 = r.Option1 is null ? null : new RequestOptionSlotViewModel
                    {
                        OptionNumber = 1,
                        Room = r.Option1.Room,
                        DateLabel = r.Option1.DateLabel,
                        TimeLabel = r.Option1.TimeLabel,
                        ConflictMessage = CheckConflictUnlocked(r.Option1.Room, r.Option1.DateLabel, r.Option1.StartMin, r.Option1.EndMin, r.LinkedScheduleId)
                    },
                    Option2 = r.Option2 is null ? null : new RequestOptionSlotViewModel
                    {
                        OptionNumber = 2,
                        Room = r.Option2.Room,
                        DateLabel = r.Option2.DateLabel,
                        TimeLabel = r.Option2.TimeLabel,
                        ConflictMessage = CheckConflictUnlocked(r.Option2.Room, r.Option2.DateLabel, r.Option2.StartMin, r.Option2.EndMin, r.LinkedScheduleId)
                    }
                })
                .ToList();

            return new InstructorViewModels
            {
                InstructorName = instructorName,
                ActiveTab = normalizedTab,
                PendingInboxCount = inbox.Count,
                AvailableRoomCodes = RoomCodes,
                TimeOptions = GetThirtyMinuteTimeOptions(),
                FloorMap = floorMap,
                FloorSchedules = floorSchedules,
                SelectedSchedule = selectedSched,
                EditingScheduleId = editingSched?.Id,
                AddForm = new InstructorAddScheduleForm
                {
                    Room = !string.IsNullOrWhiteSpace(prefillRoom) && RoomCodes.Contains(prefillRoom, StringComparer.OrdinalIgnoreCase) ? prefillRoom.ToUpperInvariant() : "S510",
                    Professor = instructorName
                },
                EditForm = editingSched is null
                    ? new InstructorEditScheduleForm()
                    : new InstructorEditScheduleForm
                    {
                        ScheduleId = editingSched.Id,
                        Room = editingSched.Room,
                        StartMinutes = editingSched.StartMinutes,
                        EndMinutes = editingSched.EndMinutes,
                        ScheduleType = editingSched.Kind
                    },
                InboxRequests = inbox,
                Beadles = Beadles
                .Where(b => Owns(b.Section, b.Subject))
                .Select(b => new BeadleAssignmentViewModel
                {
                    Id = b.Id,
                    Name = b.Name,
                    Email = b.Email,
                    Section = b.Section,
                    Subject = b.Subject,
                    CourseCode = CourseCodeFor(null, b.Subject) ?? string.Empty,
                    Status = b.Status,
                    StatusClass = b.StatusClass,
                    ActionLabel = b.ActionLabel
                }).ToList(),
                OwnedSubjects = owned,
                InviteBeadleForm = new InviteBeadleForm()
            };
        }
    }

    public static BeadleViewModels BuildBeadleDashboard(string beadleName, string? tab)
    {
        lock (SyncRoot)
        {
            AlignSampleDates(NowInManila());
            var normalizedTab = tab?.Trim().ToLowerInvariant() switch
            {
                "request" or "schedule" => "schedule",
                "status" or "requests" => "requests",
                "handover" => "handover",
                _ => "schedule"
            };

            var assignments = AssignmentsFor(beadleName);
            var primary = assignments.FirstOrDefault();
            var sectionSchedules = Schedules
                .Where(s => assignments.Any(item =>
                    string.Equals(s.Section, item.Section, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(s.Subject, item.Subject, StringComparison.OrdinalIgnoreCase)))
                .OrderBy(s => s.StartCol)
                .Select(s => new BeadleSectionScheduleViewModel
                {
                    Room = s.Room,
                    TimeLabel = s.TimeLabel,
                    Subject = s.Subject,
                    Faculty = s.Faculty,
                    DateLabel = s.DateLabel ?? "Friday",
                    Kind = s.Kind,
                    IsPending = s.IsPending,
                    StatusLabel = s.IsPending ? (s.Badge ?? "Pending Approval") : "Confirmed"
                })
                .ToList();

            var submitted = Requests
                .Where(r => SamePerson(r.RequesterName, beadleName))
                .Select(r =>
                {
                    var isRejected = r.Status == "rejected";
                    var stage = r.Status == "pending_professor" ? 1 : r.Status == "pending_utility" ? 2 : 3;
                    return new BeadleRequestTrackerViewModel
                    {
                        Id = r.Id,
                        Subject = r.Subject,
                        Section = r.Section,
                        Description = r.Description,
                        Status = r.Status,
                        StageIndex = stage,
                        IsRejected = isRejected,
                        StatusBadgeText = isRejected ? "Declined" : r.Status == "approved" ? "Confirmed" : r.Status == "pending_utility" ? "At Utility" : "At Instructor",
                        StatusBadgeClass = isRejected ? "status-inuse" : r.Status == "approved" ? "status-available" : "status-broken"
                    };
                })
                .ToList();

            return new BeadleViewModels
            {
                BeadleName = beadleName,
                Section = primary?.Section ?? "No assignment",
                Subject = primary?.Subject ?? "",
                InstructorName = primary is null ? "" : FacultyFor(primary.Section, primary.Subject),
                AssignedSubjects = assignments.Select(item => new SubjectChoiceViewModel
                {
                    Key = SubjectKey(item.Section, item.Subject),
                    Section = item.Section,
                    Subject = item.Subject
                }).ToList(),
                ActiveTab = normalizedTab,
                PendingRequestCount = submitted.Count(r => r.Status.StartsWith("pending", StringComparison.Ordinal)),
                RoomChoices = RoomCodes.Select(code =>
                {
                    var maint = Rooms[code];
                    var locked = maint.MaintenanceStatus is "broken" or "unusable";
                    return new RoomChoiceViewModel
                    {
                        Code = code,
                        IsLocked = locked,
                        LockLabel = locked ? maint.MaintenanceStatus : null
                    };
                }).ToList(),
                TimeOptions = GetThirtyMinuteTimeOptions(),
                DateChoices = BuildDateChoices(NowInManila()),
                SectionSchedules = sectionSchedules,
                FloorSchedules = Schedules
                    .OrderBy(s => s.Room)
                    .ThenBy(s => s.StartCol)
                    .Select(s => new TimetableSlotViewModel
                    {
                        Id = s.Id,
                        Room = s.Room,
                        StartCol = s.StartCol,
                        SpanCols = s.SpanCols,
                        StartMinutes = s.StartMin,
                        EndMinutes = s.EndMin,
                        TimeLabel = s.TimeLabel,
                        DateLabel = s.DateLabel ?? "Friday",
                        Section = s.Section,
                        Subject = s.Subject,
                        CourseCode = CourseCodeFor(s.CourseCode, s.Subject),
                        Faculty = s.Faculty,
                        Kind = s.Kind,
                        IsPending = s.IsPending,
                        IsNow = IsOccurringNow(s, NowInManila(), DayOfWeek.Friday),
                        Badge = s.Badge
                    })
                    .ToList(),
                SubmittedRequests = submitted
            };
        }
    }

    public static string? DescribeTimeProblem(int startMinutes, int endMinutes) =>
        ValidateTimeRange(startMinutes, endMinutes);

    public static string? DescribeBookingConflict(string room, int startMinutes, int endMinutes, string? excludeScheduleId)
    {
        lock (SyncRoot)
        {
            return CheckConflictUnlocked(room, UpcomingFridayLabel(NowInManila()), startMinutes, endMinutes, excludeScheduleId);
        }
    }

    public static IReadOnlyList<TimetableSlotViewModel> WithFridayClasses(
        IReadOnlyList<TimetableSlotViewModel> memorySlots,
        IReadOnlyList<TimetableSlotViewModel> fridaySlots) =>
        WithDayClasses(memorySlots, fridaySlots, DayOfWeek.Friday);

    public static IReadOnlyList<TimetableSlotViewModel> WithDayClasses(
        IReadOnlyList<TimetableSlotViewModel> memorySlots,
        IReadOnlyList<TimetableSlotViewModel> daySlots,
        DayOfWeek day)
    {
        var pending = memorySlots.Where(slot => slot.IsPending && DayOfLabel(slot.DateLabel) == day);
        return pending
            .Concat(daySlots)
            .OrderBy(slot => slot.Room)
            .ThenBy(slot => slot.StartMinutes)
            .ToList();
    }

    public static PublishedSchedule? FindSchedule(string? scheduleId)
    {
        if (string.IsNullOrWhiteSpace(scheduleId)) return null;
        lock (SyncRoot)
        {
            var schedule = Schedules.FirstOrDefault(item => item.Id == scheduleId);
            return schedule is null ? null : CopySchedule(schedule);
        }
    }

    public static string? LinkedScheduleId(string? requestId)
    {
        if (string.IsNullOrWhiteSpace(requestId)) return null;
        lock (SyncRoot)
        {
            return Requests.FirstOrDefault(item => item.Id == requestId)?.LinkedScheduleId;
        }
    }

    public static void RememberSqlId(string scheduleId, int sqlId)
    {
        lock (SyncRoot)
        {
            var schedule = Schedules.FirstOrDefault(item => item.Id == scheduleId);
            if (schedule is not null) schedule.SqlId = sqlId;
        }
    }

    private static string? CourseCodeFor(string? stored, string subject) =>
        string.IsNullOrWhiteSpace(stored) ? RoomRadar.Services.CourseCatalog.CodeFor(subject) : stored;

    private static PublishedSchedule CopySchedule(ScheduleRecord schedule) => new()
    {
        Id = schedule.Id,
        SqlId = schedule.SqlId,
        Room = schedule.Room,
        StartMinutes = schedule.StartMin,
        EndMinutes = schedule.EndMin,
        Section = schedule.Section,
        Subject = schedule.Subject,
        CourseCode = schedule.CourseCode,
        Faculty = schedule.Faculty,
        Day = WeekdayOfLabel(schedule.DateLabel) ?? DayOfWeek.Friday,
        IsPending = schedule.IsPending
    };

    public static (bool Ok, string Message, string? ScheduleId) TryAddSchedule(InstructorAddScheduleForm form)
    {
        var room = (form.Room ?? string.Empty).Trim().ToUpperInvariant();
        if (!RoomCodes.Contains(room, StringComparer.OrdinalIgnoreCase)) return (false, "Select a valid room on the 5th floor.", null);
        var timeErr = ValidateTimeRange(form.StartMinutes, form.EndMinutes);
        if (timeErr is not null) return (false, timeErr, null);

        var section = string.IsNullOrWhiteSpace(form.Section) ? "BSIT31D" : form.Section.Trim();
        if (!RoomRadar.Services.CourseCatalog.TrySubject(form.CourseCode, out var subject))
            return (false, "Choose a course code. Each code matches one subject.", null);
        var professor = string.IsNullOrWhiteSpace(form.Professor) ? "Prof. D. Reyes" : form.Professor.Trim();
        var startCol = MinutesToGridCol(form.StartMinutes);
        var endCol = MinutesToGridCol(form.EndMinutes);

        var selected = SelectedDay(form.Day);
        lock (SyncRoot)
        {
            var conflict = CheckConflictUnlocked(room, selected.Short, form.StartMinutes, form.EndMinutes, null);
            if (conflict is not null) return (false, conflict, null);

            var startLabel = FormatMinutesToTimeLabel(form.StartMinutes);
            var endLabel = FormatMinutesToTimeLabel(form.EndMinutes);
            var scheduleId = $"sch-{Guid.NewGuid():N}";
            Schedules.Add(new ScheduleRecord
            {
                Id = scheduleId,
                Room = room,
                StartCol = startCol,
                SpanCols = endCol - startCol,
                StartMin = form.StartMinutes,
                EndMin = form.EndMinutes,
                StartTimeLabel = startLabel,
                EndTimeLabel = endLabel,
                TimeLabel = $"{startLabel}–{endLabel}",
                Section = section,
                Subject = subject,
                CourseCode = form.CourseCode.Trim().ToUpperInvariant(),
                Faculty = professor,
                Kind = form.ScheduleType == "permanent" ? "permanent" : "onetime",
                DateLabel = selected.Short
            });

            return (true, $"Scheduled {section} in {room} on {selected.Full} ({startLabel}–{endLabel}).", scheduleId);
        }
    }

    public static (bool Ok, string Message) TryEditSchedule(InstructorEditScheduleForm form)
    {
        var room = (form.Room ?? string.Empty).Trim().ToUpperInvariant();
        if (!RoomCodes.Contains(room, StringComparer.OrdinalIgnoreCase)) return (false, "Select a valid room on the 5th floor.");
        var timeErr = ValidateTimeRange(form.StartMinutes, form.EndMinutes);
        if (timeErr is not null) return (false, timeErr);

        var startCol = MinutesToGridCol(form.StartMinutes);
        var endCol = MinutesToGridCol(form.EndMinutes);

        lock (SyncRoot)
        {
            var target = Schedules.FirstOrDefault(s => s.Id == form.ScheduleId);
            if (target is null) return (false, "Schedule entry not found.");

            var conflict = CheckConflictUnlocked(room, target.DateLabel ?? UpcomingFridayLabel(NowInManila()), form.StartMinutes, form.EndMinutes, target.Id);
            if (conflict is not null) return (false, conflict);

            var startLabel = FormatMinutesToTimeLabel(form.StartMinutes);
            var endLabel = FormatMinutesToTimeLabel(form.EndMinutes);
            target.Room = room;
            target.StartCol = startCol;
            target.SpanCols = endCol - startCol;
            target.StartMin = form.StartMinutes;
            target.EndMin = form.EndMinutes;
            target.StartTimeLabel = startLabel;
            target.EndTimeLabel = endLabel;
            target.TimeLabel = $"{startLabel}–{endLabel}";
            target.Kind = form.ScheduleType == "permanent" ? "permanent" : "onetime";
            target.Badge = target.IsNow ? "Now" : "Moved";

            return (true, $"Updated {target.Section} to {room} ({startLabel}–{endLabel}).");
        }
    }

    public static (bool Ok, string Message) TryRemoveSchedule(string scheduleId)
    {
        lock (SyncRoot)
        {
            var target = Schedules.FirstOrDefault(s => s.Id == scheduleId);
            if (target is null) return (false, "Schedule entry not found.");
            Schedules.Remove(target);
            return (true, $"Removed {target.Section} from {target.Room} ({target.TimeLabel}).");
        }
    }

    public static (bool Ok, string Message) TryApproveRequest(string requestId, int selectedOption)
    {
        lock (SyncRoot)
        {
            var req = Requests.FirstOrDefault(r => r.Id == requestId && r.Status == "pending_professor");
            if (req is null) return (false, "Pending request not found.");

            if (req.Kind == "handover")
            {
                if (string.IsNullOrWhiteSpace(req.HandoverEmail))
                    return (false, "The handover is missing a classmate email.");
                if (Beadles.Any(item =>
                        string.Equals(item.Email, req.HandoverEmail, StringComparison.OrdinalIgnoreCase) &&
                        string.Equals(item.Section, req.Section, StringComparison.OrdinalIgnoreCase) &&
                        string.Equals(item.Subject, req.Subject, StringComparison.OrdinalIgnoreCase)))
                    return (false, "That classmate is already the beadle for this subject.");

                req.Status = "approved";
                var current = Beadles.Where(item =>
                    string.Equals(item.Section, req.Section, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(item.Subject, req.Subject, StringComparison.OrdinalIgnoreCase) &&
                    (SamePerson(item.Name, req.RequesterName) || SamePerson(item.Email, req.RequesterName))).ToList();
                foreach (var row in current)
                    Beadles.Remove(row);
                Requests.RemoveAll(request =>
                    request.Id != req.Id &&
                    request.Status.StartsWith("pending", StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(request.Section, req.Section, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(request.Subject, req.Subject, StringComparison.OrdinalIgnoreCase) &&
                    (SamePerson(request.RequesterName, req.RequesterName)));
                Beadles.Add(new BeadleAssignmentViewModel
                {
                    Id = Beadles.Count == 0 ? 1 : Beadles.Max(b => b.Id) + 1,
                    Email = req.HandoverEmail,
                    Name = req.HandoverEmail.Split('@')[0],
                    Section = req.Section,
                    Subject = req.Subject,
                    Status = "Active",
                    StatusClass = "status-available",
                    ActionLabel = "Remove"
                });
                return (true, $"Approved beadle handover for {req.Section}.");
            }

            var chosen = selectedOption == 2 && req.Option2 is not null ? req.Option2 : req.Option1;
            if (chosen is null) return (false, "Selected time slot is invalid.");

            var conflict = CheckConflictUnlocked(chosen.Room, chosen.DateLabel, chosen.StartMin, chosen.EndMin, req.LinkedScheduleId);
            if (conflict is not null) return (false, conflict);

            req.Status = "pending_utility";
            if (!string.IsNullOrWhiteSpace(req.LinkedScheduleId))
            {
                var linked = Schedules.FirstOrDefault(s => s.Id == req.LinkedScheduleId);
                if (linked is not null)
                {
                    linked.Room = chosen.Room;
                    linked.StartCol = chosen.StartCol;
                    linked.SpanCols = chosen.SpanCols;
                    linked.StartMin = chosen.StartMin;
                    linked.EndMin = chosen.EndMin;
                    linked.StartTimeLabel = chosen.StartTimeLabel;
                    linked.EndTimeLabel = chosen.EndTimeLabel;
                    linked.TimeLabel = chosen.TimeLabel;
                    linked.DateLabel = chosen.DateLabel;
                    linked.Badge = "Awaiting Utility";
                }
            }

            return (true, $"Approved Option {(selectedOption == 2 && req.Option2 is not null ? 2 : 1)} ({chosen.Room} · {chosen.TimeLabel}) and forwarded to Utility Admin.");
        }
    }

    public static (bool Ok, string Message) TryDeclineRequest(string requestId)
    {
        lock (SyncRoot)
        {
            var req = Requests.FirstOrDefault(r => r.Id == requestId && r.Status == "pending_professor");
            if (req is null) return (false, "Pending request not found.");

            req.Status = "rejected";
            if (!string.IsNullOrWhiteSpace(req.LinkedScheduleId))
            {
                Schedules.RemoveAll(s => s.Id == req.LinkedScheduleId);
            }
            return (true, $"Declined request from {req.RequesterName} ({req.Section}).");
        }
    }

    private static bool IsPersonalEmail(string email) =>
        email.Contains('@') && !email.StartsWith('@') && !email.EndsWith('@');

    public static (bool Ok, string Message) TryInviteBeadle(InviteBeadleForm form, string instructorName, IReadOnlyCollection<(string Section, string Subject)>? storedSubjects = null)
    {
        var email = (form.Email ?? string.Empty).Trim().ToLowerInvariant();
        if (!IsPersonalEmail(email))
        {
            return (false, "Enter a personal email address.");
        }

        if (!TryReadSubjectKey(form.AssignmentKey, out var section, out var subject) ||
            !OwnsSubject(instructorName, section, subject, storedSubjects))
        {
            return (false, "You can assign a beadle only for a subject on your schedule.");
        }

        lock (SyncRoot)
        {
            Beadles.Insert(0, new BeadleAssignmentViewModel
            {
                Id = Beadles.Count == 0 ? 1 : Beadles.Max(b => b.Id) + 1,
                Email = email,
                Name = email,
                Section = section,
                Subject = subject,
                Status = "Invite pending",
                StatusClass = "status-broken",
                ActionLabel = "Cancel"
            });
            return (true, $"Beadle invitation sent to {email}.");
        }
    }

    public static void RemovePendingBeadle(string email, string? section, string? subject)
    {
        lock (SyncRoot)
        {
            Beadles.RemoveAll(beadle =>
                string.Equals(beadle.Email, email, StringComparison.OrdinalIgnoreCase)
                && string.Equals(beadle.Section, section, StringComparison.OrdinalIgnoreCase)
                && string.Equals(beadle.Subject, subject, StringComparison.OrdinalIgnoreCase)
                && beadle.Status == "Invite pending");
        }
    }

    public static void ActivateBeadleInvite(string email, string? section, string? subject, string displayName)
    {
        lock (SyncRoot)
        {
            foreach (var beadle in Beadles.Where(item =>
                string.Equals(item.Email, email, StringComparison.OrdinalIgnoreCase)
                && string.Equals(item.Section, section, StringComparison.OrdinalIgnoreCase)
                && string.Equals(item.Subject, subject, StringComparison.OrdinalIgnoreCase)
                && item.Status == "Invite pending"))
            {
                beadle.Name = displayName;
                beadle.Status = "Active";
                beadle.StatusClass = "status-available";
                beadle.ActionLabel = "Remove";
            }
        }
    }

    public static (bool Ok, string Message) TryWithdrawRequest(string requestId, string beadleName)
    {
        lock (SyncRoot)
        {
            var request = Requests.FirstOrDefault(item => item.Id == requestId);
            if (request is null) return (false, "Request not found.");
            if (!SamePerson(request.RequesterName, beadleName))
                return (false, "You can only withdraw your own request.");
            if (!request.Status.StartsWith("pending", StringComparison.OrdinalIgnoreCase))
                return (false, "Only a pending request can be withdrawn.");
            Requests.Remove(request);
            if (!string.IsNullOrWhiteSpace(request.LinkedScheduleId))
                Schedules.RemoveAll(slot => slot.Id == request.LinkedScheduleId && slot.IsPending);
            return (true, "Request withdrawn.");
        }
    }

    public static (bool Ok, string Message) TryRemoveBeadle(int beadleId, string instructorName, IReadOnlyCollection<(string Section, string Subject)>? storedSubjects = null)
    {
        lock (SyncRoot)
        {
            var target = Beadles.FirstOrDefault(b => b.Id == beadleId);
            if (target is null) return (false, "Beadle record not found.");
            if (!OwnsSubject(instructorName, target.Section, target.Subject, storedSubjects))
                return (false, "Only the professor for that subject can remove this beadle.");
            return RemoveBeadleUnlocked(target);
        }
    }

    public static IReadOnlyList<BeadleAssignmentViewModel> ListBeadles()
    {
        lock (SyncRoot)
        {
            return Beadles.Select(item => new BeadleAssignmentViewModel
            {
                Id = item.Id,
                Name = item.Name,
                Email = item.Email,
                Section = item.Section,
                Subject = item.Subject,
                Status = item.Status,
                StatusClass = item.StatusClass,
                ActionLabel = item.ActionLabel
            }).ToList();
        }
    }

    public static (bool Ok, string Message) TryRevokeBeadle(int beadleId)
    {
        lock (SyncRoot)
        {
            var target = Beadles.FirstOrDefault(item => item.Id == beadleId);
            if (target is null) return (false, "Beadle record not found.");
            return RemoveBeadleUnlocked(target);
        }
    }

    private static (bool Ok, string Message) RemoveBeadleUnlocked(BeadleAssignmentViewModel target)
    {
        Beadles.Remove(target);
        var removed = Requests.RemoveAll(request =>
            request.Status.StartsWith("pending", StringComparison.OrdinalIgnoreCase) &&
            (SamePerson(request.RequesterName, target.Name) ||
             SamePerson(request.RequesterName, target.Email)));
        return (true, removed == 0
            ? $"Removed beadle assignment for {target.Name}."
            : $"Removed beadle assignment for {target.Name} and {removed} pending request{(removed == 1 ? "" : "s")}.");
    }

    public static (bool Ok, string Message) TrySubmitBeadleRequest(BeadleDualRequestForm form, string beadleName)
    {
        var opt1Room = (form.Opt1Room ?? string.Empty).Trim().ToUpperInvariant();
        if (string.IsNullOrWhiteSpace(form.Opt1Date) || !Rooms.ContainsKey(opt1Room) ||
            form.Opt1StartMinutes is null || form.Opt1EndMinutes is null)
        {
            return (false, "Complete all required Option 1 fields (date, room, start, and end time).");
        }

        var err1 = ValidateTimeRange(form.Opt1StartMinutes.Value, form.Opt1EndMinutes.Value);
        if (err1 is not null) return (false, $"Option 1: {err1}");

        var hasAnyOpt2 = !string.IsNullOrWhiteSpace(form.Opt2Date) ||
                         !string.IsNullOrWhiteSpace(form.Opt2Room) ||
                         form.Opt2StartMinutes is not null ||
                         form.Opt2EndMinutes is not null;

        var opt2Room = (form.Opt2Room ?? string.Empty).Trim().ToUpperInvariant();
        if (hasAnyOpt2)
        {
            if (string.IsNullOrWhiteSpace(form.Opt2Date) || !Rooms.ContainsKey(opt2Room) ||
                form.Opt2StartMinutes is null || form.Opt2EndMinutes is null)
            {
                return (false, "Complete all Option 2 backup fields or leave Option 2 blank.");
            }
            var err2 = ValidateTimeRange(form.Opt2StartMinutes.Value, form.Opt2EndMinutes.Value);
            if (err2 is not null) return (false, $"Option 2: {err2}");
        }

        lock (SyncRoot)
        {
            var assignment = AssignmentFor(beadleName, form.AssignmentKey);
            if (assignment is null)
                return (false, "You can request a room only for a subject assigned to you.");

            var sCol1 = MinutesToGridCol(form.Opt1StartMinutes.Value);
            var eCol1 = MinutesToGridCol(form.Opt1EndMinutes.Value);
            var conflict1 = CheckConflictUnlocked(opt1Room, form.Opt1Date, form.Opt1StartMinutes.Value, form.Opt1EndMinutes.Value, null);
            if (conflict1 is not null) return (false, $"Option 1: {conflict1}");

            RequestSlot? slot2 = null;
            if (hasAnyOpt2)
            {
                var sCol2 = MinutesToGridCol(form.Opt2StartMinutes!.Value);
                var eCol2 = MinutesToGridCol(form.Opt2EndMinutes!.Value);
                var conflict2 = CheckConflictUnlocked(opt2Room, form.Opt2Date!, form.Opt2StartMinutes!.Value, form.Opt2EndMinutes!.Value, null);
                if (conflict2 is not null) return (false, $"Option 2: {conflict2}");

                var s2Lbl = FormatMinutesToTimeLabel(form.Opt2StartMinutes.Value);
                var e2Lbl = FormatMinutesToTimeLabel(form.Opt2EndMinutes.Value);
                slot2 = new RequestSlot
                {
                    Room = opt2Room,
                    DateLabel = form.Opt2Date!,
                    StartCol = sCol2,
                    SpanCols = eCol2 - sCol2,
                    StartMin = form.Opt2StartMinutes.Value,
                    EndMin = form.Opt2EndMinutes.Value,
                    StartTimeLabel = s2Lbl,
                    EndTimeLabel = e2Lbl,
                    TimeLabel = $"{s2Lbl}–{e2Lbl}"
                };
            }

            var s1Lbl = FormatMinutesToTimeLabel(form.Opt1StartMinutes.Value);
            var e1Lbl = FormatMinutesToTimeLabel(form.Opt1EndMinutes.Value);
            var slot1 = new RequestSlot
            {
                Room = opt1Room,
                DateLabel = form.Opt1Date,
                StartCol = sCol1,
                SpanCols = eCol1 - sCol1,
                StartMin = form.Opt1StartMinutes.Value,
                EndMin = form.Opt1EndMinutes.Value,
                StartTimeLabel = s1Lbl,
                EndTimeLabel = e1Lbl,
                TimeLabel = $"{s1Lbl}–{e1Lbl}"
            };

            var schedId = $"sch-pend-{Guid.NewGuid():N}";
            Schedules.Add(new ScheduleRecord
            {
                Id = schedId,
                Room = slot1.Room,
                StartCol = slot1.StartCol,
                SpanCols = slot1.SpanCols,
                StartMin = slot1.StartMin,
                EndMin = slot1.EndMin,
                StartTimeLabel = slot1.StartTimeLabel,
                EndTimeLabel = slot1.EndTimeLabel,
                TimeLabel = slot1.TimeLabel,
                Section = assignment.Section,
                Subject = assignment.Subject,
                Faculty = FacultyFor(assignment.Section, assignment.Subject),
                Kind = "onetime",
                IsPending = true,
                Badge = slot2 is null ? "Awaiting Prof" : "Pending (Opt 1)",
                DateLabel = slot1.DateLabel
            });

            var desc = slot2 is null
                ? $"{slot1.Room} · {slot1.DateLabel} · {slot1.TimeLabel}"
                : $"Opt 1: {slot1.Room} · {slot1.DateLabel} · {slot1.TimeLabel} | Opt 2: {slot2.Room} · {slot2.DateLabel} · {slot2.TimeLabel}";

            Requests.Insert(0, new RoomRequestRecord
            {
                Id = $"req-{Guid.NewGuid():N}",
                Kind = "room_booking",
                Status = "pending_professor",
                LinkedScheduleId = schedId,
                Section = assignment.Section,
                Subject = assignment.Subject,
                Faculty = FacultyFor(assignment.Section, assignment.Subject),
                RequesterName = beadleName,
                CreatedAt = "Just now",
                Description = desc,
                Option1 = slot1,
                Option2 = slot2
            });

            return (true, $"Room request sent to {FacultyFor(assignment.Section, assignment.Subject)}.");
        }
    }

    public static (bool Ok, string Message) TrySubmitBeadleHandover(string recipientEmail, string beadleName, string? assignmentKey = null)
    {
        var email = (recipientEmail ?? string.Empty).Trim().ToLowerInvariant();
        if (!IsPersonalEmail(email))
        {
            return (false, "Enter a personal email address.");
        }

        lock (SyncRoot)
        {
            var assignment = AssignmentFor(beadleName, assignmentKey);
            if (assignment is null)
                return (false, "You can hand over only a subject assigned to you.");
            if (string.Equals(assignment.Email, email, StringComparison.OrdinalIgnoreCase))
                return (false, "Enter a classmate's email. This address already holds the role.");

            Requests.Insert(0, new RoomRequestRecord
            {
                Id = $"req-handover-{Guid.NewGuid():N}",
                Kind = "handover",
                Status = "pending_professor",
                Section = assignment.Section,
                Subject = assignment.Subject,
                Faculty = FacultyFor(assignment.Section, assignment.Subject),
                RequesterName = beadleName,
                CreatedAt = "Just now",
                HandoverEmail = email,
                Description = $"Transfer {assignment.Section} beadle role to {email}."
            });
            return (true, $"Handover request for {email} submitted to {FacultyFor(assignment.Section, assignment.Subject)}.");
        }
    }

    public static IReadOnlyList<UtilityRoomViewModel> GetUtilityRooms()
    {
        lock (SyncRoot)
        {
            return RoomCodes.Select(code => new UtilityRoomViewModel
            {
                Code = code,
                Status = Rooms[code].MaintenanceStatus == "none" ? "Available" : Rooms[code].MaintenanceStatus,
                Note = Rooms[code].MaintenanceNote
            }).ToList();
        }
    }

    public static IReadOnlyList<PendingInboxRequestViewModel> GetFinalApprovalRequests()
    {
        lock (SyncRoot)
        {
            return Requests.Where(r => r.Status == "pending_utility").Select(r => new PendingInboxRequestViewModel
            {
                Id = r.Id, Kind = r.Kind, Section = r.Section, Subject = r.Subject,
                RequesterName = r.RequesterName, CreatedAt = r.CreatedAt, Description = r.Description,
                HandoverEmail = r.HandoverEmail
            }).ToList();
        }
    }

    public static (bool Ok, string Message) TrySetRoomMaintenance(string roomCode, string status, string reason)
    {
        roomCode = (roomCode ?? string.Empty).Trim().ToUpperInvariant();
        status = (status ?? string.Empty).Trim().ToLowerInvariant();
        reason = (reason ?? string.Empty).Trim();
        if (!Rooms.TryGetValue(roomCode, out var room)) return (false, "Select a valid room.");
        var usable = status is "none" or "repaired" or "usable" or "available";
        if (status is not ("broken" or "unusable") && !usable) return (false, "Select a valid maintenance action.");
        if (string.IsNullOrWhiteSpace(reason)) return (false, "A reason is required for every room status change.");
        lock (SyncRoot)
        {
            room.MaintenanceStatus = usable ? "none" : status;
            room.MaintenanceNote = usable ? string.Empty : reason;
            return (true, usable ? $"Marked {roomCode} usable." : $"Marked {roomCode} {status}.");
        }
    }

    public static (bool Ok, string Message) TryFinalizeRequest(string requestId, bool approve)
    {
        lock (SyncRoot)
        {
            var request = Requests.FirstOrDefault(r => r.Id == requestId && r.Status == "pending_utility");
            if (request is null) return (false, "Final approval request not found.");
            request.Status = approve ? "approved" : "rejected";
            if (!string.IsNullOrWhiteSpace(request.LinkedScheduleId))
            {
                if (approve)
                {
                    var linked = Schedules.FirstOrDefault(item => item.Id == request.LinkedScheduleId);
                    if (linked is not null)
                    {
                        linked.IsPending = false;
                        linked.Badge = "Confirmed";
                    }
                }
                else
                {
                    Schedules.RemoveAll(item => item.Id == request.LinkedScheduleId);
                }
            }
            return (true, approve ? "Request approved and confirmed." : "Request declined and removed from the schedule.");
        }
    }

    public static (bool Ok, string Message) TryInviteFaculty(string email, string displayName)
    {
        email = (email ?? string.Empty).Trim().ToLowerInvariant();
        if (!email.Contains('@') || email.StartsWith('@') || email.EndsWith('@')) return (false, "Enter a valid personal email address.");
        lock (SyncRoot)
        {
            if (Schedules.Any(s => string.Equals(s.Faculty, displayName, StringComparison.OrdinalIgnoreCase)))
                return (false, "This faculty member already appears in the schedule list.");
            return (true, $"Instructor invitation prepared for {email}.");
        }
    }

    public static string ExportJson()
    {
        lock (SyncRoot)
        {
            return JsonSerializer.Serialize(new WorkflowSnapshot
            {
                Schedules = Schedules.ToList(),
                Requests = Requests.ToList(),
                Beadles = Beadles.ToList(),
                Rooms = Rooms.Values.ToList(),
                Invites = Room_Radar_App.Controllers.InvitationRegistry.Export()
            });
        }
    }

    public static void ImportJson(string json)
    {
        var snapshot = JsonSerializer.Deserialize<WorkflowSnapshot>(json);
        if (snapshot is null) return;
        lock (SyncRoot)
        {
            Schedules.Clear();
            Schedules.AddRange(snapshot.Schedules);
            Requests.Clear();
            Requests.AddRange(snapshot.Requests);
            Beadles.Clear();
            Beadles.AddRange(snapshot.Beadles);
            Room_Radar_App.Controllers.InvitationRegistry.Import(snapshot.Invites);
            foreach (var room in snapshot.Rooms)
            {
                if (Rooms.TryGetValue(room.Code, out var existing))
                {
                    existing.MaintenanceStatus = room.MaintenanceStatus;
                    existing.MaintenanceNote = room.MaintenanceNote;
                }
            }
        }
    }

    public static IReadOnlyList<(string Code, string Status, string Note)> MaintenanceSnapshot()
    {
        lock (SyncRoot)
        {
            return Rooms.Values.Select(room => (room.Code, room.MaintenanceStatus, room.MaintenanceNote)).ToList();
        }
    }

    private sealed class WorkflowSnapshot
    {
        public List<ScheduleRecord> Schedules { get; set; } = new();
        public List<RoomRequestRecord> Requests { get; set; } = new();
        public List<BeadleAssignmentViewModel> Beadles { get; set; } = new();
        public List<RoomMaintRecord> Rooms { get; set; } = new();
        public List<Room_Radar_App.Controllers.StoredInvite> Invites { get; set; } = new();
    }

    public static void ResetSemester()
    {
        lock (SyncRoot)
        {
            Schedules.Clear();
            Requests.Clear();
            foreach (var room in Rooms.Values) { room.MaintenanceStatus = "none"; room.MaintenanceNote = string.Empty; }
        }
    }

    private static string? ValidateTimeRange(int startMinutes, int endMinutes)
    {
        if (startMinutes < 450 || endMinutes > 1260)
        {
            return "Time slots must fall between 7:30 AM and 9:00 PM.";
        }
        if (endMinutes == startMinutes)
        {
            return "End time cannot be the same as start time.";
        }
        if (endMinutes < startMinutes)
        {
            return "End time cannot be earlier than start time.";
        }
        if (!IsHourIncrement(startMinutes) || !IsHourIncrement(endMinutes))
        {
            return "Choose a time on the hour, or 7:30 AM at the opening edge.";
        }
        return null;
    }

    public static string SubjectKey(string section, string subject) =>
        Uri.EscapeDataString((section ?? string.Empty).Trim()) + "|" + Uri.EscapeDataString((subject ?? string.Empty).Trim());

    public static bool TryReadSubjectKey(string? key, out string section, out string subject)
    {
        section = string.Empty;
        subject = string.Empty;
        var parts = (key ?? string.Empty).Split('|', 2);
        if (parts.Length != 2) return false;
        section = Uri.UnescapeDataString(parts[0]).Trim();
        subject = Uri.UnescapeDataString(parts[1]).Trim();
        return section.Length > 0 && subject.Length > 0;
    }

    public static bool OwnsSubject(string instructorName, string section, string subject, IReadOnlyCollection<(string Section, string Subject)>? storedSubjects = null)
    {
        lock (SyncRoot)
        {
            return OwnedSubjectChoices(instructorName, storedSubjects).Any(item =>
                string.Equals(item.Section, section, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(item.Subject, subject, StringComparison.OrdinalIgnoreCase));
        }
    }

    public static (string Section, string Subject)? FindRequestSubject(string requestId)
    {
        lock (SyncRoot)
        {
            var request = Requests.FirstOrDefault(item => item.Id == requestId);
            return request is null ? null : (request.Section, request.Subject);
        }
    }

    private static List<SubjectChoiceViewModel> OwnedSubjectChoices(string instructorName, IReadOnlyCollection<(string Section, string Subject)>? storedSubjects)
    {
        var owned = new List<SubjectChoiceViewModel>();
        void Add(string? section, string? subject)
        {
            var normalizedSection = (section ?? string.Empty).Trim();
            var normalizedSubject = (subject ?? string.Empty).Trim();
            if (normalizedSection.Length == 0 || normalizedSubject.Length == 0) return;
            if (owned.Any(item => string.Equals(item.Section, normalizedSection, StringComparison.OrdinalIgnoreCase) &&
                                  string.Equals(item.Subject, normalizedSubject, StringComparison.OrdinalIgnoreCase)))
                return;
            owned.Add(new SubjectChoiceViewModel
            {
                Key = SubjectKey(normalizedSection, normalizedSubject),
                Section = normalizedSection,
                Subject = normalizedSubject,
                CourseCode = CourseCodeFor(null, normalizedSubject) ?? string.Empty
            });
        }

        foreach (var schedule in Schedules)
        {
            if (string.Equals(schedule.Faculty, instructorName, StringComparison.OrdinalIgnoreCase))
                Add(schedule.Section, schedule.Subject);
        }

        if (storedSubjects is not null)
        {
            foreach (var pair in storedSubjects)
                Add(pair.Section, pair.Subject);
        }

        return owned;
    }

    private static List<BeadleAssignmentViewModel> AssignmentsFor(string beadleName) =>
        Beadles.Where(item => SamePerson(item.Name, beadleName) || SamePerson(item.Email, beadleName)).ToList();

    private static BeadleAssignmentViewModel? AssignmentFor(string beadleName, string? key)
    {
        var mine = AssignmentsFor(beadleName);
        if (mine.Count == 0) return null;
        if (TryReadSubjectKey(key, out var section, out var subject))
            return mine.FirstOrDefault(item =>
                string.Equals(item.Section, section, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(item.Subject, subject, StringComparison.OrdinalIgnoreCase));
        return mine.Count == 1 ? mine[0] : null;
    }

    private static string FacultyFor(string section, string subject)
    {
        var match = Schedules.FirstOrDefault(item =>
            string.Equals(item.Section, section, StringComparison.OrdinalIgnoreCase) &&
            string.Equals(item.Subject, subject, StringComparison.OrdinalIgnoreCase) &&
            !string.IsNullOrWhiteSpace(item.Faculty));
        return match?.Faculty ?? "your professor";
    }

    private static bool SamePerson(string left, string right)
    {
        left = (left ?? string.Empty).Trim();
        right = (right ?? string.Empty).Trim();
        if (left.Length == 0 || right.Length == 0) return false;
        return left.Equals(right, StringComparison.OrdinalIgnoreCase)
            || left.StartsWith(right, StringComparison.OrdinalIgnoreCase)
            || right.StartsWith(left, StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsHourIncrement(int minutes) =>
        minutes == 450 || (minutes >= 480 && minutes <= 1260 && (minutes - 480) % 60 == 0);

    private static string? CheckConflictUnlocked(string roomCode, string dateLabel, int startMin, int endMin, string? excludeScheduleId)
    {
        if (!Rooms.TryGetValue(roomCode, out var maint))
        {
            return $"Unknown room {roomCode}.";
        }
        if (maint.MaintenanceStatus is "broken" or "unusable")
        {
            return $"{roomCode} is marked {maint.MaintenanceStatus} and cannot be booked.";
        }

        var isFridayDate = string.IsNullOrWhiteSpace(dateLabel) || dateLabel.StartsWith("Fri", StringComparison.OrdinalIgnoreCase);
        foreach (var item in Schedules)
        {
            if (!string.Equals(item.Room, roomCode, StringComparison.OrdinalIgnoreCase)) continue;
            if (!string.IsNullOrWhiteSpace(excludeScheduleId) && item.Id == excludeScheduleId) continue;
            if (!item.IsPending && item.SqlId is null) continue;

            if (!RoomRadar.Services.ScheduleOverlap.Conflicts(startMin, endMin, item.StartMin, item.EndMin)) continue;

            var dateMatches = item.Kind == "permanent"
                ? isFridayDate
                : string.Equals(item.DateLabel ?? UpcomingFridayLabel(NowInManila()), dateLabel, StringComparison.OrdinalIgnoreCase);

            if (!dateMatches) continue;

            return item.IsPending
                ? $"Pending request conflict on {roomCode} ({item.Section}, {item.TimeLabel})."
                : $"{roomCode} is occupied by {item.Section} ({item.TimeLabel}).";
        }

        return null;
    }

    private static string NormalizeFilter(string? filter) => filter?.Trim().ToLowerInvariant() switch
    {
        "available" => "available",
        "inuse" => "inuse",
        "maintenance" => "maintenance",
        _ => "all"
    };

    private static RoomTileViewModel BuildRoomTileUnlocked(
        string code,
        string selectedRoomCode,
        string activeFilter,
        string? currentFacultyName,
        DayOfWeek selectedDay,
        DateTime now)
    {
        var maint = Rooms[code];
        var nowMinutes = now.Hour * 60 + now.Minute;
        var viewingToday = now.DayOfWeek == selectedDay;
        var roomSchedules = Schedules
            .Where(s => string.Equals(s.Room, code, StringComparison.OrdinalIgnoreCase) && AppliesToDay(s, selectedDay))
            .OrderBy(s => s.StartCol)
            .ToList();

        var scheduleViewModels = roomSchedules.Select(s => new RoomScheduleItemViewModel
        {
            Id = s.Id,
            TimeLabel = s.TimeLabel,
            Section = s.Section,
            Subject = s.Subject,
            CourseCode = CourseCodeFor(s.CourseCode, s.Subject) ?? "",
            Faculty = s.Faculty,
            Kind = s.Kind,
            DateLabel = s.DateLabel,
            IsNow = IsOccurringNow(s, now, selectedDay),
            IsPending = s.IsPending,
            Badge = IsOccurringNow(s, now, selectedDay)
                ? "Now"
                : string.Equals(s.Badge, "Now", StringComparison.OrdinalIgnoreCase) ? null : s.Badge
        }).ToList();

        var pending = scheduleViewModels.Where(s => s.IsPending).ToList();
        var confirmed = roomSchedules.Where(s => !s.IsPending).ToList();

        string status;
        string statusLabel;
        string shortSub;
        string? untilLabel = null;
        string detailNote;
        string nextBanner;
        bool isYourClass = false;
        ActiveClassViewModel? currentClass = null;
        IReadOnlyList<RoomScheduleItemViewModel> visibleSchedule = scheduleViewModels;

        if (maint.MaintenanceStatus == "broken")
        {
            status = "broken";
            statusLabel = "Broken";
            shortSub = "Maintenance lock";
            detailNote = maint.MaintenanceNote;
            nextBanner = "Maintenance lock: Broken";
            visibleSchedule = Array.Empty<RoomScheduleItemViewModel>();
        }
        else if (maint.MaintenanceStatus == "unusable")
        {
            status = "unusable";
            statusLabel = "Unusable";
            shortSub = "Maintenance lock";
            detailNote = maint.MaintenanceNote;
            nextBanner = "Room unavailable";
            visibleSchedule = Array.Empty<RoomScheduleItemViewModel>();
        }
        else
        {
            var activeNow = viewingToday
                ? confirmed.FirstOrDefault(s => s.StartMin <= nowMinutes && nowMinutes < s.EndMin)
                : null;
            var upcomingConfirmed = confirmed
                .Where(s => activeNow is null || s.Id != activeNow.Id)
                .Where(s => !viewingToday || s.StartMin > nowMinutes)
                .OrderBy(s => s.StartMin)
                .FirstOrDefault();

            if (activeNow is not null)
            {
                status = "inuse";
                statusLabel = "In use";
                shortSub = $"{activeNow.Section} · {activeNow.Faculty}";
                untilLabel = $"until {activeNow.EndTimeLabel}";
                detailNote = $"{activeNow.Section} · {activeNow.Subject} ({activeNow.TimeLabel})";
                nextBanner = upcomingConfirmed is not null
                    ? $"Next: {upcomingConfirmed.TimeLabel} · {upcomingConfirmed.Section}"
                    : $"Free after {activeNow.EndTimeLabel}";
                isYourClass = !string.IsNullOrWhiteSpace(currentFacultyName) &&
                              string.Equals(activeNow.Faculty, currentFacultyName, StringComparison.OrdinalIgnoreCase);
                currentClass = new ActiveClassViewModel
                {
                    Faculty = activeNow.Faculty,
                    Section = activeNow.Section,
                    Subject = activeNow.Subject,
                    CourseCode = CourseCodeFor(activeNow.CourseCode, activeNow.Subject) ?? "",
                    TimeRange = activeNow.TimeLabel
                };
            }
            else
            {
                status = "available";
                statusLabel = "Available";
                if (!viewingToday)
                {
                    shortSub = upcomingConfirmed is not null
                        ? $"First class {upcomingConfirmed.StartTimeLabel}"
                        : pending.Count > 0
                            ? $"{pending.Count} pending"
                            : "No classes";
                    detailNote = upcomingConfirmed is not null
                        ? $"Not the live day. First class is {upcomingConfirmed.StartTimeLabel}."
                        : pending.Count > 0
                            ? $"No confirmed class ({pending.Count} pending request)."
                            : "No classes on this day.";
                    nextBanner = upcomingConfirmed is not null
                        ? $"First: {upcomingConfirmed.TimeLabel} · {upcomingConfirmed.Section} ({upcomingConfirmed.Faculty})"
                        : "No classes on this day";
                }
                else
                {
                    shortSub = upcomingConfirmed is not null
                        ? $"Free until {upcomingConfirmed.StartTimeLabel}"
                        : pending.Count > 0
                            ? $"{pending.Count} pending"
                            : "Free all day";
                    detailNote = upcomingConfirmed is not null
                        ? $"Free until {upcomingConfirmed.StartTimeLabel}."
                        : pending.Count > 0
                            ? $"Open ({pending.Count} pending request)."
                            : "Available all day.";
                    nextBanner = upcomingConfirmed is not null
                        ? $"Next: {upcomingConfirmed.TimeLabel} · {upcomingConfirmed.Section} ({upcomingConfirmed.Faculty})"
                        : "No more classes today";
                }
            }
        }

        var isDimmed = activeFilter switch
        {
            "available" => status != "available",
            "inuse" => status != "inuse",
            "maintenance" => status is not ("broken" or "unusable"),
            _ => false
        };

        return new RoomTileViewModel
        {
            Code = code,
            DisplayCode = code,
            Status = status,
            StatusLabel = statusLabel,
            ShortSubtitle = shortSub,
            UntilLabel = untilLabel,
            DetailNote = detailNote,
            NextBanner = nextBanner,
            HasPending = pending.Count > 0,
            IsYourClass = isYourClass,
            IsSelected = string.Equals(code, selectedRoomCode, StringComparison.OrdinalIgnoreCase),
            IsDimmed = isDimmed,
            CurrentClass = currentClass,
            PendingRequests = pending,
            Schedule = visibleSchedule
        };
    }
}
