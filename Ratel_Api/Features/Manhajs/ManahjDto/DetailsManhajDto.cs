using System.ComponentModel.DataAnnotations;

namespace Ratel_Api.Features.Manhaj.ManahjDto
{
    public class DetailsManhajDto : GetManhajDto
    {
        [Required(ErrorMessage = "يجب تحديد الحلقات المرتبطة بالمنهج")]
        public IEnumerable<int> HalaqaIds { get; set; }
    }
}