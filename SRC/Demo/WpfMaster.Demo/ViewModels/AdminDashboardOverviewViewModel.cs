using WpfMaster.Demo.Services;

namespace WpfMaster.Demo.ViewModels
{
    public class AdminDashboardOverviewViewModel : BaseViewModel
    {
        private readonly DatabaseService _db;

        private int _totalUsers;
        private int _activeUsers;
        private int _totalItems;
        private int _activeItems;
        private int _totalLessons;
        private string _statusMessage = string.Empty;

        public int TotalUsers { get => _totalUsers; private set => SetProperty(ref _totalUsers, value); }
        public int ActiveUsers { get => _activeUsers; private set => SetProperty(ref _activeUsers, value); }
        public int TotalItems { get => _totalItems; private set => SetProperty(ref _totalItems, value); }
        public int ActiveItems { get => _activeItems; private set => SetProperty(ref _activeItems, value); }
        public int TotalLessons { get => _totalLessons; private set => SetProperty(ref _totalLessons, value); }
        public string StatusMessage { get => _statusMessage; private set => SetProperty(ref _statusMessage, value); }

        public AdminDashboardOverviewViewModel(DatabaseService db)
        {
            _db = db;
            Refresh();
        }

        public void Refresh()
        {
            var users = _db.GetAllUsers();
            var items = _db.GetAllItems();
            TotalUsers = users.Count;
            ActiveUsers = users.Count;
            TotalItems = items.Count;
            ActiveItems = items.Count(i => i.Status == "active");
            TotalLessons = 45;
            StatusMessage = "נתונים נטענו בהצלחה";
        }
    }
}
