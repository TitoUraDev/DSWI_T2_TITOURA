using DSWI_T2_TITOURA.Services;
using DSWI_T2_TITOURA.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace DSWI_T2_TITOURA.Controllers;
public class StudentsController(IStudentService service, ILogger<StudentsController> logger) : Controller {
 public async Task<IActionResult> Index()=>View(await service.ListAsync());
 [HttpGet] public async Task<IActionResult> Create(){ViewBag.Courses=await service.CoursesAsync();return View(new StudentInput());}
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Create(StudentInput input){
 if(ModelState.IsValid) {try {await service.RegisterAsync(input);TempData["Success"]="Estudiante y cursos registrados correctamente.";return RedirectToAction(nameof(Index));}
 catch(InvalidOperationException ex){ModelState.AddModelError("",ex.Message);}
 catch(DbUpdateException ex){logger.LogWarning(ex,"Registro revertido");ModelState.AddModelError("","No se guardaron los datos. Verifique el correo único y los cursos seleccionados.");}}
 ViewBag.Courses=await service.CoursesAsync();return View(input);
 }
}
