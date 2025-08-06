using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using Microsoft.EntityFrameworkCore;
using BackOffice.Data;
using BackOffice.Models;

namespace BackOffice.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoryController : ControllerBase
    {

        private readonly MyDbContext _context;

        public CategoryController(MyDbContext context) {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetCategory() {
            List<Category> categories = await _context.Categories
            .OrderByDescending(q => q.Created_At) // ← เรียงจากล่าสุด
            .ToListAsync();
            return Ok(categories);
        }

         // ✅ GET: api/Questions/5 ← ตัวที่ Vue ใช้เรียก axios.get(`.../Questions/${id}`)
        [HttpGet("{id}")]
        public async Task<ActionResult<Category>> GetCategory(int id)
        {
            var categories = await _context.Categories.FindAsync(id);

            if (categories == null)
            {
                return NotFound();
            }

             return Ok(categories);
        }

        // PUT: api/Questions/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCategory(int id, Category category)
        {
            if (id != category.Id)
            {
                return BadRequest();
            }

            // อัปเดตเวลาล่าสุด
            category.Updated_At  = DateTime.Now; // หรือใช้ DateTime.Now หากต้องการตาม local time

            _context.Entry(category).State = EntityState.Modified;

            try
            {

                bool isDuplicate = await _context.Categories.AnyAsync(c => c.Name == category.Name);
                if (isDuplicate)
                {
                    return Conflict(new { error = "ชื่อหมวดหมู่ซ้ำ ไม่สามารถบันทึกได้" });
                     //alert('ข้อมูลซ้ำ: ชื่อหมวดหมู่นี้มีอยู่แล้ว กรุณาใช้ชื่ออื่น')
                }

                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CategoryExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        [HttpPost]
        public async Task<IActionResult> CreateCategory([FromBody] CategoryDto dto)
        {

            if (dto == null || string.IsNullOrWhiteSpace(dto.Name))
                return BadRequest(new { error = "ข้อมูลไม่ถูกต้อง" });

            try
            {
                bool isDuplicate = await _context.Categories.AnyAsync(c => c.Name == dto.Name);
                if (isDuplicate)
                {
                    return Conflict(new { error = "ชื่อหมวดหมู่ซ้ำ ไม่สามารถบันทึกได้" });
                     //alert('ข้อมูลซ้ำ: ชื่อหมวดหมู่นี้มีอยู่แล้ว กรุณาใช้ชื่ออื่น')
                }

                    var category = new Category
                    {
                        Name = dto.Name,
                        Description = dto.Description ?? string.Empty,
                        Created_At = DateTime.Now,
                        Updated_At = null,
                        IsActive = dto.IsActive ?? true
                    };

                    _context.Categories.Add(category);
                    await _context.SaveChangesAsync();

                    return Ok(new { message = "บันทึกข้อมูลสำเร็จ" });
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ ERROR: " + ex.ToString());
                return StatusCode(500, new { error = ex.Message });
            }
        }

        private bool CategoryExists(int id)
        {
            return _context.Categories.Any(e => e.Id == id);
        }

    }
}