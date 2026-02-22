namespace VitalDraft.Core.Models;

public class AppSettings
{
    public string FreelancerName { get; set; } = string.Empty;
    public string FreelancerEmail { get; set; } = string.Empty;
    public string FreelancerAddress { get; set; } = string.Empty;
    public decimal DefaultHourlyRate { get; set; } = 50m;
    public string Currency { get; set; } = "EUR";
    public string DatabasePath { get; set; } = string.Empty;
    public string BackupFolder { get; set; } = string.Empty;
    public bool MinimizeToTray { get; set; } = true;
    public bool StartWithWindows { get; set; } = false;
    public int HeartbeatIntervalSeconds { get; set; } = 30;
    public bool ShowNotifications { get; set; } = true;
    public string Theme { get; set; } = "Dark";
    public string AccentColor { get; set; } = "Blue";
    public string InvoicePrefix { get; set; } = "INV";
    public int NextInvoiceNumber { get; set; } = 1;
}
