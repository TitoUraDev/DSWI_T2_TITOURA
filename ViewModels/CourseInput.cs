using System.ComponentModel.DataAnnotations;
namespace DSWI_T2_TITOURA.ViewModels;
public class CourseInput {
 [Required, StringLength(100)] public string Name {get;set;} = "";
 [Range(1,int.MaxValue)] public int Credit {get;set;}
 [StringLength(255)] public string? Description {get;set;}
}
