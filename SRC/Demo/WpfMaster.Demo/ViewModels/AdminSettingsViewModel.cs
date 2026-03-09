using System.Windows;

namespace WpfMaster.Demo.ViewModels
{
    /// <summary>ViewModel להגדרות אדמין</summary>
    public class AdminSettingsViewModel : BaseViewModel
    {
        private string _appName = "WPF Masterclass Demo";
        private string _baseUrl = "http://localhost:5261/api/";
        private bool _isDarkMode = true;

        public string AppName
        {
            get => _appName;
            set => SetProperty(ref _appName, value);
        }
        public string BaseUrl
        {
            get => _baseUrl;
            set => SetProperty(ref _baseUrl, value);
        }
        public bool IsDarkMode
        {
            get => _isDarkMode;
            set => SetProperty(ref _isDarkMode, value);
        }

        public string Version => "1.0";
    }
}
