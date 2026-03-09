using System.Collections.ObjectModel;
using WpfMaster.Demo.Helpers;
using WpfMaster.Demo.Models;
using WpfMaster.Demo.Services;

namespace WpfMaster.Demo.ViewModels
{
    /// <summary>ViewModel עבור Admin Shell — ניווט צד אדמין + Content מרכזי</summary>
    public class AdminShellViewModel : BaseViewModel
    {
        private readonly DatabaseService _db;
        private readonly AuthService _auth;

        private BaseViewModel? _currentAdminView;

        public BaseViewModel? CurrentAdminView
        {
            get => _currentAdminView;
            set => SetProperty(ref _currentAdminView, value);
        }

        public ObservableCollection<AdminNavItem> AdminNavItems { get; } = new();
        public RelayCommand<string> AdminNavigateCommand { get; }

        public AdminShellViewModel(DatabaseService db, AuthService auth)
        {
            _db = db;
            _auth = auth;

            AdminNavigateCommand = new RelayCommand<string>(NavigateTo);

            AdminNavItems.Add(new AdminNavItem { Label = "📊 סקירה", ViewKey = "Overview" });
            AdminNavItems.Add(new AdminNavItem { Label = "👥 משתמשים", ViewKey = "Users" });
            AdminNavItems.Add(new AdminNavItem { Label = "📚 יחידות ושיעורים", ViewKey = "Syllabus" });
            AdminNavItems.Add(new AdminNavItem { Label = "🎮 סימולטורים", ViewKey = "Simulators" });
            AdminNavItems.Add(new AdminNavItem { Label = "📈 התקדמות", ViewKey = "Progress" });
            AdminNavItems.Add(new AdminNavItem { Label = "⚙️ הגדרות", ViewKey = "Settings" });

            NavigateTo("Overview");
        }

        private void NavigateTo(string? key)
        {
            if (string.IsNullOrEmpty(key)) return;

            CurrentAdminView = key switch
            {
                "Overview"   => new AdminDashboardOverviewViewModel(_db),
                "Users"      => new AdminViewModel(_db, _auth),
                "Syllabus"   => new AdminSyllabusViewModel(),
                "Simulators" => new AdminSimulatorsViewModel(),
                "Progress"   => new AdminProgressViewModel(_db),
                "Settings"   => new AdminSettingsViewModel(),
                _            => CurrentAdminView
            };
        }

        public void Refresh()
        {
            if (CurrentAdminView is AdminViewModel avm)
                avm.Refresh();
            else if (CurrentAdminView is AdminDashboardOverviewViewModel ovm)
                ovm.Refresh();
        }
    }

    public class AdminNavItem
    {
        public string Label { get; set; } = string.Empty;
        public string ViewKey { get; set; } = string.Empty;
    }
}
