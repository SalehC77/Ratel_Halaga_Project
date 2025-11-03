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
        public static GetHalaqaDto Create(Halaqa halaqa)
        {
            return new GetHalaqaDto
            {
                HalaqaId = halaqa.HalaqaId,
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
                StudentCount = halaqa.Students?.Count ?? 0 
            };
        }

        public static List<GetHalaqaDto> CreateList(IEnumerable<Halaqa> halaqat)
        {
            return halaqat.Select(Create).ToList();
        }
    }
}
