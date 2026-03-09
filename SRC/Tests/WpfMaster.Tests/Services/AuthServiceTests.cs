using FluentAssertions;
using WpfMaster.Demo.Services;

namespace WpfMaster.Tests.Services
{
    public class AuthServiceTests : IDisposable
    {
        private readonly string _dbPath;
        private readonly DatabaseService _db;
        private readonly AuthService _auth;

        public AuthServiceTests()
        {
            _dbPath = Path.Combine(Path.GetTempPath(), $"auth_test_{Guid.NewGuid()}.db");
            _db = new DatabaseService(_dbPath);
            _auth = new AuthService(_db);
        }

        public void Dispose()
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
            if (File.Exists(_dbPath)) try { File.Delete(_dbPath); } catch { }
        }

        [Fact]
        public void Register_Succeeds_WithValidData()
        {
            bool result = _auth.Register("alice", "alice@test.com", "Pass123");
            result.Should().BeTrue();
            _db.GetUserByUsername("alice").Should().NotBeNull();
        }

        [Fact]
        public void Register_Fails_WhenUsernameExists()
        {
            _auth.Register("bob", "bob@test.com", "Pass123");
            bool second = _auth.Register("bob", "bob2@test.com", "Pass123");
            second.Should().BeFalse();
        }

        [Fact]
        public void Register_Fails_WhenEmptyUsername()
        {
            bool result = _auth.Register("", "a@b.com", "Pass123");
            result.Should().BeFalse();
        }

        [Fact]
        public void Login_Succeeds_WithCorrectCredentials()
        {
            _auth.Register("charlie", "charlie@test.com", "Pass123");
            var user = _auth.Login("charlie", "Pass123");
            user.Should().NotBeNull();
            user!.Username.Should().Be("charlie");
        }

        [Fact]
        public void Login_Fails_WithWrongPassword()
        {
            _auth.Register("dave", "dave@test.com", "Pass123");
            var user = _auth.Login("dave", "WrongPass");
            user.Should().BeNull();
        }

        [Fact]
        public void Login_ReturnsNull_WhenUserNotFound()
        {
            var user = _auth.Login("nonexistent", "Pass123");
            user.Should().BeNull();
        }

        [Fact]
        public void HashPassword_ReturnsDifferentHash_ForSamePassword()
        {
            string hash1 = _auth.HashPassword("Pass123");
            string hash2 = _auth.HashPassword("Pass123");
            hash1.Should().NotBe(hash2, because: "BCrypt uses random salt");
        }

        [Fact]
        public void VerifyPassword_ReturnsTrue_WithCorrectPassword()
        {
            string hash = _auth.HashPassword("MySecret1");
            bool valid = _auth.VerifyPassword("MySecret1", hash);
            valid.Should().BeTrue();
        }

        [Fact]
        public void VerifyPassword_ReturnsFalse_WithWrongPassword()
        {
            string hash = _auth.HashPassword("MySecret1");
            bool valid = _auth.VerifyPassword("WrongPass", hash);
            valid.Should().BeFalse();
        }
    }
}
