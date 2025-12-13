using Microsoft.EntityFrameworkCore;
using Ratel_Api.Features.Exams;
using Ratel_Api.Features.Exams.ExamsDto;
using Ratel_Api.Shared.ApiResponse;
using Ratel_Api.Shared.Data;
using Ratel_Api.Shared.Entities;
using Ratel_Api.Shared.Helpers;
using System.Net;

public class ExamService : IExamService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<ExamService> _logger;

    public ExamService(ApplicationDbContext context, ILogger<ExamService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<ApiResponse<GetExamDto>> AddAsync(AddExamDto dto, CancellationToken ct = default)
    {
        _logger.LogInformation("إضافة اختبار جديد من النوع {Category}", dto.ExamCategory);

        if (dto.StartDateTime >= dto.EndDateTime)
            return ApiResponse<GetExamDto>.Error(HttpStatusCode.BadRequest, "StartDateTime must be before EndDateTime.");

        if (dto.ExamCategory == ExamCategory.Manhaj)
        {
            if (!dto.ManhajId.HasValue || dto.ManhajId.Value <= 0)
            {
                return ApiResponse<GetExamDto>.Error(
                    HttpStatusCode.BadRequest,
                    "Manhaj exam requires a valid ManhajId.");
            }
        }


        var exam = new Exam
        {
            ExamDegree = dto.ExamDegree,
            HalaqaId = dto.HalaqaId,
            ManhajId = dto.ExamCategory == ExamCategory.Manhaj ? dto.ManhajId : null,
            StartDateTime = dto.StartDateTime,
            EndDateTime = dto.EndDateTime,
            UserId = dto.UserId,
            Notes = dto.Notes,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = null,
            ExamTypeId = dto.ExamTypeId,
            ExamCategory = dto.ExamCategory
        };

        _context.Exams.Add(exam);
        await _context.SaveChangesAsync(ct);

        var dtoResult = await MapExamToDtoAsync(exam.Id, ct);
        return ApiResponse<GetExamDto>.Success(dtoResult);
    }

    public async Task<ApiResponse<GetExamDto>> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var dto = await MapExamToDtoAsync(id, ct);
        if (dto == null)
            return ApiResponse<GetExamDto>.Error(HttpStatusCode.NotFound, "Exam not found");

        return ApiResponse<GetExamDto>.Success(dto);
    }

    public async Task<ApiResponse<PagedResponse<GetExamDto>>> GetAllAsync(ExamFilterDto filter, CancellationToken ct = default)
    {
        _logger.LogInformation("جلب كل الاختبارات مع الفلاتر و الترقيم");


        var query = _context.Exams
            .Include(e => e.Halaqa)
            .Include(e => e.Manhaj)
            .Include(e => e.ExamType)
            .AsNoTracking()
            .AsQueryable();

        if (filter.HalaqaId.HasValue)
            query = query.Where(e => e.HalaqaId == filter.HalaqaId.Value);

        if (filter.ManhajId.HasValue)
            query = query.Where(e => e.ManhajId == filter.ManhajId.Value);

        if (filter.ExamTypeId.HasValue)
            query = query.Where(e => e.ExamTypeId == filter.ExamTypeId.Value);

        if (filter.ExamCategory.HasValue)
            query = query.Where(e => e.ExamCategory == filter.ExamCategory.Value);

        if (filter.FromDate.HasValue)
            query = query.Where(e => e.StartDateTime >= filter.FromDate.Value);

        if (filter.ToDate.HasValue)
            query = query.Where(e => e.EndDateTime <= filter.ToDate.Value);

        var totalCount = await query.CountAsync(ct);
        if (totalCount == 0)
        {
            return ApiResponse<PagedResponse<GetExamDto>>
                .Success(
                    PagedResponse<GetExamDto>.Success(
                        new List<GetExamDto>(),
                        0,
                        filter.Page,
                        filter.PageSize
                    ),
                    "لا توجد اختبارات"
                );
        }

        var exams = await query
            .OrderByDescending(e => e.StartDateTime)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync(ct);

        var result = exams.Select(MapExamEntityToDto).ToList();

        var paginated = PagedResponse<GetExamDto>.Success(result, totalCount, filter.Page, filter.PageSize);
        return ApiResponse<PagedResponse<GetExamDto>>.Success(paginated);
    }

    public async Task<ApiResponse<string>> UpdateAsync(int id, UpdateExamDto dto, CancellationToken ct = default)
    {
        _logger.LogInformation("تحديث اختبار رقم {Id}", id);

        var exam = await _context.Exams
            .FirstOrDefaultAsync(e => e.Id == id, ct);

        if (exam == null)
            return ApiResponse<string>.Error(HttpStatusCode.NotFound, "Exam not found");

        if (dto.StartDateTime >= dto.EndDateTime)
            return ApiResponse<string>.Error(HttpStatusCode.BadRequest, "StartDateTime must be before EndDateTime.");

        if (dto.ExamCategory == ExamCategory.Manhaj)
        {
            if (!dto.ManhajId.HasValue || dto.ManhajId.Value <= 0)
            {
                return ApiResponse<string>.Error(
                    HttpStatusCode.BadRequest,
                    "Manhaj exam requires a valid ManhajId.");
            }
        }

        exam.ExamDegree = dto.ExamDegree;
        exam.HalaqaId = dto.HalaqaId;
        exam.ManhajId = dto.ExamCategory == ExamCategory.Manhaj ? dto.ManhajId : null;
        exam.StartDateTime = dto.StartDateTime;
        exam.EndDateTime = dto.EndDateTime;
        exam.UserId = dto.UserId;
        exam.Notes = dto.Notes;
        exam.ExamTypeId = dto.ExamTypeId;
        exam.ExamCategory = dto.ExamCategory;
        exam.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);

        return ApiResponse<string>.Success("تم تحديث بيانات الاختبار بنجاح");
    }

    public async Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken ct = default)
    {
        _logger.LogInformation("حذف اختبار رقم {Id}", id);

        var exam = await _context.Exams
            .Include(e => e.StudentExams)!.ThenInclude(se => se.MemorizationDetail)!.ThenInclude(md => md.Mistakes)
            .FirstOrDefaultAsync(e => e.Id == id, ct);

        if (exam == null)
            return ApiResponse<string>.Error(HttpStatusCode.NotFound, "Exam not found");

        // Remove student results if you want cascade manually
        foreach (var se in exam.StudentExams)
        {
            if (se.MemorizationDetail != null)
            {
                _context.Set<StudentExamMistake>().RemoveRange(se.MemorizationDetail.Mistakes);
                _context.Set<StudentMemorizationExam>().Remove(se.MemorizationDetail);
            }
        }

        _context.Set<StudentExam>().RemoveRange(exam.StudentExams);
        _context.Exams.Remove(exam);

        await _context.SaveChangesAsync(ct);

        return ApiResponse<string>.Success("Exam deleted successfully.");
    }

    private async Task<GetExamDto?> MapExamToDtoAsync(int id, CancellationToken ct)
    {
        var exam = await _context.Exams
            .Include(e => e.Halaqa)
            .Include(e => e.Manhaj)
            .Include(e => e.ExamType)
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == id, ct);

        return exam == null ? null : MapExamEntityToDto(exam);
    }

    private GetExamDto MapExamEntityToDto(Exam e)
    {
        return new GetExamDto
        {
            Id = e.Id,
            ExamDegree = e.ExamDegree,
            ExamTypeId = e.ExamTypeId,
            ExamTypeName = e.ExamType?.Name ?? string.Empty,
            HalaqaId = e.HalaqaId,
            HalaqaName = e.Halaqa?.Name ?? string.Empty,
            ManhajId = e.ManhajId,
            ManhajName = e.Manhaj?.Name,
            ExamCategory = e.ExamCategory,
            StartDateTime = e.StartDateTime,
            EndDateTime = e.EndDateTime,
            UserId = e.UserId,
            Notes = e.Notes
        };
    }
}
