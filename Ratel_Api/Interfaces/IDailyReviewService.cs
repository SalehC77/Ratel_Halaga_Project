using Ratel_Api.ApiResponse;
using Ratel_Api.Dto.DailyMemorization;
using Ratel_Api.Dto.DailyReview;
using Ratel_Api.Entities;
using Ratel_Api.Helpers;

namespace Ratel_Api.Interfaces
{
    public interface  IDailyReviewService
    {
        Task<ApiResponse<DailyReview>> AddAsync(AddDailyReviewDto dto, CancellationToken ct = default);
        Task<ApiResponse<DailyReview>> UpdateAsync(UpdateDailyReviewDto dto, CancellationToken ct = default);
        Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken ct = default);
        Task<ApiResponse<PaginatedResult<ShowDailyReviewDto>>> GetAllAsync(int studentId, int page = 1, int pageSize = 10, CancellationToken ct = default);
        Task<ApiResponse<List<ShowDailyReviewDto>>> GetLastReviewAsync(int studentId, int count = 1, CancellationToken ct = default);
    }
}
