namespace Ratel_Api.Features.StudentAttendance.StudentAttendanceDto
{
    public class AttendanceDailyCountsDto
    {
        public string DayName { get; set; }
        public DateOnly Date { get; set; }
        public int PresentCount { get; set; }
        public int AbsentCount { get; set; }
    }
}
