using Ratel_Api.Shared.enums;
using System.ComponentModel.DataAnnotations;

namespace Ratel_Api.Shared.Entities
{
    public class StudentAttendance
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public int HalaqaId { get; set; }
        public DateOnly date { get; set; }
        public AttendanceStatus AttendanceStatus { get; set; }
        [Timestamp] 
        public byte[] RowVersion { get; set; }
        public Student Student { get; set; }
        public Halaqa halaqa { get; set; }
    }
}
