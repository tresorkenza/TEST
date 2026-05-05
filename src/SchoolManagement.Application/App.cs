using AutoMapper;
using FluentValidation;
using SchoolManagement.Domain.Entities;
using SchoolManagement.Domain.Enums;
namespace SchoolManagement.Application.DTOs;
public record LoginRequest(string Email, string Password);
public record LoginResponse(string Token, string Name, string Role);
public record StudentDto(int Id,string FirstName,string LastName,string Matricule,int ClassId,string ParentContact);
public record ClassDto(int Id,string Name,string Level,string AcademicYear,decimal Tuition);
public record AttendanceItemDto(int StudentId,DateOnly Date,AttendanceStatus Status,TimeOnly? ArrivalTime);
public record PermissionDto(int Id,int StudentId,DateOnly StartDate,DateOnly EndDate,string Reason,PermissionStatus Status);
public record PaymentDto(int Id,int StudentId,decimal Amount,DateTime PaidAt,string? Reference);
public record DashboardDto(int TotalStudents,double AttendanceRate,int AbsentToday,decimal TotalPaid,decimal ExpectedTuition,decimal RemainingBalance);

namespace SchoolManagement.Application.Interfaces;
public interface IJwtTokenGenerator { string GenerateToken(Teacher teacher); }
public interface IRepository<T> where T:class { Task<List<T>> GetAllAsync(); Task<T?> GetByIdAsync(int id); Task<T> AddAsync(T entity); Task UpdateAsync(T entity); Task DeleteAsync(int id); IQueryable<T> Query(); }
public interface IUnitOfWork { Task<int> SaveChangesAsync(CancellationToken ct=default); }

namespace SchoolManagement.Application.Mapping;
public class MappingProfile : Profile { public MappingProfile(){ CreateMap<Student, SchoolManagement.Application.DTOs.StudentDto>().ReverseMap(); CreateMap<Class, SchoolManagement.Application.DTOs.ClassDto>().ReverseMap(); CreateMap<PermissionRequest, SchoolManagement.Application.DTOs.PermissionDto>().ReverseMap(); CreateMap<Payment, SchoolManagement.Application.DTOs.PaymentDto>().ReverseMap(); }}

namespace SchoolManagement.Application.Validators;
public class StudentValidator:AbstractValidator<SchoolManagement.Application.DTOs.StudentDto>{ public StudentValidator(){ RuleFor(x=>x.FirstName).NotEmpty(); RuleFor(x=>x.LastName).NotEmpty(); RuleFor(x=>x.Matricule).NotEmpty(); }}
