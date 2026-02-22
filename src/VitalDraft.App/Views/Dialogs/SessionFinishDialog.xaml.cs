using System.Windows;
using VitalDraft.App.ViewModels.Dialogs;

namespace VitalDraft.App.Views.Dialogs;

public partial class SessionFinishDialog : Window
{
    public SessionFinishDialog(SessionFinishDialogViewModel vm)
    {
        InitializeComponent();
        DataContext = vm;
        vm.RequestClose += (_, result) => { DialogResult = result; Close(); };
    }
}
