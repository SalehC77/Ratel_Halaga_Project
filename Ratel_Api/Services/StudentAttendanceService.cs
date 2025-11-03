using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Ratel_Api.ApiResponse;
using Ratel_Api.Data;
using Ratel_Api.Dto.StudentAttendanceDto;
using Ratel_Api.Entities;
using Ratel_Api.enums;
using Ratel_Api.Helpers;
using Ratel_Api.Interfaces;
using System.Net;
using static Ratel_Api.Helpers.Routing;

namespace Ratel_Api.Services
{
    public class StudentAttendanceService : IStudentAttendanceService
    {
        private readonly ApplicationDbContext _context;
        //private readonly IMapper _mapper;
        private readonly ILogger<StudentAttendanceService> _logger;

        public StudentAttendanceService(ApplicationDbContext context, ILogger<StudentAttendanceService> logger)
        {
            _context = context;
            _logger = logger;
        }


        public async Task<ApiResponse<List<GetStudentAttendanceDto>>> AddStudentAttendanceAsync(
           List<AddStudentAttendanceDto> dtoList, CancellationToken ct = default)
        {
            _logger.LogInformation(" Starting AddStudentAttendanceAsync for {Count} students", dtoList?.Count ?? 0);

            if (dtoList == null || dtoList.Count == 0)
                return ApiResponse<List<GetStudentAttendanceDto>>.Error(HttpStatusCode.BadRequest, "لا يوجد بيانات للتحضير.");

            var firstDto = dtoList.First();
            var todayDate = DateOnly.FromDateTime(DateTime.Now);

            await using var transaction = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable, ct);

            try
            {
                bool isRecorded = await _context.StudentAttendances
                    .AsNoTracking()
                    .AnyAsync(sa => sa.HalaqaId == firstDto.HalaqaId && sa.date == todayDate, ct);

                if (isRecorded)
                {
                    _logger.LogWarning(" Attendance already recorded for Halaqa {HalaqaId} on {Date}", firstDto.HalaqaId, todayDate);
                    return ApiResponse<List<GetStudentAttendanceDto>>.Error(HttpStatusCode.Conflict, "التحضير موجود بالفعل لهذا اليوم. يرجى التعديل.");
                }

                var newAttendances = dtoList.Select(dto => new StudentAttendance
                {
                    StudentId = dto.StudentId,
                    HalaqaId = dto.HalaqaId,
                    date = todayDate,
                    AttendanceStatus = dto.AttendanceStatus
                }).ToList();

                await _context.StudentAttendances.AddRangeAsync(newAttendances, ct);
                await _context.SaveChangesAsync(ct);
                await transaction.CommitAsync(ct);

                var studentIds = dtoList.Select(d => d.StudentId).ToHashSet();
                var addedRecords = await _context.StudentAttendances
                    .AsNoTracking()
                    .Where(sa => sa.HalaqaId == firstDto.HalaqaId && sa.date == todayDate && studentIds.Contains(sa.StudentId))
                    .Select(sa => new GetStudentAttendanceDto
                    {
                        StudentAttendanceId = sa.StudentAttendanceId,
                        StudentName = sa.Student != null ? (sa.Student.Person != null ? sa.Student.Person.FullName : "غير معروف") : "غير معروف",

                        StudentId = sa.StudentId,
                        HalaqaId = sa.HalaqaId,
                        AttendanceStatus = sa.AttendanceStatus,
                        Date = sa.date
                    })
                    .ToListAsync(ct);

                _logger.LogInformation("Added {Count} attendance records successfully for Halaqa {HalaqaId}.", addedRecords.Count, firstDto.HalaqaId);

                return ApiResponse<List<GetStudentAttendanceDto>>.Success(addedRecords, "تم حفظ التحضير بنجاح.");
            }
            catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("UQ_StudentAttendance") == true)
            {
                await transaction.RollbackAsync(ct);
                _logger.LogWarning(" Duplicate attendance prevented by unique constraint for Halaqa {HalaqaId}.", firstDto.HalaqaId);
                return ApiResponse<List<GetStudentAttendanceDto>>.Error(HttpStatusCode.Conflict, "التحضير موجود بالفعل لهذا اليوم.");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(ct);
                _logger.LogError(ex, " Unexpected error occurred while adding student attendance.");
                return ApiResponse<List<GetStudentAttendanceDto>>.Error(HttpStatusCode.InternalServerError, "حدث خطأ غير متوقع أثناء الحفظ.");
            }
        }


        public async Task<ApiResponse<List<GetStudentAttendanceDto>>> UpdateStudentAttendanceAsync(
             List<GetStudentAttendanceDto> dtoList, CancellationToken ct = default)
        {
            _logger.LogInformation("Starting UpdateStudentAttendanceAsync for {Count} records", dtoList?.Count ?? 0);

            if (dtoList == null || dtoList.Count == 0)
                return ApiResponse<List<GetStudentAttendanceDto>>.Error(HttpStatusCode.BadRequest, "لا يوجد بيانات لتعديل التحضير.");

            var firstDto = dtoList.First();
            var halaqaId = firstDto.HalaqaId;
            var targetDate = firstDto.Date;

            await using var transaction = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable, ct);

            try
            {
                var attendanceIds = dtoList.Select(d => d.StudentAttendanceId).ToHashSet();
                var updateMap = dtoList.ToDictionary(d => d.StudentAttendanceId, d => d.AttendanceStatus);


                var existingAttendances = await _context.StudentAttendances
                    .Where(sa => attendanceIds.Contains(sa.StudentAttendanceId)
                                 && sa.HalaqaId == halaqaId
                                 && sa.date == targetDate)
                    .ToListAsync(ct);

                if (existingAttendances.Count != dtoList.Count)
                {
                    _logger.LogWarning("Mismatch in record count for update — expected {Expected}, found {Found}",
                        dtoList.Count, existingAttendances.Count);

                    return ApiResponse<List<GetStudentAttendanceDto>>.Error(
                        HttpStatusCode.NotFound,
                        $"فشل التعديل: لم يتم العثور على جميع سجلات التحضير المطلوبة للحلقة {halaqaId} في تاريخ {targetDate}.");
                }


                foreach (var existing in existingAttendances)
                {
                    if (updateMap.TryGetValue(existing.StudentAttendanceId, out var newStatus))
                        existing.AttendanceStatus = newStatus;
                }

                await _context.SaveChangesAsync(ct);
                await transaction.CommitAsync(ct);

                var updatedRecords = existingAttendances.Select(sa => new GetStudentAttendanceDto
                {
                    StudentAttendanceId = sa.StudentAttendanceId,
                    StudentName = sa.Student?.Person?.FullName ?? "غير معروف",
                    StudentId = sa.StudentId,
                    HalaqaId = sa.HalaqaId,
                    AttendanceStatus = sa.AttendanceStatus,
                    Date = sa.date
                }).ToList();

                _logger.LogInformation("Successfully updated {Count} attendance records for Halaqa {HalaqaId}.",
                    updatedRecords.Count, halaqaId);

                return ApiResponse<List<GetStudentAttendanceDto>>.Success(
                    updatedRecords,
                    "تم تعديل سجل التحضير بنجاح.");
            }
            catch (DbUpdateConcurrencyException ex)
            {
                await transaction.RollbackAsync(ct);
                _logger.LogWarning(ex, "Concurrency conflict detected during update (possible race condition).");
                return ApiResponse<List<GetStudentAttendanceDto>>.Error(
                    HttpStatusCode.Conflict,
                    "تم تعديل نفس البيانات من قبل مستخدم آخر، يرجى إعادة تحميل الصفحة والمحاولة مرة أخرى.");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(ct);
                _logger.LogError(ex, "Unexpected error while updating student attendance.");
                return ApiResponse<List<GetStudentAttendanceDto>>.Error(
                    HttpStatusCode.InternalServerError,
                    "حدث خطأ غير متوقع أثناء حفظ التعديلات.");
            }
        }


        public async Task<ApiResponse<List<HalaqaOverallStatisticsDto>>> GetOverallHalaqasAttendanceStatisticsAsync(CancellationToken ct)
        {
            _logger.LogInformation("Get Overall Halaqas Attendance Statistics (Single Query LINQ Syntax)");

            var result = await (
                from h in _context.Halaqas
                let totalStudents = _context.Students.Count(s => s.HalaqaId == h.HalaqaId)
                let totalAttendances = _context.StudentAttendances.Count(a => a.HalaqaId == h.HalaqaId)
                let presentCount = _context.StudentAttendances.Count(a => a.HalaqaId == h.HalaqaId && a.AttendanceStatus == AttendanceStatus.Present)
                select new HalaqaOverallStatisticsDto
                {
                    HalaqaId = h.HalaqaId,
                    HalaqaName = h.Name,
                    TotalStudentsCount = totalStudents,
                    OverallAttendanceRate = totalAttendances == 0 ? 0m : (decimal)presentCount / totalAttendances * 100
                }
            )
            .AsNoTracking()
            .OrderByDescending(x => x.OverallAttendanceRate)
            .ToListAsync(ct);

            return ApiResponse<List<HalaqaOverallStatisticsDto>>.Success(result, "تم استرداد إحصائيات الحضور الإجمالية بنجاح.");
        }


        public async Task<ApiResponse<List<StudentAttendancePercentageDto>>> GetStudentsAttendancePercentageAsync(int halaqaId, CancellationToken ct)
        {
            _logger.LogInformation("Getting attendance percentage for students in Halaqa ID: {HalaqaId}", halaqaId);

            var attendanceStats = await _context.StudentAttendances
                .Where(sa => sa.HalaqaId == halaqaId) 
                .GroupBy(sa => new { sa.StudentId, sa.Student.Person.FullName }) 
                .Select(g => new StudentAttendancePercentageDto
                {
                    StudentName = g.Key.FullName, 
                    AttendancePercentage = (g.Count() > 0)
                        ? (decimal)g.Count(s => s.AttendanceStatus == AttendanceStatus.Present) / g.Count() * 100
                        : 0
                }).AsNoTracking()
                .ToListAsync(ct); 

            _logger.LogInformation("Successfully calculated attendance percentages for {Count} students.", attendanceStats.Count);

            return ApiResponse<List<StudentAttendancePercentageDto>>.Success(attendanceStats, "تم استرداد نسب حضور الطلاب بنجاح.");
        }


        public async Task<ApiResponse<decimal>> GetStudentAttendancePercentageByStudentIdAsync(int studentId, CancellationToken ct)
        {
            _logger.LogInformation("Getting Student Attendance Percentage for Student Id : {studentId}", studentId);

            var totalAttendanceCount = await _context.StudentAttendances
                .Where(sa => sa.StudentId == studentId).AsNoTracking()
                .CountAsync(ct);

            // الخطوة 2: حساب عدد مرات الحضور للطالب
            var presentCount = await _context.StudentAttendances
                .Where(sa => sa.StudentId == studentId && sa.AttendanceStatus == AttendanceStatus.Present)
                .CountAsync(ct);

            // الخطوة 3: حساب النسبة المئوية
            decimal attendancePercentage = 0;
            if (totalAttendanceCount > 0)
            {
                attendancePercentage = (decimal)presentCount / totalAttendanceCount * 100;
            }

            return ApiResponse<decimal>.Success(attendancePercentage, "تم استرداد نسبة حضور الطالب بنجاح.");
        }


        public async Task<ApiResponse<PagedResponse<AttendanceDailyCountsDto>>> AllHalaqaAttendanceStatists(
       int halaqaId, DailyStatisticsFilterDto filters, CancellationToken ct)
        {
            _logger.LogInformation("Getting all Halaqa attendance statistics for HalaqaId: {HalaqaId}", halaqaId);

            var halaqaExists = await _context.Halaqas.AnyAsync(h => h.HalaqaId == halaqaId, ct);
            if (!halaqaExists)
            {
                _logger.LogWarning("Halaqa with ID {HalaqaId} not found", halaqaId);
                return ApiResponse<PagedResponse<AttendanceDailyCountsDto>>.Error(
                    HttpStatusCode.NotFound, $"لم يتم العثور على حلقة بالرقم التعريفي {halaqaId}.");
            }

            var query = _context.StudentAttendances
                .AsNoTracking()
                .Where(x => x.HalaqaId == halaqaId);

            if (filters.Year.HasValue)
            {
                var start = new DateOnly(filters.Year.Value, filters.Month ?? 1, filters.Day ?? 1);
                var end = filters.Month.HasValue ? start.AddMonths(1): start.AddYears(1);

                query = query.Where(x => x.date >= start && x.date < end);
            }

            var groupedQuery = query
                .GroupBy(x => x.date)
                .Select(g => new
                {
                    Date = g.Key,
                    PresentCount = g.Count(s => s.AttendanceStatus == AttendanceStatus.Present),
                    AbsentCount = g.Count(s => s.AttendanceStatus == AttendanceStatus.Absent)
                });

            var totalCount = await groupedQuery.CountAsync(ct);

            var statistics = await groupedQuery
                .OrderByDescending(g => g.Date)
                .Skip((filters.PageNumber - 1) * filters.PageSize)
                .Take(filters.PageSize)
                .Select(g => new AttendanceDailyCountsDto
                {
                    DayName = g.Date.DayOfWeek.ToString(),
                    Date = g.Date,
                    PresentCount = g.PresentCount,
                    AbsentCount = g.AbsentCount
                })
                .ToListAsync(ct);

            var paginatedResult = PagedResponse<AttendanceDailyCountsDto>.Success(
                statistics, totalCount, filters.PageNumber, filters.PageSize);

            _logger.LogInformation("Successfully retrieved {Count} attendance day stats for Halaqa {HalaqaId}",
                statistics.Count, halaqaId);

            return ApiResponse<PagedResponse<AttendanceDailyCountsDto>>.Success(
                paginatedResult,
                "تم استرداد إحصائيات الحضور اليومية بنجاح.");
        }



        public async Task<ApiResponse<List<GetStudentAttendanceDto>>> GetExistingAttendanceForShowOrEditAsync(
           int halaqaId ,  DateTime? date, CancellationToken ct)
        {
          
            var targetDate = DateOnly.FromDateTime(date ?? DateTime.Now);

            _logger.LogInformation("Attempting to retrieve existing attendance for Halaqa ID: {HalaqaId} on date: {TargetDate}", halaqaId, targetDate);

          
            var existingAttendance = await _context.StudentAttendances
                .Where(sa => sa.HalaqaId == halaqaId && sa.date == targetDate)
                .Select(sa => new GetStudentAttendanceDto
                {
                    StudentAttendanceId = sa.StudentAttendanceId,
                    StudentName = sa.Student != null ? (sa.Student.Person != null ? sa.Student.Person.FullName : "غير معروف") : "غير معروف",
                    StudentId = sa.StudentId,
                    HalaqaId = sa.HalaqaId,
                    AttendanceStatus = sa.AttendanceStatus,
                    Date = sa.date
                })
                .ToListAsync(ct);

            if (!existingAttendance.Any())
            {
                _logger.LogInformation("No existing attendance found for Halaqa ID: {HalaqaId} on date: {TargetDate}. Returning 404.", halaqaId, targetDate);

                return ApiResponse<List<GetStudentAttendanceDto>>.Error(
                    HttpStatusCode.NotFound,
                    $"لم يتم العثور على سجل تحضير للتعديل للحلقة ID: {halaqaId} في تاريخ: {targetDate}. لا يمكن التعديل على سجل غير موجود.");
            }

            _logger.LogInformation("Successfully retrieved {Count} existing attendance records for editing.", existingAttendance.Count);

            return ApiResponse<List<GetStudentAttendanceDto>>.Success(
                existingAttendance,
                $"تم استرداد سجل التحضير للتعديل في تاريخ: {targetDate}.");
        }


        
        
        public async Task<ApiResponse<IEnumerable<GetStudentAttendanceDto>>>
          GetHalaqaAttendanceByPeroidAsync(int halaqaId, string period, CancellationToken ct = default)
        {
            _logger.LogInformation("Fetching attendance for Halaqa ID: {HalaqaId} with period: {Period}", halaqaId, period);

           
            var halaqaExists = await _context.Halaqas
                .AnyAsync(h => h.HalaqaId == halaqaId, ct);

            if (!halaqaExists)
            {
                return ApiResponse<IEnumerable<GetStudentAttendanceDto>>.Error(
                    HttpStatusCode.NotFound,
                    $"لم يتم العثور على حلقة بالرقم التعريفي {halaqaId}.");
            }

            DateTime today = DateTime.Today;
            DateTime fromDate = period.ToLower() switch
            {
                "week" or "اسبوع" => today.AddDays(-7),
                "month" or "شهر" => today.AddMonths(-1),
                "2months" or "شهرين" => today.AddMonths(-2),
                "3months" or "3 اشهر" => today.AddMonths(-3),
                _ => today.AddDays(-7) 
            };

            var attendances = await _context.StudentAttendances
                .AsNoTracking()
                .Where(a => a.HalaqaId == halaqaId && a.date >= DateOnly.FromDateTime(fromDate))
                .OrderByDescending(a => a.date)
                .Select(a => new GetStudentAttendanceDto
                {
                    StudentAttendanceId = a.StudentAttendanceId,
                    StudentId = a.StudentId,
                    StudentName = a.Student != null ? (a.Student.Person != null ? a.Student.Person.FullName : "غير معروف") : "غير معروف",
                    HalaqaId = a.HalaqaId,
                    AttendanceStatus = a.AttendanceStatus,
                    Date = a.date
                })
                .ToListAsync(ct);

            if (!attendances.Any())
            {
                _logger.LogWarning("No attendance records found for Halaqa ID: {HalaqaId} in period: {Period}", halaqaId, period);
                return ApiResponse<IEnumerable<GetStudentAttendanceDto>>.Error(
                    HttpStatusCode.NotFound,
                    "لم يتم العثور على سجلات حضور للفترة المحددة.");
            }

            return ApiResponse<IEnumerable<GetStudentAttendanceDto>>.Success(
                attendances,
                $"تم جلب سجلات الحضور للحلقة {halaqaId} للفترة {period} بنجاح.");
        }


        public async Task<IEnumerable<StudentAttendancePercentageDto>> GetHalaqaAttendanceStatisticsHeigetOrLowest(
         int halaqaId, string orderBy = "highest", int take = 5, CancellationToken ct = default)
        {

            var query = _context.StudentAttendances
            .AsNoTracking()
            .Where(sa => sa.HalaqaId == halaqaId)
            .Select(sa => new
            {
                sa.StudentId,
                StudentName = sa.Student != null ? (sa.Student.Person != null ? sa.Student.Person.FullName : "غير معروف") : "غير معروف",
                sa.AttendanceStatus
            })
            .GroupBy(x => new { x.StudentId, x.StudentName })
            .Select(g => new StudentAttendancePercentageDto
            {
                StudentName = g.Key.StudentName,
                AttendancePercentage = g.Count() == 0
                    ? 0
                    : (decimal)g.Count(x => x.AttendanceStatus == AttendanceStatus.Present) * 100 / g.Count()
            });

            if (orderBy.ToLower() == "lowest")
            {
                query = query.OrderBy(x => x.AttendancePercentage);
            }
            else
            {
                query = query.OrderByDescending(x => x.AttendancePercentage);
            }
            return await query.Take(take).ToListAsync(ct);
        }

    }
}





//public async Task<ApiResponse<List<AttendanceDailyCountsDto>>> GetDailyAttendanceStatisticsAsync(
//          int halaqaId,
//          DateOnly? startDate,
//          DateOnly? endDate,
//          CancellationToken ct)
//{
//    _logger.LogInformation("Calculate Statistics for Halaqah: {HalaqahId}, Start: {StartDate}, End: {EndDate}", halaqaId, startDate, endDate);

//    var query = _context.StudentAttendances
//        .Where(x => x.HalaqaId == halaqaId);

//    if (startDate.HasValue)
//    {
//        query = query.Where(x => x.date >= startDate.Value);
//    }
//    if (endDate.HasValue)
//    {
//        query = query.Where(x => x.date <= endDate.Value);
//    }

//    var statistics = await query
//        .GroupBy(x => x.date)
//        .Select(g => new AttendanceDailyCountsDto
//        {
//            DayName = g.Key.DayOfWeek.ToString(),
//            Date = g.Key,
//            PresentCount = g.Count(s => s.AttendanceStatus == AttendanceStatus.Present),
//            AbsentCount = g.Count(s => s.AttendanceStatus == AttendanceStatus.Absent)
//        })
//        .ToListAsync(ct);

//    _logger.LogInformation("Successfully retrieved {Count} daily statistics records.", statistics.Count);

//    return ApiResponse<List<AttendanceDailyCountsDto>>.Success(statistics, "تم استرداد إحصائيات الحضور اليومية بنجاح.");
//}



//public async Task<ApiResponse<List<StudentAttendancePercentageDto>>> GetStudentsAttendancePercentageAsync(int halaqaId, CancellationToken ct)
//{
//    _logger.LogInformation("Getting attendance percentage for students in Halaqa ID: {HalaqaId}", halaqaId);

//    // جلب جميع سجلات الحضور للحلقة المطلوبة
//    var studentsAttendance = await _context.StudentAttendances
//        .Include(s => s.Student)
//        .ThenInclude(p=>p.Person)
//        .Where(s => s.HalaqaId == halaqaId)
//        .ToListAsync(ct);

//    // التجميع حسب الطالب وحساب الإحصائيات مع إرجاع اسم الطالب ونسبة الحضور فقط
//    var attendanceStats = studentsAttendance
//        .GroupBy(sa => sa.StudentId)
//        .Select(g => new StudentAttendancePercentageDto
//        {
//            StudentName = g.First().Student.Person.FullName,
//            AttendancePercentage = (g.Count() > 0)
//                ?(decimal)g.Count(s => s.AttendanceStatus == AttendanceStatus.Present) / g.Count() * 100: 0
//        })
//        .ToList();

//    _logger.LogInformation("Successfully calculated attendance percentages for {Count} students.", attendanceStats.Count);

//    return ApiResponse<List<StudentAttendancePercentageDto>>.Success(attendanceStats, "تم استرداد نسب حضور الطلاب بنجاح.");
//}


// this is the best way to increase performance


