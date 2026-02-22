using System.Windows;
using VitalDraft.App.ViewModels;

namespace VitalDraft.App.Views;

public partial class SettingsView : Window
{
    public SettingsView(SettingsViewModel vm)
    {
        InitializeComponent();
        DataContext = vm;
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e) => Close();
}
