using WpfMaster.Demo.Services;

namespace WpfMaster.Demo.ViewModels
{
    public class AdminProgressViewModel : BaseViewModel
    {
        private readonly DatabaseService _db;
        private int _totalUsers;
        private string _statusMessage = "מעקב התקדמות דורש חיבור לשרת. במצב Demo — לא זמין.";

        public int TotalUsers { get => _totalUsers; private set => SetProperty(ref _totalUsers, value); }
        public string StatusMessage { get => _statusMessage; set => SetProperty(ref _statusMessage, value); }

        public AdminProgressViewModel(DatabaseService db)
        {
            _db = db;
            TotalUsers = _db.GetAllUsers().Count;
        }
    }
}
