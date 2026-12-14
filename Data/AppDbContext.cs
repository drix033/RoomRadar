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

    public DbSet<AppUser> Users => Set<AppUser>();

    public DbSet<EmailMessage> EmailMessages => Set<EmailMessage>();

    public DbSet<LoginCode> LoginCodes => Set<LoginCode>();

    public DbSet<ChangeLog> ChangeLogs => Set<ChangeLog>();

    public DbSet<WorkflowState> WorkflowStates => Set<WorkflowState>();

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

        modelBuilder.Entity<AppUser>()
            .HasIndex(user => user.Email)
            .IsUnique();

        base.OnModelCreating(modelBuilder);
    }
}
