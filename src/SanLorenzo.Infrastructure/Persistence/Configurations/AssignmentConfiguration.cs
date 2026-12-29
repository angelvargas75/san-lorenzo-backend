using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SanLorenzo.Domain.Entities;

namespace SanLorenzo.Infrastructure.Persistence.Configurations;

public class AssignmentConfiguration : IEntityTypeConfiguration<Assignment>
{
    public void Configure(EntityTypeBuilder<Assignment> builder)
    {
        builder.ToTable("Assignments", t =>
            t.HasCheckConstraint("CK_Assignments_Dates", "DueDate >= StartDate"));

        builder.Property(a => a.Title).HasMaxLength(150);
        builder.Property(a => a.Type).HasConversion<string>().HasMaxLength(10);

        builder.HasOne(a => a.Course).WithMany()
            .HasForeignKey(a => a.CourseId).OnDelete(DeleteBehavior.Cascade);
    }
}