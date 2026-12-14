using System.ComponentModel.DataAnnotations;

namespace RoomRadar.Models;

public class EmailMessage
{
    public int Id { get; set; }

    [Required, StringLength(200)]
    public string ToAddress { get; set; } = string.Empty;

    [Required, StringLength(200)]
    public string Subject { get; set; } = string.Empty;

    [Required]
    public string Body { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
