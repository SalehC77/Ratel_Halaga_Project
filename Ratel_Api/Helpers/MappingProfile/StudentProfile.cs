using AutoMapper;
using Ratel_Api.Dto.Student;
using Ratel_Api.Entities;

namespace Ratel_Api.Helpers.MappingProfile
{
    public class StudentProfile : Profile
    {
        public StudentProfile()
        {
            CreateMap<AddStudentDto, Student>();
            CreateMap<UpdateStudentDto, Student>();
            CreateMap<Student, GetStudentDto>()
                .ForMember(dest => dest.HalaqaName, opt => opt.MapFrom(src => src.Halaqa.Name))
                .ForMember(dest => dest.ParentName, opt => opt.MapFrom(src => src.Parent != null ? src.Parent.Name : null));
            CreateMap<Student, ReturnStudentDto>();
        }
    }
}
