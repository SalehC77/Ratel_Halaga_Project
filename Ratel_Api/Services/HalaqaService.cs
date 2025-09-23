using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Ratel_Api.ApiResponse;
using Ratel_Api.Data;
using Ratel_Api.Dto.Halaga;
using Ratel_Api.Entities;
using Ratel_Api.Helpers;
using Ratel_Api.Interfaces;
using System.Net;

namespace Ratel_Api.Services
{

    public class HalaqaService : IHalaqaService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<HalaqaService> _logger;

        public HalaqaService(ApplicationDbContext context, IMapper mapper, ILogger<HalaqaService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }
        public async Task<ApiResponse<PaginatedResult<GetHalaqaDto>>> GetAllAsync(
    string? name = null,
    int? academicYearId = null,
    int page = 1,
    int pageSize = 10,
    CancellationToken ct = default)
        {
            _logger.LogInformation("Fetching all Halaqat with filters and pagination");

            var query = _context.Halaqas
                .Include(h => h.Teacher)
                .Include(h => h.HalaqaManhajs).ThenInclude(hm => hm.Manhaj)
                .Include(h => h.PathHalaqaRelationships).ThenInclude(hr => hr.MemorizationPath)
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrEmpty(name))
                query = query.Where(h => h.Name.Contains(name));

            if (academicYearId.HasValue)
                query = query.Where(h => h.AcademicYearId == academicYearId);

            var totalCount = await query.CountAsync(ct);

            if (totalCount == 0)
                return ApiResponse<PaginatedResult<GetHalaqaDto>>.Error(HttpStatusCode.NotFound, "لا توجد حلقات");

            var halaqat = await query
                .OrderBy(h => h.Name) 
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            var result = _mapper.Map<List<GetHalaqaDto>>(halaqat);

            var paginated = PaginatedResult<GetHalaqaDto>.Success(result, totalCount, page, pageSize);

            return ApiResponse<PaginatedResult<GetHalaqaDto>>.Success(paginated);
        }

        public async Task<ApiResponse<ReturnHalaqaDto>> AddAsync(AddHalaqaDto dto, CancellationToken ct = default)
        {
            using var transaction = await _context.Database.BeginTransactionAsync(ct);

            try
            {
                _logger.LogInformation("Adding new Halaqa");

                var activeAcademicYear = await _context.AcademicYears.FirstOrDefaultAsync(y => (bool)y.IsActive, ct);
                if (activeAcademicYear == null)
                    return ApiResponse<ReturnHalaqaDto>.Error(HttpStatusCode.BadRequest, "لا يوجد سنة دراسية نشطة");

                var halaqa = new Halaqa
                {
                    Name = dto.Name,
                    Period = dto.Period,
                    TeacherId = dto.TeacherID,
                    AcademicYearId = activeAcademicYear.AcademicYearId
                };

                _context.Halaqas.Add(halaqa);
                await _context.SaveChangesAsync(ct);

                if (dto.SelectedManhajIds?.Any() == true)
                {
                    foreach (var manhajId in dto.SelectedManhajIds)
                    {
                        _context.HalaqaManhajs.Add(new HalaqaManhaj
                        {
                            HalaqaId = halaqa.HalaqaId,
                            ManhajId = manhajId
                        });
                    }
                }

                if (dto.SelectedPathIds?.Any() == true)
                {
                    foreach (var pathId in dto.SelectedPathIds)
                    {
                        _context.PathHalaqaRelationships.Add(new PathHalaqaRelationship
                        {
                            HalaqaId = halaqa.HalaqaId,
                            PathId = pathId
                        });
                    }
                }

                await _context.SaveChangesAsync(ct);
                await transaction.CommitAsync(ct);

                var result = _mapper.Map<ReturnHalaqaDto>(halaqa);
                return ApiResponse<ReturnHalaqaDto>.Success(result);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(ct);
                _logger.LogError(ex, "Error while adding Halaqa");
                return ApiResponse<ReturnHalaqaDto>.Error(HttpStatusCode.InternalServerError, "حدث خطأ أثناء إضافة الحلقة");
            }
        }
        public async Task<ApiResponse<string>> UpdateAsync(int id, UpdateHalaqaDto dto, CancellationToken ct = default)
        {
            _logger.LogInformation("Updating Halaqa {Id}", id);
            using var transaction = await _context.Database.BeginTransactionAsync(ct);
            try
            {

                var halaqa = await _context.Halaqas
                    .Include(h => h.HalaqaManhajs)
                    .Include(h => h.PathHalaqaRelationships)
                    .FirstOrDefaultAsync(h => h.HalaqaId == id, ct);

                if (halaqa == null)
                    return ApiResponse<string>.Error(HttpStatusCode.NotFound, "الحلقة غير موجودة");

                var activeAcademicYear = await _context.AcademicYears.FirstOrDefaultAsync(y => (bool)y.IsActive, ct);
                if (activeAcademicYear == null)
                    return ApiResponse<string>.Error(HttpStatusCode.BadRequest, "لا يوجد سنة دراسية نشطة");

                halaqa.Name = dto.Name;
                halaqa.Period = dto.Period;
                halaqa.TeacherId = dto.TeacherID;
                halaqa.AcademicYearId = activeAcademicYear.AcademicYearId;

                // Update Manhajs
                if (halaqa.HalaqaManhajs.Any())
                    _context.HalaqaManhajs.RemoveRange(halaqa.HalaqaManhajs);

                if (dto.SelectedManhajIds != null)
                {
                    foreach (var manhajId in dto.SelectedManhajIds)
                    {
                        _context.HalaqaManhajs.Add(new HalaqaManhaj
                        {
                            HalaqaId = halaqa.HalaqaId,
                            ManhajId = manhajId
                        });
                    }
                }

                // Update Paths
                if (halaqa.PathHalaqaRelationships.Any())
                    _context.PathHalaqaRelationships.RemoveRange(halaqa.PathHalaqaRelationships);

                if (dto.SelectedPathIds != null)
                {
                    foreach (var pathId in dto.SelectedPathIds)
                    {
                        _context.PathHalaqaRelationships.Add(new PathHalaqaRelationship
                        {
                            HalaqaId = halaqa.HalaqaId,
                            PathId = pathId
                        });
                    }
                }

                await _context.SaveChangesAsync(ct);
                await transaction.CommitAsync(ct);


                return ApiResponse<string>.Success("تم تحديث بيانات الحلقة بنجاح");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(ct);
                _logger.LogError(ex, "Error while adding Halaqa");
                return ApiResponse<string>.Error(HttpStatusCode.InternalServerError, "حدث خطأ أثناء إضافة الحلقة");
            }

        }


        
        public async Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken ct = default)
        {
            _logger.LogInformation("Deleting halaqa {Id}", id);
            using var transaction = await _context.Database.BeginTransactionAsync(ct);
            try
            {

                var halaqa = await _context.Halaqas
                    .Include(h => h.HalaqaManhajs)
                    .Include(h => h.PathHalaqaRelationships)
                    .Include(h => h.Students)
                    .FirstOrDefaultAsync(h => h.HalaqaId == id, ct);

                if (halaqa == null)
                    return ApiResponse<string>.Error(HttpStatusCode.NotFound, "الحلقة غير موجودة");

                if (halaqa.HalaqaManhajs.Any())
                    _context.HalaqaManhajs.RemoveRange(halaqa.HalaqaManhajs);

                if (halaqa.PathHalaqaRelationships.Any())
                    _context.PathHalaqaRelationships.RemoveRange(halaqa.PathHalaqaRelationships);

                _context.Halaqas.Remove(halaqa);
                await _context.SaveChangesAsync(ct);
                await transaction.CommitAsync(ct);


                _logger.LogInformation("Halaqa {Id} deleted successfully", id);
                return ApiResponse<string>.Success("تم حذف الحلقة بنجاح");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(ct);
                _logger.LogError(ex, "Error while adding Halaqa");
                return ApiResponse<string>.Error(HttpStatusCode.InternalServerError, "حدث خطأ أثناء إضافة الحلقة");
            }
        }


        public async Task<ApiResponse<IEnumerable<GetHalaqaDto>>> GetAllAsync(CancellationToken ct = default)
        {
            _logger.LogInformation("Fetching all halaqat");

            var halaqat = await _context.Halaqas
                .Include(h => h.Teacher)
                .Include(h => h.HalaqaManhajs).ThenInclude(hm => hm.Manhaj)
                .Include(h => h.PathHalaqaRelationships).ThenInclude(hr => hr.MemorizationPath)
                .AsNoTracking()
                .ToListAsync(ct);

            if (!halaqat.Any())
                return ApiResponse<IEnumerable<GetHalaqaDto>>.Error(HttpStatusCode.NotFound, "لا توجد حلقات");

            var result = _mapper.Map<IEnumerable<GetHalaqaDto>>(halaqat);
            return ApiResponse<IEnumerable<GetHalaqaDto>>.Success(result);
        }

        public async Task<ApiResponse<GetHalaqaDto>> GetByIdAsync(int id, CancellationToken ct = default)
        {
            _logger.LogInformation("Fetching halaqa {Id}", id);

            var halaqa = await _context.Halaqas
                .Include(h => h.Teacher)
                .Include(h => h.HalaqaManhajs).ThenInclude(hm => hm.Manhaj)
                .Include(h => h.PathHalaqaRelationships).ThenInclude(hr => hr.MemorizationPath)
                .AsNoTracking()
                .FirstOrDefaultAsync(h => h.HalaqaId == id, ct);

            if (halaqa == null)
                return ApiResponse<GetHalaqaDto>.Error(HttpStatusCode.NotFound, "الحلقة غير موجودة");

            var result = _mapper.Map<GetHalaqaDto>(halaqa);
            return ApiResponse<GetHalaqaDto>.Success(result);
        }
        public async Task<ApiResponse<DetailsHalaqaDto>> DetailsAsync(int id, CancellationToken ct = default)
        {
            _logger.LogInformation("Fetching details for Halaqa {Id}", id);

            var halaqa = await _context.Halaqas
                .Include(h => h.Teacher)
                .Include(h => h.AcademicYear)
                .Include(h => h.HalaqaManhajs).ThenInclude(hm => hm.Manhaj)
                .Include(h => h.PathHalaqaRelationships).ThenInclude(hp => hp.MemorizationPath)
                .Include(h => h.Students)
                .AsNoTracking()
                .FirstOrDefaultAsync(h => h.HalaqaId == id, ct);

            if (halaqa == null)
                return ApiResponse<DetailsHalaqaDto>.Error(HttpStatusCode.NotFound, "الحلقة غير موجودة");

            var result = _mapper.Map<DetailsHalaqaDto>(halaqa);
            return ApiResponse<DetailsHalaqaDto>.Success(result);
        }

        public Task<ApiResponse<string>> ChangeManhajAsync(int id, int manhajId, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public Task<ApiResponse<string>> AssignTeacherAsync(int id, int teacherId, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public Task<ApiResponse<string>> RemoveTeacherAsync(int id, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public Task<ApiResponse<string>> AssignStudentsAsync(int id, List<int> studentIds, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public Task<ApiResponse<string>> RemoveStudentAsync(int id, int studentId, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }
    }




}
