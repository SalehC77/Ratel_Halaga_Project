using Ratel_Api.Dto.StudentsDto;
using Ratel_Api.Shared.ApiResponse;
using Ratel_Api.Shared.Helpers;

namespace Ratel_Api.Features.Students
{
    public interface IStudentService
    {
        Task<ApiResponse<ReturnStudentDto>> AddAsync(AddStudentDto dto, CancellationToken ct = default);
        Task<ApiResponse<string>> UpdateAsync(int id, UpdateStudentDto dto, CancellationToken ct = default);
        Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken ct = default);
        Task<ApiResponse<PagedResponse<GetStudentDto>>> GetAllAsync(int page = 1,int pageSize = 10, CancellationToken ct = default);
        Task<ApiResponse<GetStudentDto>> GetByIdAsync(int id, CancellationToken ct = default);
        Task<ApiResponse<StudentDetailsDto>> GetDetailsAsync(int id, CancellationToken ct = default);

    }
}
