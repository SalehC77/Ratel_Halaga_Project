using Ratel_Api.Features.Exams.ExamsDto;
using Ratel_Api.Shared.ApiResponse;
using Ratel_Api.Shared.Helpers;

public interface IExamService
{
    Task<ApiResponse<GetExamDto>> AddAsync(AddExamDto dto, CancellationToken ct = default);
    Task<ApiResponse<GetExamDto>> GetByIdAsync(int id, CancellationToken ct = default);
    Task<ApiResponse<PagedResponse<GetExamDto>>> GetAllAsync(ExamFilterDto filter, CancellationToken ct = default);

    Task<ApiResponse<string>> UpdateAsync(int id, UpdateExamDto dto, CancellationToken ct = default);

    Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken ct = default);
}
