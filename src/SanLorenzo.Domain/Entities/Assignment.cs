using SanLorenzo.Domain.Enums;

namespace SanLorenzo.Domain.Entities;

/// <summary>Tarea o examen que un docente asigna a un curso.</summary>
public class Assignment
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public AssignmentType Type { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly DueDate { get; set; }

    public int CourseId { get; set; }
    public Course Course { get; set; } = null!;
}