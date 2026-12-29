using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SanLorenzo.Domain.Entities;

namespace SanLorenzo.Infrastructure.Persistence.Configurations;

public class ScheduleSlotConfiguration : IEntityTypeConfiguration<ScheduleSlot>
{
    public void Configure(EntityTypeBuilder<ScheduleSlot> builder)
    {
        builder.ToTable("ScheduleSlots", t =>
        {
            t.HasCheckConstraint("CK_ScheduleSlots_Day", "DayOfWeek BETWEEN 0 AND 6");
            t.HasCheckConstraint("CK_ScheduleSlots_Time", "EndTime > StartTime");
        });

        builder.Property(s => s.Icon).HasMaxLength(50);

        builder.HasOne(s => s.Course).WithMany(c => c.ScheduleSlots)
            .HasForeignKey(s => s.CourseId).OnDelete(DeleteBehavior.Cascade);
    }
}