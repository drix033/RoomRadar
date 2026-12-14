using RoomRadar.Models;
using RoomRadar.Services;

namespace RoomRadar.Tests;

public class RoomStatusRulesTests
{
    // 2026-11-23 is a Monday.
    private static readonly DateTime MondayMorning = new(2026, 11, 23, 8, 0, 0);

    private static Room MakeRoom(RoomMaintenanceStatus status = RoomMaintenanceStatus.Operational) =>
        new() { Id = 1, Code = "SW5-501", Name = "Room 501", Capacity = 45, MaintenanceStatus = status };

    private static Schedule MakeSchedule(DayOfWeek day, int startHour, int endHour) => new()
    {
        RoomId = 1,
        Subject = "Introduction to Computing",
        Professor = "Prof. Dela Cruz",
        YearSection = "BSIT 2-1",
        DayOfWeek = day,
        StartTime = new TimeOnly(startHour, 0),
        EndTime = new TimeOnly(endHour, 0)
    };

    [Fact]
    public void DateLabelMapsToItsWeekday()
    {
        Assert.Equal(DayOfWeek.Friday, Room_Radar_App.Models.PlaceholderFloorData.DayOfLabel("Fri, Dec 18"));
        Assert.Equal(DayOfWeek.Thursday, Room_Radar_App.Models.PlaceholderFloorData.DayOfLabel("Thu, Dec 17"));
        Assert.Equal(DayOfWeek.Friday, Room_Radar_App.Models.PlaceholderFloorData.DayOfLabel(null));
    }

    [Fact]
    public void TouchingRangesAreNotAnOverlap()
    {
        Assert.False(ScheduleOverlap.Conflicts(480, 540, 540, 600));
        Assert.True(ScheduleOverlap.Conflicts(480, 541, 540, 600));
    }

    [Fact]
    public void ReturnsAvailableWhenNoClassIsScheduled()
    {
        var status = RoomStatusRules.Resolve(MakeRoom(), Array.Empty<Schedule>(), MondayMorning);

        Assert.Equal(RoomStatusRules.Available, status);
    }

    [Fact]
    public void ReturnsInUseAtTheScheduledStartTime()
    {
        var schedules = new[] { MakeSchedule(DayOfWeek.Monday, 8, 9) };

        var status = RoomStatusRules.Resolve(MakeRoom(), schedules, MondayMorning);

        Assert.Equal(RoomStatusRules.InUse, status);
    }

    [Fact]
    public void ReturnsAvailableAtTheScheduledEndTime()
    {
        var schedules = new[] { MakeSchedule(DayOfWeek.Monday, 8, 9) };
        var endTime = new DateTime(2026, 11, 23, 9, 0, 0);

        var status = RoomStatusRules.Resolve(MakeRoom(), schedules, endTime);

        Assert.Equal(RoomStatusRules.Available, status);
    }

    [Fact]
    public void ReturnsAvailableBeforeTheScheduledStartTime()
    {
        var schedules = new[] { MakeSchedule(DayOfWeek.Monday, 8, 9) };
        var beforeStart = new DateTime(2026, 11, 23, 7, 59, 0);

        var status = RoomStatusRules.Resolve(MakeRoom(), schedules, beforeStart);

        Assert.Equal(RoomStatusRules.Available, status);
    }

    [Fact]
    public void IgnoresSchedulesForOtherDays()
    {
        var schedules = new[] { MakeSchedule(DayOfWeek.Tuesday, 8, 9) };

        var status = RoomStatusRules.Resolve(MakeRoom(), schedules, MondayMorning);

        Assert.Equal(RoomStatusRules.Available, status);
    }

    [Fact]
    public void BrokenOverridesScheduleDerivedStatus()
    {
        var schedules = new[] { MakeSchedule(DayOfWeek.Monday, 8, 9) };

        var status = RoomStatusRules.Resolve(
            MakeRoom(RoomMaintenanceStatus.Broken), schedules, MondayMorning);

        Assert.Equal(RoomStatusRules.Broken, status);
    }

    [Fact]
    public void UnusableOverridesScheduleDerivedStatus()
    {
        var schedules = new[] { MakeSchedule(DayOfWeek.Monday, 8, 9) };

        var status = RoomStatusRules.Resolve(
            MakeRoom(RoomMaintenanceStatus.Unusable), schedules, MondayMorning);

        Assert.Equal(RoomStatusRules.Unusable, status);
    }

    [Fact]
    public void FindActiveScheduleReturnsTheClassInSession()
    {
        var schedules = new[] { MakeSchedule(DayOfWeek.Monday, 8, 9) };

        var active = RoomStatusRules.FindActiveSchedule(schedules, MondayMorning);

        Assert.NotNull(active);
        Assert.Equal("Introduction to Computing", active.Subject);
    }
}
