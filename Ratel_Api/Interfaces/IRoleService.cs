using Ratel_Api.ApiResponse;
using Ratel_Api.Dto.Roles;

namespace Ratel_Api.Interfaces
{
    public interface IRoleService
    {
        Task<ApiResponse<GetRoleDto>> AddAsync(AddRoleDto dto, CancellationToken cancellationToken = default);
        Task<ApiResponse<IEnumerable<GetRoleDto>>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<ApiResponse<GetRoleDto>> GetByIdAsync(string id, CancellationToken cancellationToken = default);
        Task<ApiResponse<string>> UpdateAsync(UpdateRoleDto dto, CancellationToken cancellationToken = default);
        Task<ApiResponse<string>> DeleteAsync(string id, CancellationToken cancellationToken = default);
    }

}
