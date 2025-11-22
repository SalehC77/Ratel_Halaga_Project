using Microsoft.AspNetCore.Mvc;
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
                    .Skip((filter.Page - 1) * filter.PageSize)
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

        public async Task<ApiResponse<GetDailyRecordDto>> GetByIdAsync(
            int id,
            [FromQuery] DailyRecordType type,
            CancellationToken ct = default)
        {
            if (type == DailyRecordType.Both)
            {
                return ApiResponse<GetDailyRecordDto>.Error(
                    HttpStatusCode.BadRequest,
                    "لا يمكن استخدام النوع (Both) في جلب سجل واحد. يرجى تحديد الحفظ أو المراجعة فقط.");
            }

            if (type == DailyRecordType.Memorization)
            {
                var dto = await MapMemorizationToDtoAsync(id, ct);
                if (dto == null)
                    return ApiResponse<GetDailyRecordDto>.Error(
                        HttpStatusCode.NotFound,
                        "Memorization record not found");

                return ApiResponse<GetDailyRecordDto>.Success(dto);
            }
            else 
            {
                var dto = await MapReviewToDtoAsync(id, ct);
                if (dto == null)
                    return ApiResponse<GetDailyRecordDto>.Error(
                        HttpStatusCode.NotFound,
                        "Review record not found");

                return ApiResponse<GetDailyRecordDto>.Success(dto);
            }
        }



        private bool ValidateSurahRange(string fromSurah, int fromAyah, string toSurah, int toAyah)
        {
            return UthmaniMushaf.IsValidDailyReviewRange(fromSurah, fromAyah, toSurah, toAyah);
        }
        private bool ValidateSurahRange(DailyRecordPartInputDto part)
        {
            if (part == null) return false;

            return ValidateSurahRange(
                part.FromSurah,
                part.FromNumber,
                part.ToSurah,
                part.ToNumber);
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
                StudentName = d.Student?.StudentName ?? string.Empty,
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


        public async Task<ApiResponse<GetDailyRecordResultDto>> AddAsync(
            AddDailyRecordDto dto,
            CancellationToken ct = default)
        {
            var strategy = _context.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await _context.Database.BeginTransactionAsync(ct);

                try
                {
                    _logger.LogInformation("إضافة سجل يومي جديد ({Type})", dto.Type);

                    if (dto.Type == DailyRecordType.Memorization || dto.Type == DailyRecordType.Both)
                    {
                        if (dto.Memorization == null || !ValidateSurahRange(dto.Memorization))
                            return ApiResponse<GetDailyRecordResultDto>.Error(
                                HttpStatusCode.BadRequest,
                                "Invalid memorization surah/ayah range."
                            );
                    }

                    if (dto.Type == DailyRecordType.Review || dto.Type == DailyRecordType.Both)
                    {
                        if (dto.Review == null || !ValidateSurahRange(dto.Review))
                            return ApiResponse<GetDailyRecordResultDto>.Error(
                                HttpStatusCode.BadRequest,
                                "Invalid review surah/ayah range."
                            );
                    }

                    var centerMarks = await _context.CenterMarks.AsNoTracking().FirstOrDefaultAsync(ct);
                    if (centerMarks == null)
                        return ApiResponse<GetDailyRecordResultDto>.Error(
                            HttpStatusCode.BadRequest,
                            "Center marks not configured."
                        );

                    var date = dto.Date;
                    var memDateTime = date.ToDateTime(TimeOnly.MinValue);

                    if (dto.Type == DailyRecordType.Memorization || dto.Type == DailyRecordType.Both)
                    {
                        var memExists = await _context.DailyMemorizations
                            .AnyAsync(d => d.StudentId == dto.StudentId && d.Date == memDateTime, ct);

                        if (memExists)
                            return ApiResponse<GetDailyRecordResultDto>.Error(
                                HttpStatusCode.BadRequest,
                                "لا يمكن للطالب إضافة أكثر من سجل حفظ في نفس اليوم."
                            );
                    }

                    if (dto.Type == DailyRecordType.Review || dto.Type == DailyRecordType.Both)
                    {
                        var reviewExists = await _context.DailyReviews
                            .AnyAsync(d => d.StudentID == dto.StudentId && d.Date == date, ct);

                        if (reviewExists)
                            return ApiResponse<GetDailyRecordResultDto>.Error(
                                HttpStatusCode.BadRequest,
                                "لا يمكن للطالب إضافة أكثر من سجل مراجعة في نفس اليوم."
                            );
                    }

                    GetDailyRecordResultDto? combined = null;

                    switch (dto.Type)
                    {
                        case DailyRecordType.Memorization:
                            {
                                var memResult = await AddMemorizationAsync(
                                    dto,
                                    centerMarks,
                                    ct);

                                if (!memResult.IsSuccess)
                                {
                                    await transaction.RollbackAsync(ct);
                                    return ApiResponse<GetDailyRecordResultDto>.Error(
                                        memResult.StatusCode,
                                        memResult.Message,
                                        memResult.Errors
                                    );
                                }

                                combined = new GetDailyRecordResultDto
                                {
                                    Type = DailyRecordType.Memorization,
                                    Memorization = memResult.Data,
                                    Review = null
                                };

                                break;
                            }

                        case DailyRecordType.Review:
                            {
                                var reviewResult = await AddReviewAsync(
                                    dto,
                                    centerMarks,
                                    ct);

                                if (!reviewResult.IsSuccess)
                                {
                                    await transaction.RollbackAsync(ct);
                                    return ApiResponse<GetDailyRecordResultDto>.Error(
                                        reviewResult.StatusCode,
                                        reviewResult.Message,
                                        reviewResult.Errors
                                    );
                                }

                                combined = new GetDailyRecordResultDto
                                {
                                    Type = DailyRecordType.Review,
                                    Memorization = null,
                                    Review = reviewResult.Data
                                };

                                break;
                            }

                        case DailyRecordType.Both:
                            {
                                var memResult = await AddMemorizationAsync(
                                    dto,
                                    centerMarks,
                                    ct);

                                if (!memResult.IsSuccess)
                                {
                                    await transaction.RollbackAsync(ct);
                                    return ApiResponse<GetDailyRecordResultDto>.Error(
                                        memResult.StatusCode,
                                        memResult.Message,
                                        memResult.Errors
                                    );
                                }

                                var reviewResult = await AddReviewAsync(
                                    dto,
                                    centerMarks,
                                    ct);

                                if (!reviewResult.IsSuccess)
                                {
                                    await transaction.RollbackAsync(ct);
                                    return ApiResponse<GetDailyRecordResultDto>.Error(
                                        reviewResult.StatusCode,
                                        reviewResult.Message,
                                        reviewResult.Errors
                                    );
                                }

                                combined = new GetDailyRecordResultDto
                                {
                                    Type = DailyRecordType.Both,
                                    Memorization = memResult.Data,
                                    Review = reviewResult.Data
                                };

                                break;
                            }

                        default:
                            await transaction.RollbackAsync(ct);
                            return ApiResponse<GetDailyRecordResultDto>.Error(
                                HttpStatusCode.BadRequest,
                                "Invalid record type."
                            );
                    }

                    await transaction.CommitAsync(ct);

                    return ApiResponse<GetDailyRecordResultDto>.Success(combined!);
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync(ct);
                    _logger.LogError(ex, "Error while adding daily record");

                    return ApiResponse<GetDailyRecordResultDto>.Error(
                        HttpStatusCode.InternalServerError,
                        "حدث خطأ أثناء إضافة السجل اليومي"
                    );
                }
            });
        }



        private async Task<ApiResponse<GetDailyRecordDto>> AddMemorizationAsync(
            AddDailyRecordDto dto,
            CenterMarks centerMarks,
            CancellationToken ct)
        {
            var baseScore = (decimal)centerMarks.DailyMemorizationMarks;

            var entity = new DailyMemorization
            {
                StudentId = dto.StudentId,
                Date = dto.Date.ToDateTime(TimeOnly.MinValue),
                FromSurah = dto.Memorization.FromSurah.Trim(),
                ToSurah = dto.Memorization.ToSurah.Trim(),
                FromNumber = dto.Memorization.FromNumber,
                ToNumber = dto.Memorization.ToNumber,
                BaseScore = baseScore,
                
            };

            foreach (var m in dto.Memorization.Mistakes)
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
                return ApiResponse<GetDailyRecordDto>.Error(
                    HttpStatusCode.BadRequest,
                    "No appreciation range configured for this score."
                );

            entity.AppreciationId = appreciation.Id;

            await _context.SaveChangesAsync(ct);

            await _context.Entry(entity)
                .Reference(e => e.Appreciation)
                .LoadAsync(ct);

            var dtoResult = MapMemorizationEntityToDto(entity); 
            return ApiResponse<GetDailyRecordDto>.Success(dtoResult);
        }
        private async Task<ApiResponse<GetDailyRecordDto>> AddReviewAsync(
            AddDailyRecordDto dto,
            CenterMarks centerMarks,
            CancellationToken ct)
        {
            var baseScore = (decimal)centerMarks.DailyReviewMarks;

            var entity = new DailyReview
            {
                StudentID = dto.StudentId,
                Date = dto.Date,
                FromSurah = dto.Review.FromSurah.Trim(),
                ToSurah = dto.Review.ToSurah.Trim(),
                FromNumber = dto.Review.FromNumber,
                ToNumber = dto.Review.ToNumber,
                BaseScore = baseScore
            };

            foreach (var m in dto.Review.Mistakes)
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
                return ApiResponse<GetDailyRecordDto>.Error(
                    HttpStatusCode.BadRequest,
                    "No appreciation range configured for this score."
                );

            entity.AppreciationId = appreciation.Id;

            await _context.SaveChangesAsync(ct);

            await _context.Entry(entity)
                .Reference(e => e.Appreciation)
                .LoadAsync(ct);

            var dtoResult = MapReviewEntityToDto(entity); 
            return ApiResponse<GetDailyRecordDto>.Success(dtoResult);
        }



        public async Task<ApiResponse<string>> UpdateAsync(
            int id,
            UpdateDailyRecordDto dto,
            CancellationToken ct = default)
        {
            var strategy = _context.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await _context.Database.BeginTransactionAsync(ct);

                try
                {
                    _logger.LogInformation("تحديث سجل يومي ({Type}) رقم {Id}", dto.Type, id);

                    if (dto.Type == DailyRecordType.Memorization)
                    {
                        if (dto.Memorization == null || !ValidateSurahRange(dto.Memorization))
                            return ApiResponse<string>.Error(
                                HttpStatusCode.BadRequest,
                                "Invalid memorization surah/ayah range.");
                    }
                    else if (dto.Type == DailyRecordType.Review)
                    {
                        if (dto.Review == null || !ValidateSurahRange(dto.Review))
                            return ApiResponse<string>.Error(
                                HttpStatusCode.BadRequest,
                                "Invalid review surah/ayah range.");
                    }
                    else if (dto.Type == DailyRecordType.Both)
                    {
                        return ApiResponse<string>.Error(
                            HttpStatusCode.BadRequest,
                            "لا يمكن تحديث الحفظ والمراجعة معاً في طلب واحد. حدّد نوعاً واحداً فقط.");
                    }

                    var centerMarks = await _context.CenterMarks.AsNoTracking().FirstOrDefaultAsync(ct);
                    if (centerMarks == null)
                        return ApiResponse<string>.Error(
                            HttpStatusCode.BadRequest,
                            "Center marks not configured.");

                    ApiResponse<string> result;

                    switch (dto.Type)
                    {
                        case DailyRecordType.Memorization:
                            result = await UpdateMemorizationAsync(
                                id,
                                dto.StudentId,
                                dto.Date,
                                dto.Memorization!,
                                centerMarks,
                                ct);
                            break;

                        case DailyRecordType.Review:
                            result = await UpdateReviewAsync(
                                id,
                                dto.StudentId,
                                dto.Date,
                                dto.Review!,
                                centerMarks,
                                ct);
                            break;

                        default:
                            return ApiResponse<string>.Error(
                                HttpStatusCode.BadRequest,
                                "Invalid record type.");
                    }

                    if (!result.IsSuccess)
                    {
                        await transaction.RollbackAsync(ct);
                        return result;
                    }

                    await transaction.CommitAsync(ct);
                    return result;
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync(ct);
                    _logger.LogError(ex, "Error while updating daily record");

                    return ApiResponse<string>.Error(
                        HttpStatusCode.InternalServerError,
                        "حدث خطأ أثناء تحديث السجل اليومي");
                }
            });
        }



        private async Task<ApiResponse<string>> UpdateMemorizationAsync(
     int id,
     int studentId,
     DateOnly date,
     DailyRecordPartInputDto part,
     CenterMarks centerMarks,
     CancellationToken ct)
        {
            var entity = await _context.DailyMemorizations
                .Include(d => d.Mistakes)
                .ThenInclude(m => m.MistakeType)
                .Include(d => d.Appreciation)
                .Include(d => d.Student)
                .FirstOrDefaultAsync(d => d.Id == id, ct);

            if (entity == null)
                return ApiResponse<string>.Error(
                    HttpStatusCode.NotFound,
                    "Memorization record not found");

            entity.StudentId = studentId;
            entity.Date = date.ToDateTime(TimeOnly.MinValue);
            entity.FromSurah = part.FromSurah.Trim();
            entity.ToSurah = part.ToSurah.Trim();
            entity.FromNumber = part.FromNumber;
            entity.ToNumber = part.ToNumber;

            entity.BaseScore = (decimal)centerMarks.DailyMemorizationMarks;

            _context.DailyMemorizationMistakes.RemoveRange(entity.Mistakes);
            entity.Mistakes.Clear();

            foreach (var m in part.Mistakes)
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
                return ApiResponse<string>.Error(
                    HttpStatusCode.BadRequest,
                    "No appreciation range configured for this score.");

            entity.AppreciationId = appreciation.Id;

            await _context.SaveChangesAsync(ct);

            return ApiResponse<string>.Success("تم تحديث سجل الحفظ بنجاح");
        }

        private async Task<ApiResponse<string>> UpdateReviewAsync(
      int id,
      int studentId,
      DateOnly date,
      DailyRecordPartInputDto part,
      CenterMarks centerMarks,
      CancellationToken ct)
        {
            var entity = await _context.DailyReviews
                .Include(d => d.Mistakes)
                .ThenInclude(m => m.MistakeType)
                .Include(d => d.Appreciation)
                .FirstOrDefaultAsync(d => d.Id == id, ct);

            if (entity == null)
                return ApiResponse<string>.Error(
                    HttpStatusCode.NotFound,
                    "Review record not found");

            entity.StudentID = studentId;
            entity.Date = date;
            entity.FromSurah = part.FromSurah.Trim();
            entity.ToSurah = part.ToSurah.Trim();
            entity.FromNumber = part.FromNumber;
            entity.ToNumber = part.ToNumber;

            entity.BaseScore = (decimal)centerMarks.DailyReviewMarks;

            _context.DailyReviewMistakes.RemoveRange(entity.Mistakes);
            entity.Mistakes.Clear();

            foreach (var m in part.Mistakes)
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
                return ApiResponse<string>.Error(
                    HttpStatusCode.BadRequest,
                    "No appreciation range configured for this score.");

            entity.AppreciationId = appreciation.Id;

            await _context.SaveChangesAsync(ct);

            return ApiResponse<string>.Success("تم تحديث سجل المراجعة بنجاح");
        }


        public async Task<ApiResponse<string>> DeleteAsync(
            int id,
            DailyRecordType type,
            CancellationToken ct = default)
        {
            _logger.LogInformation("حذف سجل يومي ({Type}) رقم {Id}", type, id);

            if (type == DailyRecordType.Both)
            {
                return ApiResponse<string>.Error(
                    HttpStatusCode.BadRequest,
                    "لا يمكن حذف الحفظ والمراجعة معاً باستخدام معرّف واحد. يرجى تحديد نوع واحد فقط.");
            }

            if (type == DailyRecordType.Memorization)
            {
                var entity = await _context.DailyMemorizations
                    .FirstOrDefaultAsync(d => d.Id == id, ct);

                if (entity == null)
                    return ApiResponse<string>.Error(
                        HttpStatusCode.NotFound,
                        "لم يتم العثور على سجل الحفظ");

                _context.DailyMemorizations.Remove(entity);
            }
            else 
            {
                var entity = await _context.DailyReviews
                    .FirstOrDefaultAsync(d => d.Id == id, ct);

                if (entity == null)
                    return ApiResponse<string>.Error(
                        HttpStatusCode.NotFound,
                        "لم يتم العثور على سجل المراجعة");

                _context.DailyReviews.Remove(entity);
            }

            await _context.SaveChangesAsync(ct);

            return ApiResponse<string>.Success("تم حذف السجل بنجاح");
        }




    }
}
