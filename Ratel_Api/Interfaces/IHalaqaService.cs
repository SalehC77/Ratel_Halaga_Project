using Ratel_Api.ApiResponse;
using Ratel_Api.Dto.Halaga;
using Ratel_Api.Helpers;

namespace Ratel_Api.Interfaces
{
    public interface IHalaqaService
    {
        Task<ApiResponse<ReturnHalaqaDto>> AddAsync(AddHalaqaDto dto, CancellationToken ct = default);

        Task<ApiResponse<PaginatedResult<GetHalaqaDto>>> GetAllAsync(
            string? name = null,
            int? academicYearId = null,
            int page = 1,
            int pageSize = 10,
            CancellationToken ct = default);
        Task<ApiResponse<GetHalaqaDto>> GetByIdAsync(int id, CancellationToken ct = default);

        Task<ApiResponse<string>> UpdateAsync(int id, UpdateHalaqaDto dto, CancellationToken ct = default);

        Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken ct = default);
        Task<ApiResponse<DetailsHalaqaDto>> DetailsAsync(int id, CancellationToken ct = default);

        Task<ApiResponse<string>> ChangeManhajAsync(int id, int manhajId, CancellationToken ct = default);
        Task<ApiResponse<string>> AssignTeacherAsync(int id, int teacherId, CancellationToken ct = default);
        Task<ApiResponse<string>> RemoveTeacherAsync(int id, CancellationToken ct = default);
        Task<ApiResponse<string>> AssignStudentsAsync(int id, List<int> studentIds, CancellationToken ct = default);
        Task<ApiResponse<string>> RemoveStudentAsync(int id, int studentId, CancellationToken ct = default);
    }
}
