using Ratel_Api.ApiResponse;
using Ratel_Api.Dto.DailyRecords;
using Ratel_Api.enums;
using Ratel_Api.Helpers;

namespace Ratel_Api.Interfaces
{
    public interface IDailyRecordService
    {
        Task<ApiResponse<GetDailyRecordDto>> AddAsync(AddDailyRecordDto dto, CancellationToken ct = default);
        Task<ApiResponse<GetDailyRecordDto>> UpdateAsync(int id, UpdateDailyRecordDto dto, CancellationToken ct = default);
        Task<ApiResponse<string>> DeleteAsync(int id, DailyRecordType type, CancellationToken ct = default);

        Task<ApiResponse<GetDailyRecordDto>> GetByIdAsync(int id, DailyRecordType type, CancellationToken ct = default);
        Task<ApiResponse<PagedResponse<GetDailyRecordDto>>> GetAllAsync(DailyRecordFilterDto filter, CancellationToken ct = default);
    }
}
