using Microsoft.EntityFrameworkCore;
using Ratel_Api.ApiResponse;
using Ratel_Api.Dto.DailyMemorization;
using Ratel_Api.Dto.ManahjPath;
using Ratel_Api.Entities;
using Ratel_Api.Helpers;
using System.Net;

namespace Ratel_Api.Interfaces
{
    public interface IDailyMemorizationService
    {
        Task<ApiResponse<DailyMemorization>> AddAsync(AddDailyMemorizationDto dailyMemorizationDto , CancellationToken ct = default);
        Task<ApiResponse<DailyMemorization>> UpdateAsync(UpdateDailyMemorizationDto dailyMemorizationDto , CancellationToken ct = default);
        Task<ApiResponse<string>> DeleteAsync(int dailyMemorizationId , CancellationToken ct = default);
        Task<ApiResponse<PaginatedResult<ShowDailyMemorizationDto>>> GetAllAsync(int studentId, int page = 1, int pageSize = 10, CancellationToken ct = default);
        Task<ApiResponse<List<ShowDailyMemorizationDto>>> GetLastMemorizationAsync(int studentId, int count = 1, CancellationToken ct = default);
    }
}
