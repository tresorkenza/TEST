using FluentValidation;
using SchoolManagement.Application.DTOs;
namespace SchoolManagement.Application.Validators;
public class StudentValidator : AbstractValidator<StudentDto>
{
    public StudentValidator()
    {
        RuleFor(x => x.FirstName).NotEmpty();
        RuleFor(x => x.LastName).NotEmpty();
        RuleFor(x => x.Matricule).NotEmpty();
    }
}
