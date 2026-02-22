namespace VitalDraft.Core.Models;

public class ProjectDto
{
    public int Id { get; set; }
    public int ClientId { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? Deadline { get; set; }
    public bool IsArchived { get; set; }
    public decimal TotalHours { get; set; }
    public decimal TotalRevenue { get; set; }
    public decimal AgreedPrice { get; set; }
    public int DisciplineCount { get; set; }
    public double CompletionPercent { get; set; }
}
