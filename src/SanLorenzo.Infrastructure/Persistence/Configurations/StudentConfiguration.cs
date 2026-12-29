using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SanLorenzo.Domain.Entities;

namespace SanLorenzo.Infrastructure.Persistence.Configurations;

public class StudentConfiguration : IEntityTypeConfiguration<Student>
{
    public void Configure(EntityTypeBuilder<Student> builder)
    {
        builder.Property(s => s.Name).HasMaxLength(100);
        builder.Property(s => s.GradeLevel).HasMaxLength(20);
        builder.Property(s => s.Section).HasMaxLength(20);
        builder.Property(s => s.Email).HasMaxLength(255);
        builder.Property(s => s.Phone).HasMaxLength(30);

        // Para buscar rápido a los alumnos de una sección.
        builder.HasIndex(s => new { s.GradeLevel, s.Section });
    }
}