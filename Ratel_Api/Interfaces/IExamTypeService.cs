using Ratel_Api.ApiResponse;
using Ratel_Api.Dto.ExamTypes;
using Ratel_Api.Dto.MistakeType;
using Ratel_Api.Helpers;

namespace Ratel_Api.Interfaces
{
    public interface IExamTypeService
    {
        Task<ApiResponse<GetExamTypeDto>> AddAsync(AddExamTypeDto dto, CancellationToken ct = default);
        Task<ApiResponse<PagedResponse<GetExamTypeDto>>> GetAllAsync(int page = 1, int pageSize = 10, CancellationToken ct = default);
        Task<ApiResponse<GetExamTypeDto>> GetByIdAsync(int id, CancellationToken ct = default);
        Task<ApiResponse<string>> UpdateAsync(int id, UpdateExamTypeDto dto, CancellationToken ct = default);
        Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken ct = default);
    }
}
