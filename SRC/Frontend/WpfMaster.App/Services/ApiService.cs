using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Reflection;
using System.Text.Json;
using System.Threading.Tasks;
using WpfMaster.App.Models;

namespace WpfMaster.App.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;
        private static readonly string BaseUrl = LoadBaseUrl();

        private static string LoadBaseUrl()
        {
            try
            {
                var dir = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
                var path = Path.Combine(dir ?? "", "appsettings.json");
                if (File.Exists(path))
                {
                    var json = File.ReadAllText(path);
                    using var doc = JsonDocument.Parse(json);
                    if (doc.RootElement.TryGetProperty("ApiBaseUrl", out var url))
                    {
                        var val = url.GetString();
                        if (!string.IsNullOrWhiteSpace(val)) return val!.TrimEnd('/') + "/";
                    }
                }
            }
            catch { /* ignore */ }
            return "http://localhost:5261/api/";
        }

        /// <summary>הודעה למשתמש כשהשרת לא זמין.</summary>
        public const string ServerUnavailableMessage = "לא ניתן להתחבר לשרת. ודא שהשרת פועל: הרץ run-server.bat מתיקיית SRC.";

        /// <summary>Set before calling admin endpoints so backend can verify role.</summary>
        public int? CurrentUserId { get; set; }

        public ApiService()
        {
            _httpClient = new HttpClient();
        }

        /// <summary>בודק אם השרת זמין (GET /api/health).</summary>
        public async Task<bool> IsServerAvailableAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync(BaseUrl + "health");
                return response.IsSuccessStatusCode;
            }
            catch { return false; }
        }

        private HttpRequestMessage CreateAdminRequest(HttpMethod method, string path, HttpContent? content = null)
        {
            var req = new HttpRequestMessage(method, BaseUrl + path.TrimStart('/'));
            if (CurrentUserId.HasValue)
                req.Headers.Add("X-User-Id", CurrentUserId.Value.ToString());
            if (content != null) req.Content = content;
            return req;
        }

        public async Task<bool> SeedAdminAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{BaseUrl}auth/seed-admin");
                if (!response.IsSuccessStatusCode) return false;
                var json = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(json);
                return doc.RootElement.TryGetProperty("success", out var s) && s.GetBoolean();
            }
            catch { return false; }
        }

        public async Task<List<AdminUserDto>?> GetUsersAsync()
        {
            try
            {
                var req = CreateAdminRequest(HttpMethod.Get, "admin/users");
                var response = await _httpClient.SendAsync(req);
                if (!response.IsSuccessStatusCode) return null;
                return await response.Content.ReadFromJsonAsync<List<AdminUserDto>>();
            }
            catch { return null; }
        }

        /// <summary>מחזיר (משתמש שנוצר, או null + הודעת שגיאה)</summary>
        public async Task<(AdminUserDto? User, string? Error)> AddUserAsync(string username, string email, string password, string role = "User", int? classId = null)
        {
            try
            {
                var req = CreateAdminRequest(HttpMethod.Post, "admin/users",
                    JsonContent.Create(new { username, email, password, role, classId }));
                var response = await _httpClient.SendAsync(req);
                var body = await response.Content.ReadAsStringAsync();
                if (response.IsSuccessStatusCode)
                    return (JsonSerializer.Deserialize<AdminUserDto>(body), null);
                string? err = null;
                try { using var d = JsonDocument.Parse(body); if (d.RootElement.TryGetProperty("message", out var m)) err = m.GetString(); } catch { }
                return (null, err ?? $"{(int)response.StatusCode}");
            }
            catch (Exception ex) { return (null, ex.Message); }
        }

        public async Task<AdminUserDto?> UpdateUserAsync(int id, string? username, string? email, string? password, string? role, int? classId = null)
        {
            try
            {
                var body = new { username, email, password, role, classId };
                var req = CreateAdminRequest(HttpMethod.Put, $"admin/users/{id}", JsonContent.Create(body));
                var response = await _httpClient.SendAsync(req);
                if (!response.IsSuccessStatusCode) return null;
                return await response.Content.ReadFromJsonAsync<AdminUserDto>();
            }
            catch { return null; }
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            try
            {
                var req = CreateAdminRequest(HttpMethod.Delete, $"admin/users/{id}");
                var response = await _httpClient.SendAsync(req);
                return response.IsSuccessStatusCode;
            }
            catch { return false; }
        }

        public async Task<AuthResponse?> LoginAsync(string username, string password)
        {
            var response = await _httpClient.PostAsJsonAsync($"{BaseUrl}auth/login", new { username, password });
            return await response.Content.ReadFromJsonAsync<AuthResponse>();
        }

        public async Task<AuthResponse?> RegisterAsync(string username, string password, string email, int? classId = null, string? classCode = null)
        {
            var body = new { username, password, email, roleId = 3, classId, classCode };
            var response = await _httpClient.PostAsJsonAsync($"{BaseUrl}auth/register", body);
            return await response.Content.ReadFromJsonAsync<AuthResponse>();
        }

        public async Task<AuthResponse?> ExternalCallbackAsync(string? email, string? username, string provider, string providerId)
        {
            try
            {
                var body = new { email, username, provider, providerId };
                var response = await _httpClient.PostAsJsonAsync($"{BaseUrl}auth/external-callback", body);
                return await response.Content.ReadFromJsonAsync<AuthResponse>();
            }
            catch { return null; }
        }

        public async Task<AuthResponse?> ExternalCallbackWithTokenAsync(string accessToken)
        {
            try
            {
                var body = new { accessToken };
                var response = await _httpClient.PostAsJsonAsync($"{BaseUrl}auth/external-callback", body);
                return await response.Content.ReadFromJsonAsync<AuthResponse>();
            }
            catch { return null; }
        }

        public async Task<List<Chapter>> GetSyllabusAsync()
        {
            try
            {
                var resp = await _httpClient.GetFromJsonAsync<SyllabusResponse>($"{BaseUrl}learning/syllabus");
                if (resp?.Chapters == null || resp.Chapters.Count == 0) return new List<Chapter>();
                var lessons = resp.Lessons ?? new List<SyllabusLessonDto>();
                var result = new List<Chapter>();
                foreach (var c in resp.Chapters.OrderBy(x => x.SortOrder))
                {
                    var ch = new Chapter
                    {
                        Id = c.Id,
                        Name = c.ChapterName ?? c.Name ?? "",
                        SortOrder = c.SortOrder,
                        Lessons = lessons.Where(l => l.ChapterId == c.Id).OrderBy(l => l.SortOrder)
                            .Select(l => new Lesson { Id = l.Id, Title = l.Title ?? "", ChapterId = l.ChapterId, SortOrder = l.SortOrder, Description = l.Description ?? "", ContentPath = l.ContentPath ?? "" }).ToList()
                    };
                    result.Add(ch);
                }
                return result.OrderBy(c => c.SortOrder).ToList();
            }
            catch { return new List<Chapter>(); }
        }

        /// <summary>שולח עדכון התקדמות לשרת. מחזיר true בהצלחה.</summary>
        public async Task<bool> UpdateProgressAsync(int userId, int lessonId, string status = "Completed")
        {
            try
            {
                var body = new { userId, lessonId, status };
                var response = await _httpClient.PostAsJsonAsync($"{BaseUrl}learning/progress", body);
                return response.IsSuccessStatusCode;
            }
            catch { return false; }
        }

        public async Task<List<ClassDto>?> GetTeacherClassesAsync()
        {
            try
            {
                var req = CreateAdminRequest(HttpMethod.Get, "teacher/classes");
                var response = await _httpClient.SendAsync(req);
                if (!response.IsSuccessStatusCode) return null;
                return await response.Content.ReadFromJsonAsync<List<ClassDto>>();
            }
            catch { return null; }
        }

        public async Task<ClassProgressResponse?> GetClassProgressAsync(int classId)
        {
            try
            {
                var req = CreateAdminRequest(HttpMethod.Get, $"teacher/progress/class/{classId}");
                var response = await _httpClient.SendAsync(req);
                if (!response.IsSuccessStatusCode) return null;
                return await response.Content.ReadFromJsonAsync<ClassProgressResponse>();
            }
            catch { return null; }
        }

        public async Task<List<ClassDto>?> GetAdminClassesAsync()
        {
            try
            {
                var req = CreateAdminRequest(HttpMethod.Get, "admin/classes");
                var response = await _httpClient.SendAsync(req);
                if (!response.IsSuccessStatusCode) return null;
                return await response.Content.ReadFromJsonAsync<List<ClassDto>>();
            }
            catch { return null; }
        }

        /// <summary>מחזיר (הצלחה, הודעת שגיאה אם נכשל)</summary>
        public async Task<(bool Success, string? Error)> SeedClassesAsync()
        {
            try
            {
                if (!CurrentUserId.HasValue)
                    return (false, "לא מחובר. התחבר כאדמין.");
                var req = CreateAdminRequest(HttpMethod.Get, "admin/seed-classes");
                var response = await _httpClient.SendAsync(req);
                var json = await response.Content.ReadAsStringAsync();
                if (response.IsSuccessStatusCode)
                {
                    using var doc = JsonDocument.Parse(json);
                    if (doc.RootElement.TryGetProperty("success", out var s) && s.GetBoolean())
                        return (true, null);
                }
                string err = response.StatusCode switch
                {
                    System.Net.HttpStatusCode.Unauthorized => "התחבר מחדש כאדמין.",
                    System.Net.HttpStatusCode.Forbidden => "נדרשת הרשאת אדמין. התחבר כאדמין.",
                    System.Net.HttpStatusCode.NotFound => "השרת לא זמין. הרץ את ה-Backend (פורט 5261).",
                    _ => TryGetMessage(json) ?? $"שגיאה {(int)response.StatusCode}. ודא שטבלת classes קיימת (הרץ 001_classes.sql ב-Supabase)."
                };
                return (false, err);
            }
            catch (HttpRequestException) { return (false, "השרת לא זמין. הרץ run-server.bat או dotnet run בתיקיית Backend."); }
            catch (TaskCanceledException) { return (false, "הבקשה בוטלה. נסה שוב."); }
            catch (Exception ex) { return (false, ex.Message); }
        }

        private static string? TryGetMessage(string json)
        {
            try
            {
                using var doc = JsonDocument.Parse(json);
                if (doc.RootElement.TryGetProperty("message", out var m)) return m.GetString();
            }
            catch { }
            return null;
        }

        public async Task<bool> ResetStudentProgressAsync(int userId)
        {
            try
            {
                var req = CreateAdminRequest(HttpMethod.Post, $"teacher/reset-progress/{userId}");
                var response = await _httpClient.SendAsync(req);
                return response.IsSuccessStatusCode;
            }
            catch { return false; }
        }

        public async Task<string?> GetSocialLoginUrlAsync(string provider)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{BaseUrl}auth/external-login-url?provider={provider}");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    using var doc = JsonDocument.Parse(json);
                    if (doc.RootElement.TryGetProperty("url", out var urlElement))
                    {
                        return urlElement.GetString();
                    }
                }
            }
            catch (System.Exception)
            {
                // In production, log error
            }
            return null;
        }
    }

    public class AuthResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public User? User { get; set; }
    }

    internal class SyllabusResponse
    {
        public List<SyllabusChapterDto> Chapters { get; set; } = new();
        public List<SyllabusLessonDto> Lessons { get; set; } = new();
    }

    internal class SyllabusChapterDto
    {
        public int Id { get; set; }
        public string? ChapterName { get; set; }
        public string? Name { get; set; }
        public int SortOrder { get; set; }
    }

    internal class SyllabusLessonDto
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public int ChapterId { get; set; }
        public int SortOrder { get; set; }
        public string? Description { get; set; }
        public string? ContentPath { get; set; }
    }
}
