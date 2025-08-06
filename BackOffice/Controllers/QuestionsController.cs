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
        List<Question> questions = await _context.Questions
        .OrderByDescending(q => q.Created_At) // ← เรียงจากล่าสุด
        .ToListAsync();
         return Ok(questions);
    }

    [HttpGet("Category")]
    public async Task<IActionResult> GetCategory() {
        List<Category> categories = await _context.Categories
        .OrderByDescending(q => q.Created_At) // ← เรียงจากล่าสุด
        .ToListAsync();
        return Ok(categories);
    }

    

    // ✅ GET: api/Questions/5 ← ตัวที่ Vue ใช้เรียก axios.get(`.../Questions/${id}`)
        [HttpGet("{id}")]
        public async Task<ActionResult<Question>> GetQuestion(int id)
        {
            var questions = await _context.Questions.FindAsync(id);

            if (questions == null)
            {
                return NotFound();
            }

             return Ok(questions);
        }

        // PUT: api/Questions/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutQuestion(int id, Question question)
        {
            if (id != question.Id)
            {
                return BadRequest();
            }

            // อัปเดตเวลาล่าสุด
            question.Updated_At  = DateTime.Now; // หรือใช้ DateTime.Now หากต้องการตาม local time

            _context.Entry(question).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!QuestionExists(id))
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

        // DELETE: api/Questions/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteQuestion(int id)
        {
            var question = await _context.Questions.FindAsync(id);
            if (question == null)
            {
                return NotFound();
            }

            _context.Questions.Remove(question);
            await _context.SaveChangesAsync();

            return NoContent();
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
                    Priority = dto.Priority ?? "Low",
                    Source_Channel = dto.Source_Channel ?? "Web",
                    Created_At = DateTime.Now,
                    Updated_At = null,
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

        private bool QuestionExists(int id)
        {
            return _context.Questions.Any(e => e.Id == id);
        }
        
    }
}