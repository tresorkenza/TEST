using Microsoft.EntityFrameworkCore;
using SchoolManagement.Application.Interfaces;
using SchoolManagement.Infrastructure.Data;
namespace SchoolManagement.Infrastructure.Repositories;
public class Repository<T>(SchoolDbContext db) : IRepository<T> where T : class
{
    public async Task<T> AddAsync(T entity) { db.Set<T>().Add(entity); return await Task.FromResult(entity); }
    public async Task DeleteAsync(int id) { var e = await GetByIdAsync(id); if (e != null) db.Set<T>().Remove(e); }
    public Task<List<T>> GetAllAsync() => db.Set<T>().ToListAsync();
    public async Task<T?> GetByIdAsync(int id) => await db.Set<T>().FindAsync(id);
    public IQueryable<T> Query() => db.Set<T>().AsQueryable();
    public Task UpdateAsync(T entity) { db.Set<T>().Update(entity); return Task.CompletedTask; }
}
