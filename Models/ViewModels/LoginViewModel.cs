using System.ComponentModel.DataAnnotations;

namespace Room_Radar_App.Models.ViewModels;

public class LoginViewModel
{
    public int Step { get; set; } = 1;

    [Required(ErrorMessage = "Enter your personal email address.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Enter your password.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    public string OtpCode { get; set; } = string.Empty;

    public string? PendingRole { get; set; }
    public string? PendingRoleBadge { get; set; }
    public string? PendingDisplayName { get; set; }

    public int OtpExpiresInSeconds { get; set; } = 600;
    public int RemainingAttempts { get; set; } = 3;
    public bool CodeInvalidated { get; set; }
    public bool RedirectedFromStudent { get; set; }
    public string? DevMailboxCode { get; set; }
}

public class RegisterViewModel
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, MinLength(8)]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Required, StringLength(120, MinimumLength = 2)]
    public string DisplayName { get; set; } = string.Empty;

    [Required]
    public string Role { get; set; } = "professor";
}

public class ForgotPasswordViewModel
{
    public int Step { get; set; } = 1;

    [Required(ErrorMessage = "Enter your personal email address.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    public string Email { get; set; } = string.Empty;

    public string Code { get; set; } = string.Empty;

    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [DataType(DataType.Password)]
    public string ConfirmPassword { get; set; } = string.Empty;

    public int RemainingAttempts { get; set; } = 3;
    public bool CodeInvalidated { get; set; }
    public string? DevMailboxCode { get; set; }
}
