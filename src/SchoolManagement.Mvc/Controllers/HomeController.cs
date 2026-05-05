using Microsoft.AspNetCore.Mvc;
using SchoolManagement.Mvc.Models;
namespace SchoolManagement.Mvc.Controllers;
public class HomeController : Controller
{
    public IActionResult Index()
    {
        var vm = new DashboardViewModel
        {
            TotalStudents = 542,
            AttendanceRate = 92.4,
            AbsentToday = 18,
            TotalPaid = 125000m,
            ExpectedTuition = 150000m
        };
        return View(vm);
    }
}
