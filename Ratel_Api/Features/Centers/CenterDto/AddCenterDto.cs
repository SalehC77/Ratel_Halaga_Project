using System.ComponentModel.DataAnnotations;

namespace Ratel_Api.Features.Centers.CenterDto
{
    public class AddCenterDto
    {
        [Required(ErrorMessage = "اسم المركز مطلوب")]
        [MaxLength(50)]
        public string CenterName { get; set; }

        [MaxLength(1000)]
        public string? LogoUrl { get; set; }

        [MaxLength(500)]
        public string? BrandColors { get; set; }

        public string? Overview { get; set; }

        [MaxLength(50)]
        public string? PhoneNumber { get; set; }

        [MaxLength(250)]
        [EmailAddress]
        public string? Email { get; set; }
    }
}

