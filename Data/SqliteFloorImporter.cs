using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using RoomRadar.Models;

namespace RoomRadar.Data;

public static class SqliteFloorImporter
{
    public static async Task<bool> TryImportAsync(AppDbContext db, string sqlitePath, CancellationToken cancellationToken = default)
    {
        if (!File.Exists(sqlitePath) || await db.Rooms.AnyAsync(cancellationToken))
        {
            return false;
        }

        await using var connection = new SqliteConnection($"Data Source={sqlitePath}");
        await connection.OpenAsync(cancellationToken);

        var rooms = new List<(int OldId, Room Room)>();
        await using (var command = connection.CreateCommand())
        {
            command.CommandText = "SELECT Id, Code, Name, Floor, Capacity, MaintenanceStatus FROM Rooms";
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                rooms.Add((reader.GetInt32(0), new Room
                {
                    Code = reader.GetString(1),
                    Name = reader.GetString(2),
                    Floor = reader.GetString(3),
                    Capacity = reader.GetInt32(4),
                    MaintenanceStatus = (RoomMaintenanceStatus)reader.GetInt32(5)
                }));
            }
        }

        if (rooms.Count == 0) return false;

        var scheduleRows = new List<(int RoomId, Schedule Schedule)>();
        await using (var command = connection.CreateCommand())
        {
            command.CommandText = "SELECT RoomId, Subject, Professor, YearSection, DayOfWeek, StartTime, EndTime FROM Schedules";
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                scheduleRows.Add((reader.GetInt32(0), new Schedule
                {
                    Subject = reader.GetString(1),
                    Professor = reader.GetString(2),
                    YearSection = reader.GetString(3),
                    DayOfWeek = (DayOfWeek)reader.GetInt32(4),
                    StartTime = TimeOnly.Parse(reader.GetString(5)),
                    EndTime = TimeOnly.Parse(reader.GetString(6))
                }));
            }
        }

        var idMap = new Dictionary<int, int>();
        foreach (var (oldId, room) in rooms)
        {
            db.Rooms.Add(room);
            await db.SaveChangesAsync(cancellationToken);
            idMap[oldId] = room.Id;
        }

        foreach (var (roomId, schedule) in scheduleRows)
        {
            if (!idMap.TryGetValue(roomId, out var newId)) continue;
            schedule.RoomId = newId;
            db.Schedules.Add(schedule);
        }

        await db.SaveChangesAsync(cancellationToken);
        return true;
    }
}
