using SchoolManagement.Domain.Enums;
namespace SchoolManagement.Domain.Entities;
public class Attendance
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public Student? Student { get; set; }
    public DateOnly Date { get; set; }
    public AttendanceStatus Status { get; set; }
    public TimeOnly? ArrivalTime { get; set; }
    public bool IsJustified { get; set; }
}
