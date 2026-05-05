using Microsoft.AspNetCore.Mvc;
using SchoolManagement.Mvc.Models;
namespace SchoolManagement.Mvc.Controllers;
public class AttendanceController : Controller
{
    public IActionResult Index() => View(new List<AttendanceRowViewModel>{
        new(){StudentName="Amina Diallo",ClassName="6ème A",Date=DateTime.Today,Status="Present"},
        new(){StudentName="Ibrahima Fall",ClassName="6ème A",Date=DateTime.Today,Status="Late"}
    });
}
