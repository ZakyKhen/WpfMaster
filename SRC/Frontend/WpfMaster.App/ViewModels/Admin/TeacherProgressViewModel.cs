using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WpfMaster.App.Models;
using WpfMaster.App.Services;

namespace WpfMaster.App.ViewModels.Admin
{
    public partial class TeacherProgressViewModel : ObservableObject
    {
        private readonly ApiService _apiService;
        private readonly int? _selectedClassId;
        private readonly bool _isAdminImpersonate;

        [ObservableProperty]
        private bool _isBusy;

        [ObservableProperty]
        private string _statusMessage = string.Empty;

        [ObservableProperty]
        private string _className = string.Empty;

        [ObservableProperty]
        private StudentProgressDto? _selectedStudent;

        [ObservableProperty]
        private bool _showSeedButton;

        public ObservableCollection<ClassDto> Classes { get; } = new();
        public ObservableCollection<StudentProgressDto> Students { get; } = new();

        public TeacherProgressViewModel(ApiService apiService, int? classId = null, bool isAdminImpersonate = false)
        {
            _apiService = apiService;
            _selectedClassId = classId;
            _isAdminImpersonate = isAdminImpersonate;
            _ = LoadAsync();
        }

        private async Task LoadAsync()
        {
            IsBusy = true;
            StatusMessage = "טוען...";
            try
            {
                var classes = _selectedClassId.HasValue ? null : await _apiService.GetTeacherClassesAsync();
                if (classes == null && !_selectedClassId.HasValue)
                    classes = await _apiService.GetAdminClassesAsync();

                if (classes != null)
                {
                    Classes.Clear();
                    foreach (var c in classes) Classes.Add(c);
                }

                var loadClassId = _selectedClassId ?? Classes.FirstOrDefault()?.Id;
                if (loadClassId.HasValue)
                {
                    var resp = await _apiService.GetClassProgressAsync(loadClassId.Value);
                    if (resp != null)
                    {
                        ClassName = resp.ClassName;
                        Students.Clear();
                        foreach (var s in resp.Students) Students.Add(s);
                    }
                }

                if (Students.Count == 0 && Classes.Count == 0)
                {
                    StatusMessage = "אין כיתות או שהשרת לא זמין.";
                    ShowSeedButton = true;
                }
                else
                {
                    StatusMessage = string.Empty;
                    ShowSeedButton = false;
                }
            }
            finally { IsBusy = false; }
        }

        [RelayCommand]
        private async Task SelectClass(ClassDto? cls)
        {
            if (cls == null) return;
            ClassName = cls.Name;
            Students.Clear();
            var resp = await _apiService.GetClassProgressAsync(cls.Id);
            if (resp != null)
                foreach (var s in resp.Students) Students.Add(s);
        }

        [RelayCommand]
        private async Task ResetProgress(StudentProgressDto? student)
        {
            if (student == null) return;
            if (System.Windows.MessageBox.Show($"איפוס התקדמות ל־{student.Username}?", "אישור", System.Windows.MessageBoxButton.YesNo) != System.Windows.MessageBoxResult.Yes)
                return;
            var ok = await _apiService.ResetStudentProgressAsync(student.UserId);
            if (ok) await LoadAsync();
        }

        [RelayCommand]
        private async Task Refresh() => await LoadAsync();

        [RelayCommand(AllowConcurrentExecutions = true)]
        private async Task SeedClassesAsync()
        {
            IsBusy = true;
            try
            {
                var (ok, error) = await _apiService.SeedClassesAsync();
                if (ok)
                {
                    StatusMessage = string.Empty;
                    ShowSeedButton = false;
                    await LoadAsync();
                }
                else
                    StatusMessage = "שגיאה: " + (error ?? "לא ידוע");
            }
            finally { IsBusy = false; }
        }
    }
}
