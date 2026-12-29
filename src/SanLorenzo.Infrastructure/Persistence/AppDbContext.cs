using Microsoft.EntityFrameworkCore;
using SanLorenzo.Domain.Entities;

namespace SanLorenzo.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Teacher> Teachers => Set<Teacher>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Grade> Grades => Set<Grade>();
    public DbSet<Attendance> Attendance => Set<Attendance>();
    public DbSet<ScheduleSlot> ScheduleSlots => Set<ScheduleSlot>();
    public DbSet<Assignment> Assignments => Set<Assignment>();
    public DbSet<Announcement> Announcements => Set<Announcement>();
    public DbSet<Broadcast> Broadcasts => Set<Broadcast>();
    public DbSet<Report> Reports => Set<Report>();
    public DbSet<BehaviorReport> BehaviorReports => Set<BehaviorReport>();
    public DbSet<SchoolSettings> SchoolSettings => Set<SchoolSettings>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Busca y aplica todas las clases IEntityTypeConfiguration de este proyecto.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
