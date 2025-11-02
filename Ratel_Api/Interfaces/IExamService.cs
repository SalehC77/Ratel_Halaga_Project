using Ratel_Api.ApiResponse;
using Ratel_Api.Dto.Exams;
using Ratel_Api.Dto.Student;

namespace Ratel_Api.Interfaces
{
    public interface IExamService
    {
        //Task<ApiResponse<IEnumerable<ExamEntryRowDto>>> PrepareExamEntriesAsync(int halaqaId,DateTime? selectedDate,string examType);
        //Task<ApiResponse<string>> SaveExamAsync(SaveExamDto dto);
        Task<ApiResponse<ReturnExamDto>> AddExamAsync(AddExamDto dto, CancellationToken ct = default);
        Task<ApiResponse<string>> UpdateAsync(int id, UpdateExamDto dto, CancellationToken ct = default);
        Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken ct = default);
        Task<ApiResponse<IEnumerable<ReturnExamDto>>> GetAllAsync(CancellationToken ct = default);
        Task<ApiResponse<ReturnExamDto>> GetByIdAsync(int id, CancellationToken ct = default);
        Task<ApiResponse<ReturnExamDto>> AddExamByTeacherMobileAsync(AddExamDto dto, string teacherUserId, CancellationToken ct = default);
    }
}
