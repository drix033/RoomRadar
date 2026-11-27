using Microsoft.EntityFrameworkCore;
using RoomRadar.Models;

namespace RoomRadar.Data;

/// <summary>
/// Sample data so a fresh checkout renders the room browser. Replace with the
/// confirmed room inventory once it is supplied.
/// </summary>
public static class SeedData
{
    public static async Task EnsureSeededAsync(AppDbContext db, CancellationToken cancellationToken = default)
    {
        if (await db.Rooms.AnyAsync(cancellationToken))
        {
            return;
        }

        var rooms = new[]
        {
            new Room { Code = "SW5-501", Name = "Room 501", Capacity = 45 },
            new Room { Code = "SW5-502", Name = "Room 502", Capacity = 40 },
            new Room { Code = "SW5-503", Name = "Room 503", Capacity = 40 },
            new Room { Code = "SW5-504", Name = "Room 504", Capacity = 35 },
            new Room { Code = "SW5-505", Name = "Room 505", Capacity = 35 },
            new Room
            {
                Code = "SW5-506",
                Name = "Room 506",
                Capacity = 40,
                MaintenanceStatus = RoomMaintenanceStatus.Broken
            }
        };

        db.Rooms.AddRange(rooms);
        await db.SaveChangesAsync(cancellationToken);

        var schedules = new[]
        {
            new Schedule
            {
                RoomId = rooms[0].Id,
                Subject = "Introduction to Computing",
                Professor = "Prof. Dela Cruz",
                YearSection = "BSIT 2-1",
                DayOfWeek = DayOfWeek.Monday,
                StartTime = new TimeOnly(8, 0),
                EndTime = new TimeOnly(9, 30)
            },
            new Schedule
            {
                RoomId = rooms[0].Id,
                Subject = "Introduction to Computing",
                Professor = "Prof. Dela Cruz",
                YearSection = "BSIT 2-1",
                DayOfWeek = DayOfWeek.Wednesday,
                StartTime = new TimeOnly(8, 0),
                EndTime = new TimeOnly(9, 30)
            },
            new Schedule
            {
                RoomId = rooms[1].Id,
                Subject = "Data Structures",
                Professor = "Prof. Santos",
                YearSection = "BSCS 2-2",
                DayOfWeek = DayOfWeek.Tuesday,
                StartTime = new TimeOnly(10, 0),
                EndTime = new TimeOnly(11, 30)
            },
            new Schedule
            {
                RoomId = rooms[1].Id,
                Subject = "Data Structures",
                Professor = "Prof. Santos",
                YearSection = "BSCS 2-2",
                DayOfWeek = DayOfWeek.Thursday,
                StartTime = new TimeOnly(10, 0),
                EndTime = new TimeOnly(11, 30)
            },
            new Schedule
            {
                RoomId = rooms[2].Id,
                Subject = "Discrete Mathematics",
                Professor = "Prof. Reyes",
                YearSection = "BSIT 2-3",
                DayOfWeek = DayOfWeek.Friday,
                StartTime = new TimeOnly(13, 0),
                EndTime = new TimeOnly(14, 30)
            },
            new Schedule
            {
                RoomId = rooms[3].Id,
                Subject = "Web Systems and Technologies",
                Professor = "Prof. Bautista",
                YearSection = "BSIT 3-1",
                DayOfWeek = DayOfWeek.Monday,
                StartTime = new TimeOnly(15, 0),
                EndTime = new TimeOnly(16, 30)
            },
            new Schedule
            {
                RoomId = rooms[5].Id,
                Subject = "Operating Systems",
                Professor = "Prof. Lim",
                YearSection = "BSCS 3-2",
                DayOfWeek = DayOfWeek.Monday,
                StartTime = new TimeOnly(9, 0),
                EndTime = new TimeOnly(10, 30)
            }
        };

        db.Schedules.AddRange(schedules);
        await db.SaveChangesAsync(cancellationToken);
    }
}
