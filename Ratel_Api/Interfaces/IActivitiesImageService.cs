using Ratel_Api.ApiResponse;
using Ratel_Api.Dto.ActivitiesImage;
using Ratel_Api.Dto.ExamType;

namespace Ratel_Api.Interfaces
{
    public interface IActivitiesImageService
    {
        Task<ApiResponse<GetActivitiesImageDto>> AddAsync(AddActivitiesImageDto dto, CancellationToken ct = default);
        Task<ApiResponse<List<GetActivitiesImageDto>>> GetAllAsync(CancellationToken ct = default);
        Task<ApiResponse<GetActivitiesImageDto>> GetByIdAsync(int id, CancellationToken ct = default);
        Task<ApiResponse<string>> UpdateAsync(int id, UpdateActivitiesImageDto dto, CancellationToken ct = default);
        Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken ct = default);
    }
}
