using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SanLorenzo.Domain.Entities;

namespace SanLorenzo.Infrastructure.Persistence.Configurations;

public class SchoolSettingsConfiguration : IEntityTypeConfiguration<SchoolSettings>
{
    public void Configure(EntityTypeBuilder<SchoolSettings> builder)
    {
        builder.ToTable("SchoolSettings", t =>
            t.HasCheckConstraint("CK_SchoolSettings_Singleton", "Id = 1"));

        // El Id no es autoincremental: siempre es 1.
        // Esto corrige el error de Configuración del backend original.
        builder.Property(s => s.Id).ValueGeneratedNever();

        builder.Property(s => s.SchoolName).HasMaxLength(150);
        builder.Property(s => s.CurrentTerm).HasMaxLength(20);
    }
}