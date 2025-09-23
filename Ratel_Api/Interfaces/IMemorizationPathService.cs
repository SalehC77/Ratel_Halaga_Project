using Ratel_Api.ApiResponse;
using Ratel_Api.Dto.ManahjPath;
using Ratel_Api.Helpers;

namespace Ratel_Api.Interfaces
{
    public interface IMemorizationPathService
    {
        Task<ApiResponse<GetMemorizationPathDto>> AddAsync(AddMemorizationPathDto dto, CancellationToken ct = default);
        Task<ApiResponse<PaginatedResult<GetMemorizationPathDto>>> GetAllAsync(string? nameFilter, int page = 1, int pageSize = 10, CancellationToken ct = default);
        
            Task<ApiResponse<GetMemorizationPathDto>> GetByIdAsync(int id, CancellationToken ct = default);
        Task<ApiResponse<string>> UpdateAsync(UpdateMemorizationPathDto dto, CancellationToken ct = default);
        Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken ct = default);
        Task<ApiResponse<DetailsMemorizationPathDto>> DetailsAsync(int id, CancellationToken ct = default);

    }

}
