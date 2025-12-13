using Ratel_Api.Features.NotificationSchedules.NotificationScheduleDto;
using Ratel_Api.Shared.ApiResponse;

namespace Ratel_Api.Features.NotificationSchedules
{
    public interface INotificationScheduleService
    {
        Task<ApiResponse<GetNotificationScheduleDto>> AddAsync(AddNotificationScheduleDto dto, CancellationToken ct = default);
        Task<ApiResponse<string>> UpdateAsync(int id, UpdateNotificationScheduleDto dto, CancellationToken ct = default);
        Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken ct = default);
        Task<ApiResponse<GetNotificationScheduleDto>> GetCurrentAsync(CancellationToken ct = default);
    }
}
