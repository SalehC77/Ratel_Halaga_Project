using Ratel_Api.Features.Auth.AuthDto;
using Ratel_Api.Features.Users.Users;
using Ratel_Api.Shared.ApiResponse;
using System.Security.Claims;

namespace Ratel_Api.Features.Auth
{
    public interface IAuthService
    {

        Task<ApiResponse<UserResponse>> LoginAsync(LoginDto loginDto);
        Task<ApiResponse<CurrentUserDto>> GetCurrentUserAsync(ClaimsPrincipal user, CancellationToken ct = default);


    }
}
