namespace WpfMaster.App.Models
{
    public class ClassDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? ClassCode { get; set; }
        public int? TeacherId { get; set; }
    }
}
