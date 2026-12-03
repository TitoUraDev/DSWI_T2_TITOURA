using DSWI_T2_TITOURA.Data;
using DSWI_T2_TITOURA.Models;
using DSWI_T2_TITOURA.ViewModels;
using Microsoft.EntityFrameworkCore;
namespace DSWI_T2_TITOURA.Services;
public class StudentService(SchoolContext db) : IStudentService {
 public Task<List<Student>> ListAsync()=>db.Students.AsNoTracking().Include(s=>s.StudentCourses).ThenInclude(sc=>sc.Course).OrderBy(s=>s.Name).ToListAsync();
 public Task<List<Course>> CoursesAsync()=>db.Courses.AsNoTracking().OrderBy(c=>c.Name).ToListAsync();
 public async Task RegisterAsync(StudentInput input) {
 var ids=input.CourseIds.Distinct().ToArray();
 if(ids.Length==0 || input.DateOfBirth is null || input.DateOfBirth.Value>DateOnly.FromDateTime(DateTime.Today)) throw new InvalidOperationException("Seleccione cursos y una fecha de nacimiento válida.");
 await using var tx=await db.Database.BeginTransactionAsync();
 try {
 var student=new Student {Name=input.Name.Trim(),Email=input.Email.Trim(),DateOfBirth=input.DateOfBirth.Value};
 db.Students.Add(student); await db.SaveChangesAsync();
 // Si un curso no existe, la FK falla y se revierte también el estudiante.
 db.StudentCourses.AddRange(ids.Select(id=>new StudentCourse {StudentId=student.Id,CourseId=id}));
 await db.SaveChangesAsync(); await tx.CommitAsync();
 } catch { await tx.RollbackAsync(); db.ChangeTracker.Clear(); throw; }
 }
}
