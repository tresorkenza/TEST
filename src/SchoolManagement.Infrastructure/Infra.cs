using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using SchoolManagement.Application.Interfaces;
using SchoolManagement.Domain.Entities;
using SchoolManagement.Domain.Enums;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace SchoolManagement.Infrastructure.Data;
public class SchoolDbContext:DbContext {
 public SchoolDbContext(DbContextOptions<SchoolDbContext> options):base(options){}
 public DbSet<Class> Classes => Set<Class>(); public DbSet<Student> Students=>Set<Student>(); public DbSet<Teacher> Teachers=>Set<Teacher>(); public DbSet<Attendance> Attendances=>Set<Attendance>(); public DbSet<PermissionRequest> PermissionRequests=>Set<PermissionRequest>(); public DbSet<Payment> Payments=>Set<Payment>();
 protected override void OnModelCreating(ModelBuilder b){ b.Entity<Student>().HasIndex(x=>x.Matricule).IsUnique(); b.Entity<Teacher>().HasIndex(x=>x.Email).IsUnique(); b.Entity<Attendance>().HasIndex(x=>new{x.StudentId,x.Date}).IsUnique(); b.Entity<Attendance>().Property(x=>x.Status).HasConversion<string>(); b.Entity<PermissionRequest>().Property(x=>x.Status).HasConversion<string>(); b.Entity<Teacher>().Property(x=>x.Role).HasConversion<string>(); }
}

namespace SchoolManagement.Infrastructure.Repositories;
public class Repository<T>(SchoolManagement.Infrastructure.Data.SchoolDbContext db):IRepository<T> where T:class { public async Task<T> AddAsync(T entity){ db.Set<T>().Add(entity); await Task.CompletedTask; return entity;} public async Task DeleteAsync(int id){ var e=await GetByIdAsync(id); if(e!=null) db.Set<T>().Remove(e);} public async Task<List<T>> GetAllAsync()=>await db.Set<T>().ToListAsync(); public async Task<T?> GetByIdAsync(int id)=>await db.Set<T>().FindAsync(id); public IQueryable<T> Query()=>db.Set<T>().AsQueryable(); public Task UpdateAsync(T entity){ db.Set<T>().Update(entity); return Task.CompletedTask; } }
public class UnitOfWork(SchoolManagement.Infrastructure.Data.SchoolDbContext db):IUnitOfWork{ public Task<int> SaveChangesAsync(CancellationToken ct=default)=>db.SaveChangesAsync(ct); }

namespace SchoolManagement.Infrastructure.Security;
public class JwtTokenGenerator(IConfiguration cfg):IJwtTokenGenerator { public string GenerateToken(Teacher teacher){ var key=new SymmetricSecurityKey(Encoding.UTF8.GetBytes(cfg["Jwt:Key"]!)); var creds=new SigningCredentials(key,SecurityAlgorithms.HmacSha256); var claims=new[]{ new Claim(ClaimTypes.NameIdentifier, teacher.Id.ToString()), new Claim(ClaimTypes.Name, teacher.Name), new Claim(ClaimTypes.Role, teacher.Role.ToString())}; var token=new JwtSecurityToken(cfg["Jwt:Issuer"],cfg["Jwt:Audience"],claims,expires:DateTime.UtcNow.AddHours(12),signingCredentials:creds); return new JwtSecurityTokenHandler().WriteToken(token);} }

namespace SchoolManagement.Infrastructure;
public static class DependencyInjection {
 public static IServiceCollection AddInfrastructure(this IServiceCollection s,IConfiguration c){ s.AddDbContext<SchoolManagement.Infrastructure.Data.SchoolDbContext>(o=>o.UseSqlServer(c.GetConnectionString("Default"))); s.AddScoped(typeof(IRepository<>),typeof(SchoolManagement.Infrastructure.Repositories.Repository<>)); s.AddScoped<IUnitOfWork,SchoolManagement.Infrastructure.Repositories.UnitOfWork>(); s.AddScoped<IJwtTokenGenerator,SchoolManagement.Infrastructure.Security.JwtTokenGenerator>(); s.AddScoped<IPasswordHasher<Teacher>,PasswordHasher<Teacher>>(); return s; }
}
