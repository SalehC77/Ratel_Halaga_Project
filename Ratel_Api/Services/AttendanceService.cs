using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Ratel_Api.ApiResponse;
using Ratel_Api.Data;
using Ratel_Api.Dto.Attendance;
using Ratel_Api.Entities;
using Ratel_Api.Interfaces;
using System.Net;

namespace Ratel_Api.Services
{
    public class AttendanceService : IAttendanceService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<AttendanceService> _logger;

        public AttendanceService(ApplicationDbContext context, IMapper mapper, ILogger<AttendanceService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ApiResponse<GetStudentEvaluationDto>> AddStudentEvaluationAsync(AddStudentEvaluationDto dto, CancellationToken ct = default)
        {
            var existing = await _context.DailyEvaluations
                .FirstOrDefaultAsync(e => e.StudentId == dto.StudentId && e.Date == dto.Date, ct);

            if (existing != null)
            {
                return ApiResponse<GetStudentEvaluationDto>.Error(HttpStatusCode.BadRequest, "التقييم موجود بالفعل لهذا اليوم");
            }

            var evaluation = _mapper.Map<DailyEvaluation>(dto);
            _context.DailyEvaluations.Add(evaluation);
            await _context.SaveChangesAsync(ct);

            var result = await _context.DailyEvaluations
                .Include(e => e.Student)
                .Where(e => e.DailyEvaluationId == evaluation.DailyEvaluationId)
                .Select(e => new GetStudentEvaluationDto
                {
                    DailyEvaluationId = e.DailyEvaluationId,
                    StudentId = e.StudentId,
                    StudentName = e.Student.Name,
                    Date = e.Date,
                    AttendanceStatus = e.AttendanceStatus,
                    MemorizeScore = e.MemorizeScore,
                    ReviewScore = e.ReviewScore,
                    TotalScore = e.TotalScore
                })
                .FirstAsync(ct);

            return ApiResponse<GetStudentEvaluationDto>.Success(result, "تمت إضافة تقييم الطالبة");
        }

        public async Task<ApiResponse<string>> UpdateStudentEvaluationAsync(int id, UpdateStudentEvaluationDto dto, CancellationToken ct = default)
        {
            var evaluation = await _context.DailyEvaluations.FindAsync(new object[] { id }, ct);
            if (evaluation == null)
                return ApiResponse<string>.Error(HttpStatusCode.NotFound, "التقييم غير موجود");

            _mapper.Map(dto, evaluation);
            await _context.SaveChangesAsync(ct);

            return ApiResponse<string>.Success("تم تحديث التقييم بنجاح");
        }

        public async Task<ApiResponse<GetStudentEvaluationDto>> GetStudentEvaluationAsync(int id, CancellationToken ct = default)
        {
            var evaluation = await _context.DailyEvaluations
                .Include(e => e.Student)
                .FirstOrDefaultAsync(e => e.DailyEvaluationId == id, ct);

            if (evaluation == null)
                return ApiResponse<GetStudentEvaluationDto>.Error(HttpStatusCode.NotFound, "التقييم غير موجود");

            var dto = _mapper.Map<GetStudentEvaluationDto>(evaluation);
            dto.StudentName = evaluation.Student.Name;

            return ApiResponse<GetStudentEvaluationDto>.Success(dto);
        }

        public async Task<ApiResponse<IEnumerable<GetStudentEvaluationDto>>> GetStudentsDailyAsync(int halaqaId, DateTime? date, CancellationToken ct = default)
        {
            var selectedDate = date ?? DateTime.Today;

            var students = await _context.Students
                .Where(s => s.HalaqaId == halaqaId)
                .Select(s => new GetStudentEvaluationDto
                {
                    StudentId = s.StudentId,
                    StudentName = s.Name,
                    Date = selectedDate,
                    AttendanceStatus = _context.DailyEvaluations
                        .Where(e => e.StudentId == s.StudentId && e.Date == selectedDate)
                        .Select(e => e.AttendanceStatus)
                        .FirstOrDefault() ?? "غير محدد",
                    MemorizeScore = _context.DailyEvaluations
                        .Where(e => e.StudentId == s.StudentId && e.Date == selectedDate)
                        .Select(e => e.MemorizeScore)
                        .FirstOrDefault(),
                    ReviewScore = _context.DailyEvaluations
                        .Where(e => e.StudentId == s.StudentId && e.Date == selectedDate)
                        .Select(e => e.ReviewScore)
                        .FirstOrDefault(),
                    TotalScore = _context.DailyEvaluations
                        .Where(e => e.StudentId == s.StudentId && e.Date == selectedDate)
                        .Select(e => e.TotalScore)
                        .FirstOrDefault()
                }).ToListAsync(ct);

            return students.Any()
                ? ApiResponse<IEnumerable<GetStudentEvaluationDto>>.Success(students)
                : ApiResponse<IEnumerable<GetStudentEvaluationDto>>.Error(HttpStatusCode.NotFound, "لا توجد بيانات لليوم المحدد");
        }

        public async Task<ApiResponse<GetTeacherAttendanceDto>> AddTeacherAttendanceAsync(AddTeacherAttendanceDto dto, int recordedBy, CancellationToken ct = default)
        {
            var existing = await _context.TeacherAttendances
                .FirstOrDefaultAsync(a => a.TeacherId == dto.TeacherId && a.Date == dto.Date, ct);

            if (existing != null)
                return ApiResponse<GetTeacherAttendanceDto>.Error(HttpStatusCode.BadRequest, "تم تسجيل الحضور مسبقاً لهذا اليوم");

            var attendance = _mapper.Map<TeacherAttendance>(dto);
            attendance.RecordedBy = recordedBy;

            _context.TeacherAttendances.Add(attendance);
            await _context.SaveChangesAsync(ct);

            var result = await _context.TeacherAttendances
                .Include(a => a.Teacher)
                .Include(a => a.RecordedByNavigation)
                .Where(a => a.TeacherAttendanceId == attendance.TeacherAttendanceId)
                .Select(a => new GetTeacherAttendanceDto
                {
                    TeacherAttendanceId = a.TeacherAttendanceId,
                    TeacherId = a.TeacherId ?? 0,
                    TeacherName = a.Teacher.Name,
                    Date = a.Date,
                    Status = a.Status,
                    RecorderName = a.RecordedByNavigation.FullName
                })
                .FirstAsync(ct);

            return ApiResponse<GetTeacherAttendanceDto>.Success(result, "تم تسجيل الحضور بنجاح");
        }

        public async Task<ApiResponse<string>> UpdateTeacherAttendanceAsync(int id, UpdateTeacherAttendanceDto dto, CancellationToken ct = default)
        {
            var attendance = await _context.TeacherAttendances.FindAsync(new object[] { id }, ct);
            if (attendance == null)
                return ApiResponse<string>.Error(HttpStatusCode.NotFound, "سجل الحضور غير موجود");

            _mapper.Map(dto, attendance);
            await _context.SaveChangesAsync(ct);

            return ApiResponse<string>.Success("تم تحديث حضور المعلم");
        }

        public async Task<ApiResponse<IEnumerable<GetTeacherAttendanceDto>>> GetTeacherDailyAsync(DateTime? date, CancellationToken ct = default)
        {
            var selectedDate = date ?? DateTime.Today;

            var teachers = await _context.Teachers
                .Select(t => new GetTeacherAttendanceDto
                {
                    TeacherId = t.TeacherId,
                    Date = selectedDate,
                    Status = _context.TeacherAttendances
                        .Where(a => a.TeacherId == t.TeacherId && a.Date == selectedDate)
                        .Select(a => a.Status)
                        .FirstOrDefault() ?? "غير مسجل",
                    RecorderName = (from a in _context.TeacherAttendances
                                    
                                    where a.TeacherId == t.TeacherId && a.Date == selectedDate
                                    select acc.FullName).FirstOrDefault()
                }).ToListAsync(ct);

            return teachers.Any()
                ? ApiResponse<IEnumerable<GetTeacherAttendanceDto>>.Success(teachers)
                : ApiResponse<IEnumerable<GetTeacherAttendanceDto>>.Error(HttpStatusCode.NotFound, "لا يوجد حضور للمعلمات لليوم المحدد");
        }
    }
}
