using AlqudsProject.Data;

using Microsoft.EntityFrameworkCore;
using Ratel_Api.ApiResponse;
using Ratel_Api.Data;
using Ratel_Api.Dto.Exams;
using Ratel_Api.Entities;
using Ratel_Api.Helpers;
using Ratel_Api.Interfaces;

namespace AlqudsProject.Services
{
    public class ExamService : IExamService
    {
        private readonly ApplicationDbContext _context;

        public ExamService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse<IEnumerable<ExamEntryRowDto>>> PrepareExamEntriesAsync(int halaqaId, DateTime? selectedDate, string examType)
        {
            var students = await _context.Students
                .Where(s => s.HalaqaId == halaqaId)
                .Select(s => new ExamEntryRowDto
                {
                    StudentId = s.StudentId,
                    StudentName = s.Name
                }).ToListAsync();

            if (!students.Any())
                return ApiResponse<IEnumerable<ExamEntryRowDto>>.Error(System.Net.HttpStatusCode.NotFound, "No students found for this Halaqa.");

            return ApiResponse<IEnumerable<ExamEntryRowDto>>.Success(students);
        }

        public async Task<ApiResponse<string>> SaveExamAsync(SaveExamDto dto)
        {
            if (dto.Exams == null || !dto.Exams.Any())
                return ApiResponse<string>.Error(System.Net.HttpStatusCode.BadRequest, "No exam data provided.");

            foreach (var exam in dto.Exams)
            {
                if (exam.MemorizeScore.HasValue && exam.ReviewScore.HasValue)
                {
                    var total = exam.MemorizeScore.Value + exam.ReviewScore.Value;

                    if (dto.ExamType == "شهري")
                    {
                        _context.MonthlyExams.Add(new MonthlyExam
                        {
                            StudentId = exam.StudentId,
                            Date = dto.SelectedDate,
                            MemorizeScore = exam.MemorizeScore,
                            ReviewScore = exam.ReviewScore,
                            TotalScore = total,
                            Notes = exam.Notes
                        });
                    }
                    else if (dto.ExamType == "نهائي")
                    {
                        _context.FinalExams.Add(new FinalExam
                        {
                            StudentId = exam.StudentId,
                            Date = dto.SelectedDate,
                            MemorizeScore = exam.MemorizeScore,
                            ReviewScore = exam.ReviewScore,
                            TotalScore = total,
                            Notes = exam.Notes
                        });
                    }
                    else
                    {
                        return ApiResponse<string>.Error(System.Net.HttpStatusCode.BadRequest, "Invalid exam type.");
                    }
                }
            }

            await _context.SaveChangesAsync();
            return ApiResponse<string>.Success("تم حفظ درجات الاختبار بنجاح");
        }
    }
}
