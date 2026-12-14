using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RoomRadar.Models;

public class Schedule
{
    public int Id { get; set; }

    public int RoomId { get; set; }

    [ForeignKey(nameof(RoomId))]
    public Room? Room { get; set; }

    [Required, StringLength(120)]
    public string Subject { get; set; } = string.Empty;

    [StringLength(20)]
    public string? CourseCode { get; set; }

    [Required, StringLength(120)]
    public string Professor { get; set; } = string.Empty;

    [Required, StringLength(60)]
    public string YearSection { get; set; } = string.Empty;

    public DayOfWeek DayOfWeek { get; set; }

    public TimeOnly StartTime { get; set; }

    public TimeOnly EndTime { get; set; }
}
