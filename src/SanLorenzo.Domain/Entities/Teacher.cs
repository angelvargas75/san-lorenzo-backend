namespace SanLorenzo.Domain.Entities;

public class Teacher
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;   // "Docente", "Jefe de área"...
    public string? Subjects { get; set; }                  // "Matemática, Física"
    public bool EmailNotifications { get; set; }
    public bool AppNotifications { get; set; }

    public ICollection<Course> Courses { get; set; } = [];
}