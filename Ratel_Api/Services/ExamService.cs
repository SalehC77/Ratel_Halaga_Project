//using AlqudsProject.Data;

//using Microsoft.EntityFrameworkCore;
//using Ratel_Api.ApiResponse;
//using Ratel_Api.Data;
//using Ratel_Api.Dto.Exams;
//using Ratel_Api.Entities;
//using Ratel_Api.Helpers;
//using Ratel_Api.Interfaces;

//namespace AlqudsProject.Services
//{
//    public class ExamService : IExamService
//    {
//        private readonly ApplicationDbContext _context;
//        private readonly ILogger<ExamService> _logger;


//        public ExamService(ApplicationDbContext context,ILogger<ExamService> logger)
//        {
//            _context = context;
//            _logger = logger;
//        }

//        public async Task<ApiResponse<IEnumerable<ExamEntryRowDto>>> PrepareExamEntriesAsync(int halaqaId, DateTime? selectedDate, string examType)
//        {
//            _logger.LogInformation("Preparing exam entries for Halaqa {HalaqaId} on {Date} with type {ExamType}",
//           halaqaId, selectedDate ?? DateTime.Today, examType);
//            var students = await _context.Students
//                .Where(s => s.HalaqaId == halaqaId)
//                .Select(s => new ExamEntryRowDto
//                {
//                    StudentId = s.StudentId,
//                    StudentName = s.Name
//                }).ToListAsync();

//            if (!students.Any())
//            {
//                _logger.LogWarning("No students found for Halaqa {HalaqaId}", halaqaId);
//                return ApiResponse<IEnumerable<ExamEntryRowDto>>.Error(System.Net.HttpStatusCode.NotFound, "No students found for this Halaqa.");


//            }
//            _logger.LogInformation("Prepared {Count} exam entries for Halaqa {HalaqaId}", students.Count, halaqaId);

//            return ApiResponse<IEnumerable<ExamEntryRowDto>>.Success(students);
//        }

//        public async Task<ApiResponse<string>> SaveExamAsync(SaveExamDto dto)
//        {
//            _logger.LogInformation("Saving exam data for Halaqa {HalaqaId}, ExamType {ExamType}, Date {Date}", dto.HalaqaId, dto.ExamType, dto.SelectedDate);
//            if (dto.Exams == null || !dto.Exams.Any())
//            {
//                _logger.LogWarning("No exam data provided for Halaqa {HalaqaId}", dto.HalaqaId);

//                return ApiResponse<string>.Error(System.Net.HttpStatusCode.BadRequest, "No exam data provided.");


//            }

//            foreach (var exam in dto.Exams)
//            {
//                if (exam.MemorizeScore.HasValue && exam.ReviewScore.HasValue)
//                {
//                    var total = exam.MemorizeScore.Value + exam.ReviewScore.Value;

//                    if (dto.ExamType == "شهري")
//                    {
//                        _context.MonthlyExams.Add(new MonthlyExam
//                        {
//                            StudentId = exam.StudentId,
//                            Date = dto.SelectedDate,
//                            MemorizeScore = exam.MemorizeScore,
//                            ReviewScore = exam.ReviewScore,
//                            TotalScore = total,
//                            Notes = exam.Notes
//                        });
//                    }
//                    else if (dto.ExamType == "نهائي")
//                    {
//                        _context.FinalExams.Add(new FinalExam
//                        {
//                            StudentId = exam.StudentId,
//                            Date = dto.SelectedDate,
//                            MemorizeScore = exam.MemorizeScore,
//                            ReviewScore = exam.ReviewScore,
//                            TotalScore = total,
//                            Notes = exam.Notes
//                        });
//                    }
//                    else
//                    {
//                        _logger.LogError("Invalid exam type {ExamType} provided for Halaqa {HalaqaId}", dto.ExamType, dto.HalaqaId);

//                        return ApiResponse<string>.Error(System.Net.HttpStatusCode.BadRequest, "Invalid exam type.");
//                    }
//                }
//                else
//                {
//                    _logger.LogWarning("Exam data incomplete for StudentId {StudentId}", exam.StudentId);
//                }
//            }

//            await _context.SaveChangesAsync();
//            _logger.LogInformation("Exam data saved successfully for Halaqa {HalaqaId}", dto.HalaqaId);

//            return ApiResponse<string>.Success("تم حفظ درجات الاختبار بنجاح");
//        }
//    }
//}
