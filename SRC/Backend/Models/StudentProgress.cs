using Postgrest.Attributes;
using Postgrest.Models;

namespace WpfMaster.Api.Models
{
    [Table("studentprogress")]
    public class StudentProgress : BaseModel
    {
        [PrimaryKey("id", false)]
        public int Id { get; set; }

        [Column("user_id")]
        public int UserId { get; set; }

        [Column("lesson_id")]
        public int LessonId { get; set; }

        [Column("status")]
        public string Status { get; set; } = null!; // InProgress, Completed

        [Column("start_time")]
        public DateTime StartTime { get; set; }

        [Column("last_updated")]
        public DateTime LastUpdated { get; set; }

        [Column("ut_attempts")]
        public int UtAttempts { get; set; }
    }
}
