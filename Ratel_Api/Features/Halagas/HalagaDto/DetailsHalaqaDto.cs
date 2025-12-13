using System.ComponentModel.DataAnnotations;

namespace Ratel_Api.Features.Halagas.HalagaDto
{
    public class DetailsHalaqaDto
    {
        [Required]
        public int Id { get; set; }

        [Required(ErrorMessage = "اسم الحلقة مطلوب")]
        [StringLength(30, MinimumLength = 3, ErrorMessage = "اسم الحلقة يجب أن يكون بين 3 و 30 حرفًا")]
        public string Name { get; set; }
        [Required(ErrorMessage = "فترة الحلقة مطلوبة")]
        public string Period { get; set; }
        [Required(ErrorMessage = "يجب اختيار المعلمة")]
        public string TeacherName { get; set; }

        [Required(ErrorMessage = " يجب اختيار المسارات التابعة لهده الحلقة")]
        public List<PathDto> Paths { get; set; } = new();

        [Required(ErrorMessage = "يجب اختيار المنهاج")]
        public List<ManhajDto> Manhajs { get; set; } = new();
        [Required(ErrorMessage = "يجب ادخال الطلاب التابعين لهده الحلقة")]
        public decimal AverageAttendancePercentage { get; set; }  
        public int TotalMemorizedPages { get; set; }

        public List<StudentDto> Students { get; set; } = new();
    }
}
