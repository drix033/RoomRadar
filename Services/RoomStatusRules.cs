using RoomRadar.Models;

namespace RoomRadar.Services;

/// <summary>
/// Room status precedence: Broken/Unusable override schedule-derived status.
/// Schedule boundaries follow the agreed half-open window, start inclusive and end exclusive.
/// </summary>
public static class RoomStatusRules
{
    public const string Available = "Available";
    public const string InUse = "In Use";
    public const string Broken = "Broken";
    public const string Unusable = "Unusable";

    public static string Resolve(Room room, IEnumerable<Schedule> schedules, DateTime nowInManila)
    {
        if (room.MaintenanceStatus == RoomMaintenanceStatus.Broken)
        {
            return Broken;
        }

        if (room.MaintenanceStatus == RoomMaintenanceStatus.Unusable)
        {
            return Unusable;
        }

        return FindActiveSchedule(schedules, nowInManila) is null ? Available : InUse;
    }

    /// <summary>Bootstrap badge class for a status, kept with the rule that produces it.</summary>
    public static string BadgeClass(string status) => status switch
    {
        Available => "text-bg-success",
        InUse => "text-bg-primary",
        Broken => "text-bg-danger",
        Unusable => "text-bg-secondary",
        _ => "text-bg-light"
    };

    public static Schedule? FindActiveSchedule(IEnumerable<Schedule> schedules, DateTime nowInManila)
    {
        var currentTime = TimeOnly.FromDateTime(nowInManila);

        return schedules.FirstOrDefault(schedule =>
            schedule.DayOfWeek == nowInManila.DayOfWeek &&
            schedule.StartTime <= currentTime &&
            currentTime < schedule.EndTime);
    }
}
