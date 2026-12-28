using SanLorenzo.Domain.Enums;

namespace SanLorenzo.Domain.Entities;

/// <summary>
/// Cuenta de acceso. Está separada de Teacher y Student (los datos académicos)
/// para poder desactivar una cuenta sin borrar el historial de la persona.
/// </summary>
public class User
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public Role Role { get; set; }
    public bool IsActive { get; set; } = true;

    // Preferencias del coordinador (docentes y alumnos las guardan en su perfil).
    public bool EmailNotifications { get; set; }
    public bool AppNotifications { get; set; }

    // Perfil asociado según el rol. El coordinador no tiene ninguno.
    public int? TeacherId { get; set; }
    public Teacher? Teacher { get; set; }

    public int? StudentId { get; set; }
    public Student? Student { get; set; }
}