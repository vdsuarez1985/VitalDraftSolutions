using System.Windows.Controls;
using VitalDraft.App.ViewModels.Dashboard;

namespace VitalDraft.App.Views.Dashboard;

public partial class GlobalDashboardView : Page
{
    public GlobalDashboardView(GlobalDashboardViewModel vm)
    {
        InitializeComponent();
        DataContext = vm;
        Loaded += async (_, _) => await vm.LoadCommand.ExecuteAsync(null);
    }
}
