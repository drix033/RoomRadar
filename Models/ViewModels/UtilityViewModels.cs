using System.ComponentModel.DataAnnotations;

namespace Room_Radar_App.Models.ViewModels;

public sealed class UtilityViewModels
{
    public string ActiveTab { get; set; } = "rooms";
    public StudentFloorMapViewModel FloorMap { get; set; } = new();
    public IReadOnlyList<UtilityRoomViewModel> Rooms { get; set; } = Array.Empty<UtilityRoomViewModel>();
    public IReadOnlyList<PendingInboxRequestViewModel> FinalApprovals { get; set; } = Array.Empty<PendingInboxRequestViewModel>();
    public IReadOnlyList<TimetableSlotViewModel> Schedules { get; set; } = Array.Empty<TimetableSlotViewModel>();
    public TimetableSlotViewModel? SelectedSchedule { get; set; }
    public string? EditingScheduleId { get; set; }
    public IReadOnlyList<string> FacultyInvites { get; set; } = Array.Empty<string>();
    public IReadOnlyList<BeadleAssignmentViewModel> Beadles { get; set; } = Array.Empty<BeadleAssignmentViewModel>();
    public IReadOnlyList<string> AuditLogs { get; set; } = Array.Empty<string>();
    public IReadOnlyList<AccountApprovalItem> PendingAccounts { get; set; } = Array.Empty<AccountApprovalItem>();
    public IReadOnlyList<string> RoomCodes { get; set; } = Array.Empty<string>();
    public IReadOnlyList<TimeOptionViewModel> TimeOptions { get; set; } = Array.Empty<TimeOptionViewModel>();
    public InstructorAddScheduleForm ScheduleForm { get; set; } = new();
}

public sealed class UtilityRoomViewModel
{
    public string Code { get; set; } = string.Empty;
    public string Status { get; set; } = "Available";
    public string Note { get; set; } = string.Empty;
}

public sealed class UtilityRoomActionViewModel
{
    [Required] public string Room { get; set; } = string.Empty;
    [Required, StringLength(240)] public string Reason { get; set; } = string.Empty;
    [Required] public string Status { get; set; } = string.Empty;
}

public sealed class AccountApprovalItem
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
}

public sealed class UtilityFacultyInviteViewModel
{
    [Required, EmailAddress] public string FacultyEmail { get; set; } = string.Empty;
}
