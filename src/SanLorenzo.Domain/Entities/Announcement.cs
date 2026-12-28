namespace SanLorenzo.Domain.Entities;

/// <summary>Comunicado que un docente envía a sus alumnos.</summary>
public class Announcement
{
    public int Id { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;

    // Filtros opcionales: null significa "sin filtro".
    public string? GradeLevel { get; set; }
    public string? Section { get; set; }
    public int? CourseId { get; set; }
    public Course? Course { get; set; }

    public int RecipientCount { get; set; }
    public DateTime SentAt { get; set; }

    public int TeacherId { get; set; }
    public Teacher Teacher { get; set; } = null!;
}