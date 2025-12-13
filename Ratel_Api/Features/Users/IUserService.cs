using Ratel_Api.Features.Users.Users;
using Ratel_Api.Shared.ApiResponse;
using Ratel_Api.Shared.Helpers;

namespace Ratel_Api.Features.Users
{
    public interface IUserService
    {
        Task<ApiResponse<ReturnUserDto>> AddAsync(AddUserDto dto, CancellationToken ct = default);
        Task<ApiResponse<ReturnUserDto>> UpdateAsync(int id, UpdateUserDto dto, CancellationToken ct = default);
        Task<ApiResponse<bool>> DeleteAsync(int id, CancellationToken ct = default);
        Task<ApiResponse<PagedResponse<GetUserDto>>> GetAllAsync(
        string? name = null,
        int page = 1,
        int pageSize = 10,
        CancellationToken ct = default);
        Task<ApiResponse<GetUserDto>> GetByIdAsync(int id, CancellationToken ct = default);
        Task<ApiResponse<UserDetailsDto>> DetailsAsync(int id, CancellationToken ct = default);
    }

}
