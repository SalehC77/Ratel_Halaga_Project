using System.ComponentModel.DataAnnotations;

namespace Ratel_Api.Dto.Auth
{
    public class ForgotPasswordDto
    {
        [Required, EmailAddress]
        public string Email { get; set; }
    }
}
