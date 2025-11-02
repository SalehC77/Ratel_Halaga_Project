using AutoMapper;
using Hangfire.States;
using Microsoft.EntityFrameworkCore;
using Ratel_Api.ApiResponse;
using Ratel_Api.Data;
using Ratel_Api.Dto.Exams;
using Ratel_Api.Entities;
using Ratel_Api.Helpers;
using Ratel_Api.Interfaces;
using System.Net;

namespace Ratel_Api.Services
{
    public class ExamService : IExamService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ExamService> _logger;
        private readonly IMapper _mapper;

        public ExamService(ApplicationDbContext context, ILogger<ExamService> logger, IMapper mapper)
        {
            _context = context;
            _logger = logger;
            _mapper = mapper;
        }

        public async Task<ApiResponse<ReturnExamDto>> AddExamAsync(AddExamDto dto, CancellationToken ct = default)
        {
            _logger.LogInformation("إضافة اختبار جديد للطالب {StudentId}", dto.StudentID);

            // Validate Student
            var student = await _context.Students
                .Include(s => s.Halaqa).Include(s => s.Person)
                .FirstOrDefaultAsync(s => s.StudentID == dto.StudentID, ct);
            if (student == null)
                return ApiResponse<ReturnExamDto>.Error(System.Net.HttpStatusCode.NotFound, "الطالبة غير موجودة");

            // Validate Manhaj
            var manhaj = await _context.Manhajs.FirstOrDefaultAsync(m => m.ManahjID == dto.ManhajID, ct);
            if (manhaj == null)
                return ApiResponse<ReturnExamDto>.Error(System.Net.HttpStatusCode.NotFound, "المنهج غير موجود");

            // Validate ExamType
            var examType = await _context.ExamTypes.FirstOrDefaultAsync(e => e.Id == dto.ExamTypeId, ct);
            if (examType == null)
                return ApiResponse<ReturnExamDto>.Error(System.Net.HttpStatusCode.NotFound, "نوع الاختبار غير موجود");
            // Validate User
            var User = await _context.Users.FirstOrDefaultAsync(e => e.Id == dto.UserId, ct);
            if (User == null)
                return ApiResponse<ReturnExamDto>.Error(System.Net.HttpStatusCode.NotFound, "نوع المستخدم غير موجود");

            // Create Exam entity
            var exam = _mapper.Map<Exam>(dto);
            var nextId = await _context.Exams
              .OrderByDescending(m => m.Id)
              .Select(m => m.Id)
              .FirstOrDefaultAsync(ct) + 1;
            exam.Id = nextId;
           

            decimal SumOfMistakeDegrees = 0;
            if (dto.ExamMistakes != null && dto.ExamMistakes.Any())
            {
                exam.ExamMistakes = [];
                foreach (var mistake in dto.ExamMistakes)
                {
                    if(await _context.MistakeTypes.AnyAsync(m => m.Id == mistake.MistakeTypeID))
                    {
                       
                        exam.ExamMistakes.Add(new ExamMistakes
                        {
                            ExamID = exam.Id,
                            MistakeTypeID = mistake.MistakeTypeID,
                            MistakeCount = mistake.MistakeCount
                        });
                        var Mistake = await _context.MistakeTypes.FirstOrDefaultAsync(m => m.Id == mistake.MistakeTypeID);
                        SumOfMistakeDegrees += Mistake.Degree * mistake.MistakeCount;


                    }
                    else return ApiResponse<ReturnExamDto>.Error(System.Net.HttpStatusCode.NotFound, "نوع الخطاء الذي أدخلته غير موجود");

                }
               
            }
           
            exam.StudentGrade = examType.Degree - SumOfMistakeDegrees;

            var Appreciation = await _context.AppreciationAndGrades.Include( ag => ag.Appreciation).Include(ag => ag.GradesType)
                .FirstOrDefaultAsync(ag => ag.GradesType.TypeName == "اختبار" 
            && exam.StudentGrade < ag.MaximumScore && exam.StudentGrade > ag.MinimumScore);

            exam.StudentAppreciation = Appreciation?.Appreciation?.AppreciationName;

            _context.Exams.Add(exam);
            await _context.SaveChangesAsync(ct);

            // Prepare ReturnExamDto

            var result = _mapper.Map<ReturnExamDto>(exam);
            _logger.LogInformation("تمت إضافة الاختبار بنجاح باستخدام معرف {ExamId} لـ StudentId {StudentId}", exam.Id, dto.StudentID);
            return ApiResponse<ReturnExamDto>.Success(result, "تم إضافة الاختبار بنجاح");
        }

        public async Task<ApiResponse<string>> UpdateAsync(int id, UpdateExamDto dto, CancellationToken ct = default)
        {
            _logger.LogInformation("تحديث الامتحان {ExamId}", id);

            var exam = await _context.Exams.FirstOrDefaultAsync(e => e.Id == id, ct);
            if (exam == null)
                return ApiResponse<string>.Error(System.Net.HttpStatusCode.NotFound, "الاختبار غير موجود");

            // Validate Student
            var student = await _context.Students.FirstOrDefaultAsync(s => s.StudentID == dto.StudentID, ct);
            if (student == null)
                return ApiResponse<string>.Error(System.Net.HttpStatusCode.NotFound, "الطالبة غير موجودة");

            // Validate Manhaj
            var manhaj = await _context.Manhajs.FirstOrDefaultAsync(m => m.ManahjID == dto.ManhajID, ct);
            if (manhaj == null)
                return ApiResponse<string>.Error(System.Net.HttpStatusCode.NotFound, "المنهج غير موجود");

            // Validate ExamType
            var examType = await _context.ExamTypes.FirstOrDefaultAsync(e => e.Id == dto.ExamTypeId, ct);
            if (examType == null)
                return ApiResponse<string>.Error(System.Net.HttpStatusCode.NotFound, "نوع الاختبار غير موجود");
            // Validate User
            var User = await _context.Users.FirstOrDefaultAsync(e => e.Id == dto.UserId, ct);
            if (User == null)
                return ApiResponse<string>.Error(System.Net.HttpStatusCode.NotFound, "نوع المستخدم غير موجود");

            // Update fields
            _mapper.Map(dto, exam);
            decimal SumOfMistakeDegrees = 0;
            if (dto.ExamMistakes != null && dto.ExamMistakes.Any())
            {
                exam.ExamMistakes = [];
                foreach (var mistake in dto.ExamMistakes)
                {
                    if (await _context.MistakeTypes.AnyAsync(m => m.Id == mistake.MistakeTypeID))
                    {

                        exam.ExamMistakes.Add(new ExamMistakes
                        {
                            ExamID = exam.Id,
                            MistakeTypeID = mistake.MistakeTypeID,
                            MistakeCount = mistake.MistakeCount
                        });
                        var Mistake = await _context.MistakeTypes.FirstOrDefaultAsync(m => m.Id == mistake.MistakeTypeID);
                        SumOfMistakeDegrees += Mistake.Degree * mistake.MistakeCount;


                    }
                    else return ApiResponse<string>.Error(System.Net.HttpStatusCode.NotFound, "نوع الخطاء الذي أدخلته غير موجود");

                }

            }

            exam.StudentGrade = examType.Degree - SumOfMistakeDegrees;

            var Appreciation = await _context.AppreciationAndGrades.Include(ag => ag.Appreciation).Include(ag => ag.GradesType)
                .FirstOrDefaultAsync(ag => ag.GradesType.TypeName == "اختبار"
            && exam.StudentGrade < ag.MaximumScore && exam.StudentGrade > ag.MinimumScore);

            exam.StudentAppreciation = Appreciation.Appreciation.AppreciationName;

            
            _context.Exams.Update(exam);
            await _context.SaveChangesAsync(ct);

            return ApiResponse<string>.Success("تم تحديث بيانات الاختبار بنجاح");
        }

        public async Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken ct = default)
        {
            _logger.LogInformation("حذف الامتحان {ExamId}", id);

            var exam = await _context.Exams.FirstOrDefaultAsync(e => e.Id == id, ct);
            if (exam == null)
                return ApiResponse<string>.Error(System.Net.HttpStatusCode.NotFound, "الاختبار غير موجود");

            _context.Exams.Remove(exam);
            await _context.SaveChangesAsync(ct);

            return ApiResponse<string>.Success("تم حذف الاختبار بنجاح");
        }

        public async Task<ApiResponse<PagedResponse<ReturnExamDto>>> GetAllAsync(CancellationToken ct = default)
        {
            _logger.LogInformation("جلب جميع الامتحانات");

            var exams = await _context.Exams
                .Include(e => e.Student)
                    .ThenInclude(s => s.Person)
                .Include(e => e.Student)
                    .ThenInclude(s => s.Halaqa)
                .Include(e => e.Manhaj)
                .Include(e => e.ExamType)
                .AsNoTracking()
                .ToListAsync(ct);

            if (!exams.Any())
                return ApiResponse<PagedResponse<ReturnExamDto>>.Error(System.Net.HttpStatusCode.NotFound, "لا توجد اختبارات");

            var result = _mapper.Map<PagedResponse<ReturnExamDto>>(exams);
            return ApiResponse<PagedResponse<ReturnExamDto>>.Success(result, "تم جلب الاختبارات بنجاح");
        }

        public async Task<ApiResponse<ReturnExamDto>> GetByIdAsync(int id, CancellationToken ct = default)
        {
            _logger.LogInformation("جلب الامتحان {ExamId}", id);

            var exam = await _context.Exams
                .Include(e => e.Student)
                    .ThenInclude(s => s.Person)
                .Include(e => e.Student)
                    .ThenInclude(s => s.Halaqa)
                .Include(e => e.Manhaj)
                .Include(e => e.ExamType)
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == id, ct);

            if (exam == null)
                return ApiResponse<ReturnExamDto>.Error(System.Net.HttpStatusCode.NotFound, "الاختبار غير موجود");

            var result = _mapper.Map<ReturnExamDto>(exam);
            return ApiResponse<ReturnExamDto>.Success(result, "تم جلب بيانات الاختبار بنجاح");
        }

        public async Task<ApiResponse<ReturnExamDto>> AddExamByTeacherMobileAsync(AddExamDto dto, string teacherUserId, CancellationToken ct = default)
        {
            _logger.LogInformation("طلب إضافة اختبار عبر الهاتف المحمول من مستخدم المعلم  للطالب  في يوم معين ", teacherUserId, dto.StudentID, dto.StartDateTime);

            // validate teacher 
            var teacher = await _context.Teachers
                .Include(t => t.TeacherAttendances)
                .Include(t => t.Halaqas)
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.UserId == teacherUserId, ct);

            if (teacher == null)
                return ApiResponse<ReturnExamDto>.Error(HttpStatusCode.Forbidden, "المعلم غير مصرح");

           
            var student = await _context.Students
                .Include(s => s.Halaqa)
                .FirstOrDefaultAsync(s => s.StudentID == dto.StudentID, ct);

            if (student == null)
                return ApiResponse<ReturnExamDto>.Error(HttpStatusCode.NotFound, "الطالبة غير موجودة");

            // ensure teacher is assigned to the student's Halaqa
            var studentHalaqa = student.Halaqa;
            if (studentHalaqa == null || studentHalaqa.TeacherId == null || teacher.TeacherId != studentHalaqa.TeacherId)
            {
                _logger.LogWarning("المعلم غير مُكلف بحلقة الطالب", teacher.TeacherId, studentHalaqa?.GetType().GetProperty("HalaqaId")?.Name ?? "N/A");
                return ApiResponse<ReturnExamDto>.Error(HttpStatusCode.Forbidden, "يرجى التواصل مع مشرف المركز");
            }

            // determine exam date (use Date portion of StartDateTime)
            var examDate = DateOnly.FromDateTime(dto.StartDateTime.ToUniversalTime().Date);
            var todayUtc = DateOnly.FromDateTime(DateTime.UtcNow.Date);

            // allowed if date is today OR teacher has an attendance record for that date
            var hasAttendanceForDate = teacher.TeacherAttendances.Any(a => a.Date == examDate);

            if (!(examDate == todayUtc || hasAttendanceForDate))
            {
                _logger.LogInformation("حاول المعلم إنشاء اختبار ولكن لم يُسمح له بذلك اليوم",
                    teacher.TeacherId, examDate, todayUtc, hasAttendanceForDate);
                return ApiResponse<ReturnExamDto>.Error(HttpStatusCode.BadRequest, "يرجى التواصل مع مشرف المركز");
            }

            dto.UserId = teacherUserId;

            return await AddExamAsync(dto, ct);
        }






        //public async Task<ApiResponse<IEnumerable<ExamEntryRowDto>>> PrepareExamEntriesAsync(int halaqaId, DateTime? selectedDate, string examType)
        //{
        //    _logger.LogInformation("Preparing exam entries for Halaqa {HalaqaId} on {Date} with type {ExamType}",
        //   halaqaId, selectedDate ?? DateTime.Today, examType);
        //    var students = await _context.Students
        //        .Where(s => s.HalaqaId == halaqaId)
        //        .Select(s => new ExamEntryRowDto
        //        {
        //            StudentId = s.StudentId,
        //            StudentName = s.Name
        //        }).ToListAsync();

        //    if (!students.Any())
        //    {
        //        _logger.LogWarning("No students found for Halaqa {HalaqaId}", halaqaId);
        //        return ApiResponse<IEnumerable<ExamEntryRowDto>>.Error(System.Net.HttpStatusCode.NotFound, "No students found for this Halaqa.");


        //    }
        //    _logger.LogInformation("Prepared {Count} exam entries for Halaqa {HalaqaId}", students.Count, halaqaId);

        //    return ApiResponse<IEnumerable<ExamEntryRowDto>>.Success(students);
        //}

        //public async Task<ApiResponse<string>> SaveExamAsync(SaveExamDto dto)
        //{
        //    _logger.LogInformation("Saving exam data for Halaqa {HalaqaId}, ExamType {ExamType}, Date {Date}", dto.HalaqaId, dto.ExamType, dto.SelectedDate);
        //    if (dto.Exams == null || !dto.Exams.Any())
        //    {
        //        _logger.LogWarning("No exam data provided for Halaqa {HalaqaId}", dto.HalaqaId);

        //        return ApiResponse<string>.Error(System.Net.HttpStatusCode.BadRequest, "No exam data provided.");


        //    }

        //    foreach (var exam in dto.Exams)
        //    {
        //        if (exam.MemorizeScore.HasValue && exam.ReviewScore.HasValue)
        //        {
        //            var total = exam.MemorizeScore.Value + exam.ReviewScore.Value;

        //            if (dto.ExamType == "شهري")
        //            {
        //                _context.MonthlyExams.Add(new MonthlyExam
        //                {
        //                    StudentId = exam.StudentId,
        //                    Date = dto.SelectedDate,
        //                    MemorizeScore = exam.MemorizeScore,
        //                    ReviewScore = exam.ReviewScore,
        //                    TotalScore = total,
        //                    Notes = exam.Notes
        //                });
        //            }
        //            else if (dto.ExamType == "نهائي")
        //            {
        //                _context.FinalExams.Add(new FinalExam
        //                {
        //                    StudentId = exam.StudentId,
        //                    Date = dto.SelectedDate,
        //                    MemorizeScore = exam.MemorizeScore,
        //                    ReviewScore = exam.ReviewScore,
        //                    TotalScore = total,
        //                    Notes = exam.Notes
        //                });
        //            }
        //            else
        //            {
        //                _logger.LogError("Invalid exam type {ExamType} provided for Halaqa {HalaqaId}", dto.ExamType, dto.HalaqaId);

        //                return ApiResponse<string>.Error(System.Net.HttpStatusCode.BadRequest, "Invalid exam type.");
        //            }
        //        }
        //        else
        //        {
        //            _logger.LogWarning("Exam data incomplete for StudentId {StudentId}", exam.StudentId);
        //        }
        //    }

        //    await _context.SaveChangesAsync();
        //    _logger.LogInformation("Exam data saved successfully for Halaqa {HalaqaId}", dto.HalaqaId);

        //    return ApiResponse<string>.Success("تم حفظ درجات الاختبار بنجاح");
        //}






    }
}
