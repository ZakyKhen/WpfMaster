using Postgrest.Attributes;
using Postgrest.Models;

namespace WpfMaster.Api.Models
{
    [Table("lessons")]
    public class Lesson : BaseModel
    {
        [PrimaryKey("id", false)]
        public int Id { get; set; }

        [Column("title")]
        public string Title { get; set; } = null!;

        [Column("chapter_id")]
        public int ChapterId { get; set; }

        [Column("sort_order")]
        public int SortOrder { get; set; }

        [Column("description")]
        public string Description { get; set; } = null!;

        [Column("content_path")]
        public string ContentPath { get; set; } = null!;
    }
}
