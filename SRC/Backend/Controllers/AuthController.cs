using Microsoft.AspNetCore.Mvc;
using WpfMaster.Api.Models;
using BCrypt.Net;

namespace WpfMaster.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly Supabase.Client _supabaseClient;
        private readonly IConfiguration _configuration;

        public AuthController(Supabase.Client supabaseClient, IConfiguration configuration)
        {
            _supabaseClient = supabaseClient;
            _configuration = configuration;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            try
            {
                // 1. Fetch user by username
                var result = await _supabaseClient
                    .From<User>()
                    .Where(x => x.Username == request.Username)
                    .Single();

                if (result == null)
                {
                    return Unauthorized(new AuthResponse { Success = false, Message = "משתמש לא קיים" });
                }

                // 2. Verify password (BCrypt)
                // Note: For the initial admin seed, we support plain text if needed, 
                // but strictly we should use BCrypt.
                bool isValid = false;
                try 
                {
                    isValid = result.PasswordHash != null && BCrypt.Net.BCrypt.Verify(request.Password, result.PasswordHash);
                }
                catch 
                {
                    // Fallback for initial plain text seed (zaky)
                    if (result.PasswordHash != null && request.Password == result.PasswordHash) isValid = true;
                }

                if (!isValid)
                {
                    return Unauthorized(new AuthResponse { Success = false, Message = "סיסמה שגויה" });
                }

                // Remove password hash before returning
                result.PasswordHash = null;

                return Ok(new AuthResponse 
                { 
                    Success = true, 
                    Message = "התחברות הצליחה", 
                    User = result 
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new AuthResponse { Success = false, Message = ex.Message });
            }
        }
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            try
            {
                var existing = await _supabaseClient
                    .From<User>()
                    .Where(x => x.Username == request.Username)
                    .Get();

                if (existing.Models.Any())
                {
                    return BadRequest(new AuthResponse { Success = false, Message = "שם המשתמש כבר תפוס" });
                }

                int? classId = request.ClassId;
                if (!classId.HasValue && !string.IsNullOrWhiteSpace(request.ClassCode))
                {
                    try
                    {
                        var classRow = await _supabaseClient.From<Class>()
                            .Where(x => x.ClassCode == request.ClassCode!.Trim())
                            .Single();
                        if (classRow != null) classId = classRow.Id;
                    }
                    catch { /* ClassCode not found - classId stays null */ }
                }

                var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);
                var newUser = new User
                {
                    Username = request.Username,
                    PasswordHash = passwordHash,
                    Email = request.Email,
                    RoleId = request.RoleId,
                    ClassId = classId,
                    Provider = "Local",
                    CreatedAt = DateTime.UtcNow
                };

                var response = await _supabaseClient.From<User>().Insert(newUser);
                var createdUser = response.Models.FirstOrDefault();

                if (createdUser != null) createdUser.PasswordHash = null;

                return Ok(new AuthResponse
                {
                    Success = true,
                    Message = "הרשמה הצליחה",
                    User = createdUser
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new AuthResponse { Success = false, Message = ex.Message });
            }
        }
        [HttpGet("external-login-url")]
        public IActionResult GetExternalLoginUrl([FromQuery] string provider)
        {
            try
            {
                var supabaseUrl = _configuration["Supabase:Url"] ?? "";
                var baseUrl = (_configuration["AppBaseUrl"] ?? "").TrimEnd('/');
                if (string.IsNullOrEmpty(baseUrl)) baseUrl = "http://localhost:5261";
                var redirectUrl = $"{baseUrl}/api/auth/callback";
                
                var authUrl = $"{supabaseUrl}/auth/v1/authorize?provider={provider.ToLower()}&redirect_to={Uri.EscapeDataString(redirectUrl)}";
                
                return Ok(new { url = authUrl }); // lowercase 'url' to be safe
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = ex.Message });
            }
        }

        [HttpGet("callback")]
        public IActionResult Callback()
        {
            return Content("<html><body><h2>Authentication Successful</h2><p>You can close this window now.</p></body></html>", "text/html");
        }

        /// <summary>Callback אחרי כניסה חיצונית — מקבל accessToken או נתוני משתמש, ויוצר/מחזיר משתמש.</summary>
        [HttpPost("external-callback")]
        public async Task<IActionResult> ExternalCallback([FromBody] ExternalCallbackRequest req)
        {
            try
            {
                string? providerId = req.ProviderId;
                string? email = req.Email;
                if (!string.IsNullOrEmpty(req.AccessToken))
                {
                    var (sub, em) = DecodeJwtPayload(req.AccessToken);
                    providerId ??= sub;
                    email ??= em;
                }
                if (string.IsNullOrWhiteSpace(email) && string.IsNullOrWhiteSpace(providerId))
                    return BadRequest(new AuthResponse { Success = false, Message = "חסרים פרטים" });

                var username = req.Username ?? email?.Split('@')[0] ?? "user_" + providerId;
                var provider = req.Provider ?? "Google";

                var existing = await _supabaseClient
                    .From<User>()
                    .Where(x => x.Provider == provider && x.ProviderId == providerId)
                    .Get();

                User user;
                if (existing.Models.Any())
                {
                    user = existing.Models.First();
                }
                else
                {
                    var byEmail = await _supabaseClient.From<User>().Where(x => x.Email == email).Get();
                    if (byEmail.Models.Any())
                    {
                        user = byEmail.Models.First();
                        user.Provider = provider;
                        user.ProviderId = providerId;
                        if (string.IsNullOrEmpty(user.Username)) user.Username = username;
                        await _supabaseClient.From<User>().Update(user);
                    }
                    else
                    {
                        user = new User
                        {
                            Username = username,
                            Email = email ?? "",
                            Provider = provider,
                            ProviderId = providerId,
                            RoleId = 3,
                            CreatedAt = DateTime.UtcNow
                        };
                        var inserted = await _supabaseClient.From<User>().Insert(user);
                        user = inserted.Models.First();
                    }
                }
                user.PasswordHash = null;
                return Ok(new AuthResponse { Success = true, Message = "התחברת בהצלחה", User = user });
            }
            catch (Exception ex) { return StatusCode(500, new AuthResponse { Success = false, Message = ex.Message }); }
        }

        private static (string? sub, string? email) DecodeJwtPayload(string token)
        {
            try
            {
                var parts = token.Split('.');
                if (parts.Length < 2) return (null, null);
                var payload = parts[1].Replace('-', '+').Replace('_', '/');
                switch (payload.Length % 4) { case 2: payload += "=="; break; case 3: payload += "="; break; }
                var bytes = Convert.FromBase64String(payload);
                var json = System.Text.Encoding.UTF8.GetString(bytes);
                using var doc = System.Text.Json.JsonDocument.Parse(json);
                var root = doc.RootElement;
                var sub = root.TryGetProperty("sub", out var s) ? s.GetString() : null;
                var email = root.TryGetProperty("email", out var e) ? e.GetString() : null;
                return (sub, email);
            }
            catch { return (null, null); }
        }

        /// <summary>Creates or resets admin user (admin/admin123) in Supabase.</summary>
        [HttpGet("seed-admin")]
        public async Task<IActionResult> SeedAdmin()
        {
            try
            {
                const string adminUsername = "admin";
                const string adminPassword = "admin123";
                var passwordHash = BCrypt.Net.BCrypt.HashPassword(adminPassword);

                var existing = await _supabaseClient
                    .From<User>()
                    .Where(x => x.Username == adminUsername)
                    .Get();

                if (existing.Models.Any())
                {
                    var adminUser = existing.Models.First();
                    adminUser.PasswordHash = passwordHash;
                    adminUser.Email = "admin@wpfmaster.local";
                    adminUser.RoleId = 1;
                    await _supabaseClient.From<User>().Update(adminUser);
                    return Ok(new { success = true, message = "Admin password reset to admin123" });
                }

                var newAdmin = new User
                {
                    Username = adminUsername,
                    PasswordHash = passwordHash,
                    Email = "admin@wpfmaster.local",
                    RoleId = 1, // Admin
                    Provider = "Local",
                    CreatedAt = DateTime.UtcNow
                };
                await _supabaseClient.From<User>().Insert(newAdmin);
                return Ok(new { success = true, message = "Admin user created (admin/admin123)" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }
    }
}
