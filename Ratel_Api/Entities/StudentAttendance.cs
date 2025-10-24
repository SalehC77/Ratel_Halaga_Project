using Ratel_Api.enums;
using System.ComponentModel.DataAnnotations;

namespace Ratel_Api.Entities
{
    public class StudentAttendance
    {
        public int StudentAttendanceId { get; set; }
        public int StudentId { get; set; }
        public int HalaqaId { get; set; }
        public DateOnly date { get; set; }
        public AttendanceStatus AttendanceStatus { get; set; }
        [Timestamp] 
        public byte[] RowVersion { get; set; }
        public virtual Student Student { get; set; }
        public Halaqa halaqa { get; set; }
    }
}
