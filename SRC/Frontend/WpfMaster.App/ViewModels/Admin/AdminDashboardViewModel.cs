using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WpfMaster.App.Models;
using WpfMaster.App.Services;

namespace WpfMaster.App.ViewModels.Admin
{
    public partial class AdminDashboardViewModel : ObservableObject
    {
        private readonly ApiService _apiService;

        [ObservableProperty]
        private bool _isBusy;

        [ObservableProperty]
        private string _statusMessage = string.Empty;

        public ObservableCollection<ClassDto> Classes { get; } = new();

        public AdminDashboardViewModel(ApiService apiService)
        {
            _apiService = apiService;
            _ = LoadClassesAsync();
        }

        [RelayCommand]
        private async Task Refresh()
        {
            await LoadClassesAsync();
        }

        private async Task LoadClassesAsync()
        {
            IsBusy = true;
            StatusMessage = "טוען...";
            try
            {
                var list = await _apiService.GetAdminClassesAsync();
                Classes.Clear();
                if (list != null)
                {
                    foreach (var c in list) Classes.Add(c);
                    StatusMessage = string.Empty;
                }
                else
                    StatusMessage = "השרת לא זמין. הרץ seed-classes ליצירת כיתות.";
            }
            finally { IsBusy = false; }
        }

        [RelayCommand]
        private void OpenClassProgress(ClassDto? cls)
        {
            if (cls == null) return;
            RequestOpenTeacherProgress?.Invoke(cls.Id, true);
        }

        public event Action<int, bool>? RequestOpenTeacherProgress;

        [RelayCommand(AllowConcurrentExecutions = true)]
        private async Task SeedClassesAsync()
        {
            IsBusy = true;
            StatusMessage = "מבצע seed...";
            try
            {
                var (ok, error) = await _apiService.SeedClassesAsync();
                if (ok)
                {
                    StatusMessage = "כיתות נוספו";
                    await LoadClassesAsync();
                }
                else
                    StatusMessage = "שגיאה: " + (error ?? "לא ידוע");
            }
            finally { IsBusy = false; }
        }
    }
}
