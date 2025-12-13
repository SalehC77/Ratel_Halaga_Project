using Ratel_Api.Features.Centers.CenterDto;
using Ratel_Api.Shared.ApiResponse;

namespace Ratel_Api.Features.Centers
{
    public interface ICenterService
    {
        Task<ApiResponse<string>> AddAsync(AddCenterDto dto, CancellationToken ct = default);
    }
}
