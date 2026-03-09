using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WpfMaster.App.Models;
using WpfMaster.App.Services;

namespace WpfMaster.App.ViewModels.Admin
{
    public partial class AdminShellViewModel : ObservableObject
    {
        private readonly ApiService _apiService;

        [ObservableProperty]
        private object? _currentAdminView;

        public ObservableCollection<AdminNavItem> AdminNavItems { get; } = new();

        public AdminShellViewModel(ApiService apiService)
        {
            _apiService = apiService;
            AdminNavItems.Add(new AdminNavItem { Label = "📊 לוח בקרה", ViewKey = "Dashboard" });
            AdminNavItems.Add(new AdminNavItem { Label = "📈 התקדמות כיתות", ViewKey = "Progress" });
            AdminNavItems.Add(new AdminNavItem { Label = "👥 משתמשים", ViewKey = "Users" });
            AdminNavigate("Dashboard");
        }

        [RelayCommand]
        private void AdminNavigate(string? key)
        {
            if (string.IsNullOrEmpty(key)) return;
            object? view = key switch
            {
                "Dashboard" => CreateDashboard(),
                "Progress" => new TeacherProgressViewModel(_apiService),
                "Users" => new AdminUsersViewModel(_apiService),
                _ => CurrentAdminView
            };
            if (view != null) CurrentAdminView = view;
        }

        private AdminDashboardViewModel CreateDashboard()
        {
            var vm = new AdminDashboardViewModel(_apiService);
            vm.RequestOpenTeacherProgress += OpenTeacherProgressForClass;
            return vm;
        }

        private void OpenTeacherProgressForClass(int classId, bool isAdminImpersonate)
        {
            CurrentAdminView = new TeacherProgressViewModel(_apiService, classId, isAdminImpersonate);
        }

        public void Refresh()
        {
            if (CurrentAdminView is AdminUsersViewModel avm)
                avm.LoadUsersCommand.Execute(null);
            if (CurrentAdminView is AdminDashboardViewModel dvm)
                dvm.RefreshCommand.Execute(null);
            if (CurrentAdminView is TeacherProgressViewModel tvm)
                tvm.RefreshCommand.Execute(null);
        }
    }

    public class AdminNavItem
    {
        public string Label { get; set; } = string.Empty;
        public string ViewKey { get; set; } = string.Empty;
    }
}
