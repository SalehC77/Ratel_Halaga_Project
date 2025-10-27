using Ratel_Api.ApiResponse;
using Ratel_Api.Dto.Activities;
using Ratel_Api.Dto.ActivitiesImage;
using Ratel_Api.Dto.ExamType;

namespace Ratel_Api.Interfaces
{
    public interface IActivitiesService
    {
        Task<ApiResponse<GetActivitiesDto>> AddAsync(AddActivitiesDto dto, CancellationToken ct = default);
        Task<ApiResponse<List<GetActivitiesDto>>> GetAllAsync(CancellationToken ct = default);
        Task<ApiResponse<GetActivitiesDto>> GetByIdAsync(int id, CancellationToken ct = default);
        Task<ApiResponse<GetActivityDetailsDto>> GetDetailsAsync(int id, CancellationToken ct = default);
        Task<ApiResponse<string>> UpdateAsync(int id, UpdateActivitiesDto dto, CancellationToken ct = default);
        Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken ct = default);
    }
}
