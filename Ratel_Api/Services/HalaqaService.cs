using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Ratel_Api.ApiResponse;
using Ratel_Api.Data;
using Ratel_Api.Dto.Halaga;
using Ratel_Api.Entities;
using Ratel_Api.enums;
using Ratel_Api.Helpers;
using Ratel_Api.Interfaces;
using System.Net;

namespace Ratel_Api.Services
{

    public class HalaqaService : IHalaqaService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<HalaqaService> _logger;

        public HalaqaService(ApplicationDbContext context, ILogger<HalaqaService> logger)
        {
            _context = context;
            _logger = logger;
        }
        public async Task<ApiResponse<PagedResponse<GetHalaqaDto>>> GetAllAsync(
        string? name = null,
        int? academicYearId = null,
        int? teacherId = null,
        int page = 1,
        int pageSize = 10,
        CancellationToken ct = default)
        {
            _logger.LogInformation("Fetching all Halaqat with filters and pagination");

            var query = _context.Halaqas
                .Include(h => h.Teacher).ThenInclude(t => t.Person)
                .Include(h => h.HalaqaManhajs).ThenInclude(hm => hm.Manhaj)
                .Include(h => h.PathHalaqaRelationships).ThenInclude(hr => hr.MemorizationPath)
                .Include(h => h.Students) 
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrEmpty(name))
                query = query.Where(h => h.Name.Contains(name));

            if (academicYearId.HasValue)
                query = query.Where(h => h.AcademicYearId == academicYearId);

            if (teacherId.HasValue)
                query = query.Where(h => h.TeacherId == teacherId);

            var totalCount = await query.CountAsync(ct);
            if (totalCount == 0)
            {
                return ApiResponse<PagedResponse<GetHalaqaDto>>
                    .Success(
                        PagedResponse<GetHalaqaDto>.Success(
                            new List<GetHalaqaDto>(),
                            0,
                            page,
                            pageSize
                        ),
                        "لا توجد حلقات"
                    );
            }

            var halaqat = await query
                .OrderBy(h => h.Name)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            var result = GetHalaqaDto.CreateList(halaqat);

            foreach (var halaqa in halaqat)
            {
                var totalSessions = await _context.StudentAttendances
                    .Where(a => a.Id == halaqa.Id)
                    .Select(a => a.date)
                    .Distinct()
                    .CountAsync(ct);

                if (totalSessions == 0)
                    continue;

                var attendancePerStudent = await _context.StudentAttendances
                    .Where(a => a.Id == halaqa.Id)
                    .GroupBy(a => a.Id)
                    .Select(g => new
                    {
                        Id = g.Key,
                        Presents = g.Count(x => x.AttendanceStatus == AttendanceStatus.Present)
                    })
                    .ToListAsync(ct);

                var percentages = attendancePerStudent
                    .Select(a => Math.Round((decimal)a.Presents * 100m / totalSessions, 2))
                    .ToList();

                var avgAttendance = percentages.Any()
                    ? Math.Round(percentages.Average(), 2)
                    : 0m;

                var dto = result.FirstOrDefault(r => r.HalaqaId == halaqa.Id);
                if (dto != null)
                    dto.AverageAttendancePercentage = avgAttendance;
            }

            var paginated = PagedResponse<GetHalaqaDto>.Success(result, totalCount, page, pageSize);

            return ApiResponse<PagedResponse<GetHalaqaDto>>.Success(paginated);
        }

        public async Task<ApiResponse<GetHalaqaDto>> GetByIdAsync(int id, CancellationToken ct = default)
        {
            _logger.LogInformation("Fetching halaqa {Id}", id);

            var halaqa = await _context.Halaqas
                .Include(h => h.Teacher)
                .Include(h => h.HalaqaManhajs).ThenInclude(hm => hm.Manhaj)
                .Include(h => h.PathHalaqaRelationships).ThenInclude(hr => hr.MemorizationPath)
                .AsNoTracking()
                .FirstOrDefaultAsync(h => h.Id == id, ct);

            if (halaqa == null)
                return ApiResponse<GetHalaqaDto>.Error(HttpStatusCode.NotFound, "الحلقة غير موجودة");

            var dto = GetHalaqaDto.Create2(halaqa);
            return ApiResponse<GetHalaqaDto>.Success(dto);
        }
        public async Task<ApiResponse<DetailsHalaqaDto>> DetailsAsync(int id, CancellationToken ct = default)
        {
            _logger.LogInformation("Fetching details for Halaqa {Id}", id);

            var halaqa = await _context.Halaqas
                .Include(h => h.Teacher).ThenInclude(t => t.Person)
                .Include(h => h.AcademicYear)
                .Include(h => h.HalaqaManhajs).ThenInclude(hm => hm.Manhaj)
                .Include(h => h.PathHalaqaRelationships).ThenInclude(hp => hp.MemorizationPath)
                .Include(h => h.Students).ThenInclude(s => s.Person)
                .AsNoTracking()
                .FirstOrDefaultAsync(h => h.Id == id, ct);

            if (halaqa == null)
                return ApiResponse<DetailsHalaqaDto>.Error(HttpStatusCode.NotFound, "الحلقة غير موجودة");

            var totalSessions = await _context.Set<StudentAttendance>()
                .Where(a => a.Id == id)
                .Select(a => a.date)
                .Distinct()
                .CountAsync(ct);

            var attendancePerStudent = await _context.StudentAttendances
                .Where(a => a.Id == id)
                .GroupBy(a => a.Id)
                .Select(g => new
                {
                    Id = g.Key,
                    Presents = g.Count(x => x.AttendanceStatus == AttendanceStatus.Present)
                })
                .ToListAsync(ct);

            var memorizationPerStudent = await _context.DailyMemorizations
                .GroupBy(m => m.Id)
                .Select(g => new
                {
                    Id = g.Key,
                    Pages = g.Sum(m => (m.FromSurah != null && m.ToSurah != null) ? (m.FromNumber - m.ToNumber + 1) : 0)
                })
                .ToListAsync(ct);

            var attendanceDict = attendancePerStudent.ToDictionary(x => x.Id, x => x.Presents);
            var memorizationDict = memorizationPerStudent.ToDictionary(x => x.Id, x => x.Pages);

            var studentDtos = new List<StudentDto>();
            foreach (var st in halaqa.Students)
            {
                var presents = attendanceDict.TryGetValue(st.Id, out var p) ? p : 0;
                var memPages = memorizationDict.TryGetValue(st.Id, out var m) ? m : 0;

                var attendancePercent = totalSessions > 0
                    ? Math.Round((decimal)presents * 100m / totalSessions, 2)
                    : 0m;

                studentDtos.Add(new StudentDto
                {
                    StudentId = st.Id,
                    Name = st.Person?.FullName ?? "غير محدد",
                    SessionsAttended = presents,
                    AttendancePercentage = attendancePercent,
                    MemorizedPages = memPages
                });
            }

            var avgAttendance = studentDtos.Count > 0
                ? Math.Round(studentDtos.Average(s => s.AttendancePercentage), 2)
                : 0m;

            var totalMemPages = studentDtos.Sum(s => s.MemorizedPages);

            var result = new DetailsHalaqaDto
            {
                Id = halaqa.Id,
                Name = halaqa.Name,
                Period = halaqa.Period,

                TeacherName = halaqa.Teacher?.Person?.FullName ?? "غير محدد",

                Manhajs = halaqa.HalaqaManhajs
                    .Select(hm => new ManhajDto
                    {
                        ManhajId = hm.Id,
                        Name = hm.Manhaj.Name
                    }).ToList(),

                Paths = halaqa.PathHalaqaRelationships
                    .Select(p => new PathDto
                    {
                        PathId = p.PathId,
                        Name = p.MemorizationPath.Name
                    }).ToList(),

                Students = studentDtos,

                AverageAttendancePercentage = avgAttendance,
                TotalMemorizedPages = totalMemPages
            };

            return ApiResponse<DetailsHalaqaDto>.Success(result);
        }

        public async Task<ApiResponse<ReturnHalaqaDto>> AddAsync(AddHalaqaDto dto, CancellationToken ct = default)
        {
            var strategy = _context.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await _context.Database.BeginTransactionAsync(ct);

                try
                {
                    _logger.LogInformation("Adding new Halaqa");

                    var activeAcademicYear = await _context.AcademicYears
                        .FirstOrDefaultAsync(y => (bool)y.IsActive, ct);

                    if (activeAcademicYear == null)
                        return ApiResponse<ReturnHalaqaDto>.Error(HttpStatusCode.BadRequest, "لا يوجد سنة دراسية نشطة");
                    if (dto.TeacherID == null)
                        return ApiResponse<ReturnHalaqaDto>.Error(HttpStatusCode.BadRequest, "يجب اختيار معلم لهده الحلقة");

                    var halaqa = Halaqa.Create(dto, activeAcademicYear.Id);

                    _context.Halaqas.Add(halaqa);
                    await _context.SaveChangesAsync(ct);

                    // Manhaj relations
                    if (dto.SelectedManhajIds?.Any() == true)
                    {
                        var cleanedManhajIds = dto.SelectedManhajIds
                            .Where(id => id > 0)
                            .Distinct()
                            .ToList();

                        var validManhajIds = await _context.Manhajs
                            .Select(m => m.Id)
                            .ToListAsync(ct);

                        var invalidManhajIds = cleanedManhajIds.Except(validManhajIds).ToList();
                        if (invalidManhajIds.Any())
                        {
                            return ApiResponse<ReturnHalaqaDto>.Error(
                                HttpStatusCode.BadRequest,
                                $"المناهج التالية غير موجودة: {string.Join(", ", invalidManhajIds)}"
                            );
                        }

                        foreach (var manhajId in cleanedManhajIds)
                        {
                            _context.HalaqaManhajs.Add(new HalaqaManhaj
                            {
                                HalaqaId = halaqa.Id,
                                ManahjId = manhajId
                            });
                        }
                    }

                    if (dto.SelectedPathIds?.Any() == true)
                    {
                        var cleanedPathIds = dto.SelectedPathIds
                            .Where(id => id > 0)
                            .Distinct()
                            .ToList();

                        var validPathIds = await _context.MemorizationPath
                            .Select(p => p.Id)
                            .ToListAsync(ct);

                        var invalidPathIds = cleanedPathIds.Except(validPathIds).ToList();
                        if (invalidPathIds.Any())
                        {
                            return ApiResponse<ReturnHalaqaDto>.Error(
                                HttpStatusCode.BadRequest,
                                $"المسارات التالية غير موجودة: {string.Join(", ", invalidPathIds)}"
                            );
                        }

                        foreach (var pathId in cleanedPathIds)
                        {
                            _context.PathHalaqaRelationships.Add(new PathHalaqaRelationship
                            {
                                HalaqaId = halaqa.Id,             
                                PathId = pathId,                 
                                MemorizationPathPathId = pathId     
                            });
                        }
                    }

                    await _context.SaveChangesAsync(ct);
                    await transaction.CommitAsync(ct);

                    var returnDto = GetHalaqaDto.Create(halaqa);
                    return ApiResponse<ReturnHalaqaDto>.Success(returnDto);
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync(ct);
                    _logger.LogError(ex, "Error while adding Halaqa");

                    return ApiResponse<ReturnHalaqaDto>.Error(
                        HttpStatusCode.InternalServerError,
                        "حدث خطأ أثناء إضافة الحلقة"
                    );
                }
            });
        }



        public async Task<ApiResponse<string>> UpdateAsync(int id, UpdateHalaqaDto dto, CancellationToken ct = default)
        {
            var strategy = _context.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async () =>
            {
                _logger.LogInformation("Updating Halaqa {Id}", id);

                var halaqa = await _context.Halaqas
                    .FirstOrDefaultAsync(h => h.Id == id, ct);

                if (halaqa == null)
                    return ApiResponse<string>.Error(HttpStatusCode.NotFound, "الحلقة غير موجودة");

                var activeAcademicYear = await _context.AcademicYears
                    .FirstOrDefaultAsync(y => (bool)y.IsActive, ct);

                if (activeAcademicYear == null)
                    return ApiResponse<string>.Error(HttpStatusCode.BadRequest, "لا يوجد سنة دراسية نشطة");

                await using var transaction = await _context.Database.BeginTransactionAsync(ct);

                try
                {
                    // ✅ Update Halaqa basic info
                    halaqa.Name = dto.Name;
                    halaqa.Period = dto.Period;
                    halaqa.TeacherId = dto.TeacherID;
                    halaqa.AcademicYearId = activeAcademicYear.Id;

                    // If UpdateHalaqaDto has these, update them too:
                    halaqa.Capacity = dto.Capacity;
                    halaqa.Status = dto.Status; // assuming HalaqaStatus; if int/string, cast/parse

                    await _context.SaveChangesAsync(ct);

                    // ✅ Remove existing Manhaj relations (filter by HalaqaId, not Id)
                    var existingManhajs = await _context.HalaqaManhajs
                        .Where(hm => hm.HalaqaId == halaqa.Id)
                        .ToListAsync(ct);

                    if (existingManhajs.Any())
                        _context.HalaqaManhajs.RemoveRange(existingManhajs);

                    // ✅ Add new Manhaj relations
                    if (dto.SelectedManhajIds?.Any() == true)
                    {
                        var cleanedManhajIds = dto.SelectedManhajIds
                            .Where(id => id > 0)
                            .Distinct()
                            .ToList();

                        var validManhajIds = await _context.Manhajs
                            .Where(m => cleanedManhajIds.Contains(m.Id))
                            .Select(m => m.Id)
                            .ToListAsync(ct);

                        var invalidManhajIds = cleanedManhajIds.Except(validManhajIds).ToList();
                        if (invalidManhajIds.Any())
                        {
                            return ApiResponse<string>.Error(
                                HttpStatusCode.BadRequest,
                                $"المناهج التالية غير موجودة: {string.Join(", ", invalidManhajIds)}"
                            );
                        }

                        foreach (var manhajId in validManhajIds)
                        {
                            _context.HalaqaManhajs.Add(new HalaqaManhaj
                            {
                                HalaqaId = halaqa.Id,
                                ManahjId = manhajId
                            });
                        }
                    }

                    // ✅ Remove existing Path relations (filter by HalaqaId, not Id)
                    var existingPaths = await _context.PathHalaqaRelationships
                        .Where(ph => ph.HalaqaId == halaqa.Id)
                        .ToListAsync(ct);

                    if (existingPaths.Any())
                        _context.PathHalaqaRelationships.RemoveRange(existingPaths);

                    // ✅ Add new Path relations
                    if (dto.SelectedPathIds?.Any() == true)
                    {
                        var cleanedPathIds = dto.SelectedPathIds
                            .Where(id => id > 0)
                            .Distinct()
                            .ToList();

                        var validPathIds = await _context.MemorizationPath
                            .Where(p => cleanedPathIds.Contains(p.Id))
                            .Select(p => p.Id)
                            .ToListAsync(ct);

                        var invalidPathIds = cleanedPathIds.Except(validPathIds).ToList();
                        if (invalidPathIds.Any())
                        {
                            return ApiResponse<string>.Error(
                                HttpStatusCode.BadRequest,
                                $"المسارات التالية غير موجودة: {string.Join(", ", invalidPathIds)}"
                            );
                        }

                        foreach (var pathId in validPathIds)
                        {
                            _context.PathHalaqaRelationships.Add(new PathHalaqaRelationship
                            {
                                // ❌ do NOT set Id (identity)
                                HalaqaId = halaqa.Id,          // FK to Halaqa
                                PathId = pathId,               // FK to path (if used)
                                MemorizationPathPathId = pathId// FK to MemorizationPath (per your entity)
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
                    _logger.LogError(ex, "Error while updating Halaqa");

                    return ApiResponse<string>.Error(
                        HttpStatusCode.InternalServerError,
                        "حدث خطأ أثناء تحديث الحلقة"
                    );
                }
            });
        }





        public async Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken ct = default)
        {
            _logger.LogInformation("Deleting Halaqa {Id}", id);

            try
            {
                var halaqa = await _context.Halaqas
                    .Include(h => h.HalaqaManhajs)
                    .Include(h => h.PathHalaqaRelationships)
                    .Include(h => h.Students)
                    .FirstOrDefaultAsync(h => h.Id == id, ct);

                if (halaqa == null)
                    return ApiResponse<string>.Error(HttpStatusCode.NotFound, "الحلقة غير موجودة");

                if (halaqa.Students.Any())
                    return ApiResponse<string>.Error(HttpStatusCode.BadRequest, "لا يمكن حذف الحلقة لوجود طلاب مرتبطين بها");

                if (halaqa.HalaqaManhajs.Any())
                    _context.HalaqaManhajs.RemoveRange(halaqa.HalaqaManhajs);

                if (halaqa.PathHalaqaRelationships.Any())
                    _context.PathHalaqaRelationships.RemoveRange(halaqa.PathHalaqaRelationships);
                var hasAttendance = await _context.StudentAttendances
                .AnyAsync(sa => sa.HalaqaId == id, ct);

                if (hasAttendance)
                {
                    return ApiResponse<string>.Error(
                        HttpStatusCode.BadRequest,
                        "لا يمكن حذف الحلقة لوجود سجلات حضور مرتبطة بها"
                    );
                }

                _context.Halaqas.Remove(halaqa);

                await _context.SaveChangesAsync(ct); 

                _logger.LogInformation("Halaqa {Id} deleted successfully", id);
                return ApiResponse<string>.Success("تم حذف الحلقة بنجاح");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while deleting Halaqa {Id}", id);
                return ApiResponse<string>.Error(HttpStatusCode.InternalServerError, "حدث خطأ أثناء حذف الحلقة");
            }
        }






    }




}
