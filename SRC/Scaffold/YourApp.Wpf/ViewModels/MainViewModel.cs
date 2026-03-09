// ╔══════════════════════════════════════════════════════════╗
// ║  MainViewModel.cs — 70% מוכן                            ║
// ║  תפקיד: ניהול הניווט הכללי + מצב המשתמש המחובר          ║
// ╚══════════════════════════════════════════════════════════╝

// ═══ מה יש לממש בקובץ זה ═══
// [1] הוספת case ב-OnNavigationRequested לכל ViewModel שתיצור
// [2] BuildNavItems — שינוי הפריטים בסרגל הצד לפי הפרויקט
// שאר הקוד מוכן
// ראה שיעור 5.3 — NavigationService

using System.Collections.ObjectModel;
using System.IO;
using YourApp.Wpf.Helpers;
using YourApp.Wpf.Models;
using YourApp.Wpf.Services;

namespace YourApp.Wpf.ViewModels
{
    public class NavItem
    {
        public string Label    { get; set; } = string.Empty;
        public string ViewName { get; set; } = string.Empty;
    }

    public class MainViewModel : BaseViewModel
    {
        private readonly NavigationService _nav;
        private readonly DatabaseService   _db;
        private readonly AuthService       _auth;

        // ViewModels עם singleton — נוצרים פעם אחת ונשמרים
        private DataViewModel?  _dataVm;
        private AdminViewModel? _adminVm;

        private BaseViewModel? _currentView;
        public BaseViewModel? CurrentView
        {
            get => _currentView;
            set => SetProperty(ref _currentView, value);
        }

        private User? _currentUser;
        public User? CurrentUser
        {
            get => _currentUser;
            private set => SetProperty(ref _currentUser, value);
        }

        private bool _isLoggedIn;
        public bool IsLoggedIn
        {
            get => _isLoggedIn;
            private set { SetProperty(ref _isLoggedIn, value); OnPropertyChanged(nameof(IsLoggedOut)); }
        }
        public bool IsLoggedOut => !_isLoggedIn;

        public ObservableCollection<NavItem> NavItems { get; } = new();

        public RelayCommand LogoutCommand       { get; }
        public RelayCommand ToggleThemeCommand  { get; }

        private bool _isDarkMode = true;

        public MainViewModel()
        {
            _nav  = NavigationService.Instance;
            _db   = new DatabaseService(GetDbPath());
            _auth = new AuthService(_db);

            _nav.NavigationRequested += OnNavigationRequested;

            LogoutCommand      = new RelayCommand(DoLogout);
            ToggleThemeCommand = new RelayCommand(ToggleTheme);

            ShowLogin();
        }

        private void ShowLogin()
        {
            var loginVm = new LoginViewModel(_auth, _nav);
            loginVm.LoginSucceeded += OnLoginSucceeded;
            CurrentView = loginVm;
        }

        private void OnLoginSucceeded(User user)
        {
            CurrentUser = user;
            IsLoggedIn  = true;

            _dataVm  = new DataViewModel(_db);
            _adminVm = user.Role == "Admin" ? new AdminViewModel(_db, _auth) : null;

            BuildNavItems(user.Role);
            _nav.NavigateTo("Dashboard");
        }

        private void OnNavigationRequested(string viewName)
        {
            CurrentView = viewName switch
            {
                "Login"     => GetLoginVm(),
                "Register"  => GetRegisterVm(),
                "Dashboard" when CurrentUser != null
                            => new DashboardViewModel(_nav, CurrentUser, _db),
                "Data"      when _dataVm != null
                            => RefreshAndReturn(_dataVm),
                "Admin"     when _adminVm != null && CurrentUser?.Role == "Admin"
                            => RefreshAndReturn(_adminVm),

                // TODO Unit 3: הוסף כאן case לכל ViewModel נוסף שתיצור
                // דוגמה:
                // "MyData" when _myDataVm != null => _myDataVm,

                _ => CurrentView
            };
        }

        private BaseViewModel GetLoginVm()
        {
            var vm = new LoginViewModel(_auth, _nav);
            vm.LoginSucceeded += OnLoginSucceeded;
            return vm;
        }

        private BaseViewModel GetRegisterVm()
        {
            var vm = new RegisterViewModel(_auth, _nav);
            vm.RegisterSucceeded += () => _nav.NavigateTo("Login");
            return vm;
        }

        private BaseViewModel RefreshAndReturn(BaseViewModel vm)
        {
            if (vm is DataViewModel  dvm) dvm.Refresh();
            if (vm is AdminViewModel avm) avm.Refresh();
            return vm;
        }

        private void BuildNavItems(string role)
        {
            NavItems.Clear();

            // TODO Unit 1: עדכן את שמות הפריטים לפי הפרויקט שלך
            NavItems.Add(new NavItem { Label = "🏠 דשבורד",         ViewName = "Dashboard" });
            NavItems.Add(new NavItem { Label = "📋 ניהול נתונים",   ViewName = "Data" });
            // TODO: הוסף פריטים נוספים לפי הפרויקט שלך
            // NavItems.Add(new NavItem { Label = "📚 קטלוג ספרים",  ViewName = "Catalog" });

            if (role == "Admin")
                NavItems.Add(new NavItem { Label = "👑 ניהול משתמשים", ViewName = "Admin" });
        }

        private void DoLogout()
        {
            CurrentUser = null;
            IsLoggedIn  = false;
            _dataVm     = null;
            _adminVm    = null;
            NavItems.Clear();
            NavigationService.Reset();
            _nav.NavigationRequested += OnNavigationRequested;
            ShowLogin();
        }

        private void ToggleTheme()
        {
            _isDarkMode = !_isDarkMode;
            var dict = System.Windows.Application.Current.Resources.MergedDictionaries;
            var themeDict = dict.FirstOrDefault(d =>
                d.Source?.OriginalString.Contains("Theme") == true);
            if (themeDict != null) dict.Remove(themeDict);

            dict.Insert(0, new System.Windows.ResourceDictionary
            {
                Source = new Uri(
                    _isDarkMode
                        ? "Assets/Styles/DarkTheme.xaml"
                        : "Assets/Styles/LightTheme.xaml",
                    UriKind.Relative)
            });
        }

        private static string GetDbPath()
        {
            var folder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "YourApp.Wpf");
            Directory.CreateDirectory(folder);
            return Path.Combine(folder, "app.db");
        }
    }
}
