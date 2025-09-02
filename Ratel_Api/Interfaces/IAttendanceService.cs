using Ratel_Api.ApiResponse;
using Ratel_Api.Dto.Attendance;

namespace Ratel_Api.Interfaces
{
    public interface IAttendanceService
    {
        Task<ApiResponse<GetStudentEvaluationDto>> AddStudentEvaluationAsync(AddStudentEvaluationDto dto, CancellationToken ct = default);
        Task<ApiResponse<string>> UpdateStudentEvaluationAsync(int id, UpdateStudentEvaluationDto dto, CancellationToken ct = default);
        Task<ApiResponse<GetStudentEvaluationDto>> GetStudentEvaluationAsync(int id, CancellationToken ct = default);
        Task<ApiResponse<IEnumerable<GetStudentEvaluationDto>>> GetStudentsDailyAsync(int halaqaId, DateTime? date, CancellationToken ct = default);

        Task<ApiResponse<GetTeacherAttendanceDto>> AddTeacherAttendanceAsync(AddTeacherAttendanceDto dto, int recordedBy, CancellationToken ct = default);
        Task<ApiResponse<string>> UpdateTeacherAttendanceAsync(int id, UpdateTeacherAttendanceDto dto, CancellationToken ct = default);
        Task<ApiResponse<IEnumerable<GetTeacherAttendanceDto>>> GetTeacherDailyAsync(DateTime? date, CancellationToken ct = default);
    }
}
