using SchoolManagement.Application.Interfaces;
using SchoolManagement.Infrastructure.Data;
namespace SchoolManagement.Infrastructure.Repositories;
public class UnitOfWork(SchoolDbContext db) : IUnitOfWork
{ public Task<int> SaveChangesAsync(CancellationToken ct = default) => db.SaveChangesAsync(ct); }
