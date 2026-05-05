using SchoolManagement.Domain.Entities;
namespace SchoolManagement.Application.Interfaces;
public interface IJwtTokenGenerator { string GenerateToken(Teacher teacher); }
