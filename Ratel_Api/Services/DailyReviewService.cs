//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.Logging;
//using Ratel_Api.ApiResponse;
//using Ratel_Api.Data;
//using Ratel_Api.Dto.DailyReviews;
//using Ratel_Api.Entities;
//using Ratel_Api.Helpers;
//using Ratel_Api.Helpers.Ratel_Api.Helpers;
//using Ratel_Api.Interfaces;
//using System;
//using System.Linq;
//using System.Net;
//using System.Threading;
//using System.Threading.Tasks;

//namespace Ratel_Api.Services
//{
//    public class DailyReviewService : IDailyReviewService
//    {
//        private readonly ApplicationDbContext _context;
//        private readonly ILogger<DailyReviewService> _logger;
//        private const string BaseScoreSettingKey = "DailyReview.BaseScore";

//        public DailyReviewService(ApplicationDbContext context, ILogger<DailyReviewService> logger)
//        {
//            _context = context;
//            _logger = logger;
//        }

//        public async Task<ApiResponse<PagedResponse<GetDailyReviewDto>>> GetAllAsync(
//            int page = 1,
//            int pageSize = 10,
//            DateOnly? from = null,
//            DateOnly? to = null,
//            CancellationToken ct = default)
//        {
//            _logger.LogInformation("GetAll DailyReviews: page={Page}, pageSize={PageSize}, studentId={StudentId}, from={From}, to={To}", page, pageSize, from, to);

//            try
//            {
//                var q = _context.DailyReviews
//                    .AsNoTracking()
//                    .Include(d => d.Student)
//                    .Select(d => new GetDailyReviewDto
//                    {
//                        Id = d.Id,
//                        StudentId = d.StudentID,
//                        StudentName = d.Student.StudentName,
//                        Date = d.Date,
//                        FromSurah = d.FromSurah,
//                        ToSurah = d.ToSurah,
//                        FromNumber = d.FromNumber,
//                        ToNumber = d.ToNumber,
//                        BaseScore = d.BaseScore,
//                        Penalty = d.Penalty,
//                        FinalScore = d.FinalScore,
//                        AppreciationName = d.AppreciationName
//                    });

//                if (from.HasValue) 
//                    q = q.Where(x => x.Date >= from.Value);
//                if (to.HasValue)
//                    q = q.Where(x => x.Date <= to.Value);

//                var total = await q.CountAsync(ct);
//                var list = await q.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);

//                if (!list.Any())
//                    return ApiResponse<PagedResponse<GetDailyReviewDto>>.Error(HttpStatusCode.NotFound, "لا توجد سجلات مراجعة يومية");

//                var resp = PagedResponse<GetDailyReviewDto>.Success(list, total, page, pageSize);
//                return ApiResponse<PagedResponse<GetDailyReviewDto>>.Success(resp, "تم استرداد السجلات بنجاح");
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error in GetAllAsync for DailyReviewService");
//                return ApiResponse<PagedResponse<GetDailyReviewDto>>.Error(HttpStatusCode.InternalServerError, ex.Message);
//            }
//        }

//        public async Task<ApiResponse<GetDailyReviewDetailsDto>> GetByIdAsync(int id, CancellationToken ct = default)
//        {
//            _logger.LogInformation("GetById DailyReview: id={Id}", id);
//            try
//            {
//                var dr = await _context.DailyReviews
//                    .AsNoTracking()
//                    .Include(d => d.DailyReviewMistakes).ThenInclude(m => m.MistakeType)
//                    .Include(d => d.Student)
//                    .FirstOrDefaultAsync(d => d.Id == id, ct);

//                if (dr == null)
//                    return ApiResponse<GetDailyReviewDetailsDto>.Error(HttpStatusCode.NotFound, "السجل غير موجود");

//                var dto = new GetDailyReviewDetailsDto
//                {
//                    Id = dr.Id,
//                    StudentId = dr.StudentID,
//                    StudentName = dr.Student?.StudentName ?? string.Empty,
//                    Date = dr.Date,
//                    FromSurah = dr.FromSurah,
//                    ToSurah = dr.ToSurah,
//                    FromNumber = dr.FromNumber,
//                    ToNumber = dr.ToNumber,
//                    BaseScore = dr.BaseScore,
//                    Penalty = dr.Penalty,
//                    FinalScore = dr.FinalScore,
//                    AppreciationName = _context.Appreciations(s=>s.),
//                    Mistakes = dr.DailyReviewMistakes?.Select(m => new DailyReviewMistakeDto
//                    {
//                        MistakeTypeId = m.MistakeTypeID,
//                        MistakeCount = m.MistakeCount
//                    }).ToList() ?? new()
//                };

//                return ApiResponse<GetDailyReviewDetailsDto>.Success(dto);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error in GetByIdAsync for DailyReviewService id={Id}", id);
//                return ApiResponse<GetDailyReviewDetailsDto>.Error(HttpStatusCode.InternalServerError, ex.Message);
//            }
//        }

//        public async Task<ApiResponse<GetDailyReviewDto>> AddAsync(AddDailyReviewDto dto, CancellationToken ct = default)
//        {
//            _logger.LogInformation("Add DailyReview for StudentId={StudentId}, Date={Date}", dto.StudentId, dto.Date);

//            var strategy = _context.Database.CreateExecutionStrategy();
//            return await strategy.ExecuteAsync(async () =>
//            {
//                try
//                {
//                    await using var trx = await _context.Database.BeginTransactionAsync(ct);

//                    // validate surah names and range using your helper (IsValidDailyReviewRange)
//                    if (!UthmaniMushaf.IsValidDailyReviewRange(dto.FromSurah, dto.FromNumber, dto.ToSurah, dto.ToNumber))
//                    {
//                        _logger.LogWarning("Invalid daily review range: {FromSurah}:{FromVerse} -> {ToSurah}:{ToVerse}", dto.FromSurah, dto.FromNumber, dto.ToSurah, dto.ToNumber);
//                        return ApiResponse<GetDailyReviewDto>.Error(HttpStatusCode.BadRequest, "مدى الآيات غير صحيح أو ترتيب السور خاطئ.");
//                    }

//                    var baseScore = await EvaluationHelper.GetBaseScoreAsync(_context, BaseScoreSettingKey, ct);

//                    var dr = new DailyReview
//                    {
//                        StudentID = dto.StudentId,
//                        Date = dto.Date,
//                        FromSurah = dto.FromSurah,
//                        ToSurah = dto.ToSurah,
//                        FromNumber = dto.FromNumber,
//                        ToNumber = dto.ToNumber,
//                        BaseScore = baseScore
//                    };

//                    _context.DailyReviews.Add(dr);
//                    await _context.SaveChangesAsync(ct);

//                    // penalty calculation (reuse existing helper)
//                    var penalty = await EvaluationHelper.CalculatePenaltyAsync(_context, dto.DailyReviewMistakes, ct);

//                    // verify mistake types exist and save mistakes
//                    var mistakeTypeIds = dto.DailyReviewMistakes.Select(m => m.MistakeTypeId).ToHashSet();
//                    var mistakeTypes = await _context.MistakeTypes
//                        .Where(mt => mistakeTypeIds.Contains(mt.Id))
//                        .ToDictionaryAsync(mt => mt.Id, ct);

//                    foreach (var m in dto.DailyReviewMistakes)
//                    {
//                        if (!mistakeTypes.ContainsKey(m.MistakeTypeId))
//                        {
//                            await trx.RollbackAsync(ct);
//                            return ApiResponse<GetDailyReviewDto>.Error(HttpStatusCode.BadRequest, $"MistakeType {m.MistakeTypeId} not found.");
//                        }

//                        _context.DailyReviewMistakes.Add(new DailyReviewMistakes
//                        {
//                            DailyReviewID = dr.Id,
//                            MistakeTypeID = m.MistakeTypeId,
//                            MistakeCount = m.MistakeCount
//                        });
//                    }

//                    await _context.SaveChangesAsync(ct);

//                    dr.Penalty = penalty;
//                    dr.FinalScore = Math.Max(0, dr.BaseScore - penalty);
//                    var (appId, appName) = await EvaluationHelper.GetAppreciationAsync(_context, dr.FinalScore, ct);
//                    dr.AppreciationID = appId;
//                    dr.AppreciationName = appName;

//                    _context.DailyReviews.Update(dr);
//                    await _context.SaveChangesAsync(ct);

//                    await trx.CommitAsync(ct);

//                    var resultDto = new GetDailyReviewDto
//                    {
//                        Id = dr.Id,
//                        StudentId = dr.StudentID,
//                        StudentName = (await _context.Students.FindAsync(new object[] { dr.StudentID }, ct))?.StudentName ?? string.Empty,
//                        Date = dr.Date,
//                        FromSurah = dr.FromSurah,
//                        ToSurah = dr.ToSurah,
//                        FromNumber = dr.FromNumber,
//                        ToNumber = dr.ToNumber,
//                        BaseScore = dr.BaseScore,
//                        Penalty = dr.Penalty,
//                        FinalScore = dr.FinalScore,
//                        AppreciationName = dr.AppreciationName
//                    };

//                    return ApiResponse<GetDailyReviewDto>.Success(resultDto);
//                }
//                catch (Exception ex)
//                {
//                    _logger.LogError(ex, "Error adding DailyReview for StudentId={StudentId}", dto.StudentId);
//                    return ApiResponse<GetDailyReviewDto>.Error(HttpStatusCode.InternalServerError, ex.Message);
//                }
//            });
//        }

//        public async Task<ApiResponse<string>> UpdateAsync(int id, UpdateDailyReviewDto dto, CancellationToken ct = default)
//        {
//            _logger.LogInformation("Update DailyReview id={Id}", id);

//            var strategy = _context.Database.CreateExecutionStrategy();
//            return await strategy.ExecuteAsync(async () =>
//            {
//                try
//                {
//                    await using var trx = await _context.Database.BeginTransactionAsync(ct);

//                    var dr = await _context.DailyReviews
//                        .Include(d => d.DailyReviewMistakes)
//                        .FirstOrDefaultAsync(d => d.Id == id, ct);

//                    if (dr == null)
//                        return ApiResponse<string>.Error(HttpStatusCode.NotFound, "السجل غير موجود.");

//                    // validate surah names and range using your helper
//                    if (!UthmaniMushaf.IsValidDailyReviewRange(dto.FromSurah, dto.FromNumber, dto.ToSurah, dto.ToNumber))
//                    {
//                        _logger.LogWarning("Invalid daily review range in update: {FromSurah}:{FromVerse} -> {ToSurah}:{ToVerse}", dto.FromSurah, dto.FromNumber, dto.ToSurah, dto.ToNumber);
//                        return ApiResponse<string>.Error(HttpStatusCode.BadRequest, "مدى الآيات غير صحيح أو ترتيب السور خاطئ.");
//                    }

//                    var baseScore = await EvaluationHelper.GetBaseScoreAsync(_context, BaseScoreSettingKey, ct);

//                    dr.Date = dto.Date;
//                    dr.FromSurah = dto.FromSurah;
//                    dr.ToSurah = dto.ToSurah;
//                    dr.FromNumber = dto.FromNumber;
//                    dr.ToNumber = dto.ToNumber;
//                    dr.BaseScore = baseScore;

//                    // remove previous mistakes if any
//                    if (dr.DailyReviewMistakes != null && dr.DailyReviewMistakes.Any())
//                        _context.DailyReviewMistakes.RemoveRange(dr.DailyReviewMistakes);

//                    await _context.SaveChangesAsync(ct);

//                    // recalc penalty & re-add mistakes
//                    var penalty = await EvaluationHelper.CalculatePenaltyAsync(_context, dto.DailyReviewMistakes, ct);

//                    var mistakeTypeIds = dto.DailyReviewMistakes.Select(m => m.MistakeTypeId).ToHashSet();
//                    var mistakeTypes = await _context.MistakeTypes
//                        .Where(mt => mistakeTypeIds.Contains(mt.Id))
//                        .ToDictionaryAsync(mt => mt.Id, ct);

//                    foreach (var m in dto.DailyReviewMistakes)
//                    {
//                        if (!mistakeTypes.ContainsKey(m.MistakeTypeId))
//                        {
//                            await trx.RollbackAsync(ct);
//                            return ApiResponse<string>.Error(HttpStatusCode.BadRequest, $"MistakeType {m.MistakeTypeId} not found.");
//                        }

//                        _context.DailyReviewMistakes.Add(new DailyReviewMistakes
//                        {
//                            DailyReviewID = dr.Id,
//                            MistakeTypeID = m.MistakeTypeId,
//                            MistakeCount = m.MistakeCount
//                        });
//                    }

//                    await _context.SaveChangesAsync(ct);

//                    dr.Penalty = penalty;
//                    dr.FinalScore = Math.Max(0, dr.BaseScore - penalty);
//                    var (appId, appName) = await EvaluationHelper.GetAppreciationAsync(_context, dr.FinalScore, ct);
//                    dr.AppreciationID = appId;
//                    dr.AppreciationName = appName;

//                    _context.DailyReviews.Update(dr);
//                    await _context.SaveChangesAsync(ct);

//                    await trx.CommitAsync(ct);
//                    return ApiResponse<string>.Success("تم تحديث السجل بنجاح");
//                }
//                catch (Exception ex)
//                {
//                    _logger.LogError(ex, "Error updating DailyReview id={Id}", id);
//                    return ApiResponse<string>.Error(HttpStatusCode.InternalServerError, ex.Message);
//                }
//            });
//        }

//        public async Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken ct = default)
//        {
//            _logger.LogInformation("Delete DailyReview id={Id}", id);

//            try
//            {
//                var dr = await _context.DailyReviews.Include(d => d.DailyReviewMistakes)
//                    .FirstOrDefaultAsync(d => d.Id == id, ct);

//                if (dr == null)
//                    return ApiResponse<string>.Error(HttpStatusCode.NotFound, "السجل غير موجود");

//                if (dr.DailyReviewMistakes != null && dr.DailyReviewMistakes.Any())
//                    _context.DailyReviewMistakes.RemoveRange(dr.DailyReviewMistakes);

//                _context.DailyReviews.Remove(dr);
//                await _context.SaveChangesAsync(ct);

//                return ApiResponse<string>.Success("تم حذف السجل بنجاح");
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error deleting DailyReview id={Id}", id);
//                return ApiResponse<string>.Error(HttpStatusCode.InternalServerError, ex.Message);
//            }
//        }
//    }
//}
