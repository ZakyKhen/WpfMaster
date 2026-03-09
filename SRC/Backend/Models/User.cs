using Postgrest.Attributes;
using Postgrest.Models;

namespace WpfMaster.Api.Models
{
    [Table("users")]
    public class User : BaseModel
    {
        [PrimaryKey("id", false)]
        public int Id { get; set; }

        [Column("username")]
        public string Username { get; set; } = string.Empty;

        [Column("password_hash")]
        public string? PasswordHash { get; set; }

        [Column("email")]
        public string Email { get; set; } = string.Empty;

        [Column("phone_prefix_id")]
        public int? PhonePrefixId { get; set; }

        [Column("phone_number")]
        public string? PhoneNumber { get; set; }

        [Column("gender_id")]
        public int? GenderId { get; set; }

        [Column("birth_date")]
        public DateTime? BirthDate { get; set; }

        [Column("provider")]
        public string Provider { get; set; } = "Local";

        [Column("provider_id")]
        public string? ProviderId { get; set; }

        [Column("role_id")]
        public int RoleId { get; set; }

        [Column("class_id")]
        public int? ClassId { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }
    }
}
