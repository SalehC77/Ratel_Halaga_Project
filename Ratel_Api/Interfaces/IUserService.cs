using Ratel_Api.ApiResponse;
using Ratel_Api.Dto.Users;
using Ratel_Api.Helpers;

namespace Ratel_Api.Interfaces
{
    public interface IUserService
    {
        Task<ApiResponse<ReturnUserDto>> AddAsync(AddUserDto dto, CancellationToken ct = default);
        //Task<ApiResponse<ReturnUserDto>> UpdateAsync(string id, UpdateUserDto dto, CancellationToken ct = default);
        Task<ApiResponse<bool>> DeleteAsync(string id, CancellationToken ct = default);
        Task<ApiResponse<PagedResponse<GetUserDto>>> GetAllAsync(
        string? name = null,
        int page = 1,
        int pageSize = 10,
        CancellationToken ct = default);
        Task<ApiResponse<GetUserDto>> GetByIdAsync(string id, CancellationToken ct = default);
        //Task<ApiResponse<UserDetailsDto>> DetailsAsync(string id, CancellationToken ct = default);
    }

}
