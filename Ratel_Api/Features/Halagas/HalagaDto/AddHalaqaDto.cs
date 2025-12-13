using System.ComponentModel.DataAnnotations;

namespace Ratel_Api.Features.Halagas.HalagaDto
{
    public class AddHalaqaDto
    {

        [Required(ErrorMessage = "اسم الحلقة مطلوب")]
        [StringLength(30, MinimumLength = 3, ErrorMessage = "اسم الحلقة يجب أن يكون بين 3 و 30 حرفًا")]
        public string Name { get; set; }

        [Required(ErrorMessage = "حالة الحلقة مطلوبة")]
        public HalaqaStatus Status { get; set; }
        public int Capacity { get; set; }

        [Required(ErrorMessage = "يجب اختيار المعلمة")]
        public int TeacherID { get; set; }
        public int? PathID { get; set; }
        public int? ManhajID { get; set; }

        [Required(ErrorMessage = "فترة الحلقة مطلوبة")]
        public string Period { get; set; }

       [Required(ErrorMessage = "يجب اختيار المسار")]
        public List<int> SelectedPathIds { get; set; } = new List<int>();
        [Required(ErrorMessage = "يجب اختيار المنهج")]
        public List<int> SelectedManhajIds { get; set; } = new List<int>();
    }
}
