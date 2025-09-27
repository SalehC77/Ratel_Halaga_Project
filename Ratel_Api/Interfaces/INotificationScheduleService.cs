using Ratel_Api.ApiResponse;
using Ratel_Api.Dto.NotificationSchedule;

namespace Ratel_Api.Interfaces
{
    public interface INotificationScheduleService
    {
        Task<ApiResponse<GetNotificationScheduleDto>> AddAsync(AddNotificationScheduleDto dto, CancellationToken ct = default);
        Task<ApiResponse<List<GetNotificationScheduleDto>>> GetAllAsync(CancellationToken ct = default);
        Task<ApiResponse<GetNotificationScheduleDto>> GetByIdAsync(int id, CancellationToken ct = default);
        Task<ApiResponse<string>> UpdateAsync(int id, UpdateNotificationScheduleDto dto, CancellationToken ct = default);
        Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken ct = default);
    }
}
