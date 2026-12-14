namespace RoomRadar.Services;

/// <summary>
/// A class that ends at the same minute the next one starts is not an overlap.
/// </summary>
public static class ScheduleOverlap
{
    public static bool Conflicts(int startMinutes, int endMinutes, int otherStart, int otherEnd) =>
        startMinutes < otherEnd && endMinutes > otherStart;
}
