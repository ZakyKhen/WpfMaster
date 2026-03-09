using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using WpfMaster.Api.Models;
using BCrypt.Net;

namespace WpfMaster.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AdminController : ControllerBase
    {
        private readonly Supabase.Client _supabaseClient;
        private readonly IConfiguration _configuration;
        private readonly IHttpClientFactory _httpClientFactory;

        public AdminController(Supabase.Client supabaseClient, IConfiguration configuration, IHttpClientFactory httpClientFactory)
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

            var result = await _supabaseClient
                .From<User>()
                .Where(x => x.Id == userId)
                .Single();
            return result;
        }

        private bool IsAdmin(User? user) => user != null && user.RoleId == 1;

        [HttpGet("users")]
        public async Task<IActionResult> GetUsers()
        {
            var caller = await GetCallerUserAsync();
            if (!IsAdmin(caller))
                return StatusCode(403, new { message = "Admin role required" });

            try
            {
                var result = await _supabaseClient.From<User>().Get();
                var classes = await _supabaseClient.From<Class>().Get();
                var classLookup = classes.Models.ToDictionary(c => c.Id, c => c.Name);

                var users = result.Models.Select(u => new AdminUserDto
                {
                    Id = u.Id,
                    Username = u.Username,
                    Email = u.Email ?? string.Empty,
                    RoleId = u.RoleId,
                    Role = u.RoleId switch { 1 => "Admin", 2 => "Teacher", 3 => "User", _ => "Guest" },
                    ClassId = u.ClassId,
                    ClassName = u.ClassId.HasValue && classLookup.TryGetValue(u.ClassId.Value, out var cn) ? cn : null,
                    CreatedAt = u.CreatedAt
                }).ToList();

                return Ok(users);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpPost("users")]
        public async Task<IActionResult> AddUser([FromBody] AdminAddUserRequest request)
        {
            var caller = await GetCallerUserAsync();
            if (!IsAdmin(caller))
                return StatusCode(403, new { message = "Admin role required" });

            try
            {
                var existing = await _supabaseClient
                    .From<User>()
                    .Where(x => x.Username == request.Username)
                    .Get();
                if (existing.Models.Any())
                    return BadRequest(new { message = "שם המשתמש כבר תפוס" });

                var roleId = request.Role?.ToLowerInvariant() switch
                {
                    "admin" => 1,
                    "teacher" => 2,
                    "user" => 3,
                    _ => 3
                };

                var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password ?? string.Empty);
                var newUser = new User
                {
                    Username = request.Username,
                    PasswordHash = passwordHash,
                    Email = request.Email ?? string.Empty,
                    RoleId = roleId,
                    ClassId = roleId == 3 ? request.ClassId : null,
                    Provider = "Local",
                    CreatedAt = DateTime.UtcNow
                };

                var response = await _supabaseClient.From<User>().Insert(newUser);
                var created = response.Models.FirstOrDefault();
                if (created == null) return StatusCode(500, new { message = "Failed to create user" });

                created.PasswordHash = null;
                string? className = null;
                if (created.ClassId.HasValue)
                {
                    try
                    {
                        var cls = await _supabaseClient.From<Class>().Where(x => x.Id == created.ClassId).Single();
                        className = cls?.Name;
                    }
                    catch { }
                }
                return Ok(new AdminUserDto
                {
                    Id = created.Id,
                    Username = created.Username,
                    Email = created.Email ?? string.Empty,
                    RoleId = created.RoleId,
                    Role = created.RoleId switch { 1 => "Admin", 2 => "Teacher", 3 => "User", _ => "Guest" },
                    ClassId = created.ClassId,
                    ClassName = className,
                    CreatedAt = created.CreatedAt
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpPut("users/{id}")]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] AdminUpdateUserRequest request)
        {
            var caller = await GetCallerUserAsync();
            if (!IsAdmin(caller))
                return StatusCode(403, new { message = "Admin role required" });

            try
            {
                var result = await _supabaseClient
                    .From<User>()
                    .Where(x => x.Id == id)
                    .Single();

                if (result == null) return NotFound();

                result.Username = request.Username ?? result.Username;
                result.Email = request.Email ?? result.Email;

                if (!string.IsNullOrEmpty(request.Password))
                    result.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

                if (!string.IsNullOrEmpty(request.Role))
                {
                    result.RoleId = request.Role.ToLowerInvariant() switch
                    {
                        "admin" => 1,
                        "teacher" => 2,
                        "user" => 3,
                        _ => 3
                    };
                    if (result.RoleId != 3) result.ClassId = null;
                }
                if (result.RoleId == 3)
                    result.ClassId = request.ClassId;

                await _supabaseClient.From<User>().Update(result);

                result.PasswordHash = null;
                string? className = null;
                if (result.ClassId.HasValue)
                {
                    try
                    {
                        var cls = await _supabaseClient.From<Class>().Where(x => x.Id == result.ClassId).Single();
                        className = cls?.Name;
                    }
                    catch { }
                }
                return Ok(new AdminUserDto
                {
                    Id = result.Id,
                    Username = result.Username,
                    Email = result.Email ?? string.Empty,
                    RoleId = result.RoleId,
                    Role = result.RoleId switch { 1 => "Admin", 2 => "Teacher", 3 => "User", _ => "Guest" },
                    ClassId = result.ClassId,
                    ClassName = className,
                    CreatedAt = result.CreatedAt
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        /// <summary>כל הכיתות (אדמין)</summary>
        [HttpGet("classes")]
        public async Task<IActionResult> GetClasses()
        {
            var caller = await GetCallerUserAsync();
            if (!IsAdmin(caller)) return StatusCode(403, new { message = "Admin required" });
            try
            {
                var result = await _supabaseClient.From<Class>().Order(x => x.Name, Postgrest.Constants.Ordering.Ascending).Get();
                return Ok(result.Models.Select(c => new ClassDto { Id = c.Id, Name = c.Name, ClassCode = c.ClassCode, TeacherId = c.TeacherId }));
            }
            catch (Exception ex) when (ex.Message.Contains("PGRST204") || ex.Message.Contains("created_at"))
            {
                var list = await GetClassesViaRestAsync();
                return Ok(list);
            }
            catch (Exception ex) { return StatusCode(500, new { message = ex.Message }); }
        }

        private async Task<List<ClassDto>> GetClassesViaRestAsync()
        {
            var url = (_configuration["Supabase:Url"] ?? "").TrimEnd('/');
            var key = _configuration["Supabase:AnonKey"] ?? "";
            if (string.IsNullOrEmpty(url) || string.IsNullOrEmpty(key)) return new List<ClassDto>();
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Add("apikey", key);
            client.DefaultRequestHeaders.Add("Authorization", "Bearer " + key);
            var resp = await client.GetAsync($"{url}/rest/v1/classes?select=id,name,class_code,teacher_id&order=name.asc");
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

        /// <summary>יצירת כיתות (seed) — לוקח פרמטר count</summary>
        [HttpGet("seed-classes")]
        public async Task<IActionResult> SeedClasses([FromQuery] int count = 3)
        {
            var caller = await GetCallerUserAsync();
            if (!IsAdmin(caller)) return StatusCode(403, new { message = "Admin required" });
            try
            {
                var names = new[] { "כיתה א׳", "כיתה ב׳", "כיתה ג׳" };
                for (int i = 0; i < Math.Min(count, names.Length); i++)
                {
                    var code = $"CLASS{100 + i}";
                    try
                    {
                        var existing = await _supabaseClient.From<Class>().Where(x => x.ClassCode == code).Get();
                        if (!existing.Models.Any())
                        {
                            await _supabaseClient.From<Class>().Insert(new Class
                            {
                                Name = names[i],
                                ClassCode = code,
                                TeacherId = caller!.Id,
                                CreatedAt = DateTime.UtcNow
                            });
                        }
                    }
                    catch (Exception ex) when (ex.Message.Contains("PGRST204") || ex.Message.Contains("class_code") || ex.Message.Contains("created_at") || ex.Message.Contains("42703"))
                    {
                        await SeedClassesViaRestAsync(names[i], code, caller!.Id);
                    }
                }
                return Ok(new { success = true, message = "כיתות נוספו" });
            }
            catch (Exception ex) { return StatusCode(500, new { message = ex.Message }); }
        }

        private async Task SeedClassesViaRestAsync(string name, string code, int teacherId)
        {
            var url = (_configuration["Supabase:Url"] ?? "").TrimEnd('/');
            var key = _configuration["Supabase:AnonKey"] ?? "";
            if (string.IsNullOrEmpty(url) || string.IsNullOrEmpty(key)) throw new InvalidOperationException("Supabase not configured");
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Add("apikey", key);
            client.DefaultRequestHeaders.Add("Authorization", "Bearer " + key);
            var checkResp = await client.GetAsync($"{url}/rest/v1/classes?class_code=eq.{Uri.EscapeDataString(code)}&select=id");
            if (checkResp.IsSuccessStatusCode)
            {
                var json = await checkResp.Content.ReadAsStringAsync();
                if (!string.IsNullOrEmpty(json))
                {
                    using var doc = JsonDocument.Parse(json);
                    if (doc.RootElement.GetArrayLength() > 0) return;
                }
            }
            client.DefaultRequestHeaders.Add("Prefer", "return=minimal");
            var body = new Dictionary<string, object> { { "name", name }, { "class_code", code }, { "teacher_id", teacherId } };
            var content = new StringContent(JsonSerializer.Serialize(body), System.Text.Encoding.UTF8, "application/json");
            var resp = await client.PostAsync($"{url}/rest/v1/classes", content);
            if (!resp.IsSuccessStatusCode)
            {
                var errBody = await resp.Content.ReadAsStringAsync();
                throw new InvalidOperationException($"Supabase REST error {(int)resp.StatusCode}: {errBody}");
            }
        }

        [HttpDelete("users/{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var caller = await GetCallerUserAsync();
            if (!IsAdmin(caller))
                return StatusCode(403, new { message = "Admin role required" });

            try
            {
                await _supabaseClient
                    .From<User>()
                    .Where(x => x.Id == id)
                    .Delete();
                return Ok(new { success = true });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
    }

    public class AdminUserDto
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int RoleId { get; set; }
        public string Role { get; set; } = string.Empty;
        public int? ClassId { get; set; }
        public string? ClassName { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class AdminAddUserRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Password { get; set; }
        public string? Role { get; set; }
        public int? ClassId { get; set; }
    }

    public class AdminUpdateUserRequest
    {
        public string? Username { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }
        public string? Role { get; set; }
        public int? ClassId { get; set; }
    }
}
