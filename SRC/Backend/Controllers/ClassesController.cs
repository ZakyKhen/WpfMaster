using Microsoft.AspNetCore.Mvc;
using WpfMaster.Api.Models;

namespace WpfMaster.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClassesController : ControllerBase
    {
        private readonly Supabase.Client _supabaseClient;

        public ClassesController(Supabase.Client supabaseClient)
        {
            _supabaseClient = supabaseClient;
        }

        /// <summary>רשימת כל הכיתות (לבחירה בהרשמה / אדמין)</summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var result = await _supabaseClient.From<Class>().Order(x => x.Name, Postgrest.Constants.Ordering.Ascending).Get();
                var list = result.Models.Select(c => new ClassDto { Id = c.Id, Name = c.Name, ClassCode = c.ClassCode, TeacherId = c.TeacherId }).ToList();
                return Ok(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        /// <summary>כיתה לפי קוד (להרשמה עם ClassCode)</summary>
        [HttpGet("by-code/{code}")]
        public async Task<IActionResult> GetByCode(string code)
        {
            try
            {
                var result = await _supabaseClient
                    .From<Class>()
                    .Where(x => x.ClassCode == code)
                    .Single();
                if (result == null) return NotFound();
                return Ok(new ClassDto { Id = result.Id, Name = result.Name, ClassCode = result.ClassCode, TeacherId = result.TeacherId });
            }
            catch { return NotFound(); }
        }
    }
}
