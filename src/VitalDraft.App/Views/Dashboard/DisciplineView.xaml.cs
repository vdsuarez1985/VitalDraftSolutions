using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using System.Windows.Controls;
using VitalDraft.App.ViewModels.Dashboard;
using VitalDraft.App.ViewModels.Dialogs;
using VitalDraft.App.Views.Dialogs;
using VitalDraft.Core.Models;

namespace VitalDraft.App.Views.Dashboard;

public partial class DisciplineView : Page
{
    private readonly DisciplineViewModel _vm;

    public DisciplineView(DisciplineViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        DataContext = vm;
    }

    private async void AddManualSessionButton_Click(object sender, RoutedEventArgs e)
    {
        var dialogVm = App.Services.GetRequiredService<SessionEditDialogViewModel>();
        dialogVm.InitializeNew(_vm.DisciplineId);
        var dialog = new SessionEditDialog(dialogVm) { Owner = Window.GetWindow(this) };
        if (dialog.ShowDialog() == true)
            await _vm.RefreshCommand.ExecuteAsync(null);
    }

    private async void EditSessionButton_Click(object sender, RoutedEventArgs e)
    {
        if (_vm.SelectedSession is null) return;
        var dialogVm = App.Services.GetRequiredService<SessionEditDialogViewModel>();
        dialogVm.InitializeEdit(_vm.SelectedSession);
        var dialog = new SessionEditDialog(dialogVm) { Owner = Window.GetWindow(this) };
        if (dialog.ShowDialog() == true)
            await _vm.RefreshCommand.ExecuteAsync(null);
    }
}
