using Microsoft.EntityFrameworkCore;
using Ratel_Api.Features.AppreciationGrades.AppreciationAndGradesDto;
using Ratel_Api.Shared.ApiResponse;
using Ratel_Api.Shared.Data;
using Ratel_Api.Shared.Entities;
using Ratel_Api.Shared.Helpers;
using System.Net;
using static Ratel_Api.Shared.Helpers.Routing;

public class AppreciationGradeService : IAppreciationGradeService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<AppreciationGradeService> _logger;

    public AppreciationGradeService(ApplicationDbContext context, ILogger<AppreciationGradeService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<ApiResponse<PagedResponse<GetAppreciationGradeDto>>> GetAllAsync(
        int page = 1,
        int pageSize = 10,
        CancellationToken ct = default)
    {
        _logger.LogInformation("جلب كل مستويات التقدير (النسب المئوية)");

        var query = _context.AppreciationAndGrades
            .AsNoTracking()
            .Select(GetAppreciationGradeDto.Selector);

        var totalCount = await query.CountAsync(ct);
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);
        if (totalCount == 0)
        {
            return ApiResponse<PagedResponse<GetAppreciationGradeDto>>
                .Success(
                    PagedResponse<GetAppreciationGradeDto>.Success(
                        new List<GetAppreciationGradeDto>(),
                        0,
                        page,
                        pageSize
                    ),
                    "لا توجد مستويات تقدير"
                );
        }

        var response = PagedResponse<GetAppreciationGradeDto>.Success(items, totalCount, page, pageSize);

        return ApiResponse<PagedResponse<GetAppreciationGradeDto>>.Success(
            response,
            $"تم جلب مستويات التقدير بنجاح. الصفحة {page} من {response.Pagination.TotalPages}.");
    }

    public async Task<ApiResponse<GetAppreciationGradeDto>> GetByIdAsync(int id, CancellationToken ct = default)
    {
        _logger.LogInformation("جلب مستوى تقدير حسب الرقم");

        var grade = await _context.AppreciationAndGrades
            .AsNoTracking()
            .Where(g => g.Id == id)
            .Select(GetAppreciationGradeDto.Selector)
            .FirstOrDefaultAsync(ct);

        if (grade == null)
            return ApiResponse<GetAppreciationGradeDto>.Error(HttpStatusCode.NotFound, "Appreciation grade not found");

        return ApiResponse<GetAppreciationGradeDto>.Success(grade);
    }

    public async Task<ApiResponse<GetAppreciationGradeDto>> AddAsync(AddAppreciationAndGradesDto dto, CancellationToken ct = default)
    {
        _logger.LogInformation("إضافة مستوى تقدير جديد");

        if (dto.MinimumScore < 0 || dto.MaximumScore > 100 || dto.MinimumScore > dto.MaximumScore)
            return ApiResponse<GetAppreciationGradeDto>.Error(HttpStatusCode.BadRequest,
                "Invalid score range (0–100 and Min <= Max).");

        var appreciationExists = await _context.Appreciations
            .AnyAsync(a => a.Id == dto.AppreciationId, ct);

        if (!appreciationExists)
            return ApiResponse<GetAppreciationGradeDto>.Error(HttpStatusCode.BadRequest, "Appreciation not found.");

        // prevent overlapping ranges globally (since scale is shared)
        var overlaps = await _context.AppreciationAndGrades.AnyAsync(g =>
                (dto.MinimumScore >= g.MinimumScore && dto.MinimumScore <= g.MaximumScore) ||
                (dto.MaximumScore >= g.MinimumScore && dto.MaximumScore <= g.MaximumScore) ||
                (dto.MinimumScore <= g.MinimumScore && dto.MaximumScore >= g.MaximumScore),
            ct);

        if (overlaps)
            return ApiResponse<GetAppreciationGradeDto>.Error(HttpStatusCode.BadRequest,
                "Score range overlaps with an existing range.");

        var entity = AppreciationAndGrade.Create(dto);
        _context.AppreciationAndGrades.Add(entity);
        await _context.SaveChangesAsync(ct);

        return ApiResponse<GetAppreciationGradeDto>.Success(GetAppreciationGradeDto.Create(entity));
    }

    public async Task<ApiResponse<string>> UpdateAsync(int id, UpdateAppreciationAndGradesDto dto, CancellationToken ct = default)
    {
        _logger.LogInformation("تحديث مستوى تقدير");

        var entity = await _context.AppreciationAndGrades.FirstOrDefaultAsync(g => g.Id == id, ct);
        if (entity == null)
            return ApiResponse<string>.Error(HttpStatusCode.NotFound, "Appreciation grade not found");

        if (dto.MinimumScore < 0 || dto.MaximumScore > 100 || dto.MinimumScore > dto.MaximumScore)
            return ApiResponse<string>.Error(HttpStatusCode.BadRequest,
                "Invalid score range (0–100 and Min <= Max).");

        var appreciationExists = await _context.Appreciations
            .AnyAsync(a => a.Id == dto.AppreciationId, ct);

        if (!appreciationExists)
            return ApiResponse<string>.Error(HttpStatusCode.BadRequest, "Appreciation not found.");

        var overlaps = await _context.AppreciationAndGrades.AnyAsync(g =>
                g.Id != id &&
                (
                    (dto.MinimumScore >= g.MinimumScore && dto.MinimumScore <= g.MaximumScore) ||
                    (dto.MaximumScore >= g.MinimumScore && dto.MaximumScore <= g.MaximumScore) ||
                    (dto.MinimumScore <= g.MinimumScore && dto.MaximumScore >= g.MaximumScore)
                ),
            ct);

        if (overlaps)
            return ApiResponse<string>.Error(HttpStatusCode.BadRequest,
                "Score range overlaps with an existing range.");

        entity.AppreciationId = dto.AppreciationId;
        entity.MinimumScore = dto.MinimumScore;
        entity.MaximumScore = dto.MaximumScore;

        _context.AppreciationAndGrades.Update(entity);
        await _context.SaveChangesAsync(ct);

        return ApiResponse<string>.Success("Appreciation grade updated successfully");
    }

    public async Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken ct = default)
    {
        _logger.LogInformation("حذف مستوى تقدير");

        var entity = await _context.AppreciationAndGrades.FirstOrDefaultAsync(g => g.Id == id, ct);
        if (entity == null)
            return ApiResponse<string>.Error(HttpStatusCode.NotFound, "Appreciation grade not found");

        _context.AppreciationAndGrades.Remove(entity);
        await _context.SaveChangesAsync(ct);

        return ApiResponse<string>.Success("Appreciation grade deleted successfully");
    }

    public async Task<Appreciation?> ResolveAppreciationAsync(
        decimal finalScore,
        decimal baseScore,
        CancellationToken ct = default)
    {
        if (baseScore <= 0)
            throw new ArgumentException("Base score must be greater than zero.", nameof(baseScore));


        var percentage = (finalScore / baseScore) * 100m;
        if (percentage < 0) 
            percentage = 0;
        if (percentage > 100) 
            percentage = 100;

        var gradeRange = await _context.AppreciationAndGrades
            .Include(g => g.Appreciation)
            .FirstOrDefaultAsync(g =>
                percentage >= g.MinimumScore &&
                percentage <= g.MaximumScore,
                ct);

        return gradeRange?.Appreciation;
    }
}
