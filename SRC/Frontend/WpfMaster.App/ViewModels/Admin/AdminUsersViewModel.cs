using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WpfMaster.App.Models;
using WpfMaster.App.Services;

namespace WpfMaster.App.ViewModels.Admin
{
    public partial class AdminUsersViewModel : ObservableObject
    {
        private readonly ApiService _apiService;

        [ObservableProperty]
        private string _searchText = string.Empty;

        [ObservableProperty]
        private string _selectedRoleFilter = "הכל";

        [ObservableProperty]
        private AdminUserDto? _selectedUser;

        [ObservableProperty]
        private string _formUsername = string.Empty;

        [ObservableProperty]
        private string _formEmail = string.Empty;

        [ObservableProperty]
        private string _formPassword = string.Empty;

        [ObservableProperty]
        private string _formRole = "User";

        [ObservableProperty]
        private int? _formClassId;

        [ObservableProperty]
        private bool _isEditMode;

        public ObservableCollection<ClassDto> Classes { get; } = new();
        public bool ShowClassSelector => FormRole == "User";

        [ObservableProperty]
        private bool _isBusy;

        [ObservableProperty]
        private string _statusMessage = string.Empty;

        public ObservableCollection<AdminUserDto> Users { get; } = new();
        public ObservableCollection<AdminUserDto> FilteredUsers { get; } = new();
        public ObservableCollection<string> RoleOptions { get; } = new() { "הכל", "Admin", "Teacher", "User", "Guest" };
        public ObservableCollection<string> FormRoleOptions { get; } = new() { "Admin", "Teacher", "User", "Guest" };

        public string FormTitle => IsEditMode ? "עריכת משתמש" : "הוספת משתמש";

        partial void OnIsEditModeChanged(bool value) => OnPropertyChanged(nameof(FormTitle));

        public AdminUsersViewModel(ApiService apiService)
        {
            _apiService = apiService;
            PropertyChanged += (_, e) =>
            {
                if (e.PropertyName is nameof(SearchText) or nameof(SelectedRoleFilter) or nameof(Users))
                    ApplyFilter();
                if (e.PropertyName is nameof(FormUsername) or nameof(FormEmail))
                    SaveCommand.NotifyCanExecuteChanged();
                if (e.PropertyName == nameof(FormRole))
                    OnPropertyChanged(nameof(ShowClassSelector));
            };
            _ = LoadUsersAsync();
        }

        partial void OnSearchTextChanged(string value) => ApplyFilter();
        partial void OnSelectedRoleFilterChanged(string value) => ApplyFilter();

        partial void OnSelectedUserChanged(AdminUserDto? value)
        {
            EditUserCommand.NotifyCanExecuteChanged();
            DeleteUserCommand.NotifyCanExecuteChanged();
        }

        private void ApplyFilter()
        {
            FilteredUsers.Clear();
            var q = (SearchText ?? string.Empty).Trim().ToLowerInvariant();
            var roleFilter = SelectedRoleFilter ?? "הכל";

            foreach (var u in Users)
            {
                var matchSearch = string.IsNullOrEmpty(q) ||
                    (u.Username?.Contains(q, System.StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (u.Email?.Contains(q, System.StringComparison.OrdinalIgnoreCase) ?? false);
                var matchRole = roleFilter == "הכל" || u.Role == roleFilter;
                if (matchSearch && matchRole)
                    FilteredUsers.Add(u);
            }

            if (SelectedUser != null && !FilteredUsers.Contains(SelectedUser))
                SelectedUser = null;
        }

        [RelayCommand]
        private async Task LoadUsersAsync()
        {
            if (_apiService.CurrentUserId == null) return;
            IsBusy = true;
            StatusMessage = "טוען משתמשים...";
            try
            {
                var list = await _apiService.GetUsersAsync();
                var classesList = await _apiService.GetAdminClassesAsync();
                Users.Clear();
                Classes.Clear();
                if (list != null)
                {
                    foreach (var u in list)
                        Users.Add(u);
                    StatusMessage = string.Empty;
                }
                else
                    StatusMessage = "השרת לא זמין. נא להפעיל את ה-Backend (פורט 5261) ולהפעיל מחדש.";
                Classes.Add(new ClassDto { Id = 0, Name = "— ללא כיתה —" });
                if (classesList != null)
                    foreach (var c in classesList)
                        Classes.Add(c);
                ApplyFilter();
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private void AddUser()
        {
            IsEditMode = false;
            SelectedUser = null;
            FormUsername = string.Empty;
            FormEmail = string.Empty;
            FormPassword = string.Empty;
            FormRole = "User";
            FormClassId = 0;
            StatusMessage = string.Empty;
        }

        [RelayCommand(CanExecute = nameof(CanEditOrDelete))]
        private void EditUser(AdminUserDto? user)
        {
            var u = user ?? SelectedUser;
            if (u == null) return;
            SelectedUser = u;
            IsEditMode = true;
            FormUsername = u.Username;
            FormEmail = u.Email;
            FormPassword = string.Empty;
            FormRole = u.Role;
            FormClassId = u.ClassId ?? 0;
        }

        [RelayCommand(CanExecute = nameof(CanEditOrDelete))]
        private async Task DeleteUserAsync(AdminUserDto? user)
        {
            var u = user ?? SelectedUser;
            if (u == null) return;
            SelectedUser = u;
            if (System.Windows.MessageBox.Show(
                $"האם אתה בטוח שברצונך למחוק את המשתמש \"{u.Username}\"?",
                "אישור מחיקה",
                System.Windows.MessageBoxButton.YesNo,
                System.Windows.MessageBoxImage.Warning) != System.Windows.MessageBoxResult.Yes)
                return;

            IsBusy = true;
            try
            {
                var ok = await _apiService.DeleteUserAsync(SelectedUser.Id);
                if (ok)
                {
                    Users.Remove(SelectedUser);
                    ApplyFilter();
                    FormUsername = FormEmail = FormPassword = string.Empty;
                    SelectedUser = null;
                    IsEditMode = false;
                    StatusMessage = string.Empty;
                }
                else
                    StatusMessage = "שגיאה במחיקת משתמש";
            }
            finally
            {
                IsBusy = false;
            }
        }

        private bool CanEditOrDelete(AdminUserDto? _ = null) => true; // always enabled when button visible; param from row

        [RelayCommand(CanExecute = nameof(CanSave))]
        private async Task SaveAsync()
        {
            if (string.IsNullOrWhiteSpace(FormUsername) || string.IsNullOrWhiteSpace(FormEmail))
                return;
            if (!IsEditMode && string.IsNullOrWhiteSpace(FormPassword))
            {
                StatusMessage = "נא להזין סיסמה למשתמש חדש";
                return;
            }

            IsBusy = true;
            StatusMessage = IsEditMode ? "שומר..." : "מוסיף...";
            try
            {
                if (IsEditMode && SelectedUser != null)
                {
                    var updated = await _apiService.UpdateUserAsync(
                        SelectedUser.Id,
                        FormUsername,
                        FormEmail,
                        string.IsNullOrWhiteSpace(FormPassword) ? null : FormPassword,
                        FormRole,
                        FormRole == "User" && FormClassId.HasValue && FormClassId.Value > 0 ? FormClassId : null);
                    if (updated != null)
                    {
                        await LoadUsersAsync();
                        StatusMessage = string.Empty;
                        FormUsername = FormEmail = FormPassword = string.Empty;
                        SelectedUser = null;
                        IsEditMode = false;
                    }
                    else
                        StatusMessage = "שגיאה בעדכון משתמש";
                }
                else
                {
                    var classId = FormRole == "User" && FormClassId.HasValue && FormClassId.Value > 0 ? FormClassId : null;
                    var (added, err) = await _apiService.AddUserAsync(FormUsername, FormEmail, FormPassword, FormRole, classId);
                    if (added != null)
                    {
                        await LoadUsersAsync();
                        StatusMessage = string.Empty;
                        FormUsername = FormEmail = FormPassword = string.Empty;
                    }
                    else
                        StatusMessage = "שגיאה: " + (err ?? "לא ידוע");
                }
            }
            finally
            {
                IsBusy = false;
                SaveCommand.NotifyCanExecuteChanged();
            }
        }

        private bool CanSave() => !string.IsNullOrWhiteSpace(FormUsername) && !string.IsNullOrWhiteSpace(FormEmail);

        [RelayCommand]
        private void CancelEdit()
        {
            IsEditMode = false;
            FormUsername = FormEmail = FormPassword = string.Empty;
            FormRole = "User";
            FormClassId = 0;
            SelectedUser = null;
            StatusMessage = string.Empty;
        }
    }
}
