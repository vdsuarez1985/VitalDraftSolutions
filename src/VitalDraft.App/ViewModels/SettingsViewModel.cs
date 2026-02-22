using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Win32;
using VitalDraft.Core.Interfaces;
using VitalDraft.Core.Models;
using VitalDraft.Core.Services;

namespace VitalDraft.App.ViewModels;

public partial class SettingsViewModel : ObservableObject
{
    private readonly ISettingsService _settingsService;
    private readonly BackupService _backupService;

    [ObservableProperty] private string _freelancerName = string.Empty;
    [ObservableProperty] private string _freelancerEmail = string.Empty;
    [ObservableProperty] private string _freelancerAddress = string.Empty;
    [ObservableProperty] private decimal _defaultHourlyRate;
    [ObservableProperty] private string _currency = "EUR";
    [ObservableProperty] private bool _minimizeToTray = true;
    [ObservableProperty] private bool _startWithWindows;
    [ObservableProperty] private bool _showNotifications = true;
    [ObservableProperty] private string _theme = "Dark";
    [ObservableProperty] private string _backupFolder = string.Empty;
    [ObservableProperty] private string _invoicePrefix = "INV";
    [ObservableProperty] private int _nextInvoiceNumber = 1;

    [ObservableProperty] private string _statusMessage = string.Empty;
    [ObservableProperty] private bool _isSaving;

    public SettingsViewModel(ISettingsService settingsService, BackupService backupService)
    {
        _settingsService = settingsService;
        _backupService = backupService;
    }

    [RelayCommand]
    public async Task LoadAsync(CancellationToken ct = default)
    {
        var s = await _settingsService.LoadAsync(ct);
        FreelancerName    = s.FreelancerName;
        FreelancerEmail   = s.FreelancerEmail;
        FreelancerAddress = s.FreelancerAddress;
        DefaultHourlyRate = s.DefaultHourlyRate;
        Currency          = s.Currency;
        MinimizeToTray    = s.MinimizeToTray;
        StartWithWindows  = s.StartWithWindows;
        ShowNotifications = s.ShowNotifications;
        Theme             = s.Theme;
        BackupFolder      = s.BackupFolder;
        InvoicePrefix     = s.InvoicePrefix;
        NextInvoiceNumber = s.NextInvoiceNumber;
    }

    [RelayCommand]
    public async Task SaveAsync(CancellationToken ct = default)
    {
        IsSaving = true;
        try
        {
            var s = new AppSettings
            {
                FreelancerName    = FreelancerName,
                FreelancerEmail   = FreelancerEmail,
                FreelancerAddress = FreelancerAddress,
                DefaultHourlyRate = DefaultHourlyRate,
                Currency          = Currency,
                MinimizeToTray    = MinimizeToTray,
                StartWithWindows  = StartWithWindows,
                ShowNotifications = ShowNotifications,
                Theme             = Theme,
                BackupFolder      = BackupFolder,
                InvoicePrefix     = InvoicePrefix,
                NextInvoiceNumber = NextInvoiceNumber
            };
            await _settingsService.SaveAsync(s, ct);

            // Configure Windows startup
            SetWindowsStartup(StartWithWindows);
            StatusMessage = "Settings saved successfully.";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error: {ex.Message}";
        }
        finally
        {
            IsSaving = false;
        }
    }

    [RelayCommand]
    public async Task CreateBackupAsync(CancellationToken ct = default)
    {
        var dlg = new SaveFileDialog
        {
            Title  = "Save Backup",
            Filter = "VitalDraft Backup (*.vtd)|*.vtd",
            FileName = $"VitalDraft_Backup_{DateTime.Now:yyyyMMdd_HHmmss}.vtd"
        };
        if (dlg.ShowDialog() != true) return;

        try
        {
            await _backupService.CreateBackupAsync(dlg.FileName, ct);
            StatusMessage = $"Backup created: {dlg.FileName}";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Backup failed: {ex.Message}";
        }
    }

    [RelayCommand]
    public async Task RestoreBackupAsync(CancellationToken ct = default)
    {
        var dlg = new OpenFileDialog
        {
            Title  = "Select Backup File",
            Filter = "VitalDraft Backup (*.vtd)|*.vtd"
        };
        if (dlg.ShowDialog() != true) return;

        try
        {
            await _backupService.RestoreBackupAsync(dlg.FileName, ct);
            StatusMessage = "Backup restored. Please restart the application.";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Restore failed: {ex.Message}";
        }
    }

    private static void SetWindowsStartup(bool enable)
    {
        const string keyPath = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run";
        const string appName = "VitalDraftSolutions";
        using var key = Registry.CurrentUser.OpenSubKey(keyPath, writable: true);
        if (key is null) return;
        if (enable)
        {
            var exe = Environment.ProcessPath ?? System.Reflection.Assembly.GetExecutingAssembly().Location;
            key.SetValue(appName, $"\"{exe}\"");
        }
        else
        {
            key.DeleteValue(appName, throwOnMissingValue: false);
        }
    }
}
