using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using WpfMaster.Api.Models;

namespace WpfMaster.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TeacherController : ControllerBase
    {
        private readonly Supabase.Client _supabaseClient;
        private readonly IConfiguration _configuration;
        private readonly IHttpClientFactory _httpClientFactory;

        public TeacherController(Supabase.Client supabaseClient, IConfiguration configuration, IHttpClientFactory httpClientFactory)
        {
            _supabaseClient = supabaseClient;
            _configuration = configuration;
            _httpClientFactory = httpClientFactory;
        }

        private async Task<User?> GetCallerUserAsync()
        {
            if (!Request.Headers.TryGetValue("X-User-Id", out var headerValue) ||
                !int.TryParse(headerValue.FirstOrDefault(), out var userId))
                return null;
            try
            {
                return await _supabaseClient.From<User>().Where(x => x.Id == userId).Single();
            }
            catch { return null; }
        }

        private bool IsTeacher(User? u) => u != null && u.RoleId == 2;
        private bool IsAdmin(User? u) => u != null && u.RoleId == 1;

        /// <summary>כיתות של המורה / כל הכיתות לאדמין</summary>
        [HttpGet("classes")]
        public async Task<IActionResult> GetClasses()
        {
            var caller = await GetCallerUserAsync();
            if (caller == null) return Unauthorized();
            if (!IsTeacher(caller) && !IsAdmin(caller))
                return StatusCode(403, new { message = "Teacher or Admin required" });

            try
            {
                var query = _supabaseClient.From<Class>().Order(x => x.Name, Postgrest.Constants.Ordering.Ascending);
                if (IsTeacher(caller) && !IsAdmin(caller))
                    query = query.Where(x => x.TeacherId == caller!.Id);
                var result = await query.Get();
                var list = result.Models.Select(c => new ClassDto { Id = c.Id, Name = c.Name, ClassCode = c.ClassCode, TeacherId = c.TeacherId }).ToList();
                return Ok(list);
            }
            catch (Exception ex) when (ex.Message.Contains("PGRST204") || ex.Message.Contains("created_at"))
            {
                var list = await GetClassesViaRestAsync(IsTeacher(caller) && !IsAdmin(caller) ? caller!.Id : null);
                return Ok(list);
            }
            catch (Exception ex) { return StatusCode(500, new { message = ex.Message }); }
        }

        private async Task<List<ClassDto>> GetClassesViaRestAsync(int? teacherId = null)
        {
            var url = (_configuration["Supabase:Url"] ?? "").TrimEnd('/');
            var key = _configuration["Supabase:AnonKey"] ?? "";
            if (string.IsNullOrEmpty(url) || string.IsNullOrEmpty(key)) return new List<ClassDto>();
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Add("apikey", key);
            client.DefaultRequestHeaders.Add("Authorization", "Bearer " + key);
            var query = $"{url}/rest/v1/classes?select=id,name,class_code,teacher_id&order=name.asc";
            if (teacherId.HasValue) query += $"&teacher_id=eq.{teacherId}";
            var resp = await client.GetAsync(query);
            if (!resp.IsSuccessStatusCode) return new List<ClassDto>();
            var json = await resp.Content.ReadAsStringAsync();
            var list = new List<ClassDto>();
            try
            {
                using var doc = JsonDocument.Parse(json);
                foreach (var el in doc.RootElement.EnumerateArray())
                {
                    list.Add(new ClassDto
                    {
                        Id = el.TryGetProperty("id", out var id) ? id.GetInt32() : 0,
                        Name = el.TryGetProperty("name", out var n) ? n.GetString() ?? "" : el.TryGetProperty("class_name", out var cn) ? cn.GetString() ?? "" : "",
                        ClassCode = el.TryGetProperty("class_code", out var cc) ? cc.GetString() : null,
                        TeacherId = el.TryGetProperty("teacher_id", out var tid) ? tid.GetInt32() : (int?)null
                    });
                }
            }
            catch { }
            return list;
        }

        /// <summary>התקדמות כיתתית — רשימת תלמידים עם אחוזים</summary>
        [HttpGet("progress/class/{classId}")]
        public async Task<IActionResult> GetClassProgress(int classId)
        {
            var caller = await GetCallerUserAsync();
            if (caller == null) return Unauthorized();
            if (!IsTeacher(caller) && !IsAdmin(caller))
                return StatusCode(403, new { message = "Teacher or Admin required" });

            try
            {
                var cls = await _supabaseClient.From<Class>().Where(x => x.Id == classId).Single();
                if (cls == null) return NotFound();
                if (IsTeacher(caller) && !IsAdmin(caller) && cls.TeacherId != caller.Id)
                    return StatusCode(403, new { message = "Not your class" });

                var users = await _supabaseClient.From<User>()
                    .Where(x => x.ClassId == classId && x.RoleId == 3)
                    .Get();
                var progressAll = await _supabaseClient.From<StudentProgress>().Get();
                var lessons = await _supabaseClient.From<Lesson>().Get();
                var totalLessons = lessons.Models.Count;

                var students = new List<StudentProgressDto>();
                foreach (var u in users.Models)
                {
                    var completed = progressAll.Models.Count(p => p.UserId == u.Id && p.Status == "Completed");
                    var pct = totalLessons > 0 ? (int)Math.Round(100.0 * completed / totalLessons) : 0;
                    var lastProgress = progressAll.Models.Where(p => p.UserId == u.Id).OrderByDescending(p => p.LastUpdated).FirstOrDefault();
                    students.Add(new StudentProgressDto
                    {
                        UserId = u.Id,
                        Username = u.Username,
                        Email = u.Email ?? "",
                        TotalPercent = pct,
                        CompletedCount = completed,
                        TotalLessons = totalLessons,
                        LastActivity = lastProgress?.LastUpdated
                    });
                }

                return Ok(new { students, className = cls.Name });
            }
            catch (Exception ex) { return StatusCode(500, new { message = ex.Message }); }
        }

        /// <summary>התקדמות מפורטת של תלמיד</summary>
        [HttpGet("progress/student/{userId}")]
        public async Task<IActionResult> GetStudentProgress(int userId)
        {
            var caller = await GetCallerUserAsync();
            if (caller == null) return Unauthorized();
            if (!IsTeacher(caller) && !IsAdmin(caller))
                return StatusCode(403, new { message = "Teacher or Admin required" });

            try
            {
                var user = await _supabaseClient.From<User>().Where(x => x.Id == userId).Single();
                if (user == null) return NotFound();
                if (IsTeacher(caller) && !IsAdmin(caller) && user.ClassId.HasValue)
                {
                    var cls = await _supabaseClient.From<Class>().Where(x => x.Id == user.ClassId).Single();
                    if (cls == null || cls.TeacherId != caller.Id)
                        return StatusCode(403, new { message = "Not your student" });
                }

                var progress = await _supabaseClient.From<StudentProgress>()
                    .Where(x => x.UserId == userId)
                    .Order(x => x.LessonId, Postgrest.Constants.Ordering.Ascending)
                    .Get();
                var lessons = await _supabaseClient.From<Lesson>().Get();

                var items = progress.Models.Select(p => new
                {
                    p.LessonId,
                    p.Status,
                    p.LastUpdated,
                    p.UtAttempts,
                    Title = lessons.Models.FirstOrDefault(l => l.Id == p.LessonId)?.Title ?? ""
                }).ToList();

                return Ok(new { user = new { user.Id, user.Username, user.Email }, progress = items });
            }
            catch (Exception ex) { return StatusCode(500, new { message = ex.Message }); }
        }

        /// <summary>איפוס התקדמות לתלמיד (מורה/אדמין)</summary>
        [HttpPost("reset-progress/{userId}")]
        public async Task<IActionResult> ResetProgress(int userId)
        {
            var caller = await GetCallerUserAsync();
            if (caller == null) return Unauthorized();
            if (!IsTeacher(caller) && !IsAdmin(caller))
                return StatusCode(403, new { message = "Teacher or Admin required" });

            try
            {
                var user = await _supabaseClient.From<User>().Where(x => x.Id == userId).Single();
                if (user == null) return NotFound();
                if (IsTeacher(caller) && !IsAdmin(caller) && user.ClassId.HasValue)
                {
                    var cls = await _supabaseClient.From<Class>().Where(x => x.Id == user.ClassId).Single();
                    if (cls == null || cls.TeacherId != caller.Id)
                        return StatusCode(403, new { message = "Not your student" });
                }

                await _supabaseClient.From<StudentProgress>().Where(x => x.UserId == userId).Delete();
                return Ok(new { success = true, message = "התקדמות אופסה" });
            }
            catch (Exception ex) { return StatusCode(500, new { message = ex.Message }); }
        }
    }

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
}
