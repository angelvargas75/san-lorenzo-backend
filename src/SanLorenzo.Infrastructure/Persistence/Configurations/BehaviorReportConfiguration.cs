using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SanLorenzo.Domain.Entities;

namespace SanLorenzo.Infrastructure.Persistence.Configurations;

public class BehaviorReportConfiguration : IEntityTypeConfiguration<BehaviorReport>
{
    public void Configure(EntityTypeBuilder<BehaviorReport> builder)
    {
        builder.Property(b => b.Description).HasMaxLength(500);

        builder.HasOne(b => b.Student).WithMany()
            .HasForeignKey(b => b.StudentId).OnDelete(DeleteBehavior.Cascade);

        // Para listar rápido los reportes por fecha en el panel del coordinador.
        builder.HasIndex(b => b.Date);
    }
}