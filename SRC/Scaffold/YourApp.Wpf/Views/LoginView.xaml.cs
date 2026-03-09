// LoginView.xaml.cs — Code Behind לחיבור PasswordBox
// PasswordBox לא תומך ב-Binding ישיר — זה הפתרון המקובל ב-WPF
using System.Windows.Controls;
using YourApp.Wpf.ViewModels;

namespace YourApp.Wpf.Views
{
    public partial class LoginView : UserControl
    {
        public LoginView() => InitializeComponent();

        private void PassBox_PasswordChanged(object sender, System.Windows.RoutedEventArgs e)
        {
            if (DataContext is LoginViewModel vm)
                vm.Password = PassBox.Password;
        }
    }
}
