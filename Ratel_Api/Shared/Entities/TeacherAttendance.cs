using Ratel_Api.Shared.enums;
using System.ComponentModel.DataAnnotations;

namespace Ratel_Api.Shared.Entities
{
    public class TeacherAttendance
    {
        public int Id { get; set; }
        public int TeacherId { get; set; }
        public int HalaqaId { get; set; }
        public DateOnly Date { get; set; }
        public AttendanceStatus AttendanceStatus { get; set; }

        [Timestamp]
        public byte[] RowVersion { get; set; }

        public Teacher Teacher { get; set; }
        public Halaqa Halaqa { get; set; }
    }
}
