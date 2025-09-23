using System.ComponentModel.DataAnnotations;

namespace Ratel_Api.Dto.Halaga
{
    public class PathDto
    {
        public int PathId { get; set; }
        [Required(ErrorMessage = "اسم المسار مطلوب")]
        public string Name { get; set; }
    }
}
