using System.Windows.Controls;
using WpfMaster.Demo.ViewModels;

namespace WpfMaster.Demo.Views
{
    public partial class LoginView : UserControl
    {
        public LoginView()
        {
            InitializeComponent();
        }

        private void PassBox_PasswordChanged(object sender, System.Windows.RoutedEventArgs e)
        {
            if (DataContext is LoginViewModel vm)
                vm.Password = PassBox.Password;
        }
    }
}
