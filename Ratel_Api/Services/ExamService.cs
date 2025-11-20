using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Ratel_Api.ApiResponse;
using Ratel_Api.Data;
using Ratel_Api.Dto.Exams;
using Ratel_Api.Entities;
using Ratel_Api.enums;
using Ratel_Api.Helpers;
using Ratel_Api.Interfaces;
using System.Net;

namespace Ratel_Api.Services
{
    public class ExamService : IExamService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ExamService> _logger;
        private readonly IAppreciationGradeService _appreciationGradeService;

        public ExamService(
            ApplicationDbContext context,
            ILogger<ExamService> logger,
            IAppreciationGradeService appreciationGradeService)
        {
            _context = context;
            _logger = logger;
            _appreciationGradeService = appreciationGradeService;
        }


        public async Task<ApiResponse<GetExamDto>> AddAsync(AddExamDto dto, CancellationToken ct = default)
        {
            _logger.LogInformation("إضافة اختبار جديد من النوع {Category}", dto.ExamCategory);

            if (dto.StartDateTime >= dto.EndDateTime)
                return ApiResponse<GetExamDto>.Error(HttpStatusCode.BadRequest, "StartDateTime must be before EndDateTime.");

            if (dto.ExamCategory == ExamCategory.Memorization)
            {
                if (string.IsNullOrWhiteSpace(dto.FromSurah) ||
                    string.IsNullOrWhiteSpace(dto.ToSurah) )
                  
                {
                    return ApiResponse<GetExamDto>.Error(HttpStatusCode.BadRequest,
                        "Memorization exam requires FromSurah, ToSurah");
                }

                if (!UthmaniMushaf.IsValidDailyReviewRange(
                        dto.FromSurah, dto.FromNumber, dto.ToSurah, dto.ToNumber))
                {
                    return ApiResponse<GetExamDto>.Error(HttpStatusCode.BadRequest, "Invalid surah/ayah range.");
                }
            }

            var exam = new Exam
            {
                ExamDegree = 0, 
                ManhajId = dto.ManhajId,
                HalaqaId = dto.HalaqaId,
                StartDateTime = dto.StartDateTime,
                EndDateTime = dto.EndDateTime,
                UserId = dto.UserId,
                Notes = dto.Notes,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = null,
                ExamTypeId = dto.ExamTypeId,
                ExamCategory = dto.ExamCategory,
                AppreciationId = 0 
            };

            _context.Exams.Add(exam);
            await _context.SaveChangesAsync(ct);

            if (dto.ExamCategory == ExamCategory.Memorization)
            {
                var memoExam = new MemorizationExam
                {
                    ExamId = exam.Id,
                    FromSurah = dto.FromSurah!.Trim(),
                    ToSurah = dto.ToSurah!.Trim(),
                    FromNumber = dto.FromNumber!,
                    ToNumber = dto.ToNumber!,
                    BaseScore = dto.BaseScore!.Value,
                    FinalScore = 0,
                    TotalPenalty = 0
                };

                foreach (var m in dto.Mistakes)
                {
                    memoExam.Mistakes.Add(new ExamMistake
                    {
                        MistakeTypeId = m.MistakeTypeId,
                        Count = m.Count
                    });
                }

                _context.MemorizationExams.Add(memoExam);
                await _context.SaveChangesAsync(ct);

                await _context.Entry(memoExam)
                    .Collection(x => x.Mistakes)
                    .Query()
                    .Include(m => m.MistakeType)
                    .LoadAsync(ct);

                var totalPenalty = memoExam.Mistakes.Sum(m => m.Count * m.MistakeType.PenaltyPerMistake);
                memoExam.TotalPenalty = totalPenalty;
                memoExam.FinalScore = Math.Max(0, memoExam.BaseScore - totalPenalty);

                var appreciation = await _appreciationGradeService.ResolveAppreciationAsync(
                    memoExam.FinalScore, memoExam.BaseScore, ct);

                if (appreciation == null)
                    return ApiResponse<GetExamDto>.Error(HttpStatusCode.BadRequest,
                        "No appreciation range configured for this score.");

                exam.MemorizationExam = memoExam;
                exam.ExamDegree = (int)Math.Round(memoExam.FinalScore);
                exam.AppreciationId = appreciation.Id;

                await _context.SaveChangesAsync(ct);
            }
            else 
            {
                if (dto.BaseScore <= 0)
                {
                    return ApiResponse<GetExamDto>.Error(
                        HttpStatusCode.BadRequest,
                        "Manhaj exam requires a valid BaseScore greater than 0.");
                }

                if (dto.BaseScore < 0 || dto.ExamDegree > dto.BaseScore)
                {
                    return ApiResponse<GetExamDto>.Error(
                        HttpStatusCode.BadRequest,
                        "ExamDegree must be between 0 and BaseScore for Manhaj exam.");
                }

   
                if (exam.MemorizationExam != null)
                {
                    _context.ExamMistakes.RemoveRange(exam.MemorizationExam.Mistakes);
                    _context.MemorizationExams.Remove(exam.MemorizationExam);
                    exam.MemorizationExam = null;
                }

                var appreciation = await _appreciationGradeService.ResolveAppreciationAsync(
                    finalScore: dto.ExamDegree,
                    baseScore: (decimal)dto.BaseScore,
                    ct);

                if (appreciation == null)
                    return ApiResponse<GetExamDto>.Error(
                        HttpStatusCode.BadRequest,
                        "No appreciation range configured for this score.");

                exam.ExamDegree = (int)dto.ExamDegree;
                exam.AppreciationId = appreciation.Id;
            }

            var dtoResult = await MapExamToDtoAsync(exam.Id, ct);
            return ApiResponse<GetExamDto>.Success(dtoResult);
        }


        public async Task<ApiResponse<GetExamDto>> UpdateAsync(int id, UpdateExamDto dto, CancellationToken ct = default)
        {
            _logger.LogInformation("تحديث اختبار رقم {Id}", id);

            var exam = await _context.Exams
                .Include(e => e.MemorizationExam)!.ThenInclude(m => m.Mistakes)
                .FirstOrDefaultAsync(e => e.Id == id, ct);

            if (exam == null)
                return ApiResponse<GetExamDto>.Error(HttpStatusCode.NotFound, "Exam not found");

            if (dto.StartDateTime >= dto.EndDateTime)
                return ApiResponse<GetExamDto>.Error(HttpStatusCode.BadRequest, "StartDateTime must be before EndDateTime.");

            exam.ManhajId = dto.ManhajId;
            exam.HalaqaId = dto.HalaqaId;
            exam.StartDateTime = dto.StartDateTime;
            exam.EndDateTime = dto.EndDateTime;
            exam.UserId = dto.UserId;
            exam.Notes = dto.Notes;
            exam.ExamTypeId = dto.ExamTypeId;
            exam.ExamCategory = dto.ExamCategory;
            exam.UpdatedAt = DateTime.UtcNow;

            exam.AppreciationId = 0;
            exam.ExamDegree = 0;

            if (dto.ExamCategory == ExamCategory.Memorization)
            {
                if (string.IsNullOrWhiteSpace(dto.FromSurah) ||
                    string.IsNullOrWhiteSpace(dto.ToSurah) ||
                    !dto.BaseScore.HasValue)
                {
                    return ApiResponse<GetExamDto>.Error(HttpStatusCode.BadRequest,
                        "Memorization exam requires FromSurah, and BaseScore.");
                }

                if (!UthmaniMushaf.IsValidDailyReviewRange(
                        dto.FromSurah, dto.FromNumber, dto.ToSurah, dto.ToNumber))
                {
                    return ApiResponse<GetExamDto>.Error(HttpStatusCode.BadRequest, "Invalid surah/ayah range.");
                }

                var memoExam = exam.MemorizationExam;
                if (memoExam == null)
                {
                    memoExam = new MemorizationExam
                    {
                        ExamId = exam.Id
                    };
                    exam.MemorizationExam = memoExam;
                    _context.MemorizationExams.Add(memoExam);
                }

                memoExam.FromSurah = dto.FromSurah.Trim();
                memoExam.ToSurah = dto.ToSurah.Trim();
                memoExam.FromNumber = dto.FromNumber;
                memoExam.ToNumber = dto.ToNumber;
                memoExam.BaseScore = dto.BaseScore.Value;

                _context.ExamMistakes.RemoveRange(memoExam.Mistakes);
                memoExam.Mistakes.Clear();

                foreach (var m in dto.Mistakes)
                {
                    memoExam.Mistakes.Add(new ExamMistake
                    {
                        MistakeTypeId = m.MistakeTypeId,
                        Count = m.Count
                    });
                }

                await _context.SaveChangesAsync(ct);

                await _context.Entry(memoExam)
                    .Collection(x => x.Mistakes)
                    .Query()
                    .Include(m => m.MistakeType)
                    .LoadAsync(ct);

                var totalPenalty = memoExam.Mistakes.Sum(m => m.Count * m.MistakeType.PenaltyPerMistake);
                memoExam.TotalPenalty = totalPenalty;
                memoExam.FinalScore = Math.Max(0, memoExam.BaseScore - totalPenalty);

                var appreciation = await _appreciationGradeService.ResolveAppreciationAsync(
                    memoExam.FinalScore, memoExam.BaseScore, ct);

                if (appreciation == null)
                    return ApiResponse<GetExamDto>.Error(HttpStatusCode.BadRequest,
                        "No appreciation range configured for this score.");

                exam.ExamDegree = (int)Math.Round(memoExam.FinalScore);
                exam.AppreciationId = appreciation.Id;
            }
            else
            {
              
            }

            await _context.SaveChangesAsync(ct);

            var dtoResult = await MapExamToDtoAsync(exam.Id, ct);
            return ApiResponse<GetExamDto>.Success(dtoResult);
        }


        public async Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken ct = default)
        {
            var exam = await _context.Exams
                .Include(e => e.MemorizationExam)!.ThenInclude(m => m.Mistakes)
                .FirstOrDefaultAsync(e => e.Id == id, ct);

            if (exam == null)
                return ApiResponse<string>.Error(HttpStatusCode.NotFound, "Exam not found");

            if (exam.MemorizationExam != null)
            {
                _context.ExamMistakes.RemoveRange(exam.MemorizationExam.Mistakes);
                _context.MemorizationExams.Remove(exam.MemorizationExam);
            }

            _context.Exams.Remove(exam);
            await _context.SaveChangesAsync(ct);

            return ApiResponse<string>.Success("Exam deleted successfully.");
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

            var page = filter.Page <= 0 ? 1 : filter.Page;
            var pageSize = filter.PageSize <= 0 ? 10 : filter.PageSize;

            var query = _context.Exams
                .Include(e => e.Halaqa)
                .Include(e => e.Manhaj)
                .Include(e => e.ExamType)
                .Include(e => e.Appreciation)
                .Include(e => e.MemorizationExam)!.ThenInclude(m => m.Mistakes)!.ThenInclude(mm => mm.MistakeType)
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
                            page,
                            pageSize
                        ),
                        "لا توجد اختبارات"
                    );
            }

            var exams = await query
                .OrderByDescending(e => e.StartDateTime)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            var result = exams.Select(MapExamEntityToDto).ToList();

            var paginated = PagedResponse<GetExamDto>.Success(result, totalCount, page, pageSize);
            return ApiResponse<PagedResponse<GetExamDto>>.Success(paginated);
        }


        private async Task<GetExamDto?> MapExamToDtoAsync(int id, CancellationToken ct)
        {
            var exam = await _context.Exams
                .Include(e => e.Halaqa)
                .Include(e => e.Manhaj)
                .Include(e => e.ExamType)
                .Include(e => e.Appreciation)
                .Include(e => e.MemorizationExam)!.ThenInclude(m => m.Mistakes)!.ThenInclude(mm => mm.MistakeType)
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == id, ct);

            return exam == null ? null : MapExamEntityToDto(exam);
        }

        private GetExamDto MapExamEntityToDto(Exam e)
        {
            var memo = e.MemorizationExam;

            return new GetExamDto
            {
                Id = e.Id,
                ExamDegree = (int)e.ExamDegree,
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
                Notes = e.Notes,
                AppreciationId = e.AppreciationId,
                AppreciationName = e.Appreciation?.AppreciationName ?? string.Empty,
                FromSurah = memo?.FromSurah,
                ToSurah = memo?.ToSurah,
                FromNumber = (int)(memo?.FromNumber),
                ToNumber = (int)(memo?.ToNumber),
                BaseScore = memo?.BaseScore,
                FinalScore = memo?.FinalScore,
                TotalPenalty = memo?.TotalPenalty,
                Mistakes = memo?.Mistakes.Select(m => new ExamMistakeDto
                {
                    MistakeTypeId = m.MistakeTypeId,
                    MistakeTypeName = m.MistakeType?.Name ?? string.Empty,
                    Count = m.Count,
                    PenaltyPerMistake = m.MistakeType?.PenaltyPerMistake ?? 0
                }).ToList() ?? new List<ExamMistakeDto>()
            };
        }
    }
}
