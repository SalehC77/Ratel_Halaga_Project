using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Ratel_Api.Features.Auth.AuthDto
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
