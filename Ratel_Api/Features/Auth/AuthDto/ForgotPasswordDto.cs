using System.ComponentModel.DataAnnotations;

namespace Ratel_Api.Features.Auth.AuthDto
{
    public class ForgotPasswordDto
    {
        [Required, EmailAddress]
        public string Email { get; set; }
    }
}
