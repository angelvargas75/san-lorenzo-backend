using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SanLorenzo.Domain.Entities;

namespace SanLorenzo.Infrastructure.Persistence.Configurations;

public class CourseConfiguration : IEntityTypeConfiguration<Course>
{
    public void Configure(EntityTypeBuilder<Course> builder)
    {
        builder.Property(c => c.Name).HasMaxLength(100);
        builder.Property(c => c.GradeLevel).HasMaxLength(20);
        builder.Property(c => c.Section).HasMaxLength(20);
        builder.Property(c => c.Color).HasMaxLength(20);
        builder.Property(c => c.ScheduleText).HasMaxLength(100);

        // Restrict: no se puede borrar un docente que todavía dicta cursos.
        builder.HasOne(c => c.Teacher).WithMany(t => t.Courses)
            .HasForeignKey(c => c.TeacherId).OnDelete(DeleteBehavior.Restrict);

        // Para buscar rápido los cursos de una sección (los que ve un alumno).
        builder.HasIndex(c => new { c.GradeLevel, c.Section });
    }
}