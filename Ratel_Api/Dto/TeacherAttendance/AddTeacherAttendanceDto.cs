using Ratel_Api.enums;

namespace Ratel_Api.Dto.Attendance
{
    public class AddTeacherAttendanceDto
    {
        public int TeacherId { get; set; }
        public DateOnly Date { get; set; }
        public AttendanceStatus Status { get; set; }
    }
}
