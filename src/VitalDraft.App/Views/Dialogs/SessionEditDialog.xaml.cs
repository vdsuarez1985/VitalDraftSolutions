using System.Windows;
using VitalDraft.App.ViewModels.Dialogs;

namespace VitalDraft.App.Views.Dialogs;

public partial class SessionEditDialog : Window
{
    public SessionEditDialog(SessionEditDialogViewModel vm)
    {
        InitializeComponent();
        DataContext = vm;
        vm.RequestClose += (_, result) => { DialogResult = result; Close(); };
    }
}
