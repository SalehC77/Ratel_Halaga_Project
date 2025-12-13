namespace Ratel_Api.Features.StudentAttendance.StudentAttendanceDto
{
    public class DailyStatisticsFilterDto
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public int? Year { get; set; }
        public int? Month { get; set; }
        public int? Day { get; set; }
    }
}
