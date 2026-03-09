// ╔══════════════════════════════════════════════════════════╗
// ║  AdminViewModel.cs — 70% מוכן                           ║
// ║  תפקיד: ניהול משתמשים — CRUD + חיפוש + סינון תפקיד     ║
// ╚══════════════════════════════════════════════════════════╝

// ═══ מה יש לממש בקובץ זה ═══
// [1] DoSave()  — TODO Unit 4
// [2] DoDelete() — TODO Unit 4
// שאר הקוד מוכן
// ראה שיעורים: 6.2+6.3 (CRUD), 7.1 (הרשאות)

using System.Collections.ObjectModel;
using System.Windows;
using YourApp.Wpf.Helpers;
using YourApp.Wpf.Models;
using YourApp.Wpf.Services;

namespace YourApp.Wpf.ViewModels
{
    public class AdminViewModel : BaseViewModel
    {
        private readonly DatabaseService _db;
        private readonly AuthService     _auth;

        private ObservableCollection<User> _users = new();
        public ObservableCollection<User> Users
        {
            get => _users;
            set => SetProperty(ref _users, value);
        }

        private ObservableCollection<User> _filteredUsers = new();
        public ObservableCollection<User> FilteredUsers
        {
            get => _filteredUsers;
            set => SetProperty(ref _filteredUsers, value);
        }

        private string _searchText = string.Empty;
        public string SearchText
        {
            get => _searchText;
            set { SetProperty(ref _searchText, value); ApplyFilter(); }
        }

        private string _roleFilter = "הכל";
        public string RoleFilter
        {
            get => _roleFilter;
            set { SetProperty(ref _roleFilter, value); ApplyFilter(); }
        }

        public List<string> RoleOptions { get; } = new() { "הכל", "Admin", "User", "Guest" };

        // שדות טופס
        private string _formUsername = string.Empty;
        private string _formEmail    = string.Empty;
        private string _formRole     = "User";
        private bool   _isEditMode;
        private User?  _selectedUser;

        public string FormUsername { get => _formUsername; set => SetProperty(ref _formUsername, value); }
        public string FormEmail    { get => _formEmail;    set => SetProperty(ref _formEmail, value); }
        public string FormRole     { get => _formRole;     set => SetProperty(ref _formRole, value); }
        public bool   IsEditMode   { get => _isEditMode;   set { SetProperty(ref _isEditMode, value); OnPropertyChanged(nameof(FormTitle)); } }
        public string FormTitle    => IsEditMode ? "עריכת משתמש" : "הוספת משתמש חדש";
        public User?  SelectedUser
        {
            get => _selectedUser;
            set => SetProperty(ref _selectedUser, value);
        }

        public List<string> RoleFormOptions { get; } = new() { "Admin", "User", "Guest" };

        public RelayCommand SaveCommand   { get; }
        public RelayCommand DeleteCommand { get; }
        public RelayCommand EditCommand   { get; }
        public RelayCommand CancelCommand { get; }

        public AdminViewModel(DatabaseService db, AuthService auth)
        {
            _db   = db;
            _auth = auth;

            SaveCommand   = new RelayCommand(DoSave,   () => !string.IsNullOrWhiteSpace(FormUsername));
            DeleteCommand = new RelayCommand(DoDelete, () => SelectedUser != null);
            EditCommand   = new RelayCommand(StartEdit,() => SelectedUser != null);
            CancelCommand = new RelayCommand(CancelEdit);

            LoadUsers();
        }

        public void Refresh() => LoadUsers();

        private void LoadUsers()
        {
            var all = _db.GetAllUsers();
            Users        = new ObservableCollection<User>(all);
            FilteredUsers = new ObservableCollection<User>(all);
        }

        private void ApplyFilter()
        {
            var all = string.IsNullOrWhiteSpace(SearchText)
                ? _db.GetAllUsers()
                : _db.SearchUsers(SearchText);

            var filtered = RoleFilter == "הכל"
                ? all
                : all.Where(u => u.Role == RoleFilter).ToList();

            FilteredUsers = new ObservableCollection<User>(filtered);
        }

        private void StartEdit()
        {
            if (SelectedUser == null) return;
            FormUsername = SelectedUser.Username;
            FormEmail    = SelectedUser.Email;
            FormRole     = SelectedUser.Role;
            IsEditMode   = true;
        }

        private void CancelEdit()
        {
            FormUsername = string.Empty;
            FormEmail    = string.Empty;
            FormRole     = "User";
            IsEditMode   = false;
            SelectedUser = null;
        }

        private void DoSave()
        {
            // TODO Unit 4:
            // if (IsEditMode && SelectedUser != null)
            // {
            //     SelectedUser.Username = FormUsername;
            //     SelectedUser.Email    = FormEmail;
            //     SelectedUser.Role     = FormRole;
            //     _db.UpdateUser(SelectedUser);
            // }
            // else
            // {
            //     bool ok = _auth.Register(FormUsername, FormEmail, "TempPass1", FormRole);
            //     if (!ok) { MessageBox.Show("שם משתמש כבר קיים"); return; }
            // }
            // CancelEdit();
            // LoadUsers();
            throw new NotImplementedException("TODO Unit 4: ממש DoSave");
        }

        private void DoDelete()
        {
            // TODO Unit 4:
            // if (SelectedUser == null) return;
            // var res = MessageBox.Show($"למחוק את {SelectedUser.Username}?",
            //     "אישור מחיקה", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            // if (res == MessageBoxResult.Yes)
            // {
            //     _db.DeleteUser(SelectedUser.Id);
            //     LoadUsers();
            // }
            throw new NotImplementedException("TODO Unit 4: ממש DoDelete");
        }
    }
}
