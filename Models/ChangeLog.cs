using System.ComponentModel.DataAnnotations;

namespace RoomRadar.Models;

public class ChangeLog
{
    public int Id { get; set; }

    public DateTime AtUtc { get; set; } = DateTime.UtcNow;

    [Required, StringLength(200)]
    public string ActorEmail { get; set; } = string.Empty;

    [Required, StringLength(120)]
    public string ActorName { get; set; } = string.Empty;

    [Required, StringLength(40)]
    public string Area { get; set; } = string.Empty;

    [Required, StringLength(400)]
    public string Summary { get; set; } = string.Empty;

    [StringLength(400)]
    public string? OldValue { get; set; }

    [StringLength(400)]
    public string? NewValue { get; set; }
}
