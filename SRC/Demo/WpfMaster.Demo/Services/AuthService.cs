using WpfMaster.Demo.Models;
using BC = BCrypt.Net.BCrypt;

namespace WpfMaster.Demo.Services
{
    /// <summary>שירות אימות — הרשמה, כניסה, Hashing</summary>
    public class AuthService
    {
        private readonly DatabaseService _db;

        public AuthService(DatabaseService db)
        {
            _db = db;
        }

        /// <summary>הצפנת סיסמה עם BCrypt</summary>
        public string HashPassword(string password) =>
            BC.HashPassword(password, workFactor: 11);

        /// <summary>אימות סיסמה מול Hash שמור</summary>
        public bool VerifyPassword(string password, string hash) =>
            BC.Verify(password, hash);

        /// <summary>הרשמת משתמש חדש — מחזיר true אם הצליח</summary>
        public bool Register(string username, string email, string password, string role = "User")
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return false;

            var existing = _db.GetUserByUsername(username);
            if (existing != null) return false;

            var user = new User
            {
                Username = username,
                Email = email,
                PasswordHash = HashPassword(password),
                Role = role
            };

            try
            {
                _db.AddUser(user);
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>כניסת משתמש — מחזיר את ה-User אם הצליח, null אחרת</summary>
        public User? Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return null;

            var user = _db.GetUserByUsername(username);
            if (user == null) return null;

            return VerifyPassword(password, user.PasswordHash) ? user : null;
        }
    }
}
