using Ratel_Api.ApiResponse;
using Ratel_Api.Dto.Halaga;

namespace Ratel_Api.Interfaces
{
    public interface IHalaqaService
    {
        Task<ApiResponse<ReturnHalaqaDto>> AddAsync(AddHalaqaDto dto, CancellationToken ct = default);

        Task<ApiResponse<IEnumerable<GetHalaqaDto>>> GetAllAsync(CancellationToken ct = default);

        Task<ApiResponse<GetHalaqaDto>> GetByIdAsync(int id, CancellationToken ct = default);

        Task<ApiResponse<string>> UpdateAsync(int id, UpdateHalaqaDto dto, CancellationToken ct = default);

        Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken ct = default);
        Task<ApiResponse<DetailsHalaqaDto>> DetailsAsync(int id, CancellationToken ct = default);
        Task<ApiResponse<bool>> HalaqaExistsAsync(int id, CancellationToken ct = default);
    }
}
