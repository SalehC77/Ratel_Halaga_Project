using Ratel_Api.ApiResponse;
using Ratel_Api.ApiResponse;
using Ratel_Api.Dto.DailyMemorizations;
using Ratel_Api.Helpers;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;


namespace Ratel_Api.Interfaces
{
    public interface IDailyMemorizationService
    {
        Task<ApiResponse<GetDailyMemorizationDto>> AddAsync(AddDailyMemorizationDto dto, CancellationToken ct = default);
        Task<ApiResponse<PagedResponse<GetDailyMemorizationDto>>> GetAllAsync(int page = 1, int pageSize = 10, int? studentId = null, DateTime? from = null, DateTime? to = null, CancellationToken ct = default);
        Task<ApiResponse<GetDailyMemorizationDetailsDto>> GetByIdAsync(int id, CancellationToken ct = default);
        Task<ApiResponse<string>> UpdateAsync(int id, UpdateDailyMemorizationDto dto, CancellationToken ct = default);
        Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken ct = default);
    }
}