using Ratel_Api.enums;

namespace Ratel_Api.Dto.StudentAttendanceDto
{
    public class AddStudentAttendanceDto
    {
        public int StudentId { get; set; }
        public int HalaqaId { get; set; } 
        public AttendanceStatus AttendanceStatus { get; set; }
    }
}
