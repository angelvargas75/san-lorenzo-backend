namespace SanLorenzo.Domain.Entities;

/// <summary>Configuración del colegio. Siempre existe una sola fila, con Id = 1.</summary>
public class SchoolSettings
{
    public const int SingletonId = 1;

    public int Id { get; set; } = SingletonId;
    public string SchoolName { get; set; } = string.Empty;
    public int AcademicYear { get; set; }
    public string CurrentTerm { get; set; } = string.Empty;     // "2026-I"
    public int UnjustifiedAbsenceThreshold { get; set; }
    public int LatenessToleranceMinutes { get; set; }
}