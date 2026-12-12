namespace Room_Radar_App.Models.ViewModels;

public class PortalHomeViewModel
{
    public bool HasVerifiedStudentSession { get; set; }
    public string? VerifiedStudentEmail { get; set; }
    public bool HasStaffSession { get; set; }
    public string? StaffDisplayName { get; set; }
    public string? StaffRole { get; set; }
    public int AvailableRoomsCount { get; set; } = 3;
    public int InUseRoomsCount { get; set; } = 3;
}
