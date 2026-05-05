using AutoMapper;
using SchoolManagement.Application.DTOs;
using SchoolManagement.Domain.Entities;
namespace SchoolManagement.Application.Mapping;
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Student, StudentDto>().ReverseMap();
        CreateMap<Class, ClassDto>().ReverseMap();
        CreateMap<PermissionRequest, PermissionDto>().ReverseMap();
        CreateMap<Payment, PaymentDto>().ReverseMap();
    }
}
