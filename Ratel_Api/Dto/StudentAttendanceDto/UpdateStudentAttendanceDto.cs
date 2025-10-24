using Ratel_Api.enums;

namespace Ratel_Api.Dto.StudentAttendanceDto
{
    public class UpdateStudentAttendanceDto
    {
        public int StudentAttendanceId { get; set; } 
        public int StudentId { get; set; }
        public int HalaqaId { get; set; }
        public AttendanceStatus AttendanceStatus { get; set; }
    }
}
