using Ratel_Api.ApiResponse;
using Ratel_Api.Dto.Manahj;

namespace Ratel_Api.Interfaces
{
    public interface IManhajService
    {
        Task<ApiResponse<GetManhajDto>> AddAsync(
                   AddManhajDto dto,
                   IFormFile pdfFile,
                   IFormFile imageFile,
                   CancellationToken ct = default);

        Task<ApiResponse<IEnumerable<GetManhajDto>>> GetAllAsync(CancellationToken ct = default);

        Task<ApiResponse<GetManhajDto>> GetByIdAsync(int id, CancellationToken ct = default);

        Task<ApiResponse<string>> UpdateAsync(
            int id,
            UpdateManhajDto dto,
            IFormFile pdfFile,
            IFormFile imageFile,
            CancellationToken ct = default);

        Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken ct = default);

        Task<ApiResponse<DetailsManhajDto>> DetailsAsync(int id, CancellationToken ct = default);

        Task<ApiResponse<bool>> ExistsAsync(int id, CancellationToken ct = default);
    }
}
