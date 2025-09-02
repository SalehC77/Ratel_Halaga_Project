using AutoMapper;
using Ratel_Api.Dto.Attendance;
using Ratel_Api.Entities;

namespace Ratel_Api.Helpers.MappingProfile
{
    public class AttendanceProfile : Profile
    {
        public AttendanceProfile()
        {
            CreateMap<DailyEvaluation, StudentDailyEvaluationDto>();
            CreateMap<TeacherAttendance, TeacherDailyAttendanceDto>()
                .ForMember(dest => dest.TeacherName, opt => opt.MapFrom(src => src.Teacher.Name))
                .ForMember(dest => dest.RecorderName, opt => opt.MapFrom(src => src.RecordedByNavigation.FullName));
        }
    }
}
