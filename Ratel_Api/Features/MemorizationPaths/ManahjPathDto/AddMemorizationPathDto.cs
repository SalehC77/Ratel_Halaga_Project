using Ratel_Api.Shared.Entities;
using System.ComponentModel.DataAnnotations;

namespace Ratel_Api.Features.MemorizationPaths.ManahjPathDto
{
    public class AddMemorizationPathDto
    {
        [Required(ErrorMessage = "Name is required")]
        [StringLength(150, ErrorMessage = "Name cannot exceed 150 characters")]
        public string Name { get; set; }

        [Required(ErrorMessage = "MemorizeFrom is required")]
        [StringLength(50, ErrorMessage = "MemorizeFrom cannot exceed 50 characters")]
        public string MemorizeFrom { get; set; }

        [Required(ErrorMessage = "MemorizeTo is required")]
        [StringLength(50, ErrorMessage = "MemorizeTo cannot exceed 50 characters")]
        public string MemorizeTo { get; set; }
        public MemorizationPath ToEntity() => new MemorizationPath
        {
            Name = Name,
            MemorizeFrom = MemorizeFrom,
            MemorizeTo = MemorizeTo
        };
    }
}
