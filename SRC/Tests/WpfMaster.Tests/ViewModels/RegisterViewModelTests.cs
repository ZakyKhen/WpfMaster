using FluentAssertions;
using WpfMaster.Demo.Services;
using WpfMaster.Demo.ViewModels;

namespace WpfMaster.Tests.ViewModels
{
    public class RegisterViewModelTests : IDisposable
    {
        private readonly string _dbPath;
        private readonly DatabaseService _db;
        private readonly AuthService _auth;
        private readonly NavigationService _nav;

        public RegisterViewModelTests()
        {
            _dbPath = Path.Combine(Path.GetTempPath(), $"reg_test_{Guid.NewGuid()}.db");
            _db = new DatabaseService(_dbPath);
            _auth = new AuthService(_db);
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
        public void RegisterCommand_Disabled_WhenAllFieldsEmpty()
        {
            var vm = new RegisterViewModel(_auth, _nav);
            vm.RegisterCommand.CanExecute(null).Should().BeFalse();
        }

        [Fact]
        public void UsernameError_Set_WhenTooShort()
        {
            var vm = new RegisterViewModel(_auth, _nav);
            vm.Username = "ab";
            vm.UsernameError.Should().NotBeEmpty();
        }

        [Fact]
        public void UsernameError_Empty_WhenValid()
        {
            var vm = new RegisterViewModel(_auth, _nav);
            vm.Username = "validuser";
            vm.UsernameError.Should().BeEmpty();
        }

        [Fact]
        public void EmailError_Set_WhenInvalidFormat()
        {
            var vm = new RegisterViewModel(_auth, _nav);
            vm.Email = "notanemail";
            vm.EmailError.Should().NotBeEmpty();
        }

        [Fact]
        public void EmailError_Empty_WhenValidFormat()
        {
            var vm = new RegisterViewModel(_auth, _nav);
            vm.Email = "test@example.com";
            vm.EmailError.Should().BeEmpty();
        }

        [Fact]
        public void PasswordError_Set_WhenTooShort()
        {
            var vm = new RegisterViewModel(_auth, _nav);
            vm.Password = "abc";
            vm.PasswordError.Should().NotBeEmpty();
        }

        [Fact]
        public void PasswordError_Set_WhenNoDigit()
        {
            var vm = new RegisterViewModel(_auth, _nav);
            vm.Password = "abcdefgh";
            vm.PasswordError.Should().NotBeEmpty();
        }

        [Fact]
        public void PasswordError_Empty_WhenStrong()
        {
            var vm = new RegisterViewModel(_auth, _nav);
            vm.Password = "Pass123";
            vm.PasswordError.Should().BeEmpty();
        }

        [Fact]
        public void ConfirmPasswordError_Set_WhenDoesntMatch()
        {
            var vm = new RegisterViewModel(_auth, _nav);
            vm.Password = "Pass123";
            vm.ConfirmPassword = "different";
            vm.ConfirmPasswordError.Should().NotBeEmpty();
        }

        [Fact]
        public void ConfirmPasswordError_Empty_WhenMatches()
        {
            var vm = new RegisterViewModel(_auth, _nav);
            vm.Password = "Pass123";
            vm.ConfirmPassword = "Pass123";
            vm.ConfirmPasswordError.Should().BeEmpty();
        }

        [Fact]
        public void RegisterCommand_Enabled_WhenAllFieldsValid()
        {
            var vm = new RegisterViewModel(_auth, _nav);
            vm.Username = "newuser";
            vm.Email = "new@test.com";
            vm.Password = "Pass123";
            vm.ConfirmPassword = "Pass123";
            vm.RegisterCommand.CanExecute(null).Should().BeTrue();
        }

        [Fact]
        public void Register_FiresSucceeded_WhenAllValid()
        {
            var vm = new RegisterViewModel(_auth, _nav);
            bool fired = false;
            vm.RegisterSucceeded += () => fired = true;
            vm.Username = "newuser";
            vm.Email = "new@test.com";
            vm.Password = "Pass123";
            vm.ConfirmPassword = "Pass123";
            vm.RegisterCommand.Execute(null);
            fired.Should().BeTrue();
        }
    }
}
