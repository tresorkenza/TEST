using Microsoft.AspNetCore.Mvc;
using SchoolManagement.Mvc.Models;
namespace SchoolManagement.Mvc.Controllers;
public class StudentsController : Controller
{
    public IActionResult Index() => View(new List<StudentRowViewModel>{
        new(){Id=1,FullName="Amina Diallo",Matricule="STU-001",ClassName="6ème A",ParentContact="+221700000001"},
        new(){Id=2,FullName="Ibrahima Fall",Matricule="STU-002",ClassName="6ème A",ParentContact="+221700000002"}
    });
}
