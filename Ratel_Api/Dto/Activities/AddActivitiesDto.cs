using Ratel_Api.Entities;
using System.ComponentModel.DataAnnotations;

namespace Ratel_Api.Dto.ActivitiesImage
{
    public class AddActivitiesDto
    {
        [Required(ErrorMessage = "يجب إرفاق صورة واحدة على الأقل")]
        public List<IFormFile> ImageFiles { get; set; } = new();

        [Required(ErrorMessage = "اسم النشاط مطلوب")]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public static Activity ToEntity(AddActivitiesDto dto)
        {
            return new Activity
            {
                Name = dto.Name,
                Description = dto.Description,
            };
        }
    }
}
