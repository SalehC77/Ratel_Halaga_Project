using Ratel_Api.Dto.Manahj;

namespace Ratel_Api.Dto.Student
{
    public class StudentDetailsDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime BirthDate { get; set; }
        public string ParentName { get; set; }
        public string StudyPeriod { get; set; }
        public string MemorizationTrack { get; set; }
        public double AttendanceRate { get; set; }
        public double MemorizationAndReviewRating { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public IEnumerable<GetManhajDto> Manahjs { get; set; }
    }
}
