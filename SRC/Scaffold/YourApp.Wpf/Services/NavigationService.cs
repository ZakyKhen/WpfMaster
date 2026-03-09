// ╔══════════════════════════════════════════════════════════╗
// ║  NavigationService.cs — מוכן לשימוש                     ║
// ║  תפקיד: ניהול מעברים בין מסכים ללא Code Behind          ║
// ║  דפוס: Singleton + Event                                 ║
// ║  ראה שיעור 5.3 — NavigationService                      ║
// ╚══════════════════════════════════════════════════════════╝

namespace YourApp.Wpf.Services
{
    /// <summary>שירות ניווט מרכזי — אחראי לכל מעברי המסכים</summary>
    public class NavigationService
    {
        private static NavigationService? _instance;
        public static NavigationService Instance => _instance ??= new NavigationService();

        // MainViewModel מאזין לאירוע זה ומחליף את CurrentView
        public event Action<string>? NavigationRequested;

        /// <summary>נווט למסך לפי שם — למשל: NavigateTo("Dashboard")</summary>
        public void NavigateTo(string viewName) =>
            NavigationRequested?.Invoke(viewName);

        public static void Reset() => _instance = null;
    }
}
