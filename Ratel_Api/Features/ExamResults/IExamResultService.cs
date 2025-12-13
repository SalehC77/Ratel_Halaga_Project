using Ratel_Api.Features.Exams.ExamsDto.TeacherExamDto;
using Ratel_Api.Shared.ApiResponse;
using Ratel_Api.Shared.Helpers;

namespace Ratel_Api.Features.ExamResults
{
    public interface IExamResultService
    {
        Task<ApiResponse<GetStudentExamDto>> SaveMemorizationAsync(SaveStudentMemorizationExamDto dto, CancellationToken ct = default);
        Task<ApiResponse<GetStudentExamDto>> SaveManhajAsync(SaveStudentManhajExamDto dto, CancellationToken ct = default);

        Task<ApiResponse<GetStudentExamDto>> GetStudentExamAsync(int examId, int studentId, CancellationToken ct = default);

        Task<ApiResponse<PagedResponse<GetStudentExamDto>>> GetTeacherExamsAsync(
            int teacherUserId,
            int page = 1,
            int pageSize = 10,
            CancellationToken ct = default,
            bool onlyActive = true);
    }
}
