using Ratel_Api.Entities;
using System.ComponentModel.DataAnnotations;

namespace Ratel_Api.Dto.Halaga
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
        public static T Create<T>(Halaqa halaqa) where T : GetHalaqaDto, new()
        {
            if (halaqa == null)
                throw new ArgumentNullException(nameof(halaqa));

            var studentsCount = halaqa.Students?.Count ?? 0;
        
            return new T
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

        public static GetHalaqaDto Create(Halaqa halaqa) => Create<GetHalaqaDto>(halaqa);

        public static List<T> CreateList<T>(IEnumerable<Halaqa> halaqat)
            where T : GetHalaqaDto, new()
            => halaqat.Select(Create<T>).ToList();

        public static List<GetHalaqaDto> CreateList(IEnumerable<Halaqa> halaqat)
            => CreateList<GetHalaqaDto>(halaqat);
    }
}
