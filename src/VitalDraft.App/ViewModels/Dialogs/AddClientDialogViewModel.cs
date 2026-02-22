using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using VitalDraft.Core.Interfaces;
using VitalDraft.Core.Models;

namespace VitalDraft.App.ViewModels.Dialogs;

public partial class AddClientDialogViewModel : ObservableObject
{
    private readonly IClientService _clientService;

    [ObservableProperty][NotifyCanExecuteChangedFor(nameof(SaveCommand))]
    private string _name = string.Empty;
    [ObservableProperty] private string _contactInfo = string.Empty;
    [ObservableProperty] private string _notes = string.Empty;
    [ObservableProperty] private string _errorMessage = string.Empty;

    public ClientDto? Result { get; private set; }
    public bool DialogResult { get; private set; }

    public event EventHandler<bool>? RequestClose;

    public AddClientDialogViewModel(IClientService clientService)
    {
        _clientService = clientService;
    }

    private bool CanSave => !string.IsNullOrWhiteSpace(Name);

    [RelayCommand(CanExecute = nameof(CanSave))]
    private async Task SaveAsync(CancellationToken ct = default)
    {
        try
        {
            Result = await _clientService.CreateAsync(Name.Trim(), ContactInfo.Trim(), Notes.Trim(), ct);
            DialogResult = true;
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
