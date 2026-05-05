using SchoolManagement.Domain.Enums;
namespace SchoolManagement.Domain.Entities;
public class Teacher
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public UserRole Role { get; set; } = UserRole.Teacher;
}
