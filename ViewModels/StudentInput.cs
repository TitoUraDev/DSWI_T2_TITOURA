using System.ComponentModel.DataAnnotations;
namespace DSWI_T2_TITOURA.ViewModels;
public class StudentInput {
 [Required, StringLength(100)] public string Name {get;set;} = "";
 [Required, DataType(DataType.Date)] public DateOnly? DateOfBirth {get;set;}
 [Required, EmailAddress, StringLength(100)] public string Email {get;set;} = "";
 [MinLength(1, ErrorMessage="Seleccione al menos un curso.")] public List<int> CourseIds {get;set;} = new();
}
