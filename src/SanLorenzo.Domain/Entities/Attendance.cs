namespace SanLorenzo.Domain.Entities;

/// <summary>Un registro por alumno, curso y fecha.</summary>
public class Attendance
{
    public int Id { get; set; }
    public DateOnly Date { get; set; }
    public bool Present { get; set; }

    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;

    public int CourseId { get; set; }
    public Course Course { get; set; } = null!;
}