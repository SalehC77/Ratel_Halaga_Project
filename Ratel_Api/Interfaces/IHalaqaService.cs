using Ratel_Api.ApiResponse;
using Ratel_Api.Dto.Halaga;
using Ratel_Api.Helpers;

namespace Ratel_Api.Interfaces
{
    public interface IHalaqaService
    {
        Task<ApiResponse<ReturnHalaqaDto>> AddAsync(AddHalaqaDto dto, CancellationToken ct = default);

        Task<ApiResponse<PaginatedResult<GetHalaqaDto>>> GetAllAsync(
            string? name = null,
            int? academicYearId = null,
            int? teacherId = null,
            int page = 1,
            int pageSize = 10,
            CancellationToken ct = default);
        Task<ApiResponse<GetHalaqaDto>> GetByIdAsync(int id, CancellationToken ct = default);

        Task<ApiResponse<string>> UpdateAsync(int id, UpdateHalaqaDto dto, CancellationToken ct = default);

        Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken ct = default);
        Task<ApiResponse<DetailsHalaqaDto>> DetailsAsync(int id, CancellationToken ct = default);

       
    }
}
