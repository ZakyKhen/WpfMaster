using WpfMaster.Demo.Helpers;
using WpfMaster.Demo.Models;
using WpfMaster.Demo.Services;

namespace WpfMaster.Demo.ViewModels
{
    public class DashboardViewModel : BaseViewModel
    {
        private readonly NavigationService _nav;
        private readonly DatabaseService _db;

        private string _welcomeMessage = string.Empty;
        private string _currentUserName = string.Empty;

        // ===== נתוני קלף SQLite CRUD =====
        private int _totalItems;
        private int _activeItems;
        private int _warningItems;

        // ===== נתוני קלף MVVM =====
        private int _totalUsers;

        // OneTime — תאריך build לקלף
        public string BuildDate { get; } = DateTime.Today.ToString("dd/MM/yyyy");

        public string WelcomeMessage
        {
            get => _welcomeMessage;
            private set => SetProperty(ref _welcomeMessage, value);
        }

        public string CurrentUserName
        {
            get => _currentUserName;
            set => SetProperty(ref _currentUserName, value);
        }

        public int TotalItems
        {
            get => _totalItems;
            private set => SetProperty(ref _totalItems, value);
        }
        public int ActiveItems
        {
            get => _activeItems;
            private set => SetProperty(ref _activeItems, value);
        }
        public int WarningItems
        {
            get => _warningItems;
            private set => SetProperty(ref _warningItems, value);
        }
        public int TotalUsers
        {
            get => _totalUsers;
            private set => SetProperty(ref _totalUsers, value);
        }

        // === Commands ===
        public RelayCommand GoToDataCommand        { get; }
        public RelayCommand GoToAdminCommand       { get; }
        public RelayCommand GoToBindingDemoCommand { get; }
        public RelayCommand RefreshStatsCommand    { get; }

        public DashboardViewModel(NavigationService nav, User currentUser, DatabaseService db)
        {
            _nav = nav;
            _db  = db;
            CurrentUserName = currentUser.Username;
            UpdateWelcomeMessage();

            GoToDataCommand        = new RelayCommand(() => _nav.NavigateTo("Data"));
            GoToAdminCommand       = new RelayCommand(() => _nav.NavigateTo("Admin"));
            GoToBindingDemoCommand = new RelayCommand(() => _nav.NavigateTo("BindingDemo"));
            RefreshStatsCommand    = new RelayCommand(LoadStats);

            LoadStats();
        }

        public void UpdateWelcomeMessage()
        {
            var hour = DateTime.Now.Hour;
            string greeting = hour switch
            {
                < 12 => "בוקר טוב",
                < 17 => "צהריים טובים",
                _    => "ערב טוב"
            };
            WelcomeMessage = $"{greeting}, {CurrentUserName}!";
        }

        private void LoadStats()
        {
            var items = _db.GetAllItems();
            TotalItems   = items.Count;
            ActiveItems  = items.Count(i => i.Status == "active");
            WarningItems = items.Count(i => i.Status == "warning");
            TotalUsers   = _db.GetAllUsers().Count;
        }
    }
}
