using Ratel_Api.ApiResponse;
using Ratel_Api.Dto.Manahj;
using Ratel_Api.Helpers;

namespace Ratel_Api.Interfaces
{
    public interface IManhajService
    {
        Task<ApiResponse<GetManhajDto>> AddAsync(
                   AddManhajDto dto,

                   CancellationToken ct = default);

        Task<ApiResponse<PaginatedResult<GetAllManhajDto>>> GetAllAsync(
         string? name = null,
         string? authorName = null,
         int page = 1,
         int pageSize = 10,
         CancellationToken ct = default);

        Task<ApiResponse<GetManhajDto>> GetByIdAsync(int id, CancellationToken ct = default);

        Task<ApiResponse<string>> UpdateAsync(
            int id,
            UpdateManhajDto dto,
            CancellationToken ct = default);

        Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken ct = default);

        Task<ApiResponse<DetailsManhajDto>> DetailsAsync(int id, CancellationToken ct = default);

    }
}
