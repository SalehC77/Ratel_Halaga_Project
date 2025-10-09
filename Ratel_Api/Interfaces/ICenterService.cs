using Ratel_Api.ApiResponse;
using Ratel_Api.Dto.Center;

namespace Ratel_Api.Interfaces
{
    public interface ICenterService
    {
        Task<ApiResponse<string>> AddAsync(AddCenterDto dto, CancellationToken ct = default);
    }
}
