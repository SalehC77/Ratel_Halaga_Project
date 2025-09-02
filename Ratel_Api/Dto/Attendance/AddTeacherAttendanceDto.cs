namespace Ratel_Api.Dto.Attendance
{
    public class AddTeacherAttendanceDto
    {
        public int TeacherId { get; set; }
        public DateTime Date { get; set; }
        public string Status { get; set; } = null!;
    }
}
