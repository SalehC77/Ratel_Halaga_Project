namespace Ratel_Api.Features.Auth.AuthDto
{
    public class VerifyResetCodeDto
    {
        public string Email { get; set; }
        public string Code { get; set; }
    }
}
