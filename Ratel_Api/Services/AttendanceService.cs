//using AutoMapper;
//using Microsoft.EntityFrameworkCore;
//using Ratel_Api.ApiResponse;
//using Ratel_Api.Data;
//using Ratel_Api.Dto.Attendance;
//using Ratel_Api.Entities;
//using Ratel_Api.Interfaces;
//using System.Net;

//public class AttendanceService : IAttendanceService
//{
//    private readonly ApplicationDbContext _context;
//    private readonly IMapper _mapper;
//    private readonly ILogger<AttendanceService> _logger;

//    public AttendanceService(ApplicationDbContext context, IMapper mapper, ILogger<AttendanceService> logger)
//    {
//        _context = context;
//        _mapper = mapper;
//        _logger = logger;
//    }

//    public async Task<ApiResponse<GetStudentEvaluationDto>> AddStudentEvaluationAsync(AddStudentEvaluationDto dto, CancellationToken ct = default)
//    {
//        _logger.LogInformation("Adding student evaluation for StudentId: {StudentId}, Date: {Date}", dto.StudentId, dto.Date);

//        var existing = await _context.DailyEvaluations
//            .FirstOrDefaultAsync(e => e.StudentId == dto.StudentId && e.Date == dto.Date, ct);

//        if (existing != null)
//        {
//            _logger.LogWarning("Duplicate evaluation attempt for StudentId: {StudentId}, Date: {Date}", dto.StudentId, dto.Date);
//            return ApiResponse<GetStudentEvaluationDto>.Error(HttpStatusCode.BadRequest, "التقييم موجود بالفعل لهذا اليوم");
//        }

//        var evaluation = _mapper.Map<DailyEvaluation>(dto);
//        _context.DailyEvaluations.Add(evaluation);
//        await _context.SaveChangesAsync(ct);

//        _logger.LogInformation("Evaluation added successfully with Id: {EvaluationId}", evaluation.DailyEvaluationId);

//        var result = await _context.DailyEvaluations
//            .Include(e => e.Student)
//            .Where(e => e.DailyEvaluationId == evaluation.DailyEvaluationId)
//            .Select(e => new GetStudentEvaluationDto
//            {
//                DailyEvaluationId = e.DailyEvaluationId,
//                StudentId = e.StudentId,
//                Date = e.Date,
//                AttendanceStatus = e.AttendanceStatus,
//                MemorizeScore = e.MemorizeScore,
//                ReviewScore = e.ReviewScore,
//                TotalScore = e.TotalScore
//            })
//            .FirstAsync(ct);

//        return ApiResponse<GetStudentEvaluationDto>.Success(result, "تمت إضافة تقييم الطالبة");
//    }

//    public async Task<ApiResponse<string>> UpdateStudentEvaluationAsync(int id, UpdateStudentEvaluationDto dto, CancellationToken ct = default)
//    {
//        _logger.LogInformation("Updating evaluation with Id: {EvaluationId}", id);

//        var evaluation = await _context.DailyEvaluations.FindAsync(new object[] { id }, ct);
//        if (evaluation == null)
//        {
//            _logger.LogWarning("Evaluation with Id {EvaluationId} not found", id);
//            return ApiResponse<string>.Error(HttpStatusCode.NotFound, "التقييم غير موجود");
//        }

//        _mapper.Map(dto, evaluation);
//        await _context.SaveChangesAsync(ct);

//        _logger.LogInformation("Evaluation with Id {EvaluationId} updated successfully", id);

//        return ApiResponse<string>.Success("تم تحديث التقييم بنجاح");
//    }

//    public async Task<ApiResponse<GetStudentEvaluationDto>> GetStudentEvaluationAsync(int id, CancellationToken ct = default)
//    {
//        _logger.LogInformation("Fetching evaluation with Id: {EvaluationId}", id);

//        var evaluation = await _context.DailyEvaluations
//            .Include(e => e.Student)
//            .FirstOrDefaultAsync(e => e.DailyEvaluationId == id, ct);

//        if (evaluation == null)
//        {
//            _logger.LogWarning("Evaluation with Id {EvaluationId} not found", id);
//            return ApiResponse<GetStudentEvaluationDto>.Error(HttpStatusCode.NotFound, "التقييم غير موجود");
//        }

//        var dto = _mapper.Map<GetStudentEvaluationDto>(evaluation);
//        return ApiResponse<GetStudentEvaluationDto>.Success(dto);
//    }

//    public async Task<ApiResponse<IEnumerable<GetStudentEvaluationDto>>> GetStudentsDailyAsync(int halaqaId, DateTime? date, CancellationToken ct = default)
//    {
//        var selectedDate = date ?? DateTime.Today;
//        _logger.LogInformation("Fetching daily evaluations for HalaqaId: {HalaqaId} on Date: {Date}", halaqaId, selectedDate);

//        var students = await _context.Students
//            .Where(s => s.HalaqaId == halaqaId)
//            .Select(s => new GetStudentEvaluationDto
//            {
//                StudentId = s.StudentId,
//                Date = selectedDate,
//                AttendanceStatus = _context.DailyEvaluations
//                    .Where(e => e.StudentId == s.StudentId && e.Date == selectedDate)
//                    .Select(e => e.AttendanceStatus)
//                    .FirstOrDefault() ?? "غير محدد",
//                MemorizeScore = _context.DailyEvaluations
//                    .Where(e => e.StudentId == s.StudentId && e.Date == selectedDate)
//                    .Select(e => e.MemorizeScore)
//                    .FirstOrDefault(),
//                ReviewScore = _context.DailyEvaluations
//                    .Where(e => e.StudentId == s.StudentId && e.Date == selectedDate)
//                    .Select(e => e.ReviewScore)
//                    .FirstOrDefault(),
//                TotalScore = _context.DailyEvaluations
//                    .Where(e => e.StudentId == s.StudentId && e.Date == selectedDate)
//                    .Select(e => e.TotalScore)
//                    .FirstOrDefault()
//            }).ToListAsync(ct);

//        if (!students.Any())
//        {
//            _logger.LogWarning("No student evaluations found for HalaqaId: {HalaqaId} on Date: {Date}", halaqaId, selectedDate);
//            return ApiResponse<IEnumerable<GetStudentEvaluationDto>>.Error(HttpStatusCode.NotFound, "لا توجد بيانات لليوم المحدد");
//        }

//        return ApiResponse<IEnumerable<GetStudentEvaluationDto>>.Success(students);
//    }

//    public async Task<ApiResponse<GetTeacherAttendanceDto>> AddTeacherAttendanceAsync(AddTeacherAttendanceDto dto, int recordedBy, CancellationToken ct = default)
//    {
//        _logger.LogInformation("Adding teacher attendance for TeacherId: {TeacherId}, Date: {Date}", dto.TeacherId, dto.Date);

//        var existing = await _context.TeacherAttendances
//            .FirstOrDefaultAsync(a => a.TeacherId == dto.TeacherId && a.Date == dto.Date, ct);

//        if (existing != null)
//        {
//            _logger.LogWarning("Duplicate teacher attendance attempt for TeacherId: {TeacherId}, Date: {Date}", dto.TeacherId, dto.Date);
//            return ApiResponse<GetTeacherAttendanceDto>.Error(HttpStatusCode.BadRequest, "تم تسجيل الحضور مسبقاً لهذا اليوم");
//        }

//        var attendance = _mapper.Map<TeacherAttendance>(dto);
//        attendance.RecordedBy = recordedBy;

//        _context.TeacherAttendances.Add(attendance);
//        await _context.SaveChangesAsync(ct);

//        _logger.LogInformation("Teacher attendance recorded successfully with Id: {AttendanceId}", attendance.TeacherAttendanceId);

//        var result = await _context.TeacherAttendances
//            .Include(a => a.Teacher)
//            .Include(a => a.RecordedByNavigation)
//            .Where(a => a.TeacherAttendanceId == attendance.TeacherAttendanceId)
//            .Select(a => new GetTeacherAttendanceDto
//            {
//                TeacherAttendanceId = a.TeacherAttendanceId,
//                TeacherId = a.TeacherId ?? 0,
//                Date = a.Date,
//                Status = a.Status,
//                RecorderName = a.RecordedByNavigation.FullName
//            })
//            .FirstAsync(ct);

//        return ApiResponse<GetTeacherAttendanceDto>.Success(result, "تم تسجيل الحضور بنجاح");
//    }

//    public async Task<ApiResponse<string>> UpdateTeacherAttendanceAsync(int id, UpdateTeacherAttendanceDto dto, CancellationToken ct = default)
//    {
//        _logger.LogInformation("Updating teacher attendance with Id: {AttendanceId}", id);

//        var attendance = await _context.TeacherAttendances.FindAsync(new object[] { id }, ct);
//        if (attendance == null)
//        {
//            _logger.LogWarning("Teacher attendance with Id {AttendanceId} not found", id);
//            return ApiResponse<string>.Error(HttpStatusCode.NotFound, "سجل الحضور غير موجود");
//        }

//        _mapper.Map(dto, attendance);
//        await _context.SaveChangesAsync(ct);

//        _logger.LogInformation("Teacher attendance with Id {AttendanceId} updated successfully", id);

//        return ApiResponse<string>.Success("تم تحديث حضور المعلم");
//    }

//    public async Task<ApiResponse<IEnumerable<GetTeacherAttendanceDto>>> GetTeacherDailyAsync(DateTime? date, CancellationToken ct = default)
//    {
//        var selectedDate = date ?? DateTime.Today;
//        _logger.LogInformation("Fetching teacher daily attendance for Date: {Date}", selectedDate);

//        var teachers = await _context.Teachers
//            .Select(t => new GetTeacherAttendanceDto
//            {
//                TeacherId = t.TeacherId,
//                Date = selectedDate,
//                Status = _context.TeacherAttendances
//                    .Where(a => a.TeacherId == t.TeacherId && a.Date == selectedDate)
//                    .Select(a => a.Status)
//                    .FirstOrDefault() ?? "غير مسجل",
//            }).ToListAsync(ct);

//        if (!teachers.Any())
//        {
//            _logger.LogWarning("No teacher attendance records found for Date: {Date}", selectedDate);
//            return ApiResponse<IEnumerable<GetTeacherAttendanceDto>>.Error(HttpStatusCode.NotFound, "لا يوجد حضور للمعلمات لليوم المحدد");
//        }

//        return ApiResponse<IEnumerable<GetTeacherAttendanceDto>>.Success(teachers);
//    }
//}
