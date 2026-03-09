using Microsoft.Data.Sqlite;
using WpfMaster.Demo.Models;

namespace WpfMaster.Demo.Services
{
    /// <summary>שירות גישה ל-SQLite — Connected Mode לפעולות בודדות, Disconnected Mode לרשימות</summary>
    public class DatabaseService
    {
        private readonly string _connectionString;

        public DatabaseService(string dbPath)
        {
            _connectionString = $"Data Source={dbPath}";
            InitializeDatabase();
        }

        /// <summary>יצירת טבלאות אם לא קיימות + Admin ברירת מחדל</summary>
        public void InitializeDatabase()
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS Users (
                    Id           INTEGER PRIMARY KEY AUTOINCREMENT,
                    Username     TEXT    NOT NULL UNIQUE,
                    Email        TEXT    NOT NULL,
                    PasswordHash TEXT    NOT NULL,
                    Role         TEXT    NOT NULL DEFAULT 'User',
                    CreatedAt    DATETIME DEFAULT CURRENT_TIMESTAMP
                );

                CREATE TABLE IF NOT EXISTS InventoryItems (
                    Id        INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name      TEXT    NOT NULL,
                    Category  TEXT    NOT NULL DEFAULT '',
                    Price     REAL    NOT NULL DEFAULT 0,
                    Quantity  INTEGER NOT NULL DEFAULT 0,
                    Status    TEXT    NOT NULL DEFAULT 'active',
                    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP
                );";
            cmd.ExecuteNonQuery();
        }

        // ===== Connected Mode — Users =====

        /// <summary>הוספת משתמש חדש ל-DB</summary>
        public void AddUser(User user)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO Users (Username, Email, PasswordHash, Role)
                VALUES ($username, $email, $hash, $role)";
            cmd.Parameters.AddWithValue("$username", user.Username);
            cmd.Parameters.AddWithValue("$email", user.Email);
            cmd.Parameters.AddWithValue("$hash", user.PasswordHash);
            cmd.Parameters.AddWithValue("$role", user.Role);
            cmd.ExecuteNonQuery();
        }

        /// <summary>עדכון פרטי משתמש קיים</summary>
        public void UpdateUser(User user)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                UPDATE Users
                SET Username=$username, Email=$email, Role=$role
                WHERE Id=$id";
            cmd.Parameters.AddWithValue("$username", user.Username);
            cmd.Parameters.AddWithValue("$email", user.Email);
            cmd.Parameters.AddWithValue("$role", user.Role);
            cmd.Parameters.AddWithValue("$id", user.Id);
            cmd.ExecuteNonQuery();
        }

        /// <summary>מחיקת משתמש לפי Id</summary>
        public void DeleteUser(int userId)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            var cmd = connection.CreateCommand();
            cmd.CommandText = "DELETE FROM Users WHERE Id=$id";
            cmd.Parameters.AddWithValue("$id", userId);
            cmd.ExecuteNonQuery();
        }

        // ===== Disconnected Mode — Users =====

        /// <summary>טעינת כל המשתמשים מה-DB</summary>
        public List<User> GetAllUsers()
        {
            var users = new List<User>();
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            var cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT Id, Username, Email, PasswordHash, Role, CreatedAt FROM Users ORDER BY CreatedAt DESC";
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                users.Add(MapUser(reader));
            }
            return users;
        }

        /// <summary>חיפוש משתמשים לפי שם או אימייל</summary>
        public List<User> SearchUsers(string query)
        {
            var users = new List<User>();
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                SELECT Id, Username, Email, PasswordHash, Role, CreatedAt
                FROM Users
                WHERE Username LIKE $q OR Email LIKE $q
                ORDER BY Username";
            cmd.Parameters.AddWithValue("$q", $"%{query}%");
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                users.Add(MapUser(reader));
            }
            return users;
        }

        /// <summary>מציאת משתמש לפי שם משתמש — לכניסה</summary>
        public User? GetUserByUsername(string username)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            var cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT Id, Username, Email, PasswordHash, Role, CreatedAt FROM Users WHERE Username=$username LIMIT 1";
            cmd.Parameters.AddWithValue("$username", username);
            using var reader = cmd.ExecuteReader();
            return reader.Read() ? MapUser(reader) : null;
        }

        private static User MapUser(SqliteDataReader reader) => new()
        {
            Id = reader.GetInt32(0),
            Username = reader.GetString(1),
            Email = reader.GetString(2),
            PasswordHash = reader.GetString(3),
            Role = reader.GetString(4),
            CreatedAt = reader.IsDBNull(5) ? DateTime.Now : DateTime.Parse(reader.GetString(5))
        };

        // ===== Connected Mode — InventoryItems =====

        /// <summary>הוספת פריט מלאי חדש</summary>
        public void AddItem(InventoryItem item)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO InventoryItems (Name, Category, Price, Quantity, Status)
                VALUES ($name, $category, $price, $qty, $status)";
            cmd.Parameters.AddWithValue("$name", item.Name);
            cmd.Parameters.AddWithValue("$category", item.Category);
            cmd.Parameters.AddWithValue("$price", (double)item.Price);
            cmd.Parameters.AddWithValue("$qty", item.Quantity);
            cmd.Parameters.AddWithValue("$status", item.Status);
            cmd.ExecuteNonQuery();
        }

        /// <summary>עדכון פריט מלאי קיים</summary>
        public void UpdateItem(InventoryItem item)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                UPDATE InventoryItems
                SET Name=$name, Category=$category, Price=$price, Quantity=$qty, Status=$status
                WHERE Id=$id";
            cmd.Parameters.AddWithValue("$name", item.Name);
            cmd.Parameters.AddWithValue("$category", item.Category);
            cmd.Parameters.AddWithValue("$price", (double)item.Price);
            cmd.Parameters.AddWithValue("$qty", item.Quantity);
            cmd.Parameters.AddWithValue("$status", item.Status);
            cmd.Parameters.AddWithValue("$id", item.Id);
            cmd.ExecuteNonQuery();
        }

        /// <summary>מחיקת פריט מלאי לפי Id</summary>
        public void DeleteItem(int id)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            var cmd = connection.CreateCommand();
            cmd.CommandText = "DELETE FROM InventoryItems WHERE Id=$id";
            cmd.Parameters.AddWithValue("$id", id);
            cmd.ExecuteNonQuery();
        }

        // ===== Disconnected Mode — InventoryItems =====

        /// <summary>טעינת כל פריטי המלאי</summary>
        public List<InventoryItem> GetAllItems()
        {
            var items = new List<InventoryItem>();
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            var cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT Id, Name, Category, Price, Quantity, Status, CreatedAt FROM InventoryItems ORDER BY Name";
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                items.Add(MapItem(reader));
            }
            return items;
        }

        /// <summary>חיפוש וסינון פריטים לפי שם וקטגוריה</summary>
        public List<InventoryItem> SearchItems(string query, string? category = null)
        {
            var items = new List<InventoryItem>();
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            var cmd = connection.CreateCommand();
            if (string.IsNullOrEmpty(category) || category == "הכל")
            {
                cmd.CommandText = "SELECT Id, Name, Category, Price, Quantity, Status, CreatedAt FROM InventoryItems WHERE Name LIKE $q ORDER BY Name";
                cmd.Parameters.AddWithValue("$q", $"%{query}%");
            }
            else
            {
                cmd.CommandText = "SELECT Id, Name, Category, Price, Quantity, Status, CreatedAt FROM InventoryItems WHERE Name LIKE $q AND Category=$cat ORDER BY Name";
                cmd.Parameters.AddWithValue("$q", $"%{query}%");
                cmd.Parameters.AddWithValue("$cat", category);
            }
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                items.Add(MapItem(reader));
            }
            return items;
        }

        private static InventoryItem MapItem(SqliteDataReader reader) => new()
        {
            Id = reader.GetInt32(0),
            Name = reader.GetString(1),
            Category = reader.GetString(2),
            Price = (decimal)reader.GetDouble(3),
            Quantity = reader.GetInt32(4),
            Status = reader.GetString(5),
            CreatedAt = reader.IsDBNull(6) ? DateTime.Now : DateTime.Parse(reader.GetString(6))
        };
    }
}
