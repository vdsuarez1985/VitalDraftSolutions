using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using System.Windows.Controls;
using VitalDraft.App.ViewModels;
using VitalDraft.App.ViewModels.Dashboard;
using VitalDraft.App.ViewModels.Dialogs;
using VitalDraft.App.Views.Dashboard;
using VitalDraft.App.Views.Dialogs;

namespace VitalDraft.App.Views;

public partial class MainWindow : Window
{
    private readonly MainWindowViewModel _vm;

    public MainWindow(MainWindowViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        DataContext = vm;

        vm.NavNodeSelected += OnNavNodeSelected;
        Loaded += async (_, _) =>
        {
            await vm.LoadNavTreeCommand.ExecuteAsync(null);
            NavigateToGlobalDashboard();
        };
    }

    private void NavigateToGlobalDashboard()
    {
        var vmGlobal = App.Services.GetRequiredService<GlobalDashboardViewModel>();
        var page = new GlobalDashboardView(vmGlobal);
        ContentFrame.Navigate(page);
        _vm.Breadcrumb = "Overview";
    }

    private async void OnNavNodeSelected(object? sender, NavNode node)
    {
        switch (node.Type)
        {
            case NavNodeType.Global:
                NavigateToGlobalDashboard();
                break;
            case NavNodeType.Client:
                var clientVm = App.Services.GetRequiredService<ClientDashboardViewModel>();
                await clientVm.LoadCommand.ExecuteAsync(node.EntityId);
                ContentFrame.Navigate(new ClientDashboardView(clientVm));
                break;
            case NavNodeType.Project:
                var projectVm = App.Services.GetRequiredService<ProjectDashboardViewModel>();
                await projectVm.LoadCommand.ExecuteAsync(node.EntityId);
                ContentFrame.Navigate(new ProjectDashboardView(projectVm));
                break;
            case NavNodeType.Discipline:
                var discVm = App.Services.GetRequiredService<DisciplineViewModel>();
                await discVm.LoadCommand.ExecuteAsync(node.EntityId);
                ContentFrame.Navigate(new DisciplineView(discVm));
                break;
        }
    }

    private void NavTreeView_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
    {
        if (e.NewValue is NavNode node)
            _vm.SelectedNavNode = node;
    }

    private async void AddClientButton_Click(object sender, RoutedEventArgs e)
    {
        var dialogVm = App.Services.GetRequiredService<AddClientDialogViewModel>();
        var dialog = new AddClientDialog(dialogVm) { Owner = this };
        if (dialog.ShowDialog() == true)
            await _vm.LoadNavTreeCommand.ExecuteAsync(null);
    }

    private async void StopTrackerButton_Click(object sender, RoutedEventArgs e)
    {
        var dialogVm = App.Services.GetRequiredService<SessionFinishDialogViewModel>();
        var dialog = new SessionFinishDialog(dialogVm) { Owner = this };
        dialog.ShowDialog();
    }

    private void ExportButton_Click(object sender, RoutedEventArgs e)
    {
        var dialogVm = App.Services.GetRequiredService<ExportDialogViewModel>();
        var dialog = new ExportDialog(dialogVm) { Owner = this };
        dialog.ShowDialog();
    }

    private async void SettingsButton_Click(object sender, RoutedEventArgs e)
    {
        var dialogVm = App.Services.GetRequiredService<SettingsViewModel>();
        await dialogVm.LoadCommand.ExecuteAsync(null);
        var dialog = new SettingsView(dialogVm) { Owner = this };
        dialog.ShowDialog();
    }

    protected override void OnStateChanged(EventArgs e)
    {
        base.OnStateChanged(e);
        if (WindowState == WindowState.Minimized && _vm.ActiveSession.IsRunning)
            Hide(); // minimize to tray when tracker is running
    }
}
