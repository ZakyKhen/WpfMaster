using System.Collections.ObjectModel;

namespace WpfMaster.Demo.Models
{
    public class Chapter
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int SortOrder { get; set; }
        public ObservableCollection<SyllabusLesson> Lessons { get; } = new();
    }
}
