using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SchoolManagement.Application.Interfaces;
using SchoolManagement.Domain.Entities;
using SchoolManagement.Infrastructure.Data;
using SchoolManagement.Infrastructure.Repositories;
using SchoolManagement.Infrastructure.Security;
namespace SchoolManagement.Infrastructure;
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection s, IConfiguration c)
    {
        s.AddDbContext<SchoolDbContext>(o => o.UseSqlServer(c.GetConnectionString("Default")));
        s.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        s.AddScoped<IUnitOfWork, UnitOfWork>();
        s.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
        s.AddScoped<IPasswordHasher<Teacher>, PasswordHasher<Teacher>>();
        return s;
    }
}
