using Ratel_Api.ApiResponse;
using Ratel_Api.Dto.ExamType;
using Ratel_Api.Dto.MistakeType;

namespace Ratel_Api.Interfaces
{
    public interface IExamTypeService
    {
        Task<ApiResponse<GetExamTypeDto>> AddAsync(AddExamTypeDto dto, CancellationToken ct = default);
        Task<ApiResponse<List<GetExamTypeDto>>> GetAllAsync(CancellationToken ct = default);
        Task<ApiResponse<GetExamTypeDto>> GetByIdAsync(int id, CancellationToken ct = default);
        Task<ApiResponse<string>> UpdateAsync(int id, UpdateExamTypeDto dto, CancellationToken ct = default);
        Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken ct = default);
    }
}
