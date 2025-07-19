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
    public class QuestionsController : ControllerBase
    {
        private readonly MyDbContext _context;

        public QuestionsController(MyDbContext context) {
            _context = context;
        }

    [HttpGet]
    public async Task<IActionResult> GetQuestions() {
        List<Question> questions = await _context.Questions.ToListAsync();
         return Ok(questions);
    }

    [HttpPost]
    public async Task<IActionResult> CreateQuestion([FromBody] QuestionDto dto) {
        if (dto == null)
        return BadRequest(new { error = "ไม่มีข้อมูล" });
         try
            {
                var question = new Question
                {
                    Question_Type = dto.Question_Type,
                    Question_Title = dto.Question_Title,
                    Question_Detail = dto.Question_Detail,
                    User_Name = dto.User_Name,
                    User_Contact = dto.User_Contact,
                    Attachment_Url = dto.Attachment_Url ?? "",
                    Source_Channel = dto.Source_Channel ?? "Web",
                    Created_At = DateTime.UtcNow,
                    updated_at = null,
                    Status = dto.Status ?? "new",
                    Ai_Category = dto.Ai_Category
                    /* Question_Type = dto.Question_Type,
                    Question_Title = dto.Question_Title,
                    Question_Detail = dto.Question_Detail,
                    User_Name = dto.User_Name,
                    User_Contact = dto.User_Contact,
                    Attachment_Url = "1",
                    Source_Channel = dto.Source_Channel,
                    Created_At   = DateTime.Now,
                    updated_at =  null,
                    Status = dto.Status */
                };
                _context.Questions.Add(question);
                await _context.SaveChangesAsync();

                return Ok(new { message = "บันทึกข้อมูลสำเร็จ" });
                //return CreatedAtAction(nameof(GetQuestion), new { id = question.Id }, question);
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ ERROR: " + ex.ToString());
                return StatusCode(500, new { error = ex.Message });
            }
        }
    }
}