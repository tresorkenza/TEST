using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolManagement.Application.DTOs;
using SchoolManagement.Application.Interfaces;
using SchoolManagement.Domain.Entities;
namespace SchoolManagement.API.Controllers;
[ApiController, Route("api/[controller]")]
public class AuthController(IRepository<Teacher> teachers, IPasswordHasher<Teacher> hasher, IJwtTokenGenerator jwt) : ControllerBase
{
    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login(LoginRequest req)
    {
        var teacher = await teachers.Query().FirstOrDefaultAsync(x => x.Email == req.Email);
        if (teacher is null || hasher.VerifyHashedPassword(teacher, teacher.PasswordHash, req.Password) == PasswordVerificationResult.Failed)
            return Unauthorized();
        return Ok(new LoginResponse(jwt.GenerateToken(teacher), teacher.Name, teacher.Role.ToString()));
    }
}
