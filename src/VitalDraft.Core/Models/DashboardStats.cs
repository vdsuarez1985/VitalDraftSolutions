namespace VitalDraft.Core.Models;

public class GlobalDashboardStats
{
    public decimal TotalHoursAllTime { get; set; }
    public decimal TotalHoursThisMonth { get; set; }
    public decimal TotalHoursThisWeek { get; set; }
    public decimal TotalRevenueAllTime { get; set; }
    public decimal TotalRevenueThisMonth { get; set; }
    public int ActiveClientCount { get; set; }
    public int ActiveProjectCount { get; set; }
    public int TotalSessionCount { get; set; }
    public decimal AverageHourlyRate { get; set; }
    public List<MonthlyData> MonthlyHours { get; set; } = new();
    public List<MonthlyData> MonthlyRevenue { get; set; } = new();
    public List<ClientHoursData> HoursByClient { get; set; } = new();
}

public class ClientDashboardStats
{
    public int ClientId { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public decimal TotalHours { get; set; }
    public decimal TotalRevenue { get; set; }
    public int ProjectCount { get; set; }
    public List<ProjectHoursData> HoursByProject { get; set; } = new();
    public List<MonthlyData> MonthlyHours { get; set; } = new();
}

public class ProjectDashboardStats
{
    public int ProjectId { get; set; }
    public string ProjectName { get; set; } = string.Empty;
    public decimal TotalHours { get; set; }
    public decimal AgreedPrice { get; set; }
    public decimal EstimatedHours { get; set; }
    public double CompletionPercent { get; set; }
    public List<DisciplineHoursData> HoursByDiscipline { get; set; } = new();
    public List<MonthlyData> MonthlyHours { get; set; } = new();
}

public record MonthlyData(int Year, int Month, decimal Value)
{
    public string Label => $"{Year}-{Month:D2}";
}

public record ClientHoursData(string ClientName, decimal Hours);
public record ProjectHoursData(string ProjectName, decimal Hours);
public record DisciplineHoursData(string DisciplineName, decimal Hours);
