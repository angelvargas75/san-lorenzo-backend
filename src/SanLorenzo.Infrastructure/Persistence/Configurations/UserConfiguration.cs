using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SanLorenzo.Domain.Entities;

namespace SanLorenzo.Infrastructure.Persistence.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        // La base rechaza cuentas incoherentes, como un docente sin TeacherId.
        builder.ToTable("Users", t => t.HasCheckConstraint(
            "CK_Users_ProfileMatchesRole",
            "(Role = 'Teacher' AND TeacherId IS NOT NULL AND StudentId IS NULL) OR " +
            "(Role = 'Student' AND StudentId IS NOT NULL AND TeacherId IS NULL) OR " +
            "(Role = 'Coordinator' AND TeacherId IS NULL AND StudentId IS NULL)"));

        builder.Property(u => u.Email).HasMaxLength(255);
        builder.Property(u => u.FullName).HasMaxLength(100);
        builder.Property(u => u.PasswordHash).HasMaxLength(255);

        // El rol se guarda como texto ("Teacher"), no como número:
        // si alguien reordena el enum, los permisos no cambian por error.
        builder.Property(u => u.Role).HasConversion<string>().HasMaxLength(20);

        builder.HasIndex(u => u.Email).IsUnique();

        // Cada perfil puede tener como máximo una cuenta.
        builder.HasIndex(u => u.TeacherId).IsUnique().HasFilter("[TeacherId] IS NOT NULL");
        builder.HasIndex(u => u.StudentId).IsUnique().HasFilter("[StudentId] IS NOT NULL");

        builder.HasOne(u => u.Teacher).WithMany()
            .HasForeignKey(u => u.TeacherId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(u => u.Student).WithMany()
            .HasForeignKey(u => u.StudentId).OnDelete(DeleteBehavior.Restrict);
    }
}