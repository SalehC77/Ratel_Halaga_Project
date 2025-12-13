using Ratel_Api.Features.Manhaj.ManahjDto;
using Ratel_Api.Features.Manhajs.ManahjDto;
using Ratel_Api.Shared.ApiResponse;
using Ratel_Api.Shared.Helpers;

namespace Ratel_Api.Features.Manhaj
{
    public interface IManhajService
    {
        Task<ApiResponse<GetManhajDto>> AddAsync(
                   AddManhajDto dto,

                   CancellationToken ct = default);

        Task<ApiResponse<PagedResponse<GetAllManhajDto>>> GetAllAsync(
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
