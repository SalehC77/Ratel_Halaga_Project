using Ratel_Api.ApiResponse;
using Ratel_Api.Dto.Auth;
using Ratel_Api.Dto.Center;
using Ratel_Api.Dto.Users;
using System.Security.Claims;

namespace Ratel_Api.Interfaces
{
    public interface IAuthService
    {

        Task<ApiResponse<UserResponse>> LoginAsync(LoginDto loginDto);
        Task<ApiResponse<CurrentUserDto>> GetCurrentUserAsync(ClaimsPrincipal user, CancellationToken ct = default);


    }
}
