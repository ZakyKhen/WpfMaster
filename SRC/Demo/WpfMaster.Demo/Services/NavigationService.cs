namespace WpfMaster.Demo.Services
{
    /// <summary>שירות ניווט מרכזי — אחראי לכל מעברי המסכים</summary>
    public class NavigationService
    {
        private static NavigationService? _instance;
        public static NavigationService Instance => _instance ??= new NavigationService();

        public event Action<string>? NavigationRequested;

        /// <summary>נווט למסך לפי שם</summary>
        public void NavigateTo(string viewName) =>
            NavigationRequested?.Invoke(viewName);

        public static void Reset() => _instance = null;
    }
}
