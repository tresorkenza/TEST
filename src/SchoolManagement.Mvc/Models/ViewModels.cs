namespace SchoolManagement.Mvc.Models;
public class DashboardViewModel
{
    public int TotalStudents { get; set; }
    public double AttendanceRate { get; set; }
    public int AbsentToday { get; set; }
    public decimal TotalPaid { get; set; }
    public decimal ExpectedTuition { get; set; }
    public decimal RemainingBalance => ExpectedTuition - TotalPaid;
}
public class StudentRowViewModel { public int Id { get; set; } public string FullName { get; set; } = ""; public string Matricule { get; set; } = ""; public string ClassName { get; set; } = ""; public string ParentContact { get; set; } = ""; }
public class AttendanceRowViewModel { public string StudentName { get; set; } = ""; public string ClassName { get; set; } = ""; public DateTime Date { get; set; } public string Status { get; set; } = ""; }
public class PaymentRowViewModel { public string StudentName { get; set; } = ""; public string ClassName { get; set; } = ""; public decimal Paid { get; set; } public decimal Remaining { get; set; } public DateTime PaidAt { get; set; } }
