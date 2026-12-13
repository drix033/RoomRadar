using System.ComponentModel.DataAnnotations;

namespace RoomRadar.Models.ViewModels;

public sealed class InstructorViewModels : InstructorDashboardViewModel { }

public sealed class InstructorTabViewModel
{
    [Required] public string Tab { get; set; } = "schedules";
}
