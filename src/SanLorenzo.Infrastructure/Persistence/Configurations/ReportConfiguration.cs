using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SanLorenzo.Domain.Entities;

namespace SanLorenzo.Infrastructure.Persistence.Configurations;

public class ReportConfiguration : IEntityTypeConfiguration<Report>
{
    public void Configure(EntityTypeBuilder<Report> builder)
    {
        builder.Property(r => r.GradeLevel).HasMaxLength(20);
        builder.Property(r => r.Term).HasMaxLength(20);

        builder.HasOne(r => r.Teacher).WithMany()
            .HasForeignKey(r => r.TeacherId).OnDelete(DeleteBehavior.Restrict);
    }
}