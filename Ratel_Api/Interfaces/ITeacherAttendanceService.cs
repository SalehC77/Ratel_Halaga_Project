using Ratel_Api.ApiResponse;
using Ratel_Api.Dto.Attendance;
using Ratel_Api.Dto.StudentAttendanceDto;
using Ratel_Api.Dto.TeacherAttendance;
using Ratel_Api.Helpers;

namespace Ratel_Api.Interfaces
{
    public interface ITeacherAttendanceService
    {
        Task<ApiResponse<GetTeacherAttendanceDto>> AddTeacherAttendanceAsync(AddTeacherAttendanceDto dto, int recordedBy, CancellationToken ct = default);
        Task<ApiResponse<string>> UpdateTeacherAttendanceAsync(int id, UpdateTeacherAttendanceDto dto, CancellationToken ct = default);
        Task<ApiResponse<IEnumerable<GetTeacherAttendanceDto>>> GetTeacherAttendanceDailyAsync(DateOnly? date, CancellationToken ct = default);

        Task<ApiResponse<PaginatedResult<TeacharAttendanceStatistsDto>>> AllTeacherAttendanceStatists(int teacherId, int page = 1, int pageSize = 10, CancellationToken ct = default);
        Task<ApiResponse<decimal>> GetTeacherAttendancePercentageAsync(int teacherId, CancellationToken ct);
        Task<ApiResponse<List<AllTeachersAttendanceStatistcs>>> GetOverallTeachersAttendanceStatisticsAsync(CancellationToken ct);

    }
}
