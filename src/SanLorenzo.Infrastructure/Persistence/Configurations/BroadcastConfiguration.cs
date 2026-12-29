using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SanLorenzo.Domain.Entities;

namespace SanLorenzo.Infrastructure.Persistence.Configurations;

public class BroadcastConfiguration : IEntityTypeConfiguration<Broadcast>
{
    public void Configure(EntityTypeBuilder<Broadcast> builder)
    {
        builder.Property(b => b.Subject).HasMaxLength(200);
        builder.Property(b => b.Audience).HasConversion<string>().HasMaxLength(20);
        builder.Property(b => b.GradeLevel).HasMaxLength(20);
    }
}