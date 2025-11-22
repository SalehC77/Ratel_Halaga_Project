using Ratel_Api.ApiResponse;
using Ratel_Api.Dto.Exams.TeacherExam;
using Ratel_Api.Helpers;

namespace Ratel_Api.Interfaces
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
