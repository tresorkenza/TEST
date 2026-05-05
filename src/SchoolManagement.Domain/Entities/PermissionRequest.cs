using SchoolManagement.Domain.Enums;
namespace SchoolManagement.Domain.Entities;
public class PermissionRequest
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public Student? Student { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public string Reason { get; set; } = string.Empty;
    public PermissionStatus Status { get; set; } = PermissionStatus.Pending;
}
