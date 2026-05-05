using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolManagement.Application.DTOs;
using SchoolManagement.Application.Interfaces;
using SchoolManagement.Domain.Entities;
using SchoolManagement.Domain.Enums;
namespace SchoolManagement.API.Controllers;
[ApiController, Authorize, Route("api/[controller]")]
public class StudentsController(IRepository<Student> repo, IUnitOfWork uow, IMapper mapper) : ControllerBase
{ [HttpGet] public async Task<IEnumerable<StudentDto>> Get() => mapper.Map<IEnumerable<StudentDto>>(await repo.GetAllAsync()); [HttpPost] public async Task<ActionResult> Post(StudentDto dto){ await repo.AddAsync(mapper.Map<Student>(dto)); await uow.SaveChangesAsync(); return Ok(); } }
[ApiController, Authorize, Route("api/[controller]")]
public class ClassesController(IRepository<Class> repo, IUnitOfWork uow, IMapper mapper) : ControllerBase
{ [HttpGet] public async Task<IEnumerable<ClassDto>> Get() => mapper.Map<IEnumerable<ClassDto>>(await repo.GetAllAsync()); [HttpPost] public async Task<ActionResult> Post(ClassDto dto){ await repo.AddAsync(mapper.Map<Class>(dto)); await uow.SaveChangesAsync(); return Ok(); } }
[ApiController, Authorize, Route("api/[controller]")]
public class AttendanceController(IRepository<Attendance> repo, IRepository<PermissionRequest> perm, IUnitOfWork uow) : ControllerBase
{
    [HttpPost("bulk")]
    public async Task<ActionResult> Bulk(List<AttendanceItemDto> items)
    {
        foreach (var i in items)
        {
            if (await repo.Query().AnyAsync(x => x.StudentId == i.StudentId && x.Date == i.Date)) return BadRequest("One attendance per student per day.");
            var justified = await perm.Query().AnyAsync(x => x.StudentId == i.StudentId && x.Status == PermissionStatus.Approved && i.Date >= x.StartDate && i.Date <= x.EndDate);
            await repo.AddAsync(new Attendance { StudentId = i.StudentId, Date = i.Date, Status = i.Status, ArrivalTime = i.ArrivalTime, IsJustified = justified && i.Status == AttendanceStatus.Absent });
        }
        await uow.SaveChangesAsync();
        return Ok();
    }
}
[ApiController, Authorize, Route("api/[controller]")]
public class PermissionsController(IRepository<PermissionRequest> repo, IUnitOfWork uow) : ControllerBase
{
    [HttpGet] public async Task<IEnumerable<PermissionRequest>> Get() => await repo.GetAllAsync();
    [HttpPost] public async Task<ActionResult> Post(PermissionDto dto){ await repo.AddAsync(new PermissionRequest{ StudentId=dto.StudentId, StartDate=dto.StartDate, EndDate=dto.EndDate, Reason=dto.Reason}); await uow.SaveChangesAsync(); return Ok(); }
    [HttpPost("{id}/approve"), Authorize(Roles = "Admin")] public async Task<ActionResult> Approve(int id){ var r = await repo.GetByIdAsync(id); if (r is null) return NotFound(); r.Status = PermissionStatus.Approved; await repo.UpdateAsync(r); await uow.SaveChangesAsync(); return Ok(); }
}
[ApiController, Authorize, Route("api/[controller]")]
public class PaymentsController(IRepository<Payment> pRepo, IRepository<Student> sRepo, IUnitOfWork uow) : ControllerBase
{
    [HttpGet] public async Task<IEnumerable<Payment>> Get() => await pRepo.GetAllAsync();
    [HttpPost] public async Task<ActionResult> Post(PaymentDto dto){ await pRepo.AddAsync(new Payment{StudentId=dto.StudentId,Amount=dto.Amount,Reference=dto.Reference}); await uow.SaveChangesAsync(); return Ok(); }
    [HttpGet("balance/{studentId}")] public async Task<ActionResult<decimal>> Balance(int studentId){ var s = await sRepo.Query().Include(x => x.Class).Include(x => x.Payments).FirstAsync(x => x.Id == studentId); return Ok((s.Class?.Tuition ?? 0) - s.Payments.Sum(x => x.Amount)); }
}
[ApiController, Authorize(Roles = "Admin"), Route("api/[controller]")]
public class DashboardController(IRepository<Student> students, IRepository<Attendance> attendances, IRepository<Payment> payments) : ControllerBase
{
    [HttpGet]
    public async Task<DashboardDto> Get()
    {
        var total = await students.Query().CountAsync();
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var todayAttendance = attendances.Query().Where(x => x.Date == today);
        var marked = await todayAttendance.CountAsync();
        var present = await todayAttendance.CountAsync(x => x.Status == AttendanceStatus.Present);
        var absent = await todayAttendance.CountAsync(x => x.Status == AttendanceStatus.Absent);
        var totalPaid = await payments.Query().SumAsync(x => (decimal?)x.Amount) ?? 0;
        var expected = await students.Query().Include(x => x.Class).SumAsync(x => (decimal?)x.Class!.Tuition) ?? 0;
        return new DashboardDto(total, marked == 0 ? 0 : (double)present / marked * 100, absent, totalPaid, expected, expected - totalPaid);
    }
}
