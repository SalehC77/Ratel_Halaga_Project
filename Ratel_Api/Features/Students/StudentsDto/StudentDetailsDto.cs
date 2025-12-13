using Ratel_Api.Features.Manhaj.ManahjDto;
using Ratel_Api.Shared.Entities;

namespace Ratel_Api.Dto.StudentsDto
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
        public static StudentDetailsDto Create(
        Student student,
        double attendanceRate,
        double memorizationAndReviewRating)
        {
            var manahjs = student.Manhajs?
                .Select(GetManhajDto.Create)
                .ToList()
                ?? new List<GetManhajDto>();

            return new StudentDetailsDto
            {
                Id = student.Id,
                Name = student.Person?.FullName ?? "غير محدد",
                BirthDate = student.Person?.BirthDate ?? DateTime.MinValue,
                ParentName = student.Parent?.Name ?? "غير محدد",
                StudyPeriod = student.Halaqa?.Period ?? "غير محددة",
                MemorizationTrack = student.CurrentEducationalLevel,
                AttendanceRate = (double)attendanceRate,
                MemorizationAndReviewRating = (double)memorizationAndReviewRating,
                Address = student.Person?.Address ?? "غير محدد",
                PhoneNumber = student.Person?.PhoneNumber ?? "غير محدد",
                Manahjs = manahjs
            };
        }
    }
}
