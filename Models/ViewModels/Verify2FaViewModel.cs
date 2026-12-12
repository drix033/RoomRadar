using System.ComponentModel.DataAnnotations;

namespace Room_Radar_App.Models.ViewModels;

public class Verify2FaViewModel
{
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Enter the 6-digit verification code.")]
    [RegularExpression(@"^\d{6}$", ErrorMessage = "Enter a valid 6-digit verification code.")]
    public string OtpCode { get; set; } = string.Empty;
}
