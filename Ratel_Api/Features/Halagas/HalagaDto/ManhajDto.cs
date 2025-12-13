using System.ComponentModel.DataAnnotations;

namespace Ratel_Api.Features.Halagas.HalagaDto
{
    public class ManhajDto
    {
        public int ManhajId { get; set; }
        [Required(ErrorMessage = "اسم المنهاج مطلوب")]
        public string Name { get; set; }
    }
}
