using Microsoft.EntityFrameworkCore;
using RoomRadar.Models;

namespace RoomRadar.Data;

/// <summary>
/// Sample data so a fresh checkout renders the room browser.
/// S505 and S506 stay stored as faculty rooms. They are not lecture labs.
/// </summary>
public static class SeedData
{
    public static async Task EnsureSeededAsync(AppDbContext db, CancellationToken cancellationToken = default)
    {
        if (await db.Rooms.AnyAsync(cancellationToken))
        {
            await EnsureDesignFloorRoomsAsync(db, cancellationToken);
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
        await EnsureDesignFloorRoomsAsync(db, cancellationToken);
    }

    /// <summary>
    /// The public blueprint draws S511, S510, and S508 across the north row.
    /// Existing databases already contain S501–S506, so those three rooms are added when missing.
    /// </summary>
    private static async Task EnsureDesignFloorRoomsAsync(AppDbContext db, CancellationToken cancellationToken)
    {
        var s508 = await EnsureRoomAsync(db, "SW5-508", "Maintenance Lock", 40, RoomMaintenanceStatus.Unusable, cancellationToken);
        var s510 = await EnsureRoomAsync(db, "SW5-510", "Projector & Whiteboard", 45, RoomMaintenanceStatus.Operational, cancellationToken);
        var s511 = await EnsureRoomAsync(db, "SW5-511", "Incomplete Equipment", 40, RoomMaintenanceStatus.Operational, cancellationToken);

        if (!await db.Schedules.AnyAsync(schedule => schedule.RoomId == s510.Id, cancellationToken))
        {
            db.Schedules.AddRange(
                new Schedule
                {
                    RoomId = s510.Id,
                    Subject = "Information Assurance",
                    Professor = "Prof. K. Lim",
                    YearSection = "BSIT32N",
                    DayOfWeek = DayOfWeek.Friday,
                    StartTime = new TimeOnly(16, 0),
                    EndTime = new TimeOnly(18, 0)
                },
                new Schedule
                {
                    RoomId = s510.Id,
                    Subject = "Information Assurance",
                    Professor = "Prof. K. Lim",
                    YearSection = "BSIT32N",
                    DayOfWeek = DayOfWeek.Friday,
                    StartTime = new TimeOnly(19, 0),
                    EndTime = new TimeOnly(21, 0)
                });
        }

        if (!await db.Schedules.AnyAsync(schedule => schedule.RoomId == s511.Id, cancellationToken))
        {
            db.Schedules.Add(new Schedule
            {
                RoomId = s511.Id,
                Subject = "Software Engineering",
                Professor = "Prof. J. Navarro",
                YearSection = "BSCS41N",
                DayOfWeek = DayOfWeek.Friday,
                StartTime = new TimeOnly(13, 0),
                EndTime = new TimeOnly(16, 0)
            });
        }

        if (db.ChangeTracker.HasChanges())
        {
            await db.SaveChangesAsync(cancellationToken);
        }
    }

    private static async Task<Room> EnsureRoomAsync(
        AppDbContext db,
        string code,
        string name,
        int capacity,
        RoomMaintenanceStatus status,
        CancellationToken cancellationToken)
    {
        var room = await db.Rooms.FirstOrDefaultAsync(candidate => candidate.Code == code, cancellationToken);
        if (room is not null)
        {
            return room;
        }

        room = new Room
        {
            Code = code,
            Name = name,
            Capacity = capacity,
            MaintenanceStatus = status
        };
        db.Rooms.Add(room);
        await db.SaveChangesAsync(cancellationToken);
        return room;
    }
}
