namespace Ratel_Api.Dto.Attendance
{
    public class AddStudentEvaluationDto
    {
        public int StudentId { get; set; }
        public DateTime Date { get; set; }
        public string AttendanceStatus { get; set; } = null!;
        public double? MemorizeScore { get; set; }
        public double? ReviewScore { get; set; }
        public double? TotalScore { get; set; }
    }

}
