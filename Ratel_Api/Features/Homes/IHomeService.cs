using Ratel_Api.Features.Homes.HomeDto;
using Ratel_Api.Shared.ApiResponse;

namespace Ratel_Api.Features.Homes
{
    public interface IHomeService
    {
        Task<ApiResponse<HomeSummaryDto>> GetSummaryAsync(CancellationToken ct = default);
    }
}
