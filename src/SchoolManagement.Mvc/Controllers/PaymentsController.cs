using Microsoft.AspNetCore.Mvc;
using SchoolManagement.Mvc.Models;
namespace SchoolManagement.Mvc.Controllers;
public class PaymentsController : Controller
{
    public IActionResult Index() => View(new List<PaymentRowViewModel>{
        new(){StudentName="Amina Diallo",ClassName="6ème A",Paid=250m,Remaining=50m,PaidAt=DateTime.Today.AddDays(-2)},
        new(){StudentName="Ibrahima Fall",ClassName="6ème A",Paid=300m,Remaining=0m,PaidAt=DateTime.Today.AddDays(-1)}
    });
}
