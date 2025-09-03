using Ratel_Api.ApiResponse;
using Ratel_Api.Dto.Exams;

namespace Ratel_Api.Interfaces
{
    public interface IExamService
    {
        Task<ApiResponse<IEnumerable<ExamEntryRowDto>>> PrepareExamEntriesAsync(int halaqaId,DateTime? selectedDate,string examType);
        Task<ApiResponse<string>> SaveExamAsync(SaveExamDto dto);

    }
}
