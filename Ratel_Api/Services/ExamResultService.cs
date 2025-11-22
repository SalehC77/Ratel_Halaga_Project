using Microsoft.EntityFrameworkCore;
using Ratel_Api.ApiResponse;
using Ratel_Api.Data;
using Ratel_Api.Dto.Exams.TeacherExam;
using Ratel_Api.Entities;
using Ratel_Api.enums;
using Ratel_Api.Helpers;
using Ratel_Api.Interfaces;
using System.Net;

public class ExamResultService : IExamResultService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<ExamResultService> _logger;
    private readonly IAppreciationGradeService _appreciationGradeService;

    public ExamResultService(
        ApplicationDbContext context,
        ILogger<ExamResultService> logger,
        IAppreciationGradeService appreciationGradeService)
    {
        _context = context;
        _logger = logger;
        _appreciationGradeService = appreciationGradeService;
    }

    public async Task<ApiResponse<GetStudentExamDto>> SaveMemorizationAsync(
        SaveStudentMemorizationExamDto dto,
        CancellationToken ct = default)
    {
        _logger.LogInformation("Saving memorization exam result for Exam {ExamId}, Student {StudentId}", dto.ExamId, dto.StudentId);

        var exam = await _context.Exams
            .FirstOrDefaultAsync(e => e.Id == dto.ExamId, ct);

        if (exam == null)
            return ApiResponse<GetStudentExamDto>.Error(HttpStatusCode.NotFound, "Exam not found");

        if (exam.ExamCategory != ExamCategory.Memorization)
            return ApiResponse<GetStudentExamDto>.Error(HttpStatusCode.BadRequest, "Exam is not a memorization exam.");

        var now = DateTime.UtcNow;
        if (now < exam.StartDateTime || now > exam.EndDateTime)
        {
            return ApiResponse<GetStudentExamDto>.Error(
                HttpStatusCode.BadRequest,
                "لا يمكن عرض/حفظ هذا الاختبار خارج الوقت المحدد. الرجاء التواصل مع الإدارة.");
        }

        if (!UthmaniMushaf.IsValidDailyReviewRange(
                dto.FromSurah, dto.FromNumber, dto.ToSurah, dto.ToNumber))
        {
            return ApiResponse<GetStudentExamDto>.Error(HttpStatusCode.BadRequest, "Invalid surah/ayah range.");
        }

        var baseScore = dto.BaseScore ?? exam.ExamDegree;

        var studentExam = await _context.Set<StudentExam>()
            .Include(se => se.MemorizationDetail)!.ThenInclude(md => md.Mistakes)
            .FirstOrDefaultAsync(se => se.ExamId == dto.ExamId && se.StudentId == dto.StudentId, ct);

        if (studentExam == null)
        {
            studentExam = new StudentExam
            {
                ExamId = dto.ExamId,
                StudentId = dto.StudentId,
                ExamCategory = ExamCategory.Memorization
            };
            _context.Set<StudentExam>().Add(studentExam);
        }

        studentExam.Notes = dto.Notes;

        var detail = studentExam.MemorizationDetail;
        if (detail == null)
        {
            detail = new StudentMemorizationExam
            {
                StudentExam = studentExam
            };
            studentExam.MemorizationDetail = detail;
            _context.Set<StudentMemorizationExam>().Add(detail);
        }

        detail.FromSurah = dto.FromSurah.Trim();
        detail.ToSurah = dto.ToSurah.Trim();
        detail.FromNumber = dto.FromNumber;
        detail.ToNumber = dto.ToNumber;
        detail.BaseScore = baseScore;

        _context.Set<StudentExamMistake>().RemoveRange(detail.Mistakes);
        detail.Mistakes.Clear();

        foreach (var m in dto.Mistakes)
        {
            var sm = new StudentExamMistake
            {
                StudentMemorizationExam = detail,
                MistakeTypeId = m.MistakeTypeId,
                Count = m.Count
            };
            detail.Mistakes.Add(sm);
        }

        await _context.SaveChangesAsync(ct);

        await _context.Entry(detail)
            .Collection(d => d.Mistakes)
            .Query()
            .Include(m => m.MistakeType)
            .LoadAsync(ct);

        var totalPenalty = detail.Mistakes.Sum(m => m.Count * m.MistakeType.PenaltyPerMistake);
        detail.TotalPenalty = totalPenalty;
        detail.FinalScore = Math.Max(0, detail.BaseScore - totalPenalty);

        var appreciation = await _appreciationGradeService.ResolveAppreciationAsync(
            detail.FinalScore, detail.BaseScore, ct);

        if (appreciation == null)
            return ApiResponse<GetStudentExamDto>.Error(
                HttpStatusCode.BadRequest,
                "No appreciation range configured for this score.");

        studentExam.Degree = detail.FinalScore;
        studentExam.AppreciationId = appreciation.Id;

        await _context.SaveChangesAsync(ct);

        var dtoResult = await MapStudentExamToDtoAsync(studentExam.Id, ct);
        return ApiResponse<GetStudentExamDto>.Success(dtoResult);
    }
    public async Task<ApiResponse<GetStudentExamDto>> SaveManhajAsync(
    SaveStudentManhajExamDto dto,
    CancellationToken ct = default)
    {
        _logger.LogInformation("Saving manhaj exam result for Exam {ExamId}, Student {StudentId}",
            dto.ExamId, dto.StudentId);

        var exam = await _context.Exams
            .FirstOrDefaultAsync(e => e.Id == dto.ExamId, ct);

        if (exam == null)
            return ApiResponse<GetStudentExamDto>.Error(HttpStatusCode.NotFound, "Exam not found");

        if (exam.ExamCategory != ExamCategory.Manhaj)
            return ApiResponse<GetStudentExamDto>.Error(HttpStatusCode.BadRequest, "Exam is not a manhaj exam.");

        var now = DateTime.UtcNow;
        if (now < exam.StartDateTime || now > exam.EndDateTime)
        {
            return ApiResponse<GetStudentExamDto>.Error(
                HttpStatusCode.BadRequest,
                "لا يمكن حفظ هذا الاختبار خارج الوقت المحدد. الرجاء التواصل مع الإدارة.");
        }

        if (dto.Degree < 0 || dto.Degree > exam.ExamDegree)
        {
            return ApiResponse<GetStudentExamDto>.Error(
                HttpStatusCode.BadRequest,
                "درجة الطالب يجب أن تكون بين 0 و الدرجة الكاملة للاختبار.");
        }

        var studentExam = await _context.Set<StudentExam>()
            .Include(se => se.Appreciation)
            .FirstOrDefaultAsync(se => se.ExamId == dto.ExamId && se.StudentId == dto.StudentId, ct);

        if (studentExam == null)
        {
            studentExam = new StudentExam
            {
                ExamId = dto.ExamId,
                StudentId = dto.StudentId,
                ExamCategory = ExamCategory.Manhaj
            };
            _context.Set<StudentExam>().Add(studentExam);
        }

        studentExam.Degree = dto.Degree;
        studentExam.Notes = dto.Notes;

        var appreciation = await _appreciationGradeService.ResolveAppreciationAsync(
            finalScore: dto.Degree,
            baseScore: exam.ExamDegree,
            ct);

        if (appreciation == null)
            return ApiResponse<GetStudentExamDto>.Error(
                HttpStatusCode.BadRequest,
                "No appreciation range configured for this score.");

        studentExam.AppreciationId = appreciation.Id;

        await _context.SaveChangesAsync(ct);

        var dtoResult = await MapStudentExamToDtoAsync(studentExam.Id, ct);
        return ApiResponse<GetStudentExamDto>.Success(dtoResult);
    }
    public async Task<ApiResponse<GetStudentExamDto>> GetStudentExamAsync(
    int examId,
    int studentId,
    CancellationToken ct = default)
    {
        var studentExam = await _context.Set<StudentExam>()
            .Include(se => se.Exam)!.ThenInclude(e => e.ExamType)
            .Include(se => se.Exam)!.ThenInclude(e => e.Halaqa)
            .Include(se => se.Student)
            .Include(se => se.Appreciation)
            .Include(se => se.MemorizationDetail)!.ThenInclude(md => md.Mistakes)!.ThenInclude(m => m.MistakeType)
            .AsNoTracking()
            .FirstOrDefaultAsync(se => se.ExamId == examId && se.StudentId == studentId, ct);

        if (studentExam == null)
            return ApiResponse<GetStudentExamDto>.Error(HttpStatusCode.NotFound, "Student exam result not found");

        var dto = MapStudentExamEntityToDto(studentExam);
        return ApiResponse<GetStudentExamDto>.Success(dto);
    }
    public async Task<ApiResponse<PagedResponse<GetStudentExamDto>>> GetTeacherExamsAsync(
    int teacherUserId,
    int page = 1,
    int pageSize = 10,
    CancellationToken ct = default,
    bool onlyActive = true)
    {
        _logger.LogInformation("جلب اختبارات المعلم {TeacherId}", teacherUserId);

        page = page <= 0 ? 1 : page;
        pageSize = pageSize <= 0 ? 10 : pageSize;

        var now = DateTime.UtcNow;

        var query = _context.Set<StudentExam>()
            .Include(se => se.Exam)!.ThenInclude(e => e.ExamType)
            .Include(se => se.Exam)!.ThenInclude(e => e.Halaqa)
            .Include(se => se.Student)
            .Include(se => se.Appreciation)
            .Include(se => se.MemorizationDetail)!.ThenInclude(md => md.Mistakes)!.ThenInclude(m => m.MistakeType)
            .AsNoTracking()
            .Where(se => se.Exam.Halaqa.TeacherId == teacherUserId);

        if (onlyActive)
        {
            query = query.Where(se => se.Exam.StartDateTime <= now && se.Exam.EndDateTime >= now);
        }

        var totalCount = await query.CountAsync(ct);
        if (totalCount == 0)
        {
            return ApiResponse<PagedResponse<GetStudentExamDto>>.Success(
                PagedResponse<GetStudentExamDto>.Success(new List<GetStudentExamDto>(), 0, page, pageSize),
                "لا توجد اختبارات لهذا المعلم");
        }

        var entities = await query
            .OrderByDescending(se => se.Exam.StartDateTime)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        var items = entities.Select(MapStudentExamEntityToDto).ToList();

        var paged = PagedResponse<GetStudentExamDto>.Success(items, totalCount, page, pageSize);
        return ApiResponse<PagedResponse<GetStudentExamDto>>.Success(paged);
    }

    private async Task<GetStudentExamDto> MapStudentExamToDtoAsync(int id, CancellationToken ct)
    {
        var se = await _context.Set<StudentExam>()
            .Include(x => x.Exam)!.ThenInclude(e => e.ExamType)
            .Include(x => x.Student)
            .Include(x => x.Appreciation)
            .Include(x => x.MemorizationDetail)!.ThenInclude(md => md.Mistakes)!.ThenInclude(m => m.MistakeType)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (se == null)
            throw new InvalidOperationException("StudentExam not found after saving.");

        return MapStudentExamEntityToDto(se);
    }

    private GetStudentExamDto MapStudentExamEntityToDto(StudentExam se)
    {
        var exam = se.Exam;
        var memo = se.MemorizationDetail;

        return new GetStudentExamDto
        {
            Id = se.Id,
            ExamId = se.ExamId,
            ExamTypeName = exam?.ExamType?.Name ?? string.Empty,
            ExamDegree = exam?.ExamDegree ?? 0,
            ExamCategory = se.ExamCategory,

            StudentId = se.StudentId,
            StudentName = se.Student?.StudentName ?? string.Empty,

            Degree = se.Degree,
            AppreciationId = se.AppreciationId,
            AppreciationName = se.Appreciation?.AppreciationName ?? string.Empty,

            Notes = se.Notes,

            FromSurah = memo?.FromSurah,
            ToSurah = memo?.ToSurah,
            FromNumber = memo?.FromNumber,
            ToNumber = memo?.ToNumber,
            BaseScore = memo?.BaseScore,
            FinalScore = memo?.FinalScore,
            TotalPenalty = memo?.TotalPenalty,

            Mistakes = memo?.Mistakes.Select(m => new StudentExamMistakeDto
            {
                MistakeTypeId = m.MistakeTypeId,
                MistakeTypeName = m.MistakeType?.Name ?? string.Empty,
                Count = m.Count,
                PenaltyPerMistake = m.MistakeType?.PenaltyPerMistake ?? 0,
                TotalPenalty = m.Count * (m.MistakeType?.PenaltyPerMistake ?? 0)
            }).ToList() ?? new List<StudentExamMistakeDto>()
        };
    }





}
