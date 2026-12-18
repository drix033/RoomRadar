namespace Room_Radar_App.Models.ViewModels;

public class InstructorDashboardViewModel
{
    public string InstructorName { get; set; } = "Prof. D. Reyes";
    public string ActiveTab { get; set; } = "status";
    public int PendingInboxCount { get; set; }

    public IReadOnlyList<string> AvailableRoomCodes { get; set; } = Array.Empty<string>();
    public IReadOnlyList<TimeOptionViewModel> TimeOptions { get; set; } = Array.Empty<TimeOptionViewModel>();

    public StudentFloorMapViewModel FloorMap { get; set; } = new();
    public IReadOnlyList<TimetableSlotViewModel> FloorSchedules { get; set; } = Array.Empty<TimetableSlotViewModel>();
    public TimetableSlotViewModel? SelectedSchedule { get; set; }
    public string? EditingScheduleId { get; set; }

    public InstructorAddScheduleForm AddForm { get; set; } = new();
    public InstructorEditScheduleForm EditForm { get; set; } = new();

    public IReadOnlyList<PendingInboxRequestViewModel> InboxRequests { get; set; } = Array.Empty<PendingInboxRequestViewModel>();
    public IReadOnlyList<BeadleAssignmentViewModel> Beadles { get; set; } = Array.Empty<BeadleAssignmentViewModel>();
    public IReadOnlyList<SubjectChoiceViewModel> OwnedSubjects { get; set; } = Array.Empty<SubjectChoiceViewModel>();
    public IReadOnlyList<string> History { get; set; } = Array.Empty<string>();
    public InviteBeadleForm InviteBeadleForm { get; set; } = new();
    public IReadOnlyList<InvitationRow> SentInvitations { get; set; } = Array.Empty<InvitationRow>();
}

public class TimeOptionViewModel
{
    public int Minutes { get; set; }
    public string Label { get; set; } = string.Empty;
}

public class WeekdayChipsViewModel
{
    public string SelectedDay { get; set; } = "Fri";
    public string Tab { get; set; } = "schedules";
}

public class TimetableBoardViewModel
{
    public IReadOnlyList<TimetableSlotViewModel> Slots { get; set; } = Array.Empty<TimetableSlotViewModel>();
    public IReadOnlyList<RoomTileViewModel> Rooms { get; set; } = Array.Empty<RoomTileViewModel>();
    public string? SelectedSlotId { get; set; }
    public string? Controller { get; set; }
    public string? Tab { get; set; }
    public string? Day { get; set; }
    public string StatusFilter { get; set; } = "all";
    public bool HighlightOwn { get; set; }
}

public class TimetableSlotViewModel
{
    public string Id { get; set; } = string.Empty;
    public string Room { get; set; } = string.Empty;
    public int StartCol { get; set; }
    public int SpanCols { get; set; }
    public int StartMinutes { get; set; }
    public int EndMinutes { get; set; }
    public string TimeLabel { get; set; } = string.Empty;
    public string DateLabel { get; set; } = string.Empty;
    public DayOfWeek Day { get; set; } = DayOfWeek.Friday;
    public string Section { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string? CourseCode { get; set; }
    public string Faculty { get; set; } = string.Empty;
    public string Kind { get; set; } = "permanent";
    public bool IsMine { get; set; }
    public bool IsPending { get; set; }
    public bool IsNow { get; set; }
    public string? Badge { get; set; }
}

public class InstructorAddScheduleForm
{
    public string Room { get; set; } = "S510";
    public int StartMinutes { get; set; } = 600; // 10:00 AM
    public int EndMinutes { get; set; } = 720;   // 12:00 PM
    public string CourseCode { get; set; } = "COMP-018";
    public string Section { get; set; } = "BSIT31D";
    public string Subject { get; set; } = "Web Development";
    public string Professor { get; set; } = "Prof. D. Reyes";
    public string ScheduleType { get; set; } = "onetime";
    public string Day { get; set; } = "Fri";
}

public class InstructorEditScheduleForm
{
    public string ScheduleId { get; set; } = string.Empty;
    public string Room { get; set; } = "S504";
    public int StartMinutes { get; set; } = 900;
    public int EndMinutes { get; set; } = 1020;
    public string ScheduleType { get; set; } = "permanent";
}

public class PendingInboxRequestViewModel
{
    public string Id { get; set; } = string.Empty;
    public string Kind { get; set; } = "room_booking";
    public string Section { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string RequesterName { get; set; } = string.Empty;
    public string CreatedAt { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? HandoverEmail { get; set; }

    public RequestOptionSlotViewModel? Option1 { get; set; }
    public RequestOptionSlotViewModel? Option2 { get; set; }
}

public class RequestOptionSlotViewModel
{
    public int OptionNumber { get; set; }
    public string Room { get; set; } = string.Empty;
    public string DateLabel { get; set; } = string.Empty;
    public string TimeLabel { get; set; } = string.Empty;
    public string? ConflictMessage { get; set; }
}

public class BeadleAssignmentViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Section { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string CourseCode { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string StatusClass { get; set; } = "status-available";
    public string ActionLabel { get; set; } = "Remove";
}

public class InviteBeadleForm
{
    public string Email { get; set; } = string.Empty;
    public string AssignmentKey { get; set; } = string.Empty;
    public string Section { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
}
