using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using VitalDraft.Core.Interfaces;
using VitalDraft.Core.Models;

namespace VitalDraft.App.ViewModels.Dialogs;

public partial class AddDisciplineDialogViewModel : ObservableObject
{
    private readonly IDisciplineService _disciplineService;
    private int _projectId;

    [ObservableProperty][NotifyCanExecuteChangedFor(nameof(SaveCommand))]
    private string _name = string.Empty;
    [ObservableProperty] private string _description = string.Empty;
    [ObservableProperty] private decimal _agreedPrice;
    [ObservableProperty] private decimal _estimatedHours;
    [ObservableProperty] private string _errorMessage = string.Empty;

    public DisciplineDto? Result { get; private set; }
    public event EventHandler<bool>? RequestClose;

    public AddDisciplineDialogViewModel(IDisciplineService disciplineService)
    {
        _disciplineService = disciplineService;
    }

    public void Initialize(int projectId) => _projectId = projectId;

    private bool CanSave => !string.IsNullOrWhiteSpace(Name);

    [RelayCommand(CanExecute = nameof(CanSave))]
    private async Task SaveAsync(CancellationToken ct = default)
    {
        try
        {
            Result = await _disciplineService.CreateAsync(_projectId, Name.Trim(), Description.Trim(), AgreedPrice, EstimatedHours, ct);
            RequestClose?.Invoke(this, true);
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
    }

    [RelayCommand]
    private void Cancel() => RequestClose?.Invoke(this, false);
}
