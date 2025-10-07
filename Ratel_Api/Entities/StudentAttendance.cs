using System.ComponentModel.DataAnnotations.Schema;

namespace Ratel_Api.Entities
{
    public class StudentAttendance
    {
        public int StudentAttendanceId { get; set; }
        [ForeignKey("Student")]
        public int? StudentId { get; set; }

        public DateOnly Date { get; set; }

        public string Status { get; set; } = null!;

        public int? RecordedBy { get; set; }

        public string? RecordedByNavigationId { get; set; }


        public virtual Student? Student { get; set; }
    }
}
