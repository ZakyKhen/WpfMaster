using WpfMaster.Demo.Helpers;
using WpfMaster.Demo.Models;
using WpfMaster.Demo.Services;

namespace WpfMaster.Demo.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private readonly AuthService _authService;
        private readonly NavigationService _nav;

        private string _username = string.Empty;
        private string _password = string.Empty;
        private string _errorMessage = string.Empty;
        private bool _isLoading;

        public string Username
        {
            get => _username;
            set { SetProperty(ref _username, value); LoginCommand.RaiseCanExecuteChanged(); }
        }

        public string Password
        {
            get => _password;
            set { SetProperty(ref _password, value); LoginCommand.RaiseCanExecuteChanged(); }
        }

        /// <summary>הודעת שגיאה — OneWay למסך</summary>
        public string ErrorMessage
        {
            get => _errorMessage;
            set { SetProperty(ref _errorMessage, value); OnPropertyChanged(nameof(HasError)); }
        }

        public bool HasError => !string.IsNullOrEmpty(_errorMessage);

        public bool IsLoading
        {
            get => _isLoading;
            set => SetProperty(ref _isLoading, value);
        }

        public RelayCommand LoginCommand { get; }
        public RelayCommand NavigateToRegisterCommand { get; }

        public event Action<User>? LoginSucceeded;

        public LoginViewModel(AuthService authService, NavigationService nav)
        {
            _authService = authService;
            _nav = nav;

            LoginCommand = new RelayCommand(
                execute: DoLogin,
                canExecute: () => !string.IsNullOrWhiteSpace(Username) && !string.IsNullOrWhiteSpace(Password)
            );

            NavigateToRegisterCommand = new RelayCommand(
                execute: () => _nav.NavigateTo("Register")
            );
        }

        private void DoLogin()
        {
            IsLoading = true;
            ErrorMessage = string.Empty;

            var user = _authService.Login(Username, Password);
            if (user != null)
            {
                LoginSucceeded?.Invoke(user);
            }
            else
            {
                ErrorMessage = "שם משתמש או סיסמה שגויים";
            }

            IsLoading = false;
        }
    }
}
