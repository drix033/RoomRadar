namespace Room_Radar_App.Models.ViewModels;

public class BeadleDashboardViewModel
{
    public string BeadleName { get; set; } = "Maria Lopez";
    public string Section { get; set; } = "BSIT31D";
    public string Subject { get; set; } = "Web Development";
    public string InstructorName { get; set; } = "Prof. D. Reyes";
    public string ActiveTab { get; set; } = "schedule";
    public int PendingRequestCount { get; set; }

    public IReadOnlyList<RoomChoiceViewModel> RoomChoices { get; set; } = Array.Empty<RoomChoiceViewModel>();
    public IReadOnlyList<TimeOptionViewModel> TimeOptions { get; set; } = Array.Empty<TimeOptionViewModel>();
    public IReadOnlyList<DateChoiceViewModel> DateChoices { get; set; } = Array.Empty<DateChoiceViewModel>();

    public IReadOnlyList<SubjectChoiceViewModel> AssignedSubjects { get; set; } = Array.Empty<SubjectChoiceViewModel>();
    public IReadOnlyList<BeadleSectionScheduleViewModel> SectionSchedules { get; set; } = Array.Empty<BeadleSectionScheduleViewModel>();
    public IReadOnlyList<TimetableSlotViewModel> FloorSchedules { get; set; } = Array.Empty<TimetableSlotViewModel>();
    public BeadleDualRequestForm RequestForm { get; set; } = new();
    public IReadOnlyList<BeadleRequestTrackerViewModel> SubmittedRequests { get; set; } = Array.Empty<BeadleRequestTrackerViewModel>();
    public BeadleHandoverForm HandoverForm { get; set; } = new();
}

public sealed class BeadleViewModels : BeadleDashboardViewModel { }

public class RoomChoiceViewModel
{
    public string Code { get; set; } = string.Empty;
    public bool IsLocked { get; set; }
    public string? LockLabel { get; set; }
}

public class DateChoiceViewModel
{
    public string Key { get; set; } = string.Empty;
    public string WeekLabel { get; set; } = string.Empty;
    public string DayShort { get; set; } = string.Empty;
    public string DayNum { get; set; } = string.Empty;
}

public class BeadleSectionScheduleViewModel
{
    public string Room { get; set; } = string.Empty;
    public string TimeLabel { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Faculty { get; set; } = string.Empty;
    public string DateLabel { get; set; } = string.Empty;
    public string Kind { get; set; } = "permanent";
    public bool IsPending { get; set; }
    public string StatusLabel { get; set; } = "Confirmed";
}

public sealed class SubjectChoiceViewModel
{
    public string Key { get; set; } = string.Empty;
    public string Section { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string CourseCode { get; set; } = string.Empty;
    public string Label => string.IsNullOrWhiteSpace(CourseCode)
        ? $"{Section} · {Subject}"
        : $"{Section} · {CourseCode} · {Subject}";
}

public class BeadleDualRequestForm
{
    public string AssignmentKey { get; set; } = string.Empty;
    public string Opt1Date { get; set; } = "Fri, Dec 4";
    public string Opt1Room { get; set; } = "S510";
    public int? Opt1StartMinutes { get; set; } = 600; // 10:00 AM
    public int? Opt1EndMinutes { get; set; } = 720;   // 12:00 PM

    public string? Opt2Date { get; set; }
    public string? Opt2Room { get; set; }
    public int? Opt2StartMinutes { get; set; }
    public int? Opt2EndMinutes { get; set; }
}

public class BeadleRequestTrackerViewModel
{
    public string Id { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Section { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = "pending_professor";
    public string StatusBadgeText { get; set; } = "At Instructor";
    public string StatusBadgeClass { get; set; } = "status-broken";
    public int StageIndex { get; set; } = 1;
    public bool IsRejected { get; set; }
}

public class BeadleHandoverForm
{
    public string AssignmentKey { get; set; } = string.Empty;
    public string RecipientEmail { get; set; } = string.Empty;
}
