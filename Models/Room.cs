using System.ComponentModel.DataAnnotations;

namespace RoomRadar.Models;

public enum RoomMaintenanceStatus
{
    Operational = 0,
    Broken = 1,
    Unusable = 2
}

public class Room
{
    public int Id { get; set; }

    [Required, StringLength(20)]
    public string Code { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Floor { get; set; } = "5th floor, South Wing";

    [Range(0, 500)]
    public int Capacity { get; set; }

    public RoomMaintenanceStatus MaintenanceStatus { get; set; } = RoomMaintenanceStatus.Operational;

    public ICollection<Schedule> Schedules { get; set; } = new List<Schedule>();
}
