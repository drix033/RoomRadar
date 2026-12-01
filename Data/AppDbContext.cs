using Microsoft.EntityFrameworkCore;
using RoomRadar.Models;

namespace RoomRadar.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Room> Rooms => Set<Room>();

    public DbSet<Schedule> Schedules => Set<Schedule>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Room>()
            .HasIndex(room => room.Code)
            .IsUnique();

        modelBuilder.Entity<Schedule>()
            .HasOne(schedule => schedule.Room)
            .WithMany(room => room.Schedules)
            .HasForeignKey(schedule => schedule.RoomId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Schedule>()
            .HasIndex(schedule => new { schedule.RoomId, schedule.DayOfWeek });

        base.OnModelCreating(modelBuilder);
    }
}
