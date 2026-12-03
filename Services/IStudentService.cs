using DSWI_T2_TITOURA.Models;
using DSWI_T2_TITOURA.ViewModels;
namespace DSWI_T2_TITOURA.Services;
public interface IStudentService {
 Task<List<Student>> ListAsync(); Task<List<Course>> CoursesAsync(); Task RegisterAsync(StudentInput input);
}
