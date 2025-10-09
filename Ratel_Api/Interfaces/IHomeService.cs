using Ratel_Api.ApiResponse;
using Ratel_Api.Dto.Home;

namespace Ratel_Api.Interfaces
{
    public interface IHomeService
    {
        Task<ApiResponse<HomeSummaryDto>> GetSummaryAsync(CancellationToken ct = default);
    }
}
