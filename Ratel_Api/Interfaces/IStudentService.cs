using Ratel_Api.ApiResponse;
using Ratel_Api.Dto.Halaga;
using Ratel_Api.Dto.Student;
using Ratel_Api.Helpers;

namespace Ratel_Api.Interfaces
{
    public interface IStudentService
    {
        Task<ApiResponse<ReturnStudentDto>> AddAsync(AddStudentDto dto, CancellationToken ct = default);
        Task<ApiResponse<string>> UpdateAsync(int id, UpdateStudentDto dto, CancellationToken ct = default);
        Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken ct = default);
        Task<ApiResponse<PagedResponse<GetStudentDto>>> GetAllAsync(CancellationToken ct = default);
        Task<ApiResponse<GetStudentDto>> GetByIdAsync(int id, CancellationToken ct = default);
        Task<ApiResponse<StudentDetailsDto>> GetDetailsAsync(int id, CancellationToken ct = default);
        Task<ApiResponse<string>> ChangeHalaqa(int id,int halagaId, CancellationToken ct = default);
        Task<ApiResponse<GetHalaqaDto>> GetHalaqa(int id, CancellationToken ct = default);
    }
}
