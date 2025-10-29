using AutoMapper;
using Ratel_Api.Dto.Halaga;
using Ratel_Api.Entities;

namespace Ratel_Api.Helpers.MappingProfile
{
    public class HalaqaProfile : Profile
    {
        public HalaqaProfile()
        {
            CreateMap<Halaqa, GetHalaqaDto>()
                .ForMember(dest => dest.TeacherName, opt => opt.MapFrom(src => src.Teacher != null ? src.Teacher.Person.FullName : ""))
                .ForMember(dest => dest.Paths, opt => opt.MapFrom(src => src.PathHalaqaRelationships.Select(p => p.MemorizationPath.Name)))
                .ForMember(dest => dest.Manhajs, opt => opt.MapFrom(src => src.HalaqaManhajs.Select(m => m.Manhaj.Name)));

            CreateMap<Halaqa, ReturnHalaqaDto>().IncludeBase<Halaqa, GetHalaqaDto>();
            CreateMap<Halaqa, DetailsHalaqaDto>()
           .ForMember(d => d.TeacherName, o => o.MapFrom(s => s.Teacher.Person.FullName))
           .ForMember(d => d.AcademicYearName, o => o.MapFrom(s => s.AcademicYear.AcademicYear1))
           .ForMember(d => d.Manhajs, o => o.MapFrom(s => s.HalaqaManhajs.Select(hm => new ManhajDto { ManhajId = hm.HalaqaManhajId, Name = hm.Manhaj.Name })))
           .ForMember(d => d.Paths, o => o.MapFrom(s => s.PathHalaqaRelationships.Select(p => new PathDto { PathId = p.PathId, Name = p.MemorizationPath.Name })))
           .ForMember(d => d.Students, o => o.MapFrom(s => s.Students.Select(st => new StudentDto { StudentId = st.StudentID, Name = st.Person.FullName })));
        }
    }
}
