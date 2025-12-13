using Ratel_Api.Features.DailyRecords.DailyRecordsDto;
using Ratel_Api.Shared.ApiResponse;
using Ratel_Api.Shared.Helpers;

namespace Ratel_Api.Features.DailyRecords
{
    public interface IDailyRecordService
    {
        Task<ApiResponse<GetDailyRecordResultDto>> AddAsync( AddDailyRecordDto dto,CancellationToken ct = default);

        Task<ApiResponse<string>> UpdateAsync(int id, UpdateDailyRecordDto dto, CancellationToken ct = default);
        Task<ApiResponse<string>> DeleteAsync(int id, DailyRecordType type, CancellationToken ct = default);

        Task<ApiResponse<GetDailyRecordDto>> GetByIdAsync(int id, DailyRecordType type, CancellationToken ct = default);
        Task<ApiResponse<PagedResponse<GetDailyRecordDto>>> GetAllAsync(DailyRecordFilterDto filter, CancellationToken ct = default);
    }
}
