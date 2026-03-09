using System.Windows.Controls;
using WpfMaster.App.ViewModels.Admin;

namespace WpfMaster.App.Views.Admin
{
    public partial class AdminUsersView : UserControl
    {
        public AdminUsersView()
        {
            InitializeComponent();
        }

        private void FormPassBox_PasswordChanged(object sender, System.Windows.RoutedEventArgs e)
        {
            if (DataContext is AdminUsersViewModel vm && FormPassBox != null)
                vm.FormPassword = FormPassBox.Password;
        }
    }
}
