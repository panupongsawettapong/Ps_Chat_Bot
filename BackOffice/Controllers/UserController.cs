using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using BackOffice.Data;
using BackOffice.Models;

namespace BackOffice.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly MyDbContext _context;

        public UserController(MyDbContext context) {
            _context = context;
        }

    [HttpPost]
    public async Task<IActionResult> CreateUser([FromBody] UserDto dto) {
        if (dto == null)
        return BadRequest(new { error = "ไม่มีข้อมูล" });

        try
        {
            var user = new User
            {
                Name = dto.Name,
                Email = dto.Email
            };
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Ok(new { message = "บันทึกข้อมูลสำเร็จ" });
        }
        catch (Exception ex)
        {
            Console.WriteLine("❌ ERROR: " + ex.ToString());
            return StatusCode(500, new { error = ex.Message });
        }
    }
}
}