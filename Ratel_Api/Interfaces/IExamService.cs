using Ratel_Api.ApiResponse;
using Ratel_Api.Dto.Exams;
using Ratel_Api.Helpers;

namespace Ratel_Api.Interfaces
{
    public interface IExamService
    {
        Task<ApiResponse<GetExamDto>> AddAsync(AddExamDto dto, CancellationToken ct = default);
        Task<ApiResponse<GetExamDto>> UpdateAsync(int id, UpdateExamDto dto, CancellationToken ct = default);
        Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken ct = default);
        Task<ApiResponse<GetExamDto>> GetByIdAsync(int id, CancellationToken ct = default);
        Task<ApiResponse<PagedResponse<GetExamDto>>> GetAllAsync(ExamFilterDto filter, CancellationToken ct = default);
    }
}
