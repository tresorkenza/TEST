namespace SchoolManagement.Domain.Entities;
public class Class
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Level { get; set; } = string.Empty;
    public string AcademicYear { get; set; } = string.Empty;
    public decimal Tuition { get; set; }
    public ICollection<Student> Students { get; set; } = new List<Student>();
}
