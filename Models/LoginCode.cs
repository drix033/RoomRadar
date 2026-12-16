using System.ComponentModel.DataAnnotations;

namespace RoomRadar.Models;

public class LoginCode
{
    public int Id { get; set; }

    [Required, StringLength(200)]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(20)]
    public string Purpose { get; set; } = "signin";

    [Required, StringLength(200)]
    public string CodeHash { get; set; } = string.Empty;

    public DateTime ExpiresAtUtc { get; set; }

    public int FailedAttempts { get; set; }

    public bool Used { get; set; }
}
