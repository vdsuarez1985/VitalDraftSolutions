namespace VitalDraft.Core.Models;

public class ActiveSessionInfo
{
    public int? ProjectDisciplineId { get; set; }
    public string DisciplineName { get; set; } = string.Empty;
    public string ProjectName { get; set; } = string.Empty;
    public string ClientName { get; set; } = string.Empty;
    public DateTime? StartTime { get; set; }
    public string? Notes { get; set; }
    public bool IsRunning => ProjectDisciplineId.HasValue && StartTime.HasValue;

    public TimeSpan Elapsed => IsRunning
        ? DateTime.UtcNow - StartTime!.Value
        : TimeSpan.Zero;
}
