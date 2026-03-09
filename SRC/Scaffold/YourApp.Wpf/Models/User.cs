// ╔══════════════════════════════════════════════════════════╗
// ║  User.cs — מחלקת המשתמש                                 ║
// ║  תפקיד: מייצגת שורה אחת מטבלת Users ב-DB               ║
// ║  הערה: אל תשנה קובץ זה — Users נדרש בכל פרויקט         ║
// ╚══════════════════════════════════════════════════════════╝

namespace YourApp.Wpf.Models
{
    public class User
    {
        public int    Id           { get; set; }
        public string Username     { get; set; } = string.Empty;
        public string Email        { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Role         { get; set; } = "User"; // "Admin" / "User" / "Guest"
        public DateTime CreatedAt  { get; set; } = DateTime.Now;
    }
}
