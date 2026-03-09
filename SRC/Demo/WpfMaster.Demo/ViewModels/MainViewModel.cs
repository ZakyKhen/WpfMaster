using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using WpfMaster.Demo.Helpers;
using WpfMaster.Demo.Models;
using WpfMaster.Demo.Services;

namespace WpfMaster.Demo.ViewModels
{
    /// <summary>ה-ViewModel הראשי — מנהל ניווט, Sidebar ומצב גלובלי</summary>
    public class MainViewModel : BaseViewModel
    {
        private readonly DatabaseService _db;
        private readonly AuthService _auth;
        private readonly NavigationService _nav;

        // ViewModels שנשמרים בין ניווטים — לא נוצרים מחדש בכל פעם
        private DataViewModel?         _dataVm;
        private AdminShellViewModel?   _adminVm;
        private BindingDemoViewModel?  _bindingDemoVm;

        private BaseViewModel? _currentView;
        private User? _currentUser;
        private bool _isDarkMode = true;
        private bool _isLoggedIn;

        public BaseViewModel? CurrentView
        {
            get => _currentView;
            set => SetProperty(ref _currentView, value);
        }

        public User? CurrentUser
        {
            get => _currentUser;
            set
            {
                SetProperty(ref _currentUser, value);
                IsLoggedIn = value != null;
                OnPropertyChanged(nameof(CurrentUserRole));
            }
        }

        public bool IsLoggedIn
        {
            get => _isLoggedIn;
            set => SetProperty(ref _isLoggedIn, value);
        }

        /// <summary>OneWay Binding — מוצג בHeader</summary>
        public string? CurrentUserRole => CurrentUser?.Role;

        public bool IsDarkMode
        {
            get => _isDarkMode;
            set => SetProperty(ref _isDarkMode, value);
        }

        /// <summary>רשימת כפתורי Sidebar — משתנה לפי תפקיד המשתמש</summary>
        public ObservableCollection<NavItem> NavItems { get; } = new();

        public RelayCommand LogoutCommand { get; }
        public RelayCommand ToggleThemeCommand { get; }
        public RelayCommand<string> NavigateCommand { get; }

        public MainViewModel()
        {
            var dbPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "WpfMasterDemo", "demo.db");
            Directory.CreateDirectory(Path.GetDirectoryName(dbPath)!);

            _db   = new DatabaseService(dbPath);
            _auth = new AuthService(_db);
            _nav  = NavigationService.Instance;

            _nav.NavigationRequested += OnNavigationRequested;

            LogoutCommand = new RelayCommand(DoLogout);
            ToggleThemeCommand = new RelayCommand(DoToggleTheme);
            NavigateCommand = new RelayCommand<string>(viewName =>
            {
                if (viewName != null) _nav.NavigateTo(viewName);
            });

            EnsureAdminExists();
            ShowLogin();
        }

        private void EnsureAdminExists()
        {
            if (_db.GetUserByUsername("admin") == null)
                _auth.Register("admin", "admin@demo.com", "Admin123", "Admin");
        }

        private void ShowLogin()
        {
            NavItems.Clear();
            CurrentUser = null;
            var vm = new LoginViewModel(_auth, _nav);
            vm.LoginSucceeded += OnLoginSucceeded;
            CurrentView = vm;
        }

        private void OnLoginSucceeded(User user)
        {
            CurrentUser = user;
            BuildNavItems(user.Role);

            // צור ViewModels קבועים עם הנתונים מה-DB
            _dataVm        = new DataViewModel(_db);
            _adminVm       = user.Role == "Admin" ? new AdminShellViewModel(_db, _auth) : null;
            _bindingDemoVm = new BindingDemoViewModel();

            NavigateToDashboard();
        }

        private void DoLogout()
        {
            ShowLogin();
        }

        private void DoToggleTheme()
        {
            IsDarkMode = !IsDarkMode;
            ApplyTheme(IsDarkMode);
        }

        private void NavigateToDashboard()
        {
            var vm = new DashboardViewModel(_nav, CurrentUser!, _db);
            CurrentView = vm;
        }

        private void OnNavigationRequested(string viewName)
        {
            CurrentView = viewName switch
            {
                "Login"     => CreateLoginVm(),
                "Register"  => CreateRegisterVm(),

                // Dashboard — VM חדש בכל פעם (מרענן סטטיסטיקות מה-DB)
                "Dashboard" when CurrentUser != null
                    => new DashboardViewModel(_nav, CurrentUser, _db),

                // Data — אותו instance, טוען מחדש מה-DB
                "Data" when _dataVm != null
                    => RefreshAndReturn(_dataVm),

                // Admin — AdminShellViewModel, טוען מחדש
                "Admin" when _adminVm != null && CurrentUser?.Role == "Admin"
                    => RefreshAndReturnAdmin(_adminVm),

                // BindingDemo — instance קבוע
                "BindingDemo" when _bindingDemoVm != null
                    => _bindingDemoVm,

                _ => CurrentView
            };
        }

        /// <summary>מרענן VM קיים וממשיך להציג אותו — הרשימה מתעדכנת</summary>
        private BaseViewModel RefreshAndReturn(BaseViewModel vm)
        {
            if (vm is DataViewModel  dvm)  dvm.Refresh();
            if (vm is AdminViewModel avm)  avm.Refresh();
            return vm;
        }

        private BaseViewModel RefreshAndReturnAdmin(BaseViewModel vm)
        {
            if (vm is AdminShellViewModel asvm) asvm.Refresh();
            return vm;
        }

        private LoginViewModel CreateLoginVm()
        {
            var vm = new LoginViewModel(_auth, _nav);
            vm.LoginSucceeded += OnLoginSucceeded;
            return vm;
        }

        private RegisterViewModel CreateRegisterVm()
        {
            var vm = new RegisterViewModel(_auth, _nav);
            vm.RegisterSucceeded += () => _nav.NavigateTo("Login");
            return vm;
        }

        private void BuildNavItems(string role)
        {
            NavItems.Clear();
            NavItems.Add(new NavItem { Label = "🏠 דשבורד",          ViewName = "Dashboard" });
            NavItems.Add(new NavItem { Label = "📦 ניהול מלאי",      ViewName = "Data" });
            NavItems.Add(new NavItem { Label = "🔗 דמו Data Binding", ViewName = "BindingDemo" });
            if (role == "Admin")
                NavItems.Add(new NavItem { Label = "👑 ניהול משתמשים", ViewName = "Admin" });
        }

        private static void ApplyTheme(bool isDark)
        {
            var uri = isDark
                ? new Uri("Assets/Styles/DarkTheme.xaml", UriKind.Relative)
                : new Uri("Assets/Styles/LightTheme.xaml", UriKind.Relative);

            var dict = System.Windows.Application.Current.Resources.MergedDictionaries;
            var themeDict = dict.FirstOrDefault(d => d.Source?.OriginalString.Contains("Theme") == true);
            if (themeDict != null) dict.Remove(themeDict);
            dict.Add(new System.Windows.ResourceDictionary { Source = uri });
        }
    }
}
