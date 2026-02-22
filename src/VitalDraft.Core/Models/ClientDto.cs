namespace VitalDraft.Core.Models;

public class ClientDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? ContactInfo { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsArchived { get; set; }
    public decimal TotalHours { get; set; }
    public decimal TotalRevenue { get; set; }
    public int ProjectCount { get; set; }
}
