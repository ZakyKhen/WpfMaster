using FluentAssertions;
using WpfMaster.Demo.Models;
using WpfMaster.Demo.Services;

namespace WpfMaster.Tests.Services
{
    public class DatabaseServiceTests : IDisposable
    {
        private readonly string _dbPath;
        private readonly DatabaseService _db;

        public DatabaseServiceTests()
        {
            _dbPath = Path.Combine(Path.GetTempPath(), $"db_test_{Guid.NewGuid()}.db");
            _db = new DatabaseService(_dbPath);
        }

        public void Dispose()
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
            if (File.Exists(_dbPath)) try { File.Delete(_dbPath); } catch { }
        }

        [Fact]
        public void AddUser_InsertsUserIntoDatabase()
        {
            _db.AddUser(new User { Username = "user1", Email = "u1@test.com", PasswordHash = "hash1", Role = "User" });
            var users = _db.GetAllUsers();
            users.Should().ContainSingle(u => u.Username == "user1");
        }

        [Fact]
        public void GetAllUsers_ReturnsAllUsers()
        {
            _db.AddUser(new User { Username = "u1", Email = "u1@t.com", PasswordHash = "h", Role = "User" });
            _db.AddUser(new User { Username = "u2", Email = "u2@t.com", PasswordHash = "h", Role = "User" });
            _db.GetAllUsers().Count.Should().Be(2);
        }

        [Fact]
        public void DeleteUser_RemovesFromDatabase()
        {
            _db.AddUser(new User { Username = "del", Email = "del@t.com", PasswordHash = "h", Role = "User" });
            var user = _db.GetUserByUsername("del");
            user.Should().NotBeNull();
            _db.DeleteUser(user!.Id);
            _db.GetUserByUsername("del").Should().BeNull();
        }

        [Fact]
        public void UpdateUser_ChangesUserData()
        {
            _db.AddUser(new User { Username = "upd", Email = "old@t.com", PasswordHash = "h", Role = "User" });
            var user = _db.GetUserByUsername("upd");
            user!.Email = "new@t.com";
            user.Role = "Admin";
            _db.UpdateUser(user);
            var updated = _db.GetUserByUsername("upd");
            updated!.Email.Should().Be("new@t.com");
            updated.Role.Should().Be("Admin");
        }

        [Fact]
        public void SearchUsers_FiltersByUsername()
        {
            _db.AddUser(new User { Username = "alice", Email = "a@t.com", PasswordHash = "h", Role = "User" });
            _db.AddUser(new User { Username = "bob",   Email = "b@t.com", PasswordHash = "h", Role = "User" });
            var results = _db.SearchUsers("ali");
            results.Should().ContainSingle(u => u.Username == "alice");
        }

        [Fact]
        public void AddItem_InsertsItemIntoDatabase()
        {
            _db.AddItem(new InventoryItem { Name = "Item1", Category = "Cat", Price = 100, Quantity = 5, Status = "active" });
            var items = _db.GetAllItems();
            items.Should().ContainSingle(i => i.Name == "Item1");
        }

        [Fact]
        public void GetAllItems_ReturnsAllItems()
        {
            _db.AddItem(new InventoryItem { Name = "A", Category = "X", Price = 10, Quantity = 1, Status = "active" });
            _db.AddItem(new InventoryItem { Name = "B", Category = "X", Price = 20, Quantity = 2, Status = "active" });
            _db.GetAllItems().Count.Should().Be(2);
        }

        [Fact]
        public void DeleteItem_RemovesFromDatabase()
        {
            _db.AddItem(new InventoryItem { Name = "DelItem", Category = "X", Price = 10, Quantity = 1, Status = "active" });
            var item = _db.GetAllItems().First(i => i.Name == "DelItem");
            _db.DeleteItem(item.Id);
            _db.GetAllItems().Should().NotContain(i => i.Name == "DelItem");
        }

        [Fact]
        public void UpdateItem_ChangesItemData()
        {
            _db.AddItem(new InventoryItem { Name = "UpdItem", Category = "X", Price = 50, Quantity = 3, Status = "active" });
            var item = _db.GetAllItems().First(i => i.Name == "UpdItem");
            item.Price = 99;
            item.Status = "warning";
            _db.UpdateItem(item);
            var updated = _db.GetAllItems().First(i => i.Id == item.Id);
            updated.Price.Should().Be(99);
            updated.Status.Should().Be("warning");
        }

        [Fact]
        public void SearchItems_FiltersByName()
        {
            _db.AddItem(new InventoryItem { Name = "Laptop", Category = "Tech", Price = 3000, Quantity = 5, Status = "active" });
            _db.AddItem(new InventoryItem { Name = "Chair",  Category = "Furniture", Price = 500, Quantity = 10, Status = "active" });
            var results = _db.SearchItems("Lap");
            results.Should().ContainSingle(i => i.Name == "Laptop");
        }
    }
}
