namespace SanLorenzo.Domain.Entities;

public class ScheduleSlot
{
    public int Id { get; set; }

    /// <summary>
    /// System.DayOfWeek usa 0 = domingo ... 6 = sábado,
    /// igual que Date.getDay() en JavaScript.
    /// </summary>
    public DayOfWeek DayOfWeek { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public string Icon { get; set; } = string.Empty;       // "bi-calculator"

    public int CourseId { get; set; }
    public Course Course { get; set; } = null!;
}