using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Npgsql;

namespace WpfMaster.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MigrateController : ControllerBase
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public MigrateController(IConfiguration configuration, IHttpClientFactory httpClientFactory)
        {
            _configuration = configuration;
            _httpClientFactory = httpClientFactory;
        }

        /// <summary>מוסיף תפקיד Teacher (id=4) לטבלת roles — ללא צורך ב-DatabaseUrl</summary>
        [HttpGet("seed-teacher-role")]
        public async Task<IActionResult> SeedTeacherRole()
        {
            var url = (_configuration["Supabase:Url"] ?? "").TrimEnd('/');
            var key = _configuration["Supabase:AnonKey"] ?? "";
            if (string.IsNullOrEmpty(url) || string.IsNullOrEmpty(key))
                return BadRequest(new { message = "Supabase not configured" });
            try
            {
                var client = _httpClientFactory.CreateClient();
                client.DefaultRequestHeaders.Add("apikey", key);
                client.DefaultRequestHeaders.Add("Authorization", "Bearer " + key);
                client.DefaultRequestHeaders.Add("Prefer", "return=minimal");
                var body = new { id = 4, role_name = "Teacher" };
                var content = new StringContent(JsonSerializer.Serialize(body), System.Text.Encoding.UTF8, "application/json");
                var resp = await client.PostAsync($"{url}/rest/v1/roles", content);
                if (resp.IsSuccessStatusCode) return Ok(new { success = true, message = "Teacher role added" });
                if (resp.StatusCode == System.Net.HttpStatusCode.Conflict) return Ok(new { success = true, message = "Teacher role exists" });
                var err = await resp.Content.ReadAsStringAsync();
                return StatusCode((int)resp.StatusCode, new { success = false, message = err });
            }
            catch (Exception ex) { return StatusCode(500, new { success = false, message = ex.Message }); }
        }

        /// <summary>מריץ מיגרציה ליצירת טבלת classes. דורש Supabase:DatabaseUrl ב-appsettings.</summary>
        [HttpGet("run")]
        public async Task<IActionResult> Run()
        {
            var connStr = Environment.GetEnvironmentVariable("SUPABASE_DATABASE_URL")
                ?? _configuration["Supabase:DatabaseUrl"]
                ?? _configuration["ConnectionStrings:Supabase"];
            if (string.IsNullOrWhiteSpace(connStr))
                return BadRequest(new { message = "חסר Supabase:DatabaseUrl. הוסף מ-Dashboard > Settings > Database > Connection string (URI)." });

            try
            {
                await using var conn = new NpgsqlConnection(connStr);
                await conn.OpenAsync();

                var sql = @"
CREATE TABLE IF NOT EXISTS classes (
  id BIGSERIAL PRIMARY KEY,
  name TEXT NOT NULL,
  class_code TEXT UNIQUE,
  teacher_id INTEGER REFERENCES users(id),
  created_at TIMESTAMPTZ DEFAULT NOW()
);
DO $$
BEGIN
  IF EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name='classes' AND column_name='class_name')
     AND NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name='classes' AND column_name='name') THEN
    ALTER TABLE classes RENAME COLUMN class_name TO name;
  ELSIF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name='classes' AND column_name='name') THEN
    ALTER TABLE classes ADD COLUMN name TEXT;
  END IF;
  IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name='classes' AND column_name='class_code') THEN
    ALTER TABLE classes ADD COLUMN class_code TEXT UNIQUE;
  END IF;
  IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name='classes' AND column_name='teacher_id') THEN
    ALTER TABLE classes ADD COLUMN teacher_id INTEGER REFERENCES users(id);
  END IF;
END $$;
-- Add class_id to users if missing (for student-class association)
DO $$
BEGIN
  IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_schema='public' AND table_name='users' AND column_name='class_id') THEN
    ALTER TABLE users ADD COLUMN class_id INTEGER REFERENCES classes(id);
  END IF;
END $$;
INSERT INTO roles (id, role_name)
SELECT 4, 'Teacher'
WHERE NOT EXISTS (SELECT 1 FROM roles WHERE id = 4);
";
                await using var cmd = new NpgsqlCommand(sql, conn);
                await cmd.ExecuteNonQueryAsync();
                return Ok(new { success = true, message = "מיגרציה הושלמה" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }
    }
}
