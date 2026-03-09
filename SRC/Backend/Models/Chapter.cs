using Postgrest.Attributes;
using Postgrest.Models;

namespace WpfMaster.Api.Models
{
    [Table("chapters")]
    public class Chapter : BaseModel
    {
        [PrimaryKey("id", false)]
        public int Id { get; set; }

        [Column("chapter_name")]
        public string ChapterName { get; set; } = null!;

        [Column("sort_order")]
        public int SortOrder { get; set; }
    }
}
