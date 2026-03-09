namespace WpfMaster.Demo.Models
{
    public class SyllabusLesson
    {
        public int Id { get; set; }
        public int ChapterId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string ContentPath { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int SortOrder { get; set; }
    }
}
