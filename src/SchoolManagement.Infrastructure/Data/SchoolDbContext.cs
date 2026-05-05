using Microsoft.EntityFrameworkCore;
using SchoolManagement.Domain.Entities;
namespace SchoolManagement.Infrastructure.Data;
public class SchoolDbContext(DbContextOptions<SchoolDbContext> options) : DbContext(options)
{
    public DbSet<Class> Classes => Set<Class>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Teacher> Teachers => Set<Teacher>();
    public DbSet<Attendance> Attendances => Set<Attendance>();
    public DbSet<PermissionRequest> PermissionRequests => Set<PermissionRequest>();
    public DbSet<Payment> Payments => Set<Payment>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Student>().HasIndex(x => x.Matricule).IsUnique();
        b.Entity<Teacher>().HasIndex(x => x.Email).IsUnique();
        b.Entity<Attendance>().HasIndex(x => new { x.StudentId, x.Date }).IsUnique();
        b.Entity<Attendance>().Property(x => x.Status).HasConversion<string>();
        b.Entity<PermissionRequest>().Property(x => x.Status).HasConversion<string>();
        b.Entity<Teacher>().Property(x => x.Role).HasConversion<string>();
    }
}
