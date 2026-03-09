using System.Text.RegularExpressions;
using System.Windows.Media;
using WpfMaster.Demo.Helpers;
using WpfMaster.Demo.Services;

namespace WpfMaster.Demo.ViewModels
{
    public class RegisterViewModel : BaseViewModel
    {
        private readonly AuthService _authService;
        private readonly NavigationService _nav;

        private string _username = string.Empty;
        private string _email = string.Empty;
        private string _password = string.Empty;
        private string _confirmPassword = string.Empty;
        private string _usernameError = string.Empty;
        private string _emailError = string.Empty;
        private string _passwordError = string.Empty;
        private string _confirmPasswordError = string.Empty;
        private string _generalError = string.Empty;

        public string Username
        {
            get => _username;
            set { SetProperty(ref _username, value); ValidateUsername(); Refresh(); }
        }

        public string Email
        {
            get => _email;
            set { SetProperty(ref _email, value); ValidateEmail(); Refresh(); }
        }

        public string Password
        {
            get => _password;
            set
            {
                SetProperty(ref _password, value);
                ValidatePassword();
                ValidateConfirmPassword();
                OnPropertyChanged(nameof(PasswordStrength));
                OnPropertyChanged(nameof(PasswordStrengthLabel));
                OnPropertyChanged(nameof(PasswordStrengthColor));
                Refresh();
            }
        }

        public string ConfirmPassword
        {
            get => _confirmPassword;
            set { SetProperty(ref _confirmPassword, value); ValidateConfirmPassword(); Refresh(); }
        }

        public string UsernameError       { get => _usernameError;       set { SetProperty(ref _usernameError, value);       OnPropertyChanged(nameof(HasUsernameError)); } }
        public string EmailError          { get => _emailError;           set { SetProperty(ref _emailError, value);           OnPropertyChanged(nameof(HasEmailError)); } }
        public string PasswordError       { get => _passwordError;       set { SetProperty(ref _passwordError, value);       OnPropertyChanged(nameof(HasPasswordError)); } }
        public string ConfirmPasswordError{ get => _confirmPasswordError; set { SetProperty(ref _confirmPasswordError, value); OnPropertyChanged(nameof(HasConfirmPasswordError)); OnPropertyChanged(nameof(PasswordsMatch)); } }
        public string GeneralError        { get => _generalError;         set { SetProperty(ref _generalError, value);         OnPropertyChanged(nameof(HasGeneralError)); } }

        public bool HasUsernameError        => !string.IsNullOrEmpty(_usernameError);
        public bool HasEmailError           => !string.IsNullOrEmpty(_emailError);
        public bool HasPasswordError        => !string.IsNullOrEmpty(_passwordError);
        public bool HasConfirmPasswordError => !string.IsNullOrEmpty(_confirmPasswordError);
        public bool HasGeneralError         => !string.IsNullOrEmpty(_generalError);

        // V ירוק: סיסמאות תואמות ושתיהן לא ריקות
        public bool PasswordsMatch =>
            !string.IsNullOrEmpty(_password) &&
            !string.IsNullOrEmpty(_confirmPassword) &&
            _password == _confirmPassword;

        // חוזק סיסמה: 0=ריק, 1=חלש, 2=בינוני, 3=חזק
        public int PasswordStrength
        {
            get
            {
                if (string.IsNullOrEmpty(_password)) return 0;
                int score = 0;
                if (_password.Length >= 6) score++;
                if (_password.Any(char.IsDigit)) score++;
                if (_password.Length >= 10 && Regex.IsMatch(_password, @"[A-Z]")) score++;
                else if (_password.Length >= 8) score = Math.Max(score, 2);
                return Math.Min(score, 3);
            }
        }

        public string PasswordStrengthLabel => PasswordStrength switch
        {
            0 => string.Empty,
            1 => "חלשה",
            2 => "בינונית",
            3 => "חזקה",
            _ => string.Empty
        };

        public Brush PasswordStrengthColor => PasswordStrength switch
        {
            1 => new SolidColorBrush(Color.FromRgb(231, 76, 60)),
            2 => new SolidColorBrush(Color.FromRgb(243, 156, 18)),
            3 => new SolidColorBrush(Color.FromRgb(39, 174, 96)),
            _ => new SolidColorBrush(Color.FromRgb(150, 150, 150))
        };

        public RelayCommand RegisterCommand        { get; }
        public RelayCommand NavigateToLoginCommand { get; }

        public event Action? RegisterSucceeded;

        public RegisterViewModel(AuthService authService, NavigationService nav)
        {
            _authService = authService;
            _nav = nav;

            RegisterCommand = new RelayCommand(
                execute: DoRegister,
                canExecute: IsValid
            );

            NavigateToLoginCommand = new RelayCommand(
                execute: () => _nav.NavigateTo("Login")
            );
        }

        private void Refresh() => RegisterCommand.RaiseCanExecuteChanged();

        private void ValidateUsername()
        {
            if (string.IsNullOrWhiteSpace(Username))
                UsernameError = "שדה זה חובה";
            else if (Username.Contains(' '))
                UsernameError = "שם משתמש לא יכול להכיל רווחים";
            else if (Username.Length < 3)
                UsernameError = "שם משתמש חייב להכיל לפחות 3 תווים";
            else
                UsernameError = string.Empty;
        }

        private void ValidateEmail()
        {
            if (string.IsNullOrWhiteSpace(Email))
                EmailError = "שדה זה חובה";
            else if (!Regex.IsMatch(Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                EmailError = "כתובת אימייל לא תקינה";
            else
                EmailError = string.Empty;
        }

        private void ValidatePassword()
        {
            if (string.IsNullOrWhiteSpace(Password))
                PasswordError = "שדה זה חובה";
            else if (Password.Length < 6)
                PasswordError = "הסיסמה חלשה מדי (מינימום 6 תווים)";
            else if (!Password.Any(char.IsDigit))
                PasswordError = "הסיסמה חייבת להכיל לפחות ספרה אחת";
            else
                PasswordError = string.Empty;
        }

        private void ValidateConfirmPassword()
        {
            if (string.IsNullOrWhiteSpace(ConfirmPassword))
                ConfirmPasswordError = "שדה זה חובה";
            else if (ConfirmPassword != Password)
                ConfirmPasswordError = "הסיסמאות אינן תואמות";
            else
                ConfirmPasswordError = string.Empty;
        }

        private bool IsValid() =>
            string.IsNullOrEmpty(UsernameError) &&
            string.IsNullOrEmpty(EmailError) &&
            string.IsNullOrEmpty(PasswordError) &&
            string.IsNullOrEmpty(ConfirmPasswordError) &&
            !string.IsNullOrWhiteSpace(Username) &&
            !string.IsNullOrWhiteSpace(Email) &&
            !string.IsNullOrWhiteSpace(Password) &&
            !string.IsNullOrWhiteSpace(ConfirmPassword);

        private void DoRegister()
        {
            GeneralError = string.Empty;
            bool success = _authService.Register(Username, Email, Password);
            if (success)
                RegisterSucceeded?.Invoke();
            else
                GeneralError = "⚠️ שם המשתמש כבר קיים במערכת. נסה שם אחר.";
        }
    }
}
