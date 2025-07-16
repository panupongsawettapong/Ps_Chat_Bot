using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using BackOffice.Data;

namespace BackOffice.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class Test : ControllerBase
    {
        private readonly MyDbContext _context;
        public Test(MyDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public IActionResult TestConnection()
        {
            try
            {
                var count = _context.Users.Count();
                return Ok(new { status = "Success", count });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Database error: {ex.Message}");
            }
        }
    }
}