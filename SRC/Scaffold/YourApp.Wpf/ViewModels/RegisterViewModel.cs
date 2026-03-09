// ╔══════════════════════════════════════════════════════════╗
// ║  RegisterViewModel.cs                                    ║
// ║  תפקיד: ניהול לוגיקת מסך ההרשמה                        ║
// ╚══════════════════════════════════════════════════════════╝

// ═══ מה יש לממש בקובץ זה ═══
// [1] Properties: Username, Email, Password, ConfirmPassword
// [2] Properties לשגיאות: UsernameError, EmailError, PasswordError, ConfirmPasswordError
// [3] bool HasXxxError לכל שדה — לשימוש ב-BoolToVisibility ב-XAML
// [4] ולידציה: ValidateUsername(), ValidateEmail(), ValidatePassword(), ValidateConfirmPassword()
// [5] RegisterCommand — Disabled עד שכל הולידציה עוברת
// [6] DoRegister() — קריאה ל-AuthService.Register()
// ראה שיעורים: 5.4 (ולידציה), 4.1 (Binding), 7.2 (Auth)

using System.Text.RegularExpressions;
using YourApp.Wpf.Helpers;
using YourApp.Wpf.Services;

namespace YourApp.Wpf.ViewModels
{
    public class RegisterViewModel : BaseViewModel
    {
        private readonly AuthService       _auth;
        private readonly NavigationService _nav;

        // ─── [1] Properties לשדות הטופס ───────────────────────
        // TODO Unit 2: הוסף backing field + קריאה ל-Validate + RaiseCanExecuteChanged
        // דפוס (חזור על כל שדה):
        //   private string _username = string.Empty;
        //   public string Username
        //   {
        //       get => _username;
        //       set { SetProperty(ref _username, value); ValidateUsername(); RegisterCommand?.RaiseCanExecuteChanged(); }
        //   }
        public string Username        { get; set; } = string.Empty;
        public string Email           { get; set; } = string.Empty;
        public string Password        { get; set; } = string.Empty;
        public string ConfirmPassword { get; set; } = string.Empty;

        // ─── [2+3] Properties לשגיאות ─────────────────────────
        // TODO: הוסף backing field לכל שגיאה + HasXxxError
        public string UsernameError        { get; set; } = string.Empty;
        public string EmailError           { get; set; } = string.Empty;
        public string PasswordError        { get; set; } = string.Empty;
        public string ConfirmPasswordError { get; set; } = string.Empty;
        public string GeneralError         { get; set; } = string.Empty;

        // TODO: השלם את ה-bool properties
        public bool HasUsernameError        => !string.IsNullOrEmpty(UsernameError);
        public bool HasEmailError           => !string.IsNullOrEmpty(EmailError);
        public bool HasPasswordError        => !string.IsNullOrEmpty(PasswordError);
        public bool HasConfirmPasswordError => !string.IsNullOrEmpty(ConfirmPasswordError);
        public bool HasGeneralError         => !string.IsNullOrEmpty(GeneralError);

        // ─── [5] Commands ──────────────────────────────────────
        public RelayCommand RegisterCommand       { get; }
        public RelayCommand NavigateToLoginCommand { get; }

#pragma warning disable CS0067
        public event Action? RegisterSucceeded; // מחובר ב-MainViewModel
#pragma warning restore CS0067

        public RegisterViewModel(AuthService auth, NavigationService nav)
        {
            _auth = auth;
            _nav  = nav;

            // TODO Unit 3: אתחל RegisterCommand
            // canExecute: IsValid()
            // execute: DoRegister()
            RegisterCommand = null!; // ← החלף

            NavigateToLoginCommand = new RelayCommand(() => _nav.NavigateTo("Login"));
        }

        // ─── [4] ולידציה ──────────────────────────────────────

        private void ValidateUsername()
        {
            // TODO Unit 2:
            // אם ריק      → UsernameError = "שדה זה חובה"
            // אם < 3 תווים → UsernameError = "שם משתמש חייב להכיל לפחות 3 תווים"
            // אם יש רווח  → UsernameError = "שם משתמש לא יכול להכיל רווחים"
            // אחרת        → UsernameError = string.Empty
            // ראה שיעור 5.4 — ולידציה מתקדמת + כפתור Disabled
            throw new NotImplementedException("TODO Unit 2: ממש ValidateUsername");
        }

        private void ValidateEmail()
        {
            // TODO Unit 2:
            // אם ריק → EmailError = "שדה זה חובה"
            // אם פורמט לא תקין → EmailError = "כתובת אימייל לא תקינה"
            // רמז: Regex.IsMatch(Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$")
            throw new NotImplementedException("TODO Unit 2: ממש ValidateEmail");
        }

        private void ValidatePassword()
        {
            // TODO Unit 2:
            // אם ריק       → PasswordError = "שדה זה חובה"
            // אם < 6 תווים → PasswordError = "הסיסמה חלשה מדי (מינימום 6 תווים)"
            // אם אין ספרה  → PasswordError = "הסיסמה חייבת להכיל לפחות ספרה אחת"
            // רמז: Password.Any(char.IsDigit)
            throw new NotImplementedException("TODO Unit 2: ממש ValidatePassword");
        }

        private void ValidateConfirmPassword()
        {
            // TODO Unit 2:
            // אם ריק            → ConfirmPasswordError = "שדה זה חובה"
            // אם לא תואם לPassword → ConfirmPasswordError = "הסיסמאות אינן תואמות"
            // אחרת              → ConfirmPasswordError = string.Empty
            throw new NotImplementedException("TODO Unit 2: ממש ValidateConfirmPassword");
        }

        private bool IsValid() =>
            string.IsNullOrEmpty(UsernameError)        &&
            string.IsNullOrEmpty(EmailError)           &&
            string.IsNullOrEmpty(PasswordError)        &&
            string.IsNullOrEmpty(ConfirmPasswordError) &&
            !string.IsNullOrWhiteSpace(Username)       &&
            !string.IsNullOrWhiteSpace(Email)          &&
            !string.IsNullOrWhiteSpace(Password)       &&
            !string.IsNullOrWhiteSpace(ConfirmPassword);

        // ─── [6] הרשמה ────────────────────────────────────────
        private void DoRegister()
        {
            // TODO Unit 4:
            // שלב א: GeneralError = string.Empty
            // שלב ב: bool success = _auth.Register(Username, Email, Password)
            // שלב ג: if (success) → RegisterSucceeded?.Invoke()
            // שלב ד: else → GeneralError = "שם המשתמש כבר קיים במערכת"
            throw new NotImplementedException("TODO Unit 4: ממש DoRegister");
        }
    }
}
