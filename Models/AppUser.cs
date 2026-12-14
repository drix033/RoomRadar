using System.ComponentModel.DataAnnotations;

namespace RoomRadar.Models;

public class AppUser
{
    public int Id { get; set; }

    [Required, StringLength(200)]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(500)]
    public string PasswordHash { get; set; } = string.Empty;

    [Required, StringLength(120)]
    public string DisplayName { get; set; } = string.Empty;

    [Required, StringLength(40)]
    public string Role { get; set; } = "professor";

    public bool IsActive { get; set; }

    public bool IsRejected { get; set; }

    public bool IsDemo { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
