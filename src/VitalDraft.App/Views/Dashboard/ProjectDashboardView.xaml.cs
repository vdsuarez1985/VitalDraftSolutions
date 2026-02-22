using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using System.Windows.Controls;
using VitalDraft.App.ViewModels.Dashboard;
using VitalDraft.App.ViewModels.Dialogs;
using VitalDraft.App.Views.Dialogs;

namespace VitalDraft.App.Views.Dashboard;

public partial class ProjectDashboardView : Page
{
    private readonly ProjectDashboardViewModel _vm;

    public ProjectDashboardView(ProjectDashboardViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        DataContext = vm;
    }

    private async void AddDisciplineButton_Click(object sender, RoutedEventArgs e)
    {
        var dialogVm = App.Services.GetRequiredService<AddDisciplineDialogViewModel>();
        dialogVm.Initialize(_vm.ProjectId);
        var dialog = new AddDisciplineDialog(dialogVm) { Owner = Window.GetWindow(this) };
        if (dialog.ShowDialog() == true)
            await _vm.LoadCommand.ExecuteAsync(_vm.ProjectId);
    }
}
