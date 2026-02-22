using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using System.Windows.Controls;
using VitalDraft.App.ViewModels.Dashboard;
using VitalDraft.App.ViewModels.Dialogs;
using VitalDraft.App.Views.Dialogs;

namespace VitalDraft.App.Views.Dashboard;

public partial class ClientDashboardView : Page
{
    private readonly ClientDashboardViewModel _vm;

    public ClientDashboardView(ClientDashboardViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        DataContext = vm;
    }

    private async void AddProjectButton_Click(object sender, RoutedEventArgs e)
    {
        var dialogVm = App.Services.GetRequiredService<AddProjectDialogViewModel>();
        dialogVm.Initialize(_vm.ClientId);
        var dialog = new AddProjectDialog(dialogVm) { Owner = Window.GetWindow(this) };
        if (dialog.ShowDialog() == true)
            await _vm.LoadCommand.ExecuteAsync(_vm.ClientId);
    }
}
