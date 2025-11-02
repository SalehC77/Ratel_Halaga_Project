using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Ratel_Api.ApiResponse;
using Ratel_Api.Data;
using Ratel_Api.Dto.Halaga;
using Ratel_Api.Dto.Manahj;
using Ratel_Api.Dto.Student;
using Ratel_Api.Entities;
using Ratel_Api.enums;
using Ratel_Api.Helpers;
using Ratel_Api.Interfaces;
using System.Net;

namespace Ratel_Api.Services
{
    public class StudentService : IStudentService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<StudentService> _logger;

        public StudentService(ApplicationDbContext context, IMapper mapper, ILogger<StudentService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ApiResponse<ReturnStudentDto>> AddAsync(AddStudentDto dto, CancellationToken ct = default)
        {
            var strategy = _context.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async () =>
            {
                _logger.LogInformation("إضافة طالب جديد");

                var halaqaExists = await _context.Halaqas.AnyAsync(h => h.HalaqaId == dto.HalaqaId, ct);
                if (!halaqaExists)
                    return ApiResponse<ReturnStudentDto>.Error(HttpStatusCode.NotFound, "الحلقة غير موجودة");



                int? parentId = dto.ParentId;

                // Handle new parent creation
                if (dto.AddNewParent && dto.NewParent != null && !string.IsNullOrWhiteSpace(dto.NewParent.Name))
                {
                    if (await _context.Parents.AnyAsync(p => p.Name == dto.NewParent.Name, ct))
                        return ApiResponse<ReturnStudentDto>.Error(HttpStatusCode.BadRequest, "اسم ولي الأمر موجود مسبقًا");

                    var newParent = new Parent
                    {
                        Name = dto.NewParent.Name,
                        PhoneNumber = dto.NewParent.PhoneNumber
                    };

                    _context.Parents.Add(newParent);
                    await _context.SaveChangesAsync(ct);

                    parentId = newParent.ParentId;
                }
                else if (parentId.HasValue)
                {
                    if (!await _context.Parents.AnyAsync(p => p.ParentId == parentId.Value, ct))
                        return ApiResponse<ReturnStudentDto>.Error(HttpStatusCode.NotFound, "ولي الأمر غير موجود");
                }

                var student = _mapper.Map<Student>(dto);
                student.ParentId = parentId;
                student.Halaqa = await _context.Halaqas.FindAsync(dto.HalaqaId);
                

                _context.People.Add(student.Person);
                _context.Students.Add(student);
                await _context.SaveChangesAsync(ct);

                var result = _mapper.Map<ReturnStudentDto>(student);
                return ApiResponse<ReturnStudentDto>.Success(result, "تمت إضافة الطالبة بنجاح");

            });

            
        }

        public async Task<ApiResponse<string>> UpdateAsync(int id, UpdateStudentDto dto, CancellationToken ct = default)
        {
            var strategy = _context.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async () =>
            {
                _logger.LogInformation("تحديث الطالب {Id}", id);

                var student = await _context.Students
                    .Include(s => s.Parent).Include(s => s.Person).Include(s => s.Halaqa)
                    .FirstOrDefaultAsync(s => s.StudentID == id, ct);

                if (student == null)
                    return ApiResponse<string>.Error(HttpStatusCode.NotFound, "الطالبة غير موجودة");

                // Save reference to old parent before any changes
                var oldParent = student.Parent;

                // Check Halaqa existence
                if (!await _context.Halaqas.AnyAsync(h => h.HalaqaId == dto.HalaqaId, ct))
                    return ApiResponse<string>.Error(HttpStatusCode.NotFound, "الحلقة غير موجودة");



                int? parentId = dto.ParentId;

                // Handle new parent creation
                if (dto.AddNewParent && dto.NewParent != null && !string.IsNullOrWhiteSpace(dto.NewParent.Name))
                {
                    if (await _context.Parents.AnyAsync(p => p.Name == dto.NewParent.Name, ct))
                        return ApiResponse<string>.Error(HttpStatusCode.BadRequest, "اسم ولي الأمر موجود مسبقًا");

                    var newParent = new Parent
                    {
                        Name = dto.NewParent.Name,
                        PhoneNumber = dto.NewParent.PhoneNumber
                    };

                    _context.Parents.Add(newParent);
                    await _context.SaveChangesAsync(ct);

                    parentId = newParent.ParentId;
                }
                else if (parentId.HasValue)
                {
                    if (!await _context.Parents.AnyAsync(p => p.ParentId == parentId.Value, ct))
                        return ApiResponse<string>.Error(HttpStatusCode.NotFound, "ولي الأمر غير موجود");
                }

                _mapper.Map(dto, student);
                student.ParentId = parentId;

                await _context.SaveChangesAsync(ct);
                if (oldParent != null)
                {
                    bool oldParentHasOtherStudents = await _context.Students.AnyAsync(s => s.ParentId == oldParent.ParentId, ct);
                    if (!oldParentHasOtherStudents)
                    {
                        _context.Parents.Remove(oldParent);
                        await _context.SaveChangesAsync(ct);
                    }
                }
                return ApiResponse<string>.Success("تم تحديث بيانات الطالبة بنجاح"); 
            });
            
        }

        public async Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken ct = default)
        {
            _logger.LogInformation("حذف الطالب {Id}، وربما ولي الأمر", id);

            var student = await _context.Students
                .Include(s => s.Halaqa)
                .Include(s => s.Person)
                .Include(s => s.Parent)
                .FirstOrDefaultAsync(s => s.StudentID == id, ct);

            if (student == null)
                return ApiResponse<string>.Error(HttpStatusCode.NotFound, "الطالبة غير موجودة");

            var parent = student.Parent;

            _context.Students.Remove(student);
            await _context.SaveChangesAsync(ct);

            if (parent != null)
            {
                bool parentHasOtherStudents = await _context.Students.AnyAsync(s => s.ParentId == parent.ParentId, ct);
                if (!parentHasOtherStudents)
                {
                    _context.Parents.Remove(parent);
                    await _context.SaveChangesAsync(ct);
                    return ApiResponse<string>.Success("تم حذف الطالبة وولي الأمر بنجاح");
                }
            }

            return ApiResponse<string>.Success("تم حذف الطالبة فقط بنجاح");
        }

        public async Task<ApiResponse<PagedResponse<GetStudentDto>>> GetAllAsync(CancellationToken ct = default)
        {
            _logger.LogInformation("جلب جميع الطلاب");

            var students = await _context.Students
                .Include(s => s.Halaqa)
                .Include(s => s.Parent)
                .Include(s => s.Person)
                .AsNoTracking()
                .ToListAsync(ct);

            if (!students.Any())
                return ApiResponse<PagedResponse<GetStudentDto>>.Error(HttpStatusCode.NotFound, "لا توجد طالبات");

            var result = _mapper.Map<PagedResponse<GetStudentDto>>(students);
            return ApiResponse<PagedResponse<GetStudentDto>>.Success(result, "تم جلب الطالبات بنجاح  ");
        }

        public async Task<ApiResponse<GetStudentDto>> GetByIdAsync(int id, CancellationToken ct = default)
        {
            _logger.LogInformation("جلب الطالب {Id}", id);

            var student = await _context.Students
                .Include(s => s.Halaqa)
                .Include(s => s.Parent)
                .Include(s => s.Person)
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.StudentID == id, ct);

            if (student == null)
                return ApiResponse<GetStudentDto>.Error(HttpStatusCode.NotFound, "الطالبة غير موجودة");

            var result = _mapper.Map<GetStudentDto>(student);
            return ApiResponse<GetStudentDto>.Success(result,"تم جلب الطالبة بنجاح  ");
        }
        public async Task<ApiResponse<StudentDetailsDto>> GetDetailsAsync(int id, CancellationToken ct = default)
        {
            _logger.LogInformation("Fetching detailed info for student {Id}", id);

            var student = await _context.Students
                .Include(s => s.Parent)
                .Include(s => s.Person)
                .Include(s => s.Halaqa)
                .Include(s => s.Manhajs)
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.StudentID == id, ct);

            if (student == null)
                return ApiResponse<StudentDetailsDto>.Error(HttpStatusCode.NotFound, "الطالبة غير موجودة");

            var totalSessions = await _context.StudentAttendances
                .Where(a => a.HalaqaId == student.HalaqaId)
                .Select(a => a.date)
                .Distinct()
                .CountAsync(ct);

            var presents = await _context.StudentAttendances
                .Where(a => a.StudentId == id && a.AttendanceStatus == AttendanceStatus.Present)
                .CountAsync(ct);

            var attendanceRate = totalSessions > 0
                ? Math.Round((double)presents * 100 / totalSessions, 2)
                : 0;

            var memStats = await _context.DailyMemorizations
             .Where(m => m.StudentID == id)
             .GroupBy(m => m.StudentID)
             .Select(g => new
             {
                 AvgGrade = g.Average(m => (double?)m.StudentGrade) ?? 0,
                 TotalPages = g.Sum(m => (m.FromPage != null && m.ToPage != null)
                     ? (m.ToPage.Value - m.FromPage.Value + 1)
                     : 0)
             })
             .FirstOrDefaultAsync(ct);

            var reviewStats = await _context.DailyReviews
                .Where(r => r.StudentID == id)
                .GroupBy(r => r.StudentID)
                .Select(g => new
                {
                    AvgGrade = g.Average(r => (double?)r.StudentGrade) ?? 0,
                    TotalVerses = g.Sum(r => (r.ToNumber - r.FromNumber + 1))
                })
                .FirstOrDefaultAsync(ct);

            double memorizationAndReviewRating = 0;
            if (memStats != null || reviewStats != null)
            {
                var avgMemGrade = memStats?.AvgGrade ?? 0;
                var avgRevGrade = reviewStats?.AvgGrade ?? 0;

                memorizationAndReviewRating = Math.Round(
                    (avgMemGrade * 0.6) + (avgRevGrade * 0.4), 2);
            }

            var manahjs = student.Manhajs.Select(m => new GetManhajDto
            {
                ManhajId = m.ManahjID,
                Name = m.Name,
                NumberOfLessons = m.NumberOfLessons,
                Goals= m.Goals,
                AuthorName= m.AuthorName,
                TargetAudionce= m.TargetAudionce,
                PdfFilePath = m.PdfFilePath
            });

            var dto = new StudentDetailsDto
            {
                Id = student.StudentID,
                Name = student.Person?.FullName ?? "غير محدد",
                BirthDate = student.Person?.BirthDate ?? DateTime.MinValue,
                ParentName = student.Parent?.Name ?? "غير محدد",
                StudyPeriod = student.Halaqa?.Period ?? "غير محددة",
                MemorizationTrack = student.CurrentEducationalLevel,
                AttendanceRate = attendanceRate,
                MemorizationAndReviewRating = memorizationAndReviewRating,
                Address = student.Person?.Address ?? "غير محدد",
                PhoneNumber = student.Person?.PhoneNumber ?? "غير محدد",
                Manahjs = manahjs ?? new List<GetManhajDto>()
            };

            _logger.LogInformation("Student details fetched successfully for {Id}", id);
            return ApiResponse<StudentDetailsDto>.Success(dto, "تم جلب تفاصيل الطالبة بنجاح");
        }


        public async Task<ApiResponse<string>> ChangeHalaqa(int studentId, int newHalaqaId, CancellationToken ct = default)
        {
            _logger.LogInformation("تغيير الحلقة للطالب إلى حلقة اخرى", studentId, newHalaqaId);

            var student = await _context.Students.FindAsync(studentId, ct);
            if (student == null)
                return ApiResponse<string>.Error(HttpStatusCode.NotFound, "الطالبة غير موجودة");

            if (student.HalaqaId == newHalaqaId)
                return ApiResponse<string>.Error(HttpStatusCode.BadRequest, "الطالبة موجودة مسبقًا في هذه الحلقة");

            var halaqaExists = await _context.Halaqas.AnyAsync(h => h.HalaqaId == newHalaqaId, ct);
            if (!halaqaExists)
                return ApiResponse<string>.Error(HttpStatusCode.NotFound, "الحلقة الجديدة غير موجودة");

            student.HalaqaId = newHalaqaId;
            await _context.SaveChangesAsync(ct);

            return ApiResponse<string>.Success("تم نقل الطالبة إلى الحلقة الجديدة بنجاح");
        }

        public async Task<ApiResponse<GetHalaqaDto>> GetHalaqa(int id, CancellationToken ct = default)
        {
            _logger.LogInformation("جلب الحلقة للطالب {Id}", id);

            var student = await _context.Students
                .Include(s => s.Halaqa)
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.StudentID == id, ct);

            if (student == null)
                return ApiResponse<GetHalaqaDto>.Error(HttpStatusCode.NotFound, "الطالبة غير موجودة");

            if (student.Halaqa == null)
                return ApiResponse<GetHalaqaDto>.Error(HttpStatusCode.NotFound, "الطالبة ليست مسجلة في أي حلقة");

            var result = _mapper.Map<GetHalaqaDto>(student.Halaqa);
            return ApiResponse<GetHalaqaDto>.Success(result, "تم جلب الحلقة بنجاح  ");
        }

       



    }


}
