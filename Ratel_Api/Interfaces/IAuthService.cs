using Ratel_Api.ApiResponse;
using Ratel_Api.Dto.Auth;

namespace Ratel_Api.Interfaces
{
    public interface IAuthService
    {

        Task<ApiResponse<UserResponse>> LoginAsync(LoginDto loginDto);
        Task<ApiResponse<string>> SendResetCodeAsync(ForgotPasswordDto model);
        Task<ApiResponse<string>> RegisterAsync(RegisterDto model);
        Task<ApiResponse<string>> VerifyResetCodeAsync(VerifyResetCodeDto dto);
        Task<ApiResponse<string>> ResetPasswordAsync(ResetPasswordDto dto);
    }
}
