namespace Ratel_Api.Dto.TeacherAttendance
{
    public class AllTeachersAttendanceStatistcs
    {
        public int TeacherId { get; set; } 
        public string TeacherName { get; set; }
        public decimal AttendancePercentage { get; set; }
    }
}
