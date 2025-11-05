using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Ratel_Api.ApiResponse;
using Ratel_Api.Data;
using Ratel_Api.Dto.DailyMemorizations;
using Ratel_Api.Entities;
using Ratel_Api.Helpers;
using Ratel_Api.Helpers.Ratel_Api.Helpers;
using Ratel_Api.Interfaces;
using System.Linq;
using System.Net;

namespace Ratel_Api.Services
{
    public class DailyMemorizationService : IDailyMemorizationService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<DailyMemorizationService> _logger;
        private const string BaseScoreSettingKey = "DailyMemorizationBaseScore";

        public DailyMemorizationService(ApplicationDbContext context, ILogger<DailyMemorizationService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<ApiResponse<PagedResponse<GetDailyMemorizationDto>>> GetAllAsync(int page = 1, int pageSize = 10, int? studentId = null, DateTime? from = null, DateTime? to = null, CancellationToken ct = default)
        {
            _logger.LogInformation("Fetching DailyMemorizations (Page: {Page}, PageSize: {PageSize}, StudentId: {StudentId}, From: {From}, To: {To})", page, pageSize, studentId, from, to);

            try
            {
                var q = _context.DailyMemorizations
                    .AsNoTracking()
                    .Include(dm => dm.Student)
                    .Select(dm => new GetDailyMemorizationDto
                    {
                        Id = dm.Id,
                        StudentId = dm.StudentID,
                        StudentName = dm.Student.StudentName,
                        Date = dm.Date,
                        Surah = dm.Surah,
                        FromSurah = dm.FromSurah,
                        ToSurah = dm.ToSurah,
                        BaseScore = dm.BaseScore,
                        Penalty = dm.Penalty,
                        FinalScore = dm.FinalScore,
                        AppreciationName = dm.AppreciationName
                    });

                if (studentId.HasValue)
                    q = q.Where(x => x.StudentId == studentId.Value);
                if (from.HasValue)
                    q = q.Where(x => x.Date >= from.Value);
                if (to.HasValue)
                    q = q.Where(x => x.Date <= to.Value);

                var total = await q.CountAsync(ct);
                _logger.LogInformation("Total DailyMemorizations found: {Total}", total);

                var list = await q.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);

                if (!list.Any())
                {
                    _logger.LogWarning("No DailyMemorizations found matching the filters.");
                    return ApiResponse<PagedResponse<GetDailyMemorizationDto>>.Error(HttpStatusCode.NotFound, "لا توجد سجلات حفظ يومية");
                }

                var resp = PagedResponse<GetDailyMemorizationDto>.Success(list, total, page, pageSize);
                _logger.LogInformation("DailyMemorizations page {Page} retrieved successfully.", page);
                return ApiResponse<PagedResponse<GetDailyMemorizationDto>>.Success(resp, "تم استرداد السجلات بنجاح");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching DailyMemorizations.");
                return ApiResponse<PagedResponse<GetDailyMemorizationDto>>.Error(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        public async Task<ApiResponse<GetDailyMemorizationDetailsDto>> GetByIdAsync(int id, CancellationToken ct = default)
        {
            _logger.LogInformation("Fetching DailyMemorization details for Id: {Id}", id);

            try
            {
                var dm = await _context.DailyMemorizations
                    .AsNoTracking()
                    .Include(d => d.DailyMemorizationMistakes).ThenInclude(m => m.MistakeType)
                    .Include(d => d.Student)
                    .FirstOrDefaultAsync(d => d.Id == id, ct);

                if (dm == null)
                {
                    _logger.LogWarning("DailyMemorization with Id {Id} not found.", id);
                    return ApiResponse<GetDailyMemorizationDetailsDto>.Error(HttpStatusCode.NotFound, "السجل غير موجود");
                }

                var dto = new GetDailyMemorizationDetailsDto
                {
                    Id = dm.Id,
                    StudentId = dm.StudentID,
                    StudentName = dm.Student.StudentName,
                    Date = dm.Date,
                    Surah = dm.Surah,
                    FromSurah = dm.FromSurah,
                    ToSurah = dm.ToSurah,
                    BaseScore = dm.BaseScore,
                    Penalty = dm.Penalty,
                    FinalScore = dm.FinalScore,
                    AppreciationName = dm.AppreciationName,
                    Mistakes = dm.DailyMemorizationMistakes?.Select(m => new DailyMemorizationMistakeDto
                    {
                        MistakeTypeId = m.MistakeTypeID,
                        MistakeCount = m.MistakeCount
                    }).ToList() ?? new()
                };

                _logger.LogInformation("DailyMemorization details for Id {Id} retrieved successfully.", id);
                return ApiResponse<GetDailyMemorizationDetailsDto>.Success(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving DailyMemorization with Id {Id}", id);
                return ApiResponse<GetDailyMemorizationDetailsDto>.Error(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        public async Task<ApiResponse<GetDailyMemorizationDto>> AddAsync(AddDailyMemorizationDto dto, CancellationToken ct = default)
        {
            _logger.LogInformation("Adding new DailyMemorization for StudentId {StudentId} on Date {Date}", dto.StudentId, dto.Date);

            var strategy = _context.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async () =>
            {
                await using var trx = await _context.Database.BeginTransactionAsync(ct);
                try
                {
                    if (string.IsNullOrWhiteSpace(dto.Surah) || !UthmaniMushaf.IsValidSurah(dto.Surah))
                    {
                        _logger.LogWarning("Invalid Surah name: {Surah}", dto.Surah);
                        return ApiResponse<GetDailyMemorizationDto>.Error(HttpStatusCode.BadRequest, "السورة غير موجودة في المصحف العثماني.");
                    }

                    if (!UthmaniMushaf.IsValidRange(dto.Surah, dto.FromSurah, dto.ToSurah))
                    {
                        _logger.LogWarning("Invalid verse range for Surah {Surah}: From {FromSurah}, To {ToSurah}", dto.Surah, dto.FromSurah, dto.ToSurah);
                        return ApiResponse<GetDailyMemorizationDto>.Error(HttpStatusCode.BadRequest, "مدى الآيات غير صحيح لهذه السورة.");
                    }

                    var baseScore = await EvaluationHelper.GetBaseScoreAsync(_context, "DailyMemorization.BaseScore", ct);
                    _logger.LogInformation("Base score retrieved: {BaseScore}", baseScore);

                    var dm = new DailyMemorization
                    {
                        StudentID = dto.StudentId,
                        Date = dto.Date,
                        Surah = dto.Surah,
                        FromSurah = dto.FromSurah,
                        ToSurah = dto.ToSurah,
                        StudentGrade = dto.StudentGrade,
                        BaseScore = baseScore
                    };

                    _context.DailyMemorizations.Add(dm);
                    await _context.SaveChangesAsync(ct);

                    _logger.LogInformation("DailyMemorization entity created with Id {Id}", dm.Id);

                    var penalty = await EvaluationHelper.CalculatePenaltyAsync(_context, dto.DailyMemorizationMistakes, ct);
                    _logger.LogInformation("Penalty calculated: {Penalty}", penalty);

                    var mistakeTypeIds = dto.DailyMemorizationMistakes.Select(m => m.MistakeTypeId).ToHashSet();
                    var mistakeTypes = await _context.MistakeTypes
                        .Where(mt => mistakeTypeIds.Contains(mt.Id))
                        .ToDictionaryAsync(mt => mt.Id, ct);

                    foreach (var m in dto.DailyMemorizationMistakes)
                    {
                        if (!mistakeTypes.ContainsKey(m.MistakeTypeId))
                        {
                            _logger.LogError("MistakeType {MistakeTypeId} not found.", m.MistakeTypeId);
                            await trx.RollbackAsync(ct);
                            return ApiResponse<GetDailyMemorizationDto>.Error(HttpStatusCode.BadRequest, $"MistakeType {m.MistakeTypeId} not found.");
                        }

                        _context.DailyMemorizationMistakes.Add(new DailyMemorizationMistakes
                        {
                            DailyMemorizationID = dm.Id,
                            MistakeTypeID = m.MistakeTypeId,
                            MistakeCount = m.MistakeCount
                        });
                    }

                    await _context.SaveChangesAsync(ct);

                    dm.Penalty = penalty;
                    dm.FinalScore = Math.Max(0, dm.BaseScore - penalty);
                    var (appId, appName) = await EvaluationHelper.GetAppreciationAsync(_context, dm.FinalScore, ct);

                    dm.AppreciationID = appId;
                    dm.AppreciationName = appName;

                    _context.DailyMemorizations.Update(dm);
                    await _context.SaveChangesAsync(ct);

                    await trx.CommitAsync(ct);
                    _logger.LogInformation("DailyMemorization Id {Id} added successfully with FinalScore {FinalScore}", dm.Id, dm.FinalScore);

                    var resultDto = new GetDailyMemorizationDto
                    {
                        Id = dm.Id,
                        StudentId = dm.StudentID,
                        StudentName = (await _context.Students.FindAsync(new object[] { dm.StudentID }, ct))?.StudentName ?? string.Empty,
                        Date = dm.Date,
                        Surah = dm.Surah,
                        FromSurah = dm.FromSurah,
                        ToSurah = dm.ToSurah,
                        BaseScore = dm.BaseScore,
                        Penalty = dm.Penalty,
                        FinalScore = dm.FinalScore,
                        AppreciationName = dm.AppreciationName
                    };

                    return ApiResponse<GetDailyMemorizationDto>.Success(resultDto);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error occurred while adding new DailyMemorization for StudentId {StudentId}", dto.StudentId);
                    await trx.RollbackAsync(ct);
                    return ApiResponse<GetDailyMemorizationDto>.Error(HttpStatusCode.InternalServerError, ex.Message);
                }
            });
        }

        public async Task<ApiResponse<string>> UpdateAsync(int id, UpdateDailyMemorizationDto dto, CancellationToken ct = default)
        {
            _logger.LogInformation("Updating DailyMemorization Id {Id}", id);

            var strategy = _context.Database.CreateExecutionStrategy();
            return await strategy.ExecuteAsync(async () =>
            {
                await using var trx = await _context.Database.BeginTransactionAsync(ct);
                try
                {
                    var dm = await _context.DailyMemorizations.Include(d => d.DailyMemorizationMistakes)
                        .FirstOrDefaultAsync(d => d.Id == id, ct);

                    if (dm == null)
                    {
                        _logger.LogWarning("DailyMemorization with Id {Id} not found for update.", id);
                        return ApiResponse<string>.Error(HttpStatusCode.NotFound, "السجل غير موجود.");
                    }

                    var baseScore = await EvaluationHelper.GetBaseScoreAsync(_context, "DailyMemorization.BaseScore", ct);

                    dm.Date = dto.Date;
                    dm.Surah = dto.Surah;
                    dm.FromSurah = dto.FromSurah;
                    dm.ToSurah = dto.ToSurah;
                    dm.StudentGrade = dto.StudentGrade;
                    dm.BaseScore = baseScore;

                    if (dm.DailyMemorizationMistakes.Any())
                        _context.DailyMemorizationMistakes.RemoveRange(dm.DailyMemorizationMistakes);

                    await _context.SaveChangesAsync(ct);

                    var penalty = await EvaluationHelper.CalculatePenaltyAsync(_context, dto.DailyMemorizationMistakes, ct);

                    var mistakeTypeIds = dto.DailyMemorizationMistakes.Select(m => m.MistakeTypeId).ToHashSet();
                    var mistakeTypes = await _context.MistakeTypes
                        .Where(mt => mistakeTypeIds.Contains(mt.Id))
                        .ToDictionaryAsync(mt => mt.Id, ct);

                    foreach (var m in dto.DailyMemorizationMistakes)
                    {
                        if (!mistakeTypes.ContainsKey(m.MistakeTypeId))
                        {
                            _logger.LogError("MistakeType {MistakeTypeId} not found.", m.MistakeTypeId);
                            await trx.RollbackAsync(ct);
                            return ApiResponse<string>.Error(HttpStatusCode.BadRequest, $"MistakeType {m.MistakeTypeId} not found.");
                        }

                        _context.DailyMemorizationMistakes.Add(new DailyMemorizationMistakes
                        {
                            DailyMemorizationID = dm.Id,
                            MistakeTypeID = m.MistakeTypeId,
                            MistakeCount = m.MistakeCount
                        });
                    }

                    await _context.SaveChangesAsync(ct);

                    dm.Penalty = penalty;
                    dm.FinalScore = Math.Max(0, dm.BaseScore - penalty);

                    var (appId, appName) = await EvaluationHelper.GetAppreciationAsync(_context, dm.FinalScore, ct);
                    dm.AppreciationID = appId;
                    dm.AppreciationName = appName;

                    _context.DailyMemorizations.Update(dm);
                    await _context.SaveChangesAsync(ct);

                    await trx.CommitAsync(ct);
                    _logger.LogInformation("DailyMemorization Id {Id} updated successfully.", id);
                    return ApiResponse<string>.Success("تم تحديث السجل بنجاح");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error occurred while updating DailyMemorization Id {Id}", id);
                    await trx.RollbackAsync(ct);
                    return ApiResponse<string>.Error(HttpStatusCode.InternalServerError, ex.Message);
                }
            });
        }

        public async Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken ct = default)
        {
            _logger.LogInformation("Deleting DailyMemorization Id {Id}", id);

            try
            {
                var dm = await _context.DailyMemorizations.Include(d => d.DailyMemorizationMistakes)
                    .FirstOrDefaultAsync(d => d.Id == id, ct);

                if (dm == null)
                {
                    _logger.LogWarning("DailyMemorization with Id {Id} not found for deletion.", id);
                    return ApiResponse<string>.Error(HttpStatusCode.NotFound, "السجل غير موجود");
                }

                if (dm.DailyMemorizationMistakes.Any())
                    _context.DailyMemorizationMistakes.RemoveRange(dm.DailyMemorizationMistakes);

                _context.DailyMemorizations.Remove(dm);
                await _context.SaveChangesAsync(ct);

                _logger.LogInformation("DailyMemorization Id {Id} deleted successfully.", id);
                return ApiResponse<string>.Success("تم حذف السجل بنجاح");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting DailyMemorization Id {Id}", id);
                return ApiResponse<string>.Error(HttpStatusCode.InternalServerError, ex.Message);
            }
        }
    }
}
