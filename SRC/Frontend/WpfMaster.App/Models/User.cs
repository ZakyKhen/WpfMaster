namespace WpfMaster.App.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int RoleId { get; set; }
        /// <summary>Display name for role (e.g. Admin, User, Guest).</summary>
        public string Role => RoleId switch { 1 => "Admin", 2 => "User", _ => "Guest" };
        public DateTime CreatedAt { get; set; }
    }
}
