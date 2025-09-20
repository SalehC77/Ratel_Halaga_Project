//using AutoMapper;
//using Ratel_Api.Dto.Exams;
//using Ratel_Api.Entities;

//namespace Ratel_Api.Helpers.MappingProfile
//{
//    public class ExamProfile : Profile
//    {
//        public ExamProfile()
//        {
//            CreateMap<ExamEntryRowDto, MonthlyExam>().ReverseMap();
//            CreateMap<ExamEntryRowDto, FinalExam>().ReverseMap();

//            CreateMap<MonthlyExam, ReturnExamDto>()
//                .ForMember(dest => dest.ExamId, opt => opt.MapFrom(src => src.MonthlyExamId))
//                .ForMember(dest => dest.ExamType, opt => opt.MapFrom(_ => "شهري"))
//                .ForMember(dest => dest.StudentName, opt => opt.MapFrom(src => src.Student.Name));

//            CreateMap<FinalExam, ReturnExamDto>()
//                .ForMember(dest => dest.ExamId, opt => opt.MapFrom(src => src.FinalExamId))
//                .ForMember(dest => dest.ExamType, opt => opt.MapFrom(_ => "نهائي"))
//                .ForMember(dest => dest.StudentName, opt => opt.MapFrom(src => src.Student.Name));
//        }
//    }
//}
