namespace Ratel_Api.Dto.Attendance
{
    public class GetTeacherAttendanceDto : AddTeacherAttendanceDto
    {
        public int TeacherAttendanceId { get; set; }
        public string? RecorderName { get; set; }
    }
}
