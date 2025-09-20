using Ratel_Api.ApiResponse;
using Ratel_Api.Dto.Auth;

namespace Ratel_Api.Interfaces
{
    public interface IAuthService
    {

        Task<ApiResponse<UserResponse>> LoginAsync(LoginDto loginDto);

    }
}
