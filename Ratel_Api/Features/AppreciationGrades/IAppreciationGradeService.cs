using Ratel_Api.Features.AppreciationGrades.AppreciationAndGradesDto;
using Ratel_Api.Shared.ApiResponse;
using Ratel_Api.Shared.Entities;
using Ratel_Api.Shared.Helpers;

public interface IAppreciationGradeService
{
    Task<ApiResponse<GetAppreciationGradeDto>> AddAsync(AddAppreciationAndGradesDto dto, CancellationToken ct = default);
    Task<ApiResponse<PagedResponse<GetAppreciationGradeDto>>> GetAllAsync(int page = 1, int pageSize = 10, CancellationToken ct = default);
    Task<ApiResponse<GetAppreciationGradeDto>> GetByIdAsync(int id, CancellationToken ct = default);
    Task<ApiResponse<string>> UpdateAsync(int id, UpdateAppreciationAndGradesDto dto, CancellationToken ct = default);
    Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken ct = default);

    Task<Appreciation?> ResolveAppreciationAsync(
        decimal finalScore,
        decimal baseScore,
        CancellationToken ct = default);
}
