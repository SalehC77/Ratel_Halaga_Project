using System.ComponentModel.DataAnnotations;

namespace Ratel_Api.Dto.Halaga
{
    public class ManhajDto
    {
        public int ManhajId { get; set; }
        [Required(ErrorMessage = "اسم المنهاج مطلوب")]
        public string Name { get; set; }
    }
}
