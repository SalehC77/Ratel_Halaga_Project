using AutoMapper;
using Ratel_Api.Dto.Student;
using Ratel_Api.Entities;

namespace Ratel_Api.Helpers.MappingProfile
{
    public class StudentProfile : Profile
    {
        public StudentProfile()
        {
            // Map AddStudentDto -> Student (create nested Person/Parent objects)
            CreateMap<AddStudentDto, Student>()
                .ForMember(dest => dest.Person, opt => opt.MapFrom(src => new Person
                {
                    FullName = src.Name,
                    BirthDate = src.BirthDate,
                    PhoneNumber = src.PhoneNumber,
                    Address = src.Address
                }))
                .ForMember(dest => dest.Parent, opt => opt.MapFrom(src =>
                    src.NewParent != null
                        ? new Parent
                        {
                            Name = src.NewParent.Name,
                            PhoneNumber = src.NewParent.PhoneNumber
                        }
                        : null));

            // For update: reuse Add mapping, but ensure we update existing child objects
            CreateMap<UpdateStudentDto, Student>()
                .IncludeBase<AddStudentDto, Student>()
                // Avoid replacing child references on update — update their properties instead
                .AfterMap((src, dest) =>
                {
                    // Ensure Person exists and update its fields
                    if (dest.Person == null)
                        dest.Person = new Person();

                    dest.Person.FullName = src.Name;
                    dest.Person.BirthDate = src.BirthDate;
                    dest.Person.PhoneNumber = src.PhoneNumber;
                    dest.Person.Address = src.Address;

                    // If caller requested a new parent, ensure Parent exists and update it.
                    if (src.NewParent != null)
                    {
                        if (dest.Parent == null)
                            dest.Parent = new Parent();

                        dest.Parent.Name = src.NewParent.Name;
                        dest.Parent.PhoneNumber = src.NewParent.PhoneNumber;
                    }
                    // If AddNewParent is false and ParentId is set, we leave Parent reference unchanged;
                    // service layer logic should handle ParentId assignment vs creating new Parent.
                });

            CreateMap<Student, GetStudentDto>()
                .ForMember(dest => dest.HalaqaName, opt => opt.MapFrom(src => src.Halaqa != null ? src.Halaqa.Name : null))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Person != null ? src.Person.FullName : null))
                .ForMember(dest => dest.BirthDate, opt => opt.MapFrom(src => src.Person != null ? src.Person.BirthDate : null))
                .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.Person != null ? src.Person.PhoneNumber : null))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => src.Person != null ? src.Person.Address : null))
                .ForMember(dest => dest.ParentName, opt => opt.MapFrom(src => src.Parent != null ? src.Parent.Name : null));

            CreateMap<Student, ReturnStudentDto>()
                .ForMember(dest => dest.HalaqaName, opt => opt.MapFrom(src => src.Halaqa != null ? src.Halaqa.Name : null))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Person != null ? src.Person.FullName : null))
                .ForMember(dest => dest.BirthDate, opt => opt.MapFrom(src => src.Person != null ? src.Person.BirthDate : null))
                .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.Person != null ? src.Person.PhoneNumber : null))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => src.Person != null ? src.Person.Address : null))
                .ForMember(dest => dest.ParentName, opt => opt.MapFrom(src => src.Parent != null ? src.Parent.Name : null));
        }
    }
}
