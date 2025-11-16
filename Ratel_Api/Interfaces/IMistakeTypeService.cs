using Ratel_Api.ApiResponse;
using Ratel_Api.Dto.MistakeTypes;
using Ratel_Api.Helpers;


namespace Ratel_Api.Interfaces
{
    public interface IMistakeTypeService
    {
        Task<ApiResponse<GetMistakeTypeDto>> AddAsync(AddMistakeTypeDto dto, CancellationToken ct = default);
        Task<ApiResponse<PagedResponse<GetMistakeTypeDto>>> GetAllAsync(int page = 1, int pageSize = 10, CancellationToken ct = default);
        Task<ApiResponse<GetMistakeTypeDto>> GetByIdAsync(int id, CancellationToken ct = default);
        Task<ApiResponse<string>> UpdateAsync(int id, UpdateMistakeTypeDto dto, CancellationToken ct = default);
        Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken ct = default);
    }
}
