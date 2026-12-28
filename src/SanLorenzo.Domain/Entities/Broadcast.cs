using SanLorenzo.Domain.Enums;

namespace SanLorenzo.Domain.Entities;

/// <summary>Comunicado general que programa el coordinador.</summary>
public class Broadcast
{
    public int Id { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public BroadcastAudience Audience { get; set; }
    public string? GradeLevel { get; set; }                // null = todos los grados
    public DateTime ScheduledFor { get; set; }
    public DateTime CreatedAt { get; set; }
}