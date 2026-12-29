using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SanLorenzo.Domain.Entities;

namespace SanLorenzo.Infrastructure.Persistence.Configurations;

public class AttendanceConfiguration : IEntityTypeConfiguration<Attendance>
{
    public void Configure(EntityTypeBuilder<Attendance> builder)
    {
        builder.ToTable("Attendance");

        builder.HasOne(a => a.Student).WithMany(s => s.AttendanceRecords)
            .HasForeignKey(a => a.StudentId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(a => a.Course).WithMany(c => c.AttendanceRecords)
            .HasForeignKey(a => a.CourseId).OnDelete(DeleteBehavior.Restrict);

        // Un registro por alumno, curso y día.
        builder.HasIndex(a => new { a.StudentId, a.CourseId, a.Date }).IsUnique();

        // Para cargar rápido la asistencia de un curso en una fecha.
        builder.HasIndex(a => new { a.CourseId, a.Date });
    }
}