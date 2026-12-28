namespace SanLorenzo.Domain.Entities;

/// <summary>
/// Reporte de promedios generado por el coordinador. Solo se guardan los filtros;
/// el contenido se arma con las notas actuales al descargarlo.
/// </summary>
public class Report
{
    public int Id { get; set; }
    public string GradeLevel { get; set; } = string.Empty;
    public string Term { get; set; } = string.Empty;
    public DateTime GeneratedAt { get; set; }

    public int? TeacherId { get; set; }                    // null = todos los docentes
    public Teacher? Teacher { get; set; }
}