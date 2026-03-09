// ╔══════════════════════════════════════════════════════════╗
// ║  LoginViewModel.cs                                       ║
// ║  תפקיד: ניהול לוגיקת מסך הכניסה                        ║
// ║  יורש מ: BaseViewModel                                   ║
// ║  משתמש ב: AuthService, NavigationService, RelayCommand   ║
// ╚══════════════════════════════════════════════════════════╝

// ═══ מה יש לממש בקובץ זה ═══
// [1] Properties לשדות הטופס: Username, Password
// [2] Property להודעת שגיאה: ErrorMessage + HasError
// [3] RelayCommand לכפתור הכניסה: LoginCommand
// [4] CanExecute — כפתור פעיל רק כששני השדות לא ריקים
// [5] DoLogin() — קריאה ל-AuthService + ניווט / שגיאה
// ראה שיעורים: 4.1 (Binding), 5.2 (ICommand), 7.2 (Auth)

using YourApp.Wpf.Helpers;
using YourApp.Wpf.Models;
using YourApp.Wpf.Services;

namespace YourApp.Wpf.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private readonly AuthService      _auth;
        private readonly NavigationService _nav;

        // ─── [1] Properties לשדות הטופס ───────────────────────
        // TODO Unit 2: הוסף backing field והפעל RaiseCanExecuteChanged
        // דפוס:
        //   private string _username = string.Empty;
        //   public string Username
        //   {
        //       get => _username;
        //       set { SetProperty(ref _username, value);
        //             LoginCommand?.RaiseCanExecuteChanged(); }
        //   }
        public string Username { get; set; } = string.Empty; // ← החלף בדפוס
        public string Password { get; set; } = string.Empty; // ← החלף בדפוס

        // ─── [2] הודעת שגיאה ──────────────────────────────────
        private string _errorMessage = string.Empty;
        public string ErrorMessage
        {
            get => _errorMessage;
            set { SetProperty(ref _errorMessage, value); OnPropertyChanged(nameof(HasError)); }
        }
        public bool HasError => !string.IsNullOrEmpty(_errorMessage);

        // ─── [3] Command ───────────────────────────────────────
        public RelayCommand LoginCommand          { get; }
        public RelayCommand NavigateToRegisterCommand { get; }

        // אירוע שמפעיל MainViewModel לאחר כניסה מוצלחת (מחובר ב-MainViewModel)
#pragma warning disable CS0067
        public event Action<User>? LoginSucceeded;
#pragma warning restore CS0067

        public LoginViewModel(AuthService auth, NavigationService nav)
        {
            _auth = auth;
            _nav  = nav;

            // TODO Unit 3: אתחל LoginCommand
            // canExecute: שני השדות לא ריקים
            // execute: DoLogin()
            // ראה שיעור 5.2 — ICommand + RelayCommand
            // LoginCommand = new RelayCommand(DoLogin, IsValid);
            LoginCommand = null!; // ← החלף

            NavigateToRegisterCommand = new RelayCommand(
                () => _nav.NavigateTo("Register"));
        }

        // ─── [4] CanExecute ────────────────────────────────────
        private bool IsValid() =>
            !string.IsNullOrWhiteSpace(Username) &&
            !string.IsNullOrWhiteSpace(Password);

        // ─── [5] לוגיקת כניסה ─────────────────────────────────
        private void DoLogin()
        {
            // TODO Unit 4:
            // שלב א: ErrorMessage = string.Empty  (נקה שגיאה קודמת)
            // שלב ב: var user = _auth.Login(Username, Password)
            // שלב ג: if (user != null) → LoginSucceeded?.Invoke(user)
            // שלב ד: else → ErrorMessage = "שם משתמש או סיסמה שגויים"
            // ראה שיעור 7.2 — BCrypt + Auth
            throw new NotImplementedException("TODO Unit 4: ממש DoLogin");
        }
    }
}
