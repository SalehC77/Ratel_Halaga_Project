using Ratel_Api.Features.StudentAttendance.StudentAttendanceDto;
using Ratel_Api.Shared.ApiResponse;
using Ratel_Api.Shared.Helpers;

namespace Ratel_Api.Features.StudentAttendances
{
    public interface IStudentAttendanceService
    {
        Task<ApiResponse<List<GetStudentAttendanceDto>>> AddStudentAttendanceAsync(List<AddStudentAttendanceDto> dtoList, CancellationToken ct = default);
        Task<ApiResponse<List<GetStudentAttendanceDto>>> UpdateStudentAttendanceAsync(List<GetStudentAttendanceDto> dtoList, CancellationToken ct = default);

        Task<ApiResponse<List<HalaqaOverallStatisticsDto>>> GetOverallHalaqasAttendanceStatisticsAsync(CancellationToken ct);

        Task<ApiResponse<List<StudentAttendancePercentageDto>>> GetStudentsAttendancePercentageAsync(int halaqaId, string? orderBy, CancellationToken ct);

        Task<ApiResponse<decimal>> GetStudentAttendancePercentageByStudentIdAsync(int studentId, CancellationToken ct);

        Task<ApiResponse<PagedResponse<AttendanceDailyCountsDto>>> AllHalaqaAttendanceStatists(int halaqaId, DailyStatisticsFilterDto filters, CancellationToken ct);
        Task<ApiResponse<List<GetStudentAttendanceDto>>> GetExistingAttendanceForShowOrEditAsync(int halaqaId, DateTime? date, CancellationToken ct);
        Task<ApiResponse<IEnumerable<GetStudentAttendanceDto>>> GetHalaqaAttendanceByPeroidAsync(int halaqaId, string period, CancellationToken ct = default);
    }
}
