using DSWI_T2_TITOURA.Data;
using DSWI_T2_TITOURA.Models;
using DSWI_T2_TITOURA.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace DSWI_T2_TITOURA.Controllers;
[ApiController, Route("api/[controller]")]
public class CoursesController(SchoolContext db) : ControllerBase {
 public record CourseResult(int Id,string Name,int Credit,string? Description);
 [HttpGet] public async Task<ActionResult<List<CourseResult>>> GetAll()=>await db.Courses.AsNoTracking().OrderBy(c=>c.Id).Select(c=>new CourseResult(c.Id,c.Name,c.Credit,c.Description)).ToListAsync();
 [HttpGet("{id:int}")] public async Task<ActionResult<CourseResult>> GetById(int id){var c=await db.Courses.FindAsync(id);if(c is null)return NotFound();return new CourseResult(c.Id,c.Name,c.Credit,c.Description);}
 [HttpPost] public async Task<ActionResult<CourseResult>> Create(CourseInput input){var c=new Course{Name=input.Name,Credit=input.Credit,Description=input.Description};db.Courses.Add(c);await db.SaveChangesAsync();return CreatedAtAction(nameof(GetById),new{id=c.Id},new CourseResult(c.Id,c.Name,c.Credit,c.Description));}
 [HttpPut("{id:int}")] public async Task<IActionResult> Update(int id,CourseInput input){var c=await db.Courses.FindAsync(id);if(c is null)return NotFound();c.Name=input.Name;c.Credit=input.Credit;c.Description=input.Description;await db.SaveChangesAsync();return NoContent();}
}
