namespace VitalDraft.Core.Models;

public class SessionDto
{
    public int Id { get; set; }
    public int ProjectDisciplineId { get; set; }
    public string DisciplineName { get; set; } = string.Empty;
    public string ProjectName { get; set; } = string.Empty;
    public string ClientName { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public decimal DurationMinutes { get; set; }
    public decimal DurationHours => DurationMinutes / 60m;
    public string? Notes { get; set; }
    public bool IsManualEntry { get; set; }
    public DateTime CreatedAt { get; set; }
}
