using RoomRadar.Models;

namespace RoomRadar.Models.ViewModels;

public class RoomCardViewModel
{
    public required Room Room { get; init; }

    public required string Status { get; init; }

    public Schedule? CurrentSchedule { get; init; }
}

public class RoomDetailsViewModel
{
    public required Room Room { get; init; }

    public required string Status { get; init; }

    public Schedule? CurrentSchedule { get; init; }

    public IReadOnlyList<Schedule> Schedules { get; init; } = Array.Empty<Schedule>();
}
