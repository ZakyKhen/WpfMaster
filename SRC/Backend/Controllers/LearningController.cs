using Microsoft.AspNetCore.Mvc;
using WpfMaster.Api.Models;

namespace WpfMaster.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LearningController : ControllerBase
    {
        private readonly Supabase.Client _supabaseClient;

        public LearningController(Supabase.Client supabaseClient)
        {
            _supabaseClient = supabaseClient;
        }

        [HttpGet("syllabus")]
        public async Task<IActionResult> GetSyllabus()
        {
            try
            {
                var chapters = await _supabaseClient.From<Chapter>().Order(x => x.SortOrder, Postgrest.Constants.Ordering.Ascending).Get();
                var lessons = await _supabaseClient.From<Lesson>().Order(x => x.SortOrder, Postgrest.Constants.Ordering.Ascending).Get();

                return Ok(new
                {
                    Chapters = chapters.Models,
                    Lessons = lessons.Models
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost("progress")]
        public async Task<IActionResult> UpdateProgress([FromBody] StudentProgress progress)
        {
            try
            {
                progress.LastUpdated = DateTime.UtcNow;
                
                // Try to find existing progress
                var existing = await _supabaseClient
                    .From<StudentProgress>()
                    .Where(x => x.UserId == progress.UserId && x.LessonId == progress.LessonId)
                    .Get();

                if (existing.Models.Any())
                {
                    progress.Id = existing.Models.First().Id;
                    await _supabaseClient.From<StudentProgress>().Update(progress);
                }
                else
                {
                    progress.StartTime = DateTime.UtcNow;
                    await _supabaseClient.From<StudentProgress>().Insert(progress);
                }

                return Ok(new { Success = true, Message = "התקדמות עודכנה" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        [HttpGet("seed-unit1")]
        public async Task<IActionResult> SeedUnit1()
        {
            try
            {
                // 1. Create Chapter
                var chapter = new Chapter { ChapterName = "מבוא ל-WPF", SortOrder = 1 };
                var chapterResponse = await _supabaseClient.From<Chapter>().Insert(chapter);
                var chapterId = chapterResponse.Models.First().Id;

                // 2. Create Lessons
                var lessons = new List<Lesson>
                {
                    new Lesson { Title = "1.1 מה זה WPF?", ChapterId = chapterId, SortOrder = 1, ContentPath = "lessons/Unit1/lesson1_1.html", Description = "הכרות עם עולם ה-WPF והיתרונות שלו." },
                    new Lesson { Title = "1.2 יסודות XAML", ChapterId = chapterId, SortOrder = 2, ContentPath = "lessons/Unit1/lesson1_2.html", Description = "לימוד שפת ה-XAML ומבנה התגיות." },
                    new Lesson { Title = "1.3 מאפיינים ואירועים", ChapterId = chapterId, SortOrder = 3, ContentPath = "lessons/Unit1/lesson1_3.html", Description = "שינוי מאפיינים וחיבור אירועים לקוד." }
                };

                await _supabaseClient.From<Lesson>().Insert(lessons);

                return Ok(new { Success = true, Message = "יחידה 1 הוטמעה בהצלחה!" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        [HttpGet("seed-unit2")]
        public async Task<IActionResult> SeedUnit2()
        {
            try
            {
                // 1. Create Chapter
                var chapter = new Chapter { ChapterName = "עיצוב ופריסת ממשק (Layout)", SortOrder = 2 };
                var chapterResponse = await _supabaseClient.From<Chapter>().Insert(chapter);
                var chapterId = chapterResponse.Models.First().Id;

                // 2. Create Lessons
                var lessons = new List<Lesson>
                {
                    new Lesson { Title = "2.1 ה-Grid האימתני", ChapterId = chapterId, SortOrder = 1, ContentPath = "lessons/Unit2/lesson2_1.html", Description = "שליטה מוחלטת בחלוקת המסך לשורות ועמודות." },
                    new Lesson { Title = "2.2 Stack & Wrap", ChapterId = chapterId, SortOrder = 2, ContentPath = "lessons/Unit2/lesson2_2.html", Description = "סידור רכיבים ברצף אנכי או אופקי." },
                    new Lesson { Title = "2.3 DockPanel", ChapterId = chapterId, SortOrder = 3, ContentPath = "lessons/Unit2/lesson2_3.html", Description = "בניית שלד אפליקציה תקני (תפריטים ופינות)." },
                    new Lesson { Title = "2.4 סימולטור לייאאוט חי", ChapterId = chapterId, SortOrder = 4, ContentPath = "simulators/layout_sandbox.html", Description = "התנסות מעשית בבניית דף ניהול." }
                };

                await _supabaseClient.From<Lesson>().Insert(lessons);

                return Ok(new { Success = true, Message = "יחידה 2 הוטמעה בהצלחה!" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
