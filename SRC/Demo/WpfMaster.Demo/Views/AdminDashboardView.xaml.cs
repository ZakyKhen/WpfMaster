using System.Windows.Controls;
using WpfMaster.Demo.ViewModels;

namespace WpfMaster.Demo.Views
{
    public partial class AdminDashboardView : UserControl
    {
        public AdminDashboardView()
        {
            InitializeComponent();
        }

        private void FormPassBox_PasswordChanged(object sender, System.Windows.RoutedEventArgs e)
        {
            if (DataContext is AdminViewModel vm)
                vm.FormPassword = FormPassBox.Password;
        }
    }
}
