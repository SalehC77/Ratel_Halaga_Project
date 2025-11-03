using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Ratel_Api.ApiResponse;
using Ratel_Api.Data;
using Ratel_Api.Dto.Attendance;
using Ratel_Api.Dto.StudentAttendanceDto;
using Ratel_Api.Dto.TeacherAttendance;
using Ratel_Api.Entities;
using Ratel_Api.enums;
using Ratel_Api.Helpers;
using Ratel_Api.Interfaces;
using System.Linq;
using System.Net; 

namespace Ratel_Api.Services
{
    public class TeacherAttendanceService : ITeacherAttendanceService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<TeacherAttendanceService> _logger;

        public TeacherAttendanceService(ApplicationDbContext context, IMapper mapper, ILogger<TeacherAttendanceService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        /// <summary>
        ///  اضافة تحضير لمدرس
        /// </summary>
        /// <param name="ct"></param>
        /// <returns></returns>
        public async Task<ApiResponse<GetTeacherAttendanceDto>> AddTeacherAttendanceAsync(AddTeacherAttendanceDto dto, int recordedBy, CancellationToken ct = default)
        {
            _logger.LogInformation("Adding teacher attendance for TeacherId: {TeacherId}, Date: {Date}", dto.TeacherId, dto.Date);

            var existing = await _context.TeacherAttendances
                .FirstOrDefaultAsync(a => a.TeacherId == dto.TeacherId && a.Date == dto.Date, ct);

            if (existing != null)
            {
                _logger.LogWarning("Duplicate teacher attendance attempt for TeacherId: {TeacherId}, Date: {Date}", dto.TeacherId, dto.Date);
                return ApiResponse<GetTeacherAttendanceDto>.Error(HttpStatusCode.BadRequest, "تم تسجيل الحضور مسبقاً لهذا اليوم");
            }

            var attendance = _mapper.Map<TeacherAttendance>(dto);
            attendance.RecordedBy = recordedBy;

            _context.TeacherAttendances.Add(attendance);
            await _context.SaveChangesAsync(ct);

            _logger.LogInformation("Teacher attendance recorded successfully with Id: {AttendanceId}", attendance.TeacherAttendanceId);

            var result = new GetTeacherAttendanceDto
            {
                TeacherAttendanceId = attendance.TeacherAttendanceId,
                TeacherId = attendance.TeacherId,
                Date = attendance.Date,
                Status = attendance.Status
            };

            return ApiResponse<GetTeacherAttendanceDto>.Success(result, "تم تسجيل الحضور بنجاح");
        }


        /// <summary>
        ///  تعديل تحضير مدرس معين
        /// </summary>
        /// <param name="ct"></param>
        /// <returns></returns>
        public async Task<ApiResponse<string>> UpdateTeacherAttendanceAsync(int id, UpdateTeacherAttendanceDto dto, CancellationToken ct = default)
        {
            _logger.LogInformation("Updating teacher attendance with Id: {AttendanceId}", id);

            var attendance = await _context.TeacherAttendances.FindAsync(new object[] { id }, ct);
            if (attendance == null)
            {
                _logger.LogWarning("Teacher attendance with Id {AttendanceId} not found", id);
                return ApiResponse<string>.Error(HttpStatusCode.NotFound, "سجل الحضور غير موجود");
            }

            _mapper.Map(dto, attendance);
            await _context.SaveChangesAsync(ct);

            _logger.LogInformation("Teacher attendance with Id {AttendanceId} updated successfully", id);

            return ApiResponse<string>.Success("تم تحديث حضور المعلم");
        }





        /// <summary>
        ///  جلب المعلمين ليوم محدد الذين تم تحضيرهم
        /// </summary>
        /// <param name="ct"></param>
        /// <returns></returns>

        public async Task<ApiResponse<IEnumerable<GetTeacherAttendanceDto>>> GetTeacherAttendanceDailyAsync(DateOnly? date, CancellationToken ct = default)
        {
            var selectedDate = date ?? DateOnly.FromDateTime(DateTime.Today);
            _logger.LogInformation("Fetching teacher daily attendance for Date: {Date}", selectedDate);

            var teachers = await _context.TeacherAttendances.Where(ta => ta.Date == selectedDate)
                .Select(t => new GetTeacherAttendanceDto
                {
                    TeacherAttendanceId = t.TeacherAttendanceId,
                    TeacherId = t.TeacherId,
                    Date = selectedDate,
                    Status = t.Status
                }).ToListAsync(ct);

            if (!teachers.Any())
            {
                _logger.LogWarning("No teacher attendance records found for Date: {Date}", selectedDate);
                return ApiResponse<IEnumerable<GetTeacherAttendanceDto>>.Error(HttpStatusCode.NotFound, "لا يوجد حضور للمعلمات لليوم المحدد");
            }

            return ApiResponse<IEnumerable<GetTeacherAttendanceDto>>.Success(teachers);
        }



        /// <summary>
        ///  تقوم بارجاع نسبة حضور مدرس معين من خلال id
        /// </summary>
        /// <param name="ct"></param>
        /// <returns></returns>
        public async Task<ApiResponse<decimal>> GetTeacherAttendancePercentageAsync(int teacherId, CancellationToken ct)
        {
            _logger.LogInformation("Calculating attendance percentage for Teacher ID: {TeacherId}", teacherId);

            var teacherExists = await _context.Teachers.AnyAsync(t => t.TeacherId == teacherId, ct);
            if (!teacherExists)
            {
                return ApiResponse<decimal>.Error(
                    HttpStatusCode.NotFound,
                    $"لم يتم العثور على معلم بالرقم التعريفي {teacherId}.");
            }


            var stats = await _context.TeacherAttendances
                .Where(a => a.TeacherId == teacherId)
                .GroupBy(a => a.TeacherId)
                .Select(g => new
                {
                    TotalDays = (decimal)g.Count(),
                    PresentDays = (decimal)g.Count(a => a.Status == AttendanceStatus.Present)
                })
                .FirstOrDefaultAsync(ct);

            if (stats == null || stats.TotalDays == 0)
            {
                return ApiResponse<decimal>.Success(0M, "المعلم موجود، ولكن لا توجد سجلات حضور لحساب النسبة.");
            }

            decimal percentage = (stats.PresentDays / stats.TotalDays) * 100M;

            return ApiResponse<decimal>.Success(
                Math.Round(percentage, 2),
                "تم حساب نسبة حضور المعلم بنجاح.");
        }

        /// <summary>
        ///  تقوم بجلب جميع المدرسين مع نسبة حضور كل مدرس
        /// </summary>
        /// <param name="ct"></param>
        /// <returns></returns>
        public async Task<ApiResponse<List<AllTeachersAttendanceStatistcs>>> GetOverallTeachersAttendanceStatisticsAsync(CancellationToken ct)
        {

            var attendanceStats = await _context.TeacherAttendances
                .GroupBy(a => a.TeacherId)
                .Select(g => new
                {
                    TeacherId = g.Key,
                    TotalRecordedDays = g.Count(),
                    PresentDays = g.Count(a => a.Status == AttendanceStatus.Present)
                })
                .ToDictionaryAsync(stat => stat.TeacherId, ct);


            var teachersWithNames = await _context.Teachers
                .Where(t => attendanceStats.Keys.Contains(t.TeacherId))
                .Select(t => new
                {
                    t.TeacherId,
                    TeacherName = t.Person != null ? (t.Person.FullName != null ? t.Person.FullName : "غير معروف") : "غير معروف",
                })
                .ToListAsync(ct);


            var finalReport = teachersWithNames.Select(t =>
            {
                var stats = attendanceStats[t.TeacherId];

                decimal percentage = (stats.TotalRecordedDays > 0)
                    ? (decimal)stats.PresentDays / stats.TotalRecordedDays * 100M
                    : 0M;

                return new AllTeachersAttendanceStatistcs
                {
                    TeacherId = t.TeacherId,
                    TeacherName = t.TeacherName,
                    AttendancePercentage = Math.Round(percentage, 2)
                };
            })
            .OrderByDescending(r => r.AttendancePercentage)
            .ToList();

            if (!finalReport.Any())
            {
                _logger.LogWarning("No attendance records found for calculating statistics.");
                return ApiResponse<List<AllTeachersAttendanceStatistcs>>.Error(HttpStatusCode.NotFound, "لا توجد سجلات حضور لحساب الإحصائيات.");
            }

            return ApiResponse<List<AllTeachersAttendanceStatistcs>>.Success(finalReport, "تم حساب نسب الحضور لجميع المعلمين بنجاح.");
        }





        /// <summary>
        ///  تقوم بجلب جميع سجلات تحضير لمعلم معين مع تطبيق الباجنيشن
        /// </summary>
        /// <param name="ct"></param>
        /// <returns></returns>
        public async Task<ApiResponse<PagedResponse<TeacharAttendanceStatistsDto>>> AllTeacherAttendanceStatists(
        int teacherId, int page = 1, int pageSize = 10, CancellationToken ct = default)
        {
            _logger.LogInformation("Fetching paginated attendance log for Teacher ID: {TeacherId}. Page: {Page}, Size: {Size}",
                teacherId, page, pageSize);

            var teacherExists = await _context.Teachers
                .AnyAsync(t => t.TeacherId == teacherId, ct);

            if (!teacherExists)
            {
                return ApiResponse<PagedResponse<TeacharAttendanceStatistsDto>>.Error(
                    HttpStatusCode.NotFound,
                    $"لم يتم العثور على معلم بالرقم التعريفي {teacherId}.");
            }

            var query = _context.TeacherAttendances
                .AsNoTracking()
                .Where(a => a.TeacherId == teacherId)
                .OrderByDescending(a => a.Date) 
                .Select(a => new TeacharAttendanceStatistsDto
                {
                    Date = a.Date,
                    status = a.Status,
                    DayName = a.Date
                   .ToDateTime(TimeOnly.MinValue)
                   .ToString("dddd", new System.Globalization.CultureInfo("ar-SA"))
                });

            var totalCount = await query.CountAsync(ct);

            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            var paginatedResult = PagedResponse<TeacharAttendanceStatistsDto>.Success(items, totalCount, page, pageSize);

            if (paginatedResult.Pagination.TotalItems == 0)
            {
                _logger.LogWarning("No attendance records found for Teacher ID: {TeacherId}", teacherId);
                return ApiResponse<PagedResponse<TeacharAttendanceStatistsDto>>.Error(
                    HttpStatusCode.NotFound,
                    "لم تُسجل أي سجلات حضور لهذا المعلم بعد.");
            }

            return ApiResponse<PagedResponse<TeacharAttendanceStatistsDto>>.Success(
                paginatedResult,
                $"تم استرداد سجل حضور المعلم بنجاح. الصفحة {paginatedResult.Pagination.CurrentPage} من {paginatedResult.Pagination.TotalPages}.");
        }


    }
}










//public async Task<ApiResponse<IEnumerable<GetTeacherAttendanceDto>>> GetTeacherDailyAsync(DateOnly? date, CancellationToken ct = default)
//{
//    var selectedDate = date ?? DateOnly.FromDateTime(DateTime.Today);
//    _logger.LogInformation("Fetching teacher daily attendance for Date: {Date}", selectedDate);

//    var teachers = await _context.Teachers
//        .Select(t => new GetTeacherAttendanceDto
//        {
//            TeacherId = t.TeacherId,
//            Date = selectedDate,
//            Status = _context.TeacherAttendances.Where(a => a.TeacherId == t.TeacherId && a.Date == selectedDate)
//                .Select(a => a.Status)
//                .FirstOrDefault() ?? "غير مسجل",
//        }).ToListAsync(ct);

//    if (!teachers.Any())
//    {
//        _logger.LogWarning("No teacher attendance records found for Date: {Date}", selectedDate);
//        return ApiResponse<IEnumerable<GetTeacherAttendanceDto>>.Error(HttpStatusCode.NotFound, "لا يوجد حضور للمعلمات لليوم المحدد");
//    }

//    return ApiResponse<IEnumerable<GetTeacherAttendanceDto>>.Success(teachers);
//}

