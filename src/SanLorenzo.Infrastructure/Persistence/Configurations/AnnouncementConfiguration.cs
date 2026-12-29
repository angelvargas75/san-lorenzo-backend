using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SanLorenzo.Domain.Entities;

namespace SanLorenzo.Infrastructure.Persistence.Configurations;

public class AnnouncementConfiguration : IEntityTypeConfiguration<Announcement>
{
    public void Configure(EntityTypeBuilder<Announcement> builder)
    {
        builder.Property(a => a.Subject).HasMaxLength(200);
        builder.Property(a => a.GradeLevel).HasMaxLength(20);
        builder.Property(a => a.Section).HasMaxLength(20);
        // Message no tiene límite: queda como nvarchar(max).

        builder.HasOne(a => a.Teacher).WithMany()
            .HasForeignKey(a => a.TeacherId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(a => a.Course).WithMany()
            .HasForeignKey(a => a.CourseId).OnDelete(DeleteBehavior.Restrict);
    }
}