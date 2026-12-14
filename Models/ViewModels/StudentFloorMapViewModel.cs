namespace Room_Radar_App.Models.ViewModels;

public class StudentFloorMapViewModel
{
    public string SelectedDay { get; set; } = "Fri";
    public string SelectedDayFullName { get; set; } = "Friday";
    public string ActiveFilter { get; set; } = "all";
    public string SnapshotTimeLabel { get; set; } = "3:12:00 PM";
    public bool IsLiveDay { get; set; }

    public int AvailableCount { get; set; }
    public int InUseCount { get; set; }
    public int BrokenCount { get; set; }
    public int UnusableCount { get; set; }

    public IReadOnlyList<RoomTileViewModel> LeftCorridorRooms { get; set; } = Array.Empty<RoomTileViewModel>();
    public IReadOnlyList<RoomTileViewModel> RightCorridorRooms { get; set; } = Array.Empty<RoomTileViewModel>();
    public RoomTileViewModel SelectedRoom { get; set; } = new();
}

public class RoomTileViewModel
{
    public string Code { get; set; } = string.Empty;
    /// <summary>
    /// Normalized status key: "available", "inuse", "broken", or "unusable".
    /// </summary>
    public string Status { get; set; } = "available";
    public string StatusLabel { get; set; } = "Available";
    public string DisplayCode { get; set; } = string.Empty;
    public string Spec { get; set; } = string.Empty;
    public string Tag { get; set; } = string.Empty;
    public string ShortSubtitle { get; set; } = string.Empty;
    public string? UntilLabel { get; set; }
    public string DetailNote { get; set; } = string.Empty;
    public string NextBanner { get; set; } = string.Empty;
    public bool HasPending { get; set; }
    public bool IsYourClass { get; set; }
    public bool IsSelected { get; set; }
    public bool IsDimmed { get; set; }

    public ActiveClassViewModel? CurrentClass { get; set; }
    public ActiveClassViewModel? UpcomingClass { get; set; }
    public IReadOnlyList<RoomScheduleItemViewModel> PendingRequests { get; set; } = Array.Empty<RoomScheduleItemViewModel>();
    public IReadOnlyList<RoomScheduleItemViewModel> Schedule { get; set; } = Array.Empty<RoomScheduleItemViewModel>();
}

public class ActiveClassViewModel
{
    public string Faculty { get; set; } = string.Empty;
    public string Section { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string CourseCode { get; set; } = string.Empty;
    public string TimeRange { get; set; } = string.Empty;
}

public class RoomScheduleItemViewModel
{
    public string Id { get; set; } = string.Empty;
    public string TimeLabel { get; set; } = string.Empty;
    public string Section { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string CourseCode { get; set; } = string.Empty;
    public string Faculty { get; set; } = string.Empty;
    public string Kind { get; set; } = "permanent";
    public string? DateLabel { get; set; }
    public bool IsNow { get; set; }
    public bool IsPending { get; set; }
    public string? Badge { get; set; }
}
