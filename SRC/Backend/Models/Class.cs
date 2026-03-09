using Postgrest.Attributes;
using Postgrest.Models;

namespace WpfMaster.Api.Models
{
    [Table("classes")]
    public class Class : BaseModel
    {
        [PrimaryKey("id", false)]
        public int Id { get; set; }

        [Column("name")]
        public string Name { get; set; } = string.Empty;

        [Column("class_code")]
        public string? ClassCode { get; set; }

        [Column("teacher_id")]
        public int? TeacherId { get; set; }

        [Column("created_at")]
        public DateTime? CreatedAt { get; set; }
    }
}
