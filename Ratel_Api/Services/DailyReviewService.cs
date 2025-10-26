using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Ratel_Api.ApiResponse;
using Ratel_Api.Data;
using Ratel_Api.Dto.DailyReview;
using Ratel_Api.Entities;
using Ratel_Api.Helpers;
using Ratel_Api.Interfaces;
using System.Net;

public class DailyReviewService : IDailyReviewService
{
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;
    private readonly ILogger<DailyReviewService> _logger;

    public DailyReviewService(ApplicationDbContext context, IMapper mapper, ILogger<DailyReviewService> logger)
    {
        _context = context;
        _mapper = mapper;
        _logger = logger;
    }

    private string GetAppreciation(int grade)
    {
        var approjection = _context.AppreciationAndGrades
            .Include(x => x.Appreciation)
            .SingleOrDefault(x => x.GradeTypeID == (int)EnTypeMistake.Review
                                  && grade <= x.MaximumScore
                                  && grade >= x.MinimumScore);

        return approjection?.Appreciation?.AppreciationName ?? "بدون تقدير";
    }

    private (int Grade, string Appreciation) CalculateStudentGrade(IEnumerable<IMistake>? mistakes)
    {
        int totalMistakes = mistakes?.Sum(x => x.MistakeCount) ?? 0;
        int grade = Math.Max(0, 100 - (totalMistakes * 5));
        string appreciation = GetAppreciation(grade);
        return (grade, appreciation);
    }

    public async Task<ApiResponse<DailyReview>> AddAsync(AddDailyReviewDto dto, CancellationToken ct = default)
    {
        _logger.LogInformation("Adding new Daily Review for Student {StudentID}", dto?.StudentID);

        if (dto == null)
            return ApiResponse<DailyReview>.Error(HttpStatusCode.BadRequest, "بيانات غير صالحة");

        ct.ThrowIfCancellationRequested();

        DateOnly dateOnly = dto.Date ?? DateOnly.FromDateTime(DateTime.Today);

        bool exists = await _context.DailyReviews
            .AnyAsync(x => x.StudentID == dto.StudentID && x.Date == dateOnly, ct);

        if (exists)
            return ApiResponse<DailyReview>.Error(HttpStatusCode.Conflict, "تم تسجيل مراجعة الطالب لهذا اليوم مسبقًا");

        var (grade, appreciation) = CalculateStudentGrade(dto.MistakesDtos);

        var entity = new DailyReview
        {
            StudentID = dto.StudentID,
            Date = dateOnly,
            Surah = dto.Surah,
            FromNumber = dto.FromNumber,
            ToNumber = dto.ToNumber,
            StudentGrade = grade,
            Appreciation = appreciation,
            Mistakes = dto.MistakesDtos?.Select(x => new DailyReviewMistakes
            {
                MistakeTypeID = x.MistakeTypeID,
                MistakeCount = x.MistakeCount
            }).ToList() ?? new List<DailyReviewMistakes>()
        };

        await _context.DailyReviews.AddAsync(entity, ct);
        await _context.SaveChangesAsync(ct);

        return ApiResponse<DailyReview>.Success(entity, "تم إضافة سجل المراجعة بنجاح");
    }

    public async Task<ApiResponse<DailyReview>> UpdateAsync(UpdateDailyReviewDto dto, CancellationToken ct = default)
    {
        _logger.LogInformation("Updating Daily Review for Student {StudentID}", dto?.StudentID);

        if (dto == null)
            return ApiResponse<DailyReview>.Error(HttpStatusCode.BadRequest, "بيانات غير صالحة");

        ct.ThrowIfCancellationRequested();

        await using var transaction = await _context.Database.BeginTransactionAsync(ct);

        try
        {
            var existing = await _context.DailyReviews
                .Include(x => x.Mistakes)
                .FirstOrDefaultAsync(x => x.Id == dto.Id, ct);

            if (existing == null)
                return ApiResponse<DailyReview>.Error(HttpStatusCode.NotFound, "لا يوجد سجل مراجعة بهذا المعرف");

            if (dto.Date.HasValue)
                existing.Date = dto.Date.Value;

            existing.Surah = dto.Surah;
            existing.FromNumber = dto.FromPage;
            existing.ToNumber = dto.ToPage;

            if (existing.Mistakes?.Any() == true)
                _context.DailyReviewMistakes.RemoveRange(existing.Mistakes);

            existing.Mistakes = dto.ReviewMistakesDtos?.Select(x => new DailyReviewMistakes
            {
                MistakeTypeID = x.MistakeTypeID,
                MistakeCount = x.MistakeCount
            }).ToList() ?? new List<DailyReviewMistakes>();

            var (grade, appreciation) = CalculateStudentGrade(dto.ReviewMistakesDtos);
            existing.StudentGrade = grade;
            existing.Appreciation = appreciation;

            await _context.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);

            return ApiResponse<DailyReview>.Success(existing, "تم تحديث سجل المراجعة بنجاح");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(ct);
            _logger.LogError(ex, "Error while updating Daily Review");
            return ApiResponse<DailyReview>.Error(HttpStatusCode.InternalServerError, "حدث خطأ أثناء التحديث");
        }
    }

    public async Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken ct = default)
    {
        _logger.LogInformation("Deleting Daily Review {Id}", id);

        if (id <= 0)
            return ApiResponse<string>.Error(HttpStatusCode.BadRequest, "معرف غير صالح");

        ct.ThrowIfCancellationRequested();

        await using var transaction = await _context.Database.BeginTransactionAsync(ct);

        try
        {
            var exists = await _context.DailyReviews.AnyAsync(x => x.Id == id, ct);
            if (!exists)
                return ApiResponse<string>.Error(HttpStatusCode.NotFound, "لا يوجد سجل مراجعة بهذا المعرف");

            await _context.DailyReviewMistakes
                .Where(x => x.DailyReviewID == id)
                .ExecuteDeleteAsync(ct);

            await _context.DailyReviews
                .Where(x => x.Id == id)
                .ExecuteDeleteAsync(ct);

            await transaction.CommitAsync(ct);

            return ApiResponse<string>.Success("تم حذف سجل المراجعة بنجاح");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(ct);
            _logger.LogError(ex, "Error while deleting Daily Review {Id}", id);
            return ApiResponse<string>.Error(HttpStatusCode.InternalServerError, "حدث خطأ أثناء الحذف");
        }
    }

    public async Task<ApiResponse<PaginatedResult<ShowDailyReviewDto>>> GetAllAsync(int studentId, int page = 1, int pageSize = 10, CancellationToken ct = default)
    {
        _logger.LogInformation("Fetching all Daily Review records for Student {StudentID}", studentId);

        if (page <= 0) page = 1;
        if (pageSize <= 0) pageSize = 10;

        var query = _context.DailyReviews
            .AsNoTracking()
            .Include(x => x.Mistakes)
                .ThenInclude(x => x.MistakeType)
            .Where(x => x.StudentID == studentId)
            .OrderByDescending(x => x.Date);

        var totalCount = await query.CountAsync(ct);
        if (totalCount == 0)
            return ApiResponse<PaginatedResult<ShowDailyReviewDto>>.Error(HttpStatusCode.NotFound, "لا توجد سجلات مراجعة");

        var data = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(r => new ShowDailyReviewDto
            {
                Id = r.Id,
                StudentID = r.StudentID,
                Date = r.Date, // التعامل بـ DateOnly مباشرة
                Surah = r.Surah,
                FromNumber = r.FromNumber,
                ToNumber = r.ToNumber,
                StudentGrade = r.StudentGrade,
                Appreciation = r.Appreciation,
                MistakesDtos = r.Mistakes != null
                    ? r.Mistakes.Select(m => new DailyReviewMistakesDto
                    {
                        ID = m.ID,
                        DailyMemorizationID = m.DailyReviewID,
                        MistakeTypeID = m.MistakeTypeID,
                        MistakeCount = m.MistakeCount,
                        MistakeTypeName = m.MistakeType != null ? m.MistakeType.Name : string.Empty
                    }).ToList()
                    : new List<DailyReviewMistakesDto>()
            })
            .ToListAsync(ct);

        var paginatedResult = PaginatedResult<ShowDailyReviewDto>.Success(data, totalCount, page, pageSize);
        return ApiResponse<PaginatedResult<ShowDailyReviewDto>>.Success(paginatedResult);
    }

    public async Task<ApiResponse<List<ShowDailyReviewDto>>> GetLastReviewAsync(int studentId, int count = 1, CancellationToken ct = default)
    {
        _logger.LogInformation("Fetching last {Count} Daily Review records for Student {StudentID}", count, studentId);

        if (studentId <= 0)
            return ApiResponse<List<ShowDailyReviewDto>>.Error(HttpStatusCode.BadRequest, "رقم الطالب غير صالح");

        if (count <= 0) count = 1;

        var data = await _context.DailyReviews
            .AsNoTracking()
            .Include(x => x.Mistakes)
                .ThenInclude(x => x.MistakeType)
            .Where(x => x.StudentID == studentId)
            .OrderByDescending(x => x.Date)
            .Take(count)
            .Select(r => new ShowDailyReviewDto
            {
                Id = r.Id,
                StudentID = r.StudentID,
                Date = r.Date, 
                Surah = r.Surah,
                FromNumber = r.FromNumber,
                ToNumber = r.ToNumber,
                StudentGrade = r.StudentGrade,
                Appreciation = r.Appreciation,
                MistakesDtos = r.Mistakes != null
                    ? r.Mistakes.Select(m => new DailyReviewMistakesDto
                    {
                        ID = m.ID,
                        DailyMemorizationID = m.DailyReviewID,
                        MistakeTypeID = m.MistakeTypeID,
                        MistakeCount = m.MistakeCount,
                        MistakeTypeName = m.MistakeType != null ? m.MistakeType.Name : string.Empty
                    }).ToList()
                    : new List<DailyReviewMistakesDto>()
            })
            .ToListAsync(ct);

        if (data == null || data.Count == 0)
            return ApiResponse<List<ShowDailyReviewDto>>.Error(HttpStatusCode.NotFound, "لا توجد سجلات مراجعة");

        return ApiResponse<List<ShowDailyReviewDto>>.Success(data);
    }
}
