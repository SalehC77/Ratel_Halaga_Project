using Microsoft.EntityFrameworkCore;
using Ratel_Api.ApiResponse;
using Ratel_Api.Data;
using Ratel_Api.Dto.DailyRecords;
using Ratel_Api.Entities;
using Ratel_Api.enums;
using Ratel_Api.Helpers;
using Ratel_Api.Interfaces;
using System.Net;

namespace Ratel_Api.Services
{
    public class DailyRecordService : IDailyRecordService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<DailyRecordService> _logger;
        private readonly IAppreciationGradeService _appreciationGradeService;

        public DailyRecordService(
            ApplicationDbContext context,
            ILogger<DailyRecordService> logger,
            IAppreciationGradeService appreciationGradeService)
        {
            _context = context;
            _logger = logger;
            _appreciationGradeService = appreciationGradeService;
        }


        public async Task<ApiResponse<GetDailyRecordDto>> AddAsync(AddDailyRecordDto dto, CancellationToken ct = default)
        {
            _logger.LogInformation("إضافة سجل يومي جديد ({Type})", dto.Type);

            if (!ValidateSurahRange(dto.FromSurah, dto.FromNumber, dto.ToSurah, dto.ToNumber))
                return ApiResponse<GetDailyRecordDto>.Error(HttpStatusCode.BadRequest, "Invalid surah/ayah range.");

            var centerMarks = await _context.CenterMarks.AsNoTracking().FirstOrDefaultAsync(ct);
            if (centerMarks == null)
                return ApiResponse<GetDailyRecordDto>.Error(HttpStatusCode.BadRequest, "Center marks not configured.");

            return dto.Type == DailyRecordType.Memorization
                ? await AddMemorizationAsync(dto, centerMarks, ct)
                : await AddReviewAsync(dto, centerMarks, ct);
        }

        private async Task<ApiResponse<GetDailyRecordDto>> AddMemorizationAsync(AddDailyRecordDto dto, CenterMarks centerMarks, CancellationToken ct)
        {
            var baseScore = (decimal)centerMarks.DailyMemorizationMarks;

            var entity = new DailyMemorization
            {
                StudentId = dto.StudentId,
                Date = dto.Date.ToDateTime(TimeOnly.MinValue),
                FromSurah = dto.FromSurah.Trim(),
                ToSurah = dto.ToSurah.Trim(),
                FromNumber = dto.FromNumber,
                ToNumber = dto.ToNumber,
                BaseScore = baseScore
            };

            foreach (var m in dto.Mistakes)
            {
                entity.Mistakes.Add(new DailyMemorizationMistake
                {
                    MistakeTypeId = m.MistakeTypeId,
                    Count = m.Count
                });
            }

            _context.DailyMemorizations.Add(entity);
            await _context.SaveChangesAsync(ct);

            await _context.Entry(entity)
                .Collection(e => e.Mistakes)
                .Query()
                .Include(m => m.MistakeType)
                .LoadAsync(ct);

            var totalPenalty = entity.Mistakes.Sum(m => m.Count * m.MistakeType.PenaltyPerMistake);
            entity.TotalPenalty = totalPenalty;
            entity.FinalScore = Math.Max(0, entity.BaseScore - totalPenalty);

            var appreciation = await _appreciationGradeService.ResolveAppreciationAsync(
                entity.FinalScore, entity.BaseScore, ct);

            if (appreciation == null)
                return ApiResponse<GetDailyRecordDto>.Error(HttpStatusCode.BadRequest, "No appreciation range configured for this score.");

            entity.AppreciationId = appreciation.Id;

            await _context.SaveChangesAsync(ct);

            var dtoResult = await MapMemorizationToDtoAsync(entity.Id, ct);
            return ApiResponse<GetDailyRecordDto>.Success(dtoResult);
        }

        private async Task<ApiResponse<GetDailyRecordDto>> AddReviewAsync(AddDailyRecordDto dto, CenterMarks centerMarks, CancellationToken ct)
        {
            var baseScore = (decimal)centerMarks.DailyReviewMarks;

            var entity = new DailyReview
            {
                StudentID = dto.StudentId,
                Date = dto.Date,
                FromSurah = dto.FromSurah.Trim(),
                ToSurah = dto.ToSurah.Trim(),
                FromNumber = dto.FromNumber,
                ToNumber = dto.ToNumber,
                BaseScore = baseScore
            };

            foreach (var m in dto.Mistakes)
            {
                entity.Mistakes.Add(new DailyReviewMistake
                {
                    MistakeTypeId = m.MistakeTypeId,
                    Count = m.Count
                });
            }

            _context.DailyReviews.Add(entity);
            await _context.SaveChangesAsync(ct);

            await _context.Entry(entity)
                .Collection(e => e.Mistakes)
                .Query()
                .Include(m => m.MistakeType)
                .LoadAsync(ct);

            var totalPenalty = entity.Mistakes.Sum(m => m.Count * m.MistakeType.PenaltyPerMistake);
            entity.TotalPenalty = totalPenalty;
            entity.FinalScore = Math.Max(0, entity.BaseScore - totalPenalty);

            var appreciation = await _appreciationGradeService.ResolveAppreciationAsync(
                entity.FinalScore, entity.BaseScore, ct);

            if (appreciation == null)
                return ApiResponse<GetDailyRecordDto>.Error(HttpStatusCode.BadRequest, "No appreciation range configured for this score.");

            entity.AppreciationId = appreciation.Id;

            await _context.SaveChangesAsync(ct);

            var dtoResult = await MapReviewToDtoAsync(entity.Id, ct);
            return ApiResponse<GetDailyRecordDto>.Success(dtoResult);
        }


        public async Task<ApiResponse<GetDailyRecordDto>> UpdateAsync(int id, UpdateDailyRecordDto dto, CancellationToken ct = default)
        {
            _logger.LogInformation("تحديث سجل يومي ({Type}) رقم {Id}", dto.Type, id);

            if (!ValidateSurahRange(dto.FromSurah, dto.FromNumber, dto.ToSurah, dto.ToNumber))
                return ApiResponse<GetDailyRecordDto>.Error(HttpStatusCode.BadRequest, "Invalid surah/ayah range.");

            var centerMarks = await _context.CenterMarks.AsNoTracking().FirstOrDefaultAsync(ct);
            if (centerMarks == null)
                return ApiResponse<GetDailyRecordDto>.Error(HttpStatusCode.BadRequest, "Center marks not configured.");

            return dto.Type == DailyRecordType.Memorization
                ? await UpdateMemorizationAsync(id, dto, centerMarks, ct)
                : await UpdateReviewAsync(id, dto, centerMarks, ct);
        }

        private async Task<ApiResponse<GetDailyRecordDto>> UpdateMemorizationAsync(int id, UpdateDailyRecordDto dto, CenterMarks centerMarks, CancellationToken ct)
        {
            var entity = await _context.DailyMemorizations
                .Include(d => d.Mistakes)
                .FirstOrDefaultAsync(d => d.Id == id, ct);

            if (entity == null)
                return ApiResponse<GetDailyRecordDto>.Error(HttpStatusCode.NotFound, "Memorization record not found");

            entity.StudentId = dto.StudentId;
            entity.Date = dto.Date.ToDateTime(TimeOnly.MinValue);
            entity.FromSurah = dto.FromSurah.Trim();
            entity.ToSurah = dto.ToSurah.Trim();
            entity.FromNumber = dto.FromNumber;
            entity.ToNumber = dto.ToNumber;

            entity.BaseScore = (decimal)centerMarks.DailyMemorizationMarks;

            _context.DailyMemorizationMistakes.RemoveRange(entity.Mistakes);
            entity.Mistakes.Clear();

            foreach (var m in dto.Mistakes)
            {
                entity.Mistakes.Add(new DailyMemorizationMistake
                {
                    MistakeTypeId = m.MistakeTypeId,
                    Count = m.Count
                });
            }

            await _context.SaveChangesAsync(ct);

            await _context.Entry(entity)
                .Collection(e => e.Mistakes)
                .Query()
                .Include(m => m.MistakeType)
                .LoadAsync(ct);

            var totalPenalty = entity.Mistakes.Sum(m => m.Count * m.MistakeType.PenaltyPerMistake);
            entity.TotalPenalty = totalPenalty;
            entity.FinalScore = Math.Max(0, entity.BaseScore - totalPenalty);

            var appreciation = await _appreciationGradeService.ResolveAppreciationAsync(
                entity.FinalScore, entity.BaseScore, ct);

            if (appreciation == null)
                return ApiResponse<GetDailyRecordDto>.Error(HttpStatusCode.BadRequest, "No appreciation range configured for this score.");

            entity.AppreciationId = appreciation.Id;

            await _context.SaveChangesAsync(ct);

            var dtoResult = await MapMemorizationToDtoAsync(entity.Id, ct);
            return ApiResponse<GetDailyRecordDto>.Success(dtoResult);
        }

        private async Task<ApiResponse<GetDailyRecordDto>> UpdateReviewAsync(int id, UpdateDailyRecordDto dto, CenterMarks centerMarks, CancellationToken ct)
        {
            var entity = await _context.DailyReviews
                .Include(d => d.Mistakes)
                .FirstOrDefaultAsync(d => d.Id == id, ct);

            if (entity == null)
                return ApiResponse<GetDailyRecordDto>.Error(HttpStatusCode.NotFound, "Review record not found");

            entity.StudentID = dto.StudentId;
            entity.Date = dto.Date;
            entity.FromSurah = dto.FromSurah.Trim();
            entity.ToSurah = dto.ToSurah.Trim();
            entity.FromNumber = dto.FromNumber;
            entity.ToNumber = dto.ToNumber;

            entity.BaseScore = (decimal)centerMarks.DailyReviewMarks;

            _context.DailyReviewMistakes.RemoveRange(entity.Mistakes);
            entity.Mistakes.Clear();

            foreach (var m in dto.Mistakes)
            {
                entity.Mistakes.Add(new DailyReviewMistake
                {
                    MistakeTypeId = m.MistakeTypeId,
                    Count = m.Count
                });
            }

            await _context.SaveChangesAsync(ct);

            await _context.Entry(entity)
                .Collection(e => e.Mistakes)
                .Query()
                .Include(m => m.MistakeType)
                .LoadAsync(ct);

            var totalPenalty = entity.Mistakes.Sum(m => m.Count * m.MistakeType.PenaltyPerMistake);
            entity.TotalPenalty = totalPenalty;
            entity.FinalScore = Math.Max(0, entity.BaseScore - totalPenalty);

            var appreciation = await _appreciationGradeService.ResolveAppreciationAsync(
                entity.FinalScore, entity.BaseScore, ct);

            if (appreciation == null)
                return ApiResponse<GetDailyRecordDto>.Error(HttpStatusCode.BadRequest, "No appreciation range configured for this score.");

            entity.AppreciationId = appreciation.Id;

            await _context.SaveChangesAsync(ct);

            var dtoResult = await MapReviewToDtoAsync(entity.Id, ct);
            return ApiResponse<GetDailyRecordDto>.Success(dtoResult);
        }


        public async Task<ApiResponse<string>> DeleteAsync(int id, DailyRecordType type, CancellationToken ct = default)
        {
            if (type == DailyRecordType.Memorization)
            {
                var entity = await _context.DailyMemorizations.FirstOrDefaultAsync(d => d.Id == id, ct);
                if (entity == null)
                    return ApiResponse<string>.Error(HttpStatusCode.NotFound, "Memorization record not found");

                _context.DailyMemorizations.Remove(entity);
            }
            else
            {
                var entity = await _context.DailyReviews.FirstOrDefaultAsync(d => d.Id == id, ct);
                if (entity == null)
                    return ApiResponse<string>.Error(HttpStatusCode.NotFound, "Review record not found");

                _context.DailyReviews.Remove(entity);
            }

            await _context.SaveChangesAsync(ct);
            return ApiResponse<string>.Success("Record deleted successfully.");
        }


        public async Task<ApiResponse<GetDailyRecordDto>> GetByIdAsync(int id, DailyRecordType type, CancellationToken ct = default)
        {
            if (type == DailyRecordType.Memorization)
            {
                var dto = await MapMemorizationToDtoAsync(id, ct);
                if (dto == null)
                    return ApiResponse<GetDailyRecordDto>.Error(HttpStatusCode.NotFound, "Memorization record not found");
                return ApiResponse<GetDailyRecordDto>.Success(dto);
            }
            else
            {
                var dto = await MapReviewToDtoAsync(id, ct);
                if (dto == null)
                    return ApiResponse<GetDailyRecordDto>.Error(HttpStatusCode.NotFound, "Review record not found");
                return ApiResponse<GetDailyRecordDto>.Success(dto);
            }
        }


        public async Task<ApiResponse<PagedResponse<GetDailyRecordDto>>> GetAllAsync(DailyRecordFilterDto filter, CancellationToken ct = default)
        {
            _logger.LogInformation("جلب كل السجلات اليومية مع الفلاتر و الترقيم");

     

            if (filter.Type == DailyRecordType.Memorization)
            {
                var query = _context.DailyMemorizations
                    .Include(d => d.Student)
                    .Include(d => d.Appreciation)
                    .Include(d => d.Mistakes)
                    .ThenInclude(m => m.MistakeType)
                    .AsNoTracking()
                    .AsQueryable();

                if (filter.StudentId.HasValue)
                    query = query.Where(d => d.StudentId == filter.StudentId.Value);

                if (filter.FromDate.HasValue)
                {
                    var from = filter.FromDate.Value.ToDateTime(TimeOnly.MinValue);
                    query = query.Where(d => d.Date >= from);
                }

                if (filter.ToDate.HasValue)
                {
                    var to = filter.ToDate.Value.ToDateTime(TimeOnly.MaxValue);
                    query = query.Where(d => d.Date <= to);
                }

                var totalCount = await query.CountAsync(ct);
                if (totalCount == 0)
                {
                    return ApiResponse<PagedResponse<GetDailyRecordDto>>
                        .Success(
                            PagedResponse<GetDailyRecordDto>.Success(
                                new List<GetDailyRecordDto>(),
                                0,
                                filter.Page,
                                filter.PageSize
                            ),
                            "لا توجد سجلات يومية للحفظ"
                        );
                }

                var entities = await query
                    .OrderByDescending(d => d.Date)
                    .Skip((filter.Page - 1) *filter.PageSize)
                    .Take(filter.PageSize)
                    .ToListAsync(ct);

                var result = entities.Select(MapMemorizationEntityToDto).ToList();

                var paginated = PagedResponse<GetDailyRecordDto>.Success(result, totalCount, filter.Page, filter.PageSize);
                return ApiResponse<PagedResponse<GetDailyRecordDto>>.Success(paginated);
            }

            if (filter.Type == DailyRecordType.Review)
            {
                var query = _context.DailyReviews
                    .Include(d => d.Appreciation)
                    .Include(d => d.Mistakes).ThenInclude(m => m.MistakeType)
                    .AsNoTracking()
                    .AsQueryable();

                if (filter.StudentId.HasValue)
                    query = query.Where(d => d.StudentID == filter.StudentId.Value);

                if (filter.FromDate.HasValue)
                {
                    var from = filter.FromDate.Value;
                    query = query.Where(d => d.Date >= from);
                }

                if (filter.ToDate.HasValue)
                {
                    var to = filter.ToDate.Value;
                    query = query.Where(d => d.Date <= to);
                }

                var totalCount = await query.CountAsync(ct);
                if (totalCount == 0)
                {
                    return ApiResponse<PagedResponse<GetDailyRecordDto>>
                        .Success(
                            PagedResponse<GetDailyRecordDto>.Success(
                                new List<GetDailyRecordDto>(),
                                0,
                                filter.Page,
                                filter.PageSize
                            ),
                            "لا توجد سجلات يومية للمراجعة"
                        );
                }

                var entities = await query
                    .OrderByDescending(d => d.Date)
                    .Skip((filter.Page - 1) * filter.PageSize)
                    .Take(filter.PageSize)
                    .ToListAsync(ct);

                var result = entities.Select(MapReviewEntityToDto).ToList();

                var paginated = PagedResponse<GetDailyRecordDto>.Success(result, totalCount, filter.Page, filter.PageSize);
                return ApiResponse<PagedResponse<GetDailyRecordDto>>.Success(paginated);
            }

            var all = new List<GetDailyRecordDto>();

            {
                var qMem = _context.DailyMemorizations
                    .Include(d => d.Student)
                    .Include(d => d.Appreciation)
                    .Include(d => d.Mistakes).ThenInclude(m => m.MistakeType)
                    .AsNoTracking()
                    .AsQueryable();

                if (filter.StudentId.HasValue)
                    qMem = qMem.Where(d => d.StudentId == filter.StudentId.Value);

                if (filter.FromDate.HasValue)
                {
                    var from = filter.FromDate.Value.ToDateTime(TimeOnly.MinValue);
                    qMem = qMem.Where(d => d.Date >= from);
                }

                if (filter.ToDate.HasValue)
                {
                    var to = filter.ToDate.Value.ToDateTime(TimeOnly.MaxValue);
                    qMem = qMem.Where(d => d.Date <= to);
                }

                var memList = await qMem.ToListAsync(ct);
                all.AddRange(memList.Select(MapMemorizationEntityToDto));
            }

            {
                var qRev = _context.DailyReviews
                    .Include(d => d.Appreciation)
                    .Include(d => d.Mistakes).ThenInclude(m => m.MistakeType)
                    .AsNoTracking()
                    .AsQueryable();

                if (filter.StudentId.HasValue)
                    qRev = qRev.Where(d => d.StudentID == filter.StudentId.Value);

                if (filter.FromDate.HasValue)
                {
                    var from = filter.FromDate.Value;
                    qRev = qRev.Where(d => d.Date >= from);
                }

                if (filter.ToDate.HasValue)
                {
                    var to = filter.ToDate.Value;
                    qRev = qRev.Where(d => d.Date <= to);
                }

                var revList = await qRev.ToListAsync(ct);
                all.AddRange(revList.Select(MapReviewEntityToDto));
            }

            var totalCombined = all.Count;
            if (totalCombined == 0)
            {
                return ApiResponse<PagedResponse<GetDailyRecordDto>>
                    .Success(
                        PagedResponse<GetDailyRecordDto>.Success(
                            new List<GetDailyRecordDto>(),
                            0,
                            filter.Page,
                            filter.PageSize
                        ),
                        "لا توجد سجلات يومية"
                    );
            }

            var ordered = all
                .OrderByDescending(r => r.Date)
                .Skip((filter.Page - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToList();

            var paginatedBoth = PagedResponse<GetDailyRecordDto>.Success(
                ordered,
                totalCombined,
                filter.Page,
                filter.PageSize);

            return ApiResponse<PagedResponse<GetDailyRecordDto>>.Success(paginatedBoth);
        }

  

        private bool ValidateSurahRange(string fromSurah, int fromAyah, string toSurah, int toAyah)
        {
            return UthmaniMushaf.IsValidDailyReviewRange(fromSurah, fromAyah, toSurah, toAyah);
        }

        private async Task<GetDailyRecordDto?> MapMemorizationToDtoAsync(int id, CancellationToken ct)
        {
            var entity = await _context.DailyMemorizations
                .Include(d => d.Student)
                .Include(d => d.Appreciation)
                .Include(d => d.Mistakes).ThenInclude(m => m.MistakeType)
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.Id == id, ct);

            return entity == null ? null : MapMemorizationEntityToDto(entity);
        }

        private async Task<GetDailyRecordDto?> MapReviewToDtoAsync(int id, CancellationToken ct)
        {
            var entity = await _context.DailyReviews
                .Include(d => d.Appreciation)
                .Include(d => d.Mistakes).ThenInclude(m => m.MistakeType)
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.Id == id, ct);

            return entity == null ? null : MapReviewEntityToDto(entity);
        }

        private GetDailyRecordDto MapMemorizationEntityToDto(DailyMemorization d)
        {
            return new GetDailyRecordDto
            {
                Id = d.Id,
                Type = DailyRecordType.Memorization,
                StudentId = d.StudentId,
                StudentName = d.Student?.StudentName ?? string.Empty, // adjust property name
                Date = DateOnly.FromDateTime(d.Date),
                FromSurah = d.FromSurah,
                ToSurah = d.ToSurah,
                FromNumber = d.FromNumber,
                ToNumber = d.ToNumber,
                BaseScore = d.BaseScore,
                FinalScore = d.FinalScore,
                TotalPenalty = d.TotalPenalty,
                AppreciationId = d.AppreciationId,
                AppreciationName = d.Appreciation?.AppreciationName ?? string.Empty,
                Mistakes = d.Mistakes.Select(m => new DailyRecordMistakeDto
                {
                    MistakeTypeId = m.MistakeTypeId,
                    MistakeTypeName = m.MistakeType?.Name ?? string.Empty,
                    Count = m.Count,
                    PenaltyPerMistake = m.MistakeType?.PenaltyPerMistake ?? 0
                }).ToList()
            };
        }

        private GetDailyRecordDto MapReviewEntityToDto(DailyReview d)
        {
            return new GetDailyRecordDto
            {
                Id = d.Id,
                Type = DailyRecordType.Review,
                StudentId = d.StudentID,
                StudentName = string.Empty,
                Date = d.Date,
                FromSurah = d.FromSurah,
                ToSurah = d.ToSurah,
                FromNumber = d.FromNumber,
                ToNumber = d.ToNumber,
                BaseScore = d.BaseScore,
                FinalScore = d.FinalScore,
                TotalPenalty = d.TotalPenalty,
                AppreciationId = d.AppreciationId,
                AppreciationName = d.Appreciation?.AppreciationName ?? string.Empty,
                Mistakes = d.Mistakes.Select(m => new DailyRecordMistakeDto
                {
                    MistakeTypeId = m.MistakeTypeId,
                    MistakeTypeName = m.MistakeType?.Name ?? string.Empty,
                    Count = m.Count,
                    PenaltyPerMistake = m.MistakeType?.PenaltyPerMistake ?? 0
                }).ToList()
            };
        }
    }
}
