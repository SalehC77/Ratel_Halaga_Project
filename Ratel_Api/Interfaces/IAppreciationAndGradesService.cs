using Ratel_Api.ApiResponse;
using Ratel_Api.Dto.AppreciationAndGradesDto;
using Ratel_Api.Dto.Attendance;

namespace Ratel_Api.Interfaces
{
    public interface IAppreciationAndGradesService
    {
        Task<ApiResponse<AddAppreciationAndGradesDto>> AddAppreciationAndGradesAsync(AddAppreciationAndGradesDto dto, CancellationToken ct = default);
        Task<ApiResponse<IEnumerable<GetAppreciationAndGradesDto>>> GetAppreciationAndGradesAsync(CancellationToken ct = default);
        Task<ApiResponse<GetAppreciationAndGradesDto>> GetAppreciationAndGradesByIdAsync(int Id, CancellationToken ct = default);
        Task<ApiResponse<GetAppreciationAndGradesDto>> UpdateAppreciationAndGradesByIdAsync(GetAppreciationAndGradesDto dto, CancellationToken ct = default);
        Task<ApiResponse<string>> DeleteAppreciationAndGradesByIdAsync(int Id, CancellationToken ct = default);

    }
}
