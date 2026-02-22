using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Win32;
using VitalDraft.Core.Services;

namespace VitalDraft.App.ViewModels.Dialogs;

public partial class ExportDialogViewModel : ObservableObject
{
    private readonly ExportService _exportService;

    [ObservableProperty] private DateTime? _fromDate = DateTime.Today.AddMonths(-1);
    [ObservableProperty] private DateTime? _toDate = DateTime.Today;
    [ObservableProperty] private string _exportFormat = "Excel";
    [ObservableProperty] private string _statusMessage = string.Empty;
    [ObservableProperty] private bool _isExporting;

    public event EventHandler<bool>? RequestClose;

    public ExportDialogViewModel(ExportService exportService)
    {
        _exportService = exportService;
    }

    [RelayCommand]
    private async Task ExportAsync(CancellationToken ct = default)
    {
        IsExporting = true;
        StatusMessage = string.Empty;
        try
        {
            if (ExportFormat == "Excel")
            {
                var dlg = new SaveFileDialog { Filter = "Excel (*.xlsx)|*.xlsx", FileName = $"VitalDraft_Sessions_{DateTime.Now:yyyyMMdd}.xlsx" };
                if (dlg.ShowDialog() != true) return;
                await _exportService.ExportSessionsToExcelAsync(dlg.FileName, FromDate, ToDate, ct);
                StatusMessage = $"Exported to {dlg.FileName}";
            }
            else if (ExportFormat == "PDF")
            {
                var dlg = new SaveFileDialog { Filter = "PDF (*.pdf)|*.pdf", FileName = $"VitalDraft_Sessions_{DateTime.Now:yyyyMMdd}.pdf" };
                if (dlg.ShowDialog() != true) return;
                await _exportService.ExportSessionsToPdfAsync(dlg.FileName, FromDate, ToDate, ct: ct);
                StatusMessage = $"Exported to {dlg.FileName}";
            }
            else if (ExportFormat == "Summary")
            {
                var dlg = new SaveFileDialog { Filter = "Excel (*.xlsx)|*.xlsx", FileName = $"VitalDraft_Summary_{DateTime.Now:yyyyMMdd}.xlsx" };
                if (dlg.ShowDialog() != true) return;
                await _exportService.ExportSummaryToExcelAsync(dlg.FileName, ct);
                StatusMessage = $"Summary exported to {dlg.FileName}";
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"Export failed: {ex.Message}";
        }
        finally
        {
            IsExporting = false;
        }
    }

    [RelayCommand]
    private void Close() => RequestClose?.Invoke(this, true);
}
