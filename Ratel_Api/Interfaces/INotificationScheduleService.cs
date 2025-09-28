using Ratel_Api.ApiResponse;
using Ratel_Api.Dto.NotificationSchedule;
using System.Security.Claims;

namespace Ratel_Api.Interfaces
{
    public interface INotificationScheduleService
    {
        Task<ApiResponse<GetNotificationScheduleDto>> AddAsync(AddNotificationScheduleDto dto, ClaimsPrincipal user, CancellationToken ct = default);
        Task<ApiResponse<string>> UpdateAsync(int id, UpdateNotificationScheduleDto dto, CancellationToken ct = default);
        Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken ct = default);
        Task<ApiResponse<GetNotificationScheduleDto>> GetCurrentAsync(CancellationToken ct = default);
    }
}
