namespace SanLorenzo.Domain.Entities;

public class Course
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string GradeLevel { get; set; } = string.Empty;
    public string Section { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;      // "#3B82F6"
    public string? ScheduleText { get; set; }              // "Lun y Mié 08:00-09:00"

    public int TeacherId { get; set; }
    public Teacher Teacher { get; set; } = null!;

    public ICollection<Grade> Grades { get; set; } = [];
    public ICollection<Attendance> AttendanceRecords { get; set; } = [];
    public ICollection<ScheduleSlot> ScheduleSlots { get; set; } = [];
}