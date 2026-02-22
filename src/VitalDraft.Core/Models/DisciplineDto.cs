namespace VitalDraft.Core.Models;

public class DisciplineDto
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public string ProjectName { get; set; } = string.Empty;
    public string ClientName { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal AgreedPrice { get; set; }
    public decimal EstimatedHours { get; set; }
    public decimal TotalHours { get; set; }
    public decimal EstimatedRate { get; set; }   // AgreedPrice / EstimatedHours
    public decimal EffectiveRate { get; set; }   // AgreedPrice / TotalHours
    public double CompletionPercent { get; set; }
    public int SessionCount { get; set; }
    public bool IsArchived { get; set; }
    public DateTime CreatedAt { get; set; }
}
