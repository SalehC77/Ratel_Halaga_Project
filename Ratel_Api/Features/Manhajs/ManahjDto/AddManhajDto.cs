using System.ComponentModel.DataAnnotations;

namespace Ratel_Api.Features.Manhaj.ManahjDto
{
    public class AddManhajDto
    {
        [Required(ErrorMessage = "اسم المنهج مطلوب")]
        [StringLength(200, ErrorMessage = "اسم المنهج لا يمكن أن يتجاوز 200 حرف")]
        public string Name { get; set; }

        [Required(ErrorMessage = "اسم المؤلف مطلوب")]
        [StringLength(150, ErrorMessage = "اسم المؤلف لا يمكن أن يتجاوز 150 حرف")]
        public string AuthorName { get; set; }

        [Required(ErrorMessage = "الجمهور المستهدف مطلوب")]
        [StringLength(300, ErrorMessage = "الجمهور المستهدف لا يمكن أن يتجاوز 300 حرف")]
        public string TargetAudionce { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "عدد الدروس يجب أن يكون أكبر من صفر")]
        public int NumberOfLessons { get; set; }

        [Required(ErrorMessage = "الأهداف مطلوبة")]
        [StringLength(1000, ErrorMessage = "الأهداف لا يمكن أن تتجاوز 1000 حرف")]
        public string Goals { get; set; }

        [Required(ErrorMessage ="pdf المنهج مطلوب")]
        [DataType(DataType.Upload)]
        public IFormFile PdfFile { get; set; }
        [Required(ErrorMessage = " صورة المنهج مطلوب")]
        [DataType(DataType.Upload)]
        public IFormFile? ImageFile { get; set; }


    }
}
