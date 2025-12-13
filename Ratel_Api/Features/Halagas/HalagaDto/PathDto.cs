using System.ComponentModel.DataAnnotations;

namespace Ratel_Api.Features.Halagas.HalagaDto
{
    public class PathDto
    {
        public int PathId { get; set; }
        [Required(ErrorMessage = "اسم المسار مطلوب")]
        public string Name { get; set; }
    }
}
