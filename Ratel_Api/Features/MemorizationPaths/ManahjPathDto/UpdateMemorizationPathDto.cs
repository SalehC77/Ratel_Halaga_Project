using Ratel_Api.Shared.Entities;
using System.ComponentModel.DataAnnotations;

namespace Ratel_Api.Features.MemorizationPaths.ManahjPathDto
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
        public void ApplyTo(MemorizationPath entity)
        {
            entity.Name = Name;
            entity.MemorizeFrom = MemorizeFrom;
            entity.MemorizeTo = MemorizeTo;
        }
    }
}
