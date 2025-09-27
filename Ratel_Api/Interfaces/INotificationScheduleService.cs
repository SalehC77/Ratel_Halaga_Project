using Ratel_Api.ApiResponse;
using Ratel_Api.Dto.NotificationSchedule;

namespace Ratel_Api.Interfaces
{
    public interface INotificationScheduleService
    {
        Task<ApiResponse<GetNotificationScheduleDto>> AddAsync(string managerUserId, AddNotificationScheduleDto dto, CancellationToken ct = default);
        Task<ApiResponse<string>> UpdateAsync(int id, UpdateNotificationScheduleDto dto, CancellationToken ct = default);
        Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken ct = default);
        Task<ApiResponse<GetNotificationScheduleDto>> GetCurrentAsync(CancellationToken ct = default); 
    }
}
