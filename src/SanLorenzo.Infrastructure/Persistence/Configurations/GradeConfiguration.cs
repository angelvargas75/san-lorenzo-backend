using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SanLorenzo.Domain.Entities;

namespace SanLorenzo.Infrastructure.Persistence.Configurations;

public class GradeConfiguration : IEntityTypeConfiguration<Grade>
{
    public void Configure(EntityTypeBuilder<Grade> builder)
    {
        // Segunda defensa: aunque alguien escriba directo en SQL, la nota queda entre 0 y 20.
        builder.ToTable("Grades", t => t.HasCheckConstraint(
            "CK_Grades_ScoresRange",
            "Score1 BETWEEN 0 AND 20 AND Score2 BETWEEN 0 AND 20 AND Score3 BETWEEN 0 AND 20 " +
            "AND Score4 BETWEEN 0 AND 20 AND Score5 BETWEEN 0 AND 20"));

        builder.Property(g => g.Term).HasMaxLength(20);

        // decimal(4,2): hasta 2 enteros y 2 decimales, por ejemplo 20.00
        builder.Property(g => g.Score1).HasPrecision(4, 2);
        builder.Property(g => g.Score2).HasPrecision(4, 2);
        builder.Property(g => g.Score3).HasPrecision(4, 2);
        builder.Property(g => g.Score4).HasPrecision(4, 2);
        builder.Property(g => g.Score5).HasPrecision(4, 2);
        builder.Property(g => g.Average).HasPrecision(4, 2);

        builder.HasOne(g => g.Student).WithMany(s => s.Grades)
            .HasForeignKey(g => g.StudentId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(g => g.Course).WithMany(c => c.Grades)
            .HasForeignKey(g => g.CourseId).OnDelete(DeleteBehavior.Restrict);

        // Un solo registro de notas por alumno, curso y periodo.
        builder.HasIndex(g => new { g.StudentId, g.CourseId, g.Term }).IsUnique();
    }
}