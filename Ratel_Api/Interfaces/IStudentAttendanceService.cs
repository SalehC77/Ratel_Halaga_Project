using Ratel_Api.ApiResponse;
using Ratel_Api.Dto.Attendance;
using Ratel_Api.Dto.StudentAttendanceDto;
using Ratel_Api.Entities;
using Ratel_Api.Helpers;

namespace Ratel_Api.Interfaces
{
    public interface IStudentAttendanceService
    {
        Task<ApiResponse<List<GetStudentAttendanceDto>>> AddStudentAttendanceAsync(List<AddStudentAttendanceDto> dtoList, CancellationToken ct = default);
        Task<ApiResponse<List<GetStudentAttendanceDto>>> UpdateStudentAttendanceAsync(List<GetStudentAttendanceDto> dtoList, CancellationToken ct = default);
        //Task<ApiResponse<List<AttendanceDailyCountsDto>>> GetDailyAttendanceStatisticsAsync(int halaqaId, DateOnly? startDate, DateOnly? endDate, CancellationToken ct);

        Task<ApiResponse<List<HalaqaOverallStatisticsDto>>> GetOverallHalaqasAttendanceStatisticsAsync(CancellationToken ct);

        Task<ApiResponse<List<StudentAttendancePercentageDto>>> GetStudentsAttendancePercentageAsync(int halaqaId, CancellationToken ct);

        Task<ApiResponse<decimal>> GetStudentAttendancePercentageByStudentIdAsync(int studentId, CancellationToken ct);

        Task<ApiResponse<PaginatedResult<AttendanceDailyCountsDto>>> AllHalaqaAttendanceStatists(int halaqaId, DailyStatisticsFilterDto filters, CancellationToken ct);
        Task<ApiResponse<List<GetStudentAttendanceDto>>> GetExistingAttendanceForShowOrEditAsync(int halaqaId, DateTime? date, CancellationToken ct);
        Task<ApiResponse<IEnumerable<GetStudentAttendanceDto>>> GetHalaqaAttendanceByPeroidAsync(int halaqaId, string period, CancellationToken ct = default);
        Task<IEnumerable<StudentAttendancePercentageDto>> GetHalaqaAttendanceStatisticsHeigetOrLowest(int halaqaId, string orderBy = "highest", int take = 5, CancellationToken ct = default);
    }
}
