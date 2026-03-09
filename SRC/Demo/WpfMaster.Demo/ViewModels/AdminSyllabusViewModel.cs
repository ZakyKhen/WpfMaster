using System.Collections.ObjectModel;
using WpfMaster.Demo.Models;

namespace WpfMaster.Demo.ViewModels
{

    public class AdminSyllabusViewModel : BaseViewModel
    {
        private Chapter? _selectedChapter;

        public ObservableCollection<Chapter> Chapters { get; } = new();
        public Chapter? SelectedChapter { get => _selectedChapter; set => SetProperty(ref _selectedChapter, value); }

        public AdminSyllabusViewModel()
        {
            LoadFallbackSyllabus();
        }

        private void LoadFallbackSyllabus()
        {
            Chapters.Clear();
            var u1 = new Chapter { Id = 1, Name = "יחידה 1: יסודות WPF", SortOrder = 1 };
            u1.Lessons.Add(new SyllabusLesson { Id = 101, Title = "1.1 מבוא", ContentPath = "lessons/Unit1/lesson1_1.html" });
            Chapters.Add(u1);
            var u2 = new Chapter { Id = 2, Name = "יחידה 2: Layout", SortOrder = 2 };
            u2.Lessons.Add(new SyllabusLesson { Id = 206, Title = "🎮 סימולטור Layout", ContentPath = "simulators/layout_sandbox.html" });
            Chapters.Add(u2);
            var u3 = new Chapter { Id = 3, Name = "יחידה 3: Styles & Resources", SortOrder = 3 };
            Chapters.Add(u3);
            var u4 = new Chapter { Id = 4, Name = "יחידה 4: Data Binding", SortOrder = 4 };
            Chapters.Add(u4);
            var u5 = new Chapter { Id = 5, Name = "יחידה 5: MVVM", SortOrder = 5 };
            Chapters.Add(u5);
            var u6 = new Chapter { Id = 6, Name = "יחידה 6: SQLite", SortOrder = 6 };
            Chapters.Add(u6);
            var u7 = new Chapter { Id = 7, Name = "יחידה 7: אבטחה", SortOrder = 7 };
            Chapters.Add(u7);
            var u8 = new Chapter { Id = 8, Name = "יחידה 8: הקמת פרויקט", SortOrder = 8 };
            Chapters.Add(u8);
            SelectedChapter = Chapters.Count > 0 ? Chapters[0] : null;
        }
    }
}
