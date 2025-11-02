using AutoMapper;
using Ratel_Api.Dto.Exams;
using Ratel_Api.Dto.Student;
using Ratel_Api.Entities;

namespace Ratel_Api.Helpers.MappingProfile
{
    public class ExamProfile : Profile
    {
        public ExamProfile()
        {

            CreateMap<AddExamDto,Exam>()
                .ForMember(d => d.ExamMistakes, o => o.Ignore());
            CreateMap<UpdateExamDto,Exam>()
                .ForMember(d => d.ExamMistakes, o => o.Ignore()); 
                //.ForMember(dest => dest.ExamMistakes, opt => opt.MapFrom(src => src.ExamMistakes));
            CreateMap<Exam, ReturnExamDto>()
                .ForMember(dest => dest.ExamTypeName ,opt => opt.MapFrom(src => src.ExamType.Name))
                .ForMember(dest => dest.ManhajName, opt => opt.MapFrom(src => src.Manhaj.Name))
                .ForMember(dest => dest.StudentName, opt => opt.MapFrom(src => src.Student.Person.FullName))
                .ForMember(dest => dest.HalagaName, opt => opt.MapFrom(src => src.Student.Halaqa.Name));
            //CreateMap<ExamEntryRowDto, MonthlyExam>().ReverseMap();
            //CreateMap<ExamEntryRowDto, FinalExam>().ReverseMap();

            //CreateMap<MonthlyExam, ReturnExamDto>()
            //    .ForMember(dest => dest.ExamId, opt => opt.MapFrom(src => src.MonthlyExamId))
            //    .ForMember(dest => dest.ExamType, opt => opt.MapFrom(_ => "شهري"))
            //    .ForMember(dest => dest.StudentName, opt => opt.MapFrom(src => src.Student.Name));

            //CreateMap<FinalExam, ReturnExamDto>()
            //    .ForMember(dest => dest.ExamId, opt => opt.MapFrom(src => src.FinalExamId))
            //    .ForMember(dest => dest.ExamType, opt => opt.MapFrom(_ => "نهائي"))
            //    .ForMember(dest => dest.StudentName, opt => opt.MapFrom(src => src.Student.Name));
        }
    }
}
