using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using Ratel_Api.enums;

namespace Ratel_Api.Dto.TeacherAttendance
{
    public class TeacharAttendanceStatistsDto
    {
        public string DayName { get; set; }
        public DateOnly Date { get; set; }
        public AttendanceStatus status { get; set; }
    }
}
