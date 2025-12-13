using Ratel_Api.Shared.Entities;
using System.ComponentModel.DataAnnotations;

namespace Ratel_Api.Features.Halagas.HalagaDto
{
    public class GetHalaqaDto
    {
     
        [Required]
        public int HalaqaId { get; set; }

        [Required(ErrorMessage = "اسم الحلقة مطلوب")]
        [StringLength(30, MinimumLength = 3, ErrorMessage = "اسم الحلقة يجب أن يكون بين 3 و 30 حرفًا")]
        public string Name { get; set; }
        [Required(ErrorMessage = "فترة الحلقة مطلوبة")]
        public string Period { get; set; }
        [Required(ErrorMessage = "يجب اختيار المعلمة")]
        public string TeacherName { get; set; }
        public HalaqaStatus Status { get; set; } 
        public int NumberOfStudents { get; set; }
        [Required(ErrorMessage = " يجب اختيار المسارات التابعة لهده الحلقة")]

        public IEnumerable<string> Paths { get; set; }
        [Required(ErrorMessage = "يجب اختيار المنهاج")]

        public IEnumerable<string> Manhajs { get; set; }


        public decimal AverageAttendancePercentage { get; set; }
        public int StudentCount { get; set; }
        public static ReturnHalaqaDto Create(Halaqa halaqa)
        {
            if (halaqa == null)
                throw new ArgumentNullException(nameof(halaqa));

            var studentsCount = halaqa.Students?.Count ?? 0;

            return new ReturnHalaqaDto
            {
                HalaqaId = halaqa.Id,
                Name = halaqa.Name ?? string.Empty,
                Period = halaqa.Period ?? string.Empty,
                TeacherName = halaqa.Teacher?.Person.FullName ?? "غير معروف",
                Status = halaqa.Status,
                Paths = halaqa.PathHalaqaRelationships?
                    .Select(r => r.MemorizationPath?.Name ?? "غير معروف")
                    .ToList() ?? new List<string>(),
                Manhajs = halaqa.HalaqaManhajs?
                    .Select(m => m.Manhaj?.Name ?? "غير معروف")
                    .ToList() ?? new List<string>(),
                StudentCount = studentsCount,
                NumberOfStudents = studentsCount
            };
        }

        public static List<ReturnHalaqaDto> CreateReturnList(IEnumerable<Halaqa> halaqat)
        {
            if (halaqat == null)
                throw new ArgumentNullException(nameof(halaqat));

            return halaqat.Select(Create).ToList();
        }
        public static GetHalaqaDto Create2(Halaqa halaqa)
        {
            if (halaqa == null)
                throw new ArgumentNullException(nameof(halaqa));

            var studentsCount = halaqa.Students?.Count ?? 0;

            string teacherName = "غير معروف";
            if (halaqa.Teacher != null && halaqa.Teacher.Person != null)
            {
                teacherName = string.IsNullOrWhiteSpace(halaqa.Teacher.Person.FullName)
                    ? "غير معروف"
                    : halaqa.Teacher.Person.FullName;
            }

            var paths = halaqa.PathHalaqaRelationships != null
                ? halaqa.PathHalaqaRelationships
                    .Where(r => r.MemorizationPath != null)
                    .Select(r => string.IsNullOrWhiteSpace(r.MemorizationPath.Name)
                        ? "غير معروف"
                        : r.MemorizationPath.Name)
                    .ToList()
                : new List<string>();

            var manhajs = halaqa.HalaqaManhajs != null
                ? halaqa.HalaqaManhajs
                    .Where(m => m.Manhaj != null)
                    .Select(m => string.IsNullOrWhiteSpace(m.Manhaj.Name)
                        ? "غير معروف"
                        : m.Manhaj.Name)
                    .ToList()
                : new List<string>();

            return new GetHalaqaDto
            {
                HalaqaId = halaqa.Id,
                Name = halaqa.Name ?? string.Empty,
                Period = halaqa.Period ?? string.Empty,
                TeacherName = teacherName,
                Status = halaqa.Status,
                Paths = paths,
                Manhajs = manhajs,
                StudentCount = studentsCount,
                NumberOfStudents = studentsCount
            };
        }

        public static List<GetHalaqaDto> CreateList(IEnumerable<Halaqa> halaqat)
        {
            if (halaqat == null)
                throw new ArgumentNullException(nameof(halaqat));

            return halaqat.Select(Create2).ToList();
        }

    }
}
