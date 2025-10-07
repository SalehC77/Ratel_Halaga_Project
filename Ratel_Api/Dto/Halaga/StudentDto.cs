using System.ComponentModel.DataAnnotations;

namespace Ratel_Api.Dto.Halaga
{

    public class StudentDto
    {
        public int StudentId { get; set; }
        [Required(ErrorMessage = "اسم الطالب مطلوب")]
        public string Name { get; set; }
    }
}
