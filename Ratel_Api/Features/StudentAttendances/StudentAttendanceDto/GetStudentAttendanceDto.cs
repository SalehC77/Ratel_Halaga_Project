using Ratel_Api.Shared.enums;

namespace Ratel_Api.Features.StudentAttendance.StudentAttendanceDto
{
    public class GetStudentAttendanceDto
    {
        public int StudentAttendanceId { get; set; }
        public string StudentName { get; set; }
        public int StudentId { get; set; }
        public int HalaqaId { get; set; }
        public AttendanceStatus AttendanceStatus { get; set; } 
        public DateOnly Date { get; set; } 
    }
}
