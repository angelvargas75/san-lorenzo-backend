namespace SanLorenzo.Domain.Entities;

/// <summary>
/// El alumno pertenece a un grado y sección (ej. "3ro" / "A").
/// Sus cursos son los Course con el mismo GradeLevel y Section.
/// </summary>
public class Student
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string GradeLevel { get; set; } = string.Empty;
    public string Section { get; set; } = string.Empty;

    // Datos que el alumno puede editar en su perfil.
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public bool EmailNotifications { get; set; }
    public bool AppNotifications { get; set; }

    public ICollection<Grade> Grades { get; set; } = [];
    public ICollection<Attendance> AttendanceRecords { get; set; } = [];
}