using System.Collections.ObjectModel;
using System.Windows;
using WpfMaster.Demo.Helpers;
using WpfMaster.Demo.Models;
using WpfMaster.Demo.Services;

namespace WpfMaster.Demo.ViewModels
{
    public class AdminViewModel : BaseViewModel
    {
        private readonly DatabaseService _db;
        private readonly AuthService _auth;

        private string _searchText = string.Empty;
        private string _selectedRole = "הכל";
        private User? _selectedUser;

        // ===== נתוני טופס הוספה/עריכה =====
        private string _formUsername = string.Empty;
        private string _formEmail = string.Empty;
        private string _formPassword = string.Empty;
        private string _formRole = "User";
        private bool _isEditMode;

        private ObservableCollection<User> _users        = new();
        private ObservableCollection<User> _filteredUsers = new();

        public ObservableCollection<User> Users
        {
            get => _users;
            private set => SetProperty(ref _users, value);
        }

        public ObservableCollection<User> FilteredUsers
        {
            get => _filteredUsers;
            private set => SetProperty(ref _filteredUsers, value);
        }

        public ObservableCollection<string> RoleOptions     { get; } = new() { "הכל", "Admin", "User", "Guest" };
        public ObservableCollection<string> FormRoleOptions { get; } = new() { "Admin", "User", "Guest" };

        public string SearchText
        {
            get => _searchText;
            set { SetProperty(ref _searchText, value); ApplyFilter(); }
        }

        public string SelectedRole
        {
            get => _selectedRole;
            set { SetProperty(ref _selectedRole, value); ApplyFilter(); }
        }

        public User? SelectedUser
        {
            get => _selectedUser;
            set { SetProperty(ref _selectedUser, value); EditUserCommand.RaiseCanExecuteChanged(); DeleteUserCommand.RaiseCanExecuteChanged(); }
        }

        public string FormUsername { get => _formUsername; set { SetProperty(ref _formUsername, value); SaveCommand.RaiseCanExecuteChanged(); } }
        public string FormEmail    { get => _formEmail;    set { SetProperty(ref _formEmail, value); SaveCommand.RaiseCanExecuteChanged(); } }
        public string FormPassword { get => _formPassword; set => SetProperty(ref _formPassword, value); }
        public string FormRole     { get => _formRole;     set => SetProperty(ref _formRole, value); }
        public bool IsEditMode     { get => _isEditMode;   set { SetProperty(ref _isEditMode, value); OnPropertyChanged(nameof(FormTitle)); } }

        public string FormTitle => IsEditMode ? "עריכת משתמש" : "הוספת משתמש";

        public RelayCommand AddUserCommand    { get; }
        public RelayCommand EditUserCommand   { get; }
        public RelayCommand DeleteUserCommand { get; }
        public RelayCommand SaveCommand       { get; }
        public RelayCommand CancelEditCommand { get; }

        public AdminViewModel(DatabaseService db, AuthService auth)
        {
            _db = db;
            _auth = auth;

            AddUserCommand = new RelayCommand(execute: StartAddUser);

            EditUserCommand = new RelayCommand(
                execute: StartEditUser,
                canExecute: () => SelectedUser != null
            );

            DeleteUserCommand = new RelayCommand(
                execute: ConfirmDeleteUser,
                canExecute: () => SelectedUser != null
            );

            SaveCommand = new RelayCommand(
                execute: SaveUser,
                canExecute: () => !string.IsNullOrWhiteSpace(FormUsername) && !string.IsNullOrWhiteSpace(FormEmail)
            );

            CancelEditCommand = new RelayCommand(execute: ClearForm);

            LoadUsers();
        }

        /// <summary>נקרא בכל חזרה לעמוד — מרענן מה-DB</summary>
        public void Refresh() => LoadUsers();

        private void LoadUsers()
        {
            Users = new ObservableCollection<User>(_db.GetAllUsers());
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            var filtered = Users.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(SearchText))
                filtered = filtered.Where(u =>
                    u.Username.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    u.Email.Contains(SearchText, StringComparison.OrdinalIgnoreCase));

            if (SelectedRole != "הכל")
                filtered = filtered.Where(u => u.Role == SelectedRole);

            FilteredUsers = new ObservableCollection<User>(filtered);
        }

        private void StartAddUser()
        {
            IsEditMode = false;
            SelectedUser = null;
            ClearForm();
        }

        private void StartEditUser()
        {
            if (SelectedUser == null) return;
            IsEditMode = true;
            FormUsername = SelectedUser.Username;
            FormEmail    = SelectedUser.Email;
            FormRole     = SelectedUser.Role;
            FormPassword = string.Empty;
        }

        private void ConfirmDeleteUser()
        {
            if (SelectedUser == null) return;

            var result = MessageBox.Show(
                $"האם אתה בטוח שברצונך למחוק את המשתמש \"{SelectedUser.Username}\"?",
                "אישור מחיקה",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                _db.DeleteUser(SelectedUser.Id);
                LoadUsers();
                ClearForm();
            }
        }

        private void SaveUser()
        {
            if (IsEditMode && SelectedUser != null)
            {
                SelectedUser.Username = FormUsername;
                SelectedUser.Email    = FormEmail;
                SelectedUser.Role     = FormRole;
                _db.UpdateUser(SelectedUser);
            }
            else
            {
                if (string.IsNullOrWhiteSpace(FormPassword))
                {
                    MessageBox.Show("נא להזין סיסמה למשתמש החדש", "שגיאה", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                _auth.Register(FormUsername, FormEmail, FormPassword, FormRole);
            }
            LoadUsers();
            ClearForm();
        }

        private void ClearForm()
        {
            IsEditMode   = false;
            FormUsername = string.Empty;
            FormEmail    = string.Empty;
            FormPassword = string.Empty;
            FormRole     = "User";
            SelectedUser = null;
        }
    }
}
