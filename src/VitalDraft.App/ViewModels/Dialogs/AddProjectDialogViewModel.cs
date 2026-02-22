using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using VitalDraft.Core.Interfaces;
using VitalDraft.Core.Models;

namespace VitalDraft.App.ViewModels.Dialogs;

public partial class AddProjectDialogViewModel : ObservableObject
{
    private readonly IProjectService _projectService;
    private int _clientId;

    [ObservableProperty][NotifyCanExecuteChangedFor(nameof(SaveCommand))]
    private string _name = string.Empty;
    [ObservableProperty] private string _description = string.Empty;
    [ObservableProperty] private DateTime? _deadline;
    [ObservableProperty] private string _errorMessage = string.Empty;

    public ProjectDto? Result { get; private set; }
    public event EventHandler<bool>? RequestClose;

    public AddProjectDialogViewModel(IProjectService projectService)
    {
        _projectService = projectService;
    }

    public void Initialize(int clientId) => _clientId = clientId;

    private bool CanSave => !string.IsNullOrWhiteSpace(Name);

    [RelayCommand(CanExecute = nameof(CanSave))]
    private async Task SaveAsync(CancellationToken ct = default)
    {
        try
        {
            Result = await _projectService.CreateAsync(_clientId, Name.Trim(), Description.Trim(), Deadline, ct);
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
