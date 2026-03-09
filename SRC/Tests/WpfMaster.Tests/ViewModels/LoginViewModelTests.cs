using FluentAssertions;
using WpfMaster.Demo.Models;
using WpfMaster.Demo.Services;
using WpfMaster.Demo.ViewModels;

namespace WpfMaster.Tests.ViewModels
{
    public class LoginViewModelTests : IDisposable
    {
        private readonly string _dbPath;
        private readonly DatabaseService _db;
        private readonly AuthService _auth;
        private readonly NavigationService _nav;

        public LoginViewModelTests()
        {
            _dbPath = Path.Combine(Path.GetTempPath(), $"login_test_{Guid.NewGuid()}.db");
            _db = new DatabaseService(_dbPath);
            _auth = new AuthService(_db);
            _auth.Register("testuser", "test@test.com", "Pass123");
            NavigationService.Reset();
            _nav = NavigationService.Instance;
        }

        public void Dispose()
        {
            NavigationService.Reset();
            GC.Collect();
            GC.WaitForPendingFinalizers();
            if (File.Exists(_dbPath)) try { File.Delete(_dbPath); } catch { }
        }

        [Fact]
        public void LoginCommand_Disabled_WhenFieldsEmpty()
        {
            var vm = new LoginViewModel(_auth, _nav);
            vm.LoginCommand.CanExecute(null).Should().BeFalse();
        }

        [Fact]
        public void LoginCommand_Disabled_WhenOnlyUsernameFilled()
        {
            var vm = new LoginViewModel(_auth, _nav);
            vm.Username = "test";
            vm.LoginCommand.CanExecute(null).Should().BeFalse();
        }

        [Fact]
        public void LoginCommand_Enabled_WhenBothFieldsFilled()
        {
            var vm = new LoginViewModel(_auth, _nav);
            vm.Username = "testuser";
            vm.Password = "Pass123";
            vm.LoginCommand.CanExecute(null).Should().BeTrue();
        }

        [Fact]
        public void Login_SetsErrorMessage_WhenCredentialsInvalid()
        {
            var vm = new LoginViewModel(_auth, _nav);
            vm.Username = "testuser";
            vm.Password = "wrong";
            vm.LoginCommand.Execute(null);
            vm.ErrorMessage.Should().NotBeEmpty();
            vm.HasError.Should().BeTrue();
        }

        [Fact]
        public void Login_FiresLoginSucceeded_WhenCredentialsValid()
        {
            var vm = new LoginViewModel(_auth, _nav);
            User? receivedUser = null;
            vm.LoginSucceeded += u => receivedUser = u;
            vm.Username = "testuser";
            vm.Password = "Pass123";
            vm.LoginCommand.Execute(null);
            receivedUser.Should().NotBeNull();
            receivedUser!.Username.Should().Be("testuser");
        }
    }
}
