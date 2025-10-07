using System.ComponentModel.DataAnnotations;

namespace Ratel_Api.Dto.ManahjPath
{
    public class UpdateMemorizationPathDto
    {
        [Required]
        public int PathId { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [StringLength(150)]
        public string Name { get; set; }

        [Required]
        [StringLength(50)]
        public string MemorizeFrom { get; set; }

        [Required]
        [StringLength(50)]
        public string MemorizeTo { get; set; }
    }
}
