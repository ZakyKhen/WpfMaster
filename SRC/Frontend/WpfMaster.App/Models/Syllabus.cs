using System.Collections.Generic;

namespace WpfMaster.App.Models
{
    public class Chapter
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int SortOrder { get; set; }
        public List<Lesson> Lessons { get; set; } = new List<Lesson>();
    }

    public class Lesson
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int ChapterId { get; set; }
        public int SortOrder { get; set; }
        public string Description { get; set; } = string.Empty;
        public string ContentPath { get; set; } = string.Empty; // Local path or URL
    }

    public class GlossaryItem
    {
        public string Term        { get; set; } = string.Empty;
        public string Definition  { get; set; } = string.Empty; // קצר — לTooltip
        public string Extended    { get; set; } = string.Empty; // מורחב — לפאנל
        public string CodeExample { get; set; } = string.Empty; // XAML/C# לדוגמה
        public string LessonPath  { get; set; } = string.Empty; // "lessons/Unit2/lesson2_1.html"
        public string LessonTitle { get; set; } = string.Empty; // "2.1 Grid Panel"
        public int    LessonId    { get; set; }                  // לחיפוש ב-Chapters
        public string UnitTag     { get; set; } = string.Empty; // "Unit 1", "Unit 2" וכו'
    }
}
