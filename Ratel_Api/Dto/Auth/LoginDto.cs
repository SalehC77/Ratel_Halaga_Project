using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Ratel_Api.Dto.Auth
{
    public class LoginDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        [PasswordPropertyText(true)]
        public string Password { get; set; }
        public string RoleType { get; set; }

    }
}
