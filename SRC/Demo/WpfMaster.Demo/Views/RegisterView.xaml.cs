using System.Windows.Controls;
using WpfMaster.Demo.ViewModels;

namespace WpfMaster.Demo.Views
{
    public partial class RegisterView : UserControl
    {
        public RegisterView()
        {
            InitializeComponent();
        }

        private void PassBox_Changed(object sender, System.Windows.RoutedEventArgs e)
        {
            if (DataContext is RegisterViewModel vm)
                vm.Password = PassBox.Password;
        }

        private void ConfirmPassBox_Changed(object sender, System.Windows.RoutedEventArgs e)
        {
            if (DataContext is RegisterViewModel vm)
                vm.ConfirmPassword = ConfirmPassBox.Password;
        }
    }
}
