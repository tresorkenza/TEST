namespace SchoolManagement.Domain.Entities;
public class Student
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Matricule { get; set; } = string.Empty;
    public int ClassId { get; set; }
    public Class? Class { get; set; }
    public string ParentContact { get; set; } = string.Empty;
    public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
    public ICollection<PermissionRequest> PermissionRequests { get; set; } = new List<PermissionRequest>();
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
