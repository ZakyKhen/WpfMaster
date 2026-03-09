namespace WpfMaster.App.Models
{
    public class StudentProgressDto
    {
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int TotalPercent { get; set; }
        public int CompletedCount { get; set; }
        public int TotalLessons { get; set; }
        public DateTime? LastActivity { get; set; }
    }

    public class ClassProgressResponse
    {
        public List<StudentProgressDto> Students { get; set; } = new();
        public string ClassName { get; set; } = string.Empty;
    }
}
