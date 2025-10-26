using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Ratel_Api.ApiResponse;
using Ratel_Api.Data;
using Ratel_Api.Dto.DailyMemorization;
using Ratel_Api.Dto.DailyReview;
using Ratel_Api.Entities;
using Ratel_Api.Helpers;
using Ratel_Api.Interfaces;
using System.Net;

public class DailyMemorizationService : IDailyMemorizationService
{
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;
    private readonly ILogger<DailyMemorizationService> _logger;

    public DailyMemorizationService(ApplicationDbContext context, IMapper mapper, ILogger<DailyMemorizationService> logger)
    {
        _context = context;
        _mapper = mapper;
        _logger = logger;
    }

    private string GetAppreciation(int grade)
    {
        var approjection = _context.AppreciationAndGrades
            .Include(x => x.Appreciation)
            .SingleOrDefault(x => x.GradeTypeID == (int)EnTypeMistake.Memorization && grade <= x.MaximumScore && grade >= x.MinimumScore);

        return approjection?.Appreciation?.AppreciationName ?? "بدون تقدير";


    }

    private (int Grade, string Appreciation) CalculateStudentGrade(IEnumerable<AddDailyMemorizationMistakesDto> mistakes)
    {
        int totalMistakes = mistakes.Sum(x => x.MistakeCount);
        int grade = Math.Max(0, 100 - (totalMistakes * 5));
        string appreciation = GetAppreciation(grade);
        return (grade, appreciation);
    }

    public async Task<ApiResponse<DailyMemorization>> AddAsync(AddDailyMemorizationDto dto, CancellationToken ct = default)
    {
        _logger.LogInformation("Adding new student memorization record");

        if (dto == null || dto.DailyMemorizationMistakesDtos == null)
            return ApiResponse<DailyMemorization>.Error(HttpStatusCode.BadRequest, "بيانات غير صالحة");

        ct.ThrowIfCancellationRequested();

        bool exists = await _context.DailyMemorizations
            .AnyAsync(x => x.StudentID == dto.StudentID && x.Date == dto.Date, ct);

        if (exists)
            return ApiResponse<DailyMemorization>.Error(HttpStatusCode.Conflict, "تم تسجيل حفظ الطالب لهذا اليوم مسبقًا");

        var (grade, appreciation) = CalculateStudentGrade(dto.DailyMemorizationMistakesDtos);

        var entity = new DailyMemorization
        {
            StudentID = dto.StudentID,
            Date = dto.Date ?? DateTime.Today,
            Surah = dto.Surah,
            FromPage = dto.FromPage,
            ToPage = dto.ToPage,
            StudentGrade = grade,
            Appreciation = appreciation,
            DailyMemorizationMistakes = dto.DailyMemorizationMistakesDtos.Select(x => new DailyMemorizationMistakes
            {
                MistakeTypeID = x.MistakeTypeID,
                MistakeCount = x.MistakeCount
            }).ToList()
        };

        await _context.DailyMemorizations.AddAsync(entity, ct);
        await _context.SaveChangesAsync(ct);

        return ApiResponse<DailyMemorization>.Success(entity, "تم إضافة سجل الحفظ بنجاح");
    }

    public async Task<ApiResponse<DailyMemorization>> UpdateAsync(UpdateDailyMemorizationDto dto, CancellationToken ct = default)
    {
        _logger.LogInformation("Updating student memorization record");

        if (dto == null || dto.DailyMemorizationMistakesDtos == null || dto.DailyMemorizationMistakesDtos.Count == 0)
            return ApiResponse<DailyMemorization>.Error(HttpStatusCode.BadRequest, "بيانات غير كافية للتحديث");

        ct.ThrowIfCancellationRequested();

        await using var transaction = await _context.Database.BeginTransactionAsync(ct);

        try
        {
            var existing = await _context.DailyMemorizations
                .Include(x => x.DailyMemorizationMistakes)
                .FirstOrDefaultAsync(x => x.StudentID == dto.StudentID && x.Date == dto.Date, ct);

            if (existing == null)
                return ApiResponse<DailyMemorization>.Error(HttpStatusCode.NotFound, "لا يوجد سجل للطالب في هذا التاريخ");

            var (grade, appreciation) = CalculateStudentGrade(dto.DailyMemorizationMistakesDtos);

            existing.Surah = dto.Surah;
            existing.FromPage = dto.FromPage;
            existing.ToPage = dto.ToPage;
            existing.StudentGrade = grade;
            existing.Appreciation = appreciation;

            if (existing.DailyMemorizationMistakes?.Any() == true)
                 _context.DailyMemorizationMistakes.RemoveRange(existing.DailyMemorizationMistakes);

            existing.DailyMemorizationMistakes = dto.DailyMemorizationMistakesDtos.Select(x => new DailyMemorizationMistakes
            {
                MistakeTypeID = x.MistakeTypeID,
                MistakeCount = x.MistakeCount
            }).ToList();

            await _context.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);

            return ApiResponse<DailyMemorization>.Success(existing, "تم تحديث السجل بنجاح");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(ct);
            _logger.LogError(ex, "Error while updating record");
            return ApiResponse<DailyMemorization>.Error(HttpStatusCode.InternalServerError, "حدث خطأ أثناء التحديث");
        }
    }

    public async Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken ct = default)
    {
        _logger.LogInformation("Deleting student memorization record {Id}", id);

        if (id <= 0)
            return ApiResponse<string>.Error(HttpStatusCode.BadRequest, "معرف غير صالح");

        ct.ThrowIfCancellationRequested();

        await using var transaction = await _context.Database.BeginTransactionAsync(ct);

        try
        {
            bool exists = await _context.DailyMemorizations.AnyAsync(x => x.Id == id, ct);
            if (!exists)
                return ApiResponse<string>.Error(HttpStatusCode.NotFound, "لا يوجد سجل بهذا المعرف");

            await _context.DailyMemorizationMistakes
                .Where(x => x.DailyMemorizationID == id)
                .ExecuteDeleteAsync(ct);

            await _context.DailyMemorizations
                .Where(x => x.Id == id)
                .ExecuteDeleteAsync(ct);

            await transaction.CommitAsync(ct);

            return ApiResponse<string>.Success("تم حذف سجل الحفظ بنجاح");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(ct);
            _logger.LogError(ex, "Error while deleting record {Id}", id);
            return ApiResponse<string>.Error(HttpStatusCode.InternalServerError, "حدث خطأ أثناء الحذف");
        }
    }


    public async Task<ApiResponse<PaginatedResult<ShowDailyMemorizationDto>>> GetAllAsync(int studentId, int page = 1, int pageSize = 10, CancellationToken ct = default)
    {
        _logger.LogInformation("Fetching all memorization records for student {StudentId} | Page: {Page}, Size: {PageSize}",
            studentId, page, pageSize);

        if (page <= 0) page = 1;
        if (pageSize <= 0) pageSize = 10;

        var query =  _context.DailyMemorizations
            .AsNoTracking()
            .Include(x => x.DailyMemorizationMistakes)
                .ThenInclude(x => x.MistakeType)
            .Where(x => x.StudentID == studentId)
            .OrderByDescending(x => x.Date)
            .AsQueryable();

        var totalCount = await query.CountAsync(ct);

        if (totalCount == 0)
            return ApiResponse<PaginatedResult<ShowDailyMemorizationDto>>.Error(HttpStatusCode.NotFound, "لا توجد سجلات حفظ للطالب المحدد");

        var data = await query
        .Skip((page - 1) * pageSize)
        .Take(pageSize)
        .Select(m => new ShowDailyMemorizationDto
        {
            Id = m.Id,
            StudentID = m.StudentID,
            Date = m.Date,
            Surah = m.Surah,
            FromPage = m.FromPage ?? 0,
            ToPage = m.ToPage ?? 0,
            StudentGrade = m.StudentGrade,
            Appreciation = m.Appreciation,
            DailyMemorizationMistakesDtos = m.DailyMemorizationMistakes != null ?
            m.DailyMemorizationMistakes.Select(x => new DailyMemorizationMistakesDto
            {
                ID = x.ID,
                DailyMemorizationID = x.DailyMemorizationID,
                MistakeTypeID = x.MistakeTypeID,
                MistakeCount = x.MistakeCount,
                MistakeTypeName = x.MistakeType != null ? x.MistakeType.Name : string.Empty
            }).ToList()
                : new List<DailyMemorizationMistakesDto>()
        })
        .ToListAsync(ct);

        var paginatedResult = PaginatedResult<ShowDailyMemorizationDto>.Success(data, totalCount, page, pageSize);

        return ApiResponse<PaginatedResult<ShowDailyMemorizationDto>>.Success(paginatedResult, "تم جلب سجلات الحفظ بنجاح");
    }

    public async Task<ApiResponse<List<ShowDailyMemorizationDto>>> GetLastMemorizationAsync(
     int studentId,  int count = 1, CancellationToken ct = default)
    {
        _logger.LogInformation("Fetching last {Count} memorization records for student {StudentId}", count, studentId);

        if (studentId <= 0)
            return ApiResponse<List<ShowDailyMemorizationDto>>.Error(HttpStatusCode.BadRequest, "رقم الطالب غير صالح");

        if (count <= 0)
            count = 1; 

        var data = await _context.DailyMemorizations
            .AsNoTracking()
            .Include(x => x.DailyMemorizationMistakes)
                .ThenInclude(x => x.MistakeType)
            .Where(x => x.StudentID == studentId)
            .OrderByDescending(x => x.Date)
            .Take(count) 
            .Select(m => new ShowDailyMemorizationDto
            {
                Id = m.Id,
                StudentID = m.StudentID,
                Date = m.Date,
                Surah = m.Surah,
                FromPage = m.FromPage ?? 0,
                ToPage = m.ToPage ?? 0,
                StudentGrade = m.StudentGrade,
                Appreciation = m.Appreciation,
                DailyMemorizationMistakesDtos = m.DailyMemorizationMistakes != null
                    ? m.DailyMemorizationMistakes.Select(x => new DailyMemorizationMistakesDto
                    {
                        ID = x.ID,
                        DailyMemorizationID = x.DailyMemorizationID,
                        MistakeTypeID = x.MistakeTypeID,
                        MistakeCount = x.MistakeCount,
                        MistakeTypeName = x.MistakeType != null ? x.MistakeType.Name : string.Empty
                    }).ToList()
                    : new List<DailyMemorizationMistakesDto>()
            })
            .ToListAsync(ct);

        if (data == null || data.Count == 0)
            return ApiResponse<List<ShowDailyMemorizationDto>>.Error(HttpStatusCode.NotFound, "لا توجد سجلات حفظ للطالب المحدد");

        return ApiResponse<List<ShowDailyMemorizationDto>>.Success(data, "تم جلب آخر سجلات الحفظ بنجاح");
    }

}
