using Ratel_Api.ApiResponse;
using Ratel_Api.Dto.DailyReviews;
using Ratel_Api.Helpers;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Ratel_Api.Interfaces
{
    public interface IDailyReviewService
    {
        Task<ApiResponse<GetDailyReviewDto>> AddAsync(AddDailyReviewDto dto, CancellationToken ct = default);

        Task<ApiResponse<PagedResponse<GetDailyReviewDto>>> GetAllAsync(
            int page = 1,
            int pageSize = 10,
            DateOnly? from = null,
            DateOnly? to = null,
            CancellationToken ct = default);

        Task<ApiResponse<GetDailyReviewDetailsDto>> GetByIdAsync(int id, CancellationToken ct = default);

        Task<ApiResponse<string>> UpdateAsync(int id, UpdateDailyReviewDto dto, CancellationToken ct = default);

        Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken ct = default);
    }
}
