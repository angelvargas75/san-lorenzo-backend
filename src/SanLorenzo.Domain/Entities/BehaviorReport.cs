namespace SanLorenzo.Domain.Entities;

public class BehaviorReport
{
    public int Id { get; set; }
    public DateOnly Date { get; set; }
    public string Description { get; set; } = string.Empty;

    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;
}