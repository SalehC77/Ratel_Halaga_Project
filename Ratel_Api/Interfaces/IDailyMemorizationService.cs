using Microsoft.EntityFrameworkCore;
using Ratel_Api.ApiResponse;
using Ratel_Api.Dto.DailyMemorizations;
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
        Task<ApiResponse<PagedResponse<ShowDailyMemorizationDto>>> GetAllAsync(int studentId, int page = 1, int pageSize = 10, CancellationToken ct = default);
        Task<ApiResponse<PagedResponse<ShowDailyMemorizationDto>>> GetLastMemorizationAsync(int studentId, int page = 1,int pageSize=10, CancellationToken ct = default);
    }
}
