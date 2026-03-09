// ╔══════════════════════════════════════════════════════════════════╗
// ║  DatabaseService.cs — שירות גישה ל-SQLite                       ║
// ║  חלק א (Users): מוכן לחלוטין — אל תשנה                         ║
// ║  חלק ב (YourTable): TODO Unit 4 — ממש לפי הפרויקט שלך          ║
// ║  ראה שיעורים: 6.1 (SQLite), 6.2 (Connected), 6.3 (Disconnected)║
// ╚══════════════════════════════════════════════════════════════════╝

using Microsoft.Data.Sqlite;
using YourApp.Wpf.Models;

namespace YourApp.Wpf.Services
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

        // ════════════════════════════════════════════════════════════
        // אתחול DB — יוצר טבלאות ו-Admin ברירת מחדל
        // ════════════════════════════════════════════════════════════

        /// <summary>יצירת טבלאות אם לא קיימות + Admin ברירת מחדל</summary>
        public void InitializeDatabase()
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            var cmd = connection.CreateCommand();

            // טבלת Users — חובה, אל תשנה!
            cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS Users (
                    Id           INTEGER  PRIMARY KEY AUTOINCREMENT,
                    Username     TEXT     NOT NULL UNIQUE,
                    Email        TEXT     NOT NULL,
                    PasswordHash TEXT     NOT NULL,
                    Role         TEXT     NOT NULL DEFAULT 'User',
                    CreatedAt    DATETIME DEFAULT CURRENT_TIMESTAMP
                );";
            cmd.ExecuteNonQuery();

            // TODO Unit 4: הוסף כאן את יצירת הטבלה שלך
            // העתק את הדפוס מלמעלה, שנה שמות לפי schema.sql שלך
            // דוגמה לפרויקט ספרייה:
            // cmd.CommandText = @"
            //     CREATE TABLE IF NOT EXISTS Books (
            //         Id          INTEGER  PRIMARY KEY AUTOINCREMENT,
            //         Title       TEXT     NOT NULL,
            //         Author      TEXT     NOT NULL,
            //         IsAvailable INTEGER  NOT NULL DEFAULT 1,
            //         AddedAt     DATETIME DEFAULT CURRENT_TIMESTAMP
            //     );";
            // cmd.ExecuteNonQuery();

            // יצירת Admin ברירת מחדל — מוכן, אל תשנה
            var checkAdmin = connection.CreateCommand();
            checkAdmin.CommandText = "SELECT COUNT(*) FROM Users WHERE Role='Admin'";
            var count = (long)(checkAdmin.ExecuteScalar() ?? 0);
            if (count == 0)
            {
                var adminCmd = connection.CreateCommand();
                adminCmd.CommandText = @"
                    INSERT INTO Users (Username, Email, PasswordHash, Role)
                    VALUES ('admin', 'admin@app.com', $hash, 'Admin')";
                adminCmd.Parameters.AddWithValue("$hash",
                    BCrypt.Net.BCrypt.HashPassword("Admin123", workFactor: 11));
                adminCmd.ExecuteNonQuery();
            }
        }

        // ════════════════════════════════════════════════════════════
        // Users — מוכן לחלוטין, אל תשנה
        // ════════════════════════════════════════════════════════════

        public void AddUser(User user)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO Users (Username, Email, PasswordHash, Role)
                VALUES ($username, $email, $hash, $role)";
            cmd.Parameters.AddWithValue("$username", user.Username);
            cmd.Parameters.AddWithValue("$email",    user.Email);
            cmd.Parameters.AddWithValue("$hash",     user.PasswordHash);
            cmd.Parameters.AddWithValue("$role",     user.Role);
            cmd.ExecuteNonQuery();
        }

        public void UpdateUser(User user)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                UPDATE Users SET Username=$username, Email=$email, Role=$role
                WHERE Id=$id";
            cmd.Parameters.AddWithValue("$username", user.Username);
            cmd.Parameters.AddWithValue("$email",    user.Email);
            cmd.Parameters.AddWithValue("$role",     user.Role);
            cmd.Parameters.AddWithValue("$id",       user.Id);
            cmd.ExecuteNonQuery();
        }

        public void DeleteUser(int userId)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            var cmd = connection.CreateCommand();
            cmd.CommandText = "DELETE FROM Users WHERE Id=$id";
            cmd.Parameters.AddWithValue("$id", userId);
            cmd.ExecuteNonQuery();
        }

        public List<User> GetAllUsers()
        {
            var users = new List<User>();
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            var cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT Id, Username, Email, PasswordHash, Role, CreatedAt FROM Users ORDER BY CreatedAt DESC";
            using var reader = cmd.ExecuteReader();
            while (reader.Read()) users.Add(MapUser(reader));
            return users;
        }

        public List<User> SearchUsers(string query)
        {
            var users = new List<User>();
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                SELECT Id, Username, Email, PasswordHash, Role, CreatedAt FROM Users
                WHERE Username LIKE $q OR Email LIKE $q ORDER BY Username";
            cmd.Parameters.AddWithValue("$q", $"%{query}%");
            using var reader = cmd.ExecuteReader();
            while (reader.Read()) users.Add(MapUser(reader));
            return users;
        }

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

        private static User MapUser(SqliteDataReader r) => new()
        {
            Id           = r.GetInt32(0),
            Username     = r.GetString(1),
            Email        = r.GetString(2),
            PasswordHash = r.GetString(3),
            Role         = r.GetString(4),
            CreatedAt    = r.IsDBNull(5) ? DateTime.Now : DateTime.Parse(r.GetString(5))
        };

        // ════════════════════════════════════════════════════════════
        // TODO Unit 4 — YourTable (החלף בשם הטבלה שלך)
        // ════════════════════════════════════════════════════════════
        // הוראות:
        // 1. החלף "YourModel" בשם המחלקה שלך (Book, Product, Patient...)
        // 2. עדכן את שמות העמודות בכל מתודה לפי הטבלה ב-schema.sql
        // 3. עדכן את MapItem כך שיתאים לשדות המחלקה שלך
        // ראה שיעור 6.2 (Connected) ו-6.3 (Disconnected)

        /// <summary>
        /// TODO Unit 4: ממש הוספת רשומה חדשה לטבלה שלך
        /// דפוס: פתח חיבור → צור Command → הגדר Parameters → ExecuteNonQuery
        /// </summary>
        public void AddItem(YourModel item)
        {
            // TODO Unit 4:
            // using var connection = new SqliteConnection(_connectionString);
            // connection.Open();
            // var cmd = connection.CreateCommand();
            // cmd.CommandText = @"
            //     INSERT INTO YourTable (Name, Status)
            //     VALUES ($name, $status)";
            // cmd.Parameters.AddWithValue("$name",   item.Name);
            // cmd.Parameters.AddWithValue("$status", item.Status);
            // cmd.ExecuteNonQuery();
            throw new NotImplementedException("TODO Unit 4: ממש AddItem");
        }

        /// <summary>
        /// TODO Unit 4: ממש עדכון רשומה קיימת
        /// דפוס: UPDATE ... SET ... WHERE Id=$id
        /// </summary>
        public void UpdateItem(YourModel item)
        {
            // TODO Unit 4:
            // using var connection = new SqliteConnection(_connectionString);
            // connection.Open();
            // var cmd = connection.CreateCommand();
            // cmd.CommandText = @"
            //     UPDATE YourTable SET Name=$name, Status=$status WHERE Id=$id";
            // cmd.Parameters.AddWithValue("$name",   item.Name);
            // cmd.Parameters.AddWithValue("$status", item.Status);
            // cmd.Parameters.AddWithValue("$id",     item.Id);
            // cmd.ExecuteNonQuery();
            throw new NotImplementedException("TODO Unit 4: ממש UpdateItem");
        }

        /// <summary>
        /// TODO Unit 4: ממש מחיקת רשומה לפי Id
        /// דפוס: DELETE FROM ... WHERE Id=$id
        /// </summary>
        public void DeleteItem(int id)
        {
            // TODO Unit 4:
            // using var connection = new SqliteConnection(_connectionString);
            // connection.Open();
            // var cmd = connection.CreateCommand();
            // cmd.CommandText = "DELETE FROM YourTable WHERE Id=$id";
            // cmd.Parameters.AddWithValue("$id", id);
            // cmd.ExecuteNonQuery();
            throw new NotImplementedException("TODO Unit 4: ממש DeleteItem");
        }

        /// <summary>
        /// TODO Unit 4: ממש טעינת כל הרשומות (Disconnected Mode)
        /// דפוס: SELECT → reader.Read() → Add לרשימה → Return
        /// </summary>
        public List<YourModel> GetAllItems()
        {
            var items = new List<YourModel>();
            // TODO Unit 4:
            // using var connection = new SqliteConnection(_connectionString);
            // connection.Open();
            // var cmd = connection.CreateCommand();
            // cmd.CommandText = "SELECT Id, Name, Status FROM YourTable ORDER BY Name";
            // using var reader = cmd.ExecuteReader();
            // while (reader.Read())
            //     items.Add(MapItem(reader));
            return items; // ← החזר items אחרי מילוי הלוגיקה
        }

        /// <summary>
        /// TODO Unit 4: ממש חיפוש רשומות לפי שם
        /// דפוס: WHERE Name LIKE $q עם Parameters
        /// </summary>
        public List<YourModel> SearchItems(string query)
        {
            var items = new List<YourModel>();
            // TODO Unit 4: דומה ל-GetAllItems + WHERE Name LIKE $q
            // cmd.Parameters.AddWithValue("$q", $"%{query}%");
            return items;
        }

        /// <summary>
        /// TODO Unit 4: ממש המרת שורת reader למחלקה
        /// דפוס: new YourModel { Id = r.GetInt32(0), Name = r.GetString(1), ... }
        /// </summary>
        private static YourModel MapItem(SqliteDataReader r) => new()
        {
            Id     = r.GetInt32(0),
            Name   = r.GetString(1),
            Status = r.GetString(2)
            // TODO: הוסף שדות נוספים לפי הטבלה שלך
        };
    }
}
