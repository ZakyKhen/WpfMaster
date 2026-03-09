// ╔══════════════════════════════════════════════════════════╗
// ║  DashboardViewModel.cs                                   ║
// ║  תפקיד: לוגיקת דף הבית — ברכה דינמית + נתוני סיכום     ║
// ╚══════════════════════════════════════════════════════════╝

// ═══ מה יש לממש בקובץ זה ═══
// [1] ברכה דינמית לפי שעה (WelcomeMessage)
// [2] נתוני סיכום חיים מה-DB (TotalItems, ActiveItems...)
// [3] פקודות ניווט מקלפי הדשבורד
// ראה שיעורים: 4.1 (OneWay Binding), 6.3 (Disconnected Mode)

using YourApp.Wpf.Helpers;
using YourApp.Wpf.Models;
using YourApp.Wpf.Services;

namespace YourApp.Wpf.ViewModels
{
    public class DashboardViewModel : BaseViewModel
    {
        private readonly NavigationService _nav;
        private readonly DatabaseService   _db;
        private readonly User              _currentUser;

        // ─── [1] ברכה דינמית ──────────────────────────────────
        // TODO Unit 1: חשב ברכה לפי השעה הנוכחית
        // 5-12  → "בוקר טוב"
        // 12-17 → "צהריים טובים"
        // 17-21 → "ערב טוב"
        // אחרת  → "לילה טוב"
        public string WelcomeMessage =>
            $"שלום, {_currentUser.Username}!"; // ← הוסף ברכה לפי שעה

        public string UserRole => _currentUser.Role;

        // ─── [2] נתוני סיכום — OneWay Binding ─────────────────
        // TODO Unit 2: הוסף backing fields + OnPropertyChanged
        // TODO Unit 4: עדכן LoadStats() שטוען מה-DB
        public int TotalItems  { get; private set; }
        public int ActiveItems { get; private set; }

        // TODO: הוסף נתוני סיכום ייעודיים לפרויקט שלך
        // דוגמה לספרייה: public int AvailableBooks { get; private set; }
        // דוגמה לחנות:   public decimal TotalRevenue { get; private set; }

        // ─── [3] Commands ──────────────────────────────────────
        public RelayCommand GoToDataCommand    { get; }
        public RelayCommand RefreshStatsCommand { get; }

        public DashboardViewModel(NavigationService nav, User currentUser, DatabaseService db)
        {
            _nav         = nav;
            _currentUser = currentUser;
            _db          = db;

            GoToDataCommand     = new RelayCommand(() => _nav.NavigateTo("Data"));
            RefreshStatsCommand = new RelayCommand(LoadStats);

            LoadStats();
        }

        private void LoadStats()
        {
            // TODO Unit 4: טען נתונים מה-DB ועדכן את ה-Properties
            // דוגמה:
            // var items = _db.GetAllItems();
            // TotalItems  = items.Count;
            // ActiveItems = items.Count(i => i.Status == "active");
            // OnPropertyChanged(nameof(TotalItems));
            // OnPropertyChanged(nameof(ActiveItems));
        }
    }
}
