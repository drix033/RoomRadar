using System.ComponentModel.DataAnnotations;

namespace Room_Radar_App.Models.ViewModels;

public sealed class InstructorViewModels : InstructorDashboardViewModel { }

public sealed class InstructorTabViewModel
{
    [Required] public string Tab { get; set; } = "schedules";
}
