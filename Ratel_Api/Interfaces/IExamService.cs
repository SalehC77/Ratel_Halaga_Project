using Ratel_Api.ApiResponse;
using Ratel_Api.Dto.Exams;
using Ratel_Api.Dto.Student;
using Ratel_Api.Helpers;

namespace Ratel_Api.Interfaces
{
    public interface IExamService
    {

        Task<ApiResponse<ReturnExamDto>> AddExamAsync(AddExamDto dto, CancellationToken ct = default);
        Task<ApiResponse<string>> UpdateAsync(int id, UpdateExamDto dto, CancellationToken ct = default);
        Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken ct = default);
        Task<ApiResponse<PagedResponse<ReturnExamDto>>> GetAllAsync(CancellationToken ct = default);
        Task<ApiResponse<ReturnExamDto>> GetByIdAsync(int id, CancellationToken ct = default);
        Task<ApiResponse<ReturnExamDto>> AddExamByTeacherMobileAsync(AddExamDto dto, string teacherUserId, CancellationToken ct = default);
    }
}
