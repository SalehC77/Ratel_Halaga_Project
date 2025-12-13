namespace Ratel_Api.Features.StudentAttendance.StudentAttendanceDto
{
    public class HalaqaOverallStatisticsDto
    {
        public int HalaqaId { get; set; }
        public string HalaqaName { get; set; }
        public int TotalStudentsCount { get; set; }
        public decimal OverallAttendanceRate { get; set; }
    }
}
