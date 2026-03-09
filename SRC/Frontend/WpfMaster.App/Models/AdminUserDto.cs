using System.Text.Json.Serialization;

namespace WpfMaster.App.Models
{
    public class AdminUserDto
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        [JsonPropertyName("roleId")]
        public int RoleId { get; set; }
        public string Role { get; set; } = string.Empty;
        [JsonPropertyName("classId")]
        public int? ClassId { get; set; }
        [JsonPropertyName("className")]
        public string? ClassName { get; set; }
        [JsonPropertyName("createdAt")]
        public DateTime CreatedAt { get; set; }
    }
}
