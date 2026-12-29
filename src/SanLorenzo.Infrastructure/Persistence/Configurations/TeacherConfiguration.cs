using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SanLorenzo.Domain.Entities;

namespace SanLorenzo.Infrastructure.Persistence.Configurations;

public class TeacherConfiguration : IEntityTypeConfiguration<Teacher>
{
    public void Configure(EntityTypeBuilder<Teacher> builder)
    {
        builder.Property(t => t.FullName).HasMaxLength(100);
        builder.Property(t => t.Email).HasMaxLength(255);
        builder.Property(t => t.Position).HasMaxLength(50);
        builder.Property(t => t.Subjects).HasMaxLength(255);

        builder.HasIndex(t => t.Email).IsUnique();
    }
}